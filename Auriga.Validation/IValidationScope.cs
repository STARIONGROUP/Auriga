// ------------------------------------------------------------------------------------------------
// <copyright file="IValidationScope.cs" company="Starion Group S.A.">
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
    /// The scope the validation services are composed in. Disposing it releases every service built from it.
    /// </summary>
    public interface IValidationScope : IDisposable
    {
    }
}
