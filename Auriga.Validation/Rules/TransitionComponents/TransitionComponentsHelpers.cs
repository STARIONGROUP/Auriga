// ------------------------------------------------------------------------------------------------
// <copyright file="TransitionComponentsHelpers.cs" company="Starion Group S.A.">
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
    using Auriga.Model.Cs;
    using Auriga.Model.Ctx;
    using Auriga.Model.Epbs;
    using Auriga.Model.Fa;
    using Auriga.Model.Information;
    using Auriga.Model.Interaction;
    using Auriga.Model.La;
    using Auriga.Model.Modellingcore;
    using Auriga.Model.Oa;
    using Auriga.Model.Pa;
    using Auriga.Validation.Rules.Common;
    using Auriga.Validation.Rules.TransitionDataflows;

    /// <summary>
    /// Questions about components, ports and scenarios of two engineering levels that the checks of the
    /// categories <c>transition/consistency/components</c>, <c>transition/consistency/scenarios</c> and
    /// <c>transition/consistency/state_machines</c> ask.
    /// </summary>
    internal static class TransitionComponentsHelpers
    {
        /// <summary>
        /// The port at an end of a component exchange: the end itself, or the port of an end that names a
        /// part and a port. A port of a file that is not loaded is a port, as it is for Capella.
        /// </summary>
        /// <param name="exchange">the component exchange</param>
        /// <param name="propertyName">the name of the reference property of the end</param>
        /// <param name="value">the value of that property</param>
        /// <returns>the end of the reference to the port, which is absent when the end is not a port</returns>
        internal static ReferenceEnd QueryPortEnd(IComponentExchange exchange, string propertyName, IInformationsExchanger? value)
        {
            var end = exchange.QueryEnd(propertyName, value);

            if (end.Element is IComponentExchangeEnd exchangeEnd)
            {
                return exchangeEnd.QueryEnd(nameof(IComponentExchangeEnd.Port), exchangeEnd.Port);
            }

            return end.Is<IPort>() ? end : default;
        }

        /// <summary>
        /// The scenario that a scenario refines, as Capella finds it: the last target of its refinement
        /// links that is a scenario. Capella keeps an empty scenario for a target in a file that is not
        /// loaded; when that one is the last, its checks find nothing to compare with.
        /// </summary>
        /// <param name="scenario">the refining scenario</param>
        /// <param name="index">the index of the model</param>
        /// <returns>
        /// the refined scenario, or <c>null</c> when the scenario refines none or the last one is in a file
        /// that is not loaded
        /// </returns>
        internal static IScenario? QueryRefinedScenario(IScenario scenario, IModelIndex index)
        {
            IScenario? refined = null;
            var seen = new HashSet<IScenario>();

            foreach (var link in scenario.QueryOutgoingTraces(index).OfType<IRefinementLink>())
            {
                if (link.TargetElement is IScenario target)
                {
                    if (seen.Add(target))
                    {
                        refined = target;
                    }
                }
                else if (link.HasUnloadedTarget<IScenario>())
                {
                    refined = null;
                }
            }

            return refined;
        }

        /// <summary>
        /// Tells whether the first architecture that an architecture realizes is in a file that is not
        /// loaded. Capella takes that one as the previous architecture, and finds no root component in it.
        /// </summary>
        /// <param name="architecture">the architecture, or <c>null</c></param>
        /// <param name="index">the index of the model</param>
        /// <returns>whether the previous architecture is one of a file that is not loaded</returns>
        internal static bool IsPreviousArchitectureUnloaded(IBlockArchitecture? architecture, IModelIndex index)
        {
            if (architecture == null)
            {
                return false;
            }

            foreach (var realization in architecture.QueryOutgoingTraces(index).OfType<IArchitectureAllocation>().Where(candidate => IsRealizationOfPreviousLevel(architecture, candidate)))
            {
                if (realization.TargetElement is IBlockArchitecture)
                {
                    return false;
                }

                if (realization.HasUnloadedTarget<IBlockArchitecture>())
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// The components a component is made of: the types of its parts, of the kind of the component (the
        /// entities of an entity, the logical components of a logical component, the physical components of
        /// a physical component). A component of another kind has none.
        /// </summary>
        /// <param name="component">the component</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the components, once for each part</returns>
        internal static IEnumerable<IComponent> QuerySubComponents(IComponent component, IModelIndex index)
        {
            switch (component)
            {
                case IEntity entity:
                    return entity.QuerySubEntities(index);
                case ILogicalComponent logical:
                    return logical.QuerySubLogicalComponents(index);
                case IPhysicalComponent physical:
                    return physical.QuerySubPhysicalComponents(index);
                default:
                    return Enumerable.Empty<IComponent>();
            }
        }

        /// <summary>
        /// Tells whether a component is made of another component, directly or through the components it is
        /// made of.
        /// </summary>
        /// <param name="ancestor">the component that may hold the other, or <c>null</c></param>
        /// <param name="child">
        /// the component that may be held, or <c>null</c> for a component of a file that is not loaded, which
        /// no component holds but for which Capella searches all the same
        /// </param>
        /// <param name="index">the index of the model</param>
        /// <returns>
        /// whether the ancestor holds the child, or <c>null</c> when that cannot be told because the search
        /// runs into a component that is made of itself
        /// </returns>
        internal static bool? IsComponentAncestor(IComponent? ancestor, IComponent? child, IModelIndex index)
        {
            return ancestor == null ? false : IsComponentAncestor(ancestor, child, index, new HashSet<IComponent>());
        }

        /// <summary>
        /// Tells whether a function port that realizes a port of the previous level is in the right function:
        /// it has a trace to a function port, and the port is in a function, at any depth, that has a trace
        /// to the function of that port.
        /// </summary>
        /// <param name="port">the function port</param>
        /// <param name="index">the index of the model</param>
        /// <returns>whether the port is in such a function</returns>
        internal static bool IsFunctionPortInRealizingFunction(IFunctionPort port, IModelIndex index)
        {
            return port.QueryTraceTargets<IFunctionPort>(index)
                .Any(previous => TransitionDataflowsHelpers.IsInFunctionTracedTo(port, previous.Container as IAbstractFunction, index));
        }

        /// <summary>
        /// Tells whether a component port that realizes a port of the previous level is in the right
        /// component: it has a trace to a component port, and the component of the port is, or is made of, a
        /// component that has a trace to the component of that port. A port or a component of a file that is
        /// not loaded is in no component and holds none.
        /// </summary>
        /// <param name="port">the component port</param>
        /// <param name="index">the index of the model</param>
        /// <returns>
        /// whether the port is in such a component, or <c>null</c> when that cannot be told because a
        /// component is made of itself
        /// </returns>
        internal static bool? IsComponentPortInRealizingComponent(IComponentPort port, IModelIndex index)
        {
            var owner = port.Container as IComponent;

            foreach (var previousOwner in port.QueryTraceTargets<IComponentPort>(index).Select(previous => previous.Container).OfType<IComponent>())
            {
                foreach (var trace in previousOwner.QueryIncomingTraces(index))
                {
                    var realizing = trace.SourceElement as IComponent;

                    if (realizing == null && !trace.HasUnloadedSource<IComponent>())
                    {
                        continue;
                    }

                    if (realizing != null && ReferenceEquals(port.Container, realizing))
                    {
                        return true;
                    }

                    var holds = IsComponentAncestor(owner, realizing, index);

                    if (holds != false)
                    {
                        return holds;
                    }
                }
            }

            return false;
        }

        /// <summary>
        /// The message an end of a scenario belongs to: the message of a message end, and for the end of an
        /// execution the message that starts the execution.
        /// </summary>
        /// <param name="end">the end, or <c>null</c></param>
        /// <param name="index">the index of the model</param>
        /// <returns>the message, or <c>null</c></returns>
        internal static ISequenceMessage? QueryMessageOf(IAbstractEnd? end, IModelIndex index)
        {
            switch (end)
            {
                case IMessageEnd messageEnd:
                    return messageEnd.QueryMessage(index);
                case IExecutionEnd executionEnd:
                    return (executionEnd.QueryExecution(index)?.Start as IMessageEnd)?.QueryMessage(index);
                default:
                    return null;
            }
        }

        /// <summary>
        /// Searches the components a component is made of for another component, depth first.
        /// </summary>
        /// <param name="ancestor">the component that may hold the other</param>
        /// <param name="child">the component that may be held, or <c>null</c> for one that is not loaded</param>
        /// <param name="index">the index of the model</param>
        /// <param name="path">the components between the start of the search and the ancestor</param>
        /// <returns>
        /// whether the ancestor holds the child, or <c>null</c> when the search comes back at a component of
        /// the path
        /// </returns>
        private static bool? IsComponentAncestor(IComponent ancestor, IComponent? child, IModelIndex index, HashSet<IComponent> path)
        {
            var parts = QuerySubComponents(ancestor, index).ToList();

            if (child != null && parts.Contains(child))
            {
                return true;
            }

            if (!path.Add(ancestor))
            {
                return null;
            }

            var found = false;

            foreach (var part in parts)
            {
                var inside = IsComponentAncestor(part, child, index, path);

                if (inside == null)
                {
                    return null;
                }

                found |= inside.Value;
            }

            path.Remove(ancestor);

            return found;
        }

        /// <summary>
        /// Tells whether a realization of an architecture is of the kind that leads to the previous level:
        /// of the system analysis for a logical architecture, of the logical architecture for a physical
        /// architecture, and so on.
        /// </summary>
        /// <param name="architecture">the architecture that realizes</param>
        /// <param name="realization">the realization</param>
        /// <returns>whether the realization is of that kind</returns>
        private static bool IsRealizationOfPreviousLevel(IBlockArchitecture architecture, IArchitectureAllocation realization)
        {
            switch (architecture)
            {
                case ISystemAnalysis:
                    return realization is IOperationalAnalysisRealization;
                case ILogicalArchitecture:
                    return realization is ISystemAnalysisRealization;
                case IPhysicalArchitecture:
                    return realization is ILogicalArchitectureRealization;
                case IEPBSArchitecture:
                    return realization is IPhysicalArchitectureRealization;
                default:
                    return false;
            }
        }
    }
}
