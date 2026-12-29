// ------------------------------------------------------------------------------------------------
// <copyright file="ModelValidator.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation
{
    using System;
    using System.Collections.Concurrent;
    using System.Collections.Generic;
    using System.Linq;
    using System.Linq.Expressions;
    using System.Reflection;
    using System.Runtime.CompilerServices;
    using System.Threading;

    using Auriga.Core;
    using Auriga.Extensions;

    using Microsoft.Extensions.Logging;

    /// <summary>
    /// The <see cref="IModelValidator"/>: it runs the checks of the <see cref="RuleChecker"/>s on the elements
    /// of a model.
    /// </summary>
    public sealed class ModelValidator : IModelValidator
    {
        /// <summary>
        /// The checks, in the order of the rules in the catalogue.
        /// </summary>
        private readonly List<RuleCheck> checks = new List<RuleCheck>();

        /// <summary>
        /// The checks that apply to each class of element, found once for each class.
        /// </summary>
        private readonly ConcurrentDictionary<Type, RuleCheck[]> checksByType = new ConcurrentDictionary<Type, RuleCheck[]>();

        /// <summary>
        /// The logger.
        /// </summary>
        private readonly ILogger<ModelValidator> logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="ModelValidator"/> class.
        /// </summary>
        /// <param name="catalogue">the rules that are known</param>
        /// <param name="checkers">the classes that hold the checks</param>
        /// <param name="loggerFactory">the logger factory</param>
        /// <exception cref="ArgumentNullException">an argument is null</exception>
        /// <exception cref="InvalidOperationException">a check is for a rule that is not in the catalogue, or does not have the parameters and the result of a check</exception>
        public ModelValidator(IRuleCatalogue catalogue, IEnumerable<RuleChecker> checkers, ILoggerFactory loggerFactory)
        {
            this.Catalogue = catalogue ?? throw new ArgumentNullException(nameof(catalogue));

            if (checkers == null)
            {
                throw new ArgumentNullException(nameof(checkers));
            }

            if (loggerFactory == null)
            {
                throw new ArgumentNullException(nameof(loggerFactory));
            }

            this.logger = loggerFactory.CreateLogger<ModelValidator>();

            var order = new Dictionary<string, int>(StringComparer.Ordinal);

            for (var position = 0; position < catalogue.Rules.Count; position++)
            {
                order[catalogue.Rules[position].Id] = position;
            }

            foreach (var checker in checkers.OrderBy(checker => checker.GetType().FullName, StringComparer.Ordinal))
            {
                foreach (var method in checker.GetType().GetMethods(BindingFlags.Public | BindingFlags.Instance).OrderBy(method => method.Name, StringComparer.Ordinal))
                {
                    var attribute = method.GetCustomAttribute<RuleAttribute>();

                    if (attribute != null)
                    {
                        this.checks.Add(CreateCheck(catalogue, checker, method, attribute));
                    }
                }
            }

            this.checks = this.checks.OrderBy(check => order[check.Rule.Id]).ToList();
            this.SupportedRules = new HashSet<string>(this.checks.Select(check => check.Rule.Id), StringComparer.Ordinal);
        }

        /// <summary>
        /// Gets the rules that are known, whether they have a check or not.
        /// </summary>
        public IRuleCatalogue Catalogue { get; }

        /// <summary>
        /// Gets the identifiers of the rules that have a check.
        /// </summary>
        public IReadOnlyCollection<string> SupportedRules { get; }

        /// <summary>
        /// Validates an element and everything it contains. The checks see the whole model the element is in.
        /// </summary>
        /// <param name="element">the element, such as the project of a model</param>
        /// <param name="settings">which rules are checked and with which severity, or <c>null</c> for the defaults</param>
        /// <param name="cancellationToken">cancels the validation</param>
        /// <returns>where the model breaks a rule, and which rules could not be run</returns>
        /// <exception cref="ArgumentNullException">the element is null</exception>
        /// <exception cref="OperationCanceledException">the validation was cancelled</exception>
        public ValidationReport Validate(IAurigaElement element, ValidationSettings? settings = null, CancellationToken cancellationToken = default)
        {
            if (element == null)
            {
                throw new ArgumentNullException(nameof(element));
            }

            return this.Validate(new[] { element }, settings, cancellationToken);
        }

        /// <summary>
        /// Validates elements and everything they contain. The checks see the whole models the elements are in.
        /// </summary>
        /// <remarks>
        /// The files with the diagrams of a model are validated together with it when their roots are among
        /// the elements, next to the project: the elements without a container that the reader of an
        /// <c>.aird</c> file returns. The elements of those files are then in the <see cref="IModelIndex"/>
        /// as well, and a check for a class of the diagrams is run on them. Without them, a rule that looks
        /// at the diagram files, such as I_44, looks at the model files only.
        /// </remarks>
        /// <param name="elements">the elements</param>
        /// <param name="settings">which rules are checked and with which severity, or <c>null</c> for the defaults</param>
        /// <param name="cancellationToken">cancels the validation</param>
        /// <returns>where the models break a rule, and which rules could not be run</returns>
        /// <exception cref="ArgumentNullException">the elements are null</exception>
        /// <exception cref="OperationCanceledException">the validation was cancelled</exception>
        public ValidationReport Validate(IEnumerable<IAurigaElement> elements, ValidationSettings? settings = null, CancellationToken cancellationToken = default)
        {
            if (elements == null)
            {
                throw new ArgumentNullException(nameof(elements));
            }

            cancellationToken.ThrowIfCancellationRequested();

            var scope = elements.Where(element => element != null).ToList();
            var context = new ValidationContext(ModelIndex.Create(scope, cancellationToken), settings, cancellationToken, scope);
            var enabled = new HashSet<RuleDefinition>(this.checks.Select(check => check.Rule).Distinct().Where(context.Settings.IsEnabled));
            var results = new List<ValidationResult>();
            var failures = new List<RuleFailure>();
            var seen = new HashSet<IAurigaElement>(IdentityComparer.Instance);

            foreach (var root in scope)
            {
                this.Validate(root, context, enabled, seen, results, failures);

                foreach (var element in root.QueryAllContainedElements())
                {
                    this.Validate(element, context, enabled, seen, results, failures);
                }
            }

            return new ValidationReport(results, failures);
        }

        /// <summary>
        /// Makes the check of a method that carries a <see cref="RuleAttribute"/>.
        /// </summary>
        /// <param name="catalogue">the rules that are known</param>
        /// <param name="checker">the object the method is called on</param>
        /// <param name="method">the method</param>
        /// <param name="attribute">the attribute of the method</param>
        /// <returns>the check</returns>
        /// <exception cref="InvalidOperationException">the rule is not in the catalogue, or the method does not have the parameters and the result of a check</exception>
        private static RuleCheck CreateCheck(IRuleCatalogue catalogue, RuleChecker checker, MethodInfo method, RuleAttribute attribute)
        {
            var name = $"{checker.GetType().FullName}.{method.Name}";

            if (!catalogue.TryGetRule(attribute.Id, out var rule))
            {
                throw new InvalidOperationException($"The check {name} is for the rule '{attribute.Id}', which is not in the catalogue.");
            }

            var parameters = method.GetParameters();

            if (parameters.Length != 2
                || !typeof(IAurigaElement).IsAssignableFrom(parameters[0].ParameterType)
                || parameters[1].ParameterType != typeof(IValidationContext)
                || !typeof(IEnumerable<Violation>).IsAssignableFrom(method.ReturnType))
            {
                throw new InvalidOperationException($"The check {name} must take an element and an {nameof(IValidationContext)}, and return the violations.");
            }

            var element = Expression.Parameter(typeof(IAurigaElement), "element");
            var context = Expression.Parameter(typeof(IValidationContext), "context");
            var call = Expression.Call(Expression.Constant(checker), method, Expression.Convert(element, parameters[0].ParameterType), context);
            var run = Expression.Lambda<Func<IAurigaElement, IValidationContext, IEnumerable<Violation>>>(Expression.Convert(call, typeof(IEnumerable<Violation>)), element, context).Compile();

            return new RuleCheck(rule, parameters[0].ParameterType, run);
        }

        /// <summary>
        /// Runs the checks that apply to an element.
        /// </summary>
        /// <param name="element">the element</param>
        /// <param name="context">the context of the validation</param>
        /// <param name="enabled">the rules that are still checked; a rule that fails is removed</param>
        /// <param name="seen">the elements that were validated</param>
        /// <param name="results">the results so far</param>
        /// <param name="failures">the rules that could not be run so far</param>
        private void Validate(IAurigaElement element, IValidationContext context, HashSet<RuleDefinition> enabled, HashSet<IAurigaElement> seen, List<ValidationResult> results, List<RuleFailure> failures)
        {
            context.CancellationToken.ThrowIfCancellationRequested();

            if (!seen.Add(element))
            {
                return;
            }

            var applicable = this.checksByType.GetOrAdd(element.GetType(), type => this.checks.Where(check => check.ElementType.IsAssignableFrom(type)).ToArray());

            foreach (var check in applicable)
            {
                if (!enabled.Contains(check.Rule))
                {
                    continue;
                }

                try
                {
                    var violations = check.Run(element, context);

                    if (violations == null)
                    {
                        continue;
                    }

                    var severity = context.Settings.SeverityOf(check.Rule);

                    foreach (var violation in violations)
                    {
                        if (violation != null)
                        {
                            results.Add(new ValidationResult(check.Rule, severity, violation.Message, violation.Element, violation.RelatedElements));
                        }
                    }
                }
                catch (OperationCanceledException) when (context.CancellationToken.IsCancellationRequested)
                {
                    throw;
                }
                catch (Exception exception)
                {
                    // The rule is not checked for the elements after this one: a check that fails once usually
                    // fails often. What it found before is left out, because half an answer misleads.
                    results.RemoveAll(result => ReferenceEquals(result.Rule, check.Rule));
                    enabled.Remove(check.Rule);
                    failures.Add(new RuleFailure(check.Rule, element, exception));

                    this.logger.LogWarning(exception, "The rule {Rule} could not be run on the element {Element}; it is not checked for the rest of the model", check.Rule.Id, element.Id);
                }
            }
        }

        /// <summary>
        /// The check of a rule for one type of element.
        /// </summary>
        private sealed class RuleCheck
        {
            /// <summary>
            /// Initializes a new instance of the <see cref="RuleCheck"/> class.
            /// </summary>
            /// <param name="rule">the rule</param>
            /// <param name="elementType">the type of the elements the check applies to</param>
            /// <param name="run">runs the check</param>
            public RuleCheck(RuleDefinition rule, Type elementType, Func<IAurigaElement, IValidationContext, IEnumerable<Violation>> run)
            {
                this.Rule = rule;
                this.ElementType = elementType;
                this.Run = run;
            }

            /// <summary>
            /// Gets the rule.
            /// </summary>
            public RuleDefinition Rule { get; }

            /// <summary>
            /// Gets the type of the elements the check applies to.
            /// </summary>
            public Type ElementType { get; }

            /// <summary>
            /// Gets the function that runs the check.
            /// </summary>
            public Func<IAurigaElement, IValidationContext, IEnumerable<Violation>> Run { get; }
        }

        /// <summary>
        /// Compares elements by identity.
        /// </summary>
        private sealed class IdentityComparer : IEqualityComparer<IAurigaElement>
        {
            /// <summary>
            /// The comparer.
            /// </summary>
            public static readonly IdentityComparer Instance = new IdentityComparer();

            /// <summary>
            /// Compares two elements.
            /// </summary>
            /// <param name="x">the first element</param>
            /// <param name="y">the second element</param>
            /// <returns>whether they are the same object</returns>
            public bool Equals(IAurigaElement? x, IAurigaElement? y)
            {
                return ReferenceEquals(x, y);
            }

            /// <summary>
            /// Gets the hash code of an element.
            /// </summary>
            /// <param name="obj">the element</param>
            /// <returns>the hash code</returns>
            public int GetHashCode(IAurigaElement obj)
            {
                return RuntimeHelpers.GetHashCode(obj);
            }
        }
    }
}
