// ------------------------------------------------------------------------------------------------
// <copyright file="NameRulesTestFixture.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Tests.Rules.IntegrityA
{
    using System.Collections.Generic;
    using System.Linq;

    using Auriga.Core;
    using Auriga.Model.Capellacommon;
    using Auriga.Model.Cs;
    using Auriga.Model.Fa;
    using Auriga.Model.Information;
    using Auriga.Model.Information.Datatype;
    using Auriga.Model.Information.Datavalue;
    using Auriga.Model.La;
    using Auriga.Model.Modellingcore;
    using Auriga.Model.Pa;

    using NUnit.Framework;

    /// <summary>
    /// Tests the checks of the category <c>integrity</c> on the names of elements. Each rule has a test with a
    /// model that breaks it, and one with a model the rule applies to and that meets it.
    /// </summary>
    [TestFixture]
    public class NameRulesTestFixture
    {
        private IntegrityAModel model = null!;

        [SetUp]
        public void SetUp()
        {
            this.model = new IntegrityAModel();
        }

        [Test]
        [Breaks("I_01")]
        public void Verify_that_an_association_with_an_empty_name_breaks_I_01()
        {
            var empty = new Association { Id = "empty", Name = string.Empty };
            var literal = new Association { Id = "literal", Name = "NULL" };
            this.model.Data.OwnedAssociations.Add(empty);
            this.model.Data.OwnedAssociations.Add(literal);

            var results = RuleRunner.Run("I_01", this.model.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new IAurigaElement[] { empty, literal }));
                Assert.That(results[0].Message, Is.EqualTo("The association has an empty name."));
                Assert.That(results[0].Severity, Is.EqualTo(Severity.Warning));
            });
        }

        [Test]
        [Meets("I_01")]
        public void Verify_that_an_association_with_a_name_or_without_a_name_attribute_meets_I_01()
        {
            this.model.Data.OwnedAssociations.Add(new Association { Id = "named", Name = "owns" });
            this.model.Data.OwnedAssociations.Add(new Association { Id = "unset" });

            Assert.That(RuleRunner.Run("I_01", this.model.Project), Is.Empty);
        }

        [Test]
        [Breaks("I_02")]
        public void Verify_that_a_class_and_an_exchange_item_with_one_name_break_I_02()
        {
            var first = new Class { Id = "class", Name = "Position" };
            var second = new ExchangeItem { Id = "item", Name = "POSITION" };
            this.model.Data.OwnedClasses.Add(first);
            this.model.Data.OwnedExchangeItems.Add(second);
            this.model.Data.OwnedDataValues.Add(new LiteralNumericValue { Id = "value", Name = string.Empty });
            this.model.Data.OwnedDataTypes.Add(new Enumeration { Id = "enumeration", Name = string.Empty });

            var results = RuleRunner.Run("I_02", this.model.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.model.Data }));
                Assert.That(results[0].Message, Does.StartWith("Data Pkg 'Data' holds elements of different kinds with the name '"));
                Assert.That(results[0].RelatedElements, Is.EquivalentTo(new IAurigaElement[] { first, second }));
            });
        }

        [Test]
        [Meets("I_02")]
        public void Verify_that_elements_of_one_kind_with_one_name_meet_I_02()
        {
            this.model.Data.OwnedClasses.Add(new Class { Id = "one", Name = "Position" });
            this.model.Data.OwnedClasses.Add(new Class { Id = "two", Name = "Position" });
            this.model.Data.OwnedExchangeItems.Add(new ExchangeItem { Id = "item", Name = "Speed" });

            Assert.That(RuleRunner.Run("I_02", this.model.Project), Is.Empty);
        }

        [Test]
        [Meets("I_02")]
        public void Verify_that_elements_without_a_name_are_passed_over_by_I_02()
        {
            this.model.Data.OwnedClasses.Add(new Class { Id = "class", Name = "Position" });
            this.model.Data.OwnedAssociations.Add(new Association { Id = "association" });
            this.model.Data.OwnedAssociations.Add(new Association { Id = "association-2" });
            this.model.Data.OwnedExchangeItems.Add(new ExchangeItem { Id = "item", Name = "Position" });

            var withValue = new DataPkg { Id = "with-value", Name = "Values" };
            withValue.OwnedClasses.Add(new Class { Id = "class-2", Name = "Position" });
            withValue.OwnedExchangeItems.Add(new ExchangeItem { Id = "item-2", Name = "Position" });
            withValue.OwnedDataValues.Add(new LiteralNumericValue { Id = "value-2" });
            this.model.LogicalArchitecture.OwnedDataPkg = withValue;

            // Capella's check fails on both packages; the elements that have a name are still compared
            Assert.That(RuleRunner.Run("I_02", this.model.Project).Select(result => result.Element), Is.EquivalentTo(new[] { this.model.Data, withValue }));
        }

        [Test]
        [Breaks("I_08")]
        public void Verify_that_two_elements_of_one_class_with_one_name_break_I_08()
        {
            this.model.AddLogicalComponent("Pump");
            var second = this.model.AddLogicalComponent("PUMP");
            var third = this.model.AddLogicalComponent("pump");

            var results = RuleRunner.Run("I_08", this.model.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.model.LogicalComponents, this.model.LogicalComponents }));
                Assert.That(results.Select(result => result.RelatedElements.Single()), Is.EqualTo(new[] { second, third }));
                Assert.That(results[0].Message, Is.EqualTo("Logical Component Pkg 'Structure' holds more than one Logical Component 'PUMP'."));
            });
        }

        [Test]
        [Breaks("I_08")]
        public void Verify_that_exchange_items_with_one_name_and_the_same_types_break_I_08()
        {
            var type = new Class { Id = "type", Name = "Position" };
            this.model.Data.OwnedClasses.Add(type);
            this.model.Data.OwnedExchangeItems.Add(NewExchangeItem("first", "Report", type));
            var second = NewExchangeItem("second", "report", type);
            this.model.Data.OwnedExchangeItems.Add(second);
            this.model.Data.OwnedExchangeItems.Add(NewExchangeItem("third", "Report", (IAbstractType?)null));
            this.model.Data.OwnedExchangeItems.Add(NewExchangeItem("fourth", "Report"));

            var results = RuleRunner.Run("I_08", this.model.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.model.Data }));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new[] { second }));
            });
        }

        [Test]
        [Meets("I_08")]
        public void Verify_that_what_I_08_leaves_out_meets_it()
        {
            // different classes, exchanges, associations, data values, elements without a name
            this.model.AddLogicalComponent("Pump");
            this.model.LogicalComponents.OwnedParts.Add(new Part { Id = "part", Name = "Pump" });
            var source = this.model.AddLogicalFunction("Measure");
            var target = this.model.AddLogicalFunction("Show");
            this.model.AddFunctionalExchange("first", "value", source, target);
            this.model.AddFunctionalExchange("second", "value", source, target);
            this.model.Data.OwnedAssociations.Add(new Association { Id = "a1", Name = "owns" });
            this.model.Data.OwnedAssociations.Add(new Association { Id = "a2", Name = "owns" });
            this.model.Data.OwnedDataValues.Add(new LiteralNumericValue { Id = "v1", Name = "zero" });
            this.model.Data.OwnedDataValues.Add(new LiteralNumericValue { Id = "v2", Name = "zero" });
            this.model.Data.OwnedClasses.Add(new Class { Id = "c1" });
            this.model.Data.OwnedClasses.Add(new Class { Id = "c2" });

            // Capella never compares the names of physical components and of state machines
            this.model.PhysicalSystem.OwnedPhysicalComponents.Add(new PhysicalComponent { Id = "p1", Name = "Board" });
            this.model.PhysicalSystem.OwnedPhysicalComponents.Add(new PhysicalComponent { Id = "p2", Name = "Board" });
            this.model.LogicalSystem.OwnedStateMachines.Add(new StateMachine { Id = "s1", Name = "Modes" });
            this.model.LogicalSystem.OwnedStateMachines.Add(new StateMachine { Id = "s2", Name = "Modes" });

            Assert.That(RuleRunner.Run("I_08", this.model.Project), Is.Empty);
        }

        [Test]
        [Breaks("I_09")]
        public void Verify_that_functional_exchanges_with_one_name_between_the_same_functions_break_I_09()
        {
            var source = this.model.AddLogicalFunction("Measure");
            var target = this.model.AddLogicalFunction("Show");
            var first = this.model.AddFunctionalExchange("first", "value", source, target);
            var second = this.model.AddFunctionalExchange("second", "value", source, target);
            this.model.AddFunctionalExchange("third", "VALUE", source, target);
            this.model.AddFunctionalExchange("back", "value", target, source);

            var results = RuleRunner.Run("I_09", this.model.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.model.LogicalFunction }));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new[] { first, second }));
                Assert.That(results[0].Message, Is.EqualTo("Logical Function 'Root Logical Function' holds more than one Functional Exchange 'value' between the same ends."));
            });
        }

        [Test]
        [Breaks("I_09")]
        public void Verify_that_exchanges_without_ports_between_related_functions_break_I_09()
        {
            var source = this.model.AddLogicalFunction("Measure");
            var inner = new LogicalFunction { Id = "inner", Name = "Sample" };
            source.OwnedFunctions.Add(inner);
            var target = this.model.AddLogicalFunction("Show");
            this.model.AddFunctionalExchange("first", "value", source, target, false);
            this.model.AddFunctionalExchange("second", "value", inner, target, false);

            Assert.That(RuleRunner.Run("I_09", this.model.Project).Select(result => result.Element), Is.EqualTo(new[] { this.model.LogicalFunction }));
        }

        [Test]
        [Breaks("I_09")]
        public void Verify_that_component_exchanges_and_physical_links_between_the_same_components_break_I_09()
        {
            var source = this.model.AddLogicalComponent("Sensor");
            var target = this.model.AddLogicalComponent("Display");
            this.model.AddComponentExchange("first", "data", source, target);
            this.model.AddComponentExchange("second", "data", source, target);
            this.model.AddComponentExchange("other", "data", target, source);

            var board = new PhysicalComponent { Id = "board", Name = "Board" };
            var screen = new PhysicalComponent { Id = "screen", Name = "Screen" };
            this.model.PhysicalSystem.OwnedPhysicalComponents.Add(board);
            this.model.PhysicalSystem.OwnedPhysicalComponents.Add(screen);
            this.model.PhysicalSystem.OwnedPhysicalLinks.Add(NewPhysicalLink("cable-1", "cable", board, screen));
            this.model.PhysicalSystem.OwnedPhysicalLinks.Add(NewPhysicalLink("cable-2", "cable", board, screen));
            this.model.PhysicalSystem.OwnedPhysicalLinks.Add(NewPhysicalLink("cable-3", "wire", board, screen));

            var results = RuleRunner.Run("I_09", this.model.Project);

            Assert.That(results.Select(result => result.Element), Is.EqualTo(new IAurigaElement[] { this.model.LogicalComponents, this.model.PhysicalSystem }));
        }

        [Test]
        [Meets("I_09")]
        public void Verify_that_exchanges_with_one_name_between_different_ends_meet_I_09()
        {
            var source = this.model.AddLogicalFunction("Measure");
            var target = this.model.AddLogicalFunction("Show");
            var other = this.model.AddLogicalFunction("Store");
            this.model.AddFunctionalExchange("first", "value", source, target);
            this.model.AddFunctionalExchange("second", "value", source, other);
            this.model.AddFunctionalExchange("third", "other value", source, target);

            Assert.That(RuleRunner.Run("I_09", this.model.Project), Is.Empty);
        }

        [Test]
        [Meets("I_09")]
        public void Verify_that_nothing_is_reported_for_I_09_where_the_check_of_Capella_fails()
        {
            var source = this.model.AddLogicalFunction("Measure");
            var target = this.model.AddLogicalFunction("Show");
            this.model.AddFunctionalExchange("first", "value", source, target);
            this.model.AddFunctionalExchange("second", "value", source, target);
            this.model.AddFunctionalExchange("third", "value", source, target).Target = null;

            Assert.That(RuleRunner.Run("I_09", this.model.Project), Is.Empty);
        }

        [Test]
        [Breaks("I_09")]
        public void Verify_that_functional_exchanges_with_ports_in_a_file_that_is_not_loaded_break_I_09()
        {
            var source = this.model.AddLogicalFunction("Measure");
            var target = this.model.AddLogicalFunction("Show");
            var first = this.model.AddFunctionalExchange("first", "value", source, target);
            var second = this.model.AddFunctionalExchange("second", "value", source, target);

            // Capella keeps an element without a container for each of the two ports, and takes two ends without a container as the same
            first.Target = null;
            PointToUnloadedFile(first, "Target", "other.capella#in-1", "fa", "FunctionInputPort");
            second.Target = null;
            PointToUnloadedFile(second, "Target", "other.capella#in-2", "fa", "FunctionInputPort");

            var results = RuleRunner.Run("I_09", this.model.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.model.LogicalFunction }));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new[] { first, second }));
            });
        }

        [Test]
        [Breaks("I_09")]
        public void Verify_that_exchanges_between_the_same_elements_of_a_file_that_is_not_loaded_break_I_09()
        {
            var first = this.model.AddFunctionalExchange("first", "value", this.model.AddLogicalFunction("Measure"), this.model.AddLogicalFunction("Show"), false);
            var second = this.model.AddFunctionalExchange("second", "value", this.model.AddLogicalFunction("Store"), this.model.AddLogicalFunction("Print"), false);

            foreach (var exchange in new[] { first, second })
            {
                exchange.Source = null;
                exchange.Target = null;
                PointToUnloadedFile(exchange, "Source", "other.capella#from", "la", "LogicalFunction");
                PointToUnloadedFile(exchange, "Target", "other.capella#to", "la", "LogicalFunction");
            }

            var data = this.model.AddComponentExchange("data-1", "data", this.model.AddLogicalComponent("Sensor"), this.model.AddLogicalComponent("Display"));
            var more = this.model.AddComponentExchange("data-2", "data", this.model.AddLogicalComponent("Store"), this.model.AddLogicalComponent("Printer"));

            foreach (var exchange in new[] { data, more })
            {
                exchange.Source = null;
                exchange.Target = null;
                PointToUnloadedFile(exchange, "Source", "other.capella#part-1", "cs", "Part");
                PointToUnloadedFile(exchange, "Target", "other.capella#part-2", "cs", "Part");
            }

            Assert.That(RuleRunner.Run("I_09", this.model.Project).Select(result => result.Element), Is.EqualTo(new IAurigaElement[] { this.model.LogicalFunction, this.model.LogicalComponents }));
        }

        [Test]
        [Breaks("I_09")]
        public void Verify_that_component_exchanges_and_physical_links_with_ports_in_a_file_that_is_not_loaded_break_I_09()
        {
            var source = this.model.AddLogicalComponent("Sensor");
            var target = this.model.AddLogicalComponent("Display");
            var first = this.model.AddComponentExchange("first", "data", source, target);
            var second = this.model.AddComponentExchange("second", "data", source, target);
            first.Target = null;
            PointToUnloadedFile(first, "Target", "other.capella#in-1", "fa", "ComponentPort");
            second.Target = null;
            PointToUnloadedFile(second, "Target", "other.capella#in-2", "fa", "ComponentPort");

            var board = new PhysicalComponent { Id = "board", Name = "Board" };
            var screen = new PhysicalComponent { Id = "screen", Name = "Screen" };
            this.model.PhysicalSystem.OwnedPhysicalComponents.Add(board);
            this.model.PhysicalSystem.OwnedPhysicalComponents.Add(screen);
            this.model.PhysicalSystem.OwnedPhysicalLinks.Add(NewPhysicalLinkFromUnloadedPort("cable-1", "cable", screen));
            this.model.PhysicalSystem.OwnedPhysicalLinks.Add(NewPhysicalLinkFromUnloadedPort("cable-2", "cable", screen));

            Assert.That(RuleRunner.Run("I_09", this.model.Project).Select(result => result.Element), Is.EqualTo(new IAurigaElement[] { this.model.LogicalComponents, this.model.PhysicalSystem }));
        }

        [Test]
        [Meets("I_09")]
        public void Verify_that_exchanges_between_different_elements_of_a_file_that_is_not_loaded_meet_I_09()
        {
            var first = this.model.AddFunctionalExchange("first", "value", this.model.AddLogicalFunction("Measure"), this.model.AddLogicalFunction("Show"), false);
            var second = this.model.AddFunctionalExchange("second", "value", this.model.AddLogicalFunction("Store"), this.model.AddLogicalFunction("Print"), false);
            var third = this.model.AddFunctionalExchange("third", "value", this.model.AddLogicalFunction("Read"), this.model.AddLogicalFunction("Write"), false);

            foreach (var exchange in new[] { first, second })
            {
                exchange.Source = null;
                exchange.Target = null;
                PointToUnloadedFile(exchange, "Source", "other.capella#from", "la", "LogicalFunction");
                PointToUnloadedFile(exchange, "Target", "other.capella#to-" + exchange.Id, "la", "LogicalFunction");
            }

            // an element that is not loaded is not on one line with a loaded one either
            third.Target = null;
            PointToUnloadedFile(third, "Target", "other.capella#to-first", "la", "LogicalFunction");

            Assert.That(RuleRunner.Run("I_09", this.model.Project), Is.Empty);
        }

        [Test]
        [Meets("I_09")]
        public void Verify_that_nothing_is_reported_for_I_09_where_one_of_two_ports_is_in_a_file_that_is_not_loaded()
        {
            var source = this.model.AddLogicalFunction("Measure");
            var target = this.model.AddLogicalFunction("Show");
            var first = this.model.AddFunctionalExchange("first", "value", source, target);
            this.model.AddFunctionalExchange("second", "value", source, target);
            this.model.AddFunctionalExchange("third", "value", source, target);

            // Capella's check fails where it asks the container of the port that is not loaded for its content
            first.Target = null;
            PointToUnloadedFile(first, "Target", "other.capella#in", "fa", "FunctionInputPort");

            Assert.That(RuleRunner.Run("I_09", this.model.Project), Is.Empty);
        }

        [Test]
        [Meets("I_09")]
        public void Verify_that_a_reference_to_a_missing_element_of_the_same_file_counts_as_no_end_for_I_09()
        {
            var source = this.model.AddLogicalFunction("Measure");
            var target = this.model.AddLogicalFunction("Show");
            var first = this.model.AddFunctionalExchange("first", "value", source, target);
            var second = this.model.AddFunctionalExchange("second", "value", source, target);

            foreach (var exchange in new[] { first, second })
            {
                exchange.Target = null;
                exchange.SingleValueReferencePropertyIdentifiers["Target"] = "#missing";
            }

            Assert.That(RuleRunner.Run("I_09", this.model.Project), Is.Empty);
        }

        [Test]
        [Breaks("I_10")]
        public void Verify_that_an_element_without_a_name_breaks_I_10()
        {
            var unset = new LogicalComponent { Id = "unset" };
            var empty = new LogicalComponent { Id = "empty", Name = string.Empty };
            var literal = new LogicalComponent { Id = "literal", Name = "null" };
            this.model.LogicalComponents.OwnedLogicalComponents.Add(unset);
            this.model.LogicalComponents.OwnedLogicalComponents.Add(empty);
            this.model.LogicalComponents.OwnedLogicalComponents.Add(literal);
            var item = new ExchangeItem { Id = "item" };
            this.model.Data.OwnedExchangeItems.Add(item);

            var results = RuleRunner.Run("I_10", this.model.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EquivalentTo(new IAurigaElement[] { unset, empty, literal, item }));
                Assert.That(results.Select(result => result.Message), Does.Contain("The Logical Component has no name."));
            });
        }

        [Test]
        [Meets("I_10")]
        public void Verify_that_the_elements_that_need_no_name_meet_I_10()
        {
            var association = new Association { Id = "association" };
            association.OwnedMembers.Add(new Property { Id = "end" });
            this.model.Data.OwnedAssociations.Add(association);
            this.model.Data.OwnedDataValues.Add(new LiteralNumericValue { Id = "value" });

            var source = this.model.AddLogicalFunction("Measure");
            var target = this.model.AddLogicalFunction("Show");
            this.model.AddFunctionalExchange("exchange", "value", source, target).Name = null!;

            Assert.That(RuleRunner.Run("I_10", this.model.Project), Is.Empty);
        }

        [Test]
        [Breaks("I_19")]
        public void Verify_that_two_elements_with_one_name_break_I_19()
        {
            var first = this.model.AddLogicalComponent("Pump");
            var second = this.model.AddLogicalComponent("PUMP");
            var package = new LogicalComponentPkg { Id = "package", Name = "pump" };
            this.model.LogicalComponents.OwnedLogicalComponentPkgs.Add(package);

            var results = RuleRunner.Run("I_19", this.model.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.model.LogicalComponents }));
                Assert.That(results[0].RelatedElements, Is.EquivalentTo(new IAurigaElement[] { first, second, package }));
                Assert.That(results[0].Message, Does.StartWith("Logical Component Pkg 'Structure' holds 3 elements with the same name: "));
                Assert.That(results[0].Severity, Is.EqualTo(Severity.Error));
            });
        }

        [Test]
        [Breaks("I_19")]
        public void Verify_that_exchange_items_with_one_name_and_types_of_the_same_classes_break_I_19()
        {
            var position = new Class { Id = "position", Name = "Position" };
            var speed = new Class { Id = "speed", Name = "Speed" };
            var state = new Enumeration { Id = "state", Name = "State" };
            this.model.Data.OwnedClasses.Add(position);
            this.model.Data.OwnedClasses.Add(speed);
            this.model.Data.OwnedDataTypes.Add(state);

            var first = NewExchangeItem("first", "Report", position);
            var second = NewExchangeItem("second", "REPORT", speed);
            this.model.Data.OwnedExchangeItems.Add(first);
            this.model.Data.OwnedExchangeItems.Add(second);
            this.model.Data.OwnedExchangeItems.Add(NewExchangeItem("third", "Report", state));
            this.model.Data.OwnedExchangeItems.Add(NewExchangeItem("fourth", "Report"));

            var unloaded = NewExchangeItem("fifth", "Report", (IAbstractType?)null);
            IntegrityAModel.PointToUnloadedFile(unloaded.OwnedElements[0], nameof(IAbstractTypedElement.AbstractType), "information", "Union");
            this.model.Data.OwnedExchangeItems.Add(unloaded);

            var results = RuleRunner.Run("I_19", this.model.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.model.Data }));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new[] { first, second }));
            });
        }

        [Test]
        [Breaks("I_19")]
        public void Verify_that_physical_components_with_exactly_one_name_break_I_19()
        {
            var first = new PhysicalComponent { Id = "p1", Name = "Board" };
            var second = new PhysicalComponent { Id = "p2", Name = "Board" };
            this.model.PhysicalSystem.OwnedPhysicalComponents.Add(first);
            this.model.PhysicalSystem.OwnedPhysicalComponents.Add(second);
            this.model.PhysicalSystem.OwnedPhysicalComponents.Add(new PhysicalComponent { Id = "p3", Name = "BOARD" });

            // a physical component is not compared with the other namespaces
            this.model.PhysicalSystem.OwnedPhysicalComponentPkgs.Add(new PhysicalComponentPkg { Id = "package", Name = "Board" });

            var results = RuleRunner.Run("I_19", this.model.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Single().RelatedElements, Is.EqualTo(new[] { first, second }));
                Assert.That(results.Single().Message, Is.EqualTo("Physical Component 'Physical System' holds 2 elements with the same name: Physical Component 'Board', Physical Component 'Board'."));
            });
        }

        [Test]
        [Meets("I_19")]
        public void Verify_that_what_I_19_leaves_out_meets_it()
        {
            // different classes that are not namespaces, exchanges, associations, data values, no name
            this.model.LogicalSystem.OwnedFeatures.Add(new ComponentPort { Id = "port", Name = "data" });
            this.model.LogicalSystem.OwnedStateMachines.Add(new StateMachine { Id = "machine", Name = "data" });
            var source = this.model.AddLogicalFunction("Measure");
            var target = this.model.AddLogicalFunction("Show");
            this.model.AddFunctionalExchange("first", "value", source, target);
            this.model.AddFunctionalExchange("second", "value", source, target);
            this.model.Data.OwnedAssociations.Add(new Association { Id = "a1", Name = "owns" });
            this.model.Data.OwnedAssociations.Add(new Association { Id = "a2", Name = "owns" });
            this.model.Data.OwnedDataValues.Add(new LiteralNumericValue { Id = "v1", Name = "zero" });
            this.model.Data.OwnedDataValues.Add(new LiteralNumericValue { Id = "v2", Name = "zero" });
            this.model.Data.OwnedClasses.Add(new Class { Id = "c1" });
            this.model.Data.OwnedClasses.Add(new Class { Id = "c2" });
            this.model.Data.OwnedClasses.Add(new Class { Id = "c3", Name = "null" });
            this.model.Data.OwnedClasses.Add(new Class { Id = "c4", Name = "NULL" });

            Assert.That(RuleRunner.Run("I_19", this.model.Project), Is.Empty);
        }

        /// <summary>
        /// Makes an exchange item with an element for each type.
        /// </summary>
        /// <param name="id">the identifier</param>
        /// <param name="name">the name</param>
        /// <param name="types">the types of the elements; <c>null</c> for an element without a type</param>
        /// <returns>the exchange item</returns>
        private static ExchangeItem NewExchangeItem(string id, string name, params IAbstractType?[] types)
        {
            var item = new ExchangeItem { Id = id, Name = name };

            for (var position = 0; position < types.Length; position++)
            {
                item.OwnedElements.Add(new ExchangeItemElement { Id = $"{id}-{position}", Name = "element", AbstractType = types[position]! });
            }

            return item;
        }

        /// <summary>
        /// Makes a physical link between new ports of two components.
        /// </summary>
        /// <param name="id">the identifier</param>
        /// <param name="name">the name</param>
        /// <param name="source">the component the link leaves</param>
        /// <param name="target">the component the link arrives at</param>
        /// <returns>the link</returns>
        private static PhysicalLink NewPhysicalLink(string id, string name, PhysicalComponent source, PhysicalComponent target)
        {
            var first = new PhysicalPort { Id = id + "-1", Name = id + "-1" };
            source.OwnedFeatures.Add(first);
            var second = new PhysicalPort { Id = id + "-2", Name = id + "-2" };
            target.OwnedFeatures.Add(second);

            var link = new PhysicalLink { Id = id, Name = name };
            link.LinkEnds.Add(first);
            link.LinkEnds.Add(second);

            return link;
        }

        /// <summary>
        /// Creates a physical link from a physical port in a file that is not loaded to a new port of a
        /// component, as it is after reading: the port that is not loaded is not in the list of ends.
        /// </summary>
        /// <param name="id">the identifier of the link</param>
        /// <param name="name">the name of the link</param>
        /// <param name="target">the component the link arrives at</param>
        /// <returns>the link</returns>
        private static PhysicalLink NewPhysicalLinkFromUnloadedPort(string id, string name, PhysicalComponent target)
        {
            var port = new PhysicalPort { Id = id + "-2", Name = id + "-2" };
            target.OwnedFeatures.Add(port);

            var unloaded = "other.capella#" + id + "-1";
            var link = new PhysicalLink { Id = id, Name = name };
            link.LinkEnds.Add(port);
            link.MultiValueReferencePropertyIdentifiers["LinkEnds"] = new List<string> { unloaded, port.Id };
            link.ResolvedReferences.Add(new ResolvedReference("LinkEnds", port.Id, port));
            link.ReferenceTypes[unloaded] = new ReferenceType("cs", "http://www.polarsys.org/capella/core/cs/7.0.0", "PhysicalPort");

            return link;
        }

        /// <summary>
        /// Makes a reference of an element look like one that was read from a file and leads to an element of
        /// a file that is not loaded.
        /// </summary>
        /// <param name="owner">the element that has the reference</param>
        /// <param name="propertyName">the name of the reference property</param>
        /// <param name="identifier">the identifier of the element, with the file it is in</param>
        /// <param name="prefix">the prefix of the namespace of the type</param>
        /// <param name="typeName">the name of the class the file gives for the target</param>
        private static void PointToUnloadedFile(IAurigaElement owner, string propertyName, string identifier, string prefix, string typeName)
        {
            owner.SingleValueReferencePropertyIdentifiers[propertyName] = identifier;
            owner.ReferenceTypes[identifier] = new ReferenceType(prefix, "http://www.polarsys.org/capella/core/" + prefix + "/7.0.0", typeName);
        }
    }
}
