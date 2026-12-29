// ------------------------------------------------------------------------------------------------
// <copyright file="TraceExtensions.cs" company="Starion Group S.A.">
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
    using System;

    using Auriga.Core;
    using Auriga.Model.Interaction;
    using Auriga.Model.Modellingcore;

    /// <summary>
    /// Internal helpers over <see cref="Auriga.Model.Modellingcore.IAbstractTrace"/>, the base of the
    /// allocation and realization links, used to read their resolved endpoints uniformly.
    /// </summary>
    /// <remarks>
    /// The generated model exposes typed convenience accessors on the concrete allocation and
    /// realization types (for example <c>ComponentFunctionalAllocation.Function</c>), but those are
    /// derived features the code generator stubs out to <c>null</c>. The reader only ever populates
    /// the stored <see cref="Auriga.Model.Modellingcore.IAbstractTrace.SourceElement"/> and
    /// <see cref="Auriga.Model.Modellingcore.IAbstractTrace.TargetElement"/> references, so every allocation
    /// and realization query reads those two endpoints and selects the end of the type it wants.
    /// </remarks>
    public static class TraceExtensions
    {
        /// <summary>
        /// Enumerates the resolved source and target endpoints of a trace-based link (an allocation or a
        /// realization), skipping an endpoint that did not resolve.
        /// </summary>
        /// <param name="trace">the allocation or realization link</param>
        /// <returns>the resolved endpoints, source first then target</returns>
        internal static IEnumerable<IAurigaElement> QueryEndpoints(this Auriga.Model.Modellingcore.IAbstractTrace trace)
        {
            if (trace.SourceElement is IAurigaElement source)
            {
                yield return source;
            }

            if (trace.TargetElement is IAurigaElement target)
            {
                yield return target;
            }
        }

        /// <summary>
        /// The elements of a type that an element has a trace to, whatever the kind of trace.
        /// </summary>
        /// <typeparam name="T">the type of the elements that are looked for</typeparam>
        /// <param name="element">the element the traces leave</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the targets of the outgoing traces that are of the type, each once</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="element"/> or <paramref name="index"/> is <c>null</c></exception>
        public static List<T> QueryTraceTargets<T>(this ITraceableElement element, IModelIndex index)
            where T : class
        {
            Guard.NotNull(element, nameof(element));
            Guard.NotNull(index, nameof(index));

            return element.QueryOutgoingTraces(index).Select(trace => trace.TargetElement).OfType<T>().Distinct().ToList();
        }

        /// <summary>
        /// The elements of a type that have a trace to an element, whatever the kind of trace.
        /// </summary>
        /// <typeparam name="T">the type of the elements that are looked for</typeparam>
        /// <param name="element">the element the traces arrive at</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the sources of the incoming traces that are of the type, each once</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="element"/> or <paramref name="index"/> is <c>null</c></exception>
        public static List<T> QueryTraceSources<T>(this ITraceableElement element, IModelIndex index)
            where T : class
        {
            Guard.NotNull(element, nameof(element));
            Guard.NotNull(index, nameof(index));

            return element.QueryIncomingTraces(index).Select(trace => trace.SourceElement).OfType<T>().Distinct().ToList();
        }

        /// <summary>
        /// The elements of a type that an element refines: the targets of its outgoing refinement links.
        /// </summary>
        /// <typeparam name="T">the type of the elements that are looked for</typeparam>
        /// <param name="element">the refining element</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the refined elements of the type, each once</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="element"/> or <paramref name="index"/> is <c>null</c></exception>
        public static List<T> QueryRefinementTargets<T>(this ITraceableElement element, IModelIndex index)
            where T : class
        {
            Guard.NotNull(element, nameof(element));
            Guard.NotNull(index, nameof(index));

            return element.QueryOutgoingTraces(index).OfType<IRefinementLink>().Select(link => link.TargetElement).OfType<T>().Distinct().ToList();
        }

        /// <summary>
        /// The elements of a type that refine an element: the sources of its incoming refinement links.
        /// </summary>
        /// <typeparam name="T">the type of the elements that are looked for</typeparam>
        /// <param name="element">the refined element</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the refining elements of the type, each once</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="element"/> or <paramref name="index"/> is <c>null</c></exception>
        public static List<T> QueryRefinementSources<T>(this ITraceableElement element, IModelIndex index)
            where T : class
        {
            Guard.NotNull(element, nameof(element));
            Guard.NotNull(index, nameof(index));

            return element.QueryIncomingTraces(index).OfType<IRefinementLink>().Select(link => link.SourceElement).OfType<T>().Distinct().ToList();
        }
    }
}
