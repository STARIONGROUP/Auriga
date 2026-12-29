// ------------------------------------------------------------------------------------------------
// <copyright file="IValidationContext.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation
{
    using System.Collections.Generic;
    using System.Threading;

    using Auriga.Core;
    using Auriga.Extensions;

    /// <summary>
    /// What a check gets next to the element: the index of the model, the settings and the token that cancels
    /// the validation.
    /// </summary>
    public interface IValidationContext
    {
        /// <summary>
        /// Gets the index of the model that is validated.
        /// </summary>
        IModelIndex Index { get; }

        /// <summary>
        /// Gets the settings of the validation.
        /// </summary>
        ValidationSettings Settings { get; }

        /// <summary>
        /// Gets the elements that the validation was asked for. Each is validated with everything it
        /// contains. A rule that is checked once for a whole model uses this to know whether the model, or
        /// only a part of it, is being validated.
        /// </summary>
        IReadOnlyList<IAurigaElement> Roots { get; }

        /// <summary>
        /// Gets the token that cancels the validation. The validator checks it between two elements; a check
        /// that does a lot of work for one element can check it as well.
        /// </summary>
        CancellationToken CancellationToken { get; }
    }
}
