// ------------------------------------------------------------------------------------------------
// <copyright file="ElementPath.cs" company="Starion Group S.A.">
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

    using Auriga.Core;

    /// <summary>
    /// The path of an element in its model, for a person to read: the names of the elements that contain it
    /// and its own name, such as <c>/Model/Model/Logical Architecture/Structure/Controller</c>.
    /// </summary>
    public static class ElementPath
    {
        /// <summary>
        /// What stands in a path for an element without a name.
        /// </summary>
        public const string Unnamed = "[Unnamed element]";

        /// <summary>
        /// Gets the name of an element.
        /// </summary>
        /// <param name="element">the element</param>
        /// <returns>the name, or <c>null</c> when the element has none</returns>
        /// <exception cref="ArgumentNullException">the element is null</exception>
        public static string? NameOf(IAurigaElement element)
        {
            if (element == null)
            {
                throw new ArgumentNullException(nameof(element));
            }

            var name = element switch
            {
                Auriga.Model.Modellingcore.IAbstractNamedElement named => named.Name,
                Auriga.Model.Re.IReNamedElement named => named.Name,
                Auriga.Diagram.Viewpoint.IDRepresentationDescriptor descriptor => descriptor.Name,
                Auriga.Diagram.Viewpoint.IDRepresentationElement shown => shown.Name,
                Auriga.Diagram.Notation.IDiagram diagram => diagram.Name,
                _ => null,
            };

            return string.IsNullOrEmpty(name) ? null : name;
        }

        /// <summary>
        /// Gets the path of an element.
        /// </summary>
        /// <param name="element">the element</param>
        /// <returns>the path, which starts with a slash; an element without a name is <see cref="Unnamed"/></returns>
        /// <exception cref="ArgumentNullException">the element is null</exception>
        public static string Of(IAurigaElement element)
        {
            if (element == null)
            {
                throw new ArgumentNullException(nameof(element));
            }

            var names = new List<string>();

            for (IAurigaElement? current = element; current != null; current = current.Container)
            {
                names.Add(NameOf(current) ?? Unnamed);
            }

            names.Reverse();

            return "/" + string.Join("/", names);
        }
    }
}
