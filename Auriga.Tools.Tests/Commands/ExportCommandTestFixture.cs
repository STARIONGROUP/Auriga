// ------------------------------------------------------------------------------------------------
// <copyright file="ExportCommandTestFixture.cs" company="Starion Group S.A.">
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
    using System.Linq;
    using System.Threading;
    using System.Threading.Tasks;

    using Auriga.Reporting.Generators;
    using Auriga.Tools.Commands;
    using Auriga.Tools.Services;
    using Auriga.Xmi;
    using Auriga.Xmi.Sources;

    using Moq;

    using NUnit.Framework;

    /// <summary>
    /// Tests the export command against a mocked generator: that the parsed options arrive at the
    /// generator unchanged, that the version check runs, and that each way a user can be wrong ends
    /// in a reported failure rather than an exception.
    /// </summary>
    [TestFixture]
    public class ExportCommandTestFixture
    {
        private static readonly Exception[] UnreadableModels =
        {
            new InvalidModelException("the element 'a' cannot be contained in itself", "model.capella", "a"),
            new InsufficientExecutionStackException("the document 'model.capella' nests its elements too deep"),
        };

        private RootCommand root = null!;

        private Mock<IDiagramReportGenerator> generator = null!;

        private Mock<IVersionChecker> versionChecker = null!;

        private ExportCommand.Handler handler = null!;

        private RecordingConsole console = null!;

        private CancellationTokenSource cancellation = null!;

        private string model = string.Empty;

        private string output = string.Empty;

        [SetUp]
        public void SetUp()
        {
            this.cancellation = new CancellationTokenSource();
            this.model = Path.Combine(TestContext.CurrentContext.TestDirectory, "TestData", "coffee-machine-demo.aird");
            this.output = Path.Combine(TestContext.CurrentContext.WorkDirectory, "export-command");

            this.root = new RootCommand();
            this.root.Add(new ExportCommand());

            this.generator = new Mock<IDiagramReportGenerator>();
            this.versionChecker = new Mock<IVersionChecker>();

            this.generator
                .Setup(generator => generator.GenerateAsync(It.IsAny<FileInfo>(), It.IsAny<DirectoryInfo>(), It.IsAny<DiagramReportOptions>(), It.IsAny<IProgress<DiagramReportProgress>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<FileInfo> { new(this.model) });

            this.console = new RecordingConsole();
            this.handler = new ExportCommand.Handler(this.generator.Object, this.versionChecker.Object, this.console.Console);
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
                Assert.That(() => new ExportCommand.Handler(null!, this.versionChecker.Object, this.console.Console), Throws.ArgumentNullException);
                Assert.That(() => new ExportCommand.Handler(this.generator.Object, null!, this.console.Console), Throws.ArgumentNullException);
                Assert.That(() => new ExportCommand.Handler(this.generator.Object, this.versionChecker.Object, null!), Throws.ArgumentNullException);
                Assert.That(() => new ExportCommand(), Throws.Nothing);
            });
        }

        [Test]
        public async Task Verify_that_a_run_reaches_the_generator_and_returns_zero()
        {
            var result = await this.handler.InvokeAsync(this.Parse("--no-logo"), this.cancellation.Token);

            Assert.Multiple(() =>
            {
                Assert.That(result, Is.EqualTo(0));

                this.generator.Verify(
                    generator => generator.GenerateAsync(It.IsAny<FileInfo>(), It.IsAny<DirectoryInfo>(), It.IsAny<DiagramReportOptions>(), It.IsAny<IProgress<DiagramReportProgress>>(), It.IsAny<CancellationToken>()),
                    Times.Once);

                this.versionChecker.Verify(checker => checker.ExecuteAsync(It.IsAny<CancellationToken>()), Times.Once);
            });
        }

        [Test]
        public async Task Verify_that_the_options_arrive_at_the_generator_as_given()
        {
            DiagramReportOptions? captured = null;

            this.generator
                .Setup(generator => generator.GenerateAsync(It.IsAny<FileInfo>(), It.IsAny<DirectoryInfo>(), It.IsAny<DiagramReportOptions>(), It.IsAny<IProgress<DiagramReportProgress>>(), It.IsAny<CancellationToken>()))
                .Callback<FileInfo, DirectoryInfo, DiagramReportOptions?, IProgress<DiagramReportProgress>?, CancellationToken>((_, _, options, _, _) => captured = options)
                .ReturnsAsync(new List<FileInfo> { new(this.model) });

            await this.handler.InvokeAsync(
                this.Parse("--no-logo", "--format", "png,xlsx", "--dpi", "192", "--background", "#010203", "--quality", "55", "--name", "[SAB]*"),
                this.cancellation.Token);

            Assert.Multiple(() =>
            {
                Assert.That(captured, Is.Not.Null);
                Assert.That(captured!.Formats, Is.EqualTo(DiagramFormats.Png | DiagramFormats.Xlsx));
                Assert.That(captured.Raster.Scale, Is.EqualTo(2), "192 dpi is twice the nominal 96");
                Assert.That(captured.Raster.Quality, Is.EqualTo(55));
                Assert.That(captured.Raster.Background!.Value.ToHex(), Is.EqualTo("#010203"));
                Assert.That(captured.NameFilter, Is.EqualTo("[SAB]*"));
            });
        }

        [Test]
        public async Task Verify_that_scale_is_used_when_no_dpi_is_given()
        {
            DiagramReportOptions? captured = null;

            this.generator
                .Setup(generator => generator.GenerateAsync(It.IsAny<FileInfo>(), It.IsAny<DirectoryInfo>(), It.IsAny<DiagramReportOptions>(), It.IsAny<IProgress<DiagramReportProgress>>(), It.IsAny<CancellationToken>()))
                .Callback<FileInfo, DirectoryInfo, DiagramReportOptions?, IProgress<DiagramReportProgress>?, CancellationToken>((_, _, options, _, _) => captured = options)
                .ReturnsAsync(new List<FileInfo> { new(this.model) });

            await this.handler.InvokeAsync(this.Parse("--no-logo", "--scale", "3"), this.cancellation.Token);

            Assert.That(captured!.Raster.Scale, Is.EqualTo(3));
        }

        [Test]
        public async Task Verify_that_a_model_that_is_not_there_returns_minus_one_without_calling_the_generator()
        {
            var parsed = this.root.Parse(new[] { "export", Path.Combine(TestContext.CurrentContext.TestDirectory, "nope.aird"), "--no-logo" });

            var result = await this.handler.InvokeAsync(parsed, this.cancellation.Token);

            Assert.Multiple(() =>
            {
                Assert.That(result, Is.EqualTo(-1));
                Assert.That(this.console.Output, Does.Contain("That Capella model does not exist."));

                this.generator.Verify(
                    generator => generator.GenerateAsync(It.IsAny<FileInfo>(), It.IsAny<DirectoryInfo>(), It.IsAny<DiagramReportOptions>(), It.IsAny<IProgress<DiagramReportProgress>>(), It.IsAny<CancellationToken>()),
                    Times.Never);
            });
        }

        [Test]
        public async Task Verify_that_an_unusable_option_returns_minus_one()
        {
            // MultipleAsync, not Multiple: an async lambda passed to Multiple binds to the Action
            // overload, runs as async void and is never awaited, so nothing inside it can fail.
            await Assert.MultipleAsync(async () =>
            {
                Assert.That(await this.handler.InvokeAsync(this.Parse("--no-logo", "--format", "bmp"), this.cancellation.Token), Is.EqualTo(-1));
                Assert.That(await this.handler.InvokeAsync(this.Parse("--no-logo", "--background", "puce"), this.cancellation.Token), Is.EqualTo(-1));
            });
        }

        [Test]
        public async Task Verify_that_a_failing_generator_is_reported_rather_than_thrown()
        {
            this.generator
                .Setup(generator => generator.GenerateAsync(It.IsAny<FileInfo>(), It.IsAny<DirectoryInfo>(), It.IsAny<DiagramReportOptions>(), It.IsAny<IProgress<DiagramReportProgress>>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new IOException("the disk is full"));

            var result = await this.handler.InvokeAsync(this.Parse("--no-logo"), this.cancellation.Token);

            Assert.Multiple(() =>
            {
                Assert.That(result, Is.EqualTo(-1));
                Assert.That(this.console.Output, Does.Contain("The export could not complete.").And.Contain("the disk is full"));
            });
        }

        [Test]
        public async Task Verify_that_writing_nothing_is_not_a_failure()
        {
            this.generator
                .Setup(generator => generator.GenerateAsync(It.IsAny<FileInfo>(), It.IsAny<DirectoryInfo>(), It.IsAny<DiagramReportOptions>(), It.IsAny<IProgress<DiagramReportProgress>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<FileInfo>());

            var result = await this.handler.InvokeAsync(this.Parse("--no-logo", "--name", "matches nothing"), this.cancellation.Token);

            Assert.Multiple(() =>
            {
                Assert.That(result, Is.EqualTo(0), "a filter that admits nothing is a choice, not an error");
                Assert.That(this.console.Output, Does.Contain("Nothing matched, so nothing was written.").And.Contain("matches nothing"));
            });
        }

        /// <summary>
        /// Parses an export command line over the fixture's model and output directory.
        /// </summary>
        /// <param name="arguments">the arguments following the model</param>
        /// <returns>the parse result</returns>
        [Test]
        public async Task Verify_that_a_zip_model_is_exported_from_the_archive()
        {
            var archive = this.ZipModel("export-coffee.zip");
            IDocumentSource? captured = null;
            string? capturedPath = null;

            this.generator
                .Setup(generator => generator.GenerateAsync(It.IsAny<IDocumentSource>(), It.IsAny<string>(), It.IsAny<DirectoryInfo>(), It.IsAny<DiagramReportOptions>(), It.IsAny<IProgress<DiagramReportProgress>>(), It.IsAny<CancellationToken>()))
                .Callback<IDocumentSource, string, DirectoryInfo, DiagramReportOptions?, IProgress<DiagramReportProgress>?, CancellationToken>((source, path, _, _, _, _) =>
                {
                    captured = source;
                    capturedPath = path;
                })
                .ReturnsAsync(new List<FileInfo> { new(this.model) });

            var result = await this.handler.InvokeAsync(
                this.root.Parse(new[] { "export", archive, "--output", this.output, "--no-logo", "--entry", "coffee-machine/coffee-machine-demo.aird" }),
                this.cancellation.Token);

            Assert.Multiple(() =>
            {
                Assert.That(result, Is.EqualTo(0));
                Assert.That(captured, Is.TypeOf<ZipDocumentSource>());
                Assert.That(capturedPath, Is.EqualTo("coffee-machine/coffee-machine-demo.aird"));
                this.generator.Verify(
                    generator => generator.GenerateAsync(It.IsAny<FileInfo>(), It.IsAny<DirectoryInfo>(), It.IsAny<DiagramReportOptions>(), It.IsAny<IProgress<DiagramReportProgress>>(), It.IsAny<CancellationToken>()),
                    Times.Never);
            });
        }

        [Test]
        public async Task Verify_that_an_entry_for_a_model_that_is_not_a_zip_is_refused()
        {
            var result = await this.handler.InvokeAsync(this.Parse("--no-logo", "--entry", "x"), this.cancellation.Token);

            Assert.Multiple(() =>
            {
                Assert.That(result, Is.EqualTo(-1));
                Assert.That(this.console.Output, Does.Contain("--entry"));
                this.generator.Verify(
                    generator => generator.GenerateAsync(It.IsAny<FileInfo>(), It.IsAny<DirectoryInfo>(), It.IsAny<DiagramReportOptions>(), It.IsAny<IProgress<DiagramReportProgress>>(), It.IsAny<CancellationToken>()),
                    Times.Never);
                this.generator.Verify(
                    generator => generator.GenerateAsync(It.IsAny<IDocumentSource>(), It.IsAny<string>(), It.IsAny<DirectoryInfo>(), It.IsAny<DiagramReportOptions>(), It.IsAny<IProgress<DiagramReportProgress>>(), It.IsAny<CancellationToken>()),
                    Times.Never);
            });
        }

        [TestCaseSource(nameof(UnreadableModels))]
        public async Task Verify_that_a_model_that_breaks_a_rule_is_reported_as_a_problem(Exception exception)
        {
            this.generator
                .Setup(generator => generator.GenerateAsync(It.IsAny<FileInfo>(), It.IsAny<DirectoryInfo>(), It.IsAny<DiagramReportOptions>(), It.IsAny<IProgress<DiagramReportProgress>>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(exception);

            var result = await this.handler.InvokeAsync(this.Parse("--no-logo"), this.cancellation.Token);

            Assert.Multiple(() =>
            {
                Assert.That(result, Is.EqualTo(-1));
                Assert.That(this.console.Output, Does.Contain("The export could not complete."));
                Assert.That(this.console.Output, Does.Not.Contain(exception.GetType().Name));
            });
        }

        [Test]
        public async Task Verify_that_a_real_zip_model_exports_the_same_files_as_the_model_on_disk()
        {
            var archive = this.ZipModel("export-coffee-real.zip");
            var real = new ExportCommand.Handler(new DiagramReportGenerator(), this.versionChecker.Object, this.console.Console);
            var fromZip = Path.Combine(TestContext.CurrentContext.WorkDirectory, "export-command-zip");
            var fromDisk = Path.Combine(TestContext.CurrentContext.WorkDirectory, "export-command-disk");

            foreach (var directory in new[] { fromZip, fromDisk }.Where(Directory.Exists))
            {
                Directory.Delete(directory, recursive: true);
            }

            var zipResult = await real.InvokeAsync(this.root.Parse(new[] { "export", archive, "--output", fromZip, "--no-logo", "--format", "svg" }), this.cancellation.Token);
            var diskResult = await real.InvokeAsync(this.root.Parse(new[] { "export", this.model, "--output", fromDisk, "--no-logo", "--format", "svg" }), this.cancellation.Token);

            var zipFiles = Directory.GetFiles(fromZip).Select(Path.GetFileName).OrderBy(name => name, StringComparer.Ordinal).ToList();
            var diskFiles = Directory.GetFiles(fromDisk).Select(Path.GetFileName).OrderBy(name => name, StringComparer.Ordinal).ToList();

            Assert.Multiple(() =>
            {
                Assert.That(zipResult, Is.EqualTo(0));
                Assert.That(diskResult, Is.EqualTo(0));
                Assert.That(diskFiles, Is.Not.Empty);
                Assert.That(zipFiles, Is.EqualTo(diskFiles));
            });
        }

        [TestCase(false, TestName = "Verify_that_an_export_of_a_model_is_cancelled")]
        [TestCase(true, TestName = "Verify_that_an_export_of_a_zip_is_cancelled")]
        public void Verify_that_a_run_is_cancelled(bool isArchive)
        {
            var path = isArchive ? this.ZipModel("export-cancelled.zip") : this.model;

            this.generator
                .Setup(generator => generator.GenerateAsync(It.IsAny<FileInfo>(), It.IsAny<DirectoryInfo>(), It.IsAny<DiagramReportOptions>(), It.IsAny<IProgress<DiagramReportProgress>>(), It.IsAny<CancellationToken>()))
                .Returns((FileInfo _, DirectoryInfo _, DiagramReportOptions? _, IProgress<DiagramReportProgress>? _, CancellationToken token) => this.CancelAsync(token));
            this.generator
                .Setup(generator => generator.GenerateAsync(It.IsAny<IDocumentSource>(), It.IsAny<string>(), It.IsAny<DirectoryInfo>(), It.IsAny<DiagramReportOptions>(), It.IsAny<IProgress<DiagramReportProgress>>(), It.IsAny<CancellationToken>()))
                .Returns((IDocumentSource _, string _, DirectoryInfo _, DiagramReportOptions? _, IProgress<DiagramReportProgress>? _, CancellationToken token) => this.CancelAsync(token));

            Assert.Multiple(() =>
            {
                Assert.That(
                    () => this.handler.InvokeAsync(this.root.Parse(new[] { "export", path, "--output", this.output, "--no-logo" }), this.cancellation.Token),
                    Throws.InstanceOf<OperationCanceledException>());
                Assert.That(this.console.Output, Does.Contain("Cancelled — the pictures written so far are in place."));

                if (isArchive)
                {
                    Assert.That(() => File.Delete(path), Throws.Nothing, "the archive is closed");
                }
            });
        }

        /// <summary>
        /// Cancels the run, and waits for the token the command passed on.
        /// </summary>
        private async Task<IReadOnlyList<FileInfo>> CancelAsync(CancellationToken token)
        {
            this.cancellation.Cancel();
            await Task.Delay(TimeSpan.FromSeconds(30), token);

            return new List<FileInfo>();
        }

        private string ZipModel(string name)
        {
            var archive = Path.Combine(TestContext.CurrentContext.WorkDirectory, name);
            File.Delete(archive);

            using var zip = ZipFile.Open(archive, ZipArchiveMode.Create);
            zip.CreateEntryFromFile(this.model, "coffee-machine/coffee-machine-demo.aird");
            zip.CreateEntryFromFile(Path.ChangeExtension(this.model, ".capella"), "coffee-machine/coffee-machine-demo.capella");

            return archive;
        }

        private ParseResult Parse(params string[] arguments)
        {
            var line = new List<string> { "export", this.model, "--output", this.output };
            line.AddRange(arguments);

            return this.root.Parse(line.ToArray());
        }
    }
}
