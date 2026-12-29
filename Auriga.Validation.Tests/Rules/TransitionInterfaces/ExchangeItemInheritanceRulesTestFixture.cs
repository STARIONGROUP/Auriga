// ------------------------------------------------------------------------------------------------
// <copyright file="ExchangeItemInheritanceRulesTestFixture.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Tests.Rules.TransitionInterfaces
{
    using System.Linq;

    using Auriga.Core;
    using Auriga.Model.Capellacommon;
    using Auriga.Model.Capellacore;
    using Auriga.Model.Information;
    using Auriga.Model.Modellingcore;

    using NUnit.Framework;

    /// <summary>
    /// Tests the checks of the category <c>transition/consistency/interfaces</c> on the elements of an
    /// exchange item that inherits from another. The model is a data package with a general and a specific
    /// exchange item, and a general and a specific class.
    /// </summary>
    [TestFixture]
    public class ExchangeItemInheritanceRulesTestFixture
    {
        private DataPkg data = null!;

        private ExchangeItem general = null!;

        private ExchangeItem specific = null!;

        private Class generalClass = null!;

        private Class specificClass = null!;

        [SetUp]
        public void SetUp()
        {
            this.generalClass = new Class { Id = "generalClass", Name = "Measurement" };
            this.specificClass = new Class { Id = "specificClass", Name = "Temperature" };
            this.general = new ExchangeItem { Id = "general", Name = "Reading" };
            this.specific = new ExchangeItem { Id = "specific", Name = "Temperature reading" };

            this.data = new DataPkg { Id = "data", Name = "Data" };
            this.data.OwnedClasses.Add(this.generalClass);
            this.data.OwnedClasses.Add(this.specificClass);
            this.data.OwnedExchangeItems.Add(this.general);
            this.data.OwnedExchangeItems.Add(this.specific);

            Inherit(this.specific, this.general);
        }

        [Test]
        [Breaks("TC_I_12")]
        public void Verify_that_an_element_whose_type_does_not_inherit_from_the_inherited_type_breaks_TC_I_12()
        {
            AddElement(this.general, "value", this.generalClass);
            AddElement(this.specific, "temperature", this.specificClass);

            var results = RuleRunner.Run("TC_I_12", this.data);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.specific }));
                Assert.That(results[0].Message, Is.EqualTo("The type of Exchange Item Element 'temperature' of Exchange Item 'Temperature reading' is Class 'Temperature', which is not Class 'Measurement', the type of the element of Exchange Item 'Reading', and does not inherit from it."));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new IAurigaElement[] { this.general }));
            });
        }

        [Test]
        [Breaks("TC_I_12")]
        public void Verify_that_an_element_whose_type_cannot_inherit_breaks_TC_I_12()
        {
            var timeEvent = new TimeEvent { Id = "event", Name = "Tick" };
            this.data.OwnedStateEvents.Add(timeEvent);
            AddElement(this.specific, "temperature", timeEvent);

            var results = RuleRunner.Run("TC_I_12", this.data);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.specific }));
                Assert.That(results[0].Message, Does.EndWith("is Time Event 'Tick', which cannot inherit from another type."));
            });
        }

        [Test]
        [Breaks("TC_I_12")]
        public void Verify_that_an_element_without_type_under_an_element_with_a_type_breaks_TC_I_12()
        {
            AddElement(this.general, "value", this.generalClass);
            AddElement(this.specific, "temperature", null);

            var results = RuleRunner.Run("TC_I_12", this.data);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.specific }));
                Assert.That(results[0].Message, Does.StartWith("Exchange Item Element 'temperature' of Exchange Item 'Temperature reading' has no type"));
            });
        }

        [Test]
        [Breaks("TC_I_12")]
        public void Verify_that_an_element_with_a_type_under_an_element_without_type_breaks_TC_I_12()
        {
            AddElement(this.general, "value", null);
            AddElement(this.specific, "temperature", this.specificClass);

            var results = RuleRunner.Run("TC_I_12", this.data);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.specific }));
                Assert.That(results[0].Message, Does.StartWith("Exchange Item Element 'value' of Exchange Item 'Reading' has no type"));
            });
        }

        [Test]
        [Meets("TC_I_12")]
        public void Verify_that_an_element_whose_type_is_or_inherits_from_the_inherited_type_meets_TC_I_12()
        {
            var middle = new Class { Id = "middle", Name = "Physical measurement" };
            this.data.OwnedClasses.Add(middle);
            Inherit(this.specificClass, middle);
            Inherit(middle, this.generalClass);

            AddElement(this.general, "value", this.generalClass);
            AddElement(this.specific, "temperature", this.specificClass);

            var same = new ExchangeItem { Id = "same", Name = "Same reading" };
            this.data.OwnedExchangeItems.Add(same);
            Inherit(same, this.general);
            AddElement(same, "value", this.generalClass);

            Assert.That(RuleRunner.Run("TC_I_12", this.data), Is.Empty);
        }

        [Test]
        [Meets("TC_I_12")]
        public void Verify_that_items_the_rule_does_not_compare_meet_TC_I_12()
        {
            AddElement(this.general, "value", this.generalClass);
            AddElement(this.specific, "temperature", this.specificClass).Kind = ElementKind.MEMBER;

            var two = new ExchangeItem { Id = "two", Name = "Two parents" };
            this.data.OwnedExchangeItems.Add(two);
            Inherit(two, this.general);
            Inherit(two, this.specific);
            AddElement(two, "other", this.specificClass);

            var alone = new ExchangeItem { Id = "alone", Name = "No parent" };
            this.data.OwnedExchangeItems.Add(alone);
            AddElement(alone, "other", null);

            Assert.That(RuleRunner.Run("TC_I_12", this.data), Is.Empty, "a member is not compared, nor an item with two generalizations or none");
        }

        [Test]
        [Meets("TC_I_12")]
        public void Verify_that_types_whose_generalizations_run_in_a_circle_are_not_reported_by_TC_I_12()
        {
            var other = new Class { Id = "other", Name = "Pressure" };
            this.data.OwnedClasses.Add(other);
            Inherit(this.specificClass, other);
            Inherit(other, this.specificClass);

            AddElement(this.general, "value", this.generalClass);
            AddElement(this.specific, "temperature", this.specificClass);

            Assert.That(RuleRunner.Run("TC_I_12", this.data), Is.Empty, "Capella cannot answer for such types");
        }

        [Test]
        [Breaks("TC_I_13")]
        public void Verify_that_an_item_without_element_under_an_item_with_an_element_breaks_TC_I_13()
        {
            AddElement(this.general, "value", this.generalClass);

            var results = RuleRunner.Run("TC_I_13", this.data);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.specific }));
                Assert.That(results[0].Message, Is.EqualTo("Exchange Item 'Temperature reading' does not have exactly one element, while Exchange Item 'Reading', which it inherits from, has Exchange Item Element 'value'."));
                Assert.That(results[0].Severity, Is.EqualTo(Severity.Warning));
            });
        }

        [Test]
        [Breaks("TC_I_13")]
        public void Verify_that_an_item_with_an_element_under_an_item_without_element_breaks_TC_I_13()
        {
            AddElement(this.specific, "temperature", this.specificClass);

            var results = RuleRunner.Run("TC_I_13", this.data);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.specific }));
                Assert.That(results[0].Message, Is.EqualTo("Exchange Item 'Reading' does not have exactly one element, while Exchange Item 'Temperature reading', which inherits from it, has Exchange Item Element 'temperature'."));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new IAurigaElement[] { this.general }));
            });
        }

        [Test]
        [Meets("TC_I_13")]
        public void Verify_that_items_that_both_have_an_element_or_neither_meet_TC_I_13()
        {
            AddElement(this.general, "value", this.generalClass);
            AddElement(this.specific, "temperature", this.specificClass);

            var bare = new ExchangeItem { Id = "bare", Name = "Bare" };
            var bareChild = new ExchangeItem { Id = "bareChild", Name = "Bare child" };
            this.data.OwnedExchangeItems.Add(bare);
            this.data.OwnedExchangeItems.Add(bareChild);
            Inherit(bareChild, bare);

            var member = new ExchangeItem { Id = "member", Name = "Member only" };
            this.data.OwnedExchangeItems.Add(member);
            Inherit(member, bare);
            AddElement(member, "field", this.generalClass).Kind = ElementKind.MEMBER;

            Assert.That(RuleRunner.Run("TC_I_13", this.data), Is.Empty);
        }

        [Test]
        [Breaks("TC_I_11")]
        public void Verify_that_an_item_with_a_mechanism_under_an_item_of_a_file_that_is_not_loaded_breaks_TC_I_11()
        {
            var child = this.AddItemUnderUnloaded("child", "Fast reading", "ExchangeItem");
            child.ExchangeMechanism = ExchangeMechanism.EVENT;

            var results = RuleRunner.Run("TC_I_11", this.data);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { child }));
                Assert.That(results[0].Message, Is.EqualTo("Exchange Item 'Fast reading' has the exchange mechanism EVENT, while it inherits from an exchange item in a file that is not loaded, whose exchange mechanism cannot be read."));
                Assert.That(results[0].RelatedElements, Is.Empty);
            });
        }

        [Test]
        [Meets("TC_I_11")]
        public void Verify_that_other_generalizations_into_a_file_that_is_not_loaded_meet_TC_I_11()
        {
            this.AddItemUnderUnloaded("unstated", "Unstated", "ExchangeItem");

            var odd = this.AddItemUnderUnloaded("odd", "Odd", "Class");
            odd.ExchangeMechanism = ExchangeMechanism.EVENT;
            InheritFromUnloaded(odd, "ExchangeItem");

            var dangling = new ExchangeItem { Id = "dangling", Name = "Dangling", ExchangeMechanism = ExchangeMechanism.EVENT };
            this.data.OwnedExchangeItems.Add(dangling);
            var generalization = new Generalization { Id = "dangling-nothing", Sub = dangling };
            generalization.SingleValueReferencePropertyIdentifiers[nameof(Generalization.Super)] = "nothing";
            dangling.OwnedGeneralizations.Add(generalization);

            Assert.That(RuleRunner.Run("TC_I_11", this.data), Is.Empty, "an item without mechanism has the mechanism of an item that is not loaded, Capella stops at a class, and an identifier that does not exist is no generalization");
        }

        [Test]
        [Breaks("TC_I_12")]
        public void Verify_that_a_type_that_cannot_inherit_under_an_item_of_a_file_that_is_not_loaded_breaks_TC_I_12()
        {
            var timeEvent = new TimeEvent { Id = "event", Name = "Tick" };
            this.data.OwnedStateEvents.Add(timeEvent);
            var child = this.AddItemUnderUnloaded("child", "Fast reading", "ExchangeItem");
            AddElement(child, "tick", timeEvent);

            var results = RuleRunner.Run("TC_I_12", this.data);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { child }));
                Assert.That(results[0].Message, Is.EqualTo("The type of Exchange Item Element 'tick' of Exchange Item 'Fast reading', which inherits from an exchange item in a file that is not loaded, is Time Event 'Tick', which cannot inherit from another type."));
                Assert.That(results[0].RelatedElements, Is.Empty);
            });
        }

        [Test]
        [Breaks("TC_I_12")]
        public void Verify_that_a_type_of_a_file_that_is_not_loaded_is_a_type_for_TC_I_12()
        {
            AddElement(this.general, "value", this.generalClass);
            PointToUnloaded(AddElement(this.specific, "temperature", null), nameof(ExchangeItemElement.AbstractType), "Class");

            var underUnloadedType = this.AddPair("a", null, this.specificClass);
            PointToUnloaded(underUnloadedType.Item1.OwnedElements[0], nameof(ExchangeItemElement.AbstractType), "Class");

            var untyped = this.AddPair("b", null, null);
            PointToUnloaded(untyped.Item1.OwnedElements[0], nameof(ExchangeItemElement.AbstractType), "Class");

            var typedByEvent = this.AddPair("c", this.generalClass, null);
            PointToUnloaded(typedByEvent.Item2.OwnedElements[0], nameof(ExchangeItemElement.AbstractType), "TimeEvent");

            var underUntyped = this.AddPair("d", null, null);
            PointToUnloaded(underUntyped.Item2.OwnedElements[0], nameof(ExchangeItemElement.AbstractType), "Class");

            var results = RuleRunner.Run("TC_I_12", this.data);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EquivalentTo(new[] { this.specific, underUnloadedType.Item2, untyped.Item2, typedByEvent.Item2, underUntyped.Item2 }));
                Assert.That(results.Single(result => result.Element == this.specific).Message, Is.EqualTo("The type of Exchange Item Element 'temperature' of Exchange Item 'Temperature reading' is a type (Class) in a file that is not loaded, which is not Class 'Measurement', the type of the element of Exchange Item 'Reading', and does not inherit from it."));
                Assert.That(results.Single(result => result.Element == underUnloadedType.Item2).Message, Does.Contain("is Class 'Temperature', which is not a type (Class) in a file that is not loaded, the type of the element of"));
                Assert.That(results.Single(result => result.Element == untyped.Item2).Message, Does.Contain("has no type; it has to be a type (Class) in a file that is not loaded"));
                Assert.That(results.Single(result => result.Element == typedByEvent.Item2).Message, Does.EndWith("is a type (TimeEvent) in a file that is not loaded, which cannot inherit from another type."));
                Assert.That(results.Single(result => result.Element == underUntyped.Item2).Message, Does.EndWith("has no type, while the element of Exchange Item 'd specific', which inherits from it, has one."));
            });
        }

        [Test]
        [Meets("TC_I_12")]
        public void Verify_that_what_Capella_does_not_report_about_files_that_are_not_loaded_meets_TC_I_12()
        {
            AddElement(this.AddItemUnderUnloaded("typed", "Typed", "ExchangeItem"), "value", this.specificClass);
            AddElement(this.AddItemUnderUnloaded("untyped", "Untyped", "ExchangeItem"), "value", null);

            var timeEvent = new TimeEvent { Id = "event", Name = "Tick" };
            this.data.OwnedStateEvents.Add(timeEvent);
            AddElement(this.AddItemUnderUnloaded("underClass", "Under a class", "Class"), "tick", timeEvent);

            var two = this.AddItemUnderUnloaded("two", "Two parents", "ExchangeItem");
            Inherit(two, this.general);
            AddElement(this.general, "value", this.generalClass);
            AddElement(two, "other", null);

            var other = new Class { Id = "other", Name = "Pressure" };
            this.data.OwnedClasses.Add(other);
            Inherit(this.specificClass, other);
            Inherit(other, this.specificClass);
            var circle = this.AddPair("circle", null, this.specificClass);
            PointToUnloaded(circle.Item1.OwnedElements[0], nameof(ExchangeItemElement.AbstractType), "Class");

            Assert.That(RuleRunner.Run("TC_I_12", this.data), Is.Empty, "an item that is not loaded has no element, Capella stops at a class, two generalizations are not compared, and Capella cannot answer for types in a circle");
        }

        [Test]
        [Breaks("TC_I_13")]
        public void Verify_that_an_item_with_an_element_under_an_item_of_a_file_that_is_not_loaded_breaks_TC_I_13()
        {
            var child = this.AddItemUnderUnloaded("child", "Fast reading", "ExchangeItem");
            AddElement(child, "value", this.generalClass);

            var results = RuleRunner.Run("TC_I_13", this.data);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { child }));
                Assert.That(results[0].Message, Is.EqualTo("Exchange Item 'Fast reading' has Exchange Item Element 'value' and inherits from an exchange item in a file that is not loaded, whose elements cannot be read."));
                Assert.That(results[0].RelatedElements, Is.Empty);
            });
        }

        [Test]
        [Meets("TC_I_13")]
        public void Verify_that_what_Capella_does_not_report_about_files_that_are_not_loaded_meets_TC_I_13()
        {
            this.AddItemUnderUnloaded("bare", "Bare", "ExchangeItem");
            AddElement(this.AddItemUnderUnloaded("member", "Member", "ExchangeItem"), "field", this.generalClass).Kind = ElementKind.MEMBER;
            AddElement(this.AddItemUnderUnloaded("underClass", "Under a class", "Class"), "value", this.generalClass);

            var two = this.AddItemUnderUnloaded("two", "Two parents", "ExchangeItem");
            Inherit(two, this.general);
            AddElement(two, "other", this.generalClass);

            Assert.That(RuleRunner.Run("TC_I_13", this.data), Is.Empty, "the generalization into the file that is not loaded counts as a second one");
        }

        /// <summary>
        /// Adds an exchange item that inherits from an element of a file that is not loaded.
        /// </summary>
        /// <param name="id">the identifier of the exchange item</param>
        /// <param name="name">its name</param>
        /// <param name="typeName">the name of the class the file gives for what it inherits from</param>
        /// <returns>the exchange item</returns>
        private ExchangeItem AddItemUnderUnloaded(string id, string name, string typeName)
        {
            var item = new ExchangeItem { Id = id, Name = name };
            this.data.OwnedExchangeItems.Add(item);
            InheritFromUnloaded(item, typeName);

            return item;
        }

        /// <summary>
        /// Adds an exchange item with an element and an exchange item with an element that inherits from it.
        /// </summary>
        /// <param name="prefix">the start of the identifiers and names of the two</param>
        /// <param name="generalType">the type of the element of the first, or <c>null</c></param>
        /// <param name="specificType">the type of the element of the second, or <c>null</c></param>
        /// <returns>the exchange item that is inherited from, and the one that inherits</returns>
        private (ExchangeItem, ExchangeItem) AddPair(string prefix, IAbstractType? generalType, IAbstractType? specificType)
        {
            var parent = new ExchangeItem { Id = $"{prefix}General", Name = $"{prefix} general" };
            var child = new ExchangeItem { Id = $"{prefix}Specific", Name = $"{prefix} specific" };
            this.data.OwnedExchangeItems.Add(parent);
            this.data.OwnedExchangeItems.Add(child);
            Inherit(child, parent);
            AddElement(parent, "value", generalType);
            AddElement(child, "value", specificType);

            return (parent, child);
        }

        /// <summary>
        /// Makes an element inherit from an element of a file that is not loaded: the generalization names
        /// nothing, and keeps the identifier and the class the file gives.
        /// </summary>
        /// <param name="specific">the element that inherits</param>
        /// <param name="typeName">the name of the class the file gives for what it inherits from</param>
        private static void InheritFromUnloaded(ExchangeItem specific, string typeName)
        {
            var generalization = new Generalization { Id = $"{specific.Id}-unloaded{specific.OwnedGeneralizations.Count}", Sub = specific };
            PointToUnloaded(generalization, nameof(Generalization.Super), typeName);
            specific.OwnedGeneralizations.Add(generalization);
        }

        /// <summary>
        /// Makes a reference of an element look like one that was read from a file and leads to an element
        /// of a file that is not loaded.
        /// </summary>
        /// <param name="owner">the element that has the reference</param>
        /// <param name="propertyName">the name of the reference property</param>
        /// <param name="typeName">the name of the class the file gives for the element</param>
        private static void PointToUnloaded(IAurigaElement owner, string propertyName, string typeName)
        {
            var identifier = $"other.capellafragment#{owner.Id} {typeName}";

            owner.SingleValueReferencePropertyIdentifiers[propertyName] = identifier;
            owner.ReferenceTypes[identifier] = new ReferenceType("information", "http://www.polarsys.org/capella/core/information/7.0.0", typeName);
        }

        /// <summary>
        /// Adds an element to an exchange item.
        /// </summary>
        /// <param name="item">the exchange item</param>
        /// <param name="name">the name of the element</param>
        /// <param name="type">the type of the element, or <c>null</c></param>
        /// <returns>the element</returns>
        private static ExchangeItemElement AddElement(ExchangeItem item, string name, IAbstractType? type)
        {
            var element = new ExchangeItemElement { Id = $"{item.Id}-{name}", Name = name, AbstractType = type! };
            item.OwnedElements.Add(element);

            return element;
        }

        /// <summary>
        /// Makes an element inherit from another.
        /// </summary>
        /// <param name="specific">the element that inherits</param>
        /// <param name="general">the element it inherits from</param>
        private static void Inherit(IGeneralizableElement specific, IGeneralizableElement general)
        {
            specific.OwnedGeneralizations.Add(new Generalization { Id = $"{specific.Id}-{general.Id}", Sub = specific, Super = general });
        }
    }
}
