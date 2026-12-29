// ------------------------------------------------------------------------------------------------
// <copyright file="StateFragmentRules.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Rules.Scenarios
{
    using System.Collections.Generic;
    using System.Linq;

    using Auriga.Core;
    using Auriga.Extensions;
    using Auriga.Model.Capellacommon;
    using Auriga.Model.Cs;
    using Auriga.Model.Fa;
    using Auriga.Model.Information;
    using Auriga.Model.Interaction;
    using Auriga.Model.Oa;
    using Auriga.Validation.Rules.Common;

    /// <summary>
    /// The checks of the category <c>design/well-formedness/scenarios</c> on a state fragment: the function
    /// or the mode or state it shows on a lifeline belongs to what the lifeline stands for.
    /// </summary>
    public sealed class StateFragmentRules : RuleChecker
    {
        /// <summary>
        /// DWF_DS_20: in an exchange scenario, the function of a state fragment is allocated to the
        /// component or role of its instance role, or to a component inside that component.
        /// </summary>
        /// <param name="element">the state fragment</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_DS_20")]
        public IEnumerable<Violation> CheckFunctionIsAllocatedToInstance(IStateFragment element, IValidationContext context)
        {
            var index = context.Index;
            var function = element.QueryEnd(nameof(IStateFragment.RelatedAbstractFunction), element.RelatedAbstractFunction);

            if (function.IsAbsent || !(element.Container is IScenario scenario) || !scenario.IsExchangeScenario())
            {
                yield break;
            }

            // without an instance role, or an instance behind it, there is no component to look in: nothing is reported
            var instance = element.QueryCoveredInstanceRole().QueryInstanceEnd();

            if (instance.IsAbsent)
            {
                yield break;
            }

            // an instance of a file that is not loaded has no type and no allocation, and a function of a
            // file that is not loaded is allocated to nothing
            IAurigaElement? owner = instance.Element is IRole ? instance.Element : (instance.Element as IAbstractInstance)?.AbstractType;

            if (function.Element is IAbstractFunction loaded && IsAllocatedTo(loaded, owner, index))
            {
                yield break;
            }

            var described = owner is IComponent ? owner : instance.Element;
            var related = new[] { function.Element, scenario, described }.OfType<IAurigaElement>();

            yield return Violation(
                element,
                $"A state fragment of {scenario.Describe()} shows {function.Describe("a function")}, which is not allocated to {described?.Describe() ?? instance.Describe("an instance")} or to a component inside it.",
                related.ToArray());
        }

        /// <summary>
        /// DWF_DS_21: in an exchange scenario, the mode or state of a state fragment is in a state machine
        /// of the component of its instance role.
        /// </summary>
        /// <param name="element">the state fragment</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_DS_21")]
        public IEnumerable<Violation> CheckStateIsOfComponent(IStateFragment element, IValidationContext context)
        {
            var state = element.QueryEnd(nameof(IStateFragment.RelatedAbstractState), element.RelatedAbstractState);

            if (state.IsAbsent || !(element.Container is IScenario scenario) || !scenario.IsExchangeScenario())
            {
                yield break;
            }

            var type = element.QueryCoveredInstanceRole().QueryTypeEnd();

            if (!type.Is<IComponent>())
            {
                yield break;
            }

            // a component of a file that is not loaded has no state machine, and a state of a file that is
            // not loaded is in no state machine
            var isOfComponent = state.Element is IAbstractState loaded
                                && type.Element is IComponent component
                                && component.OwnedStateMachines.SelectMany(machine => machine.QueryAllContainedElements()).OfType<IState>().Contains(loaded);

            if (!isOfComponent)
            {
                var related = new[] { state.Element, scenario, type.Element }.OfType<IAurigaElement>();

                yield return Violation(
                    element,
                    $"A state fragment of {scenario.Describe()} shows {state.Describe("a mode or state")}, which is not in a state machine of {type.Describe("a component")}.",
                    related.ToArray());
            }
        }

        /// <summary>
        /// DWF_DS_22: in a scenario of functions, the function of the instance role of a state fragment is
        /// available in the mode or state the fragment shows.
        /// </summary>
        /// <param name="element">the state fragment</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_DS_22")]
        public IEnumerable<Violation> CheckFunctionIsAvailableInState(IStateFragment element, IValidationContext context)
        {
            var state = element.QueryEnd(nameof(IStateFragment.RelatedAbstractState), element.RelatedAbstractState);

            if (state.IsAbsent || !(element.Container is IScenario scenario) || !scenario.IsFunctional())
            {
                yield break;
            }

            var instance = element.QueryCoveredInstanceRole().QueryInstanceEnd();

            if (!instance.Is<IAbstractFunction>())
            {
                yield break;
            }

            // a function of a file that is not loaded is available in no state, and a state of a file that
            // is not loaded is the state of no function
            var isAvailable = state.Element is IAbstractState loaded
                              && instance.Element is IAbstractFunction function
                              && function.AvailableInStates.Contains(loaded);

            if (!isAvailable)
            {
                var related = new[] { state.Element, scenario, instance.Element }.OfType<IAurigaElement>();

                yield return Violation(
                    element,
                    $"A state fragment of {scenario.Describe()} shows {state.Describe("a mode or state")}, in which {instance.Describe("a function")} is not available.",
                    related.ToArray());
            }
        }

        /// <summary>
        /// Tells whether a function is allocated to a component, to a component inside it or to a role, or
        /// whether all the leaf functions below it are.
        /// </summary>
        /// <param name="function">the function</param>
        /// <param name="owner">the component or the role, or <c>null</c></param>
        /// <param name="index">the index of the model</param>
        /// <returns>whether the function is allocated to the owner</returns>
        private static bool IsAllocatedTo(IAbstractFunction function, IAurigaElement? owner, IModelIndex index)
        {
            var allocated = QueryFunctionsAllocatedTo(owner, index);

            if (allocated.Contains(function))
            {
                return true;
            }

            var leaves = function.QueryLeaves(index);

            return leaves.Count > 0 && leaves.All(allocated.Contains);
        }

        /// <summary>
        /// The functions allocated to a component and to the components inside it, or the activities
        /// allocated to a role.
        /// </summary>
        /// <param name="owner">the component or the role, or <c>null</c></param>
        /// <param name="index">the index of the model</param>
        /// <returns>the functions</returns>
        private static HashSet<IAbstractFunction> QueryFunctionsAllocatedTo(IAurigaElement? owner, IModelIndex index)
        {
            return owner switch
            {
                IComponent component => new HashSet<IAbstractFunction>(component.QuerySelfAndAllSubComponents(index).SelectMany(current => current.QueryAllocatedFunctions(index))),
                IRole role => new HashSet<IAbstractFunction>(role.OwnedActivityAllocations.Select(allocation => allocation.TargetElement).OfType<IAbstractFunction>()),
                _ => new HashSet<IAbstractFunction>(),
            };
        }
    }
}
