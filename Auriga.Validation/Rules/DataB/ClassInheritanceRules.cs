// ------------------------------------------------------------------------------------------------
// <copyright file="ClassInheritanceRules.cs" company="Starion Group S.A.">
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
    using Auriga.Model.Capellamodeller;
    using Auriga.Model.Information;
    using Auriga.Model.Information.Datatype;
    using Auriga.Model.Modellingcore;
    using Auriga.Validation.Rules.Common;

    /// <summary>
    /// The checks of the category <c>design/well-formedness/data</c> for classes and what they specialize:
    /// abstract members, the packages of two types that are related, and final super types.
    /// </summary>
    public sealed class ClassInheritanceRules : RuleChecker
    {
        /// <summary>
        /// DWF_D_41: a class that is not abstract has no abstract attribute, no association with an abstract
        /// navigable end, and inherits no abstract member that it does not define again.
        /// </summary>
        /// <param name="element">the class</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_D_41")]
        public IEnumerable<Violation> CheckConcreteClassHasNoAbstractMember(IClass element, IValidationContext context)
        {
            if (element.Abstract == true)
            {
                return Enumerable.Empty<Violation>();
            }

            var violations = ReportOwnAbstractMembers(element, context.Index);

            var inherits = InheritsAbstractMember(element, element, context.Index, new HashSet<IGeneralClass> { element });

            // What is inherited cannot be told when a super type is no class or a class specializes itself;
            // Capella's check fails there. What the class holds itself is reported all the same.
            if (inherits == true)
            {
                violations.Add(Violation(element, $"{element.Describe()} is not abstract, but inherits an abstract attribute that it does not define again, or an association with an abstract end."));
            }

            return violations;
        }

        /// <summary>
        /// DWF_D_42: no type is associated with, or specializes, a type of a package that contains its own
        /// package.
        /// </summary>
        /// <param name="element">the system engineering</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_D_42")]
        public IEnumerable<Violation> CheckPackageVisibility(ISystemEngineering element, IValidationContext context)
        {
            var violations = new List<Violation>();

            foreach (var (source, target) in QueryRelatedTypes(element).Where(pair => IsDataType(pair.Source) && IsDataType(pair.Target)))
            {
                if (!IsInPackageOrNowhere(source) || !IsInPackageOrNowhere(target))
                {
                    // Capella's check fails on a type that is not directly in a package of data; only that pair is left out
                    continue;
                }

                if (target.Container != null && !ReferenceEquals(source.Container, target.Container) && source.QuerySelfAndAncestors().Any(ancestor => ReferenceEquals(ancestor, target.Container)))
                {
                    violations.Add(Violation(element, $"{source.Describe()} is associated with, or specializes, {target.Describe()}, which is in {target.Container.Describe()}, a package that contains the package of {source.Describe()}.", source, target));
                }
            }

            return violations;
        }

        /// <summary>
        /// DWF_D_47: a type specializes no type that is final.
        /// </summary>
        /// <param name="element">the type</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_D_47")]
        public IEnumerable<Violation> CheckSuperTypeIsNotFinal(IGeneralizableElement element, IValidationContext context)
        {
            if (!(element is IFinalizableElement))
            {
                yield break;
            }

            foreach (var super in element.QuerySuper(context.Index).ToList())
            {
                if (super is IFinalizableElement finalizable && finalizable.Final == true)
                {
                    yield return Violation(element, $"{element.Describe()} specializes {super.Describe()}, which is final.", super);
                }
            }
        }

        /// <summary>
        /// Reports the abstract attributes of a class that is not abstract, and the abstract navigable ends
        /// of the associations of its properties.
        /// </summary>
        /// <param name="element">the class</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the violations</returns>
        private static List<Violation> ReportOwnAbstractMembers(IClass element, IModelIndex index)
        {
            var violations = new List<Violation>();

            foreach (var property in element.QueryContainedProperties(index))
            {
                var association = property.QueryAssociation(index);

                if (association != null)
                {
                    violations.AddRange(association.NavigableMembers
                        .Where(end => end != null && end.IsAbstract == true)
                        .Select(end => Violation(element, $"{element.Describe()} is not abstract, but {association.Describe()} of its {property.Describe()} has the abstract end {end.Describe()}.", association, end)));
                }
                else if (property.IsAbstract == true)
                {
                    violations.Add(Violation(element, $"{element.Describe()} is not abstract, but its attribute {property.Describe()} is.", property));
                }
            }

            return violations;
        }

        /// <summary>
        /// The pairs of types of a model that are related: the types at the first owned and the first
        /// navigable end of each association of a package of data, and the two types of each generalization
        /// of a class, collection or data type of such a package.
        /// </summary>
        /// <param name="engineering">the system engineering</param>
        /// <returns>the pairs: the type the relation starts from and the type it leads to, either of which can be <c>null</c></returns>
        private static List<(IGeneralizableElement Source, IGeneralizableElement Target)> QueryRelatedTypes(ISystemEngineering engineering)
        {
            var pairs = new List<(IGeneralizableElement Source, IGeneralizableElement Target)>();

            foreach (var package in engineering.OwnedArchitectures.Where(architecture => architecture != null).SelectMany(architecture => architecture.QueryAllContainedElements().OfType<IDataPkg>()))
            {
                pairs.AddRange(package.OwnedAssociations
                    .Where(association => association != null && association.NavigableMembers.Count > 0 && association.OwnedMembers.Count > 0 && !IsFirstNavigableEndUnloaded(association))
                    .Select(association => ((association.OwnedMembers[0]?.AbstractType as IGeneralizableElement)!, (association.NavigableMembers[0]?.AbstractType as IGeneralizableElement)!)));

                var types = package.OwnedClasses.Cast<IGeneralizableElement>().Concat(package.OwnedCollections).Concat(package.OwnedDataTypes).Where(type => type != null);

                pairs.AddRange(types.SelectMany(type => type.OwnedGeneralizations).Where(generalization => generalization != null).Select(generalization => (generalization.Sub, generalization.Super)));
            }

            return pairs;
        }

        /// <summary>
        /// Tells whether the first navigable end of an association is in a file that is not loaded. Capella
        /// keeps an empty property for it, which has no type, so the association relates no types.
        /// </summary>
        /// <param name="association">the association</param>
        /// <returns>whether the first navigable end is not loaded</returns>
        private static bool IsFirstNavigableEndUnloaded(IAssociation association)
        {
            var ends = DataBHelpers.QueryEndsWithClass(association, nameof(IAssociation.NavigableMembers), association.NavigableMembers, nameof(Property));

            return ends.Count > 0 && ends[0].IsUnloaded;
        }

        /// <summary>
        /// Tells whether a type is directly in a package of data, or is in nothing at all.
        /// </summary>
        /// <param name="type">the type</param>
        /// <returns>whether the type is in such a package or has no container</returns>
        private static bool IsInPackageOrNowhere(IGeneralizableElement type)
        {
            return type.Container == null || type.Container is IDataPkg;
        }

        /// <summary>
        /// Tells whether an element is a class, a collection or a data type.
        /// </summary>
        /// <param name="element">the element, or <c>null</c></param>
        /// <returns>whether the element is one of those</returns>
        private static bool IsDataType(IAurigaElement? element)
        {
            return element is IClass || element is ICollection || element is IDataType;
        }

        /// <summary>
        /// Tells whether a class inherits an abstract member through the super types of a class: the class
        /// itself or one it specializes.
        /// </summary>
        /// <param name="checkedClass">the class that is checked</param>
        /// <param name="current">the class whose super types are looked at</param>
        /// <param name="index">the index of the model</param>
        /// <param name="path">the classes from the checked class to the current one</param>
        /// <returns>whether it inherits one, or <c>null</c> when that cannot be told</returns>
        private static bool? InheritsAbstractMember(IClass checkedClass, IGeneralClass current, IModelIndex index, HashSet<IGeneralClass> path)
        {
            foreach (var super in DataBHelpers.QuerySuperEnds(current, index))
            {
                if (super.IsUnloadedOf<IClass>())
                {
                    // Capella keeps an empty class, without members or super types, for a class in a file that is not loaded
                    continue;
                }

                if (!(super.Element is IClass superClass) || !path.Add(superClass))
                {
                    return null;
                }

                var found = HasAbstractMember(checkedClass, superClass, current, index);

                if (found == false)
                {
                    found = InheritsAbstractMember(checkedClass, superClass, index, path);
                }

                path.Remove(superClass);

                if (found != false)
                {
                    return found;
                }
            }

            return false;
        }

        /// <summary>
        /// Tells whether a super class has an abstract member that counts for the class that is checked: the
        /// first abstract attribute, unless it is defined again, or an association with an abstract
        /// navigable end.
        /// </summary>
        /// <param name="checkedClass">the class that is checked</param>
        /// <param name="superClass">the super class</param>
        /// <param name="subClass">the class through which the super class is reached</param>
        /// <param name="index">the index of the model</param>
        /// <returns>whether it has one, or <c>null</c> when that cannot be told</returns>
        private static bool? HasAbstractMember(IClass checkedClass, IClass superClass, IGeneralClass subClass, IModelIndex index)
        {
            foreach (var property in superClass.QueryContainedProperties(index))
            {
                var association = property.QueryAssociation(index);

                if (association == null)
                {
                    if (property.IsAbstract == true)
                    {
                        return !DefinesProperty(subClass, property, index) && !DefinesProperty(checkedClass, property, index);
                    }
                }
                else if (association.NavigableMembers.Any(end => end != null && end.IsAbstract == true))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Tells whether a class has a property with the name of another property.
        /// </summary>
        /// <param name="owner">the class</param>
        /// <param name="inherited">the other property</param>
        /// <param name="index">the index of the model</param>
        /// <returns>whether it has one; a property without a name, on which Capella's check fails, is passed over</returns>
        private static bool DefinesProperty(IGeneralClass owner, IProperty inherited, IModelIndex index)
        {
            return owner.QueryContainedProperties(index).Any(property => property.Name != null && property.Name == inherited.Name);
        }
    }
}
