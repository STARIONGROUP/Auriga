// ------------------------------------------------------------------------------------------------
// <copyright file="UnloadedReferenceRulesTestFixture.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Tests.Rules.ComponentsA
{
    using System.Collections.Generic;
    using System.Linq;

    using Auriga.Core;
    using Auriga.Model.Capellacore;
    using Auriga.Model.Cs;
    using Auriga.Model.Fa;
    using Auriga.Model.Information;
    using Auriga.Model.La;
    using Auriga.Model.Modellingcore;
    using Auriga.Model.Oa;
    using Auriga.Model.Pa;

    using NUnit.Framework;

    /// <summary>
    /// Tests of the first half of the category <c>design/well-formedness/components</c> on references into
    /// a file that is not loaded. Capella keeps an empty element of the class the model names for such a
    /// reference, and its checks see that element.
    /// </summary>
    [TestFixture]
    public class UnloadedReferenceRulesTestFixture : ComponentsATestFixture
    {
        [Test]
        [Meets("DWF_DC_08")]
        public void Verify_that_a_part_with_a_type_in_a_file_that_is_not_loaded_meets_DWF_DC_08()
        {
            var part = AddPart(this.AddLogicalComponent("A"), null, "Unit");
            PointToUnloaded(part, nameof(IAbstractTypedElement.AbstractType), "la", "LogicalComponent");

            Assert.That(RuleRunner.Run("DWF_DC_08", this.Project), Is.Empty);
        }

        [Test]
        [Breaks("DWF_DC_08")]
        public void Verify_that_a_part_with_a_type_that_does_not_exist_in_its_own_file_breaks_DWF_DC_08()
        {
            var part = AddPart(this.AddLogicalComponent("A"), null, "Unit");
            part.SingleValueReferencePropertyIdentifiers[nameof(IAbstractTypedElement.AbstractType)] = "#missing";

            Assert.That(RuleRunner.Run("DWF_DC_08", this.Project).Select(result => result.Element), Is.EqualTo(new[] { part }));
        }

        [Test]
        [Breaks("DWF_DC_05")]
        public void Verify_that_a_part_typed_by_a_component_in_a_file_that_is_not_loaded_breaks_DWF_DC_05()
        {
            var part = AddPart(this.AddLogicalComponent("A"), null, "Unit");
            PointToUnloaded(part, nameof(IAbstractTypedElement.AbstractType), "la", "LogicalComponent");

            var results = RuleRunner.Run("DWF_DC_05", this.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { part }));
                Assert.That(results[0].Message, Is.EqualTo("Part 'Unit' is typed by a LogicalComponent in a file that is not loaded, which cannot be reached from where the part is."));
                Assert.That(results[0].RelatedElements, Is.Empty);
            });
        }

        [Test]
        [Meets("DWF_DC_05")]
        public void Verify_that_a_part_typed_by_something_else_than_a_component_in_a_file_that_is_not_loaded_meets_DWF_DC_05()
        {
            var part = AddPart(this.AddLogicalComponent("A"), null, "Unit");
            PointToUnloaded(part, nameof(IAbstractTypedElement.AbstractType), "information", "Class");

            Assert.That(RuleRunner.Run("DWF_DC_05", this.Project), Is.Empty);
        }

        [Test]
        [Breaks("DWF_DC_06")]
        public void Verify_that_a_part_typed_by_a_component_of_another_level_in_a_file_that_is_not_loaded_breaks_DWF_DC_06()
        {
            var component = this.AddLogicalComponent("A");
            var part = AddPart(component, null, "Unit");
            PointToUnloaded(part, nameof(IAbstractTypedElement.AbstractType), "pa", "PhysicalComponent");

            var results = RuleRunner.Run("DWF_DC_06", this.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { component }));
                Assert.That(results[0].Message, Is.EqualTo("Part 'Unit' of Logical Component 'A' is typed by a PhysicalComponent in a file that is not loaded, which is not of the same engineering level."));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new IAurigaElement[] { part }));
            });
        }

        [Test]
        [Meets("DWF_DC_06")]
        public void Verify_that_a_part_typed_by_a_component_of_the_same_level_in_a_file_that_is_not_loaded_meets_DWF_DC_06()
        {
            var part = AddPart(this.AddLogicalComponent("A"), null, "Unit");
            PointToUnloaded(part, nameof(IAbstractTypedElement.AbstractType), "la", "LogicalComponent");

            Assert.That(RuleRunner.Run("DWF_DC_06", this.Project), Is.Empty);
        }

        [Test]
        [Meets("DWF_DC_01")]
        public void Verify_that_a_cycle_behind_a_part_typed_by_a_component_in_a_file_that_is_not_loaded_meets_DWF_DC_01()
        {
            var component = this.AddLogicalComponent("A");
            var part = AddPart(component, null, "Unit");
            PointToUnloaded(part, nameof(IAbstractTypedElement.AbstractType), "la", "LogicalComponent");
            AddPart(component, component, "Itself");

            Assert.That(RuleRunner.Run("DWF_DC_01", this.Project), Is.Empty);
        }

        [Test]
        [Breaks("DWF_DC_01")]
        public void Verify_that_a_cycle_before_a_part_typed_by_a_component_in_a_file_that_is_not_loaded_breaks_DWF_DC_01()
        {
            var component = this.AddLogicalComponent("A");
            AddPart(component, component, "Itself");
            var part = AddPart(component, null, "Unit");
            PointToUnloaded(part, nameof(IAbstractTypedElement.AbstractType), "la", "LogicalComponent");

            Assert.That(RuleRunner.Run("DWF_DC_01", this.Project).Select(result => result.Element), Is.EqualTo(new[] { component }));
        }

        [Test]
        [Meets("DWF_DC_02")]
        public void Verify_that_a_role_allocated_by_an_entity_in_a_file_that_is_not_loaded_meets_DWF_DC_02()
        {
            this.AddRoleAllocationFromUnloaded("oa", "Entity");

            Assert.That(RuleRunner.Run("DWF_DC_02", this.Project), Is.Empty);
        }

        [Test]
        [Breaks("DWF_DC_02")]
        public void Verify_that_a_role_allocated_by_something_else_in_a_file_that_is_not_loaded_breaks_DWF_DC_02()
        {
            var role = this.AddRoleAllocationFromUnloaded("la", "LogicalComponent");

            Assert.That(RuleRunner.Run("DWF_DC_02", this.Project).Select(result => result.Element), Is.EqualTo(new[] { role }));
        }

        [Test]
        [Meets("DWF_DC_11")]
        public void Verify_that_a_function_allocated_by_a_component_of_its_level_in_a_file_that_is_not_loaded_meets_DWF_DC_11()
        {
            this.AddAllocationFromUnloaded(this.AddLogicalFunction("Compute"), "la", "LogicalComponent");

            Assert.That(RuleRunner.Run("DWF_DC_11", this.Project), Is.Empty);
        }

        [Test]
        [Breaks("DWF_DC_11")]
        public void Verify_that_a_function_allocated_by_a_component_of_another_level_in_a_file_that_is_not_loaded_breaks_DWF_DC_11()
        {
            var function = this.AddLogicalFunction("Compute");
            var allocation = this.AddAllocationFromUnloaded(function, "pa", "PhysicalComponent");

            var results = RuleRunner.Run("DWF_DC_11", this.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { function }));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new IAurigaElement[] { allocation }));
            });
        }

        [Test]
        [Breaks("DWF_DC_09")]
        public void Verify_that_a_component_that_allocates_a_function_of_another_level_in_a_file_that_is_not_loaded_breaks_DWF_DC_09()
        {
            var component = this.AddLogicalComponent("A");
            AllocateUnloaded(component, "pa", "PhysicalFunction");

            var results = RuleRunner.Run("DWF_DC_09", this.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { component }));
                Assert.That(results[0].Message, Is.EqualTo("Logical Component 'A' allocates a PhysicalFunction in a file that is not loaded, which is not of the same engineering level."));
                Assert.That(results[0].RelatedElements, Is.Empty);
            });
        }

        [Test]
        [Meets("DWF_DC_09")]
        public void Verify_that_a_component_that_allocates_a_function_of_its_level_in_a_file_that_is_not_loaded_meets_DWF_DC_09()
        {
            AllocateUnloaded(this.AddLogicalComponent("A"), "la", "LogicalFunction");

            Assert.That(RuleRunner.Run("DWF_DC_09", this.Project), Is.Empty);
        }

        [Test]
        [Breaks("DWF_DC_20")]
        public void Verify_that_a_node_that_allocates_a_function_in_a_file_that_is_not_loaded_breaks_DWF_DC_20()
        {
            var node = this.AddPhysicalComponent("Rack", PhysicalComponentNature.NODE);
            AllocateUnloaded(node, "pa", "PhysicalFunction");

            var results = RuleRunner.Run("DWF_DC_20", this.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { node }));
                Assert.That(results[0].RelatedElements, Is.Empty);
            });
        }

        [Test]
        [Meets("DWF_DC_20")]
        public void Verify_that_a_node_with_an_allocation_of_something_else_than_a_function_in_a_file_that_is_not_loaded_meets_DWF_DC_20()
        {
            AllocateUnloaded(this.AddPhysicalComponent("Rack", PhysicalComponentNature.NODE), "pa", "PhysicalComponent");

            Assert.That(RuleRunner.Run("DWF_DC_20", this.Project), Is.Empty);
        }

        [Test]
        [Meets("DWF_DC_14")]
        public void Verify_that_a_component_port_that_allocates_a_function_port_in_a_file_that_is_not_loaded_meets_DWF_DC_14()
        {
            AllocatePortToUnloaded(this.AddLogicalComponent("A"), "fa", "FunctionOutputPort");

            Assert.That(RuleRunner.Run("DWF_DC_14", this.Project), Is.Empty);
        }

        [Test]
        [Breaks("DWF_DC_14")]
        public void Verify_that_a_component_port_that_allocates_a_function_in_a_file_that_is_not_loaded_breaks_DWF_DC_14()
        {
            var allocation = AllocatePortToUnloaded(this.AddLogicalComponent("A"), "la", "LogicalFunction");

            var results = RuleRunner.Run("DWF_DC_14", this.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { allocation.SourceElement }));
                Assert.That(results[0].Message, Is.EqualTo("Component Port 'Out' allocates a LogicalFunction in a file that is not loaded, but its component and the components below it do not allocate that function."));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new IAurigaElement[] { allocation }));
            });
        }

        [Test]
        [Breaks("DWF_DC_14")]
        public void Verify_that_a_component_port_that_allocates_something_else_in_a_file_that_is_not_loaded_breaks_DWF_DC_14()
        {
            var allocation = AllocatePortToUnloaded(this.AddLogicalComponent("A"), "fa", "ComponentPort");

            var results = RuleRunner.Run("DWF_DC_14", this.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { allocation.SourceElement }));
                Assert.That(results[0].Message, Is.EqualTo("Component Port 'Out' allocates something that is not a port of a function."));
            });
        }

        [Test]
        [Breaks("DWF_DC_03")]
        public void Verify_that_a_physical_path_through_a_physical_link_in_a_file_that_is_not_loaded_breaks_DWF_DC_03()
        {
            var path = this.AddPath(out var first, out var second);
            var start = Involve(path, first);
            var link = Involve(path, null);
            PointToUnloaded(link, nameof(IInvolvement.Involved), "cs", "PhysicalLink");
            var end = Involve(path, second);
            start.NextInvolvements.Add(link);
            link.NextInvolvements.Add(end);

            var results = RuleRunner.Run("DWF_DC_03", this.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { path }));
                Assert.That(results[0].Message, Is.EqualTo("Physical Path 'Route' has 2 involvement(s) that are not valid: the involvement of Part 'N1' involves a part that is not at an end of the physical link that follows; the involvement of a PhysicalLink in a file that is not loaded involves a physical link that does not arrive at what follows."));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new IAurigaElement[] { start, link }));
            });
        }

        [Test]
        [Breaks("DWF_DC_03")]
        public void Verify_that_a_physical_path_that_only_refers_to_a_physical_path_in_a_file_that_is_not_loaded_breaks_DWF_DC_03_as_not_well_formed()
        {
            var path = this.AddPath(out _, out _);
            var reference = new PhysicalPathReference { Id = "reference" };
            path.OwnedPhysicalPathInvolvements.Add(reference);
            PointToUnloaded(reference, nameof(IInvolvement.Involved), "cs", "PhysicalPath");

            var results = RuleRunner.Run("DWF_DC_03", this.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { path }));
                Assert.That(results[0].Message, Is.EqualTo("Physical Path 'Route' is not well formed: its parts and physical links do not make one connected chain."));
            });
        }

        [Test]
        [Meets("DWF_DC_19")]
        public void Verify_that_a_physical_link_with_a_first_end_in_a_file_that_is_not_loaded_meets_DWF_DC_19()
        {
            var node = this.AddPhysicalComponent("Rack", PhysicalComponentNature.NODE);
            this.AddPhysicalPart(node);
            var port = new PhysicalPort { Id = "port-Switch", Name = "Socket" };
            AddPhysicalComponent(node, "Switch", PhysicalComponentNature.NODE).OwnedFeatures.Add(port);

            var link = new PhysicalLink { Id = "cable", Name = "Cable" };
            link.LinkEnds.Add(port);
            link.MultiValueReferencePropertyIdentifiers[nameof(IPhysicalLink.LinkEnds)] = new List<string> { Identifier, "port-Switch" };
            link.ReferenceTypes[Identifier] = new ReferenceType("cs", "http://www.polarsys.org/capella/core/cs/7.0.0", "PhysicalPort");
            link.ResolvedReferences.Add(new ResolvedReference(nameof(IPhysicalLink.LinkEnds), "port-Switch", port));
            node.OwnedPhysicalLinks.Add(link);

            Assert.That(RuleRunner.Run("DWF_DC_19", this.Project), Is.Empty);
        }

        [Test]
        [Breaks("DWF_DC_19")]
        public void Verify_that_a_physical_link_with_a_second_end_in_a_file_that_is_not_loaded_breaks_DWF_DC_19_outside_the_package_of_components()
        {
            var node = this.AddPhysicalComponent("Rack", PhysicalComponentNature.NODE);
            this.AddPhysicalPart(node);
            var port = new PhysicalPort { Id = "port-Switch", Name = "Socket" };
            AddPhysicalComponent(node, "Switch", PhysicalComponentNature.NODE).OwnedFeatures.Add(port);

            var link = new PhysicalLink { Id = "cable", Name = "Cable" };
            link.LinkEnds.Add(port);
            link.MultiValueReferencePropertyIdentifiers[nameof(IPhysicalLink.LinkEnds)] = new List<string> { "port-Switch", Identifier };
            link.ReferenceTypes[Identifier] = new ReferenceType("cs", "http://www.polarsys.org/capella/core/cs/7.0.0", "PhysicalPort");
            link.ResolvedReferences.Add(new ResolvedReference(nameof(IPhysicalLink.LinkEnds), "port-Switch", port));
            node.OwnedPhysicalLinks.Add(link);

            var results = RuleRunner.Run("DWF_DC_19", this.Project);

            Assert.Multiple(() =>
            {
                Assert.That(results.Select(result => result.Element), Is.EqualTo(new[] { link }));
                Assert.That(results[0].RelatedElements, Is.EqualTo(new IAurigaElement[] { this.PhysicalComponents }));
            });
        }

        [Test]
        [Meets("DWF_DC_19")]
        public void Verify_that_a_physical_link_with_an_end_at_a_part_in_a_file_that_is_not_loaded_meets_DWF_DC_19()
        {
            var node = this.AddPhysicalComponent("Rack", PhysicalComponentNature.NODE);
            this.AddPhysicalPart(node);
            var link = new PhysicalLink { Id = "cable", Name = "Cable" };

            foreach (var name in new[] { "Server", "Switch" })
            {
                var port = new PhysicalPort { Id = $"port-{name}", Name = "Socket" };
                AddPhysicalComponent(node, name, PhysicalComponentNature.NODE).OwnedFeatures.Add(port);

                var end = new PhysicalLinkEnd { Id = $"end-{name}", Port = port };
                PointToUnloaded(end, nameof(IPhysicalLinkEnd.Part), "cs", "Part");
                link.OwnedPhysicalLinkEnds.Add(end);
                link.LinkEnds.Add(end);
            }

            this.PhysicalComponents.OwnedPhysicalLinks.Add(link);

            Assert.That(RuleRunner.Run("DWF_DC_19", this.Project), Is.Empty);
        }

        /// <summary>
        /// The identifier of an element of a file that is not loaded.
        /// </summary>
        private const string Identifier = "other.capellafragment#missing";

        /// <summary>
        /// Makes a single reference lead to an element of a file that is not loaded.
        /// </summary>
        /// <param name="owner">the element that has the reference</param>
        /// <param name="propertyName">the name of the reference property</param>
        /// <param name="prefix">the prefix of the package of the class the file gives for the element</param>
        /// <param name="typeName">the name of that class</param>
        private static void PointToUnloaded(IAurigaElement owner, string propertyName, string prefix, string typeName)
        {
            owner.SingleValueReferencePropertyIdentifiers[propertyName] = Identifier;
            owner.ReferenceTypes[Identifier] = new ReferenceType(prefix, "http://www.polarsys.org/capella/core/" + prefix + "/7.0.0", typeName);
        }

        /// <summary>
        /// Adds a role, and an allocation of it whose source is in a file that is not loaded.
        /// </summary>
        /// <param name="prefix">the prefix of the package of the class of the source</param>
        /// <param name="typeName">the name of the class of the source</param>
        /// <returns>the role</returns>
        private Role AddRoleAllocationFromUnloaded(string prefix, string typeName)
        {
            var role = new Role { Id = "Pilot", Name = "Pilot" };
            this.Roles.OwnedRoles.Add(role);

            var entity = new Entity { Id = "Crew", Name = "Crew" };
            this.Entities.OwnedEntities.Add(entity);

            var allocation = new RoleAllocation { Id = "allocation", TargetElement = role };
            PointToUnloaded(allocation, nameof(IAbstractTrace.SourceElement), prefix, typeName);
            entity.OwnedRoleAllocations.Add(allocation);

            return role;
        }

        /// <summary>
        /// Adds an allocation of a function whose source is in a file that is not loaded.
        /// </summary>
        /// <param name="function">the function</param>
        /// <param name="prefix">the prefix of the package of the class of the source</param>
        /// <param name="typeName">the name of the class of the source</param>
        /// <returns>the allocation</returns>
        private ComponentFunctionalAllocation AddAllocationFromUnloaded(IAbstractFunction function, string prefix, string typeName)
        {
            var allocation = new ComponentFunctionalAllocation { Id = "allocation", TargetElement = function };
            PointToUnloaded(allocation, nameof(IAbstractTrace.SourceElement), prefix, typeName);
            this.AddLogicalComponent("Holder").OwnedFunctionalAllocation.Add(allocation);

            return allocation;
        }

        /// <summary>
        /// Gives a component an allocation whose target is in a file that is not loaded.
        /// </summary>
        /// <param name="component">the component</param>
        /// <param name="prefix">the prefix of the package of the class of the target</param>
        /// <param name="typeName">the name of the class of the target</param>
        private static void AllocateUnloaded(IComponent component, string prefix, string typeName)
        {
            var allocation = new ComponentFunctionalAllocation { Id = "allocation", SourceElement = component };
            PointToUnloaded(allocation, nameof(IAbstractTrace.TargetElement), prefix, typeName);
            component.OwnedFunctionalAllocation.Add(allocation);
        }

        /// <summary>
        /// Gives a component a port that allocates something of a file that is not loaded.
        /// </summary>
        /// <param name="component">the component</param>
        /// <param name="prefix">the prefix of the package of the class of the target</param>
        /// <param name="typeName">the name of the class of the target</param>
        /// <returns>the allocation</returns>
        private static PortAllocation AllocatePortToUnloaded(LogicalComponent component, string prefix, string typeName)
        {
            var port = new ComponentPort { Id = "port", Name = "Out" };
            component.OwnedFeatures.Add(port);

            var allocation = new PortAllocation { Id = "allocation", SourceElement = port };
            PointToUnloaded(allocation, nameof(IAbstractTrace.TargetElement), prefix, typeName);
            port.OwnedPortAllocations.Add(allocation);

            return allocation;
        }

        /// <summary>
        /// Adds two nodes and a physical path in the first of them.
        /// </summary>
        /// <param name="first">the part of the first node</param>
        /// <param name="second">the part of the second node</param>
        /// <returns>the physical path</returns>
        private PhysicalPath AddPath(out Part first, out Part second)
        {
            var node = this.AddPhysicalComponent("N1", PhysicalComponentNature.NODE);
            first = this.AddPhysicalPart(node);
            second = this.AddPhysicalPart(this.AddPhysicalComponent("N2", PhysicalComponentNature.NODE));

            var path = new PhysicalPath { Id = "path", Name = "Route" };
            node.OwnedPhysicalPath.Add(path);

            return path;
        }

        /// <summary>
        /// Adds an involvement to a physical path.
        /// </summary>
        /// <param name="path">the physical path</param>
        /// <param name="involved">what the involvement involves, or <c>null</c></param>
        /// <returns>the involvement</returns>
        private static PhysicalPathInvolvement Involve(PhysicalPath path, IInvolvedElement? involved)
        {
            var involvement = new PhysicalPathInvolvement { Id = $"involvement-{path.OwnedPhysicalPathInvolvements.Count}", Involved = involved! };
            path.OwnedPhysicalPathInvolvements.Add(involvement);

            return involvement;
        }
    }
}
