// ------------------------------------------------------------------------------------------------
// <copyright file="ChangedReferenceTestFixture.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Xmi.Tests
{
    using System;
    using System.IO;
    using System.Linq;

    using Auriga.Core;
    using Auriga.Model.Capellacore;
    using Auriga.Model.Capellamodeller;
    using Auriga.Model.Fa;
    using Auriga.Model.Information;
    using Auriga.Xmi.Core.Readers;

    using NUnit.Framework;

    /// <summary>
    /// Tests that references changed on elements that were read from a file are written, by reading a model,
    /// changing it, writing it and reading it again.
    /// </summary>
    [TestFixture]
    public class ChangedReferenceTestFixture
    {
        private const string Namespaces =
            "xmi:version=\"2.0\" xmlns:xmi=\"http://www.omg.org/XMI\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" " +
            "xmlns:capellacore=\"http://www.polarsys.org/capella/core/core/7.0.0\" " +
            "xmlns:capellamodeller=\"http://www.polarsys.org/capella/core/modeller/7.0.0\"";

        private string directory = null!;

        [SetUp]
        public void SetUp()
        {
            this.directory = Path.Combine(Path.GetTempPath(), "auriga-changed-reference-" + Guid.NewGuid().ToString("N"));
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
        public void Verify_that_changed_references_of_a_real_model_are_written()
        {
            var result = Read(Path.Combine(TestContext.CurrentContext.TestDirectory, "TestData", "in-flight-entertainment-system.capella"));
            var exchanges = result.Root.QueryAllContainedElements().OfType<IFunctionalExchange>().ToList();

            var changed = exchanges[0];
            changed.Target = exchanges.First(exchange => exchange.Target != changed.Target).Target;

            var cleared = exchanges[1];
            cleared.Source = null;

            var withItems = exchanges.Where(exchange => exchange.ExchangedItems.Count > 0).Take(2).ToList();
            var added = result.Elements.Values.OfType<IExchangeItem>().First(item => !withItems[0].ExchangedItems.Contains(item));
            withItems[0].ExchangedItems.Add(added);
            withItems[1].ExchangedItems.Clear();

            var expectedItems = withItems[0].ExchangedItems.Select(item => item.Id).ToList();
            var written = this.WriteAndRead(result, "model.capella");

            Assert.Multiple(() =>
            {
                Assert.That(((IFunctionalExchange)written.Elements[changed.Id!]).Target.Id, Is.EqualTo(changed.Target.Id));
                Assert.That(((IFunctionalExchange)written.Elements[cleared.Id!]).Source, Is.Null);
                Assert.That(((IFunctionalExchange)written.Elements[withItems[0].Id!]).ExchangedItems.Select(item => item.Id), Is.EqualTo(expectedItems));
                Assert.That(((IFunctionalExchange)written.Elements[withItems[1].Id!]).ExchangedItems, Is.Empty);
                Assert.That(written.Elements, Has.Count.EqualTo(result.Elements.Count));
            });
        }

        [Test]
        public void Verify_that_a_reference_changed_to_another_library_element_is_written()
        {
            // The name of the library project differs from the name of its folder.
            this.Save("library/.project", "<projectDescription><name>LibraryProject</name></projectDescription>");
            this.Save(
                "library/library.capella",
                Project(
                    "library",
                    "<ownedEnumerationPropertyTypes xsi:type=\"capellacore:EnumerationPropertyType\" id=\"type\">" +
                    "<ownedLiterals xsi:type=\"capellacore:EnumerationPropertyLiteral\" id=\"draft\"/>" +
                    "<ownedLiterals xsi:type=\"capellacore:EnumerationPropertyLiteral\" id=\"approved\"/>" +
                    "</ownedEnumerationPropertyTypes>"));
            this.Save("client/.project", "<projectDescription><name>ClientProject</name></projectDescription>");
            this.Save(
                "client/client.capella",
                Project("client", "<status xsi:type=\"capellacore:EnumerationPropertyLiteral\" href=\"platform:/resource/LibraryProject/library.capella#draft\"/>"));

            var result = Read(Path.Combine(this.directory, "client", "client.capella"));
            var type = (IEnumerationPropertyType)((IAurigaElement)((IProject)result.Root).Status).Container!;
            ((IProject)result.Root).Status = type.OwnedLiterals.Single(literal => literal.Id == "approved");

            var written = this.WriteAndRead(result, Path.Combine("client", "client.capella"));

            Assert.Multiple(() =>
            {
                Assert.That(((IAurigaElement?)((IProject)written.Root).Status)?.Id, Is.EqualTo("approved"));
                Assert.That(written.UnresolvedReferences, Is.Empty);
                Assert.That(
                    File.ReadAllText(Path.Combine(this.directory, "client", "client.capella")),
                    Does.Contain("status=\"org.polarsys.capella.core.data.capellacore:EnumerationPropertyLiteral platform:/resource/LibraryProject/library.capella#approved\""));
            });
        }

        [Test]
        public void Verify_that_a_reference_changed_to_an_element_of_a_library_of_a_library_is_written()
        {
            const string Status = "<status xsi:type=\"capellacore:EnumerationPropertyLiteral\" href=\"platform:/resource/";

            this.Save("client/.project", "<projectDescription><name>Client</name></projectDescription>");
            this.Save("client/client.capella", Project("client", Status + "First%20Library/first.capella#one\"/>"));
            this.Save("first/.project", "<projectDescription><name>First Library</name></projectDescription>");
            this.Save("first/first.capella", Project("first", Literal("one") + Status + "Second%20Library/models/the%20second.capella#two\"/>"));
            this.Save("second/.project", "<projectDescription><name>Second Library</name></projectDescription>");
            this.Save("second/models/the second.capella", Project("second", Literal("two")));

            var result = Read(Path.Combine(this.directory, "client", "client.capella"));
            ((IProject)result.Root).Status = result.Elements.Values.OfType<IEnumerationPropertyLiteral>().Single(literal => literal.Id == "two");

            var written = this.WriteAndRead(result, Path.Combine("client", "client.capella"));

            Assert.Multiple(() =>
            {
                Assert.That(((IAurigaElement?)((IProject)written.Root).Status)?.Id, Is.EqualTo("two"));
                Assert.That(
                    File.ReadAllText(Path.Combine(this.directory, "client", "client.capella")),
                    Does.Contain("status=\"org.polarsys.capella.core.data.capellacore:EnumerationPropertyLiteral platform:/resource/Second%20Library/models/the%20second.capella#two\""));
            });
        }

        [Test]
        public void Verify_that_a_removed_fragment_is_not_referred_to_and_a_missing_one_still_is()
        {
            const string Root = "<ownedModelRoots xsi:type=\"capellamodeller:SystemEngineering\" href=";

            this.Save("model.capella", Project("project", Root + "\"a.capellafragment#a\"/>" + Root + "\"missing.capellafragment#m\"/>" + Root + "\"b.capellafragment#b\"/>"));
            this.Save("a.capellafragment", $"<capellamodeller:SystemEngineering {Namespaces} id=\"a\"/>");
            this.Save("b.capellafragment", $"<capellamodeller:SystemEngineering {Namespaces} id=\"b\"/>");

            var result = Read(Path.Combine(this.directory, "model.capella"));
            var project = (IProject)result.Root;
            project.OwnedModelRoots.Remove(project.OwnedModelRoots.Single(root => root.Id == "a"));

            var written = this.WriteAndRead(result, "model.capella");

            Assert.Multiple(() =>
            {
                Assert.That(((IProject)written.Root).OwnedModelRoots.Select(root => root.Id).Single(), Is.EqualTo("b"));
                Assert.That(written.UnresolvedReferences.Single().TargetIdentifier, Is.EqualTo("missing.capellafragment#m"));
                Assert.That(File.ReadAllText(Path.Combine(this.directory, "model.capella")), Does.Not.Contain("a.capellafragment"));
            });
        }

        private static XmiReaderResult Read(string path)
        {
            return XmiReaderBuilder.Create().BuildCapellaModelLoader().Load(path);
        }

        private static string Project(string id, string content)
        {
            return $"<capellamodeller:Project {Namespaces} id=\"{id}\">{content}</capellamodeller:Project>";
        }

        private static string Literal(string id)
        {
            return $"<ownedEnumerationPropertyTypes xsi:type=\"capellacore:EnumerationPropertyType\" id=\"type-{id}\">" +
                   $"<ownedLiterals xsi:type=\"capellacore:EnumerationPropertyLiteral\" id=\"{id}\"/></ownedEnumerationPropertyTypes>";
        }

        private XmiReaderResult WriteAndRead(XmiReaderResult result, string name)
        {
            var path = Path.Combine(this.directory, name);
            XmiWriterBuilder.Create().Build().Write(result.Root, path);

            return Read(path);
        }

        private void Save(string name, string xml)
        {
            var path = Path.Combine(this.directory, name);
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            File.WriteAllText(path, xml);
        }
    }
}
