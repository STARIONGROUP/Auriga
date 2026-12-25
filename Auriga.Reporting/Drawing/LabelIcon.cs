// ------------------------------------------------------------------------------------------------
// <copyright file="LabelIcon.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Reporting.Drawing
{
    /// <summary>
    /// The dimensions of the icon in front of a label, as in Capella.
    /// </summary>
    internal static class LabelIcon
    {
        /// <summary>
        /// The width and height of the icon, in pixels.
        /// </summary>
        internal const double Size = 16;

        /// <summary>
        /// The horizontal space the icon takes before the text: the icon and the gap after it.
        /// </summary>
        internal const double Space = Size + 3;
    }
}
