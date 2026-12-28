// ------------------------------------------------------------------------------------------------
// <copyright file="XmiElementReader.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Xmi.Core.Readers
{
    using Auriga.Core;
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.IO;
    using System.Linq;
    using System.Security;
    using System.Text;
    using System.Threading;
    using System.Threading.Tasks;
    using System.Xml;

    using Auriga.Model.Emde;
    using Auriga.Xmi.Core.Cache;

    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Logging.Abstractions;

    /// <summary>
    /// The abstract base class from which every generated per-type XMI reader derives. It holds the
    /// shared <see cref="IXmiElementCache"/> and <see cref="IXmiReaderFacade"/> and provides the helpers
    /// that collect unresolved <c>#id</c> references into the element's deferred-reference dictionaries
    /// (resolved on the reader's second pass). This is the analogue of uml4net's
    /// <c>XmiElementReader&lt;T&gt;</c>, without the type parameter: nothing here depends on the element
    /// type, which each reader declares on the <see cref="IXmiElementReader{T}"/> it implements.
    /// </summary>
    public abstract class XmiElementReader
    {
        /// <summary>
        /// The XML Schema instance namespace, in which the <c>xsi:type</c> attribute is declared.
        /// </summary>
        protected const string XsiNamespace = "http://www.w3.org/2001/XMLSchema-instance";

        /// <summary>
        /// The OMG XMI namespace, in which the <c>xmi:id</c> identifier attribute is declared (as Sirius
        /// and GMF serialize it, where Capella instead uses a bare <c>id</c>).
        /// </summary>
        protected const string XmiNamespace = "http://www.omg.org/XMI";

        /// <summary>
        /// The characters used to split a whitespace-delimited attribute value — a reference list such as
        /// <c>linkEnds</c>, or a multi-valued primitive attribute.
        /// </summary>
        protected static readonly char[] WhitespaceSeparator = { ' ', '\t', '\r', '\n' };

        /// <summary>
        /// The characters that can follow the name of an element in its start tag.
        /// </summary>
        private static readonly char[] EndOfElementName = { ' ', '\t', '\r', '\n', '/', '>' };

        /// <summary>
        /// The types of references that were read before, by namespace and qualified name: a model has many
        /// references and few types.
        /// </summary>
        private readonly Dictionary<(string NamespaceUri, string Type), ReferenceType> referenceTypes = new Dictionary<(string NamespaceUri, string Type), ReferenceType>();

        /// <summary>
        /// Initializes a new instance of the <see cref="XmiElementReader"/> class.
        /// </summary>
        /// <param name="cache">the cache in which every read element is registered by <c>xmi:id</c></param>
        /// <param name="facade">the facade used to read contained elements</param>
        /// <param name="settings">the reader settings, or <c>null</c> for the lenient defaults</param>
        /// <param name="loggerFactory">the logger factory, or <c>null</c> to disable logging</param>
        protected XmiElementReader(IXmiElementCache cache, IXmiReaderFacade facade, IXmiReaderSettings? settings = null, ILoggerFactory? loggerFactory = null)
        {
            this.Cache = cache ?? throw new ArgumentNullException(nameof(cache));
            this.Facade = facade ?? throw new ArgumentNullException(nameof(facade));
            this.XmiReaderSettings = settings ?? new XmiReaderSettings();
            this.Logger = (loggerFactory ?? NullLoggerFactory.Instance).CreateLogger(this.GetType());
        }

        /// <summary>
        /// Gets the cache in which every read element is registered by <c>xmi:id</c>.
        /// </summary>
        protected IXmiElementCache Cache { get; }

        /// <summary>
        /// Gets the facade used to read contained elements.
        /// </summary>
        protected IXmiReaderFacade Facade { get; }

        /// <summary>
        /// Gets the settings that tune how the reader behaves (e.g. strict vs. lenient reading).
        /// </summary>
        protected IXmiReaderSettings XmiReaderSettings { get; }

        /// <summary>
        /// Gets the logger used to report unexpected content (categorized by the concrete reader type).
        /// </summary>
        protected ILogger Logger { get; }

        /// <summary>
        /// Checks the arguments an element reader is called with.
        /// </summary>
        /// <param name="xmlReader">the reader positioned on the element</param>
        /// <param name="documentName">the document being read</param>
        /// <param name="namespaceUri">the namespace URI in scope for the document being read</param>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="xmlReader"/> is <c>null</c></exception>
        /// <exception cref="ArgumentException">thrown when one of the names is <c>null</c> or empty</exception>
        protected static void CheckReadArguments(XmlReader? xmlReader, string? documentName, string? namespaceUri)
        {
            if (xmlReader == null)
            {
                throw new ArgumentNullException(nameof(xmlReader));
            }

            if (string.IsNullOrEmpty(documentName))
            {
                throw new ArgumentException("The document name is required.", nameof(documentName));
            }

            if (string.IsNullOrEmpty(namespaceUri))
            {
                throw new ArgumentException("The namespace URI is required.", nameof(namespaceUri));
            }
        }

        /// <summary>
        /// Records a single-valued cross-reference, parsed from an attribute value of the form <c>#id</c>, or
        /// <c>type path#id</c> for a target in another document, in the element's
        /// <see cref="IAurigaElement.SingleValueReferencePropertyIdentifiers"/>.
        /// </summary>
        /// <param name="element">the element that owns the reference</param>
        /// <param name="propertyName">the (PascalCase) name of the reference property</param>
        /// <param name="attributeValue">the raw attribute value (a single reference)</param>
        /// <param name="xmlReader">the reader positioned on the element</param>
        protected void CollectSingleValueReference(IAurigaElement element, string propertyName, string? attributeValue, XmlReader xmlReader)
        {
            if (string.IsNullOrWhiteSpace(attributeValue))
            {
                return;
            }

            var reference = attributeValue.Trim();
            var space = reference.IndexOfAny(WhitespaceSeparator);
            string? type = null;

            if (space > 0 && IsTypeName(reference.Substring(0, space)))
            {
                type = reference.Substring(0, space);
                reference = reference.Substring(space + 1).TrimStart();
            }

            var identifier = NormalizeIdentifier(reference);
            element.SingleValueReferencePropertyIdentifiers[propertyName] = identifier;
            this.CollectReferenceType(element, identifier, type, xmlReader);
        }

        /// <summary>
        /// Records a multi-valued cross-reference, parsed from a whitespace-delimited attribute value of
        /// <c>#id</c> references, or <c>type path#id</c> for a target in another document, in the element's
        /// <see cref="IAurigaElement.MultiValueReferencePropertyIdentifiers"/>.
        /// </summary>
        /// <param name="element">the element that owns the reference</param>
        /// <param name="propertyName">the (PascalCase) name of the reference property</param>
        /// <param name="attributeValue">the raw attribute value (whitespace-delimited references)</param>
        /// <param name="xmlReader">the reader positioned on the element</param>
        protected void CollectMultiValueReferences(IAurigaElement element, string propertyName, string? attributeValue, XmlReader xmlReader)
        {
            if (string.IsNullOrWhiteSpace(attributeValue))
            {
                return;
            }

            var tokens = attributeValue.Split(WhitespaceSeparator, StringSplitOptions.RemoveEmptyEntries);
            var identifiers = QueryIdentifiers(element, propertyName);

            for (var index = 0; index < tokens.Length; index++)
            {
                if (IsTypeOfNextToken(tokens, index))
                {
                    continue;
                }

                var identifier = NormalizeIdentifier(tokens[index]);
                identifiers.Add(identifier);
                this.CollectReferenceType(element, identifier, index > 0 && IsTypeOfNextToken(tokens, index - 1) ? tokens[index - 1] : null, xmlReader);
            }
        }

        /// <summary>
        /// Records the single-valued reference of a child element that has an <c>href</c>, with the type of
        /// that child element.
        /// </summary>
        /// <param name="element">the element that owns the reference</param>
        /// <param name="propertyName">the (PascalCase) name of the reference property</param>
        /// <param name="href">the <c>href</c> of the child element</param>
        /// <param name="xmlReader">the reader positioned on the child element</param>
        protected void CollectSingleValueProxy(IAurigaElement element, string propertyName, string href, XmlReader xmlReader)
        {
            var identifier = NormalizeIdentifier(href);
            element.SingleValueReferencePropertyIdentifiers[propertyName] = identifier;
            this.CollectReferenceType(element, identifier, QueryProxyType(xmlReader), xmlReader);
        }

        /// <summary>
        /// Adds the reference of a child element that has an <c>href</c> to a multi-valued reference, with the
        /// type of that child element. Each target has a child element of its own.
        /// </summary>
        /// <param name="element">the element that owns the reference</param>
        /// <param name="propertyName">the (PascalCase) name of the reference property</param>
        /// <param name="href">the <c>href</c> of the child element</param>
        /// <param name="xmlReader">the reader positioned on the child element</param>
        protected void CollectMultiValueProxy(IAurigaElement element, string propertyName, string href, XmlReader xmlReader)
        {
            var identifier = NormalizeIdentifier(href);
            QueryIdentifiers(element, propertyName).Add(identifier);
            this.CollectReferenceType(element, identifier, QueryProxyType(xmlReader), xmlReader);
        }

        /// <summary>
        /// Adds the reference of a child element that has an <c>href</c> to a containment list, with the type of
        /// that child element and its place among the elements of the list that are in this document.
        /// </summary>
        /// <typeparam name="TElement">the type of the elements in the list</typeparam>
        /// <param name="element">the element that owns the list</param>
        /// <param name="propertyName">the (PascalCase) name of the containment property</param>
        /// <param name="href">the <c>href</c> of the child element</param>
        /// <param name="xmlReader">the reader positioned on the child element</param>
        /// <param name="children">the list, with the elements that were read so far</param>
        protected void CollectContainedProxy<TElement>(IAurigaElement element, string propertyName, string href, XmlReader xmlReader, IList<TElement> children)
            where TElement : class, IAurigaElement
        {
            this.CollectMultiValueProxy(element, propertyName, href, xmlReader);

            if (!element.ReferencePredecessors.TryGetValue(propertyName, out var predecessors))
            {
                predecessors = new List<IAurigaElement?>();
                element.ReferencePredecessors[propertyName] = predecessors;
            }

            predecessors.Add(children.Count > 0 ? children[children.Count - 1] : null);
        }

        /// <summary>
        /// Records that a single-valued reference is explicitly empty, when the child element says so with
        /// <c>xsi:nil="true"</c>.
        /// </summary>
        /// <param name="element">the element that owns the reference</param>
        /// <param name="propertyName">the (PascalCase) name of the reference property</param>
        /// <param name="xmlReader">the reader positioned on the child element</param>
        protected static void CollectExplicitlyEmptyReference(IAurigaElement element, string propertyName, XmlReader xmlReader)
        {
            if (IsNil(xmlReader))
            {
                element.ExplicitlyEmptyReferences.Add(propertyName);
            }
        }

        /// <summary>
        /// Gets the list the identifiers of a multi-valued reference are added to. It is not replaced: a
        /// reference may be split across several sibling elements, in addition to any attribute form.
        /// </summary>
        /// <param name="element">the element that owns the reference</param>
        /// <param name="propertyName">the (PascalCase) name of the reference property</param>
        /// <returns>the identifiers that were collected so far</returns>
        private static List<string> QueryIdentifiers(IAurigaElement element, string propertyName)
        {
            if (!element.MultiValueReferencePropertyIdentifiers.TryGetValue(propertyName, out var identifiers))
            {
                identifiers = new List<string>();
                element.MultiValueReferencePropertyIdentifiers[propertyName] = identifiers;
            }

            return identifiers;
        }

        private static string? QueryProxyType(XmlReader xmlReader)
        {
            return xmlReader.GetAttribute("type", XmiNamespace) ?? xmlReader.GetAttribute("type", XsiNamespace);
        }

        /// <summary>
        /// Whether a part of a reference attribute is the type of the reference that follows it.
        /// </summary>
        /// <param name="token">the part of the attribute value</param>
        /// <returns>true when it has the form <c>prefix:Name</c>; a part of a path has a slash</returns>
        private static bool IsTypeName(string token)
        {
            return token.IndexOf(':') > 0 && token.IndexOf('#') < 0 && token.IndexOf('/') < 0;
        }

        /// <summary>
        /// Whether a part of a list of references is the type of the reference that follows it.
        /// </summary>
        /// <param name="tokens">the parts of the attribute value</param>
        /// <param name="index">the index of the part</param>
        /// <returns>true when it is a type, and a reference follows it</returns>
        private static bool IsTypeOfNextToken(string[] tokens, int index)
        {
            return index + 1 < tokens.Length && IsTypeName(tokens[index]) && tokens[index + 1].IndexOf('#') >= 0;
        }

        /// <summary>
        /// Records the type of the target of a reference, with the namespace its prefix stands for in the
        /// document that is being read.
        /// </summary>
        /// <param name="element">the element that owns the reference</param>
        /// <param name="identifier">the identifier of the reference</param>
        /// <param name="type">the type as <c>prefix:Name</c>, or <c>null</c> when the document does not give it</param>
        /// <param name="xmlReader">the reader, which knows the namespaces in scope</param>
        private void CollectReferenceType(IAurigaElement element, string identifier, string? type, XmlReader xmlReader)
        {
            if (type == null)
            {
                return;
            }

            var separator = type.IndexOf(':');
            var namespaceUri = separator > 0 ? xmlReader.LookupNamespace(type.Substring(0, separator)) : null;

            if (namespaceUri == null || namespaceUri.Length == 0)
            {
                this.Logger.LogDebug("The type {Type} of the reference {Identifier} has no known namespace and is ignored", type, identifier);
                return;
            }

            if (!this.referenceTypes.TryGetValue((namespaceUri, type), out var referenceType))
            {
                referenceType = new ReferenceType(type.Substring(0, separator), namespaceUri, type.Substring(separator + 1));
                this.referenceTypes[(namespaceUri, type)] = referenceType;
            }

            element.ReferenceTypes[identifier] = referenceType;
        }

        /// <summary>
        /// Registers an element that was read in the <see cref="Cache"/>, so that its references and the
        /// references to its ID can be resolved, and checks that no other element of the document has that ID.
        /// </summary>
        /// <remarks>
        /// The rule only applies to the elements of a Capella model. Diagram files that Capella writes
        /// have styles and anchors with the same ID, so those are normal.
        /// </remarks>
        /// <param name="element">the element, with its ID and its document</param>
        /// <param name="xmlLineInfo">the line info of the element being read, when available</param>
        /// <exception cref="InvalidModelException">
        /// thrown when the ID is a duplicate, unless <see cref="IXmiReaderSettings.ReadInvalidModels"/> is set
        /// </exception>
        protected void RegisterElement(IAurigaElement element, IXmlLineInfo? xmlLineInfo)
        {
            if (this.Cache.TryAdd(element) || string.IsNullOrEmpty(element.Id) || element is not IElement)
            {
                return;
            }

            this.Cache.TryGetValue(XmiElementCache.Key(element.SourceDocument, element.Id), out var first);

            this.HandleBrokenRule(
                element,
                xmlLineInfo,
                $"the ID is already used by another element, a {first?.GetType().Name}.",
                " References to the ID lead to that element.");
        }

        /// <summary>
        /// Handles a value that is not valid for the type of its property.
        /// </summary>
        /// <param name="element">the element that has the value</param>
        /// <param name="featureName">the XML name of the property</param>
        /// <param name="value">the value</param>
        /// <param name="expectedType">the type of the property, as it is named in the message</param>
        /// <param name="xmlLineInfo">the line info of the element that holds the value, when available</param>
        /// <exception cref="InvalidModelException">
        /// thrown unless <see cref="IXmiReaderSettings.ReadInvalidModels"/> is set
        /// </exception>
        protected void HandleInvalidValue(IAurigaElement element, string featureName, string? value, string expectedType, IXmlLineInfo? xmlLineInfo)
        {
            this.HandleBrokenRule(element, xmlLineInfo, $"the value '{value}' of '{featureName}' is not a valid {expectedType}.");
        }

        /// <summary>
        /// Handles a value that is not one of the literals of an enumeration. The metamodel declares all of
        /// them, so the file is wrong, or it was written with another version of the metamodel.
        /// </summary>
        /// <param name="element">the element that has the value</param>
        /// <param name="enumName">the Ecore name of the enumeration</param>
        /// <param name="featureName">the XML name of the property</param>
        /// <param name="value">the unknown literal</param>
        /// <param name="xmlLineInfo">the line info of the element that holds the value, when available</param>
        /// <exception cref="InvalidModelException">
        /// thrown unless <see cref="IXmiReaderSettings.ReadInvalidModels"/> is set
        /// </exception>
        protected void HandleUnknownEnumLiteral(IAurigaElement element, string enumName, string featureName, string? value, IXmlLineInfo? xmlLineInfo)
        {
            this.HandleBrokenRule(element, xmlLineInfo, $"the value '{value}' of '{featureName}' is not a valid {enumName}. A newer version of Capella can have values that this version of Auriga does not know.");
        }

        /// <summary>
        /// Stops the read at an element that breaks a rule, or logs a warning when invalid models are read.
        /// </summary>
        /// <param name="element">the element that breaks the rule</param>
        /// <param name="xmlLineInfo">the line info of the element being read, when available</param>
        /// <param name="problem">what is wrong with the element</param>
        /// <param name="consequence">what the warning adds about how the element is read</param>
        /// <exception cref="InvalidModelException">
        /// thrown unless <see cref="IXmiReaderSettings.ReadInvalidModels"/> is set
        /// </exception>
        private void HandleBrokenRule(IAurigaElement element, IXmlLineInfo? xmlLineInfo, string problem, string consequence = "")
        {
            var hasLineInfo = xmlLineInfo != null && xmlLineInfo.HasLineInfo();
            var place = hasLineInfo ? $" at line {xmlLineInfo!.LineNumber}, position {xmlLineInfo.LinePosition}" : string.Empty;
            var message = $"The {element.GetType().Name} '{element.Id}' in the document '{element.SourceDocument}' is not valid{place}: {problem}";

            if (!this.XmiReaderSettings.ReadInvalidModels)
            {
                throw new InvalidModelException(
                    message,
                    element.SourceDocument,
                    element.Id,
                    lineNumber: hasLineInfo ? xmlLineInfo!.LineNumber : (int?)null,
                    linePosition: hasLineInfo ? xmlLineInfo!.LinePosition : (int?)null);
            }

            this.Logger.LogWarning("{Problem}{Consequence}", message, consequence);
        }

        /// <summary>
        /// Determines whether the element at the cursor is explicitly empty: <c>xsi:nil="true"</c>.
        /// </summary>
        /// <param name="xmlReader">the reader positioned on the element</param>
        /// <returns>true when the element says that it is empty</returns>
        protected static bool IsNil(XmlReader xmlReader)
        {
            return xmlReader.GetAttribute("nil", XsiNamespace) is "true" or "1";
        }

        /// <summary>
        /// Reads the text content of the element at the cursor and returns it, leaving the cursor on that
        /// element's end tag — the same position <see cref="SkipElement"/> leaves it in, so the caller's
        /// child-element loop advances to the next sibling exactly once.
        /// </summary>
        /// <remarks>
        /// This is why the read goes through <see cref="XmlReader.ReadSubtree"/> rather than calling
        /// <see cref="XmlReader.ReadElementContentAsString()"/> on the outer reader: the latter advances
        /// past the end tag to the following node, which the enclosing loop would then skip — silently
        /// dropping the next sibling. That matters here because these features are multi-valued and their
        /// child elements are consecutive siblings.
        /// </remarks>
        /// <param name="xmlReader">the reader positioned on the element</param>
        /// <returns>the element's text content; empty for an empty element</returns>
        protected static string ReadElementText(XmlReader xmlReader)
        {
            using var subReader = xmlReader.ReadSubtree();
            subReader.MoveToContent();

            return subReader.ReadElementContentAsString();
        }

        /// <summary>
        /// Reads the text content of the element at the cursor as <see cref="ReadElementText"/> does,
        /// asynchronously, leaving the cursor on that element's end tag.
        /// </summary>
        /// <remarks>
        /// It does not use <see cref="XmlReader.ReadSubtree"/>: closing such a reader, also after the read was
        /// cancelled, reads the rest of the element synchronously.
        /// </remarks>
        /// <param name="xmlReader">the reader positioned on the element</param>
        /// <param name="cancellationToken">the token that cancels the read</param>
        /// <returns>a task that completes with the element's text content; empty for an empty element</returns>
        /// <exception cref="XmlException">the element contains another element</exception>
        protected static async Task<string> ReadElementTextAsync(XmlReader xmlReader, CancellationToken cancellationToken)
        {
            if (xmlReader.IsEmptyElement)
            {
                return string.Empty;
            }

            var name = xmlReader.Name;
            var text = new StringBuilder();

            while (await ReadNodeAsync(xmlReader, cancellationToken).ConfigureAwait(false) && xmlReader.NodeType != XmlNodeType.EndElement)
            {
                if (xmlReader.NodeType == XmlNodeType.Element)
                {
                    var lineInfo = xmlReader as IXmlLineInfo;
                    throw new XmlException($"The element '{name}' must only contain text, but it contains the element '{xmlReader.Name}'.", null, lineInfo?.LineNumber ?? 0, lineInfo?.LinePosition ?? 0);
                }

                text.Append(await xmlReader.GetValueAsync().ConfigureAwait(false));
            }

            return text.ToString();
        }

        /// <summary>
        /// Captures the element at the cursor and its subtree verbatim onto <paramref name="element"/>'s
        /// <see cref="IAurigaElement.UninterpretedContent"/>. Unlike <see cref="SkipElement"/>, this leaves the
        /// cursor on the node after the element, so the caller has to tell
        /// <see cref="MoveToNextChildElement"/> that the reader already stands on the next node.
        /// </summary>
        /// <remarks>
        /// This is deliberately separate from <see cref="SkipElement"/>, which is also called for a
        /// <em>known</em> feature whose child carried an <c>href</c>: that child has already been recorded
        /// as an unresolved reference and the writer re-emits it as a proxy, so capturing it too would
        /// write it twice. Only a reader's <c>default</c> branch — a child the metamodel does not declare —
        /// captures.
        ///
        /// <para><see cref="XmlReader.ReadOuterXml"/> materializes the namespace declarations the fragment
        /// needs but inherits from an ancestor, so the captured text stands alone and can be written back
        /// with <c>WriteRaw</c> into a document whose prefixes differ. It only does so for the names of
        /// elements and attributes; <see cref="DeclareTypeNamespaces"/> adds those of the types.</para>
        /// </remarks>
        /// <param name="element">the element that owns the uninterpreted child</param>
        /// <param name="xmlReader">the reader positioned on the element to capture</param>
        protected void CaptureUninterpretedElement(IAurigaElement element, XmlReader xmlReader)
        {
            this.LogCapture(xmlReader);

            // Afterwards the reader is behind the element, where other namespaces can be in scope.
            var namespaces = QueryNamespacesInScope(xmlReader);

            AddUninterpretedContent(element, xmlReader.ReadOuterXml(), namespaces);
        }

        /// <summary>
        /// Captures the element at the cursor and its subtree as <see cref="CaptureUninterpretedElement"/>
        /// does, asynchronously. This too leaves the cursor on the node after the element.
        /// </summary>
        /// <param name="element">the element that owns the uninterpreted child</param>
        /// <param name="xmlReader">the reader positioned on the element to capture</param>
        /// <param name="cancellationToken">the token that cancels the read</param>
        /// <returns>a task that completes when the element is captured</returns>
        protected async Task CaptureUninterpretedElementAsync(IAurigaElement element, XmlReader xmlReader, CancellationToken cancellationToken)
        {
            this.LogCapture(xmlReader);

            var namespaces = QueryNamespacesInScope(xmlReader);
            var content = await ReadOuterXmlAsync(xmlReader, cancellationToken).ConfigureAwait(false);

            AddUninterpretedContent(element, content, namespaces);
        }

        /// <summary>
        /// Reads the element at the cursor and its subtree as XML, and moves the cursor to the node after it.
        /// </summary>
        /// <remarks>
        /// <see cref="XmlReader.ReadOuterXmlAsync"/> reads the document synchronously, so the nodes are
        /// written here one by one, with the writer that <see cref="XmlReader.ReadOuterXml"/> uses: the
        /// result is the same text. That writer only writes to memory.
        /// </remarks>
        /// <param name="xmlReader">the reader positioned on the element</param>
        /// <param name="cancellationToken">the token that cancels the read</param>
        /// <returns>a task that completes with the XML of the element</returns>
        private static async Task<string> ReadOuterXmlAsync(XmlReader xmlReader, CancellationToken cancellationToken)
        {
            using var content = new StringWriter(CultureInfo.InvariantCulture);
            using var xmlWriter = new XmlTextWriter(content);

            var depth = xmlReader.Depth;

            do
            {
                await WriteNodeAsync(xmlReader, xmlWriter).ConfigureAwait(false);
            }
            while (await ReadNodeAsync(xmlReader, cancellationToken).ConfigureAwait(false)
                   && (xmlReader.Depth > depth || (xmlReader.Depth == depth && xmlReader.NodeType == XmlNodeType.EndElement)));

            return content.ToString();
        }

        /// <summary>
        /// Writes the node at the cursor, without the nodes it contains.
        /// </summary>
        /// <param name="xmlReader">the reader positioned on the node</param>
        /// <param name="xmlWriter">the writer the node is written with</param>
        /// <returns>a task that completes when the node is written</returns>
        private static async Task WriteNodeAsync(XmlReader xmlReader, XmlWriter xmlWriter)
        {
            switch (xmlReader.NodeType)
            {
                case XmlNodeType.Element:
                    xmlWriter.WriteStartElement(xmlReader.Prefix, xmlReader.LocalName, xmlReader.NamespaceURI);
                    xmlWriter.WriteAttributes(xmlReader, false);

                    if (xmlReader.IsEmptyElement)
                    {
                        xmlWriter.WriteEndElement();
                    }

                    break;
                case XmlNodeType.EndElement:
                    xmlWriter.WriteFullEndElement();
                    break;
                case XmlNodeType.CDATA:
                    xmlWriter.WriteCData(await xmlReader.GetValueAsync().ConfigureAwait(false));
                    break;
                default:
                    xmlWriter.WriteString(await xmlReader.GetValueAsync().ConfigureAwait(false));
                    break;
            }
        }

        /// <summary>
        /// Moves the reader to the next node, unless the read is cancelled.
        /// </summary>
        /// <param name="xmlReader">the reader</param>
        /// <param name="cancellationToken">the token that cancels the read</param>
        /// <returns>a task that completes with <c>false</c> at the end of the document</returns>
        private static Task<bool> ReadNodeAsync(XmlReader xmlReader, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            return xmlReader.ReadAsync();
        }

        /// <summary>
        /// Logs that the element at the cursor is captured.
        /// </summary>
        /// <param name="xmlReader">the reader positioned on the element</param>
        private void LogCapture(XmlReader xmlReader)
        {
            if (this.Logger.IsEnabled(LogLevel.Debug))
            {
                var lineInfo = xmlReader as IXmlLineInfo;
                this.Logger.LogDebug("Capturing the uninterpreted '{Element}' element and its subtree at line {Line}:{Position} so a write can re-emit it", xmlReader.LocalName, lineInfo?.LineNumber ?? -1, lineInfo?.LinePosition ?? -1);
            }
        }

        /// <summary>
        /// Gets the namespaces that are in scope at the cursor.
        /// </summary>
        /// <param name="xmlReader">the reader</param>
        /// <returns>the namespaces by prefix, or <c>null</c> when the reader does not know them</returns>
        private static IDictionary<string, string>? QueryNamespacesInScope(XmlReader xmlReader)
        {
            return (xmlReader as IXmlNamespaceResolver)?.GetNamespacesInScope(XmlNamespaceScope.ExcludeXml);
        }

        /// <summary>
        /// Adds the XML of a captured element to the element that contains it.
        /// </summary>
        /// <param name="element">the element that owns the uninterpreted child</param>
        /// <param name="content">the XML of the child</param>
        /// <param name="namespaces">the namespaces that were in scope where the child was read, by prefix</param>
        private static void AddUninterpretedContent(IAurigaElement element, string content, IDictionary<string, string>? namespaces)
        {
            element.UninterpretedContent.Add(namespaces == null ? content : DeclareTypeNamespaces(content, namespaces));
        }

        /// <summary>
        /// Adds the namespaces to an element that only the types in it use, such as <c>ecore</c> in
        /// <c>xmi:type="ecore:EAnnotation"</c>, so that they do not depend on the document it is written into.
        /// </summary>
        /// <param name="content">the XML of the element</param>
        /// <param name="namespaces">the namespaces that were in scope where the element was read, by prefix</param>
        /// <returns>the XML of the element, with every namespace its types use</returns>
        private static string DeclareTypeNamespaces(string content, IDictionary<string, string> namespaces)
        {
            var missing = new SortedDictionary<string, string>(StringComparer.Ordinal);
            using var contentReader = XmlReader.Create(new StringReader(content));

            while (contentReader.Read())
            {
                while (contentReader.MoveToNextAttribute())
                {
                    foreach (var type in QueryTypeNames(contentReader))
                    {
                        var prefix = type.Substring(0, type.IndexOf(':'));

                        if (contentReader.LookupNamespace(prefix) == null && namespaces.TryGetValue(prefix, out var namespaceUri))
                        {
                            missing[prefix] = namespaceUri;
                        }
                    }
                }
            }

            if (missing.Count == 0)
            {
                return content;
            }

            var declarations = string.Concat(missing.Select(pair => $" xmlns:{pair.Key}=\"{SecurityElement.Escape(pair.Value)}\""));
            return content.Insert(content.IndexOfAny(EndOfElementName), declarations);
        }

        /// <summary>
        /// Gets the types in the attribute at the cursor: that of the element, or those in front of
        /// references to other documents.
        /// </summary>
        /// <param name="xmlReader">the reader positioned on the attribute</param>
        /// <returns>the types, as <c>prefix:Name</c></returns>
        private static IEnumerable<string> QueryTypeNames(XmlReader xmlReader)
        {
            var tokens = xmlReader.Value.Split(WhitespaceSeparator, StringSplitOptions.RemoveEmptyEntries);
            var isType = xmlReader.LocalName == "type" && (xmlReader.NamespaceURI == XmiNamespace || xmlReader.NamespaceURI == XsiNamespace);

            return tokens.Where((token, index) => isType ? IsTypeName(token) : IsTypeOfNextToken(tokens, index));
        }

        /// <summary>
        /// Captures every attribute of the element at the cursor that the metamodel does not declare onto
        /// <paramref name="element"/>'s <see cref="IAurigaElement.UninterpretedAttributes"/>, leaving the
        /// cursor back on the element. Namespace declarations and the identity/type attributes the writer
        /// re-emits itself are never captured.
        /// </summary>
        /// <param name="element">the element that owns the uninterpreted attributes</param>
        /// <param name="xmlReader">the reader positioned on the element</param>
        /// <param name="knownAttributes">the XML names of the attributes the element's type declares</param>
        protected static void CaptureUninterpretedAttributes(IAurigaElement element, XmlReader xmlReader, ISet<string> knownAttributes)
        {
            if (!xmlReader.HasAttributes)
            {
                return;
            }

            if (xmlReader.MoveToFirstAttribute())
            {
                do
                {
                    if (IsCapturableAttribute(xmlReader, knownAttributes))
                    {
                        element.UninterpretedAttributes.Add(new UninterpretedAttribute(xmlReader.Name, xmlReader.NamespaceURI, xmlReader.Value));
                    }
                }
                while (xmlReader.MoveToNextAttribute());

                xmlReader.MoveToElement();
            }
        }

        /// <summary>
        /// Whether the attribute at the cursor is one the writer must re-emit verbatim: not a namespace
        /// declaration, not the identity or type attribute the writer produces from the element itself, and
        /// not a feature the metamodel declares.
        /// </summary>
        /// <param name="xmlReader">the reader positioned on an attribute</param>
        /// <param name="knownAttributes">the XML names of the attributes the element's type declares</param>
        /// <returns>true when the attribute is uninterpreted and must be captured</returns>
        private static bool IsCapturableAttribute(XmlReader xmlReader, ISet<string> knownAttributes)
        {
            if (xmlReader.Prefix == "xmlns" || xmlReader.Name == "xmlns")
            {
                return false;
            }

            if (xmlReader.NamespaceURI == XsiNamespace || xmlReader.NamespaceURI == XmiNamespace)
            {
                return false;
            }

            return xmlReader.LocalName != "id"
                   && xmlReader.LocalName != "uid"
                   && !knownAttributes.Contains(xmlReader.LocalName);
        }

        /// <summary>
        /// Moves the reader to the next child of the element that is being read, or to the end tag of that
        /// element when it has no more children.
        /// </summary>
        /// <param name="xmlReader">the reader positioned on the element, or on the end tag of its previous child</param>
        /// <param name="depth">the <see cref="XmlReader.Depth"/> of the element that is being read</param>
        /// <param name="isOnNextNode">
        /// whether the reader already stands on the node after the previous child, as it does after
        /// <see cref="CaptureUninterpretedElement"/>; that node is then not skipped. It is set to <c>false</c>
        /// </param>
        /// <returns>true when the reader is on a child element, false when there are no more children</returns>
        protected static bool MoveToNextChildElement(XmlReader xmlReader, int depth, ref bool isOnNextNode)
        {
            while (isOnNextNode || xmlReader.Read())
            {
                isOnNextNode = false;

                if (xmlReader.Depth <= depth)
                {
                    return false;
                }

                if (xmlReader.NodeType == XmlNodeType.Element)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Moves the reader to the next child of the element that is being read as
        /// <see cref="MoveToNextChildElement"/> does, asynchronously.
        /// </summary>
        /// <param name="xmlReader">the reader positioned on the element, or on the end tag of its previous child</param>
        /// <param name="depth">the <see cref="XmlReader.Depth"/> of the element that is being read</param>
        /// <param name="isOnNextNode">
        /// whether the reader already stands on the node after the previous child, as it does after
        /// <see cref="CaptureUninterpretedElementAsync"/>; that node is then not skipped. The caller sets it
        /// to <c>false</c> afterwards
        /// </param>
        /// <param name="cancellationToken">the token that cancels the read</param>
        /// <returns>a task that completes with true when the reader is on a child element, and with false when
        /// there are no more children</returns>
        protected static async Task<bool> MoveToNextChildElementAsync(XmlReader xmlReader, int depth, bool isOnNextNode, CancellationToken cancellationToken)
        {
            while (isOnNextNode || await ReadNodeAsync(xmlReader, cancellationToken).ConfigureAwait(false))
            {
                isOnNextNode = false;

                if (xmlReader.Depth <= depth)
                {
                    return false;
                }

                if (xmlReader.NodeType == XmlNodeType.Element)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Fully consumes the element (and its subtree) at the cursor, leaving the reader on its end tag,
        /// so an unrecognized child element does not derail the parent's child-element loop. The skipped
        /// element is logged at <see cref="LogLevel.Trace"/> so discarded content remains diagnosable.
        /// </summary>
        /// <param name="xmlReader">the reader positioned on the element to skip</param>
        protected void SkipElement(XmlReader xmlReader)
        {
            this.LogSkip(xmlReader);

            using var subReader = xmlReader.ReadSubtree();
            while (subReader.Read())
            {
                // Reading the subtree to its end is the whole point: the content is discarded, and the
                // outer reader is left on the element's end tag.
            }
        }

        /// <summary>
        /// Skips the element at the cursor and its subtree as <see cref="SkipElement"/> does, asynchronously,
        /// leaving the reader on its end tag.
        /// </summary>
        /// <param name="xmlReader">the reader positioned on the element to skip</param>
        /// <param name="cancellationToken">the token that cancels the read</param>
        /// <returns>a task that completes when the element is skipped</returns>
        protected async Task SkipElementAsync(XmlReader xmlReader, CancellationToken cancellationToken)
        {
            this.LogSkip(xmlReader);

            if (xmlReader.IsEmptyElement)
            {
                return;
            }

            var depth = xmlReader.Depth;

            while (await ReadNodeAsync(xmlReader, cancellationToken).ConfigureAwait(false) && xmlReader.Depth > depth)
            {
                // The content is discarded.
            }
        }

        /// <summary>
        /// Logs that the element at the cursor is skipped.
        /// </summary>
        /// <param name="xmlReader">the reader positioned on the element</param>
        private void LogSkip(XmlReader xmlReader)
        {
            if (this.Logger.IsEnabled(LogLevel.Trace))
            {
                var xmlLineInfo = xmlReader as IXmlLineInfo;
                this.Logger.LogTrace("Skipping the '{Element}' element and its subtree at line {Line}:{Position}", xmlReader.LocalName, xmlLineInfo?.LineNumber ?? -1, xmlLineInfo?.LinePosition ?? -1);
            }
        }

        /// <summary>
        /// Strips the leading <c>#</c> of an intra-document reference so it matches the cache key
        /// (the bare <c>xmi:id</c>). A cross-document reference (<c>document#id</c>) is left intact.
        /// </summary>
        /// <param name="reference">the raw reference token</param>
        /// <returns>the normalized identifier</returns>
        private static string NormalizeIdentifier(string reference)
        {
            return reference.StartsWith("#", StringComparison.Ordinal) ? reference.Substring(1) : reference;
        }
    }
}
