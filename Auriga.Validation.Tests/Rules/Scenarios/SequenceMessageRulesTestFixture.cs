// ------------------------------------------------------------------------------------------------
// <copyright file="SequenceMessageRulesTestFixture.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Tests.Rules.Scenarios
{
    using System.Linq;

    using Auriga.Model.Cs;
    using Auriga.Model.Fa;
    using Auriga.Model.Information;
    using Auriga.Model.Information.Communication;
    using Auriga.Model.Interaction;
    using Auriga.Model.La;

    using NUnit.Framework;

    /// <summary>
    /// Tests the checks of the category <c>design/well-formedness/scenarios</c> on sequence messages. Each
    /// rule has a test with a model that breaks it, and one with a model the rule applies to and that meets
    /// it.
    /// </summary>
    [TestFixture]
    public class SequenceMessageRulesTestFixture
    {
        private ScenarioModel model = null!;

        [SetUp]
        public void SetUp()
        {
            this.model = new ScenarioModel(ScenarioKind.DATA_FLOW);
        }

        [Test]
        [Breaks("DCOM_24")]
        public void Verify_that_a_message_without_the_items_of_its_exchange_breaks_DCOM_24()
        {
            var exchange = this.model.AddFunctionalExchange("Speed", this.model.SenderFunction, this.model.ReceiverFunction);
            exchange.ExchangedItems.Add(new ExchangeItem { Id = "speed", Name = "Speed" });
            var message = this.model.AddMessage("Speed", MessageKind.ASYNCHRONOUS_CALL, exchange);

            var results = RuleRunner.Run("DCOM_24", this.model.Architecture);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { message }));
                Assert.That(results[0].Message, Is.EqualTo("Sequence Message 'Speed' carries no exchange item, while Functional Exchange 'Speed' that it invokes has exchange items."));
                Assert.That(results[0].Severity, Is.EqualTo(Severity.Warning));
            });
        }

        [Test]
        [Meets("DCOM_24")]
        public void Verify_that_a_message_with_an_item_and_a_message_of_an_exchange_without_items_meet_DCOM_24()
        {
            var item = new ExchangeItem { Id = "speed", Name = "Speed" };
            var exchange = this.model.AddFunctionalExchange("Speed", this.model.SenderFunction, this.model.ReceiverFunction);
            exchange.ExchangedItems.Add(item);
            this.model.AddMessage("Speed", MessageKind.ASYNCHRONOUS_CALL, exchange).ExchangedItems.Add(item);
            this.model.AddMessage("Empty", MessageKind.ASYNCHRONOUS_CALL, this.model.AddFunctionalExchange("Empty", this.model.SenderFunction, this.model.ReceiverFunction));

            Assert.That(RuleRunner.Run("DCOM_24", this.model.Architecture), Is.Empty);
        }

        [Test]
        [Breaks("DWF_DS_03")]
        public void Verify_that_a_message_of_an_interface_scenario_without_an_operation_or_an_end_breaks_DWF_DS_03()
        {
            this.model.Scenario.Kind = ScenarioKind.INTERFACE;
            var empty = this.model.AddMessage("Empty", MessageKind.ASYNCHRONOUS_CALL, null);
            var lost = this.AddOperationMessage("Lost", out _);
            lost.ReceivingEnd = null!;

            var results = RuleRunner.Run("DWF_DS_03", this.model.Architecture);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { empty, lost }));
                Assert.That(results[0].Message, Is.EqualTo("Sequence Message 'Empty' misses an end, or an event at one of its ends has no operation."));
            });
        }

        [Test]
        [Meets("DWF_DS_03")]
        public void Verify_that_a_message_of_an_interface_scenario_with_an_operation_at_both_ends_meets_DWF_DS_03()
        {
            this.model.Scenario.Kind = ScenarioKind.INTERFACE;
            this.AddOperationMessage("Command", out _);

            Assert.That(RuleRunner.Run("DWF_DS_03", this.model.Architecture), Is.Empty);
        }

        [Test]
        [Breaks("DWF_DS_04")]
        public void Verify_that_an_operation_of_an_interface_the_receiver_does_not_implement_breaks_DWF_DS_04()
        {
            this.model.Scenario.Kind = ScenarioKind.INTERFACE;
            var message = this.AddOperationMessage("Command", out var contract);
            this.model.Sender.OwnedInterfaceUses.Add(new InterfaceUse { Id = "use", UsedInterface = contract });

            var results = RuleRunner.Run("DWF_DS_04", this.model.Architecture);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { message }));
                Assert.That(results[0].Message, Is.EqualTo("The operation of Sequence Message 'Command' in Scenario 'Start' is not in an interface that Logical Component 'Receiver' implements or provides and that Logical Component 'Sender' uses or requires."));
            });
        }

        [Test]
        [Meets("DWF_DS_04")]
        public void Verify_that_an_operation_of_an_interface_that_is_used_and_implemented_meets_DWF_DS_04()
        {
            this.model.Scenario.Kind = ScenarioKind.INTERFACE;
            this.AddOperationMessage("Command", out var contract);
            this.model.Sender.OwnedInterfaceUses.Add(new InterfaceUse { Id = "use", UsedInterface = contract });

            var port = new ComponentPort { Id = "provided" };
            port.ProvidedInterfaces.Add(contract);
            this.model.Receiver.OwnedFeatures.Add(port);

            Assert.That(RuleRunner.Run("DWF_DS_04", this.model.Architecture), Is.Empty);
        }

        [Test]
        [Breaks("DWF_DS_05")]
        public void Verify_that_a_refining_message_between_other_components_breaks_DWF_DS_05()
        {
            var upper = this.AddRefinedMessage(out var lower, this.model.ReceiverRole, this.model.SenderRole);

            var results = RuleRunner.Run("DWF_DS_05", this.model.Architecture);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { lower }));
                Assert.That(results[0].Message, Is.EqualTo("The sender and the receiver of Sequence Message 'Lower' are not those of Sequence Message 'Upper' that it refines, nor components directly inside them."));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new[] { upper }));
            });
        }

        [Test]
        [Meets("DWF_DS_05")]
        public void Verify_that_a_refining_message_between_the_same_component_and_a_component_inside_meets_DWF_DS_05()
        {
            var child = new LogicalComponent { Id = "child", Name = "Child" };
            var childPart = new Part { Id = "childPart", Name = "Child", AbstractType = child };
            this.model.Receiver.OwnedLogicalComponents.Add(child);
            this.model.Receiver.OwnedFeatures.Add(childPart);

            this.AddRefinedMessage(out var lower, this.model.SenderRole, this.model.ReceiverRole);
            lower.ReceivingEnd.CoveredInstanceRoles.Clear();
            lower.ReceivingEnd.CoveredInstanceRoles.Add(this.model.AddRole(childPart, (Scenario)lower.Container!));

            Assert.That(RuleRunner.Run("DWF_DS_05", this.model.Architecture), Is.Empty);
        }

        [Test]
        [Breaks("DWF_DS_06")]
        public void Verify_that_a_refining_message_with_another_operation_breaks_DWF_DS_06()
        {
            this.AddRefinedMessage(out var lower, this.model.SenderRole, this.model.ReceiverRole);
            this.model.AddInterface("Other", ExchangeMechanism.OPERATION, out var other);
            ((EventSentOperation)lower.SendingEnd.Event).Operation = other;

            var results = RuleRunner.Run("DWF_DS_06", this.model.Architecture);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { lower }));
                Assert.That(results[0].Message, Is.EqualTo("Sequence Message 'Lower' does not invoke the operation of Sequence Message 'Upper' that it refines."));
            });
        }

        [Test]
        [Meets("DWF_DS_06")]
        public void Verify_that_a_refining_message_with_the_same_operation_meets_DWF_DS_06()
        {
            this.AddRefinedMessage(out _, this.model.SenderRole, this.model.ReceiverRole);

            Assert.That(RuleRunner.Run("DWF_DS_06", this.model.Architecture), Is.Empty);
        }

        [Test]
        [Breaks("DWF_DS_07")]
        public void Verify_that_a_message_without_an_operation_breaks_DWF_DS_07()
        {
            var message = this.model.AddMessage("Empty", MessageKind.ASYNCHRONOUS_CALL, null);

            var results = RuleRunner.Run("DWF_DS_07", this.model.Architecture);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { message }));
                Assert.That(results[0].Message, Is.EqualTo("Sequence Message 'Empty' in Scenario 'Start' invokes no operation."));
                Assert.That(results[0].Severity, Is.EqualTo(Severity.Error));
            });
        }

        [Test]
        [Meets("DWF_DS_07")]
        public void Verify_that_a_timer_and_a_message_with_an_operation_meet_DWF_DS_07()
        {
            this.model.AddMessage("Timer", MessageKind.TIMER, null);
            this.AddOperationMessage("Command", out _);

            Assert.That(RuleRunner.Run("DWF_DS_07", this.model.Architecture), Is.Empty);
        }

        [Test]
        [Breaks("DWF_DS_09")]
        public void Verify_that_a_message_with_an_item_its_operation_does_not_have_breaks_DWF_DS_09()
        {
            var foreign = new ExchangeItem { Id = "foreign", Name = "Foreign" };
            var message = this.AddOperationMessage("Command", out _);
            message.ExchangedItems.Add(foreign);

            var results = RuleRunner.Run("DWF_DS_09", this.model.Architecture);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { message }));
                Assert.That(results[0].Message, Is.EqualTo("Sequence Message 'Command' carries exchange items that the operation it invokes does not have: Exchange Item 'Foreign'."));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new[] { foreign }));
            });
        }

        [Test]
        [Meets("DWF_DS_09")]
        public void Verify_that_a_message_with_the_item_of_its_operation_meets_DWF_DS_09()
        {
            var message = this.AddOperationMessage("Command", out var contract);
            message.ExchangedItems.Add(contract.OwnedExchangeItemAllocations[0].AllocatedItem);

            Assert.That(RuleRunner.Run("DWF_DS_09", this.model.Architecture), Is.Empty);
        }

        [Test]
        [Breaks("DWF_DS_12")]
        public void Verify_that_a_message_with_another_name_than_its_operation_breaks_DWF_DS_12()
        {
            var renamed = this.AddOperationMessage("Command", out _);
            renamed.Name = "Order";
            var exchange = this.model.AddFunctionalExchange("Speed", this.model.SenderFunction, this.model.ReceiverFunction);
            var unnamed = this.model.AddMessage(null!, MessageKind.ASYNCHRONOUS_CALL, exchange);

            var results = RuleRunner.Run("DWF_DS_12", this.model.Architecture);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { renamed, unnamed }));
                Assert.That(results[0].Message, Is.EqualTo("Sequence Message 'Order' does not have the name of Exchange Item 'Command', the operation it invokes."));
                Assert.That(results[1].Message, Is.EqualTo("Sequence Message without a name does not have the name of Functional Exchange 'Speed', the operation it invokes."));
            });
        }

        [Test]
        [Meets("DWF_DS_12")]
        public void Verify_that_a_message_with_the_name_of_its_operation_meets_DWF_DS_12()
        {
            this.AddOperationMessage("Command", out _);
            this.model.AddMessage("Speed", MessageKind.ASYNCHRONOUS_CALL, this.model.AddFunctionalExchange("Speed", this.model.SenderFunction, this.model.ReceiverFunction));
            this.model.AddMessage("Empty", MessageKind.ASYNCHRONOUS_CALL, null);

            Assert.That(RuleRunner.Run("DWF_DS_12", this.model.Architecture), Is.Empty);
        }

        [Test]
        [Breaks("DWF_DS_13")]
        public void Verify_that_a_timer_between_two_instance_roles_or_without_an_end_breaks_DWF_DS_13()
        {
            var crossing = this.model.AddMessage("Crossing", MessageKind.TIMER, null);
            var lost = this.model.AddMessage("Lost", MessageKind.TIMER, null);
            lost.ReceivingEnd = null!;

            var results = RuleRunner.Run("DWF_DS_13", this.model.Architecture);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { crossing, lost }));
                Assert.That(results[0].Message, Is.EqualTo("Timer Sequence Message 'Crossing' does not start and end on the same instance role."));
            });
        }

        [Test]
        [Meets("DWF_DS_13")]
        public void Verify_that_a_timer_on_one_instance_role_meets_DWF_DS_13()
        {
            this.model.AddMessage("Timer", MessageKind.TIMER, null, this.model.SenderRole, this.model.SenderRole);

            Assert.That(RuleRunner.Run("DWF_DS_13", this.model.Architecture), Is.Empty);
        }

        [Test]
        [Breaks("DWF_DS_14")]
        public void Verify_that_a_cancel_timer_after_the_arm_timer_ended_breaks_DWF_DS_14()
        {
            this.AddTimer("Arm", new ArmTimerEvent { Id = "arm" });
            var cancel = this.AddTimer("Cancel", new CancelTimerEvent { Id = "cancel" });

            var results = RuleRunner.Run("DWF_DS_14", this.model.Architecture);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { cancel }));
                Assert.That(results[0].Message, Is.EqualTo("Sequence Message 'Cancel' cancels a timer, but is not between the two ends of a message that arms a timer on the same instance role."));
            });
        }

        [Test]
        [Meets("DWF_DS_14")]
        public void Verify_that_a_cancel_timer_between_the_ends_of_an_arm_timer_meets_DWF_DS_14()
        {
            var arm = this.AddTimer("Arm", new ArmTimerEvent { Id = "arm" });
            this.AddTimer("Cancel", new CancelTimerEvent { Id = "cancel" });

            // the arm timer ends after the cancel timer
            this.model.Scenario.OwnedInteractionFragments.Remove(arm.ReceivingEnd);
            this.model.Scenario.OwnedInteractionFragments.Add(arm.ReceivingEnd);

            Assert.That(RuleRunner.Run("DWF_DS_14", this.model.Architecture), Is.Empty);
        }

        [Test]
        [Breaks("DWF_DS_15")]
        public void Verify_that_a_read_of_shared_data_outside_an_execution_of_a_write_breaks_DWF_DS_15()
        {
            var read = this.AddSharedDataAccess(false);

            var results = RuleRunner.Run("DWF_DS_15", this.model.Architecture);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { read }));
                Assert.That(results[0].Message, Is.EqualTo("Sequence Message 'Read' between Logical Component 'Receiver' and Exchange Item 'Position' reads shared data outside an execution that a message that writes shared data started."));
            });
        }

        [Test]
        [Meets("DWF_DS_15")]
        public void Verify_that_a_read_of_shared_data_inside_an_execution_of_a_write_meets_DWF_DS_15()
        {
            this.AddSharedDataAccess(true);

            Assert.That(RuleRunner.Run("DWF_DS_15", this.model.Architecture), Is.Empty);
        }

        [Test]
        [Breaks("DWF_DS_17")]
        public void Verify_that_a_synchronous_call_of_an_operation_without_a_protocol_breaks_DWF_DS_17()
        {
            var message = this.AddOperationMessage("Command", out _);
            message.Kind = MessageKind.SYNCHRONOUS_CALL;

            var results = RuleRunner.Run("DWF_DS_17", this.model.Architecture);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { message }));
                Assert.That(results[0].Message, Is.EqualTo("The kind of Sequence Message 'Command' does not agree with the protocol its exchange item is sent with."));
                Assert.That(results[0].Severity, Is.EqualTo(Severity.Warning));
            });
        }

        [Test]
        [Meets("DWF_DS_17")]
        public void Verify_that_a_synchronous_call_of_an_operation_with_the_synchronous_protocol_meets_DWF_DS_17()
        {
            var message = this.AddOperationMessage("Command", out var contract);
            message.Kind = MessageKind.SYNCHRONOUS_CALL;
            contract.OwnedExchangeItemAllocations[0].SendProtocol = CommunicationLinkProtocol.SYNCHRONOUS;

            Assert.That(RuleRunner.Run("DWF_DS_17", this.model.Architecture), Is.Empty);
        }

        [Test]
        [Breaks("DWF_DS_18")]
        public void Verify_that_an_exchange_that_is_not_between_the_ends_of_its_message_breaks_DWF_DS_18()
        {
            var backwards = this.model.AddMessage("Back", MessageKind.ASYNCHRONOUS_CALL, this.model.AddComponentExchange("Back", this.model.Receiver, this.model.Sender));
            var unallocated = this.model.AddMessage("Speed", MessageKind.ASYNCHRONOUS_CALL, this.model.AddFunctionalExchange("Speed", this.model.SenderFunction, this.model.ReceiverFunction));
            var operation = this.AddOperationMessage("Command", out _);

            var results = RuleRunner.Run("DWF_DS_18", this.model.Architecture);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { backwards, unallocated, operation }));
                Assert.That(results[0].Message, Is.EqualTo("Sequence Message 'Back' in Scenario 'Start' invokes Component Exchange 'Back', which is not an exchange from the component of its sender to the component of its receiver."));
                Assert.That(results[1].Message, Is.EqualTo("Sequence Message 'Speed' in Scenario 'Start' invokes Functional Exchange 'Speed', which is not an exchange from a function of its sender to a function of its receiver."));
                Assert.That(results[2].Message, Is.EqualTo("Sequence Message 'Command' in Scenario 'Start' invokes Exchange Item Allocation without a name, which is neither a functional exchange nor a component exchange."));
            });
        }

        [Test]
        [Meets("DWF_DS_18")]
        public void Verify_that_an_exchange_between_the_ends_of_its_message_meets_DWF_DS_18()
        {
            this.model.Allocate(this.model.Sender, this.model.SenderFunction);
            this.model.Allocate(this.model.Receiver, this.model.ReceiverFunction);
            this.model.AddMessage("Forth", MessageKind.ASYNCHRONOUS_CALL, this.model.AddComponentExchange("Forth", this.model.Sender, this.model.Receiver));
            this.model.AddMessage("Speed", MessageKind.ASYNCHRONOUS_CALL, this.model.AddFunctionalExchange("Speed", this.model.SenderFunction, this.model.ReceiverFunction));

            Assert.That(RuleRunner.Run("DWF_DS_18", this.model.Architecture), Is.Empty);
        }

        [Test]
        [Breaks("DWF_DS_19")]
        public void Verify_that_an_exchange_that_is_not_between_the_functions_of_its_message_breaks_DWF_DS_19()
        {
            var sender = this.model.AddRole(this.model.SenderFunction);
            var receiver = this.model.AddRole(this.model.ReceiverFunction);
            var backwards = this.model.AddMessage("Back", MessageKind.ASYNCHRONOUS_CALL, this.model.AddFunctionalExchange("Back", this.model.ReceiverFunction, this.model.SenderFunction), sender, receiver);
            var component = this.model.AddMessage("Forth", MessageKind.ASYNCHRONOUS_CALL, this.model.AddComponentExchange("Forth", this.model.Sender, this.model.Receiver), sender, receiver);

            var results = RuleRunner.Run("DWF_DS_19", this.model.Architecture);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { backwards, component }));
                Assert.That(results[0].Message, Is.EqualTo("Sequence Message 'Back' in Scenario 'Start' invokes Functional Exchange 'Back', which does not go from Logical Function 'Ask' to Logical Function 'Answer'."));
                Assert.That(results[1].Message, Is.EqualTo("Sequence Message 'Forth' in Scenario 'Start' invokes Component Exchange 'Forth', which is not a functional exchange."));
            });
        }

        [Test]
        [Meets("DWF_DS_19")]
        public void Verify_that_an_exchange_between_the_functions_of_its_message_meets_DWF_DS_19()
        {
            var exchange = this.model.AddFunctionalExchange("Speed", this.model.SenderFunction, this.model.ReceiverFunction);
            this.model.AddMessage("Speed", MessageKind.ASYNCHRONOUS_CALL, exchange, this.model.AddRole(this.model.SenderFunction), this.model.AddRole(this.model.ReceiverFunction));

            Assert.That(RuleRunner.Run("DWF_DS_19", this.model.Architecture), Is.Empty);
        }

        /// <summary>
        /// Adds a message that invokes the allocation of a new exchange item of the mechanism operation by a
        /// new interface, with the name of the item.
        /// </summary>
        /// <param name="name">the name of the exchange item and of the message</param>
        /// <param name="contract">the interface</param>
        /// <returns>the message</returns>
        private SequenceMessage AddOperationMessage(string name, out Interface contract)
        {
            contract = this.model.AddInterface(name, ExchangeMechanism.OPERATION, out var allocation);

            return this.model.AddMessage(name, MessageKind.UNSET, allocation);
        }

        /// <summary>
        /// Adds a timer message on the first instance role.
        /// </summary>
        /// <param name="name">the name of the message</param>
        /// <param name="timer">the event at both ends of the message</param>
        /// <returns>the message</returns>
        private SequenceMessage AddTimer(string name, IEvent timer)
        {
            this.model.Scenario.OwnedEvents.Add(timer);

            return this.model.AddMessage(name, MessageKind.TIMER, timer, timer, this.model.SenderRole, this.model.SenderRole);
        }

        /// <summary>
        /// Adds a second scenario that refines the scenario of the model, with a call that refines a call
        /// of the scenario of the model from the first to the second instance role. Both invoke the same
        /// operation.
        /// </summary>
        /// <param name="lower">the refining message</param>
        /// <param name="from">the sending instance role of the refining message</param>
        /// <param name="to">the receiving instance role of the refining message</param>
        /// <returns>the refined message</returns>
        private SequenceMessage AddRefinedMessage(out SequenceMessage lower, InstanceRole from, InstanceRole to)
        {
            this.model.AddInterface("Command", ExchangeMechanism.OPERATION, out var allocation);

            var refining = new Scenario { Id = "refining", Name = "Refining", Kind = ScenarioKind.DATA_FLOW };
            this.model.Capability.OwnedScenarios.Add(refining);

            var upper = this.model.AddMessage("Upper", MessageKind.SYNCHRONOUS_CALL, allocation);
            lower = this.model.AddMessage("Lower", MessageKind.SYNCHRONOUS_CALL, allocation, from, to, refining);

            this.model.Refine(refining, this.model.Scenario);
            this.model.Refine(lower, upper);

            return upper;
        }

        /// <summary>
        /// Turns the scenario into an interface scenario in which the second component reads an exchange
        /// item of shared data, and the message starts an execution on the instance of the item.
        /// </summary>
        /// <param name="insideWrite">whether that execution is inside one started by the first component, which writes the item</param>
        /// <returns>the message that reads</returns>
        private SequenceMessage AddSharedDataAccess(bool insideWrite)
        {
            this.model.Scenario.Kind = ScenarioKind.INTERFACE;

            var contract = this.model.AddInterface("Position", ExchangeMechanism.SHARED_DATA, out var allocation);
            allocation.ReceiveProtocol = CommunicationLinkProtocol.READ;
            this.model.Sender.OwnedInterfaceUses.Add(new InterfaceUse { Id = "use", UsedInterface = contract });

            var instance = new ExchangeItemInstance { Id = "instance", Name = "Position", AbstractType = allocation.AllocatedItem };
            this.model.Sender.OwnedFeatures.Add(instance);
            var data = this.model.AddRole(instance);

            SequenceMessage? write = null;

            if (insideWrite)
            {
                write = this.model.AddMessage("Write", MessageKind.ASYNCHRONOUS_CALL, allocation, this.model.SenderRole, data);
            }

            var read = this.model.AddMessage("Read", MessageKind.SYNCHRONOUS_CALL, allocation, this.model.ReceiverRole, data);

            this.model.AddExecution(read.ReceivingEnd, this.model.AddExecutionEnd(data));

            if (write != null)
            {
                this.model.AddExecution(write.ReceivingEnd, this.model.AddExecutionEnd(data));
            }

            return read;
        }
    }
}
