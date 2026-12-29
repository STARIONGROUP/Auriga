// ------------------------------------------------------------------------------------------------
// <copyright file="ClassifierRules.cs" company="Starion Group S.A.">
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
    using Auriga.Model.Information;
    using Auriga.Validation.Rules.Common;

    /// <summary>
    /// The checks of the category <c>design/well-formedness/data</c> for classes, their properties and
    /// collections: types, generalizations and the cycles between the classes of a package.
    /// </summary>
    public sealed class ClassifierRules : RuleChecker
    {
        /// <summary>
        /// DWF_D_06: a property that is not the end of an association has a primitive type, unless the class
        /// or collection that owns the property is primitive itself.
        /// </summary>
        /// <param name="element">the property</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_D_06")]
        public IEnumerable<Violation> CheckPropertyTypeIsPrimitive(IProperty element, IValidationContext context)
        {
            if (DataAHelpers.IsPrimitive(element.Container) || element.Container is IAssociation || element.QueryAssociation(context.Index) != null)
            {
                yield break;
            }

            var type = element.AbstractType;

            if ((type is IClass || type is ICollection) && !DataAHelpers.IsPrimitive(type))
            {
                yield return Violation(element, $"{element.Describe()} is not the end of an association, but its type {type.Describe()} is not primitive.", type);
            }

            var end = element.QueryTypeEnd();

            // of a class or collection in a file that is not loaded, Capella reads that it is not primitive
            if (end.IsUnloaded && (end.Is<IClass>() || end.Is<ICollection>()))
            {
                yield return Violation(element, $"{element.Describe()} is not the end of an association, but its type is {end.Describe()}, which is not read as primitive.");
            }
        }

        /// <summary>
        /// DWF_D_12: a property of a class has a type. A type in a file that is not loaded is a type.
        /// </summary>
        /// <param name="element">the property</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_D_12")]
        public IEnumerable<Violation> CheckPropertyHasType(IProperty element, IValidationContext context)
        {
            if (element.Container is IClass && element.QueryType(context.Index) == null && !element.QueryTypeEnd().Is<IType>())
            {
                yield return Violation(element, $"{element.Describe()} has no type.");
            }
        }

        /// <summary>
        /// DWF_D_15: a class does not specialize itself.
        /// </summary>
        /// <param name="element">the class</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_D_15")]
        public IEnumerable<Violation> CheckClassDoesNotSpecializeItself(IClass element, IValidationContext context)
        {
            if (element.QuerySuper(context.Index).Any(super => ReferenceEquals(super, element)))
            {
                yield return Violation(element, $"{element.Describe()} specializes itself.");
            }
        }

        /// <summary>
        /// DWF_D_16: the classes of a package do not depend on each other in a cycle, through the types of
        /// their properties and parameters or through generalization. Only the classes the package owns
        /// itself and what they use in that same package count.
        /// </summary>
        /// <param name="element">the package</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_D_16")]
        public IEnumerable<Violation> CheckClassesOfPackageHaveNoCycle(IDataPkg element, IValidationContext context)
        {
            var graph = new Dictionary<IAurigaElement, List<IAurigaElement>>();

            foreach (var owned in element.OwnedClasses.Where(owned => owned != null))
            {
                var dependencies = owned.QueryClassDependencies(context.Index)
                    .Where(dependency => ReferenceEquals(DataAHelpers.QueryDependenciesPkg(dependency), element))
                    .Distinct()
                    .ToList();

                if (dependencies.Count > 0)
                {
                    graph[owned] = dependencies;
                }
            }

            var cycles = CycleFinder.FindCycles(graph.Keys.ToList(), node => graph.TryGetValue(node, out var edges) ? edges : Enumerable.Empty<IGeneralizableElement>());

            if (cycles.Count > 0)
            {
                var classes = cycles.SelectMany(cycle => cycle).ToArray();

                yield return Violation(element, $"{element.Describe()} has {cycles.Count} group(s) of classes that depend on each other in a cycle: {string.Join("; ", cycles.Select(cycle => string.Join(", ", cycle.Select(member => member.Describe()))))}.", classes);
            }
        }

        /// <summary>
        /// DWF_D_18: a collection has a type. A type in a file that is not loaded is a type.
        /// </summary>
        /// <param name="element">the collection</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_D_18")]
        public IEnumerable<Violation> CheckCollectionHasType(ICollection element, IValidationContext context)
        {
            if (element.QueryEnd(nameof(ICollection.Type), element.Type).IsAbsent)
            {
                yield return Violation(element, $"{element.Describe()} has no type.");
            }
        }

        /// <summary>
        /// DWF_D_19: an element specializes at most one other element. Capella has a preference that allows
        /// multiple inheritance; this check applies the default of that preference, which does not allow it.
        /// An element in a file that is not loaded counts as a specialized element.
        /// </summary>
        /// <param name="element">the element that can specialize another one, such as a class or a component</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_D_19")]
        public IEnumerable<Violation> CheckSingleInheritance(IGeneralizableElement element, IValidationContext context)
        {
            if (context.Settings.AllowMultipleInheritance)
            {
                yield break;
            }

            var supers = element.QuerySuperGeneralizations(context.Index)
                .Select(generalization => generalization.QueryEnd(nameof(IGeneralization.Super), generalization.Super))
                .Where(super => !super.IsAbsent)
                .ToList();

            if (supers.Count > 1)
            {
                yield return Violation(element, $"{element.Describe()} specializes more than one element: {string.Join(", ", supers.Select(end => end.Describe()))}.", DataAHelpers.QueryLoaded(supers.ToArray()));
            }
        }
    }
}
