// ------------------------------------------------------------------------------------------------
// <copyright file="ReDerivedExtensions.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Extensions
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    using Auriga.Model.Re;

    /// <summary>
    /// Calculates the derived features of the package <c>re</c>, the replicable elements of Capella. The
    /// generated properties for them are always empty, because Auriga holds a model as it is stored; these
    /// queries give what Capella shows for them.
    /// </summary>
    /// <remarks>
    /// There is one query for each derived feature, named <c>Query</c> and the name of the feature, on the
    /// interface that declares the feature. Both features have many values and give a sequence that is never
    /// <c>null</c>.
    /// </remarks>
    public static class ReDerivedExtensions
    {
        /// <summary>
        /// The elements of the model that belong to a catalog element
        /// (<c>CatalogElement.referencedElements</c>): the targets of its own links.
        /// </summary>
        /// <param name="element">the catalog element</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the targets, in the order of the links; a link without a target gives none</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="element"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<object> QueryReferencedElements(this ICatalogElement element, IModelIndex index)
        {
            Guard.NotNull(element, nameof(element));
            Guard.NotNull(index, nameof(index));

            return element.OwnedLinks.Select(link => link.Target).Where(target => target != null);
        }

        /// <summary>
        /// The catalog elements that were made from a catalog element
        /// (<c>CatalogElement.replicatedElements</c>): those that have it as their origin.
        /// </summary>
        /// <param name="element">the catalog element</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the catalog elements</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="element"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<ICatalogElement> QueryReplicatedElements(this ICatalogElement element, IModelIndex index)
        {
            Guard.NotNull(element, nameof(element));
            Guard.NotNull(index, nameof(index));

            return index.QueryReferencers<ICatalogElement>(element, nameof(ICatalogElement.Origin));
        }
    }
}
