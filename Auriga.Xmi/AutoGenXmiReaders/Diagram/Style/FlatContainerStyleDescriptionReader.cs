// ------------------------------------------------------------------------------------------------
// <copyright file="FlatContainerStyleDescriptionReader.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------

#nullable disable

namespace Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Style
{
    using System;
    using System.Threading;
    using System.Threading.Tasks;
    using System.Xml;

    using Auriga.Core;
    using Auriga.Xmi.Core.Cache;
    using Auriga.Xmi.Core.Readers;

    using Microsoft.Extensions.Logging;

    /// <summary>
    /// The generated XMI reader that instantiates and populates an <c>FlatContainerStyleDescription</c> from its
    /// XMI representation. Contained elements are read recursively; cross-references are collected for the
    /// reference-resolution pass.
    /// </summary>
    public class FlatContainerStyleDescriptionReader : XmiElementReader, IXmiElementReader<Auriga.Diagram.Diagram.Description.Style.IFlatContainerStyleDescription>, IXmiElementAsyncReader
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="FlatContainerStyleDescriptionReader"/> class.
        /// </summary>
        /// <param name="cache">the element cache</param>
        /// <param name="facade">the reader facade used to read contained elements</param>
        /// <param name="settings">the reader settings (e.g. strict vs. lenient reading)</param>
        /// <param name="loggerFactory">the logger factory, or <c>null</c> to disable logging</param>
        public FlatContainerStyleDescriptionReader(IXmiElementCache cache, IXmiReaderFacade facade, IXmiReaderSettings settings, ILoggerFactory loggerFactory)
            : base(cache, facade, settings, loggerFactory)
        {
        }

        /// <summary>
        /// The XML names of the attributes <c>FlatContainerStyleDescription</c> declares. An attribute outside this
        /// set is uninterpreted and is captured verbatim so a write can re-emit it.
        /// </summary>
        private static readonly System.Collections.Generic.HashSet<string> KnownAttributes = new System.Collections.Generic.HashSet<string>(System.StringComparer.Ordinal)
        {
            "arcHeight",
            "arcWidth",
            "backgroundColor",
            "backgroundStyle",
            "borderColor",
            "borderLineStyle",
            "borderSizeComputationExpression",
            "foregroundColor",
            "heightComputationExpression",
            "hideLabelByDefault",
            "iconPath",
            "labelAlignment",
            "labelBorderStyle",
            "labelColor",
            "labelExpression",
            "labelFormat",
            "labelSize",
            "roundedCorner",
            "showIcon",
            "tooltipExpression",
            "widthComputationExpression",
        };

        /// <summary>
        /// Reads an <c>FlatContainerStyleDescription</c> from the element at the cursor of the supplied reader.
        /// </summary>
        /// <param name="xmlReader">the reader positioned on the element</param>
        /// <param name="documentName">the document being read, relative to the model's main file</param>
        /// <param name="namespaceUri">the namespace URI in scope for the document being read</param>
        /// <returns>the populated <see cref="Auriga.Diagram.Diagram.Description.Style.IFlatContainerStyleDescription"/></returns>
        public Auriga.Diagram.Diagram.Description.Style.IFlatContainerStyleDescription Read(XmlReader xmlReader, string documentName, string namespaceUri)
        {
            CheckReadArguments(xmlReader, documentName, namespaceUri);

            var poco = new Auriga.Diagram.Diagram.Description.Style.FlatContainerStyleDescription();

            var xmlLineInfo = xmlReader as IXmlLineInfo;

            if (xmlReader.MoveToContent() == XmlNodeType.Element)
            {
                namespaceUri = this.ReadStartTag(poco, xmlReader, documentName, namespaceUri, xmlLineInfo);

                if (!xmlReader.IsEmptyElement)
                {
                    var depth = xmlReader.Depth;
                    var isOnNextNode = false;

                    while (MoveToNextChildElement(xmlReader, depth, ref isOnNextNode))
                    {
                        switch (xmlReader.LocalName)
                        {
                            case "backgroundColor":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectSingleValueProxy(poco, "BackgroundColor", href, xmlReader);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        SkipElement(xmlReader);
                                    }

                                    break;
                                }
                            case "borderColor":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectSingleValueProxy(poco, "BorderColor", href, xmlReader);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        SkipElement(xmlReader);
                                    }

                                    break;
                                }
                            case "foregroundColor":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectSingleValueProxy(poco, "ForegroundColor", href, xmlReader);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        SkipElement(xmlReader);
                                    }

                                    break;
                                }
                            case "labelBorderStyle":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectSingleValueProxy(poco, "LabelBorderStyle", href, xmlReader);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        SkipElement(xmlReader);
                                    }

                                    break;
                                }
                            case "labelColor":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectSingleValueProxy(poco, "LabelColor", href, xmlReader);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        SkipElement(xmlReader);
                                    }

                                    break;
                                }
                            case "labelFormat":
                                {
                                    var place = new ElementLineInfo(xmlLineInfo);
                                    var isNil = IsNil(xmlReader);
                                    var text = ReadElementText(xmlReader);
                                    if (Auriga.Extensions.FontFormatProvider.TryParse(text.AsSpan(), out var parsed))
                                    {
                                        poco.LabelFormat.Add(parsed);
                                    }
                                    else if (!isNil)
                                    {
                                        this.HandleUnknownEnumLiteral(poco, "FontFormat", "labelFormat", text, place);
                                    }

                                    break;
                                }
                            default:
                                if (this.XmiReaderSettings.UseStrictReading)
                                {
                                    throw new NotSupportedException($"FlatContainerStyleDescriptionReader: {xmlReader.LocalName} at line:position {xmlLineInfo?.LineNumber}:{xmlLineInfo?.LinePosition}");
                                }

                                // Not part of the metamodel — an element of a package Auriga does not
                                // vendor, say — so it is retained verbatim rather than discarded, and the
                                // writer re-emits it unchanged.
                                this.CaptureUninterpretedElement(poco, xmlReader);
                                isOnNextNode = true;
                                break;
                        }
                    }
                }
            }
            else
            {
                this.Logger.LogWarning("Expected an element to read FlatContainerStyleDescription but found {NodeType} at line {Line}:{Position}", xmlReader.NodeType, xmlLineInfo?.LineNumber ?? -1, xmlLineInfo?.LinePosition ?? -1);
            }

            return poco;
        }

        /// <summary>
        /// Reads an <c>FlatContainerStyleDescription</c> from the element at the cursor of the supplied reader,
        /// asynchronously.
        /// </summary>
        /// <param name="xmlReader">the reader positioned on the element, created with <see cref="XmlReaderSettings.Async"/></param>
        /// <param name="documentName">the document being read, relative to the model's main file</param>
        /// <param name="namespaceUri">the namespace URI in scope for the document being read</param>
        /// <param name="cancellationToken">the token that cancels the read</param>
        /// <returns>a task that completes with the populated <see cref="Auriga.Diagram.Diagram.Description.Style.IFlatContainerStyleDescription"/></returns>
        public async Task<IAurigaElement> ReadAsync(XmlReader xmlReader, string documentName, string namespaceUri, CancellationToken cancellationToken = default)
        {
            CheckReadArguments(xmlReader, documentName, namespaceUri);

            var poco = new Auriga.Diagram.Diagram.Description.Style.FlatContainerStyleDescription();

            var xmlLineInfo = xmlReader as IXmlLineInfo;

            if (await xmlReader.MoveToContentAsync().ConfigureAwait(false) == XmlNodeType.Element)
            {
                namespaceUri = this.ReadStartTag(poco, xmlReader, documentName, namespaceUri, xmlLineInfo);

                if (!xmlReader.IsEmptyElement)
                {
                    var depth = xmlReader.Depth;
                    var isOnNextNode = false;

                    while (await MoveToNextChildElementAsync(xmlReader, depth, isOnNextNode, cancellationToken).ConfigureAwait(false))
                    {
                        isOnNextNode = false;

                        switch (xmlReader.LocalName)
                        {
                            case "backgroundColor":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectSingleValueProxy(poco, "BackgroundColor", href, xmlReader);
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }
                                    else
                                    {
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }

                                    break;
                                }
                            case "borderColor":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectSingleValueProxy(poco, "BorderColor", href, xmlReader);
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }
                                    else
                                    {
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }

                                    break;
                                }
                            case "foregroundColor":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectSingleValueProxy(poco, "ForegroundColor", href, xmlReader);
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }
                                    else
                                    {
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }

                                    break;
                                }
                            case "labelBorderStyle":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectSingleValueProxy(poco, "LabelBorderStyle", href, xmlReader);
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }
                                    else
                                    {
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }

                                    break;
                                }
                            case "labelColor":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectSingleValueProxy(poco, "LabelColor", href, xmlReader);
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }
                                    else
                                    {
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }

                                    break;
                                }
                            case "labelFormat":
                                {
                                    var place = new ElementLineInfo(xmlLineInfo);
                                    var isNil = IsNil(xmlReader);
                                    var text = await ReadElementTextAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    if (Auriga.Extensions.FontFormatProvider.TryParse(text.AsSpan(), out var parsed))
                                    {
                                        poco.LabelFormat.Add(parsed);
                                    }
                                    else if (!isNil)
                                    {
                                        this.HandleUnknownEnumLiteral(poco, "FontFormat", "labelFormat", text, place);
                                    }

                                    break;
                                }
                            default:
                                if (this.XmiReaderSettings.UseStrictReading)
                                {
                                    throw new NotSupportedException($"FlatContainerStyleDescriptionReader: {xmlReader.LocalName} at line:position {xmlLineInfo?.LineNumber}:{xmlLineInfo?.LinePosition}");
                                }

                                // Not part of the metamodel — an element of a package Auriga does not
                                // vendor, say — so it is retained verbatim rather than discarded, and the
                                // writer re-emits it unchanged.
                                await this.CaptureUninterpretedElementAsync(poco, xmlReader, cancellationToken).ConfigureAwait(false);
                                isOnNextNode = true;
                                break;
                        }
                    }
                }
            }
            else
            {
                this.Logger.LogWarning("Expected an element to read FlatContainerStyleDescription but found {NodeType} at line {Line}:{Position}", xmlReader.NodeType, xmlLineInfo?.LineNumber ?? -1, xmlLineInfo?.LinePosition ?? -1);
            }

            return poco;
        }

        /// <summary>
        /// Reads what the start tag of the element at the cursor holds, its identity and its attributes, and
        /// registers the element.
        /// </summary>
        /// <param name="poco">the element that is being read</param>
        /// <param name="xmlReader">the reader positioned on the element</param>
        /// <param name="documentName">the document being read, relative to the model's main file</param>
        /// <param name="namespaceUri">the namespace URI in scope for the document being read</param>
        /// <param name="xmlLineInfo">the line info of the element being read, when available</param>
        /// <returns>the namespace URI in scope for the children of the element</returns>
        private string ReadStartTag(Auriga.Diagram.Diagram.Description.Style.FlatContainerStyleDescription poco, XmlReader xmlReader, string documentName, string namespaceUri, IXmlLineInfo xmlLineInfo)
        {
            this.Logger.LogTrace("reading FlatContainerStyleDescription at line:position {LineNumber}:{LinePosition}", xmlLineInfo?.LineNumber, xmlLineInfo?.LinePosition);

            // The element's own namespace becomes the in-scope namespace threaded to its children. A
            // document root carries the document namespace; a nested element may narrow it.
            if (!string.IsNullOrEmpty(xmlReader.NamespaceURI))
            {
                namespaceUri = xmlReader.NamespaceURI;
            }

            // Capture the declared xsi:type verbatim (null on a document root, whose type is fixed by
            // its element tag) as round-trip groundwork. Type-correctness is already guaranteed by the
            // facade's dispatch, so the reader does not re-validate it.
            poco.XsiType = xmlReader.GetAttribute("type", XsiNamespace);
            poco.XmiNamespaceUri = namespaceUri;

            // The element identity is a bare id (as Capella serializes it), an xmi:id (as GMF notation
            // does) or a uid (as the Sirius representation model does); take the first present so every
            // element is cached and its cross-references resolve regardless of the serialization.
            poco.Id = xmlReader.GetAttribute("id") ?? xmlReader.GetAttribute("id", XmiNamespace) ?? xmlReader.GetAttribute("uid");
            poco.SourceDocument = documentName;
            {
                var raw = xmlReader.GetAttribute("arcHeight");
                if (!string.IsNullOrEmpty(raw))
                {
                    if (int.TryParse(raw, System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out var parsed))
                    {
                        poco.ArcHeight = parsed;
                    }
                    else
                    {
                        this.HandleInvalidValue(poco, "arcHeight", raw, "32-bit integer", xmlLineInfo);
                    }
                }
            }
            {
                var raw = xmlReader.GetAttribute("arcWidth");
                if (!string.IsNullOrEmpty(raw))
                {
                    if (int.TryParse(raw, System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out var parsed))
                    {
                        poco.ArcWidth = parsed;
                    }
                    else
                    {
                        this.HandleInvalidValue(poco, "arcWidth", raw, "32-bit integer", xmlLineInfo);
                    }
                }
            }
            this.CollectSingleValueReference(poco, "BackgroundColor", xmlReader.GetAttribute("backgroundColor"), xmlReader);
            {
                var raw = xmlReader.GetAttribute("backgroundStyle");
                if (!string.IsNullOrEmpty(raw))
                {
                    if (Auriga.Extensions.BackgroundStyleProvider.TryParse(raw.AsSpan(), out var parsed))
                    {
                        poco.BackgroundStyle = parsed;
                    }
                    else
                    {
                        this.HandleUnknownEnumLiteral(poco, "BackgroundStyle", "backgroundStyle", raw, xmlLineInfo);
                    }
                }
            }
            this.CollectSingleValueReference(poco, "BorderColor", xmlReader.GetAttribute("borderColor"), xmlReader);
            {
                var raw = xmlReader.GetAttribute("borderLineStyle");
                if (!string.IsNullOrEmpty(raw))
                {
                    if (Auriga.Extensions.LineStyleProvider.TryParse(raw.AsSpan(), out var parsed))
                    {
                        poco.BorderLineStyle = parsed;
                    }
                    else
                    {
                        this.HandleUnknownEnumLiteral(poco, "LineStyle", "borderLineStyle", raw, xmlLineInfo);
                    }
                }
            }
            poco.BorderSizeComputationExpression = xmlReader.GetAttribute("borderSizeComputationExpression");
            this.CollectSingleValueReference(poco, "ForegroundColor", xmlReader.GetAttribute("foregroundColor"), xmlReader);
            poco.HeightComputationExpression = xmlReader.GetAttribute("heightComputationExpression");
            {
                var raw = xmlReader.GetAttribute("hideLabelByDefault");
                if (!string.IsNullOrEmpty(raw))
                {
                    if (bool.TryParse(raw, out var parsed))
                    {
                        poco.HideLabelByDefault = parsed;
                    }
                    else
                    {
                        this.HandleInvalidValue(poco, "hideLabelByDefault", raw, "boolean", xmlLineInfo);
                    }
                }
            }
            poco.IconPath = xmlReader.GetAttribute("iconPath");
            {
                var raw = xmlReader.GetAttribute("labelAlignment");
                if (!string.IsNullOrEmpty(raw))
                {
                    if (Auriga.Extensions.LabelAlignmentProvider.TryParse(raw.AsSpan(), out var parsed))
                    {
                        poco.LabelAlignment = parsed;
                    }
                    else
                    {
                        this.HandleUnknownEnumLiteral(poco, "LabelAlignment", "labelAlignment", raw, xmlLineInfo);
                    }
                }
            }
            this.CollectSingleValueReference(poco, "LabelBorderStyle", xmlReader.GetAttribute("labelBorderStyle"), xmlReader);
            this.CollectSingleValueReference(poco, "LabelColor", xmlReader.GetAttribute("labelColor"), xmlReader);
            poco.LabelExpression = xmlReader.GetAttribute("labelExpression");
            foreach (var token in (xmlReader.GetAttribute("labelFormat") ?? string.Empty).Split(WhitespaceSeparator, System.StringSplitOptions.RemoveEmptyEntries))
            {
                if (Auriga.Extensions.FontFormatProvider.TryParse(token.AsSpan(), out var parsed))
                {
                    poco.LabelFormat.Add(parsed);
                }
                else
                {
                    this.HandleUnknownEnumLiteral(poco, "FontFormat", "labelFormat", token, xmlLineInfo);
                }
            }
            {
                var raw = xmlReader.GetAttribute("labelSize");
                if (!string.IsNullOrEmpty(raw))
                {
                    if (int.TryParse(raw, System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out var parsed))
                    {
                        poco.LabelSize = parsed;
                    }
                    else
                    {
                        this.HandleInvalidValue(poco, "labelSize", raw, "32-bit integer", xmlLineInfo);
                    }
                }
            }
            {
                var raw = xmlReader.GetAttribute("roundedCorner");
                if (!string.IsNullOrEmpty(raw))
                {
                    if (bool.TryParse(raw, out var parsed))
                    {
                        poco.RoundedCorner = parsed;
                    }
                    else
                    {
                        this.HandleInvalidValue(poco, "roundedCorner", raw, "boolean", xmlLineInfo);
                    }
                }
            }
            {
                var raw = xmlReader.GetAttribute("showIcon");
                if (!string.IsNullOrEmpty(raw))
                {
                    if (bool.TryParse(raw, out var parsed))
                    {
                        poco.ShowIcon = parsed;
                    }
                    else
                    {
                        this.HandleInvalidValue(poco, "showIcon", raw, "boolean", xmlLineInfo);
                    }
                }
            }
            poco.TooltipExpression = xmlReader.GetAttribute("tooltipExpression");
            poco.WidthComputationExpression = xmlReader.GetAttribute("widthComputationExpression");

            // Any attribute the metamodel does not declare is retained verbatim so a write can
            // re-emit it, rather than being silently dropped.
            CaptureUninterpretedAttributes(poco, xmlReader, KnownAttributes);

            this.RegisterElement(poco, xmlLineInfo);

            return namespaceUri;
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
