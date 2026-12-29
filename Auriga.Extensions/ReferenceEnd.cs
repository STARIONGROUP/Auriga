// ------------------------------------------------------------------------------------------------
// <copyright file="ReferenceEnd.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Extensions
{
    using System;
    using System.Linq;

    using Auriga.Core;

    /// <summary>
    /// The end of a reference: an element, an element of a file that is not loaded of which only the type is
    /// known, or nothing.
    /// </summary>
    public readonly struct ReferenceEnd
    {
        /// <summary>
        /// The concrete classes of the Capella metamodel by name. A diagram class can have the same name,
        /// and is never at the end of a reference in a model file.
        /// </summary>
        private static readonly Lazy<ILookup<string, Type>> ModelClasses = new Lazy<ILookup<string, Type>>(
            () => typeof(IAurigaElement).Assembly.GetTypes()
                .Where(type => type.IsClass && !type.IsAbstract && typeof(IAurigaElement).IsAssignableFrom(type) && type.Namespace!.StartsWith("Auriga.Model.", StringComparison.Ordinal))
                .ToLookup(type => type.Name, StringComparer.Ordinal));

        /// <summary>
        /// Initializes a new instance of the <see cref="ReferenceEnd"/> struct for an element that is loaded,
        /// or for a reference that leads nowhere.
        /// </summary>
        /// <param name="element">the element, or <c>null</c></param>
        public ReferenceEnd(IAurigaElement? element)
            : this(element, false, null, null)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ReferenceEnd"/> struct for an element of a file that
        /// is not loaded.
        /// </summary>
        /// <param name="identifier">the identifier of the element, as it is written in the file that refers</param>
        /// <param name="typeName">the name of the class that file gives for the element, or <c>null</c></param>
        public ReferenceEnd(string identifier, string? typeName)
            : this(null, true, identifier, typeName)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ReferenceEnd"/> struct.
        /// </summary>
        /// <param name="element">the element, or <c>null</c></param>
        /// <param name="isUnloaded">whether the reference leads to a file that is not loaded</param>
        /// <param name="identifier">the identifier of an element that is not loaded</param>
        /// <param name="typeName">the name of the class the file gives for an element that is not loaded</param>
        private ReferenceEnd(IAurigaElement? element, bool isUnloaded, string? identifier, string? typeName)
        {
            this.Element = element;
            this.IsUnloaded = isUnloaded;
            this.Identifier = identifier;
            this.TypeName = typeName;
        }

        /// <summary>
        /// Gets the element the reference leads to, or <c>null</c>.
        /// </summary>
        public IAurigaElement? Element { get; }

        /// <summary>
        /// Gets a value indicating whether the reference leads to an element of a file that is not loaded.
        /// </summary>
        public bool IsUnloaded { get; }

        /// <summary>
        /// Gets the identifier of an element that is not loaded, as it is written in the file that refers to
        /// it: the path of the other file and the identifier in it. It is <c>null</c> for a loaded element.
        /// </summary>
        public string? Identifier { get; }

        /// <summary>
        /// Gets the name of the class the file gives for an element that is not loaded, or <c>null</c> when it
        /// gives none.
        /// </summary>
        public string? TypeName { get; }

        /// <summary>
        /// Gets a value indicating whether the reference leads nowhere.
        /// </summary>
        public bool IsAbsent => this.Element == null && !this.IsUnloaded;

        /// <summary>
        /// Gets the name of the class of the element, loaded or not.
        /// </summary>
        public string? ClassName => this.Element != null ? this.Element.GetType().Name : this.TypeName;

        /// <summary>
        /// Tells whether the element is of a type. For an element that is not loaded, the class that the file
        /// gives for it decides; an element without such a class is of no type.
        /// </summary>
        /// <typeparam name="T">the type, usually an interface of the metamodel</typeparam>
        /// <returns>whether the element is of the type</returns>
        public bool Is<T>()
        {
            return this.Element != null ? this.Element is T : this.TypeName != null && ModelClasses.Value[this.TypeName].Any(typeof(T).IsAssignableFrom);
        }

        /// <summary>
        /// Tells whether the element is in a file that is not loaded, and is of a type.
        /// </summary>
        /// <typeparam name="T">the type, usually an interface of the metamodel</typeparam>
        /// <returns>whether the element is not loaded and of the type</returns>
        public bool IsUnloadedOf<T>()
        {
            return this.IsUnloaded && this.Is<T>();
        }
    }
}
