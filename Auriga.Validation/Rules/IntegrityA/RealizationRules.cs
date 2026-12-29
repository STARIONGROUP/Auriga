// ------------------------------------------------------------------------------------------------
// <copyright file="RealizationRules.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Rules.IntegrityA
{
    using System.Collections.Generic;
    using System.Linq;

    using Auriga.Extensions;
    using Auriga.Model.Cs;
    using Auriga.Model.Ctx;
    using Auriga.Model.Fa;
    using Auriga.Model.La;
    using Auriga.Model.Modellingcore;
    using Auriga.Model.Oa;
    using Auriga.Model.Pa;
    using Auriga.Validation.Rules.Common;

    /// <summary>
    /// The checks of the category <c>integrity</c> on realizations and allocations: a link between two
    /// engineering levels goes from an element of the right class to an element of the right class.
    /// </summary>
    public sealed class RealizationRules : RuleChecker
    {
        /// <summary>
        /// I_05: a component realization that leaves a component other than the system has a target, and goes
        /// from one engineering level to the one above: a system component realizes an entity, a logical
        /// component a system component, and a physical component a logical component.
        /// </summary>
        /// <param name="element">the component</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("I_05")]
        public IEnumerable<Violation> CheckComponentRealizationsAreConsistent(IComponent element, IValidationContext context)
        {
            if (element.IsRootComponent(context.Index))
            {
                yield break;
            }

            foreach (var realization in element.QueryOutgoingTraces(context.Index).OfType<IComponentRealization>())
            {
                var target = realization.QueryTargetEnd();

                if (target.IsAbsent)
                {
                    yield return Violation(element, $"A component realization of {element.Describe()} has no target.", realization);
                    continue;
                }

                var expectedTarget = QueryRealizedClass(element.GetType().Name);

                if (expectedTarget != null && !IsOfClass(target, expectedTarget))
                {
                    yield return Violation(element, $"A component realization of {element.Describe()} has a target that is not of the class {expectedTarget}.", realization, target.Element!);
                }

                var expectedSource = QueryRealizingClass(target.ClassName);

                if (expectedSource != null && !IsOfClass(new ReferenceEnd(element), expectedSource))
                {
                    yield return Violation(element, $"A component realization of {element.Describe()} has a target of the class {target.ClassName}, which only an element of the class {expectedSource} realizes.", realization, target.Element!);
                }
            }
        }

        /// <summary>
        /// I_12: a function realization that arrives at a function comes from the function of the level
        /// below: a system function realizes an operational activity, a logical function a system function,
        /// and a physical function a logical function.
        /// </summary>
        /// <param name="element">the function</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("I_12")]
        public IEnumerable<Violation> CheckFunctionRealizationsAreConsistent(IAbstractFunction element, IValidationContext context)
        {
            foreach (var realization in element.QueryIncomingTraces(context.Index).OfType<IFunctionRealization>())
            {
                var source = realization.QuerySourceEnd();

                var consistent = (element is ILogicalFunction && source.Is<IPhysicalFunction>())
                                 || (element is ISystemFunction && source.Is<ILogicalFunction>())
                                 || (element is IOperationalActivity && source.Is<ISystemFunction>());

                if (!consistent)
                {
                    yield return Violation(element, $"{element.Describe()} is realized by an element that is not a function of the next engineering level.", realization, source.Element!);
                    yield break;
                }
            }
        }

        /// <summary>
        /// I_14: a functional exchange realization that arrives at a functional exchange comes from a
        /// functional exchange.
        /// </summary>
        /// <param name="element">the functional exchange</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("I_14")]
        public IEnumerable<Violation> CheckFunctionalExchangeRealizationsAreConsistent(IFunctionalExchange element, IValidationContext context)
        {
            foreach (var realization in element.QueryIncomingTraces(context.Index).OfType<IFunctionalExchangeRealization>())
            {
                var source = realization.QuerySourceEnd();

                if (!source.IsAbsent && !source.Is<IFunctionalExchange>())
                {
                    yield return Violation(element, $"{element.Describe()} is realized by an element that is not a functional exchange.", realization, source.Element!);
                    yield break;
                }
            }
        }

        /// <summary>
        /// I_15: an allocation of a functional exchange to a component exchange comes from a component
        /// exchange.
        /// </summary>
        /// <param name="element">the functional exchange</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("I_15")]
        public IEnumerable<Violation> CheckComponentExchangeAllocationsAreConsistent(IFunctionalExchange element, IValidationContext context)
        {
            foreach (var allocation in element.QueryIncomingTraces(context.Index).OfType<IComponentExchangeFunctionalExchangeAllocation>())
            {
                var source = allocation.QuerySourceEnd();

                if (!source.Is<IComponentExchange>())
                {
                    yield return Violation(element, $"{element.Describe()} is allocated by an element that is not a component exchange.", allocation, source.Element!);
                    yield break;
                }
            }
        }

        /// <summary>
        /// I_24: an operational analysis realization that arrives at an operational analysis comes from a
        /// system analysis.
        /// </summary>
        /// <param name="element">the operational analysis</param>
        /// <param name="context">the context of the validation</param>
        /// <returns>the violations</returns>
        [Rule("I_24")]
        public IEnumerable<Violation> CheckOperationalAnalysisRealizationsAreConsistent(IOperationalAnalysis element, IValidationContext context)
        {
            foreach (var realization in element.QueryIncomingTraces(context.Index).OfType<IOperationalAnalysisRealization>())
            {
                var source = realization.QuerySourceEnd();

                if (!source.Is<ISystemAnalysis>())
                {
                    yield return Violation(element, $"{element.Describe()} is realized by an element that is not a system analysis.", realization, source.Element!);
                    yield break;
                }
            }
        }

        /// <summary>
        /// The class a component of a class realizes.
        /// </summary>
        /// <param name="className">the class of the realizing component</param>
        /// <returns>the class of the level above, or <c>null</c> when Capella has no expectation</returns>
        private static string? QueryRealizedClass(string? className)
        {
            switch (className)
            {
                case "SystemComponent":
                    return "Entity";
                case "LogicalComponent":
                    return "SystemComponent";
                case "PhysicalComponent":
                    return "LogicalComponent";
                default:
                    return null;
            }
        }

        /// <summary>
        /// The class that realizes a component of a class.
        /// </summary>
        /// <param name="className">the class of the realized component</param>
        /// <returns>the class of the level below, or <c>null</c> when Capella has no expectation</returns>
        private static string? QueryRealizingClass(string? className)
        {
            switch (className)
            {
                case "Entity":
                    return "SystemComponent";
                case "SystemComponent":
                    return "LogicalComponent";
                case "LogicalComponent":
                    return "PhysicalComponent";
                default:
                    return null;
            }
        }

        /// <summary>
        /// Tells whether the end of a reference is a component of a class, or of a class derived from it.
        /// </summary>
        /// <param name="end">the end of the reference</param>
        /// <param name="className">the name of the class</param>
        /// <returns>whether the end is of the class</returns>
        private static bool IsOfClass(ReferenceEnd end, string className)
        {
            switch (className)
            {
                case "Entity":
                    return end.Is<IEntity>();
                case "SystemComponent":
                    return end.Is<ISystemComponent>();
                case "LogicalComponent":
                    return end.Is<ILogicalComponent>();
                default:
                    return end.Is<IPhysicalComponent>();
            }
        }
    }
}
