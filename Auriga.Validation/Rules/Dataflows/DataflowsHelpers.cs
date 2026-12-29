// ------------------------------------------------------------------------------------------------
// <copyright file="DataflowsHelpers.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Rules.Dataflows
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    using Auriga.Core;
    using Auriga.Extensions;
    using Auriga.Model.Capellacore;
    using Auriga.Model.Cs;
    using Auriga.Model.Ctx;
    using Auriga.Model.Fa;
    using Auriga.Model.Information.Datavalue;
    using Auriga.Model.La;
    using Auriga.Model.Oa;
    using Auriga.Model.Pa;
    using Auriga.Validation.Rules.Common;

    /// <summary>
    /// Questions about functions, functional exchanges, functional chains and sequence links that the checks
    /// of the category <c>design/well-formedness/dataflows</c> ask.
    /// </summary>
    internal static class DataflowsHelpers
    {
        /// <summary>
        /// Stands for "no function" in the graph of the functions of a chain, where an exchange without a
        /// function at one end still counts as a node.
        /// </summary>
        private static readonly object NoFunction = new object();

        /// <summary>
        /// The names of the lists in which a package of functions holds its functions.
        /// </summary>
        private static readonly string[] FunctionLists =
        {
            nameof(IOperationalActivityPkg.OwnedOperationalActivities),
            nameof(ISystemFunctionPkg.OwnedSystemFunctions),
            nameof(ILogicalFunctionPkg.OwnedLogicalFunctions),
            nameof(IPhysicalFunctionPkg.OwnedPhysicalFunctions),
        };

        /// <summary>
        /// Tells whether a function has a sub-function in a file that is not loaded, directly or in one of
        /// its packages of functions.
        /// </summary>
        /// <param name="function">the function</param>
        /// <returns>whether there is such a sub-function</returns>
        internal static bool HasUnloadedSubFunction(IAbstractFunction function)
        {
            if (function.CountUnloaded(nameof(IAbstractFunction.OwnedFunctions)) > 0)
            {
                return true;
            }

            var pending = new Stack<IFunctionPkg>(function.QueryContainedElements().OfType<IFunctionPkg>());

            while (pending.Count > 0)
            {
                var package = pending.Pop();

                if (FunctionLists.Any(list => package.CountUnloaded(list) > 0))
                {
                    return true;
                }

                foreach (var nested in package.QueryContainedElements().OfType<IFunctionPkg>())
                {
                    pending.Push(nested);
                }
            }

            return false;
        }

        /// <summary>
        /// Tells whether the ends of a sequence link can be named in a message as Capella names them. Capella
        /// reads the name of the function of an involvement at an end, and fails when the involvement is in
        /// a file that is not loaded, or when what it involves is in such a file and is not a function.
        /// </summary>
        /// <param name="link">the sequence link</param>
        /// <returns>whether both ends can be named</returns>
        internal static bool CanNameEnds(ISequenceLink link)
        {
            return CanNameEnd(link.QueryEnd(nameof(ISequenceLink.Source), link.Source))
                   && CanNameEnd(link.QueryEnd(nameof(ISequenceLink.Target), link.Target));
        }

        /// <summary>
        /// The function a functional exchange belongs in: the nearest function that contains both the
        /// function it leaves and the function it arrives at, or the root function of the architecture when
        /// there is none.
        /// </summary>
        /// <param name="exchange">the functional exchange</param>
        /// <returns>the function, or <c>null</c> when it cannot be told</returns>
        internal static IAbstractFunction? QueryDefaultContainer(IFunctionalExchange exchange)
        {
            var source = exchange.Source.QueryRelatedFunction();

            if (source == null)
            {
                return null;
            }

            var target = exchange.Target.QueryRelatedFunction();
            var aboveTarget = target == null ? new List<IAurigaElement>() : target.QuerySelfAndAncestors().ToList();
            var common = source.QuerySelfAndAncestors().FirstOrDefault(aboveTarget.Contains);

            return common?.QuerySelfAndAncestors().OfType<IAbstractFunction>().FirstOrDefault()
                   ?? source.QueryBlockArchitecture().QueryRootFunction();
        }

        /// <summary>
        /// Describes an end of a sequence link for a message.
        /// </summary>
        /// <param name="link">the sequence link</param>
        /// <param name="propertyName">the name of the property of the end</param>
        /// <param name="value">the end, or <c>null</c></param>
        /// <returns>the description</returns>
        internal static string DescribeEnd(ISequenceLink link, string propertyName, ISequenceLinkEnd? value)
        {
            var end = link.QueryEnd(propertyName, value);

            if (end.IsAbsent)
            {
                return "nothing";
            }

            if (!(end.Element is IFunctionalChainInvolvementFunction function))
            {
                return end.IsUnloaded && !end.Is<IControlNode>() ? "an element of a file that is not loaded" : "a control node";
            }

            var involved = function.QueryInvolvedEnd();

            if (involved.Element != null)
            {
                return involved.Element.Describe();
            }

            return involved.IsUnloaded ? "a function of a file that is not loaded" : "an involvement without a function";
        }

        /// <summary>
        /// Tells whether a condition says something: it has a name, or an expression with a text.
        /// </summary>
        /// <param name="condition">the condition, or <c>null</c></param>
        /// <returns>whether the condition has a text</returns>
        internal static bool HasText(IConstraint? condition)
        {
            if (condition == null)
            {
                return false;
            }

            if (!string.IsNullOrEmpty(condition.Name))
            {
                return true;
            }

            return condition.OwnedSpecification switch
            {
                IOpaqueExpression expression => expression.Languages.Count > 0 && expression.Bodies.Count > 0 && !string.IsNullOrEmpty(expression.Bodies[0]),
                IAbstractExpressionValue => true,
                _ => false,
            };
        }

        /// <summary>
        /// Says what is wrong with an involvement of a functional chain.
        /// </summary>
        /// <param name="involvement">the involvement</param>
        /// <param name="index">the index of the model</param>
        /// <returns>what is wrong, or <c>null</c> when the involvement is valid</returns>
        internal static string? DescribeProblem(IFunctionalChainInvolvement involvement, IModelIndex index)
        {
            var involved = involvement.QueryInvolvedEnd();

            if (involved.IsAbsent)
            {
                return "it involves nothing";
            }

            if (involvement.QueryInvolver(index) == null)
            {
                return "it is not owned by a functional chain";
            }

            return involvement switch
            {
                IFunctionalChainReference => involved.Is<IFunctionalChain>() ? null : "it does not refer to a functional chain",
                IFunctionalChainInvolvementLink link => DescribeLinkProblem(link),
                IFunctionalChainInvolvementFunction function => DescribeFunctionProblem(function, index),
                _ => null,
            };
        }

        /// <summary>
        /// The involvements of a functional chain and of the chains it refers to, directly or through other
        /// chains.
        /// </summary>
        /// <param name="chain">the functional chain</param>
        /// <returns>the involvements</returns>
        internal static List<IFunctionalChainInvolvement> QueryFlatInvolvements(IFunctionalChain chain)
        {
            var involvements = new List<IFunctionalChainInvolvement>();
            var visited = new HashSet<IFunctionalChain>();
            var pending = new Queue<IFunctionalChain>();
            pending.Enqueue(chain);

            while (pending.Count > 0)
            {
                var current = pending.Dequeue();

                if (!visited.Add(current))
                {
                    continue;
                }

                foreach (var involvement in current.OwnedFunctionalChainInvolvements)
                {
                    if (involvement.Involved is IFunctionalChain referenced)
                    {
                        pending.Enqueue(referenced);
                    }

                    involvements.Add(involvement);
                }
            }

            return involvements;
        }

        /// <summary>
        /// Tells whether a functional chain is well formed: it has involvements, they and those of the chains
        /// it refers to are all valid, and the functional exchanges they involve connect all their functions
        /// into one whole.
        /// </summary>
        /// <param name="chain">the functional chain</param>
        /// <param name="index">the index of the model</param>
        /// <returns>whether the chain is well formed</returns>
        internal static bool IsWellFormed(IFunctionalChain chain, IModelIndex index)
        {
            if (chain.OwnedFunctionalChainInvolvements.Count == 0)
            {
                return false;
            }

            var edges = new List<(object Source, object Target)>();

            foreach (var involvement in QueryFlatInvolvements(chain))
            {
                if (DescribeProblem(involvement, index) != null)
                {
                    return false;
                }

                if (involvement is IFunctionalChainInvolvementLink)
                {
                    var involved = involvement.QueryInvolvedEnd();

                    if (involved.Is<IFunctionalExchange>())
                    {
                        edges.Add((AsNode(QueryFunctionOfExchange(involved, true)), AsNode(QueryFunctionOfExchange(involved, false))));
                    }
                }
            }

            return edges.Count > 0 && IsConnected(edges);
        }

        /// <summary>
        /// Tells whether the involvement links of a functional chain, with those of the chains it refers to,
        /// lead from an involved function back to itself. A chain that refers to itself, directly or through
        /// other chains, counts as a cycle too.
        /// </summary>
        /// <param name="chain">the functional chain</param>
        /// <returns>whether the chain contains a cycle</returns>
        internal static bool ContainsCycle(IFunctionalChain chain)
        {
            return new InvolvementGraph(chain).HasCycle();
        }

        /// <summary>
        /// Says what is wrong with an involvement link, apart from what holds for every involvement.
        /// </summary>
        /// <param name="link">the involvement link</param>
        /// <returns>what is wrong, or <c>null</c> when the link is valid</returns>
        private static string? DescribeLinkProblem(IFunctionalChainInvolvementLink link)
        {
            var involved = link.QueryInvolvedEnd();

            if (!(involved.Is<IFunctionalExchange>() || involved.Is<IAbstractFunction>()))
            {
                return "it involves neither a functional exchange nor a function";
            }

            if (link.QueryEnd(nameof(IFunctionalChainInvolvementLink.Source), link.Source).IsAbsent)
            {
                return "it has no source";
            }

            if (link.QueryEnd(nameof(IFunctionalChainInvolvementLink.Target), link.Target).IsAbsent)
            {
                return "it has no target";
            }

            // a target in a file that is not loaded involves nothing, as far as Capella can tell
            var next = link.Target == null ? default : link.Target.QueryInvolvedEnd();

            if (involved.Is<IFunctionalExchange>())
            {
                return AreSame(next, QueryFunctionOfExchange(involved, false)) ? null : "its target does not involve the function its functional exchange arrives at";
            }

            return AreSame(next, involved) ? null : "its target does not involve the function it involves itself";
        }

        /// <summary>
        /// Says what is wrong with the involvement of a function, apart from what holds for every
        /// involvement.
        /// </summary>
        /// <param name="function">the involvement of a function</param>
        /// <param name="index">the index of the model</param>
        /// <returns>what is wrong, or <c>null</c> when the involvement is valid</returns>
        private static string? DescribeFunctionProblem(IFunctionalChainInvolvementFunction function, IModelIndex index)
        {
            var involved = function.QueryInvolvedEnd();

            if (!involved.Is<IAbstractFunction>())
            {
                return "it does not involve a function";
            }

            var outgoing = function.QueryOutgoingInvolvementLinks(index).ToList();

            if (outgoing.Count == 0 && !function.QueryIncomingInvolvementLinks(index).Any())
            {
                return "no involvement link arrives at it or leaves it";
            }

            foreach (var next in outgoing)
            {
                var nextInvolved = next.QueryInvolvedEnd();

                if (nextInvolved.Is<IFunctionalExchange>())
                {
                    if (!AreSame(involved, QueryFunctionOfExchange(nextInvolved, true)))
                    {
                        return "an involvement link that leaves it involves a functional exchange that does not leave its function";
                    }
                }
                else if (nextInvolved.Is<IAbstractFunction>() && !AreSame(involved, nextInvolved))
                {
                    return "an involvement link that leaves it involves another function";
                }
            }

            return null;
        }

        /// <summary>
        /// Tells whether two ends of references are the same element, or are both nothing. An element of a
        /// file that is not loaded is the same as no other: Capella keeps a separate empty element for each
        /// reference to it.
        /// </summary>
        /// <param name="one">the one end</param>
        /// <param name="other">the other end</param>
        /// <returns>whether Capella sees the same element at both ends</returns>
        private static bool AreSame(ReferenceEnd one, ReferenceEnd other)
        {
            return !one.IsUnloaded && !other.IsUnloaded && ReferenceEquals(one.Element, other.Element);
        }

        /// <summary>
        /// The function a functional exchange leaves or arrives at, as Capella sees it: the function that
        /// holds its port, or the operational activity at that end. A port of a file that is not loaded is in
        /// no function, and an exchange of such a file has no ends.
        /// </summary>
        /// <param name="involved">the functional exchange, which may be in a file that is not loaded</param>
        /// <param name="leaves">whether the function the exchange leaves is asked for, and not the one it arrives at</param>
        /// <returns>the function, an operational activity of a file that is not loaded, or nothing</returns>
        private static ReferenceEnd QueryFunctionOfExchange(ReferenceEnd involved, bool leaves)
        {
            if (!(involved.Element is IFunctionalExchange exchange))
            {
                return default;
            }

            var end = leaves
                ? exchange.QueryEnd(nameof(IFunctionalExchange.Source), exchange.Source)
                : exchange.QueryEnd(nameof(IFunctionalExchange.Target), exchange.Target);

            if (end.IsUnloaded)
            {
                return string.Equals(end.TypeName, nameof(OperationalActivity), StringComparison.Ordinal) ? end : default;
            }

            return new ReferenceEnd(leaves ? exchange.QuerySourceFunction() : exchange.QueryTargetFunction());
        }

        /// <summary>
        /// The node that stands for a function in the graph of the functions of a chain.
        /// </summary>
        /// <param name="function">the function, a function of a file that is not loaded, or nothing</param>
        /// <returns>the node; a new one for each function of a file that is not loaded</returns>
        private static object AsNode(ReferenceEnd function)
        {
            return function.IsUnloaded ? new object() : function.Element ?? NoFunction;
        }

        /// <summary>
        /// Tells whether one end of a sequence link can be named in a message as Capella names it.
        /// </summary>
        /// <param name="end">the end of the sequence link</param>
        /// <returns>whether Capella can name it</returns>
        private static bool CanNameEnd(ReferenceEnd end)
        {
            if (end.IsUnloaded)
            {
                return !string.Equals(end.TypeName, nameof(FunctionalChainInvolvementFunction), StringComparison.Ordinal);
            }

            if (!(end.Element is IFunctionalChainInvolvementFunction function))
            {
                return true;
            }

            var involved = function.QueryInvolvedEnd();

            return !involved.IsUnloaded || involved.TypeName == null || involved.Is<IAbstractFunction>();
        }

        /// <summary>
        /// Tells whether the edges of a graph hang together when their direction is ignored.
        /// </summary>
        /// <param name="edges">the edges, at least one</param>
        /// <returns>whether every node an edge leaves can be reached from the first one</returns>
        private static bool IsConnected(List<(object Source, object Target)> edges)
        {
            var reached = new HashSet<object> { edges[0].Source };
            var grown = true;

            while (grown)
            {
                grown = false;

                foreach (var (source, target) in edges)
                {
                    if (reached.Contains(source) != reached.Contains(target))
                    {
                        reached.Add(source);
                        reached.Add(target);
                        grown = true;
                    }
                }
            }

            return edges.All(edge => reached.Contains(edge.Source));
        }

        /// <summary>
        /// The involved functions of a functional chain and of the chains it refers to, with the involvement
        /// links between them. A function of a chain that is referred to occurs once for each way the chain
        /// is reached.
        /// </summary>
        private sealed class InvolvementGraph
        {
            /// <summary>
            /// The occurrences of the involved functions.
            /// </summary>
            private readonly List<Vertex> vertices = new List<Vertex>();

            /// <summary>
            /// The chains that are being read, from the outermost to the innermost.
            /// </summary>
            private readonly List<IFunctionalChain> open = new List<IFunctionalChain>();

            /// <summary>
            /// Whether a chain refers to itself, directly or through other chains.
            /// </summary>
            private bool isRecursive;

            /// <summary>
            /// Initializes a new instance of the <see cref="InvolvementGraph"/> class.
            /// </summary>
            /// <param name="chain">the functional chain</param>
            public InvolvementGraph(IFunctionalChain chain)
            {
                var path = new List<IFunctionalChainReference>();

                this.Read(chain, path, this.AddVertex);
                this.Read(chain, path, this.AddEdge);
            }

            /// <summary>
            /// Tells whether the involvement links lead from a function back to itself.
            /// </summary>
            /// <returns>whether there is a cycle</returns>
            public bool HasCycle()
            {
                if (this.isRecursive)
                {
                    return true;
                }

                var done = new HashSet<Vertex>();

                return this.vertices.Any(vertex => !done.Contains(vertex) && LeadsBack(vertex, done));
            }

            /// <summary>
            /// Tells whether the links from a function lead back to a function on the way.
            /// </summary>
            /// <param name="start">the occurrence of a function to start from</param>
            /// <param name="done">the occurrences that were followed to the end already</param>
            /// <returns>whether there is a cycle</returns>
            private static bool LeadsBack(Vertex start, HashSet<Vertex> done)
            {
                var onPath = new HashSet<Vertex> { start };
                var path = new Stack<(Vertex Vertex, int Next)>();
                path.Push((start, 0));

                while (path.Count > 0)
                {
                    var (vertex, next) = path.Pop();

                    if (next == vertex.Successors.Count)
                    {
                        onPath.Remove(vertex);
                        done.Add(vertex);
                        continue;
                    }

                    path.Push((vertex, next + 1));

                    var successor = vertex.Successors[next];

                    if (onPath.Contains(successor))
                    {
                        return true;
                    }

                    if (!done.Contains(successor))
                    {
                        onPath.Add(successor);
                        path.Push((successor, 0));
                    }
                }

                return false;
            }

            /// <summary>
            /// Visits the involvements of a chain and of the chains it refers to.
            /// </summary>
            /// <param name="chain">the functional chain</param>
            /// <param name="path">the references that lead to the chain, the innermost first</param>
            /// <param name="visit">what to do with an involvement and the references that lead to it</param>
            private void Read(IFunctionalChain chain, List<IFunctionalChainReference> path, Action<IFunctionalChainInvolvement, List<IFunctionalChainReference>> visit)
            {
                this.open.Add(chain);

                foreach (var involvement in chain.OwnedFunctionalChainInvolvements)
                {
                    visit(involvement, path);

                    if (involvement is IFunctionalChainReference { Involved: IFunctionalChain referenced } reference)
                    {
                        if (this.open.Contains(referenced))
                        {
                            this.isRecursive = true;
                        }
                        else
                        {
                            path.Insert(0, reference);
                            this.Read(referenced, path, visit);
                            path.RemoveAt(0);
                        }
                    }
                }

                this.open.RemoveAt(this.open.Count - 1);
            }

            /// <summary>
            /// Adds an occurrence of an involved function.
            /// </summary>
            /// <param name="involvement">the involvement</param>
            /// <param name="path">the references that lead to it, the innermost first</param>
            private void AddVertex(IFunctionalChainInvolvement involvement, List<IFunctionalChainReference> path)
            {
                if (involvement is IFunctionalChainInvolvementFunction function && this.Find(function, path) == null)
                {
                    this.vertices.Add(new Vertex(function, path.ToArray()));
                }
            }

            /// <summary>
            /// Adds the link between two occurrences of involved functions, when both are known. A link that
            /// reaches an end through a reference of a file that is not loaded leads to no known occurrence.
            /// </summary>
            /// <param name="involvement">the involvement</param>
            /// <param name="path">the references that lead to it, the innermost first</param>
            private void AddEdge(IFunctionalChainInvolvement involvement, List<IFunctionalChainReference> path)
            {
                if (involvement is IFunctionalChainInvolvementLink link
                    && link.CountUnloaded(nameof(IFunctionalChainInvolvementLink.SourceReferenceHierarchy)) == 0
                    && link.CountUnloaded(nameof(IFunctionalChainInvolvementLink.TargetReferenceHierarchy)) == 0)
                {
                    var source = this.Find(link.Source, link.SourceReferenceHierarchy.Concat(path).ToList());
                    var target = this.Find(link.Target, link.TargetReferenceHierarchy.Concat(path).ToList());

                    if (source != null && target != null)
                    {
                        source.Successors.Add(target);
                    }
                }
            }

            /// <summary>
            /// Finds an occurrence of an involved function.
            /// </summary>
            /// <param name="function">the involvement of the function, or <c>null</c></param>
            /// <param name="path">the references that lead to it, the innermost first</param>
            /// <returns>the occurrence, or <c>null</c></returns>
            private Vertex? Find(IFunctionalChainInvolvementFunction? function, List<IFunctionalChainReference> path)
            {
                return function == null
                    ? null
                    : this.vertices.Find(vertex => ReferenceEquals(vertex.Function, function) && vertex.Path.SequenceEqual(path));
            }
        }

        /// <summary>
        /// An occurrence of an involved function in a functional chain.
        /// </summary>
        private sealed class Vertex
        {
            /// <summary>
            /// Initializes a new instance of the <see cref="Vertex"/> class.
            /// </summary>
            /// <param name="function">the involvement of the function</param>
            /// <param name="path">the references that lead to it, the innermost first</param>
            public Vertex(IFunctionalChainInvolvementFunction function, IFunctionalChainReference[] path)
            {
                this.Function = function;
                this.Path = path;
            }

            /// <summary>
            /// Gets the involvement of the function.
            /// </summary>
            public IFunctionalChainInvolvementFunction Function { get; }

            /// <summary>
            /// Gets the references that lead to the function, the innermost first.
            /// </summary>
            public IFunctionalChainReference[] Path { get; }

            /// <summary>
            /// Gets the occurrences that an involvement link leads to from this one.
            /// </summary>
            public List<Vertex> Successors { get; } = new List<Vertex>();
        }
    }
}
