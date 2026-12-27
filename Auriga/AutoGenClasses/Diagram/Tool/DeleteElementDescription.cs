// ------------------------------------------------------------------------------------------------
// <copyright file="DeleteElementDescription.cs" company="Starion Group S.A.">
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

namespace Auriga.Diagram.Diagram.Description.Tool
{
    /// <summary>
    /// Tool that describes how to delete a ViewPointElement.
    /// </summary>
    public partial class DeleteElementDescription : Auriga.Core.AurigaElement, Auriga.Diagram.Diagram.Description.Tool.IDeleteElementDescription
    {
        /// <summary>
        /// The view that contains the ViewPointElement to delete.
        /// </summary>
        public Auriga.Diagram.Viewpoint.Description.Tool.IContainerViewVariable ContainerView
        {
            get => this.backingContainerView;
            set => this.SetContainedElement(ref this.backingContainerView, value);
        }

        /// <summary>
        /// Backing field for <see cref="ContainerView"/>.
        /// </summary>
        private Auriga.Diagram.Viewpoint.Description.Tool.IContainerViewVariable backingContainerView;

        /// <summary>
        /// Gets or sets the documentation.
        /// </summary>
        public string Documentation { get; set; } = "";

        /// <summary>
        /// The semantic element of the ViewPointElement to delete.
        /// </summary>
        public Auriga.Diagram.Viewpoint.Description.Tool.IElementDeleteVariable Element
        {
            get => this.backingElement;
            set => this.SetContainedElement(ref this.backingElement, value);
        }

        /// <summary>
        /// Backing field for <see cref="Element"/>.
        /// </summary>
        private Auriga.Diagram.Viewpoint.Description.Tool.IElementDeleteVariable backingElement;

        /// <summary>
        /// Gets or sets the element view.
        /// </summary>
        public Auriga.Diagram.Viewpoint.Description.Tool.IElementDeleteVariable ElementView
        {
            get => this.backingElementView;
            set => this.SetContainedElement(ref this.backingElementView, value);
        }

        /// <summary>
        /// Backing field for <see cref="ElementView"/>.
        /// </summary>
        private Auriga.Diagram.Viewpoint.Description.Tool.IElementDeleteVariable backingElementView;

        /// <summary>
        /// An expression used to define the selected elements after the tool execution.
        /// </summary>
        public string ElementsToSelect { get; set; } = "";

        /// <summary>
        /// Gets the filters.
        /// </summary>
        public Auriga.Core.IContainerList<Auriga.Diagram.Viewpoint.Description.Tool.IToolFilterDescription> Filters => this.backingFilters ??= new Auriga.Core.ContainerList<Auriga.Diagram.Viewpoint.Description.Tool.IToolFilterDescription>(this);

        /// <summary>
        /// Backing field for <see cref="Filters"/>.
        /// </summary>
        private Auriga.Core.IContainerList<Auriga.Diagram.Viewpoint.Description.Tool.IToolFilterDescription> backingFilters;

        /// <summary>
        /// If true then a refresh for the whole representation is executed after every execution of the tool.
        /// </summary>
        public bool? ForceRefresh { get; set; } = false;

        /// <summary>
        /// Gets or sets the hook.
        /// </summary>
        public Auriga.Diagram.Diagram.Description.Tool.IDeleteHook Hook
        {
            get => this.backingHook;
            set => this.SetContainedElement(ref this.backingHook, value);
        }

        /// <summary>
        /// Backing field for <see cref="Hook"/>.
        /// </summary>
        private Auriga.Diagram.Diagram.Description.Tool.IDeleteHook backingHook;

        /// <summary>
        /// The first operation.
        /// </summary>
        public Auriga.Diagram.Viewpoint.Description.Tool.IInitialOperation InitialOperation
        {
            get => this.backingInitialOperation;
            set => this.SetContainedElement(ref this.backingInitialOperation, value);
        }

        /// <summary>
        /// Backing field for <see cref="InitialOperation"/>.
        /// </summary>
        private Auriga.Diagram.Viewpoint.Description.Tool.IInitialOperation backingInitialOperation;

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
        /// Gets the elements directly contained by this <c>DeleteElementDescription</c>.
        /// </summary>
        /// <returns>the directly contained elements</returns>
        public override System.Collections.Generic.IEnumerable<Auriga.Core.IAurigaElement> QueryContainedElements()
        {
            if (this.ContainerView != null)
            {
                yield return this.ContainerView;
            }

            if (this.Element != null)
            {
                yield return this.Element;
            }

            if (this.ElementView != null)
            {
                yield return this.ElementView;
            }

            foreach (var element in this.Filters)
            {
                yield return element;
            }

            if (this.Hook != null)
            {
                yield return this.Hook;
            }

            if (this.InitialOperation != null)
            {
                yield return this.InitialOperation;
            }
        }

        /// <summary>
        /// Removes an element from the containment property or list of this <c>DeleteElementDescription</c> that holds it.
        /// </summary>
        /// <param name="element">the element to remove</param>
        /// <returns>true when it was found and removed</returns>
        internal override bool ReleaseContainedElement(Auriga.Core.IAurigaElement element)
        {
            return ReleaseFromProperty(ref this.backingContainerView, element)
                || ReleaseFromProperty(ref this.backingElement, element)
                || ReleaseFromProperty(ref this.backingElementView, element)
                || ReleaseFromList(this.backingFilters, element)
                || ReleaseFromProperty(ref this.backingHook, element)
                || ReleaseFromProperty(ref this.backingInitialOperation, element);
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
