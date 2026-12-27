// ------------------------------------------------------------------------------------------------
// <copyright file="Threat.cs" company="Starion Group S.A.">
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

namespace Auriga.Model.Cybersecurity
{
    using System.Collections.Generic;
    using System.Linq;

    /// <summary>
    /// Definition of the <c>Threat</c> class.
    /// </summary>
    public partial class Threat : Auriga.Core.AurigaElement, Auriga.Model.Cybersecurity.IThreat
    {
        /// <summary>
        /// Gets the abstract capability extension points.
        /// </summary>
        public Auriga.Core.IContainerList<Auriga.Model.Interaction.IAbstractCapabilityExtensionPoint> AbstractCapabilityExtensionPoints => this.backingAbstractCapabilityExtensionPoints ??= new Auriga.Core.ContainerList<Auriga.Model.Interaction.IAbstractCapabilityExtensionPoint>(this);

        /// <summary>
        /// Backing field for <see cref="AbstractCapabilityExtensionPoints"/>.
        /// </summary>
        private Auriga.Core.IContainerList<Auriga.Model.Interaction.IAbstractCapabilityExtensionPoint> backingAbstractCapabilityExtensionPoints;

        /// <summary>
        /// Gets the addressed by.
        /// </summary>
        public List<Auriga.Model.Cs.IComponent> AddressedBy { get; } = new List<Auriga.Model.Cs.IComponent>();

        /// <summary>
        /// Gets the applied property value groups.
        /// </summary>
        public List<Auriga.Model.Capellacore.IPropertyValueGroup> AppliedPropertyValueGroups { get; } = new List<Auriga.Model.Capellacore.IPropertyValueGroup>();

        /// <summary>
        /// Gets the applied property values.
        /// </summary>
        public List<Auriga.Model.Capellacore.IAbstractPropertyValue> AppliedPropertyValues { get; } = new List<Auriga.Model.Capellacore.IAbstractPropertyValue>();

        /// <summary>
        /// Gets the available in states.
        /// </summary>
        public List<Auriga.Model.Capellacommon.IState> AvailableInStates { get; } = new List<Auriga.Model.Capellacommon.IState>();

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
        /// Gets the extended abstract capabilities.
        /// </summary>
        public IEnumerable<Auriga.Model.Interaction.IAbstractCapability> ExtendedAbstractCapabilities => Enumerable.Empty<Auriga.Model.Interaction.IAbstractCapability>();

        /// <summary>
        /// Gets the extending.
        /// </summary>
        public IEnumerable<Auriga.Model.Interaction.IAbstractCapabilityExtend> Extending => Enumerable.Empty<Auriga.Model.Interaction.IAbstractCapabilityExtend>();

        /// <summary>
        /// Gets the extending abstract capabilities.
        /// </summary>
        public IEnumerable<Auriga.Model.Interaction.IAbstractCapability> ExtendingAbstractCapabilities => Enumerable.Empty<Auriga.Model.Interaction.IAbstractCapability>();

        /// <summary>
        /// Gets the extends.
        /// </summary>
        public Auriga.Core.IContainerList<Auriga.Model.Interaction.IAbstractCapabilityExtend> Extends => this.backingExtends ??= new Auriga.Core.ContainerList<Auriga.Model.Interaction.IAbstractCapabilityExtend>(this);

        /// <summary>
        /// Backing field for <see cref="Extends"/>.
        /// </summary>
        private Auriga.Core.IContainerList<Auriga.Model.Interaction.IAbstractCapabilityExtend> backingExtends;

        /// <summary>
        /// Gets the features.
        /// </summary>
        public List<Auriga.Model.Capellacore.IEnumerationPropertyLiteral> Features { get; } = new List<Auriga.Model.Capellacore.IEnumerationPropertyLiteral>();

        /// <summary>
        /// Gets the included abstract capabilities.
        /// </summary>
        public IEnumerable<Auriga.Model.Interaction.IAbstractCapability> IncludedAbstractCapabilities => Enumerable.Empty<Auriga.Model.Interaction.IAbstractCapability>();

        /// <summary>
        /// Gets the includes.
        /// </summary>
        public Auriga.Core.IContainerList<Auriga.Model.Interaction.IAbstractCapabilityInclude> Includes => this.backingIncludes ??= new Auriga.Core.ContainerList<Auriga.Model.Interaction.IAbstractCapabilityInclude>(this);

        /// <summary>
        /// Backing field for <see cref="Includes"/>.
        /// </summary>
        private Auriga.Core.IContainerList<Auriga.Model.Interaction.IAbstractCapabilityInclude> backingIncludes;

        /// <summary>
        /// Gets the including.
        /// </summary>
        public IEnumerable<Auriga.Model.Interaction.IAbstractCapabilityInclude> Including => Enumerable.Empty<Auriga.Model.Interaction.IAbstractCapabilityInclude>();

        /// <summary>
        /// Gets the including abstract capabilities.
        /// </summary>
        public IEnumerable<Auriga.Model.Interaction.IAbstractCapability> IncludingAbstractCapabilities => Enumerable.Empty<Auriga.Model.Interaction.IAbstractCapability>();

        /// <summary>
        /// Gets the incoming capability allocation.
        /// </summary>
        public IEnumerable<Auriga.Model.Interaction.IAbstractCapabilityRealization> IncomingCapabilityAllocation => Enumerable.Empty<Auriga.Model.Interaction.IAbstractCapabilityRealization>();

        /// <summary>
        /// Gets the incoming traces.
        /// </summary>
        public IEnumerable<Auriga.Model.Modellingcore.IAbstractTrace> IncomingTraces => Enumerable.Empty<Auriga.Model.Modellingcore.IAbstractTrace>();

        /// <summary>
        /// Gets the involved abstract functions.
        /// </summary>
        public IEnumerable<Auriga.Model.Fa.IAbstractFunction> InvolvedAbstractFunctions => Enumerable.Empty<Auriga.Model.Fa.IAbstractFunction>();

        /// <summary>
        /// Gets the involved functional chains.
        /// </summary>
        public IEnumerable<Auriga.Model.Fa.IFunctionalChain> InvolvedFunctionalChains => Enumerable.Empty<Auriga.Model.Fa.IFunctionalChain>();

        /// <summary>
        /// Gets the involved involvements.
        /// </summary>
        public IEnumerable<Auriga.Model.Capellacore.IInvolvement> InvolvedInvolvements => Enumerable.Empty<Auriga.Model.Capellacore.IInvolvement>();

        /// <summary>
        /// Gets or sets the kind.
        /// </summary>
        public Auriga.Model.Capellacore.IEnumerationPropertyLiteral Kind { get; set; }

        /// <summary>
        /// Gets or sets the level.
        /// </summary>
        public int? Level { get; set; }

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
        /// Gets the outgoing capability allocation.
        /// </summary>
        public IEnumerable<Auriga.Model.Interaction.IAbstractCapabilityRealization> OutgoingCapabilityAllocation => Enumerable.Empty<Auriga.Model.Interaction.IAbstractCapabilityRealization>();

        /// <summary>
        /// Gets the outgoing traces.
        /// </summary>
        public IEnumerable<Auriga.Model.Modellingcore.IAbstractTrace> OutgoingTraces => Enumerable.Empty<Auriga.Model.Modellingcore.IAbstractTrace>();

        /// <summary>
        /// Gets the owned abstract capability realizations.
        /// </summary>
        public Auriga.Core.IContainerList<Auriga.Model.Interaction.IAbstractCapabilityRealization> OwnedAbstractCapabilityRealizations => this.backingOwnedAbstractCapabilityRealizations ??= new Auriga.Core.ContainerList<Auriga.Model.Interaction.IAbstractCapabilityRealization>(this);

        /// <summary>
        /// Backing field for <see cref="OwnedAbstractCapabilityRealizations"/>.
        /// </summary>
        private Auriga.Core.IContainerList<Auriga.Model.Interaction.IAbstractCapabilityRealization> backingOwnedAbstractCapabilityRealizations;

        /// <summary>
        /// Gets the owned abstract function abstract capability involvements.
        /// </summary>
        public Auriga.Core.IContainerList<Auriga.Model.Interaction.IAbstractFunctionAbstractCapabilityInvolvement> OwnedAbstractFunctionAbstractCapabilityInvolvements => this.backingOwnedAbstractFunctionAbstractCapabilityInvolvements ??= new Auriga.Core.ContainerList<Auriga.Model.Interaction.IAbstractFunctionAbstractCapabilityInvolvement>(this);

        /// <summary>
        /// Backing field for <see cref="OwnedAbstractFunctionAbstractCapabilityInvolvements"/>.
        /// </summary>
        private Auriga.Core.IContainerList<Auriga.Model.Interaction.IAbstractFunctionAbstractCapabilityInvolvement> backingOwnedAbstractFunctionAbstractCapabilityInvolvements;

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
        /// Gets the owned functional chain abstract capability involvements.
        /// </summary>
        public Auriga.Core.IContainerList<Auriga.Model.Interaction.IFunctionalChainAbstractCapabilityInvolvement> OwnedFunctionalChainAbstractCapabilityInvolvements => this.backingOwnedFunctionalChainAbstractCapabilityInvolvements ??= new Auriga.Core.ContainerList<Auriga.Model.Interaction.IFunctionalChainAbstractCapabilityInvolvement>(this);

        /// <summary>
        /// Backing field for <see cref="OwnedFunctionalChainAbstractCapabilityInvolvements"/>.
        /// </summary>
        private Auriga.Core.IContainerList<Auriga.Model.Interaction.IFunctionalChainAbstractCapabilityInvolvement> backingOwnedFunctionalChainAbstractCapabilityInvolvements;

        /// <summary>
        /// Gets the owned functional chains.
        /// </summary>
        public Auriga.Core.IContainerList<Auriga.Model.Fa.IFunctionalChain> OwnedFunctionalChains => this.backingOwnedFunctionalChains ??= new Auriga.Core.ContainerList<Auriga.Model.Fa.IFunctionalChain>(this);

        /// <summary>
        /// Backing field for <see cref="OwnedFunctionalChains"/>.
        /// </summary>
        private Auriga.Core.IContainerList<Auriga.Model.Fa.IFunctionalChain> backingOwnedFunctionalChains;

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
        /// Gets the owned scenarios.
        /// </summary>
        public Auriga.Core.IContainerList<Auriga.Model.Interaction.IScenario> OwnedScenarios => this.backingOwnedScenarios ??= new Auriga.Core.ContainerList<Auriga.Model.Interaction.IScenario>(this);

        /// <summary>
        /// Backing field for <see cref="OwnedScenarios"/>.
        /// </summary>
        private Auriga.Core.IContainerList<Auriga.Model.Interaction.IScenario> backingOwnedScenarios;

        /// <summary>
        /// Gets the owned threat applications.
        /// </summary>
        public Auriga.Core.IContainerList<Auriga.Model.Cybersecurity.IThreatApplication> OwnedThreatApplications => this.backingOwnedThreatApplications ??= new Auriga.Core.ContainerList<Auriga.Model.Cybersecurity.IThreatApplication>(this);

        /// <summary>
        /// Backing field for <see cref="OwnedThreatApplications"/>.
        /// </summary>
        private Auriga.Core.IContainerList<Auriga.Model.Cybersecurity.IThreatApplication> backingOwnedThreatApplications;

        /// <summary>
        /// Gets the owned threat involvements.
        /// </summary>
        public Auriga.Core.IContainerList<Auriga.Model.Cybersecurity.IThreatInvolvement> OwnedThreatInvolvements => this.backingOwnedThreatInvolvements ??= new Auriga.Core.ContainerList<Auriga.Model.Cybersecurity.IThreatInvolvement>(this);

        /// <summary>
        /// Backing field for <see cref="OwnedThreatInvolvements"/>.
        /// </summary>
        private Auriga.Core.IContainerList<Auriga.Model.Cybersecurity.IThreatInvolvement> backingOwnedThreatInvolvements;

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
        /// Gets or sets the rationale.
        /// </summary>
        public string Rationale { get; set; }

        /// <summary>
        /// Gets the realized threats.
        /// </summary>
        public IEnumerable<Auriga.Model.Cybersecurity.IThreat> RealizedThreats => Enumerable.Empty<Auriga.Model.Cybersecurity.IThreat>();

        /// <summary>
        /// Gets the realizing threats.
        /// </summary>
        public IEnumerable<Auriga.Model.Cybersecurity.IThreat> RealizingThreats => Enumerable.Empty<Auriga.Model.Cybersecurity.IThreat>();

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
        /// Gets the sub.
        /// </summary>
        public IEnumerable<Auriga.Model.Interaction.IAbstractCapability> Sub => Enumerable.Empty<Auriga.Model.Interaction.IAbstractCapability>();

        /// <summary>
        /// Gets the sub generalizations.
        /// </summary>
        public IEnumerable<Auriga.Model.Interaction.IAbstractCapabilityGeneralization> SubGeneralizations => Enumerable.Empty<Auriga.Model.Interaction.IAbstractCapabilityGeneralization>();

        /// <summary>
        /// Gets or sets the summary.
        /// </summary>
        public string Summary { get; set; }

        /// <summary>
        /// Gets the super.
        /// </summary>
        public IEnumerable<Auriga.Model.Interaction.IAbstractCapability> Super => Enumerable.Empty<Auriga.Model.Interaction.IAbstractCapability>();

        /// <summary>
        /// Gets the super generalizations.
        /// </summary>
        public Auriga.Core.IContainerList<Auriga.Model.Interaction.IAbstractCapabilityGeneralization> SuperGeneralizations => this.backingSuperGeneralizations ??= new Auriga.Core.ContainerList<Auriga.Model.Interaction.IAbstractCapabilityGeneralization>(this);

        /// <summary>
        /// Backing field for <see cref="SuperGeneralizations"/>.
        /// </summary>
        private Auriga.Core.IContainerList<Auriga.Model.Interaction.IAbstractCapabilityGeneralization> backingSuperGeneralizations;

        /// <summary>
        /// Gets or sets the visible in doc.
        /// </summary>
        public bool? VisibleInDoc { get; set; } = true;

        /// <summary>
        /// Gets or sets the visible in l m.
        /// </summary>
        public bool? VisibleInLM { get; set; } = true;

        /// <summary>
        /// Gets the elements directly contained by this <c>Threat</c>.
        /// </summary>
        /// <returns>the directly contained elements</returns>
        public override System.Collections.Generic.IEnumerable<Auriga.Core.IAurigaElement> QueryContainedElements()
        {
            foreach (var element in this.AbstractCapabilityExtensionPoints)
            {
                yield return element;
            }

            foreach (var element in this.Extends)
            {
                yield return element;
            }

            foreach (var element in this.Includes)
            {
                yield return element;
            }

            foreach (var element in this.NamingRules)
            {
                yield return element;
            }

            foreach (var element in this.OwnedAbstractCapabilityRealizations)
            {
                yield return element;
            }

            foreach (var element in this.OwnedAbstractFunctionAbstractCapabilityInvolvements)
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

            foreach (var element in this.OwnedFunctionalChainAbstractCapabilityInvolvements)
            {
                yield return element;
            }

            foreach (var element in this.OwnedFunctionalChains)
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

            foreach (var element in this.OwnedScenarios)
            {
                yield return element;
            }

            foreach (var element in this.OwnedThreatApplications)
            {
                yield return element;
            }

            foreach (var element in this.OwnedThreatInvolvements)
            {
                yield return element;
            }

            foreach (var element in this.OwnedTraces)
            {
                yield return element;
            }

            foreach (var element in this.SuperGeneralizations)
            {
                yield return element;
            }
        }

        /// <summary>
        /// Removes an element from the containment property or list of this <c>Threat</c> that holds it.
        /// </summary>
        /// <param name="element">the element to remove</param>
        /// <returns>true when it was found and removed</returns>
        internal override bool ReleaseContainedElement(Auriga.Core.IAurigaElement element)
        {
            return ReleaseFromList(this.backingAbstractCapabilityExtensionPoints, element)
                || ReleaseFromList(this.backingExtends, element)
                || ReleaseFromList(this.backingIncludes, element)
                || ReleaseFromList(this.backingNamingRules, element)
                || ReleaseFromList(this.backingOwnedAbstractCapabilityRealizations, element)
                || ReleaseFromList(this.backingOwnedAbstractFunctionAbstractCapabilityInvolvements, element)
                || ReleaseFromList(this.backingOwnedConstraints, element)
                || ReleaseFromList(this.backingOwnedEnumerationPropertyTypes, element)
                || ReleaseFromList(this.backingOwnedExtensions, element)
                || ReleaseFromList(this.backingOwnedFunctionalChainAbstractCapabilityInvolvements, element)
                || ReleaseFromList(this.backingOwnedFunctionalChains, element)
                || ReleaseFromList(this.backingOwnedMigratedElements, element)
                || ReleaseFromList(this.backingOwnedPropertyValueGroups, element)
                || ReleaseFromList(this.backingOwnedPropertyValuePkgs, element)
                || ReleaseFromList(this.backingOwnedPropertyValues, element)
                || ReleaseFromList(this.backingOwnedScenarios, element)
                || ReleaseFromList(this.backingOwnedThreatApplications, element)
                || ReleaseFromList(this.backingOwnedThreatInvolvements, element)
                || ReleaseFromList(this.backingOwnedTraces, element)
                || ReleaseFromList(this.backingSuperGeneralizations, element);
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
