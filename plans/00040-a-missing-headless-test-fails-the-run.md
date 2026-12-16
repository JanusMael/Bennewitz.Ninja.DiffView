# 00040 — A headless test that goes missing fails the run

> Status: **approved 2026-12-16**. Supersedes nothing.

Open item 45. As each headless test starts, Avalonia's session lets go of the UI thread for some twenty microseconds. A
thread that reads `Dispatcher.UIThread` in that moment takes it, and the test that is starting is lost. The library does
read it on a pool thread, as each build and each search ends, so a test that leaves one running is enough.

**The loss is silent.** The part of xunit 3.2.2 that reports to `dotnet test` drops an error that comes before a test
has started. The test is then missing from a run that says `Passed!` and exits 0, and neither CI nor the release counts
what ran.

| What goes wrong | What the run says | Has it happened here |
|---|---|---|
| Another thread takes the UI thread as a test starts | `Passed!`, one test short | Once, most likely: CI's Ubuntu job of 2026-10-01 passed with 710 tests of 711, and its log says neither which was missing nor why. None of the 764 suites that have passed since was short. Watched over a whole run, every build and search came back to the test that began it, by a rule of `AGENTS.md` §5 that nothing enforces |
| The test application cannot be set up. One letter missing from the address the library publishes for its theme is enough, and the build accepts it | `Passed!` with 562 tests of 1193: every headless test of both window projects is missing | No. Were it to, CI and the release would take the run at its word |

## 1. The choice

Item 45 was put to a plan as a move: every headless test into an assembly of its own, where all share one application,
which ends the race. ⚠ **This plan does not make that move and does not end the race. The choice is Brian's.**

| | The race | What it takes | What it risks |
|---|---|---|---|
| **A. An application for each test, as today, and a lost test fails the run**: this plan | Rarer, not ended: the moment falls from about twenty microseconds a test to under one. Beside a thread that reads without a pause, the stress under which ClaudeForge lost 1,815 of 2,000, it still loses half or more | The decisions below: four workflow steps, one small file, six tests, and about an hour of proof runs | A test lost all the same is a red check, or a refused release, to run again |
| **B. One application for each assembly, the tests where they stand** | Ended: none lost beside that thread | Decisions 1 to 4 as well, a fixture and an attribute in each project, two tests mended, and some three hours of proof runs | What a test leaves behind is the next one's, and xunit draws their order afresh for each run, so a careless test fails another at random. Two mind it today, and one of them failed three Linux runs of six until it was mended |
| **C. The same in an assembly of their own**, the move | Ended | B, with 36 files moved and 14 split at the least | B's, between headless tests alone. None of the 450 ordinary tests here minds an application beside it |
| **D. Tests that dispatch to the session in their own bodies**, as four of the family's repositories do | As today, but a lost test fails by name | Some 595 test methods rewritten | Nothing new, and xunit could go past 3.2.2 |

**A is recommended.** The race is asleep: in a run watched whole no other thread took the UI thread, and one run of the
976 that passed has lost a test, most likely to it. Should it wake, the run says so and keeps the test's name. B and C
end it by having tests share what each now has to itself. From then on a test that leaves something behind fails another
at random, which is the trouble item 45 is about.

**If the race is to be gone rather than rare, B is the way.** It also takes the suite from three minutes to two on this
machine's Linux, and some twenty seconds off nearly four minutes on its Windows.

The family does not settle it. ClaudeForge and Templates' template made the move; AppServices, ScopedEditors and
Inspections keep `PerTest`, as DiffView does, and CodeQuality's `BNCQ3004` names that level where ordinary tests share
the assembly.

## 2. Decisions

| # | Decision | Why |
|---|---|---|
| 1 | **CI and the release count what ran.** Each of the four steps that run the suite, `ci.yml`'s `Test` and its culture leg and `release.yml`'s two, keeps its output in a log and goes on to `catch-crash --check suite.log --expect auto`, which holds the total to what the same build lists | The tool is here, is proven, and since item 55 reads a runner's coloured output. It takes the number from the build, so nobody writes one down. It refuses both runs above: *"only 710 of an expected 711 tests ran"* and *"only 562 of an expected 1193 tests ran"*. It adds about seven seconds to a run of minutes |
| 2 | **Every row of a theory is one xunit can write down**, as all are today, and `catch-crash` points at the theory when more tests ran than were listed | A theory with a row it cannot write down is listed as one test and runs as one for each row, so the count would refuse a whole run, and in words that send its reader the wrong way: *"only 1270 of an expected 1265 tests ran"* |
| 3 | **A test holds every workflow to the count**: each `dotnet test` in a workflow is followed by the count of its own log, or only lists | A step added or rewritten without its count would be taken at its word again, and nothing would say so. ⚠ It reads the workflows' text: a suite run from a script or by `dotnet run`, and a step told to carry on past a failure, are left to review |
| 4 | **Every counted run leaves xunit's own report**: CI keeps it beside the trx, and the release when a step of it fails | The count says how many are missing. Which they are, and why, is in that report, and neither in the run's output nor in the trx |
| 5 | **In each window test project an ordinary test sets the test application up once** | The error of an ordinary test is kept. With the letter left out it fails with *"No precompiled XAML found for avares://DiffView.Avalonia/Themes/DifView.axaml"*, on a desk as well, where nobody counts |
| 6 | **The session's thread takes the UI thread as the first step of each test's setup**, through the runtime-platform hook of `AppBuilder`, which is public, and where another thread got there first, names it. One file, linked into both projects. It goes when Avalonia does this itself, which AvaloniaUI/Avalonia#22021 asks for: that issue is open with no fix under way, and a comment on the headless package's pin says to look | Today the thread is taken only as the compositor is built, near the setup's end. Beside six builds left running after each headless test, today's window suite lost 10 tests in five runs, and with this none in three. The hook is another project's, given in that issue, where 13 lost in five runs became none in five. ⚠ A thread that posts as a test *ends* still gets an exception of its own, as today, by which no test goes missing in silence |

Dismissed, one line each:

- **Waiting for xunit 4**: 4.0.3 reports such an error, which was tried, and the race stays. No released Avalonia test
  package runs on it, 12.2.2 among them, only nightly builds since 2026-12-04.
- **xunit's own runner, which reports the error today**: it runs one project at a time, so each step would name the
  projects and repeat the filters `tests/Directory.Build.props` gives once, and a project nobody named goes missing
  whole.
- **The reader rather than the moment**: each result handed back through the view's own `Dispatcher`, or a test failed
  for leaving its build running, which would go by the pool's timing. Each misses TextMate's thread, and neither says
  that a test is missing.
- **A test framework of our own that reports the dropped error**: code against xunit's inner messages, needless once
  xunit 4 can be taken, and it would see this one way of losing a test and no other.
- **A number in the workflow, or `--minimum-expected-tests`**: wrong on the day a test is added, or blind to one lost
  above it.
- **The last of the moment**: it takes a private member of Avalonia's dispatcher, by reflection.

## 3. Scope

**In:** `ci.yml` and `release.yml`; what `catch-crash` says of a run with too many tests; the two window test projects;
three proof sets; the comment on the headless package's pin; `AGENTS.md` §5, the `AGENTS.md` of `.github/`, `scripts/`
and `tests/`, `CHANGELOG.md`, `DECISIONS.md` and `PROGRESS.md`.

**Out:** the library, the demo and AgentBaseline, none of which changes; `DiffView.Core.Tests`, which is counted with
the rest and has no headless test; and the mutation harnesses, where a killer that goes missing already fails the run.

## 4. Steps

One branch and one pull request, from `main` once the five branches that wait are in it. macOS is first met in that pull
request's CI.

| Step | What | Verified by |
|---|---|---|
| 1 | The count, its words, the test that holds it and xunit's report (decisions 1 to 4), with `Mutations/suite-count.json` and `Mutations/catch-crash.json` | Each of the four steps run as its runner runs it, colour included, on Linux, and CI's two on Windows: exit 0 as things are, and the assemblies the release packs the same before its two runs and after. `ci.yml`'s `Test` again with the theme's address mistyped and decision 5's test taken away: exit 1, at the count, in its words, with each lost test named in the report. The sets' 13 and 6 mutations as declared, an uncounted run in a step with no name and a second one in a counted step among them |
| 2 | The setup's test and the claim (decisions 5 and 6), and `Mutations/headless-setup.json` | The set's five mutations as declared; the whole suite on Windows and on Linux, in `en-US` and `de-DE`, judged by `catch-crash --expect auto`; the window suite beside six builds left running after each headless test, three runs with nothing missing, where today's loses two a run; a full gate run, a gate mutation editing one of the two test applications; and every set `mutate-behaviour --owed` names |
| 3 | The record: `AGENTS.md` §5's bullet on the isolation and its bullets on judging a run, with the rule on a theory's rows; `DECISIONS.md` with the measurements above and the choice; item 45 closed in `PROGRESS.md`, and its note on the xunit pin, whose issue is now AvaloniaUI/Avalonia.Headless.Integrations#3 | `DocumentationCitationTests` and its neighbours, and the suite under `catch-crash --expect auto` |
