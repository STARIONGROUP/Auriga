// ------------------------------------------------------------------------------------------------
// <copyright file="ImageMetricsTestFixture.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Reporting.Tests
{
    using System;
    using System.Linq;
    using System.Text;

    using Auriga.Reporting.Drawing;
    using Auriga.Reporting.Icons;

    using Microsoft.Extensions.Logging.Abstractions;

    using NUnit.Framework;

    using SkiaSharp;

    /// <summary>
    /// Tests the sizes <see cref="ImageMetrics"/> reads from images, both the vendored ones and small
    /// hand-made files of each format.
    /// </summary>
    [TestFixture]
    public class ImageMetricsTestFixture
    {
        [TestCase("Actor.svg", 75, 66)]
        [TestCase("Capability.svg", 73, 49)]
        [TestCase("ControlNode_And.svg", 61, 60)]
        [TestCase("SystemActor.svg", 100, 88)]
        [TestCase("initialState.svg", 24, 21)]
        public void Verify_that_vendored_artwork_is_measured_in_whole_pixels(string fileName, int width, int height)
        {
            var metrics = new ImageMetrics(new CapellaIconRegistry(NullLoggerFactory.Instance));

            Assert.That(metrics.Size($"/org.polarsys.capella.core.sirius.analysis/description/images/{fileName}"), Is.EqualTo((width, height)));
        }

        [TestCase("width='30' height='20'", 30, 20)]
        [TestCase("width='30.5px' height='20.4px'", 31, 20)]
        [TestCase("width='25.4mm' height='5.08cm'", 96, 192)]
        [TestCase("width='1in' height='72pt'", 96, 96)]
        [TestCase("width='6pc' height='96'", 96, 96)]
        [TestCase("width='100%' height='50%'", 40, 10, Description = "a relative size gives way to the viewBox")]
        [TestCase("width='3em' height='nonsense'", 40, 10)]
        [TestCase("", 40, 10)]
        public void Verify_that_the_size_of_an_svg_is_converted_to_pixels(string attributes, int width, int height)
        {
            Assert.That(SizeOfSvg($"<!DOCTYPE svg PUBLIC '-//W3C//DTD SVG 1.1//EN' 'http://example.invalid/svg.dtd'><svg xmlns='http://www.w3.org/2000/svg' viewBox='1,2 40\n10' {attributes}/>"), Is.EqualTo((width, height)));
        }

        [TestCase("<svg width='30' height='20'/>", Description = "without a viewBox an image fills any box")]
        [TestCase("<svg viewBox='0 0 40'/>")]
        [TestCase("<svg viewBox='0 0 0 0'/>")]
        [TestCase("<svg viewBox='0 0 40 10'")]
        [TestCase("")]
        public void Verify_that_an_svg_without_proportions_has_no_size(string svg)
        {
            Assert.That(SizeOfSvg(svg), Is.Null);
        }

        [Test]
        public void Verify_that_raster_images_are_measured()
        {
            var png = new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0, 0, 0, 13, 0x49, 0x48, 0x44, 0x52, 0, 0, 1, 2, 0, 0, 0, 7 };
            var gif = new byte[] { 0x47, 0x49, 0x46, 0x38, 0x39, 0x61, 2, 1, 7, 0 };

            // A comment and a Huffman table come before the frame header.
            var jpeg = new byte[] { 0xFF, 0xD8, 0xFF, 0xFE, 0, 4, 1, 2, 0xFF, 0xC4, 0, 3, 1, 0xFF, 0xC2, 0, 11, 8, 0, 7, 1, 2 };

            Assert.Multiple(() =>
            {
                Assert.That(Size("image/png", png), Is.EqualTo((258, 7)));
                Assert.That(Size("image/gif", gif), Is.EqualTo((258, 7)));
                Assert.That(Size("image/jpeg", jpeg), Is.EqualTo((258, 7)));
                Assert.That(Size("image/png", png.Take(20).ToArray()), Is.Null, "a file that is cut off");
                Assert.That(Size("image/jpeg", jpeg.Take(8).ToArray()), Is.Null);
                Assert.That(Size("image/bmp", new byte[] { 0x42, 0x4D, 0, 0 }), Is.Null, "a format that is not read");
                Assert.That(Size("image/png", Array.Empty<byte>()), Is.Null);
            });
        }

        [Test]
        public void Verify_that_an_image_that_cannot_be_read_has_no_size()
        {
            Assert.Multiple(() =>
            {
                Assert.That(new ImageMetrics(new FixedIconRegistry(null)).Size("unknown.svg"), Is.Null);
                Assert.That(new ImageMetrics(new FixedIconRegistry("data:image/svg+xml;base64,***")).Size("damaged.svg"), Is.Null);
                Assert.That(new ImageMetrics(new FixedIconRegistry("data:image/svg+xml,%3Csvg/%3E")).Size("escaped.svg"), Is.Null);
                Assert.That(new ImageMetrics(new FixedIconRegistry("unused")).Size(string.Empty), Is.Null);
            });
        }

        [Test]
        public void Verify_that_an_image_is_read_once()
        {
            var registry = new FixedIconRegistry(null);
            var metrics = new ImageMetrics(registry);

            metrics.Size("image.svg");
            metrics.Size("image.svg");

            Assert.That(registry.Requests, Is.EqualTo(1));
        }

        [Test]
        public void Verify_that_the_transparent_part_of_an_svg_is_known()
        {
            var metrics = Metrics("image/svg+xml", Encoding.UTF8.GetBytes("<svg xmlns='http://www.w3.org/2000/svg' viewBox='10 10 40 20'><rect x='30' y='10' width='20' height='10' fill='red'/></svg>"));

            Assert.Multiple(() =>
            {
                Assert.That(metrics.IsTransparent("image", 0.75, 0.25), Is.False, "the rectangle fills the top right quarter");
                Assert.That(metrics.IsTransparent("image", 0.25, 0.25), Is.True);
                Assert.That(metrics.IsTransparent("image", 0.75, 0.75), Is.True);
                Assert.That(metrics.IsTransparent("image", 1, 0.25), Is.True, "outside the image");
                Assert.That(metrics.IsTransparent("image", 0.75, -0.1), Is.True);
            });
        }

        [Test]
        public void Verify_that_the_transparent_part_of_a_raster_image_is_known()
        {
            using var bitmap = new SKBitmap(20, 10);
            bitmap.Erase(SKColors.Transparent);
            bitmap.SetPixel(3, 4, SKColors.Black);
            using var png = bitmap.Encode(SKEncodedImageFormat.Png, 100);

            var metrics = Metrics("image/png", png.ToArray());

            Assert.Multiple(() =>
            {
                Assert.That(metrics.IsTransparent("image", 3.5 / 20, 4.5 / 10), Is.False);
                Assert.That(metrics.IsTransparent("image", 4.5 / 20, 4.5 / 10), Is.True);
            });
        }

        [Test]
        public void Verify_that_an_image_that_cannot_be_drawn_is_not_transparent()
        {
            var header = new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0, 0, 0, 13, 0x49, 0x48, 0x44, 0x52, 0, 0, 1, 2, 0, 0, 0, 7 };

            Assert.Multiple(() =>
            {
                Assert.That(new ImageMetrics(new FixedIconRegistry(null)).IsTransparent("unknown.svg", 0.5, 0.5), Is.False);
                Assert.That(Metrics("image/png", header).IsTransparent("image", 0.5, 0.5), Is.False, "a header without pixels");
                Assert.That(Metrics("image/svg+xml", Encoding.UTF8.GetBytes("<svg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 40 20'><rect")).IsTransparent("image", 0.5, 0.5), Is.False, "a file that is cut off");
            });
        }

        private static ImageMetrics Metrics(string mediaType, byte[] content)
        {
            return new ImageMetrics(new FixedIconRegistry($"data:{mediaType};base64,{Convert.ToBase64String(content)}"));
        }

        private static (int Width, int Height)? SizeOfSvg(string svg)
        {
            return Size("image/svg+xml", Encoding.UTF8.GetBytes(svg));
        }

        private static (int Width, int Height)? Size(string mediaType, byte[] content)
        {
            return Metrics(mediaType, content).Size("image");
        }

        /// <summary>
        /// An icon registry that serves the same image for every path.
        /// </summary>
        private sealed class FixedIconRegistry : IIconRegistry
        {
            private readonly string? uri;

            public FixedIconRegistry(string? uri)
            {
                this.uri = uri;
            }

            /// <summary>
            /// Gets the number of times an image was requested.
            /// </summary>
            public int Requests { get; private set; }

            public string? Resolve(string imagePath)
            {
                this.Requests++;
                return this.uri;
            }
        }
    }
}
