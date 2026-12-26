// ------------------------------------------------------------------------------------------------
// <copyright file="PersistedRouteTestFixture.cs" company="Starion Group S.A.">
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
    using System.IO;
    using System.Linq;

    using Auriga.Reporting.Model;

    using Auriga.Xmi;

    using NUnit.Framework;

    using Notation = Auriga.Diagram.Notation;
    using SiriusDescription = Auriga.Diagram.Viewpoint.Description;
    using SiriusDiagram = Auriga.Diagram.Diagram;

    /// <summary>
    /// The persisted-route tests: a Manhattan edge follows all of its persisted bendpoints, the
    /// contents of a container are inset from its corner, and a straight edge between two ports
    /// that are slightly out of line is levelled. Together these keep an exchange that is horizontal
    /// or vertical in Capella horizontal or vertical in the rendered diagram.
    /// </summary>
    [TestFixture]
    public class PersistedRouteTestFixture : ReportingTestFixtureBase
    {
        private const string Manhattan = "manhattan";

        private IReadOnlyList<Diagram> diagrams = null!;

        [OneTimeSetUp]
        public void SetUp()
        {
            var path = Path.Combine(TestContext.CurrentContext.TestDirectory, "TestData", "In-Flight Entertainment System.aird");
            using var scope = XmiReaderBuilder.Create();
            var result = scope.BuildAirdModelLoader().Load(path);

            this.diagrams = this.DiagramBuilder.BuildAll(result.Elements.Values).ToList();
        }

        [TestCase("[SFCD] Resume VOD Movie")]
        [TestCase("[PFCD] Resume VOD Movie")]
        [TestCase("[PFCD] PFC AND")]
        [TestCase("[PFCD] Broadcast VOD Movie")]
        [TestCase("[OAIB] Watch Movie")]
        [TestCase("[PDFB] [CTX] Play Video Stream on Cabin Screen")]
        [TestCase("[PDFB] [CTX] Run Services")]
        [TestCase("[LDFB] [CTX] Run Passenger Services")]
        public void Verify_that_every_exchange_is_horizontal_or_vertical(string name)
        {
            var edges = this.Diagram(name).Edges;

            Assert.That(edges, Is.Not.Empty);
            Assert.That(edges.Where(edge => !IsRectilinear(edge.Route)).Select(edge => $"{edge.Label?.Text}: {string.Join(" ", edge.Route)}"), Is.Empty);
        }

        [TestCase("[PFCD] Resume VOD Movie", "VOD Movie Status")]
        [TestCase("[PFCD] Resume VOD Movie", "Video Frames")]
        [TestCase("[OAIB] Watch Movie", "Imposed Movie")]
        public void Verify_that_an_edge_between_aligned_boxes_is_one_straight_line(string name, string label)
        {
            Assert.That(this.Diagram(name).Edges.Single(edge => edge.Label?.Text == label).Route, Has.Count.EqualTo(2));
        }

        [Test]
        public void Verify_that_ports_far_out_of_line_keep_their_slanted_link()
        {
            var links = this.Diagram("[PAB] Focus on Network Transport").Edges.Where(edge => edge.SiriusElement?.Name == "Ethernet Connector");

            Assert.That(links.Any(edge => !IsRectilinear(edge.Route)), Is.True, "Capella draws the link between the offset ports as a diagonal");
        }

        [Test]
        public void Verify_that_a_manhattan_edge_keeps_its_first_and_last_bendpoint()
        {
            // Down out of the source, then left into the target, 4 beside the source's centre.
            var route = this.Route(Bounds(300, 0, 100, 60), Bounds(0, 100, 100, 60), "[4, 30, 304, -70]$[4, 105, 304, 5]$[-250, 105, 50, 5]", Manhattan);

            Assert.That(route, Is.EqualTo(new[] { new Point(354, 60), new Point(354, 135), new Point(100, 135) }));
        }

        [Test]
        public void Verify_that_a_pixel_of_rounding_does_not_bend_a_manhattan_edge()
        {
            var route = this.Route(Bounds(0, 0, 100, 60), Bounds(200, 0, 100, 60), "[50, 10, -150, 10]$[150, 11, -50, 11]", Manhattan);

            Assert.That(route, Is.EqualTo(new[] { new Point(100, 40), new Point(200, 40) }));
        }

        [Test]
        public void Verify_that_a_manhattan_edge_reaches_a_target_that_moved()
        {
            // The entries place the target 20 higher than it is. As in GMF, a bend halfway between the
            // two ends moves half as far.
            var route = this.Route(Bounds(300, 0, 100, 60), Bounds(0, 100, 100, 60), "[0, 30, 300, -50]$[0, 80, 300, 0]$[-250, 80, 50, 0]", Manhattan);

            Assert.That(route, Is.EqualTo(new[] { new Point(350, 60), new Point(350, 120), new Point(100, 120) }));
        }

        [TestCase("[0, 200, 0, 90]$[0, 260, 0, 150]", TestName = "Verify_that_a_persisted_route_away_from_its_boxes_is_not_used")]
        [TestCase("[0, 0, 0, 0]$[0, 0, 0, 0]", TestName = "Verify_that_a_persisted_route_without_length_is_not_used")]
        [TestCase("[0, 0, 0, 0]$[40, 70, 20, 30]", TestName = "Verify_that_a_slanted_persisted_route_is_not_used")]
        [TestCase("", TestName = "Verify_that_a_manhattan_edge_needs_no_persisted_route")]
        [TestCase("[0, 30, -3, -80]$[0, 80, -3, -30]", TestName = "Verify_that_ends_a_few_pixels_out_of_line_do_not_bend_an_edge")]
        public void Verify_the_route_between_facing_sides(string points)
        {
            var route = this.Route(Bounds(0, 0, 100, 60), Bounds(0, 110, 100, 60), points, Manhattan);

            Assert.That(route, Is.EqualTo(new[] { new Point(50, 60), new Point(50, 110) }));
        }

        [Test]
        public void Verify_that_an_edge_without_bends_ends_on_the_line_between_its_anchors()
        {
            var route = this.Route(Bounds(0, 0, 100, 60), Bounds(0, 110, 100, 60), string.Empty, Manhattan, "(1.0,0.5)", "(0.0,0.5)");

            Assert.That(route, Is.EqualTo(new[] { new Point(73, 60), new Point(73, 85), new Point(27, 85), new Point(27, 110) }));
        }

        [TestCase("[0, 30, 0, -80]$[0, 55, 0, -55]$[3, 55, 3, -55]$[3, 80, 3, -30]", 53, TestName = "Verify_that_a_jog_of_a_few_pixels_is_straightened")]
        [TestCase("[0, 30, 0, -80]$[0, 40, 0, -70]$[0, 44, 0, -66]$[2, 44, 2, -66]$[2, 70, 2, -40]$[2, 80, 2, -30]", 50, TestName = "Verify_that_a_jog_between_other_bends_is_straightened")]
        public void Verify_that_a_jog_is_straightened(string points, double x)
        {
            var route = this.Route(Bounds(0, 0, 100, 60), Bounds(0, 110, 100, 60), points, Manhattan);

            Assert.That(route, Is.EqualTo(new[] { new Point(x, 60), new Point(x, 110) }));
        }

        [Test]
        public void Verify_that_a_longer_jog_is_kept()
        {
            var route = this.Route(Bounds(0, 0, 100, 60), Bounds(0, 110, 100, 60), "[0, 30, 0, -80]$[0, 55, 0, -55]$[8, 55, 8, -55]$[8, 80, 8, -30]", Manhattan);

            Assert.That(route, Is.EqualTo(new[] { new Point(50, 60), new Point(50, 85), new Point(58, 85), new Point(58, 110) }));
        }

        [TestCase("[4, 30, 304, -70]$[4, 105, 304, 5]$[-260, 105, 40, 5]$[-260, 110, 40, 10]", TestName = "Verify_that_a_manhattan_edge_leaves_out_a_bend_inside_the_target")]
        [TestCase("[-10, 10, 290, -90]$[4, 10, 304, -90]$[4, 105, 304, 5]$[-250, 105, 50, 5]", TestName = "Verify_that_a_manhattan_edge_leaves_out_a_bend_inside_the_source")]
        public void Verify_that_a_bend_inside_a_box_of_a_manhattan_edge_is_left_out(string points)
        {
            var route = this.Route(Bounds(300, 0, 100, 60), Bounds(0, 100, 100, 60), points, Manhattan);

            Assert.That(route, Is.EqualTo(new[] { new Point(354, 60), new Point(354, 135), new Point(100, 135) }));
        }

        [TestCase(9, 0, TestName = "Verify_that_a_straight_edge_less_than_ten_pixels_out_of_line_is_level")]
        [TestCase(20, 7, TestName = "Verify_that_a_straight_edge_further_out_of_line_is_slanted")]
        public void Verify_the_slope_of_a_straight_edge(int offset, double expectedRise)
        {
            var route = this.Route(Bounds(0, 0, 100, 60), Bounds(300, offset, 100, 60), string.Empty, "straight");

            Assert.Multiple(() =>
            {
                Assert.That(route[0].X, Is.EqualTo(100));
                Assert.That(route[^1].X, Is.EqualTo(300));
                Assert.That(route[^1].Y - route[0].Y, expectedRise == 0 ? Is.EqualTo(0).Within(0.001) : Is.GreaterThan(1));
            });
        }

        [Test]
        public void Verify_that_the_ends_of_a_straight_edge_are_level_with_its_bends()
        {
            var route = this.Route(Bounds(0, 0, 100, 60), Bounds(300, 100, 100, 60), "[0, 0, -300, -100]$[150, 7, -150, -93]$[150, 95, -150, -5]$[300, 100, 0, 0]", "straight");

            Assert.That(route, Is.EqualTo(new[] { new Point(100, 37), new Point(200, 37), new Point(200, 125), new Point(300, 125) }));
        }

        [Test]
        public void Verify_that_a_bend_is_weighted_between_the_two_ends()
        {
            // The boxes were 60 pixels closer together when the bends were persisted.
            var route = this.Route(Bounds(0, 0, 100, 60), Bounds(300, 200, 100, 60), "[0, 0, -240, -200]$[0, 100, -240, -100]$[240, 100, 0, -100]$[240, 200, 0, 0]", "straight");

            Assert.That(route.Skip(1).Take(2), Is.EqualTo(new[] { new Point(70, 130), new Point(330, 130) }).Using<Point>((one, other) => Math.Abs(one.X - other.X) < 0.001 && Math.Abs(one.Y - other.Y) < 0.001));
        }

        [TestCase("[0, 0, -300, 0]$[30, 10, -270, 10]$[150, 10, -150, 10]$[300, 0, 0, 0]", TestName = "Verify_that_a_bend_inside_a_box_is_left_out")]
        [TestCase("[0, 0, -300, 0]$[150, 10, -150, 10]$[270, 10, -30, 10]$[300, 0, 0, 0]", TestName = "Verify_that_a_bend_inside_the_target_is_left_out")]
        public void Verify_the_bends_outside_the_boxes(string points)
        {
            var route = this.Route(Bounds(0, 0, 100, 60), Bounds(300, 0, 100, 60), points, "straight");

            Assert.That(route, Has.Count.EqualTo(3));
        }

        [Test]
        public void Verify_that_a_bend_on_the_border_keeps_the_edge_level()
        {
            var route = this.Route(Bounds(300, 0, 100, 60), Bounds(0, 0, 100, 60), "[-28, -45, 250, 5]$[-28, -45, 250, 5]$[-50, -45, 228, 5]$[-200, -45, 78, 5]", "straight", "(0.28,1.3333333333)", "(0.5,0.5)");

            Assert.That(route[0].X, Is.EqualTo(300).Within(0.001));
            Assert.That(route.All(point => Math.Abs(point.Y - 35) < 0.001), Is.True, string.Join(" ", route));
        }

        [Test]
        public void Verify_that_an_edge_with_an_anchor_outside_its_box_starts_at_the_box()
        {
            var facing = this.Route(Bounds(0, 0, 100, 60), Bounds(300, 0, 100, 60), string.Empty, "straight", "(1.5,0.5)", "(0.5,0.5)");
            var missing = this.Route(Bounds(0, 0, 100, 60), Bounds(300, 0, 100, 60), string.Empty, "straight", "(0.5,3)", "(0.5,0.5)");

            Assert.Multiple(() =>
            {
                Assert.That(facing[0], Is.EqualTo(new Point(100, 30)));
                Assert.That(missing[0], Is.EqualTo(new Point(100, 30)), "a line that misses the box is replaced by the one through its centre");
            });
        }

        [Test]
        public void Verify_that_an_edge_between_overlapping_boxes_joins_their_anchors()
        {
            var route = this.Route(Bounds(0, 0, 100, 60), Bounds(80, 20, 100, 60), string.Empty, "straight");

            Assert.That(route[0], Is.Not.EqualTo(route[^1]));
        }

        [Test]
        public void Verify_that_a_custom_anchor_keeps_its_fraction()
        {
            var route = this.Route(Bounds(0, 0, 100, 60), Bounds(0, 110, 100, 60), string.Empty, Manhattan, "(0.25,0.5) custom", "(0.25,0.5) custom");

            Assert.That(route, Is.EqualTo(new[] { new Point(25, 60), new Point(25, 110) }));
        }

        [TestCase(5, 0, TestName = "Verify_that_ports_out_of_line_by_half_a_port_are_joined_by_a_level_line")]
        [TestCase(6, 6, TestName = "Verify_that_ports_further_out_of_line_are_joined_by_a_slanted_line")]
        public void Verify_the_line_between_two_ports(int offset, double expectedRise)
        {
            var source = Port("src", 90, 20);
            var target = Port("tgt", 0, 20 + offset);

            var left = Container("left", 0, 0, SiriusDiagram.ContainerLayout.FreeForm);
            left.PersistedChildren.Add(source);
            var right = Container("right", 200, 0, SiriusDiagram.ContainerLayout.FreeForm);
            right.PersistedChildren.Add(target);

            var route = this.DiagramBuilder.Build(Representation(new[] { left, right }, Edge(source, target, "[5, 0, -100, 0]$[105, 0, 0, 0]"))).Edges.Single().Route;

            Assert.Multiple(() =>
            {
                Assert.That(route[^1].Y - route[0].Y, expectedRise == 0 ? Is.EqualTo(0).Within(0.001) : Is.GreaterThan(1));
                Assert.That(route[^1].Y, Is.EqualTo(25 + offset).Within(1), "the line enters the target at its centre");
            });
        }

        [TestCase(SiriusDiagram.ContainerLayout.FreeForm, 25, 36, TestName = "Verify_that_the_contents_of_a_container_are_inset")]
        [TestCase(SiriusDiagram.ContainerLayout.VerticalStack, 20, 30, TestName = "Verify_that_the_regions_of_a_stack_are_not_inset")]
        public void Verify_the_position_of_a_nested_box(SiriusDiagram.ContainerLayout layout, double expectedX, double expectedY)
        {
            var container = Container("outer", 0, 0, layout);
            var compartment = new Notation.Node { Id = "n-compartment", Type = "7001" };
            var nested = new Notation.Node { Id = "n-nested", Type = "3008", Element = new SiriusDiagram.DNodeContainer { Id = "nested" }, LayoutConstraint = Bounds(20, 30, 40, 40) };
            var port = Port("port", 90, 20);
            compartment.PersistedChildren.Add(nested);
            container.PersistedChildren.Add(compartment);
            container.PersistedChildren.Add(port);

            var boxes = this.DiagramBuilder.Build(Representation(new[] { container })).QueryAllBoxes().ToList();

            Assert.Multiple(() =>
            {
                Assert.That(boxes.Single(box => box.NotationView == nested).Position, Is.EqualTo(new Point(expectedX, expectedY)));
                Assert.That(boxes.Single(box => box.NotationView == port).Position, Is.EqualTo(new Point(90, 20)), "a border node sits on the container itself");
            });
        }

        private static bool IsRectilinear(IReadOnlyList<Point> route)
        {
            return route.Zip(route.Skip(1), (from, to) => Math.Abs(from.X - to.X) < 0.001 || Math.Abs(from.Y - to.Y) < 0.001).All(square => square);
        }

        private static Notation.Bounds Bounds(int x, int y, int width, int height)
        {
            return new Notation.Bounds { X = x, Y = y, Width = width, Height = height };
        }

        private static Notation.Node Container(string id, int x, int y, SiriusDiagram.ContainerLayout layout)
        {
            return new Notation.Node { Id = $"n-{id}", Type = "2002", Element = new SiriusDiagram.DNodeContainer { Id = id, ChildrenPresentation = layout }, LayoutConstraint = Bounds(x, y, 100, 100) };
        }

        private static Notation.Node Port(string id, int x, int y)
        {
            return new Notation.Node { Id = $"n-{id}", Type = "3012", Element = new SiriusDiagram.DNode { Id = id }, LayoutConstraint = Bounds(x, y, 10, 10) };
        }

        private static Notation.Edge Edge(Notation.INode source, Notation.INode target, string points)
        {
            return new Notation.Edge { Id = "n-edge", Source = source, Target = target, Bendpoints = new Notation.RelativeBendpoints { Points = points } };
        }

        private static SiriusDiagram.DSemanticDiagram Representation(Notation.INode[] nodes, params Notation.IEdge[] edges)
        {
            var notationDiagram = new Notation.Diagram { Id = "notation" };
            foreach (var node in nodes)
            {
                notationDiagram.PersistedChildren.Add(node);
            }

            foreach (var edge in edges)
            {
                notationDiagram.PersistedEdges.Add(edge);
            }

            var representation = new SiriusDiagram.DSemanticDiagram { Id = "representation" };
            representation.OwnedAnnotationEntries.Add(new SiriusDescription.AnnotationEntry { Source = "GMF_DIAGRAMS", Data = notationDiagram });
            return representation;
        }

        private Diagram Diagram(string name)
        {
            return this.diagrams.Single(diagram => diagram.Name == name);
        }

        private IReadOnlyList<Point> Route(Notation.Bounds source, Notation.Bounds target, string points, string routing, string? sourceAnchor = null, string? targetAnchor = null)
        {
            var sourceNode = new Notation.Node { Id = "n-source", Element = new SiriusDiagram.DNode { Id = "source" }, LayoutConstraint = source };
            var targetNode = new Notation.Node { Id = "n-target", Element = new SiriusDiagram.DNode { Id = "target" }, LayoutConstraint = target };
            var edge = Edge(sourceNode, targetNode, points);
            edge.Element = new SiriusDiagram.DEdge { Id = "edge", OwnedStyle = new SiriusDiagram.EdgeStyle { RoutingStyle = Enum.Parse<SiriusDiagram.EdgeRouting>(routing, ignoreCase: true) } };
            edge.SourceAnchor = sourceAnchor == null ? null : new Notation.IdentityAnchor { Id = sourceAnchor };
            edge.TargetAnchor = targetAnchor == null ? null : new Notation.IdentityAnchor { Id = targetAnchor };

            return this.DiagramBuilder.Build(Representation(new[] { sourceNode, targetNode }, edge)).Edges.Single().Route;
        }
    }
}
