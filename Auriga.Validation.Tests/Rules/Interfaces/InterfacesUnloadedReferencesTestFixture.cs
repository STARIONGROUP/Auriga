// ------------------------------------------------------------------------------------------------
// <copyright file="InterfacesUnloadedReferencesTestFixture.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Tests.Rules.Interfaces
{
    using System.Collections.Generic;
    using System.Linq;

    using Auriga.Core;
    using Auriga.Model.Capellamodeller;
    using Auriga.Model.Cs;
    using Auriga.Model.Ctx;
    using Auriga.Model.Fa;
    using Auriga.Model.Information;
    using Auriga.Model.Information.Communication;
    using Auriga.Model.Interaction;
    using Auriga.Model.La;
    using Auriga.Model.Modellingcore;
    using Auriga.Model.Oa;
    using Auriga.Model.Pa;

    using NUnit.Framework;

    /// <summary>
    /// Tests what the checks of the category <c>design/well-formedness/interfaces</c> do with a reference
    /// to an element of a file that is not loaded. Capella keeps an empty element for such a reference: it
    /// is not null, has no name, no content and no container, and is equal to no other element.
    /// </summary>
    [TestFixture]
    public class InterfacesUnloadedReferencesTestFixture
    {
        private SystemEngineering engineering = null!;

        private SystemAnalysis analysis = null!;

        private LogicalArchitecture logical = null!;

        private Interface systemInterface = null!;

        private Interface commands = null!;

        private Interface physicalInterface = null!;

        private SystemComponent system = null!;

        private LogicalComponent user = null!;

        private LogicalComponent implementor = null!;

        private PhysicalComponent node = null!;

        [SetUp]
        public void SetUp()
        {
            this.systemInterface = new Interface { Id = "systemInterface", Name = "System Interface" };
            this.commands = new Interface { Id = "commands", Name = "Commands" };
            this.physicalInterface = new Interface { Id = "physicalInterface", Name = "Bus" };
            this.system = new SystemComponent { Id = "system", Name = "System" };
            this.user = new LogicalComponent { Id = "user", Name = "User" };
            this.implementor = new LogicalComponent { Id = "implementor", Name = "Implementor" };
            this.node = new PhysicalComponent { Id = "node", Name = "Node" };

            var systemInterfaces = new InterfacePkg { Id = "systemInterfaces" };
            systemInterfaces.OwnedInterfaces.Add(this.systemInterface);

            var systemComponents = new SystemComponentPkg { Id = "systemComponents" };
            systemComponents.OwnedSystemComponents.Add(this.system);

            this.analysis = new SystemAnalysis { Id = "analysis", OwnedInterfacePkg = systemInterfaces, OwnedSystemComponentPkg = systemComponents };

            var logicalInterfaces = new InterfacePkg { Id = "logicalInterfaces" };
            logicalInterfaces.OwnedInterfaces.Add(this.commands);

            var logicalComponents = new LogicalComponentPkg { Id = "logicalComponents" };
            logicalComponents.OwnedLogicalComponents.Add(this.user);
            logicalComponents.OwnedLogicalComponents.Add(this.implementor);

            this.logical = new LogicalArchitecture { Id = "logical", OwnedInterfacePkg = logicalInterfaces, OwnedLogicalComponentPkg = logicalComponents };

            var physicalInterfaces = new InterfacePkg { Id = "physicalInterfaces" };
            physicalInterfaces.OwnedInterfaces.Add(this.physicalInterface);

            var physicalComponents = new PhysicalComponentPkg { Id = "physicalComponents" };
            physicalComponents.OwnedPhysicalComponents.Add(this.node);

            this.engineering = new SystemEngineering { Id = "engineering" };
            this.engineering.OwnedArchitectures.Add(this.analysis);
            this.engineering.OwnedArchitectures.Add(this.logical);
            this.engineering.OwnedArchitectures.Add(new PhysicalArchitecture { Id = "physical", OwnedInterfacePkg = physicalInterfaces, OwnedPhysicalComponentPkg = physicalComponents });

            var project = new Project { Id = "project", Name = "Model" };
            project.OwnedModelRoots.Add(this.engineering);
        }

        [Test]
        [Meets("DWF_I_05")]
        public void Verify_that_links_to_exchange_items_that_are_not_loaded_are_not_equivalent_for_DWF_I_05()
        {
            this.AddLink(this.user, CommunicationLinkKind.SEND, "first");
            this.AddLink(this.user, CommunicationLinkKind.SEND, "second");

            Assert.That(RuleRunner.Run("DWF_I_05", this.engineering), Is.Empty);
        }

        [Test]
        [Meets("DWF_I_07")]
        public void Verify_that_nothing_is_reported_for_DWF_I_07_after_an_interface_that_is_not_loaded()
        {
            // Capella fails on the interface that is not loaded, before it reads the interface of the lower level
            PointTo(Implement(this.user, null, "unloaded"), nameof(IInterfaceImplementation.ImplementedInterface), nameof(Interface));
            Use(this.user, this.physicalInterface, "lower");

            Assert.That(RuleRunner.Run("DWF_I_07", this.engineering), Is.Empty);
        }

        [Test]
        [Breaks("DWF_I_07")]
        public void Verify_that_an_interface_of_a_lower_level_before_one_that_is_not_loaded_breaks_DWF_I_07()
        {
            Use(this.user, this.physicalInterface, "lower");

            var port = AddPort(this.user, "port");
            AddTo(port, nameof(IComponentPort.RequiredInterfaces), nameof(Interface));

            Assert.That(RuleRunner.Run("DWF_I_07", this.engineering).Select(result => result.Element), Is.EqualTo(new[] { this.user }));
        }

        [Test]
        [Breaks("DWF_I_07")]
        public void Verify_that_the_order_of_the_file_decides_for_the_interfaces_of_a_port_in_DWF_I_07()
        {
            // the file has the interface of the lower level before the one that is not loaded
            var first = AddPort(this.user, "first");
            first.RequiredInterfaces.Add(this.physicalInterface);
            first.MultiValueReferencePropertyIdentifiers[nameof(IComponentPort.RequiredInterfaces)] = new List<string> { "#physicalInterface", "other.capella#interface" };
            first.ResolvedReferences.Add(new ResolvedReference(nameof(IComponentPort.RequiredInterfaces), "#physicalInterface", this.physicalInterface));

            // and here after it
            var second = AddPort(this.implementor, "second");
            second.RequiredInterfaces.Add(this.physicalInterface);
            second.MultiValueReferencePropertyIdentifiers[nameof(IComponentPort.RequiredInterfaces)] = new List<string> { "other.capella#interface", "#physicalInterface" };
            second.ResolvedReferences.Add(new ResolvedReference(nameof(IComponentPort.RequiredInterfaces), "#physicalInterface", this.physicalInterface));

            Assert.That(RuleRunner.Run("DWF_I_07", this.engineering).Select(result => result.Element), Is.EqualTo(new[] { this.user }));
        }

        [Test]
        [Breaks("DWF_I_08")]
        public void Verify_that_a_physical_port_with_an_interface_that_is_not_loaded_breaks_DWF_I_08()
        {
            var port = AddPort(this.node, "port");
            port.ProvidedInterfaces.Add(this.physicalInterface);
            AddTo(port, nameof(IComponentPort.RequiredInterfaces), nameof(Interface));

            var results = RuleRunner.Run("DWF_I_08", this.engineering, new ValidationSettings { TransitionInterfacesWithComponents = true });

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { port }));
                Assert.That(results[0].Message, Is.EqualTo("Component Port 'port' provides or requires an interface in a file that is not loaded, which is not defined in the architecture of the port."));
            });
        }

        [Test]
        [Breaks("DWF_I_09")]
        public void Verify_that_a_link_of_a_kind_to_an_exchange_item_that_is_not_loaded_breaks_DWF_I_09()
        {
            var send = this.AddLink(this.user, CommunicationLinkKind.SEND, "send");

            var results = RuleRunner.Run("DWF_I_09", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { send }));
                Assert.That(results[0].Message, Does.EndWith("should refer to an exchange item with the exchange mechanism EVENT, but its exchange item is in a file that is not loaded and has UNSET."));
                Assert.That(results[0].RelatedElements, Is.Empty);
            });
        }

        [Test]
        [Meets("DWF_I_09")]
        public void Verify_that_a_default_link_to_an_exchange_item_that_is_not_loaded_meets_DWF_I_09()
        {
            this.AddLink(this.user, CommunicationLinkKind.TRANSMIT, "transmit");

            // a reference to an identifier that its own file does not have is no exchange item at all
            var dangling = new CommunicationLink { Id = "dangling", Kind = CommunicationLinkKind.SEND };
            dangling.SingleValueReferencePropertyIdentifiers[nameof(ICommunicationLink.ExchangeItem)] = "#missing";
            this.user.OwnedCommunicationLinks.Add(dangling);

            Assert.That(RuleRunner.Run("DWF_I_09", this.engineering), Is.Empty);
        }

        [Test]
        [Meets("DWF_I_11")]
        public void Verify_that_an_allocation_of_an_exchange_item_that_is_not_loaded_meets_DWF_I_11()
        {
            AllocateUnloaded(this.commands, "allocation");

            Assert.That(RuleRunner.Run("DWF_I_11", this.engineering), Is.Empty);
        }

        [Test]
        [Breaks("DWF_I_12")]
        public void Verify_that_an_allocation_above_the_logical_level_of_an_exchange_item_that_is_not_loaded_breaks_DWF_I_12()
        {
            var allocation = AllocateUnloaded(this.systemInterface, "allocation");

            var results = RuleRunner.Run("DWF_I_12", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { allocation }));
                Assert.That(results[0].Message, Does.EndWith("allocates an exchange item in a file that is not loaded, which is not in the engineering level of the allocation or in a higher one."));
            });
        }

        [Test]
        [Meets("DWF_I_12")]
        public void Verify_that_logical_and_physical_allocations_of_an_exchange_item_that_is_not_loaded_meet_DWF_I_12()
        {
            AllocateUnloaded(this.commands, "logicalAllocation");
            AllocateUnloaded(this.physicalInterface, "physicalAllocation");

            Assert.That(RuleRunner.Run("DWF_I_12", this.engineering), Is.Empty);
        }

        [Test]
        [Meets("DWF_I_14")]
        public void Verify_that_links_to_exchange_items_that_are_not_loaded_do_not_match_for_DWF_I_14()
        {
            this.Connect();
            this.AddLink(this.user, CommunicationLinkKind.SEND, "send");
            this.AddLink(this.implementor, CommunicationLinkKind.RECEIVE, "receive");

            // a link without an exchange item does not match one of which the exchange item is not loaded either
            this.user.OwnedCommunicationLinks.Add(new CommunicationLink { Id = "call", Kind = CommunicationLinkKind.CALL });
            this.AddLink(this.implementor, CommunicationLinkKind.EXECUTE, "execute");

            Assert.That(RuleRunner.Run("DWF_I_14", this.engineering), Is.Empty);
        }

        [Test]
        [Breaks("DWF_I_15")]
        public void Verify_that_an_allocation_of_an_exchange_item_that_is_not_loaded_has_no_links_for_DWF_I_15()
        {
            this.Connect();
            var allocation = AllocateUnloaded(this.commands, "allocation");

            // neither links without an exchange item nor links to an exchange item that is not loaded lead to it
            this.user.OwnedCommunicationLinks.Add(new CommunicationLink { Id = "call", Kind = CommunicationLinkKind.CALL });
            this.implementor.OwnedCommunicationLinks.Add(new CommunicationLink { Id = "execute", Kind = CommunicationLinkKind.EXECUTE });
            this.AddLink(this.user, CommunicationLinkKind.SEND, "send");
            this.AddLink(this.implementor, CommunicationLinkKind.RECEIVE, "receive");

            var results = RuleRunner.Run("DWF_I_15", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { allocation }));
                Assert.That(results[0].Message, Is.EqualTo("Interface 'Commands' allocates an exchange item in a file that is not loaded, but there are no matching communication links to it from Logical Component 'User' to Logical Component 'Implementor'."));
            });
        }

        [Test]
        [Breaks("DWF_I_15")]
        public void Verify_that_links_to_exchange_items_that_are_not_loaded_do_not_lead_to_no_exchange_item_for_DWF_I_15()
        {
            this.Connect();
            var allocation = new ExchangeItemAllocation { Id = "allocation" };
            this.commands.OwnedExchangeItemAllocations.Add(allocation);
            this.AddLink(this.user, CommunicationLinkKind.SEND, "send");
            this.AddLink(this.implementor, CommunicationLinkKind.RECEIVE, "receive");

            Assert.That(RuleRunner.Run("DWF_I_15", this.engineering).Select(result => result.Element), Is.EqualTo(new[] { allocation }));
        }

        [Test]
        [Meets("DWF_I_20")]
        public void Verify_that_allocations_of_exchange_items_that_are_not_loaded_are_not_equivalent_for_DWF_I_20()
        {
            AllocateUnloaded(this.commands, "first");
            AllocateUnloaded(this.commands, "second");

            Assert.That(RuleRunner.Run("DWF_I_20", this.engineering), Is.Empty);
        }

        [Test]
        [Breaks("DWF_I_21")]
        public void Verify_that_a_protocol_for_an_exchange_item_that_is_not_loaded_breaks_DWF_I_21()
        {
            var allocation = AllocateUnloaded(this.commands, "allocation");
            allocation.SendProtocol = CommunicationLinkProtocol.SYNCHRONOUS;

            var results = RuleRunner.Run("DWF_I_21", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { allocation }));
                Assert.That(results[0].Message, Does.EndWith("of an exchange item with the exchange mechanism UNSET should have the send protocol UNSET."));
                Assert.That(results[0].RelatedElements, Is.Empty);
            });
        }

        [Test]
        [Meets("DWF_I_21")]
        public void Verify_that_no_protocol_for_an_exchange_item_that_is_not_loaded_meets_DWF_I_21()
        {
            AllocateUnloaded(this.commands, "allocation");

            Assert.That(RuleRunner.Run("DWF_I_21", this.engineering), Is.Empty);
        }

        [Test]
        [Breaks("DWF_I_22")]
        public void Verify_that_a_protocol_for_an_invoked_exchange_item_that_is_not_loaded_breaks_DWF_I_22()
        {
            var allocation = AllocateUnloaded(this.commands, "allocation");
            allocation.ReceiveProtocol = CommunicationLinkProtocol.READ;
            this.AddScenario(allocation);

            var results = RuleRunner.Run("DWF_I_22", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { allocation }));
                Assert.That(results[0].Message, Does.Contain("of an exchange item with the exchange mechanism UNSET should have the receive protocol UNSET, since"));
            });
        }

        [Test]
        [Breaks("DWF_I_13")]
        public void Verify_that_links_to_elements_that_are_not_loaded_break_DWF_I_13()
        {
            var implementation = PointTo(Implement(this.user, null, "unloaded"), nameof(IInterfaceImplementation.ImplementedInterface), nameof(Interface));
            var use = PointTo(Use(this.system, null, "unloaded"), nameof(IInterfaceUse.UsedInterface), nameof(Interface));
            var link = this.AddLink(this.node, CommunicationLinkKind.SEND, "send");

            var port = AddPort(this.implementor, "port");
            port.ProvidedInterfaces.Add(this.commands);
            AddTo(port, nameof(IComponentPort.ProvidedInterfaces), nameof(Interface));
            AddTo(port, nameof(IComponentPort.RequiredInterfaces), nameof(Interface));

            var results = RuleRunner.Run("DWF_I_13", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EquivalentTo(new object[] { implementation, use, link, port, port }));
                Assert.That(
                    results.First(result => result.Element == implementation).Message,
                    Is.EqualTo("Logical Component 'User' is linked through Interface Implementation without a name to an element in a file that is not loaded, which is defined in a place this component cannot reach."));
                Assert.That(results.First(result => result.Element == implementation).RelatedElements, Is.EqualTo(new[] { this.user }));
            });
        }

        [Test]
        [Meets("DWF_I_13")]
        public void Verify_that_nothing_is_reported_for_elements_that_are_not_loaded_where_Capella_has_no_answer()
        {
            // there is no answer for an entity
            var entity = new Entity { Id = "entity" };
            var entities = new EntityPkg { Id = "entities" };
            entities.OwnedEntities.Add(entity);
            this.engineering.OwnedArchitectures.Add(new OperationalAnalysis { Id = "operational", OwnedEntityPkg = entities });
            PointTo(Use(entity, null, "entity"), nameof(IInterfaceUse.UsedInterface), nameof(Interface));

            // and without a system analysis there is none for a port of the physical level
            this.engineering.OwnedArchitectures.Remove(this.analysis);
            AddTo(AddPort(this.node, "port"), nameof(IComponentPort.ProvidedInterfaces), nameof(Interface));

            Assert.That(RuleRunner.Run("DWF_I_13", this.engineering), Is.Empty);
        }

        [Test]
        [Breaks("DWF_I_13")]
        public void Verify_that_a_realized_component_that_is_not_loaded_keeps_the_level_before_out_of_reach_for_DWF_I_13()
        {
            // without a realized component every interface of the level before is within reach
            var use = Use(this.node, this.commands, "previous");

            Assert.That(RuleRunner.Run("DWF_I_13", this.engineering), Is.Empty);

            // a realized component that is not loaded is a realized component without interfaces
            var realization = new ComponentRealization { Id = "realization", SourceElement = this.node };
            PointTo(realization, nameof(IAbstractTrace.TargetElement), nameof(LogicalComponent));
            this.node.OwnedComponentRealizations.Add(realization);

            Assert.That(RuleRunner.Run("DWF_I_13", this.engineering).Select(result => result.Element), Is.EqualTo(new[] { use }));
        }

        /// <summary>
        /// Makes a single reference lead to an element of a file that is not loaded. The property itself
        /// stays empty.
        /// </summary>
        /// <typeparam name="T">the type of the element that has the reference</typeparam>
        /// <param name="owner">the element that has the reference</param>
        /// <param name="propertyName">the name of the reference property</param>
        /// <param name="typeName">the name of the class the file gives for the target</param>
        /// <returns>the element that has the reference</returns>
        private static T PointTo<T>(T owner, string propertyName, string typeName)
            where T : IAurigaElement
        {
            var identifier = "other.capellafragment#" + propertyName;

            owner.SingleValueReferencePropertyIdentifiers[propertyName] = identifier;
            owner.ReferenceTypes[identifier] = new ReferenceType("cs", "http://www.polarsys.org/capella/core/cs/7.0.0", typeName);

            return owner;
        }

        /// <summary>
        /// Adds a reference to an element of a file that is not loaded to a list of references.
        /// </summary>
        /// <param name="owner">the element that has the references</param>
        /// <param name="propertyName">the name of the reference property</param>
        /// <param name="typeName">the name of the class the file gives for the target</param>
        private static void AddTo(ComponentPort owner, string propertyName, string typeName)
        {
            var identifier = "other.capellafragment#" + propertyName;

            owner.MultiValueReferencePropertyIdentifiers[propertyName] = new List<string> { identifier };
            owner.ReferenceTypes[identifier] = new ReferenceType("cs", "http://www.polarsys.org/capella/core/cs/7.0.0", typeName);
        }

        /// <summary>
        /// Makes a component implement an interface.
        /// </summary>
        /// <param name="component">the component</param>
        /// <param name="implemented">the interface, or <c>null</c></param>
        /// <param name="id">the identifier of the implementation, without its prefix</param>
        /// <returns>the implementation</returns>
        private static InterfaceImplementation Implement(LogicalComponent component, Interface? implemented, string id)
        {
            var implementation = new InterfaceImplementation { Id = "implementation-" + id, ImplementedInterface = implemented! };
            component.OwnedInterfaceImplementations.Add(implementation);

            return implementation;
        }

        /// <summary>
        /// Makes a component use an interface.
        /// </summary>
        /// <param name="component">the component</param>
        /// <param name="used">the interface, or <c>null</c></param>
        /// <param name="id">the identifier of the use, without its prefix</param>
        /// <returns>the use</returns>
        private static InterfaceUse Use(IComponent component, Interface? used, string id)
        {
            var use = new InterfaceUse { Id = "use-" + id, UsedInterface = used! };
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
        /// Adds to an interface an allocation of an exchange item of a file that is not loaded.
        /// </summary>
        /// <param name="allocator">the interface</param>
        /// <param name="id">the identifier of the allocation</param>
        /// <returns>the allocation</returns>
        private static ExchangeItemAllocation AllocateUnloaded(Interface allocator, string id)
        {
            var allocation = new ExchangeItemAllocation { Id = id };
            allocator.OwnedExchangeItemAllocations.Add(allocation);

            return PointTo(allocation, nameof(IExchangeItemAllocation.AllocatedItem), nameof(ExchangeItem));
        }

        /// <summary>
        /// Adds to a component a communication link to an exchange item of a file that is not loaded.
        /// </summary>
        /// <param name="component">the component</param>
        /// <param name="kind">the kind of the link</param>
        /// <param name="id">the identifier of the link</param>
        /// <returns>the link</returns>
        private CommunicationLink AddLink(IComponent component, CommunicationLinkKind kind, string id)
        {
            var link = new CommunicationLink { Id = id, Kind = kind };
            component.OwnedCommunicationLinks.Add(link);

            return PointTo(link, nameof(ICommunicationLink.ExchangeItem), nameof(ExchangeItem));
        }

        /// <summary>
        /// Makes the interface <c>Commands</c> a technical interface from the user to the implementor.
        /// </summary>
        private void Connect()
        {
            this.commands.Structural = false;
            Use(this.user, this.commands, "commands");
            Implement(this.implementor, this.commands, "commands");
        }

        /// <summary>
        /// Adds a scenario with an asynchronous message that invokes an exchange item allocation.
        /// </summary>
        /// <param name="invoked">the exchange item allocation</param>
        private void AddScenario(ExchangeItemAllocation invoked)
        {
            var scenario = new Scenario { Id = "scenario", Name = "Scenario" };

            var receipt = new EventReceiptOperation { Id = "receipt", Operation = invoked };
            scenario.OwnedEvents.Add(receipt);

            var receivingEnd = new MessageEnd { Id = "receivingEnd", Event = receipt };
            scenario.OwnedInteractionFragments.Add(receivingEnd);
            scenario.OwnedMessages.Add(new SequenceMessage { Id = "call", Name = "call", Kind = MessageKind.ASYNCHRONOUS_CALL, ReceivingEnd = receivingEnd });

            var capability = new CapabilityRealization { Id = "capability", Name = "Capability" };
            capability.OwnedScenarios.Add(scenario);

            var capabilities = new CapabilityRealizationPkg { Id = "capabilities" };
            capabilities.OwnedCapabilityRealizations.Add(capability);
            this.logical.OwnedAbstractCapabilityPkg = capabilities;
        }
    }
}
