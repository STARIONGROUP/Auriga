// ------------------------------------------------------------------------------------------------
// <copyright file="XmiReaderResult.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Xmi.Core.Readers
{
    using Auriga.Core;
    using System.Collections.Generic;

    using Auriga.Xmi.Core.ReferenceResolver;

    /// <summary>
    /// The outcome of reading an XMI document: the typed root element and every element that was read,
    /// with a by-identifier lookup, together with any references that could not be resolved.
    /// </summary>
    public sealed class XmiReaderResult
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="XmiReaderResult"/> class.
        /// </summary>
        /// <param name="root">the typed root element of the document</param>
        /// <param name="elements">every element read from the document, keyed by <c>xmi:id</c></param>
        /// <param name="unresolvedReferences">the references that could not be resolved (dangling references)</param>
        public XmiReaderResult(IAurigaElement root, IReadOnlyDictionary<string, IAurigaElement> elements, IReadOnlyList<UnresolvedReference> unresolvedReferences)
            : this(root, elements, unresolvedReferences, null)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="XmiReaderResult"/> class for a document that was
        /// read from a path.
        /// </summary>
        /// <param name="root">the typed root element of the document</param>
        /// <param name="elements">every element read from the document, keyed by <c>xmi:id</c></param>
        /// <param name="unresolvedReferences">the references that could not be resolved (dangling references)</param>
        /// <param name="documentPath">the absolute path of the main document in the source it was read from, or <c>null</c> when it has none</param>
        public XmiReaderResult(IAurigaElement root, IReadOnlyDictionary<string, IAurigaElement> elements, IReadOnlyList<UnresolvedReference> unresolvedReferences, string? documentPath)
        {
            this.Root = root;
            this.Elements = elements;
            this.UnresolvedReferences = unresolvedReferences;
            this.DocumentPath = documentPath;
        }

        /// <summary>
        /// Gets the typed root element of the document (a <c>capellamodeller::Project</c>).
        /// </summary>
        public IAurigaElement Root { get; }

        /// <summary>
        /// Gets every element read from the document, keyed by its <c>xmi:id</c>.
        /// </summary>
        public IReadOnlyDictionary<string, IAurigaElement> Elements { get; }

        /// <summary>
        /// Gets the references that could not be resolved because the referenced <c>xmi:id</c> was not
        /// found in the document (dangling references). Empty when every reference resolved.
        /// </summary>
        public IReadOnlyList<UnresolvedReference> UnresolvedReferences { get; }

        /// <summary>
        /// Gets the absolute path of the main document in the source it was read from: the file system, or
        /// the document source that was given. It is the file that was found when a folder was loaded, and
        /// <c>null</c> when the document was read from a stream.
        /// </summary>
        public string? DocumentPath { get; }
    }
}
