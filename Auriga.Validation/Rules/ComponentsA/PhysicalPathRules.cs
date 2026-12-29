// ------------------------------------------------------------------------------------------------
// <copyright file="PhysicalPathRules.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Rules.ComponentsA
{
    using System.Collections.Generic;
    using System.Linq;

    using Auriga.Extensions;
    using Auriga.Model.Capellacore;
    using Auriga.Model.Cs;
    using Auriga.Validation.Rules.Common;

    /// <summary>
    /// The check of the category <c>design/well-formedness/components</c> on a physical path: the chain of
    /// parts and physical links it is made of.
    /// </summary>
    public sealed class PhysicalPathRules : RuleChecker
    {
        /// <summary>
        /// DWF_DC_03: a physical path is a chain of parts and physical links: it involves something, each
        /// involvement is valid, the parts and links hang together, it has a start, and it has no cycle. The
        /// first of these that fails is reported. A part, a physical link or a physical path of a file that
        /// is not loaded is something an involvement involves, but it is connected to nothing.
        /// </summary>
        /// <param name="element">the physical path</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_DC_03")]
        public IEnumerable<Violation> CheckPhysicalPathIsValid(IPhysicalPath element, IValidationContext context)
        {
            var index = context.Index;

            if (element.OwnedPhysicalPathInvolvements.Count == 0)
            {
                yield return Violation(element, $"{element.Describe()} involves nothing.");

                yield break;
            }

            var invalid = element.OwnedPhysicalPathInvolvements
                .Select(involvement => (Involvement: involvement, Reason: QueryInvalidity(involvement, index)))
                .Where(pair => pair.Reason != null)
                .ToList();

            if (invalid.Count > 0)
            {
                var reasons = string.Join("; ", invalid.Select(pair => $"{DescribeInvolvement(pair.Involvement)} {pair.Reason}"));

                yield return Violation(
                    element,
                    $"{element.Describe()} has {invalid.Count} involvement(s) that are not valid: {reasons}.",
                    invalid.Select(pair => pair.Involvement).ToArray());

                yield break;
            }

            var problem = QueryProblemOfChain(element, index);

            if (problem != null)
            {
                yield return Violation(element, $"{element.Describe()} {problem}.");
            }
        }

        /// <summary>
        /// What is wrong with the chain of a physical path whose own involvements are valid.
        /// </summary>
        /// <param name="path">the physical path</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the problem, as the end of a sentence about the path, or <c>null</c></returns>
        private static string? QueryProblemOfChain(IPhysicalPath path, IModelIndex index)
        {
            if (!IsWellFormed(path, index))
            {
                return "is not well formed: its parts and physical links do not make one connected chain";
            }

            var starts = path.OwnedPhysicalPathInvolvements
                .Where(involvement => !involvement.QueryInvolvedEnd().IsAbsent && !involvement.QueryPreviousInvolvements(index).Any())
                .ToList();

            if (starts.Count == 0)
            {
                return "has no involvement to start from: every involvement comes after another one";
            }

            return starts.Exists(ReachesAnInvolvementTwice) ? "contains a cycle" : null;
        }

        /// <summary>
        /// Describes an involvement by what it involves.
        /// </summary>
        /// <param name="involvement">the involvement</param>
        /// <returns>the description</returns>
        private static string DescribeInvolvement(IPhysicalPathInvolvement involvement)
        {
            var involved = involvement.QueryInvolvedEnd();

            return involved.IsAbsent ? "an involvement" : $"the involvement of {involved.Describe()}";
        }

        /// <summary>
        /// What makes an involvement of a physical path not valid.
        /// </summary>
        /// <param name="involvement">the involvement</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the reason, as the end of a sentence about the involvement, or <c>null</c> when it is valid</returns>
        private static string? QueryInvalidity(IPhysicalPathInvolvement involvement, IModelIndex index)
        {
            var involved = involvement.QueryInvolvedEnd();

            if (!involved.Is<IAbstractPathInvolvedElement>())
            {
                return "involves nothing";
            }

            if (involvement is IPhysicalPathReference)
            {
                if (!involved.Is<IPhysicalPath>())
                {
                    return "refers to something that is not a physical path";
                }
            }
            else if (!involved.Is<IPart>() && !involved.Is<IPhysicalLink>())
            {
                return "involves neither a part nor a physical link";
            }

            var next = involvement.NextInvolvements.Where(following => following != null).ToList();

            if (involved.Is<IPhysicalLink>() && next.Count != 1)
            {
                return "involves a physical link and does not have exactly one involvement after it";
            }

            if (involved.Is<IPart>() && next.Count == 0 && !involvement.QueryPreviousInvolvements(index).Any())
            {
                return "involves a part and is connected to nothing";
            }

            return next.Select(following => QueryInvalidityOfStep(involvement, following, index)).FirstOrDefault(reason => reason != null);
        }

        /// <summary>
        /// What makes the step from an involvement to one that comes after it not valid.
        /// </summary>
        /// <param name="involvement">the involvement</param>
        /// <param name="next">an involvement that comes after it</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the reason, as the end of a sentence about the involvement, or <c>null</c> when the step is valid</returns>
        private static string? QueryInvalidityOfStep(IPhysicalPathInvolvement involvement, IPhysicalPathInvolvement next, IModelIndex index)
        {
            var involved = involvement.QueryInvolvedEnd();
            var following = next.QueryInvolvedEnd();

            if (involved.Is<IPart>())
            {
                if (!following.Is<IPhysicalLink>())
                {
                    return "involves a part and is followed by something that is not a physical link";
                }

                return IsAtEndOfLink(involved.Element as IPart, following.Element as IPhysicalLink, index) ? null : "involves a part that is not at an end of the physical link that follows";
            }

            if (involved.Is<IPhysicalLink>())
            {
                if (!following.Is<IPart>() && !following.Is<IPhysicalPath>())
                {
                    return "involves a physical link and is followed by something that is neither a part nor a physical path";
                }

                return HaveCommonLink(involvement, next, index) ? null : "involves a physical link that does not arrive at what follows";
            }

            if (involved.Is<IPhysicalPath>())
            {
                return HaveCommonLink(involvement, next, index) ? null : "refers to a physical path that is not connected to what follows";
            }

            return null;
        }

        /// <summary>
        /// Tells whether a part is at an end of a physical link. A part or a link of a file that is not
        /// loaded is at no end and has no end: Capella compares the empty element it keeps for it, which is
        /// equal to nothing in the model.
        /// </summary>
        /// <param name="part">the part, or <c>null</c> when it is not loaded</param>
        /// <param name="link">the physical link, or <c>null</c> when it is not loaded</param>
        /// <param name="index">the index of the model</param>
        /// <returns>whether the part is at an end of the link</returns>
        private static bool IsAtEndOfLink(IPart? part, IPhysicalLink? link, IModelIndex index)
        {
            if (part == null || link == null)
            {
                return false;
            }

            return ReferenceEquals(part, link.QueryLinkEnd(0).QueryPartOfLinkEnd(index))
                   || ReferenceEquals(part, link.QueryLinkEnd(1).QueryPartOfLinkEnd(index));
        }

        /// <summary>
        /// Tells whether two involvements share a physical link, where an involvement of a part stands for
        /// the links of that part and one of a physical path for the links of the parts at its ends.
        /// </summary>
        /// <param name="first">the first involvement</param>
        /// <param name="second">the second involvement</param>
        /// <param name="index">the index of the model</param>
        /// <returns>whether they share a physical link</returns>
        private static bool HaveCommonLink(IPhysicalPathInvolvement first, IPhysicalPathInvolvement second, IModelIndex index)
        {
            return QueryLinks(first, index).Overlaps(QueryLinks(second, index));
        }

        /// <summary>
        /// The physical links an involvement stands for. An involvement of something of a file that is not
        /// loaded stands for no link of the model.
        /// </summary>
        /// <param name="involvement">the involvement</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the physical links</returns>
        private static HashSet<IPhysicalLink> QueryLinks(IPhysicalPathInvolvement involvement, IModelIndex index)
        {
            var links = new HashSet<IPhysicalLink>();

            switch (involvement.Involved)
            {
                case IPhysicalLink link:
                    links.Add(link);
                    break;
                case IPart part:
                    links.UnionWith(part.QueryRelatedPhysicalLinks(index));
                    break;
                case IPhysicalPath path:
                    var ends = QueryEnds(path, true, index).Concat(QueryEnds(path, false, index));

                    foreach (var part in ends.Select(end => end.Involved).OfType<IPart>().Distinct())
                    {
                        links.UnionWith(part.QueryRelatedPhysicalLinks(index));
                    }

                    break;
            }

            return links;
        }

        /// <summary>
        /// The involvements at one end of a physical path, where a physical path that is involved at that end
        /// is replaced by its own involvements at that end.
        /// </summary>
        /// <param name="path">the physical path</param>
        /// <param name="first">whether the start is asked for, or else the end</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the involvements</returns>
        private static List<IPhysicalPathInvolvement> QueryEnds(IPhysicalPath path, bool first, IModelIndex index)
        {
            var ends = new List<IPhysicalPathInvolvement>();
            var visited = new HashSet<IPhysicalPath>();
            var pending = new Queue<IPhysicalPath>();
            pending.Enqueue(path);

            while (pending.Count > 0)
            {
                var current = pending.Dequeue();

                if (!visited.Add(current))
                {
                    continue;
                }

                foreach (var involvement in current.OwnedPhysicalPathInvolvements.Where(candidate => IsAtEnd(candidate, first, index)))
                {
                    if (involvement.Involved is IPhysicalPath nested)
                    {
                        pending.Enqueue(nested);
                    }
                    else if (!involvement.QueryInvolvedEnd().Is<IPhysicalPath>() && !ends.Contains(involvement))
                    {
                        ends.Add(involvement);
                    }
                }
            }

            return ends;
        }

        /// <summary>
        /// Tells whether an involvement is at an end of its physical path.
        /// </summary>
        /// <param name="involvement">the involvement</param>
        /// <param name="first">whether the start is asked for, or else the end</param>
        /// <param name="index">the index of the model</param>
        /// <returns>whether it involves something and nothing comes before it, or after it</returns>
        private static bool IsAtEnd(IPhysicalPathInvolvement involvement, bool first, IModelIndex index)
        {
            if (!involvement.QueryInvolvedEnd().Is<IAbstractPathInvolvedElement>())
            {
                return false;
            }

            return first ? !involvement.QueryPreviousInvolvements(index).Any() : involvement.NextInvolvements.Count == 0;
        }

        /// <summary>
        /// The involvements next to an involvement, where a neighbour that involves a physical path is
        /// replaced by the involvements at both ends of that path.
        /// </summary>
        /// <param name="involvement">the involvement</param>
        /// <param name="previous">whether the involvements before it are asked for, or else those after it</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the neighbours</returns>
        private static IEnumerable<IPhysicalPathInvolvement> QueryFlatNeighbours(IPhysicalPathInvolvement involvement, bool previous, IModelIndex index)
        {
            var neighbours = previous ? involvement.QueryPreviousInvolvements(index) : involvement.NextInvolvements.Where(next => next != null);

            return neighbours.SelectMany(neighbour => neighbour.Involved is IPhysicalPath path
                ? QueryEnds(path, true, index).Concat(QueryEnds(path, false, index))
                : neighbour.QueryInvolvedEnd().Is<IPhysicalPath>() ? Enumerable.Empty<IPhysicalPathInvolvement>() : new[] { neighbour });
        }

        /// <summary>
        /// The involvements of a physical path and of the physical paths it involves, however deep.
        /// </summary>
        /// <param name="path">the physical path</param>
        /// <returns>the involvements</returns>
        private static List<IPhysicalPathInvolvement> QueryFlatInvolvements(IPhysicalPath path)
        {
            var involvements = new List<IPhysicalPathInvolvement>();
            var visited = new HashSet<IPhysicalPath>();
            var pending = new Queue<IPhysicalPath>();
            pending.Enqueue(path);

            while (pending.Count > 0)
            {
                var current = pending.Dequeue();

                if (!visited.Add(current))
                {
                    continue;
                }

                foreach (var involvement in current.OwnedPhysicalPathInvolvements)
                {
                    if (involvement.Involved is IPhysicalPath nested)
                    {
                        pending.Enqueue(nested);
                    }

                    involvements.Add(involvement);
                }
            }

            return involvements;
        }

        /// <summary>
        /// Tells whether a physical path hangs together: every involvement in it, also in the paths it
        /// involves, is valid, and the parts that its physical links connect make one connected whole.
        /// </summary>
        /// <param name="path">the physical path</param>
        /// <param name="index">the index of the model</param>
        /// <returns>whether the path is well formed</returns>
        private static bool IsWellFormed(IPhysicalPath path, IModelIndex index)
        {
            var steps = new List<(IPart From, IPart To)>();

            foreach (var involvement in QueryFlatInvolvements(path))
            {
                if (QueryInvalidity(involvement, index) != null)
                {
                    return false;
                }

                if (involvement.Involved is IPhysicalLink link)
                {
                    var linked = link.QueryLinkEnd(0).QueryPartsOfLinkEnd(index)
                        .Concat(link.QueryLinkEnd(1).QueryPartsOfLinkEnd(index))
                        .ToList();

                    var before = QueryLinkedParts(QueryFlatNeighbours(involvement, true, index), linked);
                    var after = QueryLinkedParts(QueryFlatNeighbours(involvement, false, index), linked);

                    steps.AddRange(before.SelectMany(from => after.Select(to => (from, to))));
                }
            }

            return IsConnected(steps);
        }

        /// <summary>
        /// The parts that involvements involve and that a physical link connects.
        /// </summary>
        /// <param name="involvements">the involvements</param>
        /// <param name="linked">the parts at the ends of the physical link</param>
        /// <returns>the parts, each once</returns>
        private static List<IPart> QueryLinkedParts(IEnumerable<IPhysicalPathInvolvement> involvements, List<IPart> linked)
        {
            return involvements.Select(involvement => involvement.Involved).OfType<IPart>().Distinct().Where(linked.Contains).ToList();
        }

        /// <summary>
        /// Tells whether the steps from part to part make one connected whole: from the part the first step
        /// leaves from, every part a step leaves from is reached, in whatever direction the steps are taken.
        /// </summary>
        /// <param name="steps">the steps</param>
        /// <returns>whether there are steps and they are connected</returns>
        private static bool IsConnected(List<(IPart From, IPart To)> steps)
        {
            if (steps.Count == 0)
            {
                return false;
            }

            var reached = new HashSet<IPart> { steps[0].From };
            var pending = new Stack<IPart>();
            pending.Push(steps[0].From);

            while (pending.Count > 0)
            {
                var current = pending.Pop();

                var neighbours = steps.Where(step => ReferenceEquals(step.From, current)).Select(step => step.To)
                    .Concat(steps.Where(step => ReferenceEquals(step.To, current)).Select(step => step.From));

                foreach (var neighbour in neighbours.Where(reached.Add).ToList())
                {
                    pending.Push(neighbour);
                }
            }

            return steps.TrueForAll(step => reached.Contains(step.From));
        }

        /// <summary>
        /// Tells whether an involvement is reached twice when the involvements are followed from a start, one
        /// distance from the start after the other.
        /// </summary>
        /// <param name="start">the involvement to start from</param>
        /// <returns>whether an involvement is reached twice</returns>
        private static bool ReachesAnInvolvementTwice(IPhysicalPathInvolvement start)
        {
            var visited = new HashSet<IPhysicalPathInvolvement>();
            var pending = new Queue<IPhysicalPathInvolvement>();
            pending.Enqueue(start);

            while (pending.Count > 0)
            {
                var current = pending.Dequeue();

                if (!visited.Add(current))
                {
                    return true;
                }

                foreach (var next in current.NextInvolvements.Where(next => next != null))
                {
                    pending.Enqueue(next);
                }
            }

            return false;
        }
    }
}
