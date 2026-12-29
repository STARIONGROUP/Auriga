// ------------------------------------------------------------------------------------------------
// <copyright file="ReplicaConsistencyRules.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Rules.DesignMisc
{
    using System.Collections.Generic;
    using System.Linq;

    using Auriga.Extensions;
    using Auriga.Model.Re;
    using Auriga.Validation.Rules.Common;

    /// <summary>
    /// The checks of the category <c>design/consistency</c>: whether the replicable element collections
    /// (REC) and their replicas (RPL) refer to each other as they should.
    /// </summary>
    public sealed class ReplicaConsistencyRules : RuleChecker
    {
        /// <summary>
        /// DCON_04: a replica, or a collection that is also a replica, has the collection it was made from.
        /// </summary>
        /// <param name="element">the catalogue element</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DCON_04")]
        public IEnumerable<Violation> CheckReplicaHasCollection(ICatalogElement element, IValidationContext context)
        {
            var kind = KindOrDefault(element);

            if ((kind == CatalogElementKind.RPL || kind == CatalogElementKind.REC_RPL) && element.Origin == null)
            {
                yield return Violation(element, $"{element.Describe()} ({kind}) has no collection (REC) it was made from.");
            }
        }

        /// <summary>
        /// DCON_05: a collection has at least one replica.
        /// </summary>
        /// <param name="element">the catalogue element</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DCON_05")]
        public IEnumerable<Violation> CheckCollectionHasReplica(ICatalogElement element, IValidationContext context)
        {
            if (KindOrDefault(element) == CatalogElementKind.REC && !HasReplica(element, context.Index))
            {
                yield return Violation(element, $"{element.Describe()} (REC) has no replica.");
            }
        }

        /// <summary>
        /// DCON_06: a collection that is also a replica has at least one replica itself.
        /// </summary>
        /// <param name="element">the catalogue element</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DCON_06")]
        public IEnumerable<Violation> CheckReplicaCollectionHasReplica(ICatalogElement element, IValidationContext context)
        {
            if (KindOrDefault(element) == CatalogElementKind.REC_RPL && !HasReplica(element, context.Index))
            {
                yield return Violation(element, $"{element.Describe()} (REC_RPL) has no replica.");
            }
        }

        /// <summary>
        /// DCON_07: a link of a replica refers to another element than the link of the collection it was
        /// made from.
        /// </summary>
        /// <param name="element">the link of a catalogue element</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DCON_07")]
        public IEnumerable<Violation> CheckReplicaLinkHasOwnElement(ICatalogElementLink element, IValidationContext context)
        {
            var origin = element.Origin;

            if (origin != null && element.Target != null && ReferenceEquals(element.Target, origin.Target))
            {
                var replica = element.Source == null ? "A replica" : element.Source.Describe();
                var target = element.Target is Auriga.Core.IAurigaElement targetElement ? targetElement.Describe() : "an element";

                yield return Violation(element, $"{replica} refers to {target}, which the collection (REC) it was made from refers to as well.");
            }
        }

        /// <summary>
        /// The kind of a catalogue element; a collection (REC) when none is set, as that is the default.
        /// </summary>
        /// <param name="element">the catalogue element</param>
        /// <returns>the kind</returns>
        private static CatalogElementKind KindOrDefault(ICatalogElement element)
        {
            return element.Kind ?? CatalogElementKind.REC;
        }

        /// <summary>
        /// Tells whether a catalogue element has a replica: a catalogue element that was made from it.
        /// </summary>
        /// <param name="element">the catalogue element</param>
        /// <param name="index">the index of the model</param>
        /// <returns>whether a catalogue element has it as its origin</returns>
        private static bool HasReplica(ICatalogElement element, IModelIndex index)
        {
            return index.QueryReferencers<ICatalogElement>(element, nameof(ICatalogElement.Origin)).Any();
        }
    }
}
