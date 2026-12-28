// ------------------------------------------------------------------------------------------------
// <copyright file="ElementLineInfo.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Xmi.Core.Readers
{
    using System.Xml;

    /// <summary>
    /// The place of an element in a document, kept while the reader moves on to the content of the element.
    /// </summary>
    internal readonly struct ElementLineInfo : IXmlLineInfo
    {
        private readonly bool hasLineInfo;

        /// <summary>
        /// Initializes a new instance of the <see cref="ElementLineInfo"/> struct.
        /// </summary>
        /// <param name="xmlLineInfo">the line info of the reader, positioned on the element, when available</param>
        public ElementLineInfo(IXmlLineInfo? xmlLineInfo)
        {
            this.hasLineInfo = xmlLineInfo != null && xmlLineInfo.HasLineInfo();
            this.LineNumber = this.hasLineInfo ? xmlLineInfo!.LineNumber : 0;
            this.LinePosition = this.hasLineInfo ? xmlLineInfo!.LinePosition : 0;
        }

        /// <summary>
        /// Gets the line of the element, or 0 when it is not known.
        /// </summary>
        public int LineNumber { get; }

        /// <summary>
        /// Gets the position in that line, or 0 when it is not known.
        /// </summary>
        public int LinePosition { get; }

        /// <summary>
        /// Determines whether the place is known.
        /// </summary>
        /// <returns>true when it is known</returns>
        public bool HasLineInfo()
        {
            return this.hasLineInfo;
        }
    }
}
