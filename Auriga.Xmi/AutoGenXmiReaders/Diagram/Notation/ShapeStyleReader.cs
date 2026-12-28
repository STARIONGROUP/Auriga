// ------------------------------------------------------------------------------------------------
// <copyright file="ShapeStyleReader.cs" company="Starion Group S.A.">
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

namespace Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation
{
    using System;
    using System.Xml;

    using Auriga.Xmi.Core.Cache;
    using Auriga.Xmi.Core.Readers;

    using Microsoft.Extensions.Logging;

    /// <summary>
    /// The generated XMI reader that instantiates and populates an <c>ShapeStyle</c> from its
    /// XMI representation. Contained elements are read recursively; cross-references are collected for the
    /// reference-resolution pass.
    /// </summary>
    public class ShapeStyleReader : XmiElementReader, IXmiElementReader<Auriga.Diagram.Notation.IShapeStyle>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ShapeStyleReader"/> class.
        /// </summary>
        /// <param name="cache">the element cache</param>
        /// <param name="facade">the reader facade used to read contained elements</param>
        /// <param name="settings">the reader settings (e.g. strict vs. lenient reading)</param>
        /// <param name="loggerFactory">the logger factory, or <c>null</c> to disable logging</param>
        public ShapeStyleReader(IXmiElementCache cache, IXmiReaderFacade facade, IXmiReaderSettings settings, ILoggerFactory loggerFactory)
            : base(cache, facade, settings, loggerFactory)
        {
        }

        /// <summary>
        /// The XML names of the attributes <c>ShapeStyle</c> declares. An attribute outside this
        /// set is uninterpreted and is captured verbatim so a write can re-emit it.
        /// </summary>
        private static readonly System.Collections.Generic.HashSet<string> KnownAttributes = new System.Collections.Generic.HashSet<string>(System.StringComparer.Ordinal)
        {
            "bold",
            "description",
            "fillColor",
            "fontColor",
            "fontHeight",
            "fontName",
            "gradient",
            "italic",
            "lineColor",
            "lineWidth",
            "roundedBendpointsRadius",
            "strikeThrough",
            "transparency",
            "underline",
        };

        /// <summary>
        /// Reads an <c>ShapeStyle</c> from the element at the cursor of the supplied reader.
        /// </summary>
        /// <param name="xmlReader">the reader positioned on the element</param>
        /// <param name="documentName">the document being read, relative to the model's main file</param>
        /// <param name="namespaceUri">the namespace URI in scope for the document being read</param>
        /// <returns>the populated <see cref="Auriga.Diagram.Notation.IShapeStyle"/></returns>
        public Auriga.Diagram.Notation.IShapeStyle Read(XmlReader xmlReader, string documentName, string namespaceUri)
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

            var poco = new Auriga.Diagram.Notation.ShapeStyle();

            var xmlLineInfo = xmlReader as IXmlLineInfo;

            if (xmlReader.MoveToContent() == XmlNodeType.Element)
            {
                this.Logger.LogTrace("reading ShapeStyle at line:position {LineNumber}:{LinePosition}", xmlLineInfo?.LineNumber, xmlLineInfo?.LinePosition);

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
                    var raw = xmlReader.GetAttribute("bold");
                    if (!string.IsNullOrEmpty(raw))
                    {
                        if (bool.TryParse(raw, out var parsed))
                        {
                            poco.Bold = parsed;
                        }
                        else
                        {
                            this.HandleInvalidValue(poco, "bold", raw, "boolean", xmlLineInfo);
                        }
                    }
                }
                poco.Description = xmlReader.GetAttribute("description");
                {
                    var raw = xmlReader.GetAttribute("fillColor");
                    if (!string.IsNullOrEmpty(raw))
                    {
                        if (int.TryParse(raw, System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out var parsed))
                        {
                            poco.FillColor = parsed;
                        }
                        else
                        {
                            this.HandleInvalidValue(poco, "fillColor", raw, "32-bit integer", xmlLineInfo);
                        }
                    }
                }
                {
                    var raw = xmlReader.GetAttribute("fontColor");
                    if (!string.IsNullOrEmpty(raw))
                    {
                        if (int.TryParse(raw, System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out var parsed))
                        {
                            poco.FontColor = parsed;
                        }
                        else
                        {
                            this.HandleInvalidValue(poco, "fontColor", raw, "32-bit integer", xmlLineInfo);
                        }
                    }
                }
                {
                    var raw = xmlReader.GetAttribute("fontHeight");
                    if (!string.IsNullOrEmpty(raw))
                    {
                        if (int.TryParse(raw, System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out var parsed))
                        {
                            poco.FontHeight = parsed;
                        }
                        else
                        {
                            this.HandleInvalidValue(poco, "fontHeight", raw, "32-bit integer", xmlLineInfo);
                        }
                    }
                }
                poco.FontName = xmlReader.GetAttribute("fontName");
                poco.Gradient = xmlReader.GetAttribute("gradient");
                {
                    var raw = xmlReader.GetAttribute("italic");
                    if (!string.IsNullOrEmpty(raw))
                    {
                        if (bool.TryParse(raw, out var parsed))
                        {
                            poco.Italic = parsed;
                        }
                        else
                        {
                            this.HandleInvalidValue(poco, "italic", raw, "boolean", xmlLineInfo);
                        }
                    }
                }
                {
                    var raw = xmlReader.GetAttribute("lineColor");
                    if (!string.IsNullOrEmpty(raw))
                    {
                        if (int.TryParse(raw, System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out var parsed))
                        {
                            poco.LineColor = parsed;
                        }
                        else
                        {
                            this.HandleInvalidValue(poco, "lineColor", raw, "32-bit integer", xmlLineInfo);
                        }
                    }
                }
                {
                    var raw = xmlReader.GetAttribute("lineWidth");
                    if (!string.IsNullOrEmpty(raw))
                    {
                        if (int.TryParse(raw, System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out var parsed))
                        {
                            poco.LineWidth = parsed;
                        }
                        else
                        {
                            this.HandleInvalidValue(poco, "lineWidth", raw, "32-bit integer", xmlLineInfo);
                        }
                    }
                }
                {
                    var raw = xmlReader.GetAttribute("roundedBendpointsRadius");
                    if (!string.IsNullOrEmpty(raw))
                    {
                        if (int.TryParse(raw, System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out var parsed))
                        {
                            poco.RoundedBendpointsRadius = parsed;
                        }
                        else
                        {
                            this.HandleInvalidValue(poco, "roundedBendpointsRadius", raw, "32-bit integer", xmlLineInfo);
                        }
                    }
                }
                {
                    var raw = xmlReader.GetAttribute("strikeThrough");
                    if (!string.IsNullOrEmpty(raw))
                    {
                        if (bool.TryParse(raw, out var parsed))
                        {
                            poco.StrikeThrough = parsed;
                        }
                        else
                        {
                            this.HandleInvalidValue(poco, "strikeThrough", raw, "boolean", xmlLineInfo);
                        }
                    }
                }
                {
                    var raw = xmlReader.GetAttribute("transparency");
                    if (!string.IsNullOrEmpty(raw))
                    {
                        if (int.TryParse(raw, System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out var parsed))
                        {
                            poco.Transparency = parsed;
                        }
                        else
                        {
                            this.HandleInvalidValue(poco, "transparency", raw, "32-bit integer", xmlLineInfo);
                        }
                    }
                }
                {
                    var raw = xmlReader.GetAttribute("underline");
                    if (!string.IsNullOrEmpty(raw))
                    {
                        if (bool.TryParse(raw, out var parsed))
                        {
                            poco.Underline = parsed;
                        }
                        else
                        {
                            this.HandleInvalidValue(poco, "underline", raw, "boolean", xmlLineInfo);
                        }
                    }
                }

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
                            default:
                                if (this.XmiReaderSettings.UseStrictReading)
                                {
                                    throw new NotSupportedException($"ShapeStyleReader: {xmlReader.LocalName} at line:position {xmlLineInfo?.LineNumber}:{xmlLineInfo?.LinePosition}");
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
                this.Logger.LogWarning("Expected an element to read ShapeStyle but found {NodeType} at line {Line}:{Position}", xmlReader.NodeType, xmlLineInfo?.LineNumber ?? -1, xmlLineInfo?.LinePosition ?? -1);
            }

            return poco;
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
