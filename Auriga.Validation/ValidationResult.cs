// ------------------------------------------------------------------------------------------------
// <copyright file="ValidationResult.cs" company="Starion Group S.A.">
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

    using Auriga.Core;

    /// <summary>
    /// A place where a model breaks a rule.
    /// </summary>
    public sealed class ValidationResult
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ValidationResult"/> class.
        /// </summary>
        /// <param name="rule">the rule that is broken</param>
        /// <param name="severity">how serious that is</param>
        /// <param name="message">what is wrong with the element</param>
        /// <param name="element">the element that breaks the rule</param>
        /// <param name="relatedElements">the other elements the message is about, or <c>null</c> for none</param>
        /// <exception cref="ArgumentNullException">the rule, the message or the element is null</exception>
        public ValidationResult(RuleDefinition rule, Severity severity, string message, IAurigaElement element, IReadOnlyList<IAurigaElement>? relatedElements = null)
        {
            this.RelatedElements = relatedElements ?? Array.Empty<IAurigaElement>();
            this.Rule = rule ?? throw new ArgumentNullException(nameof(rule));
            this.Severity = severity;
            this.Message = message ?? throw new ArgumentNullException(nameof(message));
            this.Element = element ?? throw new ArgumentNullException(nameof(element));
        }

        /// <summary>
        /// Gets the rule that is broken.
        /// </summary>
        public RuleDefinition Rule { get; }

        /// <summary>
        /// Gets how serious it is: the severity of the rule, or the one the settings give it.
        /// </summary>
        public Severity Severity { get; }

        /// <summary>
        /// Gets what is wrong with the element.
        /// </summary>
        public string Message { get; }

        /// <summary>
        /// Gets the element that breaks the rule.
        /// </summary>
        public IAurigaElement Element { get; }

        /// <summary>
        /// Gets the other elements the message is about, such as the element at the other end of a link.
        /// </summary>
        public IReadOnlyList<IAurigaElement> RelatedElements { get; }

        /// <summary>
        /// Gets the document the element is in, relative to the main file of the model, or <c>null</c> for an
        /// element that was made in memory.
        /// </summary>
        public string? Document => this.Element.QueryDocument();

        /// <summary>
        /// Returns the severity, the rule and the message.
        /// </summary>
        /// <returns>the text</returns>
        public override string ToString()
        {
            return $"{this.Severity} {this.Rule.Id}: {this.Message}";
        }
    }
}
