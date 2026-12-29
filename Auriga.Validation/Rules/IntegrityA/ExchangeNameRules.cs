// ------------------------------------------------------------------------------------------------
// <copyright file="ExchangeNameRules.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Rules.IntegrityA
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    using Auriga.Core;
    using Auriga.Extensions;
    using Auriga.Model.Capellacore;
    using Auriga.Model.Cs;
    using Auriga.Model.Fa;
    using Auriga.Model.Information;
    using Auriga.Model.Interaction;
    using Auriga.Model.Modellingcore;
    using Auriga.Validation.Rules.Common;

    /// <summary>
    /// The check of the category <c>integrity</c> on the names of exchanges and links between the same ends.
    /// </summary>
    public sealed class ExchangeNameRules : RuleChecker
    {
        /// <summary>
        /// What the comparison of two exchanges gives.
        /// </summary>
        private enum Outcome
        {
            /// <summary>
            /// The exchanges do not clash.
            /// </summary>
            Different,

            /// <summary>
            /// The exchanges have the same name between the same ends.
            /// </summary>
            Clash,

            /// <summary>
            /// An end is missing where Capella's check needs it: that check fails.
            /// </summary>
            Undefined,
        }

        /// <summary>
        /// I_09: two functional exchanges, component exchanges or physical links in one container that have
        /// the same ends do not have the same name. Two ends are the same when one is the other or contains
        /// it; for exchanges and links at ports, the ends are the elements that own the ports.
        /// </summary>
        /// <param name="element">the container</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        /// <remarks>
        /// Capella's check fails when an exchange it compares has no source or no target; nothing is
        /// reported for the container then. An end in a file that is not loaded is an element without a
        /// container for Capella: two such ports count as owned by the same element, the check fails on one
        /// such port next to a loaded one, and two such ends that are compared themselves are the same when
        /// they refer to the same element of that file.
        /// </remarks>
        [Rule("I_09")]
        public IEnumerable<Violation> CheckExchangesBetweenSameEndsHaveDifferentNames(ICapellaElement element, IValidationContext context)
        {
            var violations = new List<Violation>();

            if (element is IAbstractCapability || element is IScenario)
            {
                return violations;
            }

            var earlier = new Dictionary<Type, List<IAbstractNamedElement>>();

            foreach (var child in element.QueryContainedElements().OfType<IAbstractNamedElement>())
            {
                if (!IntegrityAHelpers.IsExchangeOrLink(child) || IntegrityAHelpers.IsNoName(child.Name))
                {
                    continue;
                }

                if (!earlier.TryGetValue(child.GetType(), out var candidates))
                {
                    candidates = new List<IAbstractNamedElement>();
                    earlier[child.GetType()] = candidates;
                }

                foreach (var candidate in candidates.Where(candidate => string.Equals(candidate.Name, child.Name, StringComparison.Ordinal)))
                {
                    var outcome = Compare(child, candidate, context.Index);

                    if (outcome == Outcome.Undefined)
                    {
                        return Enumerable.Empty<Violation>();
                    }

                    if (outcome == Outcome.Clash)
                    {
                        violations.Add(Violation(element, $"{element.Describe()} holds more than one {child.Describe()} between the same ends.", candidate, child));
                    }
                }

                candidates.Add(child);
            }

            return violations;
        }

        /// <summary>
        /// Compares an exchange or link with an earlier one of the same class and name.
        /// </summary>
        /// <param name="current">the exchange or link</param>
        /// <param name="candidate">the earlier one</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the outcome</returns>
        private static Outcome Compare(IAbstractNamedElement current, IAbstractNamedElement candidate, IModelIndex index)
        {
            switch (current)
            {
                case IComponentExchange exchange when candidate is IComponentExchange other:
                    return CompareComponentExchanges(exchange, other, index);
                case IFunctionalExchange exchange when candidate is IFunctionalExchange other:
                    return CompareFunctionalExchanges(exchange, other);
                case IPhysicalLink link when candidate is IPhysicalLink other:
                    return CompareOwners(QueryPhysicalPort(other, 0), QueryPhysicalPort(other, 1), QueryPhysicalPort(link, 0), QueryPhysicalPort(link, 1)) ?? Outcome.Different;
                default:
                    return Outcome.Different;
            }
        }

        /// <summary>
        /// Compares two component exchanges: by the owners of their ports when the earlier one has both
        /// ports, else by their sources and targets when the later one has both.
        /// </summary>
        /// <param name="current">the component exchange</param>
        /// <param name="candidate">the earlier one</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the outcome</returns>
        private static Outcome CompareComponentExchanges(IComponentExchange current, IComponentExchange candidate, IModelIndex index)
        {
            var currentSource = current.QueryEnd(nameof(IComponentExchange.Source), current.Source);
            var currentTarget = current.QueryEnd(nameof(IComponentExchange.Target), current.Target);
            var candidateSource = candidate.QueryEnd(nameof(IComponentExchange.Source), candidate.Source);
            var candidateTarget = candidate.QueryEnd(nameof(IComponentExchange.Target), candidate.Target);

            var byOwners = CompareOwners(
                QueryPort(candidateSource, candidate.QuerySourcePort(index)),
                QueryPort(candidateTarget, candidate.QueryTargetPort(index)),
                QueryPort(currentSource, current.QuerySourcePort(index)),
                QueryPort(currentTarget, current.QueryTargetPort(index)));

            if (byOwners != null)
            {
                return byOwners.Value;
            }

            if (currentSource.IsAbsent || currentTarget.IsAbsent)
            {
                return Outcome.Different;
            }

            if (candidateTarget.IsAbsent)
            {
                return Outcome.Undefined;
            }

            if (!AreOnOneLine(candidateTarget, currentTarget))
            {
                return Outcome.Different;
            }

            if (candidateSource.IsAbsent)
            {
                return Outcome.Undefined;
            }

            return AreOnOneLine(candidateSource, currentSource) ? Outcome.Clash : Outcome.Different;
        }

        /// <summary>
        /// Compares two functional exchanges: by their ends when the later one goes from function to
        /// function, else by the owners of their ends.
        /// </summary>
        /// <param name="current">the functional exchange</param>
        /// <param name="candidate">the earlier one</param>
        /// <returns>the outcome</returns>
        private static Outcome CompareFunctionalExchanges(IFunctionalExchange current, IFunctionalExchange candidate)
        {
            var currentSource = current.QueryEnd(nameof(IFunctionalExchange.Source), current.Source);
            var currentTarget = current.QueryEnd(nameof(IFunctionalExchange.Target), current.Target);
            var candidateSource = candidate.QueryEnd(nameof(IFunctionalExchange.Source), candidate.Source);
            var candidateTarget = candidate.QueryEnd(nameof(IFunctionalExchange.Target), candidate.Target);

            if (candidateSource.IsAbsent || candidateTarget.IsAbsent)
            {
                return Outcome.Different;
            }

            if (currentSource.Is<IAbstractFunction>() && currentTarget.Is<IAbstractFunction>())
            {
                var same = AreOnOneLine(candidateTarget, currentTarget) && AreOnOneLine(candidateSource, currentSource);

                return same ? Outcome.Clash : Outcome.Different;
            }

            return CompareOwners(candidateSource, candidateTarget, currentSource, currentTarget) ?? Outcome.Different;
        }

        /// <summary>
        /// Compares the owners of the ends of two exchanges or links, targets first.
        /// </summary>
        /// <param name="candidateSource">the source of the earlier one</param>
        /// <param name="candidateTarget">the target of the earlier one</param>
        /// <param name="currentSource">the source of the later one</param>
        /// <param name="currentTarget">the target of the later one</param>
        /// <returns>the outcome, or <c>null</c> when the earlier one misses an end and is not compared this way</returns>
        private static Outcome? CompareOwners(ReferenceEnd candidateSource, ReferenceEnd candidateTarget, ReferenceEnd currentSource, ReferenceEnd currentTarget)
        {
            if (candidateSource.IsAbsent || candidateTarget.IsAbsent)
            {
                return null;
            }

            if (currentTarget.IsAbsent)
            {
                return Outcome.Undefined;
            }

            var targets = AreOwnersOnOneLine(candidateTarget, currentTarget);

            if (targets != true)
            {
                return targets == null ? Outcome.Undefined : Outcome.Different;
            }

            if (currentSource.IsAbsent)
            {
                return Outcome.Undefined;
            }

            var sources = AreOwnersOnOneLine(candidateSource, currentSource);

            if (sources == null)
            {
                return Outcome.Undefined;
            }

            return sources.Value ? Outcome.Clash : Outcome.Different;
        }

        /// <summary>
        /// Tells whether the containers of two ends are on one line of containment. An end in a file that is
        /// not loaded has no container for Capella: two such ends count as on one line, and Capella's check
        /// fails on one such end next to an end that has a container.
        /// </summary>
        /// <param name="first">the first end, which is not absent</param>
        /// <param name="second">the second end, which is not absent</param>
        /// <returns>whether one container is the other or contains it, or <c>null</c> where Capella's check fails</returns>
        private static bool? AreOwnersOnOneLine(ReferenceEnd first, ReferenceEnd second)
        {
            var one = first.Element?.Container;
            var other = second.Element?.Container;

            if (one == null && other == null)
            {
                return true;
            }

            if (one == null || other == null)
            {
                return null;
            }

            return one.AreOnOneBranch(other);
        }

        /// <summary>
        /// Tells whether two ends are on one line of containment. An end in a file that is not loaded is
        /// only on one line with another reference to the same element of that file.
        /// </summary>
        /// <param name="first">the first end, which is not absent</param>
        /// <param name="second">the second end, which is not absent</param>
        /// <returns>whether one end is the other or contains it</returns>
        private static bool AreOnOneLine(ReferenceEnd first, ReferenceEnd second)
        {
            if (first.IsUnloaded || second.IsUnloaded)
            {
                return first.IsUnloaded && second.IsUnloaded && string.Equals(first.Identifier, second.Identifier, StringComparison.Ordinal);
            }

            return first.Element.AreOnOneBranch(second.Element);
        }

        /// <summary>
        /// The port at an end of a component exchange: the end itself when it is a port, or the port of an
        /// end that names a part and a port.
        /// </summary>
        /// <param name="end">the source or the target of the exchange</param>
        /// <param name="port">the port of the end when it is loaded, or <c>null</c></param>
        /// <returns>the port, which can be in a file that is not loaded, or nothing</returns>
        private static ReferenceEnd QueryPort(ReferenceEnd end, IPort? port)
        {
            if (port != null)
            {
                return new ReferenceEnd(port);
            }

            if (end.Element is IComponentExchangeEnd exchangeEnd)
            {
                return exchangeEnd.QueryEnd(nameof(IComponentExchangeEnd.Port), null);
            }

            return end.IsUnloaded && end.Is<IPort>() ? end : default;
        }

        /// <summary>
        /// The physical port at an end of a physical link: the end itself when it is a physical port, or the
        /// port of an end that names a part and a port.
        /// </summary>
        /// <param name="link">the physical link</param>
        /// <param name="position">the position of the end: 0 for the source and 1 for the target</param>
        /// <returns>the port, which can be in a file that is not loaded, or nothing</returns>
        private static ReferenceEnd QueryPhysicalPort(IPhysicalLink link, int position)
        {
            var ends = link.QueryEnds(nameof(IPhysicalLink.LinkEnds), link.LinkEnds).Where(candidate => !candidate.IsUnloaded || candidate.TypeName != null).ToList();

            if (ends.Count <= position)
            {
                return default;
            }

            var end = ends[position];

            if (end.Element is IPhysicalLinkEnd linkEnd)
            {
                // the port of such an end is declared as a physical port, so a file gives no class for it
                end = linkEnd.QueryEnd(nameof(IPhysicalLinkEnd.Port), linkEnd.Port);

                return end.Element != null || end.ClassName == null || end.Is<IPhysicalPort>() ? end : default;
            }

            return end.Is<IPhysicalPort>() ? end : default;
        }
    }
}
