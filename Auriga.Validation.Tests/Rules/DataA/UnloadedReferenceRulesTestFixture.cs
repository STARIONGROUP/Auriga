// ------------------------------------------------------------------------------------------------
// <copyright file="UnloadedReferenceRulesTestFixture.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Tests.Rules.DataA
{
    using System.Collections.Generic;
    using System.Linq;

    using Auriga.Core;
    using Auriga.Model.Capellacore;
    using Auriga.Model.Ctx;
    using Auriga.Model.Information;
    using Auriga.Model.Information.Datatype;
    using Auriga.Model.Information.Datavalue;

    using NUnit.Framework;

    /// <summary>
    /// Tests what the checks of the category <c>design/well-formedness/data</c> do with a reference to an
    /// element of a file that is not loaded. Capella keeps an empty element of the class that the model
    /// names for such a reference, and its rules see that element. The model of the set-up has a package of
    /// data with a class, a numeric type with one value, and a union whose discriminant and only other
    /// property have that type.
    /// </summary>
    [TestFixture]
    public class UnloadedReferenceRulesTestFixture
    {
        private SystemAnalysis analysis = null!;

        private DataPkg data = null!;

        private Class car = null!;

        private NumericType kind = null!;

        private LiteralNumericValue one = null!;

        private Union union = null!;

        private UnionProperty selector = null!;

        private UnionProperty circle = null!;

        [SetUp]
        public void SetUp()
        {
            this.car = new Class { Id = "car", Name = "Car" };

            this.kind = new NumericType { Id = "kind", Name = "Kind" };
            this.one = new LiteralNumericValue { Id = "one", Name = "one", Value = "1", AbstractType = this.kind };
            this.kind.OwnedDataValues.Add(this.one);

            this.selector = new UnionProperty { Id = "selector", Name = "selector", AbstractType = this.kind };
            this.circle = new UnionProperty { Id = "circle", Name = "circle", AbstractType = this.kind };
            this.circle.Qualifier.Add(this.one);

            this.union = new Union { Id = "union", Name = "Shape", Discriminant = this.selector };
            this.union.OwnedFeatures.Add(this.selector);
            this.union.OwnedFeatures.Add(this.circle);

            this.data = new DataPkg { Id = "data", Name = "Data" };
            this.data.OwnedClasses.Add(this.car);
            this.data.OwnedClasses.Add(this.union);
            this.data.OwnedDataTypes.Add(this.kind);

            this.analysis = new SystemAnalysis { Id = "analysis", Name = "System Analysis", OwnedDataPkg = this.data };
        }

        [Test]
        [Breaks("DWF_D_01")]
        public void Verify_that_a_property_without_qualifier_of_a_union_with_an_unloaded_discriminant_breaks_DWF_D_01()
        {
            this.union.Discriminant = null;
            PointToUnloaded(this.union, nameof(IUnion.Discriminant), "UnionProperty");
            this.circle.Qualifier.Clear();

            Assert.That(RuleRunner.Run("DWF_D_01", this.analysis).Select(result => result.RelatedElements[0]), Is.EqualTo(new[] { this.selector, this.circle }));
        }

        [Test]
        [Meets("DWF_D_01")]
        public void Verify_that_a_property_with_only_an_unloaded_qualifier_meets_DWF_D_01()
        {
            this.circle.Qualifier.Clear();
            AddUnloaded(this.circle, nameof(IUnionProperty.Qualifier), "LiteralNumericValue");

            Assert.That(RuleRunner.Run("DWF_D_01", this.analysis), Is.Empty);
        }

        [Test]
        [Breaks("DWF_D_03")]
        public void Verify_that_a_discriminant_with_an_unloaded_qualifier_breaks_DWF_D_03()
        {
            AddUnloaded(this.selector, nameof(IUnionProperty.Qualifier), "LiteralNumericValue");

            Assert.That(RuleRunner.Run("DWF_D_03", this.analysis).Select(result => result.Element), Is.EqualTo(new[] { this.union }));
        }

        [Test]
        [Meets("DWF_D_08")]
        public void Verify_that_a_union_with_an_unloaded_discriminant_meets_DWF_D_08()
        {
            this.union.Discriminant = null;
            PointToUnloaded(this.union, nameof(IUnion.Discriminant), "UnionProperty");

            Assert.That(RuleRunner.Run("DWF_D_08", this.analysis), Is.Empty);
        }

        [Test]
        [Breaks("DWF_D_08")]
        public void Verify_that_a_discriminant_that_is_missing_in_the_same_file_breaks_DWF_D_08()
        {
            this.union.Discriminant = null;
            this.union.SingleValueReferencePropertyIdentifiers[nameof(IUnion.Discriminant)] = "#missing";

            Assert.That(RuleRunner.Run("DWF_D_08", this.analysis).Select(result => result.Element), Is.EqualTo(new[] { this.union }));
        }

        [Test]
        [Breaks("DWF_D_13")]
        public void Verify_that_an_unloaded_qualifier_of_another_nature_breaks_DWF_D_13()
        {
            AddUnloaded(this.circle, nameof(IUnionProperty.Qualifier), "LiteralStringValue");

            var results = RuleRunner.Run("DWF_D_13", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.circle }));
                Assert.That(results[0].Message, Is.EqualTo("A LiteralStringValue in a file that is not loaded, a qualifier of Union Property 'circle', does not fit the type of the discriminant, Numeric Type 'Kind'."));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new[] { this.kind }));
            });
        }

        [Test]
        [Breaks("DWF_D_13")]
        public void Verify_that_a_qualifier_with_an_unloaded_type_of_another_class_breaks_DWF_D_13()
        {
            this.one.AbstractType = null;
            PointToUnloaded(this.one, "AbstractType", "StringType");

            Assert.That(RuleRunner.Run("DWF_D_13", this.analysis).Select(result => result.RelatedElements[0]), Is.EqualTo(new[] { this.one }));
        }

        [Test]
        [Breaks("DWF_D_13")]
        public void Verify_that_a_qualifier_of_another_class_than_an_unloaded_type_of_the_discriminant_breaks_DWF_D_13()
        {
            this.selector.AbstractType = null;
            PointToUnloaded(this.selector, "AbstractType", "StringType");

            var results = RuleRunner.Run("DWF_D_13", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.circle }));
                Assert.That(results[0].Message, Does.EndWith("does not fit the type of the discriminant, a StringType in a file that is not loaded."));
            });
        }

        [Test]
        [Meets("DWF_D_13")]
        public void Verify_that_unloaded_qualifiers_and_types_of_the_right_class_meet_DWF_D_13()
        {
            AddUnloaded(this.circle, nameof(IUnionProperty.Qualifier), "LiteralNumericValue");

            Assert.That(RuleRunner.Run("DWF_D_13", this.analysis), Is.Empty);

            this.selector.AbstractType = null;
            PointToUnloaded(this.selector, "AbstractType", "NumericType");

            Assert.That(RuleRunner.Run("DWF_D_13", this.analysis), Is.Empty);

            this.one.AbstractType = null;
            PointToUnloaded(this.one, "AbstractType", "NumericType");

            Assert.That(RuleRunner.Run("DWF_D_13", this.analysis), Is.Empty);
        }

        [Test]
        [Breaks("DWF_D_04")]
        public void Verify_that_a_composition_with_an_unloaded_end_breaks_DWF_D_04()
        {
            var association = this.AddAssociation(AggregationKind.COMPOSITION);
            AddUnloaded(association, nameof(IAssociation.NavigableMembers), "Property");

            var results = RuleRunner.Run("DWF_D_04", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { association }));
                Assert.That(results[0].Message, Is.EqualTo("Association 'link' is a composition, but an end of it that is in a file that is not loaded has the multiplicity {,} and not {0,1} or {1,1}."));
            });
        }

        [Test]
        [Meets("DWF_D_04")]
        public void Verify_that_a_multiplicity_that_refers_to_an_unloaded_property_or_reference_meets_DWF_D_04()
        {
            var association = this.AddAssociation(AggregationKind.COMPOSITION);
            var whole = new Property { Id = "whole", Name = "whole", AggregationKind = AggregationKind.ASSOCIATION, OwnedMinCard = new LiteralNumericValue { Id = "min", Value = "1" } };
            association.OwnedMembers.Add(whole);

            var toProperty = new NumericReference { Id = "toProperty" };
            PointToUnloaded(toProperty, nameof(INumericReference.ReferencedProperty), "Property");
            whole.OwnedMaxCard = toProperty;

            Assert.That(RuleRunner.Run("DWF_D_04", this.analysis), Is.Empty);

            var toReference = new NumericReference { Id = "toReference" };
            PointToUnloaded(toReference, nameof(INumericReference.ReferencedValue), "NumericReference");
            whole.OwnedMaxCard = toReference;

            Assert.That(RuleRunner.Run("DWF_D_04", this.analysis), Is.Empty);
        }

        [Test]
        [Breaks("DWF_D_04")]
        public void Verify_that_a_multiplicity_that_refers_to_an_unloaded_literal_breaks_DWF_D_04()
        {
            var association = this.AddAssociation(AggregationKind.COMPOSITION);
            var toLiteral = new NumericReference { Id = "toLiteral" };
            PointToUnloaded(toLiteral, nameof(INumericReference.ReferencedValue), "LiteralNumericValue");

            var whole = new Property { Id = "whole", Name = "whole", AggregationKind = AggregationKind.ASSOCIATION, OwnedMinCard = new LiteralNumericValue { Id = "min", Value = "1" }, OwnedMaxCard = toLiteral };
            association.OwnedMembers.Add(whole);

            Assert.That(RuleRunner.Run("DWF_D_04", this.analysis).Single().Message, Does.Contain("{1,}"));
        }

        [Test]
        [Meets("DWF_D_14")]
        public void Verify_that_an_association_with_a_loaded_and_an_unloaded_end_meets_DWF_D_14()
        {
            var association = this.AddAssociation(AggregationKind.ASSOCIATION);

            Assert.That(RuleRunner.Run("DWF_D_14", this.analysis).Select(result => result.Element), Is.EqualTo(new[] { association }));

            AddUnloaded(association, nameof(IAssociation.NavigableMembers), "Property");

            Assert.That(RuleRunner.Run("DWF_D_14", this.analysis), Is.Empty);
        }

        [Test]
        [Breaks("DWF_D_29")]
        public void Verify_that_an_unloaded_end_breaks_DWF_D_29()
        {
            var association = this.AddAssociation(AggregationKind.ASSOCIATION);
            AddUnloaded(association, nameof(IAssociation.NavigableMembers), "Property");

            var results = RuleRunner.Run("DWF_D_29", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { association }));
                Assert.That(results[0].Message, Is.EqualTo("Association 'link' has an end without an aggregation kind: 1 end(s) in a file that is not loaded."));
                Assert.That(results[0].RelatedElements, Is.Empty);
            });
        }

        [Test]
        [Breaks("DWF_D_06")]
        public void Verify_that_a_property_with_an_unloaded_class_as_type_breaks_DWF_D_06()
        {
            var property = this.AddProperty("engine", "Class");

            var results = RuleRunner.Run("DWF_D_06", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { property }));
                Assert.That(results[0].Message, Is.EqualTo("Property 'engine' is not the end of an association, but its type is a Class in a file that is not loaded, which is not read as primitive."));
            });
        }

        [Test]
        [Meets("DWF_D_06")]
        public void Verify_that_a_property_with_an_unloaded_data_type_meets_DWF_D_06()
        {
            this.AddProperty("doors", "NumericType");

            Assert.That(RuleRunner.Run("DWF_D_06", this.analysis), Is.Empty);
        }

        [Test]
        [Meets("DWF_D_12")]
        public void Verify_that_a_property_with_an_unloaded_type_meets_DWF_D_12()
        {
            this.AddProperty("engine", "Class");

            Assert.That(RuleRunner.Run("DWF_D_12", this.analysis), Is.Empty);
        }

        [Test]
        [Breaks("DWF_D_12")]
        public void Verify_that_a_property_with_an_unloaded_element_that_is_no_type_breaks_DWF_D_12()
        {
            var property = this.AddProperty("engine", "Constraint");

            Assert.That(RuleRunner.Run("DWF_D_12", this.analysis).Select(result => result.Element), Is.EqualTo(new[] { property }));
        }

        [Test]
        [Meets("DWF_D_18")]
        public void Verify_that_a_collection_with_an_unloaded_type_meets_DWF_D_18()
        {
            var collection = new Collection { Id = "collection", Name = "Cars" };
            PointToUnloaded(collection, nameof(ICollection.Type), "Class");
            this.data.OwnedCollections.Add(collection);

            Assert.That(RuleRunner.Run("DWF_D_18", this.analysis), Is.Empty);
        }

        [Test]
        [Breaks("DWF_D_19")]
        public void Verify_that_a_loaded_and_an_unloaded_super_class_break_DWF_D_19()
        {
            this.car.OwnedGeneralizations.Add(new Generalization { Id = "first", Sub = this.car, Super = this.union });

            var unloaded = new Generalization { Id = "second", Sub = this.car };
            PointToUnloaded(unloaded, nameof(IGeneralization.Super), "Class");
            this.car.OwnedGeneralizations.Add(unloaded);

            var results = RuleRunner.Run("DWF_D_19", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.car }));
                Assert.That(results[0].Message, Is.EqualTo("Class 'Car' specializes more than one element: Union 'Shape', a Class in a file that is not loaded."));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new[] { this.union }));
            });
        }

        [Test]
        [Breaks("DWF_D_23")]
        public void Verify_that_an_unloaded_unit_or_an_unloaded_physical_quantity_breaks_DWF_D_23()
        {
            var metre = new Unit { Id = "metre", Name = "m" };
            this.data.OwnedUnits.Add(metre);

            var length = new PhysicalQuantity { Id = "length", Name = "Length", Unit = metre };
            this.data.OwnedDataTypes.Add(length);

            var otherUnit = new LiteralNumericValue { Id = "otherUnit", Name = "otherUnit", AbstractType = length };
            PointToUnloaded(otherUnit, nameof(INumericValue.Unit), "Unit");
            this.data.OwnedDataValues.Add(otherUnit);

            var otherType = new LiteralNumericValue { Id = "otherType", Name = "otherType", Unit = metre };
            PointToUnloaded(otherType, "AbstractType", "PhysicalQuantity");
            this.data.OwnedDataValues.Add(otherType);

            var results = RuleRunner.Run("DWF_D_23", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { otherUnit, otherType }));
                Assert.That(results[0].Message, Is.EqualTo("Literal Numeric Value 'otherUnit' has a Unit in a file that is not loaded, which is not the unit of its type Physical Quantity 'Length', which has Unit 'm'."));
                Assert.That(results[1].Message, Is.EqualTo("Literal Numeric Value 'otherType' has Unit 'm', which is not the unit of its type a PhysicalQuantity in a file that is not loaded, which has no unit."));
            });
        }

        [Test]
        [Meets("DWF_D_23")]
        public void Verify_that_a_value_with_an_unloaded_type_that_is_no_physical_quantity_meets_DWF_D_23()
        {
            var metre = new Unit { Id = "metre", Name = "m" };
            this.data.OwnedUnits.Add(metre);

            var value = new LiteralNumericValue { Id = "value", Name = "value", Unit = metre };
            PointToUnloaded(value, "AbstractType", "NumericType");
            this.data.OwnedDataValues.Add(value);

            Assert.That(RuleRunner.Run("DWF_D_23", this.analysis), Is.Empty);
        }

        [Test]
        [Breaks("DWF_D_24")]
        public void Verify_that_a_value_of_an_unloaded_type_that_is_not_numeric_breaks_DWF_D_24()
        {
            var value = new LiteralStringValue { Id = "value", Name = "value", Value = "5" };
            PointToUnloaded(value, "AbstractType", "StringType");
            this.data.OwnedDataValues.Add(value);

            var results = RuleRunner.Run("DWF_D_24", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { value }));
                Assert.That(results[0].Message, Is.EqualTo("The value '5' of Literal String Value 'value' cannot be checked, because its type, a StringType in a file that is not loaded, has no pattern that can be read."));
            });
        }

        [Test]
        [Meets("DWF_D_24")]
        public void Verify_that_a_whole_number_of_an_unloaded_numeric_type_meets_DWF_D_24()
        {
            var value = new LiteralNumericValue { Id = "value", Name = "value", Value = "5" };
            PointToUnloaded(value, "AbstractType", "NumericType");
            this.data.OwnedDataValues.Add(value);

            Assert.That(RuleRunner.Run("DWF_D_24", this.analysis).Where(result => ReferenceEquals(result.Element, value)), Is.Empty);
        }

        [Test]
        [Breaks("DWF_D_28")]
        public void Verify_that_a_reference_to_an_unloaded_value_breaks_DWF_D_28()
        {
            var reference = new NumericReference { Id = "reference", Name = "reference" };
            PointToUnloaded(reference, nameof(INumericReference.ReferencedValue), "LiteralNumericValue");
            this.data.OwnedDataValues.Add(reference);

            var results = RuleRunner.Run("DWF_D_28", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { reference }));
                Assert.That(results[0].Message, Is.EqualTo("Numeric Reference 'reference' refers to a value in a file that is not loaded, of which the name cannot be read."));
            });
        }

        [Test]
        [Meets("DWF_D_30")]
        [Meets("DWF_D_32")]
        public void Verify_that_values_with_an_unloaded_type_meet_DWF_D_30_and_DWF_D_32()
        {
            var flag = new LiteralBooleanValue { Id = "flag", Name = "flag" };
            PointToUnloaded(flag, "AbstractType", "BooleanType");
            this.data.OwnedDataValues.Add(flag);

            var list = new CollectionValue { Id = "list", Name = "list" };
            PointToUnloaded(list, "AbstractType", "Collection");
            this.data.OwnedDataValues.Add(list);

            Assert.Multiple(() =>
            {
                Assert.That(RuleRunner.Run("DWF_D_30", this.analysis), Is.Empty);
                Assert.That(RuleRunner.Run("DWF_D_32", this.analysis), Is.Empty);
            });
        }

        /// <summary>
        /// Makes a single reference of an element look like one that was read from a file and leads to an
        /// element of a file that is not loaded.
        /// </summary>
        private static void PointToUnloaded(IAurigaElement owner, string propertyName, string typeName)
        {
            var identifier = $"other.capella#{typeName}";

            owner.SingleValueReferencePropertyIdentifiers[propertyName] = identifier;
            owner.ReferenceTypes[identifier] = new ReferenceType("information", "http://www.polarsys.org/capella/core/information/7.0.0", typeName);
        }

        /// <summary>
        /// Adds a reference to an element of a file that is not loaded to a list of references, as it is
        /// after a file was read.
        /// </summary>
        private static void AddUnloaded(IAurigaElement owner, string propertyName, string typeName)
        {
            var identifier = $"other.capella#{typeName}";

            if (!owner.MultiValueReferencePropertyIdentifiers.TryGetValue(propertyName, out var identifiers))
            {
                identifiers = new List<string>();
                owner.MultiValueReferencePropertyIdentifiers[propertyName] = identifiers;
            }

            identifiers.Add(identifier);
            owner.ReferenceTypes[identifier] = new ReferenceType("information", "http://www.polarsys.org/capella/core/information/7.0.0", typeName);
        }

        /// <summary>
        /// Adds an association with one navigable end, a property of the class of the set-up.
        /// </summary>
        private Association AddAssociation(AggregationKind kind)
        {
            var end = new Property { Id = "end", Name = "end", AbstractType = this.car, AggregationKind = kind };
            this.car.OwnedFeatures.Add(end);

            var association = new Association { Id = "link", Name = "link" };
            association.NavigableMembers.Add(end);
            this.data.OwnedAssociations.Add(association);

            return association;
        }

        /// <summary>
        /// Adds a property to the class of the set-up, whose type is in a file that is not loaded.
        /// </summary>
        private Property AddProperty(string name, string typeName)
        {
            var property = new Property { Id = name, Name = name };
            PointToUnloaded(property, "AbstractType", typeName);
            this.car.OwnedFeatures.Add(property);

            return property;
        }
    }
}
