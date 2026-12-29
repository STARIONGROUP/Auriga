// ------------------------------------------------------------------------------------------------
// <copyright file="ComponentsBTestFixture.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Tests.Rules.ComponentsB
{
    using System.Collections.Generic;
    using System.Linq;

    using Auriga.Core;
    using Auriga.Model.Capellamodeller;
    using Auriga.Model.Cs;
    using Auriga.Model.Ctx;
    using Auriga.Model.Fa;
    using Auriga.Model.La;
    using Auriga.Model.Modellingcore;
    using Auriga.Model.Oa;
    using Auriga.Model.Pa;
    using Auriga.Model.Pa.Deployment;

    using NUnit.Framework;

    /// <summary>
    /// The base of the tests of the second half of the category <c>design/well-formedness/components</c>: a
    /// project with the four engineering levels, each with an empty package of components, and what the
    /// tests add to it.
    /// </summary>
    public abstract class ComponentsBTestFixture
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
        /// Gets the system analysis.
        /// </summary>
        protected SystemAnalysis SystemAnalysis { get; private set; } = null!;

        /// <summary>
        /// Gets the package of the components of the system analysis.
        /// </summary>
        protected SystemComponentPkg SystemComponents { get; private set; } = null!;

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

        [SetUp]
        public void SetUpModel()
        {
            this.Entities = new EntityPkg { Id = "entities", Name = "Entities" };
            var operational = new OperationalAnalysis { Id = "oa", Name = "Operational Analysis", OwnedEntityPkg = this.Entities };

            this.SystemComponents = new SystemComponentPkg { Id = "scs", Name = "Structure" };
            this.SystemAnalysis = new SystemAnalysis { Id = "sa", Name = "System Analysis", OwnedSystemComponentPkg = this.SystemComponents };

            this.LogicalComponents = new LogicalComponentPkg { Id = "lcs", Name = "Structure" };
            this.LogicalRoot = new LogicalFunction { Id = "lroot", Name = "Root Logical Function" };
            var logicalFunctions = new LogicalFunctionPkg { Id = "lfs", Name = "Logical Functions" };
            logicalFunctions.OwnedLogicalFunctions.Add(this.LogicalRoot);
            this.Logical = new LogicalArchitecture { Id = "la", Name = "Logical Architecture", OwnedLogicalComponentPkg = this.LogicalComponents, OwnedFunctionPkg = logicalFunctions };

            this.PhysicalComponents = new PhysicalComponentPkg { Id = "pcs", Name = "Structure" };
            this.Physical = new PhysicalArchitecture { Id = "pa", Name = "Physical Architecture", OwnedPhysicalComponentPkg = this.PhysicalComponents };

            var engineering = new SystemEngineering { Id = "engineering", Name = "Model" };
            engineering.OwnedArchitectures.Add(operational);
            engineering.OwnedArchitectures.Add(this.SystemAnalysis);
            engineering.OwnedArchitectures.Add(this.Logical);
            engineering.OwnedArchitectures.Add(this.Physical);

            this.Project = new Project { Id = "project", Name = "Model" };
            this.Project.OwnedModelRoots.Add(engineering);
        }

        /// <summary>
        /// Adds an operational entity to the package of the operational analysis, with a part that stands for
        /// it.
        /// </summary>
        /// <param name="name">the name, which is the identifier as well</param>
        /// <param name="actor">whether it is an actor</param>
        /// <param name="human">whether it is human</param>
        /// <returns>the entity</returns>
        protected Entity AddEntity(string name, bool actor = false, bool human = false)
        {
            var entity = new Entity { Id = name, Name = name, Actor = actor, Human = human };
            this.Entities.OwnedEntities.Add(entity);
            this.Entities.OwnedParts.Add(NewPart(entity));

            return entity;
        }

        /// <summary>
        /// Adds a component to the package of the system analysis, with a part that stands for it.
        /// </summary>
        /// <param name="name">the name, which is the identifier as well</param>
        /// <param name="actor">whether it is an actor</param>
        /// <returns>the component</returns>
        protected SystemComponent AddSystemComponent(string name, bool actor = false)
        {
            var component = new SystemComponent { Id = name, Name = name, Actor = actor };
            this.SystemComponents.OwnedSystemComponents.Add(component);
            this.SystemComponents.OwnedParts.Add(NewPart(component));

            return component;
        }

        /// <summary>
        /// Adds a logical component to the package of the logical architecture, with a part that stands for
        /// it.
        /// </summary>
        /// <param name="name">the name, which is the identifier as well</param>
        /// <returns>the component</returns>
        protected LogicalComponent AddLogicalComponent(string name)
        {
            var component = new LogicalComponent { Id = name, Name = name };
            this.LogicalComponents.OwnedLogicalComponents.Add(component);
            this.LogicalComponents.OwnedParts.Add(NewPart(component));

            return component;
        }

        /// <summary>
        /// Adds a logical component to another logical component, with a part in it that stands for the new
        /// component.
        /// </summary>
        /// <param name="parent">the component that holds the new one</param>
        /// <param name="name">the name, which is the identifier as well</param>
        /// <returns>the component</returns>
        protected static LogicalComponent AddLogicalComponent(LogicalComponent parent, string name)
        {
            var component = new LogicalComponent { Id = name, Name = name };
            parent.OwnedLogicalComponents.Add(component);
            parent.OwnedFeatures.Add(NewPart(component));

            return component;
        }

        /// <summary>
        /// Adds a physical component to the package of the physical architecture, with a part that stands for
        /// it. The first one that is not an actor is the root physical component.
        /// </summary>
        /// <param name="name">the name, which is the identifier as well</param>
        /// <param name="nature">whether it is a node or a behaviour component</param>
        /// <param name="actor">whether it is an actor</param>
        /// <returns>the component</returns>
        protected PhysicalComponent AddPhysicalComponent(string name, PhysicalComponentNature? nature, bool actor = false)
        {
            var component = new PhysicalComponent { Id = name, Name = name, Nature = nature, Actor = actor };
            this.PhysicalComponents.OwnedPhysicalComponents.Add(component);
            this.PhysicalComponents.OwnedParts.Add(NewPart(component));

            return component;
        }

        /// <summary>
        /// Adds a physical component to another physical component, with a part in it that stands for the new
        /// component.
        /// </summary>
        /// <param name="parent">the component that holds the new one</param>
        /// <param name="name">the name, which is the identifier as well</param>
        /// <param name="nature">whether it is a node or a behaviour component</param>
        /// <param name="actor">whether it is an actor</param>
        /// <returns>the component</returns>
        protected static PhysicalComponent AddPhysicalComponent(PhysicalComponent parent, string name, PhysicalComponentNature? nature, bool actor = false)
        {
            var component = new PhysicalComponent { Id = name, Name = name, Nature = nature, Actor = actor };
            parent.OwnedPhysicalComponents.Add(component);
            parent.OwnedFeatures.Add(NewPart(component));

            return component;
        }

        /// <summary>
        /// Makes a part that stands for a component.
        /// </summary>
        /// <param name="type">the component</param>
        /// <returns>the part, which is not yet in the model</returns>
        protected static Part NewPart(IComponent type)
        {
            return new Part { Id = $"part-{type.Id}", Name = type.Name, AbstractType = type };
        }

        /// <summary>
        /// The first part that stands for a component among the parts of the packages of components and of the
        /// component that holds it.
        /// </summary>
        /// <param name="type">the component</param>
        /// <returns>the part</returns>
        protected static Part PartOf(IComponent type)
        {
            var parts = type.Container is IComponent parent ? parent.OwnedFeatures.OfType<Part>() : ((IComponentPkg)type.Container!).OwnedParts.OfType<Part>();

            return parts.First(part => ReferenceEquals(part.AbstractType, type));
        }

        /// <summary>
        /// Adds a component port to a component.
        /// </summary>
        /// <param name="component">the component</param>
        /// <param name="name">the name, which is the identifier as well</param>
        /// <param name="orientation">the direction of the port, or <c>null</c> for none</param>
        /// <returns>the port</returns>
        protected static ComponentPort AddPort(IComponent component, string name, OrientationPortKind? orientation = null)
        {
            var port = new ComponentPort { Id = name, Name = name, Orientation = orientation };
            component.OwnedFeatures.Add(port);

            return port;
        }

        /// <summary>
        /// Adds a component exchange to a package of components.
        /// </summary>
        /// <param name="package">the package that holds the exchange</param>
        /// <param name="name">the name, which is the identifier as well</param>
        /// <param name="kind">the kind, or <c>null</c> for none</param>
        /// <param name="source">where the exchange leaves, or <c>null</c></param>
        /// <param name="target">where the exchange arrives, or <c>null</c></param>
        /// <returns>the component exchange</returns>
        protected static ComponentExchange AddExchange(IComponentPkg package, string name, ComponentExchangeKind? kind, IInformationsExchanger? source, IInformationsExchanger? target)
        {
            var exchange = new ComponentExchange { Id = name, Name = name, Kind = kind, Source = source!, Target = target! };
            package.OwnedComponentExchanges.Add(exchange);

            return exchange;
        }

        /// <summary>
        /// Deploys a part on another part.
        /// </summary>
        /// <param name="host">the part that is deployed on</param>
        /// <param name="deployed">the part that is deployed</param>
        protected static void Deploy(Part host, Part deployed)
        {
            host.OwnedDeploymentLinks.Add(new PartDeploymentLink { Id = $"deployment-{host.Id}-{deployed.Id}", Location = host, DeployedElement = deployed });
        }

        /// <summary>
        /// Makes a single reference of an element look like one that was read from a file and leads to an
        /// element of a file that is not loaded.
        /// </summary>
        /// <param name="owner">the element that has the reference</param>
        /// <param name="propertyName">the name of the reference property</param>
        /// <param name="prefix">the prefix of the namespace of the type</param>
        /// <param name="typeName">the name of the class the file gives for the target</param>
        protected static void PointToUnloadedFile(IAurigaElement owner, string propertyName, string prefix, string typeName)
        {
            const string Identifier = "other.capellafragment#missing";

            owner.SingleValueReferencePropertyIdentifiers[propertyName] = Identifier;
            owner.ReferenceTypes[Identifier] = new ReferenceType(prefix, "http://www.polarsys.org/capella/core/" + prefix + "/7.0.0", typeName);
        }

        /// <summary>
        /// Makes a list of references of an element look like one that was read from a file and has, next to
        /// what is in the list, one reference to an element of a file that is not loaded.
        /// </summary>
        /// <param name="owner">the element that has the references</param>
        /// <param name="propertyName">the name of the reference property</param>
        protected static void AddReferenceToUnloadedFile(IAurigaElement owner, string propertyName)
        {
            owner.MultiValueReferencePropertyIdentifiers[propertyName] = new List<string> { "other.capellafragment#missing" };
        }
    }
}
