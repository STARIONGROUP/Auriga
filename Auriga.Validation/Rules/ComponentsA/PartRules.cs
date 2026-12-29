// ------------------------------------------------------------------------------------------------
// <copyright file="PartRules.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Rules.ComponentsA
{
    using System.Collections.Generic;

    using Auriga.Extensions;
    using Auriga.Model.Cs;
    using Auriga.Validation.Rules.Common;

    /// <summary>
    /// The checks of the category <c>design/well-formedness/components</c> on a part: what types it.
    /// </summary>
    public sealed class PartRules : RuleChecker
    {
        /// <summary>
        /// DWF_DC_05: the component that types a part can be reached from where the part is, in the model
        /// of the part or in a library that model refers to. A component of a file that is not loaded cannot
        /// be reached.
        /// </summary>
        /// <param name="element">the part</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_DC_05")]
        public IEnumerable<Violation> CheckTypeIsAccessible(IPart element, IValidationContext context)
        {
            if (element.AbstractType is IComponent type && element.CanBeTypedBy(type, context.Index) == false)
            {
                yield return Violation(element, $"{element.Describe()} is typed by {type.Describe()}, which cannot be reached from where the part is.", type);
            }

            var end = element.QueryTypeEnd();

            if (end.IsUnloadedOf<IComponent>() && element.QueryCorrespondingArchitectures() != null)
            {
                yield return Violation(element, $"{element.Describe()} is typed by {end.Describe()}, which cannot be reached from where the part is.");
            }
        }

        /// <summary>
        /// DWF_DC_07: a part is not typed by an abstract component.
        /// </summary>
        /// <param name="element">the part</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_DC_07")]
        public IEnumerable<Violation> CheckTypeIsNotAbstract(IPart element, IValidationContext context)
        {
            if (element.AbstractType is IComponent { Abstract: true } type)
            {
                yield return Violation(element, $"{element.Describe()} is typed by {type.Describe()}, which is abstract.", type);
            }
        }

        /// <summary>
        /// DWF_DC_08: a part has a type. A type in a file that is not loaded is a type.
        /// </summary>
        /// <param name="element">the part</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_DC_08")]
        public IEnumerable<Violation> CheckPartHasType(IPart element, IValidationContext context)
        {
            if (element.QueryTypeEnd().IsAbsent)
            {
                yield return Violation(element, $"{element.Describe()} has no type.");
            }
        }
    }
}
