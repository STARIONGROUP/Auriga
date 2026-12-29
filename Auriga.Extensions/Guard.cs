// ------------------------------------------------------------------------------------------------
// <copyright file="Guard.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Extensions
{
    using System;

    /// <summary>
    /// Checks the arguments of the extension methods.
    /// </summary>
    internal static class Guard
    {
        /// <summary>
        /// Throws when an argument is <c>null</c>.
        /// </summary>
        /// <param name="argument">the argument</param>
        /// <param name="name">the name of the parameter</param>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="argument"/> is <c>null</c></exception>
        public static void NotNull(object? argument, string name)
        {
            if (argument is null)
            {
                throw new ArgumentNullException(name);
            }
        }
    }
}
