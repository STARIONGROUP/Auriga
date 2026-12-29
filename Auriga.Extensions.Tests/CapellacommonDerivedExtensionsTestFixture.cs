// ------------------------------------------------------------------------------------------------
// <copyright file="CapellacommonDerivedExtensionsTestFixture.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Extensions.Tests
{
    using Auriga.Core;
    using Auriga.Model.Capellacommon;
    using Auriga.Model.Ctx;
    using Auriga.Model.Fa;
    using Auriga.Model.La;

    using NUnit.Framework;

    /// <summary>
    /// Tests the derived features of the package <c>capellacommon</c>.
    /// </summary>
    [TestFixture]
    public class CapellacommonDerivedExtensionsTestFixture
    {
        [Test]
        public void Verify_that_the_transitions_and_the_regions_of_a_state_are_found()
        {
            var machine = new StateMachine { Id = "machine" };
            var region = new Region { Id = "region" };
            var other = new Region { Id = "other" };
            var first = new State { Id = "first" };
            var second = new Mode { Id = "second" };
            var transition = new StateTransition { Id = "transition", Source = first, Target = second };
            var loop = new StateTransition { Id = "loop", Source = second, Target = second };
            machine.OwnedRegions.Add(region);
            machine.OwnedRegions.Add(other);
            region.OwnedStates.Add(first);
            region.OwnedStates.Add(second);
            region.OwnedTransitions.Add(transition);
            region.OwnedTransitions.Add(loop);
            other.InvolvedStates.Add(first);

            var index = ModelIndex.Create(machine);

            Assert.Multiple(() =>
            {
                Assert.That(first.QueryOutgoing(index), Is.EqualTo(new[] { transition }));
                Assert.That(first.QueryIncoming(index), Is.Empty);
                Assert.That(second.QueryIncoming(index), Is.EqualTo(new[] { transition, loop }));
                Assert.That(second.QueryOutgoing(index), Is.EqualTo(new[] { loop }));
                Assert.That(first.QueryInvolverRegions(index), Is.EqualTo(new[] { other }));
                Assert.That(second.QueryInvolverRegions(index), Is.Empty);
            });
        }

        [Test]
        public void Verify_that_the_realizations_of_a_state_are_followed()
        {
            var region = new Region { Id = "region" };
            var realizing = new State { Id = "realizing" };
            var realized = new State { Id = "realized" };
            var realization = new AbstractStateRealization { Id = "realization", SourceElement = realizing, TargetElement = realized };
            var dangling = new AbstractStateRealization { Id = "dangling", SourceElement = realizing };
            region.OwnedStates.Add(realizing);
            region.OwnedStates.Add(realized);
            realizing.OwnedAbstractStateRealizations.Add(realization);
            realizing.OwnedAbstractStateRealizations.Add(dangling);

            var index = ModelIndex.Create(region);

            Assert.Multiple(() =>
            {
                Assert.That(realization.QueryRealizedAbstractState(index), Is.SameAs(realized));
                Assert.That(realization.QueryRealizingAbstractState(index), Is.SameAs(realizing));
                Assert.That(dangling.QueryRealizedAbstractState(index), Is.Null);
                Assert.That(new AbstractStateRealization().QueryRealizingAbstractState(index), Is.Null);
                Assert.That(realizing.QueryRealizedAbstractStates(index), Is.EqualTo(new[] { realized }));
                Assert.That(realizing.QueryRealizingAbstractStates(index), Is.Empty);
                Assert.That(realized.QueryRealizingAbstractStates(index), Is.EqualTo(new[] { realizing }));
                Assert.That(realized.QueryRealizedAbstractStates(index), Is.Empty);
            });
        }

        [Test]
        public void Verify_that_the_realizations_of_a_transition_are_followed()
        {
            var region = new Region { Id = "region" };
            var realizing = new StateTransition { Id = "realizing" };
            var realized = new StateTransition { Id = "realized" };
            var realization = new StateTransitionRealization { Id = "realization", SourceElement = realizing, TargetElement = realized };
            region.OwnedTransitions.Add(realizing);
            region.OwnedTransitions.Add(realized);
            realizing.OwnedStateTransitionRealizations.Add(realization);

            var index = ModelIndex.Create(region);

            Assert.Multiple(() =>
            {
                Assert.That(realization.QueryRealizedStateTransition(index), Is.SameAs(realized));
                Assert.That(realization.QueryRealizingStateTransition(index), Is.SameAs(realizing));
                Assert.That(new StateTransitionRealization().QueryRealizedStateTransition(index), Is.Null);
                Assert.That(new StateTransitionRealization().QueryRealizingStateTransition(index), Is.Null);
                Assert.That(realizing.QueryRealizedStateTransitions(index), Is.EqualTo(new[] { realized }));
                Assert.That(realizing.QueryRealizingStateTransitions(index), Is.Empty);
                Assert.That(realized.QueryRealizingStateTransitions(index), Is.EqualTo(new[] { realizing }));
                Assert.That(realized.QueryRealizedStateTransitions(index), Is.Empty);
            });
        }

        [Test]
        public void Verify_that_the_events_of_an_event_realization_are_found()
        {
            var realizing = new ChangeEvent { Id = "realizing" };
            var realized = new TimeEvent { Id = "realized" };
            var realization = new StateEventRealization { Id = "realization", SourceElement = realizing, TargetElement = realized };
            var wrong = new StateEventRealization { Id = "wrong", SourceElement = new State(), TargetElement = new State() };
            realizing.OwnedStateEventRealizations.Add(realization);

            var index = ModelIndex.Create(realizing);

            Assert.Multiple(() =>
            {
                Assert.That(realization.QueryRealizedEvent(index), Is.SameAs(realized));
                Assert.That(realization.QueryRealizingEvent(index), Is.SameAs(realizing));
                Assert.That(wrong.QueryRealizedEvent(index), Is.Null);
                Assert.That(wrong.QueryRealizingEvent(index), Is.Null);
            });
        }

        [Test]
        public void Verify_that_the_capability_realizations_that_involve_an_element_are_found()
        {
            var capability = new CapabilityRealization { Id = "capability" };
            var component = new LogicalComponent { Id = "component" };
            var unused = new LogicalComponent { Id = "unused" };
            var involvement = new CapabilityRealizationInvolvement { Id = "involvement", Involved = component };
            var orphan = new CapabilityRealizationInvolvement { Id = "orphan", Involved = component };
            capability.OwnedCapabilityRealizationInvolvements.Add(involvement);

            var index = ModelIndex.Create(new IAurigaElement[] { capability, orphan, unused });

            Assert.Multiple(() =>
            {
                Assert.That(component.QueryCapabilityRealizationInvolvements(index), Is.EqualTo(new[] { involvement, orphan }));
                Assert.That(component.QueryInvolvingCapabilityRealizations(index), Is.EqualTo(new[] { capability }));
                Assert.That(unused.QueryCapabilityRealizationInvolvements(index), Is.Empty);
                Assert.That(unused.QueryInvolvingCapabilityRealizations(index), Is.Empty);
                Assert.That(involvement.QueryInvolvedCapabilityRealizationInvolvedElement(index), Is.SameAs(component));
                Assert.That(new CapabilityRealizationInvolvement().QueryInvolvedCapabilityRealizationInvolvedElement(index), Is.Null);
            });
        }

        [Test]
        public void Verify_that_the_ends_of_a_generic_trace_are_found()
        {
            var source = new LogicalFunction { Id = "source" };
            var target = new LogicalFunction { Id = "target" };
            var trace = new GenericTrace { Id = "trace", SourceElement = source, TargetElement = target };
            source.OwnedTraces.Add(trace);

            var index = ModelIndex.Create(source);

            Assert.Multiple(() =>
            {
                Assert.That(trace.QuerySource(index), Is.SameAs(source));
                Assert.That(trace.QueryTarget(index), Is.SameAs(target));
                Assert.That(new GenericTrace().QuerySource(index), Is.Null);
                Assert.That(new GenericTrace().QueryTarget(index), Is.Null);
            });
        }

        [Test]
        public void Verify_that_what_is_available_in_a_state_is_found()
        {
            var state = new State { Id = "state" };
            var other = new State { Id = "other" };
            var function = new SystemFunction { Id = "function" };
            var chain = new FunctionalChain { Id = "chain" };
            var capability = new Capability { Id = "capability" };
            function.AvailableInStates.Add(state);
            chain.AvailableInStates.Add(state);
            capability.AvailableInStates.Add(state);

            var index = ModelIndex.Create(new IAurigaElement[] { function, chain, capability, other });

            Assert.Multiple(() =>
            {
                Assert.That(state.QueryAvailableAbstractFunctions(index), Is.EqualTo(new[] { function }));
                Assert.That(state.QueryAvailableFunctionalChains(index), Is.EqualTo(new[] { chain }));
                Assert.That(state.QueryAvailableAbstractCapabilities(index), Is.EqualTo(new[] { capability }));
                Assert.That(other.QueryAvailableAbstractFunctions(index), Is.Empty);
                Assert.That(other.QueryAvailableFunctionalChains(index), Is.Empty);
                Assert.That(other.QueryAvailableAbstractCapabilities(index), Is.Empty);
            });
        }
    }
}
