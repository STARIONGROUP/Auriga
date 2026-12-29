// ------------------------------------------------------------------------------------------------
// <copyright file="FunctionRealizationRules.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Rules.TransitionDataflows
{
    using System.Collections.Generic;
    using System.Linq;

    using Auriga.Extensions;
    using Auriga.Model.Ctx;
    using Auriga.Model.Fa;
    using Auriga.Model.La;
    using Auriga.Model.Modellingcore;
    using Auriga.Model.Oa;
    using Auriga.Model.Pa;
    using Auriga.Validation.Rules.Common;

    /// <summary>
    /// The checks of the category <c>transition/consistency/dataflows</c> on functions and on the functions
    /// of a functional chain: whether a function agrees with the function of the previous engineering level
    /// that it realizes.
    /// </summary>
    public sealed class FunctionRealizationRules : RuleChecker
    {
        /// <summary>
        /// TC_DF_03: a functional chain involvement that has a trace to an involvement of the previous level
        /// involves a function that realizes the function of that involvement, or a function inside one.
        /// </summary>
        /// <param name="element">the functional chain involvement</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("TC_DF_03")]
        public IEnumerable<Violation> CheckInvolvementInvolvesRealizingFunction(IFunctionalChainInvolvement element, IValidationContext context)
        {
            var index = context.Index;

            var involved = element.QueryEnd(nameof(IFunctionalChainInvolvement.Involved), element.Involved);

            if (!involved.Is<IAbstractFunction>())
            {
                yield break;
            }

            // A function in a file that is not loaded is in no function and is no function of the model.
            var function = involved.Element as IAbstractFunction;

            var traces = element.QueryOutgoingTraces(index).ToList();

            if (traces.Count == 0)
            {
                yield break;
            }

            var realizedFunctions = traces
                .Select(trace => trace.TargetElement)
                .OfType<IFunctionalChainInvolvement>()
                .Select(involvement => involvement.Involved)
                .OfType<IAbstractFunction>();

            if (function == null)
            {
                yield return Violation(
                    element,
                    $"{element.Describe()} realizes an involvement of the previous engineering level, but the function it involves is in a file that is not loaded, so that it neither realizes the function of that involvement nor is inside a function that does.");
            }
            else if (!realizedFunctions.Any(realized => TransitionDataflowsHelpers.IsInFunctionTracedTo(function, realized, index)))
            {
                yield return Violation(
                    element,
                    $"{element.Describe()} realizes an involvement of the previous engineering level, but {function.Describe()}, which it involves, neither realizes the function of that involvement nor is inside a function that does.",
                    function);
            }
        }

        /// <summary>
        /// TC_DF_08: a function has the same kind as a function it realizes.
        /// </summary>
        /// <param name="element">the function</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("TC_DF_08")]
        public IEnumerable<Violation> CheckFunctionHasKindOfRealizedFunction(IAbstractFunction element, IValidationContext context)
        {
            foreach (var realization in element.QueryOutgoingTraces(context.Index).OfType<IFunctionRealization>())
            {
                if (!(realization.SourceElement is IAbstractFunction realizing))
                {
                    continue;
                }

                if (realization.TargetElement is IAbstractFunction realized && realizing.KindOrDefault() != realized.KindOrDefault())
                {
                    yield return Violation(
                        element,
                        $"{realizing.Describe()} is of kind {realizing.KindOrDefault().DescribeKind()}, but {realized.Describe()}, which it realizes, is of kind {realized.KindOrDefault().DescribeKind()}.",
                        realized);

                    yield break;
                }

                // A function in a file that is not loaded has the kind that a function has when none is given.
                if (realizing.KindOrDefault() != FunctionKind.FUNCTION && realization.HasUnloadedTarget<IAbstractFunction>())
                {
                    yield return Violation(
                        element,
                        $"{realizing.Describe()} is of kind {realizing.KindOrDefault().DescribeKind()}, but it realizes a function of a file that is not loaded, which counts as of kind {FunctionKind.FUNCTION.DescribeKind()}.",
                        realization);

                    yield break;
                }
            }
        }

        /// <summary>
        /// TC_DF_09: only a function of the kind route or select has a condition.
        /// </summary>
        /// <param name="element">the function</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("TC_DF_09")]
        public IEnumerable<Violation> CheckOnlyRouteOrSelectFunctionHasCondition(IAbstractFunction element, IValidationContext context)
        {
            var kind = element.KindOrDefault();

            if (!string.IsNullOrEmpty(element.Condition) && kind != FunctionKind.ROUTE && kind != FunctionKind.SELECT)
            {
                yield return Violation(element, $"{element.Describe()} is of kind {kind.DescribeKind()} and has a condition; only a function of kind route or select can have one.");
            }
        }

        /// <summary>
        /// TC_DF_15: the root function of an engineering level realizes a function of the previous level, and
        /// is realized only by functions of the next level.
        /// </summary>
        /// <param name="element">the function</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("TC_DF_15")]
        public IEnumerable<Violation> CheckRootFunctionRealization(IAbstractFunction element, IValidationContext context)
        {
            var index = context.Index;
            var architecture = element.QueryBlockArchitecture();

            if (architecture == null || !ReferenceEquals(architecture.QueryRootFunction(), element))
            {
                yield break;
            }

            if (!RealizesPreviousLevel(element, index))
            {
                var expected = architecture.QueryPreviousArchitecture(index).QueryRootFunction();

                yield return expected == null
                    ? Violation(element, $"{element.Describe()}, the root function of its engineering level, does not realize the root function of the previous level, which does not exist.")
                    : Violation(element, $"{element.Describe()}, the root function of its engineering level, does not realize {expected.Describe()}, the root function of the previous level.", expected);

                yield break;
            }

            foreach (var realization in element.QueryIncomingTraces(index).OfType<IFunctionRealization>())
            {
                var realizing = realization.SourceElement;

                // A realizing function in a file that is not loaded is of the class the model gives for it.
                if (!IsOfNextLevel(element, realization.QuerySourceEnd()))
                {
                    yield return realizing == null
                        ? Violation(element, $"{element.Describe()}, the root function of its engineering level, is the target of a function realization without a source that is a function of the next level.", realization)
                        : Violation(element, $"{element.Describe()}, the root function of its engineering level, is realized by {realizing.Describe()}, which is not a function of the next level.", realizing);

                    yield break;
                }
            }
        }

        /// <summary>
        /// Tells whether a root function realizes a function of the previous engineering level. An
        /// operational activity has no previous level.
        /// </summary>
        /// <param name="function">the root function</param>
        /// <param name="index">the index of the model</param>
        /// <returns>whether the function realizes what it has to</returns>
        private static bool RealizesPreviousLevel(IAbstractFunction function, IModelIndex index)
        {
            switch (function)
            {
                case ISystemFunction systemFunction:
                    return systemFunction.QueryRealizedOperationalActivities(index).Any() || RealizesUnloaded<IOperationalActivity>(function, index);
                case ILogicalFunction logicalFunction:
                    return logicalFunction.QueryRealizedSystemFunctions(index).Any() || RealizesUnloaded<ISystemFunction>(function, index);
                case IPhysicalFunction physicalFunction:
                    return physicalFunction.QueryRealizedLogicalFunctions(index).Any() || RealizesUnloaded<ILogicalFunction>(function, index);
                default:
                    return true;
            }
        }

        /// <summary>
        /// Tells whether a function realization leads from a function to a function of a type in a file that is not loaded.
        /// </summary>
        /// <typeparam name="T">the type of the element that is realized</typeparam>
        /// <param name="function">the function</param>
        /// <param name="index">the index of the model</param>
        /// <returns>whether such a function realization exists</returns>
        private static bool RealizesUnloaded<T>(IAbstractFunction function, IModelIndex index)
        {
            return function.QueryOutgoingTraces(index).OfType<IFunctionRealization>().Any(realization => realization.HasUnloadedTarget<T>());
        }

        /// <summary>
        /// Tells whether an element is a function of the engineering level after that of a function.
        /// </summary>
        /// <param name="function">the function</param>
        /// <param name="candidate">the element, which can be in a file that is not loaded</param>
        /// <returns>whether the element is a function of the next level</returns>
        private static bool IsOfNextLevel(IAbstractFunction function, ReferenceEnd candidate)
        {
            return (function is ILogicalFunction && candidate.Is<IPhysicalFunction>())
                   || (function is ISystemFunction && candidate.Is<ILogicalFunction>())
                   || (function is IOperationalActivity && candidate.Is<ISystemFunction>());
        }
    }
}
