// ------------------------------------------------------------------------------------------------
// <copyright file="FunctionalChainExtensions.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Extensions
{
    using System.Collections.Generic;
    using System.Linq;
    using System;

    using Auriga.Core;
    using Auriga.Model.Capellacommon;
    using Auriga.Model.Capellacore;
    using Auriga.Model.Cs;
    using Auriga.Model.Ctx;
    using Auriga.Model.Epbs;
    using Auriga.Model.Fa;
    using Auriga.Model.Information.Datavalue;
    using Auriga.Model.Interaction;
    using Auriga.Model.La;
    using Auriga.Model.Modellingcore;
    using Auriga.Model.Oa;
    using Auriga.Model.Pa;

    /// <summary>
    /// Query extensions for <see cref="IFunctionalChain"/>, and for the sequence links between its involvements.
    /// </summary>
    public static class FunctionalChainExtensions
    {
        /// <summary>
        /// The sequence links that arrive at an end.
        /// </summary>
        /// <param name="end">the end of a sequence link</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the sequence links</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="end"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<ISequenceLink> QueryIncomingSequenceLinks(this ISequenceLinkEnd end, IModelIndex index)
        {
            Guard.NotNull(end, nameof(end));
            Guard.NotNull(index, nameof(index));

            return index.QueryReferencers<ISequenceLink>(end, nameof(ISequenceLink.Target));
        }

        /// <summary>
        /// The sequence links that leave an end.
        /// </summary>
        /// <param name="end">the end of a sequence link</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the sequence links</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="end"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<ISequenceLink> QueryOutgoingSequenceLinks(this ISequenceLinkEnd end, IModelIndex index)
        {
            Guard.NotNull(end, nameof(end));
            Guard.NotNull(index, nameof(index));

            return index.QueryReferencers<ISequenceLink>(end, nameof(ISequenceLink.Source));
        }

        /// <summary>
        /// The involved functions that come just before a sequence link: its source, or, when that is a
        /// control node, the nearest involved functions upstream of that node.
        /// </summary>
        /// <param name="link">the sequence link</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the involvements of those functions</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="link"/> or <paramref name="index"/> is <c>null</c></exception>
        public static HashSet<IFunctionalChainInvolvementFunction> QueryClosestSourceFunctions(this ISequenceLink link, IModelIndex index)
        {
            Guard.NotNull(link, nameof(link));
            Guard.NotNull(index, nameof(index));

            return ClosestFunctions(link, current => current.Source, end => end.QueryIncomingSequenceLinks(index));
        }

        /// <summary>
        /// The involved functions that come just after a sequence link: its target, or, when that is a
        /// control node, the nearest involved functions downstream of that node.
        /// </summary>
        /// <param name="link">the sequence link</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the involvements of those functions</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="link"/> or <paramref name="index"/> is <c>null</c></exception>
        public static HashSet<IFunctionalChainInvolvementFunction> QueryClosestTargetFunctions(this ISequenceLink link, IModelIndex index)
        {
            Guard.NotNull(link, nameof(link));
            Guard.NotNull(index, nameof(index));

            return ClosestFunctions(link, current => current.Target, end => end.QueryOutgoingSequenceLinks(index));
        }

        /// <summary>
        /// The involvement links that go from an involved function just before a sequence link to another
        /// involved function just after it.
        /// </summary>
        /// <param name="link">the sequence link</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the involvement links, each once</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="link"/> or <paramref name="index"/> is <c>null</c></exception>
        public static List<IFunctionalChainInvolvementLink> QueryLinksBetweenClosestFunctions(this ISequenceLink link, IModelIndex index)
        {
            Guard.NotNull(link, nameof(link));
            Guard.NotNull(index, nameof(index));

            var targets = link.QueryClosestTargetFunctions(index);

            return link.QueryClosestSourceFunctions(index)
                .SelectMany(function => function.QueryOutgoingInvolvementLinks(index)
                    .Where(candidate => candidate.Target != null && targets.Contains(candidate.Target) && !ReferenceEquals(candidate.Target, function)))
                .Distinct()
                .ToList();
        }

        /// <summary>
        /// The functional chains a functional chain refers to, directly or through the chains it refers to.
        /// </summary>
        /// <param name="chain">the functional chain</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the chains that are referred to, each once; the chain itself only when a chain refers back to it</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="chain"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IReadOnlyList<IFunctionalChain> QueryReferencedFunctionalChains(this IFunctionalChain chain, IModelIndex index)
        {
            Guard.NotNull(chain, nameof(chain));
            Guard.NotNull(index, nameof(index));

            var found = new List<IFunctionalChain>();
            var visited = new HashSet<IFunctionalChain> { chain };
            var pending = new Queue<IFunctionalChain>();
            pending.Enqueue(chain);

            while (pending.Count > 0)
            {
                foreach (var referenced in pending.Dequeue().QueryInvolvedFunctionalChainInvolvements(index).Select(involvement => involvement.Involved).OfType<IFunctionalChain>())
                {
                    if (!found.Contains(referenced))
                    {
                        found.Add(referenced);
                    }

                    if (visited.Add(referenced))
                    {
                        pending.Enqueue(referenced);
                    }
                }
            }

            return found;
        }

        /// <summary>
        /// Follows sequence links from one of them, through control nodes, to the nearest involved functions.
        /// </summary>
        /// <param name="link">the sequence link to start from</param>
        /// <param name="endOf">gives the end of a sequence link in the direction that is followed</param>
        /// <param name="continuations">gives the sequence links that go on from an end in that direction</param>
        /// <returns>the involvements of the functions that are reached</returns>
        private static HashSet<IFunctionalChainInvolvementFunction> ClosestFunctions(ISequenceLink link, Func<ISequenceLink, ISequenceLinkEnd?> endOf, Func<ISequenceLinkEnd, IEnumerable<ISequenceLink>> continuations)
        {
            var found = new HashSet<IFunctionalChainInvolvementFunction>();
            var visited = new HashSet<ISequenceLinkEnd>();
            var pending = new Stack<ISequenceLink>();
            pending.Push(link);

            while (pending.Count > 0)
            {
                var end = endOf(pending.Pop());

                if (end == null || !visited.Add(end))
                {
                    continue;
                }

                if (end is IFunctionalChainInvolvementFunction function)
                {
                    found.Add(function);
                }
                else
                {
                    foreach (var next in continuations(end))
                    {
                        pending.Push(next);
                    }
                }
            }

            return found;
        }
    }
}
