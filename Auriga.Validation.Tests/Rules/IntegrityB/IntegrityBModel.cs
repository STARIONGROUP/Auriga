// ------------------------------------------------------------------------------------------------
// <copyright file="IntegrityBModel.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Tests.Rules.IntegrityB
{
    using Auriga.Core;
    using Auriga.Model.Capellacore;
    using Auriga.Model.Capellamodeller;
    using Auriga.Model.Cs;
    using Auriga.Model.Ctx;
    using Auriga.Model.Information;
    using Auriga.Model.La;
    using Auriga.Model.Oa;
    using Auriga.Model.Pa;

    /// <summary>
    /// A small project with the four engineering levels, each with a system or an entity, for the tests of
    /// the second part of the category <c>integrity</c>.
    /// </summary>
    internal sealed class IntegrityBModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="IntegrityBModel"/> class.
        /// </summary>
        public IntegrityBModel()
        {
            this.Entity = new Entity { Id = "entity", Name = "Crew" };
            this.System = new SystemComponent { Id = "system", Name = "System" };
            this.SystemComponents = new SystemComponentPkg { Id = "system-components", Name = "Structure" };
            this.LogicalSystem = new LogicalComponent { Id = "logical-system", Name = "Logical System" };
            this.LogicalComponents = new LogicalComponentPkg { Id = "logical-components", Name = "Structure" };
            this.LogicalFunction = new LogicalFunction { Id = "logical-function", Name = "Root Logical Function" };
            this.PhysicalSystem = new PhysicalComponent { Id = "physical-system", Name = "Physical System" };
            this.PhysicalComponents = new PhysicalComponentPkg { Id = "physical-components", Name = "Structure" };
            this.Data = new DataPkg { Id = "data", Name = "Data" };

            var entities = new EntityPkg { Id = "entities", Name = "Entities" };
            entities.OwnedEntities.Add(this.Entity);

            this.SystemComponents.OwnedSystemComponents.Add(this.System);
            this.SystemAnalysis = new SystemAnalysis { Id = "sa", Name = "System Analysis", OwnedSystemComponentPkg = this.SystemComponents, OwnedDataPkg = this.Data };

            this.LogicalComponents.OwnedLogicalComponents.Add(this.LogicalSystem);
            var logicalFunctions = new LogicalFunctionPkg { Id = "logical-functions", Name = "Functions" };
            logicalFunctions.OwnedLogicalFunctions.Add(this.LogicalFunction);

            this.PhysicalComponents.OwnedPhysicalComponents.Add(this.PhysicalSystem);

            this.Engineering = new SystemEngineering { Id = "engineering", Name = "Aircraft" };
            this.Engineering.OwnedArchitectures.Add(new OperationalAnalysis { Id = "oa", Name = "Operational Analysis", OwnedEntityPkg = entities });
            this.Engineering.OwnedArchitectures.Add(this.SystemAnalysis);
            this.Engineering.OwnedArchitectures.Add(new LogicalArchitecture { Id = "la", Name = "Logical Architecture", OwnedLogicalComponentPkg = this.LogicalComponents, OwnedFunctionPkg = logicalFunctions });
            this.Engineering.OwnedArchitectures.Add(new PhysicalArchitecture { Id = "pa", Name = "Physical Architecture", OwnedPhysicalComponentPkg = this.PhysicalComponents });

            this.Project = new Project { Id = "project", Name = "Aircraft" };
            this.Project.OwnedModelRoots.Add(this.Engineering);
        }

        /// <summary>
        /// Gets the project.
        /// </summary>
        public Project Project { get; }

        /// <summary>
        /// Gets the system engineering of the project.
        /// </summary>
        public SystemEngineering Engineering { get; }

        /// <summary>
        /// Gets the system analysis.
        /// </summary>
        public SystemAnalysis SystemAnalysis { get; }

        /// <summary>
        /// Gets an entity of the operational analysis.
        /// </summary>
        public Entity Entity { get; }

        /// <summary>
        /// Gets the component package of the system analysis.
        /// </summary>
        public SystemComponentPkg SystemComponents { get; }

        /// <summary>
        /// Gets the system of the system analysis.
        /// </summary>
        public SystemComponent System { get; }

        /// <summary>
        /// Gets the component package of the logical architecture.
        /// </summary>
        public LogicalComponentPkg LogicalComponents { get; }

        /// <summary>
        /// Gets the system of the logical architecture.
        /// </summary>
        public LogicalComponent LogicalSystem { get; }

        /// <summary>
        /// Gets the root function of the logical architecture.
        /// </summary>
        public LogicalFunction LogicalFunction { get; }

        /// <summary>
        /// Gets the component package of the physical architecture.
        /// </summary>
        public PhysicalComponentPkg PhysicalComponents { get; }

        /// <summary>
        /// Gets the system of the physical architecture.
        /// </summary>
        public PhysicalComponent PhysicalSystem { get; }

        /// <summary>
        /// Gets the data package of the system analysis.
        /// </summary>
        public DataPkg Data { get; }

        /// <summary>
        /// Makes a reference of an element look like one that was read from a file and leads to an element of
        /// a file that is not loaded.
        /// </summary>
        /// <param name="owner">the element that has the reference</param>
        /// <param name="propertyName">the name of the reference property</param>
        /// <param name="prefix">the prefix of the namespace of the type</param>
        /// <param name="typeName">the name of the class the file gives for the target</param>
        /// <param name="file">the file that is not loaded</param>
        public static void PointToUnloadedFile(IAurigaElement owner, string propertyName, string prefix, string typeName, string file = "other.capella")
        {
            var identifier = file + "#missing";

            owner.SingleValueReferencePropertyIdentifiers[propertyName] = identifier;
            owner.ReferenceTypes[identifier] = new ReferenceType(prefix, "http://www.polarsys.org/capella/core/" + prefix + "/7.0.0", typeName);
        }

        /// <summary>
        /// Says that a component of the project has one part only, or that components are reused.
        /// </summary>
        /// <param name="approach">the approach: <c>SingletonComponents</c> or <c>ReusableComponents</c></param>
        public void SetApproach(string approach)
        {
            this.Project.KeyValuePairs.Add(new KeyValue { Id = "approach", Key = "projectApproach", Value = approach });
        }

        /// <summary>
        /// Adds a logical component next to the system of the logical architecture.
        /// </summary>
        /// <param name="id">the identifier, which is the name as well</param>
        /// <param name="isHuman">whether the component stands for a human</param>
        /// <returns>the component</returns>
        public LogicalComponent AddLogicalComponent(string id, bool isHuman = false)
        {
            var component = new LogicalComponent { Id = id, Name = id, Human = isHuman };
            this.LogicalComponents.OwnedLogicalComponents.Add(component);

            return component;
        }

        /// <summary>
        /// Adds a physical component next to the system of the physical architecture.
        /// </summary>
        /// <param name="id">the identifier, which is the name as well</param>
        /// <returns>the component</returns>
        public PhysicalComponent AddPhysicalComponent(string id)
        {
            var component = new PhysicalComponent { Id = id, Name = id };
            this.PhysicalComponents.OwnedPhysicalComponents.Add(component);

            return component;
        }

        /// <summary>
        /// Adds a part of a component to a component package.
        /// </summary>
        /// <param name="package">the component package</param>
        /// <param name="component">the component</param>
        /// <param name="id">the identifier of the part</param>
        /// <param name="name">the name of the part</param>
        /// <returns>the part</returns>
        public static Part AddPart(IComponentPkg package, IComponent component, string id, string name)
        {
            var part = new Part { Id = id, Name = name, AbstractType = component };
            package.OwnedParts.Add(part);

            return part;
        }
    }
}
