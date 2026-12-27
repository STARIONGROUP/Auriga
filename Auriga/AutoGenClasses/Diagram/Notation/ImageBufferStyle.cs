// ------------------------------------------------------------------------------------------------
// <copyright file="ImageBufferStyle.cs" company="Starion Group S.A.">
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

namespace Auriga.Diagram.Notation
{
    /// <summary>
    /// Definition of the <c>ImageBufferStyle</c> class.
    /// </summary>
    public partial class ImageBufferStyle : Auriga.Core.AurigaElement, Auriga.Diagram.Notation.IImageBufferStyle
    {
        /// <summary>
        /// Gets or sets the anti alias.
        /// </summary>
        public bool? AntiAlias { get; set; } = true;

        /// <summary>
        /// Gets or sets the crop bound.
        /// </summary>
        public Auriga.Diagram.Notation.IBounds CropBound
        {
            get => this.backingCropBound;
            set => this.SetContainedElement(ref this.backingCropBound, value);
        }

        /// <summary>
        /// Backing field for <see cref="CropBound"/>.
        /// </summary>
        private Auriga.Diagram.Notation.IBounds backingCropBound;

        /// <summary>
        /// Gets or sets the image buffer.
        /// </summary>
        public Auriga.Diagram.Notation.IImage ImageBuffer
        {
            get => this.backingImageBuffer;
            set => this.SetContainedElement(ref this.backingImageBuffer, value);
        }

        /// <summary>
        /// Backing field for <see cref="ImageBuffer"/>.
        /// </summary>
        private Auriga.Diagram.Notation.IImage backingImageBuffer;

        /// <summary>
        /// Gets or sets the maintain aspect ratio.
        /// </summary>
        public bool? MaintainAspectRatio { get; set; } = true;

        /// <summary>
        /// Gets the elements directly contained by this <c>ImageBufferStyle</c>.
        /// </summary>
        /// <returns>the directly contained elements</returns>
        public override System.Collections.Generic.IEnumerable<Auriga.Core.IAurigaElement> QueryContainedElements()
        {
            if (this.CropBound != null)
            {
                yield return this.CropBound;
            }

            if (this.ImageBuffer != null)
            {
                yield return this.ImageBuffer;
            }
        }

        /// <summary>
        /// Removes an element from the containment property or list of this <c>ImageBufferStyle</c> that holds it.
        /// </summary>
        /// <param name="element">the element to remove</param>
        /// <returns>true when it was found and removed</returns>
        internal override bool ReleaseContainedElement(Auriga.Core.IAurigaElement element)
        {
            return ReleaseFromProperty(ref this.backingCropBound, element)
                || ReleaseFromProperty(ref this.backingImageBuffer, element);
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
