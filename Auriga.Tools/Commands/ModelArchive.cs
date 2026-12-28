// ------------------------------------------------------------------------------------------------
// <copyright file="ModelArchive.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Tools.Commands
{
    using System;
    using System.IO;
    using System.IO.Compression;
    using System.Threading.Tasks;

    using Auriga.Xmi.Sources;

    /// <summary>
    /// A Capella project handed to the tool as a zip archive: the archive is read in place, never
    /// extracted, and the model is looked for from its root unless an entry inside it is named.
    /// </summary>
    internal static class ModelArchive
    {
        /// <summary>
        /// The path, inside the archive, the model is looked for from when no entry is named: the
        /// archive's root, where the loaders take the model file found there, or the main model of
        /// the projects below it.
        /// </summary>
        public const string Root = "/";

        /// <summary>
        /// Whether the model argument names a zip archive rather than a model file or a directory.
        /// </summary>
        /// <param name="model">the model argument</param>
        /// <returns><c>true</c> for an existing file with the <c>.zip</c> extension</returns>
        public static bool IsArchive(FileInfo model)
        {
            return model.Exists && string.Equals(model.Extension, ".zip", StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Opens the archive, runs a read over it and closes it again.
        /// </summary>
        /// <typeparam name="T">what the read produces</typeparam>
        /// <param name="archive">the zip archive</param>
        /// <param name="entry">the model file or project folder inside the archive, or <c>null</c> for the archive's root</param>
        /// <param name="read">the read, given the archive's documents and the path to look for the model at</param>
        /// <returns>a task that completes with what the read produced, once the archive is closed</returns>
        /// <exception cref="InvalidDataException">the file is not a zip archive, or an entry is unsafe or the archive too large</exception>
        public static async Task<T> ReadAsync<T>(FileInfo archive, string? entry, Func<IDocumentSource, string, Task<T>> read)
        {
            await using var stream = archive.OpenRead();
            using var zip = new ZipArchive(stream, ZipArchiveMode.Read);

            return await read(new ZipDocumentSource(zip), string.IsNullOrWhiteSpace(entry) ? Root : entry);
        }
    }
}
