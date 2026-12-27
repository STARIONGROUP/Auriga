// ------------------------------------------------------------------------------------------------
// <copyright file="AurigaElementContainerTestFixture.cs" company="Starion Group S.A.">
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
    using Auriga.Model.Fa;
    using Auriga.Model.Information.Datavalue;
    using Auriga.Model.La;

    using NUnit.Framework;

    /// <summary>
    /// Tests that an <see cref="Auriga.Core.AurigaElement"/> cannot be contained in itself, and that an
    /// attempt leaves the model as it was.
    /// </summary>
    [TestFixture]
    public class AurigaElementContainerTestFixture
    {
        private LogicalFunction root = null!;

        private LogicalFunction child = null!;

        private LogicalFunction grandchild = null!;

        [SetUp]
        public void SetUp()
        {
            this.root = new LogicalFunction { Id = "root" };
            this.child = new LogicalFunction { Id = "child" };
            this.grandchild = new LogicalFunction { Id = "grandchild" };

            this.root.OwnedFunctions.Add(this.child);
            this.child.OwnedFunctions.Add(this.grandchild);
        }

        [Test]
        public void Verify_that_an_element_cannot_be_its_own_container()
        {
            Assert.Multiple(() =>
            {
                Assert.That(() => this.root.Container = this.root, Throws.InvalidOperationException.With.Message.Contains("'root'"));
                Assert.That(() => this.root.Container = this.grandchild, Throws.InvalidOperationException.With.Message.Contains("'root'"));
                Assert.That(this.root.Container, Is.Null);
            });
        }

        [Test]
        public void Verify_that_adding_an_element_to_its_own_content_leaves_the_model_unchanged()
        {
            Assert.Multiple(() =>
            {
                Assert.That(() => this.grandchild.OwnedFunctions.Add(this.root), Throws.InvalidOperationException);
                Assert.That(() => this.grandchild.OwnedFunctions.Insert(0, this.root), Throws.InvalidOperationException);

                Assert.That(this.grandchild.OwnedFunctions, Is.Empty);
                Assert.That(this.root.Container, Is.Null);
                Assert.That(this.root.QueryAllContainedElements(), Is.EqualTo(new[] { this.child, this.grandchild }));
            });
        }

        [Test]
        public void Verify_that_replacing_an_element_by_one_that_contains_it_leaves_the_model_unchanged()
        {
            Assert.Multiple(() =>
            {
                Assert.That(() => this.child.OwnedFunctions[0] = this.root, Throws.InvalidOperationException);

                Assert.That(this.child.OwnedFunctions.Single(), Is.SameAs(this.grandchild));
                Assert.That(this.grandchild.Container, Is.SameAs(this.child));
                Assert.That(this.root.Container, Is.Null);
            });
        }

        [Test]
        public void Verify_that_a_single_valued_property_refuses_an_element_that_contains_its_owner()
        {
            var operand = new BinaryExpression { Id = "operand" };
            var expression = new BinaryExpression { Id = "expression", OwnedLeftOperand = operand };

            Assert.Multiple(() =>
            {
                Assert.That(() => operand.OwnedLeftOperand = expression, Throws.InvalidOperationException);
                Assert.That(() => operand.OwnedLeftOperand = operand, Throws.InvalidOperationException);

                Assert.That(operand.OwnedLeftOperand, Is.Null);
                Assert.That(expression.Container, Is.Null);
                Assert.That(operand.Container, Is.SameAs(expression));
            });
        }

        [Test]
        public void Verify_that_an_element_removed_from_a_single_valued_property_can_contain_its_former_owner()
        {
            var first = new BinaryExpression { Id = "first" };
            var second = new BinaryExpression { Id = "second" };
            var expression = new BinaryExpression { Id = "expression", OwnedLeftOperand = first };

            expression.OwnedLeftOperand = second;
            expression.OwnedLeftOperand = null;

            Assert.Multiple(() =>
            {
                Assert.That(first.Container, Is.Null, "it was replaced");
                Assert.That(second.Container, Is.Null, "it was removed");
                Assert.That(() => first.OwnedLeftOperand = expression, Throws.Nothing);
                Assert.That(expression.Container, Is.SameAs(first));
            });
        }

        [Test]
        public void Verify_that_a_value_set_again_or_still_held_by_another_property_keeps_its_container()
        {
            var operand = new BinaryExpression { Id = "operand" };
            var expression = new BinaryExpression { Id = "expression", OwnedLeftOperand = operand };

            expression.OwnedLeftOperand = operand;
            Assert.That(operand.Container, Is.SameAs(expression));

            expression.OwnedRightOperand = operand;
            expression.OwnedLeftOperand = null;
            Assert.That(operand.Container, Is.SameAs(expression));
        }

        [Test]
        public void Verify_that_a_loop_through_an_element_with_a_new_container_ends_in_an_exception()
        {
            // The operand is given to another expression without being removed from the first one.
            var operand = new BinaryExpression { Id = "operand" };
            var expression = new BinaryExpression { Id = "expression", OwnedLeftOperand = operand };
            var other = new BinaryExpression { Id = "other", OwnedLeftOperand = operand };

            Assert.That(expression.QueryAllContainedElements(), Is.EqualTo(new[] { operand }), "it is still in both");

            operand.OwnedLeftOperand = expression;

            Assert.Multiple(() =>
            {
                Assert.That(() => expression.QueryAllContainedElements().Count(), Throws.InvalidOperationException);
                Assert.That(() => other.QueryAllContainedElements().Count(), Throws.InvalidOperationException);
            });
        }

        [Test]
        public void Verify_that_all_contained_elements_are_listed_depth_first()
        {
            var second = new LogicalFunction { Id = "second" };
            this.root.OwnedFunctions.Add(second);

            Assert.That(this.root.QueryAllContainedElements(), Is.EqualTo(new[] { this.child, this.grandchild, second }));
        }

        [Test]
        public void Verify_that_the_elements_of_a_very_deep_model_are_listed()
        {
            const int Depth = 100_000;

            var top = new LogicalFunction { Id = "bottom" };
            for (var index = 0; index < Depth; index++)
            {
                var parent = new LogicalFunction { Id = "f" + index };
                parent.OwnedFunctions.Add(top);
                top = parent;
            }

            Assert.That(top.QueryAllContainedElements().Count(), Is.EqualTo(Depth));
        }

        [Test]
        public void Verify_that_the_copy_constructor_leaves_the_containers_unchanged_when_an_element_contains_the_owner()
        {
            var other = new LogicalFunction { Id = "other" };
            var source = new LogicalFunction { Id = "source" };
            source.OwnedFunctions.AddRange(new[] { other, this.root });

            Assert.Multiple(() =>
            {
                Assert.That(
                    () => new ContainerList<IAbstractFunction>(source.OwnedFunctions, this.grandchild, updateContaineeContainer: true),
                    Throws.InvalidOperationException.With.Message.Contains("'root'"));
                Assert.That(other.Container, Is.SameAs(source));
                Assert.That(this.root.Container, Is.SameAs(source));
            });
        }

        [Test]
        public void Verify_that_an_element_can_still_be_moved_within_the_model()
        {
            this.child.OwnedFunctions.Remove(this.grandchild);
            this.root.OwnedFunctions.Remove(this.child);
            this.grandchild.OwnedFunctions.Add(this.child);

            Assert.Multiple(() =>
            {
                Assert.That(this.child.Container, Is.SameAs(this.grandchild));
                Assert.That(this.grandchild.Container, Is.Null);
            });
        }
    }
}
