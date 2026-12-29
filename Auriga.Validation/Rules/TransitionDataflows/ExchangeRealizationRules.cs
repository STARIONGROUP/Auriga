// ------------------------------------------------------------------------------------------------
// <copyright file="ExchangeRealizationRules.cs" company="Starion Group S.A.">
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

    using Auriga.Core;
    using Auriga.Extensions;
    using Auriga.Model.Fa;
    using Auriga.Model.Information;
    using Auriga.Model.Modellingcore;
    using Auriga.Validation.Rules.Common;

    /// <summary>
    /// The checks of the category <c>transition/consistency/dataflows</c> on exchanges: whether a component
    /// exchange or a functional exchange that realizes one of the previous engineering level connects what
    /// realizes the ends of that exchange, and carries the exchange items of its own level.
    /// </summary>
    public sealed class ExchangeRealizationRules : RuleChecker
    {
        /// <summary>
        /// TC_DF_01: the ends of a component exchange follow the ends of a component exchange it realizes.
        /// </summary>
        /// <param name="element">the component exchange</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("TC_DF_01")]
        public IEnumerable<Violation> CheckComponentExchangeEndsFollowRealizedExchange(IComponentExchange element, IValidationContext context)
        {
            var index = context.Index;
            var realized = element.QueryTraceTargets<IComponentExchange>(index);

            // A realized exchange in a file that is not loaded has no ends, and every exchange follows it.
            if (realized.Count == 0 || element.HasTraceToUnloaded<IComponentExchange>(index))
            {
                yield break;
            }

            var consistent = realized.Any(previous => EndFollows(previous, element, true, index) && EndFollows(previous, element, false, index));

            if (!consistent)
            {
                yield return Violation(
                    element,
                    $"The ends of {element.Describe()} do not follow those of {realized[0].Describe()}, which it realizes: the component port at an end has to realize the port at that end of the realized exchange, or be connected by a delegation to a port that does.",
                    realized.ToArray<IAurigaElement>());
            }
        }

        /// <summary>
        /// TC_DF_04: a component exchange does not convey an exchange item of another engineering level
        /// that is realized in the level of the exchange.
        /// </summary>
        /// <param name="element">the component exchange</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("TC_DF_04")]
        public IEnumerable<Violation> CheckComponentExchangeConveysItemsOfItsLevel(IComponentExchange element, IValidationContext context)
        {
            var items = TransitionDataflowsHelpers.QueryUsedDespiteCounterpart(element, element.ConvoyedInformations, context.Index);

            if (items.Count > 0)
            {
                yield return Violation(element, $"{element.Describe()} conveys {items.DescribeAll()} of another engineering level, while its own level has an exchange item that realizes it.", items.ToArray());
            }
        }

        /// <summary>
        /// TC_DF_05: both ports of a functional exchange realize the ports of a functional exchange it
        /// realizes.
        /// </summary>
        /// <param name="element">the functional exchange</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("TC_DF_05")]
        public IEnumerable<Violation> CheckFunctionalExchangePortsRealizeRealizedPorts(IFunctionalExchange element, IValidationContext context)
        {
            var index = context.Index;

            if (!HasPortAt(element, nameof(IFunctionalExchange.Source), element.Source) || !HasPortAt(element, nameof(IFunctionalExchange.Target), element.Target))
            {
                yield break;
            }

            var realized = element.QueryTraceTargets<IFunctionalExchange>(index);

            // A realized exchange in a file that is not loaded has no ports, and every exchange agrees with it.
            if (realized.Count == 0 || element.HasTraceToUnloaded<IFunctionalExchange>(index))
            {
                yield break;
            }

            // A port in a file that is not loaded is a port that realizes nothing and that nothing realizes.
            var consistent = realized.Any(previous =>
                !HasPortAt(previous, nameof(IFunctionalExchange.Source), previous.Source)
                || !HasPortAt(previous, nameof(IFunctionalExchange.Target), previous.Target)
                || (element.Source is IPort source && previous.Source is IPort previousSource && TransitionDataflowsHelpers.IsTracedTo(source, previousSource, index)
                    && element.Target is IPort target && previous.Target is IPort previousTarget && TransitionDataflowsHelpers.IsTracedTo(target, previousTarget, index)));

            if (!consistent)
            {
                yield return Violation(
                    element,
                    $"The ports of {element.Describe()} do not both realize the ports of {realized[0].Describe()}, which it realizes.",
                    realized.ToArray<IAurigaElement>());
            }
        }

        /// <summary>
        /// Tells whether an end of a functional exchange is a port, also when that port is in a file that
        /// is not loaded.
        /// </summary>
        /// <param name="exchange">the functional exchange</param>
        /// <param name="propertyName">the name of the property of that end</param>
        /// <param name="end">the element at that end</param>
        /// <returns>whether the end is a port</returns>
        private static bool HasPortAt(IFunctionalExchange exchange, string propertyName, IAurigaElement? end)
        {
            return end is IPort || exchange.LeadsToUnloaded<IFunctionPort>(propertyName);
        }

        /// <summary>
        /// TC_DF_06: both ends of a functional exchange are in a function that realizes the function at
        /// that end of a functional exchange it realizes.
        /// </summary>
        /// <param name="element">the functional exchange</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("TC_DF_06")]
        public IEnumerable<Violation> CheckFunctionalExchangeEndsAreInRealizingFunctions(IFunctionalExchange element, IValidationContext context)
        {
            var index = context.Index;
            var realized = element.QueryTraceTargets<IFunctionalExchange>(index);

            if (realized.Count == 0)
            {
                // A realized exchange in a file that is not loaded has no ends, so that no function realizes
                // the function at an end of it.
                if (element.HasTraceToUnloaded<IFunctionalExchange>(index))
                {
                    yield return Violation(
                        element,
                        $"{element.Describe()} realizes a functional exchange of a file that is not loaded, so that its ends are not in functions that realize the functions at the ends of that exchange.");
                }

                yield break;
            }

            var consistent = realized.Any(previous =>
                TransitionDataflowsHelpers.IsInFunctionTracedTo(element.Target, previous.Target.QueryRelatedFunction(), index)
                && TransitionDataflowsHelpers.IsInFunctionTracedTo(element.Source, previous.Source.QueryRelatedFunction(), index));

            if (!consistent)
            {
                yield return Violation(
                    element,
                    $"An end of {element.Describe()} is not in a function that realizes the function at that end of {realized[0].Describe()}, which it realizes.",
                    realized.ToArray<IAurigaElement>());
            }
        }

        /// <summary>
        /// TC_DF_07: a functional exchange does not carry an exchange item of another engineering level
        /// that is realized in the level of the exchange.
        /// </summary>
        /// <param name="element">the functional exchange</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("TC_DF_07")]
        public IEnumerable<Violation> CheckFunctionalExchangeCarriesItemsOfItsLevel(IFunctionalExchange element, IValidationContext context)
        {
            var items = TransitionDataflowsHelpers.QueryUsedDespiteCounterpart(element, element.ExchangedItems, context.Index);

            if (items.Count > 0)
            {
                yield return Violation(element, $"{element.Describe()} carries {items.DescribeAll()} of another engineering level, while its own level has an exchange item that realizes it.", items.ToArray());
            }
        }

        /// <summary>
        /// Tells whether an end of a component exchange follows the matching end of a realized exchange,
        /// also when the port at one of those ends is in a file that is not loaded. Such a port has no trace,
        /// no delegation and no component: it follows no component port and no component port follows it.
        /// </summary>
        /// <param name="previous">the realized exchange</param>
        /// <param name="current">the realizing exchange</param>
        /// <param name="atSource">whether the sources are compared, or the targets</param>
        /// <param name="index">the index of the model</param>
        /// <returns>whether the end of the current exchange follows that of the previous one</returns>
        private static bool EndFollows(IComponentExchange previous, IComponentExchange current, bool atSource, IModelIndex index)
        {
            var propertyName = atSource ? nameof(IComponentExchange.Source) : nameof(IComponentExchange.Target);
            var previousEnd = atSource ? previous.Source : previous.Target;
            var currentEnd = atSource ? current.Source : current.Target;
            var previousIsUnloaded = TransitionDataflowsHelpers.HasUnloadedComponentPortAt(previous, propertyName, previousEnd);

            if (TransitionDataflowsHelpers.HasUnloadedComponentPortAt(current, propertyName, currentEnd))
            {
                return !previousIsUnloaded && !(previousEnd.QueryPortOfExchangeEnd() is IComponentPort);
            }

            if (previousIsUnloaded)
            {
                return !(currentEnd.QueryPortOfExchangeEnd() is IComponentPort);
            }

            return EndFollows(previousEnd, currentEnd, index);
        }

        /// <summary>
        /// Tells whether an end of a component exchange follows the matching end of a realized exchange.
        /// </summary>
        /// <param name="previousEnd">the end of the realized exchange</param>
        /// <param name="currentEnd">the end of the realizing exchange</param>
        /// <param name="index">the index of the model</param>
        /// <returns>
        /// whether the port of the current end follows the port of the previous end; when the previous end
        /// has no port, whether the component of the current end has a trace to the component of the previous
        /// end, to a component inside it or to a component around it
        /// </returns>
        private static bool EndFollows(IInformationsExchanger? previousEnd, IInformationsExchanger? currentEnd, IModelIndex index)
        {
            var previousPort = previousEnd.QueryPortOfExchangeEnd();
            var currentPort = currentEnd.QueryPortOfExchangeEnd();

            if (currentPort == null)
            {
                return true;
            }

            if (previousPort != null)
            {
                return !(previousPort is IComponentPort previousComponentPort)
                       || !(currentPort is IComponentPort currentComponentPort)
                       || TransitionDataflowsHelpers.FollowsPort(previousComponentPort, currentComponentPort, index);
            }

            var previousComponent = TransitionDataflowsHelpers.QueryComponentOf(previousEnd);
            var currentComponent = TransitionDataflowsHelpers.QueryComponentOf(currentEnd);

            if (previousComponent == null || currentComponent == null)
            {
                return true;
            }

            return TransitionDataflowsHelpers.QueryComponentFamily(previousComponent, index)
                .Any(candidate => TransitionDataflowsHelpers.IsTracedTo(currentComponent, candidate, index));
        }
    }
}
