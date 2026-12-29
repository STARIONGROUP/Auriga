// ------------------------------------------------------------------------------------------------
// <copyright file="RuleFailure.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation
{
    using System;

    using Auriga.Core;

    /// <summary>
    /// A rule that could not be run: its check threw an exception. The rule was not checked for the elements
    /// after this one, and the report has no results of the rule.
    /// </summary>
    public sealed class RuleFailure
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RuleFailure"/> class.
        /// </summary>
        /// <param name="rule">the rule that could not be run</param>
        /// <param name="element">the element that was checked when the exception was thrown</param>
        /// <param name="exception">the exception</param>
        /// <exception cref="ArgumentNullException">an argument is null</exception>
        public RuleFailure(RuleDefinition rule, IAurigaElement element, Exception exception)
        {
            this.Rule = rule ?? throw new ArgumentNullException(nameof(rule));
            this.Element = element ?? throw new ArgumentNullException(nameof(element));
            this.Exception = exception ?? throw new ArgumentNullException(nameof(exception));
        }

        /// <summary>
        /// Gets the rule that could not be run.
        /// </summary>
        public RuleDefinition Rule { get; }

        /// <summary>
        /// Gets the element that was checked when the exception was thrown.
        /// </summary>
        public IAurigaElement Element { get; }

        /// <summary>
        /// Gets the exception the check threw.
        /// </summary>
        public Exception Exception { get; }
    }
}
