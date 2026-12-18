// ------------------------------------------------------------------------------------------------
// <copyright file="WorkspaceFolder.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Xmi.Sources
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;

    /// <summary>
    /// What the model loaders do with a folder that holds no model file directly in it.
    /// </summary>
    /// <remarks>
    /// In a source such as a <see cref="ZipDocumentSource"/>, whose content is closed and bounded and
    /// whose layout the caller often does not know, the main model is looked for below the folder. On
    /// the file system the load stops at that folder instead: the caller can see the folders and point
    /// at the project, and a search below a wrongly chosen folder, such as a home directory, would walk
    /// everything under it. The error then names the folders directly below that do hold a model.
    /// </remarks>
    internal static class WorkspaceFolder
    {
        /// <summary>
        /// The most folders the hint names; any further ones are counted.
        /// </summary>
        private const int MaxNamedFolders = 10;

        /// <summary>
        /// Whether the main model is looked for below a folder of the source that holds no model file
        /// directly in it.
        /// </summary>
        /// <param name="source">the source</param>
        /// <returns><c>false</c> for the file system, <c>true</c> for any other source</returns>
        public static bool SearchesBelow(IDocumentSource source)
        {
            return source is not FileSystemDocumentSource;
        }

        /// <summary>
        /// A sentence naming the folders directly below a folder that hold a file with one of the
        /// extensions, to add to the error that the folder itself holds none. Only the folders one
        /// level down are looked at, and one that cannot be listed is passed over.
        /// </summary>
        /// <param name="source">the source the folder is in</param>
        /// <param name="directory">the folder</param>
        /// <param name="extensions">the extensions of the model files</param>
        /// <returns>the sentence, starting with a space, or an empty string when no folder below holds one</returns>
        public static string Hint(IDocumentSource source, string directory, IReadOnlyCollection<string> extensions)
        {
            var folders = new List<string>();

            try
            {
                foreach (var child in source.EnumerateDirectories(source.GetFullPath(directory)).OrderBy(child => child, StringComparer.Ordinal))
                {
                    if (HoldsModel(source, child, extensions))
                    {
                        folders.Add(Path.GetFileName(child.TrimEnd('/', '\\')));
                    }
                }
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                // The hint is a courtesy: a folder that cannot be listed leaves it out.
            }

            if (folders.Count == 0)
            {
                return string.Empty;
            }

            var named = string.Join(", ", folders.Take(MaxNamedFolders));
            var more = folders.Count > MaxNamedFolders ? $" and {folders.Count - MaxNamedFolders} more" : string.Empty;

            return $" The folders directly below it that hold one are {named}{more}; load the model from one of those.";
        }

        /// <summary>
        /// Whether a folder holds a file with one of the extensions directly in it.
        /// </summary>
        /// <param name="source">the source the folder is in</param>
        /// <param name="directory">the folder</param>
        /// <param name="extensions">the extensions</param>
        /// <returns><c>true</c> when it does; <c>false</c> when it does not or cannot be listed</returns>
        private static bool HoldsModel(IDocumentSource source, string directory, IReadOnlyCollection<string> extensions)
        {
            try
            {
                return source.EnumerateFiles(directory)
                    .Any(file => extensions.Contains(Path.GetExtension(file), StringComparer.OrdinalIgnoreCase));
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                return false;
            }
        }
    }
}
