// ------------------------------------------------------------------------------------------------
// <copyright file="ScopeQueries.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Rules.Common
{
    using System.Collections.Generic;
    using System.Linq;

    using Auriga.Core;
    using Auriga.Extensions;

    /// <summary>
    /// Questions about what a validation was asked for: a whole model, or a part of one.
    /// </summary>
    internal static class ScopeQueries
    {
        /// <summary>
        /// Tells whether an element is validated: it is one of the elements the validation was asked for,
        /// or it lies inside one. A context that names no such elements stands for a whole model.
        /// </summary>
        /// <param name="context">the context of the validation</param>
        /// <param name="element">the element</param>
        /// <returns>whether the element is validated</returns>
        public static bool IsValidated(this IValidationContext context, IAurigaElement element)
        {
            if (context.Roots.Count == 0)
            {
                return true;
            }

            for (var current = element; current != null; current = current.Container)
            {
                if (context.Roots.Any(root => ReferenceEquals(root, current)))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// The member of a group that carries a result that is given once for the whole group: the first
        /// member that is validated. Capella reports on the first member it meets, and skips the others.
        /// </summary>
        /// <typeparam name="T">the type of the members</typeparam>
        /// <param name="context">the context of the validation</param>
        /// <param name="group">the group, in the order of the model</param>
        /// <returns>the member, or <c>null</c> when none is validated</returns>
        public static T? QueryFirstValidated<T>(this IValidationContext context, IEnumerable<T> group)
            where T : class, IAurigaElement
        {
            return group.FirstOrDefault(member => context.IsValidated(member));
        }
    }
}
