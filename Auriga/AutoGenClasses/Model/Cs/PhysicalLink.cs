// ------------------------------------------------------------------------------------------------
// <copyright file="PhysicalLink.cs" company="Starion Group S.A.">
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

namespace Auriga.Model.Cs
{
    using System.Collections.Generic;
    using System.Linq;

    /// <summary>
    /// Definition of the <c>PhysicalLink</c> class.
    /// </summary>
    public partial class PhysicalLink : Auriga.Core.AurigaElement, Auriga.Model.Cs.IPhysicalLink
    {
        /// <summary>
        /// Gets the allocated component exchanges.
        /// </summary>
        public IEnumerable<Auriga.Model.Fa.IComponentExchange> AllocatedComponentExchanges => Enumerable.Empty<Auriga.Model.Fa.IComponentExchange>();

        /// <summary>
        /// Gets the allocator configuration items.
        /// </summary>
        public IEnumerable<Auriga.Model.Epbs.IConfigurationItem> AllocatorConfigurationItems => Enumerable.Empty<Auriga.Model.Epbs.IConfigurationItem>();

        /// <summary>
        /// Gets the applied property value groups.
        /// </summary>
        public List<Auriga.Model.Capellacore.IPropertyValueGroup> AppliedPropertyValueGroups { get; } = new List<Auriga.Model.Capellacore.IPropertyValueGroup>();

        /// <summary>
        /// Gets the applied property values.
        /// </summary>
        public List<Auriga.Model.Capellacore.IAbstractPropertyValue> AppliedPropertyValues { get; } = new List<Auriga.Model.Capellacore.IAbstractPropertyValue>();

        /// <summary>
        /// Gets the categories.
        /// </summary>
        public IEnumerable<Auriga.Model.Cs.IPhysicalLinkCategory> Categories => Enumerable.Empty<Auriga.Model.Cs.IPhysicalLinkCategory>();

        /// <summary>
        /// Gets the constraints.
        /// </summary>
        public IEnumerable<Auriga.Model.Modellingcore.IAbstractConstraint> Constraints => Enumerable.Empty<Auriga.Model.Modellingcore.IAbstractConstraint>();

        /// <summary>
        /// Gets or sets the description.
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Gets the features.
        /// </summary>
        public List<Auriga.Model.Capellacore.IEnumerationPropertyLiteral> Features { get; } = new List<Auriga.Model.Capellacore.IEnumerationPropertyLiteral>();

        /// <summary>
        /// Gets the incoming traces.
        /// </summary>
        public IEnumerable<Auriga.Model.Modellingcore.IAbstractTrace> IncomingTraces => Enumerable.Empty<Auriga.Model.Modellingcore.IAbstractTrace>();

        /// <summary>
        /// Gets the involving involvements.
        /// </summary>
        public IEnumerable<Auriga.Model.Capellacore.IInvolvement> InvolvingInvolvements => Enumerable.Empty<Auriga.Model.Capellacore.IInvolvement>();

        /// <summary>
        /// Gets the link ends.
        /// </summary>
        public List<Auriga.Model.Cs.IAbstractPhysicalLinkEnd> LinkEnds { get; } = new List<Auriga.Model.Cs.IAbstractPhysicalLinkEnd>();

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets the outgoing traces.
        /// </summary>
        public IEnumerable<Auriga.Model.Modellingcore.IAbstractTrace> OutgoingTraces => Enumerable.Empty<Auriga.Model.Modellingcore.IAbstractTrace>();

        /// <summary>
        /// Gets the owned component exchange allocations.
        /// </summary>
        public Auriga.Core.IContainerList<Auriga.Model.Fa.IComponentExchangeAllocation> OwnedComponentExchangeAllocations => this.backingOwnedComponentExchangeAllocations ??= new Auriga.Core.ContainerList<Auriga.Model.Fa.IComponentExchangeAllocation>(this);

        /// <summary>
        /// Backing field for <see cref="OwnedComponentExchangeAllocations"/>.
        /// </summary>
        private Auriga.Core.IContainerList<Auriga.Model.Fa.IComponentExchangeAllocation> backingOwnedComponentExchangeAllocations;

        /// <summary>
        /// Gets the owned component exchange functional exchange allocations.
        /// </summary>
        public Auriga.Core.IContainerList<Auriga.Model.Fa.IComponentExchangeFunctionalExchangeAllocation> OwnedComponentExchangeFunctionalExchangeAllocations => this.backingOwnedComponentExchangeFunctionalExchangeAllocations ??= new Auriga.Core.ContainerList<Auriga.Model.Fa.IComponentExchangeFunctionalExchangeAllocation>(this);

        /// <summary>
        /// Backing field for <see cref="OwnedComponentExchangeFunctionalExchangeAllocations"/>.
        /// </summary>
        private Auriga.Core.IContainerList<Auriga.Model.Fa.IComponentExchangeFunctionalExchangeAllocation> backingOwnedComponentExchangeFunctionalExchangeAllocations;

        /// <summary>
        /// Gets the owned constraints.
        /// </summary>
        public Auriga.Core.IContainerList<Auriga.Model.Modellingcore.IAbstractConstraint> OwnedConstraints => this.backingOwnedConstraints ??= new Auriga.Core.ContainerList<Auriga.Model.Modellingcore.IAbstractConstraint>(this);

        /// <summary>
        /// Backing field for <see cref="OwnedConstraints"/>.
        /// </summary>
        private Auriga.Core.IContainerList<Auriga.Model.Modellingcore.IAbstractConstraint> backingOwnedConstraints;

        /// <summary>
        /// Gets the owned enumeration property types.
        /// </summary>
        public Auriga.Core.IContainerList<Auriga.Model.Capellacore.IEnumerationPropertyType> OwnedEnumerationPropertyTypes => this.backingOwnedEnumerationPropertyTypes ??= new Auriga.Core.ContainerList<Auriga.Model.Capellacore.IEnumerationPropertyType>(this);

        /// <summary>
        /// Backing field for <see cref="OwnedEnumerationPropertyTypes"/>.
        /// </summary>
        private Auriga.Core.IContainerList<Auriga.Model.Capellacore.IEnumerationPropertyType> backingOwnedEnumerationPropertyTypes;

        /// <summary>
        /// Gets the owned extensions.
        /// </summary>
        public Auriga.Core.IContainerList<Auriga.Model.Emde.IElementExtension> OwnedExtensions => this.backingOwnedExtensions ??= new Auriga.Core.ContainerList<Auriga.Model.Emde.IElementExtension>(this);

        /// <summary>
        /// Backing field for <see cref="OwnedExtensions"/>.
        /// </summary>
        private Auriga.Core.IContainerList<Auriga.Model.Emde.IElementExtension> backingOwnedExtensions;

        /// <summary>
        /// Gets the owned migrated elements.
        /// </summary>
        public Auriga.Core.IContainerList<Auriga.Model.Modellingcore.IModelElement> OwnedMigratedElements => this.backingOwnedMigratedElements ??= new Auriga.Core.ContainerList<Auriga.Model.Modellingcore.IModelElement>(this);

        /// <summary>
        /// Backing field for <see cref="OwnedMigratedElements"/>.
        /// </summary>
        private Auriga.Core.IContainerList<Auriga.Model.Modellingcore.IModelElement> backingOwnedMigratedElements;

        /// <summary>
        /// Gets the owned physical link ends.
        /// </summary>
        public Auriga.Core.IContainerList<Auriga.Model.Cs.IPhysicalLinkEnd> OwnedPhysicalLinkEnds => this.backingOwnedPhysicalLinkEnds ??= new Auriga.Core.ContainerList<Auriga.Model.Cs.IPhysicalLinkEnd>(this);

        /// <summary>
        /// Backing field for <see cref="OwnedPhysicalLinkEnds"/>.
        /// </summary>
        private Auriga.Core.IContainerList<Auriga.Model.Cs.IPhysicalLinkEnd> backingOwnedPhysicalLinkEnds;

        /// <summary>
        /// Gets the owned physical link realizations.
        /// </summary>
        public Auriga.Core.IContainerList<Auriga.Model.Cs.IPhysicalLinkRealization> OwnedPhysicalLinkRealizations => this.backingOwnedPhysicalLinkRealizations ??= new Auriga.Core.ContainerList<Auriga.Model.Cs.IPhysicalLinkRealization>(this);

        /// <summary>
        /// Backing field for <see cref="OwnedPhysicalLinkRealizations"/>.
        /// </summary>
        private Auriga.Core.IContainerList<Auriga.Model.Cs.IPhysicalLinkRealization> backingOwnedPhysicalLinkRealizations;

        /// <summary>
        /// Gets the owned property value groups.
        /// </summary>
        public Auriga.Core.IContainerList<Auriga.Model.Capellacore.IPropertyValueGroup> OwnedPropertyValueGroups => this.backingOwnedPropertyValueGroups ??= new Auriga.Core.ContainerList<Auriga.Model.Capellacore.IPropertyValueGroup>(this);

        /// <summary>
        /// Backing field for <see cref="OwnedPropertyValueGroups"/>.
        /// </summary>
        private Auriga.Core.IContainerList<Auriga.Model.Capellacore.IPropertyValueGroup> backingOwnedPropertyValueGroups;

        /// <summary>
        /// Gets the owned property values.
        /// </summary>
        public Auriga.Core.IContainerList<Auriga.Model.Capellacore.IAbstractPropertyValue> OwnedPropertyValues => this.backingOwnedPropertyValues ??= new Auriga.Core.ContainerList<Auriga.Model.Capellacore.IAbstractPropertyValue>(this);

        /// <summary>
        /// Backing field for <see cref="OwnedPropertyValues"/>.
        /// </summary>
        private Auriga.Core.IContainerList<Auriga.Model.Capellacore.IAbstractPropertyValue> backingOwnedPropertyValues;

        /// <summary>
        /// Gets the realized physical links.
        /// </summary>
        public IEnumerable<Auriga.Model.Cs.IPhysicalLink> RealizedPhysicalLinks => Enumerable.Empty<Auriga.Model.Cs.IPhysicalLink>();

        /// <summary>
        /// Gets the realizing physical links.
        /// </summary>
        public IEnumerable<Auriga.Model.Cs.IPhysicalLink> RealizingPhysicalLinks => Enumerable.Empty<Auriga.Model.Cs.IPhysicalLink>();

        /// <summary>
        /// Gets or sets the review.
        /// </summary>
        public string Review { get; set; }

        /// <summary>
        /// Gets or sets the sid.
        /// </summary>
        public string Sid { get; set; }

        /// <summary>
        /// Gets the source physical port.
        /// </summary>
        public Auriga.Model.Cs.IPhysicalPort SourcePhysicalPort => default;

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        public Auriga.Model.Capellacore.IEnumerationPropertyLiteral Status { get; set; }

        /// <summary>
        /// Gets or sets the summary.
        /// </summary>
        public string Summary { get; set; }

        /// <summary>
        /// Gets the target physical port.
        /// </summary>
        public Auriga.Model.Cs.IPhysicalPort TargetPhysicalPort => default;

        /// <summary>
        /// Gets or sets the visible in doc.
        /// </summary>
        public bool? VisibleInDoc { get; set; } = true;

        /// <summary>
        /// Gets or sets the visible in l m.
        /// </summary>
        public bool? VisibleInLM { get; set; } = true;

        /// <summary>
        /// Gets the elements directly contained by this <c>PhysicalLink</c>.
        /// </summary>
        /// <returns>the directly contained elements</returns>
        public override System.Collections.Generic.IEnumerable<Auriga.Core.IAurigaElement> QueryContainedElements()
        {
            foreach (var element in this.OwnedComponentExchangeAllocations)
            {
                yield return element;
            }

            foreach (var element in this.OwnedComponentExchangeFunctionalExchangeAllocations)
            {
                yield return element;
            }

            foreach (var element in this.OwnedConstraints)
            {
                yield return element;
            }

            foreach (var element in this.OwnedEnumerationPropertyTypes)
            {
                yield return element;
            }

            foreach (var element in this.OwnedExtensions)
            {
                yield return element;
            }

            foreach (var element in this.OwnedMigratedElements)
            {
                yield return element;
            }

            foreach (var element in this.OwnedPhysicalLinkEnds)
            {
                yield return element;
            }

            foreach (var element in this.OwnedPhysicalLinkRealizations)
            {
                yield return element;
            }

            foreach (var element in this.OwnedPropertyValueGroups)
            {
                yield return element;
            }

            foreach (var element in this.OwnedPropertyValues)
            {
                yield return element;
            }
        }

        /// <summary>
        /// Removes an element from the containment property or list of this <c>PhysicalLink</c> that holds it.
        /// </summary>
        /// <param name="element">the element to remove</param>
        /// <returns>true when it was found and removed</returns>
        internal override bool ReleaseContainedElement(Auriga.Core.IAurigaElement element)
        {
            return ReleaseFromList(this.backingOwnedComponentExchangeAllocations, element)
                || ReleaseFromList(this.backingOwnedComponentExchangeFunctionalExchangeAllocations, element)
                || ReleaseFromList(this.backingOwnedConstraints, element)
                || ReleaseFromList(this.backingOwnedEnumerationPropertyTypes, element)
                || ReleaseFromList(this.backingOwnedExtensions, element)
                || ReleaseFromList(this.backingOwnedMigratedElements, element)
                || ReleaseFromList(this.backingOwnedPhysicalLinkEnds, element)
                || ReleaseFromList(this.backingOwnedPhysicalLinkRealizations, element)
                || ReleaseFromList(this.backingOwnedPropertyValueGroups, element)
                || ReleaseFromList(this.backingOwnedPropertyValues, element);
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
