// ------------------------------------------------------------------------------------------------
// <copyright file="CommandSurfaceTestFixture.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Tools.Tests
{
    using System.CommandLine;
    using System.IO;
    using System.Linq;

    using Auriga.Tools.Commands;
    using Auriga.Tools.Presentation;
    using Auriga.Tools.Resources;
    using Auriga.Tools.Services;

    using Microsoft.Extensions.Logging.Abstractions;

    using Moq;

    using NUnit.Framework;

    /// <summary>
    /// Pins the command line itself. Option names are the tool's contract — they end up in other
    /// people's scripts and CI jobs — so renaming one should fail here rather than silently break a
    /// caller after release.
    /// </summary>
    [TestFixture]
    public class CommandSurfaceTestFixture
    {
        /// <summary>
        /// The options the export command documents, and that other people's scripts rely on.
        /// </summary>
        private static readonly string[] ExportOptions =
        {
            "--output", "--format", "--scale", "--dpi", "--background", "--quality", "--open", "--name", "--no-logo", "--log-level",
        };

        /// <summary>
        /// The options the list command documents.
        /// </summary>
        private static readonly string[] ListOptions = { "--name", "--no-logo", "--log-level" };

        /// <summary>
        /// The options the validate command documents.
        /// </summary>
        private static readonly string[] ValidateOptions =
        {
            "--enable", "--disable", "--min-severity", "--fail-on", "--details", "--output", "--diagrams", "--interfaces-with-components", "--entry", "--no-logo", "--log-level",
            "--allow-mixed-modes-and-states", "--allow-multiple-inheritance", "--allow-multiple-deployment",
        };

        /// <summary>
        /// The options the rules command documents.
        /// </summary>
        private static readonly string[] RulesOptions = { "--category", "--no-logo" };

        [Test]
        public void Verify_that_validate_and_rules_carry_the_options_they_document()
        {
            var validate = new ValidateCommand();
            var rules = new RulesCommand();
            var parsed = validate.Parse("model.capella");

            Assert.Multiple(() =>
            {
                Assert.That(validate.Name, Is.EqualTo("validate"));
                Assert.That(validate.Arguments.Select(argument => argument.Name), Does.Contain("model"));
                Assert.That(validate.Options.Select(option => option.Name), Is.EquivalentTo(ValidateOptions), "validate selects no representations, so it has no --name");
                Assert.That(validate.Options.Single(option => option.Name == "--output").Aliases, Does.Contain("-o"));
                Assert.That(parsed.GetValue<Auriga.Validation.Severity>("--min-severity"), Is.EqualTo(Auriga.Validation.Severity.Info));
                Assert.That(parsed.GetValue<FailOn>("--fail-on"), Is.EqualTo(FailOn.Error));
                Assert.That(parsed.GetValue<bool>("--details"), Is.False);
                Assert.That(parsed.GetValue<bool>("--diagrams"), Is.False, "the diagram files are read only when asked");
                Assert.That(parsed.GetValue<bool>("--interfaces-with-components"), Is.False);
                Assert.That(parsed.GetValue<FileInfo>("--output"), Is.Null);

                Assert.That(rules.Name, Is.EqualTo("rules"));
                Assert.That(rules.Options.Select(option => option.Name), Is.EquivalentTo(RulesOptions));
                Assert.That(rules.Options.Single(option => option.Name == "--category").Aliases, Does.Contain("-c"));
            });
        }

        [Test]
        public void Verify_that_export_carries_the_options_it_documents()
        {
            var command = new ExportCommand();
            var options = command.Options.Select(option => option.Name).ToList();

            Assert.Multiple(() =>
            {
                Assert.That(command.Name, Is.EqualTo("export"));
                Assert.That(command.Arguments.Select(argument => argument.Name), Does.Contain("model"));
                Assert.That(options, Is.SupersetOf(ExportOptions));

                Assert.That(command.Options.Single(option => option.Name == "--output").Aliases, Does.Contain("-o"));
                Assert.That(command.Options.Single(option => option.Name == "--format").Aliases, Does.Contain("-f"));
                Assert.That(command.Options.Single(option => option.Name == "--name").Aliases, Does.Contain("-n"));
            });
        }

        [Test]
        public void Verify_that_list_carries_the_options_it_documents()
        {
            var command = new ListCommand();

            Assert.Multiple(() =>
            {
                Assert.That(command.Name, Is.EqualTo("list"));
                Assert.That(command.Arguments.Select(argument => argument.Name), Does.Contain("model"));
                Assert.That(command.Options.Select(option => option.Name), Is.SupersetOf(ListOptions));
            });
        }

        [Test]
        public void Verify_that_the_defaults_are_the_documented_ones()
        {
            var parsed = new ExportCommand().Parse("model.aird");

            Assert.Multiple(() =>
            {
                Assert.That(parsed.GetValue<FileInfo>("model")!.Name, Is.EqualTo("model.aird"));
                Assert.That(parsed.GetValue<string>("--format"), Is.EqualTo("svg,png"));
                Assert.That(parsed.GetValue<DirectoryInfo>("--output")!.Name, Is.EqualTo("auriga-export"));
                Assert.That(parsed.GetValue<double>("--scale"), Is.EqualTo(1));
                Assert.That(parsed.GetValue<int>("--quality"), Is.EqualTo(90));
                Assert.That(parsed.GetValue<bool>("--no-logo"), Is.False);
            });
        }

        [Test]
        public void Verify_that_the_splash_screen_carries_the_running_version()
        {
            var logo = ResourceLoader.QueryLogo();

            Assert.Multiple(() =>
            {
                Assert.That(logo, Does.Contain("AURIGA TOOLS version:"));
                Assert.That(logo, Does.Not.Contain("aurigaToolsVersion"), "the placeholder is substituted");
                Assert.That(logo, Does.Contain(ResourceLoader.QueryVersion()));
                Assert.That(logo, Does.Contain("stariongroup.eu"));
                Assert.That(() => ResourceLoader.LoadEmbeddedResource("Auriga.Tools.Resources.nothing.txt"), Throws.Exception);
                Assert.That(() => ResourceLoader.LoadEmbeddedResource(string.Empty), Throws.ArgumentException);
            });
        }

        [Test]
        public void Verify_that_a_diagram_name_is_escaped_before_it_reaches_the_console()
        {
            // Capella names are full of square brackets, which are Spectre's markup delimiters.
            Assert.Multiple(() =>
            {
                Assert.That(Ui.Escape("[SAB] High Level System Overview"), Does.Not.StartWith("[SAB]"));
                Assert.That(Ui.Escape("[SAB]"), Is.EqualTo("[[SAB]]"));
                Assert.That(Ui.Escape(null), Is.Empty);
            });
        }

        [Test]
        public void Verify_that_sizes_and_durations_read_the_way_a_person_expects()
        {
            Assert.Multiple(() =>
            {
                Assert.That(Ui.Size(512), Is.EqualTo("512 B"));
                Assert.That(Ui.Size(2048), Is.EqualTo("2 KB"));
                Assert.That(Ui.Size(1536 * 1024), Is.EqualTo("1.5 MB"));

                Assert.That(Ui.Duration(System.TimeSpan.FromMilliseconds(373)), Is.EqualTo("373 ms"));
                Assert.That(Ui.Duration(System.TimeSpan.FromSeconds(5)), Is.EqualTo("5.0 s"));
            });
        }

        [Test]
        public void Verify_that_the_ui_writes_to_the_console_it_is_given()
        {
            var console = new RecordingConsole();
            var ui = new Ui(console.Console);

            ui.Logo(suppress: true);
            var afterSuppressedLogo = console.Output;

            ui.Logo(suppress: false);
            ui.Section("[result]");
            ui.Problem("The [SAB] model is gone.", "C:/models/[SAB].aird");
            ui.Problem("No detail.");
            ui.Crash(new System.InvalidOperationException("boom"));

            Assert.Multiple(() =>
            {
                Assert.That(afterSuppressedLogo, Is.Empty, "--no-logo writes nothing");
                Assert.That(console.Output, Does.Contain("stariongroup.eu"));
                Assert.That(console.Output, Does.Contain("[result]"));
                Assert.That(console.Output, Does.Contain("The [SAB] model is gone.").And.Contain("C:/models/[SAB].aird"));
                Assert.That(console.Output, Does.Contain("No detail."));
                Assert.That(console.Output, Does.Contain("Something went wrong that should not have.").And.Contain("boom"));
                Assert.That(() => new Ui(null!), Throws.ArgumentNullException);
            });
        }

        [Test]
        public void Verify_that_the_version_checker_needs_a_console()
        {
            var clientFactory = new Mock<System.Net.Http.IHttpClientFactory>().Object;

            Assert.Multiple(() =>
            {
                Assert.That(() => new VersionChecker(clientFactory, NullLoggerFactory.Instance, null!), Throws.ArgumentNullException);
                Assert.That(() => new VersionChecker(clientFactory, NullLoggerFactory.Instance, new RecordingConsole().Console), Throws.Nothing);
            });
        }
    }
}
