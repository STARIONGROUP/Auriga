// ------------------------------------------------------------------------------------------------
// <copyright file="UnionRules.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Rules.DataA
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    using Auriga.Extensions;
    using Auriga.Model.Capellacore;
    using Auriga.Model.Information;
    using Auriga.Model.Information.Datatype;
    using Auriga.Model.Information.Datavalue;
    using Auriga.Validation.Rules.Common;

    /// <summary>
    /// The checks of the category <c>design/well-formedness/data</c> for unions: the discriminant of a union
    /// and the qualifiers of its properties.
    /// </summary>
    public sealed class UnionRules : RuleChecker
    {
        /// <summary>
        /// DWF_D_01: every property of a union with a discriminant has a qualifier, except the discriminant
        /// and the default property. A discriminant and a qualifier in a file that is not loaded count.
        /// </summary>
        /// <param name="element">the union</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_D_01")]
        public IEnumerable<Violation> CheckPropertiesHaveQualifier(IUnion element, IValidationContext context)
        {
            if (!IsPlainUnion(element) || QueryDiscriminantEnd(element).IsAbsent)
            {
                yield break;
            }

            foreach (var property in QueryQualifiedProperties(element, context.Index).Where(property => !HasQualifier(property)))
            {
                yield return Violation(element, $"{property.Describe()} of {element.Describe()} has no qualifier.", property);
            }
        }

        /// <summary>
        /// DWF_D_02: a value is the qualifier of at most one property of a union.
        /// </summary>
        /// <param name="element">the union</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_D_02")]
        public IEnumerable<Violation> CheckQualifiersAreUsedOnce(IUnion element, IValidationContext context)
        {
            if (!IsPlainUnion(element))
            {
                yield break;
            }

            var seen = new HashSet<IDataValue>();

            foreach (var property in QueryQualifiedProperties(element, context.Index))
            {
                foreach (var qualifier in property.Qualifier.Where(qualifier => qualifier != null))
                {
                    if (!seen.Add(qualifier))
                    {
                        yield return Violation(element, $"{qualifier.Describe()} is a qualifier of {property.Describe()} and is already a qualifier in {element.Describe()}.", property, qualifier);
                    }
                }
            }
        }

        /// <summary>
        /// DWF_D_03: the discriminant of a union has no qualifier. A qualifier in a file that is not loaded
        /// is a qualifier.
        /// </summary>
        /// <param name="element">the union</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_D_03")]
        public IEnumerable<Violation> CheckDiscriminantHasNoQualifier(IUnion element, IValidationContext context)
        {
            var discriminant = element.Discriminant;

            if (discriminant != null && HasQualifier(discriminant))
            {
                yield return Violation(element, $"{discriminant.Describe()} is the discriminant of {element.Describe()} and has a qualifier.", discriminant);
            }
        }

        /// <summary>
        /// DWF_D_08: a union has a discriminant. A discriminant in a file that is not loaded is one.
        /// </summary>
        /// <param name="element">the union</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_D_08")]
        public IEnumerable<Violation> CheckUnionHasDiscriminant(IUnion element, IValidationContext context)
        {
            if (QueryDiscriminantEnd(element).IsAbsent)
            {
                yield return Violation(element, $"{element.Describe()} has no discriminant.");
            }
        }

        /// <summary>
        /// DWF_D_13: a qualifier of a property of a union fits the type of the discriminant of the union. A
        /// qualifier with a type fits when that type is of the kind of the type of the discriminant or of one
        /// of its sub types; a qualifier without a type fits when it is a value of the right nature, such as a
        /// numeric value for a numeric type. Of a type or a qualifier in a file that is not loaded only the
        /// class is known: such a type has no sub types, and such a qualifier has no type.
        /// </summary>
        /// <param name="element">the property of a union</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_D_13")]
        public IEnumerable<Violation> CheckQualifiersFitDiscriminant(IUnionProperty element, IValidationContext context)
        {
            if (!(element.Container is IUnion union) || union.Discriminant == null)
            {
                yield break;
            }

            var discriminantType = union.Discriminant.QueryTypeEnd();

            if (!discriminantType.Is<IDataType>())
            {
                yield break;
            }

            var kinds = discriminantType.Element is IDataType loaded
                ? QuerySelfAndSubTypes(loaded, context.Index).Select(type => type.GetType().Name).ToList()
                : new List<string> { discriminantType.TypeName! };

            var qualifiers = element.Qualifier.Where(qualifier => qualifier != null)
                .Select(qualifier => new ReferenceEnd(qualifier))
                .Concat(element.QueryUnloadedEnds(nameof(IUnionProperty.Qualifier)));

            foreach (var qualifier in qualifiers.Where(qualifier => !FitsDiscriminant(qualifier, discriminantType, kinds)))
            {
                var subject = qualifier.Describe();

                yield return Violation(element, $"{char.ToUpperInvariant(subject[0])}{subject.Substring(1)}, a qualifier of {element.Describe()}, does not fit the type of the discriminant, {discriminantType.Describe()}.", DataAHelpers.QueryLoaded(qualifier, discriminantType));
            }
        }

        /// <summary>
        /// DWF_D_17: every value that the type of the discriminant of a union owns is the qualifier of a
        /// property of the union.
        /// </summary>
        /// <param name="element">the union</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_D_17")]
        public IEnumerable<Violation> CheckValuesOfDiscriminantAreQualifiers(IUnion element, IValidationContext context)
        {
            if (!IsPlainUnion(element) || !(element.Discriminant?.AbstractType is IDataType discriminantType))
            {
                yield break;
            }

            var properties = element.QueryContainedUnionProperties(context.Index).ToList();

            foreach (var value in discriminantType.OwnedDataValues.Where(value => value != null))
            {
                if (!properties.Exists(property => property.Qualifier.Contains(value)))
                {
                    yield return Violation(element, $"{value.Describe()} of {discriminantType.Describe()}, the type of the discriminant of {element.Describe()}, is not a qualifier of a property of that union.", value, element.Discriminant);
                }
            }
        }

        /// <summary>
        /// The end of the reference of a union to its discriminant, which tells a discriminant in a file
        /// that is not loaded from no discriminant.
        /// </summary>
        /// <param name="union">the union</param>
        /// <returns>the end of the reference</returns>
        private static ReferenceEnd QueryDiscriminantEnd(IUnion union)
        {
            return union.QueryEnd(nameof(IUnion.Discriminant), union.Discriminant);
        }

        /// <summary>
        /// Tells whether a property of a union has a qualifier, also one in a file that is not loaded.
        /// </summary>
        /// <param name="property">the property</param>
        /// <returns>whether the property has a qualifier</returns>
        private static bool HasQualifier(IUnionProperty property)
        {
            return property.Qualifier.Count > 0 || property.QueryUnloadedEnds(nameof(IUnionProperty.Qualifier)).Count > 0;
        }

        /// <summary>
        /// Tells whether a qualifier fits the type of a discriminant: by the class of its type when it has
        /// one, and otherwise by its own nature.
        /// </summary>
        /// <param name="qualifier">the qualifier</param>
        /// <param name="discriminantType">the type of the discriminant</param>
        /// <param name="kinds">the names of the classes of the type of the discriminant and of its sub types</param>
        /// <returns>whether the qualifier fits</returns>
        private static bool FitsDiscriminant(ReferenceEnd qualifier, ReferenceEnd discriminantType, List<string> kinds)
        {
            var typeName = qualifier.Element is IDataValue value ? value.QueryTypeEnd().ClassName : null;

            return typeName != null
                ? kinds.Exists(kind => string.Equals(kind, typeName, StringComparison.OrdinalIgnoreCase))
                : IsValueOfNature(qualifier, discriminantType);
        }

        /// <summary>
        /// Tells whether a union is of the kind union, and not a variant. A kind that is not stored is the
        /// first one of the metamodel, which is union.
        /// </summary>
        /// <param name="union">the union</param>
        /// <returns>whether the union is of the kind union</returns>
        private static bool IsPlainUnion(IUnion union)
        {
            return (union.Kind ?? UnionKind.UNION) == UnionKind.UNION;
        }

        /// <summary>
        /// The properties of a union that are selected by a qualifier: all but the discriminant and the
        /// default property.
        /// </summary>
        /// <param name="union">the union</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the properties</returns>
        private static IEnumerable<IUnionProperty> QueryQualifiedProperties(IUnion union, IModelIndex index)
        {
            return union.QueryContainedUnionProperties(index)
                .Where(property => !ReferenceEquals(property, union.Discriminant) && !ReferenceEquals(property, union.DefaultProperty));
        }

        /// <summary>
        /// A type and the types that specialize it, directly or not.
        /// </summary>
        /// <param name="type">the type</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the type and its sub types</returns>
        private static List<IGeneralizableElement> QuerySelfAndSubTypes(IGeneralizableElement type, IModelIndex index)
        {
            var result = new List<IGeneralizableElement> { type };

            for (var position = 0; position < result.Count; position++)
            {
                result.AddRange(result[position].QuerySub(index).Where(sub => !result.Contains(sub)).Distinct().ToList());
            }

            return result;
        }

        /// <summary>
        /// Tells whether a value is of the nature of a data type: a numeric value for a numeric type, a
        /// boolean value for a boolean type, a string value for a string type and an enumeration value for an
        /// enumeration.
        /// </summary>
        /// <param name="value">the value</param>
        /// <param name="type">the data type</param>
        /// <returns>whether the value is of the nature of the type</returns>
        private static bool IsValueOfNature(ReferenceEnd value, ReferenceEnd type)
        {
            if (type.Is<INumericType>())
            {
                return value.Is<INumericValue>();
            }

            if (type.Is<IBooleanType>())
            {
                return value.Is<IAbstractBooleanValue>();
            }

            if (type.Is<IStringType>())
            {
                return value.Is<IAbstractStringValue>();
            }

            return type.Is<IEnumeration>() && value.Is<IAbstractEnumerationValue>();
        }
    }
}
