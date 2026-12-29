// ------------------------------------------------------------------------------------------------
// <copyright file="FunctionPortExtensions.cs" company="Starion Group S.A.">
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
    using Auriga.Model.Cs;
    using Auriga.Model.Ctx;
    using Auriga.Model.Epbs;
    using Auriga.Model.Fa;
    using Auriga.Model.Information.Communication;
    using Auriga.Model.Information;
    using Auriga.Model.La;
    using Auriga.Model.Oa;
    using Auriga.Model.Pa;

    /// <summary>
    /// Query extensions for <see cref="IFunctionPort"/>, a port of a function.
    /// </summary>
    public static class FunctionPortExtensions
    {
        /// <summary>
        /// The exchange items of a function port: those that arrive at an input port, or those that leave an
        /// output port.
        /// </summary>
        /// <param name="port">the function port</param>
        /// <returns>the exchange items, as often as the port names them</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="port"/> is <c>null</c></exception>
        public static IEnumerable<IExchangeItem> QueryPortExchangeItems(this IFunctionPort port)
        {
            Guard.NotNull(port, nameof(port));

            return port switch
            {
                IFunctionInputPort input => input.IncomingExchangeItems,
                IFunctionOutputPort output => output.OutgoingExchangeItems,
                _ => Enumerable.Empty<IExchangeItem>(),
            };
        }

        /// <summary>
        /// The functional exchanges of a function port: those that arrive at an input port, or those that
        /// leave an output port.
        /// </summary>
        /// <param name="port">the function port</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the functional exchanges</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="port"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IFunctionalExchange> QueryPortExchanges(this IFunctionPort port, IModelIndex index)
        {
            Guard.NotNull(port, nameof(port));
            Guard.NotNull(index, nameof(index));

            return port switch
            {
                IFunctionInputPort input => input.QueryIncomingFunctionalExchanges(index),
                IFunctionOutputPort output => output.QueryOutgoingFunctionalExchanges(index),
                _ => Enumerable.Empty<IFunctionalExchange>(),
            };
        }

        /// <summary>
        /// Counts the exchange items of a function port that are in a file that is not loaded.
        /// </summary>
        /// <param name="port">the function port</param>
        /// <returns>the number of such exchange items</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="port"/> is <c>null</c></exception>
        public static int CountUnloadedPortExchangeItems(this IFunctionPort port)
        {
            Guard.NotNull(port, nameof(port));

            return port switch
            {
                IFunctionInputPort input => input.CountUnloaded(nameof(IFunctionInputPort.IncomingExchangeItems)),
                IFunctionOutputPort output => output.CountUnloaded(nameof(IFunctionOutputPort.OutgoingExchangeItems)),
                _ => 0,
            };
        }
    }
}
