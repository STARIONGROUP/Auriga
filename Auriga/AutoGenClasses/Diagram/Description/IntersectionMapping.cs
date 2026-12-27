// ------------------------------------------------------------------------------------------------
// <copyright file="IntersectionMapping.cs" company="Starion Group S.A.">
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
    using System.Collections.Generic;

    /// <summary>
    /// Definition of the <c>IntersectionMapping</c> class.
    /// </summary>
    public partial class IntersectionMapping : Auriga.Core.AurigaElement, Auriga.Diagram.Table.Description.IIntersectionMapping
    {
        /// <summary>
        /// Gets the background conditional style.
        /// </summary>
        public Auriga.Core.IContainerList<Auriga.Diagram.Table.Description.IBackgroundConditionalStyle> BackgroundConditionalStyle => this.backingBackgroundConditionalStyle ??= new Auriga.Core.ContainerList<Auriga.Diagram.Table.Description.IBackgroundConditionalStyle>(this);

        /// <summary>
        /// Backing field for <see cref="BackgroundConditionalStyle"/>.
        /// </summary>
        private Auriga.Core.IContainerList<Auriga.Diagram.Table.Description.IBackgroundConditionalStyle> backingBackgroundConditionalStyle;

        /// <summary>
        /// Gets or sets the can edit.
        /// </summary>
        public string CanEdit { get; set; }

        /// <summary>
        /// Gets or sets the cell editor.
        /// </summary>
        public Auriga.Diagram.Table.Description.ICellEditorTool CellEditor
        {
            get => this.backingCellEditor;
            set => this.SetContainedElement(ref this.backingCellEditor, value);
        }

        /// <summary>
        /// Backing field for <see cref="CellEditor"/>.
        /// </summary>
        private Auriga.Diagram.Table.Description.ICellEditorTool backingCellEditor;

        /// <summary>
        /// Gets or sets the column finder expression.
        /// </summary>
        public string ColumnFinderExpression { get; set; }

        /// <summary>
        /// Gets or sets the column mapping.
        /// </summary>
        public Auriga.Diagram.Table.Description.IColumnMapping ColumnMapping { get; set; }

        /// <summary>
        /// Gets or sets the create.
        /// </summary>
        public Auriga.Diagram.Table.Description.ICreateCellTool Create
        {
            get => this.backingCreate;
            set => this.SetContainedElement(ref this.backingCreate, value);
        }

        /// <summary>
        /// Backing field for <see cref="Create"/>.
        /// </summary>
        private Auriga.Diagram.Table.Description.ICreateCellTool backingCreate;

        /// <summary>
        /// Gets or sets the default background.
        /// </summary>
        public Auriga.Diagram.Table.Description.IBackgroundStyleDescription DefaultBackground
        {
            get => this.backingDefaultBackground;
            set => this.SetContainedElement(ref this.backingDefaultBackground, value);
        }

        /// <summary>
        /// Backing field for <see cref="DefaultBackground"/>.
        /// </summary>
        private Auriga.Diagram.Table.Description.IBackgroundStyleDescription backingDefaultBackground;

        /// <summary>
        /// Gets or sets the default foreground.
        /// </summary>
        public Auriga.Diagram.Table.Description.IForegroundStyleDescription DefaultForeground
        {
            get => this.backingDefaultForeground;
            set => this.SetContainedElement(ref this.backingDefaultForeground, value);
        }

        /// <summary>
        /// Backing field for <see cref="DefaultForeground"/>.
        /// </summary>
        private Auriga.Diagram.Table.Description.IForegroundStyleDescription backingDefaultForeground;

        /// <summary>
        /// All details that can be created from this node.
        /// </summary>
        public List<Auriga.Diagram.Viewpoint.Description.Tool.IRepresentationCreationDescription> DetailDescriptions { get; } = new List<Auriga.Diagram.Viewpoint.Description.Tool.IRepresentationCreationDescription>();

        /// <summary>
        /// Gets or sets the direct edit.
        /// </summary>
        public Auriga.Diagram.Table.Description.ILabelEditTool DirectEdit
        {
            get => this.backingDirectEdit;
            set => this.SetContainedElement(ref this.backingDirectEdit, value);
        }

        /// <summary>
        /// Backing field for <see cref="DirectEdit"/>.
        /// </summary>
        private Auriga.Diagram.Table.Description.ILabelEditTool backingDirectEdit;

        /// <summary>
        /// Gets or sets the domain class.
        /// </summary>
        public string DomainClass { get; set; }

        /// <summary>
        /// Gets the foreground conditional style.
        /// </summary>
        public Auriga.Core.IContainerList<Auriga.Diagram.Table.Description.IForegroundConditionalStyle> ForegroundConditionalStyle => this.backingForegroundConditionalStyle ??= new Auriga.Core.ContainerList<Auriga.Diagram.Table.Description.IForegroundConditionalStyle>(this);

        /// <summary>
        /// Backing field for <see cref="ForegroundConditionalStyle"/>.
        /// </summary>
        private Auriga.Core.IContainerList<Auriga.Diagram.Table.Description.IForegroundConditionalStyle> backingForegroundConditionalStyle;

        /// <summary>
        /// The label used to display this viewpoint to the end-user.
        /// </summary>
        public string Label { get; set; }

        /// <summary>
        /// Gets or sets the label expression.
        /// </summary>
        public string LabelExpression { get; set; }

        /// <summary>
        /// Gets or sets the line finder expression.
        /// </summary>
        public string LineFinderExpression { get; set; }

        /// <summary>
        /// Gets the line mapping.
        /// </summary>
        public List<Auriga.Diagram.Table.Description.ILineMapping> LineMapping { get; } = new List<Auriga.Diagram.Table.Description.ILineMapping>();

        /// <summary>
        /// The identifier of this element. Must be unique. Changing this identifier will break existing user models which reference the old identifier.
        /// </summary>
        public string Name { get; set; } = "";

        /// <summary>
        /// All details that can be created from this node.
        /// </summary>
        public List<Auriga.Diagram.Viewpoint.Description.Tool.IRepresentationNavigationDescription> NavigationDescriptions { get; } = new List<Auriga.Diagram.Viewpoint.Description.Tool.IRepresentationNavigationDescription>();

        /// <summary>
        /// An expression guarding the effect if evaluated to false.
        /// </summary>
        public string PreconditionExpression { get; set; }

        /// <summary>
        /// Gets or sets the semantic candidates expression.
        /// </summary>
        public string SemanticCandidatesExpression { get; set; }

        /// <summary>
        /// The elements that are represented by this mapping.
        /// </summary>
        public string SemanticElements { get; set; }

        /// <summary>
        /// Gets or sets the use domain class.
        /// </summary>
        public bool UseDomainClass { get; set; } = false;

        /// <summary>
        /// Gets the elements directly contained by this <c>IntersectionMapping</c>.
        /// </summary>
        /// <returns>the directly contained elements</returns>
        public override System.Collections.Generic.IEnumerable<Auriga.Core.IAurigaElement> QueryContainedElements()
        {
            foreach (var element in this.BackgroundConditionalStyle)
            {
                yield return element;
            }

            if (this.CellEditor != null)
            {
                yield return this.CellEditor;
            }

            if (this.Create != null)
            {
                yield return this.Create;
            }

            if (this.DefaultBackground != null)
            {
                yield return this.DefaultBackground;
            }

            if (this.DefaultForeground != null)
            {
                yield return this.DefaultForeground;
            }

            if (this.DirectEdit != null)
            {
                yield return this.DirectEdit;
            }

            foreach (var element in this.ForegroundConditionalStyle)
            {
                yield return element;
            }
        }

        /// <summary>
        /// Removes an element from the containment property or list of this <c>IntersectionMapping</c> that holds it.
        /// </summary>
        /// <param name="element">the element to remove</param>
        /// <returns>true when it was found and removed</returns>
        internal override bool ReleaseContainedElement(Auriga.Core.IAurigaElement element)
        {
            return ReleaseFromList(this.backingBackgroundConditionalStyle, element)
                || ReleaseFromProperty(ref this.backingCellEditor, element)
                || ReleaseFromProperty(ref this.backingCreate, element)
                || ReleaseFromProperty(ref this.backingDefaultBackground, element)
                || ReleaseFromProperty(ref this.backingDefaultForeground, element)
                || ReleaseFromProperty(ref this.backingDirectEdit, element)
                || ReleaseFromList(this.backingForegroundConditionalStyle, element);
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
