// ------------------------------------------------------------------------------------------------
// <copyright file="PhysicalPathRulesTestFixture.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Tests.Rules.ComponentsA
{
    using System.Linq;

    using Auriga.Core;
    using Auriga.Model.Capellacore;
    using Auriga.Model.Cs;
    using Auriga.Model.Pa;

    using NUnit.Framework;

    /// <summary>
    /// Tests the check on a physical path of the category <c>design/well-formedness/components</c>.
    /// </summary>
    [TestFixture]
    public class PhysicalPathRulesTestFixture : ComponentsATestFixture
    {
        private PhysicalPath path = null!;

        private Part first = null!;

        private Part second = null!;

        private Part third = null!;

        private Part fourth = null!;

        [SetUp]
        public void SetUp()
        {
            this.first = this.AddNode("N1");
            this.second = this.AddNode("N2");
            this.third = this.AddNode("N3");
            this.fourth = this.AddNode("N4");

            this.path = new PhysicalPath { Id = "path", Name = "Route" };
            ((PhysicalComponent)this.first.AbstractType).OwnedPhysicalPath.Add(this.path);
        }

        [Test]
        [Breaks("DWF_DC_03")]
        public void Verify_that_a_physical_path_that_involves_nothing_breaks_DWF_DC_03()
        {
            var results = RuleRunner.Run("DWF_DC_03", this.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.path }));
                Assert.That(results[0].Message, Is.EqualTo("Physical Path 'Route' involves nothing."));
                Assert.That(results[0].Severity, Is.EqualTo(Severity.Warning));
            });
        }

        [Test]
        [Breaks("DWF_DC_03")]
        public void Verify_that_a_physical_path_with_involvements_that_are_not_valid_breaks_DWF_DC_03()
        {
            var alone = this.Involve(this.first);
            var empty = this.Involve(null);
            var part = this.Involve(this.second);
            var link = this.Involve(this.AddLink("L34", this.third, this.fourth));
            var after = this.Involve(this.fourth);
            Chain(part, link, after);

            var results = RuleRunner.Run("DWF_DC_03", this.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.path }));
                Assert.That(results[0].Message, Is.EqualTo("Physical Path 'Route' has 3 involvement(s) that are not valid: the involvement of Part 'N1' involves a part and is connected to nothing; an involvement involves nothing; the involvement of Part 'N2' involves a part that is not at an end of the physical link that follows."));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new IAurigaElement[] { alone, empty, part }));
            });
        }

        [Test]
        [Breaks("DWF_DC_03")]
        public void Verify_that_a_physical_link_followed_by_two_involvements_or_by_a_part_it_does_not_reach_breaks_DWF_DC_03()
        {
            var start = this.Involve(this.first);
            var link = this.Involve(this.AddLink("L12", this.first, this.second));
            var wrong = this.Involve(this.third);
            Chain(start, link, wrong);

            var other = this.Involve(this.AddLink("L34", this.third, this.fourth));
            Chain(wrong, other);
            other.NextInvolvements.Add(this.Involve(this.fourth));
            other.NextInvolvements.Add(this.Involve(this.third));

            var results = RuleRunner.Run("DWF_DC_03", this.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results, Has.Count.EqualTo(1));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new IAurigaElement[] { link, other }));
                Assert.That(results[0].Message, Does.Contain("the involvement of Physical Link 'L12' involves a physical link that does not arrive at what follows"));
                Assert.That(results[0].Message, Does.Contain("the involvement of Physical Link 'L34' involves a physical link and does not have exactly one involvement after it"));
            });
        }

        [Test]
        [Breaks("DWF_DC_03")]
        public void Verify_that_a_physical_path_in_two_pieces_breaks_DWF_DC_03()
        {
            Chain(this.Involve(this.first), this.Involve(this.AddLink("L12", this.first, this.second)), this.Involve(this.second));
            Chain(this.Involve(this.third), this.Involve(this.AddLink("L34", this.third, this.fourth)), this.Involve(this.fourth));

            var results = RuleRunner.Run("DWF_DC_03", this.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.path }));
                Assert.That(results[0].Message, Is.EqualTo("Physical Path 'Route' is not well formed: its parts and physical links do not make one connected chain."));
            });
        }

        [Test]
        [Breaks("DWF_DC_03")]
        public void Verify_that_a_physical_path_that_is_a_ring_breaks_DWF_DC_03()
        {
            var start = this.Involve(this.first);
            var back = this.Involve(this.AddLink("L21", this.second, this.first));
            Chain(start, this.Involve(this.AddLink("L12", this.first, this.second)), this.Involve(this.second), back);
            Chain(back, start);

            var results = RuleRunner.Run("DWF_DC_03", this.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.path }));
                Assert.That(results[0].Message, Is.EqualTo("Physical Path 'Route' has no involvement to start from: every involvement comes after another one."));
            });
        }

        [Test]
        [Breaks("DWF_DC_03")]
        public void Verify_that_a_physical_path_that_reaches_an_involvement_twice_breaks_DWF_DC_03()
        {
            var start = this.Involve(this.first);
            var end = this.Involve(this.second);
            Chain(start, this.Involve(this.AddLink("L12", this.first, this.second)), end);
            Chain(start, this.Involve(this.AddLink("M12", this.first, this.second)), end);

            var results = RuleRunner.Run("DWF_DC_03", this.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.path }));
                Assert.That(results[0].Message, Is.EqualTo("Physical Path 'Route' contains a cycle."));
            });
        }

        [Test]
        [Meets("DWF_DC_03")]
        public void Verify_that_a_physical_path_that_is_a_chain_of_parts_and_links_meets_DWF_DC_03()
        {
            Chain(
                this.Involve(this.first),
                this.Involve(this.AddLink("L12", this.first, this.second)),
                this.Involve(this.second),
                this.Involve(this.AddLink("L23", this.second, this.third)),
                this.Involve(this.third));

            Assert.That(RuleRunner.Run("DWF_DC_03", this.Project), Is.Empty);
        }

        [Test]
        [Meets("DWF_DC_03")]
        public void Verify_that_a_physical_path_that_continues_with_another_physical_path_meets_DWF_DC_03()
        {
            var nested = new PhysicalPath { Id = "nested", Name = "Detour" };
            ((PhysicalComponent)this.second.AbstractType).OwnedPhysicalPath.Add(nested);

            var nestedStart = new PhysicalPathInvolvement { Id = "nested-1", Involved = this.second };
            var nestedLink = new PhysicalPathInvolvement { Id = "nested-2", Involved = this.AddLink("L23", this.second, this.third) };
            var nestedEnd = new PhysicalPathInvolvement { Id = "nested-3", Involved = this.third };
            nested.OwnedPhysicalPathInvolvements.Add(nestedStart);
            nested.OwnedPhysicalPathInvolvements.Add(nestedLink);
            nested.OwnedPhysicalPathInvolvements.Add(nestedEnd);
            Chain(nestedStart, nestedLink, nestedEnd);

            var reference = new PhysicalPathReference { Id = "reference", Involved = nested };
            this.path.OwnedPhysicalPathInvolvements.Add(reference);

            Chain(this.Involve(this.first), this.Involve(this.AddLink("L12", this.first, this.second)), reference);

            Assert.That(RuleRunner.Run("DWF_DC_03", this.Project), Is.Empty);
        }

        /// <summary>
        /// Adds a node to the physical architecture, with a part and a physical port.
        /// </summary>
        /// <param name="name">the name, which is the identifier as well</param>
        /// <returns>the part that stands for the node</returns>
        private Part AddNode(string name)
        {
            return this.AddPhysicalPart(this.AddPhysicalComponent(name, PhysicalComponentNature.NODE));
        }

        /// <summary>
        /// Adds a physical link between the components of two parts, with a new physical port on each.
        /// </summary>
        /// <param name="name">the name, which is the identifier as well</param>
        /// <param name="source">the part at the source</param>
        /// <param name="target">the part at the target</param>
        /// <returns>the physical link</returns>
        private PhysicalLink AddLink(string name, Part source, Part target)
        {
            var link = new PhysicalLink { Id = name, Name = name };

            foreach (var part in new[] { source, target })
            {
                var port = new PhysicalPort { Id = $"port-{name}-{part.Name}", Name = $"{name} at {part.Name}" };
                ((PhysicalComponent)part.AbstractType).OwnedFeatures.Add(port);
                link.LinkEnds.Add(port);
            }

            this.PhysicalComponents.OwnedPhysicalLinks.Add(link);

            return link;
        }

        /// <summary>
        /// Adds an involvement to the physical path.
        /// </summary>
        /// <param name="involved">the part or the physical link that is involved, or <c>null</c></param>
        /// <returns>the involvement</returns>
        private PhysicalPathInvolvement Involve(IInvolvedElement? involved)
        {
            var involvement = new PhysicalPathInvolvement { Id = $"involvement-{this.path.OwnedPhysicalPathInvolvements.Count}", Involved = involved! };
            this.path.OwnedPhysicalPathInvolvements.Add(involvement);

            return involvement;
        }

        /// <summary>
        /// Puts involvements one after the other.
        /// </summary>
        /// <param name="involvements">the involvements, in their order</param>
        private static void Chain(params IPhysicalPathInvolvement[] involvements)
        {
            for (var position = 1; position < involvements.Length; position++)
            {
                involvements[position - 1].NextInvolvements.Add(involvements[position]);
            }
        }
    }
}
