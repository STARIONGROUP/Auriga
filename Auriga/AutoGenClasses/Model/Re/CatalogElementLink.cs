// ------------------------------------------------------------------------------------------------
// <copyright file="CatalogElementLink.cs" company="Starion Group S.A.">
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

namespace Auriga.Model.Re
{
    using System.Collections.Generic;

    /// <summary>
    /// Definition of the <c>CatalogElementLink</c> class.
    /// </summary>
    public partial class CatalogElementLink : Auriga.Core.AurigaElement, Auriga.Model.Re.ICatalogElementLink
    {
        /// <summary>
        /// Gets or sets the origin.
        /// </summary>
        public Auriga.Model.Re.ICatalogElementLink Origin { get; set; }

        /// <summary>
        /// Gets the owned extensions.
        /// </summary>
        public Auriga.Core.IContainerList<Auriga.Model.Emde.IElementExtension> OwnedExtensions => this.backingOwnedExtensions ??= new Auriga.Core.ContainerList<Auriga.Model.Emde.IElementExtension>(this);

        /// <summary>
        /// Backing field for <see cref="OwnedExtensions"/>.
        /// </summary>
        private Auriga.Core.IContainerList<Auriga.Model.Emde.IElementExtension> backingOwnedExtensions;

        /// <summary>
        /// Gets or sets the source.
        /// </summary>
        public Auriga.Model.Re.ICatalogElement Source { get; set; }

        /// <summary>
        /// Gets or sets the suffixed.
        /// </summary>
        public bool? Suffixed { get; set; }

        /// <summary>
        /// Gets or sets the target.
        /// </summary>
        public object Target { get; set; }

        /// <summary>
        /// Gets the unsynchronized features.
        /// </summary>
        public List<string> UnsynchronizedFeatures { get; } = new List<string>();

        /// <summary>
        /// Gets the elements directly contained by this <c>CatalogElementLink</c>.
        /// </summary>
        /// <returns>the directly contained elements</returns>
        public override System.Collections.Generic.IEnumerable<Auriga.Core.IAurigaElement> QueryContainedElements()
        {
            foreach (var element in this.OwnedExtensions)
            {
                yield return element;
            }
        }

        /// <summary>
        /// Removes an element from the containment property or list of this <c>CatalogElementLink</c> that holds it.
        /// </summary>
        /// <param name="element">the element to remove</param>
        /// <returns>true when it was found and removed</returns>
        internal override bool ReleaseContainedElement(Auriga.Core.IAurigaElement element)
        {
            return ReleaseFromList(this.backingOwnedExtensions, element);
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
