// ------------------------------------------------------------------------------------------------
// <copyright file="CapellaModelInformation.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Xmi.Headers
{
    using System;
    using System.Collections.Generic;

    /// <summary>
    /// The <c>libraries::ModelInformation</c> extension of a Capella project or library: the libraries it
    /// references.
    /// </summary>
    public sealed class CapellaModelInformation
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CapellaModelInformation"/> class.
        /// </summary>
        /// <param name="id">the extension's <c>id</c>, or <c>null</c> when the document carries none</param>
        /// <param name="libraryReferences">the library references, in document order</param>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="libraryReferences"/> is <c>null</c></exception>
        public CapellaModelInformation(string? id, IReadOnlyList<CapellaLibraryReference> libraryReferences)
        {
            this.Id = id;
            this.LibraryReferences = libraryReferences ?? throw new ArgumentNullException(nameof(libraryReferences));
        }

        /// <summary>
        /// Gets the extension's <c>id</c>, or <c>null</c> when the document carries none. Another model's
        /// <see cref="CapellaLibraryReference.Library"/> points at this <c>id</c>.
        /// </summary>
        public string? Id { get; }

        /// <summary>
        /// Gets the library references (<c>ownedReferences</c>), in document order; empty when the model
        /// references no library.
        /// </summary>
        public IReadOnlyList<CapellaLibraryReference> LibraryReferences { get; }
    }
}
