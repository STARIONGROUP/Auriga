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

    using Auriga.Reporting.Model;

    using Microsoft.Extensions.Logging;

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
        /// The deviation, in pixels, up to which a persisted segment counts as axis-aligned and the
        /// two ends of a route count as agreeing: GMF persists bendpoints as whole pixels.
        /// </summary>
        private const double RouteTolerance = 2;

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
        /// Initializes a new instance of the <see cref="EdgeRouter"/> class.
        /// </summary>
        /// <param name="loggerFactory">the factory the router creates its logger from</param>
        /// <exception cref="ArgumentNullException">the logger factory is null</exception>
        public EdgeRouter(ILoggerFactory loggerFactory)
        {
            if (loggerFactory == null)
            {
                throw new ArgumentNullException(nameof(loggerFactory));
            }

            this.logger = loggerFactory.CreateLogger<EdgeRouter>();
        }

        /// <summary>
        /// Builds the absolute route polyline. GMF persists the connection's two endpoints as the
        /// first and last entries of the bendpoint list but recomputes them at render time (see
        /// <see cref="ObliqueRoute"/>), so the persisted first and last entries are stale artifacts.
        /// A Manhattan edge is the exception: its first and last entries are the ends Capella draws,
        /// so the route keeps every entry (see <see cref="ManhattanRoute"/>).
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

            var routing = ((notationEdge.Element as SiriusDiagramModel.IDEdge)?.OwnedStyle as SiriusDiagramModel.IEdgeStyle)?.RoutingStyle;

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
                // A Manhattan edge follows its persisted route, ends included. Without a usable one
                // it is still rectilinear, between the facing sides of the two boxes, and not the
                // anchor-reference line that clips to a diagonal corner.
                if (routing == SiriusDiagramModel.EdgeRouting.Manhattan
                    && (ManhattanRoute(source!, target!, refSource, refTarget, bendpoints)
                        ?? (bendpoints.Count <= 2 ? OrthogonalRoute(source!, target!, refSource, refTarget) : null)) is { } orthogonal)
                {
                    return orthogonal;
                }

                return ObliqueRoute(source!, target!, refSource, refTarget, bendpoints);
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
        private static IReadOnlyList<Point> ObliqueRoute(Box source, Box target, Point sourceReference, Point targetReference, List<(Point SourceRelative, Point TargetRelative)> bendpoints)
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

            var start = AttachTo(source, sourceReference, bends.Count > 0 ? bends[0] : targetReference);
            var end = AttachTo(target, targetReference, bends.Count > 0 ? bends[^1] : start);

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
        private static Point AttachTo(Box box, Point reference, Point next)
        {
            var levelled = Math.Abs(next.X - reference.X) < StraightLineTolerance ? new Point(next.X, reference.Y)
                : Math.Abs(next.Y - reference.Y) < StraightLineTolerance ? new Point(reference.X, next.Y)
                : reference;

            var centre = new Point(box.Position.X + ((box.Width ?? 0) / 2), box.Position.Y + ((box.Height ?? 0) / 2));

            return BorderCrossing(box, levelled, next) ?? BorderCrossing(box, centre, next) ?? centre;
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
        /// The persisted route of a Manhattan edge, every bendpoint entry included. The first and
        /// last entries are where Capella attaches the edge, which is generally not where a line
        /// from the anchor would leave the box: dropping them slants the outer segments. Each entry
        /// is resolved against the source, and the last one against the target, so an edge between
        /// boxes whose rendered distance differs from the persisted one (an auto-sized box) still
        /// reaches both.
        /// </summary>
        /// <param name="source">the source box</param>
        /// <param name="target">the target box</param>
        /// <param name="sourceReference">the source anchor reference point</param>
        /// <param name="targetReference">the target anchor reference point</param>
        /// <param name="bendpoints">the persisted bendpoints</param>
        /// <returns>
        /// the rectilinear route, or <c>null</c> when fewer than two entries are persisted, when they
        /// are not rectilinear, or when an end does not lie at its box
        /// </returns>
        private static IReadOnlyList<Point>? ManhattanRoute(Box source, Box target, Point sourceReference, Point targetReference, List<(Point SourceRelative, Point TargetRelative)> bendpoints)
        {
            if (bendpoints.Count < 2)
            {
                return null;
            }

            var squareRoute = SquareRoute(bendpoints.Select(bendpoint => sourceReference + bendpoint.SourceRelative).ToList());
            if (squareRoute == null)
            {
                return null;
            }

            // Without the entries along a straight run, so that a segment always runs across the next.
            var route = SimplifyRoute(squareRoute).ToList();

            var end = targetReference + bendpoints[^1].TargetRelative;
            var vertical = IsVertical(route[^2], route[^1]);

            if (route.Count > 2)
            {
                // Move the last segment onto the target's end; the segment before it runs across,
                // so it only changes length.
                route[^2] = vertical ? new Point(end.X, route[^2].Y) : new Point(route[^2].X, end.Y);
                route[^1] = end;
            }
            else if (Math.Abs(vertical ? end.X - route[0].X : end.Y - route[0].Y) <= RouteTolerance)
            {
                route[^1] = vertical ? new Point(route[0].X, end.Y) : new Point(end.X, route[0].Y);
            }
            else
            {
                route = Elbow(route[0].X, route[0].Y, end.X, end.Y, vertical).ToList();
            }

            if (!SnapStart(source, route))
            {
                return null;
            }

            route.Reverse();
            var attached = SnapStart(target, route);
            route.Reverse();

            return attached ? SimplifyRoute(route) : null;
        }

        /// <summary>
        /// Makes a persisted route exactly rectilinear, levelling the small deviation a segment
        /// can carry and dropping entries that repeat the point before them.
        /// </summary>
        /// <param name="points">the absolute persisted points</param>
        /// <returns>the levelled route, or <c>null</c> when it is not rectilinear or has no length</returns>
        private static List<Point>? SquareRoute(List<Point> points)
        {
            var route = new List<Point> { points[0] };

            foreach (var point in points.Skip(1))
            {
                var last = route[^1];
                var deltaX = Math.Abs(point.X - last.X);
                var deltaY = Math.Abs(point.Y - last.Y);

                if (deltaX < 0.001 && deltaY < 0.001)
                {
                    continue;
                }

                if (Math.Min(deltaX, deltaY) > RouteTolerance)
                {
                    return null;
                }

                route.Add(deltaX <= deltaY ? new Point(last.X, point.Y) : new Point(point.X, last.Y));
            }

            return route.Count < 2 ? null : route;
        }

        /// <summary>
        /// Moves the start of a rectilinear route along its first segment onto the side of the box
        /// the segment leaves through, first dropping the leading points a bend inside the box
        /// makes redundant.
        /// </summary>
        /// <param name="box">the box the route starts at</param>
        /// <param name="route">the route, changed in place</param>
        /// <returns>false when the first segment does not leave through a side of the box</returns>
        private static bool SnapStart(Box box, List<Point> route)
        {
            var left = box.Position.X;
            var top = box.Position.Y;
            var right = left + (box.Width ?? 0);
            var bottom = top + (box.Height ?? 0);

            while (route.Count > 2 && route[1].X > left && route[1].X < right && route[1].Y > top && route[1].Y < bottom)
            {
                route.RemoveAt(0);
            }

            var start = route[0];
            var next = route[1];

            if (IsVertical(start, next))
            {
                var side = next.Y > start.Y ? bottom : top;
                if (start.X < left - RouteTolerance || start.X > right + RouteTolerance || (next.Y - side) * (next.Y - start.Y) < 0)
                {
                    return false;
                }

                route[0] = new Point(start.X, side);
                return true;
            }

            var edge = next.X > start.X ? right : left;
            if (start.Y < top - RouteTolerance || start.Y > bottom + RouteTolerance || (next.X - edge) * (next.X - start.X) < 0)
            {
                return false;
            }

            route[0] = new Point(edge, start.Y);
            return true;
        }

        /// <summary>
        /// Whether the segment between two points of a rectilinear route is vertical.
        /// </summary>
        /// <param name="from">the segment's start</param>
        /// <param name="to">the segment's end</param>
        /// <returns>true when the segment runs more along y than along x</returns>
        private static bool IsVertical(Point from, Point to)
        {
            return Math.Abs(to.Y - from.Y) > Math.Abs(to.X - from.X);
        }

        /// <summary>
        /// The rectilinear route of a Manhattan edge without a usable persisted route: the connector
        /// leaves the source's facing side and enters the target's facing side — the side chosen by
        /// which gap the boxes sit across — at each end's persisted anchor position along that side
        /// (its middle when the anchor lies on another side, and so says nothing about it), turning
        /// once on the mid-line between them. So a stacked pair with aligned anchors joins by a
        /// clean vertical (or a side-by-side pair by a horizontal), a pair with offset anchors by a
        /// rectilinear step, and neither by a diagonal corner-to-corner line — while the persisted
        /// anchor (an off-centre connection) is honoured. Returns <c>null</c> when the boxes overlap
        /// on both axes, so the caller keeps the generic route.
        /// </summary>
        /// <param name="source">the source box</param>
        /// <param name="target">the target box</param>
        /// <param name="sourceAnchor">the source anchor reference point, positioning the exit along its side</param>
        /// <param name="targetAnchor">the target anchor reference point, positioning the entry along its side</param>
        /// <returns>the orthogonal route, or <c>null</c> when no facing corridor is well-defined</returns>
        private static IReadOnlyList<Point>? OrthogonalRoute(Box source, Box target, Point sourceAnchor, Point targetAnchor)
        {
            var sourceRight = source.Position.X + (source.Width ?? 0);
            var sourceBottom = source.Position.Y + (source.Height ?? 0);
            var targetRight = target.Position.X + (target.Width ?? 0);
            var targetBottom = target.Position.Y + (target.Height ?? 0);

            var sourceX = AlongSide(sourceAnchor.X, source.Position.X, sourceRight);
            var targetX = AlongSide(targetAnchor.X, target.Position.X, targetRight);

            if (target.Position.Y >= sourceBottom)
            {
                return Elbow(sourceX, sourceBottom, targetX, target.Position.Y, vertical: true);
            }

            if (source.Position.Y >= targetBottom)
            {
                return Elbow(sourceX, source.Position.Y, targetX, targetBottom, vertical: true);
            }

            var sourceY = AlongSide(sourceAnchor.Y, source.Position.Y, sourceBottom);
            var targetY = AlongSide(targetAnchor.Y, target.Position.Y, targetBottom);

            if (target.Position.X >= sourceRight)
            {
                return Elbow(sourceRight, sourceY, target.Position.X, targetY, vertical: false);
            }

            if (source.Position.X >= targetRight)
            {
                return Elbow(source.Position.X, sourceY, targetRight, targetY, vertical: false);
            }

            return null;
        }

        /// <summary>
        /// The position at which an edge attaches along a side of a box: that of the anchor, or the
        /// middle when the anchor lies at either end of the side, which would be a corner.
        /// </summary>
        /// <param name="anchor">the anchor's coordinate along the side</param>
        /// <param name="start">the coordinate at which the side starts</param>
        /// <param name="end">the coordinate at which the side ends</param>
        /// <returns>the coordinate to attach at</returns>
        private static double AlongSide(double anchor, double start, double end)
        {
            return anchor <= start + 0.001 || anchor >= end - 0.001 ? (start + end) / 2 : anchor;
        }

        /// <summary>
        /// A one-turn orthogonal connector between two side points: it runs out of the first point
        /// along the facing axis to the mid-line, across, then into the second point. A pair whose
        /// facing centres align on the crossing axis collapses to a single straight segment.
        /// </summary>
        /// <param name="fromX">the exit point's x</param>
        /// <param name="fromY">the exit point's y</param>
        /// <param name="toX">the entry point's x</param>
        /// <param name="toY">the entry point's y</param>
        /// <param name="vertical">true when the boxes are stacked (the corridor runs vertically)</param>
        /// <returns>the orthogonal route</returns>
        private static IReadOnlyList<Point> Elbow(double fromX, double fromY, double toX, double toY, bool vertical)
        {
            if (vertical)
            {
                var midY = (fromY + toY) / 2;
                return SimplifyRoute(new[] { new Point(fromX, fromY), new Point(fromX, midY), new Point(toX, midY), new Point(toX, toY) });
            }

            var midX = (fromX + toX) / 2;
            return SimplifyRoute(new[] { new Point(fromX, fromY), new Point(midX, fromY), new Point(midX, toY), new Point(toX, toY) });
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
            var result = new List<Point> { points[0] };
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
