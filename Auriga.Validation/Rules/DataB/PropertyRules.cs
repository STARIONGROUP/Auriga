// ------------------------------------------------------------------------------------------------
// <copyright file="PropertyRules.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Rules.DataB
{
    using System.Collections.Generic;
    using System.Linq;

    using Auriga.Core;
    using Auriga.Extensions;
    using Auriga.Model.Capellacore;
    using Auriga.Model.Information;
    using Auriga.Model.Information.Datavalue;
    using Auriga.Model.Modellingcore;
    using Auriga.Validation.Rules.Common;
    using Auriga.Validation.Rules.DataA;

    /// <summary>
    /// The checks of the category <c>design/well-formedness/data</c> for properties and the elements of
    /// exchange items: the direction of an element, the multiplicity, the default and null value, and a
    /// property that has the name of an inherited one.
    /// </summary>
    public sealed class PropertyRules : RuleChecker
    {
        /// <summary>
        /// DWF_D_43: an element of an exchange item has a direction when the exchange item is an operation,
        /// and has none otherwise.
        /// </summary>
        /// <param name="element">the element of an exchange item</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_D_43")]
        public IEnumerable<Violation> CheckDirectionFitsMechanism(IExchangeItemElement element, IValidationContext context)
        {
            if (!(element.Container is IExchangeItem exchangeItem))
            {
                yield break;
            }

            // a direction that is not stored is the first one of the metamodel: in
            var hasDirection = (element.Direction ?? ParameterDirection.IN) != ParameterDirection.UNSET;

            if (exchangeItem.ExchangeMechanism == ExchangeMechanism.OPERATION)
            {
                if (!hasDirection)
                {
                    yield return Violation(element, $"{element.Describe()} has no direction, which it needs because {exchangeItem.Describe()} is an operation.", exchangeItem);
                }
            }
            else if (hasDirection)
            {
                yield return Violation(element, $"{element.Describe()} has a direction, which is meant for an operation only: {exchangeItem.Describe()} has the exchange mechanism {exchangeItem.ExchangeMechanism}.", exchangeItem);
            }
        }

        /// <summary>
        /// DWF_D_49: a property that is part of the key has the maximum multiplicity 1.
        /// </summary>
        /// <param name="element">the property</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_D_49")]
        public IEnumerable<Violation> CheckKeyPartHasMaximumOne(IProperty element, IValidationContext context)
        {
            if (element.Container is INamedElement owner && element.IsPartOfKey == true && DataBHelpers.DescribeBound(element.OwnedMaxCard, context.Index) != "1")
            {
                yield return Violation(element, $"{element.Describe()} of {owner.Describe()} is part of the key and needs the maximum multiplicity 1.", owner);
            }
        }

        /// <summary>
        /// DWF_D_50: the maximum multiplicity of a property of a class or an association, unless the
        /// property is abstract, is a whole number above zero.
        /// </summary>
        /// <param name="element">the property</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_D_50")]
        public IEnumerable<Violation> CheckPropertyMaximumIsNatural(IProperty element, IValidationContext context)
        {
            return ReportBound(element, element.IsAbstract != true && (element.Container is IAssociation || element.Container is IClass), true, context.Index);
        }

        /// <summary>
        /// DWF_D_50: the maximum multiplicity of an element of an exchange item is a whole number above zero.
        /// </summary>
        /// <param name="element">the element of an exchange item</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_D_50")]
        public IEnumerable<Violation> CheckElementMaximumIsNatural(IExchangeItemElement element, IValidationContext context)
        {
            return ReportBound(element, element.Container is INamedElement, true, context.Index);
        }

        /// <summary>
        /// DWF_D_51: the minimum multiplicity of a property of a class or an association, unless the
        /// property is abstract, is zero or a whole number above it.
        /// </summary>
        /// <param name="element">the property</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_D_51")]
        public IEnumerable<Violation> CheckPropertyMinimumIsNaturalOrZero(IProperty element, IValidationContext context)
        {
            return ReportBound(element, element.IsAbstract != true && (element.Container is IAssociation || element.Container is IClass), false, context.Index);
        }

        /// <summary>
        /// DWF_D_51: the minimum multiplicity of an element of an exchange item is zero or a whole number
        /// above it.
        /// </summary>
        /// <param name="element">the element of an exchange item</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_D_51")]
        public IEnumerable<Violation> CheckElementMinimumIsNaturalOrZero(IExchangeItemElement element, IValidationContext context)
        {
            return ReportBound(element, element.Container is INamedElement, false, context.Index);
        }

        /// <summary>
        /// DWF_D_52: the default value and the null value of a property of a class have no type, the type of
        /// the property, or a type that the type of the property specializes.
        /// </summary>
        /// <param name="element">the property</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_D_52")]
        public IEnumerable<Violation> CheckTypeOfDefaultAndNullValue(IProperty element, IValidationContext context)
        {
            if (!(element.Container is IClass owner))
            {
                yield break;
            }

            if (!HasFittingType(element.OwnedDefaultValue, element, context.Index))
            {
                yield return Violation(element, $"The default value of {element.Describe()} of {owner.Describe()} has a type that is neither the type of the property nor one that it specializes.", element.OwnedDefaultValue, owner);
            }

            if (!HasFittingType(element.OwnedNullValue, element, context.Index))
            {
                yield return Violation(element, $"The null value of {element.Describe()} of {owner.Describe()} has a type that is neither the type of the property nor one that it specializes.", element.OwnedNullValue, owner);
            }
        }

        /// <summary>
        /// DWF_D_53: a property of a class does not have the name of a property of a class that its class
        /// specializes.
        /// </summary>
        /// <param name="element">the property</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_D_53")]
        public IEnumerable<Violation> CheckPropertyDoesNotOverride(IProperty element, IValidationContext context)
        {
            if (!(element.Container is IClass owner))
            {
                yield break;
            }

            foreach (var inherited in QueryInheritedProperties(owner, context.Index))
            {
                if (inherited.Name == null)
                {
                    // Capella's check fails on an inherited property without a name; only that one is passed over
                    continue;
                }

                if (inherited.Name == element.Name)
                {
                    yield return Violation(element, $"{element.Describe()} of {owner.Describe()} has the name of a property of {inherited.Container!.Describe()}, which the class specializes.", owner, inherited.Container!, inherited);
                    yield break;
                }
            }
        }

        /// <summary>
        /// DWF_D_54: a property of a class that has the name of a property of a class that its class
        /// specializes, has the type of that property or a type that specializes it.
        /// </summary>
        /// <param name="element">the property</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_D_54")]
        public IEnumerable<Violation> CheckOverridingPropertyIsCovariant(IProperty element, IValidationContext context)
        {
            if (!(element.Container is IClass owner))
            {
                yield break;
            }

            foreach (var inherited in QueryInheritedProperties(owner, context.Index))
            {
                if (inherited.Name == null)
                {
                    // Capella's check fails on an inherited property without a name; only that one is passed over
                    continue;
                }

                if (inherited.Name == element.Name && !IsCovariant(element, inherited, context.Index))
                {
                    yield return Violation(element, $"{element.Describe()} of {owner.Describe()} has the name of a property of {inherited.Container!.Describe()}, which the class specializes, but its type is neither the type of that property nor one that specializes it.", owner, inherited.Container!, inherited);
                    yield break;
                }
            }
        }

        /// <summary>
        /// The properties of the classes that a class specializes, directly or not.
        /// </summary>
        /// <param name="owner">the class</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the properties, class by class</returns>
        private static IEnumerable<IProperty> QueryInheritedProperties(IClass owner, IModelIndex index)
        {
            return owner.QueryAllSupers(index).OfType<IClass>().SelectMany(parent => parent.QueryContainedProperties(index));
        }

        /// <summary>
        /// Tells whether a type is another type or specializes it, directly or not.
        /// </summary>
        /// <param name="type">the type, or <c>null</c></param>
        /// <param name="general">the other type, or <c>null</c></param>
        /// <param name="index">the index of the model</param>
        /// <returns>whether the first type is the second one or specializes it</returns>
        private static bool IsSameOrSpecializes(IAurigaElement? type, IAurigaElement? general, IModelIndex index)
        {
            return ReferenceEquals(type, general)
                || (type is IGeneralizableElement generalizable && generalizable.QueryAllSupers(index).Exists(super => ReferenceEquals(super, general)));
        }

        /// <summary>
        /// Tells whether the type of a property is the type of an inherited property or specializes it. A
        /// type in a file that is not loaded is neither: Capella keeps an empty element for each reference
        /// to it, which is equal to no other element and specializes nothing.
        /// </summary>
        /// <param name="property">the property</param>
        /// <param name="inherited">the inherited property</param>
        /// <param name="index">the index of the model</param>
        /// <returns>whether the type of the property is the type of the inherited one or specializes it</returns>
        private static bool IsCovariant(IProperty property, IProperty inherited, IModelIndex index)
        {
            if (DataBHelpers.QueryTypeEnd(property).IsUnloaded || DataBHelpers.QueryTypeEnd(inherited).IsUnloaded)
            {
                return false;
            }

            return IsSameOrSpecializes(property.AbstractType, inherited.AbstractType, index);
        }

        /// <summary>
        /// Tells whether a default or null value fits its property: there is none, it has no type, or its
        /// type is the type of the property or one that the type of the property specializes. A type of the
        /// value in a file that is not loaded does not fit: it is equal to no other type.
        /// </summary>
        /// <param name="value">the value, or <c>null</c></param>
        /// <param name="property">the property</param>
        /// <param name="index">the index of the model</param>
        /// <returns>whether the value fits</returns>
        private static bool HasFittingType(IDataValue? value, IProperty property, IModelIndex index)
        {
            if (value != null && DataBHelpers.QueryTypeEnd(value).IsUnloadedOf<IType>())
            {
                return false;
            }

            var valueType = value?.QueryType(index);

            return valueType == null || IsSameOrSpecializes(property.QueryType(index), valueType, index);
        }

        /// <summary>
        /// Reports a bound of a multiplicity that is not a whole number that is high enough.
        /// </summary>
        /// <param name="element">the property or the element of an exchange item</param>
        /// <param name="applies">whether the rule applies to the element</param>
        /// <param name="maximum"><c>true</c> for the maximum, which is above zero; <c>false</c> for the minimum, which can be zero</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the violations</returns>
        private static IEnumerable<Violation> ReportBound(IMultiplicityElement element, bool applies, bool maximum, IModelIndex index)
        {
            if (!applies)
            {
                yield break;
            }

            var number = DataBHelpers.ReadWholeNumber(maximum ? element.OwnedMaxCard : element.OwnedMinCard, index);

            if (number == null || number < (maximum ? 1 : 0))
            {
                var expected = maximum ? "a whole number above zero" : "zero or a whole number above it";

                yield return Violation(element, $"The {(maximum ? "maximum" : "minimum")} multiplicity of {element.Describe()} of {element.Container!.Describe()} is not {expected}.", element.Container!);
            }
        }
    }
}
