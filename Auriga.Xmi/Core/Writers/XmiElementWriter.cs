// ------------------------------------------------------------------------------------------------
// <copyright file="XmiElementWriter.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Xmi.Core.Writers
{
    using Auriga.Core;
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;
    using System.Numerics;
    using System.Runtime.CompilerServices;
    using System.Xml;

    using Auriga.Xmi.Core.Namespaces;

    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Logging.Abstractions;

    /// <summary>
    /// The abstract base from which every generated per-type XMI writer derives. It writes the shared
    /// element scaffolding (start tag, type and identity attributes) and provides the typed helpers that
    /// serialize scalar, enumeration, reference and containment features — the inverse of
    /// <c>XmiElementReader&lt;T&gt;</c>. The type and identity attributes follow the element's family:
    /// Capella uses <c>xsi:type</c> and a bare <c>id</c>; the EMF-native Eclipse trees (Sirius, GMF,
    /// Ecore) use <c>xmi:type</c>, with GMF notation identified by <c>xmi:id</c> and Sirius by its domain
    /// <c>uid</c>. Non-containment references are encoded as <c>#id</c> attributes and containment as
    /// child elements; a reference into another document becomes a relative <c>href</c>.
    /// </summary>
    /// <typeparam name="T">the type of <see cref="IAurigaElement"/> the writer serializes</typeparam>
    public abstract class XmiElementWriter<T> : IXmiElementWriter
        where T : IAurigaElement
    {
        /// <summary>
        /// The XML Schema instance namespace, in which the <c>xsi:type</c> attribute is declared.
        /// </summary>
        protected const string XsiNamespace = "http://www.w3.org/2001/XMLSchema-instance";

        /// <summary>
        /// The XMI namespace, in which the <c>xmi:type</c> and <c>xmi:id</c> attributes the EMF-native
        /// Sirius / GMF trees use are declared.
        /// </summary>
        protected const string XmiNamespace = "http://www.omg.org/XMI";

        /// <summary>
        /// The namespace-URI prefix shared by the Eclipse-hosted metamodels (Sirius, GMF and Ecore),
        /// which serialize a contained element's type as <c>xmi:type</c> rather than Capella's
        /// <c>xsi:type</c> and identify an element without a domain <c>uid</c> by <c>xmi:id</c>.
        /// </summary>
        private const string EclipseNamespacePrefix = "http://www.eclipse.org/";

        /// <summary>
        /// Initializes a new instance of the <see cref="XmiElementWriter{T}"/> class.
        /// </summary>
        /// <param name="facade">the facade used to write contained elements</param>
        /// <param name="loggerFactory">the logger factory, or <c>null</c> to disable logging</param>
        protected XmiElementWriter(IXmiElementWriterFacade facade, ILoggerFactory? loggerFactory = null)
        {
            this.Facade = facade ?? throw new ArgumentNullException(nameof(facade));
            this.Logger = (loggerFactory ?? NullLoggerFactory.Instance).CreateLogger(this.GetType());
        }

        /// <summary>
        /// Gets the Capella <c>xmlns</c> prefix of the element's package (e.g.
        /// <c>org.polarsys.capella.core.data.pa</c>).
        /// </summary>
        public abstract string NamespacePrefix { get; }

        /// <summary>
        /// Gets the element's XMI type name, unqualified (e.g. <c>PhysicalFunction</c>).
        /// </summary>
        public abstract string TypeName { get; }

        /// <summary>
        /// Gets the namespace URI of the element's package (e.g.
        /// <c>http://www.polarsys.org/capella/core/pa/7.0.0</c>).
        /// </summary>
        public abstract string NamespaceUri { get; }

        /// <summary>
        /// Gets the facade used to write contained elements.
        /// </summary>
        protected IXmiElementWriterFacade Facade { get; }

        /// <summary>
        /// Gets the logger.
        /// </summary>
        protected ILogger Logger { get; }

        /// <summary>
        /// Writes the element as a contained child under <paramref name="roleName"/>: the role-named start
        /// tag, the <c>xsi:type</c>, then the body (id, attributes and children).
        /// </summary>
        /// <param name="xmlWriter">the XML writer</param>
        /// <param name="element">the element to write</param>
        /// <param name="roleName">the containment feature's XML name (e.g. <c>ownedFunctions</c>)</param>
        /// <param name="context">the write context</param>
        public void Write(XmlWriter xmlWriter, IAurigaElement element, string roleName, IXmiWriteContext context)
        {
            xmlWriter.WriteStartElement(roleName);

            this.WriteType(xmlWriter, context.QueryPrefix(this.NamespaceUri, this.NamespacePrefix) + ":" + this.TypeName);

            this.WriteBody(xmlWriter, (T)element, context);
            xmlWriter.WriteEndElement();
        }

        /// <summary>
        /// Writes the element's body only — its <c>id</c>, attributes and contained children — without the
        /// enclosing start/end tag. Used for a document root, whose tag the <see cref="IXmiWriter"/> writes
        /// with the package prefix and namespace declarations.
        /// </summary>
        /// <param name="xmlWriter">the XML writer</param>
        /// <param name="element">the element whose body to write</param>
        /// <param name="context">the write context</param>
        public void WriteBody(XmlWriter xmlWriter, IAurigaElement element, IXmiWriteContext context)
        {
            this.WriteBody(xmlWriter, (T)element, context);
        }

        /// <summary>
        /// Writes the element's <c>id</c>, attributes and contained children. Implemented by each generated
        /// writer.
        /// </summary>
        /// <param name="xmlWriter">the XML writer</param>
        /// <param name="poco">the element whose body to write</param>
        /// <param name="context">the write context</param>
        protected abstract void WriteBody(XmlWriter xmlWriter, T poco, IXmiWriteContext context);

        /// <summary>
        /// Gets whether the element belongs to an Eclipse-hosted metamodel (Sirius, GMF or Ecore), which
        /// serialize a contained element's type as <c>xmi:type</c> rather than Capella's <c>xsi:type</c>.
        /// Derived from the writer's own package <see cref="NamespaceUri"/>, the authoritative signal (a
        /// contained element's own XML namespace is empty, so the reader-captured namespace is unreliable).
        /// </summary>
        private bool IsEclipseHosted => this.NamespaceUri.StartsWith(EclipseNamespacePrefix, StringComparison.Ordinal);

        /// <summary>
        /// Writes the element's identity attribute when present, in the family's serialization: a Sirius
        /// element that models a domain <c>uid</c> (an <see cref="Auriga.Diagram.Viewpoint.IIdentifiedElement"/>)
        /// carries its identity there — the generated writer emits that <c>uid</c> separately, so nothing is
        /// written here to avoid a duplicate. The remaining EMF-native Eclipse elements (GMF notation and the
        /// Sirius style / description trees without a <c>uid</c>) are identified by <c>xmi:id</c>; Capella by a
        /// bare <c>id</c>.
        /// </summary>
        /// <param name="xmlWriter">the XML writer</param>
        /// <param name="element">the element</param>
        protected void WriteId(XmlWriter xmlWriter, IAurigaElement element)
        {
            if (string.IsNullOrEmpty(element.Id))
            {
                return;
            }

            if (element is Auriga.Diagram.Viewpoint.IIdentifiedElement identified && !string.IsNullOrEmpty(identified.Uid))
            {
                return;
            }

            if (this.IsEclipseHosted)
            {
                xmlWriter.WriteAttributeString("xmi", "id", XmiNamespace, element.Id);
                return;
            }

            xmlWriter.WriteAttributeString("id", element.Id);
        }

        /// <summary>
        /// Writes a string attribute when the value is not <c>null</c> and differs from the feature's
        /// declared default (EMF omits attributes equal to the metamodel's <c>defaultValueLiteral</c>).
        /// </summary>
        /// <param name="xmlWriter">the XML writer</param>
        /// <param name="name">the XML attribute name</param>
        /// <param name="value">the value, or <c>null</c> to omit the attribute</param>
        /// <param name="defaultValue">the declared default the attribute is suppressed for, or <c>null</c> when the feature declares none</param>
        protected static void WriteStringAttribute(XmlWriter xmlWriter, string name, string? value, string? defaultValue = null)
        {
            if (value != null && !string.Equals(value, defaultValue, StringComparison.Ordinal))
            {
                xmlWriter.WriteAttributeString(name, value);
            }
        }

        /// <summary>
        /// Writes a boolean attribute, as <c>true</c>/<c>false</c>, when the value is present and
        /// differs from the feature's declared default.
        /// </summary>
        /// <param name="xmlWriter">the XML writer</param>
        /// <param name="name">the XML attribute name</param>
        /// <param name="value">the value, or <c>null</c> to omit the attribute</param>
        /// <param name="defaultValue">the declared default the attribute is suppressed for, or <c>null</c> when the feature declares none</param>
        protected static void WriteBooleanAttribute(XmlWriter xmlWriter, string name, bool? value, bool? defaultValue = null)
        {
            if (value.HasValue && value != defaultValue)
            {
                xmlWriter.WriteAttributeString(name, XmlConvert.ToString(value.Value));
            }
        }

        /// <summary>
        /// Writes an enumeration attribute, by its Ecore literal name, when the value is present and
        /// differs from the feature's declared default. The literal name is supplied by the enumeration's
        /// generated provider rather than derived from the C# member name, which does not always reproduce
        /// it — Sirius declares lower-case literals such as <c>italic</c>, generated as <c>Italic</c>.
        /// </summary>
        /// <typeparam name="TEnum">the enumeration type</typeparam>
        /// <param name="xmlWriter">the XML writer</param>
        /// <param name="name">the XML attribute name</param>
        /// <param name="value">the value, or <c>null</c> to omit the attribute</param>
        /// <param name="toLiteralString">the generated provider's <c>ToLiteralString</c>, which maps the value to its Ecore literal name</param>
        /// <param name="defaultValue">the declared default the attribute is suppressed for, or <c>null</c> when the feature declares none</param>
        protected static void WriteEnumAttribute<TEnum>(XmlWriter xmlWriter, string name, TEnum? value, Func<TEnum, string> toLiteralString, TEnum? defaultValue = null)
            where TEnum : struct
        {
            if (value.HasValue && !value.Equals(defaultValue))
            {
                xmlWriter.WriteAttributeString(name, toLiteralString(value.Value));
            }
        }

        /// <summary>
        /// Writes a signed-byte attribute when present.
        /// </summary>
        /// <param name="xmlWriter">the XML writer</param>
        /// <param name="name">the XML attribute name</param>
        /// <param name="value">the value, or <c>null</c> to omit the attribute</param>
        /// <param name="defaultValue">the declared default the attribute is suppressed for, or <c>null</c> when the feature declares none</param>
        protected static void WriteByteAttribute(XmlWriter xmlWriter, string name, sbyte? value, sbyte? defaultValue = null)
        {
            if (value.HasValue && value != defaultValue)
            {
                xmlWriter.WriteAttributeString(name, value.Value.ToString(CultureInfo.InvariantCulture));
            }
        }

        /// <summary>
        /// Writes a short-integer attribute when present.
        /// </summary>
        /// <param name="xmlWriter">the XML writer</param>
        /// <param name="name">the XML attribute name</param>
        /// <param name="value">the value, or <c>null</c> to omit the attribute</param>
        /// <param name="defaultValue">the declared default the attribute is suppressed for, or <c>null</c> when the feature declares none</param>
        protected static void WriteShortAttribute(XmlWriter xmlWriter, string name, short? value, short? defaultValue = null)
        {
            if (value.HasValue && value != defaultValue)
            {
                xmlWriter.WriteAttributeString(name, value.Value.ToString(CultureInfo.InvariantCulture));
            }
        }

        /// <summary>
        /// Writes an integer attribute when present.
        /// </summary>
        /// <param name="xmlWriter">the XML writer</param>
        /// <param name="name">the XML attribute name</param>
        /// <param name="value">the value, or <c>null</c> to omit the attribute</param>
        /// <param name="defaultValue">the declared default the attribute is suppressed for, or <c>null</c> when the feature declares none</param>
        protected static void WriteIntegerAttribute(XmlWriter xmlWriter, string name, int? value, int? defaultValue = null)
        {
            if (value.HasValue && value != defaultValue)
            {
                xmlWriter.WriteAttributeString(name, value.Value.ToString(CultureInfo.InvariantCulture));
            }
        }

        /// <summary>
        /// Writes a long-integer attribute when present.
        /// </summary>
        /// <param name="xmlWriter">the XML writer</param>
        /// <param name="name">the XML attribute name</param>
        /// <param name="value">the value, or <c>null</c> to omit the attribute</param>
        /// <param name="defaultValue">the declared default the attribute is suppressed for, or <c>null</c> when the feature declares none</param>
        protected static void WriteLongAttribute(XmlWriter xmlWriter, string name, long? value, long? defaultValue = null)
        {
            if (value.HasValue && value != defaultValue)
            {
                xmlWriter.WriteAttributeString(name, value.Value.ToString(CultureInfo.InvariantCulture));
            }
        }

        /// <summary>
        /// Writes a single-precision attribute when present.
        /// </summary>
        /// <param name="xmlWriter">the XML writer</param>
        /// <param name="name">the XML attribute name</param>
        /// <param name="value">the value, or <c>null</c> to omit the attribute</param>
        /// <param name="defaultValue">the declared default the attribute is suppressed for, or <c>null</c> when the feature declares none</param>
        protected static void WriteFloatAttribute(XmlWriter xmlWriter, string name, float? value, float? defaultValue = null)
        {
            if (value.HasValue && !value.Equals(defaultValue))
            {
                xmlWriter.WriteAttributeString(name, XmlConvert.ToString(value.Value));
            }
        }

        /// <summary>
        /// Writes a double-precision attribute when present.
        /// </summary>
        /// <param name="xmlWriter">the XML writer</param>
        /// <param name="name">the XML attribute name</param>
        /// <param name="value">the value, or <c>null</c> to omit the attribute</param>
        /// <param name="defaultValue">the declared default the attribute is suppressed for, or <c>null</c> when the feature declares none</param>
        protected static void WriteDoubleAttribute(XmlWriter xmlWriter, string name, double? value, double? defaultValue = null)
        {
            if (value.HasValue && !value.Equals(defaultValue))
            {
                xmlWriter.WriteAttributeString(name, XmlConvert.ToString(value.Value));
            }
        }

        /// <summary>
        /// Writes a decimal attribute when present.
        /// </summary>
        /// <param name="xmlWriter">the XML writer</param>
        /// <param name="name">the XML attribute name</param>
        /// <param name="value">the value, or <c>null</c> to omit the attribute</param>
        /// <param name="defaultValue">the declared default the attribute is suppressed for, or <c>null</c> when the feature declares none</param>
        protected static void WriteDecimalAttribute(XmlWriter xmlWriter, string name, decimal? value, decimal? defaultValue = null)
        {
            if (value.HasValue && value != defaultValue)
            {
                xmlWriter.WriteAttributeString(name, XmlConvert.ToString(value.Value));
            }
        }

        /// <summary>
        /// Writes a big-integer attribute when present.
        /// </summary>
        /// <param name="xmlWriter">the XML writer</param>
        /// <param name="name">the XML attribute name</param>
        /// <param name="value">the value, or <c>null</c> to omit the attribute</param>
        protected static void WriteBigIntegerAttribute(XmlWriter xmlWriter, string name, BigInteger? value)
        {
            if (value.HasValue)
            {
                xmlWriter.WriteAttributeString(name, value.Value.ToString(CultureInfo.InvariantCulture));
            }
        }

        /// <summary>
        /// Writes a date-time attribute when present, in round-trippable ISO-8601.
        /// </summary>
        /// <param name="xmlWriter">the XML writer</param>
        /// <param name="name">the XML attribute name</param>
        /// <param name="value">the value, or <c>null</c> to omit the attribute</param>
        protected static void WriteDateTimeAttribute(XmlWriter xmlWriter, string name, DateTime? value)
        {
            if (value.HasValue)
            {
                xmlWriter.WriteAttributeString(name, XmlConvert.ToString(value.Value, XmlDateTimeSerializationMode.RoundtripKind));
            }
        }

        /// <summary>
        /// Writes a character attribute when present.
        /// </summary>
        /// <param name="xmlWriter">the XML writer</param>
        /// <param name="name">the XML attribute name</param>
        /// <param name="value">the value, or <c>null</c> to omit the attribute</param>
        /// <param name="defaultValue">the declared default the attribute is suppressed for, or <c>null</c> when the feature declares none</param>
        protected static void WriteCharAttribute(XmlWriter xmlWriter, string name, char? value, char? defaultValue = null)
        {
            if (value.HasValue && value != defaultValue)
            {
                xmlWriter.WriteAttributeString(name, value.Value.ToString());
            }
        }

        /// <summary>
        /// Writes a whitespace-delimited list of a multi-valued string attribute when non-empty.
        /// </summary>
        /// <param name="xmlWriter">the XML writer</param>
        /// <param name="name">the XML attribute name</param>
        /// <param name="values">the values</param>
        protected static void WriteStringListAttribute(XmlWriter xmlWriter, string name, IEnumerable<string>? values)
        {
            if (values == null)
            {
                return;
            }

            var joined = string.Join(" ", values);
            if (joined.Length > 0)
            {
                xmlWriter.WriteAttributeString(name, joined);
            }
        }

        /// <summary>
        /// Writes a multi-valued enumeration attribute as a whitespace-delimited list of literal names when
        /// non-empty (the inverse of the reader's multi-valued enum parse).
        /// </summary>
        /// <param name="xmlWriter">the XML writer</param>
        /// <param name="name">the XML attribute name</param>
        /// <param name="values">the enumeration values</param>
        /// <param name="toLiteralString">the generated provider's <c>ToLiteralString</c>, which maps each value to its Ecore literal name</param>
        protected static void WriteEnumListAttribute<TEnum>(XmlWriter xmlWriter, string name, IEnumerable<TEnum>? values, Func<TEnum, string> toLiteralString)
            where TEnum : struct
        {
            if (values == null)
            {
                return;
            }

            var joined = string.Join(" ", values.Select(toLiteralString));
            if (joined.Length > 0)
            {
                xmlWriter.WriteAttributeString(name, joined);
            }
        }

        /// <summary>
        /// Writes the attributes the reader could not interpret, verbatim, after the modeled ones — the
        /// attributes of a package Auriga does not vendor, which would otherwise be lost on write
        ///.
        /// </summary>
        /// <param name="xmlWriter">the XML writer</param>
        /// <param name="poco">the element whose uninterpreted attributes to write</param>
        protected static void WriteUninterpretedAttributes(XmlWriter xmlWriter, IAurigaElement poco)
        {
            foreach (var attribute in poco.UninterpretedAttributes)
            {
                var separator = attribute.Name.IndexOf(':');

                if (separator < 0 || string.IsNullOrEmpty(attribute.NamespaceUri))
                {
                    xmlWriter.WriteAttributeString(attribute.Name, attribute.Value);
                    continue;
                }

                // A prefixed attribute keeps its prefix and its namespace; the writer declares the prefix
                // when the document does not already, which is the common case here — the package is
                // uninterpreted precisely because Auriga does not vendor it.
                xmlWriter.WriteAttributeString(
                    attribute.Name.Substring(0, separator),
                    attribute.Name.Substring(separator + 1),
                    attribute.NamespaceUri,
                    attribute.Value);
            }
        }

        /// <summary>
        /// Writes the child elements the reader could not interpret, verbatim, after the modeled children.
        /// The captured text carries the namespace declarations it needs, so it stands alone regardless of
        /// what the surrounding document declares.
        /// </summary>
        /// <param name="xmlWriter">the XML writer</param>
        /// <param name="poco">the element whose uninterpreted content to write</param>
        protected static void WriteUninterpretedContent(XmlWriter xmlWriter, IAurigaElement poco)
        {
            foreach (var content in poco.UninterpretedContent)
            {
                xmlWriter.WriteRaw(content);
            }
        }

        /// <summary>
        /// Writes a multi-valued simple attribute as one child element per value — the form EMF uses for a
        /// multi-valued <c>EAttribute</c> (e.g. a <c>DAnalysis</c>'s <c>semanticResources</c>), and the only
        /// form the Capella and Sirius files in circulation use. An empty value is still written, because
        /// EMF distinguishes an empty entry from an absent one.
        /// </summary>
        /// <param name="xmlWriter">the XML writer</param>
        /// <param name="name">the XML element name of the feature</param>
        /// <param name="values">the values, one child element each</param>
        protected static void WriteStringListElements(XmlWriter xmlWriter, string name, IEnumerable<string>? values)
        {
            if (values == null)
            {
                return;
            }

            foreach (var value in values)
            {
                xmlWriter.WriteElementString(name, value ?? string.Empty);
            }
        }

        /// <summary>
        /// Writes a multi-valued primitive attribute as one child element per value, formatted
        /// culture-invariantly (and, for a boolean, in the XML <c>true</c>/<c>false</c> spelling rather
        /// than .NET's <c>True</c>/<c>False</c>) — e.g. a <c>DDiagramElement</c>'s <c>hiddenLabels</c>.
        /// </summary>
        /// <typeparam name="TValue">the primitive value type</typeparam>
        /// <param name="xmlWriter">the XML writer</param>
        /// <param name="name">the XML element name of the feature</param>
        /// <param name="values">the values, one child element each</param>
        protected static void WritePrimitiveListElements<TValue>(XmlWriter xmlWriter, string name, IEnumerable<TValue>? values)
            where TValue : struct
        {
            if (values == null)
            {
                return;
            }

            foreach (var value in values)
            {
                // bool is not IFormattable, and its .NET spelling ('True') is not the XML one.
                var text = value switch
                {
                    bool flag => XmlConvert.ToString(flag),
                    IFormattable formattable => formattable.ToString(null, CultureInfo.InvariantCulture),
                    _ => value.ToString()!,
                };

                xmlWriter.WriteElementString(name, text);
            }
        }

        /// <summary>
        /// Writes a multi-valued enumeration attribute as one child element per literal — the element form
        /// EMF uses for a multi-valued <c>EAttribute</c> whose type is an <c>EEnum</c> (e.g. a
        /// <c>DDiagramElement</c>'s <c>arrangeConstraints</c>).
        /// </summary>
        /// <typeparam name="TEnum">the enumeration type</typeparam>
        /// <param name="xmlWriter">the XML writer</param>
        /// <param name="name">the XML element name of the feature</param>
        /// <param name="values">the enumeration values, one child element each</param>
        /// <param name="toLiteralString">the generated provider's <c>ToLiteralString</c>, which maps each value to its Ecore literal name</param>
        protected static void WriteEnumListElements<TEnum>(XmlWriter xmlWriter, string name, IEnumerable<TEnum>? values, Func<TEnum, string> toLiteralString)
            where TEnum : struct
        {
            if (values == null)
            {
                return;
            }

            foreach (var value in values)
            {
                xmlWriter.WriteElementString(name, toLiteralString(value));
            }
        }

        /// <summary>
        /// Writes a single-valued non-containment reference as an attribute: <c>#id</c>, or
        /// <c>type path#id</c> for a target in another document. An Eclipse-hosted element refers to another
        /// document with a child element instead; see <see cref="WriteReferenceElement"/>. An unchanged
        /// reference, and one that never resolved, is written as it was read.
        /// </summary>
        /// <param name="xmlWriter">the XML writer</param>
        /// <param name="name">the XML attribute name</param>
        /// <param name="target">the resolved reference target, or <c>null</c></param>
        /// <param name="owner">the element that owns the reference (source of the fallback identifier)</param>
        /// <param name="propertyName">the PascalCase reference property name</param>
        /// <param name="context">the write context</param>
        protected void WriteReferenceAttribute(XmlWriter xmlWriter, string name, IAurigaElement? target, IAurigaElement owner, string propertyName, IXmiWriteContext context)
        {
            var reference = QueryReference(target, owner, propertyName, context);

            if (reference != null && !this.IsWrittenAsElement(reference.Value))
            {
                xmlWriter.WriteAttributeString(name, this.FormatReference(reference.Value, owner, context));
            }
        }

        /// <summary>
        /// Writes a single-valued non-containment reference of an Eclipse-hosted element to another document,
        /// as a child element with the type and the <c>href</c> of the target. Writes nothing for a reference
        /// that <see cref="WriteReferenceAttribute"/> writes.
        /// </summary>
        /// <param name="xmlWriter">the XML writer</param>
        /// <param name="name">the XML element name</param>
        /// <param name="target">the resolved reference target, or <c>null</c></param>
        /// <param name="owner">the element that owns the reference (source of the fallback identifier)</param>
        /// <param name="propertyName">the PascalCase reference property name</param>
        /// <param name="context">the write context</param>
        protected void WriteReferenceElement(XmlWriter xmlWriter, string name, IAurigaElement? target, IAurigaElement owner, string propertyName, IXmiWriteContext context)
        {
            var reference = QueryReference(target, owner, propertyName, context);

            if (reference != null && this.IsWrittenAsElement(reference.Value))
            {
                this.WriteProxy(xmlWriter, name, reference.Value, owner, context);
            }
        }

        /// <summary>
        /// Writes an unsettable single-valued reference of an Eclipse-hosted element as a child element: like
        /// <see cref="WriteReferenceElement"/>, or with <c>xsi:nil="true"</c> when there is no reference and
        /// the property is one of the <see cref="IAurigaElement.ExplicitlyEmptyReferences"/>.
        /// </summary>
        /// <param name="xmlWriter">the XML writer</param>
        /// <param name="name">the XML element name</param>
        /// <param name="target">the resolved reference target, or <c>null</c></param>
        /// <param name="owner">the element that owns the reference (source of the fallback identifier)</param>
        /// <param name="propertyName">the PascalCase reference property name</param>
        /// <param name="context">the write context</param>
        protected void WriteUnsettableReferenceElement(XmlWriter xmlWriter, string name, IAurigaElement? target, IAurigaElement owner, string propertyName, IXmiWriteContext context)
        {
            if (QueryReference(target, owner, propertyName, context) != null)
            {
                this.WriteReferenceElement(xmlWriter, name, target, owner, propertyName, context);
            }
            else if (owner.ExplicitlyEmptyReferences.Contains(propertyName))
            {
                xmlWriter.WriteStartElement(name);
                xmlWriter.WriteAttributeString("xsi", "nil", XsiNamespace, "true");
                xmlWriter.WriteEndElement();
            }
        }

        /// <summary>
        /// Writes a multi-valued non-containment reference as a whitespace-delimited attribute of
        /// <c>#id</c> references, or <c>type path#id</c> for a target in another document. An Eclipse-hosted
        /// element with a target in another document has child elements instead; see
        /// <see cref="WriteReferenceListElements"/>. An unchanged reference, and one that never resolved, is
        /// written as it was read.
        /// </summary>
        /// <param name="xmlWriter">the XML writer</param>
        /// <param name="name">the XML attribute name</param>
        /// <param name="targets">the resolved reference targets, or <c>null</c> when the feature is unset</param>
        /// <param name="owner">the element that owns the reference</param>
        /// <param name="propertyName">the PascalCase reference property name</param>
        /// <param name="context">the write context</param>
        protected void WriteReferenceListAttribute(XmlWriter xmlWriter, string name, IEnumerable? targets, IAurigaElement owner, string propertyName, IXmiWriteContext context)
        {
            var references = QueryReferences(targets, owner, propertyName, context);

            if (references.Count > 0 && !references.Exists(this.IsWrittenAsElement))
            {
                xmlWriter.WriteAttributeString(name, string.Join(" ", references.Select(reference => this.FormatReference(reference, owner, context))));
            }
        }

        /// <summary>
        /// Writes a multi-valued non-containment reference of an Eclipse-hosted element as a child element for
        /// each target, when one of them is in another document. Writes nothing for a reference that
        /// <see cref="WriteReferenceListAttribute"/> writes.
        /// </summary>
        /// <param name="xmlWriter">the XML writer</param>
        /// <param name="name">the XML element name</param>
        /// <param name="targets">the resolved reference targets, or <c>null</c> when the feature is unset</param>
        /// <param name="owner">the element that owns the reference</param>
        /// <param name="propertyName">the PascalCase reference property name</param>
        /// <param name="context">the write context</param>
        protected void WriteReferenceListElements(XmlWriter xmlWriter, string name, IEnumerable? targets, IAurigaElement owner, string propertyName, IXmiWriteContext context)
        {
            var references = QueryReferences(targets, owner, propertyName, context);

            if (references.Exists(this.IsWrittenAsElement))
            {
                foreach (var reference in references)
                {
                    this.WriteProxy(xmlWriter, name, reference, owner, context);
                }
            }
        }

        /// <summary>
        /// Writes a single-valued containment feature: the child inline when it belongs to the current
        /// document, otherwise an <c>href</c> proxy into the document that holds it.
        /// </summary>
        /// <param name="xmlWriter">the XML writer</param>
        /// <param name="roleName">the containment feature's XML name</param>
        /// <param name="child">the contained child, or <c>null</c></param>
        /// <param name="owner">the element that owns the feature</param>
        /// <param name="propertyName">the PascalCase feature property name</param>
        /// <param name="context">the write context</param>
        protected void WriteContainedElement(XmlWriter xmlWriter, string roleName, IAurigaElement? child, IAurigaElement owner, string propertyName, IXmiWriteContext context)
        {
            if (child != null)
            {
                this.WriteChild(xmlWriter, roleName, child, owner, context);
                return;
            }

            if (owner.SingleValueReferencePropertyIdentifiers.TryGetValue(propertyName, out var identifier)
                && QueryResolvedTarget(owner, propertyName, identifier) == null)
            {
                this.WriteProxy(xmlWriter, roleName, CreateUnresolvedReference(identifier, owner, context), owner, context);
            }
        }

        /// <summary>
        /// Writes a multi-valued containment feature, each child inline when it belongs to the current
        /// document, otherwise as an <c>href</c> proxy. A child that could not be read, because its document
        /// is missing for example, keeps its proxy, behind the element it followed in the file. When that
        /// element is no longer in the list, it is written behind an earlier one that is known, or at the end.
        /// </summary>
        /// <param name="xmlWriter">the XML writer</param>
        /// <param name="roleName">the containment feature's XML name</param>
        /// <param name="children">the contained children, or <c>null</c> when the feature is unset</param>
        /// <param name="owner">the element that owns the feature</param>
        /// <param name="propertyName">the PascalCase feature property name</param>
        /// <param name="context">the write context</param>
        protected void WriteContainedElements(XmlWriter xmlWriter, string roleName, IEnumerable? children, IAurigaElement owner, string propertyName, IXmiWriteContext context)
        {
            var current = children?.OfType<IAurigaElement>().ToList() ?? new List<IAurigaElement>();

            if (!owner.MultiValueReferencePropertyIdentifiers.TryGetValue(propertyName, out var identifiers))
            {
                foreach (var child in current)
                {
                    this.WriteChild(xmlWriter, roleName, child, owner, context);
                }

                return;
            }

            var unresolved = QueryUnresolvedContent(identifiers, current, owner, propertyName, context);

            this.WriteUnresolvedContent(xmlWriter, roleName, unresolved.First, owner, context);

            foreach (var child in current)
            {
                this.WriteChild(xmlWriter, roleName, child, owner, context);

                if (unresolved.Following.TryGetValue(child, out var following))
                {
                    this.WriteUnresolvedContent(xmlWriter, roleName, following, owner, context);
                }
            }

            this.WriteUnresolvedContent(xmlWriter, roleName, unresolved.Last, owner, context);
        }

        /// <summary>
        /// Writes a proxy for each reference of a containment list that never resolved.
        /// </summary>
        /// <param name="xmlWriter">the XML writer</param>
        /// <param name="roleName">the containment feature's XML name</param>
        /// <param name="identifiers">the identifiers of the references</param>
        /// <param name="owner">the element that owns the feature</param>
        /// <param name="context">the write context</param>
        private void WriteUnresolvedContent(XmlWriter xmlWriter, string roleName, List<string> identifiers, IAurigaElement owner, IXmiWriteContext context)
        {
            foreach (var identifier in identifiers)
            {
                this.WriteProxy(xmlWriter, roleName, CreateUnresolvedReference(identifier, owner, context), owner, context);
            }
        }

        /// <summary>
        /// Determines where the references of a containment list that never resolved are written.
        /// </summary>
        /// <param name="identifiers">the identifiers that were read</param>
        /// <param name="current">the current children</param>
        /// <param name="owner">the element that owns the feature</param>
        /// <param name="propertyName">the PascalCase feature property name</param>
        /// <param name="context">the write context</param>
        /// <returns>the identifiers to write before all children, behind each child, and after all children</returns>
        private static (List<string> First, Dictionary<IAurigaElement, List<string>> Following, List<string> Last) QueryUnresolvedContent(
            List<string> identifiers, List<IAurigaElement> current, IAurigaElement owner, string propertyName, IXmiWriteContext context)
        {
            var first = new List<string>();
            var following = new Dictionary<IAurigaElement, List<string>>();
            var last = new List<string>();

            var targets = QueryTargets(identifiers, current, owner, propertyName, context);

            if (!targets.Contains(null))
            {
                return (first, following, last);
            }

            foreach (var child in current)
            {
                following[child] = new List<string>();
            }

            var predecessors = owner.ReferencePredecessors.TryGetValue(propertyName, out var recorded) && recorded.Count == identifiers.Count
                ? recorded
                : null;
            var place = predecessors != null && predecessors.Count > 0 && predecessors[0] == null ? first : last;

            for (var index = 0; index < identifiers.Count; index++)
            {
                // References with the same predecessor follow each other.
                if (predecessors?[index] is { } predecessor
                    && (index == 0 || !ReferenceEquals(predecessor, predecessors[index - 1]))
                    && following.TryGetValue(predecessor, out var behindPredecessor))
                {
                    place = behindPredecessor;
                }

                var target = targets[index];

                if (target == null)
                {
                    place.Add(identifiers[index]);
                }
                else if (predecessors != null && following.TryGetValue(target, out var behindTarget))
                {
                    place = behindTarget;
                }
            }

            return (first, following, last);
        }

        /// <summary>
        /// Determines the reference to write for a single-valued property.
        /// </summary>
        /// <param name="target">the current target, or <c>null</c></param>
        /// <param name="owner">the element that owns the reference</param>
        /// <param name="propertyName">the PascalCase reference property name</param>
        /// <param name="context">the write context</param>
        /// <returns>the reference, or <c>null</c> when there is none</returns>
        private static Reference? QueryReference(IAurigaElement? target, IAurigaElement owner, string propertyName, IXmiWriteContext context)
        {
            var resolved = owner.SingleValueReferencePropertyIdentifiers.TryGetValue(propertyName, out var identifier)
                ? QueryResolvedTarget(owner, propertyName, identifier)
                : null;

            if (target != null)
            {
                var isUnchanged = identifier != null && (resolved == null || ReferenceEquals(resolved, target)) && RefersTo(identifier, target, owner, context);
                return new Reference(isUnchanged ? identifier! : QueryIdentifier(target, context), target);
            }

            return identifier != null && resolved == null ? CreateUnresolvedReference(identifier, owner, context) : (Reference?)null;
        }

        /// <summary>
        /// Determines the references to write for a multi-valued property.
        /// </summary>
        /// <param name="targets">the current targets, or <c>null</c> when the feature is unset</param>
        /// <param name="owner">the element that owns the references</param>
        /// <param name="propertyName">the PascalCase reference property name</param>
        /// <param name="context">the write context</param>
        /// <returns>the references, as they are written</returns>
        private static List<Reference> QueryReferences(IEnumerable? targets, IAurigaElement owner, string propertyName, IXmiWriteContext context)
        {
            var current = targets?.OfType<IAurigaElement>().ToList() ?? new List<IAurigaElement>();

            return owner.MultiValueReferencePropertyIdentifiers.TryGetValue(propertyName, out var identifiers)
                ? MergeReferences(identifiers, current, owner, propertyName, context)
                : current.ConvertAll(element => new Reference(QueryIdentifier(element, context), element));
        }

        /// <summary>
        /// Determines the references to write for a list that was read from a file: the current targets, in
        /// their current order, with the references that never resolved in between. Such a reference stays
        /// behind the target it followed in the file.
        /// </summary>
        /// <param name="identifiers">the identifiers that were read</param>
        /// <param name="current">the current targets</param>
        /// <param name="owner">the element that owns the references</param>
        /// <param name="propertyName">the PascalCase reference property name</param>
        /// <param name="context">the write context</param>
        /// <returns>the references, as they are written</returns>
        private static List<Reference> MergeReferences(List<string> identifiers, List<IAurigaElement> current, IAurigaElement owner, string propertyName, IXmiWriteContext context)
        {
            var targets = QueryTargets(identifiers, current, owner, propertyName, context);

            if (IsUnchanged(identifiers, targets, current, owner, context))
            {
                return KeepReferences(identifiers, targets, owner, context);
            }

            var references = new List<Reference>();
            var currentTargets = new HashSet<IAurigaElement>(current);
            var identifierOf = new Dictionary<IAurigaElement, string>();
            var unresolvedAfter = new Dictionary<IAurigaElement, List<Reference>>();
            var unresolved = references;

            for (var index = 0; index < identifiers.Count; index++)
            {
                var target = targets[index];

                if (target == null)
                {
                    unresolved.Add(CreateUnresolvedReference(identifiers[index], owner, context));
                }
                else if (currentTargets.Contains(target) && !identifierOf.ContainsKey(target))
                {
                    identifierOf[target] = identifiers[index];
                    unresolved = new List<Reference>();
                    unresolvedAfter[target] = unresolved;
                }
            }

            foreach (var target in current)
            {
                references.Add(identifierOf.TryGetValue(target, out var identifier) && RefersTo(identifier, target, owner, context)
                    ? new Reference(identifier, target)
                    : new Reference(QueryIdentifier(target, context), target));

                if (unresolvedAfter.Remove(target, out var following))
                {
                    references.AddRange(following);
                }
            }

            return references;
        }

        /// <summary>
        /// Queries whether a list that was read from a file still has the targets it was read with, in the
        /// same order, and each identifier still refers to its target.
        /// </summary>
        /// <param name="identifiers">the identifiers that were read</param>
        /// <param name="targets">the element for each identifier, or <c>null</c> for one that never resolved</param>
        /// <param name="current">the current targets</param>
        /// <param name="owner">the element that owns the references</param>
        /// <param name="context">the write context</param>
        /// <returns><c>true</c> when the identifiers can be written as they were read</returns>
        private static bool IsUnchanged(List<string> identifiers, List<IAurigaElement?> targets, List<IAurigaElement> current, IAurigaElement owner, IXmiWriteContext context)
        {
            return targets.OfType<IAurigaElement>().Distinct().SequenceEqual(current)
                && identifiers.Zip(targets, (identifier, target) => target == null || RefersTo(identifier, target, owner, context)).All(isUnchanged => isUnchanged);
        }

        /// <summary>
        /// Creates the references for a list that is unchanged since it was read.
        /// </summary>
        /// <param name="identifiers">the identifiers that were read</param>
        /// <param name="targets">the element for each identifier, or <c>null</c> for one that never resolved</param>
        /// <param name="owner">the element that owns the references</param>
        /// <param name="context">the write context</param>
        /// <returns>the references, as they are written</returns>
        private static List<Reference> KeepReferences(List<string> identifiers, List<IAurigaElement?> targets, IAurigaElement owner, IXmiWriteContext context)
        {
            return identifiers.Zip(targets, (identifier, target) => target == null ? CreateUnresolvedReference(identifier, owner, context) : new Reference(identifier, target)).ToList();
        }

        /// <summary>
        /// Finds the element that each identifier of a list refers to: the one it resolved to when it was
        /// read or, when that is not known, the current target it matches.
        /// </summary>
        /// <param name="identifiers">the identifiers that were read</param>
        /// <param name="current">the current targets</param>
        /// <param name="owner">the element that owns the references</param>
        /// <param name="propertyName">the PascalCase reference property name</param>
        /// <param name="context">the write context</param>
        /// <returns>an element for each identifier, or <c>null</c> for one that never resolved</returns>
        private static List<IAurigaElement?> QueryTargets(List<string> identifiers, List<IAurigaElement> current, IAurigaElement owner, string propertyName, IXmiWriteContext context)
        {
            var resolved = new Dictionary<string, IAurigaElement>(StringComparer.Ordinal);
            foreach (var reference in owner.ResolvedReferences)
            {
                if (reference.PropertyName == propertyName)
                {
                    resolved[reference.Identifier] = reference.Target;
                }
            }

            return identifiers.ConvertAll(identifier => resolved.TryGetValue(identifier, out var target)
                ? target
                : current.Find(element => Matches(identifier, element, owner, context)));
        }

        /// <summary>
        /// Finds the element that the identifier of a single-valued reference resolved to when it was read.
        /// </summary>
        /// <param name="owner">the element that owns the reference</param>
        /// <param name="propertyName">the PascalCase reference property name</param>
        /// <param name="identifier">the identifier that was read</param>
        /// <returns>the element, or <c>null</c> when the reference never resolved</returns>
        private static IAurigaElement? QueryResolvedTarget(IAurigaElement owner, string propertyName, string identifier)
        {
            return owner.ResolvedReferences
                .FirstOrDefault(reference => reference.PropertyName == propertyName && reference.Identifier == identifier)?.Target;
        }

        /// <summary>
        /// Determines whether an identifier that never resolved stood for an element that was added in code: the
        /// element has the same identifier, and came from the document of the owner exactly when the identifier
        /// has no path.
        /// </summary>
        /// <param name="identifier">the identifier that was read</param>
        /// <param name="element">the element</param>
        /// <param name="owner">the element that owns the reference</param>
        /// <param name="context">the write context</param>
        /// <returns>true when the identifier stood for the element</returns>
        private static bool Matches(string identifier, IAurigaElement element, IAurigaElement owner, IXmiWriteContext context)
        {
            var (documentPath, id) = HrefReference.Parse(identifier);
            var elementDocument = element.OriginalDocument ?? QueryDocument(element, context);
            var ownerDocument = owner.OriginalDocument ?? context.DocumentName;

            return string.Equals(id, element.Id, StringComparison.Ordinal) && (documentPath.Length == 0) == (elementDocument == ownerDocument);
        }

        /// <summary>
        /// Determines whether an identifier that was read is still right for an element: the element has the
        /// same identifier, and is in this document exactly when the identifier has no path. A path is only
        /// right while both elements are in the document they were read from.
        /// </summary>
        /// <param name="identifier">the identifier that was read</param>
        /// <param name="element">the element</param>
        /// <param name="owner">the element that owns the reference</param>
        /// <param name="context">the write context</param>
        /// <returns>true when the identifier can be written for the element</returns>
        private static bool RefersTo(string identifier, IAurigaElement element, IAurigaElement owner, IXmiWriteContext context)
        {
            var (documentPath, id) = HrefReference.Parse(identifier);

            return string.Equals(id, element.Id, StringComparison.Ordinal)
                   && (documentPath.Length == 0) == IsSameDocument(element, context)
                   && (documentPath.Length == 0 || (!IsMovedToOtherDocument(element, context) && !IsMovedToOtherDocument(owner, context)));
        }

        /// <summary>
        /// Creates the reference to write for an identifier that never resolved. It is written as it was read,
        /// unless its owner was moved to another document: then its path has to start there.
        /// </summary>
        /// <param name="identifier">the identifier that was read</param>
        /// <param name="owner">the element that owns the reference</param>
        /// <param name="context">the write context</param>
        /// <returns>the reference</returns>
        private static Reference CreateUnresolvedReference(string identifier, IAurigaElement owner, IXmiWriteContext context)
        {
            var (documentPath, id) = HrefReference.Parse(identifier);

            // A path with a scheme, such as platform:/plugin/, does not depend on the document.
            if (!IsMovedToOtherDocument(owner, context) || documentPath.IndexOf(':') >= 0)
            {
                return new Reference(identifier, null);
            }

            var document = documentPath.Length == 0
                ? owner.OriginalDocument!
                : HrefReference.Canonicalize(owner.OriginalDocument, documentPath);

            return new Reference(QueryIdentifier(document, id, context), null, identifier);
        }

        /// <summary>
        /// Determines whether an element is in another document than the one it was read from.
        /// </summary>
        /// <param name="element">the element</param>
        /// <param name="context">the write context</param>
        /// <returns>true when it was moved; false for an element that was not read from a file</returns>
        private static bool IsMovedToOtherDocument(IAurigaElement element, IXmiWriteContext context)
        {
            return !string.IsNullOrEmpty(element.OriginalDocument) && element.OriginalDocument != QueryDocument(element, context);
        }

        private void WriteChild(XmlWriter xmlWriter, string roleName, IAurigaElement child, IAurigaElement owner, IXmiWriteContext context)
        {
            // A child without a document of its own is in that of its container, which is being written.
            if (string.IsNullOrEmpty(child.SourceDocument) || IsSameDocument(child, context))
            {
                // A contained element is written by a nested call, so the stack of the current thread limits
                // how deep a model can nest its elements.
                RuntimeHelpers.EnsureSufficientExecutionStack();

                this.Facade.WriteElement(xmlWriter, child, roleName, context);
            }
            else
            {
                this.WriteProxy(xmlWriter, roleName, new Reference(QueryIdentifier(child, context), child), owner, context);
            }
        }

        /// <summary>
        /// Writes a child element that stands for an element of another document, with its type and
        /// <c>href</c>.
        /// </summary>
        /// <param name="xmlWriter">the XML writer</param>
        /// <param name="name">the XML name of the feature</param>
        /// <param name="reference">the reference</param>
        /// <param name="owner">the element that owns the reference</param>
        /// <param name="context">the write context</param>
        private void WriteProxy(XmlWriter xmlWriter, string name, Reference reference, IAurigaElement owner, IXmiWriteContext context)
        {
            xmlWriter.WriteStartElement(name);

            var type = this.QueryType(reference, owner, context);
            if (type != null)
            {
                this.WriteType(xmlWriter, type);
            }

            xmlWriter.WriteAttributeString("href", reference.Href);
            xmlWriter.WriteEndElement();
        }

        /// <summary>
        /// Writes a type attribute. Capella serializes a type as xsi:type; the EMF-native Eclipse trees
        /// (Sirius, GMF, Ecore) use xmi:type. EMF treats the two as interchangeable on read.
        /// </summary>
        /// <param name="xmlWriter">the XML writer</param>
        /// <param name="type">the type, as <c>prefix:Name</c></param>
        private void WriteType(XmlWriter xmlWriter, string type)
        {
            if (this.IsEclipseHosted)
            {
                xmlWriter.WriteAttributeString("xmi", "type", XmiNamespace, type);
            }
            else
            {
                xmlWriter.WriteAttributeString("xsi", "type", XsiNamespace, type);
            }
        }

        /// <summary>
        /// Whether a reference is written as a child element: that is how the Eclipse-hosted trees refer to
        /// another document.
        /// </summary>
        /// <param name="reference">the reference</param>
        /// <returns>true when it is written as a child element, false when it is written as an attribute</returns>
        private bool IsWrittenAsElement(Reference reference)
        {
            return this.IsEclipseHosted && reference.IsToOtherDocument;
        }

        /// <summary>
        /// Formats a reference for an attribute: <c>#id</c>, or <c>type path#id</c> for another document.
        /// </summary>
        /// <param name="reference">the reference</param>
        /// <param name="owner">the element that owns the reference</param>
        /// <param name="context">the write context</param>
        /// <returns>the text of the reference</returns>
        private string FormatReference(Reference reference, IAurigaElement owner, IXmiWriteContext context)
        {
            var type = reference.IsToOtherDocument ? this.QueryType(reference, owner, context) : null;

            return type == null ? reference.Href : type + " " + reference.Href;
        }

        /// <summary>
        /// Determines the type of the target of a reference: that of the target itself or, when it is not
        /// loaded, the one that was read.
        /// </summary>
        /// <param name="reference">the reference</param>
        /// <param name="owner">the element that owns the reference</param>
        /// <param name="context">the write context</param>
        /// <returns>the type as <c>prefix:Name</c>, or <c>null</c> when it is not known</returns>
        private string? QueryType(Reference reference, IAurigaElement owner, IXmiWriteContext context)
        {
            var writer = reference.Target == null ? null : this.QueryWriter(reference.Target, context);
            if (writer != null)
            {
                return context.QueryPrefix(writer.NamespaceUri, writer.NamespacePrefix) + ":" + writer.TypeName;
            }

            return owner.ReferenceTypes.TryGetValue(reference.ReadIdentifier, out var type)
                ? context.QueryPrefix(KnownNamespaces.QueryWrittenUri(type.NamespaceUri), type.Prefix) + ":" + type.Name
                : null;
        }

        /// <summary>
        /// Finds the writer of an element. The facade of this writer only knows its own metamodel, and a
        /// diagram refers to elements of the Capella model, so the context, which knows both, comes first.
        /// </summary>
        /// <param name="element">the element</param>
        /// <param name="context">the write context</param>
        /// <returns>the writer, or <c>null</c> when there is none for the type of the element</returns>
        private IXmiElementWriter? QueryWriter(IAurigaElement element, IXmiWriteContext context)
        {
            return context.QueryWriter(element) ?? (this.Facade.CanWrite(element) ? this.Facade.ResolveWriter(element) : null);
        }

        private static bool IsSameDocument(IAurigaElement element, IXmiWriteContext context)
        {
            return QueryDocument(element, context) == context.DocumentName;
        }

        /// <summary>
        /// Determines the document an element is written to.
        /// </summary>
        /// <param name="element">the element</param>
        /// <param name="context">the write context</param>
        /// <returns>the name of the document</returns>
        private static string QueryDocument(IAurigaElement element, IXmiWriteContext context)
        {
            return element.QueryDocument() ?? context.MainDocument ?? context.DocumentName;
        }

        /// <summary>
        /// Determines the identifier that refers to an element from the document being written.
        /// </summary>
        /// <param name="target">the element</param>
        /// <param name="context">the write context</param>
        /// <returns><c>id</c>, or <c>path#id</c> for an element in another document</returns>
        private static string QueryIdentifier(IAurigaElement target, IXmiWriteContext context)
        {
            return QueryIdentifier(QueryDocument(target, context), target.Id ?? string.Empty, context);
        }

        /// <summary>
        /// Determines the identifier that refers to an element from the document being written.
        /// </summary>
        /// <param name="document">the document of the element</param>
        /// <param name="id">the identifier of the element</param>
        /// <param name="context">the write context</param>
        /// <returns><c>id</c>, or <c>path#id</c> for an element in another document</returns>
        private static string QueryIdentifier(string document, string id, IXmiWriteContext context)
        {
            if (document == context.DocumentName)
            {
                return id;
            }

            // A reader follows a relative path only inside the project, so a library is referred to by its name.
            var path = context.QueryLibraryPath(document)
                       ?? HrefReference.Relativize(context.DocumentName, document, context.MainDirectory);

            return path + "#" + id;
        }

        /// <summary>
        /// A reference to write.
        /// </summary>
        private readonly struct Reference
        {
            public Reference(string identifier, IAurigaElement? target, string? readIdentifier = null)
            {
                this.Identifier = identifier;
                this.Target = target;
                this.ReadIdentifier = readIdentifier ?? identifier;
            }

            /// <summary>
            /// Gets the identifier: <c>id</c>, or <c>path#id</c> for a target in another document.
            /// </summary>
            public string Identifier { get; }

            /// <summary>
            /// Gets the identifier as it was read, which differs when the owner was moved to another document.
            /// </summary>
            public string ReadIdentifier { get; }

            /// <summary>
            /// Gets the target, or <c>null</c> when it is not loaded.
            /// </summary>
            public IAurigaElement? Target { get; }

            /// <summary>
            /// Gets the reference as it is written: only an identifier without a path needs its '#' back.
            /// </summary>
            public string Href => this.Identifier.IndexOf('#') >= 0 ? this.Identifier : "#" + this.Identifier;

            /// <summary>
            /// Gets whether the target is in another document.
            /// </summary>
            public bool IsToOtherDocument => this.Identifier.IndexOf('#') > 0;
        }
    }
}
