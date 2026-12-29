// ------------------------------------------------------------------------------------------------
// <copyright file="BreaksAttribute.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Tests
{
    using System;

    /// <summary>
    /// Marks a test that shows a model that breaks a rule. Every rule with a check needs one, and a test with
    /// a <see cref="MeetsAttribute"/>: <see cref="RuleCoverageTestFixture"/> checks that.
    /// </summary>
    [AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
    public sealed class BreaksAttribute : Attribute
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="BreaksAttribute"/> class.
        /// </summary>
        /// <param name="ruleId">the identifier of the rule</param>
        public BreaksAttribute(string ruleId)
        {
            this.RuleId = ruleId;
        }

        /// <summary>
        /// Gets the identifier of the rule.
        /// </summary>
        public string RuleId { get; }
    }
}
