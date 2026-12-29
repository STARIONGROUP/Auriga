// ------------------------------------------------------------------------------------------------
// <copyright file="StateMachineTransitionRules.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Rules.TransitionComponents
{
    using System.Collections.Generic;
    using System.Linq;

    using Auriga.Extensions;
    using Auriga.Model.Capellacommon;
    using Auriga.Validation.Rules.Common;
    using Auriga.Validation.Rules.TransitionDataflows;

    /// <summary>
    /// The checks of the category <c>transition/consistency/state_machines</c>: whether a transition that
    /// realizes one of the previous engineering level joins the states that realize the ends of that
    /// transition, and whether a region has at most one history state of a kind.
    /// </summary>
    public sealed class StateMachineTransitionRules : RuleChecker
    {
        /// <summary>
        /// TC_SM_01: the source and the target of a transition that has a trace to a transition of the
        /// previous level have a trace to the source and the target of that transition. A state of a file
        /// that is not loaded has no trace and no trace arrives at it.
        /// </summary>
        /// <param name="element">the transition</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("TC_SM_01")]
        public IEnumerable<Violation> CheckTransitionEndsRealizeEndsOfRealizedTransition(IStateTransition element, IValidationContext context)
        {
            var index = context.Index;
            var previousTransitions = element.QueryTraceTargets<IStateTransition>(index);
            var source = element.QueryEnd(nameof(IStateTransition.Source), element.Source);
            var target = element.QueryEnd(nameof(IStateTransition.Target), element.Target);
            var sourceFollows = true;
            var targetFollows = true;

            // as in Capella, the last realized transition that has the end decides
            foreach (var previous in previousTransitions)
            {
                var previousSource = previous.QueryEnd(nameof(IStateTransition.Source), previous.Source);
                var previousTarget = previous.QueryEnd(nameof(IStateTransition.Target), previous.Target);

                if (!source.IsAbsent && !previousSource.IsAbsent)
                {
                    sourceFollows = TransitionDataflowsHelpers.IsTracedTo(element.Source, previous.Source, index);
                }

                if (!target.IsAbsent && !previousTarget.IsAbsent)
                {
                    targetFollows = TransitionDataflowsHelpers.IsTracedTo(element.Target, previous.Target, index);
                }
            }

            if (!sourceFollows || !targetFollows)
            {
                yield return Violation(element, $"The source and the target of {element.Describe()} do not both realize the source and the target of the transition of the previous level that it realizes.", previousTransitions.ToArray());
            }
        }

        /// <summary>
        /// TC_SM_02: a region has at most one deep history state and at most one shallow history state.
        /// </summary>
        /// <param name="element">the region</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("TC_SM_02")]
        public IEnumerable<Violation> CheckRegionHasOneHistoryStateOfAKind(IRegion element, IValidationContext context)
        {
            if (element.OwnedStates.OfType<IDeepHistoryPseudoState>().Count() > 1 || element.OwnedStates.OfType<IShallowHistoryPseudoState>().Count() > 1)
            {
                yield return Violation(element, $"{element.Describe()} has more than one history state of the same kind.");
            }
        }
    }
}
