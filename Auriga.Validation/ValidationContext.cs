// ------------------------------------------------------------------------------------------------
// <copyright file="ValidationContext.cs" company="Starion Group S.A.">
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
    using System.Threading;

    using Auriga.Core;
    using Auriga.Extensions;

    /// <summary>
    /// The <see cref="IValidationContext"/> the validator gives to the checks. A test of a check makes one
    /// with <see cref="ModelIndex.Create(Auriga.Core.IAurigaElement, CancellationToken)"/>.
    /// </summary>
    public sealed class ValidationContext : IValidationContext
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ValidationContext"/> class.
        /// </summary>
        /// <param name="index">the index of the model that is validated</param>
        /// <param name="settings">the settings, or <c>null</c> for the defaults</param>
        /// <param name="cancellationToken">cancels the validation</param>
        /// <param name="roots">the elements that the validation was asked for, or <c>null</c> for none</param>
        /// <exception cref="ArgumentNullException">the index is null</exception>
        public ValidationContext(IModelIndex index, ValidationSettings? settings = null, CancellationToken cancellationToken = default, IEnumerable<IAurigaElement>? roots = null)
        {
            this.Roots = roots == null ? Array.Empty<IAurigaElement>() : roots.ToList();
            this.Index = index ?? throw new ArgumentNullException(nameof(index));
            this.Settings = settings ?? new ValidationSettings();
            this.CancellationToken = cancellationToken;
        }

        /// <summary>
        /// Gets the index of the model that is validated.
        /// </summary>
        public IModelIndex Index { get; }

        /// <summary>
        /// Gets the settings of the validation.
        /// </summary>
        public ValidationSettings Settings { get; }

        /// <summary>
        /// Gets the elements that the validation was asked for.
        /// </summary>
        public IReadOnlyList<IAurigaElement> Roots { get; }

        /// <summary>
        /// Gets the token that cancels the validation.
        /// </summary>
        public CancellationToken CancellationToken { get; }
    }
}
