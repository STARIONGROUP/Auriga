// ------------------------------------------------------------------------------------------------
// <copyright file="PhysicalNatureRulesTestFixture.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Tests.Rules.ComponentsB
{
    using System.Linq;

    using Auriga.Core;
    using Auriga.Model.Cs;
    using Auriga.Model.Fa;
    using Auriga.Model.Pa;

    using NUnit.Framework;

    /// <summary>
    /// Tests the checks on what the nature of a physical component allows, of the category
    /// <c>design/well-formedness/components</c>.
    /// </summary>
    [TestFixture]
    public class PhysicalNatureRulesTestFixture : ComponentsBTestFixture
    {
        /// <summary>
        /// The root physical component.
        /// </summary>
        private PhysicalComponent system = null!;

        [SetUp]
        public void SetUp()
        {
            this.system = this.AddPhysicalComponent("System", null);
        }

        [Test]
        [Breaks("DWF_DC_26")]
        public void Verify_that_a_root_physical_component_with_a_physical_port_breaks_DWF_DC_26()
        {
            var port = AddPhysicalPort(this.system, "Plug");

            var results = RuleRunner.Run("DWF_DC_26", this.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.system }));
                Assert.That(results[0].Message, Is.EqualTo("Physical Component 'System' is the root physical component and has a physical port."));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new IAurigaElement[] { port }));
            });
        }

        [Test]
        [Meets("DWF_DC_26")]
        public void Verify_that_physical_ports_on_other_components_meet_DWF_DC_26()
        {
            AddPort(this.system, "Service");
            AddPhysicalPort(AddPhysicalComponent(this.system, "Board", PhysicalComponentNature.NODE), "Plug");
            AddPhysicalPort(this.AddPhysicalComponent("Other", PhysicalComponentNature.NODE), "Socket");

            Assert.That(RuleRunner.Run("DWF_DC_26", this.Project), Is.Empty);
        }

        [Test]
        [Breaks("DWF_DC_30")]
        public void Verify_that_a_physical_port_on_a_behaviour_component_breaks_DWF_DC_30()
        {
            var software = AddPhysicalComponent(this.system, "Software", PhysicalComponentNature.BEHAVIOR);
            var port = AddPhysicalPort(software, "Plug");

            var results = RuleRunner.Run("DWF_DC_30", this.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { port }));
                Assert.That(results[0].Message, Is.EqualTo("Physical Port 'Plug' is on Physical Component 'Software', a behaviour component: a physical port belongs on a node."));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new IAurigaElement[] { software }));
            });
        }

        [Test]
        [Meets("DWF_DC_30")]
        public void Verify_that_physical_ports_on_other_components_meet_DWF_DC_30()
        {
            AddPhysicalPort(AddPhysicalComponent(this.system, "Board", PhysicalComponentNature.NODE), "Plug");
            AddPhysicalPort(this.system, "Socket");
            AddPhysicalPort(this.AddLogicalComponent("Logical"), "Odd");

            Assert.That(RuleRunner.Run("DWF_DC_30", this.Project), Is.Empty);
        }

        [Test]
        [Breaks("DWF_DC_31")]
        public void Verify_that_a_component_port_on_a_node_breaks_DWF_DC_31()
        {
            var board = AddPhysicalComponent(this.system, "Board", PhysicalComponentNature.NODE);
            var port = AddPort(board, "Service");

            var results = RuleRunner.Run("DWF_DC_31", this.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { port }));
                Assert.That(results[0].Message, Is.EqualTo("Component Port 'Service' is on Physical Component 'Board', a node: a component port belongs on a behaviour component."));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new IAurigaElement[] { board }));
            });
        }

        [Test]
        [Meets("DWF_DC_31")]
        public void Verify_that_component_ports_on_behaviour_components_and_actors_meet_DWF_DC_31()
        {
            AddPort(AddPhysicalComponent(this.system, "Software", PhysicalComponentNature.BEHAVIOR), "Service");
            AddPort(this.AddPhysicalComponent("Ground Station", PhysicalComponentNature.NODE, actor: true), "Link");
            AddPort(this.system, "Outside");

            Assert.That(RuleRunner.Run("DWF_DC_31", this.Project), Is.Empty);
        }

        [Test]
        [Breaks("DWF_DC_32")]
        public void Verify_that_a_component_exchange_between_nodes_breaks_DWF_DC_32_for_each_end()
        {
            var first = AddPhysicalComponent(this.system, "Board", PhysicalComponentNature.NODE);
            var second = AddPhysicalComponent(this.system, "Rack", PhysicalComponentNature.NODE);
            var exchange = AddExchange(this.PhysicalComponents, "Data", ComponentExchangeKind.FLOW, AddPort(first, "Out"), PartOf(second));

            var results = RuleRunner.Run("DWF_DC_32", this.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { exchange, exchange }));
                Assert.That(results[0].Message, Is.EqualTo("Component Exchange 'Data' leaves Physical Component 'Board', a node: a component exchange connects behaviour components."));
                Assert.That(results[1].Message, Is.EqualTo("Component Exchange 'Data' arrives at Physical Component 'Rack', a node: a component exchange connects behaviour components."));
                Assert.That(results[1].RelatedElements, Is.EqualTo(new IAurigaElement[] { second }));
            });
        }

        [Test]
        [Meets("DWF_DC_32")]
        public void Verify_that_component_exchanges_between_behaviour_components_and_actors_meet_DWF_DC_32()
        {
            var software = AddPhysicalComponent(this.system, "Software", PhysicalComponentNature.BEHAVIOR);
            var station = this.AddPhysicalComponent("Ground Station", PhysicalComponentNature.NODE, actor: true);
            AddExchange(this.PhysicalComponents, "Data", ComponentExchangeKind.FLOW, AddPort(software, "Out"), AddPort(station, "In"));
            AddExchange(this.PhysicalComponents, "Loose", ComponentExchangeKind.FLOW, null, null);

            Assert.That(RuleRunner.Run("DWF_DC_32", this.Project), Is.Empty);
        }

        [Test]
        [Breaks("DWF_DC_34")]
        public void Verify_that_a_physical_component_without_a_nature_breaks_DWF_DC_34()
        {
            var inside = AddPhysicalComponent(this.system, "Thing", PhysicalComponentNature.UNSET);
            var actor = this.AddPhysicalComponent("User", null, actor: true);

            var results = RuleRunner.Run("DWF_DC_34", this.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EquivalentTo(new[] { inside, actor }));
                Assert.That(results.Select(result => result.Message), Does.Contain("Physical Component 'Thing' has no nature: it is neither a node nor a behaviour component."));
                Assert.That(results[0].Severity, Is.EqualTo(Severity.Warning));
            });
        }

        [Test]
        [Meets("DWF_DC_34")]
        public void Verify_that_the_root_and_components_with_a_nature_meet_DWF_DC_34()
        {
            AddPhysicalComponent(this.system, "Board", PhysicalComponentNature.NODE);
            AddPhysicalComponent(this.system, "Software", PhysicalComponentNature.BEHAVIOR);

            Assert.That(RuleRunner.Run("DWF_DC_34", this.Project), Is.Empty);
        }

        [Test]
        [Meets("DWF_DC_34")]
        public void Verify_that_DWF_DC_34_and_DWF_DC_39_report_nothing_outside_a_system_engineering()
        {
            var loose = new PhysicalComponent { Id = "Loose", Name = "Loose" };

            Assert.Multiple(() =>
            {
                Assert.That(RuleRunner.Run("DWF_DC_34", loose), Is.Empty);
                Assert.That(RuleRunner.Run("DWF_DC_39", loose), Is.Empty);
            });
        }

        [Test]
        [Breaks("DWF_DC_39")]
        public void Verify_that_a_root_physical_component_with_a_nature_breaks_DWF_DC_39()
        {
            this.system.Nature = PhysicalComponentNature.NODE;

            var results = RuleRunner.Run("DWF_DC_39", this.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.system }));
                Assert.That(results[0].Message, Is.EqualTo("Physical Component 'System' is the root physical component and has a nature: it is neither a node nor a behaviour component."));
            });
        }

        [Test]
        [Meets("DWF_DC_39")]
        public void Verify_that_a_root_physical_component_without_a_nature_meets_DWF_DC_39()
        {
            AddPhysicalComponent(this.system, "Board", PhysicalComponentNature.NODE);
            this.AddPhysicalComponent("Second", PhysicalComponentNature.BEHAVIOR);

            Assert.That(RuleRunner.Run("DWF_DC_39", this.Project), Is.Empty);
        }

        [Test]
        [Breaks("DWF_DC_44")]
        public void Verify_that_a_component_deployed_on_the_component_that_contains_it_breaks_DWF_DC_44()
        {
            var board = AddPhysicalComponent(this.system, "Board", PhysicalComponentNature.NODE);
            var software = AddPhysicalComponent(board, "Software", PhysicalComponentNature.BEHAVIOR);
            Deploy(PartOf(board), PartOf(software));

            var results = RuleRunner.Run("DWF_DC_44", this.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { software }));
                Assert.That(results[0].Message, Is.EqualTo("Physical Component 'Software' is both contained in and deployed on Physical Component 'Board'."));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new IAurigaElement[] { board }));
            });
        }

        [Test]
        [Meets("DWF_DC_44")]
        public void Verify_that_components_that_are_contained_or_deployed_meet_DWF_DC_44()
        {
            var board = AddPhysicalComponent(this.system, "Board", PhysicalComponentNature.NODE);
            AddPhysicalComponent(board, "Chip", PhysicalComponentNature.NODE);
            var software = AddPhysicalComponent(this.system, "Software", PhysicalComponentNature.BEHAVIOR);
            Deploy(PartOf(board), PartOf(software));
            var actor = AddPhysicalComponent(board, "Guest", PhysicalComponentNature.BEHAVIOR, actor: true);
            Deploy(PartOf(board), PartOf(actor));
            var thing = AddPhysicalComponent(board, "Thing", null);
            Deploy(PartOf(board), PartOf(thing));

            Assert.That(RuleRunner.Run("DWF_DC_44", this.Project), Is.Empty);
        }

        /// <summary>
        /// Adds a physical port to a component.
        /// </summary>
        /// <param name="component">the component</param>
        /// <param name="name">the name, which is the identifier as well</param>
        /// <returns>the port</returns>
        private static PhysicalPort AddPhysicalPort(IComponent component, string name)
        {
            var port = new PhysicalPort { Id = name, Name = name };
            component.OwnedFeatures.Add(port);

            return port;
        }
    }
}
