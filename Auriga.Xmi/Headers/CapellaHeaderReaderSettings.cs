// ------------------------------------------------------------------------------------------------
// <copyright file="CapellaHeaderReaderSettings.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Xmi.Headers
{
    /// <summary>
    /// The limits a <see cref="CapellaHeaderReader"/> enforces, for documents from untrusted sources.
    /// They bound the header, not the document: the read stops after the header, so a document of any
    /// size is accepted as long as its header fits.
    /// </summary>
    public sealed class CapellaHeaderReaderSettings
    {
        /// <summary>
        /// Gets or sets the most characters the reader parses before the header is complete, the XML
        /// declaration, comments and the content it passes over included. Real headers take a few
        /// kilobytes; the limit stops a hostile document from making the reader buffer a huge root tag or
        /// extension. Exceeding it throws a <see cref="System.Xml.XmlException"/>. Defaults to 1,048,576
        /// (1 Mi characters).
        /// </summary>
        public long MaxHeaderSize { get; set; } = 1L << 20;

        /// <summary>
        /// Gets or sets the deepest element nesting the reader accepts, the root element being at depth 0.
        /// The header itself sits within the first three levels; the limit bounds the extensions the reader
        /// passes over to reach it. Exceeding it throws a <see cref="ReadLimitExceededException"/>.
        /// Defaults to 256.
        /// </summary>
        public int MaxElementDepth { get; set; } = 256;
    }
}
