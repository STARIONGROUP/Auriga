// ------------------------------------------------------------------------------------------------
// <copyright file="InterfaceRules.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Rules.Interfaces
{
    using System.Collections.Generic;
    using System.Linq;

    using Auriga.Core;
    using Auriga.Extensions;
    using Auriga.Model.Cs;
    using Auriga.Model.Epbs;
    using Auriga.Model.Information;
    using Auriga.Model.Information.Communication;
    using Auriga.Validation.Rules.Common;

    /// <summary>
    /// The checks of the category <c>design/well-formedness/interfaces</c> on an interface and on an
    /// interface package: where it is, who uses it, and what a technical interface stands for.
    /// </summary>
    public sealed class InterfaceRules : RuleChecker
    {
        /// <summary>
        /// DWF_I_04: the components that use or implement an interface are in the engineering level of the
        /// interface or in a lower one.
        /// </summary>
        /// <param name="element">the interface</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_I_04")]
        public IEnumerable<Violation> CheckInterfaceIsReachableByItsComponents(IInterface element, IValidationContext context)
        {
            var index = context.Index;
            var architecture = element.QueryBlockArchitecture();

            foreach (var component in element.QueryUserComponents(index).Concat(element.QueryImplementorComponents(index)))
            {
                var componentArchitecture = component.QueryBlockArchitecture();

                if (architecture == null || componentArchitecture == null)
                {
                    // Capella cannot compare the levels and reports nothing for this interface
                    yield break;
                }

                if (architecture.QueryLevelRank() > componentArchitecture.QueryLevelRank())
                {
                    yield return Violation(element, $"{component.Describe()} uses or implements {element.Describe()}, which is defined in the lower level {architecture.Describe()}.", component);
                    yield break;
                }
            }
        }

        /// <summary>
        /// DWF_I_06: an interface package is not directly in the EPBS architecture.
        /// </summary>
        /// <param name="element">the interface package</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_I_06")]
        public IEnumerable<Violation> CheckInterfacePkgIsNotInEpbs(IInterfacePkg element, IValidationContext context)
        {
            if (element.Container is IEPBSArchitecture)
            {
                yield return Violation(element, $"{element.Describe()} is in the EPBS architecture, which cannot hold interfaces.");
            }
        }

        /// <summary>
        /// DWF_I_14: a technical interface between two components allocates every exchange item that the
        /// using component sends and the implementing component receives through communication links.
        /// </summary>
        /// <param name="element">the interface</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_I_14")]
        public IEnumerable<Violation> CheckTechnicalInterfaceCoversCommunicationLinks(IInterface element, IValidationContext context)
        {
            var index = context.Index;

            if (!element.IsTechnical())
            {
                yield break;
            }

            var user = element.QueryUserComponents(index).FirstOrDefault();
            var implementor = element.QueryImplementorComponents(index).FirstOrDefault();

            if (user == null || implementor == null)
            {
                yield break;
            }

            var allocated = element.QueryExchangeItems(index).ToList();

            var missing = InterfacesHelpers.QueryMatchingLinkPairs(user, implementor, index)
                .SelectMany(pair => pair.Sent.Select(link => link.ExchangeItem).Where(item => pair.Received.Any(link => ReferenceEquals(link.ExchangeItem, item))))
                .Where(item => item == null || !allocated.Contains(item))
                .ToList();

            if (missing.Count > 0)
            {
                var names = string.Join(", ", missing.Select(item => item == null ? "no exchange item" : item.Describe()));

                yield return Violation(
                    element,
                    $"{element.Describe()} does not stand for all communication links from {user.Describe()} to {implementor.Describe()}: it should allocate {names}.",
                    new IAurigaElement[] { user, implementor }.Concat(missing.Where(item => item != null)).ToArray());
            }
        }

        /// <summary>
        /// DWF_I_16: a technical interface is not provided or required by a component port.
        /// </summary>
        /// <param name="element">the interface</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_I_16")]
        public IEnumerable<Violation> CheckTechnicalInterfaceIsNotProvidedOrRequired(IInterface element, IValidationContext context)
        {
            if (!element.IsTechnical())
            {
                yield break;
            }

            var providing = element.QueryProvidingComponents(context.Index).ToList();
            var requiring = element.QueryRequiringComponents(context.Index).ToList();
            var parts = new List<string>();

            if (providing.Count > 0)
            {
                parts.Add("provided by " + providing.DescribeAll());
            }

            if (requiring.Count > 0)
            {
                parts.Add("required by " + requiring.DescribeAll());
            }

            if (parts.Count > 0)
            {
                yield return Violation(
                    element,
                    $"{element.Describe()} is a technical interface and cannot be provided or required by a component: it is {string.Join(" and ", parts)}.",
                    providing.Concat(requiring).Cast<IAurigaElement>().ToArray());
            }
        }

        /// <summary>
        /// DWF_I_17: there is one technical interface at most from a using component to an implementing
        /// component.
        /// </summary>
        /// <param name="element">the interface</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_I_17")]
        public IEnumerable<Violation> CheckOneTechnicalInterfaceBetweenTwoComponents(IInterface element, IValidationContext context)
        {
            var index = context.Index;

            if (!element.IsTechnical())
            {
                yield break;
            }

            var users = element.QueryUserComponents(index).ToList();
            var implementors = element.QueryImplementorComponents(index).ToList();

            if (users.Count != 1 || implementors.Count != 1)
            {
                yield break;
            }

            var implemented = implementors[0].QueryImplementedInterfaces(index).ToList();

            var others = users[0].QueryUsedInterfaces(index)
                .Where(candidate => !ReferenceEquals(candidate, element) && candidate.IsTechnical() && implemented.Contains(candidate))
                .ToList();

            if (others.Count > 0)
            {
                others.Add(element);

                yield return Violation(
                    element,
                    $"There is more than one technical interface from {users[0].Describe()} to {implementors[0].Describe()}: {others.DescribeAll()}.",
                    new IAurigaElement[] { users[0], implementors[0] }.Concat(others.Where(other => !ReferenceEquals(other, element))).ToArray());
            }
        }

        /// <summary>
        /// DWF_I_18: a technical interface is used by one component at most.
        /// </summary>
        /// <param name="element">the interface</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_I_18")]
        public IEnumerable<Violation> CheckTechnicalInterfaceHasOneUser(IInterface element, IValidationContext context)
        {
            var users = element.QueryUserComponents(context.Index).ToList();

            if (element.IsTechnical() && users.Count > 1)
            {
                yield return Violation(element, $"{element.Describe()} is a technical interface and is used by more than one component: {users.DescribeAll()}.", users.Cast<IAurigaElement>().ToArray());
            }
        }

        /// <summary>
        /// DWF_I_19: a technical interface is implemented by one component at most.
        /// </summary>
        /// <param name="element">the interface</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_I_19")]
        public IEnumerable<Violation> CheckTechnicalInterfaceHasOneImplementor(IInterface element, IValidationContext context)
        {
            var implementors = element.QueryImplementorComponents(context.Index).ToList();

            if (element.IsTechnical() && implementors.Count > 1)
            {
                yield return Violation(element, $"{element.Describe()} is a technical interface and is implemented by more than one component: {implementors.DescribeAll()}.", implementors.Cast<IAurigaElement>().ToArray());
            }
        }

        /// <summary>
        /// DWF_I_20: an interface does not allocate the same exchange item twice with the same protocols.
        /// </summary>
        /// <param name="element">the interface</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_I_20")]
        public IEnumerable<Violation> CheckInterfaceHasNoEquivalentAllocations(IInterface element, IValidationContext context)
        {
            // an exchange item in a file that is not loaded is equal to no other, so its allocation has no equivalent
            var groups = element.OwnedExchangeItemAllocations
                .Where(allocation => !allocation.HasUnloadedExchangeItem())
                .GroupBy(allocation => (allocation.AllocatedItem, Send: allocation.SendProtocol ?? CommunicationLinkProtocol.UNSET, Receive: allocation.ReceiveProtocol ?? CommunicationLinkProtocol.UNSET))
                .Where(group => group.Count() > 1);

            foreach (var group in groups)
            {
                var item = group.Key.AllocatedItem;
                var target = item == null ? "no exchange item" : item.Describe();

                yield return Violation(
                    element,
                    $"{element.Describe()} has {group.Count()} equivalent exchange item allocations (send protocol {group.Key.Send}, receive protocol {group.Key.Receive}) of {target}.",
                    group.Cast<IAurigaElement>().Append(item!).ToArray());
            }
        }
    }
}
