// ------------------------------------------------------------------------------------------------
// <copyright file="ExchangeItemRealizationRules.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Rules.TransitionInterfaces
{
    using System.Collections.Generic;
    using System.Linq;

    using Auriga.Core;
    using Auriga.Extensions;
    using Auriga.Model.Cs;
    using Auriga.Model.Information;
    using Auriga.Model.Information.Communication;
    using Auriga.Validation.Rules.Common;
    using Auriga.Validation.Rules.TransitionDataflows;

    /// <summary>
    /// The checks of the category <c>transition/consistency/interfaces</c> on what is carried from one
    /// engineering level to the next: whether an exchange item or a communication link keeps what the one
    /// it realizes says, and whether the elements of a level use the exchange items and types of their own
    /// level.
    /// </summary>
    public sealed class ExchangeItemRealizationRules : RuleChecker
    {
        /// <summary>
        /// TC_I_01: an exchange item has the exchange mechanism of each exchange item it realizes.
        /// </summary>
        /// <param name="element">the exchange item</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("TC_I_01")]
        public IEnumerable<Violation> CheckExchangeItemKeepsRealizedMechanism(IExchangeItem element, IValidationContext context)
        {
            var different = element.QueryOutgoingTraces(context.Index)
                .Select(trace => trace.TargetElement)
                .OfType<IExchangeItem>()
                .Where(realized => realized.ExchangeMechanism != ExchangeMechanism.UNSET && realized.ExchangeMechanism != element.ExchangeMechanism)
                .Distinct()
                .ToList();

            if (different.Count > 0)
            {
                yield return Violation(
                    element,
                    $"{element.Describe()} has the exchange mechanism {element.ExchangeMechanism}, while {different[0].Describe()}, which it realizes, has {different[0].ExchangeMechanism}.",
                    different.ToArray<IAurigaElement>());
            }
        }

        /// <summary>
        /// TC_I_02: an element of an exchange item does not have a type of another engineering level that
        /// is realized in the level of the element.
        /// </summary>
        /// <param name="element">the element of an exchange item</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("TC_I_02")]
        public IEnumerable<Violation> CheckExchangeItemElementHasTypeOfItsLevel(IExchangeItemElement element, IValidationContext context)
        {
            var types = TransitionDataflowsHelpers.QueryUsedDespiteCounterpart(element, new IAurigaElement?[] { element.AbstractType }, context.Index);

            if (types.Count > 0)
            {
                yield return Violation(element, $"{element.Describe()} has the type {types[0].Describe()} of another engineering level, while its own level has a type that realizes it.", types.ToArray());
            }
        }

        /// <summary>
        /// TC_I_03: an interface does not allocate an exchange item of another engineering level that is
        /// realized in the level of the interface.
        /// </summary>
        /// <param name="element">the allocation of an exchange item by an interface</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("TC_I_03")]
        public IEnumerable<Violation> CheckInterfaceAllocatesItemOfItsLevel(IExchangeItemAllocation element, IValidationContext context)
        {
            var item = element.AllocatedItem;

            if (item != null && TransitionInterfacesHelpers.HasCounterpartInLevelOf(element, item, context.Index))
            {
                var owner = element.Container == null ? element.Describe() : element.Container.Describe();

                yield return Violation(element, $"{owner} allocates {item.Describe()} of another engineering level, while its own level has an exchange item that realizes it.", item);
            }
        }

        /// <summary>
        /// TC_I_04: a communication link has the kind and the protocol of each communication link it
        /// realizes.
        /// </summary>
        /// <param name="element">the communication link</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("TC_I_04")]
        public IEnumerable<Violation> CheckCommunicationLinkKeepsRealizedKindAndProtocol(ICommunicationLink element, IValidationContext context)
        {
            var kind = element.KindOrDefault();
            var protocol = element.ProtocolOrDefault();

            var different = element.QueryOutgoingTraces(context.Index)
                .Select(trace => trace.TargetElement)
                .OfType<ICommunicationLink>()
                .Where(realized => Differs(realized.KindOrDefault(), kind, CommunicationLinkKind.UNSET) || Differs(realized.ProtocolOrDefault(), protocol, CommunicationLinkProtocol.UNSET))
                .Distinct()
                .ToList();

            if (different.Count > 0)
            {
                yield return Violation(
                    element,
                    $"{element.Describe()} has the kind {kind} and the protocol {protocol}, while a communication link it realizes has the kind {different[0].KindOrDefault()} and the protocol {different[0].ProtocolOrDefault()}.",
                    different.ToArray<IAurigaElement>());
            }
        }

        /// <summary>
        /// TC_I_05: a communication link does not name an exchange item of another engineering level that
        /// is realized in the level of the link.
        /// </summary>
        /// <param name="element">the communication link</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("TC_I_05")]
        public IEnumerable<Violation> CheckCommunicationLinkNamesItemOfItsLevel(ICommunicationLink element, IValidationContext context)
        {
            var items = TransitionDataflowsHelpers.QueryUsedDespiteCounterpart(element, new IAurigaElement?[] { element.ExchangeItem }, context.Index);

            if (items.Count > 0)
            {
                var owner = element.Container == null ? element.Describe() : element.Container.Describe();

                yield return Violation(element, $"{owner} is linked to {items[0].Describe()} of another engineering level, while its own level has an exchange item that realizes it.", items.ToArray());
            }
        }

        /// <summary>
        /// Tells whether a value that a realized element states differs from the value of the element that
        /// realizes it; a value that is not stated is not compared.
        /// </summary>
        /// <typeparam name="T">the type of the value</typeparam>
        /// <param name="realized">the value of the realized element</param>
        /// <param name="own">the value of the realizing element</param>
        /// <param name="unset">the value that stands for not stated</param>
        /// <returns>whether the values differ</returns>
        private static bool Differs<T>(T realized, T own, T unset)
            where T : struct
        {
            var comparer = EqualityComparer<T>.Default;

            return !comparer.Equals(realized, unset) && !comparer.Equals(realized, own);
        }
    }
}
