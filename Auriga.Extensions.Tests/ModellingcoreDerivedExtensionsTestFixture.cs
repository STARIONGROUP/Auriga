// ------------------------------------------------------------------------------------------------
// <copyright file="ModellingcoreDerivedExtensionsTestFixture.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Extensions.Tests
{
    using System.Linq;

    using Auriga.Model.Capellacore;
    using Auriga.Model.Fa;
    using Auriga.Model.Information;
    using Auriga.Model.La;

    using NUnit.Framework;

    /// <summary>
    /// Tests the derived features of the package <c>modellingcore</c>.
    /// </summary>
    [TestFixture]
    public class ModellingcoreDerivedExtensionsTestFixture
    {
        [Test]
        public void Verify_that_the_traces_of_an_element_are_found()
        {
            var root = new LogicalFunction { Id = "root" };
            var first = new LogicalFunction { Id = "first" };
            var second = new LogicalFunction { Id = "second" };
            var realization = new FunctionRealization { Id = "realization", SourceElement = first, TargetElement = second };
            root.OwnedFunctions.Add(first);
            root.OwnedFunctions.Add(second);
            first.OwnedFunctionRealizations.Add(realization);

            var index = ModelIndex.Create(root);

            Assert.Multiple(() =>
            {
                Assert.That(first.QueryOutgoingTraces(index), Is.EqualTo(new[] { realization }));
                Assert.That(first.QueryIncomingTraces(index), Is.Empty);
                Assert.That(second.QueryIncomingTraces(index), Is.EqualTo(new[] { realization }));
                Assert.That(second.QueryOutgoingTraces(index), Is.Empty);
            });
        }

        [Test]
        public void Verify_that_the_flows_of_an_element_are_found()
        {
            var root = new LogicalComponent { Id = "root" };
            var first = new ComponentPort { Id = "first" };
            var second = new ComponentPort { Id = "second" };
            var exchange = new ComponentExchange { Id = "exchange", Source = first, Target = second };
            var loop = new ComponentExchange { Id = "loop", Source = first, Target = first };
            root.OwnedFeatures.Add(first);
            root.OwnedFeatures.Add(second);
            root.OwnedComponentExchanges.Add(exchange);
            root.OwnedComponentExchanges.Add(loop);

            var index = ModelIndex.Create(root);

            Assert.Multiple(() =>
            {
                Assert.That(first.QueryOutgoingInformationFlows(index), Is.EqualTo(new[] { exchange, loop }));
                Assert.That(first.QueryIncomingInformationFlows(index), Is.EqualTo(new[] { loop }));
                Assert.That(first.QueryInformationFlows(index), Is.EqualTo(new[] { exchange, loop, loop }));
                Assert.That(second.QueryIncomingInformationFlows(index), Is.EqualTo(new[] { exchange }));
                Assert.That(second.QueryInformationFlows(index), Is.EqualTo(new[] { exchange }));
            });
        }

        [Test]
        public void Verify_that_the_constraints_and_the_typed_elements_are_found()
        {
            var type = new Class { Id = "type" };
            var property = new Property { Id = "property", AbstractType = type };
            var constraint = new Constraint { Id = "constraint" };
            constraint.ConstrainedElements.Add(property);
            type.OwnedFeatures.Add(property);
            type.OwnedConstraints.Add(constraint);

            var index = ModelIndex.Create(type);

            Assert.Multiple(() =>
            {
                Assert.That(property.QueryConstraints(index), Is.EqualTo(new[] { constraint }));
                Assert.That(type.QueryConstraints(index), Is.Empty);
                Assert.That(constraint.QueryContext(index), Is.SameAs(type));
                Assert.That(new Constraint().QueryContext(index), Is.Null);
                Assert.That(type.QueryAbstractTypedElements(index).ToList(), Is.EqualTo(new[] { property }));
            });
        }
    }
}
