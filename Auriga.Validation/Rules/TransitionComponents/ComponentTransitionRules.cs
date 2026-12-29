// ------------------------------------------------------------------------------------------------
// <copyright file="ComponentTransitionRules.cs" company="Starion Group S.A.">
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

    using Auriga.Extensions;
    using Auriga.Model.Cs;
    using Auriga.Model.Ctx;
    using Auriga.Model.Epbs;
    using Auriga.Model.Fa;
    using Auriga.Model.La;
    using Auriga.Model.Modellingcore;
    using Auriga.Model.Pa;
    using Auriga.Validation.Rules.Common;
    using Auriga.Validation.Rules.TransitionDataflows;

    /// <summary>
    /// The checks of the category <c>transition/consistency/components</c> on architectures, components and
    /// allocations: whether they realize what they should of the previous engineering level.
    /// </summary>
    public sealed class ComponentTransitionRules : RuleChecker
    {
        /// <summary>
        /// TC_DC_03: a realization that arrives at a logical architecture comes from a physical architecture.
        /// A physical architecture of a file that is not loaded is one.
        /// </summary>
        /// <param name="element">the logical architecture</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("TC_DC_03")]
        public IEnumerable<Violation> CheckLogicalArchitectureIsRealizedByPhysicalArchitecture(ILogicalArchitecture element, IValidationContext context)
        {
            var realization = element.QueryIncomingTraces(context.Index).FirstOrDefault(trace =>
                trace is ILogicalArchitectureRealization
                && !(trace.SourceElement is IPhysicalArchitecture)
                && !trace.HasUnloadedSource<IPhysicalArchitecture>());

            if (realization != null)
            {
                yield return Violation(element, $"{element.Describe()} is the target of a logical architecture realization that does not come from a physical architecture.", realization);
            }
        }

        /// <summary>
        /// TC_DC_04: a configuration item realizes physical components, physical links and physical ports
        /// only. One of those in a file that is not loaded is accepted; another element of such a file is
        /// reported.
        /// </summary>
        /// <param name="element">the configuration item</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("TC_DC_04")]
        public IEnumerable<Violation> CheckConfigurationItemRealizesPhysicalArtifacts(IConfigurationItem element, IValidationContext context)
        {
            var realization = element.OwnedPhysicalArtifactRealizations
                .FirstOrDefault(candidate =>
                    !(candidate.TargetElement is IPhysicalComponent || candidate.TargetElement is IPhysicalLink || candidate.TargetElement is IPhysicalPort)
                    && !candidate.HasUnloadedTarget<IAbstractPhysicalArtifact>());

            if (realization == null)
            {
                yield break;
            }

            if (realization.QueryTargetEnd().IsUnloaded)
            {
                yield return Violation(element, $"{element.Describe()} realizes an element of a file that is not loaded, which is not a physical component, a physical link or a physical port.", realization);
            }
            else if (realization.TargetElement == null)
            {
                yield return Violation(element, $"{element.Describe()} has a physical artifact realization that realizes nothing.", realization);
            }
            else
            {
                yield return Violation(element, $"{element.Describe()} realizes {realization.TargetElement.Describe()}, which is not a physical component, a physical link or a physical port.", realization.TargetElement);
            }
        }

        /// <summary>
        /// TC_DC_07: a functional allocation that has a trace to a functional allocation of the previous
        /// level allocates a function that realizes the function of that allocation, or a function inside
        /// one, to a component that realizes the component of that allocation, or a component inside one.
        /// A realized allocation of a file that is not loaded counts as one that is not followed, and so
        /// does a function or a component of such a file.
        /// </summary>
        /// <param name="element">the functional allocation</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("TC_DC_07")]
        public IEnumerable<Violation> CheckFunctionalAllocationFollowsRealizedAllocation(IComponentFunctionalAllocation element, IValidationContext context)
        {
            var index = context.Index;
            var previousAllocations = element.QueryTraceTargets<IComponentFunctionalAllocation>(index);
            var functionFollows = false;
            var componentFollows = false;

            foreach (var previous in previousAllocations)
            {
                var previousFunction = previous.QueryTargetEnd();

                if (previousFunction.Is<IAbstractFunction>())
                {
                    functionFollows |= TransitionDataflowsHelpers.IsInFunctionTracedTo(element.QueryFunction(index), previousFunction.Element as IAbstractFunction, index);

                    var holds = IsInComponentTracedTo(element, previous, index);

                    if (holds == null)
                    {
                        // Capella stops with an error or does not end here, and reports nothing
                        yield break;
                    }

                    componentFollows |= holds.Value;
                }

                if (functionFollows && componentFollows)
                {
                    yield break;
                }
            }

            if (previousAllocations.Count != 0 || element.HasTraceToUnloaded<IComponentFunctionalAllocation>(index))
            {
                yield return Violation(element, "The functional allocation realizes a functional allocation of the previous level, but its function and its component do not both follow the function and the component of such an allocation.", previousAllocations.ToArray());
            }
        }

        /// <summary>
        /// TC_DC_08: an allocation of a functional exchange to a component exchange that has a trace to such
        /// an allocation of the previous level joins a component exchange and a functional exchange that
        /// have a trace to those of that allocation. A realized allocation of a file that is not loaded has
        /// no exchanges to follow, so it is reported unless another one is followed.
        /// </summary>
        /// <param name="element">the allocation</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("TC_DC_08")]
        public IEnumerable<Violation> CheckExchangeAllocationFollowsRealizedAllocation(IComponentExchangeFunctionalExchangeAllocation element, IValidationContext context)
        {
            var index = context.Index;
            var previousAllocations = element.QueryTraceTargets<IComponentExchangeFunctionalExchangeAllocation>(index);

            if (previousAllocations.Count == 0 && !element.HasTraceToUnloaded<IComponentExchangeFunctionalExchangeAllocation>(index))
            {
                yield break;
            }

            var follows = previousAllocations.Any(previous =>
                TransitionDataflowsHelpers.IsTracedTo(element.QueryAllocatingComponentExchange(index), previous.QueryAllocatingComponentExchange(index), index)
                && TransitionDataflowsHelpers.IsTracedTo(element.QueryAllocatedFunctionalExchange(index), previous.QueryAllocatedFunctionalExchange(index), index));

            if (!follows)
            {
                yield return Violation(element, "The allocation of a functional exchange to a component exchange realizes such an allocation of the previous level, but its two exchanges do not both realize the exchanges of such an allocation.", previousAllocations.ToArray());
            }
        }

        /// <summary>
        /// TC_DC_09: a physical component that is not an actor and is inside another physical component
        /// realizes a logical component. A logical component of a file that is not loaded is one.
        /// </summary>
        /// <param name="element">the physical component</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("TC_DC_09")]
        public IEnumerable<Violation> CheckPhysicalComponentRealizesLogicalComponent(IPhysicalComponent element, IValidationContext context)
        {
            if (!element.Actor && element.Container is IPhysicalComponent && !RealizesLogicalComponent(element, context.Index))
            {
                yield return Violation(element, $"{element.Describe()} does not realize a logical component.");
            }
        }

        /// <summary>
        /// TC_DC_10: a logical actor realizes an actor of the system analysis. A component of the system
        /// analysis of a file that is not loaded is one.
        /// </summary>
        /// <param name="element">the logical component</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("TC_DC_10")]
        public IEnumerable<Violation> CheckLogicalActorRealizesSystemActor(ILogicalComponent element, IValidationContext context)
        {
            if (element.Actor && !RealizesSystemComponent(element, context.Index))
            {
                yield return Violation(element, $"The actor {element.Describe()} does not realize a component of the system analysis.");
            }
        }

        /// <summary>
        /// TC_DC_12: the root logical component realizes a component of the system analysis. A component of
        /// the system analysis of a file that is not loaded is one.
        /// </summary>
        /// <param name="element">the logical component</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("TC_DC_12")]
        public IEnumerable<Violation> CheckRootLogicalComponentRealizesSystem(ILogicalComponent element, IValidationContext context)
        {
            if (!element.Actor && element.IsRootComponent(context.Index) && !RealizesSystemComponent(element, context.Index))
            {
                return ReportRootWithoutRealization(element, "system analysis", context.Index);
            }

            return Enumerable.Empty<Violation>();
        }

        /// <summary>
        /// TC_DC_13: the root physical component realizes a logical component. A logical component of a file
        /// that is not loaded is one.
        /// </summary>
        /// <param name="element">the physical component</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("TC_DC_13")]
        public IEnumerable<Violation> CheckRootPhysicalComponentRealizesLogicalSystem(IPhysicalComponent element, IValidationContext context)
        {
            if (!element.Actor && element.IsRootComponent(context.Index) && !RealizesLogicalComponent(element, context.Index))
            {
                return ReportRootWithoutRealization(element, "logical architecture", context.Index);
            }

            return Enumerable.Empty<Violation>();
        }

        /// <summary>
        /// Reports the root component of an architecture that realizes no component of the previous level.
        /// </summary>
        /// <param name="root">the root component</param>
        /// <param name="previousLevel">the name of the previous level, for the message</param>
        /// <param name="index">the index of the model</param>
        /// <returns>
        /// one violation; none when the model has no architecture of the previous level, where Capella stops
        /// with an error. An architecture of the previous level in a file that is not loaded has no root
        /// component.
        /// </returns>
        private static IEnumerable<Violation> ReportRootWithoutRealization(IComponent root, string previousLevel, IModelIndex index)
        {
            var architecture = root.QueryBlockArchitecture();
            IComponent? previousRoot = null;

            if (!TransitionComponentsHelpers.IsPreviousArchitectureUnloaded(architecture, index))
            {
                var previous = architecture.QueryPreviousArchitecture(index);

                if (previous == null)
                {
                    yield break;
                }

                previousRoot = previous.QuerySystem(index);
            }

            if (previousRoot == null)
            {
                yield return Violation(root, $"The root component {root.Describe()} does not realize the root component of the {previousLevel}.");
            }
            else
            {
                yield return Violation(root, $"The root component {root.Describe()} does not realize the root component of the {previousLevel}, {previousRoot.Describe()}.", previousRoot);
            }
        }

        /// <summary>
        /// Tells whether the component of a functional allocation is, or is inside, a component that has a
        /// trace to the block of a functional allocation of the previous level. A block of a file that is not
        /// loaded has no traces, and a component of such a file is inside no component.
        /// </summary>
        /// <param name="current">the functional allocation of the current level</param>
        /// <param name="previous">the functional allocation of the previous level</param>
        /// <param name="index">the index of the model</param>
        /// <returns>
        /// whether such a component exists, or <c>null</c> when there is no block of the previous level or a
        /// component is made of itself
        /// </returns>
        private static bool? IsInComponentTracedTo(IComponentFunctionalAllocation current, IComponentFunctionalAllocation previous, IModelIndex index)
        {
            var previousBlock = previous.QuerySourceEnd();

            if (!previousBlock.Is<IAbstractFunctionalBlock>())
            {
                return null;
            }

            var currentBlock = current.QuerySourceEnd();

            if (!(previousBlock.Element is ITraceableElement traceable) || !currentBlock.Is<IComponent>())
            {
                return false;
            }

            var component = currentBlock.Element as IComponent;

            foreach (var realizing in traceable.QueryTraceSources<IAbstractFunctionalBlock>(index).OfType<IComponent>())
            {
                if (ReferenceEquals(realizing, component))
                {
                    return true;
                }

                var holds = TransitionComponentsHelpers.IsComponentAncestor(realizing, component, index);

                if (holds != false)
                {
                    return holds;
                }
            }

            return false;
        }

        /// <summary>
        /// Tells whether a physical component realizes a logical component, loaded or not.
        /// </summary>
        /// <param name="component">the physical component</param>
        /// <param name="index">the index of the model</param>
        /// <returns>whether it realizes one</returns>
        private static bool RealizesLogicalComponent(IPhysicalComponent component, IModelIndex index)
        {
            return component.QueryRealizedLogicalComponents(index).Any() || RealizesUnloaded<ILogicalComponent>(component, index);
        }

        /// <summary>
        /// Tells whether a logical component realizes a component of the system analysis, loaded or not.
        /// </summary>
        /// <param name="component">the logical component</param>
        /// <param name="index">the index of the model</param>
        /// <returns>whether it realizes one</returns>
        private static bool RealizesSystemComponent(ILogicalComponent component, IModelIndex index)
        {
            return component.QueryRealizedSystemComponents(index).Any() || RealizesUnloaded<ISystemComponent>(component, index);
        }

        /// <summary>
        /// Tells whether a component has a component realization to an element of a file that is not loaded
        /// and that the model says is of a type.
        /// </summary>
        /// <typeparam name="T">the type of the element that is realized</typeparam>
        /// <param name="component">the component</param>
        /// <param name="index">the index of the model</param>
        /// <returns>whether it has such a realization</returns>
        private static bool RealizesUnloaded<T>(IComponent component, IModelIndex index)
        {
            return component.QueryOutgoingTraces(index).OfType<IComponentRealization>().Any(realization => realization.HasUnloadedTarget<T>());
        }
    }
}
