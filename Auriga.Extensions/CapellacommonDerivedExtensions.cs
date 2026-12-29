// ------------------------------------------------------------------------------------------------
// <copyright file="CapellacommonDerivedExtensions.cs" company="Starion Group S.A.">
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

    using Auriga.Model.Capellacommon;
    using Auriga.Model.Capellacore;
    using Auriga.Model.Fa;
    using Auriga.Model.Interaction;
    using Auriga.Model.La;
    using Auriga.Model.Modellingcore;

    /// <summary>
    /// Calculates the derived features of the package <c>capellacommon</c>. The generated properties for
    /// them are always empty, because Auriga holds a model as it is stored; these queries give what Capella
    /// shows for them.
    /// </summary>
    /// <remarks>
    /// There is one query for each derived feature, named <c>Query</c> and the name of the feature, on the
    /// interface that declares the feature. A feature with many values gives a sequence that is never
    /// <c>null</c>; a feature with one value gives <c>null</c> when there is none.
    /// </remarks>
    public static class CapellacommonDerivedExtensions
    {
        /// <summary>
        /// The transitions that arrive at a state (<c>AbstractState.incoming</c>): those that have it as
        /// their target.
        /// </summary>
        /// <param name="state">the state</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the transitions</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="state"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IStateTransition> QueryIncoming(this IAbstractState state, IModelIndex index)
        {
            Guard.NotNull(state, nameof(state));
            Guard.NotNull(index, nameof(index));

            return index.QueryReferencers<IStateTransition>(state, nameof(IStateTransition.Target));
        }

        /// <summary>
        /// The transitions that leave a state (<c>AbstractState.outgoing</c>): those that have it as their
        /// source.
        /// </summary>
        /// <param name="state">the state</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the transitions</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="state"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IStateTransition> QueryOutgoing(this IAbstractState state, IModelIndex index)
        {
            Guard.NotNull(state, nameof(state));
            Guard.NotNull(index, nameof(index));

            return index.QueryReferencers<IStateTransition>(state, nameof(IStateTransition.Source));
        }

        /// <summary>
        /// The regions that involve a state (<c>AbstractState.involverRegions</c>): those that name it among
        /// their involved states.
        /// </summary>
        /// <param name="state">the state</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the regions</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="state"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IRegion> QueryInvolverRegions(this IAbstractState state, IModelIndex index)
        {
            Guard.NotNull(state, nameof(state));
            Guard.NotNull(index, nameof(index));

            return index.QueryReferencers<IRegion>(state, nameof(IRegion.InvolvedStates));
        }

        /// <summary>
        /// The states a state realizes (<c>AbstractState.realizedAbstractStates</c>): the states at the far
        /// end of the state realizations that leave it.
        /// </summary>
        /// <param name="state">the state</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the realized states</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="state"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IAbstractState> QueryRealizedAbstractStates(this IAbstractState state, IModelIndex index)
        {
            Guard.NotNull(state, nameof(state));
            Guard.NotNull(index, nameof(index));

            return state.QueryOutgoingTraces(index)
                .OfType<IAbstractStateRealization>()
                .Select(realization => realization.QueryRealizedAbstractState(index))
                .OfType<IAbstractState>();
        }

        /// <summary>
        /// The states that realize a state (<c>AbstractState.realizingAbstractStates</c>): the states at the
        /// near end of the state realizations that arrive at it.
        /// </summary>
        /// <param name="state">the state</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the realizing states</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="state"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IAbstractState> QueryRealizingAbstractStates(this IAbstractState state, IModelIndex index)
        {
            Guard.NotNull(state, nameof(state));
            Guard.NotNull(index, nameof(index));

            return state.QueryIncomingTraces(index)
                .OfType<IAbstractStateRealization>()
                .Select(realization => realization.QueryRealizingAbstractState(index))
                .OfType<IAbstractState>();
        }

        /// <summary>
        /// The state a realization points at (<c>AbstractStateRealization.realizedAbstractState</c>): its
        /// target.
        /// </summary>
        /// <param name="realization">the realization</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the target, or <c>null</c> when it is not a state</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="realization"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IAbstractState? QueryRealizedAbstractState(this IAbstractStateRealization realization, IModelIndex index)
        {
            Guard.NotNull(realization, nameof(realization));
            Guard.NotNull(index, nameof(index));

            return realization.TargetElement as IAbstractState;
        }

        /// <summary>
        /// The state a realization starts from (<c>AbstractStateRealization.realizingAbstractState</c>): its
        /// source.
        /// </summary>
        /// <param name="realization">the realization</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the source, or <c>null</c> when it is not a state</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="realization"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IAbstractState? QueryRealizingAbstractState(this IAbstractStateRealization realization, IModelIndex index)
        {
            Guard.NotNull(realization, nameof(realization));
            Guard.NotNull(index, nameof(index));

            return realization.SourceElement as IAbstractState;
        }

        /// <summary>
        /// The involvements of an element in capability realizations
        /// (<c>CapabilityRealizationInvolvedElement.capabilityRealizationInvolvements</c>): the involvements
        /// that name it as the involved element and are made by a capability realization.
        /// </summary>
        /// <param name="element">the element</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the involvements</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="element"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<ICapabilityRealizationInvolvement> QueryCapabilityRealizationInvolvements(this ICapabilityRealizationInvolvedElement element, IModelIndex index)
        {
            Guard.NotNull(element, nameof(element));
            Guard.NotNull(index, nameof(index));

            return InvolvingInvolvementsOf(element, index).OfType<ICapabilityRealizationInvolvement>();
        }

        /// <summary>
        /// The capability realizations that involve an element
        /// (<c>CapabilityRealizationInvolvedElement.involvingCapabilityRealizations</c>): the owners of its
        /// involvements in capability realizations.
        /// </summary>
        /// <param name="element">the element</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the capability realizations</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="element"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<ICapabilityRealization> QueryInvolvingCapabilityRealizations(this ICapabilityRealizationInvolvedElement element, IModelIndex index)
        {
            Guard.NotNull(element, nameof(element));
            Guard.NotNull(index, nameof(index));

            return element.QueryCapabilityRealizationInvolvements(index)
                .Select(involvement => involvement.Container as IInvolverElement)
                .OfType<ICapabilityRealization>();
        }

        /// <summary>
        /// The element a capability realization involves
        /// (<c>CapabilityRealizationInvolvement.involvedCapabilityRealizationInvolvedElement</c>): the
        /// involved element of the involvement.
        /// </summary>
        /// <param name="involvement">the involvement</param>
        /// <param name="index">the index of the model</param>
        /// <returns>
        /// the involved element, or <c>null</c> when it is not one a capability realization can involve
        /// </returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="involvement"/> or <paramref name="index"/> is <c>null</c></exception>
        public static ICapabilityRealizationInvolvedElement? QueryInvolvedCapabilityRealizationInvolvedElement(this ICapabilityRealizationInvolvement involvement, IModelIndex index)
        {
            Guard.NotNull(involvement, nameof(involvement));
            Guard.NotNull(index, nameof(index));

            return involvement.Involved as ICapabilityRealizationInvolvedElement;
        }

        /// <summary>
        /// The element a generic trace starts from (<c>GenericTrace.source</c>): its source element.
        /// </summary>
        /// <param name="trace">the trace</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the source, or <c>null</c> when there is none</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="trace"/> or <paramref name="index"/> is <c>null</c></exception>
        public static ITraceableElement? QuerySource(this IGenericTrace trace, IModelIndex index)
        {
            Guard.NotNull(trace, nameof(trace));
            Guard.NotNull(index, nameof(index));

            return trace.SourceElement;
        }

        /// <summary>
        /// The element a generic trace points at (<c>GenericTrace.target</c>): its target element.
        /// </summary>
        /// <param name="trace">the trace</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the target, or <c>null</c> when there is none</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="trace"/> or <paramref name="index"/> is <c>null</c></exception>
        public static ITraceableElement? QueryTarget(this IGenericTrace trace, IModelIndex index)
        {
            Guard.NotNull(trace, nameof(trace));
            Guard.NotNull(index, nameof(index));

            return trace.TargetElement;
        }

        /// <summary>
        /// The capabilities that are available in a state (<c>State.availableAbstractCapabilities</c>):
        /// those that name it among the states they are available in.
        /// </summary>
        /// <param name="state">the state</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the capabilities</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="state"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IAbstractCapability> QueryAvailableAbstractCapabilities(this IState state, IModelIndex index)
        {
            Guard.NotNull(state, nameof(state));
            Guard.NotNull(index, nameof(index));

            return index.QueryReferencers<IAbstractCapability>(state, nameof(IAbstractCapability.AvailableInStates));
        }

        /// <summary>
        /// The functions that are available in a state (<c>State.availableAbstractFunctions</c>): those that
        /// name it among the states they are available in.
        /// </summary>
        /// <param name="state">the state</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the functions</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="state"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IAbstractFunction> QueryAvailableAbstractFunctions(this IState state, IModelIndex index)
        {
            Guard.NotNull(state, nameof(state));
            Guard.NotNull(index, nameof(index));

            return index.QueryReferencers<IAbstractFunction>(state, nameof(IAbstractFunction.AvailableInStates));
        }

        /// <summary>
        /// The functional chains that are available in a state (<c>State.availableFunctionalChains</c>):
        /// those that name it among the states they are available in.
        /// </summary>
        /// <param name="state">the state</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the functional chains</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="state"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IFunctionalChain> QueryAvailableFunctionalChains(this IState state, IModelIndex index)
        {
            Guard.NotNull(state, nameof(state));
            Guard.NotNull(index, nameof(index));

            return index.QueryReferencers<IFunctionalChain>(state, nameof(IFunctionalChain.AvailableInStates));
        }

        /// <summary>
        /// The event a realization points at (<c>StateEventRealization.realizedEvent</c>): its target.
        /// </summary>
        /// <param name="realization">the realization</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the target, or <c>null</c> when it is not an event of a state machine</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="realization"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IStateEvent? QueryRealizedEvent(this IStateEventRealization realization, IModelIndex index)
        {
            Guard.NotNull(realization, nameof(realization));
            Guard.NotNull(index, nameof(index));

            return realization.TargetElement as IStateEvent;
        }

        /// <summary>
        /// The event a realization starts from (<c>StateEventRealization.realizingEvent</c>): its source.
        /// </summary>
        /// <param name="realization">the realization</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the source, or <c>null</c> when it is not an event of a state machine</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="realization"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IStateEvent? QueryRealizingEvent(this IStateEventRealization realization, IModelIndex index)
        {
            Guard.NotNull(realization, nameof(realization));
            Guard.NotNull(index, nameof(index));

            return realization.SourceElement as IStateEvent;
        }

        /// <summary>
        /// The transitions a transition realizes (<c>StateTransition.realizedStateTransitions</c>): the
        /// transitions at the far end of the transition realizations that leave it.
        /// </summary>
        /// <param name="transition">the transition</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the realized transitions</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="transition"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IStateTransition> QueryRealizedStateTransitions(this IStateTransition transition, IModelIndex index)
        {
            Guard.NotNull(transition, nameof(transition));
            Guard.NotNull(index, nameof(index));

            return transition.QueryOutgoingTraces(index)
                .OfType<IStateTransitionRealization>()
                .Select(realization => realization.QueryRealizedStateTransition(index))
                .OfType<IStateTransition>();
        }

        /// <summary>
        /// The transitions that realize a transition (<c>StateTransition.realizingStateTransitions</c>): the
        /// transitions at the near end of the transition realizations that arrive at it.
        /// </summary>
        /// <param name="transition">the transition</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the realizing transitions</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="transition"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IStateTransition> QueryRealizingStateTransitions(this IStateTransition transition, IModelIndex index)
        {
            Guard.NotNull(transition, nameof(transition));
            Guard.NotNull(index, nameof(index));

            return transition.QueryIncomingTraces(index)
                .OfType<IStateTransitionRealization>()
                .Select(realization => realization.QueryRealizingStateTransition(index))
                .OfType<IStateTransition>();
        }

        /// <summary>
        /// The transition a realization points at (<c>StateTransitionRealization.realizedStateTransition</c>):
        /// its target.
        /// </summary>
        /// <param name="realization">the realization</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the target, or <c>null</c> when it is not a transition</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="realization"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IStateTransition? QueryRealizedStateTransition(this IStateTransitionRealization realization, IModelIndex index)
        {
            Guard.NotNull(realization, nameof(realization));
            Guard.NotNull(index, nameof(index));

            return realization.TargetElement as IStateTransition;
        }

        /// <summary>
        /// The transition a realization starts from
        /// (<c>StateTransitionRealization.realizingStateTransition</c>): its source.
        /// </summary>
        /// <param name="realization">the realization</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the source, or <c>null</c> when it is not a transition</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="realization"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IStateTransition? QueryRealizingStateTransition(this IStateTransitionRealization realization, IModelIndex index)
        {
            Guard.NotNull(realization, nameof(realization));
            Guard.NotNull(index, nameof(index));

            return realization.SourceElement as IStateTransition;
        }

        /// <summary>
        /// The involvements that name an element as the involved one. It stands in for the derived feature
        /// <c>InvolvedElement.involvingInvolvements</c> of the package <c>capellacore</c>.
        /// </summary>
        /// <param name="element">the involved element</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the involvements</returns>
        private static IEnumerable<IInvolvement> InvolvingInvolvementsOf(IInvolvedElement element, IModelIndex index)
        {
            return index.QueryReferencers<IInvolvement>(element, nameof(IInvolvement.Involved));
        }
    }
}
