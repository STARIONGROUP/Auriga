// ------------------------------------------------------------------------------------------------
// <copyright file="IntegrityAHelpers.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Rules.IntegrityA
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Net;
    using System.Runtime.CompilerServices;
    using System.Text.RegularExpressions;
    using System.Xml;

    using Auriga.Core;
    using Auriga.Extensions;
    using Auriga.Model.Capellacommon;
    using Auriga.Model.Capellacore;
    using Auriga.Model.Cs;
    using Auriga.Model.Epbs;
    using Auriga.Model.Fa;
    using Auriga.Model.Information;
    using Auriga.Model.Information.Datavalue;
    using Auriga.Model.Interaction;
    using Auriga.Model.Modellingcore;
    using Auriga.Model.Pa;
    using Auriga.Model.Pa.Deployment;
    using Auriga.Validation.Rules.Common;

    /// <summary>
    /// What the checks of the first part of the category <c>integrity</c> share: references to elements of
    /// files that are not loaded, the way Capella compares names, the elements that share an identifier, and
    /// the test of a description.
    /// </summary>
    internal static class IntegrityAHelpers
    {
        /// <summary>
        /// The key of the elements without an identifier in the table of identifiers.
        /// </summary>
        private const string NoIdentifier = "\0";

        /// <summary>
        /// A reference to a named character of HTML, such as <c>&amp;nbsp;</c>.
        /// </summary>
        private static readonly Regex NamedCharacter = new Regex("&([A-Za-z][A-Za-z0-9]*);", RegexOptions.CultureInvariant, TimeSpan.FromSeconds(5));

        /// <summary>
        /// The named characters that XML itself knows; they stay as they are in a description.
        /// </summary>
        private static readonly HashSet<string> CharactersOfXml = new HashSet<string>(StringComparer.Ordinal) { "quot", "amp", "apos", "lt", "gt" };

        /// <summary>
        /// The named characters that Capella replaces and that the decoder used here does not know.
        /// </summary>
        private static readonly HashSet<string> MoreNamedCharacters = new HashSet<string>(StringComparer.Ordinal) { "vellip" };

        /// <summary>
        /// The elements of Capella by identifier, for each model that was asked for. An entry goes away with
        /// the index of its model.
        /// </summary>
        private static readonly ConditionalWeakTable<IModelIndex, Dictionary<string, List<ICapellaElement>>> ElementsByIdentifier = new ConditionalWeakTable<IModelIndex, Dictionary<string, List<ICapellaElement>>>();

        /// <summary>
        /// Tells whether a name counts as no name: absent, empty, or the word <c>null</c> in any case.
        /// </summary>
        /// <param name="name">the name</param>
        /// <returns>whether the element has no name</returns>
        public static bool IsNoName(string? name)
        {
            return string.IsNullOrEmpty(name) || string.Equals(name, "null", StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Tells whether the name of an element of this class is compared as it is written. Capella compares
        /// the names of most classes without regard to case, but its switch over the metamodel follows only
        /// the first supertype of a class of another package, and for these classes it never arrives at the
        /// named element.
        /// </summary>
        /// <param name="element">the element</param>
        /// <returns>whether the name is taken as written</returns>
        public static bool HasNameTakenAsWritten(IAurigaElement element)
        {
            return element is IPhysicalComponent
                || element is IConfigurationItem
                || element is IStateMachine
                || element is IOpaqueExpression
                || element is IExchangeItemAllocation
                || element is IExchangeLink
                || element is IComponentInstance
                || element is IAbstractCapabilityExtensionPoint
                || element is IAssociation;
        }

        /// <summary>
        /// Tells whether an element is an exchange or a link, which have rules of their own for their names.
        /// </summary>
        /// <param name="element">the element</param>
        /// <returns>whether the element is a functional exchange, a component exchange or a physical link</returns>
        public static bool IsExchangeOrLink(IAurigaElement element)
        {
            return element is IFunctionalExchange || element is IComponentExchange || element is IPhysicalLink;
        }

        /// <summary>
        /// The class of the type of an element of an exchange item, also when the type is in a file that is
        /// not loaded.
        /// </summary>
        /// <param name="element">the element of the exchange item</param>
        /// <returns>the name of the class, or <c>null</c> when the element has no type</returns>
        public static string? QueryTypeClassName(IExchangeItemElement element)
        {
            if (element.AbstractType != null)
            {
                return element.AbstractType is IType ? element.AbstractType.GetType().Name : null;
            }

            return element.QueryEnd(nameof(IAbstractTypedElement.AbstractType), null).ClassName;
        }

        /// <summary>
        /// The element of Capella that comes before an element in the model and has the same identifier.
        /// </summary>
        /// <param name="element">the element</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the nearest earlier element with that identifier, or <c>null</c> when there is none</returns>
        public static ICapellaElement? QueryPreviousWithSameIdentifier(ICapellaElement element, IModelIndex index)
        {
            var table = ElementsByIdentifier.GetValue(index, GroupByIdentifier);

            if (!table.TryGetValue(element.Id ?? NoIdentifier, out var elements))
            {
                return null;
            }

            for (var position = 1; position < elements.Count; position++)
            {
                if (ReferenceEquals(elements[position], element))
                {
                    return elements[position - 1];
                }
            }

            return null;
        }

        /// <summary>
        /// Tests whether a description is well-formed XML, the way Capella does: inside a root element, with
        /// the named characters of HTML replaced, and without regard to namespaces.
        /// </summary>
        /// <param name="description">the description, which is not empty</param>
        /// <returns>what the parser says is wrong, or <c>null</c> when the description is well-formed</returns>
        public static string? QueryXmlError(string description)
        {
            var text = "<r>" + NamedCharacter.Replace(description, ReplaceNamedCharacter) + "</r>";

            try
            {
                using var textReader = new StringReader(text);
                using var reader = new XmlTextReader(textReader) { Namespaces = false, DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null };

                while (reader.Read())
                {
                    var unknown = QueryUnknownEntity(reader);

                    if (unknown != null)
                    {
                        return $"The entity '{unknown}' is not declared.";
                    }
                }

                return null;
            }
            catch (XmlException exception)
            {
                return exception.Message;
            }
        }

        /// <summary>
        /// Finds a reference to an entity that is not declared at the node a reader is on, in the text or in
        /// the value of an attribute. The reader leaves such a reference as a node of its own.
        /// </summary>
        /// <param name="reader">the reader</param>
        /// <returns>the name of the entity, or <c>null</c> when there is none</returns>
        private static string? QueryUnknownEntity(XmlTextReader reader)
        {
            if (reader.NodeType == XmlNodeType.EntityReference)
            {
                return reader.Name;
            }

            if (reader.NodeType != XmlNodeType.Element || !reader.HasAttributes)
            {
                return null;
            }

            string? unknown = null;

            while (unknown == null && reader.MoveToNextAttribute())
            {
                while (unknown == null && reader.ReadAttributeValue())
                {
                    unknown = reader.NodeType == XmlNodeType.EntityReference ? reader.Name : null;
                }
            }

            reader.MoveToElement();

            return unknown;
        }

        /// <summary>
        /// Groups the elements of Capella of a model by identifier, in the order of the model.
        /// </summary>
        /// <param name="index">the index of the model</param>
        /// <returns>the elements of each identifier</returns>
        private static Dictionary<string, List<ICapellaElement>> GroupByIdentifier(IModelIndex index)
        {
            var table = new Dictionary<string, List<ICapellaElement>>(StringComparer.Ordinal);

            foreach (var element in index.QueryElements<ICapellaElement>())
            {
                var key = element.Id ?? NoIdentifier;

                if (!table.TryGetValue(key, out var elements))
                {
                    elements = new List<ICapellaElement>(1);
                    table[key] = elements;
                }

                elements.Add(element);
            }

            return table;
        }

        /// <summary>
        /// Replaces a named character of HTML by a character, and leaves the ones of XML and unknown names as
        /// they are.
        /// </summary>
        /// <param name="match">the reference to the named character</param>
        /// <returns>the replacement</returns>
        private static string ReplaceNamedCharacter(Match match)
        {
            if (CharactersOfXml.Contains(match.Groups[1].Value))
            {
                return match.Value;
            }

            return WebUtility.HtmlDecode(match.Value) == match.Value && !MoreNamedCharacters.Contains(match.Groups[1].Value) ? match.Value : " ";
        }

        /// <summary>
        /// The end of a reference of an exchange or link: an element, an element of a file that is not loaded
        /// of which the identifier and the class are known, or nothing.
        /// </summary>
        internal readonly struct ExchangeEnd
        {
            /// <summary>
            /// Initializes a new instance of the <see cref="ExchangeEnd"/> struct.
            /// </summary>
            /// <param name="element">the element, or <c>null</c></param>
            /// <param name="identifier">the identifier of an element that is not loaded, as the file writes it</param>
            /// <param name="className">the name of the class the file gives for an element that is not loaded</param>
            public ExchangeEnd(IAurigaElement? element, string? identifier, string? className)
            {
                this.Element = element;
                this.Identifier = identifier;
                this.ClassName = className;
            }

            /// <summary>
            /// Gets the element the reference leads to, or <c>null</c>.
            /// </summary>
            public IAurigaElement? Element { get; }

            /// <summary>
            /// Gets the identifier of an element that is not loaded, as the file writes it.
            /// </summary>
            public string? Identifier { get; }

            /// <summary>
            /// Gets the name of the class the file gives for an element that is not loaded.
            /// </summary>
            public string? ClassName { get; }

            /// <summary>
            /// Gets a value indicating whether the reference leads to an element of a file that is not loaded.
            /// </summary>
            public bool IsUnloaded => this.Element == null && this.Identifier != null;

            /// <summary>
            /// Gets a value indicating whether the reference leads nowhere.
            /// </summary>
            public bool IsAbsent => this.Element == null && this.Identifier == null;

            /// <summary>
            /// Tells whether the element is of a type.
            /// </summary>
            /// <typeparam name="T">the type</typeparam>
            /// <param name="classNames">the names of the classes of that type, for an element that is not loaded</param>
            /// <returns>whether the element is of the type</returns>
            public bool Is<T>(string[] classNames)
            {
                return this.Element != null ? this.Element is T : this.ClassName != null && Array.IndexOf(classNames, this.ClassName) >= 0;
            }
        }
    }
}
