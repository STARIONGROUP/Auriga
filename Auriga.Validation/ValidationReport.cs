// ------------------------------------------------------------------------------------------------
// <copyright file="ValidationReport.cs" company="Starion Group S.A.">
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

    /// <summary>
    /// The outcome of a validation: where the model breaks a rule, and which rules could not be run.
    /// </summary>
    public sealed class ValidationReport
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ValidationReport"/> class.
        /// </summary>
        /// <param name="results">where the model breaks a rule</param>
        /// <param name="failures">the rules that could not be run</param>
        /// <exception cref="ArgumentNullException">an argument is null</exception>
        public ValidationReport(IReadOnlyList<ValidationResult> results, IReadOnlyList<RuleFailure> failures)
        {
            this.Results = results ?? throw new ArgumentNullException(nameof(results));
            this.Failures = failures ?? throw new ArgumentNullException(nameof(failures));
        }

        /// <summary>
        /// Gets the places where the model breaks a rule, in the order of the elements in the documents.
        /// </summary>
        public IReadOnlyList<ValidationResult> Results { get; }

        /// <summary>
        /// Gets the rules that could not be run, because their check threw an exception.
        /// </summary>
        public IReadOnlyList<RuleFailure> Failures { get; }

        /// <summary>
        /// Gets a value indicating whether a result is an error.
        /// </summary>
        public bool HasErrors => this.Results.Any(result => result.Severity == Severity.Error);
    }
}
