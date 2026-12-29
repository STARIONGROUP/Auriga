// ------------------------------------------------------------------------------------------------
// <copyright file="CapellacoreDerivedExtensionsTestFixture.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Extensions.Tests
{
    using Auriga.Model.Capellacommon;
    using Auriga.Model.Capellacore;
    using Auriga.Model.Ctx;
    using Auriga.Model.Information;
    using Auriga.Model.Interaction;
    using Auriga.Model.Requirement;

    using NUnit.Framework;

    /// <summary>
    /// Tests the derived features of the package <c>capellacore</c>.
    /// </summary>
    [TestFixture]
    public class CapellacoreDerivedExtensionsTestFixture
    {
        [Test]
        public void Verify_that_the_elements_with_a_property_value_are_found()
        {
            var root = new DataPkg { Id = "root" };
            var first = new Class { Id = "first" };
            var second = new Class { Id = "second" };
            var value = new StringPropertyValue { Id = "value" };
            var unused = new StringPropertyValue { Id = "unused" };
            var group = new PropertyValueGroup { Id = "group" };
            var unusedGroup = new PropertyValueGroup { Id = "unusedGroup" };
            root.OwnedClasses.Add(first);
            root.OwnedClasses.Add(second);
            root.OwnedPropertyValues.Add(value);
            root.OwnedPropertyValues.Add(unused);
            root.OwnedPropertyValueGroups.Add(group);
            root.OwnedPropertyValueGroups.Add(unusedGroup);
            first.AppliedPropertyValues.Add(value);
            second.AppliedPropertyValues.Add(value);
            second.AppliedPropertyValueGroups.Add(group);

            var index = ModelIndex.Create(root);

            Assert.Multiple(() =>
            {
                Assert.That(value.QueryValuedElements(index), Is.EqualTo(new[] { first, second }));
                Assert.That(unused.QueryValuedElements(index), Is.Empty);
                Assert.That(group.QueryValuedElements(index), Is.EqualTo(new[] { second }));
                Assert.That(unusedGroup.QueryValuedElements(index), Is.Empty);
            });
        }

        [Test]
        public void Verify_that_the_properties_and_the_operations_of_a_class_are_found()
        {
            var type = new Union { Id = "type" };
            var property = new Property { Id = "property" };
            var unionProperty = new UnionProperty { Id = "unionProperty" };
            var service = new Service { Id = "service" };
            var second = new Property { Id = "second" };
            type.OwnedFeatures.Add(property);
            type.OwnedFeatures.Add(unionProperty);
            type.OwnedFeatures.Add(service);
            type.OwnedFeatures.Add(second);

            var index = ModelIndex.Create(type);

            Assert.Multiple(() =>
            {
                Assert.That(type.QueryContainedProperties(index), Is.EqualTo(new[] { property, second }));
                Assert.That(type.QueryContainedOperations(index), Is.EqualTo(new[] { service }));
                Assert.That(new Class().QueryContainedProperties(index), Is.Empty);
                Assert.That(new Class().QueryContainedOperations(index), Is.Empty);
            });
        }

        [Test]
        public void Verify_that_the_generalizations_of_an_element_are_found()
        {
            var root = new DataPkg { Id = "root" };
            var general = new Class { Id = "general" };
            var specific = new Class { Id = "specific" };
            var other = new Class { Id = "other" };
            var generalization = new Generalization { Id = "generalization", Sub = specific, Super = general };
            var second = new Generalization { Id = "second", Sub = other, Super = general };
            var dangling = new Generalization { Id = "dangling", Super = general };
            root.OwnedClasses.Add(general);
            root.OwnedClasses.Add(specific);
            root.OwnedClasses.Add(other);
            specific.OwnedGeneralizations.Add(generalization);
            other.OwnedGeneralizations.Add(second);
            other.OwnedGeneralizations.Add(dangling);

            var index = ModelIndex.Create(root);

            Assert.Multiple(() =>
            {
                Assert.That(general.QuerySubGeneralizations(index), Is.EqualTo(new[] { generalization, second, dangling }));
                Assert.That(general.QuerySub(index), Is.EqualTo(new[] { specific, other }));
                Assert.That(general.QuerySuperGeneralizations(index), Is.Empty);
                Assert.That(general.QuerySuper(index), Is.Empty);
                Assert.That(specific.QuerySuperGeneralizations(index), Is.EqualTo(new[] { generalization }));
                Assert.That(specific.QuerySuper(index), Is.EqualTo(new[] { general }));
                Assert.That(specific.QuerySubGeneralizations(index), Is.Empty);
                Assert.That(specific.QuerySub(index), Is.Empty);
            });
        }

        [Test]
        public void Verify_that_the_involvements_of_an_element_are_found()
        {
            var root = new SystemFunction { Id = "root" };
            var function = new SystemFunction { Id = "function" };
            var capability = new Capability { Id = "capability" };
            var involvement = new AbstractFunctionAbstractCapabilityInvolvement { Id = "involvement", Involved = function };
            root.OwnedFunctions.Add(function);
            capability.OwnedAbstractFunctionAbstractCapabilityInvolvements.Add(involvement);

            var index = ModelIndex.Create(new Auriga.Core.IAurigaElement[] { root, capability });

            Assert.Multiple(() =>
            {
                Assert.That(function.QueryInvolvingInvolvements(index), Is.EqualTo(new[] { involvement }));
                Assert.That(root.QueryInvolvingInvolvements(index), Is.Empty);
                Assert.That(capability.QueryInvolvedInvolvements(index), Is.EqualTo(new[] { involvement }));
                Assert.That(new Capability().QueryInvolvedInvolvements(index), Is.Empty);
                Assert.That(involvement.QueryInvolver(index), Is.SameAs(capability));
                Assert.That(new AbstractFunctionAbstractCapabilityInvolvement().QueryInvolver(index), Is.Null);
            });
        }

        [Test]
        public void Verify_that_the_generic_traces_of_a_namespace_are_found()
        {
            var type = new Class { Id = "type" };
            var trace = new GenericTrace { Id = "trace" };
            var other = new RequirementsTrace { Id = "other" };
            type.OwnedTraces.Add(other);
            type.OwnedTraces.Add(trace);

            var index = ModelIndex.Create(type);

            Assert.Multiple(() =>
            {
                Assert.That(type.QueryContainedGenericTraces(index), Is.EqualTo(new[] { trace }));
                Assert.That(new Class().QueryContainedGenericTraces(index), Is.Empty);
            });
        }

        [Test]
        public void Verify_that_the_type_and_the_typed_elements_are_found()
        {
            var type = new Class { Id = "type" };
            var property = new Property { Id = "property", AbstractType = type };
            var untyped = new Property { Id = "untyped" };
            type.OwnedFeatures.Add(property);
            type.OwnedFeatures.Add(untyped);

            var index = ModelIndex.Create(type);

            Assert.Multiple(() =>
            {
                Assert.That(type.QueryTypedElements(index), Is.EqualTo(new[] { property }));
                Assert.That(new Class().QueryTypedElements(index), Is.Empty);
                Assert.That(property.QueryType(index), Is.SameAs(type));
                Assert.That(untyped.QueryType(index), Is.Null);
            });
        }
    }
}
