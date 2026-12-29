// ------------------------------------------------------------------------------------------------
// <copyright file="Violation.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    using Auriga.Core;

    /// <summary>
    /// What a check reports: an element that breaks the rule, and what is wrong with it. The validator adds
    /// the rule and its severity.
    /// </summary>
    public sealed class Violation
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Violation"/> class.
        /// </summary>
        /// <param name="element">the element that breaks the rule</param>
        /// <param name="message">what is wrong with this element</param>
        /// <param name="relatedElements">the other elements the message is about</param>
        /// <exception cref="ArgumentNullException">the element or the message is null</exception>
        public Violation(IAurigaElement element, string message, params IAurigaElement[] relatedElements)
        {
            this.Element = element ?? throw new ArgumentNullException(nameof(element));
            this.Message = message ?? throw new ArgumentNullException(nameof(message));
            this.RelatedElements = relatedElements == null ? Array.Empty<IAurigaElement>() : relatedElements.Where(related => related != null).ToArray();
        }

        /// <summary>
        /// Gets the element that breaks the rule.
        /// </summary>
        public IAurigaElement Element { get; }

        /// <summary>
        /// Gets what is wrong with the element.
        /// </summary>
        public string Message { get; }

        /// <summary>
        /// Gets the other elements the message is about, such as the element at the other end of a link.
        /// </summary>
        public IReadOnlyList<IAurigaElement> RelatedElements { get; }
    }
}
