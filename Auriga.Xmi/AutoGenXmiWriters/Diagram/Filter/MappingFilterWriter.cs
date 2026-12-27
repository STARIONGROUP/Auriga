// ------------------------------------------------------------------------------------------------
// <copyright file="MappingFilterWriter.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------

namespace Auriga.Xmi.Diagram.AutoGenXmiWriters.Diagram.Description.Filter
{
    using System.Xml;

    using Auriga.Xmi.Core.Writers;

    using Microsoft.Extensions.Logging;

    /// <summary>
    /// The generated XMI writer that serializes an <c>MappingFilter</c> back to its XMI
    /// representation. Contained elements are written recursively through the facade; cross-references are
    /// written as <c>#id</c> (or cross-document <c>href</c>) attributes.
    /// </summary>
    public class MappingFilterWriter : XmiElementWriter<Auriga.Diagram.Diagram.Description.Filter.IMappingFilter>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MappingFilterWriter"/> class.
        /// </summary>
        /// <param name="facade">the writer facade used to write contained elements</param>
        /// <param name="loggerFactory">the logger factory, or <c>null</c> to disable logging</param>
        public MappingFilterWriter(IXmiElementWriterFacade facade, ILoggerFactory? loggerFactory)
            : base(facade, loggerFactory)
        {
        }

        /// <summary>
        /// Gets the Capella <c>xmlns</c> prefix (<c>filter</c>) of the package that
        /// declares <c>MappingFilter</c>.
        /// </summary>
        public override string NamespacePrefix => "filter";

        /// <summary>
        /// Gets the unqualified XMI type name (<c>MappingFilter</c>) written in the element's
        /// <c>xsi:type</c>.
        /// </summary>
        public override string TypeName => "MappingFilter";

        /// <summary>
        /// Gets the namespace URI (<c>http://www.eclipse.org/sirius/diagram/description/filter/1.1.0</c>) of the package that declares
        /// <c>MappingFilter</c>.
        /// </summary>
        public override string NamespaceUri => "http://www.eclipse.org/sirius/diagram/description/filter/1.1.0";

        /// <summary>
        /// Writes the <c>id</c>, attributes and contained children of an <c>MappingFilter</c>.
        /// </summary>
        /// <param name="xmlWriter">the XML writer</param>
        /// <param name="poco">the element whose body to write</param>
        /// <param name="context">the write context</param>
        protected override void WriteBody(XmlWriter xmlWriter, Auriga.Diagram.Diagram.Description.Filter.IMappingFilter poco, IXmiWriteContext context)
        {
            WriteId(xmlWriter, poco);
            WriteEnumAttribute<Auriga.Diagram.Diagram.Description.Filter.FilterKind>(xmlWriter, "filterKind", poco.FilterKind, Auriga.Extensions.FilterKindProvider.ToLiteralString, Auriga.Diagram.Diagram.Description.Filter.FilterKind.HIDE);
            this.WriteReferenceListAttribute(xmlWriter, "mappings", poco.Mappings, poco, "Mappings", context);
            WriteStringAttribute(xmlWriter, "semanticConditionExpression", poco.SemanticConditionExpression);
            WriteStringAttribute(xmlWriter, "viewConditionExpression", poco.ViewConditionExpression);

            // Attributes must all be written before any child element, so the uninterpreted ones the
            // reader retained are emitted here rather than alongside the uninterpreted children.
            WriteUninterpretedAttributes(xmlWriter, poco);
            this.WriteReferenceListElements(xmlWriter, "mappings", poco.Mappings, poco, "Mappings", context);
            WriteUninterpretedContent(xmlWriter, poco);
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
