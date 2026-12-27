// ------------------------------------------------------------------------------------------------
// <copyright file="MessageCreationTool.cs" company="Starion Group S.A.">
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

namespace Auriga.Diagram.Sequence.Description.Tool
{
    using System.Collections.Generic;

    /// <summary>
    /// Definition of the <c>MessageCreationTool</c> class.
    /// </summary>
    public partial class MessageCreationTool : Auriga.Core.AurigaElement, Auriga.Diagram.Sequence.Description.Tool.IMessageCreationTool
    {
        /// <summary>
        /// The start precondition of the tool.
        /// </summary>
        public string ConnectionStartPrecondition { get; set; }

        /// <summary>
        /// Gets or sets the documentation.
        /// </summary>
        public string Documentation { get; set; } = "";

        /// <summary>
        /// All EdgeMappings used by this tool.
        /// </summary>
        public List<Auriga.Diagram.Diagram.Description.IEdgeMapping> EdgeMappings { get; } = new List<Auriga.Diagram.Diagram.Description.IEdgeMapping>();

        /// <summary>
        /// An expression used to define the selected elements after the tool execution.
        /// </summary>
        public string ElementsToSelect { get; set; } = "";

        /// <summary>
        /// All mappings that create views that are able to received a request to manage this creation
        /// </summary>
        public List<Auriga.Diagram.Diagram.Description.IDiagramElementMapping> ExtraSourceMappings { get; } = new List<Auriga.Diagram.Diagram.Description.IDiagramElementMapping>();

        /// <summary>
        /// All mappings that create views that are able to received a request to manage this creation
        /// </summary>
        public List<Auriga.Diagram.Diagram.Description.IDiagramElementMapping> ExtraTargetMappings { get; } = new List<Auriga.Diagram.Diagram.Description.IDiagramElementMapping>();

        /// <summary>
        /// Gets the filters.
        /// </summary>
        public Auriga.Core.IContainerList<Auriga.Diagram.Viewpoint.Description.Tool.IToolFilterDescription> Filters => this.backingFilters ??= new Auriga.Core.ContainerList<Auriga.Diagram.Viewpoint.Description.Tool.IToolFilterDescription>(this);

        /// <summary>
        /// Backing field for <see cref="Filters"/>.
        /// </summary>
        private Auriga.Core.IContainerList<Auriga.Diagram.Viewpoint.Description.Tool.IToolFilterDescription> backingFilters;

        /// <summary>
        /// Gets or sets the finishing end predecessor.
        /// </summary>
        public Auriga.Diagram.Sequence.Description.IMessageEndVariable FinishingEndPredecessor
        {
            get => this.backingFinishingEndPredecessor;
            set => this.SetContainedElement(ref this.backingFinishingEndPredecessor, value);
        }

        /// <summary>
        /// Backing field for <see cref="FinishingEndPredecessor"/>.
        /// </summary>
        private Auriga.Diagram.Sequence.Description.IMessageEndVariable backingFinishingEndPredecessor;

        /// <summary>
        /// If true then a refresh for the whole representation is executed after every execution of the tool.
        /// </summary>
        public bool? ForceRefresh { get; set; } = false;

        /// <summary>
        /// The path of the icon to display in the palette. If unset, the icon corresponding to the semantic element associated with the mapping will be displayed.
        /// </summary>
        public string IconPath { get; set; } = "";

        /// <summary>
        /// The first operation.
        /// </summary>
        public Auriga.Diagram.Viewpoint.Description.Tool.IInitEdgeCreationOperation InitialOperation
        {
            get => this.backingInitialOperation;
            set => this.SetContainedElement(ref this.backingInitialOperation, value);
        }

        /// <summary>
        /// Backing field for <see cref="InitialOperation"/>.
        /// </summary>
        private Auriga.Diagram.Viewpoint.Description.Tool.IInitEdgeCreationOperation backingInitialOperation;

        /// <summary>
        /// By default the elements to select are listed in the creation order. If true, the order is inverted.
        /// </summary>
        public bool? InverseSelectionOrder { get; set; } = false;

        /// <summary>
        /// The label used to display this viewpoint to the end-user.
        /// </summary>
        public string Label { get; set; }

        /// <summary>
        /// The identifier of this element. Must be unique. Changing this identifier will break existing user models which reference the old identifier.
        /// </summary>
        public string Name { get; set; } = "";

        /// <summary>
        /// The precondition of the tool.
        /// </summary>
        public string Precondition { get; set; } = "";

        /// <summary>
        /// The semantic element of the source view.
        /// </summary>
        public Auriga.Diagram.Diagram.Description.Tool.ISourceEdgeCreationVariable SourceVariable
        {
            get => this.backingSourceVariable;
            set => this.SetContainedElement(ref this.backingSourceVariable, value);
        }

        /// <summary>
        /// Backing field for <see cref="SourceVariable"/>.
        /// </summary>
        private Auriga.Diagram.Diagram.Description.Tool.ISourceEdgeCreationVariable backingSourceVariable;

        /// <summary>
        /// The source view (instance of EdgeTarget)
        /// </summary>
        public Auriga.Diagram.Diagram.Description.Tool.ISourceEdgeViewCreationVariable SourceViewVariable
        {
            get => this.backingSourceViewVariable;
            set => this.SetContainedElement(ref this.backingSourceViewVariable, value);
        }

        /// <summary>
        /// Backing field for <see cref="SourceViewVariable"/>.
        /// </summary>
        private Auriga.Diagram.Diagram.Description.Tool.ISourceEdgeViewCreationVariable backingSourceViewVariable;

        /// <summary>
        /// Gets or sets the starting end predecessor.
        /// </summary>
        public Auriga.Diagram.Sequence.Description.IMessageEndVariable StartingEndPredecessor
        {
            get => this.backingStartingEndPredecessor;
            set => this.SetContainedElement(ref this.backingStartingEndPredecessor, value);
        }

        /// <summary>
        /// Backing field for <see cref="StartingEndPredecessor"/>.
        /// </summary>
        private Auriga.Diagram.Sequence.Description.IMessageEndVariable backingStartingEndPredecessor;

        /// <summary>
        /// The semantic element of the target view.
        /// </summary>
        public Auriga.Diagram.Diagram.Description.Tool.ITargetEdgeCreationVariable TargetVariable
        {
            get => this.backingTargetVariable;
            set => this.SetContainedElement(ref this.backingTargetVariable, value);
        }

        /// <summary>
        /// Backing field for <see cref="TargetVariable"/>.
        /// </summary>
        private Auriga.Diagram.Diagram.Description.Tool.ITargetEdgeCreationVariable backingTargetVariable;

        /// <summary>
        /// The target view (instance of EdgeTarget)
        /// </summary>
        public Auriga.Diagram.Diagram.Description.Tool.ITargetEdgeViewCreationVariable TargetViewVariable
        {
            get => this.backingTargetViewVariable;
            set => this.SetContainedElement(ref this.backingTargetViewVariable, value);
        }

        /// <summary>
        /// Backing field for <see cref="TargetViewVariable"/>.
        /// </summary>
        private Auriga.Diagram.Diagram.Description.Tool.ITargetEdgeViewCreationVariable backingTargetViewVariable;

        /// <summary>
        /// Gets the elements directly contained by this <c>MessageCreationTool</c>.
        /// </summary>
        /// <returns>the directly contained elements</returns>
        public override System.Collections.Generic.IEnumerable<Auriga.Core.IAurigaElement> QueryContainedElements()
        {
            foreach (var element in this.Filters)
            {
                yield return element;
            }

            if (this.FinishingEndPredecessor != null)
            {
                yield return this.FinishingEndPredecessor;
            }

            if (this.InitialOperation != null)
            {
                yield return this.InitialOperation;
            }

            if (this.SourceVariable != null)
            {
                yield return this.SourceVariable;
            }

            if (this.SourceViewVariable != null)
            {
                yield return this.SourceViewVariable;
            }

            if (this.StartingEndPredecessor != null)
            {
                yield return this.StartingEndPredecessor;
            }

            if (this.TargetVariable != null)
            {
                yield return this.TargetVariable;
            }

            if (this.TargetViewVariable != null)
            {
                yield return this.TargetViewVariable;
            }
        }

        /// <summary>
        /// Removes an element from the containment property or list of this <c>MessageCreationTool</c> that holds it.
        /// </summary>
        /// <param name="element">the element to remove</param>
        /// <returns>true when it was found and removed</returns>
        internal override bool ReleaseContainedElement(Auriga.Core.IAurigaElement element)
        {
            return ReleaseFromList(this.backingFilters, element)
                || ReleaseFromProperty(ref this.backingFinishingEndPredecessor, element)
                || ReleaseFromProperty(ref this.backingInitialOperation, element)
                || ReleaseFromProperty(ref this.backingSourceVariable, element)
                || ReleaseFromProperty(ref this.backingSourceViewVariable, element)
                || ReleaseFromProperty(ref this.backingStartingEndPredecessor, element)
                || ReleaseFromProperty(ref this.backingTargetVariable, element)
                || ReleaseFromProperty(ref this.backingTargetViewVariable, element);
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
