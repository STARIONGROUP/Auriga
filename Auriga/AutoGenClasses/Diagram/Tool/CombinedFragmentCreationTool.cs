// ------------------------------------------------------------------------------------------------
// <copyright file="CombinedFragmentCreationTool.cs" company="Starion Group S.A.">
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
    /// Definition of the <c>CombinedFragmentCreationTool</c> class.
    /// </summary>
    public partial class CombinedFragmentCreationTool : Auriga.Core.AurigaElement, Auriga.Diagram.Sequence.Description.Tool.ICombinedFragmentCreationTool
    {
        /// <summary>
        /// The ContainerMapping to use.
        /// </summary>
        public List<Auriga.Diagram.Diagram.Description.IContainerMapping> ContainerMappings { get; } = new List<Auriga.Diagram.Diagram.Description.IContainerMapping>();

        /// <summary>
        /// Gets or sets the covered lifelines.
        /// </summary>
        public Auriga.Diagram.Sequence.Description.ICoveredLifelinesVariable CoveredLifelines
        {
            get => this.backingCoveredLifelines;
            set => this.SetContainedElement(ref this.backingCoveredLifelines, value);
        }

        /// <summary>
        /// Backing field for <see cref="CoveredLifelines"/>.
        /// </summary>
        private Auriga.Diagram.Sequence.Description.ICoveredLifelinesVariable backingCoveredLifelines;

        /// <summary>
        /// Gets or sets the documentation.
        /// </summary>
        public string Documentation { get; set; } = "";

        /// <summary>
        /// An expression used to define the selected elements after the tool execution.
        /// </summary>
        public string ElementsToSelect { get; set; } = "";

        /// <summary>
        /// All mappings that create views that are able to received a request to manage this creation
        /// </summary>
        public List<Auriga.Diagram.Diagram.Description.IAbstractNodeMapping> ExtraMappings { get; } = new List<Auriga.Diagram.Diagram.Description.IAbstractNodeMapping>();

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
        public Auriga.Diagram.Viewpoint.Description.Tool.IInitialNodeCreationOperation InitialOperation
        {
            get => this.backingInitialOperation;
            set => this.SetContainedElement(ref this.backingInitialOperation, value);
        }

        /// <summary>
        /// Backing field for <see cref="InitialOperation"/>.
        /// </summary>
        private Auriga.Diagram.Viewpoint.Description.Tool.IInitialNodeCreationOperation backingInitialOperation;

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
        /// The semantic element of the cicked view.
        /// </summary>
        public Auriga.Diagram.Diagram.Description.Tool.INodeCreationVariable Variable
        {
            get => this.backingVariable;
            set => this.SetContainedElement(ref this.backingVariable, value);
        }

        /// <summary>
        /// Backing field for <see cref="Variable"/>.
        /// </summary>
        private Auriga.Diagram.Diagram.Description.Tool.INodeCreationVariable backingVariable;

        /// <summary>
        /// The clicked view (instance of ViewPoint or ViewNodeContainer).
        /// </summary>
        public Auriga.Diagram.Viewpoint.Description.Tool.IContainerViewVariable ViewVariable
        {
            get => this.backingViewVariable;
            set => this.SetContainedElement(ref this.backingViewVariable, value);
        }

        /// <summary>
        /// Backing field for <see cref="ViewVariable"/>.
        /// </summary>
        private Auriga.Diagram.Viewpoint.Description.Tool.IContainerViewVariable backingViewVariable;

        /// <summary>
        /// Gets the elements directly contained by this <c>CombinedFragmentCreationTool</c>.
        /// </summary>
        /// <returns>the directly contained elements</returns>
        public override System.Collections.Generic.IEnumerable<Auriga.Core.IAurigaElement> QueryContainedElements()
        {
            if (this.CoveredLifelines != null)
            {
                yield return this.CoveredLifelines;
            }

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

            if (this.StartingEndPredecessor != null)
            {
                yield return this.StartingEndPredecessor;
            }

            if (this.Variable != null)
            {
                yield return this.Variable;
            }

            if (this.ViewVariable != null)
            {
                yield return this.ViewVariable;
            }
        }

        /// <summary>
        /// Removes an element from the containment property or list of this <c>CombinedFragmentCreationTool</c> that holds it.
        /// </summary>
        /// <param name="element">the element to remove</param>
        /// <returns>true when it was found and removed</returns>
        internal override bool ReleaseContainedElement(Auriga.Core.IAurigaElement element)
        {
            return ReleaseFromProperty(ref this.backingCoveredLifelines, element)
                || ReleaseFromList(this.backingFilters, element)
                || ReleaseFromProperty(ref this.backingFinishingEndPredecessor, element)
                || ReleaseFromProperty(ref this.backingInitialOperation, element)
                || ReleaseFromProperty(ref this.backingStartingEndPredecessor, element)
                || ReleaseFromProperty(ref this.backingVariable, element)
                || ReleaseFromProperty(ref this.backingViewVariable, element);
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
