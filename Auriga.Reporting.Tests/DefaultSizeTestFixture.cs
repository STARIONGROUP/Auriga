// ------------------------------------------------------------------------------------------------
// <copyright file="DefaultSizeTestFixture.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Reporting.Tests
{
    using System.Linq;

    using Auriga.Reporting.Drawing;
    using Auriga.Reporting.Model;

    using NUnit.Framework;

    using Notation = Auriga.Diagram.Notation;
    using SiriusDescription = Auriga.Diagram.Viewpoint.Description;
    using SiriusDiagram = Auriga.Diagram.Diagram;

    /// <summary>
    /// The default size tests: a container that persists no size takes the default of Sirius,
    /// 150×70 with its shadow, unless its contents need more. Its ports do not enlarge it; they are
    /// placed on its border.
    /// </summary>
    [TestFixture]
    public class DefaultSizeTestFixture : ReportingTestFixtureBase
    {
        private const string LongName = "A name that is a good deal wider than the default width of a container";

        [Test]
        public void Verify_that_an_empty_container_takes_the_default_size()
        {
            Assert.Multiple(() =>
            {
                Assert.That(Size(this.Build(Flat(), -1, -1)), Is.EqualTo((148d, 68d)), "neither is persisted");
                Assert.That(Size(this.Build(Flat(), 90, -1)), Is.EqualTo((88d, 68d)), "a persisted width is kept");
                Assert.That(Size(this.Build(Flat(), -1, 40)), Is.EqualTo((148d, 38d)), "a persisted height is kept");
                Assert.That(Size(this.Build(new SiriusDiagram.DNodeContainer(), -1, -1)), Is.EqualTo((38d, 38d)), "without a flat style the default is 40x40");
            });
        }

        [Test]
        public void Verify_that_the_size_of_the_diagram_element_comes_before_the_default_size()
        {
            var wide = Flat();
            wide.Width = 30;

            var both = Flat();
            both.Width = 6;
            both.Height = 5;

            var none = Flat();
            none.Width = 0;
            none.Height = -1;

            Assert.Multiple(() =>
            {
                Assert.That(Size(this.Build(wide, -1, -1)), Is.EqualTo((298d, 68d)));
                Assert.That(Size(this.Build(both, -1, -1)), Is.EqualTo((58d, 48d)), "also when it is smaller");
                Assert.That(Size(this.Build(none, -1, -1)), Is.EqualTo((148d, 68d)), "zero and -1 mean that there is none");
                Assert.That(Size(this.Build(wide, 200, 100)), Is.EqualTo((198d, 98d)), "a persisted size comes first");
            });
        }

        [Test]
        public void Verify_that_a_container_grows_when_its_contents_need_more()
        {
            var small = this.Build(Flat(), -1, -1, Node(new SiriusDiagram.DNode { Id = "inner" }, 10, 20, 30, 10));
            var wide = this.Build(Flat(), -1, -1, Node(new SiriusDiagram.DNode { Id = "inner" }, 10, 20, 300, 10));
            var inner = wide.Children.Single();

            Assert.Multiple(() =>
            {
                Assert.That(Size(small), Is.EqualTo((148d, 68d)), "the contents fit");
                Assert.That(wide.Position.X + wide.Width, Is.EqualTo(inner.Position.X + 300 + 6), "the contents and a margin");
                Assert.That(wide.Height, Is.EqualTo(68), "the other dimension keeps the default");
            });
        }

        [Test]
        public void Verify_that_a_container_grows_for_the_ports_of_its_contents()
        {
            var node = Node(new SiriusDiagram.DNode { Id = "inner" }, 10, 20, 300, 100);
            node.PersistedChildren.Add(Port(292, 40));

            var box = this.Build(Flat(), -1, -1, node);
            var inner = box.Children.Single();

            Assert.That(box.Position.X + box.Width, Is.EqualTo(inner.Position.X + 302 + 6), "the port sticks out of the contents by 2 pixels");
        }

        [Test]
        public void Verify_that_a_container_grows_for_its_label()
        {
            var element = Flat();
            element.Name = LongName;

            var box = this.Build(element, -1, -1);

            Assert.Multiple(() =>
            {
                Assert.That(box.Width, Is.EqualTo(LabelWidth(box)).Within(0.001).And.GreaterThan(300));
                Assert.That(box.Height, Is.EqualTo(68), "the height keeps the default");
            });
        }

        [TestCase(280, 30, 288, TestName = "a port on the right tells where the border is, further to the left")]
        [TestCase(600, 30, 608, TestName = "a port on the right tells where the border is, further to the right")]
        public void Verify_that_a_port_corrects_the_estimated_width_of_a_name(int x, int y, double expected)
        {
            var element = Flat();
            element.Name = LongName;

            var box = this.Build(element, -1, -1, Port(x, y), Port(-2, 20));
            var port = box.Children[0];

            Assert.Multiple(() =>
            {
                Assert.That(box.Width, Is.EqualTo(expected));
                Assert.That(port.Position, Is.EqualTo(box.Position + new Point(x, y)), "the port keeps its position");
            });
        }

        [TestCase(-2, 30, TestName = "a port on the left says nothing about the width")]
        [TestCase(280, 60, TestName = "a port on the bottom border says nothing about the width")]
        [TestCase(280, -2, TestName = "a port on the top border says nothing about the width")]
        public void Verify_that_other_ports_do_not_change_the_width_of_a_name(int x, int y)
        {
            var element = Flat();
            element.Name = LongName;

            var box = this.Build(element, -1, -1, Port(x, y));

            Assert.That(box.Width, Is.EqualTo(LabelWidth(box)).Within(0.001));
        }

        [Test]
        public void Verify_that_a_port_does_not_change_a_width_that_follows_from_the_contents()
        {
            var element = Flat();
            element.Name = "short";

            var box = this.Build(element, -1, -1, Node(new SiriusDiagram.DNode { Id = "inner" }, 10, 20, 300, 10), Port(400, 30));
            var inner = box.Children[0];

            Assert.That(box.Position.X + box.Width, Is.EqualTo(inner.Position.X + 300 + 6));
        }

        [Test]
        public void Verify_that_a_port_does_not_make_a_container_smaller_than_its_contents()
        {
            var element = Flat();
            element.Name = LongName;

            var box = this.Build(element, -1, -1, Node(new SiriusDiagram.DNode { Id = "inner" }, 10, 20, 250, 10), Port(230, 30));
            var inner = box.Children[0];

            Assert.That(box.Position.X + box.Width, Is.EqualTo(inner.Position.X + 250 + 6));
        }

        [TestCase(-2, 25, -2, 25, TestName = "a port on the left border keeps its position")]
        [TestCase(189, 25, 189, 25, TestName = "a port next to the right border keeps its position")]
        [TestCase(120, 90, 120, 90, TestName = "a port on the bottom border keeps its position")]
        [TestCase(230, 25, 190, 25, TestName = "a port beside a container with a persisted size is placed on its border")]
        [TestCase(120, 170, 120, 90, TestName = "a port below a container with a persisted size is placed on its border")]
        [TestCase(120, -170, 120, -2, TestName = "a port above a container with a persisted size is placed on its border")]
        public void Verify_that_the_ports_of_a_container_with_a_persisted_size_are_on_its_border(int x, int y, double expectedX, double expectedY)
        {
            var box = this.Build(Flat(), 200, 100, Port(x, y));

            Assert.Multiple(() =>
            {
                Assert.That(Size(box), Is.EqualTo((198d, 98d)));
                Assert.That(box.Children.Single().Position, Is.EqualTo(box.Position + new Point(expectedX, expectedY)));
            });
        }

        [Test]
        public void Verify_that_a_port_that_covers_another_one_moves_to_the_nearest_free_place()
        {
            var box = this.Build(Flat(), 200, 100, Port(-2, 30), Port(-2, 17), Port(-2, 25), Port(-2, 11), Port(60, -2), Port(61, -2), Port(71, -2));

            // The first four are ports of the function "Store Digital Media" in a diagram of the
            // In-Flight model; their places are those in its export.
            Assert.That(box.Children.Select(port => new Point(port.Position.X - box.Position.X, port.Position.Y - box.Position.Y)), Is.EqualTo(new[]
            {
                new Point(-2, 30), new Point(-2, 17), new Point(-2, 41), new Point(-2, 6), new Point(60, -2), new Point(71, -2), new Point(82, -2),
            }));
        }

        [Test]
        public void Verify_that_a_port_without_a_free_place_stays_where_it_is()
        {
            var box = this.Build(Flat(), 200, 22, Port(-2, 5), Port(-2, 6));

            Assert.That(box.Children.Select(port => new Point(port.Position.X - box.Position.X, port.Position.Y - box.Position.Y)), Is.EqualTo(new[] { new Point(-2, 5), new Point(-2, 6) }));
        }

        [TestCase(90, -1, 140, 30, 80, 30, TestName = "without a persisted height a port is placed on the border")]
        [TestCase(-1, 40, 70, 60, 70, 30, TestName = "without a persisted width a port is placed on the border")]
        public void Verify_that_a_port_is_placed_on_the_border_when_one_dimension_is_not_persisted(int width, int height, int x, int y, double expectedX, double expectedY)
        {
            var box = this.Build(Flat(), width, height, Port(x, y));

            Assert.That(box.Children.Single().Position, Is.EqualTo(box.Position + new Point(expectedX, expectedY)));
        }

        [TestCase(SiriusDiagram.ContainerLayout.HorizontalStack)]
        [TestCase(SiriusDiagram.ContainerLayout.VerticalStack)]
        public void Verify_that_a_stack_and_its_compartments_have_a_smaller_default_size(SiriusDiagram.ContainerLayout layout)
        {
            var empty = Flat();
            empty.ChildrenPresentation = layout;

            var stack = Flat();
            stack.ChildrenPresentation = layout;
            var compartment = Flat();
            compartment.Id = "compartment";

            var box = this.Build(stack, -1, -1, Node(compartment, 0, 0, -1, -1));
            var inner = box.Children.Single();

            Assert.Multiple(() =>
            {
                Assert.That(Size(this.Build(empty, -1, -1)), Is.EqualTo((38d, 38d)), "the stack, without its shadow");
                Assert.That(Size(inner), Is.EqualTo((40d, 40d)), "a compartment has no shadow");
                Assert.That(box.Position.X + box.Width, Is.EqualTo(inner.Position.X + 40), "a stack has no margin");
                Assert.That(box.Position.Y + box.Height, Is.EqualTo(inner.Position.Y + 40), "a stack has no margin");
            });
        }

        [Test]
        public void Verify_that_a_container_grows_beyond_the_size_of_its_diagram_element()
        {
            var element = Flat();
            element.Width = 6;
            element.Height = 5;

            var box = this.Build(element, -1, -1, Node(new SiriusDiagram.DNode { Id = "inner" }, 10, 20, 300, 100));
            var inner = box.Children.Single();

            Assert.Multiple(() =>
            {
                Assert.That(box.Position.X + box.Width, Is.EqualTo(inner.Position.X + 300 + 6));
                Assert.That(box.Position.Y + box.Height, Is.EqualTo(inner.Position.Y + 100 + 6));
            });
        }

        [TestCase(140, 30, 140, 30, TestName = "a port on the right border stays there")]
        [TestCase(-2, 30, -2, 30, TestName = "a port on the left border stays there")]
        [TestCase(70, 60, 70, 60, TestName = "a port on the bottom border stays there")]
        [TestCase(70, -2, 70, -2, TestName = "a port on the top border stays there")]
        [TestCase(200, 30, 140, 30, TestName = "a port beyond the right border moves to it")]
        [TestCase(-40, 30, -2, 30, TestName = "a port beyond the left border moves to it")]
        [TestCase(70, 66, 70, 60, TestName = "a port below the container moves to the bottom border")]
        [TestCase(70, -50, 70, -2, TestName = "a port above the container moves to the top border")]
        [TestCase(200, 300, 138, 60, TestName = "a port beyond a corner stays within the width")]
        [TestCase(400, 80, 138, 60, TestName = "a port below and far to the right goes to the bottom border")]
        [TestCase(400, -20, 138, -2, TestName = "a port above and far to the right goes to the top border")]
        [TestCase(-20, -50, 0, -2, TestName = "a port beyond the top left corner stays within the width")]
        [TestCase(-40, -3, -2, 0, TestName = "a port on the left stays below the top border")]
        [TestCase(200, 61, 140, 58, TestName = "a port on the right stays above the bottom border")]
        [TestCase(120, 25, 140, 25, TestName = "a port inside the container moves to the nearest border")]
        public void Verify_that_a_port_is_placed_on_the_border_and_does_not_enlarge_the_container(int x, int y, double expectedX, double expectedY)
        {
            var box = this.Build(Flat(), -1, -1, Port(x, y));
            var port = box.Children.Single();

            Assert.Multiple(() =>
            {
                Assert.That(Size(box), Is.EqualTo((148d, 68d)));
                Assert.That((port.Position.X - box.Position.X, port.Position.Y - box.Position.Y), Is.EqualTo((expectedX, expectedY)));
            });
        }

        [Test]
        public void Verify_that_a_container_drawn_as_an_image_holds_the_positions_of_its_ports()
        {
            var image = new SiriusDiagram.DNodeContainer { OwnedStyle = new SiriusDiagram.WorkspaceImage() };
            var box = this.Build(image, 273, -1, Port(-2, 48));
            var port = box.Children.Single();

            Assert.Multiple(() =>
            {
                Assert.That(Size(box), Is.EqualTo((273d, 58d)));
                Assert.That(port.Position, Is.EqualTo(box.Position + new Point(-2, 48)), "the port keeps its position");
            });
        }

        [Test]
        public void Verify_that_the_label_of_a_border_node_moves_with_it()
        {
            var port = Port(200, 30);
            port.PersistedChildren.Add(new Notation.Node { Id = "name", Type = "5010", LayoutConstraint = new Notation.Location { X = 12, Y = 3 } });

            // The name of a port is placed against the port, so this border node displays another element.
            var element = (SiriusDiagram.DNode)port.Element;
            element.Name = "border node";
            element.Target = new Auriga.Model.Fa.FunctionalChain();

            var moved = this.Build(Flat(), -1, -1, port).Children.Single();

            Assert.That(moved.Label?.Position, Is.EqualTo(moved.Position + new Point(12, 3)));
        }

        /// <summary>
        /// Builds a diagram of one container at (20, 10) and answers its box.
        /// </summary>
        /// <param name="element">the diagram element of the container</param>
        /// <param name="width">the persisted width, or -1</param>
        /// <param name="height">the persisted height, or -1</param>
        /// <param name="children">the nodes on or in the container</param>
        /// <returns>the box of the container</returns>
        private Box Build(SiriusDiagram.DNodeContainer element, int width, int height, params Notation.Node[] children)
        {
            element.Id = "container";
            var node = Node(element, 20, 10, width, height);

            foreach (var child in children)
            {
                node.PersistedChildren.Add(child);
            }

            return this.DiagramBuilder.Build(Representation(node)).Boxes.Single();
        }

        /// <summary>
        /// A container drawn as a rectangle, as nearly every container of Capella is.
        /// </summary>
        /// <returns>the diagram element</returns>
        private static SiriusDiagram.DNodeContainer Flat()
        {
            return new SiriusDiagram.DNodeContainer { OwnedStyle = new SiriusDiagram.FlatContainerStyle() };
        }

        /// <summary>
        /// A port on the border of a node, without a persisted size.
        /// </summary>
        /// <param name="x">the x-coordinate, relative to the node</param>
        /// <param name="y">the y-coordinate, relative to the node</param>
        /// <returns>the node</returns>
        private static Notation.Node Port(int x, int y)
        {
            var port = Node(new SiriusDiagram.DNode { Id = "port", Target = new Auriga.Model.Fa.ComponentPort() }, x, y, 1, 1);
            port.Type = "3012";

            return port;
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

        /// <summary>
        /// The width a container needs for its name: a margin of 6 on both sides, less the shadow.
        /// </summary>
        /// <param name="box">the box of the container</param>
        /// <returns>the width</returns>
        private static double LabelWidth(Box box)
        {
            var style = box.Style.Resolved;

            return new TextMetrics().Width(box.Label!.Text, style.FontSize, style.Bold) + 12 - 2;
        }

        private static (double?, double?) Size(Box box)
        {
            return (box.Width, box.Height);
        }
    }
}
