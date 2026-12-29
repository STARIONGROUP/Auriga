// ------------------------------------------------------------------------------------------------
// <copyright file="AllocationRulesTestFixture.cs" company="Starion Group S.A.">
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
    using Auriga.Model.Cs;
    using Auriga.Model.Fa;
    using Auriga.Model.Information;
    using Auriga.Model.Modellingcore;
    using Auriga.Model.Oa;
    using Auriga.Model.Pa;

    using NUnit.Framework;

    /// <summary>
    /// Tests the checks on what is allocated to a component, of the category
    /// <c>design/well-formedness/components</c>.
    /// </summary>
    [TestFixture]
    public class AllocationRulesTestFixture : ComponentsATestFixture
    {
        [Test]
        [Breaks("DWF_DC_02")]
        public void Verify_that_a_role_allocated_by_something_else_than_an_entity_breaks_DWF_DC_02()
        {
            var role = this.AddRole("Pilot");
            var other = this.AddRole("Captain");
            var allocation = new RoleAllocation { Id = "allocation", SourceElement = other, TargetElement = role };
            this.AddEntity("Crew").OwnedRoleAllocations.Add(allocation);

            var results = RuleRunner.Run("DWF_DC_02", this.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { role }));
                Assert.That(results[0].Message, Is.EqualTo("Role 'Pilot' is allocated by something that is not an entity."));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new IAurigaElement[] { allocation }));
            });
        }

        [Test]
        [Meets("DWF_DC_02")]
        public void Verify_that_a_role_allocated_by_an_entity_meets_DWF_DC_02()
        {
            var role = this.AddRole("Pilot");
            var entity = this.AddEntity("Crew");
            entity.OwnedRoleAllocations.Add(new RoleAllocation { Id = "allocation", SourceElement = entity, TargetElement = role });
            this.AddRole("Nobody");

            Assert.That(RuleRunner.Run("DWF_DC_02", this.Project), Is.Empty);
        }

        [Test]
        [Breaks("DWF_DC_11")]
        public void Verify_that_a_function_allocated_by_a_component_of_another_level_breaks_DWF_DC_11()
        {
            var function = this.AddLogicalFunction("Compute");
            var allocation = Allocate(this.AddPhysicalComponent("Software", PhysicalComponentNature.BEHAVIOR), function);

            var results = RuleRunner.Run("DWF_DC_11", this.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { function }));
                Assert.That(results[0].Message, Is.EqualTo("Logical Function 'Compute' is allocated by something that is not a component of its engineering level."));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new IAurigaElement[] { allocation }));
            });
        }

        [Test]
        [Meets("DWF_DC_11")]
        public void Verify_that_functions_allocated_by_components_of_their_level_meet_DWF_DC_11()
        {
            Allocate(this.AddLogicalComponent("A"), this.AddLogicalFunction("Compute"));
            Allocate(this.AddPhysicalComponent("Software", PhysicalComponentNature.BEHAVIOR), this.AddPhysicalFunction("Store"));
            this.AddLogicalFunction("Free");

            Assert.That(RuleRunner.Run("DWF_DC_11", this.Project), Is.Empty);
        }

        [Test]
        [Breaks("DWF_DC_12")]
        public void Verify_that_a_function_allocated_twice_breaks_DWF_DC_12()
        {
            var function = this.AddLogicalFunction("Compute");
            var first = Allocate(this.AddLogicalComponent("A"), function);
            var second = Allocate(this.AddLogicalComponent("B"), function);

            var results = RuleRunner.Run("DWF_DC_12", this.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { function }));
                Assert.That(results[0].Message, Is.EqualTo("Logical Function 'Compute' is allocated 2 times: a function is allocated to one component at most."));
                Assert.That(results[0].RelatedElements, Is.EquivalentTo(new IAurigaElement[] { first, second }));
            });
        }

        [Test]
        [Meets("DWF_DC_12")]
        public void Verify_that_a_function_allocated_once_or_not_at_all_meets_DWF_DC_12()
        {
            Allocate(this.AddLogicalComponent("A"), this.AddLogicalFunction("Compute"));

            Assert.That(RuleRunner.Run("DWF_DC_12", this.Project), Is.Empty);
        }

        [Test]
        [Breaks("DWF_DC_13")]
        public void Verify_that_a_component_exchange_that_allocates_a_functional_exchange_of_another_level_breaks_DWF_DC_13()
        {
            var exchange = this.AddExchange("Data");
            var foreign = new FunctionalExchange { Id = "foreign", Name = "Bytes" };
            this.PhysicalRoot.OwnedFunctionalExchanges.Add(foreign);
            AllocateExchange(exchange, foreign);
            AllocateExchange(exchange, this.AddLogicalFunctionalExchange("Values"));

            var results = RuleRunner.Run("DWF_DC_13", this.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { exchange }));
                Assert.That(results[0].Message, Is.EqualTo("Component Exchange 'Data' of Logical Architecture 'Logical Architecture' allocates Functional Exchange 'Bytes', which is of Physical Architecture 'Physical Architecture'."));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new IAurigaElement[] { foreign }));
            });
        }

        [Test]
        [Breaks("DWF_DC_13")]
        public void Verify_that_DWF_DC_13_reports_every_functional_exchange_of_another_level()
        {
            var exchange = this.AddExchange("Data");

            foreach (var name in new[] { "Bytes", "Bits" })
            {
                var foreign = new FunctionalExchange { Id = name, Name = name };
                this.PhysicalRoot.OwnedFunctionalExchanges.Add(foreign);
                AllocateExchange(exchange, foreign);
            }

            Assert.That(RuleRunner.Run("DWF_DC_13", this.Project), Has.Count.EqualTo(2));
        }

        [Test]
        [Meets("DWF_DC_13")]
        public void Verify_that_a_component_exchange_that_allocates_functional_exchanges_of_its_level_meets_DWF_DC_13()
        {
            AllocateExchange(this.AddExchange("Data"), this.AddLogicalFunctionalExchange("Values"));
            this.AddExchange("Empty");

            Assert.That(RuleRunner.Run("DWF_DC_13", this.Project), Is.Empty);
        }

        [Test]
        [Breaks("DWF_DC_14")]
        public void Verify_that_a_component_port_that_allocates_a_port_of_a_function_of_another_component_breaks_DWF_DC_14()
        {
            var component = this.AddLogicalComponent("A");
            var function = this.AddLogicalFunction("Compute");
            Allocate(this.AddLogicalComponent("B"), function);

            var port = AddComponentPort(component, "Out");
            var functionPort = AddFunctionPort(function, "Result");
            var allocation = AllocatePort(port, functionPort);

            var results = RuleRunner.Run("DWF_DC_14", this.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { port }));
                Assert.That(results[0].Message, Is.EqualTo("Component Port 'Out' allocates Function Output Port 'Result', but its component and the components below it do not allocate the function of that port."));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new IAurigaElement[] { allocation, functionPort }));
            });
        }

        [Test]
        [Breaks("DWF_DC_14")]
        public void Verify_that_a_component_port_that_allocates_something_else_than_a_function_port_breaks_DWF_DC_14()
        {
            var component = this.AddLogicalComponent("A");
            var port = AddComponentPort(component, "Out");
            AllocatePort(port, AddComponentPort(component, "Other"));

            var results = RuleRunner.Run("DWF_DC_14", this.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { port }));
                Assert.That(results[0].Message, Is.EqualTo("Component Port 'Out' allocates something that is not a port of a function."));
            });
        }

        [Test]
        [Meets("DWF_DC_14")]
        public void Verify_that_a_component_port_that_allocates_a_port_of_a_function_of_its_component_or_of_one_below_meets_DWF_DC_14()
        {
            var component = this.AddLogicalComponent("A");
            var own = this.AddLogicalFunction("Compute");
            Allocate(component, own);
            AllocatePort(AddComponentPort(component, "Out"), AddFunctionPort(own, "Result"));

            var below = this.AddLogicalFunction("Store");
            Allocate(this.AddLogicalComponent(this.AddLogicalComponent(component, "Inner"), "Innermost"), below);
            AllocatePort(AddComponentPort(component, "Deep"), AddFunctionPort(below, "Stored"));

            var node = this.AddPhysicalComponent("Node", PhysicalComponentNature.NODE);
            var software = this.AddPhysicalComponent("Software", PhysicalComponentNature.BEHAVIOR);
            Deploy(this.AddPhysicalPart(node), this.AddPhysicalPart(software));
            var deployed = this.AddPhysicalFunction("Run");
            Allocate(software, deployed);
            AllocatePort(AddComponentPort(node, "Through"), AddFunctionPort(deployed, "Ran"));

            AddComponentPort(component, "Unused");

            Assert.That(RuleRunner.Run("DWF_DC_14", this.Project), Is.Empty);
        }

        [Test]
        [Breaks("DWF_DC_15")]
        public void Verify_that_an_allocated_function_with_functions_below_it_breaks_DWF_DC_15()
        {
            Allocate(this.AddLogicalComponent("A"), this.LogicalRoot);
            this.AddLogicalFunction("Leaf");

            var results = RuleRunner.Run("DWF_DC_15", this.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { this.LogicalRoot }));
                Assert.That(results[0].Message, Is.EqualTo("Logical Function 'Root Logical Function' is allocated to a component, but it is not a leaf function."));
            });
        }

        [Test]
        [Meets("DWF_DC_15")]
        public void Verify_that_an_allocated_leaf_function_meets_DWF_DC_15()
        {
            Allocate(this.AddLogicalComponent("A"), this.AddLogicalFunction("Leaf"));

            Assert.That(RuleRunner.Run("DWF_DC_15", this.Project), Is.Empty);
        }

        /// <summary>
        /// Adds a role to the operational analysis.
        /// </summary>
        /// <param name="name">the name, which is the identifier as well</param>
        /// <returns>the role</returns>
        private Role AddRole(string name)
        {
            var role = new Role { Id = name, Name = name };
            this.Roles.OwnedRoles.Add(role);

            return role;
        }

        /// <summary>
        /// Adds an entity to the operational analysis.
        /// </summary>
        /// <param name="name">the name, which is the identifier as well</param>
        /// <returns>the entity</returns>
        private Entity AddEntity(string name)
        {
            var entity = new Entity { Id = name, Name = name };
            this.Entities.OwnedEntities.Add(entity);

            return entity;
        }

        /// <summary>
        /// Adds a component exchange to the logical architecture.
        /// </summary>
        /// <param name="name">the name, which is the identifier as well</param>
        /// <returns>the component exchange</returns>
        private ComponentExchange AddExchange(string name)
        {
            var exchange = new ComponentExchange { Id = name, Name = name };
            this.LogicalComponents.OwnedComponentExchanges.Add(exchange);

            return exchange;
        }

        /// <summary>
        /// Adds a functional exchange to the root function of the logical architecture.
        /// </summary>
        /// <param name="name">the name, which is the identifier as well</param>
        /// <returns>the functional exchange</returns>
        private FunctionalExchange AddLogicalFunctionalExchange(string name)
        {
            var exchange = new FunctionalExchange { Id = name, Name = name };
            this.LogicalRoot.OwnedFunctionalExchanges.Add(exchange);

            return exchange;
        }

        /// <summary>
        /// Allocates a functional exchange to a component exchange.
        /// </summary>
        /// <param name="exchange">the component exchange</param>
        /// <param name="functionalExchange">the functional exchange</param>
        private static void AllocateExchange(ComponentExchange exchange, FunctionalExchange functionalExchange)
        {
            exchange.OwnedComponentExchangeFunctionalExchangeAllocations.Add(new ComponentExchangeFunctionalExchangeAllocation
            {
                Id = $"allocation-{exchange.Id}-{functionalExchange.Id}",
                SourceElement = exchange,
                TargetElement = functionalExchange,
            });
        }

        /// <summary>
        /// Adds a component port to a component.
        /// </summary>
        /// <param name="component">the component</param>
        /// <param name="name">the name of the port</param>
        /// <returns>the component port</returns>
        private static ComponentPort AddComponentPort(IComponent component, string name)
        {
            var port = new ComponentPort { Id = $"port-{component.Id}-{name}", Name = name };
            component.OwnedFeatures.Add(port);

            return port;
        }

        /// <summary>
        /// Adds an output port to a function.
        /// </summary>
        /// <param name="function">the function</param>
        /// <param name="name">the name of the port</param>
        /// <returns>the function port</returns>
        private static FunctionOutputPort AddFunctionPort(IAbstractFunction function, string name)
        {
            var port = new FunctionOutputPort { Id = $"port-{function.Id}-{name}", Name = name };
            function.Outputs.Add(port);

            return port;
        }

        /// <summary>
        /// Lets a component port allocate another element.
        /// </summary>
        /// <param name="port">the component port</param>
        /// <param name="target">what it allocates</param>
        /// <returns>the allocation</returns>
        private static PortAllocation AllocatePort(ComponentPort port, ITraceableElement target)
        {
            var allocation = new PortAllocation { Id = $"allocation-{port.Id}-{target.Id}", SourceElement = port, TargetElement = target };
            port.OwnedPortAllocations.Add(allocation);

            return allocation;
        }
    }
}
