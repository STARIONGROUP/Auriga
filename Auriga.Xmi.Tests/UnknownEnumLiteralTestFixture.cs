// ------------------------------------------------------------------------------------------------
// <copyright file="UnknownEnumLiteralTestFixture.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Xmi.Tests
{
    using System;
    using System.IO;
    using System.Text;

    using NUnit.Framework;

    /// <summary>
    /// Tests how the reader handles an enumeration literal the generated provider does not recognize.
    /// The metamodel declares the full set of literals, so an unrecognized one means the
    /// document was written against a different metamodel version or by a tool Auriga does not model.
    /// It is reported rather than silently leaving the property at its default, which is what the
    /// previous case-insensitive <c>Enum.TryParse</c> did.
    /// </summary>
    [TestFixture]
    public class UnknownEnumLiteralTestFixture
    {
        private const string Xml =
            "<?xml version=\"1.0\" encoding=\"UTF-8\"?>" +
            "<org.polarsys.capella.core.data.pa:PhysicalComponent " +
            "xmlns:org.polarsys.capella.core.data.pa=\"http://www.polarsys.org/capella/core/pa/7.0.0\" " +
            "id=\"pc-1\" nature=\"NOT_A_NATURE\"/>";

        private static MemoryStream Document() => new MemoryStream(Encoding.UTF8.GetBytes(Xml));

        [TestCase(false)]
        [TestCase(true)]
        public void Verify_that_an_unknown_literal_stops_the_read(bool useStrictReading)
        {
            using var stream = Document();

            var reader = XmiReaderBuilder.Create().UsingSettings(settings => settings.UseStrictReading = useStrictReading).Build();

            Assert.That(
                () => reader.Read(stream, "unknown-enum"),
                Throws.TypeOf<InvalidModelException>().With.Message.Contains("NOT_A_NATURE").And.Message.Contains("newer version of Capella"));
        }

        [TestCase(false)]
        [TestCase(true)]
        public void Verify_that_an_unknown_literal_leaves_the_default_when_invalid_models_are_read(bool useStrictReading)
        {
            using var stream = Document();
            using var loggerFactory = new WarningLoggerFactory();

            var reader = XmiReaderBuilder.Create()
                .UsingSettings(settings =>
                {
                    settings.UseStrictReading = useStrictReading;
                    settings.ReadInvalidModels = true;
                })
                .WithLogger(loggerFactory)
                .Build();

            var component = (Auriga.Model.Pa.IPhysicalComponent)reader.Read(stream, "unknown-enum").Root;

            Assert.Multiple(() =>
            {
                Assert.That(component.Id, Is.EqualTo("pc-1"), "the rest of the element is still read");
                Assert.That(component.Nature, Is.Null, "the feature is left unset rather than guessed at");
                Assert.That(loggerFactory.Warnings, Has.One.Contains("NOT_A_NATURE"));
            });
        }

        [Test]
        public void Verify_that_a_valid_literal_still_reads()
        {
            var xml = Xml.Replace("NOT_A_NATURE", "NODE", StringComparison.Ordinal);
            using var stream = new MemoryStream(Encoding.UTF8.GetBytes(xml));

            var result = XmiReaderBuilder.Create().Build().Read(stream, "unknown-enum");
            var component = (Auriga.Model.Pa.IPhysicalComponent)result.Root;

            Assert.That(component.Nature, Is.EqualTo(Auriga.Model.Pa.PhysicalComponentNature.NODE));
        }
    }
}
