// ------------------------------------------------------------------------------------------------
// <copyright file="LaDerivedExtensionsTestFixture.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Extensions.Tests
{
    using Auriga.Core;
    using Auriga.Model.Capellacommon;
    using Auriga.Model.Cs;
    using Auriga.Model.Ctx;
    using Auriga.Model.Fa;
    using Auriga.Model.Interaction;
    using Auriga.Model.La;
    using Auriga.Model.Pa;

    using NUnit.Framework;

    /// <summary>
    /// Tests the derived features of the package <c>la</c>.
    /// </summary>
    [TestFixture]
    public class LaDerivedExtensionsTestFixture
    {
        [Test]
        public void Verify_that_what_a_capability_realization_involves_and_realizes_is_found()
        {
            var capability = new Capability { Id = "capability" };
            var realization = new CapabilityRealization { Id = "realization" };
            var later = new CapabilityRealization { Id = "later" };
            var component = new LogicalComponent { Id = "component" };
            realization.OwnedCapabilityRealizationInvolvements.Add(new CapabilityRealizationInvolvement { Id = "involvement", Involved = component });
            realization.OwnedCapabilityRealizationInvolvements.Add(new CapabilityRealizationInvolvement { Id = "empty" });
            realization.OwnedAbstractCapabilityRealizations.Add(new AbstractCapabilityRealization { Id = "down", SourceElement = realization, TargetElement = capability });
            later.OwnedAbstractCapabilityRealizations.Add(new AbstractCapabilityRealization { Id = "up", SourceElement = later, TargetElement = realization });

            var index = ModelIndex.Create(new IAurigaElement[] { capability, realization, later, component });

            Assert.Multiple(() =>
            {
                Assert.That(realization.QueryInvolvedComponents(index), Is.EqualTo(new[] { component }));
                Assert.That(later.QueryInvolvedComponents(index), Is.Empty);

                Assert.That(realization.QueryRealizedCapabilities(index), Is.EqualTo(new[] { capability }));
                Assert.That(later.QueryRealizedCapabilities(index), Is.Empty);

                Assert.That(later.QueryRealizedCapabilityRealizations(index), Is.EqualTo(new[] { realization }));
                Assert.That(realization.QueryRealizedCapabilityRealizations(index), Is.Empty);

                Assert.That(realization.QueryRealizingCapabilityRealizations(index), Is.EqualTo(new[] { later }));
                Assert.That(later.QueryRealizingCapabilityRealizations(index), Is.Empty);
            });
        }

        [Test]
        public void Verify_that_the_packages_and_the_realizations_of_a_logical_architecture_are_found()
        {
            var functions = new LogicalFunctionPkg { Id = "functions" };
            var capabilities = new CapabilityRealizationPkg { Id = "capabilities" };
            var systemAnalysis = new SystemAnalysis { Id = "systemAnalysis" };
            var architecture = new LogicalArchitecture { Id = "architecture", OwnedFunctionPkg = functions, OwnedAbstractCapabilityPkg = capabilities };
            var other = new LogicalArchitecture { Id = "other", OwnedFunctionPkg = new SystemFunctionPkg(), OwnedAbstractCapabilityPkg = new CapabilityPkg() };
            var physicalArchitecture = new PhysicalArchitecture { Id = "physicalArchitecture" };
            var down = new SystemAnalysisRealization { Id = "down", SourceElement = architecture, TargetElement = systemAnalysis };
            architecture.OwnedSystemAnalysisRealizations.Add(down);
            physicalArchitecture.OwnedLogicalArchitectureRealizations.Add(new LogicalArchitectureRealization { Id = "up", SourceElement = physicalArchitecture, TargetElement = architecture });

            var index = ModelIndex.Create(new IAurigaElement[] { systemAnalysis, architecture, other, physicalArchitecture });

            Assert.Multiple(() =>
            {
                Assert.That(architecture.QueryContainedLogicalFunctionPkg(index), Is.SameAs(functions));
                Assert.That(architecture.QueryContainedCapabilityRealizationPkg(index), Is.SameAs(capabilities));
                Assert.That(other.QueryContainedLogicalFunctionPkg(index), Is.Null);
                Assert.That(other.QueryContainedCapabilityRealizationPkg(index), Is.Null);

                Assert.That(architecture.QueryAllocatedSystemAnalysisRealizations(index), Is.EqualTo(new[] { down }));
                Assert.That(architecture.QueryAllocatedSystemAnalyses(index), Is.EqualTo(new[] { systemAnalysis }));
                Assert.That(architecture.QueryAllocatingPhysicalArchitectures(index), Is.EqualTo(new[] { physicalArchitecture }));
                Assert.That(other.QueryAllocatedSystemAnalysisRealizations(index), Is.Empty);
                Assert.That(other.QueryAllocatedSystemAnalyses(index), Is.Empty);
                Assert.That(other.QueryAllocatingPhysicalArchitectures(index), Is.Empty);
            });
        }

        [Test]
        public void Verify_that_what_a_logical_component_is_linked_to_is_found()
        {
            var systemComponent = new SystemComponent { Id = "systemComponent" };
            var component = new LogicalComponent { Id = "component" };
            var sub = new LogicalComponent { Id = "sub" };
            var physicalComponent = new PhysicalComponent { Id = "physicalComponent" };
            var function = new LogicalFunction { Id = "function" };
            component.OwnedFeatures.Add(new Part { Id = "part", AbstractType = sub });
            component.OwnedFeatures.Add(new Part { Id = "untyped" });
            component.OwnedFunctionalAllocation.Add(new ComponentFunctionalAllocation { Id = "allocation", SourceElement = component, TargetElement = function });
            component.OwnedComponentRealizations.Add(new ComponentRealization { Id = "down", SourceElement = component, TargetElement = systemComponent });
            physicalComponent.OwnedComponentRealizations.Add(new ComponentRealization { Id = "up", SourceElement = physicalComponent, TargetElement = component });

            var index = ModelIndex.Create(new IAurigaElement[] { systemComponent, component, sub, physicalComponent, function });

            Assert.Multiple(() =>
            {
                Assert.That(component.QuerySubLogicalComponents(index), Is.EqualTo(new[] { sub }));
                Assert.That(component.QueryAllocatedLogicalFunctions(index), Is.EqualTo(new[] { function }));
                Assert.That(component.QueryRealizedSystemComponents(index), Is.EqualTo(new[] { systemComponent }));
                Assert.That(component.QueryRealizingPhysicalComponents(index), Is.EqualTo(new[] { physicalComponent }));
                Assert.That(sub.QuerySubLogicalComponents(index), Is.Empty);
                Assert.That(sub.QueryAllocatedLogicalFunctions(index), Is.Empty);
                Assert.That(sub.QueryRealizedSystemComponents(index), Is.Empty);
                Assert.That(sub.QueryRealizingPhysicalComponents(index), Is.Empty);

                Assert.That(function.QueryAllocatingLogicalComponents(index), Is.EqualTo(new[] { component }));
                Assert.That(new LogicalFunction().QueryAllocatingLogicalComponents(index), Is.Empty);
            });
        }

        [Test]
        public void Verify_that_what_a_logical_function_holds_and_realizes_is_found()
        {
            var systemFunction = new SystemFunction { Id = "systemFunction" };
            var function = new LogicalFunction { Id = "function" };
            var owned = new LogicalFunction { Id = "owned" };
            var below = new LogicalFunction { Id = "below" };
            var inPackage = new LogicalFunction { Id = "inPackage" };
            var inNestedPackage = new LogicalFunction { Id = "inNestedPackage" };
            var package = new LogicalFunctionPkg { Id = "package" };
            var nestedPackage = new LogicalFunctionPkg { Id = "nestedPackage" };
            var physicalFunction = new PhysicalFunction { Id = "physicalFunction" };
            function.OwnedFunctions.Add(owned);
            owned.OwnedFunctions.Add(below);
            function.OwnedLogicalFunctionPkgs.Add(package);
            package.OwnedLogicalFunctionPkgs.Add(nestedPackage);
            package.OwnedLogicalFunctions.Add(inPackage);
            nestedPackage.OwnedLogicalFunctions.Add(inNestedPackage);
            function.OwnedFunctionRealizations.Add(new FunctionRealization { Id = "down", SourceElement = function, TargetElement = systemFunction });
            physicalFunction.OwnedFunctionRealizations.Add(new FunctionRealization { Id = "up", SourceElement = physicalFunction, TargetElement = function });

            var index = ModelIndex.Create(new IAurigaElement[] { systemFunction, function, physicalFunction });

            Assert.Multiple(() =>
            {
                Assert.That(function.QueryContainedLogicalFunctions(index), Is.EqualTo(new[] { owned }));
                Assert.That(function.QueryChildrenLogicalFunctions(index), Is.EqualTo(new[] { owned, inPackage, inNestedPackage }));
                Assert.That(below.QueryContainedLogicalFunctions(index), Is.Empty);
                Assert.That(below.QueryChildrenLogicalFunctions(index), Is.Empty);

                Assert.That(function.QueryRealizedSystemFunctions(index), Is.EqualTo(new[] { systemFunction }));
                Assert.That(function.QueryRealizingPhysicalFunctions(index), Is.EqualTo(new[] { physicalFunction }));
                Assert.That(below.QueryRealizedSystemFunctions(index), Is.Empty);
                Assert.That(below.QueryRealizingPhysicalFunctions(index), Is.Empty);
            });
        }
    }
}
