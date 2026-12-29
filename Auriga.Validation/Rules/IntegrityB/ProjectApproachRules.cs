// ------------------------------------------------------------------------------------------------
// <copyright file="ProjectApproachRules.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Rules.IntegrityB
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    using Auriga.Core;
    using Auriga.Extensions;
    using Auriga.Model.Cs;
    using Auriga.Model.Fa;
    using Auriga.Model.Information;
    using Auriga.Model.Modellingcore;
    using Auriga.Validation.Rules.Common;
    using Auriga.Validation.Rules.IntegrityA;

    /// <summary>
    /// The checks of the category <c>integrity</c> that follow from the approach of the project, in which a
    /// component has one part or can be reused in several: the ends of exchanges and links, the parts of a
    /// component, and the name of a part or an instance of an exchange item.
    /// </summary>
    public sealed class ProjectApproachRules : RuleChecker
    {
        /// <summary>
        /// I_31: the end of a component exchange names a part.
        /// </summary>
        /// <param name="element">the end of the component exchange</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("I_31")]
        public IEnumerable<Violation> CheckExchangeEndHasPart(IComponentExchangeEnd element, IValidationContext context)
        {
            if (element.QueryEnd(nameof(IComponentExchangeEnd.Part), element.Part).IsAbsent)
            {
                yield return Violation(element, DescribeMissingPart("component exchange", element.Port), element.Port);
            }
        }

        /// <summary>
        /// I_31: the end of a physical link names a part.
        /// </summary>
        /// <param name="element">the end of the physical link</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("I_31")]
        public IEnumerable<Violation> CheckLinkEndHasPart(IPhysicalLinkEnd element, IValidationContext context)
        {
            if (element.QueryEnd(nameof(IPhysicalLinkEnd.Part), element.Part).IsAbsent)
            {
                yield return Violation(element, DescribeMissingPart("physical link", element.Port), element.Port);
            }
        }

        /// <summary>
        /// I_32: a project in which a component has one part only has no ends of component exchanges: they
        /// are for a project with reusable components.
        /// </summary>
        /// <param name="element">the end of the component exchange</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("I_32")]
        public IEnumerable<Violation> CheckExchangeEndFitsApproach(IComponentExchangeEnd element, IValidationContext context)
        {
            if (IntegrityBHelpers.IsInSingletonComponentsProject(element))
            {
                yield return Violation(element, "The end of a component exchange is for a project with reusable components, and in this project a component has one part only.");
            }
        }

        /// <summary>
        /// I_32: a project in which a component has one part only has no ends of physical links: they are
        /// for a project with reusable components.
        /// </summary>
        /// <param name="element">the end of the physical link</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("I_32")]
        public IEnumerable<Violation> CheckLinkEndFitsApproach(IPhysicalLinkEnd element, IValidationContext context)
        {
            if (IntegrityBHelpers.IsInSingletonComponentsProject(element))
            {
                yield return Violation(element, "The end of a physical link is for a project with reusable components, and in this project a component has one part only.");
            }
        }

        /// <summary>
        /// I_33: in a project in which a component has one part only, a component is the type of at most one
        /// element.
        /// </summary>
        /// <param name="element">the component</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("I_33")]
        public IEnumerable<Violation> CheckComponentHasOnePart(IComponent element, IValidationContext context)
        {
            if (!IntegrityBHelpers.IsInSingletonComponentsProject(element))
            {
                yield break;
            }

            var typed = element.QueryAbstractTypedElements(context.Index).Distinct().ToList();

            if (typed.Count > 1)
            {
                yield return Violation(
                    element,
                    $"{element.Describe()} has {typed.Count} parts, and in this project a component has one part only.",
                    typed.ToArray<IAurigaElement>());
            }
        }

        /// <summary>
        /// I_45: a part has the name of its component in a project in which a component has one part only,
        /// and the only instance of an exchange item has the name of that exchange item.
        /// </summary>
        /// <param name="element">the part or the instance</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("I_45")]
        public IEnumerable<Violation> CheckNameIsThatOfType(IAbstractTypedElement element, IValidationContext context)
        {
            var type = element.AbstractType;

            if (type == null || type.Name == null || string.Equals(type.Name, element.Name, StringComparison.Ordinal))
            {
                yield break;
            }

            var isOnlyPart = element is IPart && IntegrityBHelpers.IsInSingletonComponentsProject(element);

            if (isOnlyPart || IsOnlyInstanceOfExchangeItem(element, type, context.Index))
            {
                yield return Violation(element, $"{element.Describe()} does not have the name of its type, {type.Describe()}.", type);
            }
        }

        /// <summary>
        /// Tells whether an element is an instance of an exchange item that has no other instance.
        /// </summary>
        /// <param name="element">the typed element</param>
        /// <param name="type">its type</param>
        /// <param name="index">the index of the model</param>
        /// <returns>whether the element is the only instance of an exchange item</returns>
        private static bool IsOnlyInstanceOfExchangeItem(IAbstractTypedElement element, IAbstractType type, IModelIndex index)
        {
            return element is IExchangeItemInstance
                   && type is IExchangeItem item
                   && item.QueryTypedElements(index).OfType<IExchangeItemInstance>().Distinct().Count() == 1;
        }

        /// <summary>
        /// Says that an end names no part.
        /// </summary>
        /// <param name="kind">the kind of thing the end belongs to</param>
        /// <param name="port">the port of the end, or <c>null</c></param>
        /// <returns>the message</returns>
        private static string DescribeMissingPart(string kind, IAurigaElement? port)
        {
            return port == null
                ? $"An end of a {kind} names no part and no port."
                : $"The end of a {kind} at {port.Describe()} names no part.";
        }
    }
}
