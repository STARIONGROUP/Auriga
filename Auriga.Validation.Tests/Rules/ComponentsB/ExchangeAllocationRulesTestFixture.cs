// ------------------------------------------------------------------------------------------------
// <copyright file="ExchangeAllocationRulesTestFixture.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Tests.Rules.ComponentsB
{
    using System.Linq;

    using Auriga.Core;
    using Auriga.Model.Capellacore;
    using Auriga.Model.Cs;
    using Auriga.Model.Fa;
    using Auriga.Model.La;
    using Auriga.Model.Modellingcore;
    using Auriga.Model.Oa;
    using Auriga.Model.Pa;

    using NUnit.Framework;

    /// <summary>
    /// Tests the checks on component exchanges and what is allocated to them and by them, of the category
    /// <c>design/well-formedness/components</c>.
    /// </summary>
    [TestFixture]
    public class ExchangeAllocationRulesTestFixture : ComponentsBTestFixture
    {
        [Test]
        [Breaks("DWF_DC_24")]
        public void Verify_that_steps_of_a_physical_path_that_involve_the_wrong_thing_break_DWF_DC_24()
        {
            var node = this.AddPhysicalComponent("Board", PhysicalComponentNature.NODE);
            var path = AddPath(node, "Route");
            var other = AddPath(node, "Other");
            var empty = Involve(path, null);
            var nested = Involve(path, other);
            var reference = new PhysicalPathReference { Id = "reference", Involved = PartOf(node) };
            path.OwnedPhysicalPathInvolvements.Add(reference);

            var results = RuleRunner.Run("DWF_DC_24", this.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new IAurigaElement[] { empty, nested, reference }));
                Assert.That(results[0].Message, Is.EqualTo("Physical Path Involvement without a name involves nothing: it involves a part or a physical link."));
                Assert.That(results[1].Message, Is.EqualTo("Physical Path Involvement without a name involves Physical Path 'Other': it involves a part or a physical link."));
                Assert.That(results[2].Message, Is.EqualTo("Physical Path Reference without a name refers to a physical path and involves Part 'Board': it involves a physical path."));
                Assert.That(results[2].RelatedElements, Is.EqualTo(new IAurigaElement[] { PartOf(node) }));
            });
        }

        [Test]
        [Meets("DWF_DC_24")]
        public void Verify_that_steps_of_a_physical_path_that_involve_the_right_thing_meet_DWF_DC_24()
        {
            var node = this.AddPhysicalComponent("Board", PhysicalComponentNature.NODE);
            var path = AddPath(node, "Route");
            Involve(path, PartOf(node));
            Involve(path, this.AddLink("Cable", node, this.AddPhysicalComponent("Rack", PhysicalComponentNature.NODE)));
            path.OwnedPhysicalPathInvolvements.Add(new PhysicalPathReference { Id = "reference", Involved = AddPath(node, "Other") });

            Assert.That(RuleRunner.Run("DWF_DC_24", this.Project), Is.Empty);
        }

        [Test]
        [Breaks("DWF_DC_24")]
        public void Verify_that_a_step_that_involves_a_path_of_a_file_that_is_not_loaded_breaks_DWF_DC_24()
        {
            var path = AddPath(this.AddPhysicalComponent("Board", PhysicalComponentNature.NODE), "Route");
            var step = Involve(path, null);
            PointToUnloadedFile(step, nameof(IInvolvement.Involved), "cs", "PhysicalPath");
            var reference = new PhysicalPathReference { Id = "reference" };
            path.OwnedPhysicalPathInvolvements.Add(reference);
            PointToUnloadedFile(reference, nameof(IInvolvement.Involved), "cs", "Part");

            var results = RuleRunner.Run("DWF_DC_24", this.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new IAurigaElement[] { step, reference }));
                Assert.That(results[0].Message, Is.EqualTo("Physical Path Involvement without a name involves an element of a file that is not loaded: it involves a part or a physical link."));
                Assert.That(results[1].Message, Is.EqualTo("Physical Path Reference without a name refers to a physical path and involves an element of a file that is not loaded: it involves a physical path."));
            });
        }

        [Test]
        [Meets("DWF_DC_24")]
        public void Verify_that_steps_that_involve_the_right_thing_of_a_file_that_is_not_loaded_meet_DWF_DC_24()
        {
            var path = AddPath(this.AddPhysicalComponent("Board", PhysicalComponentNature.NODE), "Route");
            PointToUnloadedFile(Involve(path, null), nameof(IInvolvement.Involved), "cs", "Part");
            PointToUnloadedFile(Involve(path, null), nameof(IInvolvement.Involved), "cs", "PhysicalLink");
            var reference = new PhysicalPathReference { Id = "reference" };
            path.OwnedPhysicalPathInvolvements.Add(reference);
            PointToUnloadedFile(reference, nameof(IInvolvement.Involved), "cs", "PhysicalPath");

            Assert.That(RuleRunner.Run("DWF_DC_24", this.Project), Is.Empty);
        }

        [Test]
        [Breaks("DWF_DC_27")]
        public void Verify_that_a_functional_exchange_carried_by_two_component_exchanges_breaks_DWF_DC_27()
        {
            var values = this.AddFunctionalExchange("Values", this.AddFunction("Read"), this.AddFunction("Show"));
            Carry(AddExchange(this.LogicalComponents, "First", ComponentExchangeKind.FLOW, null, null), values);
            Carry(AddExchange(this.LogicalComponents, "Second", ComponentExchangeKind.FLOW, null, null), values);

            var results = RuleRunner.Run("DWF_DC_27", this.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { values }));
                Assert.That(results[0].Message, Is.EqualTo("Functional Exchange 'Values' is allocated to a component exchange 2 times: one component exchange at most carries a functional exchange."));
                Assert.That(results[0].RelatedElements, Has.Count.EqualTo(2));
            });
        }

        [Test]
        [Meets("DWF_DC_27")]
        public void Verify_that_a_functional_exchange_carried_once_or_not_at_all_meets_DWF_DC_27()
        {
            var read = this.AddFunction("Read");
            var show = this.AddFunction("Show");
            Carry(AddExchange(this.LogicalComponents, "First", ComponentExchangeKind.FLOW, null, null), this.AddFunctionalExchange("Values", read, show));
            this.AddFunctionalExchange("Free", read, show);

            Assert.That(RuleRunner.Run("DWF_DC_27", this.Project), Is.Empty);
        }

        [Test]
        [Breaks("DWF_DC_28")]
        public void Verify_that_a_delegation_without_a_target_breaks_DWF_DC_28()
        {
            var controller = this.AddLogicalComponent("Controller");
            var delegation = AddExchange(this.LogicalComponents, "Down", ComponentExchangeKind.DELEGATION, AddPort(controller, "Outside"), null);

            var results = RuleRunner.Run("DWF_DC_28", this.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { delegation }));
                Assert.That(results[0].Message, Is.EqualTo("Component Exchange 'Down' is a delegation whose source or target cannot be found."));
            });
        }

        [Test]
        [Breaks("DWF_DC_28")]
        public void Verify_that_a_delegation_between_components_side_by_side_breaks_DWF_DC_28()
        {
            var first = this.AddLogicalComponent("First");
            var second = this.AddLogicalComponent("Second");
            var delegation = AddExchange(this.LogicalComponents, "Sideways", ComponentExchangeKind.DELEGATION, AddPort(first, "Out"), AddPort(second, "In"));

            var results = RuleRunner.Run("DWF_DC_28", this.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { delegation }));
                Assert.That(results[0].Message, Is.EqualTo("Component Exchange 'Sideways' is a delegation that does not go from a component to something directly inside it: it delegates nothing."));
            });
        }

        [Test]
        [Meets("DWF_DC_28")]
        public void Verify_that_delegations_to_what_is_inside_or_deployed_meet_DWF_DC_28()
        {
            var controller = this.AddLogicalComponent("Controller");
            var channel = AddLogicalComponent(controller, "Channel");
            AddExchange(this.LogicalComponents, "Down", ComponentExchangeKind.DELEGATION, AddPort(controller, "Outside"), AddPort(channel, "Inside"));

            var board = this.AddPhysicalComponent("Board", PhysicalComponentNature.NODE);
            var software = this.AddPhysicalComponent("Software", PhysicalComponentNature.BEHAVIOR);
            Deploy(PartOf(board), PartOf(software));
            AddExchange(this.PhysicalComponents, "To deployed", ComponentExchangeKind.DELEGATION, PartOf(board), PartOf(software));

            AddExchange(this.LogicalComponents, "Flow", ComponentExchangeKind.FLOW, null, null);

            Assert.That(RuleRunner.Run("DWF_DC_28", this.Project), Is.Empty);
        }

        [Test]
        [Breaks("DWF_DC_29")]
        public void Verify_that_a_functional_exchange_against_the_ports_breaks_DWF_DC_29()
        {
            var (exchange, forward, backward) = this.AddExchangeWithFunctions(OrientationPortKind.OUT, OrientationPortKind.IN);
            Carry(exchange, forward);
            Carry(exchange, backward);

            var results = RuleRunner.Run("DWF_DC_29", this.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { exchange }));
                Assert.That(results[0].Message, Is.EqualTo("Component Exchange 'Data' carries Functional Exchange 'Backward', which does not go between its ends in a direction that its ports allow."));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new IAurigaElement[] { backward }));
            });
        }

        [Test]
        [Breaks("DWF_DC_29")]
        public void Verify_that_functional_exchanges_of_other_components_break_DWF_DC_29()
        {
            var (exchange, _, _) = this.AddExchangeWithFunctions(OrientationPortKind.INOUT, OrientationPortKind.INOUT);
            var foreign = this.AddFunctionalExchange("Foreign", this.AddFunction("Read"), this.AddFunction("Show"));
            Carry(exchange, foreign);

            Assert.That(RuleRunner.Run("DWF_DC_29", this.Project).Select(result => result.RelatedElements.Single()), Is.EqualTo(new[] { foreign }));
        }

        [Test]
        [Breaks("DWF_DC_29")]
        public void Verify_that_an_exchange_between_parts_carries_only_from_source_to_target_for_DWF_DC_29()
        {
            var (exchange, forward, backward) = this.AddExchangeWithFunctions(null, null);
            exchange.Source = PartOf((LogicalComponent)exchange.Source.Container!);
            exchange.Target = PartOf((LogicalComponent)exchange.Target.Container!);
            Carry(exchange, forward);
            Carry(exchange, backward);

            Assert.That(RuleRunner.Run("DWF_DC_29", this.Project).Select(result => result.RelatedElements.Single()), Is.EqualTo(new[] { backward }));
        }

        [Test]
        [Meets("DWF_DC_29")]
        public void Verify_that_functional_exchanges_along_the_ports_meet_DWF_DC_29()
        {
            var (exchange, forward, backward) = this.AddExchangeWithFunctions(OrientationPortKind.INOUT, null);
            Carry(exchange, forward);
            Carry(exchange, backward);
            AddExchange(this.LogicalComponents, "Empty", ComponentExchangeKind.FLOW, null, null);

            Assert.That(RuleRunner.Run("DWF_DC_29", this.Project), Is.Empty);
        }

        [Test]
        [Meets("DWF_DC_29")]
        public void Verify_that_functions_of_components_inside_count_for_DWF_DC_29()
        {
            var (exchange, _, _) = this.AddExchangeWithFunctions(OrientationPortKind.OUT, OrientationPortKind.IN);
            var inner = this.AddFunction("Inner");
            Allocate(AddLogicalComponent((LogicalComponent)exchange.Source.Container!, "Channel"), inner);
            Carry(exchange, this.AddFunctionalExchange("From inside", inner, (LogicalFunction)this.LogicalRoot.OwnedFunctions.First(function => function.Name == "Receive")));

            Assert.That(RuleRunner.Run("DWF_DC_29", this.Project), Is.Empty);
        }

        [Test]
        [Breaks("DWF_DC_29")]
        public void Verify_that_a_functional_exchange_of_a_file_that_is_not_loaded_breaks_DWF_DC_29()
        {
            var (exchange, forward, _) = this.AddExchangeWithFunctions(OrientationPortKind.OUT, OrientationPortKind.IN);
            Carry(exchange, forward);
            var allocation = new ComponentExchangeFunctionalExchangeAllocation { Id = "elsewhere", SourceElement = exchange };
            exchange.OwnedComponentExchangeFunctionalExchangeAllocations.Add(allocation);
            PointToUnloadedFile(allocation, nameof(IAbstractTrace.TargetElement), "fa", "FunctionalExchange");

            var results = RuleRunner.Run("DWF_DC_29", this.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { exchange }));
                Assert.That(results[0].Message, Is.EqualTo("Component Exchange 'Data' carries a functional exchange of a file that is not loaded, which cannot be seen to go between its ends in a direction that its ports allow."));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new IAurigaElement[] { allocation }));
            });
        }

        [Test]
        [Breaks("DWF_DC_29")]
        public void Verify_that_a_physical_port_of_a_file_that_is_not_loaded_allows_no_direction_for_DWF_DC_29()
        {
            var (exchange, forward, backward) = this.AddExchangeWithFunctions(null, null);
            LeaveFromEndWithUnloadedPort(exchange, "cs", "PhysicalPort");
            Carry(exchange, forward);
            Carry(exchange, backward);

            Assert.That(RuleRunner.Run("DWF_DC_29", this.Project).Select(result => result.RelatedElements.Single()), Is.EqualTo(new[] { forward, backward }));
        }

        [Test]
        [Meets("DWF_DC_29")]
        public void Verify_that_a_component_port_of_a_file_that_is_not_loaded_allows_both_directions_for_DWF_DC_29()
        {
            var (exchange, forward, backward) = this.AddExchangeWithFunctions(null, null);
            LeaveFromEndWithUnloadedPort(exchange, "fa", "ComponentPort");
            Carry(exchange, forward);
            Carry(exchange, backward);

            Assert.That(RuleRunner.Run("DWF_DC_29", this.Project), Is.Empty);
        }

        [Test]
        [Breaks("DWF_DC_33")]
        public void Verify_that_a_component_exchange_of_a_file_that_is_not_loaded_breaks_DWF_DC_33()
        {
            var (path, between, _) = this.AddPathWithExchanges();
            Carry(path, between);

            // carried twice, and reported twice: Capella has an element of its own for each
            var first = new ComponentExchangeAllocation { Id = "first", SourceElement = path };
            var second = new ComponentExchangeAllocation { Id = "second", SourceElement = path };
            path.OwnedComponentExchangeAllocations.Add(first);
            path.OwnedComponentExchangeAllocations.Add(second);
            PointToUnloadedFile(first, nameof(IAbstractTrace.TargetElement), "fa", "ComponentExchange");
            PointToUnloadedFile(second, nameof(IAbstractTrace.TargetElement), "fa", "ComponentExchange");

            var results = RuleRunner.Run("DWF_DC_33", this.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { path, path }));
                Assert.That(results[0].Message, Is.EqualTo("Physical Path 'Route' carries a component exchange of a file that is not loaded, which cannot be seen to be an exchange between the components at its two ends."));
                Assert.That(results.Select(result => result.RelatedElements.Single()), Is.EqualTo(new IAurigaElement[] { first, second }));
            });
        }

        [Test]
        [Breaks("DWF_DC_33")]
        public void Verify_that_a_step_with_a_next_step_in_a_file_that_is_not_loaded_is_no_end_for_DWF_DC_33()
        {
            var (path, between, _) = this.AddPathWithExchanges();
            Carry(path, between);
            AddReferenceToUnloadedFile(path.OwnedPhysicalPathInvolvements.Last(), nameof(IPhysicalPathInvolvement.NextInvolvements));

            Assert.That(RuleRunner.Run("DWF_DC_33", this.Project).Select(result => result.RelatedElements.Single()), Is.EqualTo(new[] { between }));
        }

        [Test]
        [Breaks("DWF_DC_33")]
        public void Verify_that_a_physical_path_that_carries_an_exchange_of_other_components_breaks_DWF_DC_33()
        {
            var (path, between, elsewhere) = this.AddPathWithExchanges();
            Carry(path, between);
            Carry(path, elsewhere);

            // carried twice, and reported once
            path.OwnedComponentExchangeAllocations.Add(new ComponentExchangeAllocation { Id = "again", SourceElement = path, TargetElement = elsewhere });

            var results = RuleRunner.Run("DWF_DC_33", this.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { path }));
                Assert.That(results[0].Message, Is.EqualTo("Physical Path 'Route' carries Component Exchange 'Elsewhere', which is not an exchange between the components at its two ends."));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new IAurigaElement[] { elsewhere }));
            });
        }

        [Test]
        [Meets("DWF_DC_33")]
        public void Verify_that_a_physical_path_that_carries_an_exchange_between_its_ends_meets_DWF_DC_33()
        {
            var (path, between, _) = this.AddPathWithExchanges();
            Carry(path, between);
            AddPath((PhysicalComponent)path.Container!, "Idle");

            Assert.That(RuleRunner.Run("DWF_DC_33", this.Project), Is.Empty);
        }

        [Test]
        [Meets("DWF_DC_33")]
        public void Verify_that_the_ends_of_a_referenced_path_count_for_DWF_DC_33()
        {
            var (path, between, _) = this.AddPathWithExchanges();
            var outer = AddPath((PhysicalComponent)path.Container!, "Outer");
            outer.OwnedPhysicalPathInvolvements.Add(new PhysicalPathReference { Id = "reference", Involved = path });
            Carry(outer, between);

            Assert.That(RuleRunner.Run("DWF_DC_33", this.Project), Is.Empty);
        }

        [Test]
        [Breaks("DWF_DC_43")]
        public void Verify_that_a_component_exchange_without_a_kind_breaks_DWF_DC_43()
        {
            var unset = AddExchange(this.LogicalComponents, "Unset", ComponentExchangeKind.UNSET, null, null);
            var missing = AddExchange(this.LogicalComponents, "Missing", null, null, null);

            var results = RuleRunner.Run("DWF_DC_43", this.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { unset, missing }));
                Assert.That(results[0].Message, Is.EqualTo("Component Exchange 'Unset' has no kind: it is a flow, an assembly or a delegation."));
            });
        }

        [Test]
        [Meets("DWF_DC_43")]
        public void Verify_that_exchanges_with_a_kind_and_communication_means_meet_DWF_DC_43()
        {
            AddExchange(this.LogicalComponents, "Flow", ComponentExchangeKind.FLOW, null, null);
            this.AddEntity("Crew").OwnedCommunicationMeans.Add(new CommunicationMean { Id = "radio", Name = "Radio" });

            Assert.That(RuleRunner.Run("DWF_DC_43", this.Project), Is.Empty);
        }

        [Test]
        [Breaks("DWF_DC_45")]
        public void Verify_that_a_component_exchange_carried_by_two_links_breaks_DWF_DC_45()
        {
            var board = this.AddPhysicalComponent("Board", PhysicalComponentNature.NODE);
            var rack = this.AddPhysicalComponent("Rack", PhysicalComponentNature.NODE);
            var exchange = AddExchange(this.PhysicalComponents, "Data", ComponentExchangeKind.FLOW, null, null);
            Carry(this.AddLink("Cable", board, rack), exchange);
            Carry(this.AddLink("Spare", board, rack), exchange);

            var results = RuleRunner.Run("DWF_DC_45", this.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { exchange }));
                Assert.That(results[0].Message, Is.EqualTo("Component Exchange 'Data' is allocated 2 times: one physical link or physical path at most carries a component exchange."));
                Assert.That(results[0].RelatedElements, Has.Count.EqualTo(2));
            });
        }

        [Test]
        [Meets("DWF_DC_45")]
        public void Verify_that_a_component_exchange_carried_once_or_not_at_all_meets_DWF_DC_45()
        {
            var board = this.AddPhysicalComponent("Board", PhysicalComponentNature.NODE);
            var rack = this.AddPhysicalComponent("Rack", PhysicalComponentNature.NODE);
            Carry(this.AddLink("Cable", board, rack), AddExchange(this.PhysicalComponents, "Data", ComponentExchangeKind.FLOW, null, null));
            AddExchange(this.PhysicalComponents, "Free", ComponentExchangeKind.FLOW, null, null);

            Assert.That(RuleRunner.Run("DWF_DC_45", this.Project), Is.Empty);
        }

        /// <summary>
        /// Adds a physical path to a component.
        /// </summary>
        /// <param name="owner">the component that holds the path</param>
        /// <param name="name">the name, which is the identifier as well</param>
        /// <returns>the physical path</returns>
        private static PhysicalPath AddPath(PhysicalComponent owner, string name)
        {
            var path = new PhysicalPath { Id = name, Name = name };
            owner.OwnedPhysicalPath.Add(path);

            return path;
        }

        /// <summary>
        /// Adds a step to a physical path.
        /// </summary>
        /// <param name="path">the physical path</param>
        /// <param name="involved">what the step involves, or <c>null</c> for nothing</param>
        /// <returns>the step</returns>
        private static PhysicalPathInvolvement Involve(PhysicalPath path, IInvolvedElement? involved)
        {
            var involvement = new PhysicalPathInvolvement { Id = $"{path.Id}-{path.OwnedPhysicalPathInvolvements.Count}", Involved = involved! };
            path.OwnedPhysicalPathInvolvements.Add(involvement);

            return involvement;
        }

        /// <summary>
        /// Adds a physical link between two components, with a physical port on each.
        /// </summary>
        /// <param name="name">the name, which is the identifier as well</param>
        /// <param name="source">the component at one end</param>
        /// <param name="target">the component at the other end</param>
        /// <returns>the physical link</returns>
        private PhysicalLink AddLink(string name, PhysicalComponent source, PhysicalComponent target)
        {
            var link = new PhysicalLink { Id = name, Name = name };

            foreach (var component in new[] { source, target })
            {
                var port = new PhysicalPort { Id = $"{name}-{component.Name}", Name = $"{name} at {component.Name}" };
                component.OwnedFeatures.Add(port);
                link.LinkEnds.Add(port);
            }

            this.PhysicalComponents.OwnedPhysicalLinks.Add(link);

            return link;
        }

        /// <summary>
        /// Adds a logical function below the root function.
        /// </summary>
        /// <param name="name">the name, which is the identifier as well</param>
        /// <returns>the function</returns>
        private LogicalFunction AddFunction(string name)
        {
            var function = new LogicalFunction { Id = name, Name = name };
            this.LogicalRoot.OwnedFunctions.Add(function);

            return function;
        }

        /// <summary>
        /// Adds a functional exchange between two functions, from a new output port to a new input port.
        /// </summary>
        /// <param name="name">the name, which is the identifier as well</param>
        /// <param name="source">the function the exchange leaves</param>
        /// <param name="target">the function the exchange arrives at</param>
        /// <returns>the functional exchange</returns>
        private FunctionalExchange AddFunctionalExchange(string name, LogicalFunction source, LogicalFunction target)
        {
            var output = new FunctionOutputPort { Id = $"{name}-out", Name = "out" };
            source.Outputs.Add(output);
            var input = new FunctionInputPort { Id = $"{name}-in", Name = "in" };
            target.Inputs.Add(input);

            var exchange = new FunctionalExchange { Id = name, Name = name, Source = output, Target = input };
            this.LogicalRoot.OwnedFunctionalExchanges.Add(exchange);

            return exchange;
        }

        /// <summary>
        /// Allocates a function to a component.
        /// </summary>
        /// <param name="component">the component</param>
        /// <param name="function">the function</param>
        private static void Allocate(LogicalComponent component, LogicalFunction function)
        {
            component.OwnedFunctionalAllocation.Add(new ComponentFunctionalAllocation { Id = $"allocation-{component.Id}-{function.Id}", SourceElement = component, TargetElement = function });
        }

        /// <summary>
        /// Lets a component exchange carry a functional exchange.
        /// </summary>
        /// <param name="exchange">the component exchange</param>
        /// <param name="functionalExchange">the functional exchange</param>
        private static void Carry(ComponentExchange exchange, FunctionalExchange functionalExchange)
        {
            exchange.OwnedComponentExchangeFunctionalExchangeAllocations.Add(new ComponentExchangeFunctionalExchangeAllocation
            {
                Id = $"allocation-{exchange.Id}-{functionalExchange.Id}",
                SourceElement = exchange,
                TargetElement = functionalExchange,
            });
        }

        /// <summary>
        /// Lets a physical link or a physical path carry a component exchange.
        /// </summary>
        /// <param name="allocator">the physical link or the physical path</param>
        /// <param name="exchange">the component exchange</param>
        private static void Carry(IComponentExchangeAllocator allocator, ComponentExchange exchange)
        {
            allocator.OwnedComponentExchangeAllocations.Add(new ComponentExchangeAllocation
            {
                Id = $"allocation-{allocator.Id}-{exchange.Id}",
                SourceElement = allocator,
                TargetElement = exchange,
            });
        }

        /// <summary>
        /// Adds two logical components <c>Sender</c> and <c>Receiver</c> with a component exchange
        /// <c>Data</c> from a port of the first to a port of the second, a function allocated to each
        /// (<c>Send</c> and <c>Receive</c>), and a functional exchange in each direction between those.
        /// </summary>
        /// <param name="sourceOrientation">the direction of the port of the sender</param>
        /// <param name="targetOrientation">the direction of the port of the receiver</param>
        /// <returns>
        /// the component exchange, the functional exchange from sender to receiver, and the one back
        /// </returns>
        private (ComponentExchange Exchange, FunctionalExchange Forward, FunctionalExchange Backward) AddExchangeWithFunctions(OrientationPortKind? sourceOrientation, OrientationPortKind? targetOrientation)
        {
            var sender = this.AddLogicalComponent("Sender");
            var receiver = this.AddLogicalComponent("Receiver");
            var send = this.AddFunction("Send");
            var receive = this.AddFunction("Receive");
            Allocate(sender, send);
            Allocate(receiver, receive);

            var exchange = AddExchange(this.LogicalComponents, "Data", ComponentExchangeKind.FLOW, AddPort(sender, "Out", sourceOrientation), AddPort(receiver, "In", targetOrientation));

            return (exchange, this.AddFunctionalExchange("Forward", send, receive), this.AddFunctionalExchange("Backward", receive, send));
        }

        /// <summary>
        /// Lets a component exchange leave from an end object at the part of the component it left from, with
        /// a port that is in a file that is not loaded.
        /// </summary>
        /// <param name="exchange">the component exchange, which leaves from a port of a component</param>
        /// <param name="prefix">the prefix of the namespace of the class of the port</param>
        /// <param name="typeName">the name of the class the file gives for the port</param>
        private static void LeaveFromEndWithUnloadedPort(ComponentExchange exchange, string prefix, string typeName)
        {
            var end = new ComponentExchangeEnd { Id = "end", Part = PartOf((LogicalComponent)exchange.Source.Container!) };
            exchange.OwnedComponentExchangeEnds.Add(end);
            exchange.Source = end;
            PointToUnloadedFile(end, nameof(IComponentExchangeEnd.Port), prefix, typeName);
        }

        /// <summary>
        /// Adds two nodes with a physical link between them and a behaviour component deployed on each, a
        /// physical path <c>Route</c> from one node over the link to the other, a component exchange
        /// <c>Between</c> that connects the two deployed components, and a component exchange
        /// <c>Elsewhere</c> from one of them to a component that is deployed nowhere.
        /// </summary>
        /// <returns>the physical path and the two component exchanges</returns>
        private (PhysicalPath Path, ComponentExchange Between, ComponentExchange Elsewhere) AddPathWithExchanges()
        {
            var board = this.AddPhysicalComponent("Board", PhysicalComponentNature.NODE);
            var rack = this.AddPhysicalComponent("Rack", PhysicalComponentNature.NODE);
            var client = this.AddPhysicalComponent("Client", PhysicalComponentNature.BEHAVIOR);
            var server = this.AddPhysicalComponent("Server", PhysicalComponentNature.BEHAVIOR);
            var logger = this.AddPhysicalComponent("Logger", PhysicalComponentNature.BEHAVIOR);
            Deploy(PartOf(board), PartOf(client));
            Deploy(PartOf(rack), PartOf(server));

            var path = AddPath(board, "Route");
            var start = Involve(path, PartOf(board));
            var middle = Involve(path, this.AddLink("Cable", board, rack));
            var end = Involve(path, PartOf(rack));
            start.NextInvolvements.Add(middle);
            middle.NextInvolvements.Add(end);

            var between = AddExchange(this.PhysicalComponents, "Between", ComponentExchangeKind.FLOW, AddPort(client, "Request"), AddPort(server, "Serve"));
            var elsewhere = AddExchange(this.PhysicalComponents, "Elsewhere", ComponentExchangeKind.FLOW, AddPort(client, "Report"), AddPort(logger, "Log"));

            return (path, between, elsewhere);
        }
    }
}
