// ------------------------------------------------------------------------------------------------
// <copyright file="CrossTableDescriptionReader.cs" company="Starion Group S.A.">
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

namespace Auriga.Xmi.Diagram.AutoGenXmiReaders.Table.Description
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
    /// The generated XMI reader that instantiates and populates an <c>CrossTableDescription</c> from its
    /// XMI representation. Contained elements are read recursively; cross-references are collected for the
    /// reference-resolution pass.
    /// </summary>
    public class CrossTableDescriptionReader : XmiElementReader, IXmiElementReader<Auriga.Diagram.Table.Description.ICrossTableDescription>, IXmiElementAsyncReader
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CrossTableDescriptionReader"/> class.
        /// </summary>
        /// <param name="cache">the element cache</param>
        /// <param name="facade">the reader facade used to read contained elements</param>
        /// <param name="settings">the reader settings (e.g. strict vs. lenient reading)</param>
        /// <param name="loggerFactory">the logger factory, or <c>null</c> to disable logging</param>
        public CrossTableDescriptionReader(IXmiElementCache cache, IXmiReaderFacade facade, IXmiReaderSettings settings, ILoggerFactory loggerFactory)
            : base(cache, facade, settings, loggerFactory)
        {
        }

        /// <summary>
        /// The XML names of the attributes <c>CrossTableDescription</c> declares. An attribute outside this
        /// set is uninterpreted and is captured verbatim so a write can re-emit it.
        /// </summary>
        private static readonly System.Collections.Generic.HashSet<string> KnownAttributes = new System.Collections.Generic.HashSet<string>(System.StringComparer.Ordinal)
        {
            "documentation",
            "domainClass",
            "endUserDocumentation",
            "initialHeaderColumnWidth",
            "initialisation",
            "label",
            "metamodel",
            "name",
            "preconditionExpression",
            "reusedCreateLine",
            "reusedLineMappings",
            "reusedRepresentationCreationDescriptions",
            "reusedRepresentationNavigationDescriptions",
            "showOnStartup",
            "titleExpression",
        };

        /// <summary>
        /// Reads an <c>CrossTableDescription</c> from the element at the cursor of the supplied reader.
        /// </summary>
        /// <param name="xmlReader">the reader positioned on the element</param>
        /// <param name="documentName">the document being read, relative to the model's main file</param>
        /// <param name="namespaceUri">the namespace URI in scope for the document being read</param>
        /// <returns>the populated <see cref="Auriga.Diagram.Table.Description.ICrossTableDescription"/></returns>
        public Auriga.Diagram.Table.Description.ICrossTableDescription Read(XmlReader xmlReader, string documentName, string namespaceUri)
        {
            CheckReadArguments(xmlReader, documentName, namespaceUri);

            var poco = new Auriga.Diagram.Table.Description.CrossTableDescription();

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
                            case "createColumn":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectContainedProxy(poco, "CreateColumn", href, xmlReader, poco.CreateColumn);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.CreateColumn.Add((Auriga.Diagram.Table.Description.ICreateCrossColumnTool)this.Facade.QueryElement(xmlReader, documentName, namespaceUri));
                                    }

                                    break;
                                }
                            case "importedElements":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectContainedProxy(poco, "ImportedElements", href, xmlReader, poco.ImportedElements);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.ImportedElements.Add((Auriga.Core.IAurigaElement)this.Facade.QueryElement(xmlReader, documentName, namespaceUri));
                                    }

                                    break;
                                }
                            case "intersection":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectContainedProxy(poco, "Intersection", href, xmlReader, poco.Intersection);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.Intersection.Add((Auriga.Diagram.Table.Description.IIntersectionMapping)this.Facade.QueryElement(xmlReader, documentName, namespaceUri));
                                    }

                                    break;
                                }
                            case "metamodel":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectMultiValueProxy(poco, "Metamodel", href, xmlReader);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        SkipElement(xmlReader);
                                    }

                                    break;
                                }
                            case "ownedColumnMappings":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectContainedProxy(poco, "OwnedColumnMappings", href, xmlReader, poco.OwnedColumnMappings);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.OwnedColumnMappings.Add((Auriga.Diagram.Table.Description.IElementColumnMapping)this.Facade.QueryElement(xmlReader, documentName, namespaceUri));
                                    }

                                    break;
                                }
                            case "ownedCreateLine":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectContainedProxy(poco, "OwnedCreateLine", href, xmlReader, poco.OwnedCreateLine);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.OwnedCreateLine.Add((Auriga.Diagram.Table.Description.ICreateLineTool)this.Facade.QueryElement(xmlReader, documentName, namespaceUri));
                                    }

                                    break;
                                }
                            case "ownedLineMappings":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectContainedProxy(poco, "OwnedLineMappings", href, xmlReader, poco.OwnedLineMappings);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.OwnedLineMappings.Add((Auriga.Diagram.Table.Description.ILineMapping)this.Facade.QueryElement(xmlReader, documentName, namespaceUri));
                                    }

                                    break;
                                }
                            case "ownedRepresentationCreationDescriptions":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectContainedProxy(poco, "OwnedRepresentationCreationDescriptions", href, xmlReader, poco.OwnedRepresentationCreationDescriptions);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.OwnedRepresentationCreationDescriptions.Add((Auriga.Diagram.Viewpoint.Description.Tool.IRepresentationCreationDescription)this.Facade.QueryElement(xmlReader, documentName, namespaceUri));
                                    }

                                    break;
                                }
                            case "ownedRepresentationNavigationDescriptions":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectContainedProxy(poco, "OwnedRepresentationNavigationDescriptions", href, xmlReader, poco.OwnedRepresentationNavigationDescriptions);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.OwnedRepresentationNavigationDescriptions.Add((Auriga.Diagram.Viewpoint.Description.Tool.IRepresentationNavigationDescription)this.Facade.QueryElement(xmlReader, documentName, namespaceUri));
                                    }

                                    break;
                                }
                            case "reusedCreateLine":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectMultiValueProxy(poco, "ReusedCreateLine", href, xmlReader);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        SkipElement(xmlReader);
                                    }

                                    break;
                                }
                            case "reusedLineMappings":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectMultiValueProxy(poco, "ReusedLineMappings", href, xmlReader);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        SkipElement(xmlReader);
                                    }

                                    break;
                                }
                            case "reusedRepresentationCreationDescriptions":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectMultiValueProxy(poco, "ReusedRepresentationCreationDescriptions", href, xmlReader);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        SkipElement(xmlReader);
                                    }

                                    break;
                                }
                            case "reusedRepresentationNavigationDescriptions":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectMultiValueProxy(poco, "ReusedRepresentationNavigationDescriptions", href, xmlReader);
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
                                    throw new NotSupportedException($"CrossTableDescriptionReader: {xmlReader.LocalName} at line:position {xmlLineInfo?.LineNumber}:{xmlLineInfo?.LinePosition}");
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
                this.Logger.LogWarning("Expected an element to read CrossTableDescription but found {NodeType} at line {Line}:{Position}", xmlReader.NodeType, xmlLineInfo?.LineNumber ?? -1, xmlLineInfo?.LinePosition ?? -1);
            }

            return poco;
        }

        /// <summary>
        /// Reads an <c>CrossTableDescription</c> from the element at the cursor of the supplied reader,
        /// asynchronously.
        /// </summary>
        /// <param name="xmlReader">the reader positioned on the element, created with <see cref="XmlReaderSettings.Async"/></param>
        /// <param name="documentName">the document being read, relative to the model's main file</param>
        /// <param name="namespaceUri">the namespace URI in scope for the document being read</param>
        /// <param name="cancellationToken">the token that cancels the read</param>
        /// <returns>a task that completes with the populated <see cref="Auriga.Diagram.Table.Description.ICrossTableDescription"/></returns>
        public async Task<IAurigaElement> ReadAsync(XmlReader xmlReader, string documentName, string namespaceUri, CancellationToken cancellationToken = default)
        {
            CheckReadArguments(xmlReader, documentName, namespaceUri);

            var poco = new Auriga.Diagram.Table.Description.CrossTableDescription();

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
                            case "createColumn":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectContainedProxy(poco, "CreateColumn", href, xmlReader, poco.CreateColumn);
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }
                                    else
                                    {
                                        poco.CreateColumn.Add((Auriga.Diagram.Table.Description.ICreateCrossColumnTool)await this.Facade.QueryElementAsync(xmlReader, documentName, namespaceUri, cancellationToken: cancellationToken).ConfigureAwait(false));
                                    }

                                    break;
                                }
                            case "importedElements":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectContainedProxy(poco, "ImportedElements", href, xmlReader, poco.ImportedElements);
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }
                                    else
                                    {
                                        poco.ImportedElements.Add((Auriga.Core.IAurigaElement)await this.Facade.QueryElementAsync(xmlReader, documentName, namespaceUri, cancellationToken: cancellationToken).ConfigureAwait(false));
                                    }

                                    break;
                                }
                            case "intersection":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectContainedProxy(poco, "Intersection", href, xmlReader, poco.Intersection);
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }
                                    else
                                    {
                                        poco.Intersection.Add((Auriga.Diagram.Table.Description.IIntersectionMapping)await this.Facade.QueryElementAsync(xmlReader, documentName, namespaceUri, cancellationToken: cancellationToken).ConfigureAwait(false));
                                    }

                                    break;
                                }
                            case "metamodel":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectMultiValueProxy(poco, "Metamodel", href, xmlReader);
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }
                                    else
                                    {
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }

                                    break;
                                }
                            case "ownedColumnMappings":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectContainedProxy(poco, "OwnedColumnMappings", href, xmlReader, poco.OwnedColumnMappings);
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }
                                    else
                                    {
                                        poco.OwnedColumnMappings.Add((Auriga.Diagram.Table.Description.IElementColumnMapping)await this.Facade.QueryElementAsync(xmlReader, documentName, namespaceUri, cancellationToken: cancellationToken).ConfigureAwait(false));
                                    }

                                    break;
                                }
                            case "ownedCreateLine":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectContainedProxy(poco, "OwnedCreateLine", href, xmlReader, poco.OwnedCreateLine);
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }
                                    else
                                    {
                                        poco.OwnedCreateLine.Add((Auriga.Diagram.Table.Description.ICreateLineTool)await this.Facade.QueryElementAsync(xmlReader, documentName, namespaceUri, cancellationToken: cancellationToken).ConfigureAwait(false));
                                    }

                                    break;
                                }
                            case "ownedLineMappings":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectContainedProxy(poco, "OwnedLineMappings", href, xmlReader, poco.OwnedLineMappings);
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }
                                    else
                                    {
                                        poco.OwnedLineMappings.Add((Auriga.Diagram.Table.Description.ILineMapping)await this.Facade.QueryElementAsync(xmlReader, documentName, namespaceUri, cancellationToken: cancellationToken).ConfigureAwait(false));
                                    }

                                    break;
                                }
                            case "ownedRepresentationCreationDescriptions":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectContainedProxy(poco, "OwnedRepresentationCreationDescriptions", href, xmlReader, poco.OwnedRepresentationCreationDescriptions);
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }
                                    else
                                    {
                                        poco.OwnedRepresentationCreationDescriptions.Add((Auriga.Diagram.Viewpoint.Description.Tool.IRepresentationCreationDescription)await this.Facade.QueryElementAsync(xmlReader, documentName, namespaceUri, cancellationToken: cancellationToken).ConfigureAwait(false));
                                    }

                                    break;
                                }
                            case "ownedRepresentationNavigationDescriptions":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectContainedProxy(poco, "OwnedRepresentationNavigationDescriptions", href, xmlReader, poco.OwnedRepresentationNavigationDescriptions);
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }
                                    else
                                    {
                                        poco.OwnedRepresentationNavigationDescriptions.Add((Auriga.Diagram.Viewpoint.Description.Tool.IRepresentationNavigationDescription)await this.Facade.QueryElementAsync(xmlReader, documentName, namespaceUri, cancellationToken: cancellationToken).ConfigureAwait(false));
                                    }

                                    break;
                                }
                            case "reusedCreateLine":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectMultiValueProxy(poco, "ReusedCreateLine", href, xmlReader);
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }
                                    else
                                    {
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }

                                    break;
                                }
                            case "reusedLineMappings":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectMultiValueProxy(poco, "ReusedLineMappings", href, xmlReader);
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }
                                    else
                                    {
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }

                                    break;
                                }
                            case "reusedRepresentationCreationDescriptions":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectMultiValueProxy(poco, "ReusedRepresentationCreationDescriptions", href, xmlReader);
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }
                                    else
                                    {
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }

                                    break;
                                }
                            case "reusedRepresentationNavigationDescriptions":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectMultiValueProxy(poco, "ReusedRepresentationNavigationDescriptions", href, xmlReader);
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
                                    throw new NotSupportedException($"CrossTableDescriptionReader: {xmlReader.LocalName} at line:position {xmlLineInfo?.LineNumber}:{xmlLineInfo?.LinePosition}");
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
                this.Logger.LogWarning("Expected an element to read CrossTableDescription but found {NodeType} at line {Line}:{Position}", xmlReader.NodeType, xmlLineInfo?.LineNumber ?? -1, xmlLineInfo?.LinePosition ?? -1);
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
        private string ReadStartTag(Auriga.Diagram.Table.Description.CrossTableDescription poco, XmlReader xmlReader, string documentName, string namespaceUri, IXmlLineInfo xmlLineInfo)
        {
            this.Logger.LogTrace("reading CrossTableDescription at line:position {LineNumber}:{LinePosition}", xmlLineInfo?.LineNumber, xmlLineInfo?.LinePosition);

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
            poco.DomainClass = xmlReader.GetAttribute("domainClass");
            poco.EndUserDocumentation = xmlReader.GetAttribute("endUserDocumentation");
            {
                var raw = xmlReader.GetAttribute("initialHeaderColumnWidth");
                if (!string.IsNullOrEmpty(raw))
                {
                    if (int.TryParse(raw, System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out var parsed))
                    {
                        poco.InitialHeaderColumnWidth = parsed;
                    }
                    else
                    {
                        this.HandleInvalidValue(poco, "initialHeaderColumnWidth", raw, "32-bit integer", xmlLineInfo);
                    }
                }
            }
            {
                var raw = xmlReader.GetAttribute("initialisation");
                if (!string.IsNullOrEmpty(raw))
                {
                    if (bool.TryParse(raw, out var parsed))
                    {
                        poco.Initialisation = parsed;
                    }
                    else
                    {
                        this.HandleInvalidValue(poco, "initialisation", raw, "boolean", xmlLineInfo);
                    }
                }
            }
            poco.Label = xmlReader.GetAttribute("label");
            this.CollectMultiValueReferences(poco, "Metamodel", xmlReader.GetAttribute("metamodel"), xmlReader);
            poco.Name = xmlReader.GetAttribute("name");
            poco.PreconditionExpression = xmlReader.GetAttribute("preconditionExpression");
            this.CollectMultiValueReferences(poco, "ReusedCreateLine", xmlReader.GetAttribute("reusedCreateLine"), xmlReader);
            this.CollectMultiValueReferences(poco, "ReusedLineMappings", xmlReader.GetAttribute("reusedLineMappings"), xmlReader);
            this.CollectMultiValueReferences(poco, "ReusedRepresentationCreationDescriptions", xmlReader.GetAttribute("reusedRepresentationCreationDescriptions"), xmlReader);
            this.CollectMultiValueReferences(poco, "ReusedRepresentationNavigationDescriptions", xmlReader.GetAttribute("reusedRepresentationNavigationDescriptions"), xmlReader);
            {
                var raw = xmlReader.GetAttribute("showOnStartup");
                if (!string.IsNullOrEmpty(raw))
                {
                    if (bool.TryParse(raw, out var parsed))
                    {
                        poco.ShowOnStartup = parsed;
                    }
                    else
                    {
                        this.HandleInvalidValue(poco, "showOnStartup", raw, "boolean", xmlLineInfo);
                    }
                }
            }
            poco.TitleExpression = xmlReader.GetAttribute("titleExpression");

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
