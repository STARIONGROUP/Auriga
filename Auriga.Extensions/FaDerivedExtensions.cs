// ------------------------------------------------------------------------------------------------
// <copyright file="FaDerivedExtensions.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Extensions
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    using Auriga.Model.Activity;
    using Auriga.Model.Capellacommon;
    using Auriga.Model.Capellacore;
    using Auriga.Model.Cs;
    using Auriga.Model.Ctx;
    using Auriga.Model.Fa;
    using Auriga.Model.Information;
    using Auriga.Model.Interaction;
    using Auriga.Model.La;
    using Auriga.Model.Modellingcore;
    using Auriga.Model.Oa;
    using Auriga.Model.Pa;

    /// <summary>
    /// Calculates the derived features of the package <c>fa</c>: functions, functional and component
    /// exchanges, ports, functional chains and the allocations between them. The generated properties for
    /// them are always empty, because Auriga holds a model as it is stored; these queries give what Capella
    /// shows for them.
    /// </summary>
    /// <remarks>
    /// There is one query for each derived feature, named <c>Query</c> and the name of the feature, on the
    /// interface that declares the feature. A feature with many values gives a sequence that is never
    /// <c>null</c>; a feature with one value gives <c>null</c> when there is none.
    /// </remarks>
    public static class FaDerivedExtensions
    {
        /// <summary>
        /// The blocks a function is allocated to (<c>AbstractFunction.allocationBlocks</c>): the block of
        /// each allocation that arrives at the function.
        /// </summary>
        /// <param name="function">the function</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the blocks, one for each allocation that has a block</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="function"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IAbstractFunctionalBlock> QueryAllocationBlocks(this IAbstractFunction function, IModelIndex index)
        {
            Guard.NotNull(function, nameof(function));
            Guard.NotNull(index, nameof(index));

            return function.QueryComponentFunctionalAllocations(index).Select(allocation => allocation.QueryBlock(index)).OfType<IAbstractFunctionalBlock>();
        }

        /// <summary>
        /// The allocations of a function to a block (<c>AbstractFunction.componentFunctionalAllocations</c>):
        /// the traces of that kind that have the function as their target.
        /// </summary>
        /// <param name="function">the function</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the allocations</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="function"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IComponentFunctionalAllocation> QueryComponentFunctionalAllocations(this IAbstractFunction function, IModelIndex index)
        {
            Guard.NotNull(function, nameof(function));
            Guard.NotNull(index, nameof(index));

            return function.QueryIncomingTraces(index).OfType<IComponentFunctionalAllocation>();
        }

        /// <summary>
        /// The realizations that arrive at a function (<c>AbstractFunction.inFunctionRealizations</c>): those
        /// of the functions that realize it.
        /// </summary>
        /// <param name="function">the function</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the realizations</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="function"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IFunctionRealization> QueryInFunctionRealizations(this IAbstractFunction function, IModelIndex index)
        {
            Guard.NotNull(function, nameof(function));
            Guard.NotNull(index, nameof(index));

            return function.QueryIncomingTraces(index).OfType<IFunctionRealization>();
        }

        /// <summary>
        /// The realizations that leave a function (<c>AbstractFunction.outFunctionRealizations</c>): those
        /// to the functions it realizes.
        /// </summary>
        /// <param name="function">the function</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the realizations</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="function"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IFunctionRealization> QueryOutFunctionRealizations(this IAbstractFunction function, IModelIndex index)
        {
            Guard.NotNull(function, nameof(function));
            Guard.NotNull(index, nameof(index));

            return function.QueryOutgoingTraces(index).OfType<IFunctionRealization>();
        }

        /// <summary>
        /// The capabilities of the system analysis that involve a function
        /// (<c>AbstractFunction.involvingCapabilities</c>).
        /// </summary>
        /// <param name="function">the function</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the capabilities, one for each involvement</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="function"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<ICapability> QueryInvolvingCapabilities(this IAbstractFunction function, IModelIndex index)
        {
            Guard.NotNull(function, nameof(function));
            Guard.NotNull(index, nameof(index));

            return InvolvingInvolvements(function, index).OfType<IAbstractFunctionAbstractCapabilityInvolvement>().Select(Involver).OfType<ICapability>();
        }

        /// <summary>
        /// The capability realizations that involve a function
        /// (<c>AbstractFunction.involvingCapabilityRealizations</c>).
        /// </summary>
        /// <param name="function">the function</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the capability realizations, one for each involvement</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="function"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<ICapabilityRealization> QueryInvolvingCapabilityRealizations(this IAbstractFunction function, IModelIndex index)
        {
            Guard.NotNull(function, nameof(function));
            Guard.NotNull(index, nameof(index));

            return InvolvingInvolvements(function, index).OfType<IAbstractFunctionAbstractCapabilityInvolvement>().Select(Involver).OfType<ICapabilityRealization>();
        }

        /// <summary>
        /// The functional chains a function takes part in (<c>AbstractFunction.involvingFunctionalChains</c>).
        /// A chain that involves the function more than once is given once.
        /// </summary>
        /// <param name="function">the function</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the functional chains</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="function"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IFunctionalChain> QueryInvolvingFunctionalChains(this IAbstractFunction function, IModelIndex index)
        {
            Guard.NotNull(function, nameof(function));
            Guard.NotNull(index, nameof(index));

            return InvolvingInvolvements(function, index).OfType<IFunctionalChainInvolvement>().Select(Involver).OfType<IFunctionalChain>().Distinct();
        }

        /// <summary>
        /// The function specification that describes the behaviour of a function
        /// (<c>AbstractFunction.linkedFunctionSpecification</c>).
        /// </summary>
        /// <param name="function">the function</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the behaviour of the function, or <c>null</c> when it is not a function specification</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="function"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IFunctionSpecification? QueryLinkedFunctionSpecification(this IAbstractFunction function, IModelIndex index)
        {
            Guard.NotNull(function, nameof(function));
            Guard.NotNull(index, nameof(index));

            return function.Behavior as IFunctionSpecification;
        }

        /// <summary>
        /// The state machine that describes the behaviour of a function
        /// (<c>AbstractFunction.linkedStateMachine</c>).
        /// </summary>
        /// <param name="function">the function</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the behaviour of the function, or <c>null</c> when it is not a state machine</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="function"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IStateMachine? QueryLinkedStateMachine(this IAbstractFunction function, IModelIndex index)
        {
            Guard.NotNull(function, nameof(function));
            Guard.NotNull(index, nameof(index));

            return function.Behavior as IStateMachine;
        }

        /// <summary>
        /// The functions directly below a function (<c>AbstractFunction.subFunctions</c>): the functions it
        /// owns, then those in the function packages it owns, at any depth of package.
        /// </summary>
        /// <param name="function">the function</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the sub functions</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="function"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IAbstractFunction> QuerySubFunctions(this IAbstractFunction function, IModelIndex index)
        {
            Guard.NotNull(function, nameof(function));
            Guard.NotNull(index, nameof(index));

            return function.OwnedFunctions.Concat(OwnedPackages(function).SelectMany(FunctionsOf));
        }

        /// <summary>
        /// The functions allocated to a block (<c>AbstractFunctionalBlock.allocatedFunctions</c>): the
        /// function of each allocation that leaves the block.
        /// </summary>
        /// <param name="block">the block</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the functions, one for each allocation that has a function</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="block"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IAbstractFunction> QueryAllocatedFunctions(this IAbstractFunctionalBlock block, IModelIndex index)
        {
            Guard.NotNull(block, nameof(block));
            Guard.NotNull(index, nameof(index));

            return block.QueryFunctionalAllocations(index).Select(allocation => allocation.QueryFunction(index)).OfType<IAbstractFunction>();
        }

        /// <summary>
        /// The allocations of functions to a block (<c>AbstractFunctionalBlock.functionalAllocations</c>):
        /// the traces of that kind that have the block as their source.
        /// </summary>
        /// <param name="block">the block</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the allocations</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="block"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IComponentFunctionalAllocation> QueryFunctionalAllocations(this IAbstractFunctionalBlock block, IModelIndex index)
        {
            Guard.NotNull(block, nameof(block));
            Guard.NotNull(index, nameof(index));

            return block.QueryOutgoingTraces(index).OfType<IComponentFunctionalAllocation>();
        }

        /// <summary>
        /// The functional exchanges a component exchange carries
        /// (<c>ComponentExchange.allocatedFunctionalExchanges</c>).
        /// </summary>
        /// <param name="exchange">the component exchange</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the functional exchanges, one for each allocation that has one</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="exchange"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IFunctionalExchange> QueryAllocatedFunctionalExchanges(this IComponentExchange exchange, IModelIndex index)
        {
            Guard.NotNull(exchange, nameof(exchange));
            Guard.NotNull(index, nameof(index));

            return exchange.QueryOutgoingComponentExchangeFunctionalExchangeAllocations(index).Select(allocation => allocation.QueryAllocatedFunctionalExchange(index)).OfType<IFunctionalExchange>();
        }

        /// <summary>
        /// The physical links that carry a component exchange (<c>ComponentExchange.allocatorPhysicalLinks</c>).
        /// </summary>
        /// <param name="exchange">the component exchange</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the physical links, one for each allocation</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="exchange"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IPhysicalLink> QueryAllocatorPhysicalLinks(this IComponentExchange exchange, IModelIndex index)
        {
            Guard.NotNull(exchange, nameof(exchange));
            Guard.NotNull(index, nameof(index));

            return exchange.QueryIncomingTraces(index).OfType<IComponentExchangeAllocation>().Select(allocation => allocation.QueryComponentExchangeAllocator(index)).OfType<IPhysicalLink>();
        }

        /// <summary>
        /// The categories a component exchange is in (<c>ComponentExchange.categories</c>): those that name
        /// it among their exchanges.
        /// </summary>
        /// <param name="exchange">the component exchange</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the categories</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="exchange"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IComponentExchangeCategory> QueryCategories(this IComponentExchange exchange, IModelIndex index)
        {
            Guard.NotNull(exchange, nameof(exchange));
            Guard.NotNull(index, nameof(index));

            return index.QueryReferencers<IComponentExchangeCategory>(exchange, nameof(IComponentExchangeCategory.Exchanges));
        }

        /// <summary>
        /// The realizations that arrive at a component exchange
        /// (<c>ComponentExchange.incomingComponentExchangeRealizations</c>).
        /// </summary>
        /// <param name="exchange">the component exchange</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the realizations</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="exchange"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IComponentExchangeRealization> QueryIncomingComponentExchangeRealizations(this IComponentExchange exchange, IModelIndex index)
        {
            Guard.NotNull(exchange, nameof(exchange));
            Guard.NotNull(index, nameof(index));

            return exchange.QueryIncomingTraces(index).OfType<IComponentExchangeRealization>();
        }

        /// <summary>
        /// The allocations of functional exchanges that leave a component exchange
        /// (<c>ComponentExchange.outgoingComponentExchangeFunctionalExchangeAllocations</c>).
        /// </summary>
        /// <param name="exchange">the component exchange</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the allocations</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="exchange"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IComponentExchangeFunctionalExchangeAllocation> QueryOutgoingComponentExchangeFunctionalExchangeAllocations(this IComponentExchange exchange, IModelIndex index)
        {
            Guard.NotNull(exchange, nameof(exchange));
            Guard.NotNull(index, nameof(index));

            return exchange.QueryOutgoingTraces(index).OfType<IComponentExchangeFunctionalExchangeAllocation>();
        }

        /// <summary>
        /// The realizations that leave a component exchange
        /// (<c>ComponentExchange.outgoingComponentExchangeRealizations</c>).
        /// </summary>
        /// <param name="exchange">the component exchange</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the realizations</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="exchange"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IComponentExchangeRealization> QueryOutgoingComponentExchangeRealizations(this IComponentExchange exchange, IModelIndex index)
        {
            Guard.NotNull(exchange, nameof(exchange));
            Guard.NotNull(index, nameof(index));

            return exchange.QueryOutgoingTraces(index).OfType<IComponentExchangeRealization>();
        }

        /// <summary>
        /// The component exchanges a component exchange realizes
        /// (<c>ComponentExchange.realizedComponentExchanges</c>).
        /// </summary>
        /// <param name="exchange">the component exchange</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the realized exchanges, one for each realization that has one</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="exchange"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IComponentExchange> QueryRealizedComponentExchanges(this IComponentExchange exchange, IModelIndex index)
        {
            Guard.NotNull(exchange, nameof(exchange));
            Guard.NotNull(index, nameof(index));

            return exchange.QueryOutgoingComponentExchangeRealizations(index).Select(realization => realization.QueryAllocatedComponentExchange(index)).OfType<IComponentExchange>();
        }

        /// <summary>
        /// The component exchanges that realize a component exchange
        /// (<c>ComponentExchange.realizingComponentExchanges</c>).
        /// </summary>
        /// <param name="exchange">the component exchange</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the realizing exchanges, one for each realization that has one</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="exchange"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IComponentExchange> QueryRealizingComponentExchanges(this IComponentExchange exchange, IModelIndex index)
        {
            Guard.NotNull(exchange, nameof(exchange));
            Guard.NotNull(index, nameof(index));

            return exchange.QueryIncomingComponentExchangeRealizations(index).Select(realization => realization.QueryAllocatingComponentExchange(index)).OfType<IComponentExchange>();
        }

        /// <summary>
        /// The part a component exchange starts at (<c>ComponentExchange.sourcePart</c>): the source when it
        /// is a part, or the part of the source when that is an end of the exchange.
        /// </summary>
        /// <param name="exchange">the component exchange</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the part, or <c>null</c> when the exchange starts at a port without naming a part</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="exchange"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IPart? QuerySourcePart(this IComponentExchange exchange, IModelIndex index)
        {
            Guard.NotNull(exchange, nameof(exchange));
            Guard.NotNull(index, nameof(index));

            return PartOf(exchange.Source);
        }

        /// <summary>
        /// The port a component exchange starts at (<c>ComponentExchange.sourcePort</c>): the source when it
        /// is a port, or the port of the source when that is an end of the exchange.
        /// </summary>
        /// <param name="exchange">the component exchange</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the port, or <c>null</c> when the exchange does not start at a port</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="exchange"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IPort? QuerySourcePort(this IComponentExchange exchange, IModelIndex index)
        {
            Guard.NotNull(exchange, nameof(exchange));
            Guard.NotNull(index, nameof(index));

            return PortOf(exchange.Source);
        }

        /// <summary>
        /// The part a component exchange arrives at (<c>ComponentExchange.targetPart</c>): the target when it
        /// is a part, or the part of the target when that is an end of the exchange.
        /// </summary>
        /// <param name="exchange">the component exchange</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the part, or <c>null</c> when the exchange arrives at a port without naming a part</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="exchange"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IPart? QueryTargetPart(this IComponentExchange exchange, IModelIndex index)
        {
            Guard.NotNull(exchange, nameof(exchange));
            Guard.NotNull(index, nameof(index));

            return PartOf(exchange.Target);
        }

        /// <summary>
        /// The port a component exchange arrives at (<c>ComponentExchange.targetPort</c>): the target when it
        /// is a port, or the port of the target when that is an end of the exchange.
        /// </summary>
        /// <param name="exchange">the component exchange</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the port, or <c>null</c> when the exchange does not arrive at a port</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="exchange"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IPort? QueryTargetPort(this IComponentExchange exchange, IModelIndex index)
        {
            Guard.NotNull(exchange, nameof(exchange));
            Guard.NotNull(index, nameof(index));

            return PortOf(exchange.Target);
        }

        /// <summary>
        /// The component exchange an allocation carries
        /// (<c>ComponentExchangeAllocation.componentExchangeAllocated</c>): its target.
        /// </summary>
        /// <param name="allocation">the allocation</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the target, or <c>null</c> when it is not a component exchange</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="allocation"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IComponentExchange? QueryComponentExchangeAllocated(this IComponentExchangeAllocation allocation, IModelIndex index)
        {
            Guard.NotNull(allocation, nameof(allocation));
            Guard.NotNull(index, nameof(index));

            return allocation.TargetElement as IComponentExchange;
        }

        /// <summary>
        /// The element that carries the component exchange of an allocation
        /// (<c>ComponentExchangeAllocation.componentExchangeAllocator</c>): its source.
        /// </summary>
        /// <param name="allocation">the allocation</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the source, or <c>null</c> when it cannot carry a component exchange</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="allocation"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IComponentExchangeAllocator? QueryComponentExchangeAllocator(this IComponentExchangeAllocation allocation, IModelIndex index)
        {
            Guard.NotNull(allocation, nameof(allocation));
            Guard.NotNull(index, nameof(index));

            return allocation.SourceElement as IComponentExchangeAllocator;
        }

        /// <summary>
        /// The component exchanges an element carries
        /// (<c>ComponentExchangeAllocator.allocatedComponentExchanges</c>).
        /// </summary>
        /// <param name="allocator">the element that carries component exchanges, such as a physical link</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the component exchanges, one for each allocation that has one</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="allocator"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IComponentExchange> QueryAllocatedComponentExchanges(this IComponentExchangeAllocator allocator, IModelIndex index)
        {
            Guard.NotNull(allocator, nameof(allocator));
            Guard.NotNull(index, nameof(index));

            return allocator.QueryOutgoingTraces(index).OfType<IComponentExchangeAllocation>().Select(allocation => allocation.QueryComponentExchangeAllocated(index)).OfType<IComponentExchange>();
        }

        /// <summary>
        /// The functional exchange an allocation gives to a component exchange
        /// (<c>ComponentExchangeFunctionalExchangeAllocation.allocatedFunctionalExchange</c>): its target.
        /// </summary>
        /// <param name="allocation">the allocation</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the target, or <c>null</c> when it is not a functional exchange</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="allocation"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IFunctionalExchange? QueryAllocatedFunctionalExchange(this IComponentExchangeFunctionalExchangeAllocation allocation, IModelIndex index)
        {
            Guard.NotNull(allocation, nameof(allocation));
            Guard.NotNull(index, nameof(index));

            return allocation.TargetElement as IFunctionalExchange;
        }

        /// <summary>
        /// The component exchange an allocation gives a functional exchange to
        /// (<c>ComponentExchangeFunctionalExchangeAllocation.allocatingComponentExchange</c>): its source.
        /// </summary>
        /// <param name="allocation">the allocation</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the source, or <c>null</c> when it is not a component exchange</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="allocation"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IComponentExchange? QueryAllocatingComponentExchange(this IComponentExchangeFunctionalExchangeAllocation allocation, IModelIndex index)
        {
            Guard.NotNull(allocation, nameof(allocation));
            Guard.NotNull(index, nameof(index));

            return allocation.SourceElement as IComponentExchange;
        }

        /// <summary>
        /// The component exchange that is realized
        /// (<c>ComponentExchangeRealization.allocatedComponentExchange</c>): the target of the realization.
        /// </summary>
        /// <param name="realization">the realization</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the target, or <c>null</c> when it is not a component exchange</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="realization"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IComponentExchange? QueryAllocatedComponentExchange(this IComponentExchangeRealization realization, IModelIndex index)
        {
            Guard.NotNull(realization, nameof(realization));
            Guard.NotNull(index, nameof(index));

            return realization.TargetElement as IComponentExchange;
        }

        /// <summary>
        /// The component exchange that realizes
        /// (<c>ComponentExchangeRealization.allocatingComponentExchange</c>): the source of the realization.
        /// </summary>
        /// <param name="realization">the realization</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the source, or <c>null</c> when it is not a component exchange</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="realization"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IComponentExchange? QueryAllocatingComponentExchange(this IComponentExchangeRealization realization, IModelIndex index)
        {
            Guard.NotNull(realization, nameof(realization));
            Guard.NotNull(index, nameof(index));

            return realization.SourceElement as IComponentExchange;
        }

        /// <summary>
        /// The block a function is allocated to (<c>ComponentFunctionalAllocation.block</c>): the source of
        /// the allocation.
        /// </summary>
        /// <param name="allocation">the allocation</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the source, or <c>null</c> when it is not a block</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="allocation"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IAbstractFunctionalBlock? QueryBlock(this IComponentFunctionalAllocation allocation, IModelIndex index)
        {
            Guard.NotNull(allocation, nameof(allocation));
            Guard.NotNull(index, nameof(index));

            return allocation.SourceElement as IAbstractFunctionalBlock;
        }

        /// <summary>
        /// The function that is allocated to a block (<c>ComponentFunctionalAllocation.function</c>): the
        /// target of the allocation.
        /// </summary>
        /// <param name="allocation">the allocation</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the target, or <c>null</c> when it is not a function</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="allocation"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IAbstractFunction? QueryFunction(this IComponentFunctionalAllocation allocation, IModelIndex index)
        {
            Guard.NotNull(allocation, nameof(allocation));
            Guard.NotNull(index, nameof(index));

            return allocation.TargetElement as IAbstractFunction;
        }

        /// <summary>
        /// The function ports a component port stands for (<c>ComponentPort.allocatedFunctionPorts</c>): the
        /// targets of the port allocations that leave it.
        /// </summary>
        /// <param name="port">the component port</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the function ports, one for each port allocation</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="port"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IFunctionPort> QueryAllocatedFunctionPorts(this IComponentPort port, IModelIndex index)
        {
            Guard.NotNull(port, nameof(port));
            Guard.NotNull(index, nameof(index));

            return port.QueryOutgoingTraces(index).OfType<IPortAllocation>().Select(allocation => allocation.TargetElement).OfType<IFunctionPort>();
        }

        /// <summary>
        /// The physical ports a component port is allocated to (<c>ComponentPort.allocatingPhysicalPorts</c>).
        /// </summary>
        /// <param name="port">the component port</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the physical ports, one for each allocation</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="port"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IPhysicalPort> QueryAllocatingPhysicalPorts(this IComponentPort port, IModelIndex index)
        {
            Guard.NotNull(port, nameof(port));
            Guard.NotNull(index, nameof(index));

            return port.QueryIncomingTraces(index).OfType<IComponentPortAllocation>().Select(allocation => allocation.QueryAllocatingPort(index)).OfType<IPhysicalPort>();
        }

        /// <summary>
        /// The component exchanges at a component port (<c>ComponentPort.componentExchanges</c>): those that
        /// leave it, those that arrive at it, and those that own an end that names the port. Each exchange
        /// is given once.
        /// </summary>
        /// <param name="port">the component port</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the component exchanges</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="port"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IComponentExchange> QueryComponentExchanges(this IComponentPort port, IModelIndex index)
        {
            Guard.NotNull(port, nameof(port));
            Guard.NotNull(index, nameof(index));

            var direct = port.QueryInformationFlows(index).OfType<IComponentExchange>();
            var throughEnds = index.QueryReferencers<IComponentExchangeEnd>(port, nameof(IComponentExchangeEnd.Port)).Select(end => end.Container).OfType<IComponentExchange>();

            return direct.Concat(throughEnds).Distinct();
        }

        /// <summary>
        /// The component ports a component port delegates to (<c>ComponentPort.delegatedComponentPorts</c>):
        /// the targets of the delegations that leave it.
        /// </summary>
        /// <param name="port">the component port</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the component ports, one for each delegation</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="port"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IComponentPort> QueryDelegatedComponentPorts(this IComponentPort port, IModelIndex index)
        {
            Guard.NotNull(port, nameof(port));
            Guard.NotNull(index, nameof(index));

            return port.QueryOutgoingInformationFlows(index).Where(IsDelegation).Select(flow => flow.Target).OfType<IComponentPort>();
        }

        /// <summary>
        /// The component ports that delegate to a component port
        /// (<c>ComponentPort.delegatingComponentPorts</c>): the sources of the delegations that arrive at it.
        /// </summary>
        /// <param name="port">the component port</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the component ports, one for each delegation</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="port"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IComponentPort> QueryDelegatingComponentPorts(this IComponentPort port, IModelIndex index)
        {
            Guard.NotNull(port, nameof(port));
            Guard.NotNull(index, nameof(index));

            return port.QueryIncomingInformationFlows(index).Where(IsDelegation).Select(flow => flow.Source).OfType<IComponentPort>();
        }

        /// <summary>
        /// The component ports a component port realizes (<c>ComponentPort.realizedComponentPorts</c>). Each
        /// port is given once.
        /// </summary>
        /// <param name="port">the component port</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the realized component ports</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="port"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IComponentPort> QueryRealizedComponentPorts(this IComponentPort port, IModelIndex index)
        {
            Guard.NotNull(port, nameof(port));
            Guard.NotNull(index, nameof(index));

            return RealizedPorts(port, index).OfType<IComponentPort>().Distinct();
        }

        /// <summary>
        /// The component ports that realize a component port (<c>ComponentPort.realizingComponentPorts</c>).
        /// Each port is given once.
        /// </summary>
        /// <param name="port">the component port</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the realizing component ports</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="port"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IComponentPort> QueryRealizingComponentPorts(this IComponentPort port, IModelIndex index)
        {
            Guard.NotNull(port, nameof(port));
            Guard.NotNull(index, nameof(index));

            return RealizingPorts(port, index).OfType<IComponentPort>().Distinct();
        }

        /// <summary>
        /// The port that is allocated (<c>ComponentPortAllocation.allocatedPort</c>): the target of the
        /// allocation when it is a port, or the port of the target when that is an end of the allocation.
        /// </summary>
        /// <param name="allocation">the allocation</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the port, or <c>null</c> when the allocation does not arrive at a port</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="allocation"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IPort? QueryAllocatedPort(this IComponentPortAllocation allocation, IModelIndex index)
        {
            Guard.NotNull(allocation, nameof(allocation));
            Guard.NotNull(index, nameof(index));

            return PortOf(allocation.TargetElement);
        }

        /// <summary>
        /// The port that allocates (<c>ComponentPortAllocation.allocatingPort</c>): the source of the
        /// allocation when it is a port, or the port of the source when that is an end of the allocation.
        /// </summary>
        /// <param name="allocation">the allocation</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the port, or <c>null</c> when the allocation does not start at a port</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="allocation"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IPort? QueryAllocatingPort(this IComponentPortAllocation allocation, IModelIndex index)
        {
            Guard.NotNull(allocation, nameof(allocation));
            Guard.NotNull(index, nameof(index));

            return PortOf(allocation.SourceElement);
        }

        /// <summary>
        /// The allocation an end belongs to (<c>ComponentPortAllocationEnd.owningComponentPortAllocation</c>):
        /// its container.
        /// </summary>
        /// <param name="end">the end</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the container, or <c>null</c> when it is not a component port allocation</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="end"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IComponentPortAllocation? QueryOwningComponentPortAllocation(this IComponentPortAllocationEnd end, IModelIndex index)
        {
            Guard.NotNull(end, nameof(end));
            Guard.NotNull(index, nameof(index));

            return end.Container as IComponentPortAllocation;
        }

        /// <summary>
        /// The exchanges an exchange link groups (<c>ExchangeLink.exchanges</c>): the exchange of each
        /// containment the link owns.
        /// </summary>
        /// <param name="link">the exchange link</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the exchanges, one for each containment that has one</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="link"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IExchangeSpecification> QueryExchanges(this IExchangeLink link, IModelIndex index)
        {
            Guard.NotNull(link, nameof(link));
            Guard.NotNull(index, nameof(index));

            return link.OwnedExchangeContainments.Select(containment => containment.Exchange).OfType<IExchangeSpecification>();
        }

        /// <summary>
        /// The exchange link an exchange is grouped in (<c>ExchangeSpecification.containingLink</c>): the
        /// link of the containment the exchange names.
        /// </summary>
        /// <param name="exchange">the exchange</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the exchange link, or <c>null</c> when the exchange names no containment</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="exchange"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IExchangeLink? QueryContainingLink(this IExchangeSpecification exchange, IModelIndex index)
        {
            Guard.NotNull(exchange, nameof(exchange));
            Guard.NotNull(index, nameof(index));

            return exchange.Link?.Link;
        }

        /// <summary>
        /// The realizations that arrive at an exchange
        /// (<c>ExchangeSpecification.incomingExchangeSpecificationRealizations</c>).
        /// </summary>
        /// <param name="exchange">the exchange</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the realizations</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="exchange"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IExchangeSpecificationRealization> QueryIncomingExchangeSpecificationRealizations(this IExchangeSpecification exchange, IModelIndex index)
        {
            Guard.NotNull(exchange, nameof(exchange));
            Guard.NotNull(index, nameof(index));

            return exchange.QueryIncomingTraces(index).OfType<IExchangeSpecificationRealization>();
        }

        /// <summary>
        /// The realizations that leave an exchange
        /// (<c>ExchangeSpecification.outgoingExchangeSpecificationRealizations</c>).
        /// </summary>
        /// <param name="exchange">the exchange</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the realizations</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="exchange"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IExchangeSpecificationRealization> QueryOutgoingExchangeSpecificationRealizations(this IExchangeSpecification exchange, IModelIndex index)
        {
            Guard.NotNull(exchange, nameof(exchange));
            Guard.NotNull(index, nameof(index));

            return exchange.QueryOutgoingTraces(index).OfType<IExchangeSpecificationRealization>();
        }

        /// <summary>
        /// The exchange that is realized
        /// (<c>ExchangeSpecificationRealization.realizedExchangeSpecification</c>): the target of the
        /// realization.
        /// </summary>
        /// <param name="realization">the realization</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the target, or <c>null</c> when it is not an exchange</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="realization"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IExchangeSpecification? QueryRealizedExchangeSpecification(this IExchangeSpecificationRealization realization, IModelIndex index)
        {
            Guard.NotNull(realization, nameof(realization));
            Guard.NotNull(index, nameof(index));

            return realization.TargetElement as IExchangeSpecification;
        }

        /// <summary>
        /// The exchange that realizes
        /// (<c>ExchangeSpecificationRealization.realizingExchangeSpecification</c>): the source of the
        /// realization.
        /// </summary>
        /// <param name="realization">the realization</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the source, or <c>null</c> when it is not an exchange</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="realization"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IExchangeSpecification? QueryRealizingExchangeSpecification(this IExchangeSpecificationRealization realization, IModelIndex index)
        {
            Guard.NotNull(realization, nameof(realization));
            Guard.NotNull(index, nameof(index));

            return realization.SourceElement as IExchangeSpecification;
        }

        /// <summary>
        /// The functional exchanges that arrive at an input port
        /// (<c>FunctionInputPort.incomingFunctionalExchanges</c>).
        /// </summary>
        /// <param name="port">the input port</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the functional exchanges</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="port"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IFunctionalExchange> QueryIncomingFunctionalExchanges(this IFunctionInputPort port, IModelIndex index)
        {
            Guard.NotNull(port, nameof(port));
            Guard.NotNull(index, nameof(index));

            return IncomingEdges(port, index).OfType<IFunctionalExchange>();
        }

        /// <summary>
        /// The functional exchanges that leave an output port
        /// (<c>FunctionOutputPort.outgoingFunctionalExchanges</c>).
        /// </summary>
        /// <param name="port">the output port</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the functional exchanges</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="port"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IFunctionalExchange> QueryOutgoingFunctionalExchanges(this IFunctionOutputPort port, IModelIndex index)
        {
            Guard.NotNull(port, nameof(port));
            Guard.NotNull(index, nameof(index));

            return OutgoingEdges(port, index).OfType<IFunctionalExchange>();
        }

        /// <summary>
        /// The component ports that stand for a function port (<c>FunctionPort.allocatorComponentPorts</c>):
        /// the sources of the port allocations that arrive at it.
        /// </summary>
        /// <param name="port">the function port</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the component ports, one for each port allocation</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="port"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IComponentPort> QueryAllocatorComponentPorts(this IFunctionPort port, IModelIndex index)
        {
            Guard.NotNull(port, nameof(port));
            Guard.NotNull(index, nameof(index));

            return port.QueryIncomingTraces(index).OfType<IPortAllocation>().Select(allocation => allocation.SourceElement).OfType<IComponentPort>();
        }

        /// <summary>
        /// The function ports a function port realizes (<c>FunctionPort.realizedFunctionPorts</c>). Each port
        /// is given once.
        /// </summary>
        /// <param name="port">the function port</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the realized function ports</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="port"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IFunctionPort> QueryRealizedFunctionPorts(this IFunctionPort port, IModelIndex index)
        {
            Guard.NotNull(port, nameof(port));
            Guard.NotNull(index, nameof(index));

            return RealizedPorts(port, index).OfType<IFunctionPort>().Distinct();
        }

        /// <summary>
        /// The function ports that realize a function port (<c>FunctionPort.realizingFunctionPorts</c>). Each
        /// port is given once.
        /// </summary>
        /// <param name="port">the function port</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the realizing function ports</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="port"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IFunctionPort> QueryRealizingFunctionPorts(this IFunctionPort port, IModelIndex index)
        {
            Guard.NotNull(port, nameof(port));
            Guard.NotNull(index, nameof(index));

            return RealizingPorts(port, index).OfType<IFunctionPort>().Distinct();
        }

        /// <summary>
        /// The function that is realized (<c>FunctionRealization.allocatedFunction</c>): the target of the
        /// realization.
        /// </summary>
        /// <param name="realization">the realization</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the target, or <c>null</c> when it is not a function</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="realization"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IAbstractFunction? QueryAllocatedFunction(this IFunctionRealization realization, IModelIndex index)
        {
            Guard.NotNull(realization, nameof(realization));
            Guard.NotNull(index, nameof(index));

            return realization.TargetElement as IAbstractFunction;
        }

        /// <summary>
        /// The function that realizes (<c>FunctionRealization.allocatingFunction</c>): the source of the
        /// realization.
        /// </summary>
        /// <param name="realization">the realization</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the source, or <c>null</c> when it is not a function</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="realization"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IAbstractFunction? QueryAllocatingFunction(this IFunctionRealization realization, IModelIndex index)
        {
            Guard.NotNull(realization, nameof(realization));
            Guard.NotNull(index, nameof(index));

            return realization.SourceElement as IAbstractFunction;
        }

        /// <summary>
        /// The function specifications below a function specification
        /// (<c>FunctionSpecification.subFunctionSpecifications</c>): those that describe the functions among
        /// its nodes.
        /// </summary>
        /// <param name="specification">the function specification</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the function specifications, one for each function that has one</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="specification"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IFunctionSpecification> QuerySubFunctionSpecifications(this IFunctionSpecification specification, IModelIndex index)
        {
            Guard.NotNull(specification, nameof(specification));
            Guard.NotNull(index, nameof(index));

            return specification.OwnedNodes.OfType<IAbstractFunction>().Select(function => function.QueryLinkedFunctionSpecification(index)).OfType<IFunctionSpecification>();
        }

        /// <summary>
        /// The blocks that carry out a functional chain (<c>FunctionalChain.enactedFunctionalBlocks</c>): the
        /// blocks each function of the chain is allocated to.
        /// </summary>
        /// <param name="chain">the functional chain</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the blocks, once for each function they carry out in the chain</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="chain"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IAbstractFunctionalBlock> QueryEnactedFunctionalBlocks(this IFunctionalChain chain, IModelIndex index)
        {
            Guard.NotNull(chain, nameof(chain));
            Guard.NotNull(index, nameof(index));

            return chain.QueryEnactedFunctions(index).SelectMany(function => function.QueryAllocationBlocks(index));
        }

        /// <summary>
        /// The functions a functional chain carries out (<c>FunctionalChain.enactedFunctions</c>): the same
        /// as the functions it involves.
        /// </summary>
        /// <param name="chain">the functional chain</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the functions</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="chain"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IAbstractFunction> QueryEnactedFunctions(this IFunctionalChain chain, IModelIndex index)
        {
            Guard.NotNull(chain, nameof(chain));
            Guard.NotNull(index, nameof(index));

            return chain.QueryInvolvedFunctions(index);
        }

        /// <summary>
        /// The involvements a functional chain starts with
        /// (<c>FunctionalChain.firstFunctionalChainInvolvements</c>): those that involve an element and have
        /// no involvement before them.
        /// </summary>
        /// <param name="chain">the functional chain</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the first involvements</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="chain"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IFunctionalChainInvolvement> QueryFirstFunctionalChainInvolvements(this IFunctionalChain chain, IModelIndex index)
        {
            Guard.NotNull(chain, nameof(chain));
            Guard.NotNull(index, nameof(index));

            return chain.OwnedFunctionalChainInvolvements.Where(involvement => involvement.Involved != null && !involvement.QueryPreviousFunctionalChainInvolvements(index).Any());
        }

        /// <summary>
        /// The elements a functional chain involves (<c>FunctionalChain.involvedElements</c>): the element of
        /// each involvement the chain owns.
        /// </summary>
        /// <param name="chain">the functional chain</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the elements, one for each involvement that has one</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="chain"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IInvolvedElement> QueryInvolvedElements(this IFunctionalChain chain, IModelIndex index)
        {
            Guard.NotNull(chain, nameof(chain));
            Guard.NotNull(index, nameof(index));

            return chain.QueryInvolvedFunctionalChainInvolvements(index).Select(involvement => involvement.Involved).OfType<IInvolvedElement>();
        }

        /// <summary>
        /// The involvements of a functional chain (<c>FunctionalChain.involvedFunctionalChainInvolvements</c>):
        /// those the chain owns.
        /// </summary>
        /// <param name="chain">the functional chain</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the involvements</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="chain"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IFunctionalChainInvolvement> QueryInvolvedFunctionalChainInvolvements(this IFunctionalChain chain, IModelIndex index)
        {
            Guard.NotNull(chain, nameof(chain));
            Guard.NotNull(index, nameof(index));

            return chain.OwnedFunctionalChainInvolvements;
        }

        /// <summary>
        /// The functional exchanges a functional chain involves
        /// (<c>FunctionalChain.involvedFunctionalExchanges</c>).
        /// </summary>
        /// <param name="chain">the functional chain</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the functional exchanges, one for each involvement</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="chain"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IFunctionalExchange> QueryInvolvedFunctionalExchanges(this IFunctionalChain chain, IModelIndex index)
        {
            Guard.NotNull(chain, nameof(chain));
            Guard.NotNull(index, nameof(index));

            return chain.QueryInvolvedElements(index).OfType<IFunctionalExchange>();
        }

        /// <summary>
        /// The functions a functional chain involves (<c>FunctionalChain.involvedFunctions</c>).
        /// </summary>
        /// <param name="chain">the functional chain</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the functions, one for each involvement</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="chain"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IAbstractFunction> QueryInvolvedFunctions(this IFunctionalChain chain, IModelIndex index)
        {
            Guard.NotNull(chain, nameof(chain));
            Guard.NotNull(index, nameof(index));

            return chain.QueryInvolvedElements(index).OfType<IAbstractFunction>();
        }

        /// <summary>
        /// The capabilities of the system analysis that involve a functional chain
        /// (<c>FunctionalChain.involvingCapabilities</c>).
        /// </summary>
        /// <param name="chain">the functional chain</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the capabilities, one for each involvement</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="chain"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<ICapability> QueryInvolvingCapabilities(this IFunctionalChain chain, IModelIndex index)
        {
            Guard.NotNull(chain, nameof(chain));
            Guard.NotNull(index, nameof(index));

            return InvolvingInvolvements(chain, index).OfType<IFunctionalChainAbstractCapabilityInvolvement>().Select(Involver).OfType<ICapability>();
        }

        /// <summary>
        /// The capability realizations that involve a functional chain
        /// (<c>FunctionalChain.involvingCapabilityRealizations</c>).
        /// </summary>
        /// <param name="chain">the functional chain</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the capability realizations, one for each involvement</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="chain"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<ICapabilityRealization> QueryInvolvingCapabilityRealizations(this IFunctionalChain chain, IModelIndex index)
        {
            Guard.NotNull(chain, nameof(chain));
            Guard.NotNull(index, nameof(index));

            return InvolvingInvolvements(chain, index).OfType<IFunctionalChainAbstractCapabilityInvolvement>().Select(Involver).OfType<ICapabilityRealization>();
        }

        /// <summary>
        /// The functional chains a functional chain realizes (<c>FunctionalChain.realizedFunctionalChains</c>).
        /// </summary>
        /// <param name="chain">the functional chain</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the realized chains, one for each realization</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="chain"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IFunctionalChain> QueryRealizedFunctionalChains(this IFunctionalChain chain, IModelIndex index)
        {
            Guard.NotNull(chain, nameof(chain));
            Guard.NotNull(index, nameof(index));

            return chain.QueryOutgoingTraces(index).OfType<IFunctionalChainRealization>().Select(realization => realization.TargetElement).OfType<IFunctionalChain>();
        }

        /// <summary>
        /// The functional chains that realize a functional chain
        /// (<c>FunctionalChain.realizingFunctionalChains</c>).
        /// </summary>
        /// <param name="chain">the functional chain</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the realizing chains, one for each realization</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="chain"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IFunctionalChain> QueryRealizingFunctionalChains(this IFunctionalChain chain, IModelIndex index)
        {
            Guard.NotNull(chain, nameof(chain));
            Guard.NotNull(index, nameof(index));

            return chain.QueryIncomingTraces(index).OfType<IFunctionalChainRealization>().Select(realization => realization.SourceElement).OfType<IFunctionalChain>();
        }

        /// <summary>
        /// The element an involvement of a functional chain involves
        /// (<c>FunctionalChainInvolvement.involvedElement</c>).
        /// </summary>
        /// <param name="involvement">the involvement</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the involved element, or <c>null</c> when there is none</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="involvement"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IInvolvedElement? QueryInvolvedElement(this IFunctionalChainInvolvement involvement, IModelIndex index)
        {
            Guard.NotNull(involvement, nameof(involvement));
            Guard.NotNull(index, nameof(index));

            return involvement.Involved;
        }

        /// <summary>
        /// The involvements that follow an involvement in its functional chain
        /// (<c>FunctionalChainInvolvement.nextFunctionalChainInvolvements</c>): for a link the function it
        /// arrives at, for a function the links that leave it.
        /// </summary>
        /// <param name="involvement">the involvement</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the next involvements; none for a reference to another chain</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="involvement"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IFunctionalChainInvolvement> QueryNextFunctionalChainInvolvements(this IFunctionalChainInvolvement involvement, IModelIndex index)
        {
            Guard.NotNull(involvement, nameof(involvement));
            Guard.NotNull(index, nameof(index));

            return involvement switch
            {
                IFunctionalChainInvolvementLink link => Single(link.Target),
                IFunctionalChainInvolvementFunction function => function.QueryOutgoingInvolvementLinks(index),
                _ => Enumerable.Empty<IFunctionalChainInvolvement>(),
            };
        }

        /// <summary>
        /// The involvements that precede an involvement in its functional chain
        /// (<c>FunctionalChainInvolvement.previousFunctionalChainInvolvements</c>): for a link the function
        /// it leaves, for a function the links that arrive at it.
        /// </summary>
        /// <param name="involvement">the involvement</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the previous involvements; none for a reference to another chain</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="involvement"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IFunctionalChainInvolvement> QueryPreviousFunctionalChainInvolvements(this IFunctionalChainInvolvement involvement, IModelIndex index)
        {
            Guard.NotNull(involvement, nameof(involvement));
            Guard.NotNull(index, nameof(index));

            return involvement switch
            {
                IFunctionalChainInvolvementLink link => Single(link.Source),
                IFunctionalChainInvolvementFunction function => function.QueryIncomingInvolvementLinks(index),
                _ => Enumerable.Empty<IFunctionalChainInvolvement>(),
            };
        }

        /// <summary>
        /// The links that arrive at the involvement of a function
        /// (<c>FunctionalChainInvolvementFunction.incomingInvolvementLinks</c>): those that have it as
        /// their target.
        /// </summary>
        /// <param name="function">the involvement of a function</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the links</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="function"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IFunctionalChainInvolvementLink> QueryIncomingInvolvementLinks(this IFunctionalChainInvolvementFunction function, IModelIndex index)
        {
            Guard.NotNull(function, nameof(function));
            Guard.NotNull(index, nameof(index));

            return index.QueryReferencers<IFunctionalChainInvolvementLink>(function, nameof(IFunctionalChainInvolvementLink.Target));
        }

        /// <summary>
        /// The links that leave the involvement of a function
        /// (<c>FunctionalChainInvolvementFunction.outgoingInvolvementLinks</c>): those that have it as
        /// their source.
        /// </summary>
        /// <param name="function">the involvement of a function</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the links</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="function"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IFunctionalChainInvolvementLink> QueryOutgoingInvolvementLinks(this IFunctionalChainInvolvementFunction function, IModelIndex index)
        {
            Guard.NotNull(function, nameof(function));
            Guard.NotNull(index, nameof(index));

            return index.QueryReferencers<IFunctionalChainInvolvementLink>(function, nameof(IFunctionalChainInvolvementLink.Source));
        }

        /// <summary>
        /// The functional chain a reference includes in another chain
        /// (<c>FunctionalChainReference.referencedFunctionalChain</c>).
        /// </summary>
        /// <param name="reference">the reference</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the involved element, or <c>null</c> when it is not a functional chain</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="reference"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IFunctionalChain? QueryReferencedFunctionalChain(this IFunctionalChainReference reference, IModelIndex index)
        {
            Guard.NotNull(reference, nameof(reference));
            Guard.NotNull(index, nameof(index));

            return reference.Involved as IFunctionalChain;
        }

        /// <summary>
        /// The component exchanges that carry a functional exchange
        /// (<c>FunctionalExchange.allocatingComponentExchanges</c>).
        /// </summary>
        /// <param name="exchange">the functional exchange</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the component exchanges, one for each allocation that has one</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="exchange"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IComponentExchange> QueryAllocatingComponentExchanges(this IFunctionalExchange exchange, IModelIndex index)
        {
            Guard.NotNull(exchange, nameof(exchange));
            Guard.NotNull(index, nameof(index));

            return exchange.QueryIncomingComponentExchangeFunctionalExchangeRealizations(index).Select(allocation => allocation.QueryAllocatingComponentExchange(index)).OfType<IComponentExchange>();
        }

        /// <summary>
        /// The categories a functional exchange is in (<c>FunctionalExchange.categories</c>): those that name
        /// it among their exchanges.
        /// </summary>
        /// <param name="exchange">the functional exchange</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the categories</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="exchange"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IExchangeCategory> QueryCategories(this IFunctionalExchange exchange, IModelIndex index)
        {
            Guard.NotNull(exchange, nameof(exchange));
            Guard.NotNull(index, nameof(index));

            return index.QueryReferencers<IExchangeCategory>(exchange, nameof(IExchangeCategory.Exchanges));
        }

        /// <summary>
        /// The allocations to a component exchange that arrive at a functional exchange
        /// (<c>FunctionalExchange.incomingComponentExchangeFunctionalExchangeRealizations</c>).
        /// </summary>
        /// <param name="exchange">the functional exchange</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the allocations</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="exchange"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IComponentExchangeFunctionalExchangeAllocation> QueryIncomingComponentExchangeFunctionalExchangeRealizations(this IFunctionalExchange exchange, IModelIndex index)
        {
            Guard.NotNull(exchange, nameof(exchange));
            Guard.NotNull(index, nameof(index));

            return exchange.QueryIncomingTraces(index).OfType<IComponentExchangeFunctionalExchangeAllocation>();
        }

        /// <summary>
        /// The realizations that arrive at a functional exchange
        /// (<c>FunctionalExchange.incomingFunctionalExchangeRealizations</c>).
        /// </summary>
        /// <param name="exchange">the functional exchange</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the realizations</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="exchange"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IFunctionalExchangeRealization> QueryIncomingFunctionalExchangeRealizations(this IFunctionalExchange exchange, IModelIndex index)
        {
            Guard.NotNull(exchange, nameof(exchange));
            Guard.NotNull(index, nameof(index));

            return exchange.QueryIncomingTraces(index).OfType<IFunctionalExchangeRealization>();
        }

        /// <summary>
        /// The functional chains a functional exchange takes part in
        /// (<c>FunctionalExchange.involvingFunctionalChains</c>). A chain that involves the exchange more
        /// than once is given as often.
        /// </summary>
        /// <param name="exchange">the functional exchange</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the functional chains, one for each involvement</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="exchange"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IFunctionalChain> QueryInvolvingFunctionalChains(this IFunctionalExchange exchange, IModelIndex index)
        {
            Guard.NotNull(exchange, nameof(exchange));
            Guard.NotNull(index, nameof(index));

            return InvolvingInvolvements(exchange, index).OfType<IFunctionalChainInvolvement>().Select(Involver).OfType<IFunctionalChain>();
        }

        /// <summary>
        /// The realizations that leave a functional exchange
        /// (<c>FunctionalExchange.outgoingFunctionalExchangeRealizations</c>).
        /// </summary>
        /// <param name="exchange">the functional exchange</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the realizations</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="exchange"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IFunctionalExchangeRealization> QueryOutgoingFunctionalExchangeRealizations(this IFunctionalExchange exchange, IModelIndex index)
        {
            Guard.NotNull(exchange, nameof(exchange));
            Guard.NotNull(index, nameof(index));

            return exchange.QueryOutgoingTraces(index).OfType<IFunctionalExchangeRealization>();
        }

        /// <summary>
        /// The functional exchanges a functional exchange realizes
        /// (<c>FunctionalExchange.realizedFunctionalExchanges</c>).
        /// </summary>
        /// <param name="exchange">the functional exchange</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the realized exchanges, one for each realization</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="exchange"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IFunctionalExchange> QueryRealizedFunctionalExchanges(this IFunctionalExchange exchange, IModelIndex index)
        {
            Guard.NotNull(exchange, nameof(exchange));
            Guard.NotNull(index, nameof(index));

            return exchange.QueryOutgoingFunctionalExchangeRealizations(index).Select(realization => realization.TargetElement).OfType<IFunctionalExchange>();
        }

        /// <summary>
        /// The functional exchanges that realize a functional exchange
        /// (<c>FunctionalExchange.realizingFunctionalExchanges</c>).
        /// </summary>
        /// <param name="exchange">the functional exchange</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the realizing exchanges, one for each realization</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="exchange"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IFunctionalExchange> QueryRealizingFunctionalExchanges(this IFunctionalExchange exchange, IModelIndex index)
        {
            Guard.NotNull(exchange, nameof(exchange));
            Guard.NotNull(index, nameof(index));

            return exchange.QueryIncomingFunctionalExchangeRealizations(index).Select(realization => realization.SourceElement).OfType<IFunctionalExchange>();
        }

        /// <summary>
        /// The output port a functional exchange leaves (<c>FunctionalExchange.sourceFunctionOutputPort</c>).
        /// </summary>
        /// <param name="exchange">the functional exchange</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the source, or <c>null</c> when it is not an output port of a function</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="exchange"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IFunctionOutputPort? QuerySourceFunctionOutputPort(this IFunctionalExchange exchange, IModelIndex index)
        {
            Guard.NotNull(exchange, nameof(exchange));
            Guard.NotNull(index, nameof(index));

            return exchange.Source as IFunctionOutputPort;
        }

        /// <summary>
        /// The input port a functional exchange arrives at (<c>FunctionalExchange.targetFunctionInputPort</c>).
        /// </summary>
        /// <param name="exchange">the functional exchange</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the target, or <c>null</c> when it is not an input port of a function</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="exchange"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IFunctionInputPort? QueryTargetFunctionInputPort(this IFunctionalExchange exchange, IModelIndex index)
        {
            Guard.NotNull(exchange, nameof(exchange));
            Guard.NotNull(index, nameof(index));

            return exchange.Target as IFunctionInputPort;
        }

        /// <summary>
        /// The functional exchange that is realized
        /// (<c>FunctionalExchangeRealization.realizedFunctionalExchange</c>): the target of the realization.
        /// </summary>
        /// <param name="realization">the realization</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the target, or <c>null</c> when it is not a functional exchange</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="realization"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IFunctionalExchange? QueryRealizedFunctionalExchange(this IFunctionalExchangeRealization realization, IModelIndex index)
        {
            Guard.NotNull(realization, nameof(realization));
            Guard.NotNull(index, nameof(index));

            return realization.TargetElement as IFunctionalExchange;
        }

        /// <summary>
        /// The functional exchange that realizes
        /// (<c>FunctionalExchangeRealization.realizingFunctionalExchange</c>): the source of the realization.
        /// </summary>
        /// <param name="realization">the realization</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the source, or <c>null</c> when it is not a functional exchange</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="realization"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IFunctionalExchange? QueryRealizingFunctionalExchange(this IFunctionalExchangeRealization realization, IModelIndex index)
        {
            Guard.NotNull(realization, nameof(realization));
            Guard.NotNull(index, nameof(index));

            return realization.SourceElement as IFunctionalExchange;
        }

        /// <summary>
        /// The functional exchanges that follow a specification
        /// (<c>FunctionalExchangeSpecification.functionalExchanges</c>): the functional exchanges among the
        /// realizations of the specification.
        /// </summary>
        /// <param name="specification">the specification</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the functional exchanges</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="specification"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IFunctionalExchange> QueryFunctionalExchanges(this IFunctionalExchangeSpecification specification, IModelIndex index)
        {
            Guard.NotNull(specification, nameof(specification));
            Guard.NotNull(index, nameof(index));

            return specification.Realizations.OfType<IFunctionalExchange>();
        }

        /// <summary>
        /// The involvements that involve an element. Stands in for
        /// <c>InvolvedElement.involvingInvolvements</c> of the package <c>capellacore</c>.
        /// </summary>
        /// <param name="element">the involved element</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the involvements</returns>
        private static IEnumerable<IInvolvement> InvolvingInvolvements(IInvolvedElement element, IModelIndex index)
        {
            return index.QueryReferencers<IInvolvement>(element, nameof(IInvolvement.Involved));
        }

        /// <summary>
        /// The element that involves, which is the container of the involvement. Stands in for
        /// <c>Involvement.involver</c> of the package <c>capellacore</c>, and with it for the
        /// <c>capability</c> of the two capability involvements of the package <c>interaction</c>.
        /// </summary>
        /// <param name="involvement">the involvement</param>
        /// <returns>the container, or <c>null</c> when it cannot involve an element</returns>
        private static IInvolverElement? Involver(IInvolvement involvement)
        {
            return involvement.Container as IInvolverElement;
        }

        /// <summary>
        /// The edges that arrive at a node. Stands in for <c>ActivityNode.incoming</c> of the package
        /// <c>activity</c>.
        /// </summary>
        /// <param name="node">the node</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the edges</returns>
        private static IEnumerable<IActivityEdge> IncomingEdges(IActivityNode node, IModelIndex index)
        {
            return index.QueryReferencers<IActivityEdge>(node, nameof(IActivityEdge.Target));
        }

        /// <summary>
        /// The edges that leave a node. Stands in for <c>ActivityNode.outgoing</c> of the package
        /// <c>activity</c>.
        /// </summary>
        /// <param name="node">the node</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the edges</returns>
        private static IEnumerable<IActivityEdge> OutgoingEdges(IActivityNode node, IModelIndex index)
        {
            return index.QueryReferencers<IActivityEdge>(node, nameof(IActivityEdge.Source));
        }

        /// <summary>
        /// The ports a port realizes, one for each realization. Stands in for
        /// <c>Port.outgoingPortRealizations</c> and <c>PortRealization.realizedPort</c> of the package
        /// <c>information</c>.
        /// </summary>
        /// <param name="port">the port</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the realized ports</returns>
        private static IEnumerable<IPort> RealizedPorts(IPort port, IModelIndex index)
        {
            return port.QueryOutgoingTraces(index).OfType<IPortRealization>().Select(realization => realization.TargetElement).OfType<IPort>();
        }

        /// <summary>
        /// The ports that realize a port, one for each realization. Stands in for
        /// <c>Port.incomingPortRealizations</c> and <c>PortRealization.realizingPort</c> of the package
        /// <c>information</c>.
        /// </summary>
        /// <param name="port">the port</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the realizing ports</returns>
        private static IEnumerable<IPort> RealizingPorts(IPort port, IModelIndex index)
        {
            return port.QueryIncomingTraces(index).OfType<IPortRealization>().Select(realization => realization.SourceElement).OfType<IPort>();
        }

        /// <summary>
        /// Says whether a flow is a component exchange that delegates from one port to another.
        /// </summary>
        /// <param name="flow">the flow</param>
        /// <returns><c>true</c> for a component exchange of the kind delegation</returns>
        private static bool IsDelegation(IAbstractInformationFlow flow)
        {
            return flow is IComponentExchange exchange && exchange.Kind == ComponentExchangeKind.DELEGATION;
        }

        /// <summary>
        /// The part at an end of a connection: the end itself when it is a part, or the part that an end
        /// of a component exchange names.
        /// </summary>
        /// <param name="end">the source or the target of the connection</param>
        /// <returns>the part, or <c>null</c> when there is none</returns>
        private static IPart? PartOf(object? end)
        {
            return end switch
            {
                IComponentExchangeEnd exchangeEnd => exchangeEnd.Part,
                IPart part => part,
                _ => null,
            };
        }

        /// <summary>
        /// The port at an end of a connection: the end itself when it is a port, or the port that an end of
        /// a component exchange or of a component port allocation names.
        /// </summary>
        /// <param name="end">the source or the target of the connection</param>
        /// <returns>the port, or <c>null</c> when there is none</returns>
        private static IPort? PortOf(object? end)
        {
            return end switch
            {
                IComponentExchangeEnd exchangeEnd => exchangeEnd.Port,
                IComponentPortAllocationEnd allocationEnd => allocationEnd.Port,
                IPort port => port,
                _ => null,
            };
        }

        /// <summary>
        /// Gives a sequence of the one involvement, or an empty sequence when there is none.
        /// </summary>
        /// <param name="involvement">the involvement, or <c>null</c></param>
        /// <returns>the sequence</returns>
        private static IEnumerable<IFunctionalChainInvolvement> Single(IFunctionalChainInvolvement? involvement)
        {
            return involvement == null ? Enumerable.Empty<IFunctionalChainInvolvement>() : new[] { involvement };
        }

        /// <summary>
        /// The function packages a function owns; which property holds them depends on the level of the
        /// function.
        /// </summary>
        /// <param name="function">the function</param>
        /// <returns>the function packages</returns>
        private static IEnumerable<IFunctionPkg> OwnedPackages(IAbstractFunction function)
        {
            return function switch
            {
                IOperationalActivity activity => activity.OwnedOperationalActivityPkgs,
                ISystemFunction systemFunction => systemFunction.OwnedSystemFunctionPkgs,
                ILogicalFunction logicalFunction => logicalFunction.OwnedLogicalFunctionPkgs,
                IPhysicalFunction physicalFunction => physicalFunction.OwnedPhysicalFunctionPkgs,
                _ => Enumerable.Empty<IFunctionPkg>(),
            };
        }

        /// <summary>
        /// The function packages a function package owns; which property holds them depends on the level
        /// of the package.
        /// </summary>
        /// <param name="package">the function package</param>
        /// <returns>the function packages</returns>
        private static IEnumerable<IFunctionPkg> OwnedPackages(IFunctionPkg package)
        {
            return package switch
            {
                IOperationalActivityPkg activityPkg => activityPkg.OwnedOperationalActivityPkgs,
                ISystemFunctionPkg systemFunctionPkg => systemFunctionPkg.OwnedSystemFunctionPkgs,
                ILogicalFunctionPkg logicalFunctionPkg => logicalFunctionPkg.OwnedLogicalFunctionPkgs,
                IPhysicalFunctionPkg physicalFunctionPkg => physicalFunctionPkg.OwnedPhysicalFunctionPkgs,
                _ => Enumerable.Empty<IFunctionPkg>(),
            };
        }

        /// <summary>
        /// The functions a function package owns; which property holds them depends on the level of the
        /// package.
        /// </summary>
        /// <param name="package">the function package</param>
        /// <returns>the functions</returns>
        private static IEnumerable<IAbstractFunction> OwnedFunctions(IFunctionPkg package)
        {
            return package switch
            {
                IOperationalActivityPkg activityPkg => activityPkg.OwnedOperationalActivities,
                ISystemFunctionPkg systemFunctionPkg => systemFunctionPkg.OwnedSystemFunctions,
                ILogicalFunctionPkg logicalFunctionPkg => logicalFunctionPkg.OwnedLogicalFunctions,
                IPhysicalFunctionPkg physicalFunctionPkg => physicalFunctionPkg.OwnedPhysicalFunctions,
                _ => Enumerable.Empty<IAbstractFunction>(),
            };
        }

        /// <summary>
        /// The functions of a function package: those it owns, then those of the packages it owns, at any
        /// depth. The functions below a function are not followed.
        /// </summary>
        /// <param name="package">the function package</param>
        /// <returns>the functions</returns>
        private static IEnumerable<IAbstractFunction> FunctionsOf(IFunctionPkg package)
        {
            return OwnedFunctions(package).Concat(OwnedPackages(package).SelectMany(FunctionsOf));
        }
    }
}
