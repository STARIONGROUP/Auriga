// ------------------------------------------------------------------------------------------------
// <copyright file="InterfacesRulesTestFixture.cs" company="Starion Group S.A.">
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
    using Auriga.Model.Epbs;
    using Auriga.Model.Fa;
    using Auriga.Model.Information;
    using Auriga.Model.Information.Communication;
    using Auriga.Model.Interaction;
    using Auriga.Model.La;
    using Auriga.Model.Pa;

    using NUnit.Framework;

    /// <summary>
    /// Tests the checks of the category <c>design/well-formedness/interfaces</c>, except the one on the
    /// place of linked interfaces. Each rule has a test with a model that breaks it, and one with a model
    /// the rule applies to and that meets it.
    /// </summary>
    [TestFixture]
    public class InterfacesRulesTestFixture
    {
        private SystemEngineering engineering = null!;

        private LogicalArchitecture logical = null!;

        private PhysicalArchitecture physical = null!;

        private EPBSArchitecture epbs = null!;

        private Interface commands = null!;

        private Interface physicalInterface = null!;

        private ExchangeItem item = null!;

        private ExchangeItem physicalItem = null!;

        private LogicalComponent user = null!;

        private LogicalComponent implementor = null!;

        private PhysicalComponent node = null!;

        [SetUp]
        public void SetUp()
        {
            this.commands = new Interface { Id = "commands", Name = "Commands" };
            this.physicalInterface = new Interface { Id = "physicalInterface", Name = "Bus" };
            this.item = new ExchangeItem { Id = "item", Name = "Telemetry" };
            this.physicalItem = new ExchangeItem { Id = "physicalItem", Name = "Frame" };
            this.user = new LogicalComponent { Id = "user", Name = "User" };
            this.implementor = new LogicalComponent { Id = "implementor", Name = "Implementor" };
            this.node = new PhysicalComponent { Id = "node", Name = "Node" };

            var logicalInterfaces = new InterfacePkg { Id = "logicalInterfaces", Name = "Interfaces" };
            logicalInterfaces.OwnedInterfaces.Add(this.commands);
            logicalInterfaces.OwnedExchangeItems.Add(this.item);

            var logicalComponents = new LogicalComponentPkg { Id = "logicalComponents" };
            logicalComponents.OwnedLogicalComponents.Add(this.user);
            logicalComponents.OwnedLogicalComponents.Add(this.implementor);

            this.logical = new LogicalArchitecture { Id = "logical", Name = "Logical Architecture", OwnedInterfacePkg = logicalInterfaces, OwnedLogicalComponentPkg = logicalComponents };

            var physicalInterfaces = new InterfacePkg { Id = "physicalInterfaces", Name = "Interfaces" };
            physicalInterfaces.OwnedInterfaces.Add(this.physicalInterface);
            physicalInterfaces.OwnedExchangeItems.Add(this.physicalItem);

            var physicalComponents = new PhysicalComponentPkg { Id = "physicalComponents" };
            physicalComponents.OwnedPhysicalComponents.Add(this.node);

            this.physical = new PhysicalArchitecture { Id = "physical", Name = "Physical Architecture", OwnedInterfacePkg = physicalInterfaces, OwnedPhysicalComponentPkg = physicalComponents };

            this.epbs = new EPBSArchitecture { Id = "epbs", Name = "EPBS" };

            this.engineering = new SystemEngineering { Id = "engineering", Name = "Engineering" };
            this.engineering.OwnedArchitectures.Add(this.logical);
            this.engineering.OwnedArchitectures.Add(this.physical);
            this.engineering.OwnedArchitectures.Add(this.epbs);
        }

        [Test]
        [Breaks("DWF_I_01")]
        public void Verify_that_an_element_of_the_wrong_kind_breaks_DWF_I_01()
        {
            this.item.ExchangeMechanism = ExchangeMechanism.OPERATION;
            this.item.OwnedElements.Add(new ExchangeItemElement { Id = "typed", Name = "value", Kind = ElementKind.TYPE });

            this.physicalItem.ExchangeMechanism = ExchangeMechanism.FLOW;
            this.physicalItem.OwnedElements.Add(new ExchangeItemElement { Id = "member", Name = "payload", Kind = ElementKind.MEMBER });

            var results = RuleRunner.Run("DWF_I_01", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.item, this.physicalItem }));
                Assert.That(results[0].Message, Is.EqualTo("Exchange Item 'Telemetry' has the exchange mechanism OPERATION and can only have elements of the kind MEMBER, which Exchange Item Element 'value' is not."));
                Assert.That(results[0].Severity, Is.EqualTo(Severity.Error));
            });
        }

        [Test]
        [Meets("DWF_I_01")]
        public void Verify_that_elements_of_the_kind_of_the_mechanism_meet_DWF_I_01()
        {
            this.item.ExchangeMechanism = ExchangeMechanism.OPERATION;
            this.item.OwnedElements.Add(new ExchangeItemElement { Id = "member", Kind = ElementKind.MEMBER });

            this.physicalItem.ExchangeMechanism = ExchangeMechanism.EVENT;
            this.physicalItem.OwnedElements.Add(new ExchangeItemElement { Id = "typed", Kind = ElementKind.TYPE });
            this.physicalItem.OwnedElements.Add(new ExchangeItemElement { Id = "default" });

            Assert.That(RuleRunner.Run("DWF_I_01", this.engineering), Is.Empty);
        }

        [Test]
        [Breaks("DWF_I_04")]
        public void Verify_that_an_interface_of_a_lower_level_than_its_component_breaks_DWF_I_04()
        {
            this.user.OwnedInterfaceUses.Add(new InterfaceUse { Id = "use", UsedInterface = this.physicalInterface });
            this.implementor.OwnedInterfaceImplementations.Add(new InterfaceImplementation { Id = "implementation", ImplementedInterface = this.physicalInterface });

            var results = RuleRunner.Run("DWF_I_04", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.physicalInterface }));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new[] { this.user }));
                Assert.That(results[0].Message, Is.EqualTo("Logical Component 'User' uses or implements Interface 'Bus', which is defined in the lower level Physical Architecture 'Physical Architecture'."));
            });
        }

        [Test]
        [Meets("DWF_I_04")]
        public void Verify_that_an_interface_of_the_level_of_its_components_or_above_meets_DWF_I_04()
        {
            this.user.OwnedInterfaceUses.Add(new InterfaceUse { Id = "use", UsedInterface = this.commands });
            this.node.OwnedInterfaceImplementations.Add(new InterfaceImplementation { Id = "implementation", ImplementedInterface = this.commands });

            Assert.That(RuleRunner.Run("DWF_I_04", this.engineering), Is.Empty);
        }

        [Test]
        [Breaks("DWF_I_05")]
        public void Verify_that_two_links_of_the_same_kind_and_protocol_to_one_item_break_DWF_I_05()
        {
            this.AddLink(this.user, CommunicationLinkKind.SEND, this.item, "first");
            this.AddLink(this.user, CommunicationLinkKind.SEND, this.item, "second");
            this.AddLink(this.user, CommunicationLinkKind.RECEIVE, this.item, "third");

            var results = RuleRunner.Run("DWF_I_05", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.user }));
                Assert.That(results[0].Message, Is.EqualTo("Logical Component 'User' has 2 equivalent communication links (kind SEND, protocol UNSET) to Exchange Item 'Telemetry'."));
            });
        }

        [Test]
        [Meets("DWF_I_05")]
        public void Verify_that_links_that_differ_in_kind_protocol_or_item_meet_DWF_I_05()
        {
            this.AddLink(this.user, CommunicationLinkKind.SEND, this.item, "first");
            this.AddLink(this.user, CommunicationLinkKind.SEND, this.item, "second").Protocol = CommunicationLinkProtocol.BROADCAST;
            this.AddLink(this.user, CommunicationLinkKind.RECEIVE, this.item, "third");
            this.AddLink(this.user, CommunicationLinkKind.SEND, this.physicalItem, "fourth");

            Assert.That(RuleRunner.Run("DWF_I_05", this.engineering), Is.Empty);
        }

        [Test]
        [Breaks("DWF_I_06")]
        public void Verify_that_an_interface_package_in_the_EPBS_breaks_DWF_I_06()
        {
            var package = new InterfacePkg { Id = "epbsInterfaces", Name = "Interfaces" };
            this.epbs.OwnedInterfacePkg = package;

            var results = RuleRunner.Run("DWF_I_06", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { package }));
                Assert.That(results[0].Message, Is.EqualTo("Interface Pkg 'Interfaces' is in the EPBS architecture, which cannot hold interfaces."));
            });
        }

        [Test]
        [Meets("DWF_I_06")]
        public void Verify_that_interface_packages_outside_the_EPBS_meet_DWF_I_06()
        {
            Assert.That(RuleRunner.Run("DWF_I_06", this.engineering), Is.Empty);
        }

        [Test]
        [Breaks("DWF_I_07")]
        public void Verify_that_a_component_with_an_interface_of_a_lower_level_breaks_DWF_I_07()
        {
            this.user.OwnedInterfaceUses.Add(new InterfaceUse { Id = "use", UsedInterface = this.physicalInterface });
            this.AddPort(this.implementor, "port").ProvidedInterfaces.Add(this.physicalInterface);

            var results = RuleRunner.Run("DWF_I_07", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.user, this.implementor }));
                Assert.That(results[0].Message, Is.EqualTo("Logical Component 'User' uses or implements Interface 'Bus', which is defined in the lower level Physical Architecture 'Physical Architecture'."));
            });
        }

        [Test]
        [Meets("DWF_I_07")]
        public void Verify_that_a_component_with_interfaces_of_its_level_or_above_meets_DWF_I_07()
        {
            this.user.OwnedInterfaceUses.Add(new InterfaceUse { Id = "use", UsedInterface = this.commands });
            this.node.OwnedInterfaceImplementations.Add(new InterfaceImplementation { Id = "implementation", ImplementedInterface = this.commands });
            this.AddPort(this.node, "port").RequiredInterfaces.Add(this.physicalInterface);

            Assert.That(RuleRunner.Run("DWF_I_07", this.engineering), Is.Empty);
        }

        [Test]
        [Breaks("DWF_I_08")]
        public void Verify_that_a_physical_port_with_an_interface_of_another_level_breaks_DWF_I_08()
        {
            var port = this.AddPort(this.node, "port");
            port.RequiredInterfaces.Add(this.commands);

            var results = RuleRunner.Run("DWF_I_08", this.engineering, new ValidationSettings { TransitionInterfacesWithComponents = true });

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { port }));
                Assert.That(results[0].Message, Is.EqualTo("Component Port 'port' provides or requires Interface 'Commands', which is not defined in the architecture of the port."));
                Assert.That(results[0].Severity, Is.EqualTo(Severity.Warning));
            });
        }

        [Test]
        [Meets("DWF_I_08")]
        public void Verify_that_DWF_I_08_is_met_without_the_setting_and_by_interfaces_of_the_physical_level()
        {
            this.AddPort(this.node, "foreign").RequiredInterfaces.Add(this.commands);

            Assert.That(RuleRunner.Run("DWF_I_08", this.engineering), Is.Empty);

            this.node.OwnedFeatures.Clear();
            this.AddPort(this.node, "own").ProvidedInterfaces.Add(this.physicalInterface);
            this.AddPort(this.user, "logical").ProvidedInterfaces.Add(this.physicalInterface);

            Assert.That(RuleRunner.Run("DWF_I_08", this.engineering, new ValidationSettings { TransitionInterfacesWithComponents = true }), Is.Empty);
        }

        [Test]
        [Breaks("DWF_I_09")]
        public void Verify_that_a_link_to_an_item_of_another_mechanism_breaks_DWF_I_09()
        {
            this.item.ExchangeMechanism = ExchangeMechanism.FLOW;
            var link = this.AddLink(this.user, CommunicationLinkKind.SEND, this.item, "link");
            var unset = this.AddLink(this.user, CommunicationLinkKind.UNSET, this.item, "unset");

            var results = RuleRunner.Run("DWF_I_09", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { link, unset }));
                Assert.That(results[0].Message, Is.EqualTo("Communication Link without a name of the kind SEND should refer to an exchange item with the exchange mechanism EVENT, but Exchange Item 'Telemetry' has FLOW."));
            });
        }

        [Test]
        [Meets("DWF_I_09")]
        public void Verify_that_links_of_the_kind_of_their_item_and_default_links_meet_DWF_I_09()
        {
            this.item.ExchangeMechanism = ExchangeMechanism.SHARED_DATA;
            this.AddLink(this.user, CommunicationLinkKind.WRITE, this.item, "write");
            this.AddLink(this.user, CommunicationLinkKind.ACCESS, this.item, "access");
            this.AddLink(this.user, CommunicationLinkKind.TRANSMIT, this.item, "transmit");
            this.AddLink(this.user, CommunicationLinkKind.ACQUIRE, this.item, "acquire");
            this.AddLink(this.user, CommunicationLinkKind.SEND, null, "empty");

            Assert.That(RuleRunner.Run("DWF_I_09", this.engineering), Is.Empty);
        }

        [Test]
        [Breaks("DWF_I_10")]
        public void Verify_that_a_protocol_of_another_kind_of_link_breaks_DWF_I_10()
        {
            var link = this.AddLink(this.user, CommunicationLinkKind.PRODUCE, this.item, "link");
            link.Protocol = CommunicationLinkProtocol.SYNCHRONOUS;

            var results = RuleRunner.Run("DWF_I_10", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { link }));
                Assert.That(results[0].Message, Is.EqualTo("Communication Link without a name of the kind PRODUCE has the protocol SYNCHRONOUS; it should have UNSET."));
            });
        }

        [Test]
        [Meets("DWF_I_10")]
        public void Verify_that_protocols_of_the_kind_of_the_link_meet_DWF_I_10()
        {
            this.AddLink(this.user, CommunicationLinkKind.CALL, this.item, "call").Protocol = CommunicationLinkProtocol.SYNCHRONOUS;
            this.AddLink(this.user, CommunicationLinkKind.SEND, this.item, "send").Protocol = CommunicationLinkProtocol.MULTICAST;
            this.AddLink(this.user, CommunicationLinkKind.ACCESS, this.item, "access").Protocol = CommunicationLinkProtocol.READ;
            this.AddLink(this.user, CommunicationLinkKind.PRODUCE, this.item, "produce");

            Assert.That(RuleRunner.Run("DWF_I_10", this.engineering), Is.Empty);
        }

        [Test]
        [Breaks("DWF_I_11")]
        public void Verify_that_an_allocation_without_an_item_breaks_DWF_I_11()
        {
            var allocation = this.Allocate(this.commands, null, "allocation");

            var results = RuleRunner.Run("DWF_I_11", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { allocation }));
                Assert.That(results[0].Message, Is.EqualTo("Exchange Item Allocation without a name allocates no exchange item."));
            });
        }

        [Test]
        [Meets("DWF_I_11")]
        public void Verify_that_an_allocation_with_an_item_meets_DWF_I_11()
        {
            this.Allocate(this.commands, this.item, "allocation");

            Assert.That(RuleRunner.Run("DWF_I_11", this.engineering), Is.Empty);
        }

        [Test]
        [Breaks("DWF_I_12")]
        public void Verify_that_an_allocation_of_an_item_of_a_lower_level_breaks_DWF_I_12()
        {
            var allocation = this.Allocate(this.commands, this.physicalItem, "allocation");

            var results = RuleRunner.Run("DWF_I_12", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { allocation }));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new[] { this.physicalItem }));
            });
        }

        [Test]
        [Meets("DWF_I_12")]
        public void Verify_that_allocations_of_items_of_the_level_or_above_meet_DWF_I_12()
        {
            this.Allocate(this.commands, this.item, "same");
            this.Allocate(this.physicalInterface, this.item, "above");
            this.Allocate(this.physicalInterface, this.physicalItem, "physical");

            Assert.That(RuleRunner.Run("DWF_I_12", this.engineering), Is.Empty);
        }

        [Test]
        [Breaks("DWF_I_14")]
        public void Verify_that_a_technical_interface_that_misses_a_linked_item_breaks_DWF_I_14()
        {
            this.Connect(this.commands);
            this.commands.Structural = false;
            this.AddLink(this.user, CommunicationLinkKind.SEND, this.item, "send");
            this.AddLink(this.implementor, CommunicationLinkKind.RECEIVE, this.item, "receive");

            var results = RuleRunner.Run("DWF_I_14", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.commands }));
                Assert.That(results[0].Message, Is.EqualTo("Interface 'Commands' does not stand for all communication links from Logical Component 'User' to Logical Component 'Implementor': it should allocate Exchange Item 'Telemetry'."));
            });
        }

        [Test]
        [Meets("DWF_I_14")]
        public void Verify_that_DWF_I_14_is_met_by_an_interface_that_allocates_the_linked_items_and_by_unmatched_links()
        {
            this.Connect(this.commands);
            this.commands.Structural = false;
            this.Allocate(this.commands, this.item, "allocation");
            this.AddLink(this.user, CommunicationLinkKind.SEND, this.item, "send");
            this.AddLink(this.implementor, CommunicationLinkKind.RECEIVE, this.item, "receive");
            this.AddLink(this.user, CommunicationLinkKind.CALL, this.physicalItem, "call");
            this.AddLink(this.implementor, CommunicationLinkKind.CONSUME, this.physicalItem, "consume");

            Assert.That(RuleRunner.Run("DWF_I_14", this.engineering), Is.Empty);

            this.commands.OwnedExchangeItemAllocations.Clear();
            this.commands.Structural = true;

            Assert.That(RuleRunner.Run("DWF_I_14", this.engineering), Is.Empty);
        }

        [Test]
        [Breaks("DWF_I_15")]
        public void Verify_that_an_allocation_of_a_technical_interface_without_links_breaks_DWF_I_15()
        {
            this.Connect(this.commands);
            this.commands.Structural = false;
            var allocation = this.Allocate(this.commands, this.item, "allocation");
            this.AddLink(this.user, CommunicationLinkKind.SEND, this.item, "send");
            this.AddLink(this.implementor, CommunicationLinkKind.EXECUTE, this.item, "execute");

            var results = RuleRunner.Run("DWF_I_15", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { allocation }));
                Assert.That(results[0].Message, Is.EqualTo("Interface 'Commands' allocates Exchange Item 'Telemetry', but there are no matching communication links to it from Logical Component 'User' to Logical Component 'Implementor'."));
            });
        }

        [Test]
        [Meets("DWF_I_15")]
        public void Verify_that_DWF_I_15_is_met_with_matching_links_and_by_a_structural_or_unconnected_interface()
        {
            this.Connect(this.commands);
            this.commands.Structural = false;
            this.Allocate(this.commands, this.item, "allocation");
            this.AddLink(this.user, CommunicationLinkKind.WRITE, this.item, "write");
            this.AddLink(this.implementor, CommunicationLinkKind.ACCESS, this.item, "access");

            this.Allocate(this.physicalInterface, this.physicalItem, "structural");
            this.physicalInterface.Structural = false;

            Assert.That(RuleRunner.Run("DWF_I_15", this.engineering), Is.Empty);

            this.user.OwnedCommunicationLinks.Clear();
            this.commands.Structural = true;

            Assert.That(RuleRunner.Run("DWF_I_15", this.engineering), Is.Empty);
        }

        [Test]
        [Breaks("DWF_I_16")]
        public void Verify_that_a_technical_interface_that_is_provided_or_required_breaks_DWF_I_16()
        {
            this.commands.Structural = false;
            this.AddPort(this.user, "out").RequiredInterfaces.Add(this.commands);
            this.AddPort(this.implementor, "in").ProvidedInterfaces.Add(this.commands);

            var results = RuleRunner.Run("DWF_I_16", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.commands }));
                Assert.That(results[0].Message, Is.EqualTo("Interface 'Commands' is a technical interface and cannot be provided or required by a component: it is provided by Logical Component 'Implementor' and required by Logical Component 'User'."));
            });
        }

        [Test]
        [Meets("DWF_I_16")]
        public void Verify_that_a_structural_interface_and_an_unprovided_technical_interface_meet_DWF_I_16()
        {
            this.AddPort(this.user, "out").RequiredInterfaces.Add(this.commands);
            this.physicalInterface.Structural = false;

            Assert.That(RuleRunner.Run("DWF_I_16", this.engineering), Is.Empty);
        }

        [Test]
        [Breaks("DWF_I_17")]
        public void Verify_that_two_technical_interfaces_between_the_same_components_break_DWF_I_17()
        {
            var second = this.AddLogicalInterface("second", "Status");
            this.commands.Structural = false;
            second.Structural = false;
            this.Connect(this.commands);
            this.Connect(second);

            var results = RuleRunner.Run("DWF_I_17", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.commands, second }));
                Assert.That(results[0].Message, Is.EqualTo("There is more than one technical interface from Logical Component 'User' to Logical Component 'Implementor': Interface 'Status', Interface 'Commands'."));
            });
        }

        [Test]
        [Meets("DWF_I_17")]
        public void Verify_that_one_technical_interface_between_two_components_meets_DWF_I_17()
        {
            var second = this.AddLogicalInterface("second", "Status");
            this.commands.Structural = false;
            this.Connect(this.commands);
            this.Connect(second);

            Assert.That(RuleRunner.Run("DWF_I_17", this.engineering), Is.Empty);
        }

        [Test]
        [Breaks("DWF_I_18")]
        public void Verify_that_a_technical_interface_with_two_users_breaks_DWF_I_18()
        {
            this.commands.Structural = false;
            this.user.OwnedInterfaceUses.Add(new InterfaceUse { Id = "use1", UsedInterface = this.commands });
            this.implementor.OwnedInterfaceUses.Add(new InterfaceUse { Id = "use2", UsedInterface = this.commands });

            var results = RuleRunner.Run("DWF_I_18", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.commands }));
                Assert.That(results[0].Message, Is.EqualTo("Interface 'Commands' is a technical interface and is used by more than one component: Logical Component 'User', Logical Component 'Implementor'."));
            });
        }

        [Test]
        [Meets("DWF_I_18")]
        public void Verify_that_a_technical_interface_with_one_user_and_a_structural_one_with_two_meet_DWF_I_18()
        {
            this.commands.Structural = false;
            this.user.OwnedInterfaceUses.Add(new InterfaceUse { Id = "use1", UsedInterface = this.commands });
            this.user.OwnedInterfaceUses.Add(new InterfaceUse { Id = "use2", UsedInterface = this.physicalInterface });
            this.node.OwnedInterfaceUses.Add(new InterfaceUse { Id = "use3", UsedInterface = this.physicalInterface });

            Assert.That(RuleRunner.Run("DWF_I_18", this.engineering), Is.Empty);
        }

        [Test]
        [Breaks("DWF_I_19")]
        public void Verify_that_a_technical_interface_with_two_implementors_breaks_DWF_I_19()
        {
            this.commands.Structural = false;
            this.user.OwnedInterfaceImplementations.Add(new InterfaceImplementation { Id = "implementation1", ImplementedInterface = this.commands });
            this.implementor.OwnedInterfaceImplementations.Add(new InterfaceImplementation { Id = "implementation2", ImplementedInterface = this.commands });

            var results = RuleRunner.Run("DWF_I_19", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.commands }));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new[] { this.user, this.implementor }));
            });
        }

        [Test]
        [Meets("DWF_I_19")]
        public void Verify_that_a_technical_interface_with_one_implementor_and_a_structural_one_with_two_meet_DWF_I_19()
        {
            this.commands.Structural = false;
            this.user.OwnedInterfaceImplementations.Add(new InterfaceImplementation { Id = "implementation1", ImplementedInterface = this.commands });
            this.user.OwnedInterfaceImplementations.Add(new InterfaceImplementation { Id = "implementation2", ImplementedInterface = this.physicalInterface });
            this.node.OwnedInterfaceImplementations.Add(new InterfaceImplementation { Id = "implementation3", ImplementedInterface = this.physicalInterface });

            Assert.That(RuleRunner.Run("DWF_I_19", this.engineering), Is.Empty);
        }

        [Test]
        [Breaks("DWF_I_20")]
        public void Verify_that_two_allocations_of_one_item_with_the_same_protocols_break_DWF_I_20()
        {
            this.Allocate(this.commands, this.item, "first");
            this.Allocate(this.commands, this.item, "second");

            var results = RuleRunner.Run("DWF_I_20", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.commands }));
                Assert.That(results[0].Message, Is.EqualTo("Interface 'Commands' has 2 equivalent exchange item allocations (send protocol UNSET, receive protocol UNSET) of Exchange Item 'Telemetry'."));
            });
        }

        [Test]
        [Meets("DWF_I_20")]
        public void Verify_that_allocations_that_differ_in_item_or_protocol_meet_DWF_I_20()
        {
            this.Allocate(this.commands, this.item, "first");
            this.Allocate(this.commands, this.item, "second").SendProtocol = CommunicationLinkProtocol.BROADCAST;
            this.Allocate(this.commands, this.item, "third").ReceiveProtocol = CommunicationLinkProtocol.READ;
            this.Allocate(this.commands, this.physicalItem, "fourth");

            Assert.That(RuleRunner.Run("DWF_I_20", this.engineering), Is.Empty);
        }

        [Test]
        [Breaks("DWF_I_21")]
        public void Verify_that_protocols_of_another_mechanism_break_DWF_I_21()
        {
            this.item.ExchangeMechanism = ExchangeMechanism.FLOW;
            var allocation = this.Allocate(this.commands, this.item, "allocation");
            allocation.SendProtocol = CommunicationLinkProtocol.SYNCHRONOUS;
            allocation.ReceiveProtocol = CommunicationLinkProtocol.READ;

            var results = RuleRunner.Run("DWF_I_21", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { allocation, allocation }));
                Assert.That(results[0].Message, Is.EqualTo("Exchange Item Allocation without a name of an exchange item with the exchange mechanism FLOW should have the send protocol UNSET."));
                Assert.That(results[1].Message, Is.EqualTo("Exchange Item Allocation without a name of an exchange item with the exchange mechanism FLOW should have the receive protocol UNSET."));
            });
        }

        [Test]
        [Meets("DWF_I_21")]
        public void Verify_that_protocols_of_the_mechanism_of_the_item_meet_DWF_I_21()
        {
            this.item.ExchangeMechanism = ExchangeMechanism.EVENT;
            this.Allocate(this.commands, this.item, "event").SendProtocol = CommunicationLinkProtocol.BROADCAST;

            this.physicalItem.ExchangeMechanism = ExchangeMechanism.SHARED_DATA;
            this.Allocate(this.commands, this.physicalItem, "data").ReceiveProtocol = CommunicationLinkProtocol.ACCEPT;
            this.Allocate(this.commands, null, "empty").SendProtocol = CommunicationLinkProtocol.READ;

            Assert.That(RuleRunner.Run("DWF_I_21", this.engineering), Is.Empty);
        }

        [Test]
        [Breaks("DWF_I_22")]
        public void Verify_that_a_protocol_that_does_not_fit_an_invoking_message_breaks_DWF_I_22()
        {
            this.item.ExchangeMechanism = ExchangeMechanism.OPERATION;
            var allocation = this.Allocate(this.commands, this.item, "allocation");
            allocation.SendProtocol = CommunicationLinkProtocol.ASYNCHRONOUS;
            this.AddScenario(allocation, MessageKind.SYNCHRONOUS_CALL, true);

            var results = RuleRunner.Run("DWF_I_22", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { allocation }));
                Assert.That(results[0].Message, Is.EqualTo("Exchange Item Allocation without a name of an exchange item with the exchange mechanism OPERATION should have the send protocol SYNCHRONOUS or UNSET, since Sequence Message 'call' of the kind SYNCHRONOUS_CALL with a reply invokes it."));
            });
        }

        [Test]
        [Breaks("DWF_I_22")]
        public void Verify_that_a_receive_protocol_that_does_not_fit_a_message_without_reply_breaks_DWF_I_22()
        {
            this.item.ExchangeMechanism = ExchangeMechanism.SHARED_DATA;
            var allocation = this.Allocate(this.commands, this.item, "allocation");
            allocation.ReceiveProtocol = CommunicationLinkProtocol.READ;
            this.AddScenario(allocation, MessageKind.ASYNCHRONOUS_CALL, false);

            var results = RuleRunner.Run("DWF_I_22", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { allocation }));
                Assert.That(results[0].Message, Does.Contain("should have the receive protocol ACCEPT or UNSET, since Sequence Message 'call' of the kind ASYNCHRONOUS_CALL without a reply invokes it."));
            });
        }

        [Test]
        [Meets("DWF_I_22")]
        public void Verify_that_protocols_that_fit_the_invoking_messages_meet_DWF_I_22()
        {
            this.item.ExchangeMechanism = ExchangeMechanism.OPERATION;
            var allocation = this.Allocate(this.commands, this.item, "allocation");
            allocation.SendProtocol = CommunicationLinkProtocol.SYNCHRONOUS;
            this.AddScenario(allocation, MessageKind.SYNCHRONOUS_CALL, true);

            Assert.That(RuleRunner.Run("DWF_I_22", this.engineering), Is.Empty);

            // a synchronous call without a reply, and an event that is called with a reply, put no demand on the protocols
            allocation.SendProtocol = CommunicationLinkProtocol.ASYNCHRONOUS;
            this.physicalItem.ExchangeMechanism = ExchangeMechanism.EVENT;
            var second = this.Allocate(this.commands, this.physicalItem, "second");
            second.SendProtocol = CommunicationLinkProtocol.READ;
            this.logical.OwnedAbstractCapabilityPkg = null!;
            this.AddScenario(allocation, MessageKind.SYNCHRONOUS_CALL, false);
            this.AddScenario(second, MessageKind.ASYNCHRONOUS_CALL, true);

            Assert.That(RuleRunner.Run("DWF_I_22", this.engineering), Is.Empty);
        }

        /// <summary>
        /// Adds a communication link to a component.
        /// </summary>
        /// <param name="component">the component</param>
        /// <param name="kind">the kind of the link</param>
        /// <param name="target">the exchange item of the link, or <c>null</c></param>
        /// <param name="id">the identifier of the link</param>
        /// <returns>the link</returns>
        private CommunicationLink AddLink(LogicalComponent component, CommunicationLinkKind kind, ExchangeItem? target, string id)
        {
            var link = new CommunicationLink { Id = id, Kind = kind, ExchangeItem = target! };
            component.OwnedCommunicationLinks.Add(link);

            return link;
        }

        /// <summary>
        /// Adds a component port to a component.
        /// </summary>
        /// <param name="component">the component</param>
        /// <param name="name">the name and identifier of the port</param>
        /// <returns>the port</returns>
        private ComponentPort AddPort(IComponent component, string name)
        {
            var port = new ComponentPort { Id = name, Name = name };
            component.OwnedFeatures.Add(port);

            return port;
        }

        /// <summary>
        /// Allocates an exchange item to an interface.
        /// </summary>
        /// <param name="allocator">the interface</param>
        /// <param name="allocated">the exchange item, or <c>null</c></param>
        /// <param name="id">the identifier of the allocation</param>
        /// <returns>the allocation</returns>
        private ExchangeItemAllocation Allocate(Interface allocator, ExchangeItem? allocated, string id)
        {
            var allocation = new ExchangeItemAllocation { Id = id, AllocatedItem = allocated! };
            allocator.OwnedExchangeItemAllocations.Add(allocation);

            return allocation;
        }

        /// <summary>
        /// Lets the user component use an interface and the implementor component implement it.
        /// </summary>
        /// <param name="connected">the interface</param>
        private void Connect(Interface connected)
        {
            this.user.OwnedInterfaceUses.Add(new InterfaceUse { Id = "use-" + connected.Id, UsedInterface = connected });
            this.implementor.OwnedInterfaceImplementations.Add(new InterfaceImplementation { Id = "implementation-" + connected.Id, ImplementedInterface = connected });
        }

        /// <summary>
        /// Adds an interface to the interface package of the logical architecture.
        /// </summary>
        /// <param name="id">the identifier</param>
        /// <param name="name">the name</param>
        /// <returns>the interface</returns>
        private Interface AddLogicalInterface(string id, string name)
        {
            var added = new Interface { Id = id, Name = name };
            this.logical.OwnedInterfacePkg.OwnedInterfaces.Add(added);

            return added;
        }

        /// <summary>
        /// Adds a scenario to the logical architecture with a message that invokes an exchange item
        /// allocation.
        /// </summary>
        /// <param name="invoked">the allocation</param>
        /// <param name="kind">the kind of the message</param>
        /// <param name="withReply">whether the message has a reply</param>
        private void AddScenario(ExchangeItemAllocation invoked, MessageKind kind, bool withReply)
        {
            var suffix = "-" + invoked.Id;
            var scenario = new Scenario { Id = "scenario" + suffix, Name = "Scenario" };

            var receipt = new EventReceiptOperation { Id = "receipt" + suffix, Operation = invoked };
            scenario.OwnedEvents.Add(receipt);

            var receivingEnd = new MessageEnd { Id = "receivingEnd" + suffix, Event = receipt };
            scenario.OwnedInteractionFragments.Add(receivingEnd);
            scenario.OwnedMessages.Add(new SequenceMessage { Id = "call" + suffix, Name = "call", Kind = kind, ReceivingEnd = receivingEnd });

            if (withReply)
            {
                var replyEnd = new MessageEnd { Id = "replyEnd" + suffix };
                scenario.OwnedInteractionFragments.Add(replyEnd);
                scenario.OwnedMessages.Add(new SequenceMessage { Id = "reply" + suffix, Name = "reply", Kind = MessageKind.REPLY, SendingEnd = replyEnd });
                scenario.OwnedTimeLapses.Add(new Execution { Id = "execution" + suffix, Start = receivingEnd, Finish = replyEnd });
            }

            var capability = new CapabilityRealization { Id = "capability" + suffix, Name = "Capability" };
            capability.OwnedScenarios.Add(scenario);

            if (this.logical.OwnedAbstractCapabilityPkg is not CapabilityRealizationPkg capabilities)
            {
                capabilities = new CapabilityRealizationPkg { Id = "capabilities" + suffix };
                this.logical.OwnedAbstractCapabilityPkg = capabilities;
            }

            capabilities.OwnedCapabilityRealizations.Add(capability);
        }
    }
}
