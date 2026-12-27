// ------------------------------------------------------------------------------------------------
// <copyright file="ContainerMappingImportReader.cs" company="Starion Group S.A.">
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

namespace Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description
{
    using System;
    using System.Xml;

    using Auriga.Xmi.Core.Cache;
    using Auriga.Xmi.Core.Readers;

    using Microsoft.Extensions.Logging;

    /// <summary>
    /// The generated XMI reader that instantiates and populates an <c>ContainerMappingImport</c> from its
    /// XMI representation. Contained elements are read recursively; cross-references are collected for the
    /// reference-resolution pass.
    /// </summary>
    public class ContainerMappingImportReader : XmiElementReader, IXmiElementReader<Auriga.Diagram.Diagram.Description.IContainerMappingImport>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ContainerMappingImportReader"/> class.
        /// </summary>
        /// <param name="cache">the element cache</param>
        /// <param name="facade">the reader facade used to read contained elements</param>
        /// <param name="settings">the reader settings (e.g. strict vs. lenient reading)</param>
        /// <param name="loggerFactory">the logger factory, or <c>null</c> to disable logging</param>
        public ContainerMappingImportReader(IXmiElementCache cache, IXmiReaderFacade facade, IXmiReaderSettings settings, ILoggerFactory loggerFactory)
            : base(cache, facade, settings, loggerFactory)
        {
        }

        /// <summary>
        /// The XML names of the attributes <c>ContainerMappingImport</c> declares. An attribute outside this
        /// set is uninterpreted and is captured verbatim so a write can re-emit it.
        /// </summary>
        private static readonly System.Collections.Generic.HashSet<string> KnownAttributes = new System.Collections.Generic.HashSet<string>(System.StringComparer.Ordinal)
        {
            "childrenPresentation",
            "createElements",
            "deletionDescription",
            "detailDescriptions",
            "documentation",
            "domainClass",
            "doubleClickDescription",
            "dropDescriptions",
            "hideSubMappings",
            "importedMapping",
            "inheritsAncestorFilters",
            "label",
            "labelDirectEdit",
            "name",
            "navigationDescriptions",
            "pasteDescriptions",
            "preconditionExpression",
            "reusedBorderedNodeMappings",
            "reusedContainerMappings",
            "reusedNodeMappings",
            "semanticCandidatesExpression",
            "semanticElements",
            "synchronizationLock",
        };

        /// <summary>
        /// Reads an <c>ContainerMappingImport</c> from the element at the cursor of the supplied reader.
        /// </summary>
        /// <param name="xmlReader">the reader positioned on the element</param>
        /// <param name="documentName">the document being read, relative to the model's main file</param>
        /// <param name="namespaceUri">the namespace URI in scope for the document being read</param>
        /// <returns>the populated <see cref="Auriga.Diagram.Diagram.Description.IContainerMappingImport"/></returns>
        public Auriga.Diagram.Diagram.Description.IContainerMappingImport Read(XmlReader xmlReader, string documentName, string namespaceUri)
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

            var poco = new Auriga.Diagram.Diagram.Description.ContainerMappingImport();

            var xmlLineInfo = xmlReader as IXmlLineInfo;

            if (xmlReader.MoveToContent() == XmlNodeType.Element)
            {
                this.Logger.LogTrace("reading ContainerMappingImport at line:position {LineNumber}:{LinePosition}", xmlLineInfo?.LineNumber, xmlLineInfo?.LinePosition);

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
                    var raw = xmlReader.GetAttribute("childrenPresentation");
                    if (!string.IsNullOrEmpty(raw))
                    {
                        if (Auriga.Extensions.ContainerLayoutProvider.TryParse(raw.AsSpan(), out var parsed))
                        {
                            poco.ChildrenPresentation = parsed;
                        }
                        else
                        {
                            this.HandleUnknownEnumLiteral("ContainerLayout", "childrenPresentation", raw, xmlLineInfo);
                        }
                    }
                }
                {
                    var raw = xmlReader.GetAttribute("createElements");
                    if (!string.IsNullOrEmpty(raw) && bool.TryParse(raw, out var parsed))
                    {
                        poco.CreateElements = parsed;
                    }
                }
                CollectSingleValueReference(poco, "DeletionDescription", xmlReader.GetAttribute("deletionDescription"));
                CollectMultiValueReferences(poco, "DetailDescriptions", xmlReader.GetAttribute("detailDescriptions"));
                poco.Documentation = xmlReader.GetAttribute("documentation");
                poco.DomainClass = xmlReader.GetAttribute("domainClass");
                CollectSingleValueReference(poco, "DoubleClickDescription", xmlReader.GetAttribute("doubleClickDescription"));
                CollectMultiValueReferences(poco, "DropDescriptions", xmlReader.GetAttribute("dropDescriptions"));
                {
                    var raw = xmlReader.GetAttribute("hideSubMappings");
                    if (!string.IsNullOrEmpty(raw) && bool.TryParse(raw, out var parsed))
                    {
                        poco.HideSubMappings = parsed;
                    }
                }
                CollectSingleValueReference(poco, "ImportedMapping", xmlReader.GetAttribute("importedMapping"));
                {
                    var raw = xmlReader.GetAttribute("inheritsAncestorFilters");
                    if (!string.IsNullOrEmpty(raw) && bool.TryParse(raw, out var parsed))
                    {
                        poco.InheritsAncestorFilters = parsed;
                    }
                }
                poco.Label = xmlReader.GetAttribute("label");
                CollectSingleValueReference(poco, "LabelDirectEdit", xmlReader.GetAttribute("labelDirectEdit"));
                poco.Name = xmlReader.GetAttribute("name");
                CollectMultiValueReferences(poco, "NavigationDescriptions", xmlReader.GetAttribute("navigationDescriptions"));
                CollectMultiValueReferences(poco, "PasteDescriptions", xmlReader.GetAttribute("pasteDescriptions"));
                poco.PreconditionExpression = xmlReader.GetAttribute("preconditionExpression");
                CollectMultiValueReferences(poco, "ReusedBorderedNodeMappings", xmlReader.GetAttribute("reusedBorderedNodeMappings"));
                CollectMultiValueReferences(poco, "ReusedContainerMappings", xmlReader.GetAttribute("reusedContainerMappings"));
                CollectMultiValueReferences(poco, "ReusedNodeMappings", xmlReader.GetAttribute("reusedNodeMappings"));
                poco.SemanticCandidatesExpression = xmlReader.GetAttribute("semanticCandidatesExpression");
                poco.SemanticElements = xmlReader.GetAttribute("semanticElements");
                {
                    var raw = xmlReader.GetAttribute("synchronizationLock");
                    if (!string.IsNullOrEmpty(raw) && bool.TryParse(raw, out var parsed))
                    {
                        poco.SynchronizationLock = parsed;
                    }
                }

                // Any attribute the metamodel does not declare is retained verbatim so a write can
                // re-emit it, rather than being silently dropped.
                CaptureUninterpretedAttributes(poco, xmlReader, KnownAttributes);

                this.Cache.TryAdd(poco);

                if (!xmlReader.IsEmptyElement)
                {
                    var depth = xmlReader.Depth;
                    var isOnNextNode = false;

                    while (MoveToNextChildElement(xmlReader, depth, ref isOnNextNode))
                    {
                        switch (xmlReader.LocalName)
                        {
                            case "borderedNodeMappings":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        CollectMultiValueReferences(poco, "BorderedNodeMappings", href);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.BorderedNodeMappings.Add((Auriga.Diagram.Diagram.Description.INodeMapping)this.Facade.QueryElement(xmlReader, documentName, namespaceUri));
                                    }

                                    break;
                                }
                            case "conditionnalStyles":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        CollectMultiValueReferences(poco, "ConditionnalStyles", href);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.ConditionnalStyles.Add((Auriga.Diagram.Diagram.Description.IConditionalContainerStyleDescription)this.Facade.QueryElement(xmlReader, documentName, namespaceUri));
                                    }

                                    break;
                                }
                            case "deletionDescription":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        CollectSingleValueReference(poco, "DeletionDescription", href);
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
                                        CollectMultiValueReferences(poco, "DetailDescriptions", href);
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
                                        CollectSingleValueReference(poco, "DoubleClickDescription", href);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        SkipElement(xmlReader);
                                    }

                                    break;
                                }
                            case "dropDescriptions":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        CollectMultiValueReferences(poco, "DropDescriptions", href);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        SkipElement(xmlReader);
                                    }

                                    break;
                                }
                            case "importedMapping":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        CollectSingleValueReference(poco, "ImportedMapping", href);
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
                                        CollectSingleValueReference(poco, "LabelDirectEdit", href);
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
                                        CollectMultiValueReferences(poco, "NavigationDescriptions", href);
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
                                        CollectMultiValueReferences(poco, "PasteDescriptions", href);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        SkipElement(xmlReader);
                                    }

                                    break;
                                }
                            case "reusedBorderedNodeMappings":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        CollectMultiValueReferences(poco, "ReusedBorderedNodeMappings", href);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        SkipElement(xmlReader);
                                    }

                                    break;
                                }
                            case "reusedContainerMappings":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        CollectMultiValueReferences(poco, "ReusedContainerMappings", href);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        SkipElement(xmlReader);
                                    }

                                    break;
                                }
                            case "reusedNodeMappings":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        CollectMultiValueReferences(poco, "ReusedNodeMappings", href);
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
                                        CollectSingleValueReference(poco, "Style", href);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.Style = (Auriga.Diagram.Diagram.Description.Style.IContainerStyleDescription)this.Facade.QueryElement(xmlReader, documentName, namespaceUri);
                                    }

                                    break;
                                }
                            case "subContainerMappings":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        CollectMultiValueReferences(poco, "SubContainerMappings", href);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.SubContainerMappings.Add((Auriga.Diagram.Diagram.Description.IContainerMapping)this.Facade.QueryElement(xmlReader, documentName, namespaceUri));
                                    }

                                    break;
                                }
                            case "subNodeMappings":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        CollectMultiValueReferences(poco, "SubNodeMappings", href);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.SubNodeMappings.Add((Auriga.Diagram.Diagram.Description.INodeMapping)this.Facade.QueryElement(xmlReader, documentName, namespaceUri));
                                    }

                                    break;
                                }
                            default:
                                if (this.XmiReaderSettings.UseStrictReading)
                                {
                                    throw new NotSupportedException($"ContainerMappingImportReader: {xmlReader.LocalName} at line:position {xmlLineInfo?.LineNumber}:{xmlLineInfo?.LinePosition}");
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
                this.Logger.LogWarning("Expected an element to read ContainerMappingImport but found {NodeType} at line {Line}:{Position}", xmlReader.NodeType, xmlLineInfo?.LineNumber ?? -1, xmlLineInfo?.LinePosition ?? -1);
            }

            return poco;
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
