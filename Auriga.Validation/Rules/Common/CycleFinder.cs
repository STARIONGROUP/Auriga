// ------------------------------------------------------------------------------------------------
// <copyright file="CycleFinder.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Rules.Common
{
    using Auriga.Extensions;

    using System;
    using System.Collections.Generic;

    /// <summary>
    /// Finds the cycles of a directed graph, such as packages that depend on each other.
    /// </summary>
    internal static class CycleFinder
    {
        /// <summary>
        /// Finds the groups of nodes of a directed graph that can all reach each other, which is where the
        /// graph has cycles. A node on its own is not a group.
        /// </summary>
        /// <typeparam name="T">the type of the nodes</typeparam>
        /// <param name="nodes">the nodes to start from</param>
        /// <param name="successors">gives the nodes a node has an edge to</param>
        /// <returns>the groups of two or more nodes</returns>
        public static List<List<T>> FindCycles<T>(IEnumerable<T> nodes, Func<T, IEnumerable<T>> successors)
            where T : class
        {
            var search = new CycleSearch<T>(successors);

            foreach (var node in nodes)
            {
                search.Visit(node);
            }

            return search.Groups;
        }

        /// <summary>
        /// One search for the groups of nodes of a directed graph that can all reach each other. It walks
        /// the graph depth first without recursion, so that a long chain does not exhaust the stack.
        /// </summary>
        /// <typeparam name="T">the type of the nodes</typeparam>
        private sealed class CycleSearch<T>
            where T : class
        {
            /// <summary>
            /// Gives the nodes a node has an edge to.
            /// </summary>
            private readonly Func<T, IEnumerable<T>> successorsOf;

            /// <summary>
            /// The position at which each node was first reached.
            /// </summary>
            private readonly Dictionary<T, int> order = new Dictionary<T, int>();

            /// <summary>
            /// The earliest position each node can get back to.
            /// </summary>
            private readonly Dictionary<T, int> earliest = new Dictionary<T, int>();

            /// <summary>
            /// The nodes that were reached and are not yet in a group, in the order they were reached.
            /// </summary>
            private readonly Stack<T> pending = new Stack<T>();

            /// <summary>
            /// The nodes of <see cref="pending"/>, to look one up.
            /// </summary>
            private readonly HashSet<T> isPending = new HashSet<T>();

            /// <summary>
            /// The nodes from the start to the current one, each with the edges that are still to be followed.
            /// </summary>
            private readonly Stack<(T Node, IEnumerator<T> Successors)> path = new Stack<(T Node, IEnumerator<T> Successors)>();

            /// <summary>
            /// Initializes a new instance of the <see cref="CycleSearch{T}"/> class.
            /// </summary>
            /// <param name="successorsOf">gives the nodes a node has an edge to</param>
            public CycleSearch(Func<T, IEnumerable<T>> successorsOf)
            {
                this.successorsOf = successorsOf;
            }

            /// <summary>
            /// Gets the groups of two or more nodes that were found.
            /// </summary>
            public List<List<T>> Groups { get; } = new List<List<T>>();

            /// <summary>
            /// Searches the part of the graph that can be reached from a node, unless it was searched already.
            /// </summary>
            /// <param name="start">the node</param>
            public void Visit(T start)
            {
                if (start == null || this.order.ContainsKey(start))
                {
                    return;
                }

                this.Enter(start);

                while (this.path.Count > 0)
                {
                    var (node, successors) = this.path.Peek();

                    if (successors.MoveNext())
                    {
                        this.Follow(node, successors.Current);
                    }
                    else
                    {
                        this.Leave(node);
                    }
                }
            }

            /// <summary>
            /// Reaches a node for the first time.
            /// </summary>
            /// <param name="node">the node</param>
            private void Enter(T node)
            {
                var position = this.order.Count;

                this.order[node] = position;
                this.earliest[node] = position;
                this.pending.Push(node);
                this.isPending.Add(node);
                this.path.Push((node, this.successorsOf(node).GetEnumerator()));
            }

            /// <summary>
            /// Follows an edge.
            /// </summary>
            /// <param name="node">the node the edge leaves</param>
            /// <param name="successor">the node the edge arrives at</param>
            private void Follow(T node, T successor)
            {
                if (successor == null)
                {
                    return;
                }

                if (!this.order.ContainsKey(successor))
                {
                    this.Enter(successor);
                }
                else if (this.isPending.Contains(successor))
                {
                    this.earliest[node] = Math.Min(this.earliest[node], this.order[successor]);
                }
            }

            /// <summary>
            /// Leaves a node of which every edge was followed, and closes its group when it is the first node
            /// of one.
            /// </summary>
            /// <param name="node">the node</param>
            private void Leave(T node)
            {
                this.path.Pop().Successors.Dispose();

                if (this.path.Count > 0)
                {
                    var previous = this.path.Peek().Node;

                    this.earliest[previous] = Math.Min(this.earliest[previous], this.earliest[node]);
                }

                if (this.earliest[node] != this.order[node])
                {
                    return;
                }

                var group = new List<T>();
                T member;

                do
                {
                    member = this.pending.Pop();
                    this.isPending.Remove(member);
                    group.Add(member);
                }
                while (!ReferenceEquals(member, node));

                if (group.Count > 1)
                {
                    this.Groups.Add(group);
                }
            }
        }
    }
}
