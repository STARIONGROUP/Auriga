// ------------------------------------------------------------------------------------------------
// <copyright file="StateExtensions.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Extensions
{
    using System.Collections.Generic;
    using System.Linq;
    using System;

    using Auriga.Core;
    using Auriga.Model.Activity;
    using Auriga.Model.Capellacommon;
    using Auriga.Model.Cs;
    using Auriga.Model.Fa;

    /// <summary>
    /// Query extensions for <see cref="IAbstractState"/>, the states and modes of a state machine.
    /// </summary>
    public static class StateExtensions
    {
        /// <summary>
        /// Tells whether an element is a state in the narrow sense: not a mode and not a final state.
        /// </summary>
        /// <param name="element">the element</param>
        /// <returns>whether the element is a plain state</returns>
        public static bool IsPlainState(this IAurigaElement? element)
        {
            return element is IState && !(element is IMode) && !(element is IFinalState);
        }

        /// <summary>
        /// The words for the state at an end of a transition, in a message.
        /// </summary>
        /// <param name="end">the end of the reference to the state</param>
        /// <returns>the description of the state, or words that say it is missing or not loaded</returns>
        public static string DescribeState(this ReferenceEnd end)
        {
            if (end.Element != null)
            {
                return end.Element.Describe();
            }

            return end.IsUnloaded ? "a state of a file that is not loaded" : "a missing state";
        }

        /// <summary>
        /// The transitions that arrive at a state and those that leave it.
        /// </summary>
        /// <param name="state">the state</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the number of transitions that arrive and the number that leave</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="state"/> or <paramref name="index"/> is <c>null</c></exception>
        public static (int Incoming, int Outgoing) CountTransitions(this IAbstractState state, IModelIndex index)
        {
            Guard.NotNull(state, nameof(state));
            Guard.NotNull(index, nameof(index));

            return (state.QueryIncoming(index).Count(), state.QueryOutgoing(index).Count());
        }
    }
}
