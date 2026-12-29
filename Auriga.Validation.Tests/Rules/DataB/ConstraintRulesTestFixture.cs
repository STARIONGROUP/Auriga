// ------------------------------------------------------------------------------------------------
// <copyright file="ConstraintRulesTestFixture.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Tests.Rules.DataB
{
    using System.Linq;

    using Auriga.Model.Capellacore;
    using Auriga.Model.Capellamodeller;
    using Auriga.Model.Cs;
    using Auriga.Model.Epbs;
    using Auriga.Model.Information.Datavalue;
    using Auriga.Model.Modellingcore;
    using Auriga.Model.Pa;
    using Auriga.Model.Pa.Deployment;

    using NUnit.Framework;

    /// <summary>
    /// Tests the checks of constraints and their expressions of the second half of the category
    /// <c>design/well-formedness/data</c>. The model of the set-up is a project with a physical architecture
    /// that has a computer with a part, and a link that deploys that part on itself. A constraint under the
    /// computer is about the computer, and its expression is a text with a link to the computer. It meets
    /// every rule.
    /// </summary>
    [TestFixture]
    public class ConstraintRulesTestFixture
    {
        private Project project = null!;

        private SystemEngineering engineering = null!;

        private PhysicalComponent computer = null!;

        private Part part = null!;

        private PartDeploymentLink link = null!;

        private Constraint constraint = null!;

        private OpaqueExpression expression = null!;

        [SetUp]
        public void SetUp()
        {
            this.computer = new PhysicalComponent { Id = "computer", Name = "Computer" };
            this.part = new Part { Id = "part", Name = "Computer", AbstractType = this.computer };
            this.computer.OwnedFeatures.Add(this.part);
            this.link = new PartDeploymentLink { Id = "link", DeployedElement = this.part, Location = this.part };
            this.part.OwnedDeploymentLinks.Add(this.link);

            this.expression = new OpaqueExpression { Id = "expression" };
            this.expression.Languages.Add("capella:linkedText");
            this.expression.Bodies.Add("the <a href=\"computer\"/> is cooled");

            this.constraint = new Constraint { Id = "constraint", Name = "Cooling", OwnedSpecification = this.expression };
            this.constraint.ConstrainedElements.Add(this.computer);
            this.computer.OwnedConstraints.Add(this.constraint);

            var components = new PhysicalComponentPkg { Id = "components", Name = "Structure" };
            components.OwnedPhysicalComponents.Add(this.computer);

            this.engineering = new SystemEngineering { Id = "engineering", Name = "Model" };
            this.engineering.OwnedArchitectures.Add(new PhysicalArchitecture { Id = "physical", Name = "Physical Architecture", OwnedPhysicalComponentPkg = components });

            this.project = new Project { Id = "project", Name = "Model" };
            this.project.OwnedModelRoots.Add(this.engineering);
        }

        [Test]
        [Breaks("DWF_D_48")]
        public void Verify_that_a_link_to_an_element_that_is_not_there_breaks_DWF_D_48()
        {
            this.expression.Bodies[0] = "the <a href=\"computer\"/> is cooled by the <a href=\"fan\"/> and the <a href=\"\"/>";

            var results = RuleRunner.Run("DWF_D_48", this.project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.expression }));
                Assert.That(results[0].Message, Is.EqualTo("The text of Opaque Expression without a name has a link to an element that is not in the model: fan, ."));
            });

            // the text is in the second language
            this.expression.Languages.Insert(0, "OCL");
            this.expression.Bodies.Insert(0, "self.cooled");

            Assert.That(RuleRunner.Run("DWF_D_48", this.project).Select(result => result.Element), Is.EqualTo(new[] { this.expression }));
        }

        [Test]
        [Meets("DWF_D_48")]
        public void Verify_that_links_to_elements_and_a_text_in_another_language_meet_DWF_D_48()
        {
            Assert.That(RuleRunner.Run("DWF_D_48", this.project), Is.Empty);

            this.expression.Languages[0] = "OCL";
            this.expression.Bodies[0] = "the <a href=\"fan\"/>";

            Assert.That(RuleRunner.Run("DWF_D_48", this.project), Is.Empty);

            // Capella fails on a language without a body
            this.expression.Languages[0] = "capella:linkedText";
            this.expression.Bodies.Clear();

            Assert.That(RuleRunner.Run("DWF_D_48", this.project), Is.Empty);
        }

        [Test]
        [Breaks("DWF_D_58")]
        public void Verify_that_a_constraint_about_a_part_or_its_deployment_breaks_DWF_D_58()
        {
            this.constraint.ConstrainedElements.Add(this.part);

            var results = RuleRunner.Run("DWF_D_58", this.project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.constraint }));
                Assert.That(results[0].Message, Is.EqualTo("Constraint 'Cooling' is about Part 'Computer'; it is the component that a constraint is about, not its part or the link that deploys the part."));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new[] { this.part }));
            });

            this.constraint.ConstrainedElements.Clear();
            this.constraint.ConstrainedElements.Add(this.link);

            Assert.That(RuleRunner.Run("DWF_D_58", this.project).Select(result => result.Element), Is.EqualTo(new[] { this.constraint }));
        }

        [Test]
        [Meets("DWF_D_58")]
        public void Verify_that_a_constraint_about_a_component_a_project_that_reuses_components_and_the_product_breakdown_meet_DWF_D_58()
        {
            Assert.That(RuleRunner.Run("DWF_D_58", this.project), Is.Empty);

            this.constraint.ConstrainedElements.Add(this.part);
            this.project.KeyValuePairs.Add(new KeyValue { Id = "approach", Key = "projectApproach", Value = "ReusableComponents" });

            Assert.That(RuleRunner.Run("DWF_D_58", this.project), Is.Empty);

            this.project.KeyValuePairs[0].Value = "SingletonComponents";
            this.MoveConstraintToProductBreakdown();

            Assert.That(RuleRunner.Run("DWF_D_58", this.project), Is.Empty);
        }

        [Test]
        [Breaks("DWF_D_59")]
        public void Verify_that_a_constraint_under_a_part_that_is_about_something_else_breaks_DWF_D_59()
        {
            this.part.OwnedConstraints.Add(this.constraint);

            var results = RuleRunner.Run("DWF_D_59", this.project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.constraint }));
                Assert.That(results[0].Message, Is.EqualTo("Constraint 'Cooling' is stored under Part 'Computer', but is not about a part or a link that deploys a part: it belongs under the component."));
            });

            this.link.OwnedConstraints.Add(this.constraint);
            this.constraint.ConstrainedElements.Clear();

            Assert.That(RuleRunner.Run("DWF_D_59", this.project).Select(result => result.Element), Is.EqualTo(new[] { this.constraint }));
        }

        [Test]
        [Breaks("DWF_D_59")]
        public void Verify_that_a_constraint_under_a_deployment_that_is_first_about_something_else_breaks_DWF_D_59_when_components_are_reused()
        {
            this.project.KeyValuePairs.Add(new KeyValue { Id = "approach", Key = "projectApproach", Value = "ReusableComponents" });
            this.link.OwnedConstraints.Add(this.constraint);
            this.constraint.ConstrainedElements.Add(this.link);

            var results = RuleRunner.Run("DWF_D_59", this.project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.constraint }));
                Assert.That(results[0].Message, Is.EqualTo("Constraint 'Cooling' is stored under Part Deployment Link without a name, so that link is the first element it is about."));
            });
        }

        [Test]
        [Meets("DWF_D_59")]
        public void Verify_that_constraints_in_the_right_place_meet_DWF_D_59()
        {
            Assert.That(RuleRunner.Run("DWF_D_59", this.project), Is.Empty);

            // under a part and about a part
            this.part.OwnedConstraints.Add(this.constraint);
            this.constraint.ConstrainedElements.Add(this.part);

            Assert.That(RuleRunner.Run("DWF_D_59", this.project), Is.Empty);

            // when components are reused: under a part, under a link that comes first, and about nothing
            this.project.KeyValuePairs.Add(new KeyValue { Id = "approach", Key = "projectApproach", Value = "ReusableComponents" });
            this.constraint.ConstrainedElements.Clear();

            Assert.That(RuleRunner.Run("DWF_D_59", this.project), Is.Empty);

            this.link.OwnedConstraints.Add(this.constraint);

            Assert.That(RuleRunner.Run("DWF_D_59", this.project), Is.Empty);

            this.constraint.ConstrainedElements.Add(this.link);
            this.constraint.ConstrainedElements.Add(this.computer);

            Assert.That(RuleRunner.Run("DWF_D_59", this.project), Is.Empty);
        }

        [Test]
        [Meets("DWF_D_59")]
        public void Verify_that_a_constraint_under_a_part_of_the_product_breakdown_meets_DWF_D_59()
        {
            this.MoveConstraintToProductBreakdown();

            Assert.That(RuleRunner.Run("DWF_D_59", this.project), Is.Empty);
        }

        [Test]
        [Breaks("DWF_D_58")]
        public void Verify_that_a_constraint_about_a_part_in_a_file_that_is_not_loaded_breaks_DWF_D_58()
        {
            UnloadedReferences.AddTo(this.constraint, nameof(IAbstractConstraint.ConstrainedElements), nameof(PhysicalComponent));

            Assert.That(RuleRunner.Run("DWF_D_58", this.project), Is.Empty);

            UnloadedReferences.AddTo(this.constraint, nameof(IAbstractConstraint.ConstrainedElements), nameof(Part));

            var results = RuleRunner.Run("DWF_D_58", this.project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.constraint }));
                Assert.That(results[0].Message, Is.EqualTo("Constraint 'Cooling' is about a part, or a link that deploys a part, in a file that is not loaded; it is the component that a constraint is about, not its part or the link that deploys the part."));
                Assert.That(results[0].RelatedElements, Is.Empty);
            });
        }

        [Test]
        [Breaks("DWF_D_59")]
        public void Verify_that_a_constraint_under_a_deployment_that_is_first_about_an_element_that_is_not_loaded_breaks_DWF_D_59_when_components_are_reused()
        {
            this.project.KeyValuePairs.Add(new KeyValue { Id = "approach", Key = "projectApproach", Value = "ReusableComponents" });
            this.link.OwnedConstraints.Add(this.constraint);
            this.constraint.ConstrainedElements.Clear();
            this.constraint.ConstrainedElements.Add(this.link);

            Assert.That(RuleRunner.Run("DWF_D_59", this.project), Is.Empty);

            // the element that is not loaded comes before the link
            UnloadedReferences.AddTo(this.constraint, nameof(IAbstractConstraint.ConstrainedElements), nameof(PhysicalComponent));

            Assert.That(RuleRunner.Run("DWF_D_59", this.project).Select(result => result.Element), Is.EqualTo(new[] { this.constraint }));
        }

        [Test]
        [Meets("DWF_D_59")]
        public void Verify_that_a_constraint_under_a_part_that_is_about_a_part_in_a_file_that_is_not_loaded_meets_DWF_D_59()
        {
            this.part.OwnedConstraints.Add(this.constraint);

            Assert.That(RuleRunner.Run("DWF_D_59", this.project), Has.Count.EqualTo(1));

            UnloadedReferences.AddTo(this.constraint, nameof(IAbstractConstraint.ConstrainedElements), nameof(Part));

            Assert.That(RuleRunner.Run("DWF_D_59", this.project), Is.Empty);
        }

        /// <summary>
        /// Adds an EPBS architecture with a configuration item and its part, and moves the constraint under
        /// that part.
        /// </summary>
        private void MoveConstraintToProductBreakdown()
        {
            var item = new ConfigurationItem { Id = "item", Name = "Item" };
            var itemPart = new Part { Id = "itemPart", Name = "Item", AbstractType = item };
            item.OwnedFeatures.Add(itemPart);
            itemPart.OwnedConstraints.Add(this.constraint);

            var items = new ConfigurationItemPkg { Id = "items", Name = "Structure" };
            items.OwnedConfigurationItems.Add(item);

            this.engineering.OwnedArchitectures.Add(new EPBSArchitecture { Id = "epbs", Name = "EPBS Architecture", OwnedConfigurationItemPkg = items });
        }
    }
}
