// ------------------------------------------------------------------------------------------------
// <copyright file="ElementReference.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Extensions
{
    using System;

    using Auriga.Core;

    /// <summary>
    /// A reference to an element that is not a containment: the element that refers, and the property it
    /// refers with.
    /// </summary>
    public readonly struct ElementReference : IEquatable<ElementReference>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ElementReference"/> struct.
        /// </summary>
        /// <param name="source">the element that refers</param>
        /// <param name="propertyName">the name of the property that refers</param>
        public ElementReference(IAurigaElement source, string propertyName)
        {
            this.Source = source;
            this.PropertyName = propertyName;
        }

        /// <summary>
        /// Gets the element that refers.
        /// </summary>
        public IAurigaElement Source { get; }

        /// <summary>
        /// Gets the name of the property that refers.
        /// </summary>
        public string PropertyName { get; }

        /// <summary>
        /// Compares two references.
        /// </summary>
        /// <param name="left">the first reference</param>
        /// <param name="right">the second reference</param>
        /// <returns>whether they are the same reference</returns>
        public static bool operator ==(ElementReference left, ElementReference right)
        {
            return left.Equals(right);
        }

        /// <summary>
        /// Compares two references.
        /// </summary>
        /// <param name="left">the first reference</param>
        /// <param name="right">the second reference</param>
        /// <returns>whether they are different references</returns>
        public static bool operator !=(ElementReference left, ElementReference right)
        {
            return !left.Equals(right);
        }

        /// <summary>
        /// Compares this reference with another one.
        /// </summary>
        /// <param name="other">the other reference</param>
        /// <returns>whether they are the same reference</returns>
        public bool Equals(ElementReference other)
        {
            return ReferenceEquals(this.Source, other.Source) && string.Equals(this.PropertyName, other.PropertyName, StringComparison.Ordinal);
        }

        /// <summary>
        /// Compares this reference with an object.
        /// </summary>
        /// <param name="obj">the object</param>
        /// <returns>whether the object is the same reference</returns>
        public override bool Equals(object? obj)
        {
            return obj is ElementReference other && this.Equals(other);
        }

        /// <summary>
        /// Gets the hash code of the reference.
        /// </summary>
        /// <returns>the hash code</returns>
        public override int GetHashCode()
        {
            return ((this.Source == null ? 0 : System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(this.Source)) * 397) ^ (this.PropertyName == null ? 0 : StringComparer.Ordinal.GetHashCode(this.PropertyName));
        }
    }
}
