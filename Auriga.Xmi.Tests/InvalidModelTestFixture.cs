// ------------------------------------------------------------------------------------------------
// <copyright file="InvalidModelTestFixture.cs" company="Starion Group S.A.">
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
    using System.Linq;
    using System.Text;
    using System.Threading;

    using Auriga.Model.Cs;
    using Auriga.Model.La;
    using Auriga.Xmi.Core.Readers;

    using NUnit.Framework;

    /// <summary>
    /// Tests that a read stops with an exception at a model that breaks a rule, in the main document and in
    /// a fragment, and that a document or model that nests its elements too deep for the stack of the thread
    /// ends in an exception that can be caught.
    /// </summary>
    [TestFixture]
    public class InvalidModelTestFixture
    {
        /// <summary>
        /// The stack, in bytes, of the thread on which the deep documents are read and written. It is small, so
        /// that a document does not have to be large to be too deep.
        /// </summary>
        private const int SmallStack = 512 * 1024;

        private const string Namespaces =
            "xmi:version=\"2.0\" xmlns:xmi=\"http://www.omg.org/XMI\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" " +
            "xmlns:la=\"http://www.polarsys.org/capella/core/la/7.0.0\" " +
            "xmlns:cs=\"http://www.polarsys.org/capella/core/cs/7.0.0\" " +
            "xmlns:datavalue=\"http://www.polarsys.org/capella/core/information/datavalue/7.0.0\"";

        private string directory = null!;

        [SetUp]
        public void SetUp()
        {
            this.directory = Path.Combine(Path.GetTempPath(), "auriga-invalid-model-" + Guid.NewGuid().ToString("N"));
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

        [TestCase("<ownedFunctions href=\"#root\"/>", "root", TestName = "Verify_that_a_root_that_contains_itself_stops_the_read")]
        [TestCase("<ownedFunctions xsi:type=\"la:LogicalFunction\" id=\"a\"><ownedFunctions href=\"#root\"/></ownedFunctions>", "a", TestName = "Verify_that_a_root_inside_its_own_child_stops_the_read")]
        [TestCase("<ownedFunctions xsi:type=\"la:LogicalFunction\" id=\"a\"><ownedFunctions href=\"#a\"/></ownedFunctions>", "a", TestName = "Verify_that_a_child_that_contains_itself_stops_the_read")]
        public void Verify_that_an_element_that_contains_itself_stops_the_read(string content, string expectedElementId)
        {
            var exception = Assert.Throws<InvalidModelException>(() => Read(Function("root", content)));

            Assert.Multiple(() =>
            {
                Assert.That(exception!.DocumentName, Is.EqualTo("model.capella"));
                Assert.That(exception.ElementId, Is.EqualTo(expectedElementId));
                Assert.That(exception.Message, Does.Contain("model.capella").And.Contain("OwnedFunctions"));
                Assert.That(exception.InnerException, Is.InstanceOf<InvalidOperationException>());
            });
        }

        [Test]
        public void Verify_that_an_element_that_contains_itself_through_a_single_valued_property_stops_the_read()
        {
            const string Xml =
                "<datavalue:BinaryExpression " + Namespaces + " id=\"root\">" +
                "<ownedLeftOperand xsi:type=\"datavalue:BinaryExpression\" id=\"a\"><ownedLeftOperand href=\"#root\"/></ownedLeftOperand>" +
                "</datavalue:BinaryExpression>";

            var exception = Assert.Throws<InvalidModelException>(() => Read(Xml));

            Assert.Multiple(() =>
            {
                Assert.That(exception!.ElementId, Is.EqualTo("a"));
                Assert.That(exception.Message, Does.Contain("OwnedLeftOperand").And.Contain("'root'"));
            });
        }

        [Test]
        public void Verify_that_an_element_in_two_containment_lists_stops_the_read()
        {
            var exception = Assert.Throws<InvalidModelException>(() => Read(Function(
                "root",
                "<ownedFunctions xsi:type=\"la:LogicalFunction\" id=\"a\"><ownedFunctions xsi:type=\"la:LogicalFunction\" id=\"x\"/></ownedFunctions>" +
                "<ownedFunctions xsi:type=\"la:LogicalFunction\" id=\"b\"><ownedFunctions href=\"#x\"/></ownedFunctions>")));

            Assert.Multiple(() =>
            {
                Assert.That(exception!.DocumentName, Is.EqualTo("model.capella"));
                Assert.That(exception.ElementId, Is.EqualTo("b"));
                Assert.That(exception.Message, Does.Contain("'x'").And.Contain("already belongs to another container"));
                Assert.That(exception.InnerException, Is.InstanceOf<InvalidOperationException>());
            });
        }

        [TestCase("<ownedMigratedElements href=\"#a\"/>", TestName = "Verify_that_an_element_in_two_containment_lists_of_one_element_stops_the_read")]
        [TestCase("<ownedFunctions xsi:type=\"la:LogicalFunction\" id=\"b\"><ownedMigratedElements href=\"#a\"/></ownedFunctions>", TestName = "Verify_that_an_element_in_containment_lists_with_different_names_stops_the_read")]
        public void Verify_that_an_element_in_two_different_containment_lists_stops_the_read(string content)
        {
            Assert.That(
                () => Read(Function("root", "<ownedFunctions xsi:type=\"la:LogicalFunction\" id=\"a\"/>" + content)),
                Throws.TypeOf<InvalidModelException>().With.Message.Contains("'a'").And.Message.Contains("already belongs to another container"));
        }

        [TestCase("abstractType=\"#c\"", "<ownedAbstractType xsi:type=\"la:LogicalComponent\" id=\"c\"/>", TestName = "Verify_that_an_element_can_refer_to_an_element_it_contains")]
        [TestCase("abstractType=\"#c\"", "<ownedAbstractType xsi:type=\"la:LogicalComponent\" id=\"c\"/><ownedAbstractType href=\"#c\"/>", TestName = "Verify_that_an_element_that_is_mentioned_twice_in_one_property_is_read")]
        public void Verify_that_an_element_in_one_containment_property_is_read(string attribute, string content)
        {
            var part = (IPart)Read($"<cs:Part {Namespaces} id=\"p\" {attribute}>{content}</cs:Part>").Root;

            Assert.Multiple(() =>
            {
                Assert.That(part.OwnedAbstractType?.Id, Is.EqualTo("c"));
                Assert.That(part.OwnedAbstractType?.Container, Is.SameAs(part));
                Assert.That(part.AbstractType, Is.SameAs(part.OwnedAbstractType));
            });
        }

        [TestCase("X", "R", TestName = "Verify_that_a_loop_through_an_element_that_is_contained_twice_stops_the_read")]
        [TestCase("R", "X", TestName = "Verify_that_such_a_loop_stops_the_read_in_the_other_order_too")]
        public void Verify_that_a_loop_through_an_element_that_is_contained_twice_stops_the_read(string left, string right)
        {
            string Operand(string property, string id)
            {
                var content = id == "X"
                    ? "<ownedLeftOperand href=\"#A\"/>"
                    : "<ownedLeftOperand xsi:type=\"datavalue:BinaryExpression\" id=\"A\"><ownedRightOperand href=\"#R\"/></ownedLeftOperand>";

                return $"<{property} xsi:type=\"datavalue:BinaryExpression\" id=\"{id}\">{content}</{property}>";
            }

            var xml = $"<datavalue:BinaryExpression {Namespaces} id=\"P\">{Operand("ownedLeftOperand", left)}{Operand("ownedRightOperand", right)}</datavalue:BinaryExpression>";

            Assert.That(() => Read(xml), Throws.TypeOf<InvalidModelException>());
        }

        [TestCase("<ownedLeftOperand xsi:type=\"datavalue:BinaryExpression\" id=\"a\"/><ownedRightOperand href=\"#a\"/>", "root", TestName = "Verify_that_an_element_in_two_properties_of_one_element_stops_the_read")]
        [TestCase("<ownedLeftOperand xsi:type=\"datavalue:BinaryExpression\" id=\"a\"/><ownedRightOperand xsi:type=\"datavalue:BinaryExpression\" id=\"b\"><ownedLeftOperand href=\"#a\"/></ownedRightOperand>", "b", TestName = "Verify_that_an_element_in_properties_of_two_elements_stops_the_read")]
        public void Verify_that_an_element_in_two_single_valued_properties_stops_the_read(string content, string expectedElementId)
        {
            var exception = Assert.Throws<InvalidModelException>(() => Read($"<datavalue:BinaryExpression {Namespaces} id=\"root\">{content}</datavalue:BinaryExpression>"));

            Assert.Multiple(() =>
            {
                Assert.That(exception!.ElementId, Is.EqualTo(expectedElementId));
                Assert.That(exception.Message, Does.Contain("'a'").And.Contain("already belongs to another container"));
            });
        }

        [Test]
        public void Verify_that_elements_of_two_documents_that_contain_each_other_stop_the_read()
        {
            this.Save("model.capella", Function("root", "<ownedFunctions xsi:type=\"la:LogicalFunction\" href=\"a.capellafragment#a\"/>"));
            this.Save("a.capellafragment", Function("a", "<ownedFunctions xsi:type=\"la:LogicalFunction\" href=\"model.capella#root\"/>"));

            Assert.That(() => this.ReadMainFile(), Throws.TypeOf<InvalidModelException>());
        }

        [Test]
        public void Verify_that_a_broken_rule_in_a_fragment_stops_the_read()
        {
            this.Save("model.capella", Function("root", "<ownedFunctions xsi:type=\"la:LogicalFunction\" href=\"a.capellafragment#a\"/>"));
            this.Save("a.capellafragment", Function("a", "<ownedFunctions xsi:type=\"la:LogicalFunction\" id=\"b\"><ownedFunctions href=\"#b\"/></ownedFunctions>"));

            var exception = Assert.Throws<InvalidModelException>(() => this.ReadMainFile());

            Assert.That(exception!.DocumentName, Is.EqualTo("a.capellafragment"));
        }

        [Test]
        public void Verify_that_a_document_that_nests_too_deep_stops_the_read_at_once()
        {
            // The document ends without its end tags, so a reader that would go on to the end of it would
            // report that instead.
            var xml = "<la:LogicalFunction " + Namespaces + " id=\"root\">" + OpenTags(5000);

            var exception = RunOnSmallStack(() => Read(xml));

            Assert.Multiple(() =>
            {
                Assert.That(exception, Is.TypeOf<InsufficientExecutionStackException>());
                Assert.That(exception!.Message, Does.Contain("model.capella"));
            });
        }

        [Test]
        public void Verify_that_a_fragment_that_nests_too_deep_stops_the_read()
        {
            this.Save("model.capella", Function("root", "<ownedFunctions xsi:type=\"la:LogicalFunction\" href=\"a.capellafragment#a\"/>"));
            this.Save("a.capellafragment", Function("a", OpenTags(5000) + CloseTags(5000)));

            var exception = RunOnSmallStack(() => this.ReadMainFile());

            Assert.Multiple(() =>
            {
                Assert.That(exception, Is.TypeOf<InsufficientExecutionStackException>());
                Assert.That(exception!.Message, Does.Contain("a.capellafragment"));
            });
        }

        [Test]
        public void Verify_that_a_model_that_nests_deeper_than_any_known_model_is_read_and_written()
        {
            var xml = Function("root", OpenTags(50) + CloseTags(50));

            var exception = RunOnSmallStack(() =>
            {
                var result = Read(xml);
                Assert.That(result.Root.QueryAllContainedElements().Count(), Is.EqualTo(50));

                using var stream = new MemoryStream();
                XmiWriterBuilder.Create().Build().WriteDocument(result.Root, stream, "model.capella");
                Assert.That(Encoding.UTF8.GetString(stream.ToArray()), Does.Contain("id=\"f49\""));
            });

            Assert.That(exception, Is.Null);
        }

        // At 1000 levels the elements are what does not fit on the stack; at 5000 it is already the search for
        // the namespaces they use, which comes first.
        [TestCase(1000)]
        [TestCase(5000)]
        public void Verify_that_a_model_that_nests_too_deep_cannot_be_written(int depth)
        {
            var root = NestedFunctions(depth);

            var exception = RunOnSmallStack(() => XmiWriterBuilder.Create().Build().WriteDocument(root, Stream.Null, "model.capella"));

            Assert.That(exception, Is.TypeOf<InsufficientExecutionStackException>());
        }

        [TestCase(1000)]
        [TestCase(5000)]
        public void Verify_that_a_model_that_nests_too_deep_leaves_the_existing_file_unchanged(int depth)
        {
            var root = NestedFunctions(depth);
            this.Save("model.capella", "existing");

            var exception = RunOnSmallStack(() => XmiWriterBuilder.Create().Build().Write(root, Path.Combine(this.directory, "model.capella")));

            Assert.Multiple(() =>
            {
                Assert.That(exception, Is.TypeOf<InsufficientExecutionStackException>());
                Assert.That(File.ReadAllText(Path.Combine(this.directory, "model.capella")), Is.EqualTo("existing"));
            });
        }

        [Test]
        public void Verify_that_no_document_is_written_when_one_of_them_cannot_be_written()
        {
            var root = new LogicalFunction { Id = "root", SourceDocument = "model.capella" };
            var fragment = NestedFunctions(1000);
            fragment.SourceDocument = "fragments/a.capellafragment";
            root.OwnedFunctions.Add(fragment);

            var exception = RunOnSmallStack(() => XmiWriterBuilder.Create().Build().Write(root, Path.Combine(this.directory, "model.capella")));

            Assert.Multiple(() =>
            {
                Assert.That(exception, Is.TypeOf<InsufficientExecutionStackException>());
                Assert.That(Directory.EnumerateFileSystemEntries(this.directory), Is.Empty);
            });
        }

        private static LogicalFunction NestedFunctions(int depth)
        {
            var root = new LogicalFunction { Id = "f0" };
            for (var index = 1; index < depth; index++)
            {
                var parent = new LogicalFunction { Id = "f" + index };
                parent.OwnedFunctions.Add(root);
                root = parent;
            }

            return root;
        }

        private static string Function(string id, string content)
        {
            return $"<la:LogicalFunction {Namespaces} id=\"{id}\">{content}</la:LogicalFunction>";
        }

        private static string OpenTags(int count)
        {
            return string.Concat(Enumerable.Range(0, count).Select(index => $"<ownedFunctions xsi:type=\"la:LogicalFunction\" id=\"f{index}\">"));
        }

        private static string CloseTags(int count)
        {
            return string.Concat(Enumerable.Repeat("</ownedFunctions>", count));
        }

        private static XmiReaderResult Read(string xml)
        {
            using var stream = new MemoryStream(Encoding.UTF8.GetBytes(xml));

            return XmiReaderBuilder.Create().Build().Read(stream, "model.capella");
        }

        /// <summary>
        /// Runs an action on a thread with a small stack.
        /// </summary>
        /// <param name="action">the action to run</param>
        /// <returns>the exception the action ended with, or <c>null</c></returns>
        private static Exception? RunOnSmallStack(Action action)
        {
            Exception? result = null;

            var thread = new Thread(
                () =>
                {
                    try
                    {
                        action();
                    }
                    catch (Exception exception)
                    {
                        result = exception;
                    }
                },
                SmallStack);

            thread.Start();
            thread.Join();

            return result;
        }

        private XmiReaderResult ReadMainFile()
        {
            return XmiReaderBuilder.Create().Build().Read(Path.Combine(this.directory, "model.capella"));
        }

        private void Save(string name, string xml)
        {
            File.WriteAllText(Path.Combine(this.directory, name), xml);
        }
    }
}
