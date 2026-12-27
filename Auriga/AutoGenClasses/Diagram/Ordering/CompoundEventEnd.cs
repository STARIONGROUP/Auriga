// ------------------------------------------------------------------------------------------------
// <copyright file="CompoundEventEnd.cs" company="Starion Group S.A.">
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

namespace Auriga.Diagram.Sequence.Ordering
{
    /// <summary>
    /// Definition of the <c>CompoundEventEnd</c> class.
    /// </summary>
    public partial class CompoundEventEnd : Auriga.Core.AurigaElement, Auriga.Diagram.Sequence.Ordering.ICompoundEventEnd
    {
        /// <summary>
        /// Gets the event ends.
        /// </summary>
        public Auriga.Core.IContainerList<Auriga.Diagram.Sequence.Ordering.ISingleEventEnd> EventEnds => this.backingEventEnds ??= new Auriga.Core.ContainerList<Auriga.Diagram.Sequence.Ordering.ISingleEventEnd>(this);

        /// <summary>
        /// Backing field for <see cref="EventEnds"/>.
        /// </summary>
        private Auriga.Core.IContainerList<Auriga.Diagram.Sequence.Ordering.ISingleEventEnd> backingEventEnds;

        /// <summary>
        /// Gets or sets the semantic end.
        /// </summary>
        public object SemanticEnd { get; set; }

        /// <summary>
        /// Gets the elements directly contained by this <c>CompoundEventEnd</c>.
        /// </summary>
        /// <returns>the directly contained elements</returns>
        public override System.Collections.Generic.IEnumerable<Auriga.Core.IAurigaElement> QueryContainedElements()
        {
            foreach (var element in this.EventEnds)
            {
                yield return element;
            }
        }

        /// <summary>
        /// Removes an element from the containment property or list of this <c>CompoundEventEnd</c> that holds it.
        /// </summary>
        /// <param name="element">the element to remove</param>
        /// <returns>true when it was found and removed</returns>
        internal override bool ReleaseContainedElement(Auriga.Core.IAurigaElement element)
        {
            return ReleaseFromList(this.backingEventEnds, element);
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
