// ------------------------------------------------------------------------------------------------
// <copyright file="UnionRulesTestFixture.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Tests.Rules.DataA
{
    using System.Linq;

    using Auriga.Model.Capellacore;
    using Auriga.Model.Ctx;
    using Auriga.Model.Information;
    using Auriga.Model.Information.Datatype;
    using Auriga.Model.Information.Datavalue;

    using NUnit.Framework;

    /// <summary>
    /// Tests the checks of unions of the category <c>design/well-formedness/data</c>. The model of the set-up
    /// has a union with a discriminant and two properties, each selected by a value of the type of the
    /// discriminant, and meets every rule.
    /// </summary>
    [TestFixture]
    public class UnionRulesTestFixture
    {
        private SystemAnalysis analysis = null!;

        private DataPkg data = null!;

        private NumericType kind = null!;

        private LiteralNumericValue one = null!;

        private LiteralNumericValue two = null!;

        private Union union = null!;

        private UnionProperty selector = null!;

        private UnionProperty circle = null!;

        private UnionProperty square = null!;

        [SetUp]
        public void SetUp()
        {
            this.kind = new NumericType { Id = "kind", Name = "Kind" };
            this.one = new LiteralNumericValue { Id = "one", Name = "one", Value = "1", AbstractType = this.kind };
            this.two = new LiteralNumericValue { Id = "two", Name = "two", Value = "2", AbstractType = this.kind };
            this.kind.OwnedDataValues.Add(this.one);
            this.kind.OwnedDataValues.Add(this.two);

            this.selector = new UnionProperty { Id = "selector", Name = "selector", AbstractType = this.kind };
            this.circle = new UnionProperty { Id = "circle", Name = "circle", AbstractType = this.kind };
            this.circle.Qualifier.Add(this.one);
            this.square = new UnionProperty { Id = "square", Name = "square", AbstractType = this.kind };
            this.square.Qualifier.Add(this.two);

            this.union = new Union { Id = "union", Name = "Shape", Discriminant = this.selector };
            this.union.OwnedFeatures.Add(this.selector);
            this.union.OwnedFeatures.Add(this.circle);
            this.union.OwnedFeatures.Add(this.square);

            this.data = new DataPkg { Id = "data", Name = "Data" };
            this.data.OwnedDataTypes.Add(this.kind);
            this.data.OwnedClasses.Add(this.union);

            this.analysis = new SystemAnalysis { Id = "analysis", Name = "System Analysis", OwnedDataPkg = this.data };
        }

        [Test]
        [Breaks("DWF_D_01")]
        public void Verify_that_a_union_property_without_a_qualifier_breaks_DWF_D_01()
        {
            this.square.Qualifier.Clear();

            var results = RuleRunner.Run("DWF_D_01", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.union }));
                Assert.That(results[0].Message, Is.EqualTo("Union Property 'square' of Union 'Shape' has no qualifier."));
                Assert.That(results[0].Severity, Is.EqualTo(Severity.Error));
            });
        }

        [Test]
        [Meets("DWF_D_01")]
        public void Verify_that_qualified_properties_a_default_property_a_variant_and_a_union_without_discriminant_meet_DWF_D_01()
        {
            Assert.That(RuleRunner.Run("DWF_D_01", this.analysis), Is.Empty);

            this.square.Qualifier.Clear();
            this.union.DefaultProperty = this.square;

            Assert.That(RuleRunner.Run("DWF_D_01", this.analysis), Is.Empty);

            this.union.DefaultProperty = null;
            this.union.Kind = UnionKind.VARIANT;

            Assert.That(RuleRunner.Run("DWF_D_01", this.analysis), Is.Empty);

            this.union.Kind = UnionKind.UNION;
            this.union.Discriminant = null;
            this.selector.Qualifier.Add(this.two);

            Assert.That(RuleRunner.Run("DWF_D_01", this.analysis), Is.Empty);
        }

        [Test]
        [Breaks("DWF_D_02")]
        public void Verify_that_a_qualifier_of_two_properties_breaks_DWF_D_02()
        {
            this.square.Qualifier.Add(this.one);

            var results = RuleRunner.Run("DWF_D_02", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.union }));
                Assert.That(results[0].Message, Is.EqualTo("Literal Numeric Value 'one' is a qualifier of Union Property 'square' and is already a qualifier in Union 'Shape'."));
            });
        }

        [Test]
        [Meets("DWF_D_02")]
        public void Verify_that_distinct_qualifiers_and_a_variant_meet_DWF_D_02()
        {
            Assert.That(RuleRunner.Run("DWF_D_02", this.analysis), Is.Empty);

            this.square.Qualifier.Add(this.one);
            this.union.Kind = UnionKind.VARIANT;

            Assert.That(RuleRunner.Run("DWF_D_02", this.analysis), Is.Empty);
        }

        [Test]
        [Breaks("DWF_D_03")]
        public void Verify_that_a_discriminant_with_a_qualifier_breaks_DWF_D_03()
        {
            this.selector.Qualifier.Add(this.one);

            var results = RuleRunner.Run("DWF_D_03", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.union }));
                Assert.That(results[0].Message, Is.EqualTo("Union Property 'selector' is the discriminant of Union 'Shape' and has a qualifier."));
                Assert.That(results[0].Severity, Is.EqualTo(Severity.Warning));
            });
        }

        [Test]
        [Meets("DWF_D_03")]
        public void Verify_that_a_discriminant_without_a_qualifier_meets_DWF_D_03()
        {
            Assert.That(RuleRunner.Run("DWF_D_03", this.analysis), Is.Empty);
        }

        [Test]
        [Breaks("DWF_D_08")]
        public void Verify_that_a_union_without_a_discriminant_breaks_DWF_D_08()
        {
            this.union.Discriminant = null;

            var results = RuleRunner.Run("DWF_D_08", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.union }));
                Assert.That(results[0].Message, Is.EqualTo("Union 'Shape' has no discriminant."));
            });
        }

        [Test]
        [Meets("DWF_D_08")]
        public void Verify_that_a_union_with_a_discriminant_meets_DWF_D_08()
        {
            Assert.That(RuleRunner.Run("DWF_D_08", this.analysis), Is.Empty);
        }

        [Test]
        [Breaks("DWF_D_13")]
        public void Verify_that_a_qualifier_of_another_kind_of_type_breaks_DWF_D_13()
        {
            var text = new StringType { Id = "text", Name = "Text" };
            this.data.OwnedDataTypes.Add(text);

            var word = new LiteralStringValue { Id = "word", Name = "word", AbstractType = text };
            text.OwnedDataValues.Add(word);
            this.circle.Qualifier.Add(word);

            var results = RuleRunner.Run("DWF_D_13", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.circle }));
                Assert.That(results[0].Message, Is.EqualTo("Literal String Value 'word', a qualifier of Union Property 'circle', does not fit the type of the discriminant, Numeric Type 'Kind'."));
            });
        }

        [Test]
        [Breaks("DWF_D_13")]
        public void Verify_that_a_qualifier_without_a_type_and_of_another_nature_breaks_DWF_D_13()
        {
            var word = new LiteralStringValue { Id = "word", Name = "word" };
            this.data.OwnedDataValues.Add(word);
            this.square.Qualifier.Add(word);

            Assert.That(RuleRunner.Run("DWF_D_13", this.analysis).Select(result => result.Element), Is.EqualTo(new[] { this.square }));
        }

        [Test]
        [Meets("DWF_D_13")]
        public void Verify_that_qualifiers_of_the_type_of_a_sub_type_and_of_the_right_nature_meet_DWF_D_13()
        {
            var length = new PhysicalQuantity { Id = "length", Name = "Length" };
            length.OwnedGeneralizations.Add(new Generalization { Id = "generalization", Sub = length, Super = this.kind });
            this.data.OwnedDataTypes.Add(length);

            var metre = new LiteralNumericValue { Id = "metre", Name = "metre", AbstractType = length };
            length.OwnedDataValues.Add(metre);
            this.circle.Qualifier.Add(metre);

            var untyped = new LiteralNumericValue { Id = "untyped", Name = "untyped" };
            this.data.OwnedDataValues.Add(untyped);
            this.square.Qualifier.Add(untyped);

            Assert.That(RuleRunner.Run("DWF_D_13", this.analysis), Is.Empty);
        }

        [Test]
        [Breaks("DWF_D_17")]
        public void Verify_that_a_value_of_the_discriminant_type_that_is_no_qualifier_breaks_DWF_D_17()
        {
            this.square.Qualifier.Clear();

            var results = RuleRunner.Run("DWF_D_17", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.union }));
                Assert.That(results[0].RelatedElements, Does.Contain(this.two));
                Assert.That(results[0].Message, Is.EqualTo("Literal Numeric Value 'two' of Numeric Type 'Kind', the type of the discriminant of Union 'Shape', is not a qualifier of a property of that union."));
            });
        }

        [Test]
        [Meets("DWF_D_17")]
        public void Verify_that_a_union_that_uses_every_value_and_one_without_a_discriminant_meet_DWF_D_17()
        {
            Assert.That(RuleRunner.Run("DWF_D_17", this.analysis), Is.Empty);

            this.square.Qualifier.Clear();
            this.union.Discriminant = null;

            Assert.That(RuleRunner.Run("DWF_D_17", this.analysis), Is.Empty);
        }
    }
}
