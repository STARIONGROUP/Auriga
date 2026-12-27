// ------------------------------------------------------------------------------------------------
// <copyright file="DiagramReportGeneratorSourceTestFixture.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Reporting.Tests.Generators
{
    using System;
    using System.IO;
    using System.IO.Compression;
    using System.Linq;

    using Auriga.Reporting.Drawing;
    using Auriga.Reporting.Generators;
    using Auriga.Xmi.Sources;

    using NUnit.Framework;

    /// <summary>
    /// Checks that the generator gives the same diagrams for a project read from a zip archive as for
    /// the same project read from disk.
    /// </summary>
    [TestFixture]
    public class DiagramReportGeneratorSourceTestFixture
    {
        private readonly DiagramReportGenerator generator = new();

        private DirectoryInfo work = null!;

        [SetUp]
        public void SetUp()
        {
            this.work = new DirectoryInfo(Path.Combine(TestContext.CurrentContext.WorkDirectory, "source-exports", TestContext.CurrentContext.Test.ID));

            if (this.work.Exists)
            {
                this.work.Delete(recursive: true);
            }
        }

        [Test]
        public void Verify_that_a_model_exports_the_same_svg_from_a_zip_as_from_disk()
        {
            var testData = Path.Combine(TestContext.CurrentContext.TestDirectory, "TestData");
            var options = new DiagramReportOptions { Formats = DiagramFormats.Svg };

            var fromDisk = this.generator.Generate(new FileInfo(Path.Combine(testData, "coffee-machine-demo.aird")), this.work.CreateSubdirectory("disk"), options);

            using var archive = Zip(
                ("coffee-machine/coffee-machine-demo.aird", Path.Combine(testData, "coffee-machine-demo.aird")),
                ("coffee-machine/coffee-machine-demo.capella", Path.Combine(testData, "coffee-machine-demo.capella")));
            var fromZip = this.generator.Generate(new ZipDocumentSource(archive), "/", this.work.CreateSubdirectory("zip"), options);

            Assert.That(fromDisk, Is.Not.Empty);
            Assert.That(fromZip.Select(file => file.Name), Is.EqualTo(fromDisk.Select(file => file.Name)));

            Assert.Multiple(() =>
            {
                foreach (var (zip, disk) in fromZip.Zip(fromDisk))
                {
                    Assert.That(File.ReadAllText(zip.FullName), Is.EqualTo(File.ReadAllText(disk.FullName)), zip.Name);
                }
            });
        }

        [Test]
        public void Verify_that_the_images_of_a_project_are_read_from_the_zip()
        {
            const string Model = "In-Flight Entertainment System";

            var testData = Path.Combine(TestContext.CurrentContext.TestDirectory, "TestData");
            var options = new DiagramReportOptions { Formats = DiagramFormats.Svg, NameFilter = "[OEBD] Operational Entities and Actors" };

            var fromDisk = this.generator.Generate(new FileInfo(Path.Combine(testData, Model + ".aird")), this.work.CreateSubdirectory("disk"), options).Single();

            // The project is in a folder of the workspace, which the loader finds by itself. The size of
            // the actor in this diagram comes from the image as well.
            using var archive = Zip(
                ($"workspace/project/{Model}.aird", Path.Combine(testData, Model + ".aird")),
                ($"workspace/project/{Model}.capella", Path.Combine(testData, Model + ".capella")),
                ("workspace/project/images/Operator.svg", Path.Combine(testData, "images", "Operator.svg")));
            var fromZip = this.generator.Generate(new ZipDocumentSource(archive), "/", this.work.CreateSubdirectory("zip"), options).Single();

            var image = Convert.ToBase64String(File.ReadAllBytes(Path.Combine(testData, "images", "Operator.svg")));

            Assert.Multiple(() =>
            {
                Assert.That(File.ReadAllText(fromZip.FullName).Contains(image, StringComparison.Ordinal), Is.True, "the image of the project is in the diagram");
                Assert.That(File.ReadAllText(fromZip.FullName) == File.ReadAllText(fromDisk.FullName), Is.True, "the diagram is the same as from disk");
            });
        }

        [Test]
        public void Verify_that_a_project_of_a_zipped_workspace_lists_the_same_diagrams_as_from_disk()
        {
            var workspace = Path.Combine(TestContext.CurrentContext.TestDirectory, "TestData", "aida-split-models");
            var fromDisk = this.generator.Query(new FileInfo(Path.Combine(workspace, "AIDA")));

            using var archive = ZipFolder(workspace);
            var fromZip = this.generator.Query(new ZipDocumentSource(archive), "/AIDA");

            Assert.That(fromDisk, Is.Not.Empty);
            Assert.That(fromZip.Select(diagram => diagram.Identifier), Is.EqualTo(fromDisk.Select(diagram => diagram.Identifier)));
        }

        [Test]
        public void Verify_that_a_zipped_workspace_of_independent_projects_is_reported_with_its_candidates()
        {
            using var archive = ZipFolder(Path.Combine(TestContext.CurrentContext.TestDirectory, "TestData", "aida-split-models"));

            Assert.That(
                () => this.generator.Query(new ZipDocumentSource(archive), "/"),
                Throws.TypeOf<InvalidDataException>().With.Message.Contains("AIDA/AIDA.capella").And.Message.Contains("AIDA_payload/AIDA_payload.capella"));
        }

        [Test]
        public void Verify_that_the_source_overloads_check_their_arguments()
        {
            using var archive = Zip();
            var source = new ZipDocumentSource(archive);

            Assert.Multiple(() =>
            {
                Assert.That(() => this.generator.Generate(null!, "/", this.work), Throws.ArgumentNullException);
                Assert.That(() => this.generator.Generate(source, null!, this.work), Throws.ArgumentNullException);
                Assert.That(() => this.generator.Generate(source, "/", null!), Throws.ArgumentNullException);
                Assert.That(() => this.generator.Query(null!, "/"), Throws.ArgumentNullException);
                Assert.That(() => this.generator.Query(source, null!), Throws.ArgumentNullException);
                Assert.That(() => this.generator.Query(source, "/"), Throws.TypeOf<FileNotFoundException>());
            });
        }

        private static ZipArchive ZipFolder(string folder)
        {
            return Zip(Directory.EnumerateFiles(folder, "*", SearchOption.AllDirectories)
                .Select(file => (Path.GetRelativePath(folder, file).Replace(Path.DirectorySeparatorChar, '/'), file))
                .ToArray());
        }

        private static ZipArchive Zip(params (string Name, string File)[] entries)
        {
            var stream = new MemoryStream();

            using (var archive = new ZipArchive(stream, ZipArchiveMode.Create, leaveOpen: true))
            {
                foreach (var (name, file) in entries)
                {
                    archive.CreateEntryFromFile(file, name);
                }
            }

            stream.Position = 0;
            return new ZipArchive(stream, ZipArchiveMode.Read);
        }
    }
}
