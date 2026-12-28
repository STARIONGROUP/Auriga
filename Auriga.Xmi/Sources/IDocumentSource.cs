// ------------------------------------------------------------------------------------------------
// <copyright file="IDocumentSource.cs" company="Starion Group S.A.">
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
    using System.Threading;
    using System.Threading.Tasks;

    /// <summary>
    /// Where the readers find the documents of a model: the main document, its fragments, the
    /// <c>.aird</c> and semantic documents they co-load, and the sibling library projects a
    /// <c>platform:/resource</c> reference points into. Paths are in the source's own path space:
    /// <see cref="GetFullPath"/> turns a path into the absolute, normalized form every other member
    /// expects.
    /// </summary>
    public interface IDocumentSource
    {
        /// <summary>
        /// Turns a path into the source's absolute, normalized form: <c>.</c> and <c>..</c> segments are
        /// resolved, and a relative path is taken from the source's root or current directory.
        /// </summary>
        /// <param name="path">the path</param>
        /// <returns>the absolute path</returns>
        string GetFullPath(string path);

        /// <summary>
        /// Gets the directory of an absolute path.
        /// </summary>
        /// <param name="path">the absolute path</param>
        /// <returns>the directory, or <c>null</c> when the path is a root</returns>
        string? GetDirectoryName(string path);

        /// <summary>
        /// Combines a directory with a path relative to it. The result is not normalized; pass it to
        /// <see cref="GetFullPath"/> for that.
        /// </summary>
        /// <param name="directory">the absolute directory</param>
        /// <param name="relativePath">the path relative to it, <c>/</c>-separated</param>
        /// <returns>the combined path</returns>
        string Combine(string directory, string relativePath);

        /// <summary>
        /// Gets the path of <paramref name="path"/> relative to <paramref name="directory"/>,
        /// <c>/</c>-separated: the form the readers record as an element's source document.
        /// </summary>
        /// <param name="directory">the absolute directory</param>
        /// <param name="path">the absolute path</param>
        /// <returns>the relative path</returns>
        string GetRelativePath(string directory, string path);

        /// <summary>
        /// Tells whether a document exists at an absolute path.
        /// </summary>
        /// <param name="path">the absolute path</param>
        /// <returns>true when the document exists</returns>
        bool FileExists(string path);

        /// <summary>
        /// Tells whether a directory exists at an absolute path.
        /// </summary>
        /// <param name="path">the absolute path</param>
        /// <returns>true when the directory exists</returns>
        bool DirectoryExists(string path);

        /// <summary>
        /// Tells whether a path lies inside a directory, at any depth. It is decided from the paths alone,
        /// without looking for a document there, so it can be asked before an untrusted path is used.
        /// </summary>
        /// <param name="directory">the directory</param>
        /// <param name="path">the path</param>
        /// <returns>true when the path lies inside the directory</returns>
        bool Contains(string directory, string path)
        {
            // On another drive or a network share, the relative path is an absolute one.
            var relative = this.GetRelativePath(this.GetFullPath(directory), this.GetFullPath(path));

            return relative != "." && relative != ".." && !relative.StartsWith("../", StringComparison.Ordinal) && !Path.IsPathRooted(relative);
        }

        /// <summary>
        /// Opens the document at an absolute path for reading. The caller disposes the stream.
        /// </summary>
        /// <param name="path">the absolute path</param>
        /// <returns>the stream</returns>
        /// <exception cref="FileNotFoundException">thrown when no document exists at the path</exception>
        Stream OpenRead(string path);

        /// <summary>
        /// Opens the document at an absolute path for asynchronous reading. The caller disposes the stream.
        /// An implementation that does not have this method opens the document with <see cref="OpenRead"/>;
        /// whether reading it then blocks a thread depends on the stream.
        /// </summary>
        /// <param name="path">the absolute path</param>
        /// <param name="cancellationToken">the token that cancels the opening</param>
        /// <returns>a task that completes with the stream</returns>
        /// <exception cref="FileNotFoundException">thrown when no document exists at the path</exception>
        Task<Stream> OpenReadAsync(string path, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            return Task.FromResult(this.OpenRead(path));
        }

        /// <summary>
        /// Gets the absolute paths of the documents directly in a directory.
        /// </summary>
        /// <param name="directory">the absolute directory</param>
        /// <returns>the documents' paths</returns>
        IEnumerable<string> EnumerateFiles(string directory);

        /// <summary>
        /// Gets the absolute paths of the directories directly in a directory.
        /// </summary>
        /// <param name="directory">the absolute directory</param>
        /// <returns>the directories' paths</returns>
        IEnumerable<string> EnumerateDirectories(string directory);
    }
}
