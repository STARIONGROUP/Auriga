// ------------------------------------------------------------------------------------------------
// <copyright file="PhysicalNatureRules.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Rules.ComponentsB
{
    using System.Collections.Generic;
    using System.Linq;

    using Auriga.Extensions;
    using Auriga.Model.Cs;
    using Auriga.Model.Fa;
    using Auriga.Model.Pa;
    using Auriga.Validation.Rules.Common;
    using Auriga.Validation.Rules.ComponentsA;

    /// <summary>
    /// The checks of the category <c>design/well-formedness/components</c> on what the nature of a physical
    /// component allows: which components have a nature, where physical ports and component ports belong,
    /// and containing against deploying.
    /// </summary>
    public sealed class PhysicalNatureRules : RuleChecker
    {
        /// <summary>
        /// DWF_DC_26: the root physical component has no physical port.
        /// </summary>
        /// <param name="element">the physical component</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_DC_26")]
        public IEnumerable<Violation> CheckRootComponentHasNoPhysicalPort(IPhysicalComponent element, IValidationContext context)
        {
            if (!element.IsRootComponent(context.Index))
            {
                yield break;
            }

            var ports = element.OwnedFeatures.OfType<IPhysicalPort>().ToArray();

            if (ports.Length > 0)
            {
                yield return Violation(element, $"{element.Describe()} is the root physical component and has a physical port.", ports);
            }
        }

        /// <summary>
        /// DWF_DC_30: a physical port is not on a behaviour component.
        /// </summary>
        /// <param name="element">the physical port</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_DC_30")]
        public IEnumerable<Violation> CheckPhysicalPortIsNotOnBehaviourComponent(IPhysicalPort element, IValidationContext context)
        {
            if (element.Container is IPhysicalComponent component && component.NatureOrDefault() == PhysicalComponentNature.BEHAVIOR)
            {
                yield return Violation(element, $"{element.Describe()} is on {component.Describe()}, a behaviour component: a physical port belongs on a node.", component);
            }
        }

        /// <summary>
        /// DWF_DC_31: a component port is not on a node, unless the node is an actor.
        /// </summary>
        /// <param name="element">the component port</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_DC_31")]
        public IEnumerable<Violation> CheckComponentPortIsNotOnNode(IComponentPort element, IValidationContext context)
        {
            if (element.Container is IPhysicalComponent component && component.IsNodeComponent())
            {
                yield return Violation(element, $"{element.Describe()} is on {component.Describe()}, a node: a component port belongs on a behaviour component.", component);
            }
        }

        /// <summary>
        /// DWF_DC_32: neither end of a component exchange is a node, unless the node is an actor. Each end
        /// that is one is reported.
        /// </summary>
        /// <param name="element">the component exchange</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_DC_32")]
        public IEnumerable<Violation> CheckComponentExchangeIsNotOnNode(IComponentExchange element, IValidationContext context)
        {
            var source = element.Source.QueryComponentOfExchangeEnd();

            if (source != null && source.IsNodeComponent())
            {
                yield return Violation(element, $"{element.Describe()} leaves {source.Describe()}, a node: a component exchange connects behaviour components.", source);
            }

            var target = element.Target.QueryComponentOfExchangeEnd();

            if (target != null && target.IsNodeComponent())
            {
                yield return Violation(element, $"{element.Describe()} arrives at {target.Describe()}, a node: a component exchange connects behaviour components.", target);
            }
        }

        /// <summary>
        /// DWF_DC_34: a physical component other than the root physical component has a nature: it is a node
        /// or a behaviour component.
        /// </summary>
        /// <param name="element">the physical component</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_DC_34")]
        public IEnumerable<Violation> CheckComponentHasNature(IPhysicalComponent element, IValidationContext context)
        {
            var architecture = element.QueryPhysicalArchitectureOfEngineering();

            if (architecture == null)
            {
                yield break;
            }

            if (!ReferenceEquals(architecture.QuerySystem(context.Index), element) && element.NatureOrDefault() == PhysicalComponentNature.UNSET)
            {
                yield return Violation(element, $"{element.Describe()} has no nature: it is neither a node nor a behaviour component.");
            }
        }

        /// <summary>
        /// DWF_DC_39: the root physical component has no nature.
        /// </summary>
        /// <param name="element">the physical component</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_DC_39")]
        public IEnumerable<Violation> CheckRootComponentHasNoNature(IPhysicalComponent element, IValidationContext context)
        {
            var architecture = element.QueryPhysicalArchitectureOfEngineering();

            if (architecture == null)
            {
                yield break;
            }

            if (ReferenceEquals(architecture.QuerySystem(context.Index), element) && element.NatureOrDefault() != PhysicalComponentNature.UNSET)
            {
                yield return Violation(element, $"{element.Describe()} is the root physical component and has a nature: it is neither a node nor a behaviour component.");
            }
        }

        /// <summary>
        /// DWF_DC_44: a node or a behaviour component that is not an actor is not deployed on the physical
        /// component that contains it.
        /// </summary>
        /// <param name="element">the physical component</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_DC_44")]
        public IEnumerable<Violation> CheckComponentIsNotContainedAndDeployedInSameComponent(IPhysicalComponent element, IValidationContext context)
        {
            if (element.Actor || element.NatureOrDefault() == PhysicalComponentNature.UNSET || !(element.Container is IPhysicalComponent parent))
            {
                yield break;
            }

            if (element.QueryDeployingPhysicalComponents(context.Index).Contains(parent))
            {
                yield return Violation(element, $"{element.Describe()} is both contained in and deployed on {parent.Describe()}.", parent);
            }
        }
    }
}
