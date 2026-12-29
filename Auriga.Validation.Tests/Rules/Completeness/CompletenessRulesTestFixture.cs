// ------------------------------------------------------------------------------------------------
// <copyright file="CompletenessRulesTestFixture.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Tests.Rules.Completeness
{
    using System.Linq;

    using Auriga.Core;
    using Auriga.Model.Capellacommon;
    using Auriga.Model.Capellacore;
    using Auriga.Model.Capellamodeller;
    using Auriga.Model.Cs;
    using Auriga.Model.Ctx;
    using Auriga.Model.Fa;
    using Auriga.Model.Information;
    using Auriga.Model.Information.Communication;
    using Auriga.Model.Interaction;
    using Auriga.Model.La;
    using Auriga.Model.Oa;

    using NUnit.Framework;

    /// <summary>
    /// Tests the checks of the category <c>design/completeness</c>. Each rule has a test with a model that
    /// breaks it, and one with a model the rule applies to and that meets it.
    /// </summary>
    [TestFixture]
    public class CompletenessRulesTestFixture
    {
        private SystemEngineering engineering = null!;

        private LogicalArchitecture logical = null!;

        private SystemComponent vehicle = null!;

        private LogicalComponent system = null!;

        private LogicalComponent parent = null!;

        private LogicalComponent child = null!;

        private LogicalFunction rootFunction = null!;

        private LogicalFunction first = null!;

        private LogicalFunction second = null!;

        private OperationalActivity rootActivity = null!;

        private OperationalActivity activity = null!;

        private Role role = null!;

        private int counter;

        [SetUp]
        public void SetUp()
        {
            this.counter = 0;

            this.system = new LogicalComponent { Id = "system", Name = "System" };
            this.parent = new LogicalComponent { Id = "parent", Name = "Parent" };
            this.child = new LogicalComponent { Id = "child", Name = "Child" };
            this.system.OwnedLogicalComponents.Add(this.parent);
            this.system.OwnedFeatures.Add(new Part { Id = "parent part", AbstractType = this.parent });
            this.parent.OwnedLogicalComponents.Add(this.child);
            this.parent.OwnedFeatures.Add(new Part { Id = "child part", AbstractType = this.child });

            var components = new LogicalComponentPkg { Id = "components" };
            components.OwnedLogicalComponents.Add(this.system);

            this.rootFunction = new LogicalFunction { Id = "root function", Name = "Root" };
            this.first = new LogicalFunction { Id = "first", Name = "Measure" };
            this.second = new LogicalFunction { Id = "second", Name = "Display" };
            this.rootFunction.OwnedFunctions.Add(this.first);
            this.rootFunction.OwnedFunctions.Add(this.second);

            var functions = new LogicalFunctionPkg { Id = "functions" };
            functions.OwnedLogicalFunctions.Add(this.rootFunction);

            this.logical = new LogicalArchitecture
            {
                Id = "logical",
                OwnedLogicalComponentPkg = components,
                OwnedFunctionPkg = functions,
                OwnedInterfacePkg = new InterfacePkg { Id = "interfaces" },
                OwnedAbstractCapabilityPkg = new CapabilityRealizationPkg { Id = "capabilities" },
            };

            this.vehicle = new SystemComponent { Id = "vehicle", Name = "Vehicle" };
            var systemComponents = new SystemComponentPkg { Id = "system components" };
            systemComponents.OwnedSystemComponents.Add(this.vehicle);

            this.rootActivity = new OperationalActivity { Id = "root activity", Name = "Root activity" };
            this.activity = new OperationalActivity { Id = "activity", Name = "Fly" };
            this.rootActivity.OwnedFunctions.Add(this.activity);
            var activities = new OperationalActivityPkg { Id = "activities" };
            activities.OwnedOperationalActivities.Add(this.rootActivity);

            this.role = new Role { Id = "role", Name = "Pilot" };
            var roles = new RolePkg { Id = "roles" };
            roles.OwnedRoles.Add(this.role);

            this.engineering = new SystemEngineering { Id = "engineering" };
            this.engineering.OwnedArchitectures.Add(new OperationalAnalysis { Id = "operational", OwnedFunctionPkg = activities, OwnedRolePkg = roles });
            this.engineering.OwnedArchitectures.Add(new SystemAnalysis { Id = "analysis", OwnedSystemComponentPkg = systemComponents });
            this.engineering.OwnedArchitectures.Add(this.logical);
        }

        [Test]
        [Breaks("DCOM_01")]
        public void Verify_that_a_used_interface_no_sub_component_takes_over_breaks_DCOM_01()
        {
            var used = this.AddInterface();
            Use(this.parent, used);
            Use(this.parent, used);

            var results = RuleRunner.Run("DCOM_01", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.parent }), "an interface is reported once");
                Assert.That(results[0].Message, Is.EqualTo("None of the sub components of Logical Component 'Parent' takes over its used Interface 'Commands'."));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new IAurigaElement[] { used }));
                Assert.That(results[0].Severity, Is.EqualTo(Severity.Warning));
            });
        }

        [Test]
        [Meets("DCOM_01")]
        public void Verify_that_a_used_interface_a_sub_component_requires_meets_DCOM_01()
        {
            var used = this.AddInterface();
            Use(this.parent, used);
            this.AddPort(this.child).RequiredInterfaces.Add(used);
            Use(this.child, this.AddInterface());

            Assert.That(RuleRunner.Run("DCOM_01", this.engineering), Is.Empty, "a component without parts delegates nothing");
        }

        [Test]
        [Breaks("DCOM_02")]
        public void Verify_that_an_implemented_interface_no_sub_component_takes_over_breaks_DCOM_02()
        {
            Implement(this.parent, this.AddInterface());

            Assert.That(RuleRunner.Run("DCOM_02", this.engineering).Select(result => result.Element), Is.EqualTo(new[] { this.parent }));
        }

        [Test]
        [Meets("DCOM_02")]
        public void Verify_that_an_implemented_interface_a_sub_component_provides_meets_DCOM_02()
        {
            var implemented = this.AddInterface();
            Implement(this.parent, implemented);
            this.AddPort(this.child).ProvidedInterfaces.Add(implemented);

            Assert.That(RuleRunner.Run("DCOM_02", this.engineering), Is.Empty);
        }

        [Test]
        [Breaks("DCOM_03")]
        public void Verify_that_a_leaf_function_without_a_component_breaks_DCOM_03()
        {
            var results = RuleRunner.Run("DCOM_03", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new IAurigaElement[] { this.activity, this.first, this.second }), "the root functions do not count");
                Assert.That(results[1].Message, Is.EqualTo("Logical Function 'Measure' has no sub functions and is not allocated to a component."));
            });
        }

        [Test]
        [Meets("DCOM_03")]
        public void Verify_that_leaf_functions_with_a_component_or_a_role_meet_DCOM_03()
        {
            Allocate(this.child, this.first);
            Allocate(this.parent, this.second);
            this.role.OwnedActivityAllocations.Add(new ActivityAllocation { Id = "allocation", SourceElement = this.role, TargetElement = this.activity });

            Assert.That(RuleRunner.Run("DCOM_03", this.engineering), Is.Empty);
        }

        [Test]
        [Breaks("DCOM_04")]
        public void Verify_that_an_activity_allocation_from_something_else_than_a_role_breaks_DCOM_04()
        {
            this.role.OwnedActivityAllocations.Add(new ActivityAllocation { Id = "allocation", SourceElement = this.rootActivity, TargetElement = this.activity });

            var results = RuleRunner.Run("DCOM_04", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.activity }));
                Assert.That(results[0].Severity, Is.EqualTo(Severity.Error));
            });
        }

        [Test]
        [Meets("DCOM_04")]
        public void Verify_that_an_activity_allocation_from_a_role_meets_DCOM_04()
        {
            this.role.OwnedActivityAllocations.Add(new ActivityAllocation { Id = "allocation", SourceElement = this.role, TargetElement = this.activity });

            Assert.That(RuleRunner.Run("DCOM_04", this.engineering), Is.Empty);
        }

        [Test]
        [Breaks("DCOM_05")]
        public void Verify_that_a_scenario_with_participants_the_capability_does_not_involve_breaks_DCOM_05()
        {
            var capability = this.AddCapability();
            var scenario = AddScenario(capability, this.child.QueryRepresentingPart(this.parent), this.first);

            var results = RuleRunner.Run("DCOM_05", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { scenario, scenario }));
                Assert.That(results[0].Message, Is.EqualTo("Logical Component 'Child' takes part in Scenario 'Start' but is not involved in Capability Realization 'Drive'."));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new IAurigaElement[] { capability, this.child }));
                Assert.That(results[1].RelatedElements, Is.EqualTo(new IAurigaElement[] { capability, this.first }));
            });
        }

        [Test]
        [Meets("DCOM_05")]
        public void Verify_that_a_scenario_with_involved_participants_meets_DCOM_05()
        {
            var capability = this.AddCapability();
            capability.OwnedCapabilityRealizationInvolvements.Add(new CapabilityRealizationInvolvement { Id = "involvement", Involved = this.child });
            capability.OwnedAbstractFunctionAbstractCapabilityInvolvements.Add(new AbstractFunctionAbstractCapabilityInvolvement { Id = "function involvement", Involved = this.rootFunction });
            Allocate(this.child, this.first);
            AddScenario(capability, this.child.QueryRepresentingPart(this.parent), this.first, this.second);

            Assert.That(RuleRunner.Run("DCOM_05", this.engineering), Is.Empty, "a function counts through its component or through a function that contains it");
        }

        [Test]
        [Meets("DCOM_05")]
        public void Verify_that_a_merged_scenario_and_a_component_with_an_involved_super_component_meet_DCOM_05()
        {
            var capability = this.AddCapability();
            AddScenario(capability, this.first).Merged = true;

            capability.OwnedCapabilityRealizationInvolvements.Add(new CapabilityRealizationInvolvement { Id = "involvement", Involved = this.parent });
            this.child.OwnedGeneralizations.Add(new Generalization { Id = "generalization", Super = this.parent, Sub = this.child });
            AddScenario(capability, this.child.QueryRepresentingPart(this.parent));

            Assert.That(RuleRunner.Run("DCOM_05", this.engineering), Is.Empty);
        }

        [Test]
        [Breaks("DCOM_06")]
        public void Verify_that_an_interface_nobody_implements_breaks_DCOM_06()
        {
            var unused = this.AddInterface();

            var results = RuleRunner.Run("DCOM_06", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { unused }));
                Assert.That(results[0].Message, Is.EqualTo("Interface 'Commands' is not implemented by a component and not provided by a component port."));
            });
        }

        [Test]
        [Meets("DCOM_06")]
        public void Verify_that_an_interface_that_is_implemented_or_provided_meets_DCOM_06()
        {
            Implement(this.child, this.AddInterface());
            this.AddPort(this.child).ProvidedInterfaces.Add(this.AddInterface());

            Assert.That(RuleRunner.Run("DCOM_06", this.engineering), Is.Empty);
        }

        [Test]
        [Breaks("DCOM_07")]
        public void Verify_that_an_interface_only_a_decomposed_component_uses_breaks_DCOM_07()
        {
            var used = this.AddInterface();
            Use(this.system, used);
            Use(this.parent, used);

            var results = RuleRunner.Run("DCOM_07", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { used }), "an interface is reported once");
                Assert.That(results[0].RelatedElements, Is.EqualTo(new IAurigaElement[] { this.system }));
            });
        }

        [Test]
        [Meets("DCOM_07")]
        public void Verify_that_an_interface_a_leaf_component_uses_too_meets_DCOM_07()
        {
            var used = this.AddInterface();
            Use(this.system, used);
            Use(this.child, used);

            Assert.That(RuleRunner.Run("DCOM_07", this.engineering), Is.Empty, "a leaf at any depth counts");
        }

        [Test]
        [Breaks("DCOM_08")]
        public void Verify_that_an_interface_only_a_decomposed_component_implements_breaks_DCOM_08()
        {
            var implemented = this.AddInterface();
            Implement(this.parent, implemented);

            Assert.That(RuleRunner.Run("DCOM_08", this.engineering).Select(result => result.Element), Is.EqualTo(new[] { implemented }));
        }

        [Test]
        [Meets("DCOM_08")]
        public void Verify_that_an_interface_a_leaf_component_implements_too_meets_DCOM_08()
        {
            var implemented = this.AddInterface();
            Implement(this.parent, implemented);
            Implement(this.child, implemented);

            Assert.That(RuleRunner.Run("DCOM_08", this.engineering), Is.Empty);
        }

        [Test]
        [Breaks("DCOM_09")]
        public void Verify_that_an_interface_without_an_exchange_item_breaks_DCOM_09()
        {
            var empty = this.AddInterface();

            Assert.That(RuleRunner.Run("DCOM_09", this.engineering).Select(result => result.Element), Is.EqualTo(new[] { empty }));
        }

        [Test]
        [Meets("DCOM_09")]
        public void Verify_that_an_interface_with_an_exchange_item_meets_DCOM_09()
        {
            this.AddInterface(this.AddItem());

            Assert.That(RuleRunner.Run("DCOM_09", this.engineering), Is.Empty);
        }

        [Test]
        [Breaks("DCOM_10")]
        public void Verify_that_an_interface_of_the_system_no_logical_component_uses_breaks_DCOM_10()
        {
            var used = this.AddInterface();
            Use(this.vehicle, used);

            var results = RuleRunner.Run("DCOM_10", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.vehicle }));
                Assert.That(results[0].Message, Is.EqualTo("System Component 'Vehicle' uses Interface 'Commands', which no logical component uses."));
            });
        }

        [Test]
        [Meets("DCOM_10")]
        public void Verify_that_an_interface_of_the_system_a_logical_component_uses_meets_DCOM_10()
        {
            var used = this.AddInterface();
            Use(this.vehicle, used);
            Use(this.child, used);

            var actor = new SystemComponent { Id = "actor", Name = "Driver", Actor = true };
            ((SystemComponentPkg)this.vehicle.Container!).OwnedSystemComponents.Add(actor);
            Use(actor, this.AddInterface());

            Assert.That(RuleRunner.Run("DCOM_10", this.engineering), Is.Empty, "an actor is not checked");
        }

        [Test]
        [Breaks("DCOM_11")]
        public void Verify_that_an_allocated_activity_with_sub_activities_breaks_DCOM_11()
        {
            this.role.OwnedActivityAllocations.Add(new ActivityAllocation { Id = "allocation", SourceElement = this.role, TargetElement = this.rootActivity });

            var results = RuleRunner.Run("DCOM_11", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.rootActivity }));
                Assert.That(results[0].Message, Is.EqualTo("Operational Activity 'Root activity' has sub functions and is allocated to Role 'Pilot'."));
            });
        }

        [Test]
        [Meets("DCOM_11")]
        public void Verify_that_an_allocated_leaf_activity_meets_DCOM_11()
        {
            this.role.OwnedActivityAllocations.Add(new ActivityAllocation { Id = "allocation", SourceElement = this.role, TargetElement = this.activity });

            Assert.That(RuleRunner.Run("DCOM_11", this.engineering), Is.Empty);
        }

        [Test]
        [Breaks("DCOM_13")]
        public void Verify_that_an_exchange_with_an_item_its_ports_do_not_have_breaks_DCOM_13()
        {
            var item = this.AddItem();
            var exchange = this.Connect(this.first, this.second, item);
            ((FunctionOutputPort)exchange.Source).OutgoingExchangeItems.Add(item);

            var results = RuleRunner.Run("DCOM_13", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { exchange }));
                Assert.That(results[0].Message, Is.EqualTo("Functional Exchange 'Speed' conveys exchange items that its ports do not have: its target Function Input Port 'in' does not have Exchange Item 'Item 1'."));
            });
        }

        [Test]
        [Meets("DCOM_13")]
        public void Verify_that_an_exchange_with_the_items_of_its_ports_meets_DCOM_13()
        {
            var item = this.AddItem();
            var exchange = this.Connect(this.first, this.second, item);
            ((FunctionOutputPort)exchange.Source).OutgoingExchangeItems.Add(item);
            ((FunctionInputPort)exchange.Target).IncomingExchangeItems.Add(item);

            Assert.That(RuleRunner.Run("DCOM_13", this.engineering), Is.Empty);
        }

        [Test]
        [Breaks("DCOM_14")]
        public void Verify_that_an_interface_of_the_system_no_logical_component_implements_breaks_DCOM_14()
        {
            Implement(this.vehicle, this.AddInterface());

            Assert.That(RuleRunner.Run("DCOM_14", this.engineering).Select(result => result.Element), Is.EqualTo(new[] { this.vehicle }));
        }

        [Test]
        [Meets("DCOM_14")]
        public void Verify_that_an_interface_of_the_system_a_logical_component_implements_meets_DCOM_14()
        {
            var implemented = this.AddInterface();
            Implement(this.vehicle, implemented);
            Implement(this.child, implemented);

            Assert.That(RuleRunner.Run("DCOM_14", this.engineering), Is.Empty);
        }

        [Test]
        [Breaks("DCOM_15")]
        public void Verify_that_a_component_whose_functions_and_interfaces_have_other_items_breaks_DCOM_15()
        {
            Allocate(this.child, this.first);
            this.AddOutput(this.first).OutgoingExchangeItems.Add(this.AddItem());
            Implement(this.child, this.AddInterface(this.AddItem()));

            var results = RuleRunner.Run("DCOM_15", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.child, this.child }));
                Assert.That(results[0].Message, Is.EqualTo("The function ports of the functions allocated to Logical Component 'Child' have exchange items that none of its interfaces has."));
                Assert.That(results[1].Message, Is.EqualTo("The interfaces of Logical Component 'Child' have exchange items that no function port of its allocated functions has."));
            });
        }

        [Test]
        [Meets("DCOM_15")]
        public void Verify_that_a_component_whose_functions_and_interfaces_have_the_same_items_meets_DCOM_15()
        {
            var item = this.AddItem();
            Allocate(this.child, this.first);
            this.AddOutput(this.first).OutgoingExchangeItems.Add(item);
            this.AddPort(this.child).RequiredInterfaces.Add(this.AddInterface(item));
            Implement(this.parent, this.AddInterface(this.AddItem()));

            Assert.That(RuleRunner.Run("DCOM_15", this.engineering), Is.Empty, "a component without functions is not checked");
        }

        [Test]
        [Breaks("DCOM_16")]
        public void Verify_that_an_interface_with_an_item_a_function_of_its_component_lacks_breaks_DCOM_16()
        {
            var implemented = this.AddInterface(this.AddItem());
            Implement(this.child, implemented);
            Allocate(this.child, this.first);

            var results = RuleRunner.Run("DCOM_16", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { implemented }));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new IAurigaElement[] { this.child }));
            });
        }

        [Test]
        [Meets("DCOM_16")]
        public void Verify_that_an_interface_whose_items_are_on_the_function_ports_meets_DCOM_16()
        {
            var item = this.AddItem();
            var provided = this.AddInterface(item);
            this.AddPort(this.child).ProvidedInterfaces.Add(provided);
            Allocate(this.child, this.first);
            this.AddInput(this.first).IncomingExchangeItems.Add(item);
            Use(this.parent, provided);

            Assert.That(RuleRunner.Run("DCOM_16", this.engineering), Is.Empty, "a component without functions is not checked");
        }

        [Test]
        [Breaks("DCOM_17")]
        public void Verify_that_a_function_port_with_an_item_no_interface_of_the_component_has_breaks_DCOM_17()
        {
            Allocate(this.child, this.first);
            var port = this.AddInput(this.first);
            port.IncomingExchangeItems.Add(this.AddItem());

            var results = RuleRunner.Run("DCOM_17", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { port }));
                Assert.That(results[0].Message, Is.EqualTo("Function Input Port 'in' has exchange items that none of the interfaces of Logical Component 'Child' has."));
            });
        }

        [Test]
        [Meets("DCOM_17")]
        public void Verify_that_a_function_port_with_the_items_of_an_interface_meets_DCOM_17()
        {
            var item = this.AddItem();
            Allocate(this.child, this.first);
            this.AddOutput(this.first).OutgoingExchangeItems.Add(item);
            Use(this.child, this.AddInterface(item));
            this.AddInput(this.second).IncomingExchangeItems.Add(this.AddItem());

            Assert.That(RuleRunner.Run("DCOM_17", this.engineering), Is.Empty, "a port of a function without a component is not checked");
        }

        [Test]
        [Breaks("DCOM_18")]
        public void Verify_that_a_provided_interface_no_sub_component_takes_over_breaks_DCOM_18()
        {
            this.AddPort(this.parent).ProvidedInterfaces.Add(this.AddInterface());

            Assert.That(RuleRunner.Run("DCOM_18", this.engineering).Select(result => result.Element), Is.EqualTo(new[] { this.parent }));
        }

        [Test]
        [Meets("DCOM_18")]
        public void Verify_that_a_provided_interface_a_sub_component_implements_meets_DCOM_18()
        {
            var provided = this.AddInterface();
            this.AddPort(this.parent).ProvidedInterfaces.Add(provided);
            Implement(this.child, provided);

            Assert.That(RuleRunner.Run("DCOM_18", this.engineering), Is.Empty);
        }

        [Test]
        [Breaks("DCOM_19")]
        public void Verify_that_a_required_interface_no_sub_component_takes_over_breaks_DCOM_19()
        {
            this.AddPort(this.parent).RequiredInterfaces.Add(this.AddInterface());

            Assert.That(RuleRunner.Run("DCOM_19", this.engineering).Select(result => result.Element), Is.EqualTo(new[] { this.parent }));
        }

        [Test]
        [Meets("DCOM_19")]
        public void Verify_that_a_required_interface_a_sub_component_uses_meets_DCOM_19()
        {
            var required = this.AddInterface();
            this.AddPort(this.parent).RequiredInterfaces.Add(required);
            Use(this.child, required);

            Assert.That(RuleRunner.Run("DCOM_19", this.engineering), Is.Empty);
        }

        [Test]
        [Breaks("DCOM_20")]
        public void Verify_that_an_exchange_of_a_function_with_sub_functions_breaks_DCOM_20()
        {
            var fromParent = this.Connect(this.rootFunction, this.first);
            var toParent = this.Connect(this.first, this.rootFunction);
            var both = this.Connect(this.rootFunction, this.rootFunction);

            var results = RuleRunner.Run("DCOM_20", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { fromParent, toParent, both }));
                Assert.That(results[0].Message, Is.EqualTo("The source Logical Function 'Root' of Functional Exchange 'Speed' has sub functions."));
                Assert.That(results[1].Message, Is.EqualTo("The target Logical Function 'Root' of Functional Exchange 'Speed' has sub functions."));
                Assert.That(results[2].Message, Is.EqualTo("The source Logical Function 'Root' and the target Logical Function 'Root' of Functional Exchange 'Speed' both have sub functions."));
                Assert.That(results[0].Severity, Is.EqualTo(Severity.Error));
            });
        }

        [Test]
        [Meets("DCOM_20")]
        public void Verify_that_an_exchange_between_leaf_functions_meets_DCOM_20()
        {
            this.Connect(this.first, this.second);

            Assert.That(RuleRunner.Run("DCOM_20", this.engineering), Is.Empty);
        }

        [Test]
        [Breaks("DCOM_21")]
        public void Verify_that_a_port_with_an_item_no_exchange_conveys_breaks_DCOM_21()
        {
            var item = this.AddItem();
            var exchange = this.Connect(this.first, this.second);
            ((FunctionOutputPort)exchange.Source).OutgoingExchangeItems.Add(item);
            var unconnected = this.AddInput(this.second);
            unconnected.IncomingExchangeItems.Add(item);

            var results = RuleRunner.Run("DCOM_21", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EquivalentTo(new IAurigaElement[] { exchange.Source, unconnected }));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new IAurigaElement[] { item }));
                Assert.That(results.Select(result => result.Message), Has.Member("Function Output Port 'out' has Exchange Item 'Item 1', which none of its functional exchanges conveys."));
            });
        }

        [Test]
        [Meets("DCOM_21")]
        public void Verify_that_a_port_whose_items_an_exchange_conveys_meets_DCOM_21()
        {
            var item = this.AddItem();
            var exchange = this.Connect(this.first, this.second, item);
            ((FunctionOutputPort)exchange.Source).OutgoingExchangeItems.Add(item);
            ((FunctionInputPort)exchange.Target).IncomingExchangeItems.Add(item);

            Assert.That(RuleRunner.Run("DCOM_21", this.engineering), Is.Empty);
        }

        [Test]
        [Breaks("DCOM_22")]
        public void Verify_that_a_port_and_an_exchange_with_other_items_break_DCOM_22()
        {
            var exchange = this.Connect(this.first, this.second, this.AddItem());
            ((FunctionInputPort)exchange.Target).IncomingExchangeItems.Add(exchange.ExchangedItems[0]);
            ((FunctionInputPort)exchange.Target).IncomingExchangeItems.Add(this.AddItem());

            Assert.That(RuleRunner.Run("DCOM_22", this.engineering).Select(result => result.Element), Is.EquivalentTo(new IAurigaElement[] { exchange.Source, exchange.Target }));
        }

        [Test]
        [Meets("DCOM_22")]
        public void Verify_that_a_port_and_an_exchange_with_the_same_items_meet_DCOM_22()
        {
            var item = this.AddItem();
            var exchange = this.Connect(this.first, this.second, item);
            ((FunctionOutputPort)exchange.Source).OutgoingExchangeItems.Add(item);
            ((FunctionInputPort)exchange.Target).IncomingExchangeItems.Add(item);
            this.AddInput(this.second).IncomingExchangeItems.Add(this.AddItem());

            Assert.That(RuleRunner.Run("DCOM_22", this.engineering), Is.Empty, "a port without an exchange is not checked");
        }

        [Test]
        [Breaks("DCOM_23")]
        public void Verify_that_an_exchange_from_a_function_to_itself_breaks_DCOM_23()
        {
            var loop = this.Connect(this.first, this.first);
            var direct = new FunctionalExchange { Id = "direct", Name = "Direct", Source = this.activity, Target = this.activity };
            this.rootActivity.OwnedFunctionalExchanges.Add(direct);

            var results = RuleRunner.Run("DCOM_23", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { direct, loop }));
                Assert.That(results[1].Message, Is.EqualTo("Functional Exchange 'Speed' starts and ends at Logical Function 'Measure'."));
            });
        }

        [Test]
        [Meets("DCOM_23")]
        public void Verify_that_an_exchange_between_two_functions_or_without_ends_meets_DCOM_23()
        {
            this.Connect(this.first, this.second);
            this.rootFunction.OwnedFunctionalExchanges.Add(new FunctionalExchange { Id = "loose", Name = "Loose" });

            Assert.That(RuleRunner.Run("DCOM_23", this.engineering), Is.Empty);
        }

        [Test]
        [Breaks("DC_CL_01")]
        public void Verify_that_a_communication_link_no_sub_component_has_breaks_DC_CL_01()
        {
            var item = this.AddItem();
            var link = AddLink(this.parent, CommunicationLinkKind.SEND, item);
            AddLink(this.child, CommunicationLinkKind.RECEIVE, item);

            var results = RuleRunner.Run("DC_CL_01", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { link }), "a link of the other direction does not count, and a component without parts is not checked");
                Assert.That(results[0].Message, Is.EqualTo("No sub component of Logical Component 'Parent' has a communication link like its link of the kind send to Exchange Item 'Item 1'."));
            });
        }

        [Test]
        [Meets("DC_CL_01")]
        public void Verify_that_a_communication_link_a_sub_component_has_too_meets_DC_CL_01()
        {
            var item = this.AddItem();
            AddLink(this.parent, CommunicationLinkKind.SEND, item);
            AddLink(this.child, CommunicationLinkKind.TRANSMIT, item);

            Assert.That(RuleRunner.Run("DC_CL_01", this.engineering), Is.Empty, "a link of the same direction counts");
        }

        [Test]
        [Breaks("DC_CL_02")]
        public void Verify_that_a_communication_link_the_parent_does_not_have_breaks_DC_CL_02()
        {
            var link = AddLink(this.child, CommunicationLinkKind.CONSUME, this.AddItem());

            var results = RuleRunner.Run("DC_CL_02", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { link }));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new IAurigaElement[] { this.parent }));
                Assert.That(results[0].Message, Is.EqualTo("The link of the kind consume from Logical Component 'Child' to Exchange Item 'Item 1' is missing on its parents: Logical Component 'Parent'."));
            });
        }

        [Test]
        [Meets("DC_CL_02")]
        public void Verify_that_a_communication_link_the_parent_has_too_meets_DC_CL_02()
        {
            var item = this.AddItem();
            AddLink(this.child, CommunicationLinkKind.CONSUME, item);
            AddLink(this.parent, CommunicationLinkKind.ACCESS, item);

            Assert.That(RuleRunner.Run("DC_CL_02", this.engineering), Is.Empty, "the system does not need the link");
        }

        [Test]
        [Breaks("DCOM_01")]
        [Breaks("DCOM_02")]
        [Breaks("DCOM_18")]
        [Breaks("DCOM_19")]
        public void Verify_that_an_interface_in_a_file_that_is_not_loaded_is_taken_over_by_no_sub_component()
        {
            var use = new InterfaceUse { Id = "use" };
            PointToUnloaded(use, nameof(InterfaceUse.UsedInterface));
            this.parent.OwnedInterfaceUses.Add(use);
            Use(this.child, this.AddInterface());

            var implementation = new InterfaceImplementation { Id = "implementation" };
            PointToUnloaded(implementation, nameof(InterfaceImplementation.ImplementedInterface));
            this.parent.OwnedInterfaceImplementations.Add(implementation);

            var port = this.AddPort(this.parent);
            AddUnloaded(port, nameof(ComponentPort.ProvidedInterfaces));
            AddUnloaded(port, nameof(ComponentPort.ProvidedInterfaces));
            AddUnloaded(port, nameof(ComponentPort.RequiredInterfaces));
            AddUnloaded(this.AddPort(this.child), nameof(ComponentPort.RequiredInterfaces));

            var used = RuleRunner.Run("DCOM_01", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(used.Select(result => result.Element), Is.EqualTo(new[] { this.parent }));
                Assert.That(used[0].Message, Is.EqualTo("None of the sub components of Logical Component 'Parent' takes over its used interface, which is in a file that is not loaded."));
                Assert.That(used[0].RelatedElements, Is.Empty);
                Assert.That(RuleRunner.Run("DCOM_02", this.engineering).Select(result => result.Element), Is.EqualTo(new[] { this.parent }));
                Assert.That(RuleRunner.Run("DCOM_18", this.engineering).Select(result => result.Element), Is.EqualTo(new[] { this.parent, this.parent }), "each reference is reported");
                Assert.That(RuleRunner.Run("DCOM_19", this.engineering).Select(result => result.Element), Is.EqualTo(new[] { this.parent }), "a component without parts is not checked");
            });
        }

        [Test]
        [Meets("DCOM_03")]
        public void Verify_that_leaf_functions_with_a_component_or_a_role_in_a_file_that_is_not_loaded_meet_DCOM_03()
        {
            var toComponent = new ComponentFunctionalAllocation { Id = "to component", TargetElement = this.first };
            PointToUnloaded(toComponent, nameof(ComponentFunctionalAllocation.SourceElement), nameof(LogicalComponent));
            this.child.OwnedFunctionalAllocation.Add(toComponent);

            var toFunction = new ComponentFunctionalAllocation { Id = "to function", TargetElement = this.second };
            PointToUnloaded(toFunction, nameof(ComponentFunctionalAllocation.SourceElement), nameof(LogicalFunction));
            this.child.OwnedFunctionalAllocation.Add(toFunction);

            var toRole = new ActivityAllocation { Id = "to role", TargetElement = this.activity };
            PointToUnloaded(toRole, nameof(ActivityAllocation.SourceElement), nameof(Role));
            this.role.OwnedActivityAllocations.Add(toRole);

            Assert.That(RuleRunner.Run("DCOM_03", this.engineering).Select(result => result.Element), Is.EqualTo(new[] { this.second }), "something that is not a component does not count");
        }

        [Test]
        [Breaks("DCOM_04")]
        public void Verify_that_an_activity_allocation_from_something_in_a_file_that_is_not_loaded_is_judged_by_its_class()
        {
            var fromRole = new ActivityAllocation { Id = "from role", TargetElement = this.activity };
            PointToUnloaded(fromRole, nameof(ActivityAllocation.SourceElement), nameof(Role));
            this.role.OwnedActivityAllocations.Add(fromRole);

            var fromEntity = new ActivityAllocation { Id = "from entity", TargetElement = this.activity };
            PointToUnloaded(fromEntity, nameof(ActivityAllocation.SourceElement), nameof(Entity));
            this.role.OwnedActivityAllocations.Add(fromEntity);

            Assert.That(RuleRunner.Run("DCOM_04", this.engineering), Is.Empty, "a role and an entity are accepted");

            var fromActivity = new ActivityAllocation { Id = "from activity", TargetElement = this.activity };
            PointToUnloaded(fromActivity, nameof(ActivityAllocation.SourceElement), nameof(OperationalActivity));
            this.role.OwnedActivityAllocations.Add(fromActivity);

            var results = RuleRunner.Run("DCOM_04", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.activity }));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new IAurigaElement[] { fromActivity }));
            });
        }

        [Test]
        [Breaks("DCOM_05")]
        public void Verify_that_participants_in_a_file_that_is_not_loaded_break_DCOM_05()
        {
            var capability = this.AddCapability();
            var typed = new Part { Id = "typed", Name = "Typed" };
            PointToUnloaded(typed, nameof(Part.AbstractType), nameof(LogicalComponent));
            var item = new Part { Id = "item", Name = "Item" };
            PointToUnloaded(item, nameof(Part.AbstractType), nameof(ExchangeItem));
            this.parent.OwnedFeatures.Add(typed);
            this.parent.OwnedFeatures.Add(item);

            var scenario = AddScenario(capability, typed, null!, null!, item, this.first);
            PointToUnloaded(scenario.OwnedInstanceRoles[1], nameof(InstanceRole.RepresentedInstance), nameof(LogicalFunction));
            PointToUnloaded(scenario.OwnedInstanceRoles[2], nameof(InstanceRole.RepresentedInstance), nameof(Part));

            var results = RuleRunner.Run("DCOM_05", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { scenario, scenario }), "an instance that is not a function is passed over, and an exchange item ends the check");
                Assert.That(results[0].Message, Is.EqualTo("The type of Part 'Typed', which is in a file that is not loaded, takes part in Scenario 'Start' but is not involved in Capability Realization 'Drive'."));
                Assert.That(results[1].Message, Is.EqualTo("A function in a file that is not loaded takes part in Scenario 'Start' but is not involved in Capability Realization 'Drive'."));
                Assert.That(results[1].RelatedElements, Is.EqualTo(new IAurigaElement[] { capability }));
            });
        }

        [Test]
        [Meets("DCOM_09")]
        public void Verify_that_an_interface_with_an_exchange_item_in_a_file_that_is_not_loaded_meets_DCOM_09()
        {
            this.AddUnloadedItem(this.AddInterface());

            Assert.That(RuleRunner.Run("DCOM_09", this.engineering), Is.Empty);
        }

        [Test]
        [Breaks("DCOM_10")]
        [Breaks("DCOM_14")]
        public void Verify_that_an_interface_of_the_system_in_a_file_that_is_not_loaded_breaks_DCOM_10_and_DCOM_14()
        {
            var use = new InterfaceUse { Id = "use" };
            PointToUnloaded(use, nameof(InterfaceUse.UsedInterface));
            this.vehicle.OwnedInterfaceUses.Add(use);

            var implementation = new InterfaceImplementation { Id = "implementation" };
            PointToUnloaded(implementation, nameof(InterfaceImplementation.ImplementedInterface));
            this.vehicle.OwnedInterfaceImplementations.Add(implementation);

            var used = RuleRunner.Run("DCOM_10", this.engineering);
            var implemented = RuleRunner.Run("DCOM_14", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(used.Select(result => result.Element), Is.EqualTo(new[] { this.vehicle }));
                Assert.That(used[0].Message, Is.EqualTo("System Component 'Vehicle' uses an interface in a file that is not loaded, which no logical component uses."));
                Assert.That(implemented.Select(result => result.Element), Is.EqualTo(new[] { this.vehicle }));
                Assert.That(implemented[0].Message, Is.EqualTo("System Component 'Vehicle' implements an interface in a file that is not loaded, which no logical component implements."));
            });
        }

        [Test]
        [Breaks("DCOM_11")]
        public void Verify_that_an_activity_with_sub_activities_allocated_to_something_in_a_file_that_is_not_loaded_breaks_DCOM_11()
        {
            var allocation = new ActivityAllocation { Id = "allocation", TargetElement = this.rootActivity };
            PointToUnloaded(allocation, nameof(ActivityAllocation.SourceElement), nameof(Role));
            this.role.OwnedActivityAllocations.Add(allocation);

            var results = RuleRunner.Run("DCOM_11", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.rootActivity }));
                Assert.That(results[0].Message, Is.EqualTo("Operational Activity 'Root activity' has sub functions and is allocated."));
            });
        }

        [Test]
        [Breaks("DCOM_13")]
        public void Verify_that_an_exchange_with_an_item_in_a_file_that_is_not_loaded_breaks_DCOM_13()
        {
            var exchange = this.Connect(this.first, this.second);
            AddUnloaded(exchange, nameof(FunctionalExchange.ExchangedItems));
            AddUnloaded(exchange.Source, nameof(FunctionOutputPort.OutgoingExchangeItems));
            AddUnloaded(exchange.Target, nameof(FunctionInputPort.IncomingExchangeItems));

            var results = RuleRunner.Run("DCOM_13", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { exchange }), "such an item of a port is not the same item");
                Assert.That(
                    results[0].Message,
                    Is.EqualTo("Functional Exchange 'Speed' conveys exchange items that its ports do not have: its source Function Output Port 'out' does not have an exchange item in a file that is not loaded; its target Function Input Port 'in' does not have an exchange item in a file that is not loaded."));
            });
        }

        [Test]
        [Breaks("DCOM_15")]
        public void Verify_that_items_and_functions_in_a_file_that_is_not_loaded_break_DCOM_15()
        {
            var allocation = new ComponentFunctionalAllocation { Id = "allocation", SourceElement = this.child };
            PointToUnloaded(allocation, nameof(ComponentFunctionalAllocation.TargetElement), nameof(LogicalFunction));
            this.child.OwnedFunctionalAllocation.Add(allocation);
            Implement(this.child, this.AddInterface(this.AddItem()));

            Allocate(this.parent, this.first);
            AddUnloaded(this.AddOutput(this.first), nameof(FunctionOutputPort.OutgoingExchangeItems));
            Implement(this.parent, this.AddUnloadedItem(this.AddInterface()));

            var results = RuleRunner.Run("DCOM_15", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.parent, this.parent, this.child }));
                Assert.That(results[0].Message, Does.StartWith("The function ports of the functions allocated to Logical Component 'Parent'"));
                Assert.That(results[1].Message, Does.StartWith("The interfaces of Logical Component 'Parent'"));
                Assert.That(results[2].Message, Does.StartWith("The interfaces of Logical Component 'Child'"), "a function that is not loaded is a function without ports");
            });
        }

        [Test]
        [Breaks("DCOM_16")]
        public void Verify_that_items_and_functions_in_a_file_that_is_not_loaded_break_DCOM_16()
        {
            var withUnloadedItem = this.AddInterface();
            this.AddUnloadedItem(withUnloadedItem);
            Implement(this.child, withUnloadedItem);
            Allocate(this.child, this.first);
            AddUnloaded(this.AddInput(this.first), nameof(FunctionInputPort.IncomingExchangeItems));

            var withItem = this.AddInterface(this.AddItem());
            Implement(this.parent, withItem);
            var empty = this.AddInterface();
            Implement(this.parent, empty);
            var allocation = new ComponentFunctionalAllocation { Id = "allocation", SourceElement = this.parent };
            PointToUnloaded(allocation, nameof(ComponentFunctionalAllocation.TargetElement), nameof(LogicalFunction));
            this.parent.OwnedFunctionalAllocation.Add(allocation);

            var results = RuleRunner.Run("DCOM_16", this.engineering);

            Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { withUnloadedItem, withItem }), "an interface without items is met by a function that is not loaded");
        }

        [Test]
        [Breaks("DCOM_17")]
        public void Verify_that_items_and_components_in_a_file_that_is_not_loaded_break_DCOM_17()
        {
            Allocate(this.child, this.first);
            var ofChild = this.AddInput(this.first);
            AddUnloaded(ofChild, nameof(FunctionInputPort.IncomingExchangeItems));
            Implement(this.child, this.AddUnloadedItem(this.AddInterface()));

            var allocation = new ComponentFunctionalAllocation { Id = "allocation", TargetElement = this.second };
            PointToUnloaded(allocation, nameof(ComponentFunctionalAllocation.SourceElement), nameof(LogicalComponent));
            this.parent.OwnedFunctionalAllocation.Add(allocation);
            var ofUnloaded = this.AddOutput(this.second);
            ofUnloaded.OutgoingExchangeItems.Add(this.AddItem());

            var results = RuleRunner.Run("DCOM_17", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EquivalentTo(new IAurigaElement[] { ofChild, ofUnloaded }));
                Assert.That(results.Single(result => ReferenceEquals(result.Element, ofUnloaded)).Message, Is.EqualTo("Function Output Port 'out' has exchange items that none of the interfaces of a component in a file that is not loaded has."));
            });

            PointToUnloaded(allocation, nameof(ComponentFunctionalAllocation.SourceElement), nameof(LogicalFunction));

            Assert.That(RuleRunner.Run("DCOM_17", this.engineering).Select(result => result.Element), Is.EqualTo(new[] { ofChild }), "the check of Capella fails on something that is not a component");
        }

        [Test]
        [Breaks("DCOM_20")]
        public void Verify_that_an_exchange_from_a_function_in_a_file_that_is_not_loaded_to_a_function_with_sub_functions_breaks_DCOM_20()
        {
            var toParent = new FunctionalExchange { Id = "to parent", Name = "Speed", Target = this.rootFunction };
            PointToUnloaded(toParent, nameof(FunctionalExchange.Source), nameof(LogicalFunction));
            var toLeaf = new FunctionalExchange { Id = "to leaf", Name = "Speed", Target = this.first };
            PointToUnloaded(toLeaf, nameof(FunctionalExchange.Source), nameof(LogicalFunction));
            var fromPort = new FunctionalExchange { Id = "from port", Name = "Speed", Target = this.rootFunction };
            PointToUnloaded(fromPort, nameof(FunctionalExchange.Source), nameof(FunctionOutputPort));
            this.rootFunction.OwnedFunctionalExchanges.Add(toParent);
            this.rootFunction.OwnedFunctionalExchanges.Add(toLeaf);
            this.rootFunction.OwnedFunctionalExchanges.Add(fromPort);

            var results = RuleRunner.Run("DCOM_20", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { toParent }), "a port that is not loaded is in no function");
                Assert.That(results[0].Message, Is.EqualTo("The target Logical Function 'Root' of Functional Exchange 'Speed' has sub functions."));
            });
        }

        [Test]
        [Breaks("DCOM_21")]
        [Breaks("DCOM_22")]
        public void Verify_that_an_item_in_a_file_that_is_not_loaded_is_conveyed_by_no_exchange()
        {
            var exchange = this.Connect(this.first, this.second);
            AddUnloaded(exchange, nameof(FunctionalExchange.ExchangedItems));
            AddUnloaded(exchange.Source, nameof(FunctionOutputPort.OutgoingExchangeItems));

            var unused = RuleRunner.Run("DCOM_21", this.engineering);
            var different = RuleRunner.Run("DCOM_22", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(unused.Select(result => result.Element), Is.EqualTo(new[] { exchange.Source }));
                Assert.That(unused[0].Message, Is.EqualTo("Function Output Port 'out' has an exchange item in a file that is not loaded, which none of its functional exchanges conveys."));
                Assert.That(different.Select(result => result.Element), Is.EquivalentTo(new[] { exchange.Source, exchange.Target }), "the item of the port and the item of the exchange are not the same");
            });
        }

        [Test]
        [Breaks("DC_CL_01")]
        [Breaks("DC_CL_02")]
        public void Verify_that_an_exchange_item_in_a_file_that_is_not_loaded_is_on_no_other_communication_link()
        {
            var ofParent = AddLink(this.parent, CommunicationLinkKind.SEND, null!);
            PointToUnloaded(ofParent, nameof(CommunicationLink.ExchangeItem));
            var ofChild = AddLink(this.child, CommunicationLinkKind.SEND, null!);
            PointToUnloaded(ofChild, nameof(CommunicationLink.ExchangeItem));

            var delegated = RuleRunner.Run("DC_CL_01", this.engineering);
            var defined = RuleRunner.Run("DC_CL_02", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(delegated.Select(result => result.Element), Is.EqualTo(new[] { ofParent }));
                Assert.That(delegated[0].Message, Is.EqualTo("No sub component of Logical Component 'Parent' has a communication link like its link of the kind send to an exchange item in a file that is not loaded."));
                Assert.That(defined.Select(result => result.Element), Is.EqualTo(new[] { ofChild }));
            });
        }

        [Test]
        [Breaks("DC_CL_01")]
        public void Verify_that_a_sub_component_in_a_file_that_is_not_loaded_has_no_communication_link()
        {
            var link = AddLink(this.child, CommunicationLinkKind.SEND, this.AddItem());
            var part = new Part { Id = "part" };
            PointToUnloaded(part, nameof(Part.AbstractType), nameof(LogicalComponent));
            this.child.OwnedFeatures.Add(part);

            Assert.That(RuleRunner.Run("DC_CL_01", this.engineering).Select(result => result.Element), Is.EqualTo(new[] { link }));
        }

        /// <summary>
        /// Makes a single reference lead to an element of a file that is not loaded.
        /// </summary>
        /// <param name="owner">the element that has the reference</param>
        /// <param name="propertyName">the name of the reference property</param>
        /// <param name="typeName">the name of the class the file gives for the element, when it gives one</param>
        private static void PointToUnloaded(IAurigaElement owner, string propertyName, string? typeName = null)
        {
            var identifier = "other.capella#" + propertyName;

            owner.SingleValueReferencePropertyIdentifiers[propertyName] = identifier;

            if (typeName != null)
            {
                owner.ReferenceTypes[identifier] = new ReferenceType("type", "http://www.polarsys.org/capella/core/type/7.0.0", typeName);
            }
        }

        /// <summary>
        /// Adds a reference to an element of a file that is not loaded to a list of references.
        /// </summary>
        /// <param name="owner">the element that has the references</param>
        /// <param name="propertyName">the name of the reference property</param>
        private static void AddUnloaded(IAurigaElement owner, string propertyName)
        {
            if (!owner.MultiValueReferencePropertyIdentifiers.TryGetValue(propertyName, out var identifiers))
            {
                identifiers = new System.Collections.Generic.List<string>();
                owner.MultiValueReferencePropertyIdentifiers[propertyName] = identifiers;
            }

            identifiers.Add($"other.capella#{propertyName}{identifiers.Count}");
        }

        /// <summary>
        /// Gives an interface an exchange item of a file that is not loaded.
        /// </summary>
        /// <param name="element">the interface</param>
        /// <returns>the interface</returns>
        private Interface AddUnloadedItem(Interface element)
        {
            var allocation = new ExchangeItemAllocation { Id = "allocation" + this.counter++ };
            PointToUnloaded(allocation, nameof(ExchangeItemAllocation.AllocatedItem));
            element.OwnedExchangeItemAllocations.Add(allocation);

            return element;
        }

        /// <summary>
        /// Lets a component use an interface.
        /// </summary>
        private static void Use(IComponent component, Interface used)
        {
            component.OwnedInterfaceUses.Add(new InterfaceUse { Id = $"use {component.OwnedInterfaceUses.Count} of {component.Id}", UsedInterface = used });
        }

        /// <summary>
        /// Lets a component implement an interface.
        /// </summary>
        private static void Implement(IComponent component, Interface implemented)
        {
            component.OwnedInterfaceImplementations.Add(new InterfaceImplementation { Id = $"implementation {component.OwnedInterfaceImplementations.Count} of {component.Id}", ImplementedInterface = implemented });
        }

        /// <summary>
        /// Allocates a function to a component.
        /// </summary>
        private static void Allocate(LogicalComponent component, LogicalFunction function)
        {
            component.OwnedFunctionalAllocation.Add(new ComponentFunctionalAllocation { Id = $"allocation of {function.Id}", SourceElement = component, TargetElement = function });
        }

        /// <summary>
        /// Gives a component a communication link to an exchange item.
        /// </summary>
        private static CommunicationLink AddLink(LogicalComponent component, CommunicationLinkKind kind, ExchangeItem item)
        {
            var link = new CommunicationLink { Id = $"link {component.OwnedCommunicationLinks.Count} of {component.Id}", Kind = kind, ExchangeItem = item };
            component.OwnedCommunicationLinks.Add(link);

            return link;
        }

        /// <summary>
        /// Adds a scenario to a capability, with an instance role for each of the given instances.
        /// </summary>
        private static Scenario AddScenario(CapabilityRealization capability, params IAbstractInstance[] instances)
        {
            var scenario = new Scenario { Id = "scenario" + capability.OwnedScenarios.Count, Name = "Start" };

            foreach (var instance in instances)
            {
                scenario.OwnedInstanceRoles.Add(new InstanceRole { Id = $"role {scenario.OwnedInstanceRoles.Count} of {scenario.Id}", RepresentedInstance = instance });
            }

            capability.OwnedScenarios.Add(scenario);

            return scenario;
        }

        /// <summary>
        /// Adds an interface to the logical architecture, with the given exchange items.
        /// </summary>
        private Interface AddInterface(params ExchangeItem[] items)
        {
            var added = new Interface { Id = "interface" + this.counter++, Name = "Commands" };

            foreach (var item in items)
            {
                added.OwnedExchangeItemAllocations.Add(new ExchangeItemAllocation { Id = "allocation" + this.counter++, AllocatedItem = item });
            }

            this.logical.OwnedInterfacePkg.OwnedInterfaces.Add(added);

            return added;
        }

        /// <summary>
        /// Adds an exchange item to the logical architecture.
        /// </summary>
        private ExchangeItem AddItem()
        {
            var item = new ExchangeItem { Id = "item" + this.counter++, Name = "Item " + (this.logical.OwnedInterfacePkg.OwnedExchangeItems.Count + 1) };
            this.logical.OwnedInterfacePkg.OwnedExchangeItems.Add(item);

            return item;
        }

        /// <summary>
        /// Adds a capability realization to the logical architecture.
        /// </summary>
        private CapabilityRealization AddCapability()
        {
            var capability = new CapabilityRealization { Id = "capability" + this.counter++, Name = "Drive" };
            ((CapabilityRealizationPkg)this.logical.OwnedAbstractCapabilityPkg).OwnedCapabilityRealizations.Add(capability);

            return capability;
        }

        /// <summary>
        /// Gives a component a component port.
        /// </summary>
        private ComponentPort AddPort(LogicalComponent component)
        {
            var port = new ComponentPort { Id = "port" + this.counter++, Name = "port" };
            component.OwnedFeatures.Add(port);

            return port;
        }

        /// <summary>
        /// Gives a function an input port.
        /// </summary>
        private FunctionInputPort AddInput(IAbstractFunction function)
        {
            var port = new FunctionInputPort { Id = "input" + this.counter++, Name = "in" };
            function.Inputs.Add(port);

            return port;
        }

        /// <summary>
        /// Gives a function an output port.
        /// </summary>
        private FunctionOutputPort AddOutput(IAbstractFunction function)
        {
            var port = new FunctionOutputPort { Id = "output" + this.counter++, Name = "out" };
            function.Outputs.Add(port);

            return port;
        }

        /// <summary>
        /// Adds a functional exchange between new ports of two functions, that conveys the given exchange
        /// items.
        /// </summary>
        private FunctionalExchange Connect(IAbstractFunction source, IAbstractFunction target, params ExchangeItem[] items)
        {
            var exchange = new FunctionalExchange { Id = "exchange" + this.counter++, Name = "Speed", Source = this.AddOutput(source), Target = this.AddInput(target) };
            exchange.ExchangedItems.AddRange(items);
            this.rootFunction.OwnedFunctionalExchanges.Add(exchange);

            return exchange;
        }
    }

    /// <summary>
    /// Helpers for the models of the tests.
    /// </summary>
    internal static class CompletenessTestExtensions
    {
        /// <summary>
        /// The part in a component that has another component as its type.
        /// </summary>
        /// <param name="component">the type of the part</param>
        /// <param name="owner">the component that owns the part</param>
        /// <returns>the part</returns>
        internal static Part QueryRepresentingPart(this IComponent component, IComponent owner)
        {
            return owner.OwnedFeatures.OfType<Part>().Single(part => ReferenceEquals(part.AbstractType, component));
        }
    }
}
