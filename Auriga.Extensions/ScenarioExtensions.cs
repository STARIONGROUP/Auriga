// ------------------------------------------------------------------------------------------------
// <copyright file="ScenarioExtensions.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Extensions
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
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
    /// Query extensions for <see cref="IScenario"/>, and for its messages, instance roles and state fragments.
    /// </summary>
    public static class ScenarioExtensions
    {
        /// <summary>
        /// Tells whether a sequence message has a reply: an execution starts at the end where the message
        /// arrives and finishes at the end of a message.
        /// </summary>
        /// <param name="message">the message</param>
        /// <param name="index">the index of the model</param>
        /// <returns>whether the message has a reply</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="message"/> or <paramref name="index"/> is <c>null</c></exception>
        public static bool HasReply(this ISequenceMessage message, IModelIndex index)
        {
            Guard.NotNull(message, nameof(message));
            Guard.NotNull(index, nameof(index));

            if (message.ReceivingEnd == null)
            {
                return false;
            }

            var finish = index.QueryReferencers<IExecution>(message.ReceivingEnd, nameof(ITimeLapse.Start))
                .Select(execution => execution.Finish)
                .OfType<IMessageEnd>()
                .FirstOrDefault();

            return finish?.QueryMessage(index) != null;
        }

        /// <summary>
        /// The instance an instance role stands for, also when it is in a file that is not loaded.
        /// </summary>
        /// <param name="role">the instance role, or <c>null</c></param>
        /// <returns>the end of the reference to the instance; an end that leads nowhere without a role</returns>
        public static ReferenceEnd QueryInstanceEnd(this IInstanceRole? role)
        {
            return role == null ? default : role.QueryEnd(nameof(IInstanceRole.RepresentedInstance), role.RepresentedInstance);
        }

        /// <summary>
        /// The type of the instance an instance role stands for, also when that type is in a file that is
        /// not loaded. An instance of a file that is not loaded has no type, as the empty element Capella
        /// keeps for it has none.
        /// </summary>
        /// <param name="role">the instance role, or <c>null</c></param>
        /// <returns>the end of the reference to the type; an end that leads nowhere without a loaded instance</returns>
        public static ReferenceEnd QueryTypeEnd(this IInstanceRole? role)
        {
            var instance = role?.RepresentedInstance;

            return instance == null ? default : instance.QueryTypeEnd();
        }

        /// <summary>
        /// The instance behind the instance role an end is on, also when it is in a file that is not loaded.
        /// </summary>
        /// <param name="end">the end, or <c>null</c></param>
        /// <param name="index">the index of the model</param>
        /// <returns>the end of the reference to the instance</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="index"/> is <c>null</c></exception>
        public static ReferenceEnd QueryInstanceEndOfCovered(this IAbstractEnd? end, IModelIndex index)
        {
            Guard.NotNull(index, nameof(index));

            return (end?.QueryCovered(index)).QueryInstanceEnd();
        }

        /// <summary>
        /// The type of the instance behind the instance role an end is on, also when that type is in a file
        /// that is not loaded.
        /// </summary>
        /// <param name="end">the end, or <c>null</c></param>
        /// <param name="index">the index of the model</param>
        /// <returns>the end of the reference to the type</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="index"/> is <c>null</c></exception>
        public static ReferenceEnd QueryTypeEndOfCovered(this IAbstractEnd? end, IModelIndex index)
        {
            Guard.NotNull(index, nameof(index));

            return (end?.QueryCovered(index)).QueryTypeEnd();
        }

        /// <summary>
        /// The operation of an event that sends or receives an operation, also when the operation is in a
        /// file that is not loaded.
        /// </summary>
        /// <param name="operationEvent">the event, or <c>null</c></param>
        /// <returns>the end of the reference to the operation; an end that leads nowhere for another event</returns>
        public static ReferenceEnd QueryOperationEnd(this IEvent? operationEvent)
        {
            return operationEvent switch
            {
                IEventReceiptOperation receipt => receipt.QueryEnd(nameof(IEventReceiptOperation.Operation), receipt.Operation),
                IEventSentOperation sent => sent.QueryEnd(nameof(IEventSentOperation.Operation), sent.Operation),
                _ => default,
            };
        }

        /// <summary>
        /// The operation a message invokes, also when it is in a file that is not loaded: that of the
        /// receipt event at its receiving end, else that of the sending event at its sending end.
        /// </summary>
        /// <param name="message">the message</param>
        /// <returns>the end of the reference to the operation</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="message"/> is <c>null</c></exception>
        public static ReferenceEnd QueryInvokedOperationEnd(this ISequenceMessage message)
        {
            Guard.NotNull(message, nameof(message));

            if (message.ReceivingEnd?.Event is IEventReceiptOperation receipt)
            {
                return receipt.QueryOperationEnd();
            }

            return (message.SendingEnd?.Event as IEventSentOperation).QueryOperationEnd();
        }

        /// <summary>
        /// The kind of a message; a message without a kind has the kind that is not set.
        /// </summary>
        /// <param name="message">the message</param>
        /// <returns>the kind</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="message"/> is <c>null</c></exception>
        public static MessageKind KindOrDefault(this ISequenceMessage message)
        {
            Guard.NotNull(message, nameof(message));

            return message.Kind ?? MessageKind.UNSET;
        }

        /// <summary>
        /// The kind of a scenario; a scenario without a kind has the kind that is not set.
        /// </summary>
        /// <param name="scenario">the scenario</param>
        /// <returns>the kind</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="scenario"/> is <c>null</c></exception>
        public static ScenarioKind KindOrDefault(this IScenario scenario)
        {
            Guard.NotNull(scenario, nameof(scenario));

            return scenario.Kind ?? ScenarioKind.UNSET;
        }

        /// <summary>
        /// Tells whether a message is a call, synchronous or not.
        /// </summary>
        /// <param name="message">the message</param>
        /// <returns>whether the message is a call</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="message"/> is <c>null</c></exception>
        public static bool IsCall(this ISequenceMessage message)
        {
            Guard.NotNull(message, nameof(message));

            return message.KindOrDefault() == MessageKind.SYNCHRONOUS_CALL || message.KindOrDefault() == MessageKind.ASYNCHRONOUS_CALL;
        }

        /// <summary>
        /// Tells whether a scenario shows functions: one of its instance roles stands for a function, also
        /// for a function of a file that is not loaded.
        /// </summary>
        /// <param name="scenario">the scenario</param>
        /// <returns>whether the scenario is a scenario of functions</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="scenario"/> is <c>null</c></exception>
        public static bool IsFunctional(this IScenario scenario)
        {
            Guard.NotNull(scenario, nameof(scenario));

            return scenario.OwnedInstanceRoles.Any(role => role.QueryInstanceEnd().Is<IAbstractFunction>());
        }

        /// <summary>
        /// Tells whether a scenario shows the exchanges between components or entities: a data flow scenario,
        /// or an interaction scenario without a function among its instance roles.
        /// </summary>
        /// <param name="scenario">the scenario</param>
        /// <returns>whether the scenario is an exchange scenario</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="scenario"/> is <c>null</c></exception>
        public static bool IsExchangeScenario(this IScenario scenario)
        {
            Guard.NotNull(scenario, nameof(scenario));

            return scenario.KindOrDefault() == ScenarioKind.DATA_FLOW
                   || (scenario.KindOrDefault() == ScenarioKind.INTERACTION && !scenario.IsFunctional());
        }

        /// <summary>
        /// The exchange items that the operation a message invokes carries: those of a functional exchange,
        /// those of a component exchange, or the one item of an exchange item allocation. An allocation
        /// without an item gives one empty entry, as it counts as an item that is not known.
        /// </summary>
        /// <param name="message">the message</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the exchange items</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="message"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IReadOnlyList<IAbstractExchangeItem?> QueryExchangeItemsOfOperation(this ISequenceMessage message, IModelIndex index)
        {
            Guard.NotNull(message, nameof(message));
            Guard.NotNull(index, nameof(index));

            return message.QueryInvokedOperation(index) switch
            {
                IFunctionalExchange functional => functional.ExchangedItems.ToList<IAbstractExchangeItem?>(),
                IComponentExchange component => component.ConvoyedInformations.ToList<IAbstractExchangeItem?>(),
                IExchangeItemAllocation allocation => new IAbstractExchangeItem?[] { allocation.AllocatedItem },
                _ => new List<IAbstractExchangeItem?>(),
            };
        }

        /// <summary>
        /// The operation at one end of a message, also when it is in a file that is not loaded: that of the
        /// receipt event at the receiving end, or of the sending event at the sending end.
        /// </summary>
        /// <param name="end">the end of a message</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the end of the reference to the operation</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="end"/> or <paramref name="index"/> is <c>null</c></exception>
        public static ReferenceEnd QueryEventOperationEnd(this IMessageEnd end, IModelIndex index)
        {
            Guard.NotNull(end, nameof(end));
            Guard.NotNull(index, nameof(index));

            var message = end.QueryMessage(index);

            if (message == null)
            {
                return default;
            }

            if (ReferenceEquals(message.ReceivingEnd, end))
            {
                return (end.Event as IEventReceiptOperation).QueryOperationEnd();
            }

            return ReferenceEquals(message.SendingEnd, end) ? (end.Event as IEventSentOperation).QueryOperationEnd() : default;
        }

        /// <summary>
        /// The instance role a state fragment is on: the first one its start covers, else the first one its
        /// finish covers.
        /// </summary>
        /// <param name="fragment">the state fragment</param>
        /// <returns>the instance role, or <c>null</c></returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="fragment"/> is <c>null</c></exception>
        public static IInstanceRole? QueryCoveredInstanceRole(this IStateFragment fragment)
        {
            Guard.NotNull(fragment, nameof(fragment));

            return fragment.Start?.CoveredInstanceRoles.FirstOrDefault() ?? fragment.Finish?.CoveredInstanceRoles.FirstOrDefault();
        }

        /// <summary>
        /// The type of the instance on the lifeline that an end of a scenario covers, such as the component
        /// that sends or receives a message.
        /// </summary>
        /// <param name="end">the end, which may be absent</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the type, or <c>null</c> when the end, its lifeline, the instance or its type is absent</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="index"/> is <c>null</c></exception>
        public static IAbstractType? QueryTypeOfCovered(this IAbstractEnd? end, IModelIndex index)
        {
            Guard.NotNull(index, nameof(index));

            return end?.QueryCovered(index)?.RepresentedInstance?.AbstractType;
        }

        /// <summary>
        /// The scenario that a scenario refines. When it refines several, the last one counts.
        /// </summary>
        /// <param name="scenario">the refining scenario</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the refined scenario, or <c>null</c> when the scenario refines none</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="scenario"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IScenario? QueryRefinedScenario(this IScenario scenario, IModelIndex index)
        {
            Guard.NotNull(scenario, nameof(scenario));
            Guard.NotNull(index, nameof(index));

            return scenario.QueryRefinementTargets<IScenario>(index).LastOrDefault();
        }
    }
}
