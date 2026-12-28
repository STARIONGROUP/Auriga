// ------------------------------------------------------------------------------------------------
// <copyright file="MainModelLocatorTestFixture.cs" company="Starion Group S.A.">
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

    using Auriga.Xmi.Core.Readers;
    using Auriga.Xmi.Sources;

    using Microsoft.Extensions.Logging;

    using Moq;

    using NUnit.Framework;

    /// <summary>
    /// Checks that the loaders find the main model of a workspace folder, such as the root of an
    /// uploaded archive that holds a project and the library projects it references.
    /// </summary>
    [TestFixture]
    public class MainModelLocatorTestFixture
    {
        private const string ModellerNamespace = "http://www.polarsys.org/capella/core/modeller/7.0.0";

        private static readonly string[] CapellaExtensions = { ".capella" };

        [Test]
        public void Verify_that_the_project_that_references_a_library_is_the_main_model_of_a_zip()
        {
            var workspace = TestDataPath("library-workspace");
            var fromDisk = XmiReaderBuilder.Create().BuildCapellaModelLoader().Load(Path.Combine(workspace, "library-client"));

            using var archive = ZipTestArchives.ZipDirectory(workspace, "export");
            var fromZip = XmiReaderBuilder.Create().BuildCapellaModelLoader().Load(new ZipDocumentSource(archive), "/");

            Assert.Multiple(() =>
            {
                Assert.That(fromZip.Root.Id, Is.EqualTo(fromDisk.Root.Id));
                Assert.That(fromZip.Elements.Keys, Is.EquivalentTo(fromDisk.Elements.Keys));
                Assert.That(fromZip.UnresolvedReferences, Has.Count.EqualTo(fromDisk.UnresolvedReferences.Count));
            });
        }

        [Test]
        public void Verify_that_a_workspace_folder_on_disk_is_not_searched_and_its_project_folders_are_named()
        {
            var workspace = TestDataPath("library-workspace");
            var locator = new Mock<IMainModelLocator>();

            using var scope = XmiReaderBuilder.Create().WithMainModelLocator(locator.Object);

            Assert.Multiple(() =>
            {
                Assert.That(
                    () => scope.BuildCapellaModelLoader().Load(workspace),
                    Throws.TypeOf<FileNotFoundException>().With.Message.Contains("capella-library, library-client; load the model from one of those"));

                // No folder below holds an .aird, so there is nothing to suggest.
                Assert.That(
                    () => scope.BuildAirdModelLoader().Load(workspace),
                    Throws.TypeOf<FileNotFoundException>().With.Message.Not.Contains("folders directly below"));

                locator.Verify(l => l.Find(It.IsAny<IDocumentSource>(), It.IsAny<string>(), It.IsAny<IReadOnlyCollection<string>>()), Times.Never);
            });
        }

        [Test]
        public void Verify_that_a_folder_on_disk_one_level_above_aird_projects_names_them_and_nothing_deeper()
        {
            var root = Path.Combine(Path.GetTempPath(), "auriga-hint-" + Guid.NewGuid().ToString("N"));

            try
            {
                Directory.CreateDirectory(Path.Combine(root, "alpha"));
                File.WriteAllText(Path.Combine(root, "alpha", "alpha.aird"), "<x/>");
                Directory.CreateDirectory(Path.Combine(root, "beta"));
                File.WriteAllText(Path.Combine(root, "beta", "beta.aird"), "<x/>");
                Directory.CreateDirectory(Path.Combine(root, "gamma", "deep"));
                File.WriteAllText(Path.Combine(root, "gamma", "deep", "deep.aird"), "<x/>");

                Assert.That(
                    () => XmiReaderBuilder.Create().BuildAirdModelLoader().Load(root),
                    Throws.TypeOf<FileNotFoundException>().With.Message.Contains("are alpha, beta;").And.Message.Not.Contains("gamma"));
            }
            finally
            {
                Directory.Delete(root, recursive: true);
            }
        }

        [Test]
        public void Verify_that_the_hint_names_at_most_ten_folders_and_counts_the_rest()
        {
            var root = Path.Combine(Path.GetTempPath(), "auriga-hint-" + Guid.NewGuid().ToString("N"));

            try
            {
                for (var i = 0; i < 12; i++)
                {
                    var project = Directory.CreateDirectory(Path.Combine(root, $"p{i:00}")).FullName;
                    File.WriteAllText(Path.Combine(project, "m.capella"), "<x/>");
                }

                Assert.That(
                    () => XmiReaderBuilder.Create().BuildCapellaModelLoader().Load(root),
                    Throws.TypeOf<FileNotFoundException>().With.Message.Contains("p00, p01").And.Message.Contains("p09 and 2 more").And.Message.Not.Contains("p10"));
            }
            finally
            {
                Directory.Delete(root, recursive: true);
            }
        }

        [Test]
        public void Verify_that_the_aird_beside_the_main_model_is_loaded_from_a_zip()
        {
            var directory = TestDataPath("fragmented-sysmodel");
            var fromDisk = XmiReaderBuilder.Create().BuildAirdModelLoader().Load(directory);

            using var archive = ZipTestArchives.ZipDirectory(directory, "workspace/sysmodel");
            var fromZip = XmiReaderBuilder.Create().BuildAirdModelLoader().Load(new ZipDocumentSource(archive), "/");

            Assert.Multiple(() =>
            {
                Assert.That(fromZip.Root.Id, Is.EqualTo(fromDisk.Root.Id));
                Assert.That(fromZip.Elements.Keys, Is.EquivalentTo(fromDisk.Elements.Keys));
            });
        }

        [Test]
        public void Verify_that_independent_projects_are_reported_as_ambiguous()
        {
            using var archive = ZipTestArchives.ZipDirectory(TestDataPath("aida-split-models"), string.Empty);
            var source = new ZipDocumentSource(archive);

            Assert.That(() => XmiReaderBuilder.Create().BuildCapellaModelLoader().Load(source, "/"),
                Throws.TypeOf<InvalidDataException>()
                    .With.Message.Contains("AIDA/AIDA.capella")
                    .And.Message.Contains("AIDA_payload/AIDA_payload.capella")
                    .And.Message.Contains("load one by its path"));
        }

        [Test]
        public void Verify_that_a_model_referenced_by_its_model_information_is_a_library()
        {
            using var archive = ZipTestArchives.CreateArchive(
                ("a/a.capella", Model("Project", "a", "<ownedModelInformation id=\"ia\"><ownedReferences id=\"r\" library=\"libraries:ModelInformation ../b/b.capella#ib\"/></ownedModelInformation>")),
                ("b/b.capella", Model("Project", "b")));

            Assert.That(LoadRootId(archive), Is.EqualTo("a"));
        }

        [Test]
        public void Verify_that_an_unreadable_project_descriptor_does_not_stop_the_main_model_being_found()
        {
            using var archive = ZipTestArchives.CreateArchive(
                ("a/.project", "<unclosed"),
                ("a/a.capella", Model("Library", "a")),
                ("b/b.capella", Model("Project", "b")));

            Assert.That(LoadRootId(archive), Is.EqualTo("b"));
        }

        [Test]
        public void Verify_that_a_library_root_is_not_the_main_model_when_a_project_is_unreferenced()
        {
            using var archive = ZipTestArchives.CreateArchive(
                ("a/a.capella", Model("Library", "a")),
                ("b/b.capella", Model("Project", "b")));

            Assert.That(LoadRootId(archive), Is.EqualTo("b"));
        }

        [Test]
        public void Verify_that_a_project_with_the_library_nature_is_not_the_main_model()
        {
            using var archive = ZipTestArchives.CreateArchive(
                ("a/a.capella", Model("Project", "a")),
                ("a/.project", "<projectDescription><name>a</name><natures><nature>org.polarsys.capella.library.nature</nature></natures></projectDescription>"),
                ("b/b.capella", Model("Project", "b")),
                ("b/.project", "<projectDescription><name>b</name><natures><nature>org.polarsys.capella.project.nature</nature></natures></projectDescription>"));

            Assert.That(LoadRootId(archive), Is.EqualTo("b"));
        }

        [Test]
        public void Verify_that_dot_folders_and_documents_that_are_not_models_are_skipped()
        {
            using var archive = ZipTestArchives.CreateArchive(
                (".metadata/old/old.capella", Model("Project", "old")),
                ("p/stub.capella", "<xmi:XMI xmi:version=\"2.0\" xmlns:xmi=\"http://www.omg.org/XMI\"/>"),
                ("q/q.capella", Model("Project", "q")));

            Assert.That(LoadRootId(archive), Is.EqualTo("q"));
        }

        [Test]
        public void Verify_that_a_zipped_workspace_whose_main_model_has_no_aird_is_reported()
        {
            using var archive = ZipTestArchives.CreateArchive(("p/p.capella", Model("Project", "p")));
            var source = new ZipDocumentSource(archive);

            Assert.Multiple(() =>
            {
                Assert.That(() => XmiReaderBuilder.Create().BuildAirdModelLoader().Load(source, "/"), Throws.TypeOf<FileNotFoundException>().With.Message.Contains("/p/p.capella"));
                Assert.That(() => XmiReaderBuilder.Create().BuildAirdModelLoader().Load(source, "/p"), Throws.TypeOf<FileNotFoundException>());
            });
        }

        [Test]
        public void Verify_that_a_workspace_without_a_model_is_reported()
        {
            using var archive = ZipTestArchives.CreateArchive(("p/readme.txt", "no model"), ("q/stub.capella", "<x/>"));
            var source = new ZipDocumentSource(archive);

            Assert.Multiple(() =>
            {
                Assert.That(() => XmiReaderBuilder.Create().BuildCapellaModelLoader().Load(source, "/"), Throws.TypeOf<FileNotFoundException>());
                Assert.That(() => XmiReaderBuilder.Create().BuildAirdModelLoader().Load(source, "/"), Throws.TypeOf<FileNotFoundException>());
            });
        }

        [Test]
        public void Verify_that_a_malformed_model_is_reported_with_its_path()
        {
            using var archive = ZipTestArchives.CreateArchive(
                ("a/a.capella", Model("Project", "a")),
                ("b/b.capella", "<unclosed"));

            Assert.That(() => XmiReaderBuilder.Create().BuildCapellaModelLoader().Load(new ZipDocumentSource(archive), "/"),
                Throws.TypeOf<InvalidDataException>().With.Message.Contains("/b/b.capella"));
        }

        [Test]
        public void Verify_that_the_loaders_ask_the_locator_registered_on_the_builder()
        {
            var directory = TestDataPath("fragmented-sysmodel");
            using var archive = ZipTestArchives.ZipDirectory(directory, "a/sysmodel");
            var source = new ZipDocumentSource(archive);

            var locator = new Mock<IMainModelLocator>();
            locator.Setup(candidate => candidate.Find(source, "/", It.IsAny<IReadOnlyCollection<string>>())).Returns("/a/sysmodel/sysmodel.capella");

            using var scope = XmiReaderBuilder.Create().WithMainModelLocator(locator.Object);
            var capella = scope.BuildCapellaModelLoader().Load(source, "/");
            var aird = scope.BuildAirdModelLoader().Load(source, "/");

            Assert.Multiple(() =>
            {
                Assert.That(capella.Root.Id, Is.EqualTo(CapellaProject.Load(directory).Project?.Id));
                Assert.That(aird.Elements.Values.Select(element => element.SourceDocument), Has.Member("sysmodel.aird"));
            });

            locator.Verify(candidate => candidate.Find(source, "/", It.IsAny<IReadOnlyCollection<string>>()), Times.Exactly(2));
        }

        [Test]
        public void Verify_that_a_loader_built_without_a_locator_uses_the_default_one()
        {
            using var archive = ZipTestArchives.CreateArchive(("a/a.capella", Model("Library", "a")), ("b/b.capella", Model("Project", "b")));
            var reader = XmiReaderBuilder.Create().Build();

            Assert.That(new CapellaModelLoader(reader).Load(new ZipDocumentSource(archive), "/").Root.Id, Is.EqualTo("b"));
        }

        [Test]
        public void Verify_that_a_locator_cannot_be_registered_as_null()
        {
            using var scope = XmiReaderBuilder.Create();

            Assert.Multiple(() =>
            {
                Assert.That(() => scope.WithMainModelLocator(null!), Throws.ArgumentNullException);
                Assert.That(() => XmiReaderBuilder.WithMainModelLocator(null!, new MainModelLocator()), Throws.ArgumentNullException);
            });
        }

        [Test]
        public void Verify_that_the_locator_logs_why_a_model_is_the_main_one()
        {
            using var archive = ZipTestArchives.ZipDirectory(TestDataPath("library-workspace"), string.Empty);
            var logger = new RecordingLoggerFactory();

            var main = new MainModelLocator(logger).Find(new ZipDocumentSource(archive), "/", CapellaExtensions);

            Assert.Multiple(() =>
            {
                Assert.That(main, Is.EqualTo("/library-client/client.capella"));
                Assert.That(logger.Messages, Has.Some.Contains("/capella-library/library.capella is referenced by /library-client/client.capella"));
                Assert.That(logger.Messages, Has.Some.Contains("/library-client/client.capella is the main model"));
            });
        }

        private static string? LoadRootId(System.IO.Compression.ZipArchive archive)
        {
            var source = new ZipDocumentSource(archive);
            var rootId = XmiReaderBuilder.Create().BuildCapellaModelLoader().Load(source, "/").Root.Id;
            var asyncResult = XmiReaderBuilder.Create().BuildCapellaModelLoader().LoadAsync(new AsyncOnlyDocumentSource(source), "/").GetAwaiter().GetResult();

            Assert.That(asyncResult.Root.Id, Is.EqualTo(rootId), "the asynchronous load finds the same main model");

            return rootId;
        }

        private static string Model(string kind, string id, string content = "")
        {
            return $"<?xml version=\"1.0\" encoding=\"UTF-8\"?>\n<org.polarsys.capella.core.data.capellamodeller:{kind} xmi:version=\"2.0\" xmlns:xmi=\"http://www.omg.org/XMI\" xmlns:org.polarsys.capella.core.data.capellamodeller=\"{ModellerNamespace}\" xmlns:libraries=\"http://www.polarsys.org/capella/common/libraries/7.0.0\" id=\"{id}\" name=\"{id}\">{content}</org.polarsys.capella.core.data.capellamodeller:{kind}>";
        }

        private static string TestDataPath(string name)
        {
            return Path.Combine(TestContext.CurrentContext.TestDirectory, "TestData", name);
        }

        /// <summary>
        /// A logger factory that keeps every formatted message.
        /// </summary>
        private sealed class RecordingLoggerFactory : ILoggerFactory, ILogger
        {
            public List<string> Messages { get; } = new List<string>();

            public void AddProvider(ILoggerProvider provider)
            {
            }

            public ILogger CreateLogger(string categoryName) => this;

            public IDisposable BeginScope<TState>(TState state) => this;

            public bool IsEnabled(LogLevel logLevel) => true;

            public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
            {
                this.Messages.Add(formatter(state, exception));
            }

            public void Dispose()
            {
            }
        }
    }
}
