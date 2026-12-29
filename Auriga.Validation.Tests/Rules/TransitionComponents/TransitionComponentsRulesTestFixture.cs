// ------------------------------------------------------------------------------------------------
// <copyright file="TransitionComponentsRulesTestFixture.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Tests.Rules.TransitionComponents
{
    using System.Linq;

    using Auriga.Core;
    using Auriga.Model.Capellacommon;
    using Auriga.Model.Capellamodeller;
    using Auriga.Model.Cs;
    using Auriga.Model.Ctx;
    using Auriga.Model.Epbs;
    using Auriga.Model.Fa;
    using Auriga.Model.Information;
    using Auriga.Model.La;
    using Auriga.Model.Modellingcore;
    using Auriga.Model.Pa;

    using NUnit.Framework;

    /// <summary>
    /// Tests the checks of the category <c>transition/consistency/components</c>. Each rule has a test with a
    /// model that breaks it, and one with a model the rule applies to and that meets it. The model has a
    /// system analysis with a system and an actor, a logical architecture with a root component that is made
    /// of a controller, and a physical architecture with a root component that holds a board. Nothing
    /// realizes anything until a test says so.
    /// </summary>
    [TestFixture]
    public class TransitionComponentsRulesTestFixture
    {
        private SystemEngineering engineering = null!;

        private SystemAnalysis analysis = null!;

        private SystemComponent system = null!;

        private SystemComponent systemActor = null!;

        private SystemFunction systemFunction = null!;

        private LogicalArchitecture logical = null!;

        private LogicalComponent logicalSystem = null!;

        private LogicalComponent controller = null!;

        private LogicalComponent logicalActor = null!;

        private LogicalFunction logicalFunction = null!;

        private PhysicalArchitecture physical = null!;

        private PhysicalComponent physicalSystem = null!;

        private PhysicalComponent board = null!;

        private int counter;

        [SetUp]
        public void SetUp()
        {
            this.counter = 0;

            this.system = new SystemComponent { Id = "system", Name = "System" };
            this.systemActor = new SystemComponent { Id = "systemActor", Name = "Operator", Actor = true };
            this.systemFunction = new SystemFunction { Id = "systemFunction", Name = "Measure" };

            var systemComponents = new SystemComponentPkg { Id = "systemComponents" };
            systemComponents.OwnedSystemComponents.Add(this.systemActor);
            systemComponents.OwnedSystemComponents.Add(this.system);

            var systemFunctions = new SystemFunctionPkg { Id = "systemFunctions" };
            systemFunctions.OwnedSystemFunctions.Add(this.systemFunction);

            this.analysis = new SystemAnalysis { Id = "analysis", Name = "System Analysis", OwnedSystemComponentPkg = systemComponents, OwnedFunctionPkg = systemFunctions };

            this.logicalSystem = new LogicalComponent { Id = "logicalSystem", Name = "Logical System" };
            this.controller = new LogicalComponent { Id = "controller", Name = "Controller" };
            this.logicalActor = new LogicalComponent { Id = "logicalActor", Name = "Trained operator", Actor = true };
            this.logicalFunction = new LogicalFunction { Id = "logicalFunction", Name = "Measure precisely" };
            this.logicalSystem.OwnedLogicalComponents.Add(this.controller);
            this.logicalSystem.OwnedFeatures.Add(new Part { Id = "controllerPart", Name = "Controller", AbstractType = this.controller });

            var logicalComponents = new LogicalComponentPkg { Id = "logicalComponents" };
            logicalComponents.OwnedLogicalComponents.Add(this.logicalSystem);
            logicalComponents.OwnedLogicalComponents.Add(this.logicalActor);

            var logicalFunctions = new LogicalFunctionPkg { Id = "logicalFunctions" };
            logicalFunctions.OwnedLogicalFunctions.Add(this.logicalFunction);

            this.logical = new LogicalArchitecture { Id = "logical", Name = "Logical Architecture", OwnedLogicalComponentPkg = logicalComponents, OwnedFunctionPkg = logicalFunctions };

            this.physicalSystem = new PhysicalComponent { Id = "physicalSystem", Name = "Physical System" };
            this.board = new PhysicalComponent { Id = "board", Name = "Board" };
            this.physicalSystem.OwnedPhysicalComponents.Add(this.board);

            var physicalComponents = new PhysicalComponentPkg { Id = "physicalComponents" };
            physicalComponents.OwnedPhysicalComponents.Add(this.physicalSystem);

            this.physical = new PhysicalArchitecture { Id = "physical", Name = "Physical Architecture", OwnedPhysicalComponentPkg = physicalComponents };

            this.engineering = new SystemEngineering { Id = "engineering", Name = "Engineering" };
            this.engineering.OwnedArchitectures.Add(this.analysis);
            this.engineering.OwnedArchitectures.Add(this.logical);
            this.engineering.OwnedArchitectures.Add(this.physical);
        }

        [Test]
        [Breaks("TC_DC_01")]
        public void Verify_that_a_port_allocation_of_a_function_port_outside_a_realizing_function_breaks_TC_DC_01()
        {
            var (allocation, _, logicalPorts) = this.AddRealizedPortAllocation();

            var results = RuleRunner.Run("TC_DC_01", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { allocation }));
                Assert.That(results[0].Message, Is.EqualTo("The ports of the allocation of Function Input Port 'logicalIn' do not follow the ports of the port allocation of the previous level that it realizes."));
                Assert.That(results[0].RelatedElements, Does.Contain(logicalPorts.Function));
                Assert.That(results[0].Severity, Is.EqualTo(Severity.Warning));
            });
        }

        [Test]
        [Breaks("TC_DC_01")]
        public void Verify_that_a_port_allocation_of_a_component_port_that_does_not_realize_breaks_TC_DC_01()
        {
            var (allocation, systemPorts, logicalPorts) = this.AddRealizedPortAllocation();
            this.Trace(logicalPorts.Function, systemPorts.Function);
            this.Trace(this.logicalFunction, this.systemFunction);

            Assert.That(RuleRunner.Run("TC_DC_01", this.engineering).Select(result => result.Element), Is.EqualTo(new[] { allocation }));
        }

        [Test]
        [Meets("TC_DC_01")]
        public void Verify_that_a_port_allocation_whose_ports_follow_the_realized_ones_meets_TC_DC_01()
        {
            var (_, systemPorts, logicalPorts) = this.AddRealizedPortAllocation();
            this.Trace(logicalPorts.Function, systemPorts.Function);
            this.Trace(this.logicalFunction, this.systemFunction);
            this.Trace(logicalPorts.Component, systemPorts.Component);

            Assert.That(RuleRunner.Run("TC_DC_01", this.engineering), Is.Empty);
        }

        [Test]
        [Meets("TC_DC_01")]
        public void Verify_that_a_port_allocation_meets_TC_DC_01_through_a_delegated_port()
        {
            var (_, systemPorts, logicalPorts) = this.AddRealizedPortAllocation();
            this.Trace(logicalPorts.Function, systemPorts.Function);
            this.Trace(this.logicalFunction, this.systemFunction);

            var outer = AddComponentPort(this.logicalSystem, "outer");
            this.logicalSystem.OwnedComponentExchanges.Add(new ComponentExchange { Id = "delegation", Kind = ComponentExchangeKind.DELEGATION, Source = outer, Target = logicalPorts.Component });
            this.Trace(outer, systemPorts.Component);

            Assert.That(RuleRunner.Run("TC_DC_01", this.engineering), Is.Empty);
        }

        [Test]
        public void Verify_that_TC_DC_01_reports_nothing_for_an_allocation_without_a_port_or_without_a_realized_allocation()
        {
            var (allocation, _, _) = this.AddRealizedPortAllocation();
            allocation.TargetElement = null!;

            var port = AddComponentPort(this.controller, "lonely");
            port.OwnedPortAllocations.Add(new PortAllocation { Id = "lonelyAllocation", SourceElement = port, TargetElement = AddInput(this.logicalFunction, "lonelyIn") });

            Assert.That(RuleRunner.Run("TC_DC_01", this.engineering), Is.Empty);
        }

        [Test]
        [Breaks("TC_DC_02")]
        public void Verify_that_a_port_realization_from_something_else_than_a_port_breaks_TC_DC_02()
        {
            var port = AddComponentPort(this.system, "systemPort");
            port.OwnedPortRealizations.Add(new PortRealization { Id = "realization", SourceElement = this.controller, TargetElement = port });

            var results = RuleRunner.Run("TC_DC_02", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { port }));
                Assert.That(results[0].Message, Is.EqualTo("Component Port 'systemPort' is the target of a port realization that does not come from a port."));
                Assert.That(results[0].Severity, Is.EqualTo(Severity.Error));
            });
        }

        [Test]
        [Meets("TC_DC_02")]
        public void Verify_that_a_port_realization_from_a_port_meets_TC_DC_02()
        {
            var port = AddComponentPort(this.system, "systemPort");
            var realizing = AddComponentPort(this.controller, "logicalPort");
            realizing.OwnedPortRealizations.Add(new PortRealization { Id = "realization", SourceElement = realizing, TargetElement = port });
            this.Trace(this.controller, port);

            Assert.That(RuleRunner.Run("TC_DC_02", this.engineering), Is.Empty);
        }

        [Test]
        [Breaks("TC_DC_03")]
        public void Verify_that_a_logical_architecture_realization_from_another_architecture_breaks_TC_DC_03()
        {
            this.physical.OwnedLogicalArchitectureRealizations.Add(new LogicalArchitectureRealization { Id = "realization", SourceElement = this.analysis, TargetElement = this.logical });

            var results = RuleRunner.Run("TC_DC_03", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.logical }));
                Assert.That(results[0].Message, Is.EqualTo("Logical Architecture 'Logical Architecture' is the target of a logical architecture realization that does not come from a physical architecture."));
            });
        }

        [Test]
        [Meets("TC_DC_03")]
        public void Verify_that_a_logical_architecture_realization_from_a_physical_architecture_meets_TC_DC_03()
        {
            this.physical.OwnedLogicalArchitectureRealizations.Add(new LogicalArchitectureRealization { Id = "realization", SourceElement = this.physical, TargetElement = this.logical });

            Assert.That(RuleRunner.Run("TC_DC_03", this.engineering), Is.Empty);
        }

        [Test]
        [Breaks("TC_DC_04")]
        public void Verify_that_a_configuration_item_that_realizes_a_logical_component_breaks_TC_DC_04()
        {
            var item = this.AddConfigurationItem();
            item.OwnedPhysicalArtifactRealizations.Add(new PhysicalArtifactRealization { Id = "good", SourceElement = item, TargetElement = this.board });
            item.OwnedPhysicalArtifactRealizations.Add(new PhysicalArtifactRealization { Id = "bad", SourceElement = item, TargetElement = this.controller });

            var results = RuleRunner.Run("TC_DC_04", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { item }));
                Assert.That(results[0].Message, Is.EqualTo("Configuration Item 'Cabinet' realizes Logical Component 'Controller', which is not a physical component, a physical link or a physical port."));
                Assert.That(results[0].Severity, Is.EqualTo(Severity.Error));
            });
        }

        [Test]
        [Breaks("TC_DC_04")]
        public void Verify_that_a_configuration_item_with_a_realization_of_nothing_breaks_TC_DC_04()
        {
            var item = this.AddConfigurationItem();
            item.OwnedPhysicalArtifactRealizations.Add(new PhysicalArtifactRealization { Id = "empty", SourceElement = item });

            var results = RuleRunner.Run("TC_DC_04", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { item }));
                Assert.That(results[0].Message, Is.EqualTo("Configuration Item 'Cabinet' has a physical artifact realization that realizes nothing."));
            });
        }

        [Test]
        [Meets("TC_DC_04")]
        public void Verify_that_a_configuration_item_that_realizes_physical_artifacts_meets_TC_DC_04()
        {
            var port = new PhysicalPort { Id = "physicalPort", Name = "Socket" };
            var link = new PhysicalLink { Id = "physicalLink", Name = "Cable" };
            this.board.OwnedFeatures.Add(port);
            this.physicalSystem.OwnedPhysicalLinks.Add(link);

            var item = this.AddConfigurationItem();
            item.OwnedPhysicalArtifactRealizations.Add(new PhysicalArtifactRealization { Id = "first", SourceElement = item, TargetElement = this.board });
            item.OwnedPhysicalArtifactRealizations.Add(new PhysicalArtifactRealization { Id = "second", SourceElement = item, TargetElement = port });
            item.OwnedPhysicalArtifactRealizations.Add(new PhysicalArtifactRealization { Id = "third", SourceElement = item, TargetElement = link });

            Assert.That(RuleRunner.Run("TC_DC_04", this.engineering), Is.Empty);
        }

        [Test]
        [Breaks("TC_DC_05")]
        public void Verify_that_a_component_exchange_whose_ports_do_not_realize_the_realized_ports_breaks_TC_DC_05()
        {
            var (exchange, _, systemPorts, logicalPorts) = this.AddRealizedComponentExchange();
            this.Trace(logicalPorts.Source, systemPorts.Source);

            var results = RuleRunner.Run("TC_DC_05", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { exchange }));
                Assert.That(results[0].Message, Is.EqualTo("The ports of Component Exchange 'Precise readings' do not realize the ports of a component exchange of the previous level that it realizes."));
            });
        }

        [Test]
        [Meets("TC_DC_05")]
        public void Verify_that_a_component_exchange_whose_ports_realize_the_realized_ports_meets_TC_DC_05()
        {
            var (_, _, systemPorts, logicalPorts) = this.AddRealizedComponentExchange();
            this.Trace(logicalPorts.Source, systemPorts.Source);
            this.Trace(logicalPorts.Target, systemPorts.Target);

            Assert.That(RuleRunner.Run("TC_DC_05", this.engineering), Is.Empty);
        }

        [Test]
        [Meets("TC_DC_05")]
        public void Verify_that_a_component_exchange_that_realizes_an_exchange_without_ports_meets_TC_DC_05()
        {
            var (_, systemExchange, _, _) = this.AddRealizedComponentExchange();
            systemExchange.Target = null!;

            Assert.That(RuleRunner.Run("TC_DC_05", this.engineering), Is.Empty);
        }

        [Test]
        [Breaks("TC_DC_06")]
        public void Verify_that_a_component_port_in_a_component_that_does_not_realize_breaks_TC_DC_06()
        {
            var systemPort = AddComponentPort(this.system, "systemPort");
            var logicalPort = AddComponentPort(this.logicalSystem, "logicalPort");
            this.Trace(logicalPort, systemPort);

            var results = RuleRunner.Run("TC_DC_06", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { logicalPort }));
                Assert.That(results[0].Message, Is.EqualTo("Component Port 'logicalPort' realizes a component port of the previous level, but its component neither realizes the component of that port nor is made of a component that does."));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new[] { systemPort }));
            });
        }

        [Test]
        [Breaks("TC_DC_06")]
        public void Verify_that_a_component_port_in_a_part_of_the_realizing_component_breaks_TC_DC_06()
        {
            var systemPort = AddComponentPort(this.system, "systemPort");
            var logicalPort = AddComponentPort(this.controller, "logicalPort");
            this.Trace(logicalPort, systemPort);
            Realize(this.logicalSystem, this.system);

            Assert.That(RuleRunner.Run("TC_DC_06", this.engineering).Select(result => result.Element), Is.EqualTo(new[] { logicalPort }));
        }

        [Test]
        [Meets("TC_DC_06")]
        public void Verify_that_a_component_port_in_the_realizing_component_or_around_it_meets_TC_DC_06()
        {
            var systemPort = AddComponentPort(this.system, "systemPort");
            var actorPort = AddComponentPort(this.systemActor, "actorPort");
            this.Trace(AddComponentPort(this.logicalSystem, "logicalPort"), systemPort);
            this.Trace(AddComponentPort(this.logicalSystem, "otherPort"), actorPort);
            AddComponentPort(this.logicalSystem, "newPort");
            Realize(this.logicalSystem, this.system);
            Realize(this.controller, this.systemActor);

            Assert.That(RuleRunner.Run("TC_DC_06", this.engineering), Is.Empty);
        }

        [Test]
        public void Verify_that_TC_DC_06_reports_nothing_when_a_component_is_made_of_itself()
        {
            var systemPort = AddComponentPort(this.system, "systemPort");
            this.Trace(AddComponentPort(this.logicalSystem, "logicalPort"), systemPort);
            Realize(this.logicalActor, this.system);
            this.controller.OwnedFeatures.Add(new Part { Id = "loop", AbstractType = this.logicalSystem });

            Assert.That(RuleRunner.Run("TC_DC_06", this.engineering), Is.Empty);
        }

        [Test]
        [Breaks("TC_DC_07")]
        public void Verify_that_a_functional_allocation_that_does_not_follow_the_realized_one_breaks_TC_DC_07()
        {
            var allocation = this.AddRealizedFunctionalAllocation();
            this.Trace(this.logicalFunction, this.systemFunction);

            var results = RuleRunner.Run("TC_DC_07", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { allocation }));
                Assert.That(results[0].Message, Does.StartWith("The functional allocation realizes a functional allocation of the previous level, but its function and its component do not both follow"));
            });
        }

        [Test]
        [Meets("TC_DC_07")]
        public void Verify_that_a_functional_allocation_that_follows_the_realized_one_meets_TC_DC_07()
        {
            this.AddRealizedFunctionalAllocation();
            this.Trace(this.logicalFunction, this.systemFunction);
            Realize(this.logicalSystem, this.system);

            this.controller.OwnedFunctionalAllocation.Add(new ComponentFunctionalAllocation { Id = "new", SourceElement = this.controller, TargetElement = this.logicalFunction });

            Assert.That(RuleRunner.Run("TC_DC_07", this.engineering), Is.Empty);
        }

        [Test]
        [Breaks("TC_DC_08")]
        public void Verify_that_an_exchange_allocation_that_does_not_follow_the_realized_one_breaks_TC_DC_08()
        {
            var (allocation, _, logicalExchanges) = this.AddRealizedExchangeAllocation();
            this.Trace(logicalExchanges.Component, this.system);

            var results = RuleRunner.Run("TC_DC_08", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { allocation }));
                Assert.That(results[0].Message, Does.StartWith("The allocation of a functional exchange to a component exchange realizes such an allocation of the previous level"));
            });
        }

        [Test]
        [Meets("TC_DC_08")]
        public void Verify_that_an_exchange_allocation_that_follows_the_realized_one_meets_TC_DC_08()
        {
            var (_, systemExchanges, logicalExchanges) = this.AddRealizedExchangeAllocation();
            this.Trace(logicalExchanges.Component, systemExchanges.Component);
            this.Trace(logicalExchanges.Functional, systemExchanges.Functional);

            Assert.That(RuleRunner.Run("TC_DC_08", this.engineering), Is.Empty);
        }

        [Test]
        [Breaks("TC_DC_09")]
        public void Verify_that_a_physical_component_inside_another_that_realizes_nothing_breaks_TC_DC_09()
        {
            var results = RuleRunner.Run("TC_DC_09", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.board }));
                Assert.That(results[0].Message, Is.EqualTo("Physical Component 'Board' does not realize a logical component."));
                Assert.That(results[0].Severity, Is.EqualTo(Severity.Warning));
            });
        }

        [Test]
        [Meets("TC_DC_09")]
        public void Verify_that_a_physical_component_that_realizes_a_logical_component_or_is_an_actor_meets_TC_DC_09()
        {
            Realize(this.board, this.controller);
            this.physicalSystem.OwnedPhysicalComponents.Add(new PhysicalComponent { Id = "inner", Name = "Technician", Actor = true });

            Assert.That(RuleRunner.Run("TC_DC_09", this.engineering), Is.Empty);
        }

        [Test]
        [Breaks("TC_DC_10")]
        public void Verify_that_a_logical_actor_that_realizes_nothing_breaks_TC_DC_10()
        {
            var results = RuleRunner.Run("TC_DC_10", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.logicalActor }));
                Assert.That(results[0].Message, Is.EqualTo("The actor Logical Component 'Trained operator' does not realize a component of the system analysis."));
            });
        }

        [Test]
        [Meets("TC_DC_10")]
        public void Verify_that_a_logical_actor_that_realizes_a_system_actor_meets_TC_DC_10()
        {
            Realize(this.logicalActor, this.systemActor);

            Assert.That(RuleRunner.Run("TC_DC_10", this.engineering), Is.Empty);
        }

        [Test]
        [Breaks("TC_DC_12")]
        public void Verify_that_a_root_logical_component_that_realizes_nothing_breaks_TC_DC_12()
        {
            var results = RuleRunner.Run("TC_DC_12", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.logicalSystem }));
                Assert.That(results[0].Message, Is.EqualTo("The root component Logical Component 'Logical System' does not realize the root component of the system analysis, System Component 'System'."));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new[] { this.system }));
            });
        }

        [Test]
        [Breaks("TC_DC_12")]
        public void Verify_that_TC_DC_12_is_broken_as_well_when_the_system_analysis_has_no_system()
        {
            this.analysis.OwnedSystemComponentPkg.OwnedSystemComponents.Remove(this.system);

            var results = RuleRunner.Run("TC_DC_12", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.logicalSystem }));
                Assert.That(results[0].Message, Is.EqualTo("The root component Logical Component 'Logical System' does not realize the root component of the system analysis."));
            });
        }

        [Test]
        [Meets("TC_DC_12")]
        public void Verify_that_a_root_logical_component_that_realizes_the_system_meets_TC_DC_12()
        {
            Realize(this.logicalSystem, this.system);

            Assert.That(RuleRunner.Run("TC_DC_12", this.engineering), Is.Empty);
        }

        [Test]
        public void Verify_that_TC_DC_12_and_TC_DC_13_report_nothing_without_an_architecture_of_the_previous_level()
        {
            Assert.Multiple(() =>
            {
                this.engineering.OwnedArchitectures.Remove(this.analysis);
                Assert.That(RuleRunner.Run("TC_DC_12", this.engineering), Is.Empty);

                this.engineering.OwnedArchitectures.Remove(this.logical);
                Assert.That(RuleRunner.Run("TC_DC_13", this.engineering), Is.Empty);
            });
        }

        [Test]
        [Breaks("TC_DC_13")]
        public void Verify_that_a_root_physical_component_that_realizes_nothing_breaks_TC_DC_13()
        {
            var results = RuleRunner.Run("TC_DC_13", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.physicalSystem }));
                Assert.That(results[0].Message, Is.EqualTo("The root component Physical Component 'Physical System' does not realize the root component of the logical architecture, Logical Component 'Logical System'."));
            });
        }

        [Test]
        [Meets("TC_DC_13")]
        public void Verify_that_a_root_physical_component_that_realizes_a_logical_component_meets_TC_DC_13()
        {
            Realize(this.physicalSystem, this.logicalSystem);

            Assert.That(RuleRunner.Run("TC_DC_13", this.engineering), Is.Empty);
        }

        /// <summary>
        /// Adds a component port to a component.
        /// </summary>
        /// <param name="component">the component</param>
        /// <param name="id">the identifier and the name of the port</param>
        /// <returns>the port</returns>
        private static ComponentPort AddComponentPort(IComponent component, string id)
        {
            var port = new ComponentPort { Id = id, Name = id };
            component.OwnedFeatures.Add(port);

            return port;
        }

        /// <summary>
        /// Adds an input port to a function.
        /// </summary>
        /// <param name="function">the function</param>
        /// <param name="id">the identifier and the name of the port</param>
        /// <returns>the port</returns>
        private static FunctionInputPort AddInput(IAbstractFunction function, string id)
        {
            var port = new FunctionInputPort { Id = id, Name = id };
            function.Inputs.Add(port);

            return port;
        }

        /// <summary>
        /// Makes a component realize another.
        /// </summary>
        /// <param name="realizing">the component that realizes</param>
        /// <param name="realized">the component that is realized</param>
        private static void Realize(IComponent realizing, IComponent realized)
        {
            realizing.OwnedComponentRealizations.Add(new ComponentRealization { Id = $"{realizing.Id}-realizes-{realized.Id}", SourceElement = realizing, TargetElement = realized });
        }

        [Test]
        [Breaks("TC_DC_01")]
        public void Verify_that_a_port_allocation_of_a_function_port_of_a_file_that_is_not_loaded_breaks_TC_DC_01()
        {
            var (allocation, systemPorts, logicalPorts) = this.AddRealizedPortAllocation();
            this.Trace(logicalPorts.Component, systemPorts.Component);
            allocation.TargetElement = null!;
            PointToUnloaded(allocation, nameof(IAbstractTrace.TargetElement), "FunctionInputPort");

            var results = RuleRunner.Run("TC_DC_01", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { allocation }));
                Assert.That(results[0].Message, Is.EqualTo("The ports of the allocation of a port of a file that is not loaded do not follow the ports of the port allocation of the previous level that it realizes."));
            });
        }

        [Test]
        [Breaks("TC_DC_01")]
        public void Verify_that_a_realized_port_allocation_with_ports_of_a_file_that_is_not_loaded_breaks_TC_DC_01()
        {
            var (allocation, systemPorts, logicalPorts) = this.AddRealizedPortAllocation();
            this.Trace(logicalPorts.Function, systemPorts.Function);
            this.Trace(this.logicalFunction, this.systemFunction);
            this.Trace(logicalPorts.Component, systemPorts.Component);

            var realized = systemPorts.Component.OwnedPortAllocations.Single();
            realized.SourceElement = null!;
            PointToUnloaded(realized, nameof(IAbstractTrace.SourceElement), "ComponentPort");

            Assert.That(RuleRunner.Run("TC_DC_01", this.engineering).Select(result => result.Element), Is.EqualTo(new[] { allocation }), "a component port that is not loaded is followed by no port");
        }

        [Test]
        [Breaks("TC_DC_01")]
        public void Verify_that_a_realized_port_allocation_of_a_function_port_of_a_file_that_is_not_loaded_breaks_TC_DC_01()
        {
            var (allocation, systemPorts, logicalPorts) = this.AddRealizedPortAllocation();
            this.Trace(logicalPorts.Component, systemPorts.Component);

            var realized = systemPorts.Component.OwnedPortAllocations.Single();
            realized.TargetElement = null!;
            PointToUnloaded(realized, nameof(IAbstractTrace.TargetElement), "FunctionInputPort");

            Assert.That(RuleRunner.Run("TC_DC_01", this.engineering).Select(result => result.Element), Is.EqualTo(new[] { allocation }));
        }

        [Test]
        public void Verify_that_TC_DC_01_reports_nothing_when_the_allocated_element_of_a_file_that_is_not_loaded_is_not_a_port()
        {
            var (allocation, _, _) = this.AddRealizedPortAllocation();
            allocation.TargetElement = null!;
            PointToUnloaded(allocation, nameof(IAbstractTrace.TargetElement), "LogicalFunction");

            Assert.That(RuleRunner.Run("TC_DC_01", this.engineering), Is.Empty);
        }

        [Test]
        [Meets("TC_DC_02")]
        public void Verify_that_a_port_realization_from_a_port_of_a_file_that_is_not_loaded_meets_TC_DC_02()
        {
            var port = AddComponentPort(this.system, "systemPort");
            var realization = new PortRealization { Id = "realization", TargetElement = port };
            port.OwnedPortRealizations.Add(realization);
            PointToUnloaded(realization, nameof(IAbstractTrace.SourceElement), "ComponentPort");

            Assert.That(RuleRunner.Run("TC_DC_02", this.engineering), Is.Empty);

            PointToUnloaded(realization, nameof(IAbstractTrace.SourceElement), "LogicalComponent");

            Assert.That(RuleRunner.Run("TC_DC_02", this.engineering).Select(result => result.Element), Is.EqualTo(new[] { port }));
        }

        [Test]
        [Meets("TC_DC_03")]
        public void Verify_that_a_realization_from_a_physical_architecture_of_a_file_that_is_not_loaded_meets_TC_DC_03()
        {
            var realization = new LogicalArchitectureRealization { Id = "realization", TargetElement = this.logical };
            this.physical.OwnedLogicalArchitectureRealizations.Add(realization);
            PointToUnloaded(realization, nameof(IAbstractTrace.SourceElement), "PhysicalArchitecture");

            Assert.That(RuleRunner.Run("TC_DC_03", this.engineering), Is.Empty);

            PointToUnloaded(realization, nameof(IAbstractTrace.SourceElement), "SystemAnalysis");

            Assert.That(RuleRunner.Run("TC_DC_03", this.engineering).Select(result => result.Element), Is.EqualTo(new[] { this.logical }));
        }

        [Test]
        [Meets("TC_DC_04")]
        public void Verify_that_a_configuration_item_that_realizes_a_physical_component_of_a_file_that_is_not_loaded_meets_TC_DC_04()
        {
            var item = this.AddConfigurationItem();
            var realization = new PhysicalArtifactRealization { Id = "unloaded", SourceElement = item };
            item.OwnedPhysicalArtifactRealizations.Add(realization);
            PointToUnloaded(realization, nameof(IAbstractTrace.TargetElement), "PhysicalComponent");

            Assert.That(RuleRunner.Run("TC_DC_04", this.engineering), Is.Empty);
        }

        [Test]
        [Breaks("TC_DC_04")]
        public void Verify_that_a_configuration_item_that_realizes_another_element_of_a_file_that_is_not_loaded_breaks_TC_DC_04()
        {
            var item = this.AddConfigurationItem();
            var realization = new PhysicalArtifactRealization { Id = "unloaded", SourceElement = item };
            item.OwnedPhysicalArtifactRealizations.Add(realization);
            PointToUnloaded(realization, nameof(IAbstractTrace.TargetElement), "LogicalComponent");

            var results = RuleRunner.Run("TC_DC_04", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { item }));
                Assert.That(results[0].Message, Is.EqualTo("Configuration Item 'Cabinet' realizes an element of a file that is not loaded, which is not a physical component, a physical link or a physical port."));
            });
        }

        [Test]
        [Breaks("TC_DC_05")]
        public void Verify_that_a_component_exchange_with_a_port_of_a_file_that_is_not_loaded_breaks_TC_DC_05()
        {
            var (exchange, _, systemPorts, logicalPorts) = this.AddRealizedComponentExchange();
            this.Trace(logicalPorts.Source, systemPorts.Source);
            this.Trace(logicalPorts.Target, systemPorts.Target);
            exchange.Target = null!;
            PointToUnloaded(exchange, nameof(IComponentExchange.Target), "ComponentPort");

            var results = RuleRunner.Run("TC_DC_05", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { exchange }));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new[] { logicalPorts.Source }));
            });
        }

        [Test]
        [Breaks("TC_DC_05")]
        public void Verify_that_a_realized_component_exchange_with_a_port_of_a_file_that_is_not_loaded_breaks_TC_DC_05()
        {
            var (exchange, systemExchange, systemPorts, logicalPorts) = this.AddRealizedComponentExchange();
            this.Trace(logicalPorts.Source, systemPorts.Source);
            this.Trace(logicalPorts.Target, systemPorts.Target);
            systemExchange.Source = null!;
            PointToUnloaded(systemExchange, nameof(IComponentExchange.Source), "ComponentPort");

            Assert.That(RuleRunner.Run("TC_DC_05", this.engineering).Select(result => result.Element), Is.EqualTo(new[] { exchange }));
        }

        [Test]
        [Meets("TC_DC_05")]
        public void Verify_that_a_component_exchange_that_realizes_an_exchange_of_a_file_that_is_not_loaded_meets_TC_DC_05()
        {
            var (exchange, _, _, _) = this.AddRealizedComponentExchange();
            this.TraceToUnloaded(exchange, "ComponentExchange");

            Assert.That(RuleRunner.Run("TC_DC_05", this.engineering), Is.Empty);
        }

        [Test]
        [Breaks("TC_DC_06")]
        public void Verify_that_a_component_port_that_realizes_a_port_of_a_file_that_is_not_loaded_breaks_TC_DC_06()
        {
            var logicalPort = AddComponentPort(this.logicalSystem, "logicalPort");
            this.TraceToUnloaded(logicalPort, "ComponentPort");
            this.TraceToUnloaded(AddComponentPort(this.logicalSystem, "otherPort"), "PhysicalPort");

            var results = RuleRunner.Run("TC_DC_06", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { logicalPort }));
                Assert.That(results[0].RelatedElements, Is.Empty);
            });
        }

        [Test]
        [Breaks("TC_DC_06")]
        public void Verify_that_a_realizing_component_of_a_file_that_is_not_loaded_holds_no_port_for_TC_DC_06()
        {
            var systemPort = AddComponentPort(this.system, "systemPort");
            var logicalPort = AddComponentPort(this.logicalSystem, "logicalPort");
            this.Trace(logicalPort, systemPort);

            var realization = new ComponentRealization { Id = "unloadedRealization", TargetElement = this.system };
            this.logicalSystem.OwnedComponentRealizations.Add(realization);
            PointToUnloaded(realization, nameof(IAbstractTrace.SourceElement), "LogicalComponent");

            Assert.That(RuleRunner.Run("TC_DC_06", this.engineering).Select(result => result.Element), Is.EqualTo(new[] { logicalPort }));

            this.controller.OwnedFeatures.Add(new Part { Id = "loop", AbstractType = this.logicalSystem });

            Assert.That(RuleRunner.Run("TC_DC_06", this.engineering), Is.Empty, "Capella does not end when a component is made of itself");
        }

        [Test]
        [Breaks("TC_DC_07")]
        public void Verify_that_a_functional_allocation_that_realizes_one_of_a_file_that_is_not_loaded_breaks_TC_DC_07()
        {
            var allocation = new ComponentFunctionalAllocation { Id = "logicalAllocation", SourceElement = this.controller, TargetElement = this.logicalFunction };
            this.controller.OwnedFunctionalAllocation.Add(allocation);
            this.TraceToUnloaded(allocation, "ComponentFunctionalAllocation");

            var results = RuleRunner.Run("TC_DC_07", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { allocation }));
                Assert.That(results[0].RelatedElements, Is.Empty);
            });
        }

        [Test]
        [Breaks("TC_DC_07")]
        public void Verify_that_a_functional_allocation_with_ends_in_a_file_that_is_not_loaded_breaks_TC_DC_07()
        {
            var allocation = this.AddRealizedFunctionalAllocation();
            this.Trace(this.logicalFunction, this.systemFunction);
            Realize(this.controller, this.system);

            Assert.That(RuleRunner.Run("TC_DC_07", this.engineering), Is.Empty);

            var realized = this.system.OwnedFunctionalAllocation.Single();
            realized.TargetElement = null!;
            PointToUnloaded(realized, nameof(IAbstractTrace.TargetElement), "SystemFunction");

            Assert.That(RuleRunner.Run("TC_DC_07", this.engineering).Select(result => result.Element), Is.EqualTo(new[] { allocation }), "no function is in a function that realizes one that is not loaded");

            realized.TargetElement = this.systemFunction;
            realized.SingleValueReferencePropertyIdentifiers.Clear();
            realized.SourceElement = null!;
            PointToUnloaded(realized, nameof(IAbstractTrace.SourceElement), "SystemComponent");

            Assert.That(RuleRunner.Run("TC_DC_07", this.engineering).Select(result => result.Element), Is.EqualTo(new[] { allocation }), "no component realizes one that is not loaded");

            realized.SourceElement = this.system;
            realized.SingleValueReferencePropertyIdentifiers.Clear();
            allocation.SourceElement = null!;
            PointToUnloaded(allocation, nameof(IAbstractTrace.SourceElement), "LogicalComponent");

            Assert.That(RuleRunner.Run("TC_DC_07", this.engineering).Select(result => result.Element), Is.EqualTo(new[] { allocation }), "a component that is not loaded realizes nothing");
        }

        [Test]
        public void Verify_that_TC_DC_07_reports_nothing_when_the_realized_allocation_has_a_function_of_a_file_that_is_not_loaded_and_no_component()
        {
            this.AddRealizedFunctionalAllocation();

            var realized = this.system.OwnedFunctionalAllocation.Single();
            realized.TargetElement = null!;
            PointToUnloaded(realized, nameof(IAbstractTrace.TargetElement), "SystemFunction");
            realized.SourceElement = null!;

            Assert.That(RuleRunner.Run("TC_DC_07", this.engineering), Is.Empty);
        }

        [Test]
        [Breaks("TC_DC_08")]
        public void Verify_that_an_exchange_allocation_that_realizes_one_of_a_file_that_is_not_loaded_breaks_TC_DC_08()
        {
            var exchange = new ComponentExchange { Id = "logicalExchange", Name = "Precise readings" };
            var flow = new FunctionalExchange { Id = "logicalFlow", Name = "Precise reading" };
            var allocation = new ComponentExchangeFunctionalExchangeAllocation { Id = "logicalAllocation", SourceElement = exchange, TargetElement = flow };
            exchange.OwnedComponentExchangeFunctionalExchangeAllocations.Add(allocation);
            this.controller.OwnedComponentExchanges.Add(exchange);
            this.logicalFunction.OwnedFunctionalExchanges.Add(flow);
            this.TraceToUnloaded(allocation, "ComponentExchangeFunctionalExchangeAllocation");

            Assert.That(RuleRunner.Run("TC_DC_08", this.engineering).Select(result => result.Element), Is.EqualTo(new[] { allocation }));
        }

        [Test]
        [Meets("TC_DC_09")]
        [Meets("TC_DC_13")]
        public void Verify_that_physical_components_that_realize_a_logical_component_of_a_file_that_is_not_loaded_meet_TC_DC_09_and_TC_DC_13()
        {
            this.RealizeUnloaded(this.board, "LogicalComponent");
            this.RealizeUnloaded(this.physicalSystem, "LogicalComponent");

            Assert.Multiple(() =>
            {
                Assert.That(RuleRunner.Run("TC_DC_09", this.engineering), Is.Empty);
                Assert.That(RuleRunner.Run("TC_DC_13", this.engineering), Is.Empty);
            });
        }

        [Test]
        [Breaks("TC_DC_09")]
        [Breaks("TC_DC_13")]
        public void Verify_that_physical_components_that_realize_another_component_of_a_file_that_is_not_loaded_break_TC_DC_09_and_TC_DC_13()
        {
            this.RealizeUnloaded(this.board, "SystemComponent");
            this.RealizeUnloaded(this.physicalSystem, "SystemComponent");

            Assert.Multiple(() =>
            {
                Assert.That(RuleRunner.Run("TC_DC_09", this.engineering).Select(result => result.Element), Is.EqualTo(new[] { this.board }));
                Assert.That(RuleRunner.Run("TC_DC_13", this.engineering).Select(result => result.Element), Is.EqualTo(new[] { this.physicalSystem }));
            });
        }

        [Test]
        [Meets("TC_DC_10")]
        [Meets("TC_DC_12")]
        public void Verify_that_logical_components_that_realize_a_system_component_of_a_file_that_is_not_loaded_meet_TC_DC_10_and_TC_DC_12()
        {
            this.RealizeUnloaded(this.logicalActor, "SystemComponent");
            this.RealizeUnloaded(this.logicalSystem, "SystemComponent");

            Assert.Multiple(() =>
            {
                Assert.That(RuleRunner.Run("TC_DC_10", this.engineering), Is.Empty);
                Assert.That(RuleRunner.Run("TC_DC_12", this.engineering), Is.Empty);
            });
        }

        [Test]
        [Breaks("TC_DC_12")]
        [Breaks("TC_DC_13")]
        public void Verify_that_a_root_component_is_reported_without_the_root_of_a_previous_architecture_of_a_file_that_is_not_loaded()
        {
            var toAnalysis = new SystemAnalysisRealization { Id = "toAnalysis", SourceElement = this.logical };
            this.logical.OwnedSystemAnalysisRealizations.Add(toAnalysis);
            PointToUnloaded(toAnalysis, nameof(IAbstractTrace.TargetElement), "SystemAnalysis");

            var toLogical = new LogicalArchitectureRealization { Id = "toLogical", SourceElement = this.physical };
            this.physical.OwnedLogicalArchitectureRealizations.Add(toLogical);
            PointToUnloaded(toLogical, nameof(IAbstractTrace.TargetElement), "LogicalArchitecture");
            this.engineering.OwnedArchitectures.Remove(this.logical);

            var logicalResults = RuleRunner.Run("TC_DC_12", this.logical);
            var physicalResults = RuleRunner.Run("TC_DC_13", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(logicalResults.Select(result => result.Message).Single(), Is.EqualTo("The root component Logical Component 'Logical System' does not realize the root component of the system analysis."));
                Assert.That(logicalResults[0].RelatedElements, Is.Empty);
                Assert.That(physicalResults.Select(result => result.Message).Single(), Is.EqualTo("The root component Physical Component 'Physical System' does not realize the root component of the logical architecture."));
            });
        }

        /// <summary>
        /// Makes a single reference of an element look like one that was read from a file and leads to an
        /// element of a file that is not loaded.
        /// </summary>
        /// <param name="owner">the element that has the reference, whose property has no value</param>
        /// <param name="propertyName">the name of the reference property</param>
        /// <param name="typeName">the name of the class the file gives for the target</param>
        private static void PointToUnloaded(IAurigaElement owner, string propertyName, string typeName)
        {
            var identifier = $"other.capellafragment#missing{propertyName}";

            owner.SingleValueReferencePropertyIdentifiers[propertyName] = identifier;
            owner.ReferenceTypes[identifier] = new ReferenceType("org.polarsys.capella.core.data", "http://www.polarsys.org/capella/core/7.0.0", typeName);
        }

        /// <summary>
        /// Adds a trace that is not a realization from an element to an element of a file that is not loaded.
        /// </summary>
        /// <param name="source">the element the trace leaves</param>
        /// <param name="typeName">the name of the class the file gives for the target</param>
        private void TraceToUnloaded(ITraceableElement source, string typeName)
        {
            var trace = new TransfoLink { Id = $"trace{this.counter++}", SourceElement = source };
            this.logical.OwnedTraces.Add(trace);
            PointToUnloaded(trace, nameof(IAbstractTrace.TargetElement), typeName);
        }

        /// <summary>
        /// Makes a component realize a component of a file that is not loaded.
        /// </summary>
        /// <param name="realizing">the component that realizes</param>
        /// <param name="typeName">the name of the class the file gives for the realized component</param>
        private void RealizeUnloaded(IComponent realizing, string typeName)
        {
            var realization = new ComponentRealization { Id = $"realization{this.counter++}", SourceElement = realizing };
            realizing.OwnedComponentRealizations.Add(realization);
            PointToUnloaded(realization, nameof(IAbstractTrace.TargetElement), typeName);
        }

        /// <summary>
        /// Adds a trace that is not a realization from one element to another.
        /// </summary>
        /// <param name="source">the element the trace leaves</param>
        /// <param name="target">the element the trace arrives at</param>
        private void Trace(ITraceableElement source, ITraceableElement target)
        {
            this.logical.OwnedTraces.Add(new TransfoLink { Id = $"trace{this.counter++}", SourceElement = source, TargetElement = target });
        }

        /// <summary>
        /// Adds an EPBS architecture with one configuration item.
        /// </summary>
        /// <returns>the configuration item</returns>
        private ConfigurationItem AddConfigurationItem()
        {
            var item = new ConfigurationItem { Id = "item", Name = "Cabinet" };
            var items = new ConfigurationItemPkg { Id = "items" };
            items.OwnedConfigurationItems.Add(item);
            this.engineering.OwnedArchitectures.Add(new EPBSArchitecture { Id = "epbs", Name = "EPBS Architecture", OwnedConfigurationItemPkg = items });

            return item;
        }

        /// <summary>
        /// Adds a port allocation from a port of the system to a port of the system function, and one from a
        /// port of the controller to a port of the logical function that has a trace to it.
        /// </summary>
        /// <returns>the allocation of the logical architecture, and the ports of both levels</returns>
        private (PortAllocation Allocation, (ComponentPort Component, FunctionInputPort Function) SystemPorts, (ComponentPort Component, FunctionInputPort Function) LogicalPorts) AddRealizedPortAllocation()
        {
            var systemPorts = (AddComponentPort(this.system, "systemPort"), AddInput(this.systemFunction, "systemIn"));
            var systemAllocation = new PortAllocation { Id = "systemAllocation", SourceElement = systemPorts.Item1, TargetElement = systemPorts.Item2 };
            systemPorts.Item1.OwnedPortAllocations.Add(systemAllocation);

            var logicalPorts = (AddComponentPort(this.controller, "logicalPort"), AddInput(this.logicalFunction, "logicalIn"));
            var logicalAllocation = new PortAllocation { Id = "logicalAllocation", SourceElement = logicalPorts.Item1, TargetElement = logicalPorts.Item2 };
            logicalPorts.Item1.OwnedPortAllocations.Add(logicalAllocation);
            this.Trace(logicalAllocation, systemAllocation);

            return (logicalAllocation, systemPorts, logicalPorts);
        }

        /// <summary>
        /// Adds a component exchange between ports of the system and the actor of the system analysis, and
        /// one between ports of the controller and the logical actor that realizes it.
        /// </summary>
        /// <returns>the two exchanges and their ports</returns>
        private (ComponentExchange LogicalExchange, ComponentExchange SystemExchange, (ComponentPort Source, ComponentPort Target) SystemPorts, (ComponentPort Source, ComponentPort Target) LogicalPorts) AddRealizedComponentExchange()
        {
            var systemPorts = (AddComponentPort(this.system, "systemOut"), AddComponentPort(this.systemActor, "systemIn"));
            var systemExchange = new ComponentExchange { Id = "systemExchange", Name = "Readings", Source = systemPorts.Item1, Target = systemPorts.Item2 };
            this.system.OwnedComponentExchanges.Add(systemExchange);

            var logicalPorts = (AddComponentPort(this.controller, "logicalOut"), AddComponentPort(this.logicalActor, "logicalIn"));
            var logicalExchange = new ComponentExchange { Id = "logicalExchange", Name = "Precise readings", Source = logicalPorts.Item1, Target = logicalPorts.Item2 };
            logicalExchange.OwnedComponentExchangeRealizations.Add(new ComponentExchangeRealization { Id = "exchangeRealization", SourceElement = logicalExchange, TargetElement = systemExchange });
            this.controller.OwnedComponentExchanges.Add(logicalExchange);

            return (logicalExchange, systemExchange, systemPorts, logicalPorts);
        }

        /// <summary>
        /// Allocates the system function to the system and the logical function to the controller, with a
        /// trace from the second allocation to the first.
        /// </summary>
        /// <returns>the allocation of the logical architecture</returns>
        private ComponentFunctionalAllocation AddRealizedFunctionalAllocation()
        {
            var systemAllocation = new ComponentFunctionalAllocation { Id = "systemAllocation", SourceElement = this.system, TargetElement = this.systemFunction };
            this.system.OwnedFunctionalAllocation.Add(systemAllocation);

            var logicalAllocation = new ComponentFunctionalAllocation { Id = "logicalAllocation", SourceElement = this.controller, TargetElement = this.logicalFunction };
            this.controller.OwnedFunctionalAllocation.Add(logicalAllocation);
            this.Trace(logicalAllocation, systemAllocation);

            return logicalAllocation;
        }

        /// <summary>
        /// Adds, in the system analysis and in the logical architecture, a component exchange with a
        /// functional exchange allocated to it, with a trace from the second allocation to the first.
        /// </summary>
        /// <returns>the allocation of the logical architecture, and the exchanges of both levels</returns>
        private (ComponentExchangeFunctionalExchangeAllocation Allocation, (ComponentExchange Component, FunctionalExchange Functional) SystemExchanges, (ComponentExchange Component, FunctionalExchange Functional) LogicalExchanges) AddRealizedExchangeAllocation()
        {
            var systemExchanges = (new ComponentExchange { Id = "systemExchange", Name = "Readings" }, new FunctionalExchange { Id = "systemFlow", Name = "Reading" });
            var systemAllocation = new ComponentExchangeFunctionalExchangeAllocation { Id = "systemAllocation", SourceElement = systemExchanges.Item1, TargetElement = systemExchanges.Item2 };
            systemExchanges.Item1.OwnedComponentExchangeFunctionalExchangeAllocations.Add(systemAllocation);
            this.system.OwnedComponentExchanges.Add(systemExchanges.Item1);
            this.systemFunction.OwnedFunctionalExchanges.Add(systemExchanges.Item2);

            var logicalExchanges = (new ComponentExchange { Id = "logicalExchange", Name = "Precise readings" }, new FunctionalExchange { Id = "logicalFlow", Name = "Precise reading" });
            var logicalAllocation = new ComponentExchangeFunctionalExchangeAllocation { Id = "logicalAllocation", SourceElement = logicalExchanges.Item1, TargetElement = logicalExchanges.Item2 };
            logicalExchanges.Item1.OwnedComponentExchangeFunctionalExchangeAllocations.Add(logicalAllocation);
            this.controller.OwnedComponentExchanges.Add(logicalExchanges.Item1);
            this.logicalFunction.OwnedFunctionalExchanges.Add(logicalExchanges.Item2);
            this.Trace(logicalAllocation, systemAllocation);

            return (logicalAllocation, systemExchanges, logicalExchanges);
        }
    }
}
