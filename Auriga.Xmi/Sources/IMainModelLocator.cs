// ------------------------------------------------------------------------------------------------
// <copyright file="IMainModelLocator.cs" company="Starion Group S.A.">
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
    /// Finds the main Capella model below a folder that holds a workspace of projects, such as the root of
    /// an uploaded archive: the main project with the library projects it references beside it. The
    /// model loaders ask it when they are given a folder with no model file directly in it.
    /// </summary>
    public interface IMainModelLocator
    {
        /// <summary>
        /// Finds the main model below a folder.
        /// </summary>
        /// <param name="source">the source the folder is in</param>
        /// <param name="directory">the absolute folder, in the source's path space</param>
        /// <param name="extensions">the extensions of the model files, such as <c>.capella</c></param>
        /// <returns>the absolute path of the main model, or <c>null</c> when the folder holds no model</returns>
        /// <exception cref="InvalidDataException">thrown when no single model is the main one, or a model cannot be read</exception>
        string? Find(IDocumentSource source, string directory, IReadOnlyCollection<string> extensions);

        /// <summary>
        /// Finds the main model below a folder as <see cref="Find"/> does, asynchronously. An implementation
        /// that does not have this method looks for it synchronously.
        /// </summary>
        /// <param name="source">the source the folder is in</param>
        /// <param name="directory">the absolute folder, in the source's path space</param>
        /// <param name="extensions">the extensions of the model files, such as <c>.capella</c></param>
        /// <param name="cancellationToken">the token that cancels the search</param>
        /// <returns>a task that completes with the absolute path of the main model, or with <c>null</c> when the folder holds no model</returns>
        /// <exception cref="InvalidDataException">thrown when no single model is the main one, or a model cannot be read</exception>
        Task<string?> FindAsync(IDocumentSource source, string directory, IReadOnlyCollection<string> extensions, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            return Task.FromResult(this.Find(source, directory, extensions));
        }
    }
}
