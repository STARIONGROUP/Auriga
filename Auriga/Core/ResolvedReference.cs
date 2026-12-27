// ------------------------------------------------------------------------------------------------
// <copyright file="ResolvedReference.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Core
{
    using System;

    /// <summary>
    /// A reference as it was read from a file, with the element it resolved to. The writer compares it with
    /// the current value of the property: a reference that is unchanged is written as it was read, and a
    /// changed one is not.
    /// </summary>
    public sealed class ResolvedReference
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ResolvedReference"/> class.
        /// </summary>
        /// <param name="propertyName">the name of the reference property</param>
        /// <param name="identifier">the identifier as it was read: <c>id</c>, or <c>path#id</c> for another document</param>
        /// <param name="target">the element the identifier resolved to</param>
        public ResolvedReference(string propertyName, string identifier, IAurigaElement target)
        {
            this.PropertyName = propertyName ?? throw new ArgumentNullException(nameof(propertyName));
            this.Identifier = identifier ?? throw new ArgumentNullException(nameof(identifier));
            this.Target = target ?? throw new ArgumentNullException(nameof(target));
        }

        /// <summary>
        /// Gets the name of the reference property.
        /// </summary>
        public string PropertyName { get; }

        /// <summary>
        /// Gets the identifier as it was read: <c>id</c>, or <c>path#id</c> for another document.
        /// </summary>
        public string Identifier { get; }

        /// <summary>
        /// Gets the element the identifier resolved to.
        /// </summary>
        public IAurigaElement Target { get; }
    }
}
