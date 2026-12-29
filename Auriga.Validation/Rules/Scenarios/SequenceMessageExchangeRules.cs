// ------------------------------------------------------------------------------------------------
// <copyright file="SequenceMessageExchangeRules.cs" company="Starion Group S.A.">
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
    using Auriga.Model.Fa;
    using Auriga.Model.Interaction;
    using Auriga.Model.La;
    using Auriga.Model.Modellingcore;
    using Auriga.Model.Oa;
    using Auriga.Model.Pa;
    using Auriga.Validation.Rules.Common;

    /// <summary>
    /// The checks of the category <c>design/well-formedness/scenarios</c> that compare a sequence message
    /// with the rest of the model: with the message it refines, and with the exchanges that exist between
    /// the components or functions at its ends.
    /// </summary>
    public sealed class SequenceMessageExchangeRules : RuleChecker
    {
        /// <summary>
        /// DWF_DS_05: a call in a logical scenario that refines a message of the refined logical scenario
        /// goes between the same components as that message, or between components directly inside them.
        /// </summary>
        /// <param name="element">the message</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_DS_05")]
        public IEnumerable<Violation> CheckRefinedMessageHasSameComponents(ISequenceMessage element, IValidationContext context)
        {
            var index = context.Index;
            var upper = QueryRefinedMessage(element, index);

            if (upper == null)
            {
                yield break;
            }

            var justified = false;

            if (upper.IsCall())
            {
                var sameSender = IsSameOrDirectChild(element.SendingEnd, upper.SendingEnd, index);

                // a sender or receiver that is not a component cannot be compared: nothing is reported
                if (sameSender == null)
                {
                    yield break;
                }

                var sameReceiver = sameSender.Value
                    ? IsSameOrDirectChild(element.ReceivingEnd, upper.ReceivingEnd, index)
                    : false;

                if (sameReceiver == null)
                {
                    yield break;
                }

                justified = sameSender.Value && sameReceiver.Value;
            }

            if (!justified)
            {
                yield return Violation(element, $"The sender and the receiver of {element.Describe()} are not those of {upper.Describe()} that it refines, nor components directly inside them.", upper);
            }
        }

        /// <summary>
        /// DWF_DS_06: a call in a logical scenario that refines a message of the refined logical scenario
        /// invokes the same operations as that message.
        /// </summary>
        /// <param name="element">the message</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_DS_06")]
        public IEnumerable<Violation> CheckRefinedMessageHasSameOperation(ISequenceMessage element, IValidationContext context)
        {
            var index = context.Index;
            var upper = QueryRefinedMessage(element, index);

            if (upper == null || element.ReceivingEnd == null || element.SendingEnd == null || upper.ReceivingEnd == null || upper.SendingEnd == null)
            {
                yield break;
            }

            if (element.ReceivingEnd.QueryEventOperationEnd(index).IsAbsent
                || element.SendingEnd.QueryEventOperationEnd(index).IsAbsent
                || upper.ReceivingEnd.QueryEventOperationEnd(index).IsAbsent
                || upper.SendingEnd.QueryEventOperationEnd(index).IsAbsent)
            {
                yield break;
            }

            if (!HasSameOperation(element.ReceivingEnd, upper.ReceivingEnd, index) || !HasSameOperation(element.SendingEnd, upper.SendingEnd, index))
            {
                yield return Violation(element, $"{element.Describe()} does not invoke the operation of {upper.Describe()} that it refines.", upper);
            }
        }

        /// <summary>
        /// DWF_DS_18: a message of an exchange scenario invokes a functional exchange or a component
        /// exchange that exists between the components or entities at its ends.
        /// </summary>
        /// <param name="element">the message</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_DS_18")]
        public IEnumerable<Violation> CheckExchangeOfExchangeScenario(ISequenceMessage element, IValidationContext context)
        {
            var index = context.Index;

            if (element.KindOrDefault() == MessageKind.REPLY || !(element.Container is IScenario scenario) || !scenario.IsExchangeScenario())
            {
                yield break;
            }

            var operation = element.QueryInvokedOperationEnd();

            if (operation.IsAbsent)
            {
                yield break;
            }

            var problem = DescribeProblemOfExchange(operation, element.SendingEnd?.QueryCovered(index), element.ReceivingEnd?.QueryCovered(index), index);

            if (problem != null)
            {
                var message = $"{element.Describe()} in {scenario.Describe()} invokes {operation.Describe("an operation")}, which is {problem}.";

                yield return operation.Element == null ? Violation(element, message, scenario) : Violation(element, message, scenario, operation.Element);
            }
        }

        /// <summary>
        /// DWF_DS_19: a message of a scenario of functions invokes a functional exchange that goes from the
        /// function of its sender to the function of its receiver, or between functions inside them.
        /// </summary>
        /// <param name="element">the message</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_DS_19")]
        public IEnumerable<Violation> CheckExchangeOfFunctionScenario(ISequenceMessage element, IValidationContext context)
        {
            var index = context.Index;

            if (element.KindOrDefault() == MessageKind.REPLY || !(element.Container is IScenario scenario) || !scenario.IsFunctional())
            {
                yield break;
            }

            var operation = element.QueryInvokedOperationEnd();

            if (operation.IsAbsent)
            {
                yield break;
            }

            var senderEnd = element.SendingEnd.QueryInstanceEndOfCovered(index);
            var receiverEnd = element.ReceivingEnd.QueryInstanceEndOfCovered(index);
            string problem;

            if (!operation.Is<IFunctionalExchange>())
            {
                problem = "is not a functional exchange";
            }
            else if (!senderEnd.Is<IAbstractFunction>() || !receiverEnd.Is<IAbstractFunction>())
            {
                // without a function at both ends there is nothing to compare the exchange with
                yield break;
            }
            else if (IsExchangeBetween(operation, senderEnd, receiverEnd, index))
            {
                yield break;
            }
            else
            {
                problem = $"does not go from {senderEnd.Describe("a function")} to {receiverEnd.Describe("a function")}";
            }

            var message = $"{element.Describe()} in {scenario.Describe()} invokes {operation.Describe("an operation")}, which {problem}.";

            yield return operation.Element == null ? Violation(element, message, scenario) : Violation(element, message, scenario, operation.Element);
        }

        /// <summary>
        /// Tells whether two ends of messages have the same operation. An operation of a file that is not
        /// loaded is the operation of its own event only: it is the same for two ends with the same event,
        /// and another one for two events, also when both name the same element of that file.
        /// </summary>
        /// <param name="one">the first end</param>
        /// <param name="other">the second end</param>
        /// <param name="index">the index of the model</param>
        /// <returns>whether both ends have the same operation</returns>
        private static bool HasSameOperation(IMessageEnd one, IMessageEnd other, IModelIndex index)
        {
            var operation = one.QueryEventOperationEnd(index);

            return operation.Element != null
                ? ReferenceEquals(operation.Element, other.QueryEventOperationEnd(index).Element)
                : ReferenceEquals(one.Event, other.Event);
        }

        /// <summary>
        /// Says what is wrong with the operation a message of an exchange scenario invokes. An exchange of a
        /// file that is not loaded is never one of the exchanges between the ends of the message.
        /// </summary>
        /// <param name="operation">the end of the reference to the operation, loaded or not</param>
        /// <param name="source">the sending instance role, or <c>null</c></param>
        /// <param name="target">the receiving instance role, or <c>null</c></param>
        /// <param name="index">the index of the model</param>
        /// <returns>the problem, to follow the words <c>which is</c>, or <c>null</c> when nothing is reported</returns>
        private static string? DescribeProblemOfExchange(ReferenceEnd operation, IInstanceRole? source, IInstanceRole? target, IModelIndex index)
        {
            if (operation.Is<IComponentExchange>())
            {
                var components = QueryAvailableComponentExchanges(source, target, index);

                return components == null || (operation.Element is IComponentExchange exchange && components.Contains(exchange))
                    ? null
                    : "not an exchange from the component of its sender to the component of its receiver";
            }

            if (operation.Is<IFunctionalExchange>())
            {
                var functional = QueryAvailableFunctionalExchanges(source, target, index);

                return functional == null || (operation.Element is IFunctionalExchange exchange && functional.Contains(exchange))
                    ? null
                    : "not an exchange from a function of its sender to a function of its receiver";
            }

            return "neither a functional exchange nor a component exchange";
        }

        /// <summary>
        /// Tells whether a functional exchange goes from the function at the sending end of a message to the
        /// function at its receiving end, or between functions inside them. A function of a file that is not
        /// loaded has no exchange, and an exchange of a file that is not loaded is at no function.
        /// </summary>
        /// <param name="operation">the end of the reference to the functional exchange</param>
        /// <param name="sender">the end of the reference to the sending function</param>
        /// <param name="receiver">the end of the reference to the receiving function</param>
        /// <param name="index">the index of the model</param>
        /// <returns>whether the exchange goes between the two functions</returns>
        private static bool IsExchangeBetween(ReferenceEnd operation, ReferenceEnd sender, ReferenceEnd receiver, IModelIndex index)
        {
            return operation.Element is IFunctionalExchange exchange
                   && sender.Element is IAbstractFunction sending
                   && receiver.Element is IAbstractFunction receiving
                   && QueryExchangesAt(sending, false, index).Contains(exchange)
                   && QueryExchangesAt(receiving, true, index).Contains(exchange);
        }

        /// <summary>
        /// The message of the refined scenario that a call refines, when the scenario of the call and the
        /// scenario that scenario refines are both in the logical architecture.
        /// </summary>
        /// <param name="message">the message</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the refined message, or <c>null</c> when the two rules on refinement do not apply</returns>
        private static ISequenceMessage? QueryRefinedMessage(ISequenceMessage message, IModelIndex index)
        {
            if (!(message.Container is IScenario scenario) || !message.IsCall())
            {
                return null;
            }

            var upper = scenario.QueryRefinedScenario(index);

            if (upper == null || !upper.IsInLogicalLevel() || !scenario.IsInLogicalLevel())
            {
                return null;
            }

            return message.QueryRefinementTargets<ISequenceMessage>(index).FirstOrDefault(candidate => ReferenceEquals(candidate.Container, upper));
        }

        /// <summary>
        /// Tells whether a component is another component, or a logical component with a part directly in
        /// that other logical component.
        /// </summary>
        /// <param name="childEnd">the end of the refining message, or <c>null</c></param>
        /// <param name="parentEnd">the end of the refined message, or <c>null</c></param>
        /// <param name="index">the index of the model</param>
        /// <returns>the answer, or <c>null</c> when one of the two is not a component</returns>
        private static bool? IsSameOrDirectChild(IAbstractEnd? childEnd, IAbstractEnd? parentEnd, IModelIndex index)
        {
            var child = childEnd.QueryTypeEndOfCovered(index);
            var parent = parentEnd.QueryTypeEndOfCovered(index);

            if ((!child.IsAbsent && !child.Is<IComponent>()) || (!parent.IsAbsent && !parent.Is<IComponent>()))
            {
                return null;
            }

            // a component of a file that is not loaded has no part, and is the type of its own instance only:
            // it is the same component for two ends on that instance, and no other component
            if (child.IsUnloaded || parent.IsUnloaded)
            {
                return child.IsUnloaded
                       && parent.IsUnloaded
                       && ReferenceEquals(childEnd?.QueryCovered(index)?.RepresentedInstance, parentEnd?.QueryCovered(index)?.RepresentedInstance);
            }

            if (ReferenceEquals(child.Element, parent.Element))
            {
                return true;
            }

            return child.Element is ILogicalComponent logical && parent.Element is ILogicalComponent upper && logical.QueryDirectParents(index).Contains(upper);
        }

        /// <summary>
        /// The component exchanges that can go from the component of one instance role to the component of
        /// another: those that leave the first and arrive at the second, also through delegations and through
        /// the components they specialize or, for a node, host.
        /// </summary>
        /// <param name="source">the sending instance role, or <c>null</c></param>
        /// <param name="target">the receiving instance role, or <c>null</c></param>
        /// <param name="index">the index of the model</param>
        /// <returns>the exchanges, or <c>null</c> when an instance role stands for nothing or for something that is not typed by a component</returns>
        private static HashSet<IComponentExchange>? QueryAvailableComponentExchanges(IInstanceRole? source, IInstanceRole? target, IModelIndex index)
        {
            if (!TryGetExchanges(source, OrientationPortKind.OUT, index, out var leaving) || !TryGetExchanges(target, OrientationPortKind.IN, index, out var arriving))
            {
                return null;
            }

            if (leaving == null)
            {
                return arriving ?? new HashSet<IComponentExchange>();
            }

            if (arriving != null)
            {
                leaving.IntersectWith(arriving);
            }

            return leaving;
        }

        /// <summary>
        /// Gets the component exchanges of a direction at the component that types the instance behind an
        /// instance role. An instance of a file that is not loaded has no type; a component of a file that is
        /// not loaded is a component without an exchange.
        /// </summary>
        /// <param name="role">the instance role, or <c>null</c></param>
        /// <param name="direction">the direction: out for the exchanges that leave, in for those that arrive</param>
        /// <param name="index">the index of the model</param>
        /// <param name="exchanges">the exchanges, or <c>null</c> when there is no role or the instance has no type</param>
        /// <returns><c>false</c> when the role stands for nothing, or for something typed by another thing than a component</returns>
        private static bool TryGetExchanges(IInstanceRole? role, OrientationPortKind direction, IModelIndex index, out HashSet<IComponentExchange>? exchanges)
        {
            exchanges = null;

            if (role == null)
            {
                return true;
            }

            if (role.QueryInstanceEnd().IsAbsent)
            {
                return false;
            }

            var type = role.QueryTypeEnd();

            if (type.IsAbsent)
            {
                return true;
            }

            exchanges = type.Element is IComponent component ? QueryExchangesOfHierarchy(component, direction, index) : new HashSet<IComponentExchange>();

            return type.Is<IComponent>();
        }

        /// <summary>
        /// The component exchanges at the ports of a direction of a component, of the components it
        /// specializes and, for a node, of the components deployed on it and defined in it.
        /// </summary>
        /// <param name="component">the component</param>
        /// <param name="direction">the direction: out for the exchanges that leave, in for those that arrive</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the exchanges</returns>
        private static HashSet<IComponentExchange> QueryExchangesOfHierarchy(IComponent component, OrientationPortKind direction, IModelIndex index)
        {
            var exchanges = new HashSet<IComponentExchange>();
            var done = new HashSet<IComponent>();
            var pending = new Stack<IComponent>();

            pending.Push(component);

            while (pending.Count > 0)
            {
                var current = pending.Pop();

                if (!done.Add(current))
                {
                    continue;
                }

                CollectExchanges(current, direction, index, exchanges);

                foreach (var super in current.OwnedGeneralizations.Select(generalization => generalization.Super).OfType<IComponent>())
                {
                    pending.Push(super);
                }

                if (current is IPhysicalComponent node && node.Nature == PhysicalComponentNature.NODE)
                {
                    foreach (var hosted in node.QueryDeployedPhysicalComponents(index).Concat(QueryDefinedComponents(node, index)))
                    {
                        pending.Push(hosted);
                    }
                }
            }

            return exchanges;
        }

        /// <summary>
        /// The components defined in a component: those it owns, those in its component packages, and the
        /// components that its parts own as their type, with what those define.
        /// </summary>
        /// <param name="component">the component</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the components</returns>
        private static List<IComponent> QueryDefinedComponents(IComponent component, IModelIndex index)
        {
            var defined = new List<IComponent>();
            var done = new HashSet<IComponent>();
            var pending = new Stack<IComponent>();

            pending.Push(component);

            while (pending.Count > 0)
            {
                var current = pending.Pop();

                if (!done.Add(current))
                {
                    continue;
                }

                defined.AddRange(current.QueryContainedElements().OfType<IComponent>());
                defined.AddRange(current.QueryNestedComponentPkgs().SelectMany(package => package.QueryContainedElements().OfType<IComponent>()));

                foreach (var owned in current.QuerySubPartsByLevel(index).Select(part => part.OwnedAbstractType).OfType<IComponent>())
                {
                    defined.Add(owned);
                    pending.Push(owned);
                }
            }

            return defined;
        }

        /// <summary>
        /// Adds the component exchanges at the ports of a direction of one component, with the exchanges
        /// that a delegation leads to; for an entity also the communication means that leave or arrive.
        /// </summary>
        /// <param name="component">the component</param>
        /// <param name="direction">the direction: out or in</param>
        /// <param name="index">the index of the model</param>
        /// <param name="exchanges">the exchanges found so far</param>
        private static void CollectExchanges(IComponent component, OrientationPortKind direction, IModelIndex index, HashSet<IComponentExchange> exchanges)
        {
            foreach (var port in component.OwnedFeatures.OfType<IComponentPort>())
            {
                var orientation = port.Orientation ?? OrientationPortKind.UNSET;

                if (orientation != direction && orientation != OrientationPortKind.INOUT)
                {
                    continue;
                }

                foreach (var exchange in port.QueryComponentExchanges(index))
                {
                    exchanges.Add(exchange);

                    if (exchange.Kind == ComponentExchangeKind.DELEGATION)
                    {
                        CollectDelegated(port, exchange, index, exchanges, new HashSet<IComponentExchange>());
                    }
                }
            }

            if (component is IEntity entity)
            {
                var flows = direction == OrientationPortKind.OUT ? entity.QueryOutgoingInformationFlows(index) : entity.QueryIncomingInformationFlows(index);

                exchanges.UnionWith(flows.OfType<ICommunicationMean>());
            }
        }

        /// <summary>
        /// Adds the exchanges at the port on the other side of a delegation, following further delegations.
        /// </summary>
        /// <param name="port">the port the delegation was found at</param>
        /// <param name="delegation">the delegation</param>
        /// <param name="index">the index of the model</param>
        /// <param name="exchanges">the exchanges found so far</param>
        /// <param name="followed">the delegations followed so far</param>
        private static void CollectDelegated(IComponentPort port, IComponentExchange delegation, IModelIndex index, HashSet<IComponentExchange> exchanges, HashSet<IComponentExchange> followed)
        {
            if (!followed.Add(delegation))
            {
                return;
            }

            var sourcePort = delegation.QuerySourcePort(index);
            var opposite = ReferenceEquals(sourcePort, port) ? delegation.QueryTargetPort(index) : sourcePort;

            if (!(opposite is IComponentPort other))
            {
                return;
            }

            foreach (var exchange in other.QueryComponentExchanges(index).Where(candidate => !ReferenceEquals(candidate, delegation)))
            {
                if (exchange.Kind == ComponentExchangeKind.DELEGATION)
                {
                    CollectDelegated(other, exchange, index, exchanges, followed);
                }
                else
                {
                    exchanges.Add(exchange);
                }
            }
        }

        /// <summary>
        /// The functional exchanges that can go from one instance role to another: those that leave a
        /// function of the first and arrive at a function of the second.
        /// </summary>
        /// <param name="source">the sending instance role, or <c>null</c></param>
        /// <param name="target">the receiving instance role, or <c>null</c></param>
        /// <param name="index">the index of the model</param>
        /// <returns>the exchanges, or <c>null</c> when an allocation of a role or an activity points to nothing</returns>
        private static HashSet<IFunctionalExchange>? QueryAvailableFunctionalExchanges(IInstanceRole? source, IInstanceRole? target, IModelIndex index)
        {
            var senders = source == null ? new List<IAbstractFunction>() : QueryFunctionsOf(source, index);
            var receivers = target == null ? new List<IAbstractFunction>() : QueryFunctionsOf(target, index);

            if (senders == null || receivers == null)
            {
                return null;
            }

            var leaving = new HashSet<IFunctionalExchange>(senders.SelectMany(function => QueryExchangesAt(function, false, index)));
            var arriving = new HashSet<IFunctionalExchange>(receivers.SelectMany(function => QueryExchangesAt(function, true, index)));

            if (source == null)
            {
                return arriving;
            }

            if (target != null)
            {
                leaving.IntersectWith(arriving);
            }

            return leaving;
        }

        /// <summary>
        /// The functions performed by what an instance role stands for: the activities of a role, and the
        /// functions allocated to a component and to the components inside it; for an entity also the
        /// activities of the roles it plays.
        /// </summary>
        /// <param name="role">the instance role</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the functions, or <c>null</c> when an allocation of a role or an activity points to nothing</returns>
        private static List<IAbstractFunction>? QueryFunctionsOf(IInstanceRole role, IModelIndex index)
        {
            var functions = new List<IAbstractFunction>();
            var instance = role.RepresentedInstance;

            if (instance is IRole played)
            {
                var activities = new List<IOperationalActivity>();

                if (!TryCollectTargets(played.OwnedActivityAllocations, activities))
                {
                    return null;
                }

                functions.AddRange(activities);
            }

            if (instance?.AbstractType is IComponent component)
            {
                functions.AddRange(component.QuerySelfAndAllSubComponents(index)
                    .SelectMany(current => current.OwnedFunctionalAllocation)
                    .Select(allocation => allocation.TargetElement)
                    .OfType<IAbstractFunction>());

                if (component is IEntity entity)
                {
                    var roles = new List<IRole>();

                    if (!TryCollectTargets(entity.OwnedRoleAllocations, roles))
                    {
                        return null;
                    }

                    functions.AddRange(roles.SelectMany(allocated => allocated.QueryActivityAllocations(index)).Select(allocation => allocation.TargetElement).OfType<IAbstractFunction>());
                }
            }

            return functions;
        }

        /// <summary>
        /// Collects the targets of allocations that are of a type. A target of that type in a file that is
        /// not loaded is passed over, as the empty element Capella keeps for it leads to nothing.
        /// </summary>
        /// <typeparam name="T">the type of the targets</typeparam>
        /// <param name="allocations">the allocations</param>
        /// <param name="found">the list the targets are added to</param>
        /// <returns><c>false</c> when an allocation points to nothing, or to something of another type</returns>
        private static bool TryCollectTargets<T>(IEnumerable<IAbstractTrace> allocations, ICollection<T> found)
        {
            foreach (var allocation in allocations)
            {
                if (allocation.TargetElement is T target)
                {
                    found.Add(target);
                }
                else if (!allocation.HasUnloadedTarget<T>())
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// The functional exchanges that arrive at, or leave, a function or a function inside it.
        /// </summary>
        /// <param name="function">the function</param>
        /// <param name="incoming">whether the arriving exchanges are asked for, else the leaving ones</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the exchanges</returns>
        private static HashSet<IFunctionalExchange> QueryExchangesAt(IAbstractFunction function, bool incoming, IModelIndex index)
        {
            var exchanges = new HashSet<IFunctionalExchange>();
            var pending = new Stack<IAbstractFunction>();

            pending.Push(function);

            while (pending.Count > 0)
            {
                var current = pending.Pop();

                var edges = incoming
                    ? current.Inputs.SelectMany(pin => pin.QueryIncoming(index))
                    : current.Outputs.SelectMany(pin => pin.QueryOutgoing(index));

                if (current is IOperationalActivity)
                {
                    edges = edges.Concat(incoming ? current.QueryIncoming(index) : current.QueryOutgoing(index));
                }

                exchanges.UnionWith(edges.OfType<IFunctionalExchange>());

                foreach (var inside in current.QueryContainedElements().OfType<IAbstractFunction>())
                {
                    pending.Push(inside);
                }
            }

            return exchanges;
        }
    }
}
