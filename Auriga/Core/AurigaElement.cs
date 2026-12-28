// ------------------------------------------------------------------------------------------------
// <copyright file="AurigaElement.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Core
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    /// <summary>
    /// The hand-written base class of every generated concrete element, in any Auriga object model
    /// (Capella in <c>Auriga.Model</c>, Sirius/GMF in <c>Auriga.Diagram</c>). It provides the identity and
    /// container plumbing the generated object graph rests on (the analogue of EMF's <c>EObjectImpl</c>
    /// and uml4net's <c>XmiElement</c>). Generated classes are emitted as
    /// <c>partial class Foo : AurigaElement, IFoo</c>.
    /// </summary>
    public abstract class AurigaElement : IAurigaElement
    {
        /// <summary>
        /// The backing field of <see cref="Container"/>.
        /// </summary>
        private IAurigaElement? container;

        /// <summary>
        /// The backing field of <see cref="SourceDocument"/>.
        /// </summary>
        private string? sourceDocument;

        /// <summary>
        /// The first document the element was in, when <see cref="SourceDocument"/> changed since.
        /// </summary>
        private string? originalDocument;

        /// <summary>
        /// The backing field of <see cref="ResolvedReferences"/>, created on first use because many elements
        /// have no references.
        /// </summary>
        private List<ResolvedReference>? resolvedReferences;

        /// <summary>
        /// The backing field of <see cref="ReferenceTypes"/>, created on first use because most elements have
        /// no references to another document.
        /// </summary>
        private Dictionary<string, ReferenceType>? referenceTypes;

        /// <summary>
        /// The backing field of <see cref="ReferencePredecessors"/>, created on first use because only the
        /// elements that contain a fragment need it.
        /// </summary>
        private Dictionary<string, List<IAurigaElement?>>? referencePredecessors;

        /// <summary>
        /// The backing field of <see cref="ExplicitlyEmptyReferences"/>, created on first use because only
        /// some views of a diagram have one.
        /// </summary>
        private HashSet<string>? explicitlyEmptyReferences;

        /// <summary>
        /// Gets or sets the <c>xmi:id</c> of the element.
        /// </summary>
        public string? Id { get; set; }

        /// <summary>
        /// Gets or sets the element that contains this element, or <c>null</c> when this element is a root.
        /// An element that leaves its container also leaves the document of that container, with the elements it
        /// contains. An element that has a document of its own, such as the root of a fragment, keeps it.
        /// </summary>
        /// <exception cref="InvalidOperationException">
        /// the element is set as its own container, directly or through the elements it contains
        /// </exception>
        public IAurigaElement? Container
        {
            get => this.container;
            set
            {
                for (var ancestor = value; ancestor != null; ancestor = ancestor.Container)
                {
                    if (ReferenceEquals(ancestor, this))
                    {
                        throw new InvalidOperationException($"The element '{this.Id}' cannot be contained in itself, directly or through the elements it contains.");
                    }
                }

                if (this.container != null && !ReferenceEquals(this.container, value))
                {
                    this.LeaveDocument(this.container.QueryDocument());
                }

                this.container = value;
            }
        }

        /// <summary>
        /// Gets or sets the document that holds the element, relative to the model's main file — the main
        /// <c>.capella</c>/<c>.melodymodeller</c> or a <c>.capellafragment</c>. The reader sets it, and the
        /// writer writes the element to that file. <c>null</c> for an element that is in the document of its
        /// container, see <see cref="QueryDocument"/>: one that was created in memory, or that was removed from
        /// its container, which includes moving it. The root of a fragment keeps its own document then.
        /// </summary>
        public string? SourceDocument
        {
            get => this.sourceDocument;
            set
            {
                this.originalDocument ??= this.sourceDocument;
                this.sourceDocument = value;
            }
        }

        /// <summary>
        /// Gets the document the element was read from, also when it was moved to another one since. The
        /// identifiers of its references that were read are relative to this document. <c>null</c> for an
        /// element that was created in memory.
        /// </summary>
        public string? OriginalDocument => this.originalDocument ?? this.sourceDocument;

        /// <summary>
        /// Gets or sets the <c>xsi:type</c> the element was read from, verbatim (e.g.
        /// <c>org.polarsys.capella.core.data.capellacommon:AbstractStateRealization</c>), or <c>null</c>
        /// for a document root whose type is fixed by its element tag. Recorded by the reader as
        /// round-trip groundwork so a write can re-emit the exact declared type. (Type dispatch on read is
        /// done by the reader facade, not from this value.)
        /// </summary>
        public string? XsiType { get; set; }

        /// <summary>
        /// Gets or sets the XML namespace URI in scope when the element was read (e.g.
        /// <c>http://www.polarsys.org/capella/core/capellacommon/7.0.0</c>). <c>null</c> until set by the
        /// reader; round-trip groundwork alongside <see cref="XsiType"/>.
        /// </summary>
        public string? XmiNamespaceUri { get; set; }

        /// <summary>
        /// Gets the single-valued reference features whose targets are not yet resolved, keyed by the
        /// property name, with the referenced <c>xmi:id</c> as the value. Populated on the reader's
        /// first pass and resolved on the second.
        /// </summary>
        public IDictionary<string, string> SingleValueReferencePropertyIdentifiers { get; }
            = new Dictionary<string, string>();

        /// <summary>
        /// Gets the multi-valued reference features whose targets are not yet resolved, keyed by the
        /// property name, with the list of referenced <c>xmi:id</c>s as the value. Populated on the
        /// reader's first pass and resolved on the second.
        /// </summary>
        public IDictionary<string, List<string>> MultiValueReferencePropertyIdentifiers { get; }
            = new Dictionary<string, List<string>>();

        /// <summary>
        /// Gets the references of this element that resolved when it was read, with the element each of them
        /// resolved to. It is not updated when a property changes: that is how the writer tells a reference
        /// that was changed or removed from one that never resolved. Empty for an element created in memory.
        /// </summary>
        public IList<ResolvedReference> ResolvedReferences => this.resolvedReferences ??= new List<ResolvedReference>();

        /// <summary>
        /// Gets the types the file gives for the targets of references to other documents, by the identifier of
        /// the reference in <see cref="SingleValueReferencePropertyIdentifiers"/> or
        /// <see cref="MultiValueReferencePropertyIdentifiers"/>. The writer needs them for a target that is
        /// not loaded. Empty for an element created in memory.
        /// </summary>
        public IDictionary<string, ReferenceType> ReferenceTypes => this.referenceTypes ??= new Dictionary<string, ReferenceType>();

        /// <summary>
        /// Gets the names of the single-valued reference properties that are explicitly empty, which is not
        /// the same as not set for an unsettable reference. The only one is <c>Element</c> of a view in a
        /// diagram: Sirius expects it to be explicitly empty for a note, a text, the attachment of a note, and
        /// the views inside these. It has no effect while the property has a value, or has a reference that
        /// could not be resolved: that reference is written. Add the name of the property to create such a view.
        /// </summary>
        public ISet<string> ExplicitlyEmptyReferences => this.explicitlyEmptyReferences ??= new HashSet<string>();

        /// <summary>
        /// Gets, for each containment list that refers to elements of other documents, such as fragments, the
        /// element that comes before each of these references in the file, by the property name. An entry belongs
        /// to the identifier at the same index in <see cref="MultiValueReferencePropertyIdentifiers"/>; it is an
        /// element of the same document, or <c>null</c> when there is none before the reference. The reader needs
        /// them to keep the order of the list, and the writer for a reference that could not be resolved. Empty
        /// for an element created in memory.
        /// </summary>
        public IDictionary<string, List<IAurigaElement?>> ReferencePredecessors => this.referencePredecessors ??= new Dictionary<string, List<IAurigaElement?>>();

        /// <summary>
        /// Gets the child elements the reader could not interpret, as the verbatim XML it read, in
        /// document order. Populated when an element's type belongs to a package Auriga does not vendor —
        /// an add-on viewpoint, say — or is otherwise not part of the metamodel. The writer re-emits each
        /// one unchanged, so a read-write of a model Auriga only partly understands does not destroy the
        /// parts it does not model.
        /// </summary>
        public IList<string> UninterpretedContent { get; } = new List<string>();

        /// <summary>
        /// Gets the attributes the reader could not interpret, in document order. The counterpart of
        /// <see cref="UninterpretedContent"/> for attributes the metamodel does not declare; the writer
        /// re-emits each one after the modeled attributes.
        /// </summary>
        public IList<UninterpretedAttribute> UninterpretedAttributes { get; }
            = new List<UninterpretedAttribute>();

        /// <summary>
        /// Gets the document the element is in: its <see cref="SourceDocument"/> or, when it has none, that of
        /// the closest container that has one.
        /// </summary>
        /// <returns>the document, or <c>null</c> when neither the element nor its containers have one</returns>
        public string? QueryDocument()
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
        /// Gets the elements directly contained by this element (the analogue of EMF's <c>eContents()</c>).
        /// The base returns none; a generated class with containment features overrides this to yield them.
        /// </summary>
        /// <returns>the directly contained elements</returns>
        public virtual IEnumerable<IAurigaElement> QueryContainedElements()
        {
            yield break;
        }

        /// <summary>
        /// Gets every element in this element's containment subtree — all descendants, depth-first.
        /// </summary>
        /// <returns>the transitive containment closure of this element</returns>
        /// <exception cref="InvalidOperationException">an element turns out to be contained in itself</exception>
        public IEnumerable<IAurigaElement> QueryAllContainedElements()
        {
            // The path from this element to the current one is kept here instead of on the call stack, so the
            // depth of the model does not matter.
            var path = new Stack<(IAurigaElement Element, IEnumerator<IAurigaElement> Children)>();
            path.Push((this, this.QueryContainedElements().GetEnumerator()));

            try
            {
                while (path.Count > 0)
                {
                    var (parent, children) = path.Peek();

                    if (!children.MoveNext())
                    {
                        path.Pop();
                        children.Dispose();
                        continue;
                    }

                    var child = children.Current;

                    // The containers of an element never form a loop, so a loop has a child in it whose
                    // container is another element: one that was given a new container without being removed
                    // from the old one.
                    if (!ReferenceEquals(child.Container, parent) && path.Any(ancestor => ReferenceEquals(ancestor.Element, child)))
                    {
                        throw new InvalidOperationException($"The element '{child.Id}' is contained in itself, through the elements it contains.");
                    }

                    yield return child;

                    path.Push((child, child.QueryContainedElements().GetEnumerator()));
                }
            }
            finally
            {
                foreach (var (_, children) in path)
                {
                    children.Dispose();
                }
            }
        }

        /// <summary>
        /// Removes an element from the container that holds it, because it gets a new one.
        /// </summary>
        /// <param name="element">the element, which has a container</param>
        /// <param name="newContainer">the element that is going to contain it</param>
        /// <returns>
        /// true when it was removed; false when the container has no property or list with the element, so it is
        /// not known where to remove it from
        /// </returns>
        /// <exception cref="InvalidOperationException">
        /// <paramref name="element"/> is or contains <paramref name="newContainer"/>; it is not removed then
        /// </exception>
        internal static bool TryRelease(IAurigaElement element, IAurigaElement newContainer)
        {
            // This is checked before anything changes, so that the model is the same after the exception.
            for (IAurigaElement? ancestor = newContainer; ancestor != null; ancestor = ancestor.Container)
            {
                if (ReferenceEquals(ancestor, element))
                {
                    throw new InvalidOperationException($"The element '{element.Id}' cannot be contained in itself, directly or through the elements it contains.");
                }
            }

            return element.Container is AurigaElement container && container.ReleaseContainedElement(element);
        }

        /// <summary>
        /// Takes this element, and the elements it contains, out of the document of the container it leaves.
        /// Without a document they are in that of their next container. An element in another document is the
        /// root of a fragment: it stays there, with everything it contains.
        /// </summary>
        /// <param name="document">the document of the container, or <c>null</c> when it has none</param>
        private void LeaveDocument(string? document)
        {
            if (document == null)
            {
                return;
            }

            var pending = new Stack<IAurigaElement>();
            pending.Push(this);

            while (pending.Count > 0)
            {
                var element = pending.Pop();

                if (!string.IsNullOrEmpty(element.SourceDocument))
                {
                    if (!string.Equals(element.SourceDocument, document, StringComparison.Ordinal))
                    {
                        continue;
                    }

                    element.SourceDocument = null;
                }

                foreach (var child in element.QueryContainedElements().Where(child => ReferenceEquals(child.Container, element)))
                {
                    pending.Push(child);
                }
            }
        }

        /// <summary>
        /// Removes an element from the containment property or list of this element that holds it. The base has
        /// none; a generated class with containment features overrides this.
        /// </summary>
        /// <param name="element">the element to remove</param>
        /// <returns>true when it was found and removed</returns>
        internal virtual bool ReleaseContainedElement(IAurigaElement element)
        {
            return false;
        }

        /// <summary>
        /// Removes an element from a single-valued containment property, when that holds it.
        /// </summary>
        /// <typeparam name="T">the type of the property</typeparam>
        /// <param name="field">the backing field of the property</param>
        /// <param name="element">the element to remove</param>
        /// <returns>true when the property held it</returns>
        private protected static bool ReleaseFromProperty<T>(ref T? field, IAurigaElement element)
            where T : class, IAurigaElement
        {
            if (!ReferenceEquals(field, element))
            {
                return false;
            }

            field = null;
            element.Container = null;

            return true;
        }

        /// <summary>
        /// Removes an element from a containment list, when that holds it.
        /// </summary>
        /// <typeparam name="T">the type of the elements in the list</typeparam>
        /// <param name="list">the list, or <c>null</c> when it was never used</param>
        /// <param name="element">the element to remove</param>
        /// <returns>true when the list held it</returns>
        private protected static bool ReleaseFromList<T>(IContainerList<T>? list, IAurigaElement element)
            where T : class, IAurigaElement
        {
            return list != null && element is T item && list.Remove(item);
        }

        /// <summary>
        /// Sets a single-valued containment property: the new value is removed from the container it has and
        /// gets this element as its container, and the value it replaces no longer has one.
        /// </summary>
        /// <typeparam name="T">the type of the property</typeparam>
        /// <param name="field">the backing field of the property</param>
        /// <param name="value">the new value, or <c>null</c></param>
        /// <exception cref="InvalidOperationException">
        /// <paramref name="value"/> is or contains this element, or it has a container it cannot be removed
        /// from; the model is then unchanged
        /// </exception>
        private protected void SetContainedElement<T>(ref T? field, T? value)
            where T : class, IAurigaElement
        {
            if (value != null)
            {
                if (ReferenceEquals(field, value))
                {
                    // It stays where it is. Its container was set separately when it is not this element.
                    value.Container = this;
                    return;
                }

                if (value.Container != null && !TryRelease(value, this) && !ReferenceEquals(value.Container, this))
                {
                    throw new InvalidOperationException($"The item already belongs to another container: {value.Id}. Remove it from its current container before setting it here.");
                }

                value.Container = this;
            }

            var replaced = field;
            field = value;

            if (replaced != null && ReferenceEquals(replaced.Container, this))
            {
                replaced.Container = null;
            }
        }
    }
}
