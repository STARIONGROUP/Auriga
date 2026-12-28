// ------------------------------------------------------------------------------------------------
// <copyright file="XmiWriteContext.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Xmi.Core.Writers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    using Auriga.Core;

    /// <summary>
    /// The default <see cref="IXmiWriteContext"/> implementation.
    /// </summary>
    public sealed class XmiWriteContext : IXmiWriteContext
    {
        /// <summary>
        /// The folders of the library projects, relative to the main file and ending with a slash, each with
        /// the <c>platform:/resource/&lt;projectName&gt;/</c> path that refers to it.
        /// </summary>
        private readonly IReadOnlyDictionary<string, string>? libraryFolders;

        /// <summary>
        /// The facade that knows the writers of every metamodel, or <c>null</c>.
        /// </summary>
        private readonly IXmiElementWriterFacade? facade;

        /// <summary>
        /// The prefixes that are used in the document, by the URI of the namespace they stand for.
        /// </summary>
        private readonly Dictionary<string, string> prefixes = new Dictionary<string, string>(StringComparer.Ordinal);

        /// <summary>
        /// The prefixes that already stand for a namespace. The first two are used by every document.
        /// </summary>
        private readonly HashSet<string> usedPrefixes = new HashSet<string>(StringComparer.Ordinal) { "xmi", "xsi" };

        /// <summary>
        /// Initializes a new instance of the <see cref="XmiWriteContext"/> class.
        /// </summary>
        /// <param name="documentName">the document currently being written, relative to the main file</param>
        public XmiWriteContext(string documentName)
            : this(documentName, null)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="XmiWriteContext"/> class.
        /// </summary>
        /// <param name="documentName">the document currently being written, relative to the main file</param>
        /// <param name="mainDirectory">the absolute path of the folder the main file is written to, or <c>null</c></param>
        public XmiWriteContext(string documentName, string? mainDirectory)
            : this(documentName, mainDirectory, null)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="XmiWriteContext"/> class.
        /// </summary>
        /// <param name="documentName">the document currently being written, relative to the main file</param>
        /// <param name="mainDirectory">the absolute path of the folder the main file is written to, or <c>null</c></param>
        /// <param name="libraryFolders">
        /// the folders of the library projects, relative to the main file and ending with a slash, each with the
        /// <c>platform:/resource/&lt;projectName&gt;/</c> path that refers to it, or <c>null</c>
        /// </param>
        public XmiWriteContext(string documentName, string? mainDirectory, IReadOnlyDictionary<string, string>? libraryFolders)
        {
            this.DocumentName = documentName ?? throw new ArgumentNullException(nameof(documentName));
            this.MainDirectory = mainDirectory;
            this.libraryFolders = libraryFolders;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="XmiWriteContext"/> class.
        /// </summary>
        /// <param name="documentName">the document currently being written, relative to the main file</param>
        /// <param name="mainDirectory">the absolute path of the folder the main file is written to, or <c>null</c></param>
        /// <param name="libraryFolders">the folders of the library projects, with the paths that refer to them, or <c>null</c></param>
        /// <param name="facade">the facade that knows the writers of every metamodel</param>
        /// <param name="mainDocument">the name of the model's main document, or <c>null</c></param>
        internal XmiWriteContext(string documentName, string? mainDirectory, IReadOnlyDictionary<string, string>? libraryFolders, IXmiElementWriterFacade facade, string? mainDocument)
            : this(documentName, mainDirectory, libraryFolders)
        {
            this.facade = facade;
            this.MainDocument = mainDocument;
        }

        /// <summary>
        /// Gets the name of the document currently being written, relative to the model's main file
        /// (e.g. <c>sysmodel.capella</c> or <c>fragments/SA.capellafragment</c>).
        /// </summary>
        public string DocumentName { get; }

        /// <summary>
        /// Gets the name of the model's main document, or <c>null</c> when it is not known. It holds the
        /// elements for which neither they nor their containers have a document.
        /// </summary>
        public string? MainDocument { get; }

        /// <summary>
        /// Gets the absolute path of the folder the model's main file is written to, or <c>null</c> when it
        /// is not known.
        /// </summary>
        public string? MainDirectory { get; }

        /// <summary>
        /// Gets the namespaces that are used in the document, each with its prefix.
        /// </summary>
        internal IReadOnlyDictionary<string, string> Prefixes => this.prefixes;

        /// <summary>
        /// Gets the prefix that stands for a namespace in the document being written. When the preferred prefix
        /// already stands for another namespace, a number is added to it, as EMF does: <c>description_1</c>.
        /// </summary>
        /// <param name="namespaceUri">the URI of the namespace</param>
        /// <param name="preferredPrefix">the prefix to use when it does not stand for another namespace</param>
        /// <returns>the prefix</returns>
        public string QueryPrefix(string namespaceUri, string preferredPrefix)
        {
            if (this.prefixes.TryGetValue(namespaceUri, out var prefix))
            {
                return prefix;
            }

            prefix = preferredPrefix;
            var number = 0;

            while (!this.usedPrefixes.Add(prefix))
            {
                number++;
                prefix = $"{preferredPrefix}_{number}";
            }

            this.prefixes[namespaceUri] = prefix;
            return prefix;
        }

        /// <summary>
        /// Gets the writer of an element of any metamodel, which knows the type to write for a reference to
        /// that element.
        /// </summary>
        /// <param name="element">the element, which can be in another document</param>
        /// <returns>the writer, or <c>null</c> when the context does not know one</returns>
        public IXmiElementWriter? QueryWriter(IAurigaElement element)
        {
            return this.facade != null && this.facade.CanWrite(element) ? this.facade.ResolveWriter(element) : null;
        }

        /// <summary>
        /// Gets the path that refers to a document of a library project:
        /// <c>platform:/resource/&lt;projectName&gt;/&lt;path&gt;</c>.
        /// </summary>
        /// <param name="documentName">the name of the document, relative to the model's main file</param>
        /// <returns>
        /// the URL-encoded path, or <c>null</c> when the document is not in a known library project, or is in
        /// the same one as the document being written
        /// </returns>
        public string? QueryLibraryPath(string documentName)
        {
            var folder = this.libraryFolders?.Keys
                .Where(candidate => documentName.StartsWith(candidate, StringComparison.Ordinal))
                .OrderByDescending(candidate => candidate.Length)
                .FirstOrDefault();

            if (folder == null || this.DocumentName.StartsWith(folder, StringComparison.Ordinal))
            {
                return null;
            }

            return this.libraryFolders![folder] + string.Join("/", documentName.Substring(folder.Length).Split('/').Select(Uri.EscapeDataString));
        }
    }
}
