// ------------------------------------------------------------------------------------------------
// <copyright file="EpbsDerivedExtensions.cs" company="Starion Group S.A.">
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

    using Auriga.Model.Cs;
    using Auriga.Model.Epbs;
    using Auriga.Model.La;
    using Auriga.Model.Pa;

    /// <summary>
    /// Calculates the derived features of the package <c>epbs</c> (end product breakdown structure). The
    /// generated properties for them are always empty, because Auriga holds a model as it is stored; these
    /// queries give what Capella shows for them.
    /// </summary>
    /// <remarks>
    /// There is one query for each derived feature, named <c>Query</c> and the name of the feature, on the
    /// interface that declares the feature. A feature with many values gives a sequence that is never
    /// <c>null</c>; a feature with one value gives <c>null</c> when there is none.
    /// </remarks>
    public static class EpbsDerivedExtensions
    {
        /// <summary>
        /// The physical artifacts that a configuration item realizes
        /// (<c>ConfigurationItem.allocatedPhysicalArtifacts</c>): the targets of the physical artifact
        /// realizations that leave it.
        /// </summary>
        /// <param name="item">the configuration item</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the physical artifacts</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="item"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IAbstractPhysicalArtifact> QueryAllocatedPhysicalArtifacts(this IConfigurationItem item, IModelIndex index)
        {
            Guard.NotNull(item, nameof(item));
            Guard.NotNull(index, nameof(index));

            return item.QueryOutgoingTraces(index)
                .OfType<IPhysicalArtifactRealization>()
                .Select(realization => realization.TargetElement)
                .OfType<IAbstractPhysicalArtifact>();
        }

        /// <summary>
        /// The realizations of a physical architecture that leave an EPBS architecture
        /// (<c>EPBSArchitecture.allocatedPhysicalArchitectureRealizations</c>).
        /// </summary>
        /// <param name="architecture">the EPBS architecture</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the realizations</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="architecture"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IPhysicalArchitectureRealization> QueryAllocatedPhysicalArchitectureRealizations(this IEPBSArchitecture architecture, IModelIndex index)
        {
            Guard.NotNull(architecture, nameof(architecture));
            Guard.NotNull(index, nameof(index));

            return architecture.QueryProvisionedArchitectureAllocations(index).OfType<IPhysicalArchitectureRealization>();
        }

        /// <summary>
        /// The physical architectures that an EPBS architecture realizes
        /// (<c>EPBSArchitecture.allocatedPhysicalArchitectures</c>): those among the architectures it
        /// allocates.
        /// </summary>
        /// <param name="architecture">the EPBS architecture</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the physical architectures</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="architecture"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IPhysicalArchitecture> QueryAllocatedPhysicalArchitectures(this IEPBSArchitecture architecture, IModelIndex index)
        {
            Guard.NotNull(architecture, nameof(architecture));
            Guard.NotNull(index, nameof(index));

            return architecture.QueryAllocatedArchitectures(index).OfType<IPhysicalArchitecture>();
        }

        /// <summary>
        /// The package of capability realizations of an EPBS architecture
        /// (<c>EPBSArchitecture.containedCapabilityRealizationPkg</c>): the capability package it owns.
        /// </summary>
        /// <param name="architecture">the EPBS architecture</param>
        /// <param name="index">the index of the model</param>
        /// <returns>
        /// the package, or <c>null</c> when the architecture owns no capability package or one of another kind
        /// </returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="architecture"/> or <paramref name="index"/> is <c>null</c></exception>
        public static ICapabilityRealizationPkg? QueryContainedCapabilityRealizationPkg(this IEPBSArchitecture architecture, IModelIndex index)
        {
            Guard.NotNull(architecture, nameof(architecture));
            Guard.NotNull(index, nameof(index));

            return architecture.OwnedAbstractCapabilityPkg as ICapabilityRealizationPkg;
        }

        /// <summary>
        /// The physical artifact that a realization realizes
        /// (<c>PhysicalArtifactRealization.realizedPhysicalArtifact</c>): its target.
        /// </summary>
        /// <param name="realization">the realization</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the physical artifact, or <c>null</c> when the target is not a physical artifact</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="realization"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IAbstractPhysicalArtifact? QueryRealizedPhysicalArtifact(this IPhysicalArtifactRealization realization, IModelIndex index)
        {
            Guard.NotNull(realization, nameof(realization));
            Guard.NotNull(index, nameof(index));

            return realization.TargetElement as IAbstractPhysicalArtifact;
        }

        /// <summary>
        /// The configuration item that a realization belongs to
        /// (<c>PhysicalArtifactRealization.realizingConfigurationItem</c>): its source.
        /// </summary>
        /// <param name="realization">the realization</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the configuration item, or <c>null</c> when the source is not a configuration item</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="realization"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IConfigurationItem? QueryRealizingConfigurationItem(this IPhysicalArtifactRealization realization, IModelIndex index)
        {
            Guard.NotNull(realization, nameof(realization));
            Guard.NotNull(index, nameof(index));

            return realization.SourceElement as IConfigurationItem;
        }
    }
}
