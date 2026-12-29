// ------------------------------------------------------------------------------------------------
// <copyright file="ComponentCompositionRulesTestFixture.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Tests.Rules.ComponentsB
{
    using System.Linq;

    using Auriga.Core;
    using Auriga.Model.Ctx;
    using Auriga.Model.Oa;
    using Auriga.Model.Pa;

    using NUnit.Framework;

    /// <summary>
    /// Tests the checks on how components are composed, of the category
    /// <c>design/well-formedness/components</c>.
    /// </summary>
    [TestFixture]
    public class ComponentCompositionRulesTestFixture : ComponentsBTestFixture
    {
        [Test]
        [Breaks("DWF_DC_36")]
        public void Verify_that_an_operational_actor_with_an_entity_in_it_breaks_DWF_DC_36()
        {
            var actor = this.AddEntity("Crew", actor: true);
            actor.OwnedEntities.Add(new Entity { Id = "Pilot", Name = "Pilot" });

            var results = RuleRunner.Run("DWF_DC_36", this.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { actor }));
                Assert.That(results[0].Message, Is.EqualTo("Entity 'Crew' is an operational actor and is decomposed: it holds no component, part or package of components."));
                Assert.That(results[0].Severity, Is.EqualTo(Severity.Error));
            });
        }

        [Test]
        [Breaks("DWF_DC_36")]
        public void Verify_that_a_human_component_with_a_part_or_a_package_breaks_DWF_DC_36()
        {
            var withPart = this.AddLogicalComponent("Operator");
            withPart.Human = true;
            withPart.OwnedFeatures.Add(NewPart(this.AddLogicalComponent("Tool")));

            var withPackage = this.AddPhysicalComponent("Technician", PhysicalComponentNature.NODE, actor: true);
            withPackage.Human = true;
            withPackage.OwnedPhysicalComponentPkgs.Add(new PhysicalComponentPkg { Id = "empty", Name = "Empty" });

            var results = RuleRunner.Run("DWF_DC_36", this.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new IAurigaElement[] { withPart, withPackage }));
                Assert.That(results[0].Message, Is.EqualTo("Logical Component 'Operator' is human and is decomposed: it holds no component, part or package of components."));
            });
        }

        [Test]
        [Meets("DWF_DC_36")]
        public void Verify_that_components_that_may_be_decomposed_or_are_not_decomposed_meet_DWF_DC_36()
        {
            this.AddEntity("Organisation", human: true).OwnedEntities.Add(new Entity { Id = "Unit", Name = "Unit" });
            this.AddEntity("Pilot", actor: true, human: true);
            this.AddLogicalComponent("Operator").Human = true;
            AddLogicalComponent(this.AddLogicalComponent("Controller"), "Channel");

            Assert.That(RuleRunner.Run("DWF_DC_36", this.Project), Is.Empty);
        }

        [Test]
        [Breaks("DWF_DC_37")]
        public void Verify_that_a_system_with_a_component_in_it_breaks_DWF_DC_37()
        {
            var system = this.AddSystemComponent("System");
            system.OwnedSystemComponents.Add(new SystemComponent { Id = "Sub", Name = "Sub" });

            var results = RuleRunner.Run("DWF_DC_37", this.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { system }));
                Assert.That(results[0].Message, Is.EqualTo("System Component 'System' is the system of the system analysis and is decomposed: the system is one component at this level."));
            });
        }

        [Test]
        [Breaks("DWF_DC_37")]
        public void Verify_that_a_system_with_a_component_in_a_package_breaks_DWF_DC_37()
        {
            var system = this.AddSystemComponent("System");
            var package = new SystemComponentPkg { Id = "package", Name = "Package" };
            package.OwnedSystemComponents.Add(new SystemComponent { Id = "Sub", Name = "Sub" });
            system.OwnedSystemComponentPkgs.Add(package);

            Assert.That(RuleRunner.Run("DWF_DC_37", this.Project).Select(result => result.Element), Is.EqualTo(new[] { system }));
        }

        [Test]
        [Breaks("DWF_DC_37")]
        public void Verify_that_a_system_with_a_part_breaks_DWF_DC_37()
        {
            var system = this.AddSystemComponent("System");
            system.OwnedFeatures.Add(NewPart(this.AddSystemComponent("User", actor: true)));

            Assert.That(RuleRunner.Run("DWF_DC_37", this.Project).Select(result => result.Element), Is.EqualTo(new[] { system }));
        }

        [Test]
        [Meets("DWF_DC_37")]
        public void Verify_that_a_system_that_is_not_decomposed_meets_DWF_DC_37()
        {
            var system = this.AddSystemComponent("System");
            system.OwnedSystemComponentPkgs.Add(new SystemComponentPkg { Id = "package", Name = "Package" });
            this.AddSystemComponent("User", actor: true).OwnedSystemComponents.Add(new SystemComponent { Id = "Hand", Name = "Hand" });

            Assert.That(RuleRunner.Run("DWF_DC_37", this.Project), Is.Empty);
        }

        [Test]
        [Breaks("DWF_DC_38")]
        public void Verify_that_an_architecture_with_two_root_components_breaks_DWF_DC_38()
        {
            var first = this.AddLogicalComponent("First");
            var second = this.AddLogicalComponent("Second");

            var results = RuleRunner.Run("DWF_DC_38", this.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.Logical }));
                Assert.That(results[0].Message, Is.EqualTo("Logical Architecture 'Logical Architecture' has 2 root components: an architecture has exactly one."));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new IAurigaElement[] { first, second }));
            });
        }

        [Test]
        [Breaks("DWF_DC_38")]
        public void Verify_that_an_architecture_with_actors_only_breaks_DWF_DC_38()
        {
            this.AddSystemComponent("User", actor: true);

            var results = RuleRunner.Run("DWF_DC_38", this.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.SystemAnalysis }));
                Assert.That(results[0].Message, Is.EqualTo("System Analysis 'System Analysis' has no root component: an architecture has exactly one."));
            });
        }

        [Test]
        [Meets("DWF_DC_38")]
        public void Verify_that_architectures_with_one_root_component_or_no_component_meet_DWF_DC_38()
        {
            this.AddSystemComponent("System");
            this.AddSystemComponent("User", actor: true);
            this.AddPhysicalComponent("Physical System", null);
            this.AddEntity("Crew");
            this.AddEntity("Staff");

            Assert.That(RuleRunner.Run("DWF_DC_38", this.Project), Is.Empty);
        }

        [Test]
        [Breaks("DWF_DC_40")]
        public void Verify_that_a_human_entity_that_is_not_an_actor_breaks_DWF_DC_40()
        {
            var entity = this.AddEntity("Organisation", human: true);

            var results = RuleRunner.Run("DWF_DC_40", this.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { entity }));
                Assert.That(results[0].Message, Is.EqualTo("Entity 'Organisation' is human and is not an actor: only an operational actor is human."));
            });
        }

        [Test]
        [Meets("DWF_DC_40")]
        public void Verify_that_entities_that_are_not_human_and_human_actors_meet_DWF_DC_40()
        {
            this.AddEntity("Organisation");
            this.AddEntity("Pilot", actor: true, human: true);
            this.AddLogicalComponent("Operator").Human = true;

            Assert.That(RuleRunner.Run("DWF_DC_40", this.Project), Is.Empty);
        }

        [Test]
        [Breaks("DWF_DC_41")]
        public void Verify_that_an_operational_actor_that_is_not_human_breaks_DWF_DC_41()
        {
            var actor = this.AddEntity("Robot", actor: true);

            var results = RuleRunner.Run("DWF_DC_41", this.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { actor }));
                Assert.That(results[0].Message, Is.EqualTo("Entity 'Robot' is an operational actor and is not human."));
            });
        }

        [Test]
        [Meets("DWF_DC_41")]
        public void Verify_that_human_actors_and_other_components_meet_DWF_DC_41()
        {
            this.AddEntity("Pilot", actor: true, human: true);
            this.AddEntity("Organisation");
            this.AddSystemComponent("Device", actor: true);

            Assert.That(RuleRunner.Run("DWF_DC_41", this.Project), Is.Empty);
        }

        [Test]
        [Breaks("DWF_DC_42")]
        public void Verify_that_a_component_without_a_part_breaks_DWF_DC_42()
        {
            this.AddLogicalComponent("Used");
            var unused = new Entity { Id = "Unused", Name = "Unused" };
            this.Entities.OwnedEntities.Add(unused);

            var results = RuleRunner.Run("DWF_DC_42", this.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { unused }));
                Assert.That(results[0].Message, Is.EqualTo("Entity 'Unused' has no part that stands for it."));
            });
        }

        [Test]
        [Meets("DWF_DC_42")]
        public void Verify_that_components_with_a_part_meet_DWF_DC_42()
        {
            AddLogicalComponent(this.AddLogicalComponent("Controller"), "Channel");
            this.AddPhysicalComponent("Board", PhysicalComponentNature.NODE);

            Assert.That(RuleRunner.Run("DWF_DC_42", this.Project), Is.Empty);
        }
    }
}
