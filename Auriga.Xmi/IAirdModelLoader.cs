// ------------------------------------------------------------------------------------------------
// <copyright file="IAirdModelLoader.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Xmi
{
    using System.Threading;
    using System.Threading.Tasks;

    using Auriga.Xmi.Core.Readers;
    using Auriga.Xmi.Sources;

    /// <summary>
    /// The project-level entry point that loads an on-disk Sirius diagram model — given the <c>.aird</c>
    /// file or the project directory that contains it — into a single, fully reference-resolved Auriga
    /// object graph, transitively loading any <c>.airdfragment</c> files the analysis references and
    /// co-loading the Capella semantic documents the diagrams point into, so the cross-metamodel
    /// <c>target</c> / <c>semanticElements</c> links resolve. The diagram counterpart of
    /// <see cref="ICapellaModelLoader"/>.
    /// </summary>
    public interface IAirdModelLoader
    {
        /// <summary>
        /// Loads the Sirius diagram model identified by <paramref name="path"/>, co-loading the Capella
        /// semantic documents its diagrams reference. The path may be the <c>.aird</c> file itself or the
        /// project directory that contains exactly one such file (the metadata <c>.afm</c> sibling is
        /// ignored; tooling references such as <c>platform:/plugin</c> <c>.odesign</c> links are reported
        /// as unresolved). A directory with no <c>.aird</c> directly in it is not searched: the load fails
        /// with a <see cref="System.IO.FileNotFoundException"/> that names the folders directly below it holding one.
        /// </summary>
        /// <param name="path">the <c>.aird</c> file path, or the project directory path</param>
        /// <returns>
        /// the fully resolved object graph, including any referenced <c>.airdfragment</c>s and the
        /// co-loaded Capella semantic documents
        /// </returns>
        XmiReaderResult Load(string path);

        /// <summary>
        /// Loads the Sirius diagram model at <paramref name="path"/> in a document source, such as a
        /// <see cref="ZipDocumentSource"/>, as <see cref="Load(string)"/> loads it from disk: the path may
        /// be the model file or the directory that holds it, and every referenced document is taken from
        /// the same source. In a source other than the file system, such as an archive, a folder with no
        /// <c>.aird</c> directly in it is taken as a workspace: the <c>.aird</c> beside its main Capella
        /// model is loaded, as <see cref="ICapellaModelLoader"/> finds it. On the file system
        /// (<see cref="FileSystemDocumentSource"/>) such a folder is not searched, as with
        /// <see cref="Load(string)"/>.
        /// </summary>
        /// <param name="source">the source the documents are read from</param>
        /// <param name="path">the model file path, or the project directory path, in the source</param>
        /// <returns>the fully resolved object graph</returns>
        XmiReaderResult Load(IDocumentSource source, string path);

        /// <summary>
        /// Loads the Sirius diagram model identified by <paramref name="path"/> as <see cref="Load(string)"/> does, asynchronously. An
        /// implementation that does not have this method loads it synchronously.
        /// </summary>
        /// <param name="path">the model file path, or the project directory path</param>
        /// <param name="cancellationToken">the token that cancels the load</param>
        /// <returns>a task that completes with the fully resolved object graph</returns>
        /// <exception cref="System.OperationCanceledException">thrown when <paramref name="cancellationToken"/> is cancelled</exception>
        Task<XmiReaderResult> LoadAsync(string path, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            return Task.FromResult(this.Load(path));
        }

        /// <summary>
        /// Loads the Sirius diagram model at <paramref name="path"/> in a document source as
        /// <see cref="Load(IDocumentSource, string)"/> does, asynchronously. An implementation that does not
        /// have this method loads it synchronously.
        /// </summary>
        /// <param name="source">the source the documents are read from</param>
        /// <param name="path">the model file path, or the project directory path, in the source</param>
        /// <param name="cancellationToken">the token that cancels the load</param>
        /// <returns>a task that completes with the fully resolved object graph</returns>
        /// <exception cref="System.OperationCanceledException">thrown when <paramref name="cancellationToken"/> is cancelled</exception>
        Task<XmiReaderResult> LoadAsync(IDocumentSource source, string path, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            return Task.FromResult(this.Load(source, path));
        }
    }
}
