// ------------------------------------------------------------------------------------------------
// <copyright file="InteractionDerivedExtensionsTestFixture.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Extensions.Tests
{
    using Auriga.Core;
    using Auriga.Model.Cs;
    using Auriga.Model.Ctx;
    using Auriga.Model.Fa;
    using Auriga.Model.Interaction;
    using Auriga.Model.La;

    using NUnit.Framework;

    /// <summary>
    /// Tests the derived features of the package <c>interaction</c>.
    /// </summary>
    [TestFixture]
    public class InteractionDerivedExtensionsTestFixture
    {
        [Test]
        public void Verify_that_the_extensions_of_a_capability_are_followed()
        {
            var extending = new Capability { Id = "extending" };
            var extended = new Capability { Id = "extended" };
            var extend = new AbstractCapabilityExtend { Id = "extend", Extended = extended };
            var open = new AbstractCapabilityExtend { Id = "open" };
            var point = new AbstractCapabilityExtensionPoint { Id = "point" };
            extending.Extends.Add(extend);
            extending.Extends.Add(open);
            extended.AbstractCapabilityExtensionPoints.Add(point);

            var index = ModelIndex.Create(extending);

            Assert.Multiple(() =>
            {
                Assert.That(extending.QueryExtendedAbstractCapabilities(index), Is.EqualTo(new[] { extended }));
                Assert.That(extended.QueryExtendedAbstractCapabilities(index), Is.Empty);
                Assert.That(extended.QueryExtending(index), Is.EqualTo(new[] { extend }));
                Assert.That(extending.QueryExtending(index), Is.Empty);
                Assert.That(extended.QueryExtendingAbstractCapabilities(index), Is.EqualTo(new[] { extending }));
                Assert.That(extending.QueryExtendingAbstractCapabilities(index), Is.Empty);
                Assert.That(extend.QueryExtension(index), Is.SameAs(extending));
                Assert.That(new AbstractCapabilityExtend().QueryExtension(index), Is.Null);
                Assert.That(point.QueryAbstractCapability(index), Is.SameAs(extended));
                Assert.That(new AbstractCapabilityExtensionPoint().QueryAbstractCapability(index), Is.Null);
            });
        }

        [Test]
        public void Verify_that_the_inclusions_of_a_capability_are_followed()
        {
            var including = new Capability { Id = "including" };
            var included = new Capability { Id = "included" };
            var include = new AbstractCapabilityInclude { Id = "include", Included = included };
            including.Includes.Add(include);
            including.Includes.Add(new AbstractCapabilityInclude { Id = "open" });

            var index = ModelIndex.Create(including);

            Assert.Multiple(() =>
            {
                Assert.That(including.QueryIncludedAbstractCapabilities(index), Is.EqualTo(new[] { included }));
                Assert.That(included.QueryIncludedAbstractCapabilities(index), Is.Empty);
                Assert.That(included.QueryIncluding(index), Is.EqualTo(new[] { include }));
                Assert.That(including.QueryIncluding(index), Is.Empty);
                Assert.That(included.QueryIncludingAbstractCapabilities(index), Is.EqualTo(new[] { including }));
                Assert.That(including.QueryIncludingAbstractCapabilities(index), Is.Empty);
                Assert.That(include.QueryInclusion(index), Is.SameAs(including));
                Assert.That(new AbstractCapabilityInclude().QueryInclusion(index), Is.Null);
            });
        }

        [Test]
        public void Verify_that_the_generalizations_of_a_capability_are_followed()
        {
            var specific = new Capability { Id = "specific" };
            var general = new Capability { Id = "general" };
            var generalization = new AbstractCapabilityGeneralization { Id = "generalization", Super = general };
            specific.SuperGeneralizations.Add(generalization);
            specific.SuperGeneralizations.Add(new AbstractCapabilityGeneralization { Id = "open" });

            var index = ModelIndex.Create(specific);

            Assert.Multiple(() =>
            {
                Assert.That(specific.QuerySuper(index), Is.EqualTo(new[] { general }));
                Assert.That(general.QuerySuper(index), Is.Empty);
                Assert.That(general.QuerySubGeneralizations(index), Is.EqualTo(new[] { generalization }));
                Assert.That(specific.QuerySubGeneralizations(index), Is.Empty);
                Assert.That(general.QuerySub(index), Is.EqualTo(new[] { specific }));
                Assert.That(specific.QuerySub(index), Is.Empty);
                Assert.That(generalization.QuerySub(index), Is.SameAs(specific));
                Assert.That(new AbstractCapabilityGeneralization().QuerySub(index), Is.Null);
            });
        }

        [Test]
        public void Verify_that_the_realizations_of_a_capability_are_found()
        {
            var realizing = new CapabilityRealization { Id = "realizing" };
            var realized = new Capability { Id = "realized" };
            var realization = new AbstractCapabilityRealization { Id = "realization", SourceElement = realizing, TargetElement = realized };
            var wrong = new AbstractCapabilityRealization { Id = "wrong", SourceElement = new SystemFunction(), TargetElement = new SystemFunction() };
            realizing.OwnedAbstractCapabilityRealizations.Add(realization);

            var index = ModelIndex.Create(realizing);

            Assert.Multiple(() =>
            {
                Assert.That(realizing.QueryOutgoingCapabilityAllocation(index), Is.EqualTo(new[] { realization }));
                Assert.That(realizing.QueryIncomingCapabilityAllocation(index), Is.Empty);
                Assert.That(realized.QueryIncomingCapabilityAllocation(index), Is.EqualTo(new[] { realization }));
                Assert.That(realized.QueryOutgoingCapabilityAllocation(index), Is.Empty);
                Assert.That(realization.QueryRealizedCapability(index), Is.SameAs(realized));
                Assert.That(realization.QueryRealizingCapability(index), Is.SameAs(realizing));
                Assert.That(wrong.QueryRealizedCapability(index), Is.Null);
                Assert.That(wrong.QueryRealizingCapability(index), Is.Null);
            });
        }

        [Test]
        public void Verify_that_what_a_capability_involves_is_found()
        {
            var capability = new Capability { Id = "capability" };
            var function = new SystemFunction { Id = "function" };
            var chain = new FunctionalChain { Id = "chain" };
            var functionInvolvement = new AbstractFunctionAbstractCapabilityInvolvement { Id = "functionInvolvement", Involved = function };
            var chainInvolvement = new FunctionalChainAbstractCapabilityInvolvement { Id = "chainInvolvement", Involved = chain };
            capability.OwnedAbstractFunctionAbstractCapabilityInvolvements.Add(functionInvolvement);
            capability.OwnedAbstractFunctionAbstractCapabilityInvolvements.Add(new AbstractFunctionAbstractCapabilityInvolvement { Id = "open" });
            capability.OwnedFunctionalChainAbstractCapabilityInvolvements.Add(chainInvolvement);

            var index = ModelIndex.Create(capability);

            Assert.Multiple(() =>
            {
                Assert.That(capability.QueryInvolvedAbstractFunctions(index), Is.EqualTo(new[] { function }));
                Assert.That(capability.QueryInvolvedFunctionalChains(index), Is.EqualTo(new[] { chain }));
                Assert.That(new Capability().QueryInvolvedAbstractFunctions(index), Is.Empty);
                Assert.That(new Capability().QueryInvolvedFunctionalChains(index), Is.Empty);
                Assert.That(functionInvolvement.QueryFunction(index), Is.SameAs(function));
                Assert.That(functionInvolvement.QueryCapability(index), Is.SameAs(capability));
                Assert.That(new AbstractFunctionAbstractCapabilityInvolvement().QueryFunction(index), Is.Null);
                Assert.That(new AbstractFunctionAbstractCapabilityInvolvement().QueryCapability(index), Is.Null);
                Assert.That(chainInvolvement.QueryFunctionalChain(index), Is.SameAs(chain));
                Assert.That(chainInvolvement.QueryCapability(index), Is.SameAs(capability));
                Assert.That(new FunctionalChainAbstractCapabilityInvolvement().QueryFunctionalChain(index), Is.Null);
                Assert.That(new FunctionalChainAbstractCapabilityInvolvement().QueryCapability(index), Is.Null);
            });
        }

        [Test]
        public void Verify_that_the_lifelines_and_the_ends_of_a_scenario_are_found()
        {
            var scenario = new Scenario { Id = "scenario" };
            var sender = new InstanceRole { Id = "sender" };
            var receiver = new InstanceRole { Id = "receiver" };
            var idle = new InstanceRole { Id = "idle" };
            var sending = new MessageEnd { Id = "sending" };
            var receiving = new MessageEnd { Id = "receiving" };
            var finishing = new ExecutionEnd { Id = "finishing" };
            var state = new InteractionState { Id = "state" };
            var message = new SequenceMessage { Id = "message", SendingEnd = sending, ReceivingEnd = receiving };
            var execution = new Execution { Id = "execution", Start = receiving, Finish = finishing };
            var late = new Execution { Id = "late", Finish = finishing };
            sending.CoveredInstanceRoles.Add(sender);
            receiving.CoveredInstanceRoles.Add(receiver);
            finishing.CoveredInstanceRoles.Add(receiver);
            state.CoveredInstanceRoles.Add(sender);
            scenario.OwnedInstanceRoles.Add(sender);
            scenario.OwnedInstanceRoles.Add(receiver);
            scenario.OwnedInstanceRoles.Add(idle);
            scenario.OwnedInteractionFragments.Add(sending);
            scenario.OwnedInteractionFragments.Add(receiving);
            scenario.OwnedInteractionFragments.Add(state);
            scenario.OwnedInteractionFragments.Add(finishing);
            scenario.OwnedMessages.Add(message);
            scenario.OwnedTimeLapses.Add(execution);
            scenario.OwnedTimeLapses.Add(late);

            var index = ModelIndex.Create(scenario);

            Assert.Multiple(() =>
            {
                Assert.That(sending.QueryCovered(index), Is.SameAs(sender));
                Assert.That(new MessageEnd().QueryCovered(index), Is.Null);
                Assert.That(state.QueryCovered(index), Is.SameAs(sender));
                Assert.That(new InteractionState().QueryCovered(index), Is.Null);
                Assert.That(execution.QueryCovered(index), Is.SameAs(receiver));
                Assert.That(late.QueryCovered(index), Is.SameAs(receiver));
                Assert.That(new Execution().QueryCovered(index), Is.Null);
                Assert.That(sender.QueryAbstractEnds(index), Is.EqualTo(new[] { sending }));
                Assert.That(receiver.QueryAbstractEnds(index), Is.EqualTo(new IAbstractEnd[] { receiving, finishing }));
                Assert.That(idle.QueryAbstractEnds(index), Is.Empty);
                Assert.That(new InstanceRole().QueryAbstractEnds(index), Is.Empty);
                Assert.That(finishing.QueryExecution(index), Is.SameAs(execution));
                Assert.That(new ExecutionEnd().QueryExecution(index), Is.Null);
                Assert.That(sending.QueryMessage(index), Is.SameAs(message));
                Assert.That(receiving.QueryMessage(index), Is.SameAs(message));
                Assert.That(new MessageEnd().QueryMessage(index), Is.Null);
            });
        }

        [Test]
        public void Verify_that_the_fragments_and_the_gates_of_a_scenario_are_found()
        {
            var scenario = new Scenario { Id = "scenario" };
            var referenced = new Scenario { Id = "referenced" };
            var start = new FragmentEnd { Id = "start" };
            var finish = new FragmentEnd { Id = "finish" };
            var inside = new FragmentEnd { Id = "inside" };
            var loose = new FragmentEnd { Id = "loose" };
            var operand = new InteractionOperand { Id = "operand" };
            var combined = new CombinedFragment { Id = "combined", Start = start, Finish = finish };
            var use = new InteractionUse { Id = "use", Start = inside, ReferencedScenario = referenced };
            var combinedGate = new Gate { Id = "combinedGate" };
            var useGate = new Gate { Id = "useGate" };
            var nested = new MessageEnd { Id = "nested" };
            var message = new SequenceMessage { Id = "message", ReceivingEnd = nested };
            combined.OwnedGates.Add(combinedGate);
            use.OwnedGates.Add(useGate);
            scenario.OwnedInteractionFragments.Add(start);
            scenario.OwnedInteractionFragments.Add(operand);
            scenario.OwnedInteractionFragments.Add(finish);
            scenario.OwnedInteractionFragments.Add(loose);
            scenario.OwnedTimeLapses.Add(combined);
            scenario.OwnedTimeLapses.Add(use);
            scenario.OwnedTimeLapses.Add(new InteractionUse { Id = "open" });
            scenario.OwnedMessages.Add(message);

            // An operand holds no fragments in the metamodel; the queries step out of one all the same.
            inside.Container = operand;
            nested.Container = operand;

            var index = ModelIndex.Create(scenario);

            Assert.Multiple(() =>
            {
                Assert.That(start.QueryAbstractFragment(index), Is.SameAs(combined));
                Assert.That(finish.QueryAbstractFragment(index), Is.SameAs(combined));
                Assert.That(inside.QueryAbstractFragment(index), Is.SameAs(use));
                Assert.That(loose.QueryAbstractFragment(index), Is.Null);
                Assert.That(new FragmentEnd().QueryAbstractFragment(index), Is.Null);
                Assert.That(nested.QueryMessage(index), Is.SameAs(message));
                Assert.That(combined.QueryExpressionGates(index), Is.EqualTo(new[] { combinedGate }));
                Assert.That(new CombinedFragment().QueryExpressionGates(index), Is.Empty);
                Assert.That(use.QueryActualGates(index), Is.EqualTo(new[] { useGate }));
                Assert.That(new InteractionUse().QueryActualGates(index), Is.Empty);
                Assert.That(scenario.QueryReferencedScenarios(index), Is.EqualTo(new[] { referenced }));
                Assert.That(referenced.QueryReferencedScenarios(index), Is.Empty);
            });
        }

        [Test]
        public void Verify_that_the_realizations_of_a_scenario_are_followed()
        {
            var realizing = new Scenario { Id = "realizing" };
            var realized = new Scenario { Id = "realized" };
            var realization = new ScenarioRealization { Id = "realization", SourceElement = realizing, TargetElement = realized };
            var wrong = new ScenarioRealization { Id = "wrong", SourceElement = new SystemFunction(), TargetElement = new SystemFunction() };
            realizing.OwnedScenarioRealization.Add(realization);

            var index = ModelIndex.Create(realizing);

            Assert.Multiple(() =>
            {
                Assert.That(realization.QueryRealizedScenario(index), Is.SameAs(realized));
                Assert.That(realization.QueryRealizingScenario(index), Is.SameAs(realizing));
                Assert.That(wrong.QueryRealizedScenario(index), Is.Null);
                Assert.That(wrong.QueryRealizingScenario(index), Is.Null);
                Assert.That(realizing.QueryRealizedScenarios(index), Is.EqualTo(new[] { realized }));
                Assert.That(realizing.QueryRealizingScenarios(index), Is.Empty);
                Assert.That(realized.QueryRealizingScenarios(index), Is.EqualTo(new[] { realizing }));
                Assert.That(realized.QueryRealizedScenarios(index), Is.Empty);
            });
        }

        [Test]
        public void Verify_that_what_sends_and_receives_a_message_is_found()
        {
            var scenario = new Scenario { Id = "scenario" };
            var part = new Part { Id = "part" };
            var function = new SystemFunction { Id = "function" };
            var partRole = new InstanceRole { Id = "partRole", RepresentedInstance = part };
            var functionRole = new InstanceRole { Id = "functionRole", RepresentedInstance = function };
            var fromPart = new MessageEnd { Id = "fromPart" };
            var toFunction = new MessageEnd { Id = "toFunction" };
            var fromFunction = new MessageEnd { Id = "fromFunction" };
            var toPart = new MessageEnd { Id = "toPart" };
            var forward = new SequenceMessage { Id = "forward", SendingEnd = fromPart, ReceivingEnd = toFunction };
            var back = new SequenceMessage { Id = "back", SendingEnd = fromFunction, ReceivingEnd = toPart };
            fromPart.CoveredInstanceRoles.Add(partRole);
            toPart.CoveredInstanceRoles.Add(partRole);
            fromFunction.CoveredInstanceRoles.Add(functionRole);
            toFunction.CoveredInstanceRoles.Add(functionRole);
            scenario.OwnedInstanceRoles.Add(partRole);
            scenario.OwnedInstanceRoles.Add(functionRole);
            scenario.OwnedInstanceRoles.Add(new InstanceRole { Id = "empty" });
            scenario.OwnedInteractionFragments.Add(fromPart);
            scenario.OwnedInteractionFragments.Add(toFunction);
            scenario.OwnedInteractionFragments.Add(fromFunction);
            scenario.OwnedInteractionFragments.Add(toPart);
            scenario.OwnedMessages.Add(forward);
            scenario.OwnedMessages.Add(back);

            var index = ModelIndex.Create(new IAurigaElement[] { scenario, part, function });

            Assert.Multiple(() =>
            {
                Assert.That(scenario.QueryContainedParts(index), Is.EqualTo(new[] { part }));
                Assert.That(scenario.QueryContainedFunctions(index), Is.EqualTo(new[] { function }));
                Assert.That(new Scenario().QueryContainedParts(index), Is.Empty);
                Assert.That(new Scenario().QueryContainedFunctions(index), Is.Empty);
                Assert.That(forward.QuerySendingPart(index), Is.SameAs(part));
                Assert.That(forward.QuerySendingFunction(index), Is.Null);
                Assert.That(forward.QueryReceivingFunction(index), Is.SameAs(function));
                Assert.That(forward.QueryReceivingPart(index), Is.Null);
                Assert.That(back.QuerySendingFunction(index), Is.SameAs(function));
                Assert.That(back.QueryReceivingPart(index), Is.SameAs(part));
                Assert.That(new SequenceMessage().QuerySendingPart(index), Is.Null);
                Assert.That(new SequenceMessage().QueryReceivingFunction(index), Is.Null);
            });
        }

        [Test]
        public void Verify_that_the_operation_a_message_invokes_is_found()
        {
            var sentOperation = new FunctionalExchange { Id = "sentOperation" };
            var receivedOperation = new FunctionalExchange { Id = "receivedOperation" };
            var sending = new MessageEnd { Id = "sending", Event = new EventSentOperation { Id = "sent", Operation = sentOperation } };
            var receiving = new MessageEnd { Id = "receiving", Event = new EventReceiptOperation { Id = "received", Operation = receivedOperation } };
            var unknown = new MessageEnd { Id = "unknown", Event = new EventReceiptOperation { Id = "empty" } };
            var both = new SequenceMessage { Id = "both", SendingEnd = sending, ReceivingEnd = receiving };
            var sentOnly = new SequenceMessage { Id = "sentOnly", SendingEnd = sending, ReceivingEnd = new MessageEnd() };
            var withoutOperation = new SequenceMessage { Id = "withoutOperation", SendingEnd = sending, ReceivingEnd = unknown };

            var index = ModelIndex.Create(both);

            Assert.Multiple(() =>
            {
                Assert.That(both.QueryInvokedOperation(index), Is.SameAs(receivedOperation));
                Assert.That(sentOnly.QueryInvokedOperation(index), Is.SameAs(sentOperation));
                Assert.That(withoutOperation.QueryInvokedOperation(index), Is.Null);
                Assert.That(new SequenceMessage().QueryInvokedOperation(index), Is.Null);
            });
        }
    }
}
