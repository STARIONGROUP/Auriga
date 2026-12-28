// ------------------------------------------------------------------------------------------------
// <copyright file="IXmiReader.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Xmi.Core.Readers
{
    using System.Collections.Generic;
    using System.IO;
    using System.Threading;
    using System.Threading.Tasks;

    using Auriga.Xmi.Sources;

    /// <summary>
    /// Reads an XMI document — a Capella <c>.melodymodeller</c> / <c>.capella</c> semantic model or a
    /// Sirius <c>.aird</c> diagram model — into a fully-typed and reference-resolved Auriga object graph.
    /// </summary>
    /// <remarks>
    /// A read stops with an <see cref="InvalidModelException"/> when the model breaks a rule: an element that
    /// contains itself or is in more than one place, a value that is not valid, or two elements of a Capella
    /// model file with the same ID. <see cref="IXmiReaderSettings.ReadInvalidModels"/> allows the last two. It
    /// also stops with an <see cref="System.InsufficientExecutionStackException"/> when
    /// a document nests its elements too deep for the stack of the current thread. Both also apply to the
    /// fragments and libraries; a fragment that cannot be read for another reason is logged and left out.
    /// <para>
    /// A reader reads one model at a time: it throws an <see cref="System.InvalidOperationException"/> when a read
    /// starts while another one is going on. An <see cref="IXmiReaderFactory"/> gives a reader for each read.
    /// </para>
    /// <para>
    /// An asynchronous read does not block a thread while it waits for a document. It does not move the work
    /// to another thread, and following and resolving the references is work that needs one. A read that is
    /// cancelled throws an <see cref="System.OperationCanceledException"/> and closes the documents it opened; the
    /// reader can be used again. A cancel takes effect as soon as the stream that is read returns data, so a
    /// stream that can wait for a long time, such as that of a network connection, needs a timeout of its own.
    /// </para>
    /// <para>
    /// An asynchronous read never accepts more than 1000 levels of nested elements. It stops earlier, with the same
    /// <see cref="System.InsufficientExecutionStackException"/>, when the stack of the current thread is too small.
    /// </para>
    /// </remarks>
    public interface IXmiReader
    {
        /// <summary>
        /// Reads the XMI document at the supplied path, transitively loading the fragment documents of
        /// the main document's family (<c>.capellafragment</c> / <c>.airdfragment</c>) it references.
        /// </summary>
        /// <param name="path">the path of the <c>.melodymodeller</c> / <c>.capella</c> / <c>.aird</c> file</param>
        /// <returns>the read result</returns>
        XmiReaderResult Read(string path);

        /// <summary>
        /// Reads what <see cref="Read(string)"/> reads, asynchronously. An
        /// implementation that does not have this method reads it synchronously.
        /// </summary>
        /// <param name="path">the path of the main document</param>
        /// <param name="cancellationToken">the token that cancels the read</param>
        /// <returns>a task that completes with the read result</returns>
        /// <exception cref="System.OperationCanceledException">thrown when <paramref name="cancellationToken"/> is cancelled</exception>
        Task<XmiReaderResult> ReadAsync(string path, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            return Task.FromResult(this.Read(path));
        }

        /// <summary>
        /// Reads the XMI document at the supplied path, transitively loading every referenced document
        /// that carries one of the supplied extensions into the same session before the single
        /// reference-resolution pass. Passing the union of both metamodel families (e.g.
        /// <c>.airdfragment</c> + <c>.capella</c> / <c>.capellafragment</c> for an <c>.aird</c> main
        /// document) co-loads the semantic model the diagrams point into, so their cross-metamodel
        /// <c>target</c> / <c>semanticElements</c> hrefs resolve to the co-loaded elements.
        /// </summary>
        /// <param name="path">the path of the main document</param>
        /// <param name="referencedDocumentExtensions">
        /// the file extensions of the referenced documents to load transitively into the session
        /// </param>
        /// <returns>the read result</returns>
        XmiReaderResult Read(string path, IReadOnlyCollection<string> referencedDocumentExtensions);

        /// <summary>
        /// Reads what <see cref="Read(string, IReadOnlyCollection{string})"/> reads, asynchronously. An
        /// implementation that does not have this method reads it synchronously.
        /// </summary>
        /// <param name="path">the path of the main document</param>
        /// <param name="referencedDocumentExtensions">the file extensions of the referenced documents to load transitively into the session</param>
        /// <param name="cancellationToken">the token that cancels the read</param>
        /// <returns>a task that completes with the read result</returns>
        /// <exception cref="System.OperationCanceledException">thrown when <paramref name="cancellationToken"/> is cancelled</exception>
        Task<XmiReaderResult> ReadAsync(string path, IReadOnlyCollection<string> referencedDocumentExtensions, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            return Task.FromResult(this.Read(path, referencedDocumentExtensions));
        }

        /// <summary>
        /// Reads the XMI document at the supplied path in a document source, such as a zip archive,
        /// transitively loading from the same source the fragment documents of the main document's family
        /// and the library projects it references.
        /// </summary>
        /// <param name="source">the source the documents are read from</param>
        /// <param name="path">the path of the main document in the source</param>
        /// <returns>the read result</returns>
        XmiReaderResult Read(IDocumentSource source, string path);

        /// <summary>
        /// Reads what <see cref="Read(IDocumentSource, string)"/> reads, asynchronously. An
        /// implementation that does not have this method reads it synchronously.
        /// </summary>
        /// <param name="source">the source the documents are read from</param>
        /// <param name="path">the path of the main document in the source</param>
        /// <param name="cancellationToken">the token that cancels the read</param>
        /// <returns>a task that completes with the read result</returns>
        /// <exception cref="System.OperationCanceledException">thrown when <paramref name="cancellationToken"/> is cancelled</exception>
        Task<XmiReaderResult> ReadAsync(IDocumentSource source, string path, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            return Task.FromResult(this.Read(source, path));
        }

        /// <summary>
        /// Reads the XMI document at the supplied path in a document source, transitively loading from the
        /// same source every referenced document that carries one of the supplied extensions.
        /// </summary>
        /// <param name="source">the source the documents are read from</param>
        /// <param name="path">the path of the main document in the source</param>
        /// <param name="referencedDocumentExtensions">
        /// the file extensions of the referenced documents to load transitively into the session
        /// </param>
        /// <returns>the read result</returns>
        XmiReaderResult Read(IDocumentSource source, string path, IReadOnlyCollection<string> referencedDocumentExtensions);

        /// <summary>
        /// Reads what <see cref="Read(IDocumentSource, string, IReadOnlyCollection{string})"/> reads, asynchronously. An
        /// implementation that does not have this method reads it synchronously.
        /// </summary>
        /// <param name="source">the source the documents are read from</param>
        /// <param name="path">the path of the main document in the source</param>
        /// <param name="referencedDocumentExtensions">the file extensions of the referenced documents to load transitively into the session</param>
        /// <param name="cancellationToken">the token that cancels the read</param>
        /// <returns>a task that completes with the read result</returns>
        /// <exception cref="System.OperationCanceledException">thrown when <paramref name="cancellationToken"/> is cancelled</exception>
        Task<XmiReaderResult> ReadAsync(IDocumentSource source, string path, IReadOnlyCollection<string> referencedDocumentExtensions, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            return Task.FromResult(this.Read(source, path, referencedDocumentExtensions));
        }

        /// <summary>
        /// Reads the XMI document from the supplied stream.
        /// </summary>
        /// <param name="stream">the stream to read</param>
        /// <param name="documentName">the name of the document (used for diagnostics)</param>
        /// <returns>the read result</returns>
        XmiReaderResult Read(Stream stream, string documentName);

        /// <summary>
        /// Reads what <see cref="Read(Stream, string)"/> reads, asynchronously. An
        /// implementation that does not have this method reads it synchronously.
        /// </summary>
        /// <param name="stream">the stream to read; it is left open</param>
        /// <param name="documentName">the name of the document (used for diagnostics)</param>
        /// <param name="cancellationToken">the token that cancels the read</param>
        /// <returns>a task that completes with the read result</returns>
        /// <exception cref="System.OperationCanceledException">thrown when <paramref name="cancellationToken"/> is cancelled</exception>
        Task<XmiReaderResult> ReadAsync(Stream stream, string documentName, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            return Task.FromResult(this.Read(stream, documentName));
        }
    }
}
