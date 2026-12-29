// ------------------------------------------------------------------------------------------------
// <copyright file="UnloadedReferenceJustificationRulesTestFixture.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Tests.Rules.Justification
{
    using System.Collections.Generic;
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
    using Auriga.Model.Oa;
    using Auriga.Model.Pa;

    using NUnit.Framework;

    /// <summary>
    /// Tests what the checks of the categories under <c>transition/justification</c> do with a reference to
    /// an element of a file that is not loaded. Capella keeps an empty element of the class the model gives
    /// for it; the checks give the outcome Capella gives.
    /// </summary>
    [TestFixture]
    public class UnloadedReferenceJustificationRulesTestFixture
    {
        private JustificationModel model = null!;

        [SetUp]
        public void SetUp()
        {
            this.model = new JustificationModel();
        }

        [Test]
        [Meets("TJ_EPBS_01")]
        public void Verify_that_a_breakdown_of_a_file_that_is_not_loaded_counts_for_TJ_EPBS_01()
        {
            var realization = new PhysicalArchitectureRealization { Id = "r", TargetElement = this.model.Physical };
            this.model.Breakdown.OwnedPhysicalArchitectureRealizations.Add(realization);
            PointToUnloaded(realization, nameof(IAbstractTrace.SourceElement), "EPBSArchitecture");

            Assert.That(RuleRunner.Run("TJ_EPBS_01", this.model.Project), Is.Empty);
        }

        [Test]
        [Breaks("TJ_EPBS_01")]
        public void Verify_that_another_architecture_of_a_file_that_is_not_loaded_breaks_TJ_EPBS_01()
        {
            var realization = new PhysicalArchitectureRealization { Id = "r", TargetElement = this.model.Physical };
            this.model.Breakdown.OwnedPhysicalArchitectureRealizations.Add(realization);
            PointToUnloaded(realization, nameof(IAbstractTrace.SourceElement), "LogicalArchitecture");

            Assert.That(RuleRunner.Run("TJ_EPBS_01", this.model.Project).Select(result => result.Element), Is.EqualTo(new[] { this.model.Physical }));
        }

        [Test]
        [Meets("TJ_LA_05")]
        public void Verify_that_a_logical_architecture_of_a_file_that_is_not_loaded_counts_for_TJ_LA_05()
        {
            var realization = new SystemAnalysisRealization { Id = "r", TargetElement = this.model.Analysis };
            this.model.Logical.OwnedSystemAnalysisRealizations.Add(realization);
            PointToUnloaded(realization, nameof(IAbstractTrace.SourceElement), "LogicalArchitecture");

            Assert.That(RuleRunner.Run("TJ_LA_05", this.model.Project), Is.Empty);
        }

        [Test]
        [Meets("TJ_EPBS_03")]
        public void Verify_that_an_item_with_a_sub_item_or_a_realization_in_a_file_that_is_not_loaded_meets_TJ_EPBS_03()
        {
            var parent = new ConfigurationItem { Id = "Rack", Name = "Rack" };
            this.model.Items.OwnedConfigurationItems.Add(parent);
            AddUnloaded(parent, nameof(IConfigurationItem.OwnedConfigurationItems), "ConfigurationItem");

            var realizing = new ConfigurationItem { Id = "Box", Name = "Box" };
            this.model.Items.OwnedConfigurationItems.Add(realizing);
            AddUnloaded(realizing, nameof(IConfigurationItem.OwnedPhysicalArtifactRealizations), "PhysicalArtifactRealization");

            Assert.That(RuleRunner.Run("TJ_EPBS_03", this.model.Project), Is.Empty);
        }

        [Test]
        [Breaks("TJ_EPBS_04")]
        public void Verify_that_a_physical_architecture_of_a_file_that_is_not_loaded_is_reported_by_TJ_EPBS_04()
        {
            this.model.Engineering.OwnedArchitectures.Remove(this.model.Physical);
            AddUnloaded(this.model.Engineering, nameof(ISystemEngineering.OwnedArchitectures), "PhysicalArchitecture");

            var results = RuleRunner.Run("TJ_EPBS_04", this.model.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.model.Breakdown }));
                Assert.That(results[0].Message, Is.EqualTo("EPBSArchitecture 'EPBS Architecture' does not realize the physical architecture, which is in a file that is not loaded."));
                Assert.That(results[0].RelatedElements, Is.Empty);
            });
        }

        [Test]
        public void Verify_that_another_architecture_of_a_file_that_is_not_loaded_does_not_make_TJ_EPBS_04_report()
        {
            this.model.Engineering.OwnedArchitectures.Remove(this.model.Physical);
            AddUnloaded(this.model.Engineering, nameof(ISystemEngineering.OwnedArchitectures), "LogicalArchitecture");

            Assert.That(RuleRunner.Run("TJ_EPBS_04", this.model.Project), Is.Empty);
        }

        [Test]
        [Meets("TJ_EPBS_04")]
        [Meets("TJ_LA_07")]
        [Meets("TJ_PA_12")]
        [Meets("TJ_SA_04")]
        public void Verify_that_a_realization_in_a_file_that_is_not_loaded_counts_for_the_rules_of_the_architectures()
        {
            AddUnloaded(this.model.Breakdown, nameof(IEPBSArchitecture.OwnedPhysicalArchitectureRealizations), "PhysicalArchitectureRealization");
            AddUnloaded(this.model.Logical, nameof(ILogicalArchitecture.OwnedSystemAnalysisRealizations), "SystemAnalysisRealization");
            AddUnloaded(this.model.Physical, nameof(IPhysicalArchitecture.OwnedLogicalArchitectureRealizations), "LogicalArchitectureRealization");
            AddUnloaded(this.model.Analysis, nameof(ISystemAnalysis.OwnedOperationalAnalysisRealizations), "OperationalAnalysisRealization");

            Assert.Multiple(() =>
            {
                Assert.That(RuleRunner.Run("TJ_EPBS_04", this.model.Project), Is.Empty);
                Assert.That(RuleRunner.Run("TJ_LA_07", this.model.Project), Is.Empty);
                Assert.That(RuleRunner.Run("TJ_PA_12", this.model.Project), Is.Empty);
                Assert.That(RuleRunner.Run("TJ_SA_04", this.model.Project), Is.Empty);
            });
        }

        [Test]
        public void Verify_that_a_reference_to_a_missing_element_of_the_same_file_is_not_a_realization()
        {
            var identifiers = new List<string> { "missing" };
            this.model.Logical.MultiValueReferencePropertyIdentifiers[nameof(ILogicalArchitecture.OwnedSystemAnalysisRealizations)] = identifiers;

            Assert.That(RuleRunner.Run("TJ_LA_07", this.model.Project).Select(result => result.Element), Is.EqualTo(new[] { this.model.Logical }));
        }

        [Test]
        [Meets("TJ_G_01")]
        public void Verify_that_a_component_port_of_a_file_that_is_not_loaded_realizes_for_TJ_G_01()
        {
            var port = JustificationModel.AddPort(this.model.System, "Commands");
            var realization = new PortRealization { Id = "r", TargetElement = port };
            port.OwnedPortRealizations.Add(realization);
            PointToUnloaded(realization, nameof(IAbstractTrace.SourceElement), "ComponentPort");

            Assert.That(RuleRunner.Run("TJ_G_01", this.model.Project), Is.Empty);
        }

        [Test]
        [Breaks("TJ_G_01")]
        public void Verify_that_another_element_of_a_file_that_is_not_loaded_does_not_realize_for_TJ_G_01()
        {
            var port = JustificationModel.AddPort(this.model.System, "Commands");
            var realization = new PortRealization { Id = "r", TargetElement = port };
            port.OwnedPortRealizations.Add(realization);
            PointToUnloaded(realization, nameof(IAbstractTrace.SourceElement), "FunctionInputPort");

            Assert.That(RuleRunner.Run("TJ_G_01", this.model.Project).Select(result => result.Element), Is.EqualTo(new[] { port }));
        }

        [Test]
        [Meets("TJ_G_02")]
        public void Verify_that_a_component_exchange_of_a_file_that_is_not_loaded_realizes_for_TJ_G_02()
        {
            var exchange = new ComponentExchange { Id = "exchange", Name = "Commands" };
            this.model.System.OwnedComponentExchanges.Add(exchange);
            var realization = new ComponentExchangeRealization { Id = "r", TargetElement = exchange };
            exchange.OwnedComponentExchangeRealizations.Add(realization);
            PointToUnloaded(realization, nameof(IAbstractTrace.SourceElement), "CommunicationMean");

            Assert.That(RuleRunner.Run("TJ_G_02", this.model.Project), Is.Empty);
        }

        [Test]
        [Meets("TJ_G_03")]
        public void Verify_that_a_functional_exchange_of_a_file_that_is_not_loaded_realizes_for_TJ_G_03()
        {
            var exchange = JustificationModel.AddExchange(this.model.AddSystemFunction("Measure"), this.model.AddSystemFunction("Show"), "Value");
            var realization = new FunctionalExchangeRealization { Id = "r", TargetElement = exchange };
            exchange.OwnedFunctionalExchangeRealizations.Add(realization);
            PointToUnloaded(realization, nameof(IAbstractTrace.SourceElement), "FunctionalExchange");

            Assert.That(RuleRunner.Run("TJ_G_03", this.model.Project), Is.Empty);
        }

        [Test]
        [Breaks("TJ_G_05")]
        public void Verify_that_a_realized_component_of_a_file_that_is_not_loaded_has_no_name_for_TJ_G_05()
        {
            var board = this.model.AddPhysicalComponent("Board");
            RealizeUnloaded(board, "LogicalComponent");

            var results = RuleRunner.Run("TJ_G_05", this.model.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { board }));
                Assert.That(results[0].Message, Is.EqualTo("Physical Component 'Board' realizes an element of a file that is not loaded, of which the name is not known."));
                Assert.That(results[0].RelatedElements, Is.Empty);
            });
        }

        [Test]
        [Meets("TJ_G_05")]
        public void Verify_that_an_element_of_a_file_that_is_not_loaded_and_of_no_earlier_level_meets_TJ_G_05()
        {
            RealizeUnloaded(this.model.AddPhysicalComponent("Board"), "PhysicalComponent");
            RealizeUnloaded(this.model.AddLogicalComponent("Controller"), "SystemComponent");

            var function = this.model.AddPhysicalFunction("Compute");
            var realization = new FunctionRealization { Id = "f", SourceElement = function };
            function.OwnedFunctionRealizations.Add(realization);
            PointToUnloaded(realization, nameof(IAbstractTrace.TargetElement), "LogicalFunction");

            Assert.That(RuleRunner.Run("TJ_G_05", this.model.Project), Is.Empty);
        }

        [Test]
        [Breaks("TJ_G_05")]
        public void Verify_that_an_item_that_realizes_an_element_of_a_file_that_is_not_loaded_breaks_TJ_G_05()
        {
            var item = new ConfigurationItem { Id = "Box", Name = "Box" };
            this.model.Items.OwnedConfigurationItems.Add(item);
            var nested = new ConfigurationItem { Id = "Card", Name = "Card" };
            item.OwnedConfigurationItems.Add(nested);

            var realization = new TransfoLink { Id = "t", SourceElement = nested };
            nested.OwnedTraces.Add(realization);
            PointToUnloaded(realization, nameof(IAbstractTrace.TargetElement), "PhysicalFunction");

            var same = new TransfoLink { Id = "t2", SourceElement = item };
            item.OwnedTraces.Add(same);
            PointToUnloaded(same, nameof(IAbstractTrace.TargetElement), "ConfigurationItem");

            Assert.That(RuleRunner.Run("TJ_G_05", this.model.Project).Select(result => result.Element), Is.EqualTo(new[] { nested }));
        }

        [Test]
        [Meets("TJ_LA_03")]
        [Meets("TJ_PA_04")]
        [Meets("TJ_SA_01")]
        public void Verify_that_a_function_of_a_file_that_is_not_loaded_realizes_for_the_rules_of_the_functions()
        {
            var activity = new OperationalActivity { Id = "activity", Name = "Observe" };
            this.model.RootActivity.OwnedFunctions.Add(activity);
            RealizeFromUnloaded(activity, "SystemFunction");
            RealizeFromUnloaded(this.model.AddSystemFunction("Observe"), "LogicalFunction");
            RealizeFromUnloaded(this.model.AddLogicalFunction("Observe"), "PhysicalFunction");

            Assert.Multiple(() =>
            {
                Assert.That(RuleRunner.Run("TJ_SA_01", this.model.Project), Is.Empty);
                Assert.That(RuleRunner.Run("TJ_LA_03", this.model.Project), Is.Empty);
                Assert.That(RuleRunner.Run("TJ_PA_04", this.model.Project), Is.Empty);
            });
        }

        [Test]
        [Breaks("TJ_LA_03")]
        public void Verify_that_a_function_of_another_level_in_a_file_that_is_not_loaded_does_not_realize_for_TJ_LA_03()
        {
            var function = this.model.AddSystemFunction("Observe");
            RealizeFromUnloaded(function, "PhysicalFunction");

            Assert.That(RuleRunner.Run("TJ_LA_03", this.model.Project).Select(result => result.Element), Is.EqualTo(new[] { function }));
        }

        [Test]
        [Meets("TJ_LA_06")]
        [Meets("TJ_SA_03")]
        [Meets("TJ_PA_01")]
        public void Verify_that_a_component_of_a_file_that_is_not_loaded_realizes_for_the_rules_of_the_components()
        {
            var entity = new Entity { Id = "entity", Name = "Operator" };
            this.model.Entities.OwnedEntities.Add(entity);
            RealizeFromUnloaded(entity, "SystemComponent");
            RealizeFromUnloaded(this.model.System, "LogicalComponent");
            RealizeFromUnloaded(this.model.AddLogicalComponent("Controller"), "PhysicalComponent");

            Assert.Multiple(() =>
            {
                Assert.That(RuleRunner.Run("TJ_SA_03", this.model.Project), Is.Empty);
                Assert.That(RuleRunner.Run("TJ_LA_06", this.model.Project), Is.Empty);
                Assert.That(RuleRunner.Run("TJ_PA_01", this.model.Project), Is.Empty);
            });
        }

        [Test]
        [Meets("TJ_PA_01")]
        public void Verify_that_a_logical_component_with_a_part_in_a_file_that_is_not_loaded_is_no_leaf_for_TJ_PA_01()
        {
            var controller = this.model.AddLogicalComponent("Controller");
            AddUnloaded(controller, nameof(IComponent.OwnedFeatures), "Part");

            var other = this.model.AddLogicalComponent("Other");
            AddUnloaded(other, nameof(IComponent.OwnedFeatures), "ComponentPort");

            Assert.That(RuleRunner.Run("TJ_PA_01", this.model.Project).Select(result => result.Element), Is.EqualTo(new[] { other }));
        }

        [Test]
        [Breaks("TJ_PA_02")]
        public void Verify_that_physical_components_of_a_file_that_is_not_loaded_count_for_TJ_PA_02()
        {
            var controller = this.model.AddLogicalComponent("Controller");
            JustificationModel.Realize(this.model.AddPhysicalComponent("Board"), controller);
            RealizeFromUnloaded(controller, "PhysicalComponent");

            var results = RuleRunner.Run("TJ_PA_02", this.model.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { controller }));
                Assert.That(
                    results[0].Message,
                    Is.EqualTo("Logical Component 'Controller' is realized by more than one physical component: Physical Component 'Board', a physical component of a file that is not loaded."));
            });
        }

        [Test]
        [Breaks("TJ_PA_06")]
        public void Verify_that_a_realized_logical_component_of_a_file_that_is_not_loaded_makes_TJ_PA_06_apply()
        {
            var board = this.model.AddPhysicalComponent("Board");
            RealizeUnloaded(board, "LogicalComponent");
            var unused = this.model.AddLogicalInterface("Telemetry");
            board.OwnedInterfaceUses.Add(new InterfaceUse { Id = "use", UsedInterface = unused });

            var results = RuleRunner.Run("TJ_PA_06", this.model.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { board }));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new[] { unused }));
            });
        }

        [Test]
        public void Verify_that_TJ_PA_06_reports_nothing_for_a_component_with_an_interface_of_a_file_that_is_not_loaded()
        {
            var board = this.model.AddPhysicalComponent("Board");
            JustificationModel.Realize(board, this.model.AddLogicalComponent("Controller"));
            board.OwnedInterfaceUses.Add(new InterfaceUse { Id = "use", UsedInterface = this.model.AddLogicalInterface("Telemetry") });
            AddUnloaded(JustificationModel.AddPort(board, "port"), nameof(IPort.ProvidedInterfaces), "Interface");

            Assert.That(RuleRunner.Run("TJ_PA_06", this.model.Project), Is.Empty);
        }

        [Test]
        [Breaks("TJ_PA_07")]
        public void Verify_that_an_interface_of_a_file_that_is_not_loaded_breaks_TJ_PA_07()
        {
            var board = this.model.AddPhysicalComponent("Board");
            var use = new InterfaceUse { Id = "use" };
            board.OwnedInterfaceUses.Add(use);
            PointToUnloaded(use, nameof(IInterfaceUse.UsedInterface), "Interface");

            var node = this.model.AddPhysicalComponent("Node");
            AddUnloaded(JustificationModel.AddPort(node, "port"), nameof(IPort.RequiredInterfaces), "Interface");

            var results = RuleRunner.Run("TJ_PA_07", this.model.Project, new ValidationSettings { TransitionInterfacesWithComponents = true });

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EquivalentTo(new[] { board, node }));
                Assert.That(
                    results.Select(result => result.Message),
                    Does.Contain("Physical Component 'Board' uses, implements, provides or requires an interface of a file that is not loaded, which is not defined in the physical architecture."));
            });
        }

        [Test]
        [Meets("TJ_PA_10")]
        [Meets("TJ_SA_02")]
        public void Verify_that_a_realized_component_of_a_file_that_is_not_loaded_counts_for_TJ_PA_10_and_TJ_SA_02()
        {
            RealizeUnloaded(this.model.AddPhysicalComponent("Operator", true), "LogicalComponent");
            RealizeUnloaded(this.model.AddSystemActor("Operator"), "Entity");

            Assert.Multiple(() =>
            {
                Assert.That(RuleRunner.Run("TJ_PA_10", this.model.Project), Is.Empty);
                Assert.That(RuleRunner.Run("TJ_SA_02", this.model.Project), Is.Empty);
            });
        }

        [Test]
        [Breaks("TJ_PA_10")]
        public void Verify_that_a_realized_component_of_another_level_in_a_file_that_is_not_loaded_does_not_count_for_TJ_PA_10()
        {
            var actor = this.model.AddPhysicalComponent("Operator", true);
            RealizeUnloaded(actor, "SystemComponent");

            Assert.That(RuleRunner.Run("TJ_PA_10", this.model.Project).Select(result => result.Element), Is.EqualTo(new[] { actor }));
        }

        /// <summary>
        /// Makes a single reference look like one that was read from a file and leads to an element of a file
        /// that is not loaded.
        /// </summary>
        /// <param name="owner">the element that has the reference</param>
        /// <param name="propertyName">the name of the reference property</param>
        /// <param name="typeName">the name of the class the file gives for the target</param>
        private static void PointToUnloaded(IAurigaElement owner, string propertyName, string typeName)
        {
            var identifier = $"other.capella#{owner.Id}.{propertyName}";

            owner.SingleValueReferencePropertyIdentifiers[propertyName] = identifier;
            owner.ReferenceTypes[identifier] = new ReferenceType("org.polarsys.capella.core.data.any", "http://www.polarsys.org/capella/core/any/7.0.0", typeName);
        }

        /// <summary>
        /// Makes a list look like one that was read from a file and has a value that leads to an element of a
        /// file that is not loaded.
        /// </summary>
        /// <param name="owner">the element that has the list</param>
        /// <param name="propertyName">the name of the property</param>
        /// <param name="typeName">the name of the class the file gives for the target</param>
        private static void AddUnloaded(IAurigaElement owner, string propertyName, string typeName)
        {
            if (!owner.MultiValueReferencePropertyIdentifiers.TryGetValue(propertyName, out var identifiers))
            {
                identifiers = new List<string>();
                owner.MultiValueReferencePropertyIdentifiers[propertyName] = identifiers;
            }

            var identifier = $"other.capella#{owner.Id}.{propertyName}.{identifiers.Count}";

            identifiers.Add(identifier);
            owner.ReferenceTypes[identifier] = new ReferenceType("org.polarsys.capella.core.data.any", "http://www.polarsys.org/capella/core/any/7.0.0", typeName);
        }

        /// <summary>
        /// Makes a component realize a component of a file that is not loaded.
        /// </summary>
        /// <param name="realizing">the component that realizes</param>
        /// <param name="typeName">the name of the class the file gives for the realized component</param>
        private static void RealizeUnloaded(IComponent realizing, string typeName)
        {
            var realization = new ComponentRealization { Id = $"{realizing.Id}-realizes-unloaded", SourceElement = realizing };
            realizing.OwnedComponentRealizations.Add(realization);
            PointToUnloaded(realization, nameof(IAbstractTrace.TargetElement), typeName);
        }

        /// <summary>
        /// Makes a component of a file that is not loaded realize a component. The realization is kept in the
        /// realized component, as only a realization of a loaded file can be seen.
        /// </summary>
        /// <param name="realized">the component that is realized</param>
        /// <param name="typeName">the name of the class the file gives for the realizing component</param>
        private static void RealizeFromUnloaded(IComponent realized, string typeName)
        {
            var realization = new ComponentRealization { Id = $"unloaded-realizes-{realized.Id}", TargetElement = realized };
            realized.OwnedComponentRealizations.Add(realization);
            PointToUnloaded(realization, nameof(IAbstractTrace.SourceElement), typeName);
        }

        /// <summary>
        /// Makes a function of a file that is not loaded realize a function. The realization is kept in the
        /// realized function, as only a realization of a loaded file can be seen.
        /// </summary>
        /// <param name="realized">the function that is realized</param>
        /// <param name="typeName">the name of the class the file gives for the realizing function</param>
        private static void RealizeFromUnloaded(IAbstractFunction realized, string typeName)
        {
            var realization = new FunctionRealization { Id = $"unloaded-realizes-{realized.Id}", TargetElement = realized };
            realized.OwnedFunctionRealizations.Add(realization);
            PointToUnloaded(realization, nameof(IAbstractTrace.SourceElement), typeName);
        }
    }
}
