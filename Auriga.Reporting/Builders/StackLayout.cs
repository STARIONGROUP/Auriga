// ------------------------------------------------------------------------------------------------
// <copyright file="StackLayout.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Reporting.Builders
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    using Auriga.Reporting.Drawing;
    using Auriga.Reporting.Model;

    using SiriusDiagramModel = Auriga.Diagram.Diagram;

    /// <summary>
    /// The default <see cref="IStackLayout"/>, for a container Capella stacks: a state or mode
    /// with its regions, or a functional chain shown inside another. Capella derives this layout and
    /// persists little of it: usually no size for the container, and no position for a compartment.
    /// The distances used here are the ones the persisted bendpoints of the transitions agree with,
    /// as those record how far apart the two ends of an edge were.
    /// </summary>
    public sealed class StackLayout : IStackLayout
    {
        /// <summary>
        /// The space above and below the title line together: Sirius puts 5 pixels on either side of
        /// it, and a line of 1 pixel below that.
        /// </summary>
        private const double TitleMargin = 11;

        /// <summary>
        /// The width of a compartment beyond its container's title text: the icon and the margins.
        /// </summary>
        private const double TitlePadding = 22;

        /// <summary>
        /// The space between a compartment and the left, and the right, side of its container: the
        /// container's border.
        /// </summary>
        private const double SideMargin = 1;

        /// <summary>
        /// The space between the last compartment and the bottom of its container.
        /// </summary>
        private const double BottomMargin = 1;

        /// <summary>
        /// The width and height of a compartment that persists none and whose contents need no more.
        /// </summary>
        private const double DefaultCompartmentSize = 40;

        /// <summary>
        /// The height of a collapsed compartment that persists none.
        /// </summary>
        private const double CollapsedCompartmentHeight = 28;

        /// <summary>
        /// The position of a region's name within the region.
        /// </summary>
        private static readonly Point RegionNameOffset = new(5, 6);

        /// <summary>
        /// The measurer of the texts.
        /// </summary>
        private readonly ITextMetrics textMetrics;

        /// <summary>
        /// Initializes a new instance of the <see cref="StackLayout"/> class.
        /// </summary>
        /// <param name="textMetrics">the measurer of the title and the names of the compartments</param>
        /// <exception cref="ArgumentNullException">the text metrics are null</exception>
        public StackLayout(ITextMetrics textMetrics)
        {
            this.textMetrics = textMetrics ?? throw new ArgumentNullException(nameof(textMetrics));
        }

        /// <summary>
        /// Whether a box is a titled container with compartments stacked below the title.
        /// </summary>
        /// <param name="box">the box</param>
        /// <returns>true when <see cref="Apply"/> lays the box out</returns>
        /// <exception cref="ArgumentNullException">the box is null</exception>
        public bool AppliesTo(Box box)
        {
            if (box == null)
            {
                throw new ArgumentNullException(nameof(box));
            }

            return box.Label != null
                && box.SiriusElement is SiriusDiagramModel.IDNodeContainer { ChildrenPresentation: SiriusDiagramModel.ContainerLayout.VerticalStack }
                && Compartments(box).Any();
        }

        /// <summary>
        /// Sizes the box and places its compartments below the title, each with its contents. The
        /// contents must have their sizes already. A persisted size is kept.
        /// </summary>
        /// <param name="box">the container to lay out, which <see cref="AppliesTo"/> accepts</param>
        /// <exception cref="ArgumentNullException">the box is null</exception>
        public void Apply(Box box)
        {
            if (box == null)
            {
                throw new ArgumentNullException(nameof(box));
            }

            var compartments = Compartments(box)
                .Select(compartment => (Box: compartment, Persisted: DiagramBuilderBase.Size(compartment.NotationView.LayoutConstraint)))
                .ToList();

            var titleWidth = this.textMetrics.Width(box.Label!.Text.Trim(), box.Style.Resolved.FontSize);
            var width = box.Width - (2 * SideMargin)
                ?? compartments.Max(compartment => compartment.Persisted.Width)
                ?? Math.Max(titleWidth + TitlePadding, compartments.Max(compartment => this.DefaultWidth(compartment.Box)));

            var heights = compartments
                .Select(compartment => compartment.Persisted.Height ?? DefaultHeight(compartment.Box))
                .ToList();

            var titleHeight = this.TitleHeight(box.Style.Resolved.FontSize, titleWidth + TitlePadding > width ? 2 : 1);

            if (box.Height is { } persistedHeight)
            {
                // When every compartment has a height of its own, the title has what they leave over,
                // provided that is enough for a line. Otherwise the last compartment takes up the
                // difference: Capella cuts it off at the container's border when it does not fit.
                var left = persistedHeight - BottomMargin - heights.Sum();

                if (left >= this.TitleHeight(box.Style.Resolved.FontSize, 1) && compartments.All(compartment => compartment.Persisted.Height != null))
                {
                    titleHeight = left;
                }
                else
                {
                    heights[^1] = Math.Max(0, heights[^1] + left - titleHeight);
                }
            }

            // The title is centred in its band, whatever location its view persists.
            box.Label.Position = null;
            box.Label.PinTop = true;
            box.Label.Height = titleHeight;

            box.Width ??= width + (2 * SideMargin);
            box.Height ??= titleHeight + heights.Sum() + BottomMargin;

            var top = box.Position.Y + titleHeight;

            for (var index = 0; index < compartments.Count; index++)
            {
                var compartment = compartments[index].Box;

                Move(compartment, new Point(box.Position.X + SideMargin - compartment.Position.X, top - compartment.Position.Y));
                compartment.Width = width;
                compartment.Height = heights[index];

                // The container draws the frame; the regions of a state only have a rule above them,
                // and a functional chain has none.
                compartment.Style.Resolved.StrokeWidth = 0;

                if (box.SemanticElement is Auriga.Model.Capellacommon.IState)
                {
                    DiagramBuilderBase.AddSeparator(box, $"{compartment.Identifier}-separator", top);
                }

                if (compartment.SemanticElement is Auriga.Model.Capellacommon.IRegion && compartment.Label is { } name)
                {
                    name.Position = compartment.Position + RegionNameOffset;
                }

                top += heights[index];
            }
        }

        /// <summary>
        /// The height of the title band.
        /// </summary>
        /// <param name="fontSize">the title's font size, in points</param>
        /// <param name="lines">the number of lines the title takes</param>
        /// <returns>the height, in pixels</returns>
        public double TitleHeight(double fontSize, int lines)
        {
            return TitleMargin + Math.Max(LabelIcon.Size, lines * Math.Ceiling(fontSize * 1.625));
        }

        /// <summary>
        /// The compartments of a container from top to bottom: its children, without the ports and
        /// other nodes on its border. Only a compartment below the first persists a position.
        /// </summary>
        /// <param name="box">the container</param>
        /// <returns>the compartments</returns>
        private static IEnumerable<Box> Compartments(Box box)
        {
            return box.Children
                .Where(child => child.SiriusElement is SiriusDiagramModel.IDDiagramElementContainer && !DiagramBuilderBase.IsBorderNode(child))
                .OrderBy(child => DiagramBuilderBase.Offset(child.NotationView.LayoutConstraint).Y);
        }

        /// <summary>
        /// The size a compartment needs to hold its contents.
        /// </summary>
        /// <param name="compartment">the compartment</param>
        /// <returns>the width and height, as a point; zero when it is empty</returns>
        private static Point ContentExtent(Box compartment)
        {
            return compartment.Children.Count == 0
                ? new Point(0, 0)
                : new Point(
                    compartment.Children.Max(child => DiagramBuilderBase.Extent(child).X) - compartment.Position.X,
                    compartment.Children.Max(child => DiagramBuilderBase.Extent(child).Y) - compartment.Position.Y);
        }

        /// <summary>
        /// The width of a compartment that persists none: that of its contents or its own name.
        /// </summary>
        /// <param name="compartment">the compartment</param>
        /// <returns>the width, in pixels</returns>
        private double DefaultWidth(Box compartment)
        {
            var nameWidth = compartment.Label == null ? 0 : this.textMetrics.Width(compartment.Label.Text.Trim(), compartment.Style.Resolved.FontSize);

            return Math.Max(DefaultCompartmentSize, Math.Max(nameWidth, ContentExtent(compartment).X));
        }

        /// <summary>
        /// The height of a compartment that persists none: that of its contents, or the fixed height
        /// of a collapsed one.
        /// </summary>
        /// <param name="compartment">the compartment</param>
        /// <returns>the height, in pixels</returns>
        private static double DefaultHeight(Box compartment)
        {
            return compartment.NotationView.PersistedChildren.Any(DiagramBuilderBase.IsCollapsedCompartment)
                ? CollapsedCompartmentHeight
                : Math.Max(DefaultCompartmentSize, ContentExtent(compartment).Y);
        }

        /// <summary>
        /// Moves a box with everything in it.
        /// </summary>
        /// <param name="box">the box to move</param>
        /// <param name="offset">the distance to move it by</param>
        internal static void Move(Box box, Point offset)
        {
            box.Position += offset;

            if (box.Label is { Position: { } labelPosition } label)
            {
                label.Position = labelPosition + offset;
            }

            foreach (var child in box.Children)
            {
                Move(child, offset);
            }
        }
    }
}
