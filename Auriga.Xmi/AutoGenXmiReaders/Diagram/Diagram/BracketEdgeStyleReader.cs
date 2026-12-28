// ------------------------------------------------------------------------------------------------
// <copyright file="BracketEdgeStyleReader.cs" company="Starion Group S.A.">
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

namespace Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram
{
    using System;
    using System.Xml;

    using Auriga.Xmi.Core.Cache;
    using Auriga.Xmi.Core.Readers;

    using Microsoft.Extensions.Logging;

    /// <summary>
    /// The generated XMI reader that instantiates and populates an <c>BracketEdgeStyle</c> from its
    /// XMI representation. Contained elements are read recursively; cross-references are collected for the
    /// reference-resolution pass.
    /// </summary>
    public class BracketEdgeStyleReader : XmiElementReader, IXmiElementReader<Auriga.Diagram.Diagram.IBracketEdgeStyle>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="BracketEdgeStyleReader"/> class.
        /// </summary>
        /// <param name="cache">the element cache</param>
        /// <param name="facade">the reader facade used to read contained elements</param>
        /// <param name="settings">the reader settings (e.g. strict vs. lenient reading)</param>
        /// <param name="loggerFactory">the logger factory, or <c>null</c> to disable logging</param>
        public BracketEdgeStyleReader(IXmiElementCache cache, IXmiReaderFacade facade, IXmiReaderSettings settings, ILoggerFactory loggerFactory)
            : base(cache, facade, settings, loggerFactory)
        {
        }

        /// <summary>
        /// The XML names of the attributes <c>BracketEdgeStyle</c> declares. An attribute outside this
        /// set is uninterpreted and is captured verbatim so a write can re-emit it.
        /// </summary>
        private static readonly System.Collections.Generic.HashSet<string> KnownAttributes = new System.Collections.Generic.HashSet<string>(System.StringComparer.Ordinal)
        {
            "centered",
            "customFeatures",
            "description",
            "foldingStyle",
            "lineStyle",
            "routingStyle",
            "size",
            "sourceArrow",
            "strokeColor",
            "targetArrow",
            "uid",
        };

        /// <summary>
        /// Reads an <c>BracketEdgeStyle</c> from the element at the cursor of the supplied reader.
        /// </summary>
        /// <param name="xmlReader">the reader positioned on the element</param>
        /// <param name="documentName">the document being read, relative to the model's main file</param>
        /// <param name="namespaceUri">the namespace URI in scope for the document being read</param>
        /// <returns>the populated <see cref="Auriga.Diagram.Diagram.IBracketEdgeStyle"/></returns>
        public Auriga.Diagram.Diagram.IBracketEdgeStyle Read(XmlReader xmlReader, string documentName, string namespaceUri)
        {
            if (xmlReader == null)
            {
                throw new ArgumentNullException(nameof(xmlReader));
            }

            if (string.IsNullOrEmpty(documentName))
            {
                throw new ArgumentException("The document name is required.", nameof(documentName));
            }

            if (string.IsNullOrEmpty(namespaceUri))
            {
                throw new ArgumentException("The namespace URI is required.", nameof(namespaceUri));
            }

            var poco = new Auriga.Diagram.Diagram.BracketEdgeStyle();

            var xmlLineInfo = xmlReader as IXmlLineInfo;

            if (xmlReader.MoveToContent() == XmlNodeType.Element)
            {
                this.Logger.LogTrace("reading BracketEdgeStyle at line:position {LineNumber}:{LinePosition}", xmlLineInfo?.LineNumber, xmlLineInfo?.LinePosition);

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
                    var raw = xmlReader.GetAttribute("centered");
                    if (!string.IsNullOrEmpty(raw))
                    {
                        if (Auriga.Extensions.CenteringStyleProvider.TryParse(raw.AsSpan(), out var parsed))
                        {
                            poco.Centered = parsed;
                        }
                        else
                        {
                            this.HandleUnknownEnumLiteral(poco, "CenteringStyle", "centered", raw, xmlLineInfo);
                        }
                    }
                }
                foreach (var token in (xmlReader.GetAttribute("customFeatures") ?? string.Empty).Split(WhitespaceSeparator, System.StringSplitOptions.RemoveEmptyEntries))
                {
                    poco.CustomFeatures.Add(token);
                }
                this.CollectSingleValueReference(poco, "Description", xmlReader.GetAttribute("description"), xmlReader);
                {
                    var raw = xmlReader.GetAttribute("foldingStyle");
                    if (!string.IsNullOrEmpty(raw))
                    {
                        if (Auriga.Extensions.FoldingStyleProvider.TryParse(raw.AsSpan(), out var parsed))
                        {
                            poco.FoldingStyle = parsed;
                        }
                        else
                        {
                            this.HandleUnknownEnumLiteral(poco, "FoldingStyle", "foldingStyle", raw, xmlLineInfo);
                        }
                    }
                }
                {
                    var raw = xmlReader.GetAttribute("lineStyle");
                    if (!string.IsNullOrEmpty(raw))
                    {
                        if (Auriga.Extensions.LineStyleProvider.TryParse(raw.AsSpan(), out var parsed))
                        {
                            poco.LineStyle = parsed;
                        }
                        else
                        {
                            this.HandleUnknownEnumLiteral(poco, "LineStyle", "lineStyle", raw, xmlLineInfo);
                        }
                    }
                }
                {
                    var raw = xmlReader.GetAttribute("routingStyle");
                    if (!string.IsNullOrEmpty(raw))
                    {
                        if (Auriga.Extensions.EdgeRoutingProvider.TryParse(raw.AsSpan(), out var parsed))
                        {
                            poco.RoutingStyle = parsed;
                        }
                        else
                        {
                            this.HandleUnknownEnumLiteral(poco, "EdgeRouting", "routingStyle", raw, xmlLineInfo);
                        }
                    }
                }
                {
                    var raw = xmlReader.GetAttribute("size");
                    if (!string.IsNullOrEmpty(raw))
                    {
                        if (int.TryParse(raw, System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out var parsed))
                        {
                            poco.Size = parsed;
                        }
                        else
                        {
                            this.HandleInvalidValue(poco, "size", raw, "32-bit integer", xmlLineInfo);
                        }
                    }
                }
                {
                    var raw = xmlReader.GetAttribute("sourceArrow");
                    if (!string.IsNullOrEmpty(raw))
                    {
                        if (Auriga.Extensions.EdgeArrowsProvider.TryParse(raw.AsSpan(), out var parsed))
                        {
                            poco.SourceArrow = parsed;
                        }
                        else
                        {
                            this.HandleUnknownEnumLiteral(poco, "EdgeArrows", "sourceArrow", raw, xmlLineInfo);
                        }
                    }
                }
                poco.StrokeColor = xmlReader.GetAttribute("strokeColor");
                {
                    var raw = xmlReader.GetAttribute("targetArrow");
                    if (!string.IsNullOrEmpty(raw))
                    {
                        if (Auriga.Extensions.EdgeArrowsProvider.TryParse(raw.AsSpan(), out var parsed))
                        {
                            poco.TargetArrow = parsed;
                        }
                        else
                        {
                            this.HandleUnknownEnumLiteral(poco, "EdgeArrows", "targetArrow", raw, xmlLineInfo);
                        }
                    }
                }
                poco.Uid = xmlReader.GetAttribute("uid");

                // Any attribute the metamodel does not declare is retained verbatim so a write can
                // re-emit it, rather than being silently dropped.
                CaptureUninterpretedAttributes(poco, xmlReader, KnownAttributes);

                this.RegisterElement(poco, xmlLineInfo);

                if (!xmlReader.IsEmptyElement)
                {
                    var depth = xmlReader.Depth;
                    var isOnNextNode = false;

                    while (MoveToNextChildElement(xmlReader, depth, ref isOnNextNode))
                    {
                        switch (xmlReader.LocalName)
                        {
                            case "beginLabelStyle":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectSingleValueProxy(poco, "BeginLabelStyle", href, xmlReader);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.BeginLabelStyle = (Auriga.Diagram.Diagram.IBeginLabelStyle)this.Facade.QueryElement(xmlReader, documentName, namespaceUri);
                                    }

                                    break;
                                }
                            case "centerLabelStyle":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectSingleValueProxy(poco, "CenterLabelStyle", href, xmlReader);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.CenterLabelStyle = (Auriga.Diagram.Diagram.ICenterLabelStyle)this.Facade.QueryElement(xmlReader, documentName, namespaceUri);
                                    }

                                    break;
                                }
                            case "customFeatures":
                                {
                                    poco.CustomFeatures.Add(ReadElementText(xmlReader));

                                    break;
                                }
                            case "description":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectSingleValueProxy(poco, "Description", href, xmlReader);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        SkipElement(xmlReader);
                                    }

                                    break;
                                }
                            case "endLabelStyle":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectSingleValueProxy(poco, "EndLabelStyle", href, xmlReader);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.EndLabelStyle = (Auriga.Diagram.Diagram.IEndLabelStyle)this.Facade.QueryElement(xmlReader, documentName, namespaceUri);
                                    }

                                    break;
                                }
                            default:
                                if (this.XmiReaderSettings.UseStrictReading)
                                {
                                    throw new NotSupportedException($"BracketEdgeStyleReader: {xmlReader.LocalName} at line:position {xmlLineInfo?.LineNumber}:{xmlLineInfo?.LinePosition}");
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
                this.Logger.LogWarning("Expected an element to read BracketEdgeStyle but found {NodeType} at line {Line}:{Position}", xmlReader.NodeType, xmlLineInfo?.LineNumber ?? -1, xmlLineInfo?.LinePosition ?? -1);
            }

            return poco;
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
