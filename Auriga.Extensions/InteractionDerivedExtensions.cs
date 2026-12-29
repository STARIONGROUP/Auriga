// ------------------------------------------------------------------------------------------------
// <copyright file="InteractionDerivedExtensions.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Extensions
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    using Auriga.Model.Capellacore;
    using Auriga.Model.Cs;
    using Auriga.Model.Fa;
    using Auriga.Model.Information;
    using Auriga.Model.Interaction;

    /// <summary>
    /// Calculates the derived features of the package <c>interaction</c>. The generated properties for them
    /// are always empty, because Auriga holds a model as it is stored; these queries give what Capella shows
    /// for them.
    /// </summary>
    /// <remarks>
    /// There is one query for each derived feature, named <c>Query</c> and the name of the feature, on the
    /// interface that declares the feature. A feature with many values gives a sequence that is never
    /// <c>null</c>; a feature with one value gives <c>null</c> when there is none.
    /// </remarks>
    public static class InteractionDerivedExtensions
    {
        /// <summary>
        /// The capabilities a capability extends (<c>AbstractCapability.extendedAbstractCapabilities</c>):
        /// the extended capability of each extension it owns.
        /// </summary>
        /// <param name="capability">the capability</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the extended capabilities</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="capability"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IAbstractCapability> QueryExtendedAbstractCapabilities(this IAbstractCapability capability, IModelIndex index)
        {
            Guard.NotNull(capability, nameof(capability));
            Guard.NotNull(index, nameof(index));

            return capability.Extends.Select(extend => extend.Extended).OfType<IAbstractCapability>();
        }

        /// <summary>
        /// The extensions that extend a capability (<c>AbstractCapability.extending</c>): those that have it
        /// as their extended capability.
        /// </summary>
        /// <param name="capability">the capability</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the extensions</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="capability"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IAbstractCapabilityExtend> QueryExtending(this IAbstractCapability capability, IModelIndex index)
        {
            Guard.NotNull(capability, nameof(capability));
            Guard.NotNull(index, nameof(index));

            return index.QueryReferencers<IAbstractCapabilityExtend>(capability, nameof(IAbstractCapabilityExtend.Extended));
        }

        /// <summary>
        /// The capabilities that extend a capability (<c>AbstractCapability.extendingAbstractCapabilities</c>):
        /// the owner of each extension that has it as its extended capability.
        /// </summary>
        /// <param name="capability">the capability</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the extending capabilities</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="capability"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IAbstractCapability> QueryExtendingAbstractCapabilities(this IAbstractCapability capability, IModelIndex index)
        {
            Guard.NotNull(capability, nameof(capability));
            Guard.NotNull(index, nameof(index));

            return capability.QueryExtending(index).Select(extend => extend.QueryExtension(index)).OfType<IAbstractCapability>();
        }

        /// <summary>
        /// The capabilities a capability includes (<c>AbstractCapability.includedAbstractCapabilities</c>):
        /// the included capability of each inclusion it owns.
        /// </summary>
        /// <param name="capability">the capability</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the included capabilities</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="capability"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IAbstractCapability> QueryIncludedAbstractCapabilities(this IAbstractCapability capability, IModelIndex index)
        {
            Guard.NotNull(capability, nameof(capability));
            Guard.NotNull(index, nameof(index));

            return capability.Includes.Select(include => include.Included).OfType<IAbstractCapability>();
        }

        /// <summary>
        /// The inclusions that include a capability (<c>AbstractCapability.including</c>): those that have it
        /// as their included capability.
        /// </summary>
        /// <param name="capability">the capability</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the inclusions</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="capability"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IAbstractCapabilityInclude> QueryIncluding(this IAbstractCapability capability, IModelIndex index)
        {
            Guard.NotNull(capability, nameof(capability));
            Guard.NotNull(index, nameof(index));

            return index.QueryReferencers<IAbstractCapabilityInclude>(capability, nameof(IAbstractCapabilityInclude.Included));
        }

        /// <summary>
        /// The capabilities that include a capability (<c>AbstractCapability.includingAbstractCapabilities</c>):
        /// the owner of each inclusion that has it as its included capability.
        /// </summary>
        /// <param name="capability">the capability</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the including capabilities</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="capability"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IAbstractCapability> QueryIncludingAbstractCapabilities(this IAbstractCapability capability, IModelIndex index)
        {
            Guard.NotNull(capability, nameof(capability));
            Guard.NotNull(index, nameof(index));

            return capability.QueryIncluding(index).Select(include => include.QueryInclusion(index)).OfType<IAbstractCapability>();
        }

        /// <summary>
        /// The capability realizations that arrive at a capability
        /// (<c>AbstractCapability.incomingCapabilityAllocation</c>): the traces of that kind that have it as
        /// their target.
        /// </summary>
        /// <param name="capability">the capability</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the capability realizations</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="capability"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IAbstractCapabilityRealization> QueryIncomingCapabilityAllocation(this IAbstractCapability capability, IModelIndex index)
        {
            Guard.NotNull(capability, nameof(capability));
            Guard.NotNull(index, nameof(index));

            return capability.QueryIncomingTraces(index).OfType<IAbstractCapabilityRealization>();
        }

        /// <summary>
        /// The capability realizations that leave a capability
        /// (<c>AbstractCapability.outgoingCapabilityAllocation</c>): the traces of that kind that have it as
        /// their source.
        /// </summary>
        /// <param name="capability">the capability</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the capability realizations</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="capability"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IAbstractCapabilityRealization> QueryOutgoingCapabilityAllocation(this IAbstractCapability capability, IModelIndex index)
        {
            Guard.NotNull(capability, nameof(capability));
            Guard.NotNull(index, nameof(index));

            return capability.QueryOutgoingTraces(index).OfType<IAbstractCapabilityRealization>();
        }

        /// <summary>
        /// The functions a capability involves (<c>AbstractCapability.involvedAbstractFunctions</c>): the
        /// function of each function involvement it owns.
        /// </summary>
        /// <param name="capability">the capability</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the functions</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="capability"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IAbstractFunction> QueryInvolvedAbstractFunctions(this IAbstractCapability capability, IModelIndex index)
        {
            Guard.NotNull(capability, nameof(capability));
            Guard.NotNull(index, nameof(index));

            return InvolvedInvolvementsOf(capability)
                .OfType<IAbstractFunctionAbstractCapabilityInvolvement>()
                .Select(involvement => involvement.QueryFunction(index))
                .OfType<IAbstractFunction>();
        }

        /// <summary>
        /// The functional chains a capability involves (<c>AbstractCapability.involvedFunctionalChains</c>):
        /// the functional chain of each functional chain involvement it owns.
        /// </summary>
        /// <param name="capability">the capability</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the functional chains</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="capability"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IFunctionalChain> QueryInvolvedFunctionalChains(this IAbstractCapability capability, IModelIndex index)
        {
            Guard.NotNull(capability, nameof(capability));
            Guard.NotNull(index, nameof(index));

            return InvolvedInvolvementsOf(capability)
                .OfType<IFunctionalChainAbstractCapabilityInvolvement>()
                .Select(involvement => involvement.QueryFunctionalChain(index))
                .OfType<IFunctionalChain>();
        }

        /// <summary>
        /// The capabilities that specialize a capability (<c>AbstractCapability.sub</c>): the owner of each
        /// generalization that has it as its general capability.
        /// </summary>
        /// <param name="capability">the capability</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the more specific capabilities</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="capability"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IAbstractCapability> QuerySub(this IAbstractCapability capability, IModelIndex index)
        {
            Guard.NotNull(capability, nameof(capability));
            Guard.NotNull(index, nameof(index));

            return capability.QuerySubGeneralizations(index).Select(generalization => generalization.QuerySub(index)).OfType<IAbstractCapability>();
        }

        /// <summary>
        /// The generalizations towards a capability (<c>AbstractCapability.subGeneralizations</c>): those
        /// that have it as their general capability.
        /// </summary>
        /// <param name="capability">the capability</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the generalizations</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="capability"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IAbstractCapabilityGeneralization> QuerySubGeneralizations(this IAbstractCapability capability, IModelIndex index)
        {
            Guard.NotNull(capability, nameof(capability));
            Guard.NotNull(index, nameof(index));

            return index.QueryReferencers<IAbstractCapabilityGeneralization>(capability, nameof(IAbstractCapabilityGeneralization.Super));
        }

        /// <summary>
        /// The capabilities a capability specializes (<c>AbstractCapability.super</c>): the general
        /// capability of each generalization it owns.
        /// </summary>
        /// <param name="capability">the capability</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the more general capabilities</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="capability"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IAbstractCapability> QuerySuper(this IAbstractCapability capability, IModelIndex index)
        {
            Guard.NotNull(capability, nameof(capability));
            Guard.NotNull(index, nameof(index));

            return capability.SuperGeneralizations.Select(generalization => generalization.Super).OfType<IAbstractCapability>();
        }

        /// <summary>
        /// The capability that extends another one (<c>AbstractCapabilityExtend.extension</c>): the container
        /// of the extension.
        /// </summary>
        /// <param name="extend">the extension</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the container, or <c>null</c> when it is not a capability</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="extend"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IAbstractCapability? QueryExtension(this IAbstractCapabilityExtend extend, IModelIndex index)
        {
            Guard.NotNull(extend, nameof(extend));
            Guard.NotNull(index, nameof(index));

            return extend.Container as IAbstractCapability;
        }

        /// <summary>
        /// The capability an extension point belongs to
        /// (<c>AbstractCapabilityExtensionPoint.abstractCapability</c>): its container.
        /// </summary>
        /// <param name="extensionPoint">the extension point</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the container, or <c>null</c> when it is not a capability</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="extensionPoint"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IAbstractCapability? QueryAbstractCapability(this IAbstractCapabilityExtensionPoint extensionPoint, IModelIndex index)
        {
            Guard.NotNull(extensionPoint, nameof(extensionPoint));
            Guard.NotNull(index, nameof(index));

            return extensionPoint.Container as IAbstractCapability;
        }

        /// <summary>
        /// The capability that specializes another one (<c>AbstractCapabilityGeneralization.sub</c>): the
        /// container of the generalization.
        /// </summary>
        /// <param name="generalization">the generalization</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the container, or <c>null</c> when it is not a capability</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="generalization"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IAbstractCapability? QuerySub(this IAbstractCapabilityGeneralization generalization, IModelIndex index)
        {
            Guard.NotNull(generalization, nameof(generalization));
            Guard.NotNull(index, nameof(index));

            return generalization.Container as IAbstractCapability;
        }

        /// <summary>
        /// The capability that includes another one (<c>AbstractCapabilityInclude.inclusion</c>): the
        /// container of the inclusion.
        /// </summary>
        /// <param name="include">the inclusion</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the container, or <c>null</c> when it is not a capability</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="include"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IAbstractCapability? QueryInclusion(this IAbstractCapabilityInclude include, IModelIndex index)
        {
            Guard.NotNull(include, nameof(include));
            Guard.NotNull(index, nameof(index));

            return include.Container as IAbstractCapability;
        }

        /// <summary>
        /// The capability a realization points at (<c>AbstractCapabilityRealization.realizedCapability</c>):
        /// its target.
        /// </summary>
        /// <param name="realization">the realization</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the target, or <c>null</c> when it is not a capability</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="realization"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IAbstractCapability? QueryRealizedCapability(this IAbstractCapabilityRealization realization, IModelIndex index)
        {
            Guard.NotNull(realization, nameof(realization));
            Guard.NotNull(index, nameof(index));

            return realization.TargetElement as IAbstractCapability;
        }

        /// <summary>
        /// The capability a realization starts from (<c>AbstractCapabilityRealization.realizingCapability</c>):
        /// its source.
        /// </summary>
        /// <param name="realization">the realization</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the source, or <c>null</c> when it is not a capability</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="realization"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IAbstractCapability? QueryRealizingCapability(this IAbstractCapabilityRealization realization, IModelIndex index)
        {
            Guard.NotNull(realization, nameof(realization));
            Guard.NotNull(index, nameof(index));

            return realization.SourceElement as IAbstractCapability;
        }

        /// <summary>
        /// The lifeline an end is on (<c>AbstractEnd.covered</c>): the first of the instance roles it covers.
        /// </summary>
        /// <param name="end">the end</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the instance role, or <c>null</c> when the end covers none</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="end"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IInstanceRole? QueryCovered(this IAbstractEnd end, IModelIndex index)
        {
            Guard.NotNull(end, nameof(end));
            Guard.NotNull(index, nameof(index));

            return FirstCoveredOf(end);
        }

        /// <summary>
        /// The capability that involves a function
        /// (<c>AbstractFunctionAbstractCapabilityInvolvement.capability</c>): the container of the
        /// involvement.
        /// </summary>
        /// <param name="involvement">the involvement</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the container, or <c>null</c> when it is not a capability</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="involvement"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IAbstractCapability? QueryCapability(this IAbstractFunctionAbstractCapabilityInvolvement involvement, IModelIndex index)
        {
            Guard.NotNull(involvement, nameof(involvement));
            Guard.NotNull(index, nameof(index));

            return involvement.Container as IAbstractCapability;
        }

        /// <summary>
        /// The function a capability involves (<c>AbstractFunctionAbstractCapabilityInvolvement.function</c>):
        /// the involved element of the involvement.
        /// </summary>
        /// <param name="involvement">the involvement</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the involved element, or <c>null</c> when it is not a function</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="involvement"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IAbstractFunction? QueryFunction(this IAbstractFunctionAbstractCapabilityInvolvement involvement, IModelIndex index)
        {
            Guard.NotNull(involvement, nameof(involvement));
            Guard.NotNull(index, nameof(index));

            return involvement.Involved as IAbstractFunction;
        }

        /// <summary>
        /// The gates of a combined fragment (<c>CombinedFragment.expressionGates</c>): the gates it owns.
        /// </summary>
        /// <param name="fragment">the combined fragment</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the gates</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="fragment"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IGate> QueryExpressionGates(this ICombinedFragment fragment, IModelIndex index)
        {
            Guard.NotNull(fragment, nameof(fragment));
            Guard.NotNull(index, nameof(index));

            return fragment.OwnedGates.ToList();
        }

        /// <summary>
        /// The lifeline an execution is on (<c>Execution.covered</c>): the first instance role that its
        /// start covers, or else the first that its finish covers.
        /// </summary>
        /// <param name="execution">the execution</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the instance role, or <c>null</c> when neither end covers one</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="execution"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IInstanceRole? QueryCovered(this IExecution execution, IModelIndex index)
        {
            Guard.NotNull(execution, nameof(execution));
            Guard.NotNull(index, nameof(index));

            return FirstCoveredOf(execution.Start) ?? FirstCoveredOf(execution.Finish);
        }

        /// <summary>
        /// The execution an end belongs to (<c>ExecutionEnd.execution</c>): the first execution of the
        /// scenario that holds the end which starts or finishes with it.
        /// </summary>
        /// <param name="end">the end</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the execution, or <c>null</c> when a scenario does not hold the end or has no such execution</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="end"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IExecution? QueryExecution(this IExecutionEnd end, IModelIndex index)
        {
            Guard.NotNull(end, nameof(end));
            Guard.NotNull(index, nameof(index));

            return TimeLapsesAt(end.Container as IScenario, end).OfType<IExecution>().FirstOrDefault();
        }

        /// <summary>
        /// The fragment an end belongs to (<c>FragmentEnd.abstractFragment</c>): the first combined fragment
        /// or interaction use of the scenario around the end which starts or finishes with it.
        /// </summary>
        /// <param name="end">the end</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the fragment, or <c>null</c> when no scenario is found or it has no such fragment</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="end"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IAbstractFragment? QueryAbstractFragment(this IFragmentEnd end, IModelIndex index)
        {
            Guard.NotNull(end, nameof(end));
            Guard.NotNull(index, nameof(index));

            return TimeLapsesAt(ScenarioAround(end), end).OfType<IAbstractFragment>().FirstOrDefault();
        }

        /// <summary>
        /// The capability that involves a functional chain
        /// (<c>FunctionalChainAbstractCapabilityInvolvement.capability</c>): the container of the
        /// involvement.
        /// </summary>
        /// <param name="involvement">the involvement</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the container, or <c>null</c> when it is not a capability</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="involvement"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IAbstractCapability? QueryCapability(this IFunctionalChainAbstractCapabilityInvolvement involvement, IModelIndex index)
        {
            Guard.NotNull(involvement, nameof(involvement));
            Guard.NotNull(index, nameof(index));

            return involvement.Container as IAbstractCapability;
        }

        /// <summary>
        /// The functional chain a capability involves
        /// (<c>FunctionalChainAbstractCapabilityInvolvement.functionalChain</c>): the involved element of the
        /// involvement.
        /// </summary>
        /// <param name="involvement">the involvement</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the involved element, or <c>null</c> when it is not a functional chain</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="involvement"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IFunctionalChain? QueryFunctionalChain(this IFunctionalChainAbstractCapabilityInvolvement involvement, IModelIndex index)
        {
            Guard.NotNull(involvement, nameof(involvement));
            Guard.NotNull(index, nameof(index));

            return involvement.Involved as IFunctionalChain;
        }

        /// <summary>
        /// The ends on a lifeline (<c>InstanceRole.abstractEnds</c>): the ends among the fragments of the
        /// scenario that holds the instance role which are on it.
        /// </summary>
        /// <param name="role">the instance role</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the ends, in the order of the scenario</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="role"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IAbstractEnd> QueryAbstractEnds(this IInstanceRole role, IModelIndex index)
        {
            Guard.NotNull(role, nameof(role));
            Guard.NotNull(index, nameof(index));

            if (!(role.Container is IScenario scenario))
            {
                return Enumerable.Empty<IAbstractEnd>();
            }

            return scenario.OwnedInteractionFragments
                .OfType<IAbstractEnd>()
                .Where(end => ReferenceEquals(end.QueryCovered(index), role));
        }

        /// <summary>
        /// The lifeline a state fragment is on (<c>InteractionState.covered</c>): the first of the instance
        /// roles it covers.
        /// </summary>
        /// <param name="state">the state fragment</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the instance role, or <c>null</c> when it covers none</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="state"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IInstanceRole? QueryCovered(this IInteractionState state, IModelIndex index)
        {
            Guard.NotNull(state, nameof(state));
            Guard.NotNull(index, nameof(index));

            return FirstCoveredOf(state);
        }

        /// <summary>
        /// The gates of an interaction use (<c>InteractionUse.actualGates</c>): the gates it owns.
        /// </summary>
        /// <param name="use">the interaction use</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the gates</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="use"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IGate> QueryActualGates(this IInteractionUse use, IModelIndex index)
        {
            Guard.NotNull(use, nameof(use));
            Guard.NotNull(index, nameof(index));

            return use.OwnedGates.ToList();
        }

        /// <summary>
        /// The message an end belongs to (<c>MessageEnd.message</c>): the first message of the scenario
        /// around the end that is sent or received at it.
        /// </summary>
        /// <param name="end">the end</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the message, or <c>null</c> when no scenario is found or it has no such message</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="end"/> or <paramref name="index"/> is <c>null</c></exception>
        public static ISequenceMessage? QueryMessage(this IMessageEnd end, IModelIndex index)
        {
            Guard.NotNull(end, nameof(end));
            Guard.NotNull(index, nameof(index));

            return ScenarioAround(end)?.OwnedMessages
                .FirstOrDefault(message => ReferenceEquals(message.SendingEnd, end) || ReferenceEquals(message.ReceivingEnd, end));
        }

        /// <summary>
        /// The functions that take part in a scenario (<c>Scenario.containedFunctions</c>): what its instance
        /// roles stand for, where that is a function.
        /// </summary>
        /// <param name="scenario">the scenario</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the functions, one for each instance role</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="scenario"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IAbstractFunction> QueryContainedFunctions(this IScenario scenario, IModelIndex index)
        {
            Guard.NotNull(scenario, nameof(scenario));
            Guard.NotNull(index, nameof(index));

            return scenario.OwnedInstanceRoles.Select(role => role.RepresentedInstance).OfType<IAbstractFunction>();
        }

        /// <summary>
        /// The parts that take part in a scenario (<c>Scenario.containedParts</c>): what its instance roles
        /// stand for, where that is a part.
        /// </summary>
        /// <param name="scenario">the scenario</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the parts, one for each instance role</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="scenario"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IPart> QueryContainedParts(this IScenario scenario, IModelIndex index)
        {
            Guard.NotNull(scenario, nameof(scenario));
            Guard.NotNull(index, nameof(index));

            return scenario.OwnedInstanceRoles.Select(role => role.RepresentedInstance).OfType<IPart>();
        }

        /// <summary>
        /// The scenarios a scenario realizes (<c>Scenario.realizedScenarios</c>): the scenarios at the far
        /// end of the scenario realizations that leave it.
        /// </summary>
        /// <param name="scenario">the scenario</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the realized scenarios</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="scenario"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IScenario> QueryRealizedScenarios(this IScenario scenario, IModelIndex index)
        {
            Guard.NotNull(scenario, nameof(scenario));
            Guard.NotNull(index, nameof(index));

            return scenario.QueryOutgoingTraces(index)
                .OfType<IScenarioRealization>()
                .Select(realization => realization.QueryRealizedScenario(index))
                .OfType<IScenario>();
        }

        /// <summary>
        /// The scenarios that realize a scenario (<c>Scenario.realizingScenarios</c>): the scenarios at the
        /// near end of the scenario realizations that arrive at it.
        /// </summary>
        /// <param name="scenario">the scenario</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the realizing scenarios</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="scenario"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IScenario> QueryRealizingScenarios(this IScenario scenario, IModelIndex index)
        {
            Guard.NotNull(scenario, nameof(scenario));
            Guard.NotNull(index, nameof(index));

            return scenario.QueryIncomingTraces(index)
                .OfType<IScenarioRealization>()
                .Select(realization => realization.QueryRealizingScenario(index))
                .OfType<IScenario>();
        }

        /// <summary>
        /// The scenarios a scenario refers to (<c>Scenario.referencedScenarios</c>): the scenario of each
        /// interaction use it owns.
        /// </summary>
        /// <param name="scenario">the scenario</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the scenarios, one for each interaction use that refers to one</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="scenario"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IScenario> QueryReferencedScenarios(this IScenario scenario, IModelIndex index)
        {
            Guard.NotNull(scenario, nameof(scenario));
            Guard.NotNull(index, nameof(index));

            return scenario.OwnedTimeLapses
                .OfType<IInteractionUse>()
                .Select(use => use.ReferencedScenario)
                .OfType<IScenario>();
        }

        /// <summary>
        /// The scenario a realization points at (<c>ScenarioRealization.realizedScenario</c>): its target.
        /// </summary>
        /// <param name="realization">the realization</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the target, or <c>null</c> when it is not a scenario</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="realization"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IScenario? QueryRealizedScenario(this IScenarioRealization realization, IModelIndex index)
        {
            Guard.NotNull(realization, nameof(realization));
            Guard.NotNull(index, nameof(index));

            return realization.TargetElement as IScenario;
        }

        /// <summary>
        /// The scenario a realization starts from (<c>ScenarioRealization.realizingScenario</c>): its source.
        /// </summary>
        /// <param name="realization">the realization</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the source, or <c>null</c> when it is not a scenario</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="realization"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IScenario? QueryRealizingScenario(this IScenarioRealization realization, IModelIndex index)
        {
            Guard.NotNull(realization, nameof(realization));
            Guard.NotNull(index, nameof(index));

            return realization.SourceElement as IScenario;
        }

        /// <summary>
        /// The operation a message invokes (<c>SequenceMessage.invokedOperation</c>): the operation of the
        /// event at its receiving end when that is the receipt of an operation, or else the operation of the
        /// event at its sending end when that is the sending of an operation.
        /// </summary>
        /// <remarks>
        /// A receipt event without an operation ends the search: the sending end is not looked at then.
        /// </remarks>
        /// <param name="message">the message</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the operation, or <c>null</c> when there is none</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="message"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IAbstractEventOperation? QueryInvokedOperation(this ISequenceMessage message, IModelIndex index)
        {
            Guard.NotNull(message, nameof(message));
            Guard.NotNull(index, nameof(index));

            if (message.ReceivingEnd?.Event is IEventReceiptOperation receipt)
            {
                return receipt.Operation;
            }

            return message.SendingEnd?.Event is IEventSentOperation sent ? sent.Operation : null;
        }

        /// <summary>
        /// The function that receives a message (<c>SequenceMessage.receivingFunction</c>): what the lifeline
        /// of its receiving end stands for.
        /// </summary>
        /// <param name="message">the message</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the function, or <c>null</c> when the lifeline does not stand for a function</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="message"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IAbstractFunction? QueryReceivingFunction(this ISequenceMessage message, IModelIndex index)
        {
            Guard.NotNull(message, nameof(message));
            Guard.NotNull(index, nameof(index));

            return InstanceAt(message.ReceivingEnd, index) as IAbstractFunction;
        }

        /// <summary>
        /// The part that receives a message (<c>SequenceMessage.receivingPart</c>): what the lifeline of its
        /// receiving end stands for.
        /// </summary>
        /// <param name="message">the message</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the part, or <c>null</c> when the lifeline does not stand for a part</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="message"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IPart? QueryReceivingPart(this ISequenceMessage message, IModelIndex index)
        {
            Guard.NotNull(message, nameof(message));
            Guard.NotNull(index, nameof(index));

            return InstanceAt(message.ReceivingEnd, index) as IPart;
        }

        /// <summary>
        /// The function that sends a message (<c>SequenceMessage.sendingFunction</c>): what the lifeline of
        /// its sending end stands for.
        /// </summary>
        /// <param name="message">the message</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the function, or <c>null</c> when the lifeline does not stand for a function</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="message"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IAbstractFunction? QuerySendingFunction(this ISequenceMessage message, IModelIndex index)
        {
            Guard.NotNull(message, nameof(message));
            Guard.NotNull(index, nameof(index));

            return InstanceAt(message.SendingEnd, index) as IAbstractFunction;
        }

        /// <summary>
        /// The part that sends a message (<c>SequenceMessage.sendingPart</c>): what the lifeline of its
        /// sending end stands for.
        /// </summary>
        /// <param name="message">the message</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the part, or <c>null</c> when the lifeline does not stand for a part</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="message"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IPart? QuerySendingPart(this ISequenceMessage message, IModelIndex index)
        {
            Guard.NotNull(message, nameof(message));
            Guard.NotNull(index, nameof(index));

            return InstanceAt(message.SendingEnd, index) as IPart;
        }

        /// <summary>
        /// The first instance role a fragment covers.
        /// </summary>
        /// <param name="fragment">the fragment, which may be <c>null</c></param>
        /// <returns>the instance role, or <c>null</c> when there is no fragment or it covers none</returns>
        private static IInstanceRole? FirstCoveredOf(IInteractionFragment? fragment)
        {
            return fragment?.CoveredInstanceRoles.FirstOrDefault();
        }

        /// <summary>
        /// What the lifeline of the end of a message stands for.
        /// </summary>
        /// <param name="end">the end, which may be <c>null</c></param>
        /// <param name="index">the index of the model</param>
        /// <returns>the instance, or <c>null</c> when there is no end, no lifeline or no instance</returns>
        private static IAbstractInstance? InstanceAt(IMessageEnd? end, IModelIndex index)
        {
            return end?.QueryCovered(index)?.RepresentedInstance;
        }

        /// <summary>
        /// The scenario around an end: its container, after stepping out of an operand and then out of a
        /// combined fragment when the end is inside one.
        /// </summary>
        /// <param name="end">the end</param>
        /// <returns>the scenario, or <c>null</c> when what is found is not a scenario</returns>
        private static IScenario? ScenarioAround(IInteractionFragment end)
        {
            var owner = end.Container;

            if (owner is IInteractionOperand)
            {
                owner = owner.Container;
            }

            if (owner is ICombinedFragment)
            {
                owner = owner.Container;
            }

            return owner as IScenario;
        }

        /// <summary>
        /// The time lapses of a scenario that start or finish with a fragment.
        /// </summary>
        /// <param name="scenario">the scenario, which may be <c>null</c></param>
        /// <param name="fragment">the fragment</param>
        /// <returns>the time lapses, in the order of the scenario; none when there is no scenario</returns>
        private static IEnumerable<ITimeLapse> TimeLapsesAt(IScenario? scenario, IInteractionFragment fragment)
        {
            if (scenario == null)
            {
                return Enumerable.Empty<ITimeLapse>();
            }

            return scenario.OwnedTimeLapses.Where(lapse => ReferenceEquals(lapse.Start, fragment) || ReferenceEquals(lapse.Finish, fragment));
        }

        /// <summary>
        /// The involvements an element makes: those among the elements it contains. It stands in for the
        /// derived feature <c>InvolverElement.involvedInvolvements</c> of the package <c>capellacore</c>.
        /// </summary>
        /// <param name="element">the element that involves others</param>
        /// <returns>the involvements</returns>
        private static IEnumerable<IInvolvement> InvolvedInvolvementsOf(IInvolverElement element)
        {
            return element.QueryContainedElements().OfType<IInvolvement>();
        }
    }
}
