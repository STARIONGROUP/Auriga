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
    using System.Collections.Generic;

    using Auriga.Reporting.Builders;
    using Auriga.Reporting.Model;

    using Microsoft.Extensions.Logging.Abstractions;

    using NUnit.Framework;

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
        private readonly EdgeRouter router = new(NullLoggerFactory.Instance);

        [Test]
        public void Verify_that_a_tree_edge_runs_over_a_bus_between_the_rows()
        {
            var route = this.router.Route(Edge(SiriusDiagram.EdgeRouting.Tree, "[900, 900, 900, 900]$[950, 950, 950, 950]"), Box(0, 200), Box(200, 0), null);

            Assert.That(route, Is.EqualTo(new[] { new Point(50, 200), new Point(50, 130), new Point(250, 130), new Point(250, 60) }), "the persisted bendpoints are not used");
        }

        [Test]
        public void Verify_that_a_manhattan_edge_follows_its_persisted_route()
        {
            var route = this.router.Route(Edge(SiriusDiagram.EdgeRouting.Manhattan, "[4, 30, 304, -70]$[4, 105, 304, 5]$[-250, 105, 50, 5]"), Box(300, 0), Box(0, 100), null);

            Assert.That(route, Is.EqualTo(new[] { new Point(354, 60), new Point(354, 135), new Point(100, 135) }));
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

        private static Edge Routed(params Point[] route)
        {
            return new Edge("edge", route, new Notation.Edge(), new Style(null, new List<Notation.IStyle>()));
        }
    }
}
