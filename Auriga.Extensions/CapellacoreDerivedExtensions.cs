// ------------------------------------------------------------------------------------------------
// <copyright file="CapellacoreDerivedExtensions.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Extensions
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    using Auriga.Model.Capellacommon;
    using Auriga.Model.Capellacore;
    using Auriga.Model.Information;

    /// <summary>
    /// Calculates the derived features of the package <c>capellacore</c>. The generated properties for them
    /// are always empty, because Auriga holds a model as it is stored; these queries give what Capella shows
    /// for them.
    /// </summary>
    /// <remarks>
    /// There is one query for each derived feature, named <c>Query</c> and the name of the feature, on the
    /// interface that declares the feature. A feature with many values gives a sequence that is never
    /// <c>null</c>; a feature with one value gives <c>null</c> when there is none.
    /// </remarks>
    public static class CapellacoreDerivedExtensions
    {
        /// <summary>
        /// The elements a property value is applied to (<c>AbstractPropertyValue.valuedElements</c>): those
        /// that name it among their applied property values.
        /// </summary>
        /// <param name="value">the property value</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the elements</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="value"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<ICapellaElement> QueryValuedElements(this IAbstractPropertyValue value, IModelIndex index)
        {
            Guard.NotNull(value, nameof(value));
            Guard.NotNull(index, nameof(index));

            return index.QueryReferencers<ICapellaElement>(value, nameof(ICapellaElement.AppliedPropertyValues));
        }

        /// <summary>
        /// The elements a group of property values is applied to (<c>PropertyValueGroup.valuedElements</c>):
        /// those that name it among their applied groups.
        /// </summary>
        /// <param name="group">the group of property values</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the elements</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="group"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<ICapellaElement> QueryValuedElements(this IPropertyValueGroup group, IModelIndex index)
        {
            Guard.NotNull(group, nameof(group));
            Guard.NotNull(index, nameof(index));

            return index.QueryReferencers<ICapellaElement>(group, nameof(ICapellaElement.AppliedPropertyValueGroups));
        }

        /// <summary>
        /// The properties of a classifier (<c>Classifier.containedProperties</c>): its own features that are
        /// a plain property.
        /// </summary>
        /// <remarks>
        /// A feature of a more specific kind of property, such as a part or a property of a union, is not
        /// among them.
        /// </remarks>
        /// <param name="classifier">the classifier</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the properties, in the order of the features</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="classifier"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IProperty> QueryContainedProperties(this IClassifier classifier, IModelIndex index)
        {
            Guard.NotNull(classifier, nameof(classifier));
            Guard.NotNull(index, nameof(index));

            return classifier.OwnedFeatures.Where(feature => feature.GetType() == typeof(Property)).Cast<IProperty>();
        }

        /// <summary>
        /// The operations of a class (<c>GeneralClass.containedOperations</c>): its own features that are an
        /// operation.
        /// </summary>
        /// <param name="generalClass">the class</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the operations, in the order of the features</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="generalClass"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IOperation> QueryContainedOperations(this IGeneralClass generalClass, IModelIndex index)
        {
            Guard.NotNull(generalClass, nameof(generalClass));
            Guard.NotNull(index, nameof(index));

            return generalClass.OwnedFeatures.OfType<IOperation>();
        }

        /// <summary>
        /// The generalizations towards the more specific elements
        /// (<c>GeneralizableElement.subGeneralizations</c>): those that have the element as their general end.
        /// </summary>
        /// <param name="element">the element</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the generalizations</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="element"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IGeneralization> QuerySubGeneralizations(this IGeneralizableElement element, IModelIndex index)
        {
            Guard.NotNull(element, nameof(element));
            Guard.NotNull(index, nameof(index));

            return index.QueryReferencers<IGeneralization>(element, nameof(IGeneralization.Super));
        }

        /// <summary>
        /// The generalizations towards the more general elements
        /// (<c>GeneralizableElement.superGeneralizations</c>): those that have the element as their specific
        /// end.
        /// </summary>
        /// <param name="element">the element</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the generalizations</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="element"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IGeneralization> QuerySuperGeneralizations(this IGeneralizableElement element, IModelIndex index)
        {
            Guard.NotNull(element, nameof(element));
            Guard.NotNull(index, nameof(index));

            return index.QueryReferencers<IGeneralization>(element, nameof(IGeneralization.Sub));
        }

        /// <summary>
        /// The elements that specialize an element directly (<c>GeneralizableElement.sub</c>).
        /// </summary>
        /// <param name="element">the element</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the more specific elements, one for each generalization that names one</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="element"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IGeneralizableElement> QuerySub(this IGeneralizableElement element, IModelIndex index)
        {
            Guard.NotNull(element, nameof(element));
            Guard.NotNull(index, nameof(index));

            return element.QuerySubGeneralizations(index).Select(generalization => generalization.Sub).Where(sub => sub != null);
        }

        /// <summary>
        /// The elements that an element specializes directly (<c>GeneralizableElement.super</c>).
        /// </summary>
        /// <param name="element">the element</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the more general elements, one for each generalization that names one</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="element"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IGeneralizableElement> QuerySuper(this IGeneralizableElement element, IModelIndex index)
        {
            Guard.NotNull(element, nameof(element));
            Guard.NotNull(index, nameof(index));

            return element.QuerySuperGeneralizations(index).Select(generalization => generalization.Super).Where(super => super != null);
        }

        /// <summary>
        /// The involvements that involve an element (<c>InvolvedElement.involvingInvolvements</c>).
        /// </summary>
        /// <param name="element">the involved element</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the involvements</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="element"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IInvolvement> QueryInvolvingInvolvements(this IInvolvedElement element, IModelIndex index)
        {
            Guard.NotNull(element, nameof(element));
            Guard.NotNull(index, nameof(index));

            return index.QueryReferencers<IInvolvement>(element, nameof(IInvolvement.Involved));
        }

        /// <summary>
        /// The element that involves another through an involvement (<c>Involvement.involver</c>): the
        /// container of the involvement.
        /// </summary>
        /// <param name="involvement">the involvement</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the container, or <c>null</c> when it cannot involve an element</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="involvement"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IInvolverElement? QueryInvolver(this IInvolvement involvement, IModelIndex index)
        {
            Guard.NotNull(involvement, nameof(involvement));
            Guard.NotNull(index, nameof(index));

            return involvement.Container as IInvolverElement;
        }

        /// <summary>
        /// The involvements of an element (<c>InvolverElement.involvedInvolvements</c>): those it contains
        /// directly.
        /// </summary>
        /// <param name="element">the involving element</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the involvements, in the order of the contents</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="element"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IInvolvement> QueryInvolvedInvolvements(this IInvolverElement element, IModelIndex index)
        {
            Guard.NotNull(element, nameof(element));
            Guard.NotNull(index, nameof(index));

            return element.QueryContainedElements().OfType<IInvolvement>();
        }

        /// <summary>
        /// The generic traces of a namespace (<c>Namespace.containedGenericTraces</c>): its own traces that
        /// are a generic trace.
        /// </summary>
        /// <param name="element">the namespace</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the generic traces, in the order of the traces</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="element"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IGenericTrace> QueryContainedGenericTraces(this INamespace element, IModelIndex index)
        {
            Guard.NotNull(element, nameof(element));
            Guard.NotNull(index, nameof(index));

            return element.OwnedTraces.OfType<IGenericTrace>();
        }

        /// <summary>
        /// The elements that have a type (<c>Type.typedElements</c>): those typed by it that are a typed
        /// element of Capella.
        /// </summary>
        /// <param name="type">the type</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the typed elements</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="type"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<ITypedElement> QueryTypedElements(this IType type, IModelIndex index)
        {
            Guard.NotNull(type, nameof(type));
            Guard.NotNull(index, nameof(index));

            return type.QueryAbstractTypedElements(index).OfType<ITypedElement>();
        }

        /// <summary>
        /// The type of an element (<c>TypedElement.type</c>): its abstract type, when that is a type of
        /// Capella.
        /// </summary>
        /// <param name="element">the typed element</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the type, or <c>null</c> when there is none</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="element"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IType? QueryType(this ITypedElement element, IModelIndex index)
        {
            Guard.NotNull(element, nameof(element));
            Guard.NotNull(index, nameof(index));

            return element.AbstractType as IType;
        }
    }
}
