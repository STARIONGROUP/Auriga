// ------------------------------------------------------------------------------------------------
// <copyright file="TextMetricsTestFixture.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Reporting.Tests
{
    using System.Linq;

    using Auriga.Reporting.Drawing;

    using NUnit.Framework;

    /// <summary>
    /// Tests the <see cref="TextMetrics"/>: the conversion of a font size from points to pixels, the
    /// width of a text, and how a text is split into lines and cut off.
    /// </summary>
    [TestFixture]
    public class TextMetricsTestFixture
    {
        private const string Name = "Send Audio Stream to Aircraft Speakers";

        [Test]
        public void Verify_that_a_font_size_is_converted_from_points_to_pixels()
        {
            Assert.Multiple(() =>
            {
                Assert.That(TextMetrics.ToPixels(9), Is.EqualTo(12).Within(0.001));
                Assert.That(TextMetrics.ToPoints(12), Is.EqualTo(9).Within(0.001));
                Assert.That(TextMetrics.LineHeight(9), Is.EqualTo(14.4).Within(0.001));
            });
        }

        [Test]
        public void Verify_that_the_width_depends_on_the_characters_the_size_and_the_weight()
        {
            var width = TextMetrics.Width("Audio Stream", 8);

            Assert.Multiple(() =>
            {
                Assert.That(width, Is.InRange(60, 71), "71 pixels in a Capella export, icon spacing and rounding included");
                Assert.That(TextMetrics.Width("iiii", 8), Is.LessThan(TextMetrics.Width("WWWW", 8) / 3));
                Assert.That(TextMetrics.Width("Audio Stream", 16), Is.EqualTo(2 * width).Within(0.001));
                Assert.That(TextMetrics.Width("Audio Stream", 8, bold: true), Is.GreaterThan(width));
                Assert.That(TextMetrics.Width("\u00e9", 8), Is.GreaterThan(0), "a character that is not in the table has a width too");
                Assert.That(TextMetrics.Width(null, 8), Is.Zero);
                Assert.That(TextMetrics.Width(string.Empty, 8), Is.Zero);
            });
        }

        [Test]
        public void Verify_that_a_text_wraps_after_a_space_or_a_hyphen()
        {
            Assert.Multiple(() =>
            {
                Assert.That(TextMetrics.Wrap("Audio-Video Stream", 40, 8), Is.EqualTo(new[] { "Audio-", "Video", "Stream" }));
                Assert.That(TextMetrics.Wrap("Audio-Video Stream", 500, 8), Is.EqualTo(new[] { "Audio-Video Stream" }));
                Assert.That(TextMetrics.Wrap("Seat TV - Paused", 45, 8), Is.EqualTo(new[] { "Seat TV -", "Paused" }), "the space after a dash stays with it");
            });
        }

        [Test]
        public void Verify_that_only_a_word_wider_than_a_line_is_broken()
        {
            var lines = TextMetrics.Wrap("Process Audio Announcement", 45, 8);

            Assert.Multiple(() =>
            {
                Assert.That(lines.Take(2), Is.EqualTo(new[] { "Process", "Audio" }));
                Assert.That(lines, Has.Count.EqualTo(4));
                Assert.That(lines[2] + lines[3], Is.EqualTo("Announcement"));
                Assert.That(lines, Has.All.Matches<string>(line => TextMetrics.Width(line, 8) <= 45));
            });
        }

        [Test]
        public void Verify_that_line_breaks_and_blank_lines_are_kept()
        {
            Assert.That(TextMetrics.Wrap("Tips\r\n\r\nand tricks", double.PositiveInfinity, 8), Is.EqualTo(new[] { "Tips", " ", "and tricks" }));
        }

        [Test]
        public void Verify_that_a_width_too_small_for_any_character_gives_one_character_per_line()
        {
            Assert.Multiple(() =>
            {
                Assert.That(TextMetrics.Wrap("abc", 1, 8), Is.EqualTo(new[] { "a", "b", "c" }));
                Assert.That(TextMetrics.Wrap(string.Empty, 1, 8), Is.EqualTo(new[] { " " }), "a text has at least one line");
            });
        }

        [Test]
        public void Verify_that_lines_beyond_the_height_are_cut_off()
        {
            var lineHeight = TextMetrics.LineHeight(8);
            var all = TextMetrics.Wrap(Name, 60, 8);
            var cutOff = TextMetrics.Wrap(Name, 60, 8, height: 2 * lineHeight);

            Assert.Multiple(() =>
            {
                Assert.That(all, Has.Count.GreaterThan(3));
                Assert.That(TextMetrics.Wrap(Name, 60, 8, height: all.Count * lineHeight), Is.EqualTo(all), "a text that fits exactly is complete");

                Assert.That(cutOff, Has.Count.EqualTo(2));
                Assert.That(cutOff[0], Is.EqualTo(all[0]));
                Assert.That(cutOff[1], Does.EndWith("..."));
                Assert.That(TextMetrics.Width(cutOff[1], 8), Is.LessThanOrEqualTo(60));
            });
        }

        [TestCase(1)]
        [TestCase(0)]
        [TestCase(-20)]
        public void Verify_that_one_line_remains_whatever_the_height(double height)
        {
            var lines = TextMetrics.Wrap(Name, 60, 8, height: height);

            Assert.Multiple(() =>
            {
                Assert.That(lines, Has.Count.EqualTo(1));
                Assert.That(lines[0], Does.StartWith("Send").And.EndWith("..."));
            });
        }

        [Test]
        public void Verify_that_a_line_break_in_the_part_that_is_cut_off_stays_a_space()
        {
            Assert.That(TextMetrics.Wrap("one\ntwo\nthree four five six", 60, 8, height: TextMetrics.LineHeight(8)).Single(), Does.StartWith("one two"));
        }
    }
}
