// ------------------------------------------------------------------------------------------------
// <copyright file="TransitionInterfacesHelpers.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Rules.TransitionInterfaces
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    using Auriga.Core;
    using Auriga.Extensions;
    using Auriga.Model.Capellacore;
    using Auriga.Model.Ctx;
    using Auriga.Model.Epbs;
    using Auriga.Model.Information;
    using Auriga.Model.Information.Communication;
    using Auriga.Model.La;
    using Auriga.Model.Modellingcore;
    using Auriga.Model.Oa;
    using Auriga.Model.Pa;
    using Auriga.Validation.Rules.Common;

    /// <summary>
    /// Questions about exchange items, their elements and the engineering levels that the checks of the
    /// category <c>transition/consistency/interfaces</c> ask.
    /// </summary>
    internal static class TransitionInterfacesHelpers
    {
        /// <summary>
        /// Tells whether an element of a physical architecture refers to an element, through any reference
        /// that is not a containment.
        /// </summary>
        /// <param name="element">the element that is referred to</param>
        /// <param name="index">the index of the model</param>
        /// <returns>whether such a referring element exists</returns>
        internal static bool IsReferencedFromPhysicalArchitecture(IAurigaElement element, IModelIndex index)
        {
            return index.QueryReferences(element).Any(reference => reference.Source is ICapellaElement && reference.Source.IsInPhysicalLevel());
        }

        /// <summary>
        /// Tells whether an element uses an element of another engineering level while an element of its
        /// own level has a trace to that element: it should use the element of its own level instead.
        /// </summary>
        /// <param name="user">the element that uses the other</param>
        /// <param name="used">the element it uses, or <c>null</c></param>
        /// <param name="index">the index of the model</param>
        /// <returns>whether the used element has a counterpart in the level of the user; never when the user is in no architecture</returns>
        internal static bool HasCounterpartInLevelOf(IAurigaElement user, IAurigaElement? used, IModelIndex index)
        {
            var level = user.QueryBlockArchitecture();

            return level != null
                   && used is ITraceableElement traceable
                   && !ReferenceEquals(used.QueryBlockArchitecture(), level)
                   && traceable.QueryIncomingTraces(index).Any(trace => trace.SourceElement != null && ReferenceEquals(trace.SourceElement.QueryBlockArchitecture(), level));
        }

        /// <summary>
        /// The only element of an exchange item.
        /// </summary>
        /// <param name="item">the exchange item</param>
        /// <returns>the element, or <c>null</c> when the item has none or more than one</returns>
        internal static IExchangeItemElement? QueryOnlyElement(IExchangeItem item)
        {
            return item.OwnedElements.Count == 1 ? item.OwnedElements[0] : null;
        }

        /// <summary>
        /// What an exchange item inherits from (<c>GeneralizableElement.super</c>), with what is in a file
        /// that is not loaded: Capella keeps an empty element for it, so that it counts.
        /// </summary>
        /// <param name="item">the exchange item</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the end of each generalization that names something more general</returns>
        internal static List<ReferenceEnd> QueryParents(IExchangeItem item, IModelIndex index)
        {
            return item.QuerySuperGeneralizations(index)
                .Select(generalization => generalization.QueryEnd(nameof(IGeneralization.Super), generalization.Super))
                .Where(end => !end.IsAbsent)
                .ToList();
        }

        /// <summary>
        /// What an exchange item inherits from, when it inherits from exactly one thing.
        /// </summary>
        /// <param name="item">the exchange item</param>
        /// <param name="index">the index of the model</param>
        /// <returns>
        /// the end of the only generalization that names something more general, loaded or not, or
        /// <c>null</c> when the item has no such generalization or more than one
        /// </returns>
        internal static ReferenceEnd? QueryOnlyParent(IExchangeItem item, IModelIndex index)
        {
            var parents = QueryParents(item, index);

            return parents.Count == 1 ? parents[0] : (ReferenceEnd?)null;
        }

        /// <summary>
        /// Tells whether a type is among the types a type inherits from, directly or through other types.
        /// </summary>
        /// <param name="sought">the type that is looked for, or <c>null</c> for a type in a file that is not loaded, which is never found</param>
        /// <param name="leaf">the type whose generalizations are followed</param>
        /// <param name="index">the index of the model</param>
        /// <returns>
        /// whether the type was found, or <c>null</c> when the generalizations run in a circle before it is
        /// found, so that the question has no answer
        /// </returns>
        internal static bool? IsAmongSupertypes(IAurigaElement? sought, IGeneralizableElement leaf, IModelIndex index)
        {
            return SearchSupertypes(sought, leaf, index, new HashSet<IGeneralizableElement>(), new HashSet<IGeneralizableElement>());
        }

        /// <summary>
        /// Looks for a type among the types a type inherits from, depth first.
        /// </summary>
        /// <param name="sought">the type that is looked for, or <c>null</c> for one that is never found</param>
        /// <param name="leaf">the type whose generalizations are followed</param>
        /// <param name="index">the index of the model</param>
        /// <param name="path">the types between the first type and this one</param>
        /// <param name="without">the types that are known not to inherit from the type that is looked for</param>
        /// <returns>whether the type was found, or <c>null</c> when a type on the path was reached again</returns>
        private static bool? SearchSupertypes(IAurigaElement? sought, IGeneralizableElement leaf, IModelIndex index, HashSet<IGeneralizableElement> path, HashSet<IGeneralizableElement> without)
        {
            if (without.Contains(leaf))
            {
                return false;
            }

            if (!path.Add(leaf))
            {
                return null;
            }

            var parents = leaf.QuerySuper(index).ToList();
            bool? found = sought != null && parents.Exists(parent => ReferenceEquals(parent, sought));

            foreach (var parent in parents)
            {
                if (found != false)
                {
                    break;
                }

                found = SearchSupertypes(sought, parent, index, path, without);
            }

            path.Remove(leaf);

            if (found == false)
            {
                without.Add(leaf);
            }

            return found;
        }
    }
}
