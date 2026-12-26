// ------------------------------------------------------------------------------------------------
// <copyright file="SizeSynthesisTestFixture.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Reporting.Tests
{
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;

    using Auriga.Reporting.Builders;
    using Auriga.Reporting.Model;

    using Auriga.Xmi;

    using NUnit.Framework;

    /// <summary>
    /// The size-synthesis acceptance tests: Capella auto-sizes many nodes from their
    /// content and persists no size (the GMF <c>-1</c> sentinel). The builder synthesizes those
    /// sizes from the children and label extents — so functions, components and states render at
    /// their content size instead of collapsing to the default footprint. A collapsed port keeps the
    /// <c>1×1</c> it persists. Verified on the
    /// In-Flight <c>[CDI]</c>, <c>[SDFB]</c> and <c>[MSM]</c> representations.
    /// </summary>
    [TestFixture]
    public class SizeSynthesisTestFixture : ReportingTestFixtureBase
    {
        private const string StreamingServerCdiUid = "_au4DgLm1EeSceeI4mBNpyA";

        private const string ProvideVideoServicesSdfbUid = "_EsbcMLKzEeSZM9DbsSoyxw";

        private const string SeatTvModesMsmUid = "_8Rf4kPhoEeyYD7A3qrV3tA";

        private List<Diagram> diagrams = null!;

        [OneTimeSetUp]
        public void SetUp()
        {
            var path = Path.Combine(TestContext.CurrentContext.TestDirectory, "TestData", "In-Flight Entertainment System.aird");
            using var scope = XmiReaderBuilder.Create();
            var result = scope.BuildAirdModelLoader().Load(path);

            this.diagrams = this.DiagramBuilder.BuildAll(result.Elements.Values).ToList();
        }

        [Test]
        public void Verify_that_collapsed_ports_do_not_take_the_default_footprint()
        {
            var diagram = this.diagrams.Single(d => d.Identifier == ProvideVideoServicesSdfbUid);
            var ports = diagram.QueryAllBoxes().Where(box => box.SemanticElement is Auriga.Model.Information.IPort).ToList();

            Assert.Multiple(() =>
            {
                Assert.That(ports, Is.Not.Empty, "the functions have ports");
                Assert.That(ports, Has.All.Matches<Box>(port => port.Width == 1 && port.Height == 1), "Capella collapses every port of this diagram to 1x1");
            });
        }

        [Test]
        public void Verify_that_a_component_has_room_for_its_icon_and_a_letter()
        {
            var diagram = this.diagrams.Single(d => d.Name == "[PAB] Focus on SVDU Audio Video Playing");
            var bus = diagram.QueryAllBoxes().Single(box => box.Label?.Text == "BUS");

            Assert.Multiple(() =>
            {
                Assert.That(bus.Width, Is.EqualTo(31), "the persisted width of 21 is too small");
                Assert.That(bus.Children.Max(port => port.Position.X), Is.EqualTo(bus.Position.X + 25), "the ports on the right stay where they are persisted");
            });
        }

        [Test]
        public void Verify_that_an_item_wider_than_its_list_continues_on_the_next_line()
        {
            var diagram = this.diagrams.Single(d => d.Identifier == StreamingServerCdiUid);
            var list = diagram.QueryAllBoxes().Single(box => box.Label?.Text == "Streaming Protocol");
            var items = list.Children.Where(child => child.Label != null).ToList();

            Assert.Multiple(() =>
            {
                Assert.That(items, Has.Count.EqualTo(2));
                Assert.That(items, Has.All.Matches<Box>(item => item.Height > 20), "two lines");
                Assert.That(items, Has.All.Matches<Box>(item => item.Label!.Width < item.Width), "the text wraps beside its icon");
                Assert.That(items[1].Position.Y, Is.EqualTo(items[0].Position.Y + items[0].Height));
            });
        }

        [Test]
        public void Verify_that_an_item_of_a_list_shows_no_empty_lines()
        {
            var diagram = this.diagrams.Single(d => d.Name == "[SAB] High Level System Overview with some FCs");
            var description = diagram.QueryAllBoxes().Single(box => box.Label?.Text.StartsWith("The SAB diagram is", System.StringComparison.Ordinal) == true);

            Assert.That(description.Label!.Text.Split('\n'), Has.Length.EqualTo(5).And.All.Matches<string>(line => line.Trim().Length > 0));
        }

        [Test]
        public void Verify_that_a_component_without_a_width_takes_the_default_one()
        {
            var diagram = this.diagrams.Single(d => d.Identifier == StreamingServerCdiUid);
            var component = diagram.QueryAllBoxes().Single(box => box.Label?.Text == "Streaming Server");
            var ports = component.Children.Where(child => child.SemanticElement is Auriga.Model.Information.IPort).ToList();

            Assert.Multiple(() =>
            {
                // The component persists no width. The default is 150 with the shadow, which puts the
                // right border where the ports on that side are persisted.
                Assert.That(component.Width, Is.EqualTo(148), "the default width, without the shadow");
                Assert.That(ports.Max(port => port.Position.X + port.Width), Is.EqualTo(component.Position.X + component.Width + 2), "a port sticks out by 2 pixels");
                Assert.That(component.Height, Is.EqualTo(239), "the persisted height of 241 is kept, without the shadow");
                Assert.That(ports, Has.Count.EqualTo(4).And.All.Matches<Box>(port => port.Width == 10 && port.Height == 10));
            });
        }

        [Test]
        public void Verify_that_state_modes_do_not_collapse_to_the_default_footprint()
        {
            var diagram = this.diagrams.Single(d => d.Identifier == SeatTvModesMsmUid);
            var modes = diagram.QueryAllBoxes().Where(box => box.SemanticElement?.GetType().Name == "Mode").ToList();
            var interrupted = modes.Single(box => box.Label?.Text == "Seat TV - Interrupted");

            Assert.Multiple(() =>
            {
                Assert.That(modes, Is.Not.Empty, "the state machine renders its modes");
                Assert.That(modes, Has.All.Matches<Box>(mode => mode.Width > 10 && mode.Height > 10), "no mode collapses to the default footprint");

                // Its single region persists 319x414. Capella saved this mode as 323x444 in the diagram
                // where it did persist a size, which includes a shadow of 2 pixels.
                Assert.That(interrupted.Width, Is.EqualTo(321).Within(0.001), "the mode is as wide as its region and its border");
                Assert.That(interrupted.Height, Is.EqualTo(442).Within(0.001), "the mode is as high as its title band and its region");
            });
        }
    }
}
