// ------------------------------------------------------------------------------------------------
// <copyright file="ComponentCompositionRules.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Rules.ComponentsB
{
    using System.Collections.Generic;
    using System.Linq;

    using Auriga.Extensions;
    using Auriga.Model.Cs;
    using Auriga.Model.Ctx;
    using Auriga.Model.Oa;
    using Auriga.Validation.Rules.Common;
    using Auriga.Validation.Rules.ComponentsA;

    /// <summary>
    /// The checks of the category <c>design/well-formedness/components</c> on how components are composed:
    /// which components may be decomposed, the root component of an architecture, humans and actors among
    /// the operational entities, and the parts that stand for a component.
    /// </summary>
    public sealed class ComponentCompositionRules : RuleChecker
    {
        /// <summary>
        /// DWF_DC_36: an operational actor, and at the other levels a human component, is not decomposed: it
        /// holds no component, no part and no package of components.
        /// </summary>
        /// <param name="element">the component</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_DC_36")]
        public IEnumerable<Violation> CheckActorOrHumanIsNotDecomposed(IComponent element, IValidationContext context)
        {
            var isOperationalActor = element is IEntity && element.Actor;
            var isHuman = !(element is IEntity) && element.Human;

            if (!isOperationalActor && !isHuman)
            {
                yield break;
            }

            if (element.HoldsComponentsOrPackages() || element.QueryContainedParts(context.Index).Any())
            {
                var reason = isOperationalActor ? "an operational actor" : "human";

                yield return Violation(element, $"{element.Describe()} is {reason} and is decomposed: it holds no component, part or package of components.");
            }
        }

        /// <summary>
        /// DWF_DC_37: the system of the system analysis is not decomposed: it defines no component below
        /// itself and holds no part.
        /// </summary>
        /// <param name="element">the component of the system analysis</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_DC_37")]
        public IEnumerable<Violation> CheckSystemIsNotDecomposed(ISystemComponent element, IValidationContext context)
        {
            if (!element.IsRootComponent(context.Index))
            {
                yield break;
            }

            if (element.DefinesSubComponents() || element.QueryContainedParts(context.Index).Any())
            {
                yield return Violation(element, $"{element.Describe()} is the system of the system analysis and is decomposed: the system is one component at this level.");
            }
        }

        /// <summary>
        /// DWF_DC_38: the package of components of an architecture holds exactly one component that is not an
        /// actor: the root component. An architecture whose package is missing or empty is not reported, as
        /// Capella cannot check it.
        /// </summary>
        /// <param name="element">the architecture</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_DC_38")]
        public IEnumerable<Violation> CheckArchitectureHasOneRootComponent(IComponentArchitecture element, IValidationContext context)
        {
            var components = element.QueryComponentPkg()?.QueryContainedElements().OfType<IComponent>().ToArray();

            if (components == null || components.Length == 0)
            {
                yield break;
            }

            var roots = components.Where(component => !component.Actor).ToArray();

            if (roots.Length > 1)
            {
                yield return Violation(element, $"{element.Describe()} has {roots.Length} root components: an architecture has exactly one.", roots);
            }
            else if (roots.Length == 0)
            {
                yield return Violation(element, $"{element.Describe()} has no root component: an architecture has exactly one.");
            }
        }

        /// <summary>
        /// DWF_DC_40: an operational entity that is not an actor is not human.
        /// </summary>
        /// <param name="element">the operational entity</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_DC_40")]
        public IEnumerable<Violation> CheckEntityIsNotHuman(IEntity element, IValidationContext context)
        {
            if (element.Human && !element.Actor)
            {
                yield return Violation(element, $"{element.Describe()} is human and is not an actor: only an operational actor is human.");
            }
        }

        /// <summary>
        /// DWF_DC_41: an operational actor is human.
        /// </summary>
        /// <param name="element">the operational entity</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_DC_41")]
        public IEnumerable<Violation> CheckOperationalActorIsHuman(IEntity element, IValidationContext context)
        {
            if (element.Actor && !element.Human)
            {
                yield return Violation(element, $"{element.Describe()} is an operational actor and is not human.");
            }
        }

        /// <summary>
        /// DWF_DC_42: at least one part has the component as its type.
        /// </summary>
        /// <param name="element">the component</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_DC_42")]
        public IEnumerable<Violation> CheckComponentHasPart(IComponent element, IValidationContext context)
        {
            if (!element.QueryRepresentingParts(context.Index).Any())
            {
                yield return Violation(element, $"{element.Describe()} has no part that stands for it.");
            }
        }
    }
}
