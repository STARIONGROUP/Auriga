// ------------------------------------------------------------------------------------------------
// <copyright file="DataflowsRulesTestFixture.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Tests.Rules.Dataflows
{
    using System.Linq;

    using Auriga.Core;
    using Auriga.Model.Capellacommon;
    using Auriga.Model.Capellacore;
    using Auriga.Model.Ctx;
    using Auriga.Model.Fa;
    using Auriga.Model.Information;
    using Auriga.Model.Information.Datavalue;
    using Auriga.Model.Oa;

    using NUnit.Framework;

    /// <summary>
    /// Tests the checks of the category <c>design/well-formedness/dataflows</c>. Each rule has a test with a
    /// model that breaks it, and one with a model the rule applies to and that meets it.
    /// </summary>
    [TestFixture]
    public class DataflowsRulesTestFixture
    {
        private static readonly string[] ControlNodeMessages =
        {
            "The control node has no sequence link.",
            "The control node has no incoming sequence link.",
            "The control node has no outgoing sequence link.",
            "The control node has one incoming and one outgoing sequence link; it needs at least two of one of them.",
        };

        private static readonly string[] RulesOnTwoFunctions = { "DWF_DF_15", "DWF_DF_16" };

        private static readonly string[] RulesThatNameTheEnds = { "DWF_DF_15", "DWF_DF_16", "DWF_DF_18", "DWF_DF_19", "DWF_DF_20" };

        private SystemAnalysis analysis = null!;

        private SystemFunctionPkg functions = null!;

        private SystemFunction root = null!;

        private SystemFunction a = null!;

        private SystemFunction b = null!;

        private SystemFunction c = null!;

        private FunctionalExchange fromAToB = null!;

        private FunctionalExchange fromBToC = null!;

        private FunctionalChain chain = null!;

        private int counter;

        [SetUp]
        public void SetUp()
        {
            this.counter = 0;
            this.root = new SystemFunction { Id = "root", Name = "Root" };
            this.functions = new SystemFunctionPkg { Id = "functions" };
            this.functions.OwnedSystemFunctions.Add(this.root);
            this.analysis = new SystemAnalysis { Id = "analysis", OwnedFunctionPkg = this.functions };

            this.a = this.AddFunction("A");
            this.b = this.AddFunction("B");
            this.c = this.AddFunction("C");
            this.fromAToB = this.Connect(this.a, this.b, "A to B");
            this.fromBToC = this.Connect(this.b, this.c, "B to C");

            this.chain = this.AddChain("Chain");
        }

        [Test]
        [Breaks("DWF_DF_01")]
        public void Verify_that_a_split_function_with_two_input_ports_breaks_DWF_DF_01()
        {
            var split = this.AddFunction("Split", FunctionKind.SPLIT);
            this.Connect(this.a, split, "first");

            // Two exchanges would be reported as such; the second port has none.
            split.Inputs.Add(new FunctionInputPort { Id = "second in" });

            var results = RuleRunner.Run("DWF_DF_01", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { split }));
                Assert.That(results[0].Message, Is.EqualTo("System Function 'Split' is a split function and has more than one input port."));
                Assert.That(results[0].Severity, Is.EqualTo(Severity.Error));
            });
        }

        [Test]
        [Breaks("DWF_DF_01")]
        public void Verify_that_a_duplicate_activity_with_two_incoming_exchanges_breaks_DWF_DF_01()
        {
            var activities = AddActivities(FunctionKind.DUPLICATE, out var routing, out var first, out var second);
            first.OwnedFunctionalExchanges.Add(new FunctionalExchange { Id = "one", Source = first, Target = routing });
            first.OwnedFunctionalExchanges.Add(new FunctionalExchange { Id = "two", Source = second, Target = routing });

            var results = RuleRunner.Run("DWF_DF_01", activities);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { routing }));
                Assert.That(results[0].Message, Is.EqualTo("Operational Activity 'Routing' is a duplicate function and has more than one incoming exchange."));
            });
        }

        [Test]
        [Meets("DWF_DF_01")]
        public void Verify_that_a_select_function_with_one_input_and_a_function_with_two_meet_DWF_DF_01()
        {
            var select = this.AddFunction("Select", FunctionKind.SELECT);
            this.Connect(this.a, select, "first");
            this.Connect(this.c, this.b, "second");

            Assert.That(RuleRunner.Run("DWF_DF_01", this.analysis), Is.Empty);
        }

        [Test]
        [Breaks("DWF_DF_02")]
        public void Verify_that_a_gather_function_with_two_output_ports_breaks_DWF_DF_02()
        {
            var gather = this.AddFunction("Gather", FunctionKind.GATHER);
            this.Connect(gather, this.a, "first");

            // Two exchanges would be reported as such; the second port has none.
            gather.Outputs.Add(new FunctionOutputPort { Id = "second out" });

            var results = RuleRunner.Run("DWF_DF_02", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { gather }));
                Assert.That(results[0].Message, Is.EqualTo("System Function 'Gather' is a gather function and has more than one output port."));
            });
        }

        [Test]
        [Breaks("DWF_DF_02")]
        public void Verify_that_a_route_activity_with_two_outgoing_exchanges_breaks_DWF_DF_02()
        {
            var activities = AddActivities(FunctionKind.ROUTE, out var routing, out var first, out var second);
            first.OwnedFunctionalExchanges.Add(new FunctionalExchange { Id = "one", Source = routing, Target = first });
            first.OwnedFunctionalExchanges.Add(new FunctionalExchange { Id = "two", Source = routing, Target = second });

            var results = RuleRunner.Run("DWF_DF_02", activities);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { routing }));
                Assert.That(results[0].Message, Does.EndWith("has more than one outgoing exchange."));
            });
        }

        [Test]
        [Meets("DWF_DF_02")]
        public void Verify_that_a_route_function_with_one_output_and_a_split_function_with_two_meet_DWF_DF_02()
        {
            var route = this.AddFunction("Route", FunctionKind.ROUTE);
            this.Connect(route, this.a, "first");

            var split = this.AddFunction("Split", FunctionKind.SPLIT);
            this.Connect(split, this.a, "second");
            this.Connect(split, this.b, "third");

            Assert.That(RuleRunner.Run("DWF_DF_02", this.analysis), Is.Empty);
        }

        [Test]
        [Breaks("DWF_DF_03")]
        public void Verify_that_a_chain_without_involvements_breaks_DWF_DF_03()
        {
            var results = RuleRunner.Run("DWF_DF_03", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.chain }));
                Assert.That(results[0].Message, Is.EqualTo("Functional Chain 'Chain' involves nothing."));
                Assert.That(results[0].Severity, Is.EqualTo(Severity.Warning));
            });
        }

        [Test]
        [Breaks("DWF_DF_03")]
        public void Verify_that_a_chain_with_invalid_involvements_breaks_DWF_DF_03()
        {
            var alone = this.Involve(this.chain, this.a);
            var empty = this.Involve(this.chain, null);
            var wrongTarget = this.Link(this.chain, this.Involve(this.chain, this.b), this.Involve(this.chain, this.a), this.fromBToC);
            var withoutEnds = this.Link(this.chain, null, null, this.fromAToB);

            var results = RuleRunner.Run("DWF_DF_03", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results, Has.Count.EqualTo(1));
                Assert.That(results[0].Element, Is.SameAs(this.chain));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new IAurigaElement[] { alone, empty, wrongTarget, withoutEnds }));
                Assert.That(results[0].Message, Does.StartWith("Functional Chain 'Chain' has 4 invalid involvement(s): the involvement of System Function 'A': no involvement link arrives at it or leaves it; an involvement: it involves nothing; "));
                Assert.That(results[0].Message, Does.Contain("its target does not involve the function its functional exchange arrives at"));
                Assert.That(results[0].Message, Does.EndWith("the involvement of Functional Exchange 'A to B': it has no source."));
            });
        }

        [Test]
        [Breaks("DWF_DF_03")]
        public void Verify_that_an_involved_function_whose_outgoing_link_leaves_another_function_breaks_DWF_DF_03()
        {
            this.Link(this.chain, this.Involve(this.chain, this.a), this.Involve(this.chain, this.c), this.fromBToC);

            var results = RuleRunner.Run("DWF_DF_03", this.analysis);

            Assert.That(results.Single().Message, Does.Contain("an involvement link that leaves it involves a functional exchange that does not leave its function"));
        }

        [Test]
        [Breaks("DWF_DF_03")]
        public void Verify_that_a_chain_in_two_parts_breaks_DWF_DF_03()
        {
            var d = this.AddFunction("D");
            var fromCToD = this.Connect(this.c, d, "C to D");

            this.Link(this.chain, this.Involve(this.chain, this.a), this.Involve(this.chain, this.b), this.fromAToB);
            this.Link(this.chain, this.Involve(this.chain, this.c), this.Involve(this.chain, d), fromCToD);

            var results = RuleRunner.Run("DWF_DF_03", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.chain }));
                Assert.That(results[0].Message, Does.StartWith("Functional Chain 'Chain' is not well formed"));
            });
        }

        [Test]
        [Breaks("DWF_DF_03")]
        public void Verify_that_a_chain_that_refers_to_an_invalid_chain_or_involves_no_exchange_breaks_DWF_DF_03()
        {
            var invalid = this.AddChain("Invalid");
            this.Involve(invalid, this.c);

            this.MakeValid(this.chain);
            this.chain.OwnedFunctionalChainInvolvements.Add(new FunctionalChainReference { Id = "reference", Involved = invalid });

            var onlyFunctions = this.AddChain("Only functions");
            this.Link(onlyFunctions, this.Involve(onlyFunctions, this.a), this.Involve(onlyFunctions, this.a), this.a);

            var results = RuleRunner.Run("DWF_DF_03", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.chain, invalid, onlyFunctions }));
                Assert.That(results[0].Message, Does.StartWith("Functional Chain 'Chain' is not well formed"));
                Assert.That(results[1].Message, Does.StartWith("Functional Chain 'Invalid' has 1 invalid involvement(s)"));
                Assert.That(results[2].Message, Does.StartWith("Functional Chain 'Only functions' is not well formed"));
            });
        }

        [Test]
        [Breaks("DWF_DF_03")]
        public void Verify_that_a_chain_with_a_cycle_breaks_DWF_DF_03()
        {
            var back = this.Connect(this.b, this.a, "B to A");
            var first = this.Involve(this.chain, this.a);
            var second = this.Involve(this.chain, this.b);
            this.Link(this.chain, first, second, this.fromAToB);
            this.Link(this.chain, second, first, back);

            var results = RuleRunner.Run("DWF_DF_03", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.chain }));
                Assert.That(results[0].Message, Is.EqualTo("Functional Chain 'Chain' contains a cycle."));
            });
        }

        [Test]
        [Breaks("DWF_DF_03")]
        public void Verify_that_a_chain_that_refers_to_itself_breaks_DWF_DF_03()
        {
            this.MakeValid(this.chain);
            this.chain.OwnedFunctionalChainInvolvements.Add(new FunctionalChainReference { Id = "reference", Involved = this.chain });

            var results = RuleRunner.Run("DWF_DF_03", this.analysis);

            Assert.That(results.Single().Message, Is.EqualTo("Functional Chain 'Chain' contains a cycle."));
        }

        [Test]
        [Meets("DWF_DF_03")]
        public void Verify_that_a_connected_chain_that_refers_to_a_chain_twice_meets_DWF_DF_03()
        {
            this.MakeValid(this.chain);

            var next = this.AddChain("Next");
            this.Link(next, this.Involve(next, this.b), this.Involve(next, this.c), this.fromBToC);

            this.chain.OwnedFunctionalChainInvolvements.Add(new FunctionalChainReference { Id = "first reference", Involved = next });
            this.chain.OwnedFunctionalChainInvolvements.Add(new FunctionalChainReference { Id = "second reference", Involved = next });

            Assert.That(RuleRunner.Run("DWF_DF_03", this.analysis), Is.Empty);
        }

        [Test]
        [Breaks("DWF_DF_04")]
        public void Verify_that_involvements_of_the_wrong_kind_of_element_break_DWF_DF_04()
        {
            var function = this.Involve(this.chain, null);
            function.Involved = this.fromAToB;

            var reference = new FunctionalChainReference { Id = "reference", Involved = this.a };
            this.chain.OwnedFunctionalChainInvolvements.Add(reference);

            var link = this.Link(this.chain, null, null, this.chain);
            var empty = this.Link(this.chain, null, null, null);

            var results = RuleRunner.Run("DWF_DF_04", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new IAurigaElement[] { function, reference, link, empty }));
                Assert.That(results[0].Message, Is.EqualTo("Functional Chain Involvement Function without a name involves Functional Exchange 'A to B'; it has to involve a function."));
                Assert.That(results[1].Message, Does.EndWith("involves System Function 'A'; it has to involve a functional chain."));
                Assert.That(results[2].Message, Does.EndWith("it has to involve a functional exchange or a function."));
                Assert.That(results[3].Message, Does.Contain("involves nothing"));
            });
        }

        [Test]
        [Meets("DWF_DF_04")]
        public void Verify_that_involvements_of_the_right_kind_of_element_meet_DWF_DF_04()
        {
            this.MakeValid(this.chain);
            this.Link(this.chain, null, null, this.a);
            this.chain.OwnedFunctionalChainInvolvements.Add(new FunctionalChainReference { Id = "reference", Involved = this.AddChain("Other") });

            Assert.That(RuleRunner.Run("DWF_DF_04", this.analysis), Is.Empty);
        }

        [Test]
        [Breaks("DWF_DF_05")]
        public void Verify_that_a_chain_in_a_state_none_of_its_functions_is_in_breaks_DWF_DF_05()
        {
            var flying = new State { Id = "flying", Name = "Flying" };
            var parked = new State { Id = "parked", Name = "Parked" };

            this.MakeValid(this.chain);
            this.chain.AvailableInStates.Add(flying);
            this.chain.AvailableInStates.Add(parked);
            this.b.AvailableInStates.Add(parked);

            var results = RuleRunner.Run("DWF_DF_05", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.chain }));
                Assert.That(results[0].Message, Is.EqualTo("Functional Chain 'Chain' is available in State 'Flying', in which none of the functions it involves is available."));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new IAurigaElement[] { flying }));
            });
        }

        [Test]
        [Meets("DWF_DF_05")]
        public void Verify_that_a_chain_in_the_states_of_its_functions_meets_DWF_DF_05()
        {
            var flying = new State { Id = "flying", Name = "Flying" };

            this.MakeValid(this.chain);
            this.chain.AvailableInStates.Add(flying);
            this.a.AvailableInStates.Add(flying);

            Assert.That(RuleRunner.Run("DWF_DF_05", this.analysis), Is.Empty);
        }

        [Test]
        [Breaks("DWF_DF_06")]
        public void Verify_that_an_exchange_outside_the_common_ancestor_of_its_ends_breaks_DWF_DF_06()
        {
            var inner = this.AddFunction("Inner", parent: this.a);
            var misplaced = this.Connect(inner, this.a, "Misplaced", owner: this.root);

            var other = new SystemFunction { Id = "other", Name = "Other" };
            this.functions.OwnedSystemFunctions.Add(other);
            var across = this.Connect(this.c, other, "Across", owner: other);

            var results = RuleRunner.Run("DWF_DF_06", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { misplaced, across }));
                Assert.That(results[0].Message, Is.EqualTo("Functional Exchange 'Misplaced' is not stored in System Function 'A', the nearest function that contains both its source and its target."));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new IAurigaElement[] { this.a }));
                Assert.That(results[1].RelatedElements, Is.EqualTo(new IAurigaElement[] { this.root }), "the root function, when no function contains both");
            });
        }

        [Test]
        [Meets("DWF_DF_06")]
        public void Verify_that_an_exchange_in_the_common_ancestor_of_its_ends_meets_DWF_DF_06()
        {
            this.root.OwnedFunctionalExchanges.Add(new FunctionalExchange { Id = "open", Name = "Without ends" });

            Assert.That(RuleRunner.Run("DWF_DF_06", this.analysis), Is.Empty);
        }

        [Test]
        [Breaks("DWF_DF_12")]
        public void Verify_that_a_route_function_with_a_sub_function_breaks_DWF_DF_12()
        {
            var route = this.AddFunction("Route", FunctionKind.ROUTE);
            this.AddFunction("Inner", parent: route);

            var nested = this.AddFunction("Gather", FunctionKind.GATHER);
            var package = new SystemFunctionPkg { Id = "package" };
            package.OwnedSystemFunctions.Add(new SystemFunction { Id = "packaged", Name = "Packaged" });
            nested.OwnedSystemFunctionPkgs.Add(package);

            var results = RuleRunner.Run("DWF_DF_12", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { route, nested }));
                Assert.That(results[0].Message, Is.EqualTo("System Function 'Route' is a route function and has sub-functions."));
            });
        }

        [Test]
        [Meets("DWF_DF_12")]
        public void Verify_that_a_route_function_without_sub_functions_meets_DWF_DF_12()
        {
            this.AddFunction("Route", FunctionKind.ROUTE);

            Assert.That(RuleRunner.Run("DWF_DF_12", this.analysis), Is.Empty, "the root function has sub-functions and is an ordinary function");
        }

        [Test]
        [Breaks("DWF_DF_14")]
        public void Verify_that_a_link_with_an_item_its_exchange_does_not_have_breaks_DWF_DF_14()
        {
            var shared = new ExchangeItem { Id = "shared", Name = "Shared" };
            var foreign = new ExchangeItem { Id = "foreign", Name = "Foreign" };
            this.fromAToB.ExchangedItems.Add(shared);

            var link = this.MakeValid(this.chain);
            link.ExchangedItems.Add(shared);
            link.ExchangedItems.Add(foreign);

            var results = RuleRunner.Run("DWF_DF_14", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { link }));
                Assert.That(results[0].Message, Does.EndWith("carries Exchange Item 'Foreign', which Functional Exchange 'A to B' does not carry."));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new IAurigaElement[] { foreign, this.fromAToB }));
            });
        }

        [Test]
        [Meets("DWF_DF_14")]
        public void Verify_that_a_link_with_items_of_its_exchange_meets_DWF_DF_14()
        {
            var shared = new ExchangeItem { Id = "shared", Name = "Shared" };
            this.fromAToB.ExchangedItems.Add(shared);
            this.MakeValid(this.chain).ExchangedItems.Add(shared);

            var ofFunction = this.Link(this.chain, null, null, this.a);
            ofFunction.ExchangedItems.Add(shared);

            Assert.That(RuleRunner.Run("DWF_DF_14", this.analysis), Is.Empty);
        }

        [Test]
        [Breaks("DWF_DF_15")]
        public void Verify_that_a_sequence_link_between_functions_without_an_involvement_link_breaks_DWF_DF_15()
        {
            var sequence = this.Sequence(this.Involve(this.chain, this.a), this.Involve(this.chain, this.b));
            var open = this.Sequence(null, null);

            var results = RuleRunner.Run("DWF_DF_15", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { sequence, open }));
                Assert.That(results[0].Message, Is.EqualTo("The sequence link from System Function 'A' to System Function 'B' has no involvement link between the functions before it and the functions after it."));
                Assert.That(results[1].Message, Does.StartWith("The sequence link from nothing to nothing"));
            });
        }

        [Test]
        [Meets("DWF_DF_15")]
        public void Verify_that_sequence_links_through_a_control_node_between_linked_functions_meet_DWF_DF_15()
        {
            var link = this.MakeValid(this.chain);
            var node = this.AddNode();
            this.Sequence(link.Source, node);
            this.Sequence(node, link.Target);
            this.Sequence(node, node);

            Assert.That(RuleRunner.Run("DWF_DF_15", this.analysis), Is.Empty);
        }

        [Test]
        [Breaks("DWF_DF_16")]
        public void Verify_that_a_sequence_link_without_a_condition_or_with_an_empty_one_breaks_DWF_DF_16()
        {
            var node = this.AddNode();
            var without = this.Sequence(node, this.Involve(this.chain, this.a));
            var empty = this.Sequence(node, node);
            WithCondition(empty, new Constraint { Id = "empty" });
            var emptyBody = this.Sequence(node, node);
            WithCondition(emptyBody, new Constraint { Id = "empty body", OwnedSpecification = Expression(string.Empty) });
            var literal = this.Sequence(node, node);
            WithCondition(literal, new Constraint { Id = "literal", OwnedSpecification = new LiteralBooleanValue { Id = "true", Value = true } });

            var results = RuleRunner.Run("DWF_DF_16", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { without, empty, emptyBody, literal }), "only a name or an expression gives a condition a text");
                Assert.That(results[0].Message, Is.EqualTo("The sequence link from a control node to System Function 'A' has no condition, or an empty one."));
            });
        }

        [Test]
        [Meets("DWF_DF_16")]
        public void Verify_that_a_sequence_link_with_a_named_condition_or_an_expression_meets_DWF_DF_16()
        {
            var node = this.AddNode();
            WithCondition(this.Sequence(node, node), new Constraint { Id = "named", Name = "when ready" });
            WithCondition(this.Sequence(node, node), new Constraint { Id = "expression", OwnedSpecification = Expression("x &gt; 1") });
            WithCondition(this.Sequence(node, node), new Constraint { Id = "value", OwnedSpecification = new BinaryExpression { Id = "binary" } });

            Assert.That(RuleRunner.Run("DWF_DF_16", this.analysis), Is.Empty);
        }

        [Test]
        [Breaks("DWF_DF_17")]
        public void Verify_that_a_sequence_link_between_two_control_nodes_breaks_DWF_DF_17()
        {
            var first = this.AddNode();
            var second = this.AddNode();
            var sequence = this.Sequence(first, second);

            var results = RuleRunner.Run("DWF_DF_17", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { sequence }));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new IAurigaElement[] { first, second }));
            });
        }

        [Test]
        [Meets("DWF_DF_17")]
        public void Verify_that_a_sequence_link_with_a_function_at_one_end_meets_DWF_DF_17()
        {
            var function = this.Involve(this.chain, this.a);
            var node = this.AddNode();
            this.Sequence(function, node);
            this.Sequence(node, function);
            this.Sequence(node, null);

            Assert.That(RuleRunner.Run("DWF_DF_17", this.analysis), Is.Empty);
        }

        [Test]
        [Breaks("DWF_DF_18")]
        public void Verify_that_a_sequence_link_that_is_not_associated_with_the_existing_involvement_link_breaks_DWF_DF_18()
        {
            var link = this.MakeValid(this.chain);
            var sequence = this.Sequence(link.Source, link.Target);

            var results = RuleRunner.Run("DWF_DF_18", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { sequence }));
                Assert.That(results[0].Message, Does.StartWith("The sequence link from System Function 'A' to System Function 'B' is not associated with an involvement link"));
            });
        }

        [Test]
        [Meets("DWF_DF_18")]
        public void Verify_that_a_sequence_link_that_is_associated_or_has_nothing_to_associate_meets_DWF_DF_18()
        {
            var link = this.MakeValid(this.chain);
            this.Sequence(link.Source, link.Target).Links.Add(link);
            this.Sequence(link.Target, link.Source);

            Assert.That(RuleRunner.Run("DWF_DF_18", this.analysis), Is.Empty);
        }

        [Test]
        [Breaks("DWF_DF_19")]
        public void Verify_that_a_sequence_link_associated_with_a_link_between_other_functions_breaks_DWF_DF_19()
        {
            var first = this.Involve(this.chain, this.a);
            var second = this.Involve(this.chain, this.b);
            var third = this.Involve(this.chain, this.c);
            var elsewhere = this.Link(this.chain, second, third, this.fromBToC);

            var sequence = this.Sequence(first, second);
            sequence.Links.Add(elsewhere);

            var results = RuleRunner.Run("DWF_DF_19", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { sequence }));
                Assert.That(results[0].Message, Is.EqualTo("The sequence link from System Function 'A' to System Function 'B' is associated with the involvement of Functional Exchange 'B to C', which does not go from a function before the sequence link to a function after it."));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new IAurigaElement[] { elsewhere }));
                Assert.That(results[0].Severity, Is.EqualTo(Severity.Error));
            });
        }

        [Test]
        [Meets("DWF_DF_19")]
        [Breaks("DWF_DF_20")]
        public void Verify_that_a_sequence_link_against_its_involvement_link_meets_DWF_DF_19_and_breaks_DWF_DF_20()
        {
            var link = this.MakeValid(this.chain);
            var node = this.AddNode();
            this.Sequence(link.Target, node);
            var sequence = this.Sequence(node, link.Source);
            sequence.Links.Add(link);

            var results = RuleRunner.Run("DWF_DF_20", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(RuleRunner.Run("DWF_DF_19", this.analysis), Is.Empty);
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { sequence }));
                Assert.That(results[0].Message, Is.EqualTo("The sequence link from a control node to System Function 'A' is associated with the involvement of Functional Exchange 'A to B', which goes in the opposite direction."));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new IAurigaElement[] { link }));
            });
        }

        [Test]
        [Meets("DWF_DF_19")]
        [Meets("DWF_DF_20")]
        public void Verify_that_a_sequence_link_along_its_involvement_link_meets_DWF_DF_19_and_DWF_DF_20()
        {
            var link = this.MakeValid(this.chain);
            var sequence = this.Sequence(link.Source, link.Target);
            sequence.Links.Add(link);
            sequence.Links.Add(this.Link(this.chain, link.Target, link.Source, this.a));

            Assert.Multiple(() =>
            {
                Assert.That(RuleRunner.Run("DWF_DF_19", this.analysis), Is.Empty);
                Assert.That(RuleRunner.Run("DWF_DF_20", this.analysis), Is.Empty);
            });
        }

        [Test]
        [Breaks("DWF_DF_21")]
        public void Verify_that_control_nodes_with_too_few_sequence_links_break_DWF_DF_21()
        {
            var function = this.Involve(this.chain, this.a);

            var alone = this.AddNode();
            var withoutIncoming = this.AddNode();
            this.Sequence(withoutIncoming, function);
            var withoutOutgoing = this.AddNode();
            this.Sequence(function, withoutOutgoing);
            var passThrough = this.AddNode();
            this.Sequence(function, passThrough);
            this.Sequence(passThrough, function);

            var results = RuleRunner.Run("DWF_DF_21", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { alone, withoutIncoming, withoutOutgoing, passThrough }));
                Assert.That(results.Select(result => result.Message), Is.EqualTo(ControlNodeMessages));
            });
        }

        [Test]
        [Meets("DWF_DF_21")]
        public void Verify_that_a_control_node_that_splits_or_joins_meets_DWF_DF_21()
        {
            var function = this.Involve(this.chain, this.a);

            var split = this.AddNode();
            this.Sequence(function, split);
            this.Sequence(split, function);
            this.Sequence(split, function);

            var join = this.AddNode();
            this.Sequence(function, join);
            this.Sequence(function, join);
            this.Sequence(join, function);

            Assert.That(RuleRunner.Run("DWF_DF_21", this.analysis), Is.Empty);
        }

        [Test]
        [Breaks("DWF_DF_01")]
        [Breaks("DWF_DF_02")]
        public void Verify_that_a_port_of_a_file_that_is_not_loaded_counts_as_a_port_for_DWF_DF_01_and_DWF_DF_02()
        {
            var split = this.AddFunction("Split", FunctionKind.SPLIT);
            this.Connect(split, this.a, "from split");
            this.Connect(this.b, split, "to split");
            AddUnloaded(split, nameof(IAbstractFunction.Inputs), nameof(FunctionInputPort));

            var gather = this.AddFunction("Gather", FunctionKind.GATHER);
            this.Connect(gather, this.c, "from gather");
            AddUnloaded(gather, nameof(IAbstractFunction.Outputs), nameof(FunctionOutputPort));

            Assert.Multiple(() =>
            {
                Assert.That(RuleRunner.Run("DWF_DF_01", this.analysis).Select(result => result.Element), Is.EqualTo(new[] { split }));
                Assert.That(RuleRunner.Run("DWF_DF_02", this.analysis).Select(result => result.Element), Is.EqualTo(new[] { gather }));
            });
        }

        [Test]
        [Breaks("DWF_DF_12")]
        public void Verify_that_a_route_function_with_a_sub_function_in_a_file_that_is_not_loaded_breaks_DWF_DF_12()
        {
            var route = this.AddFunction("Route", FunctionKind.ROUTE);
            AddUnloaded(route, nameof(IAbstractFunction.OwnedFunctions), nameof(SystemFunction));

            var gather = this.AddFunction("Gather", FunctionKind.GATHER);
            var outer = new SystemFunctionPkg { Id = "outer" };
            var inner = new SystemFunctionPkg { Id = "inner" };
            outer.OwnedSystemFunctionPkgs.Add(inner);
            gather.OwnedSystemFunctionPkgs.Add(outer);
            AddUnloaded(inner, nameof(ISystemFunctionPkg.OwnedSystemFunctions), nameof(SystemFunction));

            // a package of a file that is not loaded has no functions, as far as Capella can tell
            var select = this.AddFunction("Select", FunctionKind.SELECT);
            AddUnloaded(select, nameof(ISystemFunction.OwnedSystemFunctionPkgs), nameof(SystemFunctionPkg));

            var results = RuleRunner.Run("DWF_DF_12", this.analysis);

            Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { route, gather }));
        }

        [Test]
        [Meets("DWF_DF_03")]
        [Meets("DWF_DF_04")]
        public void Verify_that_a_reference_to_a_chain_of_a_file_that_is_not_loaded_meets_DWF_DF_03_and_DWF_DF_04()
        {
            this.MakeValid(this.chain);

            var reference = new FunctionalChainReference { Id = "reference" };
            PointToUnloaded(reference, nameof(IInvolvement.Involved), nameof(FunctionalChain));
            this.chain.OwnedFunctionalChainInvolvements.Add(reference);

            Assert.Multiple(() =>
            {
                Assert.That(RuleRunner.Run("DWF_DF_03", this.analysis), Is.Empty);
                Assert.That(RuleRunner.Run("DWF_DF_04", this.analysis), Is.Empty);
            });
        }

        [Test]
        [Breaks("DWF_DF_03")]
        public void Verify_that_a_function_of_a_file_that_is_not_loaded_is_no_function_an_exchange_arrives_at_for_DWF_DF_03()
        {
            var first = this.Involve(this.chain, this.a);
            var second = this.Involve(this.chain, null);
            PointToUnloaded(second, nameof(IInvolvement.Involved), nameof(SystemFunction));
            var link = this.Link(this.chain, first, second, this.fromAToB);

            var results = RuleRunner.Run("DWF_DF_03", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results, Has.Count.EqualTo(1));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new IAurigaElement[] { link }), "the involvement of the function that is not loaded is valid: no link leaves it");
                Assert.That(results[0].Message, Is.EqualTo("Functional Chain 'Chain' has 1 invalid involvement(s): the involvement of Functional Exchange 'A to B': its target does not involve the function its functional exchange arrives at."));
            });
        }

        [Test]
        [Breaks("DWF_DF_03")]
        public void Verify_that_involvements_of_elements_of_a_file_that_is_not_loaded_break_DWF_DF_03()
        {
            // the port the exchange arrives at is in a file that is not loaded, with its function
            this.fromAToB.Target = null!;
            PointToUnloaded(this.fromAToB, nameof(IFunctionalExchange.Target), nameof(FunctionInputPort));

            var first = this.Involve(this.chain, this.a);
            var second = this.Involve(this.chain, null);
            PointToUnloaded(second, nameof(IInvolvement.Involved), nameof(SystemFunction));
            var third = this.Involve(this.chain, this.c);
            var arriving = this.Link(this.chain, first, second, this.fromAToB);
            var leaving = this.Link(this.chain, second, third, null);
            PointToUnloaded(leaving, nameof(IInvolvement.Involved), nameof(FunctionalExchange));

            var results = RuleRunner.Run("DWF_DF_03", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results, Has.Count.EqualTo(1));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new IAurigaElement[] { second, arriving, leaving }));
                Assert.That(results[0].Message, Does.StartWith("Functional Chain 'Chain' has 3 invalid involvement(s): the involvement of an element of a file that is not loaded: an involvement link that leaves it involves a functional exchange that does not leave its function; "));
            });
        }

        [Test]
        [Meets("DWF_DF_03")]
        public void Verify_that_a_link_through_a_reference_of_a_file_that_is_not_loaded_closes_no_cycle_for_DWF_DF_03()
        {
            var back = this.Connect(this.b, this.a, "B to A");
            var forward = this.MakeValid(this.chain);
            var closing = this.Link(this.chain, forward.Target, forward.Source, back);

            Assert.That(RuleRunner.Run("DWF_DF_03", this.analysis).Single().Message, Is.EqualTo("Functional Chain 'Chain' contains a cycle."));

            AddUnloaded(closing, nameof(IFunctionalChainInvolvementLink.SourceReferenceHierarchy), nameof(FunctionalChainReference));

            Assert.That(RuleRunner.Run("DWF_DF_03", this.analysis), Is.Empty);
        }

        [Test]
        [Breaks("DWF_DF_04")]
        public void Verify_that_an_involved_element_of_the_wrong_class_in_a_file_that_is_not_loaded_breaks_DWF_DF_04()
        {
            var function = this.Involve(this.chain, null);
            PointToUnloaded(function, nameof(IInvolvement.Involved), nameof(FunctionalExchange));

            var right = this.Involve(this.chain, null);
            PointToUnloaded(right, nameof(IInvolvement.Involved), nameof(SystemFunction));

            var link = this.Link(this.chain, null, null, null);
            PointToUnloaded(link, nameof(IInvolvement.Involved), nameof(FunctionalExchange));

            var results = RuleRunner.Run("DWF_DF_04", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { function }));
                Assert.That(results[0].Message, Does.EndWith("involves an element of a file that is not loaded; it has to involve a function."));
            });
        }

        [Test]
        [Breaks("DWF_DF_05")]
        public void Verify_that_a_chain_in_a_state_of_a_file_that_is_not_loaded_breaks_DWF_DF_05()
        {
            this.MakeValid(this.chain);
            AddUnloaded(this.chain, nameof(IFunctionalChain.AvailableInStates), nameof(State));
            AddUnloaded(this.a, nameof(IAbstractFunction.AvailableInStates), nameof(State));

            var results = RuleRunner.Run("DWF_DF_05", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.chain }));
                Assert.That(results[0].Message, Is.EqualTo("Functional Chain 'Chain' is available in a state of a file that is not loaded, in which none of the functions it involves is available."));
                Assert.That(results[0].RelatedElements, Is.Empty);
            });
        }

        [Test]
        [Breaks("DWF_DF_14")]
        public void Verify_that_exchange_items_and_exchanges_of_a_file_that_is_not_loaded_break_DWF_DF_14()
        {
            var shared = new ExchangeItem { Id = "shared", Name = "Shared" };
            this.fromAToB.ExchangedItems.Add(shared);
            AddUnloaded(this.fromAToB, nameof(IFunctionalExchange.ExchangedItems), nameof(ExchangeItem));

            var withUnloadedItem = this.MakeValid(this.chain);
            withUnloadedItem.ExchangedItems.Add(shared);
            AddUnloaded(withUnloadedItem, nameof(IFunctionalChainInvolvementLink.ExchangedItems), nameof(ExchangeItem));

            var ofUnloadedExchange = this.Link(this.chain, null, null, null);
            PointToUnloaded(ofUnloadedExchange, nameof(IInvolvement.Involved), nameof(FunctionalExchange));
            ofUnloadedExchange.ExchangedItems.Add(shared);

            var withoutItems = this.Link(this.chain, null, null, null);
            PointToUnloaded(withoutItems, nameof(IInvolvement.Involved), nameof(FunctionalExchange));

            var results = RuleRunner.Run("DWF_DF_14", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { withUnloadedItem, ofUnloadedExchange }));
                Assert.That(results[0].Message, Does.EndWith("carries an exchange item of a file that is not loaded, which Functional Exchange 'A to B' does not carry."));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new IAurigaElement[] { this.fromAToB }));
                Assert.That(results[1].Message, Does.EndWith("carries Exchange Item 'Shared', which its functional exchange, of a file that is not loaded, does not carry."));
                Assert.That(results[1].RelatedElements, Is.EqualTo(new IAurigaElement[] { shared }));
            });
        }

        [Test]
        [Breaks("DWF_DF_15")]
        [Breaks("DWF_DF_16")]
        public void Verify_that_sequence_links_with_ends_Capella_can_name_break_DWF_DF_15_and_DWF_DF_16()
        {
            var fromNode = this.Sequence(null, this.Involve(this.chain, this.b));
            PointToUnloaded(fromNode, nameof(ISequenceLink.Source), nameof(ControlNode));

            var unloadedFunction = this.Involve(this.chain, null);
            PointToUnloaded(unloadedFunction, nameof(IInvolvement.Involved), nameof(SystemFunction));
            var toUnloadedFunction = this.Sequence(this.Involve(this.chain, this.a), unloadedFunction);

            foreach (var rule in RulesOnTwoFunctions)
            {
                var results = RuleRunner.Run(rule, this.analysis);

                Assert.Multiple(() =>
                {
                    Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { fromNode, toUnloadedFunction }), rule);
                    Assert.That(results[0].Message, Does.StartWith("The sequence link from a control node to System Function 'B' has no "), rule);
                    Assert.That(results[1].Message, Does.StartWith("The sequence link from System Function 'A' to a function of a file that is not loaded has no "), rule);
                });
            }
        }

        [Test]
        [Meets("DWF_DF_15")]
        [Meets("DWF_DF_16")]
        [Meets("DWF_DF_18")]
        [Meets("DWF_DF_19")]
        [Meets("DWF_DF_20")]
        public void Verify_that_sequence_links_with_ends_Capella_cannot_name_are_passed_over()
        {
            // Capella fails on the name of the function of an involvement that is not loaded
            var link = this.MakeValid(this.chain);
            var fromInvolvement = this.Sequence(null, link.Target);
            PointToUnloaded(fromInvolvement, nameof(ISequenceLink.Source), nameof(FunctionalChainInvolvementFunction));
            fromInvolvement.Links.Add(link);

            // and on the name of what is not a function
            var ofExchange = this.Involve(this.chain, null);
            PointToUnloaded(ofExchange, nameof(IInvolvement.Involved), nameof(FunctionalExchange));
            var toExchange = this.Sequence(link.Target, ofExchange);
            toExchange.Links.Add(this.Link(this.chain, link.Target, link.Source, this.fromBToC));

            Assert.Multiple(() =>
            {
                foreach (var rule in RulesThatNameTheEnds)
                {
                    Assert.That(RuleRunner.Run(rule, this.analysis), Is.Empty, rule);
                }
            });
        }

        [Test]
        [Breaks("DWF_DF_17")]
        public void Verify_that_a_sequence_link_to_a_control_node_of_a_file_that_is_not_loaded_breaks_DWF_DF_17()
        {
            var node = this.AddNode();
            var toUnloadedNode = this.Sequence(node, null);
            PointToUnloaded(toUnloadedNode, nameof(ISequenceLink.Target), nameof(ControlNode));

            var toUnloadedFunction = this.Sequence(node, null);
            PointToUnloaded(toUnloadedFunction, nameof(ISequenceLink.Target), nameof(FunctionalChainInvolvementFunction));

            var results = RuleRunner.Run("DWF_DF_17", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { toUnloadedNode }));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new IAurigaElement[] { node }));
            });
        }

        [Test]
        [Meets("DWF_DF_18")]
        public void Verify_that_a_sequence_link_associated_with_a_link_of_a_file_that_is_not_loaded_meets_DWF_DF_18()
        {
            var link = this.MakeValid(this.chain);
            var sequence = this.Sequence(link.Source, link.Target);

            Assert.That(RuleRunner.Run("DWF_DF_18", this.analysis).Select(result => result.Element), Is.EqualTo(new[] { sequence }));

            AddUnloaded(sequence, nameof(ISequenceLink.Links), nameof(FunctionalChainInvolvementLink));

            Assert.That(RuleRunner.Run("DWF_DF_18", this.analysis), Is.Empty);
        }

        [Test]
        [Breaks("DWF_DF_19")]
        [Breaks("DWF_DF_20")]
        public void Verify_that_links_of_an_exchange_of_a_file_that_is_not_loaded_break_DWF_DF_19_and_DWF_DF_20()
        {
            var first = this.Involve(this.chain, this.a);
            var second = this.Involve(this.chain, this.b);
            var third = this.Involve(this.chain, this.c);

            var elsewhere = this.Link(this.chain, second, third, null);
            PointToUnloaded(elsewhere, nameof(IInvolvement.Involved), nameof(FunctionalExchange));
            var against = this.Link(this.chain, second, first, null);
            PointToUnloaded(against, nameof(IInvolvement.Involved), nameof(FunctionalExchange));

            var sequence = this.Sequence(first, second);
            sequence.Links.Add(elsewhere);
            sequence.Links.Add(against);

            var inconsistent = RuleRunner.Run("DWF_DF_19", this.analysis);
            var opposite = RuleRunner.Run("DWF_DF_20", this.analysis);

            Assert.Multiple(() =>
            {
                Assert.That(inconsistent.Select(result => result.RelatedElements.Single()), Is.EqualTo(new IAurigaElement[] { elsewhere }));
                Assert.That(inconsistent[0].Message, Does.Contain("is associated with the involvement of a functional exchange of a file that is not loaded, which does not go"));
                Assert.That(opposite.Select(result => result.RelatedElements.Single()), Is.EqualTo(new IAurigaElement[] { against }));
                Assert.That(opposite[0].Message, Does.EndWith("is associated with the involvement of a functional exchange of a file that is not loaded, which goes in the opposite direction."));
            });
        }

        /// <summary>
        /// Makes a single reference lead to an element of a file that is not loaded: the property stays empty
        /// and the element keeps the identifier and the class the file gives.
        /// </summary>
        private static void PointToUnloaded(IAurigaElement owner, string propertyName, string typeName)
        {
            var identifier = $"other.capellafragment#{propertyName} {typeName}";

            owner.SingleValueReferencePropertyIdentifiers[propertyName] = identifier;
            owner.ReferenceTypes[identifier] = new ReferenceType("fa", "http://www.polarsys.org/capella/core/fa/7.0.0", typeName);
        }

        /// <summary>
        /// Adds an element of a file that is not loaded to a list: the list does not get it and the element
        /// keeps the identifier and the class the file gives.
        /// </summary>
        private static void AddUnloaded(IAurigaElement owner, string propertyName, string typeName)
        {
            var identifier = $"other.capellafragment#{propertyName} {typeName}";

            if (!owner.MultiValueReferencePropertyIdentifiers.TryGetValue(propertyName, out var identifiers))
            {
                identifiers = new System.Collections.Generic.List<string>();
                owner.MultiValueReferencePropertyIdentifiers[propertyName] = identifiers;
            }

            identifiers.Add(identifier);
            owner.ReferenceTypes[identifier] = new ReferenceType("fa", "http://www.polarsys.org/capella/core/fa/7.0.0", typeName);
        }

        /// <summary>
        /// Makes a package with three operational activities, of which the first has a kind.
        /// </summary>
        private static OperationalActivityPkg AddActivities(FunctionKind kind, out OperationalActivity routing, out OperationalActivity first, out OperationalActivity second)
        {
            routing = new OperationalActivity { Id = "routing", Name = "Routing", Kind = kind };
            first = new OperationalActivity { Id = "first", Name = "First" };
            second = new OperationalActivity { Id = "second", Name = "Second" };

            var activities = new OperationalActivityPkg { Id = "activities" };
            activities.OwnedOperationalActivities.Add(routing);
            activities.OwnedOperationalActivities.Add(first);
            activities.OwnedOperationalActivities.Add(second);

            return activities;
        }

        /// <summary>
        /// Gives a sequence link a condition.
        /// </summary>
        private static void WithCondition(SequenceLink sequence, Constraint condition)
        {
            sequence.OwnedConstraints.Add(condition);
            sequence.Condition = condition;
        }

        /// <summary>
        /// Makes an expression in a language, with a text.
        /// </summary>
        private static OpaqueExpression Expression(string body)
        {
            var expression = new OpaqueExpression { Id = "expression" };
            expression.Languages.Add("capella:linkedText");
            expression.Bodies.Add(body);

            return expression;
        }

        /// <summary>
        /// Adds a function to the root function, or to another function.
        /// </summary>
        private SystemFunction AddFunction(string name, FunctionKind kind = FunctionKind.FUNCTION, SystemFunction? parent = null)
        {
            var function = new SystemFunction { Id = name, Name = name, Kind = kind };
            (parent ?? this.root).OwnedFunctions.Add(function);

            return function;
        }

        /// <summary>
        /// Adds a functional exchange between a new output port and a new input port of two functions.
        /// </summary>
        private FunctionalExchange Connect(SystemFunction source, SystemFunction target, string name, SystemFunction? owner = null)
        {
            var output = new FunctionOutputPort { Id = name + " out" };
            var input = new FunctionInputPort { Id = name + " in" };
            source.Outputs.Add(output);
            target.Inputs.Add(input);

            var exchange = new FunctionalExchange { Id = name, Name = name, Source = output, Target = input };
            (owner ?? this.root).OwnedFunctionalExchanges.Add(exchange);

            return exchange;
        }

        /// <summary>
        /// Adds a functional chain to the root function.
        /// </summary>
        private FunctionalChain AddChain(string name)
        {
            var added = new FunctionalChain { Id = name, Name = name };
            this.root.OwnedFunctionalChains.Add(added);

            return added;
        }

        /// <summary>
        /// Adds the involvement of a function to a chain.
        /// </summary>
        private FunctionalChainInvolvementFunction Involve(FunctionalChain involving, SystemFunction? function)
        {
            var involvement = new FunctionalChainInvolvementFunction { Id = $"involvement {this.counter++}", Involved = function! };
            involving.OwnedFunctionalChainInvolvements.Add(involvement);

            return involvement;
        }

        /// <summary>
        /// Adds an involvement link to a chain.
        /// </summary>
        private FunctionalChainInvolvementLink Link(FunctionalChain involving, IFunctionalChainInvolvementFunction? source, IFunctionalChainInvolvementFunction? target, IInvolvedElement? involved)
        {
            var link = new FunctionalChainInvolvementLink { Id = $"link {this.counter++}", Source = source!, Target = target!, Involved = involved! };
            involving.OwnedFunctionalChainInvolvements.Add(link);

            return link;
        }

        /// <summary>
        /// Gives a chain the functions A and B and the exchange between them.
        /// </summary>
        private FunctionalChainInvolvementLink MakeValid(FunctionalChain involving)
        {
            return this.Link(involving, this.Involve(involving, this.a), this.Involve(involving, this.b), this.fromAToB);
        }

        /// <summary>
        /// Adds a control node to the chain.
        /// </summary>
        private ControlNode AddNode()
        {
            var node = new ControlNode { Id = $"node {this.counter++}" };
            this.chain.OwnedSequenceNodes.Add(node);

            return node;
        }

        /// <summary>
        /// Adds a sequence link to the chain.
        /// </summary>
        private SequenceLink Sequence(ISequenceLinkEnd? source, ISequenceLinkEnd? target)
        {
            var sequence = new SequenceLink { Id = $"sequence {this.counter++}", Source = source!, Target = target! };
            this.chain.OwnedSequenceLinks.Add(sequence);

            return sequence;
        }
    }
}
