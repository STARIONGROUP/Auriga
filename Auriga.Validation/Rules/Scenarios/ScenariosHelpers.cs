// ------------------------------------------------------------------------------------------------
// <copyright file="ScenariosHelpers.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Rules.Scenarios
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    using Auriga.Core;
    using Auriga.Extensions;
    using Auriga.Model.Cs;
    using Auriga.Model.Fa;
    using Auriga.Model.Information;
    using Auriga.Model.Interaction;
    using Auriga.Model.La;
    using Auriga.Model.Modellingcore;
    using Auriga.Model.Pa;
    using Auriga.Validation.Rules.Common;

    /// <summary>
    /// Questions about scenarios, their messages and the components behind their instance roles that the
    /// checks of the category <c>design/well-formedness/scenarios</c> ask.
    /// </summary>
    internal static class ScenariosHelpers
    {
        /// <summary>
        /// The number of exchange items that the operation a message invokes carries, with the items of a
        /// file that is not loaded. An exchange item allocation counts for one, also without an item and
        /// also when the allocation itself is in a file that is not loaded.
        /// </summary>
        /// <param name="operation">the end of the reference to the operation</param>
        /// <returns>the number of exchange items</returns>
        internal static int CountExchangeItemsOfOperation(ReferenceEnd operation)
        {
            return operation.Element switch
            {
                IFunctionalExchange functional => functional.ExchangedItems.Count + functional.CountUnloaded(nameof(IFunctionalExchange.ExchangedItems)),
                IComponentExchange component => component.ConvoyedInformations.Count + component.CountUnloaded(nameof(IComponentExchange.ConvoyedInformations)),
                _ => operation.Is<IExchangeItemAllocation>() ? 1 : 0,
            };
        }
    }
}
