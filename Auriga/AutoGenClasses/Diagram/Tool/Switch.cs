// ------------------------------------------------------------------------------------------------
// <copyright file="Switch.cs" company="Starion Group S.A.">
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

namespace Auriga.Diagram.Viewpoint.Description.Tool
{
    /// <summary>
    /// Swich contains 1 or more Case and 1 Default Case. If no Case condition return true, Default Case is executed. If there are more Case condition who return true it's the first Condition Case true who is executed.
    /// </summary>
    public partial class Switch : Auriga.Core.AurigaElement, Auriga.Diagram.Viewpoint.Description.Tool.ISwitch
    {
        /// <summary>
        /// Gets the cases.
        /// </summary>
        public Auriga.Core.IContainerList<Auriga.Diagram.Viewpoint.Description.Tool.ICase> Cases => this.backingCases ??= new Auriga.Core.ContainerList<Auriga.Diagram.Viewpoint.Description.Tool.ICase>(this);

        /// <summary>
        /// Backing field for <see cref="Cases"/>.
        /// </summary>
        private Auriga.Core.IContainerList<Auriga.Diagram.Viewpoint.Description.Tool.ICase> backingCases;

        /// <summary>
        /// Gets or sets the default.
        /// </summary>
        public Auriga.Diagram.Viewpoint.Description.Tool.IDefault Default
        {
            get => this.backingDefault;
            set => this.SetContainedElement(ref this.backingDefault, value);
        }

        /// <summary>
        /// Backing field for <see cref="Default"/>.
        /// </summary>
        private Auriga.Diagram.Viewpoint.Description.Tool.IDefault backingDefault;

        /// <summary>
        /// Gets the elements directly contained by this <c>Switch</c>.
        /// </summary>
        /// <returns>the directly contained elements</returns>
        public override System.Collections.Generic.IEnumerable<Auriga.Core.IAurigaElement> QueryContainedElements()
        {
            foreach (var element in this.Cases)
            {
                yield return element;
            }

            if (this.Default != null)
            {
                yield return this.Default;
            }
        }

        /// <summary>
        /// Removes an element from the containment property or list of this <c>Switch</c> that holds it.
        /// </summary>
        /// <param name="element">the element to remove</param>
        /// <returns>true when it was found and removed</returns>
        internal override bool ReleaseContainedElement(Auriga.Core.IAurigaElement element)
        {
            return ReleaseFromList(this.backingCases, element)
                || ReleaseFromProperty(ref this.backingDefault, element);
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
