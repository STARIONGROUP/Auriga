// ------------------------------------------------------------------------------------------------
// <copyright file="IXmiReaderFacade.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Xmi.Core.Readers
{
    using System.Threading;
    using System.Threading.Tasks;
    using System.Xml;

    using Auriga.Core;

    /// <summary>
    /// Resolves the concrete <see cref="IXmiElementReader{T}"/> for the element at the cursor of an
    /// <see cref="XmlReader"/> and reads it. The type is taken from the element's <c>xsi:type</c>
    /// attribute (namespace-prefixed) unless an explicit package-qualified type key is supplied — as it
    /// is for the document root, whose type is its own element name. This is the code-generated
    /// registry that maps <c>package:TypeName</c> to a reader, the analogue of uml4net's
    /// <c>XmiElementReaderFacade</c>.
    /// </summary>
    public interface IXmiReaderFacade
    {
        /// <summary>
        /// Registers a document-level <c>xmlns</c> prefix-to-URI binding so an <c>xsi:type</c> prefix can
        /// be resolved for every element of the document, whatever reader the element is read with.
        /// </summary>
        /// <param name="prefix">the namespace prefix</param>
        /// <param name="namespaceUri">the namespace URI it is bound to</param>
        void RegisterNamespace(string prefix, string namespaceUri);

        /// <summary>
        /// Whether a reader is registered for the supplied package-qualified type key
        /// (<c>package:TypeName</c>) — used by a composite facade to route a type key to the metamodel
        /// facade that owns it.
        /// </summary>
        /// <param name="typeKey">the package-qualified type key (<c>package:TypeName</c>)</param>
        /// <returns>true when this facade can read the type</returns>
        bool CanRead(string typeKey);

        /// <summary>
        /// Resolves the package-qualified type key (<c>package:TypeName</c>) of the element at the cursor
        /// from its <c>xsi:type</c> / <c>xmi:type</c> attribute, mapping the attribute's prefix to a
        /// namespace URI (via the registered document namespaces, falling back to
        /// <see cref="XmlReader.LookupNamespace"/>) and that URI to its Ecore package.
        /// </summary>
        /// <param name="xmlReader">the reader positioned on the element</param>
        /// <returns>the package-qualified type key</returns>
        string ResolveTypeKey(XmlReader xmlReader);

        /// <summary>
        /// Reads the element at the cursor of <paramref name="xmlReader"/> into a typed
        /// <see cref="IAurigaElement"/>, recursing into contained elements.
        /// </summary>
        /// <param name="xmlReader">the reader positioned on the element to read</param>
        /// <param name="documentName">the document being read, relative to the model's main file; recorded
        /// as the element's source and used to build its document-scoped cache key</param>
        /// <param name="namespaceUri">the namespace URI in scope for the document being read</param>
        /// <param name="explicitTypeKey">
        /// the package-qualified type key (<c>package:TypeName</c>) to use instead of the element's
        /// <c>xsi:type</c>, or <c>null</c> to resolve the type from <c>xsi:type</c>
        /// </param>
        /// <returns>the instantiated, populated element</returns>
        IAurigaElement QueryElement(XmlReader xmlReader, string documentName, string namespaceUri, string? explicitTypeKey = null);

        /// <summary>
        /// Reads the element at the cursor of <paramref name="xmlReader"/> as <see cref="QueryElement"/>
        /// does, asynchronously. An implementation that does not have this method reads synchronously.
        /// </summary>
        /// <param name="xmlReader">the reader positioned on the element to read, created with
        /// <see cref="XmlReaderSettings.Async"/></param>
        /// <param name="documentName">the document being read, relative to the model's main file; recorded
        /// as the element's source and used to build its document-scoped cache key</param>
        /// <param name="namespaceUri">the namespace URI in scope for the document being read</param>
        /// <param name="explicitTypeKey">
        /// the package-qualified type key (<c>package:TypeName</c>) to use instead of the element's
        /// <c>xsi:type</c>, or <c>null</c> to resolve the type from <c>xsi:type</c>
        /// </param>
        /// <param name="cancellationToken">the token that cancels the read</param>
        /// <returns>a task that completes with the instantiated, populated element</returns>
        Task<IAurigaElement> QueryElementAsync(XmlReader xmlReader, string documentName, string namespaceUri, string? explicitTypeKey = null, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            return Task.FromResult(this.QueryElement(xmlReader, documentName, namespaceUri, explicitTypeKey));
        }
    }
}
