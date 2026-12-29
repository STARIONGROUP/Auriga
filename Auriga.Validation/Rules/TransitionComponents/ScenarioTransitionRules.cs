// ------------------------------------------------------------------------------------------------
// <copyright file="ScenarioTransitionRules.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Rules.TransitionComponents
{
    using System.Collections.Generic;
    using System.Linq;

    using Auriga.Extensions;
    using Auriga.Model.Cs;
    using Auriga.Model.Interaction;
    using Auriga.Model.La;
    using Auriga.Validation.Rules.Common;
    using Auriga.Validation.Rules.Scenarios;

    /// <summary>
    /// The checks of the category <c>transition/consistency/scenarios</c>: whether a scenario is realized in
    /// the next engineering level, and whether the messages of a scenario that refines another follow the
    /// messages of that scenario.
    /// </summary>
    public sealed class ScenarioTransitionRules : RuleChecker
    {
        /// <summary>
        /// TC_DS_01: the message ends of a scenario that refines another scenario come in the order of the
        /// ends they refine. A refined scenario of a file that is not loaded has no ends to compare with.
        /// </summary>
        /// <param name="element">the scenario</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("TC_DS_01")]
        public IEnumerable<Violation> CheckMessagesFollowOrderOfRefinedScenario(IScenario element, IValidationContext context)
        {
            var index = context.Index;
            var refined = TransitionComponentsHelpers.QueryRefinedScenario(element, index);

            if (refined == null)
            {
                yield break;
            }

            var ownEnds = element.OwnedInteractionFragments.OfType<IAbstractEnd>().ToList();
            var refinedEnds = refined.OwnedInteractionFragments.OfType<IAbstractEnd>().ToList();

            var linkedRefinedEnds = refinedEnds.Where(end => end.QueryRefinementSources<IAbstractEnd>(index).Any(ownEnds.Contains)).ToList();
            var linkedOwnEnds = ownEnds.Where(end => end.QueryRefinementTargets<IAbstractEnd>(index).Any(refinedEnds.Contains)).ToList();

            for (var position = 0; position < linkedRefinedEnds.Count; position++)
            {
                var refinedEnd = linkedRefinedEnds[position];
                var ownEnd = refinedEnd.QueryRefinementSources<IAbstractEnd>(index).LastOrDefault(linkedOwnEnds.Contains);

                if (ownEnd != null && linkedOwnEnds.IndexOf(ownEnd) == position)
                {
                    continue;
                }

                var message = TransitionComponentsHelpers.QueryMessageOf(ownEnd, index);
                var refinedMessage = TransitionComponentsHelpers.QueryMessageOf(refinedEnd, index);

                // Capella stops with an error, and reports nothing, when one of the two ends has no message
                if (message != null && refinedMessage != null)
                {
                    yield return Violation(element, $"{message.Describe()} of {element.Describe()} is not at the position of {refinedMessage.Describe()}, which it refines, in {refined.Describe()}.", message, refinedMessage);
                }

                yield break;
            }
        }

        /// <summary>
        /// TC_DS_02: a call between two logical components in a scenario that refines another scenario of
        /// the logical architecture refines a message of that scenario, unless the two components are parts
        /// of the component that holds the scenario. A logical component of a file that is not loaded is a
        /// component that is no actor and a part of no component; a refined scenario of such a file is in no
        /// level, so nothing is reported.
        /// </summary>
        /// <param name="element">the message</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("TC_DS_02")]
        public IEnumerable<Violation> CheckCallRefinesMessageOfRefinedScenario(ISequenceMessage element, IValidationContext context)
        {
            var index = context.Index;

            if (!(element.Container is IScenario scenario) || (element.Kind != MessageKind.SYNCHRONOUS_CALL && element.Kind != MessageKind.ASYNCHRONOUS_CALL))
            {
                yield break;
            }

            var refined = TransitionComponentsHelpers.QueryRefinedScenario(scenario, index);

            if (refined == null
                || !refined.IsInLogicalLevel()
                || !scenario.IsInLogicalLevel()
                || element.QueryRefinementTargets<ISequenceMessage>(index).Any(message => ReferenceEquals(message.Container, refined)))
            {
                yield break;
            }

            var sender = element.SendingEnd.QueryTypeEndOfCovered(index);
            var receiver = element.ReceivingEnd.QueryTypeEndOfCovered(index);

            if (IsLogicalComponentThatIsNoActor(sender)
                && IsLogicalComponentThatIsNoActor(receiver)
                && !(sender.Element is ILogicalComponent sendingComponent
                     && receiver.Element is ILogicalComponent receivingComponent
                     && ArePartsOfComponentAround(sendingComponent, receivingComponent, scenario, index)))
            {
                yield return Violation(element, $"{element.Describe()} refines no message of {refined.Describe()}, the scenario that {scenario.Describe()} refines.", refined);
            }
        }

        /// <summary>
        /// TC_DS_03: a scenario is realized by a scenario, unless it is in the EPBS architecture.
        /// </summary>
        /// <param name="element">the scenario</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("TC_DS_03")]
        public IEnumerable<Violation> CheckScenarioIsRealized(IScenario element, IValidationContext context)
        {
            if (!element.QueryIncomingTraces(context.Index).OfType<IScenarioRealization>().Any() && !element.IsInEpbsLevel())
            {
                yield return Violation(element, $"{element.Describe()} is not realized by a scenario.");
            }
        }

        /// <summary>
        /// Tells whether the type at the end of a reference is a logical component that is not an actor. A
        /// logical component of a file that is not loaded is one, as Capella knows nothing of it but its
        /// class.
        /// </summary>
        /// <param name="type">the end of the reference to the type</param>
        /// <returns>whether the type is such a component</returns>
        private static bool IsLogicalComponentThatIsNoActor(ReferenceEnd type)
        {
            return type.Element is ILogicalComponent component ? !component.Actor : type.Is<ILogicalComponent>();
        }

        /// <summary>
        /// Tells whether two components are both a part of the logical component that holds a scenario.
        /// </summary>
        /// <param name="first">the first component</param>
        /// <param name="second">the second component</param>
        /// <param name="scenario">the scenario</param>
        /// <param name="index">the index of the model</param>
        /// <returns>whether the nearest logical component around the scenario holds a part of each</returns>
        private static bool ArePartsOfComponentAround(IComponent first, IComponent second, IScenario scenario, IModelIndex index)
        {
            var parentsOfFirst = first.QueryDirectParents(index);
            IComponent? owner = scenario.QuerySelfAndAncestors().Skip(1).OfType<ILogicalComponent>().FirstOrDefault();

            // as in Capella, a part that is in no component counts as a part of "no component", which is
            // also what holds a scenario that is in no logical component
            return second.QueryDirectParents(index).Any(parent => ReferenceEquals(parent, owner) && parentsOfFirst.Contains(parent));
        }
    }
}
