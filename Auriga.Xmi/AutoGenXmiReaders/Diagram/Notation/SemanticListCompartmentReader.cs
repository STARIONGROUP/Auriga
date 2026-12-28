// ------------------------------------------------------------------------------------------------
// <copyright file="SemanticListCompartmentReader.cs" company="Starion Group S.A.">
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
    /// The generated XMI reader that instantiates and populates an <c>SemanticListCompartment</c> from its
    /// XMI representation. Contained elements are read recursively; cross-references are collected for the
    /// reference-resolution pass.
    /// </summary>
    public class SemanticListCompartmentReader : XmiElementReader, IXmiElementReader<Auriga.Diagram.Notation.ISemanticListCompartment>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SemanticListCompartmentReader"/> class.
        /// </summary>
        /// <param name="cache">the element cache</param>
        /// <param name="facade">the reader facade used to read contained elements</param>
        /// <param name="settings">the reader settings (e.g. strict vs. lenient reading)</param>
        /// <param name="loggerFactory">the logger factory, or <c>null</c> to disable logging</param>
        public SemanticListCompartmentReader(IXmiElementCache cache, IXmiReaderFacade facade, IXmiReaderSettings settings, ILoggerFactory loggerFactory)
            : base(cache, facade, settings, loggerFactory)
        {
        }

        /// <summary>
        /// The XML names of the attributes <c>SemanticListCompartment</c> declares. An attribute outside this
        /// set is uninterpreted and is captured verbatim so a write can re-emit it.
        /// </summary>
        private static readonly System.Collections.Generic.HashSet<string> KnownAttributes = new System.Collections.Generic.HashSet<string>(System.StringComparer.Ordinal)
        {
            "collapsed",
            "element",
            "filteredObjects",
            "filtering",
            "filteringKeys",
            "showTitle",
            "sortedObjects",
            "sorting",
            "sortingKeys",
            "type",
            "visible",
        };

        /// <summary>
        /// Reads an <c>SemanticListCompartment</c> from the element at the cursor of the supplied reader.
        /// </summary>
        /// <param name="xmlReader">the reader positioned on the element</param>
        /// <param name="documentName">the document being read, relative to the model's main file</param>
        /// <param name="namespaceUri">the namespace URI in scope for the document being read</param>
        /// <returns>the populated <see cref="Auriga.Diagram.Notation.ISemanticListCompartment"/></returns>
        public Auriga.Diagram.Notation.ISemanticListCompartment Read(XmlReader xmlReader, string documentName, string namespaceUri)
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

            var poco = new Auriga.Diagram.Notation.SemanticListCompartment();

            var xmlLineInfo = xmlReader as IXmlLineInfo;

            if (xmlReader.MoveToContent() == XmlNodeType.Element)
            {
                this.Logger.LogTrace("reading SemanticListCompartment at line:position {LineNumber}:{LinePosition}", xmlLineInfo?.LineNumber, xmlLineInfo?.LinePosition);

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
                    var raw = xmlReader.GetAttribute("collapsed");
                    if (!string.IsNullOrEmpty(raw))
                    {
                        if (bool.TryParse(raw, out var parsed))
                        {
                            poco.Collapsed = parsed;
                        }
                        else
                        {
                            this.HandleInvalidValue(poco, "collapsed", raw, "boolean", xmlLineInfo);
                        }
                    }
                }
                this.CollectSingleValueReference(poco, "Element", xmlReader.GetAttribute("element"), xmlReader);
                this.CollectMultiValueReferences(poco, "FilteredObjects", xmlReader.GetAttribute("filteredObjects"), xmlReader);
                {
                    var raw = xmlReader.GetAttribute("filtering");
                    if (!string.IsNullOrEmpty(raw))
                    {
                        if (Auriga.Extensions.FilteringProvider.TryParse(raw.AsSpan(), out var parsed))
                        {
                            poco.Filtering = parsed;
                        }
                        else
                        {
                            this.HandleUnknownEnumLiteral(poco, "Filtering", "filtering", raw, xmlLineInfo);
                        }
                    }
                }
                poco.FilteringKeys = xmlReader.GetAttribute("filteringKeys");
                {
                    var raw = xmlReader.GetAttribute("showTitle");
                    if (!string.IsNullOrEmpty(raw))
                    {
                        if (bool.TryParse(raw, out var parsed))
                        {
                            poco.ShowTitle = parsed;
                        }
                        else
                        {
                            this.HandleInvalidValue(poco, "showTitle", raw, "boolean", xmlLineInfo);
                        }
                    }
                }
                this.CollectMultiValueReferences(poco, "SortedObjects", xmlReader.GetAttribute("sortedObjects"), xmlReader);
                {
                    var raw = xmlReader.GetAttribute("sorting");
                    if (!string.IsNullOrEmpty(raw))
                    {
                        if (Auriga.Extensions.SortingProvider.TryParse(raw.AsSpan(), out var parsed))
                        {
                            poco.Sorting = parsed;
                        }
                        else
                        {
                            this.HandleUnknownEnumLiteral(poco, "Sorting", "sorting", raw, xmlLineInfo);
                        }
                    }
                }
                poco.SortingKeys = xmlReader.GetAttribute("sortingKeys");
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

                if (!xmlReader.IsEmptyElement)
                {
                    var depth = xmlReader.Depth;
                    var isOnNextNode = false;

                    while (MoveToNextChildElement(xmlReader, depth, ref isOnNextNode))
                    {
                        switch (xmlReader.LocalName)
                        {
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
                            case "filteredObjects":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectMultiValueProxy(poco, "FilteredObjects", href, xmlReader);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        SkipElement(xmlReader);
                                    }

                                    break;
                                }
                            case "layoutConstraint":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectSingleValueProxy(poco, "LayoutConstraint", href, xmlReader);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.LayoutConstraint = (Auriga.Diagram.Notation.ILayoutConstraint)this.Facade.QueryElement(xmlReader, documentName, namespaceUri);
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
                            case "sortedObjects":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectMultiValueProxy(poco, "SortedObjects", href, xmlReader);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        SkipElement(xmlReader);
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
                            default:
                                if (this.XmiReaderSettings.UseStrictReading)
                                {
                                    throw new NotSupportedException($"SemanticListCompartmentReader: {xmlReader.LocalName} at line:position {xmlLineInfo?.LineNumber}:{xmlLineInfo?.LinePosition}");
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
                this.Logger.LogWarning("Expected an element to read SemanticListCompartment but found {NodeType} at line {Line}:{Position}", xmlReader.NodeType, xmlLineInfo?.LineNumber ?? -1, xmlLineInfo?.LinePosition ?? -1);
            }

            return poco;
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
