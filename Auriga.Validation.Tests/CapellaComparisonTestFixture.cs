// ------------------------------------------------------------------------------------------------
// <copyright file="CapellaComparisonTestFixture.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Tests
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Text;

    using Auriga.Extensions;
    using Auriga.Xmi;

    using NUnit.Framework;

    /// <summary>
    /// Compares the results of the validator with those of Capella for the same model, for every rule that
    /// has a check. The results of Capella are in the folder Reference; a difference that is understood and
    /// accepted is in a file <c>Reference/Differences/&lt;model&gt;.&lt;category&gt;.tsv</c>, with the reason.
    /// </summary>
    [TestFixture]
    public class CapellaComparisonTestFixture
    {
        /// <summary>
        /// The characters that end a line.
        /// </summary>
        private static readonly char[] LineBreaks = { '\r', '\n' };

        /// <summary>
        /// The fewest rules that are compared for a model: the rules with a check that are on by default, less
        /// the few that Capella had switched off for that model.
        /// </summary>
        private const int MinimumCompared = 286;

        [TestCase("fragmented-sysmodel", "sysmodel.capella")]
        [TestCase("in-flight-entertainment-system", "In-Flight Entertainment System.capella")]
        [TestCase("hubble-space-telescope", "HUBBLE Space Telescope.capella")]
        public void Verify_that_the_results_are_those_of_Capella(string model, string file)
        {
            var directory = TestContext.CurrentContext.TestDirectory;
            var reference = ReadReference(Path.Combine(directory, "Reference", model + ".tsv"), out var switchedOff);
            var accepted = ReadAccepted(Path.Combine(directory, "Reference", "Differences"), model);
            var project = CapellaProject.Load(Path.Combine(directory, "TestData", model, file));
            var report = RuleRunner.Validator.Validate(project.Project!);

            var ours = report.Results
                .Select(result => (Rule: result.Rule.Id, Path: AsInReference(ElementPath.Of(result.Element))))
                .ToList();

            var text = new StringBuilder();
            var compared = 0;

            foreach (var rule in RuleRunner.Validator.SupportedRules.OrderBy(id => id, StringComparer.Ordinal))
            {
                RuleRunner.Validator.Catalogue.TryGetRule(rule, out var definition);

                if (switchedOff.Contains(rule) || !definition.IsEnabledByDefault)
                {
                    continue;
                }

                compared++;

                var expected = reference.Where(line => line.Rule == rule).Select(line => line.Path).ToList();
                var actual = ours.Where(line => line.Rule == rule).Select(line => line.Path).ToList();
                var missing = Subtract(expected, actual).Where(path => !accepted.Contains((rule, "-", path))).ToList();
                var extra = Subtract(actual, expected).Where(path => !accepted.Contains((rule, "+", path))).ToList();

                if (missing.Count + extra.Count > 0)
                {
                    text.AppendLine($"{rule}: Capella {expected.Count}, Auriga {actual.Count}");

                    foreach (var path in missing.Take(5))
                    {
                        text.AppendLine($"  - only Capella: {path}");
                    }

                    foreach (var path in extra.Take(5))
                    {
                        text.AppendLine($"  + only Auriga:  {path}");
                    }
                }
            }

            TestContext.Out.WriteLine($"{model}: {compared} rules compared, {report.Failures.Count} rules could not be run");

            Assert.Multiple(() =>
            {
                Assert.That(report.Failures.Select(failure => $"{failure.Rule.Id}: {failure.Exception.Message}"), Is.Empty, "rules that could not be run");
                Assert.That(text.ToString(), Is.Empty, "differences with Capella");
                Assert.That(compared, Is.GreaterThanOrEqualTo(MinimumCompared), "a rule that is switched off or has no check is not compared; fewer rules were compared than before");
            });
        }

        /// <summary>
        /// Writes a path as the file with the results of Capella holds it: that file has one result on a
        /// line, so it holds a path up to the first line break in a name, without the spaces at its end.
        /// </summary>
        private static string AsInReference(string path)
        {
            var end = path.IndexOfAny(LineBreaks);

            return (end < 0 ? path : path.Substring(0, end)).TrimEnd();
        }

        /// <summary>
        /// Reads the results of Capella: the rule and the path of the first element of each result.
        /// </summary>
        private static List<(string Rule, string Path)> ReadReference(string path, out HashSet<string> switchedOff)
        {
            var results = new List<(string, string)>();
            switchedOff = new HashSet<string>(StringComparer.Ordinal);

            foreach (var line in File.ReadAllLines(path))
            {
                if (line.StartsWith('!'))
                {
                    switchedOff.Add(line.Substring(1).Trim());
                }
                else if (line.Length > 0 && !line.StartsWith('#'))
                {
                    var fields = line.Split('\t');

                    results.Add((fields[0], fields.Length > 2 ? fields[2] : string.Empty));
                }
            }

            return results;
        }

        /// <summary>
        /// Reads the accepted differences: the rule, <c>-</c> for a result only Capella has or <c>+</c> for
        /// one only Auriga has, the path, and the reason.
        /// </summary>
        private static HashSet<(string Rule, string Sign, string Path)> ReadAccepted(string directory, string model)
        {
            var accepted = new HashSet<(string, string, string)>();

            if (!Directory.Exists(directory))
            {
                return accepted;
            }

            foreach (var line in Directory.GetFiles(directory, model + ".*.tsv").SelectMany(File.ReadAllLines).Where(line => line.Length > 0 && !line.StartsWith('#')))
            {
                var fields = line.Split('\t');

                Assert.That(fields, Has.Length.EqualTo(4), $"an accepted difference needs a rule, a sign, a path and a reason: {line}");
                Assert.That(fields[3].Trim(), Is.Not.Empty, $"an accepted difference needs a reason: {line}");

                // a line break in a name is written as \r and \n, as a line of the file cannot hold one
                accepted.Add((fields[0], fields[1], fields[2].Replace("\\r", "\r", StringComparison.Ordinal).Replace("\\n", "\n", StringComparison.Ordinal)));
            }

            return accepted;
        }

        /// <summary>
        /// The items of a list that another list does not have, counting an item as often as it occurs.
        /// </summary>
        private static List<string> Subtract(List<string> items, List<string> others)
        {
            var remaining = others.GroupBy(item => item, StringComparer.Ordinal).ToDictionary(group => group.Key, group => group.Count(), StringComparer.Ordinal);
            var result = new List<string>();

            foreach (var item in items)
            {
                if (remaining.TryGetValue(item, out var count) && count > 0)
                {
                    remaining[item] = count - 1;
                }
                else
                {
                    result.Add(item);
                }
            }

            return result;
        }
    }
}
