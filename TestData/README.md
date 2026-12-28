# Test Fixtures

**Issue:** [#4](https://github.com/STARIONGROUP/Auriga/issues/4)

Capella model fixtures for reader, writer, and round-trip tests. Layout follows the EcoreNetto/uml4net `TestData` convention: one directory per fixture, each with its license text and the provenance recorded here. The one fixture without a license is [`hubble-space-telescope/`](hubble-space-telescope), see below.

Each obtained fixture is committed as the **complete Capella project set**: semantic files (`.capella`/`.melodymodeller`, `.capellafragment`), the `.aird`/`.airdfragment` representation files, the `.afm`/`.project` sidecars, and any referenced image resources. The `.aird`/`.airdfragment` diagram files are read into the Sirius object model (issue #64) and written back with a semantic round-trip regression (issue #60), and are also kept so the fixtures open unmodified in the Capella tool. Note that the Level Crossing Traffic Control `.aird` is ~37 MB and the In-Flight Entertainment System `.aird` ~20 MB; the Level Crossing `.aird` carries an illegal raw `U+001A` control character, so the `.aird` round-trip suite skips it as un-parseable XML.

| Fixture | Capella version | License | Purpose |
| --- | --- | --- | --- |
| [`minimal/`](minimal) | 7.0.0 nsURIs | Apache-2.0 (this repo) | First reader target: smallest well-formed model |
| [`coffee-machine/`](coffee-machine) | **6.0.0** | Apache-2.0 | py-capellambse demo model; the different-version fixture — reads via version-tolerant resolution, read-only in v1 (out of round-trip scope) |
| [`in-flight-entertainment-system/`](in-flight-entertainment-system) | 7.0.0 nsURIs (saved by 7.0.1) | EPL-2.0 | Official Capella sample; large realistic model, all five Arcadia layers |
| [`fragmented-sysmodel/`](fragmented-sysmodel) | 7.0.0 nsURIs (saved by 7.0.1) | EPL-2.0 | Model split across four `.capellafragment` files; exercises cross-fragment `href` resolution |
| [`Crowd_Surveillance_System_in_DARC/`](Crowd_Surveillance_System_in_DARC) | 7.0.0 nsURIs | EPL-2.0 | Official Capella sample; exercises the **Cybersecurity** add-on viewpoint (now vendored, so it round-trips) |
| [`Level Crossing Traffic Control/`](Level%20Crossing%20Traffic%20Control) | 7.0.0 nsURIs | EPL-2.0 | Official Capella sample; large model (~1.5 MB semantic, ~37 MB `.aird`) |
| [`library-workspace/`](library-workspace) | 6.0.0 nsURIs | Apache-2.0 (this repo) | Hand-authored: a client project referencing a sibling **library** project by a `platform:/resource` href (issue #68) |
| [`aida-single-model/`](aida-single-model) | 7.0.0 nsURIs | **CC BY-SA 4.0** | IRT Saint Exupéry AIDA study case, monolithic; the only fixture loading the **Requirements**, **CapellaRequirements** and **Basic Requirement** viewpoints at once; largest `.aird` here (~81 MB) |
| [`aida-split-models/`](aida-split-models) | 7.0.0 nsURIs | **CC BY-SA 4.0** | Same study case split into six independent projects (extended-enterprise context); one project's `.project` name differs from its folder name |
| [`capella-library-chain/`](capella-library-chain) | 7.0.0 nsURIs; the library it references 5.0.0 | EPL-2.0 | Capella test models: a **library** that references another library through a `libraries:LibraryReference`; the project-header fixture |
| [`hubble-space-telescope/`](hubble-space-telescope) | 7.0.0 nsURIs | **None stated** | Publicly available sample by Rémy Drouin; small model with 27 diagrams across four of the Arcadia layers |

## minimal/

`minimal.melodymodeller` — hand-crafted for this repository (Apache-2.0, see the repo [LICENSE](../LICENSE)). A single-file project containing only a Physical Architecture, authored against the serialization idioms of the official 7.x samples:

- `Project → SystemEngineering → PhysicalArchitecture` root chain
- `PhysicalFunctionPkg` with the root-function convention (`Root Physical Function` + two leaf functions), `FunctionInputPort`/`FunctionOutputPort`, and a `FunctionalExchange` owned by the common ancestor function
- `PhysicalComponentPkg` with the root-component convention (one non-actor `PhysicalComponent` + its `Part` as siblings), NODE and BEHAVIOR components, the Component/Part duality (`ownedFeatures` Parts with `abstractType` back-references), `ComponentFunctionalAllocation` of both leaf functions onto the BEHAVIOR component, a `PartDeploymentLink` (nested `pa.deployment` namespace) deploying the software part onto the node part, and a `PhysicalLink` with a multi-valued `linkEnds` attribute between two `PhysicalPort`s
- Deliberately uses the legacy `.melodymodeller` extension (the samples use `.capella`) so both extensions are covered
- Semantic file only — as a hand-crafted fixture it has no `.aird`; a diagram-less model is itself a case the reader must accept

## coffee-machine/

From [DSD-DBS/coffee-machine](https://github.com/DSD-DBS/coffee-machine) (commit `db45166`), the demo model of [py-capellambse](https://github.com/dbinfrago/py-capellambse). Copyright DB Netz AG and contributors, Apache-2.0 ([LICENSE-Apache-2.0.txt](coffee-machine/LICENSE-Apache-2.0.txt)); the `*.license` files are the upstream REUSE sidecars. **Saved by Capella 6.0.0** — its nsURIs are `6.0.0`. The v1 reader is version-tolerant (it resolves packages by a version-stripped namespace match), so this model still **reads** into a fully resolved graph. It is nonetheless **read-only in v1** and excluded from the round-trip suite, because the writer always emits `7.0.0` namespaces — a round-trip would silently migrate the version. It is the different-version fixture; see the [Validation](https://github.com/STARIONGROUP/Auriga/wiki/Validation) wiki page.

## in-flight-entertainment-system/

The official Capella sample project, from [eclipse-capella/capella](https://github.com/eclipse-capella/capella) `samples/In-Flight Entertainment System` (tag `v7.0.1` — originally vendored from master commit `3153b93`, re-vendored from the release tag so the project opens in a released Capella 7.0.x without version-stamp complaints). EPL-2.0 ([LICENSE-EPL-2.0.md](in-flight-entertainment-system/LICENSE-EPL-2.0.md)). ~1.5 MB semantic model covering all five Arcadia layers, REC/RPL catalogs, state machines, functional chains, and rich HTML descriptions — the main realistic-scale reader/round-trip fixture. Includes the ~20 MB `.aird` and the `images/` folder referenced from element descriptions. The other official sample mentioned in the issue (System of Systems) is not in the capella git repository (it ships with product downloads); it can be added later if needed.

## fragmented-sysmodel/

`FragmentTestModel` from the Capella test suite, [eclipse-capella/capella](https://github.com/eclipse-capella/capella) `tests/plugins/org.polarsys.capella.test.fragmentation/model/FragmentTestModel` (tag `v7.0.1` — originally vendored from master commit `3153b93`, re-vendored from the release tag so the project opens in a released Capella 7.0.x). EPL-2.0 ([LICENSE-EPL-2.0.md](fragmented-sysmodel/LICENSE-EPL-2.0.md)). A `sysmodel.capella` root plus four semantic fragments under `fragments/`, referenced via relative hrefs such as:

```
href="fragments/SA-Data.capellafragment#fb7840a4-2ac6-46f2-9547-a3368dd320a0"
href="fragments/LA-Logical%20Functions-RLF-OA2-SysOA2_1.capellafragment#dc08ee20-..."
```

Note the **URL-encoded space (`%20`)** in the fragment file names — the reader's href resolution must URL-decode. The `sysmodel.aird`, the four `.airdfragment` files, and the `ressources/` icons (EPL-2.0, see `ressources/license.txt`) are included, so the fixture is the complete fragmented project as used by the Capella fragmentation test suite.

## Crowd_Surveillance_System_in_DARC/

The official Capella "Crowd Surveillance System in DARC" sample, downloaded from the Capella 7.0.0 sample models at <https://download.eclipse.org/capella/samples/7.0.0/> (`Crowd_Surveillance_System_in_DARC.zip`). EPL-2.0 ([LICENSE-EPL-2.0.md](Crowd_Surveillance_System_in_DARC/LICENSE-EPL-2.0.md)). ~0.5 MB semantic model that exercises Physical Architecture deployment (`PartDeploymentLink`s deploying software parts onto node parts). Includes the ~7.7 MB `.aird` and the `img/` folder referenced from element descriptions. The model also uses the **Cybersecurity** add-on viewpoint (`cybersecurity:CybersecurityConfiguration`). That viewpoint's metamodel is now vendored (`resources/ecore/Cybersecurity.ecore`, alongside the Mass and Basic Requirement add-on viewpoints), so the model reads into a fully resolved graph and this fixture is exercised by the semantic round-trip suite. It is the fixture that covers the Cybersecurity viewpoint end to end.

## Level Crossing Traffic Control/

The official Capella "Level Crossing Traffic Control" sample, downloaded from the Capella 7.0.0 sample models at <https://download.eclipse.org/capella/samples/7.0.0/> (`LevelCrossingTrafficControl.zip`; the French `LevelCrossingTrafficControl_fr` variant was not added). EPL-2.0 ([LICENSE-EPL-2.0.md](Level%20Crossing%20Traffic%20Control/LICENSE-EPL-2.0.md)). ~1.5 MB semantic model across the Arcadia layers, with the ~37 MB `.aird` — the largest fixture in this repository.

## library-workspace/

Hand-authored for this repository (Apache-2.0, see the repo [LICENSE](../LICENSE)), for issue [#68](https://github.com/STARIONGROUP/Auriga/issues/68) — Capella **library-project** references. Two minimal `.capella` projects laid out as an Eclipse workspace (sibling project folders), **not** a real Capella export:

- `library-client/` (declares project name `CapellaLibraryClient`) holds `client.capella`, whose `status` reference crosses into the library by a workspace-absolute href: `platform:/resource/CapellaLibraryFixture/library.capella#lib-literal-approved`.
- `capella-library/` (declares project name **`CapellaLibraryFixture`**) holds `library.capella` with the referenced `EnumerationPropertyLiteral`.

The fixture exercises the two things that make `platform:/resource` hrefs different from the relative fragment hrefs above: the target lives in a **sibling folder** outside the referencing project's root, and the project is named by its `.project` `<name>` (`CapellaLibraryFixture`), which deliberately **differs from the folder name** (`capella-library`) — so the target can only be found by reading the sibling's `.project`, through the workspace registry. Each project carries the Eclipse `.project` descriptor that supplies its declared name.

## aida-single-model/

The AIDA (Aircraft Inspection by Drone Assistant) study case, architecture version **V4.5**, from the IRT Saint Exupéry repository <https://sahara.irt-saintexupery.com/AIDA/AIDAArchitecture> (`Capella models/AIDA - single model`, branch `master`). AIDA is a Remotely Piloted Aircraft System — a quadcopter drone, control computer and remote control — published as a reference case representative of aeronautical complexity and criticality.

**Licensed CC BY-SA 4.0, not EPL-2.0 or Apache-2.0 like every other fixture here.** Copyright (c) 2016-2026 IRT AESE (IRT Saint Exupéry); contributors Pierre Virelizier, Tatiana Prosvirnova, Estelle Saez (initial contribution) and Romaric Demachy (V4.4/V4.5 system versions). The upstream notice is retained verbatim as [`Copyright`](aida-single-model/Copyright) and the licence text as [`LICENSE-CC-BY-SA-4.0.txt`](aida-single-model/LICENSE-CC-BY-SA-4.0.txt). See the **ShareAlike** note below before committing any derived or round-tripped copy of this model.

Vendored as the four files that make a complete Capella project — `AIDA.capella` (5.9 MB), `AIDA.aird` (81.4 MB), `AIDA.afm`, `.project`. The model is self-contained: the `.aird` lists only `AIDA.afm` and `AIDA.capella` as `semanticResources`, has no `platform:/resource` reference and no fragment, and all 9,398 `workspacePath` values resolve into Capella's own plugin bundles (`/org.polarsys.capella.core.sirius.analysis/description/images/*.svg`) rather than project-local images.

It is the heaviest and most viewpoint-dense fixture in the repository: 283 representation descriptors, 412 diagrams and ~82,800 GMF nodes in the `.aird`, and — uniquely — **three requirement metamodels in one model**, alongside the Mass viewpoint:

- `Requirements:*` (kitalpha Requirements VP 0.14.0) — 118 `Requirement`, 37 `Folder`, plus the attribute/enumeration machinery
- `CapellaRequirements:*` (Capella Requirements VP 0.14.0) — 116 `CapellaIncomingRelation` binding those requirements to Capella elements
- `org.polarsys.capella.basic.requirement:*` (Basic Requirement 1.0.0) — 19 `RequirementsPkg`, 18 `RequirementsTrace`, 17 `SystemFunctionalRequirement`

All three metamodels are vendored (`resources/ecore/Requirements.ecore`, `CapellaRequirements.ecore`, `Requirement.ecore`) and keyed apart by distinct nsURIs in `AutoGenNamespaceRegistry`, so they coexist rather than conflict. Upstream states the model needs Capella 7.0.0 with the PVMT, Diagram Styler, Basic Mass and Requirement add-ons; PVMT and Diagram Styler leave no trace in these files.

## aida-split-models/

The same AIDA V4.5 study case from the same repository (`Capella models/Extended enterprise split models`), split according to an extended-enterprise context: `AIDA/` holds the top-level model in which the sub-systems are black boxes, and the other five hold the detailed design of one sub-system each. Same **CC BY-SA 4.0** licence, copyright and contributors as above; see [`Copyright`](aida-split-models/Copyright) and [`LICENSE-CC-BY-SA-4.0.txt`](aida-split-models/LICENSE-CC-BY-SA-4.0.txt).

Six projects, each vendored as its complete four-file set (`.capella`, `.aird`, `.afm`, `.project`) — 24 files, 107.5 MB:

| Project | `.aird` | `.capella` | Viewpoints beyond core |
| --- | --- | --- | --- |
| `AIDA/` (top level) | 63.9 MB | 4.9 MB | Requirements, CapellaRequirements, Mass, Basic Requirement |
| `AIDA_flight_control_system/` | 31.2 MB | 2.0 MB | Mass |
| `AIDA_control_desk/` | 3.0 MB | 0.6 MB | — |
| `AIDA_remote_control/` | 2.0 MB | 0.6 MB | Basic Requirement |
| `AIDA_propulsion_unit/` | 1.9 MB | 0.5 MB | Mass |
| `AIDA_payload/` | 1.6 MB | 0.3 MB | Mass |

Despite the name, **"split" here is not fragmentation and not a library workspace**: there are no `.capellafragment`/`.airdfragment` files, no `platform:/resource` hrefs and no cross-project references at all. Each `.aird` names only its own `.afm` and `.capella`, so every project loads standalone. The split is organisational (one model per party in the extended enterprise), not a Capella-level linking mechanism.

The one structural detail worth a test: `aida-split-models/AIDA/.project` declares `<name>AIDA_top_level</name>`, which **differs from its folder name** `AIDA`. The other five match their folders. This is the same folder-name-vs-declared-name divergence that [`library-workspace/`](library-workspace) sets up deliberately for issue [#68](https://github.com/STARIONGROUP/Auriga/issues/68), occurring here in a real published model — so it is a natural regression case for any code that keys projects by directory name.

## A note on ShareAlike (both AIDA fixtures)

The AIDA fixtures are the first content in this repository under a **copyleft** licence. Two practical consequences, neither of which affects the Apache-2.0 status of the Auriga source code (the models are aggregated data, not linked code):

- **Attribution must survive.** Keep the `Copyright` notice, the licence file and this provenance section with the models; CC BY-SA 4.0 requires the notices be retained in redistribution.
- **Adaptations inherit the licence.** A modified AIDA model is adapted material and must itself be offered under CC BY-SA 4.0. This matters for the round-trip suites: if a *written-back* AIDA model is ever committed as an expected-output fixture, that output is an adaptation and carries the ShareAlike obligation. Reading the model and asserting on the in-memory graph does not create adapted material; committing a rewritten `.capella`/`.aird` does.

Upstream also asks, as a courtesy rather than a licence condition, to be told when AIDA is used as a study case (systems-engineering@irt-saintexupery.com).

## capella-library-chain/

Two library projects from the Capella test suite, [eclipse-capella/capella](https://github.com/eclipse-capella/capella) `tests/plugins/org.polarsys.capella.test.commandline.ju/model` (tag `v7.0.1`), vendored complete. EPL-2.0 ([LICENSE-EPL-2.0.md](capella-library-chain/LICENSE-EPL-2.0.md)).

- `sysmodelLibrary_Sub/` — a `capellamodeller:Library` whose `ModelInformation` carries one `LibraryReference`, written the way Capella writes it: `library="libraries:ModelInformation ../sysmodelLibrary_Super/sysmodelLibrary_Super.capella#ce38da41-…"` with `accessPolicy="readAndWrite"`. It is the fixture of a library, and of a model that references a library.
- `sysmodelLibrary_Super/` — the referenced library. Its model is the legacy `sysmodelLibrary_Super.melodymodeller` (5.0.0 nsURIs, with a `Capella_Version_1.4.0` comment); its `sysmodelLibrary_Super.capella` is an empty `xmi:XMI` document, so the reference above does not resolve to an element. That is how the upstream test suite ships it.

## hubble-space-telescope/

The HUBBLE Space Telescope sample model by **Rémy Drouin**, from [DROUINRemy/hubble-capella-sample](https://github.com/DROUINRemy/hubble-capella-sample) (commit `184c3de`), for issue [#120](https://github.com/STARIONGROUP/Auriga/issues/120).

**The model is publicly available, but its repository states no license.** The Apache-2.0 license of Auriga does not apply to it, and the copyright remains with the author. It is included unmodified, as a test fixture only; see [`ATTRIBUTION.txt`](hubble-space-telescope/ATTRIBUTION.txt).

Three files: `HUBBLE Space Telescope.capella` (0.2 MB), `.aird` (1.7 MB) and `.afm`. The upstream repository has no `.project` file, so Capella cannot import the folder as an existing project. The model uses only the core Capella viewpoint, has no fragments or libraries, and holds 27 diagrams.
