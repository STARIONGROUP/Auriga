// ------------------------------------------------------------------------------------------------
// <copyright file="InvalidModelException.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Xmi
{
    using System;

    /// <summary>
    /// The exception thrown when a model breaks a rule that every model has to follow, such as an element
    /// that contains itself, a value that is not valid, or an ID that is used twice. The read stops, also when the rule is broken in a fragment or a library. It is
    /// distinct from the exceptions thrown for a document that cannot be opened or is not a Capella model, so
    /// a caller can report them differently.
    /// </summary>
    public sealed class InvalidModelException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="InvalidModelException"/> class.
        /// </summary>
        /// <param name="message">the message that describes the broken rule</param>
        /// <param name="documentName">the document that holds the element that breaks the rule</param>
        /// <param name="elementId">the identifier of the element that breaks the rule</param>
        /// <param name="innerException">the exception that caused this one, or <c>null</c></param>
        /// <param name="lineNumber">the line in the document where the rule is broken, or <c>null</c> when it is not known</param>
        /// <param name="linePosition">the position in that line, or <c>null</c> when it is not known</param>
        public InvalidModelException(string message, string? documentName, string? elementId, Exception? innerException = null, int? lineNumber = null, int? linePosition = null)
            : base(message, innerException)
        {
            this.DocumentName = documentName;
            this.ElementId = elementId;
            this.LineNumber = lineNumber;
            this.LinePosition = linePosition;
        }

        /// <summary>
        /// Gets the document that holds the element that breaks the rule, relative to the main model file,
        /// or <c>null</c> when it is not known.
        /// </summary>
        public string? DocumentName { get; }

        /// <summary>
        /// Gets the identifier of the element that breaks the rule, or <c>null</c> when it has none.
        /// </summary>
        public string? ElementId { get; }

        /// <summary>
        /// Gets the line in the document of the element that breaks the rule, or of its child element when that
        /// holds the value that is not valid. It is <c>null</c> when it is not known, as for a rule about
        /// references, which is checked after the documents were read.
        /// </summary>
        public int? LineNumber { get; }

        /// <summary>
        /// Gets the position in <see cref="LineNumber"/>, or <c>null</c> when it is not known.
        /// </summary>
        public int? LinePosition { get; }
    }
}
