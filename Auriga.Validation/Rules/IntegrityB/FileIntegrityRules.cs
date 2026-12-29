// ------------------------------------------------------------------------------------------------
// <copyright file="FileIntegrityRules.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Rules.IntegrityB
{
    using System.Collections.Generic;
    using System.Linq;

    using Auriga.Extensions;
    using Auriga.Model.Capellamodeller;
    using Auriga.Model.Emde;
    using Auriga.Validation.Rules.Common;

    /// <summary>
    /// The checks of the category <c>integrity</c> on the files of a model: the references between a model
    /// and its libraries, the references to a file with diagrams, and the attributes in a file that the
    /// metamodel does not know.
    /// </summary>
    public sealed class FileIntegrityRules : RuleChecker
    {
        /// <summary>
        /// I_34: an element refers to an element of another model only when its model has that model as a
        /// library, and no cycle of references goes through more than one model.
        /// </summary>
        /// <param name="element">the system engineering of the project</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("I_34")]
        public IEnumerable<Violation> CheckReferencesFollowLibraries(ISystemEngineering element, IValidationContext context)
        {
            var (sources, cycles) = IntegrityBHelpers.QueryInterModelInconsistencies(element, context.Index);

            if (sources.Count + cycles > 0)
            {
                yield return Violation(
                    element,
                    $"{sources.Count} references lead to a model that the model of the referring element does not have as a library, and {cycles} cycles of references go through more than one model.",
                    sources.Distinct().ToArray());
            }
        }

        /// <summary>
        /// I_43: an element of the model does not refer to an element of a file with diagrams. It makes no
        /// difference whether that file was read or not.
        /// </summary>
        /// <param name="element">the element</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("I_43")]
        public IEnumerable<Violation> CheckNoReferenceToDiagramFile(IElement element, IValidationContext context)
        {
            if (element.SingleValueReferencePropertyIdentifiers.Count == 0 && element.MultiValueReferencePropertyIdentifiers.Count == 0)
            {
                yield break;
            }

            foreach (var reference in IntegrityBHelpers.QueryReferencesToDiagramFiles(element))
            {
                yield return Violation(element, $"{element.Describe()} refers through {reference.Key} to an element of a file with diagrams: {reference.Value}.");
            }
        }

        /// <summary>
        /// I_44: the files of the model hold no attribute that the metamodel does not know. The files with
        /// diagrams are looked at as well when their elements are part of the validation: they are in the
        /// index of the model then, next to the elements of the model files.
        /// </summary>
        /// <param name="element">the system engineering of the project</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("I_44")]
        public IEnumerable<Violation> CheckNoUnknownAttribute(ISystemEngineering element, IValidationContext context)
        {
            foreach (var owner in context.Index.Elements)
            {
                foreach (var attribute in owner.UninterpretedAttributes)
                {
                    yield return Violation(owner, $"{owner.Describe()} has the attribute '{attribute.Name}' with the value '{attribute.Value}' in its file, and the metamodel does not know that attribute.");
                }
            }
        }
    }
}
