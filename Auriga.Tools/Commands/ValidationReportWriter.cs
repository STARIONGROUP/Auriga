// ------------------------------------------------------------------------------------------------
// <copyright file="ValidationReportWriter.cs" company="Starion Group S.A.">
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
    using System.IO;
    using System.Linq;
    using System.Text;
    using System.Text.Json;

    using Auriga.Core;
    using Auriga.Extensions;
    using Auriga.Validation;

    /// <summary>
    /// Writes the results of a validation to a file: JSON for a file name that ends in <c>.json</c>, and
    /// comma-separated values for any other name.
    /// </summary>
    public static class ValidationReportWriter
    {
        /// <summary>
        /// The characters that make a field of a CSV file need quotes.
        /// </summary>
        private static readonly char[] Special = { ',', '"', '\r', '\n' };

        /// <summary>
        /// Writes the results and the rules that could not be run.
        /// </summary>
        /// <param name="file">the file to write; its folder is created when it is not there</param>
        /// <param name="model">the name of the model that was validated</param>
        /// <param name="results">the results to write</param>
        /// <param name="failures">the rules that could not be run</param>
        /// <param name="unresolvedReferences">the number of references that point to an element that was not found; written to the JSON summary</param>
        /// <exception cref="ArgumentNullException">an argument is null</exception>
        public static void Write(FileInfo file, string model, IReadOnlyList<ValidationResult> results, IReadOnlyList<RuleFailure> failures, int unresolvedReferences = 0)
        {
            if (file == null)
            {
                throw new ArgumentNullException(nameof(file));
            }

            if (results == null)
            {
                throw new ArgumentNullException(nameof(results));
            }

            if (failures == null)
            {
                throw new ArgumentNullException(nameof(failures));
            }

            file.Directory?.Create();

            if (string.Equals(file.Extension, ".json", StringComparison.OrdinalIgnoreCase))
            {
                WriteJson(file, model, results, failures, unresolvedReferences);
            }
            else
            {
                WriteCsv(file, results);
            }
        }

        /// <summary>
        /// Writes the report as JSON.
        /// </summary>
        /// <param name="file">the file to write</param>
        /// <param name="model">the name of the model</param>
        /// <param name="results">the results</param>
        /// <param name="failures">the rules that could not be run</param>
        /// <param name="unresolvedReferences">the number of references that point to an element that was not found</param>
        private static void WriteJson(FileInfo file, string model, IReadOnlyList<ValidationResult> results, IReadOnlyList<RuleFailure> failures, int unresolvedReferences)
        {
            using var stream = file.Create();
            // Names are written as they are: the file is read by programs and people, not put in a web page.
            using var writer = new Utf8JsonWriter(stream, new JsonWriterOptions { Indented = true, Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping });

            writer.WriteStartObject();
            writer.WriteString("model", model);

            writer.WriteStartObject("summary");
            writer.WriteNumber("errors", results.Count(result => result.Severity == Severity.Error));
            writer.WriteNumber("warnings", results.Count(result => result.Severity == Severity.Warning));
            writer.WriteNumber("infos", results.Count(result => result.Severity == Severity.Info));
            writer.WriteNumber("rulesNotRun", failures.Count);
            writer.WriteNumber("unresolvedReferences", unresolvedReferences);
            writer.WriteEndObject();

            writer.WriteStartArray("results");

            foreach (var result in results)
            {
                writer.WriteStartObject();
                writer.WriteString("rule", result.Rule.Id);
                writer.WriteString("name", result.Rule.Name);
                writer.WriteString("category", result.Rule.Category);
                writer.WriteString("severity", result.Severity.ToString());
                writer.WriteString("message", result.Message);
                writer.WritePropertyName("element");
                WriteElement(writer, result.Element);
                writer.WriteStartArray("relatedElements");

                foreach (var related in result.RelatedElements)
                {
                    WriteElement(writer, related);
                }

                writer.WriteEndArray();
                writer.WriteEndObject();
            }

            writer.WriteEndArray();
            writer.WriteStartArray("rulesNotRun");

            foreach (var failure in failures)
            {
                writer.WriteStartObject();
                writer.WriteString("rule", failure.Rule.Id);
                writer.WriteString("name", failure.Rule.Name);
                writer.WriteString("reason", failure.Exception.Message);
                writer.WritePropertyName("element");
                WriteElement(writer, failure.Element);
                writer.WriteEndObject();
            }

            writer.WriteEndArray();
            writer.WriteEndObject();
        }

        /// <summary>
        /// Writes an element: its identifier, its type, its path of names and the document it is in.
        /// </summary>
        /// <param name="writer">the writer</param>
        /// <param name="element">the element</param>
        private static void WriteElement(Utf8JsonWriter writer, IAurigaElement element)
        {
            writer.WriteStartObject();
            writer.WriteString("id", element.Id);
            writer.WriteString("type", element.GetType().Name);
            writer.WriteString("path", ElementPath.Of(element));
            writer.WriteString("document", element.QueryDocument());
            writer.WriteEndObject();
        }

        /// <summary>
        /// Writes the results as comma-separated values, with a header line.
        /// </summary>
        /// <param name="file">the file to write</param>
        /// <param name="results">the results</param>
        private static void WriteCsv(FileInfo file, IReadOnlyList<ValidationResult> results)
        {
            var text = new StringBuilder();
            text.Append("severity,rule,category,element,type,path,document,message\r\n");

            foreach (var result in results)
            {
                var fields = new[]
                {
                    result.Severity.ToString(),
                    result.Rule.Id,
                    result.Rule.Category,
                    result.Element.Id,
                    result.Element.GetType().Name,
                    ElementPath.Of(result.Element),
                    result.Document,
                    result.Message,
                };

                text.Append(string.Join(",", fields.Select(Quote))).Append("\r\n");
            }

            File.WriteAllText(file.FullName, text.ToString(), new UTF8Encoding(true));
        }

        /// <summary>
        /// Quotes a field when it holds a comma, a quote or a line break.
        /// </summary>
        /// <param name="field">the field</param>
        /// <returns>the field as it is written</returns>
        private static string Quote(string? field)
        {
            if (string.IsNullOrEmpty(field))
            {
                return string.Empty;
            }

            return field.IndexOfAny(Special) < 0 ? field : "\"" + field.Replace("\"", "\"\"", StringComparison.Ordinal) + "\"";
        }
    }
}
