// ------------------------------------------------------------------------------------------------
// <copyright file="SequenceMessageTimingRules.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Rules.Scenarios
{
    using System.Collections.Generic;
    using System.Linq;

    using Auriga.Core;
    using Auriga.Extensions;
    using Auriga.Model.Cs;
    using Auriga.Model.Information;
    using Auriga.Model.Information.Communication;
    using Auriga.Model.Interaction;
    using Auriga.Validation.Rules.Common;

    /// <summary>
    /// The checks of the category <c>design/well-formedness/scenarios</c> on where a sequence message is on
    /// the lifelines of its scenario: timers, and the reading of shared data.
    /// </summary>
    public sealed class SequenceMessageTimingRules : RuleChecker
    {
        /// <summary>
        /// The name of the access that reads shared data.
        /// </summary>
        private const string Read = "READ";

        /// <summary>
        /// The name of the access that writes shared data.
        /// </summary>
        private const string Write = "WRITE";

        /// <summary>
        /// DWF_DS_13: a timer message starts and ends on the same instance role.
        /// </summary>
        /// <param name="element">the message</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_DS_13")]
        public IEnumerable<Violation> CheckTimerIsReflexive(ISequenceMessage element, IValidationContext context)
        {
            if (element.KindOrDefault() != MessageKind.TIMER)
            {
                yield break;
            }

            if (element.SendingEnd == null || element.ReceivingEnd == null)
            {
                yield return Violation(element, $"Timer {element.Describe()} misses an end, so it does not start and end on the same instance role.");

                yield break;
            }

            var sender = element.SendingEnd.QueryCovered(context.Index);

            // a sending end on no instance role cannot be compared: nothing is reported
            if (sender != null && !ReferenceEquals(sender, element.ReceivingEnd.QueryCovered(context.Index)))
            {
                yield return Violation(element, $"Timer {element.Describe()} does not start and end on the same instance role.");
            }
        }

        /// <summary>
        /// DWF_DS_14: a message that cancels a timer comes after a message that arms a timer on the same
        /// instance role, and before that timer ends.
        /// </summary>
        /// <param name="element">the message</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_DS_14")]
        public IEnumerable<Violation> CheckCancelTimerIsInArmTimer(ISequenceMessage element, IValidationContext context)
        {
            if (element.KindOrDefault() != MessageKind.TIMER
                || !(element.Container is IScenario scenario)
                || !(element.SendingEnd?.Event is ICancelTimerEvent))
            {
                yield break;
            }

            var role = element.SendingEnd.QueryCovered(context.Index);
            var armed = false;

            foreach (var fragment in scenario.OwnedInteractionFragments)
            {
                if (fragment is IAbstractEnd end && end.Event is IArmTimerEvent)
                {
                    // without an instance role the ends of the arm timers cannot be told apart: nothing is reported
                    if (role == null)
                    {
                        yield break;
                    }

                    armed ^= ReferenceEquals(role, end.QueryCovered(context.Index));
                }

                if (ReferenceEquals(fragment, element.SendingEnd))
                {
                    if (!armed)
                    {
                        yield return Violation(element, $"{element.Describe()} cancels a timer, but is not between the two ends of a message that arms a timer on the same instance role.");
                    }

                    yield break;
                }
            }
        }

        /// <summary>
        /// DWF_DS_15: in an interface scenario, a message that reads shared data starts an execution that is
        /// directly inside an execution started by a message that writes shared data.
        /// </summary>
        /// <param name="element">the message</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_DS_15")]
        public IEnumerable<Violation> CheckSharedDataReadIsInExecution(ISequenceMessage element, IValidationContext context)
        {
            var index = context.Index;

            if (!(element.Container is IScenario scenario)
                || scenario.KindOrDefault() != ScenarioKind.INTERFACE
                || !IsSharedDataAccess(element, index)
                || NameAccess(element, index) != Read)
            {
                yield break;
            }

            var executions = scenario.OwnedTimeLapses.OfType<IExecution>().ToList();
            var started = executions.TakeWhile(execution => execution.Start != null).FirstOrDefault(execution => ReferenceEquals(execution.Start, element.ReceivingEnd));

            // an execution without a start before the one the message starts makes the search impossible: nothing is reported
            if (started == null && executions.Any(execution => execution.Start == null))
            {
                yield break;
            }

            foreach (var outer in executions)
            {
                if (started == null || !(outer.Start is IMessageEnd start) || !QueryExecutionsDirectlyInside(outer, scenario, executions, index).Contains(started))
                {
                    continue;
                }

                var writer = start.QueryMessage(index);
                var access = writer == null ? null : NameAccess(writer, index);

                // an outer execution whose message cannot be named: nothing is reported
                if (access == null || access == Write)
                {
                    yield break;
                }
            }

            var sender = element.SendingEnd.QueryTypeEndOfCovered(index);
            var receiver = element.ReceivingEnd.QueryTypeEndOfCovered(index);

            if (!sender.IsAbsent && !receiver.IsAbsent)
            {
                yield return Violation(
                    element,
                    $"{element.Describe()} between {sender.Describe("an element")} and {receiver.Describe("an element")} reads shared data outside an execution that a message that writes shared data started.",
                    new[] { sender.Element, receiver.Element }.OfType<IAurigaElement>().ToArray());
            }
        }

        /// <summary>
        /// Tells whether a message is an access to shared data: it has both ends, and one of them is on an
        /// instance role that stands for an instance of an exchange item, also for one of a file that is not
        /// loaded.
        /// </summary>
        /// <param name="message">the message</param>
        /// <param name="index">the index of the model</param>
        /// <returns>whether the message accesses shared data</returns>
        private static bool IsSharedDataAccess(ISequenceMessage message, IModelIndex index)
        {
            return message.SendingEnd != null
                   && message.ReceivingEnd != null
                   && (message.SendingEnd.QueryInstanceEndOfCovered(index).Is<IExchangeItemInstance>()
                       || message.ReceivingEnd.QueryInstanceEndOfCovered(index).Is<IExchangeItemInstance>());
        }

        /// <summary>
        /// The executions on the instance role of an execution that start while that execution is the
        /// innermost one that runs.
        /// </summary>
        /// <param name="outer">the execution</param>
        /// <param name="scenario">the scenario</param>
        /// <param name="executions">the executions of the scenario</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the executions directly inside the execution</returns>
        private static List<IExecution> QueryExecutionsDirectlyInside(IExecution outer, IScenario scenario, List<IExecution> executions, IModelIndex index)
        {
            var inside = new List<IExecution>();
            var running = new List<IExecution>();
            var role = outer.QueryCovered(index);
            var onRole = executions.Where(execution => ReferenceEquals(execution.QueryCovered(index), role)).ToList();

            foreach (var end in scenario.OwnedInteractionFragments.OfType<IAbstractEnd>().Where(end => ReferenceEquals(end.QueryCovered(index), role)))
            {
                foreach (var execution in onRole)
                {
                    if (ReferenceEquals(execution.Start, end))
                    {
                        if (running.Count > 0 && ReferenceEquals(running[running.Count - 1], outer))
                        {
                            inside.Add(execution);
                        }

                        running.Add(execution);
                    }

                    if (ReferenceEquals(execution.Finish, end))
                    {
                        running.Remove(execution);
                    }
                }
            }

            return inside;
        }

        /// <summary>
        /// Names the access to shared data or to an event that a message between a component and an
        /// instance of an exchange item is, such as <c>READ</c> or <c>WRITE</c>.
        /// </summary>
        /// <param name="message">the message</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the name, empty when there is none, or <c>null</c> when the model is too incomplete to tell</returns>
        private static string? NameAccess(ISequenceMessage message, IModelIndex index)
        {
            var kind = message.KindOrDefault();

            if (kind == MessageKind.DELETE || kind == MessageKind.REPLY)
            {
                return string.Empty;
            }

            if (message.SendingEnd == null || message.ReceivingEnd == null)
            {
                return null;
            }

            var operation = (message.SendingEnd.Event as IEventSentOperation).QueryOperationEnd();

            if (operation.IsAbsent)
            {
                return string.Empty;
            }

            if (!operation.Is<IExchangeItemAllocation>()
                || !TryGetParties(message.SendingEnd.QueryCovered(index), message.ReceivingEnd.QueryCovered(index), out var component, out var item))
            {
                return null;
            }

            if (item.IsAbsent)
            {
                return string.Empty;
            }

            // an allocation of a file that is not loaded has no protocol
            var allocation = operation.Element as IExchangeItemAllocation;

            return (kind == MessageKind.CREATE ? NameCreation(allocation, component, item) : null) ?? NameAccess(allocation, component, item, index);
        }

        /// <summary>
        /// Gets the component and the exchange item at the two ends of an access: the exchange item is the
        /// type of the instance at the sending end when that is an instance of an exchange item, else the
        /// type of the instance at the receiving end.
        /// </summary>
        /// <param name="source">the sending instance role, or <c>null</c></param>
        /// <param name="target">the receiving instance role, or <c>null</c></param>
        /// <param name="component">the end of the reference to the component; it leads nowhere when the instance has no type</param>
        /// <param name="item">the end of the reference to the exchange item; it leads nowhere when the instance has no type</param>
        /// <returns><c>false</c> when an instance role or its instance misses, or a type is of another kind</returns>
        private static bool TryGetParties(IInstanceRole? source, IInstanceRole? target, out ReferenceEnd component, out ReferenceEnd item)
        {
            component = default;
            item = default;

            var sender = source.QueryInstanceEnd();

            if (sender.IsAbsent || target.QueryInstanceEnd().IsAbsent)
            {
                return false;
            }

            // an instance of a file that is not loaded is of the class the file names and has no type; a type
            // of a file that is not loaded is of the class the file names
            var senderIsItem = sender.Is<IExchangeItemInstance>();

            item = (senderIsItem ? source : target).QueryTypeEnd();
            component = (senderIsItem ? target : source).QueryTypeEnd();

            return (item.IsAbsent || item.Is<IExchangeItem>()) && (component.IsAbsent || component.Is<IComponent>());
        }

        /// <summary>
        /// Names the access of a message that creates the instance of an exchange item.
        /// </summary>
        /// <param name="allocation">the allocation of the exchange item that the message invokes, or <c>null</c> when it is in a file that is not loaded</param>
        /// <param name="component">the end of the reference to the component</param>
        /// <param name="item">the end of the reference to the exchange item; one of a file that is not loaded has no mechanism</param>
        /// <returns>the name, or <c>null</c> when the creation has no name of its own</returns>
        private static string? NameCreation(IExchangeItemAllocation? allocation, ReferenceEnd component, ReferenceEnd item)
        {
            var mechanism = (item.Element as IExchangeItem)?.ExchangeMechanism;

            if (mechanism == ExchangeMechanism.SHARED_DATA)
            {
                return "CREATE";
            }

            if (mechanism != ExchangeMechanism.EVENT)
            {
                return null;
            }

            var protocol = allocation?.SendProtocol ?? CommunicationLinkProtocol.UNSET;

            if (protocol != CommunicationLinkProtocol.UNSET)
            {
                return protocol.ToString();
            }

            var link = (component.Element as IComponent)?.OwnedCommunicationLinks.FirstOrDefault(candidate => ReferenceEquals(candidate.ExchangeItem, item.Element));

            return link == null ? null : (link.Protocol ?? CommunicationLinkProtocol.UNSET).ToString();
        }

        /// <summary>
        /// Names the access of a message from how the component is linked to the exchange item: a component
        /// that uses an interface with the item writes it, otherwise the protocol of the allocation or of
        /// the communication link of the component tells.
        /// </summary>
        /// <param name="allocation">the allocation of the exchange item that the message invokes, or <c>null</c> when it is in a file that is not loaded</param>
        /// <param name="component">the end of the reference to the component; one of a file that is not loaded uses no interface and has no link</param>
        /// <param name="item">the end of the reference to the exchange item; one of a file that is not loaded has no mechanism and is the item of no allocation or link</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the name, or <c>null</c> when there is no component</returns>
        private static string? NameAccess(IExchangeItemAllocation? allocation, ReferenceEnd component, ReferenceEnd item, IModelIndex index)
        {
            if (component.IsAbsent)
            {
                return null;
            }

            var mechanism = (item.Element as IExchangeItem)?.ExchangeMechanism;
            var isEvent = mechanism == ExchangeMechanism.EVENT;
            var protocol = allocation?.ReceiveProtocol ?? CommunicationLinkProtocol.UNSET;
            var links = item.Element == null ? null : (component.Element as IComponent)?.OwnedCommunicationLinks;

            if (item.Element != null
                && component.Element is IComponent loaded
                && loaded.QueryUsedInterfaces(index).Any(used => used.OwnedExchangeItemAllocations.Any(candidate => ReferenceEquals(candidate.AllocatedItem, item.Element))))
            {
                return isEvent ? "SEND" : Write;
            }

            if (mechanism == ExchangeMechanism.SHARED_DATA && protocol != CommunicationLinkProtocol.UNSET)
            {
                return protocol.ToString();
            }

            var link = links?.FirstOrDefault(candidate => ReferenceEquals(candidate.ExchangeItem, item.Element));

            if (link != null)
            {
                var linkProtocol = link.Protocol ?? CommunicationLinkProtocol.UNSET;

                return linkProtocol != CommunicationLinkProtocol.UNSET ? linkProtocol.ToString() : (link.Kind ?? CommunicationLinkKind.UNSET).ToString();
            }

            return isEvent ? "RECEIVE" : protocol.ToString();
        }
    }
}
