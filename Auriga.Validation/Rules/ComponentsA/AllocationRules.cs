// ------------------------------------------------------------------------------------------------
// <copyright file="AllocationRules.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Rules.ComponentsA
{
    using System.Collections.Generic;
    using System.Linq;

    using Auriga.Extensions;
    using Auriga.Model.Activity;
    using Auriga.Model.Cs;
    using Auriga.Model.Ctx;
    using Auriga.Model.Fa;
    using Auriga.Model.La;
    using Auriga.Model.Modellingcore;
    using Auriga.Model.Oa;
    using Auriga.Model.Pa;
    using Auriga.Validation.Rules.Common;

    /// <summary>
    /// The checks of the category <c>design/well-formedness/components</c> on what is allocated to a
    /// component: roles, functions, functional exchanges and function ports.
    /// </summary>
    public sealed class AllocationRules : RuleChecker
    {
        /// <summary>
        /// DWF_DC_02: a role is allocated by entities only. What allocates it from a file that is not loaded
        /// is judged by the class the model gives for it.
        /// </summary>
        /// <param name="element">the role</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_DC_02")]
        public IEnumerable<Violation> CheckRoleIsAllocatedByEntities(IRole element, IValidationContext context)
        {
            var allocation = element.QueryIncomingTraces(context.Index).FirstOrDefault(trace => trace is IRoleAllocation && !trace.QuerySourceEnd().Is<IEntity>());

            if (allocation != null)
            {
                yield return Violation(element, $"{element.Describe()} is allocated by something that is not an entity.", allocation);
            }
        }

        /// <summary>
        /// DWF_DC_11: a function is allocated by components of its own engineering level. A component of a
        /// file that is not loaded is judged by the class the model gives for it.
        /// </summary>
        /// <param name="element">the function</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_DC_11")]
        public IEnumerable<Violation> CheckFunctionIsAllocatedAtItsLevel(IAbstractFunction element, IValidationContext context)
        {
            var allocation = QueryAllocations(element, context.Index).FirstOrDefault(candidate => !IsAllocatorOfSameLevel(element, candidate.QuerySourceEnd()));

            if (allocation != null)
            {
                yield return Violation(element, $"{element.Describe()} is allocated by something that is not a component of its engineering level.", allocation);
            }
        }

        /// <summary>
        /// DWF_DC_12: a function is allocated once at most.
        /// </summary>
        /// <param name="element">the function</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_DC_12")]
        public IEnumerable<Violation> CheckFunctionIsAllocatedOnce(IAbstractFunction element, IValidationContext context)
        {
            var allocations = QueryAllocations(element, context.Index).ToArray();

            if (allocations.Length > 1)
            {
                yield return Violation(element, $"{element.Describe()} is allocated {allocations.Length} times: a function is allocated to one component at most.", allocations);
            }
        }

        /// <summary>
        /// DWF_DC_13: the functional exchanges a component exchange allocates are of the engineering level of
        /// the component exchange.
        /// </summary>
        /// <param name="element">the component exchange</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_DC_13")]
        public IEnumerable<Violation> CheckAllocatedFunctionalExchangesAreOfLevelOfExchange(IComponentExchange element, IValidationContext context)
        {
            var level = element.QueryFirstContainer<IBlockArchitecture>();

            if (level == null || element is IPhysicalLink)
            {
                yield break;
            }

            foreach (var exchange in element.QueryAllocatedFunctionalExchanges(context.Index))
            {
                var levelOfExchange = exchange.QueryFirstContainer<IBlockArchitecture>();

                if (levelOfExchange != null && !ReferenceEquals(levelOfExchange, level))
                {
                    yield return Violation(
                        element,
                        $"{element.Describe()} of {level.Describe()} allocates {exchange.Describe()}, which is of {levelOfExchange.Describe()}.",
                        exchange);
                }
            }
        }

        /// <summary>
        /// DWF_DC_14: a component port allocates function ports only, and the function of such a port is
        /// allocated to the component of the component port or to a component below it. Nothing is said of a
        /// function port of a file that is not loaded, whose function cannot be found; a function of such a
        /// file is allocated to no component.
        /// </summary>
        /// <param name="element">the component port</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_DC_14")]
        public IEnumerable<Violation> CheckPortAllocationsAreConsistent(IComponentPort element, IValidationContext context)
        {
            foreach (var allocation in element.QueryOutgoingPortAllocations(context.Index))
            {
                var target = allocation.QueryTargetEnd();

                if (allocation.SourceElement is IComponentPort && target.IsUnloadedOf<IActivityNode>())
                {
                    if (target.Is<IAbstractFunction>() && allocation.SourceElement.Container is IComponent)
                    {
                        yield return Violation(
                            element,
                            $"{element.Describe()} allocates {target.Describe()}, but its component and the components below it do not allocate that function.",
                            allocation);

                        yield break;
                    }

                    continue;
                }

                if (!(allocation.SourceElement is IComponentPort port) || !(allocation.TargetElement is IActivityNode node))
                {
                    yield return Violation(element, $"{element.Describe()} allocates something that is not a port of a function.", allocation);

                    yield break;
                }

                if (!IsFunctionAllocatedToComponentOfPort(port, node, context.Index))
                {
                    yield return Violation(
                        element,
                        $"{element.Describe()} allocates {node.Describe()}, but its component and the components below it do not allocate the function of that port.",
                        allocation,
                        node);

                    yield break;
                }
            }
        }

        /// <summary>
        /// DWF_DC_15: a function that is allocated to a component is a leaf.
        /// </summary>
        /// <param name="element">the function</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_DC_15")]
        public IEnumerable<Violation> CheckAllocatedFunctionIsLeaf(IAbstractFunction element, IValidationContext context)
        {
            if (QueryAllocations(element, context.Index).Any() && !element.IsLeaf(context.Index))
            {
                yield return Violation(element, $"{element.Describe()} is allocated to a component, but it is not a leaf function.");
            }
        }

        /// <summary>
        /// The allocations of a function to a component, among the traces that arrive at the function.
        /// </summary>
        /// <param name="function">the function</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the allocations</returns>
        private static IEnumerable<IComponentFunctionalAllocation> QueryAllocations(IAbstractFunction function, IModelIndex index)
        {
            return function.QueryIncomingTraces(index).OfType<IComponentFunctionalAllocation>();
        }

        /// <summary>
        /// Tells whether what allocates a function is a component of the engineering level of the function.
        /// Only the functions of the system analysis and of the logical and physical architectures are
        /// judged.
        /// </summary>
        /// <param name="function">the function</param>
        /// <param name="allocator">the source of the allocation, loaded or not</param>
        /// <returns>whether the levels are the same</returns>
        private static bool IsAllocatorOfSameLevel(IAbstractFunction function, ReferenceEnd allocator)
        {
            return (!(function is ILogicalFunction) || allocator.Is<ILogicalComponent>())
                   && (!(function is ISystemFunction) || allocator.Is<ISystemComponent>())
                   && (!(function is IPhysicalFunction) || allocator.Is<IPhysicalComponent>());
        }

        /// <summary>
        /// Tells whether the function of a function port is allocated to the component of a component port,
        /// or to a component below that one. Nothing is wrong when the component or the function cannot be
        /// found.
        /// </summary>
        /// <param name="port">the component port</param>
        /// <param name="node">the function port, or the function itself</param>
        /// <param name="index">the index of the model</param>
        /// <returns>whether the allocation of the port agrees with that of the function</returns>
        private static bool IsFunctionAllocatedToComponentOfPort(IComponentPort port, IActivityNode node, IModelIndex index)
        {
            var function = node as IAbstractFunction ?? node.QueryFirstContainer<IAbstractFunction>();

            if (!(port.Container is IComponent component) || function == null)
            {
                return true;
            }

            var components = component.QuerySelfAndSubUsedAndDeployedComponents(index);

            return function.QueryAllocationBlocks(index).Any(block => components.Contains(block));
        }
    }
}
