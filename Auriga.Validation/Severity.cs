// ------------------------------------------------------------------------------------------------
// <copyright file="Severity.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation
{
    /// <summary>
    /// How serious it is that a model breaks a rule.
    /// </summary>
    public enum Severity
    {
        /// <summary>
        /// The result is a remark.
        /// </summary>
        Info = 0,

        /// <summary>
        /// The model is probably not what was meant.
        /// </summary>
        Warning = 1,

        /// <summary>
        /// The model is wrong.
        /// </summary>
        Error = 2,
    }
}
