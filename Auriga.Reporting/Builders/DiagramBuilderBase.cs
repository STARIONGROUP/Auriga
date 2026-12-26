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
    using System.IO;
    using System.Linq;

    using Auriga.Reporting.Drawing;
    using Auriga.Reporting.Icons;
    using Auriga.Reporting.Model;
    using Auriga.Reporting.Styles;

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
        /// The measurer of the images.
        /// </summary>
        private readonly IImageMetrics imageMetrics;

        /// <summary>
        /// The layout of the containers whose compartments are stacked below their title.
        /// </summary>
        private readonly IStackLayout stackLayout;

        /// <summary>
        /// The router of the edges.
        /// </summary>
        private readonly IEdgeRouter edgeRouter;

        /// <summary>
        /// The layout of the labels of the edges.
        /// </summary>
        private readonly IEdgeLabelLayout edgeLabelLayout;

        /// <summary>
        /// Initializes a new instance of the <see cref="DiagramBuilderBase"/> class.
        /// </summary>
        /// <param name="styleResolver">the resolver producing each built item's resolved style</param>
        /// <param name="tooltipResolver">the resolver producing each built item's hover text</param>
        /// <param name="textMetrics">the measurer that boxes without a persisted size are sized with</param>
        /// <param name="imageMetrics">the measurer of the images that nodes are drawn as</param>
        /// <param name="stackLayout">the layout of the containers whose compartments are stacked below their title</param>
        /// <param name="edgeRouter">the router that calculates the routes of the edges</param>
        /// <param name="edgeLabelLayout">the layout that places the labels of the edges</param>
        /// <exception cref="ArgumentNullException">a resolver, the text metrics, the image metrics, the stack layout, the edge router or the edge label layout is null</exception>
        protected DiagramBuilderBase(IStyleResolver styleResolver, ITooltipResolver tooltipResolver, ITextMetrics textMetrics, IImageMetrics imageMetrics, IStackLayout stackLayout, IEdgeRouter edgeRouter, IEdgeLabelLayout edgeLabelLayout)
        {
            this.styleResolver = styleResolver ?? throw new ArgumentNullException(nameof(styleResolver));
            this.tooltipResolver = tooltipResolver ?? throw new ArgumentNullException(nameof(tooltipResolver));
            this.textMetrics = textMetrics ?? throw new ArgumentNullException(nameof(textMetrics));
            this.imageMetrics = imageMetrics ?? throw new ArgumentNullException(nameof(imageMetrics));
            this.stackLayout = stackLayout ?? throw new ArgumentNullException(nameof(stackLayout));
            this.edgeRouter = edgeRouter ?? throw new ArgumentNullException(nameof(edgeRouter));
            this.edgeLabelLayout = edgeLabelLayout ?? throw new ArgumentNullException(nameof(edgeLabelLayout));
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

            // Both depend on the bounds of the box, which are final now the sizes are synthesized.
            OrientBorderArrows(rootBoxes);
            this.PlaceOutsideNames(rootBoxes);

            // A hidden edge (its GMF view persists visible="false") is excluded like a hidden node,
            // so a hidden component-exchange or communication-means relationship draws no stray line.
            // So is an edge to something in a collapsed compartment; when it comes from outside,
            // Capella persists a second one that ends at the container.
            var collapsedViews = new HashSet<NotationModel.IView>(notationDiagram.PersistedChildren.SelectMany(child => CollapsedViews(child, false)));
            var edges = notationDiagram.PersistedEdges
                .Where(notationEdge => notationEdge.Visible != false)
                .Where(notationEdge => !IsIn(collapsedViews, notationEdge.Source) && !IsIn(collapsedViews, notationEdge.Target))
                .Select(notationEdge => this.BuildEdge(notationEdge, viewToBox, siriusDiagram.Id))
                .ToList();

            this.ApplyRepresentationRules(rootBoxes, edges);

            this.edgeRouter.AlignTreeEdges(edges);

            // Two exchanges between the same boxes with no distinguishing bendpoints resolve to one
            // coincident line with their labels stacked; fan them into distinct parallel routes.
            this.edgeRouter.SeparateCoincidentEdges(edges);

            // A label is placed relative to the route of its edge, so only once that is final.
            foreach (var edge in edges)
            {
                this.edgeLabelLayout.Apply(edge, this is ISequenceDiagramBuilder);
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

            // The name of a port is beside it, in a view of its own; Capella does not show the name of
            // a port without that view.
            var glyphOnly = box.SemanticElement is Auriga.Model.Information.IPort && !node.PersistedChildren.Any(IsBorderLabel);

            // Capella hides the names that would only repeat another one: that of an exchange category
            // at both ends of its edge, that of a state on the list of its activities, and those of
            // nearly all ports.
            var elementName = siriusElement.Name;
            if (!glyphOnly && !HidesLabel(siriusElement) && !string.IsNullOrEmpty(elementName))
            {
                box.Label = new Label(elementName)
                {
                    IconPath = TypeIconPath(box.SemanticElement, box.Style.SiriusStyle as SiriusViewpoint.IBasicLabelStyle),
                };
            }

            box.Style.Resolved = this.styleResolver.Resolve(box);

            if (IsCollapsed(box))
            {
                box.Style.Resolved.Shape = ShapeKind.None;
            }

            this.FitToImage(box);

            // The tooltip resolves after the box is attached: an item the model leaves nameless is
            // named by the element that owns it, which the attachment is what establishes.
            Attach(box, node, parentBox, siblings, viewToBox);
            box.Tooltip = this.tooltipResolver.Resolve(box);

            // Whether there is a shadow depends on the container of the box too. A size that is not
            // persisted stays unknown.
            var shadow = Shadow(box);
            box.Width -= shadow;
            box.Height -= shadow;

            // A container is never too narrow for the icon and a letter of its name.
            if (siriusElement is SiriusDiagramModel.IDNodeContainer && box.Label?.IconPath != null && box.Width < TitleMinWidth)
            {
                box.Width = TitleMinWidth;
            }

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
        /// Whether the author of the diagram, or a filter of it, hides a label of an element.
        /// </summary>
        /// <param name="siriusElement">the diagram element, or <c>null</c></param>
        /// <param name="labelType">
        /// the GMF type of the label, for an edge: it has three labels, which are hidden separately
        /// </param>
        /// <returns>true when the label is hidden</returns>
        private static bool HidesLabel(SiriusDiagramModel.IDDiagramElement? siriusElement, string? labelType = null)
        {
            // A filter that names no labels hides them all.
            return siriusElement != null && siriusElement.GraphicalFilters
                .OfType<SiriusDiagramModel.IHideLabelFilter>()
                .Any(filter => labelType == null
                    || filter.HiddenLabels.Count == 0
                    || filter.HiddenLabels.Any(hidden => string.Equals(hidden.ToString(CultureInfo.InvariantCulture), labelType, StringComparison.Ordinal)));
        }

        /// <summary>
        /// Whether a box is a collapsed border node, such as a port that Capella does not show. It
        /// is persisted at a size of 1 by 1, and only tells where its edges end.
        /// </summary>
        /// <param name="box">the box</param>
        /// <returns>true when the border node is collapsed</returns>
        private static bool IsCollapsed(Box box)
        {
            return IsBorderNode(box) && box.SiriusElement is { } element && element.GraphicalFilters.OfType<SiriusDiagramModel.ICollapseFilter>().Any();
        }

        /// <summary>
        /// Gives a node that is drawn as an image the proportions of that image, from its top-left
        /// corner. The width it persists, or else the width of the diagram element, decides: Capella
        /// ignores the height, which can be out of date. An unknown image leaves the size as it is.
        /// </summary>
        /// <param name="box">the box, with its resolved style</param>
        private void FitToImage(Box box)
        {
            if (box.SiriusElement is not SiriusDiagramModel.IDNode node
                || IsCollapsed(box)
                || box.Style.Resolved.ImagePath is not { } imagePath
                || this.imageMetrics.Size(imagePath) is not { } image)
            {
                return;
            }

            double width = image.Width;

            // Capella takes a width of zero or less, which some models have, for one that is absent.
            if (box.Width is > 0)
            {
                width = box.Width.Value;
            }
            else if (node.Width is > 0)
            {
                width = node.Width.Value * ElementSizeScale;
            }

            box.Width = width;
            box.Height = Math.Max(1, Math.Floor(width * image.Height / image.Width));
        }

        /// <summary>
        /// The width of the shadow Sirius draws to the right of and below a container or list. The
        /// persisted size includes it, but the box that is drawn, and that edges and ports attach to,
        /// does not. The compartments of a stacked container have no shadow, and neither does a
        /// container drawn as an image, a combined fragment or one of its operands.
        /// </summary>
        /// <param name="box">the box, attached to its container</param>
        /// <returns>the width, in pixels; zero for a box without a shadow</returns>
        internal static double Shadow(Box box)
        {
            var style = box.SiriusElement switch
            {
                SiriusDiagramModel.IDNodeContainer container => container.OwnedStyle,
                SiriusDiagramModel.IDNodeList list => list.OwnedStyle,
                _ => null,
            };

            return box.SiriusElement is not SiriusDiagramModel.IDDiagramElementContainer
                || IsCompartment(box)
                || style is SiriusDiagramModel.IWorkspaceImage
                || box.SemanticElement is Auriga.Model.Interaction.ICombinedFragment or Auriga.Model.Interaction.IInteractionOperand
                ? 0
                : ShadowSize;
        }

        /// <summary>
        /// Whether a box is a compartment of a stacked container, such as a region of a state.
        /// </summary>
        /// <param name="box">the box, attached to its container</param>
        /// <returns>true when its container stacks its contents</returns>
        private static bool IsCompartment(Box box)
        {
            return box.Parent?.SiriusElement is SiriusDiagramModel.IDNodeContainer container && IsStack(container) && !IsBorderNode(box);
        }

        /// <summary>
        /// Whether a container stacks its contents, instead of leaving them where they are placed.
        /// </summary>
        /// <param name="container">the container</param>
        /// <returns>true for a vertical or a horizontal stack</returns>
        private static bool IsStack(SiriusDiagramModel.IDNodeContainer container)
        {
            return container.ChildrenPresentation is SiriusDiagramModel.ContainerLayout.VerticalStack or SiriusDiagramModel.ContainerLayout.HorizontalStack;
        }

        /// <summary>
        /// The point a box extends to, with its shadow and the ports on its border: a container
        /// without a persisted size is large enough for those of its contents.
        /// </summary>
        /// <param name="box">the box</param>
        /// <returns>the absolute bottom-right corner</returns>
        internal static Point Extent(Box box)
        {
            var shadow = Shadow(box);

            var corner = box.Position + new Point((box.Width ?? 0) + shadow, (box.Height ?? 0) + shadow);

            foreach (var port in box.Children.Where(IsBorderNode))
            {
                corner = new Point(Math.Max(corner.X, port.Position.X + (port.Width ?? 0)), Math.Max(corner.Y, port.Position.Y + (port.Height ?? 0)));
            }

            return corner;
        }

        /// <summary>
        /// Positions a box's title. A label that is persisted outside the box keeps its geometry. A
        /// container pins its title to the top band, centered horizontally, whether or not it has
        /// contents: the title sits above them. A node centers its title in the shape — Capella's
        /// inside label, whose persisted text bounds are a render artifact — also when it has
        /// children, such as a function with ports: they are on its border and not below the title.
        /// A name that Capella puts outside the node, such as that of a port, is placed once the size
        /// of the node is known.
        /// </summary>
        /// <param name="box">the box whose title is placed</param>
        private static void PlaceTitle(Box box)
        {
            if (box.Label is not { } label || HasNameOutside(box))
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
            label.PinTop = box.SiriusElement is SiriusDiagramModel.IDNodeContainer;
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
        /// <returns>the icon path (e.g. <c>Class.gif</c>), or <c>null</c></returns>
        private static string? TypeIconPath(object? semanticElement, SiriusViewpoint.IBasicLabelStyle? labelStyle)
        {
            if (semanticElement == null || labelStyle?.ShowIcon == false)
            {
                return null;
            }

            return MetaclassIcon.PathOf(semanticElement);
        }

        /// <summary>
        /// The width of the shadow of a container.
        /// </summary>
        private const double ShadowSize = 2;

        /// <summary>
        /// The least width of a container whose name has an icon: that of the icon and one letter,
        /// with their margins.
        /// </summary>
        private const double TitleMinWidth = 31;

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
            var isWidthPersisted = box.Width != null;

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
                // Unlike a note, an item does not show the empty lines of its text.
                if (item.Label is { } text && text.Text.Contains('\n'))
                {
                    item.Label = new Label(string.Join("\n", text.Text.Split('\n').Where(line => !string.IsNullOrWhiteSpace(line)))) { IconPath = text.IconPath };
                }

                item.Position = new Point(box.Position.X + ListItemIndent, rowTop);
                item.Width = box.Width - (2 * ListItemIndent);

                // An item that is wider than the list continues on the next line.
                var style = item.Style.Resolved;
                double? textWidth = isWidthPersisted ? Math.Max(1, item.Width.Value - (item.Label?.IconPath == null ? 0 : LabelIcon.Space)) : null;
                var lineHeight = this.textMetrics.LineHeight(style.FontSize);
                var lines = item.Label == null ? 1 : this.textMetrics.Wrap(item.Label.Text, textWidth ?? double.PositiveInfinity, style.FontSize, style.Bold).Count;
                var rowHeight = Math.Max(ListRowHeight, lines * lineHeight);
                item.Height = rowHeight;
                item.Style.Resolved.FillColor = null;
                item.Style.Resolved.GradientColor = null;
                item.Style.Resolved.StrokeWidth = 0;

                if (item.Label is { } itemLabel)
                {
                    itemLabel.Position = new Point(item.Position.X, this.LabelTop(item, rowTop + ((rowHeight - ((lines - 1) * lineHeight)) / 2)));
                    itemLabel.Width = textWidth;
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
        /// The GMF default footprint of a border port, for one that persists no usable size. It keeps
        /// the glyph visible and its attached edges anchored. A collapsed port keeps the <c>1×1</c>
        /// it persists.
        /// </summary>
        private const double PortFootprint = 10;

        /// <summary>
        /// The floor a synthesized node size never drops below, so a box with neither children nor
        /// a label still occupies the default footprint rather than collapsing.
        /// </summary>
        private const double MinNodeSize = 10;

        /// <summary>
        /// The space between the contents of a container without a persisted size and its right, and
        /// its bottom, border.
        /// </summary>
        private const double ContentMargin = 6;

        /// <summary>
        /// The part of a port that lies inside its container; the rest sticks out of the border.
        /// </summary>
        private const double PortOverlap = 8;

        /// <summary>
        /// The distance a port can be off its place on the border and still count as on it.
        /// </summary>
        private const double BorderTolerance = 2;

        /// <summary>
        /// The space between a port that is moved and the ports next to it.
        /// </summary>
        private const double PortGap = 1;

        /// <summary>
        /// The distance from the border of a container to the far side of a collapsed port, which lies
        /// inside it completely.
        /// </summary>
        private const double CollapsedPortOverlap = 2;

        /// <summary>
        /// The number of pixels per unit of the width and height of a diagram element.
        /// </summary>
        private const double ElementSizeScale = 10;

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
        /// Fills a box's unpersisted width and height. A collapsed border node keeps the size it
        /// persists, and any other border port without one takes the GMF default footprint. Any other
        /// auto-sized box takes, per dimension, the greatest of its children's extent, its own label's
        /// estimated size and, for a container, its default size. The ports of a container do not
        /// count, except on an image: they are placed on its border once the size is known. A port that
        /// is not on the border of a box with a persisted size is placed on it too.
        /// </summary>
        /// <param name="box">the box to size</param>
        private void EnsureSize(Box box)
        {
            if (IsCollapsed(box) && box.Width != null && box.Height != null)
            {
                return;
            }

            if (box.SemanticElement is Auriga.Model.Information.IPort)
            {
                box.Width = box.Width is null or <= 1 ? PortFootprint : box.Width;
                box.Height = box.Height is null or <= 1 ? PortFootprint : box.Height;
                return;
            }

            // How high or wide Capella draws an image is not known, but it is large enough for the
            // positions of the ports on it, which are kept.
            var container = box.SiriusElement as SiriusDiagramModel.IDNodeContainer;
            var isImage = container?.OwnedStyle is SiriusDiagramModel.IWorkspaceImage;
            var contents = box.Children.Where(child => isImage || !IsBorderNode(child)).Select(Extent).ToList();
            var right = contents.Count == 0 ? 0 : contents.Max(extent => extent.X) - box.Position.X;
            var bottom = contents.Count == 0 ? 0 : contents.Max(extent => extent.Y) - box.Position.Y;

            // The default size and the margins of the label include the shadow.
            var shadow = Shadow(box);
            var minimum = new Point(MinNodeSize, MinNodeSize);

            if (container != null)
            {
                minimum = DefaultSize(container, IsCompartment(box)) + new Point(-shadow, -shadow);

                if (contents.Count > 0 && !isImage && !IsStack(container))
                {
                    right += ContentMargin;
                    bottom += ContentMargin;
                }
            }

            if (box.Height == null)
            {
                var fromLabel = box.Label == null ? 0 : this.textMetrics.LineHeight(box.Style.Resolved.FontSize) + ListTitlePadding - shadow;
                box.Height = Math.Max(Math.Max(bottom, fromLabel), minimum.Y);
            }

            if (box.Width == null)
            {
                var fromLabel = box.Label == null ? 0 : this.TextWidth(box.Label, box) + (2 * ListItemIndent) - shadow;
                var withoutLabel = Math.Max(right, minimum.X);

                // The width of a name is an estimate; the ports tell where the border was.
                if (fromLabel > withoutLabel && container != null && !isImage)
                {
                    fromLabel = BorderFromPorts(box, fromLabel) ?? fromLabel;
                }

                box.Width = Math.Max(withoutLabel, fromLabel);
            }

            // The border nodes of a lifeline are its executions, which lie on it.
            if (this is not ISequenceDiagramBuilder && box.Style.SiriusStyle is not SiriusDiagramModel.IWorkspaceImage)
            {
                PlacePortsOnBorder(box);
            }
        }

        /// <summary>
        /// The width of a container according to the persisted positions of the ports on its right
        /// border.
        /// </summary>
        /// <param name="box">the container, with its final height</param>
        /// <param name="estimatedWidth">the estimated width, which tells left from right</param>
        /// <returns>the width, or <c>null</c> when there is no port on the right</returns>
        private static double? BorderFromPorts(Box box, double estimatedWidth)
        {
            // A port above or below the container says nothing about its width.
            return box.Children
                .Where(IsBorderNode)
                .Where(port => port.Position.Y >= box.Position.Y && port.Position.Y + port.Height <= box.Position.Y + box.Height)
                .Select(port => (X: port.Position.X - box.Position.X, Overlap: Overlap(port)))
                .Where(port => port.X > estimatedWidth / 2)
                .Select(port => (double?)(port.X + port.Overlap))
                .Max();
        }

        /// <summary>
        /// The distance from the border of a container to the far side of a port on it.
        /// </summary>
        /// <param name="port">the port</param>
        /// <returns>the distance, in pixels</returns>
        private static double Overlap(Box port)
        {
            return IsCollapsed(port) ? CollapsedPortOverlap : PortOverlap;
        }

        /// <summary>
        /// Moves the ports of a box that are not on its border onto it. Sirius takes the
        /// persisted position of a port as a suggestion only: it was right for the size the box
        /// had when it was saved, and that size can be another one or not be persisted.
        /// </summary>
        /// <param name="box">the container, with its final size</param>
        private static void PlacePortsOnBorder(Box box)
        {
            var width = box.Width ?? 0;
            var height = box.Height ?? 0;

            var placed = new List<Box>();

            foreach (var port in box.Children.Where(IsBorderNode))
            {
                if (IsOnVerticalSide(box, port) || IsOnHorizontalSide(box, port))
                {
                    AvoidOtherPorts(box, port, placed, !IsOnVerticalSide(box, port));
                    placed.Add(port);
                    continue;
                }

                var portWidth = port.Width ?? 0;
                var portHeight = port.Height ?? 0;
                var overlap = Overlap(port);
                var x = port.Position.X - box.Position.X;
                var y = port.Position.Y - box.Position.Y;
                var centerX = x + (portWidth / 2);
                var centerY = y + (portHeight / 2);

                // A port above or below the container goes to that side, any other to the nearest one.
                var isHorizontalSide = centerY < 0 || centerY > height || Math.Min(centerX, width - centerX) > Math.Min(centerY, height - centerY);

                if (isHorizontalSide)
                {
                    x = Math.Max(0, Math.Min(x, width - portWidth));
                    y = centerY < height / 2 ? overlap - portHeight : height - overlap;
                }
                else
                {
                    x = centerX < width / 2 ? overlap - portWidth : width - overlap;
                    y = Math.Max(0, Math.Min(y, height - portHeight));
                }

                StackLayout.Move(port, box.Position + new Point(x - port.Position.X, y - port.Position.Y));
                AvoidOtherPorts(box, port, placed, isHorizontalSide);
                placed.Add(port);
            }
        }

        /// <summary>
        /// Whether a port is on the left or right side of its container.
        /// </summary>
        /// <param name="box">the container, with its final size</param>
        /// <param name="port">the port</param>
        /// <returns>true when it is</returns>
        private static bool IsOnVerticalSide(Box box, Box port)
        {
            return IsOnSide(port.Position.X - box.Position.X, port.Width ?? 0, box.Width ?? 0, port.Position.Y - box.Position.Y, port.Height ?? 0, box.Height ?? 0, Overlap(port));
        }

        /// <summary>
        /// Whether a port is on the top or bottom of its container.
        /// </summary>
        /// <param name="box">the container, with its final size</param>
        /// <param name="port">the port</param>
        /// <returns>true when it is</returns>
        private static bool IsOnHorizontalSide(Box box, Box port)
        {
            return IsOnSide(port.Position.Y - box.Position.Y, port.Height ?? 0, box.Height ?? 0, port.Position.X - box.Position.X, port.Width ?? 0, box.Width ?? 0, Overlap(port));
        }

        /// <summary>
        /// Whether a port is on one of two opposite sides of its container.
        /// </summary>
        /// <param name="across">the position of the port across the sides, relative to the first one</param>
        /// <param name="portAcross">the size of the port across the sides</param>
        /// <param name="boxAcross">the distance between the sides</param>
        /// <param name="along">the position of the port along the sides, relative to their start</param>
        /// <param name="portAlong">the size of the port along the sides</param>
        /// <param name="boxAlong">the length of the sides</param>
        /// <param name="overlap">the part of a port that lies inside its container</param>
        /// <returns>true when it is on one of them</returns>
        private static bool IsOnSide(double across, double portAcross, double boxAcross, double along, double portAlong, double boxAlong, double overlap)
        {
            var isAtSide = Math.Abs(across - (overlap - portAcross)) <= BorderTolerance || Math.Abs(across - (boxAcross - overlap)) <= BorderTolerance;

            return isAtSide && along >= -portAlong && along <= boxAlong;
        }

        /// <summary>
        /// Moves a port that covers another one along its side, to the nearest free place. It stays where it is when the side has no room.
        /// </summary>
        /// <param name="box">the container</param>
        /// <param name="port">the port, on the border</param>
        /// <param name="others">the ports that are in their place</param>
        /// <param name="isHorizontalSide">whether the port is on the top or the bottom</param>
        private static void AvoidOtherPorts(Box box, Box port, List<Box> others, bool isHorizontalSide)
        {
            if (!others.Any(other => IsWithin(other, port.Position, port, 0)))
            {
                return;
            }

            var step = isHorizontalSide ? new Point(1, 0) : new Point(0, 1);
            var length = (isHorizontalSide ? box.Width - port.Width : box.Height - port.Height) ?? 0;
            var start = isHorizontalSide ? port.Position.X - box.Position.X : port.Position.Y - box.Position.Y;

            for (var distance = 0; start + distance <= length || start - distance >= 0; distance++)
            {
                foreach (var shift in new[] { distance, -distance })
                {
                    var moved = port.Position + new Point(step.X * shift, step.Y * shift);

                    if (start + shift >= 0 && start + shift <= length && !others.Any(other => IsWithin(other, moved, port, PortGap)))
                    {
                        StackLayout.Move(port, new Point(moved.X - port.Position.X, moved.Y - port.Position.Y));
                        return;
                    }
                }
            }
        }

        /// <summary>
        /// Whether a port would be too close to another one.
        /// </summary>
        /// <param name="other">the other port</param>
        /// <param name="position">the position of the port</param>
        /// <param name="port">the port, for its size</param>
        /// <param name="gap">the space they need between them; zero when they may touch</param>
        /// <returns>true when there is less space than that, or when they cover each other</returns>
        private static bool IsWithin(Box other, Point position, Box port, double gap)
        {
            return position.X < other.Position.X + (other.Width ?? 0) + gap
                && other.Position.X < position.X + (port.Width ?? 0) + gap
                && position.Y < other.Position.Y + (other.Height ?? 0) + gap
                && other.Position.Y < position.Y + (port.Height ?? 0) + gap;
        }

        /// <summary>
        /// The size Sirius gives a container that persists none and whose contents need no more, its
        /// shadow included. A width or height of the diagram element itself comes first.
        /// </summary>
        /// <param name="container">the container</param>
        /// <param name="isCompartment">whether it is a compartment of a stacked container</param>
        /// <returns>the width and height, as a point</returns>
        private static Point DefaultSize(SiriusDiagramModel.IDNodeContainer container, bool isCompartment)
        {
            var isPlain = container.OwnedStyle is SiriusDiagramModel.IFlatContainerStyle && !isCompartment && !IsStack(container);
            var size = isPlain ? new Point(150, 70) : new Point(40, 40);

            return new Point(
                container.Width is > 0 ? container.Width.Value * ElementSizeScale : size.X,
                container.Height is > 0 ? container.Height.Value * ElementSizeScale : size.Y);
        }

        /// <summary>
        /// The images Capella turns to the side of the border they are on: the arrows of ports, and
        /// those at both ends of an exchange category.
        /// </summary>
        private static readonly HashSet<string> TurningImages = new(StringComparer.Ordinal)
        {
            "CategoryInput.svg",
            "CategoryOutput.svg",
            "FunctionInputPort.svg",
            "FunctionOutputPort.svg",
            "InFlowPort.svg",
            "OutFlowPort.svg",
            "StandardPortSmall.svg",
            "StandardPort_provided.svg",
            "StandardPort_providedrequired.svg",
            "StandardPort_required.svg",
        };

        /// <summary>
        /// Rotates every arrow on a border to the side it sits on, depth-first: a port, or the pin of
        /// an exchange category, is a border node of its parent, and its glyph — drawn pointing into
        /// (an input) or out of (an output) the box from the top by default — is turned so the arrow
        /// crosses whichever border it actually sits on. The glyph variants already encode the in/out
        /// direction, so the rotation depends only on the side.
        /// </summary>
        /// <param name="boxes">the boxes whose border arrows are oriented</param>
        private static void OrientBorderArrows(IEnumerable<Box> boxes)
        {
            foreach (var box in boxes)
            {
                foreach (var child in box.Children.Where(child => child.Style.Resolved.ImagePath is { } path && TurningImages.Contains(Path.GetFileName(path))))
                {
                    child.Style.Resolved.ImageRotation = ArrowRotation(box, child);
                }

                OrientBorderArrows(box.Children);
            }
        }

        /// <summary>
        /// Places the names that are outside their node, such as those of ports, actors and
        /// capabilities, depth-first, at the side of the node where Capella puts them.
        /// </summary>
        /// <param name="boxes">the boxes to look for such nodes in</param>
        private void PlaceOutsideNames(IEnumerable<Box> boxes)
        {
            foreach (var box in boxes)
            {
                if (HasNameOutside(box) && box.Label is { } label)
                {
                    var size = new Point(this.TextWidth(label, box), this.textMetrics.LineHeight(box.Style.Resolved.FontSize));

                    label.Position = BesideBorder(box, label.Position ?? box.Position, size);
                    label.Width = null;
                    label.Height = null;
                }

                this.PlaceOutsideNames(box.Children);
            }
        }

        /// <summary>
        /// Whether the name of a box is outside it: that of a port, and that of a node whose style
        /// does not say that the name is inside.
        /// </summary>
        /// <param name="box">the box</param>
        /// <returns>true when the name is outside the box</returns>
        private static bool HasNameOutside(Box box)
        {
            return box.SemanticElement is Auriga.Model.Information.IPort
                || (box.SiriusElement is SiriusDiagramModel.IDNode { OwnedStyle: SiriusDiagramModel.INodeStyle style } && style.LabelPosition != SiriusDiagramModel.LabelPosition.Node);
        }

        /// <summary>
        /// The distance between a node and its name, when the name is outside it.
        /// </summary>
        private const double OutsideNameGap = 1;

        /// <summary>
        /// The position of a name outside a small box. The persisted position only tells which side
        /// it is on: the one its centre is nearest to. The name is against that side, and does not
        /// stick out past its ends, unless it is wider than the box; then it is centred.
        /// </summary>
        /// <param name="box">the box</param>
        /// <param name="persisted">the persisted top-left corner of the name</param>
        /// <param name="size">the width and height of the name, as a point</param>
        /// <returns>the top-left corner of the name</returns>
        private static Point BesideBorder(Box box, Point persisted, Point size)
        {
            var width = box.Width ?? 0;
            var height = box.Height ?? 0;
            var offset = new Point(persisted.X - box.Position.X, persisted.Y - box.Position.Y);
            var centreX = offset.X + (size.X / 2);
            var centreY = offset.Y + (size.Y / 2);

            var isLeft = centreX < width / 2;
            var isAbove = centreY < height / 2;
            var toSide = isLeft ? centreX : width - centreX;
            var toEnd = isAbove ? centreY : height - centreY;

            // A name that is past the top or bottom belongs there, however far it is to the side.
            if (toEnd >= 0 && toSide <= toEnd)
            {
                return box.Position + new Point(
                    isLeft ? -size.X - OutsideNameGap : width + OutsideNameGap,
                    offset.Y < 0 ? 0 : Math.Min(offset.Y, height - size.Y));
            }

            var left = size.X > width ? (width - size.X) / 2 : Math.Max(0, Math.Min(offset.X, width - size.X));

            return box.Position + new Point(left, isAbove ? -size.Y - OutsideNameGap : height + OutsideNameGap);
        }

        /// <summary>
        /// The clockwise rotation of a port glyph, chosen by the border of its parent the port's
        /// centre lies nearest: the top border keeps the native orientation, and each further side
        /// clockwise adds a quarter turn (right 90°, bottom 180°, left 270°).
        /// </summary>
        /// <param name="parent">the box the port borders</param>
        /// <param name="port">the border-node port</param>
        /// <returns>the rotation in degrees</returns>
        private static double ArrowRotation(Box parent, Box port)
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
        /// The width of a note without a persisted size, unless its text needs more.
        /// </summary>
        private const double NoteMinWidth = 100;

        /// <summary>
        /// The height of a note without a persisted size, unless its text needs more.
        /// </summary>
        private const double NoteMinHeight = 56;

        /// <summary>
        /// The distance between the text of a note and its left, top and bottom side: the border and
        /// the space inside it.
        /// </summary>
        private const double NoteMargin = 6;

        /// <summary>
        /// The distance between the text of a note and its right side, which leaves room for the
        /// folded corner.
        /// </summary>
        private const double NoteRightMargin = 15;

        /// <summary>
        /// Builds the box of a GMF note: its shape styles (and, when the note is a <c>Shape</c>, its
        /// own fill/font attributes) supply the styling, and its text becomes a left-aligned label
        /// wrapped to the note's width. A side that is not persisted is as long as the text needs. A
        /// GMF text, which is not on a note, is only its text: it has no border and no margins.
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

            var isText = string.Equals(node.Type, "Text", StringComparison.Ordinal);
            var margin = isText ? 0 : NoteMargin;
            var margins = isText ? 0 : NoteMargin + NoteRightMargin;

            var note = new Box(node.Id ?? string.Empty, position, node, BuildStyle(null, styleSources));
            var style = this.styleResolver.Resolve(note);
            style.Shape = isText ? ShapeKind.None : ShapeKind.Note;
            note.Style.Resolved = style;

            var textWidth = width == null
                ? this.textMetrics.Wrap(noteText, double.PositiveInfinity, style.FontSize, style.Bold).Max(line => this.textMetrics.Width(line, style.FontSize, style.Bold))
                : Math.Max(1, width.Value - margins);

            var textHeight = this.textMetrics.Wrap(noteText, textWidth, style.FontSize, style.Bold).Count * this.textMetrics.LineHeight(style.FontSize);

            note.Width = width ?? Math.Max(isText ? 0 : NoteMinWidth, textWidth + margins);
            note.Height = height ?? Math.Max(isText ? 0 : NoteMinHeight, textHeight + (2 * margin));
            note.Label = new Label(noteText)
            {
                Position = position + new Point(margin, margin),
                Width = textWidth,
            };

            return note;
        }

        /// <summary>
        /// Folds an auxiliary node — a label or compartment, recognizable by carrying no Sirius
        /// element of its own — into the enclosing box: a childless label node contributes its
        /// geometry to the box's label, a compartment's children keep nesting into the box, and
        /// edges attaching to the auxiliary view route to the enclosing box. The children of a
        /// collapsed compartment are left out.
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
                if (node.PersistedChildren.Count == 0 && !IsStyleView(node) && node.LayoutConstraint is NotationModel.ILocation && parentBox.Label is { Position: null } label)
                {
                    label.Position = position;
                    label.Width = width;
                    label.Height = height;
                }

                viewToBox[node] = parentBox;
            }

            if (IsCollapsedCompartment(node))
            {
                return;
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
        /// Whether a notation node is a compartment that is collapsed, such as that of a functional
        /// chain of which only the name is shown. What is in it is persisted, and not marked as
        /// hidden.
        /// </summary>
        /// <param name="node">the notation node</param>
        /// <returns>true when nothing in the node is shown</returns>
        internal static bool IsCollapsedCompartment(NotationModel.INode node)
        {
            return node.Styles.OfType<NotationModel.IDrawerStyle>().Any(style => style.Collapsed == true);
        }

        /// <summary>
        /// The views inside the collapsed compartments of a notation node, at any depth.
        /// </summary>
        /// <param name="node">the notation node</param>
        /// <param name="isCollapsed">whether the node is inside a collapsed compartment itself</param>
        /// <returns>the views that are not shown</returns>
        private static IEnumerable<NotationModel.IView> CollapsedViews(NotationModel.INode node, bool isCollapsed)
        {
            var contents = node.PersistedChildren.SelectMany(child => CollapsedViews(child, isCollapsed || IsCollapsedCompartment(node)));

            return isCollapsed ? contents.Prepend(node) : contents;
        }

        /// <summary>
        /// Whether an end of an edge is among a set of views.
        /// </summary>
        /// <param name="views">the views</param>
        /// <param name="end">the view the edge ends at, or <c>null</c></param>
        /// <returns>true when it is one of the views</returns>
        private static bool IsIn(HashSet<NotationModel.IView> views, NotationModel.IView? end)
        {
            return end != null && views.Contains(end);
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
        internal static bool Contains(Box box, Point point)
        {
            return point.X >= box.Position.X
                && point.Y >= box.Position.Y
                && point.X <= box.Position.X + (box.Width ?? 0)
                && point.Y <= box.Position.Y + (box.Height ?? 0);
        }

        /// <summary>
        /// Builds the edge for a notation edge: its ends resolve through the view-to-box map, and
        /// its absolute route comes from the <see cref="IEdgeRouter"/>.
        /// </summary>
        /// <param name="notationEdge">the notation edge</param>
        /// <param name="viewToBox">the notation-view-to-box map</param>
        /// <param name="representationId">the uid of the representation being built, named by the traces of the router</param>
        /// <returns>the edge</returns>
        private Edge BuildEdge(NotationModel.IEdge notationEdge, Dictionary<NotationModel.IView, Box> viewToBox, string? representationId)
        {
            var siriusEdge = notationEdge.Element as SiriusDiagramModel.IDEdge;

            var source = FindBox(notationEdge.Source, viewToBox);
            var target = FindBox(notationEdge.Target, viewToBox);

            var route = this.edgeRouter.Route(notationEdge, source, target, representationId);

            var edge = new Edge(siriusEdge?.Id ?? notationEdge.Id ?? string.Empty, route, notationEdge, BuildStyle(siriusEdge, notationEdge.Styles))
            {
                Source = source,
                Target = target,
                SiriusElement = siriusEdge,
                SemanticElement = siriusEdge?.Target,
            };

            // Matching the name against a non-empty pattern also establishes that the edge itself is
            // there, so the style lookup below needs no further null check.
            if (siriusEdge?.Name is { } edgeName && !string.IsNullOrWhiteSpace(edgeName) && !HidesLabel(siriusEdge, EdgeLabelLayout.NameType))
            {
                edge.Label = new Label(edgeName)
                {
                    IconPath = TypeIconPath(edge.SemanticElement, siriusEdge.OwnedStyle?.CenterLabelStyle),
                };
            }

            // Association multiplicities and similar end texts persist as the DEdge's begin/end
            // labels, rendered near the respective route ends.
            if (MeaningfulLabel(siriusEdge?.BeginLabel) is { } beginLabel && !HidesLabel(siriusEdge, EdgeLabelLayout.BeginType))
            {
                edge.BeginLabel = new Label(beginLabel);
            }

            if (MeaningfulLabel(siriusEdge?.EndLabel) is { } endLabel && !HidesLabel(siriusEdge, EdgeLabelLayout.EndType))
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
        /// The GMF visual id of a border node on a Sirius node.
        /// </summary>
        private const string NodeBorderNodeType = "3001";

        /// <summary>
        /// The GMF visual id of a border node on a Sirius container.
        /// </summary>
        private const string ContainerBorderNodeType = "3012";

        /// <summary>
        /// Whether a view holds the name of a node or border node that has it outside its shape.
        /// </summary>
        /// <param name="node">the notation node</param>
        /// <returns>true for such a label</returns>
        private static bool IsBorderLabel(NotationModel.INode node)
        {
            return node.Type is "5001" or "5003" or "5010";
        }

        /// <summary>
        /// Whether a view is the shape of a node, such as its square or image. It has a layout
        /// constraint, but that is not the position of a label.
        /// </summary>
        /// <param name="node">the notation node</param>
        /// <returns>true for the view of a shape</returns>
        private static bool IsStyleView(NotationModel.INode node)
        {
            return node.Type is "3003" or "3005" or "3016" or "3017";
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
        /// The absolute point at a fraction of the box's persisted size; an unpersisted dimension
        /// contributes no offset.
        /// </summary>
        /// <param name="box">the box</param>
        /// <param name="fraction">the fraction of the box's size</param>
        /// <returns>the absolute point</returns>
        protected internal static Point FractionPoint(Box box, Point fraction)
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
        protected internal static Point? ParseAnchorFraction(NotationModel.IAnchor? anchor)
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
        protected internal static List<(Point SourceRelative, Point TargetRelative)> ParseBendpoints(string? points)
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
