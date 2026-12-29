// ------------------------------------------------------------------------------------------------
// <copyright file="GuardTestFixture.cs" company="Starion Group S.A.">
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

    using NUnit.Framework;

    /// <summary>
    /// Checks for all public extension methods at once that they refuse <c>null</c> for the element they
    /// extend, unless the signature says that it can be <c>null</c>.
    /// </summary>
    [TestFixture]
    public class GuardTestFixture
    {
        /// <summary>
        /// Gets the public classes with extension methods.
        /// </summary>
        public static IEnumerable<Type> ExtensionClasses => typeof(ModelIndex).Assembly.GetExportedTypes().Where(type => type.IsDefined(typeof(ExtensionAttribute), false));

        [TestCaseSource(nameof(ExtensionClasses))]
        public void Verify_that_a_missing_element_is_refused(Type extensionClass)
        {
            var nullability = new NullabilityInfoContext();
            var checkedMethods = 0;

            Assert.Multiple(() =>
            {
                foreach (var method in extensionClass.GetMethods(BindingFlags.Public | BindingFlags.Static).Where(method => method.IsDefined(typeof(ExtensionAttribute), false)))
                {
                    var receiver = method.GetParameters()[0];

                    if (receiver.ParameterType.IsValueType || nullability.Create(receiver).WriteState == NullabilityState.Nullable)
                    {
                        continue;
                    }

                    checkedMethods++;
                    Assert.That(Invoke(method), Is.EqualTo(receiver.Name), $"{method.Name} does not refuse null");
                }
            });

            Assert.That(checkedMethods, Is.GreaterThan(0));
        }

        /// <summary>
        /// Calls a method with <c>null</c> for each argument, and gives the name of the argument it refuses.
        /// </summary>
        private static string? Invoke(MethodInfo method)
        {
            if (method.IsGenericMethodDefinition)
            {
                method = method.MakeGenericMethod(method.GetGenericArguments().Select(argument => argument.GetGenericParameterConstraints().FirstOrDefault() ?? typeof(object)).ToArray());
            }

            var arguments = method.GetParameters().Select(parameter => parameter.ParameterType.IsValueType ? Activator.CreateInstance(parameter.ParameterType) : null).ToArray();

            try
            {
                method.Invoke(null, arguments);

                return null;
            }
            catch (TargetInvocationException exception) when (exception.InnerException is ArgumentNullException inner)
            {
                return inner.ParamName;
            }
        }
    }
}
