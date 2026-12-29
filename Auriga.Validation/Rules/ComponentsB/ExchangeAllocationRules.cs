// ------------------------------------------------------------------------------------------------
// <copyright file="ExchangeAllocationRules.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Rules.ComponentsB
{
    using System.Collections.Generic;
    using System.Linq;

    using Auriga.Core;
    using Auriga.Extensions;
    using Auriga.Model.Capellacore;
    using Auriga.Model.Cs;
    using Auriga.Model.Fa;
    using Auriga.Model.Oa;
    using Auriga.Validation.Rules.Common;
    using Auriga.Validation.Rules.ComponentsA;

    /// <summary>
    /// The checks of the category <c>design/well-formedness/components</c> on component exchanges and what is
    /// allocated to them and by them: their kind, delegations, the functional exchanges they carry, and the
    /// physical links and physical paths that carry them.
    /// </summary>
    public sealed class ExchangeAllocationRules : RuleChecker
    {
        /// <summary>
        /// DWF_DC_24: a step of a physical path involves a part or a physical link, and a step that refers to
        /// another path involves a physical path. What is involved can be in a file that is not loaded: its
        /// class is then the one the model gives for it.
        /// </summary>
        /// <param name="element">the step of a physical path</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_DC_24")]
        public IEnumerable<Violation> CheckWhatInvolvementInvolves(IPhysicalPathInvolvement element, IValidationContext context)
        {
            var involved = element.QueryInvolvedEnd();

            if (element is IPhysicalPathReference)
            {
                if (!involved.Is<IPhysicalPath>())
                {
                    yield return Violation(element, $"{element.Describe()} refers to a physical path and involves {DescribeInvolved(involved)}: it involves a physical path.", involved.Element!);
                }
            }
            else if (!involved.Is<IPart>() && !involved.Is<IPhysicalLink>())
            {
                yield return Violation(element, $"{element.Describe()} involves {DescribeInvolved(involved)}: it involves a part or a physical link.", involved.Element!);
            }
        }

        /// <summary>
        /// DWF_DC_27: one component exchange at most carries a functional exchange.
        /// </summary>
        /// <param name="element">the functional exchange</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_DC_27")]
        public IEnumerable<Violation> CheckFunctionalExchangeIsAllocatedOnce(IFunctionalExchange element, IValidationContext context)
        {
            var allocations = element.QueryIncomingTraces(context.Index).OfType<IComponentExchangeFunctionalExchangeAllocation>().ToArray();

            if (allocations.Length > 1)
            {
                yield return Violation(element, $"{element.Describe()} is allocated to a component exchange {allocations.Length} times: one component exchange at most carries a functional exchange.", allocations);
            }
        }

        /// <summary>
        /// DWF_DC_28: a delegation has a source and a target, and goes from a component to something directly
        /// inside it or deployed on it.
        /// </summary>
        /// <param name="element">the component exchange</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_DC_28")]
        public IEnumerable<Violation> CheckDelegationIsInPlace(IComponentExchange element, IValidationContext context)
        {
            if (element.KindOrDefault() != ComponentExchangeKind.DELEGATION)
            {
                yield break;
            }

            var index = context.Index;
            var sourceParts = element.Source.QueryPartsOfExchangeEnd(index);
            var targetParts = element.Target.QueryPartsOfExchangeEnd(index);

            if (sourceParts.Count == 0 || targetParts.Count == 0)
            {
                yield return Violation(element, $"{element.Describe()} is a delegation whose source or target cannot be found.");
            }
            else if (!targetParts.Any(part => part.QueryPartsDirectlyAbove(index).Any(sourceParts.Contains)))
            {
                yield return Violation(element, $"{element.Describe()} is a delegation that does not go from a component to something directly inside it: it delegates nothing.");
            }
        }

        /// <summary>
        /// DWF_DC_29: a functional exchange that a component exchange carries goes between functions of the
        /// components at its ends, in a direction that the ports at its ends allow. Each functional exchange
        /// that does not is reported. A functional exchange of a file that is not loaded is one that does not,
        /// as Capella knows nothing of it.
        /// </summary>
        /// <param name="element">the component exchange</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_DC_29")]
        public IEnumerable<Violation> CheckAllocatedFunctionalExchangesFitPorts(IComponentExchange element, IValidationContext context)
        {
            var allocated = element.QueryAllocatedFunctionalExchanges(context.Index).ToArray();
            var unloaded = element.QueryOutgoingComponentExchangeFunctionalExchangeAllocations(context.Index).Where(ComponentsBHelpers.AllocatesUnloadedFunctionalExchange).ToArray();

            if (allocated.Length == 0 && unloaded.Length == 0)
            {
                yield break;
            }

            var allowed = element.QueryExchangesAllowedByPortDirections(context.Index);

            foreach (var exchange in allocated.Where(exchange => !allowed.Contains(exchange)))
            {
                yield return Violation(element, $"{element.Describe()} carries {exchange.Describe()}, which does not go between its ends in a direction that its ports allow.", exchange);
            }

            foreach (var allocation in unloaded)
            {
                yield return Violation(element, $"{element.Describe()} carries a functional exchange of a file that is not loaded, which cannot be seen to go between its ends in a direction that its ports allow.", allocation);
            }
        }

        /// <summary>
        /// DWF_DC_33: a component exchange that a physical path carries is an exchange between the components
        /// at the two ends of the path. Each component exchange that is not is reported once, also when
        /// the path carries it more than once. A component exchange of a file that is not loaded is one that
        /// is not, as Capella knows nothing of it; it is reported as often as the path carries it.
        /// </summary>
        /// <param name="element">the physical path</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_DC_33")]
        public IEnumerable<Violation> CheckPathCarriesExchangesOfItsEnds(IPhysicalPath element, IValidationContext context)
        {
            var allocated = element.QueryAllocatedComponentExchanges(context.Index).Distinct().ToArray();
            var unloaded = element.QueryOutgoingTraces(context.Index).OfType<IComponentExchangeAllocation>().Where(ComponentsBHelpers.AllocatesUnloadedComponentExchange).ToArray();

            if (allocated.Length == 0 && unloaded.Length == 0)
            {
                yield break;
            }

            var allowed = element.QueryExchangesAllowedOnPath(context.Index);

            foreach (var exchange in allocated.Where(exchange => !allowed.Contains(exchange)))
            {
                yield return Violation(element, $"{element.Describe()} carries {exchange.Describe()}, which is not an exchange between the components at its two ends.", exchange);
            }

            foreach (var allocation in unloaded)
            {
                yield return Violation(element, $"{element.Describe()} carries a component exchange of a file that is not loaded, which cannot be seen to be an exchange between the components at its two ends.", allocation);
            }
        }

        /// <summary>
        /// DWF_DC_43: a component exchange has a kind. The communication means of the operational analysis
        /// are not checked.
        /// </summary>
        /// <param name="element">the component exchange</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_DC_43")]
        public IEnumerable<Violation> CheckComponentExchangeHasKind(IComponentExchange element, IValidationContext context)
        {
            if (!(element is ICommunicationMean) && element.KindOrDefault() == ComponentExchangeKind.UNSET)
            {
                yield return Violation(element, $"{element.Describe()} has no kind: it is a flow, an assembly or a delegation.");
            }
        }

        /// <summary>
        /// DWF_DC_45: one physical link or physical path at most carries a component exchange.
        /// </summary>
        /// <param name="element">the component exchange</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_DC_45")]
        public IEnumerable<Violation> CheckComponentExchangeIsAllocatedOnce(IComponentExchange element, IValidationContext context)
        {
            var allocations = element.QueryIncomingTraces(context.Index).OfType<IComponentExchangeAllocation>().ToArray();

            if (allocations.Length > 1)
            {
                yield return Violation(element, $"{element.Describe()} is allocated {allocations.Length} times: one physical link or physical path at most carries a component exchange.", allocations);
            }
        }

        /// <summary>
        /// Describes what a step of a physical path involves, for a message.
        /// </summary>
        /// <param name="involved">what the step involves</param>
        /// <returns>the description</returns>
        private static string DescribeInvolved(ReferenceEnd involved)
        {
            if (involved.Element != null)
            {
                return involved.Element.Describe();
            }

            return involved.IsUnloaded ? "an element of a file that is not loaded" : "nothing";
        }
    }
}
