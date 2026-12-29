// ------------------------------------------------------------------------------------------------
// <copyright file="SequenceMessageRules.cs" company="Starion Group S.A.">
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
    using Auriga.Model.Cs;
    using Auriga.Model.Information;
    using Auriga.Model.Information.Communication;
    using Auriga.Model.Interaction;
    using Auriga.Model.Modellingcore;
    using Auriga.Model.Oa;
    using Auriga.Validation.Rules.Common;

    /// <summary>
    /// The checks of the category <c>design/well-formedness/scenarios</c> on a sequence message and the
    /// operation it invokes: that there is one, and that its name, its exchange items, its kind and the
    /// interfaces of the components at both ends agree with the message.
    /// </summary>
    public sealed class SequenceMessageRules : RuleChecker
    {
        /// <summary>
        /// DCOM_24: a message carries exchange items when the operation it invokes has some. An exchange
        /// item of a file that is not loaded is an exchange item, at the message as well as at the operation.
        /// </summary>
        /// <param name="element">the message</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DCOM_24")]
        public IEnumerable<Violation> CheckMessageCarriesItemsOfOperation(ISequenceMessage element, IValidationContext context)
        {
            var operation = element.KindOrDefault() == MessageKind.TIMER ? default : element.QueryInvokedOperationEnd();

            if (operation.IsAbsent
                || element.ExchangedItems.Count > 0
                || element.CountUnloaded(nameof(ISequenceMessage.ExchangedItems)) > 0
                || ScenariosHelpers.CountExchangeItemsOfOperation(operation) == 0)
            {
                yield break;
            }

            var message = $"{element.Describe()} carries no exchange item, while {operation.Describe("the exchange item allocation")} that it invokes has exchange items.";

            yield return operation.Element == null ? Violation(element, message) : Violation(element, message, operation.Element);
        }

        /// <summary>
        /// DWF_DS_03: a message of an interface scenario has both ends, and the operation events at its
        /// ends name an operation.
        /// </summary>
        /// <param name="element">the message</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_DS_03")]
        public IEnumerable<Violation> CheckMessageEndsHaveOperation(ISequenceMessage element, IValidationContext context)
        {
            if (!(element.Container is IScenario scenario) || scenario.KindOrDefault() != ScenarioKind.INTERFACE)
            {
                yield break;
            }

            var receiving = element.ReceivingEnd;
            var sending = element.SendingEnd;

            var broken = receiving == null
                         || (receiving.Event is IEventReceiptOperation && receiving.Event.QueryOperationEnd().IsAbsent)
                         || sending == null
                         || (sending.Event is IEventSentOperation && sending.Event.QueryOperationEnd().IsAbsent);

            if (broken)
            {
                yield return Violation(element, $"{element.Describe()} misses an end, or an event at one of its ends has no operation.");
            }
        }

        /// <summary>
        /// DWF_DS_04: in an interface scenario outside the operational analysis, the receiving component
        /// implements or provides an interface with the exchange item of the message, and the sending
        /// component uses or requires one.
        /// </summary>
        /// <param name="element">the message</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_DS_04")]
        public IEnumerable<Violation> CheckOperationFitsInterfaces(ISequenceMessage element, IValidationContext context)
        {
            var index = context.Index;

            if (!(element.Container is IScenario scenario)
                || scenario.KindOrDefault() != ScenarioKind.INTERFACE
                || element.QueryBlockArchitecture() is IOperationalAnalysis
                || element.KindOrDefault() == MessageKind.REPLY
                || element.QueryInvokedOperationEnd().IsAbsent)
            {
                yield break;
            }

            var senderEnd = element.SendingEnd.QueryTypeEndOfCovered(index);
            var receiverEnd = element.ReceivingEnd.QueryTypeEndOfCovered(index);

            if (!senderEnd.Is<IComponent>() || !receiverEnd.Is<IComponent>())
            {
                yield break;
            }

            // a component of a file that is not loaded has no interface
            var fits = receiverEnd.Element is IComponent receiver
                       && senderEnd.Element is IComponent sender
                       && HasItem(receiver.QueryAllImplementedAndProvidedInterfaces(index), (element.ReceivingEnd.Event as IEventReceiptOperation)?.Operation, index)
                       && HasItem(sender.QueryAllUsedAndRequiredInterfaces(index), (element.SendingEnd.Event as IEventSentOperation)?.Operation, index);

            if (!fits)
            {
                var related = new[] { scenario, senderEnd.Element, receiverEnd.Element }.OfType<IAurigaElement>();

                yield return Violation(
                    element,
                    $"The operation of {element.Describe()} in {scenario.Describe()} is not in an interface that {receiverEnd.Describe("a component")} implements or provides and that {senderEnd.Describe("a component")} uses or requires.",
                    related.ToArray());
            }
        }

        /// <summary>
        /// DWF_DS_07: a message that is not a timer invokes an operation.
        /// </summary>
        /// <param name="element">the message</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_DS_07")]
        public IEnumerable<Violation> CheckMessageInvokesOperation(ISequenceMessage element, IValidationContext context)
        {
            if (element.KindOrDefault() != MessageKind.TIMER && element.QueryInvokedOperationEnd().IsAbsent)
            {
                var message = element.Container == null
                    ? $"{element.Describe()} invokes no operation."
                    : $"{element.Describe()} in {element.Container.Describe()} invokes no operation.";

                yield return Violation(element, message);
            }
        }

        /// <summary>
        /// DWF_DS_09: a message that is not a reply carries only exchange items of the operation it invokes.
        /// </summary>
        /// <param name="element">the message</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_DS_09")]
        public IEnumerable<Violation> CheckMessageItemsAreOfOperation(ISequenceMessage element, IValidationContext context)
        {
            if (element.KindOrDefault() == MessageKind.REPLY || element.QueryInvokedOperationEnd().IsAbsent)
            {
                yield break;
            }

            // an operation of a file that is not loaded has no exchange item, and an exchange item of a file
            // that is not loaded is an item of the message only
            var allowed = element.QueryExchangeItemsOfOperation(context.Index);
            var foreign = element.ExchangedItems.Where(item => item != null && !allowed.Contains(item)).ToArray();
            var unloaded = element.CountUnloaded(nameof(ISequenceMessage.ExchangedItems));

            if (foreign.Length + unloaded > 0)
            {
                var names = string.Join(", ", foreign.Select(item => item.Describe()).Concat(Enumerable.Repeat("an exchange item of a file that is not loaded", unloaded)));

                yield return Violation(element, $"{element.Describe()} carries exchange items that the operation it invokes does not have: {names}.", foreign);
            }
        }

        /// <summary>
        /// DWF_DS_12: a message has the name of the operation at its receiving end; for an exchange item
        /// allocation that is the name of the allocated exchange item.
        /// </summary>
        /// <param name="element">the message</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_DS_12")]
        public IEnumerable<Violation> CheckMessageHasNameOfOperation(ISequenceMessage element, IValidationContext context)
        {
            var operation = (element.ReceivingEnd?.Event).QueryOperationEnd();

            var named = operation.Element is IExchangeItemAllocation allocation
                ? allocation.QueryEnd(nameof(IExchangeItemAllocation.AllocatedItem), allocation.AllocatedItem)
                : operation;

            // an exchange item allocation of a file that is not loaded has no exchange item
            if (named.IsAbsent || (operation.Element == null && operation.Is<IExchangeItemAllocation>()))
            {
                yield break;
            }

            // an element of a file that is not loaded has no name
            if (named.Element is IAbstractNamedElement loaded)
            {
                if (!string.Equals(loaded.Name, element.Name, StringComparison.Ordinal))
                {
                    yield return Violation(element, $"{element.Describe()} does not have the name of {loaded.Describe()}, the operation it invokes.", loaded);
                }
            }
            else if (element.Name != null)
            {
                yield return Violation(element, $"{element.Describe()} does not have the name of the operation it invokes, which is in a file that is not loaded and so has no name.");
            }
        }

        /// <summary>
        /// DWF_DS_17: the kind of a message that invokes an exchange item of the mechanism operation agrees
        /// with the protocol its allocation is sent with: none, synchronous or asynchronous.
        /// </summary>
        /// <param name="element">the message</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_DS_17")]
        public IEnumerable<Violation> CheckMessageKindFitsProtocol(ISequenceMessage element, IValidationContext context)
        {
            if (!(element.QueryInvokedOperation(context.Index) is IExchangeItemAllocation allocation)
                || allocation.AllocatedItem == null
                || allocation.AllocatedItem.ExchangeMechanism != ExchangeMechanism.OPERATION)
            {
                yield break;
            }

            var protocol = allocation.SendProtocol ?? CommunicationLinkProtocol.UNSET;

            var differs = element.KindOrDefault() switch
            {
                MessageKind.UNSET => protocol != CommunicationLinkProtocol.UNSET,
                MessageKind.SYNCHRONOUS_CALL => protocol != CommunicationLinkProtocol.SYNCHRONOUS,
                MessageKind.ASYNCHRONOUS_CALL => protocol != CommunicationLinkProtocol.ASYNCHRONOUS,
                _ => false,
            };

            if (differs)
            {
                yield return Violation(element, $"The kind of {element.Describe()} does not agree with the protocol its exchange item is sent with.", allocation);
            }
        }

        /// <summary>
        /// Tells whether one of a set of interfaces has the exchange item of an operation. An exchange item
        /// of a file that is not loaded is the item of its own allocation only, so an interface has it when it
        /// holds that allocation.
        /// </summary>
        /// <param name="interfaces">the interfaces</param>
        /// <param name="operation">the operation, or <c>null</c></param>
        /// <param name="index">the index of the model</param>
        /// <returns>whether an interface has the item; never for an operation without an exchange item</returns>
        private static bool HasItem(IEnumerable<IInterface> interfaces, IAbstractEventOperation? operation, IModelIndex index)
        {
            if (!(operation is IExchangeItemAllocation allocation))
            {
                return false;
            }

            if (allocation.AllocatedItem != null)
            {
                return interfaces.Any(contract => contract.QueryExchangeItems(index).Contains(allocation.AllocatedItem));
            }

            return allocation.QueryEnd(nameof(IExchangeItemAllocation.AllocatedItem), null).IsUnloaded
                   && interfaces.Any(contract => contract.OwnedExchangeItemAllocations.Contains(allocation));
        }
    }
}
