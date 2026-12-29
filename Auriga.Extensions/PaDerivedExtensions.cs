// ------------------------------------------------------------------------------------------------
// <copyright file="PaDerivedExtensions.cs" company="Starion Group S.A.">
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

    using Auriga.Core;
    using Auriga.Model.Cs;
    using Auriga.Model.Epbs;
    using Auriga.Model.Fa;
    using Auriga.Model.La;
    using Auriga.Model.Modellingcore;
    using Auriga.Model.Pa;
    using Auriga.Model.Pa.Deployment;

    /// <summary>
    /// Calculates the derived features of the package <c>pa</c>, the physical architecture, and of its
    /// package <c>deployment</c>. The generated properties for them are always empty, because Auriga holds a
    /// model as it is stored; these queries give what Capella shows for them.
    /// </summary>
    /// <remarks>
    /// There is one query for each derived feature, named <c>Query</c> and the name of the feature, on the
    /// interface that declares the feature. A feature with many values gives a sequence that is never
    /// <c>null</c>; a feature with one value gives <c>null</c> when there is none.
    /// </remarks>
    public static class PaDerivedExtensions
    {
        /// <summary>
        /// The realizations of a logical architecture by a physical architecture
        /// (<c>PhysicalArchitecture.allocatedLogicalArchitectureRealizations</c>): those that leave it.
        /// </summary>
        /// <param name="architecture">the physical architecture</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the realizations</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="architecture"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<ILogicalArchitectureRealization> QueryAllocatedLogicalArchitectureRealizations(this IPhysicalArchitecture architecture, IModelIndex index)
        {
            Guard.NotNull(architecture, nameof(architecture));
            Guard.NotNull(index, nameof(index));

            return architecture.QueryOutgoingTraces(index).OfType<ILogicalArchitectureRealization>();
        }

        /// <summary>
        /// The logical architectures that a physical architecture realizes
        /// (<c>PhysicalArchitecture.allocatedLogicalArchitectures</c>): the targets of the architecture
        /// allocations that leave it.
        /// </summary>
        /// <param name="architecture">the physical architecture</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the logical architectures</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="architecture"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<ILogicalArchitecture> QueryAllocatedLogicalArchitectures(this IPhysicalArchitecture architecture, IModelIndex index)
        {
            Guard.NotNull(architecture, nameof(architecture));
            Guard.NotNull(index, nameof(index));

            return architecture.QueryTargetsOfOutgoingTraces<IArchitectureAllocation, ILogicalArchitecture>(index);
        }

        /// <summary>
        /// The product breakdown architectures that realize a physical architecture
        /// (<c>PhysicalArchitecture.allocatingEpbsArchitectures</c>): the sources of the architecture
        /// allocations that arrive at it.
        /// </summary>
        /// <param name="architecture">the physical architecture</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the product breakdown architectures</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="architecture"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IEPBSArchitecture> QueryAllocatingEpbsArchitectures(this IPhysicalArchitecture architecture, IModelIndex index)
        {
            Guard.NotNull(architecture, nameof(architecture));
            Guard.NotNull(index, nameof(index));

            return architecture.QuerySourcesOfIncomingTraces<IArchitectureAllocation, IEPBSArchitecture>(index);
        }

        /// <summary>
        /// The package of capability realizations of a physical architecture
        /// (<c>PhysicalArchitecture.containedCapabilityRealizationPkg</c>).
        /// </summary>
        /// <param name="architecture">the physical architecture</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the package, or <c>null</c> when there is none or it is not a package of capability realizations</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="architecture"/> or <paramref name="index"/> is <c>null</c></exception>
        public static ICapabilityRealizationPkg? QueryContainedCapabilityRealizationPkg(this IPhysicalArchitecture architecture, IModelIndex index)
        {
            Guard.NotNull(architecture, nameof(architecture));
            Guard.NotNull(index, nameof(index));

            return architecture.OwnedAbstractCapabilityPkg as ICapabilityRealizationPkg;
        }

        /// <summary>
        /// The package of physical functions of a physical architecture
        /// (<c>PhysicalArchitecture.containedPhysicalFunctionPkg</c>): its package of functions.
        /// </summary>
        /// <param name="architecture">the physical architecture</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the package, or <c>null</c> when there is none or it is not a package of physical functions</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="architecture"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IPhysicalFunctionPkg? QueryContainedPhysicalFunctionPkg(this IPhysicalArchitecture architecture, IModelIndex index)
        {
            Guard.NotNull(architecture, nameof(architecture));
            Guard.NotNull(index, nameof(index));

            return architecture.OwnedFunctionPkg as IPhysicalFunctionPkg;
        }

        /// <summary>
        /// The physical functions that are allocated to a physical component
        /// (<c>PhysicalComponent.allocatedPhysicalFunctions</c>): the targets of the functional allocations
        /// that leave it.
        /// </summary>
        /// <param name="component">the physical component</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the physical functions</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="component"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IPhysicalFunction> QueryAllocatedPhysicalFunctions(this IPhysicalComponent component, IModelIndex index)
        {
            Guard.NotNull(component, nameof(component));
            Guard.NotNull(index, nameof(index));

            return component.QueryTargetsOfOutgoingTraces<IComponentFunctionalAllocation, IPhysicalFunction>(index);
        }

        /// <summary>
        /// The physical components that are deployed on a physical component
        /// (<c>PhysicalComponent.deployedPhysicalComponents</c>): for each part that has the component as its
        /// type, what the deployment links to that part deploy. A deployed part counts as its type.
        /// </summary>
        /// <param name="component">the physical component</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the deployed components, once for each deployment link</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="component"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IPhysicalComponent> QueryDeployedPhysicalComponents(this IPhysicalComponent component, IModelIndex index)
        {
            Guard.NotNull(component, nameof(component));
            Guard.NotNull(index, nameof(index));

            return QueryRepresentingParts(component, index)
                .SelectMany(part => index.QueryReferencers<IAbstractDeploymentLink>(part, nameof(IAbstractDeploymentLink.Location)))
                .Select(link => QueryComponentOf(link.DeployedElement))
                .OfType<IPhysicalComponent>();
        }

        /// <summary>
        /// The physical components that a physical component is deployed on
        /// (<c>PhysicalComponent.deployingPhysicalComponents</c>): for each part that has the component as its
        /// type, where the deployment links of that part deploy it. A part it is deployed on counts as its
        /// type.
        /// </summary>
        /// <param name="component">the physical component</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the components it is deployed on, once for each deployment link</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="component"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IPhysicalComponent> QueryDeployingPhysicalComponents(this IPhysicalComponent component, IModelIndex index)
        {
            Guard.NotNull(component, nameof(component));
            Guard.NotNull(index, nameof(index));

            return QueryRepresentingParts(component, index)
                .SelectMany(part => index.QueryReferencers<IAbstractDeploymentLink>(part, nameof(IAbstractDeploymentLink.DeployedElement)))
                .Select(link => QueryComponentOf(link.Location))
                .OfType<IPhysicalComponent>();
        }

        /// <summary>
        /// The realizations of a logical interface by a physical component
        /// (<c>PhysicalComponent.logicalInterfaceRealizations</c>): those that leave it.
        /// </summary>
        /// <param name="component">the physical component</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the realizations</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="component"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<ILogicalInterfaceRealization> QueryLogicalInterfaceRealizations(this IPhysicalComponent component, IModelIndex index)
        {
            Guard.NotNull(component, nameof(component));
            Guard.NotNull(index, nameof(index));

            return component.QueryOutgoingTraces(index).OfType<ILogicalInterfaceRealization>();
        }

        /// <summary>
        /// The logical components that a physical component realizes
        /// (<c>PhysicalComponent.realizedLogicalComponents</c>): the targets of the component realizations
        /// that leave it.
        /// </summary>
        /// <param name="component">the physical component</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the logical components</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="component"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<ILogicalComponent> QueryRealizedLogicalComponents(this IPhysicalComponent component, IModelIndex index)
        {
            Guard.NotNull(component, nameof(component));
            Guard.NotNull(index, nameof(index));

            return component.QueryTargetsOfOutgoingTraces<IComponentRealization, ILogicalComponent>(index);
        }

        /// <summary>
        /// The physical components a physical component is made of
        /// (<c>PhysicalComponent.subPhysicalComponents</c>): the types of its parts.
        /// </summary>
        /// <remarks>
        /// As in Capella, a part whose type is a physical node is left out: only a type that is exactly a
        /// physical component counts.
        /// </remarks>
        /// <param name="component">the physical component</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the physical components, once for each part</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="component"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IPhysicalComponent> QuerySubPhysicalComponents(this IPhysicalComponent component, IModelIndex index)
        {
            Guard.NotNull(component, nameof(component));
            Guard.NotNull(index, nameof(index));

            return component.OwnedFeatures.OfType<IPart>().Select(part => part.AbstractType).OfType<IPhysicalComponent>().Where(type => type is not IPhysicalNode);
        }

        /// <summary>
        /// The physical components that a physical function is allocated to
        /// (<c>PhysicalFunction.allocatingPhysicalComponents</c>): the sources of the functional allocations
        /// that arrive at it.
        /// </summary>
        /// <param name="function">the physical function</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the physical components</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="function"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IPhysicalComponent> QueryAllocatingPhysicalComponents(this IPhysicalFunction function, IModelIndex index)
        {
            Guard.NotNull(function, nameof(function));
            Guard.NotNull(index, nameof(index));

            return function.QuerySourcesOfIncomingTraces<IComponentFunctionalAllocation, IPhysicalComponent>(index);
        }

        /// <summary>
        /// The physical functions one level below a physical function
        /// (<c>PhysicalFunction.childrenPhysicalFunctions</c>): those it owns, then those in the packages it
        /// owns, however deep the packages are nested.
        /// </summary>
        /// <param name="function">the physical function</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the physical functions</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="function"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IPhysicalFunction> QueryChildrenPhysicalFunctions(this IPhysicalFunction function, IModelIndex index)
        {
            Guard.NotNull(function, nameof(function));
            Guard.NotNull(index, nameof(index));

            return function.QueryContainedPhysicalFunctions(index).Concat(function.OwnedPhysicalFunctionPkgs.SelectMany(QueryFunctionsOfPackage));
        }

        /// <summary>
        /// The physical functions that a physical function owns
        /// (<c>PhysicalFunction.containedPhysicalFunctions</c>).
        /// </summary>
        /// <param name="function">the physical function</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the physical functions</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="function"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IPhysicalFunction> QueryContainedPhysicalFunctions(this IPhysicalFunction function, IModelIndex index)
        {
            Guard.NotNull(function, nameof(function));
            Guard.NotNull(index, nameof(index));

            return function.OwnedFunctions.OfType<IPhysicalFunction>();
        }

        /// <summary>
        /// The logical functions that a physical function realizes
        /// (<c>PhysicalFunction.realizedLogicalFunctions</c>): the targets of the function realizations that
        /// leave it.
        /// </summary>
        /// <param name="function">the physical function</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the logical functions</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="function"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<ILogicalFunction> QueryRealizedLogicalFunctions(this IPhysicalFunction function, IModelIndex index)
        {
            Guard.NotNull(function, nameof(function));
            Guard.NotNull(index, nameof(index));

            return function.QueryTargetsOfOutgoingTraces<IFunctionRealization, ILogicalFunction>(index);
        }

        /// <summary>
        /// The physical nodes a physical node is made of (<c>PhysicalNode.subPhysicalNodes</c>): the types of
        /// its parts that are physical nodes.
        /// </summary>
        /// <param name="node">the physical node</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the physical nodes, once for each part</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="node"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IPhysicalNode> QuerySubPhysicalNodes(this IPhysicalNode node, IModelIndex index)
        {
            Guard.NotNull(node, nameof(node));
            Guard.NotNull(index, nameof(index));

            return node.OwnedFeatures.OfType<IPart>().Select(part => part.AbstractType).OfType<IPhysicalNode>();
        }

        /// <summary>
        /// The port instances of a component instance (<c>ComponentInstance.portInstances</c>): those among
        /// the physical instances it owns.
        /// </summary>
        /// <param name="instance">the component instance</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the port instances</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="instance"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IPortInstance> QueryPortInstances(this IComponentInstance instance, IModelIndex index)
        {
            Guard.NotNull(instance, nameof(instance));
            Guard.NotNull(index, nameof(index));

            return instance.OwnedAbstractPhysicalInstances.OfType<IPortInstance>();
        }

        /// <summary>
        /// The component instance a port instance belongs to (<c>PortInstance.component</c>): its container.
        /// </summary>
        /// <param name="port">the port instance</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the component instance, or <c>null</c> when the container is not one</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="port"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IComponentInstance? QueryComponent(this IPortInstance port, IModelIndex index)
        {
            Guard.NotNull(port, nameof(port));
            Guard.NotNull(index, nameof(index));

            return port.Container as IComponentInstance;
        }

        /// <summary>
        /// The parts that have a component as their type.
        /// </summary>
        /// <param name="component">the component</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the parts</returns>
        private static IEnumerable<IPart> QueryRepresentingParts(IPhysicalComponent component, IModelIndex index)
        {
            return index.QueryReferencers<IPart>(component, nameof(IPart.AbstractType));
        }

        /// <summary>
        /// The physical component at an end of a deployment link: the end itself, or the type of the part
        /// that is at the end.
        /// </summary>
        /// <param name="end">the element at the end of the link</param>
        /// <returns>the physical component, or <c>null</c> when the end is neither one nor a part of one</returns>
        private static IPhysicalComponent? QueryComponentOf(IAurigaElement? end)
        {
            return end switch
            {
                IPhysicalComponent component => component,
                IPart part => part.AbstractType as IPhysicalComponent,
                _ => null,
            };
        }

        /// <summary>
        /// The physical functions of a package and of the packages in it, however deep these are nested: first
        /// those of the package itself.
        /// </summary>
        /// <param name="package">the package of physical functions</param>
        /// <returns>the physical functions</returns>
        private static IEnumerable<IPhysicalFunction> QueryFunctionsOfPackage(IPhysicalFunctionPkg package)
        {
            return package.OwnedPhysicalFunctions.Concat(package.OwnedPhysicalFunctionPkgs.SelectMany(QueryFunctionsOfPackage));
        }
    }
}
