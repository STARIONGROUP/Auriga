// ------------------------------------------------------------------------------------------------
// <copyright file="IImageMetrics.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Reporting.Drawing
{
    /// <summary>
    /// Measures images. The builders use it to give a node that is drawn as an image the proportions
    /// of that image.
    /// </summary>
    /// <remarks>
    /// The services that use an implementation are shared, so it must be safe to call from several
    /// threads.
    /// </remarks>
    public interface IImageMetrics
    {
        /// <summary>
        /// The size of an image that is not scaled.
        /// </summary>
        /// <param name="imagePath">the persisted workspace-image path</param>
        /// <returns>
        /// the width and height, in whole pixels, or <c>null</c> when the image is not known or has no
        /// proportions of its own
        /// </returns>
        (int Width, int Height)? Size(string imagePath);
    }
}
