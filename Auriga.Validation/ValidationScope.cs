// ------------------------------------------------------------------------------------------------
// <copyright file="ValidationScope.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation
{
    using Autofac;

    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Logging.Abstractions;

    /// <summary>
    /// The scope that <see cref="ValidationBuilder.Create"/> opens: it holds the registrations of the
    /// validation services, the defaults and those of the caller, and builds the services from them.
    /// </summary>
    /// <remarks>
    /// Autofac is an implementation detail of this class: <see cref="IValidationScope"/> declares no Autofac
    /// type, and neither does the public surface of this assembly.
    /// </remarks>
    public sealed class ValidationScope : IValidationScope
    {
        /// <summary>
        /// The container, built on first use.
        /// </summary>
        private IContainer? container;

        /// <summary>
        /// Initializes a new instance of the <see cref="ValidationScope"/> class, with the default
        /// registrations.
        /// </summary>
        internal ValidationScope()
        {
            // Overridable defaults (the last registration for a service wins in Autofac).
            this.ContainerBuilder.RegisterInstance(NullLoggerFactory.Instance).As<ILoggerFactory>().ExternallyOwned();
            this.ContainerBuilder.RegisterType<RuleCatalogue>().As<IRuleCatalogue>().UsingConstructor(typeof(System.Collections.Generic.IEnumerable<RuleDefinition>)).SingleInstance();
            this.ContainerBuilder.RegisterType<ModelValidator>().As<IModelValidator>().SingleInstance();

            // Every checker of this assembly. A checker of the caller is added to these, not put in their place.
            this.ContainerBuilder.RegisterAssemblyTypes(typeof(ValidationScope).Assembly)
                .Where(type => typeof(RuleChecker).IsAssignableFrom(type) && !type.IsAbstract)
                .As<RuleChecker>()
                .SingleInstance();
        }

        /// <summary>
        /// Gets the Autofac builder the fluent <see cref="ValidationBuilder"/> methods register the services
        /// of the caller on, before the container is built.
        /// </summary>
        internal ContainerBuilder ContainerBuilder { get; } = new ContainerBuilder();

        /// <summary>
        /// Disposes the container, and with it every service built from this scope. Safe to call when no
        /// service was built.
        /// </summary>
        public void Dispose()
        {
            this.container?.Dispose();
        }

        /// <summary>
        /// Builds the container on first use and resolves the requested service from it.
        /// </summary>
        /// <typeparam name="T">the service to resolve</typeparam>
        /// <returns>the composed service</returns>
        internal T Resolve<T>()
            where T : notnull
        {
            this.container ??= this.ContainerBuilder.Build();

            return this.container.Resolve<T>();
        }
    }
}
