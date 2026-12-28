// ------------------------------------------------------------------------------------------------
// <copyright file="XmiReaderFactoryTestFixture.cs" company="Starion Group S.A.">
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
    using System.Runtime.CompilerServices;
    using System.Threading.Tasks;

    using Auriga.Diagram.Viewpoint;
    using Auriga.Model.Capellamodeller;
    using Auriga.Xmi.Core.Readers;
    using Auriga.Xmi.Sources;

    using Moq;

    using NUnit.Framework;

    /// <summary>
    /// Unit tests for the <see cref="XmiReaderFactory"/>.
    /// </summary>
    [TestFixture]
    public class XmiReaderFactoryTestFixture
    {
        [Test]
        public void Verify_that_every_reader_and_loader_is_a_new_one()
        {
            using var factory = new XmiReaderFactory();

            Assert.Multiple(() =>
            {
                Assert.That(factory.CreateReader(), Is.Not.SameAs(factory.CreateReader()));
                Assert.That(factory.CreateCapellaModelLoader(), Is.Not.SameAs(factory.CreateCapellaModelLoader()));
                Assert.That(factory.CreateAirdModelLoader(), Is.Not.SameAs(factory.CreateAirdModelLoader()));
            });
        }

        [Test]
        public async Task Verify_that_models_are_read_at_the_same_time()
        {
            using var factory = new XmiReaderFactory();
            var capella = TestDataPath("coffee-machine-demo.capella");
            var aird = TestDataPath("coffee-machine-demo.aird");
            var expectedCapella = XmiReaderBuilder.Create().BuildCapellaModelLoader().Load(capella);
            var expectedAird = XmiReaderBuilder.Create().BuildAirdModelLoader().Load(aird);

            var reads = Enumerable.Range(0, 24).Select(index => Task.Run(() => (index % 3) switch
            {
                0 => factory.CreateCapellaModelLoader().LoadAsync(capella),
                1 => factory.CreateAirdModelLoader().LoadAsync(aird),
                _ => Task.FromResult(factory.CreateReader().Read(capella)),
            }));

            var results = await Task.WhenAll(reads);

            Assert.Multiple(() =>
            {
                Assert.That(results.Where(result => result.Root is IProject).Select(result => (result.Elements.Count, result.UnresolvedReferences.Count)), Is.All.EqualTo((expectedCapella.Elements.Count, expectedCapella.UnresolvedReferences.Count)));
                Assert.That(results.Where(result => result.Root is IDAnalysis).Select(result => (result.Elements.Count, result.UnresolvedReferences.Count)), Is.All.EqualTo((expectedAird.Elements.Count, expectedAird.UnresolvedReferences.Count)));
                Assert.That(results.Count(result => result.Root is IDAnalysis), Is.EqualTo(8));
                Assert.That(results.SelectMany(result => result.Elements.Values).Distinct().Count(), Is.EqualTo(results.Sum(result => result.Elements.Count)), "the models share no elements");
            });
        }

        [Test]
        public void Verify_that_the_readers_use_what_the_factory_was_created_with()
        {
            using var archive = ZipTestArchives.CreateArchive(("p/a.capella", "<m:Project xmlns:m=\"http://www.polarsys.org/capella/core/modeller/7.0.0\" id=\"p\"><unknown/></m:Project>"));
            var source = new ZipDocumentSource(archive);
            using var logger = new WarningLoggerFactory();
            var locator = new Mock<IMainModelLocator>();
            locator.Setup(mock => mock.Find(source, "/", It.IsAny<string[]>())).Returns("/p/a.capella");

            using var strict = new XmiReaderFactory(settings: new XmiReaderSettings { UseStrictReading = true });
            using var custom = new XmiReaderFactory(logger, mainModelLocator: locator.Object);

            Assert.Multiple(() =>
            {
                Assert.That(() => strict.CreateReader().Read(source, "/p/a.capella"), Throws.TypeOf<NotSupportedException>());
                Assert.That(custom.CreateCapellaModelLoader().Load(source, "/").Root.Id, Is.EqualTo("p"));
                Assert.That(() => custom.CreateAirdModelLoader().Load(source, "/"), Throws.TypeOf<FileNotFoundException>().With.Message.Contains("/p/a.capella"));
            });

            locator.Verify(mock => mock.Find(source, "/", It.IsAny<string[]>()), Times.Exactly(2));
        }

        [Test]
        public void Verify_that_a_factory_does_not_keep_the_readers_it_created()
        {
            using var factory = new XmiReaderFactory();
            var references = Enumerable.Range(0, 5).Select(_ => CreateAndForget(factory)).ToList();

            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();

            Assert.That(references.Count(reference => reference.IsAlive), Is.LessThanOrEqualTo(1));
        }

        [Test]
        public void Verify_that_a_reader_still_works_after_the_factory_is_disposed()
        {
            var factory = new XmiReaderFactory();
            var loader = factory.CreateCapellaModelLoader();
            factory.Dispose();

            Assert.Multiple(() =>
            {
                Assert.That(loader.Load(TestDataPath("coffee-machine-demo.capella")).Root, Is.InstanceOf<IProject>());
                Assert.That(() => factory.CreateReader(), Throws.TypeOf<ObjectDisposedException>());
            });
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static WeakReference CreateAndForget(XmiReaderFactory factory)
        {
            var reader = factory.CreateReader();

            return new WeakReference(reader.Read(TestDataPath("coffee-machine-demo.capella")).Root);
        }

        private static string TestDataPath(string name) => Path.Combine(TestContext.CurrentContext.TestDirectory, "TestData", name);
    }
}
