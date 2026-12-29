// ------------------------------------------------------------------------------------------------
// <copyright file="UnloadedReferences.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Tests.Rules.DataB
{
    using System.Collections.Generic;

    using Auriga.Core;

    /// <summary>
    /// Makes references of elements that are built in a test look like references that were read from a
    /// file and lead to an element of a file that is not loaded.
    /// </summary>
    internal static class UnloadedReferences
    {
        /// <summary>
        /// Makes a single reference lead to an element of a file that is not loaded. The property itself
        /// stays empty.
        /// </summary>
        /// <param name="owner">the element that has the reference</param>
        /// <param name="propertyName">the name of the reference property</param>
        /// <param name="typeName">the name of the class the file gives for the target, or <c>null</c> when it gives none</param>
        public static void PointTo(IAurigaElement owner, string propertyName, string? typeName)
        {
            var identifier = "other.capella#" + propertyName;

            owner.SingleValueReferencePropertyIdentifiers[propertyName] = identifier;
            SetType(owner, identifier, typeName);
        }

        /// <summary>
        /// Adds a reference to an element of a file that is not loaded to a list of references. No
        /// reference of the list counts as read from the file, so the new one comes before the elements of
        /// the list.
        /// </summary>
        /// <param name="owner">the element that has the references</param>
        /// <param name="propertyName">the name of the reference property</param>
        /// <param name="typeName">the name of the class the file gives for the target, or <c>null</c> when it gives none</param>
        public static void AddTo(IAurigaElement owner, string propertyName, string? typeName)
        {
            if (!owner.MultiValueReferencePropertyIdentifiers.TryGetValue(propertyName, out var identifiers))
            {
                identifiers = new List<string>();
                owner.MultiValueReferencePropertyIdentifiers[propertyName] = identifiers;
            }

            var identifier = "other.capella#" + propertyName + identifiers.Count;

            identifiers.Add(identifier);
            SetType(owner, identifier, typeName);
        }

        /// <summary>
        /// Records the class that the file gives for the target of a reference.
        /// </summary>
        /// <param name="owner">the element that has the reference</param>
        /// <param name="identifier">the identifier of the reference</param>
        /// <param name="typeName">the name of the class, or <c>null</c> when the file gives none</param>
        private static void SetType(IAurigaElement owner, string identifier, string? typeName)
        {
            if (typeName != null)
            {
                owner.ReferenceTypes[identifier] = new ReferenceType("type", "http://www.polarsys.org/capella/core/type/7.0.0", typeName);
            }
        }
    }
}
