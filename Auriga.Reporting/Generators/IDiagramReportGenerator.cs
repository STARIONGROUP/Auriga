// ------------------------------------------------------------------------------------------------
// <copyright file="IDiagramReportGenerator.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Reporting.Generators
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Threading;
    using System.Threading.Tasks;

    using Auriga.Reporting.Builders;
    using Auriga.Reporting.Model;
    using Auriga.Xmi.Sources;

    /// <summary>
    /// Turns a Capella project into the pictures of its diagrams, in one call: it loads the
    /// <c>.aird</c> and the semantic documents it references, builds every representation into a
    /// <see cref="Diagram"/>, and writes the requested artifacts. The entry point for a caller who
    /// wants the output rather than the object model — the command-line tool binds its options
    /// straight to it.
    /// </summary>
    /// <remarks>
    /// The default <see cref="DiagramReportGenerator"/> composes its services per run, because the
    /// directory a model's own artwork resolves against is only known once the path is in hand, and
    /// a container cannot be reconfigured after it is built. A caller who wants to substitute a
    /// service — a palette, a style resolver, text metrics, an icon registry — therefore gives its
    /// constructor a delegate that registers it on the scope of each run. A caller who wants the
    /// object model as well composes the pipeline with <see cref="ReportingBuilder"/>, and drives
    /// <see cref="IDiagramBuilder"/> and the exporters directly.
    /// </remarks>
    public interface IDiagramReportGenerator
    {
        /// <summary>
        /// Loads the model, builds its representations and writes the requested artifacts.
        /// </summary>
        /// <param name="aird">the Sirius <c>.aird</c> file, or the project directory holding exactly one</param>
        /// <param name="output">the directory the artifacts are written to; created when absent</param>
        /// <param name="options">what to write and how, or <c>null</c> for an SVG and a PNG of every representation</param>
        /// <param name="progress">receives what the run is doing, for a caller with a user waiting on it, or <c>null</c> to report nothing</param>
        /// <returns>the files written, in the order they were produced</returns>
        /// <exception cref="ArgumentNullException">the model path or the output directory is null</exception>
        /// <exception cref="ArgumentException">no format was asked for</exception>
        /// <exception cref="FileNotFoundException">the path names no readable Sirius model</exception>
        IReadOnlyList<FileInfo> Generate(FileInfo aird, DirectoryInfo output, DiagramReportOptions? options = null, IProgress<DiagramReportProgress>? progress = null);

        /// <summary>
        /// Loads the model asynchronously, and builds and writes what
        /// <see cref="Generate(FileInfo, DirectoryInfo, DiagramReportOptions?, IProgress{DiagramReportProgress}?)"/> writes. An
        /// implementation that does not have this method does all of it synchronously.
        /// </summary>
        /// <remarks>
        /// Only the loading is asynchronous: building and writing the diagrams is work that needs a thread. The token
        /// is checked while the model is loaded, before each representation is built and before each file is written,
        /// so a file is either complete or not there. The files that were written before the cancel stay.
        /// </remarks>
        /// <param name="aird">the Sirius <c>.aird</c> file, or the project directory holding exactly one</param>
        /// <param name="output">the directory the artifacts are written to; created when absent</param>
        /// <param name="options">what to write and how, or <c>null</c> for an SVG and a PNG of every representation</param>
        /// <param name="progress">receives what the run is doing, or <c>null</c> to report nothing</param>
        /// <param name="cancellationToken">the token that cancels the run</param>
        /// <returns>a task that completes with the files written, in the order they were produced</returns>
        /// <exception cref="ArgumentNullException">the model path or the output directory is null</exception>
        /// <exception cref="ArgumentException">no format was asked for</exception>
        /// <exception cref="FileNotFoundException">the path names no readable Sirius model</exception>
        /// <exception cref="OperationCanceledException">thrown when <paramref name="cancellationToken"/> is cancelled</exception>
        Task<IReadOnlyList<FileInfo>> GenerateAsync(FileInfo aird, DirectoryInfo output, DiagramReportOptions? options = null, IProgress<DiagramReportProgress>? progress = null, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            return Task.FromResult(this.Generate(aird, output, options, progress));
        }

        /// <summary>
        /// Loads the model from a document source, such as a <see cref="ZipDocumentSource"/> over an
        /// uploaded archive, builds its representations and writes the requested artifacts. Nothing
        /// but the artifacts is written to disk.
        /// </summary>
        /// <remarks>
        /// The artwork a project carries itself (a workspace image inside the project) is read from the
        /// source as well, so the source must stay open until the call returns.
        /// </remarks>
        /// <param name="source">the source the model's documents are read from</param>
        /// <param name="path">the <c>.aird</c> file in the source, the project folder holding it, or a folder of projects whose main model has one beside it</param>
        /// <param name="output">the directory the artifacts are written to; created when absent</param>
        /// <param name="options">what to write and how, or <c>null</c> for an SVG and a PNG of every representation</param>
        /// <param name="progress">receives what the run is doing, or <c>null</c> to report nothing</param>
        /// <returns>the files written, in the order they were produced</returns>
        /// <exception cref="ArgumentNullException">the source, the path or the output directory is null</exception>
        /// <exception cref="ArgumentException">no format was asked for</exception>
        /// <exception cref="FileNotFoundException">the path names no readable Sirius model</exception>
        /// <exception cref="InvalidDataException">the path names no single Sirius model, or a document cannot be read</exception>
        IReadOnlyList<FileInfo> Generate(IDocumentSource source, string path, DirectoryInfo output, DiagramReportOptions? options = null, IProgress<DiagramReportProgress>? progress = null);

        /// <summary>
        /// Loads the model asynchronously, and builds and writes what
        /// <see cref="Generate(IDocumentSource, string, DirectoryInfo, DiagramReportOptions?, IProgress{DiagramReportProgress}?)"/> writes. An
        /// implementation that does not have this method does all of it synchronously.
        /// </summary>
        /// <remarks>
        /// Only the loading is asynchronous: building and writing the diagrams is work that needs a thread. The token
        /// is checked while the model is loaded, before each representation is built and before each file is written,
        /// so a file is either complete or not there. The files that were written before the cancel stay.
        /// </remarks>
        /// <param name="source">the source the model's documents are read from. It must stay open until the task is completed</param>
        /// <param name="path">the <c>.aird</c> file in the source, the project folder holding it, or a folder of projects whose main model has one beside it</param>
        /// <param name="output">the directory the artifacts are written to; created when absent</param>
        /// <param name="options">what to write and how, or <c>null</c> for an SVG and a PNG of every representation</param>
        /// <param name="progress">receives what the run is doing, or <c>null</c> to report nothing</param>
        /// <param name="cancellationToken">the token that cancels the run</param>
        /// <returns>a task that completes with the files written, in the order they were produced</returns>
        /// <exception cref="ArgumentNullException">the source, the path or the output directory is null</exception>
        /// <exception cref="ArgumentException">no format was asked for</exception>
        /// <exception cref="FileNotFoundException">the path names no readable Sirius model</exception>
        /// <exception cref="InvalidDataException">the path names no single Sirius model, or a document cannot be read</exception>
        /// <exception cref="OperationCanceledException">thrown when <paramref name="cancellationToken"/> is cancelled</exception>
        Task<IReadOnlyList<FileInfo>> GenerateAsync(IDocumentSource source, string path, DirectoryInfo output, DiagramReportOptions? options = null, IProgress<DiagramReportProgress>? progress = null, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            return Task.FromResult(this.Generate(source, path, output, options, progress));
        }

        /// <summary>
        /// The representations the model holds, without writing anything — what a caller shows
        /// before choosing what to export.
        /// </summary>
        /// <param name="aird">the Sirius <c>.aird</c> file, or the project directory holding exactly one</param>
        /// <param name="options">the options whose <see cref="DiagramReportOptions.NameFilter"/> narrows the list, or <c>null</c> for all of them</param>
        /// <returns>the representations, in the order the model holds them</returns>
        /// <exception cref="ArgumentNullException">the model path is null</exception>
        /// <exception cref="FileNotFoundException">the path names no readable Sirius model</exception>
        IReadOnlyList<Diagram> Query(FileInfo aird, DiagramReportOptions? options = null);

        /// <summary>
        /// Loads the model asynchronously, and lists what <see cref="Query(FileInfo, DiagramReportOptions?)"/> lists. The
        /// token is checked while the model is loaded and before each representation is built. An
        /// implementation that does not have this method does all of it synchronously.
        /// </summary>
        /// <param name="aird">the Sirius <c>.aird</c> file, or the project directory holding exactly one</param>
        /// <param name="options">the options whose <see cref="DiagramReportOptions.NameFilter"/> narrows the list, or <c>null</c> for all of them</param>
        /// <param name="cancellationToken">the token that cancels the run</param>
        /// <returns>a task that completes with the representations, in the order the model holds them</returns>
        /// <exception cref="ArgumentNullException">the model path is null</exception>
        /// <exception cref="FileNotFoundException">the path names no readable Sirius model</exception>
        /// <exception cref="OperationCanceledException">thrown when <paramref name="cancellationToken"/> is cancelled</exception>
        Task<IReadOnlyList<Diagram>> QueryAsync(FileInfo aird, DiagramReportOptions? options = null, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            return Task.FromResult(this.Query(aird, options));
        }

        /// <summary>
        /// The representations a model in a document source holds, without writing anything.
        /// </summary>
        /// <param name="source">the source the model's documents are read from</param>
        /// <param name="path">the <c>.aird</c> file in the source, the project folder holding it, or a folder of projects whose main model has one beside it</param>
        /// <param name="options">the options whose <see cref="DiagramReportOptions.NameFilter"/> narrows the list, or <c>null</c> for all of them</param>
        /// <returns>the representations, in the order the model holds them</returns>
        /// <exception cref="ArgumentNullException">the source or the path is null</exception>
        /// <exception cref="FileNotFoundException">the path names no readable Sirius model</exception>
        /// <exception cref="InvalidDataException">the path names no single Sirius model, or a document cannot be read</exception>
        IReadOnlyList<Diagram> Query(IDocumentSource source, string path, DiagramReportOptions? options = null);

        /// <summary>
        /// Loads the model asynchronously, and lists what <see cref="Query(IDocumentSource, string, DiagramReportOptions?)"/> lists. The
        /// token is checked while the model is loaded and before each representation is built. An
        /// implementation that does not have this method does all of it synchronously.
        /// </summary>
        /// <param name="source">the source the model's documents are read from. It must stay open until the task is completed</param>
        /// <param name="path">the <c>.aird</c> file in the source, the project folder holding it, or a folder of projects whose main model has one beside it</param>
        /// <param name="options">the options whose <see cref="DiagramReportOptions.NameFilter"/> narrows the list, or <c>null</c> for all of them</param>
        /// <param name="cancellationToken">the token that cancels the run</param>
        /// <returns>a task that completes with the representations, in the order the model holds them</returns>
        /// <exception cref="ArgumentNullException">the source or the path is null</exception>
        /// <exception cref="FileNotFoundException">the path names no readable Sirius model</exception>
        /// <exception cref="InvalidDataException">the path names no single Sirius model, or a document cannot be read</exception>
        /// <exception cref="OperationCanceledException">thrown when <paramref name="cancellationToken"/> is cancelled</exception>
        Task<IReadOnlyList<Diagram>> QueryAsync(IDocumentSource source, string path, DiagramReportOptions? options = null, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            return Task.FromResult(this.Query(source, path, options));
        }
    }
}
