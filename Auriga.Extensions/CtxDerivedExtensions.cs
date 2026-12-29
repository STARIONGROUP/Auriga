// ------------------------------------------------------------------------------------------------
// <copyright file="CtxDerivedExtensions.cs" company="Starion Group S.A.">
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

    using Auriga.Model.Cs;
    using Auriga.Model.Ctx;
    using Auriga.Model.Fa;
    using Auriga.Model.Interaction;
    using Auriga.Model.La;
    using Auriga.Model.Modellingcore;
    using Auriga.Model.Oa;

    /// <summary>
    /// Calculates the derived features of the package <c>ctx</c>, the system analysis. The generated
    /// properties for them are always empty, because Auriga holds a model as it is stored; these queries give
    /// what Capella shows for them.
    /// </summary>
    /// <remarks>
    /// There is one query for each derived feature, named <c>Query</c> and the name of the feature, on the
    /// interface that declares the feature. A feature with many values gives a sequence that is never
    /// <c>null</c>; a feature with one value gives <c>null</c> when there is none.
    /// </remarks>
    public static class CtxDerivedExtensions
    {
        /// <summary>
        /// The system components that take part in a capability (<c>Capability.involvedSystemComponents</c>):
        /// the components of the involvements it owns.
        /// </summary>
        /// <param name="capability">the capability</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the system components</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="capability"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<ISystemComponent> QueryInvolvedSystemComponents(this ICapability capability, IModelIndex index)
        {
            Guard.NotNull(capability, nameof(capability));
            Guard.NotNull(index, nameof(index));

            return capability.OwnedCapabilityInvolvements.Select(involvement => involvement.QuerySystemComponent(index)).OfType<ISystemComponent>();
        }

        /// <summary>
        /// The missions that exploit a capability (<c>Capability.purposeMissions</c>): the missions of its
        /// exploitations.
        /// </summary>
        /// <param name="capability">the capability</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the missions</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="capability"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IMission> QueryPurposeMissions(this ICapability capability, IModelIndex index)
        {
            Guard.NotNull(capability, nameof(capability));
            Guard.NotNull(index, nameof(index));

            return capability.QueryPurposes(index).Select(exploitation => exploitation.QueryMission(index)).OfType<IMission>();
        }

        /// <summary>
        /// The exploitations of a capability (<c>Capability.purposes</c>): those that name it as the
        /// capability they exploit.
        /// </summary>
        /// <param name="capability">the capability</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the exploitations</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="capability"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<ICapabilityExploitation> QueryPurposes(this ICapability capability, IModelIndex index)
        {
            Guard.NotNull(capability, nameof(capability));
            Guard.NotNull(index, nameof(index));

            return index.QueryReferencers<ICapabilityExploitation>(capability, nameof(ICapabilityExploitation.Capability));
        }

        /// <summary>
        /// The operational capabilities that a capability realizes
        /// (<c>Capability.realizedOperationalCapabilities</c>): the targets of the capability realizations
        /// that leave it.
        /// </summary>
        /// <param name="capability">the capability</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the operational capabilities</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="capability"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IOperationalCapability> QueryRealizedOperationalCapabilities(this ICapability capability, IModelIndex index)
        {
            Guard.NotNull(capability, nameof(capability));
            Guard.NotNull(index, nameof(index));

            return capability.QueryTargetsOfOutgoingTraces<IAbstractCapabilityRealization, IOperationalCapability>(index);
        }

        /// <summary>
        /// The capability realizations of the later architectures that realize a capability
        /// (<c>Capability.realizingCapabilityRealizations</c>): the sources of the capability realizations
        /// that arrive at it.
        /// </summary>
        /// <param name="capability">the capability</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the capability realizations</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="capability"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<ICapabilityRealization> QueryRealizingCapabilityRealizations(this ICapability capability, IModelIndex index)
        {
            Guard.NotNull(capability, nameof(capability));
            Guard.NotNull(index, nameof(index));

            return capability.QuerySourcesOfIncomingTraces<IAbstractCapabilityRealization, ICapabilityRealization>(index);
        }

        /// <summary>
        /// The mission that exploits a capability through an exploitation
        /// (<c>CapabilityExploitation.mission</c>): the container of the exploitation.
        /// </summary>
        /// <param name="exploitation">the exploitation</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the mission, or <c>null</c> when the container is not a mission</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="exploitation"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IMission? QueryMission(this ICapabilityExploitation exploitation, IModelIndex index)
        {
            Guard.NotNull(exploitation, nameof(exploitation));
            Guard.NotNull(index, nameof(index));

            return exploitation.Container as IMission;
        }

        /// <summary>
        /// The capability an involvement belongs to (<c>CapabilityInvolvement.capability</c>): its container.
        /// </summary>
        /// <param name="involvement">the involvement</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the capability, or <c>null</c> when the container is not a capability</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="involvement"/> or <paramref name="index"/> is <c>null</c></exception>
        public static ICapability? QueryCapability(this ICapabilityInvolvement involvement, IModelIndex index)
        {
            Guard.NotNull(involvement, nameof(involvement));
            Guard.NotNull(index, nameof(index));

            return involvement.Container as ICapability;
        }

        /// <summary>
        /// The system component that an involvement involves (<c>CapabilityInvolvement.systemComponent</c>).
        /// </summary>
        /// <param name="involvement">the involvement</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the system component, or <c>null</c> when the involved element is not one</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="involvement"/> or <paramref name="index"/> is <c>null</c></exception>
        public static ISystemComponent? QuerySystemComponent(this ICapabilityInvolvement involvement, IModelIndex index)
        {
            Guard.NotNull(involvement, nameof(involvement));
            Guard.NotNull(index, nameof(index));

            return involvement.Involved as ISystemComponent;
        }

        /// <summary>
        /// The capabilities that a mission exploits (<c>Mission.exploitedCapabilities</c>): the capabilities
        /// of the exploitations it owns.
        /// </summary>
        /// <param name="mission">the mission</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the capabilities</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="mission"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<ICapability> QueryExploitedCapabilities(this IMission mission, IModelIndex index)
        {
            Guard.NotNull(mission, nameof(mission));
            Guard.NotNull(index, nameof(index));

            return mission.OwnedCapabilityExploitations.Select(exploitation => exploitation.Capability).OfType<ICapability>();
        }

        /// <summary>
        /// The system components that take part in a mission (<c>Mission.involvedSystemComponents</c>): the
        /// components of the involvements it owns.
        /// </summary>
        /// <param name="mission">the mission</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the system components</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="mission"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<ISystemComponent> QueryInvolvedSystemComponents(this IMission mission, IModelIndex index)
        {
            Guard.NotNull(mission, nameof(mission));
            Guard.NotNull(index, nameof(index));

            return mission.OwnedMissionInvolvements.Select(involvement => involvement.QuerySystemComponent(index)).OfType<ISystemComponent>();
        }

        /// <summary>
        /// The mission an involvement belongs to (<c>MissionInvolvement.mission</c>): its container.
        /// </summary>
        /// <param name="involvement">the involvement</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the mission, or <c>null</c> when the container is not a mission</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="involvement"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IMission? QueryMission(this IMissionInvolvement involvement, IModelIndex index)
        {
            Guard.NotNull(involvement, nameof(involvement));
            Guard.NotNull(index, nameof(index));

            return involvement.Container as IMission;
        }

        /// <summary>
        /// The system component that an involvement involves (<c>MissionInvolvement.systemComponent</c>).
        /// </summary>
        /// <param name="involvement">the involvement</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the system component, or <c>null</c> when the involved element is not one</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="involvement"/> or <paramref name="index"/> is <c>null</c></exception>
        public static ISystemComponent? QuerySystemComponent(this IMissionInvolvement involvement, IModelIndex index)
        {
            Guard.NotNull(involvement, nameof(involvement));
            Guard.NotNull(index, nameof(index));

            return involvement.Involved as ISystemComponent;
        }

        /// <summary>
        /// The operational analyses that a system analysis realizes
        /// (<c>SystemAnalysis.allocatedOperationalAnalyses</c>): the targets of the architecture allocations
        /// that leave it.
        /// </summary>
        /// <param name="analysis">the system analysis</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the operational analyses</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="analysis"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IOperationalAnalysis> QueryAllocatedOperationalAnalyses(this ISystemAnalysis analysis, IModelIndex index)
        {
            Guard.NotNull(analysis, nameof(analysis));
            Guard.NotNull(index, nameof(index));

            return analysis.QueryTargetsOfOutgoingTraces<IArchitectureAllocation, IOperationalAnalysis>(index);
        }

        /// <summary>
        /// The realizations of an operational analysis by a system analysis
        /// (<c>SystemAnalysis.allocatedOperationalAnalysisRealizations</c>): those that leave it.
        /// </summary>
        /// <param name="analysis">the system analysis</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the realizations</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="analysis"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IOperationalAnalysisRealization> QueryAllocatedOperationalAnalysisRealizations(this ISystemAnalysis analysis, IModelIndex index)
        {
            Guard.NotNull(analysis, nameof(analysis));
            Guard.NotNull(index, nameof(index));

            return analysis.QueryOutgoingTraces(index).OfType<IOperationalAnalysisRealization>();
        }

        /// <summary>
        /// The logical architectures that realize a system analysis
        /// (<c>SystemAnalysis.allocatingLogicalArchitectures</c>): the sources of the architecture allocations
        /// that arrive at it.
        /// </summary>
        /// <param name="analysis">the system analysis</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the logical architectures</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="analysis"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<ILogicalArchitecture> QueryAllocatingLogicalArchitectures(this ISystemAnalysis analysis, IModelIndex index)
        {
            Guard.NotNull(analysis, nameof(analysis));
            Guard.NotNull(index, nameof(index));

            return analysis.QuerySourcesOfIncomingTraces<IArchitectureAllocation, ILogicalArchitecture>(index);
        }

        /// <summary>
        /// The package of capabilities of a system analysis (<c>SystemAnalysis.containedCapabilityPkg</c>).
        /// </summary>
        /// <param name="analysis">the system analysis</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the package, or <c>null</c> when there is none or it is not a package of capabilities of the system analysis</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="analysis"/> or <paramref name="index"/> is <c>null</c></exception>
        public static ICapabilityPkg? QueryContainedCapabilityPkg(this ISystemAnalysis analysis, IModelIndex index)
        {
            Guard.NotNull(analysis, nameof(analysis));
            Guard.NotNull(index, nameof(index));

            return analysis.OwnedAbstractCapabilityPkg as ICapabilityPkg;
        }

        /// <summary>
        /// The package of system functions of a system analysis
        /// (<c>SystemAnalysis.containedSystemFunctionPkg</c>): its package of functions.
        /// </summary>
        /// <param name="analysis">the system analysis</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the package, or <c>null</c> when there is none or it is not a package of system functions</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="analysis"/> or <paramref name="index"/> is <c>null</c></exception>
        public static ISystemFunctionPkg? QueryContainedSystemFunctionPkg(this ISystemAnalysis analysis, IModelIndex index)
        {
            Guard.NotNull(analysis, nameof(analysis));
            Guard.NotNull(index, nameof(index));

            return analysis.OwnedFunctionPkg as ISystemFunctionPkg;
        }

        /// <summary>
        /// The system functions that are allocated to a system component
        /// (<c>SystemComponent.allocatedSystemFunctions</c>): the targets of the functional allocations that
        /// leave it.
        /// </summary>
        /// <param name="component">the system component</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the system functions</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="component"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<ISystemFunction> QueryAllocatedSystemFunctions(this ISystemComponent component, IModelIndex index)
        {
            Guard.NotNull(component, nameof(component));
            Guard.NotNull(index, nameof(index));

            return component.QueryTargetsOfOutgoingTraces<IComponentFunctionalAllocation, ISystemFunction>(index);
        }

        /// <summary>
        /// The involvements of a system component in a capability
        /// (<c>SystemComponent.capabilityInvolvements</c>): those that involve it.
        /// </summary>
        /// <param name="component">the system component</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the involvements</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="component"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<ICapabilityInvolvement> QueryCapabilityInvolvements(this ISystemComponent component, IModelIndex index)
        {
            Guard.NotNull(component, nameof(component));
            Guard.NotNull(index, nameof(index));

            return index.QueryReferencers<ICapabilityInvolvement>(component, nameof(ICapabilityInvolvement.Involved));
        }

        /// <summary>
        /// The capabilities a system component takes part in (<c>SystemComponent.involvingCapabilities</c>):
        /// the capabilities that own an involvement of it.
        /// </summary>
        /// <param name="component">the system component</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the capabilities</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="component"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<ICapability> QueryInvolvingCapabilities(this ISystemComponent component, IModelIndex index)
        {
            Guard.NotNull(component, nameof(component));
            Guard.NotNull(index, nameof(index));

            return component.QueryCapabilityInvolvements(index).Select(involvement => involvement.QueryCapability(index)).OfType<ICapability>();
        }

        /// <summary>
        /// The missions a system component takes part in (<c>SystemComponent.involvingMissions</c>): the
        /// missions that own an involvement of it.
        /// </summary>
        /// <param name="component">the system component</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the missions</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="component"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IMission> QueryInvolvingMissions(this ISystemComponent component, IModelIndex index)
        {
            Guard.NotNull(component, nameof(component));
            Guard.NotNull(index, nameof(index));

            return component.QueryMissionInvolvements(index).Select(involvement => involvement.QueryMission(index)).OfType<IMission>();
        }

        /// <summary>
        /// The involvements of a system component in a mission (<c>SystemComponent.missionInvolvements</c>):
        /// those that involve it.
        /// </summary>
        /// <param name="component">the system component</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the involvements</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="component"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IMissionInvolvement> QueryMissionInvolvements(this ISystemComponent component, IModelIndex index)
        {
            Guard.NotNull(component, nameof(component));
            Guard.NotNull(index, nameof(index));

            return index.QueryReferencers<IMissionInvolvement>(component, nameof(IMissionInvolvement.Involved));
        }

        /// <summary>
        /// The entities that a system component realizes (<c>SystemComponent.realizedEntities</c>): the
        /// targets of the component realizations that leave it.
        /// </summary>
        /// <param name="component">the system component</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the entities</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="component"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IEntity> QueryRealizedEntities(this ISystemComponent component, IModelIndex index)
        {
            Guard.NotNull(component, nameof(component));
            Guard.NotNull(index, nameof(index));

            return component.QueryTargetsOfOutgoingTraces<IComponentRealization, IEntity>(index);
        }

        /// <summary>
        /// The logical components that realize a system component
        /// (<c>SystemComponent.realizingLogicalComponents</c>): the sources of the component realizations that
        /// arrive at it.
        /// </summary>
        /// <param name="component">the system component</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the logical components</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="component"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<ILogicalComponent> QueryRealizingLogicalComponents(this ISystemComponent component, IModelIndex index)
        {
            Guard.NotNull(component, nameof(component));
            Guard.NotNull(index, nameof(index));

            return component.QuerySourcesOfIncomingTraces<IComponentRealization, ILogicalComponent>(index);
        }

        /// <summary>
        /// The system components that a system function is allocated to
        /// (<c>SystemFunction.allocatingSystemComponents</c>): the sources of the functional allocations that
        /// arrive at it.
        /// </summary>
        /// <param name="function">the system function</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the system components</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="function"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<ISystemComponent> QueryAllocatingSystemComponents(this ISystemFunction function, IModelIndex index)
        {
            Guard.NotNull(function, nameof(function));
            Guard.NotNull(index, nameof(index));

            return function.QuerySourcesOfIncomingTraces<IComponentFunctionalAllocation, ISystemComponent>(index);
        }

        /// <summary>
        /// The system functions one level below a system function (<c>SystemFunction.childrenSystemFunctions</c>):
        /// those it owns, then those in the packages it owns, however deep the packages are nested.
        /// </summary>
        /// <param name="function">the system function</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the system functions</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="function"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<ISystemFunction> QueryChildrenSystemFunctions(this ISystemFunction function, IModelIndex index)
        {
            Guard.NotNull(function, nameof(function));
            Guard.NotNull(index, nameof(index));

            return function.QueryContainedSystemFunctions(index).Concat(function.OwnedSystemFunctionPkgs.SelectMany(QueryFunctionsOfPackage));
        }

        /// <summary>
        /// The system functions that a system function owns (<c>SystemFunction.containedSystemFunctions</c>).
        /// </summary>
        /// <param name="function">the system function</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the system functions</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="function"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<ISystemFunction> QueryContainedSystemFunctions(this ISystemFunction function, IModelIndex index)
        {
            Guard.NotNull(function, nameof(function));
            Guard.NotNull(index, nameof(index));

            return function.OwnedFunctions.OfType<ISystemFunction>();
        }

        /// <summary>
        /// The operational activities that a system function realizes
        /// (<c>SystemFunction.realizedOperationalActivities</c>): the targets of the function realizations
        /// that leave it.
        /// </summary>
        /// <param name="function">the system function</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the operational activities</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="function"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IOperationalActivity> QueryRealizedOperationalActivities(this ISystemFunction function, IModelIndex index)
        {
            Guard.NotNull(function, nameof(function));
            Guard.NotNull(index, nameof(index));

            return function.QueryTargetsOfOutgoingTraces<IFunctionRealization, IOperationalActivity>(index);
        }

        /// <summary>
        /// The logical functions that realize a system function
        /// (<c>SystemFunction.realizingLogicalFunctions</c>): the sources of the function realizations that
        /// arrive at it.
        /// </summary>
        /// <param name="function">the system function</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the logical functions</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="function"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<ILogicalFunction> QueryRealizingLogicalFunctions(this ISystemFunction function, IModelIndex index)
        {
            Guard.NotNull(function, nameof(function));
            Guard.NotNull(index, nameof(index));

            return function.QuerySourcesOfIncomingTraces<IFunctionRealization, ILogicalFunction>(index);
        }

        /// <summary>
        /// The system functions of a package and of the packages in it, however deep these are nested: first
        /// those of the package itself.
        /// </summary>
        /// <param name="package">the package of system functions</param>
        /// <returns>the system functions</returns>
        private static IEnumerable<ISystemFunction> QueryFunctionsOfPackage(ISystemFunctionPkg package)
        {
            return package.OwnedSystemFunctions.Concat(package.OwnedSystemFunctionPkgs.SelectMany(QueryFunctionsOfPackage));
        }
    }
}
