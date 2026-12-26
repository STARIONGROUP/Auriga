// ------------------------------------------------------------------------------------------------
// <copyright file="EdgeRouter.cs" company="Starion Group S.A.">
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

    using Microsoft.Extensions.Logging;

    using CenteringStyle = Auriga.Diagram.Diagram.Description.CenteringStyle;
    using NotationModel = Auriga.Diagram.Notation;
    using SiriusDiagramModel = Auriga.Diagram.Diagram;

    /// <summary>
    /// The default <see cref="IEdgeRouter"/>: follows the persisted route of an edge the way Capella
    /// draws it, for each of its three routing styles. A tree edge gets a shared horizontal bus, a
    /// Manhattan edge horizontal and vertical segments, and any other edge its bends with straight
    /// lines between them.
    /// </summary>
    public sealed class EdgeRouter : IEdgeRouter
    {
        /// <summary>
        /// The default anchor fraction: GMF anchors default to the center of the view when no
        /// <c>IdentityAnchor</c> is persisted.
        /// </summary>
        private static readonly Point CenterAnchor = new(0.5, 0.5);

        /// <summary>
        /// The perpendicular distance between the fanned-out routes of a coincident group. It is
        /// wide enough that the labels — which ride each route's midpoint — clear a line height when
        /// the run is near-horizontal (the offset then falls mostly along the vertical, spreading
        /// the stacked labels apart), so both the routes and their labels stay legible.
        /// </summary>
        private const double CoincidentEdgeGap = 16;

        /// <summary>
        /// The deviation, in pixels, below which GMF moves the end of an edge level with the next
        /// point of its route, so that the segment is drawn exactly horizontal or vertical.
        /// </summary>
        private const double StraightLineTolerance = 10;

        /// <summary>
        /// The distance, in pixels, up to which a line that passes a corner of a box still meets it.
        /// </summary>
        private const double CornerTolerance = 0.5;

        /// <summary>
        /// The difference, in pixels, up to which two positions count as the same.
        /// </summary>
        private const double SamePosition = 0.001;

        /// <summary>
        /// The deviation, in pixels, up to which the two persisted ends of an edge without bends count
        /// as in line with each other.
        /// </summary>
        private const double InLineTolerance = 2;

        /// <summary>
        /// The length of the first line of a route that needs an extra bend to start at the centre of
        /// its box.
        /// </summary>
        private const double CenteredLineLength = 20;

        /// <summary>
        /// The length up to which a jog in a rectilinear route is straightened.
        /// </summary>
        private const double JogTolerance = 3;

        /// <summary>
        /// The distance from the parent to the line that the edges of a tree share, when none is persisted.
        /// </summary>
        private const double TrunkHeight = 16;

        /// <summary>
        /// The distance the lines of a persisted tree edge can be out of line and still count as straight.
        /// </summary>
        private const double TreeTolerance = 3;

        /// <summary>
        /// The logger reporting the persisted anchors and bendpoints that did not parse.
        /// </summary>
        private readonly ILogger<EdgeRouter> logger;

        /// <summary>
        /// The metrics that tell which part of an image is visible.
        /// </summary>
        private readonly IImageMetrics imageMetrics;

        /// <summary>
        /// Initializes a new instance of the <see cref="EdgeRouter"/> class.
        /// </summary>
        /// <param name="imageMetrics">the metrics that tell which part of an image is visible</param>
        /// <param name="loggerFactory">the factory the router creates its logger from</param>
        /// <exception cref="ArgumentNullException">a dependency is null</exception>
        public EdgeRouter(IImageMetrics imageMetrics, ILoggerFactory loggerFactory)
        {
            this.imageMetrics = imageMetrics ?? throw new ArgumentNullException(nameof(imageMetrics));

            if (loggerFactory == null)
            {
                throw new ArgumentNullException(nameof(loggerFactory));
            }

            this.logger = loggerFactory.CreateLogger<EdgeRouter>();
        }

        /// <summary>
        /// Builds the absolute route polyline. GMF persists the connection's two endpoints as the
        /// first and last entries of the bendpoint list but recomputes them at render time (see
        /// <see cref="ObliqueRoute"/> and <see cref="RectilinearRoute"/>), so the persisted first and
        /// last entries are stale artifacts.
        /// When only one end resolves to a box, the artifact offsets are kept
        /// for the unknown end and the known end is clipped to its box; without any resolvable
        /// end the route is empty.
        /// </summary>
        /// <param name="notationEdge">the notation edge carrying the anchors and bendpoints</param>
        /// <param name="source">the source box, or <c>null</c> when the end does not resolve to one</param>
        /// <param name="target">the target box, or <c>null</c> when the end does not resolve to one</param>
        /// <param name="representationId">the uid of the representation being built, named by the geometry traces</param>
        /// <returns>the absolute route polyline</returns>
        /// <exception cref="ArgumentNullException">the notation edge is null</exception>
        public IReadOnlyList<Point> Route(NotationModel.IEdge notationEdge, Box? source, Box? target, string? representationId)
        {
            if (notationEdge == null)
            {
                throw new ArgumentNullException(nameof(notationEdge));
            }

            var style = (notationEdge.Element as SiriusDiagramModel.IDEdge)?.OwnedStyle as SiriusDiagramModel.IEdgeStyle;
            var routing = style?.RoutingStyle;

            // Where the tree edges of one parent meet is known when all of them have been built (see
            // AlignTreeEdges).
            if (routing == SiriusDiagramModel.EdgeRouting.Tree && source != null && target != null && AreStacked(source, target))
            {
                return TreeRoute(source, target, this.AnchorPoint(source, notationEdge.SourceAnchor, representationId), DefaultTrunk(source, target));
            }

            var persistedBendpoints = (notationEdge.Bendpoints as NotationModel.IRelativeBendpoints)?.Points;
            var bendpoints = DiagramBuilderBase.ParseBendpoints(persistedBendpoints);
            this.ReportSkippedBendpoints(persistedBendpoints, bendpoints.Count, notationEdge, representationId);

            var sourceReference = source == null ? (Point?)null : this.AnchorPoint(source, notationEdge.SourceAnchor, representationId);
            var targetReference = target == null ? (Point?)null : this.AnchorPoint(target, notationEdge.TargetAnchor, representationId);

            if (sourceReference is { } refSource && targetReference is { } refTarget)
            {
                if (routing == SiriusDiagramModel.EdgeRouting.Manhattan
                    && this.RectilinearRoute(source!, target!, refSource, refTarget, bendpoints) is { } rectilinear)
                {
                    return CenterEnds(rectilinear, source!, target!, style?.Centered);
                }

                return this.ObliqueRoute(source!, target!, refSource, refTarget, bendpoints);
            }

            if (bendpoints.Count > 0 && sourceReference is { } soleSource)
            {
                var route = bendpoints.Select(bendpoint => soleSource + bendpoint.SourceRelative).ToList();
                route[0] = route.Count > 1 ? ClipToBoundary(source!, soleSource, route[1]) : route[0];
                return route;
            }

            if (bendpoints.Count > 0 && targetReference is { } soleTarget)
            {
                var route = bendpoints.Select(bendpoint => soleTarget + bendpoint.TargetRelative).ToList();
                route[^1] = route.Count > 1 ? ClipToBoundary(target!, soleTarget, route[^2]) : route[^1];
                return route;
            }

            return Array.Empty<Point>();
        }

        /// <summary>
        /// Lets the tree edges that lead to the same parent share one trunk. As in Sirius, that is the
        /// one persisted with the last of them that has a usable one, or else a trunk at the centre of
        /// the parent.
        /// </summary>
        /// <param name="edges">the built edges, rerouted in place</param>
        /// <exception cref="ArgumentNullException">the edges are null</exception>
        public void AlignTreeEdges(IReadOnlyList<Edge> edges)
        {
            if (edges == null)
            {
                throw new ArgumentNullException(nameof(edges));
            }

            var trees = edges
                .Where(edge => (edge.SiriusElement as SiriusDiagramModel.IDEdge)?.OwnedStyle is SiriusDiagramModel.IEdgeStyle { RoutingStyle: SiriusDiagramModel.EdgeRouting.Tree })
                .Where(edge => edge.Source != null && edge.Target != null && AreStacked(edge.Source, edge.Target))
                .GroupBy(edge => (edge.Target, IsAbove: edge.Source!.Position.Y < edge.Target!.Position.Y));

            foreach (var tree in trees)
            {
                var trunk = tree.Aggregate(DefaultTrunk(tree.First().Source!, tree.Key.Target!), (current, edge) => this.PersistedTrunk(edge, current));

                foreach (var edge in tree)
                {
                    edge.Route = TreeRoute(edge.Source!, edge.Target!, this.AnchorPoint(edge.Source!, edge.NotationView.SourceAnchor, null), trunk);
                }
            }
        }

        /// <summary>
        /// Separates edges whose routes coincide: two exchanges between the same pair of boxes with
        /// no distinguishing bendpoints resolve to the same polyline and print their labels on top
        /// of one another. Each edge of a coincident group is shifted perpendicular to the run by a
        /// centred increment, fanning the group into distinct parallel routes; the labels follow,
        /// each riding its route's midpoint. A route and its reverse count as coincident, so a pair
        /// drawn in opposite directions along one chord is separated too.
        /// </summary>
        /// <param name="edges">the built edges, shifted in place</param>
        /// <exception cref="ArgumentNullException">the edges are null</exception>
        public void SeparateCoincidentEdges(IReadOnlyList<Edge> edges)
        {
            if (edges == null)
            {
                throw new ArgumentNullException(nameof(edges));
            }

            foreach (var group in edges.Where(edge => edge.Route.Count >= 2).GroupBy(edge => RouteKey(edge.Route)))
            {
                var members = group.ToList();
                if (members.Count < 2)
                {
                    continue;
                }

                var route = members[0].Route;
                var perpendicular = Perpendicular(route[0], route[^1]);
                for (var i = 0; i < members.Count; i++)
                {
                    var offset = (i - ((members.Count - 1) / 2.0)) * CoincidentEdgeGap;
                    var shift = new Point(perpendicular.X * offset, perpendicular.Y * offset);
                    members[i].Route = members[i].Route.Select(point => point + shift).ToList();
                }
            }
        }

        /// <summary>
        /// A direction-independent key for a route: its points rounded to the pixel and ordered so
        /// that a route and its reverse share the key.
        /// </summary>
        /// <param name="route">the route points</param>
        /// <returns>the coincidence key</returns>
        private static string RouteKey(IReadOnlyList<Point> route)
        {
            var forward = string.Join(";", route.Select(point => $"{Math.Round(point.X)},{Math.Round(point.Y)}"));
            var reverse = string.Join(";", route.Reverse().Select(point => $"{Math.Round(point.X)},{Math.Round(point.Y)}"));
            return string.CompareOrdinal(forward, reverse) <= 0 ? forward : reverse;
        }

        /// <summary>
        /// The unit vector perpendicular to the run from one point to another, or zero when the
        /// points coincide.
        /// </summary>
        /// <param name="from">the run's start</param>
        /// <param name="to">the run's end</param>
        /// <returns>the perpendicular unit vector</returns>
        private static Point Perpendicular(Point from, Point to)
        {
            var deltaX = to.X - from.X;
            var deltaY = to.Y - from.Y;
            var length = Math.Sqrt((deltaX * deltaX) + (deltaY * deltaY));
            return length < 0.001 ? new Point(0, 0) : new Point(-deltaY / length, deltaX / length);
        }

        /// <summary>
        /// The route of an edge without rectilinear routing: its persisted bends, and at each box the
        /// point where the line towards the next point crosses the border. The ends are computed the
        /// way GMF does it, from the anchors and not from the persisted first and last entries.
        /// </summary>
        /// <param name="source">the source box</param>
        /// <param name="target">the target box</param>
        /// <param name="sourceReference">the source anchor reference point</param>
        /// <param name="targetReference">the target anchor reference point</param>
        /// <param name="bendpoints">the persisted bendpoints, the two ends included</param>
        /// <returns>the absolute route</returns>
        private IReadOnlyList<Point> ObliqueRoute(Box source, Box target, Point sourceReference, Point targetReference, List<(Point SourceRelative, Point TargetRelative)> bendpoints)
        {
            var bends = new List<Point>();

            for (var index = 1; index < bendpoints.Count - 1; index++)
            {
                var bend = ResolveBendpoint(bendpoints[index], index / (bendpoints.Count - 1d), sourceReference, targetReference);

                if (!Covers(source, bend) && !Covers(target, bend))
                {
                    bends.Add(bend);
                }
            }

            var start = this.AttachTo(source, sourceReference, bends.Count > 0 ? bends[0] : targetReference);
            var end = this.AttachTo(target, targetReference, bends.Count > 0 ? bends[^1] : start);

            // A bend can lie on the border, right where the edge attaches.
            var route = new List<Point> { WholePixels(start) };
            foreach (var point in bends.Append(WholePixels(end)))
            {
                if (Math.Abs(point.X - route[^1].X) > 0.001 || Math.Abs(point.Y - route[^1].Y) > 0.001)
                {
                    route.Add(point);
                }
            }

            // Where the borders of the two boxes cross or touch there is no line between them to
            // draw, so join the two anchors.
            return route.Count > 1 && (bends.Count > 0 || !Overlap(source, target))
                ? route
                : new[] { ClipToBoundary(source, sourceReference, targetReference), ClipToBoundary(target, targetReference, sourceReference) };
        }

        /// <summary>
        /// Rounds a point of a route to whole pixels, as GMF does.
        /// </summary>
        /// <param name="point">the point</param>
        /// <returns>the rounded point</returns>
        private static Point WholePixels(Point point)
        {
            return new Point(Math.Floor(point.X + 0.5), Math.Floor(point.Y + 0.5));
        }

        /// <summary>
        /// Whether two boxes overlap without one containing the other.
        /// </summary>
        /// <param name="first">the one box</param>
        /// <param name="second">the other box</param>
        /// <returns>true when they partly cover each other</returns>
        private static bool Overlap(Box first, Box second)
        {
            return first.Position.X < second.Position.X + (second.Width ?? 0)
                && second.Position.X < first.Position.X + (first.Width ?? 0)
                && first.Position.Y < second.Position.Y + (second.Height ?? 0)
                && second.Position.Y < first.Position.Y + (first.Height ?? 0)
                && !Encloses(first, second)
                && !Encloses(second, first);
        }

        /// <summary>
        /// Whether a box lies entirely within another.
        /// </summary>
        /// <param name="outer">the box that may enclose the other</param>
        /// <param name="inner">the box that may be enclosed</param>
        /// <returns>true when no part of the inner box is outside the outer one</returns>
        private static bool Encloses(Box outer, Box inner)
        {
            return DiagramBuilderBase.Contains(outer, inner.Position)
                && DiagramBuilderBase.Contains(outer, inner.Position + new Point(inner.Width ?? 0, inner.Height ?? 0));
        }

        /// <summary>
        /// Whether a box covers a bend, so that the route leaves it out. As in GMF, a bend on the left
        /// or bottom border is not covered, and one on the top or right border is.
        /// </summary>
        /// <param name="box">the box at an end of the edge</param>
        /// <param name="bend">the bend</param>
        /// <returns>true when the bend is left out</returns>
        private static bool Covers(Box box, Point bend)
        {
            return bend.X > box.Position.X
                && bend.Y >= box.Position.Y
                && bend.X <= box.Position.X + (box.Width ?? 0)
                && bend.Y < box.Position.Y + (box.Height ?? 0);
        }

        /// <summary>
        /// The point where an edge attaches to a box: where the line through the anchor and the next
        /// point of the route crosses the border, on the side of that next point. An anchor that is
        /// only slightly out of line is levelled first. A line that misses the box, as it can when
        /// the anchor lies outside the box, is replaced by the one through the centre.
        /// </summary>
        /// <param name="box">the box the edge attaches to</param>
        /// <param name="reference">the anchor reference point</param>
        /// <param name="next">the point of the route next to the box</param>
        /// <returns>the attachment point</returns>
        private Point AttachTo(Box box, Point reference, Point next)
        {
            var levelled = Math.Abs(next.X - reference.X) < StraightLineTolerance ? new Point(next.X, reference.Y)
                : Math.Abs(next.Y - reference.Y) < StraightLineTolerance ? new Point(reference.X, next.Y)
                : reference;

            var centre = Center(box);

            return this.VisiblePoint(box, BorderCrossing(box, levelled, next) ?? BorderCrossing(box, centre, next) ?? centre, null);
        }

        /// <summary>
        /// The point where the line through two points crosses the border of a box.
        /// </summary>
        /// <param name="box">the box</param>
        /// <param name="from">a point of the line</param>
        /// <param name="next">another point of the line</param>
        /// <returns>the crossing nearest to <paramref name="next"/>, or <c>null</c> when the line misses the box</returns>
        private static Point? BorderCrossing(Box box, Point from, Point next)
        {
            var left = box.Position.X;
            var top = box.Position.Y;
            var right = left + (box.Width ?? 0);
            var bottom = top + (box.Height ?? 0);
            var deltaX = next.X - from.X;
            var deltaY = next.Y - from.Y;
            var crossings = new List<Point>();

            if (Math.Abs(deltaX) > 0.001)
            {
                crossings.AddRange(new[] { left, right }
                    .Select(side => new Point(side, from.Y + ((side - from.X) * deltaY / deltaX)))
                    .Where(point => point.Y >= top - CornerTolerance && point.Y <= bottom + CornerTolerance));
            }

            if (Math.Abs(deltaY) > 0.001)
            {
                crossings.AddRange(new[] { top, bottom }
                    .Select(side => new Point(from.X + ((side - from.Y) * deltaX / deltaY), side))
                    .Where(point => point.X >= left - CornerTolerance && point.X <= right + CornerTolerance));
            }

            return crossings.Count == 0
                ? null
                : crossings.OrderBy(point => Math.Abs(point.X - next.X) + Math.Abs(point.Y - next.Y)).First();
        }

        /// <summary>
        /// The route of a tree edge, such as those of a functional breakdown: from the child, the
        /// source, straight to the line it shares with the other children, along it to the trunk, and
        /// through the trunk into the parent, the target.
        /// </summary>
        /// <param name="source">the box of the child</param>
        /// <param name="target">the box of the parent</param>
        /// <param name="sourceReference">the source anchor reference point</param>
        /// <param name="trunk">the point where the trunk meets the shared line</param>
        /// <returns>the route</returns>
        private static IReadOnlyList<Point> TreeRoute(Box source, Box target, Point sourceReference, Point trunk)
        {
            var isInside = sourceReference.X >= source.Position.X && sourceReference.X <= source.Position.X + (source.Width ?? 0);
            var childX = isInside ? sourceReference.X : CenterX(source);

            // A child right below the trunk is connected by a straight line.
            if (Math.Abs(childX - trunk.X) <= TreeTolerance)
            {
                childX = trunk.X;
            }

            return SimplifyRoute(new[]
            {
                new Point(childX, trunk.Y < source.Position.Y ? source.Position.Y : source.Position.Y + (source.Height ?? 0)),
                new Point(childX, trunk.Y),
                trunk,
                new Point(trunk.X, trunk.Y < target.Position.Y ? target.Position.Y : target.Position.Y + (target.Height ?? 0)),
            });
        }

        /// <summary>
        /// Whether two boxes are above each other, so that a tree can connect them.
        /// </summary>
        /// <param name="source">the box of the child</param>
        /// <param name="target">the box of the parent</param>
        /// <returns>true when one box ends before the other one starts</returns>
        private static bool AreStacked(Box source, Box target)
        {
            return target.Position.Y + (target.Height ?? 0) <= source.Position.Y
                || source.Position.Y + (source.Height ?? 0) <= target.Position.Y;
        }

        /// <summary>
        /// The trunk of a tree of which no edge persists one: at the centre of the parent, a fixed
        /// distance from it, on the side of the children.
        /// </summary>
        /// <param name="source">the box of a child</param>
        /// <param name="target">the box of the parent</param>
        /// <returns>the point where the trunk meets the shared line</returns>
        private static Point DefaultTrunk(Box source, Box target)
        {
            return new Point(
                CenterX(target),
                source.Position.Y < target.Position.Y
                    ? target.Position.Y - TrunkHeight
                    : target.Position.Y + (target.Height ?? 0) + TrunkHeight);
        }

        /// <summary>
        /// The trunk a tree edge persists. Its bendpoints can be out of date: the horizontal position
        /// of the trunk is used only when both ends are at their boxes, and its height only when the
        /// line is rectilinear too.
        /// </summary>
        /// <param name="edge">the edge, with both its boxes</param>
        /// <param name="current">the trunk of the tree so far</param>
        /// <returns>the trunk, which is the current one when the edge does not persist another</returns>
        private Point PersistedTrunk(Edge edge, Point current)
        {
            var source = edge.Source!;
            var target = edge.Target!;
            var bendpoints = DiagramBuilderBase.ParseBendpoints((edge.NotationView.Bendpoints as NotationModel.IRelativeBendpoints)?.Points);

            if (bendpoints.Count != 4)
            {
                return current;
            }

            var points = ResolveBendpoints(bendpoints, this.AnchorPoint(source, edge.NotationView.SourceAnchor, null), this.AnchorPoint(target, edge.NotationView.TargetAnchor, null));

            if (!IsBetweenSides(source, points[0].X) || !IsBetweenSides(target, points[3].X))
            {
                return current;
            }

            var isRectilinear = Math.Abs(points[0].X - points[1].X) <= TreeTolerance
                && Math.Abs(points[1].Y - points[2].Y) <= TreeTolerance
                && Math.Abs(points[2].X - points[3].X) <= TreeTolerance;

            return new Point(points[3].X, isRectilinear ? points[1].Y : current.Y);
        }

        /// <summary>
        /// The absolute positions of persisted bendpoints. Each is persisted relative to both ends of
        /// the edge, and the nearer end counts the most.
        /// </summary>
        /// <param name="bendpoints">the persisted bendpoints, at least two</param>
        /// <param name="sourceReference">the source anchor reference point</param>
        /// <param name="targetReference">the target anchor reference point</param>
        /// <returns>the positions</returns>
        private static List<Point> ResolveBendpoints(List<(Point SourceRelative, Point TargetRelative)> bendpoints, Point sourceReference, Point targetReference)
        {
            return bendpoints.Select((bendpoint, index) => ResolveBendpoint(bendpoint, index / (bendpoints.Count - 1d), sourceReference, targetReference)).ToList();
        }

        /// <summary>
        /// The absolute position of a persisted bendpoint, in whole pixels.
        /// </summary>
        /// <param name="bendpoint">the bendpoint, relative to both ends of the edge</param>
        /// <param name="weight">the part the target end counts for, from 0 to 1</param>
        /// <param name="sourceReference">the source anchor reference point</param>
        /// <param name="targetReference">the target anchor reference point</param>
        /// <returns>the position</returns>
        private static Point ResolveBendpoint((Point SourceRelative, Point TargetRelative) bendpoint, double weight, Point sourceReference, Point targetReference)
        {
            var fromSource = sourceReference + bendpoint.SourceRelative;
            var fromTarget = targetReference + bendpoint.TargetRelative;

            return WholePixels(new Point(fromSource.X + (weight * (fromTarget.X - fromSource.X)), fromSource.Y + (weight * (fromTarget.Y - fromSource.Y))));
        }

        /// <summary>
        /// Whether a horizontal position is between the left and right side of a box.
        /// </summary>
        /// <param name="box">the box</param>
        /// <param name="x">the position</param>
        /// <returns>true when it is</returns>
        private static bool IsBetweenSides(Box box, double x)
        {
            return x > box.Position.X && x < box.Position.X + (box.Width ?? 0);
        }

        /// <summary>
        /// The horizontal centre of a box.
        /// </summary>
        /// <param name="box">the box</param>
        /// <returns>the centre</returns>
        private static double CenterX(Box box)
        {
            return box.Position.X + ((box.Width ?? 0) / 2);
        }

        /// <summary>
        /// The route of a Manhattan edge: its persisted bends, joined by horizontal and vertical lines
        /// only. As in GMF, the persisted ends count only when no bend is left, a bend inside a box is
        /// left out, and a jog of a few pixels is straightened.
        /// </summary>
        /// <param name="source">the source box</param>
        /// <param name="target">the target box</param>
        /// <param name="sourceReference">the source anchor reference point</param>
        /// <param name="targetReference">the target anchor reference point</param>
        /// <param name="bendpoints">the persisted bendpoints, the two ends included</param>
        /// <returns>
        /// the rectilinear route, or <c>null</c> when it has no bends and the two boxes are the same
        /// one or overlap, so that there is no line between them
        /// </returns>
        private IReadOnlyList<Point>? RectilinearRoute(Box source, Box target, Point sourceReference, Point targetReference, List<(Point SourceRelative, Point TargetRelative)> bendpoints)
        {
            var persisted = new List<Point> { sourceReference, targetReference };

            if (bendpoints.Count > 1)
            {
                persisted = ResolveBendpoints(bendpoints, sourceReference, targetReference);

                // Not rounded, because it matters whether the two are in line.
                persisted[0] = sourceReference + bendpoints[0].SourceRelative;
                persisted[^1] = targetReference + bendpoints[^1].TargetRelative;
            }

            var isLoop = ReferenceEquals(source, target);
            var route = this.RouteThrough(source, target, sourceReference, targetReference, persisted);

            if (route == null || isLoop || (LeavesSquarely(source, route[0], route[1]) && LeavesSquarely(target, route[^1], route[^2])))
            {
                return route;
            }

            // The route runs into one of the boxes: once more, from the bends it has now.
            return this.RouteThrough(source, target, sourceReference, targetReference, route) ?? route;
        }

        /// <summary>
        /// Joins two boxes through the bends of a route.
        /// </summary>
        /// <param name="source">the source box</param>
        /// <param name="target">the target box</param>
        /// <param name="sourceReference">the source anchor reference point</param>
        /// <param name="targetReference">the target anchor reference point</param>
        /// <param name="route">the route, of which the two ends are replaced</param>
        /// <returns>the rectilinear route, or <c>null</c> when there is no line between the boxes</returns>
        private List<Point>? RouteThrough(Box source, Box target, Point sourceReference, Point targetReference, IReadOnlyList<Point> route)
        {
            var bends = SimplifyRoute(Square(route.Skip(1).Take(route.Count - 2).ToList(), null, null)).ToList();

            if (!ReferenceEquals(source, target))
            {
                var inSource = bends.TakeWhile(bend => HasInside(source, bend)).ToList();
                bends.RemoveRange(0, inSource.Count);

                var inTarget = Enumerable.Reverse(bends).TakeWhile(bend => HasInside(target, bend)).ToList();
                bends.RemoveRange(bends.Count - inTarget.Count, inTarget.Count);

                if (bends.Count == 0 && Between(source, target, inSource.Append(route[0]).First(), inTarget.Append(route[^1]).First()) is { } middle)
                {
                    bends.Add(middle);
                }
            }

            bends = Straighten(bends);

            var points = new List<Point>();

            if (bends.Count > 0)
            {
                points.Add(this.AttachAcross(source, sourceReference, bends[0]));
                points.AddRange(bends);
                points.Add(this.AttachAcross(target, targetReference, bends[^1]));
            }
            else if (ReferenceEquals(source, target) || Overlap(source, target))
            {
                return null;
            }
            else
            {
                var start = WholePixels(this.AttachTo(source, sourceReference, targetReference));
                var end = WholePixels(this.AttachTo(target, targetReference, start));
                var halfway = new Point(Math.Abs(end.X - start.X) / 2, Math.Abs(end.Y - start.Y) / 2);

                points.Add(start);
                points.Add(WholePixels(MoveOff(source, start, halfway)));
                points.Add(WholePixels(MoveOff(target, end, halfway)));
                points.Add(end);
            }

            var simplified = SimplifyRoute(Square(points, IsOnVerticalLine(source, points[0]), IsOnVerticalLine(target, points[^1]))).ToList();
            return simplified.Count > 1 ? simplified : null;
        }

        /// <summary>
        /// Moves the ends of a rectilinear route to the middle of the side they are on, for an edge
        /// whose style asks for that.
        /// </summary>
        /// <param name="points">the route</param>
        /// <param name="source">the source box</param>
        /// <param name="target">the target box</param>
        /// <param name="centering">which ends the style centers, or <c>null</c> for none</param>
        /// <returns>the route</returns>
        private static IReadOnlyList<Point> CenterEnds(IReadOnlyList<Point> points, Box source, Box target, CenteringStyle? centering)
        {
            var route = points.ToList();
            var isBoth = centering == CenteringStyle.Both;

            if (isBoth || centering == CenteringStyle.Source)
            {
                CenterStart(route, Center(source));
            }

            if (isBoth || centering == CenteringStyle.Target)
            {
                route.Reverse();
                CenterStart(route, Center(target));
                route.Reverse();
            }

            return SimplifyRoute(route);
        }

        /// <summary>
        /// Moves the first line of a rectilinear route in line with the centre of the box it starts at.
        /// </summary>
        /// <param name="route">the route, changed in place</param>
        /// <param name="center">the centre of the box</param>
        private static void CenterStart(List<Point> route, Point center)
        {
            var vertical = Math.Abs(route[0].X - route[1].X) <= SamePosition;

            if (route.Count == 2)
            {
                // A straight line gets a jog halfway, so that its other end stays where it is.
                var middle = new Point(Math.Floor((route[0].X + route[1].X) / 2), Math.Floor((route[0].Y + route[1].Y) / 2));
                route.InsertRange(1, new[] { middle, middle });
            }
            else if (route.Count == 3 && TurnsAround(route, center))
            {
                var bend = vertical
                    ? new Point(route[0].X, route[0].Y + (Math.Sign(route[1].Y - route[0].Y) * CenteredLineLength))
                    : new Point(route[0].X + (Math.Sign(route[1].X - route[0].X) * CenteredLineLength), route[0].Y);
                route.InsertRange(1, new[] { bend, bend });
            }

            for (var index = 0; index < 2; index++)
            {
                route[index] = vertical ? new Point(center.X, route[index].Y) : new Point(route[index].X, center.Y);
            }
        }

        /// <summary>
        /// Whether the last line of a route with one corner would run the other way when the first line
        /// moves to the centre of its box.
        /// </summary>
        /// <param name="route">the route, of three points</param>
        /// <param name="center">the centre of the box the route starts at</param>
        /// <returns>true when it would</returns>
        private static bool TurnsAround(List<Point> route, Point center)
        {
            var (corner, end) = (route[1], route[2]);

            return Math.Abs(corner.X - end.X) <= SamePosition
                ? (end.Y > corner.Y) != (end.Y > center.Y)
                : (end.X > corner.X) != (end.X > center.X);
        }

        /// <summary>
        /// The centre of a box.
        /// </summary>
        /// <param name="box">the box</param>
        /// <returns>the centre</returns>
        private static Point Center(Box box)
        {
            return box.Position + new Point((box.Width ?? 0) / 2, (box.Height ?? 0) / 2);
        }

        /// <summary>
        /// Adds a corner between any two points of a route that are neither above nor beside each other.
        /// </summary>
        /// <param name="points">the points</param>
        /// <param name="startsVertical">whether the first line is vertical, or <c>null</c> when it can be either</param>
        /// <param name="endsVertical">whether the last line is vertical, or <c>null</c> when it can be either</param>
        /// <returns>the rectilinear route</returns>
        private static List<Point> Square(List<Point> points, bool? startsVertical, bool? endsVertical)
        {
            var route = points.Take(1).ToList();
            var vertical = startsVertical;

            for (var index = 1; index < points.Count; index++)
            {
                var last = route[^1];
                var next = points[index];

                if (Math.Abs(next.X - last.X) > SamePosition && Math.Abs(next.Y - last.Y) > SamePosition)
                {
                    var first = index == points.Count - 1 && endsVertical is { } ends
                        ? !ends
                        : vertical ?? Math.Abs(next.X - last.X) >= Math.Abs(next.Y - last.Y);

                    route.Add(first ? new Point(last.X, next.Y) : new Point(next.X, last.Y));
                    vertical = !first;
                }
                else
                {
                    vertical = Math.Abs(next.X - last.X) <= SamePosition;
                }

                route.Add(next);
            }

            return route;
        }

        /// <summary>
        /// Takes the jogs of a few pixels out of a rectilinear route.
        /// </summary>
        /// <param name="points">the bends of the route</param>
        /// <returns>the bends that are left</returns>
        private static List<Point> Straighten(IReadOnlyList<Point> points)
        {
            var route = points.ToList();
            var isChanged = false;

            for (var index = 1; index < route.Count - 1;)
            {
                var isNearPrevious = Distance(route[index - 1], route[index]) <= JogTolerance;

                if (!isNearPrevious && DistanceToLine(route[index], route[index - 1], route[index + 1]) >= JogTolerance - 0.5)
                {
                    index++;
                    continue;
                }

                route.RemoveAt(index);
                index = Math.Max(1, index - 1);
                isChanged = true;
            }

            for (var index = 1; isChanged && index < route.Count; index++)
            {
                var (previous, point) = (route[index - 1], route[index]);

                route[index] = Math.Abs(point.X - previous.X) < JogTolerance ? new Point(previous.X, point.Y)
                    : Math.Abs(point.Y - previous.Y) < JogTolerance ? new Point(point.X, previous.Y)
                    : point;
            }

            if (route.Count == 2 && Distance(route[0], route[1]) <= JogTolerance)
            {
                route.RemoveAt(0);
            }

            return route;
        }

        /// <summary>
        /// The bend halfway between two boxes, for an edge whose persisted ends are in line with each
        /// other and which has no other bends.
        /// </summary>
        /// <param name="source">the source box</param>
        /// <param name="target">the target box</param>
        /// <param name="start">the persisted start</param>
        /// <param name="end">the persisted end</param>
        /// <returns>the bend, or <c>null</c> when the ends are not in line</returns>
        private static Point? Between(Box source, Box target, Point start, Point end)
        {
            if (Math.Abs(start.X - end.X) <= InLineTolerance)
            {
                return new Point(start.X, Halfway(source.Position.Y, source.Height ?? 0, target.Position.Y, target.Height ?? 0));
            }

            if (Math.Abs(start.Y - end.Y) <= InLineTolerance)
            {
                return new Point(Halfway(source.Position.X, source.Width ?? 0, target.Position.X, target.Width ?? 0), start.Y);
            }

            return null;
        }

        /// <summary>
        /// The middle of the space between two boxes, along one axis.
        /// </summary>
        /// <param name="source">the start of the source box</param>
        /// <param name="sourceSize">the size of the source box</param>
        /// <param name="target">the start of the target box</param>
        /// <param name="targetSize">the size of the target box</param>
        /// <returns>the middle, in whole pixels</returns>
        private static double Halfway(double source, double sourceSize, double target, double targetSize)
        {
            return Math.Floor((source < target ? source + sourceSize + target : source + target + targetSize) / 2);
        }

        /// <summary>
        /// The point where a horizontal or vertical line from a bend attaches to a box. A bend that is
        /// neither above nor beside the box attaches as in <see cref="AttachTo"/>.
        /// </summary>
        /// <param name="box">the box the edge attaches to</param>
        /// <param name="reference">the anchor reference point</param>
        /// <param name="bend">the bend next to the box</param>
        /// <returns>the attachment point</returns>
        private Point AttachAcross(Box box, Point reference, Point bend)
        {
            var isAbove = bend.X >= box.Position.X && bend.X <= box.Position.X + (box.Width ?? 0);
            var isBeside = bend.Y >= box.Position.Y && bend.Y <= box.Position.Y + (box.Height ?? 0);

            if (!isAbove && !isBeside)
            {
                return this.AttachTo(box, reference, bend);
            }

            var vertical = isAbove && (!isBeside || IsOnVerticalLine(box, reference));
            var own = vertical ? new Point(bend.X, reference.Y) : new Point(reference.X, bend.Y);

            return BorderCrossing(box, own, bend) is { } crossing
                ? this.VisiblePoint(box, crossing, vertical)
                : this.AttachTo(box, reference, bend);
        }

        /// <summary>
        /// The point where an edge that would end at the border of a box meets what the box shows. An
        /// image can be transparent up to some distance from its border.
        /// </summary>
        /// <param name="box">the box</param>
        /// <param name="end">the end of the edge, on the border</param>
        /// <param name="vertical">whether the edge ends in a vertical line, or <c>null</c> for a slanted one</param>
        /// <returns>the point, which is the end itself for a box that is not drawn as an image</returns>
        private Point VisiblePoint(Box box, Point end, bool? vertical)
        {
            var width = (int)(box.Width ?? 0);
            var height = (int)(box.Height ?? 0);

            if (box.Style.Resolved.Shape is ShapeKind.Line or ShapeKind.None || box.Style.Resolved.ImagePath is not { } imagePath || width < 1 || height < 1)
            {
                return end;
            }

            var x = end.X - box.Position.X;
            var y = end.Y - box.Position.Y;
            var down = vertical ?? IsOnVerticalLine(box, end);
            var fromFarSide = down ? y >= height / 2d : x >= width / 2d;
            var (depth, breadth, position) = down ? (height, width, (int)x) : (width, height, (int)y);

            // Straight into the image, and where that meets nothing, a little further to either side.
            foreach (var across in Enumerable.Range(0, breadth).SelectMany(step => new[] { position + step, position - step }).Where(value => value >= 0 && value < breadth))
            {
                for (var step = 0; step < depth; step++)
                {
                    var along = fromFarSide ? depth - 1 - step : step;
                    var (column, row) = down ? (across, along) : (along, across);

                    if (!this.imageMetrics.IsTransparent(imagePath, (column + 0.5) / width, (row + 0.5) / height))
                    {
                        var inward = fromFarSide ? along + 1 : along;
                        var sideways = vertical == null && across != position ? across : down ? x : y;

                        return box.Position + (down ? new Point(sideways, inward) : new Point(inward, sideways));
                    }
                }
            }

            return end;
        }

        /// <summary>
        /// Whether a route leaves a box through the side its end is on, without passing through the box.
        /// </summary>
        /// <param name="box">the box</param>
        /// <param name="end">the end of the route at the box</param>
        /// <param name="next">the point next to it</param>
        /// <returns>true when it does</returns>
        private static bool LeavesSquarely(Box box, Point end, Point next)
        {
            var left = next.X < box.Position.X;
            var right = next.X > box.Position.X + (box.Width ?? 0);
            var above = next.Y < box.Position.Y;
            var below = next.Y > box.Position.Y + (box.Height ?? 0);

            if (Math.Abs(end.X - next.X) <= SamePosition)
            {
                var isNearTop = end.Y - box.Position.Y < (box.Height ?? 0) / 2;
                return !left && !right && (isNearTop ? above : below);
            }

            var isNearLeft = end.X - box.Position.X < (box.Width ?? 0) / 2;
            return !above && !below && (isNearLeft ? left : right);
        }

        /// <summary>
        /// Whether a point lies in a box, its left and top border included.
        /// </summary>
        /// <param name="box">the box</param>
        /// <param name="point">the point</param>
        /// <returns>true when it does</returns>
        private static bool HasInside(Box box, Point point)
        {
            return point.X >= box.Position.X
                && point.Y >= box.Position.Y
                && point.X < box.Position.X + (box.Width ?? 0)
                && point.Y < box.Position.Y + (box.Height ?? 0);
        }

        /// <summary>
        /// Whether an edge that ends at a point leaves the box through its top or bottom, which is the
        /// case when the point is nearer to one of those than to the left and the right side.
        /// </summary>
        /// <param name="box">the box</param>
        /// <param name="end">the point</param>
        /// <returns>true for the top and the bottom</returns>
        private static bool IsOnVerticalLine(Box box, Point end)
        {
            var toSide = Math.Min(Math.Abs(end.X - box.Position.X), Math.Abs(end.X - box.Position.X - (box.Width ?? 0)));
            var toTopOrBottom = Math.Min(Math.Abs(end.Y - box.Position.Y), Math.Abs(end.Y - box.Position.Y - (box.Height ?? 0)));

            return toTopOrBottom <= toSide;
        }

        /// <summary>
        /// Moves the end of an edge straight away from the side of the box it is on.
        /// </summary>
        /// <param name="box">the box</param>
        /// <param name="end">the end</param>
        /// <param name="distance">how far, in both directions</param>
        /// <returns>the point</returns>
        private static Point MoveOff(Box box, Point end, Point distance)
        {
            if (IsOnVerticalLine(box, end))
            {
                return new Point(end.X, end.Y - box.Position.Y <= (box.Height ?? 0) / 2 ? end.Y - distance.Y : end.Y + distance.Y);
            }

            return new Point(end.X - box.Position.X <= (box.Width ?? 0) / 2 ? end.X - distance.X : end.X + distance.X, end.Y);
        }

        /// <summary>
        /// The distance between two points.
        /// </summary>
        /// <param name="first">the one point</param>
        /// <param name="second">the other point</param>
        /// <returns>the distance</returns>
        private static double Distance(Point first, Point second)
        {
            return Math.Sqrt(Math.Pow(first.X - second.X, 2) + Math.Pow(first.Y - second.Y, 2));
        }

        /// <summary>
        /// The distance from a point to the line through two others.
        /// </summary>
        /// <param name="point">the point</param>
        /// <param name="from">a point of the line</param>
        /// <param name="to">another point of the line</param>
        /// <returns>the distance, which is that to the first point when the two are the same</returns>
        private static double DistanceToLine(Point point, Point from, Point to)
        {
            var length = Distance(from, to);

            return length <= SamePosition
                ? Distance(point, from)
                : Math.Abs(((to.X - from.X) * (point.Y - from.Y)) - ((to.Y - from.Y) * (point.X - from.X))) / length;
        }

        /// <summary>
        /// Simplifies a rectilinear route: drops consecutive duplicate points and axis-aligned
        /// collinear midpoints, so a connector whose facing centres align on the crossing axis
        /// collapses to a single straight segment rather than carrying a redundant turn.
        /// </summary>
        /// <param name="points">the route points</param>
        /// <returns>the simplified route</returns>
        private static IReadOnlyList<Point> SimplifyRoute(IReadOnlyList<Point> points)
        {
            var result = points.Take(1).ToList();
            for (var i = 1; i < points.Count; i++)
            {
                var point = points[i];
                if (Math.Abs(point.X - result[^1].X) < 0.001 && Math.Abs(point.Y - result[^1].Y) < 0.001)
                {
                    continue;
                }

                if (result.Count >= 2)
                {
                    var previous = result[^2];
                    var last = result[^1];
                    var collinearVertical = Math.Abs(previous.X - last.X) < 0.001 && Math.Abs(last.X - point.X) < 0.001;
                    var collinearHorizontal = Math.Abs(previous.Y - last.Y) < 0.001 && Math.Abs(last.Y - point.Y) < 0.001;
                    if (collinearVertical || collinearHorizontal)
                    {
                        result[^1] = point;
                        continue;
                    }
                }

                result.Add(point);
            }

            return result;
        }

        /// <summary>
        /// The point where the segment from an anchor reference point toward the adjacent route
        /// point crosses the box's boundary — the endpoint GMF's slidable anchor computes at
        /// render time. When the segment never crosses the boundary (the reference sits on the
        /// boundary already facing outward, the adjacent point lies inside the box, or the
        /// geometry is degenerate) the reference point itself stands.
        /// </summary>
        /// <param name="box">the box the edge end attaches to</param>
        /// <param name="reference">the anchor reference point, on or in the box</param>
        /// <param name="toward">the adjacent route point the edge heads to</param>
        /// <returns>the boundary crossing, or the reference point</returns>
        private static Point ClipToBoundary(Box box, Point reference, Point toward)
        {
            var deltaX = toward.X - reference.X;
            var deltaY = toward.Y - reference.Y;

            double exitX;
            if (deltaX > 0)
            {
                exitX = (box.Position.X + (box.Width ?? 0) - reference.X) / deltaX;
            }
            else if (deltaX < 0)
            {
                exitX = (box.Position.X - reference.X) / deltaX;
            }
            else
            {
                exitX = double.PositiveInfinity;
            }

            double exitY;
            if (deltaY > 0)
            {
                exitY = (box.Position.Y + (box.Height ?? 0) - reference.Y) / deltaY;
            }
            else if (deltaY < 0)
            {
                exitY = (box.Position.Y - reference.Y) / deltaY;
            }
            else
            {
                exitY = double.PositiveInfinity;
            }

            var exit = Math.Min(exitX, exitY);

            if (double.IsInfinity(exit) || exit < 0 || exit >= 1)
            {
                return reference;
            }

            return reference + new Point(exit * deltaX, exit * deltaY);
        }

        /// <summary>
        /// The absolute anchor point on a box: the box position plus the anchor fraction of its
        /// persisted size. A missing or non-identity anchor is the GMF default, the view's center;
        /// an unpersisted dimension contributes no offset.
        /// </summary>
        /// <param name="box">the box the edge end attaches to</param>
        /// <param name="anchor">the persisted anchor, or <c>null</c></param>
        /// <param name="representationId">the uid of the representation being built, named by the geometry traces</param>
        /// <returns>the absolute anchor point</returns>
        private Point AnchorPoint(Box box, NotationModel.IAnchor? anchor, string? representationId)
        {
            var fraction = DiagramBuilderBase.ParseAnchorFraction(anchor);

            if (fraction == null && (anchor as NotationModel.IIdentityAnchor)?.Id is { Length: > 0 } anchorId)
            {
                this.logger.LogDebug(
                    "The identity anchor id {AnchorId} on {Box} of representation {Uid} is not a fraction; the edge end falls back to the view centre",
                    anchorId,
                    box.Identifier,
                    representationId);
            }

            return DiagramBuilderBase.FractionPoint(box, fraction ?? CenterAnchor);
        }

        /// <summary>
        /// Reports the persisted bendpoint entries <see cref="DiagramBuilderBase.ParseBendpoints"/> discarded as
        /// malformed. The route keeps the entries that did parse, so the only visible consequence
        /// is a bend Capella draws that Auriga does not.
        /// </summary>
        /// <param name="persistedBendpoints">the raw persisted bendpoint list, or <c>null</c></param>
        /// <param name="parsedCount">the number of entries that parsed</param>
        /// <param name="notationEdge">the notation edge the list belongs to</param>
        /// <param name="representationId">the uid of the representation being built</param>
        private void ReportSkippedBendpoints(string? persistedBendpoints, int parsedCount, NotationModel.IEdge notationEdge, string? representationId)
        {
            if (string.IsNullOrEmpty(persistedBendpoints))
            {
                return;
            }

            var persistedCount = persistedBendpoints.Split('$').Length;

            if (persistedCount > parsedCount)
            {
                this.logger.LogDebug(
                    "Skipped {Skipped} of {Persisted} malformed bendpoint entries on edge {Edge} of representation {Uid}: {Bendpoints}",
                    persistedCount - parsedCount,
                    persistedCount,
                    notationEdge.Id,
                    representationId,
                    persistedBendpoints);
            }
        }
    }
}
