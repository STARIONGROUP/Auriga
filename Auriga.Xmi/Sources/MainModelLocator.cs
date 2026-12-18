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
            var files = FindFiles(source, directory, extensions);

            var models = new List<ModelFile>();
            foreach (var file in files)
            {
                var model = Scan(source, file);
                if (model != null)
                {
                    models.Add(model);
                }
                else
                {
                    this.logger.LogDebug("{File} is not a Capella project or library; it is not a candidate main model", file);
                }
            }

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

            var projects = ReadProjects(source, models);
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
            var settings = new XmlReaderSettings
            {
                DtdProcessing = DtdProcessing.Prohibit,
                IgnoreComments = true,
                IgnoreProcessingInstructions = true,
                IgnoreWhitespace = true,
            };

            try
            {
                using var stream = source.OpenRead(path);
                using var reader = XmlReader.Create(stream, settings);

                if (reader.MoveToContent() != XmlNodeType.Element
                    || !reader.NamespaceURI.StartsWith(ModellerNamespacePrefix, StringComparison.Ordinal)
                    || (reader.LocalName != "Project" && reader.LocalName != "Library"))
                {
                    return null;
                }

                var model = new ModelFile(path, reader.LocalName == "Library");

                do
                {
                    if (reader.NodeType != XmlNodeType.Element)
                    {
                        continue;
                    }

                    var href = reader.GetAttribute("href");
                    if (!string.IsNullOrEmpty(href))
                    {
                        model.References.Add(href!);
                    }

                    var library = reader.LocalName == "ownedReferences" ? reader.GetAttribute("library") : null;
                    if (!string.IsNullOrEmpty(library))
                    {
                        // A non-containment reference to another document is written as "<type> <uri>".
                        model.References.Add(library!.Substring(library.LastIndexOf(' ') + 1));
                    }
                }
                while (reader.Read());

                return model;
            }
            catch (XmlException exception)
            {
                throw new InvalidDataException($"The model '{path}' could not be read: {exception.Message}", exception);
            }
        }

        /// <summary>
        /// Reads the <c>.project</c> descriptor of each model's folder: the declared project name and
        /// whether the project carries the Capella library nature.
        /// </summary>
        /// <param name="source">the source the models are in</param>
        /// <param name="models">the models</param>
        /// <returns>the descriptors, by folder</returns>
        private static Dictionary<string, ProjectDescriptor> ReadProjects(IDocumentSource source, IEnumerable<ModelFile> models)
        {
            var projects = new Dictionary<string, ProjectDescriptor>(StringComparer.Ordinal);

            foreach (var folder in models.Select(model => source.GetDirectoryName(model.Path) ?? string.Empty).Distinct(StringComparer.Ordinal))
            {
                var descriptor = source.Combine(folder, ".project");
                if (!source.FileExists(descriptor))
                {
                    continue;
                }

                try
                {
                    using var stream = source.OpenRead(descriptor);
                    var root = XDocument.Load(stream).Root;
                    var name = root?.Element("name")?.Value.Trim();
                    var isLibrary = root?.Element("natures")?.Elements("nature").Any(nature => nature.Value.Trim() == LibraryNature) == true;
                    projects[folder] = new ProjectDescriptor(name, isLibrary);
                }
                catch (XmlException)
                {
                    // An unreadable descriptor names no project; the model is then matched by its path only.
                }
            }

            return projects;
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
