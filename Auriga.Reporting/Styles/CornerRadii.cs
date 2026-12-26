// ------------------------------------------------------------------------------------------------
// <copyright file="CornerRadii.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Reporting.Styles
{
    using System;
    using System.Collections.Generic;

    using Auriga.Core;

    /// <summary>
    /// The rounded corners of containers. A diagram does not persist them: Capella takes them from the
    /// definition of the diagram, which the mapping of a container refers to.
    /// </summary>
    internal static class CornerRadii
    {
        /// <summary>
        /// The radius of the corners of functions, operational activities and behaviour components.
        /// </summary>
        private const double Large = 9;

        /// <summary>
        /// The radius of the corners of states, classes, interfaces and exchange items.
        /// </summary>
        private const double Small = 6;

        /// <summary>
        /// The text in front of the name of an element in a reference by path.
        /// </summary>
        private const string NamePrefix = "[name='";

        /// <summary>
        /// The radius per mapping; the containers of any other mapping have square corners.
        /// </summary>
        private static readonly Dictionary<string, double> ByMapping = new(StringComparer.Ordinal)
        {
            ["SDFB_Function"] = Large,
            ["LDFB_Function"] = Large,
            ["PDFB_Function"] = Large,
            ["OAIB Operational Activity"] = Large,
            ["PAB_Deployment"] = Large,
            ["SM_ModeState_Container"] = Small,
            ["SM_InnerModeState_Container"] = Small,
            ["MSM_ModeState_Container"] = Small,
            ["DT_Class"] = Small,
            ["DT_Collection"] = Small,
            ["FullInterface1"] = Small,
            ["CCDI_ExchangeItem"] = Small,
            ["IDB_Interface"] = Small,
            ["IDB_ExchangeItem"] = Small,
        };

        /// <summary>
        /// The radius of the corners of a container.
        /// </summary>
        /// <param name="siriusElement">the diagram element, or <c>null</c></param>
        /// <param name="semanticElement">the element it represents, or <c>null</c></param>
        /// <returns>the radius, in pixels; zero for square corners</returns>
        internal static double Of(IAurigaElement? siriusElement, object? semanticElement)
        {
            if (MappingName(siriusElement) is not { } mapping || !ByMapping.TryGetValue(mapping, out var radius))
            {
                return 0;
            }

            var isSquare = semanticElement is Auriga.Model.Information.IClass { IsPrimitive: true } or Auriga.Model.Information.ICollection { IsPrimitive: true }
                || (string.Equals(mapping, "IDB_Interface", StringComparison.Ordinal) && semanticElement is Auriga.Model.Cs.IInterface { Abstract: true });

            return isSquare ? 0 : radius;
        }

        /// <summary>
        /// The name of the mapping of a diagram element: the last name in the path to it. The mapping
        /// itself is part of Capella, so the reference to it is never resolved.
        /// </summary>
        /// <param name="siriusElement">the diagram element, or <c>null</c></param>
        /// <returns>the name, or <c>null</c> when there is none</returns>
        private static string? MappingName(IAurigaElement? siriusElement)
        {
            if (siriusElement == null || !siriusElement.SingleValueReferencePropertyIdentifiers.TryGetValue("ActualMapping", out var path))
            {
                return null;
            }

            var start = path.LastIndexOf(NamePrefix, StringComparison.Ordinal);
            var end = start < 0 ? -1 : path.IndexOf('\'', start + NamePrefix.Length);

            return end < 0 ? null : Uri.UnescapeDataString(path.Substring(start + NamePrefix.Length, end - start - NamePrefix.Length));
        }
    }
}
