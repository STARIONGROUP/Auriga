// ------------------------------------------------------------------------------------------------
// <copyright file="ICapellaHeaderReader.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Xmi.Headers
{
    using System.IO;
    using System.Threading;
    using System.Threading.Tasks;

    /// <summary>
    /// Reads the header of a Capella semantic document (<c>.capella</c> or <c>.melodymodeller</c>) from a
    /// stream, without loading the model: the read stops once the header is known, so its cost does not
    /// depend on the size of the rest of the document.
    /// </summary>
    public interface ICapellaHeaderReader
    {
        /// <summary>
        /// Reads the header of the Capella semantic document on the supplied stream, asynchronously. The
        /// stream is read from its current position and is left open. The XML parser reads ahead, so the
        /// stream's position afterwards is somewhere past the header: rewind a seekable stream before
        /// using it again.
        /// </summary>
        /// <param name="stream">the stream holding the document</param>
        /// <param name="cancellationToken">the token that cancels the read</param>
        /// <returns>a task that completes with the header</returns>
        /// <exception cref="System.ArgumentNullException">thrown when <paramref name="stream"/> is <c>null</c></exception>
        /// <exception cref="ReadLimitExceededException">thrown when elements are nested deeper than the configured limit</exception>
        /// <exception cref="InvalidDataException">thrown when the root is not a Capella project or library</exception>
        /// <exception cref="System.Xml.XmlException">thrown when the document is not well-formed XML, declares a DTD, or its header exceeds the configured size</exception>
        /// <exception cref="System.OperationCanceledException">thrown when <paramref name="cancellationToken"/> is cancelled</exception>
        Task<CapellaHeader> ReadAsync(Stream stream, CancellationToken cancellationToken = default);
    }
}
