// ------------------------------------------------------------------------------------------------
// <copyright file="FunctionalChainRules.cs" company="Starion Group S.A.">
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
    /// The checks of the category <c>design/well-formedness/dataflows</c> on functional chains and their
    /// involvements.
    /// </summary>
    public sealed class FunctionalChainRules : RuleChecker
    {
        /// <summary>
        /// Names, in a message, an element that is in a file that is not loaded.
        /// </summary>
        private const string UnloadedElement = "an element of a file that is not loaded";

        /// <summary>
        /// DWF_DF_03: a functional chain has involvements, they are valid, the exchanges it involves hang
        /// together, and it has no cycle. Only the first of these that fails is reported.
        /// </summary>
        /// <param name="element">the functional chain</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_DF_03")]
        public IEnumerable<Violation> CheckChainIsValid(IFunctionalChain element, IValidationContext context)
        {
            var index = context.Index;

            if (element.OwnedFunctionalChainInvolvements.Count == 0)
            {
                yield return Violation(element, $"{element.Describe()} involves nothing.");
                yield break;
            }

            var invalid = element.OwnedFunctionalChainInvolvements
                .Select(involvement => (Involvement: involvement, Problem: DataflowsHelpers.DescribeProblem(involvement, index)))
                .Where(candidate => candidate.Problem != null)
                .ToList();

            if (invalid.Count > 0)
            {
                var problems = string.Join("; ", invalid.Select(candidate => $"{DescribeInvolvement(candidate.Involvement)}: {candidate.Problem}"));

                yield return Violation(element, $"{element.Describe()} has {invalid.Count} invalid involvement(s): {problems}.", invalid.Select(candidate => (IAurigaElement)candidate.Involvement).ToArray());
            }
            else if (!DataflowsHelpers.IsWellFormed(element, index))
            {
                yield return Violation(element, $"{element.Describe()} is not well formed: the functional exchanges it involves, with those of the chains it refers to, do not connect all its functions, or one of those chains has an invalid involvement.");
            }
            else if (DataflowsHelpers.ContainsCycle(element))
            {
                yield return Violation(element, $"{element.Describe()} contains a cycle.");
            }
        }

        /// <summary>
        /// DWF_DF_04: an involvement of a functional chain involves the kind of element that goes with it: a
        /// reference a functional chain, a link a functional exchange or a function, and the involvement of a
        /// function a function. An element of a file that is not loaded is of the class the model gives for
        /// it.
        /// </summary>
        /// <param name="element">the involvement</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_DF_04")]
        public IEnumerable<Violation> CheckInvolvementInvolvesTheRightKind(IFunctionalChainInvolvement element, IValidationContext context)
        {
            var involved = element.QueryInvolvedEnd();

            var expected = element switch
            {
                IFunctionalChainReference => involved.Is<IFunctionalChain>() ? null : "a functional chain",
                IFunctionalChainInvolvementLink => involved.Is<IFunctionalExchange>() || involved.Is<IAbstractFunction>() ? null : "a functional exchange or a function",
                IFunctionalChainInvolvementFunction => involved.Is<IAbstractFunction>() ? null : "a function",
                _ => null,
            };

            if (expected != null)
            {
                var found = involved.Element?.Describe() ?? (involved.IsUnloaded ? UnloadedElement : "nothing");

                yield return Violation(element, $"{element.Describe()} involves {found}; it has to involve {expected}.");
            }
        }

        /// <summary>
        /// DWF_DF_05: every state or mode a functional chain is available in is one in which at least one of
        /// the functions it involves is available. A state of a file that is not loaded is never one of
        /// those.
        /// </summary>
        /// <param name="element">the functional chain</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_DF_05")]
        public IEnumerable<Violation> CheckChainStatesAreThoseOfItsFunctions(IFunctionalChain element, IValidationContext context)
        {
            var ofFunctions = element.QueryInvolvedFunctions(context.Index).SelectMany(function => function.AvailableInStates).ToList();
            var missing = element.AvailableInStates.Where(state => state != null && !ofFunctions.Contains(state)).Distinct().ToList();
            var unloaded = element.CountUnloaded(nameof(IFunctionalChain.AvailableInStates));

            if (missing.Count > 0 || unloaded > 0)
            {
                var names = string.Join(", ", missing.Select(state => state.Describe()).Concat(Enumerable.Repeat("a state of a file that is not loaded", unloaded)));

                yield return Violation(element, $"{element.Describe()} is available in {names}, in which none of the functions it involves is available.", missing.Cast<IAurigaElement>().ToArray());
            }
        }

        /// <summary>
        /// DWF_DF_14: the exchange items of an involvement link are exchange items of the functional exchange
        /// it involves. A functional exchange of a file that is not loaded has no exchange items, and an
        /// exchange item of such a file is never one of the functional exchange.
        /// </summary>
        /// <param name="element">the involvement link</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_DF_14")]
        public IEnumerable<Violation> CheckLinkItemsAreThoseOfItsExchange(IFunctionalChainInvolvementLink element, IValidationContext context)
        {
            var involved = element.QueryInvolvedEnd();

            if (!involved.Is<IFunctionalExchange>())
            {
                yield break;
            }

            var exchange = involved.Element as IFunctionalExchange;
            var foreign = element.ExchangedItems.Where(item => item != null && (exchange == null || !exchange.ExchangedItems.Contains(item))).Distinct().ToList();
            var unloaded = element.CountUnloaded(nameof(IFunctionalChainInvolvementLink.ExchangedItems));

            if (foreign.Count > 0 || unloaded > 0)
            {
                var names = string.Join(", ", foreign.Select(item => item.Describe()).Concat(Enumerable.Repeat("an exchange item of a file that is not loaded", unloaded)));
                var related = foreign.Cast<IAurigaElement>().ToList();

                if (exchange != null)
                {
                    related.Add(exchange);
                }

                yield return Violation(element, $"{element.Describe()} carries {names}, which {exchange?.Describe() ?? "its functional exchange, of a file that is not loaded,"} does not carry.", related.ToArray());
            }
        }

        /// <summary>
        /// Describes an involvement by what it involves, as an involvement has no name of its own.
        /// </summary>
        /// <param name="involvement">the involvement</param>
        /// <returns>the description</returns>
        private static string DescribeInvolvement(IFunctionalChainInvolvement involvement)
        {
            var involved = involvement.QueryInvolvedEnd();

            if (involved.Element != null)
            {
                return $"the involvement of {involved.Element.Describe()}";
            }

            return involved.IsUnloaded ? $"the involvement of {UnloadedElement}" : "an involvement";
        }
    }
}
