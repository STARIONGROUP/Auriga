// ------------------------------------------------------------------------------------------------
// <copyright file="InterfaceExtensions.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Extensions
{
    using System.Collections.Concurrent;
    using System.Collections.Generic;
    using System.Linq;
    using System;

    using Auriga.Core;
    using Auriga.Model.Capellacore;
    using Auriga.Model.Cs;
    using Auriga.Model.Ctx;
    using Auriga.Model.Epbs;
    using Auriga.Model.Fa;
    using Auriga.Model.Information.Communication;
    using Auriga.Model.Information;
    using Auriga.Model.Interaction;
    using Auriga.Model.La;
    using Auriga.Model.Modellingcore;
    using Auriga.Model.Oa;
    using Auriga.Model.Pa;

    /// <summary>
    /// Query extensions for <see cref="IInterface"/>, for the communication links of components, and for the exchange
    /// items that both name.
    /// </summary>
    public static class InterfaceExtensions
    {
        /// <summary>
        /// The components an interface has to do with: those that implement or use it, and those that own a
        /// port that provides or requires it.
        /// </summary>
        /// <param name="element">the interface</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the components, each once</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="element"/> or <paramref name="index"/> is <c>null</c></exception>
        public static List<IComponent> QueryRelatedComponents(this IInterface element, IModelIndex index)
        {
            Guard.NotNull(element, nameof(element));
            Guard.NotNull(index, nameof(index));

            var ports = index.QueryReferencers<IPort>(element, nameof(IPort.RequiredInterfaces))
                .Concat(index.QueryReferencers<IPort>(element, nameof(IPort.ProvidedInterfaces)));

            return element.QueryImplementorComponents(index)
                .Concat(element.QueryUserComponents(index))
                .Concat(ports.Select(port => port.Container).OfType<IComponent>())
                .Distinct()
                .ToList();
        }

        /// <summary>
        /// Tells whether a communication link sends: whether its component is the origin of the exchange
        /// item.
        /// </summary>
        /// <param name="link">the communication link</param>
        /// <returns>whether the kind of the link is one of the sending kinds</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="link"/> is <c>null</c></exception>
        public static bool IsSender(this ICommunicationLink link)
        {
            Guard.NotNull(link, nameof(link));

            return IsSendingKind(link.Kind);
        }

        /// <summary>
        /// Tells whether a communication link receives: whether its component is the destination of the
        /// exchange item.
        /// </summary>
        /// <param name="link">the communication link</param>
        /// <returns>whether the kind of the link is one of the receiving kinds</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="link"/> is <c>null</c></exception>
        public static bool IsReceiver(this ICommunicationLink link)
        {
            Guard.NotNull(link, nameof(link));

            return IsReceivingKind(link.Kind);
        }

        /// <summary>
        /// Counts the exchange items of an interface that are in a file that is not loaded.
        /// </summary>
        /// <param name="element">the interface</param>
        /// <returns>the number of such exchange items</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="element"/> is <c>null</c></exception>
        public static int CountUnloadedExchangeItems(this IInterface element)
        {
            Guard.NotNull(element, nameof(element));

            return element.OwnedExchangeItemAllocations.Count(allocation => allocation.LeadsToUnloaded(nameof(IExchangeItemAllocation.AllocatedItem), allocation.AllocatedItem));
        }

        /// <summary>
        /// Tells whether an interface is a technical interface: one that is not structural.
        /// </summary>
        /// <param name="element">the interface</param>
        /// <returns>whether the interface is technical</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="element"/> is <c>null</c></exception>
        public static bool IsTechnical(this IInterface element)
        {
            Guard.NotNull(element, nameof(element));

            return element.Structural == false;
        }

        /// <summary>
        /// Tells whether an interface is in an interface package, directly or in a package inside it.
        /// </summary>
        /// <param name="element">the interface</param>
        /// <param name="package">the interface package, or <c>null</c></param>
        /// <returns>whether the package holds the interface</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="element"/> is <c>null</c></exception>
        public static bool IsInInterfacePkg(this IInterface element, IInterfacePkg? package)
        {
            Guard.NotNull(element, nameof(element));

            if (package == null)
            {
                return false;
            }

            for (var current = element.Container; current is IInterfacePkg; current = current.Container)
            {
                if (ReferenceEquals(current, package))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Tells whether an interface of the logical architecture is realized by an interface of the
        /// physical architecture through a logical interface realization.
        /// </summary>
        /// <param name="element">the interface</param>
        /// <param name="index">the index of the model</param>
        /// <returns>whether the interface is realized</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="element"/> or <paramref name="index"/> is <c>null</c></exception>
        public static bool IsRealizedLogicalInterface(this IInterface element, IModelIndex index)
        {
            Guard.NotNull(element, nameof(element));
            Guard.NotNull(index, nameof(index));

            return element.QueryIncomingTraces(index).OfType<ILogicalInterfaceRealization>().Any();
        }

        /// <summary>
        /// Tells whether the exchange item of a communication link is in a file that is not loaded. Capella
        /// keeps an empty exchange item for it, which is not null and differs from every other exchange item,
        /// also from the one another link has for the same reference.
        /// </summary>
        /// <param name="link">the communication link</param>
        /// <returns>whether its exchange item is in a file that is not loaded</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="link"/> is <c>null</c></exception>
        public static bool HasUnloadedExchangeItem(this ICommunicationLink link)
        {
            Guard.NotNull(link, nameof(link));

            return link.QueryEnd(nameof(ICommunicationLink.ExchangeItem), link.ExchangeItem).IsUnloaded;
        }

        /// <summary>
        /// Tells whether the exchange item of an allocation is in a file that is not loaded. Capella keeps
        /// an empty exchange item for it, which is not null and differs from every other exchange item, also
        /// from the one another allocation has for the same reference.
        /// </summary>
        /// <param name="allocation">the exchange item allocation</param>
        /// <returns>whether its exchange item is in a file that is not loaded</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="allocation"/> is <c>null</c></exception>
        public static bool HasUnloadedExchangeItem(this IExchangeItemAllocation allocation)
        {
            Guard.NotNull(allocation, nameof(allocation));

            return allocation.QueryEnd(nameof(IExchangeItemAllocation.AllocatedItem), allocation.AllocatedItem).IsUnloaded;
        }

        /// <summary>
        /// The kind of an element of an exchange item; an element that does not state its kind is a type.
        /// </summary>
        /// <param name="element">the element of an exchange item</param>
        /// <returns>the kind</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="element"/> is <c>null</c></exception>
        public static ElementKind KindOrDefault(this IExchangeItemElement element)
        {
            Guard.NotNull(element, nameof(element));

            return element.Kind ?? ElementKind.TYPE;
        }

        /// <summary>
        /// The kind of a communication link; a link that does not state its kind has none.
        /// </summary>
        /// <param name="link">the communication link</param>
        /// <returns>the kind</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="link"/> is <c>null</c></exception>
        public static CommunicationLinkKind KindOrDefault(this ICommunicationLink link)
        {
            Guard.NotNull(link, nameof(link));

            return link.Kind ?? CommunicationLinkKind.UNSET;
        }

        /// <summary>
        /// The protocol of a communication link; a link that does not state its protocol has none.
        /// </summary>
        /// <param name="link">the communication link</param>
        /// <returns>the protocol</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="link"/> is <c>null</c></exception>
        public static CommunicationLinkProtocol ProtocolOrDefault(this ICommunicationLink link)
        {
            Guard.NotNull(link, nameof(link));

            return link.Protocol ?? CommunicationLinkProtocol.UNSET;
        }

        /// <summary>
        /// Tells whether a kind of communication link is a sending kind.
        /// </summary>
        /// <param name="kind">the kind</param>
        /// <returns>whether it is produce, send, call, write or transmit</returns>
        private static bool IsSendingKind(CommunicationLinkKind? kind)
        {
            return kind == CommunicationLinkKind.PRODUCE
                   || kind == CommunicationLinkKind.SEND
                   || kind == CommunicationLinkKind.CALL
                   || kind == CommunicationLinkKind.WRITE
                   || kind == CommunicationLinkKind.TRANSMIT;
        }

        /// <summary>
        /// Tells whether a kind of communication link is a receiving kind.
        /// </summary>
        /// <param name="kind">the kind</param>
        /// <returns>whether it is receive, consume, execute, access or acquire</returns>
        private static bool IsReceivingKind(CommunicationLinkKind? kind)
        {
            return kind == CommunicationLinkKind.RECEIVE
                   || kind == CommunicationLinkKind.CONSUME
                   || kind == CommunicationLinkKind.EXECUTE
                   || kind == CommunicationLinkKind.ACCESS
                   || kind == CommunicationLinkKind.ACQUIRE;
        }
    }
}
