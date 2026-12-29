// ------------------------------------------------------------------------------------------------
// <copyright file="IModelIndex.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Extensions
{
    using System.Collections.Generic;

    using Auriga.Core;

    /// <summary>
    /// Answers the questions about a whole model that one element cannot answer: which elements
    /// refer to an element, and which elements have a type. <see cref="ModelIndex"/> makes one.
    /// </summary>
    /// <remarks>
    /// Auriga does not calculate the derived features of the metamodel: the generated properties for them are
    /// always empty. Most of them are the other end of a reference, such as the traces that arrive at an
    /// element, and this index gives that other end without reading the whole model again.
    /// </remarks>
    public interface IModelIndex
    {
        /// <summary>
        /// Gets every element of the model: the roots and everything they contain, in the order of the
        /// documents.
        /// </summary>
        IReadOnlyList<IAurigaElement> Elements { get; }

        /// <summary>
        /// Gets the elements of the model that have a type.
        /// </summary>
        /// <typeparam name="T">the type, usually an interface of the metamodel</typeparam>
        /// <returns>the elements, in the order of the documents</returns>
        IReadOnlyList<T> QueryElements<T>()
            where T : class;

        /// <summary>
        /// Gets the elements that refer to an element through a reference that is not a containment, once for
        /// each such reference.
        /// </summary>
        /// <param name="target">the element that is referred to</param>
        /// <returns>the referring elements with the name of the property that refers</returns>
        IReadOnlyList<ElementReference> QueryReferences(IAurigaElement target);

        /// <summary>
        /// Gets the elements of a type that refer to an element through a property.
        /// </summary>
        /// <typeparam name="T">the type of the referring elements</typeparam>
        /// <param name="target">the element that is referred to</param>
        /// <param name="propertyName">the name of the referring property, such as <c>TargetElement</c></param>
        /// <returns>the referring elements</returns>
        IEnumerable<T> QueryReferencers<T>(IAurigaElement target, string propertyName)
            where T : class;
    }
}
