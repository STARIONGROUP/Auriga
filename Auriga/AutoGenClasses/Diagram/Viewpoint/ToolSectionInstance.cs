// ------------------------------------------------------------------------------------------------
// <copyright file="ToolSectionInstance.cs" company="Starion Group S.A.">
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

namespace Auriga.Diagram.Viewpoint
{
    /// <summary>
    /// Definition of the <c>ToolSectionInstance</c> class.
    /// </summary>
    public partial class ToolSectionInstance : Auriga.Core.AurigaElement, Auriga.Diagram.Viewpoint.IToolSectionInstance
    {
        /// <summary>
        /// Gets or sets the enabled.
        /// </summary>
        public bool? Enabled { get; set; } = true;

        /// <summary>
        /// Gets or sets the filtered.
        /// </summary>
        public bool? Filtered { get; set; }

        /// <summary>
        /// Gets or sets the section.
        /// </summary>
        public object Section { get; set; }

        /// <summary>
        /// Gets the sub sections.
        /// </summary>
        public Auriga.Core.IContainerList<Auriga.Diagram.Viewpoint.IToolSectionInstance> SubSections => this.backingSubSections ??= new Auriga.Core.ContainerList<Auriga.Diagram.Viewpoint.IToolSectionInstance>(this);

        /// <summary>
        /// Backing field for <see cref="SubSections"/>.
        /// </summary>
        private Auriga.Core.IContainerList<Auriga.Diagram.Viewpoint.IToolSectionInstance> backingSubSections;

        /// <summary>
        /// Gets or sets the tool entry.
        /// </summary>
        public Auriga.Diagram.Viewpoint.Description.Tool.IToolEntry ToolEntry { get; set; }

        /// <summary>
        /// Gets the tools.
        /// </summary>
        public Auriga.Core.IContainerList<Auriga.Diagram.Viewpoint.IToolInstance> Tools => this.backingTools ??= new Auriga.Core.ContainerList<Auriga.Diagram.Viewpoint.IToolInstance>(this);

        /// <summary>
        /// Backing field for <see cref="Tools"/>.
        /// </summary>
        private Auriga.Core.IContainerList<Auriga.Diagram.Viewpoint.IToolInstance> backingTools;

        /// <summary>
        /// Gets or sets the visible.
        /// </summary>
        public bool? Visible { get; set; }

        /// <summary>
        /// Gets the elements directly contained by this <c>ToolSectionInstance</c>.
        /// </summary>
        /// <returns>the directly contained elements</returns>
        public override System.Collections.Generic.IEnumerable<Auriga.Core.IAurigaElement> QueryContainedElements()
        {
            foreach (var element in this.SubSections)
            {
                yield return element;
            }

            foreach (var element in this.Tools)
            {
                yield return element;
            }
        }

        /// <summary>
        /// Removes an element from the containment property or list of this <c>ToolSectionInstance</c> that holds it.
        /// </summary>
        /// <param name="element">the element to remove</param>
        /// <returns>true when it was found and removed</returns>
        internal override bool ReleaseContainedElement(Auriga.Core.IAurigaElement element)
        {
            return ReleaseFromList(this.backingSubSections, element)
                || ReleaseFromList(this.backingTools, element);
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
