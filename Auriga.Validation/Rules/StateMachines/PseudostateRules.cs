// ------------------------------------------------------------------------------------------------
// <copyright file="PseudostateRules.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Rules.StateMachines
{
    using System.Collections.Generic;
    using System.Linq;

    using Auriga.Core;
    using Auriga.Extensions;
    using Auriga.Model.Capellacommon;
    using Auriga.Validation.Rules.Common;

    /// <summary>
    /// The checks of the category <c>design/well-formedness/state_machines</c> on the pseudo states of a
    /// state machine: how many transitions arrive at and leave an initial state, a choice, a fork, a join,
    /// an entry point, an exit point and a history state.
    /// </summary>
    public sealed class PseudostateRules : RuleChecker
    {
        /// <summary>
        /// DWF_SM_02: at most one transition leaves an initial state.
        /// </summary>
        /// <param name="element">the initial state</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_SM_02")]
        public IEnumerable<Violation> CheckInitialStateHasOneOutgoingTransition(IInitialPseudoState element, IValidationContext context)
        {
            var outgoing = element.QueryOutgoing(context.Index).Count();

            if (outgoing > 1)
            {
                yield return Violation(element, $"{element.Describe()} has {outgoing} outgoing transitions; an initial state has at most one.");
            }
        }

        /// <summary>
        /// DWF_SM_04: exactly one transition arrives at a choice or a fork.
        /// </summary>
        /// <param name="element">the pseudo state</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_SM_04")]
        public IEnumerable<Violation> CheckChoiceOrForkHasOneIncomingTransition(IPseudostate element, IValidationContext context)
        {
            if (!(element is IChoicePseudoState) && !(element is IForkPseudoState))
            {
                yield break;
            }

            var incoming = element.QueryIncoming(context.Index).Count();

            if (incoming != 1)
            {
                yield return Violation(element, $"{element.Describe()} has {incoming} incoming transitions; it must have exactly one.");
            }
        }

        /// <summary>
        /// DWF_SM_05: exactly one transition leaves a join.
        /// </summary>
        /// <param name="element">the join</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_SM_05")]
        public IEnumerable<Violation> CheckJoinHasOneOutgoingTransition(IJoinPseudoState element, IValidationContext context)
        {
            var outgoing = element.QueryOutgoing(context.Index).Count();

            if (outgoing != 1)
            {
                yield return Violation(element, $"{element.Describe()} has {outgoing} outgoing transitions; it must have exactly one.");
            }
        }

        /// <summary>
        /// DWF_SM_07: the transitions that arrive at a join come from different regions of one state or
        /// mode, and the transitions that leave a fork go to different regions of one state or mode. A join
        /// or fork with fewer than two such transitions is not checked.
        /// </summary>
        /// <param name="element">the pseudo state</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_SM_07")]
        public IEnumerable<Violation> CheckJoinOrForkConnectsConcurrentRegions(IPseudostate element, IValidationContext context)
        {
            List<IAurigaElement?> states;
            string direction;

            if (element is IJoinPseudoState)
            {
                states = element.QueryIncoming(context.Index).Select(transition => (IAurigaElement?)transition.Source).ToList();
                direction = "incoming";
            }
            else if (element is IForkPseudoState)
            {
                states = element.QueryOutgoing(context.Index).Select(transition => (IAurigaElement?)transition.Target).ToList();
                direction = "outgoing";
            }
            else
            {
                yield break;
            }

            if (states.Count < 2)
            {
                yield break;
            }

            var ancestor = states.QueryCommonAncestor();

            if (!(ancestor is IState) || states.Contains(ancestor))
            {
                yield return Violation(
                    element,
                    $"The {direction} transitions of {element.Describe()} are not in different regions of the same state or mode.",
                    states.OfType<IAurigaElement>().Distinct().ToArray());
            }
        }

        /// <summary>
        /// DWF_SM_11: exactly one transition leaves an entry point, and at least one arrives at it.
        /// </summary>
        /// <param name="element">the entry point</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_SM_11")]
        public IEnumerable<Violation> CheckEntryPointTransitions(IEntryPointPseudoState element, IValidationContext context)
        {
            var (incoming, outgoing) = element.CountTransitions(context.Index);

            if (outgoing != 1 || incoming == 0)
            {
                yield return Violation(element, $"{element.Describe()} has {incoming} incoming and {outgoing} outgoing transitions; it must have at least one incoming and exactly one outgoing transition.");
            }
        }

        /// <summary>
        /// DWF_SM_12: exactly one transition arrives at an exit point, and at least one leaves it.
        /// </summary>
        /// <param name="element">the exit point</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_SM_12")]
        public IEnumerable<Violation> CheckExitPointTransitions(IExitPointPseudoState element, IValidationContext context)
        {
            var (incoming, outgoing) = element.CountTransitions(context.Index);

            if (incoming != 1 || outgoing == 0)
            {
                yield return Violation(element, $"{element.Describe()} has {incoming} incoming and {outgoing} outgoing transitions; it must have exactly one incoming and at least one outgoing transition.");
            }
        }

        /// <summary>
        /// DWF_SM_13: no transition leaves a shallow or deep history state.
        /// </summary>
        /// <param name="element">the pseudo state</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_SM_13")]
        public IEnumerable<Violation> CheckHistoryHasNoOutgoingTransition(IPseudostate element, IValidationContext context)
        {
            if (!(element is IDeepHistoryPseudoState) && !(element is IShallowHistoryPseudoState))
            {
                yield break;
            }

            var outgoing = element.QueryOutgoing(context.Index).ToList();

            if (outgoing.Count > 0)
            {
                yield return Violation(element, $"{element.Describe()} has {outgoing.Count} outgoing transitions; a history state has only incoming transitions.", outgoing.ToArray<IAurigaElement>());
            }
        }
    }
}
