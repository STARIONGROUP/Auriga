// ------------------------------------------------------------------------------------------------
// <copyright file="ShapeWriter.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------

namespace Auriga.Xmi.Diagram.AutoGenXmiWriters.Notation
{
    using System.Xml;

    using Auriga.Xmi.Core.Writers;

    using Microsoft.Extensions.Logging;

    /// <summary>
    /// The generated XMI writer that serializes an <c>Shape</c> back to its XMI
    /// representation. Contained elements are written recursively through the facade; cross-references are
    /// written as <c>#id</c> (or cross-document <c>href</c>) attributes.
    /// </summary>
    public class ShapeWriter : XmiElementWriter<Auriga.Diagram.Notation.IShape>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ShapeWriter"/> class.
        /// </summary>
        /// <param name="facade">the writer facade used to write contained elements</param>
        /// <param name="loggerFactory">the logger factory, or <c>null</c> to disable logging</param>
        public ShapeWriter(IXmiElementWriterFacade facade, ILoggerFactory? loggerFactory)
            : base(facade, loggerFactory)
        {
        }

        /// <summary>
        /// Gets the Capella <c>xmlns</c> prefix (<c>notation</c>) of the package that
        /// declares <c>Shape</c>.
        /// </summary>
        public override string NamespacePrefix => "notation";

        /// <summary>
        /// Gets the unqualified XMI type name (<c>Shape</c>) written in the element's
        /// <c>xsi:type</c>.
        /// </summary>
        public override string TypeName => "Shape";

        /// <summary>
        /// Gets the namespace URI (<c>http://www.eclipse.org/gmf/runtime/1.0.3/notation</c>) of the package that declares
        /// <c>Shape</c>.
        /// </summary>
        public override string NamespaceUri => "http://www.eclipse.org/gmf/runtime/1.0.3/notation";

        /// <summary>
        /// Writes the <c>id</c>, attributes and contained children of an <c>Shape</c>.
        /// </summary>
        /// <param name="xmlWriter">the XML writer</param>
        /// <param name="poco">the element whose body to write</param>
        /// <param name="context">the write context</param>
        protected override void WriteBody(XmlWriter xmlWriter, Auriga.Diagram.Notation.IShape poco, IXmiWriteContext context)
        {
            WriteId(xmlWriter, poco);
            WriteBooleanAttribute(xmlWriter, "bold", poco.Bold, false);
            WriteStringAttribute(xmlWriter, "description", poco.Description, "");
            this.WriteReferenceAttribute(xmlWriter, "element", poco.Element as Auriga.Core.IAurigaElement, poco, "Element", context);
            WriteIntegerAttribute(xmlWriter, "fillColor", poco.FillColor, 16777215);
            WriteIntegerAttribute(xmlWriter, "fontColor", poco.FontColor, 0);
            WriteIntegerAttribute(xmlWriter, "fontHeight", poco.FontHeight, 9);
            WriteStringAttribute(xmlWriter, "fontName", poco.FontName, "Tahoma");
            WriteStringAttribute(xmlWriter, "gradient", poco.Gradient);
            WriteBooleanAttribute(xmlWriter, "italic", poco.Italic, false);
            WriteIntegerAttribute(xmlWriter, "lineColor", poco.LineColor, 11579568);
            WriteIntegerAttribute(xmlWriter, "lineWidth", poco.LineWidth, -1);
            WriteIntegerAttribute(xmlWriter, "roundedBendpointsRadius", poco.RoundedBendpointsRadius, 0);
            WriteBooleanAttribute(xmlWriter, "strikeThrough", poco.StrikeThrough, false);
            WriteIntegerAttribute(xmlWriter, "transparency", poco.Transparency, -1);
            WriteStringAttribute(xmlWriter, "type", poco.Type, "");
            WriteBooleanAttribute(xmlWriter, "underline", poco.Underline, false);
            WriteBooleanAttribute(xmlWriter, "visible", poco.Visible, true);

            // Attributes must all be written before any child element, so the uninterpreted ones the
            // reader retained are emitted here rather than alongside the uninterpreted children.
            WriteUninterpretedAttributes(xmlWriter, poco);
            this.WriteUnsettableReferenceElement(xmlWriter, "element", poco.Element as Auriga.Core.IAurigaElement, poco, "Element", context);
            this.WriteContainedElement(xmlWriter, "layoutConstraint", poco.LayoutConstraint, poco, "LayoutConstraint", context);
            this.WriteContainedElements(xmlWriter, "children", poco.PersistedChildren, poco, "PersistedChildren", context);
            this.WriteContainedElements(xmlWriter, "styles", poco.Styles, poco, "Styles", context);
            WriteUninterpretedContent(xmlWriter, poco);
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
