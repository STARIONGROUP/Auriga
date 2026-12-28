// ------------------------------------------------------------------------------------------------
// <copyright file="IXmiReaderSettings.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Xmi.Core.Readers
{
    /// <summary>
    /// The settings that tune how the XMI reader behaves, shared with every generated per-type reader.
    /// The analogue of uml4net's <c>IXmiReaderSettings</c>.
    /// </summary>
    public interface IXmiReaderSettings
    {
        /// <summary>
        /// Gets or sets a value indicating whether the reader reads strictly. When <c>true</c>, a child
        /// element whose role is not part of the vendored metamodel makes the reader throw a
        /// <see cref="System.NotSupportedException"/>; when <c>false</c> (the default) that element is
        /// logged as a warning and skipped, so a model carrying unknown content still loads.
        /// </summary>
        bool UseStrictReading { get; set; }

        /// <summary>
        /// Gets a value indicating whether a model with an invalid value or a duplicate ID is read
        /// anyway, for example to recover a damaged model. When <c>false</c> (the default), both stop the read
        /// with an <see cref="InvalidModelException"/>. When <c>true</c>, both are logged as a warning: the
        /// property with the invalid value keeps its default value, and references to a duplicate ID lead to
        /// the first element that has it. An element that is contained in itself, or in more than one place,
        /// always stops the read.
        /// </summary>
        /// <remarks>
        /// Every element with a duplicate ID is in the model, but <see cref="XmiReaderResult.Elements"/> only has
        /// the first. The references of the others are not resolved and not reported as unresolved, and a
        /// fragment that only they refer to is not read.
        /// </remarks>
        bool ReadInvalidModels => false;
    }
}
