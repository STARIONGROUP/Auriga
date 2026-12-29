// ------------------------------------------------------------------------------------------------
// <copyright file="LevelExtensions.cs" company="Starion Group S.A.">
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
    using Auriga.Model.Capellacommon;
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
    /// Questions about the engineering levels of a model, which are the operational analysis, the system analysis,
    /// the logical, the physical and the EPBS architecture: the level an element is in, and the levels around it.
    /// </summary>
    public static class LevelExtensions
    {
        /// <summary>
        /// The physical architecture of the system engineering an element is in: the first one, wherever the
        /// element is in that engineering.
        /// </summary>
        /// <param name="element">the element</param>
        /// <returns>the physical architecture, or <c>null</c></returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="element"/> is <c>null</c></exception>
        public static IPhysicalArchitecture? QueryPhysicalArchitectureOfEngineering(this IAurigaElement element)
        {
            Guard.NotNull(element, nameof(element));

            return element.QuerySelfAndAncestors()
                .OfType<ISystemEngineering>()
                .FirstOrDefault()?
                .OwnedArchitectures
                .OfType<IPhysicalArchitecture>()
                .FirstOrDefault();
        }

        /// <summary>
        /// Tells whether an element is in the logical architecture, the physical architecture or the EPBS.
        /// </summary>
        /// <param name="element">the element</param>
        /// <returns>whether one of those architectures contains the element</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="element"/> is <c>null</c></exception>
        public static bool IsInDesignArchitecture(this IAurigaElement element)
        {
            Guard.NotNull(element, nameof(element));

            return element.IsInside<ILogicalArchitecture>()
                   || element.IsInside<IPhysicalArchitecture>()
                   || element.IsInside<IEPBSArchitecture>();
        }

        /// <summary>
        /// The architecture an element is in, followed by the architectures of the levels above it in the
        /// same system engineering.
        /// </summary>
        /// <param name="element">the element, or <c>null</c></param>
        /// <returns>the architectures; none when the element is in no architecture</returns>
        public static IReadOnlyList<IBlockArchitecture> QueryArchitectureAndLevelsAbove(this IAurigaElement? element)
        {
            return element?.QueryBlockArchitecture()?.QuerySelfAndLevelsAbove().ToList() ?? new List<IBlockArchitecture>();
        }

        /// <summary>
        /// Tells whether an element belongs to the operational analysis: it is the operational analysis, or
        /// it is inside the operational analysis or inside a package of operational activities.
        /// </summary>
        /// <param name="element">the element</param>
        /// <returns>whether the element belongs to the operational analysis</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="element"/> is <c>null</c></exception>
        public static bool IsInOperationalLevel(this IAurigaElement element)
        {
            Guard.NotNull(element, nameof(element));

            return element is IOperationalAnalysis
                   || element.QuerySelfAndAncestors().Skip(1).Any(ancestor => ancestor is IOperationalAnalysis || ancestor is IOperationalActivityPkg);
        }

        /// <summary>
        /// Tells whether an element belongs to the system analysis: it is the system analysis or is inside
        /// it.
        /// </summary>
        /// <param name="element">the element</param>
        /// <returns>whether the element belongs to the system analysis</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="element"/> is <c>null</c></exception>
        public static bool IsInSystemLevel(this IAurigaElement element)
        {
            Guard.NotNull(element, nameof(element));

            return element.QuerySelfAndAncestors().Any(ancestor => ancestor is ISystemAnalysis);
        }

        /// <summary>
        /// Tells whether an element belongs to the logical architecture: the element or one of its
        /// containers is a logical architecture, a package of logical architectures or a logical component.
        /// </summary>
        /// <param name="element">the element</param>
        /// <returns>whether the element belongs to the logical architecture</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="element"/> is <c>null</c></exception>
        public static bool IsInLogicalLevel(this IAurigaElement element)
        {
            Guard.NotNull(element, nameof(element));

            return element.QuerySelfAndAncestors().Any(ancestor => ancestor is ILogicalArchitecture || ancestor is ILogicalArchitecturePkg || ancestor is ILogicalComponent);
        }

        /// <summary>
        /// Tells whether an element belongs to the physical architecture: the element or one of its
        /// containers is a physical architecture, a package of physical architectures or a physical
        /// component.
        /// </summary>
        /// <param name="element">the element</param>
        /// <returns>whether the element belongs to the physical architecture</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="element"/> is <c>null</c></exception>
        public static bool IsInPhysicalLevel(this IAurigaElement element)
        {
            Guard.NotNull(element, nameof(element));

            return element.QuerySelfAndAncestors().Any(ancestor => ancestor is IPhysicalArchitecture || ancestor is IPhysicalArchitecturePkg || ancestor is IPhysicalComponent);
        }

        /// <summary>
        /// Tells whether an element belongs to the product breakdown (EPBS): the element or one of its
        /// containers is an EPBS architecture, a package of EPBS architectures or a configuration item.
        /// </summary>
        /// <param name="element">the element</param>
        /// <returns>whether the element belongs to the product breakdown</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="element"/> is <c>null</c></exception>
        public static bool IsInEpbsLevel(this IAurigaElement element)
        {
            Guard.NotNull(element, nameof(element));

            return element.QuerySelfAndAncestors().Any(ancestor => ancestor is IEPBSArchitecture || ancestor is IEPBSArchitecturePkg || ancestor is IConfigurationItem);
        }

        /// <summary>
        /// Tells whether an element is in the same engineering level as a reference element or in a level
        /// above it, where the operational analysis is the highest level and the product breakdown the
        /// lowest.
        /// </summary>
        /// <param name="candidate">the element that is tested</param>
        /// <param name="reference">the element whose level is the limit</param>
        /// <returns>
        /// whether the candidate is in the level of the reference or in a higher one; <c>false</c> when the
        /// reference is in no level
        /// </returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="candidate"/> or <paramref name="reference"/> is <c>null</c></exception>
        public static bool IsInSameOrHigherLevelThan(this IAurigaElement candidate, IAurigaElement reference)
        {
            Guard.NotNull(candidate, nameof(candidate));
            Guard.NotNull(reference, nameof(reference));

            if (reference.IsInOperationalLevel())
            {
                return candidate.IsInOperationalLevel();
            }

            if (reference.IsInSystemLevel())
            {
                return candidate.IsInOperationalLevel() || candidate.IsInSystemLevel();
            }

            if (reference.IsInLogicalLevel())
            {
                return !candidate.IsInPhysicalLevel() && !candidate.IsInEpbsLevel();
            }

            if (reference.IsInPhysicalLevel())
            {
                return !candidate.IsInEpbsLevel();
            }

            return reference.IsInEpbsLevel() && candidate.IsInEpbsLevel();
        }

        /// <summary>
        /// The position of an architecture in the order of the engineering levels.
        /// </summary>
        /// <param name="architecture">the architecture</param>
        /// <returns>
        /// 0 for the operational analysis, 1 for the system analysis, 2 for the logical architecture, 3 for
        /// the physical architecture and 4 for the product breakdown
        /// </returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="architecture"/> is <c>null</c></exception>
        public static int QueryLevelRank(this IBlockArchitecture architecture)
        {
            Guard.NotNull(architecture, nameof(architecture));

            return architecture switch
            {
                ISystemAnalysis => 1,
                ILogicalArchitecture => 2,
                IPhysicalArchitecture => 3,
                IEPBSArchitecture => 4,
                _ => 0,
            };
        }

        /// <summary>
        /// The system engineering an element is in.
        /// </summary>
        /// <param name="element">the element</param>
        /// <returns>the nearest system engineering that is the element or contains it, or <c>null</c></returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="element"/> is <c>null</c></exception>
        public static ISystemEngineering? QuerySystemEngineering(this IAurigaElement element)
        {
            Guard.NotNull(element, nameof(element));

            return element.QuerySelfAndAncestors().OfType<ISystemEngineering>().FirstOrDefault();
        }

        /// <summary>
        /// The architecture of a kind in a system engineering.
        /// </summary>
        /// <typeparam name="T">the kind of architecture</typeparam>
        /// <param name="engineering">the system engineering, which may be absent</param>
        /// <returns>the first architecture of the kind, or <c>null</c></returns>
        public static T? QueryArchitecture<T>(this ISystemEngineering? engineering)
            where T : class, IModellingArchitecture
        {
            return engineering?.OwnedArchitectures.OfType<T>().FirstOrDefault();
        }

        /// <summary>
        /// The architecture of the engineering level before that of an architecture: the first architecture
        /// it says it realizes, and otherwise the architecture of the level above in the same system
        /// engineering.
        /// </summary>
        /// <param name="architecture">the architecture, which may be absent</param>
        /// <param name="index">the index of the model</param>
        /// <returns>
        /// the previous architecture, or <c>null</c> when there is none, as for the operational analysis
        /// </returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="index"/> is <c>null</c></exception>
        public static IBlockArchitecture? QueryPreviousArchitecture(this IBlockArchitecture? architecture, IModelIndex index)
        {
            Guard.NotNull(index, nameof(index));

            if (architecture == null)
            {
                return null;
            }

            var engineering = architecture.QuerySystemEngineering();
            IEnumerable<IArchitectureAllocation> realizations;
            IBlockArchitecture? byKind;

            switch (architecture)
            {
                case ISystemAnalysis analysis:
                    realizations = analysis.QueryAllocatedOperationalAnalysisRealizations(index);
                    byKind = engineering.QueryArchitecture<IOperationalAnalysis>();
                    break;
                case ILogicalArchitecture logical:
                    realizations = logical.QueryAllocatedSystemAnalysisRealizations(index);
                    byKind = engineering.QueryArchitecture<ISystemAnalysis>();
                    break;
                case IPhysicalArchitecture physical:
                    realizations = physical.QueryAllocatedLogicalArchitectureRealizations(index);
                    byKind = engineering.QueryArchitecture<ILogicalArchitecture>();
                    break;
                case IEPBSArchitecture epbs:
                    realizations = epbs.QueryAllocatedPhysicalArchitectureRealizations(index);
                    byKind = engineering.QueryArchitecture<IPhysicalArchitecture>();
                    break;
                default:
                    return null;
            }

            return realizations.Select(realization => realization.QueryAllocatedArchitecture(index)).FirstOrDefault(allocated => allocated != null) ?? byKind;
        }

        /// <summary>
        /// The architecture (engineering level) an element is in.
        /// </summary>
        /// <param name="element">the element</param>
        /// <returns>the nearest architecture that is the element or contains it, or <c>null</c></returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="element"/> is <c>null</c></exception>
        public static IBlockArchitecture? QueryBlockArchitecture(this IAurigaElement element)
        {
            Guard.NotNull(element, nameof(element));

            foreach (var current in element.QuerySelfAndAncestors())
            {
                if (current is IBlockArchitecture architecture)
                {
                    return architecture;
                }
            }

            return null;
        }
    }
}
