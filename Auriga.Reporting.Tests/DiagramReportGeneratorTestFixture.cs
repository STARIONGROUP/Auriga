// ------------------------------------------------------------------------------------------------
// <copyright file="DiagramReportGeneratorTestFixture.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Reporting.Tests
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;

    using Auriga.Reporting.Drawing;
    using Auriga.Reporting.Generators;
    using Auriga.Reporting.Model;
    using Auriga.Xmi;

    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Logging.Abstractions;

    using NUnit.Framework;

    /// <summary>
    /// Tests the one call a consumer makes: that it loads a model and writes the formats asked for,
    /// that the name filter narrows what is written, that a workbook is produced only when the
    /// model holds tables, and that a run which could write nothing is refused rather than
    /// silently doing nothing.
    /// </summary>
    /// <remarks>
    /// That the generator resolves a model's own artwork against the model's directory is covered
    /// end to end by <see cref="SvgProjectExportTestFixture"/>, which runs it over the four fixture
    /// models — one of which serves an actor glyph from its own project folder.
    /// </remarks>
    [TestFixture]
    public class DiagramReportGeneratorTestFixture
    {
        private DiagramReportGenerator generator = null!;

        private FileInfo coffeeMachine = null!;

        private FileInfo fragmented = null!;

        [OneTimeSetUp]
        public void SetUp()
        {
            this.generator = new DiagramReportGenerator(NullLoggerFactory.Instance);
            this.coffeeMachine = new FileInfo(Path.Combine(TestContext.CurrentContext.TestDirectory, "TestData", "coffee-machine-demo.aird"));
            this.fragmented = new FileInfo(Path.Combine(TestContext.CurrentContext.TestDirectory, "TestData", "fragmented-sysmodel", "sysmodel.aird"));
        }

        [Test]
        public void Verify_that_the_generator_guards_its_arguments()
        {
            Assert.Multiple(() =>
            {
                Assert.That(() => new DiagramReportGenerator(null!), Throws.ArgumentNullException);
                Assert.That(() => new DiagramReportGenerator(null!, reporting => { }), Throws.ArgumentNullException);
                Assert.That(() => this.generator.Generate(null!, Output("guards")), Throws.ArgumentNullException);
                Assert.That(() => this.generator.Generate(this.coffeeMachine, null!), Throws.ArgumentNullException);
                Assert.That(() => this.generator.Query(null!), Throws.ArgumentNullException);
                Assert.That(() => DiagramReportGenerator.FileNameOf(null!), Throws.ArgumentNullException);

                Assert.That(
                    () => this.generator.Generate(this.coffeeMachine, Output("guards"), new DiagramReportOptions { Formats = DiagramFormats.None }),
                    Throws.ArgumentException,
                    "a run that would write nothing is a mistake, not an empty run");

                Assert.That(() => new DiagramReportOptions { Raster = null! }, Throws.ArgumentNullException);
            });
        }

        [Test]
        public void Verify_that_the_defaults_write_an_svg_and_a_png_of_every_representation()
        {
            var output = Output("defaults");

            var written = this.generator.Generate(this.coffeeMachine, output);
            var representations = this.generator.Query(this.coffeeMachine);

            Assert.Multiple(() =>
            {
                Assert.That(representations, Has.Count.EqualTo(6), "four diagrams and two sequence diagrams");
                Assert.That(written, Has.Count.EqualTo(12));
                Assert.That(written.Count(file => file.Extension == ".svg"), Is.EqualTo(6));
                Assert.That(written.Count(file => file.Extension == ".png"), Is.EqualTo(6));
                Assert.That(written, Has.All.Matches<FileInfo>(file => file.Exists && file.Length > 0));
                Assert.That(output.Exists, Is.True, "the output directory is created when absent");
            });
        }

        [Test]
        public void Verify_that_the_requested_formats_are_the_ones_written()
        {
            var written = this.generator.Generate(
                this.coffeeMachine,
                Output("jpeg-only"),
                new DiagramReportOptions { Formats = DiagramFormats.Jpeg, NameFilter = "*make coffee*" });

            Assert.Multiple(() =>
            {
                Assert.That(written, Is.Not.Empty);
                Assert.That(written, Has.All.Matches<FileInfo>(file => file.Extension == ".jpg"));
                Assert.That(File.ReadAllBytes(written[0].FullName).Take(3), Is.EqualTo(new byte[] { 0xFF, 0xD8, 0xFF }));
            });
        }

        [Test]
        public void Verify_that_the_name_filter_narrows_what_is_written()
        {
            var all = this.generator.Query(this.coffeeMachine);
            var filtered = this.generator.Query(this.coffeeMachine, new DiagramReportOptions { NameFilter = "[ES]*" });

            var written = this.generator.Generate(
                this.coffeeMachine,
                Output("filtered"),
                new DiagramReportOptions { Formats = DiagramFormats.Svg, NameFilter = "[ES]*" });

            Assert.Multiple(() =>
            {
                Assert.That(filtered, Is.Not.Empty);
                Assert.That(filtered.Count, Is.LessThan(all.Count), "the filter admits fewer than everything");
                Assert.That(filtered, Has.All.Matches<Diagram>(diagram => diagram.Name!.StartsWith("[ES]", StringComparison.Ordinal)));
                Assert.That(written, Has.Count.EqualTo(filtered.Count));
            });
        }

        [Test]
        public void Verify_that_a_substituted_service_is_used_in_the_report()
        {
            var runs = 0;
            var substituting = new DiagramReportGenerator(
                NullLoggerFactory.Instance,
                reporting =>
                {
                    runs++;
                    reporting.UsingTextMetrics(new FixedTextMetrics());
                });

            var options = new DiagramReportOptions { Formats = DiagramFormats.Svg, NameFilter = "*make coffee*" };
            var written = substituting.Generate(this.coffeeMachine, Output("substituted"), options);
            var again = substituting.Generate(this.coffeeMachine, Output("substituted-again"), options);
            var listed = substituting.Query(this.coffeeMachine, options);

            Assert.Multiple(() =>
            {
                Assert.That(written, Is.Not.Empty);
                Assert.That(written, Has.All.Matches<FileInfo>(file => File.ReadAllText(file.FullName).Contains(FixedTextMetrics.Line)));
                Assert.That(again.Select(file => File.ReadAllText(file.FullName)), Is.EqualTo(written.Select(file => File.ReadAllText(file.FullName))));
                Assert.That(listed, Has.Count.EqualTo(written.Count));
                Assert.That(runs, Is.EqualTo(3), "every run has a scope of its own to configure, a query too");
            });
        }

        [Test]
        public void Verify_that_what_the_caller_registers_replaces_what_the_generator_registers()
        {
            using var own = new RecordingLoggerFactory();
            using var supplied = new RecordingLoggerFactory();
            var substituting = new DiagramReportGenerator(own, reporting => reporting.WithLogger(supplied), reading => reading.WithLogger(supplied));

            substituting.Generate(this.coffeeMachine, Output("replaced"), new DiagramReportOptions { Formats = DiagramFormats.Svg });

            Assert.Multiple(() =>
            {
                Assert.That(own.Categories, Is.EqualTo(new[] { typeof(DiagramReportGenerator).FullName }), "only the generator itself still uses its own factory");
                Assert.That(supplied.Categories, Does.Contain(typeof(SvgExporter).FullName), "the reporting scope");
                Assert.That(supplied.Categories, Does.Contain(typeof(AirdModelLoader).FullName), "and the reader scope");
            });
        }

        [Test]
        public void Verify_that_a_filter_matching_nothing_writes_nothing()
        {
            var written = this.generator.Generate(
                this.coffeeMachine,
                Output("no-match"),
                new DiagramReportOptions { NameFilter = "there is no such diagram" });

            Assert.That(written, Is.Empty);
        }

        [Test]
        public void Verify_that_a_workbook_is_written_only_for_a_model_that_holds_tables()
        {
            var withTables = this.generator.Generate(
                this.fragmented,
                Output("tables"),
                new DiagramReportOptions { Formats = DiagramFormats.Xlsx });

            var withoutTables = this.generator.Generate(
                this.coffeeMachine,
                Output("no-tables"),
                new DiagramReportOptions { Formats = DiagramFormats.Xlsx });

            Assert.Multiple(() =>
            {
                Assert.That(withTables, Has.Count.EqualTo(1), "one workbook, a worksheet per table");
                Assert.That(withTables[0].Name, Is.EqualTo("tables.xlsx"));
                Assert.That(withTables[0].Length, Is.GreaterThan(0));

                Assert.That(withoutTables, Is.Empty, "a model with no table has no workbook to write");
            });
        }

        [Test]
        public void Verify_that_the_file_name_is_the_diagram_name_disambiguated_by_its_uid()
        {
            // Every character Windows rejects, so the assertion pins the same answer on a Linux
            // runner, where Path.GetInvalidFileNameChars would object to only the slash.
            var named = new Diagram("_abc123", new List<Box>(), new List<Edge>(), null, null) { Name = "A<b>c:d\"e/f\\g|h?i*j" };
            var unnamed = new Diagram("_def456", new List<Box>(), new List<Edge>(), null, null);

            Assert.Multiple(() =>
            {
                Assert.That(DiagramReportGenerator.FileNameOf(named), Is.EqualTo("A_b_c_d_e_f_g_h_i_j (abc123)"));
                Assert.That(DiagramReportGenerator.FileNameOf(unnamed), Is.EqualTo("def456"), "the uid alone when no descriptor named it");
            });
        }

        [Test]
        public void Verify_that_the_scale_reaches_the_raster()
        {
            var single = this.generator.Generate(
                this.coffeeMachine,
                Output("scale-1"),
                new DiagramReportOptions { Formats = DiagramFormats.Png, NameFilter = "*make coffee*" });

            var doubled = this.generator.Generate(
                this.coffeeMachine,
                Output("scale-2"),
                new DiagramReportOptions { Formats = DiagramFormats.Png, NameFilter = "*make coffee*", Raster = new RasterOptions { Scale = 2 } });

            Assert.That(doubled[0].Length, Is.GreaterThan(single[0].Length), "twice the size is more pixels, and more bytes");
        }

        /// <summary>
        /// A per-test output directory under the work directory.
        /// </summary>
        /// <param name="name">the test's own folder</param>
        /// <returns>the directory</returns>
        private static DirectoryInfo Output(string name)
        {
            return new DirectoryInfo(Path.Combine(TestContext.CurrentContext.WorkDirectory, "generator", name));
        }

        /// <summary>
        /// An <see cref="ITextMetrics"/> that splits every text into the same two lines, so a test can
        /// find them in what was written.
        /// </summary>
        private sealed class FixedTextMetrics : ITextMetrics
        {
            /// <summary>
            /// The first line of every text.
            /// </summary>
            internal const string Line = "substituted line";

            /// <inheritdoc/>
            public double Width(string? text, double points, bool bold = false)
            {
                return 50;
            }

            /// <inheritdoc/>
            public double LineHeight(double points)
            {
                return 2 * points;
            }

            /// <inheritdoc/>
            public double MiddleToBaseline(double points)
            {
                return points;
            }

            /// <inheritdoc/>
            public IReadOnlyList<string> Wrap(string text, double width, double points, bool bold = false, double height = double.PositiveInfinity)
            {
                return new[] { Line, "second" };
            }
        }

        /// <summary>
        /// An <see cref="ILoggerFactory"/> that records which services asked it for a logger.
        /// </summary>
        private sealed class RecordingLoggerFactory : ILoggerFactory
        {
            /// <summary>
            /// Gets the categories of the loggers that were created.
            /// </summary>
            internal List<string> Categories { get; } = new();

            /// <inheritdoc/>
            public ILogger CreateLogger(string categoryName)
            {
                this.Categories.Add(categoryName);

                return NullLogger.Instance;
            }

            /// <inheritdoc/>
            public void AddProvider(ILoggerProvider provider)
            {
                // The factory only records.
            }

            /// <inheritdoc/>
            public void Dispose()
            {
                // The factory holds nothing.
            }
        }
    }
}
