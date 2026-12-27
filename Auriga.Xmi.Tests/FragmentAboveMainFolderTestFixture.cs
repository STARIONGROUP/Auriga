// ------------------------------------------------------------------------------------------------
// <copyright file="FragmentAboveMainFolderTestFixture.cs" company="Starion Group S.A.">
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

    using Auriga.Xmi.Core.Readers;
    using Auriga.Xmi.Sources;

    using NUnit.Framework;

    /// <summary>
    /// Verifies that a fragment beside the folder of the main file is read from where the <c>href</c>
    /// points, and not from the same path inside that folder. The model is <c>p/m.capella</c>, which
    /// contains the root of <c>frag/x.capellafragment</c>. That fragment refers back to the main file, and
    /// contains the root of <c>p/frag/y.capellafragment</c>, which the main file does not mention.
    /// </summary>
    [TestFixture]
    public class FragmentAboveMainFolderTestFixture
    {
        private const string Main = "p/m.capella";

        private const string Target = "frag/x.capellafragment";

        private const string Decoy = "p/frag/x.capellafragment";

        private const string Inner = "p/frag/y.capellafragment";

        private const string Namespaces = "xmi:version=\"2.0\" xmlns:xmi=\"http://www.omg.org/XMI\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\""
            + " xmlns:org.polarsys.capella.core.data.capellacore=\"http://www.polarsys.org/capella/core/core/7.0.0\""
            + " xmlns:org.polarsys.capella.core.data.capellamodeller=\"http://www.polarsys.org/capella/core/modeller/7.0.0\""
            + " xmlns:org.polarsys.capella.core.data.pa=\"http://www.polarsys.org/capella/core/pa/7.0.0\"";

        private static readonly (string Name, string Content)[] Documents =
        {
            (Main, "<org.polarsys.capella.core.data.capellamodeller:Project " + Namespaces + " id=\"proj-1\" name=\"Model\">"
                + "<ownedModelRoots xsi:type=\"org.polarsys.capella.core.data.capellamodeller:SystemEngineering\" href=\"../frag/x.capellafragment#se-1\"/>"
                + "</org.polarsys.capella.core.data.capellamodeller:Project>"),
            (Target, SystemEngineering("Target")),
            (Decoy, SystemEngineering("Decoy")),
            (Inner, "<org.polarsys.capella.core.data.pa:PhysicalArchitecture " + Namespaces + " id=\"pa-1\" name=\"PA\"/>"),
        };

        private static readonly string[] DocumentNames = { "m.capella", "../frag/x.capellafragment", "frag/y.capellafragment" };

        private static readonly string[] WrittenFiles = { Main, Target, Inner };

        private string directory = null!;

        [SetUp]
        public void SetUp()
        {
            this.directory = Path.Combine(Path.GetTempPath(), "auriga-fragment-above-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(this.directory);
        }

        [TearDown]
        public void TearDown()
        {
            Directory.Delete(this.directory, recursive: true);
        }

        [TestCase(true)]
        [TestCase(false)]
        public void Verify_that_a_fragment_beside_the_main_folder_is_loaded(bool fromZip)
        {
            var result = this.Read(fromZip, Main, Target, Decoy, Inner);

            Assert.Multiple(() =>
            {
                Assert.That(result.UnresolvedReferences, Is.Empty);
                Assert.That(result.Elements.Values.Select(element => element.SourceDocument).Distinct(), Is.EquivalentTo(DocumentNames), "each document has one name");
                AssertModel(result);
            });
        }

        [TestCase(true)]
        [TestCase(false)]
        public void Verify_that_a_missing_fragment_is_not_replaced_by_one_inside_the_main_folder(bool fromZip)
        {
            var result = this.Read(fromZip, Main, Decoy, Inner);

            Assert.Multiple(() =>
            {
                Assert.That(result.Elements.Keys.Single(), Is.EqualTo("proj-1"));
                Assert.That(result.UnresolvedReferences.Single().ToString(), Does.Contain("../frag/x.capellafragment#se-1"));
            });
        }

        [Test]
        public void Verify_that_a_fragment_beside_the_main_folder_round_trips()
        {
            var original = this.Read(false, Main, Target, Decoy, Inner);

            var output = Path.Combine(this.directory, "out");
            var mainPath = Path.Combine(output, "p", "m.capella");
            XmiWriterBuilder.Create().Build().Write(original.Root, mainPath);

            var written = Directory.GetFiles(output, "*", SearchOption.AllDirectories).Select(file => Path.GetRelativePath(output, file).Replace('\\', '/'));
            var result = XmiReaderBuilder.Create().Build().Read(mainPath);

            Assert.Multiple(() =>
            {
                Assert.That(written, Is.EquivalentTo(WrittenFiles));
                Assert.That(File.ReadAllText(Path.Combine(output, "frag", "x.capellafragment")), Does.Contain("../p/m.capella#proj-1").And.Contain("../p/frag/y.capellafragment#pa-1"));
                Assert.That(result.UnresolvedReferences, Is.Empty);
                AssertModel(result);
            });
        }

        [Test]
        public void Verify_that_the_fragment_cannot_be_written_to_a_stream()
        {
            var fragment = this.Read(false, Main, Target, Inner).Elements["se-1"];

            using var stream = new MemoryStream();

            Assert.That(
                () => XmiWriterBuilder.Create().Build().WriteDocument(fragment, stream, fragment.SourceDocument!),
                Throws.InvalidOperationException.With.Message.Contains("the folder of the main file is not known"));
        }

        private static string SystemEngineering(string name)
        {
            return "<org.polarsys.capella.core.data.capellamodeller:SystemEngineering " + Namespaces + $" id=\"se-1\" name=\"{name}\">"
                + "<ownedConstraints xsi:type=\"org.polarsys.capella.core.data.capellacore:Constraint\" id=\"co-1\">"
                + "<constrainedElements xsi:type=\"org.polarsys.capella.core.data.capellamodeller:Project\" href=\"../p/m.capella#proj-1\"/>"
                + "</ownedConstraints>"
                + "<ownedArchitectures xsi:type=\"org.polarsys.capella.core.data.pa:PhysicalArchitecture\" href=\"../p/frag/y.capellafragment#pa-1\"/>"
                + "</org.polarsys.capella.core.data.capellamodeller:SystemEngineering>";
        }

        private static void AssertModel(XmiReaderResult result)
        {
            var systemEngineering = ((Auriga.Model.Capellamodeller.IProject)result.Root).OwnedModelRoots.OfType<Auriga.Model.Capellamodeller.ISystemEngineering>().Single();

            Assert.That(systemEngineering.Name, Is.EqualTo("Target"));
            Assert.That(systemEngineering.OwnedConstraints.Single().ConstrainedElements.Single(), Is.SameAs(result.Root), "the reference back to the main file");
            Assert.That(systemEngineering.OwnedArchitectures.Single().Name, Is.EqualTo("PA"));
        }

        private XmiReaderResult Read(bool fromZip, params string[] names)
        {
            var documents = Documents.Where(document => names.Contains(document.Name)).ToArray();

            if (fromZip)
            {
                using var archive = ZipTestArchives.CreateArchive(documents);
                return XmiReaderBuilder.Create().BuildCapellaModelLoader().Load(new ZipDocumentSource(archive), "/" + Main);
            }

            foreach (var (name, content) in documents)
            {
                var path = Path.Combine(this.directory, name);
                Directory.CreateDirectory(Path.GetDirectoryName(path)!);
                File.WriteAllText(path, content);
            }

            return XmiReaderBuilder.Create().Build().Read(Path.Combine(this.directory, Main));
        }
    }
}
