// ------------------------------------------------------------------------------------------------
// <copyright file="DataPkgReader.cs" company="Starion Group S.A.">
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

namespace Auriga.Xmi.Model.AutoGenXmiReaders.Information
{
    using System;
    using System.Xml;

    using Auriga.Xmi.Core.Cache;
    using Auriga.Xmi.Core.Readers;

    using Microsoft.Extensions.Logging;

    /// <summary>
    /// The generated XMI reader that instantiates and populates an <c>DataPkg</c> from its
    /// XMI representation. Contained elements are read recursively; cross-references are collected for the
    /// reference-resolution pass.
    /// </summary>
    public class DataPkgReader : XmiElementReader, IXmiElementReader<Auriga.Model.Information.IDataPkg>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DataPkgReader"/> class.
        /// </summary>
        /// <param name="cache">the element cache</param>
        /// <param name="facade">the reader facade used to read contained elements</param>
        /// <param name="settings">the reader settings (e.g. strict vs. lenient reading)</param>
        /// <param name="loggerFactory">the logger factory, or <c>null</c> to disable logging</param>
        public DataPkgReader(IXmiElementCache cache, IXmiReaderFacade facade, IXmiReaderSettings settings, ILoggerFactory loggerFactory)
            : base(cache, facade, settings, loggerFactory)
        {
        }

        /// <summary>
        /// The XML names of the attributes <c>DataPkg</c> declares. An attribute outside this
        /// set is uninterpreted and is captured verbatim so a write can re-emit it.
        /// </summary>
        private static readonly System.Collections.Generic.HashSet<string> KnownAttributes = new System.Collections.Generic.HashSet<string>(System.StringComparer.Ordinal)
        {
            "appliedPropertyValueGroups",
            "appliedPropertyValues",
            "description",
            "features",
            "name",
            "review",
            "sid",
            "status",
            "summary",
            "visibility",
            "visibleInDoc",
            "visibleInLM",
        };

        /// <summary>
        /// Reads an <c>DataPkg</c> from the element at the cursor of the supplied reader.
        /// </summary>
        /// <param name="xmlReader">the reader positioned on the element</param>
        /// <param name="documentName">the document being read, relative to the model's main file</param>
        /// <param name="namespaceUri">the namespace URI in scope for the document being read</param>
        /// <returns>the populated <see cref="Auriga.Model.Information.IDataPkg"/></returns>
        public Auriga.Model.Information.IDataPkg Read(XmlReader xmlReader, string documentName, string namespaceUri)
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

            var poco = new Auriga.Model.Information.DataPkg();

            var xmlLineInfo = xmlReader as IXmlLineInfo;

            if (xmlReader.MoveToContent() == XmlNodeType.Element)
            {
                this.Logger.LogTrace("reading DataPkg at line:position {LineNumber}:{LinePosition}", xmlLineInfo?.LineNumber, xmlLineInfo?.LinePosition);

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
                CollectMultiValueReferences(poco, "AppliedPropertyValueGroups", xmlReader.GetAttribute("appliedPropertyValueGroups"));
                CollectMultiValueReferences(poco, "AppliedPropertyValues", xmlReader.GetAttribute("appliedPropertyValues"));
                poco.Description = xmlReader.GetAttribute("description");
                CollectMultiValueReferences(poco, "Features", xmlReader.GetAttribute("features"));
                poco.Name = xmlReader.GetAttribute("name");
                poco.Review = xmlReader.GetAttribute("review");
                poco.Sid = xmlReader.GetAttribute("sid");
                CollectSingleValueReference(poco, "Status", xmlReader.GetAttribute("status"));
                poco.Summary = xmlReader.GetAttribute("summary");
                {
                    var raw = xmlReader.GetAttribute("visibility");
                    if (!string.IsNullOrEmpty(raw))
                    {
                        if (Auriga.Extensions.VisibilityKindProvider.TryParse(raw.AsSpan(), out var parsed))
                        {
                            poco.Visibility = parsed;
                        }
                        else
                        {
                            this.HandleUnknownEnumLiteral("VisibilityKind", "visibility", raw, xmlLineInfo);
                        }
                    }
                }
                {
                    var raw = xmlReader.GetAttribute("visibleInDoc");
                    if (!string.IsNullOrEmpty(raw) && bool.TryParse(raw, out var parsed))
                    {
                        poco.VisibleInDoc = parsed;
                    }
                }
                {
                    var raw = xmlReader.GetAttribute("visibleInLM");
                    if (!string.IsNullOrEmpty(raw) && bool.TryParse(raw, out var parsed))
                    {
                        poco.VisibleInLM = parsed;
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
                            case "appliedPropertyValueGroups":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        CollectMultiValueReferences(poco, "AppliedPropertyValueGroups", href);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        SkipElement(xmlReader);
                                    }

                                    break;
                                }
                            case "appliedPropertyValues":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        CollectMultiValueReferences(poco, "AppliedPropertyValues", href);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        SkipElement(xmlReader);
                                    }

                                    break;
                                }
                            case "features":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        CollectMultiValueReferences(poco, "Features", href);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        SkipElement(xmlReader);
                                    }

                                    break;
                                }
                            case "namingRules":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        CollectMultiValueReferences(poco, "NamingRules", href);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.NamingRules.Add((Auriga.Model.Capellacore.INamingRule)this.Facade.QueryElement(xmlReader, documentName, namespaceUri));
                                    }

                                    break;
                                }
                            case "ownedAssociations":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        CollectMultiValueReferences(poco, "OwnedAssociations", href);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.OwnedAssociations.Add((Auriga.Model.Information.IAssociation)this.Facade.QueryElement(xmlReader, documentName, namespaceUri));
                                    }

                                    break;
                                }
                            case "ownedClasses":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        CollectMultiValueReferences(poco, "OwnedClasses", href);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.OwnedClasses.Add((Auriga.Model.Information.IClass)this.Facade.QueryElement(xmlReader, documentName, namespaceUri));
                                    }

                                    break;
                                }
                            case "ownedCollections":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        CollectMultiValueReferences(poco, "OwnedCollections", href);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.OwnedCollections.Add((Auriga.Model.Information.ICollection)this.Facade.QueryElement(xmlReader, documentName, namespaceUri));
                                    }

                                    break;
                                }
                            case "ownedConstraints":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        CollectMultiValueReferences(poco, "OwnedConstraints", href);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.OwnedConstraints.Add((Auriga.Model.Modellingcore.IAbstractConstraint)this.Facade.QueryElement(xmlReader, documentName, namespaceUri));
                                    }

                                    break;
                                }
                            case "ownedDataPkgs":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        CollectMultiValueReferences(poco, "OwnedDataPkgs", href);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.OwnedDataPkgs.Add((Auriga.Model.Information.IDataPkg)this.Facade.QueryElement(xmlReader, documentName, namespaceUri));
                                    }

                                    break;
                                }
                            case "ownedDataTypes":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        CollectMultiValueReferences(poco, "OwnedDataTypes", href);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.OwnedDataTypes.Add((Auriga.Model.Information.Datatype.IDataType)this.Facade.QueryElement(xmlReader, documentName, namespaceUri));
                                    }

                                    break;
                                }
                            case "ownedDataValues":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        CollectMultiValueReferences(poco, "OwnedDataValues", href);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.OwnedDataValues.Add((Auriga.Model.Information.Datavalue.IDataValue)this.Facade.QueryElement(xmlReader, documentName, namespaceUri));
                                    }

                                    break;
                                }
                            case "ownedEnumerationPropertyTypes":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        CollectMultiValueReferences(poco, "OwnedEnumerationPropertyTypes", href);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.OwnedEnumerationPropertyTypes.Add((Auriga.Model.Capellacore.IEnumerationPropertyType)this.Facade.QueryElement(xmlReader, documentName, namespaceUri));
                                    }

                                    break;
                                }
                            case "ownedExceptions":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        CollectMultiValueReferences(poco, "OwnedExceptions", href);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.OwnedExceptions.Add((Auriga.Model.Information.Communication.IException)this.Facade.QueryElement(xmlReader, documentName, namespaceUri));
                                    }

                                    break;
                                }
                            case "ownedExchangeItems":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        CollectMultiValueReferences(poco, "OwnedExchangeItems", href);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.OwnedExchangeItems.Add((Auriga.Model.Information.IExchangeItem)this.Facade.QueryElement(xmlReader, documentName, namespaceUri));
                                    }

                                    break;
                                }
                            case "ownedExtensions":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        CollectMultiValueReferences(poco, "OwnedExtensions", href);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.OwnedExtensions.Add((Auriga.Model.Emde.IElementExtension)this.Facade.QueryElement(xmlReader, documentName, namespaceUri));
                                    }

                                    break;
                                }
                            case "ownedKeyParts":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        CollectMultiValueReferences(poco, "OwnedKeyParts", href);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.OwnedKeyParts.Add((Auriga.Model.Information.IKeyPart)this.Facade.QueryElement(xmlReader, documentName, namespaceUri));
                                    }

                                    break;
                                }
                            case "ownedMessageReferences":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        CollectMultiValueReferences(poco, "OwnedMessageReferences", href);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.OwnedMessageReferences.Add((Auriga.Model.Information.Communication.IMessageReference)this.Facade.QueryElement(xmlReader, documentName, namespaceUri));
                                    }

                                    break;
                                }
                            case "ownedMessages":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        CollectMultiValueReferences(poco, "OwnedMessages", href);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.OwnedMessages.Add((Auriga.Model.Information.Communication.IMessage)this.Facade.QueryElement(xmlReader, documentName, namespaceUri));
                                    }

                                    break;
                                }
                            case "ownedMigratedElements":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        CollectMultiValueReferences(poco, "OwnedMigratedElements", href);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.OwnedMigratedElements.Add((Auriga.Model.Modellingcore.IModelElement)this.Facade.QueryElement(xmlReader, documentName, namespaceUri));
                                    }

                                    break;
                                }
                            case "ownedPropertyValueGroups":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        CollectMultiValueReferences(poco, "OwnedPropertyValueGroups", href);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.OwnedPropertyValueGroups.Add((Auriga.Model.Capellacore.IPropertyValueGroup)this.Facade.QueryElement(xmlReader, documentName, namespaceUri));
                                    }

                                    break;
                                }
                            case "ownedPropertyValuePkgs":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        CollectMultiValueReferences(poco, "OwnedPropertyValuePkgs", href);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.OwnedPropertyValuePkgs.Add((Auriga.Model.Capellacore.IPropertyValuePkg)this.Facade.QueryElement(xmlReader, documentName, namespaceUri));
                                    }

                                    break;
                                }
                            case "ownedPropertyValues":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        CollectMultiValueReferences(poco, "OwnedPropertyValues", href);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.OwnedPropertyValues.Add((Auriga.Model.Capellacore.IAbstractPropertyValue)this.Facade.QueryElement(xmlReader, documentName, namespaceUri));
                                    }

                                    break;
                                }
                            case "ownedSignals":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        CollectMultiValueReferences(poco, "OwnedSignals", href);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.OwnedSignals.Add((Auriga.Model.Information.Communication.ISignal)this.Facade.QueryElement(xmlReader, documentName, namespaceUri));
                                    }

                                    break;
                                }
                            case "ownedStateEvents":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        CollectMultiValueReferences(poco, "OwnedStateEvents", href);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.OwnedStateEvents.Add((Auriga.Model.Capellacommon.IStateEvent)this.Facade.QueryElement(xmlReader, documentName, namespaceUri));
                                    }

                                    break;
                                }
                            case "ownedTraces":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        CollectMultiValueReferences(poco, "OwnedTraces", href);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.OwnedTraces.Add((Auriga.Model.Capellacore.ITrace)this.Facade.QueryElement(xmlReader, documentName, namespaceUri));
                                    }

                                    break;
                                }
                            case "ownedUnits":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        CollectMultiValueReferences(poco, "OwnedUnits", href);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.OwnedUnits.Add((Auriga.Model.Information.IUnit)this.Facade.QueryElement(xmlReader, documentName, namespaceUri));
                                    }

                                    break;
                                }
                            case "status":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        CollectSingleValueReference(poco, "Status", href);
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
                                    throw new NotSupportedException($"DataPkgReader: {xmlReader.LocalName} at line:position {xmlLineInfo?.LineNumber}:{xmlLineInfo?.LinePosition}");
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
                this.Logger.LogWarning("Expected an element to read DataPkg but found {NodeType} at line {Line}:{Position}", xmlReader.NodeType, xmlLineInfo?.LineNumber ?? -1, xmlLineInfo?.LinePosition ?? -1);
            }

            return poco;
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
