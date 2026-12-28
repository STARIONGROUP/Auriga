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
                ["audit:TemplateInformationSection"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Audit.TemplateInformationSectionReader(this.cache, this, this.settings, this.loggerFactory),
                ["concern:ConcernDescription"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Concern.ConcernDescriptionReader(this.cache, this, this.settings, this.loggerFactory),
                ["concern:ConcernSet"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Concern.ConcernSetReader(this.cache, this, this.settings, this.loggerFactory),
                ["description:AdditionalLayer"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.AdditionalLayerReader(this.cache, this, this.settings, this.loggerFactory),
                ["description:AnnotationEntry"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.AnnotationEntryReader(this.cache, this, this.settings, this.loggerFactory),
                ["description:BackgroundConditionalStyle"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Table.Description.BackgroundConditionalStyleReader(this.cache, this, this.settings, this.loggerFactory),
                ["description:BackgroundStyleDescription"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Table.Description.BackgroundStyleDescriptionReader(this.cache, this, this.settings, this.loggerFactory),
                ["description:BasicMessageMapping"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Description.BasicMessageMappingReader(this.cache, this, this.settings, this.loggerFactory),
                ["description:BooleanLayoutOption"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.BooleanLayoutOptionReader(this.cache, this, this.settings, this.loggerFactory),
                ["description:CellEditorTool"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Table.Description.CellEditorToolReader(this.cache, this, this.settings, this.loggerFactory),
                ["description:CellUpdater"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Table.Description.CellUpdaterReader(this.cache, this, this.settings, this.loggerFactory),
                ["description:ColorStep"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.ColorStepReader(this.cache, this, this.settings, this.loggerFactory),
                ["description:ColumnMapping"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Table.Description.ColumnMappingReader(this.cache, this, this.settings, this.loggerFactory),
                ["description:CombinedFragmentMapping"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Description.CombinedFragmentMappingReader(this.cache, this, this.settings, this.loggerFactory),
                ["description:CompositeLayout"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.CompositeLayoutReader(this.cache, this, this.settings, this.loggerFactory),
                ["description:ComputedColor"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.ComputedColorReader(this.cache, this, this.settings, this.loggerFactory),
                ["description:ConditionalContainerStyleDescription"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.ConditionalContainerStyleDescriptionReader(this.cache, this, this.settings, this.loggerFactory),
                ["description:ConditionalEdgeStyleDescription"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.ConditionalEdgeStyleDescriptionReader(this.cache, this, this.settings, this.loggerFactory),
                ["description:ConditionalNodeStyleDescription"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.ConditionalNodeStyleDescriptionReader(this.cache, this, this.settings, this.loggerFactory),
                ["description:ContainerMapping"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.ContainerMappingReader(this.cache, this, this.settings, this.loggerFactory),
                ["description:ContainerMappingImport"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.ContainerMappingImportReader(this.cache, this, this.settings, this.loggerFactory),
                ["description:CoveredLifelinesVariable"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Description.CoveredLifelinesVariableReader(this.cache, this, this.settings, this.loggerFactory),
                ["description:CreateCellTool"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Table.Description.CreateCellToolReader(this.cache, this, this.settings, this.loggerFactory),
                ["description:CreateColumnTool"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Table.Description.CreateColumnToolReader(this.cache, this, this.settings, this.loggerFactory),
                ["description:CreateCrossColumnTool"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Table.Description.CreateCrossColumnToolReader(this.cache, this, this.settings, this.loggerFactory),
                ["description:CreateLineTool"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Table.Description.CreateLineToolReader(this.cache, this, this.settings, this.loggerFactory),
                ["description:CreationMessageMapping"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Description.CreationMessageMappingReader(this.cache, this, this.settings, this.loggerFactory),
                ["description:CrossTableDescription"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Table.Description.CrossTableDescriptionReader(this.cache, this, this.settings, this.loggerFactory),
                ["description:CustomLayoutConfiguration"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.CustomLayoutConfigurationReader(this.cache, this, this.settings, this.loggerFactory),
                ["description:Customization"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.CustomizationReader(this.cache, this, this.settings, this.loggerFactory),
                ["description:DAnnotation"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.DAnnotationReader(this.cache, this, this.settings, this.loggerFactory),
                ["description:DAnnotationEntry"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.DAnnotationEntryReader(this.cache, this, this.settings, this.loggerFactory),
                ["description:DecorationDescriptionsSet"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.DecorationDescriptionsSetReader(this.cache, this, this.settings, this.loggerFactory),
                ["description:DeleteColumnTool"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Table.Description.DeleteColumnToolReader(this.cache, this, this.settings, this.loggerFactory),
                ["description:DeleteLineTool"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Table.Description.DeleteLineToolReader(this.cache, this, this.settings, this.loggerFactory),
                ["description:DestructionMessageMapping"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Description.DestructionMessageMappingReader(this.cache, this, this.settings, this.loggerFactory),
                ["description:DiagramDescription"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.DiagramDescriptionReader(this.cache, this, this.settings, this.loggerFactory),
                ["description:DiagramExtensionDescription"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.DiagramExtensionDescriptionReader(this.cache, this, this.settings, this.loggerFactory),
                ["description:DiagramImportDescription"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.DiagramImportDescriptionReader(this.cache, this, this.settings, this.loggerFactory),
                ["description:DoubleLayoutOption"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.DoubleLayoutOptionReader(this.cache, this, this.settings, this.loggerFactory),
                ["description:EAttributeCustomization"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.EAttributeCustomizationReader(this.cache, this, this.settings, this.loggerFactory),
                ["description:EReferenceCustomization"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.EReferenceCustomizationReader(this.cache, this, this.settings, this.loggerFactory),
                ["description:EdgeMapping"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.EdgeMappingReader(this.cache, this, this.settings, this.loggerFactory),
                ["description:EdgeMappingImport"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.EdgeMappingImportReader(this.cache, this, this.settings, this.loggerFactory),
                ["description:EditionTableDescription"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Table.Description.EditionTableDescriptionReader(this.cache, this, this.settings, this.loggerFactory),
                ["description:ElementColumnMapping"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Table.Description.ElementColumnMappingReader(this.cache, this, this.settings, this.loggerFactory),
                ["description:EndOfLifeMapping"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Description.EndOfLifeMappingReader(this.cache, this, this.settings, this.loggerFactory),
                ["description:EnumLayoutOption"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.EnumLayoutOptionReader(this.cache, this, this.settings, this.loggerFactory),
                ["description:EnumLayoutValue"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.EnumLayoutValueReader(this.cache, this, this.settings, this.loggerFactory),
                ["description:EnumSetLayoutOption"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.EnumSetLayoutOptionReader(this.cache, this, this.settings, this.loggerFactory),
                ["description:Environment"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.EnvironmentReader(this.cache, this, this.settings, this.loggerFactory),
                ["description:ExecutionMapping"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Description.ExecutionMappingReader(this.cache, this, this.settings, this.loggerFactory),
                ["description:FeatureColumnMapping"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Table.Description.FeatureColumnMappingReader(this.cache, this, this.settings, this.loggerFactory),
                ["description:FixedColor"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.FixedColorReader(this.cache, this, this.settings, this.loggerFactory),
                ["description:ForegroundConditionalStyle"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Table.Description.ForegroundConditionalStyleReader(this.cache, this, this.settings, this.loggerFactory),
                ["description:ForegroundStyleDescription"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Table.Description.ForegroundStyleDescriptionReader(this.cache, this, this.settings, this.loggerFactory),
                ["description:GateMapping"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Description.GateMappingReader(this.cache, this, this.settings, this.loggerFactory),
                ["description:GenericDecorationDescription"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.GenericDecorationDescriptionReader(this.cache, this, this.settings, this.loggerFactory),
                ["description:Group"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.GroupReader(this.cache, this, this.settings, this.loggerFactory),
                ["description:IdentifiedElement"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.IdentifiedElementReader(this.cache, this, this.settings, this.loggerFactory),
                ["description:InstanceRoleMapping"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Description.InstanceRoleMappingReader(this.cache, this, this.settings, this.loggerFactory),
                ["description:IntegerLayoutOption"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.IntegerLayoutOptionReader(this.cache, this, this.settings, this.loggerFactory),
                ["description:InteractionContainerMapping"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Description.InteractionContainerMappingReader(this.cache, this, this.settings, this.loggerFactory),
                ["description:InteractionUseMapping"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Description.InteractionUseMappingReader(this.cache, this, this.settings, this.loggerFactory),
                ["description:InterpolatedColor"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.InterpolatedColorReader(this.cache, this, this.settings, this.loggerFactory),
                ["description:IntersectionMapping"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Table.Description.IntersectionMappingReader(this.cache, this, this.settings, this.loggerFactory),
                ["description:JavaExtension"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.JavaExtensionReader(this.cache, this, this.settings, this.loggerFactory),
                ["description:LabelEditTool"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Table.Description.LabelEditToolReader(this.cache, this, this.settings, this.loggerFactory),
                ["description:Layer"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.LayerReader(this.cache, this, this.settings, this.loggerFactory),
                ["description:LineMapping"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Table.Description.LineMappingReader(this.cache, this, this.settings, this.loggerFactory),
                ["description:MappingBasedDecoration"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.MappingBasedDecorationReader(this.cache, this, this.settings, this.loggerFactory),
                ["description:MessageEndVariable"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Description.MessageEndVariableReader(this.cache, this, this.settings, this.loggerFactory),
                ["description:MetamodelExtensionSetting"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.MetamodelExtensionSettingReader(this.cache, this, this.settings, this.loggerFactory),
                ["description:NodeMapping"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.NodeMappingReader(this.cache, this, this.settings, this.loggerFactory),
                ["description:NodeMappingImport"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.NodeMappingImportReader(this.cache, this, this.settings, this.loggerFactory),
                ["description:ObservationPointMapping"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Description.ObservationPointMappingReader(this.cache, this, this.settings, this.loggerFactory),
                ["description:OperandMapping"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Description.OperandMappingReader(this.cache, this, this.settings, this.loggerFactory),
                ["description:OrderedTreeLayout"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.OrderedTreeLayoutReader(this.cache, this, this.settings, this.loggerFactory),
                ["description:ReturnMessageMapping"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Description.ReturnMessageMappingReader(this.cache, this, this.settings, this.loggerFactory),
                ["description:SemanticBasedDecoration"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.SemanticBasedDecorationReader(this.cache, this, this.settings, this.loggerFactory),
                ["description:SequenceDiagramDescription"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Description.SequenceDiagramDescriptionReader(this.cache, this, this.settings, this.loggerFactory),
                ["description:StateMapping"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Description.StateMappingReader(this.cache, this, this.settings, this.loggerFactory),
                ["description:StringLayoutOption"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.StringLayoutOptionReader(this.cache, this, this.settings, this.loggerFactory),
                ["description:SystemColor"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.SystemColorReader(this.cache, this, this.settings, this.loggerFactory),
                ["description:SytemColorsPalette"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.SytemColorsPaletteReader(this.cache, this, this.settings, this.loggerFactory),
                ["description:TableCreationDescription"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Table.Description.TableCreationDescriptionReader(this.cache, this, this.settings, this.loggerFactory),
                ["description:TableMapping"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Table.Description.TableMappingReader(this.cache, this, this.settings, this.loggerFactory),
                ["description:TableNavigationDescription"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Table.Description.TableNavigationDescriptionReader(this.cache, this, this.settings, this.loggerFactory),
                ["description:TableTool"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Table.Description.TableToolReader(this.cache, this, this.settings, this.loggerFactory),
                ["description:TableVariable"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Table.Description.TableVariableReader(this.cache, this, this.settings, this.loggerFactory),
                ["description:TypedVariable"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.TypedVariableReader(this.cache, this, this.settings, this.loggerFactory),
                ["description:UserColorsPalette"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.UserColorsPaletteReader(this.cache, this, this.settings, this.loggerFactory),
                ["description:UserFixedColor"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.UserFixedColorReader(this.cache, this, this.settings, this.loggerFactory),
                ["description:VSMElementCustomization"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.VSMElementCustomizationReader(this.cache, this, this.settings, this.loggerFactory),
                ["description:VSMElementCustomizationReuse"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.VSMElementCustomizationReuseReader(this.cache, this, this.settings, this.loggerFactory),
                ["description:Viewpoint"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.ViewpointReader(this.cache, this, this.settings, this.loggerFactory),
                ["diagram:AbsoluteBoundsFilter"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.AbsoluteBoundsFilterReader(this.cache, this, this.settings, this.loggerFactory),
                ["diagram:AppliedCompositeFilters"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.AppliedCompositeFiltersReader(this.cache, this, this.settings, this.loggerFactory),
                ["diagram:BeginLabelStyle"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.BeginLabelStyleReader(this.cache, this, this.settings, this.loggerFactory),
                ["diagram:BorderedStyle"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.BorderedStyleReader(this.cache, this, this.settings, this.loggerFactory),
                ["diagram:BracketEdgeStyle"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.BracketEdgeStyleReader(this.cache, this, this.settings, this.loggerFactory),
                ["diagram:BundledImage"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.BundledImageReader(this.cache, this, this.settings, this.loggerFactory),
                ["diagram:CenterLabelStyle"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.CenterLabelStyleReader(this.cache, this, this.settings, this.loggerFactory),
                ["diagram:CollapseFilter"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.CollapseFilterReader(this.cache, this, this.settings, this.loggerFactory),
                ["diagram:ComputedStyleDescriptionRegistry"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.ComputedStyleDescriptionRegistryReader(this.cache, this, this.settings, this.loggerFactory),
                ["diagram:CustomStyle"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.CustomStyleReader(this.cache, this, this.settings, this.loggerFactory),
                ["diagram:DDiagram"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.DDiagramReader(this.cache, this, this.settings, this.loggerFactory),
                ["diagram:DEdge"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.DEdgeReader(this.cache, this, this.settings, this.loggerFactory),
                ["diagram:DNode"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.DNodeReader(this.cache, this, this.settings, this.loggerFactory),
                ["diagram:DNodeContainer"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.DNodeContainerReader(this.cache, this, this.settings, this.loggerFactory),
                ["diagram:DNodeList"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.DNodeListReader(this.cache, this, this.settings, this.loggerFactory),
                ["diagram:DNodeListElement"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.DNodeListElementReader(this.cache, this, this.settings, this.loggerFactory),
                ["diagram:DSemanticDiagram"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.DSemanticDiagramReader(this.cache, this, this.settings, this.loggerFactory),
                ["diagram:Dot"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.DotReader(this.cache, this, this.settings, this.loggerFactory),
                ["diagram:DragAndDropTarget"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.DragAndDropTargetReader(this.cache, this, this.settings, this.loggerFactory),
                ["diagram:EObjectVariableValue"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.EObjectVariableValueReader(this.cache, this, this.settings, this.loggerFactory),
                ["diagram:EdgeStyle"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.EdgeStyleReader(this.cache, this, this.settings, this.loggerFactory),
                ["diagram:Ellipse"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.EllipseReader(this.cache, this, this.settings, this.loggerFactory),
                ["diagram:EndLabelStyle"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.EndLabelStyleReader(this.cache, this, this.settings, this.loggerFactory),
                ["diagram:FilterVariableHistory"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.FilterVariableHistoryReader(this.cache, this, this.settings, this.loggerFactory),
                ["diagram:FlatContainerStyle"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.FlatContainerStyleReader(this.cache, this, this.settings, this.loggerFactory),
                ["diagram:FoldingFilter"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.FoldingFilterReader(this.cache, this, this.settings, this.loggerFactory),
                ["diagram:FoldingPointFilter"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.FoldingPointFilterReader(this.cache, this, this.settings, this.loggerFactory),
                ["diagram:GaugeCompositeStyle"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.GaugeCompositeStyleReader(this.cache, this, this.settings, this.loggerFactory),
                ["diagram:GaugeSection"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.GaugeSectionReader(this.cache, this, this.settings, this.loggerFactory),
                ["diagram:HideFilter"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.HideFilterReader(this.cache, this, this.settings, this.loggerFactory),
                ["diagram:HideLabelFilter"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.HideLabelFilterReader(this.cache, this, this.settings, this.loggerFactory),
                ["diagram:IndirectlyCollapseFilter"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.IndirectlyCollapseFilterReader(this.cache, this, this.settings, this.loggerFactory),
                ["diagram:Lozenge"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.LozengeReader(this.cache, this, this.settings, this.loggerFactory),
                ["diagram:Note"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.NoteReader(this.cache, this, this.settings, this.loggerFactory),
                ["diagram:ShapeContainerStyle"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.ShapeContainerStyleReader(this.cache, this, this.settings, this.loggerFactory),
                ["diagram:Square"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.SquareReader(this.cache, this, this.settings, this.loggerFactory),
                ["diagram:TypedVariableValue"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.TypedVariableValueReader(this.cache, this, this.settings, this.loggerFactory),
                ["diagram:WorkspaceImage"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.WorkspaceImageReader(this.cache, this, this.settings, this.loggerFactory),
                ["filter:CompositeFilterDescription"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Filter.CompositeFilterDescriptionReader(this.cache, this, this.settings, this.loggerFactory),
                ["filter:MappingFilter"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Filter.MappingFilterReader(this.cache, this, this.settings, this.loggerFactory),
                ["filter:VariableFilter"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Filter.VariableFilterReader(this.cache, this, this.settings, this.loggerFactory),
                ["notation:ArrowStyle"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.ArrowStyleReader(this.cache, this, this.settings, this.loggerFactory),
                ["notation:BasicCompartment"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.BasicCompartmentReader(this.cache, this, this.settings, this.loggerFactory),
                ["notation:BasicDecorationNode"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.BasicDecorationNodeReader(this.cache, this, this.settings, this.loggerFactory),
                ["notation:BasicSemanticCompartment"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.BasicSemanticCompartmentReader(this.cache, this, this.settings, this.loggerFactory),
                ["notation:BooleanListValueStyle"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.BooleanListValueStyleReader(this.cache, this, this.settings, this.loggerFactory),
                ["notation:BooleanValueStyle"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.BooleanValueStyleReader(this.cache, this, this.settings, this.loggerFactory),
                ["notation:Bounds"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.BoundsReader(this.cache, this, this.settings, this.loggerFactory),
                ["notation:ByteArrayValueStyle"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.ByteArrayValueStyleReader(this.cache, this, this.settings, this.loggerFactory),
                ["notation:CanonicalStyle"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.CanonicalStyleReader(this.cache, this, this.settings, this.loggerFactory),
                ["notation:Compartment"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.CompartmentReader(this.cache, this, this.settings, this.loggerFactory),
                ["notation:Connector"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.ConnectorReader(this.cache, this, this.settings, this.loggerFactory),
                ["notation:ConnectorStyle"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.ConnectorStyleReader(this.cache, this, this.settings, this.loggerFactory),
                ["notation:DataTypeStyle"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.DataTypeStyleReader(this.cache, this, this.settings, this.loggerFactory),
                ["notation:DecorationNode"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.DecorationNodeReader(this.cache, this, this.settings, this.loggerFactory),
                ["notation:DescriptionStyle"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.DescriptionStyleReader(this.cache, this, this.settings, this.loggerFactory),
                ["notation:Diagram"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.DiagramReader(this.cache, this, this.settings, this.loggerFactory),
                ["notation:DiagramLinkStyle"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.DiagramLinkStyleReader(this.cache, this, this.settings, this.loggerFactory),
                ["notation:DiagramStyle"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.DiagramStyleReader(this.cache, this, this.settings, this.loggerFactory),
                ["notation:DoubleListValueStyle"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.DoubleListValueStyleReader(this.cache, this, this.settings, this.loggerFactory),
                ["notation:DoubleValueStyle"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.DoubleValueStyleReader(this.cache, this, this.settings, this.loggerFactory),
                ["notation:DrawerStyle"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.DrawerStyleReader(this.cache, this, this.settings, this.loggerFactory),
                ["notation:EObjectListValueStyle"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.EObjectListValueStyleReader(this.cache, this, this.settings, this.loggerFactory),
                ["notation:EObjectValueStyle"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.EObjectValueStyleReader(this.cache, this, this.settings, this.loggerFactory),
                ["notation:Edge"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.EdgeReader(this.cache, this, this.settings, this.loggerFactory),
                ["notation:FillStyle"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.FillStyleReader(this.cache, this, this.settings, this.loggerFactory),
                ["notation:FilteringStyle"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.FilteringStyleReader(this.cache, this, this.settings, this.loggerFactory),
                ["notation:FontStyle"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.FontStyleReader(this.cache, this, this.settings, this.loggerFactory),
                ["notation:Guide"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.GuideReader(this.cache, this, this.settings, this.loggerFactory),
                ["notation:GuideStyle"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.GuideStyleReader(this.cache, this, this.settings, this.loggerFactory),
                ["notation:HintedDiagramLinkStyle"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.HintedDiagramLinkStyleReader(this.cache, this, this.settings, this.loggerFactory),
                ["notation:IdentityAnchor"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.IdentityAnchorReader(this.cache, this, this.settings, this.loggerFactory),
                ["notation:Image"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.ImageReader(this.cache, this, this.settings, this.loggerFactory),
                ["notation:ImageBufferStyle"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.ImageBufferStyleReader(this.cache, this, this.settings, this.loggerFactory),
                ["notation:ImageStyle"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.ImageStyleReader(this.cache, this, this.settings, this.loggerFactory),
                ["notation:IntListValueStyle"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.IntListValueStyleReader(this.cache, this, this.settings, this.loggerFactory),
                ["notation:IntValueStyle"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.IntValueStyleReader(this.cache, this, this.settings, this.loggerFactory),
                ["notation:LineStyle"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.LineStyleReader(this.cache, this, this.settings, this.loggerFactory),
                ["notation:LineTypeStyle"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.LineTypeStyleReader(this.cache, this, this.settings, this.loggerFactory),
                ["notation:ListCompartment"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.ListCompartmentReader(this.cache, this, this.settings, this.loggerFactory),
                ["notation:ListValueStyle"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.ListValueStyleReader(this.cache, this, this.settings, this.loggerFactory),
                ["notation:Location"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.LocationReader(this.cache, this, this.settings, this.loggerFactory),
                ["notation:MultiDiagramLinkStyle"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.MultiDiagramLinkStyleReader(this.cache, this, this.settings, this.loggerFactory),
                ["notation:NamedStyle"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.NamedStyleReader(this.cache, this, this.settings, this.loggerFactory),
                ["notation:Node"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.NodeReader(this.cache, this, this.settings, this.loggerFactory),
                ["notation:NodeEntry"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.NodeEntryReader(this.cache, this, this.settings, this.loggerFactory),
                ["notation:PageStyle"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.PageStyleReader(this.cache, this, this.settings, this.loggerFactory),
                ["notation:PropertiesSetStyle"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.PropertiesSetStyleReader(this.cache, this, this.settings, this.loggerFactory),
                ["notation:PropertyValue"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.PropertyValueReader(this.cache, this, this.settings, this.loggerFactory),
                ["notation:Ratio"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.RatioReader(this.cache, this, this.settings, this.loggerFactory),
                ["notation:RelativeBendpoints"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.RelativeBendpointsReader(this.cache, this, this.settings, this.loggerFactory),
                ["notation:RoundedCornersStyle"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.RoundedCornersStyleReader(this.cache, this, this.settings, this.loggerFactory),
                ["notation:RoutingStyle"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.RoutingStyleReader(this.cache, this, this.settings, this.loggerFactory),
                ["notation:SemanticListCompartment"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.SemanticListCompartmentReader(this.cache, this, this.settings, this.loggerFactory),
                ["notation:Shape"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.ShapeReader(this.cache, this, this.settings, this.loggerFactory),
                ["notation:ShapeStyle"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.ShapeStyleReader(this.cache, this, this.settings, this.loggerFactory),
                ["notation:SingleValueStyle"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.SingleValueStyleReader(this.cache, this, this.settings, this.loggerFactory),
                ["notation:Size"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.SizeReader(this.cache, this, this.settings, this.loggerFactory),
                ["notation:SortingStyle"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.SortingStyleReader(this.cache, this, this.settings, this.loggerFactory),
                ["notation:StandardDiagram"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.StandardDiagramReader(this.cache, this, this.settings, this.loggerFactory),
                ["notation:StringListValueStyle"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.StringListValueStyleReader(this.cache, this, this.settings, this.loggerFactory),
                ["notation:StringToPropertyValueMapEntry"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.StringToPropertyValueMapEntryReader(this.cache, this, this.settings, this.loggerFactory),
                ["notation:StringValueStyle"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.StringValueStyleReader(this.cache, this, this.settings, this.loggerFactory),
                ["notation:TextStyle"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.TextStyleReader(this.cache, this, this.settings, this.loggerFactory),
                ["notation:TitleStyle"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Notation.TitleStyleReader(this.cache, this, this.settings, this.loggerFactory),
                ["ordering:CompoundEventEnd"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Ordering.CompoundEventEndReader(this.cache, this, this.settings, this.loggerFactory),
                ["ordering:EventEndsOrdering"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Ordering.EventEndsOrderingReader(this.cache, this, this.settings, this.loggerFactory),
                ["ordering:InstanceRolesOrdering"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Ordering.InstanceRolesOrderingReader(this.cache, this, this.settings, this.loggerFactory),
                ["ordering:SingleEventEnd"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Ordering.SingleEventEndReader(this.cache, this, this.settings, this.loggerFactory),
                ["sequence:SequenceDDiagram"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.SequenceDDiagramReader(this.cache, this, this.settings, this.loggerFactory),
                ["style:BasicLabelStyleDescription"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Style.BasicLabelStyleDescriptionReader(this.cache, this, this.settings, this.loggerFactory),
                ["style:BeginLabelStyleDescription"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Style.BeginLabelStyleDescriptionReader(this.cache, this, this.settings, this.loggerFactory),
                ["style:BorderedStyleDescription"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Style.BorderedStyleDescriptionReader(this.cache, this, this.settings, this.loggerFactory),
                ["style:BracketEdgeStyleDescription"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Style.BracketEdgeStyleDescriptionReader(this.cache, this, this.settings, this.loggerFactory),
                ["style:BundledImageDescription"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Style.BundledImageDescriptionReader(this.cache, this, this.settings, this.loggerFactory),
                ["style:CenterLabelStyleDescription"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Style.CenterLabelStyleDescriptionReader(this.cache, this, this.settings, this.loggerFactory),
                ["style:CustomStyleDescription"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Style.CustomStyleDescriptionReader(this.cache, this, this.settings, this.loggerFactory),
                ["style:DotDescription"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Style.DotDescriptionReader(this.cache, this, this.settings, this.loggerFactory),
                ["style:EdgeStyleDescription"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Style.EdgeStyleDescriptionReader(this.cache, this, this.settings, this.loggerFactory),
                ["style:EllipseNodeDescription"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Style.EllipseNodeDescriptionReader(this.cache, this, this.settings, this.loggerFactory),
                ["style:EndLabelStyleDescription"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Style.EndLabelStyleDescriptionReader(this.cache, this, this.settings, this.loggerFactory),
                ["style:FlatContainerStyleDescription"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Style.FlatContainerStyleDescriptionReader(this.cache, this, this.settings, this.loggerFactory),
                ["style:GaugeCompositeStyleDescription"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Style.GaugeCompositeStyleDescriptionReader(this.cache, this, this.settings, this.loggerFactory),
                ["style:GaugeSectionDescription"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Style.GaugeSectionDescriptionReader(this.cache, this, this.settings, this.loggerFactory),
                ["style:LabelBorderStyleDescription"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Style.LabelBorderStyleDescriptionReader(this.cache, this, this.settings, this.loggerFactory),
                ["style:LabelBorderStyles"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Style.LabelBorderStylesReader(this.cache, this, this.settings, this.loggerFactory),
                ["style:LabelStyleDescription"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Style.LabelStyleDescriptionReader(this.cache, this, this.settings, this.loggerFactory),
                ["style:LozengeNodeDescription"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Style.LozengeNodeDescriptionReader(this.cache, this, this.settings, this.loggerFactory),
                ["style:NoteDescription"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Style.NoteDescriptionReader(this.cache, this, this.settings, this.loggerFactory),
                ["style:ShapeContainerStyleDescription"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Style.ShapeContainerStyleDescriptionReader(this.cache, this, this.settings, this.loggerFactory),
                ["style:SquareDescription"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Style.SquareDescriptionReader(this.cache, this, this.settings, this.loggerFactory),
                ["style:TooltipStyleDescription"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Style.TooltipStyleDescriptionReader(this.cache, this, this.settings, this.loggerFactory),
                ["style:WorkspaceImageDescription"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Style.WorkspaceImageDescriptionReader(this.cache, this, this.settings, this.loggerFactory),
                ["table:DCell"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Table.DCellReader(this.cache, this, this.settings, this.loggerFactory),
                ["table:DCellStyle"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Table.DCellStyleReader(this.cache, this, this.settings, this.loggerFactory),
                ["table:DFeatureColumn"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Table.DFeatureColumnReader(this.cache, this, this.settings, this.loggerFactory),
                ["table:DLine"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Table.DLineReader(this.cache, this, this.settings, this.loggerFactory),
                ["table:DTable"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Table.DTableReader(this.cache, this, this.settings, this.loggerFactory),
                ["table:DTableElementStyle"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Table.DTableElementStyleReader(this.cache, this, this.settings, this.loggerFactory),
                ["table:DTargetColumn"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Table.DTargetColumnReader(this.cache, this, this.settings, this.loggerFactory),
                ["template:TAbstractMapping"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Template.TAbstractMappingReader(this.cache, this, this.settings, this.loggerFactory),
                ["template:TBasicMessageMapping"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Template.TBasicMessageMappingReader(this.cache, this, this.settings, this.loggerFactory),
                ["template:TConditionalExecutionStyle"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Template.TConditionalExecutionStyleReader(this.cache, this, this.settings, this.loggerFactory),
                ["template:TConditionalLifelineStyle"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Template.TConditionalLifelineStyleReader(this.cache, this, this.settings, this.loggerFactory),
                ["template:TConditionalMessageStyle"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Template.TConditionalMessageStyleReader(this.cache, this, this.settings, this.loggerFactory),
                ["template:TCreationMessageMapping"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Template.TCreationMessageMappingReader(this.cache, this, this.settings, this.loggerFactory),
                ["template:TDestructionMessageMapping"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Template.TDestructionMessageMappingReader(this.cache, this, this.settings, this.loggerFactory),
                ["template:TExecutionMapping"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Template.TExecutionMappingReader(this.cache, this, this.settings, this.loggerFactory),
                ["template:TExecutionStyle"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Template.TExecutionStyleReader(this.cache, this, this.settings, this.loggerFactory),
                ["template:TLifelineMapping"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Template.TLifelineMappingReader(this.cache, this, this.settings, this.loggerFactory),
                ["template:TLifelineStyle"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Template.TLifelineStyleReader(this.cache, this, this.settings, this.loggerFactory),
                ["template:TMessageStyle"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Template.TMessageStyleReader(this.cache, this, this.settings, this.loggerFactory),
                ["template:TReturnMessageMapping"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Template.TReturnMessageMappingReader(this.cache, this, this.settings, this.loggerFactory),
                ["template:TSequenceDiagram"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Template.TSequenceDiagramReader(this.cache, this, this.settings, this.loggerFactory),
                ["template:TTransformer"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Template.TTransformerReader(this.cache, this, this.settings, this.loggerFactory),
                ["tool:AcceleoVariable"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Tool.AcceleoVariableReader(this.cache, this, this.settings, this.loggerFactory),
                ["tool:BehaviorTool"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Tool.BehaviorToolReader(this.cache, this, this.settings, this.loggerFactory),
                ["tool:Case"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Tool.CaseReader(this.cache, this, this.settings, this.loggerFactory),
                ["tool:ChangeContext"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Tool.ChangeContextReader(this.cache, this, this.settings, this.loggerFactory),
                ["tool:CombinedFragmentCreationTool"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Description.Tool.CombinedFragmentCreationToolReader(this.cache, this, this.settings, this.loggerFactory),
                ["tool:ContainerCreationDescription"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Tool.ContainerCreationDescriptionReader(this.cache, this, this.settings, this.loggerFactory),
                ["tool:ContainerDropDescription"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Tool.ContainerDropDescriptionReader(this.cache, this, this.settings, this.loggerFactory),
                ["tool:ContainerViewVariable"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Tool.ContainerViewVariableReader(this.cache, this, this.settings, this.loggerFactory),
                ["tool:CreateEdgeView"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Tool.CreateEdgeViewReader(this.cache, this, this.settings, this.loggerFactory),
                ["tool:CreateInstance"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Tool.CreateInstanceReader(this.cache, this, this.settings, this.loggerFactory),
                ["tool:CreateView"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Tool.CreateViewReader(this.cache, this, this.settings, this.loggerFactory),
                ["tool:Default"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Tool.DefaultReader(this.cache, this, this.settings, this.loggerFactory),
                ["tool:DeleteElementDescription"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Tool.DeleteElementDescriptionReader(this.cache, this, this.settings, this.loggerFactory),
                ["tool:DeleteHook"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Tool.DeleteHookReader(this.cache, this, this.settings, this.loggerFactory),
                ["tool:DeleteHookParameter"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Tool.DeleteHookParameterReader(this.cache, this, this.settings, this.loggerFactory),
                ["tool:DeleteView"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Tool.DeleteViewReader(this.cache, this, this.settings, this.loggerFactory),
                ["tool:DiagramCreationDescription"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Tool.DiagramCreationDescriptionReader(this.cache, this, this.settings, this.loggerFactory),
                ["tool:DiagramNavigationDescription"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Tool.DiagramNavigationDescriptionReader(this.cache, this, this.settings, this.loggerFactory),
                ["tool:DirectEditLabel"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Tool.DirectEditLabelReader(this.cache, this, this.settings, this.loggerFactory),
                ["tool:DoubleClickDescription"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Tool.DoubleClickDescriptionReader(this.cache, this, this.settings, this.loggerFactory),
                ["tool:DropContainerVariable"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Tool.DropContainerVariableReader(this.cache, this, this.settings, this.loggerFactory),
                ["tool:EdgeCreationDescription"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Tool.EdgeCreationDescriptionReader(this.cache, this, this.settings, this.loggerFactory),
                ["tool:EditMaskVariables"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Tool.EditMaskVariablesReader(this.cache, this, this.settings, this.loggerFactory),
                ["tool:ElementDeleteVariable"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Tool.ElementDeleteVariableReader(this.cache, this, this.settings, this.loggerFactory),
                ["tool:ElementDoubleClickVariable"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Tool.ElementDoubleClickVariableReader(this.cache, this, this.settings, this.loggerFactory),
                ["tool:ElementDropVariable"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Tool.ElementDropVariableReader(this.cache, this, this.settings, this.loggerFactory),
                ["tool:ElementSelectVariable"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Tool.ElementSelectVariableReader(this.cache, this, this.settings, this.loggerFactory),
                ["tool:ElementVariable"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Tool.ElementVariableReader(this.cache, this, this.settings, this.loggerFactory),
                ["tool:ElementViewVariable"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Tool.ElementViewVariableReader(this.cache, this, this.settings, this.loggerFactory),
                ["tool:ExecutionCreationTool"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Description.Tool.ExecutionCreationToolReader(this.cache, this, this.settings, this.loggerFactory),
                ["tool:ExternalJavaAction"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Tool.ExternalJavaActionReader(this.cache, this, this.settings, this.loggerFactory),
                ["tool:ExternalJavaActionCall"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Tool.ExternalJavaActionCallReader(this.cache, this, this.settings, this.loggerFactory),
                ["tool:ExternalJavaActionParameter"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Tool.ExternalJavaActionParameterReader(this.cache, this, this.settings, this.loggerFactory),
                ["tool:FeatureChangeListener"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Tool.FeatureChangeListenerReader(this.cache, this, this.settings, this.loggerFactory),
                ["tool:For"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Tool.ForReader(this.cache, this, this.settings, this.loggerFactory),
                ["tool:GateCreationTool"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Description.Tool.GateCreationToolReader(this.cache, this, this.settings, this.loggerFactory),
                ["tool:GroupMenu"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Tool.GroupMenuReader(this.cache, this, this.settings, this.loggerFactory),
                ["tool:If"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Tool.IfReader(this.cache, this, this.settings, this.loggerFactory),
                ["tool:InitEdgeCreationOperation"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Tool.InitEdgeCreationOperationReader(this.cache, this, this.settings, this.loggerFactory),
                ["tool:InitialContainerDropOperation"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Tool.InitialContainerDropOperationReader(this.cache, this, this.settings, this.loggerFactory),
                ["tool:InitialNodeCreationOperation"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Tool.InitialNodeCreationOperationReader(this.cache, this, this.settings, this.loggerFactory),
                ["tool:InitialOperation"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Tool.InitialOperationReader(this.cache, this, this.settings, this.loggerFactory),
                ["tool:InstanceRoleCreationTool"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Description.Tool.InstanceRoleCreationToolReader(this.cache, this, this.settings, this.loggerFactory),
                ["tool:InstanceRoleReorderTool"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Description.Tool.InstanceRoleReorderToolReader(this.cache, this, this.settings, this.loggerFactory),
                ["tool:InteractionUseCreationTool"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Description.Tool.InteractionUseCreationToolReader(this.cache, this, this.settings, this.loggerFactory),
                ["tool:Let"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Tool.LetReader(this.cache, this, this.settings, this.loggerFactory),
                ["tool:LifelineCreationTool"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Description.Tool.LifelineCreationToolReader(this.cache, this, this.settings, this.loggerFactory),
                ["tool:MenuItemDescriptionReference"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Tool.MenuItemDescriptionReferenceReader(this.cache, this, this.settings, this.loggerFactory),
                ["tool:MessageCreationTool"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Description.Tool.MessageCreationToolReader(this.cache, this, this.settings, this.loggerFactory),
                ["tool:MoveElement"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Tool.MoveElementReader(this.cache, this, this.settings, this.loggerFactory),
                ["tool:NameVariable"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Tool.NameVariableReader(this.cache, this, this.settings, this.loggerFactory),
                ["tool:Navigation"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Tool.NavigationReader(this.cache, this, this.settings, this.loggerFactory),
                ["tool:NodeCreationDescription"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Tool.NodeCreationDescriptionReader(this.cache, this, this.settings, this.loggerFactory),
                ["tool:NodeCreationVariable"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Tool.NodeCreationVariableReader(this.cache, this, this.settings, this.loggerFactory),
                ["tool:ObservationPointCreationTool"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Description.Tool.ObservationPointCreationToolReader(this.cache, this, this.settings, this.loggerFactory),
                ["tool:OperandCreationTool"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Description.Tool.OperandCreationToolReader(this.cache, this, this.settings, this.loggerFactory),
                ["tool:OperationAction"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Tool.OperationActionReader(this.cache, this, this.settings, this.loggerFactory),
                ["tool:PaneBasedSelectionWizardDescription"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Tool.PaneBasedSelectionWizardDescriptionReader(this.cache, this, this.settings, this.loggerFactory),
                ["tool:PasteDescription"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Tool.PasteDescriptionReader(this.cache, this, this.settings, this.loggerFactory),
                ["tool:PopupMenu"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Tool.PopupMenuReader(this.cache, this, this.settings, this.loggerFactory),
                ["tool:ReconnectEdgeDescription"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Tool.ReconnectEdgeDescriptionReader(this.cache, this, this.settings, this.loggerFactory),
                ["tool:RemoveElement"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Tool.RemoveElementReader(this.cache, this, this.settings, this.loggerFactory),
                ["tool:ReorderTool"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Description.Tool.ReorderToolReader(this.cache, this, this.settings, this.loggerFactory),
                ["tool:RequestDescription"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Tool.RequestDescriptionReader(this.cache, this, this.settings, this.loggerFactory),
                ["tool:SelectContainerVariable"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Tool.SelectContainerVariableReader(this.cache, this, this.settings, this.loggerFactory),
                ["tool:SelectModelElementVariable"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Tool.SelectModelElementVariableReader(this.cache, this, this.settings, this.loggerFactory),
                ["tool:SelectionWizardDescription"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Tool.SelectionWizardDescriptionReader(this.cache, this, this.settings, this.loggerFactory),
                ["tool:SequenceDiagramToolDescription"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Description.Tool.SequenceDiagramToolDescriptionReader(this.cache, this, this.settings, this.loggerFactory),
                ["tool:SetObject"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Tool.SetObjectReader(this.cache, this, this.settings, this.loggerFactory),
                ["tool:SetValue"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Tool.SetValueReader(this.cache, this, this.settings, this.loggerFactory),
                ["tool:SourceEdgeCreationVariable"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Tool.SourceEdgeCreationVariableReader(this.cache, this, this.settings, this.loggerFactory),
                ["tool:SourceEdgeViewCreationVariable"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Tool.SourceEdgeViewCreationVariableReader(this.cache, this, this.settings, this.loggerFactory),
                ["tool:StateCreationTool"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Sequence.Description.Tool.StateCreationToolReader(this.cache, this, this.settings, this.loggerFactory),
                ["tool:Switch"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Tool.SwitchReader(this.cache, this, this.settings, this.loggerFactory),
                ["tool:TargetEdgeCreationVariable"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Tool.TargetEdgeCreationVariableReader(this.cache, this, this.settings, this.loggerFactory),
                ["tool:TargetEdgeViewCreationVariable"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Tool.TargetEdgeViewCreationVariableReader(this.cache, this, this.settings, this.loggerFactory),
                ["tool:ToolDescription"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Tool.ToolDescriptionReader(this.cache, this, this.settings, this.loggerFactory),
                ["tool:ToolFilterDescription"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Tool.ToolFilterDescriptionReader(this.cache, this, this.settings, this.loggerFactory),
                ["tool:ToolGroup"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Tool.ToolGroupReader(this.cache, this, this.settings, this.loggerFactory),
                ["tool:ToolGroupExtension"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Tool.ToolGroupExtensionReader(this.cache, this, this.settings, this.loggerFactory),
                ["tool:ToolSection"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Diagram.Description.Tool.ToolSectionReader(this.cache, this, this.settings, this.loggerFactory),
                ["tool:Unset"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Tool.UnsetReader(this.cache, this, this.settings, this.loggerFactory),
                ["validation:RuleAudit"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Validation.RuleAuditReader(this.cache, this, this.settings, this.loggerFactory),
                ["validation:SemanticValidationRule"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Validation.SemanticValidationRuleReader(this.cache, this, this.settings, this.loggerFactory),
                ["validation:ValidationFix"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Validation.ValidationFixReader(this.cache, this, this.settings, this.loggerFactory),
                ["validation:ValidationSet"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Validation.ValidationSetReader(this.cache, this, this.settings, this.loggerFactory),
                ["validation:ViewValidationRule"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.Description.Validation.ViewValidationRuleReader(this.cache, this, this.settings, this.loggerFactory),
                ["viewpoint:BasicLabelStyle"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.BasicLabelStyleReader(this.cache, this, this.settings, this.loggerFactory),
                ["viewpoint:DAnalysis"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.DAnalysisReader(this.cache, this, this.settings, this.loggerFactory),
                ["viewpoint:DAnalysisCustomData"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.DAnalysisCustomDataReader(this.cache, this, this.settings, this.loggerFactory),
                ["viewpoint:DAnalysisSessionEObject"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.DAnalysisSessionEObjectReader(this.cache, this, this.settings, this.loggerFactory),
                ["viewpoint:DFile"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.DFileReader(this.cache, this, this.settings, this.loggerFactory),
                ["viewpoint:DFolder"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.DFolderReader(this.cache, this, this.settings, this.loggerFactory),
                ["viewpoint:DModel"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.DModelReader(this.cache, this, this.settings, this.loggerFactory),
                ["viewpoint:DProject"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.DProjectReader(this.cache, this, this.settings, this.loggerFactory),
                ["viewpoint:DRepresentationDescriptor"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.DRepresentationDescriptorReader(this.cache, this, this.settings, this.loggerFactory),
                ["viewpoint:DResourceContainer"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.DResourceContainerReader(this.cache, this, this.settings, this.loggerFactory),
                ["viewpoint:DView"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.DViewReader(this.cache, this, this.settings, this.loggerFactory),
                ["viewpoint:Decoration"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.DecorationReader(this.cache, this, this.settings, this.loggerFactory),
                ["viewpoint:LabelStyle"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.LabelStyleReader(this.cache, this, this.settings, this.loggerFactory),
                ["viewpoint:MetaModelExtension"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.MetaModelExtensionReader(this.cache, this, this.settings, this.loggerFactory),
                ["viewpoint:SessionManagerEObject"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.SessionManagerEObjectReader(this.cache, this, this.settings, this.loggerFactory),
                ["viewpoint:ToolGroupInstance"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.ToolGroupInstanceReader(this.cache, this, this.settings, this.loggerFactory),
                ["viewpoint:ToolInstance"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.ToolInstanceReader(this.cache, this, this.settings, this.loggerFactory),
                ["viewpoint:ToolSectionInstance"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.ToolSectionInstanceReader(this.cache, this, this.settings, this.loggerFactory),
                ["viewpoint:UIState"] = () => new Auriga.Xmi.Diagram.AutoGenXmiReaders.Viewpoint.UIStateReader(this.cache, this, this.settings, this.loggerFactory),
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
