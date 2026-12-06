// ------------------------------------------------------------------------------------------------
// <copyright file="CapellaHeaderReaderTestFixture.cs" company="Starion Group S.A.">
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
    using System.Threading;
    using System.Threading.Tasks;
    using System.Xml;
    using System.Xml.Linq;

    using Auriga.Model.Capellamodeller;
    using Auriga.Model.Libraries;
    using Auriga.Xmi.Headers;

    using NUnit.Framework;

    /// <summary>
    /// Suite for the <see cref="CapellaHeaderReader"/>: every model under <c>TestData/</c> checked against
    /// what the full reader loads from it, the read stopping after the header, and the limits and
    /// cancellation that guard untrusted input.
    /// </summary>
    [TestFixture]
    public class CapellaHeaderReaderTestFixture
    {
        /// <summary>
        /// The most bytes a header read may take from any test model: the header sits in its first few
        /// kilobytes, and the XML reader reads ahead in blocks.
        /// </summary>
        private const int HeaderReadBudget = 64 * 1024;

        /// <summary>
        /// The namespace declarations of a 7.0.0 project, for the hand-written documents.
        /// </summary>
        private const string Namespaces =
            "xmlns:xmi=\"http://www.omg.org/XMI\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" "
            + "xmlns:libraries=\"http://www.polarsys.org/capella/common/libraries/7.0.0\" "
            + "xmlns:re=\"http://www.polarsys.org/capella/common/re/7.0.0\" "
            + "xmlns:org.polarsys.capella.core.data.capellamodeller=\"http://www.polarsys.org/capella/core/modeller/7.0.0\"";

        /// <summary>
        /// The ids of the hand-written project's library references, in document order.
        /// </summary>
        private static readonly string[] ExpectedReferenceIds = { "r1", "r2", "r3" };

        private CapellaHeaderReader reader = null!;

        [SetUp]
        public void SetUp()
        {
            this.reader = new CapellaHeaderReader();
        }

        /// <summary>
        /// Reads the header of a test model and checks it against two independent sources: the full
        /// Auriga read of the same file (root kind, identity, <c>ModelInformation</c> and its library
        /// references) and the raw XML (namespace version and version comment). It also checks that only
        /// the header was read. A document in which the full read finds no project or library must be
        /// rejected.
        /// </summary>
        /// <param name="relativePath">the model, relative to <c>TestData/</c></param>
        [TestCaseSource(nameof(Models))]
        public async Task Verify_that_the_header_of_every_test_model_matches_the_loaded_model(string relativePath)
        {
            var path = FixturePath(relativePath);
            var document = XDocument.Load(path);
            var rootNamespace = document.Root!.Name.NamespaceName;
            var loaded = LoadProject(path);

            using var file = File.OpenRead(path);
            using var counting = new CountingStream(file);

            if (loaded == null)
            {
                Assert.That(
                    async () => await this.reader.ReadAsync(counting),
                    Throws.TypeOf<InvalidDataException>(),
                    "a document whose root is not a project or library");
                return;
            }

            var header = await this.reader.ReadAsync(counting);

            var loadedInformation = loaded.OwnedExtensions.OfType<IModelInformation>().FirstOrDefault();
            var versionComment = document.Nodes().OfType<XComment>()
                .Select(comment => comment.Value.Trim())
                .FirstOrDefault(comment => comment.StartsWith("Capella_Version_", StringComparison.Ordinal));

            Assert.Multiple(() =>
            {
                Assert.That(header.Kind, Is.EqualTo(loaded is ILibrary ? CapellaRootKind.Library : CapellaRootKind.Project));
                Assert.That(header.Id, Is.EqualTo(loaded.Id));
                Assert.That(header.Name, Is.EqualTo(loaded.Name));
                Assert.That(header.Summary, Is.EqualTo(loaded.Summary));
                Assert.That(header.Description, Is.EqualTo(loaded.Description));

                Assert.That(header.MetamodelVersion, Is.EqualTo(rootNamespace.Substring(rootNamespace.LastIndexOf('/') + 1)));
                Assert.That(header.IsMetamodelVersionRecognized, Is.EqualTo(rootNamespace.EndsWith("/7.0.0", StringComparison.Ordinal)));
                Assert.That(header.CapellaVersion, Is.EqualTo(versionComment?.Substring("Capella_Version_".Length)));

                Assert.That(counting.BytesRead, Is.LessThan(HeaderReadBudget), "only the header was read");
            });

            if (loadedInformation == null)
            {
                Assert.That(header.ModelInformation, Is.Null);
                return;
            }

            Assert.That(header.ModelInformation, Is.Not.Null);
            var information = header.ModelInformation!;

            Assert.Multiple(() =>
            {
                Assert.That(information.Id, Is.EqualTo(loadedInformation.Id));
                Assert.That(
                    information.LibraryReferences.Select(reference => (reference.Id, reference.AccessPolicy)),
                    Is.EqualTo(loadedInformation.OwnedReferences.Select(reference => (reference.Id, (AccessPolicy?)reference.AccessPolicy))));

                foreach (var (read, expected) in information.LibraryReferences.Zip(loadedInformation.OwnedReferences, (read, expected) => (read, expected)))
                {
                    // The target as written ends in the id of the library's ModelInformation: compare it to
                    // the resolved library when the full read found it, and to the raw reference otherwise.
                    var targetId = expected.Library?.Id ?? expected.SingleValueReferencePropertyIdentifiers.Values.Single();
                    Assert.That(read.Library, Does.EndWith(string.Concat("#", targetId.AsSpan(targetId.LastIndexOf('#') + 1))));
                }
            });
        }

        [Test]
        public async Task Verify_that_a_library_and_its_library_reference_are_read()
        {
            var header = await this.ReadFixtureAsync("capella-library-chain/sysmodelLibrary_Sub/sysmodelLibrary_Sub.capella");

            Assert.Multiple(() =>
            {
                Assert.That(header.Kind, Is.EqualTo(CapellaRootKind.Library));
                Assert.That(header.Id, Is.EqualTo("26066195-d41a-4b90-9fec-5b5a0e5569a5"));
                Assert.That(header.Name, Is.EqualTo("sysmodelLibrary_Sub"));
                Assert.That(header.MetamodelVersion, Is.EqualTo("7.0.0"));
                Assert.That(header.IsMetamodelVersionRecognized, Is.True);
                Assert.That(header.CapellaVersion, Is.EqualTo("7.0.0"));
                Assert.That(header.ModelInformation!.Id, Is.EqualTo("fb319cd8-e11e-4685-a5d6-5811394d46bb"));
                Assert.That(header.ModelInformation.LibraryReferences, Has.Count.EqualTo(1));

                var reference = header.ModelInformation.LibraryReferences.Single();
                Assert.That(reference.Id, Is.EqualTo("b28e0c83-f749-43ec-a72f-e68a344a744d"));
                Assert.That(reference.Library, Is.EqualTo("../sysmodelLibrary_Super/sysmodelLibrary_Super.capella#ce38da41-9228-4960-9537-be8ab06b1af0"));
                Assert.That(reference.AccessPolicy, Is.EqualTo(AccessPolicy.ReadAndWrite));
            });
        }

        [Test]
        public async Task Verify_that_a_model_of_another_metamodel_version_still_returns_its_header()
        {
            var coffeeMachine = await this.ReadFixtureAsync("coffee-machine-demo.capella");
            var legacyLibrary = await this.ReadFixtureAsync("capella-library-chain/sysmodelLibrary_Super/sysmodelLibrary_Super.melodymodeller");

            Assert.Multiple(() =>
            {
                Assert.That(coffeeMachine.Name, Is.EqualTo("coffee-machine-demo"));
                Assert.That(coffeeMachine.MetamodelVersion, Is.EqualTo("6.0.0"));
                Assert.That(coffeeMachine.IsMetamodelVersionRecognized, Is.False);

                Assert.That(legacyLibrary.Kind, Is.EqualTo(CapellaRootKind.Library));
                Assert.That(legacyLibrary.MetamodelVersion, Is.EqualTo("5.0.0"));
                Assert.That(legacyLibrary.IsMetamodelVersionRecognized, Is.False);
                Assert.That(legacyLibrary.CapellaVersion, Is.EqualTo("1.4.0"));
            });
        }

        [Test]
        public async Task Verify_that_only_the_header_of_the_largest_model_is_read()
        {
            using var file = File.OpenRead(FixturePath("aida-single-model/AIDA.capella"));
            using var counting = new CountingStream(file);

            var header = await this.reader.ReadAsync(counting);

            Assert.Multiple(() =>
            {
                Assert.That(header.Name, Is.EqualTo("AIDA-4.5-single_model"));
                Assert.That(file.Length, Is.GreaterThan(5_000_000), "the fixture is the large model");
                Assert.That(counting.BytesRead, Is.LessThan(HeaderReadBudget), "only the header was read");
            });
        }

        [Test]
        public async Task Verify_that_every_header_value_is_read_from_a_hand_written_project()
        {
            var document =
                "<?xml version=\"1.0\" encoding=\"UTF-8\"?>\n<!--Capella_Version_7.0.0-->\n"
                + $"<org.polarsys.capella.core.data.capellamodeller:Project xmi:version=\"2.0\" {Namespaces} "
                + "id=\"p1\" name=\"Header\" summary=\"A summary\" description=\"&lt;p&gt;A description&lt;/p&gt;\">"
                + "<ownedExtensions xsi:type=\"re:ReNamedElement\" id=\"x1\"><a><b><c/></b></a></ownedExtensions>"
                + "<ownedExtensions xsi:type=\"libraries:ModelInformation\" id=\"mi\">"
                + "<ownedReferences xsi:type=\"libraries:LibraryReference\" id=\"r1\" accessPolicy=\"readAndWrite\""
                + " library=\"libraries:ModelInformation platform:/resource/MyLibrary/MyLibrary.capella#lib\"/>"
                + "<ownedReferences xsi:type=\"libraries:LibraryReference\" id=\"r2\">"
                + "<library href=\"../Other/Other.capella#other\"/>"
                + "</ownedReferences>"
                + "<ownedReferences xsi:type=\"libraries:LibraryReference\" id=\"r3\" accessPolicy=\"writeOnly\" library=\"#local\"/>"
                + "</ownedExtensions>"
                + "<ownedEnumerationPropertyTypes id=\"e1\"/>"
                + "</org.polarsys.capella.core.data.capellamodeller:Project>";

            var header = await this.ReadTextAsync(document);
            var information = header.ModelInformation!;

            Assert.Multiple(() =>
            {
                Assert.That(header.Kind, Is.EqualTo(CapellaRootKind.Project));
                Assert.That(header.Id, Is.EqualTo("p1"));
                Assert.That(header.Name, Is.EqualTo("Header"));
                Assert.That(header.Summary, Is.EqualTo("A summary"));
                Assert.That(header.Description, Is.EqualTo("<p>A description</p>"));
                Assert.That(information.Id, Is.EqualTo("mi"), "found after another extension");

                Assert.That(information.LibraryReferences.Select(reference => reference.Id), Is.EqualTo(ExpectedReferenceIds));

                var first = information.LibraryReferences[0];
                Assert.That(first.Library, Is.EqualTo("platform:/resource/MyLibrary/MyLibrary.capella#lib"));
                Assert.That(first.AccessPolicy, Is.EqualTo(AccessPolicy.ReadAndWrite));

                var second = information.LibraryReferences[1];
                Assert.That(second.Library, Is.EqualTo("../Other/Other.capella#other"), "an href child element");
                Assert.That(second.AccessPolicy, Is.EqualTo(AccessPolicy.ReadOnly), "EMF omits the default policy");

                var third = information.LibraryReferences[2];
                Assert.That(third.Library, Is.EqualTo("#local"));
                Assert.That(third.AccessPolicy, Is.Null, "an unknown literal");
            });
        }

        [Test]
        public async Task Verify_that_other_children_of_the_model_information_are_skipped()
        {
            var document =
                $"<org.polarsys.capella.core.data.capellamodeller:Project {Namespaces}>"
                + "<ownedExtensions xsi:type=\"libraries:ModelInformation\" id=\"mi\">"
                + "<version id=\"v\"><x><y/></x></version>"
                + "<ownedReferences xsi:type=\"libraries:LibraryReference\" id=\"r1\" library=\"#lib\"/>"
                + "<somethingElse/>"
                + "</ownedExtensions>"
                + "</org.polarsys.capella.core.data.capellamodeller:Project>";

            // A child the reader does not handle must be stepped over: if it were not, the read would loop.
            var header = await this.ReadTextAsync(document).WaitAsync(TimeSpan.FromSeconds(10));

            Assert.That(header.ModelInformation!.LibraryReferences.Select(reference => reference.Id).ToList(), Has.Count.EqualTo(1).And.Contains("r1"));
        }

        [Test]
        public async Task Verify_that_model_information_declared_by_xmi_type_is_found()
        {
            var header = await this.ReadTextAsync(
                $"<org.polarsys.capella.core.data.capellamodeller:Project {Namespaces}>"
                + "<ownedExtensions xmi:type=\"libraries:ModelInformation\" id=\"mi\"/>"
                + "</org.polarsys.capella.core.data.capellamodeller:Project>");

            Assert.That(header.ModelInformation!.Id, Is.EqualTo("mi"));
        }

        [Test]
        public async Task Verify_that_an_element_at_the_depth_limit_is_read()
        {
            var limited = new CapellaHeaderReader(new CapellaHeaderReaderSettings { MaxElementDepth = 8 });

            // The root is at depth 0 and the extension at depth 1, so seven nested elements put the
            // innermost exactly at the limit, and an eighth puts it one past.
            var atLimit = await limited.ReadAsync(ToStream(NestedExtension(7)));

            Assert.That(atLimit.ModelInformation!.Id, Is.EqualTo("mi"));

            var exception = await Assert.ThrowsAsync<ReadLimitExceededException>(async () => await limited.ReadAsync(ToStream(NestedExtension(8))));

            Assert.That(exception!.Limit, Is.EqualTo(8));
        }

        [Test]
        public async Task Verify_that_a_root_without_model_information_reads_without_one()
        {
            var header = await this.ReadTextAsync(
                $"<org.polarsys.capella.core.data.capellamodeller:Library {Namespaces} id=\"l\" name=\"Bare\">"
                + "<ownedEnumerationPropertyTypes id=\"e1\"/>"
                + "<ownedExtensions xsi:type=\"libraries:ModelInformation\" id=\"late\"/>"
                + "</org.polarsys.capella.core.data.capellamodeller:Library>");

            Assert.Multiple(() =>
            {
                Assert.That(header.Kind, Is.EqualTo(CapellaRootKind.Library));
                Assert.That(header.CapellaVersion, Is.Null);
                Assert.That(header.ModelInformation, Is.Null, "the header ends at the first child that is not an extension");
            });

            var empty = await this.ReadTextAsync($"<org.polarsys.capella.core.data.capellamodeller:Project {Namespaces} name=\"Empty\"/>");

            Assert.That(empty.ModelInformation, Is.Null);
        }

        [Test]
        public void Verify_that_a_document_that_is_not_a_project_or_library_is_rejected()
        {
            Assert.Multiple(() =>
            {
                Assert.That(
                    async () => await this.ReadFixtureAsync("capella-library-chain/sysmodelLibrary_Super/sysmodelLibrary_Super.capella"),
                    Throws.TypeOf<InvalidDataException>().With.Message.Contains("xmi:XMI"));

                Assert.That(
                    async () => await this.ReadTextAsync($"<org.polarsys.capella.core.data.capellamodeller:SystemEngineering {Namespaces}/>"),
                    Throws.TypeOf<InvalidDataException>());

                Assert.That(
                    async () => await this.ReadTextAsync("<Project xmlns=\"http://example.org/other\"/>"),
                    Throws.TypeOf<InvalidDataException>());

                Assert.That(async () => await this.ReadTextAsync("<!-- only a comment -->"), Throws.InstanceOf<XmlException>());
            });
        }

        [Test]
        public void Verify_that_a_DTD_is_rejected()
        {
            var document =
                "<?xml version=\"1.0\"?><!DOCTYPE lol [<!ENTITY lol \"lol\">]>"
                + $"<org.polarsys.capella.core.data.capellamodeller:Project {Namespaces} name=\"&lol;\"/>";

            Assert.That(async () => await this.ReadTextAsync(document), Throws.InstanceOf<XmlException>());
        }

        [Test]
        public async Task Verify_that_a_large_document_is_read_when_its_header_fits_the_size_limit()
        {
            var limited = new CapellaHeaderReader(new CapellaHeaderReaderSettings { MaxHeaderSize = HeaderReadBudget });
            using var file = File.OpenRead(FixturePath("aida-single-model/AIDA.capella"));

            var header = await limited.ReadAsync(file);

            Assert.Multiple(() =>
            {
                Assert.That(file.Length, Is.GreaterThan(5_000_000), "the document is far larger than the limit");
                Assert.That(header.Name, Is.EqualTo("AIDA-4.5-single_model"));
            });
        }

        [Test]
        public void Verify_that_a_header_over_the_size_limit_is_rejected()
        {
            var limited = new CapellaHeaderReader(new CapellaHeaderReaderSettings { MaxHeaderSize = 1024 });

            // A header that is itself larger than the limit: the description alone is 4 KB.
            var document =
                $"<org.polarsys.capella.core.data.capellamodeller:Project {Namespaces} description=\"{new string('x', 4096)}\"/>";

            Assert.That(
                async () => await limited.ReadAsync(new NonSeekableStream(ToStream(document))),
                Throws.InstanceOf<XmlException>().With.Message.Contains("MaxCharactersInDocument"));
        }

        [Test]
        public async Task Verify_that_an_element_nested_beyond_the_depth_limit_is_rejected()
        {
            var limited = new CapellaHeaderReader(new CapellaHeaderReaderSettings { MaxElementDepth = 8 });

            var nesting = string.Concat(Enumerable.Repeat("<n>", 20)) + string.Concat(Enumerable.Repeat("</n>", 20));
            var document =
                $"<org.polarsys.capella.core.data.capellamodeller:Project {Namespaces}>"
                + $"<ownedExtensions xsi:type=\"re:ReNamedElement\">{nesting}</ownedExtensions>"
                + "</org.polarsys.capella.core.data.capellamodeller:Project>";

            var exception = await Assert.ThrowsAsync<ReadLimitExceededException>(async () => await limited.ReadAsync(ToStream(document)));

            Assert.Multiple(() =>
            {
                Assert.That(exception!.LimitName, Is.EqualTo(nameof(CapellaHeaderReaderSettings.MaxElementDepth)));
                Assert.That(exception.Limit, Is.EqualTo(8));
            });
        }

        [Test]
        public void Verify_that_a_cancelled_read_throws()
        {
            using var cancelled = new CancellationTokenSource();
            cancelled.Cancel();
            using var file = File.OpenRead(FixturePath("in-flight-entertainment-system.capella"));

            Assert.That(async () => await this.reader.ReadAsync(file, cancelled.Token), Throws.InstanceOf<OperationCanceledException>());

            // Cancelled while the read is under way: the stream cancels the token on its first read.
            using var duringRead = new CancellationTokenSource();
            using var other = File.OpenRead(FixturePath("in-flight-entertainment-system.capella"));
            using var cancelling = new CancellingStream(other, duringRead);

            Assert.That(async () => await this.reader.ReadAsync(cancelling, duringRead.Token), Throws.InstanceOf<OperationCanceledException>());
        }

        [Test]
        public async Task Verify_that_the_stream_is_read_from_its_position_and_left_open()
        {
            var prefix = new byte[] { 1, 2, 3 };
            var document = Encoding.UTF8.GetBytes($"<org.polarsys.capella.core.data.capellamodeller:Project {Namespaces} name=\"Offset\"/>");
            using var stream = new MemoryStream(prefix.Concat(document).ToArray());
            stream.Position = prefix.Length;

            var header = await this.reader.ReadAsync(stream);

            Assert.Multiple(() =>
            {
                Assert.That(header.Name, Is.EqualTo("Offset"));
                Assert.That(stream.CanRead, Is.True, "the stream was not disposed");
            });
        }

        [Test]
        public void Verify_that_invalid_arguments_are_rejected()
        {
            Assert.Multiple(() =>
            {
                Assert.That(async () => await this.reader.ReadAsync(null!), Throws.ArgumentNullException);
                Assert.That(() => new CapellaHeaderReader(null!), Throws.ArgumentNullException);
                Assert.That(() => new CapellaHeaderReader(new CapellaHeaderReaderSettings { MaxHeaderSize = 0 }), Throws.TypeOf<ArgumentOutOfRangeException>());
                Assert.That(() => new CapellaHeaderReader(new CapellaHeaderReaderSettings { MaxElementDepth = 0 }), Throws.TypeOf<ArgumentOutOfRangeException>());
            });
        }

        /// <summary>
        /// Every semantic model under <c>TestData/</c> (each <c>.capella</c> / <c>.melodymodeller</c>).
        /// </summary>
        /// <returns>the models, relative to <c>TestData/</c></returns>
        private static IEnumerable<string> Models()
        {
            var directory = Path.Combine(TestContext.CurrentContext.TestDirectory, "TestData");

            return Directory.EnumerateFiles(directory, "*.*", SearchOption.AllDirectories)
                .Where(path => Path.GetExtension(path) is ".capella" or ".melodymodeller")
                .Select(path => Path.GetRelativePath(directory, path))
                .OrderBy(path => path, StringComparer.Ordinal);
        }

        /// <summary>
        /// Loads a model with the full reader.
        /// </summary>
        /// <param name="path">the model's path</param>
        /// <returns>its root project or library, or <c>null</c> when the full reader finds none</returns>
        private static IProject? LoadProject(string path)
        {
            try
            {
                return XmiReaderBuilder.Create().Build().Read(path).Root as IProject;
            }
            catch (InvalidDataException)
            {
                return null;
            }
        }

        private static string FixturePath(string relativePath)
        {
            return Path.Combine(TestContext.CurrentContext.TestDirectory, "TestData", relativePath);
        }

        /// <summary>
        /// A project whose first extension holds a chain of nested elements, followed by its
        /// <c>ModelInformation</c>.
        /// </summary>
        /// <param name="levels">the number of nested elements inside the first extension</param>
        /// <returns>the document</returns>
        private static string NestedExtension(int levels)
        {
            var nesting = string.Concat(Enumerable.Repeat("<n>", levels)) + string.Concat(Enumerable.Repeat("</n>", levels));

            return $"<org.polarsys.capella.core.data.capellamodeller:Project {Namespaces}>"
                + $"<ownedExtensions xsi:type=\"re:ReNamedElement\">{nesting}</ownedExtensions>"
                + "<ownedExtensions xsi:type=\"libraries:ModelInformation\" id=\"mi\"/>"
                + "</org.polarsys.capella.core.data.capellamodeller:Project>";
        }

        private static MemoryStream ToStream(string document)
        {
            return new MemoryStream(Encoding.UTF8.GetBytes(document));
        }

        private async Task<CapellaHeader> ReadFixtureAsync(string relativePath)
        {
            using var stream = File.OpenRead(FixturePath(relativePath));
            return await this.reader.ReadAsync(stream);
        }

        private async Task<CapellaHeader> ReadTextAsync(string document)
        {
            using var stream = ToStream(document);
            return await this.reader.ReadAsync(stream);
        }

        /// <summary>
        /// A pass-through stream that counts the bytes read from it.
        /// </summary>
        private sealed class CountingStream : NonSeekableStream
        {
            public CountingStream(Stream inner)
                : base(inner)
            {
            }

            public long BytesRead { get; private set; }

            public override int Read(byte[] buffer, int offset, int count)
            {
                var read = base.Read(buffer, offset, count);
                this.BytesRead += read;
                return read;
            }
        }

        /// <summary>
        /// A pass-through stream that cancels a token on its first read.
        /// </summary>
        private sealed class CancellingStream : NonSeekableStream
        {
            private readonly CancellationTokenSource source;

            public CancellingStream(Stream inner, CancellationTokenSource source)
                : base(inner)
            {
                this.source = source;
            }

            public override int Read(byte[] buffer, int offset, int count)
            {
                this.source.Cancel();
                return base.Read(buffer, offset, count);
            }
        }

        /// <summary>
        /// A read-only pass-through stream that hides the inner stream's seeking and length, as a network
        /// or decompression stream does. Its asynchronous reads go through <see cref="Read"/>, so the
        /// derived streams see every read.
        /// </summary>
        private class NonSeekableStream : Stream
        {
            private readonly Stream inner;

            public NonSeekableStream(Stream inner)
            {
                this.inner = inner;
            }

            public override bool CanRead => true;

            public override bool CanSeek => false;

            public override bool CanWrite => false;

            public override long Length => throw new NotSupportedException();

            public override long Position
            {
                get => throw new NotSupportedException();
                set => throw new NotSupportedException();
            }

            public override int Read(byte[] buffer, int offset, int count) => this.inner.Read(buffer, offset, count);

            public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
            {
                cancellationToken.ThrowIfCancellationRequested();
                return Task.FromResult(this.Read(buffer, offset, count));
            }

            public override ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default)
            {
                cancellationToken.ThrowIfCancellationRequested();
                var array = new byte[buffer.Length];
                var read = this.Read(array, 0, array.Length);
                array.AsSpan(0, read).CopyTo(buffer.Span);
                return new ValueTask<int>(read);
            }

            public override void Flush()
            {
            }

            public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();

            public override void SetLength(long value) => throw new NotSupportedException();

            public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();
        }
    }
}
