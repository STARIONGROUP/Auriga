// ------------------------------------------------------------------------------------------------
// <copyright file="ExchangeLocationRulesTestFixture.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Tests.Rules.ComponentsA
{
    using System.Linq;

    using Auriga.Core;
    using Auriga.Model.Capellacore;
    using Auriga.Model.Cs;
    using Auriga.Model.Fa;
    using Auriga.Model.La;
    using Auriga.Model.Pa;

    using NUnit.Framework;

    /// <summary>
    /// Tests the checks on where a component exchange or a physical link is, of the category
    /// <c>design/well-formedness/components</c>.
    /// </summary>
    [TestFixture]
    public class ExchangeLocationRulesTestFixture : ComponentsATestFixture
    {
        private LogicalComponent system = null!;

        private LogicalComponent left = null!;

        private LogicalComponent right = null!;

        private LogicalComponent inner = null!;

        private LogicalComponent neighbour = null!;

        [SetUp]
        public void SetUp()
        {
            this.system = this.AddLogicalComponent("Logical System");
            this.AddLogicalPart(this.system);
            this.left = this.AddLogicalComponent(this.system, "Left");
            this.right = this.AddLogicalComponent(this.system, "Right");
            this.inner = this.AddLogicalComponent(this.left, "Inner");
            this.neighbour = this.AddLogicalComponent(this.left, "Neighbour");
        }

        [Test]
        [Breaks("DWF_DC_16")]
        public void Verify_that_an_exchange_from_inside_a_component_to_outside_it_breaks_DWF_DC_16()
        {
            var exchange = AddExchange(this.system, "Data", AddPort(this.inner, "Out"), AddPort(this.right, "In"));

            var results = RuleRunner.Run("DWF_DC_16", this.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { exchange }));
                Assert.That(results[0].Message, Is.EqualTo("Component Exchange 'Data' connects Part 'Inner' and Part 'Right', which are not side by side, without delegations up to an exchange between the components around them."));
                Assert.That(results[0].Severity, Is.EqualTo(Severity.Warning));
            });
        }

        [Test]
        [Meets("DWF_DC_16")]
        public void Verify_that_an_exchange_between_neighbours_or_one_covered_by_a_delegation_meets_DWF_DC_16()
        {
            var innerPort = AddPort(this.inner, "Out");
            var leftPort = AddPort(this.left, "Out");
            var rightPort = AddPort(this.right, "In");

            AddExchange(this.system, "Data", innerPort, rightPort);
            AddExchange(this.left, "Delegation", leftPort, innerPort).Kind = ComponentExchangeKind.DELEGATION;
            AddExchange(this.system, "Outer data", leftPort, rightPort);
            AddExchange(this.left, "Local", AddPort(this.inner, "Side"), AddPort(this.neighbour, "Side"));

            Assert.That(RuleRunner.Run("DWF_DC_16", this.Project), Is.Empty);
        }

        [Test]
        [Meets("DWF_DC_16")]
        public void Verify_that_a_project_that_reuses_its_components_meets_DWF_DC_16()
        {
            AddExchange(this.system, "Data", AddPort(this.inner, "Out"), AddPort(this.right, "In"));
            this.Project.KeyValuePairs.Add(new KeyValue { Id = "approach", Key = "projectApproach", Value = "ReusableComponents" });

            Assert.That(RuleRunner.Run("DWF_DC_16", this.Project), Is.Empty);
        }

        [Test]
        [Breaks("DWF_DC_18")]
        public void Verify_that_an_exchange_outside_the_component_where_its_ends_meet_breaks_DWF_DC_18()
        {
            var exchange = AddExchange(this.system, "Local", AddPort(this.inner, "Side"), AddPort(this.neighbour, "Side"));

            var results = RuleRunner.Run("DWF_DC_18", this.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { exchange }));
                Assert.That(results[0].Message, Is.EqualTo("Component Exchange 'Local' is not in Logical Component 'Left', where its source and its target meet."));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new IAurigaElement[] { this.left }));
            });
        }

        [Test]
        [Meets("DWF_DC_18")]
        public void Verify_that_an_exchange_in_the_component_where_its_ends_meet_meets_DWF_DC_18()
        {
            AddExchange(this.left, "Local", AddPort(this.inner, "Side"), AddPort(this.neighbour, "Side"));
            AddExchange(this.system, "Data", AddPort(this.left, "Out"), AddPort(this.right, "In"));
            AddExchange(this.system, "Deep data", AddPort(this.inner, "Out"), AddPort(this.right, "Deep in"));

            var withEnds = new ComponentExchange { Id = "ends", Name = "With ends" };
            withEnds.OwnedComponentExchangeEnds.Add(new ComponentExchangeEnd { Id = "end-1", Part = this.left.OwnedFeatures.OfType<IPart>().First() });
            withEnds.OwnedComponentExchangeEnds.Add(new ComponentExchangeEnd { Id = "end-2", Part = this.left.OwnedFeatures.OfType<IPart>().Last() });
            withEnds.Source = withEnds.OwnedComponentExchangeEnds[0];
            withEnds.Target = withEnds.OwnedComponentExchangeEnds[1];
            this.left.OwnedComponentExchanges.Add(withEnds);

            var loose = new ComponentExchange { Id = "loose", Name = "Loose" };
            this.LogicalComponents.OwnedComponentExchanges.Add(loose);

            Assert.That(RuleRunner.Run("DWF_DC_18", this.Project), Is.Empty);
        }

        [Test]
        [Breaks("DWF_DC_19")]
        public void Verify_that_a_physical_link_outside_the_component_where_its_ends_meet_breaks_DWF_DC_19()
        {
            var link = this.AddLinkInsideNode(out var node);
            this.PhysicalComponents.OwnedPhysicalLinks.Add(link);

            var results = RuleRunner.Run("DWF_DC_19", this.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { link }));
                Assert.That(results[0].Message, Is.EqualTo("Physical Link 'Cable' is not in Physical Component 'Rack', where its source and its target meet."));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new IAurigaElement[] { node }));
            });
        }

        [Test]
        [Meets("DWF_DC_19")]
        public void Verify_that_a_physical_link_in_the_component_where_its_ends_meet_meets_DWF_DC_19()
        {
            var link = this.AddLinkInsideNode(out var node);
            node.OwnedPhysicalLinks.Add(link);

            var loose = new PhysicalLink { Id = "loose", Name = "Loose" };
            this.PhysicalComponents.OwnedPhysicalLinks.Add(loose);

            Assert.That(RuleRunner.Run("DWF_DC_19", this.Project), Is.Empty);
        }

        /// <summary>
        /// Adds a node with two nodes in it, and makes a physical link between those two that is not yet in
        /// the model.
        /// </summary>
        /// <param name="node">the node that holds the two other nodes</param>
        /// <returns>the physical link</returns>
        private PhysicalLink AddLinkInsideNode(out PhysicalComponent node)
        {
            node = this.AddPhysicalComponent("Rack", PhysicalComponentNature.NODE);
            this.AddPhysicalPart(node);

            var link = new PhysicalLink { Id = "cable", Name = "Cable" };

            foreach (var name in new[] { "Server", "Switch" })
            {
                var port = new PhysicalPort { Id = $"port-{name}", Name = "Socket" };
                AddPhysicalComponent(node, name, PhysicalComponentNature.NODE).OwnedFeatures.Add(port);
                link.LinkEnds.Add(port);
            }

            return link;
        }

        /// <summary>
        /// Adds a component port to a component.
        /// </summary>
        /// <param name="component">the component</param>
        /// <param name="name">the name of the port</param>
        /// <returns>the component port</returns>
        private static ComponentPort AddPort(LogicalComponent component, string name)
        {
            var port = new ComponentPort { Id = $"port-{component.Id}-{name}", Name = name };
            component.OwnedFeatures.Add(port);

            return port;
        }

        /// <summary>
        /// Adds a component exchange between two component ports.
        /// </summary>
        /// <param name="owner">the component that holds the exchange</param>
        /// <param name="name">the name, which is the identifier as well</param>
        /// <param name="source">the port at the source</param>
        /// <param name="target">the port at the target</param>
        /// <returns>the component exchange</returns>
        private static ComponentExchange AddExchange(LogicalComponent owner, string name, ComponentPort source, ComponentPort target)
        {
            var exchange = new ComponentExchange { Id = name, Name = name, Kind = ComponentExchangeKind.FLOW, Source = source, Target = target };
            owner.OwnedComponentExchanges.Add(exchange);

            return exchange;
        }
    }
}
