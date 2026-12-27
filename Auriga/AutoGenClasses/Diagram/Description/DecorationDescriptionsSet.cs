// ------------------------------------------------------------------------------------------------
// <copyright file="DecorationDescriptionsSet.cs" company="Starion Group S.A.">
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
    /// Definition of the <c>DecorationDescriptionsSet</c> class.
    /// </summary>
    public partial class DecorationDescriptionsSet : Auriga.Core.AurigaElement, Auriga.Diagram.Viewpoint.Description.IDecorationDescriptionsSet
    {
        /// <summary>
        /// Gets the decoration descriptions.
        /// </summary>
        public Auriga.Core.IContainerList<Auriga.Diagram.Viewpoint.Description.IDecorationDescription> DecorationDescriptions => this.backingDecorationDescriptions ??= new Auriga.Core.ContainerList<Auriga.Diagram.Viewpoint.Description.IDecorationDescription>(this);

        /// <summary>
        /// Backing field for <see cref="DecorationDescriptions"/>.
        /// </summary>
        private Auriga.Core.IContainerList<Auriga.Diagram.Viewpoint.Description.IDecorationDescription> backingDecorationDescriptions;

        /// <summary>
        /// Gets the elements directly contained by this <c>DecorationDescriptionsSet</c>.
        /// </summary>
        /// <returns>the directly contained elements</returns>
        public override System.Collections.Generic.IEnumerable<Auriga.Core.IAurigaElement> QueryContainedElements()
        {
            foreach (var element in this.DecorationDescriptions)
            {
                yield return element;
            }
        }

        /// <summary>
        /// Removes an element from the containment property or list of this <c>DecorationDescriptionsSet</c> that holds it.
        /// </summary>
        /// <param name="element">the element to remove</param>
        /// <returns>true when it was found and removed</returns>
        internal override bool ReleaseContainedElement(Auriga.Core.IAurigaElement element)
        {
            return ReleaseFromList(this.backingDecorationDescriptions, element);
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
