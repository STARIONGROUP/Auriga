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
    using Auriga.Diagram.Viewpoint;
    using Auriga.Model.Capellacommon;
    using Auriga.Model.Capellacore;
    using Auriga.Model.Capellamodeller;
    using Auriga.Model.Fa;
    using Auriga.Model.Information;
    using Auriga.Xmi.Core.Readers;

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

        private static readonly string[] SemanticReferences = { "target", "semanticElements" };

        private static readonly string[] MixedIdentifiers = { "p", "missing.capella#a", "c", "missing.capella#b" };

        private static readonly string[] MixedTypes = { "missing.capella#a Constraint", "missing.capella#b Part" };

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
        public void Verify_that_a_changed_reference_of_a_diagram_gets_the_type_of_its_new_target()
        {
            var result = XmiReaderBuilder.Create().BuildAirdModelLoader().Load(Path.Combine(TestContext.CurrentContext.TestDirectory, "TestData", "coffee-machine-demo.aird"));
            var port = result.Elements.Values.OfType<IComponentPort>().First();
            var element = result.Elements.Values.OfType<IDRepresentationElement>().First(candidate => candidate is IDSemanticDecorator { Target: IState });
            ((IDSemanticDecorator)element).Target = port;
            element.SemanticElements.Clear();
            element.SemanticElements.Add(port);

            var document = this.WriteDiagram(result);
            var written = document.Descendants().Single(candidate => Id(candidate) == element.Id);

            Assert.Multiple(() =>
            {
                foreach (var name in SemanticReferences)
                {
                    var reference = written.Elements(name).Single();

                    Assert.That(Expand(reference, reference.Attribute(Xmi + "type")!.Value), Is.EqualTo("http://www.polarsys.org/capella/core/fa ComponentPort"), name);
                    Assert.That(reference.Attribute("href")!.Value, Is.EqualTo("coffee-machine-demo.capella#" + port.Id), name);
                }
            });
        }

        [Test]
        public void Verify_that_a_reference_of_a_diagram_that_was_read_without_a_type_is_written_with_it()
        {
            // The form in which earlier versions of XmiWriter wrote these references.
            const string Name = "coffee-machine-demo.aird";
            var folder = Path.Combine(TestContext.CurrentContext.TestDirectory, "TestData");
            var document = XDocument.Load(Path.Combine(folder, Name));

            foreach (var reference in document.Descendants("target").Where(candidate => candidate.Attribute("href") != null).ToList())
            {
                reference.Parent!.SetAttributeValue("target", reference.Attribute("href")!.Value);
                reference.Remove();
            }

            document.Save(Path.Combine(this.directory, Name));
            File.Copy(Path.Combine(folder, "coffee-machine-demo.capella"), Path.Combine(this.directory, "coffee-machine-demo.capella"));

            this.WriteDiagram(XmiReaderBuilder.Create().BuildAirdModelLoader().Load(Path.Combine(this.directory, Name)));

            var original = References(Path.Combine(folder, Name)).Where(reference => reference.Contains(" <target> ", StringComparison.Ordinal)).ToList();
            var written = References(Path.Combine(this.directory, "written", Name)).Where(reference => reference.Contains(" <target> ", StringComparison.Ordinal));

            Assert.That(original, Is.Not.Empty);
            Assert.That(written, Is.EqualTo(original));
        }

        [Test]
        public void Verify_that_a_contained_element_gets_the_prefix_of_its_own_namespace()
        {
            // Reading does not tell the two namespaces apart, so only the written file shows a wrong one.
            var path = Path.Combine(this.directory, "model.aird");
            File.WriteAllText(
                path,
                "<diagram:DSemanticDiagram xmi:version=\"2.0\" xmlns:xmi=\"http://www.omg.org/XMI\" xmlns:diagram=\"http://www.eclipse.org/sirius/diagram/1.1.0\" " +
                "xmlns:d2=\"http://www.eclipse.org/sirius/description/1.1.0\" xmlns:description=\"http://www.eclipse.org/sirius/diagram/description/1.1.0\" uid=\"_d\">" +
                "<eAnnotations xmi:type=\"d2:DAnnotation\" uid=\"_n\" source=\"s\"/>" +
                "<description xmi:type=\"description:DiagramDescription\" href=\"platform:/plugin/x/y.odesign#//@z\"/></diagram:DSemanticDiagram>");

            var written = Path.Combine(this.directory, "written.aird");
            XmiWriterBuilder.Create().Build().Write(XmiReaderBuilder.Create().Build().Read(path).Root, written);

            var diagram = XDocument.Load(written).Root!.Elements().Single();
            var annotation = diagram.Element("eAnnotations")!;
            var description = diagram.Element("description")!;

            Assert.Multiple(() =>
            {
                Assert.That(Expand(annotation, annotation.Attribute(Xmi + "type")!.Value), Is.EqualTo("http://www.eclipse.org/sirius/description DAnnotation"));
                Assert.That(Expand(description, description.Attribute(Xmi + "type")!.Value), Is.EqualTo("http://www.eclipse.org/sirius/diagram/description DiagramDescription"));
            });
        }

        [Test]
        public void Verify_that_a_list_with_local_and_typed_references_is_read_and_written()
        {
            var project = this.ReadProject(
                "id=\"p\"",
                "<ownedConstraints xsi:type=\"capellacore:Constraint\" id=\"c\" constrainedElements=\"#p capellacore:Constraint missing.capella#a #c cs:Part missing.capella#b\"/>");
            var constraint = project.OwnedConstraints.Single();

            var written = Path.Combine(this.directory, "written.capella");
            XmiWriterBuilder.Create().Build().Write(project, written);
            var element = XDocument.Load(written).Root!.Element("ownedConstraints")!;
            var parts = element.Attribute("constrainedElements")!.Value.Split(' ');

            Assert.Multiple(() =>
            {
                Assert.That(constraint.MultiValueReferencePropertyIdentifiers["ConstrainedElements"], Is.EqualTo(MixedIdentifiers));
                Assert.That(constraint.ReferenceTypes.Select(pair => pair.Key + " " + pair.Value.Name), Is.EquivalentTo(MixedTypes));
                Assert.That(parts, Has.Length.EqualTo(6));
                Assert.That(string.Join(" ", parts[0], parts[2], parts[3], parts[5]), Is.EqualTo("#p missing.capella#a #c missing.capella#b"));
                Assert.That(Expand(element, parts[1]), Is.EqualTo("http://www.polarsys.org/capella/core/core Constraint"));
                Assert.That(Expand(element, parts[4]), Is.EqualTo("http://www.polarsys.org/capella/core/cs Part"));
            });
        }

        [Test]
        public void Verify_that_a_path_with_a_space_is_not_read_as_a_type()
        {
            const string Reference = "platform:/resource/My Project/lib.capella#s";
            var project = this.ReadProject($"id=\"p\" status=\"{Reference}\"", string.Empty);

            Assert.Multiple(() =>
            {
                Assert.That(project.SingleValueReferencePropertyIdentifiers["Status"], Is.EqualTo(Reference));
                Assert.That(project.ReferenceTypes, Is.Empty);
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
        /// Writes the diagram document of a model to the folder <c>written</c>, and loads what was written.
        /// </summary>
        private XDocument WriteDiagram(XmiReaderResult result)
        {
            var written = Path.Combine(this.directory, "written");
            Directory.CreateDirectory(written);

            var roots = result.Elements.Values.Where(element => element.Container == null && element != result.Root).Prepend(result.Root).ToList();
            XmiWriterBuilder.Create().Build().Write(roots, Path.Combine(written, "coffee-machine-demo.aird"));

            return XDocument.Load(Path.Combine(written, "coffee-machine-demo.aird"));
        }

        private IProject ReadProject(string attributes, string content)
        {
            var path = Path.Combine(this.directory, "model.capella");
            File.WriteAllText(
                path,
                "<capellamodeller:Project xmi:version=\"2.0\" xmlns:xmi=\"http://www.omg.org/XMI\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" " +
                "xmlns:capellacore=\"http://www.polarsys.org/capella/core/core/7.0.0\" xmlns:cs=\"http://www.polarsys.org/capella/core/cs/7.0.0\" " +
                $"xmlns:capellamodeller=\"http://www.polarsys.org/capella/core/modeller/7.0.0\" {attributes}>{content}</capellamodeller:Project>");

            return (IProject)XmiReaderBuilder.Create().Build().Read(path).Root;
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
