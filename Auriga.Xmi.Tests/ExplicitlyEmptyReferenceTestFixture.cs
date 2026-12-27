// ------------------------------------------------------------------------------------------------
// <copyright file="ExplicitlyEmptyReferenceTestFixture.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Xmi.Tests
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Text;
    using System.Xml.Linq;

    using Auriga.Core;
    using Auriga.Diagram.Notation;

    using NUnit.Framework;

    /// <summary>
    /// Tests that the explicitly empty <c>element</c> of a note, a text or the attachment of a note is read and
    /// written. Sirius treats such a view as broken when its <c>element</c> is not set instead of empty.
    /// </summary>
    [TestFixture]
    public class ExplicitlyEmptyReferenceTestFixture
    {
        private const string Document = "views.xmi";

        private static readonly XNamespace Xmi = "http://www.omg.org/XMI";

        private static readonly XNamespace Xsi = "http://www.w3.org/2001/XMLSchema-instance";

        // The first has 150 in the main file, and 3 in each of two fragments.
        [TestCase("fragmented-sysmodel/sysmodel.aird", 156)]
        [TestCase("In-Flight Entertainment System.aird", 98)]
        [TestCase("Crowd_Surveillance_System_in_DARC.aird", 26)]
        public void Verify_that_the_empty_elements_of_a_model_are_written_as_they_were_read(string model, int count)
        {
            var path = Path.Combine(TestContext.CurrentContext.TestDirectory, "TestData", model);
            var folder = Path.GetDirectoryName(path)!;
            var result = XmiReaderBuilder.Create().Build().Read(path);
            var roots = result.Elements.Values.Where(element => element.Container == null && element != result.Root).Prepend(result.Root).ToList();
            var directory = Directory.CreateTempSubdirectory("auriga-empty-reference-").FullName;

            try
            {
                XmiWriterBuilder.Create().Build().Write(roots, Path.Combine(directory, Path.GetFileName(path)));

                var files = Directory.GetFiles(directory, "*", SearchOption.AllDirectories);
                var original = files.ToDictionary(file => file, file => EmptyElements(XDocument.Load(Path.Combine(folder, Path.GetRelativePath(directory, file)))));

                Assert.Multiple(() =>
                {
                    Assert.That(original.Values.Sum(owners => owners.Count), Is.EqualTo(count));

                    foreach (var file in files)
                    {
                        Assert.That(EmptyElements(XDocument.Load(file)), Is.EquivalentTo(original[file]), file);
                    }
                });
            }
            finally
            {
                Directory.Delete(directory, recursive: true);
            }
        }

        [TestCase("<element xsi:nil=\"true\"/>", true)]
        [TestCase("<element xsi:nil=\"1\"/>", true)]
        [TestCase("<element xsi:nil=\"false\"/>", false)]
        [TestCase("<element/>", false)]
        [TestCase("", false)]
        public void Verify_that_only_an_element_that_is_explicitly_empty_is_written_as_such(string content, bool isEmpty)
        {
            var diagram = Read($"<children xmi:type=\"notation:Shape\" xmi:id=\"_note\" type=\"Note\">{content}</children>");
            var note = diagram.PersistedChildren.Single();

            Assert.Multiple(() =>
            {
                Assert.That(note.Element, Is.Null);
                Assert.That(note.ExplicitlyEmptyReferences.Contains(nameof(IView.Element)), Is.EqualTo(isEmpty));
                Assert.That(EmptyElements(Write(diagram)), Is.EqualTo(isEmpty ? new List<string?> { "_note" } : new List<string?>()));
            });
        }

        [Test]
        public void Verify_that_an_element_that_did_not_resolve_is_written_and_not_the_empty_value()
        {
            var diagram = Read("<children xmi:type=\"notation:Shape\" xmi:id=\"_note\"><element xmi:type=\"notation:Shape\" href=\"other.xmi#_x\"/></children>");
            var note = diagram.PersistedChildren.Single();
            var written = Write(diagram).Descendants("element").Single();

            note.ExplicitlyEmptyReferences.Add(nameof(IView.Element));
            var marked = Write(diagram).Descendants("element").Single();

            Assert.Multiple(() =>
            {
                Assert.That(note.Element, Is.Null);
                Assert.That(written.Attribute("href")?.Value, Is.EqualTo("other.xmi#_x"));
                Assert.That(written.Attribute(Xsi + "nil"), Is.Null);
                Assert.That(marked.ToString(), Is.EqualTo(written.ToString()), "the reference is kept when the property is marked as empty");
            });
        }

        [Test]
        public void Verify_that_a_view_whose_element_is_cleared_is_only_empty_when_that_is_recorded()
        {
            var diagram = Read("<children xmi:type=\"notation:Shape\" xmi:id=\"_note\" element=\"_diagram\"/>");
            var note = diagram.PersistedChildren.Single();
            Assert.That(note.Element, Is.SameAs(diagram));

            note.Element = null!;
            var cleared = Write(diagram).Descendants("children").Single();

            note.ExplicitlyEmptyReferences.Add(nameof(IView.Element));
            var empty = Write(diagram);

            Assert.Multiple(() =>
            {
                Assert.That(cleared.Attribute("element"), Is.Null);
                Assert.That(cleared.Elements("element"), Is.Empty);
                Assert.That(empty.Descendants("children").Single().Attribute("element"), Is.Null);
                Assert.That(EmptyElements(empty), Is.EqualTo(new List<string?> { "_note" }));
            });
        }

        [Test]
        public void Verify_that_a_view_with_an_element_is_not_written_as_empty()
        {
            var diagram = Read("<children xmi:type=\"notation:Shape\" xmi:id=\"_note\" type=\"Note\"><element xsi:nil=\"true\"/></children>");
            var note = diagram.PersistedChildren.Single();

            note.Element = diagram;
            var local = Write(diagram).Descendants("children").Single();

            note.Element = new Shape { Id = "_other", SourceDocument = "other.xmi" };
            var other = Write(diagram).Descendants("element").Single();

            note.Element = null!;
            var cleared = Write(diagram);

            Assert.Multiple(() =>
            {
                Assert.That(local.Attribute("element")?.Value, Is.EqualTo("#_diagram"));
                Assert.That(local.Elements("element"), Is.Empty);
                Assert.That(other.Attribute("href")?.Value, Is.EqualTo("other.xmi#_other"));
                Assert.That(other.Attribute(Xsi + "nil"), Is.Null);
                Assert.That(EmptyElements(cleared), Has.Count.EqualTo(1));
            });
        }

        [Test]
        public void Verify_that_a_new_note_can_be_given_an_empty_element()
        {
            var diagram = Read(string.Empty);
            var note = new Shape { Id = "_new", Type = "Note" };
            note.ExplicitlyEmptyReferences.Add(nameof(IView.Element));
            diagram.PersistedChildren.Add(note);

            Assert.That(EmptyElements(Write(diagram)), Is.EqualTo(new List<string?> { "_new" }));
        }

        private static IDiagram Read(string content)
        {
            var xml =
                "<notation:Diagram xmi:version=\"2.0\" xmlns:xmi=\"http://www.omg.org/XMI\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" " +
                $"xmlns:notation=\"http://www.eclipse.org/gmf/runtime/1.0.3/notation\" xmi:id=\"_diagram\">{content}</notation:Diagram>";

            using var stream = new MemoryStream(Encoding.UTF8.GetBytes(xml));
            return (IDiagram)XmiReaderBuilder.Create().Build().Read(stream, Document).Root;
        }

        private static XDocument Write(IAurigaElement root)
        {
            using var stream = new MemoryStream();
            XmiWriterBuilder.Create().Build().WriteDocument(root, stream, Document);

            return XDocument.Parse(Encoding.UTF8.GetString(stream.ToArray()));
        }

        /// <summary>
        /// Lists the identifiers of the views with an explicitly empty <c>element</c>, in document order.
        /// </summary>
        private static List<string?> EmptyElements(XDocument document)
        {
            return document.Descendants("element")
                .Where(element => string.Equals(element.Attribute(Xsi + "nil")?.Value, "true", StringComparison.Ordinal))
                .Select(element => element.Parent!.Attribute(Xmi + "id")?.Value)
                .ToList();
        }
    }
}
