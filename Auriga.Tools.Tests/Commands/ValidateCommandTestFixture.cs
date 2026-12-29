// ------------------------------------------------------------------------------------------------
// <copyright file="ValidateCommandTestFixture.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Tools.Tests.Commands
{
    using System;
    using System.Collections.Generic;
    using System.CommandLine;
    using System.IO;
    using System.IO.Compression;
    using System.Linq;
    using System.Text.Json;
    using System.Threading;
    using System.Threading.Tasks;

    using Auriga.Model.Capellamodeller;
    using Auriga.Model.La;
    using Auriga.Tools.Commands;
    using Auriga.Tools.Services;
    using Auriga.Validation;

    using Microsoft.Extensions.Logging.Abstractions;

    using Moq;

    using NUnit.Framework;

    /// <summary>
    /// Tests the validate command on the coffee machine model, with a validator that has two rules of the
    /// test: an error on the project and a warning on every logical component.
    /// </summary>
    [TestFixture]
    public class ValidateCommandTestFixture
    {
        private RootCommand root = null!;

        private ValidationScope scope = null!;

        private Mock<IVersionChecker> versionChecker = null!;

        private ValidateCommand.Handler handler = null!;

        private RecordingConsole console = null!;

        private CancellationTokenSource cancellation = null!;

        private string model = string.Empty;

        [SetUp]
        public void SetUp()
        {
            this.cancellation = new CancellationTokenSource();
            this.model = Path.Combine(TestContext.CurrentContext.TestDirectory, "TestData", "coffee-machine-demo.aird");

            this.root = new RootCommand();
            this.root.Add(new ValidateCommand());

            this.scope = ValidationBuilder.Create()
                .AddRule(new RuleDefinition("TEST_01", "Always an error", "Reports the project.", "test/project", Severity.Error))
                .AddRule(new RuleDefinition("TEST_02", "Always a warning", "Reports every logical component.", "test/components", Severity.Warning))
                .AddRule(new RuleDefinition("TEST_03", "Throws", "Throws for the project.", "test/project", Severity.Error, false))
                .AddRule(new RuleDefinition("TEST_04", "Cancels", "Cancels the run.", "test/project", Severity.Error, false))
                .AddRule(new RuleDefinition("TEST_05", "Has no check", "Is never checked.", "test/project", Severity.Error, false, "It needs something this tool does not have."))
                .AddRule(new RuleDefinition("TEST_06", "Names the settings", "Reports each preference that is on.", "test/settings", Severity.Info, false))
                .AddRuleChecker(new TestChecker(this.cancellation));

            this.versionChecker = new Mock<IVersionChecker>();
            this.console = new RecordingConsole();
            this.handler = new ValidateCommand.Handler(this.scope.BuildModelValidator(), this.versionChecker.Object, this.console.Console, NullLoggerFactory.Instance);
        }

        [TearDown]
        public void TearDown()
        {
            this.scope.Dispose();
            this.cancellation.Dispose();
        }

        [Test]
        public void Verify_that_the_handler_guards_its_arguments()
        {
            var validator = this.scope.BuildModelValidator();

            Assert.Multiple(() =>
            {
                Assert.That(() => new ValidateCommand.Handler(null!, this.versionChecker.Object, this.console.Console, NullLoggerFactory.Instance), Throws.ArgumentNullException);
                Assert.That(() => new ValidateCommand.Handler(validator, null!, this.console.Console, NullLoggerFactory.Instance), Throws.ArgumentNullException);
                Assert.That(() => new ValidateCommand.Handler(validator, this.versionChecker.Object, null!, NullLoggerFactory.Instance), Throws.ArgumentNullException);
                Assert.That(() => new ValidateCommand.Handler(validator, this.versionChecker.Object, this.console.Console, null!), Throws.ArgumentNullException);
            });
        }

        [TestCase(".aird")]
        [TestCase(".capella")]
        public async Task Verify_that_a_model_is_validated_and_an_error_gives_exit_code_one(string extension)
        {
            var result = await this.Run(Path.ChangeExtension(this.model, extension), "--enable", "test/components");

            Assert.Multiple(() =>
            {
                Assert.That(result, Is.EqualTo(1));
                Assert.That(this.console.Output, Does.Contain("TEST_01").And.Contain("Always an error").And.Contain("TEST_02").And.Contain("1 error(s)"));
                Assert.That(this.console.Output, Does.Not.Contain("The project is reported"), "a result is listed only with --details");
                this.versionChecker.Verify(checker => checker.ExecuteAsync(It.IsAny<CancellationToken>()), Times.Once);
            });
        }

        [Test]
        public async Task Verify_that_details_list_every_result_with_its_path()
        {
            await this.Run(this.model, "--details", "--disable", "design,integrity,quality,transition");

            Assert.That(this.console.Output, Does.Contain("The project is reported").And.Contain("/coffee-machine-demo"));
        }

        [TestCase("Never", "Info", 0)]
        [TestCase("Error", "Info", 1)]
        [TestCase("Warning", "Info", 1)]
        [TestCase("Info", "Info", 1)]
        [TestCase("Error", "Error", 1)]
        public async Task Verify_that_the_exit_code_follows_fail_on(string failOn, string minimum, int expected)
        {
            Assert.That(await this.Run(this.model, "--fail-on", failOn, "--min-severity", minimum), Is.EqualTo(expected));
        }

        [Test]
        public async Task Verify_that_a_result_that_is_left_out_still_counts_for_the_exit_code()
        {
            var result = await this.Run(this.model, "--disable", "TEST_01", "--min-severity", "Error", "--fail-on", "Warning");

            Assert.Multiple(() =>
            {
                Assert.That(result, Is.EqualTo(1), "the warnings are not shown, and still make the command fail");
                Assert.That(this.console.Output, Does.Contain("0 error(s), 0 warning(s), 0 remark(s)"));
            });
        }

        [TestCase("Warning", 1)]
        [TestCase("Info", 1)]
        [TestCase("Error", 0)]
        public async Task Verify_that_a_warning_alone_fails_from_fail_on_warning(string failOn, int expected)
        {
            Assert.That(await this.Run(this.model, "--disable", "TEST_01", "--fail-on", failOn), Is.EqualTo(expected));
        }

        [Test]
        public async Task Verify_that_the_options_can_come_before_the_model()
        {
            var parsed = this.root.Parse(new[] { "validate", "--no-logo", "--disable", "design,integrity,quality,transition", "--disable", "TEST_01", "--enable", "test/components", this.model });

            var result = await this.handler.InvokeAsync(parsed, this.cancellation.Token);

            Assert.Multiple(() =>
            {
                Assert.That(parsed.Errors, Is.Empty);
                Assert.That(result, Is.EqualTo(0));
                Assert.That(this.console.Output, Does.Contain("TEST_02").And.Not.Contain("TEST_01"));
            });
        }

        [TestCase("--interfaces-with-components", "TransitionInterfacesWithComponents")]
        [TestCase("--allow-mixed-modes-and-states", "AllowMixedModesAndStates")]
        [TestCase("--allow-multiple-inheritance", "AllowMultipleInheritance")]
        [TestCase("--allow-multiple-deployment", "AllowMultipleDeployment")]
        public async Task Verify_that_a_preference_of_Capella_reaches_the_settings(string option, string setting)
        {
            await this.Run(this.model, "--enable", "TEST_06", "--details", option);

            var others = Preferences.Where(name => name != setting).ToList();

            Assert.Multiple(() =>
            {
                Assert.That(this.console.Output, Does.Contain($"setting {setting} is on"));

                foreach (var other in others)
                {
                    Assert.That(this.console.Output, Does.Not.Contain($"setting {other} is on"));
                }
            });
        }

        [Test]
        public async Task Verify_that_no_preference_of_Capella_is_on_by_default()
        {
            await this.Run(this.model, "--enable", "TEST_06", "--details");

            Assert.That(this.console.Output, Does.Not.Contain("is on"));
        }

        [Test]
        public async Task Verify_that_enabling_a_rule_without_a_check_is_remarked()
        {
            var result = await this.Run(this.model, "--enable", "test_05", "--disable", "TEST_01");

            Assert.Multiple(() =>
            {
                Assert.That(result, Is.EqualTo(0));
                Assert.That(this.console.Output, Does.Contain("TEST_05 is not checked").And.Contain("It needs something this tool does not have."));
            });
        }

        [Test]
        public async Task Verify_that_references_to_elements_that_are_not_found_are_reported()
        {
            var folder = Path.Combine(TestContext.CurrentContext.WorkDirectory, "validate-unresolved");
            Directory.CreateDirectory(folder);

            var broken = Path.Combine(folder, "coffee-machine-demo.capella");
            var json = Path.Combine(folder, "results.json");
            var text = File.ReadAllText(Path.ChangeExtension(this.model, ".capella"));
            var at = text.IndexOf("abstractType=\"#", StringComparison.Ordinal);

            Assert.That(at, Is.GreaterThan(0), "the model has a reference to break");

            File.WriteAllText(broken, text.Insert(at + "abstractType=\"#".Length, "no-such-element-"));

            await this.Run(broken, "-o", json);

            using var incomplete = JsonDocument.Parse(File.ReadAllText(json));

            await this.Run(this.model, "-o", json);

            using var complete = JsonDocument.Parse(File.ReadAllText(json));

            Assert.Multiple(() =>
            {
                Assert.That(incomplete.RootElement.GetProperty("summary").GetProperty("unresolvedReferences").GetInt32(), Is.EqualTo(1));
                Assert.That(complete.RootElement.GetProperty("summary").GetProperty("unresolvedReferences").GetInt32(), Is.Zero);
                Assert.That(this.console.Output, Does.Contain("1 reference(s) point to elements that were not found"));
                Assert.That(this.console.Output.Split("point to elements that were not found"), Has.Length.EqualTo(2), "the complete model gets no such line");
            });
        }

        [Test]
        public async Task Verify_that_results_that_cannot_be_written_are_reported_as_such()
        {
            var folder = Path.Combine(TestContext.CurrentContext.WorkDirectory, "validate-output-is-a-folder");
            Directory.CreateDirectory(folder);

            var result = await this.Run(this.model, "-o", folder);

            Assert.Multiple(() =>
            {
                Assert.That(result, Is.EqualTo(-1));
                Assert.That(this.console.Output, Does.Contain("The results could not be written").And.Not.Contain("could not be read"));
            });
        }

        [Test]
        public void Verify_that_the_help_of_the_model_names_a_capella_file()
        {
            Assert.That(new ValidateCommand().Arguments[0].Description, Does.Contain(".capella"));
        }

        [Test]
        public async Task Verify_that_rules_and_categories_are_switched_off_and_on()
        {
            var withoutError = await this.Run(this.model, "--disable", "test_01", "--disable", "design,integrity,quality,transition", "--fail-on", "Error");
            var withoutTest = await this.Run(this.model, "--disable", "test/", "--min-severity", "Error", "--disable", "design,integrity,quality,transition");

            Assert.Multiple(() =>
            {
                Assert.That(withoutError, Is.EqualTo(0), "only the warnings are left");
                Assert.That(withoutTest, Is.EqualTo(0));
                Assert.That(this.console.Output, Does.Contain("0 error(s), 0 warning(s), 0 remark(s)"));
            });
        }

        [Test]
        public async Task Verify_that_an_unknown_rule_or_category_is_refused()
        {
            var result = await this.Run(this.model, "--enable", "NO_SUCH_RULE");

            Assert.Multiple(() =>
            {
                Assert.That(result, Is.EqualTo(-1));
                Assert.That(this.console.Output, Does.Contain("NO_SUCH_RULE").And.Contain("not a rule or a category"));
            });
        }

        [Test]
        public async Task Verify_that_a_rule_that_could_not_be_run_is_named()
        {
            var result = await this.Run(this.model, "--enable", "TEST_03", "--disable", "TEST_01");

            Assert.Multiple(() =>
            {
                Assert.That(result, Is.EqualTo(0));
                Assert.That(this.console.Output, Does.Contain("TEST_03 could not be run").And.Contain("The check failed"));
            });
        }

        [Test]
        public async Task Verify_that_the_results_are_written_as_json_and_as_csv()
        {
            var folder = Path.Combine(TestContext.CurrentContext.WorkDirectory, "validate-output");
            var json = Path.Combine(folder, "results.json");
            var csv = Path.Combine(folder, "results.csv");

            await this.Run(this.model, "-o", json, "--min-severity", "Error", "--enable", "TEST_03");
            await this.Run(this.model, "--output", csv, "--min-severity", "Error");

            using var document = JsonDocument.Parse(File.ReadAllText(json));
            var first = document.RootElement.GetProperty("results")[0];
            var lines = File.ReadAllLines(csv);

            Assert.Multiple(() =>
            {
                Assert.That(document.RootElement.GetProperty("model").GetString(), Is.EqualTo("coffee-machine-demo.aird"));
                Assert.That(document.RootElement.GetProperty("summary").GetProperty("errors").GetInt32(), Is.EqualTo(1));
                Assert.That(document.RootElement.GetProperty("summary").GetProperty("rulesNotRun").GetInt32(), Is.EqualTo(1));
                Assert.That(document.RootElement.GetProperty("rulesNotRun")[0].GetProperty("rule").GetString(), Is.EqualTo("TEST_03"));
                Assert.That(first.GetProperty("rule").GetString(), Is.EqualTo("TEST_01"));
                Assert.That(first.GetProperty("severity").GetString(), Is.EqualTo("Error"));
                Assert.That(first.GetProperty("message").GetString(), Is.EqualTo("The project is reported, with a \"quote\", a comma"));
                Assert.That(first.GetProperty("element").GetProperty("type").GetString(), Is.EqualTo("Project"));
                Assert.That(first.GetProperty("element").GetProperty("document").GetString(), Is.EqualTo("coffee-machine-demo.capella"));
                Assert.That(first.GetProperty("relatedElements").GetArrayLength(), Is.EqualTo(1));

                Assert.That(lines[0], Is.EqualTo("severity,rule,category,element,type,path,document,message"));
                Assert.That(lines, Has.Length.EqualTo(2));
                Assert.That(lines[1], Does.StartWith("Error,TEST_01,test/project,").And.EndWith(",\"The project is reported, with a \"\"quote\"\", a comma\""));
                Assert.That(this.console.Output, Does.Contain("Results written to"));
            });
        }

        [Test]
        public void Verify_that_the_report_writer_guards_its_arguments()
        {
            var file = new FileInfo(Path.Combine(TestContext.CurrentContext.WorkDirectory, "never.json"));

            Assert.Multiple(() =>
            {
                Assert.That(() => ValidationReportWriter.Write(null!, "model", new List<ValidationResult>(), new List<RuleFailure>()), Throws.ArgumentNullException);
                Assert.That(() => ValidationReportWriter.Write(file, "model", null!, new List<RuleFailure>()), Throws.ArgumentNullException);
                Assert.That(() => ValidationReportWriter.Write(file, "model", new List<ValidationResult>(), null!), Throws.ArgumentNullException);
            });
        }

        [TestCase(null)]
        [TestCase("coffee-machine")]
        [TestCase("coffee-machine/coffee-machine-demo.aird")]
        public async Task Verify_that_a_zip_model_is_validated(string? entry)
        {
            var archive = this.ZipModel("validate.zip");

            var result = entry == null ? await this.Run(archive) : await this.Run(archive, "--entry", entry);

            Assert.Multiple(() =>
            {
                Assert.That(result, Is.EqualTo(1));
                Assert.That(this.console.Output, Does.Contain("TEST_01"));
                Assert.That(() => File.Delete(archive), Throws.Nothing, "the archive is closed");
            });
        }

        [TestCase(".aird")]
        [TestCase(".capella")]
        [TestCase("")]
        public async Task Verify_that_the_diagram_files_change_nothing_for_a_model_without_unknown_attributes(string extension)
        {
            var folder = Path.Combine(TestContext.CurrentContext.WorkDirectory, "validate-diagrams-same" + extension);
            Directory.CreateDirectory(folder);

            var without = Path.Combine(folder, "without.json");
            var with = Path.Combine(folder, "with.json");
            var path = extension.Length == 0 ? Path.GetDirectoryName(this.model)! : Path.ChangeExtension(this.model, extension);

            var first = await this.RunEverything(path, "-o", without);
            var second = await this.RunEverything(path, "--diagrams", "-o", with);

            Assert.Multiple(() =>
            {
                Assert.That(second, Is.EqualTo(first));
                Assert.That(File.ReadAllText(with), Is.EqualTo(File.ReadAllText(without)), "the results, and the number of references that were not found");
                Assert.That(File.ReadAllText(without), Does.Contain("\"rule\""), "there are results to compare");
            });
        }

        [Test]
        public async Task Verify_that_an_unknown_attribute_in_a_diagram_file_is_reported_only_with_diagrams()
        {
            var folder = Path.Combine(TestContext.CurrentContext.WorkDirectory, "validate-diagrams-attribute");
            var copy = this.CopyModel(folder, text => text.Replace("<viewpoint:DAnalysis ", "<viewpoint:DAnalysis colour=\"red\" ", StringComparison.Ordinal));

            var off = await this.Run(copy, "--disable", "TEST_01", "--enable", "I_44");

            Assert.That(this.console.Output, Does.Not.Contain("I_44"), "the diagram files are not read by default");

            var on = await this.Run(copy, "--disable", "TEST_01", "--enable", "I_44", "--diagrams", "--details");

            Assert.Multiple(() =>
            {
                Assert.That(off, Is.Zero);
                Assert.That(on, Is.EqualTo(1), "I_44 is an error");
                Assert.That(this.console.Output, Does.Contain("I_44").And.Contain("1 error(s)"));
                Assert.That(this.console.Output.Replace(Environment.NewLine, " ", StringComparison.Ordinal), Does.Contain("has the attribute 'colour' with the value 'red'"));
            });
        }

        [Test]
        public async Task Verify_that_a_zip_model_is_validated_with_its_diagram_files()
        {
            var folder = Path.Combine(TestContext.CurrentContext.WorkDirectory, "validate-diagrams-zip");
            var copy = this.CopyModel(folder, text => text.Replace("<viewpoint:DAnalysis ", "<viewpoint:DAnalysis colour=\"red\" ", StringComparison.Ordinal));
            var archive = Path.Combine(TestContext.CurrentContext.WorkDirectory, "validate-diagrams.zip");
            File.Delete(archive);

            using (var zip = ZipFile.Open(archive, ZipArchiveMode.Create))
            {
                zip.CreateEntryFromFile(copy, "coffee-machine/coffee-machine-demo.aird");
                zip.CreateEntryFromFile(Path.ChangeExtension(copy, ".capella"), "coffee-machine/coffee-machine-demo.capella");
            }

            var root = await this.Run(archive, "--disable", "TEST_01", "--enable", "I_44", "--diagrams");
            var file = await this.Run(archive, "--disable", "TEST_01", "--enable", "I_44", "--diagrams", "--entry", "coffee-machine/coffee-machine-demo.capella");
            var off = await this.Run(archive, "--disable", "TEST_01", "--enable", "I_44");

            Assert.Multiple(() =>
            {
                Assert.That(root, Is.EqualTo(1));
                Assert.That(file, Is.EqualTo(1));
                Assert.That(off, Is.Zero);
                Assert.That(() => File.Delete(archive), Throws.Nothing, "the archive is closed");
            });
        }

        [Test]
        public async Task Verify_that_a_diagram_file_that_cannot_be_read_matters_only_with_diagrams()
        {
            var folder = Path.Combine(TestContext.CurrentContext.WorkDirectory, "validate-diagrams-broken");
            var copy = this.CopyModel(folder, text => text.Substring(0, text.Length / 2));

            var off = await this.Run(Path.ChangeExtension(copy, ".capella"));

            Assert.That(this.console.Output, Does.Contain("TEST_01").And.Not.Contain("could not be read"));

            var on = await this.Run(Path.ChangeExtension(copy, ".capella"), "--diagrams");

            Assert.Multiple(() =>
            {
                Assert.That(off, Is.EqualTo(1), "the model is validated without its diagram files");
                Assert.That(on, Is.EqualTo(-1));
                Assert.That(this.console.Output, Does.Contain("could not be read").And.Contain("--diagrams").And.Contain(Path.GetFileName(copy)), "the message names the file");
            });
        }

        [Test]
        public async Task Verify_that_a_model_without_a_diagram_file_is_validated_with_a_warning()
        {
            var folder = Path.Combine(TestContext.CurrentContext.WorkDirectory, "validate-diagrams-missing");
            var copy = this.CopyModel(folder, text => text);

            File.Delete(copy);

            var file = await this.Run(Path.ChangeExtension(copy, ".capella"), "--diagrams");
            var directory = await this.Run(folder, "--diagrams");
            var clean = await this.Run(folder, "--diagrams", "--disable", "TEST_01");

            Assert.Multiple(() =>
            {
                Assert.That(file, Is.EqualTo(1), "the exit code is that of the model");
                Assert.That(directory, Is.EqualTo(1));
                Assert.That(clean, Is.Zero);
                Assert.That(this.console.Output, Does.Contain("TEST_01").And.Contain("has no diagram file").And.Not.Contain("could not be read"));
            });
        }

        [Test]
        public async Task Verify_that_a_model_that_is_not_there_or_cannot_be_read_is_reported()
        {
            var missing = await this.Run(Path.Combine(TestContext.CurrentContext.WorkDirectory, "no-such-model.capella"));
            var entry = await this.Run(this.model, "--entry", "inside");

            var broken = Path.Combine(TestContext.CurrentContext.WorkDirectory, "not-a-zip.zip");
            File.WriteAllText(broken, "not a zip archive");

            var unreadable = await this.Run(broken);

            Assert.Multiple(() =>
            {
                Assert.That(missing, Is.EqualTo(-1));
                Assert.That(entry, Is.EqualTo(-1));
                Assert.That(unreadable, Is.EqualTo(-1));
                Assert.That(this.console.Output, Does.Contain("does not exist").And.Contain("--entry names a model inside a .zip archive").And.Contain("could not be read"));
            });
        }

        [Test]
        public void Verify_that_a_run_is_cancelled()
        {
            Assert.Multiple(() =>
            {
                Assert.That(() => this.Run(this.model, "--enable", "TEST_04"), Throws.InstanceOf<OperationCanceledException>());
                Assert.That(this.console.Output, Does.Contain("Cancelled."));
            });
        }

        [Test]
        public void Verify_that_a_run_that_was_cancelled_before_it_started_does_nothing()
        {
            this.cancellation.Cancel();

            Assert.Multiple(() =>
            {
                Assert.That(() => this.Run(this.model), Throws.InstanceOf<OperationCanceledException>());
                this.versionChecker.Verify(checker => checker.ExecuteAsync(It.IsAny<CancellationToken>()), Times.Never);
            });
        }

        /// <summary>
        /// Runs the command on a model with more options. The rules of Capella are switched off, so that
        /// only the rules of the test report.
        /// </summary>
        private Task<int> Run(string path, params string[] options)
        {
            var arguments = new List<string> { "validate", path, "--no-logo", "--disable", "design,integrity,quality,transition" };
            arguments.AddRange(options);

            return this.handler.InvokeAsync(this.root.Parse(arguments), this.cancellation.Token);
        }

        /// <summary>
        /// Runs the command with the rules of Capella that are on by default, and without those of the test.
        /// </summary>
        private Task<int> RunEverything(string path, params string[] options)
        {
            var arguments = new List<string> { "validate", path, "--no-logo", "--disable", "test" };
            arguments.AddRange(options);

            return this.handler.InvokeAsync(this.root.Parse(arguments), this.cancellation.Token);
        }

        /// <summary>
        /// Copies the model to a folder, with a change to the text of its diagram file.
        /// </summary>
        /// <returns>the diagram file of the copy</returns>
        private string CopyModel(string folder, Func<string, string> change)
        {
            Directory.CreateDirectory(folder);

            var diagrams = Path.Combine(folder, "coffee-machine-demo.aird");

            File.Copy(Path.ChangeExtension(this.model, ".capella"), Path.ChangeExtension(diagrams, ".capella"), true);
            File.WriteAllText(diagrams, change(File.ReadAllText(this.model)));

            return diagrams;
        }

        /// <summary>
        /// Zips the model under a project folder.
        /// </summary>
        private string ZipModel(string name)
        {
            var archive = Path.Combine(TestContext.CurrentContext.WorkDirectory, name);
            File.Delete(archive);

            using var zip = ZipFile.Open(archive, ZipArchiveMode.Create);
            zip.CreateEntryFromFile(this.model, "coffee-machine/coffee-machine-demo.aird");
            zip.CreateEntryFromFile(Path.ChangeExtension(this.model, ".capella"), "coffee-machine/coffee-machine-demo.capella");

            return archive;
        }

        private static readonly string[] Preferences = { "TransitionInterfacesWithComponents", "AllowMixedModesAndStates", "AllowMultipleInheritance", "AllowMultipleDeployment" };

        private sealed class TestChecker : RuleChecker
        {
            private readonly CancellationTokenSource cancellation;

            public TestChecker(CancellationTokenSource cancellation)
            {
                this.cancellation = cancellation;
            }

            [Rule("TEST_01")]
            public IEnumerable<Violation> CheckProject(IProject project, IValidationContext context)
            {
                yield return Violation(project, "The project is reported, with a \"quote\", a comma", project);
            }

            [Rule("TEST_02")]
            public IEnumerable<Violation> CheckComponent(ILogicalComponent component, IValidationContext context)
            {
                yield return Violation(component, "A logical component");
            }

            [Rule("TEST_03")]
            public IEnumerable<Violation> CheckThrows(IProject project, IValidationContext context)
            {
                throw new InvalidOperationException("The check failed");
            }

            [Rule("TEST_06")]
            public IEnumerable<Violation> CheckSettings(IProject project, IValidationContext context)
            {
                var settings = new Dictionary<string, bool>
                {
                    ["TransitionInterfacesWithComponents"] = context.Settings.TransitionInterfacesWithComponents,
                    ["AllowMixedModesAndStates"] = context.Settings.AllowMixedModesAndStates,
                    ["AllowMultipleInheritance"] = context.Settings.AllowMultipleInheritance,
                    ["AllowMultipleDeployment"] = context.Settings.AllowMultipleDeployment,
                };

                foreach (var setting in settings.Where(setting => setting.Value))
                {
                    yield return Violation(project, $"setting {setting.Key} is on");
                }
            }

            [Rule("TEST_04")]
            public IEnumerable<Violation> CheckCancels(IProject project, IValidationContext context)
            {
                this.cancellation.Cancel();
                context.CancellationToken.ThrowIfCancellationRequested();

                yield break;
            }
        }
    }
}
