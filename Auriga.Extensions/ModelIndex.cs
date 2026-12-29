// ------------------------------------------------------------------------------------------------
// <copyright file="ModelIndex.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Extensions
{
    using System;
    using System.Collections.Concurrent;
    using System.Collections.Generic;
    using System.Linq;
    using System.Linq.Expressions;
    using System.Reflection;
    using System.Runtime.CompilerServices;
    using System.Threading;

    using Auriga.Core;

    /// <summary>
    /// The <see cref="IModelIndex"/> of a model that was read or made in memory. It holds the model as it was
    /// when the index was made.
    /// </summary>
    public sealed class ModelIndex : IModelIndex
    {
        /// <summary>
        /// The reference properties of each class of the metamodel, found once.
        /// </summary>
        private static readonly ConcurrentDictionary<Type, ReferenceProperty[]> PropertiesByType = new ConcurrentDictionary<Type, ReferenceProperty[]>();

        /// <summary>
        /// What is returned for an element nothing refers to.
        /// </summary>
        private static readonly IReadOnlyList<ElementReference> NoReferences = Array.Empty<ElementReference>();

        /// <summary>
        /// The references to each element.
        /// </summary>
        private readonly Dictionary<IAurigaElement, List<ElementReference>> references = new Dictionary<IAurigaElement, List<ElementReference>>(ReferenceComparer.Instance);

        /// <summary>
        /// The elements of each type that was asked for.
        /// </summary>
        private readonly ConcurrentDictionary<Type, object> elementsByType = new ConcurrentDictionary<Type, object>();

        /// <summary>
        /// Every element of the model.
        /// </summary>
        private readonly List<IAurigaElement> elements = new List<IAurigaElement>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ModelIndex"/> class.
        /// </summary>
        private ModelIndex()
        {
        }

        /// <summary>
        /// Gets every element of the model: the roots and everything they contain, in the order of the
        /// documents.
        /// </summary>
        public IReadOnlyList<IAurigaElement> Elements => this.elements;

        /// <summary>
        /// Makes the index of the model an element belongs to.
        /// </summary>
        /// <param name="element">an element of the model</param>
        /// <param name="cancellationToken">cancels the work</param>
        /// <returns>the index</returns>
        /// <exception cref="ArgumentNullException">the element is null</exception>
        /// <exception cref="OperationCanceledException">the work was cancelled</exception>
        public static ModelIndex Create(IAurigaElement element, CancellationToken cancellationToken = default)
        {
            if (element == null)
            {
                throw new ArgumentNullException(nameof(element));
            }

            return Create(new[] { element }, cancellationToken);
        }

        /// <summary>
        /// Makes the index of the models that elements belong to. A model that these refer to, such as a
        /// library, is part of the index as well.
        /// </summary>
        /// <param name="elements">elements of the models</param>
        /// <param name="cancellationToken">cancels the work</param>
        /// <returns>the index</returns>
        /// <exception cref="ArgumentNullException">the elements are null</exception>
        /// <exception cref="OperationCanceledException">the work was cancelled</exception>
        public static ModelIndex Create(IEnumerable<IAurigaElement> elements, CancellationToken cancellationToken = default)
        {
            if (elements == null)
            {
                throw new ArgumentNullException(nameof(elements));
            }

            var index = new ModelIndex();
            var roots = new Queue<IAurigaElement>();
            var known = new HashSet<IAurigaElement>(ReferenceComparer.Instance);

            foreach (var element in elements)
            {
                if (element != null)
                {
                    Enqueue(RootOf(element), roots, known);
                }
            }

            while (roots.Count > 0)
            {
                var root = roots.Dequeue();

                index.Add(root, roots, known);

                foreach (var element in root.QueryAllContainedElements())
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    index.Add(element, roots, known);
                }
            }

            return index;
        }

        /// <summary>
        /// Gets the elements of the model that have a type.
        /// </summary>
        /// <typeparam name="T">the type, usually an interface of the metamodel</typeparam>
        /// <returns>the elements, in the order of the documents</returns>
        public IReadOnlyList<T> QueryElements<T>()
            where T : class
        {
            return (IReadOnlyList<T>)this.elementsByType.GetOrAdd(typeof(T), _ => this.elements.OfType<T>().ToList());
        }

        /// <summary>
        /// Gets the elements that refer to an element through a reference that is not a containment, once for
        /// each such reference.
        /// </summary>
        /// <param name="target">the element that is referred to</param>
        /// <returns>the referring elements with the name of the property that refers</returns>
        /// <exception cref="ArgumentNullException">the target is null</exception>
        public IReadOnlyList<ElementReference> QueryReferences(IAurigaElement target)
        {
            if (target == null)
            {
                throw new ArgumentNullException(nameof(target));
            }

            return this.references.TryGetValue(target, out var found) ? found : NoReferences;
        }

        /// <summary>
        /// Gets the elements of a type that refer to an element through a property.
        /// </summary>
        /// <typeparam name="T">the type of the referring elements</typeparam>
        /// <param name="target">the element that is referred to</param>
        /// <param name="propertyName">the name of the referring property, such as <c>TargetElement</c></param>
        /// <returns>the referring elements</returns>
        /// <exception cref="ArgumentNullException">the target or the property name is null</exception>
        public IEnumerable<T> QueryReferencers<T>(IAurigaElement target, string propertyName)
            where T : class
        {
            if (propertyName == null)
            {
                throw new ArgumentNullException(nameof(propertyName));
            }

            foreach (var reference in this.QueryReferences(target))
            {
                if (reference.Source is T source && string.Equals(reference.PropertyName, propertyName, StringComparison.Ordinal))
                {
                    yield return source;
                }
            }
        }

        /// <summary>
        /// The topmost container of an element.
        /// </summary>
        /// <param name="element">the element</param>
        /// <returns>the root</returns>
        private static IAurigaElement RootOf(IAurigaElement element)
        {
            var root = element;

            while (root.Container != null)
            {
                root = root.Container;
            }

            return root;
        }

        /// <summary>
        /// Queues a root that is not known yet.
        /// </summary>
        /// <param name="root">the root</param>
        /// <param name="roots">the roots that are still to be read</param>
        /// <param name="known">the roots that were queued before</param>
        private static void Enqueue(IAurigaElement root, Queue<IAurigaElement> roots, HashSet<IAurigaElement> known)
        {
            if (known.Add(root))
            {
                roots.Enqueue(root);
            }
        }

        /// <summary>
        /// The reference properties of a class: the properties with a setter whose type is an element, and
        /// the lists of elements that are not containment lists. The derived properties have neither.
        /// </summary>
        /// <param name="type">the class</param>
        /// <returns>the properties</returns>
        private static ReferenceProperty[] FindProperties(Type type)
        {
            var found = new List<ReferenceProperty>();

            foreach (var property in type.GetProperties(BindingFlags.Public | BindingFlags.Instance))
            {
                if (!property.CanRead || property.GetIndexParameters().Length > 0 || property.DeclaringType == typeof(AurigaElement))
                {
                    continue;
                }

                // A single element that a property contains is kept in a field of the class; a reference is not.
                var isSingle = property.CanWrite
                               && typeof(IAurigaElement).IsAssignableFrom(property.PropertyType)
                               && property.DeclaringType?.GetField("backing" + property.Name, BindingFlags.NonPublic | BindingFlags.Instance) == null;

                var isMany = !isSingle
                             && property.PropertyType.IsGenericType
                             && property.PropertyType.GetGenericTypeDefinition() == typeof(List<>)
                             && typeof(IAurigaElement).IsAssignableFrom(property.PropertyType.GetGenericArguments()[0]);

                if (!isSingle && !isMany)
                {
                    continue;
                }

                var instance = Expression.Parameter(typeof(object), "instance");
                var body = Expression.Convert(Expression.Property(Expression.Convert(instance, type), property), typeof(object));

                found.Add(new ReferenceProperty(property.Name, isMany, Expression.Lambda<Func<object, object?>>(body, instance).Compile()));
            }

            return found.ToArray();
        }

        /// <summary>
        /// Adds an element and the references it has.
        /// </summary>
        /// <param name="element">the element</param>
        /// <param name="roots">the roots that are still to be read</param>
        /// <param name="known">the roots that were queued before</param>
        private void Add(IAurigaElement element, Queue<IAurigaElement> roots, HashSet<IAurigaElement> known)
        {
            this.elements.Add(element);

            foreach (var property in PropertiesByType.GetOrAdd(element.GetType(), FindProperties))
            {
                var value = property.Read(element);

                if (value == null)
                {
                    continue;
                }

                if (property.IsMany)
                {
                    foreach (var target in (System.Collections.IEnumerable)value)
                    {
                        if (target is IAurigaElement targetElement)
                        {
                            this.AddReference(element, property.Name, targetElement, roots, known);
                        }
                    }
                }
                else if (value is IAurigaElement target)
                {
                    this.AddReference(element, property.Name, target, roots, known);
                }
            }
        }

        /// <summary>
        /// Records a reference, and queues the model of its target when that is another one.
        /// </summary>
        /// <param name="source">the element that refers</param>
        /// <param name="propertyName">the property that refers</param>
        /// <param name="target">the element that is referred to</param>
        /// <param name="roots">the roots that are still to be read</param>
        /// <param name="known">the roots that were queued before</param>
        private void AddReference(IAurigaElement source, string propertyName, IAurigaElement target, Queue<IAurigaElement> roots, HashSet<IAurigaElement> known)
        {
            if (!this.references.TryGetValue(target, out var list))
            {
                list = new List<ElementReference>(1);
                this.references.Add(target, list);
            }

            list.Add(new ElementReference(source, propertyName));

            Enqueue(RootOf(target), roots, known);
        }

        /// <summary>
        /// A reference property of a class.
        /// </summary>
        private sealed class ReferenceProperty
        {
            /// <summary>
            /// Initializes a new instance of the <see cref="ReferenceProperty"/> class.
            /// </summary>
            /// <param name="name">the name of the property</param>
            /// <param name="isMany">whether the property is a list</param>
            /// <param name="read">reads the value of the property</param>
            public ReferenceProperty(string name, bool isMany, Func<object, object?> read)
            {
                this.Name = name;
                this.IsMany = isMany;
                this.Read = read;
            }

            /// <summary>
            /// Gets the name of the property.
            /// </summary>
            public string Name { get; }

            /// <summary>
            /// Gets a value indicating whether the property is a list.
            /// </summary>
            public bool IsMany { get; }

            /// <summary>
            /// Gets the function that reads the value of the property.
            /// </summary>
            public Func<object, object?> Read { get; }
        }

        /// <summary>
        /// Compares elements by identity: two elements are the same when they are the same object.
        /// </summary>
        private sealed class ReferenceComparer : IEqualityComparer<IAurigaElement>
        {
            /// <summary>
            /// The comparer.
            /// </summary>
            public static readonly ReferenceComparer Instance = new ReferenceComparer();

            /// <summary>
            /// Compares two elements.
            /// </summary>
            /// <param name="x">the first element</param>
            /// <param name="y">the second element</param>
            /// <returns>whether they are the same object</returns>
            public bool Equals(IAurigaElement? x, IAurigaElement? y)
            {
                return ReferenceEquals(x, y);
            }

            /// <summary>
            /// Gets the hash code of an element.
            /// </summary>
            /// <param name="obj">the element</param>
            /// <returns>the hash code</returns>
            public int GetHashCode(IAurigaElement obj)
            {
                return RuntimeHelpers.GetHashCode(obj);
            }
        }
    }
}
