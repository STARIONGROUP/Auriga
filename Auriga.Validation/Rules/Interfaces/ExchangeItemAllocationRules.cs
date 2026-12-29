// ------------------------------------------------------------------------------------------------
// <copyright file="ExchangeItemAllocationRules.cs" company="Starion Group S.A.">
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

    using Auriga.Extensions;
    using Auriga.Model.Cs;
    using Auriga.Model.Information;
    using Auriga.Model.Information.Communication;
    using Auriga.Model.Interaction;
    using Auriga.Validation.Rules.Common;

    /// <summary>
    /// The checks of the category <c>design/well-formedness/interfaces</c> on the allocation of an
    /// exchange item to an interface.
    /// </summary>
    public sealed class ExchangeItemAllocationRules : RuleChecker
    {
        /// <summary>
        /// DWF_I_11: an exchange item allocation allocates an exchange item.
        /// </summary>
        /// <param name="element">the exchange item allocation</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_I_11")]
        public IEnumerable<Violation> CheckAllocationHasItem(IExchangeItemAllocation element, IValidationContext context)
        {
            // an exchange item in a file that is not loaded is an exchange item for Capella
            if (element.AllocatedItem == null && !element.HasUnloadedExchangeItem())
            {
                yield return Violation(element, $"{element.Describe()} allocates no exchange item.");
            }
        }

        /// <summary>
        /// DWF_I_12: an exchange item allocation allocates an exchange item of its own engineering level or
        /// of a higher one.
        /// </summary>
        /// <param name="element">the exchange item allocation</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_I_12")]
        public IEnumerable<Violation> CheckAllocatedItemIsNotOfLowerLevel(IExchangeItemAllocation element, IValidationContext context)
        {
            var item = element.AllocatedItem;

            if (item != null && !item.IsInSameOrHigherLevelThan(element))
            {
                yield return Violation(element, $"{element.Describe()} allocates {item.Describe()}, which is not in the engineering level of the allocation or in a higher one.", item);
            }
            else if (item == null && element.HasUnloadedExchangeItem() && !element.IsInLogicalLevel() && !element.IsInPhysicalLevel())
            {
                // Capella keeps an empty exchange item for it, which is in no level: that is enough for an
                // allocation of the logical or the physical level, and not for another
                yield return Violation(element, $"{element.Describe()} allocates an exchange item in a file that is not loaded, which is not in the engineering level of the allocation or in a higher one.");
            }
        }

        /// <summary>
        /// DWF_I_15: for an exchange item that a technical interface allocates, the component that uses the
        /// interface and the component that implements it have matching communication links to that item.
        /// </summary>
        /// <param name="element">the exchange item allocation</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_I_15")]
        public IEnumerable<Violation> CheckTechnicalAllocationHasCommunicationLinks(IExchangeItemAllocation element, IValidationContext context)
        {
            var index = context.Index;
            var allocating = element.QueryAllocatingInterface(index);

            if (allocating == null || !allocating.IsTechnical())
            {
                // without an interface Capella cannot run this rule and reports nothing
                yield break;
            }

            var user = allocating.QueryUserComponents(index).FirstOrDefault();
            var implementor = allocating.QueryImplementorComponents(index).FirstOrDefault();

            if (user == null || implementor == null)
            {
                yield break;
            }

            var item = element.AllocatedItem;
            var unloaded = element.HasUnloadedExchangeItem();

            // an exchange item in a file that is not loaded is equal to no other, so no link leads to it
            var linked = !unloaded && InterfacesHelpers.QueryMatchingLinkPairs(user, implementor, index)
                .Any(pair => pair.Sent.Any(link => ReferenceEquals(link.ExchangeItem, item)) && pair.Received.Any(link => ReferenceEquals(link.ExchangeItem, item)));

            if (!linked)
            {
                var target = item != null ? item.Describe() : unloaded ? "an exchange item in a file that is not loaded" : "no exchange item";

                yield return Violation(
                    element,
                    $"{allocating.Describe()} allocates {target}, but there are no matching communication links to it from {user.Describe()} to {implementor.Describe()}.",
                    user,
                    implementor,
                    item!,
                    allocating);
            }
        }

        /// <summary>
        /// DWF_I_21: the send and receive protocols of an exchange item allocation go with the exchange
        /// mechanism of the allocated item.
        /// </summary>
        /// <param name="element">the exchange item allocation</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_I_21")]
        public IEnumerable<Violation> CheckAllocationProtocolsMatchMechanism(IExchangeItemAllocation element, IValidationContext context)
        {
            var item = element.AllocatedItem;

            if (item == null && !element.HasUnloadedExchangeItem())
            {
                yield break;
            }

            var mechanism = QueryMechanism(item);
            var kinds = InterfacesHelpers.QueryLinkKinds(mechanism);
            var send = InterfacesHelpers.QueryProtocols(kinds.Sender);
            var receive = InterfacesHelpers.QueryProtocols(kinds.Receiver);

            if (!send.Contains(element.SendProtocol ?? CommunicationLinkProtocol.UNSET))
            {
                yield return Violation(element, $"{element.Describe()} of an exchange item with the exchange mechanism {mechanism} should have the send protocol {Join(send)}.", item!);
            }

            if (!receive.Contains(element.ReceiveProtocol ?? CommunicationLinkProtocol.UNSET))
            {
                yield return Violation(element, $"{element.Describe()} of an exchange item with the exchange mechanism {mechanism} should have the receive protocol {Join(receive)}.", item!);
            }
        }

        /// <summary>
        /// DWF_I_22: the send and receive protocols of an exchange item allocation go with the sequence
        /// messages that invoke it: their kind, and whether they have a reply.
        /// </summary>
        /// <param name="element">the exchange item allocation</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_I_22")]
        public IEnumerable<Violation> CheckAllocationProtocolsMatchMessages(IExchangeItemAllocation element, IValidationContext context)
        {
            if (element.AllocatedItem == null && !element.HasUnloadedExchangeItem())
            {
                return Enumerable.Empty<Violation>();
            }

            return element.QueryInvokingSequenceMessages(context.Index)
                .Where(message => message.Kind != MessageKind.REPLY)
                .SelectMany(message => CheckProtocolsForMessage(element, message, context.Index));
        }

        /// <summary>
        /// Compares the protocols of an exchange item allocation with one sequence message that invokes it.
        /// </summary>
        /// <param name="allocation">the exchange item allocation, which has an allocated item</param>
        /// <param name="message">the message</param>
        /// <param name="index">the index of the model</param>
        /// <returns>a violation for the send protocol and one for the receive protocol, when they do not fit</returns>
        private static IEnumerable<Violation> CheckProtocolsForMessage(IExchangeItemAllocation allocation, ISequenceMessage message, IModelIndex index)
        {
            var mechanism = QueryMechanism(allocation.AllocatedItem);
            var kind = message.Kind ?? MessageKind.UNSET;
            var hasReply = message.HasReply(index);
            var scenario = message.QuerySelfAndAncestors().OfType<IScenario>().FirstOrDefault();
            var usage = $"{message.Describe()} of the kind {kind} {(hasReply ? "with" : "without")} a reply invokes it";

            var send = InterfacesHelpers.QueryMessageProtocols(true, mechanism, kind, hasReply);

            if (send.Count > 0 && !send.Contains(allocation.SendProtocol ?? CommunicationLinkProtocol.UNSET))
            {
                yield return Violation(
                    allocation,
                    $"{allocation.Describe()} of an exchange item with the exchange mechanism {mechanism} should have the send protocol {Join(send)}, since {usage}.",
                    message,
                    scenario!);
            }

            var receive = InterfacesHelpers.QueryMessageProtocols(false, mechanism, kind, hasReply);

            if (receive.Count > 0 && !receive.Contains(allocation.ReceiveProtocol ?? CommunicationLinkProtocol.UNSET))
            {
                yield return Violation(
                    allocation,
                    $"{allocation.Describe()} of an exchange item with the exchange mechanism {mechanism} should have the receive protocol {Join(receive)}, since {usage}.",
                    message,
                    scenario!);
            }
        }

        /// <summary>
        /// The exchange mechanism of an allocated exchange item. Capella keeps an empty exchange item for one
        /// in a file that is not loaded, which has no exchange mechanism.
        /// </summary>
        /// <param name="item">the exchange item, <c>null</c> when it is in a file that is not loaded</param>
        /// <returns>the exchange mechanism</returns>
        private static ExchangeMechanism QueryMechanism(IExchangeItem? item)
        {
            return item == null ? ExchangeMechanism.UNSET : item.ExchangeMechanism;
        }

        /// <summary>
        /// Lists protocols for a message, as alternatives.
        /// </summary>
        /// <param name="protocols">the protocols</param>
        /// <returns>the names of the protocols, separated by <c>or</c></returns>
        private static string Join(IEnumerable<CommunicationLinkProtocol> protocols)
        {
            return string.Join(" or ", protocols);
        }
    }
}
