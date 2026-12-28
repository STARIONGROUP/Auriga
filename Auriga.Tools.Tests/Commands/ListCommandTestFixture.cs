// ------------------------------------------------------------------------------------------------
// <copyright file="ListCommandTestFixture.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Tools.Tests.Commands
{
    using System;
    using System.Collections.Generic;
    using System.CommandLine;
    using System.IO;
    using System.IO.Compression;
    using System.Threading;
    using System.Threading.Tasks;

    using Auriga.Reporting.Generators;
    using Auriga.Reporting.Model;
    using Auriga.Tools.Commands;
    using Auriga.Tools.Services;
    using Auriga.Xmi;
    using Auriga.Xmi.Sources;

    using Moq;

    using NUnit.Framework;

    /// <summary>
    /// Tests the list command against a mocked generator: that it queries rather than writes, that
    /// the filter is passed on, and that a model which is not there is reported.
    /// </summary>
    [TestFixture]
    public class ListCommandTestFixture
    {
        private static readonly Exception[] UnreadableModels =
        {
            new InvalidModelException("the element 'a' cannot be contained in itself", "model.capella", "a"),
            new InsufficientExecutionStackException("the document 'model.capella' nests its elements too deep"),
        };

        private RootCommand root = null!;

        private Mock<IDiagramReportGenerator> generator = null!;

        private Mock<IVersionChecker> versionChecker = null!;

        private ListCommand.Handler handler = null!;

        private RecordingConsole console = null!;

        private CancellationTokenSource cancellation = null!;

        private string model = string.Empty;

        [SetUp]
        public void SetUp()
        {
            this.cancellation = new CancellationTokenSource();
            this.model = Path.Combine(TestContext.CurrentContext.TestDirectory, "TestData", "coffee-machine-demo.aird");

            this.root = new RootCommand();
            this.root.Add(new ListCommand());

            this.generator = new Mock<IDiagramReportGenerator>();
            this.versionChecker = new Mock<IVersionChecker>();

            this.generator
                .Setup(generator => generator.QueryAsync(It.IsAny<FileInfo>(), It.IsAny<DiagramReportOptions>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Diagram>
                {
                    new("_one", new List<Box>(), new List<Edge>(), null, null) { Name = "[SAB] Overview" },
                    new("_two", new List<Box>(), new List<Edge>(), null, null),
                });

            this.console = new RecordingConsole();
            this.handler = new ListCommand.Handler(this.generator.Object, this.versionChecker.Object, this.console.Console);
        }

        [TearDown]
        public void TearDown()
        {
            this.cancellation.Dispose();
        }

        [Test]
        public void Verify_that_the_handler_guards_its_arguments()
        {
            Assert.Multiple(() =>
            {
                Assert.That(() => new ListCommand.Handler(null!, this.versionChecker.Object, this.console.Console), Throws.ArgumentNullException);
                Assert.That(() => new ListCommand.Handler(this.generator.Object, null!, this.console.Console), Throws.ArgumentNullException);
                Assert.That(() => new ListCommand.Handler(this.generator.Object, this.versionChecker.Object, null!), Throws.ArgumentNullException);
                Assert.That(() => new ListCommand(), Throws.Nothing);
            });
        }

        [Test]
        public async Task Verify_that_listing_queries_the_model_and_writes_nothing()
        {
            var result = await this.handler.InvokeAsync(this.root.Parse(new[] { "list", this.model, "--no-logo" }), this.cancellation.Token);

            Assert.Multiple(() =>
            {
                Assert.That(result, Is.EqualTo(0));
                Assert.That(this.console.Output, Does.Contain("[SAB] Overview").And.Contain("(unnamed)").And.Contain("2 representation(s)"));
                this.generator.Verify(generator => generator.QueryAsync(It.IsAny<FileInfo>(), It.IsAny<DiagramReportOptions>(), It.IsAny<CancellationToken>()), Times.Once);
                this.versionChecker.Verify(checker => checker.ExecuteAsync(It.IsAny<CancellationToken>()), Times.Once);
            });
        }

        [Test]
        public async Task Verify_that_the_filter_is_passed_on()
        {
            DiagramReportOptions? captured = null;

            this.generator
                .Setup(generator => generator.QueryAsync(It.IsAny<FileInfo>(), It.IsAny<DiagramReportOptions>(), It.IsAny<CancellationToken>()))
                .Callback<FileInfo, DiagramReportOptions?, CancellationToken>((_, options, _) => captured = options)
                .ReturnsAsync(new List<Diagram>());

            await this.handler.InvokeAsync(this.root.Parse(new[] { "list", this.model, "--no-logo", "--name", "[ES]*" }), this.cancellation.Token);

            Assert.That(captured!.NameFilter, Is.EqualTo("[ES]*"));
        }

        [Test]
        public async Task Verify_that_a_model_holding_nothing_is_reported_but_is_not_a_failure()
        {
            this.generator
                .Setup(generator => generator.QueryAsync(It.IsAny<FileInfo>(), It.IsAny<DiagramReportOptions>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Diagram>());

            var result = await this.handler.InvokeAsync(this.root.Parse(new[] { "list", this.model, "--no-logo" }), this.cancellation.Token);

            Assert.That(result, Is.EqualTo(0));
        }

        [Test]
        public async Task Verify_that_a_model_that_is_not_there_returns_minus_one()
        {
            var parsed = this.root.Parse(new[] { "list", Path.Combine(TestContext.CurrentContext.TestDirectory, "nope.aird"), "--no-logo" });

            var result = await this.handler.InvokeAsync(parsed, this.cancellation.Token);

            Assert.Multiple(() =>
            {
                Assert.That(result, Is.EqualTo(-1));
                Assert.That(this.console.Output, Does.Contain("That Capella model does not exist.").And.Contain("nope.aird"));
                this.generator.Verify(generator => generator.QueryAsync(It.IsAny<FileInfo>(), It.IsAny<DiagramReportOptions>(), It.IsAny<CancellationToken>()), Times.Never);
            });
        }

        [Test]
        public async Task Verify_that_a_failing_read_is_reported_rather_than_thrown()
        {
            this.generator
                .Setup(generator => generator.QueryAsync(It.IsAny<FileInfo>(), It.IsAny<DiagramReportOptions>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new InvalidDataException("that is not a Sirius model"));

            var result = await this.handler.InvokeAsync(this.root.Parse(new[] { "list", this.model, "--no-logo" }), this.cancellation.Token);

            Assert.Multiple(() =>
            {
                Assert.That(result, Is.EqualTo(-1));
                Assert.That(this.console.Output, Does.Contain("That model could not be read.").And.Contain("that is not a Sirius model"));
            });
        }

        [TestCaseSource(nameof(UnreadableModels))]
        public async Task Verify_that_a_model_that_breaks_a_rule_is_reported_as_a_problem(Exception exception)
        {
            this.generator
                .Setup(generator => generator.QueryAsync(It.IsAny<FileInfo>(), It.IsAny<DiagramReportOptions>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(exception);

            var result = await this.handler.InvokeAsync(this.root.Parse(new[] { "list", this.model, "--no-logo" }), this.cancellation.Token);

            Assert.Multiple(() =>
            {
                Assert.That(result, Is.EqualTo(-1));
                Assert.That(this.console.Output, Does.Contain("That model could not be read."));
                Assert.That(this.console.Output, Does.Not.Contain(exception.GetType().Name));
            });
        }

        [Test]
        public async Task Verify_that_a_zip_model_is_read_from_the_archive_root_without_extracting_it()
        {
            var archive = this.ZipModel("coffee.zip", "coffee-machine/");
            IDocumentSource? captured = null;
            string? capturedPath = null;
            var foundTheModel = false;

            this.generator
                .Setup(generator => generator.QueryAsync(It.IsAny<IDocumentSource>(), It.IsAny<string>(), It.IsAny<DiagramReportOptions>(), It.IsAny<CancellationToken>()))
                .Callback<IDocumentSource, string, DiagramReportOptions?, CancellationToken>((source, path, _, _) =>
                {
                    captured = source;
                    capturedPath = path;
                    foundTheModel = source.FileExists("/coffee-machine/coffee-machine-demo.aird");
                })
                .ReturnsAsync(new List<Diagram>());

            var result = await this.handler.InvokeAsync(this.root.Parse(new[] { "list", archive, "--no-logo" }), this.cancellation.Token);

            Assert.Multiple(() =>
            {
                Assert.That(result, Is.EqualTo(0));
                Assert.That(captured, Is.TypeOf<ZipDocumentSource>());
                Assert.That(capturedPath, Is.EqualTo("/"));
                Assert.That(foundTheModel, Is.True);
                this.generator.Verify(generator => generator.QueryAsync(It.IsAny<FileInfo>(), It.IsAny<DiagramReportOptions>(), It.IsAny<CancellationToken>()), Times.Never);
            });
        }

        [Test]
        public async Task Verify_that_the_entry_names_the_model_inside_a_zip()
        {
            var archive = this.ZipModel("coffee-entry.zip", "coffee-machine/");
            string? capturedPath = null;

            this.generator
                .Setup(generator => generator.QueryAsync(It.IsAny<IDocumentSource>(), It.IsAny<string>(), It.IsAny<DiagramReportOptions>(), It.IsAny<CancellationToken>()))
                .Callback<IDocumentSource, string, DiagramReportOptions?, CancellationToken>((_, path, _, _) => capturedPath = path)
                .ReturnsAsync(new List<Diagram>());

            await this.handler.InvokeAsync(this.root.Parse(new[] { "list", archive, "--no-logo", "--entry", "coffee-machine" }), this.cancellation.Token);

            Assert.That(capturedPath, Is.EqualTo("coffee-machine"));
        }

        [Test]
        public async Task Verify_that_an_entry_for_a_model_that_is_not_a_zip_is_refused()
        {
            var result = await this.handler.InvokeAsync(this.root.Parse(new[] { "list", this.model, "--no-logo", "--entry", "x" }), this.cancellation.Token);

            Assert.Multiple(() =>
            {
                Assert.That(result, Is.EqualTo(-1));
                Assert.That(this.console.Output, Does.Contain("--entry"));
                this.generator.Verify(generator => generator.QueryAsync(It.IsAny<FileInfo>(), It.IsAny<DiagramReportOptions>(), It.IsAny<CancellationToken>()), Times.Never);
            });
        }

        [Test]
        public async Task Verify_that_a_zip_that_is_not_an_archive_is_reported()
        {
            var archive = Path.Combine(TestContext.CurrentContext.WorkDirectory, "not-a-zip.zip");
            await File.WriteAllTextAsync(archive, "this is not an archive");

            var result = await this.handler.InvokeAsync(this.root.Parse(new[] { "list", archive, "--no-logo" }), this.cancellation.Token);

            Assert.Multiple(() =>
            {
                Assert.That(result, Is.EqualTo(-1));
                Assert.That(this.console.Output, Does.Contain("That model could not be read."));
            });
        }

        [Test]
        public async Task Verify_that_a_zip_with_an_entry_outside_the_archive_is_reported()
        {
            var archive = Path.Combine(TestContext.CurrentContext.WorkDirectory, "escaping.zip");
            File.Delete(archive);

            using (var zip = ZipFile.Open(archive, ZipArchiveMode.Create))
            {
                using var writer = new StreamWriter(zip.CreateEntry("../x.aird").Open());
                await writer.WriteAsync("<x/>");
            }

            var result = await this.handler.InvokeAsync(this.root.Parse(new[] { "list", archive, "--no-logo" }), this.cancellation.Token);

            Assert.Multiple(() =>
            {
                Assert.That(result, Is.EqualTo(-1));
                Assert.That(this.console.Output, Does.Contain("That model could not be read.").And.Contain("outside the archive"));
            });
        }

        [Test]
        public async Task Verify_that_a_real_zip_model_lists_its_diagrams()
        {
            var archive = this.ZipModel("coffee-real.zip", "coffee-machine/");
            var real = new ListCommand.Handler(new DiagramReportGenerator(), this.versionChecker.Object, this.console.Console);
            var expected = new DiagramReportGenerator().Query(new FileInfo(this.model));

            var result = await real.InvokeAsync(this.root.Parse(new[] { "list", archive, "--no-logo" }), this.cancellation.Token);

            Assert.Multiple(() =>
            {
                Assert.That(result, Is.EqualTo(0));
                Assert.That(expected, Is.Not.Empty);
                Assert.That(this.console.Output, Does.Contain($"{expected.Count} representation(s)"));
            });
        }

        [TestCase(false, TestName = "Verify_that_a_list_of_a_model_is_cancelled")]
        [TestCase(true, TestName = "Verify_that_a_list_of_a_zip_is_cancelled")]
        public void Verify_that_a_run_is_cancelled(bool isArchive)
        {
            var path = isArchive ? this.ZipModel("list-cancelled.zip", "coffee-machine/") : this.model;

            this.generator
                .Setup(generator => generator.QueryAsync(It.IsAny<FileInfo>(), It.IsAny<DiagramReportOptions>(), It.IsAny<CancellationToken>()))
                .Returns((FileInfo _, DiagramReportOptions? _, CancellationToken token) => this.CancelAsync(token));
            this.generator
                .Setup(generator => generator.QueryAsync(It.IsAny<IDocumentSource>(), It.IsAny<string>(), It.IsAny<DiagramReportOptions>(), It.IsAny<CancellationToken>()))
                .Returns((IDocumentSource _, string _, DiagramReportOptions? _, CancellationToken token) => this.CancelAsync(token));

            Assert.Multiple(() =>
            {
                Assert.That(
                    () => this.handler.InvokeAsync(this.root.Parse(new[] { "list", path, "--no-logo" }), this.cancellation.Token),
                    Throws.InstanceOf<OperationCanceledException>());
                Assert.That(this.console.Output, Does.Contain("Cancelled."));

                if (isArchive)
                {
                    Assert.That(() => File.Delete(path), Throws.Nothing, "the archive is closed");
                }
            });
        }

        /// <summary>
        /// Cancels the run, and waits for the token the command passed on.
        /// </summary>
        private async Task<IReadOnlyList<Diagram>> CancelAsync(CancellationToken token)
        {
            this.cancellation.Cancel();
            await Task.Delay(TimeSpan.FromSeconds(30), token);

            return new List<Diagram>();
        }

        private string ZipModel(string name, string prefix)
        {
            var archive = Path.Combine(TestContext.CurrentContext.WorkDirectory, name);
            File.Delete(archive);

            using var zip = ZipFile.Open(archive, ZipArchiveMode.Create);
            zip.CreateEntryFromFile(this.model, prefix + "coffee-machine-demo.aird");
            zip.CreateEntryFromFile(Path.ChangeExtension(this.model, ".capella"), prefix + "coffee-machine-demo.capella");

            return archive;
        }
    }
}
