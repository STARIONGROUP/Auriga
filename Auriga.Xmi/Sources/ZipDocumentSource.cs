// ------------------------------------------------------------------------------------------------
// <copyright file="ZipDocumentSource.cs" company="Starion Group S.A.">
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
    using System.IO.Compression;
    using System.Linq;
    using System.Threading;
    using System.Threading.Tasks;

    /// <summary>
    /// The <see cref="IDocumentSource"/> over a zip archive, for a project received as a zip, such as an
    /// upload. Paths are <c>/</c>-separated and rooted at the archive's root, as in
    /// <c>/MyProject/MyProject.capella</c>; a relative path is taken from that root.
    /// </summary>
    /// <remarks>
    /// The archive is meant to come from untrusted sources. Creating the source checks every entry and
    /// rejects the archive, with an <see cref="InvalidDataException"/>, when an entry's name is absolute
    /// or resolves outside the archive, when two entries resolve to the same path, or when the declared
    /// uncompressed sizes add up to more than the limit. Reading an entry never yields more than its
    /// declared size, so an archive that understates its sizes cannot exceed the limit either. A reference in a document that points outside the archive finds no document there. The
    /// source does not own the archive and does not dispose it; like <see cref="ZipArchive"/>, it is not
    /// safe for concurrent use.
    /// <para>
    /// An archive that arrives as a stream, such as an upload or a request body, is read by opening a
    /// <see cref="ZipArchive"/> over that stream in <see cref="ZipArchiveMode.Read"/>; nothing is
    /// extracted or written to disk. A stream that cannot seek is first copied into memory by
    /// <see cref="ZipArchive"/> itself, before this source sees any entry, so bound the size of what is
    /// accepted (its compressed size) before it gets here; the limit this source enforces is on the
    /// uncompressed size of the entries.
    /// </para>
    /// </remarks>
    public sealed class ZipDocumentSource : IDocumentSource
    {
        /// <summary>
        /// The default limit on the total uncompressed size of the archive: 1 GiB.
        /// </summary>
        public const long DefaultMaxTotalUncompressedSize = 1L << 30;

        /// <summary>
        /// The root of the source's path space.
        /// </summary>
        private const string Root = "/";

        /// <summary>
        /// The file entries by their normalized path.
        /// </summary>
        private readonly Dictionary<string, ZipArchiveEntry> files = new Dictionary<string, ZipArchiveEntry>(StringComparer.Ordinal);

        /// <summary>
        /// Every directory of the archive, explicit or implied by an entry's path, the root included.
        /// </summary>
        private readonly HashSet<string> directories = new HashSet<string>(StringComparer.Ordinal) { Root };

        /// <summary>
        /// Initializes a new instance of the <see cref="ZipDocumentSource"/> class over an archive opened
        /// for reading.
        /// </summary>
        /// <param name="archive">the archive</param>
        /// <param name="maxTotalUncompressedSize">the most bytes the archive's entries may hold in total, uncompressed</param>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="archive"/> is <c>null</c></exception>
        /// <exception cref="ArgumentOutOfRangeException">thrown when <paramref name="maxTotalUncompressedSize"/> is not positive</exception>
        /// <exception cref="ArgumentException">thrown when the archive is not opened for reading</exception>
        /// <exception cref="InvalidDataException">thrown when an entry is unsafe or the archive is too large</exception>
        public ZipDocumentSource(ZipArchive archive, long maxTotalUncompressedSize = DefaultMaxTotalUncompressedSize)
        {
            if (archive == null)
            {
                throw new ArgumentNullException(nameof(archive));
            }

            if (maxTotalUncompressedSize <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(maxTotalUncompressedSize), maxTotalUncompressedSize, "The limit must be positive.");
            }

            if (archive.Mode != ZipArchiveMode.Read)
            {
                throw new ArgumentException("The archive must be opened for reading.", nameof(archive));
            }

            this.MaxTotalUncompressedSize = maxTotalUncompressedSize;

            long total = 0;

            foreach (var entry in archive.Entries)
            {
                var path = ValidateEntryName(entry.FullName);
                var isDirectory = entry.FullName.EndsWith("/", StringComparison.Ordinal) || entry.FullName.EndsWith("\\", StringComparison.Ordinal);

                if (isDirectory)
                {
                    this.AddDirectory(path);
                    continue;
                }

                if (!this.files.TryAdd(path, entry))
                {
                    throw new InvalidDataException($"The archive holds more than one entry at '{path}'.");
                }

                total += entry.Length;

                if (total > maxTotalUncompressedSize)
                {
                    throw new InvalidDataException(
                        $"The archive's entries hold more than the {maxTotalUncompressedSize} bytes allowed uncompressed.");
                }

                this.AddDirectory(GetParent(path)!);
            }
        }

        /// <summary>
        /// Gets the most bytes the archive's entries may hold in total, uncompressed.
        /// </summary>
        public long MaxTotalUncompressedSize { get; }

        /// <summary>
        /// Turns a path into its absolute, normalized form, relative paths being taken from the archive's
        /// root. A path that climbs above the root keeps its leading <c>..</c> segments, so it names no
        /// document of the archive.
        /// </summary>
        /// <param name="path">the path</param>
        /// <returns>the absolute path</returns>
        public string GetFullPath(string path)
        {
            if (path == null)
            {
                throw new ArgumentNullException(nameof(path));
            }

            var segments = new List<string>();

            foreach (var segment in path.Replace('\\', '/').Split('/'))
            {
                if (segment.Length == 0 || segment == ".")
                {
                    continue;
                }

                if (segment == ".." && segments.Count > 0 && segments[segments.Count - 1] != "..")
                {
                    segments.RemoveAt(segments.Count - 1);
                    continue;
                }

                segments.Add(segment);
            }

            return Root + string.Join("/", segments);
        }

        /// <summary>
        /// Gets the directory of an absolute path.
        /// </summary>
        /// <param name="path">the absolute path</param>
        /// <returns>the directory, or <c>null</c> for the root</returns>
        public string? GetDirectoryName(string path) => GetParent(path);

        /// <summary>
        /// Combines a directory with a path relative to it; a rooted path is returned as it is.
        /// </summary>
        /// <param name="directory">the absolute directory</param>
        /// <param name="relativePath">the path relative to it, <c>/</c>-separated</param>
        /// <returns>the combined path</returns>
        public string Combine(string directory, string relativePath)
        {
            if (relativePath.StartsWith(Root, StringComparison.Ordinal))
            {
                return relativePath;
            }

            return directory.EndsWith(Root, StringComparison.Ordinal) ? directory + relativePath : directory + Root + relativePath;
        }

        /// <summary>
        /// Gets the <c>/</c>-separated path of <paramref name="path"/> relative to
        /// <paramref name="directory"/>.
        /// </summary>
        /// <param name="directory">the absolute directory</param>
        /// <param name="path">the absolute path</param>
        /// <returns>the relative path, or <c>.</c> when the two are the same</returns>
        public string GetRelativePath(string directory, string path)
        {
            var from = Segments(this.GetFullPath(directory));
            var to = Segments(this.GetFullPath(path));

            var common = 0;
            while (common < from.Length && common < to.Length && string.Equals(from[common], to[common], StringComparison.Ordinal))
            {
                common++;
            }

            var relative = Enumerable.Repeat("..", from.Length - common).Concat(to.Skip(common)).ToList();

            return relative.Count == 0 ? "." : string.Join("/", relative);
        }

        /// <summary>
        /// Tells whether the archive holds a document at an absolute path.
        /// </summary>
        /// <param name="path">the absolute path</param>
        /// <returns>true when the document exists</returns>
        public bool FileExists(string path) => this.files.ContainsKey(this.GetFullPath(path));

        /// <summary>
        /// Tells whether the archive holds a directory at an absolute path.
        /// </summary>
        /// <param name="path">the absolute path</param>
        /// <returns>true when the directory exists</returns>
        public bool DirectoryExists(string path) => this.directories.Contains(this.GetFullPath(path));

        /// <summary>
        /// Opens the document at an absolute path for reading. The stream never yields more than the
        /// entry's declared size: reading fails with an <see cref="InvalidDataException"/> when the entry
        /// decompresses to more, unless the runtime's own zip reader already stops at the declared size.
        /// </summary>
        /// <param name="path">the absolute path</param>
        /// <returns>the stream</returns>
        /// <exception cref="FileNotFoundException">thrown when the archive holds no document at the path</exception>
        public Stream OpenRead(string path)
        {
            var fullPath = this.GetFullPath(path);

            if (!this.files.TryGetValue(fullPath, out var entry))
            {
                throw new FileNotFoundException($"The archive holds no document at '{fullPath}'.", fullPath);
            }

            return new EntryStream(entry.Open(), fullPath, entry.Length);
        }

        /// <summary>
        /// Opens the document at an absolute path for asynchronous reading, with the same limit on its size
        /// as <see cref="OpenRead"/>. Finding the content of the entry in the archive is a short synchronous
        /// read of the stream the <see cref="ZipArchive"/> is opened over; the content itself is read
        /// asynchronously.
        /// </summary>
        /// <param name="path">the absolute path</param>
        /// <param name="cancellationToken">the token that cancels the opening</param>
        /// <returns>a task that completes with the stream</returns>
        /// <exception cref="FileNotFoundException">thrown when the archive holds no document at the path</exception>
        public Task<Stream> OpenReadAsync(string path, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            return Task.FromResult(this.OpenRead(path));
        }

        /// <summary>
        /// Gets the absolute paths of the documents directly in a directory.
        /// </summary>
        /// <param name="directory">the absolute directory</param>
        /// <returns>the documents' paths</returns>
        public IEnumerable<string> EnumerateFiles(string directory)
        {
            var fullDirectory = this.GetFullPath(directory);

            return this.files.Keys.Where(path => GetParent(path) == fullDirectory).OrderBy(path => path, StringComparer.Ordinal).ToList();
        }

        /// <summary>
        /// Gets the absolute paths of the directories directly in a directory.
        /// </summary>
        /// <param name="directory">the absolute directory</param>
        /// <returns>the directories' paths</returns>
        public IEnumerable<string> EnumerateDirectories(string directory)
        {
            var fullDirectory = this.GetFullPath(directory);

            return this.directories.Where(path => GetParent(path) == fullDirectory).OrderBy(path => path, StringComparer.Ordinal).ToList();
        }

        /// <summary>
        /// Checks an entry's name and gives its normalized path.
        /// </summary>
        /// <param name="name">the entry's name as stored in the archive</param>
        /// <returns>the normalized path</returns>
        /// <exception cref="InvalidDataException">thrown when the name is absolute or resolves outside the archive</exception>
        private static string ValidateEntryName(string name)
        {
            var unified = name.Replace('\\', '/');

            if (unified.StartsWith(Root, StringComparison.Ordinal) || unified.Contains(':'))
            {
                throw new InvalidDataException($"The archive entry '{name}' has an absolute path.");
            }

            var segments = new List<string>();

            foreach (var segment in unified.Split('/'))
            {
                if (segment.Length == 0 || segment == ".")
                {
                    continue;
                }

                if (segment == "..")
                {
                    if (segments.Count == 0)
                    {
                        throw new InvalidDataException($"The archive entry '{name}' resolves outside the archive.");
                    }

                    segments.RemoveAt(segments.Count - 1);
                    continue;
                }

                segments.Add(segment);
            }

            return Root + string.Join("/", segments);
        }

        /// <summary>
        /// Gets the parent of a normalized path.
        /// </summary>
        /// <param name="path">the normalized path</param>
        /// <returns>the parent, or <c>null</c> for the root</returns>
        private static string? GetParent(string path)
        {
            if (path == Root)
            {
                return null;
            }

            var lastSlash = path.LastIndexOf('/');

            return lastSlash <= 0 ? Root : path.Substring(0, lastSlash);
        }

        /// <summary>
        /// Splits a normalized path into its segments.
        /// </summary>
        /// <param name="path">the normalized path</param>
        /// <returns>the segments; none for the root</returns>
        private static string[] Segments(string path)
        {
            return path.Split(new[] { '/' }, StringSplitOptions.RemoveEmptyEntries);
        }

        /// <summary>
        /// Records a directory and every directory above it.
        /// </summary>
        /// <param name="directory">the normalized directory</param>
        private void AddDirectory(string directory)
        {
            for (var current = directory; current != null && this.directories.Add(current); current = GetParent(current))
            {
            }
        }

        /// <summary>
        /// The stream over one entry's decompressed content, which fails once the entry yields more than
        /// its declared size. Some runtimes' zip readers already stop at the declared size; this keeps the
        /// guarantee on those that do not.
        /// </summary>
        internal sealed class EntryStream : Stream
        {
            /// <summary>
            /// The decompressing stream of the entry.
            /// </summary>
            private readonly Stream inner;

            /// <summary>
            /// The entry's path, for the error message.
            /// </summary>
            private readonly string path;

            /// <summary>
            /// The entry's declared uncompressed size.
            /// </summary>
            private readonly long declaredLength;

            /// <summary>
            /// The bytes read from the entry so far.
            /// </summary>
            private long read;

            /// <summary>
            /// Initializes a new instance of the <see cref="EntryStream"/> class.
            /// </summary>
            /// <param name="inner">the decompressing stream of the entry</param>
            /// <param name="path">the entry's path</param>
            /// <param name="declaredLength">the entry's declared uncompressed size</param>
            public EntryStream(Stream inner, string path, long declaredLength)
            {
                this.inner = inner;
                this.path = path;
                this.declaredLength = declaredLength;
            }

            /// <summary>
            /// Gets a value indicating whether the stream supports reading; it does.
            /// </summary>
            public override bool CanRead => true;

            /// <summary>
            /// Gets a value indicating whether the stream supports seeking; it does not.
            /// </summary>
            public override bool CanSeek => false;

            /// <summary>
            /// Gets a value indicating whether the stream supports writing; it does not.
            /// </summary>
            public override bool CanWrite => false;

            /// <summary>
            /// Gets the length of the stream; not supported.
            /// </summary>
            public override long Length => throw new NotSupportedException();

            /// <summary>
            /// Gets or sets the position in the stream; not supported.
            /// </summary>
            public override long Position
            {
                get => throw new NotSupportedException();
                set => throw new NotSupportedException();
            }

            /// <summary>
            /// Reads decompressed bytes, failing once the entry yields more than its declared size.
            /// </summary>
            /// <param name="buffer">the buffer to read into</param>
            /// <param name="offset">the offset in the buffer at which to start writing</param>
            /// <param name="count">the most bytes to read</param>
            /// <returns>the number of bytes read; 0 at the end of the entry</returns>
            /// <exception cref="InvalidDataException">thrown when the entry is larger than declared</exception>
            public override int Read(byte[] buffer, int offset, int count)
            {
                return this.Count(this.inner.Read(buffer, offset, count));
            }

            /// <summary>
            /// Reads decompressed bytes asynchronously, failing once the entry yields more than its declared
            /// size.
            /// </summary>
            /// <param name="buffer">the buffer to read into</param>
            /// <param name="offset">the offset in the buffer at which to start writing</param>
            /// <param name="count">the most bytes to read</param>
            /// <param name="cancellationToken">the token that cancels the read</param>
            /// <returns>a task that completes with the number of bytes read; 0 at the end of the entry</returns>
            /// <exception cref="InvalidDataException">thrown when the entry is larger than declared</exception>
            public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
            {
                return this.ReadAsync(buffer.AsMemory(offset, count), cancellationToken).AsTask();
            }

            /// <summary>
            /// Reads decompressed bytes asynchronously, failing once the entry yields more than its declared
            /// size.
            /// </summary>
            /// <param name="buffer">the buffer to read into</param>
            /// <param name="cancellationToken">the token that cancels the read</param>
            /// <returns>a task that completes with the number of bytes read; 0 at the end of the entry</returns>
            /// <exception cref="InvalidDataException">thrown when the entry is larger than declared</exception>
            public override async ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default)
            {
                return this.Count(await this.inner.ReadAsync(buffer, cancellationToken).ConfigureAwait(false));
            }

            /// <summary>
            /// Adds the bytes of a read to those read before, and checks them against the declared size.
            /// </summary>
            /// <param name="bytes">the number of bytes read</param>
            /// <returns>the same number</returns>
            /// <exception cref="InvalidDataException">thrown when the entry is larger than declared</exception>
            private int Count(int bytes)
            {
                this.read += bytes;

                if (this.read > this.declaredLength)
                {
                    throw new InvalidDataException(
                        $"The archive entry '{this.path}' decompresses to more than its declared {this.declaredLength} bytes.");
                }

                return bytes;
            }

            /// <summary>
            /// Flushes the stream; there is nothing to flush.
            /// </summary>
            public override void Flush()
            {
            }

            /// <summary>
            /// Seeks in the stream; not supported.
            /// </summary>
            /// <param name="offset">the offset</param>
            /// <param name="origin">the origin of the offset</param>
            /// <returns>never returns</returns>
            public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();

            /// <summary>
            /// Sets the length of the stream; not supported.
            /// </summary>
            /// <param name="value">the length</param>
            public override void SetLength(long value) => throw new NotSupportedException();

            /// <summary>
            /// Writes to the stream; not supported.
            /// </summary>
            /// <param name="buffer">the buffer</param>
            /// <param name="offset">the offset in the buffer</param>
            /// <param name="count">the number of bytes</param>
            public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();

            /// <summary>
            /// Disposes the entry's decompressing stream.
            /// </summary>
            /// <param name="disposing">true when called from <see cref="Stream.Dispose()"/></param>
            protected override void Dispose(bool disposing)
            {
                if (disposing)
                {
                    this.inner.Dispose();
                }

                base.Dispose(disposing);
            }
        }
    }
}
