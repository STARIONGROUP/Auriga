// ------------------------------------------------------------------------------------------------
// <copyright file="ComponentRulesTestFixture.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Tests.Rules.ComponentsA
{
    using System.Linq;

    using Auriga.Core;
    using Auriga.Model.Capellacore;
    using Auriga.Model.La;
    using Auriga.Model.Pa;

    using NUnit.Framework;

    /// <summary>
    /// Tests the checks on a component of the category <c>design/well-formedness/components</c>.
    /// </summary>
    [TestFixture]
    public class ComponentRulesTestFixture : ComponentsATestFixture
    {
        [Test]
        [Breaks("DWF_DC_01")]
        public void Verify_that_two_components_with_a_part_of_each_other_break_DWF_DC_01()
        {
            var first = this.AddLogicalComponent("A");
            var second = this.AddLogicalComponent("B");
            AddPart(first, second);
            var back = AddPart(second, first);

            var results = RuleRunner.Run("DWF_DC_01", this.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { first, second }));
                Assert.That(results[0].Message, Is.EqualTo("The parts of Logical Component 'A' form a cycle: Logical Component 'A' contains, directly or deeper, a part typed by Logical Component 'B', and Logical Component 'B' contains Part 'A', which is typed by Logical Component 'A'."));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new IAurigaElement[] { second, back }));
                Assert.That(results[0].Severity, Is.EqualTo(Severity.Error));
            });
        }

        [Test]
        [Breaks("DWF_DC_01")]
        public void Verify_that_a_cycle_deeper_down_breaks_DWF_DC_01_for_every_component_above_it()
        {
            var top = this.AddLogicalComponent("Top");
            var middle = this.AddLogicalComponent("Middle");
            var bottom = this.AddLogicalComponent("Bottom");
            AddPart(top, middle);
            AddPart(middle, bottom);
            AddPart(bottom, middle);

            Assert.That(RuleRunner.Run("DWF_DC_01", this.Project).Select(result => result.Element), Is.EqualTo(new[] { top, middle, bottom }));
        }

        [Test]
        [Meets("DWF_DC_01")]
        public void Verify_that_parts_without_a_cycle_meet_DWF_DC_01()
        {
            var first = this.AddLogicalComponent("A");
            var second = this.AddLogicalComponent(first, "B");
            this.AddLogicalComponent(second, "C");
            AddPart(first, null);

            Assert.That(RuleRunner.Run("DWF_DC_01", this.Project), Is.Empty);
        }

        [Test]
        [Breaks("DWF_DC_06")]
        public void Verify_that_a_part_typed_by_a_component_of_another_level_breaks_DWF_DC_06()
        {
            var component = this.AddLogicalComponent("A");
            var node = this.AddPhysicalComponent("Node", PhysicalComponentNature.NODE);
            AddPart(component, this.AddLogicalComponent("B"));
            var part = AddPart(component, node);
            AddPart(component, node, "second");

            var results = RuleRunner.Run("DWF_DC_06", this.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results, Has.Count.EqualTo(1), "only the first such part is reported");
                Assert.That(results[0].Element, Is.SameAs(component));
                Assert.That(results[0].Message, Is.EqualTo("Part 'Node' of Logical Component 'A' is typed by Physical Component 'Node', which is not of the same engineering level."));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new IAurigaElement[] { part, node }));
            });
        }

        [Test]
        [Meets("DWF_DC_06")]
        public void Verify_that_parts_typed_by_components_of_the_same_level_meet_DWF_DC_06()
        {
            var component = this.AddLogicalComponent("A");
            this.AddLogicalComponent(component, "B");
            AddPart(component, null);

            var node = this.AddPhysicalComponent("Node", PhysicalComponentNature.NODE);
            AddPhysicalComponent(node, "Board", PhysicalComponentNature.NODE);

            Assert.That(RuleRunner.Run("DWF_DC_06", this.Project), Is.Empty);
        }

        [Test]
        [Breaks("DWF_DC_09")]
        public void Verify_that_a_component_that_allocates_a_function_with_functions_below_it_breaks_DWF_DC_09()
        {
            var component = this.AddLogicalComponent("A");
            Allocate(component, this.LogicalRoot);
            this.AddLogicalFunction("Leaf");

            var results = RuleRunner.Run("DWF_DC_09", this.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { component }));
                Assert.That(results[0].Message, Is.EqualTo("Logical Component 'A' allocates Logical Function 'Root Logical Function', which is not a leaf function."));
            });
        }

        [Test]
        [Breaks("DWF_DC_09")]
        public void Verify_that_a_component_that_allocates_a_function_of_another_level_breaks_DWF_DC_09()
        {
            var component = this.AddLogicalComponent("A");
            var function = this.AddPhysicalFunction("Compute");
            Allocate(component, function);
            Allocate(component, this.AddPhysicalFunction("Store"));

            var results = RuleRunner.Run("DWF_DC_09", this.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results, Has.Count.EqualTo(1), "only the first such function is reported");
                Assert.That(results[0].Element, Is.SameAs(component));
                Assert.That(results[0].Message, Is.EqualTo("Logical Component 'A' allocates Physical Function 'Compute', which is not of the same engineering level."));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new IAurigaElement[] { function }));
            });
        }

        [Test]
        [Meets("DWF_DC_09")]
        public void Verify_that_a_component_that_allocates_leaf_functions_of_its_level_meets_DWF_DC_09()
        {
            Allocate(this.AddLogicalComponent("A"), this.AddLogicalFunction("Leaf"));
            Allocate(this.AddPhysicalComponent("B", PhysicalComponentNature.BEHAVIOR), this.AddPhysicalFunction("Compute"));

            Assert.That(RuleRunner.Run("DWF_DC_09", this.Project), Is.Empty);
        }

        [Test]
        [Breaks("DWF_DC_17")]
        public void Verify_that_a_component_that_specializes_itself_breaks_DWF_DC_17()
        {
            var component = this.AddLogicalComponent("A");
            component.OwnedGeneralizations.Add(new Generalization { Id = "generalization", Sub = component, Super = component });

            var results = RuleRunner.Run("DWF_DC_17", this.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { component }));
                Assert.That(results[0].Message, Is.EqualTo("Logical Component 'A' specializes itself."));
            });
        }

        [Test]
        [Meets("DWF_DC_17")]
        public void Verify_that_a_component_that_specializes_another_component_meets_DWF_DC_17()
        {
            var general = this.AddLogicalComponent("General");
            var special = this.AddLogicalComponent("Special");
            special.OwnedGeneralizations.Add(new Generalization { Id = "generalization", Sub = special, Super = general });

            Assert.That(RuleRunner.Run("DWF_DC_17", this.Project), Is.Empty);
        }
    }
}
