# 00042 — DiffView takes the family's conventions as they stand

> Status: **approved 2026-12-30**. Supersedes nothing.

DiffView pins the newest release of every library of the family it consumes. On 2026-12-30 each was read at that
version, for what it asks of a consumer, together with Templates' repository conventions:

| Source | Read at | What DiffView takes from it |
|---|---|---|
| Templates | `47657e3`, release `2026.4.1227` | `repo-conventions.cs`, `release-target.cs`, `assert-packages.cs`, the reference kit, `bbpkg`'s workflows |
| Inspections: CodeQuality | `codequality/v2026.4.1224` | the analyzers, in every project |
| Inspections: XamlQuality and the `theme-audit` tool | `xamlquality/v2026.4.1224` | the markup gates, the theme audit |
| Inspections: AssemblyQuality | `assemblyquality/v2026.4.1126` | the assembly gates |
| AutoVersioning | `v2026.4.1202` | the version stamp, in every project |
| AppKit: AppServices.Avalonia | `appservices/v2026.4.1210` | AgentBaseline's theme switch |
| ClaudeForge: LayeredEditors.Avalonia.Diagnostics | `1.0.1` | the demo's and AgentBaseline's logging |

`repo-conventions check` conforms at token and admin depth, run from Templates' current script, which is
byte-identical to DiffView's copy, as are `release-target.cs` and `assert-packages.cs`. A local pack of the solution
passes `assert-packages`. What remains is four things the packages ask for, six Brian chose on 2026-12-30, and one he
deferred.

## 1. Decisions

| # | Decision | Whose | Why |
|---|---|---|---|
| 1 | **CI packs on every push.** A job, `pack`, fetches the reference sources, fills the local feed, packs the solution in Release at `0.0.0-ci` and runs `assert-packages` over what it packed | Templates' `bbpkg` and Inspections both do | Today only the release packs, so a packaging mistake is found with the tag already pushed. Measured on this machine: 17 s to pack the solution, 3 s to assert; the job adds a restore and a cold build |
| 2 | **`pack` becomes a required check once it is green on `main`.** A second change adds it to `repository.json`'s `requiredChecks`, `repo-conventions apply` runs from that branch with Brian's login, and the change merges with `pack` already required | Brian, 2026-12-30 | Required in the first change, that change's own pull request would wait on a check `main` has never reported |
| 3 | **The release build is given one stamp**: `-p:BuildTimestamp=$(date +%Y%m%d%H%M%S)` beside its `/p:Version=`, in the form AutoVersioning's README gives | AutoVersioning's README, ⛔ *pass `-p:BuildTimestamp` on any build whose version must be uniform* | Each project otherwise takes the time as it is evaluated, and AutoVersioning measured assemblies a minute apart inside one build. The stamp is the building machine's local time, whose zone the generator records, so it is not given as UTC. The pack and both test steps are `--no-build`, so they carry the build's stamp |
| 4 | **The gates of `BNAQ1001`, `BNAQ1002` and `BNAQ1004` assert `Skipped` empty**, with the entries in the message, ahead of their findings | AssemblyQuality's *Trusting a clean result* | A rule that could not load a type reports clean over what it did load. Each guard is proven by a mutation planting a public signature in the model that names a type from an assembly it is compiled against and that is absent at run time: Inspections' own `Orphan` fixture, in DiffView's tree, referenced with `Private="false"` and `PrivateAssets="all"` so that it is neither copied nor passed on to the projects above. Should the probe reach the test output all the same, the three guards do not land unproven: that comes back to Brian |
| 5 | **`BNXQ1022` runs as a gate**, in `SilentFailureTests` over `src`'s markup: no findings, and a floor well under the 1,059 entries it reads, as `BNAQ1004`'s `ShadowFloor` is | Brian, 2026-12-30 | `<DynamicResource x:Key="B" ResourceKey="T"/>` builds, and `{DynamicResource B}` throws `InvalidCastException`. All 1,059 entries are the aliases of the two compat dictionaries `theme-audit compat` writes, 1,019 in Fluent's and 40 in Simple's, and the hand-written markup holds none, so the gate holds what the tool writes, and a floor at the population would move with every theme release |
| 6 | **`BNAQ1010` runs as a gate** over the library and the demo, with the confinements below, `Skipped` empty, and a positive control read through `ConfinedUseRule.Read` for each confinement something uses today. A confinement nothing uses yet is forward cover, and a name of one that resolves to nothing lands in `Skipped`. The gate is a class of its own and a gate file of its own, and reads once: its findings are the reading's uses that are not allowed | Brian, 2026-12-30, to adopt it; the confinements are what the compiled assemblies were measured to hold | It writes down §4's unwritten rule that `DiffBrushes` is the palette. Measured over the compiled assemblies on 2026-12-30: every use is where the table allows it, and nothing is skipped. Two passes took 17 s, start-up included, which in `AssemblyQualityTests` every mutation of that class would pay |
| 7 | **The `theme-audit` tool is pinned in `.config/dotnet-tools.json`** at XamlQuality's pin, and a test fails when the two versions differ. The README and `theme-audit.json` say `dotnet tool restore`, then `dotnet theme-audit …` | Brian, 2026-12-30 | Installed `--global`, the tool a contributor runs is whatever they installed last, while the tests read the library at the pin; a release has moved the report's digests before (`2026.4.1216` moved three) |
| 8 | **`BNCQ1002` names DiffPlex**: `bennewitz_ninja_codequality.BNCQ1002.namespaces = System.Text.Json.Nodes, Newtonsoft.Json.Linq, DiffPlex` in the root `.editorconfig` | Brian, 2026-12-30 | The list **replaces** the defaults, so it names them too. The build then refuses a DiffPlex type on a public surface, as `BNAQ1002` does in the gate. The plain leak becomes a build kill naming `BNCQ1002`, and the same leak behind a suppression becomes the gate's kill, as `BNCQ1001`'s and `BNCQ1004`'s already are. The gate's DiffPlex control takes a suppression with its reason, as its stock control has; by grep it is the only public signature outside the model that names DiffPlex, and the build is what confirms it |
| 9 | **CI's macOS job is run again once when GitHub found it no machine**: Inspections' `rerun-dropped-macos.yml`, watching the workflow `CI` and the job `Build & Test (macos-latest)`, and a test that both names are ones `ci.yml` gives | Brian, 2026-12-30 | A dropped job is cancelled after 15 minutes with no step run, and CI fails with nothing wrong. The workflow never runs a job that ran a step again, and acts on a first attempt only. Renamed in `ci.yml` and not here, it would never run and say nothing, which the test is for |
| 10 | **Two stale comments are corrected** | measured | `Directory.Build.props` says five sites are suppressed; there are eight, with ten findings. `Directory.Packages.props` says `BNXQ1012` to `BNXQ1021` run nowhere; `BNXQ1012` and `BNXQ1021` do, since item 64 |
| 11 | **The apps' start and exit lines are left to a plan of their own**, with the logging move plan 00032 parked, to be taken up near term | Brian, 2026-12-30: *"I want to address that plan near term and revisit 'no exit line on SIGTERM' in that plan, I would prefer to log on SIGTERM if possible"* | Templates' *Log lines* has the shared entry point write `[App.Start]` and `[App.Exit]`, and an app write neither. Both apps write them by hand, with `app=` unquoted, the build's stamp for the version and no line on SIGTERM. AppServices `1210`'s `AppMain.RunDesktop` writes `[App.Exit] signal=SIGTERM`, so what Brian prefers is possible. Recorded as an open item |

### The confinements of decision 6

| Confinement | Allowed in |
|---|---|
| Constructing `Avalonia.Media.SolidColorBrush` and `Avalonia.Media.Immutable.ImmutableSolidColorBrush`; `Avalonia.Media.Color`'s `Parse`, `FromArgb`, `FromRgb` and `FromUInt32`; any member of `Avalonia.Media.Colors` | `DiffBrushes`; in markup, the two palettes, `DiffView.Tokens.axaml` and `DiffView.Tokens.ColorBlind.axaml`, and the two dictionaries `theme-audit compat` writes, `FluentKeys.Semi.axaml` and `SimpleKeys.Semi.axaml` |
| Any member of `Avalonia.Media.Brushes` | `DiffBrushes`, and the presenter's constructor, which makes the selection and the caret transparent |
| `TryFindResource`, `FindResource`, and `IResourceNode.TryGetResource` on any type that has it | `DiffBrushes.Resolve`, and the presenter's constructor, which finds its text area's theme |
| Constructing a `Window` or a type derived from one | nowhere, but a type the scanned assemblies declare: the demo's `MainWindow` |

The compiled reading found what each row allows and nothing else: 29 parses in `DiffBrushes`' static constructor,
brushes and colours made in the four markup files and nowhere else in markup, two lookups by name, two transparent
brushes in the presenter, and the demo's one window.

### Dismissed

- **`pack` required in the first change**: its own pull request would wait on a check no run of `main` has reported.
- **`BNAQ1010` over colours alone**: Brian chose all three confinements.
- **The tool manifest without a test**: the two versions would part on the next pin move without a word.
- **`BNCQ1002` left at its defaults**: it was declined because the gate's mutations would become build kills, and the
  suppressed twin answers that.
- **The apps on `AppMain.RunDesktop` in this change**: it widens a change about the libraries into the apps, and splits
  the logging move in two.
- **A floor at `BNXQ1022`'s population**: it would move each time `theme-audit compat` rewrites a dictionary.

## 2. Scope

**In**: `.github/workflows/ci.yml`, `release.yml` and a new `rerun-dropped-macos.yml`; `.github/repository.json` in
the second change; the root `.editorconfig`; the two comments; `.config/dotnet-tools.json`, the README's and
`theme-audit.json`'s commands; `AssemblyQualityTests`, `SilentFailureTests`, a new gate class for `BNAQ1010`, and one new test class for the
workflows and the tool pin; the mutations in `scripts/mutate-gates.cs` and one new proof set; the records.

⚠ **The root's instruction files are within 815 bytes of the 189 KB `repository.json` records, and only the maintainer
raises that record.** The rows this plan adds go to `.github/AGENTS.md` and `tests/AGENTS.md`; the root `AGENTS.md`
takes only edits to rows it already has, and no net growth past that margin.

**Out**:

| What | Why |
|---|---|
| The apps' entry points and logging, the start line's version among them, which a Debug build has held to the day since AutoVersioning `2026.4.1116` | Decision 11 |
| LayeredEditors.Avalonia.Diagnostics' Trace sink, which renders `{Message}`, and its own lines, which are not in the family's form | The package is frozen at `1.0.1`, ClaudeForge having deleted its source, so only decision 11's logging move ends them |
| `Bennewitz.Ninja.Testing.Mutate`, which Inspections means DiffView's harnesses to move to | Unpublished |
| `BNAQ1010` over AgentBaseline | Its assembly is not one `DiffView.Avalonia.Tests` references, and its one window is its own `ReviewWindow` |
| Avalonia `12.2.2` and Semi `12.2.0`, which Templates' `bbavalonia` and Inspections are on | A dependency move, with frame baselines to read again |
| The apps' DBus filter, which compares a type's name to `Tmds.DBus.Protocol.DBusException`, a type `0.94.1` does not define | A defect in both apps, for a change of its own |
| xunit 4, and plain `Avalonia.Headless` | Open item 45's |
| `BNXQ1001`, `BNCQ1018`, `ResourceKeyAttribute`, `BNAQ1006` | Decisions already recorded stand |
| Library files, the split of the root `AGENTS.md`, §8's wording | Plan 00041's |
| `repo-conventions.cs`, `release-target.cs`, `assert-packages.cs` | Templates' own, and identical to its head |
| Inspections' records of DiffView, which name `2026.3.928` and read the tree at `bf6b734` | Inspections' to change; named in this work's report to the DiffView session |

## 3. Steps

Each step lands on `claude/family-conventions-037e6d`, and every guard it adds is proven by a mutation that makes that
guard the first assertion to fail.

| # | Step | Verified by |
|---|---|---|
| 1 | This plan, approved, committed alone | the commit |
| 2 | The two comments (decision 10) | a build |
| 3 | The `pack` job, the release's stamp and the rerun workflow (decisions 1, 3, 9), with a test class that reads `ci.yml`, `release.yml` and `rerun-dropped-macos.yml`, and a proof set for it with a green mutation | the set run in full: each red mutation killed by its declared test in its declared words, the green one green; `pack` and `assert-packages` passing locally as the job runs them. The rerun workflow runs only from `main`'s copy and only when GitHub drops the job, so nothing exercises it before then: the test holds the names it reads |
| 4 | The tool manifest and the commands that use it (decision 7), its test in the same class and set | `dotnet tool restore`, then `dotnet theme-audit report` leaving `docs/theme-audit.md` unchanged; the set as in step 3 |
| 5 | `Skipped` on the three `AssemblyQuality` gates (decision 4) | the gates green; the planted orphan tripping each of the three first, its probe assembly shown absent from the test output |
| 6 | `BNCQ1002` names DiffPlex (decision 8) | the solution building with warnings as errors; the plain leak killed by the build naming `BNCQ1002`, its suppressed twin by the gate |
| 7 | `BNXQ1022`'s gate (decision 5) | green, with what it inspected in the record; a mutation blinding the scan and one planting a `<DynamicResource>` entry, each tripping its guard first |
| 8 | `BNAQ1010`'s gate (decision 6), in a class and a gate file of its own | green with nothing skipped, and its run time in the record; a planted colour, brush, lookup and window outside what is allowed, each a finding, and a mutation per positive control and per subject guard, each tripping it first |
| 9 | The proofs | a full `mutate-gates --parallel 4`; `mutate-behaviour --owed main --parallel 4`; the whole suite in `en-US` and `de-DE`, each judged by `catch-crash --check <log> --expect auto`; `repo-conventions check` |
| 10 | The records: `PROGRESS.md` item 71 for this plan and item 72 for decision 11; a `DECISIONS.md` entry for each of Brian's decisions; `CHANGELOG.md`'s Unreleased; the rows of `.github/AGENTS.md` and `tests/AGENTS.md` | `repo-conventions check`, the root within its record |
| 11 | The pull request, bound, with Auto-fix on, merged when every job is green and counted what its twin counted | the merge |
| 12 | The second change: `pack` in `requiredChecks`, `apply` from its branch, then the merge (decision 2) | `repo-conventions check --admin` conforming on `main` |
