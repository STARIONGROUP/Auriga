// ------------------------------------------------------------------------------------------------
// <copyright file="BasicMessageMappingReader.cs" company="Starion Group S.A.">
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

namespace Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Description
{
    using System;
    using System.Xml;

    using Auriga.Xmi.Core.Cache;
    using Auriga.Xmi.Core.Readers;

    using Microsoft.Extensions.Logging;

    /// <summary>
    /// The generated XMI reader that instantiates and populates an <c>BasicMessageMapping</c> from its
    /// XMI representation. Contained elements are read recursively; cross-references are collected for the
    /// reference-resolution pass.
    /// </summary>
    public class BasicMessageMappingReader : XmiElementReader, IXmiElementReader<Auriga.Diagram.Sequence.Description.IBasicMessageMapping>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="BasicMessageMappingReader"/> class.
        /// </summary>
        /// <param name="cache">the element cache</param>
        /// <param name="facade">the reader facade used to read contained elements</param>
        /// <param name="settings">the reader settings (e.g. strict vs. lenient reading)</param>
        /// <param name="loggerFactory">the logger factory, or <c>null</c> to disable logging</param>
        public BasicMessageMappingReader(IXmiElementCache cache, IXmiReaderFacade facade, IXmiReaderSettings settings, ILoggerFactory loggerFactory)
            : base(cache, facade, settings, loggerFactory)
        {
        }

        /// <summary>
        /// The XML names of the attributes <c>BasicMessageMapping</c> declares. An attribute outside this
        /// set is uninterpreted and is captured verbatim so a write can re-emit it.
        /// </summary>
        private static readonly System.Collections.Generic.HashSet<string> KnownAttributes = new System.Collections.Generic.HashSet<string>(System.StringComparer.Ordinal)
        {
            "createElements",
            "deletionDescription",
            "detailDescriptions",
            "documentation",
            "domainClass",
            "doubleClickDescription",
            "label",
            "labelDirectEdit",
            "name",
            "navigationDescriptions",
            "oblique",
            "pasteDescriptions",
            "pathExpression",
            "pathNodeMapping",
            "preconditionExpression",
            "receivingEndFinderExpression",
            "reconnections",
            "semanticCandidatesExpression",
            "semanticElements",
            "sendingEndFinderExpression",
            "sourceFinderExpression",
            "sourceMapping",
            "synchronizationLock",
            "targetExpression",
            "targetFinderExpression",
            "targetMapping",
            "useDomainElement",
        };

        /// <summary>
        /// Reads an <c>BasicMessageMapping</c> from the element at the cursor of the supplied reader.
        /// </summary>
        /// <param name="xmlReader">the reader positioned on the element</param>
        /// <param name="documentName">the document being read, relative to the model's main file</param>
        /// <param name="namespaceUri">the namespace URI in scope for the document being read</param>
        /// <returns>the populated <see cref="Auriga.Diagram.Sequence.Description.IBasicMessageMapping"/></returns>
        public Auriga.Diagram.Sequence.Description.IBasicMessageMapping Read(XmlReader xmlReader, string documentName, string namespaceUri)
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

            var poco = new Auriga.Diagram.Sequence.Description.BasicMessageMapping();

            var xmlLineInfo = xmlReader as IXmlLineInfo;

            if (xmlReader.MoveToContent() == XmlNodeType.Element)
            {
                this.Logger.LogTrace("reading BasicMessageMapping at line:position {LineNumber}:{LinePosition}", xmlLineInfo?.LineNumber, xmlLineInfo?.LinePosition);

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
                    var raw = xmlReader.GetAttribute("createElements");
                    if (!string.IsNullOrEmpty(raw))
                    {
                        if (bool.TryParse(raw, out var parsed))
                        {
                            poco.CreateElements = parsed;
                        }
                        else
                        {
                            this.HandleInvalidValue(poco, "createElements", raw, "boolean", xmlLineInfo);
                        }
                    }
                }
                this.CollectSingleValueReference(poco, "DeletionDescription", xmlReader.GetAttribute("deletionDescription"), xmlReader);
                this.CollectMultiValueReferences(poco, "DetailDescriptions", xmlReader.GetAttribute("detailDescriptions"), xmlReader);
                poco.Documentation = xmlReader.GetAttribute("documentation");
                poco.DomainClass = xmlReader.GetAttribute("domainClass");
                this.CollectSingleValueReference(poco, "DoubleClickDescription", xmlReader.GetAttribute("doubleClickDescription"), xmlReader);
                poco.Label = xmlReader.GetAttribute("label");
                this.CollectSingleValueReference(poco, "LabelDirectEdit", xmlReader.GetAttribute("labelDirectEdit"), xmlReader);
                poco.Name = xmlReader.GetAttribute("name");
                this.CollectMultiValueReferences(poco, "NavigationDescriptions", xmlReader.GetAttribute("navigationDescriptions"), xmlReader);
                {
                    var raw = xmlReader.GetAttribute("oblique");
                    if (!string.IsNullOrEmpty(raw))
                    {
                        if (bool.TryParse(raw, out var parsed))
                        {
                            poco.Oblique = parsed;
                        }
                        else
                        {
                            this.HandleInvalidValue(poco, "oblique", raw, "boolean", xmlLineInfo);
                        }
                    }
                }
                this.CollectMultiValueReferences(poco, "PasteDescriptions", xmlReader.GetAttribute("pasteDescriptions"), xmlReader);
                poco.PathExpression = xmlReader.GetAttribute("pathExpression");
                this.CollectMultiValueReferences(poco, "PathNodeMapping", xmlReader.GetAttribute("pathNodeMapping"), xmlReader);
                poco.PreconditionExpression = xmlReader.GetAttribute("preconditionExpression");
                poco.ReceivingEndFinderExpression = xmlReader.GetAttribute("receivingEndFinderExpression");
                this.CollectMultiValueReferences(poco, "Reconnections", xmlReader.GetAttribute("reconnections"), xmlReader);
                poco.SemanticCandidatesExpression = xmlReader.GetAttribute("semanticCandidatesExpression");
                poco.SemanticElements = xmlReader.GetAttribute("semanticElements");
                poco.SendingEndFinderExpression = xmlReader.GetAttribute("sendingEndFinderExpression");
                poco.SourceFinderExpression = xmlReader.GetAttribute("sourceFinderExpression");
                this.CollectMultiValueReferences(poco, "SourceMapping", xmlReader.GetAttribute("sourceMapping"), xmlReader);
                {
                    var raw = xmlReader.GetAttribute("synchronizationLock");
                    if (!string.IsNullOrEmpty(raw))
                    {
                        if (bool.TryParse(raw, out var parsed))
                        {
                            poco.SynchronizationLock = parsed;
                        }
                        else
                        {
                            this.HandleInvalidValue(poco, "synchronizationLock", raw, "boolean", xmlLineInfo);
                        }
                    }
                }
                poco.TargetExpression = xmlReader.GetAttribute("targetExpression");
                poco.TargetFinderExpression = xmlReader.GetAttribute("targetFinderExpression");
                this.CollectMultiValueReferences(poco, "TargetMapping", xmlReader.GetAttribute("targetMapping"), xmlReader);
                {
                    var raw = xmlReader.GetAttribute("useDomainElement");
                    if (!string.IsNullOrEmpty(raw))
                    {
                        if (bool.TryParse(raw, out var parsed))
                        {
                            poco.UseDomainElement = parsed;
                        }
                        else
                        {
                            this.HandleInvalidValue(poco, "useDomainElement", raw, "boolean", xmlLineInfo);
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
                            case "conditionnalStyles":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectContainedProxy(poco, "ConditionnalStyles", href, xmlReader, poco.ConditionnalStyles);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.ConditionnalStyles.Add((Auriga.Diagram.Diagram.Description.IConditionalEdgeStyleDescription)this.Facade.QueryElement(xmlReader, documentName, namespaceUri));
                                    }

                                    break;
                                }
                            case "deletionDescription":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectSingleValueProxy(poco, "DeletionDescription", href, xmlReader);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        SkipElement(xmlReader);
                                    }

                                    break;
                                }
                            case "detailDescriptions":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectMultiValueProxy(poco, "DetailDescriptions", href, xmlReader);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        SkipElement(xmlReader);
                                    }

                                    break;
                                }
                            case "doubleClickDescription":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectSingleValueProxy(poco, "DoubleClickDescription", href, xmlReader);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        SkipElement(xmlReader);
                                    }

                                    break;
                                }
                            case "labelDirectEdit":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectSingleValueProxy(poco, "LabelDirectEdit", href, xmlReader);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        SkipElement(xmlReader);
                                    }

                                    break;
                                }
                            case "navigationDescriptions":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectMultiValueProxy(poco, "NavigationDescriptions", href, xmlReader);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        SkipElement(xmlReader);
                                    }

                                    break;
                                }
                            case "pasteDescriptions":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectMultiValueProxy(poco, "PasteDescriptions", href, xmlReader);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        SkipElement(xmlReader);
                                    }

                                    break;
                                }
                            case "pathNodeMapping":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectMultiValueProxy(poco, "PathNodeMapping", href, xmlReader);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        SkipElement(xmlReader);
                                    }

                                    break;
                                }
                            case "reconnections":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectMultiValueProxy(poco, "Reconnections", href, xmlReader);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        SkipElement(xmlReader);
                                    }

                                    break;
                                }
                            case "sourceMapping":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectMultiValueProxy(poco, "SourceMapping", href, xmlReader);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        SkipElement(xmlReader);
                                    }

                                    break;
                                }
                            case "style":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectSingleValueProxy(poco, "Style", href, xmlReader);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.Style = (Auriga.Diagram.Diagram.Description.Style.IEdgeStyleDescription)this.Facade.QueryElement(xmlReader, documentName, namespaceUri);
                                    }

                                    break;
                                }
                            case "targetMapping":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectMultiValueProxy(poco, "TargetMapping", href, xmlReader);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        SkipElement(xmlReader);
                                    }

                                    break;
                                }
                            default:
                                if (this.XmiReaderSettings.UseStrictReading)
                                {
                                    throw new NotSupportedException($"BasicMessageMappingReader: {xmlReader.LocalName} at line:position {xmlLineInfo?.LineNumber}:{xmlLineInfo?.LinePosition}");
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
                this.Logger.LogWarning("Expected an element to read BasicMessageMapping but found {NodeType} at line {Line}:{Position}", xmlReader.NodeType, xmlLineInfo?.LineNumber ?? -1, xmlLineInfo?.LinePosition ?? -1);
            }

            return poco;
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
