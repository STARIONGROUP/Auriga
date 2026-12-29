// ------------------------------------------------------------------------------------------------
// <copyright file="DataBHelpers.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Rules.DataB
{
    using System;
    using System.Collections.Concurrent;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;
    using System.Runtime.CompilerServices;

    using Auriga.Core;
    using Auriga.Extensions;
    using Auriga.Model.Capellacore;
    using Auriga.Model.Cs;
    using Auriga.Model.Ctx;
    using Auriga.Model.Epbs;
    using Auriga.Model.Information;
    using Auriga.Model.Information.Datatype;
    using Auriga.Model.Information.Datavalue;
    using Auriga.Model.La;
    using Auriga.Model.Modellingcore;
    using Auriga.Model.Oa;
    using Auriga.Model.Pa;
    using Auriga.Model.Pa.Deployment;
    using Auriga.Validation.Rules.Common;
    using Auriga.Validation.Rules.DataA;

    /// <summary>
    /// Questions about the data of a model (generalizations, associations, engineering levels, multiplicities
    /// and links in a text) that the second half of the checks of the category
    /// <c>design/well-formedness/data</c> ask.
    /// </summary>
    internal static class DataBHelpers
    {
        /// <summary>
        /// The identifiers of the elements of a model, made once for each index and kept as long as the index
        /// is in use.
        /// </summary>
        private static readonly ConditionalWeakTable<IModelIndex, HashSet<string>> Identifiers = new ConditionalWeakTable<IModelIndex, HashSet<string>>();

        /// <summary>
        /// The type of a typed element, as the end of its reference. A type in a file that is not loaded
        /// counts when the file of the element gives its class; Capella has no element for it otherwise.
        /// </summary>
        /// <param name="element">the typed element</param>
        /// <returns>the end of the reference</returns>
        public static ReferenceEnd QueryTypeEnd(IAbstractTypedElement element)
        {
            return OnlyWithClass(element.QueryTypeEnd());
        }

        /// <summary>
        /// The types that a type specializes directly, as the ends of the references of its
        /// generalizations. A type in a file that is not loaded is among them.
        /// </summary>
        /// <param name="element">the type</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the ends that lead to a type, loaded or not</returns>
        public static List<ReferenceEnd> QuerySuperEnds(IGeneralizableElement element, IModelIndex index)
        {
            return element.QuerySuperGeneralizations(index)
                .Select(generalization => OnlyWithClass(generalization.QueryEnd(nameof(IGeneralization.Super), generalization.Super)))
                .Where(end => !end.IsAbsent)
                .ToList();
        }

        /// <summary>
        /// The ends of a list of references, in the order of the file: the elements of the list, and for
        /// each reference into a file that is not loaded an end without an element, for which Capella keeps
        /// an empty element in the list.
        /// </summary>
        /// <typeparam name="T">the type of the elements of the list</typeparam>
        /// <param name="owner">the element that has the references</param>
        /// <param name="propertyName">the name of the reference property</param>
        /// <param name="values">the elements of the list</param>
        /// <param name="declaredClass">the class of an element that is not loaded when the file gives none, or <c>null</c> when Capella has no element for such a reference</param>
        /// <returns>the ends</returns>
        public static List<ReferenceEnd> QueryEndsWithClass<T>(IAurigaElement owner, string propertyName, IEnumerable<T> values, string? declaredClass)
            where T : class, IAurigaElement
        {
            return owner.QueryEnds(propertyName, values)
                .Select(end => end.IsUnloaded && end.TypeName == null && declaredClass != null ? new ReferenceEnd(end.Identifier!, declaredClass) : end)
                .Where(end => !end.IsUnloaded || end.TypeName != null)
                .ToList();
        }

        /// <summary>
        /// The types that specialize a type, directly or not, each once.
        /// </summary>
        /// <param name="element">the type, or <c>null</c></param>
        /// <param name="index">the index of the model</param>
        /// <returns>the sub types</returns>
        public static List<IGeneralizableElement> QueryAllSubs(IGeneralizableElement? element, IModelIndex index)
        {
            var result = new List<IGeneralizableElement>();

            if (element != null)
            {
                Collect(element, current => current.QuerySub(index), result);
            }

            return result;
        }

        /// <summary>
        /// The association a property is an end of: the association that owns it, or else the first one that
        /// has it as a navigable end.
        /// </summary>
        /// <param name="property">the property</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the association, or <c>null</c> for a property that is not the end of one</returns>
        public static IAssociation? QueryRegardingAssociation(IProperty property, IModelIndex index)
        {
            return property.Container as IAssociation ?? property.QueryAssociation(index);
        }

        /// <summary>
        /// The classes, collections and other classifiers that are the types of the ends of an association,
        /// each once.
        /// </summary>
        /// <param name="association">the association</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the classifiers</returns>
        public static List<IClassifier> QueryLinkedClassifiers(IAssociation association, IModelIndex index)
        {
            return association.QueryMembers().Select(member => member.QueryType(index)).OfType<IClassifier>().Distinct().ToList();
        }

        /// <summary>
        /// Tells whether an element is a part or the link that deploys a part.
        /// </summary>
        /// <param name="element">the element, or <c>null</c></param>
        /// <returns>whether the element is a part or such a link</returns>
        public static bool IsPartOrDeploymentLink(IAurigaElement? element)
        {
            return element is IPart || element is IPartDeploymentLink;
        }

        /// <summary>
        /// Tells whether the end of a reference is a part or the link that deploys a part, loaded or not.
        /// </summary>
        /// <param name="end">the end of the reference</param>
        /// <returns>whether the end is a part or such a link</returns>
        public static bool IsPartOrDeploymentLink(ReferenceEnd end)
        {
            return end.Is<IPart>() || end.Is<IPartDeploymentLink>();
        }

        /// <summary>
        /// The text of a bound of a multiplicity. A bound that refers to a property of a file that is not
        /// loaded has no text: Capella reads the name of that property, which it does not have.
        /// </summary>
        /// <param name="bound">the bound, or <c>null</c></param>
        /// <param name="index">the index of the model</param>
        /// <returns>the text, or <c>null</c> when there is none</returns>
        public static string? DescribeBound(INumericValue? bound, IModelIndex index)
        {
            if (bound is INumericReference reference && reference.QueryEnd(nameof(INumericReference.ReferencedProperty), reference.ReferencedProperty).IsUnloaded)
            {
                return null;
            }

            return DataAHelpers.DescribeCardinality(bound, index);
        }

        /// <summary>
        /// Reads a bound of a multiplicity as a whole number. The bound has no type or an integer type, and
        /// its text is an integer of 32 bits: digits with an optional sign.
        /// </summary>
        /// <param name="bound">the bound, or <c>null</c></param>
        /// <param name="index">the index of the model</param>
        /// <returns>the number, or <c>null</c> when the bound is not there or is not a whole number</returns>
        public static int? ReadWholeNumber(INumericValue? bound, IModelIndex index)
        {
            if (bound == null)
            {
                return null;
            }

            if (bound.QueryNumericType(index) is INumericType type && type.Kind == NumericTypeKind.FLOAT)
            {
                return null;
            }

            var text = DescribeBound(bound, index);

            return int.TryParse(text, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var number) ? number : (int?)null;
        }

        /// <summary>
        /// Tells whether the model has an element with an identifier.
        /// </summary>
        /// <param name="index">the index of the model</param>
        /// <param name="identifier">the identifier</param>
        /// <returns>whether an element has that identifier</returns>
        public static bool HasElementWithId(IModelIndex index, string identifier)
        {
            return Identifiers.GetValue(index, ReadIdentifiers).Contains(identifier);
        }

        /// <summary>
        /// Follows a reference to a value to the literal value at the end of the chain. A value that is no
        /// reference is its own end.
        /// </summary>
        /// <param name="value">the value, or <c>null</c></param>
        /// <param name="literal">the literal boolean, numeric or string value at the end of the chain of a
        /// reference, the value itself when it is no reference, or <c>null</c> when the chain does not end
        /// at a loaded literal</param>
        /// <param name="unloadedClass">the name of the class of the literal at the end of the chain of a
        /// reference, when that literal is in a file that is not loaded; <c>null</c> otherwise</param>
        /// <returns><c>false</c> when the chain of references never ends</returns>
        public static bool TryResolveLiteral(IDataValue? value, out IDataValue? literal, out string? unloadedClass)
        {
            literal = value;
            unloadedClass = null;
            IDataValue? last;

            switch (value)
            {
                case IBooleanReference reference:
                    last = Follow(reference, current => (current as IBooleanReference)?.ReferencedValue, out var endless);
                    literal = last as ILiteralBooleanValue;
                    unloadedClass = QueryUnloadedLiteral<ILiteralBooleanValue>(last, nameof(IBooleanReference.ReferencedValue));
                    return !endless;
                case INumericReference reference:
                    last = Follow(reference, current => (current as INumericReference)?.ReferencedValue, out endless);
                    literal = last as ILiteralNumericValue;
                    unloadedClass = QueryUnloadedLiteral<ILiteralNumericValue>(last, nameof(INumericReference.ReferencedValue));
                    return !endless;
                case IStringReference reference:
                    last = Follow(reference, current => (current as IStringReference)?.ReferencedValue, out endless);
                    literal = last as ILiteralStringValue;
                    unloadedClass = QueryUnloadedLiteral<ILiteralStringValue>(last, nameof(IStringReference.ReferencedValue));
                    return !endless;
                default:
                    return true;
            }
        }

        /// <summary>
        /// The class of the literal that the last reference of a chain refers to, when that literal is in a
        /// file that is not loaded.
        /// </summary>
        /// <typeparam name="T">the type of a literal of the kind of the chain</typeparam>
        /// <param name="last">the last value of the chain, or <c>null</c></param>
        /// <param name="propertyName">the name of the property with which a reference refers to a value</param>
        /// <returns>the name of the class, or <c>null</c> when the chain does not end at such a literal</returns>
        private static string? QueryUnloadedLiteral<T>(IDataValue? last, string propertyName)
        {
            var end = last == null ? default : last.QueryEnd(propertyName, null);

            return end.IsUnloadedOf<T>() ? end.TypeName : null;
        }

        /// <summary>
        /// Leaves out the end of a reference into a file that is not loaded of which the file does not give
        /// the class. The reference is to a class that cannot have elements of its own, so Capella has no
        /// element for it.
        /// </summary>
        /// <param name="end">the end of the reference</param>
        /// <returns>the end, or an end that leads nowhere</returns>
        public static ReferenceEnd OnlyWithClass(ReferenceEnd end)
        {
            return end.IsUnloaded && end.TypeName == null ? default : end;
        }

        /// <summary>
        /// Follows a chain of references to values to its last value.
        /// </summary>
        /// <param name="start">the first value of the chain, or <c>null</c></param>
        /// <param name="next">gives the value a reference refers to, or <c>null</c> at the end of the chain</param>
        /// <param name="endless">whether the chain comes back to a value it passed</param>
        /// <returns>the last value, or <c>null</c></returns>
        private static IDataValue? Follow(IDataValue? start, Func<IDataValue, IDataValue?> next, out bool endless)
        {
            var passed = new HashSet<IDataValue>();
            var current = start;
            endless = false;

            while (current != null && next(current) is IDataValue following)
            {
                if (!passed.Add(current))
                {
                    endless = true;

                    return null;
                }

                current = following;
            }

            return current;
        }

        /// <summary>
        /// Adds the types that are reached from a type, and the ones reached from those, depth first.
        /// </summary>
        /// <param name="element">the type to start from</param>
        /// <param name="next">gives the types that are reached directly from a type</param>
        /// <param name="result">the list to add the types to, each once</param>
        private static void Collect(IGeneralizableElement element, Func<IGeneralizableElement, IEnumerable<IGeneralizableElement>> next, List<IGeneralizableElement> result)
        {
            foreach (var reached in next(element).ToList())
            {
                if (!result.Contains(reached))
                {
                    result.Add(reached);
                    Collect(reached, next, result);
                }
            }
        }

        /// <summary>
        /// Reads the identifiers of the elements of a model.
        /// </summary>
        /// <param name="index">the index of the model</param>
        /// <returns>the identifiers</returns>
        private static HashSet<string> ReadIdentifiers(IModelIndex index)
        {
            return new HashSet<string>(index.Elements.Select(element => element.Id).Where(id => id != null).Select(id => id!), StringComparer.Ordinal);
        }
    }
}
