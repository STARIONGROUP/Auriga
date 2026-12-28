// ------------------------------------------------------------------------------------------------
// <copyright file="DiagramReportCancellationTestFixture.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Reporting.Tests.Generators
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.IO.Compression;
    using System.Linq;
    using System.Threading;
    using System.Threading.Tasks;

    using Auriga.Core;
    using Auriga.Reporting.Builders;
    using Auriga.Reporting.Drawing;
    using Auriga.Reporting.Generators;
    using Auriga.Reporting.Model;
    using Auriga.Xmi;
    using Auriga.Xmi.Sources;

    using Microsoft.Extensions.Logging.Abstractions;

    using Moq;

    using NUnit.Framework;

    using SiriusDiagramModel = Auriga.Diagram.Diagram;
    using SiriusTable = Auriga.Diagram.Table;

    /// <summary>
    /// Checks that an asynchronous run gives the same result as a synchronous one, and that it can be cancelled
    /// while the model is loaded, while the diagrams are built and while the files are written.
    /// </summary>
    [TestFixture]
    public class DiagramReportCancellationTestFixture
    {
        private static readonly DiagramReportOptions AllFormats = new DiagramReportOptions
        {
            Formats = DiagramFormats.Svg | DiagramFormats.Png | DiagramFormats.Jpeg | DiagramFormats.Xlsx,
        };

        private readonly DiagramReportGenerator generator = new DiagramReportGenerator();

        private CancellationTokenSource cancellation = new CancellationTokenSource();

        private DirectoryInfo output = null!;

        [SetUp]
        public void SetUp()
        {
            this.cancellation = new CancellationTokenSource();
            this.output = new DirectoryInfo(Path.Combine(TestContext.CurrentContext.WorkDirectory, "cancellation", TestContext.CurrentContext.Test.ID));

            if (this.output.Exists)
            {
                this.output.Delete(recursive: true);
            }
        }

        [TearDown]
        public void TearDown()
        {
            this.cancellation.Dispose();

            if (Directory.Exists(this.output.FullName))
            {
                // This fails when a run left a file open.
                Directory.Delete(this.output.FullName, recursive: true);
            }
        }

        [Test]
        public async Task Verify_that_an_asynchronous_run_writes_the_same_files()
        {
            var aird = new FileInfo(TestDataPath("fragmented-sysmodel", "sysmodel.aird"));
            var options = new DiagramReportOptions { Formats = AllFormats.Formats, NameFilter = "*[SAB]*" };
            using var zip = ZipProject(aird);
            var source = new ZipDocumentSource(zip);

            var expected = this.generator.Generate(aird, this.output.CreateSubdirectory("sync"), options);
            var fromDisk = await this.generator.GenerateAsync(aird, this.output.CreateSubdirectory("async"), options);
            var fromZip = await this.generator.GenerateAsync(source, "/", this.output.CreateSubdirectory("zip"), options);

            Assert.Multiple(() =>
            {
                Assert.That(expected.Select(file => file.Extension).Distinct(), Has.Exactly(4).Items);
                AssertSameFiles(fromDisk, expected);
                AssertSameFiles(fromZip, expected);
            });
        }

        [Test]
        public async Task Verify_that_an_asynchronous_query_lists_the_same_representations()
        {
            var aird = new FileInfo(TestDataPath("coffee-machine-demo.aird"));
            using var zip = ZipProject(aird);
            var options = new DiagramReportOptions { NameFilter = "*coffee*" };

            var expected = this.generator.Query(aird, options).Select(diagram => (diagram.Identifier, diagram.Name)).ToList();
            var fromDisk = await this.generator.QueryAsync(aird, options);
            var fromZip = await this.generator.QueryAsync(new ZipDocumentSource(zip), "/", options);

            Assert.Multiple(() =>
            {
                Assert.That(expected, Is.Not.Empty);
                Assert.That(fromDisk.Select(diagram => (diagram.Identifier, diagram.Name)), Is.EqualTo(expected));
                Assert.That(fromZip.Select(diagram => (diagram.Identifier, diagram.Name)), Is.EqualTo(expected));
            });
        }

        [Test]
        public void Verify_that_a_run_that_is_cancelled_before_it_starts_writes_nothing()
        {
            this.cancellation.Cancel();
            var aird = new FileInfo(TestDataPath("coffee-machine-demo.aird"));

            Assert.Multiple(() =>
            {
                Assert.That(() => this.generator.GenerateAsync(aird, this.output, cancellationToken: this.cancellation.Token), Throws.InstanceOf<OperationCanceledException>());
                Assert.That(() => this.generator.QueryAsync(aird, cancellationToken: this.cancellation.Token), Throws.InstanceOf<OperationCanceledException>());
                Assert.That(Directory.Exists(this.output.FullName), Is.False);
            });
        }

        [TestCase(DiagramReportStage.Loading)]
        [TestCase(DiagramReportStage.Building)]
        public void Verify_that_a_run_that_is_cancelled_before_it_writes_leaves_no_folder(DiagramReportStage stage)
        {
            var stages = new List<DiagramReportStage>();
            var progress = new CallbackProgress(report =>
            {
                stages.Add(report.Stage);

                if (report.Stage == stage)
                {
                    this.cancellation.Cancel();
                }
            });

            Assert.Multiple(() =>
            {
                Assert.That(
                    () => this.generator.GenerateAsync(new FileInfo(TestDataPath("coffee-machine-demo.aird")), this.output, progress: progress, cancellationToken: this.cancellation.Token),
                    Throws.InstanceOf<OperationCanceledException>());
                Assert.That(stages.Last(), Is.EqualTo(stage));
                Assert.That(Directory.Exists(this.output.FullName), Is.False);
            });
        }

        [Test]
        public void Verify_that_a_run_is_cancelled_while_the_model_is_loaded([Values] bool isExport, [Values] bool isFromSource)
        {
            var builds = 0;
            var cancelled = new DiagramReportGenerator(NullLoggerFactory.Instance, _ => builds++, _ => this.cancellation.Cancel());

            Assert.Multiple(() =>
            {
                Assert.That(() => this.RunAsync(cancelled, isExport, isFromSource), Throws.InstanceOf<OperationCanceledException>());
                Assert.That(builds, Is.Zero, "nothing is composed to build the diagrams with");
                Assert.That(Directory.Exists(this.output.FullName), Is.False);
            });
        }

        [Test]
        public void Verify_that_a_run_is_cancelled_while_the_diagrams_are_built([Values] bool isExport, [Values] bool isFromSource)
        {
            var measured = 0;
            var metrics = new CallbackTextMetrics(() => measured++);
            var cancelled = new DiagramReportGenerator(NullLoggerFactory.Instance, reporting =>
            {
                reporting.UsingTextMetrics(metrics);
                this.cancellation.Cancel();
            });

            Assert.Multiple(() =>
            {
                Assert.That(() => this.RunAsync(cancelled, isExport, isFromSource), Throws.InstanceOf<OperationCanceledException>());
                Assert.That(measured, Is.Zero, "no diagram is built");
                Assert.That(Directory.Exists(this.output.FullName), Is.False);
            });
        }

        [Test]
        public void Verify_that_a_run_is_cancelled_between_two_files_of_a_diagram()
        {
            var aird = new FileInfo(TestDataPath("coffee-machine-demo.aird"));
            var expected = this.generator.Generate(aird, this.output.CreateSubdirectory("all"));
            var directory = this.output.CreateSubdirectory("cancelled");
            var isWriting = false;
            var progress = new CallbackProgress(report => isWriting = report.Stage == DiagramReportStage.Writing);
            var metrics = new CallbackTextMetrics(() =>
            {
                if (isWriting)
                {
                    this.cancellation.Cancel();
                }
            });

            var cancelled = new DiagramReportGenerator(NullLoggerFactory.Instance, reporting => reporting.UsingTextMetrics(metrics));

            Assert.That(() => cancelled.GenerateAsync(aird, directory, progress: progress, cancellationToken: this.cancellation.Token), Throws.InstanceOf<OperationCanceledException>());

            AssertSameFiles(directory.GetFiles(), expected.Take(1).ToList());
        }

        [Test]
        public void Verify_that_a_cancelled_run_of_a_model_without_diagrams_leaves_no_folder()
        {
            var aird = new FileInfo(Path.Combine(TestContext.CurrentContext.WorkDirectory, "without-diagrams.aird"));
            File.WriteAllText(aird.FullName, "<viewpoint:DAnalysis xmlns:viewpoint=\"http://www.eclipse.org/sirius/1.1.0\" uid=\"a\"/>");
            var progress = new CallbackProgress(report =>
            {
                if (report.Stage == DiagramReportStage.Building)
                {
                    this.cancellation.Cancel();
                }
            });

            Assert.Multiple(() =>
            {
                Assert.That(() => this.generator.GenerateAsync(aird, this.output, progress: progress, cancellationToken: this.cancellation.Token), Throws.InstanceOf<OperationCanceledException>());
                Assert.That(Directory.Exists(this.output.FullName), Is.False);
            });
        }

        [TestCase(0, 0)]
        [TestCase(1, 3)]
        [TestCase(2, 6)]
        public void Verify_that_the_files_that_were_written_before_the_cancel_are_complete(int completed, int files)
        {
            var aird = new FileInfo(TestDataPath("coffee-machine-demo.aird"));
            var expected = this.generator.Generate(aird, this.output.CreateSubdirectory("all"), AllFormats);
            var cancelled = this.output.CreateSubdirectory("cancelled");

            Assert.That(() => this.generator.GenerateAsync(aird, cancelled, AllFormats, this.CancelWhenWritten(completed), this.cancellation.Token), Throws.InstanceOf<OperationCanceledException>());

            AssertSameFiles(cancelled.GetFiles().OrderBy(file => file.Name, StringComparer.Ordinal).ToList(), expected.Take(files).OrderBy(file => file.Name, StringComparer.Ordinal).ToList());
        }

        [Test]
        public void Verify_that_no_workbook_is_written_after_a_cancel()
        {
            var aird = new FileInfo(TestDataPath("fragmented-sysmodel", "sysmodel.aird"));
            var options = new DiagramReportOptions { Formats = DiagramFormats.Svg | DiagramFormats.Xlsx, NameFilter = "*[SAB]*" };
            var count = this.generator.Query(aird, options).Count;

            Assert.That(() => this.generator.GenerateAsync(aird, this.output, options, this.CancelWhenWritten(count), this.cancellation.Token), Throws.InstanceOf<OperationCanceledException>());
            Assert.That(this.output.GetFiles().Select(file => file.Extension), Has.Exactly(count).EqualTo(".svg").And.None.EqualTo(".xlsx"));
        }

        [Test]
        public void Verify_that_the_building_stops_between_two_representations()
        {
            var elements = XmiReaderBuilder.Create().BuildAirdModelLoader().Load(TestDataPath("coffee-machine-demo.aird")).Elements.Values.ToList();
            var nodes = new Mock<INodeDiagramBuilder>();
            var sequences = new Mock<ISequenceDiagramBuilder>();
            var built = 0;
            nodes.Setup(mock => mock.Build(It.IsAny<SiriusDiagramModel.IDDiagram>(), It.IsAny<string>())).Returns(Build);
            sequences.Setup(mock => mock.Build(It.IsAny<SiriusDiagramModel.IDDiagram>(), It.IsAny<string>())).Returns(Build);

            var builder = new DiagramBuilder(nodes.Object, sequences.Object, new Mock<ITableBuilder>().Object, NullLoggerFactory.Instance);

            Assert.Multiple(() =>
            {
                Assert.That(() => builder.BuildAll(elements, this.cancellation.Token), Throws.InstanceOf<OperationCanceledException>());
                Assert.That(built, Is.EqualTo(2));
                Assert.That(() => builder.BuildAll(null!, CancellationToken.None), Throws.ArgumentNullException);
            });

            Diagram Build()
            {
                if (++built == 2)
                {
                    this.cancellation.Cancel();
                }

                return null!;
            }
        }

        [Test]
        public void Verify_that_the_building_stops_between_two_tables()
        {
            var tables = new Mock<ITableBuilder>();
            tables.Setup(mock => mock.Build(It.IsAny<SiriusTable.IDTable>(), It.IsAny<string>()))
                .Returns(() =>
                {
                    this.cancellation.Cancel();

                    return null!;
                });

            var builder = new DiagramBuilder(new Mock<INodeDiagramBuilder>().Object, new Mock<ISequenceDiagramBuilder>().Object, tables.Object, NullLoggerFactory.Instance);
            var elements = new List<IAurigaElement> { new SiriusTable.DTable { Id = "t1" }, new SiriusTable.DTable { Id = "t2" } };

            Assert.That(() => builder.BuildAll(elements, this.cancellation.Token), Throws.InstanceOf<OperationCanceledException>());
            tables.Verify(mock => mock.Build(It.IsAny<SiriusTable.IDTable>(), It.IsAny<string>()), Times.Once);
        }

        [Test]
        public void Verify_that_the_asynchronous_methods_check_their_arguments()
        {
            var aird = new FileInfo(TestDataPath("coffee-machine-demo.aird"));
            var source = FileSystemDocumentSource.Instance;
            var nothing = new DiagramReportOptions { Formats = DiagramFormats.None };

            Assert.Multiple(() =>
            {
                Assert.That(() => this.generator.GenerateAsync(null!, this.output), Throws.ArgumentNullException);
                Assert.That(() => this.generator.GenerateAsync(aird, null!), Throws.ArgumentNullException);
                Assert.That(() => this.generator.GenerateAsync(aird, this.output, nothing), Throws.ArgumentException);
                Assert.That(() => this.generator.GenerateAsync(null!, "/", this.output), Throws.ArgumentNullException);
                Assert.That(() => this.generator.GenerateAsync(source, null!, this.output), Throws.ArgumentNullException);
                Assert.That(() => this.generator.QueryAsync(null!), Throws.ArgumentNullException);
                Assert.That(() => this.generator.QueryAsync(null!, "/"), Throws.ArgumentNullException);
                Assert.That(() => this.generator.QueryAsync(source, null!), Throws.ArgumentNullException);
            });
        }

        [Test]
        public async Task Verify_that_implementations_without_the_new_methods_run_synchronously()
        {
            var report = new Mock<IDiagramReportGenerator> { CallBase = true };
            var builder = new Mock<IDiagramBuilder> { CallBase = true };
            var aird = new FileInfo("a.aird");
            var source = FileSystemDocumentSource.Instance;
            var files = new List<FileInfo>();
            var diagrams = new List<Diagram>();
            var elements = new List<IAurigaElement>();
            var progress = this.CancelWhenWritten(0);

            report.Setup(mock => mock.Generate(aird, this.output, AllFormats, progress)).Returns(files);
            report.Setup(mock => mock.Generate(source, "a", this.output, AllFormats, progress)).Returns(files);
            report.Setup(mock => mock.Query(aird, AllFormats)).Returns(diagrams);
            report.Setup(mock => mock.Query(source, "a", AllFormats)).Returns(diagrams);
            builder.Setup(mock => mock.BuildAll(elements)).Returns(diagrams);

            Assert.That(await report.Object.GenerateAsync(aird, this.output, AllFormats, progress), Is.SameAs(files));
            Assert.That(await report.Object.GenerateAsync(source, "a", this.output, AllFormats, progress), Is.SameAs(files));
            Assert.That(await report.Object.QueryAsync(aird, AllFormats), Is.SameAs(diagrams));
            Assert.That(await report.Object.QueryAsync(source, "a", AllFormats), Is.SameAs(diagrams));
            Assert.That(builder.Object.BuildAll(elements, CancellationToken.None), Is.SameAs(diagrams));

            this.cancellation.Cancel();
            var token = this.cancellation.Token;

            Assert.Multiple(() =>
            {
                Assert.That(() => report.Object.GenerateAsync(aird, this.output, AllFormats, null, token), Throws.InstanceOf<OperationCanceledException>());
                Assert.That(() => report.Object.GenerateAsync(source, "a", this.output, AllFormats, null, token), Throws.InstanceOf<OperationCanceledException>());
                Assert.That(() => report.Object.QueryAsync(aird, AllFormats, token), Throws.InstanceOf<OperationCanceledException>());
                Assert.That(() => report.Object.QueryAsync(source, "a", AllFormats, token), Throws.InstanceOf<OperationCanceledException>());
                Assert.That(() => builder.Object.BuildAll(elements, token), Throws.InstanceOf<OperationCanceledException>());
            });
        }

        /// <summary>
        /// Exports or lists the diagrams of a model, given as a file or as a path in a source.
        /// </summary>
        private Task RunAsync(DiagramReportGenerator reportGenerator, bool isExport, bool isFromSource)
        {
            var aird = new FileInfo(TestDataPath("coffee-machine-demo.aird"));
            var source = FileSystemDocumentSource.Instance;
            var token = this.cancellation.Token;

            return (isExport, isFromSource) switch
            {
                (true, false) => reportGenerator.GenerateAsync(aird, this.output, cancellationToken: token),
                (true, true) => reportGenerator.GenerateAsync(source, aird.FullName, this.output, cancellationToken: token),
                (false, false) => reportGenerator.QueryAsync(aird, cancellationToken: token),
                (false, true) => reportGenerator.QueryAsync(source, aird.FullName, cancellationToken: token),
            };
        }

        /// <summary>
        /// Cancels the run once a number of representations is written.
        /// </summary>
        private CallbackProgress CancelWhenWritten(int completed)
        {
            return new CallbackProgress(report =>
            {
                if (report.Stage == DiagramReportStage.Writing && report.Completed == completed)
                {
                    this.cancellation.Cancel();
                }
            });
        }

        /// <summary>
        /// Compares the names and the contents of files. A workbook has the time it was made in it, so only its
        /// name is compared.
        /// </summary>
        private static void AssertSameFiles(IReadOnlyList<FileInfo> actual, IReadOnlyList<FileInfo> expected)
        {
            Assert.That(actual.Select(file => file.Name), Is.EqualTo(expected.Select(file => file.Name)));

            foreach (var (first, second) in actual.Zip(expected).Where(pair => pair.First.Extension != ".xlsx"))
            {
                Assert.That(File.ReadAllBytes(first.FullName).AsSpan().SequenceEqual(File.ReadAllBytes(second.FullName)), Is.True, first.FullName);
            }
        }

        /// <summary>
        /// Zips the files of the project of an <c>.aird</c> file.
        /// </summary>
        private static ZipArchive ZipProject(FileInfo aird)
        {
            var stream = new MemoryStream();
            var root = aird.Directory!.FullName;
            var name = Path.GetFileNameWithoutExtension(aird.Name);

            using (var zip = new ZipArchive(stream, ZipArchiveMode.Create, leaveOpen: true))
            {
                var files = Directory.EnumerateFiles(root, "*", SearchOption.AllDirectories)
                    .Where(file => Path.GetFileNameWithoutExtension(file) == name || Path.GetExtension(file).EndsWith("fragment", StringComparison.Ordinal));

                foreach (var file in files)
                {
                    zip.CreateEntryFromFile(file, Path.GetRelativePath(root, file).Replace('\\', '/'), CompressionLevel.Fastest);
                }
            }

            stream.Position = 0;

            return new ZipArchive(stream, ZipArchiveMode.Read);
        }

        private static string TestDataPath(params string[] names) => Path.Combine(names.Prepend("TestData").Prepend(TestContext.CurrentContext.TestDirectory).ToArray());

        /// <summary>
        /// Handles a report at once, on the thread that sends it.
        /// </summary>
        private sealed class CallbackProgress : IProgress<DiagramReportProgress>
        {
            private readonly Action<DiagramReportProgress> callback;

            public CallbackProgress(Action<DiagramReportProgress> callback)
            {
                this.callback = callback;
            }

            public void Report(DiagramReportProgress value) => this.callback(value);
        }

        /// <summary>
        /// Measures text as the default does, and tells when it is asked to.
        /// </summary>
        private sealed class CallbackTextMetrics : ITextMetrics
        {
            private readonly TextMetrics inner = new TextMetrics();

            private readonly Action callback;

            public CallbackTextMetrics(Action callback)
            {
                this.callback = callback;
            }

            public double Width(string? text, double points, bool bold = false)
            {
                this.callback();

                return this.inner.Width(text, points, bold);
            }

            public double LineHeight(double points)
            {
                this.callback();

                return this.inner.LineHeight(points);
            }

            public double MiddleToBaseline(double points)
            {
                this.callback();

                return this.inner.MiddleToBaseline(points);
            }

            public IReadOnlyList<string> Wrap(string text, double width, double points, bool bold = false, double height = double.PositiveInfinity)
            {
                this.callback();

                return this.inner.Wrap(text, width, points, bold, height);
            }
        }
    }
}
