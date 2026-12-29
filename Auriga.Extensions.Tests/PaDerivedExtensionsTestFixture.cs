// ------------------------------------------------------------------------------------------------
// <copyright file="PaDerivedExtensionsTestFixture.cs" company="Starion Group S.A.">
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
    using Auriga.Model.La;
    using Auriga.Model.Pa;
    using Auriga.Model.Pa.Deployment;

    using NUnit.Framework;

    /// <summary>
    /// Tests the derived features of the package <c>pa</c> and of its package <c>deployment</c>.
    /// </summary>
    [TestFixture]
    public class PaDerivedExtensionsTestFixture
    {
        [Test]
        public void Verify_that_the_packages_and_the_realizations_of_a_physical_architecture_are_found()
        {
            var functions = new PhysicalFunctionPkg { Id = "functions" };
            var capabilities = new CapabilityRealizationPkg { Id = "capabilities" };
            var logicalArchitecture = new LogicalArchitecture { Id = "logicalArchitecture" };
            var architecture = new PhysicalArchitecture { Id = "architecture", OwnedFunctionPkg = functions, OwnedAbstractCapabilityPkg = capabilities };
            var other = new PhysicalArchitecture { Id = "other", OwnedFunctionPkg = new LogicalFunctionPkg(), OwnedAbstractCapabilityPkg = new CapabilityPkg() };
            var breakdown = new EPBSArchitecture { Id = "breakdown" };
            var down = new LogicalArchitectureRealization { Id = "down", SourceElement = architecture, TargetElement = logicalArchitecture };
            architecture.OwnedLogicalArchitectureRealizations.Add(down);
            breakdown.OwnedPhysicalArchitectureRealizations.Add(new PhysicalArchitectureRealization { Id = "up", SourceElement = breakdown, TargetElement = architecture });

            var index = ModelIndex.Create(new IAurigaElement[] { logicalArchitecture, architecture, other, breakdown });

            Assert.Multiple(() =>
            {
                Assert.That(architecture.QueryContainedPhysicalFunctionPkg(index), Is.SameAs(functions));
                Assert.That(architecture.QueryContainedCapabilityRealizationPkg(index), Is.SameAs(capabilities));
                Assert.That(other.QueryContainedPhysicalFunctionPkg(index), Is.Null);
                Assert.That(other.QueryContainedCapabilityRealizationPkg(index), Is.Null);

                Assert.That(architecture.QueryAllocatedLogicalArchitectureRealizations(index), Is.EqualTo(new[] { down }));
                Assert.That(architecture.QueryAllocatedLogicalArchitectures(index), Is.EqualTo(new[] { logicalArchitecture }));
                Assert.That(architecture.QueryAllocatingEpbsArchitectures(index), Is.EqualTo(new[] { breakdown }));
                Assert.That(other.QueryAllocatedLogicalArchitectureRealizations(index), Is.Empty);
                Assert.That(other.QueryAllocatedLogicalArchitectures(index), Is.Empty);
                Assert.That(other.QueryAllocatingEpbsArchitectures(index), Is.Empty);
            });
        }

        [Test]
        public void Verify_that_what_a_physical_component_is_linked_to_is_found()
        {
            var logicalComponent = new LogicalComponent { Id = "logicalComponent" };
            var component = new PhysicalComponent { Id = "component" };
            var sub = new PhysicalComponent { Id = "sub" };
            var node = new PhysicalNode { Id = "node" };
            var subNode = new PhysicalNode { Id = "subNode" };
            var function = new PhysicalFunction { Id = "function" };
            var interfaceRealization = new LogicalInterfaceRealization { Id = "interfaceRealization", SourceElement = component };
            component.OwnedFeatures.Add(new Part { Id = "part", AbstractType = sub });
            component.OwnedFeatures.Add(new Part { Id = "nodePart", AbstractType = node });
            component.OwnedFeatures.Add(new Part { Id = "untyped" });
            node.OwnedFeatures.Add(new Part { Id = "subNodePart", AbstractType = subNode });
            node.OwnedFeatures.Add(new Part { Id = "componentPart", AbstractType = sub });
            component.OwnedFunctionalAllocation.Add(new ComponentFunctionalAllocation { Id = "allocation", SourceElement = component, TargetElement = function });
            component.OwnedComponentRealizations.Add(new ComponentRealization { Id = "down", SourceElement = component, TargetElement = logicalComponent });
            component.OwnedInterfaceAllocations.Add(interfaceRealization);

            var index = ModelIndex.Create(new IAurigaElement[] { logicalComponent, component, sub, node, subNode, function });

            Assert.Multiple(() =>
            {
                Assert.That(component.QuerySubPhysicalComponents(index), Is.EqualTo(new[] { sub }));
                Assert.That(node.QuerySubPhysicalComponents(index), Is.EqualTo(new[] { sub }));
                Assert.That(sub.QuerySubPhysicalComponents(index), Is.Empty);
                Assert.That(node.QuerySubPhysicalNodes(index), Is.EqualTo(new[] { subNode }));
                Assert.That(subNode.QuerySubPhysicalNodes(index), Is.Empty);

                Assert.That(component.QueryAllocatedPhysicalFunctions(index), Is.EqualTo(new[] { function }));
                Assert.That(component.QueryRealizedLogicalComponents(index), Is.EqualTo(new[] { logicalComponent }));
                Assert.That(component.QueryLogicalInterfaceRealizations(index), Is.EqualTo(new[] { interfaceRealization }));
                Assert.That(sub.QueryAllocatedPhysicalFunctions(index), Is.Empty);
                Assert.That(sub.QueryRealizedLogicalComponents(index), Is.Empty);
                Assert.That(sub.QueryLogicalInterfaceRealizations(index), Is.Empty);

                Assert.That(function.QueryAllocatingPhysicalComponents(index), Is.EqualTo(new[] { component }));
                Assert.That(new PhysicalFunction().QueryAllocatingPhysicalComponents(index), Is.Empty);
            });
        }

        [Test]
        public void Verify_that_the_deployment_of_a_physical_component_is_found()
        {
            var system = new PhysicalComponent { Id = "system" };
            var host = new PhysicalComponent { Id = "host" };
            var software = new PhysicalComponent { Id = "software" };
            var driver = new PhysicalComponent { Id = "driver" };
            var hostPart = new Part { Id = "hostPart", AbstractType = host };
            var softwarePart = new Part { Id = "softwarePart", AbstractType = software };
            system.OwnedFeatures.Add(hostPart);
            system.OwnedFeatures.Add(softwarePart);
            hostPart.OwnedDeploymentLinks.Add(new PartDeploymentLink { Id = "partLink", Location = hostPart, DeployedElement = softwarePart });
            hostPart.OwnedDeploymentLinks.Add(new PartDeploymentLink { Id = "componentLink", Location = hostPart, DeployedElement = driver });
            softwarePart.OwnedDeploymentLinks.Add(new PartDeploymentLink { Id = "onComponent", Location = host, DeployedElement = softwarePart });

            var index = ModelIndex.Create(new IAurigaElement[] { system, host, software, driver });

            Assert.Multiple(() =>
            {
                Assert.That(host.QueryDeployedPhysicalComponents(index), Is.EqualTo(new[] { software, driver }));
                Assert.That(software.QueryDeployedPhysicalComponents(index), Is.Empty);
                Assert.That(system.QueryDeployedPhysicalComponents(index), Is.Empty);

                Assert.That(software.QueryDeployingPhysicalComponents(index), Is.EqualTo(new[] { host, host }));
                Assert.That(host.QueryDeployingPhysicalComponents(index), Is.Empty);
                Assert.That(driver.QueryDeployingPhysicalComponents(index), Is.Empty);
            });
        }

        [Test]
        public void Verify_that_what_a_physical_function_holds_and_realizes_is_found()
        {
            var logicalFunction = new LogicalFunction { Id = "logicalFunction" };
            var function = new PhysicalFunction { Id = "function" };
            var owned = new PhysicalFunction { Id = "owned" };
            var below = new PhysicalFunction { Id = "below" };
            var inPackage = new PhysicalFunction { Id = "inPackage" };
            var inNestedPackage = new PhysicalFunction { Id = "inNestedPackage" };
            var package = new PhysicalFunctionPkg { Id = "package" };
            var nestedPackage = new PhysicalFunctionPkg { Id = "nestedPackage" };
            function.OwnedFunctions.Add(owned);
            owned.OwnedFunctions.Add(below);
            function.OwnedPhysicalFunctionPkgs.Add(package);
            package.OwnedPhysicalFunctionPkgs.Add(nestedPackage);
            package.OwnedPhysicalFunctions.Add(inPackage);
            nestedPackage.OwnedPhysicalFunctions.Add(inNestedPackage);
            function.OwnedFunctionRealizations.Add(new FunctionRealization { Id = "down", SourceElement = function, TargetElement = logicalFunction });

            var index = ModelIndex.Create(new IAurigaElement[] { logicalFunction, function });

            Assert.Multiple(() =>
            {
                Assert.That(function.QueryContainedPhysicalFunctions(index), Is.EqualTo(new[] { owned }));
                Assert.That(function.QueryChildrenPhysicalFunctions(index), Is.EqualTo(new[] { owned, inPackage, inNestedPackage }));
                Assert.That(below.QueryContainedPhysicalFunctions(index), Is.Empty);
                Assert.That(below.QueryChildrenPhysicalFunctions(index), Is.Empty);

                Assert.That(function.QueryRealizedLogicalFunctions(index), Is.EqualTo(new[] { logicalFunction }));
                Assert.That(below.QueryRealizedLogicalFunctions(index), Is.Empty);
            });
        }

        [Test]
        public void Verify_that_the_ports_of_a_component_instance_are_found()
        {
            var instance = new ComponentInstance { Id = "instance" };
            var port = new PortInstance { Id = "port" };
            var nested = new ComponentInstance { Id = "nested" };
            instance.OwnedAbstractPhysicalInstances.Add(port);
            instance.OwnedAbstractPhysicalInstances.Add(nested);

            var index = ModelIndex.Create(instance);

            Assert.Multiple(() =>
            {
                Assert.That(instance.QueryPortInstances(index), Is.EqualTo(new[] { port }));
                Assert.That(nested.QueryPortInstances(index), Is.Empty);
                Assert.That(port.QueryComponent(index), Is.SameAs(instance));
                Assert.That(new PortInstance().QueryComponent(index), Is.Null);
            });
        }
    }
}
