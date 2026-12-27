// ------------------------------------------------------------------------------------------------
// <copyright file="ReferenceType.cs" company="Starion Group S.A.">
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
    /// The type a file gives for the target of a reference to another document, such as
    /// <c>org.polarsys.capella.core.data.ctx:Capability</c>. EMF needs it to create an object for the target
    /// before the other document is loaded.
    /// </summary>
    public sealed class ReferenceType
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ReferenceType"/> class.
        /// </summary>
        /// <param name="prefix">the prefix of the namespace in the file that was read</param>
        /// <param name="namespaceUri">the URI of the namespace</param>
        /// <param name="name">the name of the type, without the prefix</param>
        public ReferenceType(string prefix, string namespaceUri, string name)
        {
            this.Prefix = prefix ?? throw new ArgumentNullException(nameof(prefix));
            this.NamespaceUri = namespaceUri ?? throw new ArgumentNullException(nameof(namespaceUri));
            this.Name = name ?? throw new ArgumentNullException(nameof(name));
        }

        /// <summary>
        /// Gets the prefix of the namespace in the file that was read. Another file can use another prefix
        /// for the same namespace.
        /// </summary>
        public string Prefix { get; }

        /// <summary>
        /// Gets the URI of the namespace, such as <c>http://www.polarsys.org/capella/core/ctx/7.0.0</c>.
        /// </summary>
        public string NamespaceUri { get; }

        /// <summary>
        /// Gets the name of the type, without the prefix, such as <c>Capability</c>.
        /// </summary>
        public string Name { get; }
    }
}
