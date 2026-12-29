// ------------------------------------------------------------------------------------------------
// <copyright file="IRuleCatalogue.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation
{
    using System.Collections.Generic;

    /// <summary>
    /// The rules that are known, whether they have a check or not.
    /// </summary>
    public interface IRuleCatalogue
    {
        /// <summary>
        /// Gets the rules, in the order of the catalogue.
        /// </summary>
        IReadOnlyList<RuleDefinition> Rules { get; }

        /// <summary>
        /// Gets the rule with an identifier.
        /// </summary>
        /// <param name="id">the identifier of the rule</param>
        /// <param name="rule">the rule, when there is one</param>
        /// <returns>whether the catalogue has the rule</returns>
        bool TryGetRule(string id, out RuleDefinition rule);
    }
}
