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
    /// Tests the default <see cref="TextMetrics"/>, with the <see cref="FontSize"/> conversion: the
    /// width of a text, and how a text is split into lines and cut off.
    /// </summary>
    [TestFixture]
    public class TextMetricsTestFixture
    {
        private const string Name = "Send Audio Stream to Aircraft Speakers";

        private readonly TextMetrics textMetrics = new TextMetrics();

        [Test]
        public void Verify_that_a_font_size_is_converted_from_points_to_pixels()
        {
            Assert.Multiple(() =>
            {
                Assert.That(FontSize.ToPixels(9), Is.EqualTo(12).Within(0.001));
                Assert.That(FontSize.ToPoints(12), Is.EqualTo(9).Within(0.001));
                Assert.That(this.textMetrics.LineHeight(9), Is.EqualTo(14.4).Within(0.001));
            });
        }

        [Test]
        public void Verify_that_the_width_depends_on_the_characters_the_size_and_the_weight()
        {
            var width = this.textMetrics.Width("Audio Stream", 8);

            Assert.Multiple(() =>
            {
                Assert.That(width, Is.InRange(60, 71), "71 pixels in a Capella export, icon spacing and rounding included");
                Assert.That(this.textMetrics.Width("iiii", 8), Is.LessThan(this.textMetrics.Width("WWWW", 8) / 3));
                Assert.That(this.textMetrics.Width("Audio Stream", 16), Is.EqualTo(2 * width).Within(0.001));
                Assert.That(this.textMetrics.Width("Audio Stream", 8, bold: true), Is.GreaterThan(width));
                Assert.That(this.textMetrics.Width("\u00e9", 8), Is.GreaterThan(0), "a character that is not in the table has a width too");
                Assert.That(this.textMetrics.Width(null, 8), Is.Zero);
                Assert.That(this.textMetrics.Width(string.Empty, 8), Is.Zero);
            });
        }

        [Test]
        public void Verify_that_a_text_wraps_after_a_space_or_a_hyphen()
        {
            Assert.Multiple(() =>
            {
                Assert.That(this.Lines("Audio-Video Stream", 40), Is.EqualTo("Audio-|Video|Stream"));
                Assert.That(this.Lines("Audio-Video Stream", 500), Is.EqualTo("Audio-Video Stream"));
                Assert.That(this.Lines("Seat TV - Paused", 45), Is.EqualTo("Seat TV -|Paused"), "the space after a dash stays with it");
            });
        }

        [Test]
        public void Verify_that_only_a_word_wider_than_a_line_is_broken()
        {
            var lines = this.textMetrics.Wrap("Process Audio Announcement", 45, 8);

            Assert.Multiple(() =>
            {
                Assert.That(string.Join("|", lines.Take(2)), Is.EqualTo("Process|Audio"));
                Assert.That(lines, Has.Count.EqualTo(4));
                Assert.That(lines[2] + lines[3], Is.EqualTo("Announcement"));
                Assert.That(lines, Has.All.Matches<string>(line => this.textMetrics.Width(line, 8) <= 45));
            });
        }

        [Test]
        public void Verify_that_line_breaks_and_blank_lines_are_kept()
        {
            Assert.That(this.Lines("Tips\r\n\r\nand tricks", double.PositiveInfinity), Is.EqualTo("Tips| |and tricks"));
        }

        [Test]
        public void Verify_that_a_width_too_small_for_any_character_gives_one_character_per_line()
        {
            Assert.Multiple(() =>
            {
                Assert.That(this.Lines("abc", 1), Is.EqualTo("a|b|c"));
                Assert.That(this.Lines(string.Empty, 1), Is.EqualTo(" "), "a text has at least one line");
            });
        }

        [Test]
        public void Verify_that_lines_beyond_the_height_are_cut_off()
        {
            var lineHeight = this.textMetrics.LineHeight(8);
            var all = this.textMetrics.Wrap(Name, 60, 8);
            var cutOff = this.textMetrics.Wrap(Name, 60, 8, height: 2 * lineHeight);

            Assert.Multiple(() =>
            {
                Assert.That(all, Has.Count.GreaterThan(3));
                Assert.That(this.textMetrics.Wrap(Name, 60, 8, height: all.Count * lineHeight), Is.EqualTo(all), "a text that fits exactly is complete");

                Assert.That(cutOff, Has.Count.EqualTo(2));
                Assert.That(cutOff[0], Is.EqualTo(all[0]));
                Assert.That(cutOff[1], Does.EndWith("..."));
                Assert.That(this.textMetrics.Width(cutOff[1], 8), Is.LessThanOrEqualTo(60));
            });
        }

        [TestCase(1)]
        [TestCase(0)]
        [TestCase(-20)]
        public void Verify_that_one_line_remains_whatever_the_height(double height)
        {
            var lines = this.textMetrics.Wrap(Name, 60, 8, height: height);

            Assert.Multiple(() =>
            {
                Assert.That(lines, Has.Count.EqualTo(1));
                Assert.That(lines[0], Does.StartWith("Send").And.EndWith("..."));
            });
        }

        [Test]
        public void Verify_that_a_line_break_in_the_part_that_is_cut_off_stays_a_space()
        {
            Assert.That(this.textMetrics.Wrap("one\ntwo\nthree four five six", 60, 8, height: this.textMetrics.LineHeight(8)).Single(), Does.StartWith("one two"));
        }

        /// <summary>
        /// Wraps a text at a font size of 8, and joins its lines with a vertical bar.
        /// </summary>
        private string Lines(string text, double width)
        {
            return string.Join("|", this.textMetrics.Wrap(text, width, 8));
        }
    }
}
