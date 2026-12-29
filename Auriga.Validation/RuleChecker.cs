// ------------------------------------------------------------------------------------------------
// <copyright file="RuleChecker.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation
{
    using Auriga.Core;

    /// <summary>
    /// The base of a class that holds the checks of the rules for one type of element. Each check is a public
    /// method that carries a <see cref="RuleAttribute"/>:
    /// <c>IEnumerable&lt;Violation&gt; Check(TElement element, IValidationContext context)</c>. The validator
    /// calls it for every element of the type of its first parameter, and of the types derived from it.
    /// </summary>
    /// <remarks>
    /// A checker has no state: one instance checks every model, also at the same time.
    /// </remarks>
    public abstract class RuleChecker
    {
        /// <summary>
        /// Creates what a check reports for an element that breaks its rule.
        /// </summary>
        /// <param name="element">the element that breaks the rule</param>
        /// <param name="message">what is wrong with this element</param>
        /// <param name="relatedElements">the other elements the message is about</param>
        /// <returns>the violation</returns>
        protected static Violation Violation(IAurigaElement element, string message, params IAurigaElement[] relatedElements)
        {
            return new Violation(element, message, relatedElements);
        }
    }
}
