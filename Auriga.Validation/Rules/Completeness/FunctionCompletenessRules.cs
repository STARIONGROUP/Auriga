// ------------------------------------------------------------------------------------------------
// <copyright file="FunctionCompletenessRules.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Rules.Completeness
{
    using System.Collections.Generic;
    using System.Linq;

    using Auriga.Extensions;
    using Auriga.Model.Cs;
    using Auriga.Model.Ctx;
    using Auriga.Model.Fa;
    using Auriga.Model.Information;
    using Auriga.Model.La;
    using Auriga.Model.Oa;
    using Auriga.Model.Pa;
    using Auriga.Validation.Rules.Common;

    /// <summary>
    /// The checks of the category <c>design/completeness</c> that are about functions, their ports and
    /// their exchanges: whether leaf functions are allocated, and whether exchanges and ports agree on
    /// their exchange items.
    /// </summary>
    public sealed class FunctionCompletenessRules : RuleChecker
    {
        /// <summary>
        /// DCOM_03: a function without sub functions, other than the root function, is allocated to a
        /// component; an operational activity may be allocated to a role instead.
        /// </summary>
        /// <param name="element">the function</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DCOM_03")]
        public IEnumerable<Violation> CheckLeafFunctionIsAllocated(IAbstractFunction element, IValidationContext context)
        {
            var index = context.Index;
            var architecture = element.QueryBlockArchitecture();

            if (architecture is not (IOperationalAnalysis or ISystemAnalysis or ILogicalArchitecture or IPhysicalArchitecture)
                || ReferenceEquals(architecture.QueryRootFunction(), element)
                || !element.IsLeaf(index))
            {
                yield break;
            }

            // A component or a role in a file that is not loaded counts, as in Capella.
            var isAllocated = element.QueryAllocationBlocks(index).Any()
                              || (element is IOperationalActivity activity && activity.QueryAllocatingRoles(index).Any())
                              || element.IsAllocatedToUnloaded(index);

            if (!isAllocated)
            {
                yield return Violation(element, $"{element.Describe()} has no sub functions and is not allocated to a component.");
            }
        }

        /// <summary>
        /// DCOM_04: an activity allocation that arrives at an operational activity comes from an entity or
        /// a role.
        /// </summary>
        /// <param name="element">the operational activity</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DCOM_04")]
        public IEnumerable<Violation> CheckActivityIsAllocatedToEntityOrRole(IOperationalActivity element, IValidationContext context)
        {
            var wrong = element.QueryIncomingTraces(context.Index)
                .OfType<IActivityAllocation>()
                .FirstOrDefault(allocation => !ComesFromEntityOrRole(allocation));

            if (wrong != null)
            {
                yield return Violation(element, $"{element.Describe()} has an activity allocation that does not come from an entity or a role.", wrong);
            }
        }

        /// <summary>
        /// Tells whether an activity allocation comes from an entity or a role, also when that entity or
        /// role is in a file that is not loaded.
        /// </summary>
        /// <param name="allocation">the activity allocation</param>
        /// <returns>whether the source of the allocation is an entity or a role</returns>
        private static bool ComesFromEntityOrRole(IActivityAllocation allocation)
        {
            return allocation.SourceElement is IEntity or IRole
                   || allocation.LeadsToUnloaded<IEntity>(nameof(IActivityAllocation.SourceElement), allocation.SourceElement)
                   || allocation.LeadsToUnloaded<IRole>(nameof(IActivityAllocation.SourceElement), allocation.SourceElement);
        }

        /// <summary>
        /// DCOM_11: a function that an activity allocation arrives at has no sub functions.
        /// </summary>
        /// <param name="element">the function</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DCOM_11")]
        public IEnumerable<Violation> CheckAllocatedActivityIsLeaf(IAbstractFunction element, IValidationContext context)
        {
            var allocation = element.QueryIncomingTraces(context.Index).OfType<IActivityAllocation>().FirstOrDefault();

            if (allocation == null || element.IsLeaf(context.Index))
            {
                yield break;
            }

            if (allocation.SourceElement == null)
            {
                yield return Violation(element, $"{element.Describe()} has sub functions and is allocated.", allocation);
            }
            else
            {
                yield return Violation(element, $"{element.Describe()} has sub functions and is allocated to {allocation.SourceElement.Describe()}.", allocation.SourceElement);
            }
        }

        /// <summary>
        /// DCOM_13: the exchange items of a functional exchange are among those of its source port and
        /// among those of its target port.
        /// </summary>
        /// <param name="element">the functional exchange</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DCOM_13")]
        public IEnumerable<Violation> CheckExchangeItemsAreOnBothPorts(IFunctionalExchange element, IValidationContext context)
        {
            var source = element.Source as IFunctionOutputPort;
            var target = element.Target as IFunctionInputPort;

            // A port in a file that is not loaded counts as a port without exchange items, as in Capella.
            if ((source == null && !element.LeadsToUnloaded<IFunctionOutputPort>(nameof(IFunctionalExchange.Source)))
                || (target == null && !element.LeadsToUnloaded<IFunctionInputPort>(nameof(IFunctionalExchange.Target))))
            {
                yield break;
            }

            var notOnSource = element.ExchangedItems.Where(item => item != null && (source == null || !source.OutgoingExchangeItems.Contains(item))).ToList();
            var notOnTarget = element.ExchangedItems.Where(item => item != null && (target == null || !target.IncomingExchangeItems.Contains(item))).ToList();

            // An exchange item in a file that is not loaded is on neither port, as in Capella.
            var unloaded = element.CountUnloaded(nameof(IFunctionalExchange.ExchangedItems));

            if (notOnSource.Count + notOnTarget.Count + unloaded == 0)
            {
                yield break;
            }

            var parts = new List<string>();

            if (notOnSource.Count + unloaded > 0)
            {
                parts.Add($"its source {DescribePort(source)} does not have {DescribeItems(notOnSource, unloaded)}");
            }

            if (notOnTarget.Count + unloaded > 0)
            {
                parts.Add($"its target {DescribePort(target)} does not have {DescribeItems(notOnTarget, unloaded)}");
            }

            var ports = new Auriga.Core.IAurigaElement?[] { source, target }.Where(port => port != null).Select(port => port!).ToArray();

            yield return Violation(element, $"{element.Describe()} conveys exchange items that its ports do not have: {string.Join("; ", parts)}.", ports);
        }

        /// <summary>
        /// Describes a port of an exchange, which may be in a file that is not loaded.
        /// </summary>
        /// <param name="port">the port, or <c>null</c> for one that is not loaded</param>
        /// <returns>the description</returns>
        private static string DescribePort(Auriga.Core.IAurigaElement? port)
        {
            return port == null ? "port, which is in a file that is not loaded," : port.Describe();
        }

        /// <summary>
        /// Describes the exchange items a port does not have, of which some may be in a file that is not
        /// loaded.
        /// </summary>
        /// <param name="items">the exchange items that are loaded</param>
        /// <param name="unloaded">the number of exchange items in a file that is not loaded</param>
        /// <returns>the description</returns>
        private static string DescribeItems(List<IExchangeItem> items, int unloaded)
        {
            var described = items.Select(item => item.Describe()).ToList();

            if (unloaded > 0)
            {
                described.Add(unloaded == 1 ? "an exchange item in a file that is not loaded" : $"{unloaded} exchange items in a file that is not loaded");
            }

            return string.Join(", ", described);
        }

        /// <summary>
        /// DCOM_17: the exchange items of a function port are among those of the interfaces of the
        /// components its function is allocated to.
        /// </summary>
        /// <param name="element">the function port</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DCOM_17")]
        public IEnumerable<Violation> CheckExchangeItemsAreOnInterfaces(IFunctionPort element, IValidationContext context)
        {
            var index = context.Index;

            if (element.Container is not IAbstractFunction function)
            {
                yield break;
            }

            var allocations = function.QueryComponentFunctionalAllocations(index).ToList();

            var components = allocations
                .Select(allocation => allocation.SourceElement)
                .OfType<IComponent>()
                .Distinct()
                .ToList();

            // Capella sees a component in a file that is not loaded as a component without interfaces, and
            // its check fails on something else than a component there.
            var unloaded = allocations.Where(allocation => allocation.LeadsToUnloaded(nameof(IComponentFunctionalAllocation.SourceElement), allocation.SourceElement)).ToList();

            if (components.Count + unloaded.Count == 0
                || !unloaded.TrueForAll(allocation => allocation.LeadsToUnloaded<IComponent>(nameof(IComponentFunctionalAllocation.SourceElement), allocation.SourceElement)))
            {
                yield break;
            }

            var ofInterfaces = components
                .SelectMany(component => component.QueryRelatedInterfaces(index))
                .SelectMany(related => related.QueryExchangeItems(index));

            // An exchange item of the port in a file that is not loaded is on no interface, as in Capella.
            if (element.CountUnloadedPortExchangeItems() > 0 || element.QueryPortExchangeItems().Where(item => item != null).Except(ofInterfaces).Any())
            {
                var component = components.Count > 0 ? components[0].Describe() : "a component in a file that is not loaded";

                yield return Violation(element, $"{element.Describe()} has exchange items that none of the interfaces of {component} has.", components.ToArray());
            }
        }

        /// <summary>
        /// DCOM_20: a functional exchange connects functions that have no functions of their own.
        /// </summary>
        /// <param name="element">the functional exchange</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DCOM_20")]
        public IEnumerable<Violation> CheckExchangeConnectsLeafFunctions(IFunctionalExchange element, IValidationContext context)
        {
            var source = element.Source.QueryRelatedFunction();
            var target = element.Target.QueryRelatedFunction();

            // A function in a file that is not loaded is a function without sub functions, as in Capella.
            if ((source == null && !element.LeadsToUnloaded<IAbstractFunction>(nameof(IFunctionalExchange.Source), element.Source))
                || (target == null && !element.LeadsToUnloaded<IAbstractFunction>(nameof(IFunctionalExchange.Target), element.Target)))
            {
                yield break;
            }

            var sourceIsLeaf = source == null || source.OwnedFunctions.Count == 0;
            var targetIsLeaf = target == null || target.OwnedFunctions.Count == 0;

            if (!sourceIsLeaf && !targetIsLeaf)
            {
                yield return Violation(element, $"The source {source!.Describe()} and the target {target!.Describe()} of {element.Describe()} both have sub functions.", source!, target!);
            }
            else if (!sourceIsLeaf)
            {
                yield return Violation(element, $"The source {source!.Describe()} of {element.Describe()} has sub functions.", source!);
            }
            else if (!targetIsLeaf)
            {
                yield return Violation(element, $"The target {target!.Describe()} of {element.Describe()} has sub functions.", target!);
            }
        }

        /// <summary>
        /// DCOM_21: each exchange item of a function port is conveyed by one of the functional exchanges of
        /// the port.
        /// </summary>
        /// <param name="element">the function port</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations, one for each exchange item that no exchange conveys</returns>
        [Rule("DCOM_21")]
        public IEnumerable<Violation> CheckExchangeItemsOfPortAreConveyed(IFunctionPort element, IValidationContext context)
        {
            var conveyed = new HashSet<IExchangeItem>(element.QueryPortExchanges(context.Index).SelectMany(exchange => exchange.ExchangedItems).Where(item => item != null));

            foreach (var item in element.QueryPortExchangeItems())
            {
                if (item != null && !conveyed.Contains(item))
                {
                    yield return Violation(element, $"{element.Describe()} has {item.Describe()}, which none of its functional exchanges conveys.", item);
                }
            }

            // An exchange item in a file that is not loaded is the same as no item of an exchange, as in Capella.
            for (var unloaded = element.CountUnloadedPortExchangeItems(); unloaded > 0; unloaded--)
            {
                yield return Violation(element, $"{element.Describe()} has an exchange item in a file that is not loaded, which none of its functional exchanges conveys.");
            }
        }

        /// <summary>
        /// DCOM_22: a function port and each of its functional exchanges have the same exchange items.
        /// </summary>
        /// <param name="element">the function port</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DCOM_22")]
        public IEnumerable<Violation> CheckPortAndExchangesHaveSameExchangeItems(IFunctionPort element, IValidationContext context)
        {
            var ofPort = new HashSet<IExchangeItem>(element.QueryPortExchangeItems());

            // An exchange item in a file that is not loaded, of the port or of an exchange, is the same as no
            // other, as in Capella.
            var unloaded = element.CountUnloadedPortExchangeItems() > 0;

            var different = element.QueryPortExchanges(context.Index)
                .FirstOrDefault(exchange => unloaded || exchange.CountUnloaded(nameof(IFunctionalExchange.ExchangedItems)) > 0 || !ofPort.SetEquals(exchange.ExchangedItems));

            if (different != null)
            {
                yield return Violation(element, $"{element.Describe()} and {different.Describe()} do not have the same exchange items.", different);
            }
        }

        /// <summary>
        /// DCOM_23: a functional exchange does not go from a function back to the same function.
        /// </summary>
        /// <param name="element">the functional exchange</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DCOM_23")]
        public IEnumerable<Violation> CheckExchangeIsNotLoop(IFunctionalExchange element, IValidationContext context)
        {
            Auriga.Core.IAurigaElement? source = element.Source;
            Auriga.Core.IAurigaElement? target = element.Target;

            if (source is IFunctionPort && target is IFunctionPort)
            {
                source = source.Container;
                target = target.Container;
            }

            if (source != null && ReferenceEquals(source, target))
            {
                yield return Violation(element, $"{element.Describe()} starts and ends at {source.Describe()}.", source);
            }
        }
    }
}
