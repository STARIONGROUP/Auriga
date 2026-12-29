// ------------------------------------------------------------------------------------------------
// <copyright file="ValidationSettings.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation
{
    using System;
    using System.Collections.Generic;

    /// <summary>
    /// Which rules a validation checks, and with which severity. Without settings, a rule is checked when it
    /// is on by default, with the severity of the catalogue.
    /// </summary>
    /// <remarks>
    /// A setting for a rule goes before a setting for its category, and a setting for a category goes before
    /// one for a category above it. When a rule or a category is both switched on and off, it is off.
    /// </remarks>
    public sealed class ValidationSettings
    {
        /// <summary>
        /// Gets the identifiers of the rules that are checked, also when they are off by default.
        /// </summary>
        public ISet<string> EnabledRules { get; } = new HashSet<string>(StringComparer.Ordinal);

        /// <summary>
        /// Gets the identifiers of the rules that are not checked.
        /// </summary>
        public ISet<string> DisabledRules { get; } = new HashSet<string>(StringComparer.Ordinal);

        /// <summary>
        /// Gets the categories whose rules are checked, also the rules that are off by default. A category
        /// includes the categories below it: <c>design</c> includes <c>design/completeness</c>.
        /// </summary>
        public ISet<string> EnabledCategories { get; } = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        /// <summary>
        /// Gets the categories whose rules are not checked. A category includes the categories below it.
        /// </summary>
        public ISet<string> DisabledCategories { get; } = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        /// <summary>
        /// Gets the severity of the results of a rule, by its identifier, where it is not that of the
        /// catalogue.
        /// </summary>
        public IDictionary<string, Severity> Severities { get; } = new Dictionary<string, Severity>(StringComparer.Ordinal);

        /// <summary>
        /// Gets or sets a value indicating whether the interfaces are expected to be carried over together
        /// with the components when an engineering level is made from the one before it. It is the setting
        /// of that name of the transition in Capella, which is off by default, and it decides what the rules
        /// <c>DWF_I_08</c>, <c>TJ_PA_06</c>, <c>TJ_PA_07</c> and <c>TJ_PA_11</c> check.
        /// </summary>
        public bool TransitionInterfacesWithComponents { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether modes and states may be mixed in one hierarchy. It is
        /// the preference of that name in Capella, which is off by default; when it is on, the rules
        /// <c>DWF_SM_06</c>, <c>DWF_SM_15</c> and <c>DWF_SM_16</c> report nothing.
        /// </summary>
        public bool AllowMixedModesAndStates { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether an element may specialize more than one element. It is
        /// the preference of that name in Capella, which is off by default; when it is on, the rule
        /// <c>DWF_D_19</c> reports nothing.
        /// </summary>
        public bool AllowMultipleInheritance { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether a physical component may be deployed more than once. It
        /// is the preference of that name in Capella, which is off by default; when it is on, the rule
        /// <c>DWF_DC_04</c> reports nothing.
        /// </summary>
        public bool AllowMultipleDeployment { get; set; }

        /// <summary>
        /// Tells whether a rule is checked.
        /// </summary>
        /// <param name="rule">the rule</param>
        /// <returns>whether the rule is checked</returns>
        /// <exception cref="ArgumentNullException">the rule is null</exception>
        public bool IsEnabled(RuleDefinition rule)
        {
            if (rule == null)
            {
                throw new ArgumentNullException(nameof(rule));
            }

            if (this.DisabledRules.Contains(rule.Id))
            {
                return false;
            }

            if (this.EnabledRules.Contains(rule.Id))
            {
                return true;
            }

            for (var category = rule.Category; !string.IsNullOrEmpty(category); category = Parent(category))
            {
                if (this.DisabledCategories.Contains(category))
                {
                    return false;
                }

                if (this.EnabledCategories.Contains(category))
                {
                    return true;
                }
            }

            return rule.IsEnabledByDefault;
        }

        /// <summary>
        /// Gets the severity of the results of a rule.
        /// </summary>
        /// <param name="rule">the rule</param>
        /// <returns>the severity</returns>
        /// <exception cref="ArgumentNullException">the rule is null</exception>
        public Severity SeverityOf(RuleDefinition rule)
        {
            if (rule == null)
            {
                throw new ArgumentNullException(nameof(rule));
            }

            return this.Severities.TryGetValue(rule.Id, out var severity) ? severity : rule.Severity;
        }

        /// <summary>
        /// The category above a category.
        /// </summary>
        /// <param name="category">the category</param>
        /// <returns>the category above it, or an empty text for a category at the top</returns>
        private static string Parent(string category)
        {
            var separator = category.LastIndexOf('/');

            return separator < 0 ? string.Empty : category.Substring(0, separator);
        }
    }
}
