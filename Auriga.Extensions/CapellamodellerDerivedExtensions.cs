// ------------------------------------------------------------------------------------------------
// <copyright file="CapellamodellerDerivedExtensions.cs" company="Starion Group S.A.">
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

    using Auriga.Model.Capellamodeller;
    using Auriga.Model.Ctx;
    using Auriga.Model.Epbs;
    using Auriga.Model.La;
    using Auriga.Model.Oa;
    using Auriga.Model.Pa;
    using Auriga.Model.Sharedmodel;

    /// <summary>
    /// Calculates the derived features of the package <c>capellamodeller</c>. The generated properties for
    /// them are always empty, because Auriga holds a model as it is stored; these queries give what Capella
    /// shows for them.
    /// </summary>
    /// <remarks>
    /// There is one query for each derived feature, named <c>Query</c> and the name of the feature, on the
    /// interface that declares the feature. Each of them picks the architectures of one kind from those the
    /// system engineering owns, in the order in which it owns them.
    /// </remarks>
    public static class CapellamodellerDerivedExtensions
    {
        /// <summary>
        /// The operational analyses of a system engineering
        /// (<c>SystemEngineering.containedOperationalAnalysis</c>).
        /// </summary>
        /// <param name="engineering">the system engineering</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the operational analyses</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="engineering"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IOperationalAnalysis> QueryContainedOperationalAnalysis(this ISystemEngineering engineering, IModelIndex index)
        {
            Guard.NotNull(engineering, nameof(engineering));
            Guard.NotNull(index, nameof(index));

            return engineering.OwnedArchitectures.OfType<IOperationalAnalysis>();
        }

        /// <summary>
        /// The system analyses of a system engineering (<c>SystemEngineering.containedSystemAnalysis</c>).
        /// </summary>
        /// <param name="engineering">the system engineering</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the system analyses</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="engineering"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<ISystemAnalysis> QueryContainedSystemAnalysis(this ISystemEngineering engineering, IModelIndex index)
        {
            Guard.NotNull(engineering, nameof(engineering));
            Guard.NotNull(index, nameof(index));

            return engineering.OwnedArchitectures.OfType<ISystemAnalysis>();
        }

        /// <summary>
        /// The logical architectures of a system engineering
        /// (<c>SystemEngineering.containedLogicalArchitectures</c>).
        /// </summary>
        /// <param name="engineering">the system engineering</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the logical architectures</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="engineering"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<ILogicalArchitecture> QueryContainedLogicalArchitectures(this ISystemEngineering engineering, IModelIndex index)
        {
            Guard.NotNull(engineering, nameof(engineering));
            Guard.NotNull(index, nameof(index));

            return engineering.OwnedArchitectures.OfType<ILogicalArchitecture>();
        }

        /// <summary>
        /// The physical architectures of a system engineering
        /// (<c>SystemEngineering.containedPhysicalArchitectures</c>).
        /// </summary>
        /// <param name="engineering">the system engineering</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the physical architectures</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="engineering"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IPhysicalArchitecture> QueryContainedPhysicalArchitectures(this ISystemEngineering engineering, IModelIndex index)
        {
            Guard.NotNull(engineering, nameof(engineering));
            Guard.NotNull(index, nameof(index));

            return engineering.OwnedArchitectures.OfType<IPhysicalArchitecture>();
        }

        /// <summary>
        /// The EPBS architectures of a system engineering
        /// (<c>SystemEngineering.containedEPBSArchitectures</c>).
        /// </summary>
        /// <param name="engineering">the system engineering</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the EPBS architectures</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="engineering"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<IEPBSArchitecture> QueryContainedEPBSArchitectures(this ISystemEngineering engineering, IModelIndex index)
        {
            Guard.NotNull(engineering, nameof(engineering));
            Guard.NotNull(index, nameof(index));

            return engineering.OwnedArchitectures.OfType<IEPBSArchitecture>();
        }

        /// <summary>
        /// The shared packages of a system engineering (<c>SystemEngineering.containedSharedPkgs</c>).
        /// </summary>
        /// <remarks>
        /// Capella looks for them among the architectures the system engineering owns. A shared package of
        /// the metamodel is not an architecture, so for a model of Capella this is empty.
        /// </remarks>
        /// <param name="engineering">the system engineering</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the shared packages</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="engineering"/> or <paramref name="index"/> is <c>null</c></exception>
        public static IEnumerable<ISharedPkg> QueryContainedSharedPkgs(this ISystemEngineering engineering, IModelIndex index)
        {
            Guard.NotNull(engineering, nameof(engineering));
            Guard.NotNull(index, nameof(index));

            return engineering.OwnedArchitectures.OfType<ISharedPkg>();
        }
    }
}
