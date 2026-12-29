// ------------------------------------------------------------------------------------------------
// <copyright file="ReferenceExtensionsTestFixture.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Extensions.Tests
{
    using System.Linq;

    using Auriga.Core;
    using Auriga.Model.Cs;
    using Auriga.Model.Fa;
    using Auriga.Model.La;

    using NUnit.Framework;

    /// <summary>
    /// Tests how references are read that lead to an element of a file that is not loaded.
    /// </summary>
    [TestFixture]
    public class ReferenceExtensionsTestFixture
    {
        private const string Unloaded = "../library/library.capella#other";

        [Test]
        public void Verify_that_a_single_reference_into_a_file_that_is_not_loaded_is_recognized()
        {
            var trace = new FunctionRealization { Id = "trace" };
            trace.SingleValueReferencePropertyIdentifiers.Add(nameof(IFunctionRealization.TargetElement), Unloaded);
            trace.ReferenceTypes.Add(Unloaded, new ReferenceType("org.polarsys.capella.core.data.la", "http://www.polarsys.org/capella/core/la/7.0.0", "LogicalFunction"));

            var end = trace.QueryTargetEnd();

            Assert.Multiple(() =>
            {
                Assert.That(end.IsUnloaded, Is.True);
                Assert.That(end.IsAbsent, Is.False);
                Assert.That(end.Element, Is.Null);
                Assert.That(end.Identifier, Is.EqualTo(Unloaded));
                Assert.That(end.TypeName, Is.EqualTo("LogicalFunction"));
                Assert.That(end.Is<IAbstractFunction>(), Is.True);
                Assert.That(end.Is<IComponent>(), Is.False);
                Assert.That(trace.HasUnloadedTarget<ILogicalFunction>(), Is.True);
                Assert.That(trace.HasUnloadedSource<ILogicalFunction>(), Is.False);
                Assert.That(end.Describe(), Is.EqualTo("a LogicalFunction in a file that is not loaded"));
                Assert.That(end.Describe("a function"), Is.EqualTo("a function of a file that is not loaded"));
            });
        }

        [Test]
        public void Verify_that_an_element_without_a_class_in_the_file_is_of_no_type()
        {
            var trace = new FunctionRealization { Id = "trace" };
            trace.SingleValueReferencePropertyIdentifiers.Add(nameof(IFunctionRealization.TargetElement), Unloaded);

            var end = trace.QueryTargetEnd();

            Assert.Multiple(() =>
            {
                Assert.That(end.IsUnloaded, Is.True);
                Assert.That(end.Is<IAurigaElement>(), Is.False);
                Assert.That(end.Describe(), Is.EqualTo("an element in a file that is not loaded"));
            });
        }

        [Test]
        public void Verify_that_a_reference_to_an_element_that_the_own_file_does_not_have_leads_nowhere()
        {
            var trace = new FunctionRealization { Id = "trace" };
            trace.SingleValueReferencePropertyIdentifiers.Add(nameof(IFunctionRealization.TargetElement), "missing");

            Assert.Multiple(() =>
            {
                Assert.That(trace.QueryTargetEnd().IsAbsent, Is.True);
                Assert.That(trace.LeadsToUnloaded(nameof(IFunctionRealization.TargetElement)), Is.False);
            });
        }

        [Test]
        public void Verify_that_the_ends_of_a_list_keep_the_order_of_the_file()
        {
            var first = new PhysicalPort { Id = "first" };
            var last = new PhysicalPort { Id = "last" };
            var link = new PhysicalLink { Id = "link" };
            link.LinkEnds.Add(first);
            link.LinkEnds.Add(last);
            link.MultiValueReferencePropertyIdentifiers.Add(nameof(IPhysicalLink.LinkEnds), new() { "first", Unloaded, "last", "missing" });
            link.ResolvedReferences.Add(new ResolvedReference(nameof(IPhysicalLink.LinkEnds), "first", first));
            link.ResolvedReferences.Add(new ResolvedReference(nameof(IPhysicalLink.LinkEnds), "last", last));

            var ends = link.QueryEnds(nameof(IPhysicalLink.LinkEnds), link.LinkEnds);

            Assert.Multiple(() =>
            {
                Assert.That(ends.Select(end => end.Element?.Id ?? end.Identifier), Is.EqualTo(new[] { "first", Unloaded, "last" }));
                Assert.That(link.CountUnloaded(nameof(IPhysicalLink.LinkEnds)), Is.EqualTo(1));
                Assert.That(link.CountUnloaded<IPhysicalPort>(nameof(IPhysicalLink.LinkEnds)), Is.Zero, "the file gives no class");
                Assert.That(link.QueryUnresolvedIdentifiers(nameof(IPhysicalLink.LinkEnds)), Is.EqualTo(new[] { Unloaded, "missing" }));
            });
        }
    }
}
