// ------------------------------------------------------------------------------------------------
// <copyright file="IXmiElementCache.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Xmi.Core.Cache
{
    using Auriga.Core;
    using System.Collections.Generic;

    /// <summary>
    /// The cache in which every <see cref="IAurigaElement"/> read from an XMI document is registered,
    /// keyed by its document-scoped key (<c>documentName#id</c>). The reader populates it on the first
    /// (instantiation) pass; the reference resolver reads it on the second pass to turn the collected
    /// references into object references, using the document component to resolve <c>href</c>s that name
    /// another document. This mirrors the <c>IXmiElementCache</c> of uml4net.
    /// </summary>
    public interface IXmiElementCache
    {
        /// <summary>
        /// Gets the number of elements in the cache.
        /// </summary>
        int Count { get; }

        /// <summary>
        /// Gets every cached <see cref="IAurigaElement"/>. Of the elements that have the same key, it only has
        /// the first.
        /// </summary>
        IEnumerable<IAurigaElement> Values { get; }

        /// <summary>
        /// Gets every <see cref="IAurigaElement"/> that was read, in the order in which they were registered:
        /// the <see cref="Values"/>, and the elements that cannot be looked up because they have no identifier
        /// or the key of an earlier element. The references of all of these are resolved. A cache that does
        /// not keep the other elements returns the <see cref="Values"/>.
        /// </summary>
        IEnumerable<IAurigaElement> AllElements => this.Values;

        /// <summary>
        /// Registers the supplied <paramref name="element"/> under its <see cref="IAurigaElement.Id"/>.
        /// </summary>
        /// <param name="element">the element to cache</param>
        /// <returns>
        /// true when the element can be looked up; false when its identifier is null/empty or already present,
        /// and it is only one of the <see cref="AllElements"/>
        /// </returns>
        bool TryAdd(IAurigaElement element);

        /// <summary>
        /// Looks up the element registered under the supplied document-scoped key
        /// (<c>documentName#id</c>).
        /// </summary>
        /// <param name="key">the document-scoped key of the element</param>
        /// <param name="element">the resolved element, or <c>null</c> when not found</param>
        /// <returns>true when an element with the key is present</returns>
        bool TryGetValue(string key, out IAurigaElement? element);

        /// <summary>
        /// Determines whether more than one element was registered under the supplied document-scoped key, of
        /// which only the first can be looked up.
        /// </summary>
        /// <param name="key">the document-scoped key (<c>documentName#id</c>)</param>
        /// <returns>true when the key is a duplicate; a cache that does not keep track of this returns false</returns>
        bool IsDuplicate(string key) => false;

        /// <summary>
        /// Removes every element from the cache.
        /// </summary>
        void Clear();
    }
}
