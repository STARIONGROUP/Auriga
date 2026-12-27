// ------------------------------------------------------------------------------------------------
// <copyright file="EnumerationDataTypeDefinition.cs" company="Starion Group S.A.">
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

namespace Auriga.Model.Requirements
{
    /// <summary>
    /// Definition of the <c>EnumerationDataTypeDefinition</c> class.
    /// </summary>
    public partial class EnumerationDataTypeDefinition : Auriga.Core.AurigaElement, Auriga.Model.Requirements.IEnumerationDataTypeDefinition
    {
        /// <summary>
        /// Gets the owned extensions.
        /// </summary>
        public Auriga.Core.IContainerList<Auriga.Model.Emde.IElementExtension> OwnedExtensions => this.backingOwnedExtensions ??= new Auriga.Core.ContainerList<Auriga.Model.Emde.IElementExtension>(this);

        /// <summary>
        /// Backing field for <see cref="OwnedExtensions"/>.
        /// </summary>
        private Auriga.Core.IContainerList<Auriga.Model.Emde.IElementExtension> backingOwnedExtensions;

        /// <summary>
        /// Gets or sets the req i f description.
        /// </summary>
        public string ReqIFDescription { get; set; }

        /// <summary>
        /// Gets or sets the req i f identifier.
        /// </summary>
        public string ReqIFIdentifier { get; set; }

        /// <summary>
        /// Gets or sets the req i f long name.
        /// </summary>
        public string ReqIFLongName { get; set; }

        /// <summary>
        /// Gets the specified values.
        /// </summary>
        public Auriga.Core.IContainerList<Auriga.Model.Requirements.IEnumValue> SpecifiedValues => this.backingSpecifiedValues ??= new Auriga.Core.ContainerList<Auriga.Model.Requirements.IEnumValue>(this);

        /// <summary>
        /// Backing field for <see cref="SpecifiedValues"/>.
        /// </summary>
        private Auriga.Core.IContainerList<Auriga.Model.Requirements.IEnumValue> backingSpecifiedValues;

        /// <summary>
        /// Gets the elements directly contained by this <c>EnumerationDataTypeDefinition</c>.
        /// </summary>
        /// <returns>the directly contained elements</returns>
        public override System.Collections.Generic.IEnumerable<Auriga.Core.IAurigaElement> QueryContainedElements()
        {
            foreach (var element in this.OwnedExtensions)
            {
                yield return element;
            }

            foreach (var element in this.SpecifiedValues)
            {
                yield return element;
            }
        }

        /// <summary>
        /// Removes an element from the containment property or list of this <c>EnumerationDataTypeDefinition</c> that holds it.
        /// </summary>
        /// <param name="element">the element to remove</param>
        /// <returns>true when it was found and removed</returns>
        internal override bool ReleaseContainedElement(Auriga.Core.IAurigaElement element)
        {
            return ReleaseFromList(this.backingOwnedExtensions, element)
                || ReleaseFromList(this.backingSpecifiedValues, element);
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
