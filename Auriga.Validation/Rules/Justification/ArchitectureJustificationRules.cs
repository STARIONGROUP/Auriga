// ------------------------------------------------------------------------------------------------
// <copyright file="ArchitectureJustificationRules.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Rules.Justification
{
    using System.Collections.Generic;
    using System.Linq;

    using Auriga.Extensions;
    using Auriga.Model.Ctx;
    using Auriga.Model.Epbs;
    using Auriga.Model.La;
    using Auriga.Model.Oa;
    using Auriga.Model.Pa;
    using Auriga.Validation.Rules.Common;

    /// <summary>
    /// The checks of the categories under <c>transition/justification</c> that are about an architecture as
    /// a whole: whether each engineering level realizes the level before it.
    /// </summary>
    public sealed class ArchitectureJustificationRules : RuleChecker
    {
        /// <summary>
        /// TJ_EPBS_01: only a product breakdown realizes a physical architecture. A product breakdown of a
        /// file that is not loaded counts as one.
        /// </summary>
        /// <param name="element">the physical architecture</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("TJ_EPBS_01")]
        public IEnumerable<Violation> CheckPhysicalArchitectureIsRealizedByBreakdown(IPhysicalArchitecture element, IValidationContext context)
        {
            var wrong = element.QueryIncomingTraces(context.Index).OfType<IPhysicalArchitectureRealization>().FirstOrDefault(realization => !realization.QuerySourceEnd().Is<IEPBSArchitecture>());

            if (wrong != null)
            {
                yield return Violation(element, $"{element.Describe()} is realized by something that is not an EPBS architecture.", wrong);
            }
        }

        /// <summary>
        /// TJ_EPBS_04: a product breakdown realizes the physical architecture.
        /// </summary>
        /// <param name="element">the product breakdown</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("TJ_EPBS_04")]
        public IEnumerable<Violation> CheckBreakdownRealizesPhysicalArchitecture(IEPBSArchitecture element, IValidationContext context)
        {
            if (!JustificationHelpers.HasNone(element, nameof(IEPBSArchitecture.OwnedPhysicalArchitectureRealizations), element.OwnedPhysicalArchitectureRealizations.Count))
            {
                yield break;
            }

            // Capella cannot evaluate this rule for a model without a physical architecture
            var physical = JustificationHelpers.QueryArchitectureOfProject<IPhysicalArchitecture>(element, out _);

            if (physical != null)
            {
                yield return Violation(element, $"{element.Describe()} does not realize {physical.Describe()}.", physical);
            }
            else if (JustificationHelpers.HasUnloadedArchitectureOfProject<IPhysicalArchitecture>(element))
            {
                // Capella has an empty physical architecture for the one of a file that is not loaded
                yield return Violation(element, $"{element.Describe()} does not realize the physical architecture, which is in a file that is not loaded.");
            }
        }

        /// <summary>
        /// TJ_LA_05: only a logical architecture realizes a system analysis. A logical architecture of a
        /// file that is not loaded counts as one.
        /// </summary>
        /// <param name="element">the system analysis</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("TJ_LA_05")]
        public IEnumerable<Violation> CheckSystemAnalysisIsRealizedByLogicalArchitecture(ISystemAnalysis element, IValidationContext context)
        {
            var wrong = element.QueryIncomingTraces(context.Index).OfType<ISystemAnalysisRealization>().FirstOrDefault(realization => !realization.QuerySourceEnd().Is<ILogicalArchitecture>());

            if (wrong != null)
            {
                yield return Violation(element, $"{element.Describe()} is realized by something that is not a logical architecture.", wrong);
            }
        }

        /// <summary>
        /// TJ_LA_07: a logical architecture realizes the system analysis.
        /// </summary>
        /// <param name="element">the logical architecture</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("TJ_LA_07")]
        public IEnumerable<Violation> CheckLogicalArchitectureRealizesSystemAnalysis(ILogicalArchitecture element, IValidationContext context)
        {
            if (!JustificationHelpers.HasNone(element, nameof(ILogicalArchitecture.OwnedSystemAnalysisRealizations), element.OwnedSystemAnalysisRealizations.Count))
            {
                yield break;
            }

            var analysis = JustificationHelpers.QueryArchitectureOfProject<ISystemAnalysis>(element, out var hasProject);

            // Capella cannot evaluate this rule for an architecture that is not in a project
            if (hasProject)
            {
                yield return Violation(element, $"{element.Describe()} does not realize {analysis?.Describe() ?? "the system analysis"}.", analysis!);
            }
        }

        /// <summary>
        /// TJ_PA_12: a physical architecture realizes the logical architecture.
        /// </summary>
        /// <param name="element">the physical architecture</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("TJ_PA_12")]
        public IEnumerable<Violation> CheckPhysicalArchitectureRealizesLogicalArchitecture(IPhysicalArchitecture element, IValidationContext context)
        {
            if (!JustificationHelpers.HasNone(element, nameof(IPhysicalArchitecture.OwnedLogicalArchitectureRealizations), element.OwnedLogicalArchitectureRealizations.Count))
            {
                yield break;
            }

            var logical = JustificationHelpers.QueryArchitectureOfProject<ILogicalArchitecture>(element, out var hasProject);

            // Capella cannot evaluate this rule for an architecture that is not in a project
            if (hasProject)
            {
                yield return Violation(element, $"{element.Describe()} does not realize {logical?.Describe() ?? "the logical architecture"}.", logical!);
            }
        }

        /// <summary>
        /// TJ_SA_04: a system analysis realizes the operational analysis.
        /// </summary>
        /// <param name="element">the system analysis</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("TJ_SA_04")]
        public IEnumerable<Violation> CheckSystemAnalysisRealizesOperationalAnalysis(ISystemAnalysis element, IValidationContext context)
        {
            if (!JustificationHelpers.HasNone(element, nameof(ISystemAnalysis.OwnedOperationalAnalysisRealizations), element.OwnedOperationalAnalysisRealizations.Count))
            {
                yield break;
            }

            var operational = JustificationHelpers.QueryArchitectureOfProject<IOperationalAnalysis>(element, out var hasProject);

            // Capella cannot evaluate this rule for an architecture that is not in a project
            if (hasProject)
            {
                yield return Violation(element, $"{element.Describe()} does not realize {operational?.Describe() ?? "an operational analysis"}.", operational!);
            }
        }
    }
}
