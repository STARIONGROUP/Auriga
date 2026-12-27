// ------------------------------------------------------------------------------------------------
// <copyright file="UntrustedImageTestFixture.cs" company="Starion Group S.A.">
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
    using System.Net;
    using System.Net.Sockets;
    using System.Text;

    using Auriga.Reporting.Drawing;
    using Auriga.Reporting.Icons;

    using Microsoft.Extensions.Logging.Abstractions;

    using NUnit.Framework;

    using SkiaSharp;

    /// <summary>
    /// Verifies that the images a model carries, which need not be trusted, reach nothing outside the
    /// project: no other files, no web addresses, and no large amounts of memory.
    /// </summary>
    [TestFixture]
    public class UntrustedImageTestFixture : ReportingTestFixtureBase
    {
        private string directory = null!;

        private string project = null!;

        private TcpListener listener = null!;

        [SetUp]
        public void SetUp()
        {
            this.directory = Path.Combine(Path.GetTempPath(), "auriga-untrusted-" + Guid.NewGuid().ToString("N"));
            this.project = Path.Combine(this.directory, "workspace", "project");
            Directory.CreateDirectory(this.project);

            File.WriteAllText(Path.Combine(this.directory, "secret.svg"), Svg("<rect id='r' width='20' height='20' fill='red'/>"));
            File.WriteAllText(Path.Combine(this.project, "own.svg"), Svg("<rect width='20' height='20' fill='blue'/>"));

            this.listener = new TcpListener(IPAddress.Loopback, 0);
            this.listener.Start();
        }

        [TearDown]
        public void TearDown()
        {
            this.listener.Stop();
            Directory.Delete(this.directory, recursive: true);
        }

        [Test]
        public void Verify_that_an_image_outside_the_project_is_not_read()
        {
            var registry = new WorkspaceImageRegistry(this.project, NullLoggerFactory.Instance);
            var secret = Path.Combine(this.directory, "secret.svg").Replace('\\', '/');

            Assert.Multiple(() =>
            {
                Assert.That(registry.Resolve("project/own.svg"), Is.Not.Null);
                Assert.That(registry.Resolve("project/images/../own.svg"), Is.Not.Null, "a path that stays inside the project");
                Assert.That(registry.Resolve("project/../../secret.svg"), Is.Null);
                Assert.That(registry.Resolve("../../secret.svg"), Is.Null);
                Assert.That(registry.Resolve("..\\..\\secret.svg"), Is.Null);
                Assert.That(registry.Resolve("project/" + secret), Is.Null, "an absolute path");
                Assert.That(registry.Resolve("project//" + secret), Is.Null);
            });
        }

        [TestCase("<image width='20' height='20' href='{0}/secret.svg'/>")]
        [TestCase("<use href='{0}/secret.svg#r'/>")]
        public void Verify_that_an_svg_does_not_show_another_file(string content)
        {
            var svg = Svg(string.Format(content, new Uri(this.directory).AbsoluteUri));

            Assert.Multiple(() =>
            {
                Assert.That(this.Pixel(svg), Is.Not.EqualTo(SKColors.Red));
                Assert.That(this.Pixel(Svg(Embedded(svg))), Is.Not.EqualTo(SKColors.Red), "as an image in a diagram");
            });
        }

        [TestCase("<image width='20' height='20' href='{0}/image'/>")]
        [TestCase("<use href='{0}/use.svg#r'/>")]
        [TestCase("<filter id='f'><feImage href='{0}/filter'/></filter><rect width='20' height='20' filter='url(#f)'/>")]
        [TestCase("<style>@import url('{0}/style');</style><rect width='20' height='20'/>")]
        public void Verify_that_an_svg_does_not_open_a_web_address(string content)
        {
            var svg = Svg(string.Format(content, $"http://127.0.0.1:{((IPEndPoint)this.listener.LocalEndpoint).Port}"));

            this.Pixel(svg);
            this.Pixel(Svg(Embedded(svg)));
            new ImageMetrics(new FixedImage(svg)).IsTransparent("image", 0.5, 0.5);

            Assert.That(this.listener.Pending(), Is.False, "nothing connected");
        }

        [Test]
        public void Verify_that_an_embedded_image_is_drawn()
        {
            var svg = Svg(Embedded(Svg(Embedded(Svg("<rect width='20' height='20' fill='blue'/>")))));

            Assert.Multiple(() =>
            {
                Assert.That(this.Pixel(svg), Is.EqualTo(SKColors.Blue));
                Assert.That(new ImageMetrics(new FixedImage(svg)).IsTransparent("image", 0.5, 0.5), Is.False);
            });
        }

        [TestCase("50000")]
        [TestCase("3000000000")]
        public void Verify_that_the_visible_part_of_a_huge_svg_is_found(string size)
        {
            var svg = $"<svg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 {size} {size}'><rect width='50%' height='50%'/></svg>";
            var metrics = new ImageMetrics(new FixedImage(svg));

            Assert.Multiple(() =>
            {
                Assert.That(metrics.IsTransparent("image", 0.25, 0.25), Is.False);
                Assert.That(metrics.IsTransparent("image", 0.75, 0.75), Is.True);
            });
        }

        [Test]
        public void Verify_that_a_huge_raster_image_is_not_decoded()
        {
            // The header of a PNG of 30,000 by 30,000 pixels. Its size is read, and nothing else.
            var header = new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0, 0, 0, 13, 0x49, 0x48, 0x44, 0x52, 0, 0, 0x75, 0x30, 0, 0, 0x75, 0x30, 8, 6, 0, 0, 0, 0x37, 0xC4, 0xB8, 0x31, 0, 0, 0, 0, 0x49, 0x44, 0x41, 0x54 };
            var metrics = new ImageMetrics(new FixedImage(header, "image/png"));

            Assert.Multiple(() =>
            {
                Assert.That(metrics.Size("image"), Is.EqualTo(((int, int)?)(30000, 30000)));
                Assert.That(metrics.IsTransparent("image", 0.5, 0.5), Is.False);
            });
        }

        private static string Svg(string content)
        {
            return "<svg xmlns='http://www.w3.org/2000/svg' width='20' height='20' viewBox='0 0 20 20'>" + content + "</svg>";
        }

        private static string Embedded(string svg)
        {
            return "<image width='20' height='20' href='data:image/svg+xml;base64," + Convert.ToBase64String(Encoding.UTF8.GetBytes(svg)) + "'/>";
        }

        private SKColor Pixel(string svg)
        {
            using var bitmap = SKBitmap.Decode(this.RasterExporter.Export(svg, RasterFormat.Png));

            return bitmap.GetPixel(10, 10);
        }

        private sealed class FixedImage : IIconRegistry
        {
            private readonly string uri;

            public FixedImage(string svg)
                : this(Encoding.UTF8.GetBytes(svg), "image/svg+xml")
            {
            }

            public FixedImage(byte[] content, string mediaType)
            {
                this.uri = $"data:{mediaType};base64,{Convert.ToBase64String(content)}";
            }

            public string? Resolve(string imagePath)
            {
                return this.uri;
            }
        }
    }
}
