// ------------------------------------------------------------------------------------------------
// <copyright file="DataValueFamilyRules.cs" company="Starion Group S.A.">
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
    using Auriga.Model.Information;
    using Auriga.Model.Information.Datatype;
    using Auriga.Model.Information.Datavalue;
    using Auriga.Validation.Rules.Common;

    /// <summary>
    /// The checks of the category <c>design/well-formedness/data</c> for data values: the type of each family
    /// of values, the name of a value that stands on its own, and the literals of an enumeration.
    /// </summary>
    public sealed class DataValueFamilyRules : RuleChecker
    {
        /// <summary>
        /// DWF_D_33: a string value that is not an expression has a type.
        /// </summary>
        /// <param name="element">the string value</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_D_33")]
        public IEnumerable<Violation> CheckStringValueHasType(IAbstractStringValue element, IValidationContext context)
        {
            return ReportMissingType(element, !(element is IAbstractExpressionValue));
        }

        /// <summary>
        /// DWF_D_34: a complex value that is not an expression has a type.
        /// </summary>
        /// <param name="element">the complex value</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_D_34")]
        public IEnumerable<Violation> CheckComplexValueHasType(IAbstractComplexValue element, IValidationContext context)
        {
            return ReportMissingType(element, !(element is IAbstractExpressionValue));
        }

        /// <summary>
        /// DWF_D_35: a reference to an enumeration value has a type.
        /// </summary>
        /// <param name="element">the reference</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_D_35")]
        public IEnumerable<Violation> CheckEnumerationReferenceHasType(IEnumerationReference element, IValidationContext context)
        {
            return ReportMissingType(element, true);
        }

        /// <summary>
        /// DWF_D_36: a numeric value that is not an expression has a type.
        /// </summary>
        /// <param name="element">the numeric value</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_D_36")]
        public IEnumerable<Violation> CheckNumericValueHasType(INumericValue element, IValidationContext context)
        {
            return ReportMissingType(element, !(element is IAbstractExpressionValue));
        }

        /// <summary>
        /// DWF_D_37: an expression has a type.
        /// </summary>
        /// <param name="element">the expression</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_D_37")]
        public IEnumerable<Violation> CheckExpressionHasType(IAbstractExpressionValue element, IValidationContext context)
        {
            return ReportMissingType(element, true);
        }

        /// <summary>
        /// DWF_D_39: a value that is defined on its own in a package, a data type, a collection or a class
        /// has a name.
        /// </summary>
        /// <param name="element">the value</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_D_39")]
        public IEnumerable<Violation> CheckStandaloneValueHasName(IDataValue element, IValidationContext context)
        {
            var values = element.Container switch
            {
                IDataValueContainer container => container.OwnedDataValues,
                IClass owner => owner.OwnedDataValues,
                _ => null,
            };

            if (values != null && values.Any(value => ReferenceEquals(value, element)) && string.IsNullOrEmpty(element.Name))
            {
                yield return Violation(element, $"{element.Describe()} is defined in {element.Container!.Describe()} and needs a name.", element.Container!);
            }
        }

        /// <summary>
        /// DWF_D_44: the values of the literals of an enumeration fit its domain type. With a domain type
        /// every literal has a value, and those values are either all without a type or all of the domain
        /// type or a type that specializes it. Without a domain type either no literal has a value, or every
        /// literal has a numeric value.
        /// </summary>
        /// <param name="element">the enumeration</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_D_44")]
        public IEnumerable<Violation> CheckLiteralValuesFitDomainType(IEnumeration element, IValidationContext context)
        {
            var values = ReadDomainValues(element);

            if (values == null || values.Count == 0)
            {
                // without literals there is nothing to check, and references that refer to each other without end Capella cannot check
                yield break;
            }

            // a domain type in a file that is not loaded is a domain type, which no value has as its type
            var domainType = DataBHelpers.OnlyWithClass(element.QueryEnd(nameof(IEnumeration.DomainType), element.DomainType));
            var loaded = domainType.Element as IDataType;

            if (!domainType.IsAbsent)
            {
                if (!AreDefined(values) || !FitDomainType(values, loaded, context.Index))
                {
                    yield return loaded != null
                        ? Violation(element, $"{element.Describe()} has the domain type {loaded.Describe()}: each of its literals needs a value, and those values are either all without a type or all of that type or a type that specializes it.", loaded)
                        : Violation(element, $"{element.Describe()} has a domain type in a file that is not loaded: each of its literals needs a value, and those values are all without a type.");
                }
            }
            else if (!(AreDefined(values) && values.TrueForAll(value => value.IsNumeric)) && !AreUndefined(values))
            {
                yield return Violation(element, $"{element.Describe()} has no domain type: either none of its literals has a value, or each of them has a numeric value.");
            }
        }

        /// <summary>
        /// DWF_D_56: a literal of an enumeration has that enumeration as its type.
        /// </summary>
        /// <param name="element">the literal</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_D_56")]
        public IEnumerable<Violation> CheckEnumerationLiteralType(IEnumerationLiteral element, IValidationContext context)
        {
            if (element.Container is IEnumeration owner && !ReferenceEquals(element.AbstractType, owner))
            {
                var current = element.AbstractType == null ? "has no type" : $"has the type {element.AbstractType.Describe()}";

                yield return Violation(element, $"{element.Describe()} is a literal of {owner.Describe()}, but {current}.", owner, element.AbstractType!);
            }
        }

        /// <summary>
        /// DWF_D_57: a literal of an enumeration is among the literals of the enumeration, not among its
        /// other values.
        /// </summary>
        /// <param name="element">the literal</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_D_57")]
        public IEnumerable<Violation> CheckEnumerationLiteralIsAmongLiterals(IEnumerationLiteral element, IValidationContext context)
        {
            if (element.Container is IEnumeration owner && owner.OwnedDataValues.Any(value => ReferenceEquals(value, element)))
            {
                yield return Violation(element, $"{element.Describe()} is stored among the data values of {owner.Describe()} and not among its literals.", owner);
            }
        }

        /// <summary>
        /// DWF_D_57: a literal of a boolean type is among the literals of the type, not among its other
        /// values.
        /// </summary>
        /// <param name="element">the literal</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_D_57")]
        public IEnumerable<Violation> CheckBooleanLiteralIsAmongLiterals(ILiteralBooleanValue element, IValidationContext context)
        {
            if (element.Container is IBooleanType owner && owner.OwnedDataValues.Any(value => ReferenceEquals(value, element)))
            {
                yield return Violation(element, $"{element.Describe()} is stored among the data values of {owner.Describe()} and not among its literals.", owner);
            }
        }

        /// <summary>
        /// Reports a value without a type.
        /// </summary>
        /// <param name="value">the value</param>
        /// <param name="applies">whether the rule applies to the value</param>
        /// <returns>the violations</returns>
        private static IEnumerable<Violation> ReportMissingType(IDataValue value, bool applies)
        {
            // a type in a file that is not loaded is a type
            if (applies && DataBHelpers.QueryTypeEnd(value).IsAbsent)
            {
                yield return Violation(value, $"{value.Describe()} has no type.");
            }
        }

        /// <summary>
        /// The value of each literal of an enumeration.
        /// </summary>
        /// <param name="enumeration">the enumeration</param>
        /// <returns>the values, or <c>null</c> when the references of a value refer to each other without end</returns>
        private static List<DomainValue>? ReadDomainValues(IEnumeration enumeration)
        {
            var values = new List<DomainValue>();

            foreach (var literal in enumeration.OwnedLiterals.Where(literal => literal != null))
            {
                if (!DataBHelpers.TryResolveLiteral(literal.DomainValue, out var value, out var unloadedClass))
                {
                    return null;
                }

                values.Add(new DomainValue(literal.DomainValue != null, value, unloadedClass));
            }

            return values;
        }

        /// <summary>
        /// Tells whether the literals of an enumeration count as having a value. The literals are looked at
        /// in their order: one without a value, or with an empty numeric or string value, decides that they
        /// have none, and a boolean value decides that they have one.
        /// </summary>
        /// <param name="values">the value of each literal</param>
        /// <returns>whether the literals count as having a value</returns>
        private static bool AreDefined(List<DomainValue> values)
        {
            foreach (var value in values)
            {
                if (!value.IsSet)
                {
                    return false;
                }

                if (value.IsBoolean)
                {
                    return true;
                }

                if (value.HasText == false)
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// Tells whether no literal of an enumeration has a value: none leads to a boolean value, or to a
        /// numeric or string value with a text.
        /// </summary>
        /// <param name="values">the value of each literal</param>
        /// <returns>whether the literals count as having no value</returns>
        private static bool AreUndefined(List<DomainValue> values)
        {
            return values.TrueForAll(value => !value.IsSet || !(value.IsBoolean || value.HasText == true));
        }

        /// <summary>
        /// Tells whether the values of the literals of an enumeration fit its domain type: they are literal
        /// values, and as the first one they all have no type, or all have the domain type or a type that
        /// specializes it.
        /// </summary>
        /// <param name="values">the value of each literal</param>
        /// <param name="domainType">the domain type of the enumeration, or <c>null</c> when it is in a file that is not loaded</param>
        /// <param name="index">the index of the model</param>
        /// <returns>whether the values fit</returns>
        private static bool FitDomainType(List<DomainValue> values, IDataType? domainType, IModelIndex index)
        {
            if (!values.TrueForAll(value => value.IsLiteral))
            {
                return false;
            }

            if (!values[0].HasType)
            {
                return values.TrueForAll(value => !value.HasType);
            }

            if (domainType == null)
            {
                return false;
            }

            var allowed = DataBHelpers.QueryAllSubs(domainType, index);

            return values.TrueForAll(value => value.Type != null && (ReferenceEquals(value.Type, domainType) || allowed.Exists(type => ReferenceEquals(type, value.Type))));
        }

        /// <summary>
        /// The value of a literal of an enumeration: the literal value at the end of the references that
        /// its domain value follows. Capella keeps an empty value for a literal value in a file that is not
        /// loaded: a value of its class without a text and without a type.
        /// </summary>
        private readonly struct DomainValue
        {
            /// <summary>
            /// The literal value, or <c>null</c> when there is none or it is not loaded.
            /// </summary>
            private readonly IDataValue? literal;

            /// <summary>
            /// The name of the class of a literal value in a file that is not loaded, or <c>null</c>.
            /// </summary>
            private readonly string? unloadedClass;

            /// <summary>
            /// Initializes a new instance of the <see cref="DomainValue"/> struct.
            /// </summary>
            /// <param name="isSet">whether the literal of the enumeration has a domain value</param>
            /// <param name="literal">the literal value that the domain value leads to, or <c>null</c></param>
            /// <param name="unloadedClass">the name of the class of that literal value when it is in a file that is not loaded, or <c>null</c></param>
            public DomainValue(bool isSet, IDataValue? literal, string? unloadedClass)
            {
                this.IsSet = isSet;
                this.literal = literal;
                this.unloadedClass = unloadedClass;
            }

            /// <summary>
            /// Gets a value indicating whether the literal of the enumeration has a domain value.
            /// </summary>
            public bool IsSet { get; }

            /// <summary>
            /// Gets a value indicating whether the value is a literal boolean value.
            /// </summary>
            public bool IsBoolean => this.literal is ILiteralBooleanValue || this.unloadedClass == nameof(LiteralBooleanValue);

            /// <summary>
            /// Gets a value indicating whether the value is a numeric value.
            /// </summary>
            public bool IsNumeric => this.literal is INumericValue || this.unloadedClass == nameof(LiteralNumericValue);

            /// <summary>
            /// Gets a value indicating whether the value is a literal boolean, numeric or string value.
            /// </summary>
            public bool IsLiteral => this.literal is ILiteralBooleanValue || this.literal is ILiteralNumericValue || this.literal is ILiteralStringValue || this.unloadedClass != null;

            /// <summary>
            /// Gets whether a literal numeric or string value has a text; <c>null</c> for another kind of
            /// value.
            /// </summary>
            public bool? HasText => this.literal switch
            {
                ILiteralNumericValue numeric => !string.IsNullOrEmpty(numeric.Value),
                ILiteralStringValue text => !string.IsNullOrEmpty(text.Value),
                _ => this.unloadedClass == nameof(LiteralNumericValue) || this.unloadedClass == nameof(LiteralStringValue) ? false : (bool?)null,
            };

            /// <summary>
            /// Gets a value indicating whether the value has a type, loaded or not.
            /// </summary>
            public bool HasType => this.literal != null && !DataBHelpers.QueryTypeEnd(this.literal).IsAbsent;

            /// <summary>
            /// Gets the type of the value, or <c>null</c> when it has none or its type is not loaded.
            /// </summary>
            public IAurigaElement? Type => this.literal?.AbstractType;
        }
    }
}
