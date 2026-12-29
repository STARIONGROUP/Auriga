// ------------------------------------------------------------------------------------------------
// <copyright file="QualityRules.cs" company="Starion Group S.A.">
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
    using Auriga.Model.Capellacore;
    using Auriga.Model.Cs;
    using Auriga.Model.Fa;
    using Auriga.Validation.Rules.Common;

    /// <summary>
    /// The checks of the category <c>quality</c>: whether the texts that document an element are filled in.
    /// </summary>
    public sealed class QualityRules : RuleChecker
    {
        /// <summary>
        /// Q_01: a function, a component, a functional exchange and a component exchange have a summary.
        /// </summary>
        /// <param name="element">the element</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("Q_01")]
        public IEnumerable<Violation> CheckSummaryIsGiven(ICapellaElement element, IValidationContext context)
        {
            if (NeedsDocumentation(element) && string.IsNullOrEmpty(element.Summary))
            {
                yield return Violation(element, $"{element.Describe()} has no summary.");
            }
        }

        /// <summary>
        /// Q_02: a function, a component, a functional exchange and a component exchange have a description.
        /// </summary>
        /// <param name="element">the element</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("Q_02")]
        public IEnumerable<Violation> CheckDescriptionIsGiven(ICapellaElement element, IValidationContext context)
        {
            if (NeedsDocumentation(element) && string.IsNullOrEmpty(element.Description))
            {
                yield return Violation(element, $"{element.Describe()} has no description.");
            }
        }

        /// <summary>
        /// Q_03: the review of an element is empty: there is no remark of a reviewer left to handle.
        /// </summary>
        /// <param name="element">the element</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("Q_03")]
        public IEnumerable<Violation> CheckReviewIsEmpty(ICapellaElement element, IValidationContext context)
        {
            if (element.Review != null && element.Review.Any(character => character > ' '))
            {
                yield return Violation(element, $"{element.Describe()} has a review that is not empty.");
            }
        }

        /// <summary>
        /// Tells whether an element is of a kind that has to be documented: a function, a component, a
        /// functional exchange or a component exchange.
        /// </summary>
        /// <param name="element">the element</param>
        /// <returns>whether the element has to be documented</returns>
        private static bool NeedsDocumentation(ICapellaElement element)
        {
            return element is IFunctionalExchange || element is IComponentExchange || element is IAbstractFunction || element is IComponent;
        }
    }
}
