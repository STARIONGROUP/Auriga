// ------------------------------------------------------------------------------------------------
// <copyright file="CapellaModelLoader.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Xmi
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Threading;
    using System.Threading.Tasks;

    using Auriga.Xmi.Core.Readers;
    using Auriga.Xmi.Sources;

    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Logging.Abstractions;

    /// <summary>
    /// The default <see cref="ICapellaModelLoader"/>. It resolves the supplied path to the project's
    /// semantic model file — the file itself, or the single <c>.capella</c> / <c>.melodymodeller</c> in a
    /// project directory — and reads it (and its referenced fragments) through an <see cref="IXmiReader"/>.
    /// Unlike calling <see cref="IXmiReader.Read(string)"/> directly, it fails fast with a clear exception
    /// when the path does not exist, names a non-model file, or names a directory that holds no — or more
    /// than one — semantic model file.
    /// </summary>
    /// <remarks>
    /// In current Capella the <c>.capella</c> file is itself the semantic model root (a
    /// <c>capellamodeller::Project</c>); there is no separate descriptor indirection, so resolving a
    /// project directory means finding that one semantic file. The diagram <c>.aird</c> and metadata
    /// <c>.afm</c> siblings are out of scope and ignored. In a source other than the file system, such as
    /// an archive, a folder with no semantic model file directly in it is a workspace of projects: the
    /// main model is the one below it that no other model references as a library, preferring a project
    /// to a library when that leaves more than one. On the file system such a folder is not searched.
    /// </remarks>
    public sealed class CapellaModelLoader : ICapellaModelLoader
    {
        /// <summary>
        /// The extensions of a Capella semantic model file — the current <c>.capella</c> and the legacy
        /// <c>.melodymodeller</c>. Matched case-insensitively. A <c>.capellafragment</c> is deliberately
        /// excluded: it is a contained subtree loaded transitively, never a project's entry point.
        /// </summary>
        private static readonly string[] SemanticModelExtensions = { ".capella", ".melodymodeller" };

        /// <summary>
        /// The reader that reads the resolved semantic model file into the object graph.
        /// </summary>
        private readonly IXmiReader reader;

        /// <summary>
        /// The logger used to report which file was resolved and loaded.
        /// </summary>
        private readonly ILogger<CapellaModelLoader> logger;

        /// <summary>
        /// Finds the main model when the loader is given a workspace folder.
        /// </summary>
        private readonly IMainModelLocator mainModelLocator;

        /// <summary>
        /// Initializes a new instance of the <see cref="CapellaModelLoader"/> class.
        /// </summary>
        /// <param name="reader">the reader used to read the resolved semantic model file</param>
        /// <param name="loggerFactory">the logger factory, or <c>null</c> to disable logging</param>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="reader"/> is <c>null</c></exception>
        /// <param name="mainModelLocator">
        /// finds the main model when the loader is given a workspace folder, or <c>null</c> for a
        /// <see cref="MainModelLocator"/> that logs through <paramref name="loggerFactory"/>
        /// </param>
        public CapellaModelLoader(IXmiReader reader, ILoggerFactory? loggerFactory = null, IMainModelLocator? mainModelLocator = null)
        {
            this.reader = reader ?? throw new ArgumentNullException(nameof(reader));
            this.logger = (loggerFactory ?? NullLoggerFactory.Instance).CreateLogger<CapellaModelLoader>();
            this.mainModelLocator = mainModelLocator ?? new MainModelLocator(loggerFactory);
        }

        /// <summary>
        /// Loads the Capella project identified by <paramref name="path"/> (a semantic model file or the
        /// project directory that contains one) into a fully resolved object graph.
        /// </summary>
        /// <param name="path">the semantic model file path, or the project directory path</param>
        /// <returns>the fully resolved object graph, including any referenced fragments</returns>
        /// <exception cref="ArgumentException">thrown when <paramref name="path"/> is null or blank</exception>
        /// <exception cref="FileNotFoundException">
        /// thrown when the path exists as neither a file nor a directory, or a directory holds no semantic
        /// model file
        /// </exception>
        /// <exception cref="InvalidDataException">
        /// thrown when the path names a non-model file, a directory holds more than one semantic model
        /// file, or the model's root namespace is not a known Capella metamodel version
        /// </exception>
        public XmiReaderResult Load(string path)
        {
            return this.Load(FileSystemDocumentSource.Instance, path);
        }

        /// <summary>
        /// Loads the Capella project at <paramref name="path"/> in a document source, such as a
        /// <see cref="ZipDocumentSource"/>, exactly as <see cref="Load(string)"/> loads it from disk: the
        /// path may be the model file or the directory that holds it, and every referenced document is
        /// taken from the same source.
        /// </summary>
        /// <param name="source">the source the documents are read from</param>
        /// <param name="path">the model file path, or the project directory path, in the source</param>
        /// <returns>the fully resolved object graph</returns>
        public XmiReaderResult Load(IDocumentSource source, string path)
        {
            var modelFile = FindModelFile(source, path);

            if (modelFile == null && WorkspaceFolder.SearchesBelow(source))
            {
                modelFile = this.mainModelLocator.Find(source, source.GetFullPath(path), SemanticModelExtensions);
            }

            if (modelFile == null)
            {
                throw CreateNoModelFileException(source, path);
            }

            this.logger.LogInformation("Loading Capella project from semantic model file {File}", modelFile);

            return this.reader.Read(source, modelFile);
        }

        /// <summary>
        /// Loads the Capella project identified by <paramref name="path"/> as <see cref="Load(string)"/> does,
        /// asynchronously.
        /// </summary>
        /// <param name="path">the semantic model file path, or the project directory path</param>
        /// <param name="cancellationToken">the token that cancels the load</param>
        /// <returns>a task that completes with the fully resolved object graph, including any referenced fragments</returns>
        public Task<XmiReaderResult> LoadAsync(string path, CancellationToken cancellationToken = default)
        {
            return this.LoadAsync(FileSystemDocumentSource.Instance, path, cancellationToken);
        }

        /// <summary>
        /// Loads the Capella project at <paramref name="path"/> in a document source as
        /// <see cref="Load(IDocumentSource, string)"/> does, asynchronously.
        /// </summary>
        /// <param name="source">the source the documents are read from</param>
        /// <param name="path">the model file path, or the project directory path, in the source</param>
        /// <param name="cancellationToken">the token that cancels the load</param>
        /// <returns>a task that completes with the fully resolved object graph</returns>
        public async Task<XmiReaderResult> LoadAsync(IDocumentSource source, string path, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var modelFile = FindModelFile(source, path);

            if (modelFile == null && WorkspaceFolder.SearchesBelow(source))
            {
                modelFile = await this.mainModelLocator.FindAsync(source, source.GetFullPath(path), SemanticModelExtensions, cancellationToken).ConfigureAwait(false);
            }

            if (modelFile == null)
            {
                throw CreateNoModelFileException(source, path);
            }

            this.logger.LogInformation("Loading Capella project from semantic model file {File}", modelFile);

            return await this.reader.ReadAsync(source, modelFile, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// Resolves the supplied path to the absolute path of an existing semantic model file: the file
        /// itself when it is one, or the single semantic model file directly in a project directory.
        /// </summary>
        /// <param name="source">the source the documents are read from</param>
        /// <param name="path">the semantic model file path, or the project directory path</param>
        /// <returns>
        /// the absolute path of the semantic model file to read, or <c>null</c> when the path is a directory
        /// with no such file directly in it. When the source is not the file system, the main model of the
        /// workspace below it is then loaded
        /// </returns>
        private static string? FindModelFile(IDocumentSource source, string path)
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
                return FindModelFileInDirectory(source, path);
            }

            if (source.FileExists(path))
            {
                var extension = Path.GetExtension(path);
                if (!SemanticModelExtensions.Contains(extension, StringComparer.OrdinalIgnoreCase))
                {
                    throw new InvalidDataException(
                        $"The file '{path}' is not a Capella semantic model (expected a {DescribeExtensions()} file).");
                }

                return source.GetFullPath(path);
            }

            throw new FileNotFoundException(
                $"No Capella model file or project directory was found at '{path}'.", path);
        }

        /// <summary>
        /// Finds the single semantic model file directly in the supplied project directory.
        /// </summary>
        /// <param name="source">the source the documents are read from</param>
        /// <param name="directory">the project directory</param>
        /// <returns>the absolute path of the semantic model file, or <c>null</c> when the directory holds none</returns>
        /// <exception cref="InvalidDataException">thrown when the directory holds more than one</exception>
        private static string? FindModelFileInDirectory(IDocumentSource source, string directory)
        {
            // Enumerate every file and match the extension explicitly rather than passing a "*.capella"
            // search pattern, whose legacy 8.3 short-name matching on Windows would also match unrelated
            // extensions such as .capellafragment.
            var candidates = source.EnumerateFiles(source.GetFullPath(directory))
                .Where(file => SemanticModelExtensions.Contains(Path.GetExtension(file), StringComparer.OrdinalIgnoreCase))
                .ToList();

            if (candidates.Count > 1)
            {
                var names = string.Join(", ", candidates.Select(Path.GetFileName));
                throw new InvalidDataException(
                    $"The directory '{directory}' contains more than one Capella semantic model file ({names}); load one by its file path.");
            }

            return candidates.Count == 0 ? null : candidates[0];
        }

        /// <summary>
        /// Creates the exception for a directory in which no semantic model file is found.
        /// </summary>
        /// <param name="source">the source the documents are read from</param>
        /// <param name="directory">the directory</param>
        /// <returns>the exception to throw</returns>
        private static FileNotFoundException CreateNoModelFileException(IDocumentSource source, string directory)
        {
            return new FileNotFoundException(
                $"The directory '{directory}' contains no Capella semantic model file (a {DescribeExtensions()} file)."
                + WorkspaceFolder.Hint(source, directory, SemanticModelExtensions));
        }

        /// <summary>
        /// Describes the accepted semantic model extensions for use in an error message (e.g.
        /// <c>.capella or .melodymodeller</c>).
        /// </summary>
        /// <returns>a human-readable list of the accepted extensions</returns>
        private static string DescribeExtensions()
        {
            return string.Join(" or ", (IEnumerable<string>)SemanticModelExtensions);
        }
    }
}
