// ------------------------------------------------------------------------------------------------
// <copyright file="JustificationModel.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Tests.Rules.Justification
{
    using Auriga.Model.Capellamodeller;
    using Auriga.Model.Cs;
    using Auriga.Model.Ctx;
    using Auriga.Model.Epbs;
    using Auriga.Model.Fa;
    using Auriga.Model.Information;
    using Auriga.Model.La;
    using Auriga.Model.Oa;
    using Auriga.Model.Pa;

    /// <summary>
    /// A small model with the five engineering levels, each with a root function and a root component where
    /// the level has them, that the tests of the justification rules extend.
    /// </summary>
    internal sealed class JustificationModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="JustificationModel"/> class.
        /// </summary>
        public JustificationModel()
        {
            this.Entities = new EntityPkg { Id = "entities", Name = "Operational Entities" };
            this.RootActivity = new OperationalActivity { Id = "rootActivity", Name = "Root Operational Activity" };
            var activities = new OperationalActivityPkg { Id = "activities", Name = "Operational Activities" };
            activities.OwnedOperationalActivities.Add(this.RootActivity);
            this.Operational = new OperationalAnalysis { Id = "oa", Name = "Operational Analysis", OwnedEntityPkg = this.Entities, OwnedFunctionPkg = activities };

            this.SystemComponents = new SystemComponentPkg { Id = "systemComponents", Name = "Structure" };
            this.System = new SystemComponent { Id = "system", Name = "System" };
            this.SystemComponents.OwnedSystemComponents.Add(this.System);
            this.RootSystemFunction = new SystemFunction { Id = "rootSystemFunction", Name = "Root System Function" };
            var systemFunctions = new SystemFunctionPkg { Id = "systemFunctions", Name = "System Functions" };
            systemFunctions.OwnedSystemFunctions.Add(this.RootSystemFunction);
            this.Analysis = new SystemAnalysis { Id = "sa", Name = "System Analysis", OwnedSystemComponentPkg = this.SystemComponents, OwnedFunctionPkg = systemFunctions };

            this.LogicalComponents = new LogicalComponentPkg { Id = "logicalComponents", Name = "Structure" };
            this.LogicalSystem = new LogicalComponent { Id = "logicalSystem", Name = "Logical System" };
            this.LogicalComponents.OwnedLogicalComponents.Add(this.LogicalSystem);
            this.RootLogicalFunction = new LogicalFunction { Id = "rootLogicalFunction", Name = "Root Logical Function" };
            var logicalFunctions = new LogicalFunctionPkg { Id = "logicalFunctions", Name = "Logical Functions" };
            logicalFunctions.OwnedLogicalFunctions.Add(this.RootLogicalFunction);
            this.LogicalInterfaces = new InterfacePkg { Id = "logicalInterfaces", Name = "Interfaces" };
            this.Logical = new LogicalArchitecture { Id = "la", Name = "Logical Architecture", OwnedLogicalComponentPkg = this.LogicalComponents, OwnedFunctionPkg = logicalFunctions, OwnedInterfacePkg = this.LogicalInterfaces };

            this.PhysicalComponents = new PhysicalComponentPkg { Id = "physicalComponents", Name = "Structure" };
            this.PhysicalSystem = new PhysicalComponent { Id = "physicalSystem", Name = "Physical System" };
            this.PhysicalComponents.OwnedPhysicalComponents.Add(this.PhysicalSystem);
            this.RootPhysicalFunction = new PhysicalFunction { Id = "rootPhysicalFunction", Name = "Root Physical Function" };
            var physicalFunctions = new PhysicalFunctionPkg { Id = "physicalFunctions", Name = "Physical Functions" };
            physicalFunctions.OwnedPhysicalFunctions.Add(this.RootPhysicalFunction);
            this.PhysicalInterfaces = new InterfacePkg { Id = "physicalInterfaces", Name = "Interfaces" };
            this.Physical = new PhysicalArchitecture { Id = "pa", Name = "Physical Architecture", OwnedPhysicalComponentPkg = this.PhysicalComponents, OwnedFunctionPkg = physicalFunctions, OwnedInterfacePkg = this.PhysicalInterfaces };

            this.Items = new ConfigurationItemPkg { Id = "items", Name = "Structure" };
            this.Breakdown = new EPBSArchitecture { Id = "epbs", Name = "EPBS Architecture", OwnedConfigurationItemPkg = this.Items };

            this.Engineering = new SystemEngineering { Id = "engineering", Name = "Model" };
            this.Engineering.OwnedArchitectures.Add(this.Operational);
            this.Engineering.OwnedArchitectures.Add(this.Analysis);
            this.Engineering.OwnedArchitectures.Add(this.Logical);
            this.Engineering.OwnedArchitectures.Add(this.Physical);
            this.Engineering.OwnedArchitectures.Add(this.Breakdown);

            this.Project = new Project { Id = "project", Name = "Model" };
            this.Project.OwnedModelRoots.Add(this.Engineering);
        }

        /// <summary>
        /// Gets the project, the root of the model.
        /// </summary>
        public Project Project { get; }

        /// <summary>
        /// Gets the system engineering that holds the five levels.
        /// </summary>
        public SystemEngineering Engineering { get; }

        /// <summary>
        /// Gets the operational analysis.
        /// </summary>
        public OperationalAnalysis Operational { get; }

        /// <summary>
        /// Gets the package of the entities.
        /// </summary>
        public EntityPkg Entities { get; }

        /// <summary>
        /// Gets the root operational activity.
        /// </summary>
        public OperationalActivity RootActivity { get; }

        /// <summary>
        /// Gets the system analysis.
        /// </summary>
        public SystemAnalysis Analysis { get; }

        /// <summary>
        /// Gets the package of the system components.
        /// </summary>
        public SystemComponentPkg SystemComponents { get; }

        /// <summary>
        /// Gets the system: the root component of the system analysis.
        /// </summary>
        public SystemComponent System { get; }

        /// <summary>
        /// Gets the root system function.
        /// </summary>
        public SystemFunction RootSystemFunction { get; }

        /// <summary>
        /// Gets the logical architecture.
        /// </summary>
        public LogicalArchitecture Logical { get; }

        /// <summary>
        /// Gets the package of the logical components.
        /// </summary>
        public LogicalComponentPkg LogicalComponents { get; }

        /// <summary>
        /// Gets the root component of the logical architecture.
        /// </summary>
        public LogicalComponent LogicalSystem { get; }

        /// <summary>
        /// Gets the root logical function.
        /// </summary>
        public LogicalFunction RootLogicalFunction { get; }

        /// <summary>
        /// Gets the package of the interfaces of the logical architecture.
        /// </summary>
        public InterfacePkg LogicalInterfaces { get; }

        /// <summary>
        /// Gets the physical architecture.
        /// </summary>
        public PhysicalArchitecture Physical { get; }

        /// <summary>
        /// Gets the package of the physical components.
        /// </summary>
        public PhysicalComponentPkg PhysicalComponents { get; }

        /// <summary>
        /// Gets the root component of the physical architecture.
        /// </summary>
        public PhysicalComponent PhysicalSystem { get; }

        /// <summary>
        /// Gets the root physical function.
        /// </summary>
        public PhysicalFunction RootPhysicalFunction { get; }

        /// <summary>
        /// Gets the package of the interfaces of the physical architecture.
        /// </summary>
        public InterfacePkg PhysicalInterfaces { get; }

        /// <summary>
        /// Gets the product breakdown.
        /// </summary>
        public EPBSArchitecture Breakdown { get; }

        /// <summary>
        /// Gets the package of the configuration items.
        /// </summary>
        public ConfigurationItemPkg Items { get; }

        /// <summary>
        /// Makes a component realize another component.
        /// </summary>
        /// <param name="realizing">the component of the later level</param>
        /// <param name="realized">the component of the earlier level</param>
        public static void Realize(IComponent realizing, IComponent realized)
        {
            realizing.OwnedComponentRealizations.Add(new ComponentRealization { Id = $"{realizing.Id}-realizes-{realized.Id}", SourceElement = realizing, TargetElement = realized });
        }

        /// <summary>
        /// Makes a function realize another function.
        /// </summary>
        /// <param name="realizing">the function of the later level</param>
        /// <param name="realized">the function of the earlier level</param>
        public static void Realize(IAbstractFunction realizing, IAbstractFunction realized)
        {
            realizing.OwnedFunctionRealizations.Add(new FunctionRealization { Id = $"{realizing.Id}-realizes-{realized.Id}", SourceElement = realizing, TargetElement = realized });
        }

        /// <summary>
        /// Makes a functional exchange realize another functional exchange.
        /// </summary>
        /// <param name="realizing">the exchange of the later level</param>
        /// <param name="realized">the exchange of the earlier level</param>
        public static void Realize(FunctionalExchange realizing, FunctionalExchange realized)
        {
            realizing.OwnedFunctionalExchangeRealizations.Add(new FunctionalExchangeRealization { Id = $"{realizing.Id}-realizes-{realized.Id}", SourceElement = realizing, TargetElement = realized });
        }

        /// <summary>
        /// Adds a functional exchange between two functions, with a port at each end, to the first function.
        /// </summary>
        /// <param name="source">the function the exchange leaves</param>
        /// <param name="target">the function the exchange arrives at</param>
        /// <param name="name">the name, which is the identifier as well</param>
        /// <returns>the exchange</returns>
        public static FunctionalExchange AddExchange(IAbstractFunction source, IAbstractFunction target, string name)
        {
            var output = new FunctionOutputPort { Id = name + "-out", Name = "out" };
            source.Outputs.Add(output);

            var input = new FunctionInputPort { Id = name + "-in", Name = "in" };
            target.Inputs.Add(input);

            var exchange = new FunctionalExchange { Id = name, Name = name, Source = output, Target = input };
            source.OwnedFunctionalExchanges.Add(exchange);

            return exchange;
        }

        /// <summary>
        /// Adds a component port to a component.
        /// </summary>
        /// <param name="component">the component</param>
        /// <param name="name">the name, which is the identifier as well</param>
        /// <returns>the port</returns>
        public static ComponentPort AddPort(IComponent component, string name)
        {
            var port = new ComponentPort { Id = name, Name = name };
            component.OwnedFeatures.Add(port);

            return port;
        }

        /// <summary>
        /// Adds a part to a component.
        /// </summary>
        /// <param name="parent">the component that holds the part</param>
        /// <param name="type">the component the part stands for</param>
        public static void AddPart(IComponent parent, IComponent type)
        {
            parent.OwnedFeatures.Add(new Part { Id = type.Id + "-part", Name = type.Name, AbstractType = type });
        }

        /// <summary>
        /// Adds an actor to the system analysis.
        /// </summary>
        /// <param name="name">the name, which is the identifier as well</param>
        /// <returns>the actor</returns>
        public SystemComponent AddSystemActor(string name)
        {
            var actor = new SystemComponent { Id = name, Name = name, Actor = true };
            this.SystemComponents.OwnedSystemComponents.Add(actor);

            return actor;
        }

        /// <summary>
        /// Adds a logical component to the root component of the logical architecture, with its part.
        /// </summary>
        /// <param name="name">the name, which is the identifier as well</param>
        /// <returns>the component</returns>
        public LogicalComponent AddLogicalComponent(string name)
        {
            var component = new LogicalComponent { Id = name, Name = name };
            this.LogicalSystem.OwnedLogicalComponents.Add(component);
            AddPart(this.LogicalSystem, component);

            return component;
        }

        /// <summary>
        /// Adds a physical component to the root component of the physical architecture, with its part.
        /// </summary>
        /// <param name="name">the name, which is the identifier as well</param>
        /// <param name="actor">whether the component is an actor</param>
        /// <returns>the component</returns>
        public PhysicalComponent AddPhysicalComponent(string name, bool actor = false)
        {
            var component = new PhysicalComponent { Id = name, Name = name, Actor = actor, Nature = PhysicalComponentNature.NODE };
            this.PhysicalSystem.OwnedPhysicalComponents.Add(component);
            AddPart(this.PhysicalSystem, component);

            return component;
        }

        /// <summary>
        /// Adds a system function to the root system function.
        /// </summary>
        /// <param name="name">the name, which is the identifier as well</param>
        /// <returns>the function</returns>
        public SystemFunction AddSystemFunction(string name)
        {
            var function = new SystemFunction { Id = "system-" + name, Name = name };
            this.RootSystemFunction.OwnedFunctions.Add(function);

            return function;
        }

        /// <summary>
        /// Adds a logical function to the root logical function.
        /// </summary>
        /// <param name="name">the name, which is the identifier as well</param>
        /// <returns>the function</returns>
        public LogicalFunction AddLogicalFunction(string name)
        {
            var function = new LogicalFunction { Id = "logical-" + name, Name = name };
            this.RootLogicalFunction.OwnedFunctions.Add(function);

            return function;
        }

        /// <summary>
        /// Adds a physical function to the root physical function.
        /// </summary>
        /// <param name="name">the name, which is the identifier as well</param>
        /// <returns>the function</returns>
        public PhysicalFunction AddPhysicalFunction(string name)
        {
            var function = new PhysicalFunction { Id = "physical-" + name, Name = name };
            this.RootPhysicalFunction.OwnedFunctions.Add(function);

            return function;
        }

        /// <summary>
        /// Adds an interface to the logical architecture.
        /// </summary>
        /// <param name="name">the name, which is the identifier as well</param>
        /// <returns>the interface</returns>
        public Interface AddLogicalInterface(string name)
        {
            var element = new Interface { Id = name, Name = name };
            this.LogicalInterfaces.OwnedInterfaces.Add(element);

            return element;
        }

        /// <summary>
        /// Adds an interface to the physical architecture.
        /// </summary>
        /// <param name="name">the name, which is the identifier as well</param>
        /// <returns>the interface</returns>
        public Interface AddPhysicalInterface(string name)
        {
            var element = new Interface { Id = name, Name = name };
            this.PhysicalInterfaces.OwnedInterfaces.Add(element);

            return element;
        }
    }
}
