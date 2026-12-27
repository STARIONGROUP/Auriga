// ------------------------------------------------------------------------------------------------
// <copyright file="SvgPictures.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Reporting.Drawing
{
    using System.IO;

    using SkiaSharp;

    using Svg;
    using Svg.Model;
    using Svg.Skia;

    /// <summary>
    /// Loads SVG documents that need not be trusted, such as an image of a project.
    /// </summary>
    internal static class SvgPictures
    {
        /// <summary>
        /// Loads an SVG document without following a reference to another file or a web address, in the
        /// document itself or in an SVG image inside it. Images that are embedded as <c>data:</c> URIs
        /// are drawn.
        /// </summary>
        /// <param name="document">the document to load into</param>
        /// <param name="stream">the content of the SVG</param>
        /// <returns>the picture, or <c>null</c> when there is none</returns>
        public static SKPicture? LoadWithoutExternalResources(this SKSvg document, Stream stream)
        {
            var options = new SvgDocumentLoadOptions { ExternalResources = SvgExternalResourcePolicy.SameDocumentAndDataOnly };

            return document.Load(stream, new SvgParameters(null, null, null, options));
        }
    }
}
