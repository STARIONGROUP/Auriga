// ------------------------------------------------------------------------------------------------
// <copyright file="LabelEditTool.cs" company="Starion Group S.A.">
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

namespace Auriga.Diagram.Table.Description
{
    /// <summary>
    /// Definition of the <c>LabelEditTool</c> class.
    /// </summary>
    public partial class LabelEditTool : Auriga.Core.AurigaElement, Auriga.Diagram.Table.Description.ILabelEditTool
    {
        /// <summary>
        /// Gets or sets the first model operation.
        /// </summary>
        public Auriga.Diagram.Viewpoint.Description.Tool.IModelOperation FirstModelOperation
        {
            get => this.backingFirstModelOperation;
            set => this.SetContainedElement(ref this.backingFirstModelOperation, value);
        }

        /// <summary>
        /// Backing field for <see cref="FirstModelOperation"/>.
        /// </summary>
        private Auriga.Diagram.Viewpoint.Description.Tool.IModelOperation backingFirstModelOperation;

        /// <summary>
        /// The edit mask.
        /// </summary>
        public Auriga.Diagram.Viewpoint.Description.Tool.IEditMaskVariables Mask
        {
            get => this.backingMask;
            set => this.SetContainedElement(ref this.backingMask, value);
        }

        /// <summary>
        /// Backing field for <see cref="Mask"/>.
        /// </summary>
        private Auriga.Diagram.Viewpoint.Description.Tool.IEditMaskVariables backingMask;

        /// <summary>
        /// Gets the variables.
        /// </summary>
        public Auriga.Core.IContainerList<Auriga.Diagram.Table.Description.ITableVariable> Variables => this.backingVariables ??= new Auriga.Core.ContainerList<Auriga.Diagram.Table.Description.ITableVariable>(this);

        /// <summary>
        /// Backing field for <see cref="Variables"/>.
        /// </summary>
        private Auriga.Core.IContainerList<Auriga.Diagram.Table.Description.ITableVariable> backingVariables;

        /// <summary>
        /// Gets the elements directly contained by this <c>LabelEditTool</c>.
        /// </summary>
        /// <returns>the directly contained elements</returns>
        public override System.Collections.Generic.IEnumerable<Auriga.Core.IAurigaElement> QueryContainedElements()
        {
            if (this.FirstModelOperation != null)
            {
                yield return this.FirstModelOperation;
            }

            if (this.Mask != null)
            {
                yield return this.Mask;
            }

            foreach (var element in this.Variables)
            {
                yield return element;
            }
        }

        /// <summary>
        /// Removes an element from the containment property or list of this <c>LabelEditTool</c> that holds it.
        /// </summary>
        /// <param name="element">the element to remove</param>
        /// <returns>true when it was found and removed</returns>
        internal override bool ReleaseContainedElement(Auriga.Core.IAurigaElement element)
        {
            return ReleaseFromProperty(ref this.backingFirstModelOperation, element)
                || ReleaseFromProperty(ref this.backingMask, element)
                || ReleaseFromList(this.backingVariables, element);
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
