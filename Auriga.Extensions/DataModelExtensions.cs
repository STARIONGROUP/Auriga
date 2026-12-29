// ------------------------------------------------------------------------------------------------
// <copyright file="DataModelExtensions.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Extensions
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System;

    using Auriga.Core;
    using Auriga.Model.Capellacore;
    using Auriga.Model.Cs;
    using Auriga.Model.Information.Datavalue;
    using Auriga.Model.Information;
    using Auriga.Model.Interaction;
    using Auriga.Model.Modellingcore;

    /// <summary>
    /// Query extensions for the classes, properties and associations of a data model.
    /// </summary>
    public static class DataModelExtensions
    {
        /// <summary>
        /// The aggregation kind of a property. A kind that is not stored is the first one of the metamodel,
        /// which stands for none.
        /// </summary>
        /// <param name="property">the property</param>
        /// <returns>the aggregation kind</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="property"/> is <c>null</c></exception>
        public static AggregationKind AggregationKindOrDefault(this IProperty property)
        {
            Guard.NotNull(property, nameof(property));

            return property.AggregationKind ?? AggregationKind.UNSET;
        }

        /// <summary>
        /// The ends of an association: the navigable ones and the ones the association owns, each once.
        /// </summary>
        /// <param name="association">the association</param>
        /// <returns>the ends</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="association"/> is <c>null</c></exception>
        public static List<IProperty> QueryMembers(this IAssociation association)
        {
            Guard.NotNull(association, nameof(association));

            return association.NavigableMembers.Concat(association.OwnedMembers).Where(member => member != null).Distinct().ToList();
        }

        /// <summary>
        /// The elements a class depends on: the types of its properties and of the parameters of its
        /// operations, the values their multiplicities refer to, the exceptions its services throw, and the
        /// classes it specializes.
        /// </summary>
        /// <param name="element">the class</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the elements, possibly more than once</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="element"/> or <paramref name="index"/> is <c>null</c></exception>
        public static List<IAurigaElement> QueryClassDependencies(this IClass element, IModelIndex index)
        {
            Guard.NotNull(element, nameof(element));
            Guard.NotNull(index, nameof(index));

            var used = new List<IAurigaElement?>();

            foreach (var property in element.QueryContainedProperties(index))
            {
                used.Add(property.QueryType(index));
                AddReferencedCardinalities(property, used);
            }

            foreach (var operation in element.QueryContainedOperations(index))
            {
                if (operation is IService service)
                {
                    used.AddRange(service.ThrownExceptions);
                }

                foreach (var parameter in operation.OwnedParameters.Where(parameter => parameter != null))
                {
                    used.Add(parameter.QueryType(index));
                    AddReferencedCardinalities(parameter, used);
                }
            }

            used.AddRange(element.QuerySuperGeneralizations(index).Select(generalization => generalization.Super));

            return used.Where(dependency => dependency != null).Select(dependency => dependency!).ToList();
        }

        /// <summary>
        /// All elements that an element specializes, directly or through other elements. The element itself
        /// is not in the result unless it specializes itself through a cycle, and a cycle is followed once.
        /// </summary>
        /// <param name="element">the element</param>
        /// <param name="index">the index of the model</param>
        /// <returns>
        /// the more general elements, each once: the direct ones in their own order, then those of the last
        /// direct one before those of the ones before it
        /// </returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="element"/> or <paramref name="index"/> is <c>null</c></exception>
        public static List<IGeneralizableElement> QueryAllSupers(this IGeneralizableElement element, IModelIndex index)
        {
            Guard.NotNull(element, nameof(element));
            Guard.NotNull(index, nameof(index));

            var found = new List<IGeneralizableElement>();
            var pending = new Stack<IGeneralizableElement>();
            pending.Push(element);

            while (pending.Count > 0)
            {
                foreach (var super in pending.Pop().QuerySuper(index))
                {
                    if (super != null && !found.Contains(super))
                    {
                        found.Add(super);
                        pending.Push(super);
                    }
                }
            }

            return found;
        }

        /// <summary>
        /// Adds the values that the bounds of a multiplicity refer to.
        /// </summary>
        /// <param name="element">the element with a multiplicity</param>
        /// <param name="used">the list to add the values to</param>
        private static void AddReferencedCardinalities(IMultiplicityElement element, List<IAurigaElement?> used)
        {
            used.Add((element.OwnedMaxCard as INumericReference)?.ReferencedValue);
            used.Add((element.OwnedMinCard as INumericReference)?.ReferencedValue);
        }
    }
}
