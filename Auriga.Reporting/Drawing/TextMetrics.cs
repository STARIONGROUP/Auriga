// ------------------------------------------------------------------------------------------------
// <copyright file="TextMetrics.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Reporting.Drawing
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    /// <summary>
    /// Estimates the space a text takes. Fonts are sized in points and diagrams in pixels, so every
    /// text that is drawn or measured is converted here. There is no layout engine to ask: the
    /// widths are those of Segoe UI, the font Capella uses on Windows.
    /// </summary>
    internal static class TextMetrics
    {
        /// <summary>
        /// The size of a label's icon, in pixels.
        /// </summary>
        internal const double IconSize = 16;

        /// <summary>
        /// The horizontal space a label's icon takes before the text: the icon and the gap after it.
        /// </summary>
        internal const double IconSpace = IconSize + 3;

        /// <summary>
        /// The size of a point in pixels.
        /// </summary>
        private const double PixelsPerPoint = 96d / 72d;

        /// <summary>
        /// The distance between two lines of text, as a multiple of the font size.
        /// </summary>
        private const double LineHeightRatio = 1.2;

        /// <summary>
        /// The factor by which on-screen text is wider than its advance widths add up to, because
        /// each character is rounded to whole pixels.
        /// </summary>
        private const double PixelRounding = 1.05;

        /// <summary>
        /// The factor by which bold text is wider than regular text.
        /// </summary>
        private const double BoldRatio = 1.07;

        /// <summary>
        /// The width assumed for a character that is not in <see cref="CharacterWidths"/>, in
        /// hundredths of the font size.
        /// </summary>
        private const double OtherCharacterWidth = 60;

        /// <summary>
        /// The end of a text that is cut off.
        /// </summary>
        private const string Ellipsis = "...";

        /// <summary>
        /// The advance widths of the printable ASCII characters, from the space onwards, in
        /// hundredths of the font size.
        /// </summary>
        private static readonly byte[] CharacterWidths =
        {
            27, 28, 39, 59, 54, 82, 80, 23, 30, 30, 42, 68, 22, 40, 22, 39,
            54, 54, 54, 54, 54, 54, 54, 54, 54, 54, 22, 22, 68, 68, 68, 45,
            96, 64, 57, 62, 70, 51, 49, 69, 71, 27, 36, 58, 47, 90, 75, 75,
            56, 75, 60, 53, 52, 69, 62, 93, 59, 55, 57, 30, 38, 30, 68, 42,
            27, 51, 59, 46, 59, 52, 31, 59, 57, 24, 24, 50, 24, 86, 57, 59,
            59, 59, 35, 42, 34, 57, 48, 72, 46, 48, 45, 30, 24, 30, 68,
        };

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

        /// <summary>
        /// The distance between two lines of text.
        /// </summary>
        /// <param name="points">the font size, in points</param>
        /// <returns>the distance, in pixels</returns>
        internal static double LineHeight(double points)
        {
            return ToPixels(points) * LineHeightRatio;
        }

        /// <summary>
        /// The distance from the middle of a line, halfway up its capitals, down to its baseline.
        /// </summary>
        /// <param name="points">the font size, in points</param>
        /// <returns>the distance, in pixels</returns>
        internal static double MiddleToBaseline(double points)
        {
            return ToPixels(points) * 0.35;
        }

        /// <summary>
        /// The width of a text on one line.
        /// </summary>
        /// <param name="text">the text, or <c>null</c></param>
        /// <param name="points">the font size, in points</param>
        /// <param name="bold">whether the text is bold</param>
        /// <returns>the width, in pixels</returns>
        internal static double Width(string? text, double points, bool bold = false)
        {
            if (text == null)
            {
                return 0;
            }

            var hundredths = text.Sum(character => character >= ' ' && character - ' ' < CharacterWidths.Length ? CharacterWidths[character - ' '] : OtherCharacterWidth);

            return hundredths / 100 * ToPixels(points) * PixelRounding * (bold ? BoldRatio : 1);
        }

        /// <summary>
        /// Splits a text into the lines that fit a width. A line break in the text is kept, and a
        /// blank line is kept as a spacer. A line ends after a space or a hyphen; only a word that is
        /// wider than a whole line is broken within the word.
        /// </summary>
        /// <param name="text">the text</param>
        /// <param name="width">the width of a line, in pixels; infinite to split at line breaks only</param>
        /// <param name="points">the font size, in points</param>
        /// <param name="bold">whether the text is bold</param>
        /// <param name="height">
        /// the height available, in pixels. When the lines need more, those that do not fit are left
        /// out and the last one ends in an ellipsis; there is always one line
        /// </param>
        /// <returns>the lines, from top to bottom</returns>
        internal static List<string> Wrap(string text, double width, double points, bool bold = false, double height = double.PositiveInfinity)
        {
            var lines = new List<string>();

            foreach (var paragraph in text.Replace("\r", string.Empty).Split('\n'))
            {
                WrapParagraph(paragraph, width, points, bold, lines);
            }

            var fitting = Math.Max(1, Math.Floor((height / LineHeight(points)) + 0.001));

            if (lines.Count > fitting)
            {
                var last = (int)fitting - 1;
                var remainder = string.Concat(lines.Skip(last));

                lines.RemoveRange(last, lines.Count - last);
                lines.Add(CutOff(remainder, width, points, bold));
            }

            return lines.Select(line => line.Trim().Length == 0 ? " " : line.TrimEnd()).ToList();
        }

        /// <summary>
        /// Adds the lines of one paragraph, each with the space it ends in, so that together they are
        /// the paragraph again.
        /// </summary>
        /// <param name="paragraph">the text, without line breaks</param>
        /// <param name="width">the width of a line, in pixels</param>
        /// <param name="points">the font size, in points</param>
        /// <param name="bold">whether the text is bold</param>
        /// <param name="lines">the lines to add to</param>
        private static void WrapParagraph(string paragraph, double width, double points, bool bold, List<string> lines)
        {
            var line = string.Empty;

            foreach (var segment in Segments(paragraph))
            {
                if (Fits(line + segment, width, points, bold))
                {
                    line += segment;
                    continue;
                }

                if (line.Length > 0)
                {
                    lines.Add(line);
                }

                line = segment;

                while (!Fits(line, width, points, bold) && line.TrimEnd().Length > 1)
                {
                    var length = FittingLength(line, width, points, bold);
                    lines.Add(line.Substring(0, length));
                    line = line.Substring(length);
                }
            }

            // A space keeps the words of two paragraphs apart when the text is cut off.
            lines.Add(line + " ");
        }

        /// <summary>
        /// The parts of a paragraph a line can be made of: each word with the spaces after it, and
        /// each part of a hyphenated word with its hyphen.
        /// </summary>
        /// <param name="paragraph">the text</param>
        /// <returns>the parts, in order</returns>
        private static IEnumerable<string> Segments(string paragraph)
        {
            var start = 0;

            for (var index = 1; index < paragraph.Length; index++)
            {
                var afterSpace = paragraph[index - 1] == ' ' && paragraph[index] != ' ';
                var afterHyphen = paragraph[index - 1] == '-' && index > start + 1 && char.IsLetter(paragraph[index]);

                if (afterSpace || afterHyphen)
                {
                    yield return paragraph.Substring(start, index - start);
                    start = index;
                }
            }

            if (start < paragraph.Length)
            {
                yield return paragraph.Substring(start);
            }
        }

        /// <summary>
        /// Shortens a text to one line that ends in an ellipsis.
        /// </summary>
        /// <param name="text">the text</param>
        /// <param name="width">the width of the line, in pixels</param>
        /// <param name="points">the font size, in points</param>
        /// <param name="bold">whether the text is bold</param>
        /// <returns>the line</returns>
        private static string CutOff(string text, double width, double points, bool bold)
        {
            var available = width - Width(Ellipsis, points, bold);

            return text.Substring(0, FittingLength(text, available, points, bold)).TrimEnd() + Ellipsis;
        }

        /// <summary>
        /// The number of characters at the start of a text that fit a width, and at least one.
        /// </summary>
        /// <param name="text">the text, not empty</param>
        /// <param name="width">the width, in pixels</param>
        /// <param name="points">the font size, in points</param>
        /// <param name="bold">whether the text is bold</param>
        /// <returns>the number of characters</returns>
        private static int FittingLength(string text, double width, double points, bool bold)
        {
            var length = 1;

            while (length < text.Length && Fits(text.Substring(0, length + 1), width, points, bold))
            {
                length++;
            }

            return length;
        }

        /// <summary>
        /// Whether a text fits a width, apart from the spaces it ends in.
        /// </summary>
        /// <param name="text">the text</param>
        /// <param name="width">the width, in pixels</param>
        /// <param name="points">the font size, in points</param>
        /// <param name="bold">whether the text is bold</param>
        /// <returns>true when it fits</returns>
        private static bool Fits(string text, double width, double points, bool bold)
        {
            return Width(text.TrimEnd(), points, bold) <= width;
        }
    }
}
