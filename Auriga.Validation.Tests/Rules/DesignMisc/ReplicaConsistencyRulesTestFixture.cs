// ------------------------------------------------------------------------------------------------
// <copyright file="ReplicaConsistencyRulesTestFixture.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Tests.Rules.DesignMisc
{
    using System.Linq;

    using Auriga.Model.La;
    using Auriga.Model.Re;

    using NUnit.Framework;

    /// <summary>
    /// Tests the checks of the category <c>design/consistency</c>. Each rule has a test with a model that
    /// breaks it, and one with a model the rule applies to and that meets it.
    /// </summary>
    [TestFixture]
    public class ReplicaConsistencyRulesTestFixture
    {
        private RecCatalog catalogue = null!;

        private CatalogElement collection = null!;

        private CatalogElement replica = null!;

        [SetUp]
        public void SetUp()
        {
            this.collection = new CatalogElement { Id = "rec", Name = "Pump", Kind = CatalogElementKind.REC };
            this.replica = new CatalogElement { Id = "rpl", Name = "Pump 1", Kind = CatalogElementKind.RPL, Origin = this.collection };

            this.catalogue = new RecCatalog { Id = "catalogue" };
            this.catalogue.OwnedElements.Add(this.collection);
            this.catalogue.OwnedElements.Add(this.replica);
        }

        [Test]
        [Breaks("DCON_04")]
        public void Verify_that_a_replica_without_a_collection_breaks_DCON_04()
        {
            this.replica.Origin = null;

            var both = new CatalogElement { Id = "both", Name = "Valve", Kind = CatalogElementKind.REC_RPL };
            this.catalogue.OwnedElements.Add(both);

            var results = RuleRunner.Run("DCON_04", this.catalogue);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.replica, both }));
                Assert.That(results[0].Message, Is.EqualTo("Catalog Element 'Pump 1' (RPL) has no collection (REC) it was made from."));
                Assert.That(results[0].Severity, Is.EqualTo(Severity.Warning));
            });
        }

        [Test]
        [Meets("DCON_04")]
        public void Verify_that_a_replica_with_its_collection_meets_DCON_04()
        {
            Assert.That(RuleRunner.Run("DCON_04", this.catalogue), Is.Empty);
        }

        [Test]
        [Breaks("DCON_05")]
        public void Verify_that_a_collection_without_a_replica_breaks_DCON_05()
        {
            this.replica.Origin = null;

            var unset = new CatalogElement { Id = "unset", Name = "Default", Kind = null };
            this.catalogue.OwnedElements.Add(unset);

            var results = RuleRunner.Run("DCON_05", this.catalogue);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.collection, unset }));
                Assert.That(results[0].Message, Is.EqualTo("Catalog Element 'Pump' (REC) has no replica."));
            });
        }

        [Test]
        [Meets("DCON_05")]
        public void Verify_that_a_collection_with_a_replica_meets_DCON_05()
        {
            Assert.That(RuleRunner.Run("DCON_05", this.catalogue), Is.Empty);
        }

        [Test]
        [Breaks("DCON_06")]
        public void Verify_that_a_replicated_collection_without_a_replica_breaks_DCON_06()
        {
            this.replica.Kind = CatalogElementKind.REC_RPL;

            Assert.That(RuleRunner.Run("DCON_06", this.catalogue).Select(result => result.Element), Is.EqualTo(new[] { this.replica }));
        }

        [Test]
        [Meets("DCON_06")]
        public void Verify_that_a_replicated_collection_with_a_replica_meets_DCON_06()
        {
            this.replica.Kind = CatalogElementKind.REC_RPL;
            this.catalogue.OwnedElements.Add(new CatalogElement { Id = "second", Kind = CatalogElementKind.RPL, Origin = this.replica });

            Assert.That(RuleRunner.Run("DCON_06", this.catalogue), Is.Empty);
        }

        [Test]
        [Breaks("DCON_07")]
        public void Verify_that_a_replica_link_to_the_element_of_its_collection_breaks_DCON_07()
        {
            var component = new LogicalComponent { Id = "component", Name = "Motor" };
            var link = this.AddLinks(component, component);

            var results = RuleRunner.Run("DCON_07", this.catalogue);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { link }));
                Assert.That(results[0].Message, Is.EqualTo("Catalog Element 'Pump 1' refers to Logical Component 'Motor', which the collection (REC) it was made from refers to as well."));
                Assert.That(results[0].Severity, Is.EqualTo(Severity.Error));
            });
        }

        [Test]
        [Meets("DCON_07")]
        public void Verify_that_a_replica_link_to_its_own_element_meets_DCON_07()
        {
            this.AddLinks(new LogicalComponent { Id = "original" }, new LogicalComponent { Id = "copy" });
            this.replica.OwnedLinks.Add(new CatalogElementLink { Id = "loose", Source = this.replica });

            Assert.That(RuleRunner.Run("DCON_07", this.catalogue), Is.Empty);
        }

        /// <summary>
        /// Gives the collection a link to an element, and the replica a link that was made from it.
        /// </summary>
        /// <param name="original">the element of the collection</param>
        /// <param name="copy">the element of the replica</param>
        /// <returns>the link of the replica</returns>
        private CatalogElementLink AddLinks(LogicalComponent original, LogicalComponent copy)
        {
            var originalLink = new CatalogElementLink { Id = "link of rec", Source = this.collection, Target = original };
            this.collection.OwnedLinks.Add(originalLink);

            var copyLink = new CatalogElementLink { Id = "link of rpl", Source = this.replica, Target = copy, Origin = originalLink };
            this.replica.OwnedLinks.Add(copyLink);

            return copyLink;
        }
    }
}
