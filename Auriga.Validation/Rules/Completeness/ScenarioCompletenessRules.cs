// ------------------------------------------------------------------------------------------------
// <copyright file="ScenarioCompletenessRules.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Rules.Completeness
{
    using System.Collections.Generic;
    using System.Linq;

    using Auriga.Core;
    using Auriga.Extensions;
    using Auriga.Model.Capellacommon;
    using Auriga.Model.Capellacore;
    using Auriga.Model.Cs;
    using Auriga.Model.Ctx;
    using Auriga.Model.Fa;
    using Auriga.Model.Information;
    using Auriga.Model.Interaction;
    using Auriga.Model.La;
    using Auriga.Model.Oa;
    using Auriga.Validation.Rules.Common;

    /// <summary>
    /// The checks of the category <c>design/completeness</c> that are about a scenario: whether what takes
    /// part in it is involved in the capability the scenario belongs to.
    /// </summary>
    public sealed class ScenarioCompletenessRules : RuleChecker
    {
        /// <summary>
        /// DCOM_05: a component or a function that takes part in a scenario of a capability is involved in
        /// that capability. A component counts through a component it specializes, a function through a
        /// function that contains it or through a component it is allocated to.
        /// </summary>
        /// <param name="element">the scenario</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations, one for each instance role that is not involved</returns>
        [Rule("DCOM_05")]
        public IEnumerable<Violation> CheckParticipantsAreInvolvedInCapability(IScenario element, IValidationContext context)
        {
            var index = context.Index;

            if (element.Container is not IAbstractCapability capability || capability is IOperationalCapability || element.Merged == true)
            {
                yield break;
            }

            var components = QueryInvolvedComponents(capability, index);
            var functions = new HashSet<IAurigaElement>(components.SelectMany(component => component.QueryAllocatedFunctions(index)).Concat(capability.QueryInvolvedAbstractFunctions(index)));

            foreach (var role in element.OwnedInstanceRoles)
            {
                if (StandsForExchangeItem(role, index))
                {
                    yield break;
                }

                var description = DescribeMissingParticipant(role, components, functions, index, out var missing);

                if (description != null)
                {
                    var message = $"{description} takes part in {element.Describe()} but is not involved in {capability.Describe()}.";

                    yield return missing == null ? Violation(element, message, capability) : Violation(element, message, capability, missing);
                }
            }
        }

        /// <summary>
        /// Tells whether an instance role stands for an instance whose type is an exchange item, loaded or
        /// not. The check of Capella ends at such a role.
        /// </summary>
        /// <param name="role">the instance role</param>
        /// <param name="index">the index of the model</param>
        /// <returns>whether the type of the instance is an exchange item</returns>
        private static bool StandsForExchangeItem(IInstanceRole role, IModelIndex index)
        {
            var instance = role.RepresentedInstance;

            return instance != null
                   && (instance.QueryType(index) is IExchangeItem || instance.LeadsToUnloaded<IExchangeItem>(nameof(IAbstractInstance.AbstractType), instance.AbstractType));
        }

        /// <summary>
        /// Describes what takes part in a scenario through an instance role when it is not involved in the
        /// capability: the type of the instance, or the instance when it is a function. Capella keeps an empty
        /// element for a function or a type in a file that is not loaded, which is involved in nothing.
        /// </summary>
        /// <param name="role">the instance role</param>
        /// <param name="components">the components that are involved in the capability</param>
        /// <param name="functions">the functions that are involved in the capability</param>
        /// <param name="index">the index of the model</param>
        /// <param name="missing">the type or the function that is not involved, <c>null</c> when it is not loaded</param>
        /// <returns>the description, or <c>null</c> when the role stands for nothing that is not involved</returns>
        private static string? DescribeMissingParticipant(IInstanceRole role, List<IComponent> components, HashSet<IAurigaElement> functions, IModelIndex index, out IAurigaElement? missing)
        {
            missing = null;

            var unloaded = DescribeUnloadedParticipant(role);
            var instance = role.RepresentedInstance;

            if (unloaded != null || instance == null)
            {
                return unloaded;
            }

            var type = instance.QueryType(index);

            missing = type == null ? FindFunctionNotInvolved(instance, functions) : FindTypeNotInvolved(type, components, index);

            return missing?.Describe();
        }

        /// <summary>
        /// Describes what takes part in a scenario through an instance role when it is in a file that is not
        /// loaded: the function the role stands for, or the type of the instance the role stands for.
        /// </summary>
        /// <param name="role">the instance role</param>
        /// <returns>the description, or <c>null</c> when the role stands for nothing of that kind</returns>
        private static string? DescribeUnloadedParticipant(IInstanceRole role)
        {
            var instance = role.RepresentedInstance;

            if (instance == null)
            {
                return role.LeadsToUnloaded<IAbstractFunction>(nameof(IInstanceRole.RepresentedInstance), null)
                    ? "A function in a file that is not loaded"
                    : null;
            }

            return instance.LeadsToUnloaded<IType>(nameof(IAbstractInstance.AbstractType), instance.AbstractType)
                ? $"The type of {instance.Describe()}, which is in a file that is not loaded,"
                : null;
        }

        /// <summary>
        /// The components that are involved in a capability.
        /// </summary>
        /// <param name="capability">the capability</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the components</returns>
        private static List<IComponent> QueryInvolvedComponents(IAbstractCapability capability, IModelIndex index)
        {
            return capability switch
            {
                ICapability ofSystem => ofSystem.QueryInvolvedSystemComponents(index).ToList<IComponent>(),
                ICapabilityRealization realization => realization.QueryInvolvedComponents(index).OfType<IComponent>().ToList(),
                _ => new List<IComponent>(),
            };
        }

        /// <summary>
        /// Gives the type of an instance of a scenario when it is not involved in the capability, itself or
        /// through a type it specializes directly.
        /// </summary>
        /// <param name="type">the type of the instance</param>
        /// <param name="components">the components that are involved in the capability</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the type when it is not involved, and else <c>null</c></returns>
        private static IType? FindTypeNotInvolved(IType type, List<IComponent> components, IModelIndex index)
        {
            if (components.Contains(type))
            {
                return null;
            }

            var throughSuper = type is IGeneralizableElement generalizable && generalizable.QuerySuper(index).Any(components.Contains);

            return throughSuper ? null : type;
        }

        /// <summary>
        /// Gives an instance of a scenario that has no type when it is a function that is not involved in
        /// the capability, itself or through a function that contains it.
        /// </summary>
        /// <param name="instance">the instance</param>
        /// <param name="functions">the functions that are involved in the capability or allocated to one of its components</param>
        /// <returns>the function when it is not involved, and else <c>null</c></returns>
        private static IAbstractFunction? FindFunctionNotInvolved(IAbstractInstance instance, HashSet<IAurigaElement> functions)
        {
            if (instance is not IAbstractFunction function || functions.Contains(function))
            {
                return null;
            }

            for (var parent = function.Container; parent is IAbstractFunction; parent = parent.Container)
            {
                if (functions.Contains(parent))
                {
                    return null;
                }
            }

            return function;
        }
    }
}
