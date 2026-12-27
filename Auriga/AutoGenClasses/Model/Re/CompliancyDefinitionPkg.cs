// ------------------------------------------------------------------------------------------------
// <copyright file="CompliancyDefinitionPkg.cs" company="Starion Group S.A.">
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

namespace Auriga.Model.Re
{
    /// <summary>
    /// Definition of the <c>CompliancyDefinitionPkg</c> class.
    /// </summary>
    public partial class CompliancyDefinitionPkg : Auriga.Core.AurigaElement, Auriga.Model.Re.ICompliancyDefinitionPkg
    {
        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets the owned definitions.
        /// </summary>
        public Auriga.Core.IContainerList<Auriga.Model.Re.ICompliancyDefinition> OwnedDefinitions => this.backingOwnedDefinitions ??= new Auriga.Core.ContainerList<Auriga.Model.Re.ICompliancyDefinition>(this);

        /// <summary>
        /// Backing field for <see cref="OwnedDefinitions"/>.
        /// </summary>
        private Auriga.Core.IContainerList<Auriga.Model.Re.ICompliancyDefinition> backingOwnedDefinitions;

        /// <summary>
        /// Gets the owned extensions.
        /// </summary>
        public Auriga.Core.IContainerList<Auriga.Model.Emde.IElementExtension> OwnedExtensions => this.backingOwnedExtensions ??= new Auriga.Core.ContainerList<Auriga.Model.Emde.IElementExtension>(this);

        /// <summary>
        /// Backing field for <see cref="OwnedExtensions"/>.
        /// </summary>
        private Auriga.Core.IContainerList<Auriga.Model.Emde.IElementExtension> backingOwnedExtensions;

        /// <summary>
        /// Gets the elements directly contained by this <c>CompliancyDefinitionPkg</c>.
        /// </summary>
        /// <returns>the directly contained elements</returns>
        public override System.Collections.Generic.IEnumerable<Auriga.Core.IAurigaElement> QueryContainedElements()
        {
            foreach (var element in this.OwnedDefinitions)
            {
                yield return element;
            }

            foreach (var element in this.OwnedExtensions)
            {
                yield return element;
            }
        }

        /// <summary>
        /// Removes an element from the containment property or list of this <c>CompliancyDefinitionPkg</c> that holds it.
        /// </summary>
        /// <param name="element">the element to remove</param>
        /// <returns>true when it was found and removed</returns>
        internal override bool ReleaseContainedElement(Auriga.Core.IAurigaElement element)
        {
            return ReleaseFromList(this.backingOwnedDefinitions, element)
                || ReleaseFromList(this.backingOwnedExtensions, element);
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
