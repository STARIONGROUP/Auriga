// ------------------------------------------------------------------------------------------------
// <copyright file="FunctionDataflowRules.cs" company="Starion Group S.A.">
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

    using Auriga.Extensions;
    using Auriga.Model.Fa;
    using Auriga.Validation.Rules.Common;

    /// <summary>
    /// The checks of the category <c>design/well-formedness/dataflows</c> on functions and functional
    /// exchanges: what a function that only routes data (duplicate, gather, route, select, split) may have,
    /// and where a functional exchange is stored.
    /// </summary>
    public sealed class FunctionDataflowRules : RuleChecker
    {
        /// <summary>
        /// DWF_DF_01: a duplicate, select or split function has at most one incoming exchange and at most
        /// one input port. A port of a file that is not loaded counts as a port.
        /// </summary>
        /// <param name="element">the function</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_DF_01")]
        public IEnumerable<Violation> CheckFunctionHasOneInput(IAbstractFunction element, IValidationContext context)
        {
            var kind = element.KindOrDefault();

            if (kind != FunctionKind.DUPLICATE && kind != FunctionKind.SPLIT && kind != FunctionKind.SELECT)
            {
                yield break;
            }

            if (element.QueryIncoming(context.Index).Skip(1).Any())
            {
                yield return Violation(element, $"{element.Describe()} is a {kind.DescribeKind()} function and has more than one incoming exchange.");
            }
            else if (element.Inputs.Count + element.CountUnloaded(nameof(IAbstractFunction.Inputs)) > 1)
            {
                yield return Violation(element, $"{element.Describe()} is a {kind.DescribeKind()} function and has more than one input port.");
            }
        }

        /// <summary>
        /// DWF_DF_02: a gather or route function has at most one outgoing exchange and at most one output
        /// port. A port of a file that is not loaded counts as a port.
        /// </summary>
        /// <param name="element">the function</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_DF_02")]
        public IEnumerable<Violation> CheckFunctionHasOneOutput(IAbstractFunction element, IValidationContext context)
        {
            var kind = element.KindOrDefault();

            if (kind != FunctionKind.GATHER && kind != FunctionKind.ROUTE)
            {
                yield break;
            }

            if (element.QueryOutgoing(context.Index).Skip(1).Any())
            {
                yield return Violation(element, $"{element.Describe()} is a {kind.DescribeKind()} function and has more than one outgoing exchange.");
            }
            else if (element.Outputs.Count + element.CountUnloaded(nameof(IAbstractFunction.Outputs)) > 1)
            {
                yield return Violation(element, $"{element.Describe()} is a {kind.DescribeKind()} function and has more than one output port.");
            }
        }

        /// <summary>
        /// DWF_DF_06: a functional exchange is stored in the nearest function that contains both the function
        /// it leaves and the function it arrives at.
        /// </summary>
        /// <param name="element">the functional exchange</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_DF_06")]
        public IEnumerable<Violation> CheckExchangeIsInCommonAncestor(IFunctionalExchange element, IValidationContext context)
        {
            var expected = DataflowsHelpers.QueryDefaultContainer(element);

            if (expected != null && !ReferenceEquals(expected, element.Container))
            {
                yield return Violation(element, $"{element.Describe()} is not stored in {expected.Describe()}, the nearest function that contains both its source and its target.", expected);
            }
        }

        /// <summary>
        /// DWF_DF_12: a duplicate, gather, route, select or split function has no sub-functions. A
        /// sub-function of a file that is not loaded counts as a sub-function.
        /// </summary>
        /// <param name="element">the function</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_DF_12")]
        public IEnumerable<Violation> CheckRoutingFunctionIsLeaf(IAbstractFunction element, IValidationContext context)
        {
            var kind = element.KindOrDefault();

            if (kind != FunctionKind.FUNCTION && (element.QuerySubFunctions(context.Index).Any() || DataflowsHelpers.HasUnloadedSubFunction(element)))
            {
                yield return Violation(element, $"{element.Describe()} is a {kind.DescribeKind()} function and has sub-functions.");
            }
        }
    }
}
