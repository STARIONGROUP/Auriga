// ------------------------------------------------------------------------------------------------
// <copyright file="FunctionalExchangeExtensions.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Extensions
{
    using Auriga.Core;
    using System;

    /// <summary>
    /// Query extensions for <see cref="Auriga.Model.Fa.IFunctionalExchange"/> — the directed flow between two
    /// function ports — resolving each end to its owning function.
    /// </summary>
    public static class FunctionalExchangeExtensions
    {
        /// <summary>
        /// Returns the function at the source end of this exchange: the function that owns the exchange's
        /// source port, or the operational activity itself, as activities have no ports. It is <c>null</c>
        /// when the source or its owner is not resolved.
        /// </summary>
        /// <param name="exchange">the functional exchange</param>
        /// <returns>the source function, or <c>null</c></returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="exchange"/> is <c>null</c></exception>
        public static Auriga.Model.Fa.IAbstractFunction? QuerySourceFunction(this Auriga.Model.Fa.IFunctionalExchange exchange)
        {
            if (exchange is null)
            {
                throw new ArgumentNullException(nameof(exchange));
            }

            return exchange.Source.QueryRelatedFunction();
        }

        /// <summary>
        /// Returns the function at the target end of this exchange: the function that owns the exchange's
        /// target port, or the operational activity itself, as activities have no ports. It is <c>null</c>
        /// when the target or its owner is not resolved.
        /// </summary>
        /// <param name="exchange">the functional exchange</param>
        /// <returns>the target function, or <c>null</c></returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="exchange"/> is <c>null</c></exception>
        public static Auriga.Model.Fa.IAbstractFunction? QueryTargetFunction(this Auriga.Model.Fa.IFunctionalExchange exchange)
        {
            if (exchange is null)
            {
                throw new ArgumentNullException(nameof(exchange));
            }

            return exchange.Target.QueryRelatedFunction();
        }
    }
}
