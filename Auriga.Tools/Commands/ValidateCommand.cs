// ------------------------------------------------------------------------------------------------
// <copyright file="ValidateCommand.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Tools.Commands
{
    using System;
    using System.Collections.Generic;
    using System.CommandLine;
    using System.Diagnostics;
    using System.Globalization;
    using System.IO;
    using System.Linq;
    using System.Threading;
    using System.Threading.Tasks;
    using System.Xml;

    using Auriga.Core;
    using Auriga.Extensions;
    using Auriga.Model.Capellamodeller;
    using Auriga.Tools.Presentation;
    using Auriga.Tools.Services;
    using Auriga.Validation;
    using Auriga.Xmi;
    using Auriga.Xmi.Core.Readers;
    using Auriga.Xmi.Sources;

    using Microsoft.Extensions.Logging;

    using Spectre.Console;

    // Spectre has a ValidationResult of its own; the one meant here is a result of the validation.
    using ValidationResult = Auriga.Validation.ValidationResult;

    /// <summary>
    /// Checks a Capella model against the design rules of Capella, and says where it breaks them.
    /// </summary>
    public class ValidateCommand : ModelCommand
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ValidateCommand"/> class.
        /// </summary>
        public ValidateCommand()
            : base("validate", "Checks a Capella model against the design rules of Capella", withNameFilter: false)
        {
            this.Arguments[0].Description = "The .capella file of the Capella project or its Sirius .aird file, the project directory, or a .zip archive of the project and the library projects it references, read without extracting it";

            this.Options.Add(new Option<string[]>(name: "--enable")
            {
                Description = "Rules or categories to check as well, also when they are off by default, as in \"DWF_D_41\" or \"design/coverage\". Can be given more than once, or with commas",
                Required = false,
            });

            this.Options.Add(new Option<string[]>(name: "--disable")
            {
                Description = "Rules or categories not to check, as in \"I_21\" or \"transition\". Can be given more than once, or with commas",
                Required = false,
            });

            this.Options.Add(new Option<Severity>(name: "--min-severity")
            {
                Description = "The severity below which results are left out of what is shown and written: Info, Warning or Error. The exit code still counts them",
                DefaultValueFactory = _ => Severity.Info,
                Required = false,
            });

            this.Options.Add(new Option<FailOn>(name: "--fail-on")
            {
                Description = "The severity from which a result makes the exit code 1: Error, Warning, Info or Never",
                DefaultValueFactory = _ => FailOn.Error,
                Required = false,
            });

            this.Options.Add(new Option<bool>(name: "--details")
            {
                Description = "List every result, not only the number of results of each rule",
                DefaultValueFactory = _ => false,
                Required = false,
            });

            var output = new Option<FileInfo>(name: "--output")
            {
                Description = "A file to write every result to: JSON when its name ends in .json, comma-separated values otherwise",
                Required = false,
            };

            output.Aliases.Add("-o");
            this.Options.Add(output);

            this.Options.Add(new Option<bool>(name: "--diagrams")
            {
                Description = "Read the diagram files of the model (.aird and .airdfragment) as well and validate them with it: the rule I_44 then also reports the attributes in those files that the metamodel does not know. This takes longer, and the model is not validated when its .aird file cannot be read. A model without an .aird file is validated without diagrams, with a warning",
                DefaultValueFactory = _ => false,
                Required = false,
            });

            this.Options.Add(new Option<bool>(name: "--interfaces-with-components")
            {
                Description = "Expect interfaces to be carried over together with the components from one engineering level to the next, as the setting of that name in Capella",
                DefaultValueFactory = _ => false,
                Required = false,
            });

            this.Options.Add(new Option<bool>(name: "--allow-mixed-modes-and-states")
            {
                Description = "Accept modes and states in one hierarchy, as the preference of that name in Capella",
                DefaultValueFactory = _ => false,
                Required = false,
            });

            this.Options.Add(new Option<bool>(name: "--allow-multiple-inheritance")
            {
                Description = "Accept an element that specializes more than one element, as the preference of that name in Capella",
                DefaultValueFactory = _ => false,
                Required = false,
            });

            this.Options.Add(new Option<bool>(name: "--allow-multiple-deployment")
            {
                Description = "Accept a physical component that is deployed more than once, as the preference of that name in Capella",
                DefaultValueFactory = _ => false,
                Required = false,
            });
        }

        /// <summary>
        /// The handler of the <see cref="ValidateCommand"/>.
        /// </summary>
        public class Handler
        {
            /// <summary>
            /// The characters that separate the folders of a path.
            /// </summary>
            private static readonly char[] PathSeparators = { '/', '\\' };

            /// <summary>
            /// The validator.
            /// </summary>
            private readonly IModelValidator validator;

            /// <summary>
            /// The check for a newer release of the tool.
            /// </summary>
            private readonly IVersionChecker versionChecker;

            /// <summary>
            /// The console the command writes to.
            /// </summary>
            private readonly IAnsiConsole console;

            /// <summary>
            /// The logger factory the reader logs through.
            /// </summary>
            private readonly ILoggerFactory loggerFactory;

            /// <summary>
            /// The shared console vocabulary, writing to <see cref="console"/>.
            /// </summary>
            private readonly Ui ui;

            /// <summary>
            /// Initializes a new instance of the <see cref="Handler"/> class.
            /// </summary>
            /// <param name="validator">the validator</param>
            /// <param name="versionChecker">the check for a newer release of the tool</param>
            /// <param name="console">the console the command writes to</param>
            /// <param name="loggerFactory">the logger factory the reader logs through</param>
            /// <exception cref="ArgumentNullException">an argument is null</exception>
            public Handler(IModelValidator validator, IVersionChecker versionChecker, IAnsiConsole console, ILoggerFactory loggerFactory)
            {
                this.validator = validator ?? throw new ArgumentNullException(nameof(validator));
                this.versionChecker = versionChecker ?? throw new ArgumentNullException(nameof(versionChecker));
                this.console = console ?? throw new ArgumentNullException(nameof(console));
                this.loggerFactory = loggerFactory ?? throw new ArgumentNullException(nameof(loggerFactory));
                this.ui = new Ui(console);
            }

            /// <summary>
            /// Runs the command.
            /// </summary>
            /// <param name="parseResult">the parsed command line</param>
            /// <param name="cancellationToken">the token cancelling the run</param>
            /// <returns>
            /// zero when the model was validated and has no result of the severity of <c>--fail-on</c> or
            /// above, one when it has, and a negative code when the model was not validated
            /// </returns>
            public async Task<int> InvokeAsync(ParseResult parseResult, CancellationToken cancellationToken)
            {
                cancellationToken.ThrowIfCancellationRequested();

                var model = parseResult.GetValue<FileInfo>("model")!;
                var entry = parseResult.GetValue<string>("--entry");

                this.ui.Logo(parseResult.GetValue<bool>("--no-logo"));

                await this.versionChecker.ExecuteAsync(cancellationToken);

                if (!model.Exists && !Directory.Exists(model.FullName))
                {
                    this.ui.Problem("That Capella model does not exist.", model.FullName);

                    return -1;
                }

                if (entry != null && !ModelArchive.IsArchive(model))
                {
                    this.ui.Problem("--entry names a model inside a .zip archive, and the model is not one.", model.FullName);

                    return -1;
                }

                if (!this.TryReadSettings(parseResult, out var settings))
                {
                    return -1;
                }

                try
                {
                    var stopwatch = Stopwatch.StartNew();

                    var (report, unresolved) = await this.console.Status()
                        .Spinner(Spinner.Known.Dots)
                        .SpinnerStyle(Style.Parse("green"))
                        .StartAsync($"Validating {Ui.Escape(model.Name)}…", _ => this.ValidateAsync(model, entry, parseResult.GetValue<bool>("--diagrams"), settings, cancellationToken));

                    stopwatch.Stop();

                    if (report == null)
                    {
                        this.ui.Problem("That model holds no Capella project to validate.", model.FullName);

                        return -1;
                    }

                    var minimum = parseResult.GetValue<Severity>("--min-severity");
                    var results = report.Results.Where(result => result.Severity >= minimum).ToList();

                    this.Render(results, report.Failures, model, parseResult.GetValue<bool>("--details"), stopwatch.Elapsed);

                    if (unresolved > 0)
                    {
                        // Rules then judge elements that miss what they refer to, and report or stay silent wrongly.
                        this.console.MarkupLine($"[yellow]{unresolved} reference(s) point to elements that were not found, for example in a file that is missing. The results can be incomplete or wrong.[/]");
                        this.console.WriteLine();
                    }

                    var output = parseResult.GetValue<FileInfo>("--output");

                    if (output != null && !this.TryWrite(output, model.Name, results, report.Failures, unresolved))
                    {
                        return -1;
                    }

                    // The filter is about what is shown; a result that is left out still counts.
                    return Fails(report.Results, parseResult.GetValue<FailOn>("--fail-on")) ? 1 : 0;
                }
                catch (OperationCanceledException)
                {
                    this.console.MarkupLine("[yellow]Cancelled.[/]");

                    throw;
                }
                catch (Exception exception) when (exception is IOException or InvalidDataException or UnauthorizedAccessException or InvalidModelException or InsufficientExecutionStackException)
                {
                    this.ui.Problem("That model could not be read.", exception.Message);

                    return -1;
                }
                catch (Exception exception)
                {
                    this.ui.Crash(exception);

                    return -1;
                }
            }

            /// <summary>
            /// Tells whether the results make the command fail.
            /// </summary>
            /// <param name="results">the results</param>
            /// <param name="failOn">the severity from which a result counts</param>
            /// <returns>whether a result counts</returns>
            private static bool Fails(IEnumerable<ValidationResult> results, FailOn failOn)
            {
                return failOn switch
                {
                    FailOn.Error => results.Any(result => result.Severity >= Severity.Error),
                    FailOn.Warning => results.Any(result => result.Severity >= Severity.Warning),
                    FailOn.Info => results.Any(),
                    _ => false,
                };
            }

            /// <summary>
            /// The colour a severity is written in.
            /// </summary>
            /// <param name="severity">the severity</param>
            /// <returns>the name of the colour</returns>
            private static string ColourOf(Severity severity)
            {
                return severity switch
                {
                    Severity.Error => "red",
                    Severity.Warning => "yellow",
                    _ => "blue",
                };
            }

            /// <summary>
            /// Splits the values of an option that can be given more than once and with commas.
            /// </summary>
            /// <param name="values">the values as given</param>
            /// <returns>the separate values</returns>
            private static IEnumerable<string> Split(string[]? values)
            {
                return (values ?? Array.Empty<string>())
                    .SelectMany(value => value.Split(',', StringSplitOptions.RemoveEmptyEntries))
                    .Select(value => value.Trim())
                    .Where(value => value.Length > 0);
            }

            /// <summary>
            /// Reads the model and validates its project.
            /// </summary>
            /// <param name="model">the model argument</param>
            /// <param name="entry">the model inside a zip archive, or <c>null</c></param>
            /// <param name="withDiagrams">whether the diagram files are read and validated as well</param>
            /// <param name="settings">the settings of the validation</param>
            /// <param name="cancellationToken">the token cancelling the run</param>
            /// <returns>
            /// the report, or <c>null</c> when the model holds no project, and the number of references that
            /// point to an element that was not found
            /// </returns>
            private async Task<(ValidationReport? Report, int Unresolved)> ValidateAsync(FileInfo model, string? entry, bool withDiagrams, ValidationSettings settings, CancellationToken cancellationToken)
            {
                if (withDiagrams)
                {
                    return await this.ValidateWithDiagramsAsync(model, entry, settings, cancellationToken);
                }

                CapellaProject project;

                if (ModelArchive.IsArchive(model))
                {
                    project = await ModelArchive.ReadAsync(model, FolderOfDiagramFile(entry, '/'), (source, path) => CapellaProject.LoadAsync(source, path, this.loggerFactory, cancellationToken));
                }
                else
                {
                    // The diagram file is next to the model it belongs to.
                    var path = IsDiagramFile(model.Name) ? model.DirectoryName! : model.FullName;

                    project = await CapellaProject.LoadAsync(path, this.loggerFactory, cancellationToken);
                }

                var report = project.Project == null ? null : this.validator.Validate(project.Project, settings, cancellationToken);

                return (report, project.UnresolvedReferences.Count);
            }

            /// <summary>
            /// Reads the model through its diagram files, and validates its project together with these files.
            /// </summary>
            /// <param name="model">the model argument</param>
            /// <param name="entry">the model inside a zip archive, or <c>null</c></param>
            /// <param name="settings">the settings of the validation</param>
            /// <param name="cancellationToken">the token cancelling the run</param>
            /// <returns>
            /// the report, or <c>null</c> when the model holds no project, and the number of references of the
            /// model that point to an element that was not found
            /// </returns>
            /// <exception cref="InvalidDataException">the model or a diagram file could not be read</exception>
            private async Task<(ValidationReport? Report, int Unresolved)> ValidateWithDiagramsAsync(FileInfo model, string? entry, ValidationSettings settings, CancellationToken cancellationToken)
            {
                XmiReaderResult session;

                try
                {
                    if (ModelArchive.IsArchive(model))
                    {
                        session = await ModelArchive.ReadAsync(model, FolderOfModelFile(entry), (source, path) => this.ReadWithDiagramsAsync(source, path, cancellationToken));
                    }
                    else
                    {
                        // The diagram file is next to the model it belongs to.
                        var path = IsModelFile(model.Name) ? model.DirectoryName! : model.FullName;

                        session = await this.ReadWithDiagramsAsync(FileSystemDocumentSource.Instance, path, cancellationToken);
                    }
                }
                catch (FileNotFoundException) when (!IsDiagramFile(entry) && !IsDiagramFile(model.Name))
                {
                    // Nothing is wrong with a model that has no diagrams.
                    this.console.MarkupLine($"[yellow]{Ui.Escape(model.Name)} has no diagram file (.aird). It is validated without diagrams.[/]");

                    return await this.ValidateAsync(model, entry, withDiagrams: false, settings, cancellationToken);
                }
                catch (Exception exception) when (exception is XmlException or IOException or InvalidDataException or UnauthorizedAccessException or InvalidModelException)
                {
                    throw new InvalidDataException($"With --diagrams the diagram files are read as well, and that failed: {DescribeReadError(exception)} Without --diagrams the model is validated without them.", exception);
                }

                var roots = session.Elements.Values.Where(element => element.Container == null).Distinct().ToList();
                var projects = roots.OfType<IProject>().ToList();

                // A library project is in a folder of its own; the project of the diagram file is next to it.
                var project = projects.FirstOrDefault(candidate => IsBesideMainDocument(candidate.QueryDocument())) ?? (projects.Count == 1 ? projects[0] : null);

                if (project == null)
                {
                    return (null, 0);
                }

                var elements = new List<IAurigaElement> { project };
                elements.AddRange(roots.Where(IsOfDiagramFile));

                // Every diagram file refers to the descriptions of the diagrams of Capella, which are not files
                // of the project. Only what the model misses is counted, as without the diagram files.
                var unresolved = session.UnresolvedReferences.Count(reference => !session.Elements.TryGetValue(reference.OwningElementId, out var owner) || !IsOfDiagramFile(owner));

                return (this.validator.Validate(elements, settings, cancellationToken), unresolved);
            }

            /// <summary>
            /// What went wrong while reading, with the file it went wrong in when that is known.
            /// </summary>
            /// <param name="exception">the exception the read ended with</param>
            /// <returns>the description</returns>
            private static string DescribeReadError(Exception exception)
            {
                var document = exception switch
                {
                    XmlException xmlException => xmlException.SourceUri,
                    InvalidModelException invalidModelException => invalidModelException.DocumentName,
                    _ => null,
                };

                return string.IsNullOrEmpty(document) || exception.Message.Contains(document, StringComparison.Ordinal) ? exception.Message : $"{document}: {exception.Message}";
            }

            /// <summary>
            /// Reads the diagram files of a model and the model files they refer to.
            /// </summary>
            /// <param name="source">the source the documents are read from</param>
            /// <param name="path">the diagram file, or the folder that holds it</param>
            /// <param name="cancellationToken">the token cancelling the run</param>
            /// <returns>what was read</returns>
            private async Task<XmiReaderResult> ReadWithDiagramsAsync(IDocumentSource source, string path, CancellationToken cancellationToken)
            {
                using var readers = XmiReaderBuilder.Create().WithLogger(this.loggerFactory);

                return await readers.BuildAirdModelLoader().LoadAsync(source, path, cancellationToken);
            }

            /// <summary>
            /// Writes the results to the file of <c>--output</c>, and reports it when that fails.
            /// </summary>
            /// <param name="output">the file to write</param>
            /// <param name="model">the name of the model</param>
            /// <param name="results">the results</param>
            /// <param name="failures">the rules that could not be run</param>
            /// <param name="unresolved">the number of references that point to an element that was not found</param>
            /// <returns>whether the file was written</returns>
            private bool TryWrite(FileInfo output, string model, List<ValidationResult> results, IReadOnlyList<RuleFailure> failures, int unresolved)
            {
                try
                {
                    ValidationReportWriter.Write(output, model, results, failures, unresolved);
                }
                catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or NotSupportedException)
                {
                    this.ui.Problem("The results could not be written.", $"{output.FullName}: {exception.Message}");

                    return false;
                }

                this.console.MarkupLine($"[grey]Results written to[/] {Ui.Escape(output.FullName)}");
                this.console.WriteLine();

                return true;
            }

            /// <summary>
            /// The folder of a diagram file inside an archive, or the entry itself when it is not one.
            /// </summary>
            /// <param name="entry">the entry, or <c>null</c></param>
            /// <param name="separator">the separator of the path</param>
            /// <returns>the entry to read the model from</returns>
            private static string? FolderOfDiagramFile(string? entry, char separator)
            {
                if (entry == null || !IsDiagramFile(entry))
                {
                    return entry;
                }

                var end = entry.Replace('\\', separator).LastIndexOf(separator);

                return end < 0 ? null : entry.Substring(0, end);
            }

            /// <summary>
            /// The folder of a model file inside an archive, or the entry itself when it is not one. The
            /// diagram file is looked for in that folder.
            /// </summary>
            /// <param name="entry">the entry, or <c>null</c></param>
            /// <returns>the entry to read the diagram file from</returns>
            private static string? FolderOfModelFile(string? entry)
            {
                if (entry == null || !IsModelFile(entry))
                {
                    return entry;
                }

                var end = entry.Replace('\\', '/').LastIndexOf('/');

                return end < 0 ? null : entry.Substring(0, end);
            }

            /// <summary>
            /// Tells whether a name is that of a model file, and not of a diagram file or a folder.
            /// </summary>
            /// <param name="name">the name of the file</param>
            /// <returns>whether the name has the extension of a model file</returns>
            private static bool IsModelFile(string name)
            {
                return name.EndsWith(".capella", StringComparison.OrdinalIgnoreCase) || name.EndsWith(".melodymodeller", StringComparison.OrdinalIgnoreCase);
            }

            /// <summary>
            /// Tells whether a name is that of a diagram file.
            /// </summary>
            /// <param name="name">the name of the file, or <c>null</c></param>
            /// <returns>whether the name has the extension of a diagram file</returns>
            private static bool IsDiagramFile(string? name)
            {
                return name != null && name.EndsWith(".aird", StringComparison.OrdinalIgnoreCase);
            }

            /// <summary>
            /// Tells whether a document is in the folder of the document that was read, which is the diagram
            /// file.
            /// </summary>
            /// <param name="document">the path of the document from that folder, or <c>null</c></param>
            /// <returns>whether the path names a file without a folder</returns>
            private static bool IsBesideMainDocument(string? document)
            {
                return document != null && document.IndexOfAny(PathSeparators) < 0;
            }

            /// <summary>
            /// Tells whether an element is one of a diagram file, and not one of a model file.
            /// </summary>
            /// <param name="element">the element</param>
            /// <returns>whether the class of the element is one of the diagrams</returns>
            private static bool IsOfDiagramFile(IAurigaElement element)
            {
                return element.GetType().Namespace?.StartsWith("Auriga.Diagram", StringComparison.Ordinal) == true;
            }

            /// <summary>
            /// Makes the settings from the options, and reports a rule or category that does not exist.
            /// </summary>
            /// <param name="parseResult">the parsed command line</param>
            /// <param name="settings">the settings</param>
            /// <returns>whether the options name only rules and categories that exist</returns>
            private bool TryReadSettings(ParseResult parseResult, out ValidationSettings settings)
            {
                settings = new ValidationSettings
                {
                    TransitionInterfacesWithComponents = parseResult.GetValue<bool>("--interfaces-with-components"),
                    AllowMixedModesAndStates = parseResult.GetValue<bool>("--allow-mixed-modes-and-states"),
                    AllowMultipleInheritance = parseResult.GetValue<bool>("--allow-multiple-inheritance"),
                    AllowMultipleDeployment = parseResult.GetValue<bool>("--allow-multiple-deployment"),
                };

                return this.TryAdd(Split(parseResult.GetValue<string[]>("--enable")), settings.EnabledRules, settings.EnabledCategories, enabling: true)
                       && this.TryAdd(Split(parseResult.GetValue<string[]>("--disable")), settings.DisabledRules, settings.DisabledCategories, enabling: false);
            }

            /// <summary>
            /// Sorts names into rules and categories.
            /// </summary>
            /// <param name="names">the names as given</param>
            /// <param name="rules">gets the names that are a rule</param>
            /// <param name="categories">gets the names that are a category</param>
            /// <param name="enabling">whether the names are to be checked, so that a rule without a check is worth a remark</param>
            /// <returns>whether every name is a rule or a category</returns>
            private bool TryAdd(IEnumerable<string> names, ISet<string> rules, ISet<string> categories, bool enabling)
            {
                foreach (var name in names)
                {
                    var rule = this.validator.Catalogue.Rules.FirstOrDefault(candidate => string.Equals(candidate.Id, name, StringComparison.OrdinalIgnoreCase));
                    var category = name.Trim('/');

                    if (rule != null)
                    {
                        rules.Add(rule.Id);

                        if (enabling && !this.validator.SupportedRules.Contains(rule.Id))
                        {
                            this.console.MarkupLine($"[yellow]{Ui.Escape(rule.Id)} is not checked, this tool has no check for it.[/] [grey]{Ui.Escape(rule.NotSupportedReason)}[/]");
                        }
                    }
                    else if (this.validator.Catalogue.Rules.Any(candidate => candidate.Category.Equals(category, StringComparison.OrdinalIgnoreCase) || candidate.Category.StartsWith(category + "/", StringComparison.OrdinalIgnoreCase)))
                    {
                        categories.Add(category);
                    }
                    else
                    {
                        this.ui.Problem("That is not a rule or a category of rules. The command 'rules' lists them.", name);

                        return false;
                    }
                }

                return true;
            }

            /// <summary>
            /// Writes the outcome: the number of results of each rule, every result when asked, and the rules
            /// that could not be run.
            /// </summary>
            /// <param name="results">the results</param>
            /// <param name="failures">the rules that could not be run</param>
            /// <param name="model">the model they are about</param>
            /// <param name="details">whether every result is listed</param>
            /// <param name="elapsed">how long reading and validating took</param>
            private void Render(List<ValidationResult> results, IReadOnlyList<RuleFailure> failures, FileInfo model, bool details, TimeSpan elapsed)
            {
                this.console.WriteLine();

                if (results.Count > 0)
                {
                    var table = new Table()
                        .RoundedBorder()
                        .BorderColor(Color.Grey)
                        .Title($"[bold]{Ui.Escape(model.Name)}[/]")
                        .AddColumn("[grey]severity[/]")
                        .AddColumn("[bold]rule[/]")
                        .AddColumn("[grey]what it checks[/]")
                        .AddColumn("[grey]results[/]", column => column.RightAligned());

                    foreach (var group in results.GroupBy(result => (result.Rule, result.Severity)).OrderByDescending(group => group.Key.Severity).ThenBy(group => group.Key.Rule.Id, StringComparer.Ordinal))
                    {
                        table.AddRow(
                            $"[{ColourOf(group.Key.Severity)}]{group.Key.Severity}[/]",
                            Ui.Escape(group.Key.Rule.Id),
                            Ui.Escape(group.Key.Rule.Name),
                            group.Count().ToString(CultureInfo.InvariantCulture));
                    }

                    this.console.Write(table);
                    this.console.WriteLine();
                }

                if (details)
                {
                    foreach (var result in results.OrderByDescending(result => result.Severity).ThenBy(result => result.Rule.Id, StringComparer.Ordinal))
                    {
                        this.console.MarkupLine($"[{ColourOf(result.Severity)}]{result.Severity}[/] [bold]{Ui.Escape(result.Rule.Id)}[/] {Ui.Escape(result.Message)}");
                        this.console.MarkupLine($"  [grey]{Ui.Escape(ElementPath.Of(result.Element))}[/]");
                    }

                    this.console.WriteLine();
                }

                foreach (var failure in failures)
                {
                    this.console.MarkupLine($"[yellow]The rule {Ui.Escape(failure.Rule.Id)} could not be run:[/] {Ui.Escape(failure.Exception.Message)}");
                }

                var errors = results.Count(result => result.Severity == Severity.Error);
                var warnings = results.Count(result => result.Severity == Severity.Warning);
                var infos = results.Count - errors - warnings;

                this.console.MarkupLine($"[bold]{errors} error(s), {warnings} warning(s), {infos} remark(s)[/][grey], validated in {Ui.Duration(elapsed)}[/]");

                if (results.Count > 0 && !details)
                {
                    this.console.MarkupLine("[grey]List every result with[/] [bold]--details[/][grey], or write them to a file with[/] [bold]--output[/]");
                }

                this.console.WriteLine();
            }
        }
    }
}
