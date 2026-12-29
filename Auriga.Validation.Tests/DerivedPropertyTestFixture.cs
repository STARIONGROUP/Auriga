// ------------------------------------------------------------------------------------------------
// <copyright file="DerivedPropertyTestFixture.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Validation.Tests
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Reflection;
    using System.Reflection.Emit;
    using System.Reflection.Metadata;
    using System.Reflection.Metadata.Ecma335;
    using System.Reflection.PortableExecutable;

    using Auriga.Core;
    using Auriga.Extensions;

    using NUnit.Framework;

    /// <summary>
    /// Checks that the validation code and the queries it uses do not read a derived property of the metamodel. Auriga does not
    /// calculate these: the generated property is always <c>null</c> or empty, so a check that reads one
    /// never finds anything, without any error.
    /// </summary>
    [TestFixture]
    public class DerivedPropertyTestFixture
    {
        /// <summary>
        /// Gets the assemblies with code that a check runs.
        /// </summary>
        public static IEnumerable<Assembly> Assemblies => new[] { typeof(ModelValidator).Assembly, typeof(ModelIndex).Assembly };

        [TestCaseSource(nameof(Assemblies))]
        public void Verify_that_no_derived_property_of_the_metamodel_is_read(Assembly assembly)
        {
            var found = new SortedSet<string>(StringComparer.Ordinal);

            foreach (var use in ReadProperties(assembly.Location))
            {
                if (IsDerived(use.DeclaringType, use.Property))
                {
                    found.Add($"{use.Method} reads {use.DeclaringType}.{use.Property}");
                }
            }

            Assert.That(found, Is.Empty, "a derived property is always empty: use the query of Auriga.Extensions that calculates it");
        }

        [Test]
        public void Verify_that_derived_properties_are_recognized()
        {
            Assert.Multiple(() =>
            {
                Assert.That(IsDerived("Auriga.Model.Fa.IAbstractFunctionalBlock", "AllocatedFunctions"), Is.True);
                Assert.That(IsDerived("Auriga.Model.Fa.IComponentFunctionalAllocation", "Function"), Is.True);
                Assert.That(IsDerived("Auriga.Model.Modellingcore.IAbstractTrace", "TargetElement"), Is.False);
                Assert.That(IsDerived("Auriga.Model.Fa.IAbstractFunction", "OwnedFunctions"), Is.False);
                Assert.That(IsDerived("Auriga.Model.Fa.IAbstractFunction", "AvailableInStates"), Is.False);
                Assert.That(IsDerived("Auriga.Model.Modellingcore.IAbstractNamedElement", "Name"), Is.False);
            });
        }

        /// <summary>
        /// Tells whether a property of the metamodel is derived: it cannot be set, and it is not a list that
        /// can be changed.
        /// </summary>
        private static bool IsDerived(string declaringType, string propertyName)
        {
            if (!declaringType.StartsWith("Auriga.Model.", StringComparison.Ordinal))
            {
                return false;
            }

            var type = typeof(IAurigaElement).Assembly.GetType(declaringType);
            var property = type?.GetProperty(propertyName);

            if (property == null || property.CanWrite)
            {
                return false;
            }

            var propertyType = property.PropertyType;

            if (propertyType.IsGenericType)
            {
                var definition = propertyType.GetGenericTypeDefinition();

                return definition != typeof(List<>) && definition != typeof(IContainerList<>);
            }

            return true;
        }

        /// <summary>
        /// Finds every property getter that the methods of an assembly call.
        /// </summary>
        private static IEnumerable<(string Method, string DeclaringType, string Property)> ReadProperties(string assemblyPath)
        {
            var oneByte = new OpCode[256];
            var twoBytes = new OpCode[256];

            foreach (var field in typeof(OpCodes).GetFields(BindingFlags.Public | BindingFlags.Static))
            {
                var code = (OpCode)field.GetValue(null)!;

                if (code.Size == 1)
                {
                    oneByte[code.Value & 0xFF] = code;
                }
                else
                {
                    twoBytes[code.Value & 0xFF] = code;
                }
            }

            using var stream = File.OpenRead(assemblyPath);
            using var file = new PEReader(stream);
            var metadata = file.GetMetadataReader();

            foreach (var handle in metadata.MethodDefinitions)
            {
                var method = metadata.GetMethodDefinition(handle);

                if (method.RelativeVirtualAddress == 0)
                {
                    continue;
                }

                var owner = metadata.GetTypeDefinition(method.GetDeclaringType());
                var methodName = $"{metadata.GetString(owner.Namespace)}.{metadata.GetString(owner.Name)}.{metadata.GetString(method.Name)}";
                var code = file.GetMethodBody(method.RelativeVirtualAddress).GetILBytes()!;

                for (var position = 0; position < code.Length;)
                {
                    var opCode = code[position] == 0xFE ? twoBytes[code[position + 1]] : oneByte[code[position]];
                    position += opCode.Size;

                    if (opCode.OperandType == OperandType.InlineMethod)
                    {
                        var token = MetadataTokens.EntityHandle(BitConverter.ToInt32(code, position));

                        if (token.Kind == HandleKind.MemberReference)
                        {
                            var member = metadata.GetMemberReference((MemberReferenceHandle)token);
                            var name = metadata.GetString(member.Name);

                            if (name.StartsWith("get_", StringComparison.Ordinal) && member.Parent.Kind == HandleKind.TypeReference)
                            {
                                var type = metadata.GetTypeReference((TypeReferenceHandle)member.Parent);

                                yield return (methodName, $"{metadata.GetString(type.Namespace)}.{metadata.GetString(type.Name)}", name.Substring(4));
                            }
                        }
                    }

                    position += OperandSize(opCode.OperandType, code, position);
                }
            }
        }

        /// <summary>
        /// The size of the operand of an instruction.
        /// </summary>
        private static int OperandSize(OperandType type, byte[] code, int position)
        {
            switch (type)
            {
                case OperandType.InlineNone:
                    return 0;
                case OperandType.ShortInlineBrTarget:
                case OperandType.ShortInlineI:
                case OperandType.ShortInlineVar:
                    return 1;
                case OperandType.InlineVar:
                    return 2;
                case OperandType.InlineI8:
                case OperandType.InlineR:
                    return 8;
                case OperandType.InlineSwitch:
                    return 4 + (4 * BitConverter.ToInt32(code, position));
                default:
                    return 4;
            }
        }
    }
}
