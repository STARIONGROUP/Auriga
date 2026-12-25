// ------------------------------------------------------------------------------------------------
// <copyright file="IStackLayout.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Reporting.Builders
{
    using Auriga.Reporting.Model;

    /// <summary>
    /// Lays out a titled container whose compartments are stacked below its title, such as a state
    /// with its regions. The builders call it while they size the boxes, after the contents of the
    /// container have their sizes. Replace the default with
    /// <see cref="ReportingBuilder.UsingStackLayout"/> to lay such containers out differently.
    /// </summary>
    /// <remarks>
    /// The builders are shared, so an implementation must be safe to call from several threads.
    /// </remarks>
    public interface IStackLayout
    {
        /// <summary>
        /// Whether a box is a titled container with compartments stacked below the title.
        /// </summary>
        /// <param name="box">the box</param>
        /// <returns>true when <see cref="Apply"/> lays the box out</returns>
        bool AppliesTo(Box box);

        /// <summary>
        /// Sizes the box and places its compartments below the title, each with its contents. The
        /// contents must have their sizes already.
        /// </summary>
        /// <param name="box">the container to lay out, which <see cref="AppliesTo"/> accepts</param>
        void Apply(Box box);

        /// <summary>
        /// The height of the band that holds the title of a container. A class box, with its title
        /// above its rows, uses it too.
        /// </summary>
        /// <param name="fontSize">the title's font size, in points</param>
        /// <param name="lines">the number of lines the title takes</param>
        /// <returns>the height, in pixels</returns>
        double TitleHeight(double fontSize, int lines);
    }
}
