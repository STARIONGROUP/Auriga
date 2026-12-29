// ------------------------------------------------------------------------------------------------
// <copyright file="CapellamodellerDerivedExtensionsTestFixture.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Extensions.Tests
{
    using Auriga.Model.Capellamodeller;
    using Auriga.Model.Ctx;
    using Auriga.Model.Epbs;
    using Auriga.Model.La;
    using Auriga.Model.Oa;
    using Auriga.Model.Pa;

    using NUnit.Framework;

    /// <summary>
    /// Tests the derived features of the package <c>capellamodeller</c>.
    /// </summary>
    [TestFixture]
    public class CapellamodellerDerivedExtensionsTestFixture
    {
        [Test]
        public void Verify_that_the_architectures_of_a_system_engineering_are_found_by_kind()
        {
            var engineering = new SystemEngineering { Id = "engineering" };
            var operational = new OperationalAnalysis { Id = "operational" };
            var system = new SystemAnalysis { Id = "system" };
            var logical = new LogicalArchitecture { Id = "logical" };
            var secondLogical = new LogicalArchitecture { Id = "secondLogical" };
            var physical = new PhysicalArchitecture { Id = "physical" };
            var epbs = new EPBSArchitecture { Id = "epbs" };
            engineering.OwnedArchitectures.Add(operational);
            engineering.OwnedArchitectures.Add(system);
            engineering.OwnedArchitectures.Add(logical);
            engineering.OwnedArchitectures.Add(physical);
            engineering.OwnedArchitectures.Add(epbs);
            engineering.OwnedArchitectures.Add(secondLogical);

            var index = ModelIndex.Create(engineering);

            Assert.Multiple(() =>
            {
                Assert.That(engineering.QueryContainedOperationalAnalysis(index), Is.EqualTo(new[] { operational }));
                Assert.That(engineering.QueryContainedSystemAnalysis(index), Is.EqualTo(new[] { system }));
                Assert.That(engineering.QueryContainedLogicalArchitectures(index), Is.EqualTo(new[] { logical, secondLogical }));
                Assert.That(engineering.QueryContainedPhysicalArchitectures(index), Is.EqualTo(new[] { physical }));
                Assert.That(engineering.QueryContainedEPBSArchitectures(index), Is.EqualTo(new[] { epbs }));
            });
        }

        [Test]
        public void Verify_that_a_system_engineering_without_architectures_gives_none()
        {
            var engineering = new SystemEngineering { Id = "engineering" };

            var index = ModelIndex.Create(engineering);

            Assert.Multiple(() =>
            {
                Assert.That(engineering.QueryContainedOperationalAnalysis(index), Is.Empty);
                Assert.That(engineering.QueryContainedSystemAnalysis(index), Is.Empty);
                Assert.That(engineering.QueryContainedLogicalArchitectures(index), Is.Empty);
                Assert.That(engineering.QueryContainedPhysicalArchitectures(index), Is.Empty);
                Assert.That(engineering.QueryContainedEPBSArchitectures(index), Is.Empty);
            });
        }

        [Test]
        public void Verify_that_a_system_engineering_has_no_shared_packages()
        {
            // A shared package is not an architecture, so the architectures of a system engineering never
            // hold one: Capella gives nothing here either.
            var engineering = new SystemEngineering { Id = "engineering" };
            engineering.OwnedArchitectures.Add(new LogicalArchitecture { Id = "logical" });

            var index = ModelIndex.Create(engineering);

            Assert.That(engineering.QueryContainedSharedPkgs(index), Is.Empty);
        }
    }
}
