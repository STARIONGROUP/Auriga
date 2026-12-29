// ------------------------------------------------------------------------------------------------
// <copyright file="AssociationEndRules.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Rules.DataB
{
    using System.Collections.Generic;
    using System.Linq;

    using Auriga.Core;
    using Auriga.Extensions;
    using Auriga.Model.Capellacore;
    using Auriga.Model.Information;
    using Auriga.Validation.Rules.Common;
    using Auriga.Validation.Rules.DataA;

    /// <summary>
    /// The checks of the category <c>design/well-formedness/data</c> for associations and their ends: the key
    /// of the class an end leads to, the engineering level and the type of the ends, and the package an
    /// association is in.
    /// </summary>
    public sealed class AssociationEndRules : RuleChecker
    {
        /// <summary>
        /// DWF_D_38: the class at a navigable end of the kind association has a property that is part of
        /// its key, of its own or inherited.
        /// </summary>
        /// <param name="element">the property</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_D_38")]
        public IEnumerable<Violation> CheckTargetClassHasKey(IProperty element, IValidationContext context)
        {
            var association = DataBHelpers.QueryRegardingAssociation(element, context.Index);

            if (association == null || element.AggregationKindOrDefault() != AggregationKind.ASSOCIATION || !association.NavigableMembers.Contains(element))
            {
                yield break;
            }

            if (DataBHelpers.QueryTypeEnd(element).IsUnloadedOf<IClass>())
            {
                // Capella keeps an empty class for a class in a file that is not loaded, and that has no key
                yield return Violation(element, $"{element.Describe()} is a navigable end of {association.Describe()} of the kind association, but the class at that end is in a file that is not loaded, so that no property that is part of its key is known.", association);
            }

            if (!(element.AbstractType is IClass target))
            {
                yield break;
            }

            var classes = new List<IGeneralizableElement> { target };
            classes.AddRange(target.QueryAllSupers(context.Index));

            var hasKey = classes.OfType<IClassifier>()
                .SelectMany(classifier => classifier.OwnedFeatures.OfType<IProperty>())
                .Any(property => property.IsPartOfKey == true);

            if (!hasKey)
            {
                yield return Violation(element, $"{element.Describe()} is a navigable end of {association.Describe()} of the kind association, but {target.Describe()} has no property that is part of its key, of its own or inherited.", association, target);
            }
        }

        /// <summary>
        /// DWF_D_40: an association links no classifier of an engineering level below its own.
        /// </summary>
        /// <param name="element">the association</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_D_40")]
        public IEnumerable<Violation> CheckEndsAreNotAtLowerLevel(IAssociation element, IValidationContext context)
        {
            foreach (var classifier in DataBHelpers.QueryLinkedClassifiers(element, context.Index))
            {
                if (!classifier.IsInSameOrHigherLevelThan(element))
                {
                    yield return Violation(element, $"{element.Describe()} links {classifier.Describe()}, which is not at the engineering level of the association or at a level above it.", classifier);
                }
            }

            // Capella keeps an empty classifier, which is at no level, for one in a file that is not loaded;
            // below the logical and the physical level it only asks that a classifier is not at a lower level
            if (element.IsInLogicalLevel() || element.IsInPhysicalLevel())
            {
                yield break;
            }

            foreach (var member in element.QueryMembers().Where(HasUnloadedClassifier))
            {
                yield return Violation(element, $"{element.Describe()} links, at its end {member.Describe()}, a classifier in a file that is not loaded, which is not known to be at the engineering level of the association or at a level above it.", member);
            }
        }

        /// <summary>
        /// DWF_D_45: the ends of an association have a type. Of an association in one direction all ends are
        /// looked at, of one in both directions the navigable ends, and of one without a direction the ends
        /// it owns.
        /// </summary>
        /// <param name="element">the association</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_D_45")]
        public IEnumerable<Violation> CheckEndsHaveType(IAssociation element, IValidationContext context)
        {
            var navigable = QueryNavigableEnds(element);
            var owned = element.OwnedMembers.Select(member => new ReferenceEnd(member));
            IEnumerable<ReferenceEnd> ends;

            if (IsUnidirectional(element))
            {
                ends = navigable.Concat(owned);
            }
            else if (IsBidirectional(element))
            {
                ends = navigable;
            }
            else if (IsNondirectional(element))
            {
                ends = owned;
            }
            else
            {
                yield break;
            }

            foreach (var end in ends.ToList())
            {
                if (end.IsUnloaded)
                {
                    // Capella keeps an empty property, which has no type, for an end in a file that is not loaded
                    yield return Violation(element, $"A navigable end of {element.Describe()} is in a file that is not loaded, so that its type is not known.");
                }
                else if (end.Element is IProperty property && DataBHelpers.QueryTypeEnd(property).IsAbsent)
                {
                    yield return Violation(element, $"The end {property.Describe()} of {element.Describe()} has no type.", property);
                }
            }
        }

        /// <summary>
        /// DWF_D_46: an association is in the right package. An association in one direction is where the
        /// class it starts from is; one in both directions or without a direction is in the nearest element
        /// that holds the classifiers at both ends.
        /// </summary>
        /// <param name="element">the association</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_D_46")]
        public IEnumerable<Violation> CheckAssociationIsInRightPackage(IAssociation element, IValidationContext context)
        {
            if (IsUnidirectional(element))
            {
                var expected = (element.OwnedMembers[0]?.QueryType(context.Index) as IClass)?.Container;

                if (expected != null && !ReferenceEquals(expected, element.Container))
                {
                    yield return Violation(element, $"{element.Describe()} goes in one direction and belongs where the class it starts from is: in {expected.Describe()}.", expected);
                }
            }
            else if (IsBidirectional(element) || IsNondirectional(element))
            {
                var classifiers = DataBHelpers.QueryLinkedClassifiers(element, context.Index);
                var common = classifiers.QueryCommonAncestor();

                if (element.QueryMembers().Exists(HasUnloadedClassifier))
                {
                    // Capella keeps an empty classifier, which is in no package, for one in a file that is not loaded
                    yield return Violation(element, $"{element.Describe()} belongs in the nearest element that holds the classifiers at its ends, but a classifier at its ends is in a file that is not loaded.");
                }
                else if (!ReferenceEquals(QueryExpectedContainer(classifiers, common), element.Container) || element.Container == null)
                {
                    var place = common == null ? "but its ends have no classifier in common" : $"in {common.Describe()}";

                    yield return Violation(element, $"{element.Describe()} belongs in the nearest element that holds the classifiers at its ends: {place}.", common!);
                }
            }
        }

        /// <summary>
        /// The element an association in both directions or without a direction belongs in: the nearest
        /// element that holds the classifiers at its ends, and for an association of a classifier with
        /// itself the package of data that classifier is in.
        /// </summary>
        /// <param name="classifiers">the classifiers at the ends of the association</param>
        /// <param name="common">the nearest element that is or holds those classifiers, or <c>null</c></param>
        /// <returns>the element, or <c>null</c> when there is none</returns>
        private static IAurigaElement? QueryExpectedContainer(List<IClassifier> classifiers, IAurigaElement? common)
        {
            if (common != null && classifiers.Count == 1 && classifiers[0].Container is IDataPkg package)
            {
                return package;
            }

            return common;
        }

        /// <summary>
        /// Tells whether the type of an end of an association is a classifier in a file that is not loaded.
        /// </summary>
        /// <param name="member">the end</param>
        /// <returns>whether the end has such a type</returns>
        private static bool HasUnloadedClassifier(IProperty member)
        {
            return DataBHelpers.QueryTypeEnd(member).IsUnloadedOf<IClassifier>();
        }

        /// <summary>
        /// The navigable ends of an association, with the ones in a file that is not loaded: Capella keeps
        /// an empty property for each of those, and counts it.
        /// </summary>
        /// <param name="association">the association</param>
        /// <returns>the ends, in the order of the file</returns>
        private static List<ReferenceEnd> QueryNavigableEnds(IAssociation association)
        {
            return DataBHelpers.QueryEndsWithClass(association, nameof(IAssociation.NavigableMembers), association.NavigableMembers, nameof(Property));
        }

        /// <summary>
        /// Tells whether an association goes in one direction: it has one navigable end and owns one end.
        /// </summary>
        /// <param name="association">the association</param>
        /// <returns>whether the association goes in one direction</returns>
        private static bool IsUnidirectional(IAssociation association)
        {
            return QueryNavigableEnds(association).Count == 1 && association.OwnedMembers.Count == 1;
        }

        /// <summary>
        /// Tells whether an association goes in both directions: it has two navigable ends and owns none.
        /// </summary>
        /// <param name="association">the association</param>
        /// <returns>whether the association goes in both directions</returns>
        private static bool IsBidirectional(IAssociation association)
        {
            return QueryNavigableEnds(association).Count == 2 && association.OwnedMembers.Count == 0;
        }

        /// <summary>
        /// Tells whether an association has no direction: it owns two ends and has no navigable end.
        /// </summary>
        /// <param name="association">the association</param>
        /// <returns>whether the association has no direction</returns>
        private static bool IsNondirectional(IAssociation association)
        {
            return association.OwnedMembers.Count == 2 && QueryNavigableEnds(association).Count == 0;
        }
    }
}
