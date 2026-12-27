// ------------------------------------------------------------------------------------------------
// <copyright file="PropertiesSetStyle.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------

#nullable disable

namespace Auriga.Diagram.Notation
{
    /// <summary>
    /// Definition of the <c>PropertiesSetStyle</c> class.
    /// </summary>
    public partial class PropertiesSetStyle : Auriga.Core.AurigaElement, Auriga.Diagram.Notation.IPropertiesSetStyle
    {
        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets the properties map.
        /// </summary>
        public Auriga.Core.IContainerList<Auriga.Diagram.Notation.IStringToPropertyValueMapEntry> PropertiesMap => this.backingPropertiesMap ??= new Auriga.Core.ContainerList<Auriga.Diagram.Notation.IStringToPropertyValueMapEntry>(this);

        /// <summary>
        /// Backing field for <see cref="PropertiesMap"/>.
        /// </summary>
        private Auriga.Core.IContainerList<Auriga.Diagram.Notation.IStringToPropertyValueMapEntry> backingPropertiesMap;

        /// <summary>
        /// Gets the elements directly contained by this <c>PropertiesSetStyle</c>.
        /// </summary>
        /// <returns>the directly contained elements</returns>
        public override System.Collections.Generic.IEnumerable<Auriga.Core.IAurigaElement> QueryContainedElements()
        {
            foreach (var element in this.PropertiesMap)
            {
                yield return element;
            }
        }

        /// <summary>
        /// Removes an element from the containment property or list of this <c>PropertiesSetStyle</c> that holds it.
        /// </summary>
        /// <param name="element">the element to remove</param>
        /// <returns>true when it was found and removed</returns>
        internal override bool ReleaseContainedElement(Auriga.Core.IAurigaElement element)
        {
            return ReleaseFromList(this.backingPropertiesMap, element);
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
