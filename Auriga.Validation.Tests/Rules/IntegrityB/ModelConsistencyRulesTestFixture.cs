// ------------------------------------------------------------------------------------------------
// <copyright file="ModelConsistencyRulesTestFixture.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Tests.Rules.IntegrityB
{
    using System.Collections.Generic;
    using System.Linq;

    using Auriga.Core;
    using Auriga.Diagram.Viewpoint;
    using Auriga.Extensions;
    using Auriga.Model.Capellacommon;
    using Auriga.Model.Capellacore;
    using Auriga.Model.Capellamodeller;
    using Auriga.Model.Cs;
    using Auriga.Model.Ctx;
    using Auriga.Model.Fa;
    using Auriga.Model.La;
    using Auriga.Model.Libraries;
    using Auriga.Model.Modellingcore;
    using Auriga.Model.Oa;
    using Auriga.Model.Re;

    using NUnit.Framework;

    /// <summary>
    /// Tests the checks of the category <c>integrity</c> on elements that should agree with each other and
    /// on the files of a model. Each rule has a test with a model that breaks it, and one with a model the
    /// rule applies to and that meets it.
    /// </summary>
    [TestFixture]
    public class ModelConsistencyRulesTestFixture
    {
        private static readonly string[] MessagesOfConstraints =
        {
            "Constraint 'loose' is not used: it constrains no element.",
            "Constraint 'guard' is not used: it constrains no element and is not the guard of State Transition 'go', which holds it.",
        };

        private static readonly string[] MessagesOfDiagramFiles =
        {
            "Logical Component 'Logical System' refers through AbstractType to an element of a file with diagrams: Aircraft.aird#missing.",
            "Logical Component 'Logical System' refers through AppliedPropertyValues to an element of a file with diagrams: fragments/Part.airdfragment#other.",
        };

        private static readonly string[] MessagesOfDiagramFileThatWasRead =
        {
            "Catalog Element Link without a name refers through Target to an element of a file with diagrams: Aircraft.aird#descriptor.",
            "Catalog Element Link without a name refers through AppliedPropertyValues to an element of a file with diagrams: Aircraft.aird#descriptor.",
        };

        private static readonly string[] MessagesOfDiagramAttributes =
        {
            "DAnalysis without a name has the attribute 'owner' with the value 'me' in its file, and the metamodel does not know that attribute.",
            "DRepresentation Descriptor 'Overview' has the attribute 'colour' with the value 'red' in its file, and the metamodel does not know that attribute.",
            "DRepresentation Descriptor 'Overview' has the attribute 'size' with the value '9' in its file, and the metamodel does not know that attribute.",
        };

        private IntegrityBModel model = null!;

        [SetUp]
        public void SetUp()
        {
            this.model = new IntegrityBModel();
        }

        [Test]
        [Breaks("I_34")]
        public void Verify_that_a_reference_to_a_model_that_is_not_a_library_of_the_project_breaks_I_34()
        {
            var library = this.AddLibrary(out var shared, isReferenced: false);

            var results = RuleRunner.Run("I_34", this.model.Project);

            Assert.Multiple(() =>
            {
                Assert.That(library.Id, Is.EqualTo("library"));
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.model.Engineering }));
                Assert.That(results[0].Message, Is.EqualTo("1 references lead to a model that the model of the referring element does not have as a library, and 0 cycles of references go through more than one model."));
                Assert.That(results[0].RelatedElements, Has.Count.EqualTo(1));
                Assert.That(shared.Name, Is.EqualTo("Shared"));
            });
        }

        [Test]
        [Breaks("I_34")]
        public void Verify_that_a_cycle_of_references_through_two_models_breaks_I_34()
        {
            var library = this.AddLibrary(out var shared, isReferenced: true);

            // the library names the project as its library, and refers back to it
            var information = new ModelInformation { Id = "library-information" };
            information.OwnedReferences.Add(new LibraryReference { Id = "back", Library = this.model.Project.OwnedExtensions.OfType<ModelInformation>().Single() });
            library.OwnedExtensions.Add(information);
            shared.OwnedGeneralizations.Add(new Generalization { Id = "g2", Sub = shared, Super = this.model.LogicalSystem });

            var results = RuleRunner.Run("I_34", this.model.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.model.Engineering }));
                Assert.That(results[0].Message, Does.EndWith("and 1 cycles of references go through more than one model."));
                Assert.That(results[0].Message, Does.StartWith("0 references"));
            });
        }

        [Test]
        [Meets("I_34")]
        public void Verify_that_a_reference_to_a_library_of_the_project_meets_I_34()
        {
            this.AddLibrary(out _, isReferenced: true);

            Assert.That(RuleRunner.Run("I_34", this.model.Project), Is.Empty);
        }

        [Test]
        [Breaks("I_35")]
        public void Verify_that_exchanges_of_one_port_with_other_names_break_I_35()
        {
            var first = this.AddExchange("e1", "speed", null, out var output);
            var second = this.AddExchange("e2", "velocity", output, out _);
            this.AddExchange("e3", "other", null, out _);

            var results = RuleRunner.Run("I_35", this.model.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { first }));
                Assert.That(results[0].Message, Is.EqualTo("The functional exchanges that share a port with Functional Exchange 'speed' do not have the same name: 'speed', 'velocity'."));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new[] { second }));
                Assert.That(RuleRunner.Run("I_35", second).Select(result => result.Element), Is.EqualTo(new[] { second }), "only the second exchange is validated, so it carries the result");
            });
        }

        [Test]
        [Meets("I_35")]
        public void Verify_that_exchanges_of_one_port_with_the_same_name_meet_I_35()
        {
            this.AddExchange("e1", "speed", null, out var output);
            this.AddExchange("e2", "speed", output, out _);
            this.AddExchange("e3", "other", null, out _);

            Assert.That(RuleRunner.Run("I_35", this.model.Project), Is.Empty);
        }

        [Test]
        [Breaks("I_36")]
        public void Verify_that_a_constraint_that_is_not_used_breaks_I_36()
        {
            var loose = new Constraint { Id = "c1", Name = "loose" };
            this.model.Data.OwnedConstraints.Add(loose);

            var transition = this.AddTransition();
            var guard = new Constraint { Id = "c2", Name = "guard" };
            transition.OwnedConstraints.Add(guard);

            var results = RuleRunner.Run("I_36", this.model.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EquivalentTo(new[] { loose, guard }));
                Assert.That(results.Select(result => result.Message), Is.EquivalentTo(MessagesOfConstraints));
            });
        }

        [Test]
        [Breaks("I_36")]
        public void Verify_that_a_constraint_on_an_element_that_does_not_exist_in_the_same_file_breaks_I_36()
        {
            // Capella leaves a value out of the list when its identifier names no element of the same file
            var dangling = new Constraint { Id = "c1", Name = "dangling" };
            dangling.MultiValueReferencePropertyIdentifiers[nameof(IAbstractConstraint.ConstrainedElements)] = new List<string> { "gone" };
            this.model.Data.OwnedConstraints.Add(dangling);

            var results = RuleRunner.Run("I_36", this.model.Project);

            Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { dangling }));
        }

        [Test]
        [Meets("I_36")]
        public void Verify_that_a_constraint_that_is_used_meets_I_36()
        {
            var constraining = new Constraint { Id = "c1", Name = "constraining" };
            constraining.ConstrainedElements.Add(this.model.LogicalSystem);
            this.model.Data.OwnedConstraints.Add(constraining);

            var transition = this.AddTransition();
            var guard = new Constraint { Id = "c2", Name = "guard" };
            transition.OwnedConstraints.Add(guard);
            transition.Guard = guard;

            var unloaded = new Constraint { Id = "c3", Name = "unloaded" };
            unloaded.MultiValueReferencePropertyIdentifiers[nameof(IAbstractConstraint.ConstrainedElements)] = new List<string> { "other.capella#missing" };
            this.model.Data.OwnedConstraints.Add(unloaded);

            Assert.That(RuleRunner.Run("I_36", this.model.Project), Is.Empty);
        }

        [Test]
        [Breaks("I_41")]
        public void Verify_that_a_human_component_that_specializes_one_that_is_not_breaks_I_41()
        {
            var human = this.model.AddLogicalComponent("Pilot", isHuman: true);
            human.OwnedGeneralizations.Add(new Generalization { Id = "g1", Sub = human, Super = this.model.LogicalSystem });

            var unloaded = this.model.AddLogicalComponent("Operator", isHuman: true);
            var generalization = new Generalization { Id = "g2", Sub = unloaded };
            IntegrityBModel.PointToUnloadedFile(generalization, nameof(IGeneralization.Super), "la", "LogicalComponent");
            unloaded.OwnedGeneralizations.Add(generalization);

            var results = RuleRunner.Run("I_41", this.model.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { human, unloaded }));
                Assert.That(results[0].Message, Is.EqualTo("Logical Component 'Pilot' is human and specializes a component that is not human."));
            });
        }

        [Test]
        [Meets("I_41")]
        public void Verify_that_a_component_that_specializes_one_of_its_own_nature_meets_I_41()
        {
            var human = this.model.AddLogicalComponent("Pilot", isHuman: true);
            var crew = this.model.AddLogicalComponent("Crew", isHuman: true);
            human.OwnedGeneralizations.Add(new Generalization { Id = "g1", Sub = human, Super = crew });

            // an entity is not looked at
            var entity = new Entity { Id = "human-entity", Name = "Passenger", Human = true };
            entity.OwnedGeneralizations.Add(new Generalization { Id = "g2", Sub = entity, Super = this.model.Entity });
            ((EntityPkg)this.model.Entity.Container!).OwnedEntities.Add(entity);

            Assert.That(RuleRunner.Run("I_41", this.model.Project), Is.Empty);
        }

        [Test]
        [Breaks("I_42")]
        public void Verify_that_a_component_that_realizes_one_of_another_nature_breaks_I_42()
        {
            this.model.System.Human = true;
            this.model.System.OwnedComponentRealizations.Add(new ComponentRealization { Id = "r1", SourceElement = this.model.System, TargetElement = this.model.Entity });

            this.model.LogicalSystem.OwnedComponentRealizations.Add(new ComponentRealization { Id = "r2", SourceElement = this.model.LogicalSystem, TargetElement = this.model.System });

            var results = RuleRunner.Run("I_42", this.model.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new IAurigaElement[] { this.model.System, this.model.LogicalSystem }));
                Assert.That(results[0].Message, Is.EqualTo("System Component 'System' is human and realizes a component that is not human."));
                Assert.That(results[1].Message, Is.EqualTo("Logical Component 'Logical System' is not human and realizes a component that is human."));
            });
        }

        [Test]
        [Meets("I_42")]
        public void Verify_that_a_component_that_realizes_one_of_its_own_nature_meets_I_42()
        {
            this.model.LogicalSystem.OwnedComponentRealizations.Add(new ComponentRealization { Id = "r1", SourceElement = this.model.LogicalSystem, TargetElement = this.model.System });

            // a system component is compared with entities only
            var human = new SystemComponent { Id = "human", Name = "Pilot", Human = true };
            this.model.SystemComponents.OwnedSystemComponents.Add(human);
            human.OwnedComponentRealizations.Add(new ComponentRealization { Id = "r2", SourceElement = human, TargetElement = this.model.System });

            Assert.That(RuleRunner.Run("I_42", this.model.Project), Is.Empty);
        }

        [Test]
        [Breaks("I_43")]
        public void Verify_that_a_reference_to_a_diagram_file_breaks_I_43()
        {
            IntegrityBModel.PointToUnloadedFile(this.model.LogicalSystem, "AbstractType", "viewpoint", "DRepresentationDescriptor", "Aircraft.aird");
            this.model.LogicalSystem.MultiValueReferencePropertyIdentifiers["AppliedPropertyValues"] = new List<string> { "fragments/Part.airdfragment#other", "other.capella#missing" };

            var results = RuleRunner.Run("I_43", this.model.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.model.LogicalSystem, this.model.LogicalSystem }));
                Assert.That(results.Select(result => result.Message), Is.EqualTo(MessagesOfDiagramFiles));
            });
        }

        [Test]
        [Meets("I_43")]
        public void Verify_that_a_reference_to_a_model_file_meets_I_43()
        {
            var realization = new ComponentRealization { Id = "r1", SourceElement = this.model.LogicalSystem };
            IntegrityBModel.PointToUnloadedFile(realization, nameof(IAbstractTrace.TargetElement), "ctx", "SystemComponent");
            this.model.LogicalSystem.OwnedComponentRealizations.Add(realization);

            Assert.That(RuleRunner.Run("I_43", this.model.Project), Is.Empty);
        }

        [Test]
        [Breaks("I_43")]
        public void Verify_that_a_reference_to_a_diagram_file_that_was_read_breaks_I_43()
        {
            var descriptor = AddDiagramFile(out _);
            var link = new CatalogElementLink { Id = "link", Target = descriptor };
            link.SingleValueReferencePropertyIdentifiers[nameof(ICatalogElementLink.Target)] = "Aircraft.aird#descriptor";
            link.ResolvedReferences.Add(new ResolvedReference(nameof(ICatalogElementLink.Target), "Aircraft.aird#descriptor", descriptor));
            var links = new List<string> { "Aircraft.aird#descriptor", "other.capella#missing" };
            link.MultiValueReferencePropertyIdentifiers["AppliedPropertyValues"] = links;
            link.ResolvedReferences.Add(new ResolvedReference("AppliedPropertyValues", links[0], descriptor));
            var element = new CatalogElement { Id = "catalog-element", Name = "Replica" };
            element.OwnedLinks.Add(link);
            var catalog = new RecCatalog { Id = "catalog", Name = "REC Catalog" };
            catalog.OwnedElements.Add(element);
            this.model.Project.OwnedExtensions.Add(catalog);

            var results = RuleRunner.Run("I_43", this.model.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { link, link }));
                Assert.That(results.Select(result => result.Message), Is.EqualTo(MessagesOfDiagramFileThatWasRead));
            });
        }

        [Test]
        [Breaks("I_44")]
        public void Verify_that_an_attribute_the_metamodel_does_not_know_in_a_diagram_file_breaks_I_44()
        {
            var descriptor = AddDiagramFile(out var analysis);
            descriptor.UninterpretedAttributes.Add(new UninterpretedAttribute("colour", null, "red"));
            descriptor.UninterpretedAttributes.Add(new UninterpretedAttribute("size", null, "9"));
            analysis.UninterpretedAttributes.Add(new UninterpretedAttribute("owner", null, "me"));

            var results = Run("I_44", this.model.Project, analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new IAurigaElement[] { analysis, descriptor, descriptor }));
                Assert.That(results.Select(result => result.Message), Is.EqualTo(MessagesOfDiagramAttributes));
                Assert.That(ElementPath.Of(results[1].Element), Is.EqualTo("/[Unnamed element]/[Unnamed element]/Overview"));
            });
        }

        [Test]
        [Meets("I_44")]
        public void Verify_that_a_diagram_file_that_is_not_validated_meets_I_44()
        {
            var descriptor = AddDiagramFile(out var analysis);
            descriptor.UninterpretedAttributes.Add(new UninterpretedAttribute("colour", null, "red"));

            Assert.Multiple(() =>
            {
                Assert.That(RuleRunner.Run("I_44", this.model.Project), Is.Empty, "the diagram file is not given to the validator");
                Assert.That(Run("I_44", analysis), Is.Empty, "the rule is checked on the system engineering of a model that is validated");
            });
        }

        [Test]
        [Meets("I_44")]
        public void Verify_that_a_diagram_file_with_known_attributes_only_changes_no_result()
        {
            AddDiagramFile(out var analysis);
            this.model.LogicalSystem.UninterpretedAttributes.Add(new UninterpretedAttribute("colour", null, "red"));

            var settings = new ValidationSettings();
            settings.EnabledCategories.Add("design");
            settings.EnabledCategories.Add("integrity");
            settings.EnabledCategories.Add("quality");
            settings.EnabledCategories.Add("transition");

            var without = RuleRunner.Validator.Validate(this.model.Project, settings);
            var with = RuleRunner.Validator.Validate(new IAurigaElement[] { this.model.Project, analysis }, settings);

            Assert.Multiple(() =>
            {
                Assert.That(without.Results, Is.Not.Empty);
                Assert.That(with.Results.Select(result => (result.Rule.Id, result.Element, result.Message)), Is.EqualTo(without.Results.Select(result => (result.Rule.Id, result.Element, result.Message))));
                Assert.That(with.Failures, Is.Empty);
            });
        }

        [Test]
        [Breaks("I_44")]
        public void Verify_that_an_attribute_the_metamodel_does_not_know_breaks_I_44()
        {
            this.model.LogicalSystem.UninterpretedAttributes.Add(new UninterpretedAttribute("colour", null, "red"));

            var results = RuleRunner.Run("I_44", this.model.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.model.LogicalSystem }));
                Assert.That(results[0].Message, Is.EqualTo("Logical Component 'Logical System' has the attribute 'colour' with the value 'red' in its file, and the metamodel does not know that attribute."));
            });
        }

        [Test]
        [Meets("I_44")]
        public void Verify_that_a_model_with_known_attributes_only_meets_I_44()
        {
            Assert.That(RuleRunner.Run("I_44", this.model.Project), Is.Empty);
        }

        /// <summary>
        /// Makes a file with diagrams as it is read: the analysis with a view that holds the descriptor of a
        /// diagram.
        /// </summary>
        /// <param name="analysis">the root of the file</param>
        /// <returns>the descriptor of the diagram</returns>
        private static DRepresentationDescriptor AddDiagramFile(out DAnalysis analysis)
        {
            var descriptor = new DRepresentationDescriptor { Id = "descriptor", Name = "Overview" };
            var view = new DView { Id = "view" };
            view.OwnedRepresentationDescriptors.Add(descriptor);
            analysis = new DAnalysis { Id = "analysis" };
            analysis.OwnedViews.Add(view);

            return descriptor;
        }

        /// <summary>
        /// Validates elements and everything they contain against one rule, as <see cref="RuleRunner.Run"/>
        /// does for one element.
        /// </summary>
        /// <param name="ruleId">the identifier of the rule</param>
        /// <param name="roots">the elements</param>
        /// <returns>the results of that rule</returns>
        private static List<ValidationResult> Run(string ruleId, params IAurigaElement[] roots)
        {
            var settings = new ValidationSettings();
            settings.EnabledRules.Add(ruleId);

            var report = RuleRunner.Validator.Validate(roots, settings);

            Assert.That(report.Failures.Where(failure => failure.Rule.Id == ruleId), Is.Empty, "the rule could not be run");

            return report.Results.Where(result => result.Rule.Id == ruleId).ToList();
        }

        /// <summary>
        /// Adds a library with a logical component that the system of the logical architecture specializes.
        /// </summary>
        /// <param name="shared">the component of the library</param>
        /// <param name="isReferenced">whether the project names the library as one of its libraries</param>
        /// <returns>the library</returns>
        private Library AddLibrary(out LogicalComponent shared, bool isReferenced)
        {
            shared = new LogicalComponent { Id = "shared", Name = "Shared" };
            var components = new LogicalComponentPkg { Id = "library-components", Name = "Structure" };
            components.OwnedLogicalComponents.Add(shared);
            var engineering = new SystemEngineering { Id = "library-engineering", Name = "Library" };
            engineering.OwnedArchitectures.Add(new LogicalArchitecture { Id = "library-la", Name = "Logical Architecture", OwnedLogicalComponentPkg = components });
            var library = new Library { Id = "library", Name = "Library" };
            library.OwnedModelRoots.Add(engineering);

            this.model.LogicalSystem.OwnedGeneralizations.Add(new Generalization { Id = "g1", Sub = this.model.LogicalSystem, Super = shared });

            var information = new ModelInformation { Id = "information" };
            this.model.Project.OwnedExtensions.Add(information);

            if (isReferenced)
            {
                var libraryInformation = new ModelInformation { Id = "identity" };
                library.OwnedExtensions.Add(libraryInformation);
                information.OwnedReferences.Add(new LibraryReference { Id = "reference", Library = libraryInformation });
            }

            return library;
        }

        /// <summary>
        /// Adds a functional exchange between two new functions.
        /// </summary>
        /// <param name="id">the identifier</param>
        /// <param name="name">the name</param>
        /// <param name="source">the port the exchange leaves, or <c>null</c> for a new port</param>
        /// <param name="output">the port the exchange leaves</param>
        /// <returns>the exchange</returns>
        private FunctionalExchange AddExchange(string id, string name, FunctionOutputPort? source, out FunctionOutputPort output)
        {
            var from = new LogicalFunction { Id = id + "-from", Name = id + "-from" };
            var to = new LogicalFunction { Id = id + "-to", Name = id + "-to" };
            this.model.LogicalFunction.OwnedFunctions.Add(from);
            this.model.LogicalFunction.OwnedFunctions.Add(to);

            output = source ?? new FunctionOutputPort { Id = id + "-out", Name = id + "-out" };

            if (source == null)
            {
                from.Outputs.Add(output);
            }

            var input = new FunctionInputPort { Id = id + "-in", Name = id + "-in" };
            to.Inputs.Add(input);

            var exchange = new FunctionalExchange { Id = id, Name = name, Source = output, Target = input };
            this.model.LogicalFunction.OwnedFunctionalExchanges.Add(exchange);

            return exchange;
        }

        /// <summary>
        /// Adds a state machine with a transition to the system of the logical architecture.
        /// </summary>
        /// <returns>the transition</returns>
        private StateTransition AddTransition()
        {
            var transition = new StateTransition { Id = "transition", Name = "go" };
            var region = new Region { Id = "region", Name = "region" };
            region.OwnedTransitions.Add(transition);
            var machine = new StateMachine { Id = "machine", Name = "machine" };
            machine.OwnedRegions.Add(region);
            this.model.LogicalSystem.OwnedStateMachines.Add(machine);

            return transition;
        }
    }
}
