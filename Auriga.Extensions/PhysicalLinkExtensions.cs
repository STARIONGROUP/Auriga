// ------------------------------------------------------------------------------------------------
// <copyright file="PhysicalLinkExtensions.cs" company="Starion Group S.A.">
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
    using Auriga.Model.Capellacore;
    using Auriga.Model.Capellamodeller;
    using Auriga.Model.Cs;
    using Auriga.Model.Ctx;
    using Auriga.Model.Epbs;
    using Auriga.Model.Fa;
    using Auriga.Model.Information;
    using Auriga.Model.La;
    using Auriga.Model.Modellingcore;
    using Auriga.Model.Oa;
    using Auriga.Model.Pa.Deployment;
    using Auriga.Model.Pa;

    /// <summary>
    /// Query extensions for <see cref="IPhysicalLink"/> and <see cref="IPhysicalPath"/>, a link between physical
    /// components and a path over such links, and for their ends.
    /// </summary>
    public static class PhysicalLinkExtensions
    {
        /// <summary>
        /// The ends of a physical link at the positions Capella sees them. An end that is in a file that is
        /// not loaded keeps its position, as an empty place, so that the ends after it do not move up.
        /// </summary>
        /// <param name="link">the physical link</param>
        /// <returns>the ends, with <c>null</c> at the place of an end that is not loaded</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="link"/> is <c>null</c></exception>
        public static List<IAbstractPhysicalLinkEnd?> QueryLinkEndsInPlace(this IPhysicalLink link)
        {
            Guard.NotNull(link, nameof(link));

            return link.QueryEnds(nameof(IPhysicalLink.LinkEnds), link.LinkEnds).Select(end => end.Element as IAbstractPhysicalLinkEnd).ToList();
        }

        /// <summary>
        /// Tells whether an end of a physical link names a part that is in a file that is not loaded.
        /// Capella takes the empty part it keeps for it as the part at that end, and that part is nowhere.
        /// </summary>
        /// <param name="end">the end</param>
        /// <returns>whether the part of the end is not loaded</returns>
        public static bool HasUnloadedPart(this IAbstractPhysicalLinkEnd? end)
        {
            return end is IPhysicalLinkEnd linkEnd && linkEnd.QueryEnd(nameof(IPhysicalLinkEnd.Part), linkEnd.Part).IsUnloaded;
        }

        /// <summary>
        /// An end of a physical link. An end that is in a file that is not loaded keeps its place and gives
        /// nothing.
        /// </summary>
        /// <param name="link">the physical link</param>
        /// <param name="position">0 for the source, 1 for the target</param>
        /// <returns>the end, or <c>null</c> when the link has no such end</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="link"/> is <c>null</c></exception>
        public static IAbstractPhysicalLinkEnd? QueryLinkEnd(this IPhysicalLink link, int position)
        {
            Guard.NotNull(link, nameof(link));

            var ends = link.QueryLinkEndsInPlace();

            return ends.Count > position ? ends[position] : null;
        }

        /// <summary>
        /// The port at an end of a physical link.
        /// </summary>
        /// <param name="end">the end</param>
        /// <returns>the port, or <c>null</c></returns>
        public static IPort? QueryPortOfLinkEnd(this IAbstractPhysicalLinkEnd? end)
        {
            return end switch
            {
                IPhysicalLinkEnd linkEnd => linkEnd.Port,
                IPort port => port,
                _ => null,
            };
        }

        /// <summary>
        /// The part at an end of a physical link: the part the end names, or for a port the first part that
        /// stands for the component of the port.
        /// </summary>
        /// <param name="end">the end</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the part, or <c>null</c></returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="index"/> is <c>null</c></exception>
        public static IPart? QueryPartOfLinkEnd(this IAbstractPhysicalLinkEnd? end, IModelIndex index)
        {
            Guard.NotNull(index, nameof(index));

            return end switch
            {
                IPhysicalLinkEnd linkEnd => linkEnd.Part,
                IPort port => (port.Container as IComponent)?.QueryRepresentingParts(index).FirstOrDefault(),
                _ => null,
            };
        }

        /// <summary>
        /// The component at an end of a physical link: the one that holds the port of that end.
        /// </summary>
        /// <param name="end">the end</param>
        /// <returns>the component, or <c>null</c></returns>
        public static IComponent? QueryComponentOfLinkEnd(this IAbstractPhysicalLinkEnd? end)
        {
            return end.QueryPortOfLinkEnd()?.Container as IComponent;
        }

        /// <summary>
        /// The parts at an end of a physical link: the part of that end, or else the parts that stand for the
        /// component at that end. An end whose part is in a file that is not loaded gives no part: Capella
        /// takes the empty part it keeps for it, which is no part of the model.
        /// </summary>
        /// <param name="end">the end</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the parts</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="index"/> is <c>null</c></exception>
        public static List<IPart> QueryPartsOfLinkEnd(this IAbstractPhysicalLinkEnd? end, IModelIndex index)
        {
            Guard.NotNull(index, nameof(index));

            if (end.HasUnloadedPart())
            {
                return new List<IPart>();
            }

            var part = end.QueryPartOfLinkEnd(index);

            if (part != null)
            {
                return new List<IPart> { part };
            }

            return end.QueryComponentOfLinkEnd()?.QueryRepresentingParts(index).ToList() ?? new List<IPart>();
        }

        /// <summary>
        /// The element that should hold a physical link: the component or the package where its two ends
        /// meet, or else the package of components of the architecture.
        /// </summary>
        /// <param name="link">the physical link</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the expected container, or <c>null</c> when there is none</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="link"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IAurigaElement? QueryExpectedContainer(this IPhysicalLink link, IModelIndex index)
        {
            Guard.NotNull(link, nameof(link));
            Guard.NotNull(index, nameof(index));

            var sourceEnd = link.QueryLinkEnd(0);
            var targetEnd = link.QueryLinkEnd(1);
            var source = QueryElementOfLinkEnd(sourceEnd, index);
            var target = QueryElementOfLinkEnd(targetEnd, index);

            return ComponentExchangeExtensions.QueryExpectedContainer(source, target, index, element => element is IComponent || element is IComponentPkg, element => element is IPhysicalComponent || element is IComponentPkg);
        }

        /// <summary>
        /// The component exchanges that a physical path can carry: those between the components at the two
        /// ends of the path, where a component stands for the components in it and deployed on it as well.
        /// </summary>
        /// <param name="path">the physical path</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the component exchanges</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="path"/> or <paramref name="index"/> is <c>null</c></exception>
        public static HashSet<IComponentExchange> QueryExchangesAllowedOnPath(this IPhysicalPath path, IModelIndex index)
        {
            Guard.NotNull(path, nameof(path));
            Guard.NotNull(index, nameof(index));

            var ends = new List<IComponent>();

            foreach (var involvement in path.QueryFlatEndInvolvements(true, index).Concat(path.QueryFlatEndInvolvements(false, index)))
            {
                if (involvement.Involved is IPart { AbstractType: IComponent component } && !ends.Contains(component))
                {
                    ends.Add(component);
                }
            }

            var groups = ends.Select(end => QuerySelfAndComponentsBelow(end, index)).ToList();
            var exchangesOfComponents = new Dictionary<IComponent, List<IComponentExchange>>();
            var allowed = new HashSet<IComponentExchange>();

            for (var first = 0; first < groups.Count - 1; first++)
            {
                for (var second = first + 1; second < groups.Count; second++)
                {
                    AddExchangesTowards(groups[first], groups[second], exchangesOfComponents, allowed, index);
                    AddExchangesTowards(groups[second], groups[first], exchangesOfComponents, allowed, index);
                }
            }

            return allowed;
        }

        /// <summary>
        /// The steps at one end of a physical path that involve a part or a link, where a step that refers to
        /// another path stands for the steps at that end of that path.
        /// </summary>
        /// <param name="path">the physical path</param>
        /// <param name="first">whether the start of the path is asked for; otherwise its end</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the steps, each once</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="path"/> or <paramref name="index"/> is <c>null</c></exception>
        public static List<IPhysicalPathInvolvement> QueryFlatEndInvolvements(this IPhysicalPath path, bool first, IModelIndex index)
        {
            Guard.NotNull(path, nameof(path));
            Guard.NotNull(index, nameof(index));

            var found = new List<IPhysicalPathInvolvement>();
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

                foreach (var involvement in current.OwnedPhysicalPathInvolvements.Where(involvement => IsAtEnd(involvement, first, index)))
                {
                    if (involvement.QueryInvolvedElement(index) is IPhysicalPath referenced)
                    {
                        pending.Enqueue(referenced);
                    }
                    else if (!found.Contains(involvement))
                    {
                        found.Add(involvement);
                    }
                }
            }

            return found;
        }

        /// <summary>
        /// The element at an end of a physical link that the place of the link is worked out from: the first
        /// part at that end, or else the component at that end. An end whose part is in a file that is not
        /// loaded gives nothing: Capella takes the empty part it keeps for it, which is nowhere in the model.
        /// </summary>
        /// <param name="end">the end</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the part or the component, or <c>null</c></returns>
        private static IAurigaElement? QueryElementOfLinkEnd(IAbstractPhysicalLinkEnd? end, IModelIndex index)
        {
            if (end.HasUnloadedPart())
            {
                return null;
            }

            return end.QueryPartsOfLinkEnd(index).FirstOrDefault() ?? (IAurigaElement?)end.QueryComponentOfLinkEnd();
        }

        /// <summary>
        /// Tells whether a step of a physical path involves something and is at an end of its path.
        /// </summary>
        /// <param name="involvement">the step</param>
        /// <param name="first">whether the start of the path is meant; otherwise its end</param>
        /// <param name="index">the index of the model</param>
        /// <returns>whether the step is at that end</returns>
        private static bool IsAtEnd(IPhysicalPathInvolvement involvement, bool first, IModelIndex index)
        {
            if (involvement.QueryInvolvedElement(index) == null)
            {
                return false;
            }

            if (first)
            {
                return !involvement.QueryPreviousInvolvements(index).Any();
            }

            // a next step in a file that is not loaded is a next step for Capella
            return involvement.NextInvolvements.Count == 0 && involvement.CountUnloaded(nameof(IPhysicalPathInvolvement.NextInvolvements)) == 0;
        }

        /// <summary>
        /// Adds the component exchanges of a group of components that arrive at a component of another group.
        /// </summary>
        /// <param name="from">the components whose exchanges are looked at</param>
        /// <param name="towards">the components the exchanges have to arrive at</param>
        /// <param name="exchangesOfComponents">the exchanges of the components that were asked before</param>
        /// <param name="allowed">the set the exchanges are added to</param>
        /// <param name="index">the index of the model</param>
        private static void AddExchangesTowards(List<IComponent> from, List<IComponent> towards, Dictionary<IComponent, List<IComponentExchange>> exchangesOfComponents, HashSet<IComponentExchange> allowed, IModelIndex index)
        {
            foreach (var component in from)
            {
                if (!exchangesOfComponents.TryGetValue(component, out var exchanges))
                {
                    exchanges = component.QueryRelatedComponentExchanges(index);
                    exchangesOfComponents[component] = exchanges;
                }

                foreach (var exchange in exchanges)
                {
                    var target = exchange.Target.QueryComponentOfExchangeEnd();

                    if (target != null && towards.Contains(target))
                    {
                        allowed.Add(exchange);
                    }
                }
            }
        }

        /// <summary>
        /// A component with the components below it: the types of the parts in the parts that stand for it and
        /// of the parts deployed on those, and so on.
        /// </summary>
        /// <param name="component">the component</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the components; one can be there more than once</returns>
        private static List<IComponent> QuerySelfAndComponentsBelow(IComponent component, IModelIndex index)
        {
            var below = new HashSet<IPart>();
            var visited = new HashSet<IPart>();
            var pending = new Queue<IPart>(component.QueryRepresentingParts(index));

            while (pending.Count > 0)
            {
                var part = pending.Dequeue();

                if (!visited.Add(part))
                {
                    continue;
                }

                var inside = part.AbstractType is IComponent type ? type.QuerySubParts(index) : Enumerable.Empty<IPart>();

                foreach (var sub in inside.Concat(part.QueryDeployedParts(index)).ToList())
                {
                    below.Add(sub);
                    pending.Enqueue(sub);
                }
            }

            var components = below.Select(part => part.AbstractType).OfType<IComponent>().ToList();
            components.Add(component);

            return components;
        }
    }
}
