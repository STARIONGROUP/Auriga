// ------------------------------------------------------------------------------------------------
// <copyright file="IEdgeLabelLayout.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Reporting.Builders
{
    using System;

    using Auriga.Reporting.Model;

    /// <summary>
    /// Places the labels of an edge: its name, and the texts at its two ends. The builders call it for
    /// every edge, after the edge has its final route. Replace the default with
    /// <see cref="ReportingBuilder.UsingEdgeLabelLayout"/> to place the labels differently.
    /// </summary>
    /// <remarks>
    /// The builders are shared, so an implementation must be safe to call from several threads.
    /// </remarks>
    public interface IEdgeLabelLayout
    {
        /// <summary>
        /// Sets <see cref="Label.Center"/>, and the size where it is known, of the labels of an edge.
        /// The exporter places a label without a centre itself, on the line.
        /// </summary>
        /// <param name="edge">the edge, with its final route</param>
        /// <param name="isSequence">whether the edge belongs to a sequence diagram</param>
        /// <exception cref="ArgumentNullException">the edge is null</exception>
        void Apply(Edge edge, bool isSequence);
    }
}
