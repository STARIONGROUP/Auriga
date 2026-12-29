// ------------------------------------------------------------------------------------------------
// <copyright file="RulesCommand.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Tools.Commands
{
    using System;
    using System.CommandLine;
    using System.Linq;

    using Auriga.Tools.Presentation;
    using Auriga.Validation;

    using Spectre.Console;

    /// <summary>
    /// Lists the rules the validate command knows: what each checks, its severity, whether it is on by
    /// default, and whether it is supported.
    /// </summary>
    public class RulesCommand : Command
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RulesCommand"/> class.
        /// </summary>
        public RulesCommand()
            : base("rules", "Lists the rules a Capella model can be validated against")
        {
            var category = new Option<string>(name: "--category")
            {
                Description = "Only the rules of this category and the categories below it, as in \"design/well-formedness\"",
                Required = false,
            };

            category.Aliases.Add("-c");
            this.Options.Add(category);

            this.Options.Add(new Option<bool>(name: "--no-logo")
            {
                Description = "Suppress the splash screen",
                DefaultValueFactory = _ => false,
                Required = false,
            });
        }

        /// <summary>
        /// The handler of the <see cref="RulesCommand"/>.
        /// </summary>
        public class Handler
        {
            /// <summary>
            /// The validator, which knows the rules.
            /// </summary>
            private readonly IModelValidator validator;

            /// <summary>
            /// The console the command writes to.
            /// </summary>
            private readonly IAnsiConsole console;

            /// <summary>
            /// The shared console vocabulary, writing to <see cref="console"/>.
            /// </summary>
            private readonly Ui ui;

            /// <summary>
            /// Initializes a new instance of the <see cref="Handler"/> class.
            /// </summary>
            /// <param name="validator">the validator, which knows the rules</param>
            /// <param name="console">the console the command writes to</param>
            /// <exception cref="ArgumentNullException">an argument is null</exception>
            public Handler(IModelValidator validator, IAnsiConsole console)
            {
                this.validator = validator ?? throw new ArgumentNullException(nameof(validator));
                this.console = console ?? throw new ArgumentNullException(nameof(console));
                this.ui = new Ui(console);
            }

            /// <summary>
            /// Runs the command.
            /// </summary>
            /// <param name="parseResult">the parsed command line</param>
            /// <returns>zero when rules were listed, a negative code when the category has none</returns>
            public int Invoke(ParseResult parseResult)
            {
                this.ui.Logo(parseResult.GetValue<bool>("--no-logo"));

                var category = parseResult.GetValue<string>("--category")?.Trim('/');

                var rules = this.validator.Catalogue.Rules
                    .Where(rule => category == null || rule.Category.Equals(category, StringComparison.OrdinalIgnoreCase) || rule.Category.StartsWith(category + "/", StringComparison.OrdinalIgnoreCase))
                    .OrderBy(rule => rule.Category, StringComparer.Ordinal)
                    .ToList();

                if (rules.Count == 0)
                {
                    this.ui.Problem("No rule is in that category.", category);

                    return -1;
                }

                var table = new Table()
                    .RoundedBorder()
                    .BorderColor(Color.Grey)
                    .AddColumn("[bold]rule[/]")
                    .AddColumn("[grey]severity[/]")
                    .AddColumn("[grey]default[/]")
                    .AddColumn("[grey]category[/]")
                    .AddColumn("[grey]what it checks[/]");

                foreach (var rule in rules)
                {
                    var supported = this.validator.SupportedRules.Contains(rule.Id);

                    table.AddRow(
                        supported ? Ui.Escape(rule.Id) : $"[grey]{Ui.Escape(rule.Id)}[/]",
                        rule.Severity.ToString(),
                        rule.IsEnabledByDefault ? "on" : "[grey]off[/]",
                        $"[grey]{Ui.Escape(rule.Category)}[/]",
                        supported ? Ui.Escape(rule.Name) : $"[grey]{Ui.Escape(rule.Name)} (not supported: {Ui.Escape(rule.NotSupportedReason ?? "no check yet")})[/]");
                }

                var count = rules.Count(rule => this.validator.SupportedRules.Contains(rule.Id));

                table.Caption($"[grey]{rules.Count} rule(s), {count} supported[/]");

                this.console.WriteLine();
                this.console.Write(table);
                this.console.WriteLine();

                return 0;
            }
        }
    }
}
