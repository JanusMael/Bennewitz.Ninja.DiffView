# AGENTS.md — `fixtures/`

The inputs the tests and the demo read, compared byte for byte. `.gitattributes` marks the whole tree
`-text`, so git never normalises a line ending here: a file stays exactly as its test expects it, which
for text is LF.

| Path | What it is | Read by |
|---|---|---|
| `api/sidebyside.txt`, `api/viewer.txt` | The editor's and the viewer's reachable public surface | `SurfaceGateTests.SideBySideDiffView_reachable_surface_matches_the_committed_baseline`, `SurfaceGateTests.DiffViewer_reachable_surface_matches_its_allow_list` |
| `automation-ids.txt` | Every `AutomationId` a harness searches for | `AccessibilityCoverageTests.Every_id_a_harness_searches_for_is_the_one_the_fixture_pins`, `HostingGuideTests.The_guides_id_table_names_exactly_the_ids_the_fixture_pins` |
| `fonts/` | DejaVu Sans Mono and its licence: the font every rendered frame is drawn in, linked into both Avalonia test projects | `HeadlessTestApp.Initialize` |
| `small/` | The committed small pair: the input of the Core tests and the presenter tests, and what the demo shows when no file is named | `Fixtures` in `DiffView.Core.Tests`, `PresenterHost`, `DiffView.Demo.csproj` |
| `json/` | A JSON pair for the composite's tests | `CompositeHost` |
| `locales/` | A neutral and a made-up locale's `.resx`, for the parity checks | `LocaleParityTests` |
| `test-runs/` | Test runs' logs: a healthy one and an aborted one, and `*-ci-*.log`, as `dotnet test` writes them on a CI runner, escapes and all | `CatchCrashTests`, `MutateGatesTests` |
| `windows/`, `x11/` | What UI Automation and the X11 tools printed, captured from the real tools | `DriveDemoTests` |
| `mutations/` | The proof harness's own fixtures: sets, pins and test files shaped like a real set's; and `restore-after-revert/`, a test project outside the solution that pins a package of its own, behind shields of its own as `reference/`'s checkouts are, run with `set-restore-after-revert.json` in a copy whose root the set's paths name | `MutateBehaviourTests`; `RestoreAfterRevertTests` for `restore-after-revert/` and its set |
| `moved-text/` | An old file and the sets of new files it is moved into, each set losing, re-wrapping or moving one thing, with the declarations such a move carries | `MovedTextTests` |

## Rules

| Rule | Why | Guarded by |
|---|---|---|
| A change to a control's public surface made on purpose regenerates its `api/` file in the same change | After the first publish, a member that vanishes with the gate green is the break | `SurfaceGateTests` |
| An `AutomationId` renamed, added or removed edits `automation-ids.txt` in the same change | A renamed id passes every other gate while every harness searching for the old one finds nothing | root `AGENTS.md` §1 |
| ⛔ `mutations/` holds fixtures and never a committed set: `MutateBehaviourTests` reads this directory and the script's built-in set, `RestoreAfterRevertTests` reads `restore-after-revert/` and its set, and neither reads a set under `tests/` | A test reading the harness's own set is killed by every mutation of it, and its declared kill proves nothing | root `AGENTS.md` §5 |

## Tests

- ⛔ **The harness's own set, `tests/DiffView.Avalonia.Tests/Mutations/mutate-behaviour.json`, never runs from
  `scripts/mutate-behaviour.cs` itself, and nor does `restore-after-revert.json` beside it**: the tests each judges
  run `dotnet run` on that file, which rebuilds the binary a harness started from it is running from — locked on
  Windows — so every test would go red and every mutation read as killed. A dry run notes it and a run refuses it; run
  either set with `--parallel` or from a copy of the script. ⛔ **And no test of the harness reads that set**: while
  one of its mutations is in place that mutation's own edit no longer applies, so a check of the set fails and a test
  reading it is killed by every mutation of it, its declared kill proving nothing. `MutateBehaviourTests` reads no
  committed set, only `fixtures/mutations/` and the script's built-in one — `set-edits-its-runner.json` is the shape
  of the harness's own set without its edits — and it was the set's one green mutation, going red, that found the test
  which did not. `RestoreAfterRevertTests` reads no committed set either, only `restore-after-revert/` there and its
  set.
