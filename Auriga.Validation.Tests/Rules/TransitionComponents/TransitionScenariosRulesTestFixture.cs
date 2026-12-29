// ------------------------------------------------------------------------------------------------
// <copyright file="TransitionScenariosRulesTestFixture.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Tests.Rules.TransitionComponents
{
    using System.Linq;

    using Auriga.Core;
    using Auriga.Model.Capellacommon;
    using Auriga.Model.Capellamodeller;
    using Auriga.Model.Cs;
    using Auriga.Model.Epbs;
    using Auriga.Model.Interaction;
    using Auriga.Model.La;
    using Auriga.Model.Modellingcore;

    using NUnit.Framework;

    /// <summary>
    /// Tests the checks of the categories <c>transition/consistency/scenarios</c> and
    /// <c>transition/consistency/state_machines</c>. Each rule has a test with a model that breaks it, and
    /// one with a model the rule applies to and that meets it. The model has a logical architecture with a
    /// root component that is made of a controller and a display, an actor, and two scenarios of a capability
    /// of the architecture: an overview and a detail that refines it.
    /// </summary>
    [TestFixture]
    public class TransitionScenariosRulesTestFixture
    {
        private SystemEngineering engineering = null!;

        private LogicalArchitecture logical = null!;

        private LogicalComponent logicalSystem = null!;

        private Part controller = null!;

        private Part display = null!;

        private Part actor = null!;

        private CapabilityRealization capability = null!;

        private Scenario overview = null!;

        private Scenario detail = null!;

        private int counter;

        [SetUp]
        public void SetUp()
        {
            this.counter = 0;

            this.logicalSystem = new LogicalComponent { Id = "logicalSystem", Name = "Logical System" };
            this.controller = this.AddPart(this.logicalSystem, "Controller", false);
            this.display = this.AddPart(this.logicalSystem, "Display", false);

            var operatorComponent = new LogicalComponent { Id = "operator", Name = "Operator", Actor = true };
            this.actor = new Part { Id = "operatorPart", Name = "Operator", AbstractType = operatorComponent };

            var components = new LogicalComponentPkg { Id = "components" };
            components.OwnedLogicalComponents.Add(this.logicalSystem);
            components.OwnedLogicalComponents.Add(operatorComponent);
            components.OwnedParts.Add(this.actor);

            this.overview = new Scenario { Id = "overview", Name = "Overview" };
            this.detail = new Scenario { Id = "detail", Name = "Detail" };
            this.capability = new CapabilityRealization { Id = "capability", Name = "Show a reading" };
            this.capability.OwnedScenarios.Add(this.overview);
            this.capability.OwnedScenarios.Add(this.detail);

            var capabilities = new CapabilityRealizationPkg { Id = "capabilities" };
            capabilities.OwnedCapabilityRealizations.Add(this.capability);

            this.logical = new LogicalArchitecture { Id = "logical", Name = "Logical Architecture", OwnedLogicalComponentPkg = components, OwnedAbstractCapabilityPkg = capabilities };

            this.engineering = new SystemEngineering { Id = "engineering", Name = "Engineering" };
            this.engineering.OwnedArchitectures.Add(this.logical);

            this.Refine(this.detail, this.overview);
        }

        [Test]
        [Breaks("TC_DS_01")]
        public void Verify_that_messages_in_another_order_than_the_refined_ones_break_TC_DS_01()
        {
            var request = this.AddMessage(this.overview, "Request", this.actor, this.controller, MessageKind.ASYNCHRONOUS_CALL);
            var answer = this.AddMessage(this.overview, "Answer", this.controller, this.actor, MessageKind.ASYNCHRONOUS_CALL);

            var detailedAnswer = this.AddMessage(this.detail, "Detailed answer", this.controller, this.actor, MessageKind.ASYNCHRONOUS_CALL);
            var detailedRequest = this.AddMessage(this.detail, "Detailed request", this.actor, this.controller, MessageKind.ASYNCHRONOUS_CALL);

            this.Refine(detailedRequest.SendingEnd, request.SendingEnd);
            this.Refine(detailedAnswer.SendingEnd, answer.SendingEnd);

            var results = RuleRunner.Run("TC_DS_01", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.detail }));
                Assert.That(results[0].Message, Is.EqualTo("Sequence Message 'Detailed request' of Scenario 'Detail' is not at the position of Sequence Message 'Request', which it refines, in Scenario 'Overview'."));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new[] { detailedRequest, request }));
                Assert.That(results[0].Severity, Is.EqualTo(Severity.Error));
            });
        }

        [Test]
        [Meets("TC_DS_01")]
        public void Verify_that_messages_in_the_order_of_the_refined_ones_meet_TC_DS_01()
        {
            var request = this.AddMessage(this.overview, "Request", this.actor, this.controller, MessageKind.ASYNCHRONOUS_CALL);
            var answer = this.AddMessage(this.overview, "Answer", this.controller, this.actor, MessageKind.ASYNCHRONOUS_CALL);

            var detailedRequest = this.AddMessage(this.detail, "Detailed request", this.actor, this.controller, MessageKind.ASYNCHRONOUS_CALL);
            this.AddMessage(this.detail, "Forward", this.controller, this.display, MessageKind.ASYNCHRONOUS_CALL);
            var detailedAnswer = this.AddMessage(this.detail, "Detailed answer", this.controller, this.actor, MessageKind.ASYNCHRONOUS_CALL);

            this.Refine(detailedRequest.SendingEnd, request.SendingEnd);
            this.Refine(detailedAnswer.SendingEnd, answer.SendingEnd);
            this.Refine(detailedAnswer.ReceivingEnd, answer.ReceivingEnd);

            Assert.That(RuleRunner.Run("TC_DS_01", this.engineering), Is.Empty);
        }

        [Test]
        [Breaks("TC_DS_02")]
        public void Verify_that_a_call_between_components_that_refines_no_message_breaks_TC_DS_02()
        {
            var forward = this.AddMessage(this.detail, "Forward", this.controller, this.display, MessageKind.SYNCHRONOUS_CALL);

            var results = RuleRunner.Run("TC_DS_02", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { forward }));
                Assert.That(results[0].Message, Is.EqualTo("Sequence Message 'Forward' refines no message of Scenario 'Overview', the scenario that Scenario 'Detail' refines."));
                Assert.That(results[0].Severity, Is.EqualTo(Severity.Warning));
            });
        }

        [Test]
        [Meets("TC_DS_02")]
        public void Verify_that_a_call_that_refines_a_message_of_the_refined_scenario_meets_TC_DS_02()
        {
            var show = this.AddMessage(this.overview, "Show", this.controller, this.display, MessageKind.ASYNCHRONOUS_CALL);
            var forward = this.AddMessage(this.detail, "Forward", this.controller, this.display, MessageKind.ASYNCHRONOUS_CALL);
            this.Refine(forward, show);

            Assert.That(RuleRunner.Run("TC_DS_02", this.engineering), Is.Empty);
        }

        [Test]
        [Meets("TC_DS_02")]
        public void Verify_that_a_reply_and_a_call_with_an_actor_meet_TC_DS_02()
        {
            this.AddMessage(this.detail, "Done", this.display, this.controller, MessageKind.REPLY);
            this.AddMessage(this.detail, "Request", this.actor, this.controller, MessageKind.SYNCHRONOUS_CALL);

            Assert.That(RuleRunner.Run("TC_DS_02", this.engineering), Is.Empty);
        }

        [Test]
        [Meets("TC_DS_02")]
        public void Verify_that_a_call_between_parts_of_the_component_that_holds_the_scenario_meets_TC_DS_02()
        {
            this.capability.OwnedScenarios.Remove(this.detail);

            var inner = new CapabilityRealization { Id = "inner", Name = "Refresh" };
            inner.OwnedScenarios.Add(this.detail);

            var capabilities = new CapabilityRealizationPkg { Id = "innerCapabilities" };
            capabilities.OwnedCapabilityRealizations.Add(inner);
            this.logicalSystem.OwnedAbstractCapabilityPkg = capabilities;

            this.AddMessage(this.detail, "Forward", this.controller, this.display, MessageKind.SYNCHRONOUS_CALL);

            Assert.That(RuleRunner.Run("TC_DS_02", this.engineering), Is.Empty);
        }

        [Test]
        [Breaks("TC_DS_03")]
        public void Verify_that_a_scenario_that_no_scenario_realizes_breaks_TC_DS_03()
        {
            var results = RuleRunner.Run("TC_DS_03", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.overview, this.detail }));
                Assert.That(results[0].Message, Is.EqualTo("Scenario 'Overview' is not realized by a scenario."));
                Assert.That(results[0].Severity, Is.EqualTo(Severity.Warning));
            });
        }

        [Test]
        [Meets("TC_DS_03")]
        public void Verify_that_a_realized_scenario_and_a_scenario_of_the_EPBS_meet_TC_DS_03()
        {
            var built = new Scenario { Id = "built", Name = "As built" };
            built.OwnedScenarioRealization.Add(new ScenarioRealization { Id = "first", SourceElement = built, TargetElement = this.overview });
            built.OwnedScenarioRealization.Add(new ScenarioRealization { Id = "second", SourceElement = built, TargetElement = this.detail });

            var itemCapability = new CapabilityRealization { Id = "itemCapability", Name = "Deliver" };
            itemCapability.OwnedScenarios.Add(built);

            var itemCapabilities = new CapabilityRealizationPkg { Id = "itemCapabilities" };
            itemCapabilities.OwnedCapabilityRealizations.Add(itemCapability);

            var items = new ConfigurationItemPkg { Id = "items" };
            items.OwnedConfigurationItems.Add(new ConfigurationItem { Id = "item", Name = "Cabinet", OwnedAbstractCapabilityPkg = itemCapabilities });
            this.engineering.OwnedArchitectures.Add(new EPBSArchitecture { Id = "epbs", Name = "EPBS Architecture", OwnedConfigurationItemPkg = items });

            Assert.That(RuleRunner.Run("TC_DS_03", this.engineering), Is.Empty);
        }

        [Test]
        [Breaks("TC_SM_01")]
        public void Verify_that_a_transition_whose_states_do_not_realize_those_of_the_realized_transition_breaks_TC_SM_01()
        {
            var (transition, _, states, realizedStates) = this.AddRealizedTransition();
            Realize(states.Source, realizedStates.Source);

            var results = RuleRunner.Run("TC_SM_01", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { transition }));
                Assert.That(results[0].Message, Is.EqualTo("The source and the target of State Transition 'Switch on' do not both realize the source and the target of the transition of the previous level that it realizes."));
                Assert.That(results[0].Severity, Is.EqualTo(Severity.Warning));
            });
        }

        [Test]
        [Meets("TC_SM_01")]
        public void Verify_that_a_transition_whose_states_realize_those_of_the_realized_transition_meets_TC_SM_01()
        {
            var (_, _, states, realizedStates) = this.AddRealizedTransition();
            Realize(states.Source, realizedStates.Source);
            Realize(states.Target, realizedStates.Target);

            Assert.That(RuleRunner.Run("TC_SM_01", this.engineering), Is.Empty);
        }

        [Test]
        [Meets("TC_SM_01")]
        public void Verify_that_a_transition_that_realizes_a_transition_without_states_meets_TC_SM_01()
        {
            var (_, realized, _, _) = this.AddRealizedTransition();
            realized.Source = null!;
            realized.Target = null!;

            Assert.That(RuleRunner.Run("TC_SM_01", this.engineering), Is.Empty);
        }

        [Test]
        [Breaks("TC_SM_02")]
        public void Verify_that_a_region_with_two_history_states_of_a_kind_breaks_TC_SM_02()
        {
            var region = this.AddRegion("Modes");
            region.OwnedStates.Add(new ShallowHistoryPseudoState { Id = "first" });
            region.OwnedStates.Add(new State { Id = "state" });
            region.OwnedStates.Add(new ShallowHistoryPseudoState { Id = "second" });

            var results = RuleRunner.Run("TC_SM_02", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { region }));
                Assert.That(results[0].Message, Is.EqualTo("Region 'Modes' has more than one history state of the same kind."));
                Assert.That(results[0].Severity, Is.EqualTo(Severity.Error));
            });
        }

        [Test]
        [Breaks("TC_SM_02")]
        public void Verify_that_a_region_with_two_deep_history_states_breaks_TC_SM_02()
        {
            var region = this.AddRegion("Modes");
            region.OwnedStates.Add(new DeepHistoryPseudoState { Id = "first" });
            region.OwnedStates.Add(new DeepHistoryPseudoState { Id = "second" });

            Assert.That(RuleRunner.Run("TC_SM_02", this.engineering).Select(result => result.Element), Is.EqualTo(new[] { region }));
        }

        [Test]
        [Meets("TC_SM_02")]
        public void Verify_that_a_region_with_one_history_state_of_each_kind_meets_TC_SM_02()
        {
            var region = this.AddRegion("Modes");
            region.OwnedStates.Add(new DeepHistoryPseudoState { Id = "deep" });
            region.OwnedStates.Add(new ShallowHistoryPseudoState { Id = "shallow" });

            Assert.That(RuleRunner.Run("TC_SM_02", this.engineering), Is.Empty);
        }

        [Test]
        [Meets("TC_DS_01")]
        [Meets("TC_DS_02")]
        public void Verify_that_a_scenario_that_last_refines_a_scenario_of_a_file_that_is_not_loaded_meets_TC_DS_01_and_TC_DS_02()
        {
            var request = this.AddMessage(this.overview, "Request", this.actor, this.controller, MessageKind.ASYNCHRONOUS_CALL);
            var answer = this.AddMessage(this.overview, "Answer", this.controller, this.actor, MessageKind.ASYNCHRONOUS_CALL);
            var detailedAnswer = this.AddMessage(this.detail, "Detailed answer", this.controller, this.actor, MessageKind.ASYNCHRONOUS_CALL);
            var detailedRequest = this.AddMessage(this.detail, "Detailed request", this.actor, this.controller, MessageKind.ASYNCHRONOUS_CALL);
            this.Refine(detailedRequest.SendingEnd, request.SendingEnd);
            this.Refine(detailedAnswer.SendingEnd, answer.SendingEnd);
            this.AddMessage(this.detail, "Forward", this.controller, this.display, MessageKind.SYNCHRONOUS_CALL);

            Assert.Multiple(() =>
            {
                Assert.That(RuleRunner.Run("TC_DS_01", this.engineering), Is.Not.Empty);
                Assert.That(RuleRunner.Run("TC_DS_02", this.engineering), Is.Not.Empty);
            });

            var link = new RefinementLink { Id = "toUnloaded", SourceElement = this.detail };
            this.logical.OwnedTraces.Add(link);
            PointToUnloaded(link, nameof(IAbstractTrace.TargetElement), "Scenario");

            Assert.Multiple(() =>
            {
                Assert.That(RuleRunner.Run("TC_DS_01", this.engineering), Is.Empty);
                Assert.That(RuleRunner.Run("TC_DS_02", this.engineering), Is.Empty);
            });

            this.Refine(this.detail, this.overview);

            Assert.That(RuleRunner.Run("TC_DS_01", this.engineering), Is.Empty, "a scenario that is refined twice keeps its first place");
        }

        [Test]
        [Breaks("TC_DS_02")]
        public void Verify_that_a_call_of_a_logical_component_of_a_file_that_is_not_loaded_breaks_TC_DS_02()
        {
            var forward = this.AddMessage(this.detail, "Forward", this.controller, this.display, MessageKind.SYNCHRONOUS_CALL);

            this.capability.OwnedScenarios.Remove(this.detail);
            var inner = new CapabilityRealization { Id = "inner", Name = "Refresh" };
            inner.OwnedScenarios.Add(this.detail);
            var capabilities = new CapabilityRealizationPkg { Id = "innerCapabilities" };
            capabilities.OwnedCapabilityRealizations.Add(inner);
            this.logicalSystem.OwnedAbstractCapabilityPkg = capabilities;

            Assert.That(RuleRunner.Run("TC_DS_02", this.engineering), Is.Empty);

            this.display.AbstractType = null!;
            PointToUnloaded(this.display, nameof(IAbstractTypedElement.AbstractType), "LogicalComponent");

            Assert.That(RuleRunner.Run("TC_DS_02", this.engineering).Select(result => result.Element), Is.EqualTo(new[] { forward }));

            PointToUnloaded(this.display, nameof(IAbstractTypedElement.AbstractType), "SystemComponent");

            Assert.That(RuleRunner.Run("TC_DS_02", this.engineering), Is.Empty, "a component of another kind is not checked");
        }

        [Test]
        [Breaks("TC_SM_01")]
        public void Verify_that_a_transition_with_a_state_of_a_file_that_is_not_loaded_breaks_TC_SM_01()
        {
            var (transition, realized, states, realizedStates) = this.AddRealizedTransition();
            Realize(states.Source, realizedStates.Source);
            Realize(states.Target, realizedStates.Target);

            Assert.That(RuleRunner.Run("TC_SM_01", this.engineering), Is.Empty);

            transition.Source = null!;
            PointToUnloaded(transition, nameof(IStateTransition.Source), "State");

            Assert.That(RuleRunner.Run("TC_SM_01", this.engineering).Select(result => result.Element), Is.EqualTo(new[] { transition }), "a state that is not loaded realizes nothing");

            transition.Source = states.Source;
            transition.SingleValueReferencePropertyIdentifiers.Clear();
            realized.Target = null!;
            PointToUnloaded(realized, nameof(IStateTransition.Target), "State");

            Assert.That(RuleRunner.Run("TC_SM_01", this.engineering).Select(result => result.Element), Is.EqualTo(new[] { transition }), "no state realizes one that is not loaded");
        }

        /// <summary>
        /// Makes a single reference of an element look like one that was read from a file and leads to an
        /// element of a file that is not loaded.
        /// </summary>
        /// <param name="owner">the element that has the reference, whose property has no value</param>
        /// <param name="propertyName">the name of the reference property</param>
        /// <param name="typeName">the name of the class the file gives for the target</param>
        private static void PointToUnloaded(IAurigaElement owner, string propertyName, string typeName)
        {
            var identifier = $"other.capellafragment#missing{propertyName}";

            owner.SingleValueReferencePropertyIdentifiers[propertyName] = identifier;
            owner.ReferenceTypes[identifier] = new ReferenceType("org.polarsys.capella.core.data", "http://www.polarsys.org/capella/core/7.0.0", typeName);
        }

        /// <summary>
        /// Makes a state realize another.
        /// </summary>
        /// <param name="realizing">the state that realizes</param>
        /// <param name="realized">the state that is realized</param>
        private static void Realize(State realizing, State realized)
        {
            realizing.OwnedAbstractStateRealizations.Add(new AbstractStateRealization { Id = $"{realizing.Id}-realizes-{realized.Id}", SourceElement = realizing, TargetElement = realized });
        }

        /// <summary>
        /// Adds a logical component to a component, with a part for it.
        /// </summary>
        /// <param name="owner">the component that holds the new component and its part</param>
        /// <param name="name">the name of the component</param>
        /// <param name="isActor">whether the component is an actor</param>
        /// <returns>the part</returns>
        private Part AddPart(LogicalComponent owner, string name, bool isActor)
        {
            var component = new LogicalComponent { Id = $"component{this.counter++}", Name = name, Actor = isActor };
            var part = new Part { Id = $"part{this.counter++}", Name = name, AbstractType = component };
            owner.OwnedLogicalComponents.Add(component);
            owner.OwnedFeatures.Add(part);

            return part;
        }

        /// <summary>
        /// Adds a refinement link from one element to another.
        /// </summary>
        /// <param name="source">the element that refines</param>
        /// <param name="target">the element that is refined</param>
        private void Refine(ITraceableElement source, ITraceableElement target)
        {
            this.logical.OwnedTraces.Add(new RefinementLink { Id = $"refinement{this.counter++}", SourceElement = source, TargetElement = target });
        }

        /// <summary>
        /// Adds a message between two parts at the end of a scenario, with its two ends and, where the
        /// scenario has none yet, a lifeline for each part.
        /// </summary>
        /// <param name="scenario">the scenario</param>
        /// <param name="name">the name of the message</param>
        /// <param name="sender">the part that sends</param>
        /// <param name="receiver">the part that receives</param>
        /// <param name="kind">the kind of the message</param>
        /// <returns>the message</returns>
        private SequenceMessage AddMessage(Scenario scenario, string name, Part sender, Part receiver, MessageKind kind)
        {
            var sending = new MessageEnd { Id = $"end{this.counter++}" };
            sending.CoveredInstanceRoles.Add(this.QueryLifeline(scenario, sender));

            var receiving = new MessageEnd { Id = $"end{this.counter++}" };
            receiving.CoveredInstanceRoles.Add(this.QueryLifeline(scenario, receiver));

            var message = new SequenceMessage { Id = $"message{this.counter++}", Name = name, Kind = kind, SendingEnd = sending, ReceivingEnd = receiving };
            scenario.OwnedInteractionFragments.Add(sending);
            scenario.OwnedInteractionFragments.Add(receiving);
            scenario.OwnedMessages.Add(message);

            return message;
        }

        /// <summary>
        /// The lifeline of a part in a scenario, which is added when the scenario has none.
        /// </summary>
        /// <param name="scenario">the scenario</param>
        /// <param name="part">the part</param>
        /// <returns>the lifeline</returns>
        private InstanceRole QueryLifeline(Scenario scenario, Part part)
        {
            var role = scenario.OwnedInstanceRoles.OfType<InstanceRole>().FirstOrDefault(candidate => ReferenceEquals(candidate.RepresentedInstance, part));

            if (role == null)
            {
                role = new InstanceRole { Id = $"role{this.counter++}", Name = part.Name, RepresentedInstance = part };
                scenario.OwnedInstanceRoles.Add(role);
            }

            return role;
        }

        /// <summary>
        /// Adds a state machine with one region to the root component.
        /// </summary>
        /// <param name="name">the name of the region</param>
        /// <returns>the region</returns>
        private Region AddRegion(string name)
        {
            var region = new Region { Id = $"region{this.counter++}", Name = name };
            var machine = new StateMachine { Id = $"machine{this.counter++}", Name = name };
            machine.OwnedRegions.Add(region);
            this.logicalSystem.OwnedStateMachines.Add(machine);

            return region;
        }

        /// <summary>
        /// Adds two state machines with a transition between two states each, where the transition of the
        /// second realizes the transition of the first.
        /// </summary>
        /// <returns>the transition that realizes, the realized transition, and the states of both</returns>
        private (StateTransition Transition, StateTransition Realized, (State Source, State Target) States, (State Source, State Target) RealizedStates) AddRealizedTransition()
        {
            var realizedStates = (new State { Id = "off", Name = "Off" }, new State { Id = "on", Name = "On" });
            var realized = new StateTransition { Id = "start", Name = "Start", Source = realizedStates.Item1, Target = realizedStates.Item2 };
            var realizedRegion = this.AddRegion("Overview");
            realizedRegion.OwnedStates.Add(realizedStates.Item1);
            realizedRegion.OwnedStates.Add(realizedStates.Item2);
            realizedRegion.OwnedTransitions.Add(realized);

            var states = (new State { Id = "standby", Name = "Standby" }, new State { Id = "running", Name = "Running" });
            var transition = new StateTransition { Id = "switchOn", Name = "Switch on", Source = states.Item1, Target = states.Item2 };
            transition.OwnedStateTransitionRealizations.Add(new StateTransitionRealization { Id = "transitionRealization", SourceElement = transition, TargetElement = realized });
            var region = this.AddRegion("Detail");
            region.OwnedStates.Add(states.Item1);
            region.OwnedStates.Add(states.Item2);
            region.OwnedTransitions.Add(transition);

            return (transition, realized, states, realizedStates);
        }
    }
}
