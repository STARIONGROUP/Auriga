// ------------------------------------------------------------------------------------------------
// <copyright file="InterfacesHelpers.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Rules.Interfaces
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    using Auriga.Core;
    using Auriga.Extensions;
    using Auriga.Model.Cs;
    using Auriga.Model.Ctx;
    using Auriga.Model.Epbs;
    using Auriga.Model.Fa;
    using Auriga.Model.Information;
    using Auriga.Model.Information.Communication;
    using Auriga.Model.Interaction;
    using Auriga.Model.La;
    using Auriga.Model.Modellingcore;
    using Auriga.Model.Oa;
    using Auriga.Model.Pa;
    using Auriga.Validation.Rules.Common;

    /// <summary>
    /// Questions about interfaces, exchange items and engineering levels that the checks of the category
    /// <c>design/well-formedness/interfaces</c> ask.
    /// </summary>
    internal static class InterfacesHelpers
    {
        /// <summary>
        /// The only protocol of a kind of communication link that has no protocol of its own.
        /// </summary>
        private static readonly CommunicationLinkProtocol[] NoProtocol = { CommunicationLinkProtocol.UNSET };

        /// <summary>
        /// The protocols of a link that sends an event.
        /// </summary>
        private static readonly CommunicationLinkProtocol[] SendProtocols =
        {
            CommunicationLinkProtocol.UNICAST, CommunicationLinkProtocol.BROADCAST, CommunicationLinkProtocol.MULTICAST, CommunicationLinkProtocol.UNSET,
        };

        /// <summary>
        /// The protocols of a link that calls an operation.
        /// </summary>
        private static readonly CommunicationLinkProtocol[] CallProtocols =
        {
            CommunicationLinkProtocol.ASYNCHRONOUS, CommunicationLinkProtocol.SYNCHRONOUS, CommunicationLinkProtocol.UNSET,
        };

        /// <summary>
        /// The protocols of a link that accesses shared data.
        /// </summary>
        private static readonly CommunicationLinkProtocol[] AccessProtocols =
        {
            CommunicationLinkProtocol.READ, CommunicationLinkProtocol.ACCEPT, CommunicationLinkProtocol.UNSET,
        };

        /// <summary>
        /// The kinds of communication link that go with an exchange mechanism: the kind of the sender and
        /// the kind of the receiver.
        /// </summary>
        /// <param name="mechanism">the exchange mechanism</param>
        /// <returns>the kind for the sender and the kind for the receiver</returns>
        public static (CommunicationLinkKind Sender, CommunicationLinkKind Receiver) QueryLinkKinds(ExchangeMechanism mechanism)
        {
            return mechanism switch
            {
                ExchangeMechanism.FLOW => (CommunicationLinkKind.PRODUCE, CommunicationLinkKind.CONSUME),
                ExchangeMechanism.EVENT => (CommunicationLinkKind.SEND, CommunicationLinkKind.RECEIVE),
                ExchangeMechanism.OPERATION => (CommunicationLinkKind.CALL, CommunicationLinkKind.EXECUTE),
                ExchangeMechanism.SHARED_DATA => (CommunicationLinkKind.WRITE, CommunicationLinkKind.ACCESS),
                _ => (CommunicationLinkKind.TRANSMIT, CommunicationLinkKind.ACQUIRE),
            };
        }

        /// <summary>
        /// The exchange mechanism that goes with a kind of communication link.
        /// </summary>
        /// <param name="kind">the kind of link</param>
        /// <returns>the mechanism; unset for a link without a kind</returns>
        public static ExchangeMechanism QueryMechanism(CommunicationLinkKind kind)
        {
            switch (kind)
            {
                case CommunicationLinkKind.PRODUCE:
                case CommunicationLinkKind.CONSUME:
                    return ExchangeMechanism.FLOW;
                case CommunicationLinkKind.SEND:
                case CommunicationLinkKind.RECEIVE:
                    return ExchangeMechanism.EVENT;
                case CommunicationLinkKind.CALL:
                case CommunicationLinkKind.EXECUTE:
                    return ExchangeMechanism.OPERATION;
                case CommunicationLinkKind.WRITE:
                case CommunicationLinkKind.ACCESS:
                    return ExchangeMechanism.SHARED_DATA;
                default:
                    return ExchangeMechanism.UNSET;
            }
        }

        /// <summary>
        /// The protocols a communication link of a kind can have.
        /// </summary>
        /// <param name="kind">the kind of link</param>
        /// <returns>the protocols, the unset protocol always among them</returns>
        public static IReadOnlyList<CommunicationLinkProtocol> QueryProtocols(CommunicationLinkKind kind)
        {
            return kind switch
            {
                CommunicationLinkKind.SEND => SendProtocols,
                CommunicationLinkKind.CALL => CallProtocols,
                CommunicationLinkKind.ACCESS => AccessProtocols,
                _ => NoProtocol,
            };
        }

        /// <summary>
        /// The kind of communication link that a protocol belongs to.
        /// </summary>
        /// <param name="protocol">the protocol, not the unset one</param>
        /// <returns>the kind of link</returns>
        public static CommunicationLinkKind QueryKind(CommunicationLinkProtocol protocol)
        {
            if (SendProtocols.Contains(protocol))
            {
                return CommunicationLinkKind.SEND;
            }

            if (CallProtocols.Contains(protocol))
            {
                return CommunicationLinkKind.CALL;
            }

            return AccessProtocols.Contains(protocol) ? CommunicationLinkKind.ACCESS : CommunicationLinkKind.UNSET;
        }

        /// <summary>
        /// The protocols that one side of an exchange item allocation can have when a sequence message
        /// invokes it.
        /// </summary>
        /// <param name="sender">whether the protocol of the sender is asked, else that of the receiver</param>
        /// <param name="mechanism">the exchange mechanism of the allocated item</param>
        /// <param name="kind">the kind of the message</param>
        /// <param name="hasReply">whether the message has a reply</param>
        /// <returns>the protocols; none when the combination puts no demand on the protocol</returns>
        public static IReadOnlyList<CommunicationLinkProtocol> QueryMessageProtocols(bool sender, ExchangeMechanism mechanism, MessageKind kind, bool hasReply)
        {
            var synchronous = kind == MessageKind.SYNCHRONOUS_CALL && hasReply;
            var asynchronous = kind == MessageKind.ASYNCHRONOUS_CALL;

            if (!synchronous && !asynchronous)
            {
                return Array.Empty<CommunicationLinkProtocol>();
            }

            switch (mechanism)
            {
                case ExchangeMechanism.EVENT:
                    return QueryEventProtocols(sender, asynchronous && !hasReply);
                case ExchangeMechanism.OPERATION when sender:
                    return new[] { synchronous ? CommunicationLinkProtocol.SYNCHRONOUS : CommunicationLinkProtocol.ASYNCHRONOUS, CommunicationLinkProtocol.UNSET };
                case ExchangeMechanism.SHARED_DATA when !sender:
                    return new[] { synchronous ? CommunicationLinkProtocol.READ : CommunicationLinkProtocol.ACCEPT, CommunicationLinkProtocol.UNSET };
                default:
                    return NoProtocol;
            }
        }

        /// <summary>
        /// The communication links of two components, in the pairs of kinds that carry an exchange item
        /// from the first component to the second: transmit and acquire, send and receive, produce and
        /// consume, call and execute, write and access.
        /// </summary>
        /// <param name="sender">the component that sends</param>
        /// <param name="receiver">the component that receives</param>
        /// <param name="index">the index of the model</param>
        /// <returns>for each pair of kinds the links of the sender and those of the receiver</returns>
        public static IEnumerable<(IReadOnlyList<ICommunicationLink> Sent, IReadOnlyList<ICommunicationLink> Received)> QueryMatchingLinkPairs(IComponent sender, IComponent receiver, IModelIndex index)
        {
            yield return (WithComparableItem(sender.QueryTransmit(index)), WithComparableItem(receiver.QueryAcquire(index)));
            yield return (WithComparableItem(sender.QuerySend(index)), WithComparableItem(receiver.QueryReceive(index)));
            yield return (WithComparableItem(sender.QueryProduce(index)), WithComparableItem(receiver.QueryConsume(index)));
            yield return (WithComparableItem(sender.QueryCall(index)), WithComparableItem(receiver.QueryExecute(index)));
            yield return (WithComparableItem(sender.QueryWrite(index)), WithComparableItem(receiver.QueryAccess(index)));
        }

        /// <summary>
        /// The communication links of which the exchange item can be compared with another: all but those
        /// with an exchange item in a file that is not loaded, which is equal to no other.
        /// </summary>
        /// <param name="links">the communication links</param>
        /// <returns>the links without those of which the exchange item is not loaded</returns>
        private static IReadOnlyList<ICommunicationLink> WithComparableItem(IEnumerable<ICommunicationLink> links)
        {
            return links.Where(link => !link.HasUnloadedExchangeItem()).ToList();
        }

        /// <summary>
        /// The protocols of one side of an allocation of an event that a message invokes.
        /// </summary>
        /// <param name="sender">whether the protocol of the sender is asked, else that of the receiver</param>
        /// <param name="oneWay">whether the message is asynchronous and has no reply</param>
        /// <returns>the protocols; none when the message is not one way</returns>
        private static IReadOnlyList<CommunicationLinkProtocol> QueryEventProtocols(bool sender, bool oneWay)
        {
            if (!oneWay)
            {
                return Array.Empty<CommunicationLinkProtocol>();
            }

            return sender
                ? new[] { CommunicationLinkProtocol.UNICAST, CommunicationLinkProtocol.MULTICAST, CommunicationLinkProtocol.BROADCAST, CommunicationLinkProtocol.UNSET }
                : NoProtocol;
        }
    }
}
