// ------------------------------------------------------------------------------------------------
// <copyright file="ShadowTestFixture.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Reporting.Tests
{
    using System.Collections.Generic;
    using System.Globalization;
    using System.IO;
    using System.Linq;

    using Auriga.Reporting.Model;
    using Auriga.Xmi;

    using NUnit.Framework;

    using Notation = Auriga.Diagram.Notation;
    using SiriusDescription = Auriga.Diagram.Viewpoint.Description;
    using SiriusDiagram = Auriga.Diagram.Diagram;

    /// <summary>
    /// The shadow tests: Sirius draws a shadow of 2 pixels to the right of and below a container or
    /// list, and counts it in the persisted size. The box that is drawn, and that edges and ports
    /// attach to, does not include it.
    /// </summary>
    [TestFixture]
    public class ShadowTestFixture : ReportingTestFixtureBase
    {
        [Test]
        public void Verify_that_a_persisted_size_is_without_its_shadow()
        {
            Assert.Multiple(() =>
            {
                Assert.That(this.Size(new SiriusDiagram.DNodeContainer()), Is.EqualTo((198d, 98d)), "a container");
                Assert.That(this.Size(new SiriusDiagram.DNodeList()), Is.EqualTo((198d, 98d)), "a list");
                Assert.That(this.Size(new SiriusDiagram.DNode()), Is.EqualTo((200d, 100d)), "a node has no shadow");
                Assert.That(this.Size(new SiriusDiagram.DNodeContainer { OwnedStyle = new SiriusDiagram.WorkspaceImage() }), Is.EqualTo((200d, 100d)), "nor has a container drawn as an image");
                Assert.That(this.Size(new SiriusDiagram.DNodeContainer { Target = new Auriga.Model.Interaction.CombinedFragment() }), Is.EqualTo((200d, 100d)), "nor a combined fragment");
                Assert.That(this.Size(new SiriusDiagram.DNodeContainer { Target = new Auriga.Model.Interaction.InteractionOperand() }), Is.EqualTo((200d, 100d)), "nor its operands");
                Assert.That(this.Size(new SiriusDiagram.DNodeContainer { Target = new Auriga.Model.Interaction.InteractionUse() }), Is.EqualTo((198d, 98d)), "but an interaction use has one");
            });
        }

        [TestCase(SiriusDiagram.ContainerLayout.FreeForm, 198)]
        [TestCase(SiriusDiagram.ContainerLayout.HorizontalStack, 200)]
        [TestCase(SiriusDiagram.ContainerLayout.VerticalStack, 200)]
        public void Verify_that_a_compartment_of_a_stack_has_no_shadow(SiriusDiagram.ContainerLayout layout, double expected)
        {
            // Without a name the vertical stack is not laid out again, so the size is the persisted one.
            var outer = Node(new SiriusDiagram.DNodeContainer { Id = "outer", ChildrenPresentation = layout }, 0, 0, 400, 300);
            outer.PersistedChildren.Add(Node(new SiriusDiagram.DNodeContainer { Id = "inner" }, 10, 10, 200, 100));

            var inner = this.DiagramBuilder.Build(Representation(outer)).Boxes.Single().Children.Single();

            Assert.That(inner.Width, Is.EqualTo(expected));
        }

        [Test]
        public void Verify_that_a_container_without_a_size_holds_the_shadows_of_its_contents()
        {
            var outer = Node(new SiriusDiagram.DNodeContainer { Id = "outer" }, 0, 0, -1, -1);
            outer.PersistedChildren.Add(Node(new SiriusDiagram.DNodeContainer { Id = "inner" }, 10, 10, 200, 100));

            var box = this.DiagramBuilder.Build(Representation(outer)).Boxes.Single();
            var inner = box.Children.Single();

            Assert.Multiple(() =>
            {
                Assert.That(box.Position.X + box.Width, Is.EqualTo(inner.Position.X + inner.Width + 2 + 6), "the shadow, and the margin");
                Assert.That(box.Position.Y + box.Height, Is.EqualTo(inner.Position.Y + inner.Height + 2 + 6), "the shadow, and the margin");
            });
        }

        [Test]
        public void Verify_that_ports_stick_out_as_far_on_every_side()
        {
            var ports = this.Diagrams("In-Flight Entertainment System")
                .SelectMany(diagram => diagram.QueryAllBoxes())
                .Where(box => box.SemanticElement is Auriga.Model.Information.IPort && box.Width == 10 && box.Height == 10)
                .Where(box => box.Parent!.SiriusElement is SiriusDiagram.IDNodeContainer && box.Parent.NotationView.LayoutConstraint is Notation.ISize { Width: > 0, Height: > 0 })
                .ToList();

            var right = ports.Select(port => port.Position.X + 10 - port.Parent!.Position.X - port.Parent.Width!.Value).Where(distance => distance is >= 0 and < 5).ToList();
            var bottom = ports.Select(port => port.Position.Y + 10 - port.Parent!.Position.Y - port.Parent.Height!.Value).Where(distance => distance is >= 0 and < 5).ToList();

            Assert.Multiple(() =>
            {
                Assert.That(right, Has.Count.GreaterThan(50));
                Assert.That(right.Count(distance => distance == 2), Is.GreaterThan(right.Count * 0.9), "on the right, as on the left");
                Assert.That(bottom, Is.Not.Empty);
                Assert.That(bottom.Count(distance => distance == 2), Is.GreaterThan(bottom.Count * 0.9), "at the bottom, as at the top");
            });
        }

        [Test]
        public void Verify_that_both_ends_of_an_edge_at_a_list_agree_on_its_bends()
        {
            // A bend is persisted relative to both ends of its edge. Both only give the same point when
            // the two boxes have the size they have in Capella.
            var edges = this.Diagrams("In-Flight Entertainment System")
                .SelectMany(diagram => diagram.Edges)
                .Where(edge => edge.Source != null && edge.Target?.SiriusElement is SiriusDiagram.IDNodeList && edge.Target.NotationView.LayoutConstraint is Notation.ISize { Width: > 0, Height: > 0 })
                .ToList();

            Assert.That(edges, Is.Not.Empty);
            Assert.That(edges.Select(Disagreement), Has.All.LessThan(1.5));
        }

        [Test]
        public void Verify_that_both_ends_of_an_edge_at_a_container_without_a_size_agree_on_its_bends()
        {
            var diagram = this.Diagrams("aida-single-model/AIDA").Single(diagram => diagram.Name == "[PAB] Drone mass analysis");
            var names = new[] { "Propulsion unit 1", "Flight control system", "Payload", "Power supply", "Structure" };
            var edges = diagram.Edges
                .Where(edge => names.Contains(edge.Source?.Label?.Text) && edge.Target?.Label?.Text.Contains(" - Max: ") == true)
                .ToList();

            Assert.Multiple(() =>
            {
                Assert.That(edges.Select(edge => edge.Source!.Label!.Text), Is.EquivalentTo(names));
                Assert.That(edges.Select(edge => (edge.Source!.Width, edge.Source.Height)), Has.All.EqualTo(((double?)148, (double?)68)), "the default size, also with 20 ports");
                Assert.That(edges.Select(Disagreement), Has.All.LessThan(1.5));
            });
        }

        private static double Disagreement(Edge edge)
        {
            var bend = ((Notation.IRelativeBendpoints)edge.NotationView.Bendpoints!).Points!.Split('$')[0].Trim('[', ']').Split(',')
                .Select(value => double.Parse(value, CultureInfo.InvariantCulture))
                .ToArray();
            var source = Anchor(edge.Source!, edge.NotationView.SourceAnchor) + new Point(bend[0], bend[1]);
            var target = Anchor(edge.Target!, edge.NotationView.TargetAnchor) + new Point(bend[2], bend[3]);

            return System.Math.Max(System.Math.Abs(source.X - target.X), System.Math.Abs(source.Y - target.Y));
        }

        private static Point Anchor(Box box, Notation.IAnchor? anchor)
        {
            var fraction = (anchor as Notation.IIdentityAnchor)?.Id?.Split(')')[0].TrimStart('(').Split(',')
                .Select(value => double.Parse(value, CultureInfo.InvariantCulture))
                .ToArray() ?? new[] { 0.5, 0.5 };

            return box.Position + new Point(fraction[0] * box.Width!.Value, fraction[1] * box.Height!.Value);
        }

        private static Notation.Node Node(SiriusDiagram.IDDiagramElement element, int x, int y, int width, int height)
        {
            return new Notation.Node { Id = $"n-{element.Id}", Element = element, LayoutConstraint = new Notation.Bounds { X = x, Y = y, Width = width, Height = height } };
        }

        private static SiriusDiagram.DSemanticDiagram Representation(Notation.Node node)
        {
            var notationDiagram = new Notation.Diagram { Id = "notation" };
            notationDiagram.PersistedChildren.Add(node);

            var representation = new SiriusDiagram.DSemanticDiagram { Id = "representation" };
            representation.OwnedAnnotationEntries.Add(new SiriusDescription.AnnotationEntry { Source = "GMF_DIAGRAMS", Data = notationDiagram });
            return representation;
        }

        private (double? Width, double? Height) Size(SiriusDiagram.IDDiagramElement element)
        {
            element.Id = "element";
            var box = this.DiagramBuilder.Build(Representation(Node(element, 0, 0, 200, 100))).Boxes.Single();

            return (box.Width, box.Height);
        }

        private IReadOnlyList<Diagram> Diagrams(string model)
        {
            using var scope = XmiReaderBuilder.Create();
            var path = Path.Combine(TestContext.CurrentContext.TestDirectory, "TestData", $"{model}.aird");

            return this.DiagramBuilder.BuildAll(scope.BuildAirdModelLoader().Load(path).Elements.Values);
        }
    }
}
