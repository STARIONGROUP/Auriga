// ------------------------------------------------------------------------------------------------
// <copyright file="ComponentsATestFixture.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Tests.Rules.ComponentsA
{
    using Auriga.Model.Capellamodeller;
    using Auriga.Model.Cs;
    using Auriga.Model.Fa;
    using Auriga.Model.La;
    using Auriga.Model.Oa;
    using Auriga.Model.Pa;
    using Auriga.Model.Pa.Deployment;

    using NUnit.Framework;

    /// <summary>
    /// The base of the tests of the first half of the category <c>design/well-formedness/components</c>: a
    /// project with an operational analysis, a logical architecture and a physical architecture, and what
    /// the tests add to it.
    /// </summary>
    public abstract class ComponentsATestFixture
    {
        /// <summary>
        /// Gets the project that holds the model.
        /// </summary>
        protected Project Project { get; private set; } = null!;

        /// <summary>
        /// Gets the package of the entities of the operational analysis.
        /// </summary>
        protected EntityPkg Entities { get; private set; } = null!;

        /// <summary>
        /// Gets the package of the roles of the operational analysis.
        /// </summary>
        protected RolePkg Roles { get; private set; } = null!;

        /// <summary>
        /// Gets the logical architecture.
        /// </summary>
        protected LogicalArchitecture Logical { get; private set; } = null!;

        /// <summary>
        /// Gets the package of the components of the logical architecture.
        /// </summary>
        protected LogicalComponentPkg LogicalComponents { get; private set; } = null!;

        /// <summary>
        /// Gets the root function of the logical architecture.
        /// </summary>
        protected LogicalFunction LogicalRoot { get; private set; } = null!;

        /// <summary>
        /// Gets the physical architecture.
        /// </summary>
        protected PhysicalArchitecture Physical { get; private set; } = null!;

        /// <summary>
        /// Gets the package of the components of the physical architecture.
        /// </summary>
        protected PhysicalComponentPkg PhysicalComponents { get; private set; } = null!;

        /// <summary>
        /// Gets the root function of the physical architecture.
        /// </summary>
        protected PhysicalFunction PhysicalRoot { get; private set; } = null!;

        [SetUp]
        public void SetUpModel()
        {
            this.Entities = new EntityPkg { Id = "entities", Name = "Entities" };
            this.Roles = new RolePkg { Id = "roles", Name = "Roles" };
            var operational = new OperationalAnalysis { Id = "oa", Name = "Operational Analysis", OwnedEntityPkg = this.Entities, OwnedRolePkg = this.Roles };

            this.LogicalComponents = new LogicalComponentPkg { Id = "lcs", Name = "Structure" };
            this.LogicalRoot = new LogicalFunction { Id = "lroot", Name = "Root Logical Function" };
            var logicalFunctions = new LogicalFunctionPkg { Id = "lfs", Name = "Logical Functions" };
            logicalFunctions.OwnedLogicalFunctions.Add(this.LogicalRoot);
            this.Logical = new LogicalArchitecture { Id = "la", Name = "Logical Architecture", OwnedLogicalComponentPkg = this.LogicalComponents, OwnedFunctionPkg = logicalFunctions };

            this.PhysicalComponents = new PhysicalComponentPkg { Id = "pcs", Name = "Structure" };
            this.PhysicalRoot = new PhysicalFunction { Id = "proot", Name = "Root Physical Function" };
            var physicalFunctions = new PhysicalFunctionPkg { Id = "pfs", Name = "Physical Functions" };
            physicalFunctions.OwnedPhysicalFunctions.Add(this.PhysicalRoot);
            this.Physical = new PhysicalArchitecture { Id = "pa", Name = "Physical Architecture", OwnedPhysicalComponentPkg = this.PhysicalComponents, OwnedFunctionPkg = physicalFunctions };

            var engineering = new SystemEngineering { Id = "engineering", Name = "Model" };
            engineering.OwnedArchitectures.Add(operational);
            engineering.OwnedArchitectures.Add(this.Logical);
            engineering.OwnedArchitectures.Add(this.Physical);

            this.Project = new Project { Id = "project", Name = "Model" };
            this.Project.OwnedModelRoots.Add(engineering);
        }

        /// <summary>
        /// Adds a logical component to the package of the logical architecture.
        /// </summary>
        /// <param name="name">the name, which is the identifier as well</param>
        /// <returns>the component</returns>
        protected LogicalComponent AddLogicalComponent(string name)
        {
            var component = new LogicalComponent { Id = name, Name = name };
            this.LogicalComponents.OwnedLogicalComponents.Add(component);

            return component;
        }

        /// <summary>
        /// Adds a logical component to another logical component, with a part in it that stands for the new
        /// component.
        /// </summary>
        /// <param name="parent">the component that holds the new one</param>
        /// <param name="name">the name, which is the identifier as well</param>
        /// <returns>the component</returns>
        protected LogicalComponent AddLogicalComponent(LogicalComponent parent, string name)
        {
            var component = new LogicalComponent { Id = name, Name = name };
            parent.OwnedLogicalComponents.Add(component);
            AddPart(parent, component);

            return component;
        }

        /// <summary>
        /// Adds a physical component to the package of the physical architecture.
        /// </summary>
        /// <param name="name">the name, which is the identifier as well</param>
        /// <param name="nature">whether it is a node or a behaviour component</param>
        /// <returns>the component</returns>
        protected PhysicalComponent AddPhysicalComponent(string name, PhysicalComponentNature nature)
        {
            var component = new PhysicalComponent { Id = name, Name = name, Nature = nature };
            this.PhysicalComponents.OwnedPhysicalComponents.Add(component);

            return component;
        }

        /// <summary>
        /// Adds a physical component to another physical component, with a part in it that stands for the new
        /// component.
        /// </summary>
        /// <param name="parent">the component that holds the new one</param>
        /// <param name="name">the name, which is the identifier as well</param>
        /// <param name="nature">whether it is a node or a behaviour component</param>
        /// <returns>the component</returns>
        protected static PhysicalComponent AddPhysicalComponent(PhysicalComponent parent, string name, PhysicalComponentNature nature)
        {
            var component = new PhysicalComponent { Id = name, Name = name, Nature = nature };
            parent.OwnedPhysicalComponents.Add(component);
            AddPart(parent, component);

            return component;
        }

        /// <summary>
        /// Adds a part to a component.
        /// </summary>
        /// <param name="owner">the component that holds the part</param>
        /// <param name="type">the type of the part, or <c>null</c> for a part without a type</param>
        /// <param name="name">the name of the part, or <c>null</c> for the name of the type</param>
        /// <returns>the part</returns>
        protected static Part AddPart(IComponent owner, IComponent? type, string? name = null)
        {
            name ??= type?.Name ?? "part";

            var part = new Part { Id = $"part-{owner.Id}-{name}", Name = name, AbstractType = type! };
            owner.OwnedFeatures.Add(part);

            return part;
        }

        /// <summary>
        /// Adds a part to the package of the logical architecture.
        /// </summary>
        /// <param name="type">the type of the part</param>
        /// <returns>the part</returns>
        protected Part AddLogicalPart(IComponent type)
        {
            var part = new Part { Id = $"part-{type.Id}", Name = type.Name, AbstractType = type };
            this.LogicalComponents.OwnedParts.Add(part);

            return part;
        }

        /// <summary>
        /// Adds a part to the package of the physical architecture.
        /// </summary>
        /// <param name="type">the type of the part</param>
        /// <returns>the part</returns>
        protected Part AddPhysicalPart(IComponent type)
        {
            var part = new Part { Id = $"part-{type.Id}", Name = type.Name, AbstractType = type };
            this.PhysicalComponents.OwnedParts.Add(part);

            return part;
        }

        /// <summary>
        /// Adds a logical function below the root function.
        /// </summary>
        /// <param name="name">the name, which is the identifier as well</param>
        /// <returns>the function</returns>
        protected LogicalFunction AddLogicalFunction(string name)
        {
            var function = new LogicalFunction { Id = name, Name = name };
            this.LogicalRoot.OwnedFunctions.Add(function);

            return function;
        }

        /// <summary>
        /// Adds a physical function below the root function.
        /// </summary>
        /// <param name="name">the name, which is the identifier as well</param>
        /// <returns>the function</returns>
        protected PhysicalFunction AddPhysicalFunction(string name)
        {
            var function = new PhysicalFunction { Id = name, Name = name };
            this.PhysicalRoot.OwnedFunctions.Add(function);

            return function;
        }

        /// <summary>
        /// Allocates a function to a component.
        /// </summary>
        /// <param name="component">the component</param>
        /// <param name="function">the function</param>
        /// <returns>the allocation</returns>
        protected static ComponentFunctionalAllocation Allocate(IComponent component, IAbstractFunction function)
        {
            var allocation = new ComponentFunctionalAllocation { Id = $"allocation-{component.Id}-{function.Id}", SourceElement = component, TargetElement = function };
            component.OwnedFunctionalAllocation.Add(allocation);

            return allocation;
        }

        /// <summary>
        /// Deploys a part on another part.
        /// </summary>
        /// <param name="host">the part that is deployed on</param>
        /// <param name="deployed">the part that is deployed</param>
        /// <returns>the deployment link</returns>
        protected static PartDeploymentLink Deploy(Part host, Part deployed)
        {
            var link = new PartDeploymentLink { Id = $"deployment-{host.Id}-{deployed.Id}", Location = host, DeployedElement = deployed };
            host.OwnedDeploymentLinks.Add(link);

            return link;
        }
    }
}
