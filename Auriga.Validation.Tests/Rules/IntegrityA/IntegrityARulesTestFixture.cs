// ------------------------------------------------------------------------------------------------
// <copyright file="IntegrityARulesTestFixture.cs" company="Starion Group S.A.">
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
    using Auriga.Model.Cs;
    using Auriga.Model.Ctx;
    using Auriga.Model.Fa;
    using Auriga.Model.La;
    using Auriga.Model.Libraries;
    using Auriga.Model.Modellingcore;
    using Auriga.Model.Pa;

    using NUnit.Framework;

    /// <summary>
    /// Tests the checks of the category <c>integrity</c> on realizations and on the model as a whole. Each
    /// rule has a test with a model that breaks it, and one with a model the rule applies to and that meets
    /// it.
    /// </summary>
    [TestFixture]
    public class IntegrityARulesTestFixture
    {
        /// <summary>
        /// The names of the characters that Capella replaces in a description before it reads it as XML.
        /// </summary>
        private const string NamedCharactersOfCapella = "quot amp apos lt gt nbsp iexcl cent pound curren yen brvbar sect uml copy ordf laquo not shy reg macr deg plusmn sup2 sup3 acute micro para middot cedil sup1 ordm raquo frac14 frac12 frac34 iquest Agrave Aacute Acirc Atilde Auml Aring AElig Ccedil Egrave Eacute Ecirc Euml Igrave Iacute Icirc Iuml ETH Ntilde Ograve Oacute Ocirc Otilde Ouml times Oslash Ugrave Uacute Ucirc Uuml Yacute THORN szlig agrave aacute acirc atilde auml aring aelig ccedil egrave eacute ecirc euml igrave iacute icirc iuml eth ntilde ograve oacute ocirc otilde ouml divide oslash ugrave uacute ucirc uuml yacute thorn yuml OElig oelig Scaron scaron Yuml fnof circ tilde Alpha Beta Gamma Delta Epsilon Zeta Eta Theta Iota Kappa Lambda Mu Nu Xi Omicron Pi Rho Sigma Tau Upsilon Phi Chi Psi Omega alpha beta gamma delta epsilon zeta eta theta iota kappa lambda mu nu xi omicron pi rho sigmaf sigma tau upsilon phi chi psi omega thetasym upsih piv ensp emsp thinsp zwnj zwj lrm rlm ndash mdash lsquo rsquo sbquo ldquo rdquo bdquo dagger Dagger bull hellip permil prime Prime lsaquo rsaquo oline frasl euro image weierp real trade alefsym larr uarr rarr darr harr crarr lArr uArr rArr dArr hArr forall part exist empty nabla isin notin ni prod sum minus lowast radic prop infin ang and or cap cup int there4 sim cong asymp ne equiv le ge sub sup nsub sube supe oplus otimes perp sdot vellip lceil rceil lfloor rfloor lang rang loz spades clubs hearts diams";

        private static readonly string[] MessagesOfRealizations =
        {
            "A component realization of Logical Component 'Pump' has no target.",
            "A component realization of Logical Component 'Pump' has a target that is not of the class SystemComponent.",
        };

        private static readonly string[] MessagesOfInterfaces =
        {
            "Logical Component 'Logical System' uses Interface 'Commands' more than once.",
            "Logical Component 'Logical System' implements Interface 'Status' more than once.",
        };

        private static readonly string[] MessagesOfPorts =
        {
            "Component Exchange 'both' goes from an input port to an output port.",
            "Component Exchange 'from input' starts at Component Port 'from-input-out', which is an input port.",
            "Component Exchange 'to output' arrives at Component Port 'to-output-in', which is an output port.",
            "Component Exchange 'delegation' is a delegation between an input port and an output port.",
        };

        private IntegrityAModel model = null!;

        [SetUp]
        public void SetUp()
        {
            this.model = new IntegrityAModel();
        }

        [Test]
        [Breaks("I_03")]
        public void Verify_that_a_library_that_is_not_there_breaks_I_03()
        {
            var reference = this.AddLibraryReference();
            IntegrityAModel.PointToUnloadedFile(reference, nameof(ILibraryReference.Library), "libraries", "ModelInformation");

            var results = RuleRunner.Run("I_03", this.model.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.model.Engineering }));
                Assert.That(results[0].Message, Is.EqualTo("The project refers to a library that is not there: other.capella#missing."));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new[] { reference }));
            });
        }

        [Test]
        [Meets("I_03")]
        public void Verify_that_a_library_that_is_there_meets_I_03()
        {
            this.AddLibraryReference().Library = new ModelInformation { Id = "library" };
            this.AddLibraryReference();

            Assert.That(RuleRunner.Run("I_03", this.model.Project), Is.Empty);
        }

        [Test]
        [Breaks("I_05")]
        public void Verify_that_a_component_realization_to_the_wrong_level_breaks_I_05()
        {
            var component = this.model.AddLogicalComponent("Pump");
            component.OwnedComponentRealizations.Add(new ComponentRealization { Id = "r1", SourceElement = component, TargetElement = this.model.Entity });

            var results = RuleRunner.Run("I_05", this.model.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { component, component }));
                Assert.That(results[0].Message, Is.EqualTo("A component realization of Logical Component 'Pump' has a target that is not of the class SystemComponent."));
                Assert.That(results[1].Message, Is.EqualTo("A component realization of Logical Component 'Pump' has a target of the class Entity, which only an element of the class SystemComponent realizes."));
            });
        }

        [Test]
        [Breaks("I_05")]
        public void Verify_that_a_component_realization_without_a_target_or_to_an_unloaded_element_of_the_wrong_class_breaks_I_05()
        {
            var component = this.model.AddLogicalComponent("Pump");
            component.OwnedComponentRealizations.Add(new ComponentRealization { Id = "r1", SourceElement = component });

            var unloaded = new ComponentRealization { Id = "r2", SourceElement = component };
            IntegrityAModel.PointToUnloadedFile(unloaded, nameof(IAbstractTrace.TargetElement), "pa", "PhysicalComponent");
            component.OwnedComponentRealizations.Add(unloaded);

            var results = RuleRunner.Run("I_05", this.model.Project);

            Assert.That(
                results.Select(result => result.Message),
                Is.EqualTo(MessagesOfRealizations));
        }

        [Test]
        [Meets("I_05")]
        public void Verify_that_a_component_realization_to_the_level_above_meets_I_05()
        {
            var component = this.model.AddLogicalComponent("Pump");
            component.OwnedComponentRealizations.Add(new ComponentRealization { Id = "r1", SourceElement = component, TargetElement = this.model.System });

            var unloaded = new ComponentRealization { Id = "r2", SourceElement = component };
            IntegrityAModel.PointToUnloadedFile(unloaded, nameof(IAbstractTrace.TargetElement), "ctx", "SystemComponent");
            component.OwnedComponentRealizations.Add(unloaded);

            // the system of an architecture is not checked
            this.model.LogicalSystem.OwnedComponentRealizations.Add(new ComponentRealization { Id = "r3", SourceElement = this.model.LogicalSystem, TargetElement = this.model.Entity });

            Assert.That(RuleRunner.Run("I_05", this.model.Project), Is.Empty);
        }

        [Test]
        [Breaks("I_12")]
        public void Verify_that_a_function_realized_by_a_function_of_the_wrong_level_breaks_I_12()
        {
            this.Realize(this.model.SystemFunction, this.model.LogicalFunction, "r1");
            this.Realize(this.model.SystemFunction, this.model.LogicalFunction, "r2");
            this.Realize(this.model.LogicalFunction, this.model.PhysicalFunction, "r3");

            var results = RuleRunner.Run("I_12", this.model.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new IAurigaElement[] { this.model.LogicalFunction, this.model.PhysicalFunction }));
                Assert.That(results[0].Message, Is.EqualTo("Logical Function 'Root Logical Function' is realized by an element that is not a function of the next engineering level."));
                Assert.That(results[0].Severity, Is.EqualTo(Severity.Error));
            });
        }

        [Test]
        [Meets("I_12")]
        public void Verify_that_a_function_realized_by_the_function_of_the_next_level_meets_I_12()
        {
            this.Realize(this.model.SystemFunction, this.model.Activity, "r1");
            this.Realize(this.model.LogicalFunction, this.model.SystemFunction, "r2");
            this.Realize(this.model.PhysicalFunction, this.model.LogicalFunction, "r3");

            var unloaded = new FunctionRealization { Id = "r4", TargetElement = this.model.LogicalFunction };
            IntegrityAModel.PointToUnloadedFile(unloaded, nameof(IAbstractTrace.SourceElement), "pa", "PhysicalFunction");
            this.model.PhysicalFunction.OwnedFunctionRealizations.Add(unloaded);

            Assert.That(RuleRunner.Run("I_12", this.model.Project), Is.Empty);
        }

        [Test]
        [Breaks("I_14")]
        public void Verify_that_a_functional_exchange_realized_by_something_else_breaks_I_14()
        {
            var exchange = this.AddExchange("exchange");
            exchange.OwnedFunctionalExchangeRealizations.Add(new FunctionalExchangeRealization { Id = "r1", SourceElement = this.model.LogicalFunction, TargetElement = exchange });

            var results = RuleRunner.Run("I_14", this.model.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { exchange }));
                Assert.That(results[0].Message, Is.EqualTo("Functional Exchange 'exchange' is realized by an element that is not a functional exchange."));
            });
        }

        [Test]
        [Meets("I_14")]
        public void Verify_that_a_functional_exchange_realized_by_a_functional_exchange_meets_I_14()
        {
            var exchange = this.AddExchange("exchange");
            var realizing = this.AddExchange("realizing");
            realizing.OwnedFunctionalExchangeRealizations.Add(new FunctionalExchangeRealization { Id = "r1", SourceElement = realizing, TargetElement = exchange });
            realizing.OwnedFunctionalExchangeRealizations.Add(new FunctionalExchangeRealization { Id = "r2", TargetElement = exchange });

            Assert.That(RuleRunner.Run("I_14", this.model.Project), Is.Empty);
        }

        [Test]
        [Breaks("I_15")]
        public void Verify_that_a_functional_exchange_allocated_by_something_else_breaks_I_15()
        {
            var exchange = this.AddExchange("exchange");
            var other = this.AddExchange("other");
            other.OwnedFunctionalExchangeRealizations.Clear();
            this.model.LogicalSystem.OwnedComponentExchanges.Add(new ComponentExchange { Id = "holder", Name = "holder" });
            this.model.LogicalSystem.OwnedComponentExchanges[0].OwnedComponentExchangeFunctionalExchangeAllocations.Add(
                new ComponentExchangeFunctionalExchangeAllocation { Id = "a1", SourceElement = other, TargetElement = exchange });
            this.model.LogicalSystem.OwnedComponentExchanges[0].OwnedComponentExchangeFunctionalExchangeAllocations.Add(
                new ComponentExchangeFunctionalExchangeAllocation { Id = "a2", TargetElement = other });

            var results = RuleRunner.Run("I_15", this.model.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EquivalentTo(new[] { exchange, other }));
                Assert.That(results.Select(result => result.Message), Does.Contain("Functional Exchange 'exchange' is allocated by an element that is not a component exchange."));
            });
        }

        [Test]
        [Meets("I_15")]
        public void Verify_that_a_functional_exchange_allocated_by_a_component_exchange_meets_I_15()
        {
            var exchange = this.AddExchange("exchange");
            var componentExchange = new ComponentExchange { Id = "component-exchange", Name = "data" };
            this.model.LogicalSystem.OwnedComponentExchanges.Add(componentExchange);
            componentExchange.OwnedComponentExchangeFunctionalExchangeAllocations.Add(
                new ComponentExchangeFunctionalExchangeAllocation { Id = "a1", SourceElement = componentExchange, TargetElement = exchange });

            Assert.That(RuleRunner.Run("I_15", this.model.Project), Is.Empty);
        }

        [Test]
        [Breaks("I_16")]
        public void Verify_that_an_interface_used_or_implemented_twice_breaks_I_16()
        {
            var used = this.AddInterface("Commands");
            var implemented = this.AddInterface("Status");
            var component = this.model.LogicalSystem;
            component.OwnedInterfaceUses.Add(new InterfaceUse { Id = "u1", UsedInterface = used });
            component.OwnedInterfaceUses.Add(new InterfaceUse { Id = "u2", UsedInterface = used });
            component.OwnedInterfaceUses.Add(new InterfaceUse { Id = "u3", UsedInterface = used });
            component.OwnedInterfaceImplementations.Add(new InterfaceImplementation { Id = "i1", ImplementedInterface = implemented });
            component.OwnedInterfaceImplementations.Add(new InterfaceImplementation { Id = "i2", ImplementedInterface = implemented });

            var results = RuleRunner.Run("I_16", this.model.Project);

            Assert.That(
                results.Select(result => result.Message),
                Is.EqualTo(MessagesOfInterfaces));
        }

        [Test]
        [Meets("I_16")]
        public void Verify_that_an_interface_used_once_and_implemented_once_meets_I_16()
        {
            var one = this.AddInterface("Commands");
            var other = this.AddInterface("Status");
            var component = this.model.LogicalSystem;
            component.OwnedInterfaceUses.Add(new InterfaceUse { Id = "u1", UsedInterface = one });
            component.OwnedInterfaceUses.Add(new InterfaceUse { Id = "u2", UsedInterface = other });
            component.OwnedInterfaceUses.Add(new InterfaceUse { Id = "u3" });
            component.OwnedInterfaceUses.Add(new InterfaceUse { Id = "u4" });
            component.OwnedInterfaceImplementations.Add(new InterfaceImplementation { Id = "i1", ImplementedInterface = one });

            Assert.That(RuleRunner.Run("I_16", this.model.Project), Is.Empty);
        }

        [Test]
        [Breaks("I_17")]
        public void Verify_that_a_component_package_without_a_part_of_the_system_breaks_I_17()
        {
            this.model.LogicalComponents.OwnedParts.Clear();
            this.model.System.Actor = true;

            var results = RuleRunner.Run("I_17", this.model.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new IAurigaElement[] { this.model.SystemComponents, this.model.LogicalComponents }));
                Assert.That(results[0].Message, Is.EqualTo("System Analysis 'System Analysis' has no system, so System Component Pkg 'Structure' holds no part of it."));
                Assert.That(results[1].Message, Is.EqualTo("Logical Component Pkg 'Structure' holds no part of Logical Component 'Logical System'."));
            });
        }

        [Test]
        [Meets("I_17")]
        public void Verify_that_a_component_package_with_a_part_of_the_system_meets_I_17()
        {
            // only the package of the architecture itself is checked, and not that of the operational analysis
            this.model.LogicalComponents.OwnedLogicalComponentPkgs.Add(new LogicalComponentPkg { Id = "inner", Name = "Inner" });

            Assert.That(RuleRunner.Run("I_17", this.model.Project), Is.Empty);
        }

        [Test]
        [Breaks("I_20")]
        public void Verify_that_ports_against_the_direction_of_the_exchange_break_I_20()
        {
            var source = this.model.AddLogicalComponent("Sensor");
            var target = this.model.AddLogicalComponent("Display");

            var both = this.model.AddComponentExchange("both", "both", source, target);
            ((ComponentPort)both.Source).Orientation = OrientationPortKind.IN;
            ((ComponentPort)both.Target).Orientation = OrientationPortKind.OUT;

            var fromInput = this.model.AddComponentExchange("from-input", "from input", source, target);
            ((ComponentPort)fromInput.Source).Orientation = OrientationPortKind.IN;

            var toOutput = this.model.AddComponentExchange("to-output", "to output", source, target);
            ((ComponentPort)toOutput.Target).Orientation = OrientationPortKind.OUT;

            var delegation = this.model.AddComponentExchange("delegation", "delegation", source, target);
            delegation.Kind = ComponentExchangeKind.DELEGATION;

            var results = RuleRunner.Run("I_20", this.model.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { both, fromInput, toOutput, delegation }));
                Assert.That(
                    results.Select(result => result.Message),
                    Is.EqualTo(MessagesOfPorts));
                Assert.That(results[0].Severity, Is.EqualTo(Severity.Warning));
            });
        }

        [Test]
        [Meets("I_20")]
        public void Verify_that_ports_in_the_direction_of_the_exchange_meet_I_20()
        {
            var source = this.model.AddLogicalComponent("Sensor");
            var target = this.model.AddLogicalComponent("Display");
            this.model.AddComponentExchange("flow", "flow", source, target);

            var both = this.model.AddComponentExchange("both", "both", source, target);
            ((ComponentPort)both.Source).Orientation = OrientationPortKind.INOUT;
            ((ComponentPort)both.Target).Orientation = OrientationPortKind.INOUT;

            var delegation = this.model.AddComponentExchange("delegation", "delegation", source, target);
            delegation.Kind = ComponentExchangeKind.DELEGATION;
            ((ComponentPort)delegation.Source).Orientation = OrientationPortKind.IN;

            this.model.LogicalComponents.OwnedComponentExchanges.Add(new ComponentExchange { Id = "loose", Name = "loose" });

            Assert.That(RuleRunner.Run("I_20", this.model.Project), Is.Empty);
        }

        [Test]
        [Breaks("I_21")]
        public void Verify_that_one_identifier_in_two_files_breaks_I_21()
        {
            var first = this.model.AddLogicalComponent("Pump");
            first.Id = "same";
            first.SourceDocument = "fragments/pump.capellafragment";
            var second = this.model.AddLogicalComponent("Valve");
            second.Id = "same";

            var results = RuleRunner.Run("I_21", this.model.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { second }));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new[] { first }));
                Assert.That(results[0].Message, Is.EqualTo("Logical Component 'Valve' has the identifier 'same', and so has Logical Component 'Pump' in another file."));
            });
        }

        [Test]
        [Meets("I_21")]
        public void Verify_that_one_identifier_twice_in_one_file_meets_I_21()
        {
            this.model.AddLogicalComponent("Pump").Id = "same";
            this.model.AddLogicalComponent("Valve").Id = "same";

            Assert.That(RuleRunner.Run("I_21", this.model.Project), Is.Empty);
        }

        [Test]
        [Breaks("I_24")]
        public void Verify_that_an_operational_analysis_realized_by_another_architecture_breaks_I_24()
        {
            this.model.SystemAnalysis.OwnedOperationalAnalysisRealizations.Add(
                new OperationalAnalysisRealization { Id = "r1", SourceElement = this.model.LogicalArchitecture, TargetElement = this.model.OperationalAnalysis });

            var results = RuleRunner.Run("I_24", this.model.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.model.OperationalAnalysis }));
                Assert.That(results[0].Message, Is.EqualTo("Operational Analysis 'Operational Analysis' is realized by an element that is not a system analysis."));
            });
        }

        [Test]
        [Meets("I_24")]
        public void Verify_that_an_operational_analysis_realized_by_the_system_analysis_meets_I_24()
        {
            this.model.SystemAnalysis.OwnedOperationalAnalysisRealizations.Add(
                new OperationalAnalysisRealization { Id = "r1", SourceElement = this.model.SystemAnalysis, TargetElement = this.model.OperationalAnalysis });

            Assert.That(RuleRunner.Run("I_24", this.model.Project), Is.Empty);
        }

        [TestCase("<p>not closed")]
        [TestCase("fish & chips")]
        [TestCase("<p>an &unknown; character</p>")]
        [TestCase("<p a=1>an attribute without quotes</p>")]
        [TestCase("<a href=\"page?a=1&b;\">an unknown character in an attribute</a>")]
        [Breaks("I_25")]
        public void Verify_that_a_description_that_is_not_well_formed_breaks_I_25(string description)
        {
            this.model.LogicalSystem.Description = description;

            var results = RuleRunner.Run("I_25", this.model.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.model.LogicalSystem }));
                Assert.That(results[0].Message, Does.StartWith("The description of Logical Component 'Logical System' is not well-formed: "));
                Assert.That(results[0].Severity, Is.EqualTo(Severity.Warning));
            });
        }

        [Test]
        [Meets("I_25")]
        public void Verify_that_every_named_character_that_Capella_knows_meets_I_25()
        {
            var reported = new List<string>();

            foreach (var name in NamedCharactersOfCapella.Split(' '))
            {
                this.model.LogicalSystem.Description = $"<p>one &{name}; two</p>";

                if (RuleRunner.Run("I_25", this.model.Project).Count > 0)
                {
                    reported.Add(name);
                }
            }

            Assert.Multiple(() =>
            {
                Assert.That(NamedCharactersOfCapella.Split(' '), Has.Length.EqualTo(254));
                Assert.That(reported, Is.Empty, "named characters that Capella replaces and that are reported here");
            });
        }

        [TestCase("")]
        [TestCase("plain text")]
        [TestCase("<p>one&nbsp;two &eacute;&euro; &amp; &lt;three&gt; &#160;</p><br/><p>more</p>")]
        [TestCase("<p><o:p>a prefix without a namespace</o:p></p>")]
        [TestCase("<a href=\"page?a=1&amp;b=2&nbsp;\" title='t'>attributes</a>")]
        [Meets("I_25")]
        public void Verify_that_a_well_formed_description_meets_I_25(string description)
        {
            this.model.LogicalSystem.Description = description;

            Assert.That(RuleRunner.Run("I_25", this.model.Project), Is.Empty);
        }

        /// <summary>
        /// Adds a reference to a library to the project.
        /// </summary>
        /// <returns>the reference</returns>
        private LibraryReference AddLibraryReference()
        {
            var information = this.model.Project.OwnedExtensions.OfType<ModelInformation>().FirstOrDefault();

            if (information == null)
            {
                information = new ModelInformation { Id = "information" };
                this.model.Project.OwnedExtensions.Add(information);
            }

            var reference = new LibraryReference { Id = $"reference-{information.OwnedReferences.Count}" };
            information.OwnedReferences.Add(reference);

            return reference;
        }

        /// <summary>
        /// Adds a function realization from a function to another.
        /// </summary>
        /// <param name="source">the realizing function, which owns the realization</param>
        /// <param name="target">the realized function</param>
        /// <param name="id">the identifier of the realization</param>
        private void Realize(IAbstractFunction source, IAbstractFunction target, string id)
        {
            source.OwnedFunctionRealizations.Add(new FunctionRealization { Id = id, SourceElement = source, TargetElement = target });
        }

        /// <summary>
        /// Adds a functional exchange between two new functions of the logical architecture.
        /// </summary>
        /// <param name="id">the identifier, which is the name as well</param>
        /// <returns>the exchange</returns>
        private FunctionalExchange AddExchange(string id)
        {
            return this.model.AddFunctionalExchange(id, id, this.model.AddLogicalFunction(id + "-source"), this.model.AddLogicalFunction(id + "-target"));
        }

        /// <summary>
        /// Adds an interface to the logical architecture.
        /// </summary>
        /// <param name="name">the name, which is the identifier as well</param>
        /// <returns>the interface</returns>
        private Interface AddInterface(string name)
        {
            this.model.LogicalArchitecture.OwnedInterfacePkg ??= new InterfacePkg { Id = "interfaces", Name = "Interfaces" };

            var added = new Interface { Id = name, Name = name };
            this.model.LogicalArchitecture.OwnedInterfacePkg.OwnedInterfaces.Add(added);

            return added;
        }
    }
}
