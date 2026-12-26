// ------------------------------------------------------------------------------------------------
// <copyright file="EdgeRouterTestFixture.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Reporting.Tests
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    using Auriga.Reporting.Builders;
    using Auriga.Reporting.Drawing;
    using Auriga.Reporting.Icons;
    using Auriga.Reporting.Model;

    using Microsoft.Extensions.Logging.Abstractions;

    using NUnit.Framework;

    using CenteringStyle = Auriga.Diagram.Diagram.Description.CenteringStyle;
    using Notation = Auriga.Diagram.Notation;
    using SiriusDiagram = Auriga.Diagram.Diagram;

    /// <summary>
    /// Tests the <see cref="EdgeRouter"/> on its own, without building a diagram: one route for each
    /// routing style, an edge of which an end is not on a box, and edges on top of each other. The
    /// details of the persisted routes are covered by <see cref="PersistedRouteTestFixture"/>.
    /// </summary>
    [TestFixture]
    public class EdgeRouterTestFixture
    {
        private readonly EdgeRouter router = new(new ImageMetrics(new CapellaIconRegistry(NullLoggerFactory.Instance)), NullLoggerFactory.Instance);

        [Test]
        public void Verify_that_a_tree_edge_runs_over_a_line_just_below_its_parent()
        {
            var route = this.router.Route(Edge(SiriusDiagram.EdgeRouting.Tree, "[900, 900, 900, 900]$[950, 950, 950, 950]"), Box(0, 200), Box(200, 0), null);

            Assert.That(route, Is.EqualTo(new[] { new Point(50, 200), new Point(50, 76), new Point(250, 76), new Point(250, 60) }), "the persisted bendpoints are not used");
        }

        [Test]
        public void Verify_that_the_tree_edges_of_a_parent_share_the_persisted_trunk()
        {
            var parent = Box(200, 0);

            // The persisted trunk is at 280, 90.
            var persisted = TreeEdge(Box(0, 200), parent, "[0, -30, -200, 170]$[0, -140, -200, 60]$[230, -140, 30, 60]$[230, -170, 30, 30]");
            var stale = TreeEdge(Box(400, 200), parent, "[900, 900, 900, 900]$[950, 900, 950, 900]$[950, 950, 950, 950]$[990, 950, 990, 950]");
            var other = TreeEdge(Box(0, 500), Box(200, 300), string.Empty);

            this.router.AlignTreeEdges(new[] { persisted, stale, other });

            Assert.Multiple(() =>
            {
                Assert.That(persisted.Route, Is.EqualTo(new[] { new Point(50, 200), new Point(50, 90), new Point(280, 90), new Point(280, 60) }));
                Assert.That(stale.Route, Is.EqualTo(new[] { new Point(450, 200), new Point(450, 90), new Point(280, 90), new Point(280, 60) }), "it takes over the trunk of the other one");
                Assert.That(other.Route, Is.EqualTo(new[] { new Point(50, 500), new Point(50, 376), new Point(250, 376), new Point(250, 360) }), "another parent has a trunk of its own");
            });
        }

        [Test]
        public void Verify_that_a_child_right_below_the_trunk_has_a_straight_line()
        {
            var edge = TreeEdge(Box(2, 200), Box(0, 0), string.Empty);

            this.router.AlignTreeEdges(new[] { edge });

            Assert.That(edge.Route.Select(point => point.X), Is.All.EqualTo(50));
        }

        [Test]
        public void Verify_that_children_above_their_parent_have_a_trunk_above_it()
        {
            var edge = TreeEdge(Box(0, 0), Box(200, 200), string.Empty);

            this.router.AlignTreeEdges(new[] { edge });

            Assert.That(edge.Route, Is.EqualTo(new[] { new Point(50, 60), new Point(50, 184), new Point(250, 184), new Point(250, 200) }));
        }

        [Test]
        public void Verify_that_only_tree_edges_between_two_rows_are_aligned()
        {
            var straight = new Edge("edge", new[] { new Point(1, 2), new Point(3, 4) }, Edge(SiriusDiagram.EdgeRouting.Straight, string.Empty), new Style(null, new List<Notation.IStyle>())) { Source = Box(0, 200), Target = Box(200, 0) };
            var beside = TreeEdge(Box(0, 0), Box(200, 0), string.Empty);

            this.router.AlignTreeEdges(new[] { straight, beside });

            Assert.Multiple(() =>
            {
                Assert.That(straight.Route, Is.EqualTo(new[] { new Point(1, 2), new Point(3, 4) }));
                Assert.That(beside.Route, Is.Empty, "it keeps the route it was built with");
                Assert.That(() => this.router.AlignTreeEdges(null!), Throws.ArgumentNullException);
            });
        }

        [Test]
        public void Verify_that_a_manhattan_edge_follows_its_persisted_route()
        {
            var route = this.router.Route(Edge(SiriusDiagram.EdgeRouting.Manhattan, "[4, 30, 304, -70]$[4, 105, 304, 5]$[-250, 105, 50, 5]"), Box(300, 0), Box(0, 100), null);

            Assert.That(route, Is.EqualTo(new[] { new Point(354, 60), new Point(354, 135), new Point(100, 135) }));
        }

        [TestCase(CenteringStyle.None, "70,60 70,110")]
        [TestCase(CenteringStyle.Both, "50,60 50,85 60,85 60,110")]
        [TestCase(CenteringStyle.Source, "50,60 50,85 70,85 70,110")]
        [TestCase(CenteringStyle.Target, "70,60 70,85 60,85 60,110")]
        public void Verify_that_the_ends_of_a_straight_line_are_centered(CenteringStyle centering, string expected)
        {
            var route = this.router.Route(Centered(centering, "[20, 30, 10, -80]$[20, 80, 10, -30]"), Box(0, 0), Box(10, 110), null);

            Assert.That(Text(route), Is.EqualTo(expected));
        }

        [Test]
        public void Verify_that_a_centered_end_moves_the_line_next_to_it()
        {
            var route = this.router.Route(Centered(CenteringStyle.Both, "[4, 30, 304, -70]$[4, 105, 304, 5]$[-250, 105, 50, 5]"), Box(300, 0), Box(0, 100), null);

            Assert.That(Text(route), Is.EqualTo("350,60 350,130 100,130"));
        }

        [Test]
        public void Verify_that_a_centered_end_does_not_reverse_the_other_end()
        {
            // The centre of the source is to the right of where the edge enters the target.
            var route = this.router.Route(Centered(CenteringStyle.Source, "[-40, 30, -60, -70]$[-40, 100, -60, 0]$[-30, 100, -50, 0]"), Box(300, 0), Box(320, 100), null);

            Assert.That(Text(route), Is.EqualTo("350,60 350,80 310,80 310,130 320,130"));
        }

        [Test]
        public void Verify_that_an_edge_ends_at_the_visible_part_of_an_image()
        {
            var framed = new EdgeRouter(new FramedImage(0.2), NullLoggerFactory.Instance);

            var rectilinear = framed.Route(Edge(SiriusDiagram.EdgeRouting.Manhattan, "[4, 30, 304, -70]$[4, 105, 304, 5]$[-250, 105, 50, 5]"), Image(300, 0), Image(0, 100), null);
            var straight = framed.Route(Edge(SiriusDiagram.EdgeRouting.Straight, string.Empty), Image(0, 0), Image(300, 200), null);

            Assert.Multiple(() =>
            {
                Assert.That(Text(rectilinear), Is.EqualTo("354,48 354,135 80,135"), "the lines become longer");
                Assert.That(Text(straight), Is.EqualTo("79,48 320,212"), "a line that passes the image moves sideways to it");
            });
        }

        [TestCase(0.6, ShapeKind.Rectangle, TestName = "Verify_that_an_edge_ends_at_the_border_of_an_invisible_image")]
        [TestCase(0.2, ShapeKind.None, TestName = "Verify_that_an_edge_ends_at_the_border_of_a_box_that_does_not_show_its_image")]
        public void Verify_that_an_edge_ends_at_the_border(double margin, ShapeKind shape)
        {
            var (source, target) = (Image(0, 0), Image(0, 110));
            source.Style.Resolved.Shape = shape;
            target.Style.Resolved.Shape = shape;

            var route = new EdgeRouter(new FramedImage(margin), NullLoggerFactory.Instance).Route(Edge(SiriusDiagram.EdgeRouting.Manhattan, string.Empty), source, target, null);

            Assert.That(Text(route), Is.EqualTo("50,60 50,110"));
        }

        [Test]
        public void Verify_that_a_straight_edge_joins_the_facing_borders()
        {
            var route = this.router.Route(Edge(SiriusDiagram.EdgeRouting.Straight, string.Empty), Box(0, 0), Box(300, 0), null);

            Assert.That(route, Is.EqualTo(new[] { new Point(100, 30), new Point(300, 30) }));
        }

        [Test]
        public void Verify_that_an_edge_without_a_sirius_element_is_routed_as_a_straight_one()
        {
            var route = this.router.Route(new Notation.Edge { Id = "note-attachment" }, Box(0, 0), Box(300, 0), null);

            Assert.That(route, Is.EqualTo(new[] { new Point(100, 30), new Point(300, 30) }));
        }

        [Test]
        public void Verify_that_an_edge_with_one_end_on_a_box_keeps_its_persisted_other_end()
        {
            var edge = Edge(SiriusDiagram.EdgeRouting.Straight, "[0, 0, -150, 0]$[150, 0, 0, 0]");

            Assert.Multiple(() =>
            {
                Assert.That(this.router.Route(edge, Box(0, 0), null, null), Is.EqualTo(new[] { new Point(100, 30), new Point(200, 30) }), "only the source is on a box");
                Assert.That(this.router.Route(edge, null, Box(300, 0), null), Is.EqualTo(new[] { new Point(200, 30), new Point(300, 30) }), "only the target is on a box");
                Assert.That(this.router.Route(edge, null, null, null), Is.Empty, "neither end is on a box");
            });
        }

        [Test]
        public void Verify_that_edges_on_top_of_each_other_are_moved_apart()
        {
            var one = Routed(new Point(0, 0), new Point(100, 0));
            var reversed = Routed(new Point(100, 0), new Point(0, 0));
            var other = Routed(new Point(0, 50), new Point(100, 50));

            this.router.SeparateCoincidentEdges(new[] { one, reversed, other });

            Assert.Multiple(() =>
            {
                Assert.That(one.Route, Is.EqualTo(new[] { new Point(0, -8), new Point(100, -8) }));
                Assert.That(reversed.Route, Is.EqualTo(new[] { new Point(100, 8), new Point(0, 8) }), "an edge in the opposite direction lies on the same line");
                Assert.That(other.Route, Is.EqualTo(new[] { new Point(0, 50), new Point(100, 50) }), "an edge of its own is left where it is");
            });
        }

        private static string Text(IEnumerable<Point> route)
        {
            return string.Join(" ", route.Select(point => FormattableString.Invariant($"{point.X},{point.Y}")));
        }

        private static Notation.Edge Centered(CenteringStyle centering, string points)
        {
            var edge = Edge(SiriusDiagram.EdgeRouting.Manhattan, points);
            ((SiriusDiagram.EdgeStyle)((SiriusDiagram.DEdge)edge.Element!).OwnedStyle!).Centered = centering;

            return edge;
        }

        private static Box Image(double x, double y)
        {
            var box = Box(x, y);
            box.Style.Resolved.ImagePath = "image";

            return box;
        }

        private static Box Box(double x, double y)
        {
            return new Box("box", new Point(x, y), new Notation.Node(), new Style(null, new List<Notation.IStyle>())) { Width = 100, Height = 60 };
        }

        private static Notation.Edge Edge(SiriusDiagram.EdgeRouting routing, string points)
        {
            return new Notation.Edge
            {
                Id = "n-edge",
                Element = new SiriusDiagram.DEdge { Id = "edge", OwnedStyle = new SiriusDiagram.EdgeStyle { RoutingStyle = routing } },
                Bendpoints = new Notation.RelativeBendpoints { Points = points },
            };
        }

        private static Edge TreeEdge(Box child, Box parent, string points)
        {
            var notationEdge = Edge(SiriusDiagram.EdgeRouting.Tree, points);

            return new Edge("edge", new List<Point>(), notationEdge, new Style(null, new List<Notation.IStyle>()))
            {
                SiriusElement = (SiriusDiagram.DEdge)notationEdge.Element!,
                Source = child,
                Target = parent,
            };
        }

        private static Edge Routed(params Point[] route)
        {
            return new Edge("edge", route, new Notation.Edge(), new Style(null, new List<Notation.IStyle>()));
        }

        /// <summary>
        /// Image metrics for which every image is transparent up to some distance from its border.
        /// </summary>
        private sealed class FramedImage : IImageMetrics
        {
            private readonly double margin;

            public FramedImage(double margin)
            {
                this.margin = margin;
            }

            public (int Width, int Height)? Size(string imagePath)
            {
                return (100, 60);
            }

            public bool IsTransparent(string imagePath, double x, double y)
            {
                return x < this.margin || x > 1 - this.margin || y < this.margin || y > 1 - this.margin;
            }
        }
    }
}
