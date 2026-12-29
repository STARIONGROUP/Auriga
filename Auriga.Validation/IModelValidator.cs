// ------------------------------------------------------------------------------------------------
// <copyright file="IModelValidator.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation
{
    using System;
    using System.Collections.Generic;
    using System.Threading;

    using Auriga.Core;
    using Auriga.Extensions;

    /// <summary>
    /// Checks a model against the design rules of Capella, and the rules an application added.
    /// </summary>
    /// <remarks>
    /// This is about rules for the design, such as a function that no component performs. A file that cannot
    /// be read at all is refused by the reader.
    /// </remarks>
    public interface IModelValidator
    {
        /// <summary>
        /// Gets the rules that are known, whether they have a check or not.
        /// </summary>
        IRuleCatalogue Catalogue { get; }

        /// <summary>
        /// Gets the identifiers of the rules that have a check.
        /// </summary>
        IReadOnlyCollection<string> SupportedRules { get; }

        /// <summary>
        /// Validates an element and everything it contains. The checks see the whole model the element is in.
        /// </summary>
        /// <param name="element">the element, such as the project of a model</param>
        /// <param name="settings">which rules are checked and with which severity, or <c>null</c> for the defaults</param>
        /// <param name="cancellationToken">cancels the validation</param>
        /// <returns>where the model breaks a rule, and which rules could not be run</returns>
        /// <exception cref="ArgumentNullException">the element is null</exception>
        /// <exception cref="OperationCanceledException">the validation was cancelled</exception>
        ValidationReport Validate(IAurigaElement element, ValidationSettings? settings = null, CancellationToken cancellationToken = default);

        /// <summary>
        /// Validates elements and everything they contain. The checks see the whole models the elements are in.
        /// </summary>
        /// <remarks>
        /// The files with the diagrams of a model are validated together with it when their roots are among
        /// the elements, next to the project: the elements without a container that the reader of an
        /// <c>.aird</c> file returns. The elements of those files are then in the <see cref="IModelIndex"/>
        /// as well, and a check for a class of the diagrams is run on them. Without them, a rule that looks
        /// at the diagram files, such as I_44, looks at the model files only.
        /// </remarks>
        /// <param name="elements">the elements</param>
        /// <param name="settings">which rules are checked and with which severity, or <c>null</c> for the defaults</param>
        /// <param name="cancellationToken">cancels the validation</param>
        /// <returns>where the models break a rule, and which rules could not be run</returns>
        /// <exception cref="ArgumentNullException">the elements are null</exception>
        /// <exception cref="OperationCanceledException">the validation was cancelled</exception>
        ValidationReport Validate(IEnumerable<IAurigaElement> elements, ValidationSettings? settings = null, CancellationToken cancellationToken = default);
    }
}
