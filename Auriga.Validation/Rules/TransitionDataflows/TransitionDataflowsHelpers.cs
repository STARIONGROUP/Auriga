// ------------------------------------------------------------------------------------------------
// <copyright file="TransitionDataflowsHelpers.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Rules.TransitionDataflows
{
    using System.Collections.Generic;
    using System.Linq;

    using Auriga.Core;
    using Auriga.Extensions;
    using Auriga.Model.Cs;
    using Auriga.Model.Ctx;
    using Auriga.Model.Epbs;
    using Auriga.Model.Fa;
    using Auriga.Model.Information;
    using Auriga.Model.La;
    using Auriga.Model.Modellingcore;
    using Auriga.Model.Oa;
    using Auriga.Model.Pa;
    using Auriga.Model.Pa.Deployment;
    using Auriga.Validation.Rules.Common;

    /// <summary>
    /// Questions about the traces between engineering levels that the checks of the category
    /// <c>transition/consistency/dataflows</c> ask.
    /// </summary>
    internal static class TransitionDataflowsHelpers
    {
        /// <summary>
        /// Tells whether an end of a component exchange is a component port in a file that is not loaded:
        /// the end itself, or the port of the component exchange end at that end.
        /// </summary>
        /// <param name="exchange">the component exchange</param>
        /// <param name="propertyName">the name of the property of that end</param>
        /// <param name="end">the element at that end, or <c>null</c></param>
        /// <returns>whether the port at the end is such a component port</returns>
        internal static bool HasUnloadedComponentPortAt(IComponentExchange exchange, string propertyName, IInformationsExchanger? end)
        {
            if (end == null)
            {
                return exchange.LeadsToUnloaded<IComponentPort>(propertyName);
            }

            return end is IComponentExchangeEnd exchangeEnd
                   && exchangeEnd.Port == null
                   && exchangeEnd.LeadsToUnloaded<IComponentPort>(nameof(IComponentExchangeEnd.Port));
        }

        /// <summary>
        /// Tells whether a trace leads from one element to another. Two parts are also linked when the type
        /// of the first is linked to the type of the second.
        /// </summary>
        /// <param name="source">the element the trace leaves, or <c>null</c></param>
        /// <param name="target">the element the trace arrives at, or <c>null</c></param>
        /// <param name="index">the index of the model</param>
        /// <returns>whether such a trace exists</returns>
        internal static bool IsTracedTo(ITraceableElement? source, ITraceableElement? target, IModelIndex index)
        {
            if (source == null || target == null)
            {
                return false;
            }

            if (source.QueryOutgoingTraces(index).Any(trace => ReferenceEquals(trace.TargetElement, target)))
            {
                return true;
            }

            return source is IPart sourcePart
                   && target is IPart targetPart
                   && !(sourcePart.AbstractType is IPart)
                   && IsTracedTo(sourcePart.AbstractType as ITraceableElement, targetPart.AbstractType as ITraceableElement, index);
        }

        /// <summary>
        /// The functions a function realizes: the targets of the function realizations that leave it.
        /// </summary>
        /// <param name="function">the function</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the realized functions</returns>
        internal static List<IAbstractFunction> QueryRealizedFunctions(IAbstractFunction function, IModelIndex index)
        {
            return function.QueryOutgoingTraces(index).OfType<IFunctionRealization>().Select(realization => realization.TargetElement).OfType<IAbstractFunction>().ToList();
        }

        /// <summary>
        /// The functions that realize a function: the sources of the function realizations that arrive at it.
        /// </summary>
        /// <param name="function">the function</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the realizing functions</returns>
        internal static List<IAbstractFunction> QueryRealizingFunctions(IAbstractFunction function, IModelIndex index)
        {
            return function.QueryIncomingTraces(index).OfType<IFunctionRealization>().Select(realization => realization.SourceElement).OfType<IAbstractFunction>().ToList();
        }

        /// <summary>
        /// The ports a function port realizes: the targets of the port realizations that leave it.
        /// </summary>
        /// <param name="port">the function port</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the realized ports</returns>
        internal static List<IPort> QueryRealizedPorts(IFunctionPort port, IModelIndex index)
        {
            return port.QueryOutgoingTraces(index).OfType<IPortRealization>().Select(realization => realization.TargetElement).OfType<IPort>().ToList();
        }

        /// <summary>
        /// The ports that realize a function port: the sources of the port realizations that arrive at it.
        /// </summary>
        /// <param name="port">the function port</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the realizing ports</returns>
        internal static List<IPort> QueryRealizingPorts(IFunctionPort port, IModelIndex index)
        {
            return port.QueryIncomingTraces(index).OfType<IPortRealization>().Select(realization => realization.SourceElement).OfType<IPort>().ToList();
        }

        /// <summary>
        /// Tells whether an element is, or is inside, a function that has a trace to a given element of the
        /// previous level.
        /// </summary>
        /// <param name="element">the element of the current level, or <c>null</c></param>
        /// <param name="realized">the element of the previous level, usually a function, or <c>null</c></param>
        /// <param name="index">the index of the model</param>
        /// <returns>whether such a function exists</returns>
        internal static bool IsInFunctionTracedTo(IAurigaElement? element, ITraceableElement? realized, IModelIndex index)
        {
            if (element == null || realized == null)
            {
                return false;
            }

            var ancestors = element.QuerySelfAndAncestors().ToList();

            return realized.QueryIncomingTraces(index).Any(trace => trace.SourceElement is IAbstractFunction function && ancestors.Contains(function));
        }

        /// <summary>
        /// The component at an end of a component exchange that is not connected through a part: the
        /// component itself, or the component that holds the port at the end.
        /// </summary>
        /// <param name="end">the source or the target of the exchange, or <c>null</c></param>
        /// <returns>the component, or <c>null</c> when the end is a part or a component exchange end</returns>
        internal static IComponent? QueryComponentOf(IInformationsExchanger? end)
        {
            switch (end)
            {
                case IComponentPort:
                case IPhysicalPort:
                    return end.Container as IComponent;
                default:
                    return end as IComponent;
            }
        }

        /// <summary>
        /// The component ports at the other end of the delegations at a component port.
        /// </summary>
        /// <param name="port">the component port</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the component ports</returns>
        internal static IEnumerable<IComponentPort> QueryDelegationNeighbours(IComponentPort port, IModelIndex index)
        {
            foreach (var exchange in port.QueryComponentExchanges(index))
            {
                if (exchange.Kind != ComponentExchangeKind.DELEGATION)
                {
                    continue;
                }

                var sourcePort = exchange.Source.QueryPortOfExchangeEnd();
                var opposite = ReferenceEquals(sourcePort, port) ? exchange.Target.QueryPortOfExchangeEnd() : sourcePort;

                if (opposite is IComponentPort neighbour)
                {
                    yield return neighbour;
                }
            }
        }

        /// <summary>
        /// Tells whether a component port follows a component port of the previous level: it has a trace to
        /// that port, or a port it is connected to by a delegation has.
        /// </summary>
        /// <param name="previous">the port of the previous level</param>
        /// <param name="current">the port of the current level</param>
        /// <param name="index">the index of the model</param>
        /// <returns>whether the current port follows the previous one</returns>
        internal static bool FollowsPort(IComponentPort previous, IComponentPort current, IModelIndex index)
        {
            return IsTracedTo(current, previous, index)
                   || QueryDelegationNeighbours(current, index).Any(neighbour => IsTracedTo(neighbour, previous, index));
        }

        /// <summary>
        /// A component, the components of the parts inside it at any depth, and the components it is a part
        /// of or is deployed on, at any depth.
        /// </summary>
        /// <param name="component">the component</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the components</returns>
        internal static HashSet<IComponent> QueryComponentFamily(IComponent component, IModelIndex index)
        {
            var family = new HashSet<IComponent>();
            var visited = new HashSet<IComponent>();
            var pending = new Queue<IComponent>();
            pending.Enqueue(component);

            while (pending.Count > 0)
            {
                var current = pending.Dequeue();

                if (!visited.Add(current))
                {
                    continue;
                }

                foreach (var inner in current.QuerySubParts(index).Select(part => part.AbstractType).OfType<IComponent>())
                {
                    family.Add(inner);
                    pending.Enqueue(inner);
                }
            }

            foreach (var outer in QueryOuterParts(component, index).Select(part => part.AbstractType).OfType<IComponent>())
            {
                family.Add(outer);
            }

            family.Add(component);

            return family;
        }

        /// <summary>
        /// The elements, among those an element of one engineering level uses, that are of another level
        /// while an element of the level of the user has a trace to them: the user should use that element
        /// instead.
        /// </summary>
        /// <param name="user">the element that uses the others</param>
        /// <param name="used">the elements it uses</param>
        /// <param name="index">the index of the model</param>
        /// <returns>
        /// the elements that have a counterpart in the level of the user; none when the user is in no
        /// architecture, or when the first of them is in no architecture
        /// </returns>
        internal static List<IAurigaElement> QueryUsedDespiteCounterpart(IAurigaElement user, IEnumerable<IAurigaElement?> used, IModelIndex index)
        {
            var result = new List<IAurigaElement>();
            var level = user.QueryBlockArchitecture();

            if (level == null)
            {
                return result;
            }

            foreach (var candidate in used)
            {
                if (candidate != null
                    && !ReferenceEquals(candidate.QueryBlockArchitecture(), level)
                    && candidate is ITraceableElement traceable
                    && traceable.QueryIncomingTraces(index).Any(trace => trace.SourceElement != null && ReferenceEquals(trace.SourceElement.QueryBlockArchitecture(), level)))
                {
                    result.Add(candidate);
                }
            }

            if (result.Count > 0 && result[0].QueryBlockArchitecture() == null)
            {
                result.Clear();
            }

            return result;
        }

        /// <summary>
        /// The parts above a component: for each part that stands for it, the parts that stand for the
        /// component that holds that part and the parts it is deployed on, and so on upwards.
        /// </summary>
        /// <param name="component">the component</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the parts, each once</returns>
        private static HashSet<IPart> QueryOuterParts(IComponent component, IModelIndex index)
        {
            var found = new HashSet<IPart>();
            var pending = new Queue<IPart>(component.QueryRepresentingParts(index));

            while (pending.Count > 0)
            {
                var part = pending.Dequeue();
                var holder = part.Container?.QuerySelfAndAncestors().OfType<IComponent>().FirstOrDefault();
                var above = holder == null ? Enumerable.Empty<IPart>() : holder.QueryRepresentingParts(index);

                var hosts = part.QueryDeployingLinks(index).OfType<IPartDeploymentLink>().Select(link => link.Location).OfType<IPart>();

                foreach (var next in above.Concat(hosts).ToList())
                {
                    if (found.Add(next))
                    {
                        pending.Enqueue(next);
                    }
                }
            }

            return found;
        }
    }
}
