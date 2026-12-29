// ------------------------------------------------------------------------------------------------
// <copyright file="FaDerivedExtensionsTestFixture.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Extensions.Tests
{
    using System.Linq;

    using Auriga.Core;
    using Auriga.Model.Capellacommon;
    using Auriga.Model.Cs;
    using Auriga.Model.Ctx;
    using Auriga.Model.Fa;
    using Auriga.Model.Information;
    using Auriga.Model.Interaction;
    using Auriga.Model.La;
    using Auriga.Model.Oa;
    using Auriga.Model.Pa;

    using NUnit.Framework;

    /// <summary>
    /// Suite of tests for the <see cref="FaDerived"/> class.
    /// </summary>
    [TestFixture]
    public class FaDerivedExtensionsTestFixture
    {
        [Test]
        public void Verify_that_the_allocations_of_functions_to_blocks_are_found()
        {
            var block = new LogicalComponent { Id = "block" };
            var function = new LogicalFunction { Id = "function" };
            var other = new LogicalFunction { Id = "other" };
            var allocation = new ComponentFunctionalAllocation { Id = "allocation", SourceElement = block, TargetElement = function };
            var dangling = new ComponentFunctionalAllocation { Id = "dangling", SourceElement = block };
            block.OwnedFunctionalAllocation.Add(allocation);
            block.OwnedFunctionalAllocation.Add(dangling);

            var index = IndexOf(block, function, other);

            Assert.Multiple(() =>
            {
                Assert.That(function.QueryComponentFunctionalAllocations(index), Is.EqualTo(new[] { allocation }));
                Assert.That(function.QueryAllocationBlocks(index), Is.EqualTo(new[] { block }));
                Assert.That(other.QueryComponentFunctionalAllocations(index), Is.Empty);
                Assert.That(other.QueryAllocationBlocks(index), Is.Empty);
                Assert.That(block.QueryFunctionalAllocations(index), Is.EqualTo(new[] { allocation, dangling }));
                Assert.That(block.QueryAllocatedFunctions(index), Is.EqualTo(new[] { function }));
                Assert.That(allocation.QueryBlock(index), Is.SameAs(block));
                Assert.That(allocation.QueryFunction(index), Is.SameAs(function));
                Assert.That(dangling.QueryFunction(index), Is.Null);
                Assert.That(new ComponentFunctionalAllocation().QueryBlock(index), Is.Null);
            });
        }

        [Test]
        public void Verify_that_the_realizations_of_a_function_are_found()
        {
            var realizing = new LogicalFunction { Id = "realizing" };
            var realized = new SystemFunction { Id = "realized" };
            var realization = new FunctionRealization { Id = "realization", SourceElement = realizing, TargetElement = realized };
            realizing.OwnedFunctionRealizations.Add(realization);

            var index = IndexOf(realizing, realized);

            Assert.Multiple(() =>
            {
                Assert.That(realizing.QueryOutFunctionRealizations(index), Is.EqualTo(new[] { realization }));
                Assert.That(realizing.QueryInFunctionRealizations(index), Is.Empty);
                Assert.That(realized.QueryInFunctionRealizations(index), Is.EqualTo(new[] { realization }));
                Assert.That(realized.QueryOutFunctionRealizations(index), Is.Empty);
                Assert.That(realization.QueryAllocatingFunction(index), Is.SameAs(realizing));
                Assert.That(realization.QueryAllocatedFunction(index), Is.SameAs(realized));
                Assert.That(new FunctionRealization().QueryAllocatingFunction(index), Is.Null);
                Assert.That(new FunctionRealization().QueryAllocatedFunction(index), Is.Null);
            });
        }

        [Test]
        public void Verify_that_the_capabilities_and_the_chains_that_involve_a_function_are_found()
        {
            var function = new LogicalFunction { Id = "function" };
            var other = new LogicalFunction { Id = "other" };
            var capability = new Capability { Id = "capability" };
            var capabilityRealization = new CapabilityRealization { Id = "capabilityRealization" };
            var chain = new FunctionalChain { Id = "chain" };
            capability.OwnedAbstractFunctionAbstractCapabilityInvolvements.Add(new AbstractFunctionAbstractCapabilityInvolvement { Id = "1", Involved = function });
            capabilityRealization.OwnedAbstractFunctionAbstractCapabilityInvolvements.Add(new AbstractFunctionAbstractCapabilityInvolvement { Id = "2", Involved = function });
            capability.OwnedFunctionalChainAbstractCapabilityInvolvements.Add(new FunctionalChainAbstractCapabilityInvolvement { Id = "3", Involved = chain });
            capabilityRealization.OwnedFunctionalChainAbstractCapabilityInvolvements.Add(new FunctionalChainAbstractCapabilityInvolvement { Id = "4", Involved = chain });
            chain.OwnedFunctionalChainInvolvements.Add(new FunctionalChainInvolvementFunction { Id = "5", Involved = function });
            chain.OwnedFunctionalChainInvolvements.Add(new FunctionalChainInvolvementFunction { Id = "6", Involved = function });

            var index = IndexOf(function, other, capability, capabilityRealization, chain);

            Assert.Multiple(() =>
            {
                Assert.That(function.QueryInvolvingCapabilities(index), Is.EqualTo(new[] { capability }));
                Assert.That(function.QueryInvolvingCapabilityRealizations(index), Is.EqualTo(new[] { capabilityRealization }));
                Assert.That(function.QueryInvolvingFunctionalChains(index), Is.EqualTo(new[] { chain }));
                Assert.That(other.QueryInvolvingCapabilities(index), Is.Empty);
                Assert.That(other.QueryInvolvingCapabilityRealizations(index), Is.Empty);
                Assert.That(other.QueryInvolvingFunctionalChains(index), Is.Empty);
                Assert.That(chain.QueryInvolvingCapabilities(index), Is.EqualTo(new[] { capability }));
                Assert.That(chain.QueryInvolvingCapabilityRealizations(index), Is.EqualTo(new[] { capabilityRealization }));
                Assert.That(new FunctionalChain().QueryInvolvingCapabilities(index), Is.Empty);
                Assert.That(new FunctionalChain().QueryInvolvingCapabilityRealizations(index), Is.Empty);
            });
        }

        [Test]
        public void Verify_that_the_behaviour_of_a_function_is_found()
        {
            var specification = new FunctionSpecification { Id = "specification" };
            var subSpecification = new FunctionSpecification { Id = "subSpecification" };
            var stateMachine = new StateMachine { Id = "stateMachine" };
            var specified = new LogicalFunction { Id = "specified", Behavior = subSpecification };
            var withStates = new LogicalFunction { Id = "withStates", Behavior = stateMachine };
            specification.OwnedNodes.Add(specified);
            specification.OwnedNodes.Add(withStates);

            var index = IndexOf(specification, subSpecification, stateMachine);

            Assert.Multiple(() =>
            {
                Assert.That(specified.QueryLinkedFunctionSpecification(index), Is.SameAs(subSpecification));
                Assert.That(specified.QueryLinkedStateMachine(index), Is.Null);
                Assert.That(withStates.QueryLinkedStateMachine(index), Is.SameAs(stateMachine));
                Assert.That(withStates.QueryLinkedFunctionSpecification(index), Is.Null);
                Assert.That(specification.QuerySubFunctionSpecifications(index), Is.EqualTo(new[] { subSpecification }));
                Assert.That(subSpecification.QuerySubFunctionSpecifications(index), Is.Empty);
            });
        }

        [Test]
        public void Verify_that_the_sub_functions_of_a_function_are_found()
        {
            var root = new LogicalFunction { Id = "root" };
            var owned = new LogicalFunction { Id = "owned" };
            var package = new LogicalFunctionPkg { Id = "package" };
            var inPackage = new LogicalFunction { Id = "inPackage" };
            var belowInPackage = new LogicalFunction { Id = "belowInPackage" };
            var nested = new LogicalFunctionPkg { Id = "nested" };
            var inNested = new LogicalFunction { Id = "inNested" };
            root.OwnedFunctions.Add(owned);
            root.OwnedLogicalFunctionPkgs.Add(package);
            package.OwnedLogicalFunctionPkgs.Add(nested);
            package.OwnedLogicalFunctions.Add(inPackage);
            inPackage.OwnedFunctions.Add(belowInPackage);
            nested.OwnedLogicalFunctions.Add(inNested);

            var index = IndexOf(root);

            Assert.Multiple(() =>
            {
                Assert.That(root.QuerySubFunctions(index), Is.EqualTo(new[] { owned, inPackage, inNested }));
                Assert.That(inPackage.QuerySubFunctions(index), Is.EqualTo(new[] { belowInPackage }));
                Assert.That(owned.QuerySubFunctions(index), Is.Empty);
            });
        }

        [Test]
        public void Verify_that_the_sub_functions_are_found_at_every_level()
        {
            var activity = new OperationalActivity { Id = "activity" };
            var activityPkg = new OperationalActivityPkg { Id = "activityPkg" };
            var nestedActivityPkg = new OperationalActivityPkg { Id = "nestedActivityPkg" };
            var subActivity = new OperationalActivity { Id = "subActivity" };
            activity.OwnedOperationalActivityPkgs.Add(activityPkg);
            activityPkg.OwnedOperationalActivityPkgs.Add(nestedActivityPkg);
            nestedActivityPkg.OwnedOperationalActivities.Add(subActivity);

            var systemFunction = new SystemFunction { Id = "systemFunction" };
            var systemFunctionPkg = new SystemFunctionPkg { Id = "systemFunctionPkg" };
            var nestedSystemFunctionPkg = new SystemFunctionPkg { Id = "nestedSystemFunctionPkg" };
            var subSystemFunction = new SystemFunction { Id = "subSystemFunction" };
            systemFunction.OwnedSystemFunctionPkgs.Add(systemFunctionPkg);
            systemFunctionPkg.OwnedSystemFunctionPkgs.Add(nestedSystemFunctionPkg);
            nestedSystemFunctionPkg.OwnedSystemFunctions.Add(subSystemFunction);

            var physicalFunction = new PhysicalFunction { Id = "physicalFunction" };
            var physicalFunctionPkg = new PhysicalFunctionPkg { Id = "physicalFunctionPkg" };
            var nestedPhysicalFunctionPkg = new PhysicalFunctionPkg { Id = "nestedPhysicalFunctionPkg" };
            var subPhysicalFunction = new PhysicalFunction { Id = "subPhysicalFunction" };
            physicalFunction.OwnedPhysicalFunctionPkgs.Add(physicalFunctionPkg);
            physicalFunctionPkg.OwnedPhysicalFunctionPkgs.Add(nestedPhysicalFunctionPkg);
            nestedPhysicalFunctionPkg.OwnedPhysicalFunctions.Add(subPhysicalFunction);

            var index = IndexOf(activity, systemFunction, physicalFunction);

            Assert.Multiple(() =>
            {
                Assert.That(activity.QuerySubFunctions(index), Is.EqualTo(new[] { subActivity }));
                Assert.That(systemFunction.QuerySubFunctions(index), Is.EqualTo(new[] { subSystemFunction }));
                Assert.That(physicalFunction.QuerySubFunctions(index), Is.EqualTo(new[] { subPhysicalFunction }));
            });
        }

        [Test]
        public void Verify_that_the_ends_of_a_component_exchange_are_found()
        {
            var sourcePort = new ComponentPort { Id = "sourcePort" };
            var targetPort = new ComponentPort { Id = "targetPort" };
            var unused = new ComponentPort { Id = "unused" };
            var targetPart = new Part { Id = "targetPart" };
            var end = new ComponentExchangeEnd { Id = "end", Part = targetPart, Port = targetPort };
            var exchange = new ComponentExchange { Id = "exchange", Source = sourcePort, Target = end };
            exchange.OwnedComponentExchangeEnds.Add(end);
            var loop = new ComponentExchange { Id = "loop", Source = sourcePort, Target = sourcePort };
            var betweenParts = new ComponentExchange { Id = "betweenParts", Source = targetPart, Target = targetPart };

            var index = IndexOf(sourcePort, targetPort, unused, targetPart, exchange, loop, betweenParts);

            Assert.Multiple(() =>
            {
                Assert.That(exchange.QuerySourcePort(index), Is.SameAs(sourcePort));
                Assert.That(exchange.QuerySourcePart(index), Is.Null);
                Assert.That(exchange.QueryTargetPort(index), Is.SameAs(targetPort));
                Assert.That(exchange.QueryTargetPart(index), Is.SameAs(targetPart));
                Assert.That(betweenParts.QuerySourcePart(index), Is.SameAs(targetPart));
                Assert.That(betweenParts.QueryTargetPart(index), Is.SameAs(targetPart));
                Assert.That(betweenParts.QuerySourcePort(index), Is.Null);
                Assert.That(betweenParts.QueryTargetPort(index), Is.Null);
                Assert.That(new ComponentExchange().QuerySourcePart(index), Is.Null);
                Assert.That(sourcePort.QueryComponentExchanges(index), Is.EqualTo(new[] { exchange, loop }));
                Assert.That(targetPort.QueryComponentExchanges(index), Is.EqualTo(new[] { exchange }));
                Assert.That(unused.QueryComponentExchanges(index), Is.Empty);
            });
        }

        [Test]
        public void Verify_that_the_realizations_and_the_allocations_of_a_component_exchange_are_found()
        {
            var realizing = new ComponentExchange { Id = "realizing" };
            var realized = new ComponentExchange { Id = "realized" };
            var functionalExchange = new FunctionalExchange { Id = "functionalExchange" };
            var physicalLink = new PhysicalLink { Id = "physicalLink" };
            var category = new ComponentExchangeCategory { Id = "category" };
            var realization = new ComponentExchangeRealization { Id = "realization", SourceElement = realizing, TargetElement = realized };
            var allocation = new ComponentExchangeFunctionalExchangeAllocation { Id = "allocation", SourceElement = realizing, TargetElement = functionalExchange };
            var linkAllocation = new ComponentExchangeAllocation { Id = "linkAllocation", SourceElement = physicalLink, TargetElement = realizing };
            realizing.OwnedComponentExchangeRealizations.Add(realization);
            realizing.OwnedComponentExchangeFunctionalExchangeAllocations.Add(allocation);
            physicalLink.OwnedComponentExchangeAllocations.Add(linkAllocation);
            category.Exchanges.Add(realizing);

            var index = IndexOf(realizing, realized, functionalExchange, physicalLink, category);

            Assert.Multiple(() =>
            {
                Assert.That(realizing.QueryOutgoingComponentExchangeRealizations(index), Is.EqualTo(new[] { realization }));
                Assert.That(realizing.QueryIncomingComponentExchangeRealizations(index), Is.Empty);
                Assert.That(realized.QueryIncomingComponentExchangeRealizations(index), Is.EqualTo(new[] { realization }));
                Assert.That(realized.QueryOutgoingComponentExchangeRealizations(index), Is.Empty);
                Assert.That(realizing.QueryRealizedComponentExchanges(index), Is.EqualTo(new[] { realized }));
                Assert.That(realizing.QueryRealizingComponentExchanges(index), Is.Empty);
                Assert.That(realized.QueryRealizingComponentExchanges(index), Is.EqualTo(new[] { realizing }));
                Assert.That(realized.QueryRealizedComponentExchanges(index), Is.Empty);
                Assert.That(realization.QueryAllocatingComponentExchange(index), Is.SameAs(realizing));
                Assert.That(realization.QueryAllocatedComponentExchange(index), Is.SameAs(realized));
                Assert.That(new ComponentExchangeRealization().QueryAllocatingComponentExchange(index), Is.Null);
                Assert.That(new ComponentExchangeRealization().QueryAllocatedComponentExchange(index), Is.Null);

                Assert.That(realizing.QueryOutgoingExchangeSpecificationRealizations(index), Is.EqualTo(new[] { realization }));
                Assert.That(realizing.QueryIncomingExchangeSpecificationRealizations(index), Is.Empty);
                Assert.That(realized.QueryIncomingExchangeSpecificationRealizations(index), Is.EqualTo(new[] { realization }));
                Assert.That(realization.QueryRealizingExchangeSpecification(index), Is.SameAs(realizing));
                Assert.That(realization.QueryRealizedExchangeSpecification(index), Is.SameAs(realized));
                Assert.That(new ComponentExchangeRealization().QueryRealizingExchangeSpecification(index), Is.Null);
                Assert.That(new ComponentExchangeRealization().QueryRealizedExchangeSpecification(index), Is.Null);

                Assert.That(realizing.QueryOutgoingComponentExchangeFunctionalExchangeAllocations(index), Is.EqualTo(new[] { allocation }));
                Assert.That(realizing.QueryAllocatedFunctionalExchanges(index), Is.EqualTo(new[] { functionalExchange }));
                Assert.That(realized.QueryAllocatedFunctionalExchanges(index), Is.Empty);
                Assert.That(allocation.QueryAllocatingComponentExchange(index), Is.SameAs(realizing));
                Assert.That(allocation.QueryAllocatedFunctionalExchange(index), Is.SameAs(functionalExchange));
                Assert.That(new ComponentExchangeFunctionalExchangeAllocation().QueryAllocatingComponentExchange(index), Is.Null);
                Assert.That(new ComponentExchangeFunctionalExchangeAllocation().QueryAllocatedFunctionalExchange(index), Is.Null);
                Assert.That(functionalExchange.QueryIncomingComponentExchangeFunctionalExchangeRealizations(index), Is.EqualTo(new[] { allocation }));
                Assert.That(functionalExchange.QueryAllocatingComponentExchanges(index), Is.EqualTo(new[] { realizing }));
                Assert.That(new FunctionalExchange().QueryAllocatingComponentExchanges(index), Is.Empty);

                Assert.That(realizing.QueryAllocatorPhysicalLinks(index), Is.EqualTo(new[] { physicalLink }));
                Assert.That(realized.QueryAllocatorPhysicalLinks(index), Is.Empty);
                Assert.That(physicalLink.QueryAllocatedComponentExchanges(index), Is.EqualTo(new[] { realizing }));
                Assert.That(new PhysicalLink().QueryAllocatedComponentExchanges(index), Is.Empty);
                Assert.That(linkAllocation.QueryComponentExchangeAllocated(index), Is.SameAs(realizing));
                Assert.That(linkAllocation.QueryComponentExchangeAllocator(index), Is.SameAs(physicalLink));
                Assert.That(new ComponentExchangeAllocation().QueryComponentExchangeAllocated(index), Is.Null);
                Assert.That(new ComponentExchangeAllocation().QueryComponentExchangeAllocator(index), Is.Null);

                Assert.That(realizing.QueryCategories(index), Is.EqualTo(new[] { category }));
                Assert.That(realized.QueryCategories(index), Is.Empty);
            });
        }

        [Test]
        public void Verify_that_the_delegations_of_a_component_port_are_found()
        {
            var outer = new ComponentPort { Id = "outer" };
            var inner = new ComponentPort { Id = "inner" };
            var peer = new ComponentPort { Id = "peer" };
            var delegation = new ComponentExchange { Id = "delegation", Kind = ComponentExchangeKind.DELEGATION, Source = outer, Target = inner };
            var flow = new ComponentExchange { Id = "flow", Kind = ComponentExchangeKind.FLOW, Source = outer, Target = peer };

            var index = IndexOf(outer, inner, peer, delegation, flow);

            Assert.Multiple(() =>
            {
                Assert.That(outer.QueryDelegatedComponentPorts(index), Is.EqualTo(new[] { inner }));
                Assert.That(outer.QueryDelegatingComponentPorts(index), Is.Empty);
                Assert.That(inner.QueryDelegatingComponentPorts(index), Is.EqualTo(new[] { outer }));
                Assert.That(inner.QueryDelegatedComponentPorts(index), Is.Empty);
                Assert.That(peer.QueryDelegatingComponentPorts(index), Is.Empty);
            });
        }

        [Test]
        public void Verify_that_the_allocations_and_the_realizations_of_ports_are_found()
        {
            var componentPort = new ComponentPort { Id = "componentPort" };
            var realizedComponentPort = new ComponentPort { Id = "realizedComponentPort" };
            var functionPort = new FunctionOutputPort { Id = "functionPort" };
            var realizedFunctionPort = new FunctionOutputPort { Id = "realizedFunctionPort" };
            var physicalPort = new PhysicalPort { Id = "physicalPort" };
            componentPort.OwnedPortAllocations.Add(new PortAllocation { Id = "1", SourceElement = componentPort, TargetElement = functionPort });
            componentPort.OwnedPortRealizations.Add(new PortRealization { Id = "2", SourceElement = componentPort, TargetElement = realizedComponentPort });
            componentPort.OwnedPortRealizations.Add(new PortRealization { Id = "3", SourceElement = componentPort, TargetElement = realizedComponentPort });
            functionPort.OwnedPortRealizations.Add(new PortRealization { Id = "4", SourceElement = functionPort, TargetElement = realizedFunctionPort });
            functionPort.OwnedPortRealizations.Add(new PortRealization { Id = "5", SourceElement = functionPort, TargetElement = realizedFunctionPort });
            var direct = new ComponentPortAllocation { Id = "direct", SourceElement = physicalPort, TargetElement = componentPort };
            var sourceEnd = new ComponentPortAllocationEnd { Id = "sourceEnd", Port = physicalPort };
            var targetEnd = new ComponentPortAllocationEnd { Id = "targetEnd", Port = componentPort };
            var throughEnds = new ComponentPortAllocation { Id = "throughEnds", SourceElement = sourceEnd, TargetElement = targetEnd };
            throughEnds.OwnedComponentPortAllocationEnds.Add(sourceEnd);
            throughEnds.OwnedComponentPortAllocationEnds.Add(targetEnd);
            physicalPort.OwnedComponentPortAllocations.Add(direct);
            physicalPort.OwnedComponentPortAllocations.Add(throughEnds);

            var index = IndexOf(componentPort, realizedComponentPort, functionPort, realizedFunctionPort, physicalPort);

            Assert.Multiple(() =>
            {
                Assert.That(componentPort.QueryAllocatedFunctionPorts(index), Is.EqualTo(new[] { functionPort }));
                Assert.That(realizedComponentPort.QueryAllocatedFunctionPorts(index), Is.Empty);
                Assert.That(functionPort.QueryAllocatorComponentPorts(index), Is.EqualTo(new[] { componentPort }));
                Assert.That(realizedFunctionPort.QueryAllocatorComponentPorts(index), Is.Empty);

                Assert.That(componentPort.QueryRealizedComponentPorts(index), Is.EqualTo(new[] { realizedComponentPort }));
                Assert.That(componentPort.QueryRealizingComponentPorts(index), Is.Empty);
                Assert.That(realizedComponentPort.QueryRealizingComponentPorts(index), Is.EqualTo(new[] { componentPort }));
                Assert.That(realizedComponentPort.QueryRealizedComponentPorts(index), Is.Empty);
                Assert.That(functionPort.QueryRealizedFunctionPorts(index), Is.EqualTo(new[] { realizedFunctionPort }));
                Assert.That(functionPort.QueryRealizingFunctionPorts(index), Is.Empty);
                Assert.That(realizedFunctionPort.QueryRealizingFunctionPorts(index), Is.EqualTo(new[] { functionPort }));
                Assert.That(realizedFunctionPort.QueryRealizedFunctionPorts(index), Is.Empty);

                Assert.That(componentPort.QueryAllocatingPhysicalPorts(index), Is.EqualTo(new[] { physicalPort }));
                Assert.That(realizedComponentPort.QueryAllocatingPhysicalPorts(index), Is.Empty);
                Assert.That(direct.QueryAllocatingPort(index), Is.SameAs(physicalPort));
                Assert.That(direct.QueryAllocatedPort(index), Is.SameAs(componentPort));
                Assert.That(throughEnds.QueryAllocatingPort(index), Is.SameAs(physicalPort));
                Assert.That(throughEnds.QueryAllocatedPort(index), Is.SameAs(componentPort));
                Assert.That(new ComponentPortAllocation().QueryAllocatingPort(index), Is.Null);
                Assert.That(new ComponentPortAllocation().QueryAllocatedPort(index), Is.Null);
                Assert.That(sourceEnd.QueryOwningComponentPortAllocation(index), Is.SameAs(throughEnds));
                Assert.That(new ComponentPortAllocationEnd().QueryOwningComponentPortAllocation(index), Is.Null);
            });
        }

        [Test]
        public void Verify_that_the_exchanges_of_an_exchange_link_are_found()
        {
            var link = new ExchangeLink { Id = "link" };
            var specification = new FunctionalExchangeSpecification { Id = "specification" };
            var functionalExchange = new FunctionalExchange { Id = "functionalExchange" };
            var containment = new ExchangeContainment { Id = "containment", Exchange = specification, Link = link };
            link.OwnedExchangeContainments.Add(containment);
            link.OwnedExchangeContainments.Add(new ExchangeContainment { Id = "empty", Link = link });
            specification.Link = containment;
            specification.Realizations.Add(functionalExchange);

            var index = IndexOf(link, specification, functionalExchange);

            Assert.Multiple(() =>
            {
                Assert.That(link.QueryExchanges(index), Is.EqualTo(new[] { specification }));
                Assert.That(new ExchangeLink().QueryExchanges(index), Is.Empty);
                Assert.That(specification.QueryContainingLink(index), Is.SameAs(link));
                Assert.That(new FunctionalExchangeSpecification().QueryContainingLink(index), Is.Null);
                Assert.That(specification.QueryFunctionalExchanges(index), Is.EqualTo(new[] { functionalExchange }));
                Assert.That(new FunctionalExchangeSpecification().QueryFunctionalExchanges(index), Is.Empty);
            });
        }

        [Test]
        public void Verify_that_the_ports_and_the_realizations_of_a_functional_exchange_are_found()
        {
            var source = new LogicalFunction { Id = "source" };
            var target = new LogicalFunction { Id = "target" };
            var output = new FunctionOutputPort { Id = "output" };
            var input = new FunctionInputPort { Id = "input" };
            source.Outputs.Add(output);
            target.Inputs.Add(input);
            var exchange = new FunctionalExchange { Id = "exchange", Source = output, Target = input };
            var withoutPorts = new FunctionalExchange { Id = "withoutPorts", Source = source, Target = target };
            var realized = new FunctionalExchange { Id = "realized" };
            var realization = new FunctionalExchangeRealization { Id = "realization", SourceElement = exchange, TargetElement = realized };
            exchange.OwnedFunctionalExchangeRealizations.Add(realization);
            source.OwnedFunctionalExchanges.Add(exchange);
            source.OwnedFunctionalExchanges.Add(withoutPorts);
            var category = new ExchangeCategory { Id = "category" };
            category.Exchanges.Add(exchange);
            var chain = new FunctionalChain { Id = "chain" };
            chain.OwnedFunctionalChainInvolvements.Add(new FunctionalChainInvolvementLink { Id = "1", Involved = exchange });
            chain.OwnedFunctionalChainInvolvements.Add(new FunctionalChainInvolvementLink { Id = "2", Involved = exchange });

            var index = IndexOf(source, target, realized, category, chain);

            Assert.Multiple(() =>
            {
                Assert.That(exchange.QuerySourceFunctionOutputPort(index), Is.SameAs(output));
                Assert.That(exchange.QueryTargetFunctionInputPort(index), Is.SameAs(input));
                Assert.That(withoutPorts.QuerySourceFunctionOutputPort(index), Is.Null);
                Assert.That(withoutPorts.QueryTargetFunctionInputPort(index), Is.Null);
                Assert.That(output.QueryOutgoingFunctionalExchanges(index), Is.EqualTo(new[] { exchange }));
                Assert.That(input.QueryIncomingFunctionalExchanges(index), Is.EqualTo(new[] { exchange }));
                Assert.That(new FunctionOutputPort().QueryOutgoingFunctionalExchanges(index), Is.Empty);
                Assert.That(new FunctionInputPort().QueryIncomingFunctionalExchanges(index), Is.Empty);

                Assert.That(exchange.QueryOutgoingFunctionalExchangeRealizations(index), Is.EqualTo(new[] { realization }));
                Assert.That(exchange.QueryIncomingFunctionalExchangeRealizations(index), Is.Empty);
                Assert.That(realized.QueryIncomingFunctionalExchangeRealizations(index), Is.EqualTo(new[] { realization }));
                Assert.That(realized.QueryOutgoingFunctionalExchangeRealizations(index), Is.Empty);
                Assert.That(exchange.QueryRealizedFunctionalExchanges(index), Is.EqualTo(new[] { realized }));
                Assert.That(exchange.QueryRealizingFunctionalExchanges(index), Is.Empty);
                Assert.That(realized.QueryRealizingFunctionalExchanges(index), Is.EqualTo(new[] { exchange }));
                Assert.That(realized.QueryRealizedFunctionalExchanges(index), Is.Empty);
                Assert.That(realization.QueryRealizingFunctionalExchange(index), Is.SameAs(exchange));
                Assert.That(realization.QueryRealizedFunctionalExchange(index), Is.SameAs(realized));
                Assert.That(new FunctionalExchangeRealization().QueryRealizingFunctionalExchange(index), Is.Null);
                Assert.That(new FunctionalExchangeRealization().QueryRealizedFunctionalExchange(index), Is.Null);

                Assert.That(exchange.QueryCategories(index), Is.EqualTo(new[] { category }));
                Assert.That(realized.QueryCategories(index), Is.Empty);
                Assert.That(exchange.QueryInvolvingFunctionalChains(index), Is.EqualTo(new[] { chain, chain }));
                Assert.That(realized.QueryInvolvingFunctionalChains(index), Is.Empty);
            });
        }

        [Test]
        public void Verify_that_the_involvements_of_a_functional_chain_are_found()
        {
            var block = new LogicalComponent { Id = "block" };
            var first = new LogicalFunction { Id = "first" };
            var second = new LogicalFunction { Id = "second" };
            var exchange = new FunctionalExchange { Id = "exchange" };
            var otherChain = new FunctionalChain { Id = "otherChain" };
            block.OwnedFunctionalAllocation.Add(new ComponentFunctionalAllocation { Id = "allocation", SourceElement = block, TargetElement = first });

            var chain = new FunctionalChain { Id = "chain" };
            var start = new FunctionalChainInvolvementFunction { Id = "start", Involved = first };
            var end = new FunctionalChainInvolvementFunction { Id = "end", Involved = second };
            var link = new FunctionalChainInvolvementLink { Id = "link", Involved = exchange, Source = start, Target = end };
            var reference = new FunctionalChainReference { Id = "reference", Involved = otherChain };
            var empty = new FunctionalChainInvolvementFunction { Id = "empty" };
            var unconnected = new FunctionalChainInvolvementLink { Id = "unconnected" };
            chain.OwnedFunctionalChainInvolvements.Add(start);
            chain.OwnedFunctionalChainInvolvements.Add(link);
            chain.OwnedFunctionalChainInvolvements.Add(end);
            chain.OwnedFunctionalChainInvolvements.Add(reference);
            chain.OwnedFunctionalChainInvolvements.Add(empty);
            chain.OwnedFunctionalChainInvolvements.Add(unconnected);

            var index = IndexOf(block, first, second, exchange, otherChain, chain);

            Assert.Multiple(() =>
            {
                Assert.That(chain.QueryInvolvedFunctionalChainInvolvements(index), Is.EqualTo(new IFunctionalChainInvolvement[] { start, link, end, reference, empty, unconnected }));
                Assert.That(chain.QueryInvolvedElements(index), Is.EqualTo(new object[] { first, exchange, second, otherChain }));
                Assert.That(chain.QueryInvolvedFunctions(index), Is.EqualTo(new[] { first, second }));
                Assert.That(chain.QueryEnactedFunctions(index), Is.EqualTo(new[] { first, second }));
                Assert.That(chain.QueryInvolvedFunctionalExchanges(index), Is.EqualTo(new[] { exchange }));
                Assert.That(chain.QueryEnactedFunctionalBlocks(index), Is.EqualTo(new[] { block }));
                Assert.That(chain.QueryFirstFunctionalChainInvolvements(index), Is.EqualTo(new IFunctionalChainInvolvement[] { start, reference }));
                Assert.That(otherChain.QueryInvolvedFunctionalChainInvolvements(index), Is.Empty);
                Assert.That(otherChain.QueryInvolvedElements(index), Is.Empty);
                Assert.That(otherChain.QueryEnactedFunctionalBlocks(index), Is.Empty);
                Assert.That(otherChain.QueryFirstFunctionalChainInvolvements(index), Is.Empty);

                Assert.That(start.QueryNextFunctionalChainInvolvements(index), Is.EqualTo(new[] { link }));
                Assert.That(start.QueryPreviousFunctionalChainInvolvements(index), Is.Empty);
                Assert.That(link.QueryNextFunctionalChainInvolvements(index), Is.EqualTo(new[] { end }));
                Assert.That(link.QueryPreviousFunctionalChainInvolvements(index), Is.EqualTo(new[] { start }));
                Assert.That(end.QueryPreviousFunctionalChainInvolvements(index), Is.EqualTo(new[] { link }));
                Assert.That(end.QueryNextFunctionalChainInvolvements(index), Is.Empty);
                Assert.That(unconnected.QueryNextFunctionalChainInvolvements(index), Is.Empty);
                Assert.That(unconnected.QueryPreviousFunctionalChainInvolvements(index), Is.Empty);
                Assert.That(reference.QueryNextFunctionalChainInvolvements(index), Is.Empty);
                Assert.That(reference.QueryPreviousFunctionalChainInvolvements(index), Is.Empty);

                Assert.That(start.QueryOutgoingInvolvementLinks(index), Is.EqualTo(new[] { link }));
                Assert.That(start.QueryIncomingInvolvementLinks(index), Is.Empty);
                Assert.That(end.QueryIncomingInvolvementLinks(index), Is.EqualTo(new[] { link }));
                Assert.That(end.QueryOutgoingInvolvementLinks(index), Is.Empty);

                Assert.That(start.QueryInvolvedElement(index), Is.SameAs(first));
                Assert.That(empty.QueryInvolvedElement(index), Is.Null);
                Assert.That(reference.QueryReferencedFunctionalChain(index), Is.SameAs(otherChain));
                Assert.That(new FunctionalChainReference { Involved = first }.QueryReferencedFunctionalChain(index), Is.Null);
            });
        }

        [Test]
        public void Verify_that_the_realizations_of_a_functional_chain_are_found()
        {
            var realizing = new FunctionalChain { Id = "realizing" };
            var realized = new FunctionalChain { Id = "realized" };
            realizing.OwnedFunctionalChainRealizations.Add(new FunctionalChainRealization { Id = "realization", SourceElement = realizing, TargetElement = realized });
            realizing.OwnedFunctionalChainRealizations.Add(new FunctionalChainRealization { Id = "dangling", SourceElement = realizing });

            var index = IndexOf(realizing, realized);

            Assert.Multiple(() =>
            {
                Assert.That(realizing.QueryRealizedFunctionalChains(index), Is.EqualTo(new[] { realized }));
                Assert.That(realizing.QueryRealizingFunctionalChains(index), Is.Empty);
                Assert.That(realized.QueryRealizingFunctionalChains(index), Is.EqualTo(new[] { realizing }));
                Assert.That(realized.QueryRealizedFunctionalChains(index), Is.Empty);
            });
        }

        /// <summary>
        /// Makes the index of a model that is in several parts.
        /// </summary>
        /// <param name="roots">an element of each part</param>
        /// <returns>the index</returns>
        private static ModelIndex IndexOf(params IAurigaElement[] roots)
        {
            return ModelIndex.Create(roots.AsEnumerable());
        }
    }
}
