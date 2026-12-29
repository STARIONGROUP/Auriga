# Working in this repository

## Record every user-visible change in CHANGELOG.md

`CHANGELOG.md` is the source of truth for what each package contains. When a change alters what a
consumer of a package can see or do, add a bullet under `## [Unreleased]`, in the
`### <PackageId>` subsection of the package it affects — creating that subsection if the release
does not have one yet:

```markdown
## [Unreleased]

### mbse.Auriga.Reporting

- [ADD] hover tooltips on the rendered elements, emitted as the SVG group's title
```

Use `[ADD]` for a new capability, `[FIX]` for corrected behaviour, and `[CHG]` for a changed or
removed API. Write what a consumer gains or must change, not how it was implemented — one bullet per
change, in the same voice as the entries already there.

No entry is needed for a change confined to the development-time tools (`Auriga.CodeGenerator`, `Auriga.Samples`), to tests, or to documentation.

## Vulnerable packages fail the restore

`dotnet restore` fails on high and critical vulnerabilities (NU1903/NU1904) in any package, transitive
included, locally too (NuGetAudit in `Directory.Build.props`). Fix one by overriding the transitive
package: its version in `Directory.Packages.props` and a `PackageReference` in the project that brings
it in. See `SECURITY.md`.

## A release publishes the packages named under [Unreleased]

The `Nuget-Release` workflow releases exactly the packages that have a `### <PackageId>` subsection
under `## [Unreleased]`, each at the `<Version>` of its `.csproj`, so raise that `<Version>` in the same
pull request as the first entry of a release. Its first step fails the run, before anything is
committed, tagged or published, when a named package's version is already on nuget.org, when a
package's version is not on nuget.org but the package is not named, when a subsection names no
package, or when the release already exists. Run the workflow with `dry_run` to see that check and
the release notes without releasing anything.

## Never edit `<PackageReleaseNotes>`

That element is generated. `tools/SyncReleaseNotes.cs`, run by the `Nuget-Release` workflow
(`.github/workflows/nuget-release.yml`), moves the `[Unreleased]` section under the version being
released, writes each package's bullets into that package's `.csproj`, and renders the GitHub
release body from the same section; the workflow commits, packs and publishes what it produced.
Anything written into the element by hand is overwritten at the next release, and it will not appear
in the release notes — put it in `CHANGELOG.md` instead.

The packable projects are `Auriga`, `Auriga.Xmi`, `Auriga.Extensions`, `Auriga.Reporting`,
`Auriga.Validation` and `Auriga.Tools`; they are the only ones that carry the element. They are
published under the package IDs `mbse.Auriga`, `mbse.Auriga.Xmi`, `mbse.Auriga.Extensions`,
`mbse.Auriga.Reporting`, `mbse.Auriga.Validation` and `mbse.Auriga.Tools` (the `Auriga.` prefix is reserved on nuget.org by another publisher), and those
package IDs are the only names a changelog subsection can carry.

`dotnet run tools/SyncReleaseNotes.cs -- --version <semver>` performs the whole rewrite in the
working tree without committing anything, so what a release would say can be read from `git diff`
and undone with `git checkout .`. Use it to check a changelog edit; never commit its output.
