// ------------------------------------------------------------------------------------------------
// <copyright file="ShapeKind.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Reporting.Model
{
    /// <summary>
    /// The resolved outline shape of a box, mapped from the concrete Sirius node style: an
    /// <c>Ellipse</c> or <c>Dot</c> style renders as an ellipse (e.g. the states on a sequence
    /// diagram's lifelines), a <c>Lozenge</c> style as a diamond (a state machine's choice
    /// pseudo-state), every other style as a rectangle.
    /// </summary>
    public enum ShapeKind
    {
        /// <summary>
        /// A rectangular outline.
        /// </summary>
        Rectangle,

        /// <summary>
        /// An elliptic outline filling the box's bounds.
        /// </summary>
        Ellipse,

        /// <summary>
        /// A line through the box's center along its longer axis, without the rectangle's end
        /// caps — vertical for a sequence diagram's lifeline, horizontal for its end-of-lifeline
        /// tick.
        /// </summary>
        Line,

        /// <summary>
        /// A diamond (rhombus) inscribed in the box's bounds — a Sirius <c>Lozenge</c> style, as a
        /// state machine's choice pseudo-state.
        /// </summary>
        Diamond,

        /// <summary>
        /// A rectangle with a folded top-right corner — the dog-ear a GMF sticky note draws.
        /// </summary>
        Note,

        /// <summary>
        /// Nothing is drawn for the box itself, whatever its style. It still has a position and a
        /// size, to which its edges attach — a port that is collapsed in Capella. Its label, if it
        /// has one, is drawn — a text that is not on a note.
        /// </summary>
        None,
    }
}
