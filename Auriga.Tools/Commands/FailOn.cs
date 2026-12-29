// ------------------------------------------------------------------------------------------------
// <copyright file="FailOn.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Tools.Commands
{
    /// <summary>
    /// From which severity on a result makes the validate command end with a non-zero exit code.
    /// </summary>
    public enum FailOn
    {
        /// <summary>
        /// The results never change the exit code.
        /// </summary>
        Never = 0,

        /// <summary>
        /// Any result changes the exit code.
        /// </summary>
        Info = 1,

        /// <summary>
        /// A warning or an error changes the exit code.
        /// </summary>
        Warning = 2,

        /// <summary>
        /// An error changes the exit code.
        /// </summary>
        Error = 3,
    }
}
