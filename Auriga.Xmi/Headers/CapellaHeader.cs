// ------------------------------------------------------------------------------------------------
// <copyright file="CapellaHeader.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Xmi.Headers
{
    /// <summary>
    /// The header of a Capella semantic document: the identity of its root project or library, the
    /// libraries it references, and the versions it was written with, read without loading the model.
    /// </summary>
    public sealed class CapellaHeader
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CapellaHeader"/> class.
        /// </summary>
        /// <param name="kind">the kind of the root element</param>
        /// <param name="id">the root's <c>id</c></param>
        /// <param name="name">the root's <c>name</c></param>
        /// <param name="summary">the root's <c>summary</c></param>
        /// <param name="description">the root's <c>description</c></param>
        /// <param name="modelInformation">the root's <c>ModelInformation</c> extension</param>
        /// <param name="metamodelVersion">the Capella metamodel version of the root's namespace</param>
        /// <param name="isMetamodelVersionRecognized">whether Auriga reads that metamodel version as is</param>
        /// <param name="capellaVersion">the Capella release named in the document's version comment</param>
        public CapellaHeader(
            CapellaRootKind kind,
            string? id,
            string? name,
            string? summary,
            string? description,
            CapellaModelInformation? modelInformation,
            string? metamodelVersion,
            bool isMetamodelVersionRecognized,
            string? capellaVersion)
        {
            this.Kind = kind;
            this.Id = id;
            this.Name = name;
            this.Summary = summary;
            this.Description = description;
            this.ModelInformation = modelInformation;
            this.MetamodelVersion = metamodelVersion;
            this.IsMetamodelVersionRecognized = isMetamodelVersionRecognized;
            this.CapellaVersion = capellaVersion;
        }

        /// <summary>
        /// Gets the kind of the root element: a project or a library.
        /// </summary>
        public CapellaRootKind Kind { get; }

        /// <summary>
        /// Gets the root's <c>id</c>, or <c>null</c> when the document carries none.
        /// </summary>
        public string? Id { get; }

        /// <summary>
        /// Gets the root's <c>name</c>, or <c>null</c> when the document carries none.
        /// </summary>
        public string? Name { get; }

        /// <summary>
        /// Gets the root's <c>summary</c>, or <c>null</c> when the document carries none.
        /// </summary>
        public string? Summary { get; }

        /// <summary>
        /// Gets the root's <c>description</c>, as written (Capella stores HTML here), or <c>null</c> when
        /// the document carries none.
        /// </summary>
        public string? Description { get; }

        /// <summary>
        /// Gets the root's <c>ModelInformation</c> extension, which carries its library references, or
        /// <c>null</c> when the document has none.
        /// </summary>
        public CapellaModelInformation? ModelInformation { get; }

        /// <summary>
        /// Gets the Capella metamodel version the document was written against, taken from the trailing
        /// version segment of the root element's namespace URI (for example <c>7.0.0</c>), or <c>null</c>
        /// when that URI carries no version.
        /// </summary>
        public string? MetamodelVersion { get; }

        /// <summary>
        /// Gets a value indicating whether the root's namespace URI is one of the metamodel's own, so that
        /// Auriga reads the document as is. A document of another metamodel version still returns its
        /// header; Auriga reads such a model by a version-tolerant match.
        /// </summary>
        public bool IsMetamodelVersionRecognized { get; }

        /// <summary>
        /// Gets the Capella release that saved the document, from the <c>Capella_Version_x.y.z</c>
        /// comment Capella writes before the root element (for example <c>7.0.1</c>), or <c>null</c> when
        /// the document carries no such comment.
        /// </summary>
        public string? CapellaVersion { get; }
    }
}
