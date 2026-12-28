// ------------------------------------------------------------------------------------------------
// <copyright file="SequenceDDiagramReader.cs" company="Starion Group S.A.">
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

namespace Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence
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
    /// The generated XMI reader that instantiates and populates an <c>SequenceDDiagram</c> from its
    /// XMI representation. Contained elements are read recursively; cross-references are collected for the
    /// reference-resolution pass.
    /// </summary>
    public class SequenceDDiagramReader : XmiElementReader, IXmiElementReader<Auriga.Diagram.Sequence.ISequenceDDiagram>, IXmiElementAsyncReader
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SequenceDDiagramReader"/> class.
        /// </summary>
        /// <param name="cache">the element cache</param>
        /// <param name="facade">the reader facade used to read contained elements</param>
        /// <param name="settings">the reader settings (e.g. strict vs. lenient reading)</param>
        /// <param name="loggerFactory">the logger factory, or <c>null</c> to disable logging</param>
        public SequenceDDiagramReader(IXmiElementCache cache, IXmiReaderFacade facade, IXmiReaderSettings settings, ILoggerFactory loggerFactory)
            : base(cache, facade, settings, loggerFactory)
        {
        }

        /// <summary>
        /// The XML names of the attributes <c>SequenceDDiagram</c> declares. An attribute outside this
        /// set is uninterpreted and is captured verbatim so a write can re-emit it.
        /// </summary>
        private static readonly System.Collections.Generic.HashSet<string> KnownAttributes = new System.Collections.Generic.HashSet<string>(System.StringComparer.Ordinal)
        {
            "activateBehaviors",
            "activatedFilters",
            "activatedLayers",
            "activatedRules",
            "currentConcern",
            "description",
            "headerHeight",
            "synchronized",
            "target",
            "uid",
        };

        /// <summary>
        /// Reads an <c>SequenceDDiagram</c> from the element at the cursor of the supplied reader.
        /// </summary>
        /// <param name="xmlReader">the reader positioned on the element</param>
        /// <param name="documentName">the document being read, relative to the model's main file</param>
        /// <param name="namespaceUri">the namespace URI in scope for the document being read</param>
        /// <returns>the populated <see cref="Auriga.Diagram.Sequence.ISequenceDDiagram"/></returns>
        public Auriga.Diagram.Sequence.ISequenceDDiagram Read(XmlReader xmlReader, string documentName, string namespaceUri)
        {
            CheckReadArguments(xmlReader, documentName, namespaceUri);

            var poco = new Auriga.Diagram.Sequence.SequenceDDiagram();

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
                            case "activateBehaviors":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectMultiValueProxy(poco, "ActivateBehaviors", href, xmlReader);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        SkipElement(xmlReader);
                                    }

                                    break;
                                }
                            case "activatedFilters":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectMultiValueProxy(poco, "ActivatedFilters", href, xmlReader);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        SkipElement(xmlReader);
                                    }

                                    break;
                                }
                            case "activatedLayers":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectMultiValueProxy(poco, "ActivatedLayers", href, xmlReader);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        SkipElement(xmlReader);
                                    }

                                    break;
                                }
                            case "activatedRules":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectMultiValueProxy(poco, "ActivatedRules", href, xmlReader);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        SkipElement(xmlReader);
                                    }

                                    break;
                                }
                            case "currentConcern":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectSingleValueProxy(poco, "CurrentConcern", href, xmlReader);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        SkipElement(xmlReader);
                                    }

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
                            case "eAnnotations":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectContainedProxy(poco, "EAnnotations", href, xmlReader, poco.EAnnotations);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.EAnnotations.Add((Auriga.Diagram.Viewpoint.Description.IDAnnotation)this.Facade.QueryElement(xmlReader, documentName, namespaceUri));
                                    }

                                    break;
                                }
                            case "filterVariableHistory":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectSingleValueProxy(poco, "FilterVariableHistory", href, xmlReader);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.FilterVariableHistory = (Auriga.Diagram.Diagram.IFilterVariableHistory)this.Facade.QueryElement(xmlReader, documentName, namespaceUri);
                                    }

                                    break;
                                }
                            case "ownedAnnotationEntries":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectContainedProxy(poco, "OwnedAnnotationEntries", href, xmlReader, poco.OwnedAnnotationEntries);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.OwnedAnnotationEntries.Add((Auriga.Diagram.Viewpoint.Description.IAnnotationEntry)this.Facade.QueryElement(xmlReader, documentName, namespaceUri));
                                    }

                                    break;
                                }
                            case "ownedDiagramElements":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectContainedProxy(poco, "OwnedDiagramElements", href, xmlReader, poco.OwnedDiagramElements);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.OwnedDiagramElements.Add((Auriga.Diagram.Diagram.IDDiagramElement)this.Facade.QueryElement(xmlReader, documentName, namespaceUri));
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
                            default:
                                if (this.XmiReaderSettings.UseStrictReading)
                                {
                                    throw new NotSupportedException($"SequenceDDiagramReader: {xmlReader.LocalName} at line:position {xmlLineInfo?.LineNumber}:{xmlLineInfo?.LinePosition}");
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
                this.Logger.LogWarning("Expected an element to read SequenceDDiagram but found {NodeType} at line {Line}:{Position}", xmlReader.NodeType, xmlLineInfo?.LineNumber ?? -1, xmlLineInfo?.LinePosition ?? -1);
            }

            return poco;
        }

        /// <summary>
        /// Reads an <c>SequenceDDiagram</c> from the element at the cursor of the supplied reader,
        /// asynchronously.
        /// </summary>
        /// <param name="xmlReader">the reader positioned on the element, created with <see cref="XmlReaderSettings.Async"/></param>
        /// <param name="documentName">the document being read, relative to the model's main file</param>
        /// <param name="namespaceUri">the namespace URI in scope for the document being read</param>
        /// <param name="cancellationToken">the token that cancels the read</param>
        /// <returns>a task that completes with the populated <see cref="Auriga.Diagram.Sequence.ISequenceDDiagram"/></returns>
        public async Task<IAurigaElement> ReadAsync(XmlReader xmlReader, string documentName, string namespaceUri, CancellationToken cancellationToken = default)
        {
            CheckReadArguments(xmlReader, documentName, namespaceUri);

            var poco = new Auriga.Diagram.Sequence.SequenceDDiagram();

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
                            case "activateBehaviors":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectMultiValueProxy(poco, "ActivateBehaviors", href, xmlReader);
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }
                                    else
                                    {
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }

                                    break;
                                }
                            case "activatedFilters":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectMultiValueProxy(poco, "ActivatedFilters", href, xmlReader);
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }
                                    else
                                    {
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }

                                    break;
                                }
                            case "activatedLayers":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectMultiValueProxy(poco, "ActivatedLayers", href, xmlReader);
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }
                                    else
                                    {
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }

                                    break;
                                }
                            case "activatedRules":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectMultiValueProxy(poco, "ActivatedRules", href, xmlReader);
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }
                                    else
                                    {
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }

                                    break;
                                }
                            case "currentConcern":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectSingleValueProxy(poco, "CurrentConcern", href, xmlReader);
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }
                                    else
                                    {
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }

                                    break;
                                }
                            case "description":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectSingleValueProxy(poco, "Description", href, xmlReader);
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }
                                    else
                                    {
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }

                                    break;
                                }
                            case "eAnnotations":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectContainedProxy(poco, "EAnnotations", href, xmlReader, poco.EAnnotations);
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }
                                    else
                                    {
                                        poco.EAnnotations.Add((Auriga.Diagram.Viewpoint.Description.IDAnnotation)await this.Facade.QueryElementAsync(xmlReader, documentName, namespaceUri, cancellationToken: cancellationToken).ConfigureAwait(false));
                                    }

                                    break;
                                }
                            case "filterVariableHistory":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectSingleValueProxy(poco, "FilterVariableHistory", href, xmlReader);
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }
                                    else
                                    {
                                        poco.FilterVariableHistory = (Auriga.Diagram.Diagram.IFilterVariableHistory)await this.Facade.QueryElementAsync(xmlReader, documentName, namespaceUri, cancellationToken: cancellationToken).ConfigureAwait(false);
                                    }

                                    break;
                                }
                            case "ownedAnnotationEntries":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectContainedProxy(poco, "OwnedAnnotationEntries", href, xmlReader, poco.OwnedAnnotationEntries);
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }
                                    else
                                    {
                                        poco.OwnedAnnotationEntries.Add((Auriga.Diagram.Viewpoint.Description.IAnnotationEntry)await this.Facade.QueryElementAsync(xmlReader, documentName, namespaceUri, cancellationToken: cancellationToken).ConfigureAwait(false));
                                    }

                                    break;
                                }
                            case "ownedDiagramElements":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectContainedProxy(poco, "OwnedDiagramElements", href, xmlReader, poco.OwnedDiagramElements);
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }
                                    else
                                    {
                                        poco.OwnedDiagramElements.Add((Auriga.Diagram.Diagram.IDDiagramElement)await this.Facade.QueryElementAsync(xmlReader, documentName, namespaceUri, cancellationToken: cancellationToken).ConfigureAwait(false));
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
                            default:
                                if (this.XmiReaderSettings.UseStrictReading)
                                {
                                    throw new NotSupportedException($"SequenceDDiagramReader: {xmlReader.LocalName} at line:position {xmlLineInfo?.LineNumber}:{xmlLineInfo?.LinePosition}");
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
                this.Logger.LogWarning("Expected an element to read SequenceDDiagram but found {NodeType} at line {Line}:{Position}", xmlReader.NodeType, xmlLineInfo?.LineNumber ?? -1, xmlLineInfo?.LinePosition ?? -1);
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
        private string ReadStartTag(Auriga.Diagram.Sequence.SequenceDDiagram poco, XmlReader xmlReader, string documentName, string namespaceUri, IXmlLineInfo xmlLineInfo)
        {
            this.Logger.LogTrace("reading SequenceDDiagram at line:position {LineNumber}:{LinePosition}", xmlLineInfo?.LineNumber, xmlLineInfo?.LinePosition);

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
            this.CollectMultiValueReferences(poco, "ActivateBehaviors", xmlReader.GetAttribute("activateBehaviors"), xmlReader);
            this.CollectMultiValueReferences(poco, "ActivatedFilters", xmlReader.GetAttribute("activatedFilters"), xmlReader);
            this.CollectMultiValueReferences(poco, "ActivatedLayers", xmlReader.GetAttribute("activatedLayers"), xmlReader);
            this.CollectMultiValueReferences(poco, "ActivatedRules", xmlReader.GetAttribute("activatedRules"), xmlReader);
            this.CollectSingleValueReference(poco, "CurrentConcern", xmlReader.GetAttribute("currentConcern"), xmlReader);
            this.CollectSingleValueReference(poco, "Description", xmlReader.GetAttribute("description"), xmlReader);
            {
                var raw = xmlReader.GetAttribute("headerHeight");
                if (!string.IsNullOrEmpty(raw))
                {
                    if (int.TryParse(raw, System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out var parsed))
                    {
                        poco.HeaderHeight = parsed;
                    }
                    else
                    {
                        this.HandleInvalidValue(poco, "headerHeight", raw, "32-bit integer", xmlLineInfo);
                    }
                }
            }
            {
                var raw = xmlReader.GetAttribute("synchronized");
                if (!string.IsNullOrEmpty(raw))
                {
                    if (bool.TryParse(raw, out var parsed))
                    {
                        poco.Synchronized = parsed;
                    }
                    else
                    {
                        this.HandleInvalidValue(poco, "synchronized", raw, "boolean", xmlLineInfo);
                    }
                }
            }
            this.CollectSingleValueReference(poco, "Target", xmlReader.GetAttribute("target"), xmlReader);
            poco.Uid = xmlReader.GetAttribute("uid");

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
