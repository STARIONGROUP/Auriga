// ------------------------------------------------------------------------------------------------
// <copyright file="RuleRunner.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Tests
{
    using System.Collections.Generic;
    using System.Linq;

    using Auriga.Core;

    /// <summary>
    /// Runs one rule on a small model, for the tests of the checks.
    /// </summary>
    public static class RuleRunner
    {
        /// <summary>
        /// The scope of the validator, shared by the tests.
        /// </summary>
        private static readonly ValidationScope Scope = ValidationBuilder.Create();

        /// <summary>
        /// Gets the validator with the rules of Capella.
        /// </summary>
        public static IModelValidator Validator { get; } = Scope.BuildModelValidator();

        /// <summary>
        /// Validates an element and everything it contains against one rule, also when the rule is off by
        /// default. A rule that could not be run fails the test.
        /// </summary>
        /// <param name="ruleId">the identifier of the rule</param>
        /// <param name="root">the element</param>
        /// <param name="settings">the settings, or <c>null</c> for the defaults</param>
        /// <returns>the results of that rule</returns>
        public static IReadOnlyList<ValidationResult> Run(string ruleId, IAurigaElement root, ValidationSettings? settings = null)
        {
            NUnit.Framework.Assert.That(Validator.SupportedRules, NUnit.Framework.Does.Contain(ruleId), "the rule has no check");

            settings ??= new ValidationSettings();
            settings.EnabledRules.Add(ruleId);

            var report = Validator.Validate(root, settings);
            var failure = report.Failures.FirstOrDefault(candidate => candidate.Rule.Id == ruleId);

            NUnit.Framework.Assert.That(failure?.Exception, NUnit.Framework.Is.Null, "the rule could not be run");

            return report.Results.Where(result => result.Rule.Id == ruleId).ToList();
        }
    }
}
