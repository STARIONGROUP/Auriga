// ------------------------------------------------------------------------------------------------
// <copyright file="ValidationBuilder.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation
{
    using System;

    using Autofac;

    using Microsoft.Extensions.Logging;

    /// <summary>
    /// The fluent entry point that composes the validation services, in the same way as
    /// <c>XmiReaderBuilder</c> and <c>ReportingBuilder</c>. <see cref="Create"/> opens the scope, the fluent
    /// methods register the services of the caller on it, and <see cref="BuildModelValidator"/> resolves the
    /// validator. The scope is disposable.
    /// </summary>
    /// <example>
    /// <code>
    /// using var scope = ValidationBuilder.Create();
    /// var report = scope.BuildModelValidator().Validate(project.Project!);
    /// </code>
    /// </example>
    public static class ValidationBuilder
    {
        /// <summary>
        /// Creates a new <see cref="ValidationScope"/> with the default registrations: the catalogue and the
        /// checks of the rules of Capella.
        /// </summary>
        /// <returns>the scope</returns>
        public static ValidationScope Create()
        {
            return new ValidationScope();
        }

        /// <summary>
        /// Lets the services log through a logger factory. A rule that could not be run is logged as a
        /// warning.
        /// </summary>
        /// <param name="scope">the scope</param>
        /// <param name="loggerFactory">the logger factory</param>
        /// <returns>the same scope, for chaining</returns>
        /// <exception cref="ArgumentNullException">the scope or the logger factory is null</exception>
        public static ValidationScope WithLogger(this ValidationScope scope, ILoggerFactory loggerFactory)
        {
            Check(scope);

            if (loggerFactory == null)
            {
                throw new ArgumentNullException(nameof(loggerFactory));
            }

            scope.ContainerBuilder.RegisterInstance(loggerFactory).As<ILoggerFactory>().ExternallyOwned();

            return scope;
        }

        /// <summary>
        /// Adds a rule of the application to the catalogue. Its check is a method of a checker that is added
        /// with <see cref="AddRuleChecker"/>.
        /// </summary>
        /// <param name="scope">the scope</param>
        /// <param name="rule">the rule</param>
        /// <returns>the same scope, for chaining</returns>
        /// <exception cref="ArgumentNullException">the scope or the rule is null</exception>
        public static ValidationScope AddRule(this ValidationScope scope, RuleDefinition rule)
        {
            Check(scope);

            if (rule == null)
            {
                throw new ArgumentNullException(nameof(rule));
            }

            scope.ContainerBuilder.RegisterInstance(rule).As<RuleDefinition>().ExternallyOwned();

            return scope;
        }

        /// <summary>
        /// Adds a checker of the application. Each of its checks is for a rule of the catalogue: one that was
        /// added with <see cref="AddRule"/>, or a rule of Capella.
        /// </summary>
        /// <param name="scope">the scope</param>
        /// <param name="checker">the checker</param>
        /// <returns>the same scope, for chaining</returns>
        /// <exception cref="ArgumentNullException">the scope or the checker is null</exception>
        public static ValidationScope AddRuleChecker(this ValidationScope scope, RuleChecker checker)
        {
            Check(scope);

            if (checker == null)
            {
                throw new ArgumentNullException(nameof(checker));
            }

            scope.ContainerBuilder.RegisterInstance(checker).As<RuleChecker>().ExternallyOwned();

            return scope;
        }

        /// <summary>
        /// Puts another catalogue in the place of the default one. The rules that were added with
        /// <see cref="AddRule"/> are not added to it.
        /// </summary>
        /// <param name="scope">the scope</param>
        /// <param name="catalogue">the catalogue</param>
        /// <returns>the same scope, for chaining</returns>
        /// <exception cref="ArgumentNullException">the scope or the catalogue is null</exception>
        public static ValidationScope UsingRuleCatalogue(this ValidationScope scope, IRuleCatalogue catalogue)
        {
            Check(scope);

            if (catalogue == null)
            {
                throw new ArgumentNullException(nameof(catalogue));
            }

            scope.ContainerBuilder.RegisterInstance(catalogue).As<IRuleCatalogue>().ExternallyOwned();

            return scope;
        }

        /// <summary>
        /// Builds the validator.
        /// </summary>
        /// <param name="scope">the scope</param>
        /// <returns>the validator</returns>
        /// <exception cref="ArgumentNullException">the scope is null</exception>
        /// <exception cref="InvalidOperationException">a check is for a rule that is not in the catalogue, or does not have the parameters and the result of a check</exception>
        public static IModelValidator BuildModelValidator(this ValidationScope scope)
        {
            Check(scope);

            try
            {
                return scope.Resolve<IModelValidator>();
            }
            catch (Autofac.Core.DependencyResolutionException exception) when (Innermost(exception) is InvalidOperationException cause)
            {
                throw new InvalidOperationException(cause.Message, exception);
            }
        }

        /// <summary>
        /// Builds the catalogue of the rules.
        /// </summary>
        /// <param name="scope">the scope</param>
        /// <returns>the catalogue</returns>
        /// <exception cref="ArgumentNullException">the scope is null</exception>
        public static IRuleCatalogue BuildRuleCatalogue(this ValidationScope scope)
        {
            Check(scope);

            return scope.Resolve<IRuleCatalogue>();
        }

        /// <summary>
        /// The exception at the bottom of a chain of exceptions.
        /// </summary>
        /// <param name="exception">the outer exception</param>
        /// <returns>the innermost exception</returns>
        private static Exception Innermost(Exception exception)
        {
            while (exception.InnerException != null)
            {
                exception = exception.InnerException;
            }

            return exception;
        }

        /// <summary>
        /// Refuses a scope that is null.
        /// </summary>
        /// <param name="scope">the scope</param>
        /// <exception cref="ArgumentNullException">the scope is null</exception>
        private static void Check(ValidationScope scope)
        {
            if (scope == null)
            {
                throw new ArgumentNullException(nameof(scope));
            }
        }
    }
}
