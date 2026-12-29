// ------------------------------------------------------------------------------------------------
// <copyright file="DataValueRulesTestFixture.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Tests.Rules.DataA
{
    using System.Linq;

    using Auriga.Model.Ctx;
    using Auriga.Model.Information;
    using Auriga.Model.Information.Datatype;
    using Auriga.Model.Information.Datavalue;

    using NUnit.Framework;

    /// <summary>
    /// Tests the checks of data types and data values of the category <c>design/well-formedness/data</c>.
    /// The model of the set-up has an empty package of data.
    /// </summary>
    [TestFixture]
    public class DataValueRulesTestFixture
    {
        private static readonly string[] MessagesOfValues =
        {
            "Literal String Value 'empty' has no value.",
            "The value 'ABCD' of Literal String Value 'long' does not match the pattern '[A-Z]{3}' of String Type 'Code'.",
            "The value 'anything' of Literal String Value 'any' cannot be checked, because String Type 'Free' has no pattern.",
            "The value '0.5' of Literal Numeric Value 'half' is not an integer, as Numeric Type 'Integer' asks for.",
            "The value 'abc' of Literal Numeric Value 'word' is not a floating-point number, as Numeric Type 'Real' asks for.",
            "The value '5' of Literal Numeric Value 'digit' does not match the pattern '[0-9' of Numeric Type 'Broken'.",
            "The value '1.5' of Literal Numeric Value 'untyped' is not an integer, as is expected of a value without a data type.",
        };

        private SystemAnalysis analysis = null!;

        private DataPkg data = null!;

        [SetUp]
        public void SetUp()
        {
            this.data = new DataPkg { Id = "data", Name = "Data" };
            this.analysis = new SystemAnalysis { Id = "analysis", Name = "System Analysis", OwnedDataPkg = this.data };
        }

        [Test]
        [Breaks("DWF_D_21")]
        public void Verify_that_a_pattern_that_is_no_regular_expression_breaks_DWF_D_21()
        {
            var type = new StringType { Id = "type", Name = "Code", Pattern = "[A-Z" };
            this.data.OwnedDataTypes.Add(type);

            var results = RuleRunner.Run("DWF_D_21", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { type }));
                Assert.That(results[0].Message, Is.EqualTo("The pattern '[A-Z' of String Type 'Code' is not a regular expression."));
            });
        }

        [Test]
        [Breaks("DWF_D_21")]
        public void Verify_that_a_pattern_with_a_parenthesis_too_many_breaks_DWF_D_21()
        {
            var type = new StringType { Id = "type", Name = "Code", Pattern = "a)|(b" };
            this.data.OwnedDataTypes.Add(type);

            Assert.That(RuleRunner.Run("DWF_D_21", this.analysis).Select(result => result.Element), Is.EqualTo(new[] { type }));
        }

        [Test]
        [Meets("DWF_D_21")]
        public void Verify_that_a_regular_expression_and_no_pattern_meet_DWF_D_21()
        {
            this.data.OwnedDataTypes.Add(new StringType { Id = "type", Name = "Code", Pattern = "[A-Z]{3}" });
            this.data.OwnedDataTypes.Add(new StringType { Id = "free", Name = "Free" });

            Assert.That(RuleRunner.Run("DWF_D_21", this.analysis), Is.Empty);
        }

        [Test]
        [Breaks("DWF_D_22")]
        public void Verify_that_two_boolean_literals_with_the_same_value_break_DWF_D_22()
        {
            var type = this.AddBooleanType(true, true);

            var results = RuleRunner.Run("DWF_D_22", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { type }));
                Assert.That(results[0].Message, Is.EqualTo("The two literals of Boolean Type 'Switch' have the same value."));
            });
        }

        [Test]
        [Meets("DWF_D_22")]
        public void Verify_that_two_boolean_literals_with_different_values_and_three_literals_meet_DWF_D_22()
        {
            this.AddBooleanType(true, false);
            this.AddBooleanType(true, true, true);

            Assert.That(RuleRunner.Run("DWF_D_22", this.analysis), Is.Empty);
        }

        [Test]
        [Breaks("DWF_D_23")]
        public void Verify_that_a_value_with_another_unit_than_its_physical_quantity_breaks_DWF_D_23()
        {
            var metre = new Unit { Id = "metre", Name = "m" };
            var second = new Unit { Id = "second", Name = "s" };
            this.data.OwnedUnits.Add(metre);
            this.data.OwnedUnits.Add(second);

            var length = new PhysicalQuantity { Id = "length", Name = "Length", Unit = metre };
            var bare = new PhysicalQuantity { Id = "bare", Name = "Bare" };
            this.data.OwnedDataTypes.Add(length);
            this.data.OwnedDataTypes.Add(bare);

            var wrong = new LiteralNumericValue { Id = "wrong", Name = "wrong", Unit = second, AbstractType = length };
            var unexpected = new LiteralNumericValue { Id = "unexpected", Name = "unexpected", Unit = second, AbstractType = bare };
            this.data.OwnedDataValues.Add(wrong);
            this.data.OwnedDataValues.Add(unexpected);

            var results = RuleRunner.Run("DWF_D_23", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { wrong, unexpected }));
                Assert.That(results[0].Message, Is.EqualTo("Literal Numeric Value 'wrong' has Unit 's', which is not the unit of its type Physical Quantity 'Length', which has Unit 'm'."));
                Assert.That(results[1].Message, Does.EndWith("which has no unit."));
            });
        }

        [Test]
        [Meets("DWF_D_23")]
        public void Verify_that_a_value_with_the_unit_of_its_physical_quantity_or_without_a_unit_meets_DWF_D_23()
        {
            var metre = new Unit { Id = "metre", Name = "m" };
            this.data.OwnedUnits.Add(metre);

            var length = new PhysicalQuantity { Id = "length", Name = "Length", Unit = metre };
            var number = new NumericType { Id = "number", Name = "Number" };
            this.data.OwnedDataTypes.Add(length);
            this.data.OwnedDataTypes.Add(number);

            this.data.OwnedDataValues.Add(new LiteralNumericValue { Id = "right", Name = "right", Unit = metre, AbstractType = length });
            this.data.OwnedDataValues.Add(new LiteralNumericValue { Id = "none", Name = "none", AbstractType = length });
            this.data.OwnedDataValues.Add(new LiteralNumericValue { Id = "plain", Name = "plain", Unit = metre, AbstractType = number });

            Assert.That(RuleRunner.Run("DWF_D_23", this.analysis), Is.Empty);
        }

        [Test]
        [Breaks("DWF_D_24")]
        public void Verify_that_values_that_do_not_match_their_type_break_DWF_D_24()
        {
            var code = new StringType { Id = "code", Name = "Code", Pattern = "[A-Z]{3}" };
            var free = new StringType { Id = "free", Name = "Free" };
            var integer = new NumericType { Id = "integer", Name = "Integer" };
            var real = new NumericType { Id = "real", Name = "Real", Kind = NumericTypeKind.FLOAT };
            var broken = new NumericType { Id = "broken", Name = "Broken", Pattern = "[0-9" };

            foreach (var type in new IDataType[] { code, free, integer, real, broken })
            {
                this.data.OwnedDataTypes.Add(type);
            }

            this.data.OwnedDataValues.Add(new LiteralStringValue { Id = "v0", Name = "empty", Value = " ", AbstractType = code });
            this.data.OwnedDataValues.Add(new LiteralStringValue { Id = "v1", Name = "long", Value = "ABCD", AbstractType = code });
            this.data.OwnedDataValues.Add(new LiteralStringValue { Id = "v2", Name = "any", Value = "anything", AbstractType = free });
            this.data.OwnedDataValues.Add(new LiteralNumericValue { Id = "v3", Name = "half", Value = "0.5", AbstractType = integer });
            this.data.OwnedDataValues.Add(new LiteralNumericValue { Id = "v4", Name = "word", Value = "abc", AbstractType = real });
            this.data.OwnedDataValues.Add(new LiteralNumericValue { Id = "v5", Name = "digit", Value = "5", AbstractType = broken });
            this.data.OwnedDataValues.Add(new LiteralNumericValue { Id = "v6", Name = "untyped", Value = "1.5" });

            var results = RuleRunner.Run("DWF_D_24", this.analysis);

            Assert.That(results.Select(result => result.Message), Is.EqualTo(MessagesOfValues));
        }

        [Test]
        [Meets("DWF_D_24")]
        public void Verify_that_values_that_match_their_type_meet_DWF_D_24()
        {
            var code = new StringType { Id = "code", Name = "Code", Pattern = "[A-Z]{3}|x" };
            var integer = new NumericType { Id = "integer", Name = "Integer" };
            var real = new NumericType { Id = "real", Name = "Real", Kind = NumericTypeKind.FLOAT };

            foreach (var type in new IDataType[] { code, integer, real })
            {
                this.data.OwnedDataTypes.Add(type);
            }

            this.data.OwnedDataValues.Add(new LiteralStringValue { Id = "v1", Name = "code", Value = "ABC", AbstractType = code });
            this.data.OwnedDataValues.Add(new LiteralNumericValue { Id = "v2", Name = "whole", Value = "-12", AbstractType = integer });
            this.data.OwnedDataValues.Add(new LiteralNumericValue { Id = "v3", Name = "half", Value = "0.5", AbstractType = real });
            this.data.OwnedDataValues.Add(new LiteralNumericValue { Id = "v4", Name = "suffix", Value = "1.5f", AbstractType = real });
            this.data.OwnedDataValues.Add(new LiteralNumericValue { Id = "v5", Name = "untyped", Value = "+7" });
            this.data.OwnedDataValues.Add(new LiteralBooleanValue { Id = "v6", Name = "other" });

            Assert.That(RuleRunner.Run("DWF_D_24", this.analysis), Is.Empty);
        }

        [Test]
        [Breaks("DWF_D_26")]
        public void Verify_that_a_boolean_literal_that_does_not_have_its_owner_as_type_breaks_DWF_D_26()
        {
            var type = this.AddBooleanType(true, false);
            var other = this.AddBooleanType();

            type.OwnedLiterals[0].AbstractType = null;
            type.OwnedLiterals[1].AbstractType = other;

            var results = RuleRunner.Run("DWF_D_26", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(type.OwnedLiterals));
                Assert.That(results[0].Message, Is.EqualTo("Literal Boolean Value 'literal 0' is a literal of Boolean Type 'Switch', but does not have it as its type."));
            });
        }

        [Test]
        [Meets("DWF_D_26")]
        public void Verify_that_a_boolean_literal_with_its_owner_as_type_and_one_outside_a_boolean_type_meet_DWF_D_26()
        {
            this.AddBooleanType(true, false);
            this.data.OwnedDataValues.Add(new LiteralBooleanValue { Id = "loose", Name = "loose" });

            Assert.That(RuleRunner.Run("DWF_D_26", this.analysis), Is.Empty);
        }

        [Test]
        [Breaks("DWF_D_28")]
        public void Verify_that_a_reference_to_a_value_without_a_name_breaks_DWF_D_28()
        {
            var nameless = new LiteralNumericValue { Id = "nameless", Value = "1" };
            var flag = new LiteralBooleanValue { Id = "flag", Name = string.Empty };
            var numeric = new NumericReference { Id = "numeric", Name = "numeric", ReferencedValue = nameless };
            var boolean = new BooleanReference { Id = "boolean", Name = "boolean", ReferencedValue = flag };

            foreach (var value in new IDataValue[] { nameless, flag, numeric, boolean })
            {
                this.data.OwnedDataValues.Add(value);
            }

            var results = RuleRunner.Run("DWF_D_28", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new IDataValue[] { numeric, boolean }));
                Assert.That(results[0].Message, Is.EqualTo("Numeric Reference 'numeric' refers to a value without a name."));
            });
        }

        [Test]
        [Meets("DWF_D_28")]
        public void Verify_that_a_reference_to_a_value_with_a_name_or_to_nothing_meets_DWF_D_28()
        {
            var named = new LiteralStringValue { Id = "named", Name = "named" };
            this.data.OwnedDataValues.Add(named);
            this.data.OwnedDataValues.Add(new StringReference { Id = "reference", Name = "reference", ReferencedValue = named });
            this.data.OwnedDataValues.Add(new EnumerationReference { Id = "dangling", Name = "dangling" });

            Assert.That(RuleRunner.Run("DWF_D_28", this.analysis), Is.Empty);
        }

        [Test]
        [Breaks("DWF_D_30")]
        public void Verify_that_a_boolean_value_without_a_type_breaks_DWF_D_30()
        {
            var literal = new LiteralBooleanValue { Id = "literal", Name = "literal" };
            var reference = new BooleanReference { Id = "reference", Name = "reference" };
            this.data.OwnedDataValues.Add(literal);
            this.data.OwnedDataValues.Add(reference);

            var results = RuleRunner.Run("DWF_D_30", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new IDataValue[] { literal, reference }));
                Assert.That(results[0].Message, Is.EqualTo("Literal Boolean Value 'literal' has no type."));
            });
        }

        [Test]
        [Meets("DWF_D_30")]
        public void Verify_that_a_boolean_value_with_a_type_and_an_expression_without_one_meet_DWF_D_30()
        {
            this.AddBooleanType(true, false);
            this.data.OwnedDataValues.Add(new BinaryExpression { Id = "expression", Name = "expression" });

            Assert.That(RuleRunner.Run("DWF_D_30", this.analysis), Is.Empty);
        }

        [Test]
        [Breaks("DWF_D_32")]
        public void Verify_that_a_collection_value_without_a_type_breaks_DWF_D_32()
        {
            var value = new CollectionValue { Id = "value", Name = "list" };
            var reference = new CollectionValueReference { Id = "reference", Name = "reference" };
            this.data.OwnedDataValues.Add(value);
            this.data.OwnedDataValues.Add(reference);

            var results = RuleRunner.Run("DWF_D_32", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new IDataValue[] { value, reference }));
                Assert.That(results[0].Message, Is.EqualTo("Collection Value 'list' has no type."));
            });
        }

        [Test]
        [Meets("DWF_D_32")]
        public void Verify_that_a_collection_value_with_a_type_meets_DWF_D_32()
        {
            var collection = new Collection { Id = "collection", Name = "Numbers" };
            this.data.OwnedCollections.Add(collection);
            this.data.OwnedDataValues.Add(new CollectionValue { Id = "value", Name = "list", AbstractType = collection });

            Assert.That(RuleRunner.Run("DWF_D_32", this.analysis), Is.Empty);
        }

        /// <summary>
        /// Adds a boolean type with literals that have it as their type.
        /// </summary>
        private BooleanType AddBooleanType(params bool[] values)
        {
            var type = new BooleanType { Id = "switch" + this.data.OwnedDataTypes.Count, Name = "Switch" };

            foreach (var value in values)
            {
                type.OwnedLiterals.Add(new LiteralBooleanValue { Id = $"{type.Id} literal {type.OwnedLiterals.Count}", Name = $"literal {type.OwnedLiterals.Count}", Value = value, AbstractType = type });
            }

            this.data.OwnedDataTypes.Add(type);

            return type;
        }
    }
}
