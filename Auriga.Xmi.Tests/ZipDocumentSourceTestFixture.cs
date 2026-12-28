// ------------------------------------------------------------------------------------------------
// <copyright file="ZipDocumentSourceTestFixture.cs" company="Starion Group S.A.">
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
    using System.IO.Compression;
    using System.Linq;
    using System.Text;

    using Auriga.Xmi.Core.Readers;
    using Auriga.Xmi.Sources;

    using NUnit.Framework;

    /// <summary>
    /// Checks that a project read from a zip archive gives the same model as the same project read
    /// from disk, and that an unsafe archive is rejected.
    /// </summary>
    [TestFixture]
    public class ZipDocumentSourceTestFixture
    {
        private static readonly string[] RootDirectories = { "/a", "/empty" };

        private static readonly string[] NestedDirectories = { "/a/b" };

        private static readonly string[] TopFiles = { "/a/d.capella" };

        private static readonly string[] NestedFiles = { "/a/b/c.capella" };

        [Test]
        public void Verify_that_a_fragmented_capella_model_reads_the_same_from_a_zip_as_from_disk()
        {
            var directory = TestDataPath("fragmented-sysmodel");
            var fromDisk = XmiReaderBuilder.Create().BuildCapellaModelLoader().Load(Path.Combine(directory, "sysmodel.capella"));

            using var archive = ZipTestArchives.ZipDirectory(directory, "sysmodel");
            var source = new ZipDocumentSource(archive);
            var fromZip = XmiReaderBuilder.Create().BuildCapellaModelLoader().Load(source, "/sysmodel/sysmodel.capella");

            Assert.That(fromDisk.Elements.Values.Select(element => element.SourceDocument).Distinct().Count(), Is.GreaterThan(1), "the model should span fragments");
            AssertSameModel(fromZip, fromDisk);
        }

        [Test]
        public void Verify_that_the_capella_loader_finds_the_model_file_in_a_zip_directory()
        {
            var directory = TestDataPath("fragmented-sysmodel");
            var fromDisk = XmiReaderBuilder.Create().BuildCapellaModelLoader().Load(directory);

            using var archive = ZipTestArchives.ZipDirectory(directory, "sysmodel");
            var fromZip = XmiReaderBuilder.Create().BuildCapellaModelLoader().Load(new ZipDocumentSource(archive), "sysmodel");

            AssertSameModel(fromZip, fromDisk);
        }

        [Test]
        public void Verify_that_an_aird_with_fragments_reads_the_same_from_a_zip_as_from_disk()
        {
            var directory = TestDataPath("fragmented-sysmodel");
            var fromDisk = XmiReaderBuilder.Create().BuildAirdModelLoader().Load(directory);

            using var archive = ZipTestArchives.ZipDirectory(directory, "sysmodel");
            var fromZip = XmiReaderBuilder.Create().BuildAirdModelLoader().Load(new ZipDocumentSource(archive), "/sysmodel");

            Assert.That(fromDisk.DocumentPath, Is.EqualTo(Path.GetFullPath(Path.Combine(directory, "sysmodel.aird"))), "the file that was found in the folder");
            Assert.That(fromZip.DocumentPath, Is.EqualTo("/sysmodel/sysmodel.aird"));
            Assert.That(fromDisk.Elements.Values.Select(element => element.SourceDocument).Any(document => document!.EndsWith(".capella", StringComparison.Ordinal)), Is.True, "the semantic model should be co-loaded");
            AssertSameModel(fromZip, fromDisk);
        }

        [Test]
        public void Verify_that_a_project_with_a_library_reads_the_same_from_a_zip_as_from_disk()
        {
            var workspace = TestDataPath("library-workspace");
            var fromDisk = XmiReaderBuilder.Create().BuildCapellaModelLoader().Load(Path.Combine(workspace, "library-client"));

            using var archive = ZipTestArchives.ZipDirectory(workspace, string.Empty);
            var fromZip = XmiReaderBuilder.Create().BuildCapellaModelLoader().Load(new ZipDocumentSource(archive), "/library-client");

            Assert.That(fromZip.Elements.Values.Select(element => element.SourceDocument), Has.Some.EqualTo("../capella-library/library.capella"), "the library should be loaded from the archive");
            AssertSameModel(fromZip, fromDisk);
        }

        [Test]
        public void Verify_that_a_loader_reused_for_a_second_archive_resolves_its_libraries_in_that_archive()
        {
            var loader = XmiReaderBuilder.Create().BuildCapellaModelLoader();

            using var first = LibraryWorkspaceArchive("lib-a");
            using var second = LibraryWorkspaceArchive("lib-b");

            var fromFirst = loader.Load(new ZipDocumentSource(first), "/library-client");
            var fromSecond = loader.Load(new ZipDocumentSource(second), "/library-client");

            Assert.Multiple(() =>
            {
                Assert.That(fromFirst.Elements.Values.Select(element => element.SourceDocument), Has.Some.EqualTo("../lib-a/library.capella"));
                Assert.That(fromSecond.Elements.Values.Select(element => element.SourceDocument), Has.Some.EqualTo("../lib-b/library.capella"));
                Assert.That(fromSecond.Elements.Values.Select(element => element.SourceDocument), Has.None.EqualTo("../lib-a/library.capella"));
                Assert.That(fromSecond.UnresolvedReferences, Is.Empty);
            });
        }

        [Test]
        public void Verify_that_a_reference_that_climbs_out_of_the_archive_reads_nothing_outside_the_model_folder()
        {
            var fragment = File.ReadAllText(Path.Combine(TestDataPath("library-workspace"), "capella-library", "library.capella"));

            // A fragment in the model's folder is followed; a reference that climbs above the archive's root
            // does not reach the decoy at the root, where clamping the climb at the root would lead.
            using var inside = ZipTestArchives.CreateArchive(("p/m.capella", Client("frag/literals.capellafragment")), ("p/frag/literals.capellafragment", fragment));
            using var outside = ZipTestArchives.CreateArchive(("p/m.capella", Client("../../frag/literals.capellafragment")), ("frag/literals.capellafragment", fragment));

            var fromInside = XmiReaderBuilder.Create().BuildCapellaModelLoader().Load(new ZipDocumentSource(inside), "/p/m.capella");
            var fromOutside = XmiReaderBuilder.Create().BuildCapellaModelLoader().Load(new ZipDocumentSource(outside), "/p/m.capella");

            Assert.Multiple(() =>
            {
                Assert.That(fromInside.Elements.Values.Select(element => element.SourceDocument), Has.Some.EqualTo("frag/literals.capellafragment"));
                Assert.That(fromInside.UnresolvedReferences, Is.Empty);
                Assert.That(fromOutside.Elements.Values.Select(element => element.SourceDocument), Has.None.Contains("literals.capellafragment"));
                Assert.That(fromOutside.UnresolvedReferences.Select(reference => reference.ToString()), Has.Some.Contains("lib-literal-approved"));
            });
        }

        [Test]
        public void Verify_that_a_project_with_a_library_reads_the_same_from_a_zip_stream_as_from_disk()
        {
            var workspace = TestDataPath("library-workspace");
            var fromDisk = XmiReaderBuilder.Create().BuildCapellaModelLoader().Load(Path.Combine(workspace, "library-client"));

            // The archive is read from the stream as it is, and the main model is found from its root.
            using Stream upload = new MemoryStream(ZipTestArchives.ZipDirectoryBytes(workspace, string.Empty));
            using var archive = new ZipArchive(upload, ZipArchiveMode.Read);
            var fromZip = XmiReaderBuilder.Create().BuildCapellaModelLoader().Load(new ZipDocumentSource(archive), "/");

            Assert.That(fromZip.Elements.Values.Select(element => element.SourceDocument), Has.Some.EqualTo("../capella-library/library.capella"), "the library should be loaded from the archive");
            AssertSameModel(fromZip, fromDisk);
        }

        [Test]
        public void Verify_that_an_aird_with_fragments_reads_the_same_from_a_zip_stream_as_from_disk()
        {
            var directory = TestDataPath("fragmented-sysmodel");
            var fromDisk = XmiReaderBuilder.Create().BuildAirdModelLoader().Load(directory);

            using Stream upload = new MemoryStream(ZipTestArchives.ZipDirectoryBytes(directory, "sysmodel"));
            using var archive = new ZipArchive(upload, ZipArchiveMode.Read);
            var fromZip = XmiReaderBuilder.Create().BuildAirdModelLoader().Load(new ZipDocumentSource(archive), "/");

            Assert.That(fromDisk.Elements.Values.Select(element => element.SourceDocument).Distinct().Count(), Is.GreaterThan(2), "the model should span fragments and the co-loaded semantic model");
            AssertSameModel(fromZip, fromDisk);
        }

        [Test]
        public void Verify_that_a_zip_stream_over_the_size_limit_is_rejected()
        {
            var bytes = ZipTestArchives.CreateArchiveBytes(("p/a.capella", new string('a', 600)), ("p/b.capella", new string('b', 600)));

            using Stream upload = new MemoryStream(bytes);
            using var archive = new ZipArchive(upload, ZipArchiveMode.Read);

            Assert.That(() => new ZipDocumentSource(archive, 1000), Throws.TypeOf<InvalidDataException>().With.Message.Contains("1000 bytes"));
        }

        [Test]
        public void Verify_that_a_capella_project_loads_from_a_zip()
        {
            var directory = TestDataPath("fragmented-sysmodel");
            var fromDisk = CapellaProject.Load(directory);

            using var archive = ZipTestArchives.ZipDirectory(directory, "sysmodel");
            var fromZip = CapellaProject.Load(new ZipDocumentSource(archive), "/sysmodel");

            Assert.That(fromZip.SystemEngineering?.Id, Is.Not.Null.And.EqualTo(fromDisk.SystemEngineering?.Id));
        }

        [TestCase("../x.capella")]
        [TestCase("project/../../x.capella")]
        [TestCase("..\\x.capella")]
        public void Verify_that_an_entry_outside_the_archive_is_rejected(string entryName)
        {
            using var archive = ZipTestArchives.CreateArchive((entryName, "<x/>"));

            var exception = Assert.Throws<InvalidDataException>(() => _ = new ZipDocumentSource(archive));

            Assert.That(exception!.Message, Does.Contain("resolves outside the archive"));
        }

        [TestCase("/etc/x.capella")]
        [TestCase("C:/x.capella")]
        [TestCase("\\x.capella")]
        public void Verify_that_an_entry_with_an_absolute_path_is_rejected(string entryName)
        {
            using var archive = ZipTestArchives.CreateArchive((entryName, "<x/>"));

            var exception = Assert.Throws<InvalidDataException>(() => _ = new ZipDocumentSource(archive));

            Assert.That(exception!.Message, Does.Contain("absolute path"));
        }

        [Test]
        public void Verify_that_two_entries_at_the_same_path_are_rejected()
        {
            using var archive = ZipTestArchives.CreateArchive(("p/x.capella", "<a/>"), ("p/./x.capella", "<b/>"));

            Assert.That(() => new ZipDocumentSource(archive), Throws.TypeOf<InvalidDataException>().With.Message.Contains("more than one entry"));
        }

        [Test]
        public void Verify_that_an_archive_over_the_size_limit_is_rejected()
        {
            using var archive = ZipTestArchives.CreateArchive(("p/a.capella", new string('a', 600)), ("p/b.capella", new string('b', 600)));

            Assert.Multiple(() =>
            {
                Assert.That(() => new ZipDocumentSource(archive, 1000), Throws.TypeOf<InvalidDataException>().With.Message.Contains("1000 bytes"));
                Assert.That(() => new ZipDocumentSource(archive, 1200), Throws.Nothing);
            });
        }

        [Test]
        public void Verify_that_an_entry_never_yields_more_than_its_declared_size()
        {
            // This pins what a caller sees: on .NET 10 the runtime's zip reader already stops at the
            // declared size, so the source's own check is tested on its stream directly below.
            var content = new string('a', 4096);
            var bytes = ZipTestArchives.CreateArchiveBytes(("p/a.capella", content));
            DeclareUncompressedSize(bytes, 16);

            using var archive = new ZipArchive(new MemoryStream(bytes), ZipArchiveMode.Read);
            var source = new ZipDocumentSource(archive);

            using var stream = source.OpenRead("/p/a.capella");
            var buffer = new byte[8192];
            long total = 0;

            // The runtime's zip reader may stop at the declared size itself; otherwise the source fails.
            try
            {
                int read;
                while ((read = stream.Read(buffer, 0, buffer.Length)) > 0)
                {
                    total += read;
                }
            }
            catch (InvalidDataException)
            {
                Assert.Pass("the source refused the oversized entry");
            }

            Assert.That(total, Is.LessThanOrEqualTo(16));
        }

        [Test]
        public void Verify_that_the_entry_stream_fails_once_more_than_the_declared_size_is_read()
        {
            using var inner = new MemoryStream(new byte[4096]);
            using var stream = new ZipDocumentSource.EntryStream(inner, "/p/a.capella", 16);
            var buffer = new byte[8192];

            Assert.That(
                () =>
                {
                    while (stream.Read(buffer, 0, buffer.Length) > 0)
                    {
                    }
                },
                Throws.TypeOf<InvalidDataException>().With.Message.Contains("/p/a.capella").And.Message.Contains("16 bytes"));
        }

        [Test]
        public void Verify_that_the_entry_stream_checks_the_size_of_asynchronous_reads()
        {
            var buffer = new byte[8192];

            Assert.Multiple(() =>
            {
                Assert.That(async () => await Create().ReadAsync(buffer.AsMemory()), Throws.TypeOf<InvalidDataException>().With.Message.Contains("16 bytes"));
                Assert.That(() => Create().ReadAsync(buffer, 0, buffer.Length), Throws.TypeOf<InvalidDataException>().With.Message.Contains("16 bytes"));
                Assert.That(async () => await Create().ReadAsync(buffer.AsMemory(0, 16)), Is.EqualTo(16));
            });

            static ZipDocumentSource.EntryStream Create() => new ZipDocumentSource.EntryStream(new MemoryStream(new byte[4096]), "/p/a.capella", 16);
        }

        [Test]
        public void Verify_that_the_entry_stream_reads_an_entry_of_exactly_its_declared_size()
        {
            using var inner = new MemoryStream(new byte[16]);
            using var stream = new ZipDocumentSource.EntryStream(inner, "/p/a.capella", 16);
            var buffer = new byte[8192];
            long total = 0;
            int read;

            while ((read = stream.Read(buffer, 0, buffer.Length)) > 0)
            {
                total += read;
            }

            Assert.That(total, Is.EqualTo(16));
        }

        [Test]
        public void Verify_that_the_source_checks_its_arguments()
        {
            using var archive = ZipTestArchives.CreateArchive(("p/a.capella", "<a/>"));
            using var writable = new ZipArchive(new MemoryStream(), ZipArchiveMode.Create);

            Assert.Multiple(() =>
            {
                Assert.That(() => new ZipDocumentSource(null!), Throws.ArgumentNullException);
                Assert.That(() => new ZipDocumentSource(archive, 0), Throws.TypeOf<ArgumentOutOfRangeException>());
                Assert.That(() => new ZipDocumentSource(writable), Throws.ArgumentException);
            });
        }

        [Test]
        public void Verify_that_a_missing_main_document_is_reported()
        {
            using var archive = ZipTestArchives.CreateArchive(("p/a.capella", "<a/>"));
            var source = new ZipDocumentSource(archive);

            Assert.Multiple(() =>
            {
                Assert.That(() => XmiReaderBuilder.Create().BuildCapellaModelLoader().Load(source, "/p/missing.capella"), Throws.TypeOf<FileNotFoundException>());
                Assert.That(() => XmiReaderBuilder.Create().Build().Read(source, "/p/missing.capella"), Throws.TypeOf<FileNotFoundException>());
                Assert.That(() => source.OpenRead("/p/missing.capella"), Throws.TypeOf<FileNotFoundException>());
            });
        }

        [Test]
        public void Verify_that_the_source_lists_files_and_directories_including_implied_ones()
        {
            using var archive = ZipTestArchives.CreateArchive(("a/b/c.capella", "<c/>"), ("a/d.capella", "<d/>"), ("empty/", string.Empty));
            var source = new ZipDocumentSource(archive);

            Assert.Multiple(() =>
            {
                Assert.That(source.EnumerateDirectories("/"), Is.EqualTo(RootDirectories));
                Assert.That(source.EnumerateDirectories("/a"), Is.EqualTo(NestedDirectories));
                Assert.That(source.EnumerateFiles("/a"), Is.EqualTo(TopFiles));
                Assert.That(source.EnumerateFiles("a/b/"), Is.EqualTo(NestedFiles));
                Assert.That(source.DirectoryExists("/a/b"), Is.True);
                Assert.That(source.DirectoryExists("/empty"), Is.True);
                Assert.That(source.DirectoryExists("/a/b/c.capella"), Is.False);
                Assert.That(source.FileExists("a\\b\\c.capella"), Is.True);
                Assert.That(source.FileExists("/a/b"), Is.False);
            });
        }

        [Test]
        public void Verify_that_the_source_resolves_paths_within_the_archive()
        {
            using var archive = ZipTestArchives.CreateArchive(("a/b.capella", "<b/>"));
            var source = new ZipDocumentSource(archive);

            Assert.Multiple(() =>
            {
                Assert.That(source.GetFullPath("a/./x/../b.capella"), Is.EqualTo("/a/b.capella"));
                Assert.That(source.GetFullPath("/../a"), Is.EqualTo("/../a"));
                Assert.That(source.FileExists("/a/../../a/b.capella"), Is.False, "a path that climbs above the root names no document");
                Assert.That(source.GetDirectoryName("/a/b.capella"), Is.EqualTo("/a"));
                Assert.That(source.GetDirectoryName("/a"), Is.EqualTo("/"));
                Assert.That(source.GetDirectoryName("/"), Is.Null);
                Assert.That(source.Combine("/a", "b.capella"), Is.EqualTo("/a/b.capella"));
                Assert.That(source.Combine("/", "a"), Is.EqualTo("/a"));
                Assert.That(source.Combine("/a", "/c"), Is.EqualTo("/c"));
                Assert.That(source.GetRelativePath("/a", "/a/f/x.capella"), Is.EqualTo("f/x.capella"));
                Assert.That(source.GetRelativePath("/a/b", "/c/x.capella"), Is.EqualTo("../../c/x.capella"));
                Assert.That(source.GetRelativePath("/a", "/a"), Is.EqualTo("."));
            });
        }

        [TestCase("/p/x.svg", true)]
        [TestCase("/p/a/../x.svg", true)]
        [TestCase("/p/..x.svg", true)]
        [TestCase("/p", false)]
        [TestCase("/", false)]
        [TestCase("/p2/x.svg", false)]
        [TestCase("/p/../x.svg", false)]
        [TestCase("/p/../../x.svg", false)]
        public void Verify_that_a_source_tells_whether_a_path_is_inside_a_directory(string path, bool expected)
        {
            using var archive = ZipTestArchives.CreateArchive(("p/m.capella", "x"));
            var root = Path.Combine(Path.GetTempPath(), "auriga");

            Assert.Multiple(() =>
            {
                Assert.That(((IDocumentSource)new ZipDocumentSource(archive)).Contains("/p", path), Is.EqualTo(expected));
                Assert.That(((IDocumentSource)FileSystemDocumentSource.Instance).Contains(root + "/p", root + path), Is.EqualTo(expected), "on disk");
            });
        }

        [Test]
        public void Verify_that_a_document_stream_is_read_only_and_forward_only()
        {
            using var archive = ZipTestArchives.CreateArchive(("a.capella", "<abc/>"));
            var source = new ZipDocumentSource(archive);

            using var stream = source.OpenRead("a.capella");
            using var reader = new StreamReader(stream);

            Assert.Multiple(() =>
            {
                Assert.That(reader.ReadToEnd(), Is.EqualTo("<abc/>"));
                Assert.That(stream.CanRead, Is.True);
                Assert.That(stream.CanSeek, Is.False);
                Assert.That(stream.CanWrite, Is.False);
                Assert.That(() => stream.Length, Throws.TypeOf<NotSupportedException>());
                Assert.That(() => stream.Position, Throws.TypeOf<NotSupportedException>());
                Assert.That(() => stream.Position = 0, Throws.TypeOf<NotSupportedException>());
                Assert.That(() => stream.Seek(0, SeekOrigin.Begin), Throws.TypeOf<NotSupportedException>());
                Assert.That(() => stream.SetLength(0), Throws.TypeOf<NotSupportedException>());
                Assert.That(() => stream.Write(new byte[1], 0, 1), Throws.TypeOf<NotSupportedException>());
                Assert.That(stream.Flush, Throws.Nothing);
            });
        }

        private static string TestDataPath(string name)
        {
            return Path.Combine(TestContext.CurrentContext.TestDirectory, "TestData", name);
        }

        /// <summary>
        /// Zips the library workspace with its library project in the named folder; the client finds it
        /// by the name its <c>.project</c> declares, whatever the folder.
        /// </summary>
        private static ZipArchive LibraryWorkspaceArchive(string libraryFolder)
        {
            var workspace = TestDataPath("library-workspace");

            return ZipTestArchives.CreateArchive(
                ("library-client/.project", File.ReadAllText(Path.Combine(workspace, "library-client", ".project"))),
                ("library-client/client.capella", File.ReadAllText(Path.Combine(workspace, "library-client", "client.capella"))),
                (libraryFolder + "/.project", File.ReadAllText(Path.Combine(workspace, "capella-library", ".project"))),
                (libraryFolder + "/library.capella", File.ReadAllText(Path.Combine(workspace, "capella-library", "library.capella"))));
        }

        /// <summary>
        /// A project whose status is the literal <c>lib-literal-approved</c> in the document at the given
        /// relative path.
        /// </summary>
        private static string Client(string documentPath)
        {
            return "<?xml version=\"1.0\" encoding=\"UTF-8\"?>\n"
                + "<org.polarsys.capella.core.data.capellamodeller:Project xmi:version=\"2.0\" xmlns:xmi=\"http://www.omg.org/XMI\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\""
                + " xmlns:org.polarsys.capella.core.data.capellacore=\"http://www.polarsys.org/capella/core/core/6.0.0\""
                + " xmlns:org.polarsys.capella.core.data.capellamodeller=\"http://www.polarsys.org/capella/core/modeller/6.0.0\" id=\"client\" name=\"client\">"
                + $"<status xsi:type=\"org.polarsys.capella.core.data.capellacore:EnumerationPropertyLiteral\" href=\"{documentPath}#lib-literal-approved\"/>"
                + "</org.polarsys.capella.core.data.capellamodeller:Project>";
        }

        private static void AssertSameModel(XmiReaderResult actual, XmiReaderResult expected)
        {
            Assert.Multiple(() =>
            {
                Assert.That(actual.Root.Id, Is.EqualTo(expected.Root.Id));
                Assert.That(Describe(actual.Elements), Is.EqualTo(Describe(expected.Elements)));
                Assert.That(actual.UnresolvedReferences.Select(reference => reference.ToString()).OrderBy(text => text, StringComparer.Ordinal),
                    Is.EqualTo(expected.UnresolvedReferences.Select(reference => reference.ToString()).OrderBy(text => text, StringComparer.Ordinal)));
            });
        }

        private static List<string> Describe(IReadOnlyDictionary<string, Auriga.Core.IAurigaElement> elements)
        {
            return elements.OrderBy(pair => pair.Key, StringComparer.Ordinal)
                .Select(pair => $"{pair.Key} {pair.Value.GetType().FullName} {pair.Value.SourceDocument}")
                .ToList();
        }

        /// <summary>
        /// Rewrites the uncompressed size recorded for every entry, in its local header and in the
        /// central directory, as an archive crafted to understate its size would.
        /// </summary>
        private static void DeclareUncompressedSize(byte[] bytes, int size)
        {
            for (var i = 0; i + 4 <= bytes.Length; i++)
            {
                var signature = BitConverter.ToUInt32(bytes, i);

                if (signature == 0x04034b50)
                {
                    BitConverter.GetBytes(size).CopyTo(bytes, i + 22);
                }
                else if (signature == 0x02014b50)
                {
                    BitConverter.GetBytes(size).CopyTo(bytes, i + 24);
                }
            }
        }
    }
}
