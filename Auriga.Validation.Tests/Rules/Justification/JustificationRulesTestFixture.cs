// ------------------------------------------------------------------------------------------------
// <copyright file="JustificationRulesTestFixture.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Tests.Rules.Justification
{
    using System.Linq;

    using Auriga.Model.Ctx;
    using Auriga.Model.Epbs;
    using Auriga.Model.La;
    using Auriga.Model.Pa;

    using NUnit.Framework;

    /// <summary>
    /// Tests the checks of the categories under <c>transition/justification</c> that are about an
    /// architecture as a whole. Each rule has a test with a model that breaks it, and one with a model the
    /// rule applies to and that meets it.
    /// </summary>
    [TestFixture]
    public class JustificationRulesTestFixture
    {
        private JustificationModel model = null!;

        [SetUp]
        public void SetUp()
        {
            this.model = new JustificationModel();
        }

        [Test]
        [Breaks("TJ_EPBS_01")]
        public void Verify_that_a_physical_architecture_realized_by_another_level_breaks_TJ_EPBS_01()
        {
            this.model.Breakdown.OwnedPhysicalArchitectureRealizations.Add(new PhysicalArchitectureRealization { Id = "r", SourceElement = this.model.Logical, TargetElement = this.model.Physical });

            var results = RuleRunner.Run("TJ_EPBS_01", this.model.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.model.Physical }));
                Assert.That(results[0].Message, Is.EqualTo("Physical Architecture 'Physical Architecture' is realized by something that is not an EPBS architecture."));
                Assert.That(results[0].Severity, Is.EqualTo(Severity.Error));
            });
        }

        [Test]
        [Meets("TJ_EPBS_01")]
        public void Verify_that_a_physical_architecture_realized_by_the_breakdown_meets_TJ_EPBS_01()
        {
            this.model.Breakdown.OwnedPhysicalArchitectureRealizations.Add(new PhysicalArchitectureRealization { Id = "r", SourceElement = this.model.Breakdown, TargetElement = this.model.Physical });

            Assert.That(RuleRunner.Run("TJ_EPBS_01", this.model.Project), Is.Empty);
        }

        [Test]
        [Breaks("TJ_EPBS_04")]
        public void Verify_that_a_breakdown_without_realization_breaks_TJ_EPBS_04()
        {
            var results = RuleRunner.Run("TJ_EPBS_04", this.model.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.model.Breakdown }));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new[] { this.model.Physical }));
            });
        }

        [Test]
        [Meets("TJ_EPBS_04")]
        public void Verify_that_a_breakdown_with_a_realization_meets_TJ_EPBS_04()
        {
            this.model.Breakdown.OwnedPhysicalArchitectureRealizations.Add(new PhysicalArchitectureRealization { Id = "r", SourceElement = this.model.Breakdown, TargetElement = this.model.Physical });

            Assert.That(RuleRunner.Run("TJ_EPBS_04", this.model.Project), Is.Empty);
        }

        [Test]
        public void Verify_that_TJ_EPBS_04_reports_nothing_without_a_physical_architecture()
        {
            this.model.Engineering.OwnedArchitectures.Remove(this.model.Physical);

            Assert.That(RuleRunner.Run("TJ_EPBS_04", this.model.Project), Is.Empty);
        }

        [Test]
        [Breaks("TJ_LA_05")]
        public void Verify_that_a_system_analysis_realized_by_another_level_breaks_TJ_LA_05()
        {
            this.model.Logical.OwnedSystemAnalysisRealizations.Add(new SystemAnalysisRealization { Id = "r", SourceElement = this.model.Physical, TargetElement = this.model.Analysis });

            Assert.That(RuleRunner.Run("TJ_LA_05", this.model.Project).Select(result => result.Element), Is.EqualTo(new[] { this.model.Analysis }));
        }

        [Test]
        [Meets("TJ_LA_05")]
        public void Verify_that_a_system_analysis_realized_by_the_logical_architecture_meets_TJ_LA_05()
        {
            this.model.Logical.OwnedSystemAnalysisRealizations.Add(new SystemAnalysisRealization { Id = "r", SourceElement = this.model.Logical, TargetElement = this.model.Analysis });

            Assert.That(RuleRunner.Run("TJ_LA_05", this.model.Project), Is.Empty);
        }

        [Test]
        [Breaks("TJ_LA_07")]
        public void Verify_that_a_logical_architecture_without_realization_breaks_TJ_LA_07()
        {
            var results = RuleRunner.Run("TJ_LA_07", this.model.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.model.Logical }));
                Assert.That(results[0].Message, Is.EqualTo("Logical Architecture 'Logical Architecture' does not realize System Analysis 'System Analysis'."));
            });
        }

        [Test]
        [Meets("TJ_LA_07")]
        public void Verify_that_a_logical_architecture_with_a_realization_meets_TJ_LA_07()
        {
            this.model.Logical.OwnedSystemAnalysisRealizations.Add(new SystemAnalysisRealization { Id = "r", SourceElement = this.model.Logical, TargetElement = this.model.Analysis });

            Assert.That(RuleRunner.Run("TJ_LA_07", this.model.Project), Is.Empty);
        }

        [Test]
        public void Verify_that_the_realization_rules_report_nothing_for_an_architecture_outside_a_project()
        {
            this.model.Project.OwnedModelRoots.Remove(this.model.Engineering);

            Assert.Multiple(() =>
            {
                Assert.That(RuleRunner.Run("TJ_LA_07", this.model.Engineering), Is.Empty);
                Assert.That(RuleRunner.Run("TJ_PA_12", this.model.Engineering), Is.Empty);
                Assert.That(RuleRunner.Run("TJ_SA_04", this.model.Engineering), Is.Empty);
                Assert.That(RuleRunner.Run("TJ_EPBS_04", this.model.Engineering), Is.Empty);
            });
        }

        [Test]
        [Breaks("TJ_PA_12")]
        public void Verify_that_a_physical_architecture_without_realization_breaks_TJ_PA_12()
        {
            this.model.Engineering.OwnedArchitectures.Remove(this.model.Logical);

            var results = RuleRunner.Run("TJ_PA_12", this.model.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.model.Physical }));
                Assert.That(results[0].Message, Is.EqualTo("Physical Architecture 'Physical Architecture' does not realize the logical architecture."));
            });
        }

        [Test]
        [Meets("TJ_PA_12")]
        public void Verify_that_a_physical_architecture_with_a_realization_meets_TJ_PA_12()
        {
            this.model.Physical.OwnedLogicalArchitectureRealizations.Add(new LogicalArchitectureRealization { Id = "r", SourceElement = this.model.Physical, TargetElement = this.model.Logical });

            Assert.That(RuleRunner.Run("TJ_PA_12", this.model.Project), Is.Empty);
        }

        [Test]
        [Breaks("TJ_SA_04")]
        public void Verify_that_a_system_analysis_without_realization_breaks_TJ_SA_04()
        {
            var withOperationalAnalysis = RuleRunner.Run("TJ_SA_04", this.model.Project);

            this.model.Engineering.OwnedArchitectures.Remove(this.model.Operational);
            var withoutOperationalAnalysis = RuleRunner.Run("TJ_SA_04", this.model.Project);

            Assert.Multiple(() =>
            {
                Assert.That(withOperationalAnalysis.Select(result => result.Element), Is.EqualTo(new[] { this.model.Analysis }));
                Assert.That(withOperationalAnalysis[0].RelatedElements, Is.EqualTo(new[] { this.model.Operational }));
                Assert.That(withoutOperationalAnalysis.Select(result => result.Element), Is.EqualTo(new[] { this.model.Analysis }));
                Assert.That(withoutOperationalAnalysis[0].Message, Is.EqualTo("System Analysis 'System Analysis' does not realize an operational analysis."));
            });
        }

        [Test]
        [Meets("TJ_SA_04")]
        public void Verify_that_a_system_analysis_with_a_realization_meets_TJ_SA_04()
        {
            this.model.Analysis.OwnedOperationalAnalysisRealizations.Add(new OperationalAnalysisRealization { Id = "r", SourceElement = this.model.Analysis, TargetElement = this.model.Operational });

            Assert.That(RuleRunner.Run("TJ_SA_04", this.model.Project), Is.Empty);
        }
    }
}
