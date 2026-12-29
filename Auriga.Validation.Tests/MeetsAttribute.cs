// ------------------------------------------------------------------------------------------------
// <copyright file="MeetsAttribute.cs" company="Starion Group S.A.">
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
    /// Marks a test that shows a model that meets a rule: the rule applies to it and reports nothing.
    /// </summary>
    [AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
    public sealed class MeetsAttribute : Attribute
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MeetsAttribute"/> class.
        /// </summary>
        /// <param name="ruleId">the identifier of the rule</param>
        public MeetsAttribute(string ruleId)
        {
            this.RuleId = ruleId;
        }

        /// <summary>
        /// Gets the identifier of the rule.
        /// </summary>
        public string RuleId { get; }
    }
}
