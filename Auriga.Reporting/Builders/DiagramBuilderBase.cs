// ------------------------------------------------------------------------------------------------
// <copyright file="DiagramBuilderBase.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Reporting.Builders
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;

    using Auriga.Reporting.Drawing;
    using Auriga.Reporting.Model;
    using Auriga.Reporting.Styles;

    using Microsoft.Extensions.Logging;

    using NotationModel = Auriga.Diagram.Notation;
    using SiriusDiagramModel = Auriga.Diagram.Diagram;
    using SiriusViewpoint = Auriga.Diagram.Viewpoint;

    /// <summary>
    /// The representation-kind-agnostic core of diagram building: walks a representation's
    /// persisted GMF notation tree (stored in its <c>GMF_DIAGRAMS</c> annotation entry), pairing
    /// each notation view with the Sirius representation element it displays (the view's
    /// <c>element</c> reference) and that element's resolved Capella semantic <c>target</c>.
    /// Layout is consumed from the persisted coordinates — positions are accumulated to absolute,
    /// never computed. A concrete builder contributes the layout rules of its representation kind
    /// through <see cref="ApplyRepresentationRules"/>; all kind-specific knowledge lives in the
    /// builders, expressed as intermediate-model data (<see cref="ShapeKind"/>, framed labels,
    /// line patterns), so <see cref="SvgExporter"/> and <see cref="StyleResolver"/> stay
    /// kind-agnostic.
    /// </summary>
    public abstract class DiagramBuilderBase
    {
        /// <summary>
        /// The default anchor fraction: GMF anchors default to the center of the view when no
        /// <c>IdentityAnchor</c> is persisted.
        /// </summary>
        private static readonly Point CenterAnchor = new(0.5, 0.5);

        /// <summary>
        /// The resolver producing each built item's <see cref="ResolvedStyle"/>.
        /// </summary>
        private readonly IStyleResolver styleResolver;

        /// <summary>
        /// The resolver producing each built item's hover text.
        /// </summary>
        private readonly ITooltipResolver tooltipResolver;

        /// <summary>
        /// The measurer of the texts.
        /// </summary>
        private readonly ITextMetrics textMetrics;

        /// <summary>
        /// The layout of the containers whose compartments are stacked below their title.
        /// </summary>
        private readonly IStackLayout stackLayout;

        /// <summary>
        /// The logger reporting the persisted geometry that did not parse. Its category is the
        /// concrete builder's type, so an entry names the kind of representation it came from.
        /// </summary>
        private readonly ILogger logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="DiagramBuilderBase"/> class.
        /// </summary>
        /// <param name="styleResolver">the resolver producing each built item's resolved style</param>
        /// <param name="tooltipResolver">the resolver producing each built item's hover text</param>
        /// <param name="textMetrics">the measurer that boxes without a persisted size are sized with</param>
        /// <param name="stackLayout">the layout of the containers whose compartments are stacked below their title</param>
        /// <param name="loggerFactory">the factory the builder creates its logger from</param>
        /// <exception cref="ArgumentNullException">a resolver, the text metrics, the stack layout or the logger factory is null</exception>
        protected DiagramBuilderBase(IStyleResolver styleResolver, ITooltipResolver tooltipResolver, ITextMetrics textMetrics, IStackLayout stackLayout, ILoggerFactory loggerFactory)
        {
            this.styleResolver = styleResolver ?? throw new ArgumentNullException(nameof(styleResolver));
            this.tooltipResolver = tooltipResolver ?? throw new ArgumentNullException(nameof(tooltipResolver));
            this.textMetrics = textMetrics ?? throw new ArgumentNullException(nameof(textMetrics));
            this.stackLayout = stackLayout ?? throw new ArgumentNullException(nameof(stackLayout));

            if (loggerFactory == null)
            {
                throw new ArgumentNullException(nameof(loggerFactory));
            }

            this.logger = loggerFactory.CreateLogger(this.GetType());
        }

        /// <summary>
        /// Builds the intermediate model of the supplied Sirius representation: the generic
        /// notation walk followed by the builder's representation-kind rules.
        /// </summary>
        /// <param name="siriusDiagram">the parsed Sirius representation (e.g. a <c>DSemanticDiagram</c>)</param>
        /// <param name="name">
        /// the diagram name, or <c>null</c>; the name lives on the <c>DRepresentationDescriptor</c>
        /// in the <c>DAnalysis</c> rather than on the representation, so the caller supplies it
        /// </param>
        /// <returns>the intermediate diagram model</returns>
        /// <exception cref="ArgumentNullException">the representation is null</exception>
        /// <exception cref="InvalidOperationException">the representation carries no GMF notation diagram</exception>
        public Diagram Build(SiriusDiagramModel.IDDiagram siriusDiagram, string? name = null)
        {
            if (siriusDiagram == null)
            {
                throw new ArgumentNullException(nameof(siriusDiagram));
            }

            var notationDiagram = FindNotationDiagram(siriusDiagram);

            if (notationDiagram == null)
            {
                throw new InvalidOperationException(
                    $"The representation '{siriusDiagram.Id}' carries no GMF notation diagram (GMF_DIAGRAMS annotation entry), so there is no persisted layout to build from.");
            }

            var viewToBox = new Dictionary<NotationModel.IView, Box>();
            var rootBoxes = new List<Box>();

            foreach (var child in notationDiagram.PersistedChildren)
            {
                this.BuildNode(child, new Point(0, 0), null, siriusDiagram, rootBoxes, viewToBox);
            }

            // Fill the sizes Capella auto-computes and never persists — before the edges route, so
            // an edge clips to its box's synthesized bounds instead of a collapsed footprint.
            this.SynthesizeUnpersistedSizes(rootBoxes);

            // Rotate each port glyph to the border side it sits on (the parent's bounds are final
            // now the sizes are synthesized), so its arrow crosses that border in the flow direction.
            OrientPortGlyphs(rootBoxes);

            // A hidden edge (its GMF view persists visible="false") is excluded like a hidden node,
            // so a hidden component-exchange or communication-means relationship draws no stray line.
            var edges = notationDiagram.PersistedEdges
                .Where(notationEdge => notationEdge.Visible != false)
                .Select(notationEdge => this.BuildEdge(notationEdge, viewToBox, siriusDiagram.Id))
                .ToList();

            this.ApplyRepresentationRules(rootBoxes, edges);

            // Two exchanges between the same boxes with no distinguishing bendpoints resolve to one
            // coincident line with their labels stacked; fan them into distinct parallel routes.
            SeparateCoincidentEdges(edges);

            // A label is placed relative to the route of its edge, so only once that is final.
            foreach (var edge in edges)
            {
                EdgeLabelLayout.Apply(edge, this is ISequenceDiagramBuilder);
            }

            return new Diagram(siriusDiagram.Id ?? string.Empty, rootBoxes, edges, siriusDiagram, notationDiagram)
            {
                Name = name,
                SemanticElement = (siriusDiagram as SiriusViewpoint.IDSemanticDecorator)?.Target,
            };
        }

        /// <summary>
        /// Applies the layout rules of the builder's representation kind, after the generic
        /// notation walk has produced the boxes and edges. The rules mutate the built model in
        /// place — repositioning boxes, rerouting edges, adding synthetic edges — and express every
        /// kind difference as intermediate-model data, keeping the exporter kind-agnostic.
        /// </summary>
        /// <param name="rootBoxes">the top-level boxes, in notation order</param>
        /// <param name="edges">the built edges, to which synthetic edges may be added</param>
        protected abstract void ApplyRepresentationRules(List<Box> rootBoxes, List<Edge> edges);

        /// <summary>
        /// Finds the GMF notation diagram persisted in the representation's <c>GMF_DIAGRAMS</c>
        /// annotation entry.
        /// </summary>
        /// <param name="siriusDiagram">the Sirius representation</param>
        /// <returns>the notation diagram, or <c>null</c> when the representation carries none</returns>
        internal static NotationModel.IDiagram? FindNotationDiagram(SiriusDiagramModel.IDDiagram siriusDiagram)
        {
            return ((SiriusViewpoint.IDRepresentation)siriusDiagram).OwnedAnnotationEntries
                .Select(entry => entry.Data)
                .OfType<NotationModel.IDiagram>()
                .FirstOrDefault();
        }

        /// <summary>
        /// Builds the box for a notation node — or folds an auxiliary node (a label or compartment,
        /// recognizable by carrying no Sirius element of its own) into the enclosing box: a label
        /// node contributes its geometry to the box's label, and a compartment's children keep
        /// nesting into the box, with the auxiliary node's offset accumulated either way.
        /// </summary>
        /// <param name="node">the notation node</param>
        /// <param name="origin">the absolute position of the parent view's top-left corner</param>
        /// <param name="parentBox">the enclosing box, or <c>null</c> at the diagram level</param>
        /// <param name="parentSiriusElement">the Sirius element the parent view displays</param>
        /// <param name="siblings">the list a new box is added to when there is no enclosing box</param>
        /// <param name="viewToBox">the notation-view-to-box map the edges resolve their ends against</param>
        private void BuildNode(NotationModel.INode node, Point origin, Box? parentBox, object? parentSiriusElement, List<Box> siblings, Dictionary<NotationModel.IView, Box> viewToBox)
        {
            var position = origin + Offset(node.LayoutConstraint);
            var (width, height) = Size(node.LayoutConstraint);

            var siriusElement = node.Element as SiriusDiagramModel.IDDiagramElement;

            // A diagram element Capella hides — its GMF view persists visible="false", whether it is
            // hidden from the diagram (a HideFilter) or a child folded away by a collapsed container
            // (a CollapseFilter) — must not render: skip the node and its whole subtree. The layout
            // persisted for it is stale, piling the subtree at the origin and inflating the canvas.
            if (siriusElement != null && node.Visible == false)
            {
                return;
            }

            var absoluteBounds = ApplyAbsoluteBounds(siriusElement, ref position, ref width, ref height);

            // A GMF note is a pure notation element with no Sirius counterpart: a sticky box whose
            // text lives in the shape's own description and whose colors are the shape's own styles.
            // A GMF note — a Shape carrying a description, or (as an [LCBD]'s annotation notes) a
            // plain Node of type "Note" whose text lives on its ShapeStyle — becomes a note box.
            var isNote = string.Equals(node.Type, "Note", StringComparison.Ordinal)
                || (node is NotationModel.IShape noteShape && !string.IsNullOrEmpty(noteShape.Description));

            if (siriusElement == null && isNote && NoteText(node) is { } noteText)
            {
                var note = this.BuildNote(node, noteText, position, width, height);
                Attach(note, node, parentBox, siblings, viewToBox);
                note.Tooltip = this.tooltipResolver.Resolve(note);
                return;
            }

            if (siriusElement == null || ReferenceEquals(siriusElement, parentSiriusElement))
            {
                this.FoldAuxiliaryNode(node, position, width, height, parentBox, parentSiriusElement, siblings, viewToBox);
                return;
            }

            var box = new Box(siriusElement.Id ?? node.Id ?? string.Empty, position, node, BuildStyle(siriusElement, node.Styles))
            {
                Width = width,
                Height = height,
                HasAbsoluteBounds = absoluteBounds,
                SiriusElement = siriusElement,
                SemanticElement = siriusElement.Target,
            };

            // A glyph-only element carries no name label. A port — function, component or physical —
            // is suppressed so that its FIP, FOP, CP and PP name never renders beside the border glyph.
            // A state machine's pseudo-states and final state render as their glyph or diamond. A
            // mode or state keeps its name, and so does a region, inside its own compartment.
            var glyphOnly = box.SemanticElement is Auriga.Model.Information.IPort
                or Auriga.Model.Capellacommon.IPseudostate
                or Auriga.Model.Capellacommon.IFinalState;

            // The list of a state's entry, do and exit activities carries the state's own name, which
            // Capella hides.
            var hasHiddenTitle = siriusElement is SiriusDiagramModel.IDNodeList
                && siriusElement.GraphicalFilters.OfType<SiriusDiagramModel.IHideLabelFilter>().Any();

            var elementName = siriusElement.Name;
            if (!glyphOnly && !hasHiddenTitle && !string.IsNullOrEmpty(elementName))
            {
                box.Label = new Label(elementName)
                {
                    IconPath = TypeIconPath(box.SemanticElement, box.Style.SiriusStyle as SiriusViewpoint.IBasicLabelStyle),
                };
            }

            box.Style.Resolved = this.styleResolver.Resolve(box);

            // The tooltip resolves after the box is attached: an item the model leaves nameless is
            // named by the element that owns it, which the attachment is what establishes.
            Attach(box, node, parentBox, siblings, viewToBox);
            box.Tooltip = this.tooltipResolver.Resolve(box);

            foreach (var child in node.PersistedChildren)
            {
                this.BuildNode(child, position, box, siriusElement, siblings, viewToBox);
            }

            PlaceTitle(box);

            if (siriusElement is SiriusDiagramModel.IDNodeList)
            {
                this.ApplyListContainerLayout(box);
            }
        }

        /// <summary>
        /// Positions a box's title. An outside label (a caption below an icon, a border label)
        /// keeps its persisted geometry. A childless box centers its title in the shape — Capella's
        /// inside label, whose persisted text bounds are a render artifact. A box with children —
        /// a container or a ported function — pins its title to the top band, centered
        /// horizontally, so it sits above the children instead of overlapping them.
        /// </summary>
        /// <param name="box">the box whose title is placed</param>
        private static void PlaceTitle(Box box)
        {
            if (box.Label is not { } label)
            {
                return;
            }

            if (label.Position is { } labelPosition && !Contains(box, labelPosition))
            {
                return;
            }

            label.Position = null;
            label.Width = null;
            label.Height = null;
            label.PinTop = box.Children.Count > 0;
        }

        /// <summary>
        /// The trimmed text of an edge's begin/end label when it carries a real value, or
        /// <c>null</c> when it is absent or Capella's <c>"."</c> placeholder (persisted for an
        /// end label a mapping declares but the element leaves empty — it must not render).
        /// </summary>
        /// <param name="label">the raw persisted begin/end label, or <c>null</c></param>
        /// <returns>the meaningful label text, or <c>null</c></returns>
        private static string? MeaningfulLabel(string? label)
        {
            var trimmed = label?.Trim();
            return string.IsNullOrEmpty(trimmed) || trimmed == "." ? null : trimmed;
        }

        /// <summary>
        /// The metaclass-icon path of a label — Capella prefixes labels with the small icon of
        /// the semantic element's type — or <c>null</c> when there is no semantic element or the
        /// Sirius label style suppresses the icon (<c>showIcon="false"</c>, as workspace-image
        /// styles persist).
        /// </summary>
        /// <param name="semanticElement">the resolved Capella semantic element, or <c>null</c></param>
        /// <param name="labelStyle">the Sirius label style governing the label, or <c>null</c></param>
        /// <returns>the icon path (e.g. <c>Class.png</c>), or <c>null</c></returns>
        private static string? TypeIconPath(object? semanticElement, SiriusViewpoint.IBasicLabelStyle? labelStyle)
        {
            if (semanticElement == null || labelStyle?.ShowIcon == false)
            {
                return null;
            }

            return $"{semanticElement.GetType().Name}.png";
        }

        /// <summary>
        /// The height a box needs for its label beyond the line of text itself.
        /// </summary>
        private const double ListTitlePadding = 12;

        /// <summary>
        /// The width of a list container beyond its title and the title's icon.
        /// </summary>
        private const double ListTitleMargin = 5;

        /// <summary>
        /// The horizontal inset of a list item row from the container's edge.
        /// </summary>
        private const double ListItemIndent = 6;

        /// <summary>
        /// The height of a list item row, which is that of its icon.
        /// </summary>
        private const double ListRowHeight = LabelIcon.Size;

        /// <summary>
        /// The height below the title of a list container without items.
        /// </summary>
        private const double EmptyListHeight = 12;

        /// <summary>
        /// Lays out a list container (a <c>DNodeList</c> — a class, enumeration or interface):
        /// Capella auto-sizes these from their content, persisting only a position, and stacks the
        /// <c>DNodeListElement</c> children as left-aligned rows in a compartment below the title.
        /// The size is estimated from the title and item texts when unpersisted (a persisted size
        /// is kept), the title centers in its compartment above a separator rule, and the item
        /// rows become transparent single-line boxes.
        /// </summary>
        /// <param name="box">the list container's built box, its children in place</param>
        private void ApplyListContainerLayout(Box box)
        {
            var titleFontSize = box.Style.Resolved.FontSize;
            var titleHeight = box.Label == null ? ListItemIndent : this.stackLayout.TitleHeight(titleFontSize, 1);
            var items = box.Children.Where(child => child.SiriusElement is SiriusDiagramModel.IDNodeListElement).ToList();

            if (box.Width == null)
            {
                var width = this.TextWidth(box.Label, box) + ListTitleMargin;
                foreach (var item in items)
                {
                    width = Math.Max(width, this.TextWidth(item.Label, item) + (2 * ListItemIndent));
                }

                box.Width = Math.Max(50, width);
            }

            var rowTop = box.Position.Y + titleHeight + 1;
            foreach (var item in items)
            {
                var rowHeight = Math.Max(ListRowHeight, this.textMetrics.LineHeight(item.Style.Resolved.FontSize));
                item.Position = new Point(box.Position.X + ListItemIndent, rowTop);
                item.Width = box.Width - (2 * ListItemIndent);
                item.Height = rowHeight;
                item.Style.Resolved.FillColor = null;
                item.Style.Resolved.GradientColor = null;
                item.Style.Resolved.StrokeWidth = 0;

                if (item.Label is { } itemLabel)
                {
                    itemLabel.Position = new Point(item.Position.X, this.LabelTop(item, rowTop + (rowHeight / 2)));
                    itemLabel.Width = null;
                    itemLabel.Height = null;
                }

                rowTop += rowHeight;
            }

            box.Height ??= items.Count == 0 ? titleHeight + EmptyListHeight : rowTop - box.Position.Y + 1;

            // The title centers in its own compartment (not the whole box), the icon included.
            if (box.Label is { } title)
            {
                title.Position = new Point(box.Position.X + Math.Max(2, (box.Width.Value - this.TextWidth(title, box)) / 2), this.LabelTop(box, box.Position.Y + (titleHeight / 2)));
                title.Width = null;
                title.Height = null;

                AddSeparator(box, $"{box.Identifier}-title-separator", box.Position.Y + titleHeight);
            }
        }

        /// <summary>
        /// Adds the separator rule above a compartment of a container, drawn as a synthetic
        /// horizontal line child in the container's stroke color.
        /// </summary>
        /// <param name="box">the container, its width known</param>
        /// <param name="identifier">the identifier of the separator</param>
        /// <param name="y">the absolute y of the rule</param>
        internal static void AddSeparator(Box box, string identifier, double y)
        {
            var separator = new Box(identifier, new Point(box.Position.X, y), new NotationModel.Node(), new Style(null, new List<NotationModel.IStyle>()))
            {
                Width = box.Width,
                Height = 0,
            };
            separator.Style.Resolved.Shape = ShapeKind.Line;
            separator.Style.Resolved.FillColor = null;
            separator.Style.Resolved.StrokeColor = box.Style.Resolved.StrokeColor;
            separator.Style.Resolved.StrokeWidth = 1;
            box.Add(separator);
        }

        /// <summary>
        /// The width of a label on one line, with its icon.
        /// </summary>
        /// <param name="label">the label, or <c>null</c></param>
        /// <param name="box">the box the label belongs to, supplying the font</param>
        /// <returns>the width, in pixels; zero without a label</returns>
        private double TextWidth(Label? label, Box box)
        {
            var style = box.Style.Resolved;

            return this.textMetrics.Width(label?.Text, style.FontSize, style.Bold) + (label?.IconPath == null ? 0 : LabelIcon.Space);
        }

        /// <summary>
        /// The vertical position of a one-line label whose capitals are centred at a given height.
        /// </summary>
        /// <param name="box">the box the label belongs to, supplying the font</param>
        /// <param name="centerY">the height of the centre</param>
        /// <returns>the position of the label's top</returns>
        private double LabelTop(Box box, double centerY)
        {
            var fontSize = box.Style.Resolved.FontSize;

            return centerY + this.textMetrics.MiddleToBaseline(fontSize) - FontSize.ToPixels(fontSize);
        }

        /// <summary>
        /// The GMF default footprint of a border port. Capella persists an unsized port as the
        /// <c>1×1</c> sentinel (or nothing) but renders its glyph at this size; giving the port
        /// this footprint keeps the glyph visible and its attached edges anchored.
        /// </summary>
        private const double PortFootprint = 10;

        /// <summary>
        /// The floor a synthesized node size never drops below, so a box with neither children nor
        /// a label still occupies the default footprint rather than collapsing.
        /// </summary>
        private const double MinNodeSize = 10;

        /// <summary>
        /// Synthesizes the unpersisted sizes of the built boxes. Overridden to a no-op by a
        /// representation kind whose layout keeps unpersisted sizes meaningful — a sequence diagram
        /// persists every element's absolute bounds and routes a self-message against a target left
        /// unsized on purpose, so it must not synthesize.
        /// </summary>
        /// <param name="rootBoxes">the top-level boxes, with their children</param>
        protected virtual void SynthesizeUnpersistedSizes(IReadOnlyList<Box> rootBoxes)
        {
            this.SynthesizeSizes(rootBoxes);
        }

        /// <summary>
        /// Synthesizes the sizes Capella auto-computes and never persists (the GMF <c>-1</c>
        /// sentinel), depth-first so a container sizes after its children: a border port takes the
        /// default footprint, and any other auto-sized box grows to the extent of its children and
        /// its own label, so a function, component or state renders at its content size instead of
        /// the collapsed default footprint. A persisted size is always kept, per dimension. The
        /// regions of a state are placed here too, because where they go depends on their sizes.
        /// </summary>
        /// <param name="boxes">the boxes to size, with their children</param>
        private void SynthesizeSizes(IEnumerable<Box> boxes)
        {
            foreach (var box in boxes)
            {
                this.SynthesizeSizes(box.Children);

                if (this.stackLayout.AppliesTo(box))
                {
                    this.stackLayout.Apply(box);
                }
                else
                {
                    this.EnsureSize(box);
                }
            }
        }

        /// <summary>
        /// Fills a box's unpersisted width and height. A border port takes the GMF default
        /// footprint, replacing the <c>1×1</c> sentinel. Any other auto-sized box takes, per
        /// dimension, the greater of its children's extent and its own label's estimated size (and
        /// never less than the floor), so its title and children stay inside.
        /// </summary>
        /// <param name="box">the box to size</param>
        private void EnsureSize(Box box)
        {
            if (box.SemanticElement is Auriga.Model.Information.IPort)
            {
                box.Width = box.Width is null or <= 1 ? PortFootprint : box.Width;
                box.Height = box.Height is null or <= 1 ? PortFootprint : box.Height;
                return;
            }

            if (box.Width == null)
            {
                var childrenRight = box.Children.Count == 0 ? box.Position.X : box.Children.Max(child => child.Position.X + (child.Width ?? 0));
                var fromLabel = box.Label == null ? 0 : this.TextWidth(box.Label, box) + (2 * ListItemIndent);
                box.Width = Math.Max(Math.Max(childrenRight - box.Position.X, fromLabel), MinNodeSize);
            }

            if (box.Height == null)
            {
                var childrenBottom = box.Children.Count == 0 ? box.Position.Y : box.Children.Max(child => child.Position.Y + (child.Height ?? 0));
                var fromLabel = box.Label == null ? 0 : this.textMetrics.LineHeight(box.Style.Resolved.FontSize) + ListTitlePadding;
                box.Height = Math.Max(Math.Max(childrenBottom - box.Position.Y, fromLabel), MinNodeSize);
            }
        }

        /// <summary>
        /// Rotates every port glyph to the border side it sits on, depth-first: a port is a border
        /// node of its parent, and its glyph — drawn pointing into (an input) or out of (an output)
        /// the box from the top by default — is turned so the arrow crosses whichever border the
        /// port actually sits on. The four glyph variants already encode the in/out direction, so
        /// the rotation depends only on the side.
        /// </summary>
        /// <param name="boxes">the boxes whose port children are oriented</param>
        private static void OrientPortGlyphs(IEnumerable<Box> boxes)
        {
            foreach (var box in boxes)
            {
                foreach (var port in box.Children.Where(child => child.SemanticElement is Auriga.Model.Information.IPort))
                {
                    port.Style.Resolved.ImageRotation = PortRotation(box, port);
                }

                OrientPortGlyphs(box.Children);
            }
        }

        /// <summary>
        /// The clockwise rotation of a port glyph, chosen by the border of its parent the port's
        /// centre lies nearest: the top border keeps the native orientation, and each further side
        /// clockwise adds a quarter turn (right 90°, bottom 180°, left 270°).
        /// </summary>
        /// <param name="parent">the box the port borders</param>
        /// <param name="port">the border-node port</param>
        /// <returns>the rotation in degrees</returns>
        private static double PortRotation(Box parent, Box port)
        {
            var centreX = port.Position.X + ((port.Width ?? 0) / 2);
            var centreY = port.Position.Y + ((port.Height ?? 0) / 2);
            var toTop = Math.Abs(centreY - parent.Position.Y);
            var toRight = Math.Abs(centreX - (parent.Position.X + (parent.Width ?? 0)));
            var toBottom = Math.Abs(centreY - (parent.Position.Y + (parent.Height ?? 0)));
            var toLeft = Math.Abs(centreX - parent.Position.X);

            // Take the nearest border, ties resolving clockwise from the top (top, then right,
            // bottom, left) — only a strictly smaller distance moves the choice on.
            var angle = 0d;
            var nearest = toTop;
            if (toRight < nearest)
            {
                nearest = toRight;
                angle = 90;
            }

            if (toBottom < nearest)
            {
                nearest = toBottom;
                angle = 180;
            }

            return toLeft < nearest ? 270 : angle;
        }

        /// <summary>
        /// Applies a Sirius <c>AbsoluteBoundsFilter</c> when the element carries one: Sirius
        /// persists the layout of sequence-diagram elements (instance roles, executions, states,
        /// fragments) in the filter, in absolute coordinates — the GMF child coordinates are only
        /// render-time artifacts there, so the filter is the layout truth.
        /// </summary>
        /// <param name="siriusElement">the Sirius element the view displays, or <c>null</c></param>
        /// <param name="position">the accumulated relative position, replaced by the filter's</param>
        /// <param name="width">the persisted width, replaced by the filter's</param>
        /// <param name="height">the persisted height, replaced by the filter's</param>
        /// <returns>true when a filter applied</returns>
        private static bool ApplyAbsoluteBounds(SiriusDiagramModel.IDDiagramElement? siriusElement, ref Point position, ref double? width, ref double? height)
        {
            var absoluteBounds = siriusElement?.GraphicalFilters.OfType<SiriusDiagramModel.IAbsoluteBoundsFilter>().FirstOrDefault();
            if (absoluteBounds == null)
            {
                return false;
            }

            position = new Point(absoluteBounds.X ?? position.X, absoluteBounds.Y ?? position.Y);
            width = Dimension(absoluteBounds.Width) ?? width;
            height = Dimension(absoluteBounds.Height) ?? height;
            return true;
        }

        /// <summary>
        /// The text of a GMF note (a node of type <c>Note</c>): the note shape's own
        /// <c>description</c>, or — when the note is a plain <c>Node</c> rather than a <c>Shape</c>,
        /// as an <c>[LCBD]</c>'s annotation notes persist it — the description carried by its
        /// <c>ShapeStyle</c>. <c>null</c> when neither carries text (an empty note).
        /// </summary>
        /// <param name="node">the notation node</param>
        /// <returns>the note text, or <c>null</c></returns>
        private static string? NoteText(NotationModel.INode node)
        {
            if (node is NotationModel.IShape shape && !string.IsNullOrEmpty(shape.Description))
            {
                return shape.Description;
            }

            return node.Styles
                .OfType<NotationModel.IShapeStyle>()
                .Select(style => style.Description)
                .FirstOrDefault(description => !string.IsNullOrEmpty(description));
        }

        /// <summary>
        /// Builds the box of a GMF note: its shape styles (and, when the note is a <c>Shape</c>, its
        /// own fill/font attributes) supply the styling, and its text becomes a left-aligned label
        /// wrapped to the note's width.
        /// </summary>
        /// <param name="node">the notation node</param>
        /// <param name="noteText">the resolved note text</param>
        /// <param name="position">the absolute position</param>
        /// <param name="width">the persisted width</param>
        /// <param name="height">the persisted height</param>
        /// <returns>the note box, style resolved</returns>
        private Box BuildNote(NotationModel.INode node, string noteText, Point position, double? width, double? height)
        {
            var styleSources = node is NotationModel.IShape noteShape
                ? node.Styles.Concat(new NotationModel.IStyle[] { noteShape })
                : node.Styles;

            var note = new Box(node.Id ?? string.Empty, position, node, BuildStyle(null, styleSources))
            {
                Width = width,
                Height = height,
                Label = new Label(noteText)
                {
                    Position = position + new Point(4, 2),
                    Width = Math.Max(1, (width ?? 100) - 8),
                },
            };

            note.Style.Resolved = this.styleResolver.Resolve(note);
            note.Style.Resolved.Shape = ShapeKind.Note;
            return note;
        }

        /// <summary>
        /// Folds an auxiliary node — a label or compartment, recognizable by carrying no Sirius
        /// element of its own — into the enclosing box: a childless label node contributes its
        /// geometry to the box's label, a compartment's children keep nesting into the box, and
        /// edges attaching to the auxiliary view route to the enclosing box.
        /// </summary>
        /// <param name="node">the auxiliary notation node</param>
        /// <param name="position">the node's absolute position</param>
        /// <param name="width">the node's persisted width</param>
        /// <param name="height">the node's persisted height</param>
        /// <param name="parentBox">the enclosing box, or <c>null</c> at the diagram level</param>
        /// <param name="parentSiriusElement">the Sirius element the parent view displays</param>
        /// <param name="siblings">the list a nested real box is added to when there is no enclosing box</param>
        /// <param name="viewToBox">the notation-view-to-box map</param>
        private void FoldAuxiliaryNode(NotationModel.INode node, Point position, double? width, double? height, Box? parentBox, object? parentSiriusElement, List<Box> siblings, Dictionary<NotationModel.IView, Box> viewToBox)
        {
            if (parentBox != null)
            {
                if (node.PersistedChildren.Count == 0 && node.LayoutConstraint is NotationModel.ILocation && parentBox.Label is { Position: null } label)
                {
                    label.Position = position;
                    label.Width = width;
                    label.Height = height;
                }

                viewToBox[node] = parentBox;
            }

            var childOrigin = IsFreeFormCompartment(node, parentSiriusElement) ? position + CompartmentInset : position;

            foreach (var child in node.PersistedChildren)
            {
                this.BuildNode(child, childOrigin, parentBox, parentSiriusElement, siblings, viewToBox);
            }
        }

        /// <summary>
        /// The offset between a container's top-left corner and the origin its compartment's
        /// children are positioned against: the border and margin Sirius draws around the content.
        /// It is not persisted, but the bendpoints of an edge record each point relative to both
        /// ends, and between a nested and a top-level element those differ by exactly this much.
        /// </summary>
        private static readonly Point CompartmentInset = new(5, 6);

        /// <summary>
        /// The GMF visual id of the compartment of a top-level Sirius container.
        /// </summary>
        private const string ContainerCompartmentType = "7001";

        /// <summary>
        /// The GMF visual id of the compartment of a Sirius container nested in another container.
        /// </summary>
        private const string NestedContainerCompartmentType = "7002";

        /// <summary>
        /// Whether an auxiliary node is the compartment of a container whose children carry their
        /// own positions. The regions of a stack are placed by the stack instead, and a border node
        /// is a child of the container itself, so neither is inset.
        /// </summary>
        /// <param name="node">the auxiliary notation node</param>
        /// <param name="siriusElement">the Sirius element the enclosing view displays</param>
        /// <returns>true when the node's children are inset from the container's corner</returns>
        private static bool IsFreeFormCompartment(NotationModel.INode node, object? siriusElement)
        {
            return node.Type is ContainerCompartmentType or NestedContainerCompartmentType
                && siriusElement is SiriusDiagramModel.IDNodeContainer container
                && container.ChildrenPresentation is not (SiriusDiagramModel.ContainerLayout.VerticalStack or SiriusDiagramModel.ContainerLayout.HorizontalStack);
        }

        /// <summary>
        /// Attaches a built box to its enclosing box (or the top level) and registers its notation
        /// view for edge-end resolution.
        /// </summary>
        /// <param name="box">the built box</param>
        /// <param name="node">the notation node the box was built from</param>
        /// <param name="parentBox">the enclosing box, or <c>null</c> at the diagram level</param>
        /// <param name="siblings">the top-level list used when there is no enclosing box</param>
        /// <param name="viewToBox">the notation-view-to-box map</param>
        private static void Attach(Box box, NotationModel.INode node, Box? parentBox, List<Box> siblings, Dictionary<NotationModel.IView, Box> viewToBox)
        {
            if (parentBox != null)
            {
                parentBox.Add(box);
            }
            else
            {
                siblings.Add(box);
            }

            viewToBox[node] = box;
        }

        /// <summary>
        /// Whether a point lies within the box's bounds.
        /// </summary>
        /// <param name="box">the box</param>
        /// <param name="point">the point to test</param>
        /// <returns>true when the point is inside the box</returns>
        private static bool Contains(Box box, Point point)
        {
            return point.X >= box.Position.X
                && point.Y >= box.Position.Y
                && point.X <= box.Position.X + (box.Width ?? 0)
                && point.Y <= box.Position.Y + (box.Height ?? 0);
        }

        /// <summary>
        /// The perpendicular distance between the fanned-out routes of a coincident group. It is
        /// wide enough that the labels — which ride each route's midpoint — clear a line height when
        /// the run is near-horizontal (the offset then falls mostly along the vertical, spreading
        /// the stacked labels apart), so both the routes and their labels stay legible.
        /// </summary>
        private const double CoincidentEdgeGap = 16;

        /// <summary>
        /// Separates edges whose routes coincide: two exchanges between the same pair of boxes with
        /// no distinguishing bendpoints resolve to the same polyline and print their labels on top
        /// of one another. Each edge of a coincident group is shifted perpendicular to the run by a
        /// centred increment, fanning the group into distinct parallel routes; the labels follow,
        /// each riding its route's midpoint. A route and its reverse count as coincident, so a pair
        /// drawn in opposite directions along one chord is separated too.
        /// </summary>
        /// <param name="edges">the built edges, shifted in place</param>
        private static void SeparateCoincidentEdges(IReadOnlyList<Edge> edges)
        {
            foreach (var group in edges.Where(edge => edge.Route.Count >= 2).GroupBy(edge => RouteKey(edge.Route)))
            {
                var members = group.ToList();
                if (members.Count < 2)
                {
                    continue;
                }

                var route = members[0].Route;
                var perpendicular = Perpendicular(route[0], route[^1]);
                for (var i = 0; i < members.Count; i++)
                {
                    var offset = (i - ((members.Count - 1) / 2.0)) * CoincidentEdgeGap;
                    var shift = new Point(perpendicular.X * offset, perpendicular.Y * offset);
                    members[i].Route = members[i].Route.Select(point => point + shift).ToList();
                }
            }
        }

        /// <summary>
        /// A direction-independent key for a route: its points rounded to the pixel and ordered so
        /// that a route and its reverse share the key.
        /// </summary>
        /// <param name="route">the route points</param>
        /// <returns>the coincidence key</returns>
        private static string RouteKey(IReadOnlyList<Point> route)
        {
            var forward = string.Join(";", route.Select(point => $"{Math.Round(point.X)},{Math.Round(point.Y)}"));
            var reverse = string.Join(";", route.Reverse().Select(point => $"{Math.Round(point.X)},{Math.Round(point.Y)}"));
            return string.CompareOrdinal(forward, reverse) <= 0 ? forward : reverse;
        }

        /// <summary>
        /// The unit vector perpendicular to the run from one point to another, or zero when the
        /// points coincide.
        /// </summary>
        /// <param name="from">the run's start</param>
        /// <param name="to">the run's end</param>
        /// <returns>the perpendicular unit vector</returns>
        private static Point Perpendicular(Point from, Point to)
        {
            var deltaX = to.X - from.X;
            var deltaY = to.Y - from.Y;
            var length = Math.Sqrt((deltaX * deltaX) + (deltaY * deltaY));
            return length < 0.001 ? new Point(0, 0) : new Point(-deltaY / length, deltaX / length);
        }

        /// <summary>
        /// Builds the edge for a notation edge: its ends resolve through the view-to-box map, and
        /// its absolute route comes from the persisted relative bendpoints resolved against the
        /// source anchor (falling back to the target anchor when only the target end is known).
        /// </summary>
        /// <param name="notationEdge">the notation edge</param>
        /// <param name="viewToBox">the notation-view-to-box map</param>
        /// <param name="representationId">the uid of the representation being built, named by the geometry traces</param>
        /// <returns>the edge</returns>
        private Edge BuildEdge(NotationModel.IEdge notationEdge, Dictionary<NotationModel.IView, Box> viewToBox, string? representationId)
        {
            var siriusEdge = notationEdge.Element as SiriusDiagramModel.IDEdge;

            var source = FindBox(notationEdge.Source, viewToBox);
            var target = FindBox(notationEdge.Target, viewToBox);

            var route = this.BuildRoute(notationEdge, source, target, (siriusEdge?.OwnedStyle as SiriusDiagramModel.IEdgeStyle)?.RoutingStyle, representationId);

            var edge = new Edge(siriusEdge?.Id ?? notationEdge.Id ?? string.Empty, route, notationEdge, BuildStyle(siriusEdge, notationEdge.Styles))
            {
                Source = source,
                Target = target,
                SiriusElement = siriusEdge,
                SemanticElement = siriusEdge?.Target,
            };

            // Matching the name against a non-empty pattern also establishes that the edge itself is
            // there, so the style lookup below needs no further null check.
            if (siriusEdge?.Name is { Length: > 0 } edgeName)
            {
                edge.Label = new Label(edgeName)
                {
                    IconPath = TypeIconPath(edge.SemanticElement, siriusEdge.OwnedStyle?.CenterLabelStyle),
                };
            }

            // Association multiplicities and similar end texts persist as the DEdge's begin/end
            // labels, rendered near the respective route ends.
            if (MeaningfulLabel(siriusEdge?.BeginLabel) is { } beginLabel)
            {
                edge.BeginLabel = new Label(beginLabel);
            }

            if (MeaningfulLabel(siriusEdge?.EndLabel) is { } endLabel)
            {
                edge.EndLabel = new Label(endLabel);
            }

            edge.Style.Resolved = this.styleResolver.Resolve(edge);
            edge.Tooltip = this.tooltipResolver.Resolve(edge);

            // A note attachment is not a model relationship: Capella draws it as a thin dotted
            // line between the note and the element it annotates.
            if (string.Equals(notationEdge.Type, "NoteAttachment", StringComparison.Ordinal))
            {
                edge.Style.Resolved.Pattern = LinePattern.Dot;
            }

            // A breakdown-tree containment connector is a plain line: Capella draws no arrowhead on
            // it, so the filled default the metamodel would give it is cleared.
            if ((siriusEdge?.OwnedStyle as SiriusDiagramModel.IEdgeStyle)?.RoutingStyle == SiriusDiagramModel.EdgeRouting.Tree)
            {
                edge.Style.Resolved.SourceArrow = null;
                edge.Style.Resolved.TargetArrow = null;
            }

            return edge;
        }

        /// <summary>
        /// The persisted position offset of a view relative to its parent: the location part of its
        /// layout constraint, with an unpersisted coordinate contributing zero.
        /// </summary>
        /// <param name="constraint">the view's layout constraint, or <c>null</c></param>
        /// <returns>the relative offset</returns>
        internal static Point Offset(NotationModel.ILayoutConstraint? constraint)
        {
            return constraint is NotationModel.ILocation location
                ? new Point(location.X ?? 0, location.Y ?? 0)
                : new Point(0, 0);
        }

        /// <summary>
        /// The persisted size of a view: the size part of its layout constraint, with GMF's
        /// <c>-1</c> sentinel (and an absent value) mapping to <c>null</c> (no persisted size).
        /// </summary>
        /// <param name="constraint">the view's layout constraint, or <c>null</c></param>
        /// <returns>the persisted width and height</returns>
        internal static (double? Width, double? Height) Size(NotationModel.ILayoutConstraint? constraint)
        {
            return constraint is NotationModel.ISize size
                ? (Dimension(size.Width), Dimension(size.Height))
                : (null, null);
        }

        /// <summary>
        /// Maps a persisted dimension to its model value: <c>null</c> for an absent value or GMF's
        /// <c>-1</c> "not set" sentinel.
        /// </summary>
        /// <param name="value">the raw persisted dimension</param>
        /// <returns>the dimension, or <c>null</c> when not persisted</returns>
        private static double? Dimension(int? value)
        {
            return value is null or -1 ? null : value.Value;
        }

        /// <summary>
        /// Builds the absolute route polyline. GMF persists the connection's two endpoints as the
        /// first and last entries of the bendpoint list but recomputes them at render time (see
        /// <see cref="ObliqueRoute"/>), so the persisted first and last entries are stale artifacts.
        /// A Manhattan edge is the exception: its first and last entries are the ends Capella draws,
        /// so the route keeps every entry (see <see cref="ManhattanRoute"/>).
        /// When only one end resolves to a box, the artifact offsets are kept
        /// for the unknown end and the known end is clipped to its box; without any resolvable
        /// end the route is empty.
        /// </summary>
        /// <param name="notationEdge">the notation edge carrying the anchors and bendpoints</param>
        /// <param name="source">the source box, or <c>null</c> when the end does not resolve to one</param>
        /// <param name="target">the target box, or <c>null</c> when the end does not resolve to one</param>
        /// <param name="routing">the persisted routing style of the edge, or <c>null</c></param>
        /// <param name="representationId">the uid of the representation being built, named by the geometry traces</param>
        /// <returns>the absolute route polyline</returns>
        private IReadOnlyList<Point> BuildRoute(NotationModel.IEdge notationEdge, Box? source, Box? target, SiriusDiagramModel.EdgeRouting? routing, string? representationId)
        {
            // A tree connector (a breakdown-diagram containment edge) is rectilinear: Capella
            // discards the persisted bendpoints — stale artifacts that resolve far outside the
            // canvas — and routes the child onto a shared horizontal bus between the two rows,
            // then into the parent. Both ends must resolve to a box for the bus geometry to exist.
            if (routing == SiriusDiagramModel.EdgeRouting.Tree && source != null && target != null && TreeRoute(source, target) is { } treeRoute)
            {
                return treeRoute;
            }

            var persistedBendpoints = (notationEdge.Bendpoints as NotationModel.IRelativeBendpoints)?.Points;
            var bendpoints = ParseBendpoints(persistedBendpoints);
            this.ReportSkippedBendpoints(persistedBendpoints, bendpoints.Count, notationEdge, representationId);

            var sourceReference = source == null ? (Point?)null : this.AnchorPoint(source, notationEdge.SourceAnchor, representationId);
            var targetReference = target == null ? (Point?)null : this.AnchorPoint(target, notationEdge.TargetAnchor, representationId);

            if (sourceReference is { } refSource && targetReference is { } refTarget)
            {
                // A Manhattan edge follows its persisted route, ends included. Without a usable one
                // it is still rectilinear, between the facing sides of the two boxes, and not the
                // anchor-reference line that clips to a diagonal corner.
                if (routing == SiriusDiagramModel.EdgeRouting.Manhattan
                    && (ManhattanRoute(source!, target!, refSource, refTarget, bendpoints)
                        ?? (bendpoints.Count <= 2 ? OrthogonalRoute(source!, target!, refSource, refTarget) : null)) is { } orthogonal)
                {
                    return orthogonal;
                }

                return ObliqueRoute(source!, target!, refSource, refTarget, bendpoints);
            }

            if (bendpoints.Count > 0 && sourceReference is { } soleSource)
            {
                var route = bendpoints.Select(bendpoint => soleSource + bendpoint.SourceRelative).ToList();
                route[0] = route.Count > 1 ? ClipToBoundary(source!, soleSource, route[1]) : route[0];
                return route;
            }

            if (bendpoints.Count > 0 && targetReference is { } soleTarget)
            {
                var route = bendpoints.Select(bendpoint => soleTarget + bendpoint.TargetRelative).ToList();
                route[^1] = route.Count > 1 ? ClipToBoundary(target!, soleTarget, route[^2]) : route[^1];
                return route;
            }

            return Array.Empty<Point>();
        }

        /// <summary>
        /// The GMF visual id of a border node on a Sirius node.
        /// </summary>
        private const string NodeBorderNodeType = "3001";

        /// <summary>
        /// The GMF visual id of a border node on a Sirius container.
        /// </summary>
        private const string ContainerBorderNodeType = "3012";

        /// <summary>
        /// The deviation, in pixels, below which GMF moves the end of an edge level with the next
        /// point of its route, so that the segment is drawn exactly horizontal or vertical.
        /// </summary>
        private const double StraightLineTolerance = 10;

        /// <summary>
        /// The distance, in pixels, up to which a line that passes a corner of a box still meets it.
        /// </summary>
        private const double CornerTolerance = 0.5;

        /// <summary>
        /// The route of an edge without rectilinear routing: its persisted bends, and at each box the
        /// point where the line towards the next point crosses the border. The ends are computed the
        /// way GMF does it, from the anchors and not from the persisted first and last entries.
        /// </summary>
        /// <param name="source">the source box</param>
        /// <param name="target">the target box</param>
        /// <param name="sourceReference">the source anchor reference point</param>
        /// <param name="targetReference">the target anchor reference point</param>
        /// <param name="bendpoints">the persisted bendpoints, the two ends included</param>
        /// <returns>the absolute route</returns>
        private static IReadOnlyList<Point> ObliqueRoute(Box source, Box target, Point sourceReference, Point targetReference, List<(Point SourceRelative, Point TargetRelative)> bendpoints)
        {
            var bends = new List<Point>();

            for (var index = 1; index < bendpoints.Count - 1; index++)
            {
                // A bend is persisted relative to both ends. The nearer end counts the most, which
                // matters when the boxes are no longer as far apart as they were.
                var weight = index / (bendpoints.Count - 1d);
                var fromSource = sourceReference + bendpoints[index].SourceRelative;
                var fromTarget = targetReference + bendpoints[index].TargetRelative;
                var bend = WholePixels(new Point(fromSource.X + (weight * (fromTarget.X - fromSource.X)), fromSource.Y + (weight * (fromTarget.Y - fromSource.Y))));

                if (!Covers(source, bend) && !Covers(target, bend))
                {
                    bends.Add(bend);
                }
            }

            var start = AttachTo(source, sourceReference, bends.Count > 0 ? bends[0] : targetReference);
            var end = AttachTo(target, targetReference, bends.Count > 0 ? bends[^1] : start);

            // A bend can lie on the border, right where the edge attaches.
            var route = new List<Point> { WholePixels(start) };
            foreach (var point in bends.Append(WholePixels(end)))
            {
                if (Math.Abs(point.X - route[^1].X) > 0.001 || Math.Abs(point.Y - route[^1].Y) > 0.001)
                {
                    route.Add(point);
                }
            }

            // Where the borders of the two boxes cross or touch there is no line between them to
            // draw, so join the two anchors.
            return route.Count > 1 && (bends.Count > 0 || !Overlap(source, target))
                ? route
                : new[] { ClipToBoundary(source, sourceReference, targetReference), ClipToBoundary(target, targetReference, sourceReference) };
        }

        /// <summary>
        /// Rounds a point of a route to whole pixels, as GMF does.
        /// </summary>
        /// <param name="point">the point</param>
        /// <returns>the rounded point</returns>
        private static Point WholePixels(Point point)
        {
            return new Point(Math.Floor(point.X + 0.5), Math.Floor(point.Y + 0.5));
        }

        /// <summary>
        /// Whether two boxes overlap without one containing the other.
        /// </summary>
        /// <param name="first">the one box</param>
        /// <param name="second">the other box</param>
        /// <returns>true when they partly cover each other</returns>
        private static bool Overlap(Box first, Box second)
        {
            return first.Position.X < second.Position.X + (second.Width ?? 0)
                && second.Position.X < first.Position.X + (first.Width ?? 0)
                && first.Position.Y < second.Position.Y + (second.Height ?? 0)
                && second.Position.Y < first.Position.Y + (first.Height ?? 0)
                && !Encloses(first, second)
                && !Encloses(second, first);
        }

        /// <summary>
        /// Whether a box lies entirely within another.
        /// </summary>
        /// <param name="outer">the box that may enclose the other</param>
        /// <param name="inner">the box that may be enclosed</param>
        /// <returns>true when no part of the inner box is outside the outer one</returns>
        private static bool Encloses(Box outer, Box inner)
        {
            return Contains(outer, inner.Position)
                && Contains(outer, inner.Position + new Point(inner.Width ?? 0, inner.Height ?? 0));
        }

        /// <summary>
        /// Whether a box covers a bend, so that the route leaves it out. As in GMF, a bend on the left
        /// or bottom border is not covered, and one on the top or right border is.
        /// </summary>
        /// <param name="box">the box at an end of the edge</param>
        /// <param name="bend">the bend</param>
        /// <returns>true when the bend is left out</returns>
        private static bool Covers(Box box, Point bend)
        {
            return bend.X > box.Position.X
                && bend.Y >= box.Position.Y
                && bend.X <= box.Position.X + (box.Width ?? 0)
                && bend.Y < box.Position.Y + (box.Height ?? 0);
        }

        /// <summary>
        /// The point where an edge attaches to a box: where the line through the anchor and the next
        /// point of the route crosses the border, on the side of that next point. An anchor that is
        /// only slightly out of line is levelled first. A line that misses the box, as it can when
        /// the anchor lies outside the box, is replaced by the one through the centre.
        /// </summary>
        /// <param name="box">the box the edge attaches to</param>
        /// <param name="reference">the anchor reference point</param>
        /// <param name="next">the point of the route next to the box</param>
        /// <returns>the attachment point</returns>
        private static Point AttachTo(Box box, Point reference, Point next)
        {
            var levelled = Math.Abs(next.X - reference.X) < StraightLineTolerance ? new Point(next.X, reference.Y)
                : Math.Abs(next.Y - reference.Y) < StraightLineTolerance ? new Point(reference.X, next.Y)
                : reference;

            var centre = new Point(box.Position.X + ((box.Width ?? 0) / 2), box.Position.Y + ((box.Height ?? 0) / 2));

            return BorderCrossing(box, levelled, next) ?? BorderCrossing(box, centre, next) ?? centre;
        }

        /// <summary>
        /// The point where the line through two points crosses the border of a box.
        /// </summary>
        /// <param name="box">the box</param>
        /// <param name="from">a point of the line</param>
        /// <param name="next">another point of the line</param>
        /// <returns>the crossing nearest to <paramref name="next"/>, or <c>null</c> when the line misses the box</returns>
        private static Point? BorderCrossing(Box box, Point from, Point next)
        {
            var left = box.Position.X;
            var top = box.Position.Y;
            var right = left + (box.Width ?? 0);
            var bottom = top + (box.Height ?? 0);
            var deltaX = next.X - from.X;
            var deltaY = next.Y - from.Y;
            var crossings = new List<Point>();

            if (Math.Abs(deltaX) > 0.001)
            {
                crossings.AddRange(new[] { left, right }
                    .Select(side => new Point(side, from.Y + ((side - from.X) * deltaY / deltaX)))
                    .Where(point => point.Y >= top - CornerTolerance && point.Y <= bottom + CornerTolerance));
            }

            if (Math.Abs(deltaY) > 0.001)
            {
                crossings.AddRange(new[] { top, bottom }
                    .Select(side => new Point(from.X + ((side - from.Y) * deltaX / deltaY), side))
                    .Where(point => point.X >= left - CornerTolerance && point.X <= right + CornerTolerance));
            }

            return crossings.Count == 0
                ? null
                : crossings.OrderBy(point => Math.Abs(point.X - next.X) + Math.Abs(point.Y - next.Y)).First();
        }

        /// <summary>
        /// Whether a box is a border node: a port, or another pin on the border of its parent.
        /// </summary>
        /// <param name="box">the box</param>
        /// <returns>true when the notation view is a border node</returns>
        internal static bool IsBorderNode(Box box)
        {
            return box.NotationView.Type is NodeBorderNodeType or ContainerBorderNodeType;
        }

        /// <summary>
        /// The rectilinear route of a breakdown-tree containment edge: a vertical stub from the
        /// child's facing edge onto a horizontal bus midway between the two rows, along the bus to
        /// the parent's centre, then a vertical stub into the parent's facing edge — the org-chart
        /// shape Capella draws, with every sibling of a parent sharing the bus and the parent stub.
        /// The child is the source and the parent the target (the folding arrow lands on it).
        /// Returns <c>null</c> when the boxes overlap vertically, so the caller keeps the generic
        /// route rather than an ill-defined bus.
        /// </summary>
        /// <param name="source">the child box (the edge's source)</param>
        /// <param name="target">the parent box (the edge's target)</param>
        /// <returns>the tree route, or <c>null</c> when no vertical bus is well-defined</returns>
        private static IReadOnlyList<Point>? TreeRoute(Box source, Box target)
        {
            var childCentreX = source.Position.X + ((source.Width ?? 0) / 2);
            var parentCentreX = target.Position.X + ((target.Width ?? 0) / 2);
            var childTop = source.Position.Y;
            var childBottom = source.Position.Y + (source.Height ?? 0);
            var parentTop = target.Position.Y;
            var parentBottom = target.Position.Y + (target.Height ?? 0);

            double childEdge;
            double parentEdge;
            if (parentBottom <= childTop)
            {
                // The parent sits above the child: the bus runs between them.
                childEdge = childTop;
                parentEdge = parentBottom;
            }
            else if (childBottom <= parentTop)
            {
                // The parent sits below the child.
                childEdge = childBottom;
                parentEdge = parentTop;
            }
            else
            {
                return null;
            }

            var busY = (childEdge + parentEdge) / 2;

            return SimplifyRoute(new[]
            {
                new Point(childCentreX, childEdge),
                new Point(childCentreX, busY),
                new Point(parentCentreX, busY),
                new Point(parentCentreX, parentEdge),
            });
        }

        /// <summary>
        /// The deviation, in pixels, up to which a persisted segment counts as axis-aligned and the
        /// two ends of a route count as agreeing: GMF persists bendpoints as whole pixels.
        /// </summary>
        private const double RouteTolerance = 2;

        /// <summary>
        /// The persisted route of a Manhattan edge, every bendpoint entry included. The first and
        /// last entries are where Capella attaches the edge, which is generally not where a line
        /// from the anchor would leave the box: dropping them slants the outer segments. Each entry
        /// is resolved against the source, and the last one against the target, so an edge between
        /// boxes whose rendered distance differs from the persisted one (an auto-sized box) still
        /// reaches both.
        /// </summary>
        /// <param name="source">the source box</param>
        /// <param name="target">the target box</param>
        /// <param name="sourceReference">the source anchor reference point</param>
        /// <param name="targetReference">the target anchor reference point</param>
        /// <param name="bendpoints">the persisted bendpoints</param>
        /// <returns>
        /// the rectilinear route, or <c>null</c> when fewer than two entries are persisted, when they
        /// are not rectilinear, or when an end does not lie at its box
        /// </returns>
        private static IReadOnlyList<Point>? ManhattanRoute(Box source, Box target, Point sourceReference, Point targetReference, List<(Point SourceRelative, Point TargetRelative)> bendpoints)
        {
            if (bendpoints.Count < 2)
            {
                return null;
            }

            var squareRoute = SquareRoute(bendpoints.Select(bendpoint => sourceReference + bendpoint.SourceRelative).ToList());
            if (squareRoute == null)
            {
                return null;
            }

            // Without the entries along a straight run, so that a segment always runs across the next.
            var route = SimplifyRoute(squareRoute).ToList();

            var end = targetReference + bendpoints[^1].TargetRelative;
            var vertical = IsVertical(route[^2], route[^1]);

            if (route.Count > 2)
            {
                // Move the last segment onto the target's end; the segment before it runs across,
                // so it only changes length.
                route[^2] = vertical ? new Point(end.X, route[^2].Y) : new Point(route[^2].X, end.Y);
                route[^1] = end;
            }
            else if (Math.Abs(vertical ? end.X - route[0].X : end.Y - route[0].Y) <= RouteTolerance)
            {
                route[^1] = vertical ? new Point(route[0].X, end.Y) : new Point(end.X, route[0].Y);
            }
            else
            {
                route = Elbow(route[0].X, route[0].Y, end.X, end.Y, vertical).ToList();
            }

            if (!SnapStart(source, route))
            {
                return null;
            }

            route.Reverse();
            var attached = SnapStart(target, route);
            route.Reverse();

            return attached ? SimplifyRoute(route) : null;
        }

        /// <summary>
        /// Makes a persisted route exactly rectilinear, levelling the small deviation a segment
        /// can carry and dropping entries that repeat the point before them.
        /// </summary>
        /// <param name="points">the absolute persisted points</param>
        /// <returns>the levelled route, or <c>null</c> when it is not rectilinear or has no length</returns>
        private static List<Point>? SquareRoute(List<Point> points)
        {
            var route = new List<Point> { points[0] };

            foreach (var point in points.Skip(1))
            {
                var last = route[^1];
                var deltaX = Math.Abs(point.X - last.X);
                var deltaY = Math.Abs(point.Y - last.Y);

                if (deltaX < 0.001 && deltaY < 0.001)
                {
                    continue;
                }

                if (Math.Min(deltaX, deltaY) > RouteTolerance)
                {
                    return null;
                }

                route.Add(deltaX <= deltaY ? new Point(last.X, point.Y) : new Point(point.X, last.Y));
            }

            return route.Count < 2 ? null : route;
        }

        /// <summary>
        /// Moves the start of a rectilinear route along its first segment onto the side of the box
        /// the segment leaves through, first dropping the leading points a bend inside the box
        /// makes redundant.
        /// </summary>
        /// <param name="box">the box the route starts at</param>
        /// <param name="route">the route, changed in place</param>
        /// <returns>false when the first segment does not leave through a side of the box</returns>
        private static bool SnapStart(Box box, List<Point> route)
        {
            var left = box.Position.X;
            var top = box.Position.Y;
            var right = left + (box.Width ?? 0);
            var bottom = top + (box.Height ?? 0);

            while (route.Count > 2 && route[1].X > left && route[1].X < right && route[1].Y > top && route[1].Y < bottom)
            {
                route.RemoveAt(0);
            }

            var start = route[0];
            var next = route[1];

            if (IsVertical(start, next))
            {
                var side = next.Y > start.Y ? bottom : top;
                if (start.X < left - RouteTolerance || start.X > right + RouteTolerance || (next.Y - side) * (next.Y - start.Y) < 0)
                {
                    return false;
                }

                route[0] = new Point(start.X, side);
                return true;
            }

            var edge = next.X > start.X ? right : left;
            if (start.Y < top - RouteTolerance || start.Y > bottom + RouteTolerance || (next.X - edge) * (next.X - start.X) < 0)
            {
                return false;
            }

            route[0] = new Point(edge, start.Y);
            return true;
        }

        /// <summary>
        /// Whether the segment between two points of a rectilinear route is vertical.
        /// </summary>
        /// <param name="from">the segment's start</param>
        /// <param name="to">the segment's end</param>
        /// <returns>true when the segment runs more along y than along x</returns>
        private static bool IsVertical(Point from, Point to)
        {
            return Math.Abs(to.Y - from.Y) > Math.Abs(to.X - from.X);
        }

        /// <summary>
        /// The rectilinear route of a Manhattan edge without a usable persisted route: the connector
        /// leaves the source's facing side and enters the target's facing side — the side chosen by
        /// which gap the boxes sit across — at each end's persisted anchor position along that side
        /// (its middle when the anchor lies on another side, and so says nothing about it), turning
        /// once on the mid-line between them. So a stacked pair with aligned anchors joins by a
        /// clean vertical (or a side-by-side pair by a horizontal), a pair with offset anchors by a
        /// rectilinear step, and neither by a diagonal corner-to-corner line — while the persisted
        /// anchor (an off-centre connection) is honoured. Returns <c>null</c> when the boxes overlap
        /// on both axes, so the caller keeps the generic route.
        /// </summary>
        /// <param name="source">the source box</param>
        /// <param name="target">the target box</param>
        /// <param name="sourceAnchor">the source anchor reference point, positioning the exit along its side</param>
        /// <param name="targetAnchor">the target anchor reference point, positioning the entry along its side</param>
        /// <returns>the orthogonal route, or <c>null</c> when no facing corridor is well-defined</returns>
        private static IReadOnlyList<Point>? OrthogonalRoute(Box source, Box target, Point sourceAnchor, Point targetAnchor)
        {
            var sourceRight = source.Position.X + (source.Width ?? 0);
            var sourceBottom = source.Position.Y + (source.Height ?? 0);
            var targetRight = target.Position.X + (target.Width ?? 0);
            var targetBottom = target.Position.Y + (target.Height ?? 0);

            var sourceX = AlongSide(sourceAnchor.X, source.Position.X, sourceRight);
            var targetX = AlongSide(targetAnchor.X, target.Position.X, targetRight);

            if (target.Position.Y >= sourceBottom)
            {
                return Elbow(sourceX, sourceBottom, targetX, target.Position.Y, vertical: true);
            }

            if (source.Position.Y >= targetBottom)
            {
                return Elbow(sourceX, source.Position.Y, targetX, targetBottom, vertical: true);
            }

            var sourceY = AlongSide(sourceAnchor.Y, source.Position.Y, sourceBottom);
            var targetY = AlongSide(targetAnchor.Y, target.Position.Y, targetBottom);

            if (target.Position.X >= sourceRight)
            {
                return Elbow(sourceRight, sourceY, target.Position.X, targetY, vertical: false);
            }

            if (source.Position.X >= targetRight)
            {
                return Elbow(source.Position.X, sourceY, targetRight, targetY, vertical: false);
            }

            return null;
        }

        /// <summary>
        /// The position at which an edge attaches along a side of a box: that of the anchor, or the
        /// middle when the anchor lies at either end of the side, which would be a corner.
        /// </summary>
        /// <param name="anchor">the anchor's coordinate along the side</param>
        /// <param name="start">the coordinate at which the side starts</param>
        /// <param name="end">the coordinate at which the side ends</param>
        /// <returns>the coordinate to attach at</returns>
        private static double AlongSide(double anchor, double start, double end)
        {
            return anchor <= start + 0.001 || anchor >= end - 0.001 ? (start + end) / 2 : anchor;
        }

        /// <summary>
        /// A one-turn orthogonal connector between two side points: it runs out of the first point
        /// along the facing axis to the mid-line, across, then into the second point. A pair whose
        /// facing centres align on the crossing axis collapses to a single straight segment.
        /// </summary>
        /// <param name="fromX">the exit point's x</param>
        /// <param name="fromY">the exit point's y</param>
        /// <param name="toX">the entry point's x</param>
        /// <param name="toY">the entry point's y</param>
        /// <param name="vertical">true when the boxes are stacked (the corridor runs vertically)</param>
        /// <returns>the orthogonal route</returns>
        private static IReadOnlyList<Point> Elbow(double fromX, double fromY, double toX, double toY, bool vertical)
        {
            if (vertical)
            {
                var midY = (fromY + toY) / 2;
                return SimplifyRoute(new[] { new Point(fromX, fromY), new Point(fromX, midY), new Point(toX, midY), new Point(toX, toY) });
            }

            var midX = (fromX + toX) / 2;
            return SimplifyRoute(new[] { new Point(fromX, fromY), new Point(midX, fromY), new Point(midX, toY), new Point(toX, toY) });
        }

        /// <summary>
        /// Simplifies a rectilinear route: drops consecutive duplicate points and axis-aligned
        /// collinear midpoints, so a connector whose facing centres align on the crossing axis
        /// collapses to a single straight segment rather than carrying a redundant turn.
        /// </summary>
        /// <param name="points">the route points</param>
        /// <returns>the simplified route</returns>
        private static IReadOnlyList<Point> SimplifyRoute(IReadOnlyList<Point> points)
        {
            var result = new List<Point> { points[0] };
            for (var i = 1; i < points.Count; i++)
            {
                var point = points[i];
                if (Math.Abs(point.X - result[^1].X) < 0.001 && Math.Abs(point.Y - result[^1].Y) < 0.001)
                {
                    continue;
                }

                if (result.Count >= 2)
                {
                    var previous = result[^2];
                    var last = result[^1];
                    var collinearVertical = Math.Abs(previous.X - last.X) < 0.001 && Math.Abs(last.X - point.X) < 0.001;
                    var collinearHorizontal = Math.Abs(previous.Y - last.Y) < 0.001 && Math.Abs(last.Y - point.Y) < 0.001;
                    if (collinearVertical || collinearHorizontal)
                    {
                        result[^1] = point;
                        continue;
                    }
                }

                result.Add(point);
            }

            return result;
        }

        /// <summary>
        /// The point where the segment from an anchor reference point toward the adjacent route
        /// point crosses the box's boundary — the endpoint GMF's slidable anchor computes at
        /// render time. When the segment never crosses the boundary (the reference sits on the
        /// boundary already facing outward, the adjacent point lies inside the box, or the
        /// geometry is degenerate) the reference point itself stands.
        /// </summary>
        /// <param name="box">the box the edge end attaches to</param>
        /// <param name="reference">the anchor reference point, on or in the box</param>
        /// <param name="toward">the adjacent route point the edge heads to</param>
        /// <returns>the boundary crossing, or the reference point</returns>
        private static Point ClipToBoundary(Box box, Point reference, Point toward)
        {
            var deltaX = toward.X - reference.X;
            var deltaY = toward.Y - reference.Y;

            double exitX;
            if (deltaX > 0)
            {
                exitX = (box.Position.X + (box.Width ?? 0) - reference.X) / deltaX;
            }
            else if (deltaX < 0)
            {
                exitX = (box.Position.X - reference.X) / deltaX;
            }
            else
            {
                exitX = double.PositiveInfinity;
            }

            double exitY;
            if (deltaY > 0)
            {
                exitY = (box.Position.Y + (box.Height ?? 0) - reference.Y) / deltaY;
            }
            else if (deltaY < 0)
            {
                exitY = (box.Position.Y - reference.Y) / deltaY;
            }
            else
            {
                exitY = double.PositiveInfinity;
            }

            var exit = Math.Min(exitX, exitY);

            if (double.IsInfinity(exit) || exit < 0 || exit >= 1)
            {
                return reference;
            }

            return reference + new Point(exit * deltaX, exit * deltaY);
        }

        /// <summary>
        /// The absolute anchor point on a box: the box position plus the anchor fraction of its
        /// persisted size. A missing or non-identity anchor is the GMF default, the view's center;
        /// an unpersisted dimension contributes no offset.
        /// </summary>
        /// <param name="box">the box the edge end attaches to</param>
        /// <param name="anchor">the persisted anchor, or <c>null</c></param>
        /// <param name="representationId">the uid of the representation being built, named by the geometry traces</param>
        /// <returns>the absolute anchor point</returns>
        private Point AnchorPoint(Box box, NotationModel.IAnchor? anchor, string? representationId)
        {
            var fraction = ParseAnchorFraction(anchor);

            if (fraction == null && (anchor as NotationModel.IIdentityAnchor)?.Id is { Length: > 0 } anchorId)
            {
                this.logger.LogDebug(
                    "The identity anchor id {AnchorId} on {Box} of representation {Uid} is not a fraction; the edge end falls back to the view centre",
                    anchorId,
                    box.Identifier,
                    representationId);
            }

            return FractionPoint(box, fraction ?? CenterAnchor);
        }

        /// <summary>
        /// Reports the persisted bendpoint entries <see cref="ParseBendpoints"/> discarded as
        /// malformed. The route keeps the entries that did parse, so the only visible consequence
        /// is a bend Capella draws that Auriga does not.
        /// </summary>
        /// <param name="persistedBendpoints">the raw persisted bendpoint list, or <c>null</c></param>
        /// <param name="parsedCount">the number of entries that parsed</param>
        /// <param name="notationEdge">the notation edge the list belongs to</param>
        /// <param name="representationId">the uid of the representation being built</param>
        private void ReportSkippedBendpoints(string? persistedBendpoints, int parsedCount, NotationModel.IEdge notationEdge, string? representationId)
        {
            if (string.IsNullOrEmpty(persistedBendpoints))
            {
                return;
            }

            var persistedCount = persistedBendpoints.Split('$').Length;

            if (persistedCount > parsedCount)
            {
                this.logger.LogDebug(
                    "Skipped {Skipped} of {Persisted} malformed bendpoint entries on edge {Edge} of representation {Uid}: {Bendpoints}",
                    persistedCount - parsedCount,
                    persistedCount,
                    notationEdge.Id,
                    representationId,
                    persistedBendpoints);
            }
        }

        /// <summary>
        /// The absolute point at a fraction of the box's persisted size; an unpersisted dimension
        /// contributes no offset.
        /// </summary>
        /// <param name="box">the box</param>
        /// <param name="fraction">the fraction of the box's size</param>
        /// <returns>the absolute point</returns>
        protected static Point FractionPoint(Box box, Point fraction)
        {
            return box.Position + new Point(fraction.X * (box.Width ?? 0), fraction.Y * (box.Height ?? 0));
        }

        /// <summary>
        /// Parses a GMF <c>IdentityAnchor</c> id of the form <c>(0.25,0.5)</c> into its fraction,
        /// or <c>null</c> when no identity anchor is persisted or the value is malformed. Sirius
        /// marks some anchors with text after the fraction, <c>(0.25,0.5) custom</c>, which does not
        /// change the position.
        /// </summary>
        /// <param name="anchor">the persisted anchor, or <c>null</c></param>
        /// <returns>the anchor fraction of the view's size, or <c>null</c></returns>
        protected static Point? ParseAnchorFraction(NotationModel.IAnchor? anchor)
        {
            var anchorId = (anchor as NotationModel.IIdentityAnchor)?.Id;

            if (string.IsNullOrEmpty(anchorId))
            {
                return null;
            }

            var end = anchorId!.IndexOf(')');
            var parts = (end < 0 ? anchorId : anchorId.Substring(0, end)).TrimStart('(').Split(',');
            if (parts.Length == 2
                && double.TryParse(parts[0], NumberStyles.Float, CultureInfo.InvariantCulture, out var x)
                && double.TryParse(parts[1], NumberStyles.Float, CultureInfo.InvariantCulture, out var y))
            {
                return new Point(x, y);
            }

            return null;
        }

        /// <summary>
        /// Parses a GMF <c>RelativeBendpointList</c> of the form
        /// <c>[sx, sy, tx, ty]$[sx, sy, tx, ty]…</c> — per bendpoint the offsets from the source
        /// and the target anchor — skipping malformed entries.
        /// </summary>
        /// <param name="points">the raw persisted bendpoint list</param>
        /// <returns>the parsed bendpoints</returns>
        protected static List<(Point SourceRelative, Point TargetRelative)> ParseBendpoints(string? points)
        {
            var result = new List<(Point, Point)>();

            if (string.IsNullOrEmpty(points))
            {
                return result;
            }

            foreach (var segment in points.Split('$'))
            {
                var values = segment.Trim().Trim('[', ']').Split(',');
                if (values.Length == 4
                    && double.TryParse(values[0], NumberStyles.Float, CultureInfo.InvariantCulture, out var sourceX)
                    && double.TryParse(values[1], NumberStyles.Float, CultureInfo.InvariantCulture, out var sourceY)
                    && double.TryParse(values[2], NumberStyles.Float, CultureInfo.InvariantCulture, out var targetX)
                    && double.TryParse(values[3], NumberStyles.Float, CultureInfo.InvariantCulture, out var targetY))
                {
                    result.Add((new Point(sourceX, sourceY), new Point(targetX, targetY)));
                }
            }

            return result;
        }

        /// <summary>
        /// Resolves the box an edge end attaches to, walking the view-to-box map (auxiliary views
        /// are mapped to their enclosing box).
        /// </summary>
        /// <param name="view">the notation view the edge end references, or <c>null</c></param>
        /// <param name="viewToBox">the notation-view-to-box map</param>
        /// <returns>the box, or <c>null</c> when the end does not resolve to one</returns>
        private static Box? FindBox(NotationModel.IView? view, Dictionary<NotationModel.IView, Box> viewToBox)
        {
            return view != null && viewToBox.TryGetValue(view, out var box) ? box : null;
        }

        /// <summary>
        /// Builds the styling sources of an item: the Sirius element's owned style (declared on the
        /// concrete <c>DNode</c> / <c>DNodeListElement</c> / container / <c>DEdge</c> types) and the
        /// notation view's styles.
        /// </summary>
        /// <param name="siriusElement">the Sirius element the view displays, or <c>null</c></param>
        /// <param name="notationStyles">the notation view's styles</param>
        /// <returns>the styling sources</returns>
        private static Style BuildStyle(object? siriusElement, IEnumerable<NotationModel.IStyle> notationStyles)
        {
            SiriusViewpoint.IStyle? siriusStyle = siriusElement switch
            {
                SiriusDiagramModel.IDNode node => node.OwnedStyle,
                SiriusDiagramModel.IDNodeListElement listElement => listElement.OwnedStyle,
                SiriusDiagramModel.IDDiagramElementContainer container => container.OwnedStyle,
                SiriusDiagramModel.IDEdge edge => edge.OwnedStyle,
                _ => null,
            };

            return new Style(siriusStyle, notationStyles.ToList());
        }
    }
}
