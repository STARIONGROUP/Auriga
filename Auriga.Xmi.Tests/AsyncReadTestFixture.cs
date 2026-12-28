// ------------------------------------------------------------------------------------------------
// <copyright file="AsyncReadTestFixture.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Xmi.Tests
{
    using System;
    using System.Collections;
    using System.Collections.Concurrent;
    using System.Collections.Generic;
    using System.IO;
    using System.IO.Compression;
    using System.Linq;
    using System.Reflection;
    using System.Text;
    using System.Threading.Tasks;

    using Auriga.Core;
    using Auriga.Model.Capellamodeller;
    using Auriga.Xmi.Core.Readers;
    using Auriga.Xmi.Sources;

    using NUnit.Framework;

    /// <summary>
    /// Checks that an asynchronous read gives the same model as the synchronous read, and never reads a
    /// document synchronously.
    /// </summary>
    [TestFixture]
    [Parallelizable(ParallelScope.Children)]
    public class AsyncReadTestFixture
    {
        private const string Capella = "xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:m=\"http://www.polarsys.org/capella/core/modeller/7.0.0\" xmlns:vp=\"http://example.org/vp\"";

        private const string Sirius = "xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xmi=\"http://www.omg.org/XMI\" xmlns:viewpoint=\"http://www.eclipse.org/sirius/1.1.0\"";

        private static readonly string[] AnnotatedElements = { "n", "e", "d", "d2" };

        private static readonly string[] WrongPaths = { "/nothing", "/a/x.txt", "/a", "/b", "/c", " " };

        private static readonly ConcurrentDictionary<string, Lazy<byte[]>> Archives = new ConcurrentDictionary<string, Lazy<byte[]>>();

        private static readonly ConcurrentDictionary<Type, PropertyInfo[]> ValueLists = new ConcurrentDictionary<Type, PropertyInfo[]>();

        /// <summary>
        /// Gets the main documents of the test models.
        /// </summary>
        private static IEnumerable<string> TestModels()
        {
            var root = TestDataPath(string.Empty);

            return Directory.EnumerateFiles(root, "*", SearchOption.AllDirectories)
                .Where(file => Path.GetExtension(file) is ".capella" or ".melodymodeller" or ".aird")
                .Select(file => Path.GetRelativePath(root, file).Replace('\\', '/'))
                .OrderBy(file => file, StringComparer.Ordinal);
        }

        [TestCaseSource(nameof(TestModels))]
        public async Task Verify_that_a_test_model_reads_the_same_asynchronously(string model)
        {
            var path = TestDataPath(model);
            var folder = model.Substring(0, model.IndexOf('/'));
            var bytes = Archives.GetOrAdd(folder, name => new Lazy<byte[]>(() => ZipTestArchives.ZipDirectoryBytes(TestDataPath(name), name))).Value;

            var expected = await DescribeAsync(() => Task.FromResult(Load(path)));

            var diskSource = new AsyncOnlyDocumentSource(FileSystemDocumentSource.Instance);
            AssertSame(await DescribeAsync(() => LoadAsync(diskSource, path)), expected, "from disk");

            using var archive = new ZipArchive(new MemoryStream(bytes), ZipArchiveMode.Read);
            var zipSource = new AsyncOnlyDocumentSource(new ZipDocumentSource(archive));
            AssertSame(await DescribeAsync(() => LoadAsync(zipSource, "/" + model)), expected, "from a zip archive");

            Assert.Multiple(() =>
            {
                Assert.That(diskSource.Opened, Is.GreaterThan(0));
                Assert.That(diskSource.Closed, Is.EqualTo(diskSource.Opened));
                Assert.That(zipSource.Closed, Is.EqualTo(zipSource.Opened));
            });
        }

        [Test]
        public async Task Verify_that_every_overload_reads_the_same_asynchronously()
        {
            var capella = TestDataPath("coffee-machine/coffee-machine-demo.capella");
            var aird = TestDataPath("coffee-machine/coffee-machine-demo.aird");
            var folder = TestDataPath("coffee-machine");
            var extensions = new[] { ".capella" };
            using var factory = new XmiReaderFactory();

            var expectedCapella = Describe(factory.CreateReader().Read(capella));
            var expectedAird = Describe(factory.CreateReader().Read(aird, extensions));

            AssertSame(Describe(await factory.CreateReader().ReadAsync(capella)), expectedCapella, "reader, path");
            AssertSame(Describe(await factory.CreateReader().ReadAsync(aird, extensions)), expectedAird, "reader, path and extensions");
            AssertSame(Describe(await factory.CreateCapellaModelLoader().LoadAsync(folder)), expectedCapella, "loader, folder");
            AssertSame(Describe(await factory.CreateAirdModelLoader().LoadAsync(folder)), expectedAird, "diagram loader, folder");

            await using var stream = File.OpenRead(capella);
            AssertSame(Describe(await factory.CreateReader().ReadAsync(stream, "coffee-machine-demo.capella")), expectedCapella, "reader, stream");
            Assert.That(stream.CanRead, Is.True, "the stream of the caller stays open");

            var project = await CapellaProject.LoadAsync(folder);
            var projectFromSource = await CapellaProject.LoadAsync(new AsyncOnlyDocumentSource(FileSystemDocumentSource.Instance), capella, new WarningLoggerFactory());

            Assert.Multiple(() =>
            {
                Assert.That(project.LogicalArchitecture, Is.Not.Null);
                Assert.That(projectFromSource.Elements.Keys, Is.EquivalentTo(project.Elements.Keys));
            });
        }

        [Test]
        public async Task Verify_that_unknown_elements_are_captured_as_the_synchronous_read_captures_them()
        {
            const string Unknown =
                "<vp:config a=\"line&#xA;break &quot;x&quot; 'y' &lt;&amp;&#x9;\" plain=\"1\"><vp:empty/><vp:full></vp:full>"
                + "<vp:text>a &lt; b &amp;&#13;\r\n c <![CDATA[<raw> & ]]> d</vp:text><other xmlns=\"http://example.org/other\" xsi:type=\"m:Project\"><x/></other>"
                + "<vp:space xml:space=\"preserve\"> <vp:a/> </vp:space></vp:config>";
            const string Xml =
                "<m:Project " + Capella + " id=\"p\">" + Unknown + "<vp:second/><ownedModelRoots xsi:type=\"m:SystemEngineering\" id=\"s\">"
                + "<vp:inner>x</vp:inner></ownedModelRoots><vp:last/></m:Project>";

            var (expected, actual) = await ReadBothAsync(Xml, "u.capella");
            var project = (IProject)actual.Root;

            Assert.Multiple(() =>
            {
                Assert.That(project.UninterpretedContent, Has.Count.EqualTo(3));
                Assert.That(project.UninterpretedContent, Is.EqualTo(expected.Root.UninterpretedContent));
                Assert.That(project.OwnedModelRoots.Single().UninterpretedContent, Is.EqualTo(((IProject)expected.Root).OwnedModelRoots.Single().UninterpretedContent));
            });

            AssertSame(Describe(actual), Describe(expected), "model with unknown elements");
        }

        [Test]
        public async Task Verify_that_the_text_of_an_element_is_read_as_the_synchronous_read_reads_it()
        {
            var xml = "<viewpoint:DAnalysis " + Sirius + " uid=\"a\"><semanticResources>x &amp; y</semanticResources><semanticResources><![CDATA[c<d]]> e</semanticResources>"
                + "<semanticResources/><semanticResources></semanticResources><semanticResources>" + new string('z', 100000) + "</semanticResources><semanticResources>last</semanticResources></viewpoint:DAnalysis>";

            var (expected, actual) = await ReadBothAsync(xml, "t.aird");
            var values = ((Auriga.Diagram.Viewpoint.IDAnalysis)actual.Root).SemanticResources;

            Assert.Multiple(() =>
            {
                Assert.That(values, Has.Count.EqualTo(6));
                Assert.That(values, Is.EqualTo(((Auriga.Diagram.Viewpoint.IDAnalysis)expected.Root).SemanticResources));
            });
        }

        [TestCase("<viewpoint:DAnalysis " + Sirius + "><semanticResources>a<b/></semanticResources></viewpoint:DAnalysis>", TestName = "Verify_that_an_element_in_a_text_stops_both_reads")]
        [TestCase("<viewpoint:DAnalysis " + Sirius + "><semanticResources>a", TestName = "Verify_that_a_document_that_ends_in_a_text_stops_both_reads")]
        [TestCase("<viewpoint:DAnalysis " + Sirius + "><unknown><a>", TestName = "Verify_that_a_document_that_ends_in_an_unknown_element_stops_both_reads")]
        [TestCase("<xmi:XMI " + Sirius + "/>", TestName = "Verify_that_a_document_without_elements_stops_both_reads")]
        [TestCase("<xmi:XMI " + Sirius + "></xmi:XMI>", TestName = "Verify_that_an_empty_document_stops_both_reads")]
        [TestCase("<unknown/>", TestName = "Verify_that_an_unknown_root_stops_both_reads")]
        [TestCase("<!-- nothing -->", TestName = "Verify_that_a_document_without_a_root_stops_both_reads")]
        [TestCase("<m:Project " + Capella + " id=\"a\"><ownedModelRoots xsi:type=\"m:Nothing\"/></m:Project>", TestName = "Verify_that_an_unknown_type_stops_both_reads")]
        [TestCase("<m:Project " + Capella + " id=\"a\"><ownedModelRoots xsi:type=\"m:SystemEngineering\" id=\"a\"/></m:Project>", TestName = "Verify_that_a_duplicate_ID_stops_both_reads")]
        public async Task Verify_that_both_reads_stop_with_the_same_exception(string xml)
        {
            var expected = Assert.Catch(() => XmiReaderBuilder.Create().Build().Read(ToStream(xml), "d.capella"))!;
            var actual = (await Assert.CatchAsync(() => XmiReaderBuilder.Create().Build().ReadAsync(new AsyncOnlyStream(ToStream(xml)), "d.capella")))!;

            Assert.That(actual, Is.TypeOf(expected.GetType()));

            if (expected is not System.Xml.XmlException)
            {
                Assert.That(actual.Message, Is.EqualTo(expected.Message));
            }
        }

        [Test]
        public void Verify_that_strict_reading_rejects_an_unknown_element_asynchronously()
        {
            const string Xml = "<m:Project " + Capella + " id=\"p\"><vp:unknown/></m:Project>";
            using var factory = new XmiReaderFactory(settings: new XmiReaderSettings { UseStrictReading = true });

            var expected = Assert.Throws<NotSupportedException>(() => factory.CreateReader().Read(ToStream(Xml), "s.capella"))!;

            Assert.That(() => factory.CreateReader().ReadAsync(new AsyncOnlyStream(ToStream(Xml)), "s.capella"), Throws.TypeOf<NotSupportedException>().With.Message.EqualTo(expected.Message));
        }

        [Test]
        public async Task Verify_that_annotations_are_read_as_the_synchronous_read_reads_them()
        {
            const string Annotations =
                "<data xmi:type=\"ecore:EAnnotation\" xmi:id=\"e\" source=\"s\"><details xmi:type=\"ecore:EStringToStringMapEntry\" xmi:id=\"d\" key=\"k\" value=\"v\"><unknown><a/></unknown></details>"
                + "<unknown>x</unknown><details href=\"other.aird#x\"/><details xmi:type=\"ecore:EStringToStringMapEntry\" xmi:id=\"d2\" key=\"k2\"/></data>";
            const string Xml =
                "<viewpoint:DAnalysisCustomData xmi:version=\"2.0\" xmlns:xmi=\"http://www.omg.org/XMI\" xmlns:ecore=\"http://www.eclipse.org/emf/2002/Ecore\" "
                + "xmlns:viewpoint=\"http://www.eclipse.org/sirius/1.1.0\" uid=\"n\">" + Annotations + "</viewpoint:DAnalysisCustomData>";

            var (expected, actual) = await ReadBothAsync(Xml, "a.aird");

            Assert.That(actual.Elements.Keys, Is.EquivalentTo(AnnotatedElements));
            AssertSame(Describe(actual), Describe(expected), "model with annotations");
        }

        [Test]
        public void Verify_that_a_deeply_nested_document_stops_the_read_when_every_part_arrives_later()
        {
            const string Open = "<ownedFunctions xsi:type=\"la:LogicalFunction\">";
            const int Depth = 20000;
            var xml = new StringBuilder("<la:LogicalFunction xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:la=\"http://www.polarsys.org/capella/core/la/7.0.0\">");

            for (var level = 0; level < Depth; level++)
            {
                xml.Append(Open);
            }

            using var stream = new AsyncOnlyStream(ToStream(xml.ToString()), maximumPart: 256);

            Assert.That(
                () => XmiReaderBuilder.Create().Build().ReadAsync(stream, "deep.capella"),
                Throws.TypeOf<InsufficientExecutionStackException>().With.Message.Contains("deep.capella").And.Message.Contains("depth 1001"));
        }

        [Test]
        public async Task Verify_that_a_fragment_that_cannot_be_read_is_left_out_asynchronously()
        {
            using var archive = ZipTestArchives.CreateArchive(
                ("p/m.capella", "<m:Project " + Capella + " id=\"p\"><ownedModelRoots href=\"broken.capellafragment#a\"/><ownedModelRoots href=\"missing.capellafragment#b\"/><ownedModelRoots xsi:type=\"m:SystemEngineering\" id=\"s\"/></m:Project>"),
                ("p/broken.capellafragment", "<unclosed"));
            using var logger = new WarningLoggerFactory();
            using var factory = new XmiReaderFactory(logger);
            var source = new ZipDocumentSource(archive);

            var expected = Describe(factory.CreateCapellaModelLoader().Load(source, "/p/m.capella"));
            var expectedWarnings = logger.Warnings.ToList();
            logger.Warnings.Clear();

            var actual = await factory.CreateCapellaModelLoader().LoadAsync(new AsyncOnlyDocumentSource(source), "/p/m.capella");

            AssertSame(Describe(actual), expected, "model without its fragments");
            Assert.That(expectedWarnings, Has.Some.Contains("broken.capellafragment").And.Some.Contains("missing.capellafragment"));
            Assert.That(logger.Warnings, Is.EqualTo(expectedWarnings));
        }

        [Test]
        public async Task Verify_that_an_unreadable_project_beside_the_model_is_skipped_asynchronously()
        {
            using var archive = ZipTestArchives.CreateArchive(
                ("p/m.capella", "<m:Project " + Capella + " id=\"p\"><ownedModelRoots href=\"platform:/resource/lib/l.capella#s\"/></m:Project>"),
                ("a/.project", "<unclosed"),
                ("b/other.txt", "no project"),
                ("c/.project", "<projectDescription/>"),
                ("d/.project", "<projectDescription><name>lib</name></projectDescription>"),
                ("d/l.capella", "<m:SystemEngineering " + Capella + " id=\"s\"/>"),
                ("e/.project", "<projectDescription><name>lib</name></projectDescription>"));
            using var logger = new WarningLoggerFactory();
            using var factory = new XmiReaderFactory(logger);

            var result = await factory.CreateCapellaModelLoader().LoadAsync(new AsyncOnlyDocumentSource(new ZipDocumentSource(archive)), "/p");

            Assert.Multiple(() =>
            {
                Assert.That(result.UnresolvedReferences, Is.Empty);
                Assert.That(((IProject)result.Root).OwnedModelRoots.Single().SourceDocument, Is.EqualTo("../d/l.capella"));
                Assert.That(logger.Warnings, Has.Some.Contains("/a/.project").And.Some.Contains("declared by both"));
            });
        }

        [Test]
        public async Task Verify_that_the_asynchronous_loaders_report_a_wrong_path_as_the_synchronous_ones_do()
        {
            var capellaLoader = XmiReaderBuilder.Create().BuildCapellaModelLoader();
            var airdLoader = XmiReaderBuilder.Create().BuildAirdModelLoader();
            using var archive = ZipTestArchives.CreateArchive(("a/x.txt", "x"), ("b/m.capella", "<m:Project " + Capella + " id=\"p\"/>"), ("c/one.aird", "x"), ("c/two.aird", "x"));
            var source = new ZipDocumentSource(archive);

            await Assert.MultipleAsync(async () =>
            {
                foreach (var path in WrongPaths)
                {
                    await AssertSameExceptionAsync(() => capellaLoader.Load(source, path), () => capellaLoader.LoadAsync(source, path), path != "/b");
                    await AssertSameExceptionAsync(() => airdLoader.Load(source, path), () => airdLoader.LoadAsync(source, path), true);
                }

                await AssertSameExceptionAsync(() => capellaLoader.Load(null!, "/b"), () => capellaLoader.LoadAsync(null!, "/b"), true);
                await AssertSameExceptionAsync(() => airdLoader.Load(null!, "/b"), () => airdLoader.LoadAsync(null!, "/b"), true);
            });
        }

        [Test]
        public void Verify_that_the_asynchronous_reads_check_their_arguments()
        {
            var reader = XmiReaderBuilder.Create().Build();
            var source = FileSystemDocumentSource.Instance;

            Assert.Multiple(() =>
            {
                Assert.That(() => reader.ReadAsync(string.Empty), Throws.ArgumentException);
                Assert.That(() => reader.ReadAsync((IDocumentSource)null!, "a.capella"), Throws.ArgumentNullException);
                Assert.That(() => reader.ReadAsync("a.capella", null!), Throws.ArgumentNullException);
                Assert.That(() => reader.ReadAsync(source, "a.capella"), Throws.TypeOf<FileNotFoundException>());
                Assert.That(() => reader.ReadAsync((Stream)null!, "a.capella"), Throws.ArgumentNullException);
            });
        }

        /// <summary>
        /// Loads a model with the loader for its kind of document.
        /// </summary>
        private static XmiReaderResult Load(string path)
        {
            var scope = XmiReaderBuilder.Create();

            return Path.GetExtension(path) == ".aird" ? scope.BuildAirdModelLoader().Load(path) : scope.BuildCapellaModelLoader().Load(path);
        }

        private static Task<XmiReaderResult> LoadAsync(IDocumentSource source, string path)
        {
            var scope = XmiReaderBuilder.Create();

            return Path.GetExtension(path) == ".aird" ? scope.BuildAirdModelLoader().LoadAsync(source, path) : scope.BuildCapellaModelLoader().LoadAsync(source, path);
        }

        private static async Task<(XmiReaderResult Expected, XmiReaderResult Actual)> ReadBothAsync(string xml, string documentName)
        {
            var expected = XmiReaderBuilder.Create().Build().Read(ToStream(xml), documentName);
            var actual = await XmiReaderBuilder.Create().Build().ReadAsync(new AsyncOnlyStream(ToStream(xml), maximumPart: 7), documentName);

            return (expected, actual);
        }

        private static MemoryStream ToStream(string xml) => new MemoryStream(Encoding.UTF8.GetBytes(xml));

        private static async Task AssertSameExceptionAsync(Action read, Func<Task> readAsync, bool fails)
        {
            if (!fails)
            {
                Assert.That(readAsync, Throws.Nothing);
                return;
            }

            var expected = Assert.Catch(read)!;
            var actual = (await Assert.CatchAsync(readAsync))!;

            Assert.That(actual, Is.TypeOf(expected.GetType()));
            Assert.That(actual.Message, Is.EqualTo(expected.Message));
        }

        /// <summary>
        /// Describes a model, or the exception that stopped the read: some test models cannot be read.
        /// </summary>
        private static async Task<List<string>> DescribeAsync(Func<Task<XmiReaderResult>> read)
        {
            try
            {
                return Describe(await read());
            }
            catch (Exception exception) when (exception is InvalidDataException or System.Xml.XmlException or InvalidModelException)
            {
                return new List<string> { exception.GetType().Name, exception.Message };
            }
        }

        /// <summary>
        /// Describes every element of a model with what a read sets, beside the attributes with a single value,
        /// which both reads set with the same code.
        /// </summary>
        private static List<string> Describe(XmiReaderResult result)
        {
            var roots = result.Elements.Values.Where(element => element.Container == null && element != result.Root).Prepend(result.Root);
            var lines = new List<string>();

            foreach (var element in roots.SelectMany(root => root.QueryAllContainedElements().Prepend(root)))
            {
                lines.Add($"{Name(element)} in {Name(element.Container)}, {element.SourceDocument}, {element.XsiType}, {element.XmiNamespaceUri}");
                lines.AddRange(element.SingleValueReferencePropertyIdentifiers.Select(reference => $"  {reference.Key} = {reference.Value}"));
                lines.AddRange(element.MultiValueReferencePropertyIdentifiers.Select(reference => $"  {reference.Key} = {string.Join(" ", reference.Value)}"));
                lines.AddRange(element.ResolvedReferences.Select(reference => $"  {reference.PropertyName} {reference.Identifier} -> {Name(reference.Target)}"));
                lines.AddRange(element.ReferenceTypes.Select(type => $"  {type.Key} is a {type.Value.Prefix}:{type.Value.Name}"));
                lines.AddRange(element.ExplicitlyEmptyReferences.Select(name => $"  {name} is empty"));
                lines.AddRange(element.UninterpretedContent);
                lines.AddRange(element.UninterpretedAttributes.Select(attribute => $"  {attribute.Name} = {attribute.Value}"));
                lines.AddRange(QueryValueLists(element.GetType()).Select(list => $"  {list.Name}: {string.Join("|", ((IEnumerable)list.GetValue(element)!).Cast<object>())}"));
            }

            lines.AddRange(result.UnresolvedReferences.Select(reference => reference.ToString()!));

            return lines;
        }

        private static string Name(IAurigaElement? element) => element == null ? "nothing" : $"{element.GetType().Name} '{element.Id}'";

        /// <summary>
        /// Gets the properties with a list of values that are not elements.
        /// </summary>
        private static PropertyInfo[] QueryValueLists(Type type)
        {
            return ValueLists.GetOrAdd(type, key => key.GetProperties()
                .Where(property => property.PropertyType.IsGenericType
                    && property.PropertyType.GetGenericTypeDefinition() == typeof(List<>)
                    && (property.PropertyType.GenericTypeArguments[0].IsValueType || property.PropertyType.GenericTypeArguments[0] == typeof(string)))
                .ToArray());
        }

        private static void AssertSame(List<string> actual, List<string> expected, string what)
        {
            if (!actual.SequenceEqual(expected))
            {
                var index = actual.Zip(expected).TakeWhile(pair => pair.First == pair.Second).Count();
                Assert.Fail($"{what}: line {index} is '{actual.ElementAtOrDefault(index)}' instead of '{expected.ElementAtOrDefault(index)}'");
            }
        }

        /// <summary>
        /// Gets a path in the <c>TestData</c> folder of the repository. The test project copies most models from
        /// it, but not into the folders they have there.
        /// </summary>
        private static string TestDataPath(string relativePath)
        {
            var directory = new DirectoryInfo(AppContext.BaseDirectory);
            while (directory != null && !File.Exists(Path.Combine(directory.FullName, "TestData", "README.md")))
            {
                directory = directory.Parent;
            }

            return Path.Combine(directory?.FullName ?? throw new DirectoryNotFoundException("The TestData folder was not found."), "TestData", relativePath);
        }
    }
}
