// ------------------------------------------------------------------------------------------------
// <copyright file="ScenarioModel.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Tests.Rules.Scenarios
{
    using Auriga.Model.Capellacommon;
    using Auriga.Model.Cs;
    using Auriga.Model.Fa;
    using Auriga.Model.Information;
    using Auriga.Model.Interaction;
    using Auriga.Model.La;

    /// <summary>
    /// A small logical architecture with two components, a function for each of them and one scenario with
    /// an instance role for each of the two components, for the tests of the checks of the category
    /// <c>design/well-formedness/scenarios</c>.
    /// </summary>
    internal sealed class ScenarioModel
    {
        private int counter;

        /// <summary>
        /// Initializes a new instance of the <see cref="ScenarioModel"/> class.
        /// </summary>
        /// <param name="kind">the kind of the scenario</param>
        public ScenarioModel(ScenarioKind kind)
        {
            this.Sender = new LogicalComponent { Id = "sender", Name = "Sender" };
            this.Receiver = new LogicalComponent { Id = "receiver", Name = "Receiver" };
            this.SenderPart = new Part { Id = "senderPart", Name = "Sender", AbstractType = this.Sender };
            this.ReceiverPart = new Part { Id = "receiverPart", Name = "Receiver", AbstractType = this.Receiver };

            this.Components = new LogicalComponentPkg { Id = "components", Name = "Structure" };
            this.Components.OwnedLogicalComponents.Add(this.Sender);
            this.Components.OwnedLogicalComponents.Add(this.Receiver);
            this.Components.OwnedParts.Add(this.SenderPart);
            this.Components.OwnedParts.Add(this.ReceiverPart);

            this.RootFunction = new LogicalFunction { Id = "root", Name = "Root" };
            this.SenderFunction = new LogicalFunction { Id = "senderFunction", Name = "Ask" };
            this.ReceiverFunction = new LogicalFunction { Id = "receiverFunction", Name = "Answer" };
            this.RootFunction.OwnedFunctions.Add(this.SenderFunction);
            this.RootFunction.OwnedFunctions.Add(this.ReceiverFunction);

            var functions = new LogicalFunctionPkg { Id = "functions" };
            functions.OwnedLogicalFunctions.Add(this.RootFunction);

            this.Scenario = new Scenario { Id = "scenario", Name = "Start", Kind = kind };
            this.SenderRole = this.AddRole(this.SenderPart);
            this.ReceiverRole = this.AddRole(this.ReceiverPart);

            this.Capability = new CapabilityRealization { Id = "capability", Name = "Run" };
            this.Capability.OwnedScenarios.Add(this.Scenario);

            var capabilities = new CapabilityRealizationPkg { Id = "capabilities", Name = "Capabilities" };
            capabilities.OwnedCapabilityRealizations.Add(this.Capability);

            this.Interfaces = new InterfacePkg { Id = "interfaces" };

            this.Architecture = new LogicalArchitecture
            {
                Id = "architecture",
                Name = "Logical Architecture",
                OwnedLogicalComponentPkg = this.Components,
                OwnedFunctionPkg = functions,
                OwnedAbstractCapabilityPkg = capabilities,
                OwnedInterfacePkg = this.Interfaces,
            };
        }

        /// <summary>
        /// Gets the logical architecture, the root of the model.
        /// </summary>
        public LogicalArchitecture Architecture { get; }

        /// <summary>
        /// Gets the package of the components and their parts.
        /// </summary>
        public LogicalComponentPkg Components { get; }

        /// <summary>
        /// Gets the package of the interfaces.
        /// </summary>
        public InterfacePkg Interfaces { get; }

        /// <summary>
        /// Gets the component of the first instance role.
        /// </summary>
        public LogicalComponent Sender { get; }

        /// <summary>
        /// Gets the component of the second instance role.
        /// </summary>
        public LogicalComponent Receiver { get; }

        /// <summary>
        /// Gets the part of the first component.
        /// </summary>
        public Part SenderPart { get; }

        /// <summary>
        /// Gets the part of the second component.
        /// </summary>
        public Part ReceiverPart { get; }

        /// <summary>
        /// Gets the function that holds the two other functions.
        /// </summary>
        public LogicalFunction RootFunction { get; }

        /// <summary>
        /// Gets the first function, allocated to nothing.
        /// </summary>
        public LogicalFunction SenderFunction { get; }

        /// <summary>
        /// Gets the second function, allocated to nothing.
        /// </summary>
        public LogicalFunction ReceiverFunction { get; }

        /// <summary>
        /// Gets the capability that holds the scenario.
        /// </summary>
        public CapabilityRealization Capability { get; }

        /// <summary>
        /// Gets the scenario.
        /// </summary>
        public Scenario Scenario { get; }

        /// <summary>
        /// Gets the instance role of the first part.
        /// </summary>
        public InstanceRole SenderRole { get; }

        /// <summary>
        /// Gets the instance role of the second part.
        /// </summary>
        public InstanceRole ReceiverRole { get; }

        /// <summary>
        /// Adds an instance role with the name of its instance to the scenario.
        /// </summary>
        /// <param name="instance">the instance the role stands for, or <c>null</c></param>
        /// <param name="scenario">the scenario, or <c>null</c> for the scenario of the model</param>
        /// <returns>the instance role</returns>
        public InstanceRole AddRole(IAbstractInstance? instance, Scenario? scenario = null)
        {
            var role = new InstanceRole { Id = "role" + this.counter++, Name = instance?.Name ?? "Nobody", RepresentedInstance = instance! };

            (scenario ?? this.Scenario).OwnedInstanceRoles.Add(role);

            return role;
        }

        /// <summary>
        /// Adds a message with an end on each instance role, each with an event that names the operation.
        /// </summary>
        /// <param name="name">the name of the message</param>
        /// <param name="kind">the kind of the message</param>
        /// <param name="operation">the operation of the events at both ends, or <c>null</c></param>
        /// <param name="from">the sending instance role, or <c>null</c> for the first one</param>
        /// <param name="to">the receiving instance role, or <c>null</c> for the second one</param>
        /// <param name="scenario">the scenario, or <c>null</c> for the scenario of the model</param>
        /// <returns>the message</returns>
        public SequenceMessage AddMessage(string name, MessageKind kind, IAbstractEventOperation? operation, InstanceRole? from = null, InstanceRole? to = null, Scenario? scenario = null)
        {
            scenario ??= this.Scenario;

            var sent = new EventSentOperation { Id = "sent" + this.counter++, Operation = operation! };
            var received = new EventReceiptOperation { Id = "received" + this.counter++, Operation = operation! };

            scenario.OwnedEvents.Add(sent);
            scenario.OwnedEvents.Add(received);

            return this.AddMessage(name, kind, sent, received, from ?? this.SenderRole, to ?? this.ReceiverRole, scenario);
        }

        /// <summary>
        /// Adds a message with an end on each instance role and the given events.
        /// </summary>
        /// <param name="name">the name of the message</param>
        /// <param name="kind">the kind of the message</param>
        /// <param name="sent">the event of the sending end, or <c>null</c></param>
        /// <param name="received">the event of the receiving end, or <c>null</c></param>
        /// <param name="from">the sending instance role</param>
        /// <param name="to">the receiving instance role</param>
        /// <param name="scenario">the scenario, or <c>null</c> for the scenario of the model</param>
        /// <returns>the message</returns>
        public SequenceMessage AddMessage(string name, MessageKind kind, IEvent? sent, IEvent? received, InstanceRole from, InstanceRole to, Scenario? scenario = null)
        {
            scenario ??= this.Scenario;

            var sending = new MessageEnd { Id = "sending" + this.counter++, Event = sent! };
            var receiving = new MessageEnd { Id = "receiving" + this.counter++, Event = received! };

            sending.CoveredInstanceRoles.Add(from);
            receiving.CoveredInstanceRoles.Add(to);
            scenario.OwnedInteractionFragments.Add(sending);
            scenario.OwnedInteractionFragments.Add(receiving);

            var message = new SequenceMessage { Id = "message" + this.counter++, Name = name, Kind = kind, SendingEnd = sending, ReceivingEnd = receiving };

            scenario.OwnedMessages.Add(message);

            return message;
        }

        /// <summary>
        /// Adds the end of an execution on an instance role, after the fragments that are there.
        /// </summary>
        /// <param name="role">the instance role</param>
        /// <returns>the end</returns>
        public ExecutionEnd AddExecutionEnd(InstanceRole role)
        {
            var end = new ExecutionEnd { Id = "executionEnd" + this.counter++ };

            end.CoveredInstanceRoles.Add(role);
            this.Scenario.OwnedInteractionFragments.Add(end);

            return end;
        }

        /// <summary>
        /// Adds an execution between two fragments.
        /// </summary>
        /// <param name="start">the fragment the execution starts at</param>
        /// <param name="finish">the fragment the execution finishes at</param>
        /// <returns>the execution</returns>
        public Execution AddExecution(IInteractionFragment start, IInteractionFragment finish)
        {
            var execution = new Execution { Id = "execution" + this.counter++, Start = start, Finish = finish };

            this.Scenario.OwnedTimeLapses.Add(execution);

            return execution;
        }

        /// <summary>
        /// Adds a state fragment on an instance role.
        /// </summary>
        /// <param name="role">the instance role</param>
        /// <param name="function">the function the fragment shows, or <c>null</c></param>
        /// <param name="state">the mode or state the fragment shows, or <c>null</c></param>
        /// <returns>the state fragment</returns>
        public StateFragment AddStateFragment(InstanceRole role, IAbstractFunction? function, IAbstractState? state)
        {
            var start = new InteractionState { Id = "stateStart" + this.counter++ };
            var finish = new InteractionState { Id = "stateFinish" + this.counter++ };

            start.CoveredInstanceRoles.Add(role);
            finish.CoveredInstanceRoles.Add(role);
            this.Scenario.OwnedInteractionFragments.Add(start);
            this.Scenario.OwnedInteractionFragments.Add(finish);

            var fragment = new StateFragment { Id = "stateFragment" + this.counter++, Start = start, Finish = finish, RelatedAbstractFunction = function!, RelatedAbstractState = state! };

            this.Scenario.OwnedTimeLapses.Add(fragment);

            return fragment;
        }

        /// <summary>
        /// Adds an exchange item with an interface that allocates it.
        /// </summary>
        /// <param name="name">the name of the exchange item</param>
        /// <param name="mechanism">the mechanism of the exchange item</param>
        /// <param name="allocation">the allocation of the item by the interface</param>
        /// <returns>the interface</returns>
        public Interface AddInterface(string name, ExchangeMechanism mechanism, out ExchangeItemAllocation allocation)
        {
            var item = new ExchangeItem { Id = "item" + this.counter++, Name = name, ExchangeMechanism = mechanism };
            var added = new Interface { Id = "interface" + this.counter++, Name = name + " interface" };

            allocation = new ExchangeItemAllocation { Id = "allocation" + this.counter++, AllocatedItem = item };

            added.OwnedExchangeItemAllocations.Add(allocation);
            this.Interfaces.OwnedInterfaces.Add(added);
            this.Interfaces.OwnedExchangeItems.Add(item);

            return added;
        }

        /// <summary>
        /// Adds a functional exchange between an output port of a function and an input port of another.
        /// </summary>
        /// <param name="name">the name of the exchange</param>
        /// <param name="source">the function the exchange leaves</param>
        /// <param name="target">the function the exchange arrives at</param>
        /// <returns>the functional exchange</returns>
        public FunctionalExchange AddFunctionalExchange(string name, IAbstractFunction source, IAbstractFunction target)
        {
            var output = new FunctionOutputPort { Id = "output" + this.counter++, Name = "out" };
            var input = new FunctionInputPort { Id = "input" + this.counter++, Name = "in" };

            source.Outputs.Add(output);
            target.Inputs.Add(input);

            var exchange = new FunctionalExchange { Id = "exchange" + this.counter++, Name = name, Source = output, Target = input };

            this.RootFunction.OwnedFunctionalExchanges.Add(exchange);

            return exchange;
        }

        /// <summary>
        /// Adds a component exchange between an out port of a component and an in port of another.
        /// </summary>
        /// <param name="name">the name of the exchange</param>
        /// <param name="source">the component the exchange leaves</param>
        /// <param name="target">the component the exchange arrives at</param>
        /// <returns>the component exchange</returns>
        public ComponentExchange AddComponentExchange(string name, IComponent source, IComponent target)
        {
            var output = new ComponentPort { Id = "portOut" + this.counter++, Name = "out", Orientation = OrientationPortKind.OUT };
            var input = new ComponentPort { Id = "portIn" + this.counter++, Name = "in", Orientation = OrientationPortKind.IN };

            source.OwnedFeatures.Add(output);
            target.OwnedFeatures.Add(input);

            var exchange = new ComponentExchange { Id = "componentExchange" + this.counter++, Name = name, Kind = ComponentExchangeKind.FLOW, Source = output, Target = input };

            this.Components.OwnedComponentExchanges.Add(exchange);

            return exchange;
        }

        /// <summary>
        /// Allocates a function to a component.
        /// </summary>
        /// <param name="component">the component</param>
        /// <param name="function">the function</param>
        public void Allocate(IComponent component, IAbstractFunction function)
        {
            component.OwnedFunctionalAllocation.Add(new ComponentFunctionalAllocation { Id = "functionalAllocation" + this.counter++, SourceElement = component, TargetElement = function });
        }

        /// <summary>
        /// Adds a refinement link from an element to the element it refines.
        /// </summary>
        /// <param name="source">the element that refines</param>
        /// <param name="target">the element that is refined</param>
        public void Refine(Auriga.Model.Modellingcore.ITraceableElement source, Auriga.Model.Modellingcore.ITraceableElement target)
        {
            this.Capability.OwnedTraces.Add(new RefinementLink { Id = "refinement" + this.counter++, SourceElement = source, TargetElement = target });
        }
    }
}
