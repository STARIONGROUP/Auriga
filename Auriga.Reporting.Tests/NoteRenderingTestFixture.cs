// ------------------------------------------------------------------------------------------------
// <copyright file="NoteRenderingTestFixture.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Reporting.Tests
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;

    using Auriga.Reporting.Builders;
    using Auriga.Reporting.Drawing;
    using Auriga.Reporting.Model;

    using Auriga.Xmi;

    using NUnit.Framework;

    using Notation = Auriga.Diagram.Notation;
    using SiriusDescription = Auriga.Diagram.Viewpoint.Description;
    using SiriusDiagram = Auriga.Diagram.Diagram;

    /// <summary>
    /// The note-rendering acceptance tests: a GMF note's text is usually its shape's
    /// <c>description</c>, but an <c>[LCBD]</c>'s annotation notes persist it on the shape's
    /// <c>ShapeStyle</c> instead — so the builder falls back to that, recovering the three
    /// "ARCHITECTURE DRIVER" notes that were dropped entirely. Verified on the In-Flight
    /// <c>[LCBD] Architecture Drivers</c>. A note without a persisted size is as large as its text
    /// needs, with the margins of Capella, and a text that is not on a note has no border.
    /// </summary>
    [TestFixture]
    public class NoteRenderingTestFixture : ReportingTestFixtureBase
    {
        private const string ArchitectureDriversLcbdUid = "_3blN8KK2Ed6k26nfEmjK4A";

        private static readonly System.Xml.Linq.XNamespace Svg = "http://www.w3.org/2000/svg";

        private List<Diagram> diagrams = null!;

        private Diagram diagram = null!;

        [OneTimeSetUp]
        public void SetUp()
        {
            var path = Path.Combine(TestContext.CurrentContext.TestDirectory, "TestData", "In-Flight Entertainment System.aird");
            using var scope = XmiReaderBuilder.Create();
            var result = scope.BuildAirdModelLoader().Load(path);

            this.diagrams = this.DiagramBuilder.BuildAll(result.Elements.Values).ToList();
            this.diagram = this.diagrams.Single(candidate => candidate.Identifier == ArchitectureDriversLcbdUid);
        }

        [TestCase("_IGYnAKCeEeStTrLYjHtDEw", "Component Exchanges at this level", 371, 6, TestName = "the note of [LAB] IFE System - All Components, CEs has six lines")]
        [TestCase("_EWMNsLkaEeSBQ7y8sEdlcw", "Illustration of the netwrok", 260, 17, TestName = "the note of [PAB] Focus on Network Transport has seventeen lines")]
        public void Verify_that_a_note_without_a_height_is_as_high_as_its_text(string identifier, string start, double width, int lines)
        {
            var note = this.diagrams.Single(candidate => candidate.Identifier == identifier).QueryAllBoxes()
                .Single(box => box.Style.Resolved.Shape == ShapeKind.Note && box.Label!.Text.StartsWith(start, StringComparison.Ordinal));

            Assert.Multiple(() =>
            {
                Assert.That(note.Width, Is.EqualTo(width), "the persisted width is kept");
                Assert.That(note.Height, Is.EqualTo((lines * new TextMetrics().LineHeight(note.Style.Resolved.FontSize)) + 12).Within(0.001));
            });
        }

        [TestCase(300, 120, 300, 120, TestName = "a note keeps its persisted size")]
        [TestCase(300, -1, 300, 56, TestName = "a note without a height has at least the default height")]
        [TestCase(-1, 80, 100, 80, TestName = "a note without a width has at least the default width")]
        [TestCase(-1, -1, 100, 56, TestName = "a note without a size has at least the default size")]
        public void Verify_the_size_of_a_note_with_a_short_text(int width, int height, double expectedWidth, double expectedHeight)
        {
            var note = this.Build("Note", "short", width, height);

            Assert.Multiple(() =>
            {
                Assert.That((note.Width, note.Height), Is.EqualTo(((double?)expectedWidth, (double?)expectedHeight)));
                Assert.That(note.Style.Resolved.Shape, Is.EqualTo(ShapeKind.Note));
                Assert.That(note.Label!.Position, Is.EqualTo(note.Position + new Point(6, 6)));
            });
        }

        [Test]
        public void Verify_that_a_note_without_a_size_fits_its_lines()
        {
            const string longest = "This line is a good deal wider than the default width of a note";
            var note = this.Build("Note", $"one\r\n{longest}\r\n\r\nfour\r\nfive", -1, -1);
            var metrics = new TextMetrics();
            var fontSize = note.Style.Resolved.FontSize;

            Assert.Multiple(() =>
            {
                Assert.That(note.Width, Is.EqualTo(metrics.Width(longest, fontSize) + 21).Within(0.001));
                Assert.That(note.Height, Is.EqualTo((5 * metrics.LineHeight(fontSize)) + 12).Within(0.001));
            });
        }

        [Test]
        public void Verify_that_a_text_has_no_border_and_no_margins()
        {
            const string content = "A text on its own that is wider than a note without a size";
            var text = this.Build("Text", content, -1, -1);
            var metrics = new TextMetrics();
            var fontSize = text.Style.Resolved.FontSize;

            var svg = System.Xml.Linq.XDocument.Parse(this.SvgExporter.Export(this.BuildDiagram("Text", content, -1, -1)));

            Assert.Multiple(() =>
            {
                Assert.That(text.Width, Is.EqualTo(metrics.Width(content, fontSize)).Within(0.001));
                Assert.That(text.Height, Is.EqualTo(metrics.LineHeight(fontSize)).Within(0.001));
                Assert.That(text.Label!.Position, Is.EqualTo(text.Position));
                Assert.That(text.Style.Resolved.Shape, Is.EqualTo(ShapeKind.None));
                Assert.That(svg.Descendants(Svg + "text").Single().Value, Is.EqualTo(content), "on one line");
                Assert.That(svg.Descendants(Svg + "path"), Is.Empty);
            });
        }

        [Test]
        public void Verify_that_a_text_is_wrapped_to_its_persisted_width()
        {
            var text = this.Build("Text", "one two three four five six", 60, -1);

            Assert.Multiple(() =>
            {
                Assert.That(text.Width, Is.EqualTo(60));
                Assert.That(text.Label!.Width, Is.EqualTo(60));
                Assert.That(text.Height, Is.GreaterThan(new TextMetrics().LineHeight(text.Style.Resolved.FontSize) * 1.5));
            });
        }

        [Test]
        public void Verify_that_style_described_annotation_notes_render()
        {
            var notes = this.diagram.QueryAllBoxes()
                .Where(box => box.SemanticElement == null && box.Style.Resolved.Shape == ShapeKind.Note)
                .ToList();

            var texts = System.Xml.Linq.XDocument.Parse(this.SvgExporter.Export(this.diagram)).Descendants(Svg + "text").Select(text => text.Value).ToList();

            Assert.Multiple(() =>
            {
                Assert.That(notes, Has.Count.EqualTo(3), "the three architecture-driver notes are recovered");
                Assert.That(notes, Has.All.Matches<Box>(note => note.Label != null && note.Label.Text.Contains("ARCHITECTURE DRIVER")), "each note carries its style-described text");
                Assert.That(texts, Has.Some.Matches<string>(text => text.Contains("ARCHITECTURE DRIVER")), "the note text renders into the SVG");
            });
        }

        /// <summary>
        /// Builds the box of a note or text.
        /// </summary>
        /// <param name="type">the notation type</param>
        /// <param name="description">the text</param>
        /// <param name="width">the persisted width, or -1</param>
        /// <param name="height">the persisted height, or -1</param>
        /// <returns>the box</returns>
        private Box Build(string type, string description, int width, int height)
        {
            return this.BuildDiagram(type, description, width, height).Boxes.Single();
        }

        /// <summary>
        /// Builds a diagram with one note or text.
        /// </summary>
        /// <param name="type">the notation type</param>
        /// <param name="description">the text</param>
        /// <param name="width">the persisted width, or -1</param>
        /// <param name="height">the persisted height, or -1</param>
        /// <returns>the diagram</returns>
        private Diagram BuildDiagram(string type, string description, int width, int height)
        {
            var notationDiagram = new Notation.Diagram { Id = "notation" };
            notationDiagram.PersistedChildren.Add(new Notation.Shape { Id = "shape", Type = type, Description = description, LayoutConstraint = new Notation.Bounds { X = 20, Y = 30, Width = width, Height = height } });

            var representation = new SiriusDiagram.DSemanticDiagram { Id = "representation" };
            representation.OwnedAnnotationEntries.Add(new SiriusDescription.AnnotationEntry { Source = "GMF_DIAGRAMS", Data = notationDiagram });

            return this.DiagramBuilder.Build(representation);
        }
    }
}
