// ------------------------------------------------------------------------------------------------
// <copyright file="UseCaseRules.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Rules.DesignMisc
{
    using System.Collections.Generic;
    using System.Linq;

    using Auriga.Extensions;
    using Auriga.Model.Interaction;
    using Auriga.Model.La;
    using Auriga.Validation.Rules.Common;

    /// <summary>
    /// The checks of the category <c>design/well-formedness/use_cases</c>: where a capability realization
    /// is, and whether a capability is realized at the next engineering level.
    /// </summary>
    public sealed class UseCaseRules : RuleChecker
    {
        /// <summary>
        /// DWF_UC_01: a capability realization is in the logical architecture, the physical architecture or
        /// the EPBS.
        /// </summary>
        /// <param name="element">the capability realization</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_UC_01")]
        public IEnumerable<Violation> CheckCapabilityRealizationLocation(ICapabilityRealization element, IValidationContext context)
        {
            if (!element.IsInDesignArchitecture())
            {
                yield return Violation(element, $"{element.Describe()} is not in the logical architecture, the physical architecture or the EPBS.");
            }
        }

        /// <summary>
        /// DWF_UC_02: a capability is realized by a capability of the next engineering level. A capability
        /// of the EPBS, the last level, needs none.
        /// </summary>
        /// <param name="element">the capability</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_UC_02")]
        public IEnumerable<Violation> CheckCapabilityIsRealized(IAbstractCapability element, IValidationContext context)
        {
            if (element.QueryIncomingTraces(context.Index).OfType<IAbstractCapabilityRealization>().Any() || element.IsInEpbsLevel())
            {
                yield break;
            }

            var realizer = element.IsInOperationalLevel() ? "capability" : "capability realization";

            yield return Violation(element, $"{element.Describe()} is not realized by a {realizer}.");
        }
    }
}
