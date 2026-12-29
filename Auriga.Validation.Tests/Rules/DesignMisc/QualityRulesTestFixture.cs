// ------------------------------------------------------------------------------------------------
// <copyright file="QualityRulesTestFixture.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Tests.Rules.DesignMisc
{
    using System.Linq;

    using Auriga.Core;
    using Auriga.Model.Fa;
    using Auriga.Model.La;

    using NUnit.Framework;

    /// <summary>
    /// Tests the checks of the category <c>quality</c>. Each rule has a test with a model that breaks it,
    /// and one with a model the rule applies to and that meets it.
    /// </summary>
    [TestFixture]
    public class QualityRulesTestFixture
    {
        private LogicalComponentPkg components = null!;

        private LogicalComponent component = null!;

        private LogicalFunction function = null!;

        private FunctionalExchange functionalExchange = null!;

        private ComponentExchange componentExchange = null!;

        [SetUp]
        public void SetUp()
        {
            this.function = new LogicalFunction { Id = "function", Name = "Pump water" };
            this.functionalExchange = new FunctionalExchange { Id = "fe", Name = "Water" };
            this.function.OwnedFunctionalExchanges.Add(this.functionalExchange);

            this.componentExchange = new ComponentExchange { Id = "ce", Name = "Pipe" };
            this.component = new LogicalComponent { Id = "component", Name = "Pump" };
            this.component.OwnedComponentExchanges.Add(this.componentExchange);

            this.components = new LogicalComponentPkg { Id = "components", Name = "Structure" };
            this.components.OwnedLogicalComponents.Add(this.component);
        }

        [Test]
        [Breaks("Q_01")]
        public void Verify_that_elements_without_a_summary_break_Q_01()
        {
            this.componentExchange.Summary = string.Empty;

            var functions = new LogicalFunctionPkg { Id = "functions" };
            functions.OwnedLogicalFunctions.Add(this.function);

            var componentResults = RuleRunner.Run("Q_01", this.components);
            var functionResults = RuleRunner.Run("Q_01", functions);

            Assert.Multiple(() =>
            {
                Assert.That(componentResults.Select(result => result.Element), Is.EquivalentTo(new IAurigaElement[] { this.component, this.componentExchange }));
                Assert.That(functionResults.Select(result => result.Element), Is.EquivalentTo(new IAurigaElement[] { this.function, this.functionalExchange }));
                Assert.That(componentResults.Single(result => result.Element == this.component).Message, Is.EqualTo("Logical Component 'Pump' has no summary."));
                Assert.That(componentResults[0].Severity, Is.EqualTo(Severity.Warning));
            });
        }

        [Test]
        [Meets("Q_01")]
        public void Verify_that_elements_with_a_summary_meet_Q_01()
        {
            this.component.Summary = "Moves the water";
            this.componentExchange.Summary = "Carries the water";

            Assert.That(RuleRunner.Run("Q_01", this.components), Is.Empty);
        }

        [Test]
        [Breaks("Q_02")]
        public void Verify_that_elements_without_a_description_break_Q_02()
        {
            this.component.Description = string.Empty;

            var results = RuleRunner.Run("Q_02", this.components);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EquivalentTo(new IAurigaElement[] { this.component, this.componentExchange }));
                Assert.That(results.Single(result => result.Element == this.componentExchange).Message, Is.EqualTo("Component Exchange 'Pipe' has no description."));
            });
        }

        [Test]
        [Meets("Q_02")]
        public void Verify_that_elements_with_a_description_meet_Q_02()
        {
            this.component.Description = "<p>Moves the water</p>";
            this.componentExchange.Description = "<p>Carries the water</p>";

            Assert.That(RuleRunner.Run("Q_02", this.components), Is.Empty);
        }

        [Test]
        [Breaks("Q_03")]
        public void Verify_that_an_element_with_a_review_breaks_Q_03()
        {
            this.components.Review = " to be split ";

            var results = RuleRunner.Run("Q_03", this.components);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.components }));
                Assert.That(results[0].Message, Is.EqualTo("Logical Component Pkg 'Structure' has a review that is not empty."));
            });
        }

        [Test]
        [Meets("Q_03")]
        public void Verify_that_an_element_with_an_empty_review_meets_Q_03()
        {
            this.component.Review = string.Empty;
            this.componentExchange.Review = " \t\r\n";

            Assert.That(RuleRunner.Run("Q_03", this.components), Is.Empty);
        }
    }
}
