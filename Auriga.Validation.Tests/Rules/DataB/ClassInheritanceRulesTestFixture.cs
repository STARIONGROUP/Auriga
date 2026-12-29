// ------------------------------------------------------------------------------------------------
// <copyright file="ClassInheritanceRulesTestFixture.cs" company="Starion Group S.A.">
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
    using Auriga.Model.Capellamodeller;
    using Auriga.Model.Ctx;
    using Auriga.Model.Information;
    using Auriga.Model.Information.Datatype;

    using NUnit.Framework;

    /// <summary>
    /// Tests the checks of classes and what they specialize of the second half of the category
    /// <c>design/well-formedness/data</c>. The model of the set-up has a package of data with a vehicle and a
    /// car that specializes it, and a sub package with an engine. It meets every rule.
    /// </summary>
    [TestFixture]
    public class ClassInheritanceRulesTestFixture
    {
        private SystemEngineering engineering = null!;

        private DataPkg data = null!;

        private DataPkg sub = null!;

        private Class vehicle = null!;

        private Class car = null!;

        private Class engine = null!;

        [SetUp]
        public void SetUp()
        {
            this.vehicle = new Class { Id = "vehicle", Name = "Vehicle" };
            this.car = new Class { Id = "car", Name = "Car" };
            this.car.OwnedGeneralizations.Add(new Generalization { Id = "generalization", Sub = this.car, Super = this.vehicle });
            this.engine = new Class { Id = "engine", Name = "Engine" };

            this.sub = new DataPkg { Id = "sub", Name = "Sub" };
            this.sub.OwnedClasses.Add(this.engine);

            this.data = new DataPkg { Id = "data", Name = "Data" };
            this.data.OwnedClasses.Add(this.vehicle);
            this.data.OwnedClasses.Add(this.car);
            this.data.OwnedDataPkgs.Add(this.sub);

            this.engineering = new SystemEngineering { Id = "engineering", Name = "Model" };
            this.engineering.OwnedArchitectures.Add(new SystemAnalysis { Id = "analysis", Name = "System Analysis", OwnedDataPkg = this.data });
        }

        [Test]
        [Breaks("DWF_D_41")]
        public void Verify_that_a_concrete_class_with_an_abstract_attribute_or_end_breaks_DWF_D_41()
        {
            var speed = new Property { Id = "speed", Name = "speed", IsAbstract = true };
            this.car.OwnedFeatures.Add(speed);

            var motor = new Property { Id = "motor", Name = "motor", AbstractType = this.engine, IsAbstract = true };
            this.car.OwnedFeatures.Add(motor);
            var association = new Association { Id = "association", Name = "has motor" };
            association.OwnedMembers.Add(new Property { Id = "owner", Name = "owner", AbstractType = this.car });
            association.NavigableMembers.Add(motor);
            this.data.OwnedAssociations.Add(association);

            var results = RuleRunner.Run("DWF_D_41", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.car, this.car }));
                Assert.That(results[0].Message, Is.EqualTo("Class 'Car' is not abstract, but its attribute Property 'speed' is."));
                Assert.That(results[1].Message, Is.EqualTo("Class 'Car' is not abstract, but Association 'has motor' of its Property 'motor' has the abstract end Property 'motor'."));
            });
        }

        [Test]
        [Breaks("DWF_D_41")]
        public void Verify_that_a_concrete_class_that_inherits_an_abstract_attribute_breaks_DWF_D_41()
        {
            this.vehicle.Abstract = true;
            this.vehicle.OwnedFeatures.Add(new Property { Id = "speed", Name = "speed", IsAbstract = true });

            var results = RuleRunner.Run("DWF_D_41", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.car }));
                Assert.That(results[0].Message, Is.EqualTo("Class 'Car' is not abstract, but inherits an abstract attribute that it does not define again, or an association with an abstract end."));
            });

            // also from a class further up
            var sportsCar = new Class { Id = "sportsCar", Name = "Sports car", Abstract = true };
            this.car.Abstract = true;
            this.data.OwnedClasses.Add(sportsCar);
            sportsCar.OwnedGeneralizations.Add(new Generalization { Id = "second", Sub = sportsCar, Super = this.car });
            sportsCar.Abstract = false;

            Assert.That(RuleRunner.Run("DWF_D_41", this.engineering).Select(result => result.Element), Is.EqualTo(new[] { sportsCar }));
        }

        [Test]
        [Meets("DWF_D_41")]
        public void Verify_that_an_abstract_class_and_a_class_that_defines_the_attribute_again_meet_DWF_D_41()
        {
            Assert.That(RuleRunner.Run("DWF_D_41", this.engineering), Is.Empty);

            this.vehicle.Abstract = true;
            this.vehicle.OwnedFeatures.Add(new Property { Id = "speed", Name = "speed", IsAbstract = true });
            this.car.OwnedFeatures.Add(new Property { Id = "carSpeed", Name = "speed" });

            Assert.That(RuleRunner.Run("DWF_D_41", this.engineering), Is.Empty);
        }

        [Test]
        [Meets("DWF_D_41")]
        public void Verify_that_DWF_D_41_reports_what_it_can_tell_where_the_check_of_Capella_fails()
        {
            // classes that specialize each other: the search through the super types of the car never ends,
            // so only its own abstract attribute is reported; the vehicle finds that attribute at once
            this.vehicle.OwnedGeneralizations.Add(new Generalization { Id = "back", Sub = this.vehicle, Super = this.car });
            this.car.OwnedFeatures.Add(new Property { Id = "speed", Name = "speed", IsAbstract = true });

            Assert.That(RuleRunner.Run("DWF_D_41", this.engineering).Select(result => result.Element), Is.EquivalentTo(new[] { this.vehicle, this.car }));

            // a property without a name where the inherited attribute is looked for: it is passed over
            this.vehicle.OwnedGeneralizations.Clear();
            this.car.OwnedFeatures.Clear();
            this.car.OwnedFeatures.Add(new Property { Id = "unnamed" });
            this.vehicle.Abstract = true;
            this.vehicle.OwnedFeatures.Add(new Property { Id = "speed", Name = "speed", IsAbstract = true });

            Assert.That(RuleRunner.Run("DWF_D_41", this.engineering).Select(result => result.Element), Is.EqualTo(new[] { this.car }));

            // a super type that is no class: what the car inherits cannot be told
            this.car.OwnedFeatures.Clear();
            var type = new NumericType { Id = "type", Name = "Type" };
            this.data.OwnedDataTypes.Add(type);
            this.car.OwnedGeneralizations[0].Super = type;

            Assert.That(RuleRunner.Run("DWF_D_41", this.engineering), Is.Empty);
        }

        [Test]
        [Breaks("DWF_D_42")]
        public void Verify_that_a_generalization_or_association_to_a_package_above_breaks_DWF_D_42()
        {
            this.engine.OwnedGeneralizations.Add(new Generalization { Id = "up", Sub = this.engine, Super = this.vehicle });

            var results = RuleRunner.Run("DWF_D_42", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.engineering }));
                Assert.That(results[0].Message, Is.EqualTo("Class 'Engine' is associated with, or specializes, Class 'Vehicle', which is in Data Pkg 'Data', a package that contains the package of Class 'Engine'."));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new[] { this.engine, this.vehicle }));
            });

            this.engine.OwnedGeneralizations.Clear();
            this.AddAssociation(this.sub, this.engine, this.car);

            Assert.That(RuleRunner.Run("DWF_D_42", this.engineering).Select(result => result.RelatedElements), Is.EqualTo(new[] { new[] { this.engine, this.car } }));
        }

        [Test]
        [Meets("DWF_D_42")]
        public void Verify_that_relations_within_a_package_or_to_a_package_below_meet_DWF_D_42()
        {
            Assert.That(RuleRunner.Run("DWF_D_42", this.engineering), Is.Empty);

            this.AddAssociation(this.data, this.car, this.engine);
            this.AddAssociation(this.data, this.car, null);

            Assert.That(RuleRunner.Run("DWF_D_42", this.engineering), Is.Empty);
        }

        [Test]
        [Meets("DWF_D_42")]
        public void Verify_that_only_the_types_on_which_Capella_fails_are_left_out_of_DWF_D_42()
        {
            this.engine.OwnedGeneralizations.Add(new Generalization { Id = "up", Sub = this.engine, Super = this.vehicle });

            // a class that is not directly in a package of data
            var nested = new Class { Id = "nested", Name = "Nested" };
            this.car.NestedGeneralClasses.Add(nested);
            this.car.OwnedGeneralizations[0].Super = nested;

            Assert.That(RuleRunner.Run("DWF_D_42", this.engineering).Select(result => result.RelatedElements), Is.EqualTo(new[] { new[] { this.engine, this.vehicle } }));
        }

        [Test]
        [Breaks("DWF_D_47")]
        public void Verify_that_a_final_super_type_breaks_DWF_D_47()
        {
            this.vehicle.Final = true;

            var results = RuleRunner.Run("DWF_D_47", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.car }));
                Assert.That(results[0].Message, Is.EqualTo("Class 'Car' specializes Class 'Vehicle', which is final."));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new[] { this.vehicle }));
            });
        }

        [Test]
        [Meets("DWF_D_47")]
        public void Verify_that_a_super_type_that_is_not_final_meets_DWF_D_47()
        {
            this.car.Final = true;

            Assert.That(RuleRunner.Run("DWF_D_47", this.engineering), Is.Empty);
        }

        [Test]
        [Breaks("DWF_D_41")]
        public void Verify_that_a_super_class_in_a_file_that_is_not_loaded_adds_nothing_to_DWF_D_41()
        {
            this.vehicle.Abstract = true;
            this.vehicle.OwnedFeatures.Add(new Property { Id = "speed", Name = "speed", IsAbstract = true });

            // an empty class stands for the class that is not loaded: the search goes on to the vehicle
            var unloaded = new Generalization { Id = "unloaded", Sub = this.car };
            UnloadedReferences.PointTo(unloaded, nameof(IGeneralization.Super), nameof(Class));
            this.car.OwnedGeneralizations.Insert(0, unloaded);

            Assert.That(RuleRunner.Run("DWF_D_41", this.engineering).Select(result => result.Element), Is.EqualTo(new[] { this.car }));
        }

        [Test]
        [Meets("DWF_D_41")]
        public void Verify_that_DWF_D_41_cannot_tell_what_is_inherited_past_a_super_type_that_is_not_loaded_and_no_class()
        {
            this.vehicle.Abstract = true;
            this.vehicle.OwnedFeatures.Add(new Property { Id = "speed", Name = "speed", IsAbstract = true });

            // Capella's check fails on the super type that is no class, before it comes to the vehicle
            var unloaded = new Generalization { Id = "unloaded", Sub = this.car };
            UnloadedReferences.PointTo(unloaded, nameof(IGeneralization.Super), nameof(NumericType));
            this.car.OwnedGeneralizations.Insert(0, unloaded);

            Assert.That(RuleRunner.Run("DWF_D_41", this.engineering), Is.Empty);
        }

        [Test]
        [Meets("DWF_D_42")]
        public void Verify_that_an_association_whose_first_navigable_end_is_not_loaded_meets_DWF_D_42()
        {
            this.AddAssociation(this.sub, this.engine, this.car);

            Assert.That(RuleRunner.Run("DWF_D_42", this.engineering), Has.Count.EqualTo(1));

            // the end that is not loaded comes first and has no type
            UnloadedReferences.AddTo(this.sub.OwnedAssociations[0], nameof(IAssociation.NavigableMembers), null);

            Assert.That(RuleRunner.Run("DWF_D_42", this.engineering), Is.Empty);
        }

        /// <summary>
        /// Adds an association in one direction to a package.
        /// </summary>
        /// <param name="package">the package</param>
        /// <param name="source">the class the association starts from</param>
        /// <param name="target">the class the association leads to, or <c>null</c> for an end without a type</param>
        private void AddAssociation(DataPkg package, Class source, Class? target)
        {
            var count = this.engineering.QueryAllContainedElements().Count();
            var navigable = new Property { Id = $"navigable{count}", Name = "to", AbstractType = target };
            source.OwnedFeatures.Add(navigable);

            var association = new Association { Id = $"association{count}", Name = "association" };
            association.OwnedMembers.Add(new Property { Id = $"owned{count}", Name = "from", AbstractType = source });
            association.NavigableMembers.Add(navigable);
            package.OwnedAssociations.Add(association);
        }
    }
}
