// ------------------------------------------------------------------------------------------------
// <copyright file="ComponentExtensions.cs" company="Starion Group S.A.">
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
    using System.Text;
    using System;

    using Auriga.Core;
    using Auriga.Model.Capellacore;
    using Auriga.Model.Capellamodeller;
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
    using Auriga.Model.Pa.Deployment;
    using Auriga.Model.Pa;

    /// <summary>
    /// Query extensions for <see cref="Auriga.Model.Cs.IComponent"/> — the Arcadia components (system,
    /// logical, physical) — covering their ports and cross-layer realization. The functions a component
    /// is responsible for are queried with
    /// <see cref="AbstractFunctionalBlockExtensions.QueryAllocatedFunctions"/>, since a component is an
    /// <see cref="Auriga.Model.Fa.IAbstractFunctionalBlock"/>.
    /// </summary>
    public static class ComponentExtensions
    {
        /// <summary>
        /// Queries the component ports directly owned by this component.
        /// </summary>
        /// <param name="component">the component whose ports are queried</param>
        /// <returns>the component's ports</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="component"/> is <c>null</c></exception>
        public static IEnumerable<Auriga.Model.Fa.IComponentPort> QueryComponentPorts(this Auriga.Model.Cs.IComponent component)
        {
            if (component is null)
            {
                throw new ArgumentNullException(nameof(component));
            }

            return component.QueryContainedElements().OfType<Auriga.Model.Fa.IComponentPort>();
        }

        /// <summary>
        /// Queries the components this component realizes — the counterpart components of its owned
        /// component realizations. For a lower-layer component this yields the higher-layer components it
        /// fulfils (for example a physical component realizing logical components).
        /// </summary>
        /// <param name="component">the realizing component</param>
        /// <returns>the distinct components realized by this component</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="component"/> is <c>null</c></exception>
        public static IEnumerable<Auriga.Model.Cs.IComponent> QueryRealizedComponents(this Auriga.Model.Cs.IComponent component)
        {
            if (component is null)
            {
                throw new ArgumentNullException(nameof(component));
            }

            return component.OwnedComponentRealizations
                .SelectMany(realization => realization.QueryEndpoints())
                .OfType<Auriga.Model.Cs.IComponent>()
                .Where(other => !ReferenceEquals(other, component))
                .Distinct();
        }

        /// <summary>
        /// Queries the components that realize this component — the model's components whose owned component
        /// realizations point at this component. The inverse of <see cref="QueryRealizedComponents"/>.
        /// </summary>
        /// <param name="component">the realized component</param>
        /// <returns>the distinct components that realize this component</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="component"/> is <c>null</c></exception>
        public static IEnumerable<Auriga.Model.Cs.IComponent> QueryRealizingComponents(this Auriga.Model.Cs.IComponent component)
        {
            if (component is null)
            {
                throw new ArgumentNullException(nameof(component));
            }

            return component.QueryRoot().QueryAllContainedElements()
                .OfType<Auriga.Model.Cs.IComponent>()
                .Where(candidate => candidate.QueryRealizedComponents().Contains(component));
        }

        /// <summary>
        /// The components directly below a component: the types of its sub parts, one for each part.
        /// </summary>
        /// <param name="component">the component</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the sub components</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="component"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IComponent> QuerySubUsedComponents(this IComponent component, IModelIndex index)
        {
            Guard.NotNull(component, nameof(component));
            Guard.NotNull(index, nameof(index));

            return component.QuerySubParts(index).Select(part => part.AbstractType).OfType<IComponent>();
        }

        /// <summary>
        /// The components below a component at any depth.
        /// </summary>
        /// <param name="component">the component</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the sub components, each once; the component itself only when it is below itself</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="component"/> or <paramref name="index"/> is <c>null</c></exception>
        public static HashSet<IComponent> QueryAllSubUsedComponents(this IComponent component, IModelIndex index)
        {
            Guard.NotNull(component, nameof(component));
            Guard.NotNull(index, nameof(index));

            var found = new HashSet<IComponent>();
            var visited = new HashSet<IComponent>();
            var pending = new Queue<IComponent>();
            pending.Enqueue(component);

            while (pending.Count > 0)
            {
                var current = pending.Dequeue();

                if (visited.Add(current))
                {
                    foreach (var sub in current.QuerySubUsedComponents(index))
                    {
                        found.Add(sub);
                        pending.Enqueue(sub);
                    }
                }
            }

            return found;
        }

        /// <summary>
        /// The interfaces a component has to do with: those it implements, provides, uses and requires.
        /// </summary>
        /// <param name="component">the component</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the interfaces; one that is both implemented and used is there twice</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="component"/> or <paramref name="index"/> is <c>null</c></exception>
        public static List<IInterface> QueryRelatedInterfaces(this IComponent component, IModelIndex index)
        {
            Guard.NotNull(component, nameof(component));
            Guard.NotNull(index, nameof(index));

            var offered = component.QueryImplementedInterfaces(index).Union(component.QueryProvidedInterfaces(index));
            var wanted = component.QueryUsedInterfaces(index).Union(component.QueryRequiredInterfaces(index));

            return offered.Concat(wanted).Where(related => related != null).ToList();
        }

        /// <summary>
        /// Counts the functions allocated to a component that are in a file that is not loaded. Capella sees
        /// each as a function without ports.
        /// </summary>
        /// <param name="component">the component</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the number of such functions</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="component"/> or <paramref name="index"/> is <c>null</c></exception>
        public static int CountUnloadedAllocatedFunctions(this IComponent component, IModelIndex index)
        {
            Guard.NotNull(component, nameof(component));
            Guard.NotNull(index, nameof(index));

            return component.QueryFunctionalAllocations(index)
                .Count(allocation => allocation.LeadsToUnloaded<IAbstractFunction>(nameof(IComponentFunctionalAllocation.TargetElement), allocation.TargetElement));
        }

        /// <summary>
        /// Counts the interfaces a component uses that are in a file that is not loaded.
        /// </summary>
        /// <param name="component">the component</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the number of such interfaces, one for each use</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="component"/> or <paramref name="index"/> is <c>null</c></exception>
        public static int CountUnloadedUsedInterfaces(this IComponent component, IModelIndex index)
        {
            Guard.NotNull(component, nameof(component));
            Guard.NotNull(index, nameof(index));

            return component.QueryUsedInterfaceLinks(index).Count(use => use.LeadsToUnloaded(nameof(IInterfaceUse.UsedInterface), use.UsedInterface));
        }

        /// <summary>
        /// Counts the interfaces a component implements that are in a file that is not loaded.
        /// </summary>
        /// <param name="component">the component</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the number of such interfaces, one for each implementation</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="component"/> or <paramref name="index"/> is <c>null</c></exception>
        public static int CountUnloadedImplementedInterfaces(this IComponent component, IModelIndex index)
        {
            Guard.NotNull(component, nameof(component));
            Guard.NotNull(index, nameof(index));

            return component.QueryImplementedInterfaceLinks(index)
                .Count(implementation => implementation.LeadsToUnloaded(nameof(IInterfaceImplementation.ImplementedInterface), implementation.ImplementedInterface));
        }

        /// <summary>
        /// Counts the interfaces the ports of a component provide or require that are in a file that is not
        /// loaded.
        /// </summary>
        /// <param name="component">the component</param>
        /// <param name="propertyName">the name of the reference property of the ports</param>
        /// <returns>the number of such interfaces, one for each reference of a port</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="component"/> or <paramref name="propertyName"/> is <c>null</c></exception>
        public static int CountUnloadedPortInterfaces(this IComponent component, string propertyName)
        {
            Guard.NotNull(component, nameof(component));
            Guard.NotNull(propertyName, nameof(propertyName));

            return component.OwnedFeatures.OfType<IComponentPort>().Sum(port => port.CountUnloaded(propertyName));
        }

        /// <summary>
        /// Tells whether a component has a communication link of the same direction as a given link, for
        /// the same exchange item. An exchange item in a file that is not loaded is the same as no other.
        /// </summary>
        /// <param name="component">the component</param>
        /// <param name="link">the link that gives the direction and the exchange item</param>
        /// <returns>whether the component has such a link</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="component"/> or <paramref name="link"/> is <c>null</c></exception>
        public static bool HasLinkLike(this IComponent component, ICommunicationLink link)
        {
            Guard.NotNull(component, nameof(component));
            Guard.NotNull(link, nameof(link));

            var sender = link.IsSender();
            var receiver = link.IsReceiver();

            return !link.HasUnloadedExchangeItem()
                   && component.OwnedCommunicationLinks.Any(candidate =>
                       ((sender && candidate.IsSender()) || (receiver && candidate.IsReceiver()))
                       && ReferenceEquals(candidate.ExchangeItem, link.ExchangeItem)
                       && !candidate.HasUnloadedExchangeItem());
        }

        /// <summary>
        /// The nearest component or package of components that contains an element.
        /// </summary>
        /// <param name="element">the element; it is not a candidate itself</param>
        /// <returns>the component or the package, or <c>null</c></returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="element"/> is <c>null</c></exception>
        public static IAurigaElement? QueryComponentOrPkgContainer(this IAurigaElement element)
        {
            Guard.NotNull(element, nameof(element));

            return element.QueryFirstContainer(container => container is IComponent || container is IComponentPkg);
        }

        /// <summary>
        /// The package of an architecture that holds its components.
        /// </summary>
        /// <param name="architecture">the architecture</param>
        /// <returns>the package, or <c>null</c></returns>
        public static IComponentPkg? QueryComponentPkg(this IBlockArchitecture? architecture)
        {
            return architecture switch
            {
                IOperationalAnalysis analysis => analysis.OwnedEntityPkg,
                ISystemAnalysis analysis => analysis.OwnedSystemComponentPkg,
                ILogicalArchitecture logical => logical.OwnedLogicalComponentPkg,
                IPhysicalArchitecture physical => physical.OwnedPhysicalComponentPkg,
                IEPBSArchitecture epbs => epbs.OwnedConfigurationItemPkg,
                _ => null,
            };
        }

        /// <summary>
        /// The component itself and every component below it: the types of its parts, for a physical component
        /// also the components deployed on it, and so on.
        /// </summary>
        /// <param name="component">the component</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the components, each once</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="component"/> or <paramref name="index"/> is <c>null</c></exception>
        public static List<IComponent> QuerySelfAndSubUsedAndDeployedComponents(this IComponent component, IModelIndex index)
        {
            Guard.NotNull(component, nameof(component));
            Guard.NotNull(index, nameof(index));

            var found = new List<IComponent> { component };
            var pending = new Stack<IComponent>();
            pending.Push(component);

            while (pending.Count > 0)
            {
                var current = pending.Pop();
                var below = current.QuerySubParts(index).Select(part => part.AbstractType).OfType<IComponent>();

                if (current is IPhysicalComponent physical)
                {
                    below = below.Concat(physical.QueryDeployedPhysicalComponents(index));
                }

                foreach (var sub in below.Where(sub => !found.Contains(sub)).ToList())
                {
                    found.Add(sub);
                    pending.Push(sub);
                }
            }

            return found;
        }

        /// <summary>
        /// The components that contain a component, through the parts that stand for it: the component that
        /// holds such a part, the components that contain that one, and so on.
        /// </summary>
        /// <param name="component">the component</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the containing components, the nearest first, each once</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="component"/> or <paramref name="index"/> is <c>null</c></exception>
        public static List<IComponent> QueryContainingComponents(this IComponent component, IModelIndex index)
        {
            Guard.NotNull(component, nameof(component));
            Guard.NotNull(index, nameof(index));

            var found = new List<IComponent>();
            var pending = new Queue<IComponent>();
            pending.Enqueue(component);

            while (pending.Count > 0)
            {
                var parents = pending.Dequeue().QueryRepresentingParts(index)
                    .Select(part => part.QueryFirstContainer<IComponent>())
                    .OfType<IComponent>()
                    .ToList();

                foreach (var parent in parents.Where(parent => !found.Contains(parent)))
                {
                    found.Add(parent);
                    pending.Enqueue(parent);
                }
            }

            return found;
        }

        /// <summary>
        /// The nature of a physical component; a component that says nothing about it has none.
        /// </summary>
        /// <param name="component">the physical component</param>
        /// <returns>the nature</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="component"/> is <c>null</c></exception>
        public static PhysicalComponentNature NatureOrDefault(this IPhysicalComponent component)
        {
            Guard.NotNull(component, nameof(component));

            return component.Nature ?? PhysicalComponentNature.UNSET;
        }

        /// <summary>
        /// Tells whether a component is decomposed: whether it holds a component or a package of components.
        /// </summary>
        /// <param name="component">the component</param>
        /// <returns>whether it holds a component or a package of components</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="component"/> is <c>null</c></exception>
        public static bool HoldsComponentsOrPackages(this IComponent component)
        {
            Guard.NotNull(component, nameof(component));

            return component.QueryContainedElements().Any(contained => contained is IComponent || contained is IComponentPkg);
        }

        /// <summary>
        /// Tells whether a component defines components below itself: whether it holds a component, or a
        /// package of components with a component somewhere in it.
        /// </summary>
        /// <param name="component">the component</param>
        /// <returns>whether a component is defined below it</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="component"/> is <c>null</c></exception>
        public static bool DefinesSubComponents(this IComponent component)
        {
            Guard.NotNull(component, nameof(component));

            return component.QueryContainedElements().Any(contained =>
                contained is IComponent
                || (contained is IComponentPkg && contained.QueryAllContainedElements().OfType<IComponent>().Any()));
        }

        /// <summary>
        /// The component exchanges of a component: those at its component ports, the communication means of an
        /// entity, and those at the parts that stand for the component.
        /// </summary>
        /// <param name="component">the component</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the component exchanges; one can be there more than once</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="component"/> or <paramref name="index"/> is <c>null</c></exception>
        public static List<IComponentExchange> QueryRelatedComponentExchanges(this IComponent component, IModelIndex index)
        {
            Guard.NotNull(component, nameof(component));
            Guard.NotNull(index, nameof(index));

            var exchanges = component.OwnedFeatures.OfType<IComponentPort>().SelectMany(port => port.QueryComponentExchanges(index)).ToList();

            if (component is IEntity entity)
            {
                exchanges.AddRange(entity.QueryInformationFlows(index).OfType<ICommunicationMean>());
            }

            foreach (var part in component.QueryRepresentingParts(index))
            {
                exchanges.AddRange(part.QueryInformationFlows(index).OfType<IComponentExchange>());
                exchanges.AddRange(index.QueryReferencers<IComponentExchangeEnd>(part, nameof(IComponentExchangeEnd.Part)).Select(end => end.Container).OfType<IComponentExchange>());
            }

            return exchanges;
        }

        /// <summary>
        /// The components that contain an element, from the inside out.
        /// </summary>
        /// <param name="element">the element</param>
        /// <returns>the components</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="element"/> is <c>null</c></exception>
        public static IEnumerable<IComponent> QueryComponentAncestors(this IAurigaElement element)
        {
            Guard.NotNull(element, nameof(element));

            return element.QuerySelfAndAncestors().Skip(1).OfType<IComponent>();
        }

        /// <summary>
        /// The interfaces a component implements, uses, requires and provides, in the order in which Capella
        /// reads them, with <c>null</c> at the place of each interface that is in a file that is not loaded.
        /// </summary>
        /// <param name="component">the component</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the interfaces and the places of the interfaces that are not loaded</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="component"/> or <paramref name="index"/> is <c>null</c></exception>
        public static List<IInterface?> QueryInterfacesInOrder(this IComponent component, IModelIndex index)
        {
            Guard.NotNull(component, nameof(component));
            Guard.NotNull(index, nameof(index));

            var result = new List<IInterface?>();

            foreach (var implementation in component.QueryImplementedInterfaceLinks(index))
            {
                AddEnd(result, implementation, nameof(IInterfaceImplementation.ImplementedInterface), implementation.ImplementedInterface);
            }

            foreach (var use in component.QueryUsedInterfaceLinks(index))
            {
                AddEnd(result, use, nameof(IInterfaceUse.UsedInterface), use.UsedInterface);
            }

            var ports = component.OwnedFeatures.OfType<IComponentPort>().ToList();

            result.AddRange(ports.SelectMany(port => port.QueryEnds(nameof(IComponentPort.RequiredInterfaces), port.RequiredInterfaces).Select(end => end.Element as IInterface)));
            result.AddRange(ports.SelectMany(port => port.QueryEnds(nameof(IComponentPort.ProvidedInterfaces), port.ProvidedInterfaces).Select(end => end.Element as IInterface)));

            return result;
        }

        /// <summary>
        /// Tells whether a component realizes a component that is in a file that is not loaded. Capella
        /// counts it among the realized components, as a component without interfaces.
        /// </summary>
        /// <param name="component">the component</param>
        /// <param name="index">the index of the model</param>
        /// <returns>whether it realizes such a component</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="component"/> or <paramref name="index"/> is <c>null</c></exception>
        public static bool RealizesUnloadedComponent(this IComponent component, IModelIndex index)
        {
            Guard.NotNull(component, nameof(component));
            Guard.NotNull(index, nameof(index));

            return component.QueryOutgoingTraces(index).OfType<IComponentRealization>().Any(realization => realization.HasUnloadedTarget<IComponent>());
        }

        /// <summary>
        /// The interfaces a component offers: those it implements and those its ports provide, also the ones
        /// of the components it specializes, with the interfaces those interfaces specialize.
        /// </summary>
        /// <param name="component">the component</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the interfaces, each once</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="component"/> or <paramref name="index"/> is <c>null</c></exception>
        public static HashSet<IInterface> QueryAllImplementedAndProvidedInterfaces(this IComponent component, IModelIndex index)
        {
            Guard.NotNull(component, nameof(component));
            Guard.NotNull(index, nameof(index));

            return CollectInterfaces(
                component,
                index,
                current => current.QueryImplementedInterfaceLinks(index).Select(link => link.ImplementedInterface).Concat(current.QueryProvidedInterfaces(index)));
        }

        /// <summary>
        /// The interfaces a component needs: those it uses and those its ports require, also the ones of the
        /// components it specializes, with the interfaces those interfaces specialize.
        /// </summary>
        /// <param name="component">the component</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the interfaces, each once</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="component"/> or <paramref name="index"/> is <c>null</c></exception>
        public static HashSet<IInterface> QueryAllUsedAndRequiredInterfaces(this IComponent component, IModelIndex index)
        {
            Guard.NotNull(component, nameof(component));
            Guard.NotNull(index, nameof(index));

            return CollectInterfaces(
                component,
                index,
                current => current.QueryUsedInterfaceLinks(index).Select(link => link.UsedInterface).Concat(current.QueryRequiredInterfaces(index)));
        }

        /// <summary>
        /// The packages of components that a component holds directly.
        /// </summary>
        /// <param name="component">the component</param>
        /// <returns>the packages; none for an entity, which cannot hold a package</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="component"/> is <c>null</c></exception>
        public static IEnumerable<IComponentPkg> QueryContainedComponentPkgs(this IComponent component)
        {
            Guard.NotNull(component, nameof(component));

            return component switch
            {
                ISystemComponent system => system.OwnedSystemComponentPkgs,
                ILogicalComponent logical => logical.OwnedLogicalComponentPkgs,
                IPhysicalComponent physical => physical.OwnedPhysicalComponentPkgs,
                IConfigurationItem item => item.OwnedConfigurationItemPkgs,
                _ => Enumerable.Empty<IComponentPkg>(),
            };
        }

        /// <summary>
        /// The packages of components that a package of components holds directly.
        /// </summary>
        /// <param name="package">the package</param>
        /// <returns>the packages</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="package"/> is <c>null</c></exception>
        public static IEnumerable<IComponentPkg> QueryContainedComponentPkgs(this IComponentPkg package)
        {
            Guard.NotNull(package, nameof(package));

            return package switch
            {
                IEntityPkg entities => entities.OwnedEntityPkgs,
                ISystemComponentPkg systems => systems.OwnedSystemComponentPkgs,
                ILogicalComponentPkg logicals => logicals.OwnedLogicalComponentPkgs,
                IPhysicalComponentPkg physicals => physicals.OwnedPhysicalComponentPkgs,
                IConfigurationItemPkg items => items.OwnedConfigurationItemPkgs,
                _ => Enumerable.Empty<IComponentPkg>(),
            };
        }

        /// <summary>
        /// The parts in a package of components and in the packages inside it. The parts of a package come
        /// before those of the packages it holds, and a package is finished before the next one starts.
        /// </summary>
        /// <param name="package">the package</param>
        /// <returns>the parts</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="package"/> is <c>null</c></exception>
        public static IEnumerable<IPart> QuerySubParts(this IComponentPkg package)
        {
            Guard.NotNull(package, nameof(package));

            return package.OwnedParts.Concat(package.QueryContainedComponentPkgs().SelectMany(QuerySubParts));
        }

        /// <summary>
        /// The parts inside a component: its own parts, followed by the parts in the packages of components
        /// it holds, at any depth. A package is finished, with the packages inside it, before the next one
        /// starts.
        /// </summary>
        /// <param name="component">the component</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the parts</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="component"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IPart> QuerySubParts(this IComponent component, IModelIndex index)
        {
            Guard.NotNull(component, nameof(component));
            Guard.NotNull(index, nameof(index));

            return component.QueryContainedParts(index).Concat(component.QueryContainedComponentPkgs().SelectMany(QuerySubParts));
        }

        /// <summary>
        /// Tells whether a component is composite: there is a part inside it, among its own parts or in the
        /// packages of components it holds.
        /// </summary>
        /// <param name="component">the component</param>
        /// <param name="index">the index of the model</param>
        /// <returns>whether the component has a part inside it</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="component"/> or <paramref name="index"/> is <c>null</c></exception>
        public static bool IsComposite(this IComponent component, IModelIndex index)
        {
            Guard.NotNull(component, nameof(component));
            Guard.NotNull(index, nameof(index));

            return component.QuerySubParts(index).Any();
        }

        /// <summary>
        /// The packages of components inside an element, at any depth, level by level: the packages the
        /// element holds directly come first, then the packages those hold, and so on.
        /// </summary>
        /// <param name="owner">the component or package that holds the packages</param>
        /// <returns>the packages</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="owner"/> is <c>null</c></exception>
        public static List<IComponentPkg> QueryNestedComponentPkgs(this IAurigaElement owner)
        {
            Guard.NotNull(owner, nameof(owner));

            var found = new List<IComponentPkg>();
            var pending = new Queue<IComponentPkg>(owner.QueryContainedElements().OfType<IComponentPkg>());

            while (pending.Count > 0)
            {
                var package = pending.Dequeue();
                found.Add(package);

                foreach (var nested in package.QueryContainedElements().OfType<IComponentPkg>())
                {
                    pending.Enqueue(nested);
                }
            }

            return found;
        }

        /// <summary>
        /// The parts inside a component, as <see cref="QuerySubParts(IComponent, IModelIndex)"/> gives them
        /// but in another order: its own parts, followed by the parts of the packages of components it
        /// holds level by level, as <see cref="QueryNestedComponentPkgs"/> lists those packages.
        /// </summary>
        /// <param name="component">the component</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the parts</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="component"/> or <paramref name="index"/> is <c>null</c></exception>
        public static List<IPart> QuerySubPartsByLevel(this IComponent component, IModelIndex index)
        {
            Guard.NotNull(component, nameof(component));
            Guard.NotNull(index, nameof(index));

            var parts = component.QueryContainedParts(index).ToList();

            foreach (var package in component.QueryNestedComponentPkgs())
            {
                parts.AddRange(package.OwnedParts);
            }

            return parts;
        }

        /// <summary>
        /// A component and all components below it: the components that type the parts inside it and, for a
        /// physical component, the components deployed on it, and so on for each of those. A cycle is
        /// followed once.
        /// </summary>
        /// <param name="component">the component</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the component and the components below it</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="component"/> or <paramref name="index"/> is <c>null</c></exception>
        public static HashSet<IComponent> QuerySelfAndAllSubComponents(this IComponent component, IModelIndex index)
        {
            Guard.NotNull(component, nameof(component));
            Guard.NotNull(index, nameof(index));

            var found = new HashSet<IComponent>();
            var pending = new Stack<IComponent>();
            pending.Push(component);

            while (pending.Count > 0)
            {
                var current = pending.Pop();

                if (!found.Add(current))
                {
                    continue;
                }

                foreach (var used in current.QuerySubPartsByLevel(index).Select(part => part.AbstractType).OfType<IComponent>())
                {
                    pending.Push(used);
                }

                if (current is IPhysicalComponent physical)
                {
                    foreach (var deployed in physical.QueryDeployedPhysicalComponents(index))
                    {
                        pending.Push(deployed);
                    }
                }
            }

            return found;
        }

        /// <summary>
        /// The components directly around a component: for each part the component types, the nearest
        /// component that contains that part.
        /// </summary>
        /// <param name="component">the component</param>
        /// <param name="index">the index of the model</param>
        /// <returns>
        /// one entry for each part, in the order of the parts; <c>null</c> for a part that is in no
        /// component
        /// </returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="component"/> or <paramref name="index"/> is <c>null</c></exception>
        public static List<IComponent?> QueryDirectParents(this IComponent component, IModelIndex index)
        {
            Guard.NotNull(component, nameof(component));
            Guard.NotNull(index, nameof(index));

            return component.QueryRepresentingParts(index).Select(part => part.QueryFirstContainer<IComponent>()).ToList();
        }

        /// <summary>
        /// Tells whether an element is a node of the system: a physical component of the nature node that
        /// is not an actor.
        /// </summary>
        /// <param name="element">the element, which may be absent</param>
        /// <returns>whether the element is such a physical component</returns>
        public static bool IsNodeComponent(this IAurigaElement? element)
        {
            return element is IPhysicalComponent { Nature: PhysicalComponentNature.NODE, Actor: false };
        }

        /// <summary>
        /// Tells whether an element is in a project that follows the approach of reusable components, in
        /// which a component can type several parts.
        /// </summary>
        /// <param name="element">the element</param>
        /// <returns>whether the project of the element states that approach</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="element"/> is <c>null</c></exception>
        public static bool IsInProjectWithReusableComponents(this IAurigaElement element)
        {
            Guard.NotNull(element, nameof(element));

            var project = element.QueryProject();

            return project != null && project.KeyValuePairs.Any(pair => pair != null && pair.Key == "projectApproach" && pair.Value == "ReusableComponents");
        }

        /// <summary>
        /// Tells whether a component is the system of its architecture: the root component, which stands for
        /// the thing that is engineered.
        /// </summary>
        /// <param name="component">the component</param>
        /// <param name="index">the index of the model</param>
        /// <returns>whether the component is the root component</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="component"/> or <paramref name="index"/> is <c>null</c></exception>
        public static bool IsRootComponent(this IComponent component, IModelIndex index)
        {
            Guard.NotNull(component, nameof(component));
            Guard.NotNull(index, nameof(index));

            var architecture = component.QueryBlockArchitecture();

            return architecture != null && ReferenceEquals(architecture.QuerySystem(index), component);
        }

        /// <summary>
        /// Adds the end of a single reference to a list: the element, or <c>null</c> for an element in a file
        /// that is not loaded. A reference that leads nowhere adds nothing.
        /// </summary>
        /// <param name="ends">the list</param>
        /// <param name="owner">the element that has the reference</param>
        /// <param name="propertyName">the name of the reference property</param>
        /// <param name="value">the value of the property</param>
        private static void AddEnd(List<IInterface?> ends, IAurigaElement owner, string propertyName, IInterface? value)
        {
            if (value != null || owner.QueryEnd(propertyName, value).IsUnloaded)
            {
                ends.Add(value);
            }
        }

        /// <summary>
        /// Collects the interfaces of a component and of the components it specializes, with the interfaces
        /// they specialize.
        /// </summary>
        /// <param name="component">the component</param>
        /// <param name="index">the index of the model</param>
        /// <param name="interfacesOf">gives the interfaces of one component</param>
        /// <returns>the interfaces, each once</returns>
        private static HashSet<IInterface> CollectInterfaces(IComponent component, IModelIndex index, System.Func<IComponent, IEnumerable<IInterface?>> interfacesOf)
        {
            var found = new HashSet<IInterface>();

            foreach (var current in component.QueryAllSupers(index).OfType<IComponent>().Append(component))
            {
                foreach (var contract in interfacesOf(current))
                {
                    if (contract != null && found.Add(contract))
                    {
                        found.UnionWith(contract.QueryAllSupers(index).OfType<IInterface>());
                    }
                }
            }

            return found;
        }
    }
}
