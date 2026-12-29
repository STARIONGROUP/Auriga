// ------------------------------------------------------------------------------------------------
// <copyright file="ModelCommand.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Tools.Commands
{
    using System.CommandLine;
    using System.IO;

    using Serilog.Events;

    /// <summary>
    /// The options every command over a Capella model shares: which model, which representations,
    /// and how loud to be.
    /// </summary>
    public abstract class ModelCommand : Command
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ModelCommand"/> class.
        /// </summary>
        /// <param name="name">the command's name on the command line</param>
        /// <param name="description">what the command does, shown in the help</param>
        /// <param name="withNameFilter">whether the command has the <c>--name</c> option that selects representations</param>
        protected ModelCommand(string name, string description, bool withNameFilter = true)
            : base(name, description)
        {
            var model = new Argument<FileInfo>("model")
            {
                Description = "The Sirius .aird file of the Capella project, the project directory holding exactly one, or a .zip archive of the project and the library projects it references, read without extracting it",
            };

            this.Arguments.Add(model);

            var entry = new Option<string>(name: "--entry")
            {
                Description = "With a .zip model: the .aird file, or the project folder holding it, inside the archive, as in \"MyProject\". By default the main model is looked for from the archive's root",
                Required = false,
            };

            this.Options.Add(entry);

            var nameFilter = new Option<string>(name: "--name")
            {
                Description = "Only representations whose name matches this wildcard pattern, as in \"[SAB]*\". Use * for any run of characters and ? for one",
                Required = false,
            };

            nameFilter.Aliases.Add("-n");

            if (withNameFilter)
            {
                this.Options.Add(nameFilter);
            }

            var noLogo = new Option<bool>(name: "--no-logo")
            {
                Description = "Suppress the splash screen",
                DefaultValueFactory = _ => false,
                Required = false,
            };

            this.Options.Add(noLogo);

            var logLevel = new Option<LogEventLevel>(name: "--log-level")
            {
                Description = "The level below which nothing is written to the log file",
                DefaultValueFactory = _ => LogEventLevel.Information,
                Required = false,
            };

            this.Options.Add(logLevel);
        }
    }
}
