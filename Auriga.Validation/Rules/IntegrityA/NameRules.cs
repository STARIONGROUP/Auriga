// ------------------------------------------------------------------------------------------------
// <copyright file="NameRules.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Rules.IntegrityA
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;

    using Auriga.Core;
    using Auriga.Extensions;
    using Auriga.Model.Behavior;
    using Auriga.Model.Capellacore;
    using Auriga.Model.Cs;
    using Auriga.Model.Epbs;
    using Auriga.Model.Information;
    using Auriga.Model.Information.Datavalue;
    using Auriga.Model.Interaction;
    using Auriga.Model.Modellingcore;
    using Auriga.Model.Oa;
    using Auriga.Model.Pa;
    using Auriga.Validation.Rules.Common;

    /// <summary>
    /// The checks of the category <c>integrity</c> on the names of elements: an element has a name, and the
    /// elements in one container have names of their own.
    /// </summary>
    public sealed class NameRules : RuleChecker
    {
        /// <summary>
        /// I_01: the name of an association is not empty.
        /// </summary>
        /// <param name="element">the association</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        /// <remarks>
        /// Capella's check fails on an association whose name is not set at all, so nothing is reported for
        /// that one: only a name that is set to nothing, or to the word <c>null</c>, is reported.
        /// </remarks>
        [Rule("I_01")]
        public IEnumerable<Violation> CheckAssociationHasName(IAssociation element, IValidationContext context)
        {
            if (element.Name != null && IntegrityAHelpers.IsNoName(element.Name))
            {
                yield return Violation(element, "The association has an empty name.");
            }
        }

        /// <summary>
        /// I_02: a data package does not hold elements of different kinds with the same name.
        /// </summary>
        /// <param name="element">the data package</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        /// <remarks>
        /// Capella's check fails on a package in which an element without a name is followed by another
        /// element, and on a data value without a name. Such an element is passed over here, and the others
        /// of the package are still compared.
        /// </remarks>
        [Rule("I_02")]
        public IEnumerable<Violation> CheckDataPackageHasNoNameSharedByKinds(IDataPkg element, IValidationContext context)
        {
            var groups = new List<NameGroup>();

            foreach (var child in element.QueryContainedElements().OfType<IAbstractNamedElement>())
            {
                if (child.Name == null || (child is IDataValue && IntegrityAHelpers.IsNoName(child.Name)))
                {
                    continue;
                }

                AddToGroup(groups, child);
            }

            return groups
                .Where(group => group.Kinds.Count > 1)
                .Select(group => Violation(element, $"{element.Describe()} holds elements of different kinds with the name '{group.Name}': {string.Join(", ", group.Kinds)}.", group.Elements.ToArray()));
        }

        /// <summary>
        /// I_08: the elements of one class in a container have different names, apart from exchanges, links
        /// and associations. Two exchange items only clash when their elements have the same types as well.
        /// </summary>
        /// <param name="element">the container</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("I_08")]
        public IEnumerable<Violation> CheckContentHasDifferentNamesPerClass(ICapellaElement element, IValidationContext context)
        {
            if (element is IAbstractCapability || element is IScenario)
            {
                yield break;
            }

            var earlier = new Dictionary<Type, List<IAbstractNamedElement>>();

            foreach (var child in element.QueryContainedElements().OfType<IAbstractNamedElement>())
            {
                if ((element is IParameter && child is ILiteralNumericValue)
                    || IntegrityAHelpers.IsExchangeOrLink(child)
                    || child is IAssociation
                    || child is IDataValue
                    || IntegrityAHelpers.IsNoName(child.Name))
                {
                    continue;
                }

                if (!earlier.TryGetValue(child.GetType(), out var candidates))
                {
                    candidates = new List<IAbstractNamedElement>();
                    earlier[child.GetType()] = candidates;
                }
                else if (ClashesWithOneOf(child, candidates))
                {
                    yield return Violation(element, $"{element.Describe()} holds more than one {child.Describe()}.", child);
                }

                candidates.Add(child);
            }
        }

        /// <summary>
        /// I_10: an element has a name. Events, time lapses, associations and their ends, fragments of an
        /// interaction, allocations of exchange items and data values need none.
        /// </summary>
        /// <param name="element">the element</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("I_10")]
        public IEnumerable<Violation> CheckElementHasName(INamedElement element, IValidationContext context)
        {
            var needsNoName = (element is IAbstractEvent && !(element is IExchangeItem))
                              || element is ITimeLapse
                              || element is IAssociation
                              || (element is IFeature && element.Container is IAssociation)
                              || element is IInteractionFragment
                              || element is IExchangeItemAllocation
                              || element is IDataValue;

            if (!needsNoName && IntegrityAHelpers.IsNoName(element.Name))
            {
                yield return Violation(element, $"The {DescribeClass(element)} has no name.");
            }
        }

        /// <summary>
        /// I_19: the elements in a container have different names. Elements of different classes may share a
        /// name, but packages and other namespaces may not; exchanges, links, associations and data values
        /// are left out, and exchange items only clash when their elements have types of the same classes.
        /// </summary>
        /// <param name="element">the container</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("I_19")]
        public IEnumerable<Violation> CheckContentHasDifferentNames(ICapellaElement element, IValidationContext context)
        {
            if (element is IAbstractCapability || element is IScenario || element is ICommunicationMean)
            {
                yield break;
            }

            var groups = new Dictionary<(object Slot, string Signature), List<IAurigaElement>>();
            var order = new List<List<IAurigaElement>>();

            foreach (var child in element.QueryContainedElements())
            {
                var signature = IsLeftOutOfNameConflicts(child) ? null : QuerySignature(child);

                if (IntegrityAHelpers.IsNoName(signature))
                {
                    continue;
                }

                var key = (QuerySlot(child), signature!);

                if (!groups.TryGetValue(key, out var group))
                {
                    group = new List<IAurigaElement>();
                    groups[key] = group;
                    order.Add(group);
                }

                group.Add(child);
            }

            foreach (var group in order.Where(group => group.Count > 1))
            {
                yield return Violation(element, $"{element.Describe()} holds {group.Count} elements with the same name: {string.Join(", ", group.Select(child => child.Describe()))}.", group.ToArray());
            }
        }

        /// <summary>
        /// Adds an element to the group of its name, without regard to case; the first element with a name
        /// gives the group its name.
        /// </summary>
        /// <param name="groups">the groups so far</param>
        /// <param name="element">the element, which has a name</param>
        private static void AddToGroup(List<NameGroup> groups, IAbstractNamedElement element)
        {
            var group = groups.Find(candidate => string.Equals(candidate.Name, element.Name, StringComparison.OrdinalIgnoreCase));

            if (group == null)
            {
                group = new NameGroup(element.Name);
                groups.Add(group);
            }

            var kind = element.GetType().Name;

            if (!group.Kinds.Contains(kind))
            {
                group.Kinds.Add(kind);
            }

            group.Elements.Add(element);
        }

        /// <summary>
        /// Tells whether an element clashes with one of the earlier elements of its class.
        /// </summary>
        /// <param name="element">the element</param>
        /// <param name="candidates">the earlier elements of the same class, all with a name</param>
        /// <returns>whether the name is taken</returns>
        private static bool ClashesWithOneOf(IAbstractNamedElement element, List<IAbstractNamedElement> candidates)
        {
            if (element is IExchangeItem item)
            {
                return candidates.OfType<IExchangeItem>().Any(candidate => string.Equals(candidate.Name, item.Name, StringComparison.OrdinalIgnoreCase) && HaveSameTypes(candidate, item));
            }

            return !IntegrityAHelpers.HasNameTakenAsWritten(element)
                   && candidates.Exists(candidate => string.Equals(candidate.Name, element.Name, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Tells whether two exchange items have as many elements, with the same types in the same order.
        /// </summary>
        /// <param name="first">the first exchange item</param>
        /// <param name="second">the second exchange item</param>
        /// <returns>whether the elements have the same types</returns>
        private static bool HaveSameTypes(IExchangeItem first, IExchangeItem second)
        {
            if (first.OwnedElements.Count != second.OwnedElements.Count)
            {
                return false;
            }

            for (var position = 0; position < first.OwnedElements.Count; position++)
            {
                var one = QueryTypeEnd(first.OwnedElements[position]);
                var other = QueryTypeEnd(second.OwnedElements[position]);

                // a type in a file that is not loaded is an element of its own for each reference to it
                if (one.IsUnloaded || other.IsUnloaded || !ReferenceEquals(one.Element, other.Element))
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// The type of an element of an exchange item, as the end of its reference.
        /// </summary>
        /// <param name="element">the element of the exchange item</param>
        /// <returns>the type</returns>
        private static ReferenceEnd QueryTypeEnd(IExchangeItemElement element)
        {
            return element.QueryEnd(nameof(IAbstractTypedElement.AbstractType), element.AbstractType as IType);
        }

        /// <summary>
        /// The name of the class of an element, in words.
        /// </summary>
        /// <param name="element">the element</param>
        /// <returns>the class, such as <c>Logical Component</c></returns>
        private static string DescribeClass(IAurigaElement element)
        {
            var text = new StringBuilder();

            foreach (var character in element.GetType().Name)
            {
                if (char.IsUpper(character) && text.Length > 0 && !char.IsUpper(text[text.Length - 1]))
                {
                    text.Append(' ');
                }

                text.Append(character);
            }

            return text.ToString();
        }

        /// <summary>
        /// Tells whether an element never takes part in a conflict of names: Capella gives each exchange,
        /// link, association and data value a place of its own.
        /// </summary>
        /// <param name="element">the element</param>
        /// <returns>whether the element is left out</returns>
        private static bool IsLeftOutOfNameConflicts(IAurigaElement element)
        {
            return IntegrityAHelpers.IsExchangeOrLink(element) || element is IAssociation || element is IDataValue;
        }

        /// <summary>
        /// The place in which the name of an element has to be the only one: all namespaces share one, and
        /// every other class has its own. Capella does not arrive at the namespace for an exchange item, a
        /// physical component and a configuration item.
        /// </summary>
        /// <param name="element">the element</param>
        /// <returns>the place</returns>
        private static object QuerySlot(IAurigaElement element)
        {
            var isNamespace = element is INamespace && !(element is IExchangeItem || element is IPhysicalComponent || element is IConfigurationItem);

            return isNamespace ? typeof(INamespace) : element.GetType();
        }

        /// <summary>
        /// What is compared of an element: its name in lower case; for an exchange item the classes of the
        /// types of its elements as well; and the name as written for a service and for the classes of
        /// <see cref="IntegrityAHelpers.HasNameTakenAsWritten"/>.
        /// </summary>
        /// <param name="element">the element</param>
        /// <returns>the text that is compared, or <c>null</c> for an element without a name</returns>
        private static string? QuerySignature(IAurigaElement element)
        {
            switch (element)
            {
                case IExchangeItem item when item.Name != null:
                    return item.Name.ToLowerInvariant() + "(" + string.Concat(item.OwnedElements.Select(part => IntegrityAHelpers.QueryTypeClassName(part) + ";"));
                case IExchangeItem _:
                    return null;
                case IService service:
                    return service.Name;
                case IAbstractNamedElement named:
                    return IntegrityAHelpers.HasNameTakenAsWritten(element) ? named.Name : named.Name?.ToLowerInvariant();
                default:
                    return null;
            }
        }

        /// <summary>
        /// The elements of a data package that share a name, with their kinds.
        /// </summary>
        private sealed class NameGroup
        {
            /// <summary>
            /// Initializes a new instance of the <see cref="NameGroup"/> class.
            /// </summary>
            /// <param name="name">the name, as the first element has it</param>
            public NameGroup(string name)
            {
                this.Name = name;
            }

            /// <summary>
            /// Gets the name.
            /// </summary>
            public string Name { get; }

            /// <summary>
            /// Gets the names of the classes of the elements, each once.
            /// </summary>
            public List<string> Kinds { get; } = new List<string>();

            /// <summary>
            /// Gets the elements.
            /// </summary>
            public List<IAurigaElement> Elements { get; } = new List<IAurigaElement>();
        }
    }
}
