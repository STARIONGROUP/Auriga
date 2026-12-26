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
    /// content and persists no size (the GMF <c>-1</c> sentinel), and persists ports at a <c>1×1</c>
    /// sentinel. The builder synthesizes those sizes from the children and label extents — so
    /// functions, components and states render at their content size instead of collapsing to the
    /// default footprint — and gives border ports the GMF <c>10×10</c> footprint. Verified on the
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
        public void Verify_that_unsized_ports_take_the_default_footprint()
        {
            var diagram = this.diagrams.Single(d => d.Identifier == ProvideVideoServicesSdfbUid);
            var ports = diagram.QueryAllBoxes().Where(box => box.SemanticElement is Auriga.Model.Information.IPort).ToList();

            Assert.Multiple(() =>
            {
                Assert.That(ports, Is.Not.Empty, "the functions expose ports");
                Assert.That(ports, Has.All.Matches<Box>(port => port.Width == 10 && port.Height == 10), "a port takes the 10x10 footprint, not the persisted 1x1 sentinel");
            });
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
