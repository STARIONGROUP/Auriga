// ------------------------------------------------------------------------------------------------
// <copyright file="AbstractFunctionalBlockExtensions.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Extensions
{
    using System.Collections.Generic;
    using System.Linq;
    using System;

    using Auriga.Core;
    using Auriga.Model.Capellacore;
    using Auriga.Model.Cs;
    using Auriga.Model.Ctx;
    using Auriga.Model.Epbs;
    using Auriga.Model.Fa;
    using Auriga.Model.Information;
    using Auriga.Model.La;
    using Auriga.Model.Modellingcore;
    using Auriga.Model.Oa;
    using Auriga.Model.Pa.Deployment;
    using Auriga.Model.Pa;

    /// <summary>
    /// Query extensions for <see cref="Auriga.Model.Fa.IAbstractFunctionalBlock"/> — the base of the Arcadia
    /// components — covering the functions allocated to a block.
    /// </summary>
    public static class AbstractFunctionalBlockExtensions
    {
        /// <summary>
        /// Queries the functions allocated to this block through its owned component-functional
        /// allocations. For a component this is the set of behaviours the component is responsible for.
        /// </summary>
        /// <param name="block">the functional block (typically a component)</param>
        /// <returns>the distinct functions allocated to the block</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="block"/> is <c>null</c></exception>
        public static IEnumerable<Auriga.Model.Fa.IAbstractFunction> QueryAllocatedFunctions(this Auriga.Model.Fa.IAbstractFunctionalBlock block)
        {
            if (block is null)
            {
                throw new ArgumentNullException(nameof(block));
            }

            return block.OwnedFunctionalAllocation
                .SelectMany(allocation => allocation.QueryEndpoints())
                .OfType<Auriga.Model.Fa.IAbstractFunction>()
                .Distinct();
        }

        /// <summary>
        /// The ends of the allocations of functions that leave a block, in the order of the allocations:
        /// the functions, and for a function of a file that is not loaded what the model says of it. Capella
        /// keeps an empty function for such a one, so it counts as allocated.
        /// </summary>
        /// <param name="block">the block</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the ends that are functions</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="block"/> or <paramref name="index"/> is <c>null</c></exception>
        public static List<ReferenceEnd> QueryAllocatedFunctionEnds(this IAbstractFunctionalBlock block, IModelIndex index)
        {
            Guard.NotNull(block, nameof(block));
            Guard.NotNull(index, nameof(index));

            return block.QueryFunctionalAllocations(index)
                .Select(allocation => allocation.QueryTargetEnd())
                .Where(end => end.Is<IAbstractFunction>())
                .ToList();
        }
    }
}
