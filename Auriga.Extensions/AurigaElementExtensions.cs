// ------------------------------------------------------------------------------------------------
// <copyright file="AurigaElementExtensions.cs" company="Starion Group S.A.">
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
    using Auriga.Model.Capellamodeller;
    using Auriga.Model.Cs;
    using Auriga.Model.Ctx;
    using Auriga.Model.Epbs;
    using Auriga.Model.Fa;
    using Auriga.Model.Information.Communication;
    using Auriga.Model.Information;
    using Auriga.Model.Interaction;
    using Auriga.Model.La;
    using Auriga.Model.Modellingcore;
    using Auriga.Model.Oa;
    using Auriga.Model.Pa.Deployment;
    using Auriga.Model.Pa;

    /// <summary>
    /// LINQ-style navigation extensions for <see cref="IAurigaElement"/>, the base of every element in
    /// the Auriga Capella object model. These build on the containment graph — the <c>Container</c>
    /// back-pointer and <c>QueryContainedElements()</c>/<c>QueryAllContainedElements()</c> — so they
    /// work against any loaded model regardless of layer.
    /// </summary>
    public static class AurigaElementExtensions
    {
        /// <summary>
        /// Walks the containment chain from this element to the model root, yielding each ancestor in turn
        /// (the immediate <c>Container</c> first, the root last). The element itself is not included.
        /// </summary>
        /// <param name="element">the element whose ancestors are queried</param>
        /// <returns>the containing elements, nearest first</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="element"/> is <c>null</c></exception>
        public static IEnumerable<IAurigaElement> QueryAncestors(this IAurigaElement element)
        {
            if (element is null)
            {
                throw new ArgumentNullException(nameof(element));
            }

            var ancestors = new List<IAurigaElement>();

            for (var container = element.Container; container is not null; container = container.Container)
            {
                ancestors.Add(container);
            }

            return ancestors;
        }

        /// <summary>
        /// Returns the containment root reachable from this element — the topmost <c>Container</c>, which for
        /// a fully loaded Capella model is the <c>capellamodeller::Project</c>. Returns the element itself
        /// when it has no container.
        /// </summary>
        /// <param name="element">the element to walk up from</param>
        /// <returns>the root of this element's containment chain</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="element"/> is <c>null</c></exception>
        public static IAurigaElement QueryRoot(this IAurigaElement element)
        {
            if (element is null)
            {
                throw new ArgumentNullException(nameof(element));
            }

            var current = element;

            while (current.Container is not null)
            {
                current = current.Container;
            }

            return current;
        }

        /// <summary>
        /// Determines whether this element is contained — directly or transitively — by
        /// <paramref name="ancestor"/>.
        /// </summary>
        /// <param name="element">the element to test</param>
        /// <param name="ancestor">the candidate containing element</param>
        /// <returns><c>true</c> when <paramref name="ancestor"/> is one of this element's ancestors</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="element"/> or <paramref name="ancestor"/> is <c>null</c></exception>
        public static bool IsContainedIn(this IAurigaElement element, IAurigaElement ancestor)
        {
            if (element is null)
            {
                throw new ArgumentNullException(nameof(element));
            }

            if (ancestor is null)
            {
                throw new ArgumentNullException(nameof(ancestor));
            }

            return element.QueryAncestors().Contains(ancestor);
        }

        /// <summary>
        /// Queries every function in this element's containment subtree, across all layers — the
        /// <see cref="Auriga.Model.Fa.IAbstractFunction"/> descendants. Applied to an architecture layer it yields
        /// that layer's functions; applied to the project root it yields the whole model's functions.
        /// </summary>
        /// <param name="element">the element whose subtree is searched</param>
        /// <returns>the contained functions</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="element"/> is <c>null</c></exception>
        public static IEnumerable<Auriga.Model.Fa.IAbstractFunction> QueryAllFunctions(this IAurigaElement element)
        {
            if (element is null)
            {
                throw new ArgumentNullException(nameof(element));
            }

            return element.QueryAllContainedElements().OfType<Auriga.Model.Fa.IAbstractFunction>();
        }

        /// <summary>
        /// Queries every component in this element's containment subtree, across all layers — the
        /// <see cref="Auriga.Model.Cs.IComponent"/> descendants.
        /// </summary>
        /// <param name="element">the element whose subtree is searched</param>
        /// <returns>the contained components</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="element"/> is <c>null</c></exception>
        public static IEnumerable<Auriga.Model.Cs.IComponent> QueryAllComponents(this IAurigaElement element)
        {
            if (element is null)
            {
                throw new ArgumentNullException(nameof(element));
            }

            return element.QueryAllContainedElements().OfType<Auriga.Model.Cs.IComponent>();
        }

        /// <summary>
        /// The nearest container of an element that a condition holds for.
        /// </summary>
        /// <param name="element">the element; it is not a candidate itself</param>
        /// <param name="condition">the condition</param>
        /// <returns>the nearest container the condition holds for, or <c>null</c></returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="element"/> or <paramref name="condition"/> is <c>null</c></exception>
        public static IAurigaElement? QueryFirstContainer(this IAurigaElement element, Func<IAurigaElement, bool> condition)
        {
            Guard.NotNull(element, nameof(element));
            Guard.NotNull(condition, nameof(condition));

            return element.QuerySelfAndAncestors().Skip(1).FirstOrDefault(condition);
        }

        /// <summary>
        /// The element where the paths upwards from two elements first meet. A path goes from a component to
        /// the parts that stand for it, from a port to its component, and from a part or a package to the
        /// component or the package that holds it.
        /// </summary>
        /// <param name="source">the first element, a part or a component</param>
        /// <param name="target">the second element, a part or a component</param>
        /// <param name="index">the index of the model</param>
        /// <returns>
        /// the meeting point, for a part its type and for a port its component; <c>null</c> when the paths do
        /// not meet
        /// </returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="index"/> is <c>null</c></exception>
        public static IAurigaElement? QueryFirstCommonAncestor(this IAurigaElement? source, IAurigaElement? target, IModelIndex index)
        {
            Guard.NotNull(index, nameof(index));

            if (source == null || target == null)
            {
                return null;
            }

            var reachable = new HashSet<IAurigaElement>(QueryUpwards(target, index));
            var meeting = QueryUpwards(source, index).FirstOrDefault(reachable.Contains);

            return meeting switch
            {
                IPort port => port.Container,
                IPart part => part.AbstractType,
                _ => meeting,
            };
        }

        /// <summary>
        /// Tells whether an element is contained in one of a number of elements, at any depth.
        /// </summary>
        /// <param name="element">the element</param>
        /// <param name="containers">the candidate containers</param>
        /// <returns>whether one of the containers contains the element</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="element"/> or <paramref name="containers"/> is <c>null</c></exception>
        public static bool IsContainedInAny(this IAurigaElement element, IReadOnlyList<IAurigaElement> containers)
        {
            Guard.NotNull(element, nameof(element));
            Guard.NotNull(containers, nameof(containers));

            return element.QuerySelfAndAncestors().Skip(1).Any(ancestor => containers.Any(container => ReferenceEquals(container, ancestor)));
        }

        /// <summary>
        /// The nearest element of a type among the elements that contain an element. The element itself is
        /// not a candidate.
        /// </summary>
        /// <typeparam name="T">the type that is looked for</typeparam>
        /// <param name="element">the element</param>
        /// <returns>the nearest container of the type, or <c>null</c> when no container is of that type</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="element"/> is <c>null</c></exception>
        public static T? QueryFirstContainer<T>(this IAurigaElement element)
            where T : class
        {
            Guard.NotNull(element, nameof(element));

            return element.QuerySelfAndAncestors().Skip(1).OfType<T>().FirstOrDefault();
        }

        /// <summary>
        /// Tells whether one of the elements that contain an element is of a type. The element itself does
        /// not count.
        /// </summary>
        /// <typeparam name="T">the type that is looked for</typeparam>
        /// <param name="element">the element, which may be absent</param>
        /// <returns>whether the element is present and a container of it is of the type</returns>
        public static bool IsInside<T>(this IAurigaElement? element)
        {
            return element != null && element.QuerySelfAndAncestors().Skip(1).OfType<T>().Any();
        }

        /// <summary>
        /// Tells whether an element is another element or is contained by it, directly or through other
        /// containers.
        /// </summary>
        /// <param name="element">the element that may be inside, which may be absent</param>
        /// <param name="container">the element that may be around it, which may be absent</param>
        /// <returns>whether both are present and the first is the second or is inside it</returns>
        public static bool IsSelfOrInside(this IAurigaElement? element, IAurigaElement? container)
        {
            return element != null && container != null && element.QuerySelfAndAncestors().Any(current => ReferenceEquals(current, container));
        }

        /// <summary>
        /// Tells whether two elements are on one branch of the containment tree: they are the same element,
        /// or one of them contains the other.
        /// </summary>
        /// <param name="first">the first element, which may be absent</param>
        /// <param name="second">the second element, which may be absent</param>
        /// <returns>whether both are present and one is the other or is inside it</returns>
        public static bool AreOnOneBranch(this IAurigaElement? first, IAurigaElement? second)
        {
            return first.IsSelfOrInside(second) || second.IsSelfOrInside(first);
        }

        /// <summary>
        /// The nearest element that is, or contains, both of two elements.
        /// </summary>
        /// <param name="first">the first element, which may be absent</param>
        /// <param name="second">the second element, which may be absent</param>
        /// <returns>the nearest common ancestor, or <c>null</c> when an element is absent or they share none</returns>
        public static IAurigaElement? QueryCommonAncestor(this IAurigaElement? first, IAurigaElement? second)
        {
            if (first == null || second == null)
            {
                return null;
            }

            return first.QuerySelfAndAncestors().FirstOrDefault(candidate => second.IsSelfOrInside(candidate));
        }

        /// <summary>
        /// The nearest element that is, or contains, each of several elements.
        /// </summary>
        /// <param name="elements">the elements</param>
        /// <returns>
        /// the nearest common ancestor, or <c>null</c> when there are no elements, one is absent, or they
        /// share none
        /// </returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="elements"/> is <c>null</c></exception>
        public static IAurigaElement? QueryCommonAncestor(this IReadOnlyList<IAurigaElement?> elements)
        {
            Guard.NotNull(elements, nameof(elements));

            if (elements.Count == 0)
            {
                return null;
            }

            var ancestor = elements[0];

            foreach (var element in elements.Skip(1))
            {
                ancestor = ancestor.QueryCommonAncestor(element);
            }

            return ancestor;
        }

        /// <summary>
        /// The project an element is in.
        /// </summary>
        /// <param name="element">the element</param>
        /// <returns>the nearest project that is the element or contains it, or <c>null</c></returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="element"/> is <c>null</c></exception>
        public static IProject? QueryProject(this IAurigaElement element)
        {
            Guard.NotNull(element, nameof(element));

            return element.QuerySelfAndAncestors().OfType<IProject>().FirstOrDefault();
        }

        /// <summary>
        /// Describes an element for a message: its kind and its name, such as
        /// <c>Logical Component 'Controller'</c>.
        /// </summary>
        /// <param name="element">the element</param>
        /// <returns>the description</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="element"/> is <c>null</c></exception>
        public static string Describe(this IAurigaElement element)
        {
            Guard.NotNull(element, nameof(element));

            var kind = new StringBuilder();

            foreach (var character in element.GetType().Name)
            {
                if (char.IsUpper(character) && kind.Length > 0 && !char.IsUpper(kind[kind.Length - 1]))
                {
                    kind.Append(' ');
                }

                kind.Append(character);
            }

            var name = ElementPath.NameOf(element);

            return name == null ? $"{kind} without a name" : $"{kind} '{name}'";
        }

        /// <summary>
        /// The element itself and the elements that contain it, from the inside out.
        /// </summary>
        /// <param name="element">the element</param>
        /// <returns>the element and its containers</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="element"/> is <c>null</c></exception>
        public static IEnumerable<IAurigaElement> QuerySelfAndAncestors(this IAurigaElement element)
        {
            Guard.NotNull(element, nameof(element));

            return QuerySelfAndAncestorsIterator(element);
        }

        /// <summary>
        /// The element itself and the elements that contain it, from the inside out.
        /// </summary>
        /// <param name="element">the element</param>
        /// <returns>the element and its containers</returns>
        private static IEnumerable<IAurigaElement> QuerySelfAndAncestorsIterator(IAurigaElement element)
        {
            for (IAurigaElement? current = element; current != null; current = current.Container)
            {
                yield return current;
            }
        }

        /// <summary>
        /// Describes several elements for a message: the description of each, separated by commas.
        /// </summary>
        /// <param name="elements">the elements</param>
        /// <returns>the descriptions, in the order of the elements</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="elements"/> is <c>null</c></exception>
        public static string DescribeAll(this IEnumerable<IAurigaElement> elements)
        {
            Guard.NotNull(elements, nameof(elements));

            return string.Join(", ", elements.Select(element => element.Describe()));
        }

        /// <summary>
        /// An element and what is reached from it by going upwards, breadth first: from a component to the
        /// parts that stand for it, from a port to its component, and from a part or a package to the
        /// component or the package that holds it.
        /// </summary>
        /// <param name="start">the element to start from</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the elements, each once, the start first</returns>
        private static List<IAurigaElement> QueryUpwards(IAurigaElement start, IModelIndex index)
        {
            var found = new List<IAurigaElement> { start };
            var known = new HashSet<IAurigaElement> { start };

            for (var position = 0; position < found.Count; position++)
            {
                var current = found[position];

                IEnumerable<IAurigaElement?> above = current switch
                {
                    IComponent component => component.QueryRepresentingParts(index),
                    IPort port => new[] { port.QueryFirstContainer<IComponent>() },
                    IPart or IComponentPkg => new[] { current.QueryComponentOrPkgContainer() },
                    _ => Enumerable.Empty<IAurigaElement?>(),
                };

                foreach (var element in above)
                {
                    if (element != null && known.Add(element))
                    {
                        found.Add(element);
                    }
                }
            }

            return found;
        }
    }
}
