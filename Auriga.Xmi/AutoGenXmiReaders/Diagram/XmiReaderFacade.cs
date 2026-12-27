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

namespace Auriga.Xmi.Diagram.AutoGenXmiReaders
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Runtime.CompilerServices;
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

        private readonly IXmiElementCache cache;

        private readonly INamespaceResolver namespaceResolver;

        private readonly IXmiReaderSettings settings;

        private readonly ILoggerFactory loggerFactory;

        private readonly Dictionary<string, string> prefixToNamespace = new Dictionary<string, string>(StringComparer.Ordinal);

        private readonly Dictionary<string, Func<XmlReader, string, string, IAurigaElement>> readerFactories;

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
            this.readerFactories = new Dictionary<string, Func<XmlReader, string, string, IAurigaElement>>(StringComparer.Ordinal)
            {
                ["audit:TemplateInformationSection"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Audit.TemplateInformationSectionReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["concern:ConcernDescription"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Concern.ConcernDescriptionReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["concern:ConcernSet"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Concern.ConcernSetReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["description:AdditionalLayer"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.AdditionalLayerReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["description:AnnotationEntry"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.AnnotationEntryReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["description:BackgroundConditionalStyle"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Table.Description.BackgroundConditionalStyleReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["description:BackgroundStyleDescription"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Table.Description.BackgroundStyleDescriptionReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["description:BasicMessageMapping"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Description.BasicMessageMappingReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["description:BooleanLayoutOption"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.BooleanLayoutOptionReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["description:CellEditorTool"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Table.Description.CellEditorToolReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["description:CellUpdater"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Table.Description.CellUpdaterReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["description:ColorStep"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.ColorStepReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["description:ColumnMapping"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Table.Description.ColumnMappingReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["description:CombinedFragmentMapping"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Description.CombinedFragmentMappingReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["description:CompositeLayout"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.CompositeLayoutReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["description:ComputedColor"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.ComputedColorReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["description:ConditionalContainerStyleDescription"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.ConditionalContainerStyleDescriptionReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["description:ConditionalEdgeStyleDescription"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.ConditionalEdgeStyleDescriptionReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["description:ConditionalNodeStyleDescription"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.ConditionalNodeStyleDescriptionReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["description:ContainerMapping"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.ContainerMappingReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["description:ContainerMappingImport"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.ContainerMappingImportReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["description:CoveredLifelinesVariable"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Description.CoveredLifelinesVariableReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["description:CreateCellTool"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Table.Description.CreateCellToolReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["description:CreateColumnTool"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Table.Description.CreateColumnToolReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["description:CreateCrossColumnTool"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Table.Description.CreateCrossColumnToolReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["description:CreateLineTool"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Table.Description.CreateLineToolReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["description:CreationMessageMapping"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Description.CreationMessageMappingReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["description:CrossTableDescription"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Table.Description.CrossTableDescriptionReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["description:CustomLayoutConfiguration"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.CustomLayoutConfigurationReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["description:Customization"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.CustomizationReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["description:DAnnotation"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.DAnnotationReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["description:DAnnotationEntry"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.DAnnotationEntryReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["description:DecorationDescriptionsSet"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.DecorationDescriptionsSetReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["description:DeleteColumnTool"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Table.Description.DeleteColumnToolReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["description:DeleteLineTool"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Table.Description.DeleteLineToolReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["description:DestructionMessageMapping"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Description.DestructionMessageMappingReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["description:DiagramDescription"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.DiagramDescriptionReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["description:DiagramExtensionDescription"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.DiagramExtensionDescriptionReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["description:DiagramImportDescription"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.DiagramImportDescriptionReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["description:DoubleLayoutOption"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.DoubleLayoutOptionReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["description:EAttributeCustomization"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.EAttributeCustomizationReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["description:EReferenceCustomization"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.EReferenceCustomizationReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["description:EdgeMapping"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.EdgeMappingReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["description:EdgeMappingImport"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.EdgeMappingImportReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["description:EditionTableDescription"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Table.Description.EditionTableDescriptionReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["description:ElementColumnMapping"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Table.Description.ElementColumnMappingReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["description:EndOfLifeMapping"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Description.EndOfLifeMappingReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["description:EnumLayoutOption"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.EnumLayoutOptionReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["description:EnumLayoutValue"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.EnumLayoutValueReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["description:EnumSetLayoutOption"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.EnumSetLayoutOptionReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["description:Environment"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.EnvironmentReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["description:ExecutionMapping"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Description.ExecutionMappingReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["description:FeatureColumnMapping"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Table.Description.FeatureColumnMappingReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["description:FixedColor"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.FixedColorReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["description:ForegroundConditionalStyle"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Table.Description.ForegroundConditionalStyleReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["description:ForegroundStyleDescription"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Table.Description.ForegroundStyleDescriptionReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["description:GateMapping"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Description.GateMappingReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["description:GenericDecorationDescription"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.GenericDecorationDescriptionReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["description:Group"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.GroupReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["description:IdentifiedElement"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.IdentifiedElementReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["description:InstanceRoleMapping"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Description.InstanceRoleMappingReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["description:IntegerLayoutOption"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.IntegerLayoutOptionReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["description:InteractionContainerMapping"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Description.InteractionContainerMappingReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["description:InteractionUseMapping"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Description.InteractionUseMappingReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["description:InterpolatedColor"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.InterpolatedColorReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["description:IntersectionMapping"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Table.Description.IntersectionMappingReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["description:JavaExtension"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.JavaExtensionReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["description:LabelEditTool"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Table.Description.LabelEditToolReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["description:Layer"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.LayerReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["description:LineMapping"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Table.Description.LineMappingReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["description:MappingBasedDecoration"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.MappingBasedDecorationReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["description:MessageEndVariable"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Description.MessageEndVariableReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["description:MetamodelExtensionSetting"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.MetamodelExtensionSettingReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["description:NodeMapping"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.NodeMappingReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["description:NodeMappingImport"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.NodeMappingImportReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["description:ObservationPointMapping"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Description.ObservationPointMappingReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["description:OperandMapping"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Description.OperandMappingReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["description:OrderedTreeLayout"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.OrderedTreeLayoutReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["description:ReturnMessageMapping"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Description.ReturnMessageMappingReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["description:SemanticBasedDecoration"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.SemanticBasedDecorationReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["description:SequenceDiagramDescription"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Description.SequenceDiagramDescriptionReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["description:StateMapping"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Description.StateMappingReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["description:StringLayoutOption"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.StringLayoutOptionReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["description:SystemColor"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.SystemColorReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["description:SytemColorsPalette"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.SytemColorsPaletteReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["description:TableCreationDescription"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Table.Description.TableCreationDescriptionReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["description:TableMapping"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Table.Description.TableMappingReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["description:TableNavigationDescription"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Table.Description.TableNavigationDescriptionReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["description:TableTool"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Table.Description.TableToolReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["description:TableVariable"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Table.Description.TableVariableReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["description:TypedVariable"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.TypedVariableReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["description:UserColorsPalette"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.UserColorsPaletteReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["description:UserFixedColor"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.UserFixedColorReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["description:VSMElementCustomization"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.VSMElementCustomizationReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["description:VSMElementCustomizationReuse"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.VSMElementCustomizationReuseReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["description:Viewpoint"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.ViewpointReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["diagram:AbsoluteBoundsFilter"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.AbsoluteBoundsFilterReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["diagram:AppliedCompositeFilters"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.AppliedCompositeFiltersReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["diagram:BeginLabelStyle"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.BeginLabelStyleReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["diagram:BorderedStyle"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.BorderedStyleReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["diagram:BracketEdgeStyle"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.BracketEdgeStyleReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["diagram:BundledImage"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.BundledImageReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["diagram:CenterLabelStyle"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.CenterLabelStyleReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["diagram:CollapseFilter"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.CollapseFilterReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["diagram:ComputedStyleDescriptionRegistry"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.ComputedStyleDescriptionRegistryReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["diagram:CustomStyle"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.CustomStyleReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["diagram:DDiagram"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.DDiagramReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["diagram:DEdge"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.DEdgeReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["diagram:DNode"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.DNodeReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["diagram:DNodeContainer"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.DNodeContainerReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["diagram:DNodeList"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.DNodeListReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["diagram:DNodeListElement"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.DNodeListElementReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["diagram:DSemanticDiagram"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.DSemanticDiagramReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["diagram:Dot"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.DotReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["diagram:DragAndDropTarget"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.DragAndDropTargetReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["diagram:EObjectVariableValue"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.EObjectVariableValueReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["diagram:EdgeStyle"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.EdgeStyleReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["diagram:Ellipse"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.EllipseReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["diagram:EndLabelStyle"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.EndLabelStyleReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["diagram:FilterVariableHistory"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.FilterVariableHistoryReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["diagram:FlatContainerStyle"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.FlatContainerStyleReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["diagram:FoldingFilter"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.FoldingFilterReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["diagram:FoldingPointFilter"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.FoldingPointFilterReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["diagram:GaugeCompositeStyle"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.GaugeCompositeStyleReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["diagram:GaugeSection"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.GaugeSectionReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["diagram:HideFilter"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.HideFilterReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["diagram:HideLabelFilter"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.HideLabelFilterReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["diagram:IndirectlyCollapseFilter"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.IndirectlyCollapseFilterReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["diagram:Lozenge"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.LozengeReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["diagram:Note"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.NoteReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["diagram:ShapeContainerStyle"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.ShapeContainerStyleReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["diagram:Square"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.SquareReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["diagram:TypedVariableValue"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.TypedVariableValueReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["diagram:WorkspaceImage"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.WorkspaceImageReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["filter:CompositeFilterDescription"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Filter.CompositeFilterDescriptionReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["filter:MappingFilter"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Filter.MappingFilterReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["filter:VariableFilter"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Filter.VariableFilterReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["notation:ArrowStyle"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.ArrowStyleReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["notation:BasicCompartment"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.BasicCompartmentReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["notation:BasicDecorationNode"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.BasicDecorationNodeReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["notation:BasicSemanticCompartment"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.BasicSemanticCompartmentReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["notation:BooleanListValueStyle"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.BooleanListValueStyleReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["notation:BooleanValueStyle"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.BooleanValueStyleReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["notation:Bounds"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.BoundsReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["notation:ByteArrayValueStyle"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.ByteArrayValueStyleReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["notation:CanonicalStyle"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.CanonicalStyleReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["notation:Compartment"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.CompartmentReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["notation:Connector"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.ConnectorReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["notation:ConnectorStyle"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.ConnectorStyleReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["notation:DataTypeStyle"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.DataTypeStyleReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["notation:DecorationNode"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.DecorationNodeReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["notation:DescriptionStyle"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.DescriptionStyleReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["notation:Diagram"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.DiagramReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["notation:DiagramLinkStyle"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.DiagramLinkStyleReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["notation:DiagramStyle"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.DiagramStyleReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["notation:DoubleListValueStyle"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.DoubleListValueStyleReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["notation:DoubleValueStyle"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.DoubleValueStyleReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["notation:DrawerStyle"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.DrawerStyleReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["notation:EObjectListValueStyle"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.EObjectListValueStyleReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["notation:EObjectValueStyle"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.EObjectValueStyleReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["notation:Edge"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.EdgeReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["notation:FillStyle"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.FillStyleReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["notation:FilteringStyle"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.FilteringStyleReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["notation:FontStyle"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.FontStyleReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["notation:Guide"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.GuideReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["notation:GuideStyle"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.GuideStyleReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["notation:HintedDiagramLinkStyle"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.HintedDiagramLinkStyleReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["notation:IdentityAnchor"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.IdentityAnchorReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["notation:Image"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.ImageReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["notation:ImageBufferStyle"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.ImageBufferStyleReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["notation:ImageStyle"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.ImageStyleReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["notation:IntListValueStyle"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.IntListValueStyleReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["notation:IntValueStyle"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.IntValueStyleReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["notation:LineStyle"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.LineStyleReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["notation:LineTypeStyle"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.LineTypeStyleReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["notation:ListCompartment"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.ListCompartmentReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["notation:ListValueStyle"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.ListValueStyleReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["notation:Location"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.LocationReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["notation:MultiDiagramLinkStyle"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.MultiDiagramLinkStyleReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["notation:NamedStyle"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.NamedStyleReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["notation:Node"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.NodeReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["notation:NodeEntry"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.NodeEntryReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["notation:PageStyle"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.PageStyleReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["notation:PropertiesSetStyle"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.PropertiesSetStyleReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["notation:PropertyValue"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.PropertyValueReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["notation:Ratio"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.RatioReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["notation:RelativeBendpoints"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.RelativeBendpointsReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["notation:RoundedCornersStyle"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.RoundedCornersStyleReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["notation:RoutingStyle"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.RoutingStyleReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["notation:SemanticListCompartment"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.SemanticListCompartmentReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["notation:Shape"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.ShapeReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["notation:ShapeStyle"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.ShapeStyleReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["notation:SingleValueStyle"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.SingleValueStyleReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["notation:Size"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.SizeReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["notation:SortingStyle"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.SortingStyleReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["notation:StandardDiagram"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.StandardDiagramReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["notation:StringListValueStyle"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.StringListValueStyleReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["notation:StringToPropertyValueMapEntry"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.StringToPropertyValueMapEntryReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["notation:StringValueStyle"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.StringValueStyleReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["notation:TextStyle"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.TextStyleReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["notation:TitleStyle"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.TitleStyleReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["ordering:CompoundEventEnd"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Ordering.CompoundEventEndReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["ordering:EventEndsOrdering"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Ordering.EventEndsOrderingReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["ordering:InstanceRolesOrdering"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Ordering.InstanceRolesOrderingReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["ordering:SingleEventEnd"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Ordering.SingleEventEndReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["sequence:SequenceDDiagram"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.SequenceDDiagramReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["style:BasicLabelStyleDescription"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Style.BasicLabelStyleDescriptionReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["style:BeginLabelStyleDescription"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Style.BeginLabelStyleDescriptionReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["style:BorderedStyleDescription"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Style.BorderedStyleDescriptionReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["style:BracketEdgeStyleDescription"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Style.BracketEdgeStyleDescriptionReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["style:BundledImageDescription"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Style.BundledImageDescriptionReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["style:CenterLabelStyleDescription"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Style.CenterLabelStyleDescriptionReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["style:CustomStyleDescription"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Style.CustomStyleDescriptionReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["style:DotDescription"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Style.DotDescriptionReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["style:EdgeStyleDescription"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Style.EdgeStyleDescriptionReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["style:EllipseNodeDescription"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Style.EllipseNodeDescriptionReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["style:EndLabelStyleDescription"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Style.EndLabelStyleDescriptionReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["style:FlatContainerStyleDescription"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Style.FlatContainerStyleDescriptionReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["style:GaugeCompositeStyleDescription"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Style.GaugeCompositeStyleDescriptionReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["style:GaugeSectionDescription"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Style.GaugeSectionDescriptionReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["style:LabelBorderStyleDescription"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Style.LabelBorderStyleDescriptionReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["style:LabelBorderStyles"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Style.LabelBorderStylesReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["style:LabelStyleDescription"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Style.LabelStyleDescriptionReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["style:LozengeNodeDescription"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Style.LozengeNodeDescriptionReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["style:NoteDescription"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Style.NoteDescriptionReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["style:ShapeContainerStyleDescription"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Style.ShapeContainerStyleDescriptionReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["style:SquareDescription"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Style.SquareDescriptionReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["style:TooltipStyleDescription"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Style.TooltipStyleDescriptionReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["style:WorkspaceImageDescription"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Style.WorkspaceImageDescriptionReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["table:DCell"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Table.DCellReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["table:DCellStyle"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Table.DCellStyleReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["table:DFeatureColumn"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Table.DFeatureColumnReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["table:DLine"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Table.DLineReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["table:DTable"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Table.DTableReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["table:DTableElementStyle"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Table.DTableElementStyleReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["table:DTargetColumn"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Table.DTargetColumnReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["template:TAbstractMapping"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Template.TAbstractMappingReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["template:TBasicMessageMapping"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Template.TBasicMessageMappingReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["template:TConditionalExecutionStyle"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Template.TConditionalExecutionStyleReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["template:TConditionalLifelineStyle"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Template.TConditionalLifelineStyleReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["template:TConditionalMessageStyle"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Template.TConditionalMessageStyleReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["template:TCreationMessageMapping"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Template.TCreationMessageMappingReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["template:TDestructionMessageMapping"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Template.TDestructionMessageMappingReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["template:TExecutionMapping"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Template.TExecutionMappingReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["template:TExecutionStyle"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Template.TExecutionStyleReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["template:TLifelineMapping"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Template.TLifelineMappingReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["template:TLifelineStyle"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Template.TLifelineStyleReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["template:TMessageStyle"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Template.TMessageStyleReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["template:TReturnMessageMapping"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Template.TReturnMessageMappingReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["template:TSequenceDiagram"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Template.TSequenceDiagramReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["template:TTransformer"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Template.TTransformerReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["tool:AcceleoVariable"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Tool.AcceleoVariableReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["tool:BehaviorTool"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Tool.BehaviorToolReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["tool:Case"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Tool.CaseReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["tool:ChangeContext"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Tool.ChangeContextReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["tool:CombinedFragmentCreationTool"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Description.Tool.CombinedFragmentCreationToolReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["tool:ContainerCreationDescription"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Tool.ContainerCreationDescriptionReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["tool:ContainerDropDescription"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Tool.ContainerDropDescriptionReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["tool:ContainerViewVariable"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Tool.ContainerViewVariableReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["tool:CreateEdgeView"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Tool.CreateEdgeViewReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["tool:CreateInstance"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Tool.CreateInstanceReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["tool:CreateView"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Tool.CreateViewReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["tool:Default"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Tool.DefaultReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["tool:DeleteElementDescription"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Tool.DeleteElementDescriptionReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["tool:DeleteHook"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Tool.DeleteHookReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["tool:DeleteHookParameter"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Tool.DeleteHookParameterReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["tool:DeleteView"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Tool.DeleteViewReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["tool:DiagramCreationDescription"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Tool.DiagramCreationDescriptionReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["tool:DiagramNavigationDescription"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Tool.DiagramNavigationDescriptionReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["tool:DirectEditLabel"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Tool.DirectEditLabelReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["tool:DoubleClickDescription"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Tool.DoubleClickDescriptionReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["tool:DropContainerVariable"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Tool.DropContainerVariableReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["tool:EdgeCreationDescription"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Tool.EdgeCreationDescriptionReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["tool:EditMaskVariables"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Tool.EditMaskVariablesReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["tool:ElementDeleteVariable"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Tool.ElementDeleteVariableReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["tool:ElementDoubleClickVariable"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Tool.ElementDoubleClickVariableReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["tool:ElementDropVariable"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Tool.ElementDropVariableReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["tool:ElementSelectVariable"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Tool.ElementSelectVariableReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["tool:ElementVariable"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Tool.ElementVariableReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["tool:ElementViewVariable"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Tool.ElementViewVariableReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["tool:ExecutionCreationTool"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Description.Tool.ExecutionCreationToolReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["tool:ExternalJavaAction"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Tool.ExternalJavaActionReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["tool:ExternalJavaActionCall"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Tool.ExternalJavaActionCallReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["tool:ExternalJavaActionParameter"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Tool.ExternalJavaActionParameterReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["tool:FeatureChangeListener"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Tool.FeatureChangeListenerReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["tool:For"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Tool.ForReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["tool:GateCreationTool"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Description.Tool.GateCreationToolReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["tool:GroupMenu"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Tool.GroupMenuReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["tool:If"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Tool.IfReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["tool:InitEdgeCreationOperation"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Tool.InitEdgeCreationOperationReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["tool:InitialContainerDropOperation"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Tool.InitialContainerDropOperationReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["tool:InitialNodeCreationOperation"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Tool.InitialNodeCreationOperationReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["tool:InitialOperation"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Tool.InitialOperationReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["tool:InstanceRoleCreationTool"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Description.Tool.InstanceRoleCreationToolReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["tool:InstanceRoleReorderTool"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Description.Tool.InstanceRoleReorderToolReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["tool:InteractionUseCreationTool"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Description.Tool.InteractionUseCreationToolReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["tool:Let"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Tool.LetReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["tool:LifelineCreationTool"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Description.Tool.LifelineCreationToolReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["tool:MenuItemDescriptionReference"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Tool.MenuItemDescriptionReferenceReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["tool:MessageCreationTool"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Description.Tool.MessageCreationToolReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["tool:MoveElement"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Tool.MoveElementReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["tool:NameVariable"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Tool.NameVariableReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["tool:Navigation"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Tool.NavigationReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["tool:NodeCreationDescription"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Tool.NodeCreationDescriptionReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["tool:NodeCreationVariable"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Tool.NodeCreationVariableReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["tool:ObservationPointCreationTool"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Description.Tool.ObservationPointCreationToolReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["tool:OperandCreationTool"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Description.Tool.OperandCreationToolReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["tool:OperationAction"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Tool.OperationActionReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["tool:PaneBasedSelectionWizardDescription"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Tool.PaneBasedSelectionWizardDescriptionReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["tool:PasteDescription"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Tool.PasteDescriptionReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["tool:PopupMenu"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Tool.PopupMenuReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["tool:ReconnectEdgeDescription"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Tool.ReconnectEdgeDescriptionReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["tool:RemoveElement"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Tool.RemoveElementReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["tool:ReorderTool"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Description.Tool.ReorderToolReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["tool:RequestDescription"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Tool.RequestDescriptionReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["tool:SelectContainerVariable"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Tool.SelectContainerVariableReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["tool:SelectModelElementVariable"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Tool.SelectModelElementVariableReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["tool:SelectionWizardDescription"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Tool.SelectionWizardDescriptionReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["tool:SequenceDiagramToolDescription"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Description.Tool.SequenceDiagramToolDescriptionReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["tool:SetObject"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Tool.SetObjectReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["tool:SetValue"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Tool.SetValueReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["tool:SourceEdgeCreationVariable"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Tool.SourceEdgeCreationVariableReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["tool:SourceEdgeViewCreationVariable"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Tool.SourceEdgeViewCreationVariableReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["tool:StateCreationTool"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Description.Tool.StateCreationToolReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["tool:Switch"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Tool.SwitchReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["tool:TargetEdgeCreationVariable"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Tool.TargetEdgeCreationVariableReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["tool:TargetEdgeViewCreationVariable"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Tool.TargetEdgeViewCreationVariableReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["tool:ToolDescription"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Tool.ToolDescriptionReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["tool:ToolFilterDescription"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Tool.ToolFilterDescriptionReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["tool:ToolGroup"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Tool.ToolGroupReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["tool:ToolGroupExtension"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Tool.ToolGroupExtensionReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["tool:ToolSection"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Tool.ToolSectionReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["tool:Unset"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Tool.UnsetReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["validation:RuleAudit"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Validation.RuleAuditReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["validation:SemanticValidationRule"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Validation.SemanticValidationRuleReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["validation:ValidationFix"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Validation.ValidationFixReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["validation:ValidationSet"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Validation.ValidationSetReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["validation:ViewValidationRule"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Validation.ViewValidationRuleReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["viewpoint:BasicLabelStyle"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.BasicLabelStyleReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["viewpoint:DAnalysis"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.DAnalysisReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["viewpoint:DAnalysisCustomData"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.DAnalysisCustomDataReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["viewpoint:DAnalysisSessionEObject"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.DAnalysisSessionEObjectReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["viewpoint:DFile"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.DFileReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["viewpoint:DFolder"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.DFolderReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["viewpoint:DModel"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.DModelReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["viewpoint:DProject"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.DProjectReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["viewpoint:DRepresentationDescriptor"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.DRepresentationDescriptorReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["viewpoint:DResourceContainer"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.DResourceContainerReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["viewpoint:DView"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.DViewReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["viewpoint:Decoration"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.DecorationReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["viewpoint:LabelStyle"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.LabelStyleReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["viewpoint:MetaModelExtension"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.MetaModelExtensionReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["viewpoint:SessionManagerEObject"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.SessionManagerEObjectReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["viewpoint:ToolGroupInstance"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.ToolGroupInstanceReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["viewpoint:ToolInstance"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.ToolInstanceReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["viewpoint:ToolSectionInstance"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.ToolSectionInstanceReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
                ["viewpoint:UIState"] = (xmlReader, documentName, namespaceUri) => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.UIStateReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri),
            };

            // EMF serializes an EMap<String, String>-typed feature inline as ecore:EStringToStringMapEntry
            // child elements carrying key / value attributes (e.g. a Sirius DAnnotation's details). The
            // built-in Ecore map-entry type belongs to no vendored metamodel package, so its type key is
            // routed to the shared runtime reader and its namespace registered here rather than generated.
            this.readerFactories[EcoreMapEntryTypeKey] = (xmlReader, documentName, namespaceUri) => new EStringToStringMapEntryReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri);

            // EMF serializes an EAnnotation-typed feature inline as an ecore:EAnnotation element carrying a
            // source attribute and details map entries. Capella add-ons use it as an extension point (e.g.
            // the Requirements viewpoint's queries under a DAnalysisCustomData), so it appears as the
            // payload of a feature whose declared type is resolved from xsi:type. Like the map-entry type
            // it belongs to no vendored metamodel package, so it is routed to the shared runtime reader.
            this.readerFactories[EcoreAnnotationTypeKey] = (xmlReader, documentName, namespaceUri) => new EAnnotationReader(this.cache, this, this.settings, this.loggerFactory).Read(xmlReader, documentName, namespaceUri);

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
            var typeKey = explicitTypeKey ?? this.ResolveTypeKey(xmlReader);

            if (!this.readerFactories.TryGetValue(typeKey, out var factory))
            {
                throw new InvalidOperationException($"No XMI reader is registered for the type '{typeKey}'.");
            }

            // A contained element is read by a nested call, so the stack of the current thread limits how deep
            // a document can nest its elements.
            if (!RuntimeHelpers.TryEnsureSufficientExecutionStack())
            {
                var lineInfo = xmlReader as IXmlLineInfo;
                throw new InsufficientExecutionStackException($"The document '{documentName}' nests its elements too deep to be read on the current thread: depth {xmlReader.Depth} at line {lineInfo?.LineNumber ?? -1}:{lineInfo?.LinePosition ?? -1}.");
            }

            return factory(xmlReader, documentName, namespaceUri);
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
