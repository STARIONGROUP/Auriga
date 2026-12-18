// ------------------------------------------------------------------------------------------------
// <copyright file="RecordingConsole.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Tools.Tests
{
    using System.IO;

    using Spectre.Console;

    /// <summary>
    /// A console that keeps what is written to it as plain text, without colours or ANSI codes, so a
    /// test can read back what a command wrote.
    /// </summary>
    internal sealed class RecordingConsole
    {
        /// <summary>
        /// The writer the console writes to.
        /// </summary>
        private readonly StringWriter writer = new StringWriter();

        /// <summary>
        /// Initializes a new instance of the <see cref="RecordingConsole"/> class.
        /// </summary>
        public RecordingConsole()
        {
            this.Console = AnsiConsole.Create(new AnsiConsoleSettings
            {
                Ansi = AnsiSupport.No,
                ColorSystem = ColorSystemSupport.NoColors,
                Interactive = InteractionSupport.No,
                Out = new AnsiConsoleOutput(this.writer),
            });

            // Wide enough that a panel or table does not wrap the text the tests look for.
            this.Console.Profile.Width = 240;
        }

        /// <summary>
        /// Gets the console to hand to the code under test.
        /// </summary>
        public IAnsiConsole Console { get; }

        /// <summary>
        /// Gets everything written so far.
        /// </summary>
        public string Output => this.writer.ToString();
    }
}
