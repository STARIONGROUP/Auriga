// ------------------------------------------------------------------------------------------------
// <copyright file="DiagramReportGenerator.cs" company="Starion Group S.A.">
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
    using System.Linq;
    using System.Text.RegularExpressions;
    using System.Threading;
    using System.Threading.Tasks;

    using Auriga.Reporting.Builders;
    using Auriga.Reporting.Drawing;
    using Auriga.Reporting.Model;
    using Auriga.Xmi;
    using Auriga.Xmi.Core.Readers;
    using Auriga.Xmi.Sources;

    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Logging.Abstractions;

    using SiriusTable = Auriga.Diagram.Table;

    /// <summary>
    /// The default <see cref="IDiagramReportGenerator"/>: composes an <see cref="IAirdModelLoader"/>
    /// and the reporting pipeline per call, so a model's own artwork resolves against the directory
    /// the model was loaded from without the caller wiring it.
    /// </summary>
    public sealed class DiagramReportGenerator : IDiagramReportGenerator
    {
        /// <summary>
        /// The time the name filter may run before it is abandoned. The pattern a wildcard compiles
        /// to cannot backtrack pathologically, but the input is a model's data and the guard costs
        /// nothing.
        /// </summary>
        private static readonly TimeSpan FilterTimeout = TimeSpan.FromSeconds(1);

        /// <summary>
        /// The characters a file name may not carry. Deliberately not
        /// <see cref="Path.GetInvalidFileNameChars"/>, which is the running platform's answer —
        /// Linux objects only to <c>/</c> and NUL, so the same diagram would export as
        /// <c>Overview: pumps.svg</c> there and <c>Overview_ pumps.svg</c> on Windows. Exported
        /// diagrams get shared, committed and opened elsewhere, so the set is fixed at the strictest
        /// of the platforms and a name is the same wherever it was produced.
        /// </summary>
        private static readonly char[] InvalidInAName = { '<', '>', ':', '"', '/', '\\', '|', '?', '*' };

        /// <summary>
        /// The factory every composed service logs through.
        /// </summary>
        private readonly ILoggerFactory loggerFactory;

        /// <summary>
        /// The logger reporting what each run loaded and wrote.
        /// </summary>
        private readonly ILogger<DiagramReportGenerator> logger;

        /// <summary>
        /// Registers the caller's services on the reporting scope of a run, or <c>null</c>.
        /// </summary>
        private readonly Action<ReportingScope>? configureReporting;

        /// <summary>
        /// Registers the caller's services on the reader scope of a run, or <c>null</c>.
        /// </summary>
        private readonly Action<XmiReaderScope>? configureReading;

        /// <summary>
        /// Initializes a new instance of the <see cref="DiagramReportGenerator"/> class.
        /// </summary>
        /// <param name="loggerFactory">the factory the generator and everything it composes log through</param>
        /// <exception cref="ArgumentNullException">the logger factory is null</exception>
        public DiagramReportGenerator(ILoggerFactory loggerFactory)
            : this(loggerFactory, null)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DiagramReportGenerator"/> class that renders,
        /// and reads, with services the caller supplies.
        /// </summary>
        /// <remarks>
        /// Every run composes a new scope and calls the delegate on it, before anything is built from
        /// it. The delegate registers services with the fluent methods of
        /// <see cref="ReportingBuilder"/> or <see cref="XmiReaderBuilder"/> and builds nothing itself.
        /// What it registers replaces what the generator registers: the logger factory, and the
        /// directory of the model as the root of its own images. A service instance it registers is
        /// used by every run and is not disposed.
        /// </remarks>
        /// <example>
        /// <code>
        /// var generator = new DiagramReportGenerator(loggerFactory, reporting => reporting.UsingPalette(palette));
        /// </code>
        /// </example>
        /// <param name="loggerFactory">the factory the generator and everything it composes log through</param>
        /// <param name="configureReporting">registers services on the scope that builds and exports the diagrams, or <c>null</c> for the defaults</param>
        /// <param name="configureReading">registers services on the scope that loads the model, or <c>null</c> for the defaults</param>
        /// <exception cref="ArgumentNullException">the logger factory is null</exception>
        public DiagramReportGenerator(ILoggerFactory loggerFactory, Action<ReportingScope>? configureReporting, Action<XmiReaderScope>? configureReading = null)
        {
            this.loggerFactory = loggerFactory ?? throw new ArgumentNullException(nameof(loggerFactory));
            this.logger = loggerFactory.CreateLogger<DiagramReportGenerator>();
            this.configureReporting = configureReporting;
            this.configureReading = configureReading;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DiagramReportGenerator"/> class that logs
        /// nothing.
        /// </summary>
        public DiagramReportGenerator()
            : this(NullLoggerFactory.Instance)
        {
        }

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
        public IReadOnlyList<FileInfo> Generate(FileInfo aird, DirectoryInfo output, DiagramReportOptions? options = null, IProgress<DiagramReportProgress>? progress = null)
        {
            if (aird == null)
            {
                throw new ArgumentNullException(nameof(aird));
            }

            return this.GenerateCore(aird.Name, FileSystemDocumentSource.Instance, aird.FullName, output, options, progress);
        }

        /// <summary>
        /// Loads the model asynchronously, and builds and writes what
        /// <see cref="Generate(FileInfo, DirectoryInfo, DiagramReportOptions?, IProgress{DiagramReportProgress}?)"/> writes.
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
        public Task<IReadOnlyList<FileInfo>> GenerateAsync(FileInfo aird, DirectoryInfo output, DiagramReportOptions? options = null, IProgress<DiagramReportProgress>? progress = null, CancellationToken cancellationToken = default)
        {
            if (aird == null)
            {
                throw new ArgumentNullException(nameof(aird));
            }

            return this.GenerateCoreAsync(aird.Name, FileSystemDocumentSource.Instance, aird.FullName, output, options, progress, cancellationToken);
        }

        /// <summary>
        /// Loads the model from a document source, such as a <see cref="ZipDocumentSource"/> over an
        /// uploaded archive, builds its representations and writes the requested artifacts, as
        /// <see cref="Generate(FileInfo, DirectoryInfo, DiagramReportOptions?, IProgress{DiagramReportProgress}?)"/>
        /// does from disk. Nothing but the artifacts is written to disk.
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
        public IReadOnlyList<FileInfo> Generate(IDocumentSource source, string path, DirectoryInfo output, DiagramReportOptions? options = null, IProgress<DiagramReportProgress>? progress = null)
        {
            if (source == null)
            {
                throw new ArgumentNullException(nameof(source));
            }

            if (path == null)
            {
                throw new ArgumentNullException(nameof(path));
            }

            return this.GenerateCore(NameOf(path), source, path, output, options, progress);
        }

        /// <summary>
        /// Loads the model asynchronously, and builds and writes what
        /// <see cref="Generate(IDocumentSource, string, DirectoryInfo, DiagramReportOptions?, IProgress{DiagramReportProgress}?)"/> writes.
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
        public Task<IReadOnlyList<FileInfo>> GenerateAsync(IDocumentSource source, string path, DirectoryInfo output, DiagramReportOptions? options = null, IProgress<DiagramReportProgress>? progress = null, CancellationToken cancellationToken = default)
        {
            if (source == null)
            {
                throw new ArgumentNullException(nameof(source));
            }

            if (path == null)
            {
                throw new ArgumentNullException(nameof(path));
            }

            return this.GenerateCoreAsync(NameOf(path), source, path, output, options, progress, cancellationToken);
        }

        /// <summary>
        /// The representations the model holds, without writing anything.
        /// </summary>
        /// <param name="aird">the Sirius <c>.aird</c> file, or the project directory holding exactly one</param>
        /// <param name="options">the options whose name filter narrows the list, or <c>null</c> for all of them</param>
        /// <returns>the representations, in the order the model holds them</returns>
        /// <exception cref="ArgumentNullException">the model path is null</exception>
        /// <exception cref="FileNotFoundException">the path names no readable Sirius model</exception>
        public IReadOnlyList<Diagram> Query(FileInfo aird, DiagramReportOptions? options = null)
        {
            if (aird == null)
            {
                throw new ArgumentNullException(nameof(aird));
            }

            return this.QueryCore(FileSystemDocumentSource.Instance, aird.FullName, options);
        }

        /// <summary>
        /// Loads the model asynchronously, and lists what <see cref="Query(FileInfo, DiagramReportOptions?)"/> lists. The
        /// token is checked while the model is loaded and before each representation is built.
        /// </summary>
        /// <param name="aird">the Sirius <c>.aird</c> file, or the project directory holding exactly one</param>
        /// <param name="options">the options whose <see cref="DiagramReportOptions.NameFilter"/> narrows the list, or <c>null</c> for all of them</param>
        /// <param name="cancellationToken">the token that cancels the run</param>
        /// <returns>a task that completes with the representations, in the order the model holds them</returns>
        /// <exception cref="ArgumentNullException">the model path is null</exception>
        /// <exception cref="FileNotFoundException">the path names no readable Sirius model</exception>
        /// <exception cref="OperationCanceledException">thrown when <paramref name="cancellationToken"/> is cancelled</exception>
        public Task<IReadOnlyList<Diagram>> QueryAsync(FileInfo aird, DiagramReportOptions? options = null, CancellationToken cancellationToken = default)
        {
            if (aird == null)
            {
                throw new ArgumentNullException(nameof(aird));
            }

            return this.QueryCoreAsync(FileSystemDocumentSource.Instance, aird.FullName, options, cancellationToken);
        }

        /// <summary>
        /// The representations a model in a document source holds, without writing anything, as
        /// <see cref="Query(FileInfo, DiagramReportOptions?)"/> lists them from disk.
        /// </summary>
        /// <param name="source">the source the model's documents are read from</param>
        /// <param name="path">the <c>.aird</c> file in the source, the project folder holding it, or a folder of projects whose main model has one beside it</param>
        /// <param name="options">the options whose name filter narrows the list, or <c>null</c> for all of them</param>
        /// <returns>the representations, in the order the model holds them</returns>
        /// <exception cref="ArgumentNullException">the source or the path is null</exception>
        /// <exception cref="FileNotFoundException">the path names no readable Sirius model</exception>
        /// <exception cref="InvalidDataException">the path names no single Sirius model, or a document cannot be read</exception>
        public IReadOnlyList<Diagram> Query(IDocumentSource source, string path, DiagramReportOptions? options = null)
        {
            if (source == null)
            {
                throw new ArgumentNullException(nameof(source));
            }

            if (path == null)
            {
                throw new ArgumentNullException(nameof(path));
            }

            return this.QueryCore(source, path, options);
        }

        /// <summary>
        /// Loads the model asynchronously, and lists what <see cref="Query(IDocumentSource, string, DiagramReportOptions?)"/> lists. The
        /// token is checked while the model is loaded and before each representation is built.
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
        public Task<IReadOnlyList<Diagram>> QueryAsync(IDocumentSource source, string path, DiagramReportOptions? options = null, CancellationToken cancellationToken = default)
        {
            if (source == null)
            {
                throw new ArgumentNullException(nameof(source));
            }

            if (path == null)
            {
                throw new ArgumentNullException(nameof(path));
            }

            return this.QueryCoreAsync(source, path, options, cancellationToken);
        }

        /// <summary>
        /// The export file name of a representation, without an extension, so a representation's
        /// artifacts sort next to each other: its Capella name with filesystem-hostile characters
        /// replaced, suffixed with the uid because Capella allows two representations to share a
        /// name, and the uid alone when no descriptor named it. The same on every platform — see
        /// <see cref="InvalidInAName"/>.
        /// </summary>
        /// <param name="diagram">the representation</param>
        /// <returns>the file name, without an extension</returns>
        /// <exception cref="ArgumentNullException">the representation is null</exception>
        public static string FileNameOf(Diagram diagram)
        {
            if (diagram == null)
            {
                throw new ArgumentNullException(nameof(diagram));
            }

            var name = string.IsNullOrEmpty(diagram.Name)
                ? diagram.Identifier.TrimStart('_')
                : $"{diagram.Name} ({diagram.Identifier.TrimStart('_')})";

            return new string(name
                .Select(character => InvalidInAName.Contains(character) || char.IsControl(character) ? '_' : character)
                .ToArray());
        }

        /// <summary>
        /// The directory a model's own workspace images resolve against: the directory holding the
        /// <c>.aird</c> that was loaded. When a substituted reader does not tell which one that was, it
        /// is taken from the path the caller supplied.
        /// </summary>
        /// <param name="source">the source the model was loaded from</param>
        /// <param name="path">the path the caller supplied: the <c>.aird</c>, or a directory</param>
        /// <param name="session">the read session</param>
        /// <returns>the project directory, or <c>null</c> when there is none</returns>
        private static string? ProjectDirectoryOf(IDocumentSource source, string path, XmiReaderResult session)
        {
            if (session.DocumentPath == null && source.DirectoryExists(path))
            {
                return source.GetFullPath(path);
            }

            return source.GetDirectoryName(session.DocumentPath ?? source.GetFullPath(path));
        }

        /// <summary>
        /// The representations whose name the filter admits, in the order the model holds them.
        /// </summary>
        /// <param name="diagrams">every representation the model built</param>
        /// <param name="options">the options carrying the filter</param>
        /// <returns>the admitted representations</returns>
        private static IReadOnlyList<Diagram> Matching(IReadOnlyList<Diagram> diagrams, DiagramReportOptions options)
        {
            if (string.IsNullOrEmpty(options.NameFilter))
            {
                return diagrams;
            }

            var pattern = "^" + Regex.Escape(options.NameFilter).Replace("\\*", ".*").Replace("\\?", ".") + "$";

            return diagrams
                .Where(diagram => Regex.IsMatch(diagram.Name ?? string.Empty, pattern, RegexOptions.IgnoreCase, FilterTimeout))
                .ToList();
        }

        /// <summary>
        /// Writes one artifact, unless the run is cancelled, and reports the file it produced.
        /// </summary>
        /// <param name="output">the output directory</param>
        /// <param name="name">the extensionless file name</param>
        /// <param name="extension">the extension, which the exporters read the format from</param>
        /// <param name="export">the export to run</param>
        /// <param name="cancellationToken">the token that cancels the run</param>
        /// <returns>the file written</returns>
        private static FileInfo Write(DirectoryInfo output, string name, string extension, Action<string> export, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var path = Path.Combine(output.FullName, name + extension);

            export(path);

            return new FileInfo(path);
        }

        /// <summary>
        /// Loads the Sirius model and the Capella documents its representations reference.
        /// </summary>
        /// <param name="source">the source the documents are read from</param>
        /// <param name="path">the path the caller supplied</param>
        /// <returns>the read session</returns>
        private XmiReaderResult Load(IDocumentSource source, string path)
        {
            using var readers = XmiReaderBuilder.Create().WithLogger(this.loggerFactory);

            this.configureReading?.Invoke(readers);

            return readers.BuildAirdModelLoader().Load(source, path);
        }

        /// <summary>
        /// Loads what <see cref="Load"/> loads, asynchronously.
        /// </summary>
        /// <param name="source">the source the documents are read from</param>
        /// <param name="path">the path the caller supplied</param>
        /// <param name="cancellationToken">the token that cancels the read</param>
        /// <returns>a task that completes with the read session</returns>
        private async Task<XmiReaderResult> LoadAsync(IDocumentSource source, string path, CancellationToken cancellationToken)
        {
            using var readers = XmiReaderBuilder.Create().WithLogger(this.loggerFactory);

            this.configureReading?.Invoke(readers);

            return await readers.BuildAirdModelLoader().LoadAsync(source, path, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// Checks where a run writes to and what it writes, before anything is read.
        /// </summary>
        /// <param name="output">the directory the artifacts are written to</param>
        /// <param name="options">what to write and how, or <c>null</c></param>
        /// <returns>the options of the run</returns>
        private static DiagramReportOptions CheckOptions(DirectoryInfo output, DiagramReportOptions? options)
        {
            if (output == null)
            {
                throw new ArgumentNullException(nameof(output));
            }

            options ??= new DiagramReportOptions();

            if (options.Formats == DiagramFormats.None)
            {
                throw new ArgumentException("No format was requested, so there is nothing to write.", nameof(options));
            }

            return options;
        }

        /// <summary>
        /// Loads a model, builds its representations and writes the requested artifacts.
        /// </summary>
        /// <param name="modelName">the model's name, for progress and the log</param>
        /// <param name="source">the source the model's documents and its own artwork are read from</param>
        /// <param name="path">the path the caller supplied</param>
        /// <param name="output">the directory the artifacts are written to</param>
        /// <param name="options">what to write and how</param>
        /// <param name="progress">receives what the run is doing</param>
        /// <returns>the files written</returns>
        private IReadOnlyList<FileInfo> GenerateCore(string modelName, IDocumentSource source, string path, DirectoryInfo output, DiagramReportOptions? options, IProgress<DiagramReportProgress>? progress)
        {
            options = CheckOptions(output, options);

            progress?.Report(new DiagramReportProgress(DiagramReportStage.Loading, modelName, 0, 0));

            var session = this.Load(source, path);

            using var reporting = this.Compose(source, ProjectDirectoryOf(source, path, session));

            return this.WriteArtifacts(modelName, session, reporting, output, options, progress, CancellationToken.None);
        }

        /// <summary>
        /// Does what <see cref="GenerateCore"/> does, with an asynchronous read.
        /// </summary>
        /// <param name="modelName">the model's name, for progress and the log</param>
        /// <param name="source">the source the model's documents and its own artwork are read from</param>
        /// <param name="path">the path the caller supplied</param>
        /// <param name="output">the directory the artifacts are written to</param>
        /// <param name="options">what to write and how</param>
        /// <param name="progress">receives what the run is doing</param>
        /// <param name="cancellationToken">the token that cancels the run</param>
        /// <returns>a task that completes with the files written</returns>
        private async Task<IReadOnlyList<FileInfo>> GenerateCoreAsync(string modelName, IDocumentSource source, string path, DirectoryInfo output, DiagramReportOptions? options, IProgress<DiagramReportProgress>? progress, CancellationToken cancellationToken)
        {
            options = CheckOptions(output, options);

            progress?.Report(new DiagramReportProgress(DiagramReportStage.Loading, modelName, 0, 0));

            var session = await this.LoadAsync(source, path, cancellationToken).ConfigureAwait(false);

            using var reporting = this.Compose(source, ProjectDirectoryOf(source, path, session));

            return this.WriteArtifacts(modelName, session, reporting, output, options, progress, cancellationToken);
        }

        /// <summary>
        /// Builds the representations of a loaded model and writes the requested artifacts.
        /// </summary>
        /// <param name="modelName">the model's name, for progress and the log</param>
        /// <param name="session">the read session</param>
        /// <param name="reporting">the composed pipeline</param>
        /// <param name="output">the directory the artifacts are written to</param>
        /// <param name="options">what to write and how</param>
        /// <param name="progress">receives what the run is doing</param>
        /// <param name="cancellationToken">the token that cancels the run</param>
        /// <returns>the files written</returns>
        private IReadOnlyList<FileInfo> WriteArtifacts(string modelName, XmiReaderResult session, ReportingScope reporting, DirectoryInfo output, DiagramReportOptions options, IProgress<DiagramReportProgress>? progress, CancellationToken cancellationToken)
        {
            progress?.Report(new DiagramReportProgress(DiagramReportStage.Building, modelName, 0, 0));

            var diagrams = Matching(reporting.BuildDiagramBuilder().BuildAll(session.Elements.Values, cancellationToken), options);

            cancellationToken.ThrowIfCancellationRequested();
            output.Create();

            var written = new List<FileInfo>();
            var svgExporter = reporting.BuildSvgExporter();
            var rasterExporter = reporting.BuildRasterExporter();
            var completed = 0;

            foreach (var diagram in diagrams)
            {
                var name = FileNameOf(diagram);

                progress?.Report(new DiagramReportProgress(DiagramReportStage.Writing, diagram.Name ?? name, completed, diagrams.Count));

                if (options.Formats.HasFlag(DiagramFormats.Svg))
                {
                    written.Add(Write(output, name, ".svg", path => svgExporter.ExportToFile(diagram, path), cancellationToken));
                }

                if (options.Formats.HasFlag(DiagramFormats.Png))
                {
                    written.Add(Write(output, name, ".png", path => rasterExporter.ExportToFile(diagram, path, options.Raster), cancellationToken));
                }

                if (options.Formats.HasFlag(DiagramFormats.Jpeg))
                {
                    written.Add(Write(output, name, ".jpg", path => rasterExporter.ExportToFile(diagram, path, options.Raster), cancellationToken));
                }

                completed++;
                progress?.Report(new DiagramReportProgress(DiagramReportStage.Writing, diagram.Name ?? name, completed, diagrams.Count));
            }

            if (options.Formats.HasFlag(DiagramFormats.Xlsx))
            {
                cancellationToken.ThrowIfCancellationRequested();
                progress?.Report(new DiagramReportProgress(DiagramReportStage.WritingWorkbook, modelName, completed, diagrams.Count));

                written.AddRange(this.WriteWorkbook(session, reporting, output));
            }

            this.logger.LogInformation(
                "Wrote {Count} file(s) for {Diagrams} representation(s) of {Model} to {Output}",
                written.Count,
                diagrams.Count,
                modelName,
                output.FullName);

            return written;
        }

        /// <summary>
        /// The representations of a loaded model that the options admit.
        /// </summary>
        /// <param name="source">the source the model's documents and its own artwork are read from</param>
        /// <param name="path">the path the caller supplied</param>
        /// <param name="options">the options carrying the filter, or <c>null</c></param>
        /// <returns>the representations</returns>
        private IReadOnlyList<Diagram> QueryCore(IDocumentSource source, string path, DiagramReportOptions? options)
        {
            var session = this.Load(source, path);

            return this.BuildMatching(session, source, path, options, CancellationToken.None);
        }

        /// <summary>
        /// Does what <see cref="QueryCore"/> does, with an asynchronous read.
        /// </summary>
        /// <param name="source">the source the model's documents and its own artwork are read from</param>
        /// <param name="path">the path the caller supplied</param>
        /// <param name="options">the options carrying the filter, or <c>null</c></param>
        /// <param name="cancellationToken">the token that cancels the run</param>
        /// <returns>a task that completes with the representations</returns>
        private async Task<IReadOnlyList<Diagram>> QueryCoreAsync(IDocumentSource source, string path, DiagramReportOptions? options, CancellationToken cancellationToken)
        {
            var session = await this.LoadAsync(source, path, cancellationToken).ConfigureAwait(false);

            return this.BuildMatching(session, source, path, options, cancellationToken);
        }

        /// <summary>
        /// Builds the representations of a loaded model that the options admit.
        /// </summary>
        /// <param name="session">the read session</param>
        /// <param name="source">the source the model's own artwork is read from</param>
        /// <param name="path">the path the caller supplied</param>
        /// <param name="options">the options carrying the filter, or <c>null</c></param>
        /// <param name="cancellationToken">the token that cancels the run</param>
        /// <returns>the representations</returns>
        private IReadOnlyList<Diagram> BuildMatching(XmiReaderResult session, IDocumentSource source, string path, DiagramReportOptions? options, CancellationToken cancellationToken)
        {
            using var reporting = this.Compose(source, ProjectDirectoryOf(source, path, session));

            return Matching(reporting.BuildDiagramBuilder().BuildAll(session.Elements.Values, cancellationToken), options ?? new DiagramReportOptions());
        }

        /// <summary>
        /// Composes the reporting pipeline, with the model's own artwork. The caller's services are
        /// registered last, so they replace the others.
        /// </summary>
        /// <param name="source">the source the model's own artwork is read from</param>
        /// <param name="projectRoot">the directory the model's own artwork resolves against, or <c>null</c> to resolve none</param>
        /// <returns>the composed pipeline</returns>
        private ReportingScope Compose(IDocumentSource source, string? projectRoot)
        {
            var reporting = ReportingBuilder.Create().WithLogger(this.loggerFactory);

            if (!string.IsNullOrEmpty(projectRoot))
            {
                reporting.UsingProjectImages(source, projectRoot);
            }

            this.configureReporting?.Invoke(reporting);

            return reporting;
        }

        /// <summary>
        /// The name a path in a document source is reported under: its last segment, or the path
        /// itself for the source's root.
        /// </summary>
        /// <param name="path">the path</param>
        /// <returns>the name</returns>
        private static string NameOf(string path)
        {
            var name = Path.GetFileName(path.TrimEnd('/', '\\'));

            return string.IsNullOrEmpty(name) ? path : name;
        }

        /// <summary>
        /// Writes the model's table representations to one workbook, a worksheet each. A model with
        /// no table writes nothing.
        /// </summary>
        /// <param name="session">the read session</param>
        /// <param name="reporting">the composed pipeline</param>
        /// <param name="output">the output directory</param>
        /// <returns>the workbook written, or nothing</returns>
        private IReadOnlyList<FileInfo> WriteWorkbook(XmiReaderResult session, ReportingScope reporting, DirectoryInfo output)
        {
            var tables = session.Elements.Values.OfType<SiriusTable.IDTable>().ToList();

            if (tables.Count == 0)
            {
                this.logger.LogDebug("The model carries no table representation, so no workbook was written");

                return Array.Empty<FileInfo>();
            }

            var path = Path.Combine(output.FullName, "tables.xlsx");

            reporting.BuildXlsxTableExporter().Export(
                tables.Select((table, index) => new KeyValuePair<string, SiriusTable.IDTable>(WorksheetName(table, index), table)),
                path);

            return new[] { new FileInfo(path) };
        }

        /// <summary>
        /// The worksheet a table takes: its name, or its position when it has none.
        /// </summary>
        /// <param name="table">the table representation</param>
        /// <param name="index">the table's position in the model</param>
        /// <returns>the worksheet name</returns>
        private static string WorksheetName(SiriusTable.IDTable table, int index)
        {
            return string.IsNullOrEmpty(table.Name) ? $"Table {index + 1}" : table.Name!;
        }
    }
}
