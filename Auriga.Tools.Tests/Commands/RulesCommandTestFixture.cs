// ------------------------------------------------------------------------------------------------
// <copyright file="RulesCommandTestFixture.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Tools.Tests.Commands
{
    using System.CommandLine;

    using Auriga.Tools.Commands;
    using Auriga.Validation;

    using NUnit.Framework;

    /// <summary>
    /// Tests the rules command: that it lists the catalogue, that a category narrows it, and that a rule
    /// without a check is marked.
    /// </summary>
    [TestFixture]
    public class RulesCommandTestFixture
    {
        private static readonly string[] ListAll = { "rules", "--no-logo" };

        private static readonly string[] NoSuchCategory = { "rules", "--no-logo", "--category", "no/such/category" };

        private RootCommand root = null!;

        private ValidationScope scope = null!;

        private RulesCommand.Handler handler = null!;

        private RecordingConsole console = null!;

        [SetUp]
        public void SetUp()
        {
            this.root = new RootCommand();
            this.root.Add(new RulesCommand());

            this.scope = ValidationBuilder.Create();
            this.console = new RecordingConsole();
            this.handler = new RulesCommand.Handler(this.scope.BuildModelValidator(), this.console.Console);
        }

        [TearDown]
        public void TearDown()
        {
            this.scope.Dispose();
        }

        [Test]
        public void Verify_that_the_handler_guards_its_arguments()
        {
            Assert.Multiple(() =>
            {
                Assert.That(() => new RulesCommand.Handler(null!, this.console.Console), Throws.ArgumentNullException);
                Assert.That(() => new RulesCommand.Handler(this.scope.BuildModelValidator(), null!), Throws.ArgumentNullException);
            });
        }

        [Test]
        public void Verify_that_the_rules_are_listed()
        {
            var result = this.handler.Invoke(this.root.Parse(ListAll));

            Assert.Multiple(() =>
            {
                Assert.That(result, Is.EqualTo(0));
                Assert.That(this.console.Output, Does.Contain("DCOV_01").And.Contain("DWF_I_23").And.Contain("not supported").And.Contain("338 rule(s)"));
            });
        }

        [TestCase("design/coverage")]
        [TestCase("/DESIGN/coverage/")]
        public void Verify_that_a_category_narrows_the_list(string category)
        {
            var result = this.handler.Invoke(this.root.Parse(new[] { "rules", "--no-logo", "-c", category }));

            Assert.Multiple(() =>
            {
                Assert.That(result, Is.EqualTo(0));
                Assert.That(this.console.Output, Does.Contain("DCOV_11").And.Contain("11 rule(s), 11 supported"));
                Assert.That(this.console.Output, Does.Not.Contain("DWF_I_23"));
            });
        }

        [Test]
        public void Verify_that_a_category_without_rules_is_reported()
        {
            var result = this.handler.Invoke(this.root.Parse(NoSuchCategory));

            Assert.Multiple(() =>
            {
                Assert.That(result, Is.EqualTo(-1));
                Assert.That(this.console.Output, Does.Contain("No rule is in that category"));
            });
        }
    }
}
