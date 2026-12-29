// ------------------------------------------------------------------------------------------------
// <copyright file="ExchangeMechanismRules.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Rules.TransitionInterfaces
{
    using System.Collections.Generic;

    using Auriga.Extensions;
    using Auriga.Model.Information;
    using Auriga.Validation.Rules.Common;

    /// <summary>
    /// The checks of the category <c>transition/consistency/interfaces</c> that ask an exchange item of an
    /// engineering level to state its exchange mechanism.
    /// </summary>
    public sealed class ExchangeMechanismRules : RuleChecker
    {
        /// <summary>
        /// TC_I_06: an exchange item that is in a physical architecture, or that an element of a physical
        /// architecture refers to, states its exchange mechanism.
        /// </summary>
        /// <param name="element">the exchange item</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("TC_I_06")]
        public IEnumerable<Violation> CheckPhysicalExchangeItemStatesMechanism(IExchangeItem element, IValidationContext context)
        {
            if (element.ExchangeMechanism != ExchangeMechanism.UNSET)
            {
                yield break;
            }

            if (element.IsInPhysicalLevel())
            {
                yield return Violation(element, $"{element.Describe()} is in a physical architecture and does not state its exchange mechanism.");
            }
            else if (TransitionInterfacesHelpers.IsReferencedFromPhysicalArchitecture(element, context.Index))
            {
                yield return Violation(element, $"{element.Describe()} is used in a physical architecture and does not state its exchange mechanism.");
            }
        }

        /// <summary>
        /// TC_I_07: an exchange item of an operational analysis states its exchange mechanism.
        /// </summary>
        /// <param name="element">the exchange item</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("TC_I_07")]
        public IEnumerable<Violation> CheckOperationalExchangeItemStatesMechanism(IExchangeItem element, IValidationContext context)
        {
            return ReportUnstated(element, element.IsInOperationalLevel(), "an operational analysis");
        }

        /// <summary>
        /// TC_I_08: an exchange item of a system analysis states its exchange mechanism.
        /// </summary>
        /// <param name="element">the exchange item</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("TC_I_08")]
        public IEnumerable<Violation> CheckSystemExchangeItemStatesMechanism(IExchangeItem element, IValidationContext context)
        {
            return ReportUnstated(element, element.IsInSystemLevel(), "a system analysis");
        }

        /// <summary>
        /// TC_I_09: an exchange item of a logical architecture states its exchange mechanism.
        /// </summary>
        /// <param name="element">the exchange item</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("TC_I_09")]
        public IEnumerable<Violation> CheckLogicalExchangeItemStatesMechanism(IExchangeItem element, IValidationContext context)
        {
            return ReportUnstated(element, element.IsInLogicalLevel(), "a logical architecture");
        }

        /// <summary>
        /// TC_I_10: an exchange item of a product breakdown (EPBS) states its exchange mechanism.
        /// </summary>
        /// <param name="element">the exchange item</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("TC_I_10")]
        public IEnumerable<Violation> CheckProductBreakdownExchangeItemStatesMechanism(IExchangeItem element, IValidationContext context)
        {
            return ReportUnstated(element, element.IsInEpbsLevel(), "an EPBS architecture");
        }

        /// <summary>
        /// Reports an exchange item of an engineering level that does not state its exchange mechanism.
        /// </summary>
        /// <param name="item">the exchange item</param>
        /// <param name="inLevel">whether the exchange item is in the engineering level of the rule</param>
        /// <param name="level">the engineering level, as the message names it</param>
        /// <returns>the violations</returns>
        private static IEnumerable<Violation> ReportUnstated(IExchangeItem item, bool inLevel, string level)
        {
            if (inLevel && item.ExchangeMechanism == ExchangeMechanism.UNSET)
            {
                yield return Violation(item, $"{item.Describe()} is in {level} and does not state its exchange mechanism.");
            }
        }
    }
}
