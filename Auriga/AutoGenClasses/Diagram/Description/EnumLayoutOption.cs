// ------------------------------------------------------------------------------------------------
// <copyright file="EnumLayoutOption.cs" company="Starion Group S.A.">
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
    /// Definition of the <c>EnumLayoutOption</c> class.
    /// </summary>
    public partial class EnumLayoutOption : Auriga.Core.AurigaElement, Auriga.Diagram.Diagram.Description.IEnumLayoutOption
    {
        /// <summary>
        /// Gets the choices.
        /// </summary>
        public Auriga.Core.IContainerList<Auriga.Diagram.Diagram.Description.IEnumLayoutValue> Choices => this.backingChoices ??= new Auriga.Core.ContainerList<Auriga.Diagram.Diagram.Description.IEnumLayoutValue>(this);

        /// <summary>
        /// Backing field for <see cref="Choices"/>.
        /// </summary>
        private Auriga.Core.IContainerList<Auriga.Diagram.Diagram.Description.IEnumLayoutValue> backingChoices;

        /// <summary>
        /// Gets the description.
        /// </summary>
        public string Description => default;

        /// <summary>
        /// Gets the label.
        /// </summary>
        public string Label => default;

        /// <summary>
        /// Gets the targets.
        /// </summary>
        public List<Auriga.Diagram.Diagram.Description.LayoutOptionTarget> Targets { get; } = new List<Auriga.Diagram.Diagram.Description.LayoutOptionTarget>();

        /// <summary>
        /// Gets or sets the value.
        /// </summary>
        public Auriga.Diagram.Diagram.Description.IEnumLayoutValue Value
        {
            get => this.backingValue;
            set => this.SetContainedElement(ref this.backingValue, value);
        }

        /// <summary>
        /// Backing field for <see cref="Value"/>.
        /// </summary>
        private Auriga.Diagram.Diagram.Description.IEnumLayoutValue backingValue;

        /// <summary>
        /// Gets the elements directly contained by this <c>EnumLayoutOption</c>.
        /// </summary>
        /// <returns>the directly contained elements</returns>
        public override System.Collections.Generic.IEnumerable<Auriga.Core.IAurigaElement> QueryContainedElements()
        {
            foreach (var element in this.Choices)
            {
                yield return element;
            }

            if (this.Value != null)
            {
                yield return this.Value;
            }
        }

        /// <summary>
        /// Removes an element from the containment property or list of this <c>EnumLayoutOption</c> that holds it.
        /// </summary>
        /// <param name="element">the element to remove</param>
        /// <returns>true when it was found and removed</returns>
        internal override bool ReleaseContainedElement(Auriga.Core.IAurigaElement element)
        {
            return ReleaseFromList(this.backingChoices, element)
                || ReleaseFromProperty(ref this.backingValue, element);
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
