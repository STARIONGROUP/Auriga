// ------------------------------------------------------------------------------------------------
// <copyright file="DesignCoverageRulesTestFixture.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Tests.Rules.DesignCoverage
{
    using System.Collections.Generic;
    using System.Linq;

    using Auriga.Core;
    using Auriga.Model.Capellacore;
    using Auriga.Model.Cs;
    using Auriga.Model.Ctx;
    using Auriga.Model.Fa;
    using Auriga.Model.Interaction;

    using NUnit.Framework;

    /// <summary>
    /// Tests the checks of the category <c>design/coverage</c>. Each rule has a test with a model that breaks
    /// it, and one with a model the rule applies to and that meets it.
    /// </summary>
    [TestFixture]
    public class DesignCoverageRulesTestFixture
    {
        private SystemAnalysis analysis = null!;

        private SystemComponent system = null!;

        private SystemComponent actor = null!;

        private Mission mission = null!;

        private Capability capability = null!;

        private SystemFunction function = null!;

        [SetUp]
        public void SetUp()
        {
            this.system = new SystemComponent { Id = "system", Name = "System" };
            this.actor = new SystemComponent { Id = "actor", Name = "Operator", Actor = true };
            this.mission = new Mission { Id = "mission", Name = "Observe" };
            this.capability = new Capability { Id = "capability", Name = "Take a picture" };
            this.function = new SystemFunction { Id = "function", Name = "Root" };

            var components = new SystemComponentPkg { Id = "components" };
            components.OwnedSystemComponents.Add(this.system);
            components.OwnedSystemComponents.Add(this.actor);

            var missions = new MissionPkg { Id = "missions" };
            missions.OwnedMissions.Add(this.mission);

            var capabilities = new CapabilityPkg { Id = "capabilities" };
            capabilities.OwnedCapabilities.Add(this.capability);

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
        [Breaks("DCOV_01")]
        public void Verify_that_an_interface_nobody_uses_breaks_DCOV_01()
        {
            var unused = this.AddInterface();

            var results = RuleRunner.Run("DCOV_01", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { unused }));
                Assert.That(results[0].Message, Is.EqualTo("Interface 'Commands' is not used by a component and not required by a component port."));
                Assert.That(results[0].Severity, Is.EqualTo(Severity.Warning));
            });
        }

        [Test]
        [Meets("DCOV_01")]
        public void Verify_that_an_interface_that_is_used_or_required_meets_DCOV_01()
        {
            this.system.OwnedInterfaceUses.Add(new InterfaceUse { Id = "use", UsedInterface = this.AddInterface() });

            var port = new ComponentPort { Id = "port" };
            port.RequiredInterfaces.Add(this.AddInterface());
            this.actor.OwnedFeatures.Add(port);

            Assert.That(RuleRunner.Run("DCOV_01", this.analysis), Is.Empty);
        }

        [Test]
        [Breaks("DCOV_02")]
        public void Verify_that_a_capability_no_mission_exploits_breaks_DCOV_02()
        {
            Assert.That(RuleRunner.Run("DCOV_02", this.analysis).Select(result => result.Element), Is.EqualTo(new[] { this.capability }));
        }

        [Test]
        [Meets("DCOV_02")]
        public void Verify_that_a_capability_meets_DCOV_02_through_a_mission_an_including_or_a_more_general_capability()
        {
            this.Exploit(this.capability);

            var included = this.AddCapability("included");
            this.capability.Includes.Add(new AbstractCapabilityInclude { Id = "include", Included = included });

            var special = this.AddCapability("special");
            special.SuperGeneralizations.Add(new AbstractCapabilityGeneralization { Id = "generalization", Super = included });

            Assert.That(RuleRunner.Run("DCOV_02", this.analysis), Is.Empty);
        }

        [Test]
        [Breaks("DCOV_03")]
        public void Verify_that_a_mission_without_a_capability_breaks_DCOV_03()
        {
            var results = RuleRunner.Run("DCOV_03", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.mission }));
                Assert.That(results[0].Severity, Is.EqualTo(Severity.Error));
            });
        }

        [Test]
        [Meets("DCOV_03")]
        public void Verify_that_a_mission_that_exploits_a_capability_meets_DCOV_03()
        {
            this.Exploit(this.capability);

            Assert.That(RuleRunner.Run("DCOV_03", this.analysis), Is.Empty);
        }

        [Test]
        [Breaks("DCOV_04")]
        public void Verify_that_a_mission_that_involves_only_the_system_breaks_DCOV_04()
        {
            this.mission.OwnedMissionInvolvements.Add(new MissionInvolvement { Id = "involvement", Involved = this.system });

            Assert.That(RuleRunner.Run("DCOV_04", this.analysis).Select(result => result.Element), Is.EqualTo(new[] { this.mission }));
        }

        [Test]
        [Meets("DCOV_04")]
        public void Verify_that_a_mission_that_involves_an_actor_meets_DCOV_04()
        {
            this.mission.OwnedMissionInvolvements.Add(new MissionInvolvement { Id = "involvement", Involved = this.actor });

            Assert.That(RuleRunner.Run("DCOV_04", this.analysis), Is.Empty);
        }

        [Test]
        [Breaks("DCOV_05")]
        public void Verify_that_a_mission_without_the_actor_of_its_capability_breaks_DCOV_05()
        {
            this.Exploit(this.capability);
            this.Involve(this.capability, this.actor);
            this.Involve(this.capability, this.system);

            var results = RuleRunner.Run("DCOV_05", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results, Has.Count.EqualTo(1), "the system itself does not count");
                Assert.That(results[0].Element, Is.SameAs(this.mission));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new Auriga.Core.IAurigaElement[] { this.actor, this.capability }));
            });
        }

        [Test]
        [Meets("DCOV_05")]
        public void Verify_that_a_mission_with_the_actor_of_its_capability_meets_DCOV_05()
        {
            this.Exploit(this.capability);
            this.Involve(this.capability, this.actor);
            this.mission.OwnedMissionInvolvements.Add(new MissionInvolvement { Id = "involvement", Involved = this.actor });

            Assert.That(RuleRunner.Run("DCOV_05", this.analysis), Is.Empty);
        }

        [Test]
        [Breaks("DCOV_06")]
        public void Verify_that_an_actor_without_a_capability_breaks_DCOV_06()
        {
            Assert.That(RuleRunner.Run("DCOV_06", this.analysis).Select(result => result.Element), Is.EqualTo(new[] { this.actor }), "the system itself does not count");
        }

        [Test]
        [Meets("DCOV_06")]
        public void Verify_that_an_actor_in_a_capability_meets_DCOV_06()
        {
            this.Involve(this.capability, this.actor);

            Assert.That(RuleRunner.Run("DCOV_06", this.analysis), Is.Empty);
        }

        [Test]
        [Breaks("DCOV_07")]
        public void Verify_that_a_capability_without_an_actor_breaks_DCOV_07()
        {
            this.Involve(this.capability, this.system);

            Assert.That(RuleRunner.Run("DCOV_07", this.analysis).Select(result => result.Element), Is.EqualTo(new[] { this.capability }));
        }

        [Test]
        [Meets("DCOV_07")]
        public void Verify_that_a_capability_with_an_actor_of_its_own_or_of_a_more_general_capability_meets_DCOV_07()
        {
            this.Involve(this.capability, this.actor);

            var special = this.AddCapability("special");
            special.SuperGeneralizations.Add(new AbstractCapabilityGeneralization { Id = "generalization", Super = this.capability });

            Assert.That(RuleRunner.Run("DCOV_07", this.analysis), Is.Empty);
        }

        [Test]
        [Breaks("DCOV_08")]
        public void Verify_that_an_actor_in_no_scenario_of_its_capability_breaks_DCOV_08()
        {
            this.Involve(this.capability, this.actor);
            this.capability.OwnedScenarios.Add(new Scenario { Id = "scenario" });

            var results = RuleRunner.Run("DCOV_08", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.actor }));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new[] { this.capability }));
            });
        }

        [Test]
        [Meets("DCOV_08")]
        public void Verify_that_an_actor_in_a_scenario_of_its_capability_meets_DCOV_08()
        {
            this.Involve(this.capability, this.actor);

            var part = new Part { Id = "part", AbstractType = this.actor };
            this.analysis.OwnedSystemComponentPkg.OwnedParts.Add(part);

            var scenario = new Scenario { Id = "scenario" };
            scenario.OwnedInstanceRoles.Add(new InstanceRole { Id = "role", RepresentedInstance = part });
            this.capability.OwnedScenarios.Add(scenario);

            Assert.That(RuleRunner.Run("DCOV_08", this.analysis), Is.Empty);
        }

        [Test]
        [Breaks("DCOV_09")]
        public void Verify_that_a_component_port_without_anything_breaks_DCOV_09()
        {
            var port = new ComponentPort { Id = "port", Name = "CP 1" };
            this.system.OwnedFeatures.Add(port);

            Assert.That(RuleRunner.Run("DCOV_09", this.analysis).Select(result => result.Element), Is.EqualTo(new[] { port }));
        }

        [Test]
        [Meets("DCOV_09")]
        public void Verify_that_a_component_port_with_an_exchange_or_an_interface_meets_DCOV_09()
        {
            var connected = new ComponentPort { Id = "connected" };
            var providing = new ComponentPort { Id = "providing" };
            var requiring = new ComponentPort { Id = "requiring" };
            providing.ProvidedInterfaces.Add(this.AddInterface());
            requiring.RequiredInterfaces.Add(this.AddInterface());
            this.system.OwnedFeatures.Add(connected);
            this.system.OwnedFeatures.Add(providing);
            this.actor.OwnedFeatures.Add(requiring);
            this.system.OwnedComponentExchanges.Add(new ComponentExchange { Id = "exchange", Source = connected, Target = requiring });

            Assert.That(RuleRunner.Run("DCOV_09", this.analysis), Is.Empty);
        }

        [Test]
        [Breaks("DCOV_10")]
        public void Verify_that_function_ports_without_an_exchange_break_DCOV_10()
        {
            var input = new FunctionInputPort { Id = "input" };
            var output = new FunctionOutputPort { Id = "output" };
            this.function.Inputs.Add(input);
            this.function.Outputs.Add(output);

            // An exchange in the wrong direction does not count.
            this.function.OwnedFunctionalExchanges.Add(new FunctionalExchange { Id = "exchange", Source = input, Target = output });

            Assert.That(RuleRunner.Run("DCOV_10", this.analysis).Select(result => result.Element), Is.EquivalentTo(new Auriga.Core.IAurigaElement[] { input, output }));
        }

        [Test]
        [Meets("DCOV_10")]
        public void Verify_that_function_ports_with_an_exchange_meet_DCOV_10()
        {
            var input = new FunctionInputPort { Id = "input" };
            var output = new FunctionOutputPort { Id = "output" };
            this.function.Inputs.Add(input);
            this.function.Outputs.Add(output);
            this.function.OwnedFunctionalExchanges.Add(new FunctionalExchange { Id = "exchange", Source = output, Target = input });

            Assert.That(RuleRunner.Run("DCOV_10", this.analysis), Is.Empty);
        }

        [Test]
        [Breaks("DCOV_11")]
        public void Verify_that_a_physical_port_without_a_link_breaks_DCOV_11()
        {
            var port = new PhysicalPort { Id = "port" };
            this.system.OwnedFeatures.Add(port);

            Assert.That(RuleRunner.Run("DCOV_11", this.analysis).Select(result => result.Element), Is.EqualTo(new[] { port }));
        }

        [Test]
        [Meets("DCOV_11")]
        public void Verify_that_a_physical_port_with_a_link_meets_DCOV_11()
        {
            var port = new PhysicalPort { Id = "port" };
            this.system.OwnedFeatures.Add(port);

            var link = new PhysicalLink { Id = "link" };
            link.LinkEnds.Add(port);
            this.system.OwnedPhysicalLinks.Add(link);

            Assert.That(RuleRunner.Run("DCOV_11", this.analysis), Is.Empty);
        }

        [Test]
        [Meets("DCOV_03")]
        public void Verify_that_a_mission_that_exploits_a_capability_that_is_not_loaded_meets_DCOV_03()
        {
            var exploitation = new CapabilityExploitation { Id = "exploitation" };
            this.mission.OwnedCapabilityExploitations.Add(exploitation);

            Assert.That(RuleRunner.Run("DCOV_03", this.analysis).Select(result => result.Element), Is.EqualTo(new[] { this.mission }));

            PointToUnloaded(exploitation, nameof(ICapabilityExploitation.Capability), "Capability");

            Assert.That(RuleRunner.Run("DCOV_03", this.analysis), Is.Empty);
        }

        [Test]
        [Breaks("DCOV_05")]
        public void Verify_that_a_capability_with_a_component_that_is_not_loaded_breaks_DCOV_05()
        {
            this.Exploit(this.capability);
            this.Involve(this.capability, this.actor);

            var involvement = new CapabilityInvolvement { Id = "elsewhere" };
            PointToUnloaded(involvement, nameof(IInvolvement.Involved), "SystemComponent");
            this.capability.OwnedCapabilityInvolvements.Add(involvement);

            // the mission involves a component of a file that is not loaded too, but it is never the same one
            var ofMission = new MissionInvolvement { Id = "elsewhere of mission" };
            PointToUnloaded(ofMission, nameof(IInvolvement.Involved), "SystemComponent");
            this.mission.OwnedMissionInvolvements.Add(ofMission);
            this.mission.OwnedMissionInvolvements.Add(new MissionInvolvement { Id = "mi", Involved = this.actor });

            var results = RuleRunner.Run("DCOV_05", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.mission }));
                Assert.That(results[0].Message, Is.EqualTo("A system component of a file that is not loaded is involved in Capability 'Take a picture' but not in Mission 'Observe', which exploits that capability."));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new IAurigaElement[] { this.capability }));
            });
        }

        [Test]
        [Meets("DCOV_05")]
        public void Verify_that_an_involved_element_that_is_not_loaded_and_no_system_component_meets_DCOV_05()
        {
            this.Exploit(this.capability);

            var involvement = new CapabilityInvolvement { Id = "elsewhere" };
            PointToUnloaded(involvement, nameof(IInvolvement.Involved), "Entity");
            this.capability.OwnedCapabilityInvolvements.Add(involvement);

            // an identifier of the same file that does not exist leads nowhere
            var dangling = new CapabilityInvolvement { Id = "dangling" };
            dangling.SingleValueReferencePropertyIdentifiers[nameof(IInvolvement.Involved)] = "gone";
            this.capability.OwnedCapabilityInvolvements.Add(dangling);

            Assert.That(RuleRunner.Run("DCOV_05", this.analysis), Is.Empty);
        }

        [Test]
        [Meets("DCOV_09")]
        public void Verify_that_a_component_port_with_an_interface_that_is_not_loaded_meets_DCOV_09()
        {
            var providing = new ComponentPort { Id = "providing" };
            var requiring = new ComponentPort { Id = "requiring" };
            AddUnresolved(providing, nameof(IComponentPort.ProvidedInterfaces), "other.capellafragment#provided");
            AddUnresolved(requiring, nameof(IComponentPort.RequiredInterfaces), "other.capellafragment#required");
            this.system.OwnedFeatures.Add(providing);
            this.system.OwnedFeatures.Add(requiring);

            Assert.That(RuleRunner.Run("DCOV_09", this.analysis), Is.Empty);
        }

        [Test]
        [Breaks("DCOV_09")]
        public void Verify_that_a_component_port_with_an_interface_that_does_not_exist_breaks_DCOV_09()
        {
            var port = new ComponentPort { Id = "port" };
            AddUnresolved(port, nameof(IComponentPort.ProvidedInterfaces), "gone");
            this.system.OwnedFeatures.Add(port);

            Assert.That(RuleRunner.Run("DCOV_09", this.analysis).Select(result => result.Element), Is.EqualTo(new[] { port }));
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
        /// Makes a list of references of a port look like one that was read from a file and has a value that
        /// did not lead to an element.
        /// </summary>
        /// <param name="owner">the port that has the references</param>
        /// <param name="propertyName">the name of the reference property</param>
        /// <param name="identifier">the identifier as the file has it</param>
        private static void AddUnresolved(ComponentPort owner, string propertyName, string identifier)
        {
            if (!owner.MultiValueReferencePropertyIdentifiers.TryGetValue(propertyName, out var identifiers))
            {
                identifiers = new List<string>();
                owner.MultiValueReferencePropertyIdentifiers[propertyName] = identifiers;
            }

            identifiers.Add(identifier);
        }

        /// <summary>
        /// Adds an interface to the system analysis.
        /// </summary>
        private Interface AddInterface()
        {
            this.analysis.OwnedInterfacePkg ??= new InterfacePkg { Id = "interfaces" };

            var added = new Interface { Id = "interface" + this.analysis.OwnedInterfacePkg.OwnedInterfaces.Count, Name = "Commands" };
            this.analysis.OwnedInterfacePkg.OwnedInterfaces.Add(added);

            return added;
        }

        /// <summary>
        /// Adds a capability to the system analysis.
        /// </summary>
        private Capability AddCapability(string id)
        {
            var added = new Capability { Id = id, Name = id };
            ((CapabilityPkg)this.analysis.OwnedAbstractCapabilityPkg).OwnedCapabilities.Add(added);

            return added;
        }

        /// <summary>
        /// Lets the mission exploit a capability.
        /// </summary>
        private void Exploit(Capability exploited)
        {
            this.mission.OwnedCapabilityExploitations.Add(new CapabilityExploitation { Id = "exploitation", Capability = exploited });
        }

        /// <summary>
        /// Involves a component in a capability.
        /// </summary>
        private void Involve(Capability involving, SystemComponent component)
        {
            involving.OwnedCapabilityInvolvements.Add(new CapabilityInvolvement { Id = "involvement of " + component.Id, Involved = component });
        }
    }
}
