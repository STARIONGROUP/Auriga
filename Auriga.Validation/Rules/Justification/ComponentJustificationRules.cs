// ------------------------------------------------------------------------------------------------
// <copyright file="ComponentJustificationRules.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Rules.Justification
{
    using System.Collections.Generic;
    using System.Linq;

    using Auriga.Core;
    using Auriga.Extensions;
    using Auriga.Model.Cs;
    using Auriga.Model.Ctx;
    using Auriga.Model.Epbs;
    using Auriga.Model.Fa;
    using Auriga.Model.Information;
    using Auriga.Model.La;
    using Auriga.Model.Modellingcore;
    using Auriga.Model.Oa;
    using Auriga.Model.Pa;
    using Auriga.Validation.Rules.Common;

    /// <summary>
    /// The checks of the categories under <c>transition/justification</c> that are about the structure of a
    /// model: whether components, their ports, their interfaces and the physical artifacts realize, or are
    /// realized by, an element of the neighbouring engineering level.
    /// </summary>
    public sealed class ComponentJustificationRules : RuleChecker
    {
        /// <summary>
        /// TJ_EPBS_03: a configuration item without sub-items realizes a physical artifact.
        /// </summary>
        /// <param name="element">the configuration item</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("TJ_EPBS_03")]
        public IEnumerable<Violation> CheckConfigurationItemRealizesArtifact(IConfigurationItem element, IValidationContext context)
        {
            if (JustificationHelpers.HasNone(element, nameof(IConfigurationItem.OwnedConfigurationItems), element.OwnedConfigurationItems.Count)
                && JustificationHelpers.HasNone(element, nameof(IConfigurationItem.OwnedPhysicalArtifactRealizations), element.OwnedPhysicalArtifactRealizations.Count))
            {
                yield return Violation(element, $"{element.Describe()} does not realize a physical artifact.");
            }
        }

        /// <summary>
        /// TJ_G_01: a component port outside the physical architecture is realized by a component port.
        /// </summary>
        /// <param name="element">the component port</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("TJ_G_01")]
        public IEnumerable<Violation> CheckComponentPortIsRealized(IComponentPort element, IValidationContext context)
        {
            if (!element.QueryIncomingTraces(context.Index).Any(trace => trace is IPortRealization && trace.QuerySourceEnd().Is<IComponentPort>())
                && !(element.QueryBlockArchitecture() is IPhysicalArchitecture))
            {
                yield return Violation(element, $"{element.Describe()} is not realized by a component port.");
            }
        }

        /// <summary>
        /// TJ_LA_06: a component of the system analysis is realized by a logical component.
        /// </summary>
        /// <param name="element">the system component</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("TJ_LA_06")]
        public IEnumerable<Violation> CheckSystemComponentIsRealized(ISystemComponent element, IValidationContext context)
        {
            if (!element.QueryRealizingLogicalComponents(context.Index).Any()
                && JustificationHelpers.CountUnloadedSources<IComponentRealization, ILogicalComponent>(element, context.Index) == 0)
            {
                yield return Violation(element, $"{element.Describe()} is not realized by a logical component.");
            }
        }

        /// <summary>
        /// TJ_PA_01: a logical component without parts in it is realized by a physical component.
        /// </summary>
        /// <param name="element">the logical component</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("TJ_PA_01")]
        public IEnumerable<Violation> CheckLeafLogicalComponentIsRealized(ILogicalComponent element, IValidationContext context)
        {
            if (!element.QueryContainedParts(context.Index).Any()
                && element.CountUnloaded<IPart>(nameof(IComponent.OwnedFeatures)) == 0
                && !element.QueryRealizingPhysicalComponents(context.Index).Any()
                && JustificationHelpers.CountUnloadedSources<IComponentRealization, IPhysicalComponent>(element, context.Index) == 0)
            {
                yield return Violation(element, $"{element.Describe()} is not realized by a physical component.");
            }
        }

        /// <summary>
        /// TJ_PA_02: a logical component is realized by at most one physical component.
        /// </summary>
        /// <param name="element">the logical component</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("TJ_PA_02")]
        public IEnumerable<Violation> CheckLogicalComponentIsRealizedOnce(ILogicalComponent element, IValidationContext context)
        {
            var realizing = element.QueryRealizingPhysicalComponents(context.Index).ToList();
            var unloaded = JustificationHelpers.CountUnloadedSources<IComponentRealization, IPhysicalComponent>(element, context.Index);

            if (realizing.Count + unloaded > 1)
            {
                var names = realizing.Select(component => component.Describe()).Concat(Enumerable.Repeat("a physical component of a file that is not loaded", unloaded));

                yield return Violation(
                    element,
                    $"{element.Describe()} is realized by more than one physical component: {string.Join(", ", names)}.",
                    realizing.Distinct().ToArray<IAurigaElement>());
            }
        }

        /// <summary>
        /// TJ_PA_06: when interfaces are not carried over with the components, a physical component that
        /// realizes logical components uses, implements, provides or requires an interface of the logical
        /// architecture only when one of those logical components does.
        /// </summary>
        /// <param name="element">the physical component</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("TJ_PA_06")]
        public IEnumerable<Violation> CheckLogicalInterfacesComeFromRealizedComponents(IPhysicalComponent element, IValidationContext context)
        {
            if (context.Settings.TransitionInterfacesWithComponents)
            {
                yield break;
            }

            var realized = element.QueryRealizedLogicalComponents(context.Index).ToList();

            if (realized.Count == 0 && JustificationHelpers.CountUnloadedTargets<IComponentRealization, ILogicalComponent>(element, context.Index) == 0)
            {
                yield break;
            }

            // Capella cannot evaluate this rule for a component with an interface of a file that is not loaded
            if (JustificationHelpers.CountUnloadedInterfaces(element) > 0)
            {
                yield break;
            }

            var unjustified = JustificationHelpers.QueryAllInterfaces(element, context.Index)
                .Where(candidate => candidate.Container != null && candidate.QueryAncestors().OfType<IBlockArchitecture>().FirstOrDefault() is ILogicalArchitecture)
                .Where(candidate => !JustificationHelpers.QueryLogicalStakeholders(candidate, context.Index).Any(realized.Contains))
                .ToList();

            if (unjustified.Count > 0)
            {
                yield return Violation(
                    element,
                    $"{element.Describe()} uses, implements, provides or requires {string.Join(", ", unjustified.Select(candidate => candidate.Describe()))} of the logical architecture, which none of the logical components it realizes does.",
                    unjustified.Distinct().ToArray<IAurigaElement>());
            }
        }

        /// <summary>
        /// TJ_PA_07: when interfaces are carried over with the components, a physical component uses,
        /// implements, provides and requires interfaces of the physical architecture only.
        /// </summary>
        /// <param name="element">the physical component</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("TJ_PA_07")]
        public IEnumerable<Violation> CheckInterfacesAreOfPhysicalArchitecture(IPhysicalComponent element, IValidationContext context)
        {
            if (!context.Settings.TransitionInterfacesWithComponents)
            {
                yield break;
            }

            var foreign = JustificationHelpers.QueryAllInterfaces(element, context.Index).FirstOrDefault(candidate => !candidate.IsInside<IPhysicalArchitecture>());

            if (foreign != null)
            {
                yield return Violation(element, $"{element.Describe()} uses, implements, provides or requires {foreign.Describe()}, which is not defined in the physical architecture.", foreign);
            }
            else if (JustificationHelpers.CountUnloadedInterfaces(element) > 0)
            {
                // Capella has an empty interface, which is in no architecture, for the one of a file that is not loaded
                yield return Violation(element, $"{element.Describe()} uses, implements, provides or requires an interface of a file that is not loaded, which is not defined in the physical architecture.");
            }
        }

        /// <summary>
        /// TJ_PA_09: a physical artifact (component, link or port) that is directly in a physical component
        /// is realized by a configuration item.
        /// </summary>
        /// <param name="element">the physical artifact</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("TJ_PA_09")]
        public IEnumerable<Violation> CheckArtifactIsRealized(IAbstractPhysicalArtifact element, IValidationContext context)
        {
            if (element.Container is IPhysicalComponent
                && !context.Index.QueryReferencers<IPhysicalArtifactRealization>(element, nameof(IAbstractTrace.TargetElement)).Any())
            {
                yield return Violation(element, $"{element.Describe()} is not realized by a configuration item.");
            }
        }

        /// <summary>
        /// TJ_PA_10: a physical actor realizes a logical component.
        /// </summary>
        /// <param name="element">the physical component</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("TJ_PA_10")]
        public IEnumerable<Violation> CheckPhysicalActorRealizesLogicalActor(IPhysicalComponent element, IValidationContext context)
        {
            if (element.Actor
                && !element.QueryRealizedLogicalComponents(context.Index).Any()
                && JustificationHelpers.CountUnloadedTargets<IComponentRealization, ILogicalComponent>(element, context.Index) == 0)
            {
                yield return Violation(element, $"{element.Describe()} is an actor and does not realize a logical actor.");
            }
        }

        /// <summary>
        /// TJ_PA_11: when interfaces are carried over with the components, an interface of the logical
        /// architecture has an interface allocation that comes from an interface of the physical
        /// architecture.
        /// </summary>
        /// <param name="element">the interface</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("TJ_PA_11")]
        public IEnumerable<Violation> CheckLogicalInterfaceIsRealized(IInterface element, IValidationContext context)
        {
            if (!context.Settings.TransitionInterfacesWithComponents || !element.IsInside<ILogicalArchitecture>())
            {
                yield break;
            }

            if (!element.QueryIncomingTraces(context.Index).Any(trace => trace is IInterfaceAllocation && trace.SourceElement is IInterface source && source.IsInside<IPhysicalArchitecture>()))
            {
                yield return Violation(element, $"{element.Describe()} is not realized by an interface of the physical architecture.");
            }
        }

        /// <summary>
        /// TJ_SA_02: a component of the system analysis, other than the system, realizes an entity.
        /// </summary>
        /// <param name="element">the system component</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("TJ_SA_02")]
        public IEnumerable<Violation> CheckSystemComponentRealizesEntity(ISystemComponent element, IValidationContext context)
        {
            if (!element.IsRootComponent(context.Index)
                && !element.QueryRealizedEntities(context.Index).Any()
                && JustificationHelpers.CountUnloadedTargets<IComponentRealization, IEntity>(element, context.Index) == 0)
            {
                yield return Violation(element, $"{element.Describe()} does not realize an entity.");
            }
        }

        /// <summary>
        /// TJ_SA_03: an entity is realized by a component of the system analysis.
        /// </summary>
        /// <param name="element">the entity</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("TJ_SA_03")]
        public IEnumerable<Violation> CheckEntityIsRealized(IEntity element, IValidationContext context)
        {
            if (!element.QueryRealizingSystemComponents(context.Index).Any()
                && JustificationHelpers.CountUnloadedSources<IComponentRealization, ISystemComponent>(element, context.Index) == 0)
            {
                yield return Violation(element, $"{element.Describe()} is not realized by a system component.");
            }
        }
    }
}
