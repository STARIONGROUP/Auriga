// ------------------------------------------------------------------------------------------------
// <copyright file="PhysicalComponentRules.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Rules.ComponentsA
{
    using System.Collections.Generic;
    using System.Linq;

    using Auriga.Core;
    using Auriga.Extensions;
    using Auriga.Model.Cs;
    using Auriga.Model.Pa;
    using Auriga.Validation.Rules.Common;

    /// <summary>
    /// The checks of the category <c>design/well-formedness/components</c> on a physical component: how
    /// nodes and behaviour components contain and deploy each other.
    /// </summary>
    public sealed class PhysicalComponentRules : RuleChecker
    {
        /// <summary>
        /// DWF_DC_04: a physical component is deployed once at most. Capella checks this unless its setting
        /// that allows multiple deployment is on; that setting is off by default and is not known here.
        /// </summary>
        /// <param name="element">the physical component</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_DC_04")]
        public IEnumerable<Violation> CheckComponentIsDeployedOnce(IPhysicalComponent element, IValidationContext context)
        {
            if (context.Settings.AllowMultipleDeployment)
            {
                yield break;
            }

            var links = element.QueryAbstractTypedElements(context.Index)
                .OfType<IPart>()
                .SelectMany(part => part.QueryDeployingLinks(context.Index))
                .ToArray();

            if (links.Length > 1)
            {
                yield return Violation(element, $"{element.Describe()} is deployed {links.Length} times: a component is deployed once at most.", links);
            }
        }

        /// <summary>
        /// DWF_DC_20: a node that is not an actor allocates no function. A function of a file that is not
        /// loaded is a function it allocates.
        /// </summary>
        /// <param name="element">the physical component</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_DC_20")]
        public IEnumerable<Violation> CheckNodeAllocatesNoFunction(IPhysicalComponent element, IValidationContext context)
        {
            if (!element.IsNodeComponent())
            {
                yield break;
            }

            var ends = element.QueryAllocatedFunctionEnds(context.Index);
            var functions = ends.Select(end => end.Element).OfType<IAurigaElement>().ToArray();

            if (ends.Count > 0)
            {
                yield return Violation(element, $"{element.Describe()} is a node and allocates a function: functions are allocated to behaviour components.", functions);
            }
        }

        /// <summary>
        /// DWF_DC_21: a node contains no behaviour component that it does not deploy, and a behaviour
        /// component neither contains nor deploys a node.
        /// </summary>
        /// <param name="element">the physical component</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_DC_21")]
        public IEnumerable<Violation> CheckWhatComponentContainsAndDeploys(IPhysicalComponent element, IValidationContext context)
        {
            var index = context.Index;

            if (element.Nature == PhysicalComponentNature.NODE)
            {
                var contained = QueryContained(element, PhysicalComponentNature.BEHAVIOR, index);

                if (contained.Length > 0)
                {
                    yield return Violation(element, $"{element.Describe()} is a node and contains a behaviour component: a node deploys behaviour components.", contained);
                }
            }
            else if (element.Nature == PhysicalComponentNature.BEHAVIOR)
            {
                var contained = QueryContained(element, PhysicalComponentNature.NODE, index);

                if (contained.Length > 0)
                {
                    yield return Violation(element, $"{element.Describe()} is a behaviour component and contains a node.", contained);
                }

                var deployed = element.QueryDeployedPhysicalComponents(index).Where(component => component.Nature == PhysicalComponentNature.NODE).ToArray();

                if (deployed.Length > 0)
                {
                    yield return Violation(element, $"{element.Describe()} is a behaviour component and deploys a node.", deployed);
                }
            }
        }

        /// <summary>
        /// DWF_DC_22: a node is neither deployed on nor contained in a behaviour component, and a behaviour
        /// component is not contained in a node.
        /// </summary>
        /// <param name="element">the physical component</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_DC_22")]
        public IEnumerable<Violation> CheckWhereComponentIsContainedAndDeployed(IPhysicalComponent element, IValidationContext context)
        {
            var index = context.Index;

            if (element.Nature == PhysicalComponentNature.NODE)
            {
                var deploying = element.QueryDeployingPhysicalComponents(index).FirstOrDefault(component => component.Nature == PhysicalComponentNature.BEHAVIOR);

                if (deploying != null)
                {
                    yield return Violation(element, $"{element.Describe()} is a node and is deployed on {deploying.Describe()}, a behaviour component.", deploying);

                    yield break;
                }

                var containing = QueryContaining(element, PhysicalComponentNature.BEHAVIOR, index);

                if (containing != null)
                {
                    yield return Violation(element, $"{element.Describe()} is a node and is contained in {containing.Describe()}, a behaviour component.", containing);
                }
            }
            else if (element.Nature == PhysicalComponentNature.BEHAVIOR)
            {
                var containing = QueryContaining(element, PhysicalComponentNature.NODE, index);

                if (containing != null)
                {
                    yield return Violation(element, $"{element.Describe()} is a behaviour component and is contained in {containing.Describe()}, a node.", containing);
                }
            }
        }

        /// <summary>
        /// The components of a nature that type a part of a physical component and that the physical component
        /// does not deploy.
        /// </summary>
        /// <param name="component">the physical component</param>
        /// <param name="nature">the nature</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the contained components</returns>
        private static IPhysicalComponent[] QueryContained(IPhysicalComponent component, PhysicalComponentNature nature, IModelIndex index)
        {
            var deployed = component.QueryDeployedPhysicalComponents(index).ToList();

            return component.QuerySubPhysicalComponents(index).Where(sub => sub.Nature == nature && !deployed.Contains(sub)).ToArray();
        }

        /// <summary>
        /// The nearest physical component of a nature that contains a physical component and that is not the
        /// system itself.
        /// </summary>
        /// <param name="component">the physical component</param>
        /// <param name="nature">the nature</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the containing component, or <c>null</c></returns>
        private static IPhysicalComponent? QueryContaining(IPhysicalComponent component, PhysicalComponentNature nature, IModelIndex index)
        {
            return component.QueryContainingComponents(index)
                .OfType<IPhysicalComponent>()
                .FirstOrDefault(candidate => candidate.Nature == nature && !candidate.IsRootComponent(index));
        }
    }
}
