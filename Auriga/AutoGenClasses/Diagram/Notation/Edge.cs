// ------------------------------------------------------------------------------------------------
// <copyright file="Edge.cs" company="Starion Group S.A.">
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

namespace Auriga.Diagram.Notation
{
    using System.Collections.Generic;
    using System.Linq;

    /// <summary>
    /// Definition of the <c>Edge</c> class.
    /// </summary>
    public partial class Edge : Auriga.Core.AurigaElement, Auriga.Diagram.Notation.IEdge
    {
        /// <summary>
        /// Gets or sets the bendpoints.
        /// </summary>
        public Auriga.Diagram.Notation.IBendpoints Bendpoints
        {
            get => this.backingBendpoints;
            set => this.SetContainedElement(ref this.backingBendpoints, value);
        }

        /// <summary>
        /// Backing field for <see cref="Bendpoints"/>.
        /// </summary>
        private Auriga.Diagram.Notation.IBendpoints backingBendpoints;

        /// <summary>
        /// Gets the diagram.
        /// </summary>
        public Auriga.Diagram.Notation.IDiagram Diagram_ => default;

        /// <summary>
        /// Gets or sets the element.
        /// </summary>
        public object Element { get; set; }

        /// <summary>
        /// Gets the mutable.
        /// </summary>
        public bool? Mutable => default;

        /// <summary>
        /// Gets the persisted children.
        /// </summary>
        public Auriga.Core.IContainerList<Auriga.Diagram.Notation.INode> PersistedChildren => this.backingPersistedChildren ??= new Auriga.Core.ContainerList<Auriga.Diagram.Notation.INode>(this);

        /// <summary>
        /// Backing field for <see cref="PersistedChildren"/>.
        /// </summary>
        private Auriga.Core.IContainerList<Auriga.Diagram.Notation.INode> backingPersistedChildren;

        /// <summary>
        /// Gets or sets the source.
        /// </summary>
        public Auriga.Diagram.Notation.IView Source { get; set; }

        /// <summary>
        /// Gets or sets the source anchor.
        /// </summary>
        public Auriga.Diagram.Notation.IAnchor SourceAnchor
        {
            get => this.backingSourceAnchor;
            set => this.SetContainedElement(ref this.backingSourceAnchor, value);
        }

        /// <summary>
        /// Backing field for <see cref="SourceAnchor"/>.
        /// </summary>
        private Auriga.Diagram.Notation.IAnchor backingSourceAnchor;

        /// <summary>
        /// Gets the source edges.
        /// </summary>
        public IEnumerable<Auriga.Diagram.Notation.IEdge> SourceEdges => Enumerable.Empty<Auriga.Diagram.Notation.IEdge>();

        /// <summary>
        /// Gets the styles.
        /// </summary>
        public Auriga.Core.IContainerList<Auriga.Diagram.Notation.IStyle> Styles => this.backingStyles ??= new Auriga.Core.ContainerList<Auriga.Diagram.Notation.IStyle>(this);

        /// <summary>
        /// Backing field for <see cref="Styles"/>.
        /// </summary>
        private Auriga.Core.IContainerList<Auriga.Diagram.Notation.IStyle> backingStyles;

        /// <summary>
        /// Gets or sets the target.
        /// </summary>
        public Auriga.Diagram.Notation.IView Target { get; set; }

        /// <summary>
        /// Gets or sets the target anchor.
        /// </summary>
        public Auriga.Diagram.Notation.IAnchor TargetAnchor
        {
            get => this.backingTargetAnchor;
            set => this.SetContainedElement(ref this.backingTargetAnchor, value);
        }

        /// <summary>
        /// Backing field for <see cref="TargetAnchor"/>.
        /// </summary>
        private Auriga.Diagram.Notation.IAnchor backingTargetAnchor;

        /// <summary>
        /// Gets the target edges.
        /// </summary>
        public IEnumerable<Auriga.Diagram.Notation.IEdge> TargetEdges => Enumerable.Empty<Auriga.Diagram.Notation.IEdge>();

        /// <summary>
        /// Gets the transient children.
        /// </summary>
        public IEnumerable<Auriga.Diagram.Notation.INode> TransientChildren => Enumerable.Empty<Auriga.Diagram.Notation.INode>();

        /// <summary>
        /// Gets or sets the type.
        /// </summary>
        public string Type { get; set; } = "";

        /// <summary>
        /// Gets or sets the visible.
        /// </summary>
        public bool? Visible { get; set; } = true;

        /// <summary>
        /// Gets the elements directly contained by this <c>Edge</c>.
        /// </summary>
        /// <returns>the directly contained elements</returns>
        public override System.Collections.Generic.IEnumerable<Auriga.Core.IAurigaElement> QueryContainedElements()
        {
            if (this.Bendpoints != null)
            {
                yield return this.Bendpoints;
            }

            foreach (var element in this.PersistedChildren)
            {
                yield return element;
            }

            if (this.SourceAnchor != null)
            {
                yield return this.SourceAnchor;
            }

            foreach (var element in this.Styles)
            {
                yield return element;
            }

            if (this.TargetAnchor != null)
            {
                yield return this.TargetAnchor;
            }

            foreach (var element in this.TransientChildren)
            {
                yield return element;
            }
        }

        /// <summary>
        /// Removes an element from the containment property or list of this <c>Edge</c> that holds it.
        /// </summary>
        /// <param name="element">the element to remove</param>
        /// <returns>true when it was found and removed</returns>
        internal override bool ReleaseContainedElement(Auriga.Core.IAurigaElement element)
        {
            return ReleaseFromProperty(ref this.backingBendpoints, element)
                || ReleaseFromList(this.backingPersistedChildren, element)
                || ReleaseFromProperty(ref this.backingSourceAnchor, element)
                || ReleaseFromList(this.backingStyles, element)
                || ReleaseFromProperty(ref this.backingTargetAnchor, element);
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
