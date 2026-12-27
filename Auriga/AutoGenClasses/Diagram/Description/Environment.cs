// ------------------------------------------------------------------------------------------------
// <copyright file="Environment.cs" company="Starion Group S.A.">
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

namespace Auriga.Diagram.Viewpoint.Description
{
    /// <summary>
    /// Definition of the <c>Environment</c> class.
    /// </summary>
    public partial class Environment : Auriga.Core.AurigaElement, Auriga.Diagram.Viewpoint.Description.IEnvironment
    {
        /// <summary>
        /// Gets the default tools.
        /// </summary>
        public Auriga.Core.IContainerList<Auriga.Diagram.Viewpoint.Description.Tool.IToolEntry> DefaultTools => this.backingDefaultTools ??= new Auriga.Core.ContainerList<Auriga.Diagram.Viewpoint.Description.Tool.IToolEntry>(this);

        /// <summary>
        /// Backing field for <see cref="DefaultTools"/>.
        /// </summary>
        private Auriga.Core.IContainerList<Auriga.Diagram.Viewpoint.Description.Tool.IToolEntry> backingDefaultTools;

        /// <summary>
        /// Gets or sets the label border styles.
        /// </summary>
        public Auriga.Diagram.Viewpoint.Description.Style.ILabelBorderStyles LabelBorderStyles
        {
            get => this.backingLabelBorderStyles;
            set => this.SetContainedElement(ref this.backingLabelBorderStyles, value);
        }

        /// <summary>
        /// Backing field for <see cref="LabelBorderStyles"/>.
        /// </summary>
        private Auriga.Diagram.Viewpoint.Description.Style.ILabelBorderStyles backingLabelBorderStyles;

        /// <summary>
        /// Gets or sets the system colors.
        /// </summary>
        public Auriga.Diagram.Viewpoint.Description.ISytemColorsPalette SystemColors
        {
            get => this.backingSystemColors;
            set => this.SetContainedElement(ref this.backingSystemColors, value);
        }

        /// <summary>
        /// Backing field for <see cref="SystemColors"/>.
        /// </summary>
        private Auriga.Diagram.Viewpoint.Description.ISytemColorsPalette backingSystemColors;

        /// <summary>
        /// Gets the elements directly contained by this <c>Environment</c>.
        /// </summary>
        /// <returns>the directly contained elements</returns>
        public override System.Collections.Generic.IEnumerable<Auriga.Core.IAurigaElement> QueryContainedElements()
        {
            foreach (var element in this.DefaultTools)
            {
                yield return element;
            }

            if (this.LabelBorderStyles != null)
            {
                yield return this.LabelBorderStyles;
            }

            if (this.SystemColors != null)
            {
                yield return this.SystemColors;
            }
        }

        /// <summary>
        /// Removes an element from the containment property or list of this <c>Environment</c> that holds it.
        /// </summary>
        /// <param name="element">the element to remove</param>
        /// <returns>true when it was found and removed</returns>
        internal override bool ReleaseContainedElement(Auriga.Core.IAurigaElement element)
        {
            return ReleaseFromList(this.backingDefaultTools, element)
                || ReleaseFromProperty(ref this.backingLabelBorderStyles, element)
                || ReleaseFromProperty(ref this.backingSystemColors, element);
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
