// ------------------------------------------------------------------------------------------------
// <copyright file="ScenariosRulesTestFixture.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Tests.Rules.Scenarios
{
    using System.Linq;

    using Auriga.Model.Capellacommon;
    using Auriga.Model.Cs;
    using Auriga.Model.Interaction;
    using Auriga.Model.La;
    using Auriga.Model.Oa;

    using NUnit.Framework;

    /// <summary>
    /// Tests the checks of the category <c>design/well-formedness/scenarios</c> on scenarios, instance
    /// roles, interaction uses and state fragments. Each rule has a test with a model that breaks it, and
    /// one with a model the rule applies to and that meets it.
    /// </summary>
    [TestFixture]
    public class ScenariosRulesTestFixture
    {
        private ScenarioModel model = null!;

        [SetUp]
        public void SetUp()
        {
            this.model = new ScenarioModel(ScenarioKind.DATA_FLOW);
        }

        [Test]
        [Breaks("DWF_DS_01")]
        public void Verify_that_an_interaction_use_without_a_scenario_breaks_DWF_DS_01()
        {
            var use = this.AddInteractionUse(null);

            var results = RuleRunner.Run("DWF_DS_01", this.model.Architecture);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { use }));
                Assert.That(results[0].Message, Is.EqualTo("Interaction Use 'Reuse' does not refer to a scenario."));
                Assert.That(results[0].Severity, Is.EqualTo(Severity.Warning));
            });
        }

        [Test]
        [Meets("DWF_DS_01")]
        public void Verify_that_an_interaction_use_with_a_scenario_meets_DWF_DS_01()
        {
            this.AddInteractionUse(this.AddScenario("Other", ScenarioKind.DATA_FLOW));

            Assert.That(RuleRunner.Run("DWF_DS_01", this.model.Architecture), Is.Empty);
        }

        [Test]
        [Breaks("DWF_DS_02")]
        public void Verify_that_an_instance_role_for_nothing_or_for_an_instance_without_a_type_breaks_DWF_DS_02()
        {
            var nobody = this.model.AddRole(null);
            var untyped = this.model.AddRole(new Part { Id = "untyped", Name = "Loose" });

            var results = RuleRunner.Run("DWF_DS_02", this.model.Architecture);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { nobody, untyped }));
                Assert.That(results[0].Message, Is.EqualTo("Instance Role 'Nobody' stands for nothing."));
                Assert.That(results[1].Message, Is.EqualTo("Instance Role 'Loose' stands for Part 'Loose', which has no type."));
            });
        }

        [Test]
        [Breaks("DWF_DS_02")]
        public void Verify_that_a_part_in_a_functional_scenario_breaks_DWF_DS_02()
        {
            this.model.Scenario.Kind = ScenarioKind.FUNCTIONAL;
            this.model.AddRole(this.model.SenderFunction);

            var results = RuleRunner.Run("DWF_DS_02", this.model.Architecture);

            Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.model.SenderRole, this.model.ReceiverRole }));
        }

        [Test]
        [Meets("DWF_DS_02")]
        public void Verify_that_typed_parts_in_a_data_flow_scenario_and_untyped_ones_in_an_interaction_scenario_meet_DWF_DS_02()
        {
            var interaction = this.AddScenario("Talk", ScenarioKind.INTERACTION);
            this.model.AddRole(new Part { Id = "untyped", Name = "Loose" }, interaction);

            Assert.That(RuleRunner.Run("DWF_DS_02", this.model.Architecture), Is.Empty);
        }

        [Test]
        [Breaks("DWF_DS_10")]
        public void Verify_that_a_scenario_without_a_kind_or_with_a_kind_of_another_level_breaks_DWF_DS_10()
        {
            var unset = this.AddScenario("Unset", ScenarioKind.UNSET);
            var interaction = this.AddScenario("Talk", ScenarioKind.INTERACTION);

            var results = RuleRunner.Run("DWF_DS_10", this.model.Architecture);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { unset, interaction }));
                Assert.That(results[0].Message, Is.EqualTo("Scenario 'Unset' has no kind."));
                Assert.That(results[1].Message, Is.EqualTo("Scenario 'Talk' has the kind INTERACTION, which is not allowed in Logical Architecture 'Logical Architecture'."));
            });
        }

        [Test]
        [Breaks("DWF_DS_10")]
        public void Verify_that_a_data_flow_scenario_in_the_operational_analysis_breaks_DWF_DS_10()
        {
            var operational = AddOperationalAnalysis(out var interaction, out var dataFlow);

            Assert.That(RuleRunner.Run("DWF_DS_10", operational).Select(result => result.Element), Is.EqualTo(new[] { dataFlow }), "not " + interaction.Name);
        }

        [Test]
        [Meets("DWF_DS_10")]
        public void Verify_that_data_flow_interface_and_functional_scenarios_in_the_logical_architecture_meet_DWF_DS_10()
        {
            this.AddScenario("Interface", ScenarioKind.INTERFACE);
            this.AddScenario("Functional", ScenarioKind.FUNCTIONAL);

            Assert.That(RuleRunner.Run("DWF_DS_10", this.model.Architecture), Is.Empty);
        }

        [Test]
        [Breaks("DWF_DS_11")]
        public void Verify_that_an_execution_that_finishes_before_it_starts_breaks_DWF_DS_11()
        {
            var early = this.model.AddExecutionEnd(this.model.ReceiverRole);
            var message = this.model.AddMessage("Go", MessageKind.ASYNCHRONOUS_CALL, null);
            var execution = this.model.AddExecution(message.ReceivingEnd, early);

            var results = RuleRunner.Run("DWF_DS_11", this.model.Architecture);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.model.Scenario }));
                Assert.That(results[0].Message, Is.EqualTo("Scenario 'Start' has a time lapse that finishes before it starts, at Sequence Message 'Go'."));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new Auriga.Core.IAurigaElement[] { message, execution }));
            });
        }

        [Test]
        [Meets("DWF_DS_11")]
        public void Verify_that_an_execution_that_starts_before_it_finishes_meets_DWF_DS_11()
        {
            var message = this.model.AddMessage("Go", MessageKind.ASYNCHRONOUS_CALL, null);
            this.model.AddExecution(message.ReceivingEnd, this.model.AddExecutionEnd(this.model.ReceiverRole));

            // an execution without a finish is not looked at
            this.model.AddExecution(message.ReceivingEnd, null!);

            Assert.That(RuleRunner.Run("DWF_DS_11", this.model.Architecture), Is.Empty);
        }

        [Test]
        [Breaks("DWF_DS_16")]
        public void Verify_that_a_decomposed_component_in_a_scenario_of_its_parent_without_a_refining_scenario_breaks_DWF_DS_16()
        {
            var child = this.AddDecomposedChild(out _);

            var results = RuleRunner.Run("DWF_DS_16", this.model.Architecture);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { child }));
                Assert.That(results[0].Message, Is.EqualTo("Logical Component 'Child' is in a scenario of Capability Realization Pkg 'Parent capabilities', but none of its own scenarios refines a scenario of that package."));
            });
        }

        [Test]
        [Meets("DWF_DS_16")]
        public void Verify_that_a_decomposed_component_with_a_refining_scenario_meets_DWF_DS_16()
        {
            var child = this.AddDecomposedChild(out var upper);
            var own = new Scenario { Id = "own", Name = "Own", Kind = ScenarioKind.DATA_FLOW };
            var capability = new CapabilityRealization { Id = "ownCapability" };
            var package = new CapabilityRealizationPkg { Id = "ownCapabilities" };

            capability.OwnedScenarios.Add(own);
            package.OwnedCapabilityRealizations.Add(capability);
            child.OwnedAbstractCapabilityPkg = package;
            this.model.Refine(own, upper);

            Assert.That(RuleRunner.Run("DWF_DS_16", this.model.Architecture), Is.Empty);
        }

        [Test]
        [Breaks("DWF_DS_20")]
        public void Verify_that_a_state_fragment_with_a_function_of_another_component_breaks_DWF_DS_20()
        {
            this.model.Allocate(this.model.Receiver, this.model.ReceiverFunction);
            var fragment = this.model.AddStateFragment(this.model.SenderRole, this.model.ReceiverFunction, null);

            var results = RuleRunner.Run("DWF_DS_20", this.model.Architecture);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { fragment }));
                Assert.That(results[0].Message, Is.EqualTo("A state fragment of Scenario 'Start' shows Logical Function 'Answer', which is not allocated to Logical Component 'Sender' or to a component inside it."));
            });
        }

        [Test]
        [Meets("DWF_DS_20")]
        public void Verify_that_a_state_fragment_with_a_function_of_its_component_or_with_all_leaves_allocated_meets_DWF_DS_20()
        {
            this.model.Allocate(this.model.Sender, this.model.SenderFunction);
            this.model.Allocate(this.model.Sender, this.model.ReceiverFunction);
            this.model.AddStateFragment(this.model.SenderRole, this.model.SenderFunction, null);
            this.model.AddStateFragment(this.model.SenderRole, this.model.RootFunction, null);

            Assert.That(RuleRunner.Run("DWF_DS_20", this.model.Architecture), Is.Empty);
        }

        [Test]
        [Breaks("DWF_DS_21")]
        public void Verify_that_a_state_fragment_with_a_state_of_another_component_breaks_DWF_DS_21()
        {
            var state = AddState(this.model.Receiver);
            var fragment = this.model.AddStateFragment(this.model.SenderRole, null, state);

            var results = RuleRunner.Run("DWF_DS_21", this.model.Architecture);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { fragment }));
                Assert.That(results[0].Message, Is.EqualTo("A state fragment of Scenario 'Start' shows State 'Busy', which is not in a state machine of Logical Component 'Sender'."));
            });
        }

        [Test]
        [Meets("DWF_DS_21")]
        public void Verify_that_a_state_fragment_with_a_state_of_its_component_meets_DWF_DS_21()
        {
            this.model.AddStateFragment(this.model.SenderRole, null, AddState(this.model.Sender));

            Assert.That(RuleRunner.Run("DWF_DS_21", this.model.Architecture), Is.Empty);
        }

        [Test]
        [Breaks("DWF_DS_22")]
        public void Verify_that_a_state_fragment_on_a_function_that_is_not_available_in_its_state_breaks_DWF_DS_22()
        {
            var state = AddState(this.model.Sender);
            var fragment = this.model.AddStateFragment(this.model.AddRole(this.model.SenderFunction), null, state);

            var results = RuleRunner.Run("DWF_DS_22", this.model.Architecture);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { fragment }));
                Assert.That(results[0].Message, Is.EqualTo("A state fragment of Scenario 'Start' shows State 'Busy', in which Logical Function 'Ask' is not available."));
            });
        }

        [Test]
        [Meets("DWF_DS_22")]
        public void Verify_that_a_state_fragment_on_a_function_that_is_available_in_its_state_meets_DWF_DS_22()
        {
            var state = AddState(this.model.Sender);
            this.model.SenderFunction.AvailableInStates.Add(state);
            this.model.AddStateFragment(this.model.AddRole(this.model.SenderFunction), null, state);

            Assert.That(RuleRunner.Run("DWF_DS_22", this.model.Architecture), Is.Empty);
        }

        [Test]
        [Breaks("DWF_DS_23")]
        public void Verify_that_an_interaction_use_of_a_scenario_of_another_kind_or_of_its_own_scenario_breaks_DWF_DS_23()
        {
            var other = this.AddInteractionUse(this.AddScenario("Interface", ScenarioKind.INTERFACE));
            var self = this.AddInteractionUse(this.model.Scenario);

            var results = RuleRunner.Run("DWF_DS_23", this.model.Architecture);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { other, self }));
                Assert.That(results[0].Message, Is.EqualTo("Interaction Use 'Reuse' in Scenario 'Start' refers to Scenario 'Interface', which is not another scenario of the same kind in Logical Architecture 'Logical Architecture'."));
            });
        }

        [Test]
        [Meets("DWF_DS_23")]
        public void Verify_that_an_interaction_use_of_another_scenario_of_the_same_kind_meets_DWF_DS_23()
        {
            this.AddInteractionUse(this.AddScenario("Other", ScenarioKind.DATA_FLOW));

            Assert.That(RuleRunner.Run("DWF_DS_23", this.model.Architecture), Is.Empty);
        }

        [Test]
        [Breaks("DWF_DS_24")]
        public void Verify_that_an_instance_role_with_another_name_than_its_instance_breaks_DWF_DS_24()
        {
            this.model.SenderRole.Name = "Somebody";

            var results = RuleRunner.Run("DWF_DS_24", this.model.Architecture);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.model.SenderRole }));
                Assert.That(results[0].Message, Is.EqualTo("Instance Role 'Somebody' does not have the name of Part 'Sender', the instance it stands for."));
            });
        }

        [Test]
        [Meets("DWF_DS_24")]
        public void Verify_that_instance_roles_with_the_name_of_their_instance_or_that_share_an_instance_meet_DWF_DS_24()
        {
            this.model.AddRole(this.model.ReceiverPart).Name = "Receiver 1";
            this.model.ReceiverRole.Name = "Receiver 2";

            Assert.That(RuleRunner.Run("DWF_DS_24", this.model.Architecture), Is.Empty);
        }

        [Test]
        [Meets("DWF_DS_24")]
        public void Verify_that_nothing_is_reported_for_DWF_DS_24_when_an_instance_role_stands_for_nothing()
        {
            this.model.SenderRole.Name = "Somebody";
            this.model.AddRole(null);

            Assert.That(RuleRunner.Run("DWF_DS_24", this.model.Architecture), Is.Empty);
        }

        /// <summary>
        /// Makes an operational analysis with an interaction scenario and a data flow scenario.
        /// </summary>
        /// <param name="interaction">the interaction scenario</param>
        /// <param name="dataFlow">the data flow scenario</param>
        /// <returns>the operational analysis</returns>
        private static OperationalAnalysis AddOperationalAnalysis(out Scenario interaction, out Scenario dataFlow)
        {
            interaction = new Scenario { Id = "interaction", Name = "Talk", Kind = ScenarioKind.INTERACTION };
            dataFlow = new Scenario { Id = "dataFlow", Name = "Flow", Kind = ScenarioKind.DATA_FLOW };

            var capability = new OperationalCapability { Id = "operationalCapability" };
            capability.OwnedScenarios.Add(interaction);
            capability.OwnedScenarios.Add(dataFlow);

            var capabilities = new OperationalCapabilityPkg { Id = "operationalCapabilities" };
            capabilities.OwnedOperationalCapabilities.Add(capability);

            return new OperationalAnalysis { Id = "operational", Name = "Operational Analysis", OwnedAbstractCapabilityPkg = capabilities };
        }

        /// <summary>
        /// Adds a state machine with one state to a component.
        /// </summary>
        /// <param name="component">the component</param>
        /// <returns>the state</returns>
        private static State AddState(LogicalComponent component)
        {
            var state = new State { Id = "state of " + component.Id, Name = "Busy" };
            var region = new Region { Id = "region of " + component.Id };
            var machine = new StateMachine { Id = "machine of " + component.Id };

            region.OwnedStates.Add(state);
            machine.OwnedRegions.Add(region);
            component.OwnedStateMachines.Add(machine);

            return state;
        }

        /// <summary>
        /// Adds a scenario to the capability of the model.
        /// </summary>
        /// <param name="name">the name of the scenario</param>
        /// <param name="kind">the kind of the scenario</param>
        /// <returns>the scenario</returns>
        private Scenario AddScenario(string name, ScenarioKind kind)
        {
            var scenario = new Scenario { Id = "scenario " + name, Name = name, Kind = kind };

            this.model.Capability.OwnedScenarios.Add(scenario);

            return scenario;
        }

        /// <summary>
        /// Adds an interaction use to the scenario of the model.
        /// </summary>
        /// <param name="referenced">the scenario the interaction use refers to, or <c>null</c></param>
        /// <returns>the interaction use</returns>
        private InteractionUse AddInteractionUse(Scenario? referenced)
        {
            var use = new InteractionUse { Id = "use" + this.model.Scenario.OwnedTimeLapses.Count, Name = "Reuse", ReferencedScenario = referenced! };

            this.model.Scenario.OwnedTimeLapses.Add(use);

            return use;
        }

        /// <summary>
        /// Adds a component with a part inside the sender, and a scenario of the sender in which a part of
        /// that component is an instance role.
        /// </summary>
        /// <param name="upper">the scenario of the sender</param>
        /// <returns>the component inside the sender</returns>
        private LogicalComponent AddDecomposedChild(out Scenario upper)
        {
            var grandChild = new LogicalComponent { Id = "grandChild", Name = "Grand child" };
            var child = new LogicalComponent { Id = "child", Name = "Child" };

            child.OwnedLogicalComponents.Add(grandChild);
            child.OwnedFeatures.Add(new Part { Id = "grandChildPart", Name = "Grand child", AbstractType = grandChild });
            this.model.Sender.OwnedLogicalComponents.Add(child);

            var childPart = new Part { Id = "childPart", Name = "Child", AbstractType = child };
            this.model.Sender.OwnedFeatures.Add(childPart);

            upper = new Scenario { Id = "upper", Name = "Upper", Kind = ScenarioKind.DATA_FLOW };
            this.model.AddRole(childPart, upper);

            var capability = new CapabilityRealization { Id = "parentCapability" };
            var package = new CapabilityRealizationPkg { Id = "parentCapabilities", Name = "Parent capabilities" };

            capability.OwnedScenarios.Add(upper);
            package.OwnedCapabilityRealizations.Add(capability);
            this.model.Sender.OwnedAbstractCapabilityPkg = package;

            return child;
        }
    }
}
