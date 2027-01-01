# AGENTS.md — `tests/`

| Project | What it tests |
|---|---|
| `DiffView.Core.Tests` | The diff model |
| `DiffView.Avalonia.Tests` | The controls headless, the demo, the gates over both shipped assemblies, the documents and the scripts |
| `AgentBaseline.Tests` | The consolidation tool, its window headless |

`Directory.Build.props` here filters the Linux-only frame baselines out away from Linux
(`ExcludeLinuxBaselines`). The rules the suite keeps are below and in `DiffView.Avalonia.Tests/AGENTS.md`; the root `AGENTS.md`'s §5
keeps what a session needs before it runs the suite or reads what a run printed.

## Rules

| Rule | Why | Guarded by |
|---|---|---|
| A run is judged by its summary's outcome, never by its counts: `scripts/catch-crash --check <log> --expect auto` | A host that dies mid-run prints `Failed!` with `failed: 0` and a short total, which reads as a pass; and a headless test whose setup throws is missing from a run that says `Passed!`, which only `--expect auto` sees | `CatchCrashTests.An_aborted_run_reporting_zero_failures_is_not_healthy`, `CatchCrashTests.A_short_run_is_not_healthy_even_when_the_summary_says_it_passed` |
| Every row of a theory is one xunit can write down: strings, numbers, enums | A theory with any other row is listed as one test and runs as one for each row, so the count refuses a whole run in which nothing is wrong | *Tests*, below |
| Each headless test application's builder ends in `ClaimingTheUiThreadFirst()`, and a test that awaits a dispatch to the session yields after it | A thread that reads the dispatcher as a test starts would take the UI thread, and that test goes missing; and a test left on the session's thread hangs the next `[AvaloniaFact]` | `HeadlessSetupTests`; *Tests*, below |
| Each headless test application adds `HeadlessToolTips.Off()` to its styles, so no window of a test opens a tooltip | A tooltip waits on the real clock and opens over the window, where it takes the click meant for what it covers: the find bar's Next lost its click that way on a loaded box and on no other | `HeadlessSetupTests.A_pointer_resting_on_a_control_opens_no_tooltip_in_a_test_window`; *Tests*, below |
| A test that compares a frame carries `[LinuxBaseline]`, and a test asserting English text carries `[EnglishChrome]` on the method | A frame is Linux's rendering, and CI runs the whole suite in German too | *Tests*, below, and `DiffView.Avalonia.Tests/AGENTS.md` |
| A behaviour test is proven able to fail from a committed set, `<project>/Mutations/<subject>.json`, and every set carries a green control | A green run is the only one in which a test failing under every mutation shows | `MutateBehaviourTests.A_set_with_red_mutations_and_no_green_one_is_refused_before_anything_runs` |
| ⛔ `DiffView.Avalonia.Tests/Mutations/mutate-behaviour.json` and `restore-after-revert.json` beside it never run from `scripts/mutate-behaviour.cs` itself | Their tests run that file, and Windows locks a running binary | root `AGENTS.md` §5 |
| A build is awaited, never pumped for: `CompositeHost.WaitForBuildAsync` | One layout pass lands a build only when the thread pool finished first: green on a fast desk, red on a slow runner | `DiffView.Avalonia.Tests/AGENTS.md` |
| A test that opens a window of its own puts every view in it on the hand-advanced clock before the window shows | A build landing after the close arms an auto-clear on the real clock that nothing disposes, and the host aborts mid-suite when it comes due on the pool thread running the UI loop | *Tests*, below |
| A gate over a rule that names what it could not read asserts `Skipped` empty, with the entries in its message, ahead of its findings: `BNAQ1001`, `BNAQ1002`, `BNAQ1004`, `BNAQ1010` and `BNXQ1021` | A rule that could not load a type or a reference reports clean over what it did load, so a clean result covers only what it read | each gate's `Skipped` guard, proven first to fail by `scripts/mutate-gates.cs`: an orphan project compiled against and absent at run time for the first three |
| `theme-audit` runs at the version of `Bennewitz.Ninja.XamlQuality` the tests read: `dotnet tool restore` from the root `dotnet-tools.json`, then `dotnet theme-audit …`, never a global install | The tests compare the committed audit with the library at its pin, and a release of the tool has moved the report's digests before | `FamilyConventionTests.The_theme_audit_tool_is_pinned_at_the_version_of_the_library_the_tests_read` |
| `ConfinementTests`, `BNAQ1010`'s gate, is a class of its own and reads once | Its reading takes about ten seconds, which every mutation of a class holding it pays | `scripts/mutate-gates.cs`' fifteen mutations of that class |
| A gate test's name begins with `Every_`, `The_`, `A_` or `No_` | `scripts/mutate-gates.cs` reads the tests that failed by those words, so a gate named otherwise fails unread and every kill of it comes back `wrong-killer` naming nobody: measured twice, by `BNAQ1005`'s gate and by `BNAQ1010`'s, first named `Colours_…` | every mutation of the gate, which reports it |

## Before you change a test here

**Before changing a test that drives the UI,** list the sections of the
[drivable-UI guide](https://github.com/JanusMael/Bennewitz.Ninja.Inspections/blob/main/docs/ai-drivable-ui.md),
then read the ones that bear on it:
`curl -fsSL https://raw.githubusercontent.com/JanusMael/Bennewitz.Ninja.Inspections/main/docs/ai-drivable-ui.md | grep -n '^## '`

Run in Bash, the command prints from GitHub and saves nothing. With `sed -n '<first>,<last>p'` in place of the
`grep`, it prints a section. A checkout of [Inspections](https://github.com/JanusMael/Bennewitz.Ninja.Inspections)
serves as well. A tool that reads web pages does not: it answers with a summary, and cuts a long file short.

## Tests

- Avalonia tests run serially (`xunit.runner.json`); a test that renders calls
  `TestLogSink.AssertNoWarnings` afterwards; a new headless test is proven able to fail before
  it is committed; `Perf` tests are excluded by default and `Reference` tests need the checkouts
  the `EnsureReferenceSources` target fetches.
- **Both headless test assemblies state the isolation they run under**, `[assembly: AvaloniaTestIsolation(AvaloniaTestIsolationLevel.PerTest)]`
  beside `AvaloniaTestApplication` in `HeadlessTestApp.cs` and `BaselineTestApp.cs`, because `BNCQ3004` asks that the
  choice be written. `PerTest` is the level both always ran under: ordinary tests share each assembly with the
  headless ones, and `PerAssembly` would hand them all one application.
- ⛔ **Under `PerTest` a headless test can be lost, and xunit 3.2.2 says nothing of it.** The session lets go of the UI
  thread as each test starts, and a thread that reads `Dispatcher.UIThread` or makes an Avalonia object before that
  test's setup takes it again owns it. The setup then throws before xunit has said that the test starts, and the test
  is missing from a run that passes, as every headless test is where the test application cannot be set up at all.
  `UiThreadClaim`, the last call of each test application's builder, takes the thread as the setup's first step and
  names a thread that got there first. It leaves under a microsecond of that moment and not none, so what notices is
  the count of what ran, `catch-crash --expect auto`'s (root `AGENTS.md` §5). It goes once AvaloniaUI/Avalonia#22021
  is mended, which the comment on the headless package's pin says to look for. Tests
  `HeadlessSetupTests.The_test_application_can_be_set_up`, an ordinary test because the error of one is kept,
  `HeadlessSetupTests.The_setup_of_a_headless_test_claims_the_UI_thread`,
  `HeadlessSetupTests.The_claim_comes_before_the_first_step_of_the_setup` and
  `HeadlessSetupTests.A_setup_that_finds_the_UI_thread_taken_names_the_thread_that_took_it`; `DECISIONS.md`, *A
  headless test that goes missing fails the run*.
- ⛔ **A test that awaits a dispatch to the headless session yields after it**, `await Task.Yield()`, whatever the
  dispatch did: its task completes on the session's thread and the test goes on there, and the next `[AvaloniaFact]`
  blocks that thread waiting for itself. `ConfigureAwait`, `ForceYielding` among its options, does not leave it.
- ⛔ **No window of a test opens a tooltip.** A view's clocks are the test's to advance, and Avalonia's own timers are
  not: they run on the real clock, and `Dispatcher.ExecuteJob` promotes every `DispatcherTimer` that has come due after
  each job it runs, so a test's own `RunJobs()` fires one once enough wall time has passed, which is the box's speed
  and not the test's. A tooltip is the timer that changes what a test does. `ToolTipService` arms `ToolTip.ShowDelay`,
  400 ms, when the pointer comes to rest on a control with a tip, a repaint under a pointer that has not moved
  included, so a click arms the tip of what it clicked; and the headless platform draws popups in the window's
  overlay, the tip 20 px below the pointer, where a press meant for what lies under it hits the tip instead.
  `InteractionLogTests.The_find_bars_acts_are_written_and_its_query_only_as_its_length` lost its click on Next that
  way, to the Match case toggle's tip, on a loaded box and on no other. `HeadlessToolTips.Off()`, a style setting the
  inherited `ToolTip.ServiceEnabled` false on every `Window`, is in both test applications, and a test that asks about
  a tip reads `ToolTip.GetTip`, which the service being off leaves alone. Test
  `HeadlessSetupTests.A_pointer_resting_on_a_control_opens_no_tooltip_in_a_test_window`; `DECISIONS.md`, *A test
  window opens no tooltip*. The general lesson is Inspections', *In a headless test a tooltip opens on the real clock,
  and takes the next click*, in its
  [Avalonia gotchas](https://github.com/JanusMael/Bennewitz.Ninja.Inspections/blob/main/docs/avalonia-gotchas/headless-input.md).
- **Every row of a theory is one xunit can write down** — strings, numbers, enums and the like. A theory with a row it
  cannot write down is listed as one test and runs as one for each row, so the count refuses a whole run in which
  nothing is wrong. `catch-crash` says to look there when more tests ran than were listed. Test
  `CatchCrashTests.A_run_of_more_tests_than_were_listed_is_refused_for_what_can_cause_it`.
- ⛔ **A test that opens a window of its own puts every view in it on the hand-advanced clock before the
  window shows**, as `CompositeHost`, `InlineHost`, `ViewerHost` and AgentBaseline's `ReviewHost` do. A
  view's `StatusController` takes the view's `TimeProvider` when it is built, a finished build arms a
  success's auto-clear on it, and a build that lands after the window closes builds a controller nothing
  will dispose, the residue `DECISIONS.md` accepts. On the real clock that timer comes due on a pool thread,
  and the headless host runs its UI loop on one: when the two coincide, `StatusController.DispatchToUiThread`
  runs the clear inline, `DiffStatusStrip.State` fails `VerifyAccess` and the test host aborts mid-suite,
  which `DemoMenuTests` did while it closed the demo's window with its build in flight. Every test that opens
  the demo's window sets the clock on its views.
- ⛔ **A snapshot proves Linux's rendering and nothing else.** Every committed baseline was rendered
  and reviewed on Linux, and rasterization is the platform's: the bundled font fixes which glyphs are
  drawn and nothing about how, so the same frame differs by 10–13% of its pixels on Windows and
  macOS without anything being wrong. Every test that compares a frame therefore carries
  `[LinuxBaseline]`; away from Linux the runner filters it out (`tests/Directory.Build.props`,
  `-p:ExcludeLinuxBaselines=false` to run it anyway), and CI prints how many it left out, because a
  filter is silent in the summary. A new frame test takes the attribute, or it fails two CI legs.
  What looks at rendering on Windows is a by-hand run, not this suite, and nothing looks at it on macOS:
  `DECISIONS.md`, *Nothing looks at macOS rendering by hand*. A pixel assertion
  beside a capture is a property rather than a picture, so it runs everywhere and must hold at every
  platform's rasterization: it reads ink as coverage (`PixelProbe.Coverage`), never as a count of
  pixels past a colour threshold, which measures one rasterizer's rounding. `MarkerChipTests` and
  `MarkerGlyphTests` carry beside their bounds the per-platform readings those were derived from.
