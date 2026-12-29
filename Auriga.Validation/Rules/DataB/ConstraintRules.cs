// ------------------------------------------------------------------------------------------------
// <copyright file="ConstraintRules.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Rules.DataB
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text.RegularExpressions;

    using Auriga.Core;
    using Auriga.Extensions;
    using Auriga.Model.Capellacore;
    using Auriga.Model.Epbs;
    using Auriga.Model.Information.Datavalue;
    using Auriga.Model.Modellingcore;
    using Auriga.Model.Pa.Deployment;
    using Auriga.Validation.Rules.Common;

    /// <summary>
    /// The checks of the category <c>design/well-formedness/data</c> for constraints and their expressions:
    /// the links in the text of an expression, and the parts that a constraint is about or is stored under.
    /// </summary>
    public sealed class ConstraintRules : RuleChecker
    {
        /// <summary>
        /// The language of a body of an expression that is a text with links to elements of the model.
        /// </summary>
        private const string LinkedText = "capella:linkedText";

        /// <summary>
        /// A link in such a text; the first group is the identifier of the element it leads to.
        /// </summary>
        private static readonly Regex Link = new Regex("<a href=\"([^\"]*)\"/>", RegexOptions.CultureInvariant, TimeSpan.FromSeconds(5));

        /// <summary>
        /// DWF_D_48: every link in the text of an opaque expression leads to an element of the model.
        /// </summary>
        /// <param name="element">the opaque expression</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_D_48")]
        public IEnumerable<Violation> CheckLinksLeadToElements(IOpaqueExpression element, IValidationContext context)
        {
            for (var position = 0; position < element.Languages.Count; position++)
            {
                if (element.Languages[position] != LinkedText)
                {
                    continue;
                }

                if (position >= element.Bodies.Count)
                {
                    // Capella's check fails on a language without a body; there is no text to look at
                    continue;
                }

                var broken = Link.Matches(element.Bodies[position] ?? string.Empty)
                    .Cast<Match>()
                    .Select(match => match.Groups[1].Value)
                    .Where(identifier => !DataBHelpers.HasElementWithId(context.Index, identifier))
                    .Distinct()
                    .ToList();

                if (broken.Count > 0)
                {
                    yield return Violation(element, $"The text of {element.Describe()} has a link to an element that is not in the model: {string.Join(", ", broken)}.");
                    yield break;
                }
            }
        }

        /// <summary>
        /// DWF_D_58: in a project where a component has one part, a constraint is about the component and
        /// not about its part or the link that deploys the part. The level of the product breakdown is
        /// exempt.
        /// </summary>
        /// <param name="element">the constraint</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_D_58")]
        public IEnumerable<Violation> CheckConstraintIsNotAboutPart(IConstraint element, IValidationContext context)
        {
            if (element.IsInProjectWithReusableComponents() || element.QueryBlockArchitecture() is IEPBSArchitecture)
            {
                yield break;
            }

            var ends = QueryConstrainedEnds(element);
            var position = ends.FindIndex(DataBHelpers.IsPartOrDeploymentLink);

            if (position < 0)
            {
                yield break;
            }

            if (ends[position].Element is IAurigaElement part)
            {
                yield return Violation(element, $"{element.Describe()} is about {part.Describe()}; it is the component that a constraint is about, not its part or the link that deploys the part.", part);
            }
            else
            {
                yield return Violation(element, $"{element.Describe()} is about a part, or a link that deploys a part, in a file that is not loaded; it is the component that a constraint is about, not its part or the link that deploys the part.");
            }
        }

        /// <summary>
        /// DWF_D_59: a constraint is stored in the right place. In a project where a component has one part,
        /// a constraint under a part or under the link that deploys a part is about a part or such a link;
        /// the level of the product breakdown is exempt. In a project where components are reused, the first
        /// element that a constraint under such a link is about, is that link.
        /// </summary>
        /// <param name="element">the constraint</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DWF_D_59")]
        public IEnumerable<Violation> CheckConstraintLocation(IConstraint element, IValidationContext context)
        {
            // Capella keeps an empty element in the list for an element in a file that is not loaded
            var constrained = QueryConstrainedEnds(element);

            if (element.IsInProjectWithReusableComponents())
            {
                if (element.Container is IPartDeploymentLink link && constrained.Count > 0 && !ReferenceEquals(constrained[0].Element, link))
                {
                    yield return Violation(element, $"{element.Describe()} is stored under {link.Describe()}, so that link is the first element it is about.", link);
                }
            }
            else if (!(element.QueryBlockArchitecture() is IEPBSArchitecture) && DataBHelpers.IsPartOrDeploymentLink(element.Container) && !constrained.Exists(DataBHelpers.IsPartOrDeploymentLink))
            {
                yield return Violation(element, $"{element.Describe()} is stored under {element.Container!.Describe()}, but is not about a part or a link that deploys a part: it belongs under the component.", element.Container!);
            }
        }

        /// <summary>
        /// The elements a constraint is about, with the ones in a file that is not loaded, in the order of
        /// the file.
        /// </summary>
        /// <param name="constraint">the constraint</param>
        /// <returns>the ends of the references</returns>
        private static List<ReferenceEnd> QueryConstrainedEnds(IConstraint constraint)
        {
            return DataBHelpers.QueryEndsWithClass(constraint, nameof(IAbstractConstraint.ConstrainedElements), constraint.ConstrainedElements, null);
        }
    }
}
