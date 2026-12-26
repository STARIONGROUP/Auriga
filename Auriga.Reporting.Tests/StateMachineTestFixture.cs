// ------------------------------------------------------------------------------------------------
// <copyright file="StateMachineTestFixture.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Reporting.Tests
{
    using System.IO;
    using System.Linq;

    using Auriga.Reporting.Builders;
    using Auriga.Reporting.Drawing;
    using Auriga.Reporting.Model;

    using Auriga.Xmi;

    using NUnit.Framework;

    /// <summary>
    /// The mode/state-machine acceptance tests: a choice pseudo-state renders as a
    /// diamond (a Sirius lozenge style), pseudo-states and the final state render as their glyph
    /// with their name beside it, unless the diagram hides that, and a region is a compartment below the title of its state,
    /// with its own name, such as <c>[Region1]</c>, in its top-left corner. Transitions run
    /// horizontally and vertically. Verified on the In-Flight <c>[MSM]</c> diagrams.
    /// </summary>
    [TestFixture]
    public class StateMachineTestFixture : ReportingTestFixtureBase
    {
        private const string OperatingModesMsmUid = "_ZlrrsPhmEeyYD7A3qrV3tA";

        private const string SeatTvModesMsmUid = "_8Rf4kPhoEeyYD7A3qrV3tA";

        private static readonly System.Xml.Linq.XNamespace Svg = "http://www.w3.org/2000/svg";

        private System.Collections.Generic.List<Diagram> diagrams = null!;

        [OneTimeSetUp]
        public void SetUp()
        {
            var path = Path.Combine(TestContext.CurrentContext.TestDirectory, "TestData", "In-Flight Entertainment System.aird");
            using var scope = XmiReaderBuilder.Create();
            var result = scope.BuildAirdModelLoader().Load(path);

            this.diagrams = this.DiagramBuilder.BuildAll(result.Elements.Values).ToList();
        }

        [Test]
        public void Verify_that_choice_pseudo_states_render_as_diamonds_with_their_name_beside_them()
        {
            var diagram = this.diagrams.Single(d => d.Identifier == OperatingModesMsmUid);
            var choices = diagram.QueryAllBoxes().Where(box => box.SemanticElement?.GetType().Name == "ChoicePseudoState").ToList();

            var document = System.Xml.Linq.XDocument.Parse(this.SvgExporter.Export(diagram));

            Assert.Multiple(() =>
            {
                Assert.That(choices, Is.Not.Empty, "the state machine has choice pseudo-states");
                Assert.That(choices, Has.All.Matches<Box>(choice => choice.Style.Resolved.Shape == ShapeKind.Diamond), "a choice resolves to a diamond");
                Assert.That(choices, Has.All.Matches<Box>(choice => choice.Label is { Position: { } name } && (name.X < choice.Position.X || name.X > choice.Position.X + choice.Width || name.Y < choice.Position.Y || name.Y > choice.Position.Y + choice.Height)), "the name starts outside the diamond");

                Assert.That(document.Descendants(Svg + "path"), Has.Some.Matches<System.Xml.Linq.XElement>(path => ((string?)path.Attribute("d"))!.EndsWith('Z') && ((string?)path.Attribute("fill")) != "none"), "a filled diamond path renders");
                Assert.That(document.Descendants(Svg + "text").Select(text => text.Value), Has.Some.EqualTo("Choice").And.Some.EqualTo("init").And.Some.EqualTo("Final"));
            });
        }

        [Test]
        public void Verify_that_modes_and_their_regions_keep_their_names()
        {
            var diagram = this.diagrams.Single(d => d.Identifier == OperatingModesMsmUid);
            var boxes = diagram.QueryAllBoxes().ToList();
            var regions = boxes.Where(box => box.SemanticElement?.GetType().Name == "Region").ToList();
            var modes = boxes.Where(box => box.SemanticElement?.GetType().Name == "Mode").ToList();

            var labels = System.Xml.Linq.XDocument.Parse(this.SvgExporter.Export(diagram)).Descendants(Svg + "text").Select(text => text.Value).ToList();

            Assert.Multiple(() =>
            {
                Assert.That(regions, Is.Not.Empty, "the modes own regions");
                Assert.That(regions, Has.All.Matches<Box>(region => region.Label?.Position is { } name && name.Y > region.Position.Y), "a region's name sits inside the region");
                Assert.That(modes, Has.All.Matches<Box>(mode => mode.Label != null), "a mode keeps its state name");
                Assert.That(modes, Has.Some.Matches<Box>(mode => mode.Label!.Text == "Start Up"), "the mode names render");
                Assert.That(labels, Has.Some.Contains("[Region1]"), "the region names render");
            });
        }

        [TestCase("[MSM] Aircraft Flying Phases")]
        [TestCase("[MSM] IFE Operating Modes")]
        [TestCase("[MSM] Seat TV Modes")]
        [TestCase("[MSM] Seat TV - Movie Player Modes")]
        public void Verify_that_every_region_lies_inside_its_state_and_below_its_title(string name)
        {
            // The title band is at least the icon and its margins high.
            const double TitleBand = 27;

            var states = this.diagrams.Where(diagram => diagram.Name == name)
                .SelectMany(diagram => diagram.QueryAllBoxes())
                .Where(box => box.Children.Any(IsRegion))
                .ToList();

            Assert.That(states, Is.Not.Empty);
            Assert.Multiple(() =>
            {
                foreach (var state in states)
                {
                    foreach (var region in state.Children.Where(IsRegion))
                    {
                        Assert.That(region.Position.Y, Is.GreaterThanOrEqualTo(state.Position.Y + TitleBand), $"{state.Label?.Text}: the region starts below the title");
                        Assert.That(region.Position.Y + region.Height, Is.LessThanOrEqualTo(state.Position.Y + state.Height!.Value), $"{state.Label?.Text}: the region ends inside the state");
                        Assert.That(region.Width, Is.EqualTo(state.Width - 2).Within(0.001), $"{state.Label?.Text}: the region is as wide as the state");
                    }
                }
            });
        }

        // The second diagram has a namesake, which is not among the diagrams exported from Capella. In the
        // last one, the line around the diagram to the final state slopes in Capella too.
        [TestCase("[MSM] Aircraft Flying Phases", "", 0)]
        [TestCase("[MSM] IFE Operating Modes", "ohSdcPhoEeyYD7A3qrV3tA", 0)]
        [TestCase("[MSM] Seat TV Modes", "", 0)]
        [TestCase("[MSM] Seat TV - Movie Player Modes", "", 1)]
        public void Verify_that_transitions_are_horizontal_or_vertical(string name, string identifier, int slanted)
        {
            var transitions = this.diagrams.Where(diagram => diagram.Name == name && diagram.Identifier.Contains(identifier, System.StringComparison.Ordinal))
                .SelectMany(diagram => diagram.Edges)
                .Where(edge => edge.SemanticElement is Auriga.Model.Capellacommon.IStateTransition)
                .ToList();

            Assert.That(transitions, Is.Not.Empty);
            Assert.That(
                transitions
                    .Where(edge => edge.Route.Zip(edge.Route.Skip(1), (from, to) => System.Math.Abs(from.X - to.X) > 0.001 && System.Math.Abs(from.Y - to.Y) > 0.001).Any(sloping => sloping))
                    .Select(edge => $"{edge.Source?.Label?.Text} -> {edge.Target?.Label?.Text}: {string.Join(" ", edge.Route)}"),
                Has.Exactly(slanted).Items);
        }

        private static bool IsRegion(Box box)
        {
            return box.SemanticElement is Auriga.Model.Capellacommon.IRegion;
        }

        [Test]
        public void Verify_that_history_pseudo_state_text_is_not_drawn_over_its_glyph()
        {
            var diagram = this.diagrams.Single(d => d.Identifier == SeatTvModesMsmUid);
            var history = diagram.QueryAllBoxes().Where(box => box.SemanticElement is Auriga.Model.Capellacommon.IDeepHistoryPseudoState).ToList();

            var texts = System.Xml.Linq.XDocument.Parse(this.SvgExporter.Export(diagram)).Descendants(Svg + "text").Select(text => text.Value).ToList();

            Assert.Multiple(() =>
            {
                Assert.That(history, Is.Not.Empty, "the state machine has a history pseudo-state");
                Assert.That(history, Has.All.Matches<Box>(pseudo => pseudo.Label == null), "the diagram hides the name");
                Assert.That(texts, Has.None.EqualTo("Deep History"), "the 'Deep History' text no longer draws over the H* glyph");
            });
        }
    }
}
