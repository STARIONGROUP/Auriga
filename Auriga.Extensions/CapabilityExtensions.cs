// ------------------------------------------------------------------------------------------------
// <copyright file="CapabilityExtensions.cs" company="Starion Group S.A.">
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
    using Auriga.Model.Capellacommon;
    using Auriga.Model.Capellacore;
    using Auriga.Model.Cs;
    using Auriga.Model.Ctx;
    using Auriga.Model.Epbs;
    using Auriga.Model.Fa;
    using Auriga.Model.Interaction;
    using Auriga.Model.La;
    using Auriga.Model.Modellingcore;
    using Auriga.Model.Oa;
    using Auriga.Model.Pa;

    /// <summary>
    /// Query extensions for <see cref="IAbstractCapability"/> and <see cref="IMission"/>, and for what they involve.
    /// </summary>
    public static class CapabilityExtensions
    {
        /// <summary>
        /// Tells whether a mission exploits a capability of a file that is not loaded.
        /// </summary>
        /// <param name="mission">the mission</param>
        /// <returns>whether one of its exploitations leads to such a capability</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="mission"/> is <c>null</c></exception>
        public static bool ExploitsUnloadedCapability(this IMission mission)
        {
            Guard.NotNull(mission, nameof(mission));

            return mission.OwnedCapabilityExploitations.Any(
                exploitation => exploitation.QueryEnd(nameof(ICapabilityExploitation.Capability), exploitation.Capability).IsUnloaded);
        }

        /// <summary>
        /// Tells whether an involvement of a capability involves a system component of a file that is not
        /// loaded.
        /// </summary>
        /// <param name="involvement">the involvement</param>
        /// <returns>whether the involved element is such a system component</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="involvement"/> is <c>null</c></exception>
        public static bool InvolvesUnloadedSystemComponent(this ICapabilityInvolvement involvement)
        {
            Guard.NotNull(involvement, nameof(involvement));

            return involvement.Involved == null && involvement.LeadsToUnloaded<ISystemComponent>(nameof(IInvolvement.Involved));
        }

        /// <summary>
        /// The involvements of a capability that involve a component of a file that is not loaded: an entity
        /// for an operational capability, a component for a capability realization. A component of the
        /// system analysis is left out, as such a component is never an actor.
        /// </summary>
        /// <param name="capability">the capability</param>
        /// <returns>the involvements</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="capability"/> is <c>null</c></exception>
        public static IEnumerable<IInvolvement> QueryInvolvementsOfUnloadedComponents(this IAbstractCapability capability)
        {
            Guard.NotNull(capability, nameof(capability));

            const string Involved = nameof(IInvolvement.Involved);

            return capability switch
            {
                IOperationalCapability operational => operational.QueryContainedElements()
                    .OfType<IEntityOperationalCapabilityInvolvement>()
                    .Where(involvement => involvement.Involved == null && involvement.LeadsToUnloaded<IEntity>(Involved)),
                ICapabilityRealization realization => realization.OwnedCapabilityRealizationInvolvements
                    .Where(involvement => involvement.Involved == null
                                          && involvement.LeadsToUnloaded<IComponent>(Involved)
                                          && involvement.LeadsToUnloaded<ICapabilityRealizationInvolvedElement>(Involved)
                                          && !involvement.LeadsToUnloaded<ISystemComponent>(Involved)),
                _ => Enumerable.Empty<IInvolvement>(),
            };
        }

        /// <summary>
        /// The parts in the scenarios of a capability whose type is a component of a file that is not loaded.
        /// </summary>
        /// <param name="capability">the capability</param>
        /// <returns>the parts, each once</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="capability"/> is <c>null</c></exception>
        public static IEnumerable<IPart> QueryPartsOfUnloadedType(this IAbstractCapability capability)
        {
            Guard.NotNull(capability, nameof(capability));

            return capability.QueryPartsOfScenarios()
                .Where(part => part.AbstractType == null && part.LeadsToUnloaded<IComponent>(nameof(IAbstractTypedElement.AbstractType)));
        }

        /// <summary>
        /// Tells whether a scenario of a capability shows a part whose type is in a file that is not loaded
        /// and is not a component there. Capella cannot work out the components of such a scenario.
        /// </summary>
        /// <param name="capability">the capability</param>
        /// <returns>whether there is such a part</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="capability"/> is <c>null</c></exception>
        public static bool ShowsPartOfUnloadedOtherThanComponent(this IAbstractCapability capability)
        {
            Guard.NotNull(capability, nameof(capability));

            const string Type = nameof(IAbstractTypedElement.AbstractType);

            return capability.QueryPartsOfScenarios()
                .Any(part => part.AbstractType == null && part.LeadsToUnloaded<IAurigaElement>(Type) && !part.LeadsToUnloaded<IComponent>(Type));
        }

        /// <summary>
        /// The involvements that refer to a functional chain of a file that is not loaded, in the functional
        /// chains a capability owns and in the chains those refer to.
        /// </summary>
        /// <param name="capability">the capability</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the involvements, each once</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="capability"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IFunctionalChainInvolvement> QueryInvolvementsOfUnloadedChains(this IAbstractCapability capability, IModelIndex index)
        {
            Guard.NotNull(capability, nameof(capability));
            Guard.NotNull(index, nameof(index));

            return capability.OwnedFunctionalChains
                .Concat(capability.OwnedFunctionalChains.SelectMany(chain => chain.QueryReferencedFunctionalChains(index)))
                .Distinct()
                .SelectMany(chain => chain.QueryInvolvedFunctionalChainInvolvements(index))
                .Where(involvement => involvement.Involved == null && involvement.LeadsToUnloaded<IFunctionalChain>(nameof(IInvolvement.Involved)))
                .Distinct();
        }

        /// <summary>
        /// The components that are involved in a capability of any level: the entities of an operational
        /// capability, the components of a capability of the system analysis, and the components of a
        /// capability realization.
        /// </summary>
        /// <param name="capability">the capability</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the involved components, one for each involvement</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="capability"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IComponent> QueryInvolvedComponentsOfCapability(this IAbstractCapability capability, IModelIndex index)
        {
            Guard.NotNull(capability, nameof(capability));
            Guard.NotNull(index, nameof(index));

            return capability switch
            {
                IOperationalCapability operational => operational.QueryInvolvedEntities(index),
                ICapability system => system.QueryInvolvedSystemComponents(index),
                ICapabilityRealization realization => realization.QueryInvolvedComponents(index).OfType<IComponent>(),
                _ => Enumerable.Empty<IComponent>(),
            };
        }

        /// <summary>
        /// The components that take part in a scenario of a capability: for each instance role of the
        /// scenarios the capability owns, the type of the part it stands for, or the components that perform
        /// the function it stands for.
        /// </summary>
        /// <param name="capability">the capability</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the components, one for each time a scenario shows them</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="capability"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IComponent> QueryComponentsOfScenarios(this IAbstractCapability capability, IModelIndex index)
        {
            Guard.NotNull(capability, nameof(capability));
            Guard.NotNull(index, nameof(index));

            return QueryComponentsOfScenariosIterator(capability, index);
        }

        /// <summary>
        /// The components that take part in a scenario of a capability: for each instance role of the
        /// scenarios the capability owns, the type of the part it stands for, or the components that perform
        /// the function it stands for.
        /// </summary>
        /// <param name="capability">the capability</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the components, one for each time a scenario shows them</returns>
        private static IEnumerable<IComponent> QueryComponentsOfScenariosIterator(IAbstractCapability capability, IModelIndex index)
        {
            foreach (var instance in capability.OwnedScenarios.SelectMany(scenario => scenario.OwnedInstanceRoles).Select(role => role.RepresentedInstance))
            {
                if (instance is IPart part && part.QueryType(index) is IComponent type)
                {
                    yield return type;
                }
                else if (instance is IAbstractFunction function)
                {
                    foreach (var component in function.QueryPerformingComponents(index))
                    {
                        yield return component;
                    }
                }
            }
        }

        /// <summary>
        /// The functional chains (or operational processes) a capability involves through the involvements
        /// it owns.
        /// </summary>
        /// <param name="capability">the capability</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the functional chains, one for each involvement that has one</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="capability"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IFunctionalChain> QueryFunctionalChainsOfCapability(this IAbstractCapability capability, IModelIndex index)
        {
            Guard.NotNull(capability, nameof(capability));
            Guard.NotNull(index, nameof(index));

            return capability.OwnedFunctionalChainAbstractCapabilityInvolvements
                .Select(involvement => involvement.QueryFunctionalChain(index))
                .OfType<IFunctionalChain>();
        }

        /// <summary>
        /// The components that perform a function of a functional chain a capability involves. Only the
        /// functions the chain involves itself count, not those of the chains it refers to.
        /// </summary>
        /// <param name="capability">the capability</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the components</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="capability"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IComponent> QueryComponentsOfFunctionalChains(this IAbstractCapability capability, IModelIndex index)
        {
            Guard.NotNull(capability, nameof(capability));
            Guard.NotNull(index, nameof(index));

            return capability.QueryFunctionalChainsOfCapability(index)
                .SelectMany(chain => chain.QueryInvolvedElements(index))
                .OfType<IAbstractFunction>()
                .SelectMany(function => function.QueryPerformingComponents(index));
        }

        /// <summary>
        /// The parts that the instance roles of the scenarios of a capability stand for.
        /// </summary>
        /// <param name="capability">the capability</param>
        /// <returns>the parts, each once</returns>
        private static IEnumerable<IPart> QueryPartsOfScenarios(this IAbstractCapability capability)
        {
            return capability.OwnedScenarios
                .SelectMany(scenario => scenario.OwnedInstanceRoles)
                .Select(role => role.RepresentedInstance)
                .OfType<IPart>()
                .Distinct();
        }
    }
}
