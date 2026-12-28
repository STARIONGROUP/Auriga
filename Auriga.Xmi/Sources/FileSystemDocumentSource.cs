// ------------------------------------------------------------------------------------------------
// <copyright file="FileSystemDocumentSource.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Xmi.Sources
{
    using System.Collections.Generic;
    using System.IO;
    using System.Threading;
    using System.Threading.Tasks;

    /// <summary>
    /// The <see cref="IDocumentSource"/> over the file system, where paths are the operating system's
    /// own. It is what the path-based loads use.
    /// </summary>
    public sealed class FileSystemDocumentSource : IDocumentSource
    {
        /// <summary>
        /// The size of the buffer of a file that is opened for asynchronous reading.
        /// </summary>
        private const int AsyncBufferSize = 65536;

        /// <summary>
        /// Gets the shared instance; the source holds no state.
        /// </summary>
        public static FileSystemDocumentSource Instance { get; } = new FileSystemDocumentSource();

        /// <summary>
        /// Turns a path into an absolute, normalized file-system path, relative paths being taken from the
        /// current directory.
        /// </summary>
        /// <param name="path">the path</param>
        /// <returns>the absolute path</returns>
        public string GetFullPath(string path) => Path.GetFullPath(path);

        /// <summary>
        /// Gets the directory of an absolute path.
        /// </summary>
        /// <param name="path">the absolute path</param>
        /// <returns>the directory, or <c>null</c> when the path is a root</returns>
        public string? GetDirectoryName(string path) => Path.GetDirectoryName(path);

        /// <summary>
        /// Combines a directory with a path relative to it.
        /// </summary>
        /// <param name="directory">the absolute directory</param>
        /// <param name="relativePath">the path relative to it, <c>/</c>-separated</param>
        /// <returns>the combined path</returns>
        public string Combine(string directory, string relativePath) => Path.Combine(directory, relativePath);

        /// <summary>
        /// Gets the <c>/</c>-separated path of <paramref name="path"/> relative to
        /// <paramref name="directory"/>.
        /// </summary>
        /// <param name="directory">the absolute directory</param>
        /// <param name="path">the absolute path</param>
        /// <returns>the relative path</returns>
        public string GetRelativePath(string directory, string path) => Path.GetRelativePath(directory, path).Replace(Path.DirectorySeparatorChar, '/');

        /// <summary>
        /// Tells whether a file exists at an absolute path.
        /// </summary>
        /// <param name="path">the absolute path</param>
        /// <returns>true when the file exists</returns>
        public bool FileExists(string path) => File.Exists(path);

        /// <summary>
        /// Tells whether a directory exists at an absolute path.
        /// </summary>
        /// <param name="path">the absolute path</param>
        /// <returns>true when the directory exists</returns>
        public bool DirectoryExists(string path) => Directory.Exists(path);

        /// <summary>
        /// Opens the file at an absolute path for reading.
        /// </summary>
        /// <param name="path">the absolute path</param>
        /// <returns>the stream</returns>
        public Stream OpenRead(string path) => File.OpenRead(path);

        /// <summary>
        /// Opens the file at an absolute path for asynchronous reading.
        /// </summary>
        /// <param name="path">the absolute path</param>
        /// <param name="cancellationToken">the token that cancels the opening</param>
        /// <returns>a task that completes with the stream</returns>
        public Task<Stream> OpenReadAsync(string path, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            return Task.FromResult<Stream>(new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read, AsyncBufferSize, FileOptions.Asynchronous | FileOptions.SequentialScan));
        }

        /// <summary>
        /// Gets the absolute paths of the files directly in a directory.
        /// </summary>
        /// <param name="directory">the absolute directory</param>
        /// <returns>the files' paths</returns>
        public IEnumerable<string> EnumerateFiles(string directory) => Directory.EnumerateFiles(directory);

        /// <summary>
        /// Gets the absolute paths of the directories directly in a directory.
        /// </summary>
        /// <param name="directory">the absolute directory</param>
        /// <returns>the directories' paths</returns>
        public IEnumerable<string> EnumerateDirectories(string directory) => Directory.EnumerateDirectories(directory);
    }
}
