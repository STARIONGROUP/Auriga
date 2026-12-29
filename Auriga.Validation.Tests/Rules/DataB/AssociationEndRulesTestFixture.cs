// ------------------------------------------------------------------------------------------------
// <copyright file="AssociationEndRulesTestFixture.cs" company="Starion Group S.A.">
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
    using Auriga.Model.La;
    using Auriga.Model.Modellingcore;

    using NUnit.Framework;

    /// <summary>
    /// Tests the checks of associations of the second half of the category
    /// <c>design/well-formedness/data</c>. The model of the set-up has, in the system analysis, an
    /// association in one direction from a car to its wheels: the car has the navigable end, the association
    /// owns the end to the car, and the wheel has a key. The logical architecture has a package of data with
    /// one class. The model meets every rule.
    /// </summary>
    [TestFixture]
    public class AssociationEndRulesTestFixture
    {
        private SystemEngineering engineering = null!;

        private DataPkg data = null!;

        private DataPkg logicalData = null!;

        private Class car = null!;

        private Class wheel = null!;

        private Class logicalClass = null!;

        private Association association = null!;

        private Property wheels = null!;

        private Property owner = null!;

        [SetUp]
        public void SetUp()
        {
            this.car = new Class { Id = "car", Name = "Car" };
            this.wheel = new Class { Id = "wheel", Name = "Wheel" };
            this.wheel.OwnedFeatures.Add(new Property { Id = "serial", Name = "serial", IsPartOfKey = true });

            this.wheels = new Property { Id = "wheels", Name = "wheels", AbstractType = this.wheel, AggregationKind = AggregationKind.ASSOCIATION };
            this.car.OwnedFeatures.Add(this.wheels);

            this.owner = new Property { Id = "owner", Name = "owner", AbstractType = this.car, AggregationKind = AggregationKind.ASSOCIATION };

            this.association = new Association { Id = "association", Name = "has wheels" };
            this.association.OwnedMembers.Add(this.owner);
            this.association.NavigableMembers.Add(this.wheels);

            this.data = new DataPkg { Id = "data", Name = "Data" };
            this.data.OwnedClasses.Add(this.car);
            this.data.OwnedClasses.Add(this.wheel);
            this.data.OwnedAssociations.Add(this.association);

            this.logicalClass = new Class { Id = "logicalClass", Name = "Tyre" };
            this.logicalData = new DataPkg { Id = "logicalData", Name = "Logical Data" };
            this.logicalData.OwnedClasses.Add(this.logicalClass);

            this.engineering = new SystemEngineering { Id = "engineering", Name = "Model" };
            this.engineering.OwnedArchitectures.Add(new SystemAnalysis { Id = "analysis", Name = "System Analysis", OwnedDataPkg = this.data });
            this.engineering.OwnedArchitectures.Add(new LogicalArchitecture { Id = "logical", Name = "Logical Architecture", OwnedDataPkg = this.logicalData });
        }

        [Test]
        [Breaks("DWF_D_38")]
        public void Verify_that_a_navigable_end_to_a_class_without_a_key_breaks_DWF_D_38()
        {
            this.wheel.OwnedFeatures.Clear();

            var results = RuleRunner.Run("DWF_D_38", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.wheels }));
                Assert.That(results[0].Message, Is.EqualTo("Property 'wheels' is a navigable end of Association 'has wheels' of the kind association, but Class 'Wheel' has no property that is part of its key, of its own or inherited."));
            });
        }

        [Test]
        [Meets("DWF_D_38")]
        public void Verify_that_a_key_an_inherited_key_another_kind_and_an_end_that_is_not_navigable_meet_DWF_D_38()
        {
            Assert.That(RuleRunner.Run("DWF_D_38", this.engineering), Is.Empty);

            // the key is inherited
            var round = new Class { Id = "round", Name = "Round" };
            round.OwnedFeatures.Add(this.wheel.OwnedFeatures[0]);
            this.data.OwnedClasses.Add(round);
            this.wheel.OwnedGeneralizations.Add(new Generalization { Id = "generalization", Sub = this.wheel, Super = round });

            Assert.That(RuleRunner.Run("DWF_D_38", this.engineering), Is.Empty);

            // the end is a composition; the end that the association owns is not navigable
            this.wheel.OwnedGeneralizations.Clear();
            this.wheels.AggregationKind = AggregationKind.COMPOSITION;

            Assert.That(RuleRunner.Run("DWF_D_38", this.engineering), Is.Empty);
        }

        [Test]
        [Breaks("DWF_D_40")]
        public void Verify_that_an_association_with_a_class_of_a_lower_level_breaks_DWF_D_40()
        {
            this.wheels.AbstractType = this.logicalClass;

            var results = RuleRunner.Run("DWF_D_40", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.association }));
                Assert.That(results[0].Message, Is.EqualTo("Association 'has wheels' links Class 'Tyre', which is not at the engineering level of the association or at a level above it."));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new[] { this.logicalClass }));
            });
        }

        [Test]
        [Meets("DWF_D_40")]
        public void Verify_that_an_association_with_classes_of_its_own_level_or_a_level_above_meets_DWF_D_40()
        {
            Assert.That(RuleRunner.Run("DWF_D_40", this.engineering), Is.Empty);

            // an association of the logical architecture to a class of the system analysis
            var up = new Association { Id = "up", Name = "up" };
            up.OwnedMembers.Add(new Property { Id = "from", Name = "from", AbstractType = this.logicalClass });
            var to = new Property { Id = "to", Name = "to", AbstractType = this.car };
            this.logicalClass.OwnedFeatures.Add(to);
            up.NavigableMembers.Add(to);
            this.logicalData.OwnedAssociations.Add(up);

            Assert.That(RuleRunner.Run("DWF_D_40", this.engineering), Is.Empty);
        }

        [Test]
        [Breaks("DWF_D_45")]
        public void Verify_that_an_end_without_a_type_breaks_DWF_D_45()
        {
            this.wheels.AbstractType = null;
            this.owner.AbstractType = null;

            var results = RuleRunner.Run("DWF_D_45", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.association, this.association }));
                Assert.That(results[0].Message, Is.EqualTo("The end Property 'wheels' of Association 'has wheels' has no type."));
                Assert.That(results[1].RelatedElements, Is.EqualTo(new[] { this.owner }));
            });
        }

        [Test]
        [Breaks("DWF_D_45")]
        public void Verify_that_an_end_without_a_type_of_an_association_in_both_or_no_direction_breaks_DWF_D_45()
        {
            this.MakeBidirectional();
            this.owner.AbstractType = null;

            Assert.That(RuleRunner.Run("DWF_D_45", this.engineering).Select(result => result.RelatedElements[0]), Is.EqualTo(new[] { this.owner }));

            this.MakeNondirectional();

            Assert.That(RuleRunner.Run("DWF_D_45", this.engineering).Select(result => result.RelatedElements[0]), Is.EqualTo(new[] { this.owner }));
        }

        [Test]
        [Meets("DWF_D_45")]
        public void Verify_that_typed_ends_and_an_association_of_no_known_shape_meet_DWF_D_45()
        {
            Assert.That(RuleRunner.Run("DWF_D_45", this.engineering), Is.Empty);

            // one navigable end and no other end: not one of the three shapes
            this.association.OwnedMembers.Clear();
            this.wheels.AbstractType = null;

            Assert.That(RuleRunner.Run("DWF_D_45", this.engineering), Is.Empty);
        }

        [Test]
        [Breaks("DWF_D_46")]
        public void Verify_that_an_association_in_one_direction_away_from_its_source_class_breaks_DWF_D_46()
        {
            var sub = new DataPkg { Id = "sub", Name = "Sub" };
            this.data.OwnedDataPkgs.Add(sub);
            sub.OwnedAssociations.Add(this.association);

            var results = RuleRunner.Run("DWF_D_46", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.association }));
                Assert.That(results[0].Message, Is.EqualTo("Association 'has wheels' goes in one direction and belongs where the class it starts from is: in Data Pkg 'Data'."));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new[] { this.data }));
            });
        }

        [Test]
        [Breaks("DWF_D_46")]
        public void Verify_that_an_association_in_both_directions_outside_the_common_package_breaks_DWF_D_46()
        {
            var sub = new DataPkg { Id = "sub", Name = "Sub" };
            this.data.OwnedDataPkgs.Add(sub);
            sub.OwnedClasses.Add(this.wheel);
            sub.OwnedAssociations.Add(this.association);
            this.MakeBidirectional();

            var results = RuleRunner.Run("DWF_D_46", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.association }));
                Assert.That(results[0].Message, Is.EqualTo("Association 'has wheels' belongs in the nearest element that holds the classifiers at its ends: in Data Pkg 'Data'."));
            });

            // without a type at any end there is no common element
            this.wheels.AbstractType = null;
            this.owner.AbstractType = null;

            Assert.That(RuleRunner.Run("DWF_D_46", this.engineering)[0].Message, Does.EndWith("but its ends have no classifier in common."));
        }

        [Test]
        [Meets("DWF_D_46")]
        public void Verify_that_associations_in_the_right_package_meet_DWF_D_46()
        {
            Assert.That(RuleRunner.Run("DWF_D_46", this.engineering), Is.Empty);

            this.MakeBidirectional();

            Assert.That(RuleRunner.Run("DWF_D_46", this.engineering), Is.Empty);

            // an association of a class with itself is in the package of that class
            this.MakeNondirectional();
            this.wheels.AbstractType = this.car;

            Assert.That(RuleRunner.Run("DWF_D_46", this.engineering), Is.Empty);

            // an association of no known shape is not looked at
            this.association.OwnedMembers.Remove(this.wheels);
            this.logicalData.OwnedAssociations.Add(this.association);

            Assert.That(RuleRunner.Run("DWF_D_46", this.engineering), Is.Empty);
        }

        [Test]
        [Breaks("DWF_D_38")]
        public void Verify_that_a_navigable_end_to_a_class_in_a_file_that_is_not_loaded_breaks_DWF_D_38()
        {
            this.wheels.AbstractType = null;
            UnloadedReferences.PointTo(this.wheels, nameof(IAbstractTypedElement.AbstractType), nameof(Class));

            var results = RuleRunner.Run("DWF_D_38", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.wheels }));
                Assert.That(results[0].Message, Is.EqualTo("Property 'wheels' is a navigable end of Association 'has wheels' of the kind association, but the class at that end is in a file that is not loaded, so that no property that is part of its key is known."));
            });

            // a type that is not loaded and is no class is not looked at
            UnloadedReferences.PointTo(this.wheels, nameof(IAbstractTypedElement.AbstractType), nameof(Auriga.Model.Information.Datatype.NumericType));

            Assert.That(RuleRunner.Run("DWF_D_38", this.engineering), Is.Empty);
        }

        [Test]
        [Breaks("DWF_D_40")]
        public void Verify_that_an_association_with_a_class_in_a_file_that_is_not_loaded_breaks_DWF_D_40()
        {
            this.wheels.AbstractType = null;
            UnloadedReferences.PointTo(this.wheels, nameof(IAbstractTypedElement.AbstractType), nameof(Class));

            var results = RuleRunner.Run("DWF_D_40", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.association }));
                Assert.That(results[0].Message, Is.EqualTo("Association 'has wheels' links, at its end Property 'wheels', a classifier in a file that is not loaded, which is not known to be at the engineering level of the association or at a level above it."));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new[] { this.wheels }));
            });
        }

        [Test]
        [Meets("DWF_D_40")]
        public void Verify_that_a_logical_association_with_a_class_in_a_file_that_is_not_loaded_meets_DWF_D_40()
        {
            var end = new Property { Id = "from", Name = "from" };
            UnloadedReferences.PointTo(end, nameof(IAbstractTypedElement.AbstractType), nameof(Class));
            var logicalAssociation = new Association { Id = "logicalAssociation", Name = "logical" };
            logicalAssociation.OwnedMembers.Add(end);
            this.logicalData.OwnedAssociations.Add(logicalAssociation);

            Assert.That(RuleRunner.Run("DWF_D_40", this.engineering), Is.Empty);
        }

        [Test]
        [Breaks("DWF_D_45")]
        public void Verify_that_a_navigable_end_in_a_file_that_is_not_loaded_breaks_DWF_D_45()
        {
            this.association.NavigableMembers.Clear();
            UnloadedReferences.AddTo(this.association, nameof(IAssociation.NavigableMembers), null);

            var results = RuleRunner.Run("DWF_D_45", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.association }));
                Assert.That(results[0].Message, Is.EqualTo("A navigable end of Association 'has wheels' is in a file that is not loaded, so that its type is not known."));
            });
        }

        [Test]
        [Meets("DWF_D_45")]
        public void Verify_that_an_end_with_a_type_in_a_file_that_is_not_loaded_meets_DWF_D_45()
        {
            this.wheels.AbstractType = null;
            UnloadedReferences.PointTo(this.wheels, nameof(IAbstractTypedElement.AbstractType), nameof(Class));

            Assert.That(RuleRunner.Run("DWF_D_45", this.engineering), Is.Empty);
        }

        [Test]
        [Breaks("DWF_D_46")]
        public void Verify_that_an_association_with_a_navigable_end_in_a_file_that_is_not_loaded_is_placed_by_DWF_D_46_as_one_in_one_direction()
        {
            // one owned end and one navigable end, which is not loaded: the association goes in one direction
            this.association.NavigableMembers.Clear();
            UnloadedReferences.AddTo(this.association, nameof(IAssociation.NavigableMembers), null);
            this.data.OwnedAssociations.Remove(this.association);
            var other = new DataPkg { Id = "other", Name = "Other" };
            other.OwnedAssociations.Add(this.association);
            this.data.OwnedDataPkgs.Add(other);

            var results = RuleRunner.Run("DWF_D_46", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.association }));
                Assert.That(results[0].Message, Is.EqualTo("Association 'has wheels' goes in one direction and belongs where the class it starts from is: in Data Pkg 'Data'."));
            });
        }

        [Test]
        [Breaks("DWF_D_46")]
        public void Verify_that_an_association_in_both_directions_with_a_class_in_a_file_that_is_not_loaded_breaks_DWF_D_46()
        {
            this.association.OwnedMembers.Clear();
            this.wheel.OwnedFeatures.Add(this.owner);
            this.association.NavigableMembers.Add(this.owner);

            Assert.That(RuleRunner.Run("DWF_D_46", this.engineering), Is.Empty);

            this.wheels.AbstractType = null;
            UnloadedReferences.PointTo(this.wheels, nameof(IAbstractTypedElement.AbstractType), nameof(Class));

            var results = RuleRunner.Run("DWF_D_46", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.association }));
                Assert.That(results[0].Message, Is.EqualTo("Association 'has wheels' belongs in the nearest element that holds the classifiers at its ends, but a classifier at its ends is in a file that is not loaded."));
            });
        }

        /// <summary>
        /// Makes the association one in both directions: both ends are navigable and belong to the classes.
        /// </summary>
        private void MakeBidirectional()
        {
            this.wheel.OwnedFeatures.Add(this.owner);
            this.association.OwnedMembers.Clear();
            this.association.NavigableMembers.Clear();
            this.association.NavigableMembers.Add(this.wheels);
            this.association.NavigableMembers.Add(this.owner);
        }

        /// <summary>
        /// Makes the association one without a direction: it owns both ends and none is navigable.
        /// </summary>
        private void MakeNondirectional()
        {
            this.association.NavigableMembers.Clear();
            this.association.OwnedMembers.Clear();
            this.association.OwnedMembers.Add(this.wheels);
            this.association.OwnedMembers.Add(this.owner);
        }
    }
}
