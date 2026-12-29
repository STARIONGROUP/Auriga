// ------------------------------------------------------------------------------------------------
// <copyright file="RequirementDerivedExtensions.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Extensions
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    using Auriga.Model.Capellacore;
    using Auriga.Model.Modellingcore;
    using Auriga.Model.Requirement;

    /// <summary>
    /// Calculates the derived features of the package <c>requirement</c>, the basic requirements of
    /// Capella. The generated properties for them are always empty, because Auriga holds a model as it is
    /// stored; these queries give what Capella shows for them.
    /// </summary>
    /// <remarks>
    /// There is one query for each derived feature, named <c>Query</c> and the name of the feature, on the
    /// interface that declares the feature. A feature with many values gives a sequence that is never
    /// <c>null</c>; a feature with one value gives <c>null</c> when there is none.
    /// </remarks>
    public static class RequirementDerivedExtensions
    {
        /// <summary>
        /// The elements of the model that a requirement is about (<c>Requirement.relatedCapellaElements</c>):
        /// the sources of the requirement traces that arrive at it.
        /// </summary>
        /// <param name="requirement">the requirement</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the elements, one for each trace</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="requirement"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<ICapellaElement> QueryRelatedCapellaElements(this IRequirement requirement, IModelIndex index)
        {
            Guard.NotNull(requirement, nameof(requirement));
            Guard.NotNull(index, nameof(index));

            return requirement.QueryIncomingTraces(index).OfType<IRequirementsTrace>().Select(trace => trace.SourceElement).OfType<ICapellaElement>();
        }

        /// <summary>
        /// The element a requirement trace starts at (<c>RequirementsTrace.source</c>): its source element.
        /// </summary>
        /// <param name="trace">the requirement trace</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the element, or <c>null</c> when there is none</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="trace"/> or <paramref name="index"/> is <c>null</c></exception>
        public static ITraceableElement? QuerySource(this IRequirementsTrace trace, IModelIndex index)
        {
            Guard.NotNull(trace, nameof(trace));
            Guard.NotNull(index, nameof(index));

            return trace.SourceElement;
        }

        /// <summary>
        /// The element a requirement trace ends at (<c>RequirementsTrace.target</c>): its target element.
        /// </summary>
        /// <param name="trace">the requirement trace</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the element, or <c>null</c> when there is none</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="trace"/> or <paramref name="index"/> is <c>null</c></exception>
        public static ITraceableElement? QueryTarget(this IRequirementsTrace trace, IModelIndex index)
        {
            Guard.NotNull(trace, nameof(trace));
            Guard.NotNull(index, nameof(index));

            return trace.TargetElement;
        }
    }
}
