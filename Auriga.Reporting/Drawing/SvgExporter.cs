// ------------------------------------------------------------------------------------------------
// <copyright file="SvgExporter.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Reporting.Drawing
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.IO;
    using System.Linq;
    using System.Xml.Linq;

    using Auriga.Reporting.Builders;
    using Auriga.Reporting.Icons;
    using Auriga.Reporting.Model;

    using Microsoft.Extensions.Logging;

    /// <summary>
    /// The default <see cref="ISvgExporter"/>: serializes the intermediate <see cref="Diagram"/>
    /// model to plain SVG using <see cref="XDocument"/> — no external dependency. Boxes render as
    /// nested <c>&lt;g&gt;</c>/<c>&lt;rect&gt;</c> groups with their labels as <c>&lt;text&gt;</c>
    /// (wrapped into <c>&lt;tspan&gt;</c> lines when the label has a persisted width), edges as
    /// <c>&lt;path&gt;</c> polylines drawn over the boxes, with gradients and arrow markers
    /// collected in <c>&lt;defs&gt;</c>. The <c>viewBox</c> is the padded bounding box of the
    /// diagram's persisted geometry. Stateless: register it in the application's container, or
    /// construct it directly.
    /// </summary>
    public sealed class SvgExporter : ISvgExporter
    {
        /// <summary>
        /// The SVG XML namespace.
        /// </summary>
        private static readonly XNamespace Svg = "http://www.w3.org/2000/svg";

        /// <summary>
        /// The SVG <c>stroke</c> attribute name.
        /// </summary>
        private const string StrokeAttribute = "stroke";

        /// <summary>
        /// The SVG <c>text-anchor</c> value that centres a label on its anchor point.
        /// </summary>
        private const string MiddleAnchor = "middle";

        /// <summary>
        /// The padding around the diagram's bounding box, in pixels.
        /// </summary>
        private const double Padding = 20;

        /// <summary>
        /// The width and height a box without a persisted size renders with (ports and label-less
        /// icons persist no size; GMF's default port footprint is a small square).
        /// </summary>
        private const double DefaultBoxSize = 10;

        /// <summary>
        /// The registry resolving workspace-image paths to embeddable image content.
        /// </summary>
        private readonly IIconRegistry iconRegistry;

        /// <summary>
        /// The measurer of the texts.
        /// </summary>
        private readonly ITextMetrics textMetrics;

        /// <summary>
        /// The logger reporting the images that rendered as a fallback because no registry
        /// resolved them.
        /// </summary>
        private readonly ILogger<SvgExporter> logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="SvgExporter"/> class with the supplied
        /// icon registry and text metrics.
        /// </summary>
        /// <param name="iconRegistry">the registry resolving workspace-image paths to embeddable image content</param>
        /// <param name="textMetrics">the measurer that labels are wrapped and placed with</param>
        /// <param name="loggerFactory">the factory the exporter creates its logger from</param>
        /// <exception cref="ArgumentNullException">the registry, the text metrics or the logger factory is null</exception>
        public SvgExporter(IIconRegistry iconRegistry, ITextMetrics textMetrics, ILoggerFactory loggerFactory)
        {
            this.iconRegistry = iconRegistry ?? throw new ArgumentNullException(nameof(iconRegistry));
            this.textMetrics = textMetrics ?? throw new ArgumentNullException(nameof(textMetrics));

            if (loggerFactory == null)
            {
                throw new ArgumentNullException(nameof(loggerFactory));
            }

            this.logger = loggerFactory.CreateLogger<SvgExporter>();
        }

        /// <summary>
        /// Exports the diagram to an SVG document string.
        /// </summary>
        /// <param name="diagram">the diagram to export</param>
        /// <returns>the SVG document text</returns>
        /// <exception cref="ArgumentNullException">the diagram is null</exception>
        public string Export(Diagram diagram)
        {
            return BuildDocument(diagram).ToString();
        }

        /// <summary>
        /// Exports the diagram as an SVG document to the supplied stream.
        /// </summary>
        /// <param name="diagram">the diagram to export</param>
        /// <param name="stream">the stream the SVG document is written to</param>
        /// <exception cref="ArgumentNullException">the diagram or the stream is null</exception>
        public void Export(Diagram diagram, Stream stream)
        {
            if (stream == null)
            {
                throw new ArgumentNullException(nameof(stream));
            }

            BuildDocument(diagram).Save(stream);
        }

        /// <summary>
        /// Exports the diagram as an SVG file.
        /// </summary>
        /// <param name="diagram">the diagram to export</param>
        /// <param name="path">the file path the SVG document is written to</param>
        /// <exception cref="ArgumentNullException">the diagram is null</exception>
        /// <exception cref="ArgumentException">the path is null or empty</exception>
        public void ExportToFile(Diagram diagram, string path)
        {
            if (string.IsNullOrEmpty(path))
            {
                throw new ArgumentException("The path must be provided.", nameof(path));
            }

            BuildDocument(diagram).Save(path);
        }

        /// <summary>
        /// Builds the complete SVG document for the diagram.
        /// </summary>
        /// <param name="diagram">the diagram to export</param>
        /// <returns>the SVG document</returns>
        private XDocument BuildDocument(Diagram diagram)
        {
            if (diagram == null)
            {
                throw new ArgumentNullException(nameof(diagram));
            }

            var defs = new XElement(Svg + "defs");

            var boxLayer = new XElement(Svg + "g", new XAttribute("class", "boxes"));
            foreach (var box in diagram.Boxes)
            {
                boxLayer.Add(this.BuildBox(box, defs));
            }

            var edgeLayer = new XElement(Svg + "g", new XAttribute("class", "edges"));
            foreach (var edge in diagram.Edges)
            {
                edgeLayer.Add(this.BuildEdge(edge, defs));
            }

            this.ReportUnresolvedImages(diagram);

            // The viewBox is computed after the layers are built so it can widen to the rendered
            // label text and icon extents, not only the persisted box and route geometry.
            var root = new XElement(
                Svg + "svg",
                new XAttribute("xmlns", Svg.NamespaceName),
                this.ViewBox(diagram, new[] { boxLayer, edgeLayer }),
                defs,
                boxLayer,
                edgeLayer);

            return new XDocument(root);
        }

        /// <summary>
        /// Reports every image the diagram asked for that no registry resolved — a box whose
        /// workspace image fell back to an outline, and a label whose metaclass icon was dropped —
        /// once per distinct path. The exporter is the one that knows the fallback was visible, so
        /// it reports it here rather than at each resolution site: a walk of the built diagram
        /// deduplicates by path without the exporter carrying any state between exports, and the
        /// whole pass is skipped when Debug is off, so a default render pays nothing for it. Both
        /// bundled registries cache their answers, so the second resolution costs nothing either.
        /// </summary>
        /// <param name="diagram">the diagram that was just serialized</param>
        private void ReportUnresolvedImages(Diagram diagram)
        {
            if (!this.logger.IsEnabled(LogLevel.Debug))
            {
                return;
            }

            var reported = new HashSet<string>(StringComparer.Ordinal);

            foreach (var box in diagram.QueryAllBoxes())
            {
                var imagePath = box.Style.Resolved.Shape is ShapeKind.Line or ShapeKind.None ? null : box.Style.Resolved.ImagePath;

                if (this.IsUnresolved(imagePath, reported))
                {
                    this.logger.LogDebug("No icon registry resolved the workspace image {Path} of {Box}; an outline was rendered instead", imagePath, box.Identifier);
                }

                if (this.IsUnresolved(box.Label?.IconPath, reported))
                {
                    this.logger.LogDebug("No icon registry resolved the label icon {Path}; the label was rendered without it", box.Label!.IconPath);
                }
            }

            foreach (var iconPath in diagram.Edges.Select(edge => edge.Label?.IconPath).Where(iconPath => this.IsUnresolved(iconPath, reported)))
            {
                this.logger.LogDebug("No icon registry resolved the label icon {Path}; the label was rendered without it", iconPath);
            }
        }

        /// <summary>
        /// Whether an image path is one the registry does not resolve and that has not been
        /// reported yet — a path is added to the reported set on its first sighting, so a path
        /// shared by many boxes is resolved and reported at most once per export.
        /// </summary>
        /// <param name="imagePath">the image path a box or label asked for, or <c>null</c></param>
        /// <param name="reported">the paths already seen during this export</param>
        /// <returns>true when the path is unresolved and not yet reported</returns>
        private bool IsUnresolved(string? imagePath, HashSet<string> reported)
        {
            return imagePath != null && reported.Add(imagePath) && this.iconRegistry.Resolve(imagePath) == null;
        }

        /// <summary>
        /// The <c>viewBox</c> (and matching <c>width</c>/<c>height</c>) attributes from the padded
        /// bounding box of the diagram: every box, every edge route point, and the estimated
        /// extents of every rendered label — its <c>&lt;text&gt;</c> (a label that sits left of or
        /// past its box would otherwise be clipped) and its <c>&lt;image&gt;</c> icon.
        /// </summary>
        /// <param name="diagram">the diagram</param>
        /// <param name="layers">the built box and edge layers, walked for label text and icon extents</param>
        /// <returns>the sizing attributes of the SVG root</returns>
        private IEnumerable<XAttribute> ViewBox(Diagram diagram, IReadOnlyCollection<XElement> layers)
        {
            var minX = 0d;
            var minY = 0d;
            var maxX = 100d;
            var maxY = 100d;
            var first = true;

            foreach (var box in diagram.QueryAllBoxes())
            {
                var right = box.Position.X + (box.Width ?? DefaultBoxSize);
                var bottom = box.Position.Y + (box.Height ?? DefaultBoxSize);
                Accumulate(box.Position.X, box.Position.Y, right, bottom, ref minX, ref minY, ref maxX, ref maxY, ref first);
            }

            foreach (var point in diagram.Edges.SelectMany(edge => edge.Route))
            {
                Accumulate(point.X, point.Y, point.X, point.Y, ref minX, ref minY, ref maxX, ref maxY, ref first);
            }

            foreach (var text in layers.SelectMany(layer => layer.Descendants(Svg + "text")))
            {
                var (left, top, right, bottom) = this.TextExtent(text);
                Accumulate(left, top, right, bottom, ref minX, ref minY, ref maxX, ref maxY, ref first);
            }

            foreach (var image in layers.SelectMany(layer => layer.Descendants(Svg + "image")))
            {
                var left = D(image, "x");
                var top = D(image, "y");
                Accumulate(left, top, left + D(image, "width"), top + D(image, "height"), ref minX, ref minY, ref maxX, ref maxY, ref first);
            }

            var x = minX - Padding;
            var y = minY - Padding;
            var width = maxX - minX + (2 * Padding);
            var height = maxY - minY + (2 * Padding);

            yield return new XAttribute("viewBox", $"{N(x)} {N(y)} {N(width)} {N(height)}");
            yield return new XAttribute("width", N(width));
            yield return new XAttribute("height", N(height));
        }

        /// <summary>
        /// Widens the running bounding box with the supplied extent.
        /// </summary>
        /// <param name="left">the extent's left coordinate</param>
        /// <param name="top">the extent's top coordinate</param>
        /// <param name="right">the extent's right coordinate</param>
        /// <param name="bottom">the extent's bottom coordinate</param>
        /// <param name="minX">the running minimum x</param>
        /// <param name="minY">the running minimum y</param>
        /// <param name="maxX">the running maximum x</param>
        /// <param name="maxY">the running maximum y</param>
        /// <param name="first">whether this is the first extent (seeds the box instead of widening it)</param>
        private static void Accumulate(double left, double top, double right, double bottom, ref double minX, ref double minY, ref double maxX, ref double maxY, ref bool first)
        {
            if (first)
            {
                minX = left;
                minY = top;
                maxX = right;
                maxY = bottom;
                first = false;
                return;
            }

            minX = Math.Min(minX, left);
            minY = Math.Min(minY, top);
            maxX = Math.Max(maxX, right);
            maxY = Math.Max(maxY, bottom);
        }

        /// <summary>
        /// The estimated bounding box of a rendered <c>&lt;text&gt;</c> element: its width from the
        /// longest line, measured the same way as for the wrapping, placed
        /// by its <c>text-anchor</c>, and its height from the font size across its wrapped lines
        /// (one <c>&lt;tspan&gt;</c> each, advancing one line height). The estimate errs wide so a
        /// label never falls outside the viewBox.
        /// </summary>
        /// <param name="text">the rendered text element</param>
        /// <returns>the left, top, right and bottom of the text's estimated extent</returns>
        private (double Left, double Top, double Right, double Bottom) TextExtent(XElement text)
        {
            var x = D(text, "x");
            var baseline = D(text, "y");
            var fontSize = D(text, "font-size");

            var spans = text.Elements(Svg + "tspan").ToList();
            var lines = spans.Count > 0 ? spans.Select(span => span.Value).ToList() : new List<string> { text.Value };
            var bold = (string?)text.Attribute("font-weight") == "bold";
            var width = lines.Max(line => this.textMetrics.Width(line, FontSize.ToPoints(fontSize), bold));

            double left;
            double right;
            switch ((string?)text.Attribute("text-anchor"))
            {
                case MiddleAnchor:
                    left = x - (width / 2);
                    right = x + (width / 2);
                    break;
                case "end":
                    left = x - width;
                    right = x;
                    break;
                default:
                    left = x;
                    right = x + width;
                    break;
            }

            var top = baseline - fontSize;
            var bottom = baseline + (Math.Max(0, lines.Count - 1) * this.textMetrics.LineHeight(FontSize.ToPoints(fontSize)));

            return (left, top, right, bottom);
        }

        /// <summary>
        /// Parses a numeric SVG attribute invariantly, defaulting to zero when it is absent or
        /// unparseable.
        /// </summary>
        /// <param name="element">the element carrying the attribute</param>
        /// <param name="name">the attribute name</param>
        /// <returns>the parsed value, or zero</returns>
        private static double D(XElement element, string name)
        {
            return double.TryParse((string?)element.Attribute(name), NumberStyles.Float, CultureInfo.InvariantCulture, out var value) ? value : 0d;
        }

        /// <summary>
        /// Builds the group of a box: its visual (the resolved workspace image when its artwork is
        /// known, else the styled outline), its label and, nested, its child boxes.
        /// </summary>
        /// <param name="box">the box to render</param>
        /// <param name="defs">the document's <c>&lt;defs&gt;</c>, receiving gradients on demand</param>
        /// <returns>the box group</returns>
        private XElement BuildBox(Box box, XElement defs)
        {
            var style = box.Style.Resolved;
            var width = box.Width ?? DefaultBoxSize;
            var height = box.Height ?? DefaultBoxSize;

            var group = new XElement(Svg + "g", new XAttribute("id", box.Identifier), Title(box.Tooltip), this.BuildVisual(box, style, width, height, defs));

            if (box.Label != null)
            {
                if (box.Label.Framed)
                {
                    group.Add(this.BuildLabelTab(box, style));
                }

                this.AddBoxLabel(group, box, style);
            }

            foreach (var child in box.Children)
            {
                group.Add(this.BuildBox(child, defs));
            }

            return group;
        }

        /// <summary>
        /// Builds the visual of a box. A box whose style names a workspace image renders as that
        /// image sized to the box bounds when the artwork resolves — Capella draws no outline
        /// around an image node — while an unresolvable image degrades to the styled outline. A
        /// box the layout rules turned into a pure line (a lifeline) always renders as its line,
        /// never as an image. A box without a shape has no visual.
        /// </summary>
        /// <param name="box">the box to render</param>
        /// <param name="style">the box's resolved style</param>
        /// <param name="width">the box's effective width</param>
        /// <param name="height">the box's effective height</param>
        /// <param name="defs">the document's <c>&lt;defs&gt;</c>, receiving gradients on demand</param>
        /// <returns>the image or outline element, or <c>null</c> when nothing is drawn</returns>
        private XElement? BuildVisual(Box box, ResolvedStyle style, double width, double height, XElement defs)
        {
            if (style.Shape == ShapeKind.None)
            {
                return null;
            }

            if (style.ImagePath is { } imagePath
                && style.Shape != ShapeKind.Line
                && this.iconRegistry.Resolve(imagePath) is { } imageData)
            {
                var image = new XElement(
                    Svg + "image",
                    new XAttribute("x", N(box.Position.X)),
                    new XAttribute("y", N(box.Position.Y)),
                    new XAttribute("width", N(width)),
                    new XAttribute("height", N(height)),
                    new XAttribute("href", imageData));

                // A port glyph is rotated about its centre to the border side it sits on, so its
                // arrow crosses that border in the flow direction.
                if (Math.Abs(style.ImageRotation) > 0.001)
                {
                    image.Add(new XAttribute("transform", $"rotate({N(style.ImageRotation)} {N(box.Position.X + (width / 2))} {N(box.Position.Y + (height / 2))})"));
                }

                return image;
            }

            XElement outline;
            if (style.Shape == ShapeKind.Ellipse)
            {
                outline = new XElement(
                    Svg + "ellipse",
                    new XAttribute("cx", N(box.Position.X + (width / 2))),
                    new XAttribute("cy", N(box.Position.Y + (height / 2))),
                    new XAttribute("rx", N(width / 2)),
                    new XAttribute("ry", N(height / 2)),
                    new XAttribute("fill", Fill(style, defs)));
            }
            else if (style.Shape == ShapeKind.Line)
            {
                if (height >= width)
                {
                    var centerX = box.Position.X + (width / 2);
                    outline = new XElement(
                        Svg + "line",
                        new XAttribute("x1", N(centerX)),
                        new XAttribute("y1", N(box.Position.Y)),
                        new XAttribute("x2", N(centerX)),
                        new XAttribute("y2", N(box.Position.Y + height)));
                }
                else
                {
                    var centerY = box.Position.Y + (height / 2);
                    outline = new XElement(
                        Svg + "line",
                        new XAttribute("x1", N(box.Position.X)),
                        new XAttribute("y1", N(centerY)),
                        new XAttribute("x2", N(box.Position.X + width)),
                        new XAttribute("y2", N(centerY)));
                }
            }
            else if (style.Shape == ShapeKind.Diamond)
            {
                var centerX = box.Position.X + (width / 2);
                var centerY = box.Position.Y + (height / 2);
                var right = box.Position.X + width;
                var bottom = box.Position.Y + height;
                outline = new XElement(
                    Svg + "path",
                    new XAttribute("d", $"M {N(centerX)} {N(box.Position.Y)} L {N(right)} {N(centerY)} L {N(centerX)} {N(bottom)} L {N(box.Position.X)} {N(centerY)} Z"),
                    new XAttribute("fill", Fill(style, defs)));
            }
            else if (style.Shape == ShapeKind.Note)
            {
                return BuildNoteVisual(box, style, width, height, defs);
            }
            else
            {
                outline = new XElement(
                    Svg + "rect",
                    new XAttribute("x", N(box.Position.X)),
                    new XAttribute("y", N(box.Position.Y)),
                    new XAttribute("width", N(width)),
                    new XAttribute("height", N(height)),
                    new XAttribute("fill", Fill(style, defs)));

                if (style.CornerRadius > 0)
                {
                    outline.Add(new XAttribute("rx", N(style.CornerRadius)));
                }
            }

            outline.Add(
                new XAttribute(StrokeAttribute, style.StrokeColor.ToHex()),
                new XAttribute("stroke-width", N(style.StrokeWidth)));

            AddDashArray(outline, style.Pattern);

            return outline;
        }

        /// <summary>
        /// The side length of a note's folded top-right corner (the dog-ear), clamped on a small
        /// note so the fold never exceeds the note.
        /// </summary>
        private const double NoteFold = 12;

        /// <summary>
        /// Builds a GMF note's visual: the sticky-note body (a rectangle whose top-right corner is
        /// cut on the diagonal) and the small folded-corner outline drawn in that cut, so the note
        /// reads as a dog-eared sticky rather than a plain rectangle.
        /// </summary>
        /// <param name="box">the note box</param>
        /// <param name="style">the note's resolved style</param>
        /// <param name="width">the note's effective width</param>
        /// <param name="height">the note's effective height</param>
        /// <param name="defs">the document's <c>&lt;defs&gt;</c>, receiving gradients on demand</param>
        /// <returns>the note group: body and dog-ear</returns>
        private static XElement BuildNoteVisual(Box box, ResolvedStyle style, double width, double height, XElement defs)
        {
            var fold = Math.Min(NoteFold, Math.Min(width, height) / 2);
            var x = box.Position.X;
            var y = box.Position.Y;
            var right = x + width;
            var bottom = y + height;

            var body = new XElement(
                Svg + "path",
                new XAttribute("d", $"M {N(x)} {N(y)} L {N(right - fold)} {N(y)} L {N(right)} {N(y + fold)} L {N(right)} {N(bottom)} L {N(x)} {N(bottom)} Z"),
                new XAttribute("fill", Fill(style, defs)),
                new XAttribute(StrokeAttribute, style.StrokeColor.ToHex()),
                new XAttribute("stroke-width", N(style.StrokeWidth)));

            var dogEar = new XElement(
                Svg + "path",
                new XAttribute("d", $"M {N(right - fold)} {N(y)} L {N(right - fold)} {N(y + fold)} L {N(right)} {N(y + fold)}"),
                new XAttribute("fill", "none"),
                new XAttribute(StrokeAttribute, style.StrokeColor.ToHex()),
                new XAttribute("stroke-width", N(style.StrokeWidth)));

            return new XElement(Svg + "g", body, dogEar);
        }

        /// <summary>
        /// Builds the SVG <c>title</c> of an item's group — the element a browser or SVG viewer
        /// shows as the native hover tooltip, which keeps the export self-contained and
        /// script-free. It is added as the group's first child, before the item's own shapes, so a
        /// viewer picks it up as the group's title rather than a child's. An item with nothing to
        /// say (a synthetic render-only artifact) contributes none: <see cref="XElement"/> skips
        /// null content, so the group is built exactly as before.
        /// </summary>
        /// <param name="tooltip">the item's hover text, or <c>null</c></param>
        /// <returns>the title element, or <c>null</c></returns>
        private static XElement? Title(string? tooltip)
        {
            return string.IsNullOrEmpty(tooltip) ? null : new XElement(Svg + "title", tooltip);
        }

        /// <summary>
        /// Builds the pentagon title tab a framed label sits in — the corner tab Capella draws
        /// around a combined fragment's operator — anchored at the box's top-left corner and sized
        /// to the label text.
        /// </summary>
        /// <param name="box">the box whose label is framed</param>
        /// <param name="style">the box's resolved style, supplying the tab's stroke and font size</param>
        /// <returns>the tab path element</returns>
        private XElement BuildLabelTab(Box box, ResolvedStyle style)
        {
            var width = this.textMetrics.Width(box.Label!.Text.Trim(), style.FontSize, style.Bold) + 12;
            var height = FontSize.ToPixels(style.FontSize) + 6;
            var x = box.Position.X;
            var y = box.Position.Y;

            return new XElement(
                Svg + "path",
                new XAttribute("d", $"M {N(x)} {N(y)} L {N(x + width)} {N(y)} L {N(x + width)} {N(y + height - 5)} L {N(x + width - 5)} {N(y + height)} L {N(x)} {N(y + height)} Z"),
                new XAttribute("fill", "#FFFFFF"),
                new XAttribute(StrokeAttribute, style.StrokeColor.ToHex()),
                new XAttribute("stroke-width", "1"));
        }

        /// <summary>
        /// The distance between the top of a box and a title pinned to it: the border, and the
        /// space Capella leaves below that.
        /// </summary>
        private const double TitleTopPadding = 6;

        /// <summary>
        /// Adds the label of a box to its group: at the persisted label geometry when one was
        /// folded in (wrapped into <c>&lt;tspan&gt;</c> lines when it has a width), pinned to the
        /// box's top band when it is a container title, or centered in the box — the way Capella
        /// keeps a leaf node label inside its shape. A label carrying a resolvable metaclass icon
        /// is prefixed with it, the icon and text centered as one block clamped inside the box so
        /// the icon never lands on a border port.
        /// </summary>
        /// <param name="group">the box group the label is added to</param>
        /// <param name="box">the labelled box</param>
        /// <param name="style">the box's resolved style</param>
        private void AddBoxLabel(XElement group, Box box, ResolvedStyle style)
        {
            var label = box.Label!;
            var icon = label.IconPath == null ? null : this.iconRegistry.Resolve(label.IconPath);
            var iconSpace = icon == null ? 0 : LabelIcon.Space;

            if (label.Position is { } position)
            {
                var baseline = position.Y + FontSize.ToPixels(style.FontSize);
                var labelLines = this.textMetrics.Wrap(label.Text, label.Width ?? double.PositiveInfinity, style.FontSize, style.Bold);
                if (icon != null)
                {
                    // Halfway between the first and the last line.
                    var middle = baseline - this.textMetrics.MiddleToBaseline(style.FontSize) + ((labelLines.Count - 1) * this.textMetrics.LineHeight(style.FontSize) / 2);
                    group.Add(BuildLabelIcon(icon, position.X, middle));
                }

                var text = BuildText(label.Text, position.X + iconSpace, baseline, "start", style);

                // A persisted-width label word-wraps; a widthless one still splits on its explicit
                // line breaks (a note paragraph, a "Foo\nBar" name) into one tspan per line instead
                // of collapsing the newline into a single run.
                this.AddWrappedLines(text, labelLines, position.X + iconSpace, style);

                group.Add(text);
                return;
            }

            var width = box.Width ?? DefaultBoxSize;
            var height = box.Height ?? DefaultBoxSize;
            var centerX = box.Position.X + (width / 2);

            // A label may use its box up to the border.
            var available = label.PinTop ? TitleHeight(box, label) : height;
            var lines = this.textMetrics.Wrap(label.Text, Math.Max(1, width - 2 - iconSpace), style.FontSize, style.Bold, available);

            // A pinned title takes at least the height of an icon, whether or not it has one. It moves
            // up when it needs the space above it to stay clear of the contents of the box.
            var titleBlock = Math.Max(LabelIcon.Size, lines.Count * this.textMetrics.LineHeight(style.FontSize));
            var titleTop = Math.Max(0, Math.Min(TitleTopPadding, (available - titleBlock) / 2));
            var centerY = box.Position.Y + (label.PinTop ? titleTop + (titleBlock / 2) : height / 2);

            // Center the icon and text as one block, clamped inside the box so the icon does not
            // land on a border port when the estimated text width exceeds the box.
            var longest = this.LongestLine(lines, style);
            var blockLeft = Math.Max(box.Position.X + 1, centerX - ((iconSpace + longest) / 2));

            this.AddTextBlock(group, lines, new Point(blockLeft + iconSpace + (longest / 2), centerY), icon, style);
        }

        /// <summary>
        /// The height available to a title that is pinned to the top of its box: its own band when the
        /// layout reserved one, or else the space above the contents of the box. Ports are on the border
        /// and not contents: a box with nothing else has its full height for its title.
        /// </summary>
        /// <param name="box">the box</param>
        /// <param name="label">the title of the box</param>
        /// <returns>the height, in pixels</returns>
        private static double TitleHeight(Box box, Label label)
        {
            if (label.Height is { } band)
            {
                return band;
            }

            var contents = box.Children.Where(child => !DiagramBuilderBase.IsBorderNode(child)).ToList();

            return contents.Count == 0
                ? box.Height ?? DefaultBoxSize
                : contents.Min(child => child.Position.Y) - box.Position.Y;
        }

        /// <summary>
        /// The width of the longest of the lines of a label.
        /// </summary>
        /// <param name="lines">the lines</param>
        /// <param name="style">the resolved style supplying the font</param>
        /// <returns>the width, in pixels</returns>
        private double LongestLine(IEnumerable<string> lines, ResolvedStyle style)
        {
            return lines.Max(line => this.textMetrics.Width(line, style.FontSize, style.Bold));
        }

        /// <summary>
        /// Adds the lines of a label, centred around a point, with the icon, if any, left of them at
        /// half their height.
        /// </summary>
        /// <param name="group">the group the label is added to</param>
        /// <param name="lines">the lines, at least one</param>
        /// <param name="center">the centre of the text, without the icon</param>
        /// <param name="icon">the resolved icon content, or <c>null</c></param>
        /// <param name="style">the resolved style supplying the font</param>
        private void AddTextBlock(XElement group, IReadOnlyList<string> lines, Point center, string? icon, ResolvedStyle style)
        {
            if (icon != null)
            {
                group.Add(BuildLabelIcon(icon, center.X - (this.LongestLine(lines, style) / 2) - LabelIcon.Space, center.Y));
            }

            var firstBaseline = center.Y + this.textMetrics.MiddleToBaseline(style.FontSize) - ((lines.Count - 1) * this.textMetrics.LineHeight(style.FontSize) / 2);
            var text = BuildText(lines[0], center.X, firstBaseline, MiddleAnchor, style);
            this.AddWrappedLines(text, lines, center.X, style);

            group.Add(text);
        }

        /// <summary>
        /// Builds the small metaclass icon image preceding a label's text.
        /// </summary>
        /// <param name="icon">the resolved icon content, as a <c>data:</c> URI</param>
        /// <param name="x">the icon's left coordinate</param>
        /// <param name="centerY">the height of the icon's centre</param>
        /// <returns>the icon image element</returns>
        private static XElement BuildLabelIcon(string icon, double x, double centerY)
        {
            return new XElement(
                Svg + "image",
                new XAttribute("x", N(x)),
                new XAttribute("y", N(centerY - (LabelIcon.Size / 2))),
                new XAttribute("width", N(LabelIcon.Size)),
                new XAttribute("height", N(LabelIcon.Size)),
                new XAttribute("href", icon));
        }

        /// <summary>
        /// Builds the path of an edge over its absolute route, with its stroke, pattern, arrow
        /// markers, midpoint label (icon-prefixed when the label carries a resolvable metaclass
        /// icon) and begin/end labels.
        /// </summary>
        /// <param name="edge">the edge to render</param>
        /// <param name="defs">the document's <c>&lt;defs&gt;</c>, receiving markers on demand</param>
        /// <returns>the edge group</returns>
        private XElement BuildEdge(Edge edge, XElement defs)
        {
            var style = edge.Style.Resolved;
            var group = new XElement(Svg + "g", new XAttribute("id", edge.Identifier), Title(edge.Tooltip));

            if (edge.Route.Count < 2)
            {
                return group;
            }

            group.Add(BuildRoutePath(edge, style, defs));

            if (edge.Label is { } label)
            {
                this.AddMidpointLabel(group, edge, label, style);
            }

            this.AddEndLabels(group, edge, style);

            return group;
        }

        /// <summary>
        /// The path over an edge's absolute route, with its stroke, pattern and arrow markers.
        /// </summary>
        /// <param name="edge">the edge to render</param>
        /// <param name="style">the edge's resolved style</param>
        /// <param name="defs">the document's <c>&lt;defs&gt;</c>, receiving markers on demand</param>
        /// <returns>the route path</returns>
        private static XElement BuildRoutePath(Edge edge, ResolvedStyle style, XElement defs)
        {
            var path = new XElement(
                Svg + "path",
                new XAttribute("d", PathData(edge.Route)),
                new XAttribute("fill", "none"),
                new XAttribute(StrokeAttribute, style.StrokeColor.ToHex()),
                new XAttribute("stroke-width", N(style.StrokeWidth)));

            AddDashArray(path, style.Pattern);
            AddMarker(path, "marker-start", style.SourceArrow, style.StrokeColor, style.StrokeWidth, defs);
            AddMarker(path, "marker-end", style.TargetArrow, style.StrokeColor, style.StrokeWidth, defs);

            return path;
        }

        /// <summary>
        /// Adds the edge's midpoint label, icon-prefixed when the label carries a resolvable metaclass icon.
        /// </summary>
        /// <param name="group">the edge group the label is added to</param>
        /// <param name="edge">the edge being rendered</param>
        /// <param name="label">the edge's midpoint label</param>
        /// <param name="style">the edge's resolved style</param>
        private void AddMidpointLabel(XElement group, Edge edge, Label label, ResolvedStyle style)
        {
            if (label.Center is { } center)
            {
                this.AddCenteredLabel(group, label, center, style);
                return;
            }

            var (midpoint, vertical) = Midpoint(edge.Route);
            var icon = label.IconPath == null ? null : this.iconRegistry.Resolve(label.IconPath);
            var iconSpace = icon == null ? 0 : LabelIcon.Space;
            var middleToBaseline = this.textMetrics.MiddleToBaseline(style.FontSize);

            // A label on a horizontal segment sits centered above it; a label on a vertical
            // segment (a self-message hook) sits beside it, to the right.
            if (vertical)
            {
                if (icon != null)
                {
                    group.Add(BuildLabelIcon(icon, midpoint.X + 4, midpoint.Y));
                }

                group.Add(BuildText(label.Text, midpoint.X + 4 + iconSpace, midpoint.Y + middleToBaseline, "start", style));

                return;
            }

            var textCenter = midpoint.X + (iconSpace / 2);
            if (icon != null)
            {
                var estimated = this.textMetrics.Width(label.Text, style.FontSize, style.Bold);
                group.Add(BuildLabelIcon(icon, textCenter - (estimated / 2) - iconSpace, midpoint.Y - 2 - middleToBaseline));
            }

            group.Add(BuildText(label.Text, textCenter, midpoint.Y - 2, MiddleAnchor, style));
        }

        /// <summary>
        /// Adds an edge label around its persisted centre, wrapped when it persists a width, with
        /// its icon, if any, before the first line.
        /// </summary>
        /// <param name="group">the edge group the label is added to</param>
        /// <param name="label">the label</param>
        /// <param name="center">the centre of the label</param>
        /// <param name="style">the edge's resolved style</param>
        private void AddCenteredLabel(XElement group, Label label, Point center, ResolvedStyle style)
        {
            var icon = label.IconPath == null ? null : this.iconRegistry.Resolve(label.IconPath);
            var iconSpace = icon == null ? 0 : LabelIcon.Space;
            var lines = this.textMetrics.Wrap(label.Text, label.Width is { } width ? Math.Max(1, width - iconSpace) : double.PositiveInfinity, style.FontSize, style.Bold);

            this.AddTextBlock(group, lines, new Point(center.X + (iconSpace / 2), center.Y), icon, style);
        }

        /// <summary>
        /// Adds the edge's begin and end labels: at their persisted centre, or else each backed off
        /// from its route end.
        /// </summary>
        /// <param name="group">the edge group the labels are added to</param>
        /// <param name="edge">the edge being rendered</param>
        /// <param name="style">the edge's resolved style</param>
        private void AddEndLabels(XElement group, Edge edge, ResolvedStyle style)
        {
            this.AddEndLabel(group, edge.BeginLabel, edge.Route[0], edge.Route[1], style);
            this.AddEndLabel(group, edge.EndLabel, edge.Route[^1], edge.Route[^2], style);
        }

        /// <summary>
        /// Adds the label at one end of an edge.
        /// </summary>
        /// <param name="group">the edge group the label is added to</param>
        /// <param name="label">the label, or <c>null</c> when the edge has none at this end</param>
        /// <param name="end">the route's end point</param>
        /// <param name="toward">the adjacent route point</param>
        /// <param name="style">the edge's resolved style</param>
        private void AddEndLabel(XElement group, Label? label, Point end, Point toward, ResolvedStyle style)
        {
            if (label == null)
            {
                return;
            }

            if (label.Center is { } center)
            {
                this.AddCenteredLabel(group, label, center, style);
                return;
            }

            var at = BackOff(end, toward);
            group.Add(BuildText(label.Text, at.X, at.Y - 2, MiddleAnchor, style));
        }

        /// <summary>
        /// The distance an edge's begin/end label backs off from the route end toward the route's
        /// interior, so a multiplicity sits beside the arrow rather than on the node boundary.
        /// </summary>
        private const double EndLabelInset = 15;

        /// <summary>
        /// A point backed off from a route end along its adjacent segment — the anchor of a
        /// begin/end label. A segment shorter than the inset yields its other point.
        /// </summary>
        /// <param name="end">the route's end point</param>
        /// <param name="toward">the adjacent route point</param>
        /// <returns>the label anchor point</returns>
        private static Point BackOff(Point end, Point toward)
        {
            var deltaX = toward.X - end.X;
            var deltaY = toward.Y - end.Y;
            var length = Math.Sqrt((deltaX * deltaX) + (deltaY * deltaY));

            if (length <= EndLabelInset)
            {
                return toward;
            }

            return end + new Point(deltaX / length * EndLabelInset, deltaY / length * EndLabelInset);
        }

        /// <summary>
        /// The geometric midpoint of a route — the middle point when the count is odd, the center
        /// of the middle segment when it is even (so a two-point message labels above its center,
        /// not above its target end) — and whether that middle segment runs vertically.
        /// </summary>
        /// <param name="route">the route points</param>
        /// <returns>the midpoint and the middle segment's orientation</returns>
        private static (Point Point, bool Vertical) Midpoint(IReadOnlyList<Point> route)
        {
            if (route.Count % 2 == 1)
            {
                return (route[route.Count / 2], false);
            }

            var before = route[(route.Count / 2) - 1];
            var after = route[route.Count / 2];

            var midpoint = new Point((before.X + after.X) / 2, (before.Y + after.Y) / 2);
            return (midpoint, Math.Abs(before.X - after.X) < 0.001 && Math.Abs(before.Y - after.Y) > 0.001);
        }

        /// <summary>
        /// Builds a positioned, styled SVG text element.
        /// </summary>
        /// <param name="content">the text content</param>
        /// <param name="x">the x coordinate</param>
        /// <param name="y">the baseline y coordinate</param>
        /// <param name="anchor">the SVG <c>text-anchor</c></param>
        /// <param name="style">the resolved style supplying the font properties</param>
        /// <returns>the text element</returns>
        private static XElement BuildText(string content, double x, double y, string anchor, ResolvedStyle style)
        {
            var text = new XElement(
                Svg + "text",
                new XAttribute("x", N(x)),
                new XAttribute("y", N(y)),
                new XAttribute("text-anchor", anchor),
                new XAttribute("font-family", style.FontName),
                new XAttribute("font-size", N(FontSize.ToPixels(style.FontSize))),
                new XAttribute("fill", style.FontColor.ToHex()),
                content);

            if (style.Bold)
            {
                text.Add(new XAttribute("font-weight", "bold"));
            }

            if (style.Italic)
            {
                text.Add(new XAttribute("font-style", "italic"));
            }

            var decorations = new List<string>();
            if (style.Underline)
            {
                decorations.Add("underline");
            }

            if (style.StrikeThrough)
            {
                decorations.Add("line-through");
            }

            if (decorations.Count > 0)
            {
                text.Add(new XAttribute("text-decoration", string.Join(" ", decorations)));
            }

            return text;
        }

        /// <summary>
        /// Replaces a text element's plain content with one <c>&lt;tspan&gt;</c> per wrapped line,
        /// each starting at the same x (so the element's <c>text-anchor</c> keeps applying per
        /// line) and advancing one line height. A single line is left as plain content.
        /// </summary>
        /// <param name="text">the text element to fill</param>
        /// <param name="lines">the wrapped lines</param>
        /// <param name="x">the x coordinate every line anchors at</param>
        private void AddWrappedLines(XElement text, IReadOnlyList<string> lines, double x, ResolvedStyle style)
        {
            if (lines.Count < 2)
            {
                return;
            }

            var lineHeight = this.textMetrics.LineHeight(style.FontSize) / FontSize.ToPixels(style.FontSize);

            text.RemoveNodes();
            for (var i = 0; i < lines.Count; i++)
            {
                text.Add(new XElement(
                    Svg + "tspan",
                    new XAttribute("x", N(x)),
                    i == 0 ? null : new XAttribute("dy", $"{N(lineHeight)}em"),
                    lines[i]));
            }
        }

        /// <summary>
        /// The SVG path data of an absolute polyline route.
        /// </summary>
        /// <param name="route">the route points</param>
        /// <returns>the <c>d</c> attribute value</returns>
        private static string PathData(IReadOnlyList<Point> route)
        {
            var segments = new List<string> { $"M {N(route[0].X)} {N(route[0].Y)}" };
            for (var i = 1; i < route.Count; i++)
            {
                segments.Add($"L {N(route[i].X)} {N(route[i].Y)}");
            }

            return string.Join(" ", segments);
        }

        /// <summary>
        /// The fill attribute value of a box: a gradient reference (registered in
        /// <c>&lt;defs&gt;</c> on first use) when the style has a gradient, the plain fill color,
        /// or <c>none</c>.
        /// </summary>
        /// <param name="style">the resolved style</param>
        /// <param name="defs">the document's <c>&lt;defs&gt;</c></param>
        /// <returns>the fill attribute value</returns>
        private static string Fill(ResolvedStyle style, XElement defs)
        {
            if (style.FillColor is not { } fill)
            {
                return "none";
            }

            if (style.GradientColor is not { } gradient)
            {
                return fill.ToHex();
            }

            var id = $"gradient-{Hex(fill)}-{Hex(gradient)}";
            if (defs.Elements(Svg + "linearGradient").All(candidate => (string?)candidate.Attribute("id") != id))
            {
                defs.Add(new XElement(
                    Svg + "linearGradient",
                    new XAttribute("id", id),
                    new XAttribute("x1", "0"),
                    new XAttribute("y1", "0"),
                    new XAttribute("x2", "0"),
                    new XAttribute("y2", "1"),
                    new XElement(Svg + "stop", new XAttribute("offset", "0"), new XAttribute("stop-color", fill.ToHex())),
                    new XElement(Svg + "stop", new XAttribute("offset", "1"), new XAttribute("stop-color", gradient.ToHex()))));
            }

            return $"url(#{id})";
        }

        /// <summary>
        /// Adds the <c>stroke-dasharray</c> of a non-solid line pattern.
        /// </summary>
        /// <param name="element">the rect or path element</param>
        /// <param name="pattern">the resolved pattern</param>
        private static void AddDashArray(XElement element, LinePattern pattern)
        {
            var dashArray = pattern switch
            {
                LinePattern.Dash => "5 3",
                LinePattern.Dot => "1 3",
                LinePattern.DashDot => "5 3 1 3",
                LinePattern.LongDash => "10 5",
                _ => null,
            };

            if (dashArray != null)
            {
                element.Add(new XAttribute("stroke-dasharray", dashArray));
            }
        }

        /// <summary>
        /// Adds an arrow marker reference to an edge path, registering the (shape, color) marker in
        /// <c>&lt;defs&gt;</c> on first use. <c>NoDecoration</c> and unmapped decorations add
        /// nothing.
        /// </summary>
        /// <param name="path">the edge path</param>
        /// <param name="attribute">the marker attribute (<c>marker-start</c> or <c>marker-end</c>)</param>
        /// <param name="arrow">the resolved arrow decoration, or <c>null</c></param>
        /// <param name="color">the edge's stroke color, which the marker renders in</param>
        /// <param name="strokeWidth">the edge's stroke width, which the arrowhead grows modestly with</param>
        /// <param name="defs">the document's <c>&lt;defs&gt;</c></param>
        private static void AddMarker(XElement path, string attribute, Auriga.Diagram.Diagram.EdgeArrows? arrow, Color color, double strokeWidth, XElement defs)
        {
            var shape = MarkerShape(arrow);
            if (shape == null)
            {
                return;
            }

            var size = MarkerSize(strokeWidth);
            var (name, data, fill) = shape.Value;
            var id = $"marker-{name}-{Hex(color)}-{N(size)}";

            if (defs.Elements(Svg + "marker").All(candidate => (string?)candidate.Attribute("id") != id))
            {
                defs.Add(new XElement(
                    Svg + "marker",
                    new XAttribute("id", id),
                    new XAttribute("viewBox", "0 0 10 10"),
                    new XAttribute("refX", "9"),
                    new XAttribute("refY", "5"),
                    new XAttribute("markerWidth", N(size)),
                    new XAttribute("markerHeight", N(size)),

                    // Size the arrowhead in user units, not the default stroke-width multiples: a
                    // thick edge (e.g. a component exchange's width-4 stroke) would otherwise render
                    // an arrowhead scaled 4x. It still grows modestly with the stroke so a thick
                    // line's arrow does not look undersized.
                    new XAttribute("markerUnits", "userSpaceOnUse"),
                    new XAttribute("orient", "auto-start-reverse"),
                    new XElement(
                        Svg + "path",
                        new XAttribute("d", data),
                        new XAttribute("fill", fill ?? color.ToHex()),
                        new XAttribute(StrokeAttribute, color.ToHex()))));
            }

            path.Add(new XAttribute(attribute, $"url(#{id})"));
        }

        /// <summary>
        /// The fill of an arrow decoration that is closed but not filled.
        /// </summary>
        private const string LightFill = "#FFFFFF";

        /// <summary>
        /// The side length a thin edge's arrowhead renders at, in user units.
        /// </summary>
        private const double MarkerBaseSize = 8;

        /// <summary>
        /// The side length of an arrowhead marker in user units: the base size a thin edge keeps,
        /// growing by two units per unit of stroke beyond one, so a thick edge's arrow stays
        /// proportionate without the fourfold blow-up the default stroke-width units would give it.
        /// </summary>
        /// <param name="strokeWidth">the edge's stroke width</param>
        /// <returns>the marker's side length</returns>
        private static double MarkerSize(double strokeWidth)
        {
            return MarkerBaseSize + (Math.Max(0, strokeWidth - 1) * 2);
        }

        /// <summary>
        /// The marker geometry of an arrow decoration: a stable shape name, the marker path data
        /// (in the marker's 10x10 view box, pointing right), and its fill, where <c>null</c> stands
        /// for the stroke color. Open arrows render as un-closed chevrons without a fill,
        /// closed/filled arrows as triangles, diamonds as rhombi and dots as squares-approximating
        /// circles.
        /// </summary>
        /// <param name="arrow">the resolved arrow decoration, or <c>null</c></param>
        /// <returns>the shape, or <c>null</c> for no decoration</returns>
        private static (string Name, string Data, string? Fill)? MarkerShape(Auriga.Diagram.Diagram.EdgeArrows? arrow)
        {
            switch (arrow)
            {
                case Auriga.Diagram.Diagram.EdgeArrows.InputArrow:
                case Auriga.Diagram.Diagram.EdgeArrows.OutputArrow:
                    return ("arrow", "M 1 1 L 9 5 L 1 9", "none");
                case Auriga.Diagram.Diagram.EdgeArrows.InputClosedArrow:
                case Auriga.Diagram.Diagram.EdgeArrows.OutputClosedArrow:
                    return ("closed", "M 1 1 L 9 5 L 1 9 Z", LightFill);
                case Auriga.Diagram.Diagram.EdgeArrows.InputFillClosedArrow:
                case Auriga.Diagram.Diagram.EdgeArrows.OutputFillClosedArrow:
                    return ("filled", "M 1 1 L 9 5 L 1 9 Z", null);
                case Auriga.Diagram.Diagram.EdgeArrows.Diamond:
                    return ("diamond", "M 1 5 L 5 1 L 9 5 L 5 9 Z", LightFill);
                case Auriga.Diagram.Diagram.EdgeArrows.FillDiamond:
                    return ("filldiamond", "M 1 5 L 5 1 L 9 5 L 5 9 Z", null);
                case Auriga.Diagram.Diagram.EdgeArrows.Dot:
                    return ("dot", "M 5 2 A 3 3 0 1 0 5 8 A 3 3 0 1 0 5 2 Z", null);
                default:
                    return null;
            }
        }

        /// <summary>
        /// The lowercase <c>rrggbb</c> hex of a color, for use in generated ids.
        /// </summary>
        /// <param name="color">the color</param>
        /// <returns>the id-safe hex representation</returns>
        private static string Hex(Color color)
        {
            return color.ToHex().TrimStart('#').ToLowerInvariant();
        }

        /// <summary>
        /// Formats a coordinate invariantly with up to three decimals.
        /// </summary>
        /// <param name="value">the value to format</param>
        /// <returns>the formatted value</returns>
        private static string N(double value)
        {
            return value.ToString("0.###", CultureInfo.InvariantCulture);
        }
    }
}
