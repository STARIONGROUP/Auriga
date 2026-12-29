// ------------------------------------------------------------------------------------------------
// <copyright file="DerivedCoverageTestFixture.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Extensions.Tests
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Reflection;
    using System.Runtime.CompilerServices;

    using Auriga.Core;

    using NUnit.Framework;

    /// <summary>
    /// Checks that every derived feature of the metamodel has a query that calculates it: a method
    /// <c>Query</c> + the name of the feature, in a class whose name ends with <c>DerivedExtensions</c>, on the
    /// interface that declares the feature, with the index of the model as its second parameter.
    /// </summary>
    [TestFixture]
    public class DerivedCoverageTestFixture
    {
        /// <summary>
        /// The packages whose derived features are not calculated, with the reason.
        /// </summary>
        private static readonly Dictionary<string, string> NotCalculated = new Dictionary<string, string>
        {
            ["Cybersecurity"] = "an add-on of Capella; no rule of Capella reads it",
            ["Mass"] = "an add-on of Capella; no rule of Capella reads it",
        };

        /// <summary>
        /// Gets the packages of the metamodel that have derived features.
        /// </summary>
        public static IEnumerable<string> Packages => DerivedProperties().Select(property => PackageOf(property.DeclaringType!)).Distinct().Where(package => !NotCalculated.ContainsKey(package)).OrderBy(package => package, StringComparer.Ordinal);

        [Test]
        public void Verify_that_the_metamodel_has_the_derived_features_that_are_expected()
        {
            Assert.That(DerivedProperties().Count(), Is.EqualTo(431));
        }

        [TestCaseSource(nameof(Packages))]
        public void Verify_that_every_derived_feature_has_a_query(string package)
        {
            var queries = typeof(ModelIndex).Assembly.GetTypes()
                .Where(type => type.IsAbstract && type.IsSealed && type.Name.EndsWith("DerivedExtensions", StringComparison.Ordinal))
                .SelectMany(type => type.GetMethods(BindingFlags.Public | BindingFlags.Static))
                .Where(method => method.IsDefined(typeof(ExtensionAttribute), false) && method.GetParameters().Length == 2 && method.GetParameters()[1].ParameterType == typeof(IModelIndex))
                .Select(method => (method.GetParameters()[0].ParameterType, method.Name))
                .ToHashSet();

            var missing = DerivedProperties()
                .Where(property => PackageOf(property.DeclaringType!) == package)
                .Where(property => !queries.Contains((property.DeclaringType!, "Query" + property.Name)))
                .Select(property => $"{property.DeclaringType!.Name}.{property.Name}")
                .OrderBy(name => name, StringComparer.Ordinal);

            Assert.That(missing, Is.Empty, "these derived features have no query");
        }

        /// <summary>
        /// The derived properties of the interfaces of the metamodel: those that cannot be set and are not a
        /// list that can be changed.
        /// </summary>
        private static IEnumerable<PropertyInfo> DerivedProperties()
        {
            return typeof(IAurigaElement).Assembly.GetTypes()
                .Where(type => type.IsInterface && type.Namespace != null && type.Namespace.StartsWith("Auriga.Model.", StringComparison.Ordinal))
                .SelectMany(type => type.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
                .Where(property => !property.CanWrite && !IsList(property.PropertyType));
        }

        /// <summary>
        /// Tells whether a type is a list of the model that can be changed.
        /// </summary>
        private static bool IsList(Type type)
        {
            return type.IsGenericType && (type.GetGenericTypeDefinition() == typeof(List<>) || type.GetGenericTypeDefinition() == typeof(IContainerList<>));
        }

        /// <summary>
        /// The package of an interface of the metamodel: the first part of its namespace after the common one.
        /// </summary>
        private static string PackageOf(Type type)
        {
            return type.Namespace!.Substring("Auriga.Model.".Length).Split('.')[0];
        }
    }
}
