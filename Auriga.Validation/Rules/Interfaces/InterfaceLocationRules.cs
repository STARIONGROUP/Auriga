// ------------------------------------------------------------------------------------------------
// <copyright file="InterfaceLocationRules.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Rules.Interfaces
{
    using System.Collections.Generic;
    using System.Linq;

    using Auriga.Core;
    using Auriga.Extensions;
    using Auriga.Model.Cs;
    using Auriga.Model.Ctx;
    using Auriga.Model.Epbs;
    using Auriga.Model.Fa;
    using Auriga.Model.Information.Communication;
    using Auriga.Model.La;
    using Auriga.Model.Oa;
    using Auriga.Model.Pa;
    using Auriga.Validation.Rules.Common;

    /// <summary>
    /// The check of the category <c>design/well-formedness/interfaces</c> on the place of the interfaces
    /// and exchange items a component is linked to: each of them is one that Capella would offer for that
    /// link, from the model of the component or from a library that model refers to.
    /// </summary>
    public sealed class InterfaceLocationRules : RuleChecker
    {
        /// <summary>
        /// DWF_I_13, for an interface implementation: the implemented interface is one the implementing
        /// component can reach.
        /// </summary>
        /// <param name="element">the interface implementation</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_I_13")]
        public IEnumerable<Violation> CheckImplementedInterfaceIsReachable(IInterfaceImplementation element, IValidationContext context)
        {
            var component = element.QueryInterfaceImplementor(context.Index);
            var implemented = element.ImplementedInterface;

            if (component == null || (implemented == null && !element.QueryEnd(nameof(IInterfaceImplementation.ImplementedInterface), implemented).IsUnloaded))
            {
                yield break;
            }

            if (IsReachableByComponent(implemented ?? NewUnloadedInterface(), component, false, context.Index) == false)
            {
                yield return Violation(element, Explain(component, element, implemented), component, implemented!);
            }
        }

        /// <summary>
        /// DWF_I_13, for an interface use: the used interface is one the using component can reach.
        /// </summary>
        /// <param name="element">the interface use</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_I_13")]
        public IEnumerable<Violation> CheckUsedInterfaceIsReachable(IInterfaceUse element, IValidationContext context)
        {
            var component = element.QueryInterfaceUser(context.Index);
            var used = element.UsedInterface;

            if (component == null || (used == null && !element.QueryEnd(nameof(IInterfaceUse.UsedInterface), used).IsUnloaded))
            {
                yield break;
            }

            if (IsReachableByComponent(used ?? NewUnloadedInterface(), component, true, context.Index) == false)
            {
                yield return Violation(element, Explain(component, element, used), component, used!);
            }
        }

        /// <summary>
        /// DWF_I_13, for a communication link: the exchange item is in the architecture of the link or in
        /// one of the levels above it, in the model of the link or in a library that model refers to.
        /// </summary>
        /// <param name="element">the communication link</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_I_13")]
        public IEnumerable<Violation> CheckLinkedExchangeItemIsReachable(ICommunicationLink element, IValidationContext context)
        {
            var item = element.ExchangeItem;

            if (!(element.Container is IComponent component) || (item == null && !element.HasUnloadedExchangeItem()))
            {
                yield break;
            }

            var libraries = element.QueryLibraryArchitecturesAndLevelsAbove();

            if (libraries == null)
            {
                // Capella cannot work out what the libraries offer and reports nothing
                yield break;
            }

            // an exchange item in a file that is not loaded is in no place the link can reach
            if (item == null || (!item.IsContainedInAny(element.QueryArchitectureAndLevelsAbove()) && !item.IsContainedInAny(libraries)))
            {
                yield return Violation(element, Explain(component, element, item), component, item!);
            }
        }

        /// <summary>
        /// DWF_I_13, for a component port: the provided and required interfaces are ones the port can
        /// reach. Every interface of a library the model refers to can be reached, when it is in the
        /// architecture of the library that stands for the one of the port or in a level above it.
        /// </summary>
        /// <param name="element">the component port</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_I_13")]
        public IEnumerable<Violation> CheckPortInterfacesAreReachable(IComponentPort element, IValidationContext context)
        {
            if (!(element.Container is IComponent component))
            {
                yield break;
            }

            var scopes = QueryPortScopes(element);
            var libraries = element.QueryLibraryArchitecturesAndLevelsAbove();

            if (scopes == null || libraries == null)
            {
                // Capella cannot work out what the port can reach and reports nothing
                yield break;
            }

            var physical = element.IsInPhysicalLevel();
            var hierarchy = element.QueryComponentAncestors().Where(owner => owner.OwnedInterfacePkg != null).ToList();

            foreach (var candidate in element.ProvidedInterfaces.Concat(element.RequiredInterfaces))
            {
                if (candidate == null)
                {
                    continue;
                }

                var reachable = scopes.Any(scope => candidate.IsInInterfacePkg(scope.OwnedInterfacePkg))
                                || hierarchy.Any(owner => candidate.IsInInterfacePkg(owner.OwnedInterfacePkg) && !owner.QueryImplementedInterfaces(context.Index).Contains(candidate));

                reachable = reachable && !(physical && candidate.IsRealizedLogicalInterface(context.Index));

                if (!reachable && !candidate.IsContainedInAny(libraries))
                {
                    yield return Violation(element, Explain(component, element, candidate), component, candidate);
                }
            }

            // an interface in a file that is not loaded is in no place the port can reach
            var unloaded = element.CountUnloaded(nameof(IComponentPort.ProvidedInterfaces)) + element.CountUnloaded(nameof(IComponentPort.RequiredInterfaces));

            for (var count = 0; count < unloaded; count++)
            {
                yield return Violation(element, Explain(component, element, null), component);
            }
        }

        /// <summary>
        /// The architectures whose interface package a component port can take interfaces from: its own
        /// and those of the levels above it that Capella offers.
        /// </summary>
        /// <param name="port">the component port</param>
        /// <returns>the architectures, or <c>null</c> when one that is needed is missing</returns>
        private static List<IBlockArchitecture>? QueryPortScopes(IComponentPort port)
        {
            var architecture = port.QueryBlockArchitecture();

            if (architecture == null)
            {
                return null;
            }

            var scopes = new List<IBlockArchitecture?> { architecture };

            if (!(architecture is IOperationalAnalysis))
            {
                var engineering = port.QuerySystemEngineering();
                var operational = engineering.QueryArchitecture<IOperationalAnalysis>();
                var system = engineering.QueryArchitecture<ISystemAnalysis>();

                scopes.Add((IBlockArchitecture?)operational ?? system);

                if ((operational != null && architecture is ILogicalArchitecture) || architecture is IPhysicalArchitecture)
                {
                    scopes.Add(system);
                }

                if (architecture is IPhysicalArchitecture)
                {
                    scopes.Add(engineering.QueryArchitecture<ILogicalArchitecture>());
                }
            }

            return scopes.Contains(null) ? null : scopes.OfType<IBlockArchitecture>().ToList();
        }

        /// <summary>
        /// Tells whether a component can reach an interface, to implement it or to use it: in its own model
        /// or, for a system, logical or physical component, in a library that model refers to.
        /// </summary>
        /// <param name="candidate">the interface</param>
        /// <param name="component">the component</param>
        /// <param name="use">whether the component uses the interface, else it implements it</param>
        /// <param name="index">the index of the model</param>
        /// <returns>
        /// whether the interface can be reached, or <c>null</c> when Capella cannot tell for this component
        /// and reports nothing
        /// </returns>
        private static bool? IsReachableByComponent(IInterface candidate, IComponent component, bool use, IModelIndex index)
        {
            var reachable = IsReachableInOwnModel(candidate, component, use, index);

            if (reachable == null || !(component is ISystemComponent || component is ILogicalComponent || component is IPhysicalComponent))
            {
                return reachable;
            }

            var offered = IsOfferedByLibraries(candidate, component, use, index);

            return offered == null ? (bool?)null : reachable.Value || offered.Value;
        }

        /// <summary>
        /// Tells whether the libraries the model of a component refers to offer an interface to the
        /// component. A library offers every interface of the architecture that stands for the one the
        /// component is in. When that is a physical architecture, the library also offers the interfaces of
        /// the architecture before it that no interface realizes and, when the component realizes
        /// components, that one of those is linked to in the same way.
        /// </summary>
        /// <param name="candidate">the interface</param>
        /// <param name="component">the component</param>
        /// <param name="use">whether the component uses the interface, else it implements it</param>
        /// <param name="index">the index of the model</param>
        /// <returns>
        /// whether a library offers the interface, or <c>null</c> when Capella fails: the component is in no
        /// architecture, a library has no architecture at the level of the component or above, or a
        /// physical architecture of a library has no architecture before it
        /// </returns>
        private static bool? IsOfferedByLibraries(IInterface candidate, IComponent component, bool use, IModelIndex index)
        {
            var corresponding = component.QueryCorrespondingArchitectures();

            if (corresponding == null || corresponding.Contains(null))
            {
                return null;
            }

            var architectureOfCandidate = candidate.QueryBlockArchitecture();
            var offered = false;

            foreach (var architecture in corresponding)
            {
                offered |= ReferenceEquals(architectureOfCandidate, architecture);

                if (architecture is IPhysicalArchitecture)
                {
                    var previous = architecture.QueryPreviousArchitecture(index);

                    if (previous == null)
                    {
                        return null;
                    }

                    offered |= ReferenceEquals(architectureOfCandidate, previous) && IsOfferedFromLevelBefore(candidate, component, use, index);
                }
            }

            return offered;
        }

        /// <summary>
        /// Tells whether an interface of the architecture before the physical architecture of a library is
        /// offered to a component: no interface realizes it, and the component realizes no component or
        /// realizes one that is linked to the interface in the same way, directly or through a port.
        /// </summary>
        /// <param name="candidate">the interface</param>
        /// <param name="component">the component</param>
        /// <param name="use">whether the component uses the interface, else it implements it</param>
        /// <param name="index">the index of the model</param>
        /// <returns>whether the interface is offered</returns>
        private static bool IsOfferedFromLevelBefore(IInterface candidate, IComponent component, bool use, IModelIndex index)
        {
            if (candidate.QueryIncomingTraces(index).Any(trace => trace is ILogicalInterfaceRealization || trace is IContextInterfaceRealization))
            {
                return false;
            }

            var realized = component.QueryRealizedComponents(index).ToList();

            // a realized component in a file that is not loaded counts, and has no interfaces
            return (realized.Count == 0 && !component.RealizesUnloadedComponent(index))
                   || realized.Any(previous => QueryLinkedInterfaces(previous, use, true, index).Contains(candidate));
        }

        /// <summary>
        /// Tells whether a component can reach an interface in its own model, to implement it or to use it.
        /// </summary>
        /// <param name="candidate">the interface</param>
        /// <param name="component">the component</param>
        /// <param name="use">whether the component uses the interface, else it implements it</param>
        /// <param name="index">the index of the model</param>
        /// <returns>
        /// whether the interface can be reached, or <c>null</c> when Capella cannot tell for this component
        /// and reports nothing
        /// </returns>
        private static bool? IsReachableInOwnModel(IInterface candidate, IComponent component, bool use, IModelIndex index)
        {
            switch (component)
            {
                case ISystemComponent:
                    var analysis = component.QuerySystemEngineering().QueryArchitecture<ISystemAnalysis>();
                    return analysis == null ? (bool?)null : candidate.IsInInterfacePkg(analysis.OwnedInterfacePkg);
                case ILogicalComponent:
                    return IsReachableByLogicalComponent(candidate, component, index);
                case IPhysicalComponent:
                    return IsReachableByPhysicalComponent(candidate, component, use, index);
                case IConfigurationItem item:
                    return item.QueryAllocatedPhysicalArtifacts(index).OfType<IPhysicalComponent>().Any(realized => QueryLinkedInterfaces(realized, use, false, index).Contains(candidate));
                default:
                    return null;
            }
        }

        /// <summary>
        /// Tells whether a logical component can reach an interface: one of a component that contains it,
        /// of the interface package of its architecture, or anywhere in the levels above.
        /// </summary>
        /// <param name="candidate">the interface</param>
        /// <param name="component">the logical component</param>
        /// <param name="index">the index of the model</param>
        /// <returns>whether the interface can be reached, or <c>null</c> when Capella cannot tell</returns>
        private static bool? IsReachableByLogicalComponent(IInterface candidate, IComponent component, IModelIndex index)
        {
            if (component.QuerySystemEngineering() == null)
            {
                return false;
            }

            var architecture = component.QueryBlockArchitecture();

            if (architecture == null)
            {
                return null;
            }

            var reachable = IsInContainingComponent(candidate, component)
                            || candidate.IsInInterfacePkg(architecture.OwnedInterfacePkg)
                            || candidate.IsContainedInAny(architecture.QueryPreviousArchitecture(index).QueryArchitectureAndLevelsAbove());

            return reachable && !candidate.IsRealizedLogicalInterface(index);
        }

        /// <summary>
        /// Tells whether a physical component can reach an interface: one of a component that contains it,
        /// one anywhere in its architecture, and one of the logical components it realizes or, when it
        /// realizes none, one anywhere in the levels above.
        /// </summary>
        /// <param name="candidate">the interface</param>
        /// <param name="component">the physical component</param>
        /// <param name="use">whether the component uses the interface, else it implements it</param>
        /// <param name="index">the index of the model</param>
        /// <returns>whether the interface can be reached</returns>
        private static bool IsReachableByPhysicalComponent(IInterface candidate, IComponent component, bool use, IModelIndex index)
        {
            if (component.QuerySystemEngineering() == null)
            {
                return false;
            }

            var architecture = component.QueryBlockArchitecture();
            var realized = component.QueryRealizedComponents(index).ToList();

            var reachable = IsInContainingComponent(candidate, component)
                            || (architecture != null && candidate.IsContainedInAny(new IAurigaElement[] { architecture }))
                            || (realized.Count == 0 && !component.RealizesUnloadedComponent(index)
                                ? candidate.IsContainedInAny(architecture.QueryPreviousArchitecture(index).QueryArchitectureAndLevelsAbove())
                                : realized.Any(logical => QueryLinkedInterfaces(logical, use, true, index).Contains(candidate)));

            return reachable && !candidate.IsRealizedLogicalInterface(index);
        }

        /// <summary>
        /// Tells whether an interface is in the interface package of a component that contains a component.
        /// </summary>
        /// <param name="candidate">the interface</param>
        /// <param name="component">the component</param>
        /// <returns>whether a containing component holds the interface</returns>
        private static bool IsInContainingComponent(IInterface candidate, IComponent component)
        {
            return component.QueryComponentAncestors().Any(owner => candidate.IsInInterfacePkg(owner.OwnedInterfacePkg));
        }

        /// <summary>
        /// The interfaces a component is linked to in one direction.
        /// </summary>
        /// <param name="component">the component</param>
        /// <param name="use">whether the used interfaces are asked, else the implemented ones</param>
        /// <param name="withPorts">
        /// whether the interfaces its ports require (with the used ones) or provide (with the implemented
        /// ones) are added
        /// </param>
        /// <param name="index">the index of the model</param>
        /// <returns>the interfaces</returns>
        private static IEnumerable<IInterface> QueryLinkedInterfaces(IComponent component, bool use, bool withPorts, IModelIndex index)
        {
            var direct = use ? component.QueryUsedInterfaces(index) : component.QueryImplementedInterfaces(index);

            if (!withPorts)
            {
                return direct;
            }

            return direct.Concat(use ? component.QueryRequiredInterfaces(index) : component.QueryProvidedInterfaces(index));
        }

        /// <summary>
        /// Words the message of this rule.
        /// </summary>
        /// <param name="component">the component that is linked</param>
        /// <param name="link">the element that links it</param>
        /// <param name="target">the interface or exchange item that is out of reach</param>
        /// <returns>the message</returns>
        private static string Explain(IComponent component, IAurigaElement link, IAurigaElement? target)
        {
            var linked = target == null ? "an element in a file that is not loaded" : target.Describe();

            return $"{component.Describe()} is linked through {link.Describe()} to {linked}, which is defined in a place this component cannot reach.";
        }

        /// <summary>
        /// Makes what Capella keeps for an interface in a file that is not loaded: an interface without
        /// name, without content and without container, that no element of the model refers to.
        /// </summary>
        /// <returns>the interface</returns>
        private static IInterface NewUnloadedInterface()
        {
            return new Interface();
        }
    }
}
