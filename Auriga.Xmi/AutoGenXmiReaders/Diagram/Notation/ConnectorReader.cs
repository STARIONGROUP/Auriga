// ------------------------------------------------------------------------------------------------
// <copyright file="ConnectorReader.cs" company="Starion Group S.A.">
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
    using System.Threading;
    using System.Threading.Tasks;
    using System.Xml;

    using Auriga.Core;
    using Auriga.Xmi.Core.Cache;
    using Auriga.Xmi.Core.Readers;

    using Microsoft.Extensions.Logging;

    /// <summary>
    /// The generated XMI reader that instantiates and populates an <c>Connector</c> from its
    /// XMI representation. Contained elements are read recursively; cross-references are collected for the
    /// reference-resolution pass.
    /// </summary>
    public class ConnectorReader : XmiElementReader, IXmiElementReader<Auriga.Diagram.Notation.IConnector>, IXmiElementAsyncReader
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ConnectorReader"/> class.
        /// </summary>
        /// <param name="cache">the element cache</param>
        /// <param name="facade">the reader facade used to read contained elements</param>
        /// <param name="settings">the reader settings (e.g. strict vs. lenient reading)</param>
        /// <param name="loggerFactory">the logger factory, or <c>null</c> to disable logging</param>
        public ConnectorReader(IXmiElementCache cache, IXmiReaderFacade facade, IXmiReaderSettings settings, ILoggerFactory loggerFactory)
            : base(cache, facade, settings, loggerFactory)
        {
        }

        /// <summary>
        /// The XML names of the attributes <c>Connector</c> declares. An attribute outside this
        /// set is uninterpreted and is captured verbatim so a write can re-emit it.
        /// </summary>
        private static readonly System.Collections.Generic.HashSet<string> KnownAttributes = new System.Collections.Generic.HashSet<string>(System.StringComparer.Ordinal)
        {
            "avoidObstructions",
            "closestDistance",
            "element",
            "jumpLinkStatus",
            "jumpLinkType",
            "jumpLinksReverse",
            "lineColor",
            "lineWidth",
            "roundedBendpointsRadius",
            "routing",
            "smoothness",
            "source",
            "target",
            "type",
            "visible",
        };

        /// <summary>
        /// Reads an <c>Connector</c> from the element at the cursor of the supplied reader.
        /// </summary>
        /// <param name="xmlReader">the reader positioned on the element</param>
        /// <param name="documentName">the document being read, relative to the model's main file</param>
        /// <param name="namespaceUri">the namespace URI in scope for the document being read</param>
        /// <returns>the populated <see cref="Auriga.Diagram.Notation.IConnector"/></returns>
        public Auriga.Diagram.Notation.IConnector Read(XmlReader xmlReader, string documentName, string namespaceUri)
        {
            CheckReadArguments(xmlReader, documentName, namespaceUri);

            var poco = new Auriga.Diagram.Notation.Connector();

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
                            case "bendpoints":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectSingleValueProxy(poco, "Bendpoints", href, xmlReader);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.Bendpoints = (Auriga.Diagram.Notation.IBendpoints)this.Facade.QueryElement(xmlReader, documentName, namespaceUri);
                                    }

                                    break;
                                }
                            case "element":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectSingleValueProxy(poco, "Element", href, xmlReader);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        CollectExplicitlyEmptyReference(poco, "Element", xmlReader);
                                        SkipElement(xmlReader);
                                    }

                                    break;
                                }
                            case "children":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectContainedProxy(poco, "PersistedChildren", href, xmlReader, poco.PersistedChildren);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.PersistedChildren.Add((Auriga.Diagram.Notation.INode)this.Facade.QueryElement(xmlReader, documentName, namespaceUri));
                                    }

                                    break;
                                }
                            case "source":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectSingleValueProxy(poco, "Source", href, xmlReader);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        SkipElement(xmlReader);
                                    }

                                    break;
                                }
                            case "sourceAnchor":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectSingleValueProxy(poco, "SourceAnchor", href, xmlReader);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.SourceAnchor = (Auriga.Diagram.Notation.IAnchor)this.Facade.QueryElement(xmlReader, documentName, namespaceUri);
                                    }

                                    break;
                                }
                            case "styles":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectContainedProxy(poco, "Styles", href, xmlReader, poco.Styles);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.Styles.Add((Auriga.Diagram.Notation.IStyle)this.Facade.QueryElement(xmlReader, documentName, namespaceUri));
                                    }

                                    break;
                                }
                            case "target":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectSingleValueProxy(poco, "Target", href, xmlReader);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        SkipElement(xmlReader);
                                    }

                                    break;
                                }
                            case "targetAnchor":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectSingleValueProxy(poco, "TargetAnchor", href, xmlReader);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.TargetAnchor = (Auriga.Diagram.Notation.IAnchor)this.Facade.QueryElement(xmlReader, documentName, namespaceUri);
                                    }

                                    break;
                                }
                            default:
                                if (this.XmiReaderSettings.UseStrictReading)
                                {
                                    throw new NotSupportedException($"ConnectorReader: {xmlReader.LocalName} at line:position {xmlLineInfo?.LineNumber}:{xmlLineInfo?.LinePosition}");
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
                this.Logger.LogWarning("Expected an element to read Connector but found {NodeType} at line {Line}:{Position}", xmlReader.NodeType, xmlLineInfo?.LineNumber ?? -1, xmlLineInfo?.LinePosition ?? -1);
            }

            return poco;
        }

        /// <summary>
        /// Reads an <c>Connector</c> from the element at the cursor of the supplied reader,
        /// asynchronously.
        /// </summary>
        /// <param name="xmlReader">the reader positioned on the element, created with <see cref="XmlReaderSettings.Async"/></param>
        /// <param name="documentName">the document being read, relative to the model's main file</param>
        /// <param name="namespaceUri">the namespace URI in scope for the document being read</param>
        /// <param name="cancellationToken">the token that cancels the read</param>
        /// <returns>a task that completes with the populated <see cref="Auriga.Diagram.Notation.IConnector"/></returns>
        public async Task<IAurigaElement> ReadAsync(XmlReader xmlReader, string documentName, string namespaceUri, CancellationToken cancellationToken = default)
        {
            CheckReadArguments(xmlReader, documentName, namespaceUri);

            var poco = new Auriga.Diagram.Notation.Connector();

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
                            case "bendpoints":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectSingleValueProxy(poco, "Bendpoints", href, xmlReader);
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }
                                    else
                                    {
                                        poco.Bendpoints = (Auriga.Diagram.Notation.IBendpoints)await this.Facade.QueryElementAsync(xmlReader, documentName, namespaceUri, cancellationToken: cancellationToken).ConfigureAwait(false);
                                    }

                                    break;
                                }
                            case "element":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectSingleValueProxy(poco, "Element", href, xmlReader);
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }
                                    else
                                    {
                                        CollectExplicitlyEmptyReference(poco, "Element", xmlReader);
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }

                                    break;
                                }
                            case "children":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectContainedProxy(poco, "PersistedChildren", href, xmlReader, poco.PersistedChildren);
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }
                                    else
                                    {
                                        poco.PersistedChildren.Add((Auriga.Diagram.Notation.INode)await this.Facade.QueryElementAsync(xmlReader, documentName, namespaceUri, cancellationToken: cancellationToken).ConfigureAwait(false));
                                    }

                                    break;
                                }
                            case "source":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectSingleValueProxy(poco, "Source", href, xmlReader);
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }
                                    else
                                    {
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }

                                    break;
                                }
                            case "sourceAnchor":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectSingleValueProxy(poco, "SourceAnchor", href, xmlReader);
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }
                                    else
                                    {
                                        poco.SourceAnchor = (Auriga.Diagram.Notation.IAnchor)await this.Facade.QueryElementAsync(xmlReader, documentName, namespaceUri, cancellationToken: cancellationToken).ConfigureAwait(false);
                                    }

                                    break;
                                }
                            case "styles":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectContainedProxy(poco, "Styles", href, xmlReader, poco.Styles);
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }
                                    else
                                    {
                                        poco.Styles.Add((Auriga.Diagram.Notation.IStyle)await this.Facade.QueryElementAsync(xmlReader, documentName, namespaceUri, cancellationToken: cancellationToken).ConfigureAwait(false));
                                    }

                                    break;
                                }
                            case "target":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectSingleValueProxy(poco, "Target", href, xmlReader);
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }
                                    else
                                    {
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }

                                    break;
                                }
                            case "targetAnchor":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectSingleValueProxy(poco, "TargetAnchor", href, xmlReader);
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }
                                    else
                                    {
                                        poco.TargetAnchor = (Auriga.Diagram.Notation.IAnchor)await this.Facade.QueryElementAsync(xmlReader, documentName, namespaceUri, cancellationToken: cancellationToken).ConfigureAwait(false);
                                    }

                                    break;
                                }
                            default:
                                if (this.XmiReaderSettings.UseStrictReading)
                                {
                                    throw new NotSupportedException($"ConnectorReader: {xmlReader.LocalName} at line:position {xmlLineInfo?.LineNumber}:{xmlLineInfo?.LinePosition}");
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
                this.Logger.LogWarning("Expected an element to read Connector but found {NodeType} at line {Line}:{Position}", xmlReader.NodeType, xmlLineInfo?.LineNumber ?? -1, xmlLineInfo?.LinePosition ?? -1);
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
        private string ReadStartTag(Auriga.Diagram.Notation.Connector poco, XmlReader xmlReader, string documentName, string namespaceUri, IXmlLineInfo xmlLineInfo)
        {
            this.Logger.LogTrace("reading Connector at line:position {LineNumber}:{LinePosition}", xmlLineInfo?.LineNumber, xmlLineInfo?.LinePosition);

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
                var raw = xmlReader.GetAttribute("avoidObstructions");
                if (!string.IsNullOrEmpty(raw))
                {
                    if (bool.TryParse(raw, out var parsed))
                    {
                        poco.AvoidObstructions = parsed;
                    }
                    else
                    {
                        this.HandleInvalidValue(poco, "avoidObstructions", raw, "boolean", xmlLineInfo);
                    }
                }
            }
            {
                var raw = xmlReader.GetAttribute("closestDistance");
                if (!string.IsNullOrEmpty(raw))
                {
                    if (bool.TryParse(raw, out var parsed))
                    {
                        poco.ClosestDistance = parsed;
                    }
                    else
                    {
                        this.HandleInvalidValue(poco, "closestDistance", raw, "boolean", xmlLineInfo);
                    }
                }
            }
            this.CollectSingleValueReference(poco, "Element", xmlReader.GetAttribute("element"), xmlReader);
            {
                var raw = xmlReader.GetAttribute("jumpLinkStatus");
                if (!string.IsNullOrEmpty(raw))
                {
                    if (Auriga.Extensions.JumpLinkStatusProvider.TryParse(raw.AsSpan(), out var parsed))
                    {
                        poco.JumpLinkStatus = parsed;
                    }
                    else
                    {
                        this.HandleUnknownEnumLiteral(poco, "JumpLinkStatus", "jumpLinkStatus", raw, xmlLineInfo);
                    }
                }
            }
            {
                var raw = xmlReader.GetAttribute("jumpLinkType");
                if (!string.IsNullOrEmpty(raw))
                {
                    if (Auriga.Extensions.JumpLinkTypeProvider.TryParse(raw.AsSpan(), out var parsed))
                    {
                        poco.JumpLinkType = parsed;
                    }
                    else
                    {
                        this.HandleUnknownEnumLiteral(poco, "JumpLinkType", "jumpLinkType", raw, xmlLineInfo);
                    }
                }
            }
            {
                var raw = xmlReader.GetAttribute("jumpLinksReverse");
                if (!string.IsNullOrEmpty(raw))
                {
                    if (bool.TryParse(raw, out var parsed))
                    {
                        poco.JumpLinksReverse = parsed;
                    }
                    else
                    {
                        this.HandleInvalidValue(poco, "jumpLinksReverse", raw, "boolean", xmlLineInfo);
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
                var raw = xmlReader.GetAttribute("routing");
                if (!string.IsNullOrEmpty(raw))
                {
                    if (Auriga.Extensions.RoutingProvider.TryParse(raw.AsSpan(), out var parsed))
                    {
                        poco.Routing = parsed;
                    }
                    else
                    {
                        this.HandleUnknownEnumLiteral(poco, "Routing", "routing", raw, xmlLineInfo);
                    }
                }
            }
            {
                var raw = xmlReader.GetAttribute("smoothness");
                if (!string.IsNullOrEmpty(raw))
                {
                    if (Auriga.Extensions.SmoothnessProvider.TryParse(raw.AsSpan(), out var parsed))
                    {
                        poco.Smoothness = parsed;
                    }
                    else
                    {
                        this.HandleUnknownEnumLiteral(poco, "Smoothness", "smoothness", raw, xmlLineInfo);
                    }
                }
            }
            this.CollectSingleValueReference(poco, "Source", xmlReader.GetAttribute("source"), xmlReader);
            this.CollectSingleValueReference(poco, "Target", xmlReader.GetAttribute("target"), xmlReader);
            poco.Type = xmlReader.GetAttribute("type");
            {
                var raw = xmlReader.GetAttribute("visible");
                if (!string.IsNullOrEmpty(raw))
                {
                    if (bool.TryParse(raw, out var parsed))
                    {
                        poco.Visible = parsed;
                    }
                    else
                    {
                        this.HandleInvalidValue(poco, "visible", raw, "boolean", xmlLineInfo);
                    }
                }
            }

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
