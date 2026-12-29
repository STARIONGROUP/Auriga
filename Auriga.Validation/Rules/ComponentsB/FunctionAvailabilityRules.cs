// ------------------------------------------------------------------------------------------------
// <copyright file="FunctionAvailabilityRules.cs" company="Starion Group S.A.">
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
    using Auriga.Model.Capellacommon;
    using Auriga.Model.Fa;
    using Auriga.Validation.Rules.Common;

    /// <summary>
    /// The check of the category <c>design/well-formedness/components</c> on the modes and states in which a
    /// function is available.
    /// </summary>
    public sealed class FunctionAvailabilityRules : RuleChecker
    {
        /// <summary>
        /// DWF_DC_35: when the functional chains a function takes part in are available in modes or states,
        /// the function is available in at least one of them. A mode or state of a file that is not loaded
        /// counts as one of a chain, and is never one the function is seen to be available in.
        /// </summary>
        /// <param name="element">the function</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_DC_35")]
        public IEnumerable<Violation> CheckFunctionIsAvailableInStateOfItsChains(IAbstractFunction element, IValidationContext context)
        {
            var chains = element.QueryInvolvingFunctionalChains(context.Index).ToArray();
            var statesOfChains = new HashSet<IState>(chains.SelectMany(chain => chain.AvailableInStates).Where(state => state != null));

            var limited = chains
                .Where(chain => chain.AvailableInStates.Count > 0 || chain.CountUnloaded(nameof(IFunctionalChain.AvailableInStates)) > 0)
                .Cast<IAurigaElement>()
                .ToArray();
            var chainsHaveStates = statesOfChains.Count > 0 || chains.Any(chain => chain.CountUnloaded(nameof(IFunctionalChain.AvailableInStates)) > 0);

            if (chainsHaveStates && !element.AvailableInStates.Any(statesOfChains.Contains))
            {
                yield return Violation(element, $"{element.Describe()} is available in none of the modes and states in which the functional chains it takes part in are available.", limited);
            }
        }
    }
}
