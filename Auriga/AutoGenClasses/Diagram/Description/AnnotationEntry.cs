// ------------------------------------------------------------------------------------------------
// <copyright file="AnnotationEntry.cs" company="Starion Group S.A.">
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
    /// Definition of the <c>AnnotationEntry</c> class.
    /// </summary>
    public partial class AnnotationEntry : Auriga.Core.AurigaElement, Auriga.Diagram.Viewpoint.Description.IAnnotationEntry
    {
        /// <summary>
        /// Gets or sets the data.
        /// </summary>
        public Auriga.Core.IAurigaElement Data
        {
            get => this.backingData;
            set => this.SetContainedElement(ref this.backingData, value);
        }

        /// <summary>
        /// Backing field for <see cref="Data"/>.
        /// </summary>
        private Auriga.Core.IAurigaElement backingData;

        /// <summary>
        /// Gets or sets the source.
        /// </summary>
        public string Source { get; set; }

        /// <summary>
        /// Gets or sets the uid.
        /// </summary>
        public string Uid { get; set; }

        /// <summary>
        /// Gets the elements directly contained by this <c>AnnotationEntry</c>.
        /// </summary>
        /// <returns>the directly contained elements</returns>
        public override System.Collections.Generic.IEnumerable<Auriga.Core.IAurigaElement> QueryContainedElements()
        {
            if (this.Data != null)
            {
                yield return this.Data;
            }
        }

        /// <summary>
        /// Removes an element from the containment property or list of this <c>AnnotationEntry</c> that holds it.
        /// </summary>
        /// <param name="element">the element to remove</param>
        /// <returns>true when it was found and removed</returns>
        internal override bool ReleaseContainedElement(Auriga.Core.IAurigaElement element)
        {
            return ReleaseFromProperty(ref this.backingData, element);
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
