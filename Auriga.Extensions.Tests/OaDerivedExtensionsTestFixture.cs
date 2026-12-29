// ------------------------------------------------------------------------------------------------
// <copyright file="OaDerivedExtensionsTestFixture.cs" company="Starion Group S.A.">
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
    using Auriga.Model.Oa;

    using NUnit.Framework;

    /// <summary>
    /// Tests the derived features of the package <c>oa</c>.
    /// </summary>
    [TestFixture]
    public class OaDerivedExtensionsTestFixture
    {
        [Test]
        public void Verify_that_the_roles_of_an_entity_and_their_activities_are_found()
        {
            var entity = new Entity { Id = "entity" };
            var role = new Role { Id = "role" };
            var activity = new OperationalActivity { Id = "activity" };
            var roleAllocation = new RoleAllocation { Id = "roleAllocation", SourceElement = entity, TargetElement = role };
            var activityAllocation = new ActivityAllocation { Id = "activityAllocation", SourceElement = role, TargetElement = activity };
            entity.OwnedRoleAllocations.Add(roleAllocation);
            role.OwnedActivityAllocations.Add(activityAllocation);

            var index = ModelIndex.Create(new IAurigaElement[] { entity, role, activity });

            Assert.Multiple(() =>
            {
                Assert.That(roleAllocation.QueryEntity(index), Is.SameAs(entity));
                Assert.That(roleAllocation.QueryRole(index), Is.SameAs(role));
                Assert.That(new RoleAllocation().QueryEntity(index), Is.Null);
                Assert.That(new RoleAllocation().QueryRole(index), Is.Null);

                Assert.That(activityAllocation.QueryRole(index), Is.SameAs(role));
                Assert.That(activityAllocation.QueryActivity(index), Is.SameAs(activity));
                Assert.That(new ActivityAllocation().QueryRole(index), Is.Null);
                Assert.That(new ActivityAllocation().QueryActivity(index), Is.Null);

                Assert.That(entity.QueryRoleAllocations(index), Is.EqualTo(new[] { roleAllocation }));
                Assert.That(entity.QueryAllocatedRoles(index), Is.EqualTo(new[] { role }));

                Assert.That(role.QueryRoleAllocations(index), Is.EqualTo(new[] { roleAllocation }));
                Assert.That(role.QueryAllocatingEntities(index), Is.EqualTo(new[] { entity }));
                Assert.That(role.QueryActivityAllocations(index), Is.EqualTo(new[] { activityAllocation }));
                Assert.That(role.QueryAllocatedOperationalActivities(index), Is.EqualTo(new[] { activity }));

                Assert.That(activity.QueryActivityAllocations(index), Is.EqualTo(new[] { activityAllocation }));
                Assert.That(activity.QueryAllocatingRoles(index), Is.EqualTo(new[] { role }));

                var alone = new Role { Id = "alone" };

                Assert.That(alone.QueryRoleAllocations(index), Is.Empty);
                Assert.That(alone.QueryAllocatingEntities(index), Is.Empty);
                Assert.That(alone.QueryActivityAllocations(index), Is.Empty);
                Assert.That(alone.QueryAllocatedOperationalActivities(index), Is.Empty);
            });
        }

        [Test]
        public void Verify_that_what_an_entity_is_linked_to_is_found()
        {
            var entity = new Entity { Id = "entity" };
            var sub = new Entity { Id = "sub" };
            var activity = new OperationalActivity { Id = "activity" };
            var systemComponent = new SystemComponent { Id = "systemComponent" };
            var mean = new CommunicationMean { Id = "mean", Source = entity, Target = sub };
            var swimlane = new Swimlane { Id = "swimlane", RepresentedElement = entity };
            entity.OwnedFeatures.Add(new Part { Id = "part", AbstractType = sub });
            entity.OwnedFeatures.Add(new Part { Id = "untyped" });
            entity.OwnedFunctionalAllocation.Add(new ComponentFunctionalAllocation { Id = "allocation", SourceElement = entity, TargetElement = activity });
            entity.OwnedCommunicationMeans.Add(mean);
            systemComponent.OwnedComponentRealizations.Add(new ComponentRealization { Id = "realization", SourceElement = systemComponent, TargetElement = entity });

            var index = ModelIndex.Create(new IAurigaElement[] { entity, sub, activity, systemComponent, swimlane });

            Assert.Multiple(() =>
            {
                Assert.That(entity.QuerySubEntities(index), Is.EqualTo(new[] { sub }));
                Assert.That(sub.QuerySubEntities(index), Is.Empty);

                Assert.That(entity.QueryAllocatedOperationalActivities(index), Is.EqualTo(new[] { activity }));
                Assert.That(sub.QueryAllocatedOperationalActivities(index), Is.Empty);
                Assert.That(activity.QueryAllocatorEntities(index), Is.EqualTo(new[] { entity }));
                Assert.That(new OperationalActivity().QueryAllocatorEntities(index), Is.Empty);

                Assert.That(entity.QueryRealizingSystemComponents(index), Is.EqualTo(new[] { systemComponent }));
                Assert.That(sub.QueryRealizingSystemComponents(index), Is.Empty);

                Assert.That(mean.QuerySourceEntity(index), Is.SameAs(entity));
                Assert.That(mean.QueryTargetEntity(index), Is.SameAs(sub));
                Assert.That(new CommunicationMean().QuerySourceEntity(index), Is.Null);
                Assert.That(new CommunicationMean().QueryTargetEntity(index), Is.Null);

                Assert.That(swimlane.QueryRepresentedEntity(index), Is.SameAs(entity));
                Assert.That(new Swimlane().QueryRepresentedEntity(index), Is.Null);
            });
        }

        [Test]
        public void Verify_that_what_an_operational_capability_involves_is_found()
        {
            var capability = new OperationalCapability { Id = "capability" };
            var entity = new Entity { Id = "entity" };
            var process = new OperationalProcess { Id = "process" };
            var realizing = new Capability { Id = "realizing" };
            var involvement = new EntityOperationalCapabilityInvolvement { Id = "involvement", Involved = entity };
            capability.OwnedEntityOperationalCapabilityInvolvements.Add(involvement);
            capability.OwnedEntityOperationalCapabilityInvolvements.Add(new EntityOperationalCapabilityInvolvement { Id = "empty" });
            capability.OwnedFunctionalChainAbstractCapabilityInvolvements.Add(new FunctionalChainAbstractCapabilityInvolvement { Id = "processInvolvement", Involved = process });
            realizing.OwnedAbstractCapabilityRealizations.Add(new AbstractCapabilityRealization { Id = "realization", SourceElement = realizing, TargetElement = capability });

            var index = ModelIndex.Create(new IAurigaElement[] { capability, entity, process, realizing });

            Assert.Multiple(() =>
            {
                Assert.That(involvement.QueryCapability(index), Is.SameAs(capability));
                Assert.That(involvement.QueryEntity(index), Is.SameAs(entity));
                Assert.That(new EntityOperationalCapabilityInvolvement().QueryCapability(index), Is.Null);
                Assert.That(new EntityOperationalCapabilityInvolvement().QueryEntity(index), Is.Null);

                Assert.That(capability.QueryInvolvedEntities(index), Is.EqualTo(new[] { entity }));
                Assert.That(new OperationalCapability().QueryInvolvedEntities(index), Is.Empty);
                Assert.That(entity.QueryInvolvingOperationalCapabilities(index), Is.EqualTo(new[] { capability }));
                Assert.That(new Entity().QueryInvolvingOperationalCapabilities(index), Is.Empty);

                Assert.That(process.QueryInvolvingOperationalCapabilities(index), Is.EqualTo(new[] { capability }));
                Assert.That(new OperationalProcess().QueryInvolvingOperationalCapabilities(index), Is.Empty);

                Assert.That(capability.QueryRealizingCapabilities(index), Is.EqualTo(new[] { realizing }));
                Assert.That(new OperationalCapability().QueryRealizingCapabilities(index), Is.Empty);
            });
        }

        [Test]
        public void Verify_that_what_an_operational_activity_holds_is_found()
        {
            var activity = new OperationalActivity { Id = "activity" };
            var owned = new OperationalActivity { Id = "owned" };
            var below = new OperationalActivity { Id = "below" };
            var inPackage = new OperationalActivity { Id = "inPackage" };
            var inNestedPackage = new OperationalActivity { Id = "inNestedPackage" };
            var package = new OperationalActivityPkg { Id = "package" };
            var nestedPackage = new OperationalActivityPkg { Id = "nestedPackage" };
            var process = new OperationalProcess { Id = "process" };
            var systemFunction = new SystemFunction { Id = "systemFunction" };
            activity.OwnedFunctions.Add(owned);
            owned.OwnedFunctions.Add(below);
            activity.OwnedOperationalActivityPkgs.Add(package);
            package.OwnedOperationalActivityPkgs.Add(nestedPackage);
            package.OwnedOperationalActivities.Add(inPackage);
            nestedPackage.OwnedOperationalActivities.Add(inNestedPackage);
            activity.OwnedFunctionalChains.Add(process);
            systemFunction.OwnedFunctionRealizations.Add(new FunctionRealization { Id = "realization", SourceElement = systemFunction, TargetElement = activity });

            var index = ModelIndex.Create(new IAurigaElement[] { activity, systemFunction });

            Assert.Multiple(() =>
            {
                Assert.That(activity.QueryContainedOperationalActivities(index), Is.EqualTo(new[] { owned }));
                Assert.That(activity.QueryChildrenOperationalActivities(index), Is.EqualTo(new[] { owned, inPackage, inNestedPackage }));
                Assert.That(below.QueryContainedOperationalActivities(index), Is.Empty);
                Assert.That(below.QueryChildrenOperationalActivities(index), Is.Empty);

                Assert.That(activity.QueryOwnedProcess(index), Is.EqualTo(new[] { process }));
                Assert.That(below.QueryOwnedProcess(index), Is.Empty);
                Assert.That(activity.QueryOwnedSwimlanes(index), Is.Empty);

                Assert.That(activity.QueryRealizingSystemFunctions(index), Is.EqualTo(new[] { systemFunction }));
                Assert.That(below.QueryRealizingSystemFunctions(index), Is.Empty);
            });
        }

        [Test]
        public void Verify_that_the_packages_and_the_realizations_of_an_operational_analysis_are_found()
        {
            var activities = new OperationalActivityPkg { Id = "activities" };
            var capabilities = new OperationalCapabilityPkg { Id = "capabilities" };
            var analysis = new OperationalAnalysis { Id = "analysis", OwnedFunctionPkg = activities, OwnedAbstractCapabilityPkg = capabilities };
            var other = new OperationalAnalysis { Id = "other", OwnedFunctionPkg = new SystemFunctionPkg(), OwnedAbstractCapabilityPkg = new CapabilityPkg() };
            var systemAnalysis = new SystemAnalysis { Id = "systemAnalysis" };
            systemAnalysis.OwnedOperationalAnalysisRealizations.Add(new OperationalAnalysisRealization { Id = "realization", SourceElement = systemAnalysis, TargetElement = analysis });

            var index = ModelIndex.Create(new IAurigaElement[] { analysis, other, systemAnalysis });

            Assert.Multiple(() =>
            {
                Assert.That(analysis.QueryContainedOperationalActivityPkg(index), Is.SameAs(activities));
                Assert.That(analysis.QueryContainedOperationalCapabilityPkg(index), Is.SameAs(capabilities));
                Assert.That(other.QueryContainedOperationalActivityPkg(index), Is.Null);
                Assert.That(other.QueryContainedOperationalCapabilityPkg(index), Is.Null);

                Assert.That(analysis.QueryAllocatingSystemAnalyses(index), Is.EqualTo(new[] { systemAnalysis }));
                Assert.That(other.QueryAllocatingSystemAnalyses(index), Is.Empty);
            });
        }
    }
}
