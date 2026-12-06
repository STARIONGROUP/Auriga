// ------------------------------------------------------------------------------------------------
// <copyright file="CapellaLibraryReference.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Xmi.Headers
{
    using Auriga.Model.Libraries;

    /// <summary>
    /// A <c>libraries::LibraryReference</c>: a library the model uses, as written in the document. The
    /// library itself is not read.
    /// </summary>
    public sealed class CapellaLibraryReference
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CapellaLibraryReference"/> class.
        /// </summary>
        /// <param name="id">the reference's <c>id</c>, or <c>null</c> when the document carries none</param>
        /// <param name="library">the target of the reference as written, or <c>null</c> when absent</param>
        /// <param name="accessPolicy">the access policy, or <c>null</c> when its literal is not recognised</param>
        public CapellaLibraryReference(string? id, string? library, AccessPolicy? accessPolicy)
        {
            this.Id = id;
            this.Library = library;
            this.AccessPolicy = accessPolicy;
        }

        /// <summary>
        /// Gets the reference's <c>id</c>, or <c>null</c> when the document carries none.
        /// </summary>
        public string? Id { get; }

        /// <summary>
        /// Gets the target of the reference as written in the document, without EMF's type prefix: the
        /// URI of the library's <c>ModelInformation</c>, such as
        /// <c>../MyLibrary/MyLibrary.capella#&lt;id&gt;</c> or
        /// <c>platform:/resource/MyLibrary/MyLibrary.capella#&lt;id&gt;</c>. It is <c>null</c> when the
        /// document carries no target.
        /// </summary>
        public string? Library { get; }

        /// <summary>
        /// Gets the access policy. EMF omits the default, so an absent policy reads as
        /// <see cref="Auriga.Model.Libraries.AccessPolicy.ReadOnly"/>; it is <c>null</c> when the
        /// document carries a literal Auriga does not recognise.
        /// </summary>
        public AccessPolicy? AccessPolicy { get; }
    }
}
