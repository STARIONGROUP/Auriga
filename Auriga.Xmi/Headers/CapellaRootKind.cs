// ------------------------------------------------------------------------------------------------
// <copyright file="CapellaRootKind.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Xmi.Headers
{
    /// <summary>
    /// The kind of the root element of a Capella semantic document.
    /// </summary>
    public enum CapellaRootKind
    {
        /// <summary>
        /// A <c>capellamodeller::Project</c>: a model that can reference libraries.
        /// </summary>
        Project,

        /// <summary>
        /// A <c>capellamodeller::Library</c>: a model that other models reference, and that can itself
        /// reference libraries.
        /// </summary>
        Library,
    }
}
