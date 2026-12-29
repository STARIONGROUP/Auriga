// ------------------------------------------------------------------------------------------------
// <copyright file="CsDerivedExtensionsTestFixture.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Extensions.Tests
{
    using Auriga.Core;
    using Auriga.Model.Cs;
    using Auriga.Model.Ctx;
    using Auriga.Model.Epbs;
    using Auriga.Model.Fa;
    using Auriga.Model.Information;
    using Auriga.Model.La;
    using Auriga.Model.Pa;
    using Auriga.Model.Pa.Deployment;

    using NUnit.Framework;

    /// <summary>
    /// Tests the derived features of the package <c>cs</c>.
    /// </summary>
    [TestFixture]
    public class CsDerivedExtensionsTestFixture
    {
        [Test]
        public void Verify_that_the_allocations_of_an_architecture_are_found()
        {
            var logical = new LogicalArchitecture { Id = "logical" };
            var physical = new PhysicalArchitecture { Id = "physical" };
            var realization = new LogicalArchitectureRealization { Id = "realization", SourceElement = physical, TargetElement = logical };
            physical.OwnedLogicalArchitectureRealizations.Add(realization);

            var index = ModelIndex.Create(new IAurigaElement[] { logical, physical });

            Assert.Multiple(() =>
            {
                Assert.That(physical.QueryProvisionedArchitectureAllocations(index), Is.EqualTo(new[] { realization }));
                Assert.That(physical.QueryProvisioningArchitectureAllocations(index), Is.Empty);
                Assert.That(logical.QueryProvisioningArchitectureAllocations(index), Is.EqualTo(new[] { realization }));
                Assert.That(logical.QueryProvisionedArchitectureAllocations(index), Is.Empty);
                Assert.That(physical.QueryAllocatedArchitectures(index), Is.EqualTo(new[] { logical }));
                Assert.That(logical.QueryAllocatedArchitectures(index), Is.Empty);
                Assert.That(logical.QueryAllocatingArchitectures(index), Is.EqualTo(new[] { physical }));
                Assert.That(physical.QueryAllocatingArchitectures(index), Is.Empty);
                Assert.That(realization.QueryAllocatedArchitecture(index), Is.SameAs(logical));
                Assert.That(realization.QueryAllocatingArchitecture(index), Is.SameAs(physical));
                Assert.That(new LogicalArchitectureRealization().QueryAllocatedArchitecture(index), Is.Null);
                Assert.That(new LogicalArchitectureRealization().QueryAllocatingArchitecture(index), Is.Null);
            });
        }

        [Test]
        public void Verify_that_the_system_of_an_architecture_is_found()
        {
            var systemAnalysis = new SystemAnalysis { Id = "sa", OwnedSystemComponentPkg = new SystemComponentPkg { Id = "sa-pkg" } };
            var systemActor = new SystemComponent { Id = "sa-actor", Actor = true };
            var system = new SystemComponent { Id = "sa-system" };
            systemAnalysis.OwnedSystemComponentPkg.OwnedSystemComponents.Add(systemActor);
            systemAnalysis.OwnedSystemComponentPkg.OwnedSystemComponents.Add(system);

            var logical = new LogicalArchitecture { Id = "la", OwnedLogicalComponentPkg = new LogicalComponentPkg { Id = "la-pkg" } };
            var logicalSystem = new LogicalComponent { Id = "la-system" };
            logical.OwnedLogicalComponentPkg.OwnedLogicalComponents.Add(logicalSystem);

            var physical = new PhysicalArchitecture { Id = "pa", OwnedPhysicalComponentPkg = new PhysicalComponentPkg { Id = "pa-pkg" } };
            var physicalSystem = new PhysicalComponent { Id = "pa-system" };
            physical.OwnedPhysicalComponentPkg.OwnedPhysicalComponents.Add(physicalSystem);

            var epbs = new EPBSArchitecture { Id = "epbs", OwnedConfigurationItemPkg = new ConfigurationItemPkg { Id = "epbs-pkg" } };
            var item = new ConfigurationItem { Id = "epbs-system" };
            epbs.OwnedConfigurationItemPkg.OwnedConfigurationItems.Add(item);

            var onlyActors = new LogicalArchitecture { Id = "actors", OwnedLogicalComponentPkg = new LogicalComponentPkg { Id = "actors-pkg" } };
            onlyActors.OwnedLogicalComponentPkg.OwnedLogicalComponents.Add(new LogicalComponent { Id = "actor", Actor = true });

            var index = ModelIndex.Create(new IAurigaElement[] { systemAnalysis, logical, physical, epbs, onlyActors });

            Assert.Multiple(() =>
            {
                Assert.That(systemAnalysis.QuerySystem(index), Is.SameAs(system));
                Assert.That(logical.QuerySystem(index), Is.SameAs(logicalSystem));
                Assert.That(physical.QuerySystem(index), Is.SameAs(physicalSystem));
                Assert.That(epbs.QuerySystem(index), Is.SameAs(item));
                Assert.That(onlyActors.QuerySystem(index), Is.Null);
                Assert.That(new PhysicalArchitecture().QuerySystem(index), Is.Null);
            });
        }

        [Test]
        public void Verify_that_the_features_of_a_component_are_found()
        {
            var root = new PhysicalComponent { Id = "root" };
            var component = new PhysicalComponent { Id = "component" };
            var componentPort = new ComponentPort { Id = "componentPort" };
            var secondComponentPort = new ComponentPort { Id = "secondComponentPort" };
            var physicalPort = new PhysicalPort { Id = "physicalPort" };
            var containedPart = new Part { Id = "containedPart" };
            var representingPart = new Part { Id = "representingPart", AbstractType = component };
            var provided = new Interface { Id = "provided" };
            var required = new Interface { Id = "required" };

            componentPort.ProvidedInterfaces.Add(provided);
            componentPort.RequiredInterfaces.Add(required);
            secondComponentPort.ProvidedInterfaces.Add(provided);
            component.OwnedFeatures.Add(componentPort);
            component.OwnedFeatures.Add(physicalPort);
            component.OwnedFeatures.Add(containedPart);
            component.OwnedFeatures.Add(secondComponentPort);
            root.OwnedFeatures.Add(representingPart);
            root.OwnedPhysicalComponents.Add(component);

            var index = ModelIndex.Create(new IAurigaElement[] { root, provided, required });

            Assert.Multiple(() =>
            {
                Assert.That(component.QueryContainedComponentPorts(index), Is.EqualTo(new[] { componentPort, secondComponentPort }));
                Assert.That(component.QueryContainedPhysicalPorts(index), Is.EqualTo(new[] { physicalPort }));
                Assert.That(component.QueryContainedParts(index), Is.EqualTo(new[] { containedPart }));
                Assert.That(root.QueryContainedComponentPorts(index), Is.Empty);
                Assert.That(root.QueryContainedPhysicalPorts(index), Is.Empty);
                Assert.That(component.QueryRepresentingParts(index), Is.EqualTo(new[] { representingPart }));
                Assert.That(root.QueryRepresentingParts(index), Is.Empty);

                Assert.That(component.QueryProvidedInterfaces(index), Is.EqualTo(new[] { provided, provided }));
                Assert.That(component.QueryRequiredInterfaces(index), Is.EqualTo(new[] { required }));
                Assert.That(root.QueryProvidedInterfaces(index), Is.Empty);
                Assert.That(root.QueryRequiredInterfaces(index), Is.Empty);
                Assert.That(representingPart.QueryProvidedInterfaces(index), Is.EqualTo(new[] { provided, provided }));
                Assert.That(representingPart.QueryRequiredInterfaces(index), Is.EqualTo(new[] { required }));
                Assert.That(containedPart.QueryProvidedInterfaces(index), Is.Empty);
                Assert.That(containedPart.QueryRequiredInterfaces(index), Is.Empty);

                Assert.That(provided.QueryProvidingComponentPorts(index), Is.EqualTo(new[] { componentPort, secondComponentPort }));
                Assert.That(provided.QueryProvidingComponents(index), Is.EqualTo(new[] { component, component }));
                Assert.That(provided.QueryRequiringComponentPorts(index), Is.Empty);
                Assert.That(provided.QueryRequiringComponents(index), Is.Empty);
                Assert.That(required.QueryRequiringComponentPorts(index), Is.EqualTo(new[] { componentPort }));
                Assert.That(required.QueryRequiringComponents(index), Is.EqualTo(new[] { component }));
                Assert.That(required.QueryProvidingComponentPorts(index), Is.Empty);
            });
        }

        [Test]
        public void Verify_that_the_implemented_and_the_used_interfaces_are_found()
        {
            var component = new LogicalComponent { Id = "component" };
            var implemented = new Interface { Id = "implemented" };
            var used = new Interface { Id = "used" };
            var implementation = new InterfaceImplementation { Id = "implementation", ImplementedInterface = implemented };
            var emptyImplementation = new InterfaceImplementation { Id = "emptyImplementation" };
            var use = new InterfaceUse { Id = "use", UsedInterface = used };
            var emptyUse = new InterfaceUse { Id = "emptyUse" };
            component.OwnedInterfaceImplementations.Add(implementation);
            component.OwnedInterfaceImplementations.Add(emptyImplementation);
            component.OwnedInterfaceUses.Add(use);
            component.OwnedInterfaceUses.Add(emptyUse);

            var index = ModelIndex.Create(new IAurigaElement[] { component, implemented, used });

            Assert.Multiple(() =>
            {
                Assert.That(component.QueryImplementedInterfaceLinks(index), Is.EqualTo(new[] { implementation, emptyImplementation }));
                Assert.That(component.QueryImplementedInterfaces(index), Is.EqualTo(new[] { implemented }));
                Assert.That(component.QueryUsedInterfaceLinks(index), Is.EqualTo(new[] { use, emptyUse }));
                Assert.That(component.QueryUsedInterfaces(index), Is.EqualTo(new[] { used }));
                Assert.That(new LogicalComponent().QueryImplementedInterfaces(index), Is.Empty);
                Assert.That(new LogicalComponent().QueryUsedInterfaces(index), Is.Empty);

                Assert.That(implemented.QueryInterfaceImplementations(index), Is.EqualTo(new[] { implementation }));
                Assert.That(implemented.QueryImplementorComponents(index), Is.EqualTo(new[] { component }));
                Assert.That(implemented.QueryInterfaceUses(index), Is.Empty);
                Assert.That(implemented.QueryUserComponents(index), Is.Empty);
                Assert.That(used.QueryInterfaceUses(index), Is.EqualTo(new[] { use }));
                Assert.That(used.QueryUserComponents(index), Is.EqualTo(new[] { component }));
                Assert.That(used.QueryInterfaceImplementations(index), Is.Empty);
                Assert.That(used.QueryImplementorComponents(index), Is.Empty);

                Assert.That(implementation.QueryInterfaceImplementor(index), Is.SameAs(component));
                Assert.That(new InterfaceImplementation().QueryInterfaceImplementor(index), Is.Null);
                Assert.That(use.QueryInterfaceUser(index), Is.SameAs(component));
                Assert.That(new InterfaceUse().QueryInterfaceUser(index), Is.Null);
            });
        }

        [Test]
        public void Verify_that_the_realizations_of_a_component_are_found()
        {
            var logical = new LogicalComponent { Id = "logical" };
            var physical = new PhysicalComponent { Id = "physical" };
            var realization = new ComponentRealization { Id = "realization", SourceElement = physical, TargetElement = logical };
            physical.OwnedComponentRealizations.Add(realization);

            var index = ModelIndex.Create(new IAurigaElement[] { logical, physical });

            Assert.Multiple(() =>
            {
                Assert.That(physical.QueryRealizedComponents(index), Is.EqualTo(new[] { logical }));
                Assert.That(physical.QueryRealizingComponents(index), Is.Empty);
                Assert.That(logical.QueryRealizingComponents(index), Is.EqualTo(new[] { physical }));
                Assert.That(logical.QueryRealizedComponents(index), Is.Empty);
                Assert.That(realization.QueryRealizedComponent(index), Is.SameAs(logical));
                Assert.That(realization.QueryRealizingComponent(index), Is.SameAs(physical));
                Assert.That(new ComponentRealization().QueryRealizedComponent(index), Is.Null);
                Assert.That(new ComponentRealization().QueryRealizingComponent(index), Is.Null);
            });
        }

        [Test]
        public void Verify_that_the_allocations_of_an_interface_are_found()
        {
            var context = new Interface { Id = "context" };
            var logical = new Interface { Id = "logical" };
            var physical = new Interface { Id = "physical" };
            var component = new LogicalComponent { Id = "component" };
            var contextRealization = new ContextInterfaceRealization { Id = "contextRealization", SourceElement = logical, TargetElement = context };
            var logicalRealization = new LogicalInterfaceRealization { Id = "logicalRealization", SourceElement = physical, TargetElement = logical };
            var componentAllocation = new ContextInterfaceRealization { Id = "componentAllocation", SourceElement = component, TargetElement = context };
            logical.OwnedInterfaceAllocations.Add(contextRealization);
            physical.OwnedInterfaceAllocations.Add(logicalRealization);
            component.OwnedInterfaceAllocations.Add(componentAllocation);

            var index = ModelIndex.Create(new IAurigaElement[] { context, logical, physical, component });

            Assert.Multiple(() =>
            {
                Assert.That(logical.QueryProvisionedInterfaceAllocations(index), Is.EqualTo(new[] { contextRealization }));
                Assert.That(context.QueryProvisionedInterfaceAllocations(index), Is.Empty);
                Assert.That(logical.QueryAllocatedInterfaces(index), Is.EqualTo(new[] { context }));
                Assert.That(component.QueryAllocatedInterfaces(index), Is.EqualTo(new[] { context }));
                Assert.That(context.QueryAllocatedInterfaces(index), Is.Empty);

                Assert.That(context.QueryProvisioningInterfaceAllocations(index), Is.EquivalentTo(new[] { contextRealization, componentAllocation }));
                Assert.That(physical.QueryProvisioningInterfaceAllocations(index), Is.Empty);
                Assert.That(context.QueryAllocatingInterfaces(index), Is.EqualTo(new[] { logical }));
                Assert.That(context.QueryAllocatingComponents(index), Is.EqualTo(new[] { component }));
                Assert.That(logical.QueryAllocatingInterfaces(index), Is.EqualTo(new[] { physical }));
                Assert.That(logical.QueryAllocatingComponents(index), Is.Empty);
                Assert.That(physical.QueryAllocatingInterfaces(index), Is.Empty);

                Assert.That(logical.QueryRealizedContextInterfaces(index), Is.EqualTo(new[] { context }));
                Assert.That(physical.QueryRealizedContextInterfaces(index), Is.Empty);
                Assert.That(context.QueryRealizingLogicalInterfaces(index), Is.EqualTo(new[] { logical }));
                Assert.That(logical.QueryRealizingLogicalInterfaces(index), Is.Empty);
                Assert.That(physical.QueryRealizedLogicalInterfaces(index), Is.EqualTo(new[] { logical }));
                Assert.That(logical.QueryRealizedLogicalInterfaces(index), Is.Empty);
                Assert.That(logical.QueryRealizingPhysicalInterfaces(index), Is.EqualTo(new[] { physical }));
                Assert.That(context.QueryRealizingPhysicalInterfaces(index), Is.Empty);

                Assert.That(contextRealization.QueryAllocatedInterface(index), Is.SameAs(context));
                Assert.That(contextRealization.QueryAllocatingInterfaceAllocator(index), Is.SameAs(logical));
                Assert.That(componentAllocation.QueryAllocatingInterfaceAllocator(index), Is.SameAs(component));
                Assert.That(new ContextInterfaceRealization().QueryAllocatedInterface(index), Is.Null);
                Assert.That(new ContextInterfaceRealization().QueryAllocatingInterfaceAllocator(index), Is.Null);
            });
        }

        [Test]
        public void Verify_that_the_exchange_items_of_an_interface_are_found()
        {
            var element = new Interface { Id = "interface" };
            var item = new ExchangeItem { Id = "item" };
            var allocation = new ExchangeItemAllocation { Id = "allocation", AllocatedItem = item };
            var emptyAllocation = new ExchangeItemAllocation { Id = "emptyAllocation" };
            element.OwnedExchangeItemAllocations.Add(allocation);
            element.OwnedExchangeItemAllocations.Add(emptyAllocation);

            var index = ModelIndex.Create(new IAurigaElement[] { element, item });

            Assert.Multiple(() =>
            {
                Assert.That(element.QueryExchangeItems(index), Is.EqualTo(new[] { item }));
                Assert.That(new Interface().QueryExchangeItems(index), Is.Empty);
                Assert.That(allocation.QueryAllocatingInterface(index), Is.SameAs(element));
                Assert.That(new ExchangeItemAllocation().QueryAllocatingInterface(index), Is.Null);
            });
        }

        [Test]
        public void Verify_that_the_deployments_of_a_part_are_found()
        {
            var root = new PhysicalComponent { Id = "root" };
            var node = new Part { Id = "node" };
            var deployed = new Part { Id = "deployed" };
            var link = new PartDeploymentLink { Id = "link", Location = node, DeployedElement = deployed };
            root.OwnedFeatures.Add(node);
            root.OwnedFeatures.Add(deployed);
            node.OwnedDeploymentLinks.Add(link);

            var index = ModelIndex.Create(root);

            Assert.Multiple(() =>
            {
                Assert.That(node.QueryDeploymentLinks(index), Is.EqualTo(new[] { link }));
                Assert.That(node.QueryDeployingLinks(index), Is.Empty);
                Assert.That(deployed.QueryDeployingLinks(index), Is.EqualTo(new[] { link }));
                Assert.That(deployed.QueryDeploymentLinks(index), Is.Empty);
                Assert.That(node.QueryDeployedParts(index), Is.EqualTo(new[] { deployed }));
                Assert.That(node.QueryDeployingParts(index), Is.Empty);
                Assert.That(deployed.QueryDeployingParts(index), Is.EqualTo(new[] { node }));
                Assert.That(deployed.QueryDeployedParts(index), Is.Empty);
            });
        }

        [Test]
        public void Verify_that_the_ends_and_the_categories_of_a_physical_link_are_found()
        {
            var root = new PhysicalComponent { Id = "root" };
            var first = new PhysicalPort { Id = "first" };
            var second = new PhysicalPort { Id = "second" };
            var unused = new PhysicalPort { Id = "unused" };
            var linkEnd = new PhysicalLinkEnd { Id = "linkEnd", Port = second };
            var link = new PhysicalLink { Id = "link" };
            var loose = new PhysicalLink { Id = "loose" };
            var category = new PhysicalLinkCategory { Id = "category" };
            link.LinkEnds.Add(first);
            link.LinkEnds.Add(linkEnd);
            link.OwnedPhysicalLinkEnds.Add(linkEnd);
            category.Links.Add(link);
            root.OwnedFeatures.Add(first);
            root.OwnedFeatures.Add(second);
            root.OwnedFeatures.Add(unused);
            root.OwnedPhysicalLinks.Add(link);
            root.OwnedPhysicalLinks.Add(loose);
            root.OwnedPhysicalLinkCategories.Add(category);

            var index = ModelIndex.Create(root);

            Assert.Multiple(() =>
            {
                Assert.That(first.QueryInvolvedLinks(index), Is.EqualTo(new[] { link }));
                Assert.That(second.QueryInvolvedLinks(index), Is.EqualTo(new[] { link }));
                Assert.That(linkEnd.QueryInvolvedLinks(index), Is.EqualTo(new[] { link }));
                Assert.That(unused.QueryInvolvedLinks(index), Is.Empty);

                Assert.That(link.QuerySourcePhysicalPort(index), Is.SameAs(first));
                Assert.That(link.QueryTargetPhysicalPort(index), Is.SameAs(second));
                Assert.That(loose.QuerySourcePhysicalPort(index), Is.Null);
                Assert.That(loose.QueryTargetPhysicalPort(index), Is.Null);

                Assert.That(link.QueryCategories(index), Is.EqualTo(new[] { category }));
                Assert.That(loose.QueryCategories(index), Is.Empty);
            });
        }

        [Test]
        public void Verify_that_the_realizations_of_a_physical_link_and_of_a_physical_port_are_found()
        {
            var root = new PhysicalComponent { Id = "root" };
            var realizedLink = new PhysicalLink { Id = "realizedLink" };
            var realizingLink = new PhysicalLink { Id = "realizingLink" };
            var linkRealization = new PhysicalLinkRealization { Id = "linkRealization", SourceElement = realizingLink, TargetElement = realizedLink };
            var realizedPort = new PhysicalPort { Id = "realizedPort" };
            var realizingPort = new PhysicalPort { Id = "realizingPort" };
            var portRealization = new PhysicalPortRealization { Id = "portRealization", SourceElement = realizingPort, TargetElement = realizedPort };
            var componentPort = new ComponentPort { Id = "componentPort" };
            var otherComponentPort = new ComponentPort { Id = "otherComponentPort" };
            var allocation = new ComponentPortAllocation { Id = "allocation", SourceElement = realizingPort, TargetElement = componentPort };
            var allocationEnd = new ComponentPortAllocationEnd { Id = "allocationEnd", Port = otherComponentPort };
            var allocationWithEnd = new ComponentPortAllocation { Id = "allocationWithEnd", SourceElement = realizingPort, TargetElement = allocationEnd };

            realizingLink.OwnedPhysicalLinkRealizations.Add(linkRealization);
            realizingPort.OwnedPhysicalPortRealizations.Add(portRealization);
            realizingPort.OwnedComponentPortAllocations.Add(allocation);
            realizingPort.OwnedComponentPortAllocations.Add(allocationWithEnd);
            allocationWithEnd.OwnedComponentPortAllocationEnds.Add(allocationEnd);
            root.OwnedPhysicalLinks.Add(realizedLink);
            root.OwnedPhysicalLinks.Add(realizingLink);
            root.OwnedFeatures.Add(realizedPort);
            root.OwnedFeatures.Add(realizingPort);
            root.OwnedFeatures.Add(componentPort);
            root.OwnedFeatures.Add(otherComponentPort);

            var index = ModelIndex.Create(root);

            Assert.Multiple(() =>
            {
                Assert.That(realizingLink.QueryRealizedPhysicalLinks(index), Is.EqualTo(new[] { realizedLink }));
                Assert.That(realizingLink.QueryRealizingPhysicalLinks(index), Is.Empty);
                Assert.That(realizedLink.QueryRealizingPhysicalLinks(index), Is.EqualTo(new[] { realizingLink }));
                Assert.That(realizedLink.QueryRealizedPhysicalLinks(index), Is.Empty);

                Assert.That(realizingPort.QueryRealizedPhysicalPorts(index), Is.EqualTo(new[] { realizedPort }));
                Assert.That(realizingPort.QueryRealizingPhysicalPorts(index), Is.Empty);
                Assert.That(realizedPort.QueryRealizingPhysicalPorts(index), Is.EqualTo(new[] { realizingPort }));
                Assert.That(realizedPort.QueryRealizedPhysicalPorts(index), Is.Empty);

                Assert.That(realizingPort.QueryAllocatedComponentPorts(index), Is.EqualTo(new[] { componentPort, otherComponentPort }));
                Assert.That(realizedPort.QueryAllocatedComponentPorts(index), Is.Empty);
            });
        }

        [Test]
        public void Verify_that_the_steps_of_a_physical_path_are_found()
        {
            var root = new PhysicalComponent { Id = "root" };
            var component = new PhysicalComponent { Id = "component" };
            var part = new Part { Id = "part", AbstractType = component };
            var link = new PhysicalLink { Id = "link" };
            var path = new PhysicalPath { Id = "path" };
            var otherPath = new PhysicalPath { Id = "otherPath" };
            var first = new PhysicalPathInvolvement { Id = "first", Involved = part };
            var second = new PhysicalPathInvolvement { Id = "second", Involved = link };
            var reference = new PhysicalPathReference { Id = "reference", Involved = otherPath };
            var empty = new PhysicalPathInvolvement { Id = "empty" };
            var foreign = new PhysicalPathInvolvement { Id = "foreign", Involved = part };

            first.NextInvolvements.Add(second);
            foreign.NextInvolvements.Add(second);
            path.OwnedPhysicalPathInvolvements.Add(first);
            path.OwnedPhysicalPathInvolvements.Add(second);
            path.OwnedPhysicalPathInvolvements.Add(reference);
            path.OwnedPhysicalPathInvolvements.Add(empty);
            otherPath.OwnedPhysicalPathInvolvements.Add(foreign);
            root.OwnedPhysicalComponents.Add(component);
            root.OwnedFeatures.Add(part);
            root.OwnedPhysicalLinks.Add(link);
            root.OwnedPhysicalPath.Add(path);
            root.OwnedPhysicalPath.Add(otherPath);

            var index = ModelIndex.Create(root);

            Assert.Multiple(() =>
            {
                Assert.That(path.QueryFirstPhysicalPathInvolvements(index), Is.EqualTo(new IPhysicalPathInvolvement[] { first, reference }));
                Assert.That(new PhysicalPath().QueryFirstPhysicalPathInvolvements(index), Is.Empty);

                Assert.That(second.QueryPreviousInvolvements(index), Is.EqualTo(new[] { first }));
                Assert.That(first.QueryPreviousInvolvements(index), Is.Empty);
                Assert.That(new PhysicalPathInvolvement().QueryPreviousInvolvements(index), Is.Empty);

                Assert.That(first.QueryInvolvedElement(index), Is.SameAs(part));
                Assert.That(second.QueryInvolvedElement(index), Is.SameAs(link));
                Assert.That(empty.QueryInvolvedElement(index), Is.Null);
                Assert.That(first.QueryInvolvedComponent(index), Is.SameAs(component));
                Assert.That(second.QueryInvolvedComponent(index), Is.Null);

                Assert.That(reference.QueryReferencedPhysicalPath(index), Is.SameAs(otherPath));
                Assert.That(new PhysicalPathReference().QueryReferencedPhysicalPath(index), Is.Null);
            });
        }

        [Test]
        public void Verify_that_the_realizations_of_a_physical_path_are_found()
        {
            var root = new PhysicalComponent { Id = "root" };
            var realized = new PhysicalPath { Id = "realized" };
            var realizing = new PhysicalPath { Id = "realizing" };
            var realization = new PhysicalPathRealization { Id = "realization", SourceElement = realizing, TargetElement = realized };
            realizing.OwnedPhysicalPathRealizations.Add(realization);
            root.OwnedPhysicalPath.Add(realized);
            root.OwnedPhysicalPath.Add(realizing);

            var index = ModelIndex.Create(root);

            Assert.Multiple(() =>
            {
                Assert.That(realizing.QueryRealizedPhysicalPaths(index), Is.EqualTo(new[] { realized }));
                Assert.That(realizing.QueryRealizingPhysicalPaths(index), Is.Empty);
                Assert.That(realized.QueryRealizingPhysicalPaths(index), Is.EqualTo(new[] { realizing }));
                Assert.That(realized.QueryRealizedPhysicalPaths(index), Is.Empty);
            });
        }

        [Test]
        public void Verify_that_the_configuration_items_of_a_physical_artifact_are_found()
        {
            var item = new ConfigurationItem { Id = "item" };
            var root = new PhysicalComponent { Id = "root" };
            var port = new PhysicalPort { Id = "port" };
            var link = new PhysicalLink { Id = "link" };
            var realization = new PhysicalArtifactRealization { Id = "realization", SourceElement = item, TargetElement = port };
            item.OwnedPhysicalArtifactRealizations.Add(realization);
            root.OwnedFeatures.Add(port);
            root.OwnedPhysicalLinks.Add(link);

            var index = ModelIndex.Create(new IAurigaElement[] { item, root });

            Assert.Multiple(() =>
            {
                Assert.That(port.QueryAllocatorConfigurationItems(index), Is.EqualTo(new[] { item }));
                Assert.That(link.QueryAllocatorConfigurationItems(index), Is.Empty);
            });
        }
    }
}
