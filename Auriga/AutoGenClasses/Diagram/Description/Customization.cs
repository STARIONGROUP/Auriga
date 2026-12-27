// ------------------------------------------------------------------------------------------------
// <copyright file="Customization.cs" company="Starion Group S.A.">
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
    /// Definition of the <c>Customization</c> class.
    /// </summary>
    public partial class Customization : Auriga.Core.AurigaElement, Auriga.Diagram.Viewpoint.Description.ICustomization
    {
        /// <summary>
        /// Gets the vsm element customizations.
        /// </summary>
        public Auriga.Core.IContainerList<Auriga.Diagram.Viewpoint.Description.IIVSMElementCustomization> VsmElementCustomizations => this.backingVsmElementCustomizations ??= new Auriga.Core.ContainerList<Auriga.Diagram.Viewpoint.Description.IIVSMElementCustomization>(this);

        /// <summary>
        /// Backing field for <see cref="VsmElementCustomizations"/>.
        /// </summary>
        private Auriga.Core.IContainerList<Auriga.Diagram.Viewpoint.Description.IIVSMElementCustomization> backingVsmElementCustomizations;

        /// <summary>
        /// Gets the elements directly contained by this <c>Customization</c>.
        /// </summary>
        /// <returns>the directly contained elements</returns>
        public override System.Collections.Generic.IEnumerable<Auriga.Core.IAurigaElement> QueryContainedElements()
        {
            foreach (var element in this.VsmElementCustomizations)
            {
                yield return element;
            }
        }

        /// <summary>
        /// Removes an element from the containment property or list of this <c>Customization</c> that holds it.
        /// </summary>
        /// <param name="element">the element to remove</param>
        /// <returns>true when it was found and removed</returns>
        internal override bool ReleaseContainedElement(Auriga.Core.IAurigaElement element)
        {
            return ReleaseFromList(this.backingVsmElementCustomizations, element);
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
