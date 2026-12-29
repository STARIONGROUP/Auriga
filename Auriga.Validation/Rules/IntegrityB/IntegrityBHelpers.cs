// ------------------------------------------------------------------------------------------------
// <copyright file="IntegrityBHelpers.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Rules.IntegrityB
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Runtime.CompilerServices;

    using Auriga.Core;
    using Auriga.Extensions;
    using Auriga.Model.Capellamodeller;
    using Auriga.Model.Cs;
    using Auriga.Model.Fa;
    using Auriga.Model.Libraries;
    using Auriga.Validation.Rules.Common;
    using Auriga.Validation.Rules.IntegrityA;

    /// <summary>
    /// What the checks of the second part of the category <c>integrity</c> share: the approach of a project,
    /// the references that lead to a file that is not loaded, the functional exchanges that share a port, and
    /// the references between a model and its libraries.
    /// </summary>
    internal static class IntegrityBHelpers
    {
        /// <summary>
        /// The key of the setting of a project that says how its components are reused.
        /// </summary>
        private const string ApproachKey = "projectApproach";

        /// <summary>
        /// The approach in which a component has one part only.
        /// </summary>
        private const string SingletonApproach = "SingletonComponents";

        /// <summary>
        /// The extensions of the files that hold diagrams.
        /// </summary>
        private static readonly string[] DiagramExtensions = { "aird", "airdfragment", "srm" };

        /// <summary>
        /// The functional exchanges that are joined by shared ports, for each exchange of each model that was
        /// asked for. An entry goes away with the index of its model.
        /// </summary>
        private static readonly ConditionalWeakTable<IModelIndex, Dictionary<IFunctionalExchange, List<IFunctionalExchange>>> ExchangeGroups = new ConditionalWeakTable<IModelIndex, Dictionary<IFunctionalExchange, List<IFunctionalExchange>>>();

        /// <summary>
        /// The elements each element refers to or contains, for each model that was asked for. An entry goes
        /// away with the index of its model.
        /// </summary>
        private static readonly ConditionalWeakTable<IModelIndex, Dictionary<IAurigaElement, HashSet<IAurigaElement>>> Links = new ConditionalWeakTable<IModelIndex, Dictionary<IAurigaElement, HashSet<IAurigaElement>>>();

        /// <summary>
        /// Tells whether the project of an element says that a component has one part only.
        /// </summary>
        /// <param name="element">the element</param>
        /// <returns>whether the approach of the project is the one of single parts</returns>
        public static bool IsInSingletonComponentsProject(IAurigaElement element)
        {
            var project = element.QueryProject();

            return project != null
                   && project.KeyValuePairs.Any(pair => string.Equals(pair.Key, ApproachKey, StringComparison.Ordinal)
                                                        && string.Equals(pair.Value, SingletonApproach, StringComparison.Ordinal));
        }

        /// <summary>
        /// The references of an element that lead to a file with diagrams, whether that file was read, so
        /// that the reference leads to an element, or not. They are found by the file they name.
        /// </summary>
        /// <param name="element">the element</param>
        /// <returns>the name of the property and the identifier of each such reference</returns>
        public static IEnumerable<KeyValuePair<string, string>> QueryReferencesToDiagramFiles(IAurigaElement element)
        {
            foreach (var pair in element.SingleValueReferencePropertyIdentifiers)
            {
                if (IsInDiagramFile(pair.Value))
                {
                    yield return pair;
                }
            }

            foreach (var pair in element.MultiValueReferencePropertyIdentifiers)
            {
                foreach (var identifier in pair.Value.Where(IsInDiagramFile))
                {
                    yield return new KeyValuePair<string, string>(pair.Key, identifier);
                }
            }
        }

        /// <summary>
        /// Tells whether the end of a reference is a component that stands for a human. A component of a file
        /// that is not loaded does not: Capella keeps an empty component for it.
        /// </summary>
        /// <param name="end">the end of the reference</param>
        /// <returns>whether the component is human, or <c>null</c> when the end is not a component</returns>
        public static bool? QueryIsHuman(ReferenceEnd end)
        {
            if (end.Element is IComponent component)
            {
                return component.Human;
            }

            return end.Element == null && end.Is<IComponent>() ? false : (bool?)null;
        }

        /// <summary>
        /// The functional exchanges that are joined to an exchange by the ports they share, directly or
        /// through other exchanges, the exchange itself included.
        /// </summary>
        /// <param name="exchange">the functional exchange</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the exchanges, the first of the model first</returns>
        public static IReadOnlyList<IFunctionalExchange> QueryExchangesJoinedByPorts(IFunctionalExchange exchange, IModelIndex index)
        {
            var groups = ExchangeGroups.GetValue(index, GroupExchanges);

            return groups.TryGetValue(exchange, out var group) ? group : CollectJoinedExchanges(exchange, index);
        }

        /// <summary>
        /// Looks for what is wrong between the model of a system engineering and the other models that are
        /// loaded: a reference to an element of a model that the model of the referring element does not
        /// have as a library, and a cycle of references that goes through more than one model. Everything
        /// that can be reached from the contents of the system engineering is looked at.
        /// </summary>
        /// <param name="engineering">the system engineering</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the referring elements of the references that are not allowed, and the number of cycles</returns>
        public static (List<IAurigaElement> Sources, int Cycles) QueryInterModelInconsistencies(ISystemEngineering engineering, IModelIndex index)
        {
            var links = Links.GetValue(index, CollectLinks);
            var reached = Reach(engineering, links);
            var roots = new Dictionary<IAurigaElement, IAurigaElement>(IdentityComparer.Instance);
            var libraries = new Dictionary<IAurigaElement, HashSet<IAurigaElement>>(IdentityComparer.Instance);
            var sources = new List<IAurigaElement>();
            var crossings = 0;

            foreach (var source in reached)
            {
                var model = RootOf(source, roots);

                foreach (var target in TargetsOf(source, links))
                {
                    var other = RootOf(target, roots);

                    if (ReferenceEquals(model, other))
                    {
                        continue;
                    }

                    crossings++;

                    if (model is IProject project && other is IProject && !LibrariesOf(project, libraries, roots).Contains(other))
                    {
                        sources.Add(source);
                    }
                }
            }

            return (sources, crossings == 0 ? 0 : CountCyclesAcrossModels(reached, links, roots));
        }

        /// <summary>
        /// Tells whether the identifier of a reference names a file with diagrams.
        /// </summary>
        /// <param name="identifier">the identifier: <c>id</c>, or <c>path#id</c> for another file</param>
        /// <returns>whether the file holds diagrams</returns>
        private static bool IsInDiagramFile(string identifier)
        {
            var separator = identifier.LastIndexOf('#');

            if (separator <= 0)
            {
                return false;
            }

            var path = identifier.Substring(0, separator);
            var dot = path.LastIndexOf('.');

            return dot >= 0 && dot > path.LastIndexOfAny(new[] { '/', '\\' }) && Array.IndexOf(DiagramExtensions, path.Substring(dot + 1)) >= 0;
        }

        /// <summary>
        /// Groups the functional exchanges of a model by the ports they share.
        /// </summary>
        /// <param name="index">the index of the model</param>
        /// <returns>the group of each exchange</returns>
        private static Dictionary<IFunctionalExchange, List<IFunctionalExchange>> GroupExchanges(IModelIndex index)
        {
            var groups = new Dictionary<IFunctionalExchange, List<IFunctionalExchange>>(IdentityComparer.Instance);

            foreach (var exchange in index.QueryElements<IFunctionalExchange>())
            {
                if (groups.ContainsKey(exchange))
                {
                    continue;
                }

                var group = CollectJoinedExchanges(exchange, index);

                foreach (var member in group)
                {
                    groups[member] = group;
                }
            }

            return groups;
        }

        /// <summary>
        /// Collects the functional exchanges that are joined to an exchange by shared ports.
        /// </summary>
        /// <param name="exchange">the functional exchange to start from</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the exchanges, the one to start from first</returns>
        private static List<IFunctionalExchange> CollectJoinedExchanges(IFunctionalExchange exchange, IModelIndex index)
        {
            var group = new List<IFunctionalExchange> { exchange };
            var seen = new HashSet<IFunctionalExchange>(IdentityComparer.Instance) { exchange };

            for (var position = 0; position < group.Count; position++)
            {
                var current = group[position];
                var output = current.QuerySourceFunctionOutputPort(index);
                var input = current.QueryTargetFunctionInputPort(index);

                var neighbours = (output == null ? Enumerable.Empty<IFunctionalExchange>() : output.QueryOutgoingFunctionalExchanges(index))
                    .Concat(input == null ? Enumerable.Empty<IFunctionalExchange>() : input.QueryIncomingFunctionalExchanges(index));

                foreach (var neighbour in neighbours)
                {
                    if (seen.Add(neighbour))
                    {
                        group.Add(neighbour);
                    }
                }
            }

            return group;
        }

        /// <summary>
        /// Collects, for each element of a model, the elements it contains and the ones it refers to.
        /// </summary>
        /// <param name="index">the index of the model</param>
        /// <returns>the contained and referenced elements of each element that has any</returns>
        private static Dictionary<IAurigaElement, HashSet<IAurigaElement>> CollectLinks(IModelIndex index)
        {
            var links = new Dictionary<IAurigaElement, HashSet<IAurigaElement>>(IdentityComparer.Instance);

            foreach (var element in index.Elements)
            {
                if (element.Container != null)
                {
                    AddLink(links, element.Container, element);
                }

                foreach (var reference in index.QueryReferences(element))
                {
                    AddLink(links, reference.Source, element);
                }
            }

            return links;
        }

        /// <summary>
        /// Records that an element contains or refers to another.
        /// </summary>
        /// <param name="links">the links that are known</param>
        /// <param name="source">the element that contains or refers</param>
        /// <param name="target">the element that is contained or referred to</param>
        private static void AddLink(Dictionary<IAurigaElement, HashSet<IAurigaElement>> links, IAurigaElement source, IAurigaElement target)
        {
            if (!links.TryGetValue(source, out var targets))
            {
                targets = new HashSet<IAurigaElement>(IdentityComparer.Instance);
                links[source] = targets;
            }

            targets.Add(target);
        }

        /// <summary>
        /// The elements an element contains or refers to.
        /// </summary>
        /// <param name="source">the element</param>
        /// <param name="links">the links of the model</param>
        /// <returns>the elements</returns>
        private static IEnumerable<IAurigaElement> TargetsOf(IAurigaElement source, Dictionary<IAurigaElement, HashSet<IAurigaElement>> links)
        {
            return links.TryGetValue(source, out var targets) ? targets : Enumerable.Empty<IAurigaElement>();
        }

        /// <summary>
        /// The elements that can be reached from the contents of a system engineering, by containment and by
        /// reference.
        /// </summary>
        /// <param name="engineering">the system engineering</param>
        /// <param name="links">the links of the model</param>
        /// <returns>the elements, in the order they are found</returns>
        private static List<IAurigaElement> Reach(ISystemEngineering engineering, Dictionary<IAurigaElement, HashSet<IAurigaElement>> links)
        {
            var reached = new List<IAurigaElement>(engineering.QueryContainedElements());
            var seen = new HashSet<IAurigaElement>(reached, IdentityComparer.Instance);

            for (var position = 0; position < reached.Count; position++)
            {
                foreach (var target in TargetsOf(reached[position], links))
                {
                    if (seen.Add(target))
                    {
                        reached.Add(target);
                    }
                }
            }

            return reached;
        }

        /// <summary>
        /// The element at the top of the containment of an element: the project or the library it is in.
        /// </summary>
        /// <param name="element">the element</param>
        /// <param name="roots">the roots that are known</param>
        /// <returns>the root</returns>
        private static IAurigaElement RootOf(IAurigaElement element, Dictionary<IAurigaElement, IAurigaElement> roots)
        {
            if (roots.TryGetValue(element, out var root))
            {
                return root;
            }

            root = element.Container == null ? element : RootOf(element.Container, roots);
            roots[element] = root;

            return root;
        }

        /// <summary>
        /// The models that a model may refer to: the libraries it names, and the libraries those name.
        /// </summary>
        /// <param name="project">the project or library</param>
        /// <param name="libraries">the libraries that are known, by model</param>
        /// <param name="roots">the roots that are known</param>
        /// <returns>the models</returns>
        private static HashSet<IAurigaElement> LibrariesOf(IProject project, Dictionary<IAurigaElement, HashSet<IAurigaElement>> libraries, Dictionary<IAurigaElement, IAurigaElement> roots)
        {
            if (libraries.TryGetValue(project, out var known))
            {
                return known;
            }

            known = new HashSet<IAurigaElement>(IdentityComparer.Instance);
            var open = new Queue<IProject>();
            open.Enqueue(project);

            while (open.Count > 0)
            {
                var named = open.Dequeue().OwnedExtensions.OfType<IModelInformation>()
                    .SelectMany(information => information.OwnedReferences)
                    .Where(reference => reference.Library != null)
                    .Select(reference => RootOf(reference.Library, roots));

                foreach (var library in named.OfType<IProject>())
                {
                    if (!ReferenceEquals(library, project) && known.Add(library))
                    {
                        open.Enqueue(library);
                    }
                }
            }

            libraries[project] = known;

            return known;
        }

        /// <summary>
        /// Counts the cycles of references that go through more than one model.
        /// </summary>
        /// <param name="reached">the elements to look at</param>
        /// <param name="links">the links of the model</param>
        /// <param name="roots">the roots that are known</param>
        /// <returns>the number of groups of elements that reach each other and are not all in one model</returns>
        private static int CountCyclesAcrossModels(List<IAurigaElement> reached, Dictionary<IAurigaElement, HashSet<IAurigaElement>> links, Dictionary<IAurigaElement, IAurigaElement> roots)
        {
            return CycleFinder.FindCycles(reached, element => TargetsOf(element, links))
                .Count(cycle => cycle.Select(element => RootOf(element, roots)).Distinct(IdentityComparer.Instance).Skip(1).Any());
        }

        /// <summary>
        /// Compares elements by identity.
        /// </summary>
        internal sealed class IdentityComparer : IEqualityComparer<object>
        {
            /// <summary>
            /// The comparer.
            /// </summary>
            public static readonly IdentityComparer Instance = new IdentityComparer();

            /// <summary>
            /// Tells whether two objects are the same object.
            /// </summary>
            /// <param name="x">the first object</param>
            /// <param name="y">the second object</param>
            /// <returns>whether they are the same</returns>
            public new bool Equals(object? x, object? y)
            {
                return ReferenceEquals(x, y);
            }

            /// <summary>
            /// The hash code of an object by identity.
            /// </summary>
            /// <param name="obj">the object</param>
            /// <returns>the hash code</returns>
            public int GetHashCode(object obj)
            {
                return RuntimeHelpers.GetHashCode(obj);
            }
        }
    }
}
