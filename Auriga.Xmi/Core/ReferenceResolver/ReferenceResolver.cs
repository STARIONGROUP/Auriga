// ------------------------------------------------------------------------------------------------
// <copyright file="ReferenceResolver.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Xmi.Core.ReferenceResolver
{
    using Auriga.Core;
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Linq;
    using System.Reflection;

    using Auriga.Xmi.Core.Cache;

    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Logging.Abstractions;

    /// <summary>
    /// The default <see cref="IReferenceResolver"/>. It walks the cache and, for every element, assigns
    /// each collected single-valued reference to its property and appends each collected multi-valued
    /// reference to its collection property, resolving the <c>#id</c>s against the cache. References that
    /// cannot be resolved (unknown id, missing property, or an incompatible target type) are logged and
    /// skipped so a single dangling reference does not abort the load.
    /// </summary>
    public sealed class ReferenceResolver : IReferenceResolver
    {
        /// <summary>
        /// The binding flags used to look up a reference property by its (PascalCase) name — public
        /// instance properties, matched case-insensitively.
        /// </summary>
        private const BindingFlags PropertyBindingFlags = BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase;

        /// <summary>
        /// The logger used to report references that cannot be resolved.
        /// </summary>
        private readonly ILogger<ReferenceResolver> logger;

        /// <summary>
        /// The workspace registry that maps a <c>platform:/resource</c> library href to the canonical name
        /// of the loaded library document, so the reference keys against the co-loaded library element.
        /// </summary>
        private readonly WorkspaceProjectRegistry workspaceRegistry;

        /// <summary>
        /// Initializes a new instance of the <see cref="ReferenceResolver"/> class.
        /// </summary>
        /// <param name="workspaceRegistry">the registry resolving <c>platform:/resource</c> library hrefs</param>
        /// <param name="loggerFactory">the logger factory, or <c>null</c> to disable logging</param>
        public ReferenceResolver(WorkspaceProjectRegistry workspaceRegistry, ILoggerFactory? loggerFactory = null)
        {
            this.workspaceRegistry = workspaceRegistry ?? throw new ArgumentNullException(nameof(workspaceRegistry));
            this.logger = (loggerFactory ?? NullLoggerFactory.Instance).CreateLogger<ReferenceResolver>();
        }

        /// <summary>
        /// Resolves every deferred single- and multi-valued reference of every element in the cache,
        /// returning the references that could not be resolved (dangling references) so the caller can
        /// report them without the load being aborted by the first one.
        /// </summary>
        /// <param name="cache">the cache holding all instantiated elements</param>
        /// <returns>the dangling references; empty when every reference resolved</returns>
        public IReadOnlyList<UnresolvedReference> Resolve(IXmiElementCache cache)
        {
            if (cache == null)
            {
                throw new ArgumentNullException(nameof(cache));
            }

            var unresolved = new List<UnresolvedReference>();

            foreach (var element in cache.Values)
            {
                this.ResolveSingleValued(cache, element, unresolved);
                this.ResolveMultiValued(cache, element, unresolved);
            }

            return unresolved;
        }

        /// <summary>
        /// Assigns each single-valued reference collected on the supplied element to its property,
        /// resolving the <c>#id</c> against the cache. A reference whose id is unknown, whose property is
        /// missing or read-only, or whose target is not assignable to the property, is logged and skipped.
        /// </summary>
        /// <param name="cache">the cache holding all instantiated elements</param>
        /// <param name="element">the element whose single-valued references are resolved</param>
        /// <param name="unresolved">the collection to which dangling references are appended</param>
        private void ResolveSingleValued(IXmiElementCache cache, IAurigaElement element, ICollection<UnresolvedReference> unresolved)
        {
            foreach (var pair in element.SingleValueReferencePropertyIdentifiers)
            {
                if (!cache.TryGetValue(this.ResolveKey(element, pair.Value), out var target) || target == null)
                {
                    this.logger.LogWarning("Unresolved reference {Property}={Id} on {Type}", pair.Key, pair.Value, element.GetType().Name);
                    unresolved.Add(new UnresolvedReference(element.Id ?? string.Empty, element.GetType().Name, pair.Key, pair.Value));
                    continue;
                }

                var property = element.GetType().GetProperty(pair.Key, PropertyBindingFlags);
                if (property == null || !property.CanWrite)
                {
                    this.logger.LogWarning("No writable property {Property} on {Type}", pair.Key, element.GetType().Name);
                    continue;
                }

                if (!property.PropertyType.IsInstanceOfType(target))
                {
                    this.logger.LogWarning("Reference {Property} target {TargetType} is not assignable to {PropertyType}", pair.Key, target.GetType().Name, property.PropertyType.Name);
                    continue;
                }

                var previousContainer = target.Container;
                var isCurrentValue = ReferenceEquals(previousContainer, element) && ReferenceEquals(property.GetValue(element), target);

                try
                {
                    property.SetValue(element, target);
                }
                catch (TargetInvocationException exception) when (exception.InnerException is InvalidOperationException containmentException)
                {
                    throw CreateInvalidContainmentException(element, pair.Key, target, containmentException);
                }

                if (!isCurrentValue && IsMoved(element, property, target, previousContainer))
                {
                    var innerException = new InvalidOperationException($"The item already belongs to another container or property: {target.Id}.");

                    throw CreateInvalidContainmentException(element, pair.Key, target, innerException);
                }

                element.ResolvedReferences.Add(new ResolvedReference(pair.Key, pair.Value, target));
            }
        }

        /// <summary>
        /// Appends each multi-valued reference collected on the supplied element to its collection
        /// property, resolving every <c>#id</c> against the cache. A reference whose property is missing
        /// or not an addable collection, whose id is unknown, or whose target is not assignable to the
        /// collection's element type, is logged and skipped.
        /// </summary>
        /// <param name="cache">the cache holding all instantiated elements</param>
        /// <param name="element">the element whose multi-valued references are resolved</param>
        /// <param name="unresolved">the collection to which dangling references are appended</param>
        private void ResolveMultiValued(IXmiElementCache cache, IAurigaElement element, ICollection<UnresolvedReference> unresolved)
        {
            foreach (var pair in element.MultiValueReferencePropertyIdentifiers)
            {
                var property = element.GetType().GetProperty(pair.Key, PropertyBindingFlags);
                if (property == null)
                {
                    this.logger.LogWarning("No property {Property} on {Type}", pair.Key, element.GetType().Name);
                    continue;
                }

                if (property.GetValue(element) is not IList collection)
                {
                    this.logger.LogWarning("Property {Property} on {Type} is not an addable collection", pair.Key, element.GetType().Name);
                    continue;
                }

                var elementType = property.PropertyType.IsGenericType
                    ? property.PropertyType.GetGenericArguments()[0]
                    : typeof(object);

                this.AppendReferences(cache, element, pair, collection, elementType, unresolved);
            }
        }

        /// <summary>
        /// Resolves every <c>#id</c> of one multi-valued reference against the cache and adds the targets
        /// to the property's collection: in a containment list at the place the reference has in the file,
        /// otherwise at the end. A reference whose id is unknown, or whose target is not assignable
        /// to the collection's element type, is logged and skipped.
        /// </summary>
        /// <param name="cache">the cache holding all instantiated elements</param>
        /// <param name="element">the element that owns the reference</param>
        /// <param name="reference">the property name paired with its collected <c>#id</c> tokens</param>
        /// <param name="collection">the collection property the targets are appended to</param>
        /// <param name="elementType">the collection's element type, which a target must be assignable to</param>
        /// <param name="unresolved">the collection to which dangling references are appended</param>
        private void AppendReferences(
            IXmiElementCache cache,
            IAurigaElement element,
            KeyValuePair<string, List<string>> reference,
            IList collection,
            Type elementType,
            ICollection<UnresolvedReference> unresolved)
        {
            var predecessors = QueryPredecessors(element, reference);
            IAurigaElement? lastInserted = null;

            for (var index = 0; index < reference.Value.Count; index++)
            {
                var identifier = reference.Value[index];

                // References with the same predecessor follow each other.
                if (predecessors != null && index > 0 && !ReferenceEquals(predecessors[index], predecessors[index - 1]))
                {
                    lastInserted = null;
                }

                if (!cache.TryGetValue(this.ResolveKey(element, identifier), out var target) || target == null)
                {
                    this.logger.LogWarning("Unresolved reference {Property}={Id} on {Type}", reference.Key, identifier, element.GetType().Name);
                    unresolved.Add(new UnresolvedReference(element.Id ?? string.Empty, element.GetType().Name, reference.Key, identifier));
                    continue;
                }

                if (!elementType.IsInstanceOfType(target))
                {
                    this.logger.LogWarning("Reference {Property} target {TargetType} is not assignable to {ElementType}", reference.Key, target.GetType().Name, elementType.Name);
                    continue;
                }

                // A containment collection is a ContainerList whose Add re-parents the target and rejects
                // duplicates; skip a target already present so a repeated href does not trip that guard.
                if (!collection.Contains(target))
                {
                    InsertTarget(element, reference.Key, collection, QueryPosition(collection, predecessors, index, lastInserted), target);
                    lastInserted = target;
                }

                element.ResolvedReferences.Add(new ResolvedReference(reference.Key, identifier, target));
            }
        }

        /// <summary>
        /// Gets the element that comes before each reference of a containment list in the file.
        /// </summary>
        /// <param name="element">the element that owns the reference</param>
        /// <param name="reference">the property name paired with its collected <c>#id</c> tokens</param>
        /// <returns>an entry for each token, or <c>null</c> when the places of the references are not known</returns>
        private static List<IAurigaElement?>? QueryPredecessors(IAurigaElement element, KeyValuePair<string, List<string>> reference)
        {
            return element.ReferencePredecessors.TryGetValue(reference.Key, out var predecessors) && predecessors.Count == reference.Value.Count
                ? predecessors
                : null;
        }

        /// <summary>
        /// Determines the index at which the target of a reference is inserted.
        /// </summary>
        /// <param name="collection">the collection of the reference property</param>
        /// <param name="predecessors">the element before each reference, or <c>null</c> when that is not known</param>
        /// <param name="index">the index of the reference</param>
        /// <param name="lastInserted">the last target that was inserted behind the same predecessor, if any</param>
        /// <returns>the index behind the element before it, or at the end when that is not known</returns>
        private static int QueryPosition(IList collection, List<IAurigaElement?>? predecessors, int index, IAurigaElement? lastInserted)
        {
            // Without an element before it, IndexOf gives -1, and the target is the first.
            return predecessors == null ? collection.Count : collection.IndexOf(lastInserted ?? predecessors[index]) + 1;
        }

        /// <summary>
        /// Inserts the target of a reference in the property's collection.
        /// </summary>
        /// <param name="element">the element that owns the reference</param>
        /// <param name="propertyName">the reference property</param>
        /// <param name="collection">the collection of that property</param>
        /// <param name="position">the index at which the target is inserted</param>
        /// <param name="target">the target</param>
        /// <exception cref="InvalidModelException">thrown when the element cannot contain the target</exception>
        private static void InsertTarget(IAurigaElement element, string propertyName, IList collection, int position, IAurigaElement target)
        {
            try
            {
                // A containment list moves an element that is somewhere else already, but a file can only
                // contain it in one place.
                if (target.Container != null && IsContainmentList(collection))
                {
                    throw new InvalidOperationException($"The item already belongs to another container: {target.Id}.");
                }

                collection.Insert(position, target);
            }
            catch (InvalidOperationException exception)
            {
                throw CreateInvalidContainmentException(element, propertyName, target, exception);
            }
        }

        private static bool IsContainmentList(IList collection)
        {
            var type = collection.GetType();

            return type.IsGenericType && type.GetGenericTypeDefinition() == typeof(ContainerList<>);
        }

        /// <summary>
        /// Determines whether setting a single-valued property to an element moved that element away from
        /// another place in the model. Then the file contains it in two places.
        /// </summary>
        /// <param name="element">the element whose property is set</param>
        /// <param name="property">the property</param>
        /// <param name="target">the element the property is set to</param>
        /// <param name="previousContainer">the container of <paramref name="target"/> before that</param>
        /// <returns>true when <paramref name="target"/> was moved</returns>
        private static bool IsMoved(IAurigaElement element, PropertyInfo property, IAurigaElement target, IAurigaElement? previousContainer)
        {
            if (previousContainer == null)
            {
                return false;
            }

            if (!ReferenceEquals(previousContainer, target.Container))
            {
                return true;
            }

            if (!ReferenceEquals(previousContainer, element))
            {
                return false;
            }

            // The element was moved between two properties of its container, or the property just refers to it.
            // Only a containment property takes the container away when it is cleared.
            property.SetValue(element, null);
            var isContainment = target.Container == null;
            property.SetValue(element, target);

            return isContainment;
        }

        /// <summary>
        /// Creates the exception for an element that refers, as its content, to an element it cannot contain.
        /// </summary>
        /// <param name="element">the element that refers to its content</param>
        /// <param name="propertyName">the containment property</param>
        /// <param name="target">the element that cannot be contained</param>
        /// <param name="innerException">the exception that tells which rule is broken</param>
        /// <returns>the exception to throw</returns>
        private static InvalidModelException CreateInvalidContainmentException(IAurigaElement element, string propertyName, IAurigaElement target, InvalidOperationException innerException)
        {
            var message = $"The {element.GetType().Name} '{element.Id}' in the document '{element.SourceDocument}' cannot contain the {target.GetType().Name} '{target.Id}' as {propertyName}. {innerException.Message}";

            return new InvalidModelException(message, element.SourceDocument, element.Id, innerException);
        }

        /// <summary>
        /// Builds the document-scoped cache key (<c>documentName#id</c>) for a collected reference token,
        /// following uml4net's rule: a token that names another document is resolved against that document;
        /// a bare intra-document reference is qualified with the owner's own document. The document part of
        /// an <c>href</c> is resolved relative to the owner's document (via <see cref="WorkspaceProjectRegistry.NameDocument"/>), so
        /// the same target yields the same key no matter which document — at whatever directory depth —
        /// referenced it (the fragment→fragment / back-to-main case).
        /// </summary>
        /// <param name="owner">the element that owns the reference</param>
        /// <param name="token">the collected reference token (<c>id</c> or <c>path#id</c>)</param>
        /// <returns>the document-scoped cache key to look up</returns>
        private string ResolveKey(IAurigaElement owner, string token)
        {
            var (documentPath, id) = HrefReference.Parse(token);

            string? document;
            if (documentPath.Length == 0)
            {
                document = owner.SourceDocument;
            }
            else if (this.workspaceRegistry.TryResolveDocument(documentPath, out var libraryDocument, out _))
            {
                // A platform:/resource library href resolves through the workspace registry to the same
                // canonical name the reader tagged the co-loaded library elements with.
                document = libraryDocument;
            }
            else
            {
                document = this.workspaceRegistry.NameDocument(owner.SourceDocument, documentPath);
            }

            return XmiElementCache.Key(document, id);
        }
    }
}
