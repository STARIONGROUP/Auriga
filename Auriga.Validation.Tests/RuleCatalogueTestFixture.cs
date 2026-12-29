// ------------------------------------------------------------------------------------------------
// <copyright file="RuleCatalogueTestFixture.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Tests
{
    using System;
    using System.IO;
    using System.Linq;
    using System.Text;

    using NUnit.Framework;

    using Auriga.Extensions;

    /// <summary>
    /// Tests the catalogue: the rules of Capella that are embedded, reading a catalogue file, and the settings
    /// that use a rule.
    /// </summary>
    [TestFixture]
    public class RuleCatalogueTestFixture
    {
        [Test]
        public void Verify_that_each_rule_has_the_severity_the_default_and_the_category_of_Capella()
        {
            var expected = File.ReadAllLines(Path.Combine(TestContext.CurrentContext.TestDirectory, "Reference", "Catalogue", "capella-rules.tsv"))
                .Where(line => line.Length > 0 && !line.StartsWith('#'))
                .OrderBy(line => line, StringComparer.Ordinal)
                .ToList();

            var actual = new RuleCatalogue().Rules
                .Select(rule => $"{rule.Id}\t{rule.Severity}\t{(rule.IsEnabledByDefault ? "true" : "false")}\t{rule.Category}")
                .OrderBy(line => line, StringComparer.Ordinal)
                .ToList();

            Assert.Multiple(() =>
            {
                Assert.That(expected, Has.Count.EqualTo(338));
                Assert.That(actual.Except(expected), Is.Empty, "rules that are not as Capella declares them");
                Assert.That(expected.Except(actual), Is.Empty, "rules of Capella that the catalogue does not have as declared");
                Assert.That(new RuleCatalogue().Rules.Count(rule => !rule.IsEnabledByDefault), Is.EqualTo(42));
            });
        }

        [Test]
        public void Verify_that_the_catalogue_has_the_rules_of_Capella()
        {
            var catalogue = new RuleCatalogue();

            Assert.Multiple(() =>
            {
                Assert.That(catalogue.Rules, Has.Count.EqualTo(338));
                Assert.That(catalogue.Rules.Select(rule => rule.Id), Is.Unique);
                Assert.That(catalogue.Rules.Count(rule => rule.Severity == Severity.Error), Is.EqualTo(144));
                Assert.That(catalogue.Rules.Count(rule => rule.Severity == Severity.Warning), Is.EqualTo(194));
                Assert.That(catalogue.Rules.Select(rule => rule.Category).Distinct().Count(), Is.EqualTo(24));
                Assert.That(catalogue.TryGetRule("DCOM_03", out var rule), Is.True);
                Assert.That(rule.Category, Is.EqualTo("design/completeness"));
                Assert.That(rule.Severity, Is.EqualTo(Severity.Warning));
                Assert.That(rule.IsEnabledByDefault, Is.True);
                Assert.That(catalogue.TryGetRule("DWF_I_23", out var notSupported), Is.True);
                Assert.That(notSupported.NotSupportedReason, Is.Not.Null.And.Not.Empty);
                Assert.That(catalogue.TryGetRule("NO_SUCH_RULE", out _), Is.False);
                Assert.That(catalogue.TryGetRule(null!, out _), Is.False);
            });
        }

        [Test]
        public void Verify_that_rules_of_an_application_are_added_and_a_double_identifier_is_refused()
        {
            var own = new RuleDefinition("OWN_01", "Own rule", "A rule of the application.", "own", Severity.Info, false);
            var catalogue = new RuleCatalogue(new[] { own });

            Assert.Multiple(() =>
            {
                Assert.That(catalogue.Rules, Has.Count.EqualTo(339));
                Assert.That(catalogue.Rules.Last(), Is.SameAs(own));
                Assert.That(own.ToString(), Is.EqualTo("OWN_01 - Own rule"));
                Assert.That(own.NotSupportedReason, Is.Null);
                Assert.That(() => new RuleCatalogue(new[] { own, own }), Throws.ArgumentException);
                Assert.That(() => new RuleCatalogue(new[] { new RuleDefinition("DCOM_03", "Again", string.Empty, "own", Severity.Info) }), Throws.ArgumentException);
                Assert.That(() => new RuleCatalogue(null!), Throws.ArgumentNullException);
                Assert.That(() => new RuleDefinition(string.Empty, "name", "description", "category", Severity.Info), Throws.ArgumentException);
                Assert.That(() => new RuleDefinition("id", string.Empty, "description", "category", Severity.Info), Throws.ArgumentException);
                Assert.That(() => new RuleDefinition("id", "name", "description", string.Empty, Severity.Info), Throws.ArgumentException);
                Assert.That(new RuleDefinition("id", "name", null!, "category", Severity.Info).Description, Is.Empty);
            });
        }

        [Test]
        public void Verify_that_a_catalogue_file_is_read()
        {
            var rules = RuleCatalogue.Read(Stream("<rules category='own/first'><rule id='A' severity='Error' enabled='false'><name> First </name><description>What it checks.</description></rule><rule id='B' severity='Info' category='own/second'><name>Second</name><notSupported>Not yet.</notSupported></rule></rules>"));

            Assert.Multiple(() =>
            {
                Assert.That(rules.Select(rule => rule.Id), Is.EqualTo(Texts("A", "B")));
                Assert.That(rules[0].Name, Is.EqualTo("First"));
                Assert.That(rules[0].Description, Is.EqualTo("What it checks."));
                Assert.That(rules[0].Category, Is.EqualTo("own/first"));
                Assert.That(rules[0].Severity, Is.EqualTo(Severity.Error));
                Assert.That(rules[0].IsEnabledByDefault, Is.False);
                Assert.That(rules[1].Category, Is.EqualTo("own/second"));
                Assert.That(rules[1].IsEnabledByDefault, Is.True);
                Assert.That(rules[1].Description, Is.Empty);
                Assert.That(rules[1].NotSupportedReason, Is.EqualTo("Not yet."));
            });
        }

        [TestCase("not xml")]
        [TestCase("<other/>")]
        [TestCase("<rules category='c'><rule severity='Error'><name>n</name></rule></rules>")]
        [TestCase("<rules category='c'><rule id='A' severity='Fatal'><name>n</name></rule></rules>")]
        [TestCase("<rules category='c'><rule id='A' severity='7'><name>n</name></rule></rules>")]
        [TestCase("<rules category='c'><rule id='A'><name>n</name></rule></rules>")]
        [TestCase("<rules category='c'><rule id='A' severity='Error'/></rules>")]
        [TestCase("<rules><rule id='A' severity='Error'><name>n</name></rule></rules>")]
        public void Verify_that_a_file_that_is_not_a_catalogue_is_refused(string content)
        {
            Assert.That(() => RuleCatalogue.Read(Stream(content)), Throws.InstanceOf<InvalidDataException>());
        }

        [Test]
        public void Verify_that_reading_and_the_settings_check_their_arguments()
        {
            var settings = new ValidationSettings();

            Assert.Multiple(() =>
            {
                Assert.That(() => RuleCatalogue.Read(null!), Throws.ArgumentNullException);
                Assert.That(() => settings.IsEnabled(null!), Throws.ArgumentNullException);
                Assert.That(() => settings.SeverityOf(null!), Throws.ArgumentNullException);
                Assert.That(settings.TransitionInterfacesWithComponents, Is.False, "the default of Capella");
                Assert.That(() => new Violation(null!, "message"), Throws.ArgumentNullException);
                Assert.That(() => new Violation(new Auriga.Model.La.LogicalFunction(), null!), Throws.ArgumentNullException);
                Assert.That(new Violation(new Auriga.Model.La.LogicalFunction(), "message", null!).RelatedElements, Is.Empty);
                Assert.That(new RuleAttribute("A").Id, Is.EqualTo("A"));
            });
        }

        [Test]
        public void Verify_that_the_path_of_an_element_has_the_names_of_its_containers()
        {
            var root = new Auriga.Model.La.LogicalFunction { Name = "Root" };
            var unnamed = new Auriga.Model.La.LogicalFunction();
            var leaf = new Auriga.Model.La.LogicalFunction { Name = "Leaf" };
            root.OwnedFunctions.Add(unnamed);
            unnamed.OwnedFunctions.Add(leaf);

            Assert.Multiple(() =>
            {
                Assert.That(ElementPath.Of(leaf), Is.EqualTo("/Root/[Unnamed element]/Leaf"));
                Assert.That(ElementPath.Of(root), Is.EqualTo("/Root"));
                Assert.That(ElementPath.NameOf(unnamed), Is.Null);
                Assert.That(ElementPath.NameOf(new Auriga.Model.Re.CatalogElement { Name = "Replica" }), Is.EqualTo("Replica"));
                Assert.That(ElementPath.NameOf(new Auriga.Model.Fa.FunctionRealization()), Is.Null);
                Assert.That(() => ElementPath.Of(null!), Throws.ArgumentNullException);
                Assert.That(() => ElementPath.NameOf(null!), Throws.ArgumentNullException);
            });
        }

        /// <summary>
        /// A stream with a text.
        /// </summary>
        private static MemoryStream Stream(string content)
        {
            return new MemoryStream(Encoding.UTF8.GetBytes(content));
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
