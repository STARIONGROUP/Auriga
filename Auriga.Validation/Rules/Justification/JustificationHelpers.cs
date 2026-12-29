// ------------------------------------------------------------------------------------------------
// <copyright file="JustificationHelpers.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Rules.Justification
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    using Auriga.Core;
    using Auriga.Extensions;
    using Auriga.Model.Capellacommon;
    using Auriga.Model.Capellacore;
    using Auriga.Model.Capellamodeller;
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

    /// <summary>
    /// Questions about engineering levels and the traces between them that the checks of the categories
    /// under <c>transition/justification</c> ask.
    /// </summary>
    internal static class JustificationHelpers
    {
        /// <summary>
        /// The number of traces of a kind that arrive at an element from an element of a type that is in a
        /// file that is not loaded. Capella counts such a source as an element of its class.
        /// </summary>
        /// <typeparam name="TTrace">the kind of trace</typeparam>
        /// <typeparam name="TSource">the type of the source</typeparam>
        /// <param name="element">the element the traces arrive at</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the number of such traces</returns>
        internal static int CountUnloadedSources<TTrace, TSource>(ITraceableElement element, IModelIndex index)
            where TTrace : IAbstractTrace
        {
            return element.QueryIncomingTraces(index).OfType<TTrace>().Select(trace => trace.QuerySourceEnd()).Count(end => end.IsUnloaded && end.Is<TSource>());
        }

        /// <summary>
        /// The number of traces of a kind that leave an element for an element of a type that is in a file
        /// that is not loaded. Capella counts such a target as an element of its class.
        /// </summary>
        /// <typeparam name="TTrace">the kind of trace</typeparam>
        /// <typeparam name="TTarget">the type of the target</typeparam>
        /// <param name="element">the element the traces leave</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the number of such traces</returns>
        internal static int CountUnloadedTargets<TTrace, TTarget>(ITraceableElement element, IModelIndex index)
            where TTrace : IAbstractTrace
        {
            return element.QueryOutgoingTraces(index).OfType<TTrace>().Select(trace => trace.QueryTargetEnd()).Count(end => end.IsUnloaded && end.Is<TTarget>());
        }

        /// <summary>
        /// Tells whether a list is empty for Capella: it has no element, and no value that leads to an
        /// element of a file that is not loaded.
        /// </summary>
        /// <param name="owner">the element that has the list</param>
        /// <param name="propertyName">the name of the property</param>
        /// <param name="count">the number of elements in the list</param>
        /// <returns>whether the list is empty</returns>
        internal static bool HasNone(IAurigaElement owner, string propertyName, int count)
        {
            return count == 0 && owner.CountUnloaded(propertyName) == 0;
        }

        /// <summary>
        /// The number of interfaces a component uses, implements, provides or requires that are in a file
        /// that is not loaded.
        /// </summary>
        /// <param name="component">the component</param>
        /// <returns>the number of such interfaces</returns>
        internal static int CountUnloadedInterfaces(IComponent component)
        {
            var used = component.OwnedInterfaceUses.Count(use => use.QueryEnd(nameof(IInterfaceUse.UsedInterface), use.UsedInterface).IsUnloaded);
            var implemented = component.OwnedInterfaceImplementations
                .Count(implementation => implementation.QueryEnd(nameof(IInterfaceImplementation.ImplementedInterface), implementation.ImplementedInterface).IsUnloaded);
            var ofPorts = component.OwnedFeatures.OfType<IComponentPort>()
                .Sum(port => port.CountUnloaded(nameof(IPort.ProvidedInterfaces)) + port.CountUnloaded(nameof(IPort.RequiredInterfaces)));

            return used + implemented + ofPorts;
        }

        /// <summary>
        /// Tells whether the first system engineering of the project an element belongs to has an
        /// architecture of a type that is in a file that is not loaded.
        /// </summary>
        /// <typeparam name="T">the type of the architecture</typeparam>
        /// <param name="element">the element</param>
        /// <returns>whether there is such an architecture</returns>
        internal static bool HasUnloadedArchitectureOfProject<T>(IAurigaElement element)
        {
            var engineering = element.QueryProject()?.OwnedModelRoots.OfType<ISystemEngineering>().FirstOrDefault();

            return engineering != null && engineering.CountUnloaded<T>(nameof(ISystemEngineering.OwnedArchitectures)) > 0;
        }

        /// <summary>
        /// Tells whether the element at the end of a reference belongs to an engineering level that comes
        /// before the level of another element. An element of a file that is not loaded has no container,
        /// so only its own class tells its level.
        /// </summary>
        /// <param name="candidate">the end of the reference to the element that may be of an earlier level</param>
        /// <param name="current">the element whose level is the point of view</param>
        /// <returns>whether the candidate is of an earlier level</returns>
        internal static bool IsOfEarlierLevel(ReferenceEnd candidate, IAurigaElement current)
        {
            if (candidate.Element != null)
            {
                return IsOfEarlierLevel(candidate.Element, current);
            }

            if (!candidate.IsUnloaded || current.IsInOperationalLevel())
            {
                return false;
            }

            if (current.IsInSystemLevel())
            {
                return candidate.Is<IOperationalAnalysis>();
            }

            if (current.IsInLogicalLevel())
            {
                return candidate.Is<ISystemAnalysis>() || candidate.Is<IOperationalAnalysis>();
            }

            if (current.IsInPhysicalLevel())
            {
                return candidate.Is<ILogicalArchitecture>() || candidate.Is<ILogicalArchitecturePkg>() || candidate.Is<ILogicalComponent>() || candidate.Is<ISystemAnalysis>();
            }

            return current.IsInEpbsLevel()
                   && !(candidate.Is<IEPBSArchitecture>() || candidate.Is<IEPBSArchitecturePkg>() || candidate.Is<IConfigurationItem>());
        }

        /// <summary>
        /// The architecture of a type in the project an element belongs to: the first one of the first
        /// system engineering of the project.
        /// </summary>
        /// <typeparam name="T">the type of the architecture</typeparam>
        /// <param name="element">the element</param>
        /// <param name="hasProject">whether the element is inside a project</param>
        /// <returns>the architecture, or <c>null</c></returns>
        internal static T? QueryArchitectureOfProject<T>(IAurigaElement element, out bool hasProject)
            where T : class
        {
            var project = element.QueryProject();
            hasProject = project != null;

            return project?.OwnedModelRoots.OfType<ISystemEngineering>().FirstOrDefault()?.OwnedArchitectures.OfType<T>().FirstOrDefault();
        }

        /// <summary>
        /// Tells whether an element belongs to an engineering level that comes before the level of another
        /// element. Seen from the physical level only the logical level and the system analysis count as
        /// earlier; seen from the product breakdown every other level does.
        /// </summary>
        /// <param name="candidate">the element that may be of an earlier level</param>
        /// <param name="current">the element whose level is the point of view</param>
        /// <returns>whether the candidate is of an earlier level</returns>
        internal static bool IsOfEarlierLevel(IAurigaElement candidate, IAurigaElement current)
        {
            if (current.IsInOperationalLevel())
            {
                return false;
            }

            if (current.IsInSystemLevel())
            {
                return candidate.IsInOperationalLevel();
            }

            if (current.IsInLogicalLevel())
            {
                return candidate.IsInSystemLevel() || candidate.IsInOperationalLevel();
            }

            if (current.IsInPhysicalLevel())
            {
                return candidate.IsInLogicalLevel() || candidate.IsInSystemLevel();
            }

            return current.IsInEpbsLevel() && !candidate.IsInEpbsLevel();
        }

        /// <summary>
        /// Tells whether a trace is of a kind that a transition from one engineering level to the next
        /// leaves behind: a realization of a component, function, port, exchange, state and the like, or
        /// a transformation link.
        /// </summary>
        /// <param name="trace">the trace</param>
        /// <returns>whether the trace is a trace of a transition</returns>
        internal static bool IsTransitionTrace(IAbstractTrace trace)
        {
            return IsStructuralTransitionTrace(trace) || IsBehaviouralTransitionTrace(trace);
        }

        /// <summary>
        /// Tells whether a component is at the top of the components: not inside another component, directly
        /// or through packages.
        /// </summary>
        /// <param name="component">the component</param>
        /// <returns>whether no component contains it</returns>
        internal static bool IsTopComponent(IComponent component)
        {
            var container = component.Container;

            while (container is IStructure)
            {
                container = container.Container;
            }

            return !(container is IComponent);
        }

        /// <summary>
        /// Tells whether a function is a root function: not inside another function.
        /// </summary>
        /// <param name="function">the function</param>
        /// <returns>whether the function is a root function</returns>
        internal static bool IsRootFunction(IAbstractFunction function)
        {
            return !(function.Container is IAbstractFunction);
        }

        /// <summary>
        /// The components that hold a port that refers to an interface through a property.
        /// </summary>
        /// <param name="element">the interface</param>
        /// <param name="propertyName">the name of the property of the port</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the components</returns>
        internal static IEnumerable<IComponent> QueryComponentsWithPortFor(IInterface element, string propertyName, IModelIndex index)
        {
            return index.QueryReferencers<IPort>(element, propertyName).Select(port => port.Container).OfType<IComponent>();
        }

        /// <summary>
        /// The components of an interface that count for the logical level: the logical components that
        /// use or implement it, and the components with a port that provides or requires it.
        /// </summary>
        /// <param name="element">the interface</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the components</returns>
        internal static IEnumerable<IComponent> QueryLogicalStakeholders(IInterface element, IModelIndex index)
        {
            return element.QueryUserComponents(index).OfType<ILogicalComponent>()
                .Concat<IComponent>(element.QueryImplementorComponents(index).OfType<ILogicalComponent>())
                .Concat(QueryComponentsWithPortFor(element, nameof(IPort.ProvidedInterfaces), index))
                .Concat(QueryComponentsWithPortFor(element, nameof(IPort.RequiredInterfaces), index));
        }

        /// <summary>
        /// The interfaces a component uses, implements, provides and requires, in that order.
        /// </summary>
        /// <param name="component">the component</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the interfaces; one that is reached in two ways is there twice</returns>
        internal static List<IInterface> QueryAllInterfaces(IComponent component, IModelIndex index)
        {
            return component.QueryUsedInterfaces(index)
                .Concat(component.QueryImplementedInterfaces(index))
                .Concat(component.QueryProvidedInterfaces(index))
                .Concat(component.QueryRequiredInterfaces(index))
                .Where(candidate => candidate != null)
                .ToList();
        }

        /// <summary>
        /// Tells whether a trace is a transition trace of the structure of a model.
        /// </summary>
        /// <param name="trace">the trace</param>
        /// <returns>whether it is one</returns>
        private static bool IsStructuralTransitionTrace(IAbstractTrace trace)
        {
            return trace is IComponentRealization
                   || trace is IPortRealization
                   || trace is IInformationRealization
                   || trace is IComponentExchangeRealization
                   || trace is IExchangeItemRealization
                   || trace is ILogicalInterfaceRealization
                   || trace is IContextInterfaceRealization
                   || trace is ITransfoLink;
        }

        /// <summary>
        /// Tells whether a trace is a transition trace of the behaviour of a model.
        /// </summary>
        /// <param name="trace">the trace</param>
        /// <returns>whether it is one</returns>
        private static bool IsBehaviouralTransitionTrace(IAbstractTrace trace)
        {
            return trace is IFunctionRealization
                   || trace is IScenarioRealization
                   || trace is IStateTransitionRealization
                   || trace is IFunctionalExchangeRealization
                   || trace is IFunctionalChainRealization
                   || trace is IAbstractStateRealization
                   || trace is IAbstractCapabilityRealization;
        }
    }
}
