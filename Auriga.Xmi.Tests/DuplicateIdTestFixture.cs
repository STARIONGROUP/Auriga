// ------------------------------------------------------------------------------------------------
// <copyright file="DuplicateIdTestFixture.cs" company="Starion Group S.A.">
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

    using Auriga.Core;
    using Auriga.Diagram.Notation;
    using Auriga.Model.La;
    using Auriga.Xmi.Core.Cache;
    using Auriga.Xmi.Core.Readers;

    using NUnit.Framework;

    /// <summary>
    /// Tests that two elements with the same ID in a Capella model file stop the read, that they are read with
    /// a warning when <see cref="XmiReaderSettings.ReadInvalidModels"/> is set, and that duplicates in a diagram
    /// file are normal: only a reference to one gives a warning.
    /// </summary>
    [TestFixture]
    public class DuplicateIdTestFixture
    {
        private const string Namespaces =
            "xmlns:xmi=\"http://www.omg.org/XMI\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" " +
            "xmlns:la=\"http://www.polarsys.org/capella/core/la/7.0.0\" " +
            "xmlns:capellacore=\"http://www.polarsys.org/capella/core/core/7.0.0\" " +
            "xmlns:capellamodeller=\"http://www.polarsys.org/capella/core/modeller/7.0.0\" " +
            "xmlns:notation=\"http://www.eclipse.org/gmf/runtime/1.0.3/notation\"";

        private const string TwoFunctions =
            "\n  <ownedFunctions xsi:type=\"la:LogicalFunction\" id=\"x\" name=\"first\"/>" +
            "\n  <ownedFunctions xsi:type=\"la:LogicalFunction\" id=\"x\" name=\"second\"/>\n";

        private static readonly string[] ExpectedIds = { "x", "x", "y" };

        private static readonly bool[] ExpectedAdditions = { true, false, false, true };

        private string directory = null!;

        [SetUp]
        public void SetUp()
        {
            this.directory = Path.Combine(Path.GetTempPath(), "auriga-duplicate-id-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(this.directory);
        }

        [TearDown]
        public void TearDown()
        {
            if (Directory.Exists(this.directory))
            {
                Directory.Delete(this.directory, recursive: true);
            }
        }

        [Test]
        public void Verify_that_a_duplicate_ID_stops_the_read()
        {
            var exception = Assert.Throws<InvalidModelException>(() => Read(Function("root", TwoFunctions)));

            Assert.Multiple(() =>
            {
                Assert.That(exception!.DocumentName, Is.EqualTo("model"));
                Assert.That(exception.ElementId, Is.EqualTo("x"));
                Assert.That(exception.LineNumber, Is.EqualTo(3), "the line of the second element");
                Assert.That(exception.LinePosition, Is.EqualTo(4));
                Assert.That(exception.Message, Is.EqualTo("The LogicalFunction 'x' in the document 'model' is not valid at line 3, position 4: the ID is already used by another element, a LogicalFunction."));
            });
        }

        [Test]
        public void Verify_that_an_element_with_the_ID_of_its_container_stops_the_read()
        {
            Assert.That(
                () => Read(Function("root", "<ownedFunctions xsi:type=\"la:LogicalFunction\" id=\"root\"/>")),
                Throws.TypeOf<InvalidModelException>().With.Property(nameof(InvalidModelException.ElementId)).EqualTo("root"));
        }

        [TestCase(false)]
        [TestCase(true)]
        public void Verify_that_a_duplicate_ID_in_a_fragment_is_not_ignored(bool readInvalidModels)
        {
            this.Save("model.capella", Function("root", "<ownedFunctions xsi:type=\"la:LogicalFunction\" href=\"fragments/a.capellafragment#a\"/>"));
            this.Save("fragments/a.capellafragment", Function("a", TwoFunctions));

            this.VerifyFiles("model.capella", "fragments/a.capellafragment", readInvalidModels);
        }

        [TestCase(false)]
        [TestCase(true)]
        public void Verify_that_a_duplicate_ID_in_a_library_is_not_ignored(bool readInvalidModels)
        {
            const string Type = "<ownedEnumerationPropertyTypes xsi:type=\"capellacore:EnumerationPropertyType\" id=\"type\">";
            const string LiteralX = "<ownedLiterals xsi:type=\"capellacore:EnumerationPropertyLiteral\" id=\"x\"/>";

            this.Save("library/.project", "<projectDescription><name>LibraryProject</name></projectDescription>");
            this.Save("library/library.capella", Project("library", Type + LiteralX + LiteralX + "</ownedEnumerationPropertyTypes>"));
            this.Save("client/.project", "<projectDescription><name>ClientProject</name></projectDescription>");
            this.Save("client/client.capella", Project("client", "<status xsi:type=\"capellacore:EnumerationPropertyLiteral\" href=\"platform:/resource/LibraryProject/library.capella#x\"/>"));

            this.VerifyFiles("client/client.capella", "../library/library.capella", readInvalidModels);
        }

        [Test]
        public void Verify_that_the_same_ID_in_two_files_is_read()
        {
            this.Save(
                "model.capella",
                Function("root", "<ownedFunctions xsi:type=\"la:LogicalFunction\" id=\"x\"/><ownedFunctions xsi:type=\"la:LogicalFunction\" href=\"a.capellafragment#a\"/>"));
            this.Save("a.capellafragment", Function("a", "<ownedFunctions xsi:type=\"la:LogicalFunction\" id=\"x\"/>"));
            using var loggerFactory = new WarningLoggerFactory();

            var result = this.ReadFile("model.capella", readInvalidModels: false, loggerFactory);

            Assert.Multiple(() =>
            {
                Assert.That(result.Root.QueryAllContainedElements().Count(element => element.Id == "x"), Is.EqualTo(2));
                Assert.That(loggerFactory.Warnings, Is.Empty);
            });
        }

        [Test]
        public void Verify_that_a_reader_can_read_the_same_file_again()
        {
            using var scope = XmiReaderBuilder.Create();
            this.Save("model.capella", Function("root", string.Empty));
            var reader = scope.Build();

            reader.Read(Path.Combine(this.directory, "model.capella"));

            Assert.That(() => reader.Read(Path.Combine(this.directory, "model.capella")), Throws.Nothing);
        }

        [Test]
        public void Verify_that_references_lead_to_the_first_element_when_invalid_models_are_read()
        {
            using var loggerFactory = new WarningLoggerFactory();

            var result = Read(
                Function("root", TwoFunctions + "<ownedFunctions xsi:type=\"la:LogicalFunction\" id=\"y\" abstractType=\"#x\"/>"),
                readInvalidModels: true,
                loggerFactory);

            var functions = ((ILogicalFunction)result.Root).OwnedFunctions;

            Assert.Multiple(() =>
            {
                Assert.That(functions.Select(function => function.Id), Is.EqualTo(ExpectedIds));
                Assert.That(result.Elements["x"], Is.SameAs(functions[0]));
                Assert.That(functions[2].AbstractType, Is.SameAs(functions[0]));
                Assert.That(loggerFactory.Warnings, Has.Count.EqualTo(2));
                Assert.That(loggerFactory.Warnings, Has.One.EndsWith("the ID is already used by another element, a LogicalFunction. References to the ID lead to that element."));
                Assert.That(loggerFactory.Warnings, Has.One.Contains("The ID x is used by more than one element of the document model"));
            });
        }

        [TestCase("id=\"x\"", TestName = "Verify_that_the_references_of_the_second_element_with_an_ID_are_resolved")]
        [TestCase("", TestName = "Verify_that_the_references_of_an_element_without_an_ID_are_resolved")]
        public void Verify_that_the_references_of_every_element_are_resolved(string id)
        {
            var result = Read(
                Function(
                    "root",
                    "<ownedFunctions xsi:type=\"la:LogicalFunction\" id=\"x\"/>" +
                    $"<ownedFunctions xsi:type=\"la:LogicalFunction\" {id} abstractType=\"#y\"/>" +
                    "<ownedFunctions xsi:type=\"la:LogicalFunction\" id=\"y\"/>"),
                readInvalidModels: true);

            var functions = ((ILogicalFunction)result.Root).OwnedFunctions;

            Assert.Multiple(() =>
            {
                Assert.That(functions[1].AbstractType, Is.SameAs(functions[2]));
                Assert.That(functions[1].ResolvedReferences, Has.Count.EqualTo(1));
                Assert.That(result.UnresolvedReferences, Is.Empty);
                Assert.That(result.Elements["x"], Is.SameAs(functions[0]));
            });
        }

        [TestCase("id=\"x\"", "x")]
        [TestCase("", "")]
        public void Verify_that_a_reference_without_a_target_is_reported_for_every_element(string id, string expectedOwner)
        {
            var result = Read(
                Function("root", $"<ownedFunctions xsi:type=\"la:LogicalFunction\" id=\"x\"/><ownedFunctions xsi:type=\"la:LogicalFunction\" {id} abstractType=\"#missing\"/>"),
                readInvalidModels: true);

            var unresolved = result.UnresolvedReferences.Single();

            Assert.That((unresolved.OwningElementId, unresolved.TargetIdentifier), Is.EqualTo((expectedOwner, "missing")));
        }

        [Test]
        public void Verify_that_a_fragment_is_read_when_only_the_second_element_with_an_ID_refers_to_it()
        {
            this.Save(
                "model.capella",
                Function(
                    "root",
                    "<ownedFunctions xsi:type=\"la:LogicalFunction\" id=\"x\"/>" +
                    "<ownedFunctions xsi:type=\"la:LogicalFunction\" id=\"x\"><ownedFunctions xsi:type=\"la:LogicalFunction\" href=\"a.capellafragment#a\"/></ownedFunctions>"));
            this.Save("a.capellafragment", Function("a", string.Empty));
            using var loggerFactory = new WarningLoggerFactory();

            var result = this.ReadFile("model.capella", readInvalidModels: true, loggerFactory);

            var second = ((ILogicalFunction)result.Root).OwnedFunctions[1];

            Assert.Multiple(() =>
            {
                Assert.That(second.OwnedFunctions.Single().SourceDocument, Is.EqualTo("a.capellafragment"));
                Assert.That(result.UnresolvedReferences, Is.Empty);
            });
        }

        [Test]
        public void Verify_that_two_elements_with_the_same_ID_cannot_contain_the_same_fragment()
        {
            const string Second = "<ownedFunctions xsi:type=\"la:LogicalFunction\" id=\"x\"><ownedFunctions xsi:type=\"la:LogicalFunction\" href=\"a.capellafragment#a\"/></ownedFunctions>";

            this.Save("model.capella", Function("root", Second + Second));
            this.Save("a.capellafragment", Function("a", string.Empty));
            using var loggerFactory = new WarningLoggerFactory();

            Assert.That(
                () => this.ReadFile("model.capella", readInvalidModels: true, loggerFactory),
                Throws.TypeOf<InvalidModelException>().With.Message.Contains("already belongs to another container"));
        }

        [Test]
        public void Verify_that_a_reader_forgets_the_elements_of_the_previous_file()
        {
            this.Save(
                "model.capella",
                Function("root", "<ownedFunctions xsi:type=\"la:LogicalFunction\" id=\"x\"/><ownedFunctions xsi:type=\"la:LogicalFunction\" id=\"x\" abstractType=\"#missing\"/>"));
            using var loggerFactory = new WarningLoggerFactory();
            using var scope = CreateScope(readInvalidModels: true, loggerFactory);
            var reader = scope.Build();

            reader.Read(Path.Combine(this.directory, "model.capella"));
            var again = reader.Read(Path.Combine(this.directory, "model.capella"));

            Assert.That(again.UnresolvedReferences, Has.Count.EqualTo(1));
        }

        [Test]
        public void Verify_that_a_cache_that_only_keeps_the_first_element_can_be_used()
        {
            IXmiElementCache cache = new FirstElementCache();
            var element = new LogicalFunction { Id = "x" };

            cache.TryAdd(element);

            Assert.That(cache.AllElements, Is.EqualTo(new[] { element }));
        }

        [Test]
        public void Verify_that_the_cache_keeps_every_element_in_the_order_of_the_file()
        {
            var cache = new XmiElementCache();
            var elements = new[] { new LogicalFunction { Id = "x" }, new LogicalFunction(), new LogicalFunction { Id = "x" }, new LogicalFunction { Id = "y" } };

            var added = elements.Select(cache.TryAdd).ToList();

            Assert.Multiple(() =>
            {
                Assert.That(added, Is.EqualTo(ExpectedAdditions));
                Assert.That(cache.AllElements, Is.EqualTo(elements));
                Assert.That(cache.Values, Is.EqualTo(new[] { elements[0], elements[3] }));
                Assert.That(cache.Count, Is.EqualTo(2));
            });

            cache.Clear();

            Assert.That(cache.AllElements, Is.Empty);
        }

        [Test]
        public void Verify_that_the_references_of_the_second_element_with_an_ID_in_a_diagram_are_resolved()
        {
            var result = Read(Diagram(
                "<edges xsi:type=\"notation:Edge\" xmi:id=\"e\" source=\"y\" target=\"y\"/>" +
                "<edges xsi:type=\"notation:Edge\" xmi:id=\"e\" source=\"y\" target=\"missing\"/>"));

            var diagram = (IDiagram)result.Root;

            Assert.Multiple(() =>
            {
                Assert.That(diagram.PersistedEdges[1].Source, Is.SameAs(diagram.PersistedChildren[2]));
                Assert.That(result.UnresolvedReferences.Single().ToString(), Is.EqualTo("Edge(e).Target -> 'missing'"));
            });
        }

        [Test]
        public void Verify_that_a_diagram_fragment_is_read_when_only_the_second_element_with_an_ID_refers_to_it()
        {
            this.Save(
                "model.aird",
                Diagram("<children xsi:type=\"notation:Node\" xmi:id=\"x\"><children xsi:type=\"notation:Node\" href=\"a.airdfragment#n\"/></children>"));
            this.Save("a.airdfragment", $"<notation:Node {Namespaces} xmi:id=\"n\"/>");
            using var loggerFactory = new WarningLoggerFactory();

            var result = this.ReadFile("model.aird", readInvalidModels: false, loggerFactory);

            Assert.Multiple(() =>
            {
                Assert.That(((IDiagram)result.Root).PersistedChildren[3].PersistedChildren.Single().Id, Is.EqualTo("n"));
                Assert.That(result.UnresolvedReferences, Is.Empty);
                Assert.That(loggerFactory.Warnings, Is.Empty);
            });
        }

        [Test]
        public void Verify_that_a_duplicate_ID_in_a_diagram_is_read_without_a_warning()
        {
            using var loggerFactory = new WarningLoggerFactory();

            var result = Read(Diagram(string.Empty), loggerFactory: loggerFactory);

            Assert.Multiple(() =>
            {
                Assert.That(((IDiagram)result.Root).PersistedChildren, Has.Count.EqualTo(3));
                Assert.That(loggerFactory.Warnings, Is.Empty);
            });
        }

        [Test]
        public void Verify_that_references_to_a_duplicate_ID_in_a_diagram_give_one_warning()
        {
            using var loggerFactory = new WarningLoggerFactory();

            var result = Read(
                Diagram("<edges xsi:type=\"notation:Edge\" xmi:id=\"e\" source=\"x\" target=\"x\"/><edges xsi:type=\"notation:Edge\" xmi:id=\"f\" source=\"x\" target=\"y\"/>"),
                loggerFactory: loggerFactory);

            var diagram = (IDiagram)result.Root;

            Assert.Multiple(() =>
            {
                Assert.That(diagram.PersistedEdges.Select(edge => edge.Source), Is.All.SameAs(diagram.PersistedChildren[0]));
                Assert.That(loggerFactory.Warnings, Has.Count.EqualTo(1));
                Assert.That(loggerFactory.Warnings, Has.One.Contains("The ID x is used by more than one element of the document model"));
            });
        }

        private static string Function(string id, string content)
        {
            return $"<la:LogicalFunction {Namespaces} id=\"{id}\">{content}</la:LogicalFunction>";
        }

        private static string Project(string id, string content)
        {
            return $"<capellamodeller:Project {Namespaces} id=\"{id}\">{content}</capellamodeller:Project>";
        }

        private static string Diagram(string edges)
        {
            string Node(string id) => $"<children xsi:type=\"notation:Node\" xmi:id=\"{id}\"/>";

            return $"<notation:Diagram {Namespaces} xmi:id=\"d\">{Node("x")}{Node("x")}{Node("y")}{edges}</notation:Diagram>";
        }

        private static XmiReaderResult Read(string xml, bool readInvalidModels = false, WarningLoggerFactory? loggerFactory = null)
        {
            using var stream = new MemoryStream(Encoding.UTF8.GetBytes(xml));
            using var scope = CreateScope(readInvalidModels, loggerFactory ?? new WarningLoggerFactory());

            return scope.Build().Read(stream, "model");
        }

        private static XmiReaderScope CreateScope(bool readInvalidModels, WarningLoggerFactory loggerFactory)
        {
            return XmiReaderBuilder.Create()
                .UsingSettings(settings => settings.ReadInvalidModels = readInvalidModels)
                .WithLogger(loggerFactory);
        }

        /// <summary>
        /// Reads a model of which another document has two elements with the ID x, and checks that this stops
        /// the read, or gives a warning.
        /// </summary>
        private void VerifyFiles(string mainFile, string documentName, bool readInvalidModels)
        {
            using var loggerFactory = new WarningLoggerFactory();

            if (!readInvalidModels)
            {
                var exception = Assert.Throws<InvalidModelException>(() => this.ReadFile(mainFile, readInvalidModels, loggerFactory));

                Assert.That((exception!.DocumentName, exception.ElementId), Is.EqualTo((documentName, "x")));
                return;
            }

            var result = this.ReadFile(mainFile, readInvalidModels, loggerFactory);

            Assert.Multiple(() =>
            {
                Assert.That(result.UnresolvedReferences, Is.Empty);
                Assert.That(loggerFactory.Warnings, Has.One.Contains($"in the document '{documentName}' is not valid at line"));
            });
        }

        private XmiReaderResult ReadFile(string name, bool readInvalidModels, WarningLoggerFactory loggerFactory)
        {
            using var scope = CreateScope(readInvalidModels, loggerFactory);

            return scope.Build().Read(Path.Combine(this.directory, name));
        }

        private void Save(string name, string xml)
        {
            var path = Path.Combine(this.directory, name);
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            File.WriteAllText(path, xml);
        }

        /// <summary>
        /// A cache that was written before <see cref="IXmiElementCache.AllElements"/> existed.
        /// </summary>
        private sealed class FirstElementCache : IXmiElementCache
        {
            private readonly Dictionary<string, IAurigaElement> elements = new Dictionary<string, IAurigaElement>();

            public int Count => this.elements.Count;

            public IEnumerable<IAurigaElement> Values => this.elements.Values;

            public bool TryAdd(IAurigaElement element) => this.elements.TryAdd(XmiElementCache.Key(element.SourceDocument, element.Id!), element);

            public bool TryGetValue(string key, out IAurigaElement? element) => this.elements.TryGetValue(key, out element);

            public void Clear() => this.elements.Clear();
        }
    }
}
