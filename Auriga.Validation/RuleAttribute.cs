// ------------------------------------------------------------------------------------------------
// <copyright file="RuleAttribute.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation
{
    using System;

    /// <summary>
    /// Marks a method of a <see cref="RuleChecker"/> as the check of a rule. The method takes the element to
    /// check, whose type decides which elements the rule applies to, and the <see cref="IValidationContext"/>,
    /// and returns a <see cref="Violation"/> for each place where the element breaks the rule.
    /// </summary>
    /// <example>
    /// <code>
    /// [Rule("DCOM_03")]
    /// public IEnumerable&lt;Violation&gt; CheckAllocation(IAbstractFunction function, IValidationContext context)
    /// </code>
    /// </example>
    [AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
    public sealed class RuleAttribute : Attribute
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RuleAttribute"/> class.
        /// </summary>
        /// <param name="id">the identifier of the rule in the <see cref="IRuleCatalogue"/></param>
        public RuleAttribute(string id)
        {
            this.Id = id;
        }

        /// <summary>
        /// Gets the identifier of the rule in the <see cref="IRuleCatalogue"/>.
        /// </summary>
        public string Id { get; }
    }
}
