// ------------------------------------------------------------------------------------------------
// <copyright file="ITextMetrics.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Reporting.Drawing
{
    using System.Collections.Generic;

    /// <summary>
    /// Measures text. The builders use it to size what holds a text, and the exporter to split a label
    /// into lines and to place it, so both must use the same implementation. Replace the default with
    /// <see cref="ReportingBuilder.UsingTextMetrics"/> to measure with the real font, or for a font
    /// that is wider or narrower than Segoe UI.
    /// </summary>
    /// <remarks>
    /// Font sizes are in points, as in <see cref="Auriga.Reporting.Model.ResolvedStyle.FontSize"/>.
    /// Everything else is in pixels, of which there are 96 to 72 points. The services that use an
    /// implementation are shared, so it must be safe to call from several threads.
    /// </remarks>
    public interface ITextMetrics
    {
        /// <summary>
        /// The width of a text on one line.
        /// </summary>
        /// <param name="text">the text, or <c>null</c></param>
        /// <param name="points">the font size, in points</param>
        /// <param name="bold">whether the text is bold</param>
        /// <returns>the width, in pixels; zero without a text</returns>
        double Width(string? text, double points, bool bold = false);

        /// <summary>
        /// The distance between two lines of text.
        /// </summary>
        /// <param name="points">the font size, in points</param>
        /// <returns>the distance, in pixels</returns>
        double LineHeight(double points);

        /// <summary>
        /// The distance from the middle of a line, halfway up its capitals, down to its baseline.
        /// </summary>
        /// <param name="points">the font size, in points</param>
        /// <returns>the distance, in pixels</returns>
        double MiddleToBaseline(double points);

        /// <summary>
        /// Splits a text into the lines that fit a width. A line break in the text is kept.
        /// </summary>
        /// <param name="text">the text</param>
        /// <param name="width">the width of a line, in pixels; infinite to split at line breaks only</param>
        /// <param name="points">the font size, in points</param>
        /// <param name="bold">whether the text is bold</param>
        /// <param name="height">
        /// the height available, in pixels. When the lines need more, those that do not fit are left
        /// out and the last one ends in an ellipsis
        /// </param>
        /// <returns>the lines, from top to bottom; at least one</returns>
        IReadOnlyList<string> Wrap(string text, double width, double points, bool bold = false, double height = double.PositiveInfinity);
    }
}
