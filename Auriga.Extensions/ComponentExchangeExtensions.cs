// ------------------------------------------------------------------------------------------------
// <copyright file="ComponentExchangeExtensions.cs" company="Starion Group S.A.">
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
    using System;

    using Auriga.Core;
    using Auriga.Model.Capellacore;
    using Auriga.Model.Capellamodeller;
    using Auriga.Model.Cs;
    using Auriga.Model.Ctx;
    using Auriga.Model.Epbs;
    using Auriga.Model.Fa;
    using Auriga.Model.Information;
    using Auriga.Model.La;
    using Auriga.Model.Modellingcore;
    using Auriga.Model.Oa;
    using Auriga.Model.Pa.Deployment;
    using Auriga.Model.Pa;

    /// <summary>
    /// Query extensions for <see cref="IComponentExchange"/>, an exchange between components, and for its ends.
    /// </summary>
    public static class ComponentExchangeExtensions
    {
        /// <summary>
        /// The component at an end of a component exchange: the type of the part at that end, the component
        /// that holds the port at that end, or the end itself when it is a component.
        /// </summary>
        /// <param name="end">the source or the target of the exchange</param>
        /// <returns>the component, or <c>null</c></returns>
        public static IComponent? QueryComponentOfExchangeEnd(this IInformationsExchanger? end)
        {
            return end switch
            {
                IComponentExchangeEnd exchangeEnd => exchangeEnd.Part?.AbstractType as IComponent,
                IPart part => part.AbstractType as IComponent,
                IComponentPort or IPhysicalPort => end.Container as IComponent,
                IComponent component => component,
                _ => null,
            };
        }

        /// <summary>
        /// The parts at an end of a component exchange: the part of that end, or else the parts that stand for
        /// the component at that end.
        /// </summary>
        /// <param name="end">the source or the target of the exchange</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the parts</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="index"/> is <c>null</c></exception>
        public static List<IPart> QueryPartsOfExchangeEnd(this IInformationsExchanger? end, IModelIndex index)
        {
            Guard.NotNull(index, nameof(index));

            var part = end switch
            {
                IComponentExchangeEnd exchangeEnd => exchangeEnd.Part,
                IPart direct => direct,
                _ => null,
            };

            if (part != null)
            {
                return new List<IPart> { part };
            }

            return end.QueryComponentOfExchangeEnd()?.QueryRepresentingParts(index).ToList() ?? new List<IPart>();
        }

        /// <summary>
        /// The element that should hold a component exchange: the component or the package where its two
        /// ends meet, or else the package of components of the architecture.
        /// </summary>
        /// <param name="exchange">the component exchange</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the expected container, or <c>null</c> when there is none</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="exchange"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IAurigaElement? QueryExpectedContainer(this IComponentExchange exchange, IModelIndex index)
        {
            Guard.NotNull(exchange, nameof(exchange));
            Guard.NotNull(index, nameof(index));

            var source = exchange.Source.QueryPartsOfExchangeEnd(index).FirstOrDefault() ?? (IAurigaElement?)exchange.Source.QueryComponentOfExchangeEnd();
            var target = exchange.Target.QueryPartsOfExchangeEnd(index).FirstOrDefault() ?? (IAurigaElement?)exchange.Target.QueryComponentOfExchangeEnd();

            return QueryExpectedContainer(source, target, index, IsBlockOrPkg, IsBlockOrPkg);
        }

        /// <summary>
        /// The kind of a component exchange; an exchange that says nothing about it has none.
        /// </summary>
        /// <param name="exchange">the component exchange</param>
        /// <returns>the kind</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="exchange"/> is <c>null</c></exception>
        public static ComponentExchangeKind KindOrDefault(this IComponentExchange exchange)
        {
            Guard.NotNull(exchange, nameof(exchange));

            return exchange.Kind ?? ComponentExchangeKind.UNSET;
        }

        /// <summary>
        /// The functional exchanges that a component exchange can carry, given the directions of the ports at
        /// its ends: the functional exchanges that go from a function of the component at the sending end
        /// to a function of the component at the receiving end. The functions of a component are those it
        /// allocates, with those of the components in it, deployed on it and generalized by it.
        /// </summary>
        /// <param name="exchange">the component exchange</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the functional exchanges</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="exchange"/> or <paramref name="index"/> is <c>null</c></exception>
        public static HashSet<IFunctionalExchange> QueryExchangesAllowedByPortDirections(this IComponentExchange exchange, IModelIndex index)
        {
            Guard.NotNull(exchange, nameof(exchange));
            Guard.NotNull(index, nameof(index));

            var allowed = new HashSet<IFunctionalExchange>();
            var source = exchange.Source.QueryComponentOfExchangeEnd();
            var target = exchange.Target.QueryComponentOfExchangeEnd();

            if (source == null || target == null)
            {
                return allowed;
            }

            var sourcePort = QueryPortEnd(exchange.Source);
            var targetPort = QueryPortEnd(exchange.Target);

            var sourceSends = IsNoPort(sourcePort) || IsComponentPortThatIsNot(sourcePort, OrientationPortKind.IN);
            var targetSends = IsNoPort(targetPort) || IsComponentPortThatIsNot(targetPort, OrientationPortKind.IN);
            var sourceReceives = IsComponentPortThatIsNot(sourcePort, OrientationPortKind.OUT);
            var targetReceives = IsNoPort(targetPort) || IsComponentPortThatIsNot(targetPort, OrientationPortKind.OUT);

            if (sourceSends && targetReceives)
            {
                allowed.UnionWith(QueryFunctionalExchangesBetween(source, target, index));
            }

            if (targetSends && sourceReceives)
            {
                allowed.UnionWith(QueryFunctionalExchangesBetween(target, source, index));
            }

            return allowed;
        }

        /// <summary>
        /// The port at an end of a component exchange: the port the end names when it is an end object, and
        /// the end itself when it is a port.
        /// </summary>
        /// <param name="end">the source or the target of the exchange, which may be absent</param>
        /// <returns>the port, or <c>null</c> when the end gives none</returns>
        public static IPort? QueryPortOfExchangeEnd(this IInformationsExchanger? end)
        {
            return end switch
            {
                IComponentExchangeEnd exchangeEnd => exchangeEnd.Port,
                IPort port => port,
                _ => null,
            };
        }

        /// <summary>
        /// The element that should hold an exchange or a link between two elements.
        /// </summary>
        /// <param name="source">the part or the component at the source</param>
        /// <param name="target">the part or the component at the target</param>
        /// <param name="index">the index of the model</param>
        /// <param name="isSuitable">tells whether an element can hold the exchange or the link</param>
        /// <param name="isSuitableContainer">tells whether a container of the meeting point is taken instead of a meeting point that is not suitable</param>
        /// <returns>the expected container, or <c>null</c> when there is none</returns>
        internal static IAurigaElement? QueryExpectedContainer(IAurigaElement? source, IAurigaElement? target, IModelIndex index, Func<IAurigaElement, bool> isSuitable, Func<IAurigaElement, bool> isSuitableContainer)
        {
            var container = source.QueryFirstCommonAncestor(target, index);

            if (container != null && !isSuitable(container))
            {
                container = container.QueryFirstContainer(isSuitableContainer);
            }

            if (container == null || !isSuitable(container))
            {
                container = source?.QueryBlockArchitecture().QueryComponentPkg();
            }

            return container;
        }

        /// <summary>
        /// Tells whether an element can hold a component exchange: a component, another block with functions,
        /// or a package of components.
        /// </summary>
        /// <param name="element">the element</param>
        /// <returns>whether it can hold a component exchange</returns>
        private static bool IsBlockOrPkg(IAurigaElement element)
        {
            return element is IAbstractFunctionalBlock || element is IComponentPkg;
        }

        /// <summary>
        /// The port at an end of a component exchange: the port the end names when it is an end object, and
        /// the end itself when it is a port. A port of a file that is not loaded is known by its class only.
        /// </summary>
        /// <param name="end">the source or the target of the exchange, which may be absent</param>
        /// <returns>the port</returns>
        private static ReferenceEnd QueryPortEnd(IInformationsExchanger? end)
        {
            if (end is IComponentExchangeEnd exchangeEnd)
            {
                return exchangeEnd.QueryEnd(nameof(IComponentExchangeEnd.Port), exchangeEnd.Port);
            }

            return new ReferenceEnd(end as IPort);
        }

        /// <summary>
        /// Tells whether there is no port at an end of a component exchange. A port of a file that is not
        /// loaded is a port, when the model says of which class it is.
        /// </summary>
        /// <param name="port">the port at the end</param>
        /// <returns>whether there is no port</returns>
        private static bool IsNoPort(ReferenceEnd port)
        {
            return port.Element == null && port.TypeName == null;
        }

        /// <summary>
        /// Tells whether a port is a component port with another orientation than a given one. A component
        /// port of a file that is not loaded has no orientation.
        /// </summary>
        /// <param name="port">the port at an end of a component exchange</param>
        /// <param name="orientation">the orientation the port must not have</param>
        /// <returns>whether it is such a component port</returns>
        private static bool IsComponentPortThatIsNot(ReferenceEnd port, OrientationPortKind orientation)
        {
            if (port.Element == null)
            {
                return port.TypeName == nameof(ComponentPort) && orientation != OrientationPortKind.UNSET;
            }

            return port.Element is IComponentPort componentPort && (componentPort.Orientation ?? OrientationPortKind.UNSET) != orientation;
        }

        /// <summary>
        /// The functional exchanges that leave a function of one component and arrive at a function of
        /// another.
        /// </summary>
        /// <param name="source">the component of the functions the exchanges leave</param>
        /// <param name="target">the component of the functions the exchanges arrive at</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the functional exchanges</returns>
        private static IEnumerable<IFunctionalExchange> QueryFunctionalExchangesBetween(IComponent source, IComponent target, IModelIndex index)
        {
            var targetFunctions = new HashSet<IAbstractFunction>(QueryFunctionsOfComponentAndRelated(target, index));

            foreach (var function in QueryFunctionsOfComponentAndRelated(source, index))
            {
                foreach (var exchange in function.QueryOutgoing(index).OfType<IFunctionalExchange>())
                {
                    var receiver = exchange.QueryTargetFunction();

                    if (receiver != null && targetFunctions.Contains(receiver))
                    {
                        yield return exchange;
                    }
                }
            }
        }

        /// <summary>
        /// The functions allocated to a component and to the components that count with it: the types of the
        /// parts in it, however deep, the components it specializes, and the components deployed on its parts.
        /// </summary>
        /// <param name="component">the component</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the functions</returns>
        private static List<IAbstractFunction> QueryFunctionsOfComponentAndRelated(IComponent component, IModelIndex index)
        {
            var related = new HashSet<IComponent>();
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

                foreach (var sub in current.QuerySubParts(index).Select(part => part.AbstractType).OfType<IComponent>().ToList())
                {
                    related.Add(sub);
                    pending.Enqueue(sub);
                }
            }

            related.UnionWith(component.QueryAllSupers(index).OfType<IComponent>());
            related.UnionWith(QueryComponentsDeployedOn(component, index));

            var functions = component.QueryAllocatedFunctions(index).ToList();
            functions.AddRange(related.SelectMany(other => other.QueryAllocatedFunctions(index)));

            return functions;
        }

        /// <summary>
        /// The components deployed on the parts that stand for a component, and on the parts deployed there,
        /// and so on.
        /// </summary>
        /// <param name="component">the component</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the deployed components</returns>
        private static IEnumerable<IComponent> QueryComponentsDeployedOn(IComponent component, IModelIndex index)
        {
            var deployed = new HashSet<IPart>();
            var pending = new Queue<IPart>(component.QueryAbstractTypedElements(index).OfType<IPart>());

            while (pending.Count > 0)
            {
                foreach (var part in pending.Dequeue().QueryDeployedParts(index).ToList())
                {
                    if (deployed.Add(part))
                    {
                        pending.Enqueue(part);
                    }
                }
            }

            return deployed.Select(part => part.AbstractType).OfType<IComponent>();
        }
    }
}
