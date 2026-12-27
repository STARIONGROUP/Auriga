// ------------------------------------------------------------------------------------------------
// <copyright file="KnownNamespaces.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Xmi.Core.Namespaces
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    using DiagramReaders = Auriga.Xmi.Diagram.AutoGenXmiReaders;
    using ModelReaders = Auriga.Xmi.Model.AutoGenXmiReaders;

    /// <summary>
    /// The namespaces of the metamodels Auriga reads and writes.
    /// </summary>
    internal static class KnownNamespaces
    {
        /// <summary>
        /// The URIs of the namespaces, by the same URI without its version.
        /// </summary>
        private static readonly Dictionary<string, string> UriByUnversionedUri = ModelReaders.AutoGenNamespaceRegistry.NamespaceToPackage.Keys
            .Concat(DiagramReaders.AutoGenNamespaceRegistry.NamespaceToPackage.Keys)
            .Distinct(StringComparer.Ordinal)
            .GroupBy(NamespaceResolver.StripVersion, StringComparer.Ordinal)
            .ToDictionary(group => group.Key, group => group.First(), StringComparer.Ordinal);

        /// <summary>
        /// Gets the URI, with the version Auriga writes, of a namespace that was read. A model of an older
        /// version of Capella is written with the namespaces of the current one, so the types of its
        /// references need them too.
        /// </summary>
        /// <param name="namespaceUri">the URI that was read</param>
        /// <returns>the URI to write; the same one for a namespace Auriga does not know</returns>
        public static string QueryWrittenUri(string namespaceUri)
        {
            return UriByUnversionedUri.TryGetValue(NamespaceResolver.StripVersion(namespaceUri), out var written) ? written : namespaceUri;
        }
    }
}
