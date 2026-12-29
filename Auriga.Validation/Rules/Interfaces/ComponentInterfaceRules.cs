// ------------------------------------------------------------------------------------------------
// <copyright file="ComponentInterfaceRules.cs" company="Starion Group S.A.">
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
    using Auriga.Model.Fa;
    using Auriga.Model.Information;
    using Auriga.Model.Information.Communication;
    using Auriga.Validation.Rules.Common;

    /// <summary>
    /// The checks of the category <c>design/well-formedness/interfaces</c> on a component, its ports and
    /// its communication links, and on an exchange item.
    /// </summary>
    public sealed class ComponentInterfaceRules : RuleChecker
    {
        /// <summary>
        /// DWF_I_01: the elements of an exchange item have the kind that goes with its exchange mechanism:
        /// members for an operation, types for every other mechanism.
        /// </summary>
        /// <param name="element">the exchange item</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_I_01")]
        public IEnumerable<Violation> CheckExchangeItemElementKinds(IExchangeItem element, IValidationContext context)
        {
            var expected = element.ExchangeMechanism == ExchangeMechanism.OPERATION ? ElementKind.MEMBER : ElementKind.TYPE;

            foreach (var itemElement in element.OwnedElements)
            {
                if ((itemElement.Kind ?? ElementKind.TYPE) != expected)
                {
                    yield return Violation(
                        element,
                        $"{element.Describe()} has the exchange mechanism {element.ExchangeMechanism} and can only have elements of the kind {expected}, which {itemElement.Describe()} is not.",
                        itemElement);
                }
            }
        }

        /// <summary>
        /// DWF_I_05: a component does not have two communication links of the same kind and protocol to
        /// the same exchange item.
        /// </summary>
        /// <param name="element">the component</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_I_05")]
        public IEnumerable<Violation> CheckComponentHasNoEquivalentLinks(IComponent element, IValidationContext context)
        {
            // an exchange item in a file that is not loaded is equal to no other, so its link has no equivalent
            var groups = element.OwnedCommunicationLinks
                .Where(link => !link.HasUnloadedExchangeItem())
                .GroupBy(link => (link.ExchangeItem, Kind: link.Kind ?? CommunicationLinkKind.UNSET, Protocol: link.Protocol ?? CommunicationLinkProtocol.UNSET))
                .Where(group => group.Count() > 1);

            foreach (var group in groups)
            {
                var item = group.Key.ExchangeItem;
                var target = item == null ? "no exchange item" : item.Describe();

                yield return Violation(
                    element,
                    $"{element.Describe()} has {group.Count()} equivalent communication links (kind {group.Key.Kind}, protocol {group.Key.Protocol}) to {target}.",
                    group.Cast<IAurigaElement>().Append(item!).ToArray());
            }
        }

        /// <summary>
        /// DWF_I_07: the interfaces a component implements, uses, requires or provides are in the
        /// engineering level of the component or in a higher one.
        /// </summary>
        /// <param name="element">the component</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_I_07")]
        public IEnumerable<Violation> CheckComponentReachesItsInterfaces(IComponent element, IValidationContext context)
        {
            var index = context.Index;
            var architecture = element.QueryBlockArchitecture();

            foreach (var candidate in element.QueryInterfacesInOrder(index))
            {
                // an interface in a file that is not loaded has no architecture
                var interfaceArchitecture = candidate?.QueryBlockArchitecture();

                if (architecture == null || interfaceArchitecture == null)
                {
                    // Capella cannot compare the levels and reports nothing for this component
                    yield break;
                }

                if (interfaceArchitecture.QueryLevelRank() > architecture.QueryLevelRank())
                {
                    yield return Violation(element, $"{element.Describe()} uses or implements {candidate!.Describe()}, which is defined in the lower level {interfaceArchitecture.Describe()}.", candidate!);
                    yield break;
                }
            }
        }

        /// <summary>
        /// DWF_I_08: when interfaces are carried over with the components in a transition, a component port
        /// of the physical architecture provides and requires interfaces of its own architecture only.
        /// </summary>
        /// <param name="element">the component port</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_I_08")]
        public IEnumerable<Violation> CheckPhysicalPortInterfacesAreOfItsLevel(IComponentPort element, IValidationContext context)
        {
            if (!context.Settings.TransitionInterfacesWithComponents)
            {
                yield break;
            }

            var architecture = element.QueryBlockArchitecture();

            if (architecture == null || !element.IsInPhysicalLevel())
            {
                yield break;
            }

            var kind = architecture.GetType();

            var foreign = element.ProvidedInterfaces.Concat(element.RequiredInterfaces)
                .FirstOrDefault(candidate => candidate != null && !candidate.QuerySelfAndAncestors().Skip(1).Any(ancestor => kind.IsInstanceOfType(ancestor)));

            if (foreign != null)
            {
                yield return Violation(element, $"{element.Describe()} provides or requires {foreign.Describe()}, which is not defined in the architecture of the port.", foreign);
            }
            else if (element.CountUnloaded(nameof(IComponentPort.ProvidedInterfaces)) + element.CountUnloaded(nameof(IComponentPort.RequiredInterfaces)) > 0)
            {
                // Capella keeps an empty interface for it, which is in no architecture
                yield return Violation(element, $"{element.Describe()} provides or requires an interface in a file that is not loaded, which is not defined in the architecture of the port.");
            }
        }

        /// <summary>
        /// DWF_I_09: a communication link of a kind other than transmit and acquire refers to an exchange
        /// item with the exchange mechanism of that kind.
        /// </summary>
        /// <param name="element">the communication link</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_I_09")]
        public IEnumerable<Violation> CheckLinkKindMatchesExchangeItem(ICommunicationLink element, IValidationContext context)
        {
            var item = element.ExchangeItem;
            var kind = element.Kind ?? CommunicationLinkKind.UNSET;

            if ((item == null && !element.HasUnloadedExchangeItem()) || kind == CommunicationLinkKind.TRANSMIT || kind == CommunicationLinkKind.ACQUIRE)
            {
                yield break;
            }

            var expected = InterfacesHelpers.QueryMechanism(kind);

            if (item == null)
            {
                // Capella keeps an empty exchange item for it, which has no exchange mechanism
                if (expected != ExchangeMechanism.UNSET)
                {
                    yield return Violation(
                        element,
                        $"{element.Describe()} of the kind {kind} should refer to an exchange item with the exchange mechanism {expected}, but its exchange item is in a file that is not loaded and has {ExchangeMechanism.UNSET}.");
                }
            }
            else if (item.ExchangeMechanism != expected)
            {
                yield return Violation(
                    element,
                    $"{element.Describe()} of the kind {kind} should refer to an exchange item with the exchange mechanism {expected}, but {item.Describe()} has {item.ExchangeMechanism}.",
                    item);
            }
        }

        /// <summary>
        /// DWF_I_10: the protocol of a communication link is one of the protocols of its kind.
        /// </summary>
        /// <param name="element">the communication link</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_I_10")]
        public IEnumerable<Violation> CheckLinkProtocolMatchesKind(ICommunicationLink element, IValidationContext context)
        {
            var protocol = element.Protocol ?? CommunicationLinkProtocol.UNSET;
            var kind = element.Kind ?? CommunicationLinkKind.UNSET;

            if (protocol != CommunicationLinkProtocol.UNSET && kind != InterfacesHelpers.QueryKind(protocol))
            {
                yield return Violation(
                    element,
                    $"{element.Describe()} of the kind {kind} has the protocol {protocol}; it should have {string.Join(" or ", InterfacesHelpers.QueryProtocols(kind))}.");
            }
        }
    }
}
