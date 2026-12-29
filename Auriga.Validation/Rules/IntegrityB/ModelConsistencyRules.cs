// ------------------------------------------------------------------------------------------------
// <copyright file="ModelConsistencyRules.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Rules.IntegrityB
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    using Auriga.Core;
    using Auriga.Extensions;
    using Auriga.Model.Capellacommon;
    using Auriga.Model.Capellacore;
    using Auriga.Model.Cs;
    using Auriga.Model.Ctx;
    using Auriga.Model.Fa;
    using Auriga.Model.Interaction;
    using Auriga.Model.La;
    using Auriga.Model.Modellingcore;
    using Auriga.Model.Pa;
    using Auriga.Validation.Rules.Common;
    using Auriga.Validation.Rules.IntegrityA;

    /// <summary>
    /// The checks of the category <c>integrity</c> on elements that should agree with each other: the names
    /// of functional exchanges that share a port, a constraint and the elements that use it, and a human or
    /// non-human component and the components it specializes or realizes.
    /// </summary>
    public sealed class ModelConsistencyRules : RuleChecker
    {
        /// <summary>
        /// I_35: the functional exchanges that share a port, directly or through other exchanges, have the
        /// same name.
        /// </summary>
        /// <param name="element">the functional exchange</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("I_35")]
        public IEnumerable<Violation> CheckExchangesOfPortHaveSameName(IFunctionalExchange element, IValidationContext context)
        {
            var group = IntegrityBHelpers.QueryExchangesJoinedByPorts(element, context.Index);

            // one result for the whole group, on the first exchange that is validated: Capella skips the
            // other exchanges once the first is looked at
            if (!ReferenceEquals(context.QueryFirstValidated(group), element))
            {
                yield break;
            }

            var names = group.Select(exchange => exchange.Name).Distinct(StringComparer.Ordinal).ToList();

            if (names.Count > 1)
            {
                yield return Violation(
                    element,
                    $"The functional exchanges that share a port with {element.Describe()} do not have the same name: {string.Join(", ", names.Select(name => name == null ? "no name" : $"'{name}'"))}.",
                    group.Where(exchange => !ReferenceEquals(exchange, element)).ToArray<IAurigaElement>());
            }
        }

        /// <summary>
        /// I_36: a constraint is used: it constrains an element, or it is the guard of a transition or an
        /// operand, the expression of an event, the exchange context of a sequence message, or a condition
        /// of a scenario or a capability.
        /// </summary>
        /// <param name="element">the constraint</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("I_36")]
        public IEnumerable<Violation> CheckConstraintIsUsed(IConstraint element, IValidationContext context)
        {
            if (element.ConstrainedElements.Count > 0
                || element.CountUnloaded(nameof(IAbstractConstraint.ConstrainedElements)) > 0
                || IsUsedAsConditionOrGuard(element, context.Index))
            {
                yield break;
            }

            var role = DescribeIntendedRole(element.Container);

            if (role == null)
            {
                yield return Violation(element, $"{element.Describe()} is not used: it constrains no element.");
            }
            else
            {
                yield return Violation(element, $"{element.Describe()} is not used: it constrains no element and is not {role} of {element.Container!.Describe()}, which holds it.", element.Container!);
            }
        }

        /// <summary>
        /// I_41: a system, logical or physical component that stands for a human specializes human
        /// components only, and one that does not specializes none.
        /// </summary>
        /// <param name="element">the component</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("I_41")]
        public IEnumerable<Violation> CheckSpecializedComponentsAreAsHuman(IComponent element, IValidationContext context)
        {
            if (!HasChoiceOfRelatedComponents(element))
            {
                yield break;
            }

            var supers = element.QuerySuperGeneralizations(context.Index)
                .Select(generalization => generalization.QueryEnd(nameof(IGeneralization.Super), generalization.Super))
                .Where(end => !end.IsAbsent);

            if (HasOtherNature(element, supers))
            {
                yield return Violation(element, $"{element.Describe()} is {DescribeNature(element.Human)} and specializes a component that is {DescribeNature(!element.Human)}.");
            }
        }

        /// <summary>
        /// I_42: a system, logical or physical component that stands for a human realizes human components
        /// only, and one that does not realizes none. A system component is compared with the entities it
        /// realizes.
        /// </summary>
        /// <param name="element">the component</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("I_42")]
        public IEnumerable<Violation> CheckRealizedComponentsAreAsHuman(IComponent element, IValidationContext context)
        {
            if (!HasChoiceOfRelatedComponents(element))
            {
                yield break;
            }

            var realized = element.QueryOutgoingTraces(context.Index)
                .OfType<IComponentRealization>()
                .Select(realization => realization.QueryTargetEnd())
                .Where(end => end.Is<IComponent>());

            if (element is ISystemComponent)
            {
                realized = realized.Where(end => end.Is<Auriga.Model.Oa.IEntity>());
            }

            if (HasOtherNature(element, realized))
            {
                yield return Violation(element, $"{element.Describe()} is {DescribeNature(element.Human)} and realizes a component that is {DescribeNature(!element.Human)}.");
            }
        }

        /// <summary>
        /// Tells whether a component is of a class for which Capella offers a choice of components to
        /// specialize and to realize; the two rules on human components follow that choice.
        /// </summary>
        /// <param name="component">the component</param>
        /// <returns>whether the component is a system, logical or physical component</returns>
        private static bool HasChoiceOfRelatedComponents(IComponent component)
        {
            return component is ISystemComponent || component is ILogicalComponent || component is IPhysicalComponent;
        }

        /// <summary>
        /// Tells whether one of the components a component is related to is human where the component is
        /// not, or the other way around. The search stops at an element that is not a component, where
        /// Capella fails.
        /// </summary>
        /// <param name="component">the component</param>
        /// <param name="related">the ends of the references to the related components</param>
        /// <returns>whether a related component differs</returns>
        private static bool HasOtherNature(IComponent component, IEnumerable<ReferenceEnd> related)
        {
            foreach (var end in related)
            {
                var isHuman = IntegrityBHelpers.QueryIsHuman(end);

                if (isHuman == null)
                {
                    return false;
                }

                if (isHuman.Value != component.Human)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Says whether a component stands for a human.
        /// </summary>
        /// <param name="isHuman">whether the component is human</param>
        /// <returns>the words for a message</returns>
        private static string DescribeNature(bool isHuman)
        {
            return isHuman ? "human" : "not human";
        }

        /// <summary>
        /// Tells whether an element names a constraint as its guard, expression, exchange context or
        /// condition.
        /// </summary>
        /// <param name="constraint">the constraint</param>
        /// <param name="index">the index of the model</param>
        /// <returns>whether the constraint is used that way</returns>
        private static bool IsUsedAsConditionOrGuard(IConstraint constraint, IModelIndex index)
        {
            return index.QueryReferencers<IStateTransition>(constraint, nameof(IStateTransition.Guard)).Any()
                   || index.QueryReferencers<IStateEvent>(constraint, nameof(IStateEvent.Expression)).Any()
                   || index.QueryReferencers<ISequenceMessage>(constraint, nameof(ISequenceMessage.ExchangeContext)).Any()
                   || index.QueryReferencers<IScenario>(constraint, nameof(IScenario.PreCondition)).Any()
                   || index.QueryReferencers<IScenario>(constraint, nameof(IScenario.PostCondition)).Any()
                   || index.QueryReferencers<IAbstractCapability>(constraint, nameof(IAbstractCapability.PreCondition)).Any()
                   || index.QueryReferencers<IAbstractCapability>(constraint, nameof(IAbstractCapability.PostCondition)).Any()
                   || index.QueryReferencers<IInteractionOperand>(constraint, nameof(IInteractionOperand.Guard)).Any();
        }

        /// <summary>
        /// Says what a constraint is probably meant to be, from the element that holds it.
        /// </summary>
        /// <param name="container">the element that holds the constraint, or <c>null</c></param>
        /// <returns>the role, or <c>null</c> when the container suggests none</returns>
        private static string? DescribeIntendedRole(IAurigaElement? container)
        {
            switch (container)
            {
                case IStateTransition _:
                case IInteractionOperand _:
                    return "the guard";
                case IStateEvent _:
                    return "the expression";
                case ISequenceMessage _:
                    return "the exchange context";
                case IScenario _:
                case IAbstractCapability _:
                    return "a condition";
                default:
                    return null;
            }
        }
    }
}
