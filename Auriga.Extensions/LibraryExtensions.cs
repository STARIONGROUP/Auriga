// ------------------------------------------------------------------------------------------------
// <copyright file="LibraryExtensions.cs" company="Starion Group S.A.">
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
    using Auriga.Model.Capellamodeller;
    using Auriga.Model.Cs;
    using Auriga.Model.Libraries;

    /// <summary>
    /// Questions about the libraries a project uses, and about the engineering levels of a library that belong to
    /// a level of the project.
    /// </summary>
    public static class LibraryExtensions
    {
        /// <summary>
        /// The number of engineering levels that can be above another one: operational analysis, system
        /// analysis, logical architecture and physical architecture.
        /// </summary>
        private const int LevelsAbove = 4;

        /// <summary>
        /// The libraries the model of an element can take elements from: those the model refers to, and
        /// those these libraries refer to in turn. A library that is not loaded is left out, and so is the
        /// model itself.
        /// </summary>
        /// <param name="element">the element</param>
        /// <returns>the libraries, each once, the nearest first</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="element"/> is <c>null</c></exception>
        public static IReadOnlyList<IProject> QueryReferencedLibraries(this IAurigaElement element)
        {
            Guard.NotNull(element, nameof(element));

            var libraries = new List<IProject>();
            var model = QueryModel(element);

            if (model == null)
            {
                return libraries;
            }

            var pending = new Queue<IProject>();
            pending.Enqueue(model);

            while (pending.Count > 0)
            {
                foreach (var library in QueryDirectLibraries(pending.Dequeue()))
                {
                    if (!ReferenceEquals(library, model) && !libraries.Contains(library))
                    {
                        libraries.Add(library);
                        pending.Enqueue(library);
                    }
                }
            }

            return libraries;
        }

        /// <summary>
        /// The architecture of a library that stands for an architecture of another model: the one of the
        /// same engineering level or, when the library has none of that level, the one of the nearest level
        /// above it that the library has.
        /// </summary>
        /// <param name="library">the library</param>
        /// <param name="architecture">the architecture of the other model</param>
        /// <returns>the architecture of the library, or <c>null</c> when it has none at that level or above</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="library"/> or <paramref name="architecture"/> is <c>null</c></exception>
        public static IBlockArchitecture? QueryCorrespondingArchitecture(this IProject library, IBlockArchitecture architecture)
        {
            Guard.NotNull(library, nameof(library));
            Guard.NotNull(architecture, nameof(architecture));

            var rank = architecture.QueryLevelRank();

            return QueryArchitectures(library.OwnedModelRoots.OfType<ISystemEngineering>().FirstOrDefault())
                .Where(candidate => candidate.QueryLevelRank() <= rank)
                .OrderByDescending(candidate => candidate.QueryLevelRank())
                .FirstOrDefault();
        }

        /// <summary>
        /// For each library the model of an element can take elements from, the architecture that stands
        /// for the architecture the element is in.
        /// </summary>
        /// <param name="element">the element</param>
        /// <returns>
        /// the architectures, in the order of <see cref="QueryReferencedLibraries" />, with <c>null</c> for
        /// a library that has no such architecture; none when the model refers to no library; <c>null</c>
        /// when the model refers to a library and the element is in no architecture, for which Capella
        /// fails
        /// </returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="element"/> is <c>null</c></exception>
        public static IReadOnlyList<IBlockArchitecture?>? QueryCorrespondingArchitectures(this IAurigaElement element)
        {
            Guard.NotNull(element, nameof(element));

            var libraries = element.QueryReferencedLibraries();

            if (libraries.Count == 0)
            {
                return new List<IBlockArchitecture?>();
            }

            var architecture = element.QueryBlockArchitecture();

            return architecture == null ? null : libraries.Select(library => library.QueryCorrespondingArchitecture(architecture)).ToList();
        }

        /// <summary>
        /// The architectures of the libraries from which Capella offers everything to an element: in each
        /// library the architecture that stands for the one the element is in, and the architectures of the
        /// levels above it. Capella asks the same of each library for its own libraries in turn.
        /// </summary>
        /// <param name="element">the element</param>
        /// <returns>
        /// the architectures; none when the model refers to no library; <c>null</c> when Capella fails or
        /// never ends, which it does when the element is in no architecture, when a library has no
        /// architecture at the level asked for or above, and when libraries refer to each other in a circle
        /// </returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="element"/> is <c>null</c></exception>
        public static IReadOnlyList<IBlockArchitecture>? QueryLibraryArchitecturesAndLevelsAbove(this IAurigaElement element)
        {
            Guard.NotNull(element, nameof(element));

            var result = new List<IBlockArchitecture>();

            return Collect(element, new List<IAurigaElement>(), result) ? result.Distinct().ToList() : null;
        }

        /// <summary>
        /// An architecture and the architectures it realizes, directly or through other architectures
        /// (<c>allocatedArchitectures</c>).
        /// </summary>
        /// <param name="architecture">the architecture</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the architectures, each once, the given one first</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="architecture"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IReadOnlyList<IBlockArchitecture> QuerySelfAndAllocatedArchitectures(this IBlockArchitecture architecture, IModelIndex index)
        {
            Guard.NotNull(architecture, nameof(architecture));
            Guard.NotNull(index, nameof(index));

            var found = new List<IBlockArchitecture> { architecture };

            for (var position = 0; position < found.Count; position++)
            {
                found.AddRange(found[position].QueryAllocatedArchitectures(index).Where(allocated => !found.Contains(allocated)).Distinct().ToList());
            }

            return found;
        }

        /// <summary>
        /// An architecture and the architectures of the levels above it in the same system engineering.
        /// </summary>
        /// <param name="architecture">the architecture</param>
        /// <returns>the architectures, the given one first</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="architecture"/> is <c>null</c></exception>
        public static IEnumerable<IBlockArchitecture> QuerySelfAndLevelsAbove(this IBlockArchitecture architecture)
        {
            Guard.NotNull(architecture, nameof(architecture));

            return QuerySelfAndLevelsAboveIterator(architecture);
        }

        /// <summary>
        /// An architecture and the architectures of the levels above it in the same system engineering.
        /// </summary>
        /// <param name="architecture">the architecture</param>
        /// <returns>the architectures, the given one first</returns>
        private static IEnumerable<IBlockArchitecture> QuerySelfAndLevelsAboveIterator(IBlockArchitecture architecture)
        {
            yield return architecture;

            var architectures = QueryArchitectures(architecture.QuerySystemEngineering()).ToList();

            for (var rank = 0; rank < LevelsAbove; rank++)
            {
                var level = architectures.FirstOrDefault(candidate => candidate.QueryLevelRank() == rank);

                if (ReferenceEquals(level, architecture))
                {
                    yield break;
                }

                if (level != null)
                {
                    yield return level;
                }
            }
        }

        /// <summary>
        /// Gathers the architectures of the libraries for an element, and for each of them those of the
        /// libraries of its own model.
        /// </summary>
        /// <param name="element">the element</param>
        /// <param name="path">the architectures that are being looked at, from the first one asked</param>
        /// <param name="result">the list the architectures are added to</param>
        /// <returns>whether Capella comes to an answer</returns>
        private static bool Collect(IAurigaElement element, List<IAurigaElement> path, List<IBlockArchitecture> result)
        {
            var corresponding = element.QueryCorrespondingArchitectures();

            if (corresponding == null)
            {
                return false;
            }

            foreach (var architecture in corresponding)
            {
                if (architecture == null || path.Contains(architecture))
                {
                    return false;
                }

                result.AddRange(architecture.QuerySelfAndLevelsAbove());
                path.Add(architecture);

                if (!Collect(architecture, path, result))
                {
                    return false;
                }

                path.RemoveAt(path.Count - 1);
            }

            return true;
        }

        /// <summary>
        /// The model an element is in: the project or library at the top of what contains it.
        /// </summary>
        /// <param name="element">the element</param>
        /// <returns>the model, or <c>null</c> when the element is in none</returns>
        private static IProject? QueryModel(IAurigaElement element)
        {
            return element.QuerySelfAndAncestors().OfType<IProject>().LastOrDefault();
        }

        /// <summary>
        /// The libraries a model refers to itself, read from the first model information it has.
        /// </summary>
        /// <param name="model">the model</param>
        /// <returns>the libraries that are loaded</returns>
        private static IEnumerable<IProject> QueryDirectLibraries(IProject model)
        {
            var information = model.OwnedExtensions.OfType<IModelInformation>().FirstOrDefault();

            if (information == null)
            {
                return Enumerable.Empty<IProject>();
            }

            return information.OwnedReferences
                .Select(reference => reference.Library == null ? null : QueryModel(reference.Library))
                .OfType<IProject>()
                .ToList();
        }

        /// <summary>
        /// The architectures of a system engineering.
        /// </summary>
        /// <param name="engineering">the system engineering, which may be absent</param>
        /// <returns>the architectures, in the order of the model</returns>
        private static IEnumerable<IBlockArchitecture> QueryArchitectures(ISystemEngineering? engineering)
        {
            return engineering?.OwnedArchitectures.OfType<IBlockArchitecture>() ?? Enumerable.Empty<IBlockArchitecture>();
        }
    }
}
