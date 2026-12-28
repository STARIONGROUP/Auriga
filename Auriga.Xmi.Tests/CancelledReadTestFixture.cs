// ------------------------------------------------------------------------------------------------
// <copyright file="CancelledReadTestFixture.cs" company="Starion Group S.A.">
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
    using System.Text;
    using System.Threading;
    using System.Threading.Tasks;

    using Auriga.Xmi.Core;
    using Auriga.Xmi.Core.Cache;
    using Auriga.Xmi.Core.Namespaces;
    using Auriga.Xmi.Core.Readers;
    using Auriga.Xmi.Core.ReferenceResolver;
    using Auriga.Xmi.Model.AutoGenXmiReaders;
    using Auriga.Xmi.Sources;

    using Moq;

    using NUnit.Framework;

    /// <summary>
    /// Checks that an asynchronous read stops when it is cancelled, whatever it is doing, without a partial
    /// result and with every document closed, and that a reader reads one model at a time.
    /// </summary>
    [TestFixture]
    public class CancelledReadTestFixture
    {
        private const string Project = "<m:Project xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:m=\"http://www.polarsys.org/capella/core/modeller/7.0.0\" id=\"p\">";

        private CancellationTokenSource cancellation = new CancellationTokenSource();

        [SetUp]
        public void SetUp()
        {
            this.cancellation = new CancellationTokenSource();
        }

        [TearDown]
        public void TearDown()
        {
            this.cancellation.Dispose();
        }

        [Test]
        public void Verify_that_a_read_that_is_cancelled_before_it_starts_opens_nothing()
        {
            this.cancellation.Cancel();

            var source = new AsyncOnlyDocumentSource(FileSystemDocumentSource.Instance);
            var path = TestDataPath("coffee-machine-demo.capella");
            var aird = TestDataPath("coffee-machine-demo.aird");
            var token = this.cancellation.Token;
            using var factory = new XmiReaderFactory();
            using var stream = new AsyncOnlyStream(new MemoryStream());

            Assert.Multiple(() =>
            {
                Assert.That(() => factory.CreateReader().ReadAsync(source, path, token), Throws.InstanceOf<OperationCanceledException>());
                Assert.That(() => factory.CreateReader().ReadAsync(stream, "a.capella", token), Throws.InstanceOf<OperationCanceledException>());
                Assert.That(() => factory.CreateCapellaModelLoader().LoadAsync(source, path, token), Throws.InstanceOf<OperationCanceledException>());
                Assert.That(() => factory.CreateAirdModelLoader().LoadAsync(source, aird, token), Throws.InstanceOf<OperationCanceledException>());
                Assert.That(() => CapellaProject.LoadAsync(source, path, cancellationToken: token), Throws.InstanceOf<OperationCanceledException>());
                Assert.That(() => new MainModelLocator().FindAsync(source, "/", Array.Empty<string>(), token), Throws.InstanceOf<OperationCanceledException>());
                Assert.That(source.Opened, Is.Zero);
            });
        }

        [TestCase("sysmodel.aird", TestName = "Verify_that_a_read_is_cancelled_in_the_main_document")]
        [TestCase(".airdfragment", TestName = "Verify_that_a_read_is_cancelled_in_a_diagram_fragment")]
        [TestCase("sysmodel.capella", TestName = "Verify_that_a_read_is_cancelled_in_the_semantic_model")]
        [TestCase(".capellafragment", TestName = "Verify_that_a_read_is_cancelled_in_a_semantic_fragment")]
        public async Task Verify_that_a_read_is_cancelled_while_a_document_is_read(string document)
        {
            var readsAfterCancel = 0;
            var isCancelling = true;

            var source = new AsyncOnlyDocumentSource(FileSystemDocumentSource.Instance, path =>
            {
                if (isCancelling && this.cancellation.IsCancellationRequested)
                {
                    readsAfterCancel++;
                }
                else if (path.EndsWith(document, StringComparison.Ordinal))
                {
                    this.cancellation.Cancel();
                }
            });

            var loader = XmiReaderBuilder.Create().BuildAirdModelLoader();
            var directory = TestDataPath("fragmented-sysmodel");

            Assert.That(() => loader.LoadAsync(source, directory, this.cancellation.Token), Throws.InstanceOf<OperationCanceledException>());

            Assert.Multiple(() =>
            {
                Assert.That(this.cancellation.IsCancellationRequested, Is.True);
                Assert.That(readsAfterCancel, Is.Zero, "closing a document must not read the rest of it");
                Assert.That(source.Closed, Is.EqualTo(source.Opened));
            });

            isCancelling = false;
            var again = await loader.LoadAsync(source, directory);
            var expected = XmiReaderBuilder.Create().BuildAirdModelLoader().Load(directory);

            Assert.Multiple(() =>
            {
                Assert.That(again.Elements.Keys, Is.EquivalentTo(expected.Elements.Keys));
                Assert.That(again.UnresolvedReferences, Has.Count.EqualTo(expected.UnresolvedReferences.Count));
            });
        }

        [Test]
        public async Task Verify_that_projects_beside_the_model_are_found_after_a_cancelled_search()
        {
            var source = new AsyncOnlyDocumentSource(FileSystemDocumentSource.Instance, path =>
            {
                if (path.EndsWith(".project", StringComparison.Ordinal))
                {
                    this.cancellation.Cancel();
                }
            });

            var loader = XmiReaderBuilder.Create().BuildCapellaModelLoader();
            var directory = Path.Combine(TestDataPath("library-workspace"), "library-client");

            Assert.That(() => loader.LoadAsync(source, directory, this.cancellation.Token), Throws.InstanceOf<OperationCanceledException>());

            var again = await loader.LoadAsync(source, directory);

            Assert.That(again.Elements.Values.Select(element => element.SourceDocument), Has.Some.EqualTo("../capella-library/library.capella"));
        }

        [Test]
        public void Verify_that_a_read_is_cancelled_while_the_main_model_is_looked_for()
        {
            using var archive = ZipTestArchives.CreateArchive(("a/a.capella", Project + "</m:Project>"), ("b/b.capella", Project + "</m:Project>"));
            var source = new AsyncOnlyDocumentSource(new ZipDocumentSource(archive), _ => this.cancellation.Cancel());

            Assert.Multiple(() =>
            {
                Assert.That(() => XmiReaderBuilder.Create().BuildCapellaModelLoader().LoadAsync(source, "/", this.cancellation.Token), Throws.InstanceOf<OperationCanceledException>());
                Assert.That(source.Opened, Is.EqualTo(1));
                Assert.That(source.Closed, Is.EqualTo(1));
            });
        }

        [Test]
        public void Verify_that_a_fragment_that_fails_because_of_the_cancel_is_not_left_out()
        {
            using var archive = ZipTestArchives.CreateArchive(
                ("p/m.capella", Project + "<ownedModelRoots href=\"f.capellafragment#s\"/></m:Project>"),
                ("p/f.capellafragment", Project + "</m:Project>"));
            var source = new AsyncOnlyDocumentSource(new ZipDocumentSource(archive), path =>
            {
                if (path.EndsWith(".capellafragment", StringComparison.Ordinal))
                {
                    this.cancellation.Cancel();
                    throw new IOException("the connection is closed");
                }
            });

            Assert.That(() => XmiReaderBuilder.Create().BuildCapellaModelLoader().LoadAsync(source, "/p/m.capella", this.cancellation.Token), Throws.InstanceOf<OperationCanceledException>());
        }

        [Test]
        public void Verify_that_a_read_is_cancelled_while_its_references_are_resolved()
        {
            var cache = new XmiElementCache();
            var registry = new WorkspaceProjectRegistry();
            var namespaceResolver = new NamespaceResolver(AutoGenNamespaceRegistry.NamespaceToPackage);
            var generatedResolver = new ReferenceResolver(registry);
            var resolver = new Mock<IReferenceResolver>();
            resolver.Setup(mock => mock.Resolve(It.IsAny<IXmiElementCache>(), It.IsAny<CancellationToken>()))
                .Returns((IXmiElementCache elements, CancellationToken token) =>
                {
                    this.cancellation.Cancel();
                    return generatedResolver.Resolve(elements, token);
                });

            var reader = new XmiReader(cache, new XmiReaderFacade(cache, namespaceResolver), namespaceResolver, resolver.Object, registry);

            Assert.That(() => reader.ReadAsync(TestDataPath("coffee-machine-demo.capella"), this.cancellation.Token), Throws.InstanceOf<OperationCanceledException>());
            resolver.Verify(mock => mock.Resolve(It.IsAny<IXmiElementCache>(), It.IsAny<CancellationToken>()), Times.Once);
        }

        [Test]
        public async Task Verify_that_a_reader_reads_one_model_at_a_time()
        {
            var reader = XmiReaderBuilder.Create().Build();
            var path = TestDataPath("coffee-machine-demo.capella");
            var isReading = new TaskCompletionSource();
            var canContinue = new TaskCompletionSource();
            await using var file = File.OpenRead(path);

            using var stream = new AsyncOnlyStream(file, () =>
            {
                isReading.TrySetResult();
                canContinue.Task.Wait(TimeSpan.FromSeconds(30));
            });

            var first = reader.ReadAsync(stream, "coffee-machine-demo.capella");
            await isReading.Task;

            Assert.Multiple(() =>
            {
                Assert.That(() => reader.ReadAsync(path), Throws.InvalidOperationException.With.Message.Contains("one at a time"));
                Assert.That(() => reader.Read(path), Throws.InvalidOperationException);
                Assert.That(() => reader.Read(new MemoryStream(), "a.capella"), Throws.InvalidOperationException);
                Assert.That(() => reader.ReadAsync(new MemoryStream(), "a.capella"), Throws.InvalidOperationException);
            });

            canContinue.SetResult();
            var result = await first;

            Assert.Multiple(() =>
            {
                Assert.That(result.UnresolvedReferences, Is.Empty);
                Assert.That(() => reader.Read(new MemoryStream(Encoding.UTF8.GetBytes("<unclosed")), "a.capella"), Throws.InstanceOf<Exception>());
                Assert.That(() => reader.Read(path).Elements, Has.Count.EqualTo(result.Elements.Count), "a read that failed is over");
            });
        }

        [Test]
        public async Task Verify_that_implementations_without_asynchronous_methods_read_synchronously()
        {
            var source = new Mock<IDocumentSource> { CallBase = true };
            var locator = new Mock<IMainModelLocator> { CallBase = true };
            var reader = new Mock<IXmiReader> { CallBase = true };
            var capellaLoader = new Mock<ICapellaModelLoader> { CallBase = true };
            var airdLoader = new Mock<IAirdModelLoader> { CallBase = true };
            var resolver = new Mock<IReferenceResolver> { CallBase = true };
            var facade = new Mock<IXmiReaderFacade> { CallBase = true };

            using var stream = new MemoryStream();
            var extensions = new[] { ".capella" };
            var result = XmiReaderBuilder.Create().Build().Read(TestDataPath("coffee-machine-demo.capella"));
            var cache = new XmiElementCache();
            var unresolved = Array.Empty<UnresolvedReference>();

            source.Setup(mock => mock.OpenRead("a")).Returns(stream);
            locator.Setup(mock => mock.Find(source.Object, "a", extensions)).Returns("b");
            reader.Setup(mock => mock.Read("a")).Returns(result);
            reader.Setup(mock => mock.Read("a", extensions)).Returns(result);
            reader.Setup(mock => mock.Read(source.Object, "a")).Returns(result);
            reader.Setup(mock => mock.Read(source.Object, "a", extensions)).Returns(result);
            reader.Setup(mock => mock.Read(stream, "a")).Returns(result);
            capellaLoader.Setup(mock => mock.Load("a")).Returns(result);
            capellaLoader.Setup(mock => mock.Load(source.Object, "a")).Returns(result);
            airdLoader.Setup(mock => mock.Load("a")).Returns(result);
            airdLoader.Setup(mock => mock.Load(source.Object, "a")).Returns(result);
            resolver.Setup(mock => mock.Resolve(cache)).Returns(unresolved);
            facade.Setup(mock => mock.QueryElement(null!, "a", "b", null)).Returns(result.Root);

            Assert.That(await source.Object.OpenReadAsync("a"), Is.SameAs(stream));
            Assert.That(await locator.Object.FindAsync(source.Object, "a", extensions), Is.EqualTo("b"));
            Assert.That(await reader.Object.ReadAsync("a"), Is.SameAs(result));
            Assert.That(await reader.Object.ReadAsync("a", extensions), Is.SameAs(result));
            Assert.That(await reader.Object.ReadAsync(source.Object, "a"), Is.SameAs(result));
            Assert.That(await reader.Object.ReadAsync(source.Object, "a", extensions), Is.SameAs(result));
            Assert.That(await reader.Object.ReadAsync(stream, "a"), Is.SameAs(result));
            Assert.That(await capellaLoader.Object.LoadAsync("a"), Is.SameAs(result));
            Assert.That(await capellaLoader.Object.LoadAsync(source.Object, "a"), Is.SameAs(result));
            Assert.That(await airdLoader.Object.LoadAsync("a"), Is.SameAs(result));
            Assert.That(await airdLoader.Object.LoadAsync(source.Object, "a"), Is.SameAs(result));
            Assert.That(resolver.Object.Resolve(cache, CancellationToken.None), Is.SameAs(unresolved));
            Assert.That(await facade.Object.QueryElementAsync(null!, "a", "b"), Is.SameAs(result.Root));

            this.cancellation.Cancel();

            Assert.Multiple(() =>
            {
                Assert.That(() => source.Object.OpenReadAsync("a", this.cancellation.Token), Throws.InstanceOf<OperationCanceledException>());
                Assert.That(() => reader.Object.ReadAsync("a", this.cancellation.Token), Throws.InstanceOf<OperationCanceledException>());
                Assert.That(() => capellaLoader.Object.LoadAsync("a", this.cancellation.Token), Throws.InstanceOf<OperationCanceledException>());
                Assert.That(() => airdLoader.Object.LoadAsync("a", this.cancellation.Token), Throws.InstanceOf<OperationCanceledException>());
                Assert.That(() => resolver.Object.Resolve(cache, this.cancellation.Token), Throws.InstanceOf<OperationCanceledException>());
            });
        }

        private static string TestDataPath(string name) => Path.Combine(TestContext.CurrentContext.TestDirectory, "TestData", name);
    }
}
