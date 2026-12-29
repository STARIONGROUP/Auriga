// ------------------------------------------------------------------------------------------------
// <copyright file="ReDerivedExtensionsTestFixture.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Extensions.Tests
{
    using Auriga.Model.Information;
    using Auriga.Model.Re;

    using NUnit.Framework;

    /// <summary>
    /// Tests the derived features of the package <c>re</c>.
    /// </summary>
    [TestFixture]
    public class ReDerivedExtensionsTestFixture
    {
        [Test]
        public void Verify_that_the_elements_of_a_catalog_element_are_found()
        {
            var catalog = new RecCatalog { Id = "catalog" };
            var element = new CatalogElement { Id = "element" };
            var empty = new CatalogElement { Id = "empty" };
            var first = new Class { Id = "first" };
            var second = new Class { Id = "second" };
            catalog.OwnedElements.Add(element);
            catalog.OwnedElements.Add(empty);
            element.OwnedLinks.Add(new CatalogElementLink { Id = "firstLink", Target = first });
            element.OwnedLinks.Add(new CatalogElementLink { Id = "noTarget" });
            element.OwnedLinks.Add(new CatalogElementLink { Id = "secondLink", Target = second });

            var index = ModelIndex.Create(catalog);

            Assert.Multiple(() =>
            {
                Assert.That(element.QueryReferencedElements(index), Is.EqualTo(new object[] { first, second }));
                Assert.That(empty.QueryReferencedElements(index), Is.Empty);
            });
        }

        [Test]
        public void Verify_that_the_replicas_of_a_catalog_element_are_found()
        {
            var catalog = new RecCatalog { Id = "catalog" };
            var origin = new CatalogElement { Id = "origin" };
            var first = new CatalogElement { Id = "first", Origin = origin };
            var second = new CatalogElement { Id = "second", Origin = origin };
            catalog.OwnedElements.Add(origin);
            catalog.OwnedElements.Add(first);
            catalog.OwnedElements.Add(second);

            var index = ModelIndex.Create(catalog);

            Assert.Multiple(() =>
            {
                Assert.That(origin.QueryReplicatedElements(index), Is.EqualTo(new[] { first, second }));
                Assert.That(first.QueryReplicatedElements(index), Is.Empty);
            });
        }
    }
}
