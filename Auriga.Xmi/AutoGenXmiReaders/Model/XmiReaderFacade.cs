// ------------------------------------------------------------------------------------------------
// <copyright file="XmiReaderFacade.cs" company="Starion Group S.A.">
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

namespace Auriga.Xmi.Model.AutoGenXmiReaders
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Runtime.CompilerServices;
    using System.Threading;
    using System.Threading.Tasks;
    using System.Xml;

    using Auriga.Core;
    using Auriga.Xmi.Core.Cache;
    using Auriga.Xmi.Core.Namespaces;
    using Auriga.Xmi.Core.Readers;

    using Microsoft.Extensions.Logging;

    /// <summary>
    /// The generated registry that maps a package-qualified type key (<c>package:TypeName</c>) to the
    /// reader that instantiates it, and reads the element at the cursor by resolving its <c>xsi:type</c>.
    /// </summary>
    public sealed class XmiReaderFacade : IXmiReaderFacade
    {
        private const string XsiNamespace = "http://www.w3.org/2001/XMLSchema-instance";

        private const string XmiNamespace = "http://www.omg.org/XMI";

        private const string EcoreNamespaceUri = "http://www.eclipse.org/emf/2002/Ecore";

        private const string EcoreMapEntryTypeKey = "ecore:EStringToStringMapEntry";

        private const string EcoreAnnotationTypeKey = "ecore:EAnnotation";

        /// <summary>
        /// The deepest nesting an asynchronous read accepts. After it waited for the document it continues on
        /// an empty stack, so the stack does not limit it, while an exception gets slower with every level it
        /// passes. The models Auriga is tested with nest at most 17 levels.
        /// </summary>
        private const int MaximumAsyncDepth = 1000;

        private readonly IXmiElementCache cache;

        private readonly INamespaceResolver namespaceResolver;

        private readonly IXmiReaderSettings settings;

        private readonly ILoggerFactory loggerFactory;

        private readonly Dictionary<string, string> prefixToNamespace = new Dictionary<string, string>(StringComparer.Ordinal);

        private readonly Dictionary<string, Func<IXmiElementReader<IAurigaElement>>> readerFactories;

        /// <summary>
        /// Initializes a new instance of the <see cref="XmiReaderFacade"/> class.
        /// </summary>
        /// <param name="cache">the element cache shared with every reader</param>
        /// <param name="namespaceResolver">the namespace-URI-to-package resolver</param>
        /// <param name="settings">the reader settings shared with every reader, or <c>null</c> for the lenient defaults</param>
        /// <param name="loggerFactory">the logger factory shared with every reader, or <c>null</c> to disable logging</param>
        public XmiReaderFacade(IXmiElementCache cache, INamespaceResolver namespaceResolver, IXmiReaderSettings settings = null, ILoggerFactory loggerFactory = null)
        {
            this.cache = cache;
            this.namespaceResolver = namespaceResolver;
            this.settings = settings ?? new XmiReaderSettings();
            this.loggerFactory = loggerFactory;
            this.readerFactories = new Dictionary<string, Func<IXmiElementReader<IAurigaElement>>>(StringComparer.Ordinal)
            {
                ["CapellaRequirements:CapellaIncomingRelation"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.CapellaRequirements.CapellaIncomingRelationReader(this.cache, this, this.settings, this.loggerFactory),
                ["CapellaRequirements:CapellaModule"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.CapellaRequirements.CapellaModuleReader(this.cache, this, this.settings, this.loggerFactory),
                ["CapellaRequirements:CapellaOutgoingRelation"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.CapellaRequirements.CapellaOutgoingRelationReader(this.cache, this, this.settings, this.loggerFactory),
                ["CapellaRequirements:CapellaTypesFolder"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.CapellaRequirements.CapellaTypesFolderReader(this.cache, this, this.settings, this.loggerFactory),
                ["Requirements:AttributeDefinition"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Requirements.AttributeDefinitionReader(this.cache, this, this.settings, this.loggerFactory),
                ["Requirements:AttributeDefinitionEnumeration"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Requirements.AttributeDefinitionEnumerationReader(this.cache, this, this.settings, this.loggerFactory),
                ["Requirements:BooleanValueAttribute"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Requirements.BooleanValueAttributeReader(this.cache, this, this.settings, this.loggerFactory),
                ["Requirements:DataTypeDefinition"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Requirements.DataTypeDefinitionReader(this.cache, this, this.settings, this.loggerFactory),
                ["Requirements:DateValueAttribute"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Requirements.DateValueAttributeReader(this.cache, this, this.settings, this.loggerFactory),
                ["Requirements:EnumValue"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Requirements.EnumValueReader(this.cache, this, this.settings, this.loggerFactory),
                ["Requirements:EnumerationDataTypeDefinition"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Requirements.EnumerationDataTypeDefinitionReader(this.cache, this, this.settings, this.loggerFactory),
                ["Requirements:EnumerationValueAttribute"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Requirements.EnumerationValueAttributeReader(this.cache, this, this.settings, this.loggerFactory),
                ["Requirements:Folder"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Requirements.FolderReader(this.cache, this, this.settings, this.loggerFactory),
                ["Requirements:IntegerValueAttribute"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Requirements.IntegerValueAttributeReader(this.cache, this, this.settings, this.loggerFactory),
                ["Requirements:InternalRelation"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Requirements.InternalRelationReader(this.cache, this, this.settings, this.loggerFactory),
                ["Requirements:Module"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Requirements.ModuleReader(this.cache, this, this.settings, this.loggerFactory),
                ["Requirements:ModuleType"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Requirements.ModuleTypeReader(this.cache, this, this.settings, this.loggerFactory),
                ["Requirements:RealValueAttribute"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Requirements.RealValueAttributeReader(this.cache, this, this.settings, this.loggerFactory),
                ["Requirements:RelationType"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Requirements.RelationTypeReader(this.cache, this, this.settings, this.loggerFactory),
                ["Requirements:Requirement"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Requirements.RequirementReader(this.cache, this, this.settings, this.loggerFactory),
                ["Requirements:RequirementType"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Requirements.RequirementTypeReader(this.cache, this, this.settings, this.loggerFactory),
                ["Requirements:StringValueAttribute"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Requirements.StringValueAttributeReader(this.cache, this, this.settings, this.loggerFactory),
                ["Requirements:TypesFolder"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Requirements.TypesFolderReader(this.cache, this, this.settings, this.loggerFactory),
                ["capellacommon:AbstractStateRealization"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Capellacommon.AbstractStateRealizationReader(this.cache, this, this.settings, this.loggerFactory),
                ["capellacommon:CapabilityRealizationInvolvement"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Capellacommon.CapabilityRealizationInvolvementReader(this.cache, this, this.settings, this.loggerFactory),
                ["capellacommon:ChangeEvent"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Capellacommon.ChangeEventReader(this.cache, this, this.settings, this.loggerFactory),
                ["capellacommon:ChoicePseudoState"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Capellacommon.ChoicePseudoStateReader(this.cache, this, this.settings, this.loggerFactory),
                ["capellacommon:DeepHistoryPseudoState"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Capellacommon.DeepHistoryPseudoStateReader(this.cache, this, this.settings, this.loggerFactory),
                ["capellacommon:EntryPointPseudoState"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Capellacommon.EntryPointPseudoStateReader(this.cache, this, this.settings, this.loggerFactory),
                ["capellacommon:ExitPointPseudoState"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Capellacommon.ExitPointPseudoStateReader(this.cache, this, this.settings, this.loggerFactory),
                ["capellacommon:FinalState"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Capellacommon.FinalStateReader(this.cache, this, this.settings, this.loggerFactory),
                ["capellacommon:ForkPseudoState"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Capellacommon.ForkPseudoStateReader(this.cache, this, this.settings, this.loggerFactory),
                ["capellacommon:GenericTrace"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Capellacommon.GenericTraceReader(this.cache, this, this.settings, this.loggerFactory),
                ["capellacommon:InitialPseudoState"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Capellacommon.InitialPseudoStateReader(this.cache, this, this.settings, this.loggerFactory),
                ["capellacommon:JoinPseudoState"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Capellacommon.JoinPseudoStateReader(this.cache, this, this.settings, this.loggerFactory),
                ["capellacommon:JustificationLink"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Capellacommon.JustificationLinkReader(this.cache, this, this.settings, this.loggerFactory),
                ["capellacommon:Mode"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Capellacommon.ModeReader(this.cache, this, this.settings, this.loggerFactory),
                ["capellacommon:Region"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Capellacommon.RegionReader(this.cache, this, this.settings, this.loggerFactory),
                ["capellacommon:ShallowHistoryPseudoState"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Capellacommon.ShallowHistoryPseudoStateReader(this.cache, this, this.settings, this.loggerFactory),
                ["capellacommon:State"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Capellacommon.StateReader(this.cache, this, this.settings, this.loggerFactory),
                ["capellacommon:StateEventRealization"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Capellacommon.StateEventRealizationReader(this.cache, this, this.settings, this.loggerFactory),
                ["capellacommon:StateMachine"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Capellacommon.StateMachineReader(this.cache, this, this.settings, this.loggerFactory),
                ["capellacommon:StateTransition"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Capellacommon.StateTransitionReader(this.cache, this, this.settings, this.loggerFactory),
                ["capellacommon:StateTransitionRealization"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Capellacommon.StateTransitionRealizationReader(this.cache, this, this.settings, this.loggerFactory),
                ["capellacommon:TerminatePseudoState"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Capellacommon.TerminatePseudoStateReader(this.cache, this, this.settings, this.loggerFactory),
                ["capellacommon:TimeEvent"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Capellacommon.TimeEventReader(this.cache, this, this.settings, this.loggerFactory),
                ["capellacommon:TransfoLink"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Capellacommon.TransfoLinkReader(this.cache, this, this.settings, this.loggerFactory),
                ["capellacore:BooleanPropertyValue"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Capellacore.BooleanPropertyValueReader(this.cache, this, this.settings, this.loggerFactory),
                ["capellacore:Constraint"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Capellacore.ConstraintReader(this.cache, this, this.settings, this.loggerFactory),
                ["capellacore:EnumerationPropertyLiteral"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Capellacore.EnumerationPropertyLiteralReader(this.cache, this, this.settings, this.loggerFactory),
                ["capellacore:EnumerationPropertyType"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Capellacore.EnumerationPropertyTypeReader(this.cache, this, this.settings, this.loggerFactory),
                ["capellacore:EnumerationPropertyValue"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Capellacore.EnumerationPropertyValueReader(this.cache, this, this.settings, this.loggerFactory),
                ["capellacore:FloatPropertyValue"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Capellacore.FloatPropertyValueReader(this.cache, this, this.settings, this.loggerFactory),
                ["capellacore:Generalization"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Capellacore.GeneralizationReader(this.cache, this, this.settings, this.loggerFactory),
                ["capellacore:IntegerPropertyValue"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Capellacore.IntegerPropertyValueReader(this.cache, this, this.settings, this.loggerFactory),
                ["capellacore:KeyValue"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Capellacore.KeyValueReader(this.cache, this, this.settings, this.loggerFactory),
                ["capellacore:NamingRule"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Capellacore.NamingRuleReader(this.cache, this, this.settings, this.loggerFactory),
                ["capellacore:PropertyValueGroup"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Capellacore.PropertyValueGroupReader(this.cache, this, this.settings, this.loggerFactory),
                ["capellacore:PropertyValuePkg"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Capellacore.PropertyValuePkgReader(this.cache, this, this.settings, this.loggerFactory),
                ["capellacore:ReuseLink"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Capellacore.ReuseLinkReader(this.cache, this, this.settings, this.loggerFactory),
                ["capellacore:StringPropertyValue"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Capellacore.StringPropertyValueReader(this.cache, this, this.settings, this.loggerFactory),
                ["capellamodeller:Folder"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Capellamodeller.FolderReader(this.cache, this, this.settings, this.loggerFactory),
                ["capellamodeller:Library"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Capellamodeller.LibraryReader(this.cache, this, this.settings, this.loggerFactory),
                ["capellamodeller:Project"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Capellamodeller.ProjectReader(this.cache, this, this.settings, this.loggerFactory),
                ["capellamodeller:SystemEngineering"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Capellamodeller.SystemEngineeringReader(this.cache, this, this.settings, this.loggerFactory),
                ["capellamodeller:SystemEngineeringPkg"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Capellamodeller.SystemEngineeringPkgReader(this.cache, this, this.settings, this.loggerFactory),
                ["communication:CommunicationLink"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Information.Communication.CommunicationLinkReader(this.cache, this, this.settings, this.loggerFactory),
                ["communication:Exception"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Information.Communication.ExceptionReader(this.cache, this, this.settings, this.loggerFactory),
                ["communication:Message"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Information.Communication.MessageReader(this.cache, this, this.settings, this.loggerFactory),
                ["communication:MessageReference"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Information.Communication.MessageReferenceReader(this.cache, this, this.settings, this.loggerFactory),
                ["communication:Signal"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Information.Communication.SignalReader(this.cache, this, this.settings, this.loggerFactory),
                ["communication:SignalInstance"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Information.Communication.SignalInstanceReader(this.cache, this, this.settings, this.loggerFactory),
                ["cs:ComponentRealization"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Cs.ComponentRealizationReader(this.cache, this, this.settings, this.loggerFactory),
                ["cs:ExchangeItemAllocation"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Cs.ExchangeItemAllocationReader(this.cache, this, this.settings, this.loggerFactory),
                ["cs:Interface"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Cs.InterfaceReader(this.cache, this, this.settings, this.loggerFactory),
                ["cs:InterfaceImplementation"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Cs.InterfaceImplementationReader(this.cache, this, this.settings, this.loggerFactory),
                ["cs:InterfacePkg"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Cs.InterfacePkgReader(this.cache, this, this.settings, this.loggerFactory),
                ["cs:InterfaceUse"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Cs.InterfaceUseReader(this.cache, this, this.settings, this.loggerFactory),
                ["cs:Part"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Cs.PartReader(this.cache, this, this.settings, this.loggerFactory),
                ["cs:PhysicalLink"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Cs.PhysicalLinkReader(this.cache, this, this.settings, this.loggerFactory),
                ["cs:PhysicalLinkCategory"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Cs.PhysicalLinkCategoryReader(this.cache, this, this.settings, this.loggerFactory),
                ["cs:PhysicalLinkEnd"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Cs.PhysicalLinkEndReader(this.cache, this, this.settings, this.loggerFactory),
                ["cs:PhysicalLinkRealization"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Cs.PhysicalLinkRealizationReader(this.cache, this, this.settings, this.loggerFactory),
                ["cs:PhysicalPath"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Cs.PhysicalPathReader(this.cache, this, this.settings, this.loggerFactory),
                ["cs:PhysicalPathInvolvement"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Cs.PhysicalPathInvolvementReader(this.cache, this, this.settings, this.loggerFactory),
                ["cs:PhysicalPathRealization"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Cs.PhysicalPathRealizationReader(this.cache, this, this.settings, this.loggerFactory),
                ["cs:PhysicalPathReference"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Cs.PhysicalPathReferenceReader(this.cache, this, this.settings, this.loggerFactory),
                ["cs:PhysicalPort"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Cs.PhysicalPortReader(this.cache, this, this.settings, this.loggerFactory),
                ["cs:PhysicalPortRealization"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Cs.PhysicalPortRealizationReader(this.cache, this, this.settings, this.loggerFactory),
                ["ctx:Capability"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Ctx.CapabilityReader(this.cache, this, this.settings, this.loggerFactory),
                ["ctx:CapabilityExploitation"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Ctx.CapabilityExploitationReader(this.cache, this, this.settings, this.loggerFactory),
                ["ctx:CapabilityInvolvement"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Ctx.CapabilityInvolvementReader(this.cache, this, this.settings, this.loggerFactory),
                ["ctx:CapabilityPkg"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Ctx.CapabilityPkgReader(this.cache, this, this.settings, this.loggerFactory),
                ["ctx:Mission"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Ctx.MissionReader(this.cache, this, this.settings, this.loggerFactory),
                ["ctx:MissionInvolvement"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Ctx.MissionInvolvementReader(this.cache, this, this.settings, this.loggerFactory),
                ["ctx:MissionPkg"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Ctx.MissionPkgReader(this.cache, this, this.settings, this.loggerFactory),
                ["ctx:OperationalAnalysisRealization"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Ctx.OperationalAnalysisRealizationReader(this.cache, this, this.settings, this.loggerFactory),
                ["ctx:SystemAnalysis"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Ctx.SystemAnalysisReader(this.cache, this, this.settings, this.loggerFactory),
                ["ctx:SystemCommunication"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Ctx.SystemCommunicationReader(this.cache, this, this.settings, this.loggerFactory),
                ["ctx:SystemCommunicationHook"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Ctx.SystemCommunicationHookReader(this.cache, this, this.settings, this.loggerFactory),
                ["ctx:SystemComponent"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Ctx.SystemComponentReader(this.cache, this, this.settings, this.loggerFactory),
                ["ctx:SystemComponentPkg"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Ctx.SystemComponentPkgReader(this.cache, this, this.settings, this.loggerFactory),
                ["ctx:SystemFunction"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Ctx.SystemFunctionReader(this.cache, this, this.settings, this.loggerFactory),
                ["ctx:SystemFunctionPkg"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Ctx.SystemFunctionPkgReader(this.cache, this, this.settings, this.loggerFactory),
                ["cybersecurity:CybersecurityConfiguration"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Cybersecurity.CybersecurityConfigurationReader(this.cache, this, this.settings, this.loggerFactory),
                ["cybersecurity:CybersecurityPkg"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Cybersecurity.CybersecurityPkgReader(this.cache, this, this.settings, this.loggerFactory),
                ["cybersecurity:EnterprisePrimaryAsset"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Cybersecurity.EnterprisePrimaryAssetReader(this.cache, this, this.settings, this.loggerFactory),
                ["cybersecurity:FunctionStorage"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Cybersecurity.FunctionStorageReader(this.cache, this, this.settings, this.loggerFactory),
                ["cybersecurity:FunctionalPrimaryAsset"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Cybersecurity.FunctionalPrimaryAssetReader(this.cache, this, this.settings, this.loggerFactory),
                ["cybersecurity:InformationPrimaryAsset"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Cybersecurity.InformationPrimaryAssetReader(this.cache, this, this.settings, this.loggerFactory),
                ["cybersecurity:PrimaryAssetMember"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Cybersecurity.PrimaryAssetMemberReader(this.cache, this, this.settings, this.loggerFactory),
                ["cybersecurity:PrimaryAssetStorage"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Cybersecurity.PrimaryAssetStorageReader(this.cache, this, this.settings, this.loggerFactory),
                ["cybersecurity:SecurityNeeds"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Cybersecurity.SecurityNeedsReader(this.cache, this, this.settings, this.loggerFactory),
                ["cybersecurity:Threat"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Cybersecurity.ThreatReader(this.cache, this, this.settings, this.loggerFactory),
                ["cybersecurity:ThreatApplication"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Cybersecurity.ThreatApplicationReader(this.cache, this, this.settings, this.loggerFactory),
                ["cybersecurity:ThreatInvolvement"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Cybersecurity.ThreatInvolvementReader(this.cache, this, this.settings, this.loggerFactory),
                ["cybersecurity:ThreatSourceUse"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Cybersecurity.ThreatSourceUseReader(this.cache, this, this.settings, this.loggerFactory),
                ["cybersecurity:TrustBoundaryStorage"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Cybersecurity.TrustBoundaryStorageReader(this.cache, this, this.settings, this.loggerFactory),
                ["datatype:BooleanType"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Information.Datatype.BooleanTypeReader(this.cache, this, this.settings, this.loggerFactory),
                ["datatype:Enumeration"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Information.Datatype.EnumerationReader(this.cache, this, this.settings, this.loggerFactory),
                ["datatype:NumericType"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Information.Datatype.NumericTypeReader(this.cache, this, this.settings, this.loggerFactory),
                ["datatype:PhysicalQuantity"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Information.Datatype.PhysicalQuantityReader(this.cache, this, this.settings, this.loggerFactory),
                ["datatype:StringType"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Information.Datatype.StringTypeReader(this.cache, this, this.settings, this.loggerFactory),
                ["datavalue:BinaryExpression"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Information.Datavalue.BinaryExpressionReader(this.cache, this, this.settings, this.loggerFactory),
                ["datavalue:BooleanReference"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Information.Datavalue.BooleanReferenceReader(this.cache, this, this.settings, this.loggerFactory),
                ["datavalue:ComplexValue"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Information.Datavalue.ComplexValueReader(this.cache, this, this.settings, this.loggerFactory),
                ["datavalue:ComplexValueReference"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Information.Datavalue.ComplexValueReferenceReader(this.cache, this, this.settings, this.loggerFactory),
                ["datavalue:EnumerationLiteral"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Information.Datavalue.EnumerationLiteralReader(this.cache, this, this.settings, this.loggerFactory),
                ["datavalue:EnumerationReference"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Information.Datavalue.EnumerationReferenceReader(this.cache, this, this.settings, this.loggerFactory),
                ["datavalue:LiteralBooleanValue"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Information.Datavalue.LiteralBooleanValueReader(this.cache, this, this.settings, this.loggerFactory),
                ["datavalue:LiteralNumericValue"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Information.Datavalue.LiteralNumericValueReader(this.cache, this, this.settings, this.loggerFactory),
                ["datavalue:LiteralStringValue"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Information.Datavalue.LiteralStringValueReader(this.cache, this, this.settings, this.loggerFactory),
                ["datavalue:NumericReference"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Information.Datavalue.NumericReferenceReader(this.cache, this, this.settings, this.loggerFactory),
                ["datavalue:OpaqueExpression"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Information.Datavalue.OpaqueExpressionReader(this.cache, this, this.settings, this.loggerFactory),
                ["datavalue:StringReference"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Information.Datavalue.StringReferenceReader(this.cache, this, this.settings, this.loggerFactory),
                ["datavalue:UnaryExpression"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Information.Datavalue.UnaryExpressionReader(this.cache, this, this.settings, this.loggerFactory),
                ["datavalue:ValuePart"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Information.Datavalue.ValuePartReader(this.cache, this, this.settings, this.loggerFactory),
                ["deployment:ComponentInstance"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Pa.Deployment.ComponentInstanceReader(this.cache, this, this.settings, this.loggerFactory),
                ["deployment:ConnectionInstance"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Pa.Deployment.ConnectionInstanceReader(this.cache, this, this.settings, this.loggerFactory),
                ["deployment:DeploymentAspect"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Pa.Deployment.DeploymentAspectReader(this.cache, this, this.settings, this.loggerFactory),
                ["deployment:DeploymentConfiguration"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Pa.Deployment.DeploymentConfigurationReader(this.cache, this, this.settings, this.loggerFactory),
                ["deployment:InstanceDeploymentLink"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Pa.Deployment.InstanceDeploymentLinkReader(this.cache, this, this.settings, this.loggerFactory),
                ["deployment:PartDeploymentLink"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Pa.Deployment.PartDeploymentLinkReader(this.cache, this, this.settings, this.loggerFactory),
                ["deployment:PortInstance"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Pa.Deployment.PortInstanceReader(this.cache, this, this.settings, this.loggerFactory),
                ["deployment:TypeDeploymentLink"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Pa.Deployment.TypeDeploymentLinkReader(this.cache, this, this.settings, this.loggerFactory),
                ["epbs:ConfigurationItem"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Epbs.ConfigurationItemReader(this.cache, this, this.settings, this.loggerFactory),
                ["epbs:ConfigurationItemPkg"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Epbs.ConfigurationItemPkgReader(this.cache, this, this.settings, this.loggerFactory),
                ["epbs:EPBSArchitecture"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Epbs.EPBSArchitectureReader(this.cache, this, this.settings, this.loggerFactory),
                ["epbs:EPBSArchitecturePkg"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Epbs.EPBSArchitecturePkgReader(this.cache, this, this.settings, this.loggerFactory),
                ["epbs:PhysicalArchitectureRealization"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Epbs.PhysicalArchitectureRealizationReader(this.cache, this, this.settings, this.loggerFactory),
                ["epbs:PhysicalArtifactRealization"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Epbs.PhysicalArtifactRealizationReader(this.cache, this, this.settings, this.loggerFactory),
                ["fa:ComponentExchange"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Fa.ComponentExchangeReader(this.cache, this, this.settings, this.loggerFactory),
                ["fa:ComponentExchangeAllocation"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Fa.ComponentExchangeAllocationReader(this.cache, this, this.settings, this.loggerFactory),
                ["fa:ComponentExchangeCategory"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Fa.ComponentExchangeCategoryReader(this.cache, this, this.settings, this.loggerFactory),
                ["fa:ComponentExchangeEnd"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Fa.ComponentExchangeEndReader(this.cache, this, this.settings, this.loggerFactory),
                ["fa:ComponentExchangeFunctionalExchangeAllocation"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Fa.ComponentExchangeFunctionalExchangeAllocationReader(this.cache, this, this.settings, this.loggerFactory),
                ["fa:ComponentExchangeRealization"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Fa.ComponentExchangeRealizationReader(this.cache, this, this.settings, this.loggerFactory),
                ["fa:ComponentFunctionalAllocation"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Fa.ComponentFunctionalAllocationReader(this.cache, this, this.settings, this.loggerFactory),
                ["fa:ComponentPort"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Fa.ComponentPortReader(this.cache, this, this.settings, this.loggerFactory),
                ["fa:ComponentPortAllocation"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Fa.ComponentPortAllocationReader(this.cache, this, this.settings, this.loggerFactory),
                ["fa:ComponentPortAllocationEnd"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Fa.ComponentPortAllocationEndReader(this.cache, this, this.settings, this.loggerFactory),
                ["fa:ControlNode"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Fa.ControlNodeReader(this.cache, this, this.settings, this.loggerFactory),
                ["fa:ExchangeCategory"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Fa.ExchangeCategoryReader(this.cache, this, this.settings, this.loggerFactory),
                ["fa:ExchangeContainment"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Fa.ExchangeContainmentReader(this.cache, this, this.settings, this.loggerFactory),
                ["fa:ExchangeLink"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Fa.ExchangeLinkReader(this.cache, this, this.settings, this.loggerFactory),
                ["fa:FunctionInputPort"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Fa.FunctionInputPortReader(this.cache, this, this.settings, this.loggerFactory),
                ["fa:FunctionOutputPort"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Fa.FunctionOutputPortReader(this.cache, this, this.settings, this.loggerFactory),
                ["fa:FunctionRealization"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Fa.FunctionRealizationReader(this.cache, this, this.settings, this.loggerFactory),
                ["fa:FunctionSpecification"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Fa.FunctionSpecificationReader(this.cache, this, this.settings, this.loggerFactory),
                ["fa:FunctionalChain"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Fa.FunctionalChainReader(this.cache, this, this.settings, this.loggerFactory),
                ["fa:FunctionalChainInvolvementFunction"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Fa.FunctionalChainInvolvementFunctionReader(this.cache, this, this.settings, this.loggerFactory),
                ["fa:FunctionalChainInvolvementLink"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Fa.FunctionalChainInvolvementLinkReader(this.cache, this, this.settings, this.loggerFactory),
                ["fa:FunctionalChainRealization"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Fa.FunctionalChainRealizationReader(this.cache, this, this.settings, this.loggerFactory),
                ["fa:FunctionalChainReference"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Fa.FunctionalChainReferenceReader(this.cache, this, this.settings, this.loggerFactory),
                ["fa:FunctionalExchange"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Fa.FunctionalExchangeReader(this.cache, this, this.settings, this.loggerFactory),
                ["fa:FunctionalExchangeRealization"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Fa.FunctionalExchangeRealizationReader(this.cache, this, this.settings, this.loggerFactory),
                ["fa:FunctionalExchangeSpecification"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Fa.FunctionalExchangeSpecificationReader(this.cache, this, this.settings, this.loggerFactory),
                ["fa:SequenceLink"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Fa.SequenceLinkReader(this.cache, this, this.settings, this.loggerFactory),
                ["information:Association"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Information.AssociationReader(this.cache, this, this.settings, this.loggerFactory),
                ["information:Class"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Information.ClassReader(this.cache, this, this.settings, this.loggerFactory),
                ["information:Collection"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Information.CollectionReader(this.cache, this, this.settings, this.loggerFactory),
                ["information:CollectionValue"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Information.CollectionValueReader(this.cache, this, this.settings, this.loggerFactory),
                ["information:CollectionValueReference"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Information.CollectionValueReferenceReader(this.cache, this, this.settings, this.loggerFactory),
                ["information:DataPkg"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Information.DataPkgReader(this.cache, this, this.settings, this.loggerFactory),
                ["information:DomainElement"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Information.DomainElementReader(this.cache, this, this.settings, this.loggerFactory),
                ["information:ExchangeItem"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Information.ExchangeItemReader(this.cache, this, this.settings, this.loggerFactory),
                ["information:ExchangeItemElement"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Information.ExchangeItemElementReader(this.cache, this, this.settings, this.loggerFactory),
                ["information:ExchangeItemInstance"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Information.ExchangeItemInstanceReader(this.cache, this, this.settings, this.loggerFactory),
                ["information:ExchangeItemRealization"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Information.ExchangeItemRealizationReader(this.cache, this, this.settings, this.loggerFactory),
                ["information:InformationRealization"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Information.InformationRealizationReader(this.cache, this, this.settings, this.loggerFactory),
                ["information:KeyPart"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Information.KeyPartReader(this.cache, this, this.settings, this.loggerFactory),
                ["information:OperationAllocation"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Information.OperationAllocationReader(this.cache, this, this.settings, this.loggerFactory),
                ["information:Parameter"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Information.ParameterReader(this.cache, this, this.settings, this.loggerFactory),
                ["information:PortAllocation"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Information.PortAllocationReader(this.cache, this, this.settings, this.loggerFactory),
                ["information:PortRealization"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Information.PortRealizationReader(this.cache, this, this.settings, this.loggerFactory),
                ["information:Property"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Information.PropertyReader(this.cache, this, this.settings, this.loggerFactory),
                ["information:Service"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Information.ServiceReader(this.cache, this, this.settings, this.loggerFactory),
                ["information:Union"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Information.UnionReader(this.cache, this, this.settings, this.loggerFactory),
                ["information:UnionProperty"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Information.UnionPropertyReader(this.cache, this, this.settings, this.loggerFactory),
                ["information:Unit"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Information.UnitReader(this.cache, this, this.settings, this.loggerFactory),
                ["interaction:AbstractCapabilityExtend"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Interaction.AbstractCapabilityExtendReader(this.cache, this, this.settings, this.loggerFactory),
                ["interaction:AbstractCapabilityExtensionPoint"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Interaction.AbstractCapabilityExtensionPointReader(this.cache, this, this.settings, this.loggerFactory),
                ["interaction:AbstractCapabilityGeneralization"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Interaction.AbstractCapabilityGeneralizationReader(this.cache, this, this.settings, this.loggerFactory),
                ["interaction:AbstractCapabilityInclude"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Interaction.AbstractCapabilityIncludeReader(this.cache, this, this.settings, this.loggerFactory),
                ["interaction:AbstractCapabilityRealization"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Interaction.AbstractCapabilityRealizationReader(this.cache, this, this.settings, this.loggerFactory),
                ["interaction:AbstractFunctionAbstractCapabilityInvolvement"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Interaction.AbstractFunctionAbstractCapabilityInvolvementReader(this.cache, this, this.settings, this.loggerFactory),
                ["interaction:ArmTimerEvent"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Interaction.ArmTimerEventReader(this.cache, this, this.settings, this.loggerFactory),
                ["interaction:CancelTimerEvent"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Interaction.CancelTimerEventReader(this.cache, this, this.settings, this.loggerFactory),
                ["interaction:CombinedFragment"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Interaction.CombinedFragmentReader(this.cache, this, this.settings, this.loggerFactory),
                ["interaction:ConstraintDuration"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Interaction.ConstraintDurationReader(this.cache, this, this.settings, this.loggerFactory),
                ["interaction:CreationEvent"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Interaction.CreationEventReader(this.cache, this, this.settings, this.loggerFactory),
                ["interaction:DestructionEvent"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Interaction.DestructionEventReader(this.cache, this, this.settings, this.loggerFactory),
                ["interaction:EventReceiptOperation"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Interaction.EventReceiptOperationReader(this.cache, this, this.settings, this.loggerFactory),
                ["interaction:EventSentOperation"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Interaction.EventSentOperationReader(this.cache, this, this.settings, this.loggerFactory),
                ["interaction:Execution"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Interaction.ExecutionReader(this.cache, this, this.settings, this.loggerFactory),
                ["interaction:ExecutionEnd"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Interaction.ExecutionEndReader(this.cache, this, this.settings, this.loggerFactory),
                ["interaction:ExecutionEvent"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Interaction.ExecutionEventReader(this.cache, this, this.settings, this.loggerFactory),
                ["interaction:FragmentEnd"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Interaction.FragmentEndReader(this.cache, this, this.settings, this.loggerFactory),
                ["interaction:FunctionalChainAbstractCapabilityInvolvement"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Interaction.FunctionalChainAbstractCapabilityInvolvementReader(this.cache, this, this.settings, this.loggerFactory),
                ["interaction:Gate"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Interaction.GateReader(this.cache, this, this.settings, this.loggerFactory),
                ["interaction:InstanceRole"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Interaction.InstanceRoleReader(this.cache, this, this.settings, this.loggerFactory),
                ["interaction:InteractionOperand"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Interaction.InteractionOperandReader(this.cache, this, this.settings, this.loggerFactory),
                ["interaction:InteractionState"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Interaction.InteractionStateReader(this.cache, this, this.settings, this.loggerFactory),
                ["interaction:InteractionUse"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Interaction.InteractionUseReader(this.cache, this, this.settings, this.loggerFactory),
                ["interaction:MergeLink"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Interaction.MergeLinkReader(this.cache, this, this.settings, this.loggerFactory),
                ["interaction:MessageEnd"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Interaction.MessageEndReader(this.cache, this, this.settings, this.loggerFactory),
                ["interaction:RefinementLink"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Interaction.RefinementLinkReader(this.cache, this, this.settings, this.loggerFactory),
                ["interaction:Scenario"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Interaction.ScenarioReader(this.cache, this, this.settings, this.loggerFactory),
                ["interaction:ScenarioRealization"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Interaction.ScenarioRealizationReader(this.cache, this, this.settings, this.loggerFactory),
                ["interaction:SequenceMessage"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Interaction.SequenceMessageReader(this.cache, this, this.settings, this.loggerFactory),
                ["interaction:SequenceMessageValuation"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Interaction.SequenceMessageValuationReader(this.cache, this, this.settings, this.loggerFactory),
                ["interaction:StateFragment"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Interaction.StateFragmentReader(this.cache, this, this.settings, this.loggerFactory),
                ["la:CapabilityRealization"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.La.CapabilityRealizationReader(this.cache, this, this.settings, this.loggerFactory),
                ["la:CapabilityRealizationPkg"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.La.CapabilityRealizationPkgReader(this.cache, this, this.settings, this.loggerFactory),
                ["la:ContextInterfaceRealization"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.La.ContextInterfaceRealizationReader(this.cache, this, this.settings, this.loggerFactory),
                ["la:LogicalArchitecture"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.La.LogicalArchitectureReader(this.cache, this, this.settings, this.loggerFactory),
                ["la:LogicalArchitecturePkg"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.La.LogicalArchitecturePkgReader(this.cache, this, this.settings, this.loggerFactory),
                ["la:LogicalComponent"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.La.LogicalComponentReader(this.cache, this, this.settings, this.loggerFactory),
                ["la:LogicalComponentPkg"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.La.LogicalComponentPkgReader(this.cache, this, this.settings, this.loggerFactory),
                ["la:LogicalFunction"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.La.LogicalFunctionReader(this.cache, this, this.settings, this.loggerFactory),
                ["la:LogicalFunctionPkg"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.La.LogicalFunctionPkgReader(this.cache, this, this.settings, this.loggerFactory),
                ["la:SystemAnalysisRealization"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.La.SystemAnalysisRealizationReader(this.cache, this, this.settings, this.loggerFactory),
                ["libraries:LibraryReference"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Libraries.LibraryReferenceReader(this.cache, this, this.settings, this.loggerFactory),
                ["libraries:ModelInformation"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Libraries.ModelInformationReader(this.cache, this, this.settings, this.loggerFactory),
                ["libraries:ModelVersion"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Libraries.ModelVersionReader(this.cache, this, this.settings, this.loggerFactory),
                ["mass:Mass"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Mass.MassReader(this.cache, this, this.settings, this.loggerFactory),
                ["mass:PartMass"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Mass.PartMassReader(this.cache, this, this.settings, this.loggerFactory),
                ["oa:ActivityAllocation"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Oa.ActivityAllocationReader(this.cache, this, this.settings, this.loggerFactory),
                ["oa:CapabilityConfiguration"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Oa.CapabilityConfigurationReader(this.cache, this, this.settings, this.loggerFactory),
                ["oa:CommunicationMean"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Oa.CommunicationMeanReader(this.cache, this, this.settings, this.loggerFactory),
                ["oa:CommunityOfInterest"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Oa.CommunityOfInterestReader(this.cache, this, this.settings, this.loggerFactory),
                ["oa:CommunityOfInterestComposition"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Oa.CommunityOfInterestCompositionReader(this.cache, this, this.settings, this.loggerFactory),
                ["oa:Concept"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Oa.ConceptReader(this.cache, this, this.settings, this.loggerFactory),
                ["oa:ConceptCompliance"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Oa.ConceptComplianceReader(this.cache, this, this.settings, this.loggerFactory),
                ["oa:ConceptPkg"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Oa.ConceptPkgReader(this.cache, this, this.settings, this.loggerFactory),
                ["oa:Entity"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Oa.EntityReader(this.cache, this, this.settings, this.loggerFactory),
                ["oa:EntityOperationalCapabilityInvolvement"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Oa.EntityOperationalCapabilityInvolvementReader(this.cache, this, this.settings, this.loggerFactory),
                ["oa:EntityPkg"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Oa.EntityPkgReader(this.cache, this, this.settings, this.loggerFactory),
                ["oa:ItemInConcept"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Oa.ItemInConceptReader(this.cache, this, this.settings, this.loggerFactory),
                ["oa:Location"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Oa.LocationReader(this.cache, this, this.settings, this.loggerFactory),
                ["oa:OperationalActivity"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Oa.OperationalActivityReader(this.cache, this, this.settings, this.loggerFactory),
                ["oa:OperationalActivityPkg"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Oa.OperationalActivityPkgReader(this.cache, this, this.settings, this.loggerFactory),
                ["oa:OperationalAnalysis"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Oa.OperationalAnalysisReader(this.cache, this, this.settings, this.loggerFactory),
                ["oa:OperationalCapability"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Oa.OperationalCapabilityReader(this.cache, this, this.settings, this.loggerFactory),
                ["oa:OperationalCapabilityPkg"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Oa.OperationalCapabilityPkgReader(this.cache, this, this.settings, this.loggerFactory),
                ["oa:OperationalProcess"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Oa.OperationalProcessReader(this.cache, this, this.settings, this.loggerFactory),
                ["oa:OrganisationalUnit"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Oa.OrganisationalUnitReader(this.cache, this, this.settings, this.loggerFactory),
                ["oa:OrganisationalUnitComposition"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Oa.OrganisationalUnitCompositionReader(this.cache, this, this.settings, this.loggerFactory),
                ["oa:Role"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Oa.RoleReader(this.cache, this, this.settings, this.loggerFactory),
                ["oa:RoleAllocation"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Oa.RoleAllocationReader(this.cache, this, this.settings, this.loggerFactory),
                ["oa:RoleAssemblyUsage"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Oa.RoleAssemblyUsageReader(this.cache, this, this.settings, this.loggerFactory),
                ["oa:RolePkg"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Oa.RolePkgReader(this.cache, this, this.settings, this.loggerFactory),
                ["oa:Swimlane"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Oa.SwimlaneReader(this.cache, this, this.settings, this.loggerFactory),
                ["pa:LogicalArchitectureRealization"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Pa.LogicalArchitectureRealizationReader(this.cache, this, this.settings, this.loggerFactory),
                ["pa:LogicalInterfaceRealization"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Pa.LogicalInterfaceRealizationReader(this.cache, this, this.settings, this.loggerFactory),
                ["pa:PhysicalArchitecture"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Pa.PhysicalArchitectureReader(this.cache, this, this.settings, this.loggerFactory),
                ["pa:PhysicalArchitecturePkg"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Pa.PhysicalArchitecturePkgReader(this.cache, this, this.settings, this.loggerFactory),
                ["pa:PhysicalComponent"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Pa.PhysicalComponentReader(this.cache, this, this.settings, this.loggerFactory),
                ["pa:PhysicalComponentPkg"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Pa.PhysicalComponentPkgReader(this.cache, this, this.settings, this.loggerFactory),
                ["pa:PhysicalFunction"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Pa.PhysicalFunctionReader(this.cache, this, this.settings, this.loggerFactory),
                ["pa:PhysicalFunctionPkg"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Pa.PhysicalFunctionPkgReader(this.cache, this, this.settings, this.loggerFactory),
                ["pa:PhysicalNode"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Pa.PhysicalNodeReader(this.cache, this, this.settings, this.loggerFactory),
                ["re:CatalogElement"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Re.CatalogElementReader(this.cache, this, this.settings, this.loggerFactory),
                ["re:CatalogElementLink"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Re.CatalogElementLinkReader(this.cache, this, this.settings, this.loggerFactory),
                ["re:CatalogElementPkg"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Re.CatalogElementPkgReader(this.cache, this, this.settings, this.loggerFactory),
                ["re:CompliancyDefinition"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Re.CompliancyDefinitionReader(this.cache, this, this.settings, this.loggerFactory),
                ["re:CompliancyDefinitionPkg"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Re.CompliancyDefinitionPkgReader(this.cache, this, this.settings, this.loggerFactory),
                ["re:GroupingElementPkg"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Re.GroupingElementPkgReader(this.cache, this, this.settings, this.loggerFactory),
                ["re:RecCatalog"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Re.RecCatalogReader(this.cache, this, this.settings, this.loggerFactory),
                ["requirement:RequirementsPkg"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Requirement.RequirementsPkgReader(this.cache, this, this.settings, this.loggerFactory),
                ["requirement:RequirementsTrace"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Requirement.RequirementsTraceReader(this.cache, this, this.settings, this.loggerFactory),
                ["requirement:SystemFunctionalInterfaceRequirement"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Requirement.SystemFunctionalInterfaceRequirementReader(this.cache, this, this.settings, this.loggerFactory),
                ["requirement:SystemFunctionalRequirement"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Requirement.SystemFunctionalRequirementReader(this.cache, this, this.settings, this.loggerFactory),
                ["requirement:SystemNonFunctionalInterfaceRequirement"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Requirement.SystemNonFunctionalInterfaceRequirementReader(this.cache, this, this.settings, this.loggerFactory),
                ["requirement:SystemNonFunctionalRequirement"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Requirement.SystemNonFunctionalRequirementReader(this.cache, this, this.settings, this.loggerFactory),
                ["requirement:SystemUserRequirement"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Requirement.SystemUserRequirementReader(this.cache, this, this.settings, this.loggerFactory),
                ["sharedmodel:GenericPkg"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Sharedmodel.GenericPkgReader(this.cache, this, this.settings, this.loggerFactory),
                ["sharedmodel:SharedPkg"] = () => new Auriga.Xmi.Model.AutoGenXmiReaders.Sharedmodel.SharedPkgReader(this.cache, this, this.settings, this.loggerFactory),
            };

            // EMF serializes an EMap<String, String>-typed feature inline as ecore:EStringToStringMapEntry
            // child elements carrying key / value attributes (e.g. a Sirius DAnnotation's details). The
            // built-in Ecore map-entry type belongs to no vendored metamodel package, so its type key is
            // routed to the shared runtime reader and its namespace registered here rather than generated.
            this.readerFactories[EcoreMapEntryTypeKey] = () => new EStringToStringMapEntryReader(this.cache, this, this.settings, this.loggerFactory);

            // EMF serializes an EAnnotation-typed feature inline as an ecore:EAnnotation element carrying a
            // source attribute and details map entries. Capella add-ons use it as an extension point (e.g.
            // the Requirements viewpoint's queries under a DAnalysisCustomData), so it appears as the
            // payload of a feature whose declared type is resolved from xsi:type. Like the map-entry type
            // it belongs to no vendored metamodel package, so it is routed to the shared runtime reader.
            this.readerFactories[EcoreAnnotationTypeKey] = () => new EAnnotationReader(this.cache, this, this.settings, this.loggerFactory);

            this.namespaceResolver.RegisterNamespace(EcoreNamespaceUri, "ecore");
        }

        /// <summary>
        /// Registers a document-level <c>xmlns</c> prefix-to-URI binding so an <c>xsi:type</c> prefix can
        /// be resolved for every element of the document, whatever reader the element is read with.
        /// </summary>
        /// <param name="prefix">the namespace prefix</param>
        /// <param name="namespaceUri">the namespace URI it is bound to</param>
        public void RegisterNamespace(string prefix, string namespaceUri)
        {
            this.prefixToNamespace[prefix] = namespaceUri;
        }

        /// <summary>
        /// Whether a reader is registered for the supplied package-qualified type key
        /// (<c>package:TypeName</c>) — used by a composite facade to route a type key to the metamodel
        /// facade that owns it.
        /// </summary>
        /// <param name="typeKey">the package-qualified type key (<c>package:TypeName</c>)</param>
        /// <returns>true when this facade can read the type</returns>
        public bool CanRead(string typeKey)
        {
            return this.readerFactories.ContainsKey(typeKey);
        }

        /// <summary>
        /// Reads the element at the cursor of <paramref name="xmlReader"/> into a typed
        /// <see cref="IAurigaElement"/>, recursing into contained elements. The reader is left on the end
        /// tag of the element, or on the element itself when it is empty.
        /// </summary>
        /// <param name="xmlReader">the reader positioned on the element to read</param>
        /// <param name="documentName">the document being read, relative to the model's main file</param>
        /// <param name="namespaceUri">the namespace URI in scope for the document being read</param>
        /// <param name="explicitTypeKey">
        /// the package-qualified type key (<c>package:TypeName</c>) to use instead of the element's
        /// <c>xsi:type</c>, or <c>null</c> to resolve the type from <c>xsi:type</c>
        /// </param>
        /// <returns>the instantiated, populated element</returns>
        /// <exception cref="InsufficientExecutionStackException">
        /// the document nests its elements too deep for the stack of the current thread
        /// </exception>
        public IAurigaElement QueryElement(XmlReader xmlReader, string documentName, string namespaceUri, string explicitTypeKey = null)
        {
            return this.CreateReader(xmlReader, documentName, explicitTypeKey).Read(xmlReader, documentName, namespaceUri);
        }

        /// <summary>
        /// Reads the element at the cursor of <paramref name="xmlReader"/> as
        /// <see cref="QueryElement(XmlReader, string, string, string)"/> does, asynchronously.
        /// </summary>
        /// <param name="xmlReader">the reader positioned on the element to read, created with <see cref="XmlReaderSettings.Async"/></param>
        /// <param name="documentName">the document being read, relative to the model's main file</param>
        /// <param name="namespaceUri">the namespace URI in scope for the document being read</param>
        /// <param name="explicitTypeKey">
        /// the package-qualified type key (<c>package:TypeName</c>) to use instead of the element's
        /// <c>xsi:type</c>, or <c>null</c> to resolve the type from <c>xsi:type</c>
        /// </param>
        /// <param name="cancellationToken">the token that cancels the read</param>
        /// <returns>a task that completes with the instantiated, populated element</returns>
        /// <exception cref="InsufficientExecutionStackException">
        /// the document nests its elements too deep for the stack of the current thread, or more than 1000 levels
        /// </exception>
        public Task<IAurigaElement> QueryElementAsync(XmlReader xmlReader, string documentName, string namespaceUri, string explicitTypeKey = null, CancellationToken cancellationToken = default)
        {
            if (xmlReader.Depth > MaximumAsyncDepth)
            {
                throw CreateNestedTooDeepException(xmlReader, documentName);
            }

            var reader = (IXmiElementAsyncReader)this.CreateReader(xmlReader, documentName, explicitTypeKey);

            return reader.ReadAsync(xmlReader, documentName, namespaceUri, cancellationToken);
        }

        /// <summary>
        /// Creates the reader for the element at the cursor.
        /// </summary>
        /// <param name="xmlReader">the reader positioned on the element to read</param>
        /// <param name="documentName">the document being read, relative to the model's main file</param>
        /// <param name="explicitTypeKey">the type key of the element, or <c>null</c> to resolve it from <c>xsi:type</c></param>
        /// <returns>the reader for the type of the element</returns>
        private IXmiElementReader<IAurigaElement> CreateReader(XmlReader xmlReader, string documentName, string explicitTypeKey)
        {
            var typeKey = explicitTypeKey ?? this.ResolveTypeKey(xmlReader);

            if (!this.readerFactories.TryGetValue(typeKey, out var factory))
            {
                throw new InvalidOperationException($"No XMI reader is registered for the type '{typeKey}'.");
            }

            // A contained element is read by a nested call, so the stack of the current thread limits how deep
            // a document can nest its elements.
            if (!RuntimeHelpers.TryEnsureSufficientExecutionStack())
            {
                throw CreateNestedTooDeepException(xmlReader, documentName);
            }

            return factory();
        }

        /// <summary>
        /// Creates the exception for a document that nests its elements too deep.
        /// </summary>
        /// <param name="xmlReader">the reader positioned on the element that is too deep</param>
        /// <param name="documentName">the document being read</param>
        /// <returns>the exception to throw</returns>
        private static InsufficientExecutionStackException CreateNestedTooDeepException(XmlReader xmlReader, string documentName)
        {
            var lineInfo = xmlReader as IXmlLineInfo;

            return new InsufficientExecutionStackException($"The document '{documentName}' nests its elements too deep to be read on the current thread: depth {xmlReader.Depth} at line {lineInfo?.LineNumber ?? -1}:{lineInfo?.LinePosition ?? -1}.");
        }

        /// <summary>
        /// Resolves the package-qualified type key (<c>package:TypeName</c>) of the element at the cursor
        /// from its type attribute: the prefix is mapped to a namespace URI (via the registered document
        /// namespaces, falling back to <see cref="XmlReader.LookupNamespace"/>) and that URI to its Ecore
        /// package. The type is read from <c>xsi:type</c> (as Capella serializes it) or, failing that,
        /// <c>xmi:type</c> (as Sirius serializes it) — EMF treats the two as interchangeable.
        /// </summary>
        /// <param name="xmlReader">the reader positioned on the element</param>
        /// <returns>the package-qualified type key</returns>
        /// <exception cref="InvalidDataException">
        /// the element carries no type attribute, or its prefix cannot be resolved to a known package
        /// </exception>
        public string ResolveTypeKey(XmlReader xmlReader)
        {
            var xsiType = xmlReader.GetAttribute("type", XsiNamespace) ?? xmlReader.GetAttribute("type", XmiNamespace);
            if (string.IsNullOrEmpty(xsiType))
            {
                throw new InvalidDataException("A contained element does not carry an xsi:type or xmi:type attribute.");
            }

            var separator = xsiType.IndexOf(':');
            var prefix = separator >= 0 ? xsiType.Substring(0, separator) : string.Empty;
            var typeName = separator >= 0 ? xsiType.Substring(separator + 1) : xsiType;

            if (!this.prefixToNamespace.TryGetValue(prefix, out var namespaceUri))
            {
                namespaceUri = xmlReader.LookupNamespace(prefix);
            }

            if (namespaceUri == null || !this.namespaceResolver.TryResolvePackage(namespaceUri, out var package))
            {
                throw new InvalidDataException($"Cannot resolve the type '{xsiType}' to a known package.");
            }

            return $"{package}:{typeName}";
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
