// ------------------------------------------------------------------------------------------------
// <copyright file="Scenario.cs" company="Starion Group S.A.">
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

namespace Auriga.Model.Interaction
{
    using System.Collections.Generic;
    using System.Linq;

    /// <summary>
    /// Definition of the <c>Scenario</c> class.
    /// </summary>
    public partial class Scenario : Auriga.Core.AurigaElement, Auriga.Model.Interaction.IScenario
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
        /// Gets the contained functions.
        /// </summary>
        public IEnumerable<Auriga.Model.Fa.IAbstractFunction> ContainedFunctions => Enumerable.Empty<Auriga.Model.Fa.IAbstractFunction>();

        /// <summary>
        /// Gets the contained generic traces.
        /// </summary>
        public IEnumerable<Auriga.Model.Capellacommon.IGenericTrace> ContainedGenericTraces => Enumerable.Empty<Auriga.Model.Capellacommon.IGenericTrace>();

        /// <summary>
        /// Gets the contained parts.
        /// </summary>
        public IEnumerable<Auriga.Model.Cs.IPart> ContainedParts => Enumerable.Empty<Auriga.Model.Cs.IPart>();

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
        /// Gets or sets the is control operator.
        /// </summary>
        public bool? IsControlOperator { get; set; }

        /// <summary>
        /// Gets or sets the kind.
        /// </summary>
        public Auriga.Model.Interaction.ScenarioKind? Kind { get; set; } = Auriga.Model.Interaction.ScenarioKind.UNSET;

        /// <summary>
        /// Gets or sets the merged.
        /// </summary>
        public bool? Merged { get; set; }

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
        /// Gets the owned constraint durations.
        /// </summary>
        public Auriga.Core.IContainerList<Auriga.Model.Interaction.IConstraintDuration> OwnedConstraintDurations => this.backingOwnedConstraintDurations ??= new Auriga.Core.ContainerList<Auriga.Model.Interaction.IConstraintDuration>(this);

        /// <summary>
        /// Backing field for <see cref="OwnedConstraintDurations"/>.
        /// </summary>
        private Auriga.Core.IContainerList<Auriga.Model.Interaction.IConstraintDuration> backingOwnedConstraintDurations;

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
        /// Gets the owned events.
        /// </summary>
        public Auriga.Core.IContainerList<Auriga.Model.Interaction.IEvent> OwnedEvents => this.backingOwnedEvents ??= new Auriga.Core.ContainerList<Auriga.Model.Interaction.IEvent>(this);

        /// <summary>
        /// Backing field for <see cref="OwnedEvents"/>.
        /// </summary>
        private Auriga.Core.IContainerList<Auriga.Model.Interaction.IEvent> backingOwnedEvents;

        /// <summary>
        /// Gets the owned extensions.
        /// </summary>
        public Auriga.Core.IContainerList<Auriga.Model.Emde.IElementExtension> OwnedExtensions => this.backingOwnedExtensions ??= new Auriga.Core.ContainerList<Auriga.Model.Emde.IElementExtension>(this);

        /// <summary>
        /// Backing field for <see cref="OwnedExtensions"/>.
        /// </summary>
        private Auriga.Core.IContainerList<Auriga.Model.Emde.IElementExtension> backingOwnedExtensions;

        /// <summary>
        /// Gets the owned formal gates.
        /// </summary>
        public Auriga.Core.IContainerList<Auriga.Model.Interaction.IGate> OwnedFormalGates => this.backingOwnedFormalGates ??= new Auriga.Core.ContainerList<Auriga.Model.Interaction.IGate>(this);

        /// <summary>
        /// Backing field for <see cref="OwnedFormalGates"/>.
        /// </summary>
        private Auriga.Core.IContainerList<Auriga.Model.Interaction.IGate> backingOwnedFormalGates;

        /// <summary>
        /// Gets the owned instance roles.
        /// </summary>
        public Auriga.Core.IContainerList<Auriga.Model.Interaction.IInstanceRole> OwnedInstanceRoles => this.backingOwnedInstanceRoles ??= new Auriga.Core.ContainerList<Auriga.Model.Interaction.IInstanceRole>(this);

        /// <summary>
        /// Backing field for <see cref="OwnedInstanceRoles"/>.
        /// </summary>
        private Auriga.Core.IContainerList<Auriga.Model.Interaction.IInstanceRole> backingOwnedInstanceRoles;

        /// <summary>
        /// Gets the owned interaction fragments.
        /// </summary>
        public Auriga.Core.IContainerList<Auriga.Model.Interaction.IInteractionFragment> OwnedInteractionFragments => this.backingOwnedInteractionFragments ??= new Auriga.Core.ContainerList<Auriga.Model.Interaction.IInteractionFragment>(this);

        /// <summary>
        /// Backing field for <see cref="OwnedInteractionFragments"/>.
        /// </summary>
        private Auriga.Core.IContainerList<Auriga.Model.Interaction.IInteractionFragment> backingOwnedInteractionFragments;

        /// <summary>
        /// Gets the owned messages.
        /// </summary>
        public Auriga.Core.IContainerList<Auriga.Model.Interaction.ISequenceMessage> OwnedMessages => this.backingOwnedMessages ??= new Auriga.Core.ContainerList<Auriga.Model.Interaction.ISequenceMessage>(this);

        /// <summary>
        /// Backing field for <see cref="OwnedMessages"/>.
        /// </summary>
        private Auriga.Core.IContainerList<Auriga.Model.Interaction.ISequenceMessage> backingOwnedMessages;

        /// <summary>
        /// Gets the owned migrated elements.
        /// </summary>
        public Auriga.Core.IContainerList<Auriga.Model.Modellingcore.IModelElement> OwnedMigratedElements => this.backingOwnedMigratedElements ??= new Auriga.Core.ContainerList<Auriga.Model.Modellingcore.IModelElement>(this);

        /// <summary>
        /// Backing field for <see cref="OwnedMigratedElements"/>.
        /// </summary>
        private Auriga.Core.IContainerList<Auriga.Model.Modellingcore.IModelElement> backingOwnedMigratedElements;

        /// <summary>
        /// Gets the owned parameter.
        /// </summary>
        public List<Auriga.Model.Modellingcore.IAbstractParameter> OwnedParameter { get; } = new List<Auriga.Model.Modellingcore.IAbstractParameter>();

        /// <summary>
        /// Gets the owned parameter set.
        /// </summary>
        public List<Auriga.Model.Modellingcore.IAbstractParameterSet> OwnedParameterSet { get; } = new List<Auriga.Model.Modellingcore.IAbstractParameterSet>();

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
        /// Gets the owned scenario realization.
        /// </summary>
        public Auriga.Core.IContainerList<Auriga.Model.Interaction.IScenarioRealization> OwnedScenarioRealization => this.backingOwnedScenarioRealization ??= new Auriga.Core.ContainerList<Auriga.Model.Interaction.IScenarioRealization>(this);

        /// <summary>
        /// Backing field for <see cref="OwnedScenarioRealization"/>.
        /// </summary>
        private Auriga.Core.IContainerList<Auriga.Model.Interaction.IScenarioRealization> backingOwnedScenarioRealization;

        /// <summary>
        /// Gets the owned time lapses.
        /// </summary>
        public Auriga.Core.IContainerList<Auriga.Model.Interaction.ITimeLapse> OwnedTimeLapses => this.backingOwnedTimeLapses ??= new Auriga.Core.ContainerList<Auriga.Model.Interaction.ITimeLapse>(this);

        /// <summary>
        /// Backing field for <see cref="OwnedTimeLapses"/>.
        /// </summary>
        private Auriga.Core.IContainerList<Auriga.Model.Interaction.ITimeLapse> backingOwnedTimeLapses;

        /// <summary>
        /// Gets the owned traces.
        /// </summary>
        public Auriga.Core.IContainerList<Auriga.Model.Capellacore.ITrace> OwnedTraces => this.backingOwnedTraces ??= new Auriga.Core.ContainerList<Auriga.Model.Capellacore.ITrace>(this);

        /// <summary>
        /// Backing field for <see cref="OwnedTraces"/>.
        /// </summary>
        private Auriga.Core.IContainerList<Auriga.Model.Capellacore.ITrace> backingOwnedTraces;

        /// <summary>
        /// Gets or sets the post condition.
        /// </summary>
        public Auriga.Model.Capellacore.IConstraint PostCondition { get; set; }

        /// <summary>
        /// Gets or sets the pre condition.
        /// </summary>
        public Auriga.Model.Capellacore.IConstraint PreCondition { get; set; }

        /// <summary>
        /// Gets the realized scenarios.
        /// </summary>
        public IEnumerable<Auriga.Model.Interaction.IScenario> RealizedScenarios => Enumerable.Empty<Auriga.Model.Interaction.IScenario>();

        /// <summary>
        /// Gets the realizing scenarios.
        /// </summary>
        public IEnumerable<Auriga.Model.Interaction.IScenario> RealizingScenarios => Enumerable.Empty<Auriga.Model.Interaction.IScenario>();

        /// <summary>
        /// Gets the referenced scenarios.
        /// </summary>
        public IEnumerable<Auriga.Model.Interaction.IScenario> ReferencedScenarios => Enumerable.Empty<Auriga.Model.Interaction.IScenario>();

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
        /// Gets or sets the visible in doc.
        /// </summary>
        public bool? VisibleInDoc { get; set; } = true;

        /// <summary>
        /// Gets or sets the visible in l m.
        /// </summary>
        public bool? VisibleInLM { get; set; } = true;

        /// <summary>
        /// Gets the elements directly contained by this <c>Scenario</c>.
        /// </summary>
        /// <returns>the directly contained elements</returns>
        public override System.Collections.Generic.IEnumerable<Auriga.Core.IAurigaElement> QueryContainedElements()
        {
            foreach (var element in this.NamingRules)
            {
                yield return element;
            }

            foreach (var element in this.OwnedConstraintDurations)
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

            foreach (var element in this.OwnedEvents)
            {
                yield return element;
            }

            foreach (var element in this.OwnedExtensions)
            {
                yield return element;
            }

            foreach (var element in this.OwnedFormalGates)
            {
                yield return element;
            }

            foreach (var element in this.OwnedInstanceRoles)
            {
                yield return element;
            }

            foreach (var element in this.OwnedInteractionFragments)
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

            foreach (var element in this.OwnedPropertyValues)
            {
                yield return element;
            }

            foreach (var element in this.OwnedScenarioRealization)
            {
                yield return element;
            }

            foreach (var element in this.OwnedTimeLapses)
            {
                yield return element;
            }

            foreach (var element in this.OwnedTraces)
            {
                yield return element;
            }
        }

        /// <summary>
        /// Removes an element from the containment property or list of this <c>Scenario</c> that holds it.
        /// </summary>
        /// <param name="element">the element to remove</param>
        /// <returns>true when it was found and removed</returns>
        internal override bool ReleaseContainedElement(Auriga.Core.IAurigaElement element)
        {
            return ReleaseFromList(this.backingNamingRules, element)
                || ReleaseFromList(this.backingOwnedConstraintDurations, element)
                || ReleaseFromList(this.backingOwnedConstraints, element)
                || ReleaseFromList(this.backingOwnedEnumerationPropertyTypes, element)
                || ReleaseFromList(this.backingOwnedEvents, element)
                || ReleaseFromList(this.backingOwnedExtensions, element)
                || ReleaseFromList(this.backingOwnedFormalGates, element)
                || ReleaseFromList(this.backingOwnedInstanceRoles, element)
                || ReleaseFromList(this.backingOwnedInteractionFragments, element)
                || ReleaseFromList(this.backingOwnedMessages, element)
                || ReleaseFromList(this.backingOwnedMigratedElements, element)
                || ReleaseFromList(this.backingOwnedPropertyValueGroups, element)
                || ReleaseFromList(this.backingOwnedPropertyValues, element)
                || ReleaseFromList(this.backingOwnedScenarioRealization, element)
                || ReleaseFromList(this.backingOwnedTimeLapses, element)
                || ReleaseFromList(this.backingOwnedTraces, element);
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
