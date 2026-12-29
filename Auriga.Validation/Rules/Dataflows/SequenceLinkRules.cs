// ------------------------------------------------------------------------------------------------
// <copyright file="SequenceLinkRules.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Rules.Dataflows
{
    using System.Collections.Generic;
    using System.Linq;

    using Auriga.Core;
    using Auriga.Extensions;
    using Auriga.Model.Fa;
    using Auriga.Validation.Rules.Common;

    /// <summary>
    /// The checks of the category <c>design/well-formedness/dataflows</c> on the sequence links and the
    /// control nodes of a functional chain.
    /// </summary>
    public sealed class SequenceLinkRules : RuleChecker
    {
        /// <summary>
        /// DWF_DF_15: between the involved functions just before and just after a sequence link there is an
        /// involvement link.
        /// </summary>
        /// <param name="element">the sequence link</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_DF_15")]
        public IEnumerable<Violation> CheckFunctionsOfLinkAreConnected(ISequenceLink element, IValidationContext context)
        {
            if (DataflowsHelpers.CanNameEnds(element) && element.QueryLinksBetweenClosestFunctions(context.Index).Count == 0)
            {
                yield return Violation(element, $"{DescribeLink(element)} has no involvement link between the functions before it and the functions after it.");
            }
        }

        /// <summary>
        /// DWF_DF_16: a sequence link has a condition with a text.
        /// </summary>
        /// <param name="element">the sequence link</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_DF_16")]
        public IEnumerable<Violation> CheckLinkHasCondition(ISequenceLink element, IValidationContext context)
        {
            if (DataflowsHelpers.CanNameEnds(element) && !DataflowsHelpers.HasText(element.Condition))
            {
                yield return Violation(element, $"{DescribeLink(element)} has no condition, or an empty one.");
            }
        }

        /// <summary>
        /// DWF_DF_17: a sequence link does not go from a control node straight to another control node. A
        /// control node of a file that is not loaded is a control node.
        /// </summary>
        /// <param name="element">the sequence link</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_DF_17")]
        public IEnumerable<Violation> CheckLinkIsNotBetweenControlNodes(ISequenceLink element, IValidationContext context)
        {
            if (element.QueryEnd(nameof(ISequenceLink.Source), element.Source).Is<IControlNode>()
                && element.QueryEnd(nameof(ISequenceLink.Target), element.Target).Is<IControlNode>())
            {
                var ends = new[] { element.Source, element.Target }.OfType<IAurigaElement>().ToArray();

                yield return Violation(element, "The sequence link goes from a control node to a control node, without an involved function between them.", ends);
            }
        }

        /// <summary>
        /// DWF_DF_18: a sequence link is associated with an involvement link when there is one between the
        /// involved functions just before and just after it. An involvement link of a file that is not
        /// loaded counts as one the sequence link is associated with.
        /// </summary>
        /// <param name="element">the sequence link</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_DF_18")]
        public IEnumerable<Violation> CheckLinkIsAssociated(ISequenceLink element, IValidationContext context)
        {
            if (element.Links.Count == 0
                && element.CountUnloaded(nameof(ISequenceLink.Links)) == 0
                && DataflowsHelpers.CanNameEnds(element)
                && element.QueryLinksBetweenClosestFunctions(context.Index).Count > 0)
            {
                yield return Violation(element, $"{DescribeLink(element)} is not associated with an involvement link, although there is one between the functions before it and the functions after it.");
            }
        }

        /// <summary>
        /// DWF_DF_19: an involvement link of a functional exchange that a sequence link is associated with
        /// goes from an involved function just before the sequence link to one just after it. A link in the
        /// opposite direction is left to DWF_DF_20.
        /// </summary>
        /// <param name="element">the sequence link</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_DF_19")]
        public IEnumerable<Violation> CheckAssociatedLinksAreConsistent(ISequenceLink element, IValidationContext context)
        {
            foreach (var (link, exchange, forward, backward) in QueryAssociatedExchangeLinks(element, context.Index))
            {
                if (!forward && !backward)
                {
                    yield return Violation(element, $"{DescribeLink(element)} is associated with the involvement of {DescribeExchange(exchange)}, which does not go from a function before the sequence link to a function after it.", link);
                }
            }
        }

        /// <summary>
        /// DWF_DF_20: an involvement link of a functional exchange that a sequence link is associated with
        /// does not go in the opposite direction: from an involved function just after the sequence link to
        /// one just before it.
        /// </summary>
        /// <param name="element">the sequence link</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_DF_20")]
        public IEnumerable<Violation> CheckAssociatedLinksAreNotOpposite(ISequenceLink element, IValidationContext context)
        {
            foreach (var (link, exchange, _, backward) in QueryAssociatedExchangeLinks(element, context.Index))
            {
                if (backward)
                {
                    yield return Violation(element, $"{DescribeLink(element)} is associated with the involvement of {DescribeExchange(exchange)}, which goes in the opposite direction.", link);
                }
            }
        }

        /// <summary>
        /// DWF_DF_21: a control node has an incoming and an outgoing sequence link, and at least two of one of
        /// them.
        /// </summary>
        /// <param name="element">the control node</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_DF_21")]
        public IEnumerable<Violation> CheckControlNodeHasEnoughLinks(IControlNode element, IValidationContext context)
        {
            var incoming = element.QueryIncomingSequenceLinks(context.Index).Count();
            var outgoing = element.QueryOutgoingSequenceLinks(context.Index).Count();

            var problem = (incoming, outgoing) switch
            {
                (0, 0) => "has no sequence link",
                (0, _) => "has no incoming sequence link",
                (_, 0) => "has no outgoing sequence link",
                (1, 1) => "has one incoming and one outgoing sequence link; it needs at least two of one of them",
                _ => null,
            };

            if (problem != null)
            {
                yield return Violation(element, $"The control node {problem}.");
            }
        }

        /// <summary>
        /// The involvement links of functional exchanges that a sequence link is associated with, and how
        /// each lies with respect to the involved functions just before and just after the sequence link. A
        /// functional exchange of a file that is not loaded counts; none are given when Capella cannot name
        /// the ends of the sequence link, as its check fails then.
        /// </summary>
        /// <param name="element">the sequence link</param>
        /// <param name="index">the index of the model</param>
        /// <returns>
        /// for each link its functional exchange, or <c>null</c> when that is in a file that is not loaded,
        /// whether it goes from a function before the sequence link to one after it, and whether it goes from
        /// one after it to one before it
        /// </returns>
        private static List<(IFunctionalChainInvolvementLink Link, IFunctionalExchange? Exchange, bool Forward, bool Backward)> QueryAssociatedExchangeLinks(ISequenceLink element, IModelIndex index)
        {
            var result = new List<(IFunctionalChainInvolvementLink, IFunctionalExchange?, bool, bool)>();

            if (element.Links.Count == 0 || !DataflowsHelpers.CanNameEnds(element))
            {
                return result;
            }

            var before = element.QueryClosestSourceFunctions(index);
            var after = element.QueryClosestTargetFunctions(index);

            foreach (var link in element.Links)
            {
                var involved = link == null ? default : link.QueryInvolvedEnd();

                if (link != null && involved.Is<IFunctionalExchange>())
                {
                    var forward = Has(before, link.Source) && Has(after, link.Target);
                    var backward = Has(before, link.Target) && Has(after, link.Source);

                    result.Add((link, involved.Element as IFunctionalExchange, forward, backward));
                }
            }

            return result;
        }

        /// <summary>
        /// Tells whether an involved function is one of a set.
        /// </summary>
        /// <param name="functions">the set</param>
        /// <param name="function">the involvement of the function, or <c>null</c></param>
        /// <returns>whether the set has it</returns>
        private static bool Has(HashSet<IFunctionalChainInvolvementFunction> functions, IFunctionalChainInvolvementFunction? function)
        {
            return function != null && functions.Contains(function);
        }

        /// <summary>
        /// Describes a sequence link by its ends, as a sequence link has no name.
        /// </summary>
        /// <param name="link">the sequence link</param>
        /// <returns>the description</returns>
        private static string DescribeLink(ISequenceLink link)
        {
            var source = DataflowsHelpers.DescribeEnd(link, nameof(ISequenceLink.Source), link.Source);
            var target = DataflowsHelpers.DescribeEnd(link, nameof(ISequenceLink.Target), link.Target);

            return $"The sequence link from {source} to {target}";
        }

        /// <summary>
        /// Describes the functional exchange of an involvement link for a message.
        /// </summary>
        /// <param name="exchange">the functional exchange, or <c>null</c> when it is in a file that is not loaded</param>
        /// <returns>the description</returns>
        private static string DescribeExchange(IFunctionalExchange? exchange)
        {
            return exchange == null ? "a functional exchange of a file that is not loaded" : exchange.Describe();
        }
    }
}
