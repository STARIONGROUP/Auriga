// ------------------------------------------------------------------------------------------------
// <copyright file="FunctionJustificationRulesTestFixture.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Tests.Rules.Justification
{
    using System.Linq;

    using Auriga.Core;
    using Auriga.Model.Capellacommon;
    using Auriga.Model.Fa;
    using Auriga.Model.Oa;

    using NUnit.Framework;

    /// <summary>
    /// Tests the checks of the categories under <c>transition/justification</c> that are about functions,
    /// exchanges and the names of realized elements. Each rule has a test with a model that breaks it, and
    /// one with a model the rule applies to and that meets it.
    /// </summary>
    [TestFixture]
    public class FunctionJustificationRulesTestFixture
    {
        private static readonly string[] EndsOfLogicalExchange = { "logical-Measure", "logical-Show" };

        private JustificationModel model = null!;

        [SetUp]
        public void SetUp()
        {
            this.model = new JustificationModel();
        }

        [Test]
        [Breaks("TJ_G_02")]
        public void Verify_that_a_component_exchange_nothing_realizes_breaks_TJ_G_02()
        {
            var exchange = new ComponentExchange { Id = "exchange", Name = "Commands" };
            this.model.System.OwnedComponentExchanges.Add(exchange);

            var mean = new CommunicationMean { Id = "mean", Name = "Talk" };
            this.model.Entities.OwnedCommunicationMeans.Add(mean);

            var results = RuleRunner.Run("TJ_G_02", this.model.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EquivalentTo(new IAurigaElement[] { mean, exchange }));
                Assert.That(results.Select(result => result.Message), Does.Contain("Component Exchange 'Commands' is not realized by a component exchange of the next engineering level."));
            });
        }

        [Test]
        [Meets("TJ_G_02")]
        public void Verify_that_a_realized_or_physical_component_exchange_meets_TJ_G_02()
        {
            var exchange = new ComponentExchange { Id = "exchange", Name = "Commands" };
            this.model.System.OwnedComponentExchanges.Add(exchange);

            var realizing = new ComponentExchange { Id = "realizing", Name = "Commands" };
            realizing.OwnedComponentExchangeRealizations.Add(new ComponentExchangeRealization { Id = "r1", SourceElement = realizing, TargetElement = exchange });
            this.model.LogicalSystem.OwnedComponentExchanges.Add(realizing);

            var physical = new ComponentExchange { Id = "physical", Name = "Commands" };
            physical.OwnedComponentExchangeRealizations.Add(new ComponentExchangeRealization { Id = "r2", SourceElement = physical, TargetElement = realizing });
            this.model.PhysicalSystem.OwnedComponentExchanges.Add(physical);

            Assert.That(RuleRunner.Run("TJ_G_02", this.model.Project), Is.Empty);
        }

        [Test]
        [Breaks("TJ_G_03")]
        public void Verify_that_a_functional_exchange_nothing_realizes_breaks_TJ_G_03()
        {
            var exchange = JustificationModel.AddExchange(this.model.AddSystemFunction("Measure"), this.model.AddSystemFunction("Show"), "Reading");

            var results = RuleRunner.Run("TJ_G_03", this.model.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { exchange }));
                Assert.That(results[0].Message, Is.EqualTo("Functional Exchange 'Reading' is not realized by a functional exchange of the next engineering level."));
            });
        }

        [Test]
        [Meets("TJ_G_03")]
        public void Verify_that_a_realized_or_physical_functional_exchange_meets_TJ_G_03()
        {
            var exchange = JustificationModel.AddExchange(this.model.AddSystemFunction("Measure"), this.model.AddSystemFunction("Show"), "Reading");
            var realizing = JustificationModel.AddExchange(this.model.AddLogicalFunction("Measure"), this.model.AddLogicalFunction("Show"), "Logical reading");
            JustificationModel.Realize(realizing, exchange);
            var physical = JustificationModel.AddExchange(this.model.AddPhysicalFunction("Measure"), this.model.AddPhysicalFunction("Show"), "Physical reading");
            JustificationModel.Realize(physical, realizing);

            Assert.That(RuleRunner.Run("TJ_G_03", this.model.Project), Is.Empty);
        }

        [Test]
        [Breaks("TJ_G_04")]
        public void Verify_that_an_exchange_between_realizing_functions_that_realizes_no_exchange_breaks_TJ_G_04()
        {
            var (_, logicalExchange) = this.AddExchangesOnTwoLevels();

            var results = RuleRunner.Run("TJ_G_04", this.model.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { logicalExchange }));
                Assert.That(results[0].Message, Is.EqualTo("Functional Exchange 'Logical reading' does not realize exchanges of the previous engineering level between what its source and its target realize."));
                Assert.That(results[0].RelatedElements.Select(related => related.Id), Is.EqualTo(EndsOfLogicalExchange));
            });
        }

        [Test]
        [Breaks("TJ_G_04")]
        public void Verify_that_an_exchange_that_realizes_an_exchange_between_other_functions_breaks_TJ_G_04()
        {
            var (_, logicalExchange) = this.AddExchangesOnTwoLevels();
            var other = JustificationModel.AddExchange(this.model.AddSystemFunction("Other"), this.model.RootSystemFunction.OwnedFunctions[1], "Other reading");
            JustificationModel.Realize(logicalExchange, other);

            Assert.That(RuleRunner.Run("TJ_G_04", this.model.Project).Select(result => result.Element), Is.EqualTo(new[] { logicalExchange }));
        }

        [Test]
        [Breaks("TJ_G_04")]
        public void Verify_that_an_exchange_without_a_source_breaks_TJ_G_04()
        {
            var exchange = JustificationModel.AddExchange(this.model.AddSystemFunction("Measure"), this.model.AddSystemFunction("Show"), "Reading");
            exchange.Source = null!;

            Assert.That(RuleRunner.Run("TJ_G_04", this.model.Project).Select(result => result.Element), Is.EqualTo(new[] { exchange }));
        }

        [Test]
        [Meets("TJ_G_04")]
        public void Verify_that_an_exchange_that_realizes_the_exchange_between_the_realized_functions_meets_TJ_G_04()
        {
            var (systemExchange, logicalExchange) = this.AddExchangesOnTwoLevels();
            JustificationModel.Realize(logicalExchange, systemExchange);

            Assert.That(RuleRunner.Run("TJ_G_04", this.model.Project), Is.Empty);
        }

        [Test]
        [Meets("TJ_G_04")]
        public void Verify_that_an_exchange_of_the_operational_analysis_meets_TJ_G_04()
        {
            var first = new OperationalActivity { Id = "first", Name = "First" };
            var second = new OperationalActivity { Id = "second", Name = "Second" };
            this.model.RootActivity.OwnedFunctions.Add(first);
            this.model.RootActivity.OwnedFunctions.Add(second);
            this.model.RootActivity.OwnedFunctionalExchanges.Add(new FunctionalExchange { Id = "interaction", Name = "Interaction", Source = first, Target = second });

            Assert.That(RuleRunner.Run("TJ_G_04", this.model.Project), Is.Empty);
        }

        [Test]
        [Breaks("TJ_G_05")]
        public void Verify_that_a_function_named_differently_from_what_it_realizes_breaks_TJ_G_05()
        {
            var realized = this.model.AddSystemFunction("Calculate");
            var realizing = this.model.AddLogicalFunction("Compute");
            JustificationModel.Realize(realizing, realized);

            var results = RuleRunner.Run("TJ_G_05", this.model.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { realizing }));
                Assert.That(results[0].Message, Is.EqualTo("Logical Function 'Compute' realizes System Function 'Calculate', which has another name."));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new[] { realized }));
            });
        }

        [Test]
        [Meets("TJ_G_05")]
        public void Verify_that_the_same_name_a_root_element_and_another_kind_of_trace_meet_TJ_G_05()
        {
            var realized = this.model.AddSystemFunction("Calculate");
            JustificationModel.Realize(this.model.AddLogicalFunction("Calculate"), realized);
            JustificationModel.Realize(this.model.RootLogicalFunction, this.model.RootSystemFunction);
            JustificationModel.Realize(this.model.LogicalSystem, this.model.System);

            var other = this.model.AddLogicalFunction("Other");
            this.model.Logical.OwnedTraces.Add(new GenericTrace { Id = "trace", SourceElement = other, TargetElement = realized });

            var backwards = this.model.AddSystemFunction("Backwards");
            JustificationModel.Realize(backwards, other);

            Assert.That(RuleRunner.Run("TJ_G_05", this.model.Project), Is.Empty);
        }

        [Test]
        [Breaks("TJ_LA_03")]
        public void Verify_that_a_system_function_nothing_realizes_breaks_TJ_LA_03()
        {
            var function = this.model.AddSystemFunction("Measure");

            var results = RuleRunner.Run("TJ_LA_03", this.model.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { function }));
                Assert.That(results[0].Message, Is.EqualTo("System Function 'Measure' is not realized by a logical function."));
            });
        }

        [Test]
        [Meets("TJ_LA_03")]
        public void Verify_that_a_realized_system_function_meets_TJ_LA_03()
        {
            JustificationModel.Realize(this.model.AddLogicalFunction("Measure"), this.model.AddSystemFunction("Measure"));

            Assert.That(RuleRunner.Run("TJ_LA_03", this.model.Project), Is.Empty);
        }

        [Test]
        [Breaks("TJ_PA_04")]
        public void Verify_that_a_logical_function_nothing_realizes_breaks_TJ_PA_04()
        {
            var function = this.model.AddLogicalFunction("Measure");

            Assert.That(RuleRunner.Run("TJ_PA_04", this.model.Project).Select(result => result.Element), Is.EqualTo(new[] { function }));
        }

        [Test]
        [Meets("TJ_PA_04")]
        public void Verify_that_a_realized_logical_function_meets_TJ_PA_04()
        {
            JustificationModel.Realize(this.model.AddPhysicalFunction("Measure"), this.model.AddLogicalFunction("Measure"));

            Assert.That(RuleRunner.Run("TJ_PA_04", this.model.Project), Is.Empty);
        }

        [Test]
        [Breaks("TJ_SA_01")]
        public void Verify_that_an_operational_activity_nothing_realizes_breaks_TJ_SA_01()
        {
            var activity = new OperationalActivity { Id = "activity", Name = "Observe" };
            this.model.RootActivity.OwnedFunctions.Add(activity);

            Assert.That(RuleRunner.Run("TJ_SA_01", this.model.Project).Select(result => result.Element), Is.EqualTo(new[] { activity }));
        }

        [Test]
        [Meets("TJ_SA_01")]
        public void Verify_that_a_realized_operational_activity_meets_TJ_SA_01()
        {
            var activity = new OperationalActivity { Id = "activity", Name = "Observe" };
            this.model.RootActivity.OwnedFunctions.Add(activity);
            JustificationModel.Realize(this.model.AddSystemFunction("Observe"), activity);

            Assert.That(RuleRunner.Run("TJ_SA_01", this.model.Project), Is.Empty);
        }

        /// <summary>
        /// Adds two system functions with an exchange between them, and two logical functions that realize
        /// them with an exchange between them that realizes nothing yet.
        /// </summary>
        /// <returns>the exchange of the system analysis and that of the logical architecture</returns>
        private (FunctionalExchange SystemExchange, FunctionalExchange LogicalExchange) AddExchangesOnTwoLevels()
        {
            var systemSource = this.model.AddSystemFunction("Measure");
            var systemTarget = this.model.AddSystemFunction("Show");
            var logicalSource = this.model.AddLogicalFunction("Measure");
            var logicalTarget = this.model.AddLogicalFunction("Show");

            JustificationModel.Realize(logicalSource, systemSource);
            JustificationModel.Realize(logicalTarget, systemTarget);

            return (JustificationModel.AddExchange(systemSource, systemTarget, "Reading"), JustificationModel.AddExchange(logicalSource, logicalTarget, "Logical reading"));
        }
    }
}
