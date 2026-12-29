// ------------------------------------------------------------------------------------------------
// <copyright file="ScenarioRules.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Rules.Scenarios
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    using Auriga.Core;
    using Auriga.Extensions;
    using Auriga.Model.Capellacore;
    using Auriga.Model.Cs;
    using Auriga.Model.Ctx;
    using Auriga.Model.Epbs;
    using Auriga.Model.Fa;
    using Auriga.Model.Interaction;
    using Auriga.Model.La;
    using Auriga.Model.Oa;
    using Auriga.Model.Pa;
    using Auriga.Validation.Rules.Common;

    /// <summary>
    /// The checks of the category <c>design/well-formedness/scenarios</c> on a scenario as a whole, its
    /// instance roles and its references to other scenarios.
    /// </summary>
    public sealed class ScenarioRules : RuleChecker
    {
        /// <summary>
        /// DWF_DS_01: an interaction use refers to a scenario. A scenario of a file that is not loaded is a
        /// scenario.
        /// </summary>
        /// <param name="element">the interaction use</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_DS_01")]
        public IEnumerable<Violation> CheckInteractionUseHasScenario(IInteractionUse element, IValidationContext context)
        {
            if (element.QueryEnd(nameof(IInteractionUse.ReferencedScenario), element.ReferencedScenario).IsAbsent)
            {
                yield return Violation(element, $"{element.Describe()} does not refer to a scenario.");
            }
        }

        /// <summary>
        /// DWF_DS_02: an instance role stands for an instance that fits the kind of its scenario: a function
        /// in a functional scenario, and an instance with a type in a data flow or interface scenario and,
        /// for a part, in an interaction scenario of an operational capability.
        /// </summary>
        /// <param name="element">the instance role</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_DS_02")]
        public IEnumerable<Violation> CheckInstanceRoleIsTyped(IInstanceRole element, IValidationContext context)
        {
            var instance = element.QueryInstanceEnd();

            if (instance.IsAbsent)
            {
                yield return Violation(element, $"{element.Describe()} stands for nothing.");

                yield break;
            }

            var scenario = element.Container as IScenario;
            var kind = scenario?.KindOrDefault() ?? ScenarioKind.UNSET;

            // an instance of a file that is not loaded is of the class the file names and has no type; a type
            // of a file that is not loaded is a type
            var hasType = element.QueryTypeEnd().Is<IType>();

            var fits = kind switch
            {
                ScenarioKind.FUNCTIONAL => instance.Is<IAbstractFunction>(),
                ScenarioKind.DATA_FLOW => hasType,
                ScenarioKind.INTERFACE => hasType,
                ScenarioKind.INTERACTION => hasType || !(scenario!.Container is IOperationalCapability) || !instance.Is<IPart>(),
                _ => true,
            };

            if (!fits)
            {
                var problem = kind == ScenarioKind.FUNCTIONAL ? "is not a function" : "has no type";
                var message = $"{element.Describe()} stands for {instance.Describe("an instance")}, which {problem}.";

                yield return instance.Element == null ? Violation(element, message) : Violation(element, message, instance.Element);
            }
        }

        /// <summary>
        /// DWF_DS_10: the kind of a scenario is one its engineering level allows.
        /// </summary>
        /// <param name="element">the scenario</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_DS_10")]
        public IEnumerable<Violation> CheckKindFitsLevel(IScenario element, IValidationContext context)
        {
            var architecture = element.QueryFirstContainer<IBlockArchitecture>();

            if (architecture == null)
            {
                yield break;
            }

            var kind = element.KindOrDefault();

            var allowed = architecture switch
            {
                _ when kind == ScenarioKind.UNSET => false,
                IOperationalAnalysis => kind == ScenarioKind.INTERACTION,
                ISystemAnalysis => kind != ScenarioKind.INTERACTION,
                ILogicalArchitecture => kind != ScenarioKind.INTERACTION,
                IPhysicalArchitecture => kind != ScenarioKind.INTERACTION,
                IEPBSArchitecture => kind == ScenarioKind.INTERFACE,
                _ => true,
            };

            if (!allowed)
            {
                var problem = kind == ScenarioKind.UNSET ? "has no kind" : $"has the kind {kind}, which is not allowed in {architecture.Describe()}";

                yield return Violation(element, $"{element.Describe()} {problem}.");
            }
        }

        /// <summary>
        /// DWF_DS_11: the start of every time lapse of a scenario comes before its finish in the order of
        /// the fragments of the scenario.
        /// </summary>
        /// <param name="element">the scenario</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_DS_11")]
        public IEnumerable<Violation> CheckTimeLapsesAreOrdered(IScenario element, IValidationContext context)
        {
            var fragments = element.OwnedInteractionFragments.ToList();

            var inverted = element.OwnedTimeLapses.FirstOrDefault(lapse =>
                lapse.Start != null
                && lapse.Finish != null
                && ReferenceEquals(lapse.Start.Container, element)
                && ReferenceEquals(lapse.Finish.Container, element)
                && fragments.IndexOf(lapse.Start) >= fragments.IndexOf(lapse.Finish));

            if (inverted == null)
            {
                yield break;
            }

            var message = inverted.Start switch
            {
                IMessageEnd end => end.QueryMessage(context.Index),
                IExecutionEnd end => (end.QueryExecution(context.Index)?.Start as IMessageEnd)?.QueryMessage(context.Index),
                _ => null,
            };

            yield return message == null
                ? Violation(element, $"{element.Describe()} has a time lapse that finishes before it starts.", inverted)
                : Violation(element, $"{element.Describe()} has a time lapse that finishes before it starts, at {message.Describe()}.", message, inverted);
        }

        /// <summary>
        /// DWF_DS_16: when a logical component that has parts is an instance role in a scenario of the
        /// logical component around it, one of its own scenarios refines a scenario of that component.
        /// </summary>
        /// <param name="element">the logical component</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_DS_16")]
        public IEnumerable<Violation> CheckDecomposedComponentRefinesScenario(ILogicalComponent element, IValidationContext context)
        {
            var index = context.Index;
            var upperPackage = QueryLogicalComponentAround(element)?.OwnedAbstractCapabilityPkg;

            if (upperPackage == null || !element.IsComposite(index))
            {
                yield break;
            }

            var upperScenarios = upperPackage.QueryAllContainedElements().OfType<IScenario>().ToList();
            if (!IsInScenarioOf(element, upperScenarios))
            {
                yield break;
            }

            var refining = new HashSet<IScenario>(upperScenarios.SelectMany(scenario => scenario.QueryRefinementSources<IScenario>(index)));
            var own = element.OwnedAbstractCapabilityPkg?.QueryAllContainedElements().OfType<IScenario>() ?? Enumerable.Empty<IScenario>();

            if (!own.Any(refining.Contains))
            {
                yield return Violation(element, $"{element.Describe()} is in a scenario of {upperPackage.Describe()}, but none of its own scenarios refines a scenario of that package.", upperPackage);
            }
        }

        /// <summary>
        /// DWF_DS_23: an interaction use refers to another scenario of the same engineering level and of
        /// the same kind as its own scenario.
        /// </summary>
        /// <param name="element">the interaction use</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_DS_23")]
        public IEnumerable<Violation> CheckInteractionUseScenarioIsValid(IInteractionUse element, IValidationContext context)
        {
            var referenced = element.ReferencedScenario;

            if (referenced == null || !(element.Container is IScenario scenario))
            {
                yield break;
            }

            var architecture = scenario.QueryBlockArchitecture();

            // outside an engineering level there is nothing to compare: nothing is reported
            if (architecture == null || referenced.QueryBlockArchitecture() == null)
            {
                yield break;
            }

            var valid = !ReferenceEquals(referenced, scenario)
                        && referenced.QuerySelfAndAncestors().Contains(architecture)
                        && referenced.KindOrDefault() == scenario.KindOrDefault()
                        && (!(architecture is IOperationalAnalysis) || referenced.IsFunctional() == scenario.IsFunctional());

            if (!valid)
            {
                yield return Violation(
                    element,
                    $"{element.Describe()} in {scenario.Describe()} refers to {referenced.Describe()}, which is not another scenario of the same kind in {architecture.Describe()}.",
                    scenario,
                    referenced);
            }
        }

        /// <summary>
        /// DWF_DS_24: an instance role that is the only one of its scenario for an instance has the name of
        /// that instance.
        /// </summary>
        /// <param name="element">the scenario</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_DS_24")]
        public IEnumerable<Violation> CheckInstanceRolesHaveNameOfInstance(IScenario element, IValidationContext context)
        {
            var alone = element.OwnedInstanceRoles
                .GroupBy(role => (object?)role.RepresentedInstance ?? element)
                .Where(group => group.Count() == 1)
                .Select(group => group.First())
                .ToList();

            // an instance role for nothing, or for an instance without a name, cannot be compared: nothing is reported for the scenario.
            // An instance of a file that is not loaded has no name, and is the instance of its own role only.
            if (alone.Any(role => role.RepresentedInstance?.Name == null) || element.OwnedInstanceRoles.Any(role => role.QueryInstanceEnd().IsUnloaded))
            {
                return Enumerable.Empty<Violation>();
            }

            return alone
                .Where(role => !string.Equals(role.RepresentedInstance.Name, role.Name, StringComparison.Ordinal))
                .Select(role => Violation(role, $"{role.Describe()} does not have the name of {role.RepresentedInstance.Describe()}, the instance it stands for.", role.RepresentedInstance));
        }

        /// <summary>
        /// Tells whether a component is the type of an instance behind an instance role of one of a set of
        /// scenarios. An instance without a type cannot be compared with the component, and neither can an
        /// instance of a file that is not loaded, which has no type: then the answer is no, as nothing is
        /// reported. A type of a file that is not loaded is a type that is not the component.
        /// </summary>
        /// <param name="component">the component</param>
        /// <param name="scenarios">the scenarios</param>
        /// <returns>whether the component is in one of the scenarios, and every instance in them can be compared</returns>
        private static bool IsInScenarioOf(ILogicalComponent component, List<IScenario> scenarios)
        {
            var found = false;

            foreach (var role in scenarios.SelectMany(scenario => scenario.OwnedInstanceRoles))
            {
                var instance = role.QueryInstanceEnd();

                if (instance.IsAbsent)
                {
                    continue;
                }

                var type = role.QueryTypeEnd();

                if (!type.Is<IType>())
                {
                    return false;
                }

                found |= ReferenceEquals(type.Element, component);
            }

            return found;
        }

        /// <summary>
        /// The logical component that directly holds a logical component, also through packages of logical
        /// components.
        /// </summary>
        /// <param name="component">the logical component</param>
        /// <returns>the logical component around it, or <c>null</c></returns>
        private static ILogicalComponent? QueryLogicalComponentAround(ILogicalComponent component)
        {
            IAurigaElement? container = component.Container;

            while (container is ILogicalComponentPkg)
            {
                container = container.Container;
            }

            return container as ILogicalComponent;
        }
    }
}
