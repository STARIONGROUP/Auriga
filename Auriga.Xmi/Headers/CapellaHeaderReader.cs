// ------------------------------------------------------------------------------------------------
// <copyright file="CapellaHeaderReader.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Xmi.Headers
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Text.RegularExpressions;
    using System.Threading;
    using System.Threading.Tasks;
    using System.Xml;

    using Auriga.Extensions;
    using Auriga.Model.Libraries;
    using Auriga.Xmi.Core.Namespaces;
    using Auriga.Xmi.Model.AutoGenXmiReaders;

    /// <summary>
    /// The default <see cref="ICapellaHeaderReader"/>. It reads the root element's attributes and its
    /// <c>ownedExtensions</c>, and stops at the root's first other child: EMF writes a project's features
    /// in metamodel order, and <c>ownedExtensions</c> belongs to the root-most type, so every extension
    /// precedes the model content.
    /// </summary>
    /// <remarks>
    /// The read is asynchronous throughout, so a caller reading an upload does not block a thread on it.
    /// The reader is meant for documents from untrusted sources. DTD processing is prohibited, the size
    /// of the header and the element depth are bounded by <see cref="CapellaHeaderReaderSettings"/>, and
    /// the read can be cancelled between XML nodes. An instance holds no per-read state, so it can be shared between threads.
    /// </remarks>
    public sealed class CapellaHeaderReader : ICapellaHeaderReader
    {
        /// <summary>
        /// The prefix of the comment Capella writes before the root element, followed by its release.
        /// </summary>
        private const string CapellaVersionCommentPrefix = "Capella_Version_";

        /// <summary>
        /// The XML Schema instance namespace, which qualifies <c>xsi:type</c>.
        /// </summary>
        private const string XsiNamespace = "http://www.w3.org/2001/XMLSchema-instance";

        /// <summary>
        /// The XMI namespace, which qualifies <c>xmi:type</c>.
        /// </summary>
        private const string XmiNamespace = "http://www.omg.org/XMI";

        /// <summary>
        /// The Ecore package of the <c>Project</c> and <c>Library</c> root types.
        /// </summary>
        private const string ModellerPackage = "capellamodeller";

        /// <summary>
        /// The Ecore package of <c>ModelInformation</c>.
        /// </summary>
        private const string LibrariesPackage = "libraries";

        /// <summary>
        /// Matches the trailing version segment of a namespace URI (e.g. <c>/7.0.0</c>) and captures the
        /// version. Every repetition is anchored to a literal separator; the timeout is a backstop against
        /// a hostile URI.
        /// </summary>
        private static readonly Regex TrailingVersion = new Regex(@"/(\d+(?:\.\d+)*)/?$", RegexOptions.Compiled, TimeSpan.FromSeconds(1));

        /// <summary>
        /// The most characters the reader parses before the header is complete.
        /// </summary>
        private readonly long maxHeaderSize;

        /// <summary>
        /// The deepest element nesting the reader accepts.
        /// </summary>
        private readonly int maxElementDepth;

        /// <summary>
        /// Resolves the namespace URIs of the root and of <c>xsi:type</c> values to Ecore packages,
        /// matching other metamodel versions by their version-stripped URI.
        /// </summary>
        private readonly INamespaceResolver namespaceResolver = new NamespaceResolver(AutoGenNamespaceRegistry.NamespaceToPackage);

        /// <summary>
        /// Initializes a new instance of the <see cref="CapellaHeaderReader"/> class with the default
        /// <see cref="CapellaHeaderReaderSettings"/>.
        /// </summary>
        public CapellaHeaderReader()
            : this(new CapellaHeaderReaderSettings())
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CapellaHeaderReader"/> class. The settings are
        /// copied: changing them afterwards does not affect this reader.
        /// </summary>
        /// <param name="settings">the limits to enforce</param>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="settings"/> is <c>null</c></exception>
        /// <exception cref="ArgumentOutOfRangeException">thrown when a limit is not positive</exception>
        public CapellaHeaderReader(CapellaHeaderReaderSettings settings)
        {
            if (settings == null)
            {
                throw new ArgumentNullException(nameof(settings));
            }

            if (settings.MaxHeaderSize <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(settings), settings.MaxHeaderSize, "MaxHeaderSize must be positive.");
            }

            if (settings.MaxElementDepth <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(settings), settings.MaxElementDepth, "MaxElementDepth must be positive.");
            }

            this.maxHeaderSize = settings.MaxHeaderSize;
            this.maxElementDepth = settings.MaxElementDepth;
        }

        /// <summary>
        /// Reads the header of the Capella semantic document on the supplied stream, asynchronously. The
        /// stream is read from its current position and is left open.
        /// </summary>
        /// <param name="stream">the stream holding the document</param>
        /// <param name="cancellationToken">the token that cancels the read</param>
        /// <returns>a task that completes with the header</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="stream"/> is <c>null</c></exception>
        /// <exception cref="ReadLimitExceededException">thrown when elements are nested deeper than the configured limit</exception>
        /// <exception cref="InvalidDataException">thrown when the root is not a Capella project or library</exception>
        /// <exception cref="XmlException">thrown when the document is not well-formed XML, declares a DTD, or its header exceeds the configured size</exception>
        /// <exception cref="OperationCanceledException">thrown when <paramref name="cancellationToken"/> is cancelled</exception>
        public async Task<CapellaHeader> ReadAsync(Stream stream, CancellationToken cancellationToken = default)
        {
            if (stream == null)
            {
                throw new ArgumentNullException(nameof(stream));
            }

            cancellationToken.ThrowIfCancellationRequested();

            var xmlSettings = new XmlReaderSettings
            {
                Async = true,
                IgnoreWhitespace = true,
                IgnoreProcessingInstructions = true,
                DtdProcessing = DtdProcessing.Prohibit,
                MaxCharactersInDocument = this.maxHeaderSize,
                CloseInput = false,
            };

            using var reader = XmlReader.Create(stream, xmlSettings);

            var capellaVersion = await this.MoveToRootAsync(reader, cancellationToken).ConfigureAwait(false);

            var rootNamespace = reader.NamespaceURI;

            if (!this.namespaceResolver.TryResolvePackage(rootNamespace, out var package)
                || package != ModellerPackage
                || (reader.LocalName != "Project" && reader.LocalName != "Library"))
            {
                throw new InvalidDataException($"The root element '{reader.Name}' is not a Capella Project or Library.");
            }

            var kind = reader.LocalName == "Project" ? CapellaRootKind.Project : CapellaRootKind.Library;
            var id = reader.GetAttribute("id");
            var name = reader.GetAttribute("name");
            var summary = reader.GetAttribute("summary");
            var description = reader.GetAttribute("description");

            var versionMatch = TrailingVersion.Match(rootNamespace);
            var metamodelVersion = versionMatch.Success ? versionMatch.Groups[1].Value : null;
            var isRecognized = AutoGenNamespaceRegistry.NamespaceToPackage.ContainsKey(rootNamespace);

            var modelInformation = reader.IsEmptyElement
                ? null
                : await this.FindModelInformationAsync(reader, cancellationToken).ConfigureAwait(false);

            return new CapellaHeader(kind, id, name, summary, description, modelInformation, metamodelVersion, isRecognized, capellaVersion);
        }

        /// <summary>
        /// Takes the target out of a reference value as EMF writes it: an attribute carries
        /// <c>&lt;type&gt; &lt;uri&gt;</c> when the target lies in another document, and the URI alone
        /// otherwise.
        /// </summary>
        /// <param name="value">the attribute value, or <c>null</c></param>
        /// <returns>the URI, or <c>null</c> when <paramref name="value"/> is <c>null</c> or blank</returns>
        private static string? TargetOf(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return null;
            }

            var trimmed = value!.Trim();
            var space = trimmed.LastIndexOf(' ');

            return space < 0 ? trimmed : trimmed.Substring(space + 1);
        }

        /// <summary>
        /// Advances the reader to the root element, picking up Capella's version comment on the way.
        /// </summary>
        /// <param name="reader">the reader, at the start of the document</param>
        /// <param name="cancellationToken">the token that cancels the read</param>
        /// <returns>the Capella release named in the version comment, or <c>null</c> when there is none</returns>
        /// <exception cref="InvalidDataException">thrown when the document has no root element</exception>
        private async Task<string?> MoveToRootAsync(XmlReader reader, CancellationToken cancellationToken)
        {
            string? capellaVersion = null;

            while (await this.NextAsync(reader, cancellationToken).ConfigureAwait(false))
            {
                if (reader.NodeType == XmlNodeType.Element)
                {
                    return capellaVersion;
                }

                if (reader.NodeType == XmlNodeType.Comment && capellaVersion == null)
                {
                    var comment = (await reader.GetValueAsync().ConfigureAwait(false)).Trim();

                    if (comment.StartsWith(CapellaVersionCommentPrefix, StringComparison.Ordinal))
                    {
                        capellaVersion = comment.Substring(CapellaVersionCommentPrefix.Length);
                    }
                }
            }

            throw new InvalidDataException("The document does not contain a root element.");
        }

        /// <summary>
        /// Looks through the root's leading <c>ownedExtensions</c> for its <c>ModelInformation</c>, and
        /// stops at the first other child of the root.
        /// </summary>
        /// <param name="reader">the reader, on the root's start tag</param>
        /// <param name="cancellationToken">the token that cancels the read</param>
        /// <returns>the model information, or <c>null</c> when the root has none</returns>
        private async Task<CapellaModelInformation?> FindModelInformationAsync(XmlReader reader, CancellationToken cancellationToken)
        {
            var childDepth = reader.Depth + 1;

            if (!await this.NextAsync(reader, cancellationToken).ConfigureAwait(false))
            {
                return null;
            }

            while (reader.Depth >= childDepth)
            {
                if (reader.NodeType != XmlNodeType.Element)
                {
                    if (!await this.NextAsync(reader, cancellationToken).ConfigureAwait(false))
                    {
                        return null;
                    }

                    continue;
                }

                if (reader.LocalName != "ownedExtensions" || reader.NamespaceURI.Length != 0)
                {
                    return null;
                }

                if (this.IsOfType(reader, LibrariesPackage, "ModelInformation"))
                {
                    return await this.ReadModelInformationAsync(reader, cancellationToken).ConfigureAwait(false);
                }

                await this.SkipAsync(reader, cancellationToken).ConfigureAwait(false);
            }

            return null;
        }

        /// <summary>
        /// Reads a <c>ModelInformation</c> element.
        /// </summary>
        /// <param name="reader">the reader, on the element's start tag</param>
        /// <param name="cancellationToken">the token that cancels the read</param>
        /// <returns>the model information</returns>
        private async Task<CapellaModelInformation> ReadModelInformationAsync(XmlReader reader, CancellationToken cancellationToken)
        {
            var id = reader.GetAttribute("id");
            var references = new List<CapellaLibraryReference>();

            await this.ReadChildrenAsync(reader, cancellationToken, async () =>
            {
                if (reader.LocalName == "ownedReferences")
                {
                    references.Add(await this.ReadLibraryReferenceAsync(reader, cancellationToken).ConfigureAwait(false));
                }
                else
                {
                    await this.SkipAsync(reader, cancellationToken).ConfigureAwait(false);
                }
            }).ConfigureAwait(false);

            return new CapellaModelInformation(id, references);
        }

        /// <summary>
        /// Reads a <c>LibraryReference</c> element.
        /// </summary>
        /// <param name="reader">the reader, on the element's start tag</param>
        /// <param name="cancellationToken">the token that cancels the read</param>
        /// <returns>the library reference</returns>
        private async Task<CapellaLibraryReference> ReadLibraryReferenceAsync(XmlReader reader, CancellationToken cancellationToken)
        {
            var id = reader.GetAttribute("id");
            var library = TargetOf(reader.GetAttribute("library"));
            var policyLiteral = reader.GetAttribute("accessPolicy");

            AccessPolicy? accessPolicy = AccessPolicy.ReadOnly;

            if (policyLiteral != null)
            {
                accessPolicy = AccessPolicyProvider.TryParse(policyLiteral.AsSpan(), out var parsed) ? parsed : (AccessPolicy?)null;
            }

            await this.ReadChildrenAsync(reader, cancellationToken, async () =>
            {
                if (reader.LocalName == "library" && library == null)
                {
                    library = TargetOf(reader.GetAttribute("href"));
                }

                await this.SkipAsync(reader, cancellationToken).ConfigureAwait(false);
            }).ConfigureAwait(false);

            return new CapellaLibraryReference(id, library, accessPolicy);
        }

        /// <summary>
        /// Calls <paramref name="readChild"/> on each child element of the element the reader is on, and
        /// leaves the reader past that element's end tag. <paramref name="readChild"/> must leave the
        /// reader past the child it was called on.
        /// </summary>
        /// <param name="reader">the reader, on the element's start tag</param>
        /// <param name="cancellationToken">the token that cancels the read</param>
        /// <param name="readChild">reads the child element the reader is on</param>
        /// <returns>a task that completes when the element has been read</returns>
        private async Task ReadChildrenAsync(XmlReader reader, CancellationToken cancellationToken, Func<Task> readChild)
        {
            if (reader.IsEmptyElement)
            {
                await this.NextAsync(reader, cancellationToken).ConfigureAwait(false);
                return;
            }

            var depth = reader.Depth;

            if (!await this.NextAsync(reader, cancellationToken).ConfigureAwait(false))
            {
                return;
            }

            while (!(reader.NodeType == XmlNodeType.EndElement && reader.Depth == depth))
            {
                if (reader.NodeType == XmlNodeType.Element)
                {
                    await readChild().ConfigureAwait(false);
                }
                else if (!await this.NextAsync(reader, cancellationToken).ConfigureAwait(false))
                {
                    return;
                }
            }

            await this.NextAsync(reader, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// Moves the reader past the element it is on, node by node, so the limits and the cancellation
        /// apply inside the skipped content too.
        /// </summary>
        /// <param name="reader">the reader, on the element's start tag</param>
        /// <param name="cancellationToken">the token that cancels the read</param>
        /// <returns>a task that completes when the element has been passed</returns>
        private async Task SkipAsync(XmlReader reader, CancellationToken cancellationToken)
        {
            if (reader.IsEmptyElement)
            {
                await this.NextAsync(reader, cancellationToken).ConfigureAwait(false);
                return;
            }

            var depth = reader.Depth;

            while (await this.NextAsync(reader, cancellationToken).ConfigureAwait(false))
            {
                if (reader.NodeType == XmlNodeType.EndElement && reader.Depth == depth)
                {
                    await this.NextAsync(reader, cancellationToken).ConfigureAwait(false);
                    return;
                }
            }
        }

        /// <summary>
        /// Reads the next node, after checking for cancellation, and enforces the element depth limit.
        /// </summary>
        /// <param name="reader">the reader</param>
        /// <param name="cancellationToken">the token that cancels the read</param>
        /// <returns>a task that completes with true when a node was read; false at the end of the document</returns>
        /// <exception cref="ReadLimitExceededException">thrown when an element is nested too deeply</exception>
        private async Task<bool> NextAsync(XmlReader reader, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (!await reader.ReadAsync().ConfigureAwait(false))
            {
                return false;
            }

            if (reader.NodeType == XmlNodeType.Element && reader.Depth > this.maxElementDepth)
            {
                throw new ReadLimitExceededException(
                    nameof(CapellaHeaderReaderSettings.MaxElementDepth),
                    this.maxElementDepth,
                    $"The element '{reader.Name}' is nested {reader.Depth} levels deep, more than the {this.maxElementDepth} allowed by MaxElementDepth.");
            }

            return true;
        }

        /// <summary>
        /// Tells whether the element the reader is on declares, through <c>xsi:type</c> or
        /// <c>xmi:type</c>, the given type of the given Ecore package.
        /// </summary>
        /// <param name="reader">the reader, on the element</param>
        /// <param name="package">the Ecore package name</param>
        /// <param name="typeName">the type name</param>
        /// <returns>true when the element declares that type</returns>
        private bool IsOfType(XmlReader reader, string package, string typeName)
        {
            var type = reader.GetAttribute("type", XsiNamespace) ?? reader.GetAttribute("type", XmiNamespace);

            if (type == null)
            {
                return false;
            }

            var colon = type.IndexOf(':');

            if (colon < 0 || type.Substring(colon + 1) != typeName)
            {
                return false;
            }

            var namespaceUri = reader.LookupNamespace(type.Substring(0, colon));

            return namespaceUri != null
                && this.namespaceResolver.TryResolvePackage(namespaceUri, out var resolved)
                && resolved == package;
        }
    }
}
