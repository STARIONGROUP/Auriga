// ------------------------------------------------------------------------------------------------
// <copyright file="ClassifierRulesTestFixture.cs" company="Starion Group S.A.">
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

    using NUnit.Framework;

    /// <summary>
    /// Tests the checks of classes, properties and collections of the category
    /// <c>design/well-formedness/data</c>. The model of the set-up has two classes, a car and an engine, in
    /// one package.
    /// </summary>
    [TestFixture]
    public class ClassifierRulesTestFixture
    {
        private SystemAnalysis analysis = null!;

        private DataPkg data = null!;

        private Class car = null!;

        private Class engine = null!;

        [SetUp]
        public void SetUp()
        {
            this.car = new Class { Id = "car", Name = "Car" };
            this.engine = new Class { Id = "engine", Name = "Engine" };

            this.data = new DataPkg { Id = "data", Name = "Data" };
            this.data.OwnedClasses.Add(this.car);
            this.data.OwnedClasses.Add(this.engine);

            this.analysis = new SystemAnalysis { Id = "analysis", Name = "System Analysis", OwnedDataPkg = this.data };
        }

        [Test]
        [Breaks("DWF_D_06")]
        public void Verify_that_a_property_with_a_class_that_is_not_primitive_and_without_association_breaks_DWF_D_06()
        {
            var property = AddProperty(this.car, "engine", this.engine);

            var results = RuleRunner.Run("DWF_D_06", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { property }));
                Assert.That(results[0].Message, Is.EqualTo("Property 'engine' is not the end of an association, but its type Class 'Engine' is not primitive."));
                Assert.That(results[0].Severity, Is.EqualTo(Severity.Warning));
            });
        }

        [Test]
        [Breaks("DWF_D_06")]
        public void Verify_that_a_property_with_a_collection_that_is_not_primitive_breaks_DWF_D_06()
        {
            var collection = new Collection { Id = "collection", Name = "Engines" };
            this.data.OwnedCollections.Add(collection);

            var property = AddProperty(this.car, "engines", collection);

            Assert.That(RuleRunner.Run("DWF_D_06", this.analysis).Select(result => result.Element), Is.EqualTo(new[] { property }));
        }

        [Test]
        [Meets("DWF_D_06")]
        public void Verify_that_ends_of_associations_primitive_types_and_properties_of_primitive_classes_meet_DWF_D_06()
        {
            var association = new Association { Id = "association", Name = "has engine" };
            association.NavigableMembers.Add(AddProperty(this.car, "engine", this.engine));
            association.OwnedMembers.Add(new Property { Id = "owner", Name = "owner", AbstractType = this.car });
            this.data.OwnedAssociations.Add(association);

            var text = new Class { Id = "text", Name = "Text", IsPrimitive = true };
            this.data.OwnedClasses.Add(text);
            AddProperty(this.car, "name", text);

            var number = new NumericType { Id = "number", Name = "Number" };
            this.data.OwnedDataTypes.Add(number);
            AddProperty(this.car, "doors", number);

            AddProperty(text, "inner", this.engine);

            Assert.That(RuleRunner.Run("DWF_D_06", this.analysis), Is.Empty);
        }

        [Test]
        [Breaks("DWF_D_12")]
        public void Verify_that_a_property_of_a_class_without_a_type_breaks_DWF_D_12()
        {
            var property = AddProperty(this.car, "colour", null);

            var results = RuleRunner.Run("DWF_D_12", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { property }));
                Assert.That(results[0].Message, Is.EqualTo("Property 'colour' has no type."));
            });
        }

        [Test]
        [Meets("DWF_D_12")]
        public void Verify_that_a_property_with_a_type_and_one_outside_a_class_meet_DWF_D_12()
        {
            AddProperty(this.car, "engine", this.engine);

            var association = new Association { Id = "association", Name = "has engine" };
            association.OwnedMembers.Add(new Property { Id = "owner", Name = "owner" });
            this.data.OwnedAssociations.Add(association);

            Assert.That(RuleRunner.Run("DWF_D_12", this.analysis), Is.Empty);
        }

        [Test]
        [Breaks("DWF_D_15")]
        public void Verify_that_a_class_that_specializes_itself_breaks_DWF_D_15()
        {
            Specialize(this.car, this.car);

            var results = RuleRunner.Run("DWF_D_15", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.car }));
                Assert.That(results[0].Message, Is.EqualTo("Class 'Car' specializes itself."));
            });
        }

        [Test]
        [Meets("DWF_D_15")]
        public void Verify_that_a_class_that_specializes_another_class_meets_DWF_D_15()
        {
            Specialize(this.car, this.engine);

            Assert.That(RuleRunner.Run("DWF_D_15", this.analysis), Is.Empty);
        }

        [Test]
        [Breaks("DWF_D_16")]
        public void Verify_that_classes_of_a_package_that_depend_on_each_other_break_DWF_D_16()
        {
            AddProperty(this.car, "engine", this.engine);
            Specialize(this.engine, this.car);

            var results = RuleRunner.Run("DWF_D_16", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.data }));
                Assert.That(results[0].Message, Does.StartWith("Data Pkg 'Data' has 1 group(s) of classes that depend on each other in a cycle: "));
                Assert.That(results[0].RelatedElements, Is.EquivalentTo(new[] { this.car, this.engine }));
                Assert.That(results[0].Severity, Is.EqualTo(Severity.Error));
            });
        }

        [Test]
        [Meets("DWF_D_16")]
        public void Verify_that_a_dependency_in_one_direction_a_class_on_itself_and_a_cycle_over_two_packages_meet_DWF_D_16()
        {
            AddProperty(this.car, "engine", this.engine);
            AddProperty(this.car, "towed", this.car);

            var other = new DataPkg { Id = "other", Name = "Other" };
            var fuel = new Class { Id = "fuel", Name = "Fuel" };
            other.OwnedClasses.Add(fuel);
            this.data.OwnedDataPkgs.Add(other);

            AddProperty(this.engine, "fuel", fuel);
            AddProperty(fuel, "engine", this.engine);

            Assert.That(RuleRunner.Run("DWF_D_16", this.analysis), Is.Empty);
        }

        [Test]
        [Breaks("DWF_D_18")]
        public void Verify_that_a_collection_without_a_type_breaks_DWF_D_18()
        {
            var collection = new Collection { Id = "collection", Name = "Cars" };
            this.data.OwnedCollections.Add(collection);

            var results = RuleRunner.Run("DWF_D_18", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { collection }));
                Assert.That(results[0].Message, Is.EqualTo("Collection 'Cars' has no type."));
            });
        }

        [Test]
        [Meets("DWF_D_18")]
        public void Verify_that_a_collection_with_a_type_meets_DWF_D_18()
        {
            this.data.OwnedCollections.Add(new Collection { Id = "collection", Name = "Cars", Type = this.car });

            Assert.That(RuleRunner.Run("DWF_D_18", this.analysis), Is.Empty);
        }

        [Test]
        [Breaks("DWF_D_19")]
        public void Verify_that_a_class_with_two_super_classes_breaks_DWF_D_19()
        {
            var vehicle = new Class { Id = "vehicle", Name = "Vehicle" };
            this.data.OwnedClasses.Add(vehicle);

            Specialize(this.car, vehicle);
            Specialize(this.car, this.engine);

            var results = RuleRunner.Run("DWF_D_19", this.analysis);
            var allowed = RuleRunner.Run("DWF_D_19", this.analysis, new ValidationSettings { AllowMultipleInheritance = true });
            Assert.That(allowed, Is.Empty, "nothing is reported when the setting allows it");


            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.car }));
                Assert.That(results[0].Message, Is.EqualTo("Class 'Car' specializes more than one element: Class 'Vehicle', Class 'Engine'."));
            });
        }

        [Test]
        [Meets("DWF_D_19")]
        public void Verify_that_a_class_with_one_super_class_meets_DWF_D_19()
        {
            Specialize(this.car, this.engine);

            Assert.That(RuleRunner.Run("DWF_D_19", this.analysis), Is.Empty);
        }

        /// <summary>
        /// Lets a class specialize another one.
        /// </summary>
        private static void Specialize(Class sub, Class super)
        {
            sub.OwnedGeneralizations.Add(new Generalization { Id = $"{sub.Id} is a {super.Id} {sub.OwnedGeneralizations.Count}", Sub = sub, Super = super });
        }

        /// <summary>
        /// Adds a property to a class.
        /// </summary>
        private static Property AddProperty(Class owner, string name, Auriga.Model.Modellingcore.IAbstractType? type)
        {
            var property = new Property { Id = $"{owner.Id}.{name}", Name = name, AbstractType = type };
            owner.OwnedFeatures.Add(property);

            return property;
        }
    }
}
