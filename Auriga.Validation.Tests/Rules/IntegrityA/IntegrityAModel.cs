// ------------------------------------------------------------------------------------------------
// <copyright file="IntegrityAModel.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Tests.Rules.IntegrityA
{
    using Auriga.Core;
    using Auriga.Model.Capellamodeller;
    using Auriga.Model.Cs;
    using Auriga.Model.Ctx;
    using Auriga.Model.Fa;
    using Auriga.Model.Information;
    using Auriga.Model.La;
    using Auriga.Model.Oa;
    using Auriga.Model.Pa;

    /// <summary>
    /// A small project with the four engineering levels, each with a system or an entity and a root function,
    /// for the tests of the first part of the category <c>integrity</c>.
    /// </summary>
    internal sealed class IntegrityAModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="IntegrityAModel"/> class.
        /// </summary>
        public IntegrityAModel()
        {
            this.Entity = new Entity { Id = "entity", Name = "Crew" };
            this.Activity = new OperationalActivity { Id = "activity", Name = "Fly" };
            this.SystemComponents = new SystemComponentPkg { Id = "system-components", Name = "Structure" };
            this.System = new SystemComponent { Id = "system", Name = "System" };
            this.SystemFunction = new SystemFunction { Id = "system-function", Name = "Root System Function" };
            this.LogicalComponents = new LogicalComponentPkg { Id = "logical-components", Name = "Structure" };
            this.LogicalSystem = new LogicalComponent { Id = "logical-system", Name = "Logical System" };
            this.LogicalFunction = new LogicalFunction { Id = "logical-function", Name = "Root Logical Function" };
            this.PhysicalSystem = new PhysicalComponent { Id = "physical-system", Name = "Physical System" };
            this.PhysicalFunction = new PhysicalFunction { Id = "physical-function", Name = "Root Physical Function" };
            this.Data = new DataPkg { Id = "data", Name = "Data" };

            var entities = new EntityPkg { Id = "entities", Name = "Entities" };
            entities.OwnedEntities.Add(this.Entity);
            var activities = new OperationalActivityPkg { Id = "activities", Name = "Activities" };
            activities.OwnedOperationalActivities.Add(this.Activity);
            this.OperationalAnalysis = new OperationalAnalysis { Id = "oa", Name = "Operational Analysis", OwnedEntityPkg = entities, OwnedFunctionPkg = activities };

            this.SystemComponents.OwnedSystemComponents.Add(this.System);
            var systemFunctions = new SystemFunctionPkg { Id = "system-functions", Name = "Functions" };
            systemFunctions.OwnedSystemFunctions.Add(this.SystemFunction);
            this.SystemAnalysis = new SystemAnalysis { Id = "sa", Name = "System Analysis", OwnedSystemComponentPkg = this.SystemComponents, OwnedFunctionPkg = systemFunctions, OwnedDataPkg = this.Data };

            this.LogicalComponents.OwnedLogicalComponents.Add(this.LogicalSystem);
            var logicalFunctions = new LogicalFunctionPkg { Id = "logical-functions", Name = "Functions" };
            logicalFunctions.OwnedLogicalFunctions.Add(this.LogicalFunction);
            this.LogicalArchitecture = new LogicalArchitecture { Id = "la", Name = "Logical Architecture", OwnedLogicalComponentPkg = this.LogicalComponents, OwnedFunctionPkg = logicalFunctions };

            var physicalComponents = new PhysicalComponentPkg { Id = "physical-components", Name = "Structure" };
            physicalComponents.OwnedPhysicalComponents.Add(this.PhysicalSystem);
            var physicalFunctions = new PhysicalFunctionPkg { Id = "physical-functions", Name = "Functions" };
            physicalFunctions.OwnedPhysicalFunctions.Add(this.PhysicalFunction);
            this.PhysicalArchitecture = new PhysicalArchitecture { Id = "pa", Name = "Physical Architecture", OwnedPhysicalComponentPkg = physicalComponents, OwnedFunctionPkg = physicalFunctions };

            this.Engineering = new SystemEngineering { Id = "engineering", Name = "Aircraft" };
            this.Engineering.OwnedArchitectures.Add(this.OperationalAnalysis);
            this.Engineering.OwnedArchitectures.Add(this.SystemAnalysis);
            this.Engineering.OwnedArchitectures.Add(this.LogicalArchitecture);
            this.Engineering.OwnedArchitectures.Add(this.PhysicalArchitecture);

            this.Project = new Project { Id = "project", Name = "Aircraft" };
            this.Project.OwnedModelRoots.Add(this.Engineering);

            this.AddPart(this.SystemComponents, this.System, "system-part");
            this.AddPart(this.LogicalComponents, this.LogicalSystem, "logical-system-part");
            this.AddPart(physicalComponents, this.PhysicalSystem, "physical-system-part");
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
        /// Gets the operational analysis.
        /// </summary>
        public OperationalAnalysis OperationalAnalysis { get; }

        /// <summary>
        /// Gets the system analysis.
        /// </summary>
        public SystemAnalysis SystemAnalysis { get; }

        /// <summary>
        /// Gets the logical architecture.
        /// </summary>
        public LogicalArchitecture LogicalArchitecture { get; }

        /// <summary>
        /// Gets the physical architecture.
        /// </summary>
        public PhysicalArchitecture PhysicalArchitecture { get; }

        /// <summary>
        /// Gets an entity of the operational analysis.
        /// </summary>
        public Entity Entity { get; }

        /// <summary>
        /// Gets an activity of the operational analysis.
        /// </summary>
        public OperationalActivity Activity { get; }

        /// <summary>
        /// Gets the component package of the system analysis.
        /// </summary>
        public SystemComponentPkg SystemComponents { get; }

        /// <summary>
        /// Gets the system of the system analysis.
        /// </summary>
        public SystemComponent System { get; }

        /// <summary>
        /// Gets the root function of the system analysis.
        /// </summary>
        public SystemFunction SystemFunction { get; }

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
        /// Gets the system of the physical architecture.
        /// </summary>
        public PhysicalComponent PhysicalSystem { get; }

        /// <summary>
        /// Gets the root function of the physical architecture.
        /// </summary>
        public PhysicalFunction PhysicalFunction { get; }

        /// <summary>
        /// Gets the data package of the system analysis.
        /// </summary>
        public DataPkg Data { get; }

        /// <summary>
        /// Adds a logical component next to the system of the logical architecture.
        /// </summary>
        /// <param name="id">the identifier, which is the name as well</param>
        /// <returns>the component</returns>
        public LogicalComponent AddLogicalComponent(string id)
        {
            var component = new LogicalComponent { Id = id, Name = id };
            this.LogicalComponents.OwnedLogicalComponents.Add(component);

            return component;
        }

        /// <summary>
        /// Adds a logical function inside the root function of the logical architecture.
        /// </summary>
        /// <param name="id">the identifier, which is the name as well</param>
        /// <returns>the function</returns>
        public LogicalFunction AddLogicalFunction(string id)
        {
            var function = new LogicalFunction { Id = id, Name = id };
            this.LogicalFunction.OwnedFunctions.Add(function);

            return function;
        }

        /// <summary>
        /// Adds a functional exchange to the root function of the logical architecture.
        /// </summary>
        /// <param name="id">the identifier</param>
        /// <param name="name">the name</param>
        /// <param name="source">the function the exchange leaves</param>
        /// <param name="target">the function the exchange arrives at</param>
        /// <param name="withPorts">whether the exchange gets a port on each function</param>
        /// <returns>the exchange</returns>
        public FunctionalExchange AddFunctionalExchange(string id, string name, LogicalFunction source, LogicalFunction target, bool withPorts = true)
        {
            var exchange = new FunctionalExchange { Id = id, Name = name, Source = source, Target = target };

            if (withPorts)
            {
                var output = new FunctionOutputPort { Id = id + "-out", Name = id + "-out" };
                source.Outputs.Add(output);
                var input = new FunctionInputPort { Id = id + "-in", Name = id + "-in" };
                target.Inputs.Add(input);
                exchange.Source = output;
                exchange.Target = input;
            }

            this.LogicalFunction.OwnedFunctionalExchanges.Add(exchange);

            return exchange;
        }

        /// <summary>
        /// Adds a component exchange between new ports of two components to the component package of the
        /// logical architecture.
        /// </summary>
        /// <param name="id">the identifier</param>
        /// <param name="name">the name</param>
        /// <param name="source">the component the exchange leaves</param>
        /// <param name="target">the component the exchange arrives at</param>
        /// <returns>the exchange</returns>
        public ComponentExchange AddComponentExchange(string id, string name, LogicalComponent source, LogicalComponent target)
        {
            var output = new ComponentPort { Id = id + "-out", Name = id + "-out", Orientation = OrientationPortKind.OUT };
            source.OwnedFeatures.Add(output);
            var input = new ComponentPort { Id = id + "-in", Name = id + "-in", Orientation = OrientationPortKind.IN };
            target.OwnedFeatures.Add(input);

            var exchange = new ComponentExchange { Id = id, Name = name, Kind = ComponentExchangeKind.FLOW, Source = output, Target = input };
            this.LogicalComponents.OwnedComponentExchanges.Add(exchange);

            return exchange;
        }

        /// <summary>
        /// Makes a reference of an element look like one that was read from a file and leads to an element of
        /// a file that is not loaded.
        /// </summary>
        /// <param name="owner">the element that has the reference</param>
        /// <param name="propertyName">the name of the reference property</param>
        /// <param name="prefix">the prefix of the namespace of the type</param>
        /// <param name="typeName">the name of the class the file gives for the target</param>
        public static void PointToUnloadedFile(IAurigaElement owner, string propertyName, string prefix, string typeName)
        {
            const string Identifier = "other.capella#missing";

            owner.SingleValueReferencePropertyIdentifiers[propertyName] = Identifier;
            owner.ReferenceTypes[Identifier] = new ReferenceType(prefix, "http://www.polarsys.org/capella/core/" + prefix + "/7.0.0", typeName);
        }

        /// <summary>
        /// Adds a part of a component to a component package.
        /// </summary>
        /// <param name="package">the component package</param>
        /// <param name="component">the component</param>
        /// <param name="id">the identifier of the part</param>
        private void AddPart(IComponentPkg package, IComponent component, string id)
        {
            package.OwnedParts.Add(new Part { Id = id, Name = component.Name, AbstractType = component });
        }
    }
}
