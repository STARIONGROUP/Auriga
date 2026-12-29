// ------------------------------------------------------------------------------------------------
// <copyright file="PhysicalComponentRulesTestFixture.cs" company="Starion Group S.A.">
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
    using Auriga.Model.Pa;

    using NUnit.Framework;

    /// <summary>
    /// Tests the checks on a physical component of the category <c>design/well-formedness/components</c>.
    /// </summary>
    [TestFixture]
    public class PhysicalComponentRulesTestFixture : ComponentsATestFixture
    {
        [Test]
        [Breaks("DWF_DC_04")]
        public void Verify_that_a_component_deployed_twice_breaks_DWF_DC_04()
        {
            var software = this.AddPhysicalComponent("Software", PhysicalComponentNature.BEHAVIOR);
            var part = this.AddPhysicalPart(software);
            var first = Deploy(this.AddPhysicalPart(this.AddPhysicalComponent("Server", PhysicalComponentNature.NODE)), part);
            var second = Deploy(this.AddPhysicalPart(this.AddPhysicalComponent("Backup", PhysicalComponentNature.NODE)), part);

            var results = RuleRunner.Run("DWF_DC_04", this.Project);
            var allowed = RuleRunner.Run("DWF_DC_04", this.Project, new ValidationSettings { AllowMultipleDeployment = true });
            Assert.That(allowed, Is.Empty, "nothing is reported when the setting allows it");


            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { software }));
                Assert.That(results[0].Message, Is.EqualTo("Physical Component 'Software' is deployed 2 times: a component is deployed once at most."));
                Assert.That(results[0].RelatedElements, Is.EquivalentTo(new IAurigaElement[] { first, second }));
            });
        }

        [Test]
        [Meets("DWF_DC_04")]
        public void Verify_that_a_component_deployed_once_meets_DWF_DC_04()
        {
            var software = this.AddPhysicalComponent("Software", PhysicalComponentNature.BEHAVIOR);
            Deploy(this.AddPhysicalPart(this.AddPhysicalComponent("Server", PhysicalComponentNature.NODE)), this.AddPhysicalPart(software));

            Assert.That(RuleRunner.Run("DWF_DC_04", this.Project), Is.Empty);
        }

        [Test]
        [Breaks("DWF_DC_20")]
        public void Verify_that_a_node_that_allocates_a_function_breaks_DWF_DC_20()
        {
            var node = this.AddPhysicalComponent("Server", PhysicalComponentNature.NODE);
            var function = this.AddPhysicalFunction("Compute");
            Allocate(node, function);

            var results = RuleRunner.Run("DWF_DC_20", this.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { node }));
                Assert.That(results[0].Message, Is.EqualTo("Physical Component 'Server' is a node and allocates a function: functions are allocated to behaviour components."));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new IAurigaElement[] { function }));
            });
        }

        [Test]
        [Meets("DWF_DC_20")]
        public void Verify_that_a_behaviour_component_or_an_actor_that_allocates_a_function_meets_DWF_DC_20()
        {
            Allocate(this.AddPhysicalComponent("Software", PhysicalComponentNature.BEHAVIOR), this.AddPhysicalFunction("Compute"));

            var actor = this.AddPhysicalComponent("Operator", PhysicalComponentNature.NODE);
            actor.Actor = true;
            Allocate(actor, this.AddPhysicalFunction("Watch"));

            this.AddPhysicalComponent("Server", PhysicalComponentNature.NODE);

            Assert.That(RuleRunner.Run("DWF_DC_20", this.Project), Is.Empty);
        }

        [Test]
        [Breaks("DWF_DC_21")]
        public void Verify_that_a_node_that_contains_a_behaviour_component_breaks_DWF_DC_21()
        {
            var node = this.AddPhysicalComponent("Server", PhysicalComponentNature.NODE);
            var software = AddPhysicalComponent(node, "Software", PhysicalComponentNature.BEHAVIOR);

            var results = RuleRunner.Run("DWF_DC_21", this.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { node }));
                Assert.That(results[0].Message, Is.EqualTo("Physical Component 'Server' is a node and contains a behaviour component: a node deploys behaviour components."));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new IAurigaElement[] { software }));
            });
        }

        [Test]
        [Breaks("DWF_DC_21")]
        public void Verify_that_a_behaviour_component_that_contains_and_deploys_a_node_breaks_DWF_DC_21_twice()
        {
            var software = this.AddPhysicalComponent("Software", PhysicalComponentNature.BEHAVIOR);
            AddPhysicalComponent(software, "Board", PhysicalComponentNature.NODE);
            Deploy(this.AddPhysicalPart(software), this.AddPhysicalPart(this.AddPhysicalComponent("Server", PhysicalComponentNature.NODE)));

            var results = RuleRunner.Run("DWF_DC_21", this.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { software, software }));
                Assert.That(results[0].Message, Is.EqualTo("Physical Component 'Software' is a behaviour component and contains a node."));
                Assert.That(results[1].Message, Is.EqualTo("Physical Component 'Software' is a behaviour component and deploys a node."));
            });
        }

        [Test]
        [Meets("DWF_DC_21")]
        public void Verify_that_a_node_that_deploys_behaviour_components_and_contains_nodes_meets_DWF_DC_21()
        {
            var node = this.AddPhysicalComponent("Server", PhysicalComponentNature.NODE);
            AddPhysicalComponent(node, "Board", PhysicalComponentNature.NODE);

            var software = new PhysicalComponent { Id = "Software", Name = "Software", Nature = PhysicalComponentNature.BEHAVIOR };
            node.OwnedPhysicalComponents.Add(software);
            Deploy(this.AddPhysicalPart(node), AddPart(node, software));
            AddPhysicalComponent(software, "Library", PhysicalComponentNature.BEHAVIOR);

            this.AddPhysicalComponent("Unset", PhysicalComponentNature.UNSET);

            Assert.That(RuleRunner.Run("DWF_DC_21", this.Project), Is.Empty);
        }

        [Test]
        [Breaks("DWF_DC_22")]
        public void Verify_that_a_node_deployed_on_a_behaviour_component_breaks_DWF_DC_22()
        {
            var software = this.AddPhysicalComponent("Software", PhysicalComponentNature.BEHAVIOR);
            var node = this.AddPhysicalComponent("Server", PhysicalComponentNature.NODE);
            Deploy(this.AddPhysicalPart(software), this.AddPhysicalPart(node));

            var results = RuleRunner.Run("DWF_DC_22", this.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { node }));
                Assert.That(results[0].Message, Is.EqualTo("Physical Component 'Server' is a node and is deployed on Physical Component 'Software', a behaviour component."));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new IAurigaElement[] { software }));
            });
        }

        [Test]
        [Breaks("DWF_DC_22")]
        public void Verify_that_a_node_inside_a_behaviour_component_and_a_behaviour_component_inside_a_node_break_DWF_DC_22()
        {
            var system = this.AddPhysicalComponent("Physical System", PhysicalComponentNature.UNSET);
            var software = AddPhysicalComponent(system, "Software", PhysicalComponentNature.BEHAVIOR);
            var board = AddPhysicalComponent(AddPhysicalComponent(software, "Library", PhysicalComponentNature.BEHAVIOR), "Board", PhysicalComponentNature.NODE);
            var driver = AddPhysicalComponent(board, "Driver", PhysicalComponentNature.BEHAVIOR);

            var results = RuleRunner.Run("DWF_DC_22", this.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { board, driver }));
                Assert.That(results[0].Message, Is.EqualTo("Physical Component 'Board' is a node and is contained in Physical Component 'Library', a behaviour component."));
                Assert.That(results[1].Message, Is.EqualTo("Physical Component 'Driver' is a behaviour component and is contained in Physical Component 'Board', a node."));
            });
        }

        [Test]
        [Meets("DWF_DC_22")]
        public void Verify_that_components_inside_the_system_and_behaviour_components_deployed_on_nodes_meet_DWF_DC_22()
        {
            var system = this.AddPhysicalComponent("Physical System", PhysicalComponentNature.NODE);
            var node = AddPhysicalComponent(system, "Server", PhysicalComponentNature.NODE);
            var software = AddPhysicalComponent(system, "Software", PhysicalComponentNature.BEHAVIOR);
            Deploy(this.AddPhysicalPart(node), this.AddPhysicalPart(software));
            AddPhysicalComponent(node, "Board", PhysicalComponentNature.NODE);
            AddPhysicalComponent(software, "Library", PhysicalComponentNature.BEHAVIOR);

            Assert.That(RuleRunner.Run("DWF_DC_22", this.Project), Is.Empty);
        }
    }
}
