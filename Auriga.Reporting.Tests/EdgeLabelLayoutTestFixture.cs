// ------------------------------------------------------------------------------------------------
// <copyright file="EdgeLabelLayoutTestFixture.cs" company="Starion Group S.A.">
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

    using Auriga.Reporting.Builders;
    using Auriga.Reporting.Model;

    using Auriga.Xmi;

    using NUnit.Framework;

    using Notation = Auriga.Diagram.Notation;

    /// <summary>
    /// The edge-label tests: a label is centred at its persisted offset from its reference point on
    /// the route, and that offset turns with the direction of the edge.
    /// </summary>
    [TestFixture]
    public class EdgeLabelLayoutTestFixture : ReportingTestFixtureBase
    {
        private const string Begin = "6002";

        private const string Name = "6001";

        private const string End = "6003";

        private readonly EdgeLabelLayout layout = new();

        [TestCase(200, 100, 153, 90, TestName = "to the right: above the line")]
        [TestCase(0, 100, 47, 110, TestName = "to the left: below the line")]
        [TestCase(100, 200, 110, 153, TestName = "downwards: right of the line")]
        [TestCase(100, 0, 90, 47, TestName = "upwards: left of the line")]
        public void Verify_that_the_offset_turns_with_the_edge(double toX, double toY, double x, double y)
        {
            var edge = MakeEdge(new List<Point> { new(100, 100), new(toX, toY) }, (Name, Bounds(3, -10)));

            this.layout.Apply(edge, isSequence: false);

            AssertPoint(edge.Label!.Center, x, y);
        }

        [Test]
        public void Verify_that_each_label_has_its_own_reference_point()
        {
            // 100 to the right and 100 down: 15% lies on the first segment, 85% on the second.
            var edge = MakeEdge(new List<Point> { new(0, 0), new(100, 0), new(100, 100) }, (Begin, Bounds(0, 10)), (End, Bounds(0, 10)));

            this.layout.Apply(edge, isSequence: false);

            Assert.Multiple(() =>
            {
                AssertPoint(edge.BeginLabel!.Center, 30, 10);
                AssertPoint(edge.EndLabel!.Center, 90, 70);
            });
        }

        [Test]
        public void Verify_that_the_label_of_a_message_to_the_left_stays_above_its_line()
        {
            var edge = MakeEdge(new List<Point> { new(200, 100), new(100, 100) }, (Name, Bounds(5, -10)));

            this.layout.Apply(edge, isSequence: true);

            AssertPoint(edge.Label!.Center, 155, 90);
        }

        [Test]
        public void Verify_that_a_persisted_size_is_kept_and_an_unset_one_is_not()
        {
            var sized = MakeEdge(new List<Point> { new(0, 0), new(100, 0) }, (Name, new Notation.Bounds { X = 0, Y = -10, Width = 80, Height = 30 }));
            var unsized = MakeEdge(new List<Point> { new(0, 0), new(100, 0) }, (Name, Bounds(0, -10)));

            this.layout.Apply(sized, isSequence: false);
            this.layout.Apply(unsized, isSequence: false);

            Assert.Multiple(() =>
            {
                Assert.That((sized.Label!.Width, sized.Label.Height), Is.EqualTo(((double?)80d, (double?)30d)));
                Assert.That((unsized.Label!.Width, unsized.Label.Height), Is.EqualTo(((double?)null, (double?)null)));
            });
        }

        [Test]
        public void Verify_that_a_label_without_persisted_geometry_is_left_to_the_renderer()
        {
            var edge = MakeEdge(new List<Point> { new(0, 0), new(100, 0) });
            var routeless = MakeEdge(new List<Point>(), (Name, Bounds(0, -10)));

            this.layout.Apply(edge, isSequence: false);
            this.layout.Apply(routeless, isSequence: false);

            Assert.Multiple(() =>
            {
                Assert.That(edge.Label!.Center, Is.Null);
                Assert.That(routeless.Label!.Center, Is.Null);
            });
        }

        [Test]
        public void Verify_that_a_route_without_length_places_the_label_at_its_point()
        {
            var edge = MakeEdge(new List<Point> { new(50, 50), new(50, 50) }, (Name, Bounds(0, -10)));

            this.layout.Apply(edge, isSequence: false);

            AssertPoint(edge.Label!.Center, 50, 40);
        }

        [Test]
        public void Verify_that_the_exchange_names_of_a_dense_diagram_do_not_overlap()
        {
            var path = Path.Combine(TestContext.CurrentContext.TestDirectory, "TestData", "In-Flight Entertainment System.aird");
            using var scope = XmiReaderBuilder.Create();
            var diagram = this.DiagramBuilder.BuildAll(scope.BuildAirdModelLoader().Load(path).Elements.Values).Single(candidate => candidate.Name == "[LDFB] [CTX] Run Passenger Services");
            var labels = diagram.Edges.Where(edge => edge.Label != null).Select(edge => edge.Label!).ToList();

            var overlapping = labels.SelectMany((label, index) => labels.Skip(index + 1).Where(other => Overlap(label, other)).Select(other => $"{label.Text} / {other.Text}")).ToList();

            Assert.Multiple(() =>
            {
                Assert.That(labels, Has.Count.GreaterThan(20));
                Assert.That(labels.Select(label => label.Center), Is.All.Not.Null);
                Assert.That(overlapping, Is.Empty);
            });
        }

        private static bool Overlap(Label first, Label second)
        {
            // One line of 8 high, with an average glyph half as wide as that.
            var width = (first.Text.Length + second.Text.Length) * 4 / 2;

            return Math.Abs(first.Center!.Value.X - second.Center!.Value.X) < width && Math.Abs(first.Center.Value.Y - second.Center.Value.Y) < 8;
        }

        private static void AssertPoint(Point? actual, double x, double y)
        {
            Assert.That(actual, Is.Not.Null);
            Assert.That(actual!.Value.X, Is.EqualTo(x).Within(0.0001));
            Assert.That(actual.Value.Y, Is.EqualTo(y).Within(0.0001));
        }

        private static Notation.Bounds Bounds(int x, int y)
        {
            return new Notation.Bounds { X = x, Y = y, Width = -1, Height = -1 };
        }

        private static Edge MakeEdge(IReadOnlyList<Point> route, params (string Type, Notation.Bounds Bounds)[] labels)
        {
            var view = new Notation.Edge { Id = "n-edge" };
            foreach (var (type, bounds) in labels)
            {
                view.PersistedChildren.Add(new Notation.Node { Id = $"n-{type}", Type = type, LayoutConstraint = bounds });
            }

            return new Edge("edge", route, view, new Style(null, new List<Notation.IStyle>()))
            {
                BeginLabel = new Label("begin"),
                Label = new Label("name"),
                EndLabel = new Label("end"),
            };
        }
    }
}
