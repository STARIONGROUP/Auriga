// ------------------------------------------------------------------------------------------------
// <copyright file="AirdModelLoader.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Xmi
{
    using System;
    using System.IO;
    using System.Linq;
    using System.Threading;
    using System.Threading.Tasks;

    using Auriga.Xmi.Core.Readers;
    using Auriga.Xmi.Sources;

    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Logging.Abstractions;

    /// <summary>
    /// The default <see cref="IAirdModelLoader"/>. It resolves the supplied path to the project's Sirius
    /// diagram file — the file itself, or the single <c>.aird</c> in a project directory — and reads it,
    /// its referenced <c>.airdfragment</c>s <b>and the Capella semantic documents the diagrams point
    /// into</b> through an <see cref="IXmiReader"/>, in one session. Unlike calling
    /// <see cref="IXmiReader.Read(string)"/> directly, it fails fast with a clear exception when the path
    /// does not exist, names a non-diagram file, or names a directory that holds no — or more than one —
    /// <c>.aird</c> file. The diagram counterpart of <see cref="CapellaModelLoader"/>.
    /// </summary>
    /// <remarks>
    /// The <c>.aird</c> root is a multi-root <c>xmi:XMI</c> wrapper whose first typed element is the
    /// <c>viewpoint:DAnalysis</c>; the reader returns that analysis as the graph root. Referenced
    /// sub-analyses (<c>referencedAnalysis</c> hrefs into <c>.airdfragment</c> siblings) are loaded
    /// transitively into the same graph, and so are the <c>.capella</c> / <c>.melodymodeller</c> /
    /// <c>.capellafragment</c> documents the diagram elements href into — the cross-metamodel
    /// <c>target</c> / <c>semanticElements</c> links then resolve to the co-loaded Capella elements.
    /// Tooling references (<c>platform:/plugin</c> <c>.odesign</c> definitions, <c>environment:/</c>
    /// colors) are reported as unresolved. For a diagram-only read without the semantic co-load, use the
    /// raw reader: <c>XmiReaderBuilder.Create().Build().Read(path)</c>.
    /// </remarks>
    public sealed class AirdModelLoader : IAirdModelLoader
    {
        /// <summary>
        /// The extension of a Sirius diagram model file. Matched case-insensitively. An
        /// <c>.airdfragment</c> is deliberately excluded: it is a referenced sub-analysis loaded
        /// transitively, never a project's entry point.
        /// </summary>
        private const string DiagramModelExtension = ".aird";

        /// <summary>
        /// The extensions of the Capella semantic model files, by which the main model of a workspace
        /// folder is found.
        /// </summary>
        private static readonly string[] SemanticModelExtensions = { ".capella", ".melodymodeller" };

        /// <summary>
        /// The diagram model extension, as the list the folder hint takes.
        /// </summary>
        private static readonly string[] DiagramModelExtensions = { DiagramModelExtension };

        /// <summary>
        /// The extensions of the referenced documents a co-loading load follows transitively: the
        /// diagram fragments plus the whole Capella semantic family the diagram elements href into.
        /// </summary>
        private static readonly string[] SemanticCoLoadExtensions =
        {
            ".airdfragment", ".capella", ".melodymodeller", ".capellafragment",
        };

        /// <summary>
        /// The reader that reads the resolved diagram file into the object graph.
        /// </summary>
        private readonly IXmiReader reader;

        /// <summary>
        /// The logger used to report which file was resolved and loaded.
        /// </summary>
        private readonly ILogger<AirdModelLoader> logger;

        /// <summary>
        /// Finds the main model when the loader is given a workspace folder.
        /// </summary>
        private readonly IMainModelLocator mainModelLocator;

        /// <summary>
        /// Initializes a new instance of the <see cref="AirdModelLoader"/> class.
        /// </summary>
        /// <param name="reader">the reader used to read the resolved diagram file</param>
        /// <param name="loggerFactory">the logger factory, or <c>null</c> to disable logging</param>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="reader"/> is <c>null</c></exception>
        /// <param name="mainModelLocator">
        /// finds the main model when the loader is given a workspace folder, or <c>null</c> for a
        /// <see cref="MainModelLocator"/> that logs through <paramref name="loggerFactory"/>
        /// </param>
        public AirdModelLoader(IXmiReader reader, ILoggerFactory? loggerFactory = null, IMainModelLocator? mainModelLocator = null)
        {
            this.reader = reader ?? throw new ArgumentNullException(nameof(reader));
            this.logger = (loggerFactory ?? NullLoggerFactory.Instance).CreateLogger<AirdModelLoader>();
            this.mainModelLocator = mainModelLocator ?? new MainModelLocator(loggerFactory);
        }

        /// <summary>
        /// Loads the Sirius diagram model identified by <paramref name="path"/> (an <c>.aird</c> file or
        /// the project directory that contains one) into a fully resolved object graph, co-loading the
        /// Capella semantic documents the diagrams reference so the cross-metamodel <c>target</c> /
        /// <c>semanticElements</c> links resolve.
        /// </summary>
        /// <param name="path">the <c>.aird</c> file path, or the project directory path</param>
        /// <returns>
        /// the fully resolved object graph, including any referenced <c>.airdfragment</c>s and the
        /// co-loaded Capella semantic documents
        /// </returns>
        /// <exception cref="ArgumentException">thrown when <paramref name="path"/> is null or blank</exception>
        /// <exception cref="FileNotFoundException">
        /// thrown when the path exists as neither a file nor a directory, or a directory holds no
        /// <c>.aird</c> file
        /// </exception>
        /// <exception cref="InvalidDataException">
        /// thrown when the path names a non-diagram file, or a directory holds more than one <c>.aird</c>
        /// file
        /// </exception>
        public XmiReaderResult Load(string path)
        {
            return this.Load(FileSystemDocumentSource.Instance, path);
        }

        /// <summary>
        /// Loads the Sirius diagram model at <paramref name="path"/> in a document source, such as a
        /// <see cref="ZipDocumentSource"/>, exactly as <see cref="Load(string)"/> loads it from disk: the
        /// path may be the model file or the directory that holds it, and every referenced document is
        /// taken from the same source.
        /// </summary>
        /// <param name="source">the source the documents are read from</param>
        /// <param name="path">the model file path, or the project directory path, in the source</param>
        /// <returns>the fully resolved object graph</returns>
        public XmiReaderResult Load(IDocumentSource source, string path)
        {
            var diagramFile = FindDiagramFile(source, path);

            if (diagramFile == null)
            {
                var mainModel = WorkspaceFolder.SearchesBelow(source)
                    ? this.mainModelLocator.Find(source, source.GetFullPath(path), SemanticModelExtensions)
                    : null;

                diagramFile = FindDiagramFileBesideMainModel(source, path, mainModel);
            }

            this.logger.LogInformation("Loading Sirius diagram model (and its referenced semantic documents) from {File}", diagramFile);

            return this.reader.Read(source, diagramFile, SemanticCoLoadExtensions);
        }

        /// <summary>
        /// Loads the Sirius diagram model identified by <paramref name="path"/> as <see cref="Load(string)"/>
        /// does, asynchronously.
        /// </summary>
        /// <param name="path">the <c>.aird</c> file path, or the project directory path</param>
        /// <param name="cancellationToken">the token that cancels the load</param>
        /// <returns>a task that completes with the fully resolved object graph</returns>
        public Task<XmiReaderResult> LoadAsync(string path, CancellationToken cancellationToken = default)
        {
            return this.LoadAsync(FileSystemDocumentSource.Instance, path, cancellationToken);
        }

        /// <summary>
        /// Loads the Sirius diagram model at <paramref name="path"/> in a document source as
        /// <see cref="Load(IDocumentSource, string)"/> does, asynchronously.
        /// </summary>
        /// <param name="source">the source the documents are read from</param>
        /// <param name="path">the model file path, or the project directory path, in the source</param>
        /// <param name="cancellationToken">the token that cancels the load</param>
        /// <returns>a task that completes with the fully resolved object graph</returns>
        public async Task<XmiReaderResult> LoadAsync(IDocumentSource source, string path, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var diagramFile = FindDiagramFile(source, path);

            if (diagramFile == null)
            {
                var mainModel = WorkspaceFolder.SearchesBelow(source)
                    ? await this.mainModelLocator.FindAsync(source, source.GetFullPath(path), SemanticModelExtensions, cancellationToken).ConfigureAwait(false)
                    : null;

                diagramFile = FindDiagramFileBesideMainModel(source, path, mainModel);
            }

            this.logger.LogInformation("Loading Sirius diagram model (and its referenced semantic documents) from {File}", diagramFile);

            return await this.reader.ReadAsync(source, diagramFile, SemanticCoLoadExtensions, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// Resolves the supplied path to the absolute path of an existing <c>.aird</c> file: the file
        /// itself when it is one, or the single <c>.aird</c> directly in a project directory.
        /// </summary>
        /// <param name="source">the source the documents are read from</param>
        /// <param name="path">the <c>.aird</c> file path, or the project directory path</param>
        /// <returns>
        /// the absolute path of the diagram file to read, or <c>null</c> when the path is a directory with no
        /// such file directly in it
        /// </returns>
        private static string? FindDiagramFile(IDocumentSource source, string path)
        {
            if (source == null)
            {
                throw new ArgumentNullException(nameof(source));
            }

            if (string.IsNullOrWhiteSpace(path))
            {
                throw new ArgumentException("The path must be provided.", nameof(path));
            }

            if (source.DirectoryExists(path))
            {
                return FindDiagramFileInDirectory(source, path);
            }

            if (source.FileExists(path))
            {
                var extension = Path.GetExtension(path);
                if (!string.Equals(extension, DiagramModelExtension, StringComparison.OrdinalIgnoreCase))
                {
                    throw new InvalidDataException(
                        $"The file '{path}' is not a Sirius diagram model (expected a {DiagramModelExtension} file).");
                }

                return source.GetFullPath(path);
            }

            throw new FileNotFoundException(
                $"No Sirius diagram file or project directory was found at '{path}'.", path);
        }

        /// <summary>
        /// Finds the single <c>.aird</c> file beside the main Capella model of a workspace folder, in a source
        /// such as an archive. This is looked for once only: when the main model's own folder holds no
        /// <c>.aird</c> either, the model has no diagrams.
        /// </summary>
        /// <param name="source">the source the documents are read from</param>
        /// <param name="directory">the workspace folder</param>
        /// <param name="mainModel">
        /// the absolute path of the main model, or <c>null</c> when there is none. On the file system it is not
        /// looked for: the load stops at the folder given
        /// </param>
        /// <returns>the absolute path of the diagram file</returns>
        /// <exception cref="FileNotFoundException">thrown when no <c>.aird</c> file is found</exception>
        /// <exception cref="InvalidDataException">thrown when the directory of the main model holds more than one</exception>
        private static string FindDiagramFileBesideMainModel(IDocumentSource source, string directory, string? mainModel)
        {
            if (mainModel == null)
            {
                throw new FileNotFoundException(
                    $"The directory '{directory}' contains no Sirius diagram file (a {DiagramModelExtension} file)."
                    + WorkspaceFolder.Hint(source, directory, DiagramModelExtensions));
            }

            var mainModelDirectory = source.GetDirectoryName(mainModel)!;

            return FindDiagramFileInDirectory(source, mainModelDirectory)
                ?? throw new FileNotFoundException(
                    $"No Sirius diagram file (a {DiagramModelExtension} file) lies beside the main model '{mainModel}' of the directory '{directory}'.",
                    mainModel);
        }

        /// <summary>
        /// Finds the single <c>.aird</c> file directly in a directory, without looking below it.
        /// </summary>
        /// <param name="source">the source the documents are read from</param>
        /// <param name="directory">the directory</param>
        /// <returns>the absolute path of the diagram file, or <c>null</c> when the directory holds none</returns>
        /// <exception cref="InvalidDataException">thrown when the directory holds more than one</exception>
        private static string? FindDiagramFileInDirectory(IDocumentSource source, string directory)
        {
            // Enumerate every file and match the extension explicitly rather than passing a "*.aird"
            // search pattern, whose legacy 8.3 short-name matching on Windows would also match unrelated
            // extensions such as .airdfragment.
            var candidates = source.EnumerateFiles(source.GetFullPath(directory))
                .Where(file => string.Equals(Path.GetExtension(file), DiagramModelExtension, StringComparison.OrdinalIgnoreCase))
                .ToList();

            if (candidates.Count > 1)
            {
                var names = string.Join(", ", candidates.Select(Path.GetFileName));
                throw new InvalidDataException(
                    $"The directory '{directory}' contains more than one Sirius diagram file ({names}); load one by its file path.");
            }

            return candidates.Count == 0 ? null : candidates[0];
        }
    }
}
