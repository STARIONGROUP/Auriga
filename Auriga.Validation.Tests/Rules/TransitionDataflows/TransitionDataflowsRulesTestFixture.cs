// ------------------------------------------------------------------------------------------------
// <copyright file="TransitionDataflowsRulesTestFixture.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Tests.Rules.TransitionDataflows
{
    using System.Linq;

    using Auriga.Core;
    using Auriga.Model.Capellacommon;
    using Auriga.Model.Capellamodeller;
    using Auriga.Model.Cs;
    using Auriga.Model.Ctx;
    using Auriga.Model.Fa;
    using Auriga.Model.Information;
    using Auriga.Model.La;
    using Auriga.Model.Modellingcore;
    using Auriga.Model.Oa;

    using NUnit.Framework;

    /// <summary>
    /// Tests the checks of the category <c>transition/consistency/dataflows</c>. Each rule has a test with a
    /// model that breaks it, and one with a model the rule applies to and that meets it. The model has a
    /// system analysis and a logical architecture, each with a root function that holds two functions, two
    /// components and an exchange item.
    /// </summary>
    [TestFixture]
    public class TransitionDataflowsRulesTestFixture
    {
        private SystemEngineering engineering = null!;

        private SystemAnalysis analysis = null!;

        private SystemFunction systemRoot = null!;

        private SystemFunction systemSender = null!;

        private SystemFunction systemReceiver = null!;

        private SystemComponent systemSensor = null!;

        private SystemComponent systemDisplay = null!;

        private ExchangeItem systemItem = null!;

        private LogicalFunction logicalRoot = null!;

        private LogicalFunction logicalSender = null!;

        private LogicalFunction logicalReceiver = null!;

        private LogicalComponent logicalSensor = null!;

        private LogicalComponent logicalDisplay = null!;

        private ExchangeItem logicalItem = null!;

        private int counter;

        [SetUp]
        public void SetUp()
        {
            this.counter = 0;

            this.systemRoot = new SystemFunction { Id = "systemRoot", Name = "Root System Function" };
            this.systemSender = new SystemFunction { Id = "systemSender", Name = "Measure" };
            this.systemReceiver = new SystemFunction { Id = "systemReceiver", Name = "Show" };
            this.systemRoot.OwnedFunctions.Add(this.systemSender);
            this.systemRoot.OwnedFunctions.Add(this.systemReceiver);

            this.systemSensor = new SystemComponent { Id = "systemSensor", Name = "Sensor" };
            this.systemDisplay = new SystemComponent { Id = "systemDisplay", Name = "Display" };
            this.systemItem = new ExchangeItem { Id = "systemItem", Name = "Reading" };

            var systemFunctions = new SystemFunctionPkg { Id = "systemFunctions" };
            systemFunctions.OwnedSystemFunctions.Add(this.systemRoot);

            var systemComponents = new SystemComponentPkg { Id = "systemComponents" };
            systemComponents.OwnedSystemComponents.Add(this.systemSensor);
            systemComponents.OwnedSystemComponents.Add(this.systemDisplay);

            var systemData = new DataPkg { Id = "systemData" };
            systemData.OwnedExchangeItems.Add(this.systemItem);

            this.analysis = new SystemAnalysis
            {
                Id = "analysis",
                Name = "System Analysis",
                OwnedFunctionPkg = systemFunctions,
                OwnedSystemComponentPkg = systemComponents,
                OwnedDataPkg = systemData,
            };

            this.logicalRoot = new LogicalFunction { Id = "logicalRoot", Name = "Root Logical Function" };
            this.logicalSender = new LogicalFunction { Id = "logicalSender", Name = "Measure precisely" };
            this.logicalReceiver = new LogicalFunction { Id = "logicalReceiver", Name = "Show on screen" };
            this.logicalRoot.OwnedFunctions.Add(this.logicalSender);
            this.logicalRoot.OwnedFunctions.Add(this.logicalReceiver);

            this.logicalSensor = new LogicalComponent { Id = "logicalSensor", Name = "Probe" };
            this.logicalDisplay = new LogicalComponent { Id = "logicalDisplay", Name = "Screen" };
            this.logicalItem = new ExchangeItem { Id = "logicalItem", Name = "Precise reading" };

            var logicalFunctions = new LogicalFunctionPkg { Id = "logicalFunctions" };
            logicalFunctions.OwnedLogicalFunctions.Add(this.logicalRoot);

            var logicalComponents = new LogicalComponentPkg { Id = "logicalComponents" };
            logicalComponents.OwnedLogicalComponents.Add(this.logicalSensor);
            logicalComponents.OwnedLogicalComponents.Add(this.logicalDisplay);

            var logicalData = new DataPkg { Id = "logicalData" };
            logicalData.OwnedExchangeItems.Add(this.logicalItem);

            var architecture = new LogicalArchitecture
            {
                Id = "architecture",
                Name = "Logical Architecture",
                OwnedFunctionPkg = logicalFunctions,
                OwnedLogicalComponentPkg = logicalComponents,
                OwnedDataPkg = logicalData,
            };

            this.engineering = new SystemEngineering { Id = "engineering", Name = "Engineering" };
            this.engineering.OwnedArchitectures.Add(this.analysis);
            this.engineering.OwnedArchitectures.Add(architecture);
        }

        [Test]
        [Breaks("TC_DF_01")]
        public void Verify_that_a_component_exchange_whose_port_does_not_realize_the_realized_port_breaks_TC_DF_01()
        {
            var (_, logicalExchange, systemPorts, logicalPorts) = this.AddRealizedComponentExchange();
            this.Trace(logicalPorts.Source, systemPorts.Source);

            var results = RuleRunner.Run("TC_DF_01", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { logicalExchange }));
                Assert.That(results[0].Message, Does.StartWith("The ends of Component Exchange 'Precise readings' do not follow those of Component Exchange 'Readings', which it realizes"));
                Assert.That(results[0].Severity, Is.EqualTo(Severity.Warning));
            });
        }

        [Test]
        [Meets("TC_DF_01")]
        public void Verify_that_a_component_exchange_whose_ports_realize_or_delegate_to_realizing_ports_meets_TC_DF_01()
        {
            var (_, _, systemPorts, logicalPorts) = this.AddRealizedComponentExchange();
            this.Trace(logicalPorts.Source, systemPorts.Source);

            var inner = new LogicalComponent { Id = "inner", Name = "Panel" };
            this.logicalDisplay.OwnedLogicalComponents.Add(inner);
            var innerPort = AddComponentPort(inner, "innerPort");
            this.Trace(innerPort, systemPorts.Target);

            this.logicalDisplay.OwnedComponentExchanges.Add(new ComponentExchange { Id = "delegation", Kind = ComponentExchangeKind.DELEGATION, Source = logicalPorts.Target, Target = innerPort });

            Assert.That(RuleRunner.Run("TC_DF_01", this.engineering), Is.Empty);
        }

        [Test]
        [Breaks("TC_DF_01")]
        public void Verify_that_a_component_exchange_between_components_that_do_not_realize_the_entities_breaks_TC_DF_01()
        {
            var (first, _, exchange) = this.AddExchangeThatRealizesCommunicationMean();
            this.Trace(this.systemSensor, first);

            Assert.That(RuleRunner.Run("TC_DF_01", this.engineering).Select(result => result.Element), Is.EqualTo(new[] { exchange }));
        }

        [Test]
        [Meets("TC_DF_01")]
        public void Verify_that_a_component_exchange_between_components_that_realize_the_entities_meets_TC_DF_01()
        {
            var (first, second, _) = this.AddExchangeThatRealizesCommunicationMean();
            this.Trace(this.systemSensor, first);

            var inner = new Entity { Id = "innerEntity", Name = "Clerk" };
            second.OwnedEntities.Add(inner);
            second.OwnedFeatures.Add(new Part { Id = "innerPart", AbstractType = inner });
            this.Trace(this.systemDisplay, inner);

            Assert.That(RuleRunner.Run("TC_DF_01", this.engineering), Is.Empty, "a component inside the entity counts");
        }

        [Test]
        [Breaks("TC_DF_02")]
        public void Verify_that_a_port_on_a_function_that_does_not_realize_the_function_of_the_realized_port_breaks_TC_DF_02()
        {
            var systemPort = AddOutput(this.systemSender, "systemPort");
            var logicalPort = AddOutput(this.logicalSender, "logicalPort");
            this.Trace(logicalPort, systemPort);
            this.Realize(this.logicalSender, this.systemReceiver);

            var results = RuleRunner.Run("TC_DF_02", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { logicalPort }));
                Assert.That(results[0].Message, Is.EqualTo("Function Output Port 'logicalPort' realizes Function Output Port 'systemPort', but is not in a function that realizes the function of that port, nor inside such a function."));
            });
        }

        [Test]
        [Meets("TC_DF_02")]
        public void Verify_that_a_port_in_or_under_a_realizing_function_meets_TC_DF_02()
        {
            var systemPort = AddOutput(this.systemSender, "systemPort");
            this.Trace(AddOutput(this.logicalSender, "logicalPort"), systemPort);
            this.Realize(this.logicalSender, this.systemSender);

            var child = new LogicalFunction { Id = "child", Name = "Sample" };
            this.logicalSender.OwnedFunctions.Add(child);
            this.Trace(AddOutput(child, "childPort"), systemPort);

            AddOutput(this.logicalReceiver, "untraced");

            Assert.That(RuleRunner.Run("TC_DF_02", this.engineering), Is.Empty);
        }

        [Test]
        [Breaks("TC_DF_03")]
        public void Verify_that_an_involvement_of_a_function_that_does_not_realize_breaks_TC_DF_03()
        {
            var (_, logicalInvolvement) = this.AddRealizedInvolvement();

            var results = RuleRunner.Run("TC_DF_03", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { logicalInvolvement }));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new IAurigaElement[] { this.logicalSender }));
            });
        }

        [Test]
        [Meets("TC_DF_03")]
        public void Verify_that_an_involvement_of_a_realizing_function_meets_TC_DF_03()
        {
            this.AddRealizedInvolvement();
            this.Realize(this.logicalRoot, this.systemSender);

            Assert.That(RuleRunner.Run("TC_DF_03", this.engineering), Is.Empty, "the involved function is inside the realizing function");
        }

        [Test]
        [Breaks("TC_DF_04")]
        public void Verify_that_a_component_exchange_with_an_item_of_the_previous_level_that_is_realized_breaks_TC_DF_04()
        {
            var exchange = new ComponentExchange { Id = "exchange", Name = "Readings" };
            exchange.ConvoyedInformations.Add(this.systemItem);
            this.logicalSensor.OwnedComponentExchanges.Add(exchange);
            this.RealizeItem();

            var results = RuleRunner.Run("TC_DF_04", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { exchange }));
                Assert.That(results[0].Message, Is.EqualTo("Component Exchange 'Readings' conveys Exchange Item 'Reading' of another engineering level, while its own level has an exchange item that realizes it."));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new IAurigaElement[] { this.systemItem }));
            });
        }

        [Test]
        [Meets("TC_DF_04")]
        public void Verify_that_a_component_exchange_with_an_item_of_its_level_or_an_item_that_is_not_realized_meets_TC_DF_04()
        {
            var exchange = new ComponentExchange { Id = "exchange", Name = "Readings" };
            exchange.ConvoyedInformations.Add(this.systemItem);
            exchange.ConvoyedInformations.Add(this.logicalItem);
            this.logicalSensor.OwnedComponentExchanges.Add(exchange);

            Assert.That(RuleRunner.Run("TC_DF_04", this.engineering), Is.Empty);
        }

        [Test]
        [Breaks("TC_DF_05")]
        public void Verify_that_a_functional_exchange_with_a_port_that_does_not_realize_breaks_TC_DF_05()
        {
            var (systemExchange, logicalExchange) = this.AddRealizedFunctionalExchange();
            this.Trace((ITraceableElement)logicalExchange.Source, (ITraceableElement)systemExchange.Source);

            var results = RuleRunner.Run("TC_DF_05", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { logicalExchange }));
                Assert.That(results[0].Message, Is.EqualTo("The ports of Functional Exchange 'Precise reading' do not both realize the ports of Functional Exchange 'Reading', which it realizes."));
            });
        }

        [Test]
        [Meets("TC_DF_05")]
        public void Verify_that_a_functional_exchange_whose_ports_realize_meets_TC_DF_05()
        {
            var (systemExchange, logicalExchange) = this.AddRealizedFunctionalExchange();
            this.Trace((ITraceableElement)logicalExchange.Source, (ITraceableElement)systemExchange.Source);
            this.Trace((ITraceableElement)logicalExchange.Target, (ITraceableElement)systemExchange.Target);

            Assert.That(RuleRunner.Run("TC_DF_05", this.engineering), Is.Empty);
        }

        [Test]
        [Breaks("TC_DF_06")]
        public void Verify_that_a_functional_exchange_with_an_end_outside_a_realizing_function_breaks_TC_DF_06()
        {
            var (_, logicalExchange) = this.AddRealizedFunctionalExchange();
            this.Realize(this.logicalSender, this.systemSender);

            Assert.That(RuleRunner.Run("TC_DF_06", this.engineering).Select(result => result.Element), Is.EqualTo(new[] { logicalExchange }));
        }

        [Test]
        [Meets("TC_DF_06")]
        public void Verify_that_a_functional_exchange_between_realizing_functions_meets_TC_DF_06()
        {
            this.AddRealizedFunctionalExchange();
            this.Realize(this.logicalSender, this.systemSender);
            this.Realize(this.logicalReceiver, this.systemReceiver);

            Assert.That(RuleRunner.Run("TC_DF_06", this.engineering), Is.Empty);
        }

        [Test]
        [Breaks("TC_DF_07")]
        public void Verify_that_a_functional_exchange_with_an_item_of_the_previous_level_that_is_realized_breaks_TC_DF_07()
        {
            var (_, logicalExchange) = this.AddRealizedFunctionalExchange();
            logicalExchange.ExchangedItems.Add(this.systemItem);
            this.RealizeItem();

            var results = RuleRunner.Run("TC_DF_07", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { logicalExchange }));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new IAurigaElement[] { this.systemItem }));
            });
        }

        [Test]
        [Meets("TC_DF_07")]
        public void Verify_that_a_functional_exchange_with_items_of_its_level_meets_TC_DF_07()
        {
            var (systemExchange, logicalExchange) = this.AddRealizedFunctionalExchange();
            systemExchange.ExchangedItems.Add(this.systemItem);
            logicalExchange.ExchangedItems.Add(this.logicalItem);
            this.RealizeItem();

            Assert.That(RuleRunner.Run("TC_DF_07", this.engineering), Is.Empty);
        }

        [Test]
        [Breaks("TC_DF_08")]
        public void Verify_that_a_function_of_another_kind_than_the_realized_function_breaks_TC_DF_08()
        {
            this.logicalSender.Kind = FunctionKind.GATHER;
            this.Realize(this.logicalSender, this.systemSender);

            var results = RuleRunner.Run("TC_DF_08", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.logicalSender }));
                Assert.That(results[0].Message, Is.EqualTo("Logical Function 'Measure precisely' is of kind gather, but System Function 'Measure', which it realizes, is of kind function."));
            });
        }

        [Test]
        [Meets("TC_DF_08")]
        public void Verify_that_a_function_of_the_kind_of_the_realized_function_meets_TC_DF_08()
        {
            this.logicalSender.Kind = FunctionKind.FUNCTION;
            this.Realize(this.logicalSender, this.systemSender);

            this.logicalReceiver.Kind = FunctionKind.SPLIT;
            this.systemReceiver.Kind = FunctionKind.SPLIT;
            this.Realize(this.logicalReceiver, this.systemReceiver);

            Assert.That(RuleRunner.Run("TC_DF_08", this.engineering), Is.Empty);
        }

        [Test]
        [Breaks("TC_DF_09")]
        public void Verify_that_a_plain_function_with_a_condition_breaks_TC_DF_09()
        {
            this.logicalSender.Condition = "when asked";

            var results = RuleRunner.Run("TC_DF_09", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.logicalSender }));
                Assert.That(results[0].Message, Is.EqualTo("Logical Function 'Measure precisely' is of kind function and has a condition; only a function of kind route or select can have one."));
            });
        }

        [Test]
        [Meets("TC_DF_09")]
        public void Verify_that_a_route_or_select_function_with_a_condition_meets_TC_DF_09()
        {
            this.logicalSender.Condition = "when asked";
            this.logicalSender.Kind = FunctionKind.ROUTE;
            this.logicalReceiver.Condition = "when shown";
            this.logicalReceiver.Kind = FunctionKind.SELECT;
            this.systemSender.Condition = string.Empty;

            Assert.That(RuleRunner.Run("TC_DF_09", this.engineering), Is.Empty);
        }

        [Test]
        [Breaks("TC_DF_10")]
        public void Verify_that_a_function_port_that_no_port_realizes_breaks_TC_DF_10()
        {
            var port = AddInput(this.systemReceiver, "systemPort");
            this.Trace(this.logicalReceiver, port);

            var results = RuleRunner.Run("TC_DF_10", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { port }), "a trace from a function does not count");
                Assert.That(results[0].Message, Is.EqualTo("Function Input Port 'systemPort' is not realized by a function port of the next engineering level."));
            });
        }

        [Test]
        [Meets("TC_DF_10")]
        public void Verify_that_a_function_port_that_a_port_realizes_meets_TC_DF_10()
        {
            var port = AddInput(this.systemReceiver, "systemPort");
            var realizing = AddInput(this.logicalReceiver, "logicalPort");
            this.Trace(realizing, port);

            Assert.That(RuleRunner.Run("TC_DF_10", this.engineering).Select(result => result.Element), Is.EqualTo(new[] { realizing }), "only the port of the last level is not realized");
        }

        [Test]
        [Breaks("TC_DF_11")]
        [Breaks("TC_DF_12")]
        public void Verify_that_ports_with_the_same_item_on_realizing_functions_without_port_realization_break_TC_DF_11_and_TC_DF_12()
        {
            var (systemPort, logicalPort) = this.AddPortsThatShareAnItem();
            this.Realize(this.logicalReceiver, this.systemReceiver);

            var realizes = RuleRunner.Run("TC_DF_11", this.engineering);
            var realized = RuleRunner.Run("TC_DF_12", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(realizes.Select(result => result.Element), Is.EqualTo(new[] { logicalPort }));
                Assert.That(realizes[0].RelatedElements, Is.EqualTo(new IAurigaElement[] { systemPort }));
                Assert.That(realizes[0].Message, Is.EqualTo("Function Input Port 'logicalPort' on Logical Function 'Show on screen' does not realize Function Input Port 'systemPort' on System Function 'Show', although the ports share an exchange item and the first function realizes the second."));

                Assert.That(realized.Select(result => result.Element), Is.EqualTo(new[] { systemPort }));
                Assert.That(realized[0].RelatedElements, Is.EqualTo(new IAurigaElement[] { logicalPort }));
            });
        }

        [Test]
        [Meets("TC_DF_11")]
        [Meets("TC_DF_12")]
        public void Verify_that_ports_with_the_same_item_and_a_port_realization_meet_TC_DF_11_and_TC_DF_12()
        {
            var (systemPort, logicalPort) = this.AddPortsThatShareAnItem();
            this.Realize(this.logicalReceiver, this.systemReceiver);
            RealizePort(logicalPort, systemPort);

            var output = AddOutput(this.logicalSender, "output");
            output.OutgoingExchangeItems.Add(this.systemItem);
            var otherOutput = AddOutput(this.systemSender, "otherOutput");
            otherOutput.OutgoingExchangeItems.Add(this.systemItem);

            Assert.Multiple(() =>
            {
                Assert.That(RuleRunner.Run("TC_DF_11", this.engineering), Is.Empty, "ports on functions without a realization are not compared");
                Assert.That(RuleRunner.Run("TC_DF_12", this.engineering), Is.Empty);
            });
        }

        [Test]
        [Breaks("TC_DF_13")]
        public void Verify_that_a_port_whose_item_is_not_on_the_realizing_port_breaks_TC_DF_13()
        {
            var systemPort = AddOutput(this.systemSender, "systemPort");
            systemPort.OutgoingExchangeItems.Add(this.systemItem);

            var logicalPort = AddOutput(this.logicalSender, "logicalPort");
            logicalPort.OutgoingExchangeItems.Add(this.logicalItem);
            RealizePort(logicalPort, systemPort);

            var results = RuleRunner.Run("TC_DF_13", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { systemPort }));
                Assert.That(results[0].Message, Is.EqualTo("Exchange Item 'Reading' of Function Output Port 'systemPort' is not on Function Output Port 'logicalPort', which realizes that port, and neither is an exchange item that realizes it."));
            });
        }

        [Test]
        [Meets("TC_DF_13")]
        public void Verify_that_a_port_whose_item_or_its_realization_is_on_the_realizing_port_meets_TC_DF_13()
        {
            var systemOutput = AddOutput(this.systemSender, "systemOutput");
            systemOutput.OutgoingExchangeItems.Add(this.systemItem);
            var logicalOutput = AddOutput(this.logicalSender, "logicalOutput");
            logicalOutput.OutgoingExchangeItems.Add(this.logicalItem);
            RealizePort(logicalOutput, systemOutput);
            this.RealizeItem();

            var systemInput = AddInput(this.systemReceiver, "systemInput");
            systemInput.IncomingExchangeItems.Add(this.systemItem);
            var logicalInput = AddInput(this.logicalReceiver, "logicalInput");
            logicalInput.IncomingExchangeItems.Add(this.systemItem);
            RealizePort(logicalInput, systemInput);

            Assert.That(RuleRunner.Run("TC_DF_13", this.engineering), Is.Empty);
        }

        [Test]
        [Breaks("TC_DF_14")]
        public void Verify_that_a_port_realization_between_functions_without_realization_breaks_TC_DF_14()
        {
            var systemPort = AddOutput(this.systemSender, "systemPort");
            var logicalPort = AddOutput(this.logicalSender, "logicalPort");
            RealizePort(logicalPort, systemPort);

            var results = RuleRunner.Run("TC_DF_14", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.logicalSender }), "the result is on the realizing function");
                Assert.That(results[0].RelatedElements, Is.EqualTo(new IAurigaElement[] { this.systemSender }));
                Assert.That(results[0].Message, Is.EqualTo("Logical Function 'Measure precisely' does not realize System Function 'Measure', although its Function Output Port 'logicalPort' realizes Function Output Port 'systemPort' of that function."));
            });
        }

        [Test]
        [Meets("TC_DF_14")]
        public void Verify_that_a_port_realization_between_functions_with_a_realization_meets_TC_DF_14()
        {
            RealizePort(AddOutput(this.logicalSender, "logicalPort"), AddOutput(this.systemSender, "systemPort"));
            this.Realize(this.logicalSender, this.systemSender);

            Assert.That(RuleRunner.Run("TC_DF_14", this.engineering), Is.Empty);
        }

        [Test]
        [Breaks("TC_DF_15")]
        public void Verify_that_root_functions_that_realize_nothing_break_TC_DF_15()
        {
            var results = RuleRunner.Run("TC_DF_15", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new IAurigaElement[] { this.systemRoot, this.logicalRoot }));
                Assert.That(results[0].Message, Is.EqualTo("System Function 'Root System Function', the root function of its engineering level, does not realize the root function of the previous level, which does not exist."));
                Assert.That(results[1].Message, Is.EqualTo("Logical Function 'Root Logical Function', the root function of its engineering level, does not realize System Function 'Root System Function', the root function of the previous level."));
                Assert.That(results[1].Severity, Is.EqualTo(Severity.Error));
            });
        }

        [Test]
        [Breaks("TC_DF_15")]
        public void Verify_that_a_root_function_realized_by_a_function_of_a_wrong_level_breaks_TC_DF_15()
        {
            var activity = this.AddRootActivity();
            this.Realize(this.systemRoot, activity);
            this.Realize(this.logicalRoot, this.systemRoot);
            this.Realize(this.systemSender, this.systemRoot);

            var results = RuleRunner.Run("TC_DF_15", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.systemRoot }));
                Assert.That(results[0].Message, Is.EqualTo("System Function 'Root System Function', the root function of its engineering level, is realized by System Function 'Measure', which is not a function of the next level."));
            });
        }

        [Test]
        [Meets("TC_DF_15")]
        public void Verify_that_root_functions_that_realize_the_previous_root_meet_TC_DF_15()
        {
            this.Realize(this.systemRoot, this.AddRootActivity());
            this.Realize(this.logicalRoot, this.systemRoot);

            Assert.That(RuleRunner.Run("TC_DF_15", this.engineering), Is.Empty);
        }

        [Test]
        [Meets("TC_DF_01")]
        public void Verify_that_a_component_exchange_that_also_realizes_an_exchange_of_a_file_that_is_not_loaded_meets_TC_DF_01()
        {
            var (_, logicalExchange, _, _) = this.AddRealizedComponentExchange();

            Assert.That(RuleRunner.Run("TC_DF_01", this.engineering), Has.Count.EqualTo(1), "the ports of the exchange realize nothing");

            var realization = new ComponentExchangeRealization { Id = "unloadedRealization", SourceElement = logicalExchange };
            PointToUnloadedFile(realization, nameof(IAbstractTrace.TargetElement), "ComponentExchange");
            logicalExchange.OwnedComponentExchangeRealizations.Add(realization);

            Assert.That(RuleRunner.Run("TC_DF_01", this.engineering), Is.Empty, "an exchange that is not loaded has no ends to follow");
        }

        [Test]
        [Breaks("TC_DF_01")]
        public void Verify_that_a_component_exchange_with_a_port_of_a_file_that_is_not_loaded_breaks_TC_DF_01()
        {
            var (_, logicalExchange, systemPorts, logicalPorts) = this.AddRealizedComponentExchange();
            this.Trace(logicalPorts.Source, systemPorts.Source);
            this.Trace(logicalPorts.Target, systemPorts.Target);

            Assert.That(RuleRunner.Run("TC_DF_01", this.engineering), Is.Empty);

            logicalExchange.Source = null;
            PointToUnloadedFile(logicalExchange, nameof(IComponentExchange.Source), "ComponentPort");

            Assert.That(RuleRunner.Run("TC_DF_01", this.engineering).Select(result => result.Element), Is.EqualTo(new[] { logicalExchange }), "a port that is not loaded realizes nothing");

            PointToUnloadedFile(logicalExchange, nameof(IComponentExchange.Source), "Part");

            Assert.That(RuleRunner.Run("TC_DF_01", this.engineering), Is.Empty, "a part that is not loaded is no port");
        }

        [Test]
        [Breaks("TC_DF_01")]
        public void Verify_that_a_component_exchange_that_realizes_one_with_a_port_of_a_file_that_is_not_loaded_breaks_TC_DF_01()
        {
            var (systemExchange, logicalExchange, systemPorts, logicalPorts) = this.AddRealizedComponentExchange();
            this.Trace(logicalPorts.Source, systemPorts.Source);
            this.Trace(logicalPorts.Target, systemPorts.Target);

            systemExchange.Target = null;
            PointToUnloadedFile(systemExchange, nameof(IComponentExchange.Target), "ComponentPort");

            Assert.That(RuleRunner.Run("TC_DF_01", this.engineering).Select(result => result.Element), Is.EqualTo(new[] { logicalExchange }), "no port realizes a port that is not loaded");
        }

        [Test]
        [Breaks("TC_DF_02")]
        public void Verify_that_a_port_that_realizes_a_port_of_a_file_that_is_not_loaded_breaks_TC_DF_02()
        {
            var logicalPort = AddInput(this.logicalReceiver, "logicalPort");
            var realization = new PortRealization { Id = "unloadedRealization", SourceElement = logicalPort };
            PointToUnloadedFile(realization, nameof(IAbstractTrace.TargetElement), "FunctionInputPort");
            logicalPort.OwnedPortRealizations.Add(realization);

            var results = RuleRunner.Run("TC_DF_02", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { logicalPort }));
                Assert.That(results[0].Message, Does.StartWith("Function Input Port 'logicalPort' realizes a function port of a file that is not loaded"));
            });

            PointToUnloadedFile(realization, nameof(IAbstractTrace.TargetElement), "ComponentPort");

            Assert.That(RuleRunner.Run("TC_DF_02", this.engineering), Is.Empty, "a component port is no function port");
        }

        [Test]
        [Breaks("TC_DF_03")]
        public void Verify_that_an_involvement_of_a_function_of_a_file_that_is_not_loaded_breaks_TC_DF_03()
        {
            var (_, logicalInvolvement) = this.AddRealizedInvolvement();
            this.Realize(this.logicalSender, this.systemSender);

            Assert.That(RuleRunner.Run("TC_DF_03", this.engineering), Is.Empty);

            logicalInvolvement.Involved = null;
            PointToUnloadedFile(logicalInvolvement, nameof(IFunctionalChainInvolvement.Involved), "LogicalFunction");

            var results = RuleRunner.Run("TC_DF_03", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { logicalInvolvement }));
                Assert.That(results[0].Message, Does.Contain("the function it involves is in a file that is not loaded"));
            });

            PointToUnloadedFile(logicalInvolvement, nameof(IFunctionalChainInvolvement.Involved), "FunctionalExchange");

            Assert.That(RuleRunner.Run("TC_DF_03", this.engineering), Is.Empty, "the rule is about involved functions");
        }

        [Test]
        [Meets("TC_DF_05")]
        public void Verify_that_a_functional_exchange_that_also_realizes_an_exchange_of_a_file_that_is_not_loaded_meets_TC_DF_05()
        {
            var (_, logicalExchange) = this.AddRealizedFunctionalExchange();

            Assert.That(RuleRunner.Run("TC_DF_05", this.engineering), Has.Count.EqualTo(1), "the ports of the exchange realize nothing");

            var realization = new FunctionalExchangeRealization { Id = "unloadedRealization", SourceElement = logicalExchange };
            PointToUnloadedFile(realization, nameof(IAbstractTrace.TargetElement), "FunctionalExchange");
            logicalExchange.OwnedFunctionalExchangeRealizations.Add(realization);

            Assert.That(RuleRunner.Run("TC_DF_05", this.engineering), Is.Empty, "an exchange that is not loaded has no ports to realize");
        }

        [Test]
        [Breaks("TC_DF_06")]
        public void Verify_that_a_functional_exchange_that_realizes_only_an_exchange_of_a_file_that_is_not_loaded_breaks_TC_DF_06()
        {
            var exchange = new FunctionalExchange
            {
                Id = "logicalExchange",
                Name = "Precise reading",
                Source = AddOutput(this.logicalSender, "logicalOut"),
                Target = AddInput(this.logicalReceiver, "logicalIn"),
            };

            var realization = new FunctionalExchangeRealization { Id = "unloadedRealization", SourceElement = exchange };
            PointToUnloadedFile(realization, nameof(IAbstractTrace.TargetElement), "FunctionalExchange");
            exchange.OwnedFunctionalExchangeRealizations.Add(realization);
            this.logicalRoot.OwnedFunctionalExchanges.Add(exchange);

            var results = RuleRunner.Run("TC_DF_06", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { exchange }));
                Assert.That(results[0].Message, Does.StartWith("Functional Exchange 'Precise reading' realizes a functional exchange of a file that is not loaded"));
            });
        }

        [Test]
        [Breaks("TC_DF_08")]
        public void Verify_that_a_function_of_another_kind_than_plain_that_realizes_a_function_of_a_file_that_is_not_loaded_breaks_TC_DF_08()
        {
            var realization = new FunctionRealization { Id = "unloadedRealization", SourceElement = this.logicalSender };
            PointToUnloadedFile(realization, nameof(IAbstractTrace.TargetElement), "SystemFunction");
            this.logicalSender.OwnedFunctionRealizations.Add(realization);

            Assert.That(RuleRunner.Run("TC_DF_08", this.engineering), Is.Empty, "both are of the kind function");

            this.logicalSender.Kind = FunctionKind.GATHER;

            var results = RuleRunner.Run("TC_DF_08", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.logicalSender }));
                Assert.That(results[0].Message, Is.EqualTo("Logical Function 'Measure precisely' is of kind gather, but it realizes a function of a file that is not loaded, which counts as of kind function."));
            });
        }

        [Test]
        [Meets("TC_DF_10")]
        public void Verify_that_a_function_port_realized_by_a_port_of_a_file_that_is_not_loaded_meets_TC_DF_10()
        {
            var systemPort = AddOutput(this.systemSender, "systemPort");
            var realization = new PortRealization { Id = "unloadedRealization", TargetElement = systemPort };
            PointToUnloadedFile(realization, nameof(IAbstractTrace.SourceElement), "FunctionOutputPort");
            AddOutput(this.logicalSender, "holder").OwnedPortRealizations.Add(realization);

            Assert.That(RuleRunner.Run("TC_DF_10", this.engineering).Select(result => result.Element), Has.None.SameAs(systemPort));

            PointToUnloadedFile(realization, nameof(IAbstractTrace.SourceElement), "ComponentPort");

            Assert.That(RuleRunner.Run("TC_DF_10", this.engineering).Select(result => result.Element), Has.Some.SameAs(systemPort), "a component port is no function port");
        }

        [Test]
        [Breaks("TC_DF_13")]
        public void Verify_that_a_port_with_an_item_of_a_file_that_is_not_loaded_breaks_TC_DF_13()
        {
            var systemPort = AddOutput(this.systemSender, "systemPort");
            var logicalPort = AddOutput(this.logicalSender, "logicalPort");
            RealizePort(logicalPort, systemPort);

            Assert.That(RuleRunner.Run("TC_DF_13", this.engineering), Is.Empty, "the port has no exchange item");

            systemPort.MultiValueReferencePropertyIdentifiers[nameof(IFunctionOutputPort.OutgoingExchangeItems)] = new System.Collections.Generic.List<string> { "other.capellafragment#missing" };

            var results = RuleRunner.Run("TC_DF_13", this.engineering);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { systemPort }));
                Assert.That(results[0].Message, Does.StartWith("An exchange item of Function Output Port 'systemPort' is in a file that is not loaded"));
            });
        }

        [Test]
        [Breaks("TC_DF_13")]
        public void Verify_that_a_port_with_an_item_that_a_port_of_a_file_that_is_not_loaded_realizes_breaks_TC_DF_13()
        {
            var systemPort = AddOutput(this.systemSender, "systemPort");
            var realization = new PortRealization { Id = "unloadedRealization", TargetElement = systemPort };
            PointToUnloadedFile(realization, nameof(IAbstractTrace.SourceElement), "FunctionOutputPort");
            AddOutput(this.logicalSender, "holder").OwnedPortRealizations.Add(realization);

            Assert.That(RuleRunner.Run("TC_DF_13", this.engineering), Is.Empty, "the port has no exchange item");

            systemPort.OutgoingExchangeItems.Add(this.systemItem);

            Assert.That(RuleRunner.Run("TC_DF_13", this.engineering).Select(result => result.Element), Is.EqualTo(new[] { systemPort }), "a port that is not loaded has no exchange items");

            PointToUnloadedFile(realization, nameof(IAbstractTrace.SourceElement), "FunctionInputPort");

            Assert.That(RuleRunner.Run("TC_DF_13", this.engineering), Is.Empty, "a port of the other direction is not looked at");
        }

        [Test]
        [Meets("TC_DF_14")]
        public void Verify_that_nothing_is_reported_for_TC_DF_14_after_a_realizing_port_of_a_file_that_is_not_loaded()
        {
            var systemPort = AddOutput(this.systemSender, "systemPort");
            var realization = new PortRealization { Id = "unloadedRealization", TargetElement = systemPort };
            PointToUnloadedFile(realization, nameof(IAbstractTrace.SourceElement), "FunctionOutputPort");
            AddOutput(this.logicalSender, "holder").OwnedPortRealizations.Add(realization);

            RealizePort(AddOutput(this.logicalSender, "logicalPort"), systemPort);

            Assert.That(RuleRunner.Run("TC_DF_14", this.engineering), Is.Empty, "Capella's check fails on the port that is not loaded");

            realization.SingleValueReferencePropertyIdentifiers.Clear();

            Assert.That(RuleRunner.Run("TC_DF_14", this.engineering), Has.Count.EqualTo(1), "a realization without a source is passed over");
        }

        [Test]
        [Meets("TC_DF_15")]
        public void Verify_that_root_functions_that_realize_and_are_realized_by_functions_of_files_that_are_not_loaded_meet_TC_DF_15()
        {
            var outgoing = new FunctionRealization { Id = "unloadedTarget", SourceElement = this.systemRoot };
            PointToUnloadedFile(outgoing, nameof(IAbstractTrace.TargetElement), "OperationalActivity");
            this.systemRoot.OwnedFunctionRealizations.Add(outgoing);
            this.Realize(this.logicalRoot, this.systemRoot);

            var incoming = new FunctionRealization { Id = "unloadedSource", TargetElement = this.systemRoot };
            PointToUnloadedFile(incoming, nameof(IAbstractTrace.SourceElement), "LogicalFunction");
            this.logicalSender.OwnedFunctionRealizations.Add(incoming);

            Assert.That(RuleRunner.Run("TC_DF_15", this.engineering), Is.Empty);

            PointToUnloadedFile(incoming, nameof(IAbstractTrace.SourceElement), "PhysicalFunction");

            Assert.That(RuleRunner.Run("TC_DF_15", this.engineering).Select(result => result.Element), Is.EqualTo(new[] { this.systemRoot }), "a physical function is not of the level after the system analysis");

            PointToUnloadedFile(incoming, nameof(IAbstractTrace.SourceElement), "LogicalFunction");
            PointToUnloadedFile(outgoing, nameof(IAbstractTrace.TargetElement), "SystemFunction");

            Assert.That(RuleRunner.Run("TC_DF_15", this.engineering).Select(result => result.Element), Is.EqualTo(new[] { this.systemRoot }), "a system function is not of the level before the system analysis");
        }

        /// <summary>
        /// Makes a reference of an element look like one that was read from a file and leads to an element
        /// of a file that is not loaded.
        /// </summary>
        /// <param name="owner">the element that has the reference</param>
        /// <param name="propertyName">the name of the reference property</param>
        /// <param name="typeName">the name of the class the file gives for the target</param>
        private static void PointToUnloadedFile(IAurigaElement owner, string propertyName, string typeName)
        {
            const string Identifier = "other.capellafragment#missing";

            owner.SingleValueReferencePropertyIdentifiers[propertyName] = Identifier;
            owner.ReferenceTypes[Identifier] = new ReferenceType("org.polarsys.capella.core.data.fa", "http://www.polarsys.org/capella/core/fa/7.0.0", typeName);
        }

        /// <summary>
        /// Adds a component port to a component.
        /// </summary>
        /// <param name="component">the component</param>
        /// <param name="id">the identifier and the name of the port</param>
        /// <returns>the port</returns>
        private static ComponentPort AddComponentPort(IComponent component, string id)
        {
            var port = new ComponentPort { Id = id, Name = id };
            component.OwnedFeatures.Add(port);

            return port;
        }

        /// <summary>
        /// Adds an input port to a function.
        /// </summary>
        /// <param name="function">the function</param>
        /// <param name="id">the identifier and the name of the port</param>
        /// <returns>the port</returns>
        private static FunctionInputPort AddInput(IAbstractFunction function, string id)
        {
            var port = new FunctionInputPort { Id = id, Name = id };
            function.Inputs.Add(port);

            return port;
        }

        /// <summary>
        /// Adds an output port to a function.
        /// </summary>
        /// <param name="function">the function</param>
        /// <param name="id">the identifier and the name of the port</param>
        /// <returns>the port</returns>
        private static FunctionOutputPort AddOutput(IAbstractFunction function, string id)
        {
            var port = new FunctionOutputPort { Id = id, Name = id };
            function.Outputs.Add(port);

            return port;
        }

        /// <summary>
        /// Makes a port realize another with a port realization.
        /// </summary>
        /// <param name="realizing">the port that realizes</param>
        /// <param name="realized">the port that is realized</param>
        private static void RealizePort(IFunctionPort realizing, IFunctionPort realized)
        {
            realizing.OwnedPortRealizations.Add(new PortRealization { Id = $"{realizing.Id}-realizes-{realized.Id}", SourceElement = realizing, TargetElement = realized });
        }

        /// <summary>
        /// Adds a trace that is not a realization from one element to another.
        /// </summary>
        /// <param name="source">the element the trace leaves</param>
        /// <param name="target">the element the trace arrives at</param>
        private void Trace(ITraceableElement source, ITraceableElement target)
        {
            this.logicalRoot.OwnedTraces.Add(new TransfoLink { Id = $"trace{this.counter++}", SourceElement = source, TargetElement = target });
        }

        /// <summary>
        /// Makes a function realize another.
        /// </summary>
        /// <param name="realizing">the function that realizes</param>
        /// <param name="realized">the function that is realized</param>
        private void Realize(IAbstractFunction realizing, IAbstractFunction realized)
        {
            realizing.OwnedFunctionRealizations.Add(new FunctionRealization { Id = $"realization{this.counter++}", SourceElement = realizing, TargetElement = realized });
        }

        /// <summary>
        /// Makes the exchange item of the logical architecture realize that of the system analysis.
        /// </summary>
        private void RealizeItem()
        {
            this.logicalItem.OwnedInformationRealizations.Add(new InformationRealization { Id = "itemRealization", SourceElement = this.logicalItem, TargetElement = this.systemItem });
        }

        /// <summary>
        /// Adds a component exchange between the ports of the two system components, and one between the
        /// ports of the two logical components that realizes it.
        /// </summary>
        /// <returns>the two exchanges and their ports</returns>
        private (ComponentExchange SystemExchange, ComponentExchange LogicalExchange, (ComponentPort Source, ComponentPort Target) SystemPorts, (ComponentPort Source, ComponentPort Target) LogicalPorts) AddRealizedComponentExchange()
        {
            var systemPorts = (AddComponentPort(this.systemSensor, "systemOut"), AddComponentPort(this.systemDisplay, "systemIn"));
            var systemExchange = new ComponentExchange { Id = "systemExchange", Name = "Readings", Source = systemPorts.Item1, Target = systemPorts.Item2 };
            this.systemSensor.OwnedComponentExchanges.Add(systemExchange);

            var logicalPorts = (AddComponentPort(this.logicalSensor, "logicalOut"), AddComponentPort(this.logicalDisplay, "logicalIn"));
            var logicalExchange = new ComponentExchange { Id = "logicalExchange", Name = "Precise readings", Source = logicalPorts.Item1, Target = logicalPorts.Item2 };
            logicalExchange.OwnedComponentExchangeRealizations.Add(new ComponentExchangeRealization { Id = "exchangeRealization", SourceElement = logicalExchange, TargetElement = systemExchange });
            this.logicalSensor.OwnedComponentExchanges.Add(logicalExchange);

            return (systemExchange, logicalExchange, systemPorts, logicalPorts);
        }

        /// <summary>
        /// Adds an operational analysis with a communication mean between two entities, and a component
        /// exchange between the ports of the two system components that realizes it.
        /// </summary>
        /// <returns>the two entities and the component exchange</returns>
        private (Entity First, Entity Second, ComponentExchange Exchange) AddExchangeThatRealizesCommunicationMean()
        {
            var first = new Entity { Id = "first", Name = "Operator" };
            var second = new Entity { Id = "second", Name = "Office" };
            var mean = new CommunicationMean { Id = "mean", Name = "Talk", Source = first, Target = second };

            var entities = new EntityPkg { Id = "entities" };
            entities.OwnedEntities.Add(first);
            entities.OwnedEntities.Add(second);
            entities.OwnedCommunicationMeans.Add(mean);

            this.engineering.OwnedArchitectures.Add(new OperationalAnalysis { Id = "operational", Name = "Operational Analysis", OwnedEntityPkg = entities });

            var exchange = new ComponentExchange
            {
                Id = "systemExchange",
                Name = "Readings",
                Source = AddComponentPort(this.systemSensor, "systemOut"),
                Target = AddComponentPort(this.systemDisplay, "systemIn"),
            };

            exchange.OwnedComponentExchangeRealizations.Add(new ComponentExchangeRealization { Id = "exchangeRealization", SourceElement = exchange, TargetElement = mean });
            this.systemSensor.OwnedComponentExchanges.Add(exchange);

            return (first, second, exchange);
        }

        /// <summary>
        /// Adds a functional exchange between ports of the two system functions, and one between ports of
        /// the two logical functions that realizes it.
        /// </summary>
        /// <returns>the two exchanges</returns>
        private (FunctionalExchange SystemExchange, FunctionalExchange LogicalExchange) AddRealizedFunctionalExchange()
        {
            var systemExchange = new FunctionalExchange
            {
                Id = "systemExchange",
                Name = "Reading",
                Source = AddOutput(this.systemSender, "systemOut"),
                Target = AddInput(this.systemReceiver, "systemIn"),
            };

            this.systemRoot.OwnedFunctionalExchanges.Add(systemExchange);

            var logicalExchange = new FunctionalExchange
            {
                Id = "logicalExchange",
                Name = "Precise reading",
                Source = AddOutput(this.logicalSender, "logicalOut"),
                Target = AddInput(this.logicalReceiver, "logicalIn"),
            };

            logicalExchange.OwnedFunctionalExchangeRealizations.Add(new FunctionalExchangeRealization { Id = "exchangeRealization", SourceElement = logicalExchange, TargetElement = systemExchange });
            this.logicalRoot.OwnedFunctionalExchanges.Add(logicalExchange);

            return (systemExchange, logicalExchange);
        }

        /// <summary>
        /// Adds a functional chain that involves a system function, and one that involves a logical function
        /// with an involvement that has a trace to the involvement of the first.
        /// </summary>
        /// <returns>the two involvements</returns>
        private (FunctionalChainInvolvementFunction SystemInvolvement, FunctionalChainInvolvementFunction LogicalInvolvement) AddRealizedInvolvement()
        {
            var systemInvolvement = new FunctionalChainInvolvementFunction { Id = "systemInvolvement", Involved = this.systemSender };
            var systemChain = new FunctionalChain { Id = "systemChain", Name = "Chain" };
            systemChain.OwnedFunctionalChainInvolvements.Add(systemInvolvement);
            this.systemRoot.OwnedFunctionalChains.Add(systemChain);

            var logicalInvolvement = new FunctionalChainInvolvementFunction { Id = "logicalInvolvement", Involved = this.logicalSender };
            var logicalChain = new FunctionalChain { Id = "logicalChain", Name = "Chain" };
            logicalChain.OwnedFunctionalChainInvolvements.Add(logicalInvolvement);
            this.logicalRoot.OwnedFunctionalChains.Add(logicalChain);

            this.Trace(logicalInvolvement, systemInvolvement);

            return (systemInvolvement, logicalInvolvement);
        }

        /// <summary>
        /// Adds an input port to the receiving function of each level; both carry the exchange item of the
        /// system analysis.
        /// </summary>
        /// <returns>the two ports</returns>
        private (FunctionInputPort SystemPort, FunctionInputPort LogicalPort) AddPortsThatShareAnItem()
        {
            var systemPort = AddInput(this.systemReceiver, "systemPort");
            systemPort.IncomingExchangeItems.Add(this.systemItem);

            var logicalPort = AddInput(this.logicalReceiver, "logicalPort");
            logicalPort.IncomingExchangeItems.Add(this.systemItem);

            return (systemPort, logicalPort);
        }

        /// <summary>
        /// Adds an operational analysis with a root operational activity.
        /// </summary>
        /// <returns>the root operational activity</returns>
        private OperationalActivity AddRootActivity()
        {
            var activity = new OperationalActivity { Id = "activity", Name = "Root Operational Activity" };
            var activities = new OperationalActivityPkg { Id = "activities" };
            activities.OwnedOperationalActivities.Add(activity);

            this.engineering.OwnedArchitectures.Add(new OperationalAnalysis { Id = "operational", Name = "Operational Analysis", OwnedFunctionPkg = activities });

            return activity;
        }
    }
}
