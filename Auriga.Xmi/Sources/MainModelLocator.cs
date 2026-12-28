// ------------------------------------------------------------------------------------------------
// <copyright file="MainModelLocator.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Xmi.Sources
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Threading;
    using System.Threading.Tasks;
    using System.Xml;
    using System.Xml.Linq;

    using Auriga.Xmi.Core;

    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Logging.Abstractions;

    /// <summary>
    /// The default <see cref="IMainModelLocator"/>.
    /// </summary>
    public sealed class MainModelLocator : IMainModelLocator
    {
        /// <summary>
        /// The prefix of an href into another workspace project.
        /// </summary>
        private const string PlatformResourcePrefix = "platform:/resource/";

        /// <summary>
        /// The Eclipse nature of a Capella library project.
        /// </summary>
        private const string LibraryNature = "org.polarsys.capella.library.nature";

        /// <summary>
        /// The namespace prefix shared by every version of the Capella modeller package.
        /// </summary>
        private const string ModellerNamespacePrefix = "http://www.polarsys.org/capella/core/modeller/";

        /// <summary>
        /// The logger that reports which model is chosen and why the others are not.
        /// </summary>
        private readonly ILogger<MainModelLocator> logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="MainModelLocator"/> class.
        /// </summary>
        /// <param name="loggerFactory">the logger factory, or <c>null</c> to disable logging</param>
        public MainModelLocator(ILoggerFactory? loggerFactory = null)
        {
            this.logger = (loggerFactory ?? NullLoggerFactory.Instance).CreateLogger<MainModelLocator>();
        }

        /// <summary>
        /// Finds the main model below a folder. Every folder below it is searched, except those whose name
        /// starts with a dot (such as an Eclipse workspace's <c>.metadata</c>). A file counts as a model
        /// when its root element is a Capella <c>Project</c> or <c>Library</c>. A model that another model
        /// references, through a <c>platform:/resource</c> href to its project, a relative href to its file,
        /// or a library reference of its <c>ModelInformation</c>, is a library of that model and not the
        /// main one. When more than one model is left, the one that is not a library (whose root is a
        /// <c>Project</c> and whose project does not carry the Capella library nature) is the main model.
        /// </summary>
        /// <param name="source">the source the folder is in</param>
        /// <param name="directory">the absolute folder</param>
        /// <param name="extensions">the extensions of the model files</param>
        /// <returns>the absolute path of the main model, or <c>null</c> when the folder holds no model</returns>
        /// <exception cref="InvalidDataException">thrown when no single model is the main one, or a model cannot be read</exception>
        public string? Find(IDocumentSource source, string directory, IReadOnlyCollection<string> extensions)
        {
            var models = new List<ModelFile>();
            foreach (var file in FindFiles(source, directory, extensions))
            {
                this.AddCandidate(models, file, Scan(source, file));
            }

            var projects = new Dictionary<string, ProjectDescriptor>(StringComparer.Ordinal);
            foreach (var (folder, descriptor) in FindDescriptors(source, models))
            {
                AddProject(projects, folder, ReadDescriptor(source, descriptor));
            }

            return this.SelectMainModel(source, directory, models, projects);
        }

        /// <summary>
        /// Finds the main model below a folder as <see cref="Find"/> does, asynchronously.
        /// </summary>
        /// <param name="source">the source the folder is in</param>
        /// <param name="directory">the absolute folder</param>
        /// <param name="extensions">the extensions of the model files</param>
        /// <param name="cancellationToken">the token that cancels the search</param>
        /// <returns>a task that completes with the absolute path of the main model, or with <c>null</c> when the folder holds no model</returns>
        /// <exception cref="InvalidDataException">thrown when no single model is the main one, or a model cannot be read</exception>
        public async Task<string?> FindAsync(IDocumentSource source, string directory, IReadOnlyCollection<string> extensions, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var models = new List<ModelFile>();
            foreach (var file in FindFiles(source, directory, extensions))
            {
                this.AddCandidate(models, file, await ScanAsync(source, file, cancellationToken).ConfigureAwait(false));
            }

            var projects = new Dictionary<string, ProjectDescriptor>(StringComparer.Ordinal);
            foreach (var (folder, descriptor) in FindDescriptors(source, models))
            {
                AddProject(projects, folder, await ReadDescriptorAsync(source, descriptor, cancellationToken).ConfigureAwait(false));
            }

            return this.SelectMainModel(source, directory, models, projects);
        }

        /// <summary>
        /// Adds a file to the candidates when it is a model.
        /// </summary>
        /// <param name="models">the candidates</param>
        /// <param name="file">the absolute path of the file</param>
        /// <param name="model">the model in the file, or <c>null</c> when it holds none</param>
        private void AddCandidate(List<ModelFile> models, string file, ModelFile? model)
        {
            if (model != null)
            {
                models.Add(model);
            }
            else
            {
                this.logger.LogDebug("{File} is not a Capella project or library; it is not a candidate main model", file);
            }
        }

        /// <summary>
        /// Selects the main model of the candidates.
        /// </summary>
        /// <param name="source">the source the models are in</param>
        /// <param name="directory">the absolute folder that was searched</param>
        /// <param name="models">the candidates</param>
        /// <param name="projects">the project descriptors, by folder</param>
        /// <returns>the absolute path of the main model, or <c>null</c> when there are no candidates</returns>
        /// <exception cref="InvalidDataException">thrown when no single model is the main one</exception>
        private string? SelectMainModel(IDocumentSource source, string directory, List<ModelFile> models, Dictionary<string, ProjectDescriptor> projects)
        {
            if (models.Count == 0)
            {
                this.logger.LogDebug("No Capella model was found below {Directory}", directory);
                return null;
            }

            if (models.Count == 1)
            {
                this.logger.LogInformation("{File} is the only Capella model below {Directory}", models[0].Path, directory);
                return models[0].Path;
            }

            var referenced = new HashSet<string>(StringComparer.Ordinal);

            foreach (var model in models)
            {
                foreach (var target in model.References)
                {
                    var targetPath = ResolveReference(source, model, target, projects);
                    if (targetPath != null && !string.Equals(targetPath, model.Path, StringComparison.Ordinal)
                        && models.Any(candidate => string.Equals(candidate.Path, targetPath, StringComparison.Ordinal))
                        && referenced.Add(targetPath))
                    {
                        this.logger.LogDebug("{Library} is referenced by {Model}, so it is a library and not the main model", targetPath, model.Path);
                    }
                }
            }

            var unreferenced = models.Where(model => !referenced.Contains(model.Path)).ToList();

            if (unreferenced.Count > 1)
            {
                var notLibraries = unreferenced.Where(model => !model.IsLibraryRoot && !IsLibraryProject(source, model, projects)).ToList();
                if (notLibraries.Count > 0)
                {
                    foreach (var library in unreferenced.Except(notLibraries))
                    {
                        this.logger.LogDebug("{Library} is a library root or library project, so a project is preferred as the main model", library.Path);
                    }

                    unreferenced = notLibraries;
                }
            }

            if (unreferenced.Count == 1)
            {
                this.logger.LogInformation("{File} is the main model of the {Count} Capella models below {Directory}", unreferenced[0].Path, models.Count, directory);
                return unreferenced[0].Path;
            }

            var names = string.Join(", ", (unreferenced.Count == 0 ? models : unreferenced).Select(model => source.GetRelativePath(directory, model.Path)));
            throw new InvalidDataException(
                $"The folder '{directory}' holds more than one model that no other model references ({names}); load one by its path.");
        }

        /// <summary>
        /// Gets the files with one of the extensions below a folder, skipping folders whose name starts with
        /// a dot.
        /// </summary>
        /// <param name="source">the source the folder is in</param>
        /// <param name="directory">the absolute folder</param>
        /// <param name="extensions">the extensions</param>
        /// <returns>the files, in a stable order</returns>
        private static List<string> FindFiles(IDocumentSource source, string directory, IReadOnlyCollection<string> extensions)
        {
            var found = new List<string>();
            var pending = new Stack<string>();
            pending.Push(directory);

            while (pending.Count > 0)
            {
                var current = pending.Pop();

                found.AddRange(source.EnumerateFiles(current)
                    .Where(file => extensions.Contains(Path.GetExtension(file), StringComparer.OrdinalIgnoreCase)));

                foreach (var child in source.EnumerateDirectories(current).Reverse())
                {
                    if (!Path.GetFileName(child.TrimEnd('/', '\\')).StartsWith(".", StringComparison.Ordinal))
                    {
                        pending.Push(child);
                    }
                }
            }

            return found.OrderBy(file => file, StringComparer.Ordinal).ToList();
        }

        /// <summary>
        /// Reads a candidate file: whether its root is a Capella project or library, and every document
        /// its hrefs and library references point to.
        /// </summary>
        /// <param name="source">the source the file is in</param>
        /// <param name="path">the absolute path of the file</param>
        /// <returns>the model, or <c>null</c> when the file's root is not a Capella project or library</returns>
        /// <exception cref="InvalidDataException">thrown when the file is not well-formed XML</exception>
        private static ModelFile? Scan(IDocumentSource source, string path)
        {
            try
            {
                using var stream = source.OpenRead(path);
                using var reader = XmlReader.Create(stream, CreateXmlReaderSettings(isAsync: false));

                reader.MoveToContent();

                var model = CreateModel(reader, path);
                if (model == null)
                {
                    return null;
                }

                do
                {
                    AddReferences(reader, model);
                }
                while (reader.Read());

                return model;
            }
            catch (XmlException exception)
            {
                throw CreateUnreadableModelException(path, exception);
            }
        }

        /// <summary>
        /// Reads a candidate file as <see cref="Scan"/> does, asynchronously.
        /// </summary>
        /// <param name="source">the source the file is in</param>
        /// <param name="path">the absolute path of the file</param>
        /// <param name="cancellationToken">the token that cancels the read</param>
        /// <returns>a task that completes with the model, or with <c>null</c> when the file's root is not a Capella project or library</returns>
        /// <exception cref="InvalidDataException">thrown when the file is not well-formed XML</exception>
        private static async Task<ModelFile?> ScanAsync(IDocumentSource source, string path, CancellationToken cancellationToken)
        {
            try
            {
                var stream = await source.OpenReadAsync(path, cancellationToken).ConfigureAwait(false);
                await using var closeStream = stream.ConfigureAwait(false);
                using var reader = XmlReader.Create(stream, CreateXmlReaderSettings(isAsync: true));

                await reader.MoveToContentAsync().ConfigureAwait(false);

                var model = CreateModel(reader, path);
                if (model == null)
                {
                    return null;
                }

                do
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    AddReferences(reader, model);
                }
                while (await reader.ReadAsync().ConfigureAwait(false));

                return model;
            }
            catch (XmlException exception)
            {
                throw CreateUnreadableModelException(path, exception);
            }
        }

        /// <summary>
        /// Creates the settings a candidate file is read with.
        /// </summary>
        /// <param name="isAsync">whether the file is read asynchronously</param>
        /// <returns>the settings</returns>
        private static XmlReaderSettings CreateXmlReaderSettings(bool isAsync)
        {
            return new XmlReaderSettings
            {
                Async = isAsync,
                DtdProcessing = DtdProcessing.Prohibit,
                IgnoreComments = true,
                IgnoreProcessingInstructions = true,
                IgnoreWhitespace = true,
            };
        }

        /// <summary>
        /// Creates the model of a candidate file.
        /// </summary>
        /// <param name="reader">the reader, on the root element</param>
        /// <param name="path">the absolute path of the file</param>
        /// <returns>the model, or <c>null</c> when the root is not a Capella project or library</returns>
        private static ModelFile? CreateModel(XmlReader reader, string path)
        {
            if (reader.NodeType != XmlNodeType.Element
                || !reader.NamespaceURI.StartsWith(ModellerNamespacePrefix, StringComparison.Ordinal)
                || (reader.LocalName != "Project" && reader.LocalName != "Library"))
            {
                return null;
            }

            return new ModelFile(path, reader.LocalName == "Library");
        }

        /// <summary>
        /// Adds the references to other documents of the element at the cursor.
        /// </summary>
        /// <param name="reader">the reader, on any node</param>
        /// <param name="model">the model that is being read</param>
        private static void AddReferences(XmlReader reader, ModelFile model)
        {
            if (reader.NodeType != XmlNodeType.Element)
            {
                return;
            }

            var href = reader.GetAttribute("href");
            if (!string.IsNullOrEmpty(href))
            {
                model.References.Add(href);
            }

            var library = reader.LocalName == "ownedReferences" ? reader.GetAttribute("library") : null;
            if (!string.IsNullOrEmpty(library))
            {
                // A non-containment reference to another document is written as "<type> <uri>".
                model.References.Add(library.Substring(library.LastIndexOf(' ') + 1));
            }
        }

        /// <summary>
        /// Creates the exception for a candidate file that is not well-formed XML.
        /// </summary>
        /// <param name="path">the absolute path of the file</param>
        /// <param name="exception">what is wrong with it</param>
        /// <returns>the exception to throw</returns>
        private static InvalidDataException CreateUnreadableModelException(string path, XmlException exception)
        {
            return new InvalidDataException($"The model '{path}' could not be read: {exception.Message}", exception);
        }

        /// <summary>
        /// Finds the <c>.project</c> descriptors in the folders of the models. They only matter when there is
        /// more than one model to choose from.
        /// </summary>
        /// <param name="source">the source the models are in</param>
        /// <param name="models">the models</param>
        /// <returns>the folders that have a descriptor, with its path</returns>
        private static List<(string Folder, string Descriptor)> FindDescriptors(IDocumentSource source, List<ModelFile> models)
        {
            if (models.Count < 2)
            {
                return new List<(string Folder, string Descriptor)>();
            }

            return models.Select(model => source.GetDirectoryName(model.Path) ?? string.Empty)
                .Distinct(StringComparer.Ordinal)
                .Select(folder => (Folder: folder, Descriptor: source.Combine(folder, ".project")))
                .Where(project => source.FileExists(project.Descriptor))
                .ToList();
        }

        /// <summary>
        /// Reads a <c>.project</c> descriptor.
        /// </summary>
        /// <param name="source">the source the descriptor is in</param>
        /// <param name="descriptor">the absolute path of the descriptor</param>
        /// <returns>the document, or <c>null</c> when it is not well-formed XML</returns>
        private static XDocument? ReadDescriptor(IDocumentSource source, string descriptor)
        {
            try
            {
                using var stream = source.OpenRead(descriptor);
                return XDocument.Load(stream);
            }
            catch (XmlException)
            {
                return null;
            }
        }

        /// <summary>
        /// Reads a <c>.project</c> descriptor asynchronously.
        /// </summary>
        /// <param name="source">the source the descriptor is in</param>
        /// <param name="descriptor">the absolute path of the descriptor</param>
        /// <param name="cancellationToken">the token that cancels the read</param>
        /// <returns>a task that completes with the document, or with <c>null</c> when it is not well-formed XML</returns>
        private static async Task<XDocument?> ReadDescriptorAsync(IDocumentSource source, string descriptor, CancellationToken cancellationToken)
        {
            try
            {
                var stream = await source.OpenReadAsync(descriptor, cancellationToken).ConfigureAwait(false);
                await using var closeStream = stream.ConfigureAwait(false);
                return await XDocument.LoadAsync(stream, LoadOptions.None, cancellationToken).ConfigureAwait(false);
            }
            catch (XmlException)
            {
                return null;
            }
        }

        /// <summary>
        /// Adds what a <c>.project</c> descriptor declares: the project name and whether the project carries
        /// the Capella library nature.
        /// </summary>
        /// <param name="projects">the descriptors, by folder</param>
        /// <param name="folder">the folder of the project</param>
        /// <param name="descriptor">the descriptor. An unreadable one, <c>null</c>, names no project; the model
        /// is then matched by its path only</param>
        private static void AddProject(Dictionary<string, ProjectDescriptor> projects, string folder, XDocument? descriptor)
        {
            if (descriptor == null)
            {
                return;
            }

            var name = descriptor.Root?.Element("name")?.Value.Trim();
            var isLibrary = descriptor.Root?.Element("natures")?.Elements("nature").Any(nature => nature.Value.Trim() == LibraryNature) == true;
            projects[folder] = new ProjectDescriptor(name, isLibrary);
        }

        /// <summary>
        /// Resolves a reference written in a model to the model file it points to.
        /// </summary>
        /// <param name="source">the source the models are in</param>
        /// <param name="model">the model the reference is written in</param>
        /// <param name="reference">the reference, as written</param>
        /// <param name="projects">the project descriptors, by folder</param>
        /// <returns>the absolute path of the referenced document, or <c>null</c> when it names no other document</returns>
        private static string? ResolveReference(IDocumentSource source, ModelFile model, string reference, Dictionary<string, ProjectDescriptor> projects)
        {
            var (documentPath, _) = HrefReference.Parse(reference);
            if (documentPath.Length == 0)
            {
                return null;
            }

            if (HrefReference.TryParsePlatformResource(documentPath, out var projectName, out var projectRelativePath))
            {
                var folder = projects.FirstOrDefault(project => string.Equals(project.Value.Name, projectName, StringComparison.Ordinal)).Key;
                return folder == null
                    ? null
                    : source.GetFullPath(source.Combine(folder, Uri.UnescapeDataString(projectRelativePath).Replace('\\', '/')));
            }

            if (documentPath.Contains(':'))
            {
                return null;
            }

            var directory = source.GetDirectoryName(model.Path) ?? string.Empty;
            return source.GetFullPath(source.Combine(directory, Uri.UnescapeDataString(documentPath).Replace('\\', '/')));
        }

        /// <summary>
        /// Tells whether a model's project carries the Capella library nature.
        /// </summary>
        /// <param name="source">the source the model is in</param>
        /// <param name="model">the model</param>
        /// <param name="projects">the project descriptors, by folder</param>
        /// <returns>true when the project is a library project</returns>
        private static bool IsLibraryProject(IDocumentSource source, ModelFile model, Dictionary<string, ProjectDescriptor> projects)
        {
            return projects.TryGetValue(source.GetDirectoryName(model.Path) ?? string.Empty, out var project) && project.IsLibrary;
        }

        /// <summary>
        /// A candidate model file and what it references.
        /// </summary>
        private sealed class ModelFile
        {
            /// <summary>
            /// Initializes a new instance of the <see cref="ModelFile"/> class.
            /// </summary>
            /// <param name="path">the absolute path of the file</param>
            /// <param name="isLibraryRoot">whether the file's root is a Capella <c>Library</c></param>
            public ModelFile(string path, bool isLibraryRoot)
            {
                this.Path = path;
                this.IsLibraryRoot = isLibraryRoot;
            }

            /// <summary>
            /// Gets the absolute path of the file.
            /// </summary>
            public string Path { get; }

            /// <summary>
            /// Gets a value indicating whether the file's root is a Capella <c>Library</c>.
            /// </summary>
            public bool IsLibraryRoot { get; }

            /// <summary>
            /// Gets the hrefs and library references written in the file.
            /// </summary>
            public HashSet<string> References { get; } = new HashSet<string>(StringComparer.Ordinal);
        }

        /// <summary>
        /// What a <c>.project</c> descriptor declares.
        /// </summary>
        private sealed class ProjectDescriptor
        {
            /// <summary>
            /// Initializes a new instance of the <see cref="ProjectDescriptor"/> class.
            /// </summary>
            /// <param name="name">the declared project name</param>
            /// <param name="isLibrary">whether the project carries the Capella library nature</param>
            public ProjectDescriptor(string? name, bool isLibrary)
            {
                this.Name = name;
                this.IsLibrary = isLibrary;
            }

            /// <summary>
            /// Gets the declared project name.
            /// </summary>
            public string? Name { get; }

            /// <summary>
            /// Gets a value indicating whether the project carries the Capella library nature.
            /// </summary>
            public bool IsLibrary { get; }
        }
    }
}
