// ------------------------------------------------------------------------------------------------
// <copyright file="UseCaseRulesTestFixture.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Tests.Rules.DesignMisc
{
    using System.Linq;

    using Auriga.Core;
    using Auriga.Model.Capellamodeller;
    using Auriga.Model.Ctx;
    using Auriga.Model.Epbs;
    using Auriga.Model.Interaction;
    using Auriga.Model.La;
    using Auriga.Model.Oa;

    using NUnit.Framework;

    /// <summary>
    /// Tests the checks of the category <c>design/well-formedness/use_cases</c>. Each rule has a test with a
    /// model that breaks it, and one with a model the rule applies to and that meets it.
    /// </summary>
    [TestFixture]
    public class UseCaseRulesTestFixture
    {
        private SystemEngineering engineering = null!;

        private OperationalCapability operationalCapability = null!;

        private Capability capability = null!;

        private CapabilityRealization realization = null!;

        private CapabilityRealization itemRealization = null!;

        [SetUp]
        public void SetUp()
        {
            this.operationalCapability = new OperationalCapability { Id = "oc", Name = "Travel" };
            this.capability = new Capability { Id = "capability", Name = "Drive" };
            this.realization = new CapabilityRealization { Id = "realization", Name = "Drive on roads" };
            this.itemRealization = new CapabilityRealization { Id = "item realization", Name = "Deliver" };

            var operationalCapabilities = new OperationalCapabilityPkg { Id = "ocs" };
            operationalCapabilities.OwnedOperationalCapabilities.Add(this.operationalCapability);

            var capabilities = new CapabilityPkg { Id = "capabilities" };
            capabilities.OwnedCapabilities.Add(this.capability);

            var realizations = new CapabilityRealizationPkg { Id = "realizations" };
            realizations.OwnedCapabilityRealizations.Add(this.realization);

            var itemRealizations = new CapabilityRealizationPkg { Id = "item realizations" };
            itemRealizations.OwnedCapabilityRealizations.Add(this.itemRealization);

            this.engineering = new SystemEngineering { Id = "engineering" };
            this.engineering.OwnedArchitectures.Add(new OperationalAnalysis { Id = "oa", OwnedAbstractCapabilityPkg = operationalCapabilities });
            this.engineering.OwnedArchitectures.Add(new SystemAnalysis { Id = "sa", OwnedAbstractCapabilityPkg = capabilities });
            this.engineering.OwnedArchitectures.Add(new LogicalArchitecture { Id = "la", OwnedAbstractCapabilityPkg = realizations });
            this.engineering.OwnedArchitectures.Add(new EPBSArchitecture { Id = "epbs", OwnedAbstractCapabilityPkg = itemRealizations });
        }

        [Test]
        [Breaks("DWF_UC_01")]
        public void Verify_that_a_capability_realization_in_the_system_analysis_breaks_DWF_UC_01()
        {
            var misplaced = new CapabilityRealization { Id = "misplaced", Name = "Fly" };
            var nested = new CapabilityRealizationPkg { Id = "nested" };
            nested.OwnedCapabilityRealizations.Add(misplaced);

            var analysis = new SystemAnalysis { Id = "other sa", OwnedAbstractCapabilityPkg = nested };
            this.engineering.OwnedArchitectures.Add(analysis);

            var results = RuleRunner.Run("DWF_UC_01", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { misplaced }));
                Assert.That(results[0].Message, Is.EqualTo("Capability Realization 'Fly' is not in the logical architecture, the physical architecture or the EPBS."));
                Assert.That(results[0].Severity, Is.EqualTo(Severity.Error));
            });
        }

        [Test]
        [Meets("DWF_UC_01")]
        public void Verify_that_a_capability_realization_in_a_design_level_meets_DWF_UC_01()
        {
            Assert.That(RuleRunner.Run("DWF_UC_01", this.engineering), Is.Empty);
        }

        [Test]
        [Breaks("DWF_UC_02")]
        public void Verify_that_a_capability_that_is_not_realized_breaks_DWF_UC_02()
        {
            var results = RuleRunner.Run("DWF_UC_02", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new IAurigaElement[] { this.operationalCapability, this.capability, this.realization }));
                Assert.That(results[0].Message, Is.EqualTo("Operational Capability 'Travel' is not realized by a capability."));
                Assert.That(results[1].Message, Is.EqualTo("Capability 'Drive' is not realized by a capability realization."));
                Assert.That(results[2].Message, Is.EqualTo("Capability Realization 'Drive on roads' is not realized by a capability realization."));
                Assert.That(results[0].Severity, Is.EqualTo(Severity.Warning));
            });
        }

        [Test]
        [Meets("DWF_UC_02")]
        public void Verify_that_a_capability_that_is_realized_or_in_the_EPBS_meets_DWF_UC_02()
        {
            this.capability.OwnedAbstractCapabilityRealizations.Add(new AbstractCapabilityRealization { Id = "r1", SourceElement = this.capability, TargetElement = this.operationalCapability });
            this.realization.OwnedAbstractCapabilityRealizations.Add(new AbstractCapabilityRealization { Id = "r2", SourceElement = this.realization, TargetElement = this.capability });
            this.itemRealization.OwnedAbstractCapabilityRealizations.Add(new AbstractCapabilityRealization { Id = "r3", SourceElement = this.itemRealization, TargetElement = this.realization });

            Assert.That(RuleRunner.Run("DWF_UC_02", this.engineering), Is.Empty);
        }
    }
}
