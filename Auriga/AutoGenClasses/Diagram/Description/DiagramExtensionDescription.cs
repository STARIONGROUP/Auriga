// ------------------------------------------------------------------------------------------------
// <copyright file="DiagramExtensionDescription.cs" company="Starion Group S.A.">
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

namespace Auriga.Diagram.Diagram.Description
{
    using System.Collections.Generic;

    /// <summary>
    /// Definition of the <c>DiagramExtensionDescription</c> class.
    /// </summary>
    public partial class DiagramExtensionDescription : Auriga.Core.AurigaElement, Auriga.Diagram.Diagram.Description.IDiagramExtensionDescription
    {
        /// <summary>
        /// All concerns of the diagrams to add. A concern is a set of filters, validations and behaviors.
        /// </summary>
        public Auriga.Diagram.Diagram.Description.Concern.IConcernSet Concerns
        {
            get => this.backingConcerns;
            set => this.SetContainedElement(ref this.backingConcerns, value);
        }

        /// <summary>
        /// Backing field for <see cref="Concerns"/>.
        /// </summary>
        private Auriga.Diagram.Diagram.Description.Concern.IConcernSet backingConcerns;

        /// <summary>
        /// Gets the layers.
        /// </summary>
        public Auriga.Core.IContainerList<Auriga.Diagram.Diagram.Description.IAdditionalLayer> Layers => this.backingLayers ??= new Auriga.Core.ContainerList<Auriga.Diagram.Diagram.Description.IAdditionalLayer>(this);

        /// <summary>
        /// Backing field for <see cref="Layers"/>.
        /// </summary>
        private Auriga.Core.IContainerList<Auriga.Diagram.Diagram.Description.IAdditionalLayer> backingLayers;

        /// <summary>
        /// You might use this reference to statically bind your representation extension with a set of Ecore packages. Keep in mind that this is not mandatory.
        /// </summary>
        public List<object> Metamodel { get; } = new List<object>();

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// The name of the Representation you are extending.
        /// </summary>
        public string RepresentationName { get; set; }

        /// <summary>
        /// The validations rules to add
        /// </summary>
        public Auriga.Diagram.Viewpoint.Description.Validation.IValidationSet ValidationSet
        {
            get => this.backingValidationSet;
            set => this.SetContainedElement(ref this.backingValidationSet, value);
        }

        /// <summary>
        /// Backing field for <see cref="ValidationSet"/>.
        /// </summary>
        private Auriga.Diagram.Viewpoint.Description.Validation.IValidationSet backingValidationSet;

        /// <summary>
        /// The logical URI of the viewpoint you want to extend, in the form of viewpoint:/pluginID/ViewpointName
        /// </summary>
        public string ViewpointURI { get; set; }

        /// <summary>
        /// Gets the elements directly contained by this <c>DiagramExtensionDescription</c>.
        /// </summary>
        /// <returns>the directly contained elements</returns>
        public override System.Collections.Generic.IEnumerable<Auriga.Core.IAurigaElement> QueryContainedElements()
        {
            if (this.Concerns != null)
            {
                yield return this.Concerns;
            }

            foreach (var element in this.Layers)
            {
                yield return element;
            }

            if (this.ValidationSet != null)
            {
                yield return this.ValidationSet;
            }
        }

        /// <summary>
        /// Removes an element from the containment property or list of this <c>DiagramExtensionDescription</c> that holds it.
        /// </summary>
        /// <param name="element">the element to remove</param>
        /// <returns>true when it was found and removed</returns>
        internal override bool ReleaseContainedElement(Auriga.Core.IAurigaElement element)
        {
            return ReleaseFromProperty(ref this.backingConcerns, element)
                || ReleaseFromList(this.backingLayers, element)
                || ReleaseFromProperty(ref this.backingValidationSet, element);
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
