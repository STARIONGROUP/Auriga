// ------------------------------------------------------------------------------------------------
// <copyright file="DiagramBuilderTestFixture.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Reporting.Tests
{
    using System.Linq;

    using Auriga.Reporting.Builders;
    using Auriga.Reporting.Drawing;
    using Auriga.Reporting.Icons;
    using Auriga.Reporting.Model;
    using Auriga.Reporting.Styles;

    using Microsoft.Extensions.Logging.Abstractions;

    using NUnit.Framework;

    using Notation = Auriga.Diagram.Notation;
    using SiriusDiagram = Auriga.Diagram.Diagram;
    using SiriusDescription = Auriga.Diagram.Viewpoint.Description;
    using SiriusViewpoint = Auriga.Diagram.Viewpoint;

    /// <summary>
    /// Tests the <see cref="DiagramBuilder"/> against hand-built object graphs: absolute position
    /// accumulation, GMF size sentinels, label-node folding, auxiliary-node (compartment) nesting,
    /// anchor and bendpoint route math, and the Sirius/semantic back-links — the coordinate rules
    /// that must hold regardless of fixture content.
    /// </summary>
    [TestFixture]
    public class DiagramBuilderTestFixture : ReportingTestFixtureBase
    {
        [Test]
        public void Verify_that_the_builder_guards_its_arguments()
        {
            var styleResolver = new StyleResolver(new CapellaDefaultPalette(), NullLoggerFactory.Instance);
            var tooltipResolver = new TooltipResolver();
            var textMetrics = new TextMetrics();
            var imageMetrics = new ImageMetrics(new CapellaIconRegistry(NullLoggerFactory.Instance));
            var stackLayout = new StackLayout(textMetrics);
            var edgeRouter = new EdgeRouter(imageMetrics, NullLoggerFactory.Instance);
            var edgeLabelLayout = new EdgeLabelLayout();
            var nodeDiagramBuilder = new NodeDiagramBuilder(styleResolver, tooltipResolver, textMetrics, imageMetrics, stackLayout, edgeRouter, edgeLabelLayout);
            var sequenceDiagramBuilder = new SequenceDiagramBuilder(styleResolver, tooltipResolver, textMetrics, imageMetrics, stackLayout, edgeRouter, edgeLabelLayout);

            Assert.Multiple(() =>
            {
                Assert.That(() => this.DiagramBuilder.Build(null!), Throws.ArgumentNullException);
                Assert.That(
                    () => this.DiagramBuilder.Build(new SiriusDiagram.DSemanticDiagram()),
                    Throws.InvalidOperationException.With.Message.Contains("no GMF notation diagram"));
                Assert.That(() => new DiagramBuilder(null!, sequenceDiagramBuilder, new TableBuilder(textMetrics), NullLoggerFactory.Instance), Throws.ArgumentNullException);
                Assert.That(() => new DiagramBuilder(nodeDiagramBuilder, null!, new TableBuilder(textMetrics), NullLoggerFactory.Instance), Throws.ArgumentNullException);
                Assert.That(() => new DiagramBuilder(nodeDiagramBuilder, sequenceDiagramBuilder, null!, NullLoggerFactory.Instance), Throws.ArgumentNullException);
                Assert.That(() => new DiagramBuilder(nodeDiagramBuilder, sequenceDiagramBuilder, new TableBuilder(textMetrics), null!), Throws.ArgumentNullException);
                Assert.That(() => new NodeDiagramBuilder(null!, tooltipResolver, textMetrics, imageMetrics, stackLayout, edgeRouter, edgeLabelLayout), Throws.ArgumentNullException);
                Assert.That(() => new NodeDiagramBuilder(styleResolver, null!, textMetrics, imageMetrics, stackLayout, edgeRouter, edgeLabelLayout), Throws.ArgumentNullException);
                Assert.That(() => new NodeDiagramBuilder(styleResolver, tooltipResolver, null!, imageMetrics, stackLayout, edgeRouter, edgeLabelLayout), Throws.ArgumentNullException);
                Assert.That(() => new NodeDiagramBuilder(styleResolver, tooltipResolver, textMetrics, imageMetrics, null!, edgeRouter, edgeLabelLayout), Throws.ArgumentNullException);
                Assert.That(() => new NodeDiagramBuilder(styleResolver, tooltipResolver, textMetrics, null!, stackLayout, edgeRouter, edgeLabelLayout), Throws.ArgumentNullException);
                Assert.That(() => new ImageMetrics(null!), Throws.ArgumentNullException);
                Assert.That(() => new EdgeRouter(null!, NullLoggerFactory.Instance), Throws.ArgumentNullException);
                Assert.That(() => new EdgeRouter(imageMetrics, null!), Throws.ArgumentNullException);
                Assert.That(() => edgeRouter.Route(null!, null, null, null), Throws.ArgumentNullException);
                Assert.That(() => edgeRouter.SeparateCoincidentEdges(null!), Throws.ArgumentNullException);
                Assert.That(() => edgeLabelLayout.Apply(null!, false), Throws.ArgumentNullException);
                Assert.That(() => new TableBuilder(null!), Throws.ArgumentNullException);
                Assert.That(() => new StackLayout(null!), Throws.ArgumentNullException);
                Assert.That(() => stackLayout.AppliesTo(null!), Throws.ArgumentNullException);
                Assert.That(() => stackLayout.Apply(null!), Throws.ArgumentNullException);
                Assert.That(() => new NodeDiagramBuilder(styleResolver, tooltipResolver, textMetrics, imageMetrics, stackLayout, null!, edgeLabelLayout), Throws.ArgumentNullException);
                Assert.That(() => new NodeDiagramBuilder(styleResolver, tooltipResolver, textMetrics, imageMetrics, stackLayout, edgeRouter, null!), Throws.ArgumentNullException);
                Assert.That(() => new SequenceDiagramBuilder(null!, tooltipResolver, textMetrics, imageMetrics, stackLayout, edgeRouter, edgeLabelLayout), Throws.ArgumentNullException);
                Assert.That(() => new SequenceDiagramBuilder(styleResolver, null!, textMetrics, imageMetrics, stackLayout, edgeRouter, edgeLabelLayout), Throws.ArgumentNullException);
                Assert.That(() => new SequenceDiagramBuilder(styleResolver, tooltipResolver, textMetrics, imageMetrics, stackLayout, null!, edgeLabelLayout), Throws.ArgumentNullException);
                Assert.That(() => new SequenceDiagramBuilder(styleResolver, tooltipResolver, textMetrics, imageMetrics, stackLayout, edgeRouter, null!), Throws.ArgumentNullException);
                Assert.That(() => tooltipResolver.Resolve((Box)null!), Throws.ArgumentNullException);
                Assert.That(() => tooltipResolver.Resolve((Edge)null!), Throws.ArgumentNullException);
                Assert.That(() => this.DiagramBuilder.BuildAll(null!), Throws.ArgumentNullException);
            });
        }

        [Test]
        public void Verify_that_build_all_resolves_names_and_skips_what_it_cannot_build()
        {
            var named = Representation(new Notation.Node { Id = "node-named", Element = new SiriusDiagram.DNode { Id = "sirius-a", Name = "a" } });
            var unmatched = Representation(new Notation.Node { Id = "node-unmatched", Element = new SiriusDiagram.DNode { Id = "sirius-b", Name = "b" } });
            unmatched.Id = "rep-2";
            var anonymous = Representation(new Notation.Node { Id = "node-anonymous", Element = new SiriusDiagram.DNode { Id = "sirius-c", Name = "c" } });
            anonymous.Id = null;
            var withoutNotation = new SiriusDiagram.DSemanticDiagram { Id = "rep-3" };

            var descriptor = new SiriusViewpoint.DRepresentationDescriptor { RepPath = "#rep-1", Name = "named" };
            var nameless = new SiriusViewpoint.DRepresentationDescriptor { RepPath = "#rep-2" };
            var pathless = new SiriusViewpoint.DRepresentationDescriptor { Name = "orphan" };

            var diagrams = this.DiagramBuilder.BuildAll(new Auriga.Core.IAurigaElement[] { named, unmatched, anonymous, withoutNotation, descriptor, nameless, pathless });

            Assert.Multiple(() =>
            {
                Assert.That(diagrams, Has.Count.EqualTo(3), "the representation without a notation diagram is skipped");
                Assert.That(diagrams[0].Name, Is.EqualTo("named"), "named through its descriptor");
                Assert.That(diagrams[0].NotationDiagram, Is.Not.Null);
                Assert.That(diagrams[1].Name, Is.Null, "its descriptor carries no name");
                Assert.That(diagrams[2].Name, Is.Null, "no identifier to match a descriptor on");
            });
        }

        [Test]
        public void Verify_the_point_value_semantics()
        {
            Assert.Multiple(() =>
            {
                Assert.That(new Point(1, 2) + new Point(3, 4), Is.EqualTo(new Point(4, 6)));
                Assert.That(new Point(1, 2) == new Point(1, 2), Is.True);
                Assert.That(new Point(1, 2) != new Point(1, 3), Is.True);
                Assert.That(new Point(1, 2) != new Point(2, 2), Is.True);
                Assert.That(new Point(1, 2).Equals((object)new Point(1, 2)), Is.True);
                Assert.That(new Point(1, 2).Equals("not a point"), Is.False);
                Assert.That(new Point(1, 2).GetHashCode(), Is.EqualTo(new Point(1, 2).GetHashCode()));
            });
        }

        [TestCase(120, 90)]
        [TestCase(-1, -1)]
        public void Verify_that_a_container_without_children_pins_its_title_to_the_top_band(int width, int height)
        {
            var node = new Notation.Node { Id = "n-empty", Element = new SiriusDiagram.DNodeContainer { Id = "empty", Name = "empty" } };
            node.LayoutConstraint = new Notation.Bounds { X = 0, Y = 0, Width = width, Height = height };

            var label = this.DiagramBuilder.Build(Representation(new[] { node })).Boxes.Single().Label!;

            Assert.Multiple(() =>
            {
                Assert.That(label.PinTop, Is.True);
                Assert.That(label.Position, Is.Null);
            });
        }

        [Test]
        public void Verify_that_a_container_with_children_pins_its_title_to_the_top_band()
        {
            var containerSirius = new SiriusDiagram.DNodeContainer { Id = "cont-title", Name = "container" };
            var childNode = new Notation.Node { Id = "n-child-t", Element = new SiriusDiagram.DNode { Id = "child-t", Name = "child" } };
            childNode.LayoutConstraint = new Notation.Bounds { X = 5, Y = 30, Width = 40, Height = 20 };
            var containerNode = new Notation.Node { Id = "n-cont-t", Element = containerSirius };
            containerNode.LayoutConstraint = new Notation.Bounds { X = 0, Y = 0, Width = 120, Height = 90 };
            containerNode.PersistedChildren.Add(childNode);

            var leafNode = new Notation.Node { Id = "n-leaf-t", Element = new SiriusDiagram.DNode { Id = "leaf-t", Name = "leaf" } };
            leafNode.LayoutConstraint = new Notation.Bounds { X = 200, Y = 0, Width = 80, Height = 40 };

            var diagram = this.DiagramBuilder.Build(Representation(new[] { containerNode, leafNode }));

            var container = diagram.Boxes.Single(box => box.Identifier == "cont-title");
            var leaf = diagram.Boxes.Single(box => box.Identifier == "leaf-t");

            Assert.Multiple(() =>
            {
                Assert.That(container.Label!.PinTop, Is.True, "a container with children pins its title to the top band");
                Assert.That(container.Label!.Position, Is.Null);
                Assert.That(leaf.Label!.PinTop, Is.False, "a childless node centers its title");
                Assert.That(leaf.Label!.Position, Is.Null);
            });
        }

        [Test]
        public void Verify_that_a_node_with_a_port_centers_its_title()
        {
            var port = new Notation.Node { Id = "n-port", Type = "3001", Element = new SiriusDiagram.DNode { Id = "port", Target = new Auriga.Model.Fa.FunctionInputPort() } };
            port.LayoutConstraint = new Notation.Bounds { X = -2, Y = 20, Width = 10, Height = 10 };
            var node = new Notation.Node { Id = "n-function", Element = new SiriusDiagram.DNode { Id = "function", Name = "function" } };
            node.LayoutConstraint = new Notation.Bounds { X = 0, Y = 0, Width = 120, Height = 90 };
            node.PersistedChildren.Add(port);

            var box = this.DiagramBuilder.Build(Representation(new[] { node })).Boxes.Single();

            Assert.Multiple(() =>
            {
                Assert.That(box.Children, Has.Count.EqualTo(1));
                Assert.That(box.Label!.PinTop, Is.False, "a port is on the border and not below the title");
                Assert.That(box.Label!.Position, Is.Null);
            });
        }

        [Test]
        public void Verify_that_nested_positions_accumulate_to_absolute_coordinates()
        {
            var semanticTarget = new object();
            var childSirius = new SiriusDiagram.DNode { Id = "child-1", Name = "child" };
            var parentSirius = new SiriusDiagram.DNodeContainer { Id = "parent-1", Name = "parent", Target = semanticTarget };

            var childNode = new Notation.Node { Id = "n-child", Element = childSirius };
            childNode.LayoutConstraint = new Notation.Bounds { X = 10, Y = 20, Width = 30, Height = -1 };

            var parentNode = new Notation.Node { Id = "n-parent", Element = parentSirius };
            parentNode.LayoutConstraint = new Notation.Bounds { X = 100, Y = 50, Width = 200, Height = 120 };
            parentNode.PersistedChildren.Add(childNode);

            var diagram = this.DiagramBuilder.Build(Representation(parentNode), "synthetic");

            var parent = diagram.Boxes.Single();
            var child = parent.Children.Single();

            Assert.Multiple(() =>
            {
                Assert.That(diagram.Name, Is.EqualTo("synthetic"));
                Assert.That(parent.Position, Is.EqualTo(new Point(100, 50)));
                Assert.That(parent.Width, Is.EqualTo(198), "a persisted size includes a shadow of 2");
                Assert.That(parent.Height, Is.EqualTo(118));

                // The child's persisted (10, 20) is relative to its parent; its -1 height is
                // unpersisted, so it is synthesized from the label (a line of 12.8 + title padding)
                // rather than left unset, while its persisted width is kept.
                Assert.That(child.Position, Is.EqualTo(new Point(110, 70)));
                Assert.That(child.Width, Is.EqualTo(30));
                Assert.That(child.Height, Is.EqualTo(24.8).Within(0.001));
                Assert.That(child.Parent, Is.SameAs(parent));

                Assert.That(parent.SiriusElement, Is.SameAs(parentSirius));
                Assert.That(parent.SemanticElement, Is.SameAs(semanticTarget));
                Assert.That(parent.NotationView, Is.SameAs(parentNode));
                Assert.That(parent.Label!.Text, Is.EqualTo("parent"));
                Assert.That(diagram.QueryAllBoxes().Count(), Is.EqualTo(2));
            });
        }

        [Test]
        public void Verify_that_an_absolute_bounds_filter_overrides_the_relative_geometry()
        {
            var sirius = new SiriusDiagram.DNode { Id = "d-abs", Name = "filtered" };
            sirius.GraphicalFilters.Add(new SiriusDiagram.AbsoluteBoundsFilter { X = 300, Y = 400, Width = 20, Height = 60 });

            var node = new Notation.Node { Id = "n-abs", Element = sirius };
            node.LayoutConstraint = new Notation.Bounds { X = 5, Y = 6, Width = 1, Height = 1 };

            var diagram = this.DiagramBuilder.Build(Representation(node));
            var box = diagram.Boxes.Single();

            Assert.Multiple(() =>
            {
                Assert.That(box.Position, Is.EqualTo(new Point(300, 400)), "the filter's absolute position replaces the accumulated offset");
                Assert.That(box.Width, Is.EqualTo(20));
                Assert.That(box.Height, Is.EqualTo(60));
                Assert.That(box.HasAbsoluteBounds, Is.True);
            });
        }

        [Test]
        public void Verify_that_a_gmf_note_builds_from_the_notation_alone()
        {
            var note = new Notation.Shape { Id = "note-1", Description = "A note\r\n\r\nwith paragraphs", FillColor = (0xCC << 16) | (0xFF << 8) | 0xFF };
            note.LayoutConstraint = new Notation.Bounds { X = 700, Y = 20, Width = 300, Height = 120 };

            var diagram = this.DiagramBuilder.Build(Representation(note));
            var box = diagram.Boxes.Single();

            Assert.Multiple(() =>
            {
                Assert.That(box.SiriusElement, Is.Null, "a note has no Sirius counterpart");
                Assert.That(box.Position, Is.EqualTo(new Point(700, 20)));
                Assert.That(box.Label!.Text, Is.EqualTo("A note\r\n\r\nwith paragraphs"));
                Assert.That(box.Label.Position, Is.EqualTo(new Point(706, 26)), "the text starts inside the border and margin of the note");
                Assert.That(box.Label.Width, Is.EqualTo(279), "wrapped to the note's width, clear of the folded corner");
                Assert.That(box.Style.Resolved.FillColor, Is.EqualTo(new Color(255, 255, 204)), "the note's own fill applies");
            });
        }

        [Test]
        public void Verify_that_a_label_node_contributes_the_label_geometry()
        {
            var sirius = new SiriusDiagram.DNode { Id = "d-1", Name = "labelled" };

            var labelNode = new Notation.Node();
            labelNode.LayoutConstraint = new Notation.Location { X = -9, Y = 32 };

            var node = new Notation.Node { Id = "n-1", Element = sirius };
            node.LayoutConstraint = new Notation.Bounds { X = 380, Y = 237, Width = 41, Height = 31 };
            node.PersistedChildren.Add(labelNode);

            var diagram = this.DiagramBuilder.Build(Representation(node));

            var box = diagram.Boxes.Single();

            Assert.Multiple(() =>
            {
                Assert.That(box.Label!.Text, Is.EqualTo("labelled"));
                Assert.That(box.Label.Position, Is.EqualTo(new Point(371, 269)), "the label offset is relative to its box");
                Assert.That(box.Children, Is.Empty, "a label node is folded into its box, not a nested box");
            });
        }

        [Test]
        public void Verify_that_an_auxiliary_compartment_nests_its_children_into_the_enclosing_box()
        {
            var containerSirius = new SiriusDiagram.DNodeContainer { Id = "c-1", Name = "container" };
            var nestedSirius = new SiriusDiagram.DNode { Id = "d-2", Name = "nested" };

            var nestedNode = new Notation.Node { Id = "n-nested", Element = nestedSirius };
            nestedNode.LayoutConstraint = new Notation.Bounds { X = 5, Y = 6 };

            // The compartment carries the container's own Sirius element (not a distinct one) and an
            // offset of its own, as GMF persists scrollable compartments.
            var compartment = new Notation.Node { Id = "n-compartment", Element = containerSirius };
            compartment.LayoutConstraint = new Notation.Location { X = 2, Y = 30 };
            compartment.PersistedChildren.Add(nestedNode);

            var containerNode = new Notation.Node { Id = "n-container", Element = containerSirius };
            containerNode.LayoutConstraint = new Notation.Bounds { X = 100, Y = 100 };
            containerNode.PersistedChildren.Add(compartment);

            var diagram = this.DiagramBuilder.Build(Representation(containerNode));

            var container = diagram.Boxes.Single();
            var nested = container.Children.Single();

            Assert.Multiple(() =>
            {
                Assert.That(nested.SiriusElement, Is.SameAs(nestedSirius));
                Assert.That(nested.Parent, Is.SameAs(container), "the compartment is transparent in the box tree");
                Assert.That(nested.Position, Is.EqualTo(new Point(107, 136)), "the compartment's offset still accumulates");
            });
        }

        [Test]
        public void Verify_that_an_edge_routes_from_the_persisted_bendpoints_and_anchors()
        {
            var sourceSirius = new SiriusDiagram.DNode { Id = "src-1", Name = "source" };
            var targetSirius = new SiriusDiagram.DNode { Id = "tgt-1", Name = "target" };
            var edgeSirius = new SiriusDiagram.DEdge { Id = "e-1", Name = "flow", Target = new object() };

            var sourceNode = new Notation.Node { Id = "n-src", Element = sourceSirius };
            sourceNode.LayoutConstraint = new Notation.Bounds { X = 0, Y = 0, Width = 100, Height = 100 };

            var targetNode = new Notation.Node { Id = "n-tgt", Element = targetSirius };
            targetNode.LayoutConstraint = new Notation.Bounds { X = 200, Y = 0, Width = 100, Height = 100 };

            var notationEdge = new Notation.Edge
            {
                Id = "n-edge",
                Element = edgeSirius,
                Source = sourceNode,
                Target = targetNode,
                Bendpoints = new Notation.RelativeBendpoints { Points = "[0, 0, -200, 0]$[100, 70, -100, 70]$[200, 0, 0, 0]" },
            };

            var diagram = this.DiagramBuilder.Build(Representation(new[] { sourceNode, targetNode }, new[] { notationEdge }));

            var edge = diagram.Edges.Single();

            Assert.Multiple(() =>
            {
                Assert.That(edge.Source!.SiriusElement, Is.SameAs(sourceSirius));
                Assert.That(edge.Target!.SiriusElement, Is.SameAs(targetSirius));
                Assert.That(edge.SiriusElement, Is.SameAs(edgeSirius));
                Assert.That(edge.SemanticElement, Is.SameAs(edgeSirius.Target));
                Assert.That(edge.Label!.Text, Is.EqualTo("flow"));

                // The first and last bendpoint entries are stale endpoint artifacts; only the
                // middle entry is a real bend, resolved against both ends: (50, 50) + (100, 70) =
                // (150, 120). Each endpoint is the crossing of the anchor-reference line (box
                // centers here) toward the bend with the box's bounds: out of the 100x100 source
                // at (100, 85), into the 100x100 target at (200, 85).
                Assert.That(edge.Route, Is.EqualTo(new[] { new Point(100, 85), new Point(150, 120), new Point(200, 85) }));
            });
        }

        [Test]
        public void Verify_that_stale_two_entry_bendpoints_yield_the_clipped_straight_line()
        {
            var sourceNode = new Notation.Node { Id = "n-src-stale", Element = new SiriusDiagram.DNode { Id = "src-stale", Name = "source" } };
            sourceNode.LayoutConstraint = new Notation.Bounds { X = 0, Y = 0, Width = 100, Height = 100 };

            var targetNode = new Notation.Node { Id = "n-tgt-stale", Element = new SiriusDiagram.DNode { Id = "tgt-stale", Name = "target" } };
            targetNode.LayoutConstraint = new Notation.Bounds { X = 200, Y = 0, Width = 100, Height = 100 };

            // GMF always persists the connection's two endpoints as the first and last bendpoint
            // entries; with no entries between them there is no real bend, and the stale offsets
            // must not bend the route — the line runs straight between the boundary crossings.
            var notationEdge = new Notation.Edge
            {
                Id = "n-edge-stale",
                Source = sourceNode,
                Target = targetNode,
                Bendpoints = new Notation.RelativeBendpoints { Points = "[9, 46, 15, -120]$[29, 146, 35, -20]" },
            };

            var diagram = this.DiagramBuilder.Build(Representation(new[] { sourceNode, targetNode }, new[] { notationEdge }));

            Assert.That(diagram.Edges.Single().Route, Is.EqualTo(new[] { new Point(100, 50), new Point(200, 50) }));
        }

        [Test]
        public void Verify_that_a_dot_placeholder_end_label_does_not_render()
        {
            var sourceNode = new Notation.Node { Id = "n-src-lbl", Element = new SiriusDiagram.DNode { Id = "src-lbl", Name = "source" } };
            sourceNode.LayoutConstraint = new Notation.Bounds { X = 0, Y = 0, Width = 20, Height = 20 };
            var targetNode = new Notation.Node { Id = "n-tgt-lbl", Element = new SiriusDiagram.DNode { Id = "tgt-lbl", Name = "target" } };
            targetNode.LayoutConstraint = new Notation.Bounds { X = 100, Y = 0, Width = 20, Height = 20 };

            // Capella persists "." as the placeholder for an end label a mapping declares but the
            // element leaves empty; a real multiplicity like "[1..*]" must still render.
            var placeholderEdge = new Notation.Edge
            {
                Id = "n-placeholder",
                Element = new SiriusDiagram.DEdge { Id = "e-placeholder", BeginLabel = " . ", EndLabel = "." },
                Source = sourceNode,
                Target = targetNode,
            };
            var multiplicityEdge = new Notation.Edge
            {
                Id = "n-multiplicity",
                Element = new SiriusDiagram.DEdge { Id = "e-multiplicity", EndLabel = "[1..*] " },
                Source = sourceNode,
                Target = targetNode,
            };

            var diagram = this.DiagramBuilder.Build(Representation(new[] { sourceNode, targetNode }, new[] { placeholderEdge, multiplicityEdge }));

            var placeholder = diagram.Edges.Single(edge => edge.Identifier == "e-placeholder");
            var multiplicity = diagram.Edges.Single(edge => edge.Identifier == "e-multiplicity");

            Assert.Multiple(() =>
            {
                Assert.That(placeholder.BeginLabel, Is.Null, "a '.' begin label is Capella's empty placeholder");
                Assert.That(placeholder.EndLabel, Is.Null, "a '.' end label is Capella's empty placeholder");
                Assert.That(multiplicity.EndLabel!.Text, Is.EqualTo("[1..*]"), "a real multiplicity still renders, trimmed");
            });
        }

        [Test]
        public void Verify_that_an_edge_without_bendpoints_routes_anchor_to_anchor()
        {
            var sourceSirius = new SiriusDiagram.DNode { Id = "src-2", Name = "source" };
            var targetSirius = new SiriusDiagram.DNode { Id = "tgt-2", Name = "target" };

            var sourceNode = new Notation.Node { Id = "n-src2", Element = sourceSirius };
            sourceNode.LayoutConstraint = new Notation.Bounds { X = 10, Y = 10, Width = 20, Height = 20 };

            var targetNode = new Notation.Node { Id = "n-tgt2", Element = targetSirius };
            targetNode.LayoutConstraint = new Notation.Bounds { X = 110, Y = 10, Width = 20, Height = 20 };

            // No anchors and no bendpoints persisted: both references default to the view centers,
            // and the endpoints clip to the facing box edges.
            var notationEdge = new Notation.Edge { Id = "n-edge2", Source = sourceNode, Target = targetNode };

            var diagram = this.DiagramBuilder.Build(Representation(new[] { sourceNode, targetNode }, new[] { notationEdge }));

            var edge = diagram.Edges.Single();

            Assert.Multiple(() =>
            {
                Assert.That(edge.Route, Is.EqualTo(new[] { new Point(30, 20), new Point(110, 20) }));
                Assert.That(edge.SiriusElement, Is.Null, "a notation edge without a Sirius element still routes");
                Assert.That(edge.Identifier, Is.EqualTo("n-edge2"), "the identifier falls back to the notation id");
                Assert.That(edge.Label, Is.Null);
            });
        }

        [Test]
        public void Verify_the_fallbacks_for_malformed_and_unmapped_geometry()
        {
            var targetSirius = new SiriusDiagram.DNode { Id = "tgt-3", Name = "target" };

            var targetNode = new Notation.Node { Id = "n-tgt3", Element = targetSirius };
            targetNode.LayoutConstraint = new Notation.Bounds { X = 50, Y = 50, Width = 10, Height = 10 };

            // The source view is an auxiliary node at diagram level: it maps to no box, so the route
            // falls back to the target-relative bendpoint offsets; the malformed target anchor falls
            // back to the view center.
            var auxiliarySource = new Notation.Node { Id = "n-aux" };

            var withBendpoints = new Notation.Edge
            {
                Id = "n-edge3",
                Source = auxiliarySource,
                Target = targetNode,
                TargetAnchor = new Notation.IdentityAnchor { Id = "not-a-fraction" },
                Bendpoints = new Notation.RelativeBendpoints { Points = "[1, 2, -5, -10]$garbage$[not,numbers,at,all]" },
            };

            // Neither end maps to a box and no bendpoints parse: the route is empty.
            var unroutable = new Notation.Edge { Id = "n-edge4", Source = auxiliarySource, Bendpoints = new Notation.RelativeBendpoints() };

            var diagram = this.DiagramBuilder.Build(Representation(new[] { auxiliarySource, targetNode }, new[] { withBendpoints, unroutable }));

            Assert.Multiple(() =>
            {
                // Target center (55, 55) plus the single well-formed target-relative offset (-5, -10).
                Assert.That(diagram.Edges[0].Route, Is.EqualTo(new[] { new Point(50, 45) }));
                Assert.That(diagram.Edges[0].Source, Is.Null, "a diagram-level auxiliary view maps to no box");
                Assert.That(diagram.Edges[1].Route, Is.Empty);
                Assert.That(diagram.Boxes, Has.Count.EqualTo(1), "the auxiliary node contributes no box");
            });
        }

        [Test]
        public void Verify_that_styles_are_carried_from_both_models()
        {
            var siriusStyle = new SiriusDiagram.FlatContainerStyle { Id = "s-1" };
            var containerSirius = new SiriusDiagram.DNodeContainer { Id = "c-2", Name = "styled", OwnedStyle = siriusStyle };

            var fontStyle = new Notation.FontStyle { FontName = "Ubuntu" };
            var node = new Notation.Node { Id = "n-styled", Element = containerSirius };
            node.Styles.Add(fontStyle);

            var diagram = this.DiagramBuilder.Build(Representation(node));

            var box = diagram.Boxes.Single();

            Assert.Multiple(() =>
            {
                Assert.That(box.Style.SiriusStyle, Is.SameAs(siriusStyle));
                Assert.That(box.Style.NotationStyles, Is.EqualTo(new[] { fontStyle }));
            });
        }

        /// <summary>
        /// Wraps the supplied top-level notation nodes and edges in a representation carrying its
        /// GMF notation diagram, the shape the builder consumes.
        /// </summary>
        /// <param name="nodes">the top-level notation nodes</param>
        /// <param name="edges">the notation edges</param>
        /// <returns>the Sirius representation</returns>
        private static SiriusDiagram.DSemanticDiagram Representation(Notation.INode[] nodes, Notation.Edge[]? edges = null)
        {
            var notationDiagram = new Notation.Diagram { Id = "notation-1" };

            foreach (var node in nodes)
            {
                notationDiagram.PersistedChildren.Add(node);
            }

            foreach (var edge in edges ?? System.Array.Empty<Notation.Edge>())
            {
                notationDiagram.PersistedEdges.Add(edge);
            }

            var representation = new SiriusDiagram.DSemanticDiagram { Id = "rep-1" };
            representation.OwnedAnnotationEntries.Add(new SiriusDescription.AnnotationEntry
            {
                Source = "GMF_DIAGRAMS",
                Data = notationDiagram,
            });

            return representation;
        }

        /// <summary>
        /// Wraps a single top-level notation node in a representation.
        /// </summary>
        /// <param name="node">the top-level notation node</param>
        /// <returns>the Sirius representation</returns>
        private static SiriusDiagram.DSemanticDiagram Representation(Notation.INode node)
        {
            return Representation(new[] { node });
        }
    }
}
