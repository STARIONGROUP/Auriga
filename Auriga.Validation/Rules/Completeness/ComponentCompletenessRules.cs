// ------------------------------------------------------------------------------------------------
// <copyright file="ComponentCompletenessRules.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Rules.Completeness
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    using Auriga.Extensions;
    using Auriga.Model.Cs;
    using Auriga.Model.Ctx;
    using Auriga.Model.Fa;
    using Auriga.Model.Information.Communication;
    using Auriga.Model.La;
    using Auriga.Validation.Rules.Common;
    using Auriga.Validation.Rules.Interfaces;

    /// <summary>
    /// The checks of the category <c>design/completeness</c> that are about a component: whether its
    /// interfaces and communication links are carried on by the components below it, and by the next
    /// engineering level.
    /// </summary>
    public sealed class ComponentCompletenessRules : RuleChecker
    {
        /// <summary>
        /// DCOM_01: an interface that a decomposed logical component uses is used or required by one of its
        /// direct sub components.
        /// </summary>
        /// <param name="element">the logical component</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations, one for each interface</returns>
        [Rule("DCOM_01")]
        public IEnumerable<Violation> CheckUsedInterfacesAreDelegated(ILogicalComponent element, IValidationContext context)
        {
            return CheckWantedInterfaces(element, element.QueryUsedInterfaces(context.Index), "used", context.Index)
                .Concat(ReportUnloadedInterfaces(element, element.CountUnloadedUsedInterfaces(context.Index), "used", context.Index));
        }

        /// <summary>
        /// DCOM_02: an interface that a decomposed logical component implements is implemented or provided
        /// by one of its direct sub components.
        /// </summary>
        /// <param name="element">the logical component</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations, one for each interface</returns>
        [Rule("DCOM_02")]
        public IEnumerable<Violation> CheckImplementedInterfacesAreDelegated(ILogicalComponent element, IValidationContext context)
        {
            return CheckOfferedInterfaces(element, element.QueryImplementedInterfaces(context.Index), "implemented", context.Index)
                .Concat(ReportUnloadedInterfaces(element, element.CountUnloadedImplementedInterfaces(context.Index), "implemented", context.Index));
        }

        /// <summary>
        /// DCOM_10: an interface that the system uses is used by a logical component.
        /// </summary>
        /// <param name="element">the component of the system analysis</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations, one for each use of an interface</returns>
        [Rule("DCOM_10")]
        public IEnumerable<Violation> CheckUsedInterfacesReachLogicalArchitecture(ISystemComponent element, IValidationContext context)
        {
            if (element.Actor)
            {
                yield break;
            }

            foreach (var used in element.QueryUsedInterfaces(context.Index))
            {
                if (!used.QueryUserComponents(context.Index).OfType<ILogicalComponent>().Any())
                {
                    yield return Violation(element, $"{element.Describe()} uses {used.Describe()}, which no logical component uses.", used);
                }
            }

            foreach (var violation in ReportUnloadedInterfaces(element, element.CountUnloadedUsedInterfaces(context.Index), "uses"))
            {
                yield return violation;
            }
        }

        /// <summary>
        /// DCOM_14: an interface that the system implements is implemented by a logical component.
        /// </summary>
        /// <param name="element">the component of the system analysis</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations, one for each implementation of an interface</returns>
        [Rule("DCOM_14")]
        public IEnumerable<Violation> CheckImplementedInterfacesReachLogicalArchitecture(ISystemComponent element, IValidationContext context)
        {
            if (element.Actor)
            {
                yield break;
            }

            foreach (var implemented in element.QueryImplementedInterfaces(context.Index))
            {
                if (!implemented.QueryImplementorComponents(context.Index).OfType<ILogicalComponent>().Any())
                {
                    yield return Violation(element, $"{element.Describe()} implements {implemented.Describe()}, which no logical component implements.", implemented);
                }
            }

            foreach (var violation in ReportUnloadedInterfaces(element, element.CountUnloadedImplementedInterfaces(context.Index), "implements"))
            {
                yield return violation;
            }
        }

        /// <summary>
        /// DCOM_15: the exchange items of the function ports of the functions allocated to a component are
        /// those of the interfaces of the component, and the other way around.
        /// </summary>
        /// <param name="element">the component</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations: one for each direction that does not hold</returns>
        [Rule("DCOM_15")]
        public IEnumerable<Violation> CheckExchangeItemsOfFunctionsAndInterfaces(IComponent element, IValidationContext context)
        {
            var functions = element.QueryAllocatedFunctions(context.Index).ToList();

            // A function in a file that is not loaded is an allocated function without ports, as in Capella.
            if (functions.Count == 0 && element.CountUnloadedAllocatedFunctions(context.Index) == 0)
            {
                yield break;
            }

            var interfaces = element.QueryRelatedInterfaces(context.Index);
            var ofFunctions = functions.SelectMany(function => function.QueryPortExchangeItems()).Distinct().ToList();
            var ofInterfaces = interfaces.SelectMany(related => related.QueryExchangeItems(context.Index)).Distinct().ToList();

            // An exchange item in a file that is not loaded is the same as no other, as in Capella.
            if (functions.Exists(function => function.HasUnloadedPortExchangeItems()) || ofFunctions.Except(ofInterfaces).Any())
            {
                yield return Violation(element, $"The function ports of the functions allocated to {element.Describe()} have exchange items that none of its interfaces has.");
            }

            if (interfaces.Exists(related => related.CountUnloadedExchangeItems() > 0) || ofInterfaces.Except(ofFunctions).Any())
            {
                yield return Violation(element, $"The interfaces of {element.Describe()} have exchange items that no function port of its allocated functions has.");
            }
        }

        /// <summary>
        /// DCOM_18: an interface that a decomposed logical component provides is provided or implemented by
        /// one of its direct sub components.
        /// </summary>
        /// <param name="element">the logical component</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations, one for each interface</returns>
        [Rule("DCOM_18")]
        public IEnumerable<Violation> CheckProvidedInterfacesAreDelegated(ILogicalComponent element, IValidationContext context)
        {
            return CheckOfferedInterfaces(element, element.QueryProvidedInterfaces(context.Index), "provided", context.Index)
                .Concat(ReportUnloadedInterfaces(element, element.CountUnloadedPortInterfaces(nameof(IComponentPort.ProvidedInterfaces)), "provided", context.Index));
        }

        /// <summary>
        /// DCOM_19: an interface that a decomposed logical component requires is required or used by one of
        /// its direct sub components.
        /// </summary>
        /// <param name="element">the logical component</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations, one for each interface</returns>
        [Rule("DCOM_19")]
        public IEnumerable<Violation> CheckRequiredInterfacesAreDelegated(ILogicalComponent element, IValidationContext context)
        {
            return CheckWantedInterfaces(element, element.QueryRequiredInterfaces(context.Index), "required", context.Index)
                .Concat(ReportUnloadedInterfaces(element, element.CountUnloadedPortInterfaces(nameof(IComponentPort.RequiredInterfaces)), "required", context.Index));
        }

        /// <summary>
        /// DC_CL_01: the exchange item of a communication link of a decomposed component has a link of the
        /// same direction on one of its sub components.
        /// </summary>
        /// <param name="element">the communication link</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DC_CL_01")]
        public IEnumerable<Violation> CheckCommunicationLinkIsDelegated(ICommunicationLink element, IValidationContext context)
        {
            if (element.Container is not IComponent component)
            {
                yield break;
            }

            var subComponents = component.QuerySubUsedComponents(context.Index).ToList();

            // A sub component in a file that is not loaded is a sub component without links, as in Capella.
            var isDecomposed = subComponents.Count > 0
                               || component.QuerySubParts(context.Index).Any(part => part.LeadsToUnloaded<IComponent>(nameof(IPart.AbstractType), part.AbstractType));

            if (isDecomposed && !subComponents.Exists(sub => sub.HasLinkLike(element)))
            {
                yield return Violation(element, $"No sub component of {component.Describe()} has a communication link like its link of the kind {DescribeKind(element)} to {DescribeItem(element)}.", component);
            }
        }

        /// <summary>
        /// DC_CL_02: the exchange item of a communication link of a component has a link of the same
        /// direction on every component that has a part of that component, the system excepted.
        /// </summary>
        /// <param name="element">the communication link</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DC_CL_02")]
        public IEnumerable<Violation> CheckCommunicationLinkIsDefinedInParents(ICommunicationLink element, IValidationContext context)
        {
            if (element.Container is not IComponent component)
            {
                yield break;
            }

            var parents = component.QueryDirectParents(context.Index)
                .OfType<IComponent>()
                .Where(parent => !parent.IsRootComponent(context.Index) && !parent.HasLinkLike(element))
                .ToList();

            if (parents.Count > 0)
            {
                yield return Violation(
                    element,
                    $"The link of the kind {DescribeKind(element)} from {component.Describe()} to {DescribeItem(element)} is missing on its parents: {parents.DescribeAll()}.",
                    parents.Distinct().ToArray());
            }
        }

        /// <summary>
        /// Checks that the interfaces a decomposed logical component uses or requires are used or required
        /// by a logical component that is the type of one of its own parts.
        /// </summary>
        /// <param name="component">the logical component</param>
        /// <param name="interfaces">the interfaces to check</param>
        /// <param name="relation">how the component relates to those interfaces, for the message</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the violations, one for each interface that is not delegated</returns>
        private static IEnumerable<Violation> CheckWantedInterfaces(ILogicalComponent component, IEnumerable<IInterface> interfaces, string relation, IModelIndex index)
        {
            return CheckDelegation(
                component,
                interfaces,
                relation,
                index,
                (sub, wanted) => sub is ILogicalComponent && (sub.QueryRequiredInterfaces(index).Contains(wanted) || sub.QueryUsedInterfaces(index).Contains(wanted)));
        }

        /// <summary>
        /// Checks that the interfaces a decomposed logical component implements or provides are implemented
        /// or provided by a component that is the type of one of its own parts.
        /// </summary>
        /// <param name="component">the logical component</param>
        /// <param name="interfaces">the interfaces to check</param>
        /// <param name="relation">how the component relates to those interfaces, for the message</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the violations, one for each interface that is not delegated</returns>
        private static IEnumerable<Violation> CheckOfferedInterfaces(ILogicalComponent component, IEnumerable<IInterface> interfaces, string relation, IModelIndex index)
        {
            return CheckDelegation(
                component,
                interfaces,
                relation,
                index,
                (sub, offered) => sub.QueryProvidedInterfaces(index).Contains(offered) || sub.QueryImplementedInterfaces(index).Contains(offered));
        }

        /// <summary>
        /// Checks that each of the interfaces of a decomposed component is taken over by the type of one of
        /// its own parts.
        /// </summary>
        /// <param name="component">the component</param>
        /// <param name="interfaces">the interfaces to check</param>
        /// <param name="relation">how the component relates to those interfaces, for the message</param>
        /// <param name="index">the index of the model</param>
        /// <param name="takesOver">tells whether a sub component takes over an interface</param>
        /// <returns>the violations, one for each interface that is not delegated</returns>
        private static IEnumerable<Violation> CheckDelegation(ILogicalComponent component, IEnumerable<IInterface> interfaces, string relation, IModelIndex index, Func<IComponent, IInterface, bool> takesOver)
        {
            if (!component.IsComposite(index))
            {
                yield break;
            }

            var subComponents = component.QueryContainedParts(index).Select(part => part.AbstractType).OfType<IComponent>().ToList();

            foreach (var candidate in interfaces.Where(candidate => candidate != null).Distinct())
            {
                if (!subComponents.Exists(sub => takesOver(sub, candidate)))
                {
                    yield return Violation(component, $"None of the sub components of {component.Describe()} takes over its {relation} {candidate.Describe()}.", candidate);
                }
            }
        }

        /// <summary>
        /// Reports the interfaces of a decomposed component that are in a file that is not loaded. Capella
        /// keeps an empty interface for each, which no sub component can take over.
        /// </summary>
        /// <param name="component">the component</param>
        /// <param name="unloaded">the number of interfaces in a file that is not loaded</param>
        /// <param name="relation">how the component relates to those interfaces, for the message</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the violations, one for each of those interfaces</returns>
        private static IEnumerable<Violation> ReportUnloadedInterfaces(ILogicalComponent component, int unloaded, string relation, IModelIndex index)
        {
            if (unloaded == 0 || !component.IsComposite(index))
            {
                yield break;
            }

            for (var count = 0; count < unloaded; count++)
            {
                yield return Violation(component, $"None of the sub components of {component.Describe()} takes over its {relation} interface, which is in a file that is not loaded.");
            }
        }

        /// <summary>
        /// Reports the interfaces of the system that are in a file that is not loaded. Capella keeps an
        /// empty interface for each, which no logical component has.
        /// </summary>
        /// <param name="system">the system</param>
        /// <param name="unloaded">the number of interfaces in a file that is not loaded</param>
        /// <param name="relation">what the system does with those interfaces, for the message</param>
        /// <returns>the violations, one for each of those interfaces</returns>
        private static IEnumerable<Violation> ReportUnloadedInterfaces(ISystemComponent system, int unloaded, string relation)
        {
            for (var count = 0; count < unloaded; count++)
            {
                yield return Violation(system, $"{system.Describe()} {relation} an interface in a file that is not loaded, which no logical component {relation}.");
            }
        }

        /// <summary>
        /// Gives the kind of a communication link for a message.
        /// </summary>
        /// <param name="link">the communication link</param>
        /// <returns>the kind, in lower case</returns>
        private static string DescribeKind(ICommunicationLink link)
        {
            return (link.Kind ?? CommunicationLinkKind.UNSET).ToString().ToLowerInvariant();
        }

        /// <summary>
        /// Describes the exchange item of a communication link for a message.
        /// </summary>
        /// <param name="link">the communication link</param>
        /// <returns>the description of the exchange item</returns>
        private static string DescribeItem(ICommunicationLink link)
        {
            if (link.ExchangeItem != null)
            {
                return link.ExchangeItem.Describe();
            }

            return link.HasUnloadedExchangeItem() ? "an exchange item in a file that is not loaded" : "no exchange item";
        }
    }
}
