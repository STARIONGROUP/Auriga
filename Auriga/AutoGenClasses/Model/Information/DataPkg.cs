// ------------------------------------------------------------------------------------------------
// <copyright file="DataPkg.cs" company="Starion Group S.A.">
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

namespace Auriga.Model.Information
{
    using System.Collections.Generic;
    using System.Linq;

    /// <summary>
    /// Definition of the <c>DataPkg</c> class.
    /// </summary>
    public partial class DataPkg : Auriga.Core.AurigaElement, Auriga.Model.Information.IDataPkg
    {
        /// <summary>
        /// Gets the applied property value groups.
        /// </summary>
        public List<Auriga.Model.Capellacore.IPropertyValueGroup> AppliedPropertyValueGroups { get; } = new List<Auriga.Model.Capellacore.IPropertyValueGroup>();

        /// <summary>
        /// Gets the applied property values.
        /// </summary>
        public List<Auriga.Model.Capellacore.IAbstractPropertyValue> AppliedPropertyValues { get; } = new List<Auriga.Model.Capellacore.IAbstractPropertyValue>();

        /// <summary>
        /// Gets the constraints.
        /// </summary>
        public IEnumerable<Auriga.Model.Modellingcore.IAbstractConstraint> Constraints => Enumerable.Empty<Auriga.Model.Modellingcore.IAbstractConstraint>();

        /// <summary>
        /// Gets the contained generic traces.
        /// </summary>
        public IEnumerable<Auriga.Model.Capellacommon.IGenericTrace> ContainedGenericTraces => Enumerable.Empty<Auriga.Model.Capellacommon.IGenericTrace>();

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
        /// Gets or sets the name.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets the naming rules.
        /// </summary>
        public Auriga.Core.IContainerList<Auriga.Model.Capellacore.INamingRule> NamingRules => this.backingNamingRules ??= new Auriga.Core.ContainerList<Auriga.Model.Capellacore.INamingRule>(this);

        /// <summary>
        /// Backing field for <see cref="NamingRules"/>.
        /// </summary>
        private Auriga.Core.IContainerList<Auriga.Model.Capellacore.INamingRule> backingNamingRules;

        /// <summary>
        /// Gets the outgoing traces.
        /// </summary>
        public IEnumerable<Auriga.Model.Modellingcore.IAbstractTrace> OutgoingTraces => Enumerable.Empty<Auriga.Model.Modellingcore.IAbstractTrace>();

        /// <summary>
        /// Gets the owned associations.
        /// </summary>
        public Auriga.Core.IContainerList<Auriga.Model.Information.IAssociation> OwnedAssociations => this.backingOwnedAssociations ??= new Auriga.Core.ContainerList<Auriga.Model.Information.IAssociation>(this);

        /// <summary>
        /// Backing field for <see cref="OwnedAssociations"/>.
        /// </summary>
        private Auriga.Core.IContainerList<Auriga.Model.Information.IAssociation> backingOwnedAssociations;

        /// <summary>
        /// Gets the owned classes.
        /// </summary>
        public Auriga.Core.IContainerList<Auriga.Model.Information.IClass> OwnedClasses => this.backingOwnedClasses ??= new Auriga.Core.ContainerList<Auriga.Model.Information.IClass>(this);

        /// <summary>
        /// Backing field for <see cref="OwnedClasses"/>.
        /// </summary>
        private Auriga.Core.IContainerList<Auriga.Model.Information.IClass> backingOwnedClasses;

        /// <summary>
        /// Gets the owned collections.
        /// </summary>
        public Auriga.Core.IContainerList<Auriga.Model.Information.ICollection> OwnedCollections => this.backingOwnedCollections ??= new Auriga.Core.ContainerList<Auriga.Model.Information.ICollection>(this);

        /// <summary>
        /// Backing field for <see cref="OwnedCollections"/>.
        /// </summary>
        private Auriga.Core.IContainerList<Auriga.Model.Information.ICollection> backingOwnedCollections;

        /// <summary>
        /// Gets the owned constraints.
        /// </summary>
        public Auriga.Core.IContainerList<Auriga.Model.Modellingcore.IAbstractConstraint> OwnedConstraints => this.backingOwnedConstraints ??= new Auriga.Core.ContainerList<Auriga.Model.Modellingcore.IAbstractConstraint>(this);

        /// <summary>
        /// Backing field for <see cref="OwnedConstraints"/>.
        /// </summary>
        private Auriga.Core.IContainerList<Auriga.Model.Modellingcore.IAbstractConstraint> backingOwnedConstraints;

        /// <summary>
        /// Gets the owned data pkgs.
        /// </summary>
        public Auriga.Core.IContainerList<Auriga.Model.Information.IDataPkg> OwnedDataPkgs => this.backingOwnedDataPkgs ??= new Auriga.Core.ContainerList<Auriga.Model.Information.IDataPkg>(this);

        /// <summary>
        /// Backing field for <see cref="OwnedDataPkgs"/>.
        /// </summary>
        private Auriga.Core.IContainerList<Auriga.Model.Information.IDataPkg> backingOwnedDataPkgs;

        /// <summary>
        /// Gets the owned data types.
        /// </summary>
        public Auriga.Core.IContainerList<Auriga.Model.Information.Datatype.IDataType> OwnedDataTypes => this.backingOwnedDataTypes ??= new Auriga.Core.ContainerList<Auriga.Model.Information.Datatype.IDataType>(this);

        /// <summary>
        /// Backing field for <see cref="OwnedDataTypes"/>.
        /// </summary>
        private Auriga.Core.IContainerList<Auriga.Model.Information.Datatype.IDataType> backingOwnedDataTypes;

        /// <summary>
        /// Gets the owned data values.
        /// </summary>
        public Auriga.Core.IContainerList<Auriga.Model.Information.Datavalue.IDataValue> OwnedDataValues => this.backingOwnedDataValues ??= new Auriga.Core.ContainerList<Auriga.Model.Information.Datavalue.IDataValue>(this);

        /// <summary>
        /// Backing field for <see cref="OwnedDataValues"/>.
        /// </summary>
        private Auriga.Core.IContainerList<Auriga.Model.Information.Datavalue.IDataValue> backingOwnedDataValues;

        /// <summary>
        /// Gets the owned enumeration property types.
        /// </summary>
        public Auriga.Core.IContainerList<Auriga.Model.Capellacore.IEnumerationPropertyType> OwnedEnumerationPropertyTypes => this.backingOwnedEnumerationPropertyTypes ??= new Auriga.Core.ContainerList<Auriga.Model.Capellacore.IEnumerationPropertyType>(this);

        /// <summary>
        /// Backing field for <see cref="OwnedEnumerationPropertyTypes"/>.
        /// </summary>
        private Auriga.Core.IContainerList<Auriga.Model.Capellacore.IEnumerationPropertyType> backingOwnedEnumerationPropertyTypes;

        /// <summary>
        /// Gets the owned exceptions.
        /// </summary>
        public Auriga.Core.IContainerList<Auriga.Model.Information.Communication.IException> OwnedExceptions => this.backingOwnedExceptions ??= new Auriga.Core.ContainerList<Auriga.Model.Information.Communication.IException>(this);

        /// <summary>
        /// Backing field for <see cref="OwnedExceptions"/>.
        /// </summary>
        private Auriga.Core.IContainerList<Auriga.Model.Information.Communication.IException> backingOwnedExceptions;

        /// <summary>
        /// Gets the owned exchange items.
        /// </summary>
        public Auriga.Core.IContainerList<Auriga.Model.Information.IExchangeItem> OwnedExchangeItems => this.backingOwnedExchangeItems ??= new Auriga.Core.ContainerList<Auriga.Model.Information.IExchangeItem>(this);

        /// <summary>
        /// Backing field for <see cref="OwnedExchangeItems"/>.
        /// </summary>
        private Auriga.Core.IContainerList<Auriga.Model.Information.IExchangeItem> backingOwnedExchangeItems;

        /// <summary>
        /// Gets the owned extensions.
        /// </summary>
        public Auriga.Core.IContainerList<Auriga.Model.Emde.IElementExtension> OwnedExtensions => this.backingOwnedExtensions ??= new Auriga.Core.ContainerList<Auriga.Model.Emde.IElementExtension>(this);

        /// <summary>
        /// Backing field for <see cref="OwnedExtensions"/>.
        /// </summary>
        private Auriga.Core.IContainerList<Auriga.Model.Emde.IElementExtension> backingOwnedExtensions;

        /// <summary>
        /// Gets the owned key parts.
        /// </summary>
        public Auriga.Core.IContainerList<Auriga.Model.Information.IKeyPart> OwnedKeyParts => this.backingOwnedKeyParts ??= new Auriga.Core.ContainerList<Auriga.Model.Information.IKeyPart>(this);

        /// <summary>
        /// Backing field for <see cref="OwnedKeyParts"/>.
        /// </summary>
        private Auriga.Core.IContainerList<Auriga.Model.Information.IKeyPart> backingOwnedKeyParts;

        /// <summary>
        /// Gets the owned message references.
        /// </summary>
        public Auriga.Core.IContainerList<Auriga.Model.Information.Communication.IMessageReference> OwnedMessageReferences => this.backingOwnedMessageReferences ??= new Auriga.Core.ContainerList<Auriga.Model.Information.Communication.IMessageReference>(this);

        /// <summary>
        /// Backing field for <see cref="OwnedMessageReferences"/>.
        /// </summary>
        private Auriga.Core.IContainerList<Auriga.Model.Information.Communication.IMessageReference> backingOwnedMessageReferences;

        /// <summary>
        /// Gets the owned messages.
        /// </summary>
        public Auriga.Core.IContainerList<Auriga.Model.Information.Communication.IMessage> OwnedMessages => this.backingOwnedMessages ??= new Auriga.Core.ContainerList<Auriga.Model.Information.Communication.IMessage>(this);

        /// <summary>
        /// Backing field for <see cref="OwnedMessages"/>.
        /// </summary>
        private Auriga.Core.IContainerList<Auriga.Model.Information.Communication.IMessage> backingOwnedMessages;

        /// <summary>
        /// Gets the owned migrated elements.
        /// </summary>
        public Auriga.Core.IContainerList<Auriga.Model.Modellingcore.IModelElement> OwnedMigratedElements => this.backingOwnedMigratedElements ??= new Auriga.Core.ContainerList<Auriga.Model.Modellingcore.IModelElement>(this);

        /// <summary>
        /// Backing field for <see cref="OwnedMigratedElements"/>.
        /// </summary>
        private Auriga.Core.IContainerList<Auriga.Model.Modellingcore.IModelElement> backingOwnedMigratedElements;

        /// <summary>
        /// Gets the owned property value groups.
        /// </summary>
        public Auriga.Core.IContainerList<Auriga.Model.Capellacore.IPropertyValueGroup> OwnedPropertyValueGroups => this.backingOwnedPropertyValueGroups ??= new Auriga.Core.ContainerList<Auriga.Model.Capellacore.IPropertyValueGroup>(this);

        /// <summary>
        /// Backing field for <see cref="OwnedPropertyValueGroups"/>.
        /// </summary>
        private Auriga.Core.IContainerList<Auriga.Model.Capellacore.IPropertyValueGroup> backingOwnedPropertyValueGroups;

        /// <summary>
        /// Gets the owned property value pkgs.
        /// </summary>
        public Auriga.Core.IContainerList<Auriga.Model.Capellacore.IPropertyValuePkg> OwnedPropertyValuePkgs => this.backingOwnedPropertyValuePkgs ??= new Auriga.Core.ContainerList<Auriga.Model.Capellacore.IPropertyValuePkg>(this);

        /// <summary>
        /// Backing field for <see cref="OwnedPropertyValuePkgs"/>.
        /// </summary>
        private Auriga.Core.IContainerList<Auriga.Model.Capellacore.IPropertyValuePkg> backingOwnedPropertyValuePkgs;

        /// <summary>
        /// Gets the owned property values.
        /// </summary>
        public Auriga.Core.IContainerList<Auriga.Model.Capellacore.IAbstractPropertyValue> OwnedPropertyValues => this.backingOwnedPropertyValues ??= new Auriga.Core.ContainerList<Auriga.Model.Capellacore.IAbstractPropertyValue>(this);

        /// <summary>
        /// Backing field for <see cref="OwnedPropertyValues"/>.
        /// </summary>
        private Auriga.Core.IContainerList<Auriga.Model.Capellacore.IAbstractPropertyValue> backingOwnedPropertyValues;

        /// <summary>
        /// Gets the owned signals.
        /// </summary>
        public Auriga.Core.IContainerList<Auriga.Model.Information.Communication.ISignal> OwnedSignals => this.backingOwnedSignals ??= new Auriga.Core.ContainerList<Auriga.Model.Information.Communication.ISignal>(this);

        /// <summary>
        /// Backing field for <see cref="OwnedSignals"/>.
        /// </summary>
        private Auriga.Core.IContainerList<Auriga.Model.Information.Communication.ISignal> backingOwnedSignals;

        /// <summary>
        /// Gets the owned state events.
        /// </summary>
        public Auriga.Core.IContainerList<Auriga.Model.Capellacommon.IStateEvent> OwnedStateEvents => this.backingOwnedStateEvents ??= new Auriga.Core.ContainerList<Auriga.Model.Capellacommon.IStateEvent>(this);

        /// <summary>
        /// Backing field for <see cref="OwnedStateEvents"/>.
        /// </summary>
        private Auriga.Core.IContainerList<Auriga.Model.Capellacommon.IStateEvent> backingOwnedStateEvents;

        /// <summary>
        /// Gets the owned traces.
        /// </summary>
        public Auriga.Core.IContainerList<Auriga.Model.Capellacore.ITrace> OwnedTraces => this.backingOwnedTraces ??= new Auriga.Core.ContainerList<Auriga.Model.Capellacore.ITrace>(this);

        /// <summary>
        /// Backing field for <see cref="OwnedTraces"/>.
        /// </summary>
        private Auriga.Core.IContainerList<Auriga.Model.Capellacore.ITrace> backingOwnedTraces;

        /// <summary>
        /// Gets the owned units.
        /// </summary>
        public Auriga.Core.IContainerList<Auriga.Model.Information.IUnit> OwnedUnits => this.backingOwnedUnits ??= new Auriga.Core.ContainerList<Auriga.Model.Information.IUnit>(this);

        /// <summary>
        /// Backing field for <see cref="OwnedUnits"/>.
        /// </summary>
        private Auriga.Core.IContainerList<Auriga.Model.Information.IUnit> backingOwnedUnits;

        /// <summary>
        /// Gets or sets the review.
        /// </summary>
        public string Review { get; set; }

        /// <summary>
        /// Gets or sets the sid.
        /// </summary>
        public string Sid { get; set; }

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        public Auriga.Model.Capellacore.IEnumerationPropertyLiteral Status { get; set; }

        /// <summary>
        /// Gets or sets the summary.
        /// </summary>
        public string Summary { get; set; }

        /// <summary>
        /// Gets or sets the visibility.
        /// </summary>
        public Auriga.Model.Capellacore.VisibilityKind? Visibility { get; set; }

        /// <summary>
        /// Gets or sets the visible in doc.
        /// </summary>
        public bool? VisibleInDoc { get; set; } = true;

        /// <summary>
        /// Gets or sets the visible in l m.
        /// </summary>
        public bool? VisibleInLM { get; set; } = true;

        /// <summary>
        /// Gets the elements directly contained by this <c>DataPkg</c>.
        /// </summary>
        /// <returns>the directly contained elements</returns>
        public override System.Collections.Generic.IEnumerable<Auriga.Core.IAurigaElement> QueryContainedElements()
        {
            foreach (var element in this.NamingRules)
            {
                yield return element;
            }

            foreach (var element in this.OwnedAssociations)
            {
                yield return element;
            }

            foreach (var element in this.OwnedClasses)
            {
                yield return element;
            }

            foreach (var element in this.OwnedCollections)
            {
                yield return element;
            }

            foreach (var element in this.OwnedConstraints)
            {
                yield return element;
            }

            foreach (var element in this.OwnedDataPkgs)
            {
                yield return element;
            }

            foreach (var element in this.OwnedDataTypes)
            {
                yield return element;
            }

            foreach (var element in this.OwnedDataValues)
            {
                yield return element;
            }

            foreach (var element in this.OwnedEnumerationPropertyTypes)
            {
                yield return element;
            }

            foreach (var element in this.OwnedExceptions)
            {
                yield return element;
            }

            foreach (var element in this.OwnedExchangeItems)
            {
                yield return element;
            }

            foreach (var element in this.OwnedExtensions)
            {
                yield return element;
            }

            foreach (var element in this.OwnedKeyParts)
            {
                yield return element;
            }

            foreach (var element in this.OwnedMessageReferences)
            {
                yield return element;
            }

            foreach (var element in this.OwnedMessages)
            {
                yield return element;
            }

            foreach (var element in this.OwnedMigratedElements)
            {
                yield return element;
            }

            foreach (var element in this.OwnedPropertyValueGroups)
            {
                yield return element;
            }

            foreach (var element in this.OwnedPropertyValuePkgs)
            {
                yield return element;
            }

            foreach (var element in this.OwnedPropertyValues)
            {
                yield return element;
            }

            foreach (var element in this.OwnedSignals)
            {
                yield return element;
            }

            foreach (var element in this.OwnedStateEvents)
            {
                yield return element;
            }

            foreach (var element in this.OwnedTraces)
            {
                yield return element;
            }

            foreach (var element in this.OwnedUnits)
            {
                yield return element;
            }
        }

        /// <summary>
        /// Removes an element from the containment property or list of this <c>DataPkg</c> that holds it.
        /// </summary>
        /// <param name="element">the element to remove</param>
        /// <returns>true when it was found and removed</returns>
        internal override bool ReleaseContainedElement(Auriga.Core.IAurigaElement element)
        {
            return ReleaseFromList(this.backingNamingRules, element)
                || ReleaseFromList(this.backingOwnedAssociations, element)
                || ReleaseFromList(this.backingOwnedClasses, element)
                || ReleaseFromList(this.backingOwnedCollections, element)
                || ReleaseFromList(this.backingOwnedConstraints, element)
                || ReleaseFromList(this.backingOwnedDataPkgs, element)
                || ReleaseFromList(this.backingOwnedDataTypes, element)
                || ReleaseFromList(this.backingOwnedDataValues, element)
                || ReleaseFromList(this.backingOwnedEnumerationPropertyTypes, element)
                || ReleaseFromList(this.backingOwnedExceptions, element)
                || ReleaseFromList(this.backingOwnedExchangeItems, element)
                || ReleaseFromList(this.backingOwnedExtensions, element)
                || ReleaseFromList(this.backingOwnedKeyParts, element)
                || ReleaseFromList(this.backingOwnedMessageReferences, element)
                || ReleaseFromList(this.backingOwnedMessages, element)
                || ReleaseFromList(this.backingOwnedMigratedElements, element)
                || ReleaseFromList(this.backingOwnedPropertyValueGroups, element)
                || ReleaseFromList(this.backingOwnedPropertyValuePkgs, element)
                || ReleaseFromList(this.backingOwnedPropertyValues, element)
                || ReleaseFromList(this.backingOwnedSignals, element)
                || ReleaseFromList(this.backingOwnedStateEvents, element)
                || ReleaseFromList(this.backingOwnedTraces, element)
                || ReleaseFromList(this.backingOwnedUnits, element);
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
