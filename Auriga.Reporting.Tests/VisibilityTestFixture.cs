// ------------------------------------------------------------------------------------------------
// <copyright file="VisibilityTestFixture.cs" company="Starion Group S.A.">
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
    using Auriga.Reporting.Drawing;
    using Auriga.Reporting.Model;

    using Auriga.Xmi;

    using NUnit.Framework;

    using NotationModel = Auriga.Diagram.Notation;
    using SiriusDescription = Auriga.Diagram.Viewpoint.Description;
    using SiriusDiagram = Auriga.Diagram.Diagram;

    /// <summary>
    /// The visibility acceptance tests: Capella hides diagram elements (a
    /// <c>HideFilter</c>) and folds a collapsed container's children away (a <c>CollapseFilter</c>)
    /// by persisting the GMF view <c>visible="false"</c>. The builder must skip those views — else
    /// their stale layout piles the hidden subtree at the origin and inflates the canvas. Verified
    /// on the In-Flight <c>[PCBD] Behavioural Components</c>, whose sibling diagram's
    /// implementation-component subtree is persisted hidden. A hidden name (a
    /// <c>HideLabelFilter</c>) and a collapsed port are not drawn either.
    /// </summary>
    [TestFixture]
    public class VisibilityTestFixture : ReportingTestFixtureBase
    {
        private const string BehaviouralComponentsUid = "_o27AcKO1EeSgDIOKB3Rd0g";

        private const string ImplementationComponentsUid = "_6Rra8KQUEeSgDIOKB3Rd0g";

        private const string TopLevelSystemOverviewUid = "_xXSwEKv6EeSTJvLsyJitsw";

        private const string TopLevelFunctionalOverviewUid = "_gaN78KyfEeSJ1PX7slxG4w";

        private const string HighLevelSystemOverviewUid = "_TGdI0JZDEeS1n7CBuZtEDQ";

        private List<Diagram> diagrams = null!;

        private Diagram diagram = null!;

        [OneTimeSetUp]
        public void SetUp()
        {
            var path = Path.Combine(TestContext.CurrentContext.TestDirectory, "TestData", "In-Flight Entertainment System.aird");
            using var scope = XmiReaderBuilder.Create();
            var result = scope.BuildAirdModelLoader().Load(path);

            this.diagrams = this.DiagramBuilder.BuildAll(result.Elements.Values).ToList();
            this.diagram = this.diagrams.Single(candidate => candidate.Identifier == BehaviouralComponentsUid);
        }

        [Test]
        public void Verify_that_hidden_elements_and_edges_are_excluded()
        {
            var boxes = this.diagram.QueryAllBoxes().ToList();

            // The persisted notation carries the sibling diagram's implementation-component subtree
            // as hidden element nodes (visible="false"); the builder must have skipped every one.
            var hiddenElementNodes = Flatten(this.diagram.NotationDiagram.PersistedChildren)
                .Where(node => node.Element != null && node.Visible == false)
                .ToList();

            Assert.Multiple(() =>
            {
                Assert.That(hiddenElementNodes, Is.Not.Empty, "the diagram genuinely persists hidden element nodes to exclude");
                Assert.That(boxes, Is.Not.Empty, "the diagram still renders its visible behaviour components");
                Assert.That(boxes, Has.All.Matches<Box>(box => box.NotationView.Visible != false), "no hidden node is built into a box");
                Assert.That(this.diagram.Edges, Has.All.Matches<Edge>(edge => edge.NotationView.Visible != false), "no hidden edge is built");
            });
        }

        [Test]
        public void Verify_that_the_hidden_names_of_physical_links_are_not_built()
        {
            var links = this.diagrams.Single(candidate => candidate.Identifier == ImplementationComponentsUid).Edges
                .Where(edge => edge.SiriusElement?.Name == "Ethernet Connector")
                .ToList();

            Assert.Multiple(() =>
            {
                Assert.That(links, Is.Not.Empty, "the links themselves are visible");
                Assert.That(links, Has.All.Matches<Edge>(edge => edge.Label == null));
            });
        }

        [Test]
        public void Verify_that_an_edge_with_a_blank_name_has_no_name()
        {
            var edges = this.diagrams.Single(candidate => candidate.Name == "[CDB] Play Video Movie - Logical").Edges
                .Where(edge => edge.SiriusElement?.Name == " ")
                .ToList();

            Assert.Multiple(() =>
            {
                Assert.That(edges, Is.Not.Empty);
                Assert.That(edges, Has.All.Matches<Edge>(edge => edge.Label == null), "there would be only an icon");
            });
        }

        [Test]
        public void Verify_that_the_name_of_a_port_is_built_where_the_diagram_shows_it()
        {
            var ports = this.diagrams.Single(candidate => candidate.Identifier == ImplementationComponentsUid).QueryAllBoxes()
                .Where(box => box.SemanticElement is Auriga.Model.Information.IPort)
                .ToList();

            var named = ports.Where(port => port.Label != null).ToList();

            Assert.Multiple(() =>
            {
                Assert.That(ports, Has.Count.GreaterThan(1), "there are other ports, whose names are hidden");
                Assert.That(named.Select(port => port.Label!.Text), Is.EqualTo(new[] { "Jack" }));
                Assert.That(named.Single().Label!.Position!.Value.X, Is.LessThan(named.Single().Position.X - 10), "to the left of the port");
            });
        }

        [Test]
        public void Verify_that_a_port_without_a_view_for_its_name_has_none()
        {
            var ports = this.diagrams.Single(candidate => candidate.Identifier == HighLevelSystemOverviewUid).QueryAllBoxes()
                .Where(box => box.SemanticElement is Auriga.Model.Information.IPort)
                .ToList();

            Assert.Multiple(() =>
            {
                Assert.That(ports, Has.Some.Matches<Box>(port => port.SiriusElement!.GraphicalFilters.OfType<SiriusDiagram.IHideLabelFilter>().Any() == false), "the name of a port is not hidden");
                Assert.That(ports, Has.All.Matches<Box>(port => port.Label == null));
            });
        }

        [Test]
        public void Verify_that_the_name_of_a_function_with_ports_is_in_the_middle()
        {
            var function = this.diagrams.Single(candidate => candidate.Identifier == TopLevelSystemOverviewUid).QueryAllBoxes().Single(box => box.Label?.Text == "Run Services");

            Assert.Multiple(() =>
            {
                Assert.That(function.Children, Is.Not.Empty);
                Assert.That(function.Label!.PinTop, Is.False);
            });
        }

        [TestCase(10, -7, null, "left", TestName = "the name of a port is left of it, level with its bottom")]
        [TestCase(10, 11, null, "right", TestName = "the name of a port is right of it, level with its bottom")]
        [TestCase(10, null, 5, "below", TestName = "the name of a port is centred below it")]
        [TestCase(10, 11, -9, "above", TestName = "the name of a port is centred above it")]
        [TestCase(40, 44, 10, "right at 10", TestName = "the name of a large port keeps its height")]
        [TestCase(40, 44, -2, "right at 0", TestName = "the name of a large port does not stick out above it")]
        [TestCase(40, 15, 45, "below at 15", TestName = "the name below a large port keeps its distance from the left")]
        [TestCase(40, -4, -20, "above at 0", TestName = "the name above a large port does not stick out to the left")]
        public void Verify_that_the_name_of_a_port_is_placed_against_its_nearest_side(int portSize, int? x, int? y, string expected)
        {
            var node = Port(148, 40, false);
            var element = (SiriusDiagram.DNode)node.Element;
            element.Name = "Jack";
            element.OwnedStyle = new SiriusDiagram.Square { ShowIcon = false };
            node.LayoutConstraint = new NotationModel.Bounds { X = 148, Y = 40, Width = portSize, Height = portSize };

            // The view of the shape comes first here. Its layout constraint is not that of the name.
            node.PersistedChildren.Add(new NotationModel.Node { Id = "shape", Type = "3005", LayoutConstraint = new NotationModel.Bounds() });
            node.PersistedChildren.Add(new NotationModel.Node { Id = "name", Type = "5010", LayoutConstraint = new NotationModel.Location { X = x, Y = y } });

            var container = Node(new SiriusDiagram.DNodeContainer { Id = "container" }, 100, 100, 152, 102);
            container.PersistedChildren.Add(node);

            var port = this.Build(new[] { container }).Boxes.Single().Children.Single();
            var metrics = new TextMetrics();
            var width = metrics.Width("Jack", port.Style.Resolved.FontSize);
            var height = metrics.LineHeight(port.Style.Resolved.FontSize);

            var offset = expected switch
            {
                "left" => new Point(-width - 1, portSize - height),
                "right" => new Point(portSize + 1, portSize - height),
                "below" => new Point((portSize - width) / 2, portSize + 1),
                "above" => new Point((portSize - width) / 2, -height - 1),
                "right at 10" => new Point(portSize + 1, 10),
                "right at 0" => new Point(portSize + 1, 0),
                "below at 15" => new Point(15, portSize + 1),
                _ => new Point(0, -height - 1),
            };

            Assert.Multiple(() =>
            {
                Assert.That(port.Label!.Text, Is.EqualTo("Jack"));
                Assert.That(port.Label.Position!.Value.X, Is.EqualTo(port.Position.X + offset.X).Within(0.001));
                Assert.That(port.Label.Position!.Value.Y, Is.EqualTo(port.Position.Y + offset.Y).Within(0.001));
            });
        }

        [Test]
        public void Verify_that_the_hidden_name_of_a_port_is_not_built()
        {
            var node = Port(148, 40, false);
            var element = (SiriusDiagram.DNode)node.Element;
            element.Name = "Jack";
            element.GraphicalFilters.Add(new SiriusDiagram.HideLabelFilter());
            node.PersistedChildren.Add(new NotationModel.Node { Id = "name", Type = "5010", LayoutConstraint = new NotationModel.Location { X = 11 } });

            var container = Node(new SiriusDiagram.DNodeContainer { Id = "container" }, 100, 100, 152, 102);
            container.PersistedChildren.Add(node);

            Assert.That(this.Build(new[] { container }).Boxes.Single().Children.Single().Label, Is.Null);
        }

        [Test]
        public void Verify_that_collapsed_ports_are_not_drawn_and_keep_their_edges()
        {
            var overview = this.diagrams.Single(candidate => candidate.Identifier == TopLevelSystemOverviewUid);
            var ports = overview.QueryAllBoxes().Where(box => box.SemanticElement is Auriga.Model.Information.IPort).ToList();

            Assert.Multiple(() =>
            {
                Assert.That(ports, Is.Not.Empty);
                Assert.That(ports, Has.All.Matches<Box>(port => port.Style.Resolved.Shape == ShapeKind.None && port.Width == 1 && port.Height == 1));
                Assert.That(ports, Has.All.Matches<Box>(port => overview.Edges.Any(edge => edge.Source == port || edge.Target == port)), "an edge ends at every port");
            });
        }

        [TestCase("[PFCD] Start Playing VOD Movie", "Broadcast VOD Movie [+]", "Broadcast Data")]
        [TestCase("[PFCD] PFC of PFCs", "PFC1 [+]", "FE7")]
        public void Verify_that_a_collapsed_functional_chain_is_closed(string name, string chainName, string exchange)
        {
            var chains = this.diagrams.Single(candidate => candidate.Name == name);
            var chain = chains.QueryAllBoxes().Single(box => box.Label?.Text == chainName);

            Assert.Multiple(() =>
            {
                Assert.That(chain.Children.Single().Children, Is.Empty, "the functions of the chain are not built");
                Assert.That(chain.Height, Is.EqualTo(56));
                Assert.That(chains.Edges.Where(edge => edge.Label?.Text == exchange).Select(edge => edge.Target), Is.EqualTo(new[] { chain }), "one exchange, which ends at the chain");
                Assert.That(chains.Edges, Has.All.Matches<Edge>(edge => edge.Source != null && edge.Target != null), "no exchange inside the chain is left");
            });
        }

        [Test]
        public void Verify_that_only_the_edges_into_a_collapsed_compartment_are_left_out()
        {
            var inner = Node(new SiriusDiagram.DNodeContainer { Id = "inner" }, 10, 10, 60, 60);
            var nested = Node(new SiriusDiagram.DNode { Id = "nested" }, 5, 5, 20, 20);
            inner.PersistedChildren.Add(nested);

            var compartment = new NotationModel.Node { Id = "compartment", Type = "7001" };
            compartment.Styles.Add(new NotationModel.DrawerStyle { Collapsed = true });
            compartment.PersistedChildren.Add(inner);

            var container = Node(new SiriusDiagram.DNodeContainer { Id = "container" }, 0, 0, 100, 100);
            container.PersistedChildren.Add(compartment);
            var other = Node(new SiriusDiagram.DNode { Id = "other" }, 200, 0, 50, 50);

            var built = this.Build(
                new[] { container, other },
                Link("into", other, nested),
                Link("out-of", inner, other),
                Link("to-container", other, container),
                Link("to-compartment", compartment, other),
                Link("without-an-end", other, null));

            Assert.Multiple(() =>
            {
                Assert.That(built.QueryAllBoxes().Select(box => box.Identifier), Is.EqualTo(new[] { "container", "other" }));
                Assert.That(built.Edges.Select(edge => edge.Identifier), Is.EqualTo(new[] { "to-container", "to-compartment", "without-an-end" }));
            });

            static NotationModel.Edge Link(string id, NotationModel.IView source, NotationModel.IView? target)
            {
                return new NotationModel.Edge { Id = $"n-{id}", Source = source, Target = target, Element = new SiriusDiagram.DEdge { Id = id } };
            }
        }

        [Test]
        public void Verify_that_the_name_of_an_exchange_category_is_built_once()
        {
            const string category = "VOD Movie Control Commands";
            var overview = this.diagrams.Single(candidate => candidate.Identifier == TopLevelFunctionalOverviewUid);

            Assert.Multiple(() =>
            {
                Assert.That(overview.Edges.Count(edge => edge.Label?.Text == category), Is.EqualTo(1), "on the edge");
                Assert.That(overview.QueryAllBoxes().Count(box => box.SiriusElement?.Name == category), Is.EqualTo(2), "a pin at both ends");
                Assert.That(overview.QueryAllBoxes().Count(box => box.Label?.Text == category), Is.Zero, "the pins do not repeat it");
            });
        }

        [TestCase(null, true, true, true, TestName = "without a filter every label of an edge is built")]
        [TestCase(new int[0], false, false, false, TestName = "a filter without labels hides every label of an edge")]
        [TestCase(new[] { 6001 }, true, false, true, TestName = "a filter hides only the name of an edge")]
        [TestCase(new[] { 6002 }, false, true, true, TestName = "a filter hides only the begin label of an edge")]
        [TestCase(new[] { 6001, 6003 }, true, false, false, TestName = "a filter hides the name and the end label of an edge")]
        public void Verify_that_the_labels_of_an_edge_are_hidden_separately(int[]? hidden, bool hasBegin, bool hasName, bool hasEnd)
        {
            var element = new SiriusDiagram.DEdge { Id = "edge", Name = "name", BeginLabel = "begin", EndLabel = "end" };

            if (hidden != null)
            {
                var filter = new SiriusDiagram.HideLabelFilter();
                filter.HiddenLabels.AddRange(hidden);
                element.GraphicalFilters.Add(filter);
            }

            var source = Node(new SiriusDiagram.DNode { Id = "source" }, 0, 0, 50, 50);
            var target = Node(new SiriusDiagram.DNode { Id = "target" }, 200, 0, 50, 50);
            var edge = this.Build(new[] { source, target }, new NotationModel.Edge { Id = "n-edge", Source = source, Target = target, Element = element }).Edges.Single();

            Assert.Multiple(() =>
            {
                Assert.That(edge.BeginLabel != null, Is.EqualTo(hasBegin));
                Assert.That(edge.Label != null, Is.EqualTo(hasName));
                Assert.That(edge.EndLabel != null, Is.EqualTo(hasEnd));
                Assert.That(edge.Tooltip, Does.Contain("name"), "the tooltip still tells what it is");
            });
        }

        [TestCase(true)]
        [TestCase(false)]
        public void Verify_that_a_hidden_name_of_an_element_is_not_built(bool hidden)
        {
            var elements = new SiriusDiagram.IDDiagramElement[]
            {
                new SiriusDiagram.DNode { Id = "node", Name = "node" },
                new SiriusDiagram.DNodeContainer { Id = "container", Name = "container" },
                new SiriusDiagram.DNodeList { Id = "list", Name = "list" },
            };

            if (hidden)
            {
                foreach (var element in elements)
                {
                    element.GraphicalFilters.Add(new SiriusDiagram.HideLabelFilter());
                }
            }

            var boxes = this.Build(elements.Select(element => Node(element, 0, 0, 100, 50)).ToArray()).Boxes;

            Assert.Multiple(() =>
            {
                Assert.That(boxes, Has.Count.EqualTo(3));
                Assert.That(boxes, Has.All.Matches<Box>(box => (box.Label == null) == hidden));
            });
        }

        [TestCase(true, 1d, 248d, ShapeKind.None)]
        [TestCase(false, 10d, 242d, ShapeKind.Rectangle)]
        public void Verify_that_a_collapsed_port_keeps_its_size_and_is_not_drawn(bool collapsed, double size, double x, ShapeKind shape)
        {
            var container = Node(new SiriusDiagram.DNodeContainer { Id = "container" }, 100, 100, 152, 102);
            container.PersistedChildren.Add(Port(148, 40, collapsed));

            var port = this.Build(new[] { container }).Boxes.Single().Children.Single();

            Assert.Multiple(() =>
            {
                Assert.That((port.Width, port.Height), Is.EqualTo(((double?)size, (double?)size)));
                Assert.That(port.Style.Resolved.Shape, Is.EqualTo(shape));
                Assert.That(port.Position, Is.EqualTo(new Point(x, 140)), "a collapsed port is 2 pixels inside the border at 250, another one 8");
            });
        }

        [Test]
        public void Verify_that_an_edge_ends_at_a_collapsed_port()
        {
            var container = Node(new SiriusDiagram.DNodeContainer { Id = "container" }, 100, 100, 152, 102);
            var port = Port(148, 40, true);
            container.PersistedChildren.Add(port);
            var target = Node(new SiriusDiagram.DNode { Id = "target" }, 400, 115, 50, 51);

            var built = this.Build(new[] { container, target }, new NotationModel.Edge { Id = "n-edge", Source = port, Target = target, Element = new SiriusDiagram.DEdge { Id = "edge" } });
            var edge = built.Edges.Single();

            Assert.Multiple(() =>
            {
                Assert.That(edge.Source, Is.SameAs(built.Boxes[0].Children.Single()));
                Assert.That(edge.Route[0].X, Is.EqualTo(249).Within(1), "at most 2 pixels inside the border at 250");
                Assert.That(edge.Route[0].Y, Is.EqualTo(140.5).Within(0.5));
            });
        }

        [TestCase(200, 30, 146, 30, TestName = "a collapsed port goes to the right border")]
        [TestCase(-20, 30, 1, 30, TestName = "a collapsed port goes to the left border")]
        [TestCase(70, 90, 70, 66, TestName = "a collapsed port goes to the bottom border")]
        [TestCase(70, -20, 70, 1, TestName = "a collapsed port goes to the top border")]
        public void Verify_that_a_collapsed_port_is_placed_just_inside_the_border(int x, int y, double expectedX, double expectedY)
        {
            var container = Node(new SiriusDiagram.DNodeContainer { Id = "container", OwnedStyle = new SiriusDiagram.FlatContainerStyle() }, 0, 0, -1, -1);
            container.PersistedChildren.Add(Port(x, y, true));

            var box = this.Build(new[] { container }).Boxes.Single();

            Assert.Multiple(() =>
            {
                Assert.That((box.Width, box.Height), Is.EqualTo(((double?)148, (double?)68)));
                Assert.That(box.Children.Single().Position, Is.EqualTo(new Point(expectedX, expectedY)));
            });
        }

        [Test]
        public void Verify_that_a_collapsed_port_corrects_the_estimated_width_of_a_name()
        {
            var element = new SiriusDiagram.DNodeContainer { Id = "container", Name = "A name that is a good deal wider than the default width of a container", OwnedStyle = new SiriusDiagram.FlatContainerStyle() };
            var container = Node(element, 0, 0, -1, -1);
            container.PersistedChildren.Add(Port(400, 30, true));

            Assert.That(this.Build(new[] { container }).Boxes.Single().Width, Is.EqualTo(402), "the port lies 2 pixels inside the border");
        }

        /// <summary>
        /// Builds the diagram of a representation with the supplied notation.
        /// </summary>
        /// <param name="nodes">the top-level nodes</param>
        /// <param name="edges">the edges</param>
        /// <returns>the diagram</returns>
        private Diagram Build(NotationModel.INode[] nodes, params NotationModel.IEdge[] edges)
        {
            var notationDiagram = new NotationModel.Diagram { Id = "notation" };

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

            return this.DiagramBuilder.Build(representation);
        }

        /// <summary>
        /// A port on the border of a container, persisted at a size of 1 by 1.
        /// </summary>
        /// <param name="x">the x-coordinate, relative to the container</param>
        /// <param name="y">the y-coordinate, relative to the container</param>
        /// <param name="collapsed">whether the port is collapsed</param>
        /// <returns>the node</returns>
        private static NotationModel.Node Port(int x, int y, bool collapsed)
        {
            var element = new SiriusDiagram.DNode { Id = "port", Target = new Auriga.Model.Fa.ComponentPort() };

            if (collapsed)
            {
                element.GraphicalFilters.Add(new SiriusDiagram.CollapseFilter { Width = 10, Height = 10 });
            }

            var port = Node(element, x, y, 1, 1);
            port.Type = "3012";

            return port;
        }

        private static NotationModel.Node Node(SiriusDiagram.IDDiagramElement element, int x, int y, int width, int height)
        {
            return new NotationModel.Node { Id = $"n-{element.Id}", Element = element, LayoutConstraint = new NotationModel.Bounds { X = x, Y = y, Width = width, Height = height } };
        }

        /// <summary>
        /// Flattens a notation node forest depth-first into every node it contains.
        /// </summary>
        /// <param name="nodes">the root notation nodes</param>
        /// <returns>every node, roots and descendants</returns>
        private static IEnumerable<NotationModel.INode> Flatten(IEnumerable<NotationModel.INode> nodes)
        {
            foreach (var node in nodes)
            {
                yield return node;

                foreach (var descendant in Flatten(node.PersistedChildren))
                {
                    yield return descendant;
                }
            }
        }
    }
}
