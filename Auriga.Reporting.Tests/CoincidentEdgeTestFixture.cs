// ------------------------------------------------------------------------------------------------
// <copyright file="CoincidentEdgeTestFixture.cs" company="Starion Group S.A.">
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

    /// <summary>
    /// The coincident-edge acceptance tests: two exchanges between the same pair of
    /// boxes with no distinguishing bendpoints resolve to the same polyline, stacking their labels.
    /// The builder fans a coincident group into distinct parallel routes, offset perpendicular to
    /// the run, so each exchange and its label is legible. Verified on the In-Flight
    /// <c>[OAIB] Listen to Audio</c>, whose three <c>Music Selection</c> / <c>Ambiance Music</c> /
    /// <c>Chosen Music</c> exchanges ride one chord.
    /// </summary>
    [TestFixture]
    public class CoincidentEdgeTestFixture : ReportingTestFixtureBase
    {
        private const string ListenToAudioOaibUid = "_8XjTwLLlEeSVmfu1BIQISw";

        private static readonly string[] ExchangeNames = { "Music Selection", "Ambiance Music", "Chosen Music" };

        private Diagram diagram = null!;

        [OneTimeSetUp]
        public void SetUp()
        {
            var path = Path.Combine(TestContext.CurrentContext.TestDirectory, "TestData", "In-Flight Entertainment System.aird");
            using var scope = XmiReaderBuilder.Create();
            var result = scope.BuildAirdModelLoader().Load(path);

            this.diagram = this.DiagramBuilder.BuildAll(result.Elements.Values).Single(candidate => candidate.Identifier == ListenToAudioOaibUid);
        }

        [Test]
        public void Verify_that_coincident_exchanges_occupy_distinct_routes_with_separated_labels()
        {
            var chord = ExchangeNames
                .Select(name => this.diagram.Edges.Single(edge => edge.Label?.Text == name))
                .ToList();

            Assert.Multiple(() =>
            {
                // Each of the three exchanges now traces its own route, no two coincident.
                foreach (var pair in Pairs(chord))
                {
                    Assert.That(SameRoute(pair.First.Route, pair.Second.Route), Is.False, $"'{pair.First.Label!.Text}' and '{pair.Second.Label!.Text}' still coincide");
                }

                // Their labels ride the midpoint of the route's middle segment, so the separated
                // routes carry the labels apart by more than a line height — legibly, not merely
                // distinct.
                foreach (var pair in Pairs(chord))
                {
                    var gap = Distance(LabelAnchor(pair.First), LabelAnchor(pair.Second));
                    Assert.That(gap, Is.GreaterThan(12), $"the labels of '{pair.First.Label!.Text}' and '{pair.Second.Label!.Text}' are too close (gap {gap:0.#})");
                }
            });
        }

        private static Point LabelAnchor(Edge edge)
        {
            // The exporter rides an edge label at the midpoint of the route's middle segment.
            var route = edge.Route;
            var before = route[(route.Count / 2) - 1];
            var after = route[route.Count / 2];
            return new Point((before.X + after.X) / 2, (before.Y + after.Y) / 2);
        }

        private static double Distance(Point a, Point b)
        {
            return Math.Sqrt(((a.X - b.X) * (a.X - b.X)) + ((a.Y - b.Y) * (a.Y - b.Y)));
        }

        private static bool SameRoute(IReadOnlyList<Point> a, IReadOnlyList<Point> b)
        {
            return a.Count == b.Count && a.Zip(b, (x, y) => Distance(x, y) < 0.001).All(equal => equal);
        }

        private static IEnumerable<(Edge First, Edge Second)> Pairs(List<Edge> items)
        {
            for (var i = 0; i < items.Count; i++)
            {
                for (var j = i + 1; j < items.Count; j++)
                {
                    yield return (items[i], items[j]);
                }
            }
        }
    }
}
