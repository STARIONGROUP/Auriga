// ------------------------------------------------------------------------------------------------
// <copyright file="MetaclassIcon.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Reporting.Icons
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Runtime.CompilerServices;

    using Auriga.Core;
    using Auriga.Extensions;
    using Auriga.Model.Cs;
    using Auriga.Model.Ctx;
    using Auriga.Model.Fa;
    using Auriga.Model.Information;
    using Auriga.Model.Interaction;
    using Auriga.Model.La;
    using Auriga.Model.Oa;
    using Auriga.Model.Pa;

    /// <summary>
    /// The icon Capella shows in front of the name of an element: that of its metaclass, except for the
    /// metaclasses where it depends on the element.
    /// </summary>
    internal static class MetaclassIcon
    {
        /// <summary>
        /// The functions that are allocated to an actor, per root of a model.
        /// </summary>
        private static readonly ConditionalWeakTable<IAurigaElement, HashSet<IAbstractFunction>> ActorFunctions = new();

        /// <summary>
        /// The path of the icon of an element.
        /// </summary>
        /// <param name="element">the element</param>
        /// <returns>the file name of the icon, such as <c>Class.gif</c></returns>
        internal static string PathOf(object element)
        {
            return $"{NameOf(element)}.gif";
        }

        /// <summary>
        /// The name of the icon of an element.
        /// </summary>
        /// <param name="element">the element</param>
        /// <returns>the name</returns>
        private static string NameOf(object element)
        {
            return element switch
            {
                // A part has the icon of its component, and so on.
                IPart { AbstractType: { } type } => NameOf(type),
                IExchangeItemAllocation { AllocatedItem: { } item } => NameOf(item),
                IStateFragment { RelatedAbstractState: { } state } => NameOf(state),
                IStateFragment { RelatedAbstractFunction: { } function } => NameOf(function),

                IEntity { Actor: true } entity => entity.Human ? "Actor" : "OperationalActor",
                ISystemComponent { Actor: true } system => system.Human ? "SystemActorHuman" : "SystemActor",
                ILogicalComponent logical => (logical.Actor ? "LogicalActor" : "LogicalComponent") + (logical.Human ? "Human" : string.Empty),
                IPhysicalComponent physical => PhysicalComponent(physical),

                IAbstractFunction function => Function(function),
                IFunctionalExchange exchange => IsOperational(exchange) ? "FunctionalExchange_OA" : "FunctionalExchange",
                IFunctionalChainInvolvementFunction or IFunctionalChainReference => element.GetType().Name + (IsInProcess(element) ? "_OA" : string.Empty),
                IFunctionalChainInvolvementLink link => $"FunctionalChainInvolvementLink{(IsInProcess(link) ? "OA" : string.Empty)}_To{(link.Involved is IAbstractFunction ? "Function" : "Exchange")}",
                IControlNode node => ControlNode(node),

                IExchangeItem item => ExchangeItem(item),
                ISequenceMessage message => SequenceMessage(message),

                _ => element.GetType().Name,
            };
        }

        /// <summary>
        /// The name of the icon of a physical component.
        /// </summary>
        /// <param name="component">the component</param>
        /// <returns>the name</returns>
        private static string PhysicalComponent(IPhysicalComponent component)
        {
            if (component.Actor)
            {
                return component switch
                {
                    { Human: true } => "PhysicalActorHuman",
                    { Nature: PhysicalComponentNature.BEHAVIOR } => "PhysicalActorBehavior",
                    _ => "PhysicalActorNode",
                };
            }

            var nature = component.Nature switch
            {
                PhysicalComponentNature.NODE => "Node",
                PhysicalComponentNature.BEHAVIOR => "Behavior",
                _ => component.Human ? "Unset" : string.Empty,
            };

            return $"PhysicalComponent{(component.Human ? "Human" : string.Empty)}{nature}";
        }

        /// <summary>
        /// The name of the icon of a function or operational activity.
        /// </summary>
        /// <param name="function">the function</param>
        /// <returns>the name</returns>
        private static string Function(IAbstractFunction function)
        {
            return function.Kind switch
            {
                FunctionKind.DUPLICATE => "FunctionKind_Duplicate",
                FunctionKind.GATHER => "FunctionKind_Gather",
                FunctionKind.ROUTE => "FunctionKind_Route",
                FunctionKind.SELECT => "FunctionKind_Select",
                FunctionKind.SPLIT => "FunctionKind_Split",
                _ => function is ISystemFunction or ILogicalFunction or IPhysicalFunction && IsOfActor(function)
                    ? $"Actor{function.GetType().Name}"
                    : function.GetType().Name,
            };
        }

        /// <summary>
        /// The name of the icon of a control node.
        /// </summary>
        /// <param name="node">the control node</param>
        /// <returns>the name</returns>
        private static string ControlNode(IControlNode node)
        {
            return node.Kind switch
            {
                ControlNodeKind.AND => "ControlNode_And",
                ControlNodeKind.ITERATE => "ControlNode_Iterate",
                _ => "ControlNode_Or",
            };
        }

        /// <summary>
        /// The name of the icon of an exchange item.
        /// </summary>
        /// <param name="item">the exchange item</param>
        /// <returns>the name</returns>
        private static string ExchangeItem(IExchangeItem item)
        {
            return item.ExchangeMechanism switch
            {
                ExchangeMechanism.EVENT => "ExchangeItemEvent",
                ExchangeMechanism.FLOW => "ExchangeItemFlow",
                ExchangeMechanism.OPERATION => "ExchangeItemOperation",
                ExchangeMechanism.SHARED_DATA => "ExchangeItemData",
                _ => "ExchangeItem",
            };
        }

        /// <summary>
        /// The name of the icon of a message of a scenario.
        /// </summary>
        /// <param name="message">the message</param>
        /// <returns>the name</returns>
        private static string SequenceMessage(ISequenceMessage message)
        {
            return message.Kind switch
            {
                MessageKind.REPLY => "SequenceMessageReply",
                MessageKind.CREATE => "SequenceMessageCreate",
                MessageKind.DELETE => "SequenceMessageDelete",
                MessageKind.ASYNCHRONOUS_CALL when message.ReceivingEnd == null && message.SendingEnd != null => "LostMessage",
                MessageKind.ASYNCHRONOUS_CALL when message.SendingEnd == null && message.ReceivingEnd != null => "FoundMessage",
                MessageKind.TIMER when message.ReceivingEnd == null && message.SendingEnd == null => "SequenceMessage",
                MessageKind.TIMER => message.ReceivingEnd?.Event is IArmTimerEvent || message.SendingEnd?.Event is IArmTimerEvent ? "SequenceMessageArmTimer" : "SequenceMessageCancelTimer",
                _ => "SequenceMessage",
            };
        }

        /// <summary>
        /// Whether an exchange is an interaction between operational activities.
        /// </summary>
        /// <param name="exchange">the exchange</param>
        /// <returns>true when both ends are operational activities</returns>
        private static bool IsOperational(IFunctionalExchange exchange)
        {
            return exchange.QuerySourceFunction() is IOperationalActivity && exchange.QueryTargetFunction() is IOperationalActivity;
        }

        /// <summary>
        /// Whether an involvement is part of an operational process, and not of a functional chain.
        /// </summary>
        /// <param name="involvement">the involvement</param>
        /// <returns>true when its container is an operational process</returns>
        private static bool IsInProcess(object involvement)
        {
            return (involvement as IAurigaElement)?.Container is IOperationalProcess;
        }

        /// <summary>
        /// Whether a function is allocated to an actor.
        /// </summary>
        /// <param name="function">the function</param>
        /// <returns>true when one of the components it is allocated to is an actor</returns>
        private static bool IsOfActor(IAbstractFunction function)
        {
            return ActorFunctions.GetValue(function.QueryRoot(), FindActorFunctions).Contains(function);
        }

        /// <summary>
        /// Finds the functions that are allocated to an actor.
        /// </summary>
        /// <param name="root">the root of the model</param>
        /// <returns>the functions</returns>
        private static HashSet<IAbstractFunction> FindActorFunctions(IAurigaElement root)
        {
            return new HashSet<IAbstractFunction>(root.QueryAllComponents().Where(component => component.Actor).SelectMany(component => component.QueryAllocatedFunctions()));
        }
    }
}
