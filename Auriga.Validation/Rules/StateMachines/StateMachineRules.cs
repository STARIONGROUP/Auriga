// ------------------------------------------------------------------------------------------------
// <copyright file="StateMachineRules.cs" company="Starion Group S.A.">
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
    using Auriga.Model.Behavior;
    using Auriga.Model.Capellacommon;
    using Auriga.Model.Cs;
    using Auriga.Model.Information;
    using Auriga.Validation.Rules.Common;

    /// <summary>
    /// The checks of the category <c>design/well-formedness/state_machines</c> on a state machine as a whole
    /// and on its transitions.
    /// </summary>
    public sealed class StateMachineRules : RuleChecker
    {
        /// <summary>
        /// DWF_SM_01: the regions of a state machine hold at most one initial state together.
        /// </summary>
        /// <param name="element">the state machine</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_SM_01")]
        public IEnumerable<Violation> CheckStateMachineHasOneInitialState(IStateMachine element, IValidationContext context)
        {
            var initialStates = element.OwnedRegions.SelectMany(region => region.OwnedStates).OfType<IInitialPseudoState>().ToList();

            if (initialStates.Count > 1)
            {
                yield return Violation(element, $"{element.Describe()} has {initialStates.Count} initial states; it can have only one.", initialStates.ToArray<IAurigaElement>());
            }
        }

        /// <summary>
        /// DWF_SM_16: the regions of a state machine do not hold both modes and states.
        /// </summary>
        /// <param name="element">the state machine</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_SM_16")]
        public IEnumerable<Violation> CheckStateMachineDoesNotMixModesAndStates(IStateMachine element, IValidationContext context)
        {
            if (context.Settings.AllowMixedModesAndStates)
            {
                yield break;
            }

            var states = element.OwnedRegions.SelectMany(region => region.OwnedStates).ToList();

            if (states.Exists(state => state is IMode) && states.Exists(state => state.IsPlainState()))
            {
                yield return Violation(element, $"{element.Describe()} holds both modes and states.");
            }
        }

        /// <summary>
        /// DWF_SM_09: every trigger of a transition is one the transition can use: an exchange item, an
        /// operation or a state event of the architecture of the transition or of an architecture that one
        /// realizes, or a function, or a functional exchange of a function, allocated to the component that
        /// holds the state machine or to a component inside it. A trigger of a file that is not loaded is
        /// not one the transition can use; it is reported unless the transition has no target, where
        /// Capella's check fails.
        /// </summary>
        /// <param name="element">the transition</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_SM_09")]
        public IEnumerable<Violation> CheckTransitionTriggersAreAvailable(IStateTransition element, IValidationContext context)
        {
            var triggers = element.Triggers.Where(trigger => trigger != null).ToList();
            var unloaded = element.CountUnloaded(nameof(IStateTransition.Triggers));

            if (triggers.Count == 0 && unloaded == 0)
            {
                yield break;
            }

            var index = context.Index;
            var architecture = element.QueryBlockArchitecture();
            var architectures = architecture == null ? new List<IBlockArchitecture>() : architecture.QuerySelfAndAllocatedArchitectures(index);
            var component = element.QueryFirstContainer<IComponent>();
            var allocated = component == null ? new HashSet<IAurigaElement>() : QueryFunctionsAndExchanges(component, index);

            var unavailable = triggers.Find(trigger => !IsDeclaredIn(trigger, architectures) && !allocated.Contains(trigger));

            var target = element.QueryEnd(nameof(IStateTransition.Target), element.Target);

            if (unavailable != null)
            {
                yield return Violation(element, $"The transition to {target.DescribeState()} is triggered by {unavailable.Describe()}, which this transition cannot use as a trigger.", unavailable);
            }
            else if (unloaded > 0 && !target.IsAbsent)
            {
                yield return Violation(element, $"The transition to {target.DescribeState()} is triggered by an element of a file that is not loaded, which this transition cannot use as a trigger.");
            }
        }

        /// <summary>
        /// DWF_SM_10: the source and the target of a transition are not in two concurrent regions: the
        /// nearest element that holds both is a region, or one of the two holds the other. A state of a
        /// file that is not loaded is in no region, so a transition that has one as its source or target,
        /// and that has both, breaks the rule.
        /// </summary>
        /// <param name="element">the transition</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_SM_10")]
        public IEnumerable<Violation> CheckTransitionStaysInOneRegion(IStateTransition element, IValidationContext context)
        {
            var sourceEnd = element.QueryEnd(nameof(IStateTransition.Source), element.Source);
            var targetEnd = element.QueryEnd(nameof(IStateTransition.Target), element.Target);

            if (sourceEnd.IsAbsent || targetEnd.IsAbsent)
            {
                yield break;
            }

            var source = element.Source;
            var target = element.Target;

            if (source == null || target == null)
            {
                yield return Violation(
                    element,
                    $"The transition from {sourceEnd.DescribeState()} to {targetEnd.DescribeState()} has an end in a file that is not loaded, so its ends are not in one region.",
                    new[] { sourceEnd.Element, targetEnd.Element }.OfType<IAurigaElement>().ToArray());

                yield break;
            }

            var ancestor = source.QueryCommonAncestor(target);

            if (!(ancestor is IRegion) && !ReferenceEquals(ancestor, source) && !ReferenceEquals(ancestor, target))
            {
                yield return Violation(element, $"The transition from {source.Describe()} to {target.Describe()} connects two concurrent regions.", source, target);
            }
        }

        /// <summary>
        /// Tells whether a trigger is an exchange item, an operation or a state event that is declared in one
        /// of a number of architectures.
        /// </summary>
        /// <param name="trigger">the trigger</param>
        /// <param name="architectures">the architectures</param>
        /// <returns>whether the trigger is declared there</returns>
        private static bool IsDeclaredIn(IAbstractEvent trigger, IReadOnlyCollection<IBlockArchitecture> architectures)
        {
            if (!(trigger is IExchangeItem) && !(trigger is IOperation) && !(trigger is IStateEvent))
            {
                return false;
            }

            var architecture = trigger.QueryBlockArchitecture();

            return architecture != null && !ReferenceEquals(architecture, trigger) && architectures.Contains(architecture);
        }

        /// <summary>
        /// The functions allocated to a component and to the components inside it, and the functional
        /// exchanges that start or end at those functions.
        /// </summary>
        /// <param name="component">the component</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the functions and the exchanges</returns>
        private static HashSet<IAurigaElement> QueryFunctionsAndExchanges(IComponent component, IModelIndex index)
        {
            var result = new HashSet<IAurigaElement>();

            foreach (var function in component.QuerySelfAndAllSubComponents(index).SelectMany(current => current.QueryAllocatedFunctions(index)))
            {
                result.Add(function);
                result.UnionWith(function.QueryOutgoingEdges(index));
                result.UnionWith(function.QueryIncomingEdges(index));
            }

            return result;
        }
    }
}
