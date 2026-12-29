// ------------------------------------------------------------------------------------------------
// <copyright file="PartRulesTestFixture.cs" company="Starion Group S.A.">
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
    using Auriga.Model.Capellamodeller;
    using Auriga.Model.Cs;
    using Auriga.Model.La;
    using Auriga.Model.Libraries;
    using Auriga.Model.Oa;
    using Auriga.Model.Pa;

    using NUnit.Framework;

    /// <summary>
    /// Tests the checks on a part of the category <c>design/well-formedness/components</c>.
    /// </summary>
    [TestFixture]
    public class PartRulesTestFixture : ComponentsATestFixture
    {
        [Test]
        [Breaks("DWF_DC_05")]
        public void Verify_that_a_part_typed_by_a_component_inside_another_component_breaks_DWF_DC_05()
        {
            var first = this.AddLogicalComponent("A");
            var second = this.AddLogicalComponent("B");
            var hidden = this.AddLogicalComponent(second, "Hidden");
            var part = AddPart(first, hidden);

            var results = RuleRunner.Run("DWF_DC_05", this.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { part }));
                Assert.That(results[0].Message, Is.EqualTo("Part 'Hidden' is typed by Logical Component 'Hidden', which cannot be reached from where the part is."));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new IAurigaElement[] { hidden }));
                Assert.That(results[0].Severity, Is.EqualTo(Severity.Warning));
            });
        }

        [Test]
        [Breaks("DWF_DC_05")]
        public void Verify_that_a_part_typed_by_a_component_that_contains_it_breaks_DWF_DC_05()
        {
            var outer = this.AddLogicalComponent("Outer");
            var inner = this.AddLogicalComponent(outer, "Inner");
            var part = AddPart(inner, outer);

            Assert.That(RuleRunner.Run("DWF_DC_05", this.Project).Select(result => result.Element), Is.EqualTo(new[] { part }));
        }

        [Test]
        [Breaks("DWF_DC_05")]
        public void Verify_that_a_part_of_an_entity_typed_by_that_entity_or_by_a_component_of_another_level_breaks_DWF_DC_05()
        {
            var entity = new Entity { Id = "entity", Name = "Crew" };
            this.Entities.OwnedEntities.Add(entity);

            var self = AddPart(entity, entity, "self");
            var other = AddPart(entity, this.AddLogicalComponent("A"), "other");

            Assert.That(RuleRunner.Run("DWF_DC_05", this.Project).Select(result => result.Element), Is.EqualTo(new[] { self, other }));
        }

        [Test]
        [Meets("DWF_DC_05")]
        public void Verify_that_a_part_typed_by_a_component_of_the_architecture_or_of_a_component_around_it_meets_DWF_DC_05()
        {
            var outer = this.AddLogicalComponent("Outer");
            var inner = this.AddLogicalComponent(outer, "Inner");
            var other = this.AddLogicalComponent("Other");

            var nested = new LogicalComponentPkg { Id = "nested", Name = "Nested" };
            this.LogicalComponents.OwnedLogicalComponentPkgs.Add(nested);
            var packaged = new LogicalComponent { Id = "Packaged", Name = "Packaged" };
            nested.OwnedLogicalComponents.Add(packaged);

            var sibling = this.AddLogicalComponent(outer, "Sibling");

            AddPart(inner, other);
            AddPart(inner, packaged);
            AddPart(inner, sibling);
            this.AddLogicalPart(outer);

            var entity = new Entity { Id = "entity", Name = "Crew" };
            var deep = new Entity { Id = "deep", Name = "Pilot" };
            var elsewhere = new Entity { Id = "elsewhere", Name = "Airline" };
            this.Entities.OwnedEntities.Add(entity);
            this.Entities.OwnedEntities.Add(elsewhere);
            elsewhere.OwnedEntities.Add(deep);
            AddPart(entity, deep);

            Assert.That(RuleRunner.Run("DWF_DC_05", this.Project), Is.Empty);
        }

        [Test]
        [Meets("DWF_DC_05")]
        public void Verify_that_a_part_typed_by_a_component_that_a_library_of_the_model_offers_meets_DWF_DC_05()
        {
            var library = new LibraryModel("lib");
            Refer(this.Project, library.Root);
            var owner = this.AddLogicalComponent("Owner");

            // of the package of the architecture of the level of the part, of a package in it, of a component and of a part of a component
            AddPart(owner, library.Component);
            AddPart(owner, library.Packaged);
            AddPart(owner, library.Inner);
            AddPart(owner, library.OwnedByPart);
            this.AddPhysicalPart(library.Node);

            Assert.That(RuleRunner.Run("DWF_DC_05", this.Project), Is.Empty);
        }

        [Test]
        [Meets("DWF_DC_05")]
        public void Verify_that_a_part_typed_by_a_component_of_an_architecture_that_the_one_of_the_library_realizes_meets_DWF_DC_05()
        {
            var library = new LibraryModel("lib");
            library.Physical.OwnedLogicalArchitectureRealizations.Add(new LogicalArchitectureRealization { Id = "lib-realization", SourceElement = library.Physical, TargetElement = library.Logical });
            Refer(this.Project, library.Root);

            this.AddPhysicalPart(library.Component);

            Assert.That(RuleRunner.Run("DWF_DC_05", this.Project), Is.Empty);
        }

        [Test]
        [Meets("DWF_DC_05")]
        public void Verify_that_a_part_typed_by_a_component_of_a_library_of_a_library_or_of_the_nearest_level_above_meets_DWF_DC_05()
        {
            // the model refers to a library that refers to another one, which has no physical architecture
            var near = new LibraryModel("near");
            var far = new LibraryModel("far");
            far.Engineering.OwnedArchitectures.Remove(far.Physical);
            Refer(this.Project, near.Root);
            Refer(near.Root, far.Root);

            // the logical architecture of the far library stands for the physical architecture
            this.AddPhysicalPart(far.Component);

            Assert.That(RuleRunner.Run("DWF_DC_05", this.Project), Is.Empty);
        }

        [Test]
        [Breaks("DWF_DC_05")]
        public void Verify_that_a_part_typed_by_a_component_of_a_model_that_is_not_a_library_of_the_model_breaks_DWF_DC_05()
        {
            // the other model is loaded, but the model does not refer to it
            var stranger = new LibraryModel("stranger");

            var part = AddPart(this.AddLogicalComponent("Owner"), stranger.Component);

            var results = RuleRunner.Run("DWF_DC_05", this.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { part }));
                Assert.That(results[0].Message, Is.EqualTo("Part 'stranger Component' is typed by Logical Component 'stranger Component', which cannot be reached from where the part is."));
            });
        }

        [Test]
        [Breaks("DWF_DC_05")]
        public void Verify_that_a_part_typed_by_a_component_of_an_architecture_of_a_library_that_is_not_linked_to_the_level_of_the_part_breaks_DWF_DC_05()
        {
            var library = new LibraryModel("lib");
            Refer(this.Project, library.Root);

            // the physical architecture of the library does not say that it realizes the logical one
            var above = this.AddPhysicalPart(library.Component);

            // and a component of a level below is never offered
            var below = AddPart(this.AddLogicalComponent("Owner"), library.Node);

            Assert.That(RuleRunner.Run("DWF_DC_05", this.Project).Select(result => result.Element), Is.EquivalentTo(new[] { above, below }));
        }

        [Test]
        [Breaks("DWF_DC_05")]
        public void Verify_that_a_part_typed_by_a_component_that_a_part_in_a_package_of_a_library_holds_breaks_DWF_DC_05()
        {
            var library = new LibraryModel("lib");
            Refer(this.Project, library.Root);

            var part = AddPart(this.AddLogicalComponent("Owner"), library.OwnedByPartOfPackage);

            Assert.That(RuleRunner.Run("DWF_DC_05", this.Project).Select(result => result.Element), Is.EqualTo(new[] { part }));
        }

        [Test]
        [Breaks("DWF_DC_07")]
        public void Verify_that_a_part_typed_by_an_abstract_component_breaks_DWF_DC_07()
        {
            var type = this.AddLogicalComponent("A");
            type.Abstract = true;
            var part = this.AddLogicalPart(type);

            var results = RuleRunner.Run("DWF_DC_07", this.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { part }));
                Assert.That(results[0].Message, Is.EqualTo("Part 'A' is typed by Logical Component 'A', which is abstract."));
            });
        }

        [Test]
        [Meets("DWF_DC_07")]
        public void Verify_that_a_part_typed_by_a_concrete_component_or_by_nothing_meets_DWF_DC_07()
        {
            var type = this.AddLogicalComponent("A");
            this.AddLogicalPart(type);
            AddPart(type, null);

            Assert.That(RuleRunner.Run("DWF_DC_07", this.Project), Is.Empty);
        }

        [Test]
        [Breaks("DWF_DC_08")]
        public void Verify_that_a_part_without_a_type_breaks_DWF_DC_08()
        {
            var part = AddPart(this.AddLogicalComponent("A"), null);

            var results = RuleRunner.Run("DWF_DC_08", this.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new IPart[] { part }));
                Assert.That(results[0].Message, Is.EqualTo("Part 'part' has no type."));
                Assert.That(results[0].Severity, Is.EqualTo(Severity.Error));
            });
        }

        [Test]
        [Meets("DWF_DC_08")]
        public void Verify_that_a_part_with_a_type_meets_DWF_DC_08()
        {
            this.AddLogicalPart(this.AddLogicalComponent("A"));

            Assert.That(RuleRunner.Run("DWF_DC_08", this.Project), Is.Empty);
        }

        /// <summary>
        /// Lets a model refer to a library.
        /// </summary>
        /// <param name="model">the model that refers</param>
        /// <param name="library">the library</param>
        private static void Refer(IProject model, Library library)
        {
            var information = InformationOf(model);

            information.OwnedReferences.Add(new LibraryReference { Id = $"{model.Id}-to-{library.Id}", Library = InformationOf(library) });
        }

        /// <summary>
        /// The model information of a model, which is added when the model has none.
        /// </summary>
        /// <param name="model">the model</param>
        /// <returns>the model information</returns>
        private static ModelInformation InformationOf(IProject model)
        {
            var information = model.OwnedExtensions.OfType<ModelInformation>().FirstOrDefault();

            if (information == null)
            {
                information = new ModelInformation { Id = $"{model.Id}-information" };
                model.OwnedExtensions.Add(information);
            }

            return information;
        }

        /// <summary>
        /// A library with a logical architecture and a physical architecture that are not linked, and
        /// components in the places of the logical architecture where a component can be defined.
        /// </summary>
        private sealed class LibraryModel
        {
            /// <summary>
            /// Initializes a new instance of the <see cref="LibraryModel" /> class.
            /// </summary>
            /// <param name="name">the name of the library, which starts the identifiers and names of its elements</param>
            public LibraryModel(string name)
            {
                this.Component = new LogicalComponent { Id = $"{name}-component", Name = $"{name} Component" };
                this.Packaged = new LogicalComponent { Id = $"{name}-packaged", Name = $"{name} Packaged" };
                this.Inner = new LogicalComponent { Id = $"{name}-inner", Name = $"{name} Inner" };
                this.OwnedByPart = new LogicalComponent { Id = $"{name}-ownedByPart", Name = $"{name} Owned By Part" };
                this.OwnedByPartOfPackage = new LogicalComponent { Id = $"{name}-ownedByPartOfPackage", Name = $"{name} Owned By Part Of Package" };
                this.Node = new PhysicalComponent { Id = $"{name}-node", Name = $"{name} Node" };

                this.Component.OwnedLogicalComponents.Add(this.Inner);
                this.Component.OwnedFeatures.Add(new Part { Id = $"{name}-partOfComponent", OwnedAbstractType = this.OwnedByPart, AbstractType = this.OwnedByPart });

                var nested = new LogicalComponentPkg { Id = $"{name}-nested" };
                nested.OwnedLogicalComponents.Add(this.Packaged);

                var logicalComponents = new LogicalComponentPkg { Id = $"{name}-logicalComponents" };
                logicalComponents.OwnedLogicalComponents.Add(this.Component);
                logicalComponents.OwnedLogicalComponentPkgs.Add(nested);
                logicalComponents.OwnedParts.Add(new Part { Id = $"{name}-partOfPackage", OwnedAbstractType = this.OwnedByPartOfPackage, AbstractType = this.OwnedByPartOfPackage });
                this.Logical = new LogicalArchitecture { Id = $"{name}-logical", OwnedLogicalComponentPkg = logicalComponents };

                var physicalComponents = new PhysicalComponentPkg { Id = $"{name}-physicalComponents" };
                physicalComponents.OwnedPhysicalComponents.Add(this.Node);
                this.Physical = new PhysicalArchitecture { Id = $"{name}-physical", OwnedPhysicalComponentPkg = physicalComponents };

                this.Engineering = new SystemEngineering { Id = $"{name}-engineering" };
                this.Engineering.OwnedArchitectures.Add(this.Logical);
                this.Engineering.OwnedArchitectures.Add(this.Physical);

                this.Root = new Library { Id = name, Name = name };
                this.Root.OwnedModelRoots.Add(this.Engineering);
            }

            /// <summary>
            /// Gets the library.
            /// </summary>
            public Library Root { get; }

            /// <summary>
            /// Gets the system engineering of the library.
            /// </summary>
            public SystemEngineering Engineering { get; }

            /// <summary>
            /// Gets the logical architecture of the library.
            /// </summary>
            public LogicalArchitecture Logical { get; }

            /// <summary>
            /// Gets the physical architecture of the library.
            /// </summary>
            public PhysicalArchitecture Physical { get; }

            /// <summary>
            /// Gets the component in the package of components of the logical architecture.
            /// </summary>
            public LogicalComponent Component { get; }

            /// <summary>
            /// Gets the component in a package inside the package of components of the logical architecture.
            /// </summary>
            public LogicalComponent Packaged { get; }

            /// <summary>
            /// Gets the component inside <see cref="Component" />.
            /// </summary>
            public LogicalComponent Inner { get; }

            /// <summary>
            /// Gets the component that a part of <see cref="Component" /> holds as its type.
            /// </summary>
            public LogicalComponent OwnedByPart { get; }

            /// <summary>
            /// Gets the component that a part in the package of components of the logical architecture holds
            /// as its type.
            /// </summary>
            public LogicalComponent OwnedByPartOfPackage { get; }

            /// <summary>
            /// Gets the component of the physical architecture.
            /// </summary>
            public PhysicalComponent Node { get; }
        }
    }
}
