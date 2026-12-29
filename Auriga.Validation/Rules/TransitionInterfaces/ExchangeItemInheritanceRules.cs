// ------------------------------------------------------------------------------------------------
// <copyright file="ExchangeItemInheritanceRules.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Rules.TransitionInterfaces
{
    using System;
    using System.Collections.Generic;

    using Auriga.Core;
    using Auriga.Extensions;
    using Auriga.Model.Capellacore;
    using Auriga.Model.Information;
    using Auriga.Model.Modellingcore;
    using Auriga.Validation.Rules.Common;

    /// <summary>
    /// The checks of the category <c>transition/consistency/interfaces</c> on an exchange item that
    /// inherits from another: whether both have the same exchange mechanism, and whether their elements
    /// agree.
    /// </summary>
    public sealed class ExchangeItemInheritanceRules : RuleChecker
    {
        /// <summary>
        /// What the messages call an exchange item that is in a file that is not loaded.
        /// </summary>
        private const string UnloadedItem = "an exchange item in a file that is not loaded";

        /// <summary>
        /// TC_I_11: an exchange item has the exchange mechanism of each exchange item it inherits from. An
        /// exchange item in a file that is not loaded counts as one that does not state its mechanism.
        /// </summary>
        /// <param name="element">the exchange item</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("TC_I_11")]
        public IEnumerable<Violation> CheckExchangeItemHasInheritedMechanism(IExchangeItem element, IValidationContext context)
        {
            foreach (var end in TransitionInterfacesHelpers.QueryParents(element, context.Index))
            {
                if (!end.Is<IExchangeItem>())
                {
                    // Capella cannot go on at something that is not an exchange item, and reports nothing
                    yield break;
                }

                if (end.Element is IExchangeItem parent)
                {
                    if (parent.ExchangeMechanism != element.ExchangeMechanism)
                    {
                        yield return Violation(
                            element,
                            $"{element.Describe()} has the exchange mechanism {element.ExchangeMechanism}, while {parent.Describe()}, which it inherits from, has {parent.ExchangeMechanism}.",
                            parent);

                        yield break;
                    }
                }
                else if (element.ExchangeMechanism != ExchangeMechanism.UNSET)
                {
                    yield return Violation(
                        element,
                        $"{element.Describe()} has the exchange mechanism {element.ExchangeMechanism}, while it inherits from {UnloadedItem}, whose exchange mechanism cannot be read.");

                    yield break;
                }
            }
        }

        /// <summary>
        /// TC_I_12: the type of the only element of an exchange item is the type of the only element of
        /// the exchange item it inherits from, or inherits from that type.
        /// </summary>
        /// <param name="element">the exchange item</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("TC_I_12")]
        public IEnumerable<Violation> CheckElementTypeFollowsInheritedElementType(IExchangeItem element, IValidationContext context)
        {
            var end = TransitionInterfacesHelpers.QueryOnlyParent(element, context.Index);

            if (end == null || !end.Value.Is<IExchangeItem>())
            {
                yield break;
            }

            // an exchange item in a file that is not loaded has no element
            var parent = end.Value.Element as IExchangeItem;
            var own = TransitionInterfacesHelpers.QueryOnlyElement(element);
            var inherited = parent == null ? null : TransitionInterfacesHelpers.QueryOnlyElement(parent);
            var problem = DescribeTypeProblem(element, parent, own, inherited, context.Index);

            if (problem != null)
            {
                yield return Violation(element, problem, Related(parent));
            }
        }

        /// <summary>
        /// TC_I_13: an exchange item and the exchange item it inherits from both have an element, or
        /// neither has. An exchange item in a file that is not loaded has no element.
        /// </summary>
        /// <param name="element">the exchange item</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("TC_I_13")]
        public IEnumerable<Violation> CheckElementIsPresentOnBothSidesOfInheritance(IExchangeItem element, IValidationContext context)
        {
            var end = TransitionInterfacesHelpers.QueryOnlyParent(element, context.Index);

            if (end == null || !end.Value.Is<IExchangeItem>())
            {
                yield break;
            }

            var parent = end.Value.Element as IExchangeItem;
            var own = TransitionInterfacesHelpers.QueryOnlyElement(element);
            var inherited = parent == null ? null : TransitionInterfacesHelpers.QueryOnlyElement(parent);

            if (own == null && inherited != null && inherited.KindOrDefault() == ElementKind.TYPE)
            {
                yield return Violation(
                    element,
                    $"{element.Describe()} does not have exactly one element, while {DescribeItem(parent)}, which it inherits from, has {inherited.Describe()}.",
                    Related(parent));
            }
            else if (inherited == null && own != null && own.KindOrDefault() == ElementKind.TYPE)
            {
                yield return Violation(
                    element,
                    parent == null
                        ? $"{element.Describe()} has {own.Describe()} and inherits from {UnloadedItem}, whose elements cannot be read."
                        : $"{parent.Describe()} does not have exactly one element, while {element.Describe()}, which inherits from it, has {own.Describe()}.",
                    Related(parent));
            }
        }

        /// <summary>
        /// Says what is wrong with the type of the only element of an exchange item, given the only element
        /// of the exchange item it inherits from. A type in a file that is not loaded is a type: Capella
        /// sees an empty element of the class the model gives for it.
        /// </summary>
        /// <param name="item">the exchange item</param>
        /// <param name="parent">the exchange item it inherits from, or <c>null</c> when that is in a file that is not loaded</param>
        /// <param name="own">the only element of the exchange item, or <c>null</c></param>
        /// <param name="inherited">the only element of the exchange item it inherits from, or <c>null</c></param>
        /// <param name="index">the index of the model</param>
        /// <returns>the message, or <c>null</c> when nothing is wrong</returns>
        private static string? DescribeTypeProblem(IExchangeItem item, IExchangeItem? parent, IExchangeItemElement? own, IExchangeItemElement? inherited, IModelIndex index)
        {
            var ownType = own == null ? default : own.QueryTypeEnd();
            var inheritedType = inherited == null ? default : inherited.QueryTypeEnd();

            if (IsOfUnknownClass(ownType) || IsOfUnknownClass(inheritedType))
            {
                return null;
            }

            if (!ownType.IsAbsent && own!.KindOrDefault() == ElementKind.TYPE)
            {
                if (!ownType.Is<IGeneralizableElement>())
                {
                    return $"The type of {own!.Describe()} of {item.Describe()}, which inherits from {DescribeItem(parent)}, is {DescribeType(ownType)}, which cannot inherit from another type.";
                }

                if (!inheritedType.IsAbsent && inherited!.KindOrDefault() == ElementKind.TYPE)
                {
                    return IsSameOrSubtype(ownType, inheritedType, index)
                        ? null
                        : $"The type of {own!.Describe()} of {item.Describe()} is {DescribeType(ownType)}, which is not {DescribeType(inheritedType)}, the type of the element of {DescribeItem(parent)}, and does not inherit from it.";
                }
            }

            if (ownType.IsAbsent && !inheritedType.IsAbsent && own != null)
            {
                return $"{own.Describe()} of {item.Describe()} has no type; it has to be {DescribeType(inheritedType)}, the type of the element of {DescribeItem(parent)}, or a type that inherits from it.";
            }

            if (inheritedType.IsAbsent && !ownType.IsAbsent && inherited != null)
            {
                return $"{inherited.Describe()} of {DescribeItem(parent)} has no type, while the element of {item.Describe()}, which inherits from it, has one.";
            }

            return null;
        }

        /// <summary>
        /// Tells whether a type is another type or inherits from it. A type in a file that is not loaded is
        /// no other type and inherits from nothing, and no type is found to inherit from it. Where the
        /// generalizations run in a circle without reaching the other type, Capella cannot answer; the
        /// answer is then yes, so that nothing is reported.
        /// </summary>
        /// <param name="type">the type</param>
        /// <param name="general">the type it has to be or to inherit from</param>
        /// <param name="index">the index of the model</param>
        /// <returns>whether the type is the other type or inherits from it</returns>
        private static bool IsSameOrSubtype(ReferenceEnd type, ReferenceEnd general, IModelIndex index)
        {
            if (!(type.Element is IGeneralizableElement loaded))
            {
                return false;
            }

            return (general.Element != null && ReferenceEquals(loaded, general.Element))
                   || TransitionInterfacesHelpers.IsAmongSupertypes(general.Element, loaded, index) != false;
        }

        /// <summary>
        /// Tells whether a reference leads to a file that is not loaded without the model giving the class
        /// of the element: what Capella makes of it cannot be told, and nothing is reported.
        /// </summary>
        /// <param name="end">the end of the reference</param>
        /// <returns>whether the class of the element is not known</returns>
        private static bool IsOfUnknownClass(ReferenceEnd end)
        {
            return end.IsUnloaded && end.TypeName == null;
        }

        /// <summary>
        /// Describes a type for a message.
        /// </summary>
        /// <param name="type">the end of the reference to the type</param>
        /// <returns>the description</returns>
        private static string DescribeType(ReferenceEnd type)
        {
            return type.Element != null ? type.Element.Describe() : $"a type ({type.TypeName}) in a file that is not loaded";
        }

        /// <summary>
        /// Describes the exchange item an exchange item inherits from for a message.
        /// </summary>
        /// <param name="parent">the exchange item, or <c>null</c> when it is in a file that is not loaded</param>
        /// <returns>the description</returns>
        private static string DescribeItem(IExchangeItem? parent)
        {
            return parent == null ? UnloadedItem : parent.Describe();
        }

        /// <summary>
        /// The elements a violation names next to the exchange item it is about.
        /// </summary>
        /// <param name="parent">the exchange item it inherits from, or <c>null</c> when that is in a file that is not loaded</param>
        /// <returns>the exchange item it inherits from, when it is loaded</returns>
        private static IAurigaElement[] Related(IExchangeItem? parent)
        {
            return parent == null ? Array.Empty<IAurigaElement>() : new IAurigaElement[] { parent };
        }
    }
}
