// ------------------------------------------------------------------------------------------------
// <copyright file="Shape.cs" company="Starion Group S.A.">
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
    /// Definition of the <c>Shape</c> class.
    /// </summary>
    public partial class Shape : Auriga.Core.AurigaElement, Auriga.Diagram.Notation.IShape
    {
        /// <summary>
        /// Gets or sets the bold.
        /// </summary>
        public bool? Bold { get; set; } = false;

        /// <summary>
        /// Gets or sets the description.
        /// </summary>
        public string Description { get; set; } = "";

        /// <summary>
        /// Gets the diagram.
        /// </summary>
        public Auriga.Diagram.Notation.IDiagram Diagram_ => default;

        /// <summary>
        /// Gets or sets the element.
        /// </summary>
        public object Element { get; set; }

        /// <summary>
        /// Gets or sets the fill color.
        /// </summary>
        public int? FillColor { get; set; } = 16777215;

        /// <summary>
        /// Gets or sets the font color.
        /// </summary>
        public int? FontColor { get; set; } = 0;

        /// <summary>
        /// Gets or sets the font height.
        /// </summary>
        public int? FontHeight { get; set; } = 9;

        /// <summary>
        /// Gets or sets the font name.
        /// </summary>
        public string FontName { get; set; } = "Tahoma";

        /// <summary>
        /// Gets or sets the gradient.
        /// </summary>
        public string Gradient { get; set; }

        /// <summary>
        /// Gets or sets the italic.
        /// </summary>
        public bool? Italic { get; set; } = false;

        /// <summary>
        /// Gets or sets the layout constraint.
        /// </summary>
        public Auriga.Diagram.Notation.ILayoutConstraint LayoutConstraint
        {
            get => this.backingLayoutConstraint;
            set => this.SetContainedElement(ref this.backingLayoutConstraint, value);
        }

        /// <summary>
        /// Backing field for <see cref="LayoutConstraint"/>.
        /// </summary>
        private Auriga.Diagram.Notation.ILayoutConstraint backingLayoutConstraint;

        /// <summary>
        /// Gets or sets the line color.
        /// </summary>
        public int? LineColor { get; set; } = 11579568;

        /// <summary>
        /// Gets or sets the line width.
        /// </summary>
        public int? LineWidth { get; set; } = -1;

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
        /// Gets or sets the rounded bendpoints radius.
        /// </summary>
        public int? RoundedBendpointsRadius { get; set; } = 0;

        /// <summary>
        /// Gets the source edges.
        /// </summary>
        public IEnumerable<Auriga.Diagram.Notation.IEdge> SourceEdges => Enumerable.Empty<Auriga.Diagram.Notation.IEdge>();

        /// <summary>
        /// Gets or sets the strike through.
        /// </summary>
        public bool? StrikeThrough { get; set; } = false;

        /// <summary>
        /// Gets the styles.
        /// </summary>
        public Auriga.Core.IContainerList<Auriga.Diagram.Notation.IStyle> Styles => this.backingStyles ??= new Auriga.Core.ContainerList<Auriga.Diagram.Notation.IStyle>(this);

        /// <summary>
        /// Backing field for <see cref="Styles"/>.
        /// </summary>
        private Auriga.Core.IContainerList<Auriga.Diagram.Notation.IStyle> backingStyles;

        /// <summary>
        /// Gets the target edges.
        /// </summary>
        public IEnumerable<Auriga.Diagram.Notation.IEdge> TargetEdges => Enumerable.Empty<Auriga.Diagram.Notation.IEdge>();

        /// <summary>
        /// Gets the transient children.
        /// </summary>
        public IEnumerable<Auriga.Diagram.Notation.INode> TransientChildren => Enumerable.Empty<Auriga.Diagram.Notation.INode>();

        /// <summary>
        /// Gets or sets the transparency.
        /// </summary>
        public int? Transparency { get; set; } = -1;

        /// <summary>
        /// Gets or sets the type.
        /// </summary>
        public string Type { get; set; } = "";

        /// <summary>
        /// Gets or sets the underline.
        /// </summary>
        public bool? Underline { get; set; } = false;

        /// <summary>
        /// Gets or sets the visible.
        /// </summary>
        public bool? Visible { get; set; } = true;

        /// <summary>
        /// Gets the elements directly contained by this <c>Shape</c>.
        /// </summary>
        /// <returns>the directly contained elements</returns>
        public override System.Collections.Generic.IEnumerable<Auriga.Core.IAurigaElement> QueryContainedElements()
        {
            if (this.LayoutConstraint != null)
            {
                yield return this.LayoutConstraint;
            }

            foreach (var element in this.PersistedChildren)
            {
                yield return element;
            }

            foreach (var element in this.Styles)
            {
                yield return element;
            }

            foreach (var element in this.TransientChildren)
            {
                yield return element;
            }
        }

        /// <summary>
        /// Removes an element from the containment property or list of this <c>Shape</c> that holds it.
        /// </summary>
        /// <param name="element">the element to remove</param>
        /// <returns>true when it was found and removed</returns>
        internal override bool ReleaseContainedElement(Auriga.Core.IAurigaElement element)
        {
            return ReleaseFromProperty(ref this.backingLayoutConstraint, element)
                || ReleaseFromList(this.backingPersistedChildren, element)
                || ReleaseFromList(this.backingStyles, element);
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
