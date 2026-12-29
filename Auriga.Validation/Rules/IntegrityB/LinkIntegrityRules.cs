// ------------------------------------------------------------------------------------------------
// <copyright file="LinkIntegrityRules.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Rules.IntegrityB
{
    using System.Collections.Generic;
    using System.Linq;

    using Auriga.Core;
    using Auriga.Extensions;
    using Auriga.Model.Capellacore;
    using Auriga.Model.Cs;
    using Auriga.Model.Fa;
    using Auriga.Model.Modellingcore;
    using Auriga.Validation.Rules.Common;
    using Auriga.Validation.Rules.IntegrityA;

    /// <summary>
    /// The checks of the category <c>integrity</c> on traces and involvements: the ones that say the same
    /// thing twice, and the steps of a functional chain or a physical path that are not joined to the others.
    /// </summary>
    public sealed class LinkIntegrityRules : RuleChecker
    {
        /// <summary>
        /// I_26: no two traces of the same class go from the same element to the same element.
        /// </summary>
        /// <param name="element">the trace</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("I_26")]
        public IEnumerable<Violation> CheckTraceIsUnique(IAbstractTrace element, IValidationContext context)
        {
            var source = element.SourceElement;
            var target = element.TargetElement;

            if (source == null || target == null)
            {
                yield break;
            }

            var equivalents = context.Index.QueryReferencers<IAbstractTrace>(source, nameof(IAbstractTrace.SourceElement))
                .Where(other => other.GetType() == element.GetType() && ReferenceEquals(other.TargetElement, target))
                .Distinct()
                .ToList();

            // one result for the traces that are the same, on the first one that is validated: Capella skips
            // the others once the first is reported
            if (equivalents.Count > 1 && ReferenceEquals(context.QueryFirstValidated(equivalents), element))
            {
                yield return Violation(
                    element,
                    $"{equivalents.Count} traces of the class {element.GetType().Name} go from {source.Describe()} to {target.Describe()}.",
                    equivalents.Where(other => !ReferenceEquals(other, element)).ToArray<IAurigaElement>());
            }
        }

        /// <summary>
        /// I_27: a link of a functional chain has a step before it and a step after it.
        /// </summary>
        /// <param name="element">the link of the functional chain</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("I_27")]
        public IEnumerable<Violation> CheckChainLinkHasBothEnds(IFunctionalChainInvolvementLink element, IValidationContext context)
        {
            var hasSource = !element.QueryEnd(nameof(IFunctionalChainInvolvementLink.Source), element.Source).IsAbsent;
            var hasTarget = !element.QueryEnd(nameof(IFunctionalChainInvolvementLink.Target), element.Target).IsAbsent;

            if (!hasSource || !hasTarget)
            {
                var missing = hasSource ? "no step after it" : hasTarget ? "no step before it" : "no step before it and no step after it";

                yield return Violation(element, $"{DescribeStep(element)} has {missing}.");
            }
        }

        /// <summary>
        /// I_29: a step of a physical path that involves a physical link has a step before it and a step
        /// after it.
        /// </summary>
        /// <param name="element">the step of the physical path</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("I_29")]
        public IEnumerable<Violation> CheckLinkStepHasNeighbours(IPhysicalPathInvolvement element, IValidationContext context)
        {
            if (!element.QueryInvolvedEnd().Is<IPhysicalLink>())
            {
                yield break;
            }

            if (!element.QueryPreviousInvolvements(context.Index).Any())
            {
                yield return Violation(element, $"{DescribeStep(element)} involves a physical link and has no step before it.");
            }
            else if (element.NextInvolvements.Count == 0 && element.CountUnloaded(nameof(IPhysicalPathInvolvement.NextInvolvements)) == 0)
            {
                yield return Violation(element, $"{DescribeStep(element)} involves a physical link and has no step after it.");
            }
        }

        /// <summary>
        /// I_30: the steps that follow a step of a physical path are steps of the same path.
        /// </summary>
        /// <param name="element">the step of the physical path</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("I_30")]
        public IEnumerable<Violation> CheckNextStepsAreInSamePath(IPhysicalPathInvolvement element, IValidationContext context)
        {
            // the steps before it are steps of the same path by definition, so only the next ones can be wrong
            if (element is IPhysicalPathReference || element.Container == null)
            {
                yield break;
            }

            var elsewhere = element.NextInvolvements.Where(next => next != null && !ReferenceEquals(next.Container, element.Container)).ToList();

            // a next step in a file that is not loaded is in no path for Capella, so it is not in this one
            if (elsewhere.Count > 0 || element.CountUnloaded(nameof(IPhysicalPathInvolvement.NextInvolvements)) > 0)
            {
                yield return Violation(
                    element,
                    $"{DescribeStep(element)} is followed by a step that is not in {element.Container.Describe()}.",
                    elsewhere.ToArray<IAurigaElement>());
            }
        }

        /// <summary>
        /// I_40: an element does not involve the same element through more than one involvement. The steps
        /// of a functional chain and of a physical path may repeat.
        /// </summary>
        /// <param name="element">the involvement</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("I_40")]
        public IEnumerable<Violation> CheckInvolvementIsUnique(IInvolvement element, IValidationContext context)
        {
            var involver = element.QueryInvolver(context.Index);
            var involved = element.Involved;

            if (involver == null || involved == null)
            {
                yield break;
            }

            var equivalents = involver.QueryInvolvedInvolvements(context.Index)
                .Where(other => !(other is IFunctionalChainInvolvement) && !(other is IPhysicalPathInvolvement) && ReferenceEquals(other.Involved, involved))
                .ToList();

            // one result for the involvements that are the same, on the first one that is validated: Capella
            // skips the others once the first is reported
            var first = equivalents.Contains(element) ? context.QueryFirstValidated(equivalents) : equivalents.FirstOrDefault();

            if (equivalents.Count > 1 && (ReferenceEquals(first, element) || !equivalents.Contains(element)))
            {
                yield return Violation(
                    first!,
                    $"{involver.Describe()} involves {involved.Describe()} through {equivalents.Count} involvements.",
                    equivalents.Where(other => !ReferenceEquals(other, first)).ToArray<IAurigaElement>());
            }
        }

        /// <summary>
        /// Describes a step of a functional chain or a physical path for a message: the step, what it
        /// involves, and the chain or path it is in.
        /// </summary>
        /// <param name="step">the step</param>
        /// <returns>the description</returns>
        private static string DescribeStep(IInvolvement step)
        {
            var kind = step.Describe();
            var separator = kind.IndexOf(" without a name", System.StringComparison.Ordinal);
            var text = separator > 0 ? "The " + kind.Substring(0, separator).ToLowerInvariant() : kind;

            if (step.Involved != null)
            {
                text += $" of {step.Involved.Describe()}";
            }

            return step.Container == null ? text : $"{text} in {step.Container.Describe()}";
        }
    }
}
