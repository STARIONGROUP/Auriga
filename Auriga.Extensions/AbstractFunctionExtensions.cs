// ------------------------------------------------------------------------------------------------
// <copyright file="AbstractFunctionExtensions.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Extensions
{
    using System.Collections.Concurrent;
    using System.Collections.Generic;
    using System.Linq;
    using System;

    using Auriga.Core;
    using Auriga.Model.Activity;
    using Auriga.Model.Capellacommon;
    using Auriga.Model.Capellacore;
    using Auriga.Model.Cs;
    using Auriga.Model.Ctx;
    using Auriga.Model.Epbs;
    using Auriga.Model.Fa;
    using Auriga.Model.Information.Communication;
    using Auriga.Model.Information;
    using Auriga.Model.Interaction;
    using Auriga.Model.La;
    using Auriga.Model.Modellingcore;
    using Auriga.Model.Oa;
    using Auriga.Model.Pa;

    /// <summary>
    /// Query extensions for <see cref="Auriga.Model.Fa.IAbstractFunction"/> — the base of the Arcadia
    /// functions (operational activity, system / logical / physical function) — covering their ports,
    /// component allocation, and cross-layer realization.
    /// </summary>
    public static class AbstractFunctionExtensions
    {
        /// <summary>
        /// Queries the function ports of this function — its input and output function ports, gathered from
        /// the underlying action's <c>Inputs</c> and <c>Outputs</c> pins.
        /// </summary>
        /// <param name="function">the function whose ports are queried</param>
        /// <returns>the function's input and output ports</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="function"/> is <c>null</c></exception>
        public static IEnumerable<Auriga.Model.Fa.IFunctionPort> QueryFunctionPorts(this Auriga.Model.Fa.IAbstractFunction function)
        {
            if (function is null)
            {
                throw new ArgumentNullException(nameof(function));
            }

            // Every function is an activity action (IAbstractFunction inherits Activity.IAbstractAction),
            // so its ports are its input and output pins.
            var action = (Auriga.Model.Activity.IAbstractAction)function;

            return action.Inputs.OfType<Auriga.Model.Fa.IFunctionPort>()
                .Concat(action.Outputs.OfType<Auriga.Model.Fa.IFunctionPort>());
        }

        /// <summary>
        /// Queries the blocks (typically components) this function is allocated to, by scanning the model
        /// for the component-functional allocations that reference this function.
        /// </summary>
        /// <param name="function">the allocated function</param>
        /// <returns>the distinct blocks the function is allocated to</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="function"/> is <c>null</c></exception>
        public static IEnumerable<Auriga.Model.Fa.IAbstractFunctionalBlock> QueryAllocatingBlocks(this Auriga.Model.Fa.IAbstractFunction function)
        {
            if (function is null)
            {
                throw new ArgumentNullException(nameof(function));
            }

            return function.QueryRoot().QueryAllContainedElements()
                .OfType<Auriga.Model.Fa.IComponentFunctionalAllocation>()
                .Where(allocation => allocation.QueryEndpoints().Contains(function))
                .SelectMany(allocation => allocation.QueryEndpoints().OfType<Auriga.Model.Fa.IAbstractFunctionalBlock>())
                .Distinct();
        }

        /// <summary>
        /// Determines whether this function is allocated to <paramref name="block"/> (for example, whether a
        /// system function is allocated to a given system component).
        /// </summary>
        /// <param name="function">the function to test</param>
        /// <param name="block">the candidate allocating block</param>
        /// <returns><c>true</c> when the function is among <paramref name="block"/>'s allocated functions</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="function"/> or <paramref name="block"/> is <c>null</c></exception>
        public static bool IsAllocatedTo(this Auriga.Model.Fa.IAbstractFunction function, Auriga.Model.Fa.IAbstractFunctionalBlock block)
        {
            if (function is null)
            {
                throw new ArgumentNullException(nameof(function));
            }

            if (block is null)
            {
                throw new ArgumentNullException(nameof(block));
            }

            return block.QueryAllocatedFunctions().Contains(function);
        }

        /// <summary>
        /// Queries the functions this function realizes — the counterpart functions of its owned function
        /// realizations. For a lower-layer function this yields the higher-layer functions it fulfils (for
        /// example a physical function realizing logical functions).
        /// </summary>
        /// <param name="function">the realizing function</param>
        /// <returns>the distinct functions realized by this function</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="function"/> is <c>null</c></exception>
        public static IEnumerable<Auriga.Model.Fa.IAbstractFunction> QueryRealizedFunctions(this Auriga.Model.Fa.IAbstractFunction function)
        {
            if (function is null)
            {
                throw new ArgumentNullException(nameof(function));
            }

            return function.OwnedFunctionRealizations
                .SelectMany(realization => realization.QueryEndpoints())
                .OfType<Auriga.Model.Fa.IAbstractFunction>()
                .Where(other => !ReferenceEquals(other, function))
                .Distinct();
        }

        /// <summary>
        /// Queries the functions that realize this function — the model's functions whose owned function
        /// realizations point at this function. The inverse of <see cref="QueryRealizedFunctions"/>.
        /// </summary>
        /// <param name="function">the realized function</param>
        /// <returns>the distinct functions that realize this function</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="function"/> is <c>null</c></exception>
        public static IEnumerable<Auriga.Model.Fa.IAbstractFunction> QueryRealizingFunctions(this Auriga.Model.Fa.IAbstractFunction function)
        {
            if (function is null)
            {
                throw new ArgumentNullException(nameof(function));
            }

            return function.QueryRoot().QueryAllContainedElements()
                .OfType<Auriga.Model.Fa.IAbstractFunction>()
                .Where(candidate => candidate.QueryRealizedFunctions().Contains(function));
        }

        /// <summary>
        /// The exchange items of the ports of a function.
        /// </summary>
        /// <param name="function">the function</param>
        /// <returns>the exchange items, each once</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="function"/> is <c>null</c></exception>
        public static HashSet<IExchangeItem> QueryPortExchangeItems(this IAbstractFunction function)
        {
            Guard.NotNull(function, nameof(function));

            var ports = function.Inputs.OfType<IFunctionPort>().Concat(function.Outputs.OfType<IFunctionPort>());

            return new HashSet<IExchangeItem>(ports.SelectMany(FunctionPortExtensions.QueryPortExchangeItems).Where(item => item != null));
        }

        /// <summary>
        /// Tells whether a port of a function has an exchange item that is in a file that is not loaded.
        /// </summary>
        /// <param name="function">the function</param>
        /// <returns>whether one of its ports has such an exchange item</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="function"/> is <c>null</c></exception>
        public static bool HasUnloadedPortExchangeItems(this IAbstractFunction function)
        {
            Guard.NotNull(function, nameof(function));

            return function.Inputs.OfType<IFunctionPort>().Concat(function.Outputs.OfType<IFunctionPort>()).Any(port => port.CountUnloadedPortExchangeItems() > 0);
        }

        /// <summary>
        /// Tells whether a function is allocated to a block or, for an operational activity, to a role that
        /// is in a file that is not loaded.
        /// </summary>
        /// <param name="function">the function</param>
        /// <param name="index">the index of the model</param>
        /// <returns>whether an allocation of the function comes from such a block or role</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="function"/> or <paramref name="index"/> is <c>null</c></exception>
        public static bool IsAllocatedToUnloaded(this IAbstractFunction function, IModelIndex index)
        {
            Guard.NotNull(function, nameof(function));
            Guard.NotNull(index, nameof(index));

            if (function.QueryComponentFunctionalAllocations(index)
                .Any(allocation => allocation.LeadsToUnloaded<IAbstractFunctionalBlock>(nameof(IComponentFunctionalAllocation.SourceElement), allocation.SourceElement)))
            {
                return true;
            }

            return function is IOperationalActivity activity
                   && activity.QueryActivityAllocations(index).Any(allocation => allocation.LeadsToUnloaded<IRole>(nameof(IActivityAllocation.SourceElement), allocation.SourceElement));
        }

        /// <summary>
        /// The components a function is allocated to; when it is allocated to none, the components that the
        /// functions inside it are allocated to.
        /// </summary>
        /// <param name="function">the function</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the components, one for each allocation</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="function"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IReadOnlyList<IComponent> QueryPerformingComponents(this IAbstractFunction function, IModelIndex index)
        {
            Guard.NotNull(function, nameof(function));
            Guard.NotNull(index, nameof(index));

            var own = function.QueryAllocationBlocks(index).OfType<IComponent>().ToList();

            if (own.Count > 0)
            {
                return own;
            }

            return function.QueryFunctionsInside()
                .SelectMany(inner => inner.QueryAllocationBlocks(index).OfType<IComponent>())
                .ToList();
        }

        /// <summary>
        /// The functions inside a function: those it owns and those in the function packages it owns, at
        /// every depth.
        /// </summary>
        /// <param name="function">the function</param>
        /// <returns>the functions inside, without the function itself</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="function"/> is <c>null</c></exception>
        public static IEnumerable<IAbstractFunction> QueryFunctionsInside(this IAbstractFunction function)
        {
            Guard.NotNull(function, nameof(function));

            return QueryFunctionsInsideIterator(function);
        }

        /// <summary>
        /// The functions inside a function: those it owns and those in the function packages it owns, at
        /// every depth.
        /// </summary>
        /// <param name="function">the function</param>
        /// <returns>the functions inside, without the function itself</returns>
        private static IEnumerable<IAbstractFunction> QueryFunctionsInsideIterator(IAbstractFunction function)
        {
            var pending = new Stack<IAurigaElement>();
            pending.Push(function);

            while (pending.Count > 0)
            {
                foreach (var child in pending.Pop().QueryContainedElements())
                {
                    if (child is IAbstractFunction inner)
                    {
                        yield return inner;
                    }

                    if (child is IAbstractFunction || child is IFunctionPkg)
                    {
                        pending.Push(child);
                    }
                }
            }
        }

        /// <summary>
        /// The functions without a sub function below a function, at any depth.
        /// </summary>
        /// <param name="function">the function</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the leaf functions below the function</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="function"/> or <paramref name="index"/> is <c>null</c></exception>
        public static List<IAbstractFunction> QueryLeaves(this IAbstractFunction function, IModelIndex index)
        {
            Guard.NotNull(function, nameof(function));
            Guard.NotNull(index, nameof(index));

            var leaves = new List<IAbstractFunction>();
            var done = new HashSet<IAbstractFunction> { function };
            var pending = new Stack<IAbstractFunction>(function.QuerySubFunctions(index));

            while (pending.Count > 0)
            {
                var current = pending.Pop();

                if (!done.Add(current))
                {
                    continue;
                }

                var children = current.QuerySubFunctions(index).ToList();

                if (children.Count == 0)
                {
                    leaves.Add(current);
                }

                foreach (var child in children)
                {
                    pending.Push(child);
                }
            }

            return leaves;
        }

        /// <summary>
        /// The edges that arrive at a function: those at its input ports, or, for a function without input
        /// ports, those that have the function itself as their target. The query of <c>ActivityNode.incoming</c>
        /// gives only the latter.
        /// </summary>
        /// <param name="function">the function</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the edges</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="function"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IActivityEdge> QueryIncomingEdges(this IAbstractFunction function, IModelIndex index)
        {
            Guard.NotNull(function, nameof(function));
            Guard.NotNull(index, nameof(index));

            return function.Inputs.Count == 0
                ? ((IActivityNode)function).QueryIncoming(index)
                : function.Inputs.SelectMany(port => port.QueryIncoming(index));
        }

        /// <summary>
        /// The edges that leave a function: those at its output ports, or, for a function without output
        /// ports, those that have the function itself as their source. The query of <c>ActivityNode.outgoing</c>
        /// gives only the latter.
        /// </summary>
        /// <param name="function">the function</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the edges</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="function"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IActivityEdge> QueryOutgoingEdges(this IAbstractFunction function, IModelIndex index)
        {
            Guard.NotNull(function, nameof(function));
            Guard.NotNull(index, nameof(index));

            return function.Outputs.Count == 0
                ? ((IActivityNode)function).QueryOutgoing(index)
                : function.Outputs.SelectMany(port => port.QueryOutgoing(index));
        }

        /// <summary>
        /// The kind of a function, where a function that states no kind is an ordinary function.
        /// </summary>
        /// <param name="function">the function</param>
        /// <returns>the kind</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="function"/> is <c>null</c></exception>
        public static FunctionKind KindOrDefault(this IAbstractFunction function)
        {
            Guard.NotNull(function, nameof(function));

            return function.Kind ?? FunctionKind.FUNCTION;
        }

        /// <summary>
        /// Names a kind of function for a message, in lower case, such as <c>duplicate</c>.
        /// </summary>
        /// <param name="kind">the kind</param>
        /// <returns>the name</returns>
        public static string DescribeKind(this FunctionKind kind)
        {
            return kind.ToString().ToLowerInvariant();
        }

        /// <summary>
        /// Tells whether a function is a leaf: it has no sub functions.
        /// </summary>
        /// <param name="function">the function</param>
        /// <param name="index">the index of the model</param>
        /// <returns>whether the function has no sub functions</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="function"/> or <paramref name="index"/> is <c>null</c></exception>
        public static bool IsLeaf(this IAbstractFunction function, IModelIndex index)
        {
            Guard.NotNull(function, nameof(function));
            Guard.NotNull(index, nameof(index));

            return !function.QuerySubFunctions(index).Any();
        }

        /// <summary>
        /// The root function of an architecture: the first function in its package of functions, whatever
        /// the level of that package.
        /// </summary>
        /// <param name="architecture">the architecture, which may be absent</param>
        /// <returns>the root function, or <c>null</c> when there is none</returns>
        public static IAbstractFunction? QueryRootFunction(this IBlockArchitecture? architecture)
        {
            return architecture?.OwnedFunctionPkg switch
            {
                IOperationalActivityPkg package => package.OwnedOperationalActivities.FirstOrDefault(),
                ISystemFunctionPkg package => package.OwnedSystemFunctions.FirstOrDefault(),
                ILogicalFunctionPkg package => package.OwnedLogicalFunctions.FirstOrDefault(),
                IPhysicalFunctionPkg package => package.OwnedPhysicalFunctions.FirstOrDefault(),
                _ => null,
            };
        }

        /// <summary>
        /// The function an element belongs to: the element itself when it is a function, and otherwise the
        /// nearest function that contains it, as for a port of a function.
        /// </summary>
        /// <param name="element">the element, which may be absent</param>
        /// <returns>the function, or <c>null</c> when the element is absent or is in no function</returns>
        public static IAbstractFunction? QueryRelatedFunction(this IAurigaElement? element)
        {
            return element?.QuerySelfAndAncestors().OfType<IAbstractFunction>().FirstOrDefault();
        }
    }
}
