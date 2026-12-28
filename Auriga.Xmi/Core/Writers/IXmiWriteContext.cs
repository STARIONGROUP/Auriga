// ------------------------------------------------------------------------------------------------
// <copyright file="IXmiWriteContext.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Xmi.Core.Writers
{
    using Auriga.Core;

    /// <summary>
    /// The per-document state threaded through a write. It carries the name of the document currently
    /// being written so a reference to an element in another document is serialized as a relative
    /// <c>href</c> rather than a bare <c>#id</c>.
    /// </summary>
    public interface IXmiWriteContext
    {
        /// <summary>
        /// Gets the name of the document currently being written, relative to the model's main file
        /// (e.g. <c>sysmodel.capella</c> or <c>fragments/SA.capellafragment</c>).
        /// </summary>
        string DocumentName { get; }

        /// <summary>
        /// Gets the name of the model's main document, or <c>null</c> when it is not known. It holds the
        /// elements for which neither they nor their containers have a document.
        /// </summary>
        string? MainDocument => null;

        /// <summary>
        /// Gets the absolute path of the folder the model's main file is written to, or <c>null</c> when it
        /// is not known. A document above that folder needs it to refer to one inside it.
        /// </summary>
        string? MainDirectory => null;

        /// <summary>
        /// Gets the path that refers to a document of a library project:
        /// <c>platform:/resource/&lt;projectName&gt;/&lt;path&gt;</c>.
        /// </summary>
        /// <param name="documentName">the name of the document, relative to the model's main file</param>
        /// <returns>the URL-encoded path, or <c>null</c> when the document is not known to be in another project</returns>
        string? QueryLibraryPath(string documentName) => null;

        /// <summary>
        /// Gets the prefix that stands for a namespace in the document being written. Two namespaces never
        /// have the same prefix, although several packages of Sirius ask for <c>description</c>.
        /// </summary>
        /// <param name="namespaceUri">the URI of the namespace</param>
        /// <param name="preferredPrefix">the prefix to use when it does not stand for another namespace</param>
        /// <returns>the prefix</returns>
        string QueryPrefix(string namespaceUri, string preferredPrefix) => preferredPrefix;

        /// <summary>
        /// Gets the writer of an element of any metamodel, which knows the type to write for a reference to
        /// that element.
        /// </summary>
        /// <param name="element">the element, which can be in another document</param>
        /// <returns>the writer, or <c>null</c> when the context does not know one</returns>
        IXmiElementWriter? QueryWriter(IAurigaElement element) => null;
    }
}
