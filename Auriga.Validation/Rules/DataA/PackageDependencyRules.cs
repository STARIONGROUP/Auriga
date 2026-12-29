// ------------------------------------------------------------------------------------------------
// <copyright file="PackageDependencyRules.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Rules.DataA
{
    using System.Collections.Generic;
    using System.Linq;

    using Auriga.Core;
    using Auriga.Extensions;
    using Auriga.Model.Capellacore;
    using Auriga.Model.Capellamodeller;
    using Auriga.Model.Cs;
    using Auriga.Model.Information;
    using Auriga.Validation.Rules.Common;

    /// <summary>
    /// The check of the category <c>design/well-formedness/data</c> for the dependencies between the packages
    /// of data and of interfaces.
    /// </summary>
    /// <remarks>
    /// Capella offers this rule to a model, to an architecture and to a package. It checks at the first of
    /// those it meets, reports there, and skips the ones below it. So a validation of a whole model reports
    /// on the model, and a validation of one architecture or one package reports on that.
    /// </remarks>
    public sealed class PackageDependencyRules : RuleChecker
    {
        /// <summary>
        /// DWF_D_25: the packages of data and of interfaces of a model do not depend on each other in a
        /// cycle. Each group of packages that do is reported once, on the model.
        /// </summary>
        /// <param name="element">the model</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_D_25")]
        public IEnumerable<Violation> CheckPackagesOfModelHaveNoCycle(ISystemEngineering element, IValidationContext context)
        {
            var packages = element.OwnedArchitectures.OfType<IBlockArchitecture>().SelectMany(QueryPackages).ToList();

            return ReportCycles(element, packages, context.Index);
        }

        /// <summary>
        /// DWF_D_25: the packages of data and of interfaces of an architecture do not depend on each other
        /// in a cycle. An architecture of a model that is validated itself is checked with that model.
        /// </summary>
        /// <param name="element">the architecture</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_D_25")]
        public IEnumerable<Violation> CheckPackagesOfArchitectureHaveNoCycle(IBlockArchitecture element, IValidationContext context)
        {
            if (IsCheckedAbove(element, context))
            {
                return Enumerable.Empty<Violation>();
            }

            return ReportCycles(element, QueryPackages(element).ToList(), context.Index);
        }

        /// <summary>
        /// DWF_D_25: when a package of data or of interfaces is validated without the architecture or the
        /// model it is in, the packages of its architecture do not depend on each other in a cycle. The
        /// cycles are reported on the package.
        /// </summary>
        /// <param name="element">the package</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_D_25")]
        public IEnumerable<Violation> CheckPackagesAroundPackageHaveNoCycle(IAbstractDependenciesPkg element, IValidationContext context)
        {
            if (IsCheckedAbove(element, context))
            {
                return Enumerable.Empty<Violation>();
            }

            var architecture = element.QueryFirstContainer<IBlockArchitecture>();

            return architecture == null
                ? Enumerable.Empty<Violation>()
                : ReportCycles(element, QueryPackages(architecture).ToList(), context.Index);
        }

        /// <summary>
        /// Tells whether the rule is checked at an element above this one: a model, an architecture or a
        /// package that holds it and is validated too.
        /// </summary>
        /// <param name="element">the element</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>whether an element above it carries the check</returns>
        private static bool IsCheckedAbove(IAurigaElement element, IValidationContext context)
        {
            var above = new List<IAurigaElement>();

            for (var container = element.Container; container != null; container = container.Container)
            {
                above.Add(container);
            }

            // What is validated is a root or lies inside one; the nearest root above decides how far up that goes.
            var top = above.FindLastIndex(container => context.Roots.Any(root => ReferenceEquals(root, container)));

            return above.Take(top + 1).Any(container => container is ISystemEngineering || container is IBlockArchitecture || container is IAbstractDependenciesPkg);
        }

        /// <summary>
        /// The packages of data and of interfaces in an architecture, at any depth.
        /// </summary>
        /// <param name="architecture">the architecture</param>
        /// <returns>the packages</returns>
        private static IEnumerable<IAbstractDependenciesPkg> QueryPackages(IBlockArchitecture architecture)
        {
            return architecture.QueryAllContainedElements().Where(element => element is IDataPkg || element is IInterfacePkg).Cast<IAbstractDependenciesPkg>();
        }

        /// <summary>
        /// Reports the groups of packages that depend on each other in a cycle. The packages that the given
        /// ones depend on are followed as well, also outside the model.
        /// </summary>
        /// <param name="element">the element the cycles are reported on</param>
        /// <param name="packages">the packages to start from</param>
        /// <param name="index">the index of the model</param>
        /// <returns>one violation for each group</returns>
        private static IEnumerable<Violation> ReportCycles(IAurigaElement element, List<IAbstractDependenciesPkg> packages, IModelIndex index)
        {
            var graph = new Dictionary<IAbstractDependenciesPkg, List<IAbstractDependenciesPkg>>();

            for (var position = 0; position < packages.Count; position++)
            {
                var package = packages[position];

                if (graph.ContainsKey(package))
                {
                    continue;
                }

                var dependencies = DataAHelpers.QueryPackageDependencies(package, index).ToList();

                graph[package] = dependencies;
                packages.AddRange(dependencies.Where(dependency => !graph.ContainsKey(dependency)));
            }

            foreach (var cycle in CycleFinder.FindCycles(packages, package => graph.TryGetValue(package, out var edges) ? edges : Enumerable.Empty<IAbstractDependenciesPkg>()))
            {
                var members = cycle.OrderBy(packages.IndexOf).ToList();

                yield return Violation(element, $"These packages depend on each other in a cycle: {string.Join(", ", members.Select(member => member.Describe()))}.", members.Cast<IAurigaElement>().ToArray());
            }
        }
    }
}
