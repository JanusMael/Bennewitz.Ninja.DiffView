# AGENTS.md — `scripts/`

The tools. Each is a .NET file-based app, `<name>.cs`, with a `<name>.sh` and a `<name>.ps1` beside
it that run it from either shell, but for the three copied from Templates, `assert-packages.cs`,
`release-target.cs` and `repo-conventions.cs`, which have none and run as the template's workflows
run them, `repo-conventions.cs` with `dotnet run --file`. They compile with the root `Directory.Build.props`, so warnings are errors here
too, and the root `Directory.Build.targets` links no friend grants into them (`FileBasedProgram`).

| Tool | What it does | Run by |
|---|---|---|
| `assert-packages` | Checks the packages a pack produced against `packages.push`, reading each id from its `.nuspec`: every declared id packed, nothing else, and the README each carries linking only absolutely | the release, after its pack, the preflight's included |
| `catch-crash` | Judges a test run from its summary's outcome rather than its counts, or re-runs the suite until it catches an abort; `--expect auto` makes a total that is not the suite's a failure, though the run says it passed | CI and the release, after each run of the suite; anyone, after a test run |
| `drive-demo` | Drives the running demo: launch, key, click, drag, capture, hover, probe. `drive-demo-uia.ps1` is its UI Automation reader and `drive-demo-interactive.ps1` the attended pass, both Windows-only | by hand; root `AGENTS.md` §9 |
| `pack-diagnostics` | Packs ClaudeForge's diagnostics package into the local feed the demo restores from | CI, before every restore |
| `gen-strings` | Writes the neutral `Strings.resx` from `DiffViewStrings.EnglishDefaults` | after a string changes |
| `gen-locale-review` | Writes `docs/locale-review/<culture>.md`, and `--check` compares | after a translation changes |
| `gen-template-parts` | Rewrites `docs/template-parts.md`: runs the test that generates it and takes the file the test wrote, and moves nothing when it wrote none. `.sh` and `.ps1` only | after a template edit, or a bump that moves the reference |
| `measure-menu-width` | Each locale's widest menu entry against English's, in display columns | by hand |
| `moved-text` | Says that text moved out of one Markdown file lost nothing: names each sentence and table cell of the old file, read from a git ref or from disk, that none of the new files holds, and each moved sentence that points by place or by file at a neighbour it no longer has, and writes the ledger of where each block went | after a move of instruction text, plan 00041's among them |
| `mutate-gates` | Proves the static-analysis gates able to fail, and each CodeQuality rule that can fire in the solution alive there; `--guards` is its standing half, `--check` proves every mutation still applies, and `--read <log>` says what it reads in a captured test run | CI (`--guards`, `--check`), and a full run after any change to a gate file, a gated subject or a pin |
| `mutate-behaviour` | Proves behaviour tests able to fail, from the sets under `tests/*/Mutations/` | CI (`--check` over every set), and after a change a set owes, `--owed <ref>` |
| `release-target` | Resolves a release's version and tag from its tag or its dispatch, and its ids from `packages.push`, refusing a version that is not `YYYY.Q.MMDD` with its date's quarter, and one below the newest nuget.org lists for either id unless nuget.org lists that very version | the release, before it builds |
| `repo-conventions` | Checks, and applies, the family's repository conventions | CI's `conventions` job, the release, and the maintainer |
| `run-demo` | Runs the demo with its flags; `.sh` and `.ps1` only | by hand |

## Rules

| Rule | Why | Guarded by |
|---|---|---|
| **`repo-conventions.cs`, `release-target.cs` and `assert-packages.cs` are never edited here** | Each is a copy of the file of its name under `templates/bbpkg/scripts/` in Bennewitz.Ninja.Templates, where it is tested: a change is made there and copied back. `repo-conventions.cs` is identical in every family repository | `check --repo`, run from Templates, for `repo-conventions.cs`; review for the other two |
| A `.sh` is committed executable, `100755` | `core.fileMode` is false on the Windows box, so a new one commits `100644` unless it is marked with `git update-index --chmod=+x`; `git ls-files -s scripts` shows the mode | review |
| Nothing in the worktree is edited while `mutate-gates` runs, or `mutate-behaviour` outside `--parallel` | Each reverts what it mutates, and an edit outside its scope reads as a mutation's stray | root `AGENTS.md` §5 |
| ⛔ The harness's own set, and `restore-after-revert.json` beside it, never run from `mutate-behaviour.cs` itself | Their tests `dotnet run` that file, which rebuilds the binary a harness started from it runs from — locked on Windows | root `AGENTS.md` §5 |
| `reference/fetch-reference.cs` and `pack-diagnostics` run before any restore that includes the demo | The demo's `LayeredEditors.Avalonia.Diagnostics` comes from the local feed `NuGet.config` names, which `pack-diagnostics` fills | every job in `.github/workflows/ci.yml` |
