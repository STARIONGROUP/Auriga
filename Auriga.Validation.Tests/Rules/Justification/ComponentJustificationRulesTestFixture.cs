// ------------------------------------------------------------------------------------------------
// <copyright file="ComponentJustificationRulesTestFixture.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Tests.Rules.Justification
{
    using System.Linq;

    using Auriga.Core;
    using Auriga.Model.Cs;
    using Auriga.Model.Epbs;
    using Auriga.Model.Information;
    using Auriga.Model.Oa;
    using Auriga.Model.Pa;

    using NUnit.Framework;

    /// <summary>
    /// Tests the checks of the categories under <c>transition/justification</c> that are about components,
    /// their ports, their interfaces and the physical artifacts. Each rule has a test with a model that
    /// breaks it, and one with a model the rule applies to and that meets it.
    /// </summary>
    [TestFixture]
    public class ComponentJustificationRulesTestFixture
    {
        private JustificationModel model = null!;

        [SetUp]
        public void SetUp()
        {
            this.model = new JustificationModel();
        }

        [Test]
        [Breaks("TJ_EPBS_03")]
        public void Verify_that_a_leaf_configuration_item_that_realizes_nothing_breaks_TJ_EPBS_03()
        {
            var item = this.AddItem("Box");

            var results = RuleRunner.Run("TJ_EPBS_03", this.model.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { item }));
                Assert.That(results[0].Message, Is.EqualTo("Configuration Item 'Box' does not realize a physical artifact."));
            });
        }

        [Test]
        [Meets("TJ_EPBS_03")]
        public void Verify_that_a_realizing_item_and_an_item_with_sub_items_meet_TJ_EPBS_03()
        {
            var parent = this.AddItem("Rack");
            var child = new ConfigurationItem { Id = "Box", Name = "Box" };
            parent.OwnedConfigurationItems.Add(child);
            child.OwnedPhysicalArtifactRealizations.Add(new PhysicalArtifactRealization { Id = "r", SourceElement = child, TargetElement = this.model.PhysicalSystem });

            Assert.That(RuleRunner.Run("TJ_EPBS_03", this.model.Project), Is.Empty);
        }

        [Test]
        [Breaks("TJ_G_01")]
        public void Verify_that_a_component_port_nothing_realizes_breaks_TJ_G_01()
        {
            var port = JustificationModel.AddPort(this.model.System, "Commands");

            var results = RuleRunner.Run("TJ_G_01", this.model.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { port }));
                Assert.That(results[0].Message, Is.EqualTo("Component Port 'Commands' is not realized by a component port."));
            });
        }

        [Test]
        [Meets("TJ_G_01")]
        public void Verify_that_a_realized_or_physical_component_port_meets_TJ_G_01()
        {
            var port = JustificationModel.AddPort(this.model.System, "Commands");
            var realizing = JustificationModel.AddPort(this.model.LogicalSystem, "Logical commands");
            realizing.OwnedPortRealizations.Add(new PortRealization { Id = "r1", SourceElement = realizing, TargetElement = port });
            var physical = JustificationModel.AddPort(this.model.PhysicalSystem, "Physical commands");
            physical.OwnedPortRealizations.Add(new PortRealization { Id = "r2", SourceElement = physical, TargetElement = realizing });

            Assert.That(RuleRunner.Run("TJ_G_01", this.model.Project), Is.Empty);
        }

        [Test]
        [Breaks("TJ_LA_06")]
        public void Verify_that_a_system_component_nothing_realizes_breaks_TJ_LA_06()
        {
            Assert.That(RuleRunner.Run("TJ_LA_06", this.model.Project).Select(result => result.Element), Is.EqualTo(new[] { this.model.System }));
        }

        [Test]
        [Meets("TJ_LA_06")]
        public void Verify_that_a_realized_system_component_meets_TJ_LA_06()
        {
            JustificationModel.Realize(this.model.LogicalSystem, this.model.System);

            Assert.That(RuleRunner.Run("TJ_LA_06", this.model.Project), Is.Empty);
        }

        [Test]
        [Breaks("TJ_PA_01")]
        public void Verify_that_a_leaf_logical_component_nothing_realizes_breaks_TJ_PA_01()
        {
            var leaf = this.model.AddLogicalComponent("Controller");

            var results = RuleRunner.Run("TJ_PA_01", this.model.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { leaf }));
                Assert.That(results[0].Message, Is.EqualTo("Logical Component 'Controller' is not realized by a physical component."));
            });
        }

        [Test]
        [Meets("TJ_PA_01")]
        public void Verify_that_a_realized_leaf_and_a_component_with_parts_meet_TJ_PA_01()
        {
            JustificationModel.Realize(this.model.AddPhysicalComponent("Board"), this.model.AddLogicalComponent("Controller"));

            Assert.That(RuleRunner.Run("TJ_PA_01", this.model.Project), Is.Empty);
        }

        [Test]
        [Breaks("TJ_PA_02")]
        public void Verify_that_a_logical_component_realized_twice_breaks_TJ_PA_02()
        {
            var controller = this.model.AddLogicalComponent("Controller");
            JustificationModel.Realize(this.model.AddPhysicalComponent("Board"), controller);
            JustificationModel.Realize(this.model.AddPhysicalComponent("Spare"), controller);

            var results = RuleRunner.Run("TJ_PA_02", this.model.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { controller }));
                Assert.That(results[0].Message, Is.EqualTo("Logical Component 'Controller' is realized by more than one physical component: Physical Component 'Board', Physical Component 'Spare'."));
            });
        }

        [Test]
        [Meets("TJ_PA_02")]
        public void Verify_that_a_logical_component_realized_once_meets_TJ_PA_02()
        {
            JustificationModel.Realize(this.model.AddPhysicalComponent("Board"), this.model.AddLogicalComponent("Controller"));

            Assert.That(RuleRunner.Run("TJ_PA_02", this.model.Project), Is.Empty);
        }

        [Test]
        [Breaks("TJ_PA_06")]
        public void Verify_that_a_logical_interface_the_realized_components_do_not_use_breaks_TJ_PA_06()
        {
            var board = this.model.AddPhysicalComponent("Board");
            JustificationModel.Realize(board, this.model.AddLogicalComponent("Controller"));

            var unused = this.model.AddLogicalInterface("Telemetry");
            board.OwnedInterfaceUses.Add(new InterfaceUse { Id = "use1", UsedInterface = unused });

            var usedByAnother = this.model.AddLogicalInterface("Commands");
            JustificationModel.AddPort(board, "port").ProvidedInterfaces.Add(usedByAnother);
            this.model.AddLogicalComponent("Other").OwnedInterfaceUses.Add(new InterfaceUse { Id = "use2", UsedInterface = usedByAnother });

            var results = RuleRunner.Run("TJ_PA_06", this.model.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { board }));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new[] { unused, usedByAnother }));
                Assert.That(
                    results[0].Message,
                    Is.EqualTo("Physical Component 'Board' uses, implements, provides or requires Interface 'Telemetry', Interface 'Commands' of the logical architecture, which none of the logical components it realizes does."));
            });
        }

        [Test]
        [Meets("TJ_PA_06")]
        public void Verify_that_interfaces_of_the_realized_components_and_of_the_physical_level_meet_TJ_PA_06()
        {
            var board = this.model.AddPhysicalComponent("Board");
            var controller = this.model.AddLogicalComponent("Controller");
            JustificationModel.Realize(board, controller);

            var used = this.model.AddLogicalInterface("Telemetry");
            board.OwnedInterfaceUses.Add(new InterfaceUse { Id = "use1", UsedInterface = used });
            controller.OwnedInterfaceImplementations.Add(new InterfaceImplementation { Id = "implementation", ImplementedInterface = used });

            var required = this.model.AddLogicalInterface("Commands");
            board.OwnedInterfaceImplementations.Add(new InterfaceImplementation { Id = "implementation2", ImplementedInterface = required });
            JustificationModel.AddPort(controller, "port").RequiredInterfaces.Add(required);

            board.OwnedInterfaceUses.Add(new InterfaceUse { Id = "use2", UsedInterface = this.model.AddPhysicalInterface("Bus") });

            // a component that realizes nothing is not checked
            this.model.AddPhysicalComponent("Loose").OwnedInterfaceUses.Add(new InterfaceUse { Id = "use3", UsedInterface = this.model.AddLogicalInterface("Unused") });

            Assert.That(RuleRunner.Run("TJ_PA_06", this.model.Project), Is.Empty);
        }

        [Test]
        public void Verify_that_TJ_PA_06_reports_nothing_when_interfaces_are_carried_over_with_the_components()
        {
            var board = this.model.AddPhysicalComponent("Board");
            JustificationModel.Realize(board, this.model.AddLogicalComponent("Controller"));
            board.OwnedInterfaceUses.Add(new InterfaceUse { Id = "use1", UsedInterface = this.model.AddLogicalInterface("Telemetry") });

            Assert.That(RuleRunner.Run("TJ_PA_06", this.model.Project, new ValidationSettings { TransitionInterfacesWithComponents = true }), Is.Empty);
        }

        [Test]
        [Breaks("TJ_PA_07")]
        public void Verify_that_an_interface_of_another_level_breaks_TJ_PA_07()
        {
            var board = this.model.AddPhysicalComponent("Board");
            var foreign = this.model.AddLogicalInterface("Telemetry");
            JustificationModel.AddPort(board, "port").RequiredInterfaces.Add(foreign);

            var results = RuleRunner.Run("TJ_PA_07", this.model.Project, new ValidationSettings { TransitionInterfacesWithComponents = true });

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { board }));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new[] { foreign }));
                Assert.That(RuleRunner.Run("TJ_PA_07", this.model.Project), Is.Empty, "the rule is silent with the default setting");
            });
        }

        [Test]
        [Meets("TJ_PA_07")]
        public void Verify_that_an_interface_of_the_physical_architecture_meets_TJ_PA_07()
        {
            this.model.AddPhysicalComponent("Board").OwnedInterfaceUses.Add(new InterfaceUse { Id = "use", UsedInterface = this.model.AddPhysicalInterface("Bus") });

            Assert.That(RuleRunner.Run("TJ_PA_07", this.model.Project, new ValidationSettings { TransitionInterfacesWithComponents = true }), Is.Empty);
        }

        [Test]
        [Breaks("TJ_PA_09")]
        public void Verify_that_artifacts_in_a_physical_component_that_no_item_realizes_break_TJ_PA_09()
        {
            var board = this.model.AddPhysicalComponent("Board");
            var port = new PhysicalPort { Id = "socket", Name = "Socket" };
            board.OwnedFeatures.Add(port);
            var link = new PhysicalLink { Id = "cable", Name = "Cable" };
            board.OwnedPhysicalLinks.Add(link);

            var results = RuleRunner.Run("TJ_PA_09", this.model.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EquivalentTo(new IAurigaElement[] { board, port, link }));
                Assert.That(results.Select(result => result.Message), Does.Contain("Physical Link 'Cable' is not realized by a configuration item."));
            });
        }

        [Test]
        [Meets("TJ_PA_09")]
        public void Verify_that_a_realized_artifact_meets_TJ_PA_09()
        {
            var board = this.model.AddPhysicalComponent("Board");
            var item = this.AddItem("Box");
            item.OwnedPhysicalArtifactRealizations.Add(new PhysicalArtifactRealization { Id = "r", SourceElement = item, TargetElement = board });

            Assert.That(RuleRunner.Run("TJ_PA_09", this.model.Project), Is.Empty);
        }

        [Test]
        [Breaks("TJ_PA_10")]
        public void Verify_that_a_physical_actor_that_realizes_nothing_breaks_TJ_PA_10()
        {
            var actor = this.model.AddPhysicalComponent("Operator", true);

            var results = RuleRunner.Run("TJ_PA_10", this.model.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { actor }));
                Assert.That(results[0].Message, Is.EqualTo("Physical Component 'Operator' is an actor and does not realize a logical actor."));
            });
        }

        [Test]
        [Meets("TJ_PA_10")]
        public void Verify_that_a_physical_actor_that_realizes_a_logical_component_meets_TJ_PA_10()
        {
            JustificationModel.Realize(this.model.AddPhysicalComponent("Operator", true), this.model.AddLogicalComponent("Operator"));
            this.model.AddPhysicalComponent("Board");

            Assert.That(RuleRunner.Run("TJ_PA_10", this.model.Project), Is.Empty);
        }

        [Test]
        [Breaks("TJ_PA_11")]
        public void Verify_that_a_logical_interface_no_physical_interface_realizes_breaks_TJ_PA_11()
        {
            var element = this.model.AddLogicalInterface("Telemetry");
            var other = this.model.AddLogicalInterface("Other");
            other.OwnedInterfaceAllocations.Add(new LogicalInterfaceRealization { Id = "allocation", SourceElement = other, TargetElement = element });

            var results = RuleRunner.Run("TJ_PA_11", this.model.Project, new ValidationSettings { TransitionInterfacesWithComponents = true });

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { element, other }));
                Assert.That(results[0].Message, Is.EqualTo("Interface 'Telemetry' is not realized by an interface of the physical architecture."));
                Assert.That(RuleRunner.Run("TJ_PA_11", this.model.Project), Is.Empty, "the rule is silent with the default setting");
            });
        }

        [Test]
        [Meets("TJ_PA_11")]
        public void Verify_that_a_logical_interface_a_physical_interface_realizes_meets_TJ_PA_11()
        {
            var element = this.model.AddLogicalInterface("Telemetry");
            var physical = this.model.AddPhysicalInterface("Telemetry bus");
            physical.OwnedInterfaceAllocations.Add(new LogicalInterfaceRealization { Id = "allocation", SourceElement = physical, TargetElement = element });

            Assert.That(RuleRunner.Run("TJ_PA_11", this.model.Project, new ValidationSettings { TransitionInterfacesWithComponents = true }), Is.Empty);
        }

        [Test]
        [Breaks("TJ_SA_02")]
        public void Verify_that_a_system_actor_that_realizes_no_entity_breaks_TJ_SA_02()
        {
            var actor = this.model.AddSystemActor("Operator");

            var results = RuleRunner.Run("TJ_SA_02", this.model.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { actor }));
                Assert.That(results[0].Message, Is.EqualTo("System Component 'Operator' does not realize an entity."));
            });
        }

        [Test]
        [Meets("TJ_SA_02")]
        public void Verify_that_a_system_actor_that_realizes_an_entity_meets_TJ_SA_02()
        {
            JustificationModel.Realize(this.model.AddSystemActor("Operator"), this.AddEntity("Operator"));

            Assert.That(RuleRunner.Run("TJ_SA_02", this.model.Project), Is.Empty);
        }

        [Test]
        [Breaks("TJ_SA_03")]
        public void Verify_that_an_entity_nothing_realizes_breaks_TJ_SA_03()
        {
            var entity = this.AddEntity("Operator");

            Assert.That(RuleRunner.Run("TJ_SA_03", this.model.Project).Select(result => result.Element), Is.EqualTo(new[] { entity }));
        }

        [Test]
        [Meets("TJ_SA_03")]
        public void Verify_that_a_realized_entity_meets_TJ_SA_03()
        {
            JustificationModel.Realize(this.model.AddSystemActor("Operator"), this.AddEntity("Operator"));

            Assert.That(RuleRunner.Run("TJ_SA_03", this.model.Project), Is.Empty);
        }

        /// <summary>
        /// Adds a configuration item to the product breakdown.
        /// </summary>
        /// <param name="name">the name, which is the identifier as well</param>
        /// <returns>the configuration item</returns>
        private ConfigurationItem AddItem(string name)
        {
            var item = new ConfigurationItem { Id = name, Name = name };
            this.model.Items.OwnedConfigurationItems.Add(item);

            return item;
        }

        /// <summary>
        /// Adds an entity to the operational analysis.
        /// </summary>
        /// <param name="name">the name</param>
        /// <returns>the entity</returns>
        private Entity AddEntity(string name)
        {
            var entity = new Entity { Id = "entity-" + name, Name = name };
            this.model.Entities.OwnedEntities.Add(entity);

            return entity;
        }
    }
}
