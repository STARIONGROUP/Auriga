// ------------------------------------------------------------------------------------------------
// <copyright file="AsyncOnlyStream.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Xmi.Tests
{
    using System;
    using System.IO;
    using System.Threading;
    using System.Threading.Tasks;

    /// <summary>
    /// A stream that refuses synchronous reads. It gives the bytes of another stream in small parts, and
    /// every part arrives later, on another thread.
    /// </summary>
    internal sealed class AsyncOnlyStream : Stream
    {
        private const int MaximumPart = 10007;

        private readonly Stream inner;

        private readonly Action? onRead;

        private readonly Action? onClose;

        private readonly int maximumPart;

        private bool isClosed;

        /// <summary>
        /// Initializes a new instance of the <see cref="AsyncOnlyStream"/> class.
        /// </summary>
        /// <param name="inner">the stream that has the bytes</param>
        /// <param name="onRead">called each time a part is read</param>
        /// <param name="onClose">called when the stream is closed</param>
        /// <param name="maximumPart">the most bytes a read gives</param>
        public AsyncOnlyStream(Stream inner, Action? onRead = null, Action? onClose = null, int maximumPart = MaximumPart)
        {
            this.inner = inner;
            this.onRead = onRead;
            this.onClose = onClose;
            this.maximumPart = maximumPart;
        }

        public override bool CanRead => true;

        public override bool CanSeek => false;

        public override bool CanWrite => false;

        public override long Length => throw new NotSupportedException();

        public override long Position
        {
            get => throw new NotSupportedException();
            set => throw new NotSupportedException();
        }

        public override int Read(byte[] buffer, int offset, int count) => throw new InvalidOperationException("The stream is read synchronously.");

        public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
        {
            return this.ReadAsync(buffer.AsMemory(offset, count), cancellationToken).AsTask();
        }

        public override async ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            await Task.Yield();
            this.onRead?.Invoke();

            return await this.inner.ReadAsync(buffer[..Math.Min(buffer.Length, this.maximumPart)], CancellationToken.None);
        }

        public override void Flush()
        {
            // There is nothing to flush.
        }

        public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();

        public override void SetLength(long value) => throw new NotSupportedException();

        public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();

        protected override void Dispose(bool disposing)
        {
            if (disposing && !this.isClosed)
            {
                this.isClosed = true;
                this.inner.Dispose();
                this.onClose?.Invoke();
            }

            base.Dispose(disposing);
        }
    }
}
