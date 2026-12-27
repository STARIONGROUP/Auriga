// ------------------------------------------------------------------------------------------------
// <copyright file="AttributeDefinitionEnumeration.cs" company="Starion Group S.A.">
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
    /// Definition of the <c>AttributeDefinitionEnumeration</c> class.
    /// </summary>
    public partial class AttributeDefinitionEnumeration : Auriga.Core.AurigaElement, Auriga.Model.Requirements.IAttributeDefinitionEnumeration
    {
        /// <summary>
        /// Gets or sets the default value.
        /// </summary>
        public Auriga.Model.Requirements.IAttribute DefaultValue
        {
            get => this.backingDefaultValue;
            set => this.SetContainedElement(ref this.backingDefaultValue, value);
        }

        /// <summary>
        /// Backing field for <see cref="DefaultValue"/>.
        /// </summary>
        private Auriga.Model.Requirements.IAttribute backingDefaultValue;

        /// <summary>
        /// Gets or sets the definition type.
        /// </summary>
        public Auriga.Model.Requirements.IDataTypeDefinition DefinitionType { get; set; }

        /// <summary>
        /// Gets or sets the multi valued.
        /// </summary>
        public bool? MultiValued { get; set; }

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
        /// Gets the elements directly contained by this <c>AttributeDefinitionEnumeration</c>.
        /// </summary>
        /// <returns>the directly contained elements</returns>
        public override System.Collections.Generic.IEnumerable<Auriga.Core.IAurigaElement> QueryContainedElements()
        {
            if (this.DefaultValue != null)
            {
                yield return this.DefaultValue;
            }

            foreach (var element in this.OwnedExtensions)
            {
                yield return element;
            }
        }

        /// <summary>
        /// Removes an element from the containment property or list of this <c>AttributeDefinitionEnumeration</c> that holds it.
        /// </summary>
        /// <param name="element">the element to remove</param>
        /// <returns>true when it was found and removed</returns>
        internal override bool ReleaseContainedElement(Auriga.Core.IAurigaElement element)
        {
            return ReleaseFromProperty(ref this.backingDefaultValue, element)
                || ReleaseFromList(this.backingOwnedExtensions, element);
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
