// ------------------------------------------------------------------------------------------------
// <copyright file="XmiReaderFactory.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Xmi
{
    using System;

    using Auriga.Xmi.Core.Readers;
    using Auriga.Xmi.Sources;

    using Microsoft.Extensions.Logging;

    /// <summary>
    /// The default <see cref="IXmiReaderFactory"/>. Create one, or register it as a singleton with a dependency
    /// injection container, and use it for as long as the application runs. A reader that is no longer used does
    /// not have to be released.
    /// </summary>
    public sealed class XmiReaderFactory : IXmiReaderFactory, IDisposable
    {
        /// <summary>
        /// The scope the readers are built from.
        /// </summary>
        private readonly XmiReaderScope scope;

        /// <summary>
        /// Initializes a new instance of the <see cref="XmiReaderFactory"/> class.
        /// </summary>
        /// <param name="loggerFactory">the logger factory the readers log through, or <c>null</c> to disable logging</param>
        /// <param name="settings">the settings of the readers, or <c>null</c> for the defaults. All readers share
        /// them, so do not change them while a model is being read</param>
        /// <param name="mainModelLocator">finds the main model of a workspace folder, or <c>null</c> for the default
        /// <see cref="MainModelLocator"/>. The loaders share it, so it has to be safe for use by several threads</param>
        public XmiReaderFactory(ILoggerFactory? loggerFactory = null, IXmiReaderSettings? settings = null, IMainModelLocator? mainModelLocator = null)
        {
            this.scope = XmiReaderBuilder.Create();

            if (loggerFactory != null)
            {
                this.scope.WithLogger(loggerFactory);
            }

            if (settings != null)
            {
                this.scope.WithSettings(settings);
            }

            if (mainModelLocator != null)
            {
                this.scope.WithMainModelLocator(mainModelLocator);
            }
        }

        /// <summary>
        /// Creates a reader that shares nothing with the readers created before.
        /// </summary>
        /// <returns>the reader</returns>
        public IXmiReader CreateReader() => this.scope.Build();

        /// <summary>
        /// Creates a loader for Capella projects, with a reader of its own.
        /// </summary>
        /// <returns>the loader</returns>
        public ICapellaModelLoader CreateCapellaModelLoader() => this.scope.BuildCapellaModelLoader();

        /// <summary>
        /// Creates a loader for the diagrams of Capella projects, with a reader of its own.
        /// </summary>
        /// <returns>the loader</returns>
        public IAirdModelLoader CreateAirdModelLoader() => this.scope.BuildAirdModelLoader();

        /// <summary>
        /// Disposes the scope the readers are built from. No readers can be created afterwards; those that were
        /// created before still work.
        /// </summary>
        public void Dispose()
        {
            this.scope.Dispose();
        }
    }
}
