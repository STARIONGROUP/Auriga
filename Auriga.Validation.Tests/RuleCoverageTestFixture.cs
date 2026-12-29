// ------------------------------------------------------------------------------------------------
// <copyright file="RuleCoverageTestFixture.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Tests
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Reflection;

    using NUnit.Framework;

    /// <summary>
    /// Checks the catalogue against the checks and against the tests: what is said to be supported is checked
    /// and tested.
    /// </summary>
    [TestFixture]
    public class RuleCoverageTestFixture
    {
        [Test]
        public void Verify_that_a_rule_with_a_check_has_no_reason_for_not_being_supported()
        {
            var both = RuleRunner.Validator.Catalogue.Rules
                .Where(rule => rule.NotSupportedReason != null && RuleRunner.Validator.SupportedRules.Contains(rule.Id))
                .Select(rule => rule.Id);

            Assert.That(both, Is.Empty);
        }

        [Test]
        public void Verify_that_a_rule_without_a_check_has_a_reason_for_not_being_supported()
        {
            var neither = RuleRunner.Validator.Catalogue.Rules
                .Where(rule => rule.NotSupportedReason == null && !RuleRunner.Validator.SupportedRules.Contains(rule.Id))
                .Select(rule => rule.Id);

            Assert.Multiple(() =>
            {
                Assert.That(neither, Is.Empty, "these rules have no check and no reason why not");
                Assert.That(RuleRunner.Validator.SupportedRules, Has.Count.EqualTo(325), "a check was added or removed: change this number on purpose");
            });
        }

        [Test]
        public void Verify_that_every_rule_with_a_check_is_described()
        {
            var notDescribed = RuleRunner.Validator.Catalogue.Rules
                .Where(rule => RuleRunner.Validator.SupportedRules.Contains(rule.Id) || rule.NotSupportedReason != null)
                .Where(rule => IsMissing(rule.Name) || IsMissing(rule.Description))
                .Select(rule => rule.Id);

            Assert.That(notDescribed, Is.Empty, "these rules have no name or no description in the catalogue");
        }

        [Test]
        public void Verify_that_every_rule_with_a_check_has_a_test_that_breaks_it_and_one_that_meets_it()
        {
            var methods = typeof(RuleCoverageTestFixture).Assembly.GetTypes().SelectMany(type => type.GetMethods(BindingFlags.Public | BindingFlags.Instance)).ToList();
            var broken = new HashSet<string>(methods.SelectMany(method => method.GetCustomAttributes<BreaksAttribute>()).Select(attribute => attribute.RuleId), StringComparer.Ordinal);
            var met = new HashSet<string>(methods.SelectMany(method => method.GetCustomAttributes<MeetsAttribute>()).Select(attribute => attribute.RuleId), StringComparer.Ordinal);

            var supported = RuleRunner.Validator.SupportedRules.OrderBy(id => id, StringComparer.Ordinal).ToList();

            Assert.Multiple(() =>
            {
                Assert.That(supported.Where(id => !broken.Contains(id)), Is.Empty, "these rules have no test with [Breaks]");
                Assert.That(supported.Where(id => !met.Contains(id)), Is.Empty, "these rules have no test with [Meets]");
                Assert.That(broken.Concat(met).Where(id => !RuleRunner.Validator.SupportedRules.Contains(id)), Is.Empty, "these tests are for a rule without a check");
            });
        }

        /// <summary>
        /// Tells whether a text of the catalogue still has to be written.
        /// </summary>
        private static bool IsMissing(string text)
        {
            return string.IsNullOrWhiteSpace(text) || text == "TODO";
        }
    }
}
