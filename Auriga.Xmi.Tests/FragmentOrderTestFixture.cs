// ------------------------------------------------------------------------------------------------
// <copyright file="FragmentOrderTestFixture.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Xmi.Tests
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Xml.Linq;

    using Auriga.Diagram.Viewpoint;
    using Auriga.Model.Capellamodeller;
    using Auriga.Xmi.Core.Readers;

    using NUnit.Framework;

    /// <summary>
    /// Tests that an element stored in a fragment keeps its place in the list that contains it, when the model
    /// is read and when it is written.
    /// </summary>
    [TestFixture]
    public class FragmentOrderTestFixture
    {
        private const string Namespaces =
            "xmi:version=\"2.0\" xmlns:xmi=\"http://www.omg.org/XMI\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" " +
            "xmlns:capellamodeller=\"http://www.polarsys.org/capella/core/modeller/7.0.0\" " +
            "xmlns:viewpoint=\"http://www.eclipse.org/sirius/1.1.0\"";

        private static readonly XNamespace Xmi = "http://www.omg.org/XMI";

        private string directory = null!;

        [SetUp]
        public void SetUp()
        {
            this.directory = Path.Combine(Path.GetTempPath(), "auriga-fragment-order-" + Guid.NewGuid().ToString("N"));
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

        // A name that starts with f is stored in a fragment, and one that starts with m in a missing fragment.
        [TestCase("f1 a b")]
        [TestCase("a f1 b")]
        [TestCase("a b f1")]
        [TestCase("f1 f2 a f3 f4 b f5 f6")]
        [TestCase("f2 f1")]
        [TestCase("m1 a b")]
        [TestCase("a m1 b")]
        [TestCase("a b m1")]
        [TestCase("m1 f1 m2 a m3 f2 m4 m5 f3 b f4 m6")]
        [TestCase("m1 m2")]
        public void Verify_that_a_list_keeps_the_order_of_the_file(string order)
        {
            var result = this.ReadProject(order);
            var written = this.Write(result);

            Assert.Multiple(() =>
            {
                Assert.That(Roots(result), Is.EqualTo(string.Join(" ", order.Split(' ').Where(name => name[0] != 'm'))));
                Assert.That(written, Is.EqualTo(order));
            });
        }

        // The references to m1 and m2 did not resolve, so they are not in the list that is changed.
        [TestCase("a m1 b", "b a", "b a m1", TestName = "Verify_that_a_missing_fragment_stays_behind_an_element_that_is_moved")]
        [TestCase("a f1 m1 b", "f1 b a", "f1 m1 b a", TestName = "Verify_that_a_missing_fragment_stays_behind_a_fragment_that_is_moved")]
        [TestCase("m1 a b", "b a", "m1 b a", TestName = "Verify_that_a_missing_fragment_at_the_start_stays_there")]
        [TestCase("a f1 m1 b", "a b", "a m1 b", TestName = "Verify_that_a_missing_fragment_goes_behind_the_element_before_a_removed_fragment")]
        [TestCase("a m1 b m2 c", "a c", "a m1 m2 c", TestName = "Verify_that_a_missing_fragment_goes_behind_the_one_before_a_removed_element")]
        [TestCase("a m1 b", "b", "b m1", TestName = "Verify_that_a_missing_fragment_is_the_last_when_no_element_before_it_is_left")]
        [TestCase("a m1", "", "m1", TestName = "Verify_that_a_missing_fragment_is_written_when_the_list_is_empty")]
        public void Verify_the_order_of_a_changed_list(string order, string changed, string expected)
        {
            var result = this.ReadProject(order);
            var roots = ((IProject)result.Root).OwnedModelRoots;
            var elements = roots.ToDictionary(root => root.Id!);

            roots.Clear();
            foreach (var name in changed.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            {
                roots.Add(elements[name]);
            }

            Assert.That(this.Write(result), Is.EqualTo(expected));
        }

        [Test]
        public void Verify_that_an_element_added_in_code_does_not_come_between_an_element_and_the_missing_fragment_behind_it()
        {
            var result = this.ReadProject("a m1 b");
            ((IProject)result.Root).OwnedModelRoots.Insert(1, new SystemEngineering { Id = "new", SourceDocument = result.Root.SourceDocument });

            Assert.That(this.Write(result), Is.EqualTo("a m1 new b"));
        }

        [Test]
        public void Verify_that_a_fragment_that_is_referred_to_twice_does_not_change_the_order()
        {
            var result = this.ReadProject("a f1 b f1 f2 c");

            Assert.Multiple(() =>
            {
                Assert.That(Roots(result), Is.EqualTo("a f1 b f2 c"));
                Assert.That(this.Write(result), Is.EqualTo("a f1 b f2 c"));
            });
        }

        [Test]
        public void Verify_that_a_list_in_a_diagram_file_keeps_the_order_of_the_file()
        {
            const string Fragment = "<ownedViews xmi:type=\"viewpoint:DView\" href=";

            this.Save(
                "model.aird",
                $"<viewpoint:DAnalysis {Namespaces} xmi:id=\"analysis\">" + Fragment + "\"f1.airdfragment#f1\"/><ownedViews xmi:type=\"viewpoint:DView\" xmi:id=\"a\"/>" +
                Fragment + "\"m1.airdfragment#m1\"/>" + Fragment + "\"f2.airdfragment#f2\"/><ownedViews xmi:type=\"viewpoint:DView\" xmi:id=\"b\"/></viewpoint:DAnalysis>");
            this.Save("f1.airdfragment", $"<viewpoint:DView {Namespaces} xmi:id=\"f1\"/>");
            this.Save("f2.airdfragment", $"<viewpoint:DView {Namespaces} xmi:id=\"f2\"/>");

            var path = Path.Combine(this.directory, "model.aird");
            var result = XmiReaderBuilder.Create().Build().Read(path);
            XmiWriterBuilder.Create().Build().Write(result.Root, path);

            Assert.Multiple(() =>
            {
                Assert.That(((IDAnalysis)result.Root).OwnedViews.Select(view => view.Id), Is.EqualTo("f1 a f2 b".Split(' ')));
                Assert.That(Names(path, "ownedViews"), Is.EqualTo("f1 a m1 f2 b"));
            });
        }

        [Test]
        public void Verify_that_the_lists_of_a_real_model_keep_the_order_of_the_files()
        {
            var folder = Path.Combine(TestContext.CurrentContext.TestDirectory, "TestData", "fragmented-sysmodel");
            var result = Read(Path.Combine(folder, "sysmodel.capella"));
            XmiWriterBuilder.Create().Build().Write(result.Root, Path.Combine(this.directory, "sysmodel.capella"));

            var files = Directory.GetFiles(this.directory, "*", SearchOption.AllDirectories);

            Assert.Multiple(() =>
            {
                Assert.That(files, Has.Length.GreaterThan(1), "the model has fragments");

                foreach (var file in files)
                {
                    var name = Path.GetRelativePath(this.directory, file);
                    Assert.That(Lists(file), Is.EqualTo(Lists(Path.Combine(folder, name))), name);
                }
            });
        }

        private static XmiReaderResult Read(string path)
        {
            return XmiReaderBuilder.Create().BuildCapellaModelLoader().Load(path);
        }

        private static string Roots(XmiReaderResult result)
        {
            return string.Join(" ", ((IProject)result.Root).OwnedModelRoots.Select(root => root.Id));
        }

        private static string Names(string path, string role)
        {
            return string.Join(" ", XDocument.Load(path).Descendants(role).Select(Name));
        }

        /// <summary>
        /// Lists the children of each element of a file, by the name of the list, in the order of the file.
        /// </summary>
        private static List<string> Lists(string path)
        {
            return XDocument.Load(path).Descendants()
                .SelectMany(parent => parent.Elements().GroupBy(child => child.Name.LocalName).Select(list => $"{Name(parent)} {list.Key}: {string.Join(" ", list.Select(Name))}"))
                .OrderBy(line => line, StringComparer.Ordinal)
                .ToList();
        }

        private static string? Name(XElement element)
        {
            var identifier = element.Attribute("id")?.Value ?? element.Attribute(Xmi + "id")?.Value ?? element.Attribute("href")?.Value;

            return identifier?.Substring(identifier.IndexOf('#') + 1);
        }

        private XmiReaderResult ReadProject(string order)
        {
            const string Type = "<ownedModelRoots xsi:type=\"capellamodeller:SystemEngineering\"";
            var names = order.Split(' ');

            this.Save(
                "model.capella",
                $"<capellamodeller:Project {Namespaces} id=\"project\">" +
                string.Concat(names.Select(name => name[0] is 'f' or 'm' ? $"{Type} href=\"{name}.capellafragment#{name}\"/>" : $"{Type} id=\"{name}\"/>")) +
                "</capellamodeller:Project>");

            foreach (var name in names.Where(name => name[0] == 'f'))
            {
                this.Save($"{name}.capellafragment", $"<capellamodeller:SystemEngineering {Namespaces} id=\"{name}\"/>");
            }

            return Read(Path.Combine(this.directory, "model.capella"));
        }

        private string Write(XmiReaderResult result)
        {
            var path = Path.Combine(this.directory, "model.capella");
            XmiWriterBuilder.Create().Build().Write(result.Root, path);

            return Names(path, "ownedModelRoots");
        }

        private void Save(string name, string xml)
        {
            File.WriteAllText(Path.Combine(this.directory, name), xml);
        }
    }
}
