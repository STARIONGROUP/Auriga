// ------------------------------------------------------------------------------------------------
// <copyright file="TransitionInterfacesRulesTestFixture.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Tests.Rules.TransitionInterfaces
{
    using System.Linq;

    using Auriga.Core;
    using Auriga.Model.Capellacommon;
    using Auriga.Model.Capellacore;
    using Auriga.Model.Capellamodeller;
    using Auriga.Model.Cs;
    using Auriga.Model.Ctx;
    using Auriga.Model.Epbs;
    using Auriga.Model.Information;
    using Auriga.Model.Information.Communication;
    using Auriga.Model.La;
    using Auriga.Model.Modellingcore;
    using Auriga.Model.Oa;
    using Auriga.Model.Pa;

    using NUnit.Framework;

    /// <summary>
    /// Tests the checks of the category <c>transition/consistency/interfaces</c>. Each rule has a test with a
    /// model that breaks it, and one with a model the rule applies to and that meets it. The model has the
    /// five engineering levels, each with a data package; the system analysis and the logical architecture
    /// have an exchange item with one element, a class, a component and an interface.
    /// </summary>
    [TestFixture]
    public class TransitionInterfacesRulesTestFixture
    {
        private SystemEngineering engineering = null!;

        private DataPkg operationalData = null!;

        private DataPkg systemData = null!;

        private DataPkg logicalData = null!;

        private DataPkg physicalData = null!;

        private DataPkg breakdownData = null!;

        private ExchangeItem systemItem = null!;

        private ExchangeItemElement systemElement = null!;

        private Class systemClass = null!;

        private SystemComponent systemComponent = null!;

        private ExchangeItem logicalItem = null!;

        private ExchangeItemElement logicalElement = null!;

        private Class logicalClass = null!;

        private LogicalComponent logicalComponent = null!;

        private Interface logicalInterface = null!;

        private PhysicalComponent physicalComponent = null!;

        private int counter;

        [SetUp]
        public void SetUp()
        {
            this.counter = 0;

            this.operationalData = new DataPkg { Id = "operationalData" };
            this.systemData = new DataPkg { Id = "systemData" };
            this.logicalData = new DataPkg { Id = "logicalData" };
            this.physicalData = new DataPkg { Id = "physicalData" };
            this.breakdownData = new DataPkg { Id = "breakdownData" };

            this.systemClass = new Class { Id = "systemClass", Name = "Temperature" };
            this.systemData.OwnedClasses.Add(this.systemClass);
            this.systemElement = new ExchangeItemElement { Id = "systemElement", Name = "value", AbstractType = this.systemClass };
            this.systemItem = new ExchangeItem { Id = "systemItem", Name = "Reading", ExchangeMechanism = ExchangeMechanism.FLOW };
            this.systemItem.OwnedElements.Add(this.systemElement);
            this.systemData.OwnedExchangeItems.Add(this.systemItem);

            this.systemComponent = new SystemComponent { Id = "systemComponent", Name = "Sensor" };
            var systemComponents = new SystemComponentPkg { Id = "systemComponents" };
            systemComponents.OwnedSystemComponents.Add(this.systemComponent);

            this.logicalClass = new Class { Id = "logicalClass", Name = "Precise temperature" };
            this.logicalData.OwnedClasses.Add(this.logicalClass);
            this.logicalElement = new ExchangeItemElement { Id = "logicalElement", Name = "preciseValue", AbstractType = this.logicalClass };
            this.logicalItem = new ExchangeItem { Id = "logicalItem", Name = "Precise reading", ExchangeMechanism = ExchangeMechanism.FLOW };
            this.logicalItem.OwnedElements.Add(this.logicalElement);
            this.logicalData.OwnedExchangeItems.Add(this.logicalItem);

            this.logicalComponent = new LogicalComponent { Id = "logicalComponent", Name = "Probe" };
            var logicalComponents = new LogicalComponentPkg { Id = "logicalComponents" };
            logicalComponents.OwnedLogicalComponents.Add(this.logicalComponent);

            this.logicalInterface = new Interface { Id = "logicalInterface", Name = "Readings" };
            var logicalInterfaces = new InterfacePkg { Id = "logicalInterfaces" };
            logicalInterfaces.OwnedInterfaces.Add(this.logicalInterface);

            this.physicalComponent = new PhysicalComponent { Id = "physicalComponent", Name = "Board" };
            var physicalComponents = new PhysicalComponentPkg { Id = "physicalComponents" };
            physicalComponents.OwnedPhysicalComponents.Add(this.physicalComponent);

            this.engineering = new SystemEngineering { Id = "engineering", Name = "Engineering" };
            this.engineering.OwnedArchitectures.Add(new OperationalAnalysis { Id = "operational", Name = "Operational Analysis", OwnedDataPkg = this.operationalData });
            this.engineering.OwnedArchitectures.Add(new SystemAnalysis { Id = "analysis", Name = "System Analysis", OwnedDataPkg = this.systemData, OwnedSystemComponentPkg = systemComponents });
            this.engineering.OwnedArchitectures.Add(new LogicalArchitecture { Id = "logical", Name = "Logical Architecture", OwnedDataPkg = this.logicalData, OwnedLogicalComponentPkg = logicalComponents, OwnedInterfacePkg = logicalInterfaces });
            this.engineering.OwnedArchitectures.Add(new PhysicalArchitecture { Id = "physical", Name = "Physical Architecture", OwnedDataPkg = this.physicalData, OwnedPhysicalComponentPkg = physicalComponents });
            this.engineering.OwnedArchitectures.Add(new EPBSArchitecture { Id = "breakdown", Name = "EPBS Architecture", OwnedDataPkg = this.breakdownData });
        }

        [Test]
        [Breaks("TC_I_01")]
        public void Verify_that_an_exchange_item_with_another_mechanism_than_the_realized_item_breaks_TC_I_01()
        {
            this.logicalItem.ExchangeMechanism = ExchangeMechanism.EVENT;
            this.RealizeItem();

            var results = RuleRunner.Run("TC_I_01", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.logicalItem }));
                Assert.That(results[0].Message, Is.EqualTo("Exchange Item 'Precise reading' has the exchange mechanism EVENT, while Exchange Item 'Reading', which it realizes, has FLOW."));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new IAurigaElement[] { this.systemItem }));
                Assert.That(results[0].Severity, Is.EqualTo(Severity.Warning));
            });
        }

        [Test]
        [Breaks("TC_I_01")]
        public void Verify_that_an_exchange_item_without_mechanism_that_realizes_one_with_a_mechanism_breaks_TC_I_01()
        {
            this.logicalItem.ExchangeMechanism = ExchangeMechanism.UNSET;
            this.Trace(this.logicalItem, this.systemItem);

            Assert.That(RuleRunner.Run("TC_I_01", this.engineering).Select(result => result.Element), Is.EqualTo(new[] { this.logicalItem }), "any trace counts");
        }

        [Test]
        [Meets("TC_I_01")]
        public void Verify_that_an_exchange_item_with_the_mechanism_of_the_realized_item_meets_TC_I_01()
        {
            this.RealizeItem();

            var other = this.AddItem(this.systemData, "Other", ExchangeMechanism.UNSET);
            this.Trace(this.logicalItem, other);
            this.Trace(this.logicalItem, this.systemClass);

            Assert.That(RuleRunner.Run("TC_I_01", this.engineering), Is.Empty, "a realized item that states no mechanism is not compared");
        }

        [Test]
        [Breaks("TC_I_02")]
        public void Verify_that_an_element_with_a_type_of_the_previous_level_that_is_realized_breaks_TC_I_02()
        {
            this.logicalElement.AbstractType = this.systemClass;
            this.Trace(this.logicalClass, this.systemClass);

            var results = RuleRunner.Run("TC_I_02", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.logicalElement }));
                Assert.That(results[0].Message, Is.EqualTo("Exchange Item Element 'preciseValue' has the type Class 'Temperature' of another engineering level, while its own level has a type that realizes it."));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new IAurigaElement[] { this.systemClass }));
            });
        }

        [Test]
        [Meets("TC_I_02")]
        public void Verify_that_an_element_with_a_type_of_its_level_or_a_type_that_is_not_realized_meets_TC_I_02()
        {
            this.Trace(this.logicalClass, this.systemClass);

            var unrealized = new Class { Id = "unrealized", Name = "Pressure" };
            this.systemData.OwnedClasses.Add(unrealized);
            var other = this.AddItem(this.logicalData, "Other", ExchangeMechanism.FLOW);
            other.OwnedElements.Add(new ExchangeItemElement { Id = "otherElement", Name = "pressure", AbstractType = unrealized });

            Assert.That(RuleRunner.Run("TC_I_02", this.engineering), Is.Empty);
        }

        [Test]
        [Breaks("TC_I_03")]
        public void Verify_that_an_interface_that_allocates_an_item_of_the_previous_level_that_is_realized_breaks_TC_I_03()
        {
            var allocation = new ExchangeItemAllocation { Id = "allocation", AllocatedItem = this.systemItem };
            this.logicalInterface.OwnedExchangeItemAllocations.Add(allocation);
            this.RealizeItem();

            var results = RuleRunner.Run("TC_I_03", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { allocation }));
                Assert.That(results[0].Message, Is.EqualTo("Interface 'Readings' allocates Exchange Item 'Reading' of another engineering level, while its own level has an exchange item that realizes it."));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new IAurigaElement[] { this.systemItem }));
            });
        }

        [Test]
        [Meets("TC_I_03")]
        public void Verify_that_an_interface_that_allocates_items_of_its_level_or_items_that_are_not_realized_meets_TC_I_03()
        {
            this.logicalInterface.OwnedExchangeItemAllocations.Add(new ExchangeItemAllocation { Id = "own", AllocatedItem = this.logicalItem });
            this.logicalInterface.OwnedExchangeItemAllocations.Add(new ExchangeItemAllocation { Id = "previous", AllocatedItem = this.systemItem });
            this.logicalInterface.OwnedExchangeItemAllocations.Add(new ExchangeItemAllocation { Id = "empty" });

            Assert.That(RuleRunner.Run("TC_I_03", this.engineering), Is.Empty);
        }

        [Test]
        [Breaks("TC_I_04")]
        public void Verify_that_a_communication_link_with_another_kind_than_the_realized_link_breaks_TC_I_04()
        {
            var (_, logicalLink) = this.AddRealizedLink(CommunicationLinkKind.SEND, CommunicationLinkProtocol.UNICAST, CommunicationLinkKind.RECEIVE, CommunicationLinkProtocol.UNICAST);

            var results = RuleRunner.Run("TC_I_04", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { logicalLink }));
                Assert.That(results[0].Message, Does.EndWith("has the kind RECEIVE and the protocol UNICAST, while a communication link it realizes has the kind SEND and the protocol UNICAST."));
            });
        }

        [Test]
        [Breaks("TC_I_04")]
        public void Verify_that_a_communication_link_with_another_protocol_than_the_realized_link_breaks_TC_I_04()
        {
            var (systemLink, logicalLink) = this.AddRealizedLink(CommunicationLinkKind.SEND, CommunicationLinkProtocol.UNICAST, CommunicationLinkKind.SEND, null);

            var results = RuleRunner.Run("TC_I_04", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { logicalLink }));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new IAurigaElement[] { systemLink }));
            });
        }

        [Test]
        [Meets("TC_I_04")]
        public void Verify_that_a_communication_link_with_the_kind_and_protocol_the_realized_link_states_meets_TC_I_04()
        {
            this.AddRealizedLink(CommunicationLinkKind.SEND, null, CommunicationLinkKind.SEND, CommunicationLinkProtocol.BROADCAST);

            Assert.That(RuleRunner.Run("TC_I_04", this.engineering), Is.Empty, "a protocol the realized link does not state is not compared");
        }

        [Test]
        [Breaks("TC_I_05")]
        public void Verify_that_a_communication_link_to_an_item_of_the_previous_level_that_is_realized_breaks_TC_I_05()
        {
            var link = new CommunicationLink { Id = "link", ExchangeItem = this.systemItem };
            this.logicalComponent.OwnedCommunicationLinks.Add(link);
            this.RealizeItem();

            var results = RuleRunner.Run("TC_I_05", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { link }));
                Assert.That(results[0].Message, Is.EqualTo("Logical Component 'Probe' is linked to Exchange Item 'Reading' of another engineering level, while its own level has an exchange item that realizes it."));
            });
        }

        [Test]
        [Meets("TC_I_05")]
        public void Verify_that_a_communication_link_to_an_item_of_its_level_meets_TC_I_05()
        {
            this.logicalComponent.OwnedCommunicationLinks.Add(new CommunicationLink { Id = "link", ExchangeItem = this.logicalItem });
            this.logicalComponent.OwnedCommunicationLinks.Add(new CommunicationLink { Id = "empty" });
            this.systemComponent.OwnedCommunicationLinks.Add(new CommunicationLink { Id = "systemLink", ExchangeItem = this.systemItem });
            this.RealizeItem();

            Assert.That(RuleRunner.Run("TC_I_05", this.engineering), Is.Empty);
        }

        [Test]
        [Breaks("TC_I_06")]
        public void Verify_that_an_exchange_item_of_the_physical_architecture_without_mechanism_breaks_TC_I_06()
        {
            var item = this.AddItem(this.physicalData, "Frame", ExchangeMechanism.UNSET);

            var results = RuleRunner.Run("TC_I_06", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { item }));
                Assert.That(results[0].Message, Is.EqualTo("Exchange Item 'Frame' is in a physical architecture and does not state its exchange mechanism."));
            });
        }

        [Test]
        [Breaks("TC_I_06")]
        public void Verify_that_an_exchange_item_without_mechanism_that_the_physical_architecture_uses_breaks_TC_I_06()
        {
            this.logicalItem.ExchangeMechanism = ExchangeMechanism.UNSET;
            this.physicalComponent.OwnedCommunicationLinks.Add(new CommunicationLink { Id = "link", ExchangeItem = this.logicalItem });

            var results = RuleRunner.Run("TC_I_06", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.logicalItem }));
                Assert.That(results[0].Message, Is.EqualTo("Exchange Item 'Precise reading' is used in a physical architecture and does not state its exchange mechanism."));
            });
        }

        [Test]
        [Meets("TC_I_06")]
        public void Verify_that_exchange_items_with_a_mechanism_or_outside_the_physical_architecture_meet_TC_I_06()
        {
            this.AddItem(this.physicalData, "Frame", ExchangeMechanism.EVENT);
            this.logicalItem.ExchangeMechanism = ExchangeMechanism.UNSET;
            this.logicalComponent.OwnedCommunicationLinks.Add(new CommunicationLink { Id = "link", ExchangeItem = this.logicalItem });
            this.physicalComponent.OwnedCommunicationLinks.Add(new CommunicationLink { Id = "physicalLink", ExchangeItem = this.systemItem });

            Assert.That(RuleRunner.Run("TC_I_06", this.engineering), Is.Empty);
        }

        [Test]
        [Breaks("TC_I_07")]
        public void Verify_that_an_exchange_item_of_the_operational_analysis_without_mechanism_breaks_TC_I_07()
        {
            var item = this.AddItem(this.operationalData, "Request", ExchangeMechanism.UNSET);

            var results = RuleRunner.Run("TC_I_07", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { item }));
                Assert.That(results[0].Message, Is.EqualTo("Exchange Item 'Request' is in an operational analysis and does not state its exchange mechanism."));
                Assert.That(results[0].Severity, Is.EqualTo(Severity.Error));
            });
        }

        [Test]
        [Meets("TC_I_07")]
        public void Verify_that_an_exchange_item_of_the_operational_analysis_with_a_mechanism_meets_TC_I_07()
        {
            this.AddItem(this.operationalData, "Request", ExchangeMechanism.OPERATION);
            this.AddUnstatedItemsExceptIn(this.operationalData);

            Assert.That(RuleRunner.Run("TC_I_07", this.engineering), Is.Empty);
        }

        [Test]
        [Breaks("TC_I_08")]
        public void Verify_that_an_exchange_item_of_the_system_analysis_without_mechanism_breaks_TC_I_08()
        {
            var item = this.AddItem(this.systemData, "Request", ExchangeMechanism.UNSET);

            Assert.That(RuleRunner.Run("TC_I_08", this.engineering).Select(result => result.Element), Is.EqualTo(new[] { item }));
        }

        [Test]
        [Meets("TC_I_08")]
        public void Verify_that_an_exchange_item_of_the_system_analysis_with_a_mechanism_meets_TC_I_08()
        {
            this.AddUnstatedItemsExceptIn(this.systemData);

            Assert.That(RuleRunner.Run("TC_I_08", this.engineering), Is.Empty);
        }

        [Test]
        [Breaks("TC_I_09")]
        public void Verify_that_an_exchange_item_of_the_logical_architecture_without_mechanism_breaks_TC_I_09()
        {
            var item = this.AddItem(this.logicalData, "Request", ExchangeMechanism.UNSET);

            Assert.That(RuleRunner.Run("TC_I_09", this.engineering).Select(result => result.Element), Is.EqualTo(new[] { item }));
        }

        [Test]
        [Meets("TC_I_09")]
        public void Verify_that_an_exchange_item_of_the_logical_architecture_with_a_mechanism_meets_TC_I_09()
        {
            this.AddUnstatedItemsExceptIn(this.logicalData);

            Assert.That(RuleRunner.Run("TC_I_09", this.engineering), Is.Empty);
        }

        [Test]
        [Breaks("TC_I_10")]
        public void Verify_that_an_exchange_item_of_the_product_breakdown_without_mechanism_breaks_TC_I_10()
        {
            var item = this.AddItem(this.breakdownData, "Request", ExchangeMechanism.UNSET);

            var results = RuleRunner.Run("TC_I_10", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { item }));
                Assert.That(results[0].Message, Is.EqualTo("Exchange Item 'Request' is in an EPBS architecture and does not state its exchange mechanism."));
            });
        }

        [Test]
        [Meets("TC_I_10")]
        public void Verify_that_an_exchange_item_of_the_product_breakdown_with_a_mechanism_meets_TC_I_10()
        {
            this.AddItem(this.breakdownData, "Request", ExchangeMechanism.SHARED_DATA);
            this.AddUnstatedItemsExceptIn(this.breakdownData);

            Assert.That(RuleRunner.Run("TC_I_10", this.engineering), Is.Empty);
        }

        [Test]
        [Breaks("TC_I_11")]
        public void Verify_that_an_exchange_item_with_another_mechanism_than_the_item_it_inherits_from_breaks_TC_I_11()
        {
            var child = this.AddItem(this.logicalData, "Fast reading", ExchangeMechanism.EVENT);
            Inherit(child, this.logicalItem);

            var results = RuleRunner.Run("TC_I_11", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { child }));
                Assert.That(results[0].Message, Is.EqualTo("Exchange Item 'Fast reading' has the exchange mechanism EVENT, while Exchange Item 'Precise reading', which it inherits from, has FLOW."));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new IAurigaElement[] { this.logicalItem }));
            });
        }

        [Test]
        [Meets("TC_I_11")]
        public void Verify_that_an_exchange_item_with_the_mechanism_of_the_item_it_inherits_from_meets_TC_I_11()
        {
            Inherit(this.AddItem(this.logicalData, "Fast reading", ExchangeMechanism.FLOW), this.logicalItem);

            var odd = this.AddItem(this.logicalData, "Odd", ExchangeMechanism.EVENT);
            Inherit(odd, this.logicalClass);
            Inherit(odd, this.logicalItem);

            Assert.That(RuleRunner.Run("TC_I_11", this.engineering), Is.Empty, "nothing is reported after a generalization of something that is not an exchange item");
        }

        /// <summary>
        /// Makes an element inherit from another.
        /// </summary>
        /// <param name="specific">the element that inherits</param>
        /// <param name="general">the element it inherits from</param>
        private static void Inherit(ExchangeItem specific, IGeneralizableElement general)
        {
            specific.OwnedGeneralizations.Add(new Generalization { Id = $"{specific.Id}-{general.Id}", Sub = specific, Super = general });
        }

        /// <summary>
        /// Adds an exchange item to a data package.
        /// </summary>
        /// <param name="package">the data package</param>
        /// <param name="name">the name of the exchange item</param>
        /// <param name="mechanism">its exchange mechanism</param>
        /// <returns>the exchange item</returns>
        private ExchangeItem AddItem(DataPkg package, string name, ExchangeMechanism mechanism)
        {
            var item = new ExchangeItem { Id = $"item{this.counter++}", Name = name, ExchangeMechanism = mechanism };
            package.OwnedExchangeItems.Add(item);

            return item;
        }

        /// <summary>
        /// Adds an exchange item without exchange mechanism to the data package of every engineering level
        /// but one.
        /// </summary>
        /// <param name="except">the data package that gets none</param>
        private void AddUnstatedItemsExceptIn(DataPkg except)
        {
            foreach (var package in new[] { this.operationalData, this.systemData, this.logicalData, this.physicalData, this.breakdownData })
            {
                if (!ReferenceEquals(package, except))
                {
                    this.AddItem(package, "Unstated", ExchangeMechanism.UNSET);
                }
            }
        }

        /// <summary>
        /// Adds a trace that is not a realization from one element to another.
        /// </summary>
        /// <param name="source">the element the trace leaves</param>
        /// <param name="target">the element the trace arrives at</param>
        private void Trace(ITraceableElement source, ITraceableElement target)
        {
            this.logicalComponent.OwnedTraces.Add(new TransfoLink { Id = $"trace{this.counter++}", SourceElement = source, TargetElement = target });
        }

        /// <summary>
        /// Makes the exchange item of the logical architecture realize that of the system analysis.
        /// </summary>
        private void RealizeItem()
        {
            this.logicalItem.OwnedInformationRealizations.Add(new InformationRealization { Id = "itemRealization", SourceElement = this.logicalItem, TargetElement = this.systemItem });
        }

        /// <summary>
        /// Adds a communication link to the system component, and one to the logical component that
        /// realizes it.
        /// </summary>
        /// <param name="systemKind">the kind of the link of the system component</param>
        /// <param name="systemProtocol">the protocol of the link of the system component</param>
        /// <param name="logicalKind">the kind of the link of the logical component</param>
        /// <param name="logicalProtocol">the protocol of the link of the logical component</param>
        /// <returns>the two links</returns>
        private (CommunicationLink SystemLink, CommunicationLink LogicalLink) AddRealizedLink(CommunicationLinkKind? systemKind, CommunicationLinkProtocol? systemProtocol, CommunicationLinkKind? logicalKind, CommunicationLinkProtocol? logicalProtocol)
        {
            var systemLink = new CommunicationLink { Id = "systemLink", ExchangeItem = this.systemItem, Kind = systemKind, Protocol = systemProtocol };
            this.systemComponent.OwnedCommunicationLinks.Add(systemLink);

            var logicalLink = new CommunicationLink { Id = "logicalLink", ExchangeItem = this.logicalItem, Kind = logicalKind, Protocol = logicalProtocol };
            this.logicalComponent.OwnedCommunicationLinks.Add(logicalLink);

            this.Trace(logicalLink, systemLink);

            return (systemLink, logicalLink);
        }
    }
}
