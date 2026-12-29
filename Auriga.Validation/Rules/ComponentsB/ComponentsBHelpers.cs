// ------------------------------------------------------------------------------------------------
// <copyright file="ComponentsBHelpers.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Rules.ComponentsB
{
    using System.Collections.Generic;
    using System.Linq;

    using Auriga.Core;
    using Auriga.Extensions;
    using Auriga.Model.Capellamodeller;
    using Auriga.Model.Cs;
    using Auriga.Model.Fa;
    using Auriga.Model.Information;
    using Auriga.Model.Modellingcore;
    using Auriga.Model.Oa;
    using Auriga.Model.Pa;
    using Auriga.Model.Pa.Deployment;
    using Auriga.Validation.Rules.Common;
    using Auriga.Validation.Rules.ComponentsA;

    /// <summary>
    /// Questions about components, ports, exchanges and physical paths that the checks of the second half of
    /// the category <c>design/well-formedness/components</c> ask.
    /// </summary>
    internal static class ComponentsBHelpers
    {
        /// <summary>
        /// Tells whether an allocation by a component exchange leads to a functional exchange of a file that
        /// is not loaded.
        /// </summary>
        /// <param name="allocation">the allocation</param>
        /// <returns>whether what is allocated is such a functional exchange</returns>
        public static bool AllocatesUnloadedFunctionalExchange(IAbstractTrace allocation)
        {
            return allocation.TargetElement == null && allocation.LeadsToUnloaded<IFunctionalExchange>(nameof(IAbstractTrace.TargetElement));
        }

        /// <summary>
        /// Tells whether an allocation by a physical link or a physical path leads to a component exchange of
        /// a file that is not loaded.
        /// </summary>
        /// <param name="allocation">the allocation</param>
        /// <returns>whether what is allocated is such a component exchange</returns>
        public static bool AllocatesUnloadedComponentExchange(IAbstractTrace allocation)
        {
            return allocation.TargetElement == null && allocation.LeadsToUnloaded<IComponentExchange>(nameof(IAbstractTrace.TargetElement));
        }
    }
}
