// ------------------------------------------------------------------------------------------------
// <copyright file="BracketEdgeStyle.cs" company="Starion Group S.A.">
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

namespace Auriga.Diagram.Diagram
{
    using System.Collections.Generic;

    /// <summary>
    /// Definition of the <c>BracketEdgeStyle</c> class.
    /// </summary>
    public partial class BracketEdgeStyle : Auriga.Core.AurigaElement, Auriga.Diagram.Diagram.IBracketEdgeStyle
    {
        /// <summary>
        /// Gets or sets the begin label style.
        /// </summary>
        public Auriga.Diagram.Diagram.IBeginLabelStyle BeginLabelStyle
        {
            get => this.backingBeginLabelStyle;
            set => this.SetContainedElement(ref this.backingBeginLabelStyle, value);
        }

        /// <summary>
        /// Backing field for <see cref="BeginLabelStyle"/>.
        /// </summary>
        private Auriga.Diagram.Diagram.IBeginLabelStyle backingBeginLabelStyle;

        /// <summary>
        /// Gets or sets the center label style.
        /// </summary>
        public Auriga.Diagram.Diagram.ICenterLabelStyle CenterLabelStyle
        {
            get => this.backingCenterLabelStyle;
            set => this.SetContainedElement(ref this.backingCenterLabelStyle, value);
        }

        /// <summary>
        /// Backing field for <see cref="CenterLabelStyle"/>.
        /// </summary>
        private Auriga.Diagram.Diagram.ICenterLabelStyle backingCenterLabelStyle;

        /// <summary>
        /// Gets or sets the centered.
        /// </summary>
        public Auriga.Diagram.Diagram.Description.CenteringStyle Centered { get; set; } = Auriga.Diagram.Diagram.Description.CenteringStyle.None;

        /// <summary>
        /// Gets the custom features.
        /// </summary>
        public List<string> CustomFeatures { get; } = new List<string>();

        /// <summary>
        /// Gets or sets the description.
        /// </summary>
        public Auriga.Diagram.Viewpoint.Description.Style.IStyleDescription Description { get; set; }

        /// <summary>
        /// Gets or sets the end label style.
        /// </summary>
        public Auriga.Diagram.Diagram.IEndLabelStyle EndLabelStyle
        {
            get => this.backingEndLabelStyle;
            set => this.SetContainedElement(ref this.backingEndLabelStyle, value);
        }

        /// <summary>
        /// Backing field for <see cref="EndLabelStyle"/>.
        /// </summary>
        private Auriga.Diagram.Diagram.IEndLabelStyle backingEndLabelStyle;

        /// <summary>
        /// Gets or sets the folding style.
        /// </summary>
        public Auriga.Diagram.Diagram.Description.FoldingStyle FoldingStyle { get; set; } = Auriga.Diagram.Diagram.Description.FoldingStyle.NONE;

        /// <summary>
        /// The style of the line.
        /// </summary>
        public Auriga.Diagram.Diagram.LineStyle? LineStyle { get; set; }

        /// <summary>
        /// The routing style of the edge.
        /// </summary>
        public Auriga.Diagram.Diagram.EdgeRouting RoutingStyle { get; set; } = Auriga.Diagram.Diagram.EdgeRouting.Straight;

        /// <summary>
        /// The line width.
        /// </summary>
        public int? Size { get; set; } = 1;

        /// <summary>
        /// The source decoration.
        /// </summary>
        public Auriga.Diagram.Diagram.EdgeArrows SourceArrow { get; set; } = Auriga.Diagram.Diagram.EdgeArrows.NoDecoration;

        /// <summary>
        /// The color of the edge.
        /// </summary>
        public string StrokeColor { get; set; } = "136,136,136";

        /// <summary>
        /// The target decoration.
        /// </summary>
        public Auriga.Diagram.Diagram.EdgeArrows TargetArrow { get; set; } = Auriga.Diagram.Diagram.EdgeArrows.InputArrow;

        /// <summary>
        /// Gets or sets the uid.
        /// </summary>
        public string Uid { get; set; }

        /// <summary>
        /// Gets the elements directly contained by this <c>BracketEdgeStyle</c>.
        /// </summary>
        /// <returns>the directly contained elements</returns>
        public override System.Collections.Generic.IEnumerable<Auriga.Core.IAurigaElement> QueryContainedElements()
        {
            if (this.BeginLabelStyle != null)
            {
                yield return this.BeginLabelStyle;
            }

            if (this.CenterLabelStyle != null)
            {
                yield return this.CenterLabelStyle;
            }

            if (this.EndLabelStyle != null)
            {
                yield return this.EndLabelStyle;
            }
        }

        /// <summary>
        /// Removes an element from the containment property or list of this <c>BracketEdgeStyle</c> that holds it.
        /// </summary>
        /// <param name="element">the element to remove</param>
        /// <returns>true when it was found and removed</returns>
        internal override bool ReleaseContainedElement(Auriga.Core.IAurigaElement element)
        {
            return ReleaseFromProperty(ref this.backingBeginLabelStyle, element)
                || ReleaseFromProperty(ref this.backingCenterLabelStyle, element)
                || ReleaseFromProperty(ref this.backingEndLabelStyle, element);
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
