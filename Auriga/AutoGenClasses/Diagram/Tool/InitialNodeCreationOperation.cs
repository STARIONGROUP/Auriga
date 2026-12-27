// ------------------------------------------------------------------------------------------------
// <copyright file="InitialNodeCreationOperation.cs" company="Starion Group S.A.">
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
    /// Definition of the <c>InitialNodeCreationOperation</c> class.
    /// </summary>
    public partial class InitialNodeCreationOperation : Auriga.Core.AurigaElement, Auriga.Diagram.Viewpoint.Description.Tool.IInitialNodeCreationOperation
    {
        /// <summary>
        /// Gets or sets the first model operations.
        /// </summary>
        public Auriga.Diagram.Viewpoint.Description.Tool.IModelOperation FirstModelOperations
        {
            get => this.backingFirstModelOperations;
            set => this.SetContainedElement(ref this.backingFirstModelOperations, value);
        }

        /// <summary>
        /// Backing field for <see cref="FirstModelOperations"/>.
        /// </summary>
        private Auriga.Diagram.Viewpoint.Description.Tool.IModelOperation backingFirstModelOperations;

        /// <summary>
        /// Gets the elements directly contained by this <c>InitialNodeCreationOperation</c>.
        /// </summary>
        /// <returns>the directly contained elements</returns>
        public override System.Collections.Generic.IEnumerable<Auriga.Core.IAurigaElement> QueryContainedElements()
        {
            if (this.FirstModelOperations != null)
            {
                yield return this.FirstModelOperations;
            }
        }

        /// <summary>
        /// Removes an element from the containment property or list of this <c>InitialNodeCreationOperation</c> that holds it.
        /// </summary>
        /// <param name="element">the element to remove</param>
        /// <returns>true when it was found and removed</returns>
        internal override bool ReleaseContainedElement(Auriga.Core.IAurigaElement element)
        {
            return ReleaseFromProperty(ref this.backingFirstModelOperations, element);
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
