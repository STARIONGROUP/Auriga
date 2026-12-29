// ------------------------------------------------------------------------------------------------
// <copyright file="DataAHelpers.cs" company="Starion Group S.A.">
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

    using Auriga.Core;
    using Auriga.Extensions;
    using Auriga.Model.Capellacore;
    using Auriga.Model.Cs;
    using Auriga.Model.Information;
    using Auriga.Model.Information.Datavalue;
    using Auriga.Model.Modellingcore;
    using Auriga.Validation.Rules.Common;

    /// <summary>
    /// Questions about the data of a model (classes, associations, packages and their dependencies) that the
    /// checks of the category <c>design/well-formedness/data</c> ask.
    /// </summary>
    internal static class DataAHelpers
    {
        /// <summary>
        /// The elements at the ends of references, leaving out the ends that are in a file that is not
        /// loaded or that lead nowhere.
        /// </summary>
        /// <param name="ends">the ends of the references</param>
        /// <returns>the elements</returns>
        public static IAurigaElement[] QueryLoaded(params ReferenceEnd[] ends)
        {
            return ends.Where(end => end.Element != null).Select(end => end.Element!).ToArray();
        }

        /// <summary>
        /// Counts the ends of an association that are in a file that is not loaded, navigable or owned.
        /// </summary>
        /// <param name="association">the association</param>
        /// <returns>the number of such ends</returns>
        public static int CountUnloadedMembers(IAssociation association)
        {
            return association.QueryUnloadedEnds(nameof(IAssociation.NavigableMembers)).Count
                + association.QueryUnloadedEnds(nameof(IAssociation.OwnedMembers)).Count;
        }

        /// <summary>
        /// Tells whether a type is a class or a collection that is marked as primitive.
        /// </summary>
        /// <param name="type">the type, or <c>null</c></param>
        /// <returns>whether the type is a primitive class or collection</returns>
        public static bool IsPrimitive(IAurigaElement? type)
        {
            return type switch
            {
                IClass classType => classType.IsPrimitive == true,
                ICollection collection => collection.IsPrimitive == true,
                _ => false,
            };
        }

        /// <summary>
        /// The text of one bound of a multiplicity, as it is shown next to the end of an association.
        /// </summary>
        /// <param name="bound">the bound, or <c>null</c></param>
        /// <param name="index">the index of the model</param>
        /// <returns>the text, empty for a bound that is not there, or <c>null</c> for a bound without any text</returns>
        public static string? DescribeCardinality(INumericValue? bound, IModelIndex index)
        {
            switch (bound)
            {
                case ILiteralNumericValue literal:
                    return literal.Value ?? string.Empty;
                case IAbstractExpressionValue expression:
                    return expression.QueryExpression(index) ?? expression.Name;
                case INumericReference reference when reference.ReferencedProperty != null:
                    return reference.ReferencedProperty.Container is IClass owner
                        ? owner.Name + "::" + reference.ReferencedProperty.Name
                        : reference.ReferencedProperty.Name;
                case INumericReference reference:
                    return DescribeReferencedCardinality(reference, index);
                default:
                    return string.Empty;
            }
        }

        /// <summary>
        /// The package of data or of interfaces an element is in.
        /// </summary>
        /// <param name="element">the element, or <c>null</c></param>
        /// <returns>the nearest such package that contains the element, or <c>null</c></returns>
        public static IAbstractDependenciesPkg? QueryDependenciesPkg(IAurigaElement? element)
        {
            return element?.QuerySelfAndAncestors().Skip(1).OfType<IAbstractDependenciesPkg>().FirstOrDefault();
        }

        /// <summary>
        /// The packages a package of data or of interfaces depends on, because what it or one of its sub
        /// packages contains uses something of those packages. A package does not depend on itself, on a
        /// package it contains or on a package it is in.
        /// </summary>
        /// <param name="package">the package</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the packages</returns>
        public static HashSet<IAbstractDependenciesPkg> QueryPackageDependencies(IAbstractDependenciesPkg package, IModelIndex index)
        {
            var result = new HashSet<IAbstractDependenciesPkg>();

            foreach (var data in new[] { true, false })
            {
                if (!IsOfKind(package, data))
                {
                    continue;
                }

                var found = new HashSet<IAbstractDependenciesPkg>();
                CollectDependencies(package, package, 0, data, index, found);

                var nested = IsOfKind(package.Container, data);

                foreach (var dependency in found)
                {
                    result.Add(dependency);

                    // a package at the top also depends on the packages its dependencies are in
                    for (var outer = dependency.Container as IAbstractDependenciesPkg; !nested && IsOfKind(outer, data); outer = outer!.Container as IAbstractDependenciesPkg)
                    {
                        result.Add(outer!);
                    }
                }
            }

            return result;
        }

        /// <summary>
        /// The text of a bound of a multiplicity that refers to another value and not to a property that is
        /// loaded. A property or a value in a file that is not loaded has no name and no text; Capella reads
        /// the name of such a property, of such a reference and of such an expression, which is not there.
        /// </summary>
        /// <param name="reference">the bound</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the text, empty when there is none, or <c>null</c> for a value without any text</returns>
        private static string? DescribeReferencedCardinality(INumericReference reference, IModelIndex index)
        {
            if (reference.QueryEnd(nameof(INumericReference.ReferencedProperty), null).IsUnloaded)
            {
                return null;
            }

            var referenced = reference.QueryEnd(nameof(INumericReference.ReferencedValue), reference.ReferencedValue);

            if (referenced.IsUnloaded)
            {
                return referenced.Is<INumericReference>() || referenced.Is<IAbstractExpressionValue>() ? null : string.Empty;
            }

            return reference.ReferencedValue switch
            {
                INumericReference other => other.Name,
                ILiteralNumericValue literal => literal.Value ?? string.Empty,
                IAbstractExpressionValue expression => expression.QueryExpression(index) ?? expression.Name,
                _ => string.Empty,
            };
        }

        /// <summary>
        /// Tells whether an element is a package of the kind asked for.
        /// </summary>
        /// <param name="element">the element, or <c>null</c></param>
        /// <param name="data"><c>true</c> for a package of data, <c>false</c> for a package of interfaces</param>
        /// <returns>whether the element is such a package</returns>
        private static bool IsOfKind(IAurigaElement? element, bool data)
        {
            return data ? element is IDataPkg : element is IInterfacePkg;
        }

        /// <summary>
        /// Collects the dependencies of a package that come from one package in it, and from the sub
        /// packages of that one. A dependency of a sub package counts for the package as a whole: it is
        /// raised by as many levels as the sub package is deep, as long as it stays outside the branch of
        /// the sub package.
        /// </summary>
        /// <param name="top">the package the dependencies are collected for</param>
        /// <param name="current">the package whose content is looked at: the top package or one inside it</param>
        /// <param name="depth">how many levels the current package is below the top package</param>
        /// <param name="data"><c>true</c> for packages of data, <c>false</c> for packages of interfaces</param>
        /// <param name="index">the index of the model</param>
        /// <param name="found">the set to add the dependencies to</param>
        private static void CollectDependencies(IAbstractDependenciesPkg top, IAbstractDependenciesPkg current, int depth, bool data, IModelIndex index, HashSet<IAbstractDependenciesPkg> found)
        {
            var used = QueryUsedElements(current, data, index).Select(QueryDependenciesPkg).Where(package => package != null).Distinct().ToList();

            foreach (var package in used)
            {
                var dependency = package!;
                IAurigaElement? level = current;

                for (var remaining = depth; remaining > 0 && IsOfKind(dependency.Container, data) && !dependency.Container.AreOnOneBranch(level); remaining--)
                {
                    dependency = (IAbstractDependenciesPkg)dependency.Container!;
                    level = level?.Container;
                }

                if (!top.AreOnOneBranch(dependency))
                {
                    found.Add(dependency);
                }
            }

            var subPackages = data
                ? ((IDataPkg)current).OwnedDataPkgs.Cast<IAbstractDependenciesPkg>()
                : ((IInterfacePkg)current).OwnedInterfacePkgs.Cast<IAbstractDependenciesPkg>();

            foreach (var subPackage in subPackages.Where(subPackage => subPackage != null))
            {
                CollectDependencies(top, subPackage, depth + 1, data, index, found);
            }
        }

        /// <summary>
        /// The elements that the content of a package uses, not counting its sub packages.
        /// </summary>
        /// <param name="package">the package</param>
        /// <param name="data"><c>true</c> to look at it as a package of data, <c>false</c> as a package of interfaces</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the elements, with <c>null</c> for a reference that is not set</returns>
        private static List<IAurigaElement?> QueryUsedElements(IAbstractDependenciesPkg package, bool data, IModelIndex index)
        {
            var used = new List<IAurigaElement?>();

            if (data)
            {
                AddUsedByData((IDataPkg)package, index, used);
            }
            else
            {
                var interfaces = (IInterfacePkg)package;

                foreach (var item in interfaces.OwnedInterfaces.Where(item => item != null))
                {
                    used.AddRange(item.QueryExchangeItems(index).SelectMany(exchangeItem => QueryElementTypes(exchangeItem, index)));
                    used.AddRange(item.QuerySuperGeneralizations(index).Select(generalization => generalization.Super));
                }

                used.AddRange(interfaces.OwnedExchangeItems.SelectMany(exchangeItem => QueryElementTypes(exchangeItem, index)));
            }

            return used;
        }

        /// <summary>
        /// Adds the elements that the content of a package of data uses, not counting its sub packages.
        /// </summary>
        /// <param name="package">the package</param>
        /// <param name="index">the index of the model</param>
        /// <param name="used">the list to add the elements to</param>
        private static void AddUsedByData(IDataPkg package, IModelIndex index, List<IAurigaElement?> used)
        {
            used.AddRange(package.OwnedClasses.Where(item => item != null).SelectMany(item => item.QueryClassDependencies(index)));

            foreach (var signal in package.OwnedSignals.Where(item => item != null))
            {
                used.AddRange(signal.QueryProperties(index).Select(property => property.QueryType(index)));
                used.AddRange(signal.QuerySuperGeneralizations(index).Select(generalization => generalization.Super));
            }

            foreach (var dataType in package.OwnedDataTypes.Where(item => item != null))
            {
                used.AddRange(dataType.QuerySuperGeneralizations(index).Select(generalization => generalization.Super));
            }

            used.AddRange(package.OwnedDataValues.Where(item => item != null).Select(value => value.QueryType(index)));
            used.AddRange(package.OwnedExchangeItems.SelectMany(exchangeItem => QueryElementTypes(exchangeItem, index)));

            foreach (var collection in package.OwnedCollections.Where(item => item != null))
            {
                used.Add(collection.Type);
                used.AddRange(collection.Index);
                used.AddRange(collection.QuerySuperGeneralizations(index).Select(generalization => generalization.Super));
            }
        }

        /// <summary>
        /// The types of the elements of an exchange item.
        /// </summary>
        /// <param name="exchangeItem">the exchange item, or <c>null</c></param>
        /// <param name="index">the index of the model</param>
        /// <returns>the types, with <c>null</c> for an element without a type</returns>
        private static IEnumerable<IAurigaElement?> QueryElementTypes(IExchangeItem? exchangeItem, IModelIndex index)
        {
            return exchangeItem == null
                ? Enumerable.Empty<IAurigaElement?>()
                : exchangeItem.OwnedElements.Where(element => element != null).Select(element => (IAurigaElement?)element.QueryType(index));
        }
    }
}
