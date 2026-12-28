// ------------------------------------------------------------------------------------------------
// <copyright file="OperationalActivityReader.cs" company="Starion Group S.A.">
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

namespace Auriga.Xmi.Model.AutoGenXmiReaders.Oa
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
    /// The generated XMI reader that instantiates and populates an <c>OperationalActivity</c> from its
    /// XMI representation. Contained elements are read recursively; cross-references are collected for the
    /// reference-resolution pass.
    /// </summary>
    public class OperationalActivityReader : XmiElementReader, IXmiElementReader<Auriga.Model.Oa.IOperationalActivity>, IXmiElementAsyncReader
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="OperationalActivityReader"/> class.
        /// </summary>
        /// <param name="cache">the element cache</param>
        /// <param name="facade">the reader facade used to read contained elements</param>
        /// <param name="settings">the reader settings (e.g. strict vs. lenient reading)</param>
        /// <param name="loggerFactory">the logger factory, or <c>null</c> to disable logging</param>
        public OperationalActivityReader(IXmiElementCache cache, IXmiReaderFacade facade, IXmiReaderSettings settings, ILoggerFactory loggerFactory)
            : base(cache, facade, settings, loggerFactory)
        {
        }

        /// <summary>
        /// The XML names of the attributes <c>OperationalActivity</c> declares. An attribute outside this
        /// set is uninterpreted and is captured verbatim so a write can re-emit it.
        /// </summary>
        private static readonly System.Collections.Generic.HashSet<string> KnownAttributes = new System.Collections.Generic.HashSet<string>(System.StringComparer.Ordinal)
        {
            "abstractType",
            "aggregationKind",
            "appliedPropertyValueGroups",
            "appliedPropertyValues",
            "availableInStates",
            "behavior",
            "condition",
            "context",
            "description",
            "features",
            "final",
            "isAbstract",
            "isDerived",
            "isPartOfKey",
            "isReadOnly",
            "isStatic",
            "kind",
            "maxInclusive",
            "minInclusive",
            "name",
            "ordered",
            "review",
            "sid",
            "status",
            "summary",
            "unique",
            "visibility",
            "visibleInDoc",
            "visibleInLM",
        };

        /// <summary>
        /// Reads an <c>OperationalActivity</c> from the element at the cursor of the supplied reader.
        /// </summary>
        /// <param name="xmlReader">the reader positioned on the element</param>
        /// <param name="documentName">the document being read, relative to the model's main file</param>
        /// <param name="namespaceUri">the namespace URI in scope for the document being read</param>
        /// <returns>the populated <see cref="Auriga.Model.Oa.IOperationalActivity"/></returns>
        public Auriga.Model.Oa.IOperationalActivity Read(XmlReader xmlReader, string documentName, string namespaceUri)
        {
            CheckReadArguments(xmlReader, documentName, namespaceUri);

            var poco = new Auriga.Model.Oa.OperationalActivity();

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
                            case "arguments":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectContainedProxy(poco, "Arguments", href, xmlReader, poco.Arguments);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.Arguments.Add((Auriga.Model.Activity.IInputPin)this.Facade.QueryElement(xmlReader, documentName, namespaceUri));
                                    }

                                    break;
                                }
                            case "availableInStates":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectMultiValueProxy(poco, "AvailableInStates", href, xmlReader);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        SkipElement(xmlReader);
                                    }

                                    break;
                                }
                            case "behavior":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectSingleValueProxy(poco, "Behavior", href, xmlReader);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        SkipElement(xmlReader);
                                    }

                                    break;
                                }
                            case "context":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectSingleValueProxy(poco, "Context", href, xmlReader);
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
                            case "inputs":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectContainedProxy(poco, "Inputs", href, xmlReader, poco.Inputs);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.Inputs.Add((Auriga.Model.Activity.IInputPin)this.Facade.QueryElement(xmlReader, documentName, namespaceUri));
                                    }

                                    break;
                                }
                            case "localPostcondition":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectSingleValueProxy(poco, "LocalPostcondition", href, xmlReader);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.LocalPostcondition = (Auriga.Model.Modellingcore.IAbstractConstraint)this.Facade.QueryElement(xmlReader, documentName, namespaceUri);
                                    }

                                    break;
                                }
                            case "localPrecondition":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectSingleValueProxy(poco, "LocalPrecondition", href, xmlReader);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.LocalPrecondition = (Auriga.Model.Modellingcore.IAbstractConstraint)this.Facade.QueryElement(xmlReader, documentName, namespaceUri);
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
                            case "outputs":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectContainedProxy(poco, "Outputs", href, xmlReader, poco.Outputs);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.Outputs.Add((Auriga.Model.Activity.IOutputPin)this.Facade.QueryElement(xmlReader, documentName, namespaceUri));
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
                            case "ownedFunctionRealizations":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectContainedProxy(poco, "OwnedFunctionRealizations", href, xmlReader, poco.OwnedFunctionRealizations);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.OwnedFunctionRealizations.Add((Auriga.Model.Fa.IFunctionRealization)this.Facade.QueryElement(xmlReader, documentName, namespaceUri));
                                    }

                                    break;
                                }
                            case "ownedFunctionalChains":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectContainedProxy(poco, "OwnedFunctionalChains", href, xmlReader, poco.OwnedFunctionalChains);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.OwnedFunctionalChains.Add((Auriga.Model.Fa.IFunctionalChain)this.Facade.QueryElement(xmlReader, documentName, namespaceUri));
                                    }

                                    break;
                                }
                            case "ownedFunctionalExchanges":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectContainedProxy(poco, "OwnedFunctionalExchanges", href, xmlReader, poco.OwnedFunctionalExchanges);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.OwnedFunctionalExchanges.Add((Auriga.Model.Fa.IFunctionalExchange)this.Facade.QueryElement(xmlReader, documentName, namespaceUri));
                                    }

                                    break;
                                }
                            case "ownedFunctions":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectContainedProxy(poco, "OwnedFunctions", href, xmlReader, poco.OwnedFunctions);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.OwnedFunctions.Add((Auriga.Model.Fa.IAbstractFunction)this.Facade.QueryElement(xmlReader, documentName, namespaceUri));
                                    }

                                    break;
                                }
                            case "ownedHandlers":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectContainedProxy(poco, "OwnedHandlers", href, xmlReader, poco.OwnedHandlers);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.OwnedHandlers.Add((Auriga.Model.Activity.IExceptionHandler)this.Facade.QueryElement(xmlReader, documentName, namespaceUri));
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
                            case "ownedOperationalActivityPkgs":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectContainedProxy(poco, "OwnedOperationalActivityPkgs", href, xmlReader, poco.OwnedOperationalActivityPkgs);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.OwnedOperationalActivityPkgs.Add((Auriga.Model.Oa.IOperationalActivityPkg)this.Facade.QueryElement(xmlReader, documentName, namespaceUri));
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
                            case "results":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectContainedProxy(poco, "Results", href, xmlReader, poco.Results);
                                        SkipElement(xmlReader);
                                    }
                                    else
                                    {
                                        poco.Results.Add((Auriga.Model.Activity.IOutputPin)this.Facade.QueryElement(xmlReader, documentName, namespaceUri));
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
                                    throw new NotSupportedException($"OperationalActivityReader: {xmlReader.LocalName} at line:position {xmlLineInfo?.LineNumber}:{xmlLineInfo?.LinePosition}");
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
                this.Logger.LogWarning("Expected an element to read OperationalActivity but found {NodeType} at line {Line}:{Position}", xmlReader.NodeType, xmlLineInfo?.LineNumber ?? -1, xmlLineInfo?.LinePosition ?? -1);
            }

            return poco;
        }

        /// <summary>
        /// Reads an <c>OperationalActivity</c> from the element at the cursor of the supplied reader,
        /// asynchronously.
        /// </summary>
        /// <param name="xmlReader">the reader positioned on the element, created with <see cref="XmlReaderSettings.Async"/></param>
        /// <param name="documentName">the document being read, relative to the model's main file</param>
        /// <param name="namespaceUri">the namespace URI in scope for the document being read</param>
        /// <param name="cancellationToken">the token that cancels the read</param>
        /// <returns>a task that completes with the populated <see cref="Auriga.Model.Oa.IOperationalActivity"/></returns>
        public async Task<IAurigaElement> ReadAsync(XmlReader xmlReader, string documentName, string namespaceUri, CancellationToken cancellationToken = default)
        {
            CheckReadArguments(xmlReader, documentName, namespaceUri);

            var poco = new Auriga.Model.Oa.OperationalActivity();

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
                            case "abstractType":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectSingleValueProxy(poco, "AbstractType", href, xmlReader);
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }
                                    else
                                    {
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }

                                    break;
                                }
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
                            case "arguments":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectContainedProxy(poco, "Arguments", href, xmlReader, poco.Arguments);
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }
                                    else
                                    {
                                        poco.Arguments.Add((Auriga.Model.Activity.IInputPin)await this.Facade.QueryElementAsync(xmlReader, documentName, namespaceUri, cancellationToken: cancellationToken).ConfigureAwait(false));
                                    }

                                    break;
                                }
                            case "availableInStates":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectMultiValueProxy(poco, "AvailableInStates", href, xmlReader);
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }
                                    else
                                    {
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }

                                    break;
                                }
                            case "behavior":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectSingleValueProxy(poco, "Behavior", href, xmlReader);
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }
                                    else
                                    {
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }

                                    break;
                                }
                            case "context":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectSingleValueProxy(poco, "Context", href, xmlReader);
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
                            case "inputs":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectContainedProxy(poco, "Inputs", href, xmlReader, poco.Inputs);
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }
                                    else
                                    {
                                        poco.Inputs.Add((Auriga.Model.Activity.IInputPin)await this.Facade.QueryElementAsync(xmlReader, documentName, namespaceUri, cancellationToken: cancellationToken).ConfigureAwait(false));
                                    }

                                    break;
                                }
                            case "localPostcondition":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectSingleValueProxy(poco, "LocalPostcondition", href, xmlReader);
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }
                                    else
                                    {
                                        poco.LocalPostcondition = (Auriga.Model.Modellingcore.IAbstractConstraint)await this.Facade.QueryElementAsync(xmlReader, documentName, namespaceUri, cancellationToken: cancellationToken).ConfigureAwait(false);
                                    }

                                    break;
                                }
                            case "localPrecondition":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectSingleValueProxy(poco, "LocalPrecondition", href, xmlReader);
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }
                                    else
                                    {
                                        poco.LocalPrecondition = (Auriga.Model.Modellingcore.IAbstractConstraint)await this.Facade.QueryElementAsync(xmlReader, documentName, namespaceUri, cancellationToken: cancellationToken).ConfigureAwait(false);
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
                            case "outputs":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectContainedProxy(poco, "Outputs", href, xmlReader, poco.Outputs);
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }
                                    else
                                    {
                                        poco.Outputs.Add((Auriga.Model.Activity.IOutputPin)await this.Facade.QueryElementAsync(xmlReader, documentName, namespaceUri, cancellationToken: cancellationToken).ConfigureAwait(false));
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
                                        poco.OwnedDefaultValue = (Auriga.Model.Information.Datavalue.IDataValue)await this.Facade.QueryElementAsync(xmlReader, documentName, namespaceUri, cancellationToken: cancellationToken).ConfigureAwait(false);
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
                            case "ownedFunctionRealizations":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectContainedProxy(poco, "OwnedFunctionRealizations", href, xmlReader, poco.OwnedFunctionRealizations);
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }
                                    else
                                    {
                                        poco.OwnedFunctionRealizations.Add((Auriga.Model.Fa.IFunctionRealization)await this.Facade.QueryElementAsync(xmlReader, documentName, namespaceUri, cancellationToken: cancellationToken).ConfigureAwait(false));
                                    }

                                    break;
                                }
                            case "ownedFunctionalChains":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectContainedProxy(poco, "OwnedFunctionalChains", href, xmlReader, poco.OwnedFunctionalChains);
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }
                                    else
                                    {
                                        poco.OwnedFunctionalChains.Add((Auriga.Model.Fa.IFunctionalChain)await this.Facade.QueryElementAsync(xmlReader, documentName, namespaceUri, cancellationToken: cancellationToken).ConfigureAwait(false));
                                    }

                                    break;
                                }
                            case "ownedFunctionalExchanges":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectContainedProxy(poco, "OwnedFunctionalExchanges", href, xmlReader, poco.OwnedFunctionalExchanges);
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }
                                    else
                                    {
                                        poco.OwnedFunctionalExchanges.Add((Auriga.Model.Fa.IFunctionalExchange)await this.Facade.QueryElementAsync(xmlReader, documentName, namespaceUri, cancellationToken: cancellationToken).ConfigureAwait(false));
                                    }

                                    break;
                                }
                            case "ownedFunctions":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectContainedProxy(poco, "OwnedFunctions", href, xmlReader, poco.OwnedFunctions);
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }
                                    else
                                    {
                                        poco.OwnedFunctions.Add((Auriga.Model.Fa.IAbstractFunction)await this.Facade.QueryElementAsync(xmlReader, documentName, namespaceUri, cancellationToken: cancellationToken).ConfigureAwait(false));
                                    }

                                    break;
                                }
                            case "ownedHandlers":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectContainedProxy(poco, "OwnedHandlers", href, xmlReader, poco.OwnedHandlers);
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }
                                    else
                                    {
                                        poco.OwnedHandlers.Add((Auriga.Model.Activity.IExceptionHandler)await this.Facade.QueryElementAsync(xmlReader, documentName, namespaceUri, cancellationToken: cancellationToken).ConfigureAwait(false));
                                    }

                                    break;
                                }
                            case "ownedMaxCard":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectSingleValueProxy(poco, "OwnedMaxCard", href, xmlReader);
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }
                                    else
                                    {
                                        poco.OwnedMaxCard = (Auriga.Model.Information.Datavalue.INumericValue)await this.Facade.QueryElementAsync(xmlReader, documentName, namespaceUri, cancellationToken: cancellationToken).ConfigureAwait(false);
                                    }

                                    break;
                                }
                            case "ownedMaxLength":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectSingleValueProxy(poco, "OwnedMaxLength", href, xmlReader);
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }
                                    else
                                    {
                                        poco.OwnedMaxLength = (Auriga.Model.Information.Datavalue.INumericValue)await this.Facade.QueryElementAsync(xmlReader, documentName, namespaceUri, cancellationToken: cancellationToken).ConfigureAwait(false);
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
                                        poco.OwnedMaxValue = (Auriga.Model.Information.Datavalue.IDataValue)await this.Facade.QueryElementAsync(xmlReader, documentName, namespaceUri, cancellationToken: cancellationToken).ConfigureAwait(false);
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
                            case "ownedMinCard":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectSingleValueProxy(poco, "OwnedMinCard", href, xmlReader);
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }
                                    else
                                    {
                                        poco.OwnedMinCard = (Auriga.Model.Information.Datavalue.INumericValue)await this.Facade.QueryElementAsync(xmlReader, documentName, namespaceUri, cancellationToken: cancellationToken).ConfigureAwait(false);
                                    }

                                    break;
                                }
                            case "ownedMinLength":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectSingleValueProxy(poco, "OwnedMinLength", href, xmlReader);
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }
                                    else
                                    {
                                        poco.OwnedMinLength = (Auriga.Model.Information.Datavalue.INumericValue)await this.Facade.QueryElementAsync(xmlReader, documentName, namespaceUri, cancellationToken: cancellationToken).ConfigureAwait(false);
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
                                        poco.OwnedMinValue = (Auriga.Model.Information.Datavalue.IDataValue)await this.Facade.QueryElementAsync(xmlReader, documentName, namespaceUri, cancellationToken: cancellationToken).ConfigureAwait(false);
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
                                        poco.OwnedNullValue = (Auriga.Model.Information.Datavalue.IDataValue)await this.Facade.QueryElementAsync(xmlReader, documentName, namespaceUri, cancellationToken: cancellationToken).ConfigureAwait(false);
                                    }

                                    break;
                                }
                            case "ownedOperationalActivityPkgs":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectContainedProxy(poco, "OwnedOperationalActivityPkgs", href, xmlReader, poco.OwnedOperationalActivityPkgs);
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }
                                    else
                                    {
                                        poco.OwnedOperationalActivityPkgs.Add((Auriga.Model.Oa.IOperationalActivityPkg)await this.Facade.QueryElementAsync(xmlReader, documentName, namespaceUri, cancellationToken: cancellationToken).ConfigureAwait(false));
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
                            case "results":
                                {
                                    var href = xmlReader.GetAttribute("href");
                                    if (!string.IsNullOrEmpty(href))
                                    {
                                        this.CollectContainedProxy(poco, "Results", href, xmlReader, poco.Results);
                                        await this.SkipElementAsync(xmlReader, cancellationToken).ConfigureAwait(false);
                                    }
                                    else
                                    {
                                        poco.Results.Add((Auriga.Model.Activity.IOutputPin)await this.Facade.QueryElementAsync(xmlReader, documentName, namespaceUri, cancellationToken: cancellationToken).ConfigureAwait(false));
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
                                    throw new NotSupportedException($"OperationalActivityReader: {xmlReader.LocalName} at line:position {xmlLineInfo?.LineNumber}:{xmlLineInfo?.LinePosition}");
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
                this.Logger.LogWarning("Expected an element to read OperationalActivity but found {NodeType} at line {Line}:{Position}", xmlReader.NodeType, xmlLineInfo?.LineNumber ?? -1, xmlLineInfo?.LinePosition ?? -1);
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
        private string ReadStartTag(Auriga.Model.Oa.OperationalActivity poco, XmlReader xmlReader, string documentName, string namespaceUri, IXmlLineInfo xmlLineInfo)
        {
            this.Logger.LogTrace("reading OperationalActivity at line:position {LineNumber}:{LinePosition}", xmlLineInfo?.LineNumber, xmlLineInfo?.LinePosition);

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
            {
                var raw = xmlReader.GetAttribute("aggregationKind");
                if (!string.IsNullOrEmpty(raw))
                {
                    if (Auriga.Extensions.AggregationKindProvider.TryParse(raw.AsSpan(), out var parsed))
                    {
                        poco.AggregationKind = parsed;
                    }
                    else
                    {
                        this.HandleUnknownEnumLiteral(poco, "AggregationKind", "aggregationKind", raw, xmlLineInfo);
                    }
                }
            }
            this.CollectMultiValueReferences(poco, "AppliedPropertyValueGroups", xmlReader.GetAttribute("appliedPropertyValueGroups"), xmlReader);
            this.CollectMultiValueReferences(poco, "AppliedPropertyValues", xmlReader.GetAttribute("appliedPropertyValues"), xmlReader);
            this.CollectMultiValueReferences(poco, "AvailableInStates", xmlReader.GetAttribute("availableInStates"), xmlReader);
            this.CollectSingleValueReference(poco, "Behavior", xmlReader.GetAttribute("behavior"), xmlReader);
            poco.Condition = xmlReader.GetAttribute("condition");
            this.CollectSingleValueReference(poco, "Context", xmlReader.GetAttribute("context"), xmlReader);
            poco.Description = xmlReader.GetAttribute("description");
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
                var raw = xmlReader.GetAttribute("isAbstract");
                if (!string.IsNullOrEmpty(raw))
                {
                    if (bool.TryParse(raw, out var parsed))
                    {
                        poco.IsAbstract = parsed;
                    }
                    else
                    {
                        this.HandleInvalidValue(poco, "isAbstract", raw, "boolean", xmlLineInfo);
                    }
                }
            }
            {
                var raw = xmlReader.GetAttribute("isDerived");
                if (!string.IsNullOrEmpty(raw))
                {
                    if (bool.TryParse(raw, out var parsed))
                    {
                        poco.IsDerived = parsed;
                    }
                    else
                    {
                        this.HandleInvalidValue(poco, "isDerived", raw, "boolean", xmlLineInfo);
                    }
                }
            }
            {
                var raw = xmlReader.GetAttribute("isPartOfKey");
                if (!string.IsNullOrEmpty(raw))
                {
                    if (bool.TryParse(raw, out var parsed))
                    {
                        poco.IsPartOfKey = parsed;
                    }
                    else
                    {
                        this.HandleInvalidValue(poco, "isPartOfKey", raw, "boolean", xmlLineInfo);
                    }
                }
            }
            {
                var raw = xmlReader.GetAttribute("isReadOnly");
                if (!string.IsNullOrEmpty(raw))
                {
                    if (bool.TryParse(raw, out var parsed))
                    {
                        poco.IsReadOnly = parsed;
                    }
                    else
                    {
                        this.HandleInvalidValue(poco, "isReadOnly", raw, "boolean", xmlLineInfo);
                    }
                }
            }
            {
                var raw = xmlReader.GetAttribute("isStatic");
                if (!string.IsNullOrEmpty(raw))
                {
                    if (bool.TryParse(raw, out var parsed))
                    {
                        poco.IsStatic = parsed;
                    }
                    else
                    {
                        this.HandleInvalidValue(poco, "isStatic", raw, "boolean", xmlLineInfo);
                    }
                }
            }
            {
                var raw = xmlReader.GetAttribute("kind");
                if (!string.IsNullOrEmpty(raw))
                {
                    if (Auriga.Extensions.FunctionKindProvider.TryParse(raw.AsSpan(), out var parsed))
                    {
                        poco.Kind = parsed;
                    }
                    else
                    {
                        this.HandleUnknownEnumLiteral(poco, "FunctionKind", "kind", raw, xmlLineInfo);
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
