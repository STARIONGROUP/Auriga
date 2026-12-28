// ------------------------------------------------------------------------------------------------
// <copyright file="IAurigaElement.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Core
{
    using System.Collections.Generic;

    /// <summary>
    /// The minimal contract implemented by every element in any Auriga object model (Capella in
    /// <c>Auriga.Model</c>, Sirius/GMF in <c>Auriga.Diagram</c>). The generated root interface of each metamodel
    /// extends this, so every model element carries an identity and a container back-pointer independently
    /// of the generated code.
    /// </summary>
    public interface IAurigaElement
    {
        /// <summary>
        /// Gets or sets the <c>xmi:id</c> of the element.
        /// </summary>
        string? Id { get; set; }

        /// <summary>
        /// Gets or sets the element that contains this element, or <c>null</c> when this element is a root.
        /// An element cannot be its own container, directly or through the elements it contains. The containment
        /// properties and lists keep it up to date: set or add the element there to move it. Setting the
        /// container itself does not change these.
        /// </summary>
        IAurigaElement? Container { get; set; }

        /// <summary>
        /// Gets or sets the document that holds the element, relative to the model's main file — the main
        /// <c>.capella</c>/<c>.melodymodeller</c> or a <c>.capellafragment</c>. The reader sets it, and the
        /// writer writes the element to that file. <c>null</c> for an element that is in the document of its
        /// container, see <see cref="QueryDocument"/>: one that was created in memory, or that was removed from
        /// its container, which includes moving it. The root of a fragment keeps its own document then.
        /// </summary>
        string? SourceDocument { get; set; }

        /// <summary>
        /// Gets the document the element was read from, also when it was moved to another one since. The
        /// identifiers of its references that were read are relative to this document. <c>null</c> for an
        /// element that was created in memory.
        /// </summary>
        string? OriginalDocument => this.SourceDocument;

        /// <summary>
        /// Gets or sets the <c>xsi:type</c> the element was read from, verbatim (e.g.
        /// <c>org.polarsys.capella.core.data.capellacommon:AbstractStateRealization</c>), or <c>null</c>
        /// for a document root whose type is fixed by its element tag. Recorded by the reader as
        /// round-trip groundwork so a write can re-emit the exact declared type. (Type dispatch on read is
        /// done by the reader facade, not from this value.)
        /// </summary>
        string? XsiType { get; set; }

        /// <summary>
        /// Gets or sets the XML namespace URI in scope when the element was read (e.g.
        /// <c>http://www.polarsys.org/capella/core/capellacommon/7.0.0</c>). <c>null</c> until set by the
        /// reader; round-trip groundwork alongside <see cref="XsiType"/>.
        /// </summary>
        string? XmiNamespaceUri { get; set; }

        /// <summary>
        /// Gets the single-valued reference features whose targets are not yet resolved, keyed by the
        /// property name, with the referenced <c>xmi:id</c> as the value. The XMI reader records
        /// cross-references here on the first pass and resolves them to object references on the second
        /// pass, once every element has been instantiated (the uml4net two-pass pattern).
        /// </summary>
        IDictionary<string, string> SingleValueReferencePropertyIdentifiers { get; }

        /// <summary>
        /// Gets the multi-valued reference features whose targets are not yet resolved, keyed by the
        /// property name, with the list of referenced <c>xmi:id</c>s as the value. Populated on the
        /// reader's first pass and resolved on the second.
        /// </summary>
        IDictionary<string, List<string>> MultiValueReferencePropertyIdentifiers { get; }

        /// <summary>
        /// Gets the references of this element that resolved when it was read, with the element each of them
        /// resolved to. It is not updated when a property changes: that is how the writer tells a reference
        /// that was changed or removed from one that never resolved. Empty for an element created in memory.
        /// </summary>
        IList<ResolvedReference> ResolvedReferences { get; }

        /// <summary>
        /// Gets the types the file gives for the targets of references to other documents, by the identifier of
        /// the reference in <see cref="SingleValueReferencePropertyIdentifiers"/> or
        /// <see cref="MultiValueReferencePropertyIdentifiers"/>. The writer needs them for a target that is
        /// not loaded. Empty for an element created in memory.
        /// </summary>
        IDictionary<string, ReferenceType> ReferenceTypes { get; }

        /// <summary>
        /// Gets the names of the single-valued reference properties that are explicitly empty, which is not
        /// the same as not set for an unsettable reference. The only one is <c>Element</c> of a view in a
        /// diagram: Sirius expects it to be explicitly empty for a note, a text, the attachment of a note, and
        /// the views inside these. It has no effect while the property has a value, or has a reference that
        /// could not be resolved: that reference is written. Add the name of the property to create such a view.
        /// </summary>
        ISet<string> ExplicitlyEmptyReferences { get; }

        /// <summary>
        /// Gets, for each containment list that refers to elements of other documents, such as fragments, the
        /// element that comes before each of these references in the file, by the property name. An entry belongs
        /// to the identifier at the same index in <see cref="MultiValueReferencePropertyIdentifiers"/>; it is an
        /// element of the same document, or <c>null</c> when there is none before the reference. The reader needs
        /// them to keep the order of the list, and the writer for a reference that could not be resolved. Empty
        /// for an element created in memory.
        /// </summary>
        IDictionary<string, List<IAurigaElement?>> ReferencePredecessors { get; }

        /// <summary>
        /// Gets the child elements the reader could not interpret, as the verbatim XML it read, in
        /// document order. Populated when an element's type belongs to a package Auriga does not vendor —
        /// an add-on viewpoint, say — or is otherwise not part of the metamodel. The writer re-emits each
        /// one unchanged, so a read-write of a model Auriga only partly understands does not destroy the
        /// parts it does not model.
        /// </summary>
        IList<string> UninterpretedContent { get; }

        /// <summary>
        /// Gets the attributes the reader could not interpret, in document order. The counterpart of
        /// <see cref="UninterpretedContent"/> for attributes the metamodel does not declare; the writer
        /// re-emits each one after the modeled attributes.
        /// </summary>
        IList<UninterpretedAttribute> UninterpretedAttributes { get; }

        /// <summary>
        /// Gets the document the element is in: its <see cref="SourceDocument"/> or, when it has none, that of
        /// the closest container that has one.
        /// </summary>
        /// <returns>the document, or <c>null</c> when neither the element nor its containers have one</returns>
        string? QueryDocument()
        {
            for (IAurigaElement? current = this; current != null; current = current.Container)
            {
                if (!string.IsNullOrEmpty(current.SourceDocument))
                {
                    return current.SourceDocument;
                }
            }

            return null;
        }

        /// <summary>
        /// Gets the elements directly contained by this element (the analogue of EMF's <c>eContents()</c>) —
        /// the values of its containment features. The reader and the containment collections keep these
        /// consistent with each element's <see cref="Container"/>.
        /// </summary>
        /// <returns>the directly contained elements</returns>
        IEnumerable<IAurigaElement> QueryContainedElements();

        /// <summary>
        /// Gets every element in this element's containment subtree — all descendants, depth-first — so a
        /// loaded model can be queried with LINQ, e.g. <c>project.QueryAllContainedElements().OfType&lt;…&gt;()</c>.
        /// </summary>
        /// <returns>the transitive containment closure of this element</returns>
        IEnumerable<IAurigaElement> QueryAllContainedElements();
    }
}
