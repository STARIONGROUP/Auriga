// ------------------------------------------------------------------------------------------------
// <copyright file="ComponentRules.cs" company="Starion Group S.A.">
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
    using Auriga.Model.Ctx;
    using Auriga.Model.Epbs;
    using Auriga.Model.Fa;
    using Auriga.Model.La;
    using Auriga.Model.Oa;
    using Auriga.Model.Pa;
    using Auriga.Validation.Rules.Common;

    /// <summary>
    /// The checks of the category <c>design/well-formedness/components</c> on a component: its parts, the
    /// functions it allocates and the components it specializes.
    /// </summary>
    public sealed class ComponentRules : RuleChecker
    {
        /// <summary>
        /// DWF_DC_01: the parts below a component are not typed by the component itself or by a component on
        /// the way down to them.
        /// </summary>
        /// <param name="element">the component</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_DC_01")]
        public IEnumerable<Violation> CheckPartsDoNotFormCycle(IComponent element, IValidationContext context)
        {
            var index = context.Index;
            var visited = new List<IComponent> { element };
            var inner = QueryFirstComponentOfParts(element, index);

            while (inner != null)
            {
                foreach (var part in inner.QueryContainedParts(index))
                {
                    var seen = visited.Find(component => ReferenceEquals(component, part.AbstractType));

                    if (seen != null)
                    {
                        yield return Violation(
                            element,
                            $"The parts of {element.Describe()} form a cycle: {seen.Describe()} contains, directly or deeper, a part typed by {inner.Describe()}, and {inner.Describe()} contains {part.Describe()}, which is typed by {seen.Describe()}.",
                            inner,
                            part);

                        yield break;
                    }
                }

                if (visited.Contains(inner))
                {
                    yield break;
                }

                visited.Add(inner);
                inner = QueryFirstComponentOfParts(inner, index);
            }
        }

        /// <summary>
        /// DWF_DC_06: the parts of a component are typed by something of the engineering level of the
        /// component. A type in a file that is not loaded is judged by the class the model gives for it.
        /// </summary>
        /// <param name="element">the component</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_DC_06")]
        public IEnumerable<Violation> CheckPartTypesAreOfLevelOfComponent(IComponent element, IValidationContext context)
        {
            foreach (var part in element.QueryContainedParts(context.Index))
            {
                var type = part.QueryTypeEnd();

                if (type.ClassName == null || IsComponentOfSameLevel(element, type))
                {
                    continue;
                }

                var message = $"{part.Describe()} of {element.Describe()} is typed by {type.Describe()}, which is not of the same engineering level.";

                yield return type.Element != null ? Violation(element, message, part, type.Element) : Violation(element, message, part);

                yield break;
            }
        }

        /// <summary>
        /// DWF_DC_09: the functions a component allocates are leaves, and of the engineering level of the
        /// component. A function of a file that is not loaded is a leaf, and is judged by the class the
        /// model gives for it.
        /// </summary>
        /// <param name="element">the component</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_DC_09")]
        public IEnumerable<Violation> CheckAllocatedFunctionsAreLeavesOfLevelOfComponent(IComponent element, IValidationContext context)
        {
            foreach (var end in element.QueryAllocatedFunctionEnds(context.Index))
            {
                if (end.Element is IAbstractFunction function && !function.IsLeaf(context.Index))
                {
                    yield return Violation(element, $"{element.Describe()} allocates {function.Describe()}, which is not a leaf function.", function);

                    yield break;
                }

                if (!IsFunctionOfSameLevel(element, end))
                {
                    var message = $"{element.Describe()} allocates {end.Describe()}, which is not of the same engineering level.";

                    yield return end.Element != null ? Violation(element, message, end.Element) : Violation(element, message);

                    yield break;
                }
            }
        }

        /// <summary>
        /// DWF_DC_17: a component does not specialize itself.
        /// </summary>
        /// <param name="element">the component</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_DC_17")]
        public IEnumerable<Violation> CheckComponentDoesNotSpecializeItself(IComponent element, IValidationContext context)
        {
            if (element.QuerySuper(context.Index).Any(super => ReferenceEquals(super, element)))
            {
                yield return Violation(element, $"{element.Describe()} specializes itself.");
            }
        }

        /// <summary>
        /// The component that types the first part of a component that is typed by a component.
        /// </summary>
        /// <param name="component">the component</param>
        /// <param name="index">the index of the model</param>
        /// <returns>
        /// the component of that part, or <c>null</c> when no part is typed by a component, or when the
        /// component of that part is in a file that is not loaded: Capella goes down into the empty
        /// component it keeps for it, which has no parts
        /// </returns>
        private static IComponent? QueryFirstComponentOfParts(IComponent component, IModelIndex index)
        {
            return component.QueryContainedParts(index)
                .Select(part => part.QueryTypeEnd())
                .Where(type => type.Is<IComponent>())
                .Select(type => type.Element as IComponent)
                .FirstOrDefault();
        }

        /// <summary>
        /// Tells whether the type of a part is a component of the engineering level of the component that
        /// holds the part.
        /// </summary>
        /// <param name="component">the component</param>
        /// <param name="type">the type of one of its parts, loaded or not</param>
        /// <returns>whether the levels are the same</returns>
        private static bool IsComponentOfSameLevel(IComponent component, ReferenceEnd type)
        {
            return (!(component is IEntity) || type.Is<IEntity>())
                   && (!(component is ISystemComponent) || type.Is<ISystemComponent>())
                   && (!(component is ILogicalComponent) || type.Is<ILogicalComponent>())
                   && (!(component is IPhysicalComponent) || type.Is<IPhysicalComponent>())
                   && (!(component is IConfigurationItem) || type.Is<IConfigurationItem>());
        }

        /// <summary>
        /// Tells whether a function is of the engineering level of the component that allocates it.
        /// </summary>
        /// <param name="component">the component</param>
        /// <param name="function">the function, loaded or not</param>
        /// <returns>whether the levels are the same</returns>
        private static bool IsFunctionOfSameLevel(IComponent component, ReferenceEnd function)
        {
            return (!(component is IEntity) || function.Is<IOperationalActivity>())
                   && (!(component is ISystemComponent) || function.Is<ISystemFunction>())
                   && (!(component is ILogicalComponent) || function.Is<ILogicalFunction>())
                   && (!(component is IPhysicalComponent) || function.Is<IPhysicalFunction>());
        }
    }
}
