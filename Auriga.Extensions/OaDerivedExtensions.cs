// ------------------------------------------------------------------------------------------------
// <copyright file="OaDerivedExtensions.cs" company="Starion Group S.A.">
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
    using Auriga.Model.Modellingcore;
    using Auriga.Model.Oa;

    /// <summary>
    /// Calculates the derived features of the package <c>oa</c>, the operational analysis. The generated
    /// properties for them are always empty, because Auriga holds a model as it is stored; these queries give
    /// what Capella shows for them.
    /// </summary>
    /// <remarks>
    /// There is one query for each derived feature, named <c>Query</c> and the name of the feature, on the
    /// interface that declares the feature. A feature with many values gives a sequence that is never
    /// <c>null</c>; a feature with one value gives <c>null</c> when there is none.
    /// </remarks>
    public static class OaDerivedExtensions
    {
        /// <summary>
        /// The activity that an allocation gives to a role (<c>ActivityAllocation.activity</c>): the target of
        /// the allocation.
        /// </summary>
        /// <param name="allocation">the allocation</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the activity, or <c>null</c> when the target is not an operational activity</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="allocation"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IOperationalActivity? QueryActivity(this IActivityAllocation allocation, IModelIndex index)
        {
            Guard.NotNull(allocation, nameof(allocation));
            Guard.NotNull(index, nameof(index));

            return allocation.TargetElement as IOperationalActivity;
        }

        /// <summary>
        /// The role that an allocation gives an activity to (<c>ActivityAllocation.role</c>): the source of
        /// the allocation.
        /// </summary>
        /// <param name="allocation">the allocation</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the role, or <c>null</c> when the source is not a role</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="allocation"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IRole? QueryRole(this IActivityAllocation allocation, IModelIndex index)
        {
            Guard.NotNull(allocation, nameof(allocation));
            Guard.NotNull(index, nameof(index));

            return allocation.SourceElement as IRole;
        }

        /// <summary>
        /// The entity a communication mean starts at (<c>CommunicationMean.sourceEntity</c>).
        /// </summary>
        /// <param name="mean">the communication mean</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the entity, or <c>null</c> when the source is not an entity</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="mean"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEntity? QuerySourceEntity(this ICommunicationMean mean, IModelIndex index)
        {
            Guard.NotNull(mean, nameof(mean));
            Guard.NotNull(index, nameof(index));

            return mean.Source as IEntity;
        }

        /// <summary>
        /// The entity a communication mean ends at (<c>CommunicationMean.targetEntity</c>).
        /// </summary>
        /// <param name="mean">the communication mean</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the entity, or <c>null</c> when the target is not an entity</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="mean"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEntity? QueryTargetEntity(this ICommunicationMean mean, IModelIndex index)
        {
            Guard.NotNull(mean, nameof(mean));
            Guard.NotNull(index, nameof(index));

            return mean.Target as IEntity;
        }

        /// <summary>
        /// The operational activities that are allocated to an entity
        /// (<c>Entity.allocatedOperationalActivities</c>): the targets of the functional allocations that
        /// leave it.
        /// </summary>
        /// <param name="entity">the entity</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the activities</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="entity"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IOperationalActivity> QueryAllocatedOperationalActivities(this IEntity entity, IModelIndex index)
        {
            Guard.NotNull(entity, nameof(entity));
            Guard.NotNull(index, nameof(index));

            return entity.QueryTargetsOfOutgoingTraces<IComponentFunctionalAllocation, IOperationalActivity>(index);
        }

        /// <summary>
        /// The roles that an entity plays (<c>Entity.allocatedRoles</c>): the roles of its role allocations.
        /// </summary>
        /// <param name="entity">the entity</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the roles</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="entity"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IRole> QueryAllocatedRoles(this IEntity entity, IModelIndex index)
        {
            Guard.NotNull(entity, nameof(entity));
            Guard.NotNull(index, nameof(index));

            return entity.QueryRoleAllocations(index).Select(allocation => allocation.QueryRole(index)).OfType<IRole>();
        }

        /// <summary>
        /// The operational capabilities an entity is involved in
        /// (<c>Entity.involvingOperationalCapabilities</c>): the capabilities that own an involvement of the
        /// entity.
        /// </summary>
        /// <param name="entity">the entity</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the capabilities</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="entity"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IOperationalCapability> QueryInvolvingOperationalCapabilities(this IEntity entity, IModelIndex index)
        {
            Guard.NotNull(entity, nameof(entity));
            Guard.NotNull(index, nameof(index));

            return index.QueryReferencers<IEntityOperationalCapabilityInvolvement>(entity, nameof(IEntityOperationalCapabilityInvolvement.Involved))
                .Select(involvement => involvement.QueryCapability(index))
                .OfType<IOperationalCapability>();
        }

        /// <summary>
        /// The system components that realize an entity (<c>Entity.realizingSystemComponents</c>): the sources
        /// of the component realizations that arrive at it.
        /// </summary>
        /// <param name="entity">the entity</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the system components</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="entity"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<ISystemComponent> QueryRealizingSystemComponents(this IEntity entity, IModelIndex index)
        {
            Guard.NotNull(entity, nameof(entity));
            Guard.NotNull(index, nameof(index));

            return entity.QuerySourcesOfIncomingTraces<IComponentRealization, ISystemComponent>(index);
        }

        /// <summary>
        /// The role allocations of an entity (<c>Entity.roleAllocations</c>): those that leave it.
        /// </summary>
        /// <param name="entity">the entity</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the role allocations</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="entity"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IRoleAllocation> QueryRoleAllocations(this IEntity entity, IModelIndex index)
        {
            Guard.NotNull(entity, nameof(entity));
            Guard.NotNull(index, nameof(index));

            return entity.QueryOutgoingTraces(index).OfType<IRoleAllocation>();
        }

        /// <summary>
        /// The entities an entity is made of (<c>Entity.subEntities</c>): the types of its parts.
        /// </summary>
        /// <param name="entity">the entity</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the entities, once for each part</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="entity"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IEntity> QuerySubEntities(this IEntity entity, IModelIndex index)
        {
            Guard.NotNull(entity, nameof(entity));
            Guard.NotNull(index, nameof(index));

            return entity.OwnedFeatures.OfType<IPart>().Select(part => part.AbstractType).OfType<IEntity>();
        }

        /// <summary>
        /// The capability an involvement of an entity belongs to
        /// (<c>EntityOperationalCapabilityInvolvement.capability</c>): its container.
        /// </summary>
        /// <param name="involvement">the involvement</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the capability, or <c>null</c> when the container is not an operational capability</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="involvement"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IOperationalCapability? QueryCapability(this IEntityOperationalCapabilityInvolvement involvement, IModelIndex index)
        {
            Guard.NotNull(involvement, nameof(involvement));
            Guard.NotNull(index, nameof(index));

            return involvement.Container as IOperationalCapability;
        }

        /// <summary>
        /// The entity that an involvement involves (<c>EntityOperationalCapabilityInvolvement.entity</c>).
        /// </summary>
        /// <param name="involvement">the involvement</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the entity, or <c>null</c> when the involved element is not an entity</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="involvement"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEntity? QueryEntity(this IEntityOperationalCapabilityInvolvement involvement, IModelIndex index)
        {
            Guard.NotNull(involvement, nameof(involvement));
            Guard.NotNull(index, nameof(index));

            return involvement.Involved as IEntity;
        }

        /// <summary>
        /// The allocations that give an activity to a role (<c>OperationalActivity.activityAllocations</c>):
        /// those that arrive at it.
        /// </summary>
        /// <param name="activity">the activity</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the allocations</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="activity"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IActivityAllocation> QueryActivityAllocations(this IOperationalActivity activity, IModelIndex index)
        {
            Guard.NotNull(activity, nameof(activity));
            Guard.NotNull(index, nameof(index));

            return activity.QueryIncomingTraces(index).OfType<IActivityAllocation>();
        }

        /// <summary>
        /// The roles that an activity is allocated to (<c>OperationalActivity.allocatingRoles</c>).
        /// </summary>
        /// <param name="activity">the activity</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the roles</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="activity"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IRole> QueryAllocatingRoles(this IOperationalActivity activity, IModelIndex index)
        {
            Guard.NotNull(activity, nameof(activity));
            Guard.NotNull(index, nameof(index));

            return activity.QueryActivityAllocations(index).Select(allocation => allocation.QueryRole(index)).OfType<IRole>();
        }

        /// <summary>
        /// The entities that an activity is allocated to (<c>OperationalActivity.allocatorEntities</c>): the
        /// sources of the functional allocations that arrive at it.
        /// </summary>
        /// <param name="activity">the activity</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the entities</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="activity"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IEntity> QueryAllocatorEntities(this IOperationalActivity activity, IModelIndex index)
        {
            Guard.NotNull(activity, nameof(activity));
            Guard.NotNull(index, nameof(index));

            return activity.QuerySourcesOfIncomingTraces<IComponentFunctionalAllocation, IEntity>(index);
        }

        /// <summary>
        /// The activities one level below an activity (<c>OperationalActivity.childrenOperationalActivities</c>):
        /// those it owns, then those in the packages it owns, however deep the packages are nested.
        /// </summary>
        /// <param name="activity">the activity</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the activities</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="activity"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IOperationalActivity> QueryChildrenOperationalActivities(this IOperationalActivity activity, IModelIndex index)
        {
            Guard.NotNull(activity, nameof(activity));
            Guard.NotNull(index, nameof(index));

            return activity.QueryContainedOperationalActivities(index).Concat(activity.OwnedOperationalActivityPkgs.SelectMany(QueryActivitiesOfPackage));
        }

        /// <summary>
        /// The activities that an activity owns (<c>OperationalActivity.containedOperationalActivities</c>).
        /// </summary>
        /// <param name="activity">the activity</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the activities</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="activity"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IOperationalActivity> QueryContainedOperationalActivities(this IOperationalActivity activity, IModelIndex index)
        {
            Guard.NotNull(activity, nameof(activity));
            Guard.NotNull(index, nameof(index));

            return activity.OwnedFunctions.OfType<IOperationalActivity>();
        }

        /// <summary>
        /// The operational processes that an activity owns (<c>OperationalActivity.ownedProcess</c>).
        /// </summary>
        /// <param name="activity">the activity</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the processes</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="activity"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IOperationalProcess> QueryOwnedProcess(this IOperationalActivity activity, IModelIndex index)
        {
            Guard.NotNull(activity, nameof(activity));
            Guard.NotNull(index, nameof(index));

            return activity.OwnedFunctionalChains.OfType<IOperationalProcess>();
        }

        /// <summary>
        /// The swimlanes of an activity (<c>OperationalActivity.ownedSwimlanes</c>).
        /// </summary>
        /// <remarks>
        /// Capella never gives a swimlane for this feature, so there is never one here.
        /// </remarks>
        /// <param name="activity">the activity</param>
        /// <param name="index">the index of the model</param>
        /// <returns>nothing</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="activity"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<ISwimlane> QueryOwnedSwimlanes(this IOperationalActivity activity, IModelIndex index)
        {
            Guard.NotNull(activity, nameof(activity));
            Guard.NotNull(index, nameof(index));

            return Enumerable.Empty<ISwimlane>();
        }

        /// <summary>
        /// The system functions that realize an activity (<c>OperationalActivity.realizingSystemFunctions</c>):
        /// the sources of the function realizations that arrive at it.
        /// </summary>
        /// <param name="activity">the activity</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the system functions</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="activity"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<ISystemFunction> QueryRealizingSystemFunctions(this IOperationalActivity activity, IModelIndex index)
        {
            Guard.NotNull(activity, nameof(activity));
            Guard.NotNull(index, nameof(index));

            return activity.QuerySourcesOfIncomingTraces<IFunctionRealization, ISystemFunction>(index);
        }

        /// <summary>
        /// The system analyses that realize an operational analysis
        /// (<c>OperationalAnalysis.allocatingSystemAnalyses</c>): the sources of the architecture allocations
        /// that arrive at it.
        /// </summary>
        /// <param name="analysis">the operational analysis</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the system analyses</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="analysis"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<ISystemAnalysis> QueryAllocatingSystemAnalyses(this IOperationalAnalysis analysis, IModelIndex index)
        {
            Guard.NotNull(analysis, nameof(analysis));
            Guard.NotNull(index, nameof(index));

            return analysis.QuerySourcesOfIncomingTraces<IArchitectureAllocation, ISystemAnalysis>(index);
        }

        /// <summary>
        /// The package of activities of an operational analysis
        /// (<c>OperationalAnalysis.containedOperationalActivityPkg</c>): its package of functions.
        /// </summary>
        /// <param name="analysis">the operational analysis</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the package, or <c>null</c> when there is none or it is not a package of activities</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="analysis"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IOperationalActivityPkg? QueryContainedOperationalActivityPkg(this IOperationalAnalysis analysis, IModelIndex index)
        {
            Guard.NotNull(analysis, nameof(analysis));
            Guard.NotNull(index, nameof(index));

            return analysis.OwnedFunctionPkg as IOperationalActivityPkg;
        }

        /// <summary>
        /// The package of capabilities of an operational analysis
        /// (<c>OperationalAnalysis.containedOperationalCapabilityPkg</c>).
        /// </summary>
        /// <param name="analysis">the operational analysis</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the package, or <c>null</c> when there is none or it is not a package of operational capabilities</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="analysis"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IOperationalCapabilityPkg? QueryContainedOperationalCapabilityPkg(this IOperationalAnalysis analysis, IModelIndex index)
        {
            Guard.NotNull(analysis, nameof(analysis));
            Guard.NotNull(index, nameof(index));

            return analysis.OwnedAbstractCapabilityPkg as IOperationalCapabilityPkg;
        }

        /// <summary>
        /// The entities that take part in an operational capability
        /// (<c>OperationalCapability.involvedEntities</c>): the entities of the involvements it owns.
        /// </summary>
        /// <param name="capability">the capability</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the entities</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="capability"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IEntity> QueryInvolvedEntities(this IOperationalCapability capability, IModelIndex index)
        {
            Guard.NotNull(capability, nameof(capability));
            Guard.NotNull(index, nameof(index));

            return capability.QueryContainedElements()
                .OfType<IEntityOperationalCapabilityInvolvement>()
                .Select(involvement => involvement.QueryEntity(index))
                .OfType<IEntity>();
        }

        /// <summary>
        /// The capabilities of the system analysis that realize an operational capability
        /// (<c>OperationalCapability.realizingCapabilities</c>): the sources of the capability realizations
        /// that arrive at it.
        /// </summary>
        /// <param name="capability">the capability</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the capabilities</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="capability"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<ICapability> QueryRealizingCapabilities(this IOperationalCapability capability, IModelIndex index)
        {
            Guard.NotNull(capability, nameof(capability));
            Guard.NotNull(index, nameof(index));

            return capability.QuerySourcesOfIncomingTraces<IAbstractCapabilityRealization, ICapability>(index);
        }

        /// <summary>
        /// The operational capabilities a process is involved in
        /// (<c>OperationalProcess.involvingOperationalCapabilities</c>): the capabilities that own an
        /// involvement of the process.
        /// </summary>
        /// <param name="process">the process</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the capabilities</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="process"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IOperationalCapability> QueryInvolvingOperationalCapabilities(this IOperationalProcess process, IModelIndex index)
        {
            Guard.NotNull(process, nameof(process));
            Guard.NotNull(index, nameof(index));

            return index.QueryReferencers<IFunctionalChainAbstractCapabilityInvolvement>(process, nameof(IFunctionalChainAbstractCapabilityInvolvement.Involved))
                .Select(involvement => involvement.Container)
                .OfType<IOperationalCapability>();
        }

        /// <summary>
        /// The allocations that give an activity to a role (<c>Role.activityAllocations</c>): those that leave
        /// the role.
        /// </summary>
        /// <param name="role">the role</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the allocations</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="role"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IActivityAllocation> QueryActivityAllocations(this IRole role, IModelIndex index)
        {
            Guard.NotNull(role, nameof(role));
            Guard.NotNull(index, nameof(index));

            return role.QueryOutgoingTraces(index).OfType<IActivityAllocation>();
        }

        /// <summary>
        /// The activities that are allocated to a role (<c>Role.allocatedOperationalActivities</c>).
        /// </summary>
        /// <param name="role">the role</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the activities</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="role"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IOperationalActivity> QueryAllocatedOperationalActivities(this IRole role, IModelIndex index)
        {
            Guard.NotNull(role, nameof(role));
            Guard.NotNull(index, nameof(index));

            return role.QueryActivityAllocations(index).Select(allocation => allocation.QueryActivity(index)).OfType<IOperationalActivity>();
        }

        /// <summary>
        /// The entities that play a role (<c>Role.allocatingEntities</c>): the entities of its role
        /// allocations.
        /// </summary>
        /// <param name="role">the role</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the entities</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="role"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IEntity> QueryAllocatingEntities(this IRole role, IModelIndex index)
        {
            Guard.NotNull(role, nameof(role));
            Guard.NotNull(index, nameof(index));

            return role.QueryRoleAllocations(index).Select(allocation => allocation.QueryEntity(index)).OfType<IEntity>();
        }

        /// <summary>
        /// The allocations that give a role to an entity (<c>Role.roleAllocations</c>): those that arrive at
        /// the role.
        /// </summary>
        /// <param name="role">the role</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the role allocations</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="role"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IRoleAllocation> QueryRoleAllocations(this IRole role, IModelIndex index)
        {
            Guard.NotNull(role, nameof(role));
            Guard.NotNull(index, nameof(index));

            return role.QueryIncomingTraces(index).OfType<IRoleAllocation>();
        }

        /// <summary>
        /// The entity that a role allocation gives a role to (<c>RoleAllocation.entity</c>): the source of the
        /// allocation.
        /// </summary>
        /// <param name="allocation">the role allocation</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the entity, or <c>null</c> when the source is not an entity</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="allocation"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEntity? QueryEntity(this IRoleAllocation allocation, IModelIndex index)
        {
            Guard.NotNull(allocation, nameof(allocation));
            Guard.NotNull(index, nameof(index));

            return allocation.SourceElement as IEntity;
        }

        /// <summary>
        /// The role that a role allocation gives to an entity (<c>RoleAllocation.role</c>): the target of the
        /// allocation.
        /// </summary>
        /// <param name="allocation">the role allocation</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the role, or <c>null</c> when the target is not a role</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="allocation"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IRole? QueryRole(this IRoleAllocation allocation, IModelIndex index)
        {
            Guard.NotNull(allocation, nameof(allocation));
            Guard.NotNull(index, nameof(index));

            return allocation.TargetElement as IRole;
        }

        /// <summary>
        /// The entity that a swimlane stands for (<c>Swimlane.representedEntity</c>).
        /// </summary>
        /// <param name="swimlane">the swimlane</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the entity, or <c>null</c> when the swimlane does not stand for an entity</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="swimlane"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEntity? QueryRepresentedEntity(this ISwimlane swimlane, IModelIndex index)
        {
            Guard.NotNull(swimlane, nameof(swimlane));
            Guard.NotNull(index, nameof(index));

            return swimlane.RepresentedElement as IEntity;
        }

        /// <summary>
        /// The activities of a package and of the packages in it, however deep these are nested: first those
        /// of the package itself.
        /// </summary>
        /// <param name="package">the package of activities</param>
        /// <returns>the activities</returns>
        private static IEnumerable<IOperationalActivity> QueryActivitiesOfPackage(IOperationalActivityPkg package)
        {
            return package.OwnedOperationalActivities.Concat(package.OwnedOperationalActivityPkgs.SelectMany(QueryActivitiesOfPackage));
        }
    }
}
