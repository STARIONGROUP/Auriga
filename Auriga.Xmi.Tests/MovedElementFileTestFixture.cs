// ------------------------------------------------------------------------------------------------
// <copyright file="MovedElementFileTestFixture.cs" company="Starion Group S.A.">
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
    using System.Xml.Linq;

    using Auriga.Core;
    using Auriga.Diagram.Viewpoint;
    using Auriga.Model.Capellacore;
    using Auriga.Model.Capellamodeller;
    using Auriga.Model.La;
    using Auriga.Xmi.Core.Readers;

    using NUnit.Framework;

    /// <summary>
    /// Tests that an element that is moved to a parent in another file is written in that file, with the
    /// references to and from it, and that the root of a fragment keeps its own file.
    /// </summary>
    [TestFixture]
    public class MovedElementFileTestFixture
    {
        private const string Main = "m.capella";

        private const string FragmentF = "fragments/f.capellafragment";

        private const string FragmentG = "fragments/deep/g.capellafragment";

        private const string Namespaces =
            "xmi:version=\"2.0\" xmlns:xmi=\"http://www.omg.org/XMI\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" " +
            "xmlns:la=\"http://www.polarsys.org/capella/core/la/7.0.0\" " +
            "xmlns:capellacore=\"http://www.polarsys.org/capella/core/core/7.0.0\" " +
            "xmlns:capellamodeller=\"http://www.polarsys.org/capella/core/modeller/7.0.0\" " +
            "xmlns:viewpoint=\"http://www.eclipse.org/sirius/1.1.0\"";

        private string directory = null!;

        [SetUp]
        public void SetUp()
        {
            this.directory = Path.Combine(Path.GetTempPath(), "auriga-moved-element-" + Guid.NewGuid().ToString("N"));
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

        // The main file has the functions a, with a1 in it, and b. The fragments have f, with f1 in it, and g.
        // The type of b is a1, that of a1 is b, that of a is a1, that of f1 is a1, and that of g is f1.
        [TestCase(
            "a",
            "f",
            "root[b(la:LogicalFunction fragments/f.capellafragment#a1) @fragments/f.capellafragment#f @fragments/deep/g.capellafragment#g]",
            "f[f1(#a1) a(#a1)[a1(la:LogicalFunction ../m.capella#b)]]",
            "g(la:LogicalFunction ../f.capellafragment#f1)",
            TestName = "Verify_that_an_element_moved_from_the_main_file_to_a_fragment_is_written_in_the_fragment")]
        [TestCase(
            "f1",
            "root",
            "root[a(#a1)[a1(#b)] b(#a1) @fragments/f.capellafragment#f @fragments/deep/g.capellafragment#g f1(#a1)]",
            "f",
            "g(la:LogicalFunction ../../m.capella#f1)",
            TestName = "Verify_that_an_element_moved_from_a_fragment_to_the_main_file_is_written_in_the_main_file")]
        [TestCase(
            "f1",
            "g",
            "root[a(#a1)[a1(#b)] b(#a1) @fragments/f.capellafragment#f @fragments/deep/g.capellafragment#g]",
            "f",
            "g(#f1)[f1(la:LogicalFunction ../../m.capella#a1)]",
            TestName = "Verify_that_an_element_moved_between_two_fragments_is_written_in_the_second")]
        [TestCase(
            "a1",
            "f1",
            "root[a(la:LogicalFunction fragments/f.capellafragment#a1) b(la:LogicalFunction fragments/f.capellafragment#a1) @fragments/f.capellafragment#f @fragments/deep/g.capellafragment#g]",
            "f[f1(#a1)[a1(la:LogicalFunction ../m.capella#b)]]",
            "g(la:LogicalFunction ../f.capellafragment#f1)",
            TestName = "Verify_that_an_element_moved_to_an_element_inside_a_fragment_is_written_in_the_fragment")]
        [TestCase(
            "f",
            "g",
            "root[a(#a1)[a1(#b)] b(#a1) @fragments/deep/g.capellafragment#g]",
            "f[f1(la:LogicalFunction ../m.capella#a1)]",
            "g(la:LogicalFunction ../f.capellafragment#f1)[@../f.capellafragment#f]",
            TestName = "Verify_that_the_root_of_a_fragment_that_is_moved_stays_in_its_own_file")]
        [TestCase(
            "a",
            "b",
            "root[b(#a1)[a(#a1)[a1(#b)]] @fragments/f.capellafragment#f @fragments/deep/g.capellafragment#g]",
            "f[f1(la:LogicalFunction ../m.capella#a1)]",
            "g(la:LogicalFunction ../f.capellafragment#f1)",
            TestName = "Verify_that_an_element_moved_within_a_file_stays_in_that_file")]
        public void Verify_the_files_after_a_move(string moved, string parent, string main, string f, string g)
        {
            var result = this.ReadModel();

            Find(result, parent).OwnedFunctions.Add(Find(result, moved));

            this.VerifyFiles(result, main, f, g);
        }

        [Test]
        public void Verify_that_an_element_that_is_removed_first_and_then_added_is_written_in_the_file_of_its_new_parent()
        {
            var result = this.ReadModel();
            var a = Find(result, "a");

            ((ILogicalFunction)result.Root).OwnedFunctions.Remove(a);
            Find(result, "f").OwnedFunctions.Insert(0, a);

            this.VerifyFiles(
                result,
                "root[b(la:LogicalFunction fragments/f.capellafragment#a1) @fragments/f.capellafragment#f @fragments/deep/g.capellafragment#g]",
                "f[a(#a1)[a1(la:LogicalFunction ../m.capella#b)] f1(#a1)]",
                "g(la:LogicalFunction ../f.capellafragment#f1)");
        }

        [Test]
        public void Verify_that_an_element_that_is_moved_back_gives_the_files_that_were_read()
        {
            var result = this.ReadModel();
            var before = this.Files();
            var a = Find(result, "a");

            Find(result, "f").OwnedFunctions.Add(a);
            Find(result, "g").OwnedFunctions.Add(a);
            ((ILogicalFunction)result.Root).OwnedFunctions.Insert(0, a);
            this.Write(result.Root);

            Assert.That(this.Files(), Is.EqualTo(before));
        }

        [Test]
        public void Verify_that_a_fragment_inside_a_moved_element_keeps_its_own_file()
        {
            var result = this.ReadModel();
            var b = Find(result, "b");

            b.OwnedFunctions.Add(Find(result, "f"));
            Find(result, "g").OwnedFunctions.Add(b);

            this.VerifyFiles(
                result,
                "root[a(#a1)[a1(la:LogicalFunction fragments/deep/g.capellafragment#b)] @fragments/deep/g.capellafragment#g]",
                "f[f1(la:LogicalFunction ../m.capella#a1)]",
                "g(la:LogicalFunction ../f.capellafragment#f1)[b(la:LogicalFunction ../../m.capella#a1)[@../f.capellafragment#f]]");
        }

        [Test]
        public void Verify_that_a_reference_to_a_new_element_in_another_file_has_a_path()
        {
            var result = this.ReadModel();
            var created = new LogicalFunction { Id = "new", AbstractType = Find(result, "b") };

            Find(result, "f").OwnedFunctions.Add(created);
            Find(result, "b").AbstractType = created;

            this.VerifyFiles(
                result,
                "root[a(#a1)[a1(#b)] b(la:LogicalFunction fragments/f.capellafragment#new) @fragments/f.capellafragment#f @fragments/deep/g.capellafragment#g]",
                "f[f1(la:LogicalFunction ../m.capella#a1) new(la:LogicalFunction ../m.capella#b)]",
                "g(la:LogicalFunction ../f.capellafragment#f1)");
        }

        [Test]
        public void Verify_that_references_between_the_files_of_a_root_without_a_document_have_a_path()
        {
            var result = this.ReadModel();
            var root = new LogicalFunction { Id = "new", AbstractType = Find(result, "f1") };

            root.OwnedFunctions.Add(Find(result, "f"));
            root.OwnedFunctions.Add(Find(result, "a"));
            this.Write(root, "other.capella");

            Assert.Multiple(() =>
            {
                Assert.That(this.Content("other.capella"), Is.EqualTo("new(la:LogicalFunction fragments/f.capellafragment#f1)[@fragments/f.capellafragment#f a(#a1)[a1(la:LogicalFunction m.capella#b)]]"));
                Assert.That(this.Content(FragmentF), Is.EqualTo("f[f1(la:LogicalFunction ../other.capella#a1)]"));
            });
        }

        [Test]
        public void Verify_that_a_list_of_references_gets_the_paths_of_its_elements()
        {
            this.Save(
                Main,
                $"<la:LogicalFunction {Namespaces} id=\"root\" appliedPropertyValues=\"#v1 #v2 #missing\"><ownedPropertyValues xsi:type=\"capellacore:StringPropertyValue\" id=\"v1\"/><ownedPropertyValues xsi:type=\"capellacore:StringPropertyValue\" id=\"v2\"/><ownedFunctions xsi:type=\"la:LogicalFunction\" href=\"{FragmentF}#f\"/></la:LogicalFunction>");
            this.Save(FragmentF, $"<la:LogicalFunction {Namespaces} id=\"f\" appliedPropertyValues=\"capellacore:StringPropertyValue ../m.capella#v1 capellacore:StringPropertyValue ../m.capella#v2\"/>");
            var result = this.Read(Main);

            var f = Find(result, "f");
            f.OwnedPropertyValues.Add((IAbstractPropertyValue)result.Elements["v2"]);
            this.Write(result.Root);

            Assert.Multiple(() =>
            {
                Assert.That(this.Attribute(Main, "root", "appliedPropertyValues"), Is.EqualTo("#v1 capellacore:StringPropertyValue fragments/f.capellafragment#v2 #missing"));
                Assert.That(this.Attribute(FragmentF, "f", "appliedPropertyValues"), Is.EqualTo("capellacore:StringPropertyValue ../m.capella#v1 #v2"));
            });
        }

        [TestCase("#gone", "../m.capella#gone")]
        [TestCase("la:LogicalFunction other.capella#x", "la:LogicalFunction ../other.capella#x")]
        [TestCase("la:LogicalFunction fragments/gone.capellafragment#x", "la:LogicalFunction gone.capellafragment#x")]
        [TestCase("la:LogicalFunction fragments/f.capellafragment#gone", "#gone")]
        [TestCase("la:LogicalFunction platform:/resource/Library/l.capella#x", "la:LogicalFunction platform:/resource/Library/l.capella#x")]
        [TestCase("la:LogicalFunction with%20space.capella#x", "la:LogicalFunction ../with%20space.capella#x")]
        public void Verify_that_a_reference_that_did_not_resolve_leads_to_the_same_document_after_a_move(string read, string expected)
        {
            this.Save(Main, $"<la:LogicalFunction {Namespaces} id=\"root\"><ownedFunctions xsi:type=\"la:LogicalFunction\" id=\"a\" abstractType=\"{read}\"/><ownedFunctions xsi:type=\"la:LogicalFunction\" href=\"{FragmentF}#f\"/></la:LogicalFunction>");
            this.Save(FragmentF, $"<la:LogicalFunction {Namespaces} id=\"f\"/>");
            var result = this.Read(Main);

            Find(result, "f").OwnedFunctions.Add(Find(result, "a"));
            this.Write(result.Root);

            Assert.That(this.Attribute(FragmentF, "a", "abstractType"), Is.EqualTo(expected));
        }

        [Test]
        public void Verify_that_a_missing_fragment_inside_a_moved_element_is_referred_to_from_its_new_file()
        {
            this.Save(
                Main,
                $"<la:LogicalFunction {Namespaces} id=\"root\"><ownedFunctions xsi:type=\"la:LogicalFunction\" id=\"a\"><ownedFunctions xsi:type=\"la:LogicalFunction\" href=\"fragments/gone.capellafragment#x\"/><ownedFunctions xsi:type=\"la:LogicalFunction\" id=\"a1\"/></ownedFunctions><ownedFunctions xsi:type=\"la:LogicalFunction\" href=\"{FragmentF}#f\"/></la:LogicalFunction>");
            this.Save(FragmentF, $"<la:LogicalFunction {Namespaces} id=\"f\"/>");
            var result = this.Read(Main);

            Find(result, "f").OwnedFunctions.Add(Find(result, "a"));
            this.Write(result.Root);

            Assert.That(this.Content(FragmentF), Is.EqualTo("f[a[@gone.capellafragment#x a1]]"));
        }

        [Test]
        public void Verify_that_a_reference_filled_in_by_code_is_written_once_when_its_owner_is_moved()
        {
            this.Save(
                Main,
                $"<la:LogicalFunction {Namespaces} id=\"root\"><ownedFunctions xsi:type=\"la:LogicalFunction\" id=\"a\" appliedPropertyValues=\"capellacore:StringPropertyValue other.capella#v\"/><ownedFunctions xsi:type=\"la:LogicalFunction\" href=\"{FragmentF}#f\"/></la:LogicalFunction>");
            this.Save(FragmentF, $"<la:LogicalFunction {Namespaces} id=\"f\"/>");
            var result = this.Read(Main);
            var a = Find(result, "a");

            a.AppliedPropertyValues.Add(new StringPropertyValue { Id = "v", SourceDocument = "other.capella" });
            Find(result, "f").OwnedFunctions.Add(a);
            this.Write(result.Root);

            Assert.That(this.Attribute(FragmentF, "a", "appliedPropertyValues"), Is.EqualTo("capellacore:StringPropertyValue ../other.capella#v"));
        }

        [Test]
        public void Verify_that_a_view_moved_to_another_diagram_file_is_written_there()
        {
            const string Descriptor = "<ownedRepresentationDescriptors xmi:type=\"viewpoint:DRepresentationDescriptor\" xmi:id=\"d\"><target xmi:type=\"la:LogicalFunction\" href=\"m.capella#a\"/></ownedRepresentationDescriptors>";

            this.Save(
                "m.aird",
                $"<xmi:XMI {Namespaces}><viewpoint:DAnalysis xmi:id=\"main\" selectedViews=\"#v\"><referencedAnalysis xmi:type=\"viewpoint:DAnalysis\" href=\"fragments/f.airdfragment#fragment\"/><ownedViews xmi:type=\"viewpoint:DView\" xmi:id=\"v\">{Descriptor}</ownedViews></viewpoint:DAnalysis></xmi:XMI>");
            this.Save("fragments/f.airdfragment", $"<xmi:XMI {Namespaces}><viewpoint:DAnalysis xmi:id=\"fragment\"/></xmi:XMI>");
            var result = this.Read("m.aird");
            var fragment = (IDAnalysis)result.Elements["fragment"];

            fragment.OwnedViews.Add((IDView)result.Elements["v"]);
            XmiWriterBuilder.Create().Build().Write(new[] { result.Root, fragment }, Path.Combine(this.directory, "m.aird"));

            var again = this.Read("m.aird");

            Assert.Multiple(() =>
            {
                Assert.That(this.Load("m.aird").Descendants("selectedViews").Single().Attribute("href")!.Value, Is.EqualTo("fragments/f.airdfragment#v"));
                Assert.That(this.Load("m.aird").Descendants("ownedViews"), Is.Empty);
                Assert.That(this.Load("fragments/f.airdfragment").Root!.Elements().Count(), Is.EqualTo(1), "the number of roots");
                Assert.That(this.Load("fragments/f.airdfragment").Descendants("target").Single().Attribute("href")!.Value, Is.EqualTo("../m.capella#a"));
                Assert.That(((IDAnalysis)again.Root).SelectedViews.Single(), Is.SameAs(((IDAnalysis)again.Elements["fragment"]).OwnedViews.Single()));
            });
        }

        [Test]
        public void Verify_that_a_diagram_refers_to_the_new_file_of_a_moved_element()
        {
            this.SaveModel();
            this.Save(
                "m.aird",
                $"<viewpoint:DAnalysis {Namespaces} xmi:id=\"main\"><models xmi:type=\"la:LogicalFunction\" href=\"m.capella#root\"/><ownedViews xmi:type=\"viewpoint:DView\" xmi:id=\"v\"><ownedRepresentationDescriptors xmi:type=\"viewpoint:DRepresentationDescriptor\" xmi:id=\"d\"><target xmi:type=\"la:LogicalFunction\" href=\"m.capella#a\"/></ownedRepresentationDescriptors></ownedViews></viewpoint:DAnalysis>");
            using var scope = XmiReaderBuilder.Create();
            var result = scope.BuildAirdModelLoader().Load(Path.Combine(this.directory, "m.aird"));

            Find(result, "f").OwnedFunctions.Add(Find(result, "a"));
            XmiWriterBuilder.Create().Build().Write(result.Root, Path.Combine(this.directory, "m.aird"));

            Assert.That(this.Load("m.aird").Descendants("target").Single().Attribute("href")!.Value, Is.EqualTo("fragments/f.capellafragment#a"));
        }

        [Test]
        public void Verify_that_references_follow_an_element_that_is_moved_to_a_library_and_back()
        {
            const string Literal = "<ownedLiterals xsi:type=\"capellacore:EnumerationPropertyLiteral\" id=\"";

            this.Save("library/.project", "<projectDescription><name>The Library</name></projectDescription>");
            this.Save("library/l.capella", $"<capellamodeller:Project {Namespaces} id=\"library\"><ownedEnumerationPropertyTypes xsi:type=\"capellacore:EnumerationPropertyType\" id=\"lt\">{Literal}x\"/></ownedEnumerationPropertyTypes></capellamodeller:Project>");
            this.Save("client/.project", "<projectDescription><name>Client</name></projectDescription>");
            this.Save("client/c.capella", $"<capellamodeller:Project {Namespaces} id=\"client\"><ownedEnumerationPropertyTypes xsi:type=\"capellacore:EnumerationPropertyType\" id=\"ct\">{Literal}y\"/></ownedEnumerationPropertyTypes><status xsi:type=\"capellacore:EnumerationPropertyLiteral\" href=\"platform:/resource/The%20Library/l.capella#x\"/></capellamodeller:Project>");
            var result = this.Read("client/c.capella");
            var clientType = (IEnumerationPropertyType)result.Elements["ct"];
            var libraryType = (IEnumerationPropertyType)result.Elements.Values.Single(element => element.Id == "lt");
            var x = libraryType.OwnedLiterals.Single();
            var y = clientType.OwnedLiterals.Single();

            clientType.OwnedLiterals.Add(x);
            var toClient = this.WriteStatus(result.Root);

            libraryType.OwnedLiterals.Add(y);
            ((IProject)result.Root).Status = y;
            var toLibrary = this.WriteStatus(result.Root);

            Assert.That((toClient, toLibrary), Is.EqualTo(("#x", "platform:/resource/The%20Library/l.capella#y")));
        }

        // The writer uses the prefixes of Capella, such as org.polarsys.capella.core.data.la.
        private static string Shorten(string reference)
        {
            return reference.Replace("org.polarsys.capella.core.data.", string.Empty, StringComparison.Ordinal);
        }

        private static string Text(XElement element)
        {
            XNamespace xmi = "http://www.omg.org/XMI";

            if (element.Attribute("href") is { } href)
            {
                return "@" + href.Value;
            }

            var id = element.Attribute("id") ?? element.Attribute(xmi + "id");
            var reference = element.Attribute("abstractType") is { } type ? "(" + Shorten(type.Value) + ")" : string.Empty;
            var children = element.HasElements ? "[" + string.Join(" ", element.Elements().Select(Text)) + "]" : string.Empty;

            return id?.Value + reference + children;
        }

        private static string Tree(IAurigaElement element)
        {
            var type = (element as ILogicalFunction)?.AbstractType?.Id;

            return $"{element.Id}({type})[{string.Join(" ", element.QueryContainedElements().Select(Tree))}]";
        }

        private void SaveModel()
        {
            const string Function = "<ownedFunctions xsi:type=\"la:LogicalFunction\" ";

            this.Save(
                Main,
                $"<la:LogicalFunction {Namespaces} id=\"root\">{Function}id=\"a\" abstractType=\"#a1\">{Function}id=\"a1\" abstractType=\"#b\"/></ownedFunctions>{Function}id=\"b\" abstractType=\"#a1\"/>{Function}href=\"{FragmentF}#f\"/>{Function}href=\"{FragmentG}#g\"/></la:LogicalFunction>");
            this.Save(FragmentF, $"<la:LogicalFunction {Namespaces} id=\"f\">{Function}id=\"f1\" abstractType=\"la:LogicalFunction ../m.capella#a1\"/></la:LogicalFunction>");
            this.Save(FragmentG, $"<la:LogicalFunction {Namespaces} id=\"g\" abstractType=\"la:LogicalFunction ../f.capellafragment#f1\"/>");
        }

        private XmiReaderResult ReadModel()
        {
            this.SaveModel();

            return this.Read(Main);
        }

        private XmiReaderResult Read(string name)
        {
            using var scope = XmiReaderBuilder.Create();

            return scope.Build().Read(Path.Combine(this.directory, name));
        }

        private static ILogicalFunction Find(XmiReaderResult result, string id)
        {
            return result.Elements.Values.OfType<ILogicalFunction>().Single(element => element.Id == id);
        }

        /// <summary>
        /// Writes the model, and checks the content of its files and that it is the same after reading it again.
        /// </summary>
        private void VerifyFiles(XmiReaderResult result, string main, string f, string g)
        {
            var tree = Tree(result.Root);
            this.Write(result.Root);
            var again = this.Read(Main);

            Assert.Multiple(() =>
            {
                Assert.That(this.Content(Main), Is.EqualTo(main));
                Assert.That(this.Content(FragmentF), Is.EqualTo(f));
                Assert.That(this.Content(FragmentG), Is.EqualTo(g));
                Assert.That(again.UnresolvedReferences, Is.Empty);
                Assert.That(Tree(again.Root), Is.EqualTo(tree));
            });
        }

        private void Write(IAurigaElement root, string name = Main)
        {
            XmiWriterBuilder.Create().Build().Write(root, Path.Combine(this.directory, name));
        }

        private string WriteStatus(IAurigaElement root)
        {
            this.Write(root, "client/c.capella");

            return this.Load("client/c.capella").Root!.Attribute("status")!.Value.Split(' ')[^1];
        }

        private string Files()
        {
            return string.Join("\n", new[] { Main, FragmentF, FragmentG }.Select(this.Content));
        }

        private string Content(string name)
        {
            return Text(this.Load(name).Root!);
        }

        private string Attribute(string name, string id, string attribute)
        {
            return Shorten(this.Load(name).Descendants().Single(element => (string?)element.Attribute("id") == id).Attribute(attribute)!.Value);
        }

        private XDocument Load(string name)
        {
            return XDocument.Load(Path.Combine(this.directory, name));
        }

        private void Save(string name, string xml)
        {
            var path = Path.Combine(this.directory, name);
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            File.WriteAllText(path, xml);
        }
    }
}
