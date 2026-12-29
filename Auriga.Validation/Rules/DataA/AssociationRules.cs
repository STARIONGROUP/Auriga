// ------------------------------------------------------------------------------------------------
// <copyright file="AssociationRules.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Rules.DataA
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    using Auriga.Core;
    using Auriga.Extensions;
    using Auriga.Model.Information;
    using Auriga.Validation.Rules.Common;

    /// <summary>
    /// The checks of the category <c>design/well-formedness/data</c> for associations: their ends, the
    /// aggregation kind of those ends and their multiplicity.
    /// </summary>
    public sealed class AssociationRules : RuleChecker
    {
        /// <summary>
        /// DWF_D_04: in a composition, the end at the side of the whole has a multiplicity of 0..1 or 1..1.
        /// An end in a file that is not loaded is an end without a multiplicity.
        /// </summary>
        /// <param name="element">the association</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_D_04")]
        public IEnumerable<Violation> CheckCompositionMultiplicity(IAssociation element, IValidationContext context)
        {
            var members = element.QueryMembers();

            if (!members.Exists(member => member.AggregationKindOrDefault() == AggregationKind.COMPOSITION))
            {
                yield break;
            }

            foreach (var member in members.Where(member => member.AggregationKindOrDefault() != AggregationKind.COMPOSITION))
            {
                var minimum = DataAHelpers.DescribeCardinality(member.OwnedMinCard, context.Index);
                var maximum = DataAHelpers.DescribeCardinality(member.OwnedMaxCard, context.Index);

                if (minimum != null && maximum != null && !(IsText(minimum, "0", "1") && IsText(maximum, "1")))
                {
                    yield return Violation(element, $"{element.Describe()} is a composition, but its end {member.Describe()} has the multiplicity {{{minimum},{maximum}}} and not {{0,1}} or {{1,1}}.", member);

                    // only the first such end is reported
                    yield break;
                }
            }

            // Capella keeps an empty end for one in a file that is not loaded: no composition, no multiplicity
            if (DataAHelpers.CountUnloadedMembers(element) > 0)
            {
                yield return Violation(element, $"{element.Describe()} is a composition, but an end of it that is in a file that is not loaded has the multiplicity {{,}} and not {{0,1}} or {{1,1}}.");
            }
        }

        /// <summary>
        /// DWF_D_05: no end of an association has a primitive class or collection as its type.
        /// </summary>
        /// <param name="element">the association</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_D_05")]
        public IEnumerable<Violation> CheckEndsAreNotPrimitive(IAssociation element, IValidationContext context)
        {
            var primitives = element.NavigableMembers.Concat(element.OwnedMembers)
                .Where(member => member != null && DataAHelpers.IsPrimitive(member.AbstractType))
                .Select(member => (IAurigaElement)member.AbstractType)
                .ToList();

            if (primitives.Count > 0)
            {
                yield return Violation(element, $"{element.Describe()} has an end with a primitive type: {string.Join(", ", primitives.Select(primitive => primitive.Describe()))}.", primitives.ToArray());
            }
        }

        /// <summary>
        /// DWF_D_10: an end that an association owns and that is an aggregation or a composition is navigable.
        /// </summary>
        /// <param name="element">the association</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_D_10")]
        public IEnumerable<Violation> CheckAggregationIsNavigable(IAssociation element, IValidationContext context)
        {
            foreach (var member in element.OwnedMembers.Where(member => member != null))
            {
                var kind = member.AggregationKindOrDefault();

                if ((kind == AggregationKind.COMPOSITION || kind == AggregationKind.AGGREGATION) && !element.NavigableMembers.Contains(member))
                {
                    yield return Violation(element, $"{member.Describe()} is an aggregation or a composition, but is not a navigable end of {element.Describe()}.", member);
                }
            }
        }

        /// <summary>
        /// DWF_D_11: an association has an end whose aggregation kind is association.
        /// </summary>
        /// <param name="element">the association</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_D_11")]
        public IEnumerable<Violation> CheckAssociationHasPlainEnd(IAssociation element, IValidationContext context)
        {
            if (!element.QueryMembers().Exists(member => member.AggregationKindOrDefault() == AggregationKind.ASSOCIATION))
            {
                yield return Violation(element, $"{element.Describe()} has no end with the aggregation kind association.");
            }
        }

        /// <summary>
        /// DWF_D_14: an association has two ends or more. An end in a file that is not loaded counts.
        /// </summary>
        /// <param name="element">the association</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_D_14")]
        public IEnumerable<Violation> CheckAssociationHasTwoEnds(IAssociation element, IValidationContext context)
        {
            if (element.OwnedMembers.Count + element.NavigableMembers.Count + DataAHelpers.CountUnloadedMembers(element) < 2)
            {
                yield return Violation(element, $"{element.Describe()} has fewer than two ends.");
            }
        }

        /// <summary>
        /// DWF_D_29: every end of an association has an aggregation kind. An end in a file that is not
        /// loaded has none, as far as can be read.
        /// </summary>
        /// <param name="element">the association</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_D_29")]
        public IEnumerable<Violation> CheckEndsHaveAggregationKind(IAssociation element, IValidationContext context)
        {
            var unset = element.OwnedMembers.Concat(element.NavigableMembers)
                .Where(member => member != null && member.AggregationKindOrDefault() == AggregationKind.UNSET)
                .Cast<IAurigaElement>()
                .ToList();

            var unloaded = DataAHelpers.CountUnloadedMembers(element);
            var descriptions = unset.Select(member => member.Describe()).ToList();

            if (unloaded > 0)
            {
                descriptions.Add($"{unloaded} end(s) in a file that is not loaded");
            }

            if (descriptions.Count > 0)
            {
                yield return Violation(element, $"{element.Describe()} has an end without an aggregation kind: {string.Join(", ", descriptions)}.", unset.ToArray());
            }
        }

        /// <summary>
        /// Tells whether a text is one of a few texts, whatever the case of the letters.
        /// </summary>
        /// <param name="text">the text</param>
        /// <param name="expected">the texts it may be</param>
        /// <returns>whether the text is one of them</returns>
        private static bool IsText(string text, params string[] expected)
        {
            return expected.Any(candidate => string.Equals(text, candidate, StringComparison.OrdinalIgnoreCase));
        }
    }
}
