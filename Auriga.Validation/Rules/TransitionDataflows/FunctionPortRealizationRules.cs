// ------------------------------------------------------------------------------------------------
// <copyright file="FunctionPortRealizationRules.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Rules.TransitionDataflows
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    using Auriga.Extensions;
    using Auriga.Model.Fa;
    using Auriga.Model.Information;
    using Auriga.Validation.Rules.Common;

    /// <summary>
    /// The checks of the category <c>transition/consistency/dataflows</c> on function ports: whether the
    /// realizations between the function ports of two engineering levels agree with the realizations between
    /// their functions and with the exchange items of the ports.
    /// </summary>
    public sealed class FunctionPortRealizationRules : RuleChecker
    {
        /// <summary>
        /// TC_DF_02: a function port that has a trace to a function port of the previous level is in a
        /// function that realizes the function of that port, or inside such a function.
        /// </summary>
        /// <param name="element">the function port</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("TC_DF_02")]
        public IEnumerable<Violation> CheckFunctionPortIsInRealizingFunction(IFunctionPort element, IValidationContext context)
        {
            var index = context.Index;
            var realized = element.QueryTraceTargets<IFunctionPort>(index);

            if (realized.Any(port => TransitionDataflowsHelpers.IsInFunctionTracedTo(element, port.Container as IAbstractFunction, index)))
            {
                yield break;
            }

            if (realized.Count > 0)
            {
                yield return Violation(
                    element,
                    $"{element.Describe()} realizes {realized[0].Describe()}, but is not in a function that realizes the function of that port, nor inside such a function.",
                    realized[0]);
            }
            else if (element.HasTraceToUnloaded<IFunctionPort>(index))
            {
                // A realized port in a file that is not loaded is on no function.
                yield return Violation(
                    element,
                    $"{element.Describe()} realizes a function port of a file that is not loaded, so that it is not in a function that realizes the function of that port, nor inside such a function.");
            }
        }

        /// <summary>
        /// TC_DF_10: a function port is realized by a function port.
        /// </summary>
        /// <param name="element">the function port</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("TC_DF_10")]
        public IEnumerable<Violation> CheckFunctionPortIsRealized(IFunctionPort element, IValidationContext context)
        {
            var realized = element.QueryIncomingTraces(context.Index)
                .Any(trace => trace.SourceElement is IFunctionPort || trace.HasUnloadedSource<IFunctionPort>());

            if (!realized)
            {
                yield return Violation(element, $"{element.Describe()} is not realized by a function port of the next engineering level.");
            }
        }

        /// <summary>
        /// TC_DF_11: a function port realizes each port of the same direction that shares an exchange item
        /// with it and is on a function that the function of the port realizes.
        /// </summary>
        /// <param name="element">the function port</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("TC_DF_11")]
        public IEnumerable<Violation> CheckFunctionPortRealizesPortOfRealizedFunction(IFunctionPort element, IValidationContext context)
        {
            var index = context.Index;

            var missing = FirstPortWithSharedItem(
                element,
                index,
                (function, other) => TransitionDataflowsHelpers.QueryRealizedFunctions(function, index).Contains(other),
                other => TransitionDataflowsHelpers.QueryRealizedPorts(element, index).Contains(other));

            if (missing != null)
            {
                yield return Violation(
                    element,
                    $"{element.Describe()} on {element.Container!.Describe()} does not realize {missing.Describe()} on {missing.Container!.Describe()}, although the ports share an exchange item and the first function realizes the second.",
                    missing);
            }
        }

        /// <summary>
        /// TC_DF_12: a function port is realized by each port of the same direction that shares an exchange
        /// item with it and is on a function that realizes the function of the port.
        /// </summary>
        /// <param name="element">the function port</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("TC_DF_12")]
        public IEnumerable<Violation> CheckFunctionPortIsRealizedByPortOfRealizingFunction(IFunctionPort element, IValidationContext context)
        {
            var index = context.Index;

            var missing = FirstPortWithSharedItem(
                element,
                index,
                (function, other) => TransitionDataflowsHelpers.QueryRealizingFunctions(function, index).Contains(other),
                other => TransitionDataflowsHelpers.QueryRealizingPorts(element, index).Contains(other));

            if (missing != null)
            {
                yield return Violation(
                    element,
                    $"{element.Describe()} on {element.Container!.Describe()} is not realized by {missing.Describe()} on {missing.Container!.Describe()}, although the ports share an exchange item and the second function realizes the first.",
                    missing);
            }
        }

        /// <summary>
        /// TC_DF_13: every exchange item of a function port is also on each port of the same direction that
        /// realizes it, as the item itself or as an item that realizes it.
        /// </summary>
        /// <param name="element">the function port</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("TC_DF_13")]
        public IEnumerable<Violation> CheckExchangeItemsAreOnRealizingPorts(IFunctionPort element, IValidationContext context)
        {
            var index = context.Index;
            var items = ExchangeItemsOf(element);
            var hasUnloadedItem = HasUnloadedExchangeItem(element);

            foreach (var realization in element.QueryIncomingTraces(index).OfType<IPortRealization>())
            {
                var violation = CheckExchangeItemsAreOn(element, realization, items, hasUnloadedItem, index);

                if (violation != null)
                {
                    yield return violation;

                    yield break;
                }
            }
        }

        /// <summary>
        /// Checks the exchange items of a function port against the port at the source of one port
        /// realization that arrives at it. An exchange item in a file that is not loaded is on no other port
        /// and no exchange item realizes it; a realizing port in a file that is not loaded has no exchange
        /// items.
        /// </summary>
        /// <param name="element">the function port that is realized</param>
        /// <param name="realization">the port realization</param>
        /// <param name="items">the exchange items of the port that are loaded</param>
        /// <param name="hasUnloadedItem">whether the port has an exchange item in a file that is not loaded</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the violation, or <c>null</c> when the realizing port has every exchange item or is of the other direction</returns>
        private static Violation? CheckExchangeItemsAreOn(IFunctionPort element, IPortRealization realization, List<IExchangeItem> items, bool hasUnloadedItem, IModelIndex index)
        {
            if ((element is IFunctionInputPort ? realization.HasUnloadedSource<IFunctionInputPort>() : realization.HasUnloadedSource<IFunctionOutputPort>()))
            {
                return items.Count > 0 || hasUnloadedItem
                    ? Violation(element, $"The exchange items of {element.Describe()} are not on the port that realizes it, which is in a file that is not loaded.", realization)
                    : null;
            }

            if (!(realization.SourceElement is IFunctionPort realizing) || !HaveSameDirection(element, realizing))
            {
                return null;
            }

            var realizingItems = ExchangeItemsOf(realizing);
            var absent = items.FirstOrDefault(item => !realizingItems.Contains(item) && !realizingItems.Any(candidate => Realizes(candidate, item, index)));

            if (absent != null)
            {
                return Violation(
                    element,
                    $"{absent.Describe()} of {element.Describe()} is not on {realizing.Describe()}, which realizes that port, and neither is an exchange item that realizes it.",
                    realizing,
                    absent);
            }

            return hasUnloadedItem
                ? Violation(element, $"An exchange item of {element.Describe()} is in a file that is not loaded, so that neither it nor an exchange item that realizes it is on {realizing.Describe()}, which realizes that port.", realizing)
                : null;
        }

        /// <summary>
        /// Tells whether a function port has an exchange item in a file that is not loaded.
        /// </summary>
        /// <param name="port">the function port</param>
        /// <returns>whether the port has such an exchange item</returns>
        private static bool HasUnloadedExchangeItem(IFunctionPort port)
        {
            var propertyName = port is IFunctionInputPort ? nameof(IFunctionInputPort.IncomingExchangeItems) : nameof(IFunctionOutputPort.OutgoingExchangeItems);

            return port.CountUnloaded(propertyName) > 0;
        }

        /// <summary>
        /// TC_DF_14: when a function port realizes another, the function of the first realizes the function
        /// of the second. The result is given on the realizing function.
        /// </summary>
        /// <param name="element">the function port that is realized</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("TC_DF_14")]
        public IEnumerable<Violation> CheckFunctionsOfRealizedPortsAreRealized(IFunctionPort element, IValidationContext context)
        {
            var index = context.Index;

            if (!(element.Container is IAbstractFunction owner))
            {
                yield break;
            }

            foreach (var realization in element.QueryIncomingTraces(index).OfType<IPortRealization>())
            {
                if (!(realization.SourceElement is IPort realizing))
                {
                    // A realizing port in a file that is not loaded is on no function, and Capella's check
                    // fails on it.
                    if (realization.HasUnloadedSource<IPort>())
                    {
                        yield break;
                    }

                    continue;
                }

                if (!(realizing.Container is IAbstractFunction function))
                {
                    yield break;
                }

                if (!TransitionDataflowsHelpers.QueryRealizedFunctions(function, index).Contains(owner))
                {
                    yield return Violation(
                        function,
                        $"{function.Describe()} does not realize {owner.Describe()}, although its {realizing.Describe()} realizes {element.Describe()} of that function.",
                        owner);

                    yield break;
                }
            }
        }

        /// <summary>
        /// The exchange items of a function port: those that arrive at an input port, those that leave an
        /// output port.
        /// </summary>
        /// <param name="port">the function port</param>
        /// <returns>the exchange items</returns>
        private static List<IExchangeItem> ExchangeItemsOf(IFunctionPort port)
        {
            switch (port)
            {
                case IFunctionInputPort input:
                    return input.IncomingExchangeItems.Where(item => item != null).ToList();
                case IFunctionOutputPort output:
                    return output.OutgoingExchangeItems.Where(item => item != null).ToList();
                default:
                    return new List<IExchangeItem>();
            }
        }

        /// <summary>
        /// Tells whether two function ports are both input ports or both output ports.
        /// </summary>
        /// <param name="first">the first port</param>
        /// <param name="second">the second port</param>
        /// <returns>whether the ports have the same direction</returns>
        private static bool HaveSameDirection(IFunctionPort first, IFunctionPort second)
        {
            return (first is IFunctionInputPort && second is IFunctionInputPort) || (first is IFunctionOutputPort && second is IFunctionOutputPort);
        }

        /// <summary>
        /// Tells whether an exchange item realizes another: an exchange item realization or an information
        /// realization leads from the first to the second.
        /// </summary>
        /// <param name="candidate">the exchange item that may realize the other</param>
        /// <param name="item">the exchange item that may be realized</param>
        /// <param name="index">the index of the model</param>
        /// <returns>whether the candidate realizes the item</returns>
        private static bool Realizes(IExchangeItem candidate, IExchangeItem item, IModelIndex index)
        {
            return candidate.QueryOutgoingTraces(index).Any(trace => (trace is IExchangeItemRealization || trace is IInformationRealization) && ReferenceEquals(trace.TargetElement, item));
        }

        /// <summary>
        /// The ports of the same direction as a function port that share an exchange item with it, in the
        /// order of its exchange items.
        /// </summary>
        /// <param name="port">the function port</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the other ports, with their functions</returns>
        private static IEnumerable<IFunctionPort> PortsWithSharedItem(IFunctionPort port, IModelIndex index)
        {
            foreach (var item in ExchangeItemsOf(port))
            {
                var others = port is IFunctionInputPort
                    ? index.QueryReferencers<IFunctionInputPort>(item, nameof(IFunctionInputPort.IncomingExchangeItems)).Cast<IFunctionPort>()
                    : index.QueryReferencers<IFunctionOutputPort>(item, nameof(IFunctionOutputPort.OutgoingExchangeItems));

                foreach (var other in others)
                {
                    if (!ReferenceEquals(other, port))
                    {
                        yield return other;
                    }
                }
            }
        }

        /// <summary>
        /// The first port that shares an exchange item with a function port, is on a function that is
        /// related to the function of that port, and is not itself related to that port.
        /// </summary>
        /// <param name="port">the function port</param>
        /// <param name="index">the index of the model</param>
        /// <param name="functionsAreRelated">tells whether the function of the port is related to another function</param>
        /// <param name="portIsRelated">tells whether the port is related to another port</param>
        /// <returns>the other port, or <c>null</c> when there is none or when a port is not on a function</returns>
        private static IFunctionPort? FirstPortWithSharedItem(IFunctionPort port, IModelIndex index, Func<IAbstractFunction, IAbstractFunction, bool> functionsAreRelated, Func<IFunctionPort, bool> portIsRelated)
        {
            if (!(port.Container is IAbstractFunction function))
            {
                return null;
            }

            foreach (var other in PortsWithSharedItem(port, index))
            {
                if (other.Container is IAbstractFunction otherFunction && functionsAreRelated(function, otherFunction) && !portIsRelated(other))
                {
                    return other;
                }
            }

            return null;
        }
    }
}
