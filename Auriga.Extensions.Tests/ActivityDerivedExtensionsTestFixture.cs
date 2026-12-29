// ------------------------------------------------------------------------------------------------
// <copyright file="ActivityDerivedExtensionsTestFixture.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Extensions.Tests
{
    using System.Collections.Generic;
    using System.Linq;

    using Auriga.Core;
    using Auriga.Model.Activity;
    using Auriga.Model.Fa;
    using Auriga.Model.Interaction;
    using Auriga.Model.La;
    using Auriga.Model.Modellingcore;
    using Auriga.Model.Oa;

    using NUnit.Framework;

    /// <summary>
    /// Tests the derived features of the package <c>activity</c>.
    /// </summary>
    [TestFixture]
    public class ActivityDerivedExtensionsTestFixture
    {
        [Test]
        public void Verify_that_the_edges_of_a_node_are_found()
        {
            var root = new LogicalFunction { Id = "root" };
            var first = new LogicalFunction { Id = "first" };
            var second = new LogicalFunction { Id = "second" };
            var exchange = new FunctionalExchange { Id = "exchange", Source = first, Target = second };
            root.OwnedFunctions.Add(first);
            root.OwnedFunctions.Add(second);
            root.OwnedFunctionalExchanges.Add(exchange);

            var index = ModelIndex.Create(root);

            Assert.Multiple(() =>
            {
                Assert.That(first.QueryOutgoing(index), Is.EqualTo(new[] { exchange }));
                Assert.That(first.QueryIncoming(index), Is.Empty);
                Assert.That(second.QueryIncoming(index), Is.EqualTo(new[] { exchange }));
                Assert.That(second.QueryOutgoing(index), Is.Empty);
            });
        }

        [Test]
        public void Verify_that_the_partition_of_a_node_and_of_an_edge_is_found()
        {
            var partition = new Swimlane { Id = "partition" };
            var node = new OperationalActivity { Id = "node" };
            var edge = new FunctionalExchange { Id = "edge" };
            partition.OwnedNodes.Add(node);
            partition.OwnedEdges.Add(edge);

            var index = ModelIndex.Create(partition);

            Assert.Multiple(() =>
            {
                Assert.That(node.QueryInActivityPartition(index), Is.SameAs(partition));
                Assert.That(node.QueryInInterruptibleRegion(index), Is.Null);
                Assert.That(node.QueryInStructuredNode(index), Is.Null);
                Assert.That(edge.QueryInActivityPartition(index), Is.SameAs(partition));
                Assert.That(edge.QueryInInterruptibleRegion(index), Is.Null);
                Assert.That(edge.QueryInStructuredNode(index), Is.Null);
                Assert.That(new OperationalActivity().QueryInActivityPartition(index), Is.Null);
                Assert.That(new FunctionalExchange().QueryInActivityPartition(index), Is.Null);
            });
        }

        [Test]
        public void Verify_that_the_region_and_the_structured_node_of_a_node_and_of_an_edge_are_found()
        {
            var group = new StructuredRegion { Id = "group" };
            var node = new OperationalActivity { Id = "node" };
            var edge = new FunctionalExchange { Id = "edge" };
            group.OwnedNodes.Add(node);
            group.OwnedEdges.Add(edge);

            var index = ModelIndex.Create(group);

            Assert.Multiple(() =>
            {
                Assert.That(node.QueryInInterruptibleRegion(index), Is.SameAs(group));
                Assert.That(node.QueryInStructuredNode(index), Is.SameAs(group));
                Assert.That(edge.QueryInInterruptibleRegion(index), Is.SameAs(group));
                Assert.That(edge.QueryInStructuredNode(index), Is.SameAs(group));
            });
        }

        [Test]
        public void Verify_that_the_structured_nodes_of_an_activity_are_found()
        {
            var activity = new FunctionSpecification { Id = "activity" };
            var partition = new Swimlane { Id = "partition" };
            var structured = new StructuredRegion { Id = "structured" };
            activity.OwnedGroups.Add(partition);
            activity.OwnedGroups.Add(structured);

            var index = ModelIndex.Create(activity);

            Assert.Multiple(() =>
            {
                Assert.That(activity.QueryOwnedStructuredNodes(index), Is.EqualTo(new[] { structured }));
                Assert.That(new FunctionSpecification().QueryOwnedStructuredNodes(index), Is.Empty);
            });
        }

        [Test]
        public void Verify_that_the_edges_that_realize_an_exchange_are_found()
        {
            var specification = new FunctionalExchangeSpecification { Id = "specification" };
            var exchange = new FunctionalExchange { Id = "exchange", RealizedFlow = specification };
            var trace = new AbstractCapabilityExtend { Id = "trace", RealizedFlow = specification };
            specification.Realizations.Add(trace);
            specification.Realizations.Add(exchange);

            var index = ModelIndex.Create(specification);

            Assert.Multiple(() =>
            {
                Assert.That(specification.QueryRealizingActivityFlows(index), Is.EqualTo(new[] { exchange }));
                Assert.That(new FunctionalExchangeSpecification().QueryRealizingActivityFlows(index), Is.Empty);
            });
        }

        [Test]
        public void Verify_that_the_partitions_around_and_inside_a_partition_are_found()
        {
            var outer = new Swimlane { Id = "outer" };
            var inner = new Swimlane { Id = "inner" };
            var region = new StructuredRegion { Id = "region" };
            var assigned = new Swimlane { Id = "assigned", SuperGroup = outer };
            outer.SubGroups.Add(inner);
            outer.SubGroups.Add(region);

            var index = ModelIndex.Create(outer);

            Assert.Multiple(() =>
            {
                Assert.That(outer.QuerySubPartitions(index), Is.EqualTo(new IActivityPartition[] { inner, region }));
                Assert.That(inner.QuerySubPartitions(index), Is.Empty);
                Assert.That(inner.QuerySuperPartition(index), Is.SameAs(outer));
                Assert.That(assigned.QuerySuperPartition(index), Is.SameAs(outer));
                Assert.That(outer.QuerySuperPartition(index), Is.Null);
            });
        }

        /// <summary>
        /// A group that is a structured node and an interruptible region as well. The metamodel has no class
        /// for either of these, so this one stands in for both.
        /// </summary>
        private sealed class StructuredRegion : Swimlane, IStructuredActivityNode, IInterruptibleActivityRegion
        {
            /// <summary>
            /// Gets or sets the context.
            /// </summary>
            public IAbstractType? Context { get; set; }

            /// <summary>
            /// Gets the partition this node is in, which is not calculated.
            /// </summary>
            public IActivityPartition? InActivityPartition => null;

            /// <summary>
            /// Gets the interruptible region this node is in, which is not calculated.
            /// </summary>
            public IInterruptibleActivityRegion? InInterruptibleRegion => null;

            /// <summary>
            /// Gets the structured node this node is in, which is not calculated.
            /// </summary>
            public IInterruptibleActivityRegion? InStructuredNode => null;

            /// <summary>
            /// Gets the edges that arrive, which are not calculated.
            /// </summary>
            public IEnumerable<IActivityEdge> Incoming => Enumerable.Empty<IActivityEdge>();

            /// <summary>
            /// Gets the edges that leave, which are not calculated.
            /// </summary>
            public IEnumerable<IActivityEdge> Outgoing => Enumerable.Empty<IActivityEdge>();

            /// <summary>
            /// Gets the inputs.
            /// </summary>
            public IContainerList<IInputPin> Inputs { get; }

            /// <summary>
            /// Gets the outputs.
            /// </summary>
            public IContainerList<IOutputPin> Outputs { get; }

            /// <summary>
            /// Gets the handlers.
            /// </summary>
            public IContainerList<IExceptionHandler> OwnedHandlers { get; }

            /// <summary>
            /// Gets the edges that interrupt the region.
            /// </summary>
            public List<IActivityEdge> InterruptingEdges { get; } = new List<IActivityEdge>();

            /// <summary>
            /// Gets or sets the condition that holds afterwards.
            /// </summary>
            public IAbstractConstraint? LocalPostcondition { get; set; }

            /// <summary>
            /// Gets or sets the condition that holds before.
            /// </summary>
            public IAbstractConstraint? LocalPrecondition { get; set; }

            /// <summary>
            /// Initializes a new instance of the <see cref="StructuredRegion"/> class.
            /// </summary>
            public StructuredRegion()
            {
                this.Inputs = new ContainerList<IInputPin>(this);
                this.Outputs = new ContainerList<IOutputPin>(this);
                this.OwnedHandlers = new ContainerList<IExceptionHandler>(this);
            }
        }

        [Test]
        public void Verify_that_a_function_with_ports_gives_the_edges_at_its_ports()
        {
            var root = new Auriga.Model.La.LogicalFunction { Id = "root" };
            var first = new Auriga.Model.La.LogicalFunction { Id = "first" };
            var second = new Auriga.Model.La.LogicalFunction { Id = "second" };
            var output = new Auriga.Model.Fa.FunctionOutputPort { Id = "output" };
            var input = new Auriga.Model.Fa.FunctionInputPort { Id = "input" };
            first.Outputs.Add(output);
            second.Inputs.Add(input);
            root.OwnedFunctions.Add(first);
            root.OwnedFunctions.Add(second);

            var atPorts = new Auriga.Model.Fa.FunctionalExchange { Id = "atPorts", Source = output, Target = input };
            var atFunctions = new Auriga.Model.Fa.FunctionalExchange { Id = "atFunctions", Source = first, Target = second };
            var back = new Auriga.Model.Fa.FunctionalExchange { Id = "back", Source = second, Target = first };
            root.OwnedFunctionalExchanges.Add(atPorts);
            root.OwnedFunctionalExchanges.Add(atFunctions);
            root.OwnedFunctionalExchanges.Add(back);

            var index = ModelIndex.Create(root);

            Assert.Multiple(() =>
            {
                Assert.That(first.QueryOutgoing(index), Is.EqualTo(new[] { atPorts }), "a function with output ports gives the edges at those ports only");
                Assert.That(second.QueryIncoming(index), Is.EqualTo(new[] { atPorts }));
                Assert.That(first.QueryIncoming(index), Is.EqualTo(new[] { back }), "a function without input ports gives the edges at the function itself");
                Assert.That(second.QueryOutgoing(index), Is.EqualTo(new[] { back }));
            });
        }
    }
}
