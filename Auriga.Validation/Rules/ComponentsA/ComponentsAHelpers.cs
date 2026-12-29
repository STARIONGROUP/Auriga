// ------------------------------------------------------------------------------------------------
// <copyright file="ComponentsAHelpers.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Rules.ComponentsA
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    using Auriga.Core;
    using Auriga.Extensions;
    using Auriga.Model.Capellacore;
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
    /// Questions about components, parts, exchanges, links and physical paths that the checks of the first
    /// half of the category <c>design/well-formedness/components</c> ask.
    /// </summary>
    internal static class ComponentsAHelpers
    {
        /// <summary>
        /// Tells whether two parts are side by side: deployed on a same part, or, where they are not
        /// deployed, held by the same component or the same package.
        /// </summary>
        /// <param name="first">the first part</param>
        /// <param name="second">the second part</param>
        /// <param name="index">the index of the model</param>
        /// <returns>whether the parts are side by side</returns>
        public static bool AreSiblings(IPart first, IPart second, IModelIndex index)
        {
            var hostsOfFirst = QueryHosts(first, index);
            var hostsOfSecond = QueryHosts(second, index);

            if (hostsOfFirst.Count == 0 && hostsOfSecond.Count == 0)
            {
                return true;
            }

            return hostsOfFirst.Overlaps(hostsOfSecond);
        }

        /// <summary>
        /// Tells whether an exchange between two parts that are not side by side is acceptable: either no pair
        /// of parts above them is side by side, or for such a pair the ports of the exchange are delegated up
        /// to ports of those two that an exchange connects.
        /// </summary>
        /// <param name="sourcePart">the part at the source of the exchange</param>
        /// <param name="targetPart">the part at the target of the exchange</param>
        /// <param name="sourcePort">the port at the source of the exchange</param>
        /// <param name="targetPort">the port at the target of the exchange</param>
        /// <param name="index">the index of the model</param>
        /// <returns>whether the exchange keeps the encapsulation</returns>
        public static bool IsExchangeCoveredByDelegations(IPart sourcePart, IPart targetPart, IPort? sourcePort, IPort? targetPort, IModelIndex index)
        {
            var sources = QuerySelfAndPartsAbove(sourcePart, index);
            var targets = QuerySelfAndPartsAbove(targetPart, index);
            var siblingsFound = false;

            foreach (var source in sources)
            {
                foreach (var target in targets.Where(target => AreSiblings(source, target, index)))
                {
                    siblingsFound = true;

                    if (AreLinked(source, target, sourcePort, targetPort, index))
                    {
                        return true;
                    }
                }
            }

            return !siblingsFound;
        }

        /// <summary>
        /// What a part sits in: the parts it is deployed on, or else the parts of the component that holds it,
        /// or the package that holds it.
        /// </summary>
        /// <param name="part">the part</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the parts or the package</returns>
        private static HashSet<IAurigaElement> QueryHosts(IPart part, IModelIndex index)
        {
            var hosts = new HashSet<IAurigaElement>(part.QueryDeployingElements(index));

            if (hosts.Count > 0)
            {
                return hosts;
            }

            var container = part.QueryComponentOrPkgContainer();

            if (container is IComponent component)
            {
                hosts.UnionWith(component.QueryRepresentingParts(index));
            }
            else if (container != null)
            {
                hosts.Add(container);
            }

            return hosts;
        }

        /// <summary>
        /// A part and the parts above it: the parts it is deployed on, or else the parts of the component that
        /// holds it, and so on upwards. The search does not go through a part of a node.
        /// </summary>
        /// <param name="start">the part to start from</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the parts, each once, the start first</returns>
        private static List<IPart> QuerySelfAndPartsAbove(IPart start, IModelIndex index)
        {
            var found = new List<IPart> { start };
            var pending = new Queue<IPart>();
            pending.Enqueue(start);

            while (pending.Count > 0)
            {
                var current = pending.Dequeue();
                var above = current.QueryDeployingElements(index).OfType<IPart>().ToList();

                if (above.Count == 0 && current.QueryFirstContainer<IComponent>() is IComponent parent)
                {
                    above.AddRange(parent.QueryRepresentingParts(index));
                }

                foreach (var part in above.Where(part => !part.AbstractType.IsNodeComponent() && !found.Contains(part)))
                {
                    found.Add(part);
                    pending.Enqueue(part);
                }
            }

            return found;
        }

        /// <summary>
        /// Tells whether an exchange that is not a delegation connects a port of the component of one part to
        /// a port of the component of another part, where those ports are the given ports or delegate to
        /// them.
        /// </summary>
        /// <param name="source">the first part</param>
        /// <param name="target">the second part</param>
        /// <param name="sourcePort">the port that the port of the first part is or delegates to</param>
        /// <param name="targetPort">the port that the port of the second part is or delegates to</param>
        /// <param name="index">the index of the model</param>
        /// <returns>whether such an exchange exists</returns>
        private static bool AreLinked(IPart source, IPart target, IPort? sourcePort, IPort? targetPort, IModelIndex index)
        {
            if (!(source.AbstractType is IComponent sourceComponent) || !(target.AbstractType is IComponent targetComponent))
            {
                return false;
            }

            var targetPorts = targetComponent.OwnedFeatures.OfType<IComponentPort>().Where(port => IsOrDelegatesTo(port, targetPort, index)).ToList();

            return sourceComponent.OwnedFeatures.OfType<IComponentPort>()
                .Where(port => IsOrDelegatesTo(port, sourcePort, index))
                .Any(port => QueryPortsConnectedWithoutDelegation(port, index).Any(targetPorts.Contains));
        }

        /// <summary>
        /// Tells whether a component port is a port, or delegates to it, directly or through other ports.
        /// </summary>
        /// <param name="port">the component port</param>
        /// <param name="other">the port to reach</param>
        /// <param name="index">the index of the model</param>
        /// <returns>whether the component port is or reaches the other port</returns>
        private static bool IsOrDelegatesTo(IComponentPort port, IPort? other, IModelIndex index)
        {
            if (ReferenceEquals(port, other))
            {
                return true;
            }

            var found = new HashSet<IComponentPort> { port };
            var pending = new Queue<IComponentPort>();
            pending.Enqueue(port);

            while (pending.Count > 0)
            {
                var current = pending.Dequeue();

                var delegated = current.QueryComponentExchanges(index)
                    .Where(exchange => exchange.Kind == ComponentExchangeKind.DELEGATION && ReferenceEquals(exchange.QuerySourcePort(index), current))
                    .Select(exchange => exchange.QueryTargetPort(index))
                    .OfType<IComponentPort>();

                foreach (var next in delegated.Where(found.Add).ToList())
                {
                    pending.Enqueue(next);
                }
            }

            found.Remove(port);

            return other is IComponentPort wanted && found.Contains(wanted);
        }

        /// <summary>
        /// The component ports at the other side of the exchanges of a component port that are not
        /// delegations.
        /// </summary>
        /// <param name="port">the component port</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the connected component ports, without the port itself</returns>
        private static IEnumerable<IComponentPort> QueryPortsConnectedWithoutDelegation(IComponentPort port, IModelIndex index)
        {
            return port.QueryComponentExchanges(index)
                .Where(exchange => exchange.Kind != ComponentExchangeKind.DELEGATION)
                .SelectMany(exchange => new[] { exchange.QuerySourcePort(index), exchange.QueryTargetPort(index) })
                .OfType<IComponentPort>()
                .Where(connected => !ReferenceEquals(connected, port));
        }
    }
}
