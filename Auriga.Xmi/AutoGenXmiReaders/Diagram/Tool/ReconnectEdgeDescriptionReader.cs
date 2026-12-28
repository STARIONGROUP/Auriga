// ------------------------------------------------------------------------------------------------
// <copyright file="ReconnectEdgeDescriptionReader.cs" company="Starion Group S.A.">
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

namespace Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Tool
{
    using System;
    using System.Xml;

    using Auriga.Xmi.Core.Cache;
    using Auriga.Xmi.Core.Readers;

    using Microsoft.Extensions.Logging;

    /// <summary>
    /// The generated XMI reader that instantiates and populates an <c>ReconnectEdgeDescription</c> from its
    /// XMI representation. Contained elements are read recursively; cross-references are collected for the
    /// reference-resolution pass.
    /// </summary>
    public class ReconnectEdgeDescriptionReader : XmiElementReader, IXmiElementReader<Auriga.Diagram.Diagram.Description.Tool.IReconnectEdgeDescription>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ReconnectEdgeDescriptionReader"/> class.
        /// </summary>
        /// <param name="cache">the element cache</param>
        /// <param name="facade">the reader facade used to read contained elements</param>
        /// <param name="settings">the reader settings (e.g. strict vs. lenient reading)</param>
        /// <param name="loggerFactory">the logger factory, or <c>null</c> to disable logging</param>
        public ReconnectEdgeDescriptionReader(IXmiElementCache cache, IXmiReaderFacade facade, IXmiReaderSettings settings, ILoggerFactory loggerFactory)
            : base(cache, facade, settings, loggerFactory)
        {
        }

        /// <summary>
        /// The XML names of the attributes <c>ReconnectEdgeDescription</c> declares. An attribute outside this
        /// set is uninterpreted and is captured verbatim so a write can re-emit it.
        /// </summary>
        private static readonly System.Collections.Generic.HashSet<string> KnownAttributes = new System.Collections.Generic.HashSet<string>(System.StringComparer.Ordinal)
        {
            "documentation",
            "elementsToSelect",
            "forceRefresh",
            "inverseSelectionOrder",
            "label",
            "name",
            "precondition",
            "reconnectionKind",
        };

        /// <summary>
        /// Reads an <c>ReconnectEdgeDescription</c> from the element at the cursor of the supplied reader.
        /// </summary>
        /// <param name="xmlReader">the reader positioned on the element</param>
        /// <param name="documentName">the document being read, relative to the model's main file</param>
        /// <param name="namespaceUri">the namespace URI in scope for the document being read</param>
        /// <returns>the populated <see cref="Auriga.Diagram.Diagram.Description.Tool.IReconnectEdgeDescription"/></returns>
        public Auriga.Diagram.Diagram.Description.Tool.IReconnectEdgeDescription Read(XmlReader xmlReader, string documentName, string namespaceUri)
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

            var poco = new Auriga.Diagram.Diagram.Description.Tool.ReconnectEdgeDescription();

            var xmlLineInfo = xmlReader as IXmlLineInfo;

            if (xmlReader.MoveToContent() == XmlNodeType.Element)
            {
                this.Logger.LogTrace("reading ReconnectEdgeDescription at line:position {LineNumber}:{LinePosition}", xmlLineInfo?.LineNumber, xmlLineInfo?.LinePosition);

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
                poco.Documentation = xmlReader.GetAttribute("documentation");
                poco.ElementsToSelect = xmlReader.GetAttribute("elementsToSelect");
                {
                    var raw = xmlReader.GetAttribute("forceRefresh");
                    if (!string.IsNullOrEmpty(raw))
                    {
                        if (bool.TryParse(raw, out var parsed))
                        {
                            poco.ForceRefresh = parsed;
                        }
                        else
                        {
                            this.HandleInvalidValue(poco, "forceRefresh", raw, "boolean", xmlLineInfo);
                        }
                    }
                }
                {
                    var raw = xmlReader.GetAttribute("inverseSelectionOrder");
                    if (!string.IsNullOrEmpty(raw))
                    {
                        if (bool.TryParse(raw, out var parsed))
                        {
                            poco.InverseSelectionOrder = parsed;
                        }
                        else
                        {
                            this.HandleInvalidValue(poco, "inverseSelectionOrder", raw, "boolean", xmlLineInfo);
                        }
                    }
                }
                poco.Label = xmlReader.GetAttribute("label");
                poco.Name = xmlReader.GetAttribute("name");
                poco.Precondition = xmlReader.GetAttribute("precondition");
                {
                    var raw = xmlReader.GetAttribute("reconnectionKind");
                    if (!string.IsNullOrEmpty(raw))
                    {
                        if (Auriga.Extensions.ReconnectionKindProvider.TryParse(raw.AsSpan(), out var parsed))
                        {
                            poco.ReconnectionKind = parsed;
                        }
                        else
                        {
                            this.HandleUnknownEnumLiteral(poco, "ReconnectionKind", "reconnectionKind", raw, xmlLineInfo);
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
                            case "edgeView":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectSingleValueProxy(poco, "EdgeView", href, xmlReader);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.EdgeView = (Auriga.Diagram.Viewpoint.Description.Tool.IElementSelectVariable)this.Facade.QueryElement(xmlReader, documentName, namespaceUri);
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
                                        poco.Element = (Auriga.Diagram.Viewpoint.Description.Tool.IElementSelectVariable)this.Facade.QueryElement(xmlReader, documentName, namespaceUri);
                                    }

                                    break;
                                }
                            case "filters":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectContainedProxy(poco, "Filters", href, xmlReader, poco.Filters);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.Filters.Add((Auriga.Diagram.Viewpoint.Description.Tool.IToolFilterDescription)this.Facade.QueryElement(xmlReader, documentName, namespaceUri));
                                    }

                                    break;
                                }
                            case "initialOperation":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectSingleValueProxy(poco, "InitialOperation", href, xmlReader);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.InitialOperation = (Auriga.Diagram.Viewpoint.Description.Tool.IInitialOperation)this.Facade.QueryElement(xmlReader, documentName, namespaceUri);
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
                                        poco.Source = (Auriga.Diagram.Diagram.Description.Tool.ISourceEdgeCreationVariable)this.Facade.QueryElement(xmlReader, documentName, namespaceUri);
                                    }

                                    break;
                                }
                            case "sourceView":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectSingleValueProxy(poco, "SourceView", href, xmlReader);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.SourceView = (Auriga.Diagram.Diagram.Description.Tool.ISourceEdgeViewCreationVariable)this.Facade.QueryElement(xmlReader, documentName, namespaceUri);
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
                                        poco.Target = (Auriga.Diagram.Diagram.Description.Tool.ITargetEdgeCreationVariable)this.Facade.QueryElement(xmlReader, documentName, namespaceUri);
                                    }

                                    break;
                                }
                            case "targetView":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectSingleValueProxy(poco, "TargetView", href, xmlReader);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.TargetView = (Auriga.Diagram.Diagram.Description.Tool.ITargetEdgeViewCreationVariable)this.Facade.QueryElement(xmlReader, documentName, namespaceUri);
                                    }

                                    break;
                                }
                            default:
                                if (this.XmiReaderSettings.UseStrictReading)
                                {
                                    throw new NotSupportedException($"ReconnectEdgeDescriptionReader: {xmlReader.LocalName} at line:position {xmlLineInfo?.LineNumber}:{xmlLineInfo?.LinePosition}");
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
                this.Logger.LogWarning("Expected an element to read ReconnectEdgeDescription but found {NodeType} at line {Line}:{Position}", xmlReader.NodeType, xmlLineInfo?.LineNumber ?? -1, xmlLineInfo?.LinePosition ?? -1);
            }

            return poco;
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
