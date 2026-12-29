// ------------------------------------------------------------------------------------------------
// <copyright file="RuleDefinition.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation
{
    using System;

    /// <summary>
    /// The description of a rule in the <see cref="IRuleCatalogue"/>: what it is called, what it checks, and
    /// how it is set by default. The check itself is a method of a <see cref="RuleChecker"/> that carries a
    /// <see cref="RuleAttribute"/> with the same <see cref="Id"/>.
    /// </summary>
    public sealed class RuleDefinition
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RuleDefinition"/> class.
        /// </summary>
        /// <param name="id">the identifier of the rule, such as <c>DCOM_03</c></param>
        /// <param name="name">the short name of the rule</param>
        /// <param name="description">what the rule checks</param>
        /// <param name="category">the category of the rule, as a path such as <c>design/completeness</c></param>
        /// <param name="severity">the severity of a result, unless the settings change it</param>
        /// <param name="isEnabledByDefault">whether the rule is checked unless the settings say otherwise</param>
        /// <param name="notSupportedReason">why the rule has no check, or <c>null</c> for a rule that has one</param>
        /// <exception cref="ArgumentException">the identifier, the name or the category is null or empty</exception>
        public RuleDefinition(string id, string name, string description, string category, Severity severity, bool isEnabledByDefault = true, string? notSupportedReason = null)
        {
            if (string.IsNullOrEmpty(id))
            {
                throw new ArgumentException("The identifier of a rule must be provided.", nameof(id));
            }

            if (string.IsNullOrEmpty(name))
            {
                throw new ArgumentException("The name of a rule must be provided.", nameof(name));
            }

            if (string.IsNullOrEmpty(category))
            {
                throw new ArgumentException("The category of a rule must be provided.", nameof(category));
            }

            this.Id = id;
            this.Name = name;
            this.Description = description ?? string.Empty;
            this.Category = category;
            this.Severity = severity;
            this.IsEnabledByDefault = isEnabledByDefault;
            this.NotSupportedReason = string.IsNullOrEmpty(notSupportedReason) ? null : notSupportedReason;
        }

        /// <summary>
        /// Gets the identifier of the rule, such as <c>DCOM_03</c>. A rule that Capella has too carries the
        /// identifier it has there.
        /// </summary>
        public string Id { get; }

        /// <summary>
        /// Gets the short name of the rule.
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// Gets what the rule checks.
        /// </summary>
        public string Description { get; }

        /// <summary>
        /// Gets the category of the rule, as a path of lower-case segments such as
        /// <c>design/well-formedness/data</c>.
        /// </summary>
        public string Category { get; }

        /// <summary>
        /// Gets the severity of a result of the rule, unless the settings change it.
        /// </summary>
        public Severity Severity { get; }

        /// <summary>
        /// Gets a value indicating whether the rule is checked unless the settings say otherwise.
        /// </summary>
        public bool IsEnabledByDefault { get; }

        /// <summary>
        /// Gets why the rule has no check, or <c>null</c> for a rule that is meant to have one.
        /// </summary>
        public string? NotSupportedReason { get; }

        /// <summary>
        /// Returns the identifier and the name of the rule.
        /// </summary>
        /// <returns>the text</returns>
        public override string ToString()
        {
            return $"{this.Id} - {this.Name}";
        }
    }
}
