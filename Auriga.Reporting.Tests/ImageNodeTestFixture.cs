// ------------------------------------------------------------------------------------------------
// <copyright file="ImageNodeTestFixture.cs" company="Starion Group S.A.">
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

    using Auriga.Reporting.Drawing;
    using Auriga.Reporting.Model;

    using Auriga.Xmi;

    using NUnit.Framework;

    using NotationModel = Auriga.Diagram.Notation;
    using SiriusDescription = Auriga.Diagram.Viewpoint.Description;
    using SiriusDiagram = Auriga.Diagram.Diagram;

    /// <summary>
    /// The size of the nodes that are drawn as an image, and the place of a name outside its node.
    /// Capella takes the width it persists and gives the node the proportions of the image.
    /// </summary>
    [TestFixture]
    public class ImageNodeTestFixture : ReportingTestFixtureBase
    {
        private const string Images = "/org.polarsys.capella.core.sirius.analysis/description/images/";

        [TestCase("Pseudostate_deepHistory.svg", 51, 71, 3, 51, 50, TestName = "a node that is persisted too high becomes lower")]
        [TestCase("Actor.svg", 70, 48, 7, 70, 61, TestName = "a node that is persisted too low becomes higher")]
        [TestCase("Capability.svg", 70, 46, 7, 70, 46, TestName = "a node with the proportions of its image keeps its size")]
        [TestCase("Actor.svg", 70, -1, 3, 70, 61, TestName = "a node without a persisted height gets the one of its image")]
        [TestCase("Actor.svg", -1, -1, 3, 30, 26, TestName = "a node without a persisted size takes the width of its element")]
        [TestCase("Actor.svg", -10, -8, -1, 75, 66, TestName = "a node without any width is as large as its image")]
        [TestCase("NoSuchImage.svg", 51, 71, 3, 51, 71, TestName = "a node with an unknown image keeps its size")]
        public void Verify_that_a_node_has_the_proportions_of_its_image(string image, int width, int height, int elementWidth, double expectedWidth, double expectedHeight)
        {
            var element = new SiriusDiagram.DNode { Id = "node", Width = elementWidth, Height = elementWidth, OwnedStyle = new SiriusDiagram.WorkspaceImage { WorkspacePath = Images + image } };

            var box = this.Build(Node(element, "2001", width, height));

            Assert.Multiple(() =>
            {
                Assert.That((box.Width, box.Height), Is.EqualTo(((double?)expectedWidth, (double?)expectedHeight)));
                Assert.That(box.Position, Is.EqualTo(new Point(100, 100)), "the top-left corner stays where it is");
            });
        }

        [Test]
        public void Verify_that_a_node_without_an_image_keeps_its_size()
        {
            var box = this.Build(Node(new SiriusDiagram.DNode { Id = "node", OwnedStyle = new SiriusDiagram.Square() }, "2001", 51, 71));

            Assert.That((box.Width, box.Height), Is.EqualTo(((double?)51, (double?)71)));
        }

        [Test]
        public void Verify_that_a_collapsed_pin_keeps_its_size()
        {
            var element = new SiriusDiagram.DNode { Id = "node", OwnedStyle = new SiriusDiagram.WorkspaceImage { WorkspacePath = Images + "Actor.svg" } };
            element.GraphicalFilters.Add(new SiriusDiagram.CollapseFilter());

            var box = this.Build(Node(element, "3001", 1, 4));

            Assert.That((box.Width, box.Height), Is.EqualTo(((double?)1, (double?)4)));
        }

        [TestCase(20, 62, 62d, TestName = "a name persisted over the lower half of its node is below it")]
        [TestCase(20, 5, -1d, TestName = "a name persisted over the upper half of its node is above it")]
        public void Verify_that_a_name_outside_its_node_does_not_cover_it(int x, int y, double expected)
        {
            var element = new SiriusDiagram.DNode { Id = "node", Name = "Pilot", OwnedStyle = new SiriusDiagram.WorkspaceImage { WorkspacePath = Images + "Actor.svg", ShowIcon = false } };

            var box = this.Build(Node(element, "2001", 70, 61, new NotationModel.Location { X = x, Y = y }));

            // Above the node, the bottom of the name is what is one pixel away.
            var height = new TextMetrics().LineHeight(box.Style.Resolved.FontSize);
            var top = expected < 0 ? expected - height : expected;

            Assert.That(box.Label!.Position!.Value.Y, Is.EqualTo(100 + top).Within(0.001));
        }

        [Test]
        public void Verify_that_a_name_inside_its_node_is_centred()
        {
            var element = new SiriusDiagram.DNode { Id = "node", Name = "Run", OwnedStyle = new SiriusDiagram.Square { LabelPosition = SiriusDiagram.LabelPosition.Node } };

            var box = this.Build(Node(element, "2001", 100, 50, new NotationModel.Location { X = 5, Y = 5 }));

            Assert.That(box.Label!.Position, Is.Null, "the renderer centres it");
        }

        [Test]
        public void Verify_that_the_ground_operator_has_the_size_of_its_project_image_and_its_name_below_it()
        {
            var root = Path.Combine(TestContext.CurrentContext.TestDirectory, "TestData");
            using var reader = XmiReaderBuilder.Create();
            using var scope = ReportingBuilder.Create().UsingProjectImages(root);

            var result = reader.BuildAirdModelLoader().Load(Path.Combine(root, "In-Flight Entertainment System.aird"));
            var diagram = scope.BuildDiagramBuilder().BuildAll(result.Elements.Values).Single(candidate => candidate.Name == "[OEBD] Operational Entities and Actors");
            var box = diagram.QueryAllBoxes().Single(candidate => candidate.Label?.Text == "Ground Operator");

            Assert.Multiple(() =>
            {
                Assert.That((box.Width, box.Height), Is.EqualTo(((double?)70, (double?)83)), "Capella persists no height");
                Assert.That(box.Label!.Position!.Value.Y, Is.EqualTo(box.Position.Y + 84));
            });
        }

        private static NotationModel.Node Node(SiriusDiagram.IDNode element, string type, int width, int height, NotationModel.ILocation? name = null)
        {
            var node = new NotationModel.Node { Id = "n-node", Type = type, Element = element, LayoutConstraint = new NotationModel.Bounds { X = 100, Y = 100, Width = width, Height = height } };

            if (name != null)
            {
                node.PersistedChildren.Add(new NotationModel.Node { Id = "n-name", Type = "5002", LayoutConstraint = name });
            }

            return node;
        }

        private Box Build(NotationModel.INode node)
        {
            var notationDiagram = new NotationModel.Diagram { Id = "notation" };
            notationDiagram.PersistedChildren.Add(node);

            var representation = new SiriusDiagram.DSemanticDiagram { Id = "representation" };
            representation.OwnedAnnotationEntries.Add(new SiriusDescription.AnnotationEntry { Source = "GMF_DIAGRAMS", Data = notationDiagram });

            return this.DiagramBuilder.Build(representation).Boxes.Single();
        }
    }
}
