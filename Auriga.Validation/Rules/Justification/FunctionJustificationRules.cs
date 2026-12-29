// ------------------------------------------------------------------------------------------------
// <copyright file="FunctionJustificationRules.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Rules.Justification
{
    using System.Collections.Generic;
    using System.Linq;

    using Auriga.Core;
    using Auriga.Extensions;
    using Auriga.Model.Capellacore;
    using Auriga.Model.Cs;
    using Auriga.Model.Ctx;
    using Auriga.Model.Fa;
    using Auriga.Model.La;
    using Auriga.Model.Modellingcore;
    using Auriga.Model.Oa;
    using Auriga.Model.Pa;
    using Auriga.Validation.Rules.Common;

    /// <summary>
    /// The checks of the categories under <c>transition/justification</c> that are about the behaviour of a
    /// model: whether functions and exchanges are realized by, or come from, an element of the neighbouring
    /// engineering level, and whether a trace links two elements of the same name.
    /// </summary>
    public sealed class FunctionJustificationRules : RuleChecker
    {
        /// <summary>
        /// TJ_G_02: a component exchange outside the physical architecture is realized by a component
        /// exchange.
        /// </summary>
        /// <param name="element">the component exchange</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("TJ_G_02")]
        public IEnumerable<Violation> CheckComponentExchangeIsRealized(IComponentExchange element, IValidationContext context)
        {
            if (!element.IsInPhysicalLevel()
                && !element.QueryIncomingTraces(context.Index).Any(trace => trace is IComponentExchangeRealization && trace.QuerySourceEnd().Is<IComponentExchange>()))
            {
                yield return Violation(element, $"{element.Describe()} is not realized by a component exchange of the next engineering level.");
            }
        }

        /// <summary>
        /// TJ_G_03: a functional exchange outside the physical architecture is realized by a functional
        /// exchange.
        /// </summary>
        /// <param name="element">the functional exchange</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("TJ_G_03")]
        public IEnumerable<Violation> CheckFunctionalExchangeIsRealized(IFunctionalExchange element, IValidationContext context)
        {
            if (!element.QueryIncomingTraces(context.Index).Any(trace => trace is IFunctionalExchangeRealization && trace.QuerySourceEnd().Is<IFunctionalExchange>())
                && !(element.QueryBlockArchitecture() is IPhysicalArchitecture))
            {
                yield return Violation(element, $"{element.Describe()} is not realized by a functional exchange of the next engineering level.");
            }
        }

        /// <summary>
        /// TJ_G_04: a functional exchange between two functions that come from the previous engineering
        /// level realizes exchanges of that level that leave what the first function realizes and arrive at
        /// what the second realizes. An exchange with an end that is missing, or that is not in a function,
        /// is reported as well; the operational analysis is left out.
        /// </summary>
        /// <param name="element">the functional exchange</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("TJ_G_04")]
        public IEnumerable<Violation> CheckFunctionalExchangeComesFromPreviousLevel(IFunctionalExchange element, IValidationContext context)
        {
            if (element.QuerySelfAndAncestors().OfType<IModellingArchitecture>().FirstOrDefault() is IOperationalAnalysis)
            {
                yield break;
            }

            var hasBothEnds = element.Source != null && element.Target != null;

            if (hasBothEnds
                && QueryHolderOfEnd(element.Source) is IAbstractFunction sourceFunction
                && QueryHolderOfEnd(element.Target) is IAbstractFunction targetFunction
                && IsJustified(element, sourceFunction, targetFunction, context.Index))
            {
                yield break;
            }

            yield return Violation(
                element,
                $"{element.Describe()} does not realize exchanges of the previous engineering level between what its source and its target realize.",
                element.Source?.Container!,
                element.Target?.Container!);
        }

        /// <summary>
        /// TJ_G_05: an element has the name of the element of the previous engineering level it realizes.
        /// Root functions and components that are not inside another component are left out. A realized
        /// element of a file that is not loaded has no name, and only its class tells its level.
        /// </summary>
        /// <param name="element">the element that the traces leave</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("TJ_G_05")]
        public IEnumerable<Violation> CheckRealizedElementHasSameName(ITraceableElement element, IValidationContext context)
        {
            if ((element is IComponent component && JustificationHelpers.IsTopComponent(component))
                || (element is IAbstractFunction function && JustificationHelpers.IsRootFunction(function)))
            {
                yield break;
            }

            foreach (var trace in element.QueryOutgoingTraces(context.Index).Where(JustificationHelpers.IsTransitionTrace))
            {
                var end = trace.QueryTargetEnd();

                if (trace.SourceElement is IAbstractNamedElement source
                    && source is ICapellaElement
                    && end.Is<IAbstractNamedElement>()
                    && end.Is<ICapellaElement>()
                    && JustificationHelpers.IsOfEarlierLevel(end, source)
                    && (source.Name ?? string.Empty) != ((end.Element as IAbstractNamedElement)?.Name ?? string.Empty))
                {
                    yield return end.Element != null
                        ? Violation(element, $"{source.Describe()} realizes {end.Element.Describe()}, which has another name.", end.Element)
                        : Violation(element, $"{source.Describe()} realizes an element of a file that is not loaded, of which the name is not known.");

                    yield break;
                }
            }
        }

        /// <summary>
        /// TJ_LA_03: a system function, other than a root function, is realized by a logical function.
        /// </summary>
        /// <param name="element">the system function</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("TJ_LA_03")]
        public IEnumerable<Violation> CheckSystemFunctionIsRealized(ISystemFunction element, IValidationContext context)
        {
            if (!JustificationHelpers.IsRootFunction(element) && !element.QueryRealizingLogicalFunctions(context.Index).Any()
                && JustificationHelpers.CountUnloadedSources<IFunctionRealization, ILogicalFunction>(element, context.Index) == 0)
            {
                yield return Violation(element, $"{element.Describe()} is not realized by a logical function.");
            }
        }

        /// <summary>
        /// TJ_PA_04: a logical function, other than a root function, is realized by a physical function.
        /// </summary>
        /// <param name="element">the logical function</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("TJ_PA_04")]
        public IEnumerable<Violation> CheckLogicalFunctionIsRealized(ILogicalFunction element, IValidationContext context)
        {
            if (!JustificationHelpers.IsRootFunction(element) && !element.QueryRealizingPhysicalFunctions(context.Index).Any()
                && JustificationHelpers.CountUnloadedSources<IFunctionRealization, IPhysicalFunction>(element, context.Index) == 0)
            {
                yield return Violation(element, $"{element.Describe()} is not realized by a physical function.");
            }
        }

        /// <summary>
        /// TJ_SA_01: an operational activity, other than a root activity, is realized by a system function.
        /// </summary>
        /// <param name="element">the operational activity</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("TJ_SA_01")]
        public IEnumerable<Violation> CheckOperationalActivityIsRealized(IOperationalActivity element, IValidationContext context)
        {
            if (!JustificationHelpers.IsRootFunction(element) && !element.QueryRealizingSystemFunctions(context.Index).Any()
                && JustificationHelpers.CountUnloadedSources<IFunctionRealization, ISystemFunction>(element, context.Index) == 0)
            {
                yield return Violation(element, $"{element.Describe()} is not realized by a system function.");
            }
        }

        /// <summary>
        /// What holds an end of a functional exchange: the container of the port, or of the function when
        /// the exchange is attached to a function without a port.
        /// </summary>
        /// <param name="end">the source or the target of the exchange</param>
        /// <returns>the container, or <c>null</c> when the end is neither a function port nor a function</returns>
        private static IAurigaElement? QueryHolderOfEnd(IAurigaElement? end)
        {
            return end is IFunctionPort || end is IAbstractFunction ? end.Container : null;
        }

        /// <summary>
        /// The function at an end of a realized exchange: the function that holds the port, or the end
        /// itself when it is not a port.
        /// </summary>
        /// <param name="end">the source or the target of the realized exchange</param>
        /// <returns>the function, or what is there instead</returns>
        private static IAurigaElement? QueryFunctionAtEnd(IAurigaElement? end)
        {
            return end is IFunctionPort ? end.Container : end;
        }

        /// <summary>
        /// Tells whether an exchange between two functions needs no justification, because one of the
        /// functions has no trace at all, or has one: among the exchanges it has a trace to, one leaves an
        /// element the source function has a trace to, and one arrives at an element the target function
        /// has a trace to.
        /// </summary>
        /// <param name="exchange">the exchange</param>
        /// <param name="sourceFunction">the function the exchange leaves</param>
        /// <param name="targetFunction">the function the exchange arrives at</param>
        /// <param name="index">the index of the model</param>
        /// <returns>whether nothing is to be reported</returns>
        private static bool IsJustified(IFunctionalExchange exchange, IAbstractFunction sourceFunction, IAbstractFunction targetFunction, IModelIndex index)
        {
            var tracedBySource = sourceFunction.QueryOutgoingTraces(index).ToList();
            var tracedByTarget = targetFunction.QueryOutgoingTraces(index).ToList();

            if (tracedBySource.Count == 0 || tracedByTarget.Count == 0)
            {
                return true;
            }

            var realizedExchanges = exchange.QueryOutgoingTraces(index).Select(trace => trace.TargetElement).OfType<IFunctionalExchange>().ToList();

            return realizedExchanges.Any(realized => IsTargetOfOne(tracedBySource, QueryFunctionAtEnd(realized.Source)))
                   && realizedExchanges.Any(realized => IsTargetOfOne(tracedByTarget, QueryFunctionAtEnd(realized.Target)));
        }

        /// <summary>
        /// Tells whether one of a list of traces arrives at an element.
        /// </summary>
        /// <param name="traces">the traces</param>
        /// <param name="element">the element, or <c>null</c></param>
        /// <returns>whether a trace arrives at the element</returns>
        private static bool IsTargetOfOne(List<IAbstractTrace> traces, IAurigaElement? element)
        {
            return element != null && traces.Any(trace => ReferenceEquals(trace.TargetElement, element));
        }
    }
}
