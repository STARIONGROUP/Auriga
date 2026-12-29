// ------------------------------------------------------------------------------------------------
// <copyright file="EpbsDerivedExtensionsTestFixture.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Extensions.Tests
{
    using Auriga.Core;
    using Auriga.Model.Cs;
    using Auriga.Model.Ctx;
    using Auriga.Model.Epbs;
    using Auriga.Model.La;
    using Auriga.Model.Pa;

    using NUnit.Framework;

    /// <summary>
    /// Tests the derived features of the package <c>epbs</c>.
    /// </summary>
    [TestFixture]
    public class EpbsDerivedExtensionsTestFixture
    {
        [Test]
        public void Verify_that_the_physical_artifacts_of_a_configuration_item_are_found()
        {
            var item = new ConfigurationItem { Id = "item" };
            var other = new ConfigurationItem { Id = "other" };
            var root = new PhysicalComponent { Id = "root" };
            var port = new PhysicalPort { Id = "port" };
            var link = new PhysicalLink { Id = "link" };
            var portRealization = new PhysicalArtifactRealization { Id = "portRealization", SourceElement = item, TargetElement = port };
            var linkRealization = new PhysicalArtifactRealization { Id = "linkRealization", SourceElement = item, TargetElement = link };
            item.OwnedPhysicalArtifactRealizations.Add(portRealization);
            item.OwnedPhysicalArtifactRealizations.Add(linkRealization);
            root.OwnedFeatures.Add(port);
            root.OwnedPhysicalLinks.Add(link);

            var index = ModelIndex.Create(new IAurigaElement[] { item, other, root });

            Assert.Multiple(() =>
            {
                Assert.That(item.QueryAllocatedPhysicalArtifacts(index), Is.EqualTo(new IAbstractPhysicalArtifact[] { port, link }));
                Assert.That(other.QueryAllocatedPhysicalArtifacts(index), Is.Empty);
                Assert.That(portRealization.QueryRealizedPhysicalArtifact(index), Is.SameAs(port));
                Assert.That(portRealization.QueryRealizingConfigurationItem(index), Is.SameAs(item));
                Assert.That(new PhysicalArtifactRealization().QueryRealizedPhysicalArtifact(index), Is.Null);
                Assert.That(new PhysicalArtifactRealization().QueryRealizingConfigurationItem(index), Is.Null);
            });
        }

        [Test]
        public void Verify_that_the_physical_architectures_of_an_epbs_architecture_are_found()
        {
            var physical = new PhysicalArchitecture { Id = "physical" };
            var epbs = new EPBSArchitecture { Id = "epbs" };
            var other = new EPBSArchitecture { Id = "other" };
            var realization = new PhysicalArchitectureRealization { Id = "realization", SourceElement = epbs, TargetElement = physical };
            epbs.OwnedPhysicalArchitectureRealizations.Add(realization);

            var index = ModelIndex.Create(new IAurigaElement[] { physical, epbs, other });

            Assert.Multiple(() =>
            {
                Assert.That(epbs.QueryAllocatedPhysicalArchitectureRealizations(index), Is.EqualTo(new[] { realization }));
                Assert.That(other.QueryAllocatedPhysicalArchitectureRealizations(index), Is.Empty);
                Assert.That(epbs.QueryAllocatedPhysicalArchitectures(index), Is.EqualTo(new[] { physical }));
                Assert.That(other.QueryAllocatedPhysicalArchitectures(index), Is.Empty);
            });
        }

        [Test]
        public void Verify_that_the_package_of_capability_realizations_of_an_epbs_architecture_is_found()
        {
            var package = new CapabilityRealizationPkg { Id = "package" };
            var epbs = new EPBSArchitecture { Id = "epbs", OwnedAbstractCapabilityPkg = package };
            var wrong = new EPBSArchitecture { Id = "wrong", OwnedAbstractCapabilityPkg = new CapabilityPkg { Id = "capabilities" } };

            var index = ModelIndex.Create(new IAurigaElement[] { epbs, wrong });

            Assert.Multiple(() =>
            {
                Assert.That(epbs.QueryContainedCapabilityRealizationPkg(index), Is.SameAs(package));
                Assert.That(wrong.QueryContainedCapabilityRealizationPkg(index), Is.Null);
                Assert.That(new EPBSArchitecture().QueryContainedCapabilityRealizationPkg(index), Is.Null);
            });
        }
    }
}
