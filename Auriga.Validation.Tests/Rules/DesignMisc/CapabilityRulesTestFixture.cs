// ------------------------------------------------------------------------------------------------
// <copyright file="CapabilityRulesTestFixture.cs" company="Starion Group S.A.">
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
    using Auriga.Model.Capellacommon;
    using Auriga.Model.Capellacore;
    using Auriga.Model.Cs;
    using Auriga.Model.Ctx;
    using Auriga.Model.Fa;
    using Auriga.Model.Interaction;
    using Auriga.Model.La;
    using Auriga.Model.Modellingcore;
    using Auriga.Model.Oa;

    using NUnit.Framework;

    /// <summary>
    /// Tests the checks of the category <c>design/well-formedness/capabilities</c>. Each rule has a test with
    /// a model that breaks it, and one with a model the rule applies to and that meets it.
    /// </summary>
    [TestFixture]
    public class CapabilityRulesTestFixture
    {
        private SystemAnalysis analysis = null!;

        private SystemComponent system = null!;

        private SystemComponent actor = null!;

        private Mission mission = null!;

        private Capability capability = null!;

        private Capability other = null!;

        private SystemFunction function = null!;

        [SetUp]
        public void SetUp()
        {
            this.system = new SystemComponent { Id = "system", Name = "System" };
            this.actor = new SystemComponent { Id = "actor", Name = "Operator", Actor = true };
            this.mission = new Mission { Id = "mission", Name = "Observe" };
            this.capability = new Capability { Id = "capability", Name = "Take a picture" };
            this.other = new Capability { Id = "other", Name = "Send a picture" };
            this.function = new SystemFunction { Id = "function", Name = "Point" };

            var components = new SystemComponentPkg { Id = "components" };
            components.OwnedSystemComponents.Add(this.system);
            components.OwnedSystemComponents.Add(this.actor);

            var missions = new MissionPkg { Id = "missions" };
            missions.OwnedMissions.Add(this.mission);

            var capabilities = new CapabilityPkg { Id = "capabilities" };
            capabilities.OwnedCapabilities.Add(this.capability);
            capabilities.OwnedCapabilities.Add(this.other);

            var functions = new SystemFunctionPkg { Id = "functions" };
            functions.OwnedSystemFunctions.Add(this.function);

            this.analysis = new SystemAnalysis
            {
                Id = "analysis",
                OwnedSystemComponentPkg = components,
                OwnedMissionPkg = missions,
                OwnedAbstractCapabilityPkg = capabilities,
                OwnedFunctionPkg = functions,
            };
        }

        [Test]
        [Breaks("DWF_CA_01")]
        public void Verify_that_a_capability_in_the_logical_architecture_breaks_DWF_CA_01()
        {
            var misplaced = new Capability { Id = "misplaced", Name = "Fly" };
            var capabilities = new CapabilityPkg { Id = "misplaced capabilities" };
            capabilities.OwnedCapabilities.Add(misplaced);

            var architecture = new LogicalArchitecture { Id = "la", OwnedAbstractCapabilityPkg = capabilities };

            var results = RuleRunner.Run("DWF_CA_01", architecture);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { misplaced }));
                Assert.That(results[0].Message, Does.StartWith("Capability 'Fly' is in the logical architecture, the physical architecture or the EPBS"));
                Assert.That(results[0].Severity, Is.EqualTo(Severity.Error));
            });
        }

        [Test]
        [Meets("DWF_CA_01")]
        public void Verify_that_a_capability_in_the_system_analysis_meets_DWF_CA_01()
        {
            Assert.That(RuleRunner.Run("DWF_CA_01", this.analysis), Is.Empty);
        }

        [Test]
        [Breaks("DWF_CA_02")]
        public void Verify_that_a_capability_that_extends_itself_breaks_DWF_CA_02()
        {
            this.capability.Extends.Add(new AbstractCapabilityExtend { Id = "extend", Extended = this.capability });

            var results = RuleRunner.Run("DWF_CA_02", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.capability }));
                Assert.That(results[0].Message, Is.EqualTo("Capability 'Take a picture' extends itself."));
            });
        }

        [Test]
        [Meets("DWF_CA_02")]
        public void Verify_that_a_capability_that_extends_another_meets_DWF_CA_02()
        {
            this.capability.Extends.Add(new AbstractCapabilityExtend { Id = "extend", Extended = this.other });
            this.other.Extends.Add(new AbstractCapabilityExtend { Id = "unfinished" });

            Assert.That(RuleRunner.Run("DWF_CA_02", this.analysis), Is.Empty);
        }

        [Test]
        [Breaks("DWF_CA_03")]
        public void Verify_that_a_capability_that_specializes_itself_breaks_DWF_CA_03()
        {
            this.capability.SuperGeneralizations.Add(new AbstractCapabilityGeneralization { Id = "generalization", Super = this.capability });

            var results = RuleRunner.Run("DWF_CA_03", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.capability }));
                Assert.That(results[0].Message, Is.EqualTo("Capability 'Take a picture' specializes itself."));
            });
        }

        [Test]
        [Meets("DWF_CA_03")]
        public void Verify_that_a_capability_that_specializes_another_meets_DWF_CA_03()
        {
            this.capability.SuperGeneralizations.Add(new AbstractCapabilityGeneralization { Id = "generalization", Super = this.other });
            this.other.SuperGeneralizations.Add(new AbstractCapabilityGeneralization { Id = "unfinished" });

            Assert.That(RuleRunner.Run("DWF_CA_03", this.analysis), Is.Empty);
        }

        [Test]
        [Breaks("DWF_CA_04")]
        public void Verify_that_a_capability_that_includes_itself_breaks_DWF_CA_04()
        {
            this.capability.Includes.Add(new AbstractCapabilityInclude { Id = "include", Included = this.capability });

            var results = RuleRunner.Run("DWF_CA_04", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.capability }));
                Assert.That(results[0].Message, Is.EqualTo("Capability 'Take a picture' includes itself."));
            });
        }

        [Test]
        [Meets("DWF_CA_04")]
        public void Verify_that_a_capability_that_includes_another_meets_DWF_CA_04()
        {
            this.capability.Includes.Add(new AbstractCapabilityInclude { Id = "include", Included = this.other });
            this.other.Includes.Add(new AbstractCapabilityInclude { Id = "unfinished" });

            Assert.That(RuleRunner.Run("DWF_CA_04", this.analysis), Is.Empty);
        }

        [Test]
        [Breaks("DWF_CA_06")]
        public void Verify_that_an_actor_in_a_mission_but_in_none_of_its_capabilities_breaks_DWF_CA_06()
        {
            var empty = new Mission { Id = "empty", Name = "Wait" };
            this.analysis.OwnedMissionPkg.OwnedMissions.Add(empty);

            this.mission.OwnedMissionInvolvements.Add(new MissionInvolvement { Id = "mi1", Involved = this.actor });
            empty.OwnedMissionInvolvements.Add(new MissionInvolvement { Id = "mi2", Involved = this.actor });
            this.mission.OwnedCapabilityExploitations.Add(new CapabilityExploitation { Id = "exploitation", Capability = this.capability });
            this.Involve(this.other, this.actor);

            var results = RuleRunner.Run("DWF_CA_06", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.actor }));
                Assert.That(results[0].Message, Is.EqualTo("System Component 'Operator' is involved in Mission 'Observe', Mission 'Wait' but in none of the capabilities exploited there."));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new IAurigaElement[] { this.mission, empty }));
                Assert.That(results[0].Severity, Is.EqualTo(Severity.Warning));
            });
        }

        [Test]
        [Meets("DWF_CA_06")]
        public void Verify_that_an_actor_in_a_mission_and_in_one_of_its_capabilities_meets_DWF_CA_06()
        {
            this.mission.OwnedMissionInvolvements.Add(new MissionInvolvement { Id = "mi1", Involved = this.actor });
            this.mission.OwnedCapabilityExploitations.Add(new CapabilityExploitation { Id = "e1", Capability = this.capability });
            this.mission.OwnedCapabilityExploitations.Add(new CapabilityExploitation { Id = "e2", Capability = this.other });
            this.Involve(this.other, this.actor);

            Assert.That(RuleRunner.Run("DWF_CA_06", this.analysis), Is.Empty);
        }

        [Test]
        [Breaks("DWF_CA_07")]
        public void Verify_that_an_involved_actor_that_takes_no_part_breaks_DWF_CA_07()
        {
            this.Involve(this.capability, this.actor);
            this.Involve(this.capability, this.system);

            var results = RuleRunner.Run("DWF_CA_07", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.capability }));
                Assert.That(results[0].Message, Is.EqualTo("System Component 'Operator' is involved in Capability 'Take a picture' but takes part in none of its functional chains or scenarios."));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new IAurigaElement[] { this.actor }));
            });
        }

        [Test]
        [Breaks("DWF_CA_07")]
        public void Verify_that_an_involved_entity_or_logical_component_that_takes_no_part_breaks_DWF_CA_07()
        {
            var entity = new Entity { Id = "entity", Name = "Crew" };
            var operational = new OperationalCapability { Id = "oc", Name = "Travel" };
            operational.OwnedEntityOperationalCapabilityInvolvements.Add(new EntityOperationalCapabilityInvolvement { Id = "ei", Involved = entity });

            var operationalCapabilities = new OperationalCapabilityPkg { Id = "ocs" };
            operationalCapabilities.OwnedOperationalCapabilities.Add(operational);

            var entities = new EntityPkg { Id = "entities" };
            entities.OwnedEntities.Add(entity);

            var operationalAnalysis = new OperationalAnalysis { Id = "oa", OwnedAbstractCapabilityPkg = operationalCapabilities, OwnedEntityPkg = entities };

            var component = new LogicalComponent { Id = "lc", Name = "Camera" };
            var realization = new CapabilityRealization { Id = "cr", Name = "Take a sharp picture" };
            realization.OwnedCapabilityRealizationInvolvements.Add(new CapabilityRealizationInvolvement { Id = "ci", Involved = component });

            var realizations = new CapabilityRealizationPkg { Id = "realizations" };
            realizations.OwnedCapabilityRealizations.Add(realization);

            var logicalComponents = new LogicalComponentPkg { Id = "lcs" };
            logicalComponents.OwnedLogicalComponents.Add(component);

            var architecture = new LogicalArchitecture { Id = "la", OwnedAbstractCapabilityPkg = realizations, OwnedLogicalComponentPkg = logicalComponents };

            var operationalResults = RuleRunner.Run("DWF_CA_07", operationalAnalysis);
            var logicalResults = RuleRunner.Run("DWF_CA_07", architecture);

            Assert.Multiple(() =>
            {
                Assert.That(operationalResults.Select(result => result.Element), Is.EqualTo(new[] { operational }));
                Assert.That(operationalResults[0].Message, Is.EqualTo("Entity 'Crew' is involved in Operational Capability 'Travel' but takes part in none of its operational processes or scenarios."));
                Assert.That(logicalResults.Select(result => result.Element), Is.EqualTo(new[] { realization }));
                Assert.That(logicalResults[0].RelatedElements, Is.EqualTo(new IAurigaElement[] { component }));
            });
        }

        [Test]
        [Meets("DWF_CA_07")]
        public void Verify_that_involved_actors_in_a_scenario_or_a_functional_chain_meet_DWF_CA_07()
        {
            var second = this.AddActor("second");
            var third = this.AddActor("third");
            var fourth = this.AddActor("fourth");

            this.Involve(this.capability, this.actor);
            this.Involve(this.capability, second);
            this.Involve(this.capability, third);
            this.Involve(this.capability, fourth);

            var shown = new SystemFunction { Id = "shown" };
            this.function.OwnedFunctions.Add(shown);
            Allocate(fourth, shown);
            this.AddFunctionLifeline(this.capability, shown);

            this.AddLifeline(this.capability, this.actor);

            var parent = new SystemFunction { Id = "parent" };
            var child = new SystemFunction { Id = "child" };
            parent.OwnedFunctions.Add(child);
            this.function.OwnedFunctions.Add(parent);

            Allocate(second, this.function);
            Allocate(third, child);

            var chain = this.AddInvolvedChain(this.capability, "chain");
            chain.OwnedFunctionalChainInvolvements.Add(new FunctionalChainInvolvementFunction { Id = "f1", Involved = this.function });
            chain.OwnedFunctionalChainInvolvements.Add(new FunctionalChainInvolvementFunction { Id = "f2", Involved = parent });

            Assert.That(RuleRunner.Run("DWF_CA_07", this.analysis), Is.Empty);
        }

        [Test]
        [Breaks("DWF_CA_08")]
        public void Verify_that_a_component_that_takes_part_but_is_not_involved_breaks_DWF_CA_08()
        {
            this.AddLifeline(this.capability, this.actor);
            this.AddLifeline(this.capability, this.actor);

            Allocate(this.system, this.function);

            var chain = this.AddInvolvedChain(this.capability, "chain");
            chain.OwnedFunctionalChainInvolvements.Add(new FunctionalChainInvolvementFunction { Id = "f1", Involved = this.function });

            var results = RuleRunner.Run("DWF_CA_08", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.capability, this.capability }));
                Assert.That(results.SelectMany(result => result.RelatedElements), Is.EquivalentTo(new IAurigaElement[] { this.actor, this.system }));
                Assert.That(results.Single(result => result.RelatedElements.Contains(this.actor)).Message, Is.EqualTo("System Component 'Operator' takes part in one of the functional chains or scenarios of Capability 'Take a picture' but is not involved in it."));
                Assert.That(results[0].Severity, Is.EqualTo(Severity.Warning));
            });
        }

        [Test]
        [Meets("DWF_CA_08")]
        public void Verify_that_components_that_take_part_and_are_involved_meet_DWF_CA_08()
        {
            this.AddLifeline(this.capability, this.actor);
            this.Involve(this.capability, this.actor);

            Allocate(this.system, this.function);
            this.Involve(this.capability, this.system);

            var chain = this.AddInvolvedChain(this.capability, "chain");
            chain.OwnedFunctionalChainInvolvements.Add(new FunctionalChainInvolvementFunction { Id = "f1", Involved = this.function });

            Assert.That(RuleRunner.Run("DWF_CA_08", this.analysis), Is.Empty);
        }

        [Test]
        [Breaks("DWF_CA_08")]
        public void Verify_that_a_component_whose_function_is_in_a_scenario_but_is_not_involved_breaks_DWF_CA_08()
        {
            Allocate(this.actor, this.function);
            this.AddFunctionLifeline(this.capability, this.function);

            var results = RuleRunner.Run("DWF_CA_08", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.capability }));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new IAurigaElement[] { this.actor }));
            });
        }

        [Test]
        [Breaks("DWF_CA_09")]
        public void Verify_that_an_owned_or_referenced_functional_chain_that_is_not_involved_breaks_DWF_CA_09()
        {
            var owned = new FunctionalChain { Id = "owned", Name = "Shoot" };
            var referenced = new FunctionalChain { Id = "referenced", Name = "Focus" };
            var deeper = new FunctionalChain { Id = "deeper", Name = "Measure" };

            this.capability.OwnedFunctionalChains.Add(owned);
            this.function.OwnedFunctionalChains.Add(referenced);
            this.function.OwnedFunctionalChains.Add(deeper);

            owned.OwnedFunctionalChainInvolvements.Add(new FunctionalChainReference { Id = "r1", Involved = referenced });
            referenced.OwnedFunctionalChainInvolvements.Add(new FunctionalChainReference { Id = "r2", Involved = deeper });
            deeper.OwnedFunctionalChainInvolvements.Add(new FunctionalChainReference { Id = "r3", Involved = owned });

            this.capability.OwnedFunctionalChainAbstractCapabilityInvolvements.Add(new FunctionalChainAbstractCapabilityInvolvement { Id = "i1", Involved = referenced });

            var results = RuleRunner.Run("DWF_CA_09", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.capability, this.capability }));
                Assert.That(results.SelectMany(result => result.RelatedElements), Is.EqualTo(new IAurigaElement[] { owned, deeper }));
                Assert.That(results[0].Message, Is.EqualTo("Functional Chain 'Shoot' is owned by Capability 'Take a picture', or referred to by a functional chain it owns, but the capability does not involve it."));
            });
        }

        [Test]
        [Meets("DWF_CA_09")]
        public void Verify_that_owned_and_referenced_functional_chains_that_are_involved_meet_DWF_CA_09()
        {
            var owned = new FunctionalChain { Id = "owned" };
            var referenced = this.AddInvolvedChain(this.capability, "referenced");

            this.capability.OwnedFunctionalChains.Add(owned);
            owned.OwnedFunctionalChainInvolvements.Add(new FunctionalChainReference { Id = "r1", Involved = referenced });
            this.capability.OwnedFunctionalChainAbstractCapabilityInvolvements.Add(new FunctionalChainAbstractCapabilityInvolvement { Id = "i1", Involved = owned });

            Assert.That(RuleRunner.Run("DWF_CA_09", this.analysis), Is.Empty);
        }

        [Test]
        [Breaks("DWF_CA_07")]
        public void Verify_that_an_involved_entity_or_logical_component_that_is_not_loaded_breaks_DWF_CA_07()
        {
            var entityInvolvement = new EntityOperationalCapabilityInvolvement { Id = "ei" };
            PointToUnloaded(entityInvolvement, nameof(IInvolvement.Involved), "Entity");
            var operational = new OperationalCapability { Id = "oc", Name = "Travel" };
            operational.OwnedEntityOperationalCapabilityInvolvements.Add(entityInvolvement);

            var operationalCapabilities = new OperationalCapabilityPkg { Id = "ocs" };
            operationalCapabilities.OwnedOperationalCapabilities.Add(operational);

            var componentInvolvement = new CapabilityRealizationInvolvement { Id = "ci" };
            PointToUnloaded(componentInvolvement, nameof(IInvolvement.Involved), "LogicalComponent");
            var realization = new CapabilityRealization { Id = "cr", Name = "Take a sharp picture" };
            realization.OwnedCapabilityRealizationInvolvements.Add(componentInvolvement);

            var realizations = new CapabilityRealizationPkg { Id = "realizations" };
            realizations.OwnedCapabilityRealizations.Add(realization);

            var operationalResults = RuleRunner.Run("DWF_CA_07", new OperationalAnalysis { Id = "oa", OwnedAbstractCapabilityPkg = operationalCapabilities });
            var logicalResults = RuleRunner.Run("DWF_CA_07", new LogicalArchitecture { Id = "la", OwnedAbstractCapabilityPkg = realizations });

            Assert.Multiple(() =>
            {
                Assert.That(operationalResults.Select(result => result.Element), Is.EqualTo(new[] { operational }));
                Assert.That(operationalResults[0].Message, Is.EqualTo("A component of a file that is not loaded is involved in Operational Capability 'Travel' but takes part in none of its operational processes or scenarios."));
                Assert.That(operationalResults[0].RelatedElements, Is.EqualTo(new IAurigaElement[] { entityInvolvement }));
                Assert.That(logicalResults.Select(result => result.Element), Is.EqualTo(new[] { realization }));
                Assert.That(logicalResults[0].RelatedElements, Is.EqualTo(new IAurigaElement[] { componentInvolvement }));
            });
        }

        [Test]
        [Meets("DWF_CA_07")]
        public void Verify_that_an_involved_system_component_that_is_not_loaded_meets_DWF_CA_07()
        {
            // a component of the system analysis of a file that is not loaded is not an actor
            var involvement = new CapabilityInvolvement { Id = "elsewhere" };
            PointToUnloaded(involvement, nameof(IInvolvement.Involved), "SystemComponent");
            this.capability.OwnedCapabilityInvolvements.Add(involvement);

            var ofRealization = new CapabilityRealizationInvolvement { Id = "ci" };
            PointToUnloaded(ofRealization, nameof(IInvolvement.Involved), "SystemComponent");
            var realization = new CapabilityRealization { Id = "cr", Name = "Take a sharp picture" };
            realization.OwnedCapabilityRealizationInvolvements.Add(ofRealization);

            var realizations = new CapabilityRealizationPkg { Id = "realizations" };
            realizations.OwnedCapabilityRealizations.Add(realization);

            Assert.Multiple(() =>
            {
                Assert.That(RuleRunner.Run("DWF_CA_07", this.analysis), Is.Empty);
                Assert.That(RuleRunner.Run("DWF_CA_07", new LogicalArchitecture { Id = "la", OwnedAbstractCapabilityPkg = realizations }), Is.Empty);
            });
        }

        [Test]
        [Meets("DWF_CA_07")]
        public void Verify_that_a_part_of_a_type_that_is_not_loaded_and_no_component_meets_DWF_CA_07()
        {
            this.Involve(this.capability, this.actor);

            Assert.That(RuleRunner.Run("DWF_CA_07", this.analysis).Select(result => result.Element), Is.EqualTo(new[] { this.capability }));

            // Capella cannot work out the components of the scenario, and reports nothing
            this.AddLifelineOfUnloaded(this.capability, "Class");

            Assert.That(RuleRunner.Run("DWF_CA_07", this.analysis), Is.Empty);
        }

        [Test]
        [Breaks("DWF_CA_08")]
        public void Verify_that_a_part_of_a_component_that_is_not_loaded_breaks_DWF_CA_08()
        {
            var part = this.AddLifelineOfUnloaded(this.capability, "SystemComponent");

            // the capability involves a component of a file that is not loaded too, but it is never the same one
            var involvement = new CapabilityInvolvement { Id = "elsewhere" };
            PointToUnloaded(involvement, nameof(IInvolvement.Involved), "SystemComponent");
            this.capability.OwnedCapabilityInvolvements.Add(involvement);

            var results = RuleRunner.Run("DWF_CA_08", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.capability }));
                Assert.That(results[0].Message, Is.EqualTo("A component of a file that is not loaded, the type of Part 'Elsewhere', takes part in one of the functional chains or scenarios of Capability 'Take a picture' but is not involved in it."));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new IAurigaElement[] { part }));
            });
        }

        [Test]
        [Meets("DWF_CA_08")]
        public void Verify_that_a_part_of_a_type_that_is_not_loaded_and_no_component_meets_DWF_CA_08()
        {
            this.AddLifeline(this.capability, this.actor);

            Assert.That(RuleRunner.Run("DWF_CA_08", this.analysis).Select(result => result.Element), Is.EqualTo(new[] { this.capability }));

            // Capella cannot work out the components of the scenario, and reports nothing
            this.AddLifelineOfUnloaded(this.capability, "Class");

            Assert.That(RuleRunner.Run("DWF_CA_08", this.analysis), Is.Empty);
        }

        [Test]
        [Breaks("DWF_CA_09")]
        public void Verify_that_a_reference_to_a_functional_chain_that_is_not_loaded_breaks_DWF_CA_09()
        {
            var owned = new FunctionalChain { Id = "owned", Name = "Owned" };
            this.capability.OwnedFunctionalChains.Add(owned);
            this.capability.OwnedFunctionalChainAbstractCapabilityInvolvements.Add(new FunctionalChainAbstractCapabilityInvolvement { Id = "involvement of owned", Involved = owned });

            var reference = new FunctionalChainReference { Id = "reference" };
            PointToUnloaded(reference, nameof(IInvolvement.Involved), "FunctionalChain");
            owned.OwnedFunctionalChainInvolvements.Add(reference);

            // a function of a file that is not loaded is no functional chain
            var function = new FunctionalChainInvolvementFunction { Id = "function of chain" };
            PointToUnloaded(function, nameof(IInvolvement.Involved), "SystemFunction");
            owned.OwnedFunctionalChainInvolvements.Add(function);

            var results = RuleRunner.Run("DWF_CA_09", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.capability }));
                Assert.That(results[0].Message, Is.EqualTo("A functional chain of a file that is not loaded is referred to by a functional chain of Capability 'Take a picture', but the capability does not involve it."));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new IAurigaElement[] { reference }));
            });
        }

        /// <summary>
        /// Makes a reference of an element look like one that was read from a file and leads to an element
        /// of a file that is not loaded.
        /// </summary>
        /// <param name="owner">the element that has the reference</param>
        /// <param name="propertyName">the name of the reference property</param>
        /// <param name="typeName">the name of the class the file gives for the target</param>
        private static void PointToUnloaded(IAurigaElement owner, string propertyName, string typeName)
        {
            var identifier = "other.capellafragment#missing" + propertyName;

            owner.SingleValueReferencePropertyIdentifiers[propertyName] = identifier;
            owner.ReferenceTypes[identifier] = new ReferenceType("other", "http://www.polarsys.org/capella/core/other/7.0.0", typeName);
        }

        /// <summary>
        /// Allocates a function to a component.
        /// </summary>
        /// <param name="component">the component</param>
        /// <param name="allocated">the function</param>
        private static void Allocate(SystemComponent component, SystemFunction allocated)
        {
            component.OwnedFunctionalAllocation.Add(new ComponentFunctionalAllocation { Id = "allocation of " + allocated.Id, SourceElement = component, TargetElement = allocated });
        }

        /// <summary>
        /// Adds an actor to the system analysis.
        /// </summary>
        /// <param name="id">the identifier and name of the actor</param>
        /// <returns>the actor</returns>
        private SystemComponent AddActor(string id)
        {
            var added = new SystemComponent { Id = id, Name = id, Actor = true };
            this.analysis.OwnedSystemComponentPkg.OwnedSystemComponents.Add(added);

            return added;
        }

        /// <summary>
        /// Involves a component in a capability.
        /// </summary>
        /// <param name="involving">the capability</param>
        /// <param name="component">the component</param>
        private void Involve(Capability involving, SystemComponent component)
        {
            involving.OwnedCapabilityInvolvements.Add(new CapabilityInvolvement { Id = "involvement of " + component.Id, Involved = component });
        }

        /// <summary>
        /// Gives a capability a scenario with a lifeline for a component.
        /// </summary>
        /// <param name="owner">the capability</param>
        /// <param name="component">the component</param>
        private void AddLifeline(Capability owner, SystemComponent component)
        {
            var count = owner.OwnedScenarios.Count;
            var part = new Part { Id = $"part {count} of {component.Id}", AbstractType = component };
            this.analysis.OwnedSystemComponentPkg.OwnedParts.Add(part);

            var scenario = new Scenario { Id = $"scenario {count}" };
            scenario.OwnedInstanceRoles.Add(new InstanceRole { Id = $"role {count}", RepresentedInstance = part });
            scenario.OwnedInstanceRoles.Add(new InstanceRole { Id = $"empty role {count}" });
            owner.OwnedScenarios.Add(scenario);
        }

        /// <summary>
        /// Gives a capability a scenario with a lifeline for a part whose type is in a file that is not
        /// loaded.
        /// </summary>
        /// <param name="owner">the capability</param>
        /// <param name="typeName">the name of the class the file gives for the type</param>
        /// <returns>the part</returns>
        private Part AddLifelineOfUnloaded(Capability owner, string typeName)
        {
            var part = new Part { Id = "part of elsewhere", Name = "Elsewhere" };
            PointToUnloaded(part, nameof(IAbstractTypedElement.AbstractType), typeName);
            this.analysis.OwnedSystemComponentPkg.OwnedParts.Add(part);

            var scenario = new Scenario { Id = "scenario of elsewhere" };
            scenario.OwnedInstanceRoles.Add(new InstanceRole { Id = "role of elsewhere", RepresentedInstance = part });
            scenario.OwnedInstanceRoles.Add(new InstanceRole { Id = "second role of elsewhere", RepresentedInstance = part });
            owner.OwnedScenarios.Add(scenario);

            return part;
        }

        /// <summary>
        /// Gives a capability a scenario with a lifeline for a function.
        /// </summary>
        /// <param name="owner">the capability</param>
        /// <param name="shown">the function</param>
        private void AddFunctionLifeline(Capability owner, SystemFunction shown)
        {
            var scenario = new Scenario { Id = $"functional scenario {owner.OwnedScenarios.Count}" };
            scenario.OwnedInstanceRoles.Add(new InstanceRole { Id = "role of " + shown.Id, RepresentedInstance = shown });
            owner.OwnedScenarios.Add(scenario);
        }

        /// <summary>
        /// Adds a functional chain to the root function and involves it in a capability.
        /// </summary>
        /// <param name="involving">the capability</param>
        /// <param name="id">the identifier and name of the chain</param>
        /// <returns>the functional chain</returns>
        private FunctionalChain AddInvolvedChain(Capability involving, string id)
        {
            var chain = new FunctionalChain { Id = id, Name = id };
            this.function.OwnedFunctionalChains.Add(chain);
            involving.OwnedFunctionalChainAbstractCapabilityInvolvements.Add(new FunctionalChainAbstractCapabilityInvolvement { Id = "involvement of " + id, Involved = chain });

            return chain;
        }
    }
}
