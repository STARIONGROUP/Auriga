// ------------------------------------------------------------------------------------------------
// <copyright file="ModelIndexTestFixture.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Extensions.Tests
{
    using System.Linq;
    using System.Threading;

    using Auriga.Model.Fa;
    using Auriga.Model.Information.Datavalue;
    using Auriga.Model.La;

    using NUnit.Framework;

    /// <summary>
    /// Tests the index of a model: the elements, the elements of a type, and who refers to an element.
    /// </summary>
    [TestFixture]
    public class ModelIndexTestFixture
    {
        [Test]
        public void Verify_that_the_index_knows_the_elements_and_who_refers_to_them()
        {
            var root = new LogicalFunction { Id = "root" };
            var first = new LogicalFunction { Id = "first" };
            var second = new LogicalFunction { Id = "second" };
            var realization = new FunctionRealization { Id = "realization", SourceElement = first, TargetElement = second };
            root.OwnedFunctions.Add(first);
            root.OwnedFunctions.Add(second);
            first.OwnedFunctionRealizations.Add(realization);

            var library = new LogicalFunction { Id = "library" };
            var libraryFunction = new LogicalFunction { Id = "libraryFunction" };
            library.OwnedFunctions.Add(libraryFunction);
            second.OwnedFunctionRealizations.Add(new FunctionRealization { Id = "toLibrary", SourceElement = second, TargetElement = libraryFunction });

            var index = ModelIndex.Create(first);

            Assert.Multiple(() =>
            {
                Assert.That(index.Elements.Select(element => element.Id), Is.EqualTo(Texts("root", "first", "realization", "second", "toLibrary", "library", "libraryFunction")), "the whole model, and the model it refers to");
                Assert.That(index.QueryElements<IFunctionRealization>().Select(element => element.Id), Is.EqualTo(Texts("realization", "toLibrary")));
                Assert.That(index.QueryElements<IFunctionRealization>(), Is.SameAs(index.QueryElements<IFunctionRealization>()));
                Assert.That(index.QueryReferences(second).Select(reference => (reference.Source.Id, reference.PropertyName)), Is.EquivalentTo(new[] { ("realization", "TargetElement"), ("toLibrary", "SourceElement") }));
                Assert.That(index.QueryReferencers<IFunctionRealization>(second, "TargetElement"), Is.EqualTo(new[] { realization }));
                Assert.That(index.QueryReferencers<IFunctionRealization>(second, "RealizedFlow"), Is.Empty);
                Assert.That(index.QueryReferencers<ILogicalFunction>(second, "TargetElement"), Is.Empty);
                Assert.That(index.QueryReferences(root), Is.Empty, "a containment is not a reference");
                Assert.That(index.QueryReferences(libraryFunction), Has.Count.EqualTo(1));
            });
        }

        [Test]
        public void Verify_that_a_list_of_references_and_a_single_contained_element_are_told_apart()
        {
            var state = new Auriga.Model.Capellacommon.State { Id = "state" };
            var function = new LogicalFunction { Id = "function" };
            function.AvailableInStates.Add(state);

            var property = new Auriga.Model.Information.Property { Id = "property" };
            var minimum = new LiteralNumericValue { Id = "minimum" };
            property.OwnedMinCard = minimum;

            var index = ModelIndex.Create(new Auriga.Core.IAurigaElement[] { function, state, property });

            Assert.Multiple(() =>
            {
                Assert.That(index.QueryReferences(state).Single().PropertyName, Is.EqualTo("AvailableInStates"));
                Assert.That(index.QueryReferences(minimum), Is.Empty, "the property contains its minimum");
                Assert.That(index.Elements, Does.Contain(minimum));
                Assert.That(index.QueryReferences(state)[0], Is.EqualTo(new ElementReference(function, "AvailableInStates")));
                Assert.That(index.QueryReferences(state)[0] == new ElementReference(function, "AvailableInStates"), Is.True);
                Assert.That(index.QueryReferences(state)[0] != new ElementReference(state, "AvailableInStates"), Is.True);
                Assert.That(index.QueryReferences(state)[0].Equals((object)"text"), Is.False);
                Assert.That(index.QueryReferences(state)[0].GetHashCode(), Is.EqualTo(new ElementReference(function, "AvailableInStates").GetHashCode()));
            });
        }

        [Test]
        public void Verify_that_arguments_are_checked_and_the_work_can_be_cancelled()
        {
            var root = new LogicalFunction { Id = "root" };
            root.OwnedFunctions.Add(new LogicalFunction { Id = "child" });

            using var cancellation = new CancellationTokenSource();
            cancellation.Cancel();

            var index = ModelIndex.Create(root);

            Assert.Multiple(() =>
            {
                Assert.That(() => ModelIndex.Create((Auriga.Core.IAurigaElement)null!), Throws.ArgumentNullException);
                Assert.That(() => ModelIndex.Create((System.Collections.Generic.IEnumerable<Auriga.Core.IAurigaElement>)null!), Throws.ArgumentNullException);
                Assert.That(() => ModelIndex.Create(root, cancellation.Token), Throws.InstanceOf<System.OperationCanceledException>());
                Assert.That(() => index.QueryReferences(null!), Throws.ArgumentNullException);
                Assert.That(() => index.QueryReferencers<ILogicalFunction>(root, null!).ToList(), Throws.ArgumentNullException);
            });
        }

        /// <summary>
        /// The texts as a list, to compare with.
        /// </summary>
        private static string[] Texts(params string[] texts)
        {
            return texts;
        }

        [Test]
        public void Verify_that_a_reference_to_an_element_of_its_own_is_indexed_and_a_containment_is_not()
        {
            var machine = new Auriga.Model.Capellacommon.StateMachine { Id = "machine" };
            var region = new Auriga.Model.Capellacommon.Region { Id = "region" };
            var transition = new Auriga.Model.Capellacommon.StateTransition { Id = "transition" };
            var guard = new Auriga.Model.Capellacore.Constraint { Id = "guard" };
            machine.OwnedRegions.Add(region);
            region.OwnedTransitions.Add(transition);
            transition.OwnedConstraints.Add(guard);
            transition.Guard = guard;

            var property = new Auriga.Model.Information.Property { Id = "property" };
            var minimum = new Auriga.Model.Information.Datavalue.LiteralNumericValue { Id = "minimum" };
            property.OwnedMinCard = minimum;

            var index = ModelIndex.Create(new Auriga.Core.IAurigaElement[] { machine, property });

            Assert.Multiple(() =>
            {
                Assert.That(index.QueryReferencers<Auriga.Model.Capellacommon.IStateTransition>(guard, nameof(Auriga.Model.Capellacommon.IStateTransition.Guard)), Is.EqualTo(new[] { transition }), "the guard is a reference, also to a constraint the transition holds");
                Assert.That(index.QueryReferences(minimum), Is.Empty, "a contained element is not referred to");
            });
        }
    }
}
