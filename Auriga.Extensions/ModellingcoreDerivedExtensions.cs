// ------------------------------------------------------------------------------------------------
// <copyright file="ModellingcoreDerivedExtensions.cs" company="Starion Group S.A.">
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

    using Auriga.Model.Modellingcore;

    /// <summary>
    /// Calculates the derived features of the package <c>modellingcore</c>. The generated properties for
    /// them are always empty, because Auriga holds a model as it is stored; these queries give what Capella
    /// shows for them.
    /// </summary>
    /// <remarks>
    /// There is one query for each derived feature, named <c>Query</c> and the name of the feature, on the
    /// interface that declares the feature. A feature with many values gives a sequence that is never
    /// <c>null</c>; a feature with one value gives <c>null</c> when there is none.
    /// </remarks>
    public static class ModellingcoreDerivedExtensions
    {
        /// <summary>
        /// The constraints that apply to an element (<c>ModelElement.constraints</c>): those that name it
        /// among their constrained elements.
        /// </summary>
        /// <param name="element">the element</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the constraints</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="element"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IAbstractConstraint> QueryConstraints(this IModelElement element, IModelIndex index)
        {
            Guard.NotNull(element, nameof(element));
            Guard.NotNull(index, nameof(index));

            return index.QueryReferencers<IAbstractConstraint>(element, nameof(IAbstractConstraint.ConstrainedElements));
        }

        /// <summary>
        /// The element a constraint belongs to (<c>AbstractConstraint.context</c>): its container.
        /// </summary>
        /// <param name="constraint">the constraint</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the container, or <c>null</c> when it is not a model element</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="constraint"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IModelElement? QueryContext(this IAbstractConstraint constraint, IModelIndex index)
        {
            Guard.NotNull(constraint, nameof(constraint));
            Guard.NotNull(index, nameof(index));

            return constraint.Container as IModelElement;
        }

        /// <summary>
        /// The traces that arrive at an element (<c>TraceableElement.incomingTraces</c>): those that have it
        /// as their target.
        /// </summary>
        /// <param name="element">the element</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the traces</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="element"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IAbstractTrace> QueryIncomingTraces(this ITraceableElement element, IModelIndex index)
        {
            Guard.NotNull(element, nameof(element));
            Guard.NotNull(index, nameof(index));

            return index.QueryReferencers<IAbstractTrace>(element, nameof(IAbstractTrace.TargetElement));
        }

        /// <summary>
        /// The traces that leave an element (<c>TraceableElement.outgoingTraces</c>): those that have it as
        /// their source.
        /// </summary>
        /// <param name="element">the element</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the traces</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="element"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IAbstractTrace> QueryOutgoingTraces(this ITraceableElement element, IModelIndex index)
        {
            Guard.NotNull(element, nameof(element));
            Guard.NotNull(index, nameof(index));

            return index.QueryReferencers<IAbstractTrace>(element, nameof(IAbstractTrace.SourceElement));
        }

        /// <summary>
        /// The flows that arrive at an element (<c>InformationsExchanger.incomingInformationFlows</c>).
        /// </summary>
        /// <param name="element">the element</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the flows</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="element"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IAbstractInformationFlow> QueryIncomingInformationFlows(this IInformationsExchanger element, IModelIndex index)
        {
            Guard.NotNull(element, nameof(element));
            Guard.NotNull(index, nameof(index));

            return index.QueryReferencers<IAbstractInformationFlow>(element, nameof(IAbstractInformationFlow.Target));
        }

        /// <summary>
        /// The flows that leave an element (<c>InformationsExchanger.outgoingInformationFlows</c>).
        /// </summary>
        /// <param name="element">the element</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the flows</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="element"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IAbstractInformationFlow> QueryOutgoingInformationFlows(this IInformationsExchanger element, IModelIndex index)
        {
            Guard.NotNull(element, nameof(element));
            Guard.NotNull(index, nameof(index));

            return index.QueryReferencers<IAbstractInformationFlow>(element, nameof(IAbstractInformationFlow.Source));
        }

        /// <summary>
        /// The flows of an element (<c>InformationsExchanger.informationFlows</c>): first those that leave
        /// it, then those that arrive. A flow from an element to itself is there twice.
        /// </summary>
        /// <param name="element">the element</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the flows</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="element"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IAbstractInformationFlow> QueryInformationFlows(this IInformationsExchanger element, IModelIndex index)
        {
            Guard.NotNull(element, nameof(element));
            Guard.NotNull(index, nameof(index));

            return element.QueryOutgoingInformationFlows(index).Concat(element.QueryIncomingInformationFlows(index));
        }

        /// <summary>
        /// The elements that have a type (<c>AbstractType.abstractTypedElements</c>).
        /// </summary>
        /// <param name="type">the type</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the typed elements</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="type"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IAbstractTypedElement> QueryAbstractTypedElements(this IAbstractType type, IModelIndex index)
        {
            Guard.NotNull(type, nameof(type));
            Guard.NotNull(index, nameof(index));

            return index.QueryReferencers<IAbstractTypedElement>(type, nameof(IAbstractTypedElement.AbstractType));
        }

        /// <summary>
        /// The elements of a type at the start of the traces of a type that arrive at an element.
        /// </summary>
        /// <typeparam name="TTrace">the type of the traces</typeparam>
        /// <typeparam name="TSource">the type of the elements the traces start at</typeparam>
        /// <param name="element">the element the traces arrive at</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the sources, once for each trace</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="element"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<TSource> QuerySourcesOfIncomingTraces<TTrace, TSource>(this ITraceableElement element, IModelIndex index)
            where TTrace : IAbstractTrace
        {
            Guard.NotNull(element, nameof(element));
            Guard.NotNull(index, nameof(index));

            return element.QueryIncomingTraces(index).OfType<TTrace>().Select(trace => trace.SourceElement).OfType<TSource>();
        }

        /// <summary>
        /// The elements of a type at the end of the traces of a type that leave an element.
        /// </summary>
        /// <typeparam name="TTrace">the type of the traces</typeparam>
        /// <typeparam name="TTarget">the type of the elements the traces end at</typeparam>
        /// <param name="element">the element the traces leave</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the targets, once for each trace</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="element"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<TTarget> QueryTargetsOfOutgoingTraces<TTrace, TTarget>(this ITraceableElement element, IModelIndex index)
            where TTrace : IAbstractTrace
        {
            Guard.NotNull(element, nameof(element));
            Guard.NotNull(index, nameof(index));

            return element.QueryOutgoingTraces(index).OfType<TTrace>().Select(trace => trace.TargetElement).OfType<TTarget>();
        }
    }
}
