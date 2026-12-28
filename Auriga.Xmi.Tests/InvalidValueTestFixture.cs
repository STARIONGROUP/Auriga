// ------------------------------------------------------------------------------------------------
// <copyright file="InvalidValueTestFixture.cs" company="Starion Group S.A.">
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

    using Auriga.Diagram.Diagram.Description;
    using Auriga.Diagram.Notation;
    using Auriga.Model.Capellacore;
    using Auriga.Model.Requirements;
    using Auriga.Xmi.Core.Readers;

    using NUnit.Framework;

    /// <summary>
    /// Tests that a value that is not valid for the type of its property stops the read, and that it is
    /// ignored with a warning when <see cref="XmiReaderSettings.ReadInvalidModels"/> is set.
    /// </summary>
    [TestFixture]
    public class InvalidValueTestFixture
    {
        private const string Namespaces =
            "xmlns:xmi=\"http://www.omg.org/XMI\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" " +
            "xmlns:la=\"http://www.polarsys.org/capella/core/la/7.0.0\" " +
            "xmlns:pa=\"http://www.polarsys.org/capella/core/pa/7.0.0\" " +
            "xmlns:capellacore=\"http://www.polarsys.org/capella/core/core/7.0.0\" " +
            "xmlns:capellamodeller=\"http://www.polarsys.org/capella/core/modeller/7.0.0\" " +
            "xmlns:libraries=\"http://www.polarsys.org/capella/common/libraries/7.0.0\" " +
            "xmlns:Requirements=\"http://www.polarsys.org/kitalpha/requirements\" " +
            "xmlns:diagram=\"http://www.eclipse.org/sirius/diagram/1.1.0\" " +
            "xmlns:description=\"http://www.eclipse.org/sirius/diagram/description/1.1.0\" " +
            "xmlns:notation=\"http://www.eclipse.org/gmf/runtime/1.0.3/notation\"";

        private static readonly int[] ExpectedValues = { 1, 3 };

        private string directory = null!;

        [SetUp]
        public void SetUp()
        {
            this.directory = Path.Combine(Path.GetTempPath(), "auriga-invalid-value-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(this.directory);
        }

        [TearDown]
        public void TearDown()
        {
            if (Directory.Exists(this.directory))
            {
                Directory.Delete(this.directory, recursive: true);
            }
        }

        [TestCase("la:LogicalFunction", "visibleInDoc", "maybe", "boolean")]
        [TestCase("la:LogicalFunction", "visibleInDoc", "1", "boolean")]
        [TestCase("la:LogicalFunction", "visibleInDoc", " ", "boolean")]
        [TestCase("capellacore:IntegerPropertyValue", "value", "1.5", "32-bit integer")]
        [TestCase("capellacore:IntegerPropertyValue", "value", "2147483648", "32-bit integer")]
        [TestCase("capellacore:FloatPropertyValue", "value", "1,5", "number")]
        [TestCase("Requirements:RealValueAttribute", "value", "much", "number")]
        [TestCase("Requirements:Requirement", "ReqIFForeignID", "REQ-1", "integer")]
        [TestCase("Requirements:DateValueAttribute", "value", "tomorrow", "date")]
        [TestCase("libraries:ModelVersion", "lastModifiedFileStamp", "x", "64-bit integer")]
        [TestCase("pa:PhysicalComponent", "nature", "node", "PhysicalComponentNature")]
        [TestCase("notation:Bounds", "x", "left", "32-bit integer")]
        public void Verify_that_an_invalid_value_stops_the_read(string type, string attribute, string value, string expectedType)
        {
            var xml = $"<{type} {Namespaces}\n  id=\"a\" {attribute}=\"{value}\"/>";

            var exception = Assert.Throws<InvalidModelException>(() => Read(xml));

            Assert.Multiple(() =>
            {
                Assert.That(exception!.DocumentName, Is.EqualTo("model"));
                Assert.That(exception.ElementId, Is.EqualTo("a"));
                Assert.That(exception.LineNumber, Is.EqualTo(1));
                Assert.That(exception.LinePosition, Is.EqualTo(2));
                Assert.That(
                    exception.Message,
                    Does.StartWith($"The {type.Split(':')[1]} 'a' in the document 'model' is not valid at line 1, position 2: the value '{value}' of '{attribute}' is not a valid {expectedType}."));
            });
        }

        [TestCase("BooleanListValueStyle", "booleanListValue", "maybe", "boolean")]
        [TestCase("IntListValueStyle", "intListValue", "one", "32-bit integer")]
        [TestCase("DoubleListValueStyle", "doubleListValue", "", "number")]
        public void Verify_that_an_invalid_value_in_a_child_element_stops_the_read(string type, string feature, string value, string expectedType)
        {
            var xml = $"<notation:{type} {Namespaces} xmi:id=\"a\">\n\n  <{feature}>{value}</{feature}\n></notation:{type}>";

            var exception = Assert.Throws<InvalidModelException>(() => Read(xml));

            Assert.Multiple(() =>
            {
                Assert.That(exception!.Message, Does.Contain($"the value '{value}' of '{feature}' is not a valid {expectedType}."));
                Assert.That((exception.LineNumber, exception.LinePosition), Is.EqualTo((3, 4)), "the place of the child element");
            });
        }

        [TestCase(" labelFormat=\"italic wavy\"/>")]
        [TestCase("><labelFormat>italic</labelFormat><labelFormat>wavy</labelFormat></diagram:Square>")]
        public void Verify_that_an_unknown_literal_in_a_list_stops_the_read(string content)
        {
            Assert.That(
                () => Read($"<diagram:Square {Namespaces} uid=\"a\"{content}"),
                Throws.TypeOf<InvalidModelException>().With.Message.Contains("the value 'wavy' of 'labelFormat' is not a valid FontFormat."));
        }

        [TestCase("<notation:BooleanListValueStyle {0} xmi:id=\"a\"><booleanListValue xsi:nil=\"true\"/></notation:BooleanListValueStyle>")]
        [TestCase("<notation:DoubleListValueStyle {0} xmi:id=\"a\"><doubleListValue xsi:nil=\"true\"/></notation:DoubleListValueStyle>")]
        [TestCase("<diagram:Square {0} uid=\"a\"><labelFormat xsi:nil=\"true\"/></diagram:Square>")]
        public void Verify_that_an_empty_value_that_EMF_writes_in_a_list_is_ignored(string xml)
        {
            using var loggerFactory = new WarningLoggerFactory();

            Read(xml.Replace("{0}", Namespaces, StringComparison.Ordinal), loggerFactory: loggerFactory);

            Assert.That(loggerFactory.Warnings, Is.Empty);
        }

        [TestCase("topToBottom", LayoutDirection.TopToBottom)]
        [TestCase("bottomToTop", LayoutDirection.BottomToTop)]
        public void Verify_that_a_literal_that_differs_from_its_name_is_read(string value, LayoutDirection expected)
        {
            var layout = (ICompositeLayout)Read($"<description:CompositeLayout {Namespaces} direction=\"{value}\"/>").Root;

            Assert.That(layout.Direction, Is.EqualTo(expected));
        }

        [TestCase("2024-03-05T10:11:12.345+0100")]
        [TestCase("2024-03-05T10:11:12.345")]
        [TestCase("2024-03-05T10:11:12")]
        [TestCase("2024-03-05T10:11")]
        [TestCase("2024-03-05")]
        public void Verify_that_every_date_format_of_EMF_is_read(string value)
        {
            var date = (IDateValueAttribute)Read($"<Requirements:DateValueAttribute {Namespaces} id=\"a\" value=\"{value}\"/>").Root;

            Assert.That((date.Value?.Year, date.Value?.Month), Is.EqualTo((2024, 3)));
        }

        [TestCase("1.0E-5", 1.0E-5f)]
        [TestCase("NaN", float.NaN)]
        [TestCase("-Infinity", float.NegativeInfinity)]
        public void Verify_that_every_form_of_a_number_that_EMF_writes_is_read(string value, float expected)
        {
            var number = (IFloatPropertyValue)Read($"<capellacore:FloatPropertyValue {Namespaces} id=\"a\" value=\"{value}\"/>").Root;

            Assert.That(number.Value, Is.EqualTo(expected));
        }

        [TestCase("la:LogicalFunction", "visibleInDoc")]
        [TestCase("capellacore:IntegerPropertyValue", "value")]
        [TestCase("pa:PhysicalComponent", "nature")]
        public void Verify_that_an_empty_value_is_ignored(string type, string attribute)
        {
            using var loggerFactory = new WarningLoggerFactory();

            Read($"<{type} {Namespaces} id=\"a\" {attribute}=\"\"/>", loggerFactory: loggerFactory);

            Assert.That(loggerFactory.Warnings, Is.Empty);
        }

        [Test]
        public void Verify_that_an_invalid_value_is_ignored_with_a_warning_when_invalid_models_are_read()
        {
            using var loggerFactory = new WarningLoggerFactory();
            var xml =
                $"<capellacore:IntegerPropertyValue {Namespaces} id=\"a\" name=\"kept\" visibleInDoc=\"maybe\" value=\"x\"/>";

            var root = (IIntegerPropertyValue)Read(xml, readInvalidModels: true, loggerFactory).Root;

            Assert.Multiple(() =>
            {
                Assert.That(root.VisibleInDoc, Is.True, "the default value");
                Assert.That(root.Value, Is.Null, "the default value");
                Assert.That(root.Name, Is.EqualTo("kept"));
                Assert.That(loggerFactory.Warnings, Has.Count.EqualTo(2));
                Assert.That(loggerFactory.Warnings, Has.One.Contains("the value 'maybe' of 'visibleInDoc' is not a valid boolean"));
                Assert.That(loggerFactory.Warnings, Has.One.Contains("the value 'x' of 'value' is not a valid 32-bit integer"));
            });
        }

        [Test]
        public void Verify_that_the_other_values_of_a_list_are_read_when_invalid_models_are_read()
        {
            var xml =
                $"<notation:IntListValueStyle {Namespaces} xmi:id=\"a\"><intListValue>1</intListValue><intListValue>x</intListValue><intListValue>3</intListValue></notation:IntListValueStyle>";

            var root = (IIntListValueStyle)Read(xml, readInvalidModels: true).Root;

            Assert.That(root.IntListValue, Is.EqualTo(ExpectedValues));
        }

        [TestCase(false)]
        [TestCase(true)]
        public void Verify_that_an_invalid_value_in_a_fragment_is_not_ignored(bool readInvalidModels)
        {
            this.Save("model.capella", $"<la:LogicalFunction {Namespaces} id=\"root\"><ownedFunctions xsi:type=\"la:LogicalFunction\" href=\"fragments/a.capellafragment#x\"/></la:LogicalFunction>");
            this.Save("fragments/a.capellafragment", $"<la:LogicalFunction {Namespaces} id=\"x\" visibleInDoc=\"maybe\"/>");

            this.VerifyFiles("model.capella", "fragments/a.capellafragment", readInvalidModels);
        }

        [TestCase(false)]
        [TestCase(true)]
        public void Verify_that_an_invalid_value_in_a_library_is_not_ignored(bool readInvalidModels)
        {
            this.Save("library/.project", "<projectDescription><name>LibraryProject</name></projectDescription>");
            this.Save(
                "library/library.capella",
                $"<capellamodeller:Project {Namespaces} id=\"library\"><ownedEnumerationPropertyTypes xsi:type=\"capellacore:EnumerationPropertyType\" id=\"type\"><ownedLiterals xsi:type=\"capellacore:EnumerationPropertyLiteral\" id=\"x\" visibleInDoc=\"maybe\"/></ownedEnumerationPropertyTypes></capellamodeller:Project>");
            this.Save("client/.project", "<projectDescription><name>ClientProject</name></projectDescription>");
            this.Save(
                "client/client.capella",
                $"<capellamodeller:Project {Namespaces} id=\"client\"><status xsi:type=\"capellacore:EnumerationPropertyLiteral\" href=\"platform:/resource/LibraryProject/library.capella#x\"/></capellamodeller:Project>");

            this.VerifyFiles("client/client.capella", "../library/library.capella", readInvalidModels);
        }

        private static XmiReaderResult Read(string xml, bool readInvalidModels = false, WarningLoggerFactory? loggerFactory = null)
        {
            using var stream = new MemoryStream(Encoding.UTF8.GetBytes(xml));
            using var scope = XmiReaderBuilder.Create().UsingSettings(settings => settings.ReadInvalidModels = readInvalidModels);

            if (loggerFactory != null)
            {
                scope.WithLogger(loggerFactory);
            }

            return scope.Build().Read(stream, "model");
        }

        /// <summary>
        /// Reads a model of which another document has an invalid value on the element with the ID x, and checks
        /// that this stops the read, or gives a warning.
        /// </summary>
        private void VerifyFiles(string mainFile, string documentName, bool readInvalidModels)
        {
            using var loggerFactory = new WarningLoggerFactory();
            using var scope = XmiReaderBuilder.Create()
                .UsingSettings(settings => settings.ReadInvalidModels = readInvalidModels)
                .WithLogger(loggerFactory);
            var reader = scope.Build();
            var path = Path.Combine(this.directory, mainFile);

            if (!readInvalidModels)
            {
                var exception = Assert.Throws<InvalidModelException>(() => reader.Read(path));

                Assert.That((exception!.DocumentName, exception.ElementId), Is.EqualTo((documentName, "x")));
                Assert.That(exception.Message, Does.Contain("the value 'maybe' of 'visibleInDoc' is not a valid boolean"));
                return;
            }

            var result = reader.Read(path);

            Assert.Multiple(() =>
            {
                Assert.That(result.UnresolvedReferences, Is.Empty);
                Assert.That(loggerFactory.Warnings, Has.One.Contains($"in the document '{documentName}' is not valid at line"));
            });
        }

        private void Save(string name, string xml)
        {
            var path = Path.Combine(this.directory, name);
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            File.WriteAllText(path, xml);
        }
    }
}
