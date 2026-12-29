// ------------------------------------------------------------------------------------------------
// <copyright file="PortTransitionRules.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Rules.TransitionComponents
{
    using System.Collections.Generic;
    using System.Linq;

    using Auriga.Core;
    using Auriga.Extensions;
    using Auriga.Model.Fa;
    using Auriga.Model.Information;
    using Auriga.Model.Modellingcore;
    using Auriga.Validation.Rules.Common;
    using Auriga.Validation.Rules.TransitionDataflows;

    /// <summary>
    /// The checks of the category <c>transition/consistency/components</c> on ports and component exchanges:
    /// whether a port, a port allocation or a component exchange that realizes one of the previous
    /// engineering level is where the elements of that level are realized.
    /// </summary>
    public sealed class PortTransitionRules : RuleChecker
    {
        /// <summary>
        /// TC_DC_01: a port allocation that has a trace to a port allocation of the previous level joins a
        /// component port and a function port that follow the ports of that allocation. A port of a file that
        /// is not loaded is a port of its class that follows no port and that no port follows.
        /// </summary>
        /// <param name="element">the port allocation</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("TC_DC_01")]
        public IEnumerable<Violation> CheckPortAllocationFollowsRealizedAllocation(IPortAllocation element, IValidationContext context)
        {
            var source = element.QuerySourceEnd();
            var target = element.QueryTargetEnd();

            if (source.IsAbsent || target.IsAbsent)
            {
                yield break;
            }

            foreach (var previous in element.QueryTraceTargets<IPortAllocation>(context.Index))
            {
                var follows = FollowsAllocation(source, target, previous, context.Index);

                if (follows == true)
                {
                    continue;
                }

                // Capella stops with an error, and reports nothing, when the allocated element is not a port
                if (follows == false && target.Element is IPort port)
                {
                    yield return Violation(element, $"The ports of the allocation of {port.Describe()} do not follow the ports of the port allocation of the previous level that it realizes.", port, previous);
                }
                else if (follows == false && target.Is<IPort>())
                {
                    yield return Violation(element, "The ports of the allocation of a port of a file that is not loaded do not follow the ports of the port allocation of the previous level that it realizes.", previous);
                }

                yield break;
            }
        }

        /// <summary>
        /// TC_DC_02: a port realization that arrives at a port comes from a port. A port of a file that is
        /// not loaded is one.
        /// </summary>
        /// <param name="element">the port</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("TC_DC_02")]
        public IEnumerable<Violation> CheckPortIsRealizedByPort(IPort element, IValidationContext context)
        {
            var realization = element.QueryIncomingTraces(context.Index).FirstOrDefault(trace =>
                trace is IPortRealization
                && !(trace.SourceElement is IPort)
                && !trace.HasUnloadedSource<IPort>());

            if (realization != null)
            {
                yield return Violation(element, $"{element.Describe()} is the target of a port realization that does not come from a port.", realization);
            }
        }

        /// <summary>
        /// TC_DC_05: the two ports of a component exchange that has a trace to a component exchange of the
        /// previous level have a trace to the two ports of that exchange. A port of a file that is not loaded
        /// is a port that has no trace and that no trace arrives at; a realized exchange of such a file has
        /// no ports to follow, which satisfies the rule.
        /// </summary>
        /// <param name="element">the component exchange</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("TC_DC_05")]
        public IEnumerable<Violation> CheckComponentExchangePortsRealizePortsOfRealizedExchange(IComponentExchange element, IValidationContext context)
        {
            var index = context.Index;
            var source = TransitionComponentsHelpers.QueryPortEnd(element, nameof(IComponentExchange.Source), element.Source);
            var target = TransitionComponentsHelpers.QueryPortEnd(element, nameof(IComponentExchange.Target), element.Target);

            if (source.IsAbsent || target.IsAbsent)
            {
                yield break;
            }

            var previousExchanges = element.QueryTraceTargets<IComponentExchange>(index);

            if (previousExchanges.Count == 0 || element.HasTraceToUnloaded<IComponentExchange>(index))
            {
                yield break;
            }

            foreach (var previous in previousExchanges)
            {
                var previousSource = TransitionComponentsHelpers.QueryPortEnd(previous, nameof(IComponentExchange.Source), previous.Source);
                var previousTarget = TransitionComponentsHelpers.QueryPortEnd(previous, nameof(IComponentExchange.Target), previous.Target);

                if (previousSource.IsAbsent
                    || previousTarget.IsAbsent
                    || (IsTracedTo(source, previousSource, index) && IsTracedTo(target, previousTarget, index)))
                {
                    yield break;
                }
            }

            yield return Violation(
                element,
                $"The ports of {element.Describe()} do not realize the ports of a component exchange of the previous level that it realizes.",
                new[] { source.Element, target.Element }.OfType<IAurigaElement>().ToArray());
        }

        /// <summary>
        /// TC_DC_06: a component port that has a trace to a component port of the previous level is in a
        /// component that realizes the component of that port, or in a component that is made of one. A
        /// realized port of a file that is not loaded is in no component, so the port is reported.
        /// </summary>
        /// <param name="element">the component port</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("TC_DC_06")]
        public IEnumerable<Violation> CheckComponentPortIsInRealizingComponent(IComponentPort element, IValidationContext context)
        {
            var previousPorts = element.QueryTraceTargets<IComponentPort>(context.Index);

            // nothing is reported when it cannot be told, where Capella does not end
            if ((previousPorts.Count != 0 || element.HasTraceToUnloaded<IComponentPort>(context.Index))
                && TransitionComponentsHelpers.IsComponentPortInRealizingComponent(element, context.Index) == false)
            {
                yield return Violation(element, $"{element.Describe()} realizes a component port of the previous level, but its component neither realizes the component of that port nor is made of a component that does.", previousPorts.ToArray());
            }
        }

        /// <summary>
        /// Tells whether the ports of a port allocation follow those of a port allocation of the previous
        /// level: its function port is in a function that realizes the function of a port it realizes, and
        /// its component port, or a port delegated to it, realizes the component port of the previous level.
        /// A port of a file that is not loaded is in no function and realizes nothing.
        /// </summary>
        /// <param name="source">the end of the port allocation at its component port</param>
        /// <param name="target">the end of the port allocation at its function port</param>
        /// <param name="previous">the port allocation of the previous level</param>
        /// <param name="index">the index of the model</param>
        /// <returns>
        /// whether the ports follow, or <c>null</c> when the previous allocation is of a function port and
        /// the current one is not
        /// </returns>
        private static bool? FollowsAllocation(ReferenceEnd source, ReferenceEnd target, IPortAllocation previous, IModelIndex index)
        {
            var functionFollows = true;

            if (previous.QueryTargetEnd().Is<IFunctionPort>())
            {
                if (!target.Is<IFunctionPort>())
                {
                    return null;
                }

                functionFollows = target.Element is IFunctionPort functionPort && TransitionComponentsHelpers.IsFunctionPortInRealizingFunction(functionPort, index);
            }

            var previousSource = previous.QuerySourceEnd();
            var componentFollows = true;

            if (previousSource.Is<IComponentPort>() && source.Is<IComponentPort>())
            {
                componentFollows = previousSource.Element is IComponentPort previousPort
                                   && source.Element is IComponentPort currentPort
                                   && TransitionDataflowsHelpers.FollowsPort(previousPort, currentPort, index);
            }

            return functionFollows && componentFollows;
        }

        /// <summary>
        /// Tells whether a port has a trace to another port, where a port of a file that is not loaded has no
        /// trace and no trace arrives at it.
        /// </summary>
        /// <param name="source">the end of the reference to the port the trace leaves</param>
        /// <param name="target">the end of the reference to the port the trace arrives at</param>
        /// <param name="index">the index of the model</param>
        /// <returns>whether both ports are loaded and the first has a trace to the second</returns>
        private static bool IsTracedTo(ReferenceEnd source, ReferenceEnd target, IModelIndex index)
        {
            return TransitionDataflowsHelpers.IsTracedTo(source.Element as ITraceableElement, target.Element as ITraceableElement, index);
        }
    }
}
