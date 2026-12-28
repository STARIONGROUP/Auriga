// ------------------------------------------------------------------------------------------------
// <copyright file="XmiElementCache.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Xmi.Core.Cache
{
    using Auriga.Core;
    using System;
    using System.Collections.Generic;

    /// <summary>
    /// The default <see cref="IXmiElementCache"/>, backed by a dictionary keyed by <c>xmi:id</c>.
    /// </summary>
    public sealed class XmiElementCache : IXmiElementCache
    {
        /// <summary>
        /// The backing store of cached elements, keyed by <c>xmi:id</c> with ordinal comparison.
        /// </summary>
        private readonly Dictionary<string, IAurigaElement> elements = new Dictionary<string, IAurigaElement>(StringComparer.Ordinal);

        /// <summary>
        /// Every registered element, also one that is not in <see cref="elements"/>.
        /// </summary>
        private readonly List<IAurigaElement> allElements = new List<IAurigaElement>();

        /// <summary>
        /// The keys of which <see cref="elements"/> only has the first of several elements.
        /// </summary>
        private readonly HashSet<string> duplicateKeys = new HashSet<string>(StringComparer.Ordinal);

        /// <summary>
        /// Gets the number of elements in the cache.
        /// </summary>
        public int Count => this.elements.Count;

        /// <summary>
        /// Gets every cached <see cref="IAurigaElement"/>. Of the elements that have the same key, it only has
        /// the first.
        /// </summary>
        public IEnumerable<IAurigaElement> Values => this.elements.Values;

        /// <summary>
        /// Gets every <see cref="IAurigaElement"/> that was read, in the order in which they were registered:
        /// the <see cref="Values"/>, and the elements that cannot be looked up because they have no identifier
        /// or the key of an earlier element.
        /// </summary>
        public IEnumerable<IAurigaElement> AllElements => this.allElements;

        /// <summary>
        /// Registers the supplied <paramref name="element"/> under its document-scoped key
        /// (<see cref="IAurigaElement.SourceDocument"/><c>#</c><see cref="IAurigaElement.Id"/>).
        /// </summary>
        /// <param name="element">the element to cache</param>
        /// <returns>
        /// true when the element can be looked up; false when its identifier is null/empty or already present,
        /// and it is only one of the <see cref="AllElements"/>
        /// </returns>
        public bool TryAdd(IAurigaElement element)
        {
            if (element == null)
            {
                throw new ArgumentNullException(nameof(element));
            }

            this.allElements.Add(element);

            if (string.IsNullOrEmpty(element.Id))
            {
                return false;
            }

            var key = Key(element.SourceDocument, element.Id);

            if (this.elements.TryAdd(key, element))
            {
                return true;
            }

            this.duplicateKeys.Add(key);
            return false;
        }

        /// <summary>
        /// Looks up the element registered under the supplied document-scoped key.
        /// </summary>
        /// <param name="key">the document-scoped key (<c>documentName#id</c>), built with <see cref="Key"/></param>
        /// <param name="element">the resolved element, or <c>null</c> when not found</param>
        /// <returns>true when an element with the key is present</returns>
        public bool TryGetValue(string key, out IAurigaElement? element)
        {
            if (key == null)
            {
                throw new ArgumentNullException(nameof(key));
            }

            return this.elements.TryGetValue(key, out element);
        }

        /// <summary>
        /// Builds the document-scoped cache key (<c>documentName#id</c>) — the analogue of uml4net's
        /// <c>FullyQualifiedIdentifier</c>. Every element is cached under this key so an <c>href</c> that
        /// names another document resolves against the element that document contributed.
        /// </summary>
        /// <param name="documentName">the document the element belongs to (relative to the main file)</param>
        /// <param name="id">the bare <c>xmi:id</c> of the element</param>
        /// <returns>the document-scoped key</returns>
        public static string Key(string? documentName, string id)
        {
            return string.Concat(documentName, "#", id);
        }

        /// <summary>
        /// Determines whether more than one element was registered under the supplied document-scoped key, of
        /// which only the first can be looked up.
        /// </summary>
        /// <param name="key">the document-scoped key (<c>documentName#id</c>), built with <see cref="Key"/></param>
        /// <returns>true when the key is a duplicate</returns>
        public bool IsDuplicate(string key)
        {
            return this.duplicateKeys.Contains(key);
        }

        /// <summary>
        /// Removes every element from the cache.
        /// </summary>
        public void Clear()
        {
            this.elements.Clear();
            this.allElements.Clear();
            this.duplicateKeys.Clear();
        }
    }
}
