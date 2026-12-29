// ------------------------------------------------------------------------------------------------
// <copyright file="DesignCoverageRules.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Rules.DesignCoverage
{
    using System.Collections.Generic;
    using System.Linq;

    using Auriga.Extensions;
    using Auriga.Model.Cs;
    using Auriga.Model.Ctx;
    using Auriga.Model.Fa;
    using Auriga.Model.Interaction;
    using Auriga.Validation.Rules.Common;

    /// <summary>
    /// The checks of the category <c>design/coverage</c>: whether what is modelled is used by something
    /// else, such as an interface by a component and a capability by a mission.
    /// </summary>
    public sealed class DesignCoverageRules : RuleChecker
    {
        /// <summary>
        /// DCOV_01: an interface is used or implemented by a component, or required by a component port.
        /// </summary>
        /// <param name="element">the interface</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DCOV_01")]
        public IEnumerable<Violation> CheckInterfaceIsUsed(IInterface element, IValidationContext context)
        {
            if (!element.QueryUserComponents(context.Index).Any()
                && !context.Index.QueryReferencers<IComponentPort>(element, nameof(IComponentPort.RequiredInterfaces)).Any())
            {
                yield return Violation(element, $"{element.Describe()} is not used by a component and not required by a component port.");
            }
        }

        /// <summary>
        /// DCOV_02: a capability is exploited by a mission, directly, through a capability that includes it,
        /// or through a capability it specializes.
        /// </summary>
        /// <param name="element">the capability</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DCOV_02")]
        public IEnumerable<Violation> CheckCapabilityIsExploited(ICapability element, IValidationContext context)
        {
            var index = context.Index;

            var exploited = IsExploited(element, index)
                            || QuerySuperCapabilities(element, index).OfType<ICapability>().Any(capability => IsExploited(capability, index));

            if (!exploited)
            {
                yield return Violation(element, $"{element.Describe()} is not exploited by a mission.");
            }
        }

        /// <summary>
        /// DCOV_03: a mission exploits a capability. A capability of a file that is not loaded counts.
        /// </summary>
        /// <param name="element">the mission</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DCOV_03")]
        public IEnumerable<Violation> CheckMissionExploitsCapability(IMission element, IValidationContext context)
        {
            if (!element.QueryExploitedCapabilities(context.Index).Any() && !element.ExploitsUnloadedCapability())
            {
                yield return Violation(element, $"{element.Describe()} does not exploit a capability.");
            }
        }

        /// <summary>
        /// DCOV_04: a mission involves an actor.
        /// </summary>
        /// <param name="element">the mission</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DCOV_04")]
        public IEnumerable<Violation> CheckMissionInvolvesActor(IMission element, IValidationContext context)
        {
            if (!element.QueryInvolvedSystemComponents(context.Index).Any(component => component.Actor))
            {
                yield return Violation(element, $"{element.Describe()} does not involve an actor.");
            }
        }

        /// <summary>
        /// DCOV_05: a mission involves the actors of the capabilities it exploits. A system component of a
        /// file that is not loaded that a capability involves is never one the mission involves.
        /// </summary>
        /// <param name="element">the mission</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DCOV_05")]
        public IEnumerable<Violation> CheckMissionInvolvesComponentsOfItsCapabilities(IMission element, IValidationContext context)
        {
            var index = context.Index;
            var involved = element.QueryInvolvedSystemComponents(index).ToList();

            foreach (var capability in element.QueryExploitedCapabilities(index))
            {
                foreach (var involvement in capability.OwnedCapabilityInvolvements)
                {
                    var component = involvement.QuerySystemComponent(index);

                    if (component != null && !component.IsRootComponent(index) && !involved.Contains(component))
                    {
                        yield return Violation(element, $"{component.Describe()} is involved in {capability.Describe()} but not in {element.Describe()}, which exploits that capability.", component, capability);
                    }
                    else if (involvement.InvolvesUnloadedSystemComponent())
                    {
                        yield return Violation(element, $"A system component of a file that is not loaded is involved in {capability.Describe()} but not in {element.Describe()}, which exploits that capability.", capability);
                    }
                }
            }
        }

        /// <summary>
        /// DCOV_06: a component of the system analysis other than the system is involved in a capability.
        /// </summary>
        /// <param name="element">the component</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DCOV_06")]
        public IEnumerable<Violation> CheckComponentIsInvolvedInCapability(ISystemComponent element, IValidationContext context)
        {
            if (!element.IsRootComponent(context.Index) && !element.QueryInvolvingCapabilities(context.Index).Any())
            {
                yield return Violation(element, $"{element.Describe()} is not involved in a capability.");
            }
        }

        /// <summary>
        /// DCOV_07: a capability involves an actor, itself or through a capability it specializes.
        /// </summary>
        /// <param name="element">the capability</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DCOV_07")]
        public IEnumerable<Violation> CheckCapabilityInvolvesActor(ICapability element, IValidationContext context)
        {
            var index = context.Index;

            var components = element.QueryInvolvedSystemComponents(index)
                .Concat(QuerySuperCapabilities(element, index).OfType<ICapability>().SelectMany(capability => capability.QueryInvolvedSystemComponents(index)));

            if (!components.Any(component => component.Actor))
            {
                yield return Violation(element, $"{element.Describe()} does not involve an actor.");
            }
        }

        /// <summary>
        /// DCOV_08: a component that is involved in a capability takes part in a scenario of that capability.
        /// </summary>
        /// <param name="element">the component</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DCOV_08")]
        public IEnumerable<Violation> CheckComponentIsInScenarioOfItsCapabilities(ISystemComponent element, IValidationContext context)
        {
            var index = context.Index;

            if (element.IsRootComponent(index))
            {
                yield break;
            }

            foreach (var capability in element.QueryInvolvingCapabilities(index))
            {
                var inScenario = capability.OwnedScenarios
                    .SelectMany(scenario => scenario.OwnedInstanceRoles)
                    .Any(role => role.RepresentedInstance != null && ReferenceEquals(role.RepresentedInstance.QueryType(index), element));

                if (!inScenario)
                {
                    yield return Violation(element, $"{element.Describe()} is involved in {capability.Describe()} but in none of its scenarios.", capability);
                }
            }
        }

        /// <summary>
        /// DCOV_09: a component port has a component exchange, or provides or requires an interface. An
        /// interface of a file that is not loaded counts.
        /// </summary>
        /// <param name="element">the component port</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DCOV_09")]
        public IEnumerable<Violation> CheckComponentPortIsConnected(IComponentPort element, IValidationContext context)
        {
            var interfaces = element.ProvidedInterfaces.Count + element.CountUnloaded(nameof(IComponentPort.ProvidedInterfaces))
                             + element.RequiredInterfaces.Count + element.CountUnloaded(nameof(IComponentPort.RequiredInterfaces));

            if (interfaces == 0 && !element.QueryComponentExchanges(context.Index).Any())
            {
                yield return Violation(element, $"{element.Describe()} has no component exchange and no interface.");
            }
        }

        /// <summary>
        /// DCOV_10: a function port has a functional exchange: an input port one that arrives, an output port
        /// one that leaves.
        /// </summary>
        /// <param name="element">the function port</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DCOV_10")]
        public IEnumerable<Violation> CheckFunctionPortHasExchange(IFunctionPort element, IValidationContext context)
        {
            var isUnused = element switch
            {
                IFunctionInputPort input => !input.QueryIncoming(context.Index).Any(),
                IFunctionOutputPort output => !output.QueryOutgoing(context.Index).Any(),
                _ => false,
            };

            if (isUnused)
            {
                yield return Violation(element, $"{element.Describe()} has no functional exchange.");
            }
        }

        /// <summary>
        /// DCOV_11: a physical port has a physical link.
        /// </summary>
        /// <param name="element">the physical port</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DCOV_11")]
        public IEnumerable<Violation> CheckPhysicalPortHasLink(IPhysicalPort element, IValidationContext context)
        {
            if (!element.QueryInvolvedLinks(context.Index).Any())
            {
                yield return Violation(element, $"{element.Describe()} has no physical link.");
            }
        }

        /// <summary>
        /// Tells whether a mission exploits a capability, or a capability that includes it, directly or
        /// through other capabilities.
        /// </summary>
        /// <param name="capability">the capability</param>
        /// <param name="index">the index of the model</param>
        /// <returns>whether a mission exploits it</returns>
        private static bool IsExploited(ICapability capability, IModelIndex index)
        {
            return HasMission(capability, index) || QueryIncludingCapabilities(capability, index).OfType<ICapability>().Any(including => HasMission(including, index));
        }

        /// <summary>
        /// Tells whether a mission exploits a capability itself.
        /// </summary>
        /// <param name="capability">the capability</param>
        /// <param name="index">the index of the model</param>
        /// <returns>whether a mission exploits it</returns>
        private static bool HasMission(ICapability capability, IModelIndex index)
        {
            return capability.QueryPurposes(index).Any(exploitation => exploitation.QueryMission(index) != null);
        }

        /// <summary>
        /// The capabilities that include a capability, directly or through other capabilities.
        /// </summary>
        /// <param name="capability">the capability</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the including capabilities, each once, without the capability itself</returns>
        private static List<IAbstractCapability> QueryIncludingCapabilities(IAbstractCapability capability, IModelIndex index)
        {
            return Closure(capability, current => current.QueryIncluding(index).Select(include => include.QueryInclusion(index)));
        }

        /// <summary>
        /// The capabilities a capability specializes, directly or through other capabilities.
        /// </summary>
        /// <param name="capability">the capability</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the more general capabilities, each once, without the capability itself</returns>
        private static List<IAbstractCapability> QuerySuperCapabilities(IAbstractCapability capability, IModelIndex index)
        {
            return Closure(capability, current => current.SuperGeneralizations.Select(generalization => (IAbstractCapability?)generalization.Super));
        }

        /// <summary>
        /// Follows a relation between capabilities until nothing new is found.
        /// </summary>
        /// <param name="start">the capability to start from</param>
        /// <param name="next">gives the capabilities a capability is related to</param>
        /// <returns>the capabilities that are reached, each once, without the start</returns>
        private static List<IAbstractCapability> Closure(IAbstractCapability start, System.Func<IAbstractCapability, IEnumerable<IAbstractCapability?>> next)
        {
            var found = new List<IAbstractCapability>();
            var pending = new Stack<IAbstractCapability>();
            pending.Push(start);

            while (pending.Count > 0)
            {
                foreach (var related in next(pending.Pop()))
                {
                    if (related != null && !ReferenceEquals(related, start) && !found.Contains(related))
                    {
                        found.Add(related);
                        pending.Push(related);
                    }
                }
            }

            return found;
        }
    }
}
