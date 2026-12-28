// ------------------------------------------------------------------------------------------------
// <copyright file="ParameterReader.cs" company="Starion Group S.A.">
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
    /// The generated XMI reader that instantiates and populates an <c>Parameter</c> from its
    /// XMI representation. Contained elements are read recursively; cross-references are collected for the
    /// reference-resolution pass.
    /// </summary>
    public class ParameterReader : XmiElementReader, IXmiElementReader<Auriga.Model.Information.IParameter>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ParameterReader"/> class.
        /// </summary>
        /// <param name="cache">the element cache</param>
        /// <param name="facade">the reader facade used to read contained elements</param>
        /// <param name="settings">the reader settings (e.g. strict vs. lenient reading)</param>
        /// <param name="loggerFactory">the logger factory, or <c>null</c> to disable logging</param>
        public ParameterReader(IXmiElementCache cache, IXmiReaderFacade facade, IXmiReaderSettings settings, ILoggerFactory loggerFactory)
            : base(cache, facade, settings, loggerFactory)
        {
        }

        /// <summary>
        /// The XML names of the attributes <c>Parameter</c> declares. An attribute outside this
        /// set is uninterpreted and is captured verbatim so a write can re-emit it.
        /// </summary>
        private static readonly System.Collections.Generic.HashSet<string> KnownAttributes = new System.Collections.Generic.HashSet<string>(System.StringComparer.Ordinal)
        {
            "abstractType",
            "appliedPropertyValueGroups",
            "appliedPropertyValues",
            "description",
            "direction",
            "effect",
            "features",
            "isException",
            "isOptional",
            "isStream",
            "kindOfRate",
            "maxInclusive",
            "minInclusive",
            "name",
            "ordered",
            "parameterSet",
            "passingMode",
            "review",
            "sid",
            "status",
            "summary",
            "unique",
            "visibleInDoc",
            "visibleInLM",
        };

        /// <summary>
        /// Reads an <c>Parameter</c> from the element at the cursor of the supplied reader.
        /// </summary>
        /// <param name="xmlReader">the reader positioned on the element</param>
        /// <param name="documentName">the document being read, relative to the model's main file</param>
        /// <param name="namespaceUri">the namespace URI in scope for the document being read</param>
        /// <returns>the populated <see cref="Auriga.Model.Information.IParameter"/></returns>
        public Auriga.Model.Information.IParameter Read(XmlReader xmlReader, string documentName, string namespaceUri)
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

            var poco = new Auriga.Model.Information.Parameter();

            var xmlLineInfo = xmlReader as IXmlLineInfo;

            if (xmlReader.MoveToContent() == XmlNodeType.Element)
            {
                this.Logger.LogTrace("reading Parameter at line:position {LineNumber}:{LinePosition}", xmlLineInfo?.LineNumber, xmlLineInfo?.LinePosition);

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
                this.CollectSingleValueReference(poco, "AbstractType", xmlReader.GetAttribute("abstractType"), xmlReader);
                this.CollectMultiValueReferences(poco, "AppliedPropertyValueGroups", xmlReader.GetAttribute("appliedPropertyValueGroups"), xmlReader);
                this.CollectMultiValueReferences(poco, "AppliedPropertyValues", xmlReader.GetAttribute("appliedPropertyValues"), xmlReader);
                poco.Description = xmlReader.GetAttribute("description");
                {
                    var raw = xmlReader.GetAttribute("direction");
                    if (!string.IsNullOrEmpty(raw))
                    {
                        if (Auriga.Extensions.ParameterDirectionProvider.TryParse(raw.AsSpan(), out var parsed))
                        {
                            poco.Direction = parsed;
                        }
                        else
                        {
                            this.HandleUnknownEnumLiteral(poco, "ParameterDirection", "direction", raw, xmlLineInfo);
                        }
                    }
                }
                {
                    var raw = xmlReader.GetAttribute("effect");
                    if (!string.IsNullOrEmpty(raw))
                    {
                        if (Auriga.Extensions.ParameterEffectKindProvider.TryParse(raw.AsSpan(), out var parsed))
                        {
                            poco.Effect = parsed;
                        }
                        else
                        {
                            this.HandleUnknownEnumLiteral(poco, "ParameterEffectKind", "effect", raw, xmlLineInfo);
                        }
                    }
                }
                this.CollectMultiValueReferences(poco, "Features", xmlReader.GetAttribute("features"), xmlReader);
                {
                    var raw = xmlReader.GetAttribute("isException");
                    if (!string.IsNullOrEmpty(raw))
                    {
                        if (bool.TryParse(raw, out var parsed))
                        {
                            poco.IsException = parsed;
                        }
                        else
                        {
                            this.HandleInvalidValue(poco, "isException", raw, "boolean", xmlLineInfo);
                        }
                    }
                }
                {
                    var raw = xmlReader.GetAttribute("isOptional");
                    if (!string.IsNullOrEmpty(raw))
                    {
                        if (bool.TryParse(raw, out var parsed))
                        {
                            poco.IsOptional = parsed;
                        }
                        else
                        {
                            this.HandleInvalidValue(poco, "isOptional", raw, "boolean", xmlLineInfo);
                        }
                    }
                }
                {
                    var raw = xmlReader.GetAttribute("isStream");
                    if (!string.IsNullOrEmpty(raw))
                    {
                        if (bool.TryParse(raw, out var parsed))
                        {
                            poco.IsStream = parsed;
                        }
                        else
                        {
                            this.HandleInvalidValue(poco, "isStream", raw, "boolean", xmlLineInfo);
                        }
                    }
                }
                {
                    var raw = xmlReader.GetAttribute("kindOfRate");
                    if (!string.IsNullOrEmpty(raw))
                    {
                        if (Auriga.Extensions.RateKindProvider.TryParse(raw.AsSpan(), out var parsed))
                        {
                            poco.KindOfRate = parsed;
                        }
                        else
                        {
                            this.HandleUnknownEnumLiteral(poco, "RateKind", "kindOfRate", raw, xmlLineInfo);
                        }
                    }
                }
                {
                    var raw = xmlReader.GetAttribute("maxInclusive");
                    if (!string.IsNullOrEmpty(raw))
                    {
                        if (bool.TryParse(raw, out var parsed))
                        {
                            poco.MaxInclusive = parsed;
                        }
                        else
                        {
                            this.HandleInvalidValue(poco, "maxInclusive", raw, "boolean", xmlLineInfo);
                        }
                    }
                }
                {
                    var raw = xmlReader.GetAttribute("minInclusive");
                    if (!string.IsNullOrEmpty(raw))
                    {
                        if (bool.TryParse(raw, out var parsed))
                        {
                            poco.MinInclusive = parsed;
                        }
                        else
                        {
                            this.HandleInvalidValue(poco, "minInclusive", raw, "boolean", xmlLineInfo);
                        }
                    }
                }
                poco.Name = xmlReader.GetAttribute("name");
                {
                    var raw = xmlReader.GetAttribute("ordered");
                    if (!string.IsNullOrEmpty(raw))
                    {
                        if (bool.TryParse(raw, out var parsed))
                        {
                            poco.Ordered = parsed;
                        }
                        else
                        {
                            this.HandleInvalidValue(poco, "ordered", raw, "boolean", xmlLineInfo);
                        }
                    }
                }
                this.CollectMultiValueReferences(poco, "ParameterSet", xmlReader.GetAttribute("parameterSet"), xmlReader);
                {
                    var raw = xmlReader.GetAttribute("passingMode");
                    if (!string.IsNullOrEmpty(raw))
                    {
                        if (Auriga.Extensions.PassingModeProvider.TryParse(raw.AsSpan(), out var parsed))
                        {
                            poco.PassingMode = parsed;
                        }
                        else
                        {
                            this.HandleUnknownEnumLiteral(poco, "PassingMode", "passingMode", raw, xmlLineInfo);
                        }
                    }
                }
                poco.Review = xmlReader.GetAttribute("review");
                poco.Sid = xmlReader.GetAttribute("sid");
                this.CollectSingleValueReference(poco, "Status", xmlReader.GetAttribute("status"), xmlReader);
                poco.Summary = xmlReader.GetAttribute("summary");
                {
                    var raw = xmlReader.GetAttribute("unique");
                    if (!string.IsNullOrEmpty(raw))
                    {
                        if (bool.TryParse(raw, out var parsed))
                        {
                            poco.Unique = parsed;
                        }
                        else
                        {
                            this.HandleInvalidValue(poco, "unique", raw, "boolean", xmlLineInfo);
                        }
                    }
                }
                {
                    var raw = xmlReader.GetAttribute("visibleInDoc");
                    if (!string.IsNullOrEmpty(raw))
                    {
                        if (bool.TryParse(raw, out var parsed))
                        {
                            poco.VisibleInDoc = parsed;
                        }
                        else
                        {
                            this.HandleInvalidValue(poco, "visibleInDoc", raw, "boolean", xmlLineInfo);
                        }
                    }
                }
                {
                    var raw = xmlReader.GetAttribute("visibleInLM");
                    if (!string.IsNullOrEmpty(raw))
                    {
                        if (bool.TryParse(raw, out var parsed))
                        {
                            poco.VisibleInLM = parsed;
                        }
                        else
                        {
                            this.HandleInvalidValue(poco, "visibleInLM", raw, "boolean", xmlLineInfo);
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
                            case "abstractType":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectSingleValueProxy(poco, "AbstractType", href, xmlReader);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        SkipElement(xmlReader);
                                    }

                                    break;
                                }
                            case "appliedPropertyValueGroups":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectMultiValueProxy(poco, "AppliedPropertyValueGroups", href, xmlReader);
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
                                        this.CollectMultiValueProxy(poco, "AppliedPropertyValues", href, xmlReader);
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
                                        this.CollectMultiValueProxy(poco, "Features", href, xmlReader);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        SkipElement(xmlReader);
                                    }

                                    break;
                                }
                            case "ownedConstraints":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectContainedProxy(poco, "OwnedConstraints", href, xmlReader, poco.OwnedConstraints);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.OwnedConstraints.Add((Auriga.Model.Modellingcore.IAbstractConstraint)this.Facade.QueryElement(xmlReader, documentName, namespaceUri));
                                    }

                                    break;
                                }
                            case "ownedDefaultValue":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectSingleValueProxy(poco, "OwnedDefaultValue", href, xmlReader);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.OwnedDefaultValue = (Auriga.Model.Information.Datavalue.IDataValue)this.Facade.QueryElement(xmlReader, documentName, namespaceUri);
                                    }

                                    break;
                                }
                            case "ownedEnumerationPropertyTypes":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectContainedProxy(poco, "OwnedEnumerationPropertyTypes", href, xmlReader, poco.OwnedEnumerationPropertyTypes);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.OwnedEnumerationPropertyTypes.Add((Auriga.Model.Capellacore.IEnumerationPropertyType)this.Facade.QueryElement(xmlReader, documentName, namespaceUri));
                                    }

                                    break;
                                }
                            case "ownedExtensions":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectContainedProxy(poco, "OwnedExtensions", href, xmlReader, poco.OwnedExtensions);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.OwnedExtensions.Add((Auriga.Model.Emde.IElementExtension)this.Facade.QueryElement(xmlReader, documentName, namespaceUri));
                                    }

                                    break;
                                }
                            case "ownedMaxCard":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectSingleValueProxy(poco, "OwnedMaxCard", href, xmlReader);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.OwnedMaxCard = (Auriga.Model.Information.Datavalue.INumericValue)this.Facade.QueryElement(xmlReader, documentName, namespaceUri);
                                    }

                                    break;
                                }
                            case "ownedMaxLength":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectSingleValueProxy(poco, "OwnedMaxLength", href, xmlReader);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.OwnedMaxLength = (Auriga.Model.Information.Datavalue.INumericValue)this.Facade.QueryElement(xmlReader, documentName, namespaceUri);
                                    }

                                    break;
                                }
                            case "ownedMaxValue":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectSingleValueProxy(poco, "OwnedMaxValue", href, xmlReader);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.OwnedMaxValue = (Auriga.Model.Information.Datavalue.IDataValue)this.Facade.QueryElement(xmlReader, documentName, namespaceUri);
                                    }

                                    break;
                                }
                            case "ownedMigratedElements":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectContainedProxy(poco, "OwnedMigratedElements", href, xmlReader, poco.OwnedMigratedElements);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.OwnedMigratedElements.Add((Auriga.Model.Modellingcore.IModelElement)this.Facade.QueryElement(xmlReader, documentName, namespaceUri));
                                    }

                                    break;
                                }
                            case "ownedMinCard":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectSingleValueProxy(poco, "OwnedMinCard", href, xmlReader);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.OwnedMinCard = (Auriga.Model.Information.Datavalue.INumericValue)this.Facade.QueryElement(xmlReader, documentName, namespaceUri);
                                    }

                                    break;
                                }
                            case "ownedMinLength":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectSingleValueProxy(poco, "OwnedMinLength", href, xmlReader);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.OwnedMinLength = (Auriga.Model.Information.Datavalue.INumericValue)this.Facade.QueryElement(xmlReader, documentName, namespaceUri);
                                    }

                                    break;
                                }
                            case "ownedMinValue":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectSingleValueProxy(poco, "OwnedMinValue", href, xmlReader);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.OwnedMinValue = (Auriga.Model.Information.Datavalue.IDataValue)this.Facade.QueryElement(xmlReader, documentName, namespaceUri);
                                    }

                                    break;
                                }
                            case "ownedNullValue":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectSingleValueProxy(poco, "OwnedNullValue", href, xmlReader);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.OwnedNullValue = (Auriga.Model.Information.Datavalue.IDataValue)this.Facade.QueryElement(xmlReader, documentName, namespaceUri);
                                    }

                                    break;
                                }
                            case "ownedPropertyValueGroups":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectContainedProxy(poco, "OwnedPropertyValueGroups", href, xmlReader, poco.OwnedPropertyValueGroups);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.OwnedPropertyValueGroups.Add((Auriga.Model.Capellacore.IPropertyValueGroup)this.Facade.QueryElement(xmlReader, documentName, namespaceUri));
                                    }

                                    break;
                                }
                            case "ownedPropertyValues":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectContainedProxy(poco, "OwnedPropertyValues", href, xmlReader, poco.OwnedPropertyValues);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.OwnedPropertyValues.Add((Auriga.Model.Capellacore.IAbstractPropertyValue)this.Facade.QueryElement(xmlReader, documentName, namespaceUri));
                                    }

                                    break;
                                }
                            case "parameterSet":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectMultiValueProxy(poco, "ParameterSet", href, xmlReader);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        SkipElement(xmlReader);
                                    }

                                    break;
                                }
                            case "probability":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectSingleValueProxy(poco, "Probability", href, xmlReader);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.Probability = (Auriga.Model.Modellingcore.IValueSpecification)this.Facade.QueryElement(xmlReader, documentName, namespaceUri);
                                    }

                                    break;
                                }
                            case "rate":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectSingleValueProxy(poco, "Rate", href, xmlReader);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.Rate = (Auriga.Model.Modellingcore.IValueSpecification)this.Facade.QueryElement(xmlReader, documentName, namespaceUri);
                                    }

                                    break;
                                }
                            case "status":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectSingleValueProxy(poco, "Status", href, xmlReader);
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
                                    throw new NotSupportedException($"ParameterReader: {xmlReader.LocalName} at line:position {xmlLineInfo?.LineNumber}:{xmlLineInfo?.LinePosition}");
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
                this.Logger.LogWarning("Expected an element to read Parameter but found {NodeType} at line {Line}:{Position}", xmlReader.NodeType, xmlLineInfo?.LineNumber ?? -1, xmlLineInfo?.LinePosition ?? -1);
            }

            return poco;
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
