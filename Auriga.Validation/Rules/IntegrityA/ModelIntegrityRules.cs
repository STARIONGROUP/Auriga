// ------------------------------------------------------------------------------------------------
// <copyright file="ModelIntegrityRules.cs" company="Starion Group S.A.">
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

    using Auriga.Extensions;
    using Auriga.Model.Capellacore;
    using Auriga.Model.Capellamodeller;
    using Auriga.Model.Cs;
    using Auriga.Model.Fa;
    using Auriga.Model.Libraries;
    using Auriga.Model.Oa;
    using Auriga.Validation.Rules.Common;

    /// <summary>
    /// The checks of the category <c>integrity</c> on the model as a whole and on its structure: the
    /// libraries, the identifiers, the descriptions, the system of an architecture, the interfaces of a
    /// component and the ports of a component exchange.
    /// </summary>
    public sealed class ModelIntegrityRules : RuleChecker
    {
        /// <summary>
        /// I_03: the libraries the project refers to are there.
        /// </summary>
        /// <param name="element">the system engineering of the project</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("I_03")]
        public IEnumerable<Violation> CheckReferencedLibrariesExist(ISystemEngineering element, IValidationContext context)
        {
            var project = element.QueryProject();

            if (project == null)
            {
                yield break;
            }

            foreach (var reference in project.OwnedExtensions.OfType<IModelInformation>().SelectMany(information => information.OwnedReferences))
            {
                if (reference.QueryEnd(nameof(ILibraryReference.Library), reference.Library).IsUnloaded)
                {
                    reference.SingleValueReferencePropertyIdentifiers.TryGetValue(nameof(ILibraryReference.Library), out var identifier);

                    yield return Violation(element, $"The project refers to a library that is not there: {identifier}.", reference);
                    yield break;
                }
            }
        }

        /// <summary>
        /// I_16: a component does not use the same interface more than once, and does not implement the same
        /// interface more than once.
        /// </summary>
        /// <param name="element">the component</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("I_16")]
        public IEnumerable<Violation> CheckComponentUsesAndImplementsInterfaceOnce(IComponent element, IValidationContext context)
        {
            foreach (var used in QueryRepeated(element.QueryUsedInterfaces(context.Index)))
            {
                yield return Violation(element, $"{element.Describe()} uses {used.Describe()} more than once.", used);
            }

            foreach (var implemented in QueryRepeated(element.QueryImplementedInterfaces(context.Index)))
            {
                yield return Violation(element, $"{element.Describe()} implements {implemented.Describe()} more than once.", implemented);
            }
        }

        /// <summary>
        /// I_17: the component package of an architecture, other than the operational analysis, holds a part
        /// of the system of that architecture.
        /// </summary>
        /// <param name="element">the component package</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("I_17")]
        public IEnumerable<Violation> CheckComponentPackageHoldsPartOfSystem(IComponentPkg element, IValidationContext context)
        {
            var architecture = element.QueryBlockArchitecture();

            if (architecture == null || architecture is IOperationalAnalysis || !ReferenceEquals(element.Container, architecture))
            {
                yield break;
            }

            var system = architecture.QuerySystem(context.Index);

            if (system == null)
            {
                yield return Violation(element, $"{architecture.Describe()} has no system, so {element.Describe()} holds no part of it.");
            }
            else if (!system.QueryRepresentingParts(context.Index).Any(part => element.OwnedParts.Contains(part)))
            {
                yield return Violation(element, $"{element.Describe()} holds no part of {system.Describe()}.", system);
            }
        }

        /// <summary>
        /// I_20: the ports of a component exchange have directions that fit it: the source port is not an
        /// input and the target port is not an output; a delegation does not join an input and an output.
        /// </summary>
        /// <param name="element">the component exchange</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("I_20")]
        public IEnumerable<Violation> CheckPortDirectionsFitExchange(IComponentExchange element, IValidationContext context)
        {
            var source = element.QuerySourcePort(context.Index) as IComponentPort;
            var target = element.QueryTargetPort(context.Index) as IComponentPort;

            if (element.Kind == ComponentExchangeKind.DELEGATION)
            {
                if (source != null && target != null && AreOpposite(source.Orientation, target.Orientation))
                {
                    yield return Violation(element, $"{element.Describe()} is a delegation between an input port and an output port.", source, target);
                }

                yield break;
            }

            var sourceIsInput = source != null && source.Orientation == OrientationPortKind.IN;
            var targetIsOutput = target != null && target.Orientation == OrientationPortKind.OUT;

            if (sourceIsInput && targetIsOutput)
            {
                yield return Violation(element, $"{element.Describe()} goes from an input port to an output port.", source!, target!);
            }
            else if (sourceIsInput)
            {
                yield return Violation(element, $"{element.Describe()} starts at {source!.Describe()}, which is an input port.", source!);
            }
            else if (targetIsOutput)
            {
                yield return Violation(element, $"{element.Describe()} arrives at {target!.Describe()}, which is an output port.", target!);
            }
        }

        /// <summary>
        /// I_21: two elements in different files of the model do not have the same identifier.
        /// </summary>
        /// <param name="element">the element</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("I_21")]
        public IEnumerable<Violation> CheckIdentifierIsUnique(ICapellaElement element, IValidationContext context)
        {
            var previous = IntegrityAHelpers.QueryPreviousWithSameIdentifier(element, context.Index);

            if (previous != null && !string.Equals(previous.QueryDocument(), element.QueryDocument(), StringComparison.Ordinal))
            {
                yield return Violation(element, $"{element.Describe()} has the identifier '{element.Id}', and so has {previous.Describe()} in another file.", previous);
            }
        }

        /// <summary>
        /// I_25: the description of an element is well-formed XML.
        /// </summary>
        /// <param name="element">the element</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("I_25")]
        public IEnumerable<Violation> CheckDescriptionIsWellFormed(ICapellaElement element, IValidationContext context)
        {
            if (string.IsNullOrEmpty(element.Description))
            {
                yield break;
            }

            var error = IntegrityAHelpers.QueryXmlError(element.Description);

            if (error != null)
            {
                yield return Violation(element, $"The description of {element.Describe()} is not well-formed: {error}");
            }
        }

        /// <summary>
        /// Tells whether one of two directions is input and the other output.
        /// </summary>
        /// <param name="first">the first direction</param>
        /// <param name="second">the second direction</param>
        /// <returns>whether the directions are opposite</returns>
        private static bool AreOpposite(OrientationPortKind? first, OrientationPortKind? second)
        {
            return (first == OrientationPortKind.IN && second == OrientationPortKind.OUT)
                   || (first == OrientationPortKind.OUT && second == OrientationPortKind.IN);
        }

        /// <summary>
        /// The interfaces that occur more than once in a list, each once.
        /// </summary>
        /// <param name="interfaces">the interfaces</param>
        /// <returns>the repeated interfaces, in the order of their second occurrence</returns>
        private static List<IInterface> QueryRepeated(IEnumerable<IInterface> interfaces)
        {
            var seen = new List<IInterface>();
            var repeated = new List<IInterface>();

            foreach (var candidate in interfaces)
            {
                if (!seen.Contains(candidate))
                {
                    seen.Add(candidate);
                }
                else if (!repeated.Contains(candidate))
                {
                    repeated.Add(candidate);
                }
            }

            return repeated;
        }
    }
}
