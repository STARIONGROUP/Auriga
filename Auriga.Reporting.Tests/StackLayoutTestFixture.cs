// ------------------------------------------------------------------------------------------------
// <copyright file="StackLayoutTestFixture.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Reporting.Tests
{
    using System.Collections.Generic;
    using System.Linq;

    using Auriga.Reporting.Drawing;
    using Auriga.Reporting.Model;

    using NUnit.Framework;

    using Notation = Auriga.Diagram.Notation;
    using SiriusDescription = Auriga.Diagram.Viewpoint.Description;
    using SiriusDiagram = Auriga.Diagram.Diagram;

    /// <summary>
    /// The layout tests of a state with its regions stacked below its title, on synthetic diagrams:
    /// what is derived when Capella persists no size, and what is kept when it does.
    /// </summary>
    [TestFixture]
    public class StackLayoutTestFixture : ReportingTestFixtureBase
    {
        [Test]
        public void Verify_that_a_state_is_sized_around_its_region()
        {
            var state = this.State("Idle", Location(30, 50), Region("region", Bounds(0, 0, 100, 60)));
            var region = Regions(state).Single();

            Assert.Multiple(() =>
            {
                Assert.That((state.Width, state.Height), Is.EqualTo((102d, 88d)));
                Assert.That(region.Position, Is.EqualTo(new Point(31, 77)), "the region starts below the title");
                Assert.That((region.Width, region.Height), Is.EqualTo((100d, 60d)), "the region keeps its size");
                Assert.That(region.Label!.Position, Is.EqualTo(new Point(36, 83)), "its name sits in its corner");
            });
        }

        [Test]
        public void Verify_that_a_state_without_any_persisted_size_fits_its_title()
        {
            var narrow = this.State("Idle", Location(0, 0), Region("region", Location(0, 0)));
            var wide = this.State("Seat TV - Interrupted", Location(0, 0), Region("region", Location(0, 0)));

            Assert.Multiple(() =>
            {
                Assert.That(Regions(narrow).Single().Height, Is.EqualTo(40), "an empty region has Capella's default height");
                Assert.That(narrow.Height, Is.EqualTo(68));
                Assert.That(wide.Height, Is.EqualTo(68), "the title fits on one line");
                Assert.That(wide.Width, Is.GreaterThan(narrow.Width!.Value + 50));
            });
        }

        [Test]
        public void Verify_that_a_region_without_a_persisted_size_has_a_minimum_width_and_holds_its_name()
        {
            var shortest = this.State("A", Location(0, 0), Region("r", Location(0, 0)));
            var named = this.State("A", Location(0, 0), Region("a region with a long name", Location(0, 0)));

            Assert.Multiple(() =>
            {
                Assert.That(Regions(shortest).Single().Width, Is.EqualTo(40), "Capella's default width");
                Assert.That(shortest.Width, Is.EqualTo(42));
                Assert.That(Regions(named).Single().Width, Is.GreaterThan(100));
            });
        }

        [Test]
        public void Verify_that_a_state_without_a_persisted_size_holds_the_contents_of_its_region()
        {
            var region = Region("region", Location(0, 0));
            var compartment = new Notation.Node { Id = "n-contents", Type = "7002" };
            compartment.PersistedChildren.Add(new Notation.Node { Id = "n-nested", Type = "3007", Element = new SiriusDiagram.DNode { Id = "nested" }, LayoutConstraint = Bounds(200, 100, 30, 20) });
            region.PersistedChildren.Add(compartment);

            var state = this.State("Idle", Location(0, 0), region);
            var nested = Regions(state).Single().Children.Single();

            Assert.Multiple(() =>
            {
                Assert.That(nested.Position, Is.EqualTo(new Point(206, 133)), "the contents move with the region");
                Assert.That(state.Width, Is.GreaterThanOrEqualTo(nested.Position.X + nested.Width!.Value));
                Assert.That(state.Height, Is.GreaterThanOrEqualTo(nested.Position.Y + nested.Height!.Value));
            });
        }

        [TestCase(true, -1, 28d, 0, TestName = "a collapsed region without a height has Capella's fixed one")]
        [TestCase(true, 50, 50d, 0, TestName = "a collapsed region keeps the height it persists")]
        [TestCase(false, -1, 126d, 1, TestName = "a region that is not collapsed shows its contents")]
        public void Verify_that_a_collapsed_region_is_closed(bool collapsed, int height, double expected, int contents)
        {
            var region = Region("chain", Bounds(0, 0, 309, height));
            var compartment = new Notation.Node { Id = "n-contents", Type = "7002" };
            compartment.Styles.Add(new Notation.DrawerStyle { Collapsed = collapsed });
            compartment.PersistedChildren.Add(new Notation.Node { Id = "n-nested", Type = "3007", Element = new SiriusDiagram.DNode { Id = "nested" }, LayoutConstraint = Bounds(200, 100, 30, 20) });
            region.PersistedChildren.Add(compartment);

            var chain = this.Stack(new Auriga.Model.Fa.FunctionalChainReference(), "PFC1 [+]", Location(0, 0), region);
            var box = chain.Children.Single();

            Assert.Multiple(() =>
            {
                Assert.That(box.Children, Has.Count.EqualTo(contents));
                Assert.That((box.Width, box.Height), Is.EqualTo((309d, expected)));
                Assert.That((chain.Width, chain.Height), Is.EqualTo((311d, expected + 28)));
            });
        }

        [Test]
        public void Verify_that_a_title_over_two_lines_gets_a_higher_band()
        {
            var state = this.State("Seat TV - Moving-Map Service Activated", Location(0, 0), Region("region", Bounds(0, 0, 150, 40)));

            Assert.Multiple(() =>
            {
                Assert.That(Regions(state).Single().Position.Y, Is.EqualTo(37));
                Assert.That(state.Height, Is.EqualTo(78));
            });
        }

        [Test]
        public void Verify_that_the_title_band_has_what_the_persisted_heights_leave_over()
        {
            var state = this.State("Start Up", Bounds(0, 0, 65, 53), Region("region", Bounds(0, 0, 61, 23)));
            var region = Regions(state).Single();

            Assert.That((region.Position.Y, region.Height), Is.EqualTo((27d, 23d)), "the title takes one line, although it only just fits");
        }

        [Test]
        public void Verify_that_regions_are_stacked_in_their_persisted_order()
        {
            var state = this.State("Mission", Location(0, 0), Region("second", Bounds(0, 60, 100, 30)), Region("first", Bounds(0, 0, 100, 60)));
            var regions = Regions(state);

            Assert.Multiple(() =>
            {
                Assert.That(regions.Single(region => region.Identifier == "first").Position.Y, Is.EqualTo(27));
                Assert.That(regions.Single(region => region.Identifier == "second").Position.Y, Is.EqualTo(87));
                Assert.That(state.Height, Is.EqualTo(118));
                Assert.That(state.Children.Count(child => child.Style.Resolved.Shape == ShapeKind.Line), Is.EqualTo(2), "a rule above each region");
            });
        }

        [Test]
        public void Verify_that_a_functional_chain_has_a_centred_title_and_no_rule()
        {
            var chain = this.Stack(new Auriga.Model.Fa.FunctionalChainReference(), "Broadcast VOD Movie", Location(0, 0), Region("chain", Bounds(0, 0, 300, 200)));

            Assert.Multiple(() =>
            {
                Assert.That(chain.Label!.Position, Is.Null, "the location its title persists is not where it is drawn");
                Assert.That(chain.Label!.PinTop, Is.True);
                Assert.That(chain.Children.Where(child => child.Style.Resolved.Shape == ShapeKind.Line), Is.Empty);
                Assert.That(chain.Children.Single().Position.Y, Is.EqualTo(27), "the contents start below the title");
            });
        }

        [TestCase(true)]
        [TestCase(false)]
        public void Verify_that_the_hidden_title_of_the_activities_is_not_rendered(bool hidden)
        {
            var element = new SiriusDiagram.DNodeList { Id = "activities", Name = "Idle", Target = new Auriga.Model.Capellacommon.State() };
            if (hidden)
            {
                element.GraphicalFilters.Add(new SiriusDiagram.HideLabelFilter());
            }

            var activities = new Notation.Node { Id = "n-activities", Type = "3009", Element = element, LayoutConstraint = Bounds(0, 0, 100, 40) };
            var state = this.State("Idle", Location(0, 0), activities, Region("region", Bounds(0, 40, 100, 60)));
            var list = state.Children.Single(child => child.Identifier == "activities");

            Assert.Multiple(() =>
            {
                Assert.That(list.Label == null, Is.EqualTo(hidden));
                Assert.That(list.Children, Has.Count.EqualTo(hidden ? 0 : 1), "without a title there is no rule below it either");
                Assert.That(state.Label!.Text, Is.EqualTo("Idle"));
                Assert.That(Regions(state).Single().Position.Y, Is.EqualTo(67), "the region follows the activities");
            });
        }

        [Test]
        public void Verify_that_a_persisted_size_is_kept_without_its_shadow()
        {
            var sized = this.State("Idle", Bounds(0, 0, 204, 70), Region("region", Bounds(0, 0, 200, 40)));
            var cramped = this.State("Idle", Bounds(0, 0, 204, 50), Region("region", Bounds(0, 0, 200, 40)));
            var stretched = this.State("Idle", Bounds(0, 0, 204, 128), Region("region", Location(0, 0)));

            Assert.Multiple(() =>
            {
                Assert.That((sized.Width, sized.Height), Is.EqualTo((202d, 68d)));
                Assert.That(Regions(sized).Single().Height, Is.EqualTo(40), "a persisted region keeps its height");
                Assert.That((stretched.Width, stretched.Height), Is.EqualTo((202d, 126d)));
                Assert.That(Regions(cramped).Single().Height, Is.EqualTo(20), "a region that does not fit is cut off at the state's border");
                Assert.That(Regions(stretched).Single().Width, Is.EqualTo(200));
                Assert.That(Regions(stretched).Single().Height, Is.EqualTo(98), "a region without a height fills the state");
            });
        }

        private static List<Box> Regions(Box state)
        {
            return state.Children.Where(child => child.SemanticElement is Auriga.Model.Capellacommon.IRegion).ToList();
        }

        private static Notation.Bounds Bounds(int x, int y, int width, int height)
        {
            return new Notation.Bounds { X = x, Y = y, Width = width, Height = height };
        }

        private static Notation.Bounds Location(int x, int y)
        {
            return Bounds(x, y, -1, -1);
        }

        private static Notation.Node Region(string id, Notation.Bounds bounds)
        {
            var element = new SiriusDiagram.DNodeContainer { Id = id, Name = $"[{id}]", Target = new Auriga.Model.Capellacommon.Region() };
            return new Notation.Node { Id = $"n-{id}", Type = "3008", Element = element, LayoutConstraint = bounds };
        }

        private Box State(string name, Notation.Bounds bounds, params Notation.Node[] regions)
        {
            return this.Stack(new Auriga.Model.Capellacommon.State(), name, bounds, regions);
        }

        private Box Stack(object semanticElement, string name, Notation.Bounds bounds, params Notation.Node[] regions)
        {
            var element = new SiriusDiagram.DNodeContainer { Id = "state", Name = name, ChildrenPresentation = SiriusDiagram.ContainerLayout.VerticalStack, Target = semanticElement };
            var node = new Notation.Node { Id = "n-state", Type = "2002", Element = element, LayoutConstraint = bounds };
            var compartment = new Notation.Node { Id = "n-regions", Type = "7001" };

            foreach (var region in regions)
            {
                compartment.PersistedChildren.Add(region);
            }

            node.PersistedChildren.Add(new Notation.Node { Id = "n-title", Type = "5006", LayoutConstraint = new Notation.Location { X = 0, Y = 5 } });
            node.PersistedChildren.Add(compartment);

            return this.Build(new[] { node }).Boxes.Single();
        }

        private Diagram Build(Notation.INode[] nodes, params Notation.IEdge[] edges)
        {
            var notationDiagram = new Notation.Diagram { Id = "notation" };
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
    }
}
