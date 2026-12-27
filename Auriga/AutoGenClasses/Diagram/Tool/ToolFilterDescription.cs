// ------------------------------------------------------------------------------------------------
// <copyright file="ToolFilterDescription.cs" company="Starion Group S.A.">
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

namespace Auriga.Diagram.Viewpoint.Description.Tool
{
    /// <summary>
    /// filter to hide a tool in UI based on preconditon evaluated when specified elements to listen are modified
    /// </summary>
    public partial class ToolFilterDescription : Auriga.Core.AurigaElement, Auriga.Diagram.Viewpoint.Description.Tool.IToolFilterDescription
    {
        /// <summary>
        /// The elements to listen by the filter.
        /// </summary>
        public string ElementsToListen { get; set; }

        /// <summary>
        /// Gets the listeners.
        /// </summary>
        public Auriga.Core.IContainerList<Auriga.Diagram.Viewpoint.Description.Tool.IFeatureChangeListener> Listeners => this.backingListeners ??= new Auriga.Core.ContainerList<Auriga.Diagram.Viewpoint.Description.Tool.IFeatureChangeListener>(this);

        /// <summary>
        /// Backing field for <see cref="Listeners"/>.
        /// </summary>
        private Auriga.Core.IContainerList<Auriga.Diagram.Viewpoint.Description.Tool.IFeatureChangeListener> backingListeners;

        /// <summary>
        /// The precondition of the filter.
        /// </summary>
        public string Precondition { get; set; }

        /// <summary>
        /// Gets the elements directly contained by this <c>ToolFilterDescription</c>.
        /// </summary>
        /// <returns>the directly contained elements</returns>
        public override System.Collections.Generic.IEnumerable<Auriga.Core.IAurigaElement> QueryContainedElements()
        {
            foreach (var element in this.Listeners)
            {
                yield return element;
            }
        }

        /// <summary>
        /// Removes an element from the containment property or list of this <c>ToolFilterDescription</c> that holds it.
        /// </summary>
        /// <param name="element">the element to remove</param>
        /// <returns>true when it was found and removed</returns>
        internal override bool ReleaseContainedElement(Auriga.Core.IAurigaElement element)
        {
            return ReleaseFromList(this.backingListeners, element);
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
