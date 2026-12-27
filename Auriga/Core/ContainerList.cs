// ------------------------------------------------------------------------------------------------
// <copyright file="ContainerList.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Core
{
    using System;
    using System.Collections.Generic;
    using System.Collections.ObjectModel;
    using System.Linq;

    /// <summary>
    /// Default <see cref="IContainerList{T}"/> implementation. Every element added is re-parented to the
    /// <see cref="Owner"/> by setting its <see cref="IAurigaElement.Container"/>; removed elements have
    /// their container reset to <c>null</c>. It derives from <see cref="Collection{T}"/> and maintains the
    /// back-reference in the protected <see cref="Collection{T}.InsertItem"/>, <see cref="Collection{T}.SetItem"/>,
    /// <see cref="Collection{T}.RemoveItem"/> and <see cref="Collection{T}.ClearItems"/> hooks, so every
    /// mutation path — <c>Add</c>, <c>Insert</c>, the indexer, <c>Remove</c>, <c>RemoveAt</c>, <c>Clear</c>,
    /// and the non-generic <see cref="System.Collections.IList"/> members — maintains it, and it cannot be
    /// bypassed through a base-interface reference (unlike a <c>List{T}</c>-with-<c>new</c> design).
    ///
    /// <para><b>Ownership is exclusive, and adding moves.</b> Containment is a single-parent relationship, so
    /// an element that another property or list of the model holds is removed from there when it is added
    /// here, as EMF does. A list with an element that is moved changes, so go through a copy of it when you
    /// move its elements one by one; <see cref="AddRange"/> does that itself. An element whose
    /// <see cref="IAurigaElement.Container"/> does not hold it in one of its properties, for example because it
    /// is in a list that was created on its own, cannot be removed from there: <see cref="InsertItem"/> and
    /// <see cref="SetItem"/> throw an <see cref="InvalidOperationException"/>. See
    /// <see href="https://github.com/STARIONGROUP/Auriga/wiki/Containment-List">Containment List</see>.</para>
    /// </summary>
    /// <typeparam name="T">the element type, an <see cref="IAurigaElement"/></typeparam>
    public class ContainerList<T> : Collection<T>, IContainerList<T> where T : class, IAurigaElement
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ContainerList{T}"/> class.
        /// </summary>
        /// <param name="owner">the element that owns this containment list</param>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="owner"/> is <c>null</c></exception>
        public ContainerList(IAurigaElement owner)
        {
            this.Owner = owner ?? throw new ArgumentNullException(nameof(owner));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ContainerList{T}"/> class from an existing list.
        /// </summary>
        /// <param name="containerList">the list whose elements are copied</param>
        /// <param name="owner">the element that owns this containment list</param>
        /// <param name="updateContaineeContainer">
        /// when <c>true</c>, every element is removed from the property or list of the model that holds it, and
        /// its <see cref="IAurigaElement.Container"/> is set to <paramref name="owner"/>; the default is
        /// <c>false</c>
        /// </param>
        /// <exception cref="ArgumentNullException">
        /// thrown when <paramref name="containerList"/> or <paramref name="owner"/> is <c>null</c>
        /// </exception>
        /// <exception cref="InvalidOperationException">
        /// thrown when <paramref name="updateContaineeContainer"/> is <c>true</c> and one of the elements is
        /// <paramref name="owner"/> or contains it; no element has a new container then
        /// </exception>
        public ContainerList(IContainerList<T> containerList, IAurigaElement owner, bool updateContaineeContainer = false)
            : base(new List<T>(containerList ?? throw new ArgumentNullException(nameof(containerList))))
        {
            this.Owner = owner ?? throw new ArgumentNullException(nameof(owner));

            if (!updateContaineeContainer)
            {
                return;
            }

            for (IAurigaElement? ancestor = this.Owner; ancestor != null; ancestor = ancestor.Container)
            {
                if (this.Any(element => ReferenceEquals(element, ancestor)))
                {
                    throw new InvalidOperationException($"The element '{ancestor.Id}' cannot be contained in itself, directly or through the elements it contains.");
                }
            }

            foreach (var element in this)
            {
                AurigaElement.TryRelease(element, this.Owner);
                element.Container = this.Owner;
            }
        }

        /// <summary>
        /// Gets the element that owns this containment list.
        /// </summary>
        public IAurigaElement Owner { get; }

        /// <summary>
        /// Adds a range of elements, setting each element's <see cref="IAurigaElement.Container"/> to the <see cref="Owner"/>.
        /// </summary>
        /// <param name="elements">the elements to add, which can be another containment list: its elements are moved</param>
        /// <exception cref="ArgumentNullException">
        /// thrown when <paramref name="elements"/> is <c>null</c> or contains <c>null</c>
        /// </exception>
        /// <exception cref="InvalidOperationException">
        /// thrown when one of the elements cannot be added, see <see cref="InsertItem"/>; no element is added or
        /// moved then
        /// </exception>
        public void AddRange(IEnumerable<T> elements)
        {
            if (elements == null)
            {
                throw new ArgumentNullException(nameof(elements));
            }

            // Adding an element removes it from the list it is in, which can be the one that is passed.
            var range = elements.ToList();
            this.ValidateRange(range);

            foreach (var element in range)
            {
                this.Add(element);
            }
        }

        /// <summary>
        /// Moves the element at <paramref name="oldIndex"/> to <paramref name="newIndex"/> within this list.
        /// Because the element stays in the same list its <see cref="IAurigaElement.Container"/> is left
        /// unchanged (the owner does not change), so this is the supported way to reorder a containment
        /// feature — the indexer set replaces the element at a position, it does not move one.
        /// </summary>
        /// <param name="oldIndex">the current zero-based index of the element</param>
        /// <param name="newIndex">the zero-based index to move it to</param>
        /// <exception cref="ArgumentOutOfRangeException">
        /// thrown when <paramref name="oldIndex"/> or <paramref name="newIndex"/> is outside the list bounds
        /// </exception>
        public void Move(int oldIndex, int newIndex)
        {
            if (oldIndex < 0 || oldIndex >= this.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(oldIndex));
            }

            if (newIndex < 0 || newIndex >= this.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(newIndex));
            }

            if (oldIndex == newIndex)
            {
                return;
            }

            // Reorder through the base Collection<T> hooks, not the overridden ones: the element keeps its
            // container (the owner is unchanged), so the re-parenting and the ownership/duplicate guards of
            // RemoveItem/InsertItem must not run.
            var item = this[oldIndex];
            base.RemoveItem(oldIndex);
            base.InsertItem(newIndex, item);
        }

        /// <summary>
        /// Removes the first occurrence of an element, resetting its container via the removal hook and
        /// rejecting a <c>null</c> argument. (The container reset itself happens in
        /// <see cref="RemoveItem"/>, so removing through any base interface is equally safe.)
        /// </summary>
        /// <param name="item">the element to remove</param>
        /// <returns><c>true</c> when the element was removed; otherwise <c>false</c></returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="item"/> is <c>null</c></exception>
        public new bool Remove(T item)
        {
            if (item == null)
            {
                throw new ArgumentNullException(nameof(item));
            }

            return base.Remove(item);
        }

        /// <summary>
        /// Checks that all elements of a range can be added, before the first one is moved.
        /// </summary>
        /// <param name="range">the elements to add</param>
        /// <exception cref="ArgumentNullException">thrown when one of the elements is <c>null</c></exception>
        /// <exception cref="InvalidOperationException">thrown when one of the elements cannot be added</exception>
        private void ValidateRange(List<T> range)
        {
            var present = new HashSet<IAurigaElement>(this);
            var ancestors = new HashSet<IAurigaElement>();
            var contents = new Dictionary<IAurigaElement, HashSet<IAurigaElement>>();

            for (IAurigaElement? ancestor = this.Owner; ancestor != null; ancestor = ancestor.Container)
            {
                ancestors.Add(ancestor);
            }

            foreach (var element in range)
            {
                if (element == null)
                {
                    throw new ArgumentNullException(nameof(range), "An element of the range is null.");
                }

                if (ancestors.Contains(element))
                {
                    throw new InvalidOperationException($"The element '{element.Id}' cannot be contained in itself, directly or through the elements it contains.");
                }

                if (!present.Add(element))
                {
                    throw new InvalidOperationException($"The item already exists in the list: {element.Id}.");
                }

                if (element.Container != null && !IsHeldByContainer(element, element.Container, contents))
                {
                    throw new InvalidOperationException($"The item already belongs to another container: {element.Id}. Remove it from its current container before adding it here.");
                }
            }
        }

        /// <summary>
        /// Determines whether the container of an element holds it in one of its properties, so that it can be
        /// removed from there.
        /// </summary>
        /// <param name="element">the element</param>
        /// <param name="container">the container of the element</param>
        /// <param name="contents">the elements of each container that was asked for before</param>
        /// <returns>true when the container holds the element</returns>
        private static bool IsHeldByContainer(IAurigaElement element, IAurigaElement container, Dictionary<IAurigaElement, HashSet<IAurigaElement>> contents)
        {
            if (!contents.TryGetValue(container, out var held))
            {
                held = new HashSet<IAurigaElement>(container is AurigaElement ? container.QueryContainedElements() : Enumerable.Empty<IAurigaElement>());
                contents[container] = held;
            }

            return held.Contains(element);
        }

        /// <summary>
        /// Inserts an element (the target of every <c>Add</c>/<c>Insert</c>) and sets its
        /// <see cref="IAurigaElement.Container"/> to the <see cref="Owner"/>. It is removed from the property or
        /// list of the model that holds it.
        /// </summary>
        /// <param name="index">the zero-based index at which to insert</param>
        /// <param name="item">the element to insert</param>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="item"/> is <c>null</c></exception>
        /// <exception cref="InvalidOperationException">
        /// thrown when <paramref name="item"/> is the <see cref="Owner"/> itself, contains the
        /// <see cref="Owner"/>, is already in the list, or has a container it cannot be removed from (see the
        /// note on the class); the model is then unchanged
        /// </exception>
        protected override void InsertItem(int index, T item)
        {
            if (item == null)
            {
                throw new ArgumentNullException(nameof(item));
            }

            if (ReferenceEquals(this.Owner, item))
            {
                throw new InvalidOperationException("The container shall not be added as a contained item to itself.");
            }

            if (this.Contains(item))
            {
                throw new InvalidOperationException($"The item already exists in the list: {item.Id}.");
            }

            if (item.Container != null && !AurigaElement.TryRelease(item, this.Owner))
            {
                throw new InvalidOperationException($"The item already belongs to another container: {item.Id}. Remove it from its current container before adding it here.");
            }

            // The container is set first: it refuses an element that contains the owner, and the list has to
            // be unchanged then.
            item.Container = this.Owner;
            base.InsertItem(index, item);
        }

        /// <summary>
        /// Replaces the element at the specified index (the indexer set), re-parenting the new value to the
        /// <see cref="Owner"/> and clearing the container of the replaced element. The new value is removed from
        /// the property or list of the model that holds it.
        /// </summary>
        /// <param name="index">the zero-based index to replace</param>
        /// <param name="item">the replacement element</param>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="item"/> is <c>null</c></exception>
        /// <exception cref="InvalidOperationException">
        /// thrown when <paramref name="item"/> is the <see cref="Owner"/> itself, contains the
        /// <see cref="Owner"/>, is already at a different index, or has a container it cannot be removed from
        /// (see the note on the class); the model is then unchanged
        /// </exception>
        protected override void SetItem(int index, T item)
        {
            if (item == null)
            {
                throw new ArgumentNullException(nameof(item));
            }

            if (ReferenceEquals(this.Owner, item))
            {
                throw new InvalidOperationException("The container shall not be added as a contained item to itself.");
            }

            var existingIndex = this.IndexOf(item);
            if (existingIndex >= 0 && existingIndex != index)
            {
                throw new InvalidOperationException($"The item already exists in the list: {item.Id}.");
            }

            if (existingIndex < 0 && item.Container != null && !AurigaElement.TryRelease(item, this.Owner))
            {
                throw new InvalidOperationException($"The item already belongs to another container: {item.Id}. Remove it from its current container before adding it here.");
            }

            var replaced = this[index];

            item.Container = this.Owner;
            base.SetItem(index, item);

            if (!ReferenceEquals(replaced, item))
            {
                replaced.Container = null;
            }
        }

        /// <summary>
        /// Removes the element at the specified index (the target of <c>Remove</c>/<c>RemoveAt</c>) and
        /// resets its <see cref="IAurigaElement.Container"/> to <c>null</c>.
        /// </summary>
        /// <param name="index">the zero-based index of the element to remove</param>
        protected override void RemoveItem(int index)
        {
            var element = this[index];
            base.RemoveItem(index);
            element.Container = null;
        }

        /// <summary>
        /// Removes all elements and resets each element's <see cref="IAurigaElement.Container"/> to <c>null</c>.
        /// </summary>
        protected override void ClearItems()
        {
            foreach (var element in this)
            {
                element.Container = null;
            }

            base.ClearItems();
        }
    }
}
