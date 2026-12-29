// ------------------------------------------------------------------------------------------------
// <copyright file="PartExtensions.cs" company="Starion Group S.A.">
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
    using Auriga.Model.Capellamodeller;
    using Auriga.Model.Cs;
    using Auriga.Model.Ctx;
    using Auriga.Model.Epbs;
    using Auriga.Model.Fa;
    using Auriga.Model.Information;
    using Auriga.Model.La;
    using Auriga.Model.Modellingcore;
    using Auriga.Model.Oa;
    using Auriga.Model.Pa.Deployment;
    using Auriga.Model.Pa;

    /// <summary>
    /// Query extensions for <see cref="IPart"/>, a use of a component inside another component.
    /// </summary>
    public static class PartExtensions
    {
        /// <summary>
        /// The parts a part is deployed on, through the deployment links between parts.
        /// </summary>
        /// <param name="part">the part</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the elements the part is deployed on</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="part"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IDeploymentTarget> QueryDeployingElements(this IPart part, IModelIndex index)
        {
            Guard.NotNull(part, nameof(part));
            Guard.NotNull(index, nameof(index));

            return part.QueryDeployingLinks(index).OfType<IPartDeploymentLink>().Select(link => link.Location).Where(location => location != null);
        }

        /// <summary>
        /// The physical links of a part: those of the physical ports of its component, and those with an end
        /// that names the part.
        /// </summary>
        /// <param name="part">the part</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the physical links, each once</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="part"/> or <paramref name="index"/> is <c>null</c></exception>
        public static HashSet<IPhysicalLink> QueryRelatedPhysicalLinks(this IPart part, IModelIndex index)
        {
            Guard.NotNull(part, nameof(part));
            Guard.NotNull(index, nameof(index));

            var links = new HashSet<IPhysicalLink>();

            if (part.AbstractType is IComponent component)
            {
                links.UnionWith(component.QueryContainedPhysicalPorts(index).SelectMany(port => port.QueryInvolvedLinks(index)));
            }

            links.UnionWith(index.QueryReferencers<IPhysicalLinkEnd>(part, nameof(IPhysicalLinkEnd.Part)).SelectMany(end => end.QueryInvolvedLinks(index)));

            return links;
        }

        /// <summary>
        /// Tells whether a component can be the type of a part, seen from where the part is: in the
        /// operational analysis every other entity, elsewhere a component that is defined in the architecture
        /// or in a component that contains the part, and that does not contain the part itself. A component
        /// of a library the model of the part refers to can be the type as well, when the library offers it
        /// to the engineering level of the part.
        /// </summary>
        /// <param name="part">the part</param>
        /// <param name="type">the component that types the part</param>
        /// <param name="index">the index of the model</param>
        /// <returns>
        /// whether the part can reach the component, or <c>null</c> when Capella cannot tell and reports
        /// nothing
        /// </returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="part"/>, <paramref name="type"/> or <paramref name="index"/> is <c>null</c></exception>
        public static bool? CanBeTypedBy(this IPart part, IComponent type, IModelIndex index)
        {
            Guard.NotNull(part, nameof(part));
            Guard.NotNull(type, nameof(type));
            Guard.NotNull(index, nameof(index));

            var offered = IsOfferedByLibraries(part, type, index);

            if (offered != false)
            {
                return offered;
            }

            var architecture = part.QueryBlockArchitecture();

            if (architecture is IOperationalAnalysis)
            {
                return type is IEntity && ReferenceEquals(type.QueryBlockArchitecture(), architecture) && !ReferenceEquals(type, part.Container);
            }

            var containers = part.QuerySelfAndAncestors().Skip(1).ToList();

            return !containers.Contains(type) && QueryDefinitionScopes(type).Any(containers.Contains);
        }

        /// <summary>
        /// What a part sits in directly: the parts it is deployed on, and the parts that stand for the nearest
        /// component that holds it.
        /// </summary>
        /// <param name="part">the part</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the parts one step above the part</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="part"/> or <paramref name="index"/> is <c>null</c></exception>
        public static List<IPart> QueryPartsDirectlyAbove(this IPart part, IModelIndex index)
        {
            Guard.NotNull(part, nameof(part));
            Guard.NotNull(index, nameof(index));

            var above = part.QueryDeployingElements(index).OfType<IPart>().ToList();
            var parent = part.QueryFirstContainer<IComponent>();

            if (parent != null)
            {
                above.AddRange(parent.QueryRepresentingParts(index));
            }

            return above;
        }

        /// <summary>
        /// Tells whether the libraries the model of a part refers to offer a component as the type of the
        /// part. A library offers the components of the architecture that stands for the one the part is in,
        /// and of the architectures that one realizes: those in the package of components of the
        /// architecture, in its packages, in those components and in the parts of those components. A
        /// component that a part directly in a package of the architecture holds as its type is not offered.
        /// </summary>
        /// <param name="part">the part</param>
        /// <param name="type">the component</param>
        /// <param name="index">the index of the model</param>
        /// <returns>
        /// whether a library offers the component, or <c>null</c> when the model refers to a library and the
        /// part is in no architecture, for which Capella fails
        /// </returns>
        private static bool? IsOfferedByLibraries(IPart part, IComponent type, IModelIndex index)
        {
            var corresponding = part.QueryCorrespondingArchitectures();

            if (corresponding == null)
            {
                return null;
            }

            var architectureOfType = QueryArchitectureThatDefines(type);

            return architectureOfType != null
                   && corresponding.OfType<IBlockArchitecture>().Any(architecture => architecture.QuerySelfAndAllocatedArchitectures(index).Contains(architectureOfType));
        }

        /// <summary>
        /// The architecture from whose package of components a component is found by going down through
        /// packages, components and the parts of components.
        /// </summary>
        /// <param name="type">the component</param>
        /// <returns>
        /// the architecture, or <c>null</c> when the component is in none or is under a part that sits in a
        /// package outside every component
        /// </returns>
        private static IBlockArchitecture? QueryArchitectureThatDefines(IComponent type)
        {
            var underPartOfPackage = false;

            foreach (var ancestor in type.QuerySelfAndAncestors().Skip(1))
            {
                switch (ancestor)
                {
                    case IPart:
                        underPartOfPackage = true;
                        break;
                    case IComponent:
                        underPartOfPackage = false;
                        break;
                    case IBlockArchitecture architecture:
                        return underPartOfPackage ? null : architecture;
                }
            }

            return null;
        }

        /// <summary>
        /// The elements from where a component can be picked as the type of a part: the component or the
        /// architecture it is defined in, directly or in packages. A component that a part owns as its type
        /// counts as defined in the component that holds that part.
        /// </summary>
        /// <param name="type">the component</param>
        /// <returns>the components and the architecture</returns>
        private static IEnumerable<IAurigaElement> QueryDefinitionScopes(IComponent type)
        {
            IAurigaElement? current = type;

            while (current != null)
            {
                var ownedByPart = current.Container is IPart;
                var scope = ownedByPart ? current.Container!.Container : current.Container;

                while (scope is IComponentPkg)
                {
                    scope = scope.Container;
                }

                if (scope is IComponent)
                {
                    yield return scope;
                    current = scope.Container is IPart ? scope : null;
                }
                else
                {
                    if (scope is IBlockArchitecture && !ownedByPart)
                    {
                        yield return scope;
                    }

                    current = null;
                }
            }
        }
    }
}
