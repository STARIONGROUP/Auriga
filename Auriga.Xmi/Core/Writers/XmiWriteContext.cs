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
        /// Gets the name of the document currently being written, relative to the model's main file
        /// (e.g. <c>sysmodel.capella</c> or <c>fragments/SA.capellafragment</c>).
        /// </summary>
        public string DocumentName { get; }

        /// <summary>
        /// Gets the absolute path of the folder the model's main file is written to, or <c>null</c> when it
        /// is not known.
        /// </summary>
        public string? MainDirectory { get; }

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
