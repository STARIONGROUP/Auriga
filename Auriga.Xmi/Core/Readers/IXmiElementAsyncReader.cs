// ------------------------------------------------------------------------------------------------
// <copyright file="IXmiElementAsyncReader.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Xmi.Core.Readers
{
    using System.Threading;
    using System.Threading.Tasks;
    using System.Xml;

    using Auriga.Core;

    /// <summary>
    /// The contract every per-type XMI reader implements beside <see cref="IXmiElementReader{T}"/>, to read
    /// its element asynchronously. It is an interface of its own, without a type parameter, because a
    /// covariant interface cannot return a task of its type.
    /// </summary>
    public interface IXmiElementAsyncReader
    {
        /// <summary>
        /// Reads the element at the cursor of <paramref name="xmlReader"/> as
        /// <see cref="IXmiElementReader{T}.Read"/> does, without blocking the thread on the document.
        /// </summary>
        /// <param name="xmlReader">the reader positioned on (or just before) the element to read, created with
        /// <see cref="XmlReaderSettings.Async"/></param>
        /// <param name="documentName">the document the element is read from, relative to the model's main
        /// file; recorded as the element's source and used to build its document-scoped cache key</param>
        /// <param name="namespaceUri">the namespace URI in scope for the document being read</param>
        /// <param name="cancellationToken">the token that cancels the read</param>
        /// <returns>a task that completes with the instantiated, populated element, of the type the reader
        /// reads</returns>
        Task<IAurigaElement> ReadAsync(XmlReader xmlReader, string documentName, string namespaceUri, CancellationToken cancellationToken = default);
    }
}
