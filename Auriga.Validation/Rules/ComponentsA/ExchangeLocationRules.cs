// ------------------------------------------------------------------------------------------------
// <copyright file="ExchangeLocationRules.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Rules.ComponentsA
{
    using System.Collections.Generic;
    using System.Linq;

    using Auriga.Extensions;
    using Auriga.Model.Cs;
    using Auriga.Model.Fa;
    using Auriga.Validation.Rules.Common;

    /// <summary>
    /// The checks of the category <c>design/well-formedness/components</c> on where a component exchange or
    /// a physical link is: between which parts, and in which container.
    /// </summary>
    public sealed class ExchangeLocationRules : RuleChecker
    {
        /// <summary>
        /// DWF_DC_16: a component exchange of the logical or physical architecture does not cross the border
        /// of a component, unless delegations and an exchange between the components around its ends cover
        /// it. Delegations themselves, and projects that reuse components, are not judged.
        /// </summary>
        /// <param name="element">the component exchange</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_DC_16")]
        public IEnumerable<Violation> CheckExchangeKeepsEncapsulation(IComponentExchange element, IValidationContext context)
        {
            var index = context.Index;

            if (element.Kind == ComponentExchangeKind.DELEGATION || !IsInLogicalOrPhysicalLayer(element) || element.IsInProjectWithReusableComponents())
            {
                yield break;
            }

            var sourcePart = element.QuerySourcePart(index) ?? element.Source.QueryComponentOfExchangeEnd()?.QueryRepresentingParts(index).FirstOrDefault();
            var targetPart = element.QueryTargetPart(index) ?? element.Target.QueryComponentOfExchangeEnd()?.QueryRepresentingParts(index).FirstOrDefault();

            if (sourcePart == null || targetPart == null || ComponentsAHelpers.AreSiblings(sourcePart, targetPart, index))
            {
                yield break;
            }

            if (!ComponentsAHelpers.IsExchangeCoveredByDelegations(sourcePart, targetPart, element.QuerySourcePort(index), element.QueryTargetPort(index), index))
            {
                yield return Violation(
                    element,
                    $"{element.Describe()} connects {sourcePart.Describe()} and {targetPart.Describe()}, which are not side by side, without delegations up to an exchange between the components around them.",
                    sourcePart,
                    targetPart);
            }
        }

        /// <summary>
        /// DWF_DC_18: a component exchange is held by the component or the package where its two ends meet.
        /// </summary>
        /// <param name="element">the component exchange</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_DC_18")]
        public IEnumerable<Violation> CheckExchangeIsInCommonAncestor(IComponentExchange element, IValidationContext context)
        {
            var expected = element.QueryExpectedContainer(context.Index);

            if (expected != null && !ReferenceEquals(expected, element.Container))
            {
                yield return Violation(element, $"{element.Describe()} is not in {expected.Describe()}, where its source and its target meet.", expected);
            }
        }

        /// <summary>
        /// DWF_DC_19: a physical link is held by the component or the package where its two ends meet.
        /// </summary>
        /// <param name="element">the physical link</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_DC_19")]
        public IEnumerable<Violation> CheckLinkIsInCommonAncestor(IPhysicalLink element, IValidationContext context)
        {
            var expected = element.QueryExpectedContainer(context.Index);

            if (expected != null && !ReferenceEquals(expected, element.Container))
            {
                yield return Violation(element, $"{element.Describe()} is not in {expected.Describe()}, where its source and its target meet.", expected);
            }
        }

        /// <summary>
        /// Tells whether an exchange is in the logical or in the physical architecture, or in a logical or a
        /// physical component.
        /// </summary>
        /// <param name="exchange">the component exchange</param>
        /// <returns>whether the exchange is of one of those two levels</returns>
        private static bool IsInLogicalOrPhysicalLayer(IComponentExchange exchange)
        {
            return exchange.IsInLogicalLevel() || exchange.IsInPhysicalLevel();
        }
    }
}
