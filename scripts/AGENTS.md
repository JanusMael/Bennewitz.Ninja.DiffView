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
| `drive-demo` | Drives the running demo: launch, key, click, drag, capture, hover, probe. `drive-demo-uia.ps1` is its UI Automation reader and `drive-demo-interactive.ps1` the attended pass, both Windows-only | by hand; *Looking at the running app*, below |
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
| Nothing in the worktree is edited while `mutate-gates` runs, or `mutate-behaviour` outside `--parallel` | Each reverts what it mutates, and an edit outside its scope reads as a mutation's stray | *Tests*, below |
| ⛔ The harness's own set, and `restore-after-revert.json` beside it, never run from `mutate-behaviour.cs` itself | Their tests `dotnet run` that file, which rebuilds the binary a harness started from it runs from — locked on Windows | root `AGENTS.md` §5 |
| `reference/fetch-reference.cs` and `pack-diagnostics` run before any restore that includes the demo | The demo's `LayeredEditors.Avalonia.Diagnostics` comes from the local feed `NuGet.config` names, which `pack-diagnostics` fills | every job in `.github/workflows/ci.yml` |

## Tests

- **The static-analysis gates' mutations are committed, not scratch: `scripts/mutate-gates.sh`.**
  Each mutation declares what must happen to it — a **named test** must fail, the **build** must
  reject it with a **named diagnostic**, or it must stay **green** because it encodes a gate's blind
  spot — and the harness compares its verdict against that declaration. `--list` names them,
  `--guards` lists the guards they must cover, `--only <text>` runs a subset. A gate whose mutation
  merely survives reports clean over a codebase that is not, which reads as coverage.
- **Three verdicts look like success and are not**, which is why `Expect` is compared rather than printed: a kill by a
  *different* test in the filtered class (`wrong-killer`), a kill by the *compiler* before the gate ran — or, for a
  mutation that exists to be a build kill, a failure without its diagnostic (`killed-by-the-build`;
  `AddPublicMember`'s comment records how easily an edit slips into that) — and a **test-host abort**, no summary
  outcome or `Failed!` with no failing test, per root `AGENTS.md` §5's *A test-host abort reads as a pass to any grep*
  (`aborted`). Each fails the run; an uncompared expectation would make `killed` mean only "the filtered class went
  not-`Passed!`".
- **A rule the compiler applies is proven by a build kill naming its id.** The XAML compiler's `AVLN1001` is
  what the accessibility gate's decision to assert no parse rests on; CodeQuality's rules that can fire in a
  project of this solution each plant their shape where the test project's build compiles it, so a release that
  silenced one shows as a survivor rather than as a build that stayed quiet. A rule for test code is planted in the
  test project and the rest in a shipped assembly, the UI assembly for a rule that is inert wherever xunit is
  referenced, as `BNCQ1014` and `BNCQ3003` are. A kill aimed at a suppression or an attribute the rule asks for
  plants by taking it away, as `BNCQ3003`'s and `BNCQ3004`'s do. A rule with nothing here to read has no kill, and
  `scripts/mutate-gates.cs` says beside the kills what each would need. Where a rule has a counterpart a gate applies
  to the compiled assembly, `BNCQ1004` beside `BNAQ1004` and `BNCQ1001` beside `BNAQ1001`, the plain shape is the
  build's kill and the same shape behind a `#pragma` that suppresses the rule is the gate's, because a suppression
  is how one would ship.
- ⭐ **A guard is proven only when a mutation makes it the FIRST assertion to fail**, because a test
  stops there and "killed by the test it names" says nothing about the assertions after that one. The
  harness derives every assertion in the gate files (`GateFiles`, plus the nuspec gate's method),
  attributes each failure to the gate-file line its trace stops on — mapped back through any edit the
  mutation made to that file — and a full run fails every assertion no mutation reached first. A
  `--only` run proves only what it reached and judges nothing. ⚠ **It cannot see an assertion that was
  never written**: a gate with no floor has no floor to trip, so a new or changed guard gets its
  blinding mutation in the same change.
- **The proof is point-in-time: a full run is owed after any change to a gate file, a gated subject or
  a pin.** A full run takes minutes and CI does not make one. What CI runs is `--guards`, on Linux in
  `build-and-test` — the standing half, in seconds: it lists the derived guards, judges each marker
  against the current pin, and exits non-zero on an expired marker or a gate-file `throw`. It proves no
  guard. Beside it CI runs `--check`, below, which proves none either.
- **Two mutations must stay green, and that is asserted**: `PrivateAssets="all"` hides a used type
  from the nuspec gate, and Roslyn emits no reference for an unused package, so `BNAQ1003` and the
  nuspec gate are each blind to exactly what the other catches. A red there is `unexpected-red` and
  fails — the complementarity claim is the whole reason both are adopted.
- **`scripts/mutate-gates.sh` refuses to start on a dirty `src` or `tests`** unless `--force`,
  because it reverts both before every mutation and an earlier generation of these harnesses
  repeatedly destroyed uncommitted work that way. It also checks the revert *worked* afterwards, and
  reads `--untracked-files=all` so a `status.showUntrackedFiles=no` config cannot hide the file
  `git clean` is about to delete. What a mutation may touch is **derived**, not listed: the whole
  repository's status is compared before and after every edit, and anything written outside the
  reverted scope is put back and stops the run — it would otherwise be reported as a no-op, survive the
  revert, and contaminate every mutation after it. ⚠ **Edit nothing in the worktree while a run is in
  progress**: an edit outside `src` and `tests` reads as a mutation's stray, and is put back.
- ⭐ **`--parallel <n>` runs the whole set in `n` worktrees at once, and judges it as one run.** It cuts `n`
  detached worktrees from this checkout's state under the temp directory, runs a shard in each — every `n`th mutation,
  dealt round so the slow accessibility ones at the head of the list spread — has each write its verdicts
  and the guard lines it tripped first (`--emit`), and merges them into the judgement a sequential run
  makes. ⛔ **The merge refuses anything but every declared mutation exactly once**, from shards `k/n` of
  one `n` over one commit: a partial set proves only the guards it reached, so a lost shard fails the run
  rather than shrinking it, and a `--merge` run by hand refuses unless this checkout's state is the tree the
  shards ran over. **It never edits this checkout**, so the rule above does not bind it — edit while it
  runs. What it tests is what is here, uncommitted work included: the state goes through a temporary index
  into a tree and, where that is not `HEAD`'s, a commit no ref names, so a worktree reads as clean at the
  state it tests and no ref moves. Its shards skip `fetch-reference`, which no gate reads, and with
  `--throwaway` the closing rebuild, each worktree going with the run.
  Measured on the Windows box over 112 mutations: **27.8 min** sequential in this checkout, **26.6** in
  one worktree, **11.5** in four and **9.9** in eight, so four is where most of the gain is — and the
  four- and eight-worktree runs identical to the one-worktree run over the same commit in every verdict
  and every trip. `--shard k/n`, `--emit <file>` and `--merge <file>` are its parts, and each runs alone.
- **A `no-op` means the mutation matched nothing, and it fails the run.** It is *not* a surviving
  mutation and not a pass: the gate was never exercised. The code moved and the mutation needs
  re-pointing. When a construct is deliberately designed out of existence, its mutation is **deleted**
  and the plan records why — a permanently unappliable mutation is not evidence.
- ⭐ **Both harnesses keep their builds to themselves.** Each sets three things over the environment of every build and
  test run it starts. Avalonia's telemetry off and MSBuild's node reuse off: a reused worker node is handed to
  whichever build asks next, in any session, so anything that ends it ends the build holding it, and one run lost
  three mutations to `MSB4166` that way. And one `BuildTimestamp` for the run, which `Bennewitz.Ninja.AutoVersioning`
  hands to the compiler: before `2026.4.1116` it took one afresh at each evaluation, so no two builds of a project
  agreed and every build recompiled every project however little changed. Since then a Debug build holds its stamp to
  the day, and the harnesses' builds are Debug builds, but a run that crosses midnight would still spread it and every
  other configuration still takes one per evaluation. A stamp passed explicitly overrides the hold, so at
  `2026.4.1202` the harnesses keep theirs, their builds are as they were, and the figures in `docs/lessons.md`, *What
  a mutation's build pays for*, stand as measured. ⛔ **That last one makes their builds truly incremental**, which
  `mutate-gates`' never were, so a stale output could change a verdict where recompiling everything used to hide it: a
  full run compared against its declarations is what says none does.
- **A gate mutation builds the test project, not the solution**, because every gate is a class of it and it takes
  in each assembly a gate reads, and it restores only where a restore is owed: when the edit lands in a file
  restore reads, and on the mutation after it, because a revert leaves `obj/` describing the project as mutated,
  which is how the first build of a run is treated too. What the edit touched is read from the tree, as what a
  mutation may touch is, rather than declared beside it.
- **`--check` applies and reverts each gate mutation and builds nothing**, as `mutate-behaviour`'s does for a set,
  so a construct that moved is found in under a minute on a quiet box and two on a busy one, rather than as a failed
  `no-op` at the end of a full run. CI runs both on Linux after `--guards`, `mutate-behaviour`'s over every committed
  set and its built-in one, so a change that moves the code a mutation edits fails its own pull request.
- ⭐ **A behaviour test is proven by `scripts/mutate-behaviour.cs`, from a set committed beside it** —
  `tests/<project>/Mutations/<subject>.json`, read with `--set`; `docs/mutation-proofs.md` describes the
  method. A set names its test project, the test files it holds to account, and for each mutation the
  edit, the test that must fail under it (`killer`) and the words that failure must carry (`says`) — or
  `expect: green` and why it should not matter. A full run fails while any declared test was killed by
  no mutation; a kill by another test is `wrong-killer`, the declared test failing on other words
  `wrong-assertion`, a host that died with no test failed `aborted`, and a key the set's types do not
  know is refused rather than skipped, `"kiler"` read as nothing being a check silently dropped. Each
  edit is reverted from a snapshot of the file's bytes, so a set runs over uncommitted work, and
  `--check` proves every edit applies once and every killer is declared while running nothing. **A test
  no mutation of ours can reach carries the gates' marker**, `// inert-at-pin: <package> <version>`, in
  its body — `MarkdownOutlineTests` asks two questions of Markdig's CommonMark compliance rather than of
  our code — and is excused while the set's pins hold that version: `Directory.Packages.props`, or the
  `pins` file a set names, which is how the harness's own fixtures stay off the real pins. A moved pin,
  a marker in no test the reader found and a test file in which it finds no test are setup faults, and a
  marked test a mutation killed anyway fails the run and names the mutation; `--kills` judges recorded
  kills in place of runs, which is how that judgement is proven. ⛔ **The harness's own set,
  `tests/DiffView.Avalonia.Tests/Mutations/mutate-behaviour.json`, never runs from
  `scripts/mutate-behaviour.cs` itself, and nor does `restore-after-revert.json` beside it**: the tests
  each judges run `dotnet run` on that file, which rebuilds the binary a harness started from it is
  running from — locked on Windows — so every test would go red and every mutation read as killed. A dry
  run notes it and a run refuses it; run either set with `--parallel` or from a copy of the script.
  ⛔ **And no test of the harness reads that set**: while
  one of its mutations is in place that mutation's own edit no longer applies, so a check of the set
  fails and a test reading it is killed by every mutation of it, its declared kill proving nothing.
  `MutateBehaviourTests` reads no committed set, only `fixtures/mutations/` and the script's built-in
  one — `set-edits-its-runner.json` is the shape of the harness's own set without its edits — and it was
  the set's one green mutation, going red, that found the test which did not. `RestoreAfterRevertTests`
  reads no committed set either, only `restore-after-revert/` there and its set. ⭐ **Every committed set
  carries a green mutation**, an edit equivalent by a stated law — addition or `Math.Max` commuting, an
  interpolation as the concatenation it is — in the file most of the set's mutations edit, because a
  green run is the only one in which a test failing under every mutation shows — **and the harness
  refuses a set holding red mutations and no green one**, a setup fault judged on the whole set, never
  on the part `--only` or `--shard` chose
  (`MutateBehaviourTests.A_set_with_red_mutations_and_no_green_one_is_refused_before_anything_runs`,
  `MutateBehaviourTests.A_shard_dealt_no_green_mutation_is_not_refused_for_it`). A check for a test
  killed by every mutation was weighed and left out: as a fault it misfires on a small set aimed at one
  test, which every mutation kills legitimately, and beside a green control a warning would say nothing
  the control does not.
- ⭐ **`--parallel <n>` runs every mutation of the sets it is given in `n` worktrees at once, uncommitted
  work included.** It writes this checkout's state as a git tree through a temporary index — no commit
  and no ref moved — cuts `n` detached worktrees from `HEAD`, loads that tree into each and checks each
  holds it before anything builds; every worktree runs every `n`th mutation of each set (`--shard k/n
  --emit <file>`) from the binary that started the run, so the harness's own set needs no copy there;
  and `--merge` judges each set exactly as a sequential run does, refusing anything but every declared
  mutation exactly once from shards of one `n` over that one tree. It never edits this checkout. Every
  build and test run the harness starts is given `AVALONIA_TELEMETRY_OPTOUT=1`
  (`Dotnet.BuildEnvironment`,
  `MutateBehaviourTests.Every_build_and_test_run_the_harness_starts_has_Avalonias_telemetry_off`): the
  collector Avalonia's build task starts before each compile once kept a worktree for three quarters of
  an hour after its build. Anything else a build starts that holds a worktree, the harness names, with
  how to remove it. **`--owed <ref>` runs only the sets a change owes** — one whose own file, test files
  or a file one of its mutations edits changed since the ref, committed or not, or whose pins moved a
  package its project's restore resolves or a marker in its tests names — among those named, or else every
  `tests/*/Mutations/*.json`. A pins file that does not parse, or a project nothing has restored, owes the
  run (`MutateBehaviourTests.A_moved_pin_owes_only_the_sets_it_reaches`). ⚠ It reads files rather than
  dependencies, so a change to code no mutation edits can still owe a set a run it does not name, and it
  narrows the runs between full ones without replacing any. ⛔ **And it runs them, one after another in this checkout
  unless `--parallel` is given.** A run killed partway leaves its edit in the tree until the next run, which reads the
  note a run keeps of the checkout before it builds anything: it puts back an edit a dead run left, from its snapshot,
  and refuses to start while another run holds the checkout (`Journal`,
  `MutateBehaviourTests.A_run_killed_mid_mutation_has_its_edit_put_back_by_the_next_run`). Two trims, each measured
  before it was made: a
  mutation's build skips the restore (6.4 s to 4.5) unless its edit, or that of the mutation applied before
  it, is to what restore reads, and a mutation naming its killer runs only the classes of the
  set's test files (6.0 s to 1.7 for one class), a green one and a red one naming no killer keeping the
  set's whole filter so that narrowing can relabel a failure and never pass one; `--list` prints what
  each run filters to and whether its build restores, which is how both rules are held
  (`MutateBehaviourTests.A_listed_mutation_says_what_its_run_filters_to_and_whether_its_build_restores`).
  ⛔ **A listing cannot hold the run that asks the rule**, so
  `RestoreAfterRevertTests.After_a_mutation_that_moved_a_pin_the_next_build_restores_against_the_pin_again` runs the
  harness end to end over `fixtures/mutations/restore-after-revert/`, a test project pinning a package of its own,
  in a copy made a checkout of its own: one mutation moves the pin, and the next fails in words naming the version
  the build compiled against, which is the pinned one only when the build after the pin's revert restored.
  Measured on the Windows box over the five AgentBaseline sets, the same 176 mutations each time: **40.2
  min** one at a time in this checkout before the trims, **32.8** in one worktree with them and **16.5**
  in four, every run's verdicts the sequential run's mutation for mutation — the trims worth about a
  fifth, and four worktrees about twice as fast as one rather than four times, each shard's builds
  sharing the CPU with the other three's.
- So a reading anchored at a line's start passes on every desk and fails on every runner, and each tool here that
  reads a run takes the escapes out first, once, ahead of every reading: `mutate-behaviour`'s `Judge.Read`,
  `mutate-gates`' `ReadRun` and `catch-crash`'s `Judge`, with the same pattern in each. Tests
  `MutateBehaviourTests.A_run_a_CI_runner_coloured_is_read_as_the_same_run_without_its_colour`,
  `MutateGatesTests.A_gate_run_a_CI_runner_coloured_trips_the_guard_it_trips_without_its_colour`,
  `CatchCrashTests.A_passing_run_a_CI_runner_coloured_is_healthy`.

## Looking at the running app

| Verb | What it does |
|---|---|
| `launch [demo flags]` | Builds the demo and starts it detached, then waits for its window; prints the pid and where it logs |
| `window` | The demo's main window |
| `geometry <window>` | Position, size and whether it is on screen |
| `key <chord>` | A key chord into the demo, in `xdotool`'s spelling (`ctrl+Down`, `shift+F7`) on both back ends |
| `click <button> <x> <y> [in <window>]` | A click, in window-relative coordinates |
| `click <button> --id <path>` | A click on the part a path of `AutomationId`s names — Windows only |
| `drag <button> <x> <y> to <x> <y> [in <window>]` | Press, travel in steps, release from a `finally` — because a press and a jump are two positions and not a gesture. Both ends are read against the same window |
| `mark` / `popup` | Remember the top-level windows there are, then name the one that appeared |
| `capture <window> <out.png>` | The window's pixels |
| `hover <x> <y>` / `hover --id <path>` | Park the pointer there and wait for a tooltip; it becomes the popup |
| `probe <path>` | What the reader can say about that part — bounds, whether it holds the keyboard, a `RangeValue` where it has one — and **`absent` where it is not in the tree**, which is an answer rather than a failure. Windows only |

Verbs chain with `then`, and what a chain learns — the mark, the popup, the pid — is kept for the
next invocation. `--parse`, `--parse-children`, `--parse-info`, `--parse-chord` and `--parse-element`
run nothing and print what the driver read, which is what makes it testable without a window.

- **A captured window is a look, not a test.** It is one machine, one variant and one moment. The
  snapshot frames under `Snapshots/` with their pixel assertions stay the evidence, per §5. This is
  for the judgement a frame cannot give — whether a thing reads right at real size, in a real window,
  at the real DPI.
- ⭐ **A step is judged by the state it changed, not by whether its verb threw** — plan 00033.
  `scripts/drive-demo-interactive.ps1` asserts after every step, and the rule for where to read from
  is: **UI Automation where the tree answers, the demo's log where it does not, a frame only where
  neither can.** The tree answers focus, presence and geometry, and — through the stock scroll bars
  inside AvaloniaEdit's template, not through any peer of ours — the scroll offset. It answers nothing
  about values or toggle state, so a menu item's tick and the current change index come from the log.
  ⛔ **A reading that could not be taken is listed as *unread*, never counted as a pass**: three
  separate times in that plan a summary reported success because nothing had been *recorded* as a
  failure, including for a run that died after one frame of thirteen. **Absence of recorded failure is
  not success.**

### What both back ends refuse, and why it is the whole safety story

**A driver that acts where it was not aimed is worse than one that fails**, because it reports
success. Both back ends therefore check before they act, and the two platforms arrived at that rule
from opposite directions:

- **Neither sends a click outside the window it is relative to.** Under X11 that guards a coordinate
  the caller got wrong; on Windows it also guards a window lying *over* the demo, because an injected
  click goes to whatever is topmost at that pixel — measured, every click went into another
  application and the driver reported success.
- **The Windows back end will not type unless the demo actually holds the keyboard**, because an injected chord goes
  to whatever does: `ctrl+f` or `ctrl+s` into the person's own window does something real. `SetForegroundWindow` is
  unreliable, so asking is not evidence of getting — and the rule is **input, not incumbency**: XamlQuality measured
  it refused to a process that had sent no input and *granted* to one that just had (2026-10-13, Avalonia 12.1.3),
  which is narrower than the root `AGENTS.md`'s earlier "refused for a process that does not already hold the
  foreground". Either way the back end checks `GetForegroundWindow` rather than trusting the call.
- ⛔ **Neither raises the demo to satisfy those checks, and neither should.** Raising it over the person's work takes
  *their* clicks instead — the same defect pointed the other way. ⭐ **And a raise is not even useful**: an open menu
  lasts only while its window holds the **foreground**, so a raise that changes the foreground finds the menu already
  closed, while a window that holds it keeps its menu open through every raise there is. A window behind another needs
  no raise at all — a click on its menu header, where the guard above finds that header uncovered, activates it and
  opens the menu in one click. ⚠ **The root `AGENTS.md` said for four plans that the raise light-dismissed the menu,
  which is the wrong mechanism**: XamlQuality measured it (Avalonia 12.1.3) and the entry is theirs, in Inspections'
  documents. Practice: open a menu once its window holds the foreground, then click the item **without raising or
  clicking the window in between** — a click on its own **title bar** closes the menu with no change of foreground.
  The TailBlazer port, which runs about thirty of these harnesses on this estate, sends no synthetic input on a shared
  desktop at all for this reason. A by-hand pass here is attended, so the input verbs stay and an unobstructed,
  focused window is a **precondition the driver checks**.

### On Windows

- **Parts are addressed by `AutomationId`, never by name** — the names are translated into eight
  locales. `click left --id SideBySide/LeftPane/LineNumbers`: each step is unique within the step
  before it, which is the scope `DECISIONS.md` lays down and `fixtures/automation-ids.txt` pins. The
  reader is `scripts/drive-demo-uia.ps1`, a script of its own because UI Automation's managed client
  lives in the Windows Desktop framework and referencing it would make a portable driver a
  Windows-only one.
- **A part switched off is genuinely absent from the automation tree** — the map, the headers, the
  strip, the banner's action and the find bar are hidden through `IsVisible` — so "not found" is
  usually a part that is off rather than a part that is missing, and the driver says so.
- The capture traps are XamlQuality's now, in Inspections' documents: `PrintWindow` without `PW_RENDERFULLCONTENT`
  returns an entirely black frame for an Avalonia window and reports success, and a process that has not declared
  itself per-monitor DPI aware is answered in virtualised coordinates.

### Driving a locale

Measure before you look: `scripts/measure-menu-width.{sh,ps1}` reports each locale's widest menu
entry against English's in display columns, a CJK glyph taking two, and the widest locale is not the
one you expect: on 2026-09-13 German measured 100% of English's widest menu entry and Portuguese 117%.
