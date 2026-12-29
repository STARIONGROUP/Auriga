// ------------------------------------------------------------------------------------------------
// <copyright file="StateRules.cs" company="Starion Group S.A.">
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
    using Auriga.Model.Fa;
    using Auriga.Model.Information;
    using Auriga.Validation.Rules.Common;

    /// <summary>
    /// The checks of the category <c>design/well-formedness/state_machines</c> on the states and modes of a
    /// state machine: the states they refer to, the mix of modes and states, and the functions they name.
    /// </summary>
    public sealed class StateRules : RuleChecker
    {
        /// <summary>
        /// DWF_SM_03: the states a state refers to are exactly the states its regions involve. A state of a
        /// file that is not loaded is equal to no other state, so a reference to one, on either side, breaks
        /// the rule.
        /// </summary>
        /// <param name="element">the state</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_SM_03")]
        public IEnumerable<Violation> CheckReferencedStatesAreInvolvedStates(IState element, IValidationContext context)
        {
            var involved = new HashSet<IAurigaElement>(element.OwnedRegions.SelectMany(region => region.InvolvedStates).Where(state => state != null));
            var referenced = new HashSet<IAurigaElement>(element.ReferencedStates.Where(state => state != null));

            var unloaded = element.CountUnloaded(nameof(IState.ReferencedStates))
                + element.OwnedRegions.Sum(region => region.CountUnloaded(nameof(IRegion.InvolvedStates)));

            if (unloaded > 0 || !involved.SetEquals(referenced))
            {
                yield return Violation(element, $"The states that {element.Describe()} refers to are not the states that its regions involve.");
            }
        }

        /// <summary>
        /// DWF_SM_06: a mode and a state are not in the same hierarchy: a region that involves the state
        /// or mode does not hold both modes and states, and a state holds no mode and a mode no state in its
        /// own regions. A final state is not checked.
        /// </summary>
        /// <param name="element">the state or mode</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_SM_06")]
        public IEnumerable<Violation> CheckHierarchyDoesNotMixModesAndStates(IState element, IValidationContext context)
        {
            if (context.Settings.AllowMixedModesAndStates)
            {
                yield break;
            }

            if (element is IFinalState)
            {
                yield break;
            }

            var mixedSiblings = element.QueryInvolverRegions(context.Index)
                .Any(region => region.OwnedStates.Any(state => state is IMode) && region.OwnedStates.Any(state => state.IsPlainState()));

            var children = element.OwnedRegions.SelectMany(region => region.OwnedStates);
            var mixedChildren = element is IMode ? children.Any(state => state.IsPlainState()) : children.Any(state => state is IMode);

            if (mixedSiblings || mixedChildren)
            {
                yield return Violation(element, $"{element.Describe()} has a {OtherKind(element)} in its hierarchy.");
            }
        }

        /// <summary>
        /// DWF_SM_08: what a state names as its entry, do activity and exit is a function allocated to the
        /// component that holds the state machine, or to a component inside it. A state machine that is not
        /// in a component is not checked. An entry, do activity or exit of a file that is not loaded is not
        /// such a function.
        /// </summary>
        /// <param name="element">the state</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_SM_08")]
        public IEnumerable<Violation> CheckActivitiesAreAllocatedToOwningComponent(IState element, IValidationContext context)
        {
            var owner = element.QuerySelfAndAncestors().Skip(1).FirstOrDefault(container => container is IComponent || container is IClass);

            if (!(owner is IComponent component))
            {
                yield break;
            }

            var index = context.Index;
            var functions = new HashSet<IAurigaElement>(component.QuerySelfAndAllSubComponents(index).SelectMany(current => current.QueryAllocatedFunctions(index)));

            foreach (var (role, activity) in QueryActivities(element))
            {
                if (!functions.Contains(activity))
                {
                    yield return Violation(
                        element,
                        $"{element.Describe()} has {activity.Describe()} as its {role}, which is not a function allocated to {component.Describe()} or to a component inside it.",
                        activity,
                        component);
                }
            }

            foreach (var role in QueryUnloadedActivities(element))
            {
                yield return Violation(
                    element,
                    $"{element.Describe()} has an element of a file that is not loaded as its {role}, which is not a function allocated to {component.Describe()} or to a component inside it.",
                    component);
            }
        }

        /// <summary>
        /// DWF_SM_14: what a state names as its entry, do activity and exit is a function that is available
        /// in that state. An entry, do activity or exit of a file that is not loaded is not such a function.
        /// </summary>
        /// <param name="element">the state</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_SM_14")]
        public IEnumerable<Violation> CheckActivitiesAreAvailableInState(IState element, IValidationContext context)
        {
            var available = new HashSet<IAurigaElement>(element.QueryAvailableAbstractFunctions(context.Index));

            foreach (var (role, activity) in QueryActivities(element))
            {
                if (!(activity is IAbstractFunction) || !available.Contains(activity))
                {
                    yield return Violation(element, $"{element.Describe()} has {activity.Describe()} as its {role}, which is not a function that is available in it.", activity);
                }
            }

            foreach (var role in QueryUnloadedActivities(element))
            {
                yield return Violation(element, $"{element.Describe()} has an element of a file that is not loaded as its {role}, which is not a function that is available in it.");
            }
        }

        /// <summary>
        /// DWF_SM_15: a state does not reuse a mode and a mode does not reuse a state: the first region of
        /// the state or mode involves no state of the other kind that the region does not hold itself. A
        /// final state is not checked.
        /// </summary>
        /// <param name="element">the state or mode</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_SM_15")]
        public IEnumerable<Violation> CheckStateDoesNotReuseTheOtherKind(IState element, IValidationContext context)
        {
            if (context.Settings.AllowMixedModesAndStates)
            {
                yield break;
            }

            if (element is IFinalState || element.OwnedRegions.Count == 0)
            {
                yield break;
            }

            var region = element.OwnedRegions[0];

            var reused = element.ReferencedStates
                .Where(state => state != null && state.GetType() != element.GetType())
                .Where(state => !region.OwnedStates.Contains(state) && region.InvolvedStates.Contains(state))
                .ToArray<IAurigaElement>();

            if (reused.Length > 0)
            {
                yield return Violation(element, $"{element.Describe()} reuses a {OtherKind(element)}.", reused);
            }
        }

        /// <summary>
        /// The word for the kind of state that does not go together with a state or mode.
        /// </summary>
        /// <param name="state">the state or mode</param>
        /// <returns><c>state</c> for a mode, <c>mode</c> for a state</returns>
        private static string OtherKind(IState state)
        {
            return state is IMode ? "state" : "mode";
        }

        /// <summary>
        /// What a state names as its do activity, its entry and its exit, in that order.
        /// </summary>
        /// <param name="state">the state</param>
        /// <returns>each of them, with the role it has</returns>
        private static IEnumerable<(string Role, IAbstractEvent Activity)> QueryActivities(IState state)
        {
            return state.DoActivity.Where(activity => activity != null).Select(activity => ("do activity", activity))
                .Concat(state.Entry.Where(activity => activity != null).Select(activity => ("entry", activity)))
                .Concat(state.Exit.Where(activity => activity != null).Select(activity => ("exit", activity)));
        }

        /// <summary>
        /// The roles of what a state names as its do activity, its entry and its exit in a file that is not
        /// loaded, in that order.
        /// </summary>
        /// <param name="state">the state</param>
        /// <returns>the role, once for each element that is not loaded</returns>
        private static IEnumerable<string> QueryUnloadedActivities(IState state)
        {
            return Enumerable.Repeat("do activity", state.CountUnloaded(nameof(IState.DoActivity)))
                .Concat(Enumerable.Repeat("entry", state.CountUnloaded(nameof(IState.Entry))))
                .Concat(Enumerable.Repeat("exit", state.CountUnloaded(nameof(IState.Exit))));
        }
    }
}
