// ------------------------------------------------------------------------------------------------
// <copyright file="PortOrientationTestFixture.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Reporting.Tests
{
    using System;
    using System.IO;
    using System.Linq;

    using Auriga.Reporting.Builders;
    using Auriga.Reporting.Drawing;
    using Auriga.Reporting.Model;

    using Auriga.Xmi;

    using NUnit.Framework;

    using Notation = Auriga.Diagram.Notation;
    using SiriusDescription = Auriga.Diagram.Viewpoint.Description;
    using SiriusDiagram = Auriga.Diagram.Diagram;

    /// <summary>
    /// The port-orientation acceptance tests: a function/flow port renders with its
    /// glyph rotated to the border side it sits on, so the arrow crosses that border in the flow
    /// direction — a left/right-border port draws a horizontal arrow, a top/bottom-border port a
    /// vertical one. Verified on the In-Flight <c>[PDFB] [CTX] Display Video and Play Audio</c>,
    /// whose ports previously all rendered identically oriented. The arrows at both ends of an
    /// exchange category follow the same rule, verified on <c>[LDFB] Top Level Functions</c>.
    /// </summary>
    [TestFixture]
    public class PortOrientationTestFixture : ReportingTestFixtureBase
    {
        private const string DisplayVideoPdfbUid = "_gB07gLBMEeSnJaHm1OLKKw";

        private static readonly System.Xml.Linq.XNamespace Svg = "http://www.w3.org/2000/svg";

        private const string TopLevelFunctionsUid = "_1Vd9AK5DEeS_aaAwMjKXtQ";

        private Diagram diagram = null!;

        private Diagram topLevelFunctions = null!;

        [OneTimeSetUp]
        public void SetUp()
        {
            var path = Path.Combine(TestContext.CurrentContext.TestDirectory, "TestData", "In-Flight Entertainment System.aird");
            using var scope = XmiReaderBuilder.Create();
            var result = scope.BuildAirdModelLoader().Load(path);

            var diagrams = this.DiagramBuilder.BuildAll(result.Elements.Values).ToList();
            this.diagram = diagrams.Single(candidate => candidate.Identifier == DisplayVideoPdfbUid);
            this.topLevelFunctions = diagrams.Single(candidate => candidate.Identifier == TopLevelFunctionsUid);
        }

        [Test]
        public void Verify_that_ports_are_oriented_by_their_border_side()
        {
            var ports = this.diagram.QueryAllBoxes()
                .Where(parent => parent.Children.Any(child => child.SemanticElement is Auriga.Model.Information.IPort))
                .SelectMany(parent => parent.Children
                    .Where(child => child.SemanticElement is Auriga.Model.Information.IPort)
                    .Select(port => (Parent: parent, Port: port)))
                .ToList();

            Assert.Multiple(() =>
            {
                Assert.That(ports, Is.Not.Empty, "the functions expose ports");

                // The bug was every port rendered identically oriented; now every quarter turn occurs.
                var rotations = ports.Select(pair => pair.Port.Style.Resolved.ImageRotation).Distinct().ToList();
                Assert.That(rotations, Is.EquivalentTo(new double[] { 0, 90, 180, 270 }), "ports occupy all four border orientations");

                // A horizontal-arrow rotation (90/270) sits on a left/right border; a vertical one
                // (0/180) on a top/bottom border. At a corner the two are equidistant, so the check
                // is a tolerant "no nearer opposite border".
                foreach (var (parent, port) in ports)
                {
                    var (toLeftRight, toTopBottom) = BorderDistances(parent, port);
                    if (port.Style.Resolved.ImageRotation is 90 or 270)
                    {
                        Assert.That(toLeftRight, Is.LessThanOrEqualTo(toTopBottom + 0.001), "a horizontal-arrow port sits on a left/right border");
                    }
                    else
                    {
                        Assert.That(toTopBottom, Is.LessThanOrEqualTo(toLeftRight + 0.001), "a vertical-arrow port sits on a top/bottom border");
                    }
                }
            });
        }

        [TestCase("Entertain with IFE System", "VOD Selections", 90, TestName = "an arrow of a category on the right border points right or left")]
        [TestCase("Run Services", "VOD Selections", 270, TestName = "an arrow of a category on the left border points right or left")]
        [TestCase("Manage Audio and Video Diffusion", "Media Requests", 180, TestName = "an arrow of a category on the bottom border is upside down")]
        [TestCase("Provide Access to Digital Media", "Media Requests", 0, TestName = "an arrow of a category on the top border is not turned")]
        public void Verify_that_the_arrows_of_a_category_are_oriented_by_their_border_side(string function, string category, double rotation)
        {
            var pins = this.topLevelFunctions.QueryAllBoxes()
                .Single(box => box.Label?.Text == function)
                .Children.Where(child => child.SiriusElement?.Name == category)
                .ToList();

            Assert.Multiple(() =>
            {
                Assert.That(pins, Is.Not.Empty);
                Assert.That(pins, Has.All.Matches<Box>(pin => pin.SemanticElement is Auriga.Model.Fa.ExchangeCategory));
                Assert.That(pins, Has.All.Matches<Box>(pin => Math.Abs(pin.Style.Resolved.ImageRotation - rotation) < 0.001));
            });
        }

        [TestCase("InFlowPort.svg", 90, TestName = "an arrow whose element is missing is turned")]
        [TestCase("CategoryOutput.svg", 90, TestName = "the arrow of a category is turned")]
        [TestCase("PhysicalPort.svg", 0, TestName = "the square of a physical port is not turned")]
        [TestCase("handlelifeline.svg", 0, TestName = "the handle of a lifeline is not turned")]
        [TestCase(null, 0, TestName = "a border node without an image is not turned")]
        public void Verify_that_the_image_decides_whether_a_border_node_is_turned(string? image, double rotation)
        {
            var element = new SiriusDiagram.DNode { Id = "pin" };

            if (image != null)
            {
                element.OwnedStyle = new SiriusDiagram.WorkspaceImage { WorkspacePath = $"/org.polarsys.capella.core.sirius.analysis/description/images/{image}" };
            }

            var pin = new Notation.Node { Id = "n-pin", Type = "3001", Element = element, LayoutConstraint = new Notation.Bounds { X = 92, Y = 20, Width = 10, Height = 10 } };
            var node = new Notation.Node { Id = "n-node", Element = new SiriusDiagram.DNode { Id = "node" }, LayoutConstraint = new Notation.Bounds { X = 0, Y = 0, Width = 100, Height = 50 } };
            node.PersistedChildren.Add(pin);

            var notationDiagram = new Notation.Diagram { Id = "notation" };
            notationDiagram.PersistedChildren.Add(node);
            var representation = new SiriusDiagram.DSemanticDiagram { Id = "representation" };
            representation.OwnedAnnotationEntries.Add(new SiriusDescription.AnnotationEntry { Source = "GMF_DIAGRAMS", Data = notationDiagram });

            var box = this.DiagramBuilder.Build(representation).Boxes.Single().Children.Single();

            Assert.That(box.Style.Resolved.ImageRotation, Is.EqualTo(rotation));
        }

        [Test]
        public void Verify_that_the_rotation_reaches_the_exported_svg()
        {
            var document = System.Xml.Linq.XDocument.Parse(this.SvgExporter.Export(this.diagram));
            var transforms = document.Descendants(Svg + "image")
                .Select(image => (string?)image.Attribute("transform"))
                .Where(transform => transform != null)
                .ToList();

            Assert.Multiple(() =>
            {
                Assert.That(transforms, Has.Some.Matches<string?>(transform => transform!.StartsWith("rotate(90 ")), "a right-border port image is rotated a quarter turn");
                Assert.That(transforms, Has.Some.Matches<string?>(transform => transform!.StartsWith("rotate(270 ")), "a left-border port image is rotated three quarter turns");
            });
        }

        private static (double LeftRight, double TopBottom) BorderDistances(Box parent, Box port)
        {
            var centreX = port.Position.X + ((port.Width ?? 0) / 2);
            var centreY = port.Position.Y + ((port.Height ?? 0) / 2);
            var toLeftRight = Math.Min(Math.Abs(centreX - parent.Position.X), Math.Abs(centreX - (parent.Position.X + (parent.Width ?? 0))));
            var toTopBottom = Math.Min(Math.Abs(centreY - parent.Position.Y), Math.Abs(centreY - (parent.Position.Y + (parent.Height ?? 0))));
            return (toLeftRight, toTopBottom);
        }
    }
}
