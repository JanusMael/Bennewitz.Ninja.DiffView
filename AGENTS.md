# AGENTS.md — cross-file contracts for DiffView

> Audience: an agent returning to DiffView cold. Purpose: surface the contracts that are not
> visible from a single-file read, so an invariant is not broken by accident. Narrative context
> lives in [`README.md`](README.md), the plan under `plans/`, [`DECISIONS.md`](DECISIONS.md) and
> [`PROGRESS.md`](PROGRESS.md); this file is the shape ClaudeForge's `AGENTS.md` set.

This file is **fact-shaped**: every claim cites a file, a type, a member or a test name, so
drift surfaces as a missing symbol under `grep`, not as stale prose. No source-line numbers,
no dates, no counts.

## 1. Hard invariants

The library's rows are in the folder files beside its code: the presenter's in
`src/DiffView.Avalonia/Presenter/AGENTS.md`, the unified view's exception in
`src/DiffView.Avalonia/Inline/AGENTS.md`, the margin host's in `src/DiffView.Avalonia/Themes/AGENTS.md`, the
decorators', the syntax rows, the interaction lines and the automation rows in `src/DiffView.Avalonia/AGENTS.md`,
the workers', line splitting and the log lines' form in `src/AGENTS.md`, and `packages.push` in
`.github/AGENTS.md`, beside the release's own rows, which `src/AGENTS.md` and `.github/AGENTS.md` already held.
These two span every project.

| Invariant | Failure signature if broken | Canonical source |
|---|---|---|
| Document text is never logged | A secret under comparison lands in a log file | `DiffPanePresenter.ReportFault` goes through `DiffViewLog.RenderFault`, which logs decorator, side, line number and — for a grammar — its language, never text |
| No namespace this repository authors carries a segment matching the root namespace of an assembly it references | C# walks enclosing namespaces before global, so `Avalonia.Media.Color` resolves to *our* `…DiffView.Avalonia.Media.Color` and fails with CS0234; every use needs `global::` until the segment is renamed | `BNCQ1004`, which refuses such a segment at the build in every project and script, `ShadowControl.cs` suppressing it at its one line because the shadow is that file's point; `BNAQ1004` with `IncludingInternalTypes()` over both shipped assemblies, test `AssemblyQualityTests.No_shipped_namespace_shadows_a_referenced_root`, which replaced plan 00017's hand-rolled test in plan 00028, for what a suppression would let through; and `DiffCommand`'s cref, which stops compiling |

## 2. Height priming

Its rules are in `src/DiffView.Avalonia/Presenter/AGENTS.md`.

## 3. Padding geometry

Its rules are in `src/DiffView.Avalonia/Presenter/AGENTS.md`, and *Drawing the caret* in
`src/DiffView.Avalonia/AGENTS.md`.

## 4. Theming

The dictionaries' rules are in `src/DiffView.Avalonia/Themes/AGENTS.md`, the presenter's options and fonts in
`src/DiffView.Avalonia/Presenter/AGENTS.md`, and the rest — the brushes, the emphasis, the headers and the syntax
theme — in `src/DiffView.Avalonia/AGENTS.md`.

## 5. Tests

The suite's rules are in `tests/AGENTS.md` and `tests/DiffView.Avalonia.Tests/AGENTS.md`; the harnesses' in
`scripts/AGENTS.md`, which holds the options and rules of `mutate-gates`, `mutate-behaviour` and `catch-crash`; a
workflow's in `.github/AGENTS.md`; and the harness traps in `docs/lessons.md`, among them what `MSB4236` part-way
through a run means and what a mutation's build pays for. What a session needs before it runs something, or
reads what a run printed, stays here.

- **A test-host abort reads as a pass to any grep, so judge the whole summary.** When the host dies
  mid-run the runner prints **`Test run summary: Failed!` with `failed: 0`** and a total short of the
  suite — `failed: 0` is true and meaningless, and `succeeded:` matches the tests that did run. The
  one abort this repository has diagnosed was root-caused and repaired (`DECISIONS.md`, plan 00020's
  `StatusController` clock), so this is a guard against misreading rather than a live defect.
  `scripts/catch-crash.sh` is the guard: `--check <log>` judges a captured run, and with no argument
  it re-runs the suite until it catches one and keeps that log. Its load-bearing clause is that the
  summary outcome must say `Passed!` — no arithmetic over the counts can see an abort, because
  412 + 0 + 0 closes perfectly. Pass **`--expect auto`** to make a short total a failure too: it
  reads the suite's size from `dotnet test --list-tests` against the current build. ⛔ **Never write the
  number down.** `Judge` compares with `!=`, so a stale count is wrong in both directions at once —
  every clean run reports a false abort, and the one-test-short run the flag exists to catch passes.
  With `--check`, discovery reads the build that is here now, so judge a log from the build that made it.
- ⛔ **A run on a CI runner is coloured, and no run an agent makes is.** With `GITHUB_ACTIONS` or `TF_BUILD` set to
  `true`, `dotnet test` writes colour codes into a pipe as well as onto a screen, starting each line it colours with
  one and the line after with the reset; under `--no-ansi`, and wherever it finds an AI agent's variables,
  `CLAUDECODE` among them, it writes plain text. So a reading anchored at a line's start passes on every desk and
  fails on every runner, and each tool here that reads a run takes the escapes out first, once, ahead of every
  reading: `mutate-behaviour`'s `Judge.Read`, `mutate-gates`' `ReadRun` and `catch-crash`'s `Judge`, with the same
  pattern in each. Tests
  `MutateBehaviourTests.A_run_a_CI_runner_coloured_is_read_as_the_same_run_without_its_colour`,
  `MutateGatesTests.A_gate_run_a_CI_runner_coloured_trips_the_guard_it_trips_without_its_colour`,
  `CatchCrashTests.A_passing_run_a_CI_runner_coloured_is_healthy`. To see a runner's output here, clear
  `CLAUDECODE`, `CLAUDE_CODE_ENTRYPOINT` and `AI_AGENT`, and set `GITHUB_ACTIONS` and `CI` to `true`; PowerShell's
  `*>` keeps the escapes, so a redirected log shows them. `mutate-gates --read <log>` says what it reads in such a
  log, and `catch-crash --check <log>` what it makes of one.
- ⛔ **Reverting a mutation does not unbuild it, so the harness rebuilds on every exit it controls**
  once mutations have started, from a `finally`. A run killed outright cannot, and a
  `dotnet test --no-build` straight after one is worthless: the last mutation's assemblies sit in
  `bin/` while the source is reverted, so the run tests mutated code against clean markup — measured,
  `GridSlotTests` reported **nothing inspected** where it inspects its whole population, and the gate
  was briefly suspected of the harness's defect. Rebuild first.
- ⛔ **The harness's own set, `tests/DiffView.Avalonia.Tests/Mutations/mutate-behaviour.json`, never runs from
  `scripts/mutate-behaviour.cs` itself, and nor does `restore-after-revert.json` beside it**: the tests each judges
  run `dotnet run` on that file, which rebuilds the binary a harness started from it is running from — locked on
  Windows — so every test would go red and every mutation read as killed. A dry run notes it and a run refuses it; run
  either set with `--parallel` or from a copy of the script.
- **`--owed <ref>` runs only the sets a change owes** — one whose own file, test files or a file one of its mutations
  edits changed since the ref, committed or not, or whose pins moved a package its project's restore resolves or a
  marker in its tests names — among those named, or else every `tests/*/Mutations/*.json`. A pins file that does not
  parse, or a project nothing has restored, owes the run
  (`MutateBehaviourTests.A_moved_pin_owes_only_the_sets_it_reaches`). ⚠ It reads files rather than dependencies, so a
  change to code no mutation edits can still owe a set a run it does not name, and it narrows the runs between full
  ones without replacing any. ⛔ **And it runs them, one after another in this checkout unless `--parallel` is given.**
  A run killed partway leaves its edit in the tree until the next run, which reads the note a run keeps of the
  checkout before it builds anything: it puts back an edit a dead run left, from its snapshot, and refuses to start
  while another run holds the checkout (`Journal`,
  `MutateBehaviourTests.A_run_killed_mid_mutation_has_its_edit_put_back_by_the_next_run`).

## 6. The composite

The editor's and the viewer's rules are in `src/DiffView.Avalonia/Composite/AGENTS.md`, the strings' in
`src/DiffView.Avalonia/Localization/AGENTS.md`, the presenter's rows in `src/DiffView.Avalonia/Presenter/AGENTS.md`,
a rendered frame's in `tests/DiffView.Avalonia.Tests/AGENTS.md`, and what the views share in
`src/DiffView.Avalonia/AGENTS.md`. The locale caveat spans the repository and stays here.

| Invariant | Failure signature if broken | Canonical source |
|---|---|---|
| **The locale caveat is stated in eleven places and no shipped or authored text says native review gates the release** — lifted 2026-09-18. The two facts (machine-generated, unreviewed) are asserted in the README, the hosting guide and the eight locale headers; the blurb names the locales. Wording is **not** compared, the eleven spanning three registers. ⛔ `DECISIONS.md`, `PROGRESS.md` and `plans/` are outside the scanned set and cannot be added: each must quote the claim — the superseded markers record the correction by naming it, and plan 00027 quotes the lifted imperative three times while specifying this gate | The README told its public readers for three and a half weeks that review gates the first release, and the eight locale headers ordered it; a consumer meets the caveat nowhere, or meets a constraint that no longer exists. Or the gate fails on the commit that fixes the drift, the corrections reading "does not **gate** the release" where the claim reads "review **gates** it" — matched on the affirmative inflection, with a positive control because a reading that only finds nothing passes when it reads nothing | `src/DiffView.Avalonia/DiffView.Avalonia.csproj`'s `Description`, `README.md`, `docs/hosting-diffview.md`, `src/DiffView.Avalonia/Localization/Strings.<culture>.resx` × 8; tests `LocaleCaveatTests.Every_place_a_consumer_meets_the_caveat_states_it`, `The_package_blurb_names_the_shipped_locales`, `No_shipped_or_authored_text_says_native_review_gates_the_release` — whose normalization strips markdown emphasis as well as collapsing whitespace, the README reading "have `**`not`**` been read by a native speaker" with the markers inside the phrase |

## 7. The unified view

Its rules are in `src/DiffView.Avalonia/Inline/AGENTS.md`.

## 8. Contributing back

The SSH probe, and what a pipeline's exit status is, are in `docs/lessons.md`, as harness traps.

Anything that belongs in ClaudeForge goes there first, as a branch and pull request in the same
working session; the plan's *Contributing back to ClaudeForge* section and the *Upstreamed to
ClaudeForge* table in `PROGRESS.md` are the record.

### Mechanics, learned the hard way

**Never `git checkout` in the ClaudeForge checkout.** Another session may be working in it. Use a
worktree instead, which leaves that checkout's `HEAD` where it was:

```bash
git -C /home/janus/c/cl/ClaudeForge worktree add <scratch-path> -b <branch> main
```

Announce the intent to the ClaudeForge session first if one is running (`ListAgents`); if none is,
there is nothing to collide with, but the worktree rule still stands.

HTTPS works either way, so it stays the way to push — with `gh` as the credential helper, which is how ClaudeForge PR
#44 landed:

```bash
git -c credential.helper='!gh auth git-credential' push https://github.com/JanusMael/ClaudeForge.git HEAD
```

`gh` itself is authenticated over HTTPS, so `gh pr create` and `gh api` work normally.

**`main` takes a change only through a pull request, and an admin's direct push does not say it skipped
one.** Its ruleset requires a pull request and seven checks by name — `ci.yml`'s
`Build & Test (ubuntu-latest)`, `Build & Test (windows-latest)`, `Build & Test (macos-latest)`,
`Culture Leg (de-DE)`, `Trim Check (Release linux-x64)`, `pack` and `conventions` — up to date with `main`, and
admins bypass it always, so `git push origin main` from an admin's account succeeds without a word. Push a
branch and merge its pull request. Renaming one of those jobs renames a required check, which is a ruleset
edit and Brian's.

**A pull request description ends at its last line** — no AI attribution trailer, the same rule
commits follow. Say so once at the point of use when a session instruction asks for one.

### Lessons go to Templates

**Passing on a lesson:** a gotcha, a trap or a correction that another repository could use goes to the session
of [Bennewitz.Ninja.Templates](https://github.com/JanusMael/Bennewitz.Ninja.Templates) by message, with the
versions and the measurement or source behind it. That session passes it on to its list, one of the family's
[shared lessons](https://github.com/JanusMael/Bennewitz.Ninja.Templates/blob/main/docs/repository-conventions.md#shared-lessons).
When no session can be reached, open an issue there, or, if this repository is not public, keep a line in
`PROGRESS.md` until one can. Keep no copy here; what only this repository needs goes in its own documents.

## 9. Looking at the running app

The verbs, the checks both back ends make before they act and what they refuse are in `scripts/AGENTS.md`; the
demo's menu items and flags in `src/DiffView.Demo/AGENTS.md`; this machine's facts in
`docs/ui-automation-notes.md`; and the wedged session in `docs/lessons.md`. What a session needs before it drives
the demo, or reads what a pass printed, stays here.

**`scripts/drive-demo.{sh,ps1}` drives the demo; `scripts/catch-crash.{sh,ps1}` judges a test run.** Both are thin
wrappers over a .NET file-based app, and both run on every platform here. Reach for them before rebuilding a driver
from this prose: they carry the traps this section and `scripts/AGENTS.md` keep, and `DriveDemoTests` holds how they
read.

- **Read the demo's log before reproducing anything.** Since plan 00029 it says what was *done*, not
  only what the control did. The demo writes the machine, the window's size and scaling and each
  choice from its menu bar with the state it left; the library, raised to the demo's `Information`,
  writes every act on the views' own surfaces since plan 00037: each command by name and where it came
  from, each choice from a pane's menu, the find bar's acts, each copy a pane asked for, each edit once
  it rests, where each navigation landed, where each click in a pane landed, each selection a pointer
  made and each fold that opened. Positions and counts, never text. `LogPaths.LogsDirectory` is where,
  and *Debug ▸ Open logs folder* opens it.
- ⛔ **An empty log after a driven step means the step did not arrive.** It is a live file — measured
  on Windows, a click was readable from outside the process within a second — so the log not moving
  is the signal and it is the correct one. Reading it as a slow sink cost a session an hour here, and
  the real cause was a click that had gone into another application entirely.
- ⭐ **A step is judged by the state it changed, not by whether its verb threw** — plan 00033. ⛔ **A reading that could
  not be taken is listed as *unread*, never counted as a pass**: three separate times in that plan a summary reported
  success because nothing had been *recorded* as a failure, including for a run that died after one frame of thirteen.
  **Absence of recorded failure is not success.**
- ⛔ **Ask before running anything that borrows the desktop, when anyone is at the machine.** The
  driver's refusals stop it doing the *wrong* thing; nothing stops it doing the right thing to the
  wrong person. `scripts/drive-demo-interactive.ps1` launches a window, moves the pointer and presses
  keys, and on 2026-10-09 it did that to someone mid-sentence — four times, because each diagnosis of
  the previous run launched another one. **`capture` needs none of this**: `PrintWindow` draws a
  window that is behind others, so frames can be taken without touching the foreground. Reach for the
  capture half unless the thing under judgement is a gesture.
- ⛔ **Neither raises the demo to satisfy those checks, and neither should.** Raising it over the person's work takes
  *their* clicks instead — the same defect pointed the other way.
- ⛔ **`pkill -f 'DiffView.Demo'` kills the turn, not the app.** The pattern appears in the agent
  harness's own shell command line, so the shell matches itself and the turn ends at exit 144 — the
  same exit code the harness's own reaping produces, which sends you looking in the wrong place.
  Close the window instead, or kill a pid you recorded at launch.

### On Windows

- ⛔ **Every verb takes physical pixels, so a number in a pass is right at one scaling and one dock.** At
  200% a click meant for View's header opened File, and a drag meant for the splitter selected text. A
  part's place is read from UI Automation as the pass runs (`ElementRect`, `ClientOrigin` in
  `scripts/drive-demo-interactive.ps1`), and `-ExpectScaling` fails a pass at any other scaling, reading the
  demo's own `Window:` line, because `AppliedDPI` is written at sign-in and outlives a change in Settings.
- ⛔ **`key` needs a `click` before it on a window nobody has touched.** Holding the foreground is not
  the same as having something focused inside, and a chord sent into that gap reaches **the window's
  own key bindings and not a view's** — XamlQuality's narrowing of what was recorded here as "nothing
  at all" (2026-10-13). For this demo that is the same outcome, every chord worth driving being the
  view's: it reads as "synthetic input does not work here", which is the expensive wrong conclusion.
  `click left --id SideBySide/LeftPane then key ctrl+f` opens the find bar; the chord alone does not.
- ⛔ **A running demo locks its own assemblies**, so the solution cannot rebuild while it is up —
  `dotnet test` fails with MSB3027 naming the process. No Linux equivalent. Close it by the pid the
  launch recorded, never by name.

## 10. AgentBaseline

Its rules are in `src/AgentBaseline/AGENTS.md`.

## 11. The directories

Each top-level directory git tracks carries an `AGENTS.md` of its own, holding what only that
directory's files show, with a `CLAUDE.md` beside it holding `@AGENTS.md`; the root's `CLAUDE.md` and
`.github/copilot-instructions.md` point here. `scripts/repo-conventions.cs` fails while one is missing,
which is the family's conventions in Bennewitz.Ninja.Templates, configured by `.github/repository.json`.

| Directory | What it holds |
|---|---|
| `.github` | The workflows and `repository.json` |
| `docs` | The hosting guide, the proof method, and the documents tools generate |
| `fixtures` | The tests' inputs, compared byte for byte |
| `mappings` | The theme audit's reviewed key tables |
| `plans` | The plans, frozen once approved |
| `reference` | The family's reference kit, copied from Templates: ⛔ upstream checkouts in `reference/src/`, fetched and never committed — **prune it from every search** |
| `scripts` | The tools, each a file-based app |
| `src` | The libraries, the demo and AgentBaseline |
| `tests` | The test projects and their proof sets |
| `src/DiffView.Avalonia` | The library's rules that span its folders, and below it `Presenter`, `Composite`, `Inline`, `Themes` and `Localization` with their own |
| `src/DiffView.Demo` | The demo's menu items, its flags and its log |
| `src/AgentBaseline` | AgentBaseline's rules |
| `tests/DiffView.Avalonia.Tests` | The rules of the controls' tests |
