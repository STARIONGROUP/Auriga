// ------------------------------------------------------------------------------------------------
// <copyright file="ReferenceExtensions.cs" company="Starion Group S.A.">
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
    using Auriga.Model.Capellacore;
    using Auriga.Model.Modellingcore;

    /// <summary>
    /// Reads references together with the ones that lead to an element of a file that is not loaded, such as a
    /// library or a fragment that was not read. The property itself is <c>null</c> for such a reference, or the
    /// element is missing from the list.
    /// </summary>
    public static class ReferenceExtensions
    {
        /// <summary>
        /// Reads the end of a single reference: the element it leads to or, when that element is in a file
        /// that is not loaded, the class the model gives for it.
        /// </summary>
        /// <param name="owner">the element that has the reference</param>
        /// <param name="propertyName">the name of the reference property</param>
        /// <param name="value">the value of the property, <c>null</c> when it led to no element</param>
        /// <returns>the end of the reference</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="owner"/> or <paramref name="propertyName"/> is <c>null</c></exception>
        public static ReferenceEnd QueryEnd(this IAurigaElement owner, string propertyName, IAurigaElement? value)
        {
            Guard.NotNull(owner, nameof(owner));
            Guard.NotNull(propertyName, nameof(propertyName));

            if (value != null)
            {
                return new ReferenceEnd(value);
            }

            if (!owner.SingleValueReferencePropertyIdentifiers.TryGetValue(propertyName, out var identifier)
                || owner.ResolvedReferences.Any(resolved => string.Equals(resolved.PropertyName, propertyName, StringComparison.Ordinal)))
            {
                return default;
            }

            return QueryUnloadedEnd(owner, identifier) ?? default;
        }

        /// <summary>
        /// Reads the ends of a list of references, in the order in which the file has them: the elements the
        /// references lead to, with the elements of files that are not loaded in between. A reference to an
        /// element that the own file does not have is left out.
        /// </summary>
        /// <typeparam name="T">the type of the elements</typeparam>
        /// <param name="owner">the element that has the references</param>
        /// <param name="propertyName">the name of the reference property</param>
        /// <param name="values">the value of the property</param>
        /// <returns>the ends of the references</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="owner"/>, <paramref name="propertyName"/> or <paramref name="values"/> is <c>null</c></exception>
        public static List<ReferenceEnd> QueryEnds<T>(this IAurigaElement owner, string propertyName, IEnumerable<T?> values)
            where T : class, IAurigaElement
        {
            Guard.NotNull(owner, nameof(owner));
            Guard.NotNull(propertyName, nameof(propertyName));
            Guard.NotNull(values, nameof(values));

            var ends = values.Where(value => value != null).Select(value => new ReferenceEnd(value)).ToList();

            if (!owner.MultiValueReferencePropertyIdentifiers.TryGetValue(propertyName, out var identifiers))
            {
                return ends;
            }

            var unresolved = owner.QueryUnresolvedIdentifiers(propertyName);
            var position = 0;

            foreach (var identifier in identifiers)
            {
                if (!unresolved.Remove(identifier))
                {
                    position++;
                }
                else if (QueryUnloadedEnd(owner, identifier) is ReferenceEnd end)
                {
                    ends.Insert(Math.Min(position, ends.Count), end);
                    position++;
                }
            }

            return ends;
        }

        /// <summary>
        /// Reads the references in a list that lead to an element of a file that is not loaded.
        /// </summary>
        /// <param name="owner">the element that has the references</param>
        /// <param name="propertyName">the name of the reference property</param>
        /// <returns>the ends of those references, in the order of the file</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="owner"/> or <paramref name="propertyName"/> is <c>null</c></exception>
        public static List<ReferenceEnd> QueryUnloadedEnds(this IAurigaElement owner, string propertyName)
        {
            Guard.NotNull(owner, nameof(owner));
            Guard.NotNull(propertyName, nameof(propertyName));

            return owner.QueryUnresolvedIdentifiers(propertyName)
                .Select(identifier => QueryUnloadedEnd(owner, identifier))
                .OfType<ReferenceEnd>()
                .ToList();
        }

        /// <summary>
        /// Counts the references in a list that lead to an element of a file that is not loaded.
        /// </summary>
        /// <param name="owner">the element that has the references</param>
        /// <param name="propertyName">the name of the reference property</param>
        /// <returns>the number of those references</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="owner"/> or <paramref name="propertyName"/> is <c>null</c></exception>
        public static int CountUnloaded(this IAurigaElement owner, string propertyName)
        {
            Guard.NotNull(owner, nameof(owner));
            Guard.NotNull(propertyName, nameof(propertyName));

            return owner.QueryUnloadedEnds(propertyName).Count;
        }

        /// <summary>
        /// Counts the references in a list that lead to an element of a file that is not loaded, and that is of
        /// a type. An element for which the file gives no class does not count.
        /// </summary>
        /// <typeparam name="T">the type, usually an interface of the metamodel</typeparam>
        /// <param name="owner">the element that has the references</param>
        /// <param name="propertyName">the name of the reference property</param>
        /// <returns>the number of those references</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="owner"/> or <paramref name="propertyName"/> is <c>null</c></exception>
        public static int CountUnloaded<T>(this IAurigaElement owner, string propertyName)
        {
            Guard.NotNull(owner, nameof(owner));
            Guard.NotNull(propertyName, nameof(propertyName));

            return owner.QueryUnloadedEnds(propertyName).Count(end => end.Is<T>());
        }

        /// <summary>
        /// Tells whether a single reference leads to an element of a file that is not loaded.
        /// </summary>
        /// <param name="owner">the element that has the reference</param>
        /// <param name="propertyName">the name of the reference property</param>
        /// <param name="value">the value of the property, <c>null</c> when it led to no element</param>
        /// <returns>whether the reference leads to such an element</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="owner"/> or <paramref name="propertyName"/> is <c>null</c></exception>
        public static bool LeadsToUnloaded(this IAurigaElement owner, string propertyName, IAurigaElement? value = null)
        {
            Guard.NotNull(owner, nameof(owner));
            Guard.NotNull(propertyName, nameof(propertyName));

            return owner.QueryEnd(propertyName, value).IsUnloaded;
        }

        /// <summary>
        /// Tells whether a single reference leads to an element of a file that is not loaded, and that is of a
        /// type. An element for which the file gives no class is of no type.
        /// </summary>
        /// <typeparam name="T">the type, usually an interface of the metamodel</typeparam>
        /// <param name="owner">the element that has the reference</param>
        /// <param name="propertyName">the name of the reference property</param>
        /// <param name="value">the value of the property, <c>null</c> when it led to no element</param>
        /// <returns>whether the reference leads to such an element</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="owner"/> or <paramref name="propertyName"/> is <c>null</c></exception>
        public static bool LeadsToUnloaded<T>(this IAurigaElement owner, string propertyName, IAurigaElement? value = null)
        {
            Guard.NotNull(owner, nameof(owner));
            Guard.NotNull(propertyName, nameof(propertyName));

            return owner.QueryEnd(propertyName, value).IsUnloadedOf<T>();
        }

        /// <summary>
        /// Reads the source of a trace, loaded or not.
        /// </summary>
        /// <param name="trace">the trace</param>
        /// <returns>the source</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="trace"/> is <c>null</c></exception>
        public static ReferenceEnd QuerySourceEnd(this IAbstractTrace trace)
        {
            Guard.NotNull(trace, nameof(trace));

            return trace.QueryEnd(nameof(IAbstractTrace.SourceElement), trace.SourceElement);
        }

        /// <summary>
        /// Reads the target of a trace, loaded or not.
        /// </summary>
        /// <param name="trace">the trace</param>
        /// <returns>the target</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="trace"/> is <c>null</c></exception>
        public static ReferenceEnd QueryTargetEnd(this IAbstractTrace trace)
        {
            Guard.NotNull(trace, nameof(trace));

            return trace.QueryEnd(nameof(IAbstractTrace.TargetElement), trace.TargetElement);
        }

        /// <summary>
        /// Reads the type of a typed element, such as the component of a part, loaded or not.
        /// </summary>
        /// <param name="element">the typed element</param>
        /// <returns>the type</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="element"/> is <c>null</c></exception>
        public static ReferenceEnd QueryTypeEnd(this IAbstractTypedElement element)
        {
            Guard.NotNull(element, nameof(element));

            return element.QueryEnd(nameof(IAbstractTypedElement.AbstractType), element.AbstractType);
        }

        /// <summary>
        /// Reads the element that an involvement involves, loaded or not.
        /// </summary>
        /// <param name="involvement">the involvement</param>
        /// <returns>the involved element</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="involvement"/> is <c>null</c></exception>
        public static ReferenceEnd QueryInvolvedEnd(this IInvolvement involvement)
        {
            Guard.NotNull(involvement, nameof(involvement));

            return involvement.QueryEnd(nameof(IInvolvement.Involved), involvement.Involved);
        }

        /// <summary>
        /// Tells whether the source of a trace is in a file that is not loaded, and is of a type.
        /// </summary>
        /// <typeparam name="T">the type, usually an interface of the metamodel</typeparam>
        /// <param name="trace">the trace</param>
        /// <returns>whether the source is not loaded and of the type</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="trace"/> is <c>null</c></exception>
        public static bool HasUnloadedSource<T>(this IAbstractTrace trace)
        {
            Guard.NotNull(trace, nameof(trace));

            return trace.QuerySourceEnd().IsUnloadedOf<T>();
        }

        /// <summary>
        /// Tells whether the target of a trace is in a file that is not loaded, and is of a type.
        /// </summary>
        /// <typeparam name="T">the type, usually an interface of the metamodel</typeparam>
        /// <param name="trace">the trace</param>
        /// <returns>whether the target is not loaded and of the type</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="trace"/> is <c>null</c></exception>
        public static bool HasUnloadedTarget<T>(this IAbstractTrace trace)
        {
            Guard.NotNull(trace, nameof(trace));

            return trace.QueryTargetEnd().IsUnloadedOf<T>();
        }

        /// <summary>
        /// Tells whether a trace leads from an element to an element of a file that is not loaded, and that is
        /// of a type.
        /// </summary>
        /// <typeparam name="T">the type, usually an interface of the metamodel</typeparam>
        /// <param name="element">the element</param>
        /// <param name="index">the index of the model</param>
        /// <returns>whether such a trace exists</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="element"/> or <paramref name="index"/> is <c>null</c></exception>
        public static bool HasTraceToUnloaded<T>(this ITraceableElement element, IModelIndex index)
        {
            Guard.NotNull(element, nameof(element));
            Guard.NotNull(index, nameof(index));

            return element.QueryOutgoingTraces(index).Any(trace => trace.HasUnloadedTarget<T>());
        }

        /// <summary>
        /// Describes the end of a reference for a message: the kind and the name of a loaded element, or the
        /// class of an element that is not loaded.
        /// </summary>
        /// <param name="end">the end of the reference</param>
        /// <returns>the description</returns>
        public static string Describe(this ReferenceEnd end)
        {
            return end.Element != null ? end.Element.Describe() : (end.TypeName == null ? "an element" : "a " + end.TypeName) + " in a file that is not loaded";
        }

        /// <summary>
        /// Describes the end of a reference for a message: the kind and the name of a loaded element, or what
        /// an element that is not loaded is.
        /// </summary>
        /// <param name="end">the end of the reference</param>
        /// <param name="what">what the element is, such as <c>a component</c></param>
        /// <returns>the description</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="what"/> is <c>null</c></exception>
        public static string Describe(this ReferenceEnd end, string what)
        {
            Guard.NotNull(what, nameof(what));

            return end.Element != null ? end.Element.Describe() : what + " of a file that is not loaded";
        }

        /// <summary>
        /// The identifiers in a list of references that did not lead to an element when the model was read.
        /// An identifier that is written several times is unresolved as often as it did not lead to an
        /// element.
        /// </summary>
        /// <param name="owner">the element that has the references</param>
        /// <param name="propertyName">the name of the reference property</param>
        /// <returns>the identifiers, as they are written in the file and in that order</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="owner"/> or <paramref name="propertyName"/> is <c>null</c></exception>
        public static List<string> QueryUnresolvedIdentifiers(this IAurigaElement owner, string propertyName)
        {
            Guard.NotNull(owner, nameof(owner));
            Guard.NotNull(propertyName, nameof(propertyName));

            var unresolved = new List<string>();

            if (!owner.MultiValueReferencePropertyIdentifiers.TryGetValue(propertyName, out var identifiers))
            {
                return unresolved;
            }

            var resolved = owner.ResolvedReferences
                .Where(reference => string.Equals(reference.PropertyName, propertyName, StringComparison.Ordinal))
                .Select(reference => reference.Identifier)
                .ToList();

            foreach (var identifier in identifiers)
            {
                if (!resolved.Remove(identifier))
                {
                    unresolved.Add(identifier);
                }
            }

            return unresolved;
        }

        /// <summary>
        /// The end of a reference that did not lead to an element when the model was read.
        /// </summary>
        /// <param name="owner">the element that has the reference</param>
        /// <param name="identifier">the identifier of the element, as it is written in the file</param>
        /// <returns>
        /// the element of the other file, or <c>null</c> when the identifier names an element that the own file
        /// does not have
        /// </returns>
        private static ReferenceEnd? QueryUnloadedEnd(IAurigaElement owner, string identifier)
        {
            if (owner.ReferenceTypes.TryGetValue(identifier, out var type))
            {
                return new ReferenceEnd(identifier, type.Name);
            }

            return identifier.IndexOf('#') > 0 ? new ReferenceEnd(identifier, null) : (ReferenceEnd?)null;
        }
    }
}
