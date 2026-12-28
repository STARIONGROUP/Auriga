// ------------------------------------------------------------------------------------------------
// <copyright file="IReferenceResolver.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Xmi.Core.ReferenceResolver
{
    using System.Collections.Generic;
    using System.Threading;

    using Auriga.Xmi.Core.Cache;

    /// <summary>
    /// The second pass of the XMI read: once every element has been instantiated and cached, the
    /// resolver turns the <c>#id</c> references collected on each element into object references
    /// (the uml4net <c>Assembler.Synchronize</c> step).
    /// </summary>
    public interface IReferenceResolver
    {
        /// <summary>
        /// Resolves every deferred single- and multi-valued reference of
        /// <see cref="IXmiElementCache.AllElements">every element that was read</see>, returning the
        /// references that could not be resolved (dangling references) so the caller can report them without
        /// the load being aborted by the first one. Every reference that does resolve is added to the <see cref="Auriga.Core.IAurigaElement.ResolvedReferences"/> of its element, which the
        /// writer needs to see that it was changed later.
        /// </summary>
        /// <param name="cache">the cache holding all instantiated elements</param>
        /// <returns>the dangling references; empty when every reference resolved</returns>
        /// <exception cref="InvalidModelException">
        /// an element refers, as its content, to an element it cannot contain, such as one that contains it
        /// </exception>
        IReadOnlyList<UnresolvedReference> Resolve(IXmiElementCache cache);

        /// <summary>
        /// Resolves the references as <see cref="Resolve(IXmiElementCache)"/> does, until the token is
        /// cancelled. It reads nothing, so it is not asynchronous. An implementation that does not have this
        /// method can only be cancelled before it starts.
        /// </summary>
        /// <param name="cache">the cache holding all instantiated elements</param>
        /// <param name="cancellationToken">the token that cancels the resolution</param>
        /// <returns>the dangling references; empty when every reference resolved</returns>
        /// <exception cref="InvalidModelException">
        /// an element refers, as its content, to an element it cannot contain, such as one that contains it
        /// </exception>
        /// <exception cref="System.OperationCanceledException">thrown when <paramref name="cancellationToken"/> is cancelled</exception>
        IReadOnlyList<UnresolvedReference> Resolve(IXmiElementCache cache, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            return this.Resolve(cache);
        }
    }
}
