// ------------------------------------------------------------------------------------------------
// <copyright file="ViewpointReader.cs" company="Starion Group S.A.">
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

namespace Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description
{
    using System;
    using System.Xml;

    using Auriga.Xmi.Core.Cache;
    using Auriga.Xmi.Core.Readers;

    using Microsoft.Extensions.Logging;

    /// <summary>
    /// The generated XMI reader that instantiates and populates an <c>Viewpoint</c> from its
    /// XMI representation. Contained elements are read recursively; cross-references are collected for the
    /// reference-resolution pass.
    /// </summary>
    public class ViewpointReader : XmiElementReader, IXmiElementReader<Auriga.Diagram.Viewpoint.Description.IViewpoint>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ViewpointReader"/> class.
        /// </summary>
        /// <param name="cache">the element cache</param>
        /// <param name="facade">the reader facade used to read contained elements</param>
        /// <param name="settings">the reader settings (e.g. strict vs. lenient reading)</param>
        /// <param name="loggerFactory">the logger factory, or <c>null</c> to disable logging</param>
        public ViewpointReader(IXmiElementCache cache, IXmiReaderFacade facade, IXmiReaderSettings settings, ILoggerFactory loggerFactory)
            : base(cache, facade, settings, loggerFactory)
        {
        }

        /// <summary>
        /// The XML names of the attributes <c>Viewpoint</c> declares. An attribute outside this
        /// set is uninterpreted and is captured verbatim so a write can re-emit it.
        /// </summary>
        private static readonly System.Collections.Generic.HashSet<string> KnownAttributes = new System.Collections.Generic.HashSet<string>(System.StringComparer.Ordinal)
        {
            "conflicts",
            "customizes",
            "documentation",
            "endUserDocumentation",
            "icon",
            "label",
            "modelFileExtension",
            "name",
            "reuses",
        };

        /// <summary>
        /// Reads an <c>Viewpoint</c> from the element at the cursor of the supplied reader.
        /// </summary>
        /// <param name="xmlReader">the reader positioned on the element</param>
        /// <param name="documentName">the document being read, relative to the model's main file</param>
        /// <param name="namespaceUri">the namespace URI in scope for the document being read</param>
        /// <returns>the populated <see cref="Auriga.Diagram.Viewpoint.Description.IViewpoint"/></returns>
        public Auriga.Diagram.Viewpoint.Description.IViewpoint Read(XmlReader xmlReader, string documentName, string namespaceUri)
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

            var poco = new Auriga.Diagram.Viewpoint.Description.Viewpoint();

            var xmlLineInfo = xmlReader as IXmlLineInfo;

            if (xmlReader.MoveToContent() == XmlNodeType.Element)
            {
                this.Logger.LogTrace("reading Viewpoint at line:position {LineNumber}:{LinePosition}", xmlLineInfo?.LineNumber, xmlLineInfo?.LinePosition);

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
                foreach (var token in (xmlReader.GetAttribute("conflicts") ?? string.Empty).Split(WhitespaceSeparator, System.StringSplitOptions.RemoveEmptyEntries))
                {
                    poco.Conflicts.Add(token);
                }
                foreach (var token in (xmlReader.GetAttribute("customizes") ?? string.Empty).Split(WhitespaceSeparator, System.StringSplitOptions.RemoveEmptyEntries))
                {
                    poco.Customizes.Add(token);
                }
                poco.Documentation = xmlReader.GetAttribute("documentation");
                poco.EndUserDocumentation = xmlReader.GetAttribute("endUserDocumentation");
                poco.Icon = xmlReader.GetAttribute("icon");
                poco.Label = xmlReader.GetAttribute("label");
                poco.ModelFileExtension = xmlReader.GetAttribute("modelFileExtension");
                poco.Name = xmlReader.GetAttribute("name");
                foreach (var token in (xmlReader.GetAttribute("reuses") ?? string.Empty).Split(WhitespaceSeparator, System.StringSplitOptions.RemoveEmptyEntries))
                {
                    poco.Reuses.Add(token);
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
                            case "conflicts":
                                {
                                    poco.Conflicts.Add(ReadElementText(xmlReader));

                                    break;
                                }
                            case "customizes":
                                {
                                    poco.Customizes.Add(ReadElementText(xmlReader));

                                    break;
                                }
                            case "ownedFeatureExtensions":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectContainedProxy(poco, "OwnedFeatureExtensions", href, xmlReader, poco.OwnedFeatureExtensions);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.OwnedFeatureExtensions.Add((Auriga.Diagram.Viewpoint.Description.IFeatureExtensionDescription)this.Facade.QueryElement(xmlReader, documentName, namespaceUri));
                                    }

                                    break;
                                }
                            case "ownedJavaExtensions":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectContainedProxy(poco, "OwnedJavaExtensions", href, xmlReader, poco.OwnedJavaExtensions);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.OwnedJavaExtensions.Add((Auriga.Diagram.Viewpoint.Description.IJavaExtension)this.Facade.QueryElement(xmlReader, documentName, namespaceUri));
                                    }

                                    break;
                                }
                            case "ownedMMExtensions":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectContainedProxy(poco, "OwnedMMExtensions", href, xmlReader, poco.OwnedMMExtensions);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.OwnedMMExtensions.Add((Auriga.Diagram.Viewpoint.Description.IMetamodelExtensionSetting)this.Facade.QueryElement(xmlReader, documentName, namespaceUri));
                                    }

                                    break;
                                }
                            case "ownedRepresentationExtensions":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectContainedProxy(poco, "OwnedRepresentationExtensions", href, xmlReader, poco.OwnedRepresentationExtensions);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.OwnedRepresentationExtensions.Add((Auriga.Diagram.Viewpoint.Description.IRepresentationExtensionDescription)this.Facade.QueryElement(xmlReader, documentName, namespaceUri));
                                    }

                                    break;
                                }
                            case "ownedRepresentations":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectContainedProxy(poco, "OwnedRepresentations", href, xmlReader, poco.OwnedRepresentations);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.OwnedRepresentations.Add((Auriga.Diagram.Viewpoint.Description.IRepresentationDescription)this.Facade.QueryElement(xmlReader, documentName, namespaceUri));
                                    }

                                    break;
                                }
                            case "ownedTemplates":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectContainedProxy(poco, "OwnedTemplates", href, xmlReader, poco.OwnedTemplates);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.OwnedTemplates.Add((Auriga.Diagram.Viewpoint.Description.IRepresentationTemplate)this.Facade.QueryElement(xmlReader, documentName, namespaceUri));
                                    }

                                    break;
                                }
                            case "reuses":
                                {
                                    poco.Reuses.Add(ReadElementText(xmlReader));

                                    break;
                                }
                            case "validationSet":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectSingleValueProxy(poco, "ValidationSet", href, xmlReader);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.ValidationSet = (Auriga.Diagram.Viewpoint.Description.Validation.IValidationSet)this.Facade.QueryElement(xmlReader, documentName, namespaceUri);
                                    }

                                    break;
                                }
                            default:
                                if (this.XmiReaderSettings.UseStrictReading)
                                {
                                    throw new NotSupportedException($"ViewpointReader: {xmlReader.LocalName} at line:position {xmlLineInfo?.LineNumber}:{xmlLineInfo?.LinePosition}");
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
                this.Logger.LogWarning("Expected an element to read Viewpoint but found {NodeType} at line {Line}:{Position}", xmlReader.NodeType, xmlLineInfo?.LineNumber ?? -1, xmlLineInfo?.LinePosition ?? -1);
            }

            return poco;
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
