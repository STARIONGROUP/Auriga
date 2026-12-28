// ------------------------------------------------------------------------------------------------
// <copyright file="MovedElementTestFixture.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Tests
{
    using System.Linq;

    using Auriga.Core;
    using Auriga.Model.Information;
    using Auriga.Model.Information.Datavalue;
    using Auriga.Model.La;

    using NUnit.Framework;

    /// <summary>
    /// Tests that an element that is set on a containment property, or added to a containment list, moves there:
    /// it is removed from the property or list that held it, so that it has one parent at most.
    /// </summary>
    [TestFixture]
    public class MovedElementTestFixture
    {
        private LiteralNumericValue value = null!;

        private Property first = null!;

        private Property second = null!;

        [SetUp]
        public void SetUp()
        {
            this.value = new LiteralNumericValue { Id = "value" };
            this.first = new Property { Id = "first", OwnedMinCard = this.value };
            this.second = new Property { Id = "second" };
        }

        [Test]
        public void Verify_that_an_element_moves_between_the_properties_of_two_elements()
        {
            this.second.OwnedMaxCard = this.value;

            Assert.Multiple(() =>
            {
                Assert.That(this.first.OwnedMinCard, Is.Null);
                Assert.That(this.first.QueryContainedElements(), Is.Empty);
                Assert.That(this.second.OwnedMaxCard, Is.SameAs(this.value));
                Assert.That(this.value.Container, Is.SameAs(this.second));
            });

            this.second.OwnedMaxCard = null!;

            Assert.That(this.value.Container, Is.Null);
        }

        [Test]
        public void Verify_that_an_element_moves_between_two_properties_of_one_element()
        {
            this.first.OwnedMaxCard = this.value;

            Assert.Multiple(() =>
            {
                Assert.That(this.first.OwnedMinCard, Is.Null);
                Assert.That(this.first.OwnedMaxCard, Is.SameAs(this.value));
                Assert.That(this.value.Container, Is.SameAs(this.first));
            });
        }

        [Test]
        public void Verify_that_the_element_that_is_replaced_has_no_container()
        {
            var replaced = new LiteralNumericValue { Id = "replaced" };
            this.second.OwnedMinCard = replaced;

            this.second.OwnedMinCard = this.value;

            Assert.Multiple(() =>
            {
                Assert.That(replaced.Container, Is.Null);
                Assert.That(this.first.OwnedMinCard, Is.Null);
                Assert.That(this.second.QueryContainedElements(), Is.EqualTo(new IAurigaElement[] { this.value }));
            });
        }

        [Test]
        public void Verify_that_an_element_can_be_replaced_by_one_it_contains()
        {
            var inner = new BinaryExpression { Id = "inner" };
            var outer = new BinaryExpression { Id = "outer", OwnedLeftOperand = inner };
            var root = new BinaryExpression { Id = "root", OwnedLeftOperand = outer };

            root.OwnedLeftOperand = inner;

            Assert.Multiple(() =>
            {
                Assert.That(root.QueryAllContainedElements(), Is.EqualTo(new[] { inner }));
                Assert.That(inner.Container, Is.SameAs(root));
                Assert.That(outer.Container, Is.Null);
                Assert.That(outer.OwnedLeftOperand, Is.Null);
            });
        }

        [Test]
        public void Verify_that_an_element_moves_from_a_property_to_a_list_and_back()
        {
            var package = new DataPkg { Id = "package" };

            package.OwnedDataValues.Add(this.value);

            Assert.Multiple(() =>
            {
                Assert.That(this.first.OwnedMinCard, Is.Null);
                Assert.That(package.OwnedDataValues.Single(), Is.SameAs(this.value));
                Assert.That(this.value.Container, Is.SameAs(package));
            });

            this.first.OwnedMinCard = this.value;

            Assert.Multiple(() =>
            {
                Assert.That(package.OwnedDataValues, Is.Empty);
                Assert.That(this.first.OwnedMinCard, Is.SameAs(this.value));
                Assert.That(this.value.Container, Is.SameAs(this.first));
            });
        }

        [Test]
        public void Verify_that_an_element_moves_between_two_lists()
        {
            var source = Function("source", "a", "b", "c");
            var target = Function("target", "d", "e");
            var a = source.OwnedFunctions[0];
            var b = source.OwnedFunctions[1];
            var e = target.OwnedFunctions[1];

            target.OwnedFunctions.Insert(1, b);
            Assert.That(Names(source) + " | " + Names(target), Is.EqualTo("a c | d b e"));

            target.OwnedFunctions[2] = a;

            Assert.Multiple(() =>
            {
                Assert.That(Names(source) + " | " + Names(target), Is.EqualTo("c | d b a"));
                Assert.That(a.Container, Is.SameAs(target));
                Assert.That(b.Container, Is.SameAs(target));
                Assert.That(e.Container, Is.Null, "it was replaced");
            });
        }

        [Test]
        public void Verify_that_an_element_moves_between_two_lists_of_one_element()
        {
            var function = Function("function", "a", "b");
            var a = function.OwnedFunctions[0];

            function.OwnedMigratedElements.Add(a);

            Assert.Multiple(() =>
            {
                Assert.That(Names(function), Is.EqualTo("b"));
                Assert.That(function.OwnedMigratedElements.Single(), Is.SameAs(a));
                Assert.That(a.Container, Is.SameAs(function));
            });
        }

        [Test]
        public void Verify_that_AddRange_moves_all_elements_of_another_list()
        {
            var source = Function("source", "a", "b", "c");
            var target = Function("target", "d");

            target.OwnedFunctions.AddRange(source.OwnedFunctions);

            Assert.Multiple(() =>
            {
                Assert.That(source.OwnedFunctions, Is.Empty);
                Assert.That(Names(target), Is.EqualTo("d a b c"));
                Assert.That(target.OwnedFunctions.All(function => function.Container == target), Is.True);
            });
        }

        [TestCase("root", TestName = "Verify_that_AddRange_changes_nothing_when_an_element_contains_the_owner")]
        [TestCase("target", TestName = "Verify_that_AddRange_changes_nothing_when_an_element_is_the_owner")]
        [TestCase("present", TestName = "Verify_that_AddRange_changes_nothing_when_an_element_is_in_the_list")]
        [TestCase("a", TestName = "Verify_that_AddRange_changes_nothing_when_an_element_is_passed_twice")]
        [TestCase("separate", TestName = "Verify_that_AddRange_changes_nothing_when_an_element_cannot_be_moved")]
        [TestCase(null, TestName = "Verify_that_AddRange_changes_nothing_when_an_element_is_null")]
        public void Verify_that_AddRange_changes_nothing_when_an_element_is_refused(string? refused)
        {
            var root = Function("root", "target");
            var target = (LogicalFunction)root.OwnedFunctions[0];
            target.OwnedFunctions.Add(new LogicalFunction { Id = "present" });
            var source = Function("source", "a", "b");
            var separate = new LogicalFunction { Id = "separate" };
            var list = new ContainerList<LogicalFunction>(root) { separate };

            var elements = new[] { root, target, target.OwnedFunctions[0], source.OwnedFunctions[0], separate };
            var element = elements.SingleOrDefault(candidate => candidate.Id == refused);
            var range = new[] { source.OwnedFunctions[0], source.OwnedFunctions[1], element! };

            Assert.Multiple(() =>
            {
                Assert.That(
                    () => target.OwnedFunctions.AddRange(range),
                    refused == null ? Throws.ArgumentNullException : Throws.InvalidOperationException.With.Message.Contains(refused));
                Assert.That(Names(source) + " | " + Names(target), Is.EqualTo("a b | present"));
                Assert.That(source.OwnedFunctions.All(function => function.Container == source), Is.True);
                Assert.That(root.Container, Is.Null);
                Assert.That(target.Container, Is.SameAs(root));
                Assert.That(list.Single().Container, Is.SameAs(root));
            });
        }

        [Test]
        public void Verify_that_setting_a_value_again_restores_its_container()
        {
            this.value.Container = null;

            this.first.OwnedMinCard = this.value;

            Assert.Multiple(() =>
            {
                Assert.That(this.first.OwnedMinCard, Is.SameAs(this.value));
                Assert.That(this.value.Container, Is.SameAs(this.first));
            });
        }

        [Test]
        public void Verify_that_the_copy_constructor_moves_the_elements_when_it_sets_their_container()
        {
            var source = Function("source", "a", "b");
            var owner = new LogicalFunction { Id = "owner" };

            var copy = new ContainerList<Auriga.Model.Fa.IAbstractFunction>(source.OwnedFunctions, owner, updateContaineeContainer: true);

            Assert.Multiple(() =>
            {
                Assert.That(source.OwnedFunctions, Is.Empty);
                Assert.That(copy, Has.Count.EqualTo(2));
                Assert.That(copy.All(function => function.Container == owner), Is.True);
            });
        }

        [Test]
        public void Verify_that_a_detail_of_an_annotation_moves()
        {
            var detail = new EStringToStringMapEntry { Id = "detail" };
            var source = new EAnnotation();
            var target = new EAnnotation();
            source.Details.Add(detail);

            target.Details.Add(detail);

            Assert.Multiple(() =>
            {
                Assert.That(source.Details, Is.Empty);
                Assert.That(target.Details.Single(), Is.SameAs(detail));
                Assert.That(detail.Container, Is.SameAs(target));
            });
        }

        [Test]
        public void Verify_that_a_list_refuses_an_element_it_contains()
        {
            var source = Function("source", "a", "b");

            Assert.Multiple(() =>
            {
                Assert.That(() => source.OwnedFunctions.Add(source.OwnedFunctions[0]), Throws.InvalidOperationException);
                Assert.That(() => source.OwnedFunctions[1] = source.OwnedFunctions[0], Throws.InvalidOperationException);
                Assert.That(Names(source), Is.EqualTo("a b"));
                Assert.That(source.OwnedFunctions.All(function => function.Container == source), Is.True);
            });
        }

        [Test]
        public void Verify_that_an_element_is_not_moved_into_itself()
        {
            // root contains a, which contains b, which contains c.
            var root = Function("root", "a");
            var a = root.OwnedFunctions[0];
            var b = new LogicalFunction { Id = "b" };
            var c = new LogicalFunction { Id = "c" };
            a.OwnedFunctions.Add(b);
            b.OwnedFunctions.Add(c);
            c.OwnedFunctions.Add(new LogicalFunction { Id = "d" });

            Assert.Multiple(() =>
            {
                Assert.That(() => a.OwnedFunctions.Add(a), Throws.InvalidOperationException);
                Assert.That(() => b.OwnedFunctions.Add(a), Throws.InvalidOperationException.With.Message.Contains("'a'"));
                Assert.That(() => c.OwnedFunctions.Insert(0, a), Throws.InvalidOperationException.With.Message.Contains("'a'"));
                Assert.That(() => c.OwnedFunctions[0] = a, Throws.InvalidOperationException.With.Message.Contains("'a'"));

                Assert.That(string.Join(" ", root.QueryAllContainedElements().Select(element => element.Id)), Is.EqualTo("a b c d"));
                Assert.That(a.Container, Is.SameAs(root));
            });
        }

        [Test]
        public void Verify_that_a_property_is_not_set_to_an_element_that_contains_its_owner()
        {
            var inner = new BinaryExpression { Id = "inner" };
            var outer = new BinaryExpression { Id = "outer", OwnedLeftOperand = inner };
            var root = new BinaryExpression { Id = "root", OwnedLeftOperand = outer };

            Assert.Multiple(() =>
            {
                Assert.That(() => inner.OwnedRightOperand = outer, Throws.InvalidOperationException.With.Message.Contains("'outer'"));
                Assert.That(() => outer.OwnedRightOperand = outer, Throws.InvalidOperationException.With.Message.Contains("'outer'"));

                Assert.That(root.QueryAllContainedElements(), Is.EqualTo(new[] { outer, inner }));
                Assert.That(outer.Container, Is.SameAs(root));
                Assert.That(inner.OwnedRightOperand, Is.Null);
            });
        }

        [Test]
        public void Verify_that_a_property_refuses_an_element_of_a_list_that_was_created_on_its_own()
        {
            var element = new LiteralNumericValue { Id = "element" };
            var list = new ContainerList<LiteralNumericValue>(this.second) { element };

            Assert.Multiple(() =>
            {
                Assert.That(() => this.first.OwnedMinCard = element, Throws.InvalidOperationException.With.Message.Contains("element"));
                Assert.That(this.first.OwnedMinCard, Is.SameAs(this.value));
                Assert.That(this.value.Container, Is.SameAs(this.first));
                Assert.That(list.Single().Container, Is.SameAs(this.second));
            });
        }

        [Test]
        public void Verify_that_a_property_can_be_set_to_an_element_that_already_has_its_container()
        {
            var element = new LiteralNumericValue { Id = "element", Container = this.second };

            this.second.OwnedMinCard = element;

            Assert.Multiple(() =>
            {
                Assert.That(this.second.OwnedMinCard, Is.SameAs(element));
                Assert.That(element.Container, Is.SameAs(this.second));
            });
        }

        [Test]
        public void Verify_that_an_element_that_moves_is_in_the_document_of_its_new_container()
        {
            var child = new LogicalFunction { Id = "child", SourceDocument = "a" };
            var moved = new LogicalFunction { Id = "moved", SourceDocument = "a", OwnedFunctions = { child } };
            var from = new LogicalFunction { Id = "from", SourceDocument = "a", OwnedFunctions = { moved } };
            var to = new LogicalFunction { Id = "to", SourceDocument = "b" };

            to.OwnedFunctions.Add(moved);

            Assert.Multiple(() =>
            {
                Assert.That((moved.SourceDocument, moved.QueryDocument(), moved.OriginalDocument), Is.EqualTo(((string?)null, "b", "a")));
                Assert.That((child.SourceDocument, child.QueryDocument(), child.OriginalDocument), Is.EqualTo(((string?)null, "b", "a")));
                Assert.That(from.SourceDocument, Is.EqualTo("a"));
            });

            to.OwnedFunctions.Clear();

            Assert.That((moved.QueryDocument(), child.QueryDocument(), moved.OriginalDocument), Is.EqualTo(((string?)null, (string?)null, "a")));
        }

        [Test]
        public void Verify_that_the_root_of_a_fragment_keeps_its_document_when_it_or_its_container_moves()
        {
            var inside = new LogicalFunction { Id = "inside", SourceDocument = "f" };
            var fragment = new LogicalFunction { Id = "fragment", SourceDocument = "f", OwnedFunctions = { inside } };
            var container = new LogicalFunction { Id = "container", SourceDocument = "a", OwnedFunctions = { fragment } };
            var from = new LogicalFunction { Id = "from", SourceDocument = "a", OwnedFunctions = { container } };
            var to = new LogicalFunction { Id = "to", SourceDocument = "b" };

            to.OwnedFunctions.Add(container);
            Assert.That((from.OwnedFunctions.Count, container.QueryDocument(), fragment.SourceDocument, inside.SourceDocument), Is.EqualTo((0, "b", "f", "f")));

            from.OwnedFunctions.Add(fragment);
            Assert.That((fragment.SourceDocument, inside.SourceDocument), Is.EqualTo(("f", "f")));
        }

        [Test]
        public void Verify_that_an_element_keeps_its_document_when_it_cannot_be_moved_or_stays_in_its_container()
        {
            var child = new LogicalFunction { Id = "child", SourceDocument = "a" };
            var other = new LogicalFunction { Id = "other", SourceDocument = "a" };
            var parent = new LogicalFunction { Id = "parent", SourceDocument = "a", OwnedFunctions = { child, other } };
            _ = new LogicalFunction { Id = "root", SourceDocument = "a", OwnedFunctions = { parent } };

            Assert.That(() => child.OwnedFunctions.Add(parent), Throws.InvalidOperationException);
            parent.OwnedFunctions.Move(0, 1);

            Assert.That((parent.SourceDocument, child.SourceDocument), Is.EqualTo(("a", "a")));
        }

        [Test]
        public void Verify_that_an_element_keeps_its_document_when_its_container_has_none()
        {
            var child = new LogicalFunction { Id = "child", SourceDocument = "a" };
            var parent = new LogicalFunction { Id = "parent", OwnedFunctions = { child } };

            parent.OwnedFunctions.Remove(child);

            Assert.That(child.SourceDocument, Is.EqualTo("a"));
        }

        private static LogicalFunction Function(string id, params string[] children)
        {
            var function = new LogicalFunction { Id = id };
            function.OwnedFunctions.AddRange(children.Select(child => new LogicalFunction { Id = child }));

            return function;
        }

        private static string Names(LogicalFunction function)
        {
            return string.Join(" ", function.OwnedFunctions.Select(child => child.Id));
        }
    }
}
