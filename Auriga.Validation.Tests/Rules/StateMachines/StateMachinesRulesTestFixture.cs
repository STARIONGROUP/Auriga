// ------------------------------------------------------------------------------------------------
// <copyright file="StateMachinesRulesTestFixture.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Tests.Rules.StateMachines
{
    using System.Collections.Generic;
    using System.Linq;

    using Auriga.Core;
    using Auriga.Model.Capellacommon;
    using Auriga.Model.Cs;
    using Auriga.Model.Ctx;
    using Auriga.Model.Fa;
    using Auriga.Model.Information;

    using NUnit.Framework;

    /// <summary>
    /// Tests the checks of the category <c>design/well-formedness/state_machines</c>. Each rule has a test
    /// with a model that breaks it, and one with a model the rule applies to and that meets it.
    /// </summary>
    [TestFixture]
    public class StateMachinesRulesTestFixture
    {
        private SystemAnalysis analysis = null!;

        private SystemComponent system = null!;

        private SystemComponent subsystem = null!;

        private SystemFunction function = null!;

        private SystemFunction otherFunction = null!;

        private StateMachine machine = null!;

        private Region region = null!;

        private int counter;

        [SetUp]
        public void SetUp()
        {
            this.counter = 0;
            this.system = new SystemComponent { Id = "system", Name = "System" };
            this.subsystem = new SystemComponent { Id = "subsystem", Name = "Subsystem" };
            this.function = new SystemFunction { Id = "function", Name = "Heat" };
            this.otherFunction = new SystemFunction { Id = "otherFunction", Name = "Cool" };
            this.machine = new StateMachine { Id = "machine", Name = "Machine" };
            this.region = new Region { Id = "region", Name = "Main" };

            this.machine.OwnedRegions.Add(this.region);
            this.system.OwnedStateMachines.Add(this.machine);
            this.system.OwnedFeatures.Add(new Part { Id = "part", Name = "Subsystem", AbstractType = this.subsystem });

            var components = new SystemComponentPkg { Id = "components" };
            components.OwnedSystemComponents.Add(this.system);
            components.OwnedSystemComponents.Add(this.subsystem);

            var functions = new SystemFunctionPkg { Id = "functions" };
            functions.OwnedSystemFunctions.Add(this.function);
            functions.OwnedSystemFunctions.Add(this.otherFunction);

            this.analysis = new SystemAnalysis
            {
                Id = "analysis",
                OwnedSystemComponentPkg = components,
                OwnedFunctionPkg = functions,
                OwnedDataPkg = new DataPkg { Id = "data" },
            };
        }

        [Test]
        [Breaks("DWF_SM_01")]
        public void Verify_that_two_initial_states_break_DWF_SM_01()
        {
            this.Add(new InitialPseudoState(), "first");

            var second = new Region { Id = "second", Name = "Second" };
            this.machine.OwnedRegions.Add(second);
            this.Add(new InitialPseudoState(), "second", second);

            var results = RuleRunner.Run("DWF_SM_01", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.machine }));
                Assert.That(results[0].Message, Is.EqualTo("State Machine 'Machine' has 2 initial states; it can have only one."));
                Assert.That(results[0].Severity, Is.EqualTo(Severity.Error));
            });
        }

        [Test]
        [Meets("DWF_SM_01")]
        public void Verify_that_one_initial_state_meets_DWF_SM_01()
        {
            this.Add(new InitialPseudoState(), "initial");
            var state = this.Add(new State(), "On");
            var inner = AddRegion(state);
            this.Add(new InitialPseudoState(), "inner initial", inner);

            Assert.That(RuleRunner.Run("DWF_SM_01", this.analysis), Is.Empty);
        }

        [Test]
        [Breaks("DWF_SM_02")]
        public void Verify_that_an_initial_state_with_two_outgoing_transitions_breaks_DWF_SM_02()
        {
            var initial = this.Add(new InitialPseudoState(), "initial");
            this.Connect(initial, this.Add(new State(), "On"));
            this.Connect(initial, this.Add(new State(), "Off"));

            var results = RuleRunner.Run("DWF_SM_02", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { initial }));
                Assert.That(results[0].Message, Is.EqualTo("Initial Pseudo State 'initial' has 2 outgoing transitions; an initial state has at most one."));
            });
        }

        [Test]
        [Meets("DWF_SM_02")]
        public void Verify_that_an_initial_state_with_at_most_one_outgoing_transition_meets_DWF_SM_02()
        {
            this.Connect(this.Add(new InitialPseudoState(), "initial"), this.Add(new State(), "On"));
            this.Add(new InitialPseudoState(), "unconnected");

            Assert.That(RuleRunner.Run("DWF_SM_02", this.analysis), Is.Empty);
        }

        [Test]
        [Breaks("DWF_SM_03")]
        public void Verify_that_referenced_states_other_than_the_involved_states_break_DWF_SM_03()
        {
            var missing = this.Add(new State(), "Missing reference");
            var missingChild = this.Add(new State(), "Child", AddRegion(missing));
            missing.OwnedRegions[0].InvolvedStates.Add(missingChild);

            var extra = this.Add(new Mode(), "Extra reference");
            AddRegion(extra);
            extra.ReferencedStates.Add(missing);

            Assert.That(RuleRunner.Run("DWF_SM_03", this.analysis).Select(result => result.Element), Is.EquivalentTo(new IState[] { missing, extra }));
        }

        [Test]
        [Meets("DWF_SM_03")]
        public void Verify_that_referenced_states_equal_to_the_involved_states_meet_DWF_SM_03()
        {
            var state = this.Add(new State(), "On");
            var child = this.Add(new State(), "Child", AddRegion(state));
            state.OwnedRegions[0].InvolvedStates.Add(child);
            state.ReferencedStates.Add(child);

            Assert.That(RuleRunner.Run("DWF_SM_03", this.analysis), Is.Empty);
        }

        [Test]
        [Breaks("DWF_SM_04")]
        public void Verify_that_a_choice_or_fork_without_exactly_one_incoming_transition_breaks_DWF_SM_04()
        {
            var choice = this.Add(new ChoicePseudoState(), "choice");
            var fork = this.Add(new ForkPseudoState(), "fork");
            var state = this.Add(new State(), "On");
            this.Connect(state, fork);
            this.Connect(state, fork);

            var results = RuleRunner.Run("DWF_SM_04", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EquivalentTo(new IPseudostate[] { choice, fork }));
                Assert.That(results.Select(result => result.Message), Does.Contain("Choice Pseudo State 'choice' has 0 incoming transitions; it must have exactly one."));
            });
        }

        [Test]
        [Meets("DWF_SM_04")]
        public void Verify_that_a_choice_and_fork_with_one_incoming_transition_meet_DWF_SM_04()
        {
            var state = this.Add(new State(), "On");
            this.Connect(state, this.Add(new ChoicePseudoState(), "choice"));
            this.Connect(state, this.Add(new ForkPseudoState(), "fork"));
            this.Add(new JoinPseudoState(), "join");

            Assert.That(RuleRunner.Run("DWF_SM_04", this.analysis), Is.Empty);
        }

        [Test]
        [Breaks("DWF_SM_05")]
        public void Verify_that_a_join_without_exactly_one_outgoing_transition_breaks_DWF_SM_05()
        {
            var none = this.Add(new JoinPseudoState(), "none");
            var two = this.Add(new JoinPseudoState(), "two");
            var state = this.Add(new State(), "On");
            this.Connect(two, state);
            this.Connect(two, state);

            Assert.That(RuleRunner.Run("DWF_SM_05", this.analysis).Select(result => result.Element), Is.EquivalentTo(new[] { none, two }));
        }

        [Test]
        [Meets("DWF_SM_05")]
        public void Verify_that_a_join_with_one_outgoing_transition_meets_DWF_SM_05()
        {
            this.Connect(this.Add(new JoinPseudoState(), "join"), this.Add(new State(), "On"));

            Assert.That(RuleRunner.Run("DWF_SM_05", this.analysis), Is.Empty);
        }

        [Test]
        [Breaks("DWF_SM_06")]
        public void Verify_that_a_mode_next_to_or_inside_a_state_breaks_DWF_SM_06()
        {
            var state = this.Add(new State(), "On");
            var mode = this.Add(new Mode(), "Nominal");
            this.region.InvolvedStates.Add(state);
            this.region.InvolvedStates.Add(mode);

            var parentState = this.Add(new State(), "Parent state", new Region { Id = "apart" });
            this.Add(new Mode(), "Child mode", AddRegion(parentState));

            var parentMode = this.Add(new Mode(), "Parent mode", new Region { Id = "apart too" });
            this.Add(new State(), "Child state", AddRegion(parentMode));

            this.machine.OwnedRegions.Add((Region)parentState.Container!);
            this.machine.OwnedRegions.Add((Region)parentMode.Container!);

            var results = RuleRunner.Run("DWF_SM_06", this.analysis);
            var allowed = RuleRunner.Run("DWF_SM_06", this.analysis, new ValidationSettings { AllowMixedModesAndStates = true });
            Assert.That(allowed, Is.Empty, "nothing is reported when the setting allows it");


            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EquivalentTo(new IState[] { state, mode, parentState, parentMode }));
                Assert.That(results.Select(result => result.Message), Does.Contain("State 'On' has a mode in its hierarchy."));
                Assert.That(results.Select(result => result.Message), Does.Contain("Mode 'Parent mode' has a state in its hierarchy."));
            });
        }

        [Test]
        [Meets("DWF_SM_06")]
        public void Verify_that_states_only_and_a_final_state_meet_DWF_SM_06()
        {
            var state = this.Add(new State(), "On");
            var final = this.Add(new FinalState(), "Final");
            this.region.InvolvedStates.Add(state);
            this.region.InvolvedStates.Add(final);
            this.Add(new State(), "Child", AddRegion(state));
            this.Add(new Mode(), "Mode in a final state", AddRegion(final));

            Assert.That(RuleRunner.Run("DWF_SM_06", this.analysis), Is.Empty);
        }

        [Test]
        [Breaks("DWF_SM_07")]
        public void Verify_that_a_fork_and_a_join_within_one_region_break_DWF_SM_07()
        {
            var fork = this.Add(new ForkPseudoState(), "fork");
            var join = this.Add(new JoinPseudoState(), "join");
            var first = this.Add(new State(), "First");
            var second = this.Add(new State(), "Second");
            this.Connect(fork, first);
            this.Connect(fork, second);
            this.Connect(first, join);
            this.Connect(second, join);

            var results = RuleRunner.Run("DWF_SM_07", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EquivalentTo(new IPseudostate[] { fork, join }));
                Assert.That(results.Select(result => result.Message), Does.Contain("The outgoing transitions of Fork Pseudo State 'fork' are not in different regions of the same state or mode."));
                Assert.That(results.Select(result => result.Message), Does.Contain("The incoming transitions of Join Pseudo State 'join' are not in different regions of the same state or mode."));
            });
        }

        [Test]
        [Breaks("DWF_SM_07")]
        public void Verify_that_a_fork_to_a_state_and_a_state_inside_it_breaks_DWF_SM_07()
        {
            var fork = this.Add(new ForkPseudoState(), "fork");
            var parent = this.Add(new State(), "Parent");
            var child = this.Add(new State(), "Child", AddRegion(parent));
            this.Connect(fork, parent);
            this.Connect(fork, child);

            Assert.That(RuleRunner.Run("DWF_SM_07", this.analysis).Select(result => result.Element), Is.EqualTo(new[] { fork }));
        }

        [Test]
        [Meets("DWF_SM_07")]
        public void Verify_that_a_fork_and_a_join_between_regions_of_one_state_meet_DWF_SM_07()
        {
            var parent = this.Add(new State(), "Parent");
            var first = this.Add(new State(), "First", AddRegion(parent));
            var second = this.Add(new State(), "Second", AddRegion(parent));
            var fork = this.Add(new ForkPseudoState(), "fork");
            var join = this.Add(new JoinPseudoState(), "join");
            this.Connect(fork, first);
            this.Connect(fork, second);
            this.Connect(first, join);
            this.Connect(second, join);

            var single = this.Add(new ForkPseudoState(), "single");
            this.Connect(single, parent);

            Assert.That(RuleRunner.Run("DWF_SM_07", this.analysis), Is.Empty);
        }

        [Test]
        [Breaks("DWF_SM_08")]
        public void Verify_that_activities_that_are_not_allocated_to_the_component_break_DWF_SM_08()
        {
            var state = this.Add(new State(), "On");
            state.DoActivity.Add(this.function);
            state.Entry.Add(this.otherFunction);
            state.Exit.Add(this.AddEvent("Timeout"));

            var results = RuleRunner.Run("DWF_SM_08", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { state, state, state }));
                Assert.That(results[0].Message, Is.EqualTo("State 'On' has System Function 'Heat' as its do activity, which is not a function allocated to System Component 'System' or to a component inside it."));
                Assert.That(results[1].Message, Does.Contain("System Function 'Cool' as its entry"));
                Assert.That(results[2].Message, Does.Contain("Change Event 'Timeout' as its exit"));
                Assert.That(results[0].Severity, Is.EqualTo(Severity.Warning));
            });
        }

        [Test]
        [Meets("DWF_SM_08")]
        public void Verify_that_activities_allocated_to_the_component_or_a_component_inside_it_meet_DWF_SM_08()
        {
            Allocate(this.system, this.function);
            Allocate(this.subsystem, this.otherFunction);

            var state = this.Add(new State(), "On");
            state.DoActivity.Add(this.function);
            state.Entry.Add(this.otherFunction);
            state.Exit.Add(this.function);

            Assert.That(RuleRunner.Run("DWF_SM_08", this.analysis), Is.Empty);
        }

        [Test]
        [Meets("DWF_SM_08")]
        public void Verify_that_a_state_machine_of_a_class_meets_DWF_SM_08()
        {
            var owner = new Class { Id = "class", Name = "Message" };
            this.analysis.OwnedDataPkg.OwnedClasses.Add(owner);
            this.system.OwnedStateMachines.Remove(this.machine);
            owner.OwnedStateMachines.Add(this.machine);

            this.Add(new State(), "On").DoActivity.Add(this.function);

            Assert.That(RuleRunner.Run("DWF_SM_08", this.analysis), Is.Empty);
        }

        [Test]
        [Breaks("DWF_SM_09")]
        public void Verify_that_a_trigger_that_is_not_allocated_to_the_component_breaks_DWF_SM_09()
        {
            Allocate(this.system, this.function);

            var transition = this.Connect(this.Add(new State(), "Off"), this.Add(new State(), "On"));
            transition.Triggers.Add(this.function);
            transition.Triggers.Add(this.otherFunction);
            transition.Triggers.Add(this.AddExchange(this.otherFunction, "Order"));

            var results = RuleRunner.Run("DWF_SM_09", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { transition }));
                Assert.That(results[0].Message, Is.EqualTo("The transition to State 'On' is triggered by System Function 'Cool', which this transition cannot use as a trigger."));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new[] { this.otherFunction }));
            });
        }

        [Test]
        [Meets("DWF_SM_09")]
        public void Verify_that_events_of_the_architecture_and_allocated_functions_and_their_exchanges_meet_DWF_SM_09()
        {
            Allocate(this.system, this.function);
            Allocate(this.subsystem, this.otherFunction);

            var transition = this.Connect(this.Add(new State(), "Off"), this.Add(new State(), "On"));
            transition.Triggers.Add(this.AddEvent("Timeout"));
            transition.Triggers.Add(this.function);
            transition.Triggers.Add(this.otherFunction);
            transition.Triggers.Add(this.AddExchange(this.function, "Order"));

            var withPorts = new FunctionalExchange { Id = "withPorts", Name = "Report" };
            var output = new FunctionOutputPort { Id = "output" };
            var input = new FunctionInputPort { Id = "input" };
            this.otherFunction.Outputs.Add(output);
            this.function.Inputs.Add(input);
            withPorts.Source = output;
            withPorts.Target = input;
            this.otherFunction.OwnedFunctionalExchanges.Add(withPorts);
            transition.Triggers.Add(withPorts);

            this.Connect(this.Add(new State(), "Idle"), this.Add(new State(), "Busy"));

            Assert.That(RuleRunner.Run("DWF_SM_09", this.analysis), Is.Empty);
        }

        [Test]
        [Breaks("DWF_SM_10")]
        public void Verify_that_a_transition_between_concurrent_regions_breaks_DWF_SM_10()
        {
            var parent = this.Add(new State(), "Parent");
            var first = this.Add(new State(), "First", AddRegion(parent));
            var second = this.Add(new State(), "Second", AddRegion(parent));
            var transition = this.Connect(first, second);

            var results = RuleRunner.Run("DWF_SM_10", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { transition }));
                Assert.That(results[0].Message, Is.EqualTo("The transition from State 'First' to State 'Second' connects two concurrent regions."));
            });
        }

        [Test]
        [Meets("DWF_SM_10")]
        public void Verify_that_a_transition_within_a_region_or_into_a_state_meets_DWF_SM_10()
        {
            var parent = this.Add(new State(), "Parent");
            var child = this.Add(new State(), "Child", AddRegion(parent));
            var other = this.Add(new State(), "Other");
            this.Connect(parent, other);
            this.Connect(parent, child);
            this.Connect(child, parent);
            this.Connect(other, child);
            this.region.OwnedTransitions.Add(new StateTransition { Id = "dangling", Source = other });

            Assert.That(RuleRunner.Run("DWF_SM_10", this.analysis), Is.Empty);
        }

        [Test]
        [Breaks("DWF_SM_11")]
        public void Verify_that_an_entry_point_with_the_wrong_transitions_breaks_DWF_SM_11()
        {
            var state = this.Add(new State(), "On");
            var noIncoming = this.Add(new EntryPointPseudoState(), "no incoming");
            this.Connect(noIncoming, state);
            var noOutgoing = this.Add(new EntryPointPseudoState(), "no outgoing");
            this.Connect(state, noOutgoing);

            var results = RuleRunner.Run("DWF_SM_11", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EquivalentTo(new[] { noIncoming, noOutgoing }));
                Assert.That(results.Select(result => result.Message), Does.Contain("Entry Point Pseudo State 'no incoming' has 0 incoming and 1 outgoing transitions; it must have at least one incoming and exactly one outgoing transition."));
            });
        }

        [Test]
        [Meets("DWF_SM_11")]
        public void Verify_that_an_entry_point_with_incoming_and_one_outgoing_transition_meets_DWF_SM_11()
        {
            var state = this.Add(new State(), "On");
            var entry = this.Add(new EntryPointPseudoState(), "entry");
            this.Connect(state, entry);
            this.Connect(state, entry);
            this.Connect(entry, state);

            Assert.That(RuleRunner.Run("DWF_SM_11", this.analysis), Is.Empty);
        }

        [Test]
        [Breaks("DWF_SM_12")]
        public void Verify_that_an_exit_point_with_the_wrong_transitions_breaks_DWF_SM_12()
        {
            var state = this.Add(new State(), "On");
            var noOutgoing = this.Add(new ExitPointPseudoState(), "no outgoing");
            this.Connect(state, noOutgoing);
            var twoIncoming = this.Add(new ExitPointPseudoState(), "two incoming");
            this.Connect(state, twoIncoming);
            this.Connect(state, twoIncoming);
            this.Connect(twoIncoming, state);

            Assert.That(RuleRunner.Run("DWF_SM_12", this.analysis).Select(result => result.Element), Is.EquivalentTo(new[] { noOutgoing, twoIncoming }));
        }

        [Test]
        [Meets("DWF_SM_12")]
        public void Verify_that_an_exit_point_with_one_incoming_and_outgoing_transitions_meets_DWF_SM_12()
        {
            var state = this.Add(new State(), "On");
            var exit = this.Add(new ExitPointPseudoState(), "exit");
            this.Connect(state, exit);
            this.Connect(exit, state);
            this.Connect(exit, state);

            Assert.That(RuleRunner.Run("DWF_SM_12", this.analysis), Is.Empty);
        }

        [Test]
        [Breaks("DWF_SM_13")]
        public void Verify_that_a_history_state_with_an_outgoing_transition_breaks_DWF_SM_13()
        {
            var state = this.Add(new State(), "On");
            var deep = this.Add(new DeepHistoryPseudoState(), "deep");
            var shallow = this.Add(new ShallowHistoryPseudoState(), "shallow");
            this.Connect(deep, state);
            this.Connect(shallow, state);

            var results = RuleRunner.Run("DWF_SM_13", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EquivalentTo(new IPseudostate[] { deep, shallow }));
                Assert.That(results.Select(result => result.Message), Does.Contain("Deep History Pseudo State 'deep' has 1 outgoing transitions; a history state has only incoming transitions."));
            });
        }

        [Test]
        [Meets("DWF_SM_13")]
        public void Verify_that_a_history_state_with_only_incoming_transitions_meets_DWF_SM_13()
        {
            var state = this.Add(new State(), "On");
            this.Connect(state, this.Add(new DeepHistoryPseudoState(), "deep"));
            this.Connect(state, this.Add(new ShallowHistoryPseudoState(), "shallow"));
            this.Connect(this.Add(new ChoicePseudoState(), "choice"), state);

            Assert.That(RuleRunner.Run("DWF_SM_13", this.analysis), Is.Empty);
        }

        [Test]
        [Breaks("DWF_SM_14")]
        public void Verify_that_activities_that_are_not_available_in_the_state_break_DWF_SM_14()
        {
            var state = this.Add(new State(), "On");
            state.DoActivity.Add(this.function);
            state.Entry.Add(this.AddEvent("Timeout"));
            state.Exit.Add(this.otherFunction);
            this.otherFunction.AvailableInStates.Add(state);

            var results = RuleRunner.Run("DWF_SM_14", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { state, state }));
                Assert.That(results[0].Message, Is.EqualTo("State 'On' has System Function 'Heat' as its do activity, which is not a function that is available in it."));
                Assert.That(results[1].Message, Does.Contain("Change Event 'Timeout' as its entry"));
            });
        }

        [Test]
        [Meets("DWF_SM_14")]
        public void Verify_that_activities_that_are_available_in_the_state_meet_DWF_SM_14()
        {
            var state = this.Add(new Mode(), "Nominal");
            state.DoActivity.Add(this.function);
            state.Entry.Add(this.function);
            state.Exit.Add(this.function);
            this.function.AvailableInStates.Add(state);

            Assert.That(RuleRunner.Run("DWF_SM_14", this.analysis), Is.Empty);
        }

        [Test]
        [Breaks("DWF_SM_15")]
        public void Verify_that_a_mode_that_reuses_a_state_breaks_DWF_SM_15()
        {
            var state = this.Add(new State(), "On");
            var mode = this.Add(new Mode(), "Nominal");
            AddRegion(mode).InvolvedStates.Add(state);
            mode.ReferencedStates.Add(state);

            var results = RuleRunner.Run("DWF_SM_15", this.analysis);
            var allowed = RuleRunner.Run("DWF_SM_15", this.analysis, new ValidationSettings { AllowMixedModesAndStates = true });
            Assert.That(allowed, Is.Empty, "nothing is reported when the setting allows it");


            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { mode }));
                Assert.That(results[0].Message, Is.EqualTo("Mode 'Nominal' reuses a state."));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new[] { state }));
            });
        }

        [Test]
        [Meets("DWF_SM_15")]
        public void Verify_that_reusing_the_same_kind_or_holding_the_other_kind_meets_DWF_SM_15()
        {
            var reused = this.Add(new Mode(), "Reused");
            var mode = this.Add(new Mode(), "Nominal");
            var inner = AddRegion(mode);
            inner.InvolvedStates.Add(reused);
            mode.ReferencedStates.Add(reused);

            var owned = this.Add(new State(), "Owned", inner);
            inner.InvolvedStates.Add(owned);
            mode.ReferencedStates.Add(owned);

            var withoutRegion = this.Add(new State(), "Without a region");
            withoutRegion.ReferencedStates.Add(reused);

            Assert.That(RuleRunner.Run("DWF_SM_15", this.analysis), Is.Empty);
        }

        [Test]
        [Breaks("DWF_SM_16")]
        public void Verify_that_a_state_machine_with_modes_and_states_breaks_DWF_SM_16()
        {
            this.Add(new State(), "On");
            this.Add(new Mode(), "Nominal");

            var results = RuleRunner.Run("DWF_SM_16", this.analysis);
            var allowed = RuleRunner.Run("DWF_SM_16", this.analysis, new ValidationSettings { AllowMixedModesAndStates = true });
            Assert.That(allowed, Is.Empty, "nothing is reported when the setting allows it");


            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.machine }));
                Assert.That(results[0].Message, Is.EqualTo("State Machine 'Machine' holds both modes and states."));
            });
        }

        [Test]
        [Meets("DWF_SM_16")]
        public void Verify_that_a_state_machine_with_modes_and_a_final_state_meets_DWF_SM_16()
        {
            this.Add(new Mode(), "Nominal");
            this.Add(new Mode(), "Degraded");
            this.Add(new FinalState(), "Final");
            this.Add(new InitialPseudoState(), "initial");

            Assert.That(RuleRunner.Run("DWF_SM_16", this.analysis), Is.Empty);
        }

        [Test]
        [Breaks("DWF_SM_03")]
        public void Verify_that_a_state_of_a_file_that_is_not_loaded_on_either_side_breaks_DWF_SM_03()
        {
            var both = this.Add(new State(), "Both");
            AddUnloaded(AddRegion(both), nameof(IRegion.InvolvedStates), "State");
            AddUnloaded(both, nameof(IState.ReferencedStates), "State");

            var referenced = this.Add(new State(), "Referenced");
            AddRegion(referenced);
            AddUnloaded(referenced, nameof(IState.ReferencedStates), "State");

            var dangling = this.Add(new State(), "Dangling");
            dangling.MultiValueReferencePropertyIdentifiers[nameof(IState.ReferencedStates)] = new List<string> { "gone" };

            Assert.That(RuleRunner.Run("DWF_SM_03", this.analysis).Select(result => result.Element), Is.EquivalentTo(new IState[] { both, referenced }));
        }

        [Test]
        [Breaks("DWF_SM_08")]
        public void Verify_that_activities_of_a_file_that_is_not_loaded_break_DWF_SM_08()
        {
            Allocate(this.system, this.function);

            var state = this.Add(new State(), "On");
            state.DoActivity.Add(this.function);
            AddUnloaded(state, nameof(IState.DoActivity), "SystemFunction");
            AddUnloaded(state, nameof(IState.Exit), "SystemFunction");

            var results = RuleRunner.Run("DWF_SM_08", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { state, state }));
                Assert.That(results[0].Message, Is.EqualTo("State 'On' has an element of a file that is not loaded as its do activity, which is not a function allocated to System Component 'System' or to a component inside it."));
                Assert.That(results[1].Message, Does.Contain("as its exit"));
            });
        }

        [Test]
        [Breaks("DWF_SM_09")]
        public void Verify_that_a_trigger_of_a_file_that_is_not_loaded_breaks_DWF_SM_09()
        {
            var transition = this.Connect(this.Add(new State(), "Off"), this.Add(new State(), "On"));
            AddUnloaded(transition, nameof(IStateTransition.Triggers), "SystemFunction");

            var toUnloaded = this.Connect(this.Add(new State(), "Idle"), this.Add(new State(), "Busy"));
            toUnloaded.Target = null!;
            PointToUnloaded(toUnloaded, nameof(IStateTransition.Target), "State");
            AddUnloaded(toUnloaded, nameof(IStateTransition.Triggers), "SystemFunction");

            var results = RuleRunner.Run("DWF_SM_09", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { transition, toUnloaded }));
                Assert.That(results[0].Message, Is.EqualTo("The transition to State 'On' is triggered by an element of a file that is not loaded, which this transition cannot use as a trigger."));
                Assert.That(results[1].Message, Does.StartWith("The transition to a state of a file that is not loaded is triggered by"));
            });
        }

        [Test]
        [Meets("DWF_SM_09")]
        public void Verify_that_a_trigger_of_a_file_that_is_not_loaded_on_a_transition_without_a_target_is_not_reported_by_DWF_SM_09()
        {
            var transition = this.Connect(this.Add(new State(), "Off"), this.Add(new State(), "On"));
            transition.Target = null!;
            AddUnloaded(transition, nameof(IStateTransition.Triggers), "SystemFunction");

            Assert.That(RuleRunner.Run("DWF_SM_09", this.analysis), Is.Empty);
        }

        [Test]
        [Breaks("DWF_SM_10")]
        public void Verify_that_a_transition_with_an_end_in_a_file_that_is_not_loaded_breaks_DWF_SM_10()
        {
            var off = this.Add(new State(), "Off");
            var fromUnloaded = this.Connect(off, off);
            fromUnloaded.Source = null!;
            PointToUnloaded(fromUnloaded, nameof(IStateTransition.Source), "State");

            var toUnloaded = this.Connect(off, off);
            toUnloaded.Target = null!;
            PointToUnloaded(toUnloaded, nameof(IStateTransition.Target), "State");

            var results = RuleRunner.Run("DWF_SM_10", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { fromUnloaded, toUnloaded }));
                Assert.That(results[0].Message, Is.EqualTo("The transition from a state of a file that is not loaded to State 'Off' has an end in a file that is not loaded, so its ends are not in one region."));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new[] { off }));
            });
        }

        [Test]
        [Meets("DWF_SM_10")]
        public void Verify_that_a_transition_with_one_end_missing_and_the_other_in_a_file_that_is_not_loaded_meets_DWF_SM_10()
        {
            var off = this.Add(new State(), "Off");
            var transition = this.Connect(off, off);
            transition.Source = null!;
            transition.Target = null!;
            PointToUnloaded(transition, nameof(IStateTransition.Source), "State");

            Assert.That(RuleRunner.Run("DWF_SM_10", this.analysis), Is.Empty);
        }

        [Test]
        [Breaks("DWF_SM_14")]
        public void Verify_that_activities_of_a_file_that_is_not_loaded_break_DWF_SM_14()
        {
            var state = this.Add(new State(), "On");
            state.DoActivity.Add(this.function);
            this.function.AvailableInStates.Add(state);
            AddUnloaded(state, nameof(IState.Entry), "SystemFunction");

            var results = RuleRunner.Run("DWF_SM_14", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { state }));
                Assert.That(results[0].Message, Is.EqualTo("State 'On' has an element of a file that is not loaded as its entry, which is not a function that is available in it."));
            });
        }

        [Test]
        [Meets("DWF_SM_15")]
        public void Verify_that_a_reused_mode_of_a_file_that_is_not_loaded_meets_DWF_SM_15()
        {
            var state = this.Add(new State(), "On");
            AddUnloaded(AddRegion(state), nameof(IRegion.InvolvedStates), "Mode");
            AddUnloaded(state, nameof(IState.ReferencedStates), "Mode");

            Assert.That(RuleRunner.Run("DWF_SM_15", this.analysis), Is.Empty);
        }

        /// <summary>
        /// Makes a list of references of an element look like one that was read from a file and has, next to
        /// its values, one that leads to an element of a file that is not loaded.
        /// </summary>
        /// <param name="owner">the element that has the references</param>
        /// <param name="propertyName">the name of the reference property</param>
        /// <param name="typeName">the name of the class the file gives for the target</param>
        private static void AddUnloaded(IAurigaElement owner, string propertyName, string typeName)
        {
            var identifier = "other.capella#missing" + propertyName;

            if (!owner.MultiValueReferencePropertyIdentifiers.TryGetValue(propertyName, out var identifiers))
            {
                identifiers = new List<string>();
                owner.MultiValueReferencePropertyIdentifiers[propertyName] = identifiers;
            }

            identifiers.Add(identifier);
            owner.ReferenceTypes[identifier] = new ReferenceType("org.polarsys.capella.core.data.capellacommon", "http://www.polarsys.org/capella/core/common/7.0.0", typeName);
        }

        /// <summary>
        /// Makes a single reference of a transition look like one that was read from a file and leads to an
        /// element of a file that is not loaded.
        /// </summary>
        /// <param name="owner">the transition that has the reference</param>
        /// <param name="propertyName">the name of the reference property</param>
        /// <param name="typeName">the name of the class the file gives for the target</param>
        private static void PointToUnloaded(StateTransition owner, string propertyName, string typeName)
        {
            var identifier = "other.capella#missing" + propertyName;

            owner.SingleValueReferencePropertyIdentifiers[propertyName] = identifier;
            owner.ReferenceTypes[identifier] = new ReferenceType("org.polarsys.capella.core.data.capellacommon", "http://www.polarsys.org/capella/core/common/7.0.0", typeName);
        }

        /// <summary>
        /// Adds a region to a state.
        /// </summary>
        /// <param name="state">the state</param>
        /// <returns>the region</returns>
        private static Region AddRegion(IState state)
        {
            var added = new Region { Id = state.Id + ".region" + state.OwnedRegions.Count, Name = "Region" };
            state.OwnedRegions.Add(added);

            return added;
        }

        /// <summary>
        /// Allocates a function to a component.
        /// </summary>
        /// <param name="component">the component</param>
        /// <param name="function">the function</param>
        private static void Allocate(SystemComponent component, SystemFunction function)
        {
            component.OwnedFunctionalAllocation.Add(new ComponentFunctionalAllocation { Id = component.Id + ">" + function.Id, SourceElement = component, TargetElement = function });
        }

        /// <summary>
        /// Adds a state to a region.
        /// </summary>
        /// <typeparam name="T">the type of the state</typeparam>
        /// <param name="state">the state</param>
        /// <param name="name">the name of the state</param>
        /// <param name="owner">the region, or <c>null</c> for the region of the state machine</param>
        /// <returns>the state</returns>
        private T Add<T>(T state, string name, Region? owner = null)
            where T : IAbstractState
        {
            state.Id = "state" + this.counter++;
            state.Name = name;
            (owner ?? this.region).OwnedStates.Add(state);

            return state;
        }

        /// <summary>
        /// Adds a transition between two states to the region of the state machine.
        /// </summary>
        /// <param name="source">the state the transition leaves</param>
        /// <param name="target">the state the transition arrives at</param>
        /// <returns>the transition</returns>
        private StateTransition Connect(IAbstractState source, IAbstractState target)
        {
            var added = new StateTransition { Id = "transition" + this.counter++, Source = source, Target = target };
            this.region.OwnedTransitions.Add(added);

            return added;
        }

        /// <summary>
        /// Adds an event to the data package of the architecture.
        /// </summary>
        /// <param name="name">the name of the event</param>
        /// <returns>the event</returns>
        private ChangeEvent AddEvent(string name)
        {
            var added = new ChangeEvent { Id = "event" + this.counter++, Name = name };
            this.analysis.OwnedDataPkg.OwnedStateEvents.Add(added);

            return added;
        }

        /// <summary>
        /// Adds a functional exchange that leaves a function itself, without a port.
        /// </summary>
        /// <param name="source">the function</param>
        /// <param name="name">the name of the exchange</param>
        /// <returns>the exchange</returns>
        private FunctionalExchange AddExchange(SystemFunction source, string name)
        {
            var added = new FunctionalExchange { Id = "exchange" + this.counter++, Name = name, Source = source };
            source.OwnedFunctionalExchanges.Add(added);

            return added;
        }
    }
}
