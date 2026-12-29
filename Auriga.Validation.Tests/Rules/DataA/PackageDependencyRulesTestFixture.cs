// ------------------------------------------------------------------------------------------------
// <copyright file="PackageDependencyRulesTestFixture.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Tests.Rules.DataA
{
    using System.Linq;

    using Auriga.Core;
    using Auriga.Model.Capellamodeller;
    using Auriga.Model.Cs;
    using Auriga.Model.Information;
    using Auriga.Model.La;

    using NUnit.Framework;

    /// <summary>
    /// Tests the check of the dependencies between packages of the category
    /// <c>design/well-formedness/data</c>. The model of the set-up has a logical architecture with a package
    /// of data that has two sub packages, each with a class, and a package of interfaces.
    /// </summary>
    [TestFixture]
    public class PackageDependencyRulesTestFixture
    {
        private SystemEngineering model = null!;

        private LogicalArchitecture architecture = null!;

        private DataPkg data = null!;

        private DataPkg first = null!;

        private DataPkg second = null!;

        private InterfacePkg interfaces = null!;

        private Class one = null!;

        private Class two = null!;

        [SetUp]
        public void SetUp()
        {
            this.one = new Class { Id = "one", Name = "One" };
            this.two = new Class { Id = "two", Name = "Two" };

            this.first = new DataPkg { Id = "first", Name = "First" };
            this.first.OwnedClasses.Add(this.one);
            this.second = new DataPkg { Id = "second", Name = "Second" };
            this.second.OwnedClasses.Add(this.two);

            this.data = new DataPkg { Id = "data", Name = "Data" };
            this.data.OwnedDataPkgs.Add(this.first);
            this.data.OwnedDataPkgs.Add(this.second);

            this.interfaces = new InterfacePkg { Id = "interfaces", Name = "Interfaces" };

            this.architecture = new LogicalArchitecture { Id = "architecture", Name = "Logical Architecture", OwnedDataPkg = this.data, OwnedInterfacePkg = this.interfaces };

            this.model = new SystemEngineering { Id = "model", Name = "Model" };
            this.model.OwnedArchitectures.Add(this.architecture);
        }

        [Test]
        [Breaks("DWF_D_25")]
        public void Verify_that_two_packages_that_use_each_other_break_DWF_D_25_once_on_the_model()
        {
            AddProperty(this.one, this.two);
            AddProperty(this.two, this.one);

            var results = RuleRunner.Run("DWF_D_25", this.model);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.model }));
                Assert.That(results[0].Message, Is.EqualTo("These packages depend on each other in a cycle: Data Pkg 'First', Data Pkg 'Second'."));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new[] { this.first, this.second }));
                Assert.That(results[0].Severity, Is.EqualTo(Severity.Error));
            });
        }

        [Test]
        [Breaks("DWF_D_25")]
        public void Verify_that_a_cycle_in_an_architecture_without_a_model_breaks_DWF_D_25_on_the_architecture()
        {
            this.model.OwnedArchitectures.Remove(this.architecture);

            AddProperty(this.one, this.two);
            this.two.OwnedGeneralizations.Add(new Auriga.Model.Capellacore.Generalization { Id = "generalization", Sub = this.two, Super = this.one });

            Assert.That(RuleRunner.Run("DWF_D_25", this.architecture).Select(result => result.Element), Is.EqualTo(new[] { this.architecture }));
        }

        [Test]
        [Breaks("DWF_D_25")]
        public void Verify_that_a_package_of_data_and_one_of_interfaces_that_use_each_other_break_DWF_D_25()
        {
            // the interface carries an exchange item with an element of a class of the data
            var item = new ExchangeItem { Id = "item", Name = "Item" };
            item.OwnedElements.Add(new ExchangeItemElement { Id = "element", Name = "element", AbstractType = this.one });
            this.interfaces.OwnedExchangeItems.Add(item);

            var carrier = new Interface { Id = "interface", Name = "Carrier" };
            carrier.OwnedExchangeItemAllocations.Add(new ExchangeItemAllocation { Id = "allocation", AllocatedItem = item });
            this.interfaces.OwnedInterfaces.Add(carrier);

            // the data has an exchange item with an element whose type is the interface
            var back = new ExchangeItem { Id = "back", Name = "Back" };
            back.OwnedElements.Add(new ExchangeItemElement { Id = "back element", Name = "element", AbstractType = carrier });
            this.first.OwnedExchangeItems.Add(back);

            var results = RuleRunner.Run("DWF_D_25", this.model);

            Assert.Multiple(() =>
            {
                Assert.That(results, Has.Count.EqualTo(1));
                Assert.That(results[0].RelatedElements, Is.EquivalentTo(new IAurigaElement[] { this.first, this.interfaces }));
            });
        }

        [Test]
        [Breaks("DWF_D_25")]
        public void Verify_that_a_cycle_breaks_DWF_D_25_on_the_part_of_the_model_that_is_validated()
        {
            AddProperty(this.one, this.two);
            AddProperty(this.two, this.one);

            var onArchitecture = RuleRunner.Run("DWF_D_25", this.architecture);
            var onPackage = RuleRunner.Run("DWF_D_25", this.second);
            var onBoth = RuleRunner.Validator.Validate(new IAurigaElement[] { this.second, this.architecture }).Results.Where(result => result.Rule.Id == "DWF_D_25").ToList();

            Assert.Multiple(() =>
            {
                Assert.That(onArchitecture.Select(result => result.Element), Is.EqualTo(new[] { this.architecture }), "the architecture is validated without its model");
                Assert.That(onPackage.Select(result => result.Element), Is.EqualTo(new[] { this.second }), "the package is validated without its architecture");
                Assert.That(onPackage[0].RelatedElements, Is.EquivalentTo(new[] { this.first, this.second }), "the other packages of the architecture are looked at");
                Assert.That(onBoth.Select(result => result.Element), Is.EqualTo(new[] { this.architecture }), "a package inside a validated architecture is checked with it");
            });
        }

        [Test]
        [Meets("DWF_D_25")]
        public void Verify_that_packages_that_depend_on_each_other_in_one_direction_meet_DWF_D_25()
        {
            AddProperty(this.one, this.two);
            AddProperty(this.one, this.one);

            var inner = new DataPkg { Id = "inner", Name = "Inner" };
            var three = new Class { Id = "three", Name = "Three" };
            inner.OwnedClasses.Add(three);
            this.first.OwnedDataPkgs.Add(inner);

            // a package and one it contains use each other, which is no dependency
            AddProperty(this.one, three);
            AddProperty(three, this.one);

            Assert.That(RuleRunner.Run("DWF_D_25", this.model), Is.Empty);
        }

        /// <summary>
        /// Gives a class a property with another class as its type.
        /// </summary>
        private static void AddProperty(Class owner, Class type)
        {
            owner.OwnedFeatures.Add(new Property { Id = $"{owner.Id}.{type.Id}", Name = type.Id, AbstractType = type });
        }
    }
}
