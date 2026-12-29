// ------------------------------------------------------------------------------------------------
// <copyright file="LaDerivedExtensions.cs" company="Starion Group S.A.">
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

    using Auriga.Model.Capellacommon;
    using Auriga.Model.Cs;
    using Auriga.Model.Ctx;
    using Auriga.Model.Fa;
    using Auriga.Model.Interaction;
    using Auriga.Model.La;
    using Auriga.Model.Modellingcore;
    using Auriga.Model.Pa;

    /// <summary>
    /// Calculates the derived features of the package <c>la</c>, the logical architecture. The generated
    /// properties for them are always empty, because Auriga holds a model as it is stored; these queries give
    /// what Capella shows for them.
    /// </summary>
    /// <remarks>
    /// There is one query for each derived feature, named <c>Query</c> and the name of the feature, on the
    /// interface that declares the feature. A feature with many values gives a sequence that is never
    /// <c>null</c>; a feature with one value gives <c>null</c> when there is none.
    /// </remarks>
    public static class LaDerivedExtensions
    {
        /// <summary>
        /// The components that take part in a capability realization
        /// (<c>CapabilityRealization.involvedComponents</c>): the elements that the involvements it owns
        /// involve.
        /// </summary>
        /// <param name="realization">the capability realization</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the involved elements</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="realization"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<ICapabilityRealizationInvolvedElement> QueryInvolvedComponents(this ICapabilityRealization realization, IModelIndex index)
        {
            Guard.NotNull(realization, nameof(realization));
            Guard.NotNull(index, nameof(index));

            return realization.OwnedCapabilityRealizationInvolvements.Select(involvement => involvement.Involved).OfType<ICapabilityRealizationInvolvedElement>();
        }

        /// <summary>
        /// The capabilities of the system analysis that a capability realization realizes
        /// (<c>CapabilityRealization.realizedCapabilities</c>): the targets of the capability realizations
        /// that leave it.
        /// </summary>
        /// <param name="realization">the capability realization</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the capabilities</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="realization"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<ICapability> QueryRealizedCapabilities(this ICapabilityRealization realization, IModelIndex index)
        {
            Guard.NotNull(realization, nameof(realization));
            Guard.NotNull(index, nameof(index));

            return realization.QueryTargetsOfOutgoingTraces<IAbstractCapabilityRealization, ICapability>(index);
        }

        /// <summary>
        /// The capability realizations of an earlier architecture that a capability realization realizes
        /// (<c>CapabilityRealization.realizedCapabilityRealizations</c>): the targets of the capability
        /// realizations that leave it.
        /// </summary>
        /// <param name="realization">the capability realization</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the realized capability realizations</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="realization"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<ICapabilityRealization> QueryRealizedCapabilityRealizations(this ICapabilityRealization realization, IModelIndex index)
        {
            Guard.NotNull(realization, nameof(realization));
            Guard.NotNull(index, nameof(index));

            return realization.QueryTargetsOfOutgoingTraces<IAbstractCapabilityRealization, ICapabilityRealization>(index);
        }

        /// <summary>
        /// The capability realizations of a later architecture that realize a capability realization
        /// (<c>CapabilityRealization.realizingCapabilityRealizations</c>): the sources of the capability
        /// realizations that arrive at it.
        /// </summary>
        /// <param name="realization">the capability realization</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the realizing capability realizations</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="realization"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<ICapabilityRealization> QueryRealizingCapabilityRealizations(this ICapabilityRealization realization, IModelIndex index)
        {
            Guard.NotNull(realization, nameof(realization));
            Guard.NotNull(index, nameof(index));

            return realization.QuerySourcesOfIncomingTraces<IAbstractCapabilityRealization, ICapabilityRealization>(index);
        }

        /// <summary>
        /// The system analyses that a logical architecture realizes
        /// (<c>LogicalArchitecture.allocatedSystemAnalyses</c>): the targets of the architecture allocations
        /// that leave it.
        /// </summary>
        /// <param name="architecture">the logical architecture</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the system analyses</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="architecture"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<ISystemAnalysis> QueryAllocatedSystemAnalyses(this ILogicalArchitecture architecture, IModelIndex index)
        {
            Guard.NotNull(architecture, nameof(architecture));
            Guard.NotNull(index, nameof(index));

            return architecture.QueryTargetsOfOutgoingTraces<IArchitectureAllocation, ISystemAnalysis>(index);
        }

        /// <summary>
        /// The realizations of a system analysis by a logical architecture
        /// (<c>LogicalArchitecture.allocatedSystemAnalysisRealizations</c>): those that leave it.
        /// </summary>
        /// <param name="architecture">the logical architecture</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the realizations</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="architecture"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<ISystemAnalysisRealization> QueryAllocatedSystemAnalysisRealizations(this ILogicalArchitecture architecture, IModelIndex index)
        {
            Guard.NotNull(architecture, nameof(architecture));
            Guard.NotNull(index, nameof(index));

            return architecture.QueryOutgoingTraces(index).OfType<ISystemAnalysisRealization>();
        }

        /// <summary>
        /// The physical architectures that realize a logical architecture
        /// (<c>LogicalArchitecture.allocatingPhysicalArchitectures</c>): the sources of the architecture
        /// allocations that arrive at it.
        /// </summary>
        /// <param name="architecture">the logical architecture</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the physical architectures</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="architecture"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IPhysicalArchitecture> QueryAllocatingPhysicalArchitectures(this ILogicalArchitecture architecture, IModelIndex index)
        {
            Guard.NotNull(architecture, nameof(architecture));
            Guard.NotNull(index, nameof(index));

            return architecture.QuerySourcesOfIncomingTraces<IArchitectureAllocation, IPhysicalArchitecture>(index);
        }

        /// <summary>
        /// The package of capability realizations of a logical architecture
        /// (<c>LogicalArchitecture.containedCapabilityRealizationPkg</c>).
        /// </summary>
        /// <param name="architecture">the logical architecture</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the package, or <c>null</c> when there is none or it is not a package of capability realizations</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="architecture"/> or <paramref name="index"/> is <c>null</c></exception>
        public static ICapabilityRealizationPkg? QueryContainedCapabilityRealizationPkg(this ILogicalArchitecture architecture, IModelIndex index)
        {
            Guard.NotNull(architecture, nameof(architecture));
            Guard.NotNull(index, nameof(index));

            return architecture.OwnedAbstractCapabilityPkg as ICapabilityRealizationPkg;
        }

        /// <summary>
        /// The package of logical functions of a logical architecture
        /// (<c>LogicalArchitecture.containedLogicalFunctionPkg</c>): its package of functions.
        /// </summary>
        /// <param name="architecture">the logical architecture</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the package, or <c>null</c> when there is none or it is not a package of logical functions</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="architecture"/> or <paramref name="index"/> is <c>null</c></exception>
        public static ILogicalFunctionPkg? QueryContainedLogicalFunctionPkg(this ILogicalArchitecture architecture, IModelIndex index)
        {
            Guard.NotNull(architecture, nameof(architecture));
            Guard.NotNull(index, nameof(index));

            return architecture.OwnedFunctionPkg as ILogicalFunctionPkg;
        }

        /// <summary>
        /// The logical functions that are allocated to a logical component
        /// (<c>LogicalComponent.allocatedLogicalFunctions</c>): the targets of the functional allocations that
        /// leave it.
        /// </summary>
        /// <param name="component">the logical component</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the logical functions</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="component"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<ILogicalFunction> QueryAllocatedLogicalFunctions(this ILogicalComponent component, IModelIndex index)
        {
            Guard.NotNull(component, nameof(component));
            Guard.NotNull(index, nameof(index));

            return component.QueryTargetsOfOutgoingTraces<IComponentFunctionalAllocation, ILogicalFunction>(index);
        }

        /// <summary>
        /// The system components that a logical component realizes
        /// (<c>LogicalComponent.realizedSystemComponents</c>): the targets of the component realizations that
        /// leave it.
        /// </summary>
        /// <param name="component">the logical component</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the system components</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="component"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<ISystemComponent> QueryRealizedSystemComponents(this ILogicalComponent component, IModelIndex index)
        {
            Guard.NotNull(component, nameof(component));
            Guard.NotNull(index, nameof(index));

            return component.QueryTargetsOfOutgoingTraces<IComponentRealization, ISystemComponent>(index);
        }

        /// <summary>
        /// The physical components that realize a logical component
        /// (<c>LogicalComponent.realizingPhysicalComponents</c>): the sources of the component realizations
        /// that arrive at it.
        /// </summary>
        /// <param name="component">the logical component</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the physical components</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="component"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IPhysicalComponent> QueryRealizingPhysicalComponents(this ILogicalComponent component, IModelIndex index)
        {
            Guard.NotNull(component, nameof(component));
            Guard.NotNull(index, nameof(index));

            return component.QuerySourcesOfIncomingTraces<IComponentRealization, IPhysicalComponent>(index);
        }

        /// <summary>
        /// The logical components a logical component is made of (<c>LogicalComponent.subLogicalComponents</c>):
        /// the types of its parts.
        /// </summary>
        /// <param name="component">the logical component</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the logical components, once for each part</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="component"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<ILogicalComponent> QuerySubLogicalComponents(this ILogicalComponent component, IModelIndex index)
        {
            Guard.NotNull(component, nameof(component));
            Guard.NotNull(index, nameof(index));

            return component.OwnedFeatures.OfType<IPart>().Select(part => part.AbstractType).OfType<ILogicalComponent>();
        }

        /// <summary>
        /// The logical components that a logical function is allocated to
        /// (<c>LogicalFunction.allocatingLogicalComponents</c>): the sources of the functional allocations
        /// that arrive at it.
        /// </summary>
        /// <param name="function">the logical function</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the logical components</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="function"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<ILogicalComponent> QueryAllocatingLogicalComponents(this ILogicalFunction function, IModelIndex index)
        {
            Guard.NotNull(function, nameof(function));
            Guard.NotNull(index, nameof(index));

            return function.QuerySourcesOfIncomingTraces<IComponentFunctionalAllocation, ILogicalComponent>(index);
        }

        /// <summary>
        /// The logical functions one level below a logical function
        /// (<c>LogicalFunction.childrenLogicalFunctions</c>): those it owns, then those in the packages it
        /// owns, however deep the packages are nested.
        /// </summary>
        /// <param name="function">the logical function</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the logical functions</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="function"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<ILogicalFunction> QueryChildrenLogicalFunctions(this ILogicalFunction function, IModelIndex index)
        {
            Guard.NotNull(function, nameof(function));
            Guard.NotNull(index, nameof(index));

            return function.QueryContainedLogicalFunctions(index).Concat(function.OwnedLogicalFunctionPkgs.SelectMany(QueryFunctionsOfPackage));
        }

        /// <summary>
        /// The logical functions that a logical function owns
        /// (<c>LogicalFunction.containedLogicalFunctions</c>).
        /// </summary>
        /// <param name="function">the logical function</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the logical functions</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="function"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<ILogicalFunction> QueryContainedLogicalFunctions(this ILogicalFunction function, IModelIndex index)
        {
            Guard.NotNull(function, nameof(function));
            Guard.NotNull(index, nameof(index));

            return function.OwnedFunctions.OfType<ILogicalFunction>();
        }

        /// <summary>
        /// The system functions that a logical function realizes
        /// (<c>LogicalFunction.realizedSystemFunctions</c>): the targets of the function realizations that
        /// leave it.
        /// </summary>
        /// <param name="function">the logical function</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the system functions</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="function"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<ISystemFunction> QueryRealizedSystemFunctions(this ILogicalFunction function, IModelIndex index)
        {
            Guard.NotNull(function, nameof(function));
            Guard.NotNull(index, nameof(index));

            return function.QueryTargetsOfOutgoingTraces<IFunctionRealization, ISystemFunction>(index);
        }

        /// <summary>
        /// The physical functions that realize a logical function
        /// (<c>LogicalFunction.realizingPhysicalFunctions</c>): the sources of the function realizations that
        /// arrive at it.
        /// </summary>
        /// <param name="function">the logical function</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the physical functions</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="function"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IPhysicalFunction> QueryRealizingPhysicalFunctions(this ILogicalFunction function, IModelIndex index)
        {
            Guard.NotNull(function, nameof(function));
            Guard.NotNull(index, nameof(index));

            return function.QuerySourcesOfIncomingTraces<IFunctionRealization, IPhysicalFunction>(index);
        }

        /// <summary>
        /// The logical functions of a package and of the packages in it, however deep these are nested: first
        /// those of the package itself.
        /// </summary>
        /// <param name="package">the package of logical functions</param>
        /// <returns>the logical functions</returns>
        private static IEnumerable<ILogicalFunction> QueryFunctionsOfPackage(ILogicalFunctionPkg package)
        {
            return package.OwnedLogicalFunctions.Concat(package.OwnedLogicalFunctionPkgs.SelectMany(QueryFunctionsOfPackage));
        }
    }
}
