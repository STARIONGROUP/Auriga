// ------------------------------------------------------------------------------------------------
// <copyright file="RuleCatalogue.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Xml.Linq;

    /// <summary>
    /// The catalogue of the rules of Capella, read from the files that are embedded in this assembly, with the
    /// rules an application adds.
    /// </summary>
    /// <remarks>
    /// A rule carries the identifier, the severity and the default it has in Capella, so that results can be
    /// compared and an agreement in a project about a rule stays valid. The names and descriptions are
    /// written for Auriga.
    /// </remarks>
    public sealed class RuleCatalogue : IRuleCatalogue
    {
        /// <summary>
        /// The prefix of the embedded catalogue files.
        /// </summary>
        private const string ResourcePrefix = "Auriga.Validation.Catalogue.";

        /// <summary>
        /// The rules by identifier.
        /// </summary>
        private readonly Dictionary<string, RuleDefinition> byId = new Dictionary<string, RuleDefinition>(StringComparer.Ordinal);

        /// <summary>
        /// Initializes a new instance of the <see cref="RuleCatalogue"/> class with the rules of Capella.
        /// </summary>
        public RuleCatalogue()
            : this(Enumerable.Empty<RuleDefinition>())
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RuleCatalogue"/> class with the rules of Capella and
        /// the rules of an application.
        /// </summary>
        /// <param name="additionalRules">the rules of the application</param>
        /// <exception cref="ArgumentNullException">the rules are null</exception>
        /// <exception cref="ArgumentException">two rules have the same identifier</exception>
        public RuleCatalogue(IEnumerable<RuleDefinition> additionalRules)
        {
            if (additionalRules == null)
            {
                throw new ArgumentNullException(nameof(additionalRules));
            }

            var rules = new List<RuleDefinition>();
            var assembly = typeof(RuleCatalogue).Assembly;

            foreach (var name in assembly.GetManifestResourceNames().Where(name => name.StartsWith(ResourcePrefix, StringComparison.Ordinal) && name.EndsWith(".xml", StringComparison.Ordinal)).OrderBy(name => name, StringComparer.Ordinal))
            {
                using var stream = assembly.GetManifestResourceStream(name);

                rules.AddRange(Read(stream!));
            }

            rules.AddRange(additionalRules);

            foreach (var rule in rules)
            {
                if (this.byId.ContainsKey(rule.Id))
                {
                    throw new ArgumentException($"The catalogue has two rules with the identifier '{rule.Id}'.", nameof(additionalRules));
                }

                this.byId.Add(rule.Id, rule);
            }

            this.Rules = rules;
        }

        /// <summary>
        /// Gets the rules, in the order of the catalogue.
        /// </summary>
        public IReadOnlyList<RuleDefinition> Rules { get; }

        /// <summary>
        /// Reads rules from a catalogue file.
        /// </summary>
        /// <param name="stream">the XML document: a <c>rules</c> element with a <c>category</c>, and a <c>rule</c> for each rule</param>
        /// <returns>the rules, in the order of the file</returns>
        /// <exception cref="ArgumentNullException">the stream is null</exception>
        /// <exception cref="InvalidDataException">the document is not a catalogue file</exception>
        public static IReadOnlyList<RuleDefinition> Read(Stream stream)
        {
            if (stream == null)
            {
                throw new ArgumentNullException(nameof(stream));
            }

            XDocument document;

            try
            {
                document = XDocument.Load(stream);
            }
            catch (System.Xml.XmlException exception)
            {
                throw new InvalidDataException("The catalogue file is not an XML document.", exception);
            }

            var root = document.Root;

            if (root == null || root.Name.LocalName != "rules")
            {
                throw new InvalidDataException("The catalogue file must have a 'rules' element as its root.");
            }

            var category = (string?)root.Attribute("category");
            var rules = new List<RuleDefinition>();

            foreach (var element in root.Elements("rule"))
            {
                var id = (string?)element.Attribute("id");

                if (string.IsNullOrEmpty(id))
                {
                    throw new InvalidDataException("A rule in the catalogue file has no 'id'.");
                }

                if (!Enum.TryParse<Severity>((string?)element.Attribute("severity"), false, out var severity) || !Enum.IsDefined(typeof(Severity), severity))
                {
                    throw new InvalidDataException($"The rule '{id}' in the catalogue file has no valid 'severity'.");
                }

                var ruleCategory = (string?)element.Attribute("category") ?? category;
                var name = element.Element("name")?.Value.Trim();

                if (string.IsNullOrEmpty(ruleCategory) || string.IsNullOrEmpty(name))
                {
                    throw new InvalidDataException($"The rule '{id}' in the catalogue file has no category or no name.");
                }

                rules.Add(new RuleDefinition(
                    id!,
                    name!,
                    element.Element("description")?.Value.Trim() ?? string.Empty,
                    ruleCategory!,
                    severity,
                    (bool?)element.Attribute("enabled") ?? true,
                    element.Element("notSupported")?.Value.Trim()));
            }

            return rules;
        }

        /// <summary>
        /// Gets the rule with an identifier.
        /// </summary>
        /// <param name="id">the identifier of the rule</param>
        /// <param name="rule">the rule, when there is one</param>
        /// <returns>whether the catalogue has the rule</returns>
        public bool TryGetRule(string id, out RuleDefinition rule)
        {
            if (id == null)
            {
                rule = null!;

                return false;
            }

            return this.byId.TryGetValue(id, out rule!);
        }
    }
}
