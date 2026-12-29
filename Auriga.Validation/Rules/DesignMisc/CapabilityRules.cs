// ------------------------------------------------------------------------------------------------
// <copyright file="CapabilityRules.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Rules.DesignMisc
{
    using System.Collections.Generic;
    using System.Linq;

    using Auriga.Extensions;
    using Auriga.Model.Cs;
    using Auriga.Model.Ctx;
    using Auriga.Model.Interaction;
    using Auriga.Model.Oa;
    using Auriga.Validation.Rules.Common;

    /// <summary>
    /// The checks of the category <c>design/well-formedness/capabilities</c>: where a capability is, that it
    /// is not related to itself, and that the components and functional chains it involves are those of its
    /// functional chains and scenarios.
    /// </summary>
    public sealed class CapabilityRules : RuleChecker
    {
        /// <summary>
        /// DWF_CA_01: a capability of the system analysis is not in the logical architecture, the physical
        /// architecture or the EPBS.
        /// </summary>
        /// <param name="element">the capability</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_CA_01")]
        public IEnumerable<Violation> CheckCapabilityLocation(ICapability element, IValidationContext context)
        {
            if (element.IsInDesignArchitecture())
            {
                yield return Violation(element, $"{element.Describe()} is in the logical architecture, the physical architecture or the EPBS: a capability belongs in the system analysis.");
            }
        }

        /// <summary>
        /// DWF_CA_02: a capability does not extend itself.
        /// </summary>
        /// <param name="element">the capability</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_CA_02")]
        public IEnumerable<Violation> CheckCapabilityDoesNotExtendItself(ICapability element, IValidationContext context)
        {
            if (element.QueryExtendedAbstractCapabilities(context.Index).Any(extended => ReferenceEquals(extended, element)))
            {
                yield return Violation(element, $"{element.Describe()} extends itself.");
            }
        }

        /// <summary>
        /// DWF_CA_03: a capability does not specialize itself.
        /// </summary>
        /// <param name="element">the capability</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_CA_03")]
        public IEnumerable<Violation> CheckCapabilityDoesNotGeneralizeItself(ICapability element, IValidationContext context)
        {
            var index = context.Index;

            if (element.QuerySubGeneralizations(index).Any(generalization => generalization.Super != null && ReferenceEquals(generalization.Super, generalization.QuerySub(index))))
            {
                yield return Violation(element, $"{element.Describe()} specializes itself.");
            }
        }

        /// <summary>
        /// DWF_CA_04: a capability does not include itself.
        /// </summary>
        /// <param name="element">the capability</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_CA_04")]
        public IEnumerable<Violation> CheckCapabilityDoesNotIncludeItself(ICapability element, IValidationContext context)
        {
            if (element.Includes.Any(include => ReferenceEquals(include.Included, element)))
            {
                yield return Violation(element, $"{element.Describe()} includes itself.");
            }
        }

        /// <summary>
        /// DWF_CA_06: a component that is involved in a mission is involved in at least one of the
        /// capabilities that mission exploits.
        /// </summary>
        /// <param name="element">the component</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_CA_06")]
        public IEnumerable<Violation> CheckComponentIsInvolvedInCapabilityOfItsMissions(ISystemComponent element, IValidationContext context)
        {
            var index = context.Index;
            var capabilities = element.QueryInvolvingCapabilities(index).ToList();

            var missions = element.QueryInvolvingMissions(index)
                .Where(mission => !mission.QueryExploitedCapabilities(index).Any(capabilities.Contains))
                .ToList();

            if (missions.Count > 0)
            {
                var names = string.Join(", ", missions.Select(mission => mission.Describe()));

                yield return Violation(element, $"{element.Describe()} is involved in {names} but in none of the capabilities exploited there.", missions.ToArray<Auriga.Core.IAurigaElement>());
            }
        }

        /// <summary>
        /// DWF_CA_07: a component that is involved in a capability takes part in a functional chain or a
        /// scenario of that capability. The components of the system analysis that are not an actor are
        /// left out. A component of a file that is not loaded takes part in nothing.
        /// </summary>
        /// <param name="element">the capability</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_CA_07")]
        public IEnumerable<Violation> CheckInvolvedComponentsTakePart(IAbstractCapability element, IValidationContext context)
        {
            var index = context.Index;

            if (element.ShowsPartOfUnloadedOtherThanComponent())
            {
                yield break;
            }

            foreach (var component in QueryInvolvedThatTakeNoPart(element, index))
            {
                yield return Violation(element, $"{component.Describe()} is involved in {element.Describe()} but takes part in none of its {DescribeBehaviours(element)}.", component);
            }

            foreach (var involvement in element.QueryInvolvementsOfUnloadedComponents())
            {
                yield return Violation(element, $"A component of a file that is not loaded is involved in {element.Describe()} but takes part in none of its {DescribeBehaviours(element)}.", involvement);
            }
        }

        /// <summary>
        /// DWF_CA_08: a component that takes part in a functional chain or a scenario of a capability is
        /// involved in that capability. A component of a file that is not loaded that is the type of a part
        /// in a scenario is never one the capability involves.
        /// </summary>
        /// <param name="element">the capability</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_CA_08")]
        public IEnumerable<Violation> CheckComponentsThatTakePartAreInvolved(IAbstractCapability element, IValidationContext context)
        {
            var index = context.Index;

            if (element.ShowsPartOfUnloadedOtherThanComponent())
            {
                yield break;
            }

            foreach (var component in QueryTakingPartThatAreNotInvolved(element, index))
            {
                yield return Violation(element, $"{component.Describe()} takes part in one of the {DescribeBehaviours(element)} of {element.Describe()} but is not involved in it.", component);
            }

            foreach (var part in element.QueryPartsOfUnloadedType())
            {
                yield return Violation(element, $"A component of a file that is not loaded, the type of {part.Describe()}, takes part in one of the {DescribeBehaviours(element)} of {element.Describe()} but is not involved in it.", part);
            }
        }

        /// <summary>
        /// DWF_CA_09: a capability involves the functional chains it owns and the functional chains those
        /// refer to. A functional chain of a file that is not loaded that is referred to is never one the
        /// capability involves.
        /// </summary>
        /// <param name="element">the capability</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_CA_09")]
        public IEnumerable<Violation> CheckRelatedFunctionalChainsAreInvolved(IAbstractCapability element, IValidationContext context)
        {
            var index = context.Index;

            if (element.OwnedFunctionalChains.Count == 0)
            {
                yield break;
            }

            var involved = new HashSet<Auriga.Model.Fa.IFunctionalChain>(element.QueryInvolvedFunctionalChains(index));

            var related = element.OwnedFunctionalChains
                .Concat(element.OwnedFunctionalChains.SelectMany(chain => chain.QueryReferencedFunctionalChains(index)))
                .Distinct();

            foreach (var chain in related.Where(chain => !involved.Contains(chain)))
            {
                yield return Violation(element, $"{chain.Describe()} is owned by {element.Describe()}, or referred to by a functional chain it owns, but the capability does not involve it.", chain);
            }

            foreach (var involvement in element.QueryInvolvementsOfUnloadedChains(index))
            {
                yield return Violation(element, $"A functional chain of a file that is not loaded is referred to by a functional chain of {element.Describe()}, but the capability does not involve it.", involvement);
            }
        }

        /// <summary>
        /// The components that are involved in a capability and take part in none of its functional chains
        /// and scenarios. The components of the system analysis that are not an actor are left out.
        /// </summary>
        /// <param name="capability">the capability</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the components, each once</returns>
        private static List<IComponent> QueryInvolvedThatTakeNoPart(IAbstractCapability capability, IModelIndex index)
        {
            var involved = capability.QueryInvolvedComponentsOfCapability(index).Distinct().Where(component => !(component is ISystemComponent && !component.Actor)).ToList();

            if (involved.Count == 0)
            {
                return involved;
            }

            var taking = new HashSet<IComponent>(capability.QueryComponentsOfFunctionalChains(index).Concat(capability.QueryComponentsOfScenarios(index)));

            return involved.Where(component => !taking.Contains(component)).ToList();
        }

        /// <summary>
        /// The components that take part in a functional chain or a scenario of a capability and are not
        /// involved in it.
        /// </summary>
        /// <param name="capability">the capability</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the components, each once</returns>
        private static List<IComponent> QueryTakingPartThatAreNotInvolved(IAbstractCapability capability, IModelIndex index)
        {
            var taking = capability.QueryComponentsOfScenarios(index).Concat(capability.QueryComponentsOfFunctionalChains(index)).Distinct().ToList();

            if (taking.Count == 0)
            {
                return taking;
            }

            var involved = new HashSet<IComponent>(capability.QueryInvolvedComponentsOfCapability(index));

            return taking.Where(component => !involved.Contains(component)).ToList();
        }

        /// <summary>
        /// Names the behaviours of a capability a component can take part in: operational processes or
        /// functional chains, and scenarios.
        /// </summary>
        /// <param name="capability">the capability</param>
        /// <returns>the words for a message</returns>
        private static string DescribeBehaviours(IAbstractCapability capability)
        {
            return capability is IOperationalCapability ? "operational processes or scenarios" : "functional chains or scenarios";
        }
    }
}
