// ------------------------------------------------------------------------------------------------
// <copyright file="ReadLimitExceededException.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Xmi.Headers
{
    using System;

    /// <summary>
    /// The exception thrown when a document nests elements deeper than
    /// <see cref="CapellaHeaderReaderSettings.MaxElementDepth"/>. It is distinct from the
    /// <see cref="System.IO.InvalidDataException"/> thrown for a document that is not a Capella model, so
    /// a caller can report the two differently; <see cref="LimitName"/> tells which limit was hit.
    /// </summary>
    public sealed class ReadLimitExceededException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ReadLimitExceededException"/> class.
        /// </summary>
        /// <param name="limitName">the name of the setting that was exceeded</param>
        /// <param name="limit">the configured value of that setting</param>
        /// <param name="message">the message that describes the error</param>
        public ReadLimitExceededException(string limitName, long limit, string message)
            : base(message)
        {
            this.LimitName = limitName;
            this.Limit = limit;
        }

        /// <summary>
        /// Gets the name of the exceeded setting, such as <c>MaxElementDepth</c>.
        /// </summary>
        public string LimitName { get; }

        /// <summary>
        /// Gets the configured value of the exceeded setting.
        /// </summary>
        public long Limit { get; }
    }
}
