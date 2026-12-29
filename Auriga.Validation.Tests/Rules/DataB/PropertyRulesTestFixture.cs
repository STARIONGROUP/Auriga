// ------------------------------------------------------------------------------------------------
// <copyright file="PropertyRulesTestFixture.cs" company="Starion Group S.A.">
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
    /// Tests the checks of properties and of the elements of exchange items of the second half of the
    /// category <c>design/well-formedness/data</c>. The model of the set-up has a vehicle with a property
    /// <c>speed</c> of the multiplicity 1..1, a car that specializes the vehicle, a numeric type with a type
    /// that specializes it, and an exchange item that is an event with one element of the multiplicity 0..1.
    /// It meets every rule.
    /// </summary>
    [TestFixture]
    public class PropertyRulesTestFixture
    {
        private SystemAnalysis analysis = null!;

        private DataPkg data = null!;

        private Class vehicle = null!;

        private Class car = null!;

        private Property speed = null!;

        private NumericType number = null!;

        private NumericType smallNumber = null!;

        private ExchangeItem exchangeItem = null!;

        private ExchangeItemElement element = null!;

        [SetUp]
        public void SetUp()
        {
            this.number = new NumericType { Id = "number", Name = "Number" };
            this.smallNumber = new NumericType { Id = "smallNumber", Name = "Small number" };
            this.smallNumber.OwnedGeneralizations.Add(new Generalization { Id = "narrowing", Sub = this.smallNumber, Super = this.number });

            this.speed = new Property
            {
                Id = "speed",
                Name = "speed",
                AbstractType = this.smallNumber,
                OwnedMinCard = new LiteralNumericValue { Id = "speedMinimum", Value = "1" },
                OwnedMaxCard = new LiteralNumericValue { Id = "speedMaximum", Value = "1" },
            };

            this.vehicle = new Class { Id = "vehicle", Name = "Vehicle" };
            this.vehicle.OwnedFeatures.Add(this.speed);
            this.car = new Class { Id = "car", Name = "Car" };
            this.car.OwnedGeneralizations.Add(new Generalization { Id = "generalization", Sub = this.car, Super = this.vehicle });

            this.element = new ExchangeItemElement
            {
                Id = "element",
                Name = "position",
                Direction = ParameterDirection.UNSET,
                OwnedMinCard = new LiteralNumericValue { Id = "elementMinimum", Value = "0" },
                OwnedMaxCard = new LiteralNumericValue { Id = "elementMaximum", Value = "1" },
            };

            this.exchangeItem = new ExchangeItem { Id = "exchangeItem", Name = "Moved", ExchangeMechanism = ExchangeMechanism.EVENT };
            this.exchangeItem.OwnedElements.Add(this.element);

            this.data = new DataPkg { Id = "data", Name = "Data" };
            this.data.OwnedDataTypes.Add(this.number);
            this.data.OwnedDataTypes.Add(this.smallNumber);
            this.data.OwnedClasses.Add(this.vehicle);
            this.data.OwnedClasses.Add(this.car);
            this.data.OwnedExchangeItems.Add(this.exchangeItem);

            this.analysis = new SystemAnalysis { Id = "analysis", Name = "System Analysis", OwnedDataPkg = this.data };
        }

        [Test]
        [Breaks("DWF_D_43")]
        public void Verify_that_a_direction_on_an_element_of_an_event_breaks_DWF_D_43()
        {
            this.element.Direction = ParameterDirection.OUT;

            var results = RuleRunner.Run("DWF_D_43", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.element }));
                Assert.That(results[0].Message, Is.EqualTo("Exchange Item Element 'position' has a direction, which is meant for an operation only: Exchange Item 'Moved' has the exchange mechanism EVENT."));
            });

            // a direction that is not stored is the direction in
            this.element.Direction = null;

            Assert.That(RuleRunner.Run("DWF_D_43", this.analysis).Select(result => result.Element), Is.EqualTo(new[] { this.element }));
        }

        [Test]
        [Breaks("DWF_D_43")]
        public void Verify_that_an_element_of_an_operation_without_a_direction_breaks_DWF_D_43()
        {
            this.exchangeItem.ExchangeMechanism = ExchangeMechanism.OPERATION;

            var results = RuleRunner.Run("DWF_D_43", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.element }));
                Assert.That(results[0].Message, Is.EqualTo("Exchange Item Element 'position' has no direction, which it needs because Exchange Item 'Moved' is an operation."));
            });
        }

        [Test]
        [Meets("DWF_D_43")]
        public void Verify_that_a_direction_on_an_operation_only_meets_DWF_D_43()
        {
            Assert.That(RuleRunner.Run("DWF_D_43", this.analysis), Is.Empty);

            this.exchangeItem.ExchangeMechanism = ExchangeMechanism.OPERATION;
            this.element.Direction = ParameterDirection.INOUT;

            Assert.That(RuleRunner.Run("DWF_D_43", this.analysis), Is.Empty);
        }

        [Test]
        [Breaks("DWF_D_49")]
        public void Verify_that_a_key_part_with_another_maximum_than_one_breaks_DWF_D_49()
        {
            this.speed.IsPartOfKey = true;
            this.speed.OwnedMaxCard = new LiteralNumericValue { Id = "many", Value = "*" };

            var results = RuleRunner.Run("DWF_D_49", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.speed }));
                Assert.That(results[0].Message, Is.EqualTo("Property 'speed' of Class 'Vehicle' is part of the key and needs the maximum multiplicity 1."));
            });

            this.speed.OwnedMaxCard = null;

            Assert.That(RuleRunner.Run("DWF_D_49", this.analysis).Select(result => result.Element), Is.EqualTo(new[] { this.speed }));
        }

        [Test]
        [Meets("DWF_D_49")]
        public void Verify_that_a_key_part_with_the_maximum_one_and_a_property_outside_the_key_meet_DWF_D_49()
        {
            this.speed.IsPartOfKey = true;
            this.car.OwnedFeatures.Add(new Property { Id = "doors", Name = "doors", OwnedMaxCard = new LiteralNumericValue { Id = "many", Value = "*" } });

            Assert.That(RuleRunner.Run("DWF_D_49", this.analysis), Is.Empty);
        }

        [Test]
        [Breaks("DWF_D_50")]
        public void Verify_that_a_maximum_that_is_no_natural_number_breaks_DWF_D_50()
        {
            this.speed.OwnedMaxCard = new LiteralNumericValue { Id = "many", Value = "*" };
            this.element.OwnedMaxCard = new LiteralNumericValue { Id = "zero", Value = "0" };

            var results = RuleRunner.Run("DWF_D_50", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EquivalentTo(new object[] { this.speed, this.element }));
                Assert.That(results.Select(result => result.Message), Does.Contain("The maximum multiplicity of Property 'speed' of Class 'Vehicle' is not a whole number above zero."));
            });

            // no maximum, and a maximum with a type that is not an integer
            this.speed.OwnedMaxCard = null;
            this.element.OwnedMaxCard = new LiteralNumericValue { Id = "real", Value = "2", AbstractType = new NumericType { Id = "float", Kind = NumericTypeKind.FLOAT } };

            Assert.That(RuleRunner.Run("DWF_D_50", this.analysis).Select(result => result.Element), Is.EquivalentTo(new object[] { this.speed, this.element }));
        }

        [Test]
        [Meets("DWF_D_50")]
        public void Verify_that_natural_maxima_an_abstract_property_and_a_property_elsewhere_meet_DWF_D_50()
        {
            Assert.That(RuleRunner.Run("DWF_D_50", this.analysis), Is.Empty);

            this.speed.OwnedMaxCard = new LiteralNumericValue { Id = "typed", Value = "+7", AbstractType = this.number };
            this.car.OwnedFeatures.Add(new Property { Id = "abstract", Name = "abstract", IsAbstract = true });

            var collection = new Collection { Id = "collection", Name = "Collection" };
            collection.OwnedFeatures.Add(new Property { Id = "loose", Name = "loose" });
            this.data.OwnedCollections.Add(collection);

            Assert.That(RuleRunner.Run("DWF_D_50", this.analysis), Is.Empty);
        }

        [Test]
        [Breaks("DWF_D_51")]
        public void Verify_that_a_minimum_that_is_no_natural_number_or_zero_breaks_DWF_D_51()
        {
            this.speed.OwnedMinCard = new LiteralNumericValue { Id = "negative", Value = "-1" };
            this.element.OwnedMinCard = null;

            var results = RuleRunner.Run("DWF_D_51", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EquivalentTo(new object[] { this.speed, this.element }));
                Assert.That(results.Select(result => result.Message), Does.Contain("The minimum multiplicity of Exchange Item Element 'position' of Exchange Item 'Moved' is not zero or a whole number above it."));
            });

            // a reference to a property is not a number
            this.speed.OwnedMinCard = new NumericReference { Id = "reference", ReferencedProperty = this.speed };
            this.element.OwnedMinCard = new LiteralNumericValue { Id = "word", Value = "one" };

            Assert.That(RuleRunner.Run("DWF_D_51", this.analysis).Select(result => result.Element), Is.EquivalentTo(new object[] { this.speed, this.element }));
        }

        [Test]
        [Meets("DWF_D_51")]
        public void Verify_that_minima_of_zero_or_more_and_an_abstract_property_meet_DWF_D_51()
        {
            Assert.That(RuleRunner.Run("DWF_D_51", this.analysis), Is.Empty);

            this.speed.OwnedMinCard = new NumericReference { Id = "reference", ReferencedValue = new LiteralNumericValue { Id = "three", Value = "3" } };
            this.car.OwnedFeatures.Add(new Property { Id = "abstract", Name = "abstract", IsAbstract = true });

            Assert.That(RuleRunner.Run("DWF_D_51", this.analysis), Is.Empty);
        }

        [Test]
        [Breaks("DWF_D_52")]
        public void Verify_that_a_default_or_null_value_of_another_type_breaks_DWF_D_52()
        {
            var word = new StringType { Id = "word", Name = "Word" };
            this.data.OwnedDataTypes.Add(word);
            this.speed.OwnedDefaultValue = new LiteralStringValue { Id = "default", AbstractType = word };
            this.speed.OwnedNullValue = new LiteralStringValue { Id = "null", AbstractType = word };

            var results = RuleRunner.Run("DWF_D_52", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.speed, this.speed }));
                Assert.That(results[0].Message, Is.EqualTo("The default value of Property 'speed' of Class 'Vehicle' has a type that is neither the type of the property nor one that it specializes."));
                Assert.That(results[1].Message, Does.StartWith("The null value of Property 'speed'"));
            });

            // a value with a type while the property has none
            this.speed.AbstractType = null;
            this.speed.OwnedNullValue = null;

            Assert.That(RuleRunner.Run("DWF_D_52", this.analysis).Select(result => result.Element), Is.EqualTo(new[] { this.speed }));
        }

        [Test]
        [Meets("DWF_D_52")]
        public void Verify_that_values_without_a_type_of_the_type_or_of_a_super_type_meet_DWF_D_52()
        {
            Assert.That(RuleRunner.Run("DWF_D_52", this.analysis), Is.Empty);

            this.speed.OwnedDefaultValue = new LiteralNumericValue { Id = "default", AbstractType = this.number };
            this.speed.OwnedNullValue = new LiteralNumericValue { Id = "null" };

            Assert.That(RuleRunner.Run("DWF_D_52", this.analysis), Is.Empty);

            this.speed.OwnedNullValue = new LiteralNumericValue { Id = "null", AbstractType = this.smallNumber };

            Assert.That(RuleRunner.Run("DWF_D_52", this.analysis), Is.Empty);
        }

        [Test]
        [Breaks("DWF_D_53")]
        public void Verify_that_a_property_with_the_name_of_an_inherited_one_breaks_DWF_D_53()
        {
            var again = new Property { Id = "again", Name = "speed" };
            this.car.OwnedFeatures.Add(again);

            var results = RuleRunner.Run("DWF_D_53", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { again }));
                Assert.That(results[0].Message, Is.EqualTo("Property 'speed' of Class 'Car' has the name of a property of Class 'Vehicle', which the class specializes."));
            });
        }

        [Test]
        [Meets("DWF_D_53")]
        [Meets("DWF_D_54")]
        public void Verify_that_a_property_with_another_name_meets_DWF_D_53_and_DWF_D_54_and_an_unnamed_inherited_one_is_passed_over()
        {
            this.car.OwnedFeatures.Add(new Property { Id = "doors", Name = "doors" });

            Assert.Multiple(() =>
            {
                Assert.That(RuleRunner.Run("DWF_D_53", this.analysis), Is.Empty);
                Assert.That(RuleRunner.Run("DWF_D_54", this.analysis), Is.Empty);
            });

            // Capella fails on an inherited property without a name that comes before the one with the same
            // name; it is passed over here, and the one with the same name is still found
            var again = new Property { Id = "again", Name = "speed" };
            this.car.OwnedFeatures.Add(again);
            this.vehicle.OwnedFeatures.Insert(0, new Property { Id = "unnamed" });

            Assert.Multiple(() =>
            {
                Assert.That(RuleRunner.Run("DWF_D_53", this.analysis).Select(result => result.Element), Is.EqualTo(new[] { again }));
                Assert.That(RuleRunner.Run("DWF_D_54", this.analysis).Select(result => result.Element), Is.EqualTo(new[] { again }), "it has no type, the inherited one has");
            });
        }

        [Test]
        [Breaks("DWF_D_54")]
        public void Verify_that_an_overriding_property_with_a_wider_type_breaks_DWF_D_54()
        {
            var again = new Property { Id = "again", Name = "speed", AbstractType = this.number };
            this.car.OwnedFeatures.Add(again);

            var results = RuleRunner.Run("DWF_D_54", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { again }));
                Assert.That(results[0].Message, Is.EqualTo("Property 'speed' of Class 'Car' has the name of a property of Class 'Vehicle', which the class specializes, but its type is neither the type of that property nor one that specializes it."));
            });
        }

        [Test]
        [Meets("DWF_D_54")]
        public void Verify_that_an_overriding_property_with_the_same_or_a_narrower_type_meets_DWF_D_54()
        {
            this.speed.AbstractType = this.number;
            var again = new Property { Id = "again", Name = "speed", AbstractType = this.smallNumber };
            this.car.OwnedFeatures.Add(again);

            Assert.That(RuleRunner.Run("DWF_D_54", this.analysis), Is.Empty);

            again.AbstractType = this.number;

            Assert.That(RuleRunner.Run("DWF_D_54", this.analysis), Is.Empty);
        }

        [Test]
        [Breaks("DWF_D_49")]
        [Breaks("DWF_D_50")]
        [Breaks("DWF_D_51")]
        public void Verify_that_a_bound_that_refers_to_a_property_in_a_file_that_is_not_loaded_breaks_DWF_D_49_DWF_D_50_and_DWF_D_51()
        {
            // Capella reads the name of the property, which it does not have, and not the value next to it
            var one = new LiteralNumericValue { Id = "one", Name = "one", Value = "1" };
            this.data.OwnedDataValues.Add(one);
            this.speed.IsPartOfKey = true;
            this.speed.OwnedMaxCard = new NumericReference { Id = "maximum", ReferencedValue = one };
            this.speed.OwnedMinCard = new NumericReference { Id = "minimum", ReferencedValue = one };

            Assert.Multiple(() =>
            {
                Assert.That(RuleRunner.Run("DWF_D_49", this.analysis), Is.Empty);
                Assert.That(RuleRunner.Run("DWF_D_50", this.analysis), Is.Empty);
                Assert.That(RuleRunner.Run("DWF_D_51", this.analysis), Is.Empty);
            });

            UnloadedReferences.PointTo(this.speed.OwnedMaxCard, nameof(INumericReference.ReferencedProperty), null);
            UnloadedReferences.PointTo(this.speed.OwnedMinCard, nameof(INumericReference.ReferencedProperty), null);

            Assert.Multiple(() =>
            {
                Assert.That(RuleRunner.Run("DWF_D_49", this.analysis).Select(result => result.Element), Is.EqualTo(new[] { this.speed }));
                Assert.That(RuleRunner.Run("DWF_D_50", this.analysis).Select(result => result.Element), Is.EqualTo(new[] { this.speed }));
                Assert.That(RuleRunner.Run("DWF_D_51", this.analysis).Select(result => result.Element), Is.EqualTo(new[] { this.speed }));
            });
        }

        [Test]
        [Breaks("DWF_D_52")]
        public void Verify_that_a_default_value_with_a_type_in_a_file_that_is_not_loaded_breaks_DWF_D_52()
        {
            this.speed.OwnedDefaultValue = new LiteralNumericValue { Id = "default" };
            UnloadedReferences.PointTo(this.speed.OwnedDefaultValue, nameof(IAbstractTypedElement.AbstractType), nameof(NumericType));

            var results = RuleRunner.Run("DWF_D_52", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.speed }));
                Assert.That(results[0].Message, Does.StartWith("The default value of Property 'speed'"));
            });
        }

        [Test]
        [Breaks("DWF_D_54")]
        public void Verify_that_an_overriding_property_with_a_type_in_a_file_that_is_not_loaded_breaks_DWF_D_54()
        {
            // the inherited property has no type; a type that is not loaded is not the same as no type
            this.speed.AbstractType = null;
            var again = new Property { Id = "again", Name = "speed" };
            this.car.OwnedFeatures.Add(again);

            Assert.That(RuleRunner.Run("DWF_D_54", this.analysis), Is.Empty);

            UnloadedReferences.PointTo(again, nameof(IAbstractTypedElement.AbstractType), nameof(NumericType));

            Assert.That(RuleRunner.Run("DWF_D_54", this.analysis).Select(result => result.Element), Is.EqualTo(new[] { again }));

            // nor is it the same as the type of the inherited property, even when that is not loaded either
            UnloadedReferences.PointTo(this.speed, nameof(IAbstractTypedElement.AbstractType), nameof(NumericType));

            Assert.That(RuleRunner.Run("DWF_D_54", this.analysis).Select(result => result.Element), Is.EqualTo(new[] { again }));
        }
    }
}
