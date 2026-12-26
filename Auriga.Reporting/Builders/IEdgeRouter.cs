// ------------------------------------------------------------------------------------------------
// <copyright file="IEdgeRouter.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Reporting.Builders
{
    using System;
    using System.Collections.Generic;

    using Auriga.Reporting.Model;

    using NotationModel = Auriga.Diagram.Notation;

    /// <summary>
    /// Calculates the routes of the edges of a diagram. The builders call it after every box has its
    /// final position and size. Replace the default with <see cref="ReportingBuilder.UsingEdgeRouter"/>
    /// to route edges differently.
    /// </summary>
    /// <remarks>
    /// The <see cref="SequenceDiagramBuilder"/> replaces the route of a message between two lifelines
    /// by a horizontal line at the height of the message. The <see cref="IEdgeLabelLayout"/> places
    /// the labels of an edge along its final route. The builders are shared, so an implementation must
    /// be safe to call from several threads.
    /// </remarks>
    public interface IEdgeRouter
    {
        /// <summary>
        /// The route of one edge, as absolute points from its source to its target.
        /// </summary>
        /// <param name="notationEdge">the notation edge, with the persisted anchors and bendpoints; its element carries the routing style</param>
        /// <param name="source">the source box, or <c>null</c> when that end is not on a box</param>
        /// <param name="target">the target box, or <c>null</c> when that end is not on a box</param>
        /// <param name="representationId">the uid of the diagram, to name it in the log</param>
        /// <returns>the route, which is empty when the edge cannot be drawn</returns>
        /// <exception cref="ArgumentNullException">the notation edge is null</exception>
        IReadOnlyList<Point> Route(NotationModel.IEdge notationEdge, Box? source, Box? target, string? representationId);

        /// <summary>
        /// Lets the edges of a tree that lead to the same parent share one line into it. It is called
        /// once per diagram, when every edge has its route, before <see cref="SeparateCoincidentEdges"/>.
        /// </summary>
        /// <param name="edges">the edges of the diagram, of which the routes may be replaced</param>
        /// <exception cref="ArgumentNullException">the edges are null</exception>
        void AlignTreeEdges(IReadOnlyList<Edge> edges);

        /// <summary>
        /// Moves edges that would be drawn on top of each other apart. It is called once per diagram,
        /// when every edge has its route.
        /// </summary>
        /// <param name="edges">the edges of the diagram, of which the routes may be replaced</param>
        /// <exception cref="ArgumentNullException">the edges are null</exception>
        void SeparateCoincidentEdges(IReadOnlyList<Edge> edges);
    }
}
