// ------------------------------------------------------------------------------------------------
// <copyright file="UserColorsPalette.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------

#nullable disable

namespace Auriga.Diagram.Viewpoint.Description
{
    /// <summary>
    /// Definition of the <c>UserColorsPalette</c> class.
    /// </summary>
    public partial class UserColorsPalette : Auriga.Core.AurigaElement, Auriga.Diagram.Viewpoint.Description.IUserColorsPalette
    {
        /// <summary>
        /// Gets the entries.
        /// </summary>
        public Auriga.Core.IContainerList<Auriga.Diagram.Viewpoint.Description.IUserColor> Entries => this.backingEntries ??= new Auriga.Core.ContainerList<Auriga.Diagram.Viewpoint.Description.IUserColor>(this);

        /// <summary>
        /// Backing field for <see cref="Entries"/>.
        /// </summary>
        private Auriga.Core.IContainerList<Auriga.Diagram.Viewpoint.Description.IUserColor> backingEntries;

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets the elements directly contained by this <c>UserColorsPalette</c>.
        /// </summary>
        /// <returns>the directly contained elements</returns>
        public override System.Collections.Generic.IEnumerable<Auriga.Core.IAurigaElement> QueryContainedElements()
        {
            foreach (var element in this.Entries)
            {
                yield return element;
            }
        }

        /// <summary>
        /// Removes an element from the containment property or list of this <c>UserColorsPalette</c> that holds it.
        /// </summary>
        /// <param name="element">the element to remove</param>
        /// <returns>true when it was found and removed</returns>
        internal override bool ReleaseContainedElement(Auriga.Core.IAurigaElement element)
        {
            return ReleaseFromList(this.backingEntries, element);
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
