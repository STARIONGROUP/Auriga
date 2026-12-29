// ------------------------------------------------------------------------------------------------
// <copyright file="CtxDerivedExtensionsTestFixture.cs" company="Starion Group S.A.">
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
    using Auriga.Model.Fa;
    using Auriga.Model.Interaction;
    using Auriga.Model.La;
    using Auriga.Model.Oa;

    using NUnit.Framework;

    /// <summary>
    /// Tests the derived features of the package <c>ctx</c>.
    /// </summary>
    [TestFixture]
    public class CtxDerivedExtensionsTestFixture
    {
        [Test]
        public void Verify_that_the_missions_and_the_components_of_a_capability_are_found()
        {
            var mission = new Mission { Id = "mission" };
            var capability = new Capability { Id = "capability" };
            var component = new SystemComponent { Id = "component" };
            var exploitation = new CapabilityExploitation { Id = "exploitation", Capability = capability };
            var capabilityInvolvement = new CapabilityInvolvement { Id = "capabilityInvolvement", Involved = component };
            var missionInvolvement = new MissionInvolvement { Id = "missionInvolvement", Involved = component };
            mission.OwnedCapabilityExploitations.Add(exploitation);
            mission.OwnedCapabilityExploitations.Add(new CapabilityExploitation { Id = "empty" });
            mission.OwnedMissionInvolvements.Add(missionInvolvement);
            capability.OwnedCapabilityInvolvements.Add(capabilityInvolvement);

            var index = ModelIndex.Create(new IAurigaElement[] { mission, capability, component });

            Assert.Multiple(() =>
            {
                Assert.That(capability.QueryPurposes(index), Is.EqualTo(new[] { exploitation }));
                Assert.That(capability.QueryPurposeMissions(index), Is.EqualTo(new[] { mission }));
                Assert.That(capability.QueryInvolvedSystemComponents(index), Is.EqualTo(new[] { component }));
                Assert.That(new Capability().QueryPurposes(index), Is.Empty);
                Assert.That(new Capability().QueryPurposeMissions(index), Is.Empty);
                Assert.That(new Capability().QueryInvolvedSystemComponents(index), Is.Empty);

                Assert.That(exploitation.QueryMission(index), Is.SameAs(mission));
                Assert.That(new CapabilityExploitation().QueryMission(index), Is.Null);

                Assert.That(capabilityInvolvement.QueryCapability(index), Is.SameAs(capability));
                Assert.That(capabilityInvolvement.QuerySystemComponent(index), Is.SameAs(component));
                Assert.That(new CapabilityInvolvement().QueryCapability(index), Is.Null);
                Assert.That(new CapabilityInvolvement().QuerySystemComponent(index), Is.Null);

                Assert.That(mission.QueryExploitedCapabilities(index), Is.EqualTo(new[] { capability }));
                Assert.That(mission.QueryInvolvedSystemComponents(index), Is.EqualTo(new[] { component }));
                Assert.That(new Mission().QueryExploitedCapabilities(index), Is.Empty);
                Assert.That(new Mission().QueryInvolvedSystemComponents(index), Is.Empty);

                Assert.That(missionInvolvement.QueryMission(index), Is.SameAs(mission));
                Assert.That(missionInvolvement.QuerySystemComponent(index), Is.SameAs(component));
                Assert.That(new MissionInvolvement().QueryMission(index), Is.Null);
                Assert.That(new MissionInvolvement().QuerySystemComponent(index), Is.Null);

                Assert.That(component.QueryCapabilityInvolvements(index), Is.EqualTo(new[] { capabilityInvolvement }));
                Assert.That(component.QueryInvolvingCapabilities(index), Is.EqualTo(new[] { capability }));
                Assert.That(component.QueryMissionInvolvements(index), Is.EqualTo(new[] { missionInvolvement }));
                Assert.That(component.QueryInvolvingMissions(index), Is.EqualTo(new[] { mission }));
                Assert.That(new SystemComponent().QueryCapabilityInvolvements(index), Is.Empty);
                Assert.That(new SystemComponent().QueryInvolvingCapabilities(index), Is.Empty);
                Assert.That(new SystemComponent().QueryMissionInvolvements(index), Is.Empty);
                Assert.That(new SystemComponent().QueryInvolvingMissions(index), Is.Empty);
            });
        }

        [Test]
        public void Verify_that_the_realizations_of_a_capability_are_found()
        {
            var operationalCapability = new OperationalCapability { Id = "operationalCapability" };
            var capability = new Capability { Id = "capability" };
            var capabilityRealization = new CapabilityRealization { Id = "capabilityRealization" };
            capability.OwnedAbstractCapabilityRealizations.Add(new AbstractCapabilityRealization { Id = "down", SourceElement = capability, TargetElement = operationalCapability });
            capabilityRealization.OwnedAbstractCapabilityRealizations.Add(new AbstractCapabilityRealization { Id = "up", SourceElement = capabilityRealization, TargetElement = capability });

            var index = ModelIndex.Create(new IAurigaElement[] { operationalCapability, capability, capabilityRealization });

            Assert.Multiple(() =>
            {
                Assert.That(capability.QueryRealizedOperationalCapabilities(index), Is.EqualTo(new[] { operationalCapability }));
                Assert.That(capability.QueryRealizingCapabilityRealizations(index), Is.EqualTo(new[] { capabilityRealization }));
                Assert.That(new Capability().QueryRealizedOperationalCapabilities(index), Is.Empty);
                Assert.That(new Capability().QueryRealizingCapabilityRealizations(index), Is.Empty);
            });
        }

        [Test]
        public void Verify_that_the_packages_and_the_realizations_of_a_system_analysis_are_found()
        {
            var functions = new SystemFunctionPkg { Id = "functions" };
            var capabilities = new CapabilityPkg { Id = "capabilities" };
            var operationalAnalysis = new OperationalAnalysis { Id = "operationalAnalysis" };
            var analysis = new SystemAnalysis { Id = "analysis", OwnedFunctionPkg = functions, OwnedAbstractCapabilityPkg = capabilities };
            var other = new SystemAnalysis { Id = "other", OwnedFunctionPkg = new LogicalFunctionPkg(), OwnedAbstractCapabilityPkg = new OperationalCapabilityPkg() };
            var logicalArchitecture = new LogicalArchitecture { Id = "logicalArchitecture" };
            var down = new OperationalAnalysisRealization { Id = "down", SourceElement = analysis, TargetElement = operationalAnalysis };
            analysis.OwnedOperationalAnalysisRealizations.Add(down);
            logicalArchitecture.OwnedSystemAnalysisRealizations.Add(new SystemAnalysisRealization { Id = "up", SourceElement = logicalArchitecture, TargetElement = analysis });

            var index = ModelIndex.Create(new IAurigaElement[] { operationalAnalysis, analysis, other, logicalArchitecture });

            Assert.Multiple(() =>
            {
                Assert.That(analysis.QueryContainedSystemFunctionPkg(index), Is.SameAs(functions));
                Assert.That(analysis.QueryContainedCapabilityPkg(index), Is.SameAs(capabilities));
                Assert.That(other.QueryContainedSystemFunctionPkg(index), Is.Null);
                Assert.That(other.QueryContainedCapabilityPkg(index), Is.Null);

                Assert.That(analysis.QueryAllocatedOperationalAnalysisRealizations(index), Is.EqualTo(new[] { down }));
                Assert.That(analysis.QueryAllocatedOperationalAnalyses(index), Is.EqualTo(new[] { operationalAnalysis }));
                Assert.That(analysis.QueryAllocatingLogicalArchitectures(index), Is.EqualTo(new[] { logicalArchitecture }));
                Assert.That(other.QueryAllocatedOperationalAnalysisRealizations(index), Is.Empty);
                Assert.That(other.QueryAllocatedOperationalAnalyses(index), Is.Empty);
                Assert.That(other.QueryAllocatingLogicalArchitectures(index), Is.Empty);
            });
        }

        [Test]
        public void Verify_that_what_a_system_component_is_linked_to_is_found()
        {
            var entity = new Entity { Id = "entity" };
            var component = new SystemComponent { Id = "component" };
            var logicalComponent = new LogicalComponent { Id = "logicalComponent" };
            var function = new SystemFunction { Id = "function" };
            component.OwnedFunctionalAllocation.Add(new ComponentFunctionalAllocation { Id = "allocation", SourceElement = component, TargetElement = function });
            component.OwnedComponentRealizations.Add(new ComponentRealization { Id = "down", SourceElement = component, TargetElement = entity });
            logicalComponent.OwnedComponentRealizations.Add(new ComponentRealization { Id = "up", SourceElement = logicalComponent, TargetElement = component });

            var index = ModelIndex.Create(new IAurigaElement[] { entity, component, logicalComponent, function });

            Assert.Multiple(() =>
            {
                Assert.That(component.QueryAllocatedSystemFunctions(index), Is.EqualTo(new[] { function }));
                Assert.That(component.QueryRealizedEntities(index), Is.EqualTo(new[] { entity }));
                Assert.That(component.QueryRealizingLogicalComponents(index), Is.EqualTo(new[] { logicalComponent }));
                Assert.That(new SystemComponent().QueryAllocatedSystemFunctions(index), Is.Empty);
                Assert.That(new SystemComponent().QueryRealizedEntities(index), Is.Empty);
                Assert.That(new SystemComponent().QueryRealizingLogicalComponents(index), Is.Empty);

                Assert.That(function.QueryAllocatingSystemComponents(index), Is.EqualTo(new[] { component }));
                Assert.That(new SystemFunction().QueryAllocatingSystemComponents(index), Is.Empty);
            });
        }

        [Test]
        public void Verify_that_what_a_system_function_holds_and_realizes_is_found()
        {
            var activity = new OperationalActivity { Id = "activity" };
            var function = new SystemFunction { Id = "function" };
            var owned = new SystemFunction { Id = "owned" };
            var below = new SystemFunction { Id = "below" };
            var inPackage = new SystemFunction { Id = "inPackage" };
            var inNestedPackage = new SystemFunction { Id = "inNestedPackage" };
            var package = new SystemFunctionPkg { Id = "package" };
            var nestedPackage = new SystemFunctionPkg { Id = "nestedPackage" };
            var logicalFunction = new LogicalFunction { Id = "logicalFunction" };
            function.OwnedFunctions.Add(owned);
            owned.OwnedFunctions.Add(below);
            function.OwnedSystemFunctionPkgs.Add(package);
            package.OwnedSystemFunctionPkgs.Add(nestedPackage);
            package.OwnedSystemFunctions.Add(inPackage);
            nestedPackage.OwnedSystemFunctions.Add(inNestedPackage);
            function.OwnedFunctionRealizations.Add(new FunctionRealization { Id = "down", SourceElement = function, TargetElement = activity });
            logicalFunction.OwnedFunctionRealizations.Add(new FunctionRealization { Id = "up", SourceElement = logicalFunction, TargetElement = function });

            var index = ModelIndex.Create(new IAurigaElement[] { activity, function, logicalFunction });

            Assert.Multiple(() =>
            {
                Assert.That(function.QueryContainedSystemFunctions(index), Is.EqualTo(new[] { owned }));
                Assert.That(function.QueryChildrenSystemFunctions(index), Is.EqualTo(new[] { owned, inPackage, inNestedPackage }));
                Assert.That(below.QueryContainedSystemFunctions(index), Is.Empty);
                Assert.That(below.QueryChildrenSystemFunctions(index), Is.Empty);

                Assert.That(function.QueryRealizedOperationalActivities(index), Is.EqualTo(new[] { activity }));
                Assert.That(function.QueryRealizingLogicalFunctions(index), Is.EqualTo(new[] { logicalFunction }));
                Assert.That(below.QueryRealizedOperationalActivities(index), Is.Empty);
                Assert.That(below.QueryRealizingLogicalFunctions(index), Is.Empty);
            });
        }
    }
}
