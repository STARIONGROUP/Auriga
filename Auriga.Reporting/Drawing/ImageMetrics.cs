// ------------------------------------------------------------------------------------------------
// <copyright file="ImageMetrics.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Reporting.Drawing
{
    using System;
    using System.Collections.Concurrent;
    using System.Globalization;
    using System.IO;
    using System.Linq;
    using System.Xml;

    using Auriga.Reporting.Icons;

    using SkiaSharp;

    using Svg.Skia;

    /// <summary>
    /// The default <see cref="IImageMetrics"/>: reads the size from the start of the image that the
    /// <see cref="IIconRegistry"/> serves, which is an SVG, PNG, GIF or JPEG file. What it measures is
    /// cached per instance.
    /// </summary>
    public sealed class ImageMetrics : IImageMetrics
    {
        /// <summary>
        /// The text between the media type of a <c>data:</c> URI and its content.
        /// </summary>
        private const string Base64Marker = ";base64,";

        /// <summary>
        /// The number of pixels in an inch.
        /// </summary>
        private const double PixelsPerInch = 96;

        /// <summary>
        /// The most pixels an image is drawn with in each direction, to find its transparent part. A
        /// larger image is scaled down.
        /// </summary>
        private const int MaxDrawnLength = 1000;

        /// <summary>
        /// The most pixels a PNG, GIF or JPEG image may have to be drawn. A small file can hold an image
        /// that takes gigabytes of memory.
        /// </summary>
        private const long MaxDecodedPixels = 50_000_000;

        /// <summary>
        /// The registry that serves the images.
        /// </summary>
        private readonly IIconRegistry iconRegistry;

        /// <summary>
        /// The sizes (or <c>null</c> for images without one), by requested path.
        /// </summary>
        private readonly ConcurrentDictionary<string, (int Width, int Height)?> cache = new(StringComparer.OrdinalIgnoreCase);

        /// <summary>
        /// The width and height an image is drawn with and, for each of those pixels, row by row, whether
        /// it is transparent (or <c>null</c> for images that cannot be drawn), by requested path.
        /// </summary>
        private readonly ConcurrentDictionary<string, (int Width, int Height, bool[] Pixels)?> transparency = new(StringComparer.OrdinalIgnoreCase);

        /// <summary>
        /// Initializes a new instance of the <see cref="ImageMetrics"/> class.
        /// </summary>
        /// <param name="iconRegistry">the registry that serves the images</param>
        /// <exception cref="ArgumentNullException">the icon registry is null</exception>
        public ImageMetrics(IIconRegistry iconRegistry)
        {
            this.iconRegistry = iconRegistry ?? throw new ArgumentNullException(nameof(iconRegistry));
        }

        /// <summary>
        /// The size of an image that is not scaled.
        /// </summary>
        /// <param name="imagePath">the persisted workspace-image path</param>
        /// <returns>
        /// the width and height, in whole pixels, or <c>null</c> when the registry does not serve the
        /// image, when it cannot be read, or when it is an SVG without a <c>viewBox</c>
        /// </returns>
        public (int Width, int Height)? Size(string imagePath)
        {
            return string.IsNullOrEmpty(imagePath) ? null : this.cache.GetOrAdd(imagePath, this.Measure);
        }

        /// <summary>
        /// Whether nothing is visible at a position in an image.
        /// </summary>
        /// <param name="imagePath">the persisted workspace-image path</param>
        /// <param name="x">the horizontal position, from 0 at the left to 1 at the right</param>
        /// <param name="y">the vertical position, from 0 at the top to 1 at the bottom</param>
        /// <returns>
        /// true when the image is transparent there; false when the image has no size, or when it
        /// cannot be drawn because Skia's native library is not there
        /// </returns>
        public bool IsTransparent(string imagePath, double x, double y)
        {
            if (this.Size(imagePath) is not { } size
                || this.transparency.GetOrAdd(imagePath, path => this.Draw(path, Math.Min(size.Width, MaxDrawnLength), Math.Min(size.Height, MaxDrawnLength))) is not { } drawn)
            {
                return false;
            }

            var column = (int)Math.Floor(x * drawn.Width);
            var row = (int)Math.Floor(y * drawn.Height);

            return column < 0 || column >= drawn.Width || row < 0 || row >= drawn.Height || drawn.Pixels[(row * drawn.Width) + column];
        }

        /// <summary>
        /// Draws an image that is not in the cache, to find its transparent pixels.
        /// </summary>
        /// <param name="imagePath">the persisted workspace-image path</param>
        /// <param name="width">the width to draw it with</param>
        /// <param name="height">the height to draw it with</param>
        /// <returns>the size and whether each pixel is transparent, or <c>null</c> when the image cannot be drawn</returns>
        private (int Width, int Height, bool[] Pixels)? Draw(string imagePath, int width, int height)
        {
            var uri = this.iconRegistry.Resolve(imagePath)!;
            var content = Convert.FromBase64String(uri.Substring(uri.IndexOf(Base64Marker, StringComparison.OrdinalIgnoreCase) + Base64Marker.Length));

            try
            {
                using var bitmap = new SKBitmap(new SKImageInfo(width, height, SKColorType.Rgba8888, SKAlphaType.Premul));
                using var canvas = new SKCanvas(bitmap);
                canvas.Clear(SKColors.Transparent);

                if (uri.StartsWith("data:image/svg", StringComparison.OrdinalIgnoreCase))
                {
                    using var stream = new MemoryStream(content);
                    using var svg = new SKSvg();

                    if (svg.LoadWithoutExternalResources(stream) is not { CullRect: { Width: > 0, Height: > 0 } bounds } picture)
                    {
                        return null;
                    }

                    canvas.Scale(width / bounds.Width, height / bounds.Height);
                    canvas.Translate(-bounds.Left, -bounds.Top);
                    canvas.DrawPicture(picture);
                }
                else
                {
                    using var data = SKData.CreateCopy(content);
                    using var codec = SKCodec.Create(data);
                    using var image = codec == null || (long)codec.Info.Width * codec.Info.Height > MaxDecodedPixels ? null : SKBitmap.Decode(codec);

                    if (image == null)
                    {
                        return null;
                    }

                    canvas.DrawBitmap(image, new SKRect(0, 0, width, height));
                }

                canvas.Flush();

                return (width, height, bitmap.Pixels.Select(pixel => pixel.Alpha == 0).ToArray());
            }
            catch (Exception exception) when (exception is not OutOfMemoryException)
            {
                // The image is damaged, or Skia's native library is not there. The SVG export needs
                // neither, so its edges then end at the border of the box.
                return null;
            }
        }

        /// <summary>
        /// Measures an image that is not in the cache.
        /// </summary>
        /// <param name="imagePath">the persisted workspace-image path</param>
        /// <returns>the size, or <c>null</c> when there is none</returns>
        private (int Width, int Height)? Measure(string imagePath)
        {
            var uri = this.iconRegistry.Resolve(imagePath);
            var marker = uri?.IndexOf(Base64Marker, StringComparison.OrdinalIgnoreCase) ?? -1;

            if (marker < 0)
            {
                return null;
            }

            try
            {
                var content = Convert.FromBase64String(uri!.Substring(marker + Base64Marker.Length));

                var size = uri.StartsWith("data:image/svg", StringComparison.OrdinalIgnoreCase) ? SvgSize(content) : RasterSize(content);

                return size is { Width: > 0, Height: > 0 } ? size : null;
            }
            catch (Exception exception) when (exception is FormatException or XmlException or IndexOutOfRangeException)
            {
                // The image is damaged, which is no reason not to render the rest of the diagram.
                return null;
            }
        }

        /// <summary>
        /// The size of an SVG image: its <c>width</c> and <c>height</c>, or that of its
        /// <c>viewBox</c> where it has none.
        /// </summary>
        /// <param name="content">the content of the file</param>
        /// <returns>the size, or <c>null</c> without a <c>viewBox</c>: such an image fills any box</returns>
        private static (int Width, int Height)? SvgSize(byte[] content)
        {
            var settings = new XmlReaderSettings { DtdProcessing = DtdProcessing.Ignore, XmlResolver = null };
            using var reader = XmlReader.Create(new MemoryStream(content), settings);

            reader.MoveToContent();

            var viewBox = (reader.GetAttribute("viewBox") ?? string.Empty)
                .Split(new[] { ' ', ',', '\t', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(Pixels)
                .ToList();

            if (viewBox.Count != 4)
            {
                return null;
            }

            return (Round(Pixels(reader.GetAttribute("width")) ?? viewBox[2]), Round(Pixels(reader.GetAttribute("height")) ?? viewBox[3]));
        }

        /// <summary>
        /// Converts a length in an SVG to pixels.
        /// </summary>
        /// <param name="length">the length, such as <c>75px</c> or <c>26.458mm</c></param>
        /// <returns>the number of pixels, or <c>null</c> when it is absent or relative</returns>
        private static double? Pixels(string? length)
        {
            var text = length?.Trim() ?? string.Empty;
            var number = text.TrimEnd("abcdefghijklmnopqrstuvwxyz%".ToCharArray());

            double? scale = text.Substring(number.Length) switch
            {
                "" or "px" => 1,
                "mm" => PixelsPerInch / 25.4,
                "cm" => PixelsPerInch / 2.54,
                "in" => PixelsPerInch,
                "pt" => PixelsPerInch / 72,
                "pc" => PixelsPerInch / 6,
                _ => null,
            };

            return double.TryParse(number, NumberStyles.Float, CultureInfo.InvariantCulture, out var value) ? value * scale : null;
        }

        /// <summary>
        /// Rounds a length to whole pixels, as Capella does before it calculates the proportions of an
        /// image.
        /// </summary>
        /// <param name="length">the length, or <c>null</c></param>
        /// <returns>the number of pixels; zero without a length</returns>
        private static int Round(double? length)
        {
            return (int)Math.Round(length ?? 0, MidpointRounding.AwayFromZero);
        }

        /// <summary>
        /// The size of a PNG, GIF or JPEG image, whichever the content turns out to be.
        /// </summary>
        /// <param name="content">the content of the file</param>
        /// <returns>the size, or <c>null</c> for any other format</returns>
        private static (int Width, int Height)? RasterSize(byte[] content)
        {
            // Of a PNG, the header is always the first chunk, and its size fits in two of the four bytes.
            if (content[0] == 0x89 && content[1] == 'P')
            {
                return (BigEndian(content, 18), BigEndian(content, 22));
            }

            if (content[0] == 'G' && content[1] == 'I')
            {
                return (content[6] | (content[7] << 8), content[8] | (content[9] << 8));
            }

            return content[0] == 0xFF && content[1] == 0xD8 ? JpegSize(content) : null;
        }

        /// <summary>
        /// The size of a JPEG image: that in its frame header, which comes after a number of other
        /// segments.
        /// </summary>
        /// <param name="content">the content of the file</param>
        /// <returns>the size</returns>
        private static (int Width, int Height) JpegSize(byte[] content)
        {
            var segment = 2;

            while (!IsFrameHeader(content[segment + 1]))
            {
                segment += 2 + BigEndian(content, segment + 2);
            }

            return (BigEndian(content, segment + 7), BigEndian(content, segment + 5));
        }

        /// <summary>
        /// Whether a JPEG segment is a frame header.
        /// </summary>
        /// <param name="marker">the second byte of the marker of the segment</param>
        /// <returns>true for a frame header; the other markers in the same range are tables</returns>
        private static bool IsFrameHeader(byte marker)
        {
            return marker is >= 0xC0 and <= 0xCF and not (0xC4 or 0xC8 or 0xCC);
        }

        /// <summary>
        /// Reads a number of two bytes, the most significant one first.
        /// </summary>
        /// <param name="content">the bytes</param>
        /// <param name="index">the index of the first byte</param>
        /// <returns>the number</returns>
        private static int BigEndian(byte[] content, int index)
        {
            return (content[index] << 8) | content[index + 1];
        }
    }
}
