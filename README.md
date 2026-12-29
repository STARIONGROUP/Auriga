![Auriga — Capella models for .NET](https://raw.githubusercontent.com/STARIONGROUP/Auriga/development/assets/auriga-readme-emblem.png)

# Introduction

Auriga is a suite of dotnet libraries and tools for reading, manipulating and writing Eclipse Capella™ models. Capella is an open-source Model-Based Systems Engineering (MBSE) tool implementing the [Arcadia](https://mbse-capella.org/arcadia.html) method; its models are Ecore-based XMI. Auriga makes the Capella semantic model available as an in-memory .NET object graph, and builds on [ECoreNetto](https://github.com/STARIONGROUP/EcoreNetto) — it is a sibling of [uml4net](https://github.com/STARIONGROUP/uml4net) and [SysML2.NET](https://github.com/STARIONGROUP/SysML2.NET), and a part of `modeltopia`.

## Auriga

The core library: shared base types (`Auriga.Core`) plus two generated object models — the Capella semantic metamodel (`Auriga.Model.*`, the five Arcadia layers and common packages) and the Sirius/GMF diagramming metamodel (`Auriga.Diagram.*`). Combined with **Auriga.Xmi**, it reads and writes Capella models as an in-memory object graph.

## Auriga.Xmi

XMI readers for Capella semantic files (`.capella` / `.melodymodeller`) and Sirius diagram files (`.aird`), resolving intra-file and cross-file (`.capellafragment`) references into one graph, plus a writer that serializes back to Capella-faithful XMI. See [XMI Writer](https://github.com/STARIONGROUP/Auriga/wiki/Xmi-Writer).

A project can also be read from a zip archive without extracting it, asynchronously, and with a `CancellationToken`; see [Fragment Loading](https://github.com/STARIONGROUP/Auriga/wiki/Fragment-Loading). An invalid value or a duplicate ID stops the read with an `InvalidModelException`, unless `ReadInvalidModels` is set; see [Round-trip Validation](https://github.com/STARIONGROUP/Auriga/wiki/Round-trip-Validation).

## Auriga.Extensions

LINQ-style query extensions over the object graph — containment navigation, component/function allocation, ports, exchanges, and cross-layer realization. With a `ModelIndex` of the model they also give the derived features of the metamodel, such as the traces that arrive at an element, whose properties are always empty. See [Query Extension Methods](https://github.com/STARIONGROUP/Auriga/wiki/Query-Extensions).

## Auriga.Reporting

Renders a model's diagrams and tables to SVG, PNG/JPEG and Excel, over an intermediate `Diagram` model whose layout comes from the persisted Sirius/GMF geometry; only what the file leaves out, such as a default size, is filled in as Capella does. The services that measure text, route edges and place names can be replaced, and an export can be cancelled. Rendering degrades rather than throws; enable `Debug` logging to see what an export couldn't resolve. See [Sirius `.aird` Diagrams](https://github.com/STARIONGROUP/Auriga/wiki/Aird).

## Auriga.Validation

Checks a model against the design rules of Capella, the ones behind *Validate Model* in Capella, without Capella: completeness, well-formedness, integrity, and the consistency and justification of the transitions between the engineering levels. Each result names the rule, its severity, the element and what is wrong with it. The rules have the identifiers, severities and defaults of Capella, and can be switched on and off one by one or by category; `IModelValidator.Catalogue` lists them, and says for the few that are not supported why not. The diagram files are validated together with the model when their roots, the elements without a container that the `.aird` loader returns, are given to `IModelValidator.Validate` next to the project. See [Design Rules](https://github.com/STARIONGROUP/Auriga/wiki/Design-Rules).

## Auriga.Tools

The `aurigatools` command-line application exports the diagrams of a Capella model, and validates it, without writing any code, published as a [dotnet tool](https://learn.microsoft.com/dotnet/core/tools/global-tools):

```
dotnet tool install --global mbse.Auriga.Tools

aurigatools list "In-Flight Entertainment System.aird"
aurigatools export "In-Flight Entertainment System.aird" -o out --format svg,png --scale 2
aurigatools validate "In-Flight Entertainment System.capella" --details --output results.json
aurigatools rules --category design/completeness
aurigatools export project.zip --entry "MyProject"
```

`list` shows the diagrams and tables of a model, `export` writes them, `validate` checks the model against the design rules of Capella and ends with exit code 1 when it finds an error, and `rules` lists the rules. The model is an `.aird` or, for `validate`, a `.capella` file, the project folder, or a zip archive. See [Command Line](https://github.com/STARIONGROUP/Auriga/wiki/Command-Line) for the options and the exit codes.

Every release also attaches a standalone executable per platform (`aurigatools-<version>-win-x64.zip` etc.) — download, unzip, run, no .NET required. Each zip also holds `THIRD-PARTY-NOTICES.txt`, the license notices of everything the executable bundles, and from the release after 3.0.0 a CycloneDX SBOM of the executable. Each comes with a signed build provenance attestation, see [Build Provenance](#build-provenance-artifact-attestation).

## Auriga.CodeGenerator

A development-time tool, published as no package, that generates both object models above from the vendored `.ecore` files via [ECoreNetto](https://github.com/STARIONGROUP/EcoreNetto) and Handlebars templates. The generated code is committed and a CI drift guard regenerates it on every build. See [Auriga.CodeGenerator Design](https://github.com/STARIONGROUP/Auriga/wiki/Codegen-Design) and [Capella Metamodel HTML Report](https://github.com/STARIONGROUP/Auriga/wiki/Metamodel-Report).

# Getting Started

Install the packages from NuGet:

```
dotnet add package mbse.Auriga
dotnet add package mbse.Auriga.Xmi
dotnet add package mbse.Auriga.Extensions
dotnet add package mbse.Auriga.Reporting
dotnet add package mbse.Auriga.Validation
```

Load a Capella project, navigate the Arcadia layers, query it, and write it back:

```csharp
using System.Linq;

using Auriga.Extensions;
using Auriga.Xmi;

// 1) Load a project — pass the .capella / .melodymodeller file or the project directory.
//    Referenced .capellafragment files are discovered and resolved into one object graph.
var project = CapellaProject.Load("In-Flight Entertainment System/In-Flight Entertainment System.capella");

// 2) Navigate the Arcadia layers as first-class properties (null when a layer is absent).
var logical = project.LogicalArchitecture;
var physical = project.PhysicalArchitecture;

// 3) Query with LINQ and the Auriga.Extensions methods.
foreach (var component in logical!.QueryAllComponents())
{
    foreach (var function in component.QueryAllocatedFunctions())
    {
        // function.IsAllocatedTo(component) == true
    }
}

// Any element can walk its own subtree; combine with LINQ for ad-hoc queries.
var exchanges = project.Project!
    .QueryAllContainedElements()
    .OfType<Auriga.Model.Fa.IFunctionalExchange>();

// 4) Write the (possibly modified) model back to disk — the fragment layout is preserved.
var writer = XmiWriterBuilder.Create().Build();
writer.Write(project.Project!, "out/In-Flight Entertainment System.capella");
```

Read a model asynchronously, for example in a web application. A reader reads one model at a time, so create a loader
for each model with an `XmiReaderFactory`, which can be shared by the whole application:

```csharp
using Auriga.Xmi;

using var factory = new XmiReaderFactory();

// Cancelling the token stops the read with an OperationCanceledException.
var model = await factory.CreateCapellaModelLoader().LoadAsync("In-Flight Entertainment System", cancellationToken);
```

Render the diagrams of a Sirius `.aird` session to SVG, PNG and Excel:

```csharp
using System.Linq;

using Auriga.Reporting;
using Auriga.Reporting.Drawing;
using Auriga.Xmi;

using var reporting = ReportingBuilder.Create();
using var reader = XmiReaderBuilder.Create();
var session = reader.BuildAirdModelLoader().Load("In-Flight Entertainment System/In-Flight Entertainment System.aird");

var svgExporter = reporting.BuildSvgExporter();
var rasterExporter = reporting.BuildRasterExporter();

foreach (var diagram in reporting.BuildDiagramBuilder().BuildAll(session.Elements.Values))
{
    svgExporter.ExportToFile(diagram, $"out/{diagram.Name}.svg");
    rasterExporter.ExportToFile(diagram, $"out/{diagram.Name}.png", new RasterOptions { Scale = 2 });
}

// Tables export to Excel the same way, one worksheet per table.
var xlsxExporter = reporting.BuildXlsxTableExporter();
foreach (var table in session.Elements.Values.OfType<Auriga.Diagram.Table.IDTable>())
{
    xlsxExporter.Export(table, $"out/{table.Uid}.xlsx");
}
```

`DiagramReportGenerator` does all of this in one call. To replace one of its services, such as the palette or the
text metrics, give it a delegate that registers your own:

```csharp
using System.IO;

using Auriga.Reporting;
using Auriga.Reporting.Generators;

using Microsoft.Extensions.Logging.Abstractions;

// myTextMetrics is your implementation of ITextMetrics.
var generator = new DiagramReportGenerator(
    NullLoggerFactory.Instance,
    reporting => reporting.UsingTextMetrics(myTextMetrics));

generator.Generate(new FileInfo("In-Flight Entertainment System/In-Flight Entertainment System.aird"), new DirectoryInfo("out"));
```

Check a model against the design rules of Capella:

```csharp
using System;

using Auriga.Extensions;
using Auriga.Validation;
using Auriga.Xmi;

using var validation = ValidationBuilder.Create();
var validator = validation.BuildModelValidator();

var project = CapellaProject.Load("In-Flight Entertainment System/In-Flight Entertainment System.capella");

// The settings switch rules and categories on and off; without settings the defaults of Capella apply.
var settings = new ValidationSettings();
settings.DisabledCategories.Add("transition");
settings.EnabledRules.Add("DWF_D_32");

var report = validator.Validate(project.Project!, settings);

foreach (var result in report.Results)
{
    Console.WriteLine($"{result.Severity} {result.Rule.Id} {result.Message} ({ElementPath.Of(result.Element)})");
}
```

See [Sirius `.aird` Diagrams](https://github.com/STARIONGROUP/Auriga/wiki/Aird), [ContainerList Design](https://github.com/STARIONGROUP/Auriga/wiki/Containment-List), [Query Extension Methods](https://github.com/STARIONGROUP/Auriga/wiki/Query-Extensions),
[XMI Writer](https://github.com/STARIONGROUP/Auriga/wiki/Xmi-Writer) and [Design Rules](https://github.com/STARIONGROUP/Auriga/wiki/Design-Rules) for these APIs in depth.

# Code Quality

[![Quality Gate Status](https://sonarcloud.io/api/project_badges/measure?project=STARIONGROUP_Auriga&metric=alert_status)](https://sonarcloud.io/summary/new_code?id=STARIONGROUP_Auriga)
[![Code Smells](https://sonarcloud.io/api/project_badges/measure?project=STARIONGROUP_Auriga&metric=code_smells)](https://sonarcloud.io/summary/new_code?id=STARIONGROUP_Auriga)
[![Coverage](https://sonarcloud.io/api/project_badges/measure?project=STARIONGROUP_Auriga&metric=coverage)](https://sonarcloud.io/summary/new_code?id=STARIONGROUP_Auriga)
[![Duplicated Lines (%)](https://sonarcloud.io/api/project_badges/measure?project=STARIONGROUP_Auriga&metric=duplicated_lines_density)](https://sonarcloud.io/summary/new_code?id=STARIONGROUP_Auriga)
[![Lines of Code](https://sonarcloud.io/api/project_badges/measure?project=STARIONGROUP_Auriga&metric=ncloc)](https://sonarcloud.io/summary/new_code?id=STARIONGROUP_Auriga)
[![Maintainability Rating](https://sonarcloud.io/api/project_badges/measure?project=STARIONGROUP_Auriga&metric=sqale_rating)](https://sonarcloud.io/summary/new_code?id=STARIONGROUP_Auriga)
[![Reliability Rating](https://sonarcloud.io/api/project_badges/measure?project=STARIONGROUP_Auriga&metric=reliability_rating)](https://sonarcloud.io/summary/new_code?id=STARIONGROUP_Auriga)
[![Security Rating](https://sonarcloud.io/api/project_badges/measure?project=STARIONGROUP_Auriga&metric=security_rating)](https://sonarcloud.io/summary/new_code?id=STARIONGROUP_Auriga)
[![Technical Debt](https://sonarcloud.io/api/project_badges/measure?project=STARIONGROUP_Auriga&metric=sqale_index)](https://sonarcloud.io/summary/new_code?id=STARIONGROUP_Auriga)
[![Vulnerabilities](https://sonarcloud.io/api/project_badges/measure?project=STARIONGROUP_Auriga&metric=vulnerabilities)](https://sonarcloud.io/summary/new_code?id=STARIONGROUP_Auriga)

# Comparing the diagrams with Capella

`TestData/in-flight-entertainment-system/diagrams` holds the diagrams of the In-Flight Entertainment System model as exported from Capella. [`tools/CompareDiagrams.cs`](tools/CompareDiagrams.cs) renders the same model with `Auriga.Reporting` and writes a page that shows each diagram next to its Capella export:

```bash
dotnet run tools/CompareDiagrams.cs
```

Open `diagram-comparison/index.html` in a browser. To see what a change does to the diagrams, keep the renders from before it and pass them in the next run; the page then shows all three and lists the diagrams that changed:

```bash
dotnet run tools/CompareDiagrams.cs -- --output diagram-comparison/before
# make the change
dotnet run tools/CompareDiagrams.cs -- --before diagram-comparison/before/rendered
```

# Installation

The packages are available on NuGet under the `mbse.Auriga` prefix; the assembly names and namespaces are available as `Auriga.*`:

  - `mbse.Auriga` — the Capella object model (`Auriga.Model.*`) and the Sirius/GMF diagram object model (`Auriga.Diagram.*`)
  - `mbse.Auriga.Xmi` — the `.capella` / `.melodymodeller` / `.aird` readers and writers
  - `mbse.Auriga.Extensions` — queries over the object graph, the index of a model, and the derived features of the metamodel
  - `mbse.Auriga.Reporting` — the intermediate diagram model built from the persisted `.aird` layout, with SVG, PNG/JPEG and Excel exports
  - `mbse.Auriga.Validation` — the design rules of Capella, checked on a model that was read
  - `mbse.Auriga.Tools` — the `aurigatools` command-line application, installed with `dotnet tool install -g mbse.Auriga.Tools`

# Build Status

GitHub Actions are used to build and test the Auriga libraries.

Branch | Build Status
------- | :------------
Master | ![Build Status](https://github.com/STARIONGROUP/Auriga/actions/workflows/CodeQuality.yml/badge.svg?branch=master)
Development | ![Build Status](https://github.com/STARIONGROUP/Auriga/actions/workflows/CodeQuality.yml/badge.svg?branch=development)

# Documentation

Background and design documentation lives in the [Auriga wiki](https://github.com/STARIONGROUP/Auriga/wiki):

  - [Capella Metamodel Inventory](https://github.com/STARIONGROUP/Auriga/wiki/Metamodel-Inventory) — the `.ecore` files, the inter-package dependency graph, and the v1 code-generation scope
  - [Sirius Metamodel Inventory](https://github.com/STARIONGROUP/Auriga/wiki/Sirius-Metamodel-Inventory) — the same inventory for the Sirius/GMF diagramming `.ecore` files behind the `.aird` representation model
  - [Arcadia Notes](https://github.com/STARIONGROUP/Auriga/wiki/Arcadia-Notes) — the layer, allocation, realization, and containment conventions the public API must respect
  - [ECoreNetto Validation](https://github.com/STARIONGROUP/Auriga/wiki/ECoreNetto-Validation) — proof that ECoreNetto loads the full Capella metamodel with fully resolved references
  - [Sirius ECoreNetto Validation](https://github.com/STARIONGROUP/Auriga/wiki/Sirius-ECoreNetto-Validation) — the same proof for the Sirius/GMF metamodel
  - [Auriga.CodeGenerator Design](https://github.com/STARIONGROUP/Auriga/wiki/Codegen-Design) — how the vendored `.ecore` files become the committed C# object model: the pipeline, the Handlebars templates, and the naming rules
  - [Fragment Loading](https://github.com/STARIONGROUP/Auriga/wiki/Fragment-Loading) — how a model split across `.capellafragment` files is loaded and its cross-fragment `href`s resolved; reading asynchronously, and from a zip archive
  - [Sirius `.aird` Diagrams](https://github.com/STARIONGROUP/Auriga/wiki/Aird) — the two parallel trees an `.aird` carries, how they pair into the intermediate diagram model, and what the rendering does and does not promise
  - [Capella Metamodel HTML Report](https://github.com/STARIONGROUP/Auriga/wiki/Metamodel-Report) — building and hosting the browsable metamodel report (`Auriga.CodeGenerator`, with Docker build scripts)
  - [Query Extension Methods](https://github.com/STARIONGROUP/Auriga/wiki/Query-Extensions) — the `Auriga.Extensions` LINQ query set for functions, components, ports, exchanges, and cross-layer allocation/realization, the index of a model and the derived features
  - [ContainerList Design](https://github.com/STARIONGROUP/Auriga/wiki/Containment-List) — the non-bypassable `Collection<T>`-based containment collection and its exclusive ownership: an element that is added somewhere else moves there
  - [XMI Writer](https://github.com/STARIONGROUP/Auriga/wiki/Xmi-Writer) — serializing the object graph back to Capella-faithful XMI (`Auriga.Xmi`), fragment layout, and the fidelity model
  - [Round-trip Validation Against Real Capella Models](https://github.com/STARIONGROUP/Auriga/wiki/Round-trip-Validation) — the round-trip validation harness, per-model results, and exactly how out-of-scope content (other versions, add-on viewpoints, diagrams) is handled
  - [Design Rules](https://github.com/STARIONGROUP/Auriga/wiki/Design-Rules) — checking a model against the design rules of Capella with `Auriga.Validation`: the settings, rules of your own, and the rules without a check
  - [Command Line](https://github.com/STARIONGROUP/Auriga/wiki/Command-Line) — the commands, options and exit codes of `aurigatools`

# Capella and Arcadia Documentation

Eclipse Capella™ is an open-source MBSE tool hosted by the Eclipse Foundation. It implements the Arcadia method, a structured engineering method for the definition and validation of complex systems architecture. Learn more at https://mbse-capella.org and https://eclipse.dev/capella/.

# Software Bill of Materials (SBOM)

As part of our commitment to security and transparency, this project includes a Software Bill of Materials (SBOM) in the associated NuGet packages. The SBOM provides a detailed inventory of the components and dependencies included in the package, allowing you to track and verify the software components, their licenses, and versions.

**Why SBOM?**

- **Improved Transparency**: Gain insight into the open-source and third-party components included in this package.
- **Security Assurance**: By providing an SBOM, we enable users to more easily track vulnerabilities associated with the included components.
- **Compliance**: SBOMs help ensure compliance with licensing requirements and make it easier to audit the project's dependencies.

You can find the SBOM in the NuGet package itself (`_manifest/spdx_2.2/manifest.spdx.json`, SPDX), which is automatically generated and embedded during the build process.

Starting with release 2.1.0, each [GitHub release](https://github.com/STARIONGROUP/Auriga/releases) also has a CycloneDX SBOM of all packages (`Auriga.<version>.cdx.json`), the packages themselves, and a signed attestation binding every `.nupkg` to that SBOM (see below).

# Build Provenance (Artifact Attestation)

Starting with release 2.0.0, the standalone `aurigatools` executables attached to each [GitHub release](https://github.com/STARIONGROUP/Auriga/releases) come with a signed [SLSA build provenance](https://slsa.dev/spec/v1.0/provenance) attestation. The attestation proves that the zip you downloaded, and the executable inside it, were built by the [release workflow](https://github.com/STARIONGROUP/Auriga/actions/workflows/nuget-release.yml) of this repository from the tagged commit, and that they haven't been modified since. It is signed through [Sigstore](https://www.sigstore.dev/) and stored with this repository's [attestations](https://github.com/STARIONGROUP/Auriga/attestations).

Verify a downloaded zip, or the executable unzipped from it, with the [GitHub CLI](https://cli.github.com/):

```
gh attestation verify aurigatools-2.1.0-win-x64.zip --repo STARIONGROUP/Auriga
```

The command fails if the file doesn't match an attestation created by this repository. The SHA256 of each zip is also listed in the release notes.

From the release after 3.0.0, each executable has a CycloneDX SBOM of its own (`aurigatools-<version>-<rid>.cdx.json`), attached to the release and held by the zip, that lists what the executable bundles: the NuGet packages, the Auriga libraries and the .NET runtime. A signed attestation binds the zip and the executable to it:

```
gh attestation verify aurigatools-x.y.z-win-x64.zip --repo STARIONGROUP/Auriga --predicate-type https://cyclonedx.org/bom
```

The NuGet packages attached to a GitHub release (from release 2.1.0) have a signed SBOM attestation, binding each package to the CycloneDX SBOM of the release:

```
gh attestation verify mbse.Auriga.x.y.z.nupkg --repo STARIONGROUP/Auriga --predicate-type https://cyclonedx.org/bom
```

From the release after 3.0.0, those packages have a signed build provenance attestation as well (the same command without `--predicate-type`).

nuget.org adds its own repository signature to every package it receives, which changes the file, so verify the `.nupkg` attached to the GitHub release; the integrity of a package downloaded from nuget.org is covered by that NuGet signature. The packages are built deterministically with [Source Link](https://github.com/dotnet/sourcelink), so the sources in the debug symbols map to the exact commit on GitHub.

Releases are immutable: once published, a release's files cannot be changed and its tag cannot be moved. See [SECURITY.md](SECURITY.md) for how to verify a release and how to report a vulnerability.

# License

The Auriga libraries are provided to the community under the Apache License 2.0.

Eclipse Capella™ is a trademark of the Eclipse Foundation. Auriga is an independent project and is not affiliated with or endorsed by the Eclipse Foundation.

# Changelog

Notable changes are recorded in [CHANGELOG.md](CHANGELOG.md), under `## [Unreleased]`, in the `### <PackageId>` subsection of the package they affect, as a `- [ADD]` (new capability), `- [FIX]` (corrected behaviour) or `- [CHG]` (changed or removed API) bullet. A change confined to the development-time tools (`Auriga.CodeGenerator`, `Auriga.Samples`), to tests or to documentation needs no entry.

The `<PackageReleaseNotes>` in each `.csproj` is **generated, not written**: the `Nuget-Release` workflow moves the `[Unreleased]` section under the version being released, writes each package's bullets into that package's `.csproj`, and builds the GitHub release body from the same section — so a published package carries exactly the notes of the release it belongs to. Editing those elements by hand has no lasting effect, since the next release overwrites them. The workflow takes a `dry_run` input that renders the release notes and stops, without committing, packing or publishing anything.

That rendering is done by [`tools/SyncReleaseNotes.cs`](tools/SyncReleaseNotes.cs), which the workflow invokes and which runs anywhere the .NET SDK does, so what a release will say can be checked before dispatching one:

```bash
dotnet run tools/SyncReleaseNotes.cs -- --version 1.1.0
```

It rewrites `CHANGELOG.md`, the six packable `.csproj` files and `RELEASE_NOTES.md` in the working tree and commits nothing, so `git diff` shows the whole of what a release would change, and `git checkout .` undoes it.

# Contributions

Contributions to the code-base are welcome. However, before we can accept your contributions we ask any contributor to sign the Contributor License Agreement (CLA) and send this digitally signed to s.gerene@stariongroup.eu. You can find the CLA's in the CLA folder.

[Contribution guidelines for this project](.github/CONTRIBUTING.md)
