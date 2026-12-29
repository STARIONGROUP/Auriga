// ------------------------------------------------------------------------------------------------
// <copyright file="InterfaceCompletenessRules.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Rules.Completeness
{
    using System.Collections.Generic;
    using System.Linq;

    using Auriga.Extensions;
    using Auriga.Model.Cs;
    using Auriga.Model.Fa;
    using Auriga.Model.La;
    using Auriga.Validation.Rules.Common;

    /// <summary>
    /// The checks of the category <c>design/completeness</c> that are about an interface: whether it has
    /// exchange items, and whether components implement and use it down to the leaves.
    /// </summary>
    public sealed class InterfaceCompletenessRules : RuleChecker
    {
        /// <summary>
        /// DCOM_06: an interface is implemented by a component or provided by a component port.
        /// </summary>
        /// <param name="element">the interface</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DCOM_06")]
        public IEnumerable<Violation> CheckInterfaceIsImplemented(IInterface element, IValidationContext context)
        {
            if (!element.QueryImplementorComponents(context.Index).Any()
                && !context.Index.QueryReferencers<IComponentPort>(element, nameof(IComponentPort.ProvidedInterfaces)).Any())
            {
                yield return Violation(element, $"{element.Describe()} is not implemented by a component and not provided by a component port.");
            }
        }

        /// <summary>
        /// DCOM_07: a decomposed logical component that uses an interface has a sub component without parts
        /// that uses it too.
        /// </summary>
        /// <param name="element">the interface</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DCOM_07")]
        public IEnumerable<Violation> CheckInterfaceIsUsedByLeaf(IInterface element, IValidationContext context)
        {
            var composite = FindCompositeWithoutLeaf(element.QueryUserComponents(context.Index), context.Index);

            if (composite != null)
            {
                yield return Violation(element, $"{element.Describe()} is used by {composite.Describe()}, but by none of its sub components that have no parts.", composite);
            }
        }

        /// <summary>
        /// DCOM_08: a decomposed logical component that implements an interface has a sub component without
        /// parts that implements it too.
        /// </summary>
        /// <param name="element">the interface</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DCOM_08")]
        public IEnumerable<Violation> CheckInterfaceIsImplementedByLeaf(IInterface element, IValidationContext context)
        {
            var composite = FindCompositeWithoutLeaf(element.QueryImplementorComponents(context.Index), context.Index);

            if (composite != null)
            {
                yield return Violation(element, $"{element.Describe()} is implemented by {composite.Describe()}, but by none of its sub components that have no parts.", composite);
            }
        }

        /// <summary>
        /// DCOM_09: an interface has an exchange item.
        /// </summary>
        /// <param name="element">the interface</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("DCOM_09")]
        public IEnumerable<Violation> CheckInterfaceHasExchangeItem(IInterface element, IValidationContext context)
        {
            // An exchange item in a file that is not loaded counts, as in Capella.
            if (!element.QueryExchangeItems(context.Index).Any() && element.CountUnloadedExchangeItems() == 0)
            {
                yield return Violation(element, $"{element.Describe()} has no exchange item.");
            }
        }

        /// <summary>
        /// DCOM_16: every function allocated to a component of an interface has all the exchange items of
        /// that interface on its function ports.
        /// </summary>
        /// <param name="element">the interface</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations, one for each component</returns>
        [Rule("DCOM_16")]
        public IEnumerable<Violation> CheckExchangeItemsAreOnFunctionPorts(IInterface element, IValidationContext context)
        {
            var index = context.Index;
            var items = element.QueryExchangeItems(index).ToList();

            // An exchange item in a file that is not loaded is on no function port, and a function in such a
            // file has no ports, as in Capella.
            var hasUnloadedItems = element.CountUnloadedExchangeItems() > 0;

            foreach (var component in element.QueryRelatedComponents(index))
            {
                var lacksItems = hasUnloadedItems || !component.QueryRelatedInterfaces(index).Contains(element);

                if (component.QueryAllocatedFunctions(index).Any(function => lacksItems || items.Except(function.QueryPortExchangeItems()).Any())
                    || (component.CountUnloadedAllocatedFunctions(index) > 0 && (lacksItems || items.Count > 0)))
                {
                    yield return Violation(element, $"A function allocated to {component.Describe()} does not have all the exchange items of {element.Describe()} on its function ports.", component);
                }
            }
        }

        /// <summary>
        /// Finds, among the logical components that use or implement an interface, a decomposed one that has
        /// no sub component without parts that does the same.
        /// </summary>
        /// <param name="components">the components that use or implement the interface</param>
        /// <param name="index">the index of the model</param>
        /// <returns>the first such component, or <c>null</c></returns>
        private static ILogicalComponent? FindCompositeWithoutLeaf(IEnumerable<IComponent> components, IModelIndex index)
        {
            var logicals = components.OfType<ILogicalComponent>().ToList();
            var leaves = logicals.Where(logical => !logical.IsComposite(index)).ToList();

            return logicals
                .Where(logical => logical.IsComposite(index))
                .FirstOrDefault(composite => !composite.QueryAllSubUsedComponents(index).Any(sub => !ReferenceEquals(sub, composite) && leaves.Contains(sub)));
        }
    }
}
