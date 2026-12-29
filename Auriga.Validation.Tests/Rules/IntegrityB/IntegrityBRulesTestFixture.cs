// ------------------------------------------------------------------------------------------------
// <copyright file="IntegrityBRulesTestFixture.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Tests.Rules.IntegrityB
{
    using System.Linq;

    using Auriga.Core;
    using Auriga.Model.Capellacore;
    using Auriga.Model.Cs;
    using Auriga.Model.Ctx;
    using Auriga.Model.Fa;
    using Auriga.Model.Information;
    using Auriga.Model.La;
    using Auriga.Model.Modellingcore;

    using NUnit.Framework;

    /// <summary>
    /// Tests the checks of the category <c>integrity</c> on traces, involvements, the steps of chains and
    /// paths, and on what follows from the approach of the project. Each rule has a test with a model that
    /// breaks it, and one with a model the rule applies to and that meets it.
    /// </summary>
    [TestFixture]
    public class IntegrityBRulesTestFixture
    {
        private static readonly string[] MessagesOfEnds =
        {
            "The end of a component exchange at Component Port 'port' names no part.",
            "An end of a physical link names no part and no port.",
        };

        private IntegrityBModel model = null!;

        [SetUp]
        public void SetUp()
        {
            this.model = new IntegrityBModel();
        }

        [Test]
        [Breaks("I_26")]
        public void Verify_that_two_traces_of_one_class_between_the_same_elements_break_I_26()
        {
            var first = this.AddRealization("r1", this.model.System);
            var second = this.AddRealization("r2", this.model.System);
            var third = this.AddRealization("r3", this.model.System);

            var results = RuleRunner.Run("I_26", this.model.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { first }));
                Assert.That(results[0].Message, Is.EqualTo("3 traces of the class ComponentRealization go from Logical Component 'Logical System' to System Component 'System'."));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new IAurigaElement[] { second, third }));
                Assert.That(RuleRunner.Run("I_26", third).Select(result => result.Element), Is.EqualTo(new[] { third }), "only the third trace is validated, so it carries the result");
            });
        }

        [Test]
        [Meets("I_26")]
        public void Verify_that_traces_to_other_elements_or_of_another_class_or_without_a_target_meet_I_26()
        {
            this.AddRealization("r1", this.model.System);
            this.AddRealization("r2", this.model.Entity);
            this.AddRealization("r3", null);
            this.AddRealization("r4", null);
            this.model.LogicalSystem.OwnedTraces.Add(new Auriga.Model.Capellacommon.GenericTrace { Id = "t", SourceElement = this.model.LogicalSystem, TargetElement = this.model.System });

            Assert.That(RuleRunner.Run("I_26", this.model.Project), Is.Empty);
        }

        [Test]
        [Breaks("I_27")]
        public void Verify_that_a_chain_link_without_a_step_after_it_breaks_I_27()
        {
            var chain = this.AddChain(out var first, out _, out var link);
            link.Target = null!;

            var loose = new FunctionalChainInvolvementLink { Id = "loose" };
            chain.OwnedFunctionalChainInvolvements.Add(loose);

            var results = RuleRunner.Run("I_27", this.model.Project);

            Assert.Multiple(() =>
            {
                Assert.That(first.Id, Is.EqualTo("first"));
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { link, loose }));
                Assert.That(results[0].Message, Is.EqualTo("The functional chain involvement link in Functional Chain 'chain' has no step after it."));
                Assert.That(results[1].Message, Is.EqualTo("The functional chain involvement link in Functional Chain 'chain' has no step before it and no step after it."));
            });
        }

        [Test]
        [Meets("I_27")]
        public void Verify_that_a_chain_link_between_two_steps_meets_I_27()
        {
            var chain = this.AddChain(out var first, out _, out _);

            var unloaded = new FunctionalChainInvolvementLink { Id = "unloaded", Source = first };
            IntegrityBModel.PointToUnloadedFile(unloaded, nameof(IFunctionalChainInvolvementLink.Target), "fa", "FunctionalChainInvolvementFunction");
            chain.OwnedFunctionalChainInvolvements.Add(unloaded);

            Assert.That(RuleRunner.Run("I_27", this.model.Project), Is.Empty);
        }

        [Test]
        [Breaks("I_29")]
        public void Verify_that_a_link_step_without_a_neighbour_breaks_I_29()
        {
            var path = this.AddPath("path", out var start, out var middle, out var end);
            start.NextInvolvements.Clear();

            var last = new PhysicalPathInvolvement { Id = "last", Involved = middle.Involved };
            path.OwnedPhysicalPathInvolvements.Add(last);
            end.NextInvolvements.Add(last);

            var results = RuleRunner.Run("I_29", this.model.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { middle, last }));
                Assert.That(results[0].Message, Is.EqualTo("The physical path involvement of Physical Link 'cable' in Physical Path 'path' involves a physical link and has no step before it."));
                Assert.That(results[1].Message, Is.EqualTo("The physical path involvement of Physical Link 'cable' in Physical Path 'path' involves a physical link and has no step after it."));
            });
        }

        [Test]
        [Breaks("I_29")]
        public void Verify_that_a_next_step_that_does_not_exist_in_the_same_file_breaks_I_29()
        {
            this.AddPath("path", out _, out var middle, out _);

            // Capella leaves a value out of the list when its identifier names no element of the same file
            middle.NextInvolvements.Clear();
            middle.MultiValueReferencePropertyIdentifiers[nameof(IPhysicalPathInvolvement.NextInvolvements)] = new System.Collections.Generic.List<string> { "gone" };

            var results = RuleRunner.Run("I_29", this.model.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { middle }));
                Assert.That(results[0].Message, Does.EndWith("involves a physical link and has no step after it."));
            });
        }

        [Test]
        [Meets("I_29")]
        public void Verify_that_a_link_step_between_two_steps_meets_I_29()
        {
            this.AddPath("path", out _, out var middle, out _);

            // a next step in a file that is not loaded is a next step
            middle.NextInvolvements.Clear();
            middle.MultiValueReferencePropertyIdentifiers[nameof(IPhysicalPathInvolvement.NextInvolvements)] = new System.Collections.Generic.List<string> { "other.capellafragment#missing" };

            Assert.That(RuleRunner.Run("I_29", this.model.Project), Is.Empty);
        }

        [Test]
        [Breaks("I_30")]
        public void Verify_that_a_next_step_in_another_path_breaks_I_30()
        {
            this.AddPath("path", out var start, out var middle, out _);
            this.AddPath("other", out var otherStart, out _, out _);
            start.NextInvolvements.Add(otherStart);
            middle.MultiValueReferencePropertyIdentifiers[nameof(IPhysicalPathInvolvement.NextInvolvements)] = new System.Collections.Generic.List<string> { "other.capellafragment#missing" };

            var results = RuleRunner.Run("I_30", this.model.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { start, middle }));
                Assert.That(results[0].Message, Is.EqualTo("The physical path involvement of Physical Component 'Physical System' in Physical Path 'path' is followed by a step that is not in Physical Path 'path'."));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new[] { otherStart }));
            });
        }

        [Test]
        [Meets("I_30")]
        public void Verify_that_a_next_step_that_does_not_exist_in_the_same_file_meets_I_30()
        {
            this.AddPath("path", out _, out var middle, out _);

            // Capella leaves a value out of the list when its identifier names no element of the same file
            middle.MultiValueReferencePropertyIdentifiers[nameof(IPhysicalPathInvolvement.NextInvolvements)] = new System.Collections.Generic.List<string> { "gone" };

            Assert.That(RuleRunner.Run("I_30", this.model.Project), Is.Empty);
        }

        [Test]
        [Meets("I_30")]
        public void Verify_that_next_steps_in_the_same_path_meet_I_30()
        {
            var path = this.AddPath("path", out var start, out _, out _);
            this.AddPath("other", out var otherStart, out _, out _);

            // a reference to another path is not looked at
            var reference = new PhysicalPathReference { Id = "reference" };
            reference.NextInvolvements.Add(otherStart);
            path.OwnedPhysicalPathInvolvements.Add(reference);
            start.NextInvolvements.Add(reference);

            Assert.That(RuleRunner.Run("I_30", this.model.Project), Is.Empty);
        }

        [Test]
        [Breaks("I_31")]
        public void Verify_that_an_end_without_a_part_breaks_I_31()
        {
            var port = new ComponentPort { Id = "port", Name = "port" };
            this.model.LogicalSystem.OwnedFeatures.Add(port);
            var exchangeEnd = new ComponentExchangeEnd { Id = "exchange-end", Port = port };
            var linkEnd = new PhysicalLinkEnd { Id = "link-end" };
            this.AddEnds(exchangeEnd, linkEnd);

            var results = RuleRunner.Run("I_31", this.model.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EquivalentTo(new IAurigaElement[] { exchangeEnd, linkEnd }));
                Assert.That(results.Select(result => result.Message), Is.EquivalentTo(MessagesOfEnds));
            });
        }

        [Test]
        [Meets("I_31")]
        public void Verify_that_an_end_with_a_part_meets_I_31()
        {
            var part = IntegrityBModel.AddPart(this.model.LogicalComponents, this.model.LogicalSystem, "part", "Logical System");
            var exchangeEnd = new ComponentExchangeEnd { Id = "exchange-end", Part = part };
            var linkEnd = new PhysicalLinkEnd { Id = "link-end" };
            IntegrityBModel.PointToUnloadedFile(linkEnd, nameof(IPhysicalLinkEnd.Part), "cs", "Part");
            this.AddEnds(exchangeEnd, linkEnd);

            Assert.That(RuleRunner.Run("I_31", this.model.Project), Is.Empty);
        }

        [Test]
        [Breaks("I_32")]
        public void Verify_that_an_end_in_a_project_with_single_parts_breaks_I_32()
        {
            this.model.SetApproach("SingletonComponents");
            var exchangeEnd = new ComponentExchangeEnd { Id = "exchange-end" };
            var linkEnd = new PhysicalLinkEnd { Id = "link-end" };
            this.AddEnds(exchangeEnd, linkEnd);

            var results = RuleRunner.Run("I_32", this.model.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EquivalentTo(new IAurigaElement[] { exchangeEnd, linkEnd }));
                Assert.That(results.Select(result => result.Message), Has.Some.EqualTo("The end of a physical link is for a project with reusable components, and in this project a component has one part only."));
            });
        }

        [Test]
        [Meets("I_32")]
        public void Verify_that_an_end_in_a_project_with_reusable_components_meets_I_32()
        {
            this.model.SetApproach("ReusableComponents");
            this.AddEnds(new ComponentExchangeEnd { Id = "exchange-end" }, new PhysicalLinkEnd { Id = "link-end" });

            Assert.That(RuleRunner.Run("I_32", this.model.Project), Is.Empty);
        }

        [Test]
        [Breaks("I_33")]
        public void Verify_that_a_component_with_two_parts_in_a_project_with_single_parts_breaks_I_33()
        {
            this.model.SetApproach("SingletonComponents");
            var first = IntegrityBModel.AddPart(this.model.LogicalComponents, this.model.LogicalSystem, "p1", "Logical System");
            var second = IntegrityBModel.AddPart(this.model.LogicalComponents, this.model.LogicalSystem, "p2", "Logical System");

            var results = RuleRunner.Run("I_33", this.model.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.model.LogicalSystem }));
                Assert.That(results[0].Message, Is.EqualTo("Logical Component 'Logical System' has 2 parts, and in this project a component has one part only."));
                Assert.That(results[0].RelatedElements, Is.EquivalentTo(new[] { first, second }));
            });
        }

        [Test]
        [Meets("I_33")]
        public void Verify_that_a_component_with_one_part_meets_I_33()
        {
            this.model.SetApproach("SingletonComponents");
            IntegrityBModel.AddPart(this.model.LogicalComponents, this.model.LogicalSystem, "p1", "Logical System");

            Assert.That(RuleRunner.Run("I_33", this.model.Project), Is.Empty);
        }

        [Test]
        [Meets("I_33")]
        public void Verify_that_a_component_with_two_parts_in_a_project_with_reusable_components_meets_I_33()
        {
            IntegrityBModel.AddPart(this.model.LogicalComponents, this.model.LogicalSystem, "p1", "Logical System");
            IntegrityBModel.AddPart(this.model.LogicalComponents, this.model.LogicalSystem, "p2", "Logical System");

            Assert.That(RuleRunner.Run("I_33", this.model.Project), Is.Empty);
        }

        [Test]
        [Breaks("I_40")]
        public void Verify_that_two_involvements_of_the_same_element_break_I_40()
        {
            var capability = this.AddCapability();
            var first = new CapabilityInvolvement { Id = "i1", Involved = this.model.System };
            var second = new CapabilityInvolvement { Id = "i2", Involved = this.model.System };
            capability.OwnedCapabilityInvolvements.Add(first);
            capability.OwnedCapabilityInvolvements.Add(second);

            var results = RuleRunner.Run("I_40", this.model.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { first }));
                Assert.That(results[0].Message, Is.EqualTo("Capability 'Fly' involves System Component 'System' through 2 involvements."));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new[] { second }));

                var alone = RuleRunner.Run("I_40", second);

                Assert.That(alone.Select(result => result.Element), Is.EqualTo(new[] { second }), "only the second involvement is validated, so it carries the result");
                Assert.That(alone[0].RelatedElements, Is.EqualTo(new[] { first }));
            });
        }

        [Test]
        [Meets("I_40")]
        public void Verify_that_involvements_of_other_elements_and_repeated_steps_of_a_path_meet_I_40()
        {
            var capability = this.AddCapability();
            var other = new SystemComponent { Id = "other", Name = "Other" };
            this.model.SystemComponents.OwnedSystemComponents.Add(other);
            capability.OwnedCapabilityInvolvements.Add(new CapabilityInvolvement { Id = "i1", Involved = this.model.System });
            capability.OwnedCapabilityInvolvements.Add(new CapabilityInvolvement { Id = "i2", Involved = other });
            capability.OwnedCapabilityInvolvements.Add(new CapabilityInvolvement { Id = "i3" });
            capability.OwnedCapabilityInvolvements.Add(new CapabilityInvolvement { Id = "i4" });

            var path = this.AddPath("path", out var start, out _, out _);
            path.OwnedPhysicalPathInvolvements.Add(new PhysicalPathInvolvement { Id = "again", Involved = start.Involved });

            Assert.That(RuleRunner.Run("I_40", this.model.Project), Is.Empty);
        }

        [Test]
        [Breaks("I_45")]
        public void Verify_that_a_part_with_another_name_in_a_project_with_single_parts_breaks_I_45()
        {
            this.model.SetApproach("SingletonComponents");
            var part = IntegrityBModel.AddPart(this.model.LogicalComponents, this.model.LogicalSystem, "p1", "Controller");

            var results = RuleRunner.Run("I_45", this.model.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { part }));
                Assert.That(results[0].Message, Is.EqualTo("Part 'Controller' does not have the name of its type, Logical Component 'Logical System'."));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new[] { this.model.LogicalSystem }));
            });
        }

        [Test]
        [Breaks("I_45")]
        public void Verify_that_the_only_instance_of_an_exchange_item_with_another_name_breaks_I_45()
        {
            var instance = this.AddExchangeItemInstance("i1", "speed now");

            Assert.That(RuleRunner.Run("I_45", this.model.Project).Select(result => result.Element), Is.EqualTo(new[] { instance }));
        }

        [Test]
        [Meets("I_45")]
        public void Verify_that_names_of_types_and_parts_of_reusable_components_meet_I_45()
        {
            IntegrityBModel.AddPart(this.model.LogicalComponents, this.model.LogicalSystem, "p1", "Controller");
            this.AddExchangeItemInstance("i1", "Speed");

            var unnamed = new LogicalComponent { Id = "unnamed" };
            this.model.LogicalComponents.OwnedLogicalComponents.Add(unnamed);
            IntegrityBModel.AddPart(this.model.LogicalComponents, unnamed, "p2", "Sensor");

            Assert.That(RuleRunner.Run("I_45", this.model.Project), Is.Empty);
        }

        [Test]
        [Meets("I_45")]
        public void Verify_that_two_instances_of_an_exchange_item_with_other_names_meet_I_45()
        {
            var first = this.AddExchangeItemInstance("i1", "speed now");
            var second = new ExchangeItemInstance { Id = "i2", Name = "speed then", AbstractType = first.AbstractType };
            this.model.LogicalSystem.OwnedFeatures.Add(second);

            Assert.That(RuleRunner.Run("I_45", this.model.Project), Is.Empty);
        }

        /// <summary>
        /// Adds a component realization from the system of the logical architecture.
        /// </summary>
        /// <param name="id">the identifier</param>
        /// <param name="target">the realized element, or <c>null</c></param>
        /// <returns>the realization</returns>
        private ComponentRealization AddRealization(string id, ITraceableElement? target)
        {
            var realization = new ComponentRealization { Id = id, SourceElement = this.model.LogicalSystem, TargetElement = target! };
            this.model.LogicalSystem.OwnedComponentRealizations.Add(realization);

            return realization;
        }

        /// <summary>
        /// Adds a functional chain of two functions and the link between them to the root function of the
        /// logical architecture.
        /// </summary>
        /// <param name="first">the first step</param>
        /// <param name="second">the second step</param>
        /// <param name="link">the link between the steps</param>
        /// <returns>the chain</returns>
        private FunctionalChain AddChain(out FunctionalChainInvolvementFunction first, out FunctionalChainInvolvementFunction second, out FunctionalChainInvolvementLink link)
        {
            var chain = new FunctionalChain { Id = "chain", Name = "chain" };
            first = new FunctionalChainInvolvementFunction { Id = "first", Involved = this.model.LogicalFunction };
            second = new FunctionalChainInvolvementFunction { Id = "second", Involved = this.model.LogicalFunction };
            link = new FunctionalChainInvolvementLink { Id = "link", Source = first, Target = second };
            chain.OwnedFunctionalChainInvolvements.Add(first);
            chain.OwnedFunctionalChainInvolvements.Add(second);
            chain.OwnedFunctionalChainInvolvements.Add(link);
            this.model.LogicalFunction.OwnedFunctionalChains.Add(chain);

            return chain;
        }

        /// <summary>
        /// Adds a physical path to the system of the physical architecture: a component, a physical link and
        /// a component, each the next step of the one before.
        /// </summary>
        /// <param name="id">the identifier, which is the name as well</param>
        /// <param name="start">the first step, a component</param>
        /// <param name="middle">the second step, a physical link</param>
        /// <param name="end">the third step, a component</param>
        /// <returns>the path</returns>
        private PhysicalPath AddPath(string id, out PhysicalPathInvolvement start, out PhysicalPathInvolvement middle, out PhysicalPathInvolvement end)
        {
            var cable = new PhysicalLink { Id = id + "-cable", Name = "cable" };
            this.model.PhysicalSystem.OwnedPhysicalLinks.Add(cable);

            var path = new PhysicalPath { Id = id, Name = id };
            start = new PhysicalPathInvolvement { Id = id + "-start", Involved = this.model.PhysicalSystem };
            middle = new PhysicalPathInvolvement { Id = id + "-middle", Involved = cable };
            end = new PhysicalPathInvolvement { Id = id + "-end", Involved = this.model.PhysicalSystem };
            start.NextInvolvements.Add(middle);
            middle.NextInvolvements.Add(end);
            path.OwnedPhysicalPathInvolvements.Add(start);
            path.OwnedPhysicalPathInvolvements.Add(middle);
            path.OwnedPhysicalPathInvolvements.Add(end);
            this.model.PhysicalSystem.OwnedPhysicalPath.Add(path);

            return path;
        }

        /// <summary>
        /// Adds a component exchange with an end and a physical link with an end.
        /// </summary>
        /// <param name="exchangeEnd">the end of the component exchange</param>
        /// <param name="linkEnd">the end of the physical link</param>
        private void AddEnds(ComponentExchangeEnd exchangeEnd, PhysicalLinkEnd linkEnd)
        {
            var exchange = new ComponentExchange { Id = "exchange", Name = "exchange" };
            exchange.OwnedComponentExchangeEnds.Add(exchangeEnd);
            this.model.LogicalComponents.OwnedComponentExchanges.Add(exchange);

            var link = new PhysicalLink { Id = "link", Name = "link" };
            link.OwnedPhysicalLinkEnds.Add(linkEnd);
            this.model.PhysicalSystem.OwnedPhysicalLinks.Add(link);
        }

        /// <summary>
        /// Adds a capability to the system analysis.
        /// </summary>
        /// <returns>the capability</returns>
        private Capability AddCapability()
        {
            var capability = new Capability { Id = "capability", Name = "Fly" };
            var capabilities = new CapabilityPkg { Id = "capabilities", Name = "Capabilities" };
            capabilities.OwnedCapabilities.Add(capability);
            this.model.SystemAnalysis.OwnedAbstractCapabilityPkg = capabilities;

            return capability;
        }

        /// <summary>
        /// Adds an exchange item named <c>Speed</c> and an instance of it.
        /// </summary>
        /// <param name="id">the identifier of the instance</param>
        /// <param name="name">the name of the instance</param>
        /// <returns>the instance</returns>
        private ExchangeItemInstance AddExchangeItemInstance(string id, string name)
        {
            var item = new ExchangeItem { Id = "item", Name = "Speed" };
            this.model.Data.OwnedExchangeItems.Add(item);
            var instance = new ExchangeItemInstance { Id = id, Name = name, AbstractType = item };
            this.model.LogicalSystem.OwnedFeatures.Add(instance);

            return instance;
        }
    }
}
