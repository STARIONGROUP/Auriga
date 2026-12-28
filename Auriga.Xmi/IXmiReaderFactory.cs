// ------------------------------------------------------------------------------------------------
// <copyright file="IXmiReaderFactory.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Xmi
{
    using Auriga.Xmi.Core.Readers;

    /// <summary>
    /// Creates readers and model loaders. A reader reads one model at a time, so code that can read several
    /// models at once, such as a web service, takes this factory and creates a reader for each read. The
    /// factory can be shared between threads.
    /// </summary>
    public interface IXmiReaderFactory
    {
        /// <summary>
        /// Creates a reader that shares nothing with the readers created before.
        /// </summary>
        /// <returns>the reader</returns>
        IXmiReader CreateReader();

        /// <summary>
        /// Creates a loader for Capella projects, with a reader of its own.
        /// </summary>
        /// <returns>the loader</returns>
        ICapellaModelLoader CreateCapellaModelLoader();

        /// <summary>
        /// Creates a loader for the diagrams of Capella projects, with a reader of its own.
        /// </summary>
        /// <returns>the loader</returns>
        IAirdModelLoader CreateAirdModelLoader();
    }
}
