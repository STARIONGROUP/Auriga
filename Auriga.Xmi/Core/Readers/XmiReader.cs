// ------------------------------------------------------------------------------------------------
// <copyright file="XmiReader.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Xmi.Core.Readers
{
    using Auriga.Core;
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Threading;
    using System.Threading.Tasks;
    using System.Xml;

    using Auriga.Xmi.Core.Cache;
    using Auriga.Xmi.Core.Namespaces;
    using Auriga.Xmi.Core.ReferenceResolver;
    using Auriga.Xmi.Sources;

    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Logging.Abstractions;

    /// <summary>
    /// The default <see cref="IXmiReader"/>. It instantiates the object graph in a first pass by
    /// dispatching the root and every contained element to its generated reader through the
    /// <see cref="IXmiReaderFacade"/>, then resolves the collected cross-references in a second pass via
    /// the <see cref="IReferenceResolver"/> — the two-pass strategy of uml4net. When a model is split
    /// across a main document and fragment files (<c>.capellafragment</c> for a Capella semantic model,
    /// <c>.airdfragment</c> for a Sirius diagram model), <see cref="Read(string)"/> discovers and loads
    /// the referenced fragments into the same object graph so cross-fragment references resolve. Only the
    /// main document's own fragment family is followed by default — an <c>.aird</c> also carries hundreds
    /// of semantic hrefs into <c>.capella</c>/<c>.capellafragment</c> documents, and following those
    /// implicitly would co-load half a semantic model as a side effect. Deliberate cross-metamodel
    /// co-loading is the <see cref="Read(string, IReadOnlyCollection{string})"/> overload: passing the
    /// union of both families loads the semantic documents into the same session so the diagram elements'
    /// <c>target</c> / <c>semanticElements</c> hrefs resolve (this is what <c>AirdModelLoader</c> does).
    /// </summary>
    public sealed class XmiReader : IXmiReader
    {
        /// <summary>
        /// The namespace URI of the <c>xmi:XMI</c> wrapper element. A document whose root is this element
        /// (as every Sirius <c>.aird</c> is) carries no type of its own; its typed top-level elements are its
        /// children, so each is read as a root into the shared graph.
        /// </summary>
        private const string XmiWrapperNamespace = "http://www.omg.org/XMI";

        /// <summary>
        /// The local name of the <c>xmi:XMI</c> wrapper element.
        /// </summary>
        private const string XmiWrapperLocalName = "XMI";

        /// <summary>
        /// The extensions of the documents that belong to the Sirius diagram family, whose fragment
        /// extension is <c>.airdfragment</c>; every other document is treated as a Capella semantic
        /// document, whose fragment extension is <c>.capellafragment</c>.
        /// </summary>
        private static readonly string[] AirdFamilyExtensions = { ".aird", ".airdfragment" };

        /// <summary>
        /// The fragment extensions this reader follows, or <c>null</c> to derive them per
        /// <see cref="Read(string)"/> call from the main document's family (see
        /// <see cref="DeriveFragmentExtensions"/>).
        /// </summary>
        private readonly IReadOnlyCollection<string>? configuredFragmentExtensions;

        /// <summary>
        /// The cache in which every element read on the first pass is registered by <c>xmi:id</c>.
        /// </summary>
        private readonly IXmiElementCache cache;

        /// <summary>
        /// The facade that maps an element's <c>xsi:type</c> to its generated reader and reads it.
        /// </summary>
        private readonly IXmiReaderFacade facade;

        /// <summary>
        /// The resolver that maps a namespace URI to its Ecore package, used to key the document root.
        /// </summary>
        private readonly INamespaceResolver namespaceResolver;

        /// <summary>
        /// The second-pass resolver that turns the collected <c>#id</c> references into object references.
        /// </summary>
        private readonly IReferenceResolver referenceResolver;

        /// <summary>
        /// The workspace registry that resolves <c>platform:/resource</c> library hrefs to the sibling
        /// project documents they reference, so those documents are loaded into the same session.
        /// </summary>
        private readonly WorkspaceProjectRegistry workspaceRegistry;

        /// <summary>
        /// The logger used to report unresolved roots and other read-level diagnostics.
        /// </summary>
        private readonly ILogger<XmiReader> logger;

        /// <summary>
        /// Whether a read is going on: 1 when it is, otherwise 0. The cache holds the elements of one read.
        /// </summary>
        private int isReading;

        /// <summary>
        /// Initializes a new instance of the <see cref="XmiReader"/> class.
        /// </summary>
        /// <param name="cache">the element cache</param>
        /// <param name="facade">the reader facade (xsi:type to reader registry)</param>
        /// <param name="namespaceResolver">the namespace-URI-to-package resolver</param>
        /// <param name="referenceResolver">the second-pass reference resolver</param>
        /// <param name="workspaceRegistry">the registry resolving <c>platform:/resource</c> library hrefs</param>
        /// <param name="loggerFactory">the logger factory, or <c>null</c> to disable logging</param>
        /// <param name="fragmentExtensions">
        /// the fragment file extensions <see cref="Read(string)"/> follows transitively, or <c>null</c>
        /// (the default) to derive them from the main document's family — <c>.airdfragment</c> for an
        /// <c>.aird</c> / <c>.airdfragment</c> main document, <c>.capellafragment</c> otherwise
        /// </param>
        public XmiReader(IXmiElementCache cache, IXmiReaderFacade facade, INamespaceResolver namespaceResolver, IReferenceResolver referenceResolver, WorkspaceProjectRegistry workspaceRegistry, ILoggerFactory? loggerFactory = null, IReadOnlyCollection<string>? fragmentExtensions = null)
        {
            this.cache = cache ?? throw new ArgumentNullException(nameof(cache));
            this.facade = facade ?? throw new ArgumentNullException(nameof(facade));
            this.namespaceResolver = namespaceResolver ?? throw new ArgumentNullException(nameof(namespaceResolver));
            this.referenceResolver = referenceResolver ?? throw new ArgumentNullException(nameof(referenceResolver));
            this.workspaceRegistry = workspaceRegistry ?? throw new ArgumentNullException(nameof(workspaceRegistry));
            this.logger = (loggerFactory ?? NullLoggerFactory.Instance).CreateLogger<XmiReader>();
            this.configuredFragmentExtensions = fragmentExtensions;
        }

        /// <summary>
        /// Reads the model whose main document is at the supplied path. Any fragment documents of the
        /// main document's family (<c>.capellafragment</c> for a Capella semantic model,
        /// <c>.airdfragment</c> for a Sirius <c>.aird</c>) that the model references — transitively,
        /// resolved relative to the referencing document — are loaded into the same object graph so
        /// cross-fragment references resolve. To co-load documents of the other metamodel family into
        /// the same session (e.g. the <c>.capella</c> semantic model an <c>.aird</c> hrefs into), use
        /// <see cref="Read(string, IReadOnlyCollection{string})"/> with the union of the extensions.
        /// </summary>
        /// <param name="path">the path of the main <c>.melodymodeller</c> / <c>.capella</c> / <c>.aird</c> file</param>
        /// <returns>the read result</returns>
        public XmiReaderResult Read(string path)
        {
            if (string.IsNullOrEmpty(path))
            {
                throw new ArgumentException("The path must be provided.", nameof(path));
            }

            return this.Read(FileSystemDocumentSource.Instance, path);
        }

        /// <summary>
        /// Reads the model whose main document is at the supplied path as <see cref="Read(string)"/> does,
        /// asynchronously.
        /// </summary>
        /// <param name="path">the path of the main <c>.melodymodeller</c> / <c>.capella</c> / <c>.aird</c> file</param>
        /// <param name="cancellationToken">the token that cancels the read</param>
        /// <returns>a task that completes with the read result</returns>
        public Task<XmiReaderResult> ReadAsync(string path, CancellationToken cancellationToken = default)
        {
            return this.ReadAsync(FileSystemDocumentSource.Instance, path, cancellationToken);
        }

        /// <summary>
        /// Reads the model whose main document is at the supplied path, transitively loading every
        /// referenced document that carries one of the supplied extensions into the same object graph
        /// before the single reference-resolution pass. Passing the union of both metamodel families
        /// (e.g. <c>.airdfragment</c> + <c>.capella</c> / <c>.capellafragment</c> for an <c>.aird</c>
        /// main document) co-loads the semantic model the diagrams point into, so their cross-metamodel
        /// <c>target</c> / <c>semanticElements</c> hrefs resolve to the co-loaded elements. References
        /// whose document carries none of the extensions (e.g. <c>platform:/plugin</c> tooling links)
        /// stay reported as unresolved.
        /// </summary>
        /// <param name="path">the path of the main document</param>
        /// <param name="referencedDocumentExtensions">
        /// the file extensions of the referenced documents to load transitively into the session
        /// </param>
        /// <returns>the read result</returns>
        public XmiReaderResult Read(string path, IReadOnlyCollection<string> referencedDocumentExtensions)
        {
            return this.Read(FileSystemDocumentSource.Instance, path, referencedDocumentExtensions);
        }

        /// <summary>
        /// Reads the model whose main document is at the supplied path as
        /// <see cref="Read(string, IReadOnlyCollection{string})"/> does, asynchronously.
        /// </summary>
        /// <param name="path">the path of the main document</param>
        /// <param name="referencedDocumentExtensions">
        /// the file extensions of the referenced documents to load transitively into the session
        /// </param>
        /// <param name="cancellationToken">the token that cancels the read</param>
        /// <returns>a task that completes with the read result</returns>
        public Task<XmiReaderResult> ReadAsync(string path, IReadOnlyCollection<string> referencedDocumentExtensions, CancellationToken cancellationToken = default)
        {
            return this.ReadAsync(FileSystemDocumentSource.Instance, path, referencedDocumentExtensions, cancellationToken);
        }

        /// <summary>
        /// Reads the model whose main document is at the supplied path in a document source, such as a
        /// <see cref="ZipDocumentSource"/>. It loads what <see cref="Read(string)"/> loads from disk: the
        /// fragment documents of the main document's family and the library projects it references,
        /// taken from the same source.
        /// </summary>
        /// <param name="source">the source the documents are read from</param>
        /// <param name="path">the path of the main document in the source</param>
        /// <returns>the read result</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="source"/> is <c>null</c></exception>
        /// <exception cref="FileNotFoundException">thrown when the source holds no document at <paramref name="path"/></exception>
        public XmiReaderResult Read(IDocumentSource source, string path)
        {
            CheckReadArguments(source, path);

            return this.Read(source, path, this.configuredFragmentExtensions ?? DeriveFragmentExtensions(path));
        }

        /// <summary>
        /// Reads the model whose main document is at the supplied path in a document source as
        /// <see cref="Read(IDocumentSource, string)"/> does, asynchronously.
        /// </summary>
        /// <param name="source">the source the documents are read from</param>
        /// <param name="path">the path of the main document in the source</param>
        /// <param name="cancellationToken">the token that cancels the read</param>
        /// <returns>a task that completes with the read result</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="source"/> is <c>null</c></exception>
        public Task<XmiReaderResult> ReadAsync(IDocumentSource source, string path, CancellationToken cancellationToken = default)
        {
            CheckReadArguments(source, path);

            return this.ReadAsync(source, path, this.configuredFragmentExtensions ?? DeriveFragmentExtensions(path), cancellationToken);
        }

        /// <summary>
        /// Reads the model whose main document is at the supplied path in a document source, transitively
        /// loading every referenced document of the supplied extensions from the same source, as
        /// <see cref="Read(string, IReadOnlyCollection{string})"/> does from disk.
        /// </summary>
        /// <param name="source">the source the documents are read from</param>
        /// <param name="path">the path of the main document in the source</param>
        /// <param name="referencedDocumentExtensions">
        /// the file extensions of the referenced documents to load transitively into the session
        /// </param>
        /// <returns>the read result</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="source"/> or <paramref name="referencedDocumentExtensions"/> is <c>null</c></exception>
        /// <exception cref="FileNotFoundException">thrown when the source holds no document at <paramref name="path"/></exception>
        public XmiReaderResult Read(IDocumentSource source, string path, IReadOnlyCollection<string> referencedDocumentExtensions)
        {
            CheckReadArguments(source, path, referencedDocumentExtensions);

            this.StartReading();

            try
            {
                var (mainPath, baseDirectory) = this.OpenModel(source, path);

                var loaded = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                var root = this.LoadDocument(source, mainPath, baseDirectory, loaded, isMain: true)!;

                // Transitively load every referenced document of the requested extensions into the same cache
                // before resolving, so an href whose target lives in another document resolves against the
                // merged object graph.
                var pending = new Queue<string>(this.DiscoverReferencedDocuments(source, baseDirectory, loaded, referencedDocumentExtensions, CancellationToken.None));
                while (pending.Count > 0)
                {
                    var documentPath = pending.Dequeue();
                    if (loaded.Contains(documentPath))
                    {
                        continue;
                    }

                    this.LoadDocument(source, documentPath, baseDirectory, loaded, isMain: false);

                    foreach (var referenced in this.DiscoverReferencedDocuments(source, baseDirectory, loaded, referencedDocumentExtensions, CancellationToken.None))
                    {
                        pending.Enqueue(referenced);
                    }
                }

                return this.BuildResult(root, this.referenceResolver.Resolve(this.cache), Path.GetFileName(mainPath), loaded.Count, mainPath);
            }
            finally
            {
                this.StopReading();
            }
        }

        /// <summary>
        /// Reads the model whose main document is at the supplied path in a document source as
        /// <see cref="Read(IDocumentSource, string, IReadOnlyCollection{string})"/> does, asynchronously.
        /// </summary>
        /// <param name="source">the source the documents are read from</param>
        /// <param name="path">the path of the main document in the source</param>
        /// <param name="referencedDocumentExtensions">
        /// the file extensions of the referenced documents to load transitively into the session
        /// </param>
        /// <param name="cancellationToken">the token that cancels the read</param>
        /// <returns>a task that completes with the read result</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="source"/> or <paramref name="referencedDocumentExtensions"/> is <c>null</c></exception>
        /// <exception cref="FileNotFoundException">thrown when the source holds no document at <paramref name="path"/></exception>
        /// <exception cref="InvalidOperationException">thrown when this reader is already reading</exception>
        /// <exception cref="OperationCanceledException">thrown when <paramref name="cancellationToken"/> is cancelled</exception>
        public async Task<XmiReaderResult> ReadAsync(IDocumentSource source, string path, IReadOnlyCollection<string> referencedDocumentExtensions, CancellationToken cancellationToken = default)
        {
            CheckReadArguments(source, path, referencedDocumentExtensions);

            this.StartReading();

            try
            {
                cancellationToken.ThrowIfCancellationRequested();

                var (mainPath, baseDirectory) = this.OpenModel(source, path);

                var loaded = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                var root = (await this.LoadDocumentAsync(source, mainPath, baseDirectory, loaded, isMain: true, cancellationToken).ConfigureAwait(false))!;

                await this.ScanReferencedProjectsAsync(cancellationToken).ConfigureAwait(false);

                var pending = new Queue<string>(this.DiscoverReferencedDocuments(source, baseDirectory, loaded, referencedDocumentExtensions, cancellationToken));
                while (pending.Count > 0)
                {
                    var documentPath = pending.Dequeue();
                    if (loaded.Contains(documentPath))
                    {
                        continue;
                    }

                    await this.LoadDocumentAsync(source, documentPath, baseDirectory, loaded, isMain: false, cancellationToken).ConfigureAwait(false);
                    await this.ScanReferencedProjectsAsync(cancellationToken).ConfigureAwait(false);

                    foreach (var referenced in this.DiscoverReferencedDocuments(source, baseDirectory, loaded, referencedDocumentExtensions, cancellationToken))
                    {
                        pending.Enqueue(referenced);
                    }
                }

                return this.BuildResult(root, this.referenceResolver.Resolve(this.cache, cancellationToken), Path.GetFileName(mainPath), loaded.Count, mainPath);
            }
            finally
            {
                this.StopReading();
            }
        }

        /// <summary>
        /// Reads a single XMI document from the supplied stream. A stream has no location, so referenced
        /// fragment documents cannot be discovered; use <see cref="Read(string)"/> to load a model that is
        /// split across fragment files.
        /// </summary>
        /// <param name="stream">the stream to read</param>
        /// <param name="documentName">the name of the document (used for diagnostics and source tracking)</param>
        /// <returns>the read result</returns>
        public XmiReaderResult Read(Stream stream, string documentName)
        {
            if (stream == null)
            {
                throw new ArgumentNullException(nameof(stream));
            }

            this.StartReading();

            try
            {
                this.cache.Clear();

                var root = this.ReadDocument(stream, documentName);

                return this.BuildResult(root, this.referenceResolver.Resolve(this.cache), documentName, 1, null);
            }
            finally
            {
                this.StopReading();
            }
        }

        /// <summary>
        /// Reads a single XMI document from the supplied stream as <see cref="Read(Stream, string)"/> does,
        /// asynchronously. The stream is left open.
        /// </summary>
        /// <param name="stream">the stream to read</param>
        /// <param name="documentName">the name of the document (used for diagnostics and source tracking)</param>
        /// <param name="cancellationToken">the token that cancels the read</param>
        /// <returns>a task that completes with the read result</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="stream"/> is <c>null</c></exception>
        /// <exception cref="InvalidOperationException">thrown when this reader is already reading</exception>
        /// <exception cref="OperationCanceledException">thrown when <paramref name="cancellationToken"/> is cancelled</exception>
        public async Task<XmiReaderResult> ReadAsync(Stream stream, string documentName, CancellationToken cancellationToken = default)
        {
            if (stream == null)
            {
                throw new ArgumentNullException(nameof(stream));
            }

            this.StartReading();

            try
            {
                cancellationToken.ThrowIfCancellationRequested();

                this.cache.Clear();

                var root = await this.ReadDocumentAsync(stream, documentName, cancellationToken).ConfigureAwait(false);

                await this.ScanReferencedProjectsAsync(cancellationToken).ConfigureAwait(false);

                return this.BuildResult(root, this.referenceResolver.Resolve(this.cache, cancellationToken), documentName, 1, null);
            }
            finally
            {
                this.StopReading();
            }
        }

        /// <summary>
        /// Checks the arguments of a read.
        /// </summary>
        /// <param name="source">the source the documents are read from</param>
        /// <param name="path">the path of the main document in the source</param>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="source"/> is <c>null</c></exception>
        /// <exception cref="ArgumentException">thrown when <paramref name="path"/> is <c>null</c> or empty</exception>
        private static void CheckReadArguments(IDocumentSource source, string path)
        {
            if (source == null)
            {
                throw new ArgumentNullException(nameof(source));
            }

            if (string.IsNullOrEmpty(path))
            {
                throw new ArgumentException("The path must be provided.", nameof(path));
            }
        }

        /// <summary>
        /// Checks the arguments of a read that follows references to documents with the supplied extensions.
        /// </summary>
        /// <param name="source">the source the documents are read from</param>
        /// <param name="path">the path of the main document in the source</param>
        /// <param name="referencedDocumentExtensions">the file extensions of the referenced documents to load</param>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="source"/> or <paramref name="referencedDocumentExtensions"/> is <c>null</c></exception>
        /// <exception cref="ArgumentException">thrown when <paramref name="path"/> is <c>null</c> or empty</exception>
        private static void CheckReadArguments(IDocumentSource source, string path, IReadOnlyCollection<string> referencedDocumentExtensions)
        {
            CheckReadArguments(source, path);

            if (referencedDocumentExtensions == null)
            {
                throw new ArgumentNullException(nameof(referencedDocumentExtensions));
            }
        }

        /// <summary>
        /// Marks the start of a read.
        /// </summary>
        /// <exception cref="InvalidOperationException">thrown when this reader is already reading</exception>
        private void StartReading()
        {
            if (Interlocked.CompareExchange(ref this.isReading, 1, 0) != 0)
            {
                throw new InvalidOperationException($"This reader is already reading a model, and it can only read one at a time. Use a reader for each read, for example from an {nameof(IXmiReaderFactory)}.");
            }
        }

        /// <summary>
        /// Marks the end of a read.
        /// </summary>
        private void StopReading()
        {
            Volatile.Write(ref this.isReading, 0);
        }

        /// <summary>
        /// Prepares the cache and the workspace registry for a model.
        /// </summary>
        /// <param name="source">the source the documents are read from</param>
        /// <param name="path">the path of the main document in the source</param>
        /// <returns>the absolute paths of the main document and of its directory</returns>
        /// <exception cref="FileNotFoundException">thrown when the source holds no document at <paramref name="path"/></exception>
        private (string MainPath, string BaseDirectory) OpenModel(IDocumentSource source, string path)
        {
            var mainPath = source.GetFullPath(path);
            var baseDirectory = source.GetDirectoryName(mainPath) ?? string.Empty;

            if (!source.FileExists(mainPath))
            {
                throw new FileNotFoundException($"No document was found at '{mainPath}'.", mainPath);
            }

            this.cache.Clear();

            // Anchor the workspace registry at the model's project folder, so platform:/resource library
            // hrefs resolve against its sibling projects and are named relative to it (matching the source
            // document the co-loaded library elements are tagged with).
            this.workspaceRegistry.SetAnchor(source, baseDirectory);

            return (mainPath, baseDirectory);
        }

        /// <summary>
        /// Parses a single XMI document from the stream into the cache (without clearing it or resolving
        /// references) and tags every element it contributes with <paramref name="documentName"/>.
        /// </summary>
        /// <param name="stream">the stream to read</param>
        /// <param name="documentName">the name recorded as the source document of the read elements</param>
        /// <returns>the root element of the document</returns>
        private IAurigaElement ReadDocument(Stream stream, string documentName)
        {
            // The name is what an XmlException gives as its source, so that a caller can tell which document it is about.
            using var xmlReader = XmlReader.Create(stream, CreateXmlReaderSettings(isAsync: false), documentName);

            xmlReader.MoveToContent();

            if (this.OpenDocument(xmlReader, documentName))
            {
                return this.ReadXmiWrapper(xmlReader, documentName);
            }

            var namespaceUri = xmlReader.NamespaceURI;
            var rootTypeKey = this.ResolveRootTypeKey(xmlReader, documentName);

            // Each generated reader records documentName as the read element's source and caches it under
            // its document-scoped key, so no post-hoc tagging pass is needed.
            return this.facade.QueryElement(xmlReader, documentName, namespaceUri, rootTypeKey);
        }

        /// <summary>
        /// Parses a single XMI document from the stream into the cache as <see cref="ReadDocument"/> does,
        /// asynchronously.
        /// </summary>
        /// <param name="stream">the stream to read</param>
        /// <param name="documentName">the name recorded as the source document of the read elements</param>
        /// <param name="cancellationToken">the token that cancels the read</param>
        /// <returns>a task that completes with the root element of the document</returns>
        private async Task<IAurigaElement> ReadDocumentAsync(Stream stream, string documentName, CancellationToken cancellationToken)
        {
            // The name is what an XmlException gives as its source, so that a caller can tell which document it is about.
            using var xmlReader = XmlReader.Create(stream, CreateXmlReaderSettings(isAsync: true), documentName);

            await xmlReader.MoveToContentAsync().ConfigureAwait(false);

            if (this.OpenDocument(xmlReader, documentName))
            {
                return await this.ReadXmiWrapperAsync(xmlReader, documentName, cancellationToken).ConfigureAwait(false);
            }

            var namespaceUri = xmlReader.NamespaceURI;
            var rootTypeKey = this.ResolveRootTypeKey(xmlReader, documentName);

            return await this.facade.QueryElementAsync(xmlReader, documentName, namespaceUri, rootTypeKey, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// Creates the settings a document is read with.
        /// </summary>
        /// <param name="isAsync">whether the document is read asynchronously</param>
        /// <returns>the settings</returns>
        private static XmlReaderSettings CreateXmlReaderSettings(bool isAsync)
        {
            return new XmlReaderSettings
            {
                Async = isAsync,
                IgnoreComments = true,
                IgnoreWhitespace = true,
                IgnoreProcessingInstructions = true,
                DtdProcessing = DtdProcessing.Prohibit,
                CloseInput = false,
            };
        }

        /// <summary>
        /// Checks that a document has a root element, and registers the namespaces that element declares.
        /// </summary>
        /// <param name="xmlReader">the reader positioned on the first content of the document</param>
        /// <param name="documentName">the name of the document (used for diagnostics)</param>
        /// <returns>
        /// true for an <c>xmi:XMI</c> element, in which an <c>.aird</c> wraps its typed top-level elements. It has
        /// no type of its own, so each child is read as a root into the shared graph and the first one is the
        /// document root
        /// </returns>
        /// <exception cref="InvalidDataException">the document has no root element</exception>
        private bool OpenDocument(XmlReader xmlReader, string documentName)
        {
            if (xmlReader.NodeType != XmlNodeType.Element)
            {
                throw new InvalidDataException($"The document '{documentName}' does not contain a root element.");
            }

            this.RegisterDocumentNamespaces(xmlReader);

            return xmlReader.NamespaceURI == XmiWrapperNamespace && xmlReader.LocalName == XmiWrapperLocalName;
        }

        /// <summary>
        /// Reads a multi-root <c>xmi:XMI</c> document: every top-level child is a typed element (keyed by
        /// its element name, like a single-root document's root), so each is dispatched to its generated
        /// reader and registered in the shared cache. The first child is returned as the document root; the
        /// rest are reachable through the cache and the read result's element index, and cross-references
        /// between them resolve on the second pass.
        /// </summary>
        /// <param name="xmlReader">the reader positioned on the <c>xmi:XMI</c> wrapper element</param>
        /// <param name="documentName">the name recorded as the source document of the read elements</param>
        /// <returns>the first top-level child element</returns>
        /// <exception cref="InvalidDataException">the wrapper contains no top-level elements</exception>
        private IAurigaElement ReadXmiWrapper(XmlReader xmlReader, string documentName)
        {
            IAurigaElement? firstRoot = null;

            if (!xmlReader.IsEmptyElement)
            {
                var wrapperDepth = xmlReader.Depth;

                while (xmlReader.Read())
                {
                    if (xmlReader.NodeType == XmlNodeType.EndElement && xmlReader.Depth == wrapperDepth)
                    {
                        break;
                    }

                    if (xmlReader.NodeType != XmlNodeType.Element)
                    {
                        continue;
                    }

                    var namespaceUri = xmlReader.NamespaceURI;
                    var typeKey = this.ResolveRootTypeKey(xmlReader, documentName);

                    // QueryElement reads the child's subtree; the reader is left on the child's end element,
                    // so the next Read() advances to the following sibling (or the wrapper's end element).
                    var element = this.facade.QueryElement(xmlReader, documentName, namespaceUri, typeKey);
                    firstRoot ??= element;
                }
            }

            return firstRoot ?? throw CreateNoTopLevelElementsException(documentName);
        }

        /// <summary>
        /// Reads a multi-root <c>xmi:XMI</c> document as <see cref="ReadXmiWrapper"/> does, asynchronously.
        /// </summary>
        /// <param name="xmlReader">the reader positioned on the <c>xmi:XMI</c> wrapper element</param>
        /// <param name="documentName">the name recorded as the source document of the read elements</param>
        /// <param name="cancellationToken">the token that cancels the read</param>
        /// <returns>a task that completes with the first top-level child element</returns>
        /// <exception cref="InvalidDataException">the wrapper contains no top-level elements</exception>
        private async Task<IAurigaElement> ReadXmiWrapperAsync(XmlReader xmlReader, string documentName, CancellationToken cancellationToken)
        {
            IAurigaElement? firstRoot = null;

            if (!xmlReader.IsEmptyElement)
            {
                var wrapperDepth = xmlReader.Depth;

                while (await xmlReader.ReadAsync().ConfigureAwait(false) && xmlReader.Depth > wrapperDepth)
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    if (xmlReader.NodeType != XmlNodeType.Element)
                    {
                        continue;
                    }

                    var namespaceUri = xmlReader.NamespaceURI;
                    var typeKey = this.ResolveRootTypeKey(xmlReader, documentName);

                    var element = await this.facade.QueryElementAsync(xmlReader, documentName, namespaceUri, typeKey, cancellationToken).ConfigureAwait(false);
                    firstRoot ??= element;
                }
            }

            return firstRoot ?? throw CreateNoTopLevelElementsException(documentName);
        }

        /// <summary>
        /// Creates the exception for an <c>xmi:XMI</c> document without elements.
        /// </summary>
        /// <param name="documentName">the name of the document</param>
        /// <returns>the exception to throw</returns>
        private static InvalidDataException CreateNoTopLevelElementsException(string documentName)
        {
            return new InvalidDataException($"The XMI document '{documentName}' contains no top-level elements.");
        }

        /// <summary>
        /// Loads the document at the supplied path into the cache. The main document's failures propagate;
        /// a fragment that is missing or fails to parse is logged and skipped so one bad fragment does not
        /// abort the load.
        /// </summary>
        /// <param name="source">the source the documents are read from</param>
        /// <param name="fullPath">the absolute path of the document</param>
        /// <param name="baseDirectory">the directory of the main document, used to name the source</param>
        /// <param name="loaded">the set of already-loaded document paths, to which this path is added</param>
        /// <param name="isMain">whether this is the model's main document</param>
        /// <returns>the root element of the document, or <c>null</c> when a fragment could not be loaded</returns>
        private IAurigaElement? LoadDocument(IDocumentSource source, string fullPath, string baseDirectory, HashSet<string> loaded, bool isMain)
        {
            loaded.Add(fullPath);

            if (!source.FileExists(fullPath))
            {
                this.logger.LogWarning("Referenced fragment document {Document} was not found", fullPath);
                return null;
            }

            var documentName = source.GetRelativePath(baseDirectory, fullPath);

            try
            {
                using var stream = source.OpenRead(fullPath);
                return this.ReadDocument(stream, documentName);
            }
            catch (Exception exception) when (!isMain && IsLimitedToDocument(exception))
            {
                this.logger.LogWarning(exception, "Failed to load fragment document {Document}", documentName);
                return null;
            }
        }

        /// <summary>
        /// Loads the document at the supplied path into the cache as <see cref="LoadDocument"/> does,
        /// asynchronously.
        /// </summary>
        /// <param name="source">the source the documents are read from</param>
        /// <param name="fullPath">the absolute path of the document</param>
        /// <param name="baseDirectory">the directory of the main document, used to name the source</param>
        /// <param name="loaded">the set of already-loaded document paths, to which this path is added</param>
        /// <param name="isMain">whether this is the model's main document</param>
        /// <param name="cancellationToken">the token that cancels the read</param>
        /// <returns>a task that completes with the root element of the document, or with <c>null</c> when a fragment could not be loaded</returns>
        private async Task<IAurigaElement?> LoadDocumentAsync(IDocumentSource source, string fullPath, string baseDirectory, HashSet<string> loaded, bool isMain, CancellationToken cancellationToken)
        {
            loaded.Add(fullPath);

            if (!source.FileExists(fullPath))
            {
                this.logger.LogWarning("Referenced fragment document {Document} was not found", fullPath);
                return null;
            }

            var documentName = source.GetRelativePath(baseDirectory, fullPath);

            try
            {
                var stream = await source.OpenReadAsync(fullPath, cancellationToken).ConfigureAwait(false);
                await using var closeStream = stream.ConfigureAwait(false);
                return await this.ReadDocumentAsync(stream, documentName, cancellationToken).ConfigureAwait(false);
            }
            catch (Exception exception) when (!isMain && IsLimitedToDocument(exception))
            {
                // A cancelled read is not a fragment that cannot be read, whatever exception it ended with.
                cancellationToken.ThrowIfCancellationRequested();

                this.logger.LogWarning(exception, "Failed to load fragment document {Document}", documentName);
                return null;
            }
        }

        /// <summary>
        /// Tells whether a fragment that failed to load can be left out, or the whole read has to stop.
        /// </summary>
        /// <param name="exception">the exception the fragment failed with</param>
        /// <returns>true when the fragment can be left out</returns>
        private static bool IsLimitedToDocument(Exception exception)
        {
            return exception is not InvalidModelException and not InsufficientExecutionStackException;
        }

        /// <summary>
        /// Finds the projects beside the model when an element refers to one of them, so that following and
        /// resolving the references does not have to read their descriptors synchronously.
        /// </summary>
        /// <param name="cancellationToken">the token that cancels the read</param>
        /// <returns>a task that completes when the projects are known</returns>
        private async Task ScanReferencedProjectsAsync(CancellationToken cancellationToken)
        {
            if (this.cache.AllElements.SelectMany(QueryReferences).Any(this.workspaceRegistry.NeedsSiblingScan))
            {
                await this.workspaceRegistry.ScanSiblingsAsync(cancellationToken).ConfigureAwait(false);
            }
        }

        /// <summary>
        /// Gets the references that were collected for an element.
        /// </summary>
        /// <param name="element">the element</param>
        /// <returns>the references, as they were collected</returns>
        private static IEnumerable<string> QueryReferences(IAurigaElement element)
        {
            return element.SingleValueReferencePropertyIdentifiers.Values
                .Concat(element.MultiValueReferencePropertyIdentifiers.Values.SelectMany(identifiers => identifiers));
        }

        /// <summary>
        /// Builds the read result after the references were resolved.
        /// </summary>
        /// <param name="root">the root element of the main document</param>
        /// <param name="unresolvedReferences">the references that could not be resolved</param>
        /// <param name="modelName">the model name used in diagnostics</param>
        /// <param name="documentCount">the number of documents loaded into the graph</param>
        /// <param name="documentPath">the absolute path of the main document, or <c>null</c> when it was read from a stream</param>
        /// <returns>the read result</returns>
        private XmiReaderResult BuildResult(IAurigaElement root, IReadOnlyList<UnresolvedReference> unresolvedReferences, string modelName, int documentCount, string? documentPath)
        {
            if (unresolvedReferences.Count > 0)
            {
                this.logger.LogWarning("{Count} references in {Model} could not be resolved", unresolvedReferences.Count, modelName);
            }

            this.logger.LogInformation("Read {Count} elements from {DocumentCount} document(s) of {Model}", this.cache.Count, documentCount, modelName);

            return new XmiReaderResult(root, this.BuildIndex(), unresolvedReferences, documentPath);
        }

        /// <summary>
        /// Scans every collected reference for cross-document <c>href</c> tokens and returns the absolute
        /// paths of the referenced fragment documents that have not yet been loaded. Each href is resolved
        /// relative to the directory of the document that owns it, so a fragment referencing another
        /// fragment (or referencing back to the main file) resolves correctly.
        /// </summary>
        /// <param name="source">the source the documents are read from</param>
        /// <param name="baseDirectory">the directory of the model's main document</param>
        /// <param name="loaded">the set of already-loaded document paths</param>
        /// <param name="fragmentExtensions">the fragment extensions followed in this session</param>
        /// <param name="cancellationToken">the token that cancels the read</param>
        /// <returns>the absolute paths of the not-yet-loaded referenced documents</returns>
        private IEnumerable<string> DiscoverReferencedDocuments(IDocumentSource source, string baseDirectory, HashSet<string> loaded, IReadOnlyCollection<string> fragmentExtensions, CancellationToken cancellationToken)
        {
            var documents = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var element in this.cache.AllElements)
            {
                cancellationToken.ThrowIfCancellationRequested();

                foreach (var token in element.SingleValueReferencePropertyIdentifiers.Values)
                {
                    this.AddReferencedDocument(source, element.SourceDocument, token, baseDirectory, loaded, documents, fragmentExtensions);
                }

                foreach (var tokens in element.MultiValueReferencePropertyIdentifiers.Values)
                {
                    foreach (var token in tokens)
                    {
                        this.AddReferencedDocument(source, element.SourceDocument, token, baseDirectory, loaded, documents, fragmentExtensions);
                    }
                }
            }

            return documents;
        }

        /// <summary>
        /// Adds the document referenced by a single <c>href</c> token to <paramref name="documents"/> when
        /// it is a not-yet-loaded reference into either a fragment of the session's family or — through the
        /// workspace registry — a <c>platform:/resource</c> library project. A library link is followed
        /// regardless of the session's fragment extensions: unlike the relative fragment hrefs (gated to
        /// avoid implicitly co-loading half the other metamodel family), it is an explicit cross-project
        /// reference whose target the model deliberately depends on. Intra-document references (a bare id),
        /// unregistered library projects, and other cross-document forms (<c>hlink://</c> rich text,
        /// <c>platform:/plugin</c> tooling links) are ignored — and stay reported as unresolved.
        /// </summary>
        /// <param name="source">the source the documents are read from</param>
        /// <param name="referringDocument">the document that owns the reference, whose directory the href
        /// path is resolved relative to</param>
        /// <param name="token">the collected reference token</param>
        /// <param name="baseDirectory">the directory of the model's main document</param>
        /// <param name="loaded">the set of already-loaded document paths</param>
        /// <param name="documents">the set the referenced document path is added to</param>
        /// <param name="fragmentExtensions">the fragment extensions followed in this session</param>
        private void AddReferencedDocument(IDocumentSource source, string? referringDocument, string token, string baseDirectory, HashSet<string> loaded, HashSet<string> documents, IReadOnlyCollection<string> fragmentExtensions)
        {
            var (documentPath, _) = HrefReference.Parse(token);
            if (documentPath.Length == 0)
            {
                return;
            }

            if (this.workspaceRegistry.TryResolveDocument(documentPath, out _, out var libraryPath))
            {
                if (!loaded.Contains(libraryPath))
                {
                    documents.Add(libraryPath);
                }

                return;
            }

            var canonical = this.workspaceRegistry.NameDocument(referringDocument, documentPath);

            if (!HasAnyExtension(canonical, fragmentExtensions))
            {
                return;
            }

            var fullPath = source.GetFullPath(source.Combine(baseDirectory, canonical));

            if (!loaded.Contains(fullPath))
            {
                documents.Add(fullPath);
            }
        }

        /// <summary>
        /// Derives the fragment extensions to follow from the main document's family: a Sirius
        /// <c>.aird</c> / <c>.airdfragment</c> session follows <c>.airdfragment</c>; every other document
        /// is a Capella semantic session and follows <c>.capellafragment</c>. Keeping the families apart
        /// matters because an <c>.aird</c> also hrefs into <c>.capellafragment</c> documents (its semantic
        /// targets), which must not be co-loaded implicitly.
        /// </summary>
        /// <param name="mainPath">the path of the main document</param>
        /// <returns>the fragment extensions to follow for this session</returns>
        private static string[] DeriveFragmentExtensions(string mainPath)
        {
            var extension = Path.GetExtension(mainPath);

            return AirdFamilyExtensions.Any(airdExtension => string.Equals(extension, airdExtension, StringComparison.OrdinalIgnoreCase))
                ? new[] { ".airdfragment" }
                : new[] { ".capellafragment" };
        }

        /// <summary>
        /// Whether the canonical document name ends with one of the supplied extensions, matched
        /// case-insensitively.
        /// </summary>
        /// <param name="canonical">the canonical document name</param>
        /// <param name="extensions">the extensions to match</param>
        /// <returns>true when the document carries one of the extensions</returns>
        private static bool HasAnyExtension(string canonical, IReadOnlyCollection<string> extensions)
        {
            return extensions.Any(extension => canonical.EndsWith(extension, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Registers every <c>xmlns</c> prefix-to-URI binding declared on the document with the facade, so
        /// an <c>xsi:type</c> prefix resolves for every element of the document.
        /// </summary>
        /// <param name="xmlReader">the reader positioned on the document root</param>
        private void RegisterDocumentNamespaces(XmlReader xmlReader)
        {
            // Capella declares every package namespace on the root element, so they are captured once here.
            if (xmlReader is IXmlNamespaceResolver resolver)
            {
                foreach (var binding in resolver.GetNamespacesInScope(XmlNamespaceScope.All))
                {
                    this.facade.RegisterNamespace(binding.Key, binding.Value);
                }
            }
        }

        /// <summary>
        /// Builds the package-qualified type key (<c>package:TypeName</c>) for the document root from its
        /// namespace URI and local name, since the root carries no <c>xsi:type</c> of its own.
        /// </summary>
        /// <param name="xmlReader">the reader positioned on the document root</param>
        /// <param name="documentName">the name of the document (used for diagnostics)</param>
        /// <returns>the package-qualified type key for the root element</returns>
        /// <exception cref="InvalidDataException">the root namespace is not a known package</exception>
        private string ResolveRootTypeKey(XmlReader xmlReader, string documentName)
        {
            if (!this.namespaceResolver.TryResolvePackage(xmlReader.NamespaceURI, out var package) || package == null)
            {
                throw new InvalidDataException($"The root namespace '{xmlReader.NamespaceURI}' of '{documentName}' is not a known package.");
            }

            return $"{package}:{xmlReader.LocalName}";
        }

        /// <summary>
        /// Builds the read result's <c>xmi:id</c>-to-element index from the populated cache, skipping any
        /// element that has no identifier.
        /// </summary>
        /// <returns>an index of every identified element keyed by its <c>xmi:id</c></returns>
        private IReadOnlyDictionary<string, IAurigaElement> BuildIndex()
        {
            var index = new Dictionary<string, IAurigaElement>(StringComparer.Ordinal);
            foreach (var element in this.cache.Values.Where(element => !string.IsNullOrEmpty(element.Id)))
            {
                index[element.Id!] = element;
            }

            return index;
        }
    }
}
