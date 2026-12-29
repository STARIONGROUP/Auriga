// ------------------------------------------------------------------------------------------------
// <copyright file="RequirementDerivedExtensionsTestFixture.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Extensions.Tests
{
    using Auriga.Model.Capellacommon;
    using Auriga.Model.Information;
    using Auriga.Model.Requirement;

    using NUnit.Framework;

    /// <summary>
    /// Tests the derived features of the package <c>requirement</c>.
    /// </summary>
    [TestFixture]
    public class RequirementDerivedExtensionsTestFixture
    {
        [Test]
        public void Verify_that_the_elements_a_requirement_is_about_are_found()
        {
            var root = new DataPkg { Id = "root" };
            var package = new RequirementsPkg { Id = "package" };
            var requirement = new SystemFunctionalRequirement { Id = "requirement" };
            var lonely = new SystemUserRequirement { Id = "lonely" };
            var first = new Class { Id = "first" };
            var second = new Class { Id = "second" };
            var firstTrace = new RequirementsTrace { Id = "firstTrace", SourceElement = first, TargetElement = requirement };
            var secondTrace = new RequirementsTrace { Id = "secondTrace", SourceElement = second, TargetElement = requirement };
            var otherTrace = new GenericTrace { Id = "otherTrace", SourceElement = second, TargetElement = requirement };
            root.OwnedClasses.Add(first);
            root.OwnedClasses.Add(second);
            package.OwnedRequirements.Add(requirement);
            package.OwnedRequirements.Add(lonely);
            first.OwnedTraces.Add(firstTrace);
            second.OwnedTraces.Add(secondTrace);
            second.OwnedTraces.Add(otherTrace);

            var index = ModelIndex.Create(new Auriga.Core.IAurigaElement[] { root, package });

            Assert.Multiple(() =>
            {
                Assert.That(requirement.QueryRelatedCapellaElements(index), Is.EqualTo(new[] { first, second }));
                Assert.That(lonely.QueryRelatedCapellaElements(index), Is.Empty);
            });
        }

        [Test]
        public void Verify_that_the_ends_of_a_requirement_trace_are_found()
        {
            var requirement = new SystemFunctionalRequirement { Id = "requirement" };
            var type = new Class { Id = "type" };
            var trace = new RequirementsTrace { Id = "trace", SourceElement = type, TargetElement = requirement };
            var empty = new RequirementsTrace { Id = "empty" };
            type.OwnedTraces.Add(trace);
            type.OwnedTraces.Add(empty);

            var index = ModelIndex.Create(type);

            Assert.Multiple(() =>
            {
                Assert.That(trace.QuerySource(index), Is.SameAs(type));
                Assert.That(trace.QueryTarget(index), Is.SameAs(requirement));
                Assert.That(empty.QuerySource(index), Is.Null);
                Assert.That(empty.QueryTarget(index), Is.Null);
            });
        }
    }
}
