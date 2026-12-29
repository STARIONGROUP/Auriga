// ------------------------------------------------------------------------------------------------
// <copyright file="ModelValidatorTestFixture.cs" company="Starion Group S.A.">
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
    using System.Threading;

    using Auriga.Core;
    using Auriga.Extensions;
    using Auriga.Model.Fa;
    using Auriga.Model.La;

    using NUnit.Framework;

    /// <summary>
    /// Tests the engine with rules of the test itself: which elements a check gets, the settings, a rule that
    /// throws, cancelling, and what the builder refuses.
    /// </summary>
    [TestFixture]
    public class ModelValidatorTestFixture
    {
        private static readonly RuleDefinition NameRule = new RuleDefinition("T_01", "A function has a name", "Checks that a function has a name.", "test/names", Severity.Warning);

        private static readonly RuleDefinition OffRule = new RuleDefinition("T_02", "Off by default", "Reports every function.", "test/other", Severity.Error, false);

        private static readonly RuleDefinition ThrowingRule = new RuleDefinition("T_03", "Throws", "Throws for the function that is called Bad.", "test/other", Severity.Error);

        private LogicalFunction root = null!;

        private LogicalFunction unnamed = null!;

        [SetUp]
        public void SetUp()
        {
            this.root = new LogicalFunction { Id = "root", Name = "Root" };
            this.unnamed = new LogicalFunction { Id = "unnamed" };
            this.root.OwnedFunctions.Add(new LogicalFunction { Id = "a", Name = "A" });
            this.root.OwnedFunctions.Add(this.unnamed);
            this.root.OwnedFunctions.Add(new LogicalFunction { Id = "bad", Name = "Bad" });
        }

        [Test]
        public void Verify_that_a_rule_of_the_application_is_checked_for_the_elements_of_its_type_and_of_derived_types()
        {
            using var scope = Scope();

            var report = scope.BuildModelValidator().Validate(this.root, Only("T_01"));

            Assert.Multiple(() =>
            {
                Assert.That(report.Results, Has.Count.EqualTo(1));
                Assert.That(report.Results[0].Element, Is.SameAs(this.unnamed));
                Assert.That(report.Results[0].Rule, Is.SameAs(NameRule));
                Assert.That(report.Results[0].Severity, Is.EqualTo(Severity.Warning));
                Assert.That(report.Results[0].Message, Is.EqualTo("The function has no name"));
                Assert.That(report.Results[0].RelatedElements, Is.EqualTo(new[] { this.root }));
                Assert.That(report.Results[0].ToString(), Is.EqualTo("Warning T_01: The function has no name"));
                Assert.That(report.HasErrors, Is.False);
                Assert.That(report.Failures, Is.Empty);
            });
        }

        [Test]
        public void Verify_that_one_element_is_validated_with_what_it_contains_only()
        {
            using var scope = Scope();

            var validator = scope.BuildModelValidator();

            Assert.Multiple(() =>
            {
                Assert.That(validator.Validate(this.root.OwnedFunctions[0], Only("T_01")).Results, Is.Empty);
                Assert.That(validator.Validate(this.unnamed, Only("T_01")).Results, Has.Count.EqualTo(1));
                Assert.That(validator.Validate(new IAurigaElement[] { this.unnamed, this.root, this.unnamed }, Only("T_01")).Results, Has.Count.EqualTo(1), "an element is validated once");
            });
        }

        [Test]
        public void Verify_that_the_settings_switch_rules_and_categories_on_and_off_and_change_the_severity()
        {
            using var scope = Scope();

            var validator = scope.BuildModelValidator();
            var settings = new ValidationSettings();
            settings.DisabledRules.Add("T_03");

            Assert.That(Rules(validator.Validate(this.root, settings)), Is.EqualTo(Texts("T_01")), "T_02 is off by default");

            settings.EnabledRules.Add("T_02");
            settings.Severities["T_02"] = Severity.Info;
            var report = validator.Validate(this.root, settings);

            Assert.Multiple(() =>
            {
                Assert.That(Rules(report), Is.EqualTo(Texts("T_01", "T_02")));
                Assert.That(report.Results.Where(result => result.Rule.Id == "T_02").Select(result => result.Severity).Distinct(), Is.EqualTo(new[] { Severity.Info }));
                Assert.That(report.HasErrors, Is.False);
            });

            settings.DisabledCategories.Add("test");

            Assert.That(Rules(validator.Validate(this.root, settings)), Is.EqualTo(Texts("T_02")), "the setting of a rule goes before that of its category");

            settings.EnabledRules.Clear();
            settings.EnabledCategories.Add("test/other");
            settings.DisabledRules.Clear();
            settings.DisabledRules.Add("T_03");

            Assert.That(Rules(validator.Validate(this.root, settings)), Is.EqualTo(Texts("T_02")), "a category goes before the category above it, and switches on a rule that is off by default");
        }

        [Test]
        public void Verify_that_a_rule_that_throws_is_reported_and_the_other_rules_still_run()
        {
            using var scope = Scope();

            var settings = new ValidationSettings();
            settings.EnabledRules.Add("T_02");

            var report = scope.BuildModelValidator().Validate(this.root, settings);

            Assert.Multiple(() =>
            {
                Assert.That(report.Failures, Has.Count.EqualTo(1));
                Assert.That(report.Failures[0].Rule, Is.SameAs(ThrowingRule));
                Assert.That(report.Failures[0].Element, Is.SameAs(this.root.OwnedFunctions[2]));
                Assert.That(report.Failures[0].Exception, Is.InstanceOf<InvalidOperationException>());
                Assert.That(report.Results.Where(result => result.Rule.Id == "T_03"), Is.Empty, "a rule that could not be run has no results");
                Assert.That(report.Results.Count(result => result.Rule.Id == "T_02"), Is.EqualTo(4), "the other rules run for every element");
                Assert.That(report.Results.Count(result => result.Rule.Id == "T_01"), Is.EqualTo(1));
                Assert.That(report.HasErrors, Is.True);
            });
        }

        [Test]
        public void Verify_that_a_validation_can_be_cancelled()
        {
            using var scope = Scope();
            using var cancellation = new CancellationTokenSource();

            var validator = scope.AddRule(new RuleDefinition("T_04", "Cancels", "Cancels the validation.", "test/other", Severity.Info)).AddRuleChecker(new CancellingChecker(cancellation)).BuildModelValidator();

            Assert.That(() => validator.Validate(this.root, Only("T_04"), cancellation.Token), Throws.InstanceOf<OperationCanceledException>());

            using var cancelled = new CancellationTokenSource();
            cancelled.Cancel();

            Assert.That(() => validator.Validate(this.root, null, cancelled.Token), Throws.InstanceOf<OperationCanceledException>());
        }

        [Test]
        public void Verify_that_arguments_are_checked()
        {
            using var scope = Scope();

            var validator = scope.BuildModelValidator();

            Assert.Multiple(() =>
            {
                Assert.That(() => validator.Validate((IAurigaElement)null!), Throws.ArgumentNullException);
                Assert.That(() => validator.Validate((IEnumerable<IAurigaElement>)null!), Throws.ArgumentNullException);
                Assert.That(() => ((ValidationScope)null!).BuildModelValidator(), Throws.ArgumentNullException);
                Assert.That(() => ((ValidationScope)null!).BuildRuleCatalogue(), Throws.ArgumentNullException);
                Assert.That(() => scope.AddRule(null!), Throws.ArgumentNullException);
                Assert.That(() => scope.AddRuleChecker(null!), Throws.ArgumentNullException);
                Assert.That(() => scope.UsingRuleCatalogue(null!), Throws.ArgumentNullException);
                Assert.That(() => scope.WithLogger(null!), Throws.ArgumentNullException);
                Assert.That(() => new ModelValidator(null!, Array.Empty<RuleChecker>(), Microsoft.Extensions.Logging.Abstractions.NullLoggerFactory.Instance), Throws.ArgumentNullException);
                Assert.That(() => new ModelValidator(new RuleCatalogue(), null!, Microsoft.Extensions.Logging.Abstractions.NullLoggerFactory.Instance), Throws.ArgumentNullException);
                Assert.That(() => new ModelValidator(new RuleCatalogue(), Array.Empty<RuleChecker>(), null!), Throws.ArgumentNullException);
            });
        }

        [Test]
        public void Verify_that_a_check_for_an_unknown_rule_or_with_wrong_parameters_is_refused()
        {
            using var unknown = ValidationBuilder.Create().AddRuleChecker(new TestChecker());
            using var wrong = ValidationBuilder.Create().AddRule(NameRule).AddRuleChecker(new WrongChecker());

            Assert.Multiple(() =>
            {
                Assert.That(() => unknown.BuildModelValidator(), Throws.InvalidOperationException.With.Message.Contains("'T_02'").And.Message.Contains("not in the catalogue"));
                Assert.That(() => wrong.BuildModelValidator(), Throws.InvalidOperationException.With.Message.Contains("WrongChecker.Check"));
            });
        }

        [Test]
        public void Verify_that_the_catalogue_can_be_replaced_and_the_services_log()
        {
            var catalogue = new RuleCatalogue(new[] { NameRule, OffRule, ThrowingRule });

            using var scope = ValidationBuilder.Create()
                .WithLogger(Microsoft.Extensions.Logging.Abstractions.NullLoggerFactory.Instance)
                .UsingRuleCatalogue(catalogue)
                .AddRuleChecker(new TestChecker());

            var validator = scope.BuildModelValidator();

            Assert.Multiple(() =>
            {
                Assert.That(validator.Catalogue, Is.SameAs(catalogue));
                Assert.That(scope.BuildRuleCatalogue(), Is.SameAs(catalogue));
                Assert.That(validator.SupportedRules, Is.SupersetOf(Texts("T_01", "T_02", "T_03")));
            });
        }

        /// <summary>
        /// A scope with the rules and the checker of this fixture.
        /// </summary>
        private static ValidationScope Scope()
        {
            return ValidationBuilder.Create().AddRule(NameRule).AddRule(OffRule).AddRule(ThrowingRule).AddRuleChecker(new TestChecker());
        }

        /// <summary>
        /// Settings that check one category of the test only, and in it only one rule.
        /// </summary>
        private static ValidationSettings Only(string ruleId)
        {
            var settings = new ValidationSettings();

            // the rules of Capella are left out: some of them report the bare functions of this fixture
            foreach (var rule in RuleRunner.Validator.Catalogue.Rules)
            {
                settings.DisabledRules.Add(rule.Id);
            }

            foreach (var id in Texts("T_01", "T_02", "T_03", "T_04").Where(id => id != ruleId))
            {
                settings.DisabledRules.Add(id);
            }

            settings.EnabledRules.Add(ruleId);

            return settings;
        }

        /// <summary>
        /// The rules of the test that have a result, in order and once each.
        /// </summary>
        private static List<string> Rules(ValidationReport report)
        {
            return report.Results.Select(result => result.Rule.Id).Where(id => id.StartsWith("T_", StringComparison.Ordinal)).Distinct().OrderBy(id => id, StringComparer.Ordinal).ToList();
        }

        private sealed class TestChecker : RuleChecker
        {
            [Rule("T_01")]
            public IEnumerable<Violation> CheckName(IAbstractFunction function, IValidationContext context)
            {
                if (string.IsNullOrEmpty(function.Name))
                {
                    yield return Violation(function, "The function has no name", function.Container!);
                }
            }

            [Rule("T_02")]
            public IEnumerable<Violation> CheckAlways(ILogicalFunction function, IValidationContext context)
            {
                yield return Violation(function, "A function");
            }

            [Rule("T_03")]
            public IEnumerable<Violation> CheckThrows(IAbstractFunction function, IValidationContext context)
            {
                yield return Violation(function, "Before the exception");

                if (function.Name == "Bad")
                {
                    throw new InvalidOperationException("The check failed");
                }
            }

            public IEnumerable<Violation> NotARule(IAbstractFunction function, IValidationContext context)
            {
                throw new NotSupportedException();
            }
        }

        private sealed class WrongChecker : RuleChecker
        {
            [Rule("T_01")]
            public IEnumerable<Violation> Check(IAbstractFunction function)
            {
                return Enumerable.Empty<Violation>();
            }
        }

        private sealed class CancellingChecker : RuleChecker
        {
            private readonly CancellationTokenSource cancellation;

            public CancellingChecker(CancellationTokenSource cancellation)
            {
                this.cancellation = cancellation;
            }

            [Rule("T_04")]
            public IEnumerable<Violation> Check(IAbstractFunction function, IValidationContext context)
            {
                this.cancellation.Cancel();

                return Enumerable.Empty<Violation>();
            }
        }

        [Test]
        public void Verify_that_a_context_needs_an_index_and_has_defaults_for_the_rest()
        {
            var context = new ValidationContext(ModelIndex.Create(this.root));

            Assert.Multiple(() =>
            {
                Assert.That(() => new ValidationContext(null!), Throws.ArgumentNullException);
                Assert.That(context.Settings, Is.Not.Null);
                Assert.That(context.Roots, Is.Empty);
            });
        }

        /// <summary>
        /// The texts as a list, to compare with.
        /// </summary>
        private static string[] Texts(params string[] texts)
        {
            return texts;
        }
    }
}
