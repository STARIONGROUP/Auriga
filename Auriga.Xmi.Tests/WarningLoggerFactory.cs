// ------------------------------------------------------------------------------------------------
// <copyright file="WarningLoggerFactory.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Xmi.Tests
{
    using System;
    using System.Collections.Generic;

    using Microsoft.Extensions.Logging;

    /// <summary>
    /// A logger factory that keeps the text of every warning.
    /// </summary>
    internal sealed class WarningLoggerFactory : ILoggerFactory, ILogger, IDisposable
    {
        public List<string> Warnings { get; } = new List<string>();

        public ILogger CreateLogger(string categoryName) => this;

        public void AddProvider(ILoggerProvider provider)
        {
            // The warnings are only kept here.
        }

        public IDisposable BeginScope<TState>(TState state) => this;

        public bool IsEnabled(LogLevel logLevel) => logLevel == LogLevel.Warning;

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
        {
            if (logLevel == LogLevel.Warning)
            {
                this.Warnings.Add(formatter(state, exception));
            }
        }

        public void Dispose()
        {
            // There is nothing to release.
        }
    }
}
