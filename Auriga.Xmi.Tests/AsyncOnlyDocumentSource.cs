// ------------------------------------------------------------------------------------------------
// <copyright file="AsyncOnlyDocumentSource.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Xmi.Tests
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Threading;
    using System.Threading.Tasks;

    using Auriga.Xmi.Sources;

    /// <summary>
    /// A document source that refuses synchronous reads. It gives the documents of another source in small
    /// parts, and every part arrives later, on another thread.
    /// </summary>
    internal sealed class AsyncOnlyDocumentSource : IDocumentSource
    {
        private readonly IDocumentSource inner;

        private readonly Action<string>? onRead;

        private int opened;

        private int closed;

        /// <summary>
        /// Initializes a new instance of the <see cref="AsyncOnlyDocumentSource"/> class.
        /// </summary>
        /// <param name="inner">the source that has the documents</param>
        /// <param name="onRead">called with the path of the document each time a part of it is read</param>
        public AsyncOnlyDocumentSource(IDocumentSource inner, Action<string>? onRead = null)
        {
            this.inner = inner;
            this.onRead = onRead;
        }

        public int Opened => this.opened;

        public int Closed => this.closed;

        public string GetFullPath(string path) => this.inner.GetFullPath(path);

        public string? GetDirectoryName(string path) => this.inner.GetDirectoryName(path);

        public string Combine(string directory, string relativePath) => this.inner.Combine(directory, relativePath);

        public string GetRelativePath(string directory, string path) => this.inner.GetRelativePath(directory, path);

        public bool FileExists(string path) => this.inner.FileExists(path);

        public bool DirectoryExists(string path) => this.inner.DirectoryExists(path);

        public Stream OpenRead(string path) => throw new InvalidOperationException($"'{path}' is opened synchronously.");

        public async Task<Stream> OpenReadAsync(string path, CancellationToken cancellationToken = default)
        {
            var stream = await this.inner.OpenReadAsync(path, cancellationToken);
            Interlocked.Increment(ref this.opened);

            return new AsyncOnlyStream(stream, () => this.onRead?.Invoke(path), () => Interlocked.Increment(ref this.closed));
        }

        public IEnumerable<string> EnumerateFiles(string directory) => this.inner.EnumerateFiles(directory);

        public IEnumerable<string> EnumerateDirectories(string directory) => this.inner.EnumerateDirectories(directory);
    }
}
