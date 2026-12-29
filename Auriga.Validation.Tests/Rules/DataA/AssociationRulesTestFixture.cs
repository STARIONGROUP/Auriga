// ------------------------------------------------------------------------------------------------
// <copyright file="AssociationRulesTestFixture.cs" company="Starion Group S.A.">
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
    using Auriga.Model.Information.Datavalue;

    using NUnit.Framework;

    /// <summary>
    /// Tests the checks of associations of the category <c>design/well-formedness/data</c>. The model of the
    /// set-up has a composition between a car and its wheels: the car has the navigable end to its wheels,
    /// the association owns the end to the car. It meets every rule.
    /// </summary>
    [TestFixture]
    public class AssociationRulesTestFixture
    {
        private SystemAnalysis analysis = null!;

        private Class car = null!;

        private Class wheel = null!;

        private Association association = null!;

        private Property wheels = null!;

        private Property owner = null!;

        [SetUp]
        public void SetUp()
        {
            this.car = new Class { Id = "car", Name = "Car" };
            this.wheel = new Class { Id = "wheel", Name = "Wheel" };

            this.wheels = new Property { Id = "wheels", Name = "wheels", AbstractType = this.wheel, AggregationKind = AggregationKind.COMPOSITION };
            this.car.OwnedFeatures.Add(this.wheels);

            this.owner = new Property
            {
                Id = "owner",
                Name = "owner",
                AbstractType = this.car,
                AggregationKind = AggregationKind.ASSOCIATION,
                OwnedMinCard = new LiteralNumericValue { Id = "minimum", Value = "1" },
                OwnedMaxCard = new LiteralNumericValue { Id = "maximum", Value = "1" },
            };

            this.association = new Association { Id = "association", Name = "has wheels" };
            this.association.OwnedMembers.Add(this.owner);
            this.association.NavigableMembers.Add(this.wheels);

            var data = new DataPkg { Id = "data", Name = "Data" };
            data.OwnedClasses.Add(this.car);
            data.OwnedClasses.Add(this.wheel);
            data.OwnedAssociations.Add(this.association);

            this.analysis = new SystemAnalysis { Id = "analysis", Name = "System Analysis", OwnedDataPkg = data };
        }

        [Test]
        [Breaks("DWF_D_04")]
        public void Verify_that_a_composition_whose_whole_can_be_many_breaks_DWF_D_04()
        {
            this.owner.OwnedMaxCard = new LiteralNumericValue { Id = "many", Value = "*" };

            var results = RuleRunner.Run("DWF_D_04", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.association }));
                Assert.That(results[0].Message, Is.EqualTo("Association 'has wheels' is a composition, but its end Property 'owner' has the multiplicity {1,*} and not {0,1} or {1,1}."));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new[] { this.owner }));
            });
        }

        [Test]
        [Breaks("DWF_D_04")]
        public void Verify_that_a_composition_whose_whole_has_no_multiplicity_or_one_by_reference_breaks_DWF_D_04()
        {
            this.owner.OwnedMinCard = null;
            this.owner.OwnedMaxCard = null;

            Assert.That(RuleRunner.Run("DWF_D_04", this.analysis)[0].Message, Does.Contain("{,}"));

            var count = new Property { Id = "count", Name = "count" };
            this.wheel.OwnedFeatures.Add(count);
            this.owner.OwnedMinCard = new LiteralNumericValue { Id = "zero", Value = "0" };
            this.owner.OwnedMaxCard = new NumericReference { Id = "reference", ReferencedProperty = count };

            Assert.That(RuleRunner.Run("DWF_D_04", this.analysis)[0].Message, Does.Contain("{0,Wheel::count}"));

            this.owner.OwnedMaxCard = new NumericReference { Id = "reference", ReferencedValue = new LiteralNumericValue { Id = "five", Value = "5" } };

            Assert.That(RuleRunner.Run("DWF_D_04", this.analysis)[0].Message, Does.Contain("{0,5}"));
        }

        [Test]
        [Meets("DWF_D_04")]
        public void Verify_that_a_composition_with_one_whole_and_an_association_that_is_no_composition_meet_DWF_D_04()
        {
            Assert.That(RuleRunner.Run("DWF_D_04", this.analysis), Is.Empty);

            this.owner.OwnedMinCard = new LiteralNumericValue { Id = "zero", Value = "0" };

            Assert.That(RuleRunner.Run("DWF_D_04", this.analysis), Is.Empty);

            this.owner.OwnedMaxCard = new LiteralNumericValue { Id = "many", Value = "*" };
            this.wheels.AggregationKind = AggregationKind.AGGREGATION;

            Assert.That(RuleRunner.Run("DWF_D_04", this.analysis), Is.Empty);
        }

        [Test]
        [Breaks("DWF_D_05")]
        public void Verify_that_an_end_with_a_primitive_type_breaks_DWF_D_05()
        {
            this.wheel.IsPrimitive = true;

            var results = RuleRunner.Run("DWF_D_05", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.association }));
                Assert.That(results[0].Message, Is.EqualTo("Association 'has wheels' has an end with a primitive type: Class 'Wheel'."));
            });
        }

        [Test]
        [Breaks("DWF_D_05")]
        public void Verify_that_an_end_with_a_primitive_collection_breaks_DWF_D_05()
        {
            this.wheels.AbstractType = new Collection { Id = "collection", Name = "Wheels", IsPrimitive = true };

            Assert.That(RuleRunner.Run("DWF_D_05", this.analysis).Select(result => result.Element), Is.EqualTo(new[] { this.association }));
        }

        [Test]
        [Meets("DWF_D_05")]
        public void Verify_that_ends_with_types_that_are_not_primitive_meet_DWF_D_05()
        {
            Assert.That(RuleRunner.Run("DWF_D_05", this.analysis), Is.Empty);
        }

        [Test]
        [Breaks("DWF_D_10")]
        public void Verify_that_an_owned_end_that_is_an_aggregation_breaks_DWF_D_10()
        {
            this.owner.AggregationKind = AggregationKind.AGGREGATION;

            var results = RuleRunner.Run("DWF_D_10", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.association }));
                Assert.That(results[0].Message, Is.EqualTo("Property 'owner' is an aggregation or a composition, but is not a navigable end of Association 'has wheels'."));
            });
        }

        [Test]
        [Meets("DWF_D_10")]
        public void Verify_that_an_owned_end_that_is_plain_or_navigable_meets_DWF_D_10()
        {
            Assert.That(RuleRunner.Run("DWF_D_10", this.analysis), Is.Empty);

            this.owner.AggregationKind = AggregationKind.COMPOSITION;
            this.association.NavigableMembers.Add(this.owner);

            Assert.That(RuleRunner.Run("DWF_D_10", this.analysis), Is.Empty);
        }

        [Test]
        [Breaks("DWF_D_11")]
        public void Verify_that_an_association_without_a_plain_end_breaks_DWF_D_11()
        {
            this.owner.AggregationKind = AggregationKind.AGGREGATION;

            var results = RuleRunner.Run("DWF_D_11", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.association }));
                Assert.That(results[0].Message, Is.EqualTo("Association 'has wheels' has no end with the aggregation kind association."));
            });
        }

        [Test]
        [Meets("DWF_D_11")]
        public void Verify_that_an_association_with_a_plain_end_meets_DWF_D_11()
        {
            Assert.That(RuleRunner.Run("DWF_D_11", this.analysis), Is.Empty);
        }

        [Test]
        [Breaks("DWF_D_14")]
        public void Verify_that_an_association_with_one_end_breaks_DWF_D_14()
        {
            this.association.NavigableMembers.Clear();

            var results = RuleRunner.Run("DWF_D_14", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.association }));
                Assert.That(results[0].Message, Is.EqualTo("Association 'has wheels' has fewer than two ends."));
            });
        }

        [Test]
        [Meets("DWF_D_14")]
        public void Verify_that_an_association_with_two_ends_meets_DWF_D_14()
        {
            Assert.That(RuleRunner.Run("DWF_D_14", this.analysis), Is.Empty);
        }

        [Test]
        [Breaks("DWF_D_29")]
        public void Verify_that_an_end_without_an_aggregation_kind_breaks_DWF_D_29()
        {
            this.owner.AggregationKind = AggregationKind.UNSET;
            this.wheels.AggregationKind = null;

            var results = RuleRunner.Run("DWF_D_29", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.association }));
                Assert.That(results[0].Message, Is.EqualTo("Association 'has wheels' has an end without an aggregation kind: Property 'owner', Property 'wheels'."));
            });
        }

        [Test]
        [Meets("DWF_D_29")]
        public void Verify_that_ends_with_an_aggregation_kind_meet_DWF_D_29()
        {
            Assert.That(RuleRunner.Run("DWF_D_29", this.analysis), Is.Empty);
        }
    }
}
