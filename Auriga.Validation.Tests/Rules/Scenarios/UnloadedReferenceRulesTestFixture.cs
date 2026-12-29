// ------------------------------------------------------------------------------------------------
// <copyright file="UnloadedReferenceRulesTestFixture.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Tests.Rules.Scenarios
{
    using System.Collections.Generic;
    using System.Linq;

    using Auriga.Core;
    using Auriga.Model.Capellacommon;
    using Auriga.Model.Cs;
    using Auriga.Model.Fa;
    using Auriga.Model.Information;
    using Auriga.Model.Information.Communication;
    using Auriga.Model.Interaction;
    using Auriga.Model.La;
    using Auriga.Model.Modellingcore;

    using NUnit.Framework;

    /// <summary>
    /// Tests the checks of the category <c>design/well-formedness/scenarios</c> on references that lead to an
    /// element of a file that is not loaded. Capella keeps an empty element of the class the file names for
    /// such a reference, and the checks give the outcome its rules give for that element.
    /// </summary>
    [TestFixture]
    public class UnloadedReferenceRulesTestFixture
    {
        private ScenarioModel model = null!;

        [SetUp]
        public void SetUp()
        {
            this.model = new ScenarioModel(ScenarioKind.DATA_FLOW);
        }

        [Test]
        [Meets("DWF_DS_01")]
        public void Verify_that_an_interaction_use_of_a_scenario_that_is_not_loaded_meets_DWF_DS_01()
        {
            var use = new InteractionUse { Id = "use", Name = "Reuse" };
            PointToUnloaded(use, nameof(IInteractionUse.ReferencedScenario), "Scenario");
            this.model.Scenario.OwnedTimeLapses.Add(use);

            Assert.That(RuleRunner.Run("DWF_DS_01", this.model.Architecture), Is.Empty);
        }

        [Test]
        [Breaks("DWF_DS_02")]
        public void Verify_that_an_instance_that_is_not_loaded_has_no_type_and_breaks_DWF_DS_02()
        {
            var role = this.AddRoleOfUnloaded("Part");

            var results = RuleRunner.Run("DWF_DS_02", this.model.Architecture);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { role }));
                Assert.That(results[0].Message, Is.EqualTo("Instance Role 'Elsewhere' stands for an instance of a file that is not loaded, which has no type."));
                Assert.That(results[0].RelatedElements, Is.Empty);
            });
        }

        [Test]
        [Meets("DWF_DS_02")]
        public void Verify_that_a_type_and_a_function_that_are_not_loaded_meet_DWF_DS_02()
        {
            this.UnloadTypeOf(this.model.SenderPart);

            Assert.That(RuleRunner.Run("DWF_DS_02", this.model.Architecture), Is.Empty);

            // a function of a file that is not loaded is a function, and a part of such a file is not
            this.model.Scenario.Kind = ScenarioKind.FUNCTIONAL;
            this.model.Scenario.OwnedInstanceRoles.Clear();
            this.AddRoleOfUnloaded("LogicalFunction");

            Assert.That(RuleRunner.Run("DWF_DS_02", this.model.Architecture), Is.Empty);

            var part = this.AddRoleOfUnloaded("Part");

            Assert.That(RuleRunner.Run("DWF_DS_02", this.model.Architecture).Select(result => result.Element), Is.EqualTo(new[] { part }));
        }

        [Test]
        [Breaks("DCOM_24")]
        public void Verify_that_an_allocation_that_is_not_loaded_counts_for_an_item_and_breaks_DCOM_24()
        {
            var message = this.AddMessageOfUnloaded("Command", "ExchangeItemAllocation");

            var results = RuleRunner.Run("DCOM_24", this.model.Architecture);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { message }));
                Assert.That(results[0].Message, Is.EqualTo("Sequence Message 'Command' carries no exchange item, while the exchange item allocation of a file that is not loaded that it invokes has exchange items."));
            });
        }

        [Test]
        [Breaks("DCOM_24")]
        public void Verify_that_an_exchange_with_an_item_that_is_not_loaded_breaks_DCOM_24()
        {
            var exchange = this.model.AddFunctionalExchange("Speed", this.model.SenderFunction, this.model.ReceiverFunction);
            AddUnloaded(exchange, nameof(IFunctionalExchange.ExchangedItems), "ExchangeItem");
            var message = this.model.AddMessage("Speed", MessageKind.ASYNCHRONOUS_CALL, exchange);

            Assert.That(RuleRunner.Run("DCOM_24", this.model.Architecture).Select(result => result.Element), Is.EqualTo(new[] { message }));
        }

        [Test]
        [Meets("DCOM_24")]
        public void Verify_that_an_item_or_an_exchange_that_is_not_loaded_meets_DCOM_24()
        {
            var exchange = this.model.AddFunctionalExchange("Speed", this.model.SenderFunction, this.model.ReceiverFunction);
            exchange.ExchangedItems.Add(new ExchangeItem { Id = "speed", Name = "Speed" });

            // an item of a file that is not loaded is an item of the message
            AddUnloaded(this.model.AddMessage("Speed", MessageKind.ASYNCHRONOUS_CALL, exchange), nameof(ISequenceMessage.ExchangedItems), "ExchangeItem");

            // an exchange of a file that is not loaded has no item
            this.AddMessageOfUnloaded("Elsewhere", "FunctionalExchange");
            this.AddMessageOfUnloaded("Elsewhere too", "ComponentExchange");

            Assert.That(RuleRunner.Run("DCOM_24", this.model.Architecture), Is.Empty);
        }

        [Test]
        [Meets("DWF_DS_03")]
        public void Verify_that_an_operation_that_is_not_loaded_meets_DWF_DS_03_and_DWF_DS_07()
        {
            this.model.Scenario.Kind = ScenarioKind.INTERFACE;
            this.AddMessageOfUnloaded("Command", "ExchangeItemAllocation");

            Assert.Multiple(() =>
            {
                Assert.That(RuleRunner.Run("DWF_DS_03", this.model.Architecture), Is.Empty);
                Assert.That(RuleRunner.Run("DWF_DS_07", this.model.Architecture), Is.Empty);
            });
        }

        [Test]
        [Meets("DWF_DS_07")]
        public void Verify_that_a_message_with_an_operation_that_is_not_loaded_meets_DWF_DS_07()
        {
            this.AddMessageOfUnloaded("Speed", "FunctionalExchange");

            Assert.That(RuleRunner.Run("DWF_DS_07", this.model.Architecture), Is.Empty);
        }

        [Test]
        [Breaks("DWF_DS_04")]
        public void Verify_that_an_operation_or_a_component_that_is_not_loaded_breaks_DWF_DS_04()
        {
            this.model.Scenario.Kind = ScenarioKind.INTERFACE;
            var message = this.AddMessageOfUnloaded("Command", "ExchangeItemAllocation");

            var results = RuleRunner.Run("DWF_DS_04", this.model.Architecture);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { message }));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new IAurigaElement[] { this.model.Scenario, this.model.Sender, this.model.Receiver }));
            });

            // a component of a file that is not loaded has no interface, whatever the operation
            this.model.Scenario.OwnedMessages.Clear();
            var used = this.AddUsedAndProvidedOperation(out _);
            this.UnloadTypeOf(this.model.ReceiverPart);

            results = RuleRunner.Run("DWF_DS_04", this.model.Architecture);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { used }));
                Assert.That(results[0].Message, Is.EqualTo("The operation of Sequence Message 'Command' in Scenario 'Start' is not in an interface that a component of a file that is not loaded implements or provides and that Logical Component 'Sender' uses or requires."));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new IAurigaElement[] { this.model.Scenario, this.model.Sender }));
            });
        }

        [Test]
        [Meets("DWF_DS_04")]
        public void Verify_that_an_allocation_of_an_item_that_is_not_loaded_in_a_used_and_provided_interface_meets_DWF_DS_04()
        {
            this.model.Scenario.Kind = ScenarioKind.INTERFACE;
            this.AddUsedAndProvidedOperation(out var allocation);
            allocation.AllocatedItem = null!;
            PointToUnloaded(allocation, nameof(IExchangeItemAllocation.AllocatedItem), "ExchangeItem");

            Assert.That(RuleRunner.Run("DWF_DS_04", this.model.Architecture), Is.Empty);

            // a type that is not a component, also one that is not loaded, cannot be compared: nothing is reported
            this.model.Scenario.OwnedMessages.Clear();
            this.AddMessageOfUnloaded("Elsewhere", "ExchangeItemAllocation");
            this.model.ReceiverPart.AbstractType = null!;
            PointToUnloaded(this.model.ReceiverPart, nameof(IAbstractTypedElement.AbstractType), "Class");

            Assert.That(RuleRunner.Run("DWF_DS_04", this.model.Architecture), Is.Empty);
        }

        [Test]
        [Breaks("DWF_DS_05")]
        public void Verify_that_a_component_that_is_not_loaded_is_no_other_component_and_breaks_DWF_DS_05()
        {
            var upper = this.AddRefinedMessage(out var lower);
            var other = new Part { Id = "otherPart", Name = "Other" };
            this.model.Components.OwnedParts.Add(other);
            this.UnloadTypeOf(other);
            lower.SendingEnd.CoveredInstanceRoles.Clear();
            lower.SendingEnd.CoveredInstanceRoles.Add(this.model.AddRole(other, (Scenario)lower.Container!));

            var results = RuleRunner.Run("DWF_DS_05", this.model.Architecture);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { lower }));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new[] { upper }));
            });

            // also not the component of another part of which the type is not loaded
            this.UnloadTypeOf(this.model.SenderPart);

            Assert.That(RuleRunner.Run("DWF_DS_05", this.model.Architecture).Select(result => result.Element), Is.EqualTo(new[] { lower }));
        }

        [Test]
        [Meets("DWF_DS_05")]
        public void Verify_that_two_messages_on_a_part_of_a_component_that_is_not_loaded_meet_DWF_DS_05()
        {
            this.AddRefinedMessage(out _);
            this.UnloadTypeOf(this.model.SenderPart);

            Assert.That(RuleRunner.Run("DWF_DS_05", this.model.Architecture), Is.Empty);

            // a type that is not a component, also one that is not loaded, cannot be compared: nothing is reported
            PointToUnloaded(this.model.SenderPart, nameof(IAbstractTypedElement.AbstractType), "Class");

            Assert.That(RuleRunner.Run("DWF_DS_05", this.model.Architecture), Is.Empty);
        }

        [Test]
        [Breaks("DWF_DS_06")]
        public void Verify_that_an_operation_that_is_not_loaded_is_no_other_operation_and_breaks_DWF_DS_06()
        {
            this.AddRefinedMessage(out var lower);
            var sent = (EventSentOperation)lower.SendingEnd.Event;
            sent.Operation = null!;
            PointToUnloaded(sent, nameof(IEventSentOperation.Operation), "ExchangeItemAllocation");

            var results = RuleRunner.Run("DWF_DS_06", this.model.Architecture);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { lower }));
                Assert.That(results[0].Message, Is.EqualTo("Sequence Message 'Lower' does not invoke the operation of Sequence Message 'Upper' that it refines."));
            });
        }

        [Test]
        [Meets("DWF_DS_06")]
        public void Verify_that_two_messages_with_the_same_event_of_an_operation_that_is_not_loaded_meet_DWF_DS_06()
        {
            var upper = this.AddRefinedMessage(out var lower);
            var sent = (EventSentOperation)upper.SendingEnd.Event;
            sent.Operation = null!;
            PointToUnloaded(sent, nameof(IEventSentOperation.Operation), "ExchangeItemAllocation");
            lower.SendingEnd.Event = sent;

            Assert.That(RuleRunner.Run("DWF_DS_06", this.model.Architecture), Is.Empty);
        }

        [Test]
        [Breaks("DWF_DS_09")]
        public void Verify_that_items_that_are_not_loaded_or_of_an_operation_that_is_not_loaded_break_DWF_DS_09()
        {
            var item = new ExchangeItem { Id = "speed", Name = "Speed" };
            var exchange = this.model.AddFunctionalExchange("Speed", this.model.SenderFunction, this.model.ReceiverFunction);
            exchange.ExchangedItems.Add(item);
            AddUnloaded(exchange, nameof(IFunctionalExchange.ExchangedItems), "ExchangeItem");

            var loaded = this.model.AddMessage("Speed", MessageKind.ASYNCHRONOUS_CALL, exchange);
            loaded.ExchangedItems.Add(item);
            AddUnloaded(loaded, nameof(ISequenceMessage.ExchangedItems), "ExchangeItem");

            var unloaded = this.AddMessageOfUnloaded("Elsewhere", "FunctionalExchange");
            unloaded.ExchangedItems.Add(item);

            var results = RuleRunner.Run("DWF_DS_09", this.model.Architecture);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { loaded, unloaded }));
                Assert.That(results[0].Message, Is.EqualTo("Sequence Message 'Speed' carries exchange items that the operation it invokes does not have: an exchange item of a file that is not loaded."));
                Assert.That(results[0].RelatedElements, Is.Empty);
                Assert.That(results[1].Message, Is.EqualTo("Sequence Message 'Elsewhere' carries exchange items that the operation it invokes does not have: Exchange Item 'Speed'."));
                Assert.That(results[1].RelatedElements, Is.EqualTo(new[] { item }));
            });
        }

        [Test]
        [Breaks("DWF_DS_12")]
        public void Verify_that_an_operation_or_an_item_that_is_not_loaded_has_no_name_and_breaks_DWF_DS_12()
        {
            var exchange = this.AddMessageOfUnloaded("Speed", "FunctionalExchange");

            this.model.AddInterface("Command", ExchangeMechanism.OPERATION, out var allocation);
            allocation.AllocatedItem = null!;
            PointToUnloaded(allocation, nameof(IExchangeItemAllocation.AllocatedItem), "ExchangeItem");
            var item = this.model.AddMessage("Command", MessageKind.UNSET, allocation);

            var results = RuleRunner.Run("DWF_DS_12", this.model.Architecture);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { exchange, item }));
                Assert.That(results[0].Message, Is.EqualTo("Sequence Message 'Speed' does not have the name of the operation it invokes, which is in a file that is not loaded and so has no name."));
            });
        }

        [Test]
        [Meets("DWF_DS_12")]
        public void Verify_that_an_allocation_that_is_not_loaded_and_a_message_without_a_name_meet_DWF_DS_12()
        {
            // an allocation of a file that is not loaded has no exchange item to take the name of
            this.AddMessageOfUnloaded("Command", "ExchangeItemAllocation");

            // no name is the name of an operation of a file that is not loaded
            this.AddMessageOfUnloaded("Speed", "FunctionalExchange").Name = null!;

            Assert.That(RuleRunner.Run("DWF_DS_12", this.model.Architecture), Is.Empty);
        }

        [Test]
        [Breaks("DWF_DS_15")]
        public void Verify_that_a_read_of_an_item_that_is_not_loaded_outside_an_execution_breaks_DWF_DS_15()
        {
            this.model.Scenario.Kind = ScenarioKind.INTERFACE;

            this.model.AddInterface("Position", ExchangeMechanism.SHARED_DATA, out var allocation);
            allocation.ReceiveProtocol = CommunicationLinkProtocol.READ;

            var instance = new ExchangeItemInstance { Id = "instance", Name = "Position" };
            PointToUnloaded(instance, nameof(IAbstractTypedElement.AbstractType), "ExchangeItem");
            this.model.Sender.OwnedFeatures.Add(instance);
            var data = this.model.AddRole(instance);

            var read = this.model.AddMessage("Read", MessageKind.SYNCHRONOUS_CALL, allocation, this.model.ReceiverRole, data);
            this.model.AddExecution(read.ReceivingEnd, this.model.AddExecutionEnd(data));

            var results = RuleRunner.Run("DWF_DS_15", this.model.Architecture);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { read }));
                Assert.That(results[0].Message, Is.EqualTo("Sequence Message 'Read' between Logical Component 'Receiver' and an element of a file that is not loaded reads shared data outside an execution that a message that writes shared data started."));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new[] { this.model.Receiver }));
            });
        }

        [Test]
        [Meets("DWF_DS_15")]
        public void Verify_that_a_message_to_an_instance_that_is_not_loaded_meets_DWF_DS_15()
        {
            this.model.Scenario.Kind = ScenarioKind.INTERFACE;

            this.model.AddInterface("Position", ExchangeMechanism.SHARED_DATA, out var allocation);
            allocation.ReceiveProtocol = CommunicationLinkProtocol.READ;

            // an instance of an exchange item of a file that is not loaded has no exchange item
            var data = this.AddRoleOfUnloaded("ExchangeItemInstance");
            var read = this.model.AddMessage("Read", MessageKind.SYNCHRONOUS_CALL, allocation, this.model.ReceiverRole, data);
            this.model.AddExecution(read.ReceivingEnd, this.model.AddExecutionEnd(data));

            Assert.That(RuleRunner.Run("DWF_DS_15", this.model.Architecture), Is.Empty);
        }

        [Test]
        [Breaks("DWF_DS_16")]
        public void Verify_that_a_type_that_is_not_loaded_is_another_component_for_DWF_DS_16()
        {
            var child = this.AddDecomposedChild(out var upper);
            var other = new Part { Id = "otherPart", Name = "Other" };
            this.model.Components.OwnedParts.Add(other);
            this.UnloadTypeOf(other);
            this.model.AddRole(other, upper);

            Assert.That(RuleRunner.Run("DWF_DS_16", this.model.Architecture).Select(result => result.Element), Is.EqualTo(new[] { child }));
        }

        [Test]
        [Meets("DWF_DS_16")]
        public void Verify_that_nothing_is_reported_for_DWF_DS_16_when_an_instance_is_not_loaded()
        {
            this.AddDecomposedChild(out var upper);
            var role = new InstanceRole { Id = "elsewhere", Name = "Elsewhere" };
            PointToUnloaded(role, nameof(IInstanceRole.RepresentedInstance), "Part");
            upper.OwnedInstanceRoles.Add(role);

            Assert.That(RuleRunner.Run("DWF_DS_16", this.model.Architecture), Is.Empty);
        }

        [Test]
        [Breaks("DWF_DS_18")]
        public void Verify_that_an_operation_that_is_not_loaded_breaks_DWF_DS_18()
        {
            var component = this.AddMessageOfUnloaded("Elsewhere", "ComponentExchange");
            var functional = this.AddMessageOfUnloaded("Elsewhere too", "FunctionalExchange");
            var allocation = this.AddMessageOfUnloaded("Command", "ExchangeItemAllocation");

            var results = RuleRunner.Run("DWF_DS_18", this.model.Architecture);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { component, functional, allocation }));
                Assert.That(results[0].Message, Is.EqualTo("Sequence Message 'Elsewhere' in Scenario 'Start' invokes an operation of a file that is not loaded, which is not an exchange from the component of its sender to the component of its receiver."));
                Assert.That(results[1].Message, Is.EqualTo("Sequence Message 'Elsewhere too' in Scenario 'Start' invokes an operation of a file that is not loaded, which is not an exchange from a function of its sender to a function of its receiver."));
                Assert.That(results[2].Message, Is.EqualTo("Sequence Message 'Command' in Scenario 'Start' invokes an operation of a file that is not loaded, which is neither a functional exchange nor a component exchange."));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new[] { this.model.Scenario }));
            });
        }

        [Test]
        [Breaks("DWF_DS_18")]
        public void Verify_that_a_component_that_is_not_loaded_has_no_exchange_and_breaks_DWF_DS_18()
        {
            var exchange = this.model.AddComponentExchange("Speed", this.model.Sender, this.model.Receiver);
            var message = this.model.AddMessage("Speed", MessageKind.ASYNCHRONOUS_CALL, exchange);
            this.UnloadTypeOf(this.model.SenderPart);

            Assert.That(RuleRunner.Run("DWF_DS_18", this.model.Architecture).Select(result => result.Element), Is.EqualTo(new[] { message }));
        }

        [Test]
        [Meets("DWF_DS_18")]
        public void Verify_that_an_instance_that_is_not_loaded_has_no_component_and_meets_DWF_DS_18()
        {
            var exchange = this.model.AddComponentExchange("Speed", this.model.Sender, this.model.Receiver);
            this.model.AddMessage("Speed", MessageKind.ASYNCHRONOUS_CALL, exchange, this.AddRoleOfUnloaded("Part"));

            Assert.That(RuleRunner.Run("DWF_DS_18", this.model.Architecture), Is.Empty);

            // a type that is not a component, also one that is not loaded, cannot be compared: nothing is reported
            this.model.ReceiverPart.AbstractType = null!;
            PointToUnloaded(this.model.ReceiverPart, nameof(IAbstractTypedElement.AbstractType), "Class");

            Assert.That(RuleRunner.Run("DWF_DS_18", this.model.Architecture), Is.Empty);
        }

        [Test]
        [Breaks("DWF_DS_19")]
        public void Verify_that_an_exchange_or_a_function_that_is_not_loaded_breaks_DWF_DS_19()
        {
            var sender = this.model.AddRole(this.model.SenderFunction);
            var receiver = this.model.AddRole(this.model.ReceiverFunction);
            var elsewhere = this.AddRoleOfUnloaded("LogicalFunction");
            var exchange = this.model.AddFunctionalExchange("Speed", this.model.SenderFunction, this.model.ReceiverFunction);

            var unloadedExchange = this.AddMessageOfUnloaded("Elsewhere", "FunctionalExchange", sender, receiver);
            var unloadedFunction = this.model.AddMessage("Speed", MessageKind.ASYNCHRONOUS_CALL, exchange, sender, elsewhere);
            var unloadedOther = this.AddMessageOfUnloaded("Command", "ComponentExchange", sender, receiver);

            var results = RuleRunner.Run("DWF_DS_19", this.model.Architecture);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { unloadedExchange, unloadedFunction, unloadedOther }));
                Assert.That(results[0].Message, Is.EqualTo("Sequence Message 'Elsewhere' in Scenario 'Start' invokes an operation of a file that is not loaded, which does not go from Logical Function 'Ask' to Logical Function 'Answer'."));
                Assert.That(results[1].Message, Is.EqualTo("Sequence Message 'Speed' in Scenario 'Start' invokes Functional Exchange 'Speed', which does not go from Logical Function 'Ask' to a function of a file that is not loaded."));
                Assert.That(results[2].Message, Is.EqualTo("Sequence Message 'Command' in Scenario 'Start' invokes an operation of a file that is not loaded, which is not a functional exchange."));
            });
        }

        [Test]
        [Meets("DWF_DS_19")]
        public void Verify_that_a_scenario_with_only_a_function_that_is_not_loaded_is_a_scenario_of_functions()
        {
            // the interaction scenario is one of functions through the function that is not loaded: the rule
            // for the exchange scenarios does not apply, and the one for the scenarios of functions does but
            // has no function at both ends to compare the exchange with
            this.model.Scenario.Kind = ScenarioKind.INTERACTION;
            this.AddRoleOfUnloaded("LogicalFunction");
            this.AddMessageOfUnloaded("Command", "FunctionalExchange");

            Assert.Multiple(() =>
            {
                Assert.That(RuleRunner.Run("DWF_DS_18", this.model.Architecture), Is.Empty);
                Assert.That(RuleRunner.Run("DWF_DS_19", this.model.Architecture), Is.Empty);
            });
        }

        [Test]
        [Breaks("DWF_DS_20")]
        public void Verify_that_a_function_or_an_instance_that_is_not_loaded_breaks_DWF_DS_20()
        {
            this.model.Allocate(this.model.Sender, this.model.SenderFunction);

            var function = this.model.AddStateFragment(this.model.SenderRole, null, null);
            PointToUnloaded(function, nameof(IStateFragment.RelatedAbstractFunction), "LogicalFunction");

            var instance = this.model.AddStateFragment(this.AddRoleOfUnloaded("Part"), this.model.SenderFunction, null);

            var results = RuleRunner.Run("DWF_DS_20", this.model.Architecture);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { function, instance }));
                Assert.That(results[0].Message, Is.EqualTo("A state fragment of Scenario 'Start' shows a function of a file that is not loaded, which is not allocated to Logical Component 'Sender' or to a component inside it."));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new IAurigaElement[] { this.model.Scenario, this.model.Sender }));
                Assert.That(results[1].Message, Is.EqualTo("A state fragment of Scenario 'Start' shows Logical Function 'Ask', which is not allocated to an instance of a file that is not loaded or to a component inside it."));
                Assert.That(results[1].RelatedElements, Is.EqualTo(new IAurigaElement[] { this.model.SenderFunction, this.model.Scenario }));
            });
        }

        [Test]
        [Breaks("DWF_DS_21")]
        public void Verify_that_a_state_or_a_component_that_is_not_loaded_breaks_DWF_DS_21()
        {
            var state = this.model.AddStateFragment(this.model.SenderRole, null, null);
            PointToUnloaded(state, nameof(IStateFragment.RelatedAbstractState), "State");

            var busy = this.AddState();
            var component = this.model.AddStateFragment(this.model.ReceiverRole, null, busy);
            this.UnloadTypeOf(this.model.ReceiverPart);

            var results = RuleRunner.Run("DWF_DS_21", this.model.Architecture);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { state, component }));
                Assert.That(results[0].Message, Is.EqualTo("A state fragment of Scenario 'Start' shows a mode or state of a file that is not loaded, which is not in a state machine of Logical Component 'Sender'."));
                Assert.That(results[1].Message, Is.EqualTo("A state fragment of Scenario 'Start' shows State 'Busy', which is not in a state machine of a component of a file that is not loaded."));
                Assert.That(results[1].RelatedElements, Is.EqualTo(new IAurigaElement[] { busy, this.model.Scenario }));
            });
        }

        [Test]
        [Meets("DWF_DS_21")]
        public void Verify_that_a_state_fragment_on_an_instance_that_is_not_loaded_meets_DWF_DS_21()
        {
            this.model.AddStateFragment(this.AddRoleOfUnloaded("Part"), null, this.AddState());

            Assert.That(RuleRunner.Run("DWF_DS_21", this.model.Architecture), Is.Empty);
        }

        [Test]
        [Breaks("DWF_DS_22")]
        public void Verify_that_a_state_or_a_function_that_is_not_loaded_breaks_DWF_DS_22()
        {
            var busy = this.AddState();
            this.model.SenderFunction.AvailableInStates.Add(busy);
            AddUnloaded(this.model.SenderFunction, nameof(IAbstractFunction.AvailableInStates), "State");

            var state = this.model.AddStateFragment(this.model.AddRole(this.model.SenderFunction), null, null);
            PointToUnloaded(state, nameof(IStateFragment.RelatedAbstractState), "State");

            var function = this.model.AddStateFragment(this.AddRoleOfUnloaded("LogicalFunction"), null, busy);

            var results = RuleRunner.Run("DWF_DS_22", this.model.Architecture);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { state, function }));
                Assert.That(results[0].Message, Is.EqualTo("A state fragment of Scenario 'Start' shows a mode or state of a file that is not loaded, in which Logical Function 'Ask' is not available."));
                Assert.That(results[1].Message, Is.EqualTo("A state fragment of Scenario 'Start' shows State 'Busy', in which a function of a file that is not loaded is not available."));
            });
        }

        [Test]
        [Meets("DWF_DS_24")]
        public void Verify_that_nothing_is_reported_for_DWF_DS_24_when_an_instance_is_not_loaded()
        {
            this.model.SenderRole.Name = "Other";
            this.AddRoleOfUnloaded("Part");
            this.AddRoleOfUnloaded("Part");

            Assert.That(RuleRunner.Run("DWF_DS_24", this.model.Architecture), Is.Empty);
        }

        /// <summary>
        /// Makes a single reference of an element look like one that was read from a file and leads to an
        /// element of a file that is not loaded.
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
        /// Makes a list of references of an element look like one that was read from a file and has, next to
        /// its values, one that leads to an element of a file that is not loaded.
        /// </summary>
        /// <param name="owner">the element that has the references</param>
        /// <param name="propertyName">the name of the reference property</param>
        /// <param name="typeName">the name of the class the file gives for the target</param>
        private static void AddUnloaded(IAurigaElement owner, string propertyName, string typeName)
        {
            var identifier = "other.capellafragment#missing" + propertyName;

            if (!owner.MultiValueReferencePropertyIdentifiers.TryGetValue(propertyName, out var identifiers))
            {
                identifiers = new List<string>();
                owner.MultiValueReferencePropertyIdentifiers[propertyName] = identifiers;
            }

            identifiers.Add(identifier);
            owner.ReferenceTypes[identifier] = new ReferenceType("other", "http://www.polarsys.org/capella/core/other/7.0.0", typeName);
        }

        /// <summary>
        /// Takes the type of a part away and makes it a logical component of a file that is not loaded.
        /// </summary>
        /// <param name="part">the part</param>
        private void UnloadTypeOf(Part part)
        {
            part.AbstractType = null!;
            PointToUnloaded(part, nameof(IAbstractTypedElement.AbstractType), "LogicalComponent");
        }

        /// <summary>
        /// Adds an instance role to the scenario that stands for an instance of a file that is not loaded.
        /// </summary>
        /// <param name="typeName">the name of the class the file gives for the instance</param>
        /// <returns>the instance role</returns>
        private InstanceRole AddRoleOfUnloaded(string typeName)
        {
            var role = this.model.AddRole(null);
            role.Name = "Elsewhere";
            PointToUnloaded(role, nameof(IInstanceRole.RepresentedInstance), typeName);

            return role;
        }

        /// <summary>
        /// Adds a message of which the events at both ends name an operation of a file that is not loaded.
        /// </summary>
        /// <param name="name">the name of the message</param>
        /// <param name="typeName">the name of the class the file gives for the operation</param>
        /// <param name="from">the sending instance role, or <c>null</c> for the first one</param>
        /// <param name="to">the receiving instance role, or <c>null</c> for the second one</param>
        /// <returns>the message</returns>
        private SequenceMessage AddMessageOfUnloaded(string name, string typeName, InstanceRole? from = null, InstanceRole? to = null)
        {
            var message = this.model.AddMessage(name, MessageKind.ASYNCHRONOUS_CALL, null, from, to);

            PointToUnloaded(message.SendingEnd.Event, nameof(IEventSentOperation.Operation), typeName);
            PointToUnloaded(message.ReceivingEnd.Event, nameof(IEventReceiptOperation.Operation), typeName);

            return message;
        }

        /// <summary>
        /// Adds a message that invokes the allocation of an exchange item by an interface that the first
        /// component uses and the second one provides.
        /// </summary>
        /// <param name="allocation">the allocation</param>
        /// <returns>the message</returns>
        private SequenceMessage AddUsedAndProvidedOperation(out ExchangeItemAllocation allocation)
        {
            var contract = this.model.AddInterface("Command", ExchangeMechanism.OPERATION, out allocation);
            this.model.Sender.OwnedInterfaceUses.Add(new InterfaceUse { Id = "use", UsedInterface = contract });

            var port = new ComponentPort { Id = "provided" };
            port.ProvidedInterfaces.Add(contract);
            this.model.Receiver.OwnedFeatures.Add(port);

            return this.model.AddMessage("Command", MessageKind.UNSET, allocation);
        }

        /// <summary>
        /// Adds a second scenario that refines the scenario of the model, with a call between the two
        /// instance roles that refines such a call of the scenario of the model. Both invoke the same
        /// operation.
        /// </summary>
        /// <param name="lower">the refining message</param>
        /// <returns>the refined message</returns>
        private SequenceMessage AddRefinedMessage(out SequenceMessage lower)
        {
            this.model.AddInterface("Command", ExchangeMechanism.OPERATION, out var allocation);

            var refining = new Scenario { Id = "refining", Name = "Refining", Kind = ScenarioKind.DATA_FLOW };
            this.model.Capability.OwnedScenarios.Add(refining);

            var upper = this.model.AddMessage("Upper", MessageKind.SYNCHRONOUS_CALL, allocation);
            lower = this.model.AddMessage("Lower", MessageKind.SYNCHRONOUS_CALL, allocation, this.model.SenderRole, this.model.ReceiverRole, refining);

            this.model.Refine(refining, this.model.Scenario);
            this.model.Refine(lower, upper);

            return upper;
        }

        /// <summary>
        /// Adds a state machine with one state to the second component.
        /// </summary>
        /// <returns>the state</returns>
        private State AddState()
        {
            var state = new State { Id = "state", Name = "Busy" };
            var region = new Region { Id = "region" };
            var machine = new StateMachine { Id = "machine" };

            region.OwnedStates.Add(state);
            machine.OwnedRegions.Add(region);
            this.model.Receiver.OwnedStateMachines.Add(machine);

            return state;
        }

        /// <summary>
        /// Adds a component with a part inside the first component, and a scenario of the first component in
        /// which a part of that component is an instance role.
        /// </summary>
        /// <param name="upper">the scenario of the first component</param>
        /// <returns>the component inside the first component</returns>
        private LogicalComponent AddDecomposedChild(out Scenario upper)
        {
            var grandChild = new LogicalComponent { Id = "grandChild", Name = "Grand child" };
            var child = new LogicalComponent { Id = "child", Name = "Child" };

            child.OwnedLogicalComponents.Add(grandChild);
            child.OwnedFeatures.Add(new Part { Id = "grandChildPart", Name = "Grand child", AbstractType = grandChild });
            this.model.Sender.OwnedLogicalComponents.Add(child);

            var childPart = new Part { Id = "childPart", Name = "Child", AbstractType = child };
            this.model.Sender.OwnedFeatures.Add(childPart);

            upper = new Scenario { Id = "upper", Name = "Upper", Kind = ScenarioKind.DATA_FLOW };
            this.model.AddRole(childPart, upper);

            var capability = new CapabilityRealization { Id = "parentCapability" };
            var package = new CapabilityRealizationPkg { Id = "parentCapabilities", Name = "Parent capabilities" };

            capability.OwnedScenarios.Add(upper);
            package.OwnedCapabilityRealizations.Add(capability);
            this.model.Sender.OwnedAbstractCapabilityPkg = package;

            return child;
        }
    }
}
