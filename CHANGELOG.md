# Changelog

All notable changes to the Auriga packages are recorded here, newest first.

Record a change under `## [Unreleased]`, in the `### <PackageId>` subsection of the package it
affects, as a `- [ADD]` (new capability), `- [FIX]` (corrected behaviour) or `- [CHG]` (changed or
removed API) bullet. A release names only the packages it changed; a package with no subsection did
not change in that release.

The `Nuget-Release` workflow is what turns this file into a release: it moves `[Unreleased]` under
the version being released, writes each package's bullets into that package's
`<PackageReleaseNotes>` — which is generated, never hand-edited — and builds the GitHub release
body from the same section. `Auriga.CodeGenerator` and `Auriga.Samples` are development-time projects
that ship no package, so they are not recorded here.

## [Unreleased]

## [3.0.1] - 2026-12-29

### mbse.Auriga

- [ADD] the package attached to the GitHub release has a signed build provenance attestation, next to its SBOM attestation; verify it with `gh attestation verify <package>.nupkg --repo STARIONGROUP/Auriga`

### mbse.Auriga.Xmi

- [ADD] the package attached to the GitHub release has a signed build provenance attestation, next to its SBOM attestation; verify it with `gh attestation verify <package>.nupkg --repo STARIONGROUP/Auriga`

### mbse.Auriga.Extensions

- [ADD] the package attached to the GitHub release has a signed build provenance attestation, next to its SBOM attestation; verify it with `gh attestation verify <package>.nupkg --repo STARIONGROUP/Auriga`

### mbse.Auriga.Reporting

- [ADD] the package attached to the GitHub release has a signed build provenance attestation, next to its SBOM attestation; verify it with `gh attestation verify <package>.nupkg --repo STARIONGROUP/Auriga`

### mbse.Auriga.Validation

- [ADD] the package attached to the GitHub release has a signed build provenance attestation, next to its SBOM attestation; verify it with `gh attestation verify <package>.nupkg --repo STARIONGROUP/Auriga`

### mbse.Auriga.Tools

- [ADD] the package attached to the GitHub release has a signed build provenance attestation, next to its SBOM attestation; verify it with `gh attestation verify <package>.nupkg --repo STARIONGROUP/Auriga`
- [ADD] each standalone aurigatools executable has a CycloneDX SBOM, attached to the GitHub release and held by its zip, with a signed attestation; verify it with `gh attestation verify <file> --repo STARIONGROUP/Auriga --predicate-type https://cyclonedx.org/bom`

## [3.0.0] - 2026-12-29

### mbse.Auriga

- [FIX] an element cannot be contained in itself, directly or through the elements it contains: setting IAurigaElement.Container, adding to a containment list or setting a containment property throws an InvalidOperationException, and the model stays as it was
- [FIX] an element that is replaced in, or removed from, a single-valued containment property no longer has the former owner as its IAurigaElement.Container
- [FIX] IAurigaElement.QueryAllContainedElements lists the elements of a model of any depth, and throws an InvalidOperationException when an element is contained in itself
- [CHG] an element that is set on a containment property or added to a containment list is moved there: it is removed from the property or list that held it, as in EMF. Before, a property left it in both places, and a list threw an InvalidOperationException when the element had another container. A list still refuses an element it already contains
- [CHG] IContainerList.AddRange moves the elements of another containment list, and so does the constructor of ContainerList with updateContaineeContainer. When AddRange cannot add one of the elements, it adds and moves none of them. A loop that adds the elements of one list to another has to go through a copy, such as ToList(), because the first list changes
- [CHG] an element that is removed from its container, which includes moving it, is no longer in the document of that container: its IAurigaElement.SourceDocument, and that of the elements it contains, is null. It is in the document of the container it gets next. The root of a fragment keeps its own document, as in EMF
- [ADD] IAurigaElement.QueryDocument, the document an element is in: its SourceDocument or, when that is null, that of the closest container that has one. An existing implementation of the interface does not have to add it
- [ADD] IAurigaElement.OriginalDocument, the document an element was read from, also after it was moved to another one. An existing implementation of the interface does not have to add it
- [CHG] IAurigaElement gains ResolvedReferences, the references that resolved when the element was read, each with the element it resolved to; a class that implements the interface itself must add it
- [CHG] IAurigaElement gains ReferenceTypes, the types a file gives for the targets of references to other documents, as a ReferenceType with the namespace and the name; a class that implements the interface itself must add it
- [CHG] IAurigaElement gains ExplicitlyEmptyReferences, the references that are explicitly empty instead of not set. Add "Element" to it when you create a note, a text or the attachment of a note in a diagram, and to the views inside it: Sirius expects that. A class that implements the interface itself must add it
- [CHG] IAurigaElement gains ReferencePredecessors, the element that comes before each reference to another document, such as a fragment, in a containment list. A class that implements the interface itself must add it

### mbse.Auriga.Xmi

- [ADD] a Capella project, its fragments, the library projects it references and its .aird can be loaded from a zip archive: ZipDocumentSource opens an archive for the readers, and ICapellaModelLoader.Load, IAirdModelLoader.Load, IXmiReader.Read and CapellaProject.Load take it with the path of the model file, or of the folder that holds it, inside the archive. The result is the same as loading the extracted files from disk, and nothing is written to disk. Opening the archive rejects, with an InvalidDataException, an entry whose path is absolute or resolves outside the archive, two entries at the same path, and entries whose uncompressed sizes add up to more than a limit (1 GiB by default)
- [ADD] ICapellaModelLoader.Load, IAirdModelLoader.Load and CapellaProject.Load, given a folder with no model file directly in it in a document source other than the file system, such as the root of a ZipDocumentSource archive that holds a project and its library projects, find the main model: the Capella project below it that no other model references as a library, a project being preferred to a library, and the .aird loader takes the .aird beside it. When no single model qualifies, the load fails with an InvalidDataException that lists the candidates. A folder on disk is not searched: loading one with no model file directly in it fails, as before, with a FileNotFoundException, which now names the folders directly below it that hold one. The choice is made by an IMainModelLocator, which logs why each model is or is not the main one; XmiReaderBuilder.WithMainModelLocator, or the loaders' new optional constructor parameter, replaces the default MainModelLocator
- [CHG] IXmiReader, ICapellaModelLoader and IAirdModelLoader gain an overload that takes an IDocumentSource; a class that implements one of them must add it. FileSystemDocumentSource.Instance gives the file-system behaviour of the path-only overloads
- [FIX] a reference to a document above the folder of the main model, such as ../frag/literals.capellafragment, is read from there. It was read from the same path inside that folder, so another document could be loaded in its place without a warning. IAurigaElement.SourceDocument of the elements in such a document starts with ../
- [FIX] XmiWriter writes a document above the folder of the main model with working references to the documents inside that folder. IXmiWriter.WriteDocument, which does not know the name of that folder, throws an InvalidOperationException when it has to calculate such a reference
- [ADD] XmiReaderResult.DocumentPath, the absolute path of the document that was read: the file that was found when a folder was loaded, and null for a stream
- [FIX] security: a platform:/resource reference that leads out of the library project it names, for example to a network share, is no longer followed; it is reported as unresolved
- [ADD] IDocumentSource.Contains, which tells whether a path lies inside a directory. An existing implementation of the interface does not have to add it
- [ADD] IXmiWriteContext.MainDirectory, the folder the main model is written to, and a constructor of XmiWriteContext that takes it. An existing implementation of the interface does not have to add it
- [ADD] InvalidModelException, thrown when a model breaks a rule, with the document and the identifier of the element that breaks it, and its line and position when they are known. It stops the read, also when the rule is broken in a fragment or a library
- [CHG] reading a model in which an element is contained in itself, or in more than one place, throws an InvalidModelException. This was not always noticed, and was an InvalidOperationException when it was
- [CHG] reading a model with an invalid boolean, number, date or enumeration value throws an InvalidModelException that names the document, the line, the element, the property and the value. Before, the value was ignored: without a message, or with a warning for an enumeration. With UseStrictReading, an unknown enumeration value threw a NotSupportedException. An empty value in an attribute is still ignored
- [CHG] reading a Capella model file, fragment or library in which two elements have the same ID throws an InvalidModelException. Before, references to that ID led to the first element without a message. The same ID in two files is allowed, and so are the duplicates that Capella writes in diagram files; a reference to one of those logs a warning
- [ADD] IXmiReaderSettings.ReadInvalidModels, to read a model with invalid values or duplicate IDs anyway, with a warning for each. References to a duplicate ID lead to the first element that has it. It is off by default. An existing implementation of the interface does not have to add it
- [ADD] IXmiElementCache.IsDuplicate, which tells whether more than one element was registered under a key. An existing implementation of the interface does not have to add it
- [FIX] the references of every element are resolved, also when it has no ID, or the ID of an earlier element, which is common in diagram files. They stayed empty and were missing from XmiReaderResult.UnresolvedReferences, and a fragment that only such an element refers to was not read
- [ADD] IXmiElementCache.AllElements, every element that was read, also one that cannot be looked up by its ID. An existing implementation of the interface does not have to add it, but then the references of those elements are not resolved
- [CHG] a custom element reader calls RegisterElement instead of Cache.TryAdd, which checks for a duplicate ID, and HandleInvalidValue for a value it cannot convert. HandleUnknownEnumLiteral also takes the element
- [CHG] reading or writing a model that nests its elements too deep for the stack of the current thread throws an InsufficientExecutionStackException
- [CHG] IXmiReaderFacade.QueryElement and the element readers read from the XmlReader they are given instead of from a reader for the element alone. A custom element reader must stop at the end tag of its element
- [FIX] the element that follows an element of an unknown type is read. It was left out, so it was also missing when the model was written
- [FIX] a reference that is changed, cleared, added or removed on an element that was read from a file is written by XmiWriter; the original reference was written instead. An unchanged reference, and one that never resolved, is still written as it was read
- [FIX] XmiWriter writes an element that was moved to a container in another file in that file, with the references to and from it. It stayed in its old file, as a second root, and references to it from a third file did not change
- [FIX] XmiWriter writes a reference to an element that was created in code with the path of its file, when it is in another file than the reference. The path was left out, so the reference did not resolve when the model was read again
- [ADD] IXmiWriteContext.MainDocument, the document of the elements that have none of their own. An existing implementation of the interface does not have to add it
- [FIX] XmiWriter no longer refers to a fragment whose content was removed from the model, and still refers to a fragment that could not be read when other fragments beside it could
- [FIX] a reference that is changed to an element of a library project is written by XmiWriter as platform:/resource/<project>/<path>, the form that is followed when the model is read again, when the model that was read refers to that library directly or through another library
- [ADD] IXmiWriteContext.QueryLibraryPath, the platform:/resource path that refers to a document of a library project
- [CHG] an IReferenceResolver of your own must add every reference it resolves to IAurigaElement.ResolvedReferences; otherwise XmiWriter still writes references that were cleared or removed
- [FIX] XmiWriter writes the type of the target of a reference to another document, which EMF needs to read the file, and writes such a reference in a diagram file as a child element with an href, as Sirius does. The type was left out, and the reference was always an attribute
- [FIX] a list of references to other documents is read and written correctly. The type in front of each reference was taken for a reference, so it was reported as unresolved, and the list was written with invalid references
- [FIX] XmiWriter gives each namespace its own prefix, such as description and description_1; packages of Sirius that use the same prefix were written with one namespace
- [FIX] content of a type Auriga does not know is written with the namespaces of the types it contains, such as ecore:EAnnotation; those that only a type uses were left out
- [FIX] the explicitly empty element of a note, a text or the attachment of a note in a diagram file is read and written, as xsi:nil="true". It was left out, and Sirius treats such a view as broken
- [FIX] an element stored in a fragment keeps its place in the list that contains it, when a model is read and when it is written. It moved to the end of the list, and so did the reference to a fragment that is missing
- [CHG] the identifiers of references to other documents, in IAurigaElement.SingleValueReferencePropertyIdentifiers and MultiValueReferencePropertyIdentifiers and in UnresolvedReference.TargetIdentifier, no longer start with the type of the target; it is in IAurigaElement.ReferenceTypes
- [CHG] a custom element reader passes its XmlReader to CollectSingleValueReference and CollectMultiValueReferences, and uses CollectSingleValueProxy and CollectMultiValueProxy for a child element with an href, CollectContainedProxy when that child element is in a containment list, and CollectExplicitlyEmptyReference for the element of a view in a diagram without one
- [CHG] a custom element writer passes its type through IXmiWriteContext.QueryPrefix, a new member with a default implementation. WriteReferenceAttribute and WriteReferenceListAttribute are no longer static. The writer of a type in an Eclipse namespace, such as one of Sirius, must also call WriteReferenceElement and WriteReferenceListElements: they write the references to other documents, which the two attribute methods leave out. For the element of a view in a diagram it calls WriteUnsettableReferenceElement instead of WriteReferenceElement
- [ADD] IXmiWriteContext.QueryWriter, the writer of an element of any metamodel, which knows the type to write for a reference to it. An existing implementation of the interface does not have to add it
- [FIX] XmiWriter.Write creates or replaces the files after the whole model is converted to XML. A model that cannot be written leaves the existing files as they are; they were cut off
- [ADD] a model can be read asynchronously, and the read can be cancelled: ICapellaModelLoader.LoadAsync, IAirdModelLoader.LoadAsync, CapellaProject.LoadAsync and IXmiReader.ReadAsync take a CancellationToken. The result is the same as that of the synchronous read. A cancelled read throws an OperationCanceledException, closes the documents it opened, and gives no partial result. A cancel takes effect as soon as the stream that is read returns data. An asynchronous read stops with an InsufficientExecutionStackException when elements are nested more than 1000 levels deep, or earlier when the stack of the thread is too small
- [ADD] IDocumentSource.OpenReadAsync, IMainModelLocator.FindAsync, IXmiReaderFacade.QueryElementAsync and an overload of IReferenceResolver.Resolve with a CancellationToken, which the asynchronous reads use. An existing implementation of one of these interfaces, or of IXmiReader or a loader, does not have to add the new methods: by default they do the synchronous work
- [ADD] IXmiElementAsyncReader, which the element readers implement to read an element asynchronously, and methods of XmiElementReader to do so, such as ReadElementTextAsync and MoveToNextChildElementAsync
- [ADD] IXmiReaderFactory and XmiReaderFactory, which create a new reader or loader for each model. A reader reads one model at a time, so use a factory to read several models at the same time, for example in a web application
- [CHG] a reader or loader that is asked to read a model while it is still reading another one throws an InvalidOperationException. Before, the two models were mixed up
- [ADD] the XmlException of a document that is not well-formed XML names that document in its SourceUri

### mbse.Auriga.Extensions

- [FIX] LayoutDirectionProvider reads and writes topToBottom and bottomToTop, the values Sirius uses for the direction of a CompositeLayout. It expected and wrote TopToBottom and BottomToTop
- [ADD] ModelIndex, made with ModelIndex.Create from a project or from the roots of a model, answers what one element cannot: the elements of a type, and the elements that refer to an element. The queries below that need the whole model take it as an IModelIndex. Make a new one after the model is changed
- [ADD] a query for each derived feature of the metamodel, except those of the add-ons Mass and Cybersecurity, such as QueryAllocatedFunctions, QueryIncomingTraces and QueryContainedParts. The property itself, such as AllocatedFunctions, is always empty
- [ADD] queries for the engineering level of an element and the levels around it, for libraries, and for components, parts, functions, functional chains, exchanges, physical links and paths, interfaces, capabilities, scenarios, states and the data model
- [ADD] ReferenceEnd, and queries such as QueryEnd, QueryEnds and LeadsToUnloaded, tell a reference that is not set from a reference to an element in a file that is not loaded, such as a library, and give the class the file names for that element
- [ADD] ElementPath, the path of an element in its model for a message, such as /Project/System Analysis/Function
- [FIX] QuerySourceFunction and QueryTargetFunction give the operational activity at the end of an exchange between activities; they gave the activity that contains it, or null

### mbse.Auriga.Reporting

- [ADD] IDiagramReportGenerator.Generate and Query take an IDocumentSource, such as a ZipDocumentSource, with the path of the .aird, or of the folder that holds the project, inside it, so diagrams are rendered and listed from a zip archive without extracting it. A project's own workspace images are read from the source too
- [FIX] security: a path of a project image that leads out of the project no longer reads the file there, which ended up in the exported diagram
- [FIX] security: an SVG image of a project cannot load another file or open a web address when a diagram is exported to PNG or JPEG. This also applies to an SVG that is given to IRasterExporter directly; images embedded as data: URIs are still drawn
- [ADD] ReportingBuilder.UsingProjectImages and WorkspaceImageRegistry take an IDocumentSource, to serve a project's own images from a zip archive. The source must stay open while the diagrams are built and exported
- [CHG] IDiagramReportGenerator gains the Generate and Query overloads that take an IDocumentSource; a class that implements it must add them
- [CHG] IDiagramReportGenerator.Generate and Query throw an InvalidModelException for a model with an invalid value, or a Capella model file with two elements that have the same ID. Such a model was read before
- [FIX] an exchange that is horizontal or vertical in Capella is rendered horizontal or vertical: an orthogonal edge follows its whole persisted route, its two ends included, instead of slanting towards the anchor or attaching at a corner of the box
- [FIX] the elements inside a container are rendered at the same distance from its border as in Capella; they were 5 pixels too far left and 6 too high for every level of nesting
- [FIX] a state or mode is rendered at the size it has in Capella, with its title above its regions, a line between them, and each region over the full width; the box collapsed to a few pixels and its region covered the title. A functional chain shown inside another one shows its title above its contents too
- [FIX] the name of a region, such as [Region1], is rendered in the region's top-left corner; it was left out
- [FIX] a straight edge, such as a transition between states, is attached to its elements where Capella attaches it: an end that is less than 10 pixels out of line is levelled, so the edge is horizontal or vertical where it is in Capella, and an edge whose persisted anchor lies outside its element no longer starts or ends in the empty space beside it
- [FIX] the labels of an edge, its name and those at its two ends, are rendered where the author of the diagram put them, and wrapped at the width they were given; they were placed on the line on a single row, where the labels of neighbouring edges covered each other
- [ADD] Label.Center, the absolute centre of an edge's label
- [FIX] a container or list with a persisted size, such as a component or a class, is rendered at the size it has in Capella; it was 2 pixels too wide and too high, because the persisted size includes a shadow. Edges attach to its right and bottom border where they do in Capella, and the ports there stick out as far as those on the other sides
- [FIX] a container without a persisted size, such as a component, function or entity that Capella sizes automatically, is rendered at Capella's default size of 150 by 70 pixels, or larger when its name or contents need more; it was only as large as its name, or as its ports. Its ports are placed on its border
- [FIX] the name of a container without contents or ports, such as an operational activity or an entity, is rendered at the top of its box, as in Capella; it was in the middle
- [FIX] a name that is hidden in Capella is not rendered: the names of edges, for each of their three labels, and those of diagram elements. The name of an exchange category is rendered once, on its edge, and no longer at both ends as well
- [FIX] a port that is collapsed in Capella is not rendered; it was drawn as a normal port. Its edges still end at the border of its element
- [FIX] the name of a function with ports is rendered in the middle of its box where Capella does so, as in an architecture diagram; it was at the top
- [FIX] the arrows at both ends of an exchange category are turned to the side of the element they are on, as those of ports are; they always pointed up or down
- [FIX] the name of a port is rendered beside the port where the diagram shows it; it was always left out
- [FIX] a functional chain that is collapsed in Capella, whose name ends in [+], is rendered as a closed box; its functions and the exchanges between them were drawn in it, and the exchange that leads to it was drawn twice
- [FIX] a node that is drawn as an image, such as an actor or the history symbol of a state machine, has the proportions of that image, and edges attach to it there; it had the height that is persisted, which can be out of date or absent
- [FIX] a name that is outside its node in Capella, such as that of an actor, a capability or a physical link, is rendered beside the node; it could cover the node
- [FIX] a note without a persisted size is rendered as large as its text needs, and at least 100 by 56 pixels, as in Capella; it was one line high, and the rest of its text was below it. The text of every note has the margins it has in Capella, so its lines break in the same places
- [FIX] a text that is not on a note is rendered without a border, and on one line when it has no persisted width; it was drawn as a note
- [ADD] ShapeKind.None, for a box that has a position and a size but is not drawn, such as a collapsed port. The label of such a box, if it has one, is drawn
- [FIX] the entry, do and exit activities of a state no longer repeat the name of the state above them
- [FIX] text is rendered at the size it has in Capella; it was 25 percent too small, because font sizes in points were used as pixels. The icons in front of names have Capella's size too. Class boxes are as high as in Capella, and class boxes and tables become somewhat larger to hold the text
- [CHG] a name that does not fit its element is cut off and ends in "...", as in Capella; the tooltip in the SVG has the full name. The labels of edges are not cut off
- [FIX] an edge has the open arrow it has in Capella; it had a filled one, also where Capella draws an open arrow. The edges of a breakdown tree have their arrow at the parent, which was left out
- [FIX] the edges of a breakdown tree share one line, at the height and with the connection to the parent they have in Capella; the line was halfway between the rows, where it could run through other elements
- [FIX] functions, operational activities, behaviour components, states, classes, interfaces and exchange items have rounded corners in the diagrams where Capella rounds them
- [ADD] ResolvedStyle.CornerRadius, the radius of the corners of a rectangle
- [FIX] a border or an edge without a persisted color has the default color of Capella, black for a border and grey for an edge; it had another color
- [FIX] a port that is persisted beside its element, or on top of another port, is placed where Capella draws it: on the border, next to the other port
- [FIX] an edge ends at the visible part of an image, such as the figure of an actor or the ellipse of a capability; it ended at the border of the image's box, some distance away
- [FIX] an orthogonal edge has the route Capella draws: a jog of up to 3 pixels is straightened, a bend inside one of its elements is left out, and an edge whose style centers its ends starts and ends in the middle of its element. The name of such an edge is where Capella has it; it could be on top of another element
- [FIX] the name of a pseudo-state, such as an initial state or a choice, and of a final state is rendered beside its symbol, unless the diagram hides it; it was always left out
- [FIX] an interaction use in a scenario shows the name of the scenario it refers to, and hides the lifelines behind it. A constraint in a scenario has its icon
- [FIX] an item that is wider than its list, such as an exchange item in an interface or a cell of a title block, continues on the next line; it ran out of the list. Empty lines in its text are left out, as in Capella
- [FIX] a name without a persisted color is black, the default color of Capella, also where the file still has another one
- [FIX] an edge whose name is blank no longer shows an icon by itself
- [FIX] a container that is persisted narrower than the icon and one letter of its name is rendered at that width, as in Capella
- [FIX] the icon in front of a name is the one of Capella 7.0, and depends on the element where it does in Capella: an actor, a human, a node or behaviour component, the function of an actor, the kind of a function, an exchange item, a control node or a message. A part has the icon of its component. An older drawing of the icon of the metaclass was used for all of them
- [CHG] Label.IconPath of an icon in front of a name ends in .gif instead of .png, and can be another name than that of the metaclass, such as LogicalActor.gif. An IIconRegistry that replaces these icons must use the new names, and CapellaIconRegistry no longer has the .png icons
- [ADD] ITextMetrics, which measures text to size elements and to wrap their labels, with TextMetrics as the default. ReportingBuilder.UsingTextMetrics replaces it, for example to measure with the real font
- [ADD] IImageMetrics, which measures the images that nodes are drawn as and tells which part of them is transparent, with ImageMetrics as the default. It reads SVG, PNG, GIF and JPEG images from the IIconRegistry. ReportingBuilder.UsingImageMetrics replaces it
- [ADD] IStackLayout, which lays out a container whose compartments are stacked below its title, such as a state with its regions, with StackLayout as the default. ReportingBuilder.UsingStackLayout replaces it
- [ADD] IEdgeRouter, which calculates the routes of the edges, with EdgeRouter as the default. ReportingBuilder.UsingEdgeRouter replaces it
- [ADD] IEdgeLabelLayout, which places the labels of an edge along its route, with EdgeLabelLayout as the default. ReportingBuilder.UsingEdgeLabelLayout replaces it
- [CHG] the constructors of SvgExporter, TableBuilder, NodeDiagramBuilder and SequenceDiagramBuilder, and of their base class DiagramBuilderBase, take an ITextMetrics. Those of the last three take an IImageMetrics and an IStackLayout as well, and an IEdgeRouter and an IEdgeLabelLayout instead of the ILoggerFactory. Code that calls them must change, while code that uses ReportingBuilder does not
- [CHG] the log messages about anchors and bendpoints that cannot be read have EdgeRouter as their category, instead of the builder of the diagram
- [ADD] DiagramReportGenerator has a constructor that takes a delegate to register services, such as an ITextMetrics, a palette or an icon registry, on the ReportingScope of each run, and an optional one for the XmiReaderScope the model is loaded with. Until now a service registered with ReportingBuilder could not be used in a generated report
- [ADD] an export can be cancelled: IDiagramReportGenerator.GenerateAsync and QueryAsync do what Generate and Query do, with an asynchronous read of the model, and take a CancellationToken. A cancelled run throws an OperationCanceledException. The files that were already written stay, and each of them is complete. An existing implementation of the interface does not have to add these methods: by default they do the synchronous work
- [ADD] an overload of IDiagramBuilder.BuildAll with a CancellationToken, which stops between two representations. An existing implementation of the interface does not have to add it, but then the token is only checked before the building starts
- [FIX] IRasterExporter.ExportToFile no longer leaves an empty file when a diagram cannot be drawn

### mbse.Auriga.Validation

- [ADD] a new package that checks a Capella model against the design rules of Capella, without Capella: IModelValidator.Validate gives for each broken rule its identifier, severity, the element and what is wrong with it. The rules have the identifiers, severities and defaults of Capella. The diagram files are validated together with the model when their roots are given to Validate next to the project: I_44 then also reports the attributes in those files that the metamodel does not know
- [ADD] ValidationSettings switches rules and categories on and off, changes the severity of a rule, and holds the preferences of Capella that some rules read
- [ADD] IRuleCatalogue lists every rule of Capella with its name, description, category and severity, and says for a rule that is not supported why not
- [ADD] rules of your own: a RuleChecker with methods that carry the Rule attribute, added with ValidationBuilder.AddRule and AddRuleChecker

### mbse.Auriga.Tools

- [ADD] validate checks a model against the design rules of Capella and ends with exit code 1 when it finds an error. It shows the number of results of each rule, every result with --details, and writes them to a JSON or CSV file with --output; --enable and --disable switch rules and categories, --min-severity leaves lower results out of what is shown and written, and --fail-on sets what makes the exit code 1. --diagrams reads the diagram files as well and validates them with the model, which is off by default; the model is then not validated when its .aird file cannot be read, and is validated without diagrams, with a warning, when it has none. It says so when references in the model point to elements that were not found, since the results can then be incomplete
- [ADD] rules lists the rules that validate checks, with their severity, default and category
- [ADD] export and list take a .zip archive of a Capella project, with its fragments, library projects and .aird, and read it without extracting it. The main model is looked for from the archive's root; --entry names the .aird, or the project folder that holds it, inside the archive instead. An archive that is not a zip, or holds an entry outside the archive, is reported as a problem
- [FIX] export and list report a model that breaks a rule, or that nests its elements too deep, as a problem with the model
- [CHG] export and list report a model with an invalid value, or a Capella model file with two elements that have the same ID, as a problem with the model. Such a model was exported before, with a value or a reference that differs from the file
- [FIX] export and list stop when they are cancelled with Ctrl+C, with a message; export first finishes the picture it is writing, and keeps those it already wrote; a second Ctrl+C ends it at once

## [2.1.0] - 2026-12-17

### mbse.Auriga.Xmi

- [ADD] CapellaHeaderReader.ReadAsync reads the header of a .capella / .melodymodeller document from a stream without loading the model: the root project or library (id, name, summary, description), the library references of its ModelInformation (target as written, access policy), the Capella metamodel version of its namespace and whether Auriga recognises it, and the Capella release in its version comment. The read stops after the header, so a document of any size is accepted; it takes a CancellationToken, prohibits DTDs, and bounds the header's size and element depth (CapellaHeaderReaderSettings), failing with an XmlException for an oversized header and a ReadLimitExceededException for too-deep nesting

### mbse.Auriga

- [CHG] released at 2.1.0 together with the other Auriga packages; no changes

### mbse.Auriga.Extensions

- [CHG] released at 2.1.0 together with the other Auriga packages; no changes

### mbse.Auriga.Reporting

- [CHG] depends on mbse.Auriga.Xmi 2.1.0

### mbse.Auriga.Tools

- [CHG] depends on mbse.Auriga.Xmi 2.1.0

## [2.0.1] - 2026-12-06

### mbse.Auriga

- [FIX] the package README's install commands name the mbse.Auriga package IDs, and its code samples carry the using directives they need to compile

### mbse.Auriga.Xmi

- [FIX] the package README's install commands name the mbse.Auriga package IDs, and its code samples carry the using directives they need to compile

### mbse.Auriga.Extensions

- [FIX] the package README's install commands name the mbse.Auriga package IDs, and its code samples carry the using directives they need to compile

### mbse.Auriga.Reporting

- [FIX] the package README's install commands name the mbse.Auriga package IDs, and its code samples carry the using directives they need to compile

### mbse.Auriga.Tools

- [FIX] the package README's install commands name the mbse.Auriga package IDs, and its code samples carry the using directives they need to compile

## [2.0.0] - 2026-12-06

### mbse.Auriga

- [CHG] the package is renamed from Auriga to mbse.Auriga: the Auriga. package-ID prefix on nuget.org is reserved by another publisher, so every Auriga package is now published under the mbse.Auriga prefix; assembly names, namespaces and the aurigatools command are unchanged
- [CHG] merge Auriga.Core and Auriga.Sirius into the Auriga package; the Capella model moves to the Auriga.Model.* namespaces and the Sirius/GMF diagram model ships as Auriga.Diagram.*
- [ADD] Auriga.Core.IEStringToStringMapEntry / EStringToStringMapEntry: the key/value pair an EMap<String, String>-typed feature holds (EMF's inline ecore:EStringToStringMapEntry serialization, e.g. a Sirius DAnnotation's details)
- [FIX] generated properties initialize from the metamodel's defaultValueLiteral, so an attribute EMF omitted (value equal to the declared default) reads as the declared default instead of the CLR default — e.g. an EdgeStyle without targetArrow is an InputArrow, not NoDecoration

### mbse.Auriga.Xmi

- [CHG] merge Auriga.Xmi.Core and Auriga.Sirius.Xmi into the Auriga.Xmi package; the Capella readers/writers move to Auriga.Xmi.Model.* and the Sirius readers/writers ship as Auriga.Xmi.Diagram.*
- [CHG] a single XmiReaderBuilder/XmiWriterBuilder now reads and writes both .capella and .aird documents; SiriusXmiReaderBuilder is removed
- [CHG] Autofac-based composition (following uml4net): XmiReaderBuilder/XmiWriterBuilder are fluent entry points over disposable XmiReaderScope/XmiWriterScope containers; CapellaModelLoader.Create and AirdModelLoader.Create are replaced by the BuildCapellaModelLoader/BuildAirdModelLoader scope terminals
- [ADD] AirdModelLoader: load a Sirius .aird (file or project directory) with transitive .airdfragment following
- [ADD] AirdModelLoader co-loads the Capella semantic documents the diagrams reference; the cross-metamodel target/semanticElements links resolve into the Capella graph (IXmiReader gains a Read overload taking the referenced-document extensions)
- [ADD] read inline ecore:EStringToStringMapEntry map entries into key/value pairs on the owning EMap-typed feature; the .aird documents that carry them (DAnnotation details, GMF style property maps) now read
- [ADD] the GMF notation geometry tree reads: the generators honor ExtendedMetaData XML names, so the notation:Diagram children/edges containments (persistedChildren/persistedEdges) load with their Bounds, Location and bendpoint layout data
- [FIX] the generated writers omit attribute values equal to the metamodel's defaultValueLiteral, mirroring EMF, so the new default-initialized properties round-trip without materializing attributes the original file never had
- [FIX] a reader or writer scope no longer disposes the ILoggerFactory or the settings it was handed; they are registered as externally owned, so a caller can build a second scope from the same logger factory instead of meeting ObjectDisposedException

### mbse.Auriga.Extensions

- [ADD] LINQ query extension methods for functions, components, ports, exchanges, and cross-layer allocation/realization; fixes #16

### mbse.Auriga.Reporting

- [ADD] the intermediate diagram model (Diagram, Box, Edge, Label, Point, Style) and the DiagramBuilder that builds it from a parsed .aird session: persisted GMF geometry paired with the Sirius representation elements and their resolved Capella semantic targets
- [ADD] style resolution (behind the injectable IStyleResolver / ICapellaDefaultPalette): every built item carries a ResolvedStyle (fill/gradient, stroke color-width-pattern, font, arrows, workspace-image path) resolved from the Sirius owned style, the GMF notation styles and the Capella default palette, with sane fallbacks for unknown or malformed styles
- [ADD] SvgExporter (behind the injectable ISvgExporter): serialize a Diagram to plain SVG (string, stream or file) with no external dependency — nested box groups, routed edge paths, wrapped labels, gradients and arrow markers in defs, and a padded viewBox from the persisted geometry
- [ADD] sequence-diagram rendering: the builder honors the persisted AbsoluteBoundsFilter layout (instance roles, executions, states, fragments), turns lifelines into dashed centerlines under their headers, and routes messages horizontally at their execution-anchor heights
- [ADD] per-representation-kind builders (NodeDiagramBuilder, SequenceDiagramBuilder) over a shared DiagramBuilderBase core, dispatched by the constructor-injectable IDiagramBuilder / DiagramBuilder facade
- [FIX] treat Capella's "." placeholder begin/end edge label as empty so it does not render as a stray dot
- [ADD] metaclass label icons: labels are prefixed with the vendored Capella type icon of their semantic element (Class, Property, Association, components, functions, ...), honoring the persisted showIcon and suppressed outside instance-role headers in sequence diagrams
- [FIX] pin a box's title to the top band when it has children (containers, ported functions) so it no longer vertically centers over the content, and center the icon+title as a clamped block clear of border ports
- [ADD] DNodeList container rendering (classes, enumerations, interfaces): sizes synthesized from the content when unpersisted, DNodeListElement rows stacked left-aligned under a title compartment with a separator rule, and association multiplicities rendered as edge begin/end labels
- [FIX] GMF-faithful edge endpoints: the persisted first/last bendpoint entries are stale artifacts — each endpoint is recomputed as the crossing of the anchor-reference line with the node's bounds (GMF slidable-anchor rule), so arrows meet node boundaries instead of stale points inside or beside them
- [ADD] Capella icon rendering: the vendored EPL-2.0 Capella artwork (Assets/CapellaIcons) is embedded in the assembly, the injectable IIconRegistry / CapellaIconRegistry resolves WorkspaceImage paths to it, and the exporter inlines the images as data: URIs sized to the box bounds
- [CHG] Autofac-based composition (following Auriga.Xmi): ReportingBuilder is the fluent entry point over a disposable ReportingScope container declaring every default registration in one place, with UsingPalette/UsingStyleResolver/UsingIconRegistry/WithLogger overrides and BuildDiagramBuilder/BuildTableBuilder/BuildSvgExporter/BuildXlsxTableExporter terminals; the self-wiring parameterless constructors of DiagramBuilder, NodeDiagramBuilder, SequenceDiagramBuilder, StyleResolver and SvgExporter are removed
- [ADD] hover tooltips (behind the injectable ITooltipResolver / TooltipResolver, overridable with ReportingBuilder.UsingTooltipResolver): every built box and edge carries the type and name of what it represents — falling back to the name the diagram displays, to the owning element and to the notation type — what a relationship connects, and the Capella description reduced to plain text; the SVG exporter emits it as the group's title element, the native tooltip of a browser or SVG viewer, keeping the export self-contained and script-free
- [ADD] IProjectImageRegistry and ReportingBuilder.UsingProjectImages(projectRoot): the default icon registry is the vendored Capella artwork chained with a project-image slot of its own, so serving a model's own images takes a path rather than a hand-built CompositeIconRegistry and adds to the vendored set instead of replacing it
- [ADD] logging through the ILoggerFactory registered with ReportingBuilder.WithLogger: the icon registries trace the paths they do not resolve, the SVG exporter reports each image that rendered as a fallback, the diagram builders report the representations they skipped and the persisted bendpoints and anchor ids that did not parse, and the style resolver traces the style values it could not read; the services take the factory as a constructor parameter
- [ADD] INodeDiagramBuilder and ISequenceDiagramBuilder: DiagramBuilder now depends on the per-kind builder interfaces (with ITableBuilder) rather than on the concrete builders, so each kind is substitutable
- [ADD] raster export (behind the injectable IRasterExporter / SkiaRasterExporter, resolved with ReportingBuilder.BuildRasterExporter): rasterize a Diagram or any SVG text to PNG or JPEG (bytes, stream or file, the format taken from the extension) at a scale or DPI, with a choice of background and JPEG quality; the image is the diagram's viewport rounded to whole pixels times the scale. The package consequently carries SkiaSharp and Svg.Skia, and with them a native asset per platform
- [CHG] the package is renamed from Auriga.Rendering to mbse.Auriga.Reporting, its namespaces to Auriga.Reporting: it writes Excel workbooks as well as SVG and PNG, so it reports rather than renders, matching uml4net.Reporting. The types move into Model, Builders, Drawing, Generators, Styles and Icons namespaces, and RenderingBuilder / RenderingScope / IRenderingScope become ReportingBuilder / ReportingScope / IReportingScope
- [ADD] IDiagramReportGenerator / DiagramReportGenerator: load a .aird and write every representation to SVG, PNG, JPEG and Excel in one call, with a format set, a raster scale or DPI, a background and a wildcard name filter (DiagramReportOptions), reporting what it is doing through an optional IProgress. It resolves a model's own artwork against the model's directory, so UsingProjectImages needs no wiring, and Query lists a model's representations without writing anything
- [FIX] a scope no longer disposes the services it was handed: the ILoggerFactory given to WithLogger, and the palette, style resolver, tooltip resolver and icon registry given to the Using* methods, are registered as externally owned. Disposing one scope previously disposed the caller's logger factory, so a second scope built from the same factory threw ObjectDisposedException
- [CHG] a raster export whose native Skia library cannot be loaded throws PlatformNotSupportedException naming what is missing and where it has to be, instead of surfacing the SKImageInfo type-initializer failure from inside Svg.Skia; IRasterExporter documents it, and the SVG and Excel exports are unaffected

### mbse.Auriga.Tools

- [ADD] a command-line tool, published as a dotnet tool: `dotnet tool install -g mbse.Auriga.Tools` then `aurigatools export <model.aird> -o out --format svg,png` writes a picture per diagram with no compiler and no code, and `aurigatools list <model.aird>` names what a model holds without writing anything. Formats, raster scale or DPI, background, JPEG quality and a wildcard name filter are options; progress, a per-format summary and errors are rendered with Spectre.Console
- [ADD] a standalone executable per platform (Windows, Linux, macOS) attached to every release, so the tool runs on a machine with no .NET installed
- [ADD] the standalone executables, and the zips they are attached in, carry a signed SLSA build provenance attestation: `gh attestation verify <file> --repo STARIONGROUP/Auriga` proves a download was built by this repository's release workflow and is unmodified; the release notes list each zip's SHA256
- [ADD] each standalone zip carries THIRD-PARTY-NOTICES.txt, the license notices of the .NET runtime, the NuGet packages, the native Skia and HarfBuzz libraries and the Capella artwork the executable bundles
- [FIX] a single-file publish bundles the native Skia and HarfBuzz libraries, so the standalone executable rasterizes when it is moved away from the folder it was published into instead of failing with a missing-library error
- [FIX] an export that cannot load the native rasterizer reports what is missing as a problem to act on rather than as an unexpected crash with a stack trace

## [1.0.0] - 2026-07-10

### Auriga

- Initial Release

### Auriga.Xmi

- Initial Release

### Auriga.Extensions

- Initial Release
