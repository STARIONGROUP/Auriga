// ------------------------------------------------------------------------------------------------
// <copyright file="ReferenceTypeTestFixture.cs" company="Starion Group S.A.">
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
    using System.Text.RegularExpressions;
    using System.Xml.Linq;

    using Auriga.Core;
    using Auriga.Model.Capellacore;
    using Auriga.Model.Capellamodeller;
    using Auriga.Model.Fa;
    using Auriga.Model.Information;

    using NUnit.Framework;

    /// <summary>
    /// Tests that a reference to another document is written with the type of its target, in the form EMF
    /// uses, which needs the type to create an object for the target.
    /// </summary>
    [TestFixture]
    public partial class ReferenceTypeTestFixture
    {
        private static readonly XNamespace Xmi = "http://www.omg.org/XMI";

        private static readonly XNamespace Xsi = "http://www.w3.org/2001/XMLSchema-instance";

        private string directory = null!;

        [SetUp]
        public void SetUp()
        {
            this.directory = Path.Combine(Path.GetTempPath(), "auriga-reference-type-" + Guid.NewGuid().ToString("N"));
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

        [TestCase("sysmodel.aird")]
        [TestCase("sysmodel.capella")]
        public void Verify_that_references_to_other_documents_are_written_as_they_were_read(string name)
        {
            var folder = Path.Combine(TestContext.CurrentContext.TestDirectory, "TestData", "fragmented-sysmodel");
            var result = XmiReaderBuilder.Create().Build().Read(Path.Combine(folder, name));
            var roots = result.Elements.Values.Where(element => element.Container == null && element != result.Root).Prepend(result.Root).ToList();

            XmiWriterBuilder.Create().Build().Write(roots, Path.Combine(this.directory, name));

            var files = Directory.GetFiles(this.directory, "*", SearchOption.AllDirectories);
            Assert.That(files, Has.Length.GreaterThan(1));

            foreach (var file in files)
            {
                var original = References(Path.Combine(folder, Path.GetRelativePath(this.directory, file)));

                Assert.That(original, Is.Not.Empty);
                Assert.That(References(file), Is.EqualTo(original), file);
            }
        }

        [Test]
        public void Verify_that_the_types_in_a_list_of_references_are_not_read_as_identifiers()
        {
            var path = Path.Combine(TestContext.CurrentContext.TestDirectory, "TestData", "fragmented-sysmodel", "sysmodel.capella");
            var result = XmiReaderBuilder.Create().BuildCapellaModelLoader().Load(path);
            var exchange = result.Elements.Values.OfType<IFunctionalExchange>().First(candidate => candidate.ExchangedItems.OfType<IAurigaElement>().Any(item => item.SourceDocument != candidate.SourceDocument));

            Assert.Multiple(() =>
            {
                Assert.That(exchange.MultiValueReferencePropertyIdentifiers["ExchangedItems"], Has.Count.EqualTo(exchange.ExchangedItems.Count));
                Assert.That(exchange.ReferenceTypes.Values.Select(type => type.Name), Has.Member("ExchangeItem"));
                Assert.That(result.UnresolvedReferences.Where(reference => reference.TargetIdentifier.IndexOf('#') < 0 && reference.TargetIdentifier.Contains(':')), Is.Empty);
            });
        }

        [Test]
        public void Verify_that_a_changed_reference_gets_the_type_of_its_new_target_and_its_namespace_is_declared()
        {
            var path = Path.Combine(TestContext.CurrentContext.TestDirectory, "TestData", "fragmented-sysmodel", "sysmodel.capella");
            var result = XmiReaderBuilder.Create().BuildCapellaModelLoader().Load(path);
            var item = result.Elements.Values.OfType<IExchangeItem>().First(candidate => candidate.SourceDocument != result.Root.SourceDocument);
            var exchange = result.Elements.Values.OfType<IFunctionalExchange>().First(candidate => candidate.SourceDocument != item.SourceDocument && candidate.ExchangedItems.Count == 0);
            exchange.ExchangedItems.Add(item);

            XmiWriterBuilder.Create().Build().Write(result.Root, Path.Combine(this.directory, "sysmodel.capella"));

            var document = XDocument.Load(Path.Combine(this.directory, exchange.SourceDocument!));
            var element = document.Descendants().Single(candidate => (string?)candidate.Attribute("id") == exchange.Id);
            var parts = element.Attribute("exchangedItems")!.Value.Split(' ');

            Assert.Multiple(() =>
            {
                Assert.That(Expand(element, parts[0]), Is.EqualTo("http://www.polarsys.org/capella/core/information ExchangeItem"));
                Assert.That(parts[1], Does.EndWith("#" + item.Id));
            });
        }

        [Test]
        public void Verify_that_types_get_the_namespaces_the_document_is_written_with()
        {
            // The reference to a known package gets the version Auriga writes, that to an unknown one is kept,
            // and a type whose prefix is not declared is left out.
            var path = Path.Combine(this.directory, "model.capella");
            File.WriteAllText(
                path,
                "<capellamodeller:Project xmi:version=\"2.0\" xmlns:xmi=\"http://www.omg.org/XMI\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" " +
                "xmlns:capellacore=\"http://www.polarsys.org/capella/core/core/5.0.0\" xmlns:addon=\"http://example.org/addon/1.0\" " +
                "xmlns:capellamodeller=\"http://www.polarsys.org/capella/core/modeller/5.0.0\" id=\"p\" status=\"capellacore:EnumerationPropertyLiteral missing.capella#s\">" +
                "<ownedModelRoots xsi:type=\"addon:Root\" href=\"missing.capella#a\"/><ownedModelRoots xsi:type=\"unknown:Root\" href=\"missing.capella#b\"/>" +
                "</capellamodeller:Project>");

            var result = XmiReaderBuilder.Create().BuildCapellaModelLoader().Load(path);
            var written = Path.Combine(this.directory, "written.capella");
            XmiWriterBuilder.Create().Build().Write(result.Root, written);

            var root = XDocument.Load(written).Root!;
            var status = root.Attribute("status")!.Value.Split(' ');
            var types = root.Elements("ownedModelRoots").Select(element => element.Attribute(Xsi + "type")?.Value).ToList();

            Assert.Multiple(() =>
            {
                Assert.That(((IProject)result.Root).SingleValueReferencePropertyIdentifiers["Status"], Is.EqualTo("missing.capella#s"));
                Assert.That(root.GetNamespaceOfPrefix(status[0].Split(':')[0])?.NamespaceName, Is.EqualTo("http://www.polarsys.org/capella/core/core/7.0.0"));
                Assert.That(status[1], Is.EqualTo("missing.capella#s"));
                Assert.That(types, Is.EqualTo(new[] { "addon:Root", null }));
                Assert.That(root.GetNamespaceOfPrefix("addon")?.NamespaceName, Is.EqualTo("http://example.org/addon/1.0"));
            });
        }

        /// <summary>
        /// Lists the references of a file to other documents: the owner, the property, the form, the type and
        /// the target. Prefixes and versions of namespaces are left out, because those can differ.
        /// </summary>
        private static List<string> References(string path)
        {
            var references = new List<string>();

            foreach (var element in XDocument.Load(path).Descendants())
            {
                if (element.Attribute("href") is { } href)
                {
                    var type = element.Attribute(Xmi + "type") is { } xmiType ? "xmi " + Expand(element, xmiType.Value) : "xsi " + Expand(element, element.Attribute(Xsi + "type")!.Value);
                    references.Add($"{Id(element.Parent!)} <{element.Name.LocalName}> {type} {Uri.UnescapeDataString(href.Value)}");
                }

                foreach (var attribute in element.Attributes())
                {
                    references.AddRange(TypedReferenceRegex().Matches(attribute.Value)
                        .Select(match => $"{Id(element)} {attribute.Name.LocalName}= {Expand(element, match.Groups[1].Value)} {Uri.UnescapeDataString(match.Groups[2].Value)}"));
                }
            }

            references.Sort(StringComparer.Ordinal);
            return references;
        }

        private static string? Id(XElement element)
        {
            return (string?)element.Attribute("id") ?? (string?)element.Attribute("uid") ?? (string?)element.Attribute(Xmi + "id");
        }

        private static string Expand(XElement element, string type)
        {
            var parts = type.Split(':');
            var uri = element.GetNamespaceOfPrefix(parts[0])?.NamespaceName;

            return $"{VersionRegex().Replace(uri ?? "undeclared", string.Empty)} {parts[1]}";
        }

        [GeneratedRegex(@"(?<=^|\s)([\w.]+:\w+) ([^\s#<>]+\.\w+#[^\s<>]+)")]
        private static partial Regex TypedReferenceRegex();

        [GeneratedRegex(@"/\d+(\.\d+)*$")]
        private static partial Regex VersionRegex();
    }
}
