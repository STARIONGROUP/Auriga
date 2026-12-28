// ------------------------------------------------------------------------------------------------
// <copyright file="EnumerationReader.cs" company="Starion Group S.A.">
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

namespace Auriga.Xmi.Model.AutoGenXmiReaders.Information.Datatype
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
    /// The generated XMI reader that instantiates and populates an <c>Enumeration</c> from its
    /// XMI representation. Contained elements are read recursively; cross-references are collected for the
    /// reference-resolution pass.
    /// </summary>
    public class EnumerationReader : XmiElementReader, IXmiElementReader<Auriga.Model.Information.Datatype.IEnumeration>, IXmiElementAsyncReader
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="EnumerationReader"/> class.
        /// </summary>
        /// <param name="cache">the element cache</param>
        /// <param name="facade">the reader facade used to read contained elements</param>
        /// <param name="settings">the reader settings (e.g. strict vs. lenient reading)</param>
        /// <param name="loggerFactory">the logger factory, or <c>null</c> to disable logging</param>
        public EnumerationReader(IXmiElementCache cache, IXmiReaderFacade facade, IXmiReaderSettings settings, ILoggerFactory loggerFactory)
            : base(cache, facade, settings, loggerFactory)
        {
        }

        /// <summary>
        /// The XML names of the attributes <c>Enumeration</c> declares. An attribute outside this
        /// set is uninterpreted and is captured verbatim so a write can re-emit it.
        /// </summary>
        private static readonly System.Collections.Generic.HashSet<string> KnownAttributes = new System.Collections.Generic.HashSet<string>(System.StringComparer.Ordinal)
        {
            "abstract",
            "appliedPropertyValueGroups",
            "appliedPropertyValues",
            "description",
            "discrete",
            "domainType",
            "features",
            "final",
            "maxInclusive",
            "minInclusive",
            "name",
            "pattern",
            "review",
            "sid",
            "status",
            "summary",
            "visibility",
            "visibleInDoc",
            "visibleInLM",
        };

        /// <summary>
        /// Reads an <c>Enumeration</c> from the element at the cursor of the supplied reader.
        /// </summary>
        /// <param name="xmlReader">the reader positioned on the element</param>
        /// <param name="documentName">the document being read, relative to the model's main file</param>
        /// <param name="namespaceUri">the namespace URI in scope for the document being read</param>
        /// <returns>the populated <see cref="Auriga.Model.Information.Datatype.IEnumeration"/></returns>
        public Auriga.Model.Information.Datatype.IEnumeration Read(XmlReader xmlReader, string documentName, string namespaceUri)
        {
            CheckReadArguments(xmlReader, documentName, namespaceUri);

            var poco = new Auriga.Model.Information.Datatype.Enumeration();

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
                            case "domainType":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectSingleValueProxy(poco, "DomainType", href, xmlReader);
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
                            case "namingRules":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectContainedProxy(poco, "NamingRules", href, xmlReader, poco.NamingRules);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.NamingRules.Add((Auriga.Model.Capellacore.INamingRule)this.Facade.QueryElement(xmlReader, documentName, namespaceUri));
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
                            case "ownedDataValues":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectContainedProxy(poco, "OwnedDataValues", href, xmlReader, poco.OwnedDataValues);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.OwnedDataValues.Add((Auriga.Model.Information.Datavalue.IDataValue)this.Facade.QueryElement(xmlReader, documentName, namespaceUri));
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
                                        poco.OwnedDefaultValue = (Auriga.Model.Information.Datavalue.IAbstractEnumerationValue)this.Facade.QueryElement(xmlReader, documentName, namespaceUri);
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
                            case "ownedGeneralizations":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectContainedProxy(poco, "OwnedGeneralizations", href, xmlReader, poco.OwnedGeneralizations);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.OwnedGeneralizations.Add((Auriga.Model.Capellacore.IGeneralization)this.Facade.QueryElement(xmlReader, documentName, namespaceUri));
                                    }

                                    break;
                                }
                            case "ownedInformationRealizations":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectContainedProxy(poco, "OwnedInformationRealizations", href, xmlReader, poco.OwnedInformationRealizations);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.OwnedInformationRealizations.Add((Auriga.Model.Information.IInformationRealization)this.Facade.QueryElement(xmlReader, documentName, namespaceUri));
                                    }

                                    break;
                                }
                            case "ownedLiterals":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectContainedProxy(poco, "OwnedLiterals", href, xmlReader, poco.OwnedLiterals);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.OwnedLiterals.Add((Auriga.Model.Information.Datavalue.IEnumerationLiteral)this.Facade.QueryElement(xmlReader, documentName, namespaceUri));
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
                                        poco.OwnedMaxValue = (Auriga.Model.Information.Datavalue.IAbstractEnumerationValue)this.Facade.QueryElement(xmlReader, documentName, namespaceUri);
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
                                        poco.OwnedMinValue = (Auriga.Model.Information.Datavalue.IAbstractEnumerationValue)this.Facade.QueryElement(xmlReader, documentName, namespaceUri);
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
                                        poco.OwnedNullValue = (Auriga.Model.Information.Datavalue.IAbstractEnumerationValue)this.Facade.QueryElement(xmlReader, documentName, namespaceUri);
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
                            case "ownedPropertyValuePkgs":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectContainedProxy(poco, "OwnedPropertyValuePkgs", href, xmlReader, poco.OwnedPropertyValuePkgs);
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
                                        this.CollectContainedProxy(poco, "OwnedPropertyValues", href, xmlReader, poco.OwnedPropertyValues);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.OwnedPropertyValues.Add((Auriga.Model.Capellacore.IAbstractPropertyValue)this.Facade.QueryElement(xmlReader, documentName, namespaceUri));
                                    }

                                    break;
                                }
                            case "ownedTraces":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectContainedProxy(poco, "OwnedTraces", href, xmlReader, poco.OwnedTraces);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.OwnedTraces.Add((Auriga.Model.Capellacore.ITrace)this.Facade.QueryElement(xmlReader, documentName, namespaceUri));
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
                                    throw new NotSupportedException($"EnumerationReader: {xmlReader.LocalName} at line:position {xmlLineInfo?.LineNumber}:{xmlLineInfo?.LinePosition}");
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
                this.Logger.LogWarning("Expected an element to read Enumeration but found {NodeType} at line {Line}:{Position}", xmlReader.NodeType, xmlLineInfo?.LineNumber ?? -1, xmlLineInfo?.LinePosition ?? -1);
            }

            return poco;
        }

        /// <summary>
        /// Reads an <c>Enumeration</c> from the element at the cursor of the supplied reader,
        /// asynchronously.
        /// </summary>
        /// <param name="xmlReader">the reader positioned on the element, created with <see cref="XmlReaderSettings.Async"/></param>
        /// <param name="documentName">the document being read, relative to the model's main file</param>
        /// <param name="namespaceUri">the namespace URI in scope for the document being read</param>
        /// <param name="cancellationToken">the token that cancels the read</param>
        /// <returns>a task that completes with the populated <see cref="Auriga.Model.Information.Datatype.IEnumeration"/></returns>
        public async Task<IAurigaElement> ReadAsync(XmlReader xmlReader, string documentName, string namespaceUri, CancellationToken cancellationToken = default)
        {
            CheckReadArguments(xmlReader, documentName, namespaceUri);

            var poco = new Auriga.Model.Information.Datatype.Enumeration();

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
                            case "appliedPropertyValueGroups":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectMultiValueProxy(poco, "AppliedPropertyValueGroups", href, xmlReader);
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }
                                    else
                                    {
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }

                                    break;
                                }
                            case "appliedPropertyValues":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectMultiValueProxy(poco, "AppliedPropertyValues", href, xmlReader);
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }
                                    else
                                    {
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }

                                    break;
                                }
                            case "domainType":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectSingleValueProxy(poco, "DomainType", href, xmlReader);
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }
                                    else
                                    {
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }

                                    break;
                                }
                            case "features":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectMultiValueProxy(poco, "Features", href, xmlReader);
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }
                                    else
                                    {
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }

                                    break;
                                }
                            case "namingRules":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectContainedProxy(poco, "NamingRules", href, xmlReader, poco.NamingRules);
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }
                                    else
                                    {
                                        poco.NamingRules.Add((Auriga.Model.Capellacore.INamingRule)await this.Facade.QueryElementAsync(xmlReader, documentName, namespaceUri, cancellationToken: cancellationToken).ConfigureAwait(false));
                                    }

                                    break;
                                }
                            case "ownedConstraints":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectContainedProxy(poco, "OwnedConstraints", href, xmlReader, poco.OwnedConstraints);
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }
                                    else
                                    {
                                        poco.OwnedConstraints.Add((Auriga.Model.Modellingcore.IAbstractConstraint)await this.Facade.QueryElementAsync(xmlReader, documentName, namespaceUri, cancellationToken: cancellationToken).ConfigureAwait(false));
                                    }

                                    break;
                                }
                            case "ownedDataValues":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectContainedProxy(poco, "OwnedDataValues", href, xmlReader, poco.OwnedDataValues);
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }
                                    else
                                    {
                                        poco.OwnedDataValues.Add((Auriga.Model.Information.Datavalue.IDataValue)await this.Facade.QueryElementAsync(xmlReader, documentName, namespaceUri, cancellationToken: cancellationToken).ConfigureAwait(false));
                                    }

                                    break;
                                }
                            case "ownedDefaultValue":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectSingleValueProxy(poco, "OwnedDefaultValue", href, xmlReader);
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }
                                    else
                                    {
                                        poco.OwnedDefaultValue = (Auriga.Model.Information.Datavalue.IAbstractEnumerationValue)await this.Facade.QueryElementAsync(xmlReader, documentName, namespaceUri, cancellationToken: cancellationToken).ConfigureAwait(false);
                                    }

                                    break;
                                }
                            case "ownedEnumerationPropertyTypes":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectContainedProxy(poco, "OwnedEnumerationPropertyTypes", href, xmlReader, poco.OwnedEnumerationPropertyTypes);
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }
                                    else
                                    {
                                        poco.OwnedEnumerationPropertyTypes.Add((Auriga.Model.Capellacore.IEnumerationPropertyType)await this.Facade.QueryElementAsync(xmlReader, documentName, namespaceUri, cancellationToken: cancellationToken).ConfigureAwait(false));
                                    }

                                    break;
                                }
                            case "ownedExtensions":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectContainedProxy(poco, "OwnedExtensions", href, xmlReader, poco.OwnedExtensions);
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }
                                    else
                                    {
                                        poco.OwnedExtensions.Add((Auriga.Model.Emde.IElementExtension)await this.Facade.QueryElementAsync(xmlReader, documentName, namespaceUri, cancellationToken: cancellationToken).ConfigureAwait(false));
                                    }

                                    break;
                                }
                            case "ownedGeneralizations":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectContainedProxy(poco, "OwnedGeneralizations", href, xmlReader, poco.OwnedGeneralizations);
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }
                                    else
                                    {
                                        poco.OwnedGeneralizations.Add((Auriga.Model.Capellacore.IGeneralization)await this.Facade.QueryElementAsync(xmlReader, documentName, namespaceUri, cancellationToken: cancellationToken).ConfigureAwait(false));
                                    }

                                    break;
                                }
                            case "ownedInformationRealizations":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectContainedProxy(poco, "OwnedInformationRealizations", href, xmlReader, poco.OwnedInformationRealizations);
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }
                                    else
                                    {
                                        poco.OwnedInformationRealizations.Add((Auriga.Model.Information.IInformationRealization)await this.Facade.QueryElementAsync(xmlReader, documentName, namespaceUri, cancellationToken: cancellationToken).ConfigureAwait(false));
                                    }

                                    break;
                                }
                            case "ownedLiterals":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectContainedProxy(poco, "OwnedLiterals", href, xmlReader, poco.OwnedLiterals);
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }
                                    else
                                    {
                                        poco.OwnedLiterals.Add((Auriga.Model.Information.Datavalue.IEnumerationLiteral)await this.Facade.QueryElementAsync(xmlReader, documentName, namespaceUri, cancellationToken: cancellationToken).ConfigureAwait(false));
                                    }

                                    break;
                                }
                            case "ownedMaxValue":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectSingleValueProxy(poco, "OwnedMaxValue", href, xmlReader);
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }
                                    else
                                    {
                                        poco.OwnedMaxValue = (Auriga.Model.Information.Datavalue.IAbstractEnumerationValue)await this.Facade.QueryElementAsync(xmlReader, documentName, namespaceUri, cancellationToken: cancellationToken).ConfigureAwait(false);
                                    }

                                    break;
                                }
                            case "ownedMigratedElements":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectContainedProxy(poco, "OwnedMigratedElements", href, xmlReader, poco.OwnedMigratedElements);
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }
                                    else
                                    {
                                        poco.OwnedMigratedElements.Add((Auriga.Model.Modellingcore.IModelElement)await this.Facade.QueryElementAsync(xmlReader, documentName, namespaceUri, cancellationToken: cancellationToken).ConfigureAwait(false));
                                    }

                                    break;
                                }
                            case "ownedMinValue":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectSingleValueProxy(poco, "OwnedMinValue", href, xmlReader);
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }
                                    else
                                    {
                                        poco.OwnedMinValue = (Auriga.Model.Information.Datavalue.IAbstractEnumerationValue)await this.Facade.QueryElementAsync(xmlReader, documentName, namespaceUri, cancellationToken: cancellationToken).ConfigureAwait(false);
                                    }

                                    break;
                                }
                            case "ownedNullValue":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectSingleValueProxy(poco, "OwnedNullValue", href, xmlReader);
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }
                                    else
                                    {
                                        poco.OwnedNullValue = (Auriga.Model.Information.Datavalue.IAbstractEnumerationValue)await this.Facade.QueryElementAsync(xmlReader, documentName, namespaceUri, cancellationToken: cancellationToken).ConfigureAwait(false);
                                    }

                                    break;
                                }
                            case "ownedPropertyValueGroups":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectContainedProxy(poco, "OwnedPropertyValueGroups", href, xmlReader, poco.OwnedPropertyValueGroups);
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }
                                    else
                                    {
                                        poco.OwnedPropertyValueGroups.Add((Auriga.Model.Capellacore.IPropertyValueGroup)await this.Facade.QueryElementAsync(xmlReader, documentName, namespaceUri, cancellationToken: cancellationToken).ConfigureAwait(false));
                                    }

                                    break;
                                }
                            case "ownedPropertyValuePkgs":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectContainedProxy(poco, "OwnedPropertyValuePkgs", href, xmlReader, poco.OwnedPropertyValuePkgs);
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }
                                    else
                                    {
                                        poco.OwnedPropertyValuePkgs.Add((Auriga.Model.Capellacore.IPropertyValuePkg)await this.Facade.QueryElementAsync(xmlReader, documentName, namespaceUri, cancellationToken: cancellationToken).ConfigureAwait(false));
                                    }

                                    break;
                                }
                            case "ownedPropertyValues":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectContainedProxy(poco, "OwnedPropertyValues", href, xmlReader, poco.OwnedPropertyValues);
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }
                                    else
                                    {
                                        poco.OwnedPropertyValues.Add((Auriga.Model.Capellacore.IAbstractPropertyValue)await this.Facade.QueryElementAsync(xmlReader, documentName, namespaceUri, cancellationToken: cancellationToken).ConfigureAwait(false));
                                    }

                                    break;
                                }
                            case "ownedTraces":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectContainedProxy(poco, "OwnedTraces", href, xmlReader, poco.OwnedTraces);
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }
                                    else
                                    {
                                        poco.OwnedTraces.Add((Auriga.Model.Capellacore.ITrace)await this.Facade.QueryElementAsync(xmlReader, documentName, namespaceUri, cancellationToken: cancellationToken).ConfigureAwait(false));
                                    }

                                    break;
                                }
                            case "status":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectSingleValueProxy(poco, "Status", href, xmlReader);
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
                                    throw new NotSupportedException($"EnumerationReader: {xmlReader.LocalName} at line:position {xmlLineInfo?.LineNumber}:{xmlLineInfo?.LinePosition}");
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
                this.Logger.LogWarning("Expected an element to read Enumeration but found {NodeType} at line {Line}:{Position}", xmlReader.NodeType, xmlLineInfo?.LineNumber ?? -1, xmlLineInfo?.LinePosition ?? -1);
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
        private string ReadStartTag(Auriga.Model.Information.Datatype.Enumeration poco, XmlReader xmlReader, string documentName, string namespaceUri, IXmlLineInfo xmlLineInfo)
        {
            this.Logger.LogTrace("reading Enumeration at line:position {LineNumber}:{LinePosition}", xmlLineInfo?.LineNumber, xmlLineInfo?.LinePosition);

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
                var raw = xmlReader.GetAttribute("abstract");
                if (!string.IsNullOrEmpty(raw))
                {
                    if (bool.TryParse(raw, out var parsed))
                    {
                        poco.Abstract = parsed;
                    }
                    else
                    {
                        this.HandleInvalidValue(poco, "abstract", raw, "boolean", xmlLineInfo);
                    }
                }
            }
            this.CollectMultiValueReferences(poco, "AppliedPropertyValueGroups", xmlReader.GetAttribute("appliedPropertyValueGroups"), xmlReader);
            this.CollectMultiValueReferences(poco, "AppliedPropertyValues", xmlReader.GetAttribute("appliedPropertyValues"), xmlReader);
            poco.Description = xmlReader.GetAttribute("description");
            {
                var raw = xmlReader.GetAttribute("discrete");
                if (!string.IsNullOrEmpty(raw))
                {
                    if (bool.TryParse(raw, out var parsed))
                    {
                        poco.Discrete = parsed;
                    }
                    else
                    {
                        this.HandleInvalidValue(poco, "discrete", raw, "boolean", xmlLineInfo);
                    }
                }
            }
            this.CollectSingleValueReference(poco, "DomainType", xmlReader.GetAttribute("domainType"), xmlReader);
            this.CollectMultiValueReferences(poco, "Features", xmlReader.GetAttribute("features"), xmlReader);
            {
                var raw = xmlReader.GetAttribute("final");
                if (!string.IsNullOrEmpty(raw))
                {
                    if (bool.TryParse(raw, out var parsed))
                    {
                        poco.Final = parsed;
                    }
                    else
                    {
                        this.HandleInvalidValue(poco, "final", raw, "boolean", xmlLineInfo);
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
            poco.Pattern = xmlReader.GetAttribute("pattern");
            poco.Review = xmlReader.GetAttribute("review");
            poco.Sid = xmlReader.GetAttribute("sid");
            this.CollectSingleValueReference(poco, "Status", xmlReader.GetAttribute("status"), xmlReader);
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
                        this.HandleUnknownEnumLiteral(poco, "VisibilityKind", "visibility", raw, xmlLineInfo);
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

            return namespaceUri;
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
