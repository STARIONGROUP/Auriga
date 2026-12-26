// ------------------------------------------------------------------------------------------------
// <copyright file="EdgeLabelLayout.cs" company="Starion Group S.A.">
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

    using Auriga.Reporting.Model;

    using NotationModel = Auriga.Diagram.Notation;

    /// <summary>
    /// The default <see cref="IEdgeLabelLayout"/>: places the labels of an edge where Capella shows them. Each label persists the offset of its
    /// centre from a reference point on the route: near the source for the begin label, halfway for
    /// the name, and near the target for the end label. The offset is persisted for an edge running
    /// to the right, and turns with the segment the reference point lies on.
    /// </summary>
    public sealed class EdgeLabelLayout : IEdgeLabelLayout
    {
        /// <summary>
        /// The GMF type of the label node that holds the name of the edge.
        /// </summary>
        internal const string NameType = "6001";

        /// <summary>
        /// The GMF type of the label node near the source of the edge.
        /// </summary>
        internal const string BeginType = "6002";

        /// <summary>
        /// The GMF type of the label node near the target of the edge.
        /// </summary>
        internal const string EndType = "6003";

        /// <summary>
        /// Sets the centre and the persisted size of the labels of an edge. A label without
        /// persisted geometry is left alone, so the renderer places it.
        /// </summary>
        /// <param name="edge">the edge, with its final route</param>
        /// <param name="isSequence">
        /// whether the edge belongs to a sequence diagram, where the label of a message to the left
        /// stays on the same side of the line as that of a message to the right
        /// </param>
        /// <exception cref="ArgumentNullException">the edge is null</exception>
        public void Apply(Edge edge, bool isSequence)
        {
            if (edge == null)
            {
                throw new ArgumentNullException(nameof(edge));
            }

            if (edge.Route.Count < 2)
            {
                return;
            }

            var flip = isSequence && edge.Route[0].X > edge.Route[^1].X;

            Place(edge, edge.BeginLabel, BeginType, 0.15, flip);
            Place(edge, edge.Label, NameType, 0.5, flip);
            Place(edge, edge.EndLabel, EndType, 0.85, flip);
        }

        /// <summary>
        /// Places one label of an edge from the geometry its notation node persists.
        /// </summary>
        /// <param name="edge">the edge</param>
        /// <param name="label">the label, or <c>null</c> when the edge has none of this kind</param>
        /// <param name="type">the GMF type of the label's notation node</param>
        /// <param name="fraction">how far along the route the reference point lies</param>
        /// <param name="flip">whether the offset applies in the opposite direction</param>
        private static void Place(Edge edge, Label? label, string type, double fraction, bool flip)
        {
            if (label == null)
            {
                return;
            }

            var node = edge.NotationView.PersistedChildren.FirstOrDefault(child => string.Equals(child.Type, type, StringComparison.Ordinal));

            if (node?.LayoutConstraint is not NotationModel.ILocation)
            {
                return;
            }

            var offset = DiagramBuilderBase.Offset(node.LayoutConstraint);
            var (reference, direction) = PointAlong(edge.Route, fraction);
            var sign = flip ? -1 : 1;

            label.Center = reference + new Point(
                sign * ((offset.X * direction.X) - (offset.Y * direction.Y)),
                sign * ((offset.X * direction.Y) + (offset.Y * direction.X)));

            (label.Width, label.Height) = DiagramBuilderBase.Size(node.LayoutConstraint);
        }

        /// <summary>
        /// The point at a fraction of the length of a route, and the direction of the segment it
        /// lies on, as a vector of length 1. A route without length runs to the right.
        /// </summary>
        /// <param name="route">the route points</param>
        /// <param name="fraction">the fraction of the route's length, from its source</param>
        /// <returns>the point and the direction</returns>
        private static (Point Point, Point Direction) PointAlong(IReadOnlyList<Point> route, double fraction)
        {
            var segments = route.Zip(route.Skip(1), (from, to) => (From: from, Delta: new Point(to.X - from.X, to.Y - from.Y)))
                .Select(segment => (segment.From, segment.Delta, Length: Math.Sqrt((segment.Delta.X * segment.Delta.X) + (segment.Delta.Y * segment.Delta.Y))))
                .Where(segment => segment.Length > 0)
                .ToList();

            if (segments.Count == 0)
            {
                return (route[0], new Point(1, 0));
            }

            var remaining = fraction * segments.Sum(segment => segment.Length);
            var index = 0;

            while (index < segments.Count - 1 && remaining > segments[index].Length)
            {
                remaining -= segments[index].Length;
                index++;
            }

            var (start, delta, length) = segments[index];
            var direction = new Point(delta.X / length, delta.Y / length);

            return (start + new Point(direction.X * remaining, direction.Y * remaining), direction);
        }
    }
}
