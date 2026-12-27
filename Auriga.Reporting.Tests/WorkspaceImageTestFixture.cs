// ------------------------------------------------------------------------------------------------
// <copyright file="WorkspaceImageTestFixture.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Reporting.Tests
{
    using System;
    using System.IO;
    using System.IO.Compression;
    using System.Linq;
    using System.Text;
    using System.Xml.Linq;

    using Auriga.Reporting;
    using Auriga.Reporting.Builders;
    using Auriga.Reporting.Drawing;
    using Auriga.Reporting.Icons;
    using Auriga.Reporting.Model;

    using Auriga.Xmi;
    using Auriga.Xmi.Sources;

    using Microsoft.Extensions.Logging.Abstractions;

    using NUnit.Framework;

    /// <summary>
    /// The project-local workspace-image tests: a <c>WorkspaceImage</c> whose path
    /// points inside the model project (e.g. <c>In-Flight Entertainment System/images/Operator.svg</c>)
    /// is served from the file beside the loaded <c>.aird</c> by a <see cref="WorkspaceImageRegistry"/>,
    /// composed after the vendored <see cref="CapellaIconRegistry"/>. Verified against the In-Flight
    /// <c>[SC] System Actors</c>, whose Ground Operator carries a custom image.
    /// </summary>
    [TestFixture]
    public class WorkspaceImageTestFixture : ReportingTestFixtureBase
    {
        private const string SystemActorsScUid = "_LzrP8LclEd6PZMYM-Vvo5g";

        private const string OperatorPath = "In-Flight Entertainment System/images/Operator.svg";

        private static readonly XNamespace Svg = "http://www.w3.org/2000/svg";

        private static string ProjectRoot => Path.Combine(TestContext.CurrentContext.TestDirectory, "TestData");

        [Test]
        public void Verify_that_a_project_local_image_resolves_from_the_project_root()
        {
            var registry = new WorkspaceImageRegistry(ProjectRoot, NullLoggerFactory.Instance);

            Assert.Multiple(() =>
            {
                Assert.That(() => new WorkspaceImageRegistry(string.Empty, NullLoggerFactory.Instance), Throws.ArgumentException);
                Assert.That(() => new WorkspaceImageRegistry(ProjectRoot, null!), Throws.ArgumentNullException);
                Assert.That(registry.Resolve(OperatorPath), Does.StartWith("data:image/svg+xml;base64,"), "the project-name-prefixed path resolves against the root");
                Assert.That(registry.Resolve("images/Operator.svg"), Does.StartWith("data:image/svg+xml;base64,"), "the un-prefixed path resolves too");
                Assert.That(registry.Resolve("In-Flight Entertainment System/images/NoSuchImage.png"), Is.Null, "an unknown file resolves to null");
                Assert.That(registry.Resolve(string.Empty), Is.Null);
            });
        }

        [Test]
        public void Verify_that_a_project_local_image_resolves_from_an_archive()
        {
            using var stream = new MemoryStream();

            using (var writer = new ZipArchive(stream, ZipArchiveMode.Create, leaveOpen: true))
            {
                AddEntry(writer, "project/images/Operator.svg", "<svg/>");
                AddEntry(writer, "project/images/Photo.PNG", "png");
                AddEntry(writer, "other/images/Secret.svg", "<svg/>");
            }

            using var archive = new ZipArchive(stream, ZipArchiveMode.Read);
            var source = new ZipDocumentSource(archive);
            var registry = new WorkspaceImageRegistry(source, "/project", NullLoggerFactory.Instance);

            Assert.Multiple(() =>
            {
                Assert.That(() => new WorkspaceImageRegistry(null!, "/project", NullLoggerFactory.Instance), Throws.ArgumentNullException);
                Assert.That(() => new WorkspaceImageRegistry(source, string.Empty, NullLoggerFactory.Instance), Throws.ArgumentException);
                Assert.That(() => new WorkspaceImageRegistry(source, "/project", null!), Throws.ArgumentNullException);
                Assert.That(registry.Resolve(OperatorPath), Is.EqualTo("data:image/svg+xml;base64," + Convert.ToBase64String(Encoding.UTF8.GetBytes("<svg/>"))));
                Assert.That(registry.Resolve("images/Photo.PNG"), Is.EqualTo("data:image/png;base64," + Convert.ToBase64String(Encoding.UTF8.GetBytes("png"))));
                Assert.That(registry.Resolve("images/Secret.svg"), Is.Null, "an image of another project");
                Assert.That(registry.Resolve("../../../project/images/Operator.svg"), Is.Null, "a path outside the archive");
            });
        }

        [Test]
        public void Verify_that_the_composite_serves_plugin_and_project_images_and_falls_through()
        {
            var registry = new CompositeIconRegistry(new CapellaIconRegistry(NullLoggerFactory.Instance), new WorkspaceImageRegistry(ProjectRoot, NullLoggerFactory.Instance));

            Assert.Multiple(() =>
            {
                Assert.That(() => new CompositeIconRegistry(null!), Throws.ArgumentNullException);
                Assert.That(() => new CapellaIconRegistry(null!), Throws.ArgumentNullException);
                Assert.That(registry.Resolve("/org.polarsys.capella.core.sirius.analysis/description/images/Actor.svg"), Does.StartWith("data:image/svg+xml;base64,"), "vendored plugin artwork still serves");
                Assert.That(registry.Resolve(OperatorPath), Does.StartWith("data:image/svg+xml;base64,"), "a project-local image falls through to the workspace source");
                Assert.That(registry.Resolve("Some Project/images/NotVendored.png"), Is.Null, "an image no registry knows resolves to null");
            });
        }

        [Test]
        public void Verify_that_project_images_add_to_the_vendored_set_and_yield_to_a_substituted_registry()
        {
            const string VendoredActor = "/org.polarsys.capella.core.sirius.analysis/description/images/Actor.svg";

            using var layered = ReportingBuilder.Create().UsingProjectImages(ProjectRoot);
            using var substituted = ReportingBuilder.Create()
                .UsingProjectImages(ProjectRoot)
                .UsingIconRegistry(new CapellaIconRegistry(NullLoggerFactory.Instance));

            var layeredRegistry = layered.Resolve<IIconRegistry>();
            var substitutedRegistry = substituted.Resolve<IIconRegistry>();

            Assert.Multiple(() =>
            {
                Assert.That(layeredRegistry.Resolve(VendoredActor), Is.Not.Null, "the vendored set still serves its own artwork");
                Assert.That(layeredRegistry.Resolve(OperatorPath), Is.Not.Null, "and the project images are chained onto it, not swapped in for it");
                Assert.That(substitutedRegistry.Resolve(OperatorPath), Is.Null, "a substituted registry replaces the whole chain, project images included");
            });
        }

        [Test]
        public void Verify_that_the_ground_operator_renders_as_its_project_image()
        {
            var path = Path.Combine(ProjectRoot, "In-Flight Entertainment System.aird");
            using var scope = XmiReaderBuilder.Create();
            var result = scope.BuildAirdModelLoader().Load(path);
            var diagram = this.DiagramBuilder.BuildAll(result.Elements.Values).Single(candidate => candidate.Identifier == SystemActorsScUid);

            var operatorBox = diagram.QueryAllBoxes().Single(box => box.Style.Resolved.ImagePath == OperatorPath);

            using var reportingScope = ReportingBuilder.Create().UsingProjectImages(ProjectRoot);
            var composed = reportingScope.BuildSvgExporter();
            var group = XDocument.Parse(composed.Export(diagram)).Descendants(Svg + "g").Single(g => (string?)g.Attribute("id") == operatorBox.Identifier);
            var image = group.Element(Svg + "image");

            // With only the vendored registry the project image is unknown, so the box degrades to
            // its outline; the workspace registry serves the file beside the .aird.
            var plainGroup = XDocument.Parse(this.SvgExporter.Export(diagram)).Descendants(Svg + "g").Single(g => (string?)g.Attribute("id") == operatorBox.Identifier);

            Assert.Multiple(() =>
            {
                Assert.That(image, Is.Not.Null, "the Ground Operator renders as its image");
                Assert.That((string?)image!.Attribute("href"), Does.StartWith("data:image/svg+xml;base64,"));
                Assert.That((string?)image.Attribute("width"), Is.EqualTo((operatorBox.Width ?? 0).ToString(System.Globalization.CultureInfo.InvariantCulture)), "the image is sized to its box");
                Assert.That(plainGroup.Element(Svg + "image"), Is.Null, "without the workspace registry the project image is a placeholder outline");
            });
        }

        private static void AddEntry(ZipArchive archive, string name, string content)
        {
            using var writer = new StreamWriter(archive.CreateEntry(name).Open());
            writer.Write(content);
        }
    }
}
