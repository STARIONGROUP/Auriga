// ------------------------------------------------------------------------------------------------
// <copyright file="DataValueRules.cs" company="Starion Group S.A.">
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
    using System.Globalization;
    using System.Text.RegularExpressions;

    using Auriga.Extensions;
    using Auriga.Model.Information;
    using Auriga.Model.Information.Datatype;
    using Auriga.Model.Information.Datavalue;
    using Auriga.Validation.Rules.Common;

    /// <summary>
    /// The checks of the category <c>design/well-formedness/data</c> for data types and data values: the
    /// pattern of a data type, the literals of a boolean type, and the type, unit and text of a value.
    /// </summary>
    public sealed class DataValueRules : RuleChecker
    {
        /// <summary>
        /// The name of the property with which a reference to a value refers to that value; every kind of
        /// reference has a property with this name.
        /// </summary>
        private const string ReferencedValueProperty = nameof(INumericReference.ReferencedValue);

        /// <summary>
        /// The time a value gets to match a pattern; a pattern that needs more is taken not to match.
        /// </summary>
        private static readonly TimeSpan MatchTimeout = TimeSpan.FromSeconds(2);

        /// <summary>
        /// DWF_D_21: the pattern of a data type is a regular expression.
        /// </summary>
        /// <param name="element">the data type</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_D_21")]
        public IEnumerable<Violation> CheckPatternIsRegularExpression(IDataType element, IValidationContext context)
        {
            if (element.Pattern != null && TryCreateExpression(element.Pattern) == null)
            {
                yield return Violation(element, $"The pattern '{element.Pattern}' of {element.Describe()} is not a regular expression.");
            }
        }

        /// <summary>
        /// DWF_D_22: the two literals of a boolean type have different values.
        /// </summary>
        /// <param name="element">the boolean type</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_D_22")]
        public IEnumerable<Violation> CheckBooleanLiteralsDiffer(IBooleanType element, IValidationContext context)
        {
            var literals = element.OwnedLiterals;

            if (literals.Count == 2 && literals[0] != null && literals[1] != null && (literals[0].Value == true) == (literals[1].Value == true))
            {
                yield return Violation(element, $"The two literals of {element.Describe()} have the same value.", literals[0], literals[1]);
            }
        }

        /// <summary>
        /// DWF_D_23: a numeric value with a unit, whose type is a physical quantity, has the unit of that
        /// physical quantity. A unit in a file that is not loaded is the same as no other unit, and a
        /// physical quantity in such a file has no unit.
        /// </summary>
        /// <param name="element">the numeric value</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_D_23")]
        public IEnumerable<Violation> CheckUnitIsThatOfPhysicalQuantity(INumericValue element, IValidationContext context)
        {
            var unit = element.QueryEnd(nameof(INumericValue.Unit), element.Unit);
            var type = element.QueryTypeEnd();

            if (unit.IsAbsent || !type.Is<IPhysicalQuantity>())
            {
                yield break;
            }

            var quantity = type.Element as IPhysicalQuantity;
            var expected = quantity == null ? default : quantity.QueryEnd(nameof(IPhysicalQuantity.Unit), quantity.Unit);

            if (unit.Element == null || !ReferenceEquals(expected.Element, unit.Element))
            {
                yield return Violation(element, $"{element.Describe()} has {unit.Describe()}, which is not the unit of its type {type.Describe()}, which has {(expected.IsAbsent ? "no unit" : expected.Describe())}.", DataAHelpers.QueryLoaded(unit, type));
            }
        }

        /// <summary>
        /// DWF_D_24: a literal numeric or string value has a text, and that text matches the pattern of the
        /// type of the value. Without a pattern the text is a number of the kind of a numeric type; without a
        /// data type it is an integer.
        /// </summary>
        /// <param name="element">the value</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_D_24")]
        public IEnumerable<Violation> CheckValueMatchesPattern(IDataValue element, IValidationContext context)
        {
            string? text;

            switch (element)
            {
                case ILiteralNumericValue numeric:
                    text = numeric.Value;
                    break;
                case ILiteralStringValue literal:
                    text = literal.Value;
                    break;
                default:
                    yield break;
            }

            if (string.IsNullOrWhiteSpace(text))
            {
                yield return Violation(element, $"{element.Describe()} has no value.");
                yield break;
            }

            var problem = DescribeMismatch(text!, element.QueryTypeEnd());

            if (problem != null)
            {
                yield return Violation(element, $"The value '{text}' of {element.Describe()} {problem}.");
            }
        }

        /// <summary>
        /// DWF_D_26: a literal of a boolean type has that boolean type as its type.
        /// </summary>
        /// <param name="element">the literal</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_D_26")]
        public IEnumerable<Violation> CheckBooleanLiteralType(ILiteralBooleanValue element, IValidationContext context)
        {
            if (element.Container is IBooleanType owner && !ReferenceEquals(element.AbstractType, owner))
            {
                yield return Violation(element, $"{element.Describe()} is a literal of {owner.Describe()}, but does not have it as its type.", owner);
            }
        }

        /// <summary>
        /// DWF_D_28: the value that a reference to a value refers to has a name. Of a value in a file that
        /// is not loaded the name cannot be read.
        /// </summary>
        /// <param name="element">the value</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_D_28")]
        public IEnumerable<Violation> CheckReferencedValueHasName(IDataValue element, IValidationContext context)
        {
            IDataValue? referenced = element switch
            {
                IBooleanReference reference => reference.ReferencedValue,
                INumericReference reference => reference.ReferencedValue,
                IStringReference reference => reference.ReferencedValue,
                IEnumerationReference reference => reference.ReferencedValue,
                IComplexValueReference reference => reference.ReferencedValue,
                ICollectionValueReference reference => reference.ReferencedValue,
                _ => null,
            };

            if (referenced != null && string.IsNullOrEmpty(referenced.Name))
            {
                yield return Violation(element, $"{element.Describe()} refers to a value without a name.", referenced);
            }

            if (referenced == null && IsValueReference(element) && element.QueryEnd(ReferencedValueProperty, null).IsUnloaded)
            {
                yield return Violation(element, $"{element.Describe()} refers to a value in a file that is not loaded, of which the name cannot be read.");
            }
        }

        /// <summary>
        /// DWF_D_30: a boolean value that is not an expression has a type. A type in a file that is not
        /// loaded is a type.
        /// </summary>
        /// <param name="element">the boolean value</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_D_30")]
        public IEnumerable<Violation> CheckBooleanValueHasType(IAbstractBooleanValue element, IValidationContext context)
        {
            if (!(element is IAbstractExpressionValue) && element.QueryTypeEnd().IsAbsent)
            {
                yield return Violation(element, $"{element.Describe()} has no type.");
            }
        }

        /// <summary>
        /// DWF_D_32: a collection value, or a reference to one, has a type. A type in a file that is not
        /// loaded is a type.
        /// </summary>
        /// <param name="element">the collection value</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_D_32")]
        public IEnumerable<Violation> CheckCollectionValueHasType(IAbstractCollectionValue element, IValidationContext context)
        {
            if (element.QueryTypeEnd().IsAbsent)
            {
                yield return Violation(element, $"{element.Describe()} has no type.");
            }
        }

        /// <summary>
        /// Says what is wrong with the text of a value for its type. A data type in a file that is not
        /// loaded has no pattern, and is a numeric type of whole numbers when it is a numeric type.
        /// </summary>
        /// <param name="text">the text of the value</param>
        /// <param name="type">the end of the reference of the value to its type</param>
        /// <returns>the end of a sentence that starts with the value, or <c>null</c> when the text is right</returns>
        private static string? DescribeMismatch(string text, ReferenceEnd type)
        {
            if (type.Element is IDataType dataType)
            {
                return DescribeMismatch(text, dataType);
            }

            if (type.IsUnloaded && type.Is<IDataType>() && !type.Is<INumericType>())
            {
                return $"cannot be checked, because its type, {type.Describe()}, has no pattern that can be read";
            }

            return IsInteger(text) ? null : "is not an integer, as is expected of a value without a data type";
        }

        /// <summary>
        /// Tells whether a value is a reference to another value.
        /// </summary>
        /// <param name="value">the value</param>
        /// <returns>whether the value is a reference</returns>
        private static bool IsValueReference(IDataValue value)
        {
            return value is IBooleanReference || value is INumericReference || value is IStringReference
                || value is IEnumerationReference || value is IComplexValueReference || value is ICollectionValueReference;
        }

        /// <summary>
        /// Makes the regular expression of a pattern.
        /// </summary>
        /// <param name="pattern">the pattern</param>
        /// <returns>the regular expression, which matches a whole text only, or <c>null</c> when the pattern is not one</returns>
        private static Regex? TryCreateExpression(string pattern)
        {
            try
            {
                // the pattern on its own is parsed first, so that one with an unbalanced parenthesis is not
                // repaired by the group that is put around it
                _ = new Regex(pattern, RegexOptions.CultureInvariant, MatchTimeout);

                return new Regex($@"\A(?:{pattern})\z", RegexOptions.CultureInvariant, MatchTimeout);
            }
            catch (ArgumentException)
            {
                return null;
            }
        }

        /// <summary>
        /// Says what is wrong with the text of a value for its data type.
        /// </summary>
        /// <param name="text">the text of the value</param>
        /// <param name="type">the data type of the value</param>
        /// <returns>the end of a sentence that starts with the value, or <c>null</c> when the text is right</returns>
        private static string? DescribeMismatch(string text, IDataType type)
        {
            var pattern = type.Pattern;

            if (!string.IsNullOrWhiteSpace(pattern) && pattern.Length > 1)
            {
                return IsMatch(text, pattern) ? null : $"does not match the pattern '{pattern}' of {type.Describe()}";
            }

            if (!(type is INumericType numericType))
            {
                return $"cannot be checked, because {type.Describe()} has no pattern";
            }

            if (numericType.Kind == NumericTypeKind.FLOAT)
            {
                return IsFloat(text) ? null : $"is not a floating-point number, as {type.Describe()} asks for";
            }

            return IsInteger(text) ? null : $"is not an integer, as {type.Describe()} asks for";
        }

        /// <summary>
        /// Tells whether a whole text matches a pattern. A pattern that is not a regular expression, or that
        /// takes too long, does not match.
        /// </summary>
        /// <param name="text">the text</param>
        /// <param name="pattern">the pattern</param>
        /// <returns>whether the text matches</returns>
        private static bool IsMatch(string text, string pattern)
        {
            try
            {
                return TryCreateExpression(pattern)?.IsMatch(text) == true;
            }
            catch (RegexMatchTimeoutException)
            {
                return false;
            }
        }

        /// <summary>
        /// Tells whether a text is an integer of 32 bits: digits with an optional sign.
        /// </summary>
        /// <param name="text">the text</param>
        /// <returns>whether the text is an integer</returns>
        private static bool IsInteger(string text)
        {
            return int.TryParse(text, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out _);
        }

        /// <summary>
        /// Tells whether a text is a floating-point number, with a point as the decimal separator.
        /// </summary>
        /// <param name="text">the text</param>
        /// <returns>whether the text is a floating-point number</returns>
        private static bool IsFloat(string text)
        {
            var number = text.Trim();

            // Java, which Capella is written in, accepts a type suffix after the number
            if (number.Length > 1 && "fFdD".IndexOf(number[number.Length - 1]) >= 0 && (char.IsDigit(number[number.Length - 2]) || number[number.Length - 2] == '.'))
            {
                number = number.Substring(0, number.Length - 1);
            }

            return double.TryParse(number, NumberStyles.Float, CultureInfo.InvariantCulture, out _);
        }
    }
}
