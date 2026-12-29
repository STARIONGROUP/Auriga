// ------------------------------------------------------------------------------------------------
// <copyright file="InterfaceLocationRulesTestFixture.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Tests.Rules.Interfaces
{
    using System.Linq;

    using Auriga.Model.Capellamodeller;
    using Auriga.Model.Cs;
    using Auriga.Model.Ctx;
    using Auriga.Model.Epbs;
    using Auriga.Model.Fa;
    using Auriga.Model.Information;
    using Auriga.Model.Information.Communication;
    using Auriga.Model.La;
    using Auriga.Model.Libraries;
    using Auriga.Model.Oa;
    using Auriga.Model.Pa;

    using NUnit.Framework;

    /// <summary>
    /// Tests the check of the rule DWF_I_13, on the place of the interfaces and exchange items a component
    /// is linked to, for each kind of link and each kind of component.
    /// </summary>
    [TestFixture]
    public class InterfaceLocationRulesTestFixture
    {
        private SystemEngineering engineering = null!;

        private SystemAnalysis analysis = null!;

        private PhysicalArchitecture physical = null!;

        private Interface systemInterface = null!;

        private Interface logicalInterface = null!;

        private Interface physicalInterface = null!;

        private Interface innerInterface = null!;

        private ExchangeItem logicalItem = null!;

        private ExchangeItem physicalItem = null!;

        private SystemComponent system = null!;

        private LogicalComponent controller = null!;

        private LogicalComponent child = null!;

        private LogicalComponent other = null!;

        private PhysicalComponent node = null!;

        private ConfigurationItem configurationItem = null!;

        private Project project = null!;

        [SetUp]
        public void SetUp()
        {
            this.systemInterface = new Interface { Id = "systemInterface", Name = "System Interface" };
            this.logicalInterface = new Interface { Id = "logicalInterface", Name = "Logical Interface" };
            this.physicalInterface = new Interface { Id = "physicalInterface", Name = "Physical Interface" };
            this.innerInterface = new Interface { Id = "innerInterface", Name = "Inner Interface" };
            this.logicalItem = new ExchangeItem { Id = "logicalItem", Name = "Logical Item" };
            this.physicalItem = new ExchangeItem { Id = "physicalItem", Name = "Physical Item" };

            this.system = new SystemComponent { Id = "system", Name = "System" };
            this.controller = new LogicalComponent { Id = "controller", Name = "Controller" };
            this.child = new LogicalComponent { Id = "child", Name = "Child" };
            this.other = new LogicalComponent { Id = "other", Name = "Other" };
            this.node = new PhysicalComponent { Id = "node", Name = "Node" };
            this.configurationItem = new ConfigurationItem { Id = "configurationItem", Name = "Item" };

            var systemInterfaces = new InterfacePkg { Id = "systemInterfaces" };
            systemInterfaces.OwnedInterfaces.Add(this.systemInterface);

            var systemComponents = new SystemComponentPkg { Id = "systemComponents" };
            systemComponents.OwnedSystemComponents.Add(this.system);

            this.analysis = new SystemAnalysis { Id = "analysis", OwnedInterfacePkg = systemInterfaces, OwnedSystemComponentPkg = systemComponents };

            var nested = new InterfacePkg { Id = "nested" };
            nested.OwnedInterfaces.Add(this.logicalInterface);

            var logicalInterfaces = new InterfacePkg { Id = "logicalInterfaces" };
            logicalInterfaces.OwnedInterfacePkgs.Add(nested);
            logicalInterfaces.OwnedExchangeItems.Add(this.logicalItem);

            var innerInterfaces = new InterfacePkg { Id = "innerInterfaces" };
            innerInterfaces.OwnedInterfaces.Add(this.innerInterface);
            this.controller.OwnedInterfacePkg = innerInterfaces;
            this.controller.OwnedLogicalComponents.Add(this.child);

            var logicalComponents = new LogicalComponentPkg { Id = "logicalComponents" };
            logicalComponents.OwnedLogicalComponents.Add(this.controller);
            logicalComponents.OwnedLogicalComponents.Add(this.other);

            var logical = new LogicalArchitecture { Id = "logical", OwnedInterfacePkg = logicalInterfaces, OwnedLogicalComponentPkg = logicalComponents };

            var physicalInterfaces = new InterfacePkg { Id = "physicalInterfaces" };
            physicalInterfaces.OwnedInterfaces.Add(this.physicalInterface);
            physicalInterfaces.OwnedExchangeItems.Add(this.physicalItem);

            var physicalComponents = new PhysicalComponentPkg { Id = "physicalComponents" };
            physicalComponents.OwnedPhysicalComponents.Add(this.node);

            this.physical = new PhysicalArchitecture { Id = "physical", OwnedInterfacePkg = physicalInterfaces, OwnedPhysicalComponentPkg = physicalComponents };

            var items = new ConfigurationItemPkg { Id = "items" };
            items.OwnedConfigurationItems.Add(this.configurationItem);

            this.engineering = new SystemEngineering { Id = "engineering" };
            this.engineering.OwnedArchitectures.Add(this.analysis);
            this.engineering.OwnedArchitectures.Add(logical);
            this.engineering.OwnedArchitectures.Add(this.physical);
            this.engineering.OwnedArchitectures.Add(new EPBSArchitecture { Id = "epbs", OwnedConfigurationItemPkg = items });

            this.project = new Project { Id = "project", Name = "Model" };
            this.project.OwnedModelRoots.Add(this.engineering);
        }

        [Test]
        [Breaks("DWF_I_13")]
        public void Verify_that_a_logical_component_linked_to_an_interface_out_of_reach_breaks_DWF_I_13()
        {
            var inner = Implement(this.other, this.innerInterface, "inner");
            var lower = Use(this.other, this.physicalInterface, "lower");

            var results = RuleRunner.Run("DWF_I_13", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EquivalentTo(new object[] { inner, lower }));
                Assert.That(results.Single(result => result.Element == inner).Message, Is.EqualTo("Logical Component 'Other' is linked through Interface Implementation without a name to Interface 'Inner Interface', which is defined in a place this component cannot reach."));
                Assert.That(results.Single(result => result.Element == inner).RelatedElements, Is.EqualTo(new object[] { this.other, this.innerInterface }));
                Assert.That(results[0].Severity, Is.EqualTo(Severity.Warning));
            });
        }

        [Test]
        [Meets("DWF_I_13")]
        public void Verify_that_a_logical_component_linked_to_interfaces_within_reach_meets_DWF_I_13()
        {
            Implement(this.child, this.innerInterface, "parent");
            Implement(this.other, this.logicalInterface, "own");
            Use(this.other, this.systemInterface, "above");

            // an interface that sits inside a component of a level above is within reach as well
            var deep = new Interface { Id = "deep" };
            this.system.OwnedInterfacePkg = new InterfacePkg { Id = "deepInterfaces" };
            this.system.OwnedInterfacePkg.OwnedInterfaces.Add(deep);
            Use(this.other, deep, "deep");

            Assert.That(RuleRunner.Run("DWF_I_13", this.engineering), Is.Empty);
        }

        [Test]
        [Breaks("DWF_I_13")]
        public void Verify_that_a_logical_component_linked_to_a_realized_logical_interface_breaks_DWF_I_13()
        {
            Realize(this.physicalInterface, this.logicalInterface);
            var implementation = Implement(this.other, this.logicalInterface, "implementation");

            Assert.That(RuleRunner.Run("DWF_I_13", this.engineering).Select(result => result.Element), Is.EqualTo(new[] { implementation }));
        }

        [Test]
        [Breaks("DWF_I_13")]
        public void Verify_that_a_system_component_linked_to_an_interface_outside_the_system_analysis_breaks_DWF_I_13()
        {
            var use = Use(this.system, this.logicalInterface, "use");

            Assert.That(RuleRunner.Run("DWF_I_13", this.engineering).Select(result => result.Element), Is.EqualTo(new[] { use }));
        }

        [Test]
        [Meets("DWF_I_13")]
        public void Verify_that_a_system_component_linked_to_an_interface_of_the_system_analysis_meets_DWF_I_13()
        {
            Use(this.system, this.systemInterface, "use");
            Implement(this.system, this.systemInterface, "implementation");

            Assert.That(RuleRunner.Run("DWF_I_13", this.engineering), Is.Empty);
        }

        [Test]
        [Breaks("DWF_I_13")]
        public void Verify_that_a_physical_component_linked_to_an_interface_its_logical_component_does_not_have_breaks_DWF_I_13()
        {
            this.node.OwnedComponentRealizations.Add(new ComponentRealization { Id = "realization", SourceElement = this.node, TargetElement = this.other });
            Implement(this.other, this.logicalInterface, "logical");

            var use = Use(this.node, this.logicalInterface, "use");

            Assert.That(RuleRunner.Run("DWF_I_13", this.engineering).Select(result => result.Element), Is.EqualTo(new[] { use }));
        }

        [Test]
        [Meets("DWF_I_13")]
        public void Verify_that_a_physical_component_linked_to_interfaces_within_reach_meets_DWF_I_13()
        {
            // without a realized logical component, every interface of the levels above is within reach
            Use(this.node, this.innerInterface, "above");
            Implement(this.node, this.physicalInterface, "own");

            Assert.That(RuleRunner.Run("DWF_I_13", this.engineering), Is.Empty);

            // with one, the interfaces of that logical component are
            this.node.OwnedInterfaceUses.Clear();
            this.node.OwnedComponentRealizations.Add(new ComponentRealization { Id = "realization", SourceElement = this.node, TargetElement = this.other });
            Implement(this.other, this.logicalInterface, "logical");
            AddPort(this.other, "logicalPort").RequiredInterfaces.Add(this.systemInterface);
            Implement(this.node, this.logicalInterface, "implemented");
            Use(this.node, this.systemInterface, "required");

            Assert.That(RuleRunner.Run("DWF_I_13", this.engineering), Is.Empty);
        }

        [Test]
        [Breaks("DWF_I_13")]
        public void Verify_that_a_configuration_item_linked_to_an_interface_its_physical_component_does_not_have_breaks_DWF_I_13()
        {
            this.configurationItem.OwnedPhysicalArtifactRealizations.Add(new PhysicalArtifactRealization { Id = "artifact", SourceElement = this.configurationItem, TargetElement = this.node });
            Use(this.node, this.physicalInterface, "used");

            var implementation = Implement(this.configurationItem, this.physicalInterface, "implementation");

            Assert.That(RuleRunner.Run("DWF_I_13", this.engineering).Select(result => result.Element), Is.EqualTo(new[] { implementation }));
        }

        [Test]
        [Meets("DWF_I_13")]
        public void Verify_that_a_configuration_item_linked_to_the_interfaces_of_its_physical_component_meets_DWF_I_13()
        {
            this.configurationItem.OwnedPhysicalArtifactRealizations.Add(new PhysicalArtifactRealization { Id = "artifact", SourceElement = this.configurationItem, TargetElement = this.node });
            Use(this.node, this.physicalInterface, "used");
            Implement(this.node, this.logicalInterface, "implemented");

            Use(this.configurationItem, this.physicalInterface, "use");
            Implement(this.configurationItem, this.logicalInterface, "implementation");

            Assert.That(RuleRunner.Run("DWF_I_13", this.engineering), Is.Empty);
        }

        [Test]
        [Meets("DWF_I_13")]
        public void Verify_that_nothing_is_reported_for_a_component_Capella_has_no_answer_for()
        {
            var entity = new Entity { Id = "entity" };
            var entities = new EntityPkg { Id = "entities" };
            entities.OwnedEntities.Add(entity);
            this.engineering.OwnedArchitectures.Add(new OperationalAnalysis { Id = "operational", OwnedEntityPkg = entities });
            Use(entity, this.physicalInterface, "entity");

            // without a system analysis there is no answer for a port of the physical level
            this.engineering.OwnedArchitectures.Remove(this.analysis);
            AddPort(this.node, "port").ProvidedInterfaces.Add(this.systemInterface);

            Assert.That(RuleRunner.Run("DWF_I_13", this.engineering), Is.Empty);
        }

        [Test]
        [Breaks("DWF_I_13")]
        public void Verify_that_a_link_to_an_exchange_item_of_a_lower_level_breaks_DWF_I_13()
        {
            var link = new CommunicationLink { Id = "link", ExchangeItem = this.physicalItem };
            this.other.OwnedCommunicationLinks.Add(link);

            var results = RuleRunner.Run("DWF_I_13", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { link }));
                Assert.That(results[0].Message, Is.EqualTo("Logical Component 'Other' is linked through Communication Link without a name to Exchange Item 'Physical Item', which is defined in a place this component cannot reach."));
            });
        }

        [Test]
        [Meets("DWF_I_13")]
        public void Verify_that_links_to_exchange_items_of_the_level_or_above_meet_DWF_I_13()
        {
            this.other.OwnedCommunicationLinks.Add(new CommunicationLink { Id = "own", ExchangeItem = this.logicalItem });
            this.node.OwnedCommunicationLinks.Add(new CommunicationLink { Id = "above", ExchangeItem = this.logicalItem });
            this.node.OwnedCommunicationLinks.Add(new CommunicationLink { Id = "physical", ExchangeItem = this.physicalItem });
            this.node.OwnedCommunicationLinks.Add(new CommunicationLink { Id = "empty" });

            Assert.That(RuleRunner.Run("DWF_I_13", this.engineering), Is.Empty);
        }

        [Test]
        [Breaks("DWF_I_13")]
        public void Verify_that_a_port_with_an_interface_out_of_reach_breaks_DWF_I_13()
        {
            // an interface of another component, one of a lower level, and one of its own component that the component implements
            var foreign = AddPort(this.other, "foreign");
            foreign.ProvidedInterfaces.Add(this.innerInterface);
            foreign.RequiredInterfaces.Add(this.physicalInterface);

            Implement(this.controller, this.innerInterface, "implementation");
            var own = AddPort(this.controller, "own");
            own.ProvidedInterfaces.Add(this.innerInterface);

            // a logical interface that is realized is out of reach for a port of the physical level
            Realize(this.physicalInterface, this.logicalInterface);
            var realized = AddPort(this.node, "realized");
            realized.RequiredInterfaces.Add(this.logicalInterface);

            var results = RuleRunner.Run("DWF_I_13", this.engineering).Where(result => result.Element is ComponentPort).ToList();

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EquivalentTo(new object[] { foreign, foreign, own, realized }));
                Assert.That(results.First(result => result.Element == own).Message, Is.EqualTo("Logical Component 'Controller' is linked through Component Port 'own' to Interface 'Inner Interface', which is defined in a place this component cannot reach."));
            });
        }

        [Test]
        [Meets("DWF_I_13")]
        public void Verify_that_a_port_with_interfaces_within_reach_meets_DWF_I_13()
        {
            var own = AddPort(this.controller, "own");
            own.ProvidedInterfaces.Add(this.innerInterface);
            own.RequiredInterfaces.Add(this.logicalInterface);

            AddPort(this.child, "child").RequiredInterfaces.Add(this.innerInterface);

            var physicalPort = AddPort(this.node, "physical");
            physicalPort.ProvidedInterfaces.Add(this.physicalInterface);
            physicalPort.ProvidedInterfaces.Add(this.logicalInterface);
            physicalPort.RequiredInterfaces.Add(this.systemInterface);

            Assert.That(RuleRunner.Run("DWF_I_13", this.engineering), Is.Empty);
        }

        [Test]
        [Meets("DWF_I_13")]
        public void Verify_that_components_linked_to_interfaces_of_a_library_the_model_refers_to_meet_DWF_I_13()
        {
            var library = new LibraryModel("lib");
            Refer(this.project, library.Root);

            Implement(this.system, library.SystemInterface, "system");
            Use(this.other, library.LogicalInterface, "logical");
            Implement(this.other, library.InnerInterface, "inner");
            Use(this.node, library.PhysicalInterface, "physical");

            // an interface of the level before the physical architecture of the library, for a component that realizes none
            Implement(this.node, library.LogicalInterface, "before");

            Assert.That(RuleRunner.Run("DWF_I_13", this.project), Is.Empty);

            // and for a component that realizes one that is linked to the interface in the same way
            this.node.OwnedComponentRealizations.Add(new ComponentRealization { Id = "realization", SourceElement = this.node, TargetElement = this.other });
            AddPort(this.other, "provided").ProvidedInterfaces.Add(library.LogicalInterface);

            Assert.That(RuleRunner.Run("DWF_I_13", this.project), Is.Empty);
        }

        [Test]
        [Meets("DWF_I_13")]
        public void Verify_that_ports_and_links_to_elements_of_a_library_at_their_level_or_above_meet_DWF_I_13()
        {
            var library = new LibraryModel("lib");
            Refer(this.project, library.Root);

            var logicalPort = AddPort(this.other, "logicalPort");
            logicalPort.ProvidedInterfaces.Add(library.InnerInterface);
            logicalPort.RequiredInterfaces.Add(library.SystemInterface);

            // for a port, a logical interface of a library is within reach of the physical level also when it is realized
            Realize(library.PhysicalInterface, library.LogicalInterface);
            var physicalPort = AddPort(this.node, "physicalPort");
            physicalPort.ProvidedInterfaces.Add(library.PhysicalInterface);
            physicalPort.RequiredInterfaces.Add(library.LogicalInterface);

            this.other.OwnedCommunicationLinks.Add(new CommunicationLink { Id = "logicalLink", ExchangeItem = library.LogicalItem });
            this.node.OwnedCommunicationLinks.Add(new CommunicationLink { Id = "above", ExchangeItem = library.LogicalItem });
            this.node.OwnedCommunicationLinks.Add(new CommunicationLink { Id = "physicalLink", ExchangeItem = library.PhysicalItem });

            Assert.That(RuleRunner.Run("DWF_I_13", this.project), Is.Empty);
        }

        [Test]
        [Meets("DWF_I_13")]
        public void Verify_that_elements_of_a_library_of_a_library_and_of_the_nearest_level_above_meet_DWF_I_13()
        {
            // the model refers to a library that refers to another one, which has no logical architecture
            var near = new LibraryModel("near");
            var far = new LibraryModel("far");
            far.Engineering.OwnedArchitectures.Remove(far.Logical);
            Refer(this.project, near.Root);
            Refer(near.Root, far.Root);

            // the system analysis of the far library stands for the logical architecture
            Implement(this.other, far.SystemInterface, "far");
            AddPort(this.other, "port").ProvidedInterfaces.Add(far.SystemInterface);
            this.node.OwnedCommunicationLinks.Add(new CommunicationLink { Id = "link", ExchangeItem = far.PhysicalItem });

            Assert.That(RuleRunner.Run("DWF_I_13", this.project), Is.Empty);
        }

        [Test]
        [Breaks("DWF_I_13")]
        public void Verify_that_links_to_elements_of_a_model_that_is_not_a_library_of_the_model_break_DWF_I_13()
        {
            // the other model is loaded, but the model does not refer to it
            var stranger = new LibraryModel("stranger");

            var implementation = Implement(this.other, stranger.LogicalInterface, "stranger");
            var port = AddPort(this.other, "port");
            port.RequiredInterfaces.Add(stranger.LogicalInterface);
            var link = new CommunicationLink { Id = "link", ExchangeItem = stranger.LogicalItem };
            this.other.OwnedCommunicationLinks.Add(link);

            var results = RuleRunner.Run("DWF_I_13", this.project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EquivalentTo(new object[] { implementation, port, link }));
                Assert.That(results.First(result => result.Element == implementation).Message, Is.EqualTo("Logical Component 'Other' is linked through Interface Implementation without a name to Interface 'stranger Logical Interface', which is defined in a place this component cannot reach."));
            });
        }

        [Test]
        [Breaks("DWF_I_13")]
        public void Verify_that_links_to_elements_of_a_library_that_it_does_not_offer_to_the_level_break_DWF_I_13()
        {
            var library = new LibraryModel("lib");
            Refer(this.project, library.Root);

            // a component takes from the architecture of its own level only, and not from a level below
            var above = Implement(this.other, library.SystemInterface, "above");
            var below = Use(this.other, library.PhysicalInterface, "below");

            // a port and a link take from their level and the levels above, and not from a level below
            var port = AddPort(this.other, "port");
            port.ProvidedInterfaces.Add(library.PhysicalInterface);
            var link = new CommunicationLink { Id = "link", ExchangeItem = library.PhysicalItem };
            this.other.OwnedCommunicationLinks.Add(link);

            Assert.That(RuleRunner.Run("DWF_I_13", this.project).Select(result => result.Element), Is.EquivalentTo(new object[] { above, below, port, link }));
        }

        [Test]
        [Breaks("DWF_I_13")]
        public void Verify_that_a_physical_component_linked_to_a_logical_interface_of_a_library_that_is_held_back_breaks_DWF_I_13()
        {
            var library = new LibraryModel("lib");
            Refer(this.project, library.Root);

            // an interface that another interface realizes is held back
            Realize(library.PhysicalInterface, library.LogicalInterface);
            var realized = Use(this.node, library.LogicalInterface, "realized");

            Assert.That(RuleRunner.Run("DWF_I_13", this.project).Select(result => result.Element), Is.EqualTo(new[] { realized }));

            // and so is one that the realized logical component is not linked to in the same way
            library.PhysicalInterface.OwnedInterfaceAllocations.Clear();
            this.node.OwnedComponentRealizations.Add(new ComponentRealization { Id = "realization", SourceElement = this.node, TargetElement = this.other });
            Implement(this.other, library.LogicalInterface, "implemented");

            Assert.That(RuleRunner.Run("DWF_I_13", this.project).Select(result => result.Element), Is.EqualTo(new[] { realized }));
        }

        [Test]
        [Meets("DWF_I_13")]
        public void Verify_that_nothing_is_reported_where_Capella_fails_on_a_library()
        {
            // a library without an architecture at the logical level or above: Capella fails for the logical level
            var library = new LibraryModel("lib");
            library.Engineering.OwnedArchitectures.Remove(library.Analysis);
            library.Engineering.OwnedArchitectures.Remove(library.Logical);
            Refer(this.project, library.Root);

            Implement(this.other, this.physicalInterface, "implementation");
            AddPort(this.other, "port").ProvidedInterfaces.Add(this.physicalInterface);
            this.other.OwnedCommunicationLinks.Add(new CommunicationLink { Id = "link", ExchangeItem = this.physicalItem });

            // a physical architecture of a library without an architecture before it: Capella fails for a physical component
            Use(this.node, this.innerInterface, "use");
            this.node.OwnedComponentRealizations.Add(new ComponentRealization { Id = "realization", SourceElement = this.node, TargetElement = this.other });

            Assert.That(RuleRunner.Run("DWF_I_13", this.project), Is.Empty);
        }

        [Test]
        [Meets("DWF_I_13")]
        public void Verify_that_nothing_is_reported_for_ports_and_links_where_libraries_refer_to_each_other()
        {
            var first = new LibraryModel("first");
            var second = new LibraryModel("second");
            Refer(this.project, first.Root);
            Refer(first.Root, second.Root);
            Refer(second.Root, first.Root);

            AddPort(this.other, "port").ProvidedInterfaces.Add(this.physicalInterface);
            this.other.OwnedCommunicationLinks.Add(new CommunicationLink { Id = "link", ExchangeItem = this.physicalItem });

            // a component is not affected: Capella does not ask the libraries for their own libraries there
            var implementation = Implement(this.other, this.physicalInterface, "implementation");
            Use(this.other, second.LogicalInterface, "second");

            Assert.That(RuleRunner.Run("DWF_I_13", this.project).Select(result => result.Element), Is.EqualTo(new[] { implementation }));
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
        /// Lets a component implement an interface.
        /// </summary>
        /// <param name="component">the component</param>
        /// <param name="implemented">the interface</param>
        /// <param name="id">the identifier of the implementation</param>
        /// <returns>the interface implementation</returns>
        private static InterfaceImplementation Implement(IComponent component, Interface implemented, string id)
        {
            var implementation = new InterfaceImplementation { Id = "implementation-" + id, ImplementedInterface = implemented };
            component.OwnedInterfaceImplementations.Add(implementation);

            return implementation;
        }

        /// <summary>
        /// Lets a component use an interface.
        /// </summary>
        /// <param name="component">the component</param>
        /// <param name="used">the interface</param>
        /// <param name="id">the identifier of the use</param>
        /// <returns>the interface use</returns>
        private static InterfaceUse Use(IComponent component, Interface used, string id)
        {
            var use = new InterfaceUse { Id = "use-" + id, UsedInterface = used };
            component.OwnedInterfaceUses.Add(use);

            return use;
        }

        /// <summary>
        /// Adds a component port to a component.
        /// </summary>
        /// <param name="component">the component</param>
        /// <param name="name">the name and identifier of the port</param>
        /// <returns>the port</returns>
        private static ComponentPort AddPort(IComponent component, string name)
        {
            var port = new ComponentPort { Id = name, Name = name };
            component.OwnedFeatures.Add(port);

            return port;
        }

        /// <summary>
        /// Lets an interface of the physical architecture realize a logical interface, with a logical
        /// interface realization.
        /// </summary>
        /// <param name="realizing">the physical interface</param>
        /// <param name="realized">the logical interface</param>
        private static void Realize(Interface realizing, Interface realized)
        {
            realizing.OwnedInterfaceAllocations.Add(new LogicalInterfaceRealization { Id = "interfaceRealization", SourceElement = realizing, TargetElement = realized });
        }

        /// <summary>
        /// A library with a system analysis, a logical architecture and a physical architecture, each with
        /// an interface, and with exchange items at the logical and the physical level.
        /// </summary>
        private sealed class LibraryModel
        {
            /// <summary>
            /// Initializes a new instance of the <see cref="LibraryModel" /> class.
            /// </summary>
            /// <param name="name">the name of the library, which starts the identifiers and names of its elements</param>
            public LibraryModel(string name)
            {
                this.SystemInterface = new Interface { Id = $"{name}-systemInterface", Name = $"{name} System Interface" };
                this.LogicalInterface = new Interface { Id = $"{name}-logicalInterface", Name = $"{name} Logical Interface" };
                this.InnerInterface = new Interface { Id = $"{name}-innerInterface", Name = $"{name} Inner Interface" };
                this.PhysicalInterface = new Interface { Id = $"{name}-physicalInterface", Name = $"{name} Physical Interface" };
                this.LogicalItem = new ExchangeItem { Id = $"{name}-logicalItem", Name = $"{name} Logical Item" };
                this.PhysicalItem = new ExchangeItem { Id = $"{name}-physicalItem", Name = $"{name} Physical Item" };

                var systemInterfaces = new InterfacePkg { Id = $"{name}-systemInterfaces" };
                systemInterfaces.OwnedInterfaces.Add(this.SystemInterface);
                this.Analysis = new SystemAnalysis { Id = $"{name}-analysis", OwnedInterfacePkg = systemInterfaces };

                var logicalInterfaces = new InterfacePkg { Id = $"{name}-logicalInterfaces" };
                logicalInterfaces.OwnedInterfaces.Add(this.LogicalInterface);
                logicalInterfaces.OwnedExchangeItems.Add(this.LogicalItem);

                // an interface inside a component of the library
                var innerInterfaces = new InterfacePkg { Id = $"{name}-innerInterfaces" };
                innerInterfaces.OwnedInterfaces.Add(this.InnerInterface);
                var logicalComponents = new LogicalComponentPkg { Id = $"{name}-logicalComponents" };
                logicalComponents.OwnedLogicalComponents.Add(new LogicalComponent { Id = $"{name}-component", OwnedInterfacePkg = innerInterfaces });
                this.Logical = new LogicalArchitecture { Id = $"{name}-logical", OwnedInterfacePkg = logicalInterfaces, OwnedLogicalComponentPkg = logicalComponents };

                var physicalInterfaces = new InterfacePkg { Id = $"{name}-physicalInterfaces" };
                physicalInterfaces.OwnedInterfaces.Add(this.PhysicalInterface);
                physicalInterfaces.OwnedExchangeItems.Add(this.PhysicalItem);
                var physical = new PhysicalArchitecture { Id = $"{name}-physical", OwnedInterfacePkg = physicalInterfaces };

                this.Engineering = new SystemEngineering { Id = $"{name}-engineering" };
                this.Engineering.OwnedArchitectures.Add(this.Analysis);
                this.Engineering.OwnedArchitectures.Add(this.Logical);
                this.Engineering.OwnedArchitectures.Add(physical);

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
            /// Gets the system analysis of the library.
            /// </summary>
            public SystemAnalysis Analysis { get; }

            /// <summary>
            /// Gets the logical architecture of the library.
            /// </summary>
            public LogicalArchitecture Logical { get; }

            /// <summary>
            /// Gets the interface of the system analysis.
            /// </summary>
            public Interface SystemInterface { get; }

            /// <summary>
            /// Gets the interface of the package of interfaces of the logical architecture.
            /// </summary>
            public Interface LogicalInterface { get; }

            /// <summary>
            /// Gets the interface inside a component of the logical architecture.
            /// </summary>
            public Interface InnerInterface { get; }

            /// <summary>
            /// Gets the interface of the physical architecture.
            /// </summary>
            public Interface PhysicalInterface { get; }

            /// <summary>
            /// Gets the exchange item of the logical architecture.
            /// </summary>
            public ExchangeItem LogicalItem { get; }

            /// <summary>
            /// Gets the exchange item of the physical architecture.
            /// </summary>
            public ExchangeItem PhysicalItem { get; }
        }
    }
}
