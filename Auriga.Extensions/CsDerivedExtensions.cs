// ------------------------------------------------------------------------------------------------
// <copyright file="CsDerivedExtensions.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Extensions
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    using Auriga.Model.Capellacore;
    using Auriga.Model.Cs;
    using Auriga.Model.Ctx;
    using Auriga.Model.Epbs;
    using Auriga.Model.Fa;
    using Auriga.Model.Information;
    using Auriga.Model.La;
    using Auriga.Model.Modellingcore;
    using Auriga.Model.Pa;

    /// <summary>
    /// Calculates the derived features of the package <c>cs</c> (composite structure). The generated
    /// properties for them are always empty, because Auriga holds a model as it is stored; these queries
    /// give what Capella shows for them.
    /// </summary>
    /// <remarks>
    /// There is one query for each derived feature, named <c>Query</c> and the name of the feature, on the
    /// interface that declares the feature. A feature with many values gives a sequence that is never
    /// <c>null</c>; a feature with one value gives <c>null</c> when there is none.
    /// </remarks>
    public static class CsDerivedExtensions
    {
        /// <summary>
        /// The configuration items that realize a physical artifact
        /// (<c>AbstractPhysicalArtifact.allocatorConfigurationItems</c>): the sources of the physical
        /// artifact realizations that arrive at it.
        /// </summary>
        /// <param name="artifact">the physical artifact</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the configuration items</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="artifact"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IConfigurationItem> QueryAllocatorConfigurationItems(this IAbstractPhysicalArtifact artifact, IModelIndex index)
        {
            Guard.NotNull(artifact, nameof(artifact));
            Guard.NotNull(index, nameof(index));

            return IncomingTraces<IPhysicalArtifactRealization>(artifact, index)
                .Select(realization => realization.QueryRealizingConfigurationItem(index))
                .OfType<IConfigurationItem>();
        }

        /// <summary>
        /// The physical links that end at an element (<c>AbstractPhysicalLinkEnd.involvedLinks</c>): the
        /// links that name it among their ends and, for a physical port, after those the links that name a
        /// link end of that port.
        /// </summary>
        /// <param name="end">the end of a physical link</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the physical links</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="end"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IPhysicalLink> QueryInvolvedLinks(this IAbstractPhysicalLinkEnd end, IModelIndex index)
        {
            Guard.NotNull(end, nameof(end));
            Guard.NotNull(index, nameof(index));

            var direct = index.QueryReferencers<IPhysicalLink>(end, nameof(IPhysicalLink.LinkEnds));

            if (!(end is IPhysicalPort))
            {
                return direct;
            }

            var throughLinkEnds = index.QueryReferencers<IPhysicalLinkEnd>(end, nameof(IPhysicalLinkEnd.Port))
                .SelectMany(linkEnd => index.QueryReferencers<IPhysicalLink>(linkEnd, nameof(IPhysicalLink.LinkEnds)));

            return direct.Concat(throughLinkEnds);
        }

        /// <summary>
        /// The architecture that an allocation allocates (<c>ArchitectureAllocation.allocatedArchitecture</c>):
        /// its target.
        /// </summary>
        /// <param name="allocation">the allocation</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the architecture, or <c>null</c> when the target is not an architecture</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="allocation"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IBlockArchitecture? QueryAllocatedArchitecture(this IArchitectureAllocation allocation, IModelIndex index)
        {
            Guard.NotNull(allocation, nameof(allocation));
            Guard.NotNull(index, nameof(index));

            return allocation.TargetElement as IBlockArchitecture;
        }

        /// <summary>
        /// The architecture that an allocation belongs to
        /// (<c>ArchitectureAllocation.allocatingArchitecture</c>): its source.
        /// </summary>
        /// <param name="allocation">the allocation</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the architecture, or <c>null</c> when the source is not an architecture</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="allocation"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IBlockArchitecture? QueryAllocatingArchitecture(this IArchitectureAllocation allocation, IModelIndex index)
        {
            Guard.NotNull(allocation, nameof(allocation));
            Guard.NotNull(index, nameof(index));

            return allocation.SourceElement as IBlockArchitecture;
        }

        /// <summary>
        /// The architecture allocations that leave an architecture
        /// (<c>BlockArchitecture.provisionedArchitectureAllocations</c>).
        /// </summary>
        /// <param name="architecture">the architecture</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the allocations</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="architecture"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IArchitectureAllocation> QueryProvisionedArchitectureAllocations(this IBlockArchitecture architecture, IModelIndex index)
        {
            Guard.NotNull(architecture, nameof(architecture));
            Guard.NotNull(index, nameof(index));

            return OutgoingTraces<IArchitectureAllocation>(architecture, index);
        }

        /// <summary>
        /// The architecture allocations that arrive at an architecture
        /// (<c>BlockArchitecture.provisioningArchitectureAllocations</c>).
        /// </summary>
        /// <param name="architecture">the architecture</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the allocations</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="architecture"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IArchitectureAllocation> QueryProvisioningArchitectureAllocations(this IBlockArchitecture architecture, IModelIndex index)
        {
            Guard.NotNull(architecture, nameof(architecture));
            Guard.NotNull(index, nameof(index));

            return IncomingTraces<IArchitectureAllocation>(architecture, index);
        }

        /// <summary>
        /// The architectures that an architecture realizes (<c>BlockArchitecture.allocatedArchitectures</c>):
        /// the targets of the allocations that leave it.
        /// </summary>
        /// <param name="architecture">the architecture</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the architectures</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="architecture"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IBlockArchitecture> QueryAllocatedArchitectures(this IBlockArchitecture architecture, IModelIndex index)
        {
            Guard.NotNull(architecture, nameof(architecture));
            Guard.NotNull(index, nameof(index));

            return architecture.QueryProvisionedArchitectureAllocations(index)
                .Select(allocation => allocation.QueryAllocatedArchitecture(index))
                .OfType<IBlockArchitecture>();
        }

        /// <summary>
        /// The architectures that realize an architecture (<c>BlockArchitecture.allocatingArchitectures</c>):
        /// the sources of the allocations that arrive at it.
        /// </summary>
        /// <param name="architecture">the architecture</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the architectures</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="architecture"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IBlockArchitecture> QueryAllocatingArchitectures(this IBlockArchitecture architecture, IModelIndex index)
        {
            Guard.NotNull(architecture, nameof(architecture));
            Guard.NotNull(index, nameof(index));

            return architecture.QueryProvisioningArchitectureAllocations(index)
                .Select(allocation => allocation.QueryAllocatingArchitecture(index))
                .OfType<IBlockArchitecture>();
        }

        /// <summary>
        /// The system of an architecture (<c>BlockArchitecture.system</c>): the first component that is not
        /// an actor, directly in the root component package of the architecture.
        /// </summary>
        /// <param name="architecture">the architecture</param>
        /// <param name="index">the index of the model</param>
        /// <returns>
        /// the system, or <c>null</c> when the architecture has no root component package, when that package
        /// holds only actors, or when the architecture is an operational analysis
        /// </returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="architecture"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IComponent? QuerySystem(this IBlockArchitecture architecture, IModelIndex index)
        {
            Guard.NotNull(architecture, nameof(architecture));
            Guard.NotNull(index, nameof(index));

            switch (architecture)
            {
                case ISystemAnalysis systemAnalysis:
                    return FirstThatIsNotAnActor(systemAnalysis.OwnedSystemComponentPkg?.OwnedSystemComponents);
                case ILogicalArchitecture logicalArchitecture:
                    return FirstThatIsNotAnActor(logicalArchitecture.OwnedLogicalComponentPkg?.OwnedLogicalComponents);
                case IPhysicalArchitecture physicalArchitecture:
                    return FirstThatIsNotAnActor(physicalArchitecture.OwnedPhysicalComponentPkg?.OwnedPhysicalComponents);
                case IEPBSArchitecture epbsArchitecture:
                    return FirstThatIsNotAnActor(epbsArchitecture.OwnedConfigurationItemPkg?.OwnedConfigurationItems);
                default:
                    return null;
            }
        }

        /// <summary>
        /// The component ports of a component (<c>Component.containedComponentPorts</c>): those among its
        /// own features.
        /// </summary>
        /// <param name="component">the component</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the component ports</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="component"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IComponentPort> QueryContainedComponentPorts(this IComponent component, IModelIndex index)
        {
            Guard.NotNull(component, nameof(component));
            Guard.NotNull(index, nameof(index));

            return component.OwnedFeatures.OfType<IComponentPort>();
        }

        /// <summary>
        /// The parts of a component (<c>Component.containedParts</c>): those among its own features.
        /// </summary>
        /// <param name="component">the component</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the parts</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="component"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IPart> QueryContainedParts(this IComponent component, IModelIndex index)
        {
            Guard.NotNull(component, nameof(component));
            Guard.NotNull(index, nameof(index));

            return component.OwnedFeatures.OfType<IPart>();
        }

        /// <summary>
        /// The physical ports of a component (<c>Component.containedPhysicalPorts</c>): those among its own
        /// features.
        /// </summary>
        /// <param name="component">the component</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the physical ports</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="component"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IPhysicalPort> QueryContainedPhysicalPorts(this IComponent component, IModelIndex index)
        {
            Guard.NotNull(component, nameof(component));
            Guard.NotNull(index, nameof(index));

            return component.OwnedFeatures.OfType<IPhysicalPort>();
        }

        /// <summary>
        /// The links from a component to the interfaces it implements
        /// (<c>Component.implementedInterfaceLinks</c>): the interface implementations it owns.
        /// </summary>
        /// <param name="component">the component</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the interface implementations</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="component"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IInterfaceImplementation> QueryImplementedInterfaceLinks(this IComponent component, IModelIndex index)
        {
            Guard.NotNull(component, nameof(component));
            Guard.NotNull(index, nameof(index));

            return component.OwnedInterfaceImplementations;
        }

        /// <summary>
        /// The interfaces that a component implements (<c>Component.implementedInterfaces</c>): one for each
        /// interface implementation it owns that names an interface.
        /// </summary>
        /// <param name="component">the component</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the interfaces</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="component"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IInterface> QueryImplementedInterfaces(this IComponent component, IModelIndex index)
        {
            Guard.NotNull(component, nameof(component));
            Guard.NotNull(index, nameof(index));

            return component.QueryImplementedInterfaceLinks(index)
                .Select(implementation => implementation.ImplementedInterface)
                .Where(implemented => implemented != null);
        }

        /// <summary>
        /// The interfaces that a component provides (<c>Component.providedInterfaces</c>): those that its
        /// own component ports provide, port after port.
        /// </summary>
        /// <param name="component">the component</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the interfaces</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="component"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IInterface> QueryProvidedInterfaces(this IComponent component, IModelIndex index)
        {
            Guard.NotNull(component, nameof(component));
            Guard.NotNull(index, nameof(index));

            return component.OwnedFeatures.OfType<IComponentPort>().SelectMany(port => port.ProvidedInterfaces);
        }

        /// <summary>
        /// The interfaces that a component requires (<c>Component.requiredInterfaces</c>): those that its
        /// own component ports require, port after port.
        /// </summary>
        /// <param name="component">the component</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the interfaces</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="component"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IInterface> QueryRequiredInterfaces(this IComponent component, IModelIndex index)
        {
            Guard.NotNull(component, nameof(component));
            Guard.NotNull(index, nameof(index));

            return component.OwnedFeatures.OfType<IComponentPort>().SelectMany(port => port.RequiredInterfaces);
        }

        /// <summary>
        /// The components that a component realizes (<c>Component.realizedComponents</c>): the targets of
        /// the component realizations that leave it.
        /// </summary>
        /// <param name="component">the component</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the components</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="component"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IComponent> QueryRealizedComponents(this IComponent component, IModelIndex index)
        {
            Guard.NotNull(component, nameof(component));
            Guard.NotNull(index, nameof(index));

            return OutgoingTraces<IComponentRealization>(component, index)
                .Select(realization => realization.QueryRealizedComponent(index))
                .OfType<IComponent>();
        }

        /// <summary>
        /// The components that realize a component (<c>Component.realizingComponents</c>): the sources of
        /// the component realizations that arrive at it.
        /// </summary>
        /// <param name="component">the component</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the components</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="component"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IComponent> QueryRealizingComponents(this IComponent component, IModelIndex index)
        {
            Guard.NotNull(component, nameof(component));
            Guard.NotNull(index, nameof(index));

            return IncomingTraces<IComponentRealization>(component, index)
                .Select(realization => realization.QueryRealizingComponent(index))
                .OfType<IComponent>();
        }

        /// <summary>
        /// The parts that stand for a component (<c>Component.representingParts</c>): the parts that have
        /// the component as their type.
        /// </summary>
        /// <param name="component">the component</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the parts</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="component"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IPart> QueryRepresentingParts(this IComponent component, IModelIndex index)
        {
            Guard.NotNull(component, nameof(component));
            Guard.NotNull(index, nameof(index));

            return TypedElementsOf(component, index).OfType<IPart>();
        }

        /// <summary>
        /// The links from a component to the interfaces it uses (<c>Component.usedInterfaceLinks</c>): the
        /// interface uses it owns.
        /// </summary>
        /// <param name="component">the component</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the interface uses</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="component"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IInterfaceUse> QueryUsedInterfaceLinks(this IComponent component, IModelIndex index)
        {
            Guard.NotNull(component, nameof(component));
            Guard.NotNull(index, nameof(index));

            return component.OwnedInterfaceUses;
        }

        /// <summary>
        /// The interfaces that a component uses (<c>Component.usedInterfaces</c>): one for each interface
        /// use it owns that names an interface.
        /// </summary>
        /// <param name="component">the component</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the interfaces</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="component"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IInterface> QueryUsedInterfaces(this IComponent component, IModelIndex index)
        {
            Guard.NotNull(component, nameof(component));
            Guard.NotNull(index, nameof(index));

            return component.QueryUsedInterfaceLinks(index)
                .Select(use => use.UsedInterface)
                .Where(used => used != null);
        }

        /// <summary>
        /// The component that a realization realizes (<c>ComponentRealization.realizedComponent</c>): its
        /// target.
        /// </summary>
        /// <param name="realization">the realization</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the component, or <c>null</c> when the target is not a component</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="realization"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IComponent? QueryRealizedComponent(this IComponentRealization realization, IModelIndex index)
        {
            Guard.NotNull(realization, nameof(realization));
            Guard.NotNull(index, nameof(index));

            return realization.TargetElement as IComponent;
        }

        /// <summary>
        /// The component that a realization belongs to (<c>ComponentRealization.realizingComponent</c>): its
        /// source.
        /// </summary>
        /// <param name="realization">the realization</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the component, or <c>null</c> when the source is not a component</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="realization"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IComponent? QueryRealizingComponent(this IComponentRealization realization, IModelIndex index)
        {
            Guard.NotNull(realization, nameof(realization));
            Guard.NotNull(index, nameof(index));

            return realization.SourceElement as IComponent;
        }

        /// <summary>
        /// The deployment links that deploy an element (<c>DeployableElement.deployingLinks</c>): those that
        /// name it as the deployed element.
        /// </summary>
        /// <param name="element">the element that can be deployed</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the deployment links</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="element"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IAbstractDeploymentLink> QueryDeployingLinks(this IDeployableElement element, IModelIndex index)
        {
            Guard.NotNull(element, nameof(element));
            Guard.NotNull(index, nameof(index));

            return index.QueryReferencers<IAbstractDeploymentLink>(element, nameof(IAbstractDeploymentLink.DeployedElement));
        }

        /// <summary>
        /// The deployment links that deploy something on an element
        /// (<c>DeploymentTarget.deploymentLinks</c>): those that name it as their location.
        /// </summary>
        /// <param name="target">the element on which can be deployed</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the deployment links</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="target"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IAbstractDeploymentLink> QueryDeploymentLinks(this IDeploymentTarget target, IModelIndex index)
        {
            Guard.NotNull(target, nameof(target));
            Guard.NotNull(index, nameof(index));

            return index.QueryReferencers<IAbstractDeploymentLink>(target, nameof(IAbstractDeploymentLink.Location));
        }

        /// <summary>
        /// The interface that an exchange item allocation belongs to
        /// (<c>ExchangeItemAllocation.allocatingInterface</c>): its container.
        /// </summary>
        /// <param name="allocation">the exchange item allocation</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the interface, or <c>null</c> when the container is not an interface</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="allocation"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IInterface? QueryAllocatingInterface(this IExchangeItemAllocation allocation, IModelIndex index)
        {
            Guard.NotNull(allocation, nameof(allocation));
            Guard.NotNull(index, nameof(index));

            return allocation.Container as IInterface;
        }

        /// <summary>
        /// The components that allocate an interface (<c>Interface.allocatingComponents</c>): the sources,
        /// when they are components, of the interface allocations that arrive at it.
        /// </summary>
        /// <param name="element">the interface</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the components</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="element"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IComponent> QueryAllocatingComponents(this IInterface element, IModelIndex index)
        {
            Guard.NotNull(element, nameof(element));
            Guard.NotNull(index, nameof(index));

            return element.QueryProvisioningInterfaceAllocations(index)
                .Select(allocation => allocation.QueryAllocatingInterfaceAllocator(index))
                .OfType<IComponent>();
        }

        /// <summary>
        /// The interfaces that allocate an interface (<c>Interface.allocatingInterfaces</c>): the sources,
        /// when they are interfaces, of the interface allocations that arrive at it.
        /// </summary>
        /// <param name="element">the interface</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the interfaces</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="element"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IInterface> QueryAllocatingInterfaces(this IInterface element, IModelIndex index)
        {
            Guard.NotNull(element, nameof(element));
            Guard.NotNull(index, nameof(index));

            return element.QueryProvisioningInterfaceAllocations(index)
                .Select(allocation => allocation.QueryAllocatingInterfaceAllocator(index))
                .OfType<IInterface>();
        }

        /// <summary>
        /// The exchange items of an interface (<c>Interface.exchangeItems</c>): one for each exchange item
        /// allocation it owns that names an item.
        /// </summary>
        /// <param name="element">the interface</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the exchange items</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="element"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IExchangeItem> QueryExchangeItems(this IInterface element, IModelIndex index)
        {
            Guard.NotNull(element, nameof(element));
            Guard.NotNull(index, nameof(index));

            return element.OwnedExchangeItemAllocations
                .Select(allocation => allocation.AllocatedItem)
                .Where(item => item != null);
        }

        /// <summary>
        /// The components that implement an interface (<c>Interface.implementorComponents</c>): the owners
        /// of the interface implementations that name it.
        /// </summary>
        /// <param name="element">the interface</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the components</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="element"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IComponent> QueryImplementorComponents(this IInterface element, IModelIndex index)
        {
            Guard.NotNull(element, nameof(element));
            Guard.NotNull(index, nameof(index));

            return element.QueryInterfaceImplementations(index)
                .Select(implementation => implementation.QueryInterfaceImplementor(index))
                .OfType<IComponent>();
        }

        /// <summary>
        /// The interface implementations that name an interface (<c>Interface.interfaceImplementations</c>).
        /// </summary>
        /// <param name="element">the interface</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the interface implementations</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="element"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IInterfaceImplementation> QueryInterfaceImplementations(this IInterface element, IModelIndex index)
        {
            Guard.NotNull(element, nameof(element));
            Guard.NotNull(index, nameof(index));

            return index.QueryReferencers<IInterfaceImplementation>(element, nameof(IInterfaceImplementation.ImplementedInterface));
        }

        /// <summary>
        /// The interface uses that name an interface (<c>Interface.interfaceUses</c>).
        /// </summary>
        /// <param name="element">the interface</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the interface uses</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="element"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IInterfaceUse> QueryInterfaceUses(this IInterface element, IModelIndex index)
        {
            Guard.NotNull(element, nameof(element));
            Guard.NotNull(index, nameof(index));

            return index.QueryReferencers<IInterfaceUse>(element, nameof(IInterfaceUse.UsedInterface));
        }

        /// <summary>
        /// The component ports that provide an interface (<c>Interface.providingComponentPorts</c>).
        /// </summary>
        /// <param name="element">the interface</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the component ports</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="element"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IComponentPort> QueryProvidingComponentPorts(this IInterface element, IModelIndex index)
        {
            Guard.NotNull(element, nameof(element));
            Guard.NotNull(index, nameof(index));

            return index.QueryReferencers<IComponentPort>(element, nameof(IPort.ProvidedInterfaces));
        }

        /// <summary>
        /// The components that provide an interface (<c>Interface.providingComponents</c>): the owners of
        /// the component ports that provide it, once for each such port.
        /// </summary>
        /// <param name="element">the interface</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the components</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="element"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IComponent> QueryProvidingComponents(this IInterface element, IModelIndex index)
        {
            Guard.NotNull(element, nameof(element));
            Guard.NotNull(index, nameof(index));

            return element.QueryProvidingComponentPorts(index).Select(port => port.Container).OfType<IComponent>();
        }

        /// <summary>
        /// The interface allocations that arrive at an interface
        /// (<c>Interface.provisioningInterfaceAllocations</c>).
        /// </summary>
        /// <param name="element">the interface</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the interface allocations</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="element"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IInterfaceAllocation> QueryProvisioningInterfaceAllocations(this IInterface element, IModelIndex index)
        {
            Guard.NotNull(element, nameof(element));
            Guard.NotNull(index, nameof(index));

            return IncomingTraces<IInterfaceAllocation>(element, index);
        }

        /// <summary>
        /// The interfaces of the system analysis that an interface realizes
        /// (<c>Interface.realizedContextInterfaces</c>): the targets of the context interface realizations
        /// that leave it.
        /// </summary>
        /// <param name="element">the interface</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the interfaces</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="element"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IInterface> QueryRealizedContextInterfaces(this IInterface element, IModelIndex index)
        {
            Guard.NotNull(element, nameof(element));
            Guard.NotNull(index, nameof(index));

            return OutgoingTraces<IContextInterfaceRealization>(element, index)
                .Select(realization => realization.TargetElement)
                .OfType<IInterface>();
        }

        /// <summary>
        /// The interfaces of the logical architecture that an interface realizes
        /// (<c>Interface.realizedLogicalInterfaces</c>): the targets of the logical interface realizations
        /// that leave it.
        /// </summary>
        /// <param name="element">the interface</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the interfaces</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="element"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IInterface> QueryRealizedLogicalInterfaces(this IInterface element, IModelIndex index)
        {
            Guard.NotNull(element, nameof(element));
            Guard.NotNull(index, nameof(index));

            return OutgoingTraces<ILogicalInterfaceRealization>(element, index)
                .Select(realization => realization.TargetElement)
                .OfType<IInterface>();
        }

        /// <summary>
        /// The interfaces of the logical architecture that realize an interface
        /// (<c>Interface.realizingLogicalInterfaces</c>): the sources of the context interface realizations
        /// that arrive at it.
        /// </summary>
        /// <param name="element">the interface</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the interfaces</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="element"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IInterface> QueryRealizingLogicalInterfaces(this IInterface element, IModelIndex index)
        {
            Guard.NotNull(element, nameof(element));
            Guard.NotNull(index, nameof(index));

            return IncomingTraces<IContextInterfaceRealization>(element, index)
                .Select(realization => realization.SourceElement)
                .OfType<IInterface>();
        }

        /// <summary>
        /// The interfaces of the physical architecture that realize an interface
        /// (<c>Interface.realizingPhysicalInterfaces</c>): the sources of the logical interface realizations
        /// that arrive at it.
        /// </summary>
        /// <param name="element">the interface</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the interfaces</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="element"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IInterface> QueryRealizingPhysicalInterfaces(this IInterface element, IModelIndex index)
        {
            Guard.NotNull(element, nameof(element));
            Guard.NotNull(index, nameof(index));

            return IncomingTraces<ILogicalInterfaceRealization>(element, index)
                .Select(realization => realization.SourceElement)
                .OfType<IInterface>();
        }

        /// <summary>
        /// The component ports that require an interface (<c>Interface.requiringComponentPorts</c>).
        /// </summary>
        /// <param name="element">the interface</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the component ports</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="element"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IComponentPort> QueryRequiringComponentPorts(this IInterface element, IModelIndex index)
        {
            Guard.NotNull(element, nameof(element));
            Guard.NotNull(index, nameof(index));

            return index.QueryReferencers<IComponentPort>(element, nameof(IPort.RequiredInterfaces));
        }

        /// <summary>
        /// The components that require an interface (<c>Interface.requiringComponents</c>): the owners of
        /// the component ports that require it, once for each such port.
        /// </summary>
        /// <param name="element">the interface</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the components</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="element"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IComponent> QueryRequiringComponents(this IInterface element, IModelIndex index)
        {
            Guard.NotNull(element, nameof(element));
            Guard.NotNull(index, nameof(index));

            return element.QueryRequiringComponentPorts(index).Select(port => port.Container).OfType<IComponent>();
        }

        /// <summary>
        /// The components that use an interface (<c>Interface.userComponents</c>): the owners of the
        /// interface uses that name it.
        /// </summary>
        /// <param name="element">the interface</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the components</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="element"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IComponent> QueryUserComponents(this IInterface element, IModelIndex index)
        {
            Guard.NotNull(element, nameof(element));
            Guard.NotNull(index, nameof(index));

            return element.QueryInterfaceUses(index)
                .Select(use => use.QueryInterfaceUser(index))
                .OfType<IComponent>();
        }

        /// <summary>
        /// The interface that an allocation allocates (<c>InterfaceAllocation.allocatedInterface</c>): its
        /// target.
        /// </summary>
        /// <param name="allocation">the interface allocation</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the interface, or <c>null</c> when the target is not an interface</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="allocation"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IInterface? QueryAllocatedInterface(this IInterfaceAllocation allocation, IModelIndex index)
        {
            Guard.NotNull(allocation, nameof(allocation));
            Guard.NotNull(index, nameof(index));

            return allocation.TargetElement as IInterface;
        }

        /// <summary>
        /// The element that an interface allocation belongs to
        /// (<c>InterfaceAllocation.allocatingInterfaceAllocator</c>): its source.
        /// </summary>
        /// <param name="allocation">the interface allocation</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the source, or <c>null</c> when it cannot allocate interfaces</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="allocation"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IInterfaceAllocator? QueryAllocatingInterfaceAllocator(this IInterfaceAllocation allocation, IModelIndex index)
        {
            Guard.NotNull(allocation, nameof(allocation));
            Guard.NotNull(index, nameof(index));

            return allocation.SourceElement as IInterfaceAllocator;
        }

        /// <summary>
        /// The interfaces that an element allocates (<c>InterfaceAllocator.allocatedInterfaces</c>): the
        /// targets of the interface allocations that leave it.
        /// </summary>
        /// <param name="allocator">the element that allocates interfaces</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the interfaces</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="allocator"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IInterface> QueryAllocatedInterfaces(this IInterfaceAllocator allocator, IModelIndex index)
        {
            Guard.NotNull(allocator, nameof(allocator));
            Guard.NotNull(index, nameof(index));

            return allocator.QueryProvisionedInterfaceAllocations(index)
                .Select(allocation => allocation.QueryAllocatedInterface(index))
                .OfType<IInterface>();
        }

        /// <summary>
        /// The interface allocations that leave an element
        /// (<c>InterfaceAllocator.provisionedInterfaceAllocations</c>).
        /// </summary>
        /// <param name="allocator">the element that allocates interfaces</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the interface allocations</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="allocator"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IInterfaceAllocation> QueryProvisionedInterfaceAllocations(this IInterfaceAllocator allocator, IModelIndex index)
        {
            Guard.NotNull(allocator, nameof(allocator));
            Guard.NotNull(index, nameof(index));

            return OutgoingTraces<IInterfaceAllocation>(allocator, index);
        }

        /// <summary>
        /// The component that implements the interface of an interface implementation
        /// (<c>InterfaceImplementation.interfaceImplementor</c>): its container.
        /// </summary>
        /// <param name="implementation">the interface implementation</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the component, or <c>null</c> when the container is not a component</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="implementation"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IComponent? QueryInterfaceImplementor(this IInterfaceImplementation implementation, IModelIndex index)
        {
            Guard.NotNull(implementation, nameof(implementation));
            Guard.NotNull(index, nameof(index));

            return implementation.Container as IComponent;
        }

        /// <summary>
        /// The component that uses the interface of an interface use (<c>InterfaceUse.interfaceUser</c>):
        /// its container.
        /// </summary>
        /// <param name="use">the interface use</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the component, or <c>null</c> when the container is not a component</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="use"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IComponent? QueryInterfaceUser(this IInterfaceUse use, IModelIndex index)
        {
            Guard.NotNull(use, nameof(use));
            Guard.NotNull(index, nameof(index));

            return use.Container as IComponent;
        }

        /// <summary>
        /// The parts that are deployed on a part (<c>Part.deployedParts</c>): the deployed elements, when
        /// they are parts, of the deployment links that have the part as their location.
        /// </summary>
        /// <param name="part">the part</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the parts</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="part"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IPart> QueryDeployedParts(this IPart part, IModelIndex index)
        {
            Guard.NotNull(part, nameof(part));
            Guard.NotNull(index, nameof(index));

            return part.QueryDeploymentLinks(index).Select(link => link.DeployedElement).OfType<IPart>();
        }

        /// <summary>
        /// The parts on which a part is deployed (<c>Part.deployingParts</c>): the locations, when they are
        /// parts, of the deployment links that deploy the part.
        /// </summary>
        /// <param name="part">the part</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the parts</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="part"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IPart> QueryDeployingParts(this IPart part, IModelIndex index)
        {
            Guard.NotNull(part, nameof(part));
            Guard.NotNull(index, nameof(index));

            return part.QueryDeployingLinks(index).Select(link => link.Location).OfType<IPart>();
        }

        /// <summary>
        /// The interfaces that a part provides (<c>Part.providedInterfaces</c>): those that the component
        /// that is its type provides.
        /// </summary>
        /// <param name="part">the part</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the interfaces; none when the type of the part is not a component</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="part"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IInterface> QueryProvidedInterfaces(this IPart part, IModelIndex index)
        {
            Guard.NotNull(part, nameof(part));
            Guard.NotNull(index, nameof(index));

            return TypeOf(part) is IComponent component ? component.QueryProvidedInterfaces(index) : Enumerable.Empty<IInterface>();
        }

        /// <summary>
        /// The interfaces that a part requires (<c>Part.requiredInterfaces</c>): those that the component
        /// that is its type requires.
        /// </summary>
        /// <param name="part">the part</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the interfaces; none when the type of the part is not a component</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="part"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IInterface> QueryRequiredInterfaces(this IPart part, IModelIndex index)
        {
            Guard.NotNull(part, nameof(part));
            Guard.NotNull(index, nameof(index));

            return TypeOf(part) is IComponent component ? component.QueryRequiredInterfaces(index) : Enumerable.Empty<IInterface>();
        }

        /// <summary>
        /// The categories of a physical link (<c>PhysicalLink.categories</c>): those that name it among
        /// their links.
        /// </summary>
        /// <param name="link">the physical link</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the categories</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="link"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IPhysicalLinkCategory> QueryCategories(this IPhysicalLink link, IModelIndex index)
        {
            Guard.NotNull(link, nameof(link));
            Guard.NotNull(index, nameof(index));

            return index.QueryReferencers<IPhysicalLinkCategory>(link, nameof(IPhysicalLinkCategory.Links));
        }

        /// <summary>
        /// The physical links that a physical link realizes (<c>PhysicalLink.realizedPhysicalLinks</c>): the
        /// targets of the physical link realizations that leave it.
        /// </summary>
        /// <param name="link">the physical link</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the physical links</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="link"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IPhysicalLink> QueryRealizedPhysicalLinks(this IPhysicalLink link, IModelIndex index)
        {
            Guard.NotNull(link, nameof(link));
            Guard.NotNull(index, nameof(index));

            return OutgoingTraces<IPhysicalLinkRealization>(link, index)
                .Select(realization => realization.TargetElement)
                .OfType<IPhysicalLink>();
        }

        /// <summary>
        /// The physical links that realize a physical link (<c>PhysicalLink.realizingPhysicalLinks</c>): the
        /// sources of the physical link realizations that arrive at it.
        /// </summary>
        /// <param name="link">the physical link</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the physical links</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="link"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IPhysicalLink> QueryRealizingPhysicalLinks(this IPhysicalLink link, IModelIndex index)
        {
            Guard.NotNull(link, nameof(link));
            Guard.NotNull(index, nameof(index));

            return IncomingTraces<IPhysicalLinkRealization>(link, index)
                .Select(realization => realization.SourceElement)
                .OfType<IPhysicalLink>();
        }

        /// <summary>
        /// The physical port where a physical link starts (<c>PhysicalLink.sourcePhysicalPort</c>): its
        /// first end, or the port of that end when it is a link end.
        /// </summary>
        /// <param name="link">the physical link</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the physical port, or <c>null</c> when the link has no end</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="link"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IPhysicalPort? QuerySourcePhysicalPort(this IPhysicalLink link, IModelIndex index)
        {
            Guard.NotNull(link, nameof(link));
            Guard.NotNull(index, nameof(index));

            return PortOfEnd(link, 0);
        }

        /// <summary>
        /// The physical port where a physical link arrives (<c>PhysicalLink.targetPhysicalPort</c>): its
        /// second end, or the port of that end when it is a link end.
        /// </summary>
        /// <param name="link">the physical link</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the physical port, or <c>null</c> when the link has fewer than two ends</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="link"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IPhysicalPort? QueryTargetPhysicalPort(this IPhysicalLink link, IModelIndex index)
        {
            Guard.NotNull(link, nameof(link));
            Guard.NotNull(index, nameof(index));

            return PortOfEnd(link, 1);
        }

        /// <summary>
        /// The involvements where a physical path starts (<c>PhysicalPath.firstPhysicalPathInvolvements</c>):
        /// those it owns that involve an element and that have no previous involvement.
        /// </summary>
        /// <param name="path">the physical path</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the involvements</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="path"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IPhysicalPathInvolvement> QueryFirstPhysicalPathInvolvements(this IPhysicalPath path, IModelIndex index)
        {
            Guard.NotNull(path, nameof(path));
            Guard.NotNull(index, nameof(index));

            return path.OwnedPhysicalPathInvolvements
                .Where(involvement => involvement.Involved != null && !involvement.QueryPreviousInvolvements(index).Any());
        }

        /// <summary>
        /// The physical paths that a physical path realizes (<c>PhysicalPath.realizedPhysicalPaths</c>): the
        /// targets of the physical path realizations that leave it.
        /// </summary>
        /// <param name="path">the physical path</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the physical paths</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="path"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IPhysicalPath> QueryRealizedPhysicalPaths(this IPhysicalPath path, IModelIndex index)
        {
            Guard.NotNull(path, nameof(path));
            Guard.NotNull(index, nameof(index));

            return OutgoingTraces<IPhysicalPathRealization>(path, index)
                .Select(realization => realization.TargetElement)
                .OfType<IPhysicalPath>();
        }

        /// <summary>
        /// The physical paths that realize a physical path (<c>PhysicalPath.realizingPhysicalPaths</c>): the
        /// sources of the physical path realizations that arrive at it.
        /// </summary>
        /// <param name="path">the physical path</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the physical paths</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="path"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IPhysicalPath> QueryRealizingPhysicalPaths(this IPhysicalPath path, IModelIndex index)
        {
            Guard.NotNull(path, nameof(path));
            Guard.NotNull(index, nameof(index));

            return IncomingTraces<IPhysicalPathRealization>(path, index)
                .Select(realization => realization.SourceElement)
                .OfType<IPhysicalPath>();
        }

        /// <summary>
        /// The component that a step of a physical path goes through
        /// (<c>PhysicalPathInvolvement.involvedComponent</c>): the type of the part that the step involves.
        /// </summary>
        /// <param name="involvement">the step of a physical path</param>
        /// <param name="index">the index of the model</param>
        /// <returns>
        /// the component, or <c>null</c> when the step does not involve a part or the type of the part is
        /// not a component
        /// </returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="involvement"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IComponent? QueryInvolvedComponent(this IPhysicalPathInvolvement involvement, IModelIndex index)
        {
            Guard.NotNull(involvement, nameof(involvement));
            Guard.NotNull(index, nameof(index));

            return involvement.Involved is IPart part ? TypeOf(part) as IComponent : null;
        }

        /// <summary>
        /// The element that a step of a physical path involves
        /// (<c>PhysicalPathInvolvement.involvedElement</c>).
        /// </summary>
        /// <param name="involvement">the step of a physical path</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the element, or <c>null</c> when the step involves nothing that a path can go through</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="involvement"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IAbstractPathInvolvedElement? QueryInvolvedElement(this IPhysicalPathInvolvement involvement, IModelIndex index)
        {
            Guard.NotNull(involvement, nameof(involvement));
            Guard.NotNull(index, nameof(index));

            return involvement.Involved as IAbstractPathInvolvedElement;
        }

        /// <summary>
        /// The steps that come before a step of a physical path
        /// (<c>PhysicalPathInvolvement.previousInvolvements</c>): the steps of the same path that name it as
        /// a next step.
        /// </summary>
        /// <param name="involvement">the step of a physical path</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the steps; none when the step is not owned by a physical path</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="involvement"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IPhysicalPathInvolvement> QueryPreviousInvolvements(this IPhysicalPathInvolvement involvement, IModelIndex index)
        {
            Guard.NotNull(involvement, nameof(involvement));
            Guard.NotNull(index, nameof(index));

            if (!(involvement.Container is IPhysicalPath path))
            {
                return Enumerable.Empty<IPhysicalPathInvolvement>();
            }

            return index.QueryReferencers<IPhysicalPathInvolvement>(involvement, nameof(IPhysicalPathInvolvement.NextInvolvements))
                .Where(previous => path.OwnedPhysicalPathInvolvements.Contains(previous));
        }

        /// <summary>
        /// The physical path that a step of another path refers to
        /// (<c>PhysicalPathReference.referencedPhysicalPath</c>): the element it involves.
        /// </summary>
        /// <param name="reference">the reference to a physical path</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the physical path, or <c>null</c> when the step does not involve a physical path</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="reference"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IPhysicalPath? QueryReferencedPhysicalPath(this IPhysicalPathReference reference, IModelIndex index)
        {
            Guard.NotNull(reference, nameof(reference));
            Guard.NotNull(index, nameof(index));

            return reference.Involved as IPhysicalPath;
        }

        /// <summary>
        /// The component ports that a physical port carries (<c>PhysicalPort.allocatedComponentPorts</c>):
        /// the allocated ports of the component port allocations that leave it.
        /// </summary>
        /// <param name="port">the physical port</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the component ports</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="port"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IComponentPort> QueryAllocatedComponentPorts(this IPhysicalPort port, IModelIndex index)
        {
            Guard.NotNull(port, nameof(port));
            Guard.NotNull(index, nameof(index));

            return OutgoingTraces<IComponentPortAllocation>(port, index).Select(AllocatedPortOf).OfType<IComponentPort>();
        }

        /// <summary>
        /// The physical ports that a physical port realizes (<c>PhysicalPort.realizedPhysicalPorts</c>): the
        /// targets of the physical port realizations that leave it.
        /// </summary>
        /// <param name="port">the physical port</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the physical ports</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="port"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IPhysicalPort> QueryRealizedPhysicalPorts(this IPhysicalPort port, IModelIndex index)
        {
            Guard.NotNull(port, nameof(port));
            Guard.NotNull(index, nameof(index));

            return OutgoingTraces<IPhysicalPortRealization>(port, index)
                .Select(realization => realization.TargetElement)
                .OfType<IPhysicalPort>();
        }

        /// <summary>
        /// The physical ports that realize a physical port (<c>PhysicalPort.realizingPhysicalPorts</c>): the
        /// sources of the physical port realizations that arrive at it.
        /// </summary>
        /// <param name="port">the physical port</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the physical ports</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="port"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IPhysicalPort> QueryRealizingPhysicalPorts(this IPhysicalPort port, IModelIndex index)
        {
            Guard.NotNull(port, nameof(port));
            Guard.NotNull(index, nameof(index));

            return IncomingTraces<IPhysicalPortRealization>(port, index)
                .Select(realization => realization.SourceElement)
                .OfType<IPhysicalPort>();
        }

        /// <summary>
        /// The traces of one kind that leave an element.
        /// </summary>
        /// <typeparam name="TTrace">the kind of trace</typeparam>
        /// <param name="element">the element</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the traces</returns>
        private static IEnumerable<TTrace> OutgoingTraces<TTrace>(ITraceableElement element, IModelIndex index)
        {
            return element.QueryOutgoingTraces(index).OfType<TTrace>();
        }

        /// <summary>
        /// The traces of one kind that arrive at an element.
        /// </summary>
        /// <typeparam name="TTrace">the kind of trace</typeparam>
        /// <param name="element">the element</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the traces</returns>
        private static IEnumerable<TTrace> IncomingTraces<TTrace>(ITraceableElement element, IModelIndex index)
        {
            return element.QueryIncomingTraces(index).OfType<TTrace>();
        }

        /// <summary>
        /// The first of some components that is not an actor.
        /// </summary>
        /// <param name="components">the components, or <c>null</c> when there is no package that holds them</param>
        /// <returns>the component, or <c>null</c> when there is none</returns>
        private static IComponent? FirstThatIsNotAnActor(IEnumerable<IComponent>? components)
        {
            return components?.FirstOrDefault(component => !component.Actor);
        }

        /// <summary>
        /// The physical port at one end of a physical link: the end itself, or the port that a link end
        /// names.
        /// </summary>
        /// <param name="link">the physical link</param>
        /// <param name="position">the position of the end: 0 for the source, 1 for the target</param>
        /// <returns>the physical port, or <c>null</c> when the link has no such end or the end has no port</returns>
        private static IPhysicalPort? PortOfEnd(IPhysicalLink link, int position)
        {
            if (link.LinkEnds.Count <= position)
            {
                return null;
            }

            switch (link.LinkEnds[position])
            {
                case IPhysicalLinkEnd linkEnd:
                    return linkEnd.Port;
                case IPhysicalPort port:
                    return port;
                default:
                    return null;
            }
        }

        /// <summary>
        /// The type of a typed element. Stands in for the derived feature <c>TypedElement.type</c> of the
        /// package <c>capellacore</c>.
        /// </summary>
        /// <param name="element">the typed element</param>
        /// <returns>the type, or <c>null</c> when the element has none</returns>
        private static IType? TypeOf(ITypedElement element)
        {
            return element.AbstractType as IType;
        }

        /// <summary>
        /// The elements that have a type. Stands in for the derived feature <c>Type.typedElements</c> of the
        /// package <c>capellacore</c>.
        /// </summary>
        /// <param name="type">the type</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the typed elements</returns>
        private static IEnumerable<ITypedElement> TypedElementsOf(IType type, IModelIndex index)
        {
            return type.QueryAbstractTypedElements(index).OfType<ITypedElement>();
        }

        /// <summary>
        /// The port that a component port allocation allocates: its target, or the port of that target when
        /// it is an allocation end. Stands in for the derived feature
        /// <c>ComponentPortAllocation.allocatedPort</c> of the package <c>fa</c>.
        /// </summary>
        /// <param name="allocation">the component port allocation</param>
        /// <returns>the port, or <c>null</c> when the target is neither</returns>
        private static IPort? AllocatedPortOf(IComponentPortAllocation allocation)
        {
            switch (allocation.TargetElement)
            {
                case IComponentPortAllocationEnd allocationEnd:
                    return allocationEnd.Port;
                case IPort port:
                    return port;
                default:
                    return null;
            }
        }
    }
}
