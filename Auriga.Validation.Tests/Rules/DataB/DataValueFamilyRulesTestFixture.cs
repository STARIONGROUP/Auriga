// ------------------------------------------------------------------------------------------------
// <copyright file="DataValueFamilyRulesTestFixture.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Tests.Rules.DataB
{
    using System.Linq;

    using Auriga.Model.Capellacore;
    using Auriga.Model.Ctx;
    using Auriga.Model.Information;
    using Auriga.Model.Information.Datatype;
    using Auriga.Model.Information.Datavalue;
    using Auriga.Model.Modellingcore;

    using NUnit.Framework;

    /// <summary>
    /// Tests the checks of data values of the second half of the category
    /// <c>design/well-formedness/data</c>. The model of the set-up has a package of data with a numeric type
    /// and an enumeration of two literals without a value, which meets every rule.
    /// </summary>
    [TestFixture]
    public class DataValueFamilyRulesTestFixture
    {
        private SystemAnalysis analysis = null!;

        private DataPkg data = null!;

        private NumericType integer = null!;

        private Enumeration colour = null!;

        private EnumerationLiteral red = null!;

        private EnumerationLiteral green = null!;

        [SetUp]
        public void SetUp()
        {
            this.integer = new NumericType { Id = "integer", Name = "Integer" };
            this.colour = new Enumeration { Id = "colour", Name = "Colour" };
            this.red = new EnumerationLiteral { Id = "red", Name = "red", AbstractType = this.colour };
            this.green = new EnumerationLiteral { Id = "green", Name = "green", AbstractType = this.colour };
            this.colour.OwnedLiterals.Add(this.red);
            this.colour.OwnedLiterals.Add(this.green);

            this.data = new DataPkg { Id = "data", Name = "Data" };
            this.data.OwnedDataTypes.Add(this.integer);
            this.data.OwnedDataTypes.Add(this.colour);

            this.analysis = new SystemAnalysis { Id = "analysis", Name = "System Analysis", OwnedDataPkg = this.data };
        }

        [Test]
        [Breaks("DWF_D_33")]
        [Breaks("DWF_D_34")]
        [Breaks("DWF_D_35")]
        [Breaks("DWF_D_36")]
        [Breaks("DWF_D_37")]
        public void Verify_that_a_value_without_a_type_breaks_the_rule_of_its_family()
        {
            var text = new LiteralStringValue { Id = "text", Name = "text" };
            var textReference = new StringReference { Id = "textReference", Name = "text reference" };
            var complex = new ComplexValue { Id = "complex", Name = "complex" };
            var complexReference = new ComplexValueReference { Id = "complexReference", Name = "complex reference" };
            var enumerationReference = new EnumerationReference { Id = "enumerationReference", Name = "colour reference" };
            var number = new LiteralNumericValue { Id = "number", Name = "number" };
            var numberReference = new NumericReference { Id = "numberReference", Name = "number reference" };
            var binary = new BinaryExpression { Id = "binary", Name = "binary" };
            var unary = new UnaryExpression { Id = "unary", Name = "unary" };

            foreach (var value in new IDataValue[] { text, textReference, complex, complexReference, enumerationReference, number, numberReference, binary, unary })
            {
                this.data.OwnedDataValues.Add(value);
            }

            Assert.Multiple(() =>
            {
                Assert.That(RuleRunner.Run("DWF_D_33", this.analysis).Select(result => result.Element), Is.EqualTo(new IDataValue[] { text, textReference }));
                Assert.That(RuleRunner.Run("DWF_D_33", this.analysis)[0].Message, Is.EqualTo("Literal String Value 'text' has no type."));
                Assert.That(RuleRunner.Run("DWF_D_34", this.analysis).Select(result => result.Element), Is.EqualTo(new IDataValue[] { complex, complexReference }));
                Assert.That(RuleRunner.Run("DWF_D_35", this.analysis).Select(result => result.Element), Is.EqualTo(new IDataValue[] { enumerationReference }));
                Assert.That(RuleRunner.Run("DWF_D_36", this.analysis).Select(result => result.Element), Is.EqualTo(new IDataValue[] { number, numberReference }));
                Assert.That(RuleRunner.Run("DWF_D_37", this.analysis).Select(result => result.Element), Is.EqualTo(new IDataValue[] { binary, unary }));
            });
        }

        [Test]
        [Meets("DWF_D_33")]
        [Meets("DWF_D_34")]
        [Meets("DWF_D_35")]
        [Meets("DWF_D_36")]
        [Meets("DWF_D_37")]
        public void Verify_that_values_with_a_type_meet_the_rules_of_their_family()
        {
            var word = new StringType { Id = "word", Name = "Word" };
            var record = new Class { Id = "record", Name = "Record" };
            this.data.OwnedDataTypes.Add(word);
            this.data.OwnedClasses.Add(record);

            this.data.OwnedDataValues.Add(new LiteralStringValue { Id = "text", Name = "text", AbstractType = word });
            this.data.OwnedDataValues.Add(new StringReference { Id = "textReference", Name = "text reference", AbstractType = word });
            this.data.OwnedDataValues.Add(new ComplexValue { Id = "complex", Name = "complex", AbstractType = record });
            this.data.OwnedDataValues.Add(new ComplexValueReference { Id = "complexReference", Name = "complex reference", AbstractType = record });
            this.data.OwnedDataValues.Add(new EnumerationReference { Id = "enumerationReference", Name = "colour reference", AbstractType = this.colour });
            this.data.OwnedDataValues.Add(new LiteralNumericValue { Id = "number", Name = "number", AbstractType = this.integer });
            this.data.OwnedDataValues.Add(new NumericReference { Id = "numberReference", Name = "number reference", AbstractType = this.integer });
            this.data.OwnedDataValues.Add(new BinaryExpression { Id = "binary", Name = "binary", AbstractType = this.integer });
            this.data.OwnedDataValues.Add(new UnaryExpression { Id = "unary", Name = "unary", AbstractType = this.integer });

            Assert.Multiple(() =>
            {
                Assert.That(RuleRunner.Run("DWF_D_33", this.analysis), Is.Empty);
                Assert.That(RuleRunner.Run("DWF_D_34", this.analysis), Is.Empty);
                Assert.That(RuleRunner.Run("DWF_D_35", this.analysis), Is.Empty);
                Assert.That(RuleRunner.Run("DWF_D_36", this.analysis), Is.Empty);
                Assert.That(RuleRunner.Run("DWF_D_37", this.analysis), Is.Empty);
            });
        }

        [Test]
        [Breaks("DWF_D_39")]
        public void Verify_that_a_value_without_a_name_in_a_package_a_data_type_or_a_class_breaks_DWF_D_39()
        {
            var inPackage = new LiteralNumericValue { Id = "inPackage" };
            var inType = new LiteralNumericValue { Id = "inType", Name = string.Empty };
            var inClass = new LiteralNumericValue { Id = "inClass" };
            var record = new Class { Id = "record", Name = "Record" };

            this.data.OwnedDataValues.Add(inPackage);
            this.integer.OwnedDataValues.Add(inType);
            record.OwnedDataValues.Add(inClass);
            this.data.OwnedClasses.Add(record);

            var results = RuleRunner.Run("DWF_D_39", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EquivalentTo(new[] { inPackage, inType, inClass }));
                Assert.That(results.Select(result => result.Message), Does.Contain("Literal Numeric Value without a name is defined in Data Pkg 'Data' and needs a name."));
            });
        }

        [Test]
        [Meets("DWF_D_39")]
        public void Verify_that_a_named_value_and_a_value_that_belongs_to_another_element_meet_DWF_D_39()
        {
            this.data.OwnedDataValues.Add(new LiteralNumericValue { Id = "named", Name = "named" });

            var record = new Class { Id = "record", Name = "Record" };
            record.OwnedFeatures.Add(new Property { Id = "count", Name = "count", OwnedMinCard = new LiteralNumericValue { Id = "minimum", Value = "1" } });
            this.data.OwnedClasses.Add(record);

            this.red.DomainValue = new LiteralNumericValue { Id = "one", Value = "1" };
            this.green.DomainValue = new LiteralNumericValue { Id = "two", Value = "2" };

            Assert.That(RuleRunner.Run("DWF_D_39", this.analysis), Is.Empty);
        }

        [Test]
        [Breaks("DWF_D_44")]
        public void Verify_that_literals_of_which_some_have_a_value_break_DWF_D_44()
        {
            this.red.DomainValue = new LiteralNumericValue { Id = "one", Value = "1" };

            var results = RuleRunner.Run("DWF_D_44", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.colour }));
                Assert.That(results[0].Message, Is.EqualTo("Enumeration 'Colour' has no domain type: either none of its literals has a value, or each of them has a numeric value."));
            });
        }

        [Test]
        [Breaks("DWF_D_44")]
        public void Verify_that_text_values_without_a_domain_type_break_DWF_D_44()
        {
            this.red.DomainValue = new LiteralStringValue { Id = "one", Value = "r" };
            this.green.DomainValue = new LiteralStringValue { Id = "two", Value = "g" };

            Assert.That(RuleRunner.Run("DWF_D_44", this.analysis).Select(result => result.Element), Is.EqualTo(new[] { this.colour }));
        }

        [Test]
        [Breaks("DWF_D_44")]
        public void Verify_that_values_that_do_not_fit_the_domain_type_break_DWF_D_44()
        {
            var word = new StringType { Id = "word", Name = "Word" };
            this.data.OwnedDataTypes.Add(word);
            this.colour.DomainType = this.integer;

            // no values at all
            Assert.That(RuleRunner.Run("DWF_D_44", this.analysis).Select(result => result.Element), Is.EqualTo(new[] { this.colour }));

            // a value of another type
            this.red.DomainValue = new LiteralNumericValue { Id = "one", Value = "1", AbstractType = this.integer };
            this.green.DomainValue = new LiteralStringValue { Id = "two", Value = "g", AbstractType = word };

            var results = RuleRunner.Run("DWF_D_44", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.colour }));
                Assert.That(results[0].Message, Does.StartWith("Enumeration 'Colour' has the domain type Numeric Type 'Integer': "));
            });

            // one value with a type and one without
            this.green.DomainValue = new LiteralNumericValue { Id = "two", Value = "2" };

            Assert.That(RuleRunner.Run("DWF_D_44", this.analysis).Select(result => result.Element), Is.EqualTo(new[] { this.colour }));

            // a value that is an expression
            this.green.DomainValue = new BinaryExpression { Id = "two", AbstractType = this.integer };

            Assert.That(RuleRunner.Run("DWF_D_44", this.analysis).Select(result => result.Element), Is.EqualTo(new[] { this.colour }));
        }

        [Test]
        [Meets("DWF_D_44")]
        public void Verify_that_literals_without_values_or_with_numbers_meet_DWF_D_44()
        {
            Assert.That(RuleRunner.Run("DWF_D_44", this.analysis), Is.Empty);

            var two = new LiteralNumericValue { Id = "two", Name = "two", Value = "2" };
            this.data.OwnedDataValues.Add(two);
            this.red.DomainValue = new LiteralNumericValue { Id = "one", Value = "1" };
            this.green.DomainValue = new NumericReference { Id = "reference", ReferencedValue = new NumericReference { Id = "inner", ReferencedValue = two } };

            Assert.That(RuleRunner.Run("DWF_D_44", this.analysis), Is.Empty);

            this.colour.OwnedLiterals.Clear();
            this.colour.DomainType = this.integer;

            Assert.That(RuleRunner.Run("DWF_D_44", this.analysis), Is.Empty);
        }

        [Test]
        [Meets("DWF_D_44")]
        public void Verify_that_values_of_the_domain_type_a_sub_type_or_no_type_meet_DWF_D_44()
        {
            var small = new NumericType { Id = "small", Name = "Small" };
            small.OwnedGeneralizations.Add(new Generalization { Id = "generalization", Sub = small, Super = this.integer });
            this.data.OwnedDataTypes.Add(small);
            this.colour.DomainType = this.integer;

            this.red.DomainValue = new LiteralNumericValue { Id = "one", Value = "1", AbstractType = this.integer };
            this.green.DomainValue = new LiteralNumericValue { Id = "two", Value = "2", AbstractType = small };

            Assert.That(RuleRunner.Run("DWF_D_44", this.analysis), Is.Empty);

            this.red.DomainValue = new LiteralNumericValue { Id = "one", Value = "1" };
            this.green.DomainValue = new LiteralStringValue { Id = "two", Value = "2" };

            Assert.That(RuleRunner.Run("DWF_D_44", this.analysis), Is.Empty);
        }

        [Test]
        [Meets("DWF_D_44")]
        public void Verify_that_references_that_never_end_are_not_reported_by_DWF_D_44()
        {
            var first = new NumericReference { Id = "first" };
            var second = new NumericReference { Id = "second", ReferencedValue = first };
            first.ReferencedValue = second;
            this.data.OwnedDataValues.Add(second);
            this.red.DomainValue = first;

            Assert.That(RuleRunner.Run("DWF_D_44", this.analysis), Is.Empty);
        }

        [Test]
        [Breaks("DWF_D_56")]
        public void Verify_that_a_literal_with_another_type_or_none_breaks_DWF_D_56()
        {
            this.red.AbstractType = null;
            this.green.AbstractType = this.integer;

            var results = RuleRunner.Run("DWF_D_56", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.red, this.green }));
                Assert.That(results[0].Message, Is.EqualTo("Enumeration Literal 'red' is a literal of Enumeration 'Colour', but has no type."));
                Assert.That(results[1].Message, Is.EqualTo("Enumeration Literal 'green' is a literal of Enumeration 'Colour', but has the type Numeric Type 'Integer'."));
            });
        }

        [Test]
        [Meets("DWF_D_56")]
        public void Verify_that_a_literal_typed_by_its_enumeration_meets_DWF_D_56()
        {
            Assert.That(RuleRunner.Run("DWF_D_56", this.analysis), Is.Empty);
        }

        [Test]
        [Breaks("DWF_D_57")]
        public void Verify_that_a_literal_among_the_data_values_breaks_DWF_D_57()
        {
            var blue = new EnumerationLiteral { Id = "blue", Name = "blue", AbstractType = this.colour };
            this.colour.OwnedDataValues.Add(blue);

            var flag = new BooleanType { Id = "flag", Name = "Flag" };
            var yes = new LiteralBooleanValue { Id = "yes", Name = "yes", AbstractType = flag, Value = true };
            flag.OwnedDataValues.Add(yes);
            this.data.OwnedDataTypes.Add(flag);

            var results = RuleRunner.Run("DWF_D_57", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EquivalentTo(new IDataValue[] { blue, yes }));
                Assert.That(results.Select(result => result.Message), Does.Contain("Enumeration Literal 'blue' is stored among the data values of Enumeration 'Colour' and not among its literals."));
                Assert.That(results.Select(result => result.Message), Does.Contain("Literal Boolean Value 'yes' is stored among the data values of Boolean Type 'Flag' and not among its literals."));
            });
        }

        [Test]
        [Meets("DWF_D_57")]
        public void Verify_that_literals_among_the_literals_meet_DWF_D_57()
        {
            var flag = new BooleanType { Id = "flag", Name = "Flag" };
            flag.OwnedLiterals.Add(new LiteralBooleanValue { Id = "yes", Name = "yes", AbstractType = flag, Value = true });
            this.data.OwnedDataTypes.Add(flag);
            this.data.OwnedDataValues.Add(new LiteralBooleanValue { Id = "loose", Name = "loose", AbstractType = flag });

            Assert.That(RuleRunner.Run("DWF_D_57", this.analysis), Is.Empty);
        }

        [Test]
        [Meets("DWF_D_33")]
        [Meets("DWF_D_34")]
        [Meets("DWF_D_35")]
        [Meets("DWF_D_36")]
        [Meets("DWF_D_37")]
        public void Verify_that_values_with_a_type_in_a_file_that_is_not_loaded_meet_the_rules_of_their_family()
        {
            var values = new IDataValue[]
            {
                new LiteralStringValue { Id = "text", Name = "text" },
                new ComplexValue { Id = "complex", Name = "complex" },
                new EnumerationReference { Id = "enumerationReference", Name = "colour reference" },
                new LiteralNumericValue { Id = "number", Name = "number" },
                new BinaryExpression { Id = "binary", Name = "binary" },
            };

            foreach (var value in values)
            {
                UnloadedReferences.PointTo(value, nameof(IAbstractTypedElement.AbstractType), nameof(NumericType));
                this.data.OwnedDataValues.Add(value);
            }

            Assert.Multiple(() =>
            {
                Assert.That(RuleRunner.Run("DWF_D_33", this.analysis), Is.Empty);
                Assert.That(RuleRunner.Run("DWF_D_34", this.analysis), Is.Empty);
                Assert.That(RuleRunner.Run("DWF_D_35", this.analysis), Is.Empty);
                Assert.That(RuleRunner.Run("DWF_D_36", this.analysis), Is.Empty);
                Assert.That(RuleRunner.Run("DWF_D_37", this.analysis), Is.Empty);
            });
        }

        [Test]
        [Breaks("DWF_D_44")]
        public void Verify_that_typed_values_with_a_domain_type_in_a_file_that_is_not_loaded_break_DWF_D_44()
        {
            UnloadedReferences.PointTo(this.colour, nameof(IEnumeration.DomainType), nameof(NumericType));
            this.red.DomainValue = new LiteralNumericValue { Id = "one", Value = "1", AbstractType = this.integer };
            this.green.DomainValue = new LiteralNumericValue { Id = "two", Value = "2", AbstractType = this.integer };

            var results = RuleRunner.Run("DWF_D_44", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.colour }));
                Assert.That(results[0].Message, Is.EqualTo("Enumeration 'Colour' has a domain type in a file that is not loaded: each of its literals needs a value, and those values are all without a type."));
            });
        }

        [Test]
        [Breaks("DWF_D_44")]
        public void Verify_that_a_first_value_with_a_type_in_a_file_that_is_not_loaded_breaks_DWF_D_44()
        {
            this.colour.DomainType = this.integer;
            this.red.DomainValue = new LiteralNumericValue { Id = "one", Value = "1" };
            this.green.DomainValue = new LiteralNumericValue { Id = "two", Value = "2" };
            UnloadedReferences.PointTo(this.red.DomainValue, nameof(IAbstractTypedElement.AbstractType), nameof(NumericType));

            Assert.That(RuleRunner.Run("DWF_D_44", this.analysis).Select(result => result.Element), Is.EqualTo(new[] { this.colour }));
        }

        [Test]
        [Breaks("DWF_D_44")]
        public void Verify_that_one_boolean_value_in_a_file_that_is_not_loaded_breaks_DWF_D_44_without_a_domain_type()
        {
            // the literal value counts as a boolean value, so not all literals are without a value
            this.red.DomainValue = new BooleanReference { Id = "reference" };
            UnloadedReferences.PointTo(this.red.DomainValue, nameof(IBooleanReference.ReferencedValue), nameof(LiteralBooleanValue));

            Assert.That(RuleRunner.Run("DWF_D_44", this.analysis).Select(result => result.Element), Is.EqualTo(new[] { this.colour }));
        }

        [Test]
        [Meets("DWF_D_44")]
        public void Verify_that_untyped_values_and_values_in_a_file_that_is_not_loaded_meet_DWF_D_44_with_a_domain_type_that_is_not_loaded()
        {
            UnloadedReferences.PointTo(this.colour, nameof(IEnumeration.DomainType), nameof(NumericType));
            this.red.DomainValue = new LiteralNumericValue { Id = "one", Value = "1" };
            this.green.DomainValue = new LiteralNumericValue { Id = "two", Value = "2" };

            Assert.That(RuleRunner.Run("DWF_D_44", this.analysis), Is.Empty);

            // boolean values in a file that is not loaded are literal values without a type
            this.red.DomainValue = new BooleanReference { Id = "first" };
            this.green.DomainValue = new BooleanReference { Id = "second" };
            UnloadedReferences.PointTo(this.red.DomainValue, nameof(IBooleanReference.ReferencedValue), nameof(LiteralBooleanValue));
            UnloadedReferences.PointTo(this.green.DomainValue, nameof(IBooleanReference.ReferencedValue), nameof(LiteralBooleanValue));

            Assert.That(RuleRunner.Run("DWF_D_44", this.analysis), Is.Empty);
        }
    }
}
