// ------------------------------------------------------------------------------------------------
// <copyright file="FontSize.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Reporting.Drawing
{
    /// <summary>
    /// Converts font sizes: a resolved style has them in points, and a diagram is drawn in pixels.
    /// </summary>
    internal static class FontSize
    {
        /// <summary>
        /// The size of a point in pixels.
        /// </summary>
        private const double PixelsPerPoint = 96d / 72d;

        /// <summary>
        /// Converts a font size to pixels.
        /// </summary>
        /// <param name="points">the font size, in points</param>
        /// <returns>the font size, in pixels</returns>
        internal static double ToPixels(double points)
        {
            return points * PixelsPerPoint;
        }

        /// <summary>
        /// Converts a font size back to points.
        /// </summary>
        /// <param name="pixels">the font size, in pixels</param>
        /// <returns>the font size, in points</returns>
        internal static double ToPoints(double pixels)
        {
            return pixels / PixelsPerPoint;
        }
    }
}
