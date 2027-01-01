# Progress

## Resume

**`main` carries everything through PR #83** — PR #79, plan 00042 and item 71, merged on 2026-12-31, its jobs
counting 1252 on Windows and macOS and 1318 on Linux and in German, each what its twin counted, and PR #80, plan
00041, after it, its jobs counting 1260 and 1326 the same way: the root `AGENTS.md` is 20 KB, its rules in the folder
files beside their code and its lessons in `docs/lessons.md`, and *Plan 00041 phases* has the proofs. PR #82, open
item 74's corrections, and PR #81, which made `pack` a required check, merged after it the same day, and PR #83,
open item 77's mend of the find-bar test's lost click, on 2027-01-01, its jobs counting 1262 and 1328. PR #78, item
69, merged on 2026-12-28. Open item 75's move of CodeQuality and XamlQuality to `2026.4.1230` is PR #84, on
`claude/quality-pins-1230`.
*A resume names the pull request it was written for and not a commit: the merge that lands this paragraph is the
merge that moves the SHA, so a SHA here is wrong the moment it is true.* **Windows measured 1264** here, `Passed!`
in `en-US` and again in `de-DE`, by local runs over item 75's branch with PR #83 merged in, on SDK `11.0.101` on
2027-01-01; 1262 in both over item 77's branch, rebased onto PR #81, the same day, each `Failed!` by one test alone
that its own ten-minute bound killed on a starved box, item 77 says which, and 1260 `Passed!` in both over plan
00041's branch the day before, as over plan 00042's, item 69's and item 65's, and item 64's on .NET 10 before it:
plan 00040's 1202, of
which item
55's 1192 and ten of the plan's own, none from item 62's mends, eighteen of item 61's in `InFlightTests`, six facts
and four theories of twelve rows, twenty of item 51's, eighteen in `UnaccountedLinesTests` and two in `SaveTests`,
all facts, none from item 63's pin, two of item 64's in `SilentFailureTests`, both facts, none from item 65's move
or from items 66 to 68, one of item 69's in `SaveTests`, a fact, and nine of plan 00042's, seven in
`FamilyConventionTests`, one in `SilentFailureTests` and one in `ConfinementTests`, all facts, eight of plan
00041's in `MovedTextTests`, all facts, two of item 77's, one `HeadlessSetupTests` fact in each test assembly, and
two of item 75's in `TooltipCoverageTests`, both facts; none of them a frame.
⛔ **The Linux total is deliberately not written down**: it is read off CI's own summary, never derived by
adding the 66 frame baselines back, which is precisely how **745** once reached this document against a measured
**769**. Each leg lists by name the baselines it left out. The trimmed publish carries no `IL` warning.
`scripts/mutate-gates.sh` carries **188** mutations and derives **126** guards from the gate files; CI runs its
`--guards` half and its `--check` on Linux, and the last full run — over item 75's branch with PR #83 merged in, on
2027-01-01, in four worktrees on SDK `11.0.101`, in 19.4 min lowered — gave all 188 as declared: 161 killed by the
test each names, 25 by the build and 2 green by design, with nothing survived, no-op, unexpectedly red,
wrong-killer or aborted; all 126 guards tripped
first by one of them, no `inert-at-pin` marker standing, and the worktrees removed after it. Node reuse
has been off for every run since the first of item 14's two lost three mutations to `MSB4166`, an MSBuild
worker node ending under the build that held it, and each harness now sets that for itself; `DECISIONS.md`
says why.

⛔ **PR #28's Windows leg failed once on a network flake and passed on a re-run** — `git fetch` of the
DiffPlex reference source could not reach `github.com:443` after 21 s, which killed *Fetch reference
sources* and cascaded. ⚠ **The downstream error is misleading**: the next step reports *"global.json
defines test runner to be Microsoft.Testing.Platform … projects are using VSTest test runner"*, which
is `--no-build` finding no build rather than a runner misconfiguration. Re-run the job; do not go
editing `global.json`.

**Every change of DiffView's own is merged**, and the instrument work that followed plan 00023's
record is a run of small ones carrying no plan of their own — so their record is the commit and, where
they settled a rule, `DECISIONS.md`. Newest first:

| Change | What it did | Record |
|---|---|---|
| **PR #28** | Plan 00027 — the locale caveat reaches the consumer. The package blurb says it ships eight machine-generated locales applying without configuration; the eight `.resx` headers keep the caveat and lose the lifted *"Do not ship a release"*; `LocaleCaveatTests` holds eleven places in agreement. Open item 6 closes | *Plan 00027*, open item 6 |
| **PR #27** | The injected-input spike is shelved, and the workflow and item 16 both say it never ran | the commit |
| **PR #26** | Open item 16's spike workflow — one UI Automation read and one injected click on a hosted Windows runner. Dispatch-only; **never dispatched** | open item 16 |
| **PR #25** | `release.yml` had no preflight and no guard while `PROGRESS.md` called a versionless dispatch the safe credential check — it would have packed and pushed `1.0.0`, permanently. The guard exists now and is proven able to fail | *A documented safe operation is not safe until something reads the guard* |
| **PR #24** | Plan 00033 and open item 9's Windows half, plus the README's lifted release gate | *Plan 00033 phases*, open item 9 |
| **PR #23** | `scripts/drive-demo` gains a `drag` verb — press, travel in steps, release from a `finally`, because a press and a jump are two positions and not a gesture; and a one-step `AutomationId` path stops crashing the reader, a pipeline of one element being a scalar under `Set-StrictMode` | the commits |
| **PR #22** | Three facts the `AGENTS.md` §9 rewrite dropped, restored | the commit |
| **PR #21** | A behaviour test proven able to fail from a committed harness, `scripts/mutate-behaviour` | the commit |
| **PR #20** | A section number of `AGENTS.md` is an anchor: rewrite the section, keep the number | `DECISIONS.md` |
| **PR #19** | A test that a section another document cites is a section that exists | the commit |
| **PR #18** | A revert's test waits for the build it starts, rather than pumping for it | the commit |
| **PR #16** | Plan 00023 phases 4–5: `scripts/drive-demo` drives the demo on Windows as well as under X11, finding a part by its `AutomationId` rather than a coordinate, and refusing a click or a chord that would land anywhere but the window it aimed at. Open item 5 closes | *Plan 00023 phases*, *Plan 00023 phase 4 verification* |
| **PR #13** | `TemplatePartTests` hands `BNXQ1003` AvaloniaEdit's assembly, so a part AvaloniaEdit's own code looks up on a theme this library ships is checked — `TextArea`'s lookup of `PART_CP` was checked by nothing, and behind a null check a theme without it shows no text and raises nothing | *BNXQ1003 reads AvaloniaEdit's lookups too* |
| **PR #14** | `HostingGuideTests.The_guides_id_table_names_exactly_the_ids_the_fixture_pins` holds `docs/hosting-diffview.md`'s `AutomationId` table to `fixtures/automation-ids.txt` both ways, and its menu row to the rule the row states; open item 15 closes | *The hosting guide's id table, held to the fixture* |
| **PR #15** | Plan 00031: a fold follows its lines and keeps the name it was collapsed under, so an edit under the editor's folds no longer breaks the layout before its re-diff lands; open item 12 closes | *Plan 00031 phases* |

**DiffView stays in this repository.** Templates imported a copy into AppKit on 2026-11-06, from `main` at PR #45,
under its `plans/00009` step 8, and Brian decided the same day that it comes back out: `DECISIONS.md`, *DiffView
stays in its own repository*. Nothing merged here while that ran, and what had waited landed after it. #2, the
last pull request open, was closed the same day, item 24 having superseded it.

**Plans 00001, 00003–00031 and 00033 are complete and closed**, plan 00034 is in progress
(below), and plan 00002 was rejected on its own review before any code was written. **Plan 00032 is parked on
ClaudeForge** (item 10), waiting for the live-log window to be published as a package. ⛔ **It stays an
untracked draft — Brian, 2026-10-13**, asked after a resume found it and told it is research with no copy
anywhere; do not commit it and do not re-raise it. *History — plan by plan*
below is each plan's account as it closed, and the per-plan tables under it are the verifications.

**The three CI defects are history**, and the section of that name below is their record. The first
execution of the workflow plan 00018 wrote dormant found three defects that had been green on this
machine for twenty-three plans, two of them invisible from a developer checkout by construction;
A and C are retired, and **B is the one that leaves a standing rule** — a packaging check must pack
the configuration the suite built, so `PackagingTests` reads it from `AssemblyConfigurationAttribute`
rather than naming one. What survives as practice rather than as news is in *Running it*: a local
green is evidence about one machine, and CI judges the claim.

⭐ **`plans/00034` is approved, committed and frozen; all twelve of its steps are done, step 11 with
step 7, and so is the start-up none of them names, built ahead of step 9 on Brian's word of 2026-10-29.**
`AgentBaseline` consolidates many `CLAUDE.md`/`AGENTS.md` into one baseline: a fixed editable left
accumulator against a cycling queue of candidates, section-shaped take / leave / drop / defer, decisions
persisted across runs. Approved 2026-10-14 and committed as its own change before any code, so ⛔ **it
is never edited again** — drift comes here, and superseding it means a new number. **What is left is what the plan
is done by: one real consolidation across Brian's machines, with the baseline distributed.** The tool opens on what its command line names now — a manifest or a path list, a
seed, and the decision file an earlier save wrote — and says what the corpus left out before the window
opens, so the real consolidation the plan is done by can be run at all. The window's platform lifetime,
the one part of it no headless test reaches, was run by hand the same day and opened, drew and closed.

⭐ **Brian chose how the consolidation runs, 2026-10-30.** The session gathers each reachable machine's
`~/.claude/CLAUDE.md` over the tailnet, read-only, into a corpus outside the repository and writes its
manifest; Brian reviews it in the window; and nothing is written back to any machine until he has
approved the baseline's exact text, each machine's own file backed up beside it first.

⭐ **Resumed 2026-11-10, on Brian's word through `/choices`.** The corpus was gathered again, each copy's SHA-256
equal to its original's: JANUSSER6, the seed, 21,841 bytes; JanusHalo 17,032; brianb-2025 18,324. JANUSWAX2 was
offline, and had no global `CLAUDE.md` on 2026-10-30; the Surface Pro joins a later run, from the decision file a save
writes. The review window is open on a tool published from `main`, two candidates against the seed. ⛔ **brianb-2025,
a Windows machine, is reached through Windows OpenSSH and never through Git Bash's `ssh`**: only the first reaches
1Password's agent, through its named pipe, and that agent holds the key brianb-2025 accepts. Git Bash's `ssh` offers no
key at all and is refused, which read as brianb-2025's SSH having broken when nothing had. JanusHalo answers Tailscale
SSH and needs no key.

The three decisions that had been open were settled first. Decision 9c stores an edited take's
**resulting text and a hash of the source section over normalised text**, per decision 6, because
verifying an edit against its source needs the source *then*, the result and the source *now*, and
the edit is gone when the session ends. **Decisions 15 and 15b** govern ingest: build and tool output
is pruned during traversal and counted, a directory holding a copy of one of our own documents is
walked and each skip named, a pointer file is no candidate at all, and a drop is judged safe by
document identity rather than by body hash.

**Step 1 is the project and the proof that something builds it.** `src/AgentBaseline` and
`tests/AgentBaseline.Tests` join `DiffView.slnx` as `IsPackable=false`; the build is clean at 0
warnings under `TreatWarningsAsErrors`, and the suite measured **709** here against 706 before it,
judged `healthy` by `catch-crash --check --expect auto` rather than by reading a summary. All three
new tests were proven able to fail before the commit, each by the test it names rather than by a
different one. ⛔ **No Avalonia and no Markdig reference yet**, deliberately: a Markdig pin touches
`Directory.Packages.props`, which AGENTS.md §5 names as a pin and which may owe a mutation run of
its own.

⛔ **And step 1 found a step-order hazard in the plan, which is recorded here because the plan is
frozen.** `AccessibilityCoverageTests` asserted that the library's and the demo's two subjects account
for every element its scan of `src` finds, so **the first `.axaml` under `src/AgentBaseline` made
that equality false** — and the failure named neither this project nor this plan. Step 1 read the plan
as putting the window at **step 5** and the `src` gates at **step 11**, so steps 5 to 10 would run
red — and step 5 turned out to need no window, so the step that brings the first markup is the one
that pays. ⭐ What step 1 left instead of an edit to the plan was a tripwire with its instructions
attached, `ProjectShapeTests.No_markup_lives_here_yet_and_the_first_file_that_does_owes_a_gate`, retired
by step 7 as it asked: it failed on that first markup file, said to pay step 11 in the same change —
this project's own subject, its own measured floor, `AutomationProperties.Name` on every interactive
control, `BNXQ1004` clean — and said to delete itself once that was done. A plan's step order is not a
contract the suite enforces; this is how one got enforced anyway.

**Step 2 is the parse, and three of the plan's own notes about Markdig were measured sharper.**
`MarkdownOutline` takes Markdig as a locator only — levels and line spans from the tree, every line
of text from our own array — and is the one place Markdig's 0-based lines meet the 1-based numbers
everything downstream uses, as `PaneMetadata` is on the library side. Markdig **1.4.1** is pinned,
app-only: `AgentBaseline` is `IsPackable=false`, so it reaches no package, neither shipped assembly
and none of the gates. The build is clean at 0 warnings and the suite measured **726** here against
709 before it, judged `healthy` by `catch-crash --check --expect auto`.

⛔ **The plan's instruction to read a heading's line from `Line` is wrong for a setext heading**, and
the fixture it names would have found that only after the fact. Measured against 1.4.1:
`HeadingBlock.Line` is the **underline** row, not the text row — and the text may run **several**
lines above it, so `Line - 1` is wrong as well. `Span.Start` resolves to the true first line in every
shape measured, so the span is what the parse reads; a section built from `Line` would begin at
`=====` and silently drop its own heading text. Two further corrections of the same kind:
`HeadingBlock.Lines.Count` is **-1** rather than the empty the plan expected, and — the one with the
widest reach — **without `UseYamlFrontMatter` a document's front matter parses as a level-2 setext
heading whose title is the YAML body**, the closing `---` reading as an underline. Every
memory-shaped file would gain a heading nobody wrote, and it would look like real data. One pipeline
call is the whole fix, and §4's *"front matter is detected so it is never mistaken for a setext
heading"* is what it buys.

⚠ **And a namespace one word from a collision was avoided rather than diagnosed.** A `Markdown`
segment under this project would shadow Markdig's own `Markdown` entry point — C# walks enclosing
namespaces before global, so `Markdown.Parse` would not compile — which is AGENTS.md §1's shadowing
rule met from the other direction, by a dependency rather than by Avalonia. The parse carries no
sub-namespace.

⭐ **The harness that proved the tests also found one that nothing could break**, which is the part
worth keeping. Twelve mutations, each declaring the test that must fail under it, all twelve killed
by the test they name — and the run reports which tests **no** mutation killed, because a test
nothing can break proves nothing. It named three. `Line_endings_do_not_move_a_heading` compared
**positions** across LF and CRLF, and positions agree even with normalisation removed: Markdig counts
`\n` natively, so what a CRLF source leaves behind is a stray `\r` in each section's *text* and
nowhere else. It compares whole sections now, and the mutation kills it. The other two ask about
**Markdig's** CommonMark compliance rather than about our code — `#NoSpace`, and a `#` at column 0
inside a fence — so no mutation of ours can reach them: they carry `// inert-at-pin: Markdig 1.4.1`,
which is §5's own idiom for an assertion that cannot fail being marked rather than claimed.

**On whether the new pin owed a full mutation run, which the plan left to be confirmed rather than
assumed: it does not, and the mechanism is the reason.** A pin change invalidates the gates' proof
through an `inert-at-pin` marker, and `--guards` reports **81 guards, exit 0, no marker standing** at
`2026.3.928`; the gates read the two shipped assemblies and the model package, and `AgentBaseline` is
none of those. ⚠ **Item 14's XamlQuality move is a different matter, and is larger than "move the
pin"**: `Directory.Packages.props` records that each release renamed every rule id and changed what a
rule counts as inspected, so **a move re-opens every rule's reading** — which is what plan 00028 was.
The handoff's advice to pay one mutation run for both therefore buys less than it looks, and step 2
is landed on its own.

**Step 3 is ingest normalisation, and it was measured against JanusHalo's real file rather than
against a recollection of it.** `IngestedDocument` keeps the raw bytes as an immutable copy and
decodes through `PaneSource.FromBytes` — the library's own decoder rather than a second one, since
this text is what the app hands the diff control at step 5 — then normalises line endings and
unwraps. `ListUnwrap` does the unwrap, detected structurally as decision 8 requires: setting front
matter aside, the only block is a list whose only item contains a heading. The app now references
`DiffView.Core`, which reaches no gate for the reason Markdig does not. The suite measured
**754** here against 726 before it, judged `healthy` by `catch-crash --check --expect auto`.

⭐ **The round trip was run against the real file itself**, read over Tailscale SSH and not committed:
unwrapped one level with no refusal, the same eighteen headings before and after, the raw bytes
untouched — and **re-wrapping the unwrapped text reproduced all 18,196 bytes**, so the unwrap is
lossless on the one real document it exists for. The committed fixture reproduces the shape that
measurement found, including the detail step 2's fixture lacked: the real file's blank lines are not
empty but two spaces, the indent itself.

⛔ **Markdig's `Column` and `ColumnWidth` are tab-expanded columns, not character indices** — measured,
`-\t` reports a width of 4 — while the unwrap removes characters. The two agree only while no tab is
involved, so the unwrap's safety is two guards: the marker on the first line is verified character
by character, and a tab anywhere in a line's indent is refused. ⚠ **The first draft of the tab check
read only the characters it was about to remove, and was wrong in a way nothing that counts
characters can see.** A tab stop is absolute: in `  \t### Deeper` the tab spans columns 2 to 4, and
stripping the two spaces moves it to column 0, where it spans 0 to 4 — the heading becomes an
indented code block with every character intact, so even the test that every non-whitespace
character survives passes. The check reads the whole indent now, a test asserts the heading
survives, and a mutation restoring the first draft is killed by it.

⚠ **One reading of decision 8 the plan leaves open, made here rather than assumed.** A one-item list
with no heading — `- See README.md` — is structurally wholly nested in a list item too, and is left
alone: the heading is what separates a wrapped document from a list somebody wrote, and unwrapping
that one would delete its bullet and gain no outline. A test pins it, so the reading is visible
rather than an accident of the code.

**Twenty-one mutations, each declaring the test that must fail under it, and all twenty-one were
killed by the test they name; none of the step's twenty-two tests went unkilled.** The one worth
having is the mutation that restores the tab check's first draft: the two-column tab is invisible
to every assertion about characters, and only the heading set sees it.

**Step 4 is the corpus, and the real disk set three of its rules where the plan's words did not.**
`Corpus` gathers every candidate for one target at once — named in a path list or a manifest, or found
by a manifest's walk — ingests each through step 3, labels it, and reports everything it left out.
`Queue` then diffs each against a named seed through the public `DiffDocumentBuilder.Build`, the N−1
diffs §5 says the control does not do, and orders them. A mixed set is refused before a byte is read,
a missing candidate is reported by the label it was given, and the corpus never picks its own seed —
decision 9b's *never implied by ordering* is a refusal, not a default. The suite measured **807**
here against 754 before it, judged `healthy` by `catch-crash --check --expect auto`.

⛔ **A worktree is not where the plan's word puts it.** Measured under `C:\c\cl` to five levels, every
worktree directory is Claude Code's own `<repository>/.claude/worktrees/<name>` — thirteen of them, none bare —
while `reference/<name>` and `bundles/<name>` hold checkouts named after the repository they copy
(`C:\c\cl\bundles\ClaudeForge`). So a copy's document identity is read per kind: a worktree is a copy
of the repository holding it, the parent of `.claude`, and a reference or a bundle is a copy of the
repository it is named after. ⛔ A copy under `Beta/reference/Alpha/` is **Alpha's** document, which a
rule reading the holding directory gets wrong. Where copies nest — all eleven `GraphVizDotNet`
worktrees carry their own `reference/` — the innermost says what the file is. Each copy is named with
the candidate holding the same document, whatever version either is, or with nobody, and that is the
line to read before re-admitting one by `include`. ⚠ Two `graphviz` test-data directories are named
`reference` as well, so tier 2 will name what they hold as copies: §7's residual, and the reason every
one is named.

⛔ **And `new EnumerationOptions()` skips hidden entries, which on Linux is every dot-directory.**
Measured on Ubuntu 26.04 under WSL: it dropped `.dotdir` and `.dotfile`, where the overload taking no
options kept both. So a listing taken with that default never sees `.claude` and finds no worktree
there, and on Windows it misses `.git`, which Git marks hidden — a pruned directory counted on one
platform and not another. The listing passes `AttributesToSkip = 0`, the tier-1 test marks its `.git`
hidden, and a mutation restoring the default is killed by it. The same probe found a link to a
directory enumerating as a directory carrying `ReparsePoint` on Linux as on Windows, so one check
refuses to follow both.

⚠ **Five readings the plan leaves open, made rather than assumed.** *Tier 1's membership*: decision 15
names five and "their kind", so it is the global prune list less `worktrees`, which the plan makes
tier 2 — and measured, of 253 instruction files within seven levels of `C:\c` none sits under a name
that adds, so the class costs no candidate here; `build` and `packages` are its likeliest false prunes,
and a named path is the way back. *Divergence order*: most changes first, a change being one of the diff's blocks,
because decision 11 makes a take stale every candidate reviewed before it, so the candidates likeliest
to give the most go while the fewest lie behind them; a tie keeps the input's order. *A path list walks
nothing*: a walk must know which file it is looking for and a path list names no target, so a
directory in one is refused with the reason. *A pointer inside a copy is the copy's line*, not one
repository more, since the plan's 90 of 236 counts pointers outside copies. *A walk root is never
tiered*: pruning governs what a walk meets below the path written down. Beyond those, links are not
followed, a directory that cannot be read is named and the walk goes on, and an `include` that
re-admits nothing is reported, so a mistyped one shows.

**69 mutations, each declaring the test that must fail under it, all killed by the test they
name, and none of the step's 37 tests went unkilled.** A first proof of 56 passed clean, and a judge
pass over it still found nine branches nothing asserted — the per-name count of pruned directories, a
seed that is a pointer, a file that exists and cannot be read, malformed manifests among them — so
"every test can fail" is not "every branch is tested", and each of the nine has its own test and
mutation now. The two worth having are the step's own. A walk
that descends into build output is killed by the traversal assertion, which comes first and whose
message the harness checks is the one that fired: it is the assertion a walk that filtered afterwards
cannot pass, where every assertion about candidates can. A copy judged held only when its text matches
— the hash rule — is killed because the fixture's copies are older versions, never byte-identical
ones. Every subject was restored and hash-verified after each mutation, and rebuilt from the restored
source.

⭐ **And the plan's own corpus measurement was 4.5× short, which a local scan settled rather than a
census.** §2 recorded 14 project files over 5KB in `C:\c\cl`; the whole of `C:\c` carries **63** —
42 `AGENTS.md`, 21 `CLAUDE.md` — out of 246 once copies are excluded, the largest **243 KB**. So
decision 14's claim that the project corpus is where N actually is no longer rests on the machines
that refused SSH, and §8's warning that the N-way *sizing* might not survive a wider count is
discharged.

**Step 5 is cycling, and it needed no window.** `ReviewSession` seeds the view's left once, with the
seed's normalised text, as the accumulator — editable, because merging two phrasings is typing in
it — and moves through the queue by assigning the right alone, which is read-only. Next and previous
stop at the ends rather than wrapping, as F7 stops at the last change; a jump outside the queue is
refused with nothing moved; and a queue holding only the seed is refused before the view is touched,
since a file has nothing to offer against itself. The verification asks for a host on a
hand-advanced clock that this project writes, `CompositeHost` being internal to the library's tests,
and `ReviewHost` is it: a real `SideBySideDiffView` in a headless window, driven through the public
surface alone — it awaits `BuildCompleted` where `CompositeHost` awaits the internal `CurrentBuild`,
and finds each pane by the part name the view publishes. The fake clock and the log sink are linked
from the library's tests rather than copied, as `RepoPaths` already was. ⛔ **Every edit is typed**,
because an edit made on the document directly is never refused: a session that forgot to open the
left passes a test that edits the document, and stops the person at the keyboard. The suite measured
**816** here against 807, judged `healthy` by `catch-crash --check --expect auto`.

⛔ **There is no markup, so the tripwire still stands — decided, not drifted into.** Step 1 read the
plan as putting the window here; the plan's step 5 asks only for a host this project writes and an
assertion about the view, and neither needs a window. The window arrives with the first step that
needs a UI affordance —
step 7's *cycle with the next command* at the latest — and pays step 11 in that change, as
`ProjectShapeTests` says. ⚠ **And paying step 11 will touch `scripts/`, which decision 13 and §4
rule out.** A guard is proven only when a mutation makes it the first assertion to fail, every
mutation lives in `scripts/mutate-gates.cs`, and a full run fails on any guard no mutation trips
first — so the app's subject and its floor each need a mutation there, and step 11's full run cannot
pass without them. Decision 13's reason, no synthetic driver, is untouched by that; its wording is
what cannot hold.

⛔ **A source equal to the one a side holds is not assigned at all** — measured, then read in Avalonia
12.1.2's `EffectiveValue<T>.SetAndRaiseCore`, which raises a change only when
`EqualityComparer<T>.Default` says the value differs. `PaneSource` is a record, so re-seeding the left
from the identical seed is harmless, and the first assignment that differs in any member — the text,
the title, the path — replaces the document and takes every edit and the undo stack with it. The
proof's first mutation re-seeded the left with the seed's bare text on every cycle and **survived the
cycling test**: it replaced the left once, at construction, before anything was typed, and every cycle
after that assigned an equal source. It was re-pointed at the plausible version of the defect, a left
title that counts the candidates, which the cycling test kills. AGENTS.md §6's *assigning
`LeftSource` / `RightSource` replaces that side's `TextDocument`* holds of a different source only.

⚠ **Neither source carries a path, which is decision 9 arriving five steps early.** `Save` writes a
side to its source's path, and the header's menu offers it the moment the side is dirty, so a left
built with `PaneSource.FromFile` — the obvious way to write it — would have offered to save the
accumulator over the seed machine's live file from this step on. A test edits the left and asserts
that the view cannot save it and that the seed's bytes are unchanged.

⚠ **One reading the plan leaves open, made rather than assumed**: every title ends in its candidate's
file name — `baseline from <seed> — AGENTS.md`, `<label> — AGENTS.md` — because the control chooses a
pane's grammar from the title's extension when there is no path, and a title of the label alone would
highlight one candidate and not the next, as a label happened to end in `.md` or not.

**Twenty-three mutations, each declaring the test that must fail under it, all killed by the test
they name, and none of the step's nine tests went unkilled.** Four of the mutations and two of the
tests came from asking what the first proof could not see. Every fixture was plain LF,
so a session showing a candidate's bytes instead of its normalised text passed — and the queue counts
changes over normalised text, so the review would be a different diff from the one the queue was
ordered by; a test now feeds it the CRLF and list-nested shapes §2 measured. And nothing asserted the
two null guards.

**Step 6 is take, leave, drop and defer, and the stores they write to — and the negative held.**
`ReviewSession` gains the four verbs. A **take** and a **drop** are edits of the left's own document,
placed by a parse of its live text — `AccumulatorEdits`, decision 5 — and never by the diff. The
step's negative test takes a section from a candidate reordered so that the line diff pairs its Two
with the accumulator's Three, a pairing the test reads off the view's own blocks as its premise, so the
fixture cannot quietly stop misaligning; every other section comes out byte-identical. A mutation that
places the take by the alignment instead, as draft 1's `CopyToLeft` did, writes Two over Three and is
killed by exactly that assertion. Each edit is one `Replace`, so one undo takes it back and the edits
typed before it stand. A **leave** goes to the durable store and a **defer** to the session store, and
⛔ the poisoning decision 10 exists to prevent is a mutation here — a deferral written to the durable
store as a rejection — killed by the test that says what each store holds. Both stores are in memory
until step 8, which is where they are read back across a restart. The suite measured **859** here
against 816 before it, judged `healthy` by `catch-crash --check --expect auto`.

⭐ **Every edit is checked before it is written**, and that is what makes the placement safe rather than
merely right. The result is parsed, and every section the decision is not about must come out
byte-identical at the same heading path, with the text above the first heading unchanged — otherwise
nothing is written, and the refusal names what would have moved. It refuses what no placement rule can
make safe: a section whose fence never closes, which set mid-document turns every heading after it into
code; a heading a level deeper, which would re-parent the sections under it; a setext heading against a
paragraph, which takes the paragraph into its title; and — the one only this check sees — a heading
whose link resolves in its own file and not in the accumulator, so it lands under another path while
nothing around it moves.

⚠ **Readings the plan leaves open, made rather than assumed.** *Placement*: a take of a path the
accumulator holds replaces that section's content; one it lacks goes after the nearest preceding
sibling the accumulator holds and everything under it, or first under its parent — and ⛔ the parent
must be held, because a section put anywhere else sits under another heading and changes its own path,
so that take is refused with *take that section first*. *Blank lines*: a take carries a section's
content without its trailing blank lines and leaves the accumulator's own separation where it was; a
drop removes the section and the blank lines after it. *Granularity*: a section is a heading and the
lines up to the next heading of any level, so a drop that would leave sections orphaned under the
heading above is refused — drop those first. *Identity*: decision 6's hash is over that same content,
so a rule set off by other blank lines, or moved from the middle of a file to its end, is the same
version; trailing spaces stay, two of them being a hard line break. *Handles*: a section handed to a
verb must be one of the right's own, by reference — a title that reads the same, line for line, in the
candidate before is refused. *Deciding again*: the durable store keeps every decision in order and
answers with the latest; a durable decision settles a deferral of the same version, and deferring a
version already decided is refused, because the decision would stand where nobody can see it. *Undo
and hand edits*: the stores record what was decided and the left stays the operator's to edit;
reconciling the two is decision 9c's work at save, against the text each take recorded.

⛔ **And one finding the plan's identity rule did not anticipate, open item 22.** A heading path included
its document's own title, and the project corpus titles its `AGENTS.md` files per repository while their
sections agree — so no section of one matched a section of another, and every take between two
differently titled files was refused for want of its parent. Step 6 kept decision 6 as step 2 built it;
Brian settled the item on 2026-10-22, and it landed after PR #38, below.

**Fifty mutations, each declaring the test that must fail under it and, where it matters, the words it
must fail with; all fifty killed as declared, and none of the step's twenty-seven tests went
unkilled.** Two more were considered and left out as **equivalent**, each read before it was dropped: a
take written as `left.Text = …` is one `Replace` over the whole document in AvaloniaEdit, so the text
and the single step of undo come out the same; and a sibling search walked past the parent finds
nothing more, no section before its parent sharing that parent.

⭐ **The proof harness is committed now, and a step's proof is data beside its tests** — Brian,
2026-10-20: *"keep your reusable tools around and make any reasonably reusable tools reusable"*. Steps
2 to 5 were each proven by a script re-made in that session's scratchpad, and the handoff for this
step said to rebuild it from a description. `scripts/mutate-behaviour.cs`, the committed sibling, could
be pointed at nothing but the library's tests; it now reads a set named by `--set` — one per step under
`tests/AgentBaseline.Tests/Mutations/`, `outline`, `ingest`, `corpus`, `review-session` and
`section-decisions` — judges a named killer and the words it must say, fails a full run on any declared
test no mutation killed, and reverts each edit from a snapshot, so a proof runs before its work is
committed. It honours the gates' `inert-at-pin` marker as well, which step 2's two tests of Markdig's
CommonMark compliance have carried since that step's own proof named them: a marked test is excused
while the set's pins still hold its version, a moved pin or a marker in no test is a setup fault, and a
kill of a marked test fails the run, the marker having been wrong. Ported from the old scripts and run
again over this step's code, **126 mutations, all as declared, over 85 declared tests, every one
killed but the two excused as inert at Markdig 1.4.1** — the evidence that step 6's changes to
`MarkdownOutline` and `ReviewSession` left the earlier steps' tests guarding. The harness proved its
own tests the same way, **30 mutations, all as declared, every one of its 24 tests killed**, from a
copy of itself, because the tests it judges rebuild the script it would be running from. ⚠ **Porting
step 4's proof found the harness's first reader of a test file wrong**: it matched an attribute's
brackets, stopped at the `]` inside step 4's `[InlineData("""{ "candidates": [ 3 ] }""")]` and lost
the theory, so `--check` called three mutations'
killer undeclared — a test the reader never saw, reported as one nobody wrote. It reads by lines now,
against a fixture of that shape, and a test file in which it finds no test at all is a setup fault
rather than a file with nothing to judge. ⚠ This touches `scripts/`, which decision 13's wording rules
out and its reason — no synthetic driver — does not: the second such drift, after step 11's, and
recorded as one.

⭐ **And the proofs run in parallel now, and only where a change owes them** — Brian, 2026-10-20, of the
sequential run that measured them: *"is there a better way to do this?"*, then *"Do this task here"*. A
mutation cost about twelve seconds, three-fifths of it the build and two-fifths the test run, and the
206 went one at a time: **50.7 minutes**. `--parallel <n>` deals each set's mutations into `n` worktrees
cut from `HEAD`, each given this checkout's state — uncommitted work included, written as a git tree
through a temporary index so that nothing is committed — and judges the shards as one run per set;
`--owed <ref>` runs only the sets a change touches; and each mutation's build skips the restore and,
when it names its killer, runs only the set's test classes, two trims measured at 6.4 s to 4.5 and 6.0 s
to 1.7 before either was made. Measured on this box, sixteen logical CPUs, over the five AgentBaseline
sets — the same 176 mutations each time: **40.2 minutes** one at a time before the trims, **32.8** in
one worktree with them and **16.5** in four, so the trims are worth about a fifth and four worktrees run
about twice as fast as one rather than four times, each shard's builds sharing the CPU with the other
three's — an earlier four-worktree run was through the same five in about 14, inside a run of all six
that took **21.1** for 214 mutations, so the box's own load moves these by minutes. Every run gave the
sequential run's verdicts mutation for mutation — corpus 37 tests killed, ingest 22, outline 15 with two
inert at Markdig 1.4.1, review-session 9 and section-decisions 27. ⚠ **A build's telemetry can outlive
it in a worktree**: Avalonia's `Avalonia.BuildServices` starts a collector before each compile, and it
kept its working directory under the worktree's `src/` for minutes after, so the one-worktree run's
directory would not delete — the harness named it and the remedy, and the verdicts stood.
`AVALONIA_TELEMETRY_OPTOUT=1` stops the collector, and since 2026-10-22, at Brian's choice, every build
and test run the harness starts is given it. ⚠ **The harness's own set failed that first run of all six,
and how it failed is the argument for a green mutation in every set.** A new test of the dry run checked
that set itself, whose edits stop applying while one of them is in place, so it failed under all 38 of
its mutations, and the mutation naming it as killer read as proving it while proving nothing: every red
mutation read as killed as declared, and only the set's one green mutation, going red, said a word. Four
of the six sets then carried none, and in the kills the run kept none of their tests was killed by more
than eight of its set's mutations. ⭐ **On 2026-10-21 each gained one** — corpus, ingest, review-session
and section-decisions — in the file most of its mutations edit, each equivalent by a stated law rather
than by what the tests happen to read: addition and `Math.Max` commute, and interpolating strings with
no format is concatenating them. Proved in four worktrees: **all 167 of the four sets' mutations as
declared**, every declared test killed as before and each control green, in 9.7 minutes — the four
controls the only change from the sequential run's verdicts. A check for a test killed by every mutation
of its set was weighed and left out: as a fault it misfires on a small set aimed at one test, which
every mutation kills legitimately, and as a warning it says nothing a green control does not,
deterministically, once every set carries one. ⭐ **And on 2026-10-22 the harness refuses a set holding
red mutations and no green one**, judged on the whole set — Brian's choice over a test of this
repository's sets, the rule being the method's and going where the harness goes (DECISIONS.md). The last
run before the pull request took all six sets in four worktrees on the harness as it ships: **all 226
mutations as declared**, every declared test killed or excused at its pin, in 24.4 minutes — the four
controls the only change from the sequential run's verdicts. The test reads a fixture now,
`set-edits-its-runner.json`; the run's refusal gained a test and a mutation of its own, and so did the
trims — `--list` names what each run filters to and whether its build restores, and four mutations each
break one of the rules it holds. The set again, in four worktrees: **43 mutations, all as declared,
every one of its 34 tests killed**, in 8.6 minutes. ⚠ It is also the second runner of this idea on the
estate: `Bennewitz.Ninja.XamlQuality`'s `tools/mutate.cs` holds each defect to the exact set of tests
that must fail, works in copies of the tree that rebuild only what a defect touches, and refuses a run
estimated past thirty minutes, where this one judges a set's completeness, honours `inert-at-pin`, keeps
green controls and runs owed sets only. Converging the two is open item 23.

⭐ **Open item 22 landed after PR #38: a document's title is in no heading path** — Brian's decision of
2026-10-22, `DECISIONS.md`. `MarkdownOutline` reads a document's first heading as its title when every
heading after it is deeper, and leaves the title out of every path, its own included:
`## 1. Hard invariants` is one rule in every `AGENTS.md` that opens on it, a take between two files
titled differently goes under the accumulator's own title, and the titles are versions of one section at
the empty path, which a refusal names as *the title* rather than as `""`. ⚠ **Two readings the decision
leaves open, made rather than assumed.** *The top* is the outline's and not level 1, because a path is
built from what sits under what: `## Notes` over `###` reads as `#` over `##` does, title or not. *A
document of one heading* is all title. Measured that day on the corpus decision 14 tunes against: every
one of the 26 project files under `C:\c\cl` with a heading — each `AGENTS.md`, and each `CLAUDE.md` that
is more than a pointer — has a title, and both global `CLAUDE.md`s read, this box's and JanusHalo's,
open on the same two top-level headings and so have none. ⚠ **What it costs**: whether a document has a
title is a property of the whole document. A take or a drop that would give it one or take it away
renames every section under it, and the guard refuses that — dropping a childless `# Fable family` from
the global `CLAUDE.md` is refused where it was not before
(`A_drop_that_would_leave_one_heading_at_the_top_is_refused_because_it_would_become_the_title`) — and
two copies of one file that differ in it share no path, which no copy measured does. Eight tests and
eleven mutations, five in `outline` and six in `section-decisions`; the four sets the change owed, run
in four worktrees: **121 mutations, all as declared**, every declared test killed or excused at its pin
— ingest 22, outline 18 with two inert at Markdig 1.4.1, review-session 9 and section-decisions 32 — in
10.4 minutes. The suite measured **880** here against 872, judged `healthy` by
`catch-crash --check --expect auto`.

⭐ **Step 7 is the loop end to end, cycling by the *next* command — and the window that command needed
paid step 11.** `ReviewWindow` hosts the view with the review's commands — *Previous* and *Next
candidate*, *Take*, *Leave*, *Defer*, *Drop* and *Save baseline…* — and ⭐ **the next command is F8, the
previous one Shift+F8**: one key along from the F7 that walks a candidate's changes, and bound by neither
the view's key map nor AvaloniaEdit. The bindings are the window's, so they fire whichever pane has the
keyboard, and at either end the window says so and moves nothing, as F7 stops at the last change. A verb
acts on the section at its own pane's caret — take, leave and defer on the candidate's at the right's,
drop on the accumulator's at the left's, and since open item 52 only while the window marks that section —
and every outcome is said in the window, a refusal included. A
save writes the accumulator to a path the operator chooses, as LF and UTF-8 without a byte-order mark,
with a provenance report beside it, `<name>.provenance.md`: the seed, the queue in review order and every
durable decision in the order made. ⛔ **It never writes over a file the corpus read** — the seed's or a
queued candidate's, for the baseline or for its report, compared without case — because a save dialog
names the seed machine's live file as easily as the view's `Save` would have written over it.

The step's verification is
`ReviewWindowTests.The_loop_end_to_end_takes_a_section_cycles_by_the_next_command_takes_another_drops_one_and_saves`:
over three candidates, the seed and two to review, it takes a section at the right pane's caret, presses
F8 in that pane, takes another, drops one at the left pane's caret and saves — every step through the
window, each button clicked through its automation peer as a harness would — then asserts the saved
bytes, the report and the seed's file untouched. Twelve more tests hold the rest, among them that F8 works
from either pane, that each verb reads its own pane's caret where the two panes hold different sections at
one line, and that a save refuses a path differing from a candidate's only in case. The suite measured
**892** here against 880, judged `healthy` by `catch-crash --check --expect auto`.

⚠ **Readings the plan leaves open, made rather than assumed.** *The report is the decision log and
nothing more yet*: whether the saved text still carries what each take took — after an undo, or a take
edited by hand — is decision 9c's to mark at step 10, beside step 9's staleness, so until then its
*taken* is the decision made and not a claim about the text. *The report's place* is beside the
baseline, named so that a walk for the baseline's own target never finds it. *A caret above a pane's
first heading* is in no section, and a verb there says so and does nothing. *A window holds one review*;
a second is refused. ⚠ **And nothing launches the window**: `Program` still exits 2, having no way to be
told a corpus and a seed, so the window is reached by the tests alone — the start-up the plan's twelve
steps do not name, and which the real consolidation needs.

**Step 11 is paid in the same change, as step 1's tripwire asked, and the tripwire is retired.**
`AccessibilityCoverageTests` accounts for three markup-bearing subjects under `src` now, the review window
the third, `BaselineWithin`, with a floor of its own: the window carries **8** of the elements `BNXQ1002`
inspects — seven buttons and the view, read by setting the floor past them — and the floor is 4. The
stock names' accounting gained the same third term, the buttons being stock names. Every interactive
control in the window carries `AutomationProperties.Name`, and an `AutomationId` besides, and `BNXQ1004`
reads it clean, there being no grid in it. `scripts/mutate-gates.cs` gained four mutations — the subject
widened and narrowed, the stock term dropped, a button's name removed — so it carries **116**, and the
gate files hold **82** guards, the new floor among them. The full run the gate file owed, in four
worktrees over the step's commit: **all 116 as declared** — 112 killed by the test each names, 2 by the
build and 2 green by design, nothing unexpected — and all 82 guards tripped first, in 15.7 minutes. ⚠
**This is the drift from decision 13 that step 5 foresaw**: `DECISIONS.md` records it beside step 6's,
each for a proof harness and neither for the synthetic driver that is the decision's reason.

**Fifty-four mutations, each declaring the test that must fail under it, all as declared, and none of
the step's thirteen tests went unkilled** — `review-window`, with a green control. Run in four worktrees
beside the two sets the change to `ReviewSession` owed, `review-session` and `section-decisions`: **135
mutations, all as declared**, every declared test killed, in 15.6 minutes. ⚠ Five of them are killed by a
wait: a key bound to nothing, or a button wired to the command that cannot move, starts no build, and the
host waits its 30 seconds for one before it says so.

⭐ **Step 8 is the two stores across a restart — and the durable one is a file now.** A save writes it
beside the baseline and its report, `<name>.decisions.json`: every decision every run has made, in the
order made, each take this run made read against the text being saved for decision 9c. A later run is
handed what that file holds — `DecisionFile.Read` into the review's `earlier`, through
`ReviewWindow.Review` or `ReviewSession` — and begins from it, its own decisions going after. The file is
JSON, read as strictly as the manifest: a key, a kind, a shape or a version it does not know is refused
rather than skipped, and so is a take whose hash is not its text's. ⛔ **Its kinds are closed at decision
10's three, so a deferral cannot reach it even by hand**, and the session store is never written at all:
a later run begins at the first candidate with nothing put off. The report beside a save lists the
decisions this run made and counts the earlier ones, which the file keeps.

The step's verification is four tests of `RestartTests`, each run deciding, saving and being disposed
before the next is built from the files on disk.
`RestartTests.Decisions_saved_with_a_baseline_are_found_by_the_next_run_and_nothing_put_off_is_among_them`
leaves, defers, takes and drops, and a new run finds each decision but the deferral, whose version is in
the file neither as a hash nor as words, and is offered again.
`RestartTests.A_reworded_version_of_a_rejected_section_is_presented_again_and_an_identical_one_is_not`
asks of the same words on the machine they were left on and on another — not offered — and of the rule
reworded — offered. ⭐ Decision 9c's three points are the other two.
`RestartTests.An_edited_take_is_saved_with_its_result_and_the_hash_its_source_had_over_normalised_text`
takes JanusHalo's section from a file nested in a list item and in CRLF, edits it by hand and saves: the
file holds the text taken, the result typed and the source's hash, restated in the test as SHA-256 of
the normalised text and not of the bytes the machine holds.
`RestartTests.An_edit_whose_source_is_unchanged_reads_your_edit_stands_and_one_whose_source_moved_reads_re_review`
then reads JanusHalo again — unwrapped and LF now, but saying the same — as *your edit stands*, and
rewritten as *re-review*, with the result to review it against. Five more hold the save's reading of each
take, its refusals and the window's part, and twenty-seven the file's own format, twenty-five of them
refusals. The suite measured **928** here against 892, judged `healthy` by
`catch-crash --check --expect auto`.

⚠ **Readings the plan leaves open, made rather than assumed** — `DECISIONS.md` has each with its reason.
*When*: the file is written at save and never as a decision is made, so it describes the baseline beside
it, and a review abandoned before its save loses its decisions with its accumulator. *Edited*: a take is
read while it is the last take or drop at its heading path — the same text, and it stays taken;
different, and it is edited, with that text as its result; gone, and it is edited with none — while a
take a later one replaced is history, kept as taken, and two sections at a take's path refuse the save,
as they refuse a take. *Presented*: a version is offered while the store has decided nothing about that
exact identity, and an edited take of that very candidate, still governing its path, is asked of its
source, the hash taken against the hash now. *The source* is a label, so a candidate relabelled in a
later run is answered by identity alone. ⚠ **And nothing in the window reads a standing yet**: the right
still shows every section, decided before or not, and how a later run is pointed at the file is the
start-up's, which the plan does not name.

**Fifty-six mutations, each declaring the test that must fail under it, all as declared, and none of the
step's twelve tests went unkilled** — `stores`, whose green control compares two hashes the other way
round. Three of `section-decisions`' mutations were re-pointed at `SectionIdentity.HashOf`, now the one
hash function a review and a decision file share. Run in four worktrees beside the three sets the change
owed — `review-session`, `review-window` and `section-decisions`: **191 mutations, all as declared**,
every declared test killed, in 12.9 minutes.

⭐ **The start-up is built ahead of step 9, and the tool opens on a corpus now.** None of the plan's
twelve steps names it, and the real consolidation the plan is done by needs one, so Brian decided on
2026-10-29 that it comes next, as a change of its own — drift, which `DECISIONS.md` records as *Plan
00034's start-up is a command line naming a corpus, a seed and a decision file*. The command line is
`--manifest <file>` or `--list <file>`, with `--seed <label>` and `--decisions <file>`, and
`Startup.Parse` infers nothing from it. `Startup.Prepare` reads the decision file before the corpus, so a
mistyped one is refused before any walk; refuses a seed named twice over or not at all; and refuses a
seed that is all the corpus holds before a window opens, through the session's own
`ReviewSession.WhyNothingToReview`. `Startup.Describe` says what is reviewed, against which seed, with
how many earlier decisions, and every line of the corpus report — the report step 4 built and nothing
showed until now. `App` is code and no markup, applies Semi and the DiffView styles, and opens the window
through `Startup.Open`.

⭐ **And the line under the panes says what the durable store knows about the section at the right
pane's caret** — Brian's choice of the same day, the library having no way to hide a decided section:
*"One" — already left, from "machine 1"*, *not decided yet*, or an edited take's *your edit stands* and
*re-review*. It is said as the caret enters a section and not as it moves within one, so a verb's outcome
stays until the operator moves on, and moving to another candidate clears it.

The verification is twenty-eight tests. `StartupTests` holds the command line and its nine refusals, the
plan from a manifest and from a path list read against its own directory, every refusal of a seed, a
decision file and a corpus file, the lines said before the window and the ones the corpus report
becomes, and `Program.Run`'s exit codes and streams, the review it runs passed in so that only the
platform lifetime is out of a headless test's reach;
`StartupTests.The_window_opens_on_the_plan_with_every_earlier_decision_in_its_store` opens the window on
a plan. `StandingLineTests` drives the line through the window: a version an earlier run left, a move
within a section, a caret in no section, a candidate come back to. The suite measured **956** here
against 928, judged `healthy` by `catch-crash --check --expect auto`. ⚠ **`App.Run`'s platform lifetime
is the part no test can start**, so it was run by hand on Brian's word that day: on a corpus of three
machines and a fourth missing, it printed its four lines — the missing one among them — opened *Agent
baseline* at 1280×800 with the seed against the most-changed candidate, drew the review as the tests do,
in a frame `PrintWindow` took with no input sent, and closed on a close request with exit code 0.

**Fifty-one mutations, each declaring the test that must fail under it or that it must stay green, all
as declared, and none of the twenty tests went unkilled** — `startup`, whose green control swaps a
conditional's arms under its negated test. The four sets the change owed besides — `review-session`,
`review-window`, `section-decisions` and `stores`, owed by the session's shared check and the window's
line — ran beside it in four worktrees: **191 of 191 as declared**, every declared test killed, in 25
minutes. ⚠ **That run's `startup` was 50 of 51**: one mutation wrote a pattern the compiler can prove
never matches, a string's length below zero, and the build refused it — CS8518, which the harness reports
as a build and not as a test's kill. Rewritten as a length no message reaches, the set ran again alone:
**51 of 51**, in 4.1 minutes. The two runs' trees differ under `src`, `tests` and `scripts` in that one
line of `startup.json` alone, which none of the other four sets reads.

⭐ **Step 9 is narrow staleness, and it is read rather than marked.** Every move of the right pane — F8,
Shift+F8 or a jump — records in the session store the accumulator's sections as the candidate leaving it was
reviewed against (`SessionStore.MoveTo`), and `ReviewSession.Staleness` reads, against the accumulator's live
text, where each candidate is stale: at a section it carries a version of its own, which the accumulator has
gained or changed since that departure and now holds in another version. The candidate on the right is under
review and never stale, one never shown has not been reviewed, and one shown again is reviewed again. Read and
not marked, typing counts as a take does and a take undone stales nothing. ⚠ **Nothing reads it yet but the
tests**: step 10's save is where decision 11 warns, and its report where an accepted staleness is recorded.

The step's verification is
`StalenessTests.Taking_a_section_a_candidate_has_no_version_of_leaves_it_unstale_and_one_it_carries_differently_marks_it`:
with one candidate reviewed and the next on the right, a take of a section the reviewed one has no version of
leaves nothing stale — though it carries versions of two other sections that are not the accumulator's — and a
take of one it carries differently marks it there and nowhere else; undone, that take takes the mark back.
Seven more hold the rest: the very version taken stales nothing, typing stales a candidate behind the one on
the right and never that one, coming back reviews a candidate again, one never shown is never stale, a drop
stales nothing, a path held twice is read as both its sections, and the store refuses what is missing by name.
The suite measured **964** here against 956, judged `healthy` by `catch-crash --check --expect auto`.

⚠ **Readings the plan leaves open, made rather than assumed** — `DECISIONS.md`, *Plan 00034's staleness is
read against what each candidate was last reviewed against*. *Since* is the candidate's last departure from
the right pane. *Its own version* is one the accumulator does not now hold. *Gained or changed* is never
*lost*: a drop stales nothing, because it decides the rule whole and would otherwise stale every candidate
carrying a version of it at once. ⚠ And passing back through a candidate clears what was stale under it, a
look and a pass being one thing to the window.

**Seventeen mutations, each declaring the test that must fail under it or that it must stay green, all as
declared, and none of the eight tests went unkilled** — `staleness`, whose green control compares two runs of
sections the other way round. `Show` became `MoveTo` and `Show`, so four of `review-session`'s mutations follow
the move to its new lines. Run in four worktrees beside the four sets the change owed — `review-session`,
`review-window`, `section-decisions` and `stores` — in 17.2 minutes, **207 of 208 behaved as declared**. ⚠ The
208th, a `section-decisions` mutation, was reported as a build because an MSBuild worker node died mid-build
under the four worktrees' load, `MSB4166`, and not because its edit failed to compile; the set ran again
alone over the same `src`, `tests` and `scripts` trees, **57 of 57**, every declared test killed, in 3.6
minutes. So all 208 are as declared, and every declared test of the five sets is killed.

⭐ **Step 10 is the save, and a save over stale candidates is made twice** — Brian's choice of 2026-10-29
for decision 11, which warns rather than refuses. The first writes nothing and asks for no file: it says, in
the line under the panes, which candidates are stale where, and that saving again accepts it. A second save
over the same staleness and the same text opens the dialog and saves; anything changed in between is asked
about again, and a save with nothing stale is made once. `BaselineOutput.Write` holds the rule below the
window, refusing before a byte is written unless what was accepted is exactly what is stale. The report says
each take as the save reads it — decision 9c's *taken, then edited* or *taken, then removed*, never *taken*
for a take the text no longer carries — and after the decisions lists the staleness accepted, or says none
was. ⭐ **And the decision file names its target now**, Brian's other answer that day and drift from the plan:
`"target"` and `"scope"`, as a manifest names them, and the start-up refuses a file written for another
target, naming both — the caveat the start-up left, closed before the first real save writes a file.

The step's verification is `SaveTests`, six tests:
`SaveTests.A_save_over_stale_candidates_writes_nothing_and_says_where_and_a_second_save_accepts_it` drives the
window over three machines, two of them stale behind the third's takes — the first save asks for no file and
writes none, the second saves and its report lists the three stale sections, and the save after it warns again;
`SaveTests.A_save_after_the_accumulator_or_the_staleness_changed_asks_again` types between the two saves, and
moves between them; and the rest hold a save with nothing stale made once, the writer's refusal, the report's
edited and removed takes with the file's target, and how staleness is said. ⛔ **The seed's bytes unchanged
after a save** is asserted where it is hardest to keep: over a seed in CRLF behind a byte-order mark, which a
save written back over it in the accumulator's convention would lose. `StartupTests` gained the refusal of
another target, by file name and by scope, a file name differing in case accepted; `DecisionFileTests` the
target's shape and five refusals. The suite measured **977** here against 964, judged `healthy` by
`catch-crash --check --expect auto`.

⚠ **Readings the plan leaves open, made rather than assumed** — `DECISIONS.md`, *Plan 00034's save over stale
candidates is made twice, and its decision file names its target*. *The same* is the staleness and the
accumulator's text together. *Each save* uses up its acknowledgement, and one the dialog ends without a file
keeps it. The file's *version stays 1*, no file having been written by a real save.

**Twenty-six mutations, each declaring the test that must fail under it or that it must stay green, all as
declared, and none of the six tests went unkilled** — `save`, whose green control builds this run's decisions
as a list rather than as a collection expression. Six more in `stores` hold the decision file's target and
scope, four in `startup` its refusal, and seven mutations follow the code they edit to its new lines. Run in
four worktrees with the seven other sets the change owed — `corpus`, `review-session`, `review-window`,
`section-decisions`, `staleness`, `startup` and `stores`: **365 of 365 as declared**, every declared test
killed, in 24.8 minutes.

⭐ **Step 12 is the record, and the plan's twelve steps are done.** `AGENTS.md` gains §10, AgentBaseline's
cross-file contracts, each with the failure it prevents and the test that holds it, beside the library's nine
sections; `CHANGELOG.md` gains the tool's first entry; and `README.md`'s layout table names `src/AgentBaseline`
beside the three projects it listed, with the tool's command line beside the demo's. `DECISIONS.md` and this
file were kept current by each step as it landed. ⭐ **The plan is not done by step 12**: it is done by one real
consolidation across Brian's machines with the baseline distributed, which is what comes next, and which is
also the trigger decision 1 names for reopening the question of a control. `DocumentationCitationTests` and
`LocaleCaveatTests` are green over the record.

⛔ **Then checking decision 15 against the real corpus broke it three times over, which is the part
worth keeping.** A figure for N means nothing without the exclusion rule beside it: on `C:\c\cl` with
no depth limit the rule as first written admitted **684** candidates where the corpus is **236**, and
**56** substantive. It missed `artifacts/` — the mutation harnesses' working repo copies, **448 of
those 684**. It had no room for the `@AGENTS.md` pointer, **90 of 236** and **314 of 684**, which also
makes content-hash dedupe actively wrong: 314 identical pointers would collapse into one entry and
take 314 repositories' presence with them. And its own safety test was the wrong question — **32 of
66** dropped files matched no kept file byte for byte, every one an *older version* of a document held
current, so identity and not bytes is what says a drop was safe. ⭐ **None of it came from re-reading
the plan**; it came from a scratch script that burned **1,174 s of CPU** proving the first wording's
cost defect by walking into it.

⚠ The open-item list below holds **one** actionable entry, item 23, whose placing is Brian's, with item 19's
attended run at 200% owed and plan 00030's draft back with him since item 14 closed; and **it emptied, refilled and emptied once
more inside 2026-10-13** before gaining the four it held until 2026-10-30 — which is the thing to take
from it rather than the state. It was empty that morning; XamlQuality then reported that the Windows driving
batches had landed and that **three of them changed under its own measurement**, which put two items
on it. Both closed the same day:

- **Item 17**, the finding with teeth — a click guard that asked the pixel what the pixel was, so it
  agreed with itself and *could not fail* for a window of this process. Fixed from the tree instead,
  and **verified by an attended run on JANUSWAX2** in three readings.
- **Item 18**, which that run turned up on the way: the interactive pass had no `exit` statement, so
  its code reflected none of its verdict — which is how item 17's own harness reported a pass over
  four failed assertions. Fixed, and proven from a session with no desktop at all.

Items 19, 20 and 21 came from measurements rather than from decisions: on 2026-10-14 the View menu
unreachable at 200%, from that same attended run, and a stray `*.received.axaml` that the build compiled
into the library and would ship; on 2026-10-15 `AGENTS.md` §9's X11 half becoming a second copy once
XamlQuality PR #83 merged the lessons it held. All three were done on 2026-10-30 on one branch,
`chore/the-small-items`, on Brian's word, and item 19's attended run at 200% on JANUSWAX2 is what is
still owed of them.

The documentary half is taken too: `docs/ui-automation-notes.md` is the pointer it was always going to
become, and `AGENTS.md` §9's three affected claims are corrected.

Everything else remains blocked outside this repository: **item 3** needs a nuget.org Trusted
Publishing policy only Brian can create (the preflight exists and is deliberately not dispatched —
*"there should be no nuget yet"*); **item 9** was dropped by his word of 2026-11-10; **item 10** waits on
ClaudeForge; **item 13** waits on GitHub rather than on its date — measured on 2026-10-19 itself,
both of PR #33's Linux legs still ran on `ubuntu-24.04`; **item 16** is shelved with its spike built
and never run. Item 6 closed with PR #28. ⚠ **Do not read a short actionable list as a
finished project**, and ⛔ **do not read the empty one that preceded it as a settled state** — a peer
repository's measurement refilled it within the day, without a line of this repository changing.

**Open item 9 is closed — its macOS by-hand run was dropped on Brian's word of 2026-11-10**, CI's macOS leg
accepted as enough, having been **skipped by instruction since 2026-10-13**. The **Windows half
was discharged**: the capture pass and the
interactive pass both ran, and what they found is in that item and in `DECISIONS.md`. An instrument is
not a run, and the run is what pays — it found a half-localized surface no gate in the suite can see,
two driver steps that reported success and did nothing, and a palette the capture half could not
photograph at all.

⛔ **Open item 10 is still parked on something outside this repository**: it waits for ClaudeForge's
live-log window to be published as a package (`plans/00032-…md` is researched to the point of
execution and must not be started before then). Read again on 2026-11-10, with AppServices at `2026.4.1110`,
the window is still app code in ClaudeForge. **Item 14 closed on 2026-10-30** — both pins moved and
every rule was re-read — and plan 00030, which waited on it, has since closed.

### What ships

`SideBySideDiffView` compares two `PaneSource`s over two `DiffPanePresenter`s, with rendered padding
holding the rows level. It carries row and word-level highlights, line-number and change-marker
gutters, headers, a banner for what failed or was skipped, a status strip, a connector gutter
between the panes and an overview map beside them; vertical scrolling is coupled 1:1, F7 and
Shift+F7 walk the changes and F6 switches panes. Above the panes sits the find bar — the query box,
the Match case / Whole word / Regex / Changed rows only toggles, the L / R / Both scope, the count,
previous / next / close, and an inline line for a bad pattern or a truncated result — with matches
highlighted in both panes, ticked down the map, and Ctrl+F / F3 / Enter / Escape driving it. Each
pane colours its text from a TextMate grammar chosen by the side's file extension, under everything
the diff draws.

Either side can be made editable. An edit rests for `ReDiffDelay` and rebuilds through the same
latest-wins worker without replacing the document, so the caret, the selection, the scroll offset
and the undo stack all survive; `IsDirty`, `Save` and `Revert` round-trip the encoding, the
byte-order mark and the line-terminator convention the file arrived with; and a copy arrow in each
number margin sends a block or a whole-line selection to the other side, as Alt+Left and Alt+Right
also do.

Unchanged rows fold behind a placeholder under `UnchangedContextRows` — `null`, `0` and `n` being
Beyond Compare's *Show All*, *Show Differences* and *Show Context* in one property, off by default.
A fold is a **row** range projected onto each side's lines through `RowProjection`, never read off a
document, which is what keeps the panes aligned; a click on a placeholder gives its run back, and so
does walking a find match into one.

A right-click anywhere the control draws opens a menu about what is under the pointer — either
gutter, the connector column, the overview map, a header or the text — through a public context
object (`DiffPaneContext`, or `DiffHeaderContext` for a header) that a host amends through an
opening event or replaces outright. No left-click behaviour changed to make room for it.

`InlineDiffView` is the same model, builder, renderers, margins, find engine and state machine on
**one** read-only pane, over a document it composes from both sides in `diff -u` order: context rows
once, then every removal of a change block before every addition. The gutter carries a number column
per side, the find bar loses its scope group, and there is no minimap, no connector gutter and no
F6.

`DiffViewer` is the side-by-side view without the verbs: the same controller, panes, gutters, map,
headers, banner and strip, and no find, no menus, no copy, no save or revert and no key map — a
control to scroll and look at, whose overview map still jumps and whose folds still fold. It is the
editor's sibling, not its subclass, so no reference to it reaches a verb it lacks. The demo hosts all
three, one at a time, switched by View ▸ Control or the `--unified` and `--viewer` flags.

Builds and searches run latest-wins on a worker over text captured on the UI thread; the control is
always in one `DiffViewState`; every user-visible string goes through `DiffViewStrings` and every
log line through `DiffViewLog`, which never carries document text. `DiffCommand` names the verbs and
`DiffKeyMap` says which key each is on, so a rebind moves the context menu's accelerators with it.

**Text resolves through `DiffViewStrings.Localization`** — one record carrying an optional host
resolver and an optional culture, because two statics that must agree are a bug waiting on someone's
ordering. The chain is the host's resolver, then the bundled translation for the resolved culture,
then the compiled English table: a host that wires nothing gets its own language out of the box, and
a host that wires something outranks the library by construction. The resolver is *handed* the
culture rather than reading it, so returning `null` for a key is a decision made knowing which
language will answer instead. Eight locales ship — `de-DE`, `es-ES`, `fr-FR`, `ja-JP`, `ko-KR`,
`pt-BR`, `ru-RU`, `zh-CN` — **machine-generated and not yet read by a native speaker**, which every
file header says and *Decisions* records; the parity gate proves keys and placeholders, never
wording.

### Open

0b. ~~Plan 00026 — an agent cannot drive this library~~ — **closed by plan 00026.** Measured before
   it, every control this repository ships returned `NoneAutomationPeer`, which is no control element,
   honoured no pattern and carried no `AutomationId`. Every control the library defines now carries a
   peer of its own, a control element of the type it is to a person and advertising no pattern — the
   seven it themes, which `BNXQ1006` holds to it, and the overview map, the connector gutter and the two
   margins, which no static rule can see — and every part, margin and menu entry carries an explicit
   `AutomationId`, unique within the part that owns it, which `BNXQ1007` and the walk hold it to and a
   fixture pins to its value;
   `BNXQ1008` holds that a part left in a grid slot of no size is hidden through `IsVisible`. The
   hosting guide lists the ids for a host. `OverlayPopups` stays unset, so the five context-menu surfaces
   remain top-level windows, as the plan decides. ⚠ The acceptance test was **drivability by a
   harness**, not screen-reader quality, and the first reading at the UI Automation layer itself is
   plan 00023's owed Windows run (item 5).

3. **The first publish — on hold, decided 2026-09-23.** DiffView does not publish yet. The packages
   are MIT, carry their metadata and readme, and pack at a caldate the release tag supplies. The
   remote exists. **One precondition remains, and it is Brian's**: a nuget.org Trusted Publishing
   policy naming owner, repository and workflow filename.

   ⭐ **Kept on hold — Brian, 2026-11-10**, asked again through `/choices`: nothing uses the packages yet, and a
   published id can be unlisted but never withdrawn.

   ✅ **`NUGET_USER` is a repository VARIABLE, as in every repository here — done 2026-09-24.** It
   reads `JanusMael`, the value each sibling repository carries, and `release.yml` reads
   `vars.NUGET_USER`. The secret of the same name that stood in for it since 2026-09-20 is deleted,
   because a variable and a secret that disagree fail as "NUGET_USER is not set" while
   `gh secret list` shows it present — which sends you looking anywhere but at the
   `vars.`/`secrets.` prefix, and cost a round on `Bennewitz.Ninja.AssemblyQuality` on 2026-09-22.
   The end-to-end check is the release workflow's credential preflight, and **it has not been run.**

   ⛔ **Until 2026-10-12 this item described that preflight as "a dispatch with the version blank",
   and no such thing existed.** `release.yml` had no guard and no conditional: a versionless dispatch
   would have run every step — `Pack`, then `NuGet Login`, then `Push to NuGet.org`, then
   `Create GitHub Release` — with `VERSION` empty, and an empty `/p:Version=` is exactly how MSBuild
   arrives at `1.0.0`. The operation this document called the safe one was the single irreversible
   one, a published id being unlistable but never withdrawable. **The preflight now exists**: a
   `preflight` boolean input, `version` optional, `if: ${{ !inputs.preflight }}` on the two steps
   that reach outside the job, and each dispatch mode refused in the other's clothing rather than
   inferred from the other's absence. `PackagingTests.A_preflight_dispatch_reaches_the_credentials_and_no_further`
   asserts the guard sits on those steps, because an input nothing reads is the same defect wearing
   the fix's clothes. It is **not dispatched** — Brian, 2026-10-12: *"there should be no nuget yet."*

   ⚠ **`Bennewitz.Ninja.XamlQuality`'s own tag is not this repository's to cut** — another session
   manages that release. DiffView's publish being on hold does not hold XamlQuality's.

5. ~~**Plan 00023 phases 4–5 — the window harness**~~ — **closed by plan 00023, 2026-10-08, PR #16.**
   All five phases are done: `catch-crash`, the X11 driver, `run-demo --detach` and the locale tool,
   then the Windows back end and this record. The back end finds DiffView's parts by the
   `AutomationId`s plan 00026 declares, scoped by the process and then by the part that owns them, not
   by their names, which are translated; it was written in a session on a Windows machine rather than
   blind from a Linux one (Brian, 2026-10-01), and every verb was run against the running demo there.
   ⚠ **This builds the instrument and does not discharge the debt it exists for**: the by-hand Windows
   and macOS runs plan 00001 phase 10 owes are item 9, and they are still owed — what phase 4 proved is
   that the driver works, not that the control looks right at real size on three platforms. The macOS
   back end stays specified and unwritten, because its permission grants are interactive
   (`DECISIONS.md`).

6. ~~**The eight locales ship unread, with the caveat owed to the consumer**~~ — **closed by plan
   00027, 2026-10-13.** The survey is the part worth keeping, because **four of the five places were
   already right and neither defect was the one this item named**:
   `docs/hosting-diffview.md` is the `PackageReadmeFile` of *both* packages, so it is what nuget.org
   renders on the package page, and it already carried the caveat properly — the "package
   description" this item called for was never the gap it sounded like. The gaps were the
   `<Description>` blurb, which said nothing about localization at all, and the **eight
   `Strings.<culture>.resx` headers**, which nobody had looked at and which each ordered *"Do not
   ship a release on these without a speaker of the language reading them"* — the gate lifted on
   2026-09-18, as a standing instruction, eight times over. The blurb gains a short clause and not
   the caveat, the readme rendering directly beneath it; the headers keep the caveat and lose the
   imperative; and `LocaleCaveatTests` now holds all eleven places in agreement, asserting the two
   facts present and the lifted claim absent, proven able to fail three ways. ⚠ Two things the gate
   had to be built around, each of which would have made it fail on the commit that fixed the drift:
   the corrections read *"does not **gate** the release"* where the claim reads *"review **gates**
   it"*, so it matches the affirmative inflection and carries a positive control; and the README
   reads *"have `**`not`**` been read by a native speaker"*, markdown emphasis **inside** the phrase,
   which failed the gate's first run and is why normalization strips emphasis as well as whitespace.
   The original item, for the record:

   **The eight locales ship unread, with the caveat owed to the consumer.** Decided 2026-09-18:
   this **no longer gates the release**. Blocking a publish on eight volunteers has no end date, and
   `DiffViewStrings.Localization` lets a host outrank the library with its own resolver. What is
   owed is the caveat where a consumer reads it — the README and the package description, not the
   `.resx` headers alone. **It gets a plan of its own, 00027** — decided 2026-09-25 — on
   its own branch and pull request, so plan 00021's stays about the viewer. The README is public now,
   so the caveat is owed to its readers already, not only to the package's.

   ✅ **The README's stale half is corrected, 2026-10-12**, ahead of that plan and on this branch
   (Brian's call, asked when a resume found it): it had gone on telling its public readers that
   native review *gates the first release*, three and a half weeks after 2026-09-18 lifted it. That
   is a factual correction of a lifted decision rather than the caveat work, which is why it did not
   wait for a branch of its own. The caveat itself stays, being true and owed; only the consequence
   went.

   ⛔ **Plan 00027's own half is untouched and still owed**: the package `Description` in
   `src/DiffView.Avalonia/DiffView.Avalonia.csproj` reads *"Side-by-side diff control for Avalonia 12,
   built on AvaloniaEdit."* and carries **no caveat at all** — and that is the place it is met by a
   consumer who never opens the repository. Nothing holds the two statements in agreement, either.

   The same claim stands in this document's plan verification table below, in `DECISIONS.md`'s plan
   00014 block (wrapped across a line break, so a one-line grep misses it) and in plans 00014 and
   00015. All four are history and stay as written; an approved plan is never edited. `DECISIONS.md`
   marks superseded blocks with a pointer by its own convention, and that block carries none.

7. ~~The `925` pin bumps~~ — **closed by plan 00028.** Both packages went to `2026.3.928` rather
   than 925, in one plan and one branch (`DECISIONS.md`), and every rule was re-read there to plan
   00025's standard: `BNAQ1004` adopted over internal types in place of the hand-rolled shadow test;
   `BNAQ1002` kept as its stock set plus `DiffPlex`, with a control for the stock half; `BNXQ1003`
   checking the controller's lookups against each host's theme itself; `BNXQ1004` kept on a floor
   the new pin did not take away (item 8); `BNXQ1005` declined, as `XQ1001` was; `BNXQ1006` left for
   plan 00026 (item 0b). One full `scripts/mutate-gates.sh` run proves every guard there.

8. ~~At the XamlQuality bump, re-measure `XQ1004`'s `Skipped` guard~~ — **closed by plan 00028's
   phase 2.** The bump went to `2026.3.928`, and there the guard is live: a child of the fixed slot
   whose size markup cannot evaluate is named in `Skipped`, so the `inert-at-pin` marker came off, a
   mutation proves the guard, and the scripts that re-measured the marker went with it. The rule was
   re-decided rather than re-floored, as this item said it would be, and kept: it reads 0 inspected on
   today's markup and still catches a child that asks the spacer for more room, so its blinding floor
   moved from the rule's count to the grid children the scan holds.

9. ~~**Windows and macOS by-hand demo runs**~~ — **closed 2026-11-10: Windows discharged, macOS dropped.** Owed since
   plan 00001 phase 10. The suite passes on those
   platforms now, without its Linux-only baselines, which makes these runs the only look anything
   takes at rendering there.

   ✅ **Windows is discharged, 2026-10-08**, in two halves. The **capture half** took ten
   configurations through `scripts/drive-demo` — both variants, both non-default themes, the unified
   view, the viewer, `--edit both`, `de-DE` and `pt-BR` — and proved each flag took by measurement
   rather than by assumption, `--variant` and `--theme` by pixel difference and the three that move
   too little that way by reading the status strip, which names the culture, the variant and the
   editable sides. The **interactive half** is `scripts/drive-demo-interactive.ps1`, added with this
   item and Windows-only for the reason `scripts/drive-demo-uia.ps1` is: it addresses parts by
   `AutomationId`, which the X11 back end refuses outright. It covers what only exists while the
   thing is being used — the focus accent, the pane menu and light-dismiss, both margins' tooltips,
   the View menu at real DPI, `F7` navigation, the find bar, the splitter and map drags, and the
   colour-blind palette. The frames are a look and not a test (`AGENTS.md` §9), so they stay on the
   Windows box; what is durable is below and in `DECISIONS.md`.

   ⚠ **Item 17 re-opens the interactive half, 2026-10-13.** That pass is what proved the driver's
   guards, and item 17 changes one of them — so this discharge stands for everything the pass
   *looked at* and no longer stands as evidence that the **click guard** behaves. A guard is only as
   good as the pass that proved it, which is why item 17's code and its verification are recorded
   apart rather than together.

   ⛔ **macOS is still owed and no instrument covers it.** Plan 00023 specifies that back end and
   deliberately does not write it, because Accessibility and Screen Recording are per-application
   grants that cannot be scripted; `DECISIONS.md`, *Plan 00023 phase 5*, has why, and whoever does
   that run writes the back end then. **This item stays open for macOS alone.**

   ✅ **Closed 2026-11-10 — Brian, through `/choices`: *"Drop it"***, over the recommendation to keep it as a gate on
   the first publish. CI's macOS leg, the suite less its Linux frame baselines, is accepted as enough: nothing looks
   at macOS rendering by hand, and the driver gets no macOS back end. `DECISIONS.md`, *Nothing looks at macOS
   rendering by hand*.

   What the Windows run produced, none of it visible to any gate in the suite:

   - ✅ **German words, English numbers** — decided and recorded. `DECISIONS.md`, *The library
     translates its words and not its numbers*, and `docs/hosting-diffview.md`.
   - ✅ **Two steps that reported success and did nothing** — a splitter drag that began on a
     connector polygon, and a palette entry whose window UI Automation named as the main window while
     its pixels belonged to a popup. Both fixed, and the second would have gone on to produce a
     *wrong* result rather than a refusal had only the guard been repaired. `DECISIONS.md`, *A step
     that reports success is not a step that did anything*.
   - ✅ **A copy arrow hides the line number it is drawn over**, for the first line of every block —
     **looked at and kept, 2026-10-09.** The compensation is designed in rather than missing:
     `DiffLineNumberMargin.TooltipFor` returns the line's own tooltip, which carries the number,
     *plus* what the arrow standing in its place would do. It costs one row per block, and a
     one-sided block's arrow sits in padding, costing no number at all. The two alternatives were
     priced and declined: hover-reveal buys back a number the tooltip already gives and spends
     discoverability, which is what the arrows are *for*; and widening the gutter makes every row in
     both panes pay to fix one row per block — 43 px holds four digits for a 2,880-line file with
     nothing to spare beside them. **The finding is closed, not deferred.**
   - ✅ **The demo had no `--palette` flag** — **added 2026-10-09.** The colour-blind palette was
     reachable only by driving a menu, so the capture half structurally could not reach the one
     palette whose purpose is that some readers cannot use the other. The flag sets the same menu
     item the View menu sets, so the two cannot disagree — the rule `AGENTS.md` §9 records for
     `--edit`. It also makes that palette capturable with no driving at all, which is what will make
     it reachable in the owed macOS run.

10. **`LayeredEditors.Avalonia.Diagnostics` → `Bennewitz.Ninja.AppServices.Avalonia`: deferred
    2026-09-23, deliberately.** The demo keeps its hand-packed `1.0.1` from `../nuget-local`, and
    nothing breaks: the published package ships `2026.3.924` and later, trusted-published and
    trimmable, but **DiffView is not moving to it yet**. What a move would involve, recorded now so
    it need not be re-derived: the namespace becomes `Bennewitz.Ninja.AppServices.AvaloniaUI`
    (dialogs in `.Dialogs`), the package id keeping `.Avalonia` while the assembly and namespaces
    take `.AvaloniaUI`. Six of the demo's seven call sites are unaffected — `ConfigureLogging` with
    `AppName` / `LogsDirectory` / `MinimumLevel` / `FileNamePrefix`, `InstallAvaloniaHooks`,
    `ShowFatalErrorDialog`, `ShowNativeFatalError`.

    ⛔ **`AvaloniaDiagnostics.ToggleLiveLogWindow()` is gone** in the published package — the live
    log and tail windows stayed in ClaudeForge. It has **three** call sites here, not the two the
    hand-off note names: `MainWindow.axaml.cs:76` (F12), `:573` (`OnToggleLiveLog`) and
    `MainWindow.axaml:113`, the View-menu entry. Replacing it means a window of DiffView's own, fed
    by `AvaloniaDiagnosticsOptions.ConfigureLogger` adding a Serilog sink, with `EventListener` for
    diagnostic events. ⚠ That menu entry carries an `AutomationProperties.Name`, so plan 00025's
    accessibility gate scans it — and **it does move a number**. The gate floors the demo's own
    reading at 41, against a measured 53: removing that one entry takes it to 52, which the floor
    absorbs, and removing thirteen would not. The library's floor reads the library alone, and the
    accounting equality holds whatever the demo loses, because the demo and the whole scan move
    together. The rename log is at
    `https://github.com/JanusMael/Bennewitz.Ninja.Templates/blob/main/docs/layered-editors-renames.md`.

    The cost of deferring is that the local feed is a hand-packed artifact no other machine can
    restore, so CI and any fresh checkout stay dependent on a folder here, and the gap widens with
    each AppServices release.

    ⛔ **Deferred again on 2026-10-09, now with a trigger: the migration waits for ClaudeForge's
    live-log window to be published as a NuGet package.** `AvaloniaDiagnostics.ToggleLiveLogWindow()`
    is gone from the published package because that window is app code in ClaudeForge, not a library
    feature; publishing it is intended, and AppServices' contribution to it is settled. Migrating
    before then would force the demo either to retire F12 or to carry a **774-line copy** of
    `LiveLogWindow`, `HeaderLink` and `LiveLogWindowSink` — a second maintenance site for exactly as
    long as the package took to ship. **The decision is that F12 keeps working and the local-feed cost
    keeps being paid.** `plans/00032-the-demo-restores-from-nuget.md` is the parked plan; it is
    researched to the point of execution and is not to be started until that package exists.

    What that plan already establishes, so it is not re-derived: the latest published version is
    `2026.4.1001`; the assembly and namespace take `.AvaloniaUI` while the package id keeps
    `.Avalonia`; all four surviving entry points and every option the demo sets exist unchanged; the
    **only** `PackageReference` in the repository is the demo's, so `release.yml`'s comment blaming
    `DiffView.Avalonia` is wrong; and — measured against the cached package rather than assumed —
    `AvaloniaDiagnosticsOptions.ConfigureLogger` lets a source-level Serilog override reach the file
    sink, a sibling category's `Debug` line proving the override is what admits it. That last one is
    what would delete `DemoLogging.InteractionAtInformation`, whose own docstring says it exists only
    because the package offered no per-source minimum to lower.

11. ~~The unified view keeps its old folds across a rebuild~~ — **fixed 2026-09-28.**
    `InlineDiffView.ApplyModel` now does for every new model what `DiffBuildController.ApplyModel`
    does for the editor and the viewer — forgets the runs the reader opened, resets the projection
    and refolds — with the refold last, after the pane's text is composed for that model. *The
    unified view's folds across a rebuild* below has the record.

12. ~~An edit under the editor's folds throws before its re-diff lands~~ — **closed by plan 00031.**
    `FoldPlaceholderGenerator` reads the pane's live collapsed sections, which AvaloniaEdit moves with
    their lines, instead of the line numbers it was handed; and each fold keeps the identity it was
    collapsed under, so a click or the expand command still opens a fold that moved before the re-diff
    lands. *Plan 00031 phases* below has the record.

16. **An automated end-to-end suite driving a real window — deferred 2026-10-09, deliberately.** Raised
    by plan 00033, which hardens the *attended* pass and explicitly does not answer this. What exists is
    695 headless tests over real controls and real peers, and a by-hand pass that judges rendering at
    real size; the gap between them is narrow — defects that need a real window **and** injected input.
    ⚠ **Whether a hosted Windows runner supports injected input at all is unestablished**: a search did
    not settle it, so anyone picking this up starts with a timeboxed spike — one workflow, one UIA read,
    one injected click — rather than a plan. The decision is to learn what plan 00033's assertions
    actually catch first, on the grounds that a narrow gap is cheaper to measure than to speculate about.

    ⛔ **The spike was built and is now SHELVED INDEFINITELY — Brian, 2026-10-13 — and it never ran.**
    `.github/workflows/spike-injected-input.yml` is on `main`, dispatch-only, and has **zero runs**, so
    the runner question stays exactly as open as the paragraph above says. It was authorised on
    2026-10-12, ahead of its own condition, and shelved before it was dispatched; the workflow is kept
    rather than deleted so that reviving it costs nothing, and its header says so. ⚠ **Do not read
    "the spike exists" as "the spike answered"** — that confusion is this item's whole subject matter
    in miniature, and the shelving is a decision about runner minutes, not a finding.

13. ~~**The first CI run after 2026-10-19 runs on Ubuntu 26**~~ — **closed 2026-10-30, read off a run
    and not a date.** `main`'s CI run after PR #42 (2026-10-29T21:12Z) names `Image: ubuntu-26.04`,
    version `20261025.179.1`, in its Linux leg's *Set up job*, and every leg of it is green, the snapshot
    baselines among them, so Ubuntu 26 arrived and no frame shifted. On 2026-10-19 itself both of PR
    #33's Linux legs still reported `ubuntu-24.04`: the move was GitHub's rollout, not the calendar's.
    Which run was the first on Ubuntu 26 was not read; the item asked for a run's own log line naming
    it, and this one does.

14. ~~**Plan 00030 — a reference of the controls' template parts, generated from the code — waits on
    XamlQuality.**~~ — **closed 2026-10-30: both pins moved and every rule was re-read, on Brian's word of
    the same day; plan 00030's draft is back with him for approval.** Its *looked up* column is to come
    from BNXQ1003's own reading, which is private at `2026.3.928`; XamlQuality was asked on 2026-10-03 to
    make it public (`DECISIONS.md`), and starts on it once Brian confirms it there and places it in that
    repository's order. The draft is parked until a release carries the reading, and returns then to the
    five tables it was asked for.

    ✅ **Confirmed and planned there, 2026-10-13** (XamlQuality, by message): the plan is approved — two
    steps, the public reading and then a parts report the theme audit writes and checks — and **the
    reading is next in that repository's code lane**.

    ⭐ **UNBLOCKED 2026-10-14: `Bennewitz.Ninja.XamlQuality` `2026.4.1014` is on nuget.org** and carries
    it — `TemplatePartRule.ReadParts` and its records public, `TemplatePartReading.ToMarkdown`, and
    `theme-audit parts [--check]` driven by an optional `parts` section of `theme-audit.json`. Verified
    against nuget.org's own version index rather than taken from the message. Over `bf6b734` with
    AvaloniaEdit's assembly it wrote a report of **11 controls and 59 lookups**. The release also adds
    **`Bennewitz.Ninja.XamlQuality.ThemeRuntime`** (`2026.4.1014`, source-only): an Avalonia test project
    compiles `ThemeRuntimeCheck` against its own Avalonia and asks `Application.TryGetResource` for every
    key the audit plans, under each theme and variant — over `bf6b734` that was 16 setups, **10354
    lookups, no difference and no skip**. ⚠ A file importing both `Avalonia.Styling` and the audit's
    namespace must alias `ThemeVariant`, as ours already do.

    ⚠ **So the trigger is met and the plan is startable — but the pin has NOT moved**, and moving it is
    what this item now means.

    ⛔ **It was not paid with plan 00034's step 2, as this item proposed, and it is larger than moving
    a pin.** The proposal was to share one `mutate-gates` run between the two, since both touch
    `Directory.Packages.props`. Checking it is what undid it: that file's own comment records that
    each of these releases **renamed every rule id and changed what a rule counts as inspected, so a
    move re-opens every rule's reading** — which is what plan 00028 was, for both packages. Step 2
    landed alone in PR #33, and its own pin owed no run: `--guards` reported 81 guards, exit 0 and no
    `inert-at-pin` marker standing at `2026.3.928`, and Markdig reaches neither shipped assembly nor
    the model package. **This item does owe a full run**, once the readings are re-taken. ⚠ And
    `Bennewitz.Ninja.AssemblyQuality` `2026.3.929` has been on nuget.org since 2026-09-29 without this
    document mentioning it, so whether it moves beside XamlQuality is part of this item's decision.

    ⭐ **Brian, 2026-10-30: both pins move, after item 24, on a branch of their own** — XamlQuality to
    `2026.4.1026` and AssemblyQuality to `2026.4.1029`, the latest on nuget.org that day — with every
    rule's reading re-taken and the full gate run made over the result, so that the one run covers
    item 24's grant changes as well. Plan 00030's draft comes back for approval after that. ⚠ **The
    rename moved no package id**: nuget.org has no `Bennewitz.Ninja.Inspections`, and both packages
    still publish under their own names (read 2026-10-30).

    ✅ **Done 2026-10-30, on `build/the-quality-pins-move`.** Every rule both packages ship was read at
    the old pins and the new over one commit: no rule id moved, and none of the 80 readings both pins
    take did. `BNAQ1005` is adopted — `AssemblyQualityTests.No_library_grants_its_internals_beyond_its_own_tests`
    holds each library to granting its internals to its own tests alone, which is `src/AGENTS.md`'s
    first rule — and `BNXQ1010` and `BNAQ1006` are declined; `DECISIONS.md`'s *Both quality packages at
    1026 and 1029, every rule re-read here* has the readings. The full gate run over the result, which
    item 24's grants owed as well, gave all 123 mutations as declared and tripped all 88 guards first,
    and the suite runs 982, healthy.

15. ~~The hosting guide's id table is written by hand and checked by nothing~~ — **closed.**
    `HostingGuideTests.The_guides_id_table_names_exactly_the_ids_the_fixture_pins` holds
    `docs/hosting-diffview.md`'s `AutomationId` table to `fixtures/automation-ids.txt` both ways, and its
    menu row to the rule the row states: its four ids are exactly the fixture's menu ids that name no
    `DiffCommand`. *The hosting guide's id table, held to the fixture* below has the record.

17. ~~The click guard asked the pixel what the pixel was~~ — **closed 2026-10-13: adopted, then
    verified by an attended run on JANUSWAX2 in the three readings below.** Raised by XamlQuality's
    measurement of the batches this repository sent, and the defect is
    worse than the "missing check" it was first reported as: `Drawn` derived the expected window from
    `WindowFromPoint` on the very pixel it was about to click and accepted it for any window of the
    demo's process, after which `Beneath` checked that same pixel against it. ⛔ **Circular, so
    `Beneath` could not fail for a window of this process** — it caught other applications, the case it
    was written for, which is why the hole survived review. It let the demo's **own F12 live-log
    window** stand in for a popup: the click went into the log and the driver reported success.

    ✅ **Adopted on Brian's call.** `scripts/drive-demo-uia.ps1` walks `TreeWalker.RawViewWalker` to
    the element's nearest ancestor carrying a window handle and reports it as a tenth field; `Drawn`
    reads that field and **refuses `0`** rather than falling back. The raw view is load-bearing: a menu's
    items sit under the main window's element in both views, so a control-view walk passes the popup and
    would reintroduce plan 00033's false refusal. XamlQuality's second check — UIA's element at the point
    being the element itself — is **declined with a reason**, `OverlayPopups` being unset so every popup
    here is a top-level window; `DECISIONS.md` has it.

    ✅ **Verified by an attended run on JANUSWAX2, 2026-10-13**, in three readings, each of which
    had to be taken against a real window because no headless test reaches `RawViewWalker`:

    | Reading | Result |
    |---|---|
    | The guard **refuses** an obstructed click | The demo's own log window was parked over the left pane and **proven topmost at the click pixel** — `WindowFromPoint`'s root equalled the log window's handle — and the click was refused naming it: *"would land on \"Live Debug Logs — F12 to hide\" (window 591026), not on window 984896"* |
    | The guard **allows** an unobstructed one | Obstruction moved away, root back to the main window, same click allowed. So the refusal is not the guard refusing everything |
    | The raw-view walk names the **popup** | `probe NextChange … 764x66+750+342 in 1048780 drawn in 1049142` — a pane-menu entry found under the **main** window's element and drawn in a window of its own, and the click on it **allowed**. This is the only case the new field changes an answer in, and the one plan 00033's false refusal would come back in |

    ⛔ **The first attempt at the first of those reported FAIL and was wrong**, which is the part worth
    keeping: the harness around the pass was **DPI-unaware** on a console at 200% — it read `1113x756`
    for a `2200x1440` window, the trap `AGENTS.md` §9 already records — and it never checked that the
    obstruction it built was topmost at the pixel it was about to click, so "allowed" was a conclusion
    drawn from an unproven premise. ⚠ **And its summary called a run with four failed assertions a
    pass**, by reading the pass's exit code instead of the pass's own two lists. See item 18: the pass
    has no `exit` path, so that code is always 0.

    ⚠ The run also showed that **the demo's View menu is unreachable at 200% scaling** — it already
    scrolls, and at 2× the palette entry falls outside the popup, so four of phase A's assertions
    failed on coordinates rather than on anything this change touched. The pane context menu does not
    scroll, which is why the popup case was read through that instead.

18. ~~The interactive pass's exit code carries nothing, so a caller reads silence as success~~ —
    **fixed 2026-10-13, the same day it was found by walking into it.**
    `scripts/drive-demo-interactive.ps1` had **no `exit` statement at all**, so it returned 0 whether
    `$failures` and `$unread` were empty or not. Its summary was already careful — three distinguished
    outcomes, every unread reading named — and for the human it is written for that was correct. But
    item 17's harness wrapped it, read `exit = 0`, and announced a pass over a run with **four failed
    assertions and one unread reading**. ⚠ **Continuing past a bad step and exiting 0 are different
    decisions**: the first is the design and is documented, the second was an accident of there being
    no statement.

    The exit code now carries the **same three outcomes the summary distinguishes**, on Brian's call
    over the one-line version, because flattening them would lose exactly what plan 00033 built the
    summary around: `0` everything held, `1` something did not hold, `2` nothing failed but a reading
    was never taken, `3` the pass did not finish. Ordered so the weakest claim wins, and inside the
    `finally` so it is the last word whether the try completed or threw. Informative codes follow
    `drive-demo-uia.ps1`'s own convention; nothing in the repository reads this code, and the only
    test over this file scans its source for `Write-Output`.

    ✅ **Proven, and for free**: run from a **non-interactive SSH session**, where it cannot drive a
    desktop at all, the pass now exits **1** with a populated failure list where it previously exited
    **0**. No desktop was borrowed to establish it — the absence of one is what makes the run fail.
19. ~~The demo's View menu is unreachable at 200% scaling~~ — **regrouped 2026-10-30, on Brian's word of
    the same day, on one branch with items 20 and 21; closed 2026-11-06 by the attended run at 200% on
    JANUSWAX2, below.** Found by item 17's attended run on JANUSWAX2, where four of that pass's assertions
    failed. ⛔ **The reading written here until 2026-11-06 was wrong**: that at 2× the colour-blind palette
    entry scrolled out of the popup and so out of the automation tree. That run's `06-view-menu.png` shows
    the **File** menu, because `click left 96 17` was a 100% coordinate sent as physical pixels, and View
    never opened. All four failures were coordinates of one scale, two from that click and two from the
    drags. The regrouping below stands on its own, `AGENTS.md` §9 having asked for submenus already, and
    what reached View at 2× was its id.

    **View's own rows are now eight submenus and *Find…*** — Theme, Control, Folding, Layout, Text,
    Comparison, Editing and Key bindings, each named for what its entries change — with Control and Key
    bindings as they were, and Tab width and Pane font size inside Text. **Every entry of the three menus
    declares an explicit `AutomationId`**: its `x:Name` where it has one, so a later rename of the field
    moves no id, and a name of its own where it has none, the menu-bar headers among them and none equal
    to an id the library places. `fixtures/automation-ids.txt` pins the library's ids and none of the
    demo's, so it does not change. *Save right* gave up the `r` it shared with *Open right…* on the way.
    The pass opens View by `--id ViewMenu` where it clicked (96, 17), asserts that View's last row,
    `KeyBindingsMenu`, is in the tree, and reaches the palette as `ViewMenu`, `ThemeMenu`, then
    `ColourBlindPalette`, each by its id in the popup the step before it opened.

    ✅ **Proven headless.** `DemoMenuTests.Every_entry_of_the_demos_menus_declares_an_id_of_its_own_unique_within_its_menu`
    reads each entry's attached property, never a peer, which would answer with the id its `x:Name`
    derives. Against the old markup it failed listing all 53 entries; over the new 59 it passes. Its set,
    `tests/DiffView.Avalonia.Tests/Mutations/demo-menu.json`, ran 5 of 5 as declared. The logged path
    gained its submenu, `Menu: View ▸ Text ▸ Show whitespace → on`, which `DemoActionLogTests` pins, and
    its chord test now opens every menu down to the entry it focuses, as its `Choose` already did. The
    arithmetic in `AccessibilityCoverageTests`' comments was re-taken rather than edited: 59 `MenuItem`s,
    59 inspected by the stock seventeen and 63 by the findings scan, where `HEAD` read 53, 53 and 57. The
    demo's floor stays at 41, still well under its population, which is all it is there to be.

    ⚠ **What a headless run cannot say**: whether a click on a submenu's header opens it under
    `SendInput`, and whether View now fits its popup at 200%. Both are the attended run's, on JANUSWAX2's
    console and a person's time. ⚠ **Not adopted, and recorded as the alternative**: teaching
    `drive-demo-uia.ps1` to scroll a popup before reporting a part absent, which fixes a false-absence
    class rather than one menu; per `AGENTS.md` §8 it is a lesson for Inspections first.

    ✅ **Both answered by the attended run, 2026-11-06, exit 0.** `scripts/drive-demo-interactive.ps1` at
    `-ExpectScaling 2` over `0ca1d54` and the change below, on JANUSWAX2, the demo itself reporting *Window:
    1100×720 at scaling 2*: every step took, every assertion held, nothing went unread, and the frames were read
    against what they are named for. View's nine rows fit a 416×656 popup with nothing scrolled, and a click on
    `ThemeMenu` under `SendInput` opened its submenu in a popup of its own, where the palette's entry was ticked.

    **The pass's two drags read their parts' bounds now.** Its `539,150` and `1089,90` were the other half of
    October's failures, recorded in `DECISIONS.md` and fixed nowhere, and item 25's dock had made them wrong at
    100% as well: `main`'s pass missed both at both scales in a rehearsal against a stand-in driver. In the run the
    splitter drag took the left pane from 1062 to 1328 px and the map drag took the scroll from 0 to 31068.

    ⚠ **`DemoMenuTests` left the real clock armed on every run, found 2026-10-30.** It showed the demo's window
    with no clock on its views and closed it with the build in flight, so the build landed after the close
    and armed a success's auto-clear on `TimeProvider.System` that nothing disposes, `DECISIONS.md`'s accepted
    residue on the clock the suite keeps out of its hosts. A full Windows run aborted mid-suite with the stack
    that path produces. The test and the three others that open the demo's window now set the hand-advanced
    clock on its views first, and `AGENTS.md` §5 says why.

20. ~~A stray `*.received.axaml` is compiled into the library and shipped~~ — **fixed 2026-10-30, on
    Brian's word of the same day, on one branch with items 19 and 21.**
    `ReferenceAuditTests` writes `<name>.received.axaml` beside a stale compat dictionary when the check
    drifts, which lands it in `src/DiffView.Avalonia/Themes/Compat/`. `.gitignore` kept it out of a
    commit (`*.received.*`, and that half had always been right), but **nothing kept it out of the
    build**: the Avalonia package globs `**/*.axaml`, and no project carried a `Remove`. Measured
    2026-10-14, a received dictionary holding one marker key written into that directory:

    | Reading | Result |
    |---|---|
    | `dotnet build` exit code | **0** |
    | the build output naming the file | **never** |
    | the marker key present in `DiffView.Avalonia.dll` | **yes** |

    So it was compiled **and embedded**, silently, in a project that is `IsPackable=true`. Our own suite
    was the first source of strays and XamlQuality `2026.4.1014` added a second, its `report --check`
    and `compat --check` writing `name.received.ext` on drift too; the fix below covers both.

    **The fix is one line of the root `Directory.Build.props`**: `**/*.received.*` appended to
    `DefaultItemExcludes`. It was read in the package first, an upstream file opened on purpose:
    Avalonia 12.1.2's `AvaloniaBuildTasks.props` globs `AvaloniaXaml` as `Include="**\*.axaml"
    Exclude="$(DefaultItemExcludes);$(DefaultExcludesInProjectFolder)"`, as the SDK's own globs do, and
    an item's `Exclude` is expanded only once every property is final, so the one append reaches every
    project that globs markup: the library, the demo and AgentBaseline. The SDK's own globs leave a
    received file out of `Compile`, `EmbeddedResource` and `None` by the same line, none of which it
    belongs in either.

    ✅ **Proven three ways.**
    `ReceivedFileTests.A_received_file_beside_the_markup_is_not_handed_to_the_markup_compiler` plants a
    probe named the way the audit names one beside each markup project's first markup file, which for
    the library is a compat dictionary, and reads `dotnet msbuild -getItem:AvaloniaXaml`: the probe
    absent, and the markup beside it present. It failed on all three projects before the line, on the
    probe's assertion, and passed after it. Its set, `tests/DiffView.Avalonia.Tests/Mutations/received-files.json`,
    ran 5 of 5 as declared: the line removed, narrowed to a project's own root and spelled for
    Verify's frames alone are each killed in the assertion's own words, the reading blinded trips the
    positive control first, and the patterns listed the other way round stay green. And the
    measurement above, re-taken over the fix: the build exits 0 and names nothing, and the marker is in
    the DLL in neither encoding, where a key of the committed compat dictionary is found there, as
    UTF-16, by the same search.

    ⚠ **The test restores each project before it reads it.** Measured in a fresh worktree, which is
    what `mutate-behaviour --parallel` cuts: an unrestored project evaluates without its packages'
    props, so without Avalonia's glob, and reports no markup with exit code 0; and `-restore` beside
    `-getItem` restores nothing. A no-op restore costs 1.2 to 2.0 s a project here.

    ✅ **Noticed, then acted on 2026-10-30 on Brian's word**: CI's *Upload what the gates rejected* steps
    uploaded `docs/*.received.md` and `tests/**/*.received.*` and nothing under `src`, so a compat
    dictionary the audit rejects on a runner was written where the upload never looked. Both steps
    upload `src/**/*.received.*` now.

21. ~~`AGENTS.md` §9's X11 half is the second copy of lessons that live in XamlQuality~~ — **reduced to
    pointers 2026-10-30, on Brian's word of the same day, on one branch with items 19 and 20.** §8's
    rule is that `docs/avalonia-gotchas.md` and `docs/ai-drivable-ui.md` are the one living copy of
    each, and that once a lesson lands there, what stays here is a pointer plus whatever is specific to
    DiffView or to this machine. The X11 batch of 2026-09-28 landed in XamlQuality's repository, since
    renamed `Bennewitz.Ninja.Inspections`, in PR #83, merged 2026-10-15T13:33:53Z, and each pointer was
    checked against `docs/avalonia-gotchas.md` on `main` at `8bfa11f` rather than against this item's
    own list.

    **What became a pointer**: §9's *On Linux* opens with a table naming the three entries under
    *Linux platform integration*: the popup entry, which carries the tooltip trials, mutter's two
    windows and the focus a right-click leaves on one of them; *a grab cannot say whether an action
    took*, which carries the black frame of a session that is not presenting; and *`getwindowgeometry`
    counts a window frame twice*. The *Mutter keeps override windows* and *Tooltips can be driven here*
    subsections went, a line of each staying as what the driver does and what this file once said.
    **What stayed**, as listed when the item was opened: the session and its `DISPLAY`, the demo's
    1100×720, Beyond Compare, `x11grab` and `XAUTHORITY`, the two windows sharing the demo's class, the
    unmapped first search result, `pkill -f`, the flags and the GPU hang; and with them the root grab
    coming back black under XWayland, which is this machine's and is in no Inspections entry. Items 4,
    9, 10 and 12 of the 2026-10-08 batch were never measured there, so none became a pointer either.
    §8 names Inspections, says the package keeps its `Bennewitz.Ninja.XamlQuality` id and the session
    still lists as XamlQuality, and every section keeps its number.

    ⚠ **Two corrections on the way.** §9 said the driver filtered both of mutter's windows out by size,
    where `AppearedSince` passes over the guard window because it was there before the `mark` and over
    the 1×1 by its size; §9 now says what the code does. And the twin: `docs/ui-automation-notes.md`
    still said the batch had *not* landed and that its copy was the only one, that Inspections' entry
    recorded the opposite about tooltips, and that item 18's exit code was owed, though it was fixed on
    2026-10-13. Its Linux section is now a table of the six findings and where each lives, its tooltip
    section says the readings landed, and its *Still owed* keeps the three entries that are.

22. ~~A section's identity includes its document's own title, so no section matches across files titled
    differently~~ — **fixed 2026-10-22, on Brian's decision, before step 8 writes a key to disk.** A
    document's first heading, when every heading after it is deeper, is its title and is in no heading
    path, its own included, so `## 1. Hard invariants` is one rule in ClaudeForge's, OpenForge2k's and
    DiffView's `AGENTS.md`, and a take between two of them goes under the accumulator's own title. ⚠
    Whether a document has a title is a property of the whole document, so an edit that would change it
    renames every section under it and is refused. *Open item 22 landed after PR #38* above has the
    record, and `DECISIONS.md` the decision.

23. **Two mutation runners for one idea, and where the shared one lives — a decision of Brian's, raised
    2026-10-20.** Brian, of `scripts/mutate-behaviour`: *"if you prove that this works well for this
    project, we should document it and potentially send it to assemblyquality or another repo of mine
    for use by other repo's of mine as an approach"*. It is proven here — the measurement is in the step
    6 block above — and `docs/mutation-proofs.md` describes it. ⚠ **It is not the estate's only
    runner**: `Bennewitz.Ninja.XamlQuality`'s `tools/mutate.cs` (plan 00001 there, 2026-10-12) runs a
    catalog of defects in copies of the tree, holds each to the exact set of tests that must fail,
    rebuilds only what a defect touches and swaps the assembly, and refuses a run estimated past thirty
    minutes. Neither has all of the other's, so sending this one as it stands would make the second copy
    of the idea a third.

    | Home | For it | Against it |
    |---|---|---|
    | `Bennewitz.Ninja.XamlQuality`, a dotnet tool beside `theme-audit` | the other runner is already there, and so is the packaging of a tool | its name is about markup |
    | `Bennewitz.Ninja.AssemblyQuality`, Brian's suggestion | the family's .NET-wide rules package | no tool ships from it yet, and no runner lives there |
    | `Bennewitz.Ninja.CodeQuality` | the most neutral name in the family | the youngest, no tool ships from it yet |
    | `Bennewitz.Ninja.Templates` (`dotnet new bbpkg`) | reaches every new repository | a template copies, so each repository's copy drifts on its own |

    ⭐ **Recommended**: one converged runner, shipped as a dotnet tool from XamlQuality, where the other
    runner and the packaging both are — this one's sets, completeness, markers, green controls, owed
    runs and worktree shards with that one's exact failing set, assembly swap and estimate — and
    DiffView and XamlQuality each retire their local copy for it. The approach document goes with it.

    ⭐ **Decided 2026-10-22, by Brian: XamlQuality** — `DECISIONS.md`, *The converged mutation runner is a
    dotnet tool from XamlQuality*. ⛔ The move itself starts only on his word.

    ⭐ **Taken on by Inspections on 2026-11-06, by Brian's decision of that day**, as a numbered plan of its own
    after its plans 00005 and 00006. It will read `scripts/mutate-behaviour.cs`, `docs/mutation-proofs.md` and
    `AGENTS.md` §5 from `main` when it starts, so what item 27 learns reaches it only once item 27 has landed.
    ⭐ **It starts after item 27, Brian, 2026-11-06**, that item's results going to Inspections first, on his word.
    ⭐ **Item 27 landed as PR #47 on 2026-11-09, and its results reached Inspections the same day** on his word, a
    note pointing at `AGENTS.md` §5 and `DECISIONS.md`, *What a mutation's build pays for*, so the plan is
    Inspections' to start.

    ⭐ **Sent 2026-10-30, on Brian's word, and received.** DiffView's part was a brief to the Inspections
    repository — XamlQuality's since the rename, with AssemblyQuality and CodeQuality merged into it — on
    what this runner brings: the sets, completeness, the markers, green controls, owed runs and worktree
    shards. Its session recorded it word for word; whether it takes it on, and where in its order, is
    Brian's to place. It corrected this item's account of `tools/mutate.cs` twice: that runner is parallel
    already, `--workers N` giving each worker its own copy of the tree under `artifacts/mutate/<pool>/` and
    putting a file it planted a defect in back byte for byte, checked by hash; and only a defect under
    `src/XamlQuality/` rebuilds the library alone and swaps its assembly into the test project's output,
    any other rebuilding that project. Its catalog is one JSON array passed by path, with no green
    control, no completeness check, no `--owed` and no `inert-at-pin`. DiffView retires its copy in a
    change of its own once the tool ships.

24. **The family's repository conventions — measured 2026-10-29, and Brian's to schedule.** Templates'
    plans/00009 step 4 is DiffView conforming to `docs/repository-conventions.md` in
    `Bennewitz.Ninja.Templates`, and the Templates session reported on 2026-10-29 that it is all that
    holds up AppKit — `Bennewitz.Ninja.AppServices` renamed, with ScopedEditors and DiffView imported into
    it — which ⛔ imports no repository while it has an open pull request. Brian asked for it measured
    first. Templates `v2026.4.1023`'s `scripts/repo-conventions.cs -- check`, run read-only against this
    checkout, reports **44 findings**, the same at the token depth CI runs and at `--admin`:

    | Area | Findings | What closes them |
    |---|---|---|
    | `.github/repository.json` | 1 | The file: the description, the topics, the five checks `main` already requires, and `undocumented`, each exempt top-level directory with its reason |
    | The documents | 20 | A root `CLAUDE.md` holding `@AGENTS.md`, `.github/copilot-instructions.md`, and an `AGENTS.md` with a `CLAUDE.md` beside it in each of the nine top-level directories git tracks — `.github`, `docs`, `fixtures`, `mappings`, `plans`, `reference`, `scripts`, `src` and `tests` — or an exemption for the directory |
    | The `main` ruleset | 3 | Nothing of their own: with no `repository.json` the check wants no required checks. ⛔ **`apply` run before the file lists the five would strip them from `main`** |
    | Friend grants | 20 | The convention's one generated grants file, linked into every project, makes every assembly's internals visible to every other; each of the seven projects takes it and deletes its own grant, or opts out with `SolutionFriendGrants` false and keeps it. ⚠ Taking it lets `AgentBaseline` and the demo reach the library's internals, which the compiler refuses them today — plan 00034 decision 1 keeps `AgentBaseline` on the public surface |

    GitHub's settings and security toggles conform already: `--admin` adds nothing. The way in is the
    document's *Bringing an existing repository in* — the scripts from Templates'
    `templates/bbpkg/scripts/`, the `conventions` job and the release preflight step, the documents,
    the grants or the opt-outs, then `apply` and `check --admin`, with `conventions` required only once
    it is green. ⚠ **PR #2** (`conventions/repository-settings`, 2026-09-24) is an early version of the
    same work — `repository.json`, the CI job and a 1,258-line `repo-conventions.cs` against today's
    1,918 — another session's, behind `main`, and merged or closed before AppKit imports DiffView.
    ⛔ Conforming starts only on Brian's word.

    ⭐ **Brian, 2026-10-30: conforming starts now, beside the consolidation's review, on a branch of its
    own.** For the friend grants, every project but the two libraries takes the generated file and
    deletes its own grant; `DiffView.Core` and `DiffView.Avalonia` opt out with `SolutionFriendGrants`
    false and keep granting to their own tests alone. ⚠ **It is the granting side that opts out**: an
    opted-out project still receives everyone else's grants, so the libraries opting out is what keeps
    the compiler refusing `AgentBaseline` and the demo their internals, which plan 00034 decision 1
    rests on. `apply` stays Brian's, after `repository.json` lists the five checks, and PR #2, which
    this supersedes, is his or its session's to close.

    ✅ **Conformed 2026-10-30, on `conventions/the-repository-conforms`, local.** `scripts/repo-conventions.cs`,
    the template's at `v2026.4.1030`, reports this checkout conforming at offline, token and admin depth:
    `.github/repository.json` listing the five checks `main` requires; an `AGENTS.md` and a `CLAUDE.md` in each
    top-level directory, a root `CLAUDE.md`, `.github/copilot-instructions.md` and `AGENTS.md` §11; the
    grants as decided, read back from the built assemblies; CI's `conventions` job and the release's
    `check --release` step, each after the local feed is packed. `DECISIONS.md`, *The libraries opt out of the
    solution's friend grants*, has the reasoning. ⚠ `reference/`'s two documents needed `.gitignore`
    exceptions, that file re-admitting each tracked file there by name. `DocumentationCitationTests` reads each
    directory's `AGENTS.md` now, proven by planting a stale citation in two of them: both checks failed on
    exactly those lines, and passed once they were restored byte for byte. What remains is Brian's: `apply`,
    whose dry run sends only what GitHub already holds; `conventions` added to `requiredChecks`, with `apply`
    again, once the job is green on `main`; and PR #2 closed.

    ⚠ **What AppKit reads of DiffView is narrower than conforming** (the Templates session, 2026-10-30):
    its step 4 is verified by `conventions` green in DiffView itself and `gh pr list` empty, so it waits on
    this branch merged into `main` with no pull request left open, PR #2 among them. `apply` and the
    required check keep DiffView conforming afterwards and are not what it reads. That session had been
    waiting on PR #2 itself, and was told on Brian's word that #2 is superseded here. ⚠ The template has
    moved past `v2026.4.1030` on Templates' `main`, to ship as `2026.4.1031`; once it does, `check --repo`
    reads this copy as behind until it is synced — a sync, not a blocker for AppKit — and the sync takes the
    script and not the template's xunit.v3 4.0.2: `Directory.Packages.props` says why this repository stays
    on 3.2.2. The upstream issue, filed as AvaloniaUI/Avalonia#22072, is now
    AvaloniaUI/Avalonia.Headless.Integrations#3, in the repository the headless test packages have moved to, whose
    nightly builds have run on 4.x since 2026-12-04 and whose releases do not yet.

    ⭐ **Sent 2026-11-01, on Brian's word: a request that the conventions set `eol=lf` for markdown**, so every
    family repository checks its markdown out as LF. This box's `core.autocrlf` is `true`, and his global
    `CLAUDE.md` was CRLF on all of its lines on 2026-10-30; DiffView already conforms, through its
    `.gitattributes`' `* text=auto eol=lf`. Where it goes in that repository's order is Brian's to place.

25. **The overview map docks left by default — Brian's preference, 2026-10-30.** ✅ **Done the same day, on
    `feat/the-map-docks-left`, local, stacked on item 14's branch.** `SideBySideDiffView.MinimapPlacementProperty`
    is registered as `Left`, which `DiffViewer` shares by `AddOwner`; the demo's *Overview map on the left* starts
    ticked; the property's, the viewer's and the enum's docs, the hosting guide's row and the changelog say so.
    Two tests hold the default, one per view, and the two tests of a placement set before the template applies set
    `Right` now; each was proven able to fail. Every frame showing the map moved, 54 of the 64, rendered in WSL
    from a clone in its own filesystem and reviewed by Brian before they were committed. 22 of them had been stale
    since plan 00008, by less than the comparer tolerates. `DECISIONS.md`, *The overview map docks left by
    default*, has the proofs and the stale frames. The full `scripts/mutate-gates` run it owed, the library
    and the demo's markup being gated subjects, went over its tree on 2026-10-31, before either commit was
    made, and gave all 123 mutations as declared with all 88 guards tripped first.

26. **The headers' alignment against their panes, to explore — Brian, 2026-11-01.** Reviewing item 25's frames,
    Brian read the right header's title and its focus underline as starting a few pixels too far left, against
    the find bar's L and R buttons and the line numbers below. They are where plan 00008 put them: each header
    begins at its pane's left edge and its title 8 px in, where the pane's first line number sits 17 px in and its
    text 44, measured alike on both sides; the find bar's buttons follow its search box rather than the panes, so
    nothing lines them up with a header. He wants to explore aligning the headers differently later, a title over
    the line numbers or over the text for instance; **backlogged on his word**. Whatever it becomes moves every
    whole-view frame again, and it keeps or deliberately replaces the rule `AGENTS.md` §6 states and
    `MinimapLaneTests.Each_header_is_exactly_as_wide_as_its_pane` holds: a header exactly as wide as its pane and
    starting where it starts.

    ⭐ **Brian, 2026-11-10, through `/choices`: explore it now, as frames only** — two or three alignments rendered
    side by side for him to choose from, nothing in the library or its baselines moving until he has.

    ⭐ **Brian, 2026-11-10, after the frames: layout F.** What jarred him was the focus underline against the find
    bar's buttons, not the titles, so he asked to see it from the line numbers' first digit too. He chose the title
    and the underline both starting there, 6 px in and flush, the underline clearing the find bar's L button. It moves
    every whole-view frame, rendered in WSL and reviewed by him before they are committed, as item 25's were.

    ✅ **Done 2026-11-11, on `feat/the-headers-start-at-the-first-digit`, and landed as PR #56 on 2026-11-12, Brian
    merging it.** The header's theme starts its title 6 px
    in, its `Padding` now `6,4,8,4`, and its focus underline at the same place, `PART_FocusAccent`'s `Margin`
    `6,0,0,0`: where `DiffLineNumberMargin` begins its widest number, its `HorizontalPadding`. The margin says where it
    drew that first digit, `LastColumnLeft`, as `LastColumnRight` says where it aligned the numbers, and
    `HeaderAlignmentTests` holds each title and underline to it in the editor and the viewer, and in the unified view
    the left header's title, that view's one pane lighting no underline. `Mutations/header-alignment.json` proves the
    three tests, 6 of 6 as declared. 62 of the 64 Linux frames moved, every changed pixel inside the header row,
    rendered in WSL and reviewed by Brian before they were committed. The full gate run went over the finished
    branch, 130 of 130 as declared with all 88 guards tripped first. `DECISIONS.md`, *The headers start at the
    numbers' first digit*.

    ✅ **A race the frames' confirmation found, fixed the same day on Brian's word that races found are fixed.**
    Rendered again beside a full gate run, `SyntaxSnapshotTests`' C# light frame came out with lines of both panes in
    their plain colour, 1.47% of its pixels: the test captured once line 1 of each pane was coloured, and TextMate
    colours a line from the tokens it has when the line is built, on its own thread. The frame now waits for
    `DiffPanePresenter.SyntaxTokenized` on both panes, every line having its tokens, and builds every visible line
    again before it captures. Proven by building that state on purpose in an experiment since removed: line 1
    keeping its tokens and every later line built without them satisfied the old wait and not the new one, which
    returned only with every line's colours as they settle. `DECISIONS.md`, *A colourised frame waits for every
    line's tokens*.

27. **The mutation harnesses build with node reuse off, and the gate runs over uncommitted work — Brian,
    2026-11-01, as a change of its own once the local stack's pull request merges.** Item 14's first full run
    lost three mutations to `MSB4166`, an MSBuild worker node ending under the build that held it, and every
    run since has set `MSBUILDDISABLENODEREUSE=1` by hand: `scripts/mutate-gates.cs` sets neither it nor
    `AVALONIA_TELEMETRY_OPTOUT`, where `scripts/mutate-behaviour.cs` sets the opt-out through
    `Dotnet.BuildEnvironment`. Both harnesses will turn node reuse off for their own builds, its cost measured
    on a quiet box first. And `mutate-gates --parallel`, which refuses uncommitted changes under `src`,
    `tests` or the root build files, will run over them as `mutate-behaviour --parallel` does, the checkout's
    state written as a tree through a temporary index and loaded into each worktree. Item 25's run was made
    that way by hand on 2026-10-31 — a commit no ref names, and a worktree detached at it — so that its
    frames could be reviewed before anything was committed.

    ⭐ **Widened by Brian's choice of 2026-11-06.** It also skips
    `mutate-gates`' restore and builds only what each gate needs, each trim measured on a quiet box with gvp3
    paused and kept only if all 123 verdicts stay identical: a mutation there takes a restore and a whole-solution
    build, and a sample of a loaded run found 70% of it building and 26% testing. The new analyzers' compile cost
    is an unmeasured suspect. The loaded baselines are the gate at 35.6 min and all 14 sets at 64.4 min, against
    14.3 min for the gate on 2026-11-04.

    ✅ **Done 2026-11-06 on `build/the-gate-builds-what-it-reads`, and landed as PR #47 on 2026-11-09, on Brian's word.**
    Both harnesses now set node reuse off, the telemetry opt-out and one `BuildTimestamp` for themselves, and
    `mutate-gates --parallel` runs over uncommitted work. A mutation's build is the test project's and restores only
    where one is owed, and `--check` applies and reverts every mutation in under a minute. On the quiet box a full
    run in four worktrees went from **12.8 min** to **8.8**, the 123 verdicts and 165 first trips identical line for
    line, and a last run over the branch's tip, with none of the three set for it, took **9.0** and gave all
    123 as declared. `mutate-behaviour.json`, the one proof set it owes, ran 48 of 48 as declared, and the suite 990 of 990. The largest single cost was one nobody had named, `Bennewitz.Ninja.AutoVersioning`'s
    stamp; a skipped restore is worth about **1 s**, the test project **0.3 s** of 7.2, and the analyzers cost **0.3 s** of
    7.7. Turning node reuse off costs about **3.2 s** of a build of 9.3.
    `AGENTS.md` §5 has the table and `DECISIONS.md`, *What a mutation's build pays for*, the reasons.

28. **DiffView's part of Templates' `plans/00009` step 4, which AppKit's step 8 waits on — the Templates session,
    2026-11-04, corrected by it on 2026-11-06, both at the maintainer's asking.** Read here against GitHub and
    Templates' own documents. `conventions` is green on `main`, and of the five things first listed:
    - ✅ **`packages.push`** is at the root, and `PackagesPushTests` holds it to what the solution packs and to
      what each of the release's two publishing steps names. `DECISIONS.md` says why the release goes on naming
      them.
    - ✅ **`scripts/repo-conventions.cs` is Templates' `2026.4.1103`**, blob `7be1c18`, a copy and not an edit, and
      `check` passes over it. `Microsoft.VisualStudio.Threading.Analyzers` came with the sync, for `VSTHRD101` and
      `VSTHRD110`. ⛔ xunit.v3 stays at 3.2.2, for the reason `Directory.Packages.props` gives. The new pin owed
      every proof set, and all 14 ran over it, 470 mutations as declared.
    - ✅ **#2 is closed**, on Brian's word of 2026-11-06, so with `conventions` green on `main` and `gh pr list`
      empty step 4 is met. The Templates session read it clean and began AppKit's step 8 that day. Its branch,
      `conventions/repository-settings`, was deleted on 2026-11-10, on his word, PR #2's page keeping its commits.
    - **`conventions` is not a required check**, by Brian's choice of 2026-11-06: step 4 does not ask for it, and
      the AppKit move would make it short-lived. Should he want it later, it goes into `requiredChecks` in
      `.github/repository.json` by an ordinary pull request first, because `apply` builds the ruleset from that
      list, and `apply` then writes it, which is his. ⭐ **He wanted it on 2026-11-10** (item 31), and it goes that
      way.

    ⛔ **`"trimming": "required"` is not to be added.** The list asked for it from `plans/00004`'s record, but
    Templates' own `plans/00008`, approved 2026-10-09, retired that key: `repo-conventions.cs` answers it with a
    NOTE asking for its removal, and a repository trims now when one of its projects says so, which
    `DiffView.Core`, `DiffView.Avalonia` and the demo's publish each do. The Templates session was told on
    2026-11-06, on Brian's word, and what `plans/00004` step 8 waits on instead is its own to read.

29. **Two small fixes — Brian, 2026-11-06.** ✅ **Both made the same day.** `README.md` called `NUGET_USER` a repository
    secret where `release.yml` reads a repository variable, and so did `DECISIONS.md`, which carries a superseded
    marker now. `PublicVersion`'s line in `Directory.Build.props` read `$(Version)` before the SDK had given it a
    default, so a local build recorded no public version at all, the comment beside it saying 1.0.0, and a
    release's global property hid that. It is in `Directory.Build.targets` now, so a local assembly carries
    `PublicVersion` 1.0.0 and a release its tag, as ever. `PublicVersionTests` reads both builds through MSBuild's
    evaluation, red before the move and green after it, and `Mutations/public-version.json` proves it, all five as
    declared; `received-files.json`, which the props file owed, and `demo-menu.json`, which item 19 owed, ran with
    it, 15 of 15. The three literal `TargetType` readings in `AccessibilityCoverageTests` stay, by the same choice
    of his.

30. **Plan 00030's local reading retires with XamlQuality's next release — Inspections, 2026-11-06.** Its PR #123
    gives `TemplatePartRule.ReadParts` an entry for a themed control whose code declares no part, so `DiffStatusStrip`
    and `DiffPaneHeader`, which `TemplatePartReferenceTests` reads from their themes in the scan's markup, come from the
    reading itself: over this repository, 13 controls where it found 11, the 59 lookups unchanged. The release is
    Brian's to call, from an `xamlquality/` tag, and the pin that takes it drops the local reading and regenerates
    `docs/template-parts.md`.

    ✅ **Done 2026-11-09 on `build/the-local-reading-retires`, on Brian's word of that day, and landed as PR #48 on
    2026-11-10.** `2026.4.1109` is on nuget.org, read there, and the pin takes it. Raised with the local reading
    still in place, the reading's new entries for the strip and the header equalled it and the reference came out
    byte-identical; with that reading gone, byte-identical again, so `docs/template-parts.md` does not move. The test
    fails its check at `2026.4.1026` now, naming both, and `Mutations/template-part-reference.json` proves it, six of
    six as declared. A full gate run in four worktrees over this tree gave all 123 mutations as declared, 119 killed by
    the test each names, 2 by the build and 2 green by design, and all 88 guards tripped first, in 40.8 minutes on a box
    other work held at full load. The six proof sets on `DiffView.Avalonia.Tests` ran over it in four worktrees, 78
    mutations as declared and every declared test killed, in 49.6 minutes under the same load; AgentBaseline's ten,
    which the pin cannot reach, were not run. The suite ran 990 of 990 on Windows, `Passed!`, and `catch-crash` judged
    the run healthy. `DECISIONS.md`, *Plan 00030's own reading retires with XamlQuality 2026.4.1109*.

31. **What leaned on the move into AppKit — 2026-11-06.** DiffView stays here, so two things left as they are because
    of the move want another look, each Brian's to call. `release.yml` goes on naming its ids rather than reading
    `packages.push`, `DECISIONS.md` and `PackagesPushTests` saying the move replaces it with the template's. And
    `conventions` is not a required check, item 28 saying the move would make it short-lived.

    ✅ **Decided 2026-11-10 by Brian, through `/choices`.** `conventions` becomes a required check: on
    `ci/conventions-is-required`, `.github/repository.json` lists it, and `repo-conventions apply`, his, writes the
    list to the ruleset — until it does, the check fails on that one finding, measured on the branch. The release
    goes on naming its ids, its push step never having run. `DECISIONS.md`, *`conventions` is required, and the
    release still names its ids*. ✅ **Landed as PR #51 the same day**: Brian ran `apply`, `conventions` was re-run
    green, and the pull request merged on all six required checks.

32. **The two `mutate-behaviour` follow-ups item 30 found — Brian, 2026-11-09, *"Yes, after item 30 lands"*.** The
    harness restored for a mutation whose edit is to what restore reads and not after its revert, so no set could move
    a pin; and `--owed` owed every set whose pins file changed, which after item 30's pin was all sixteen, ten of them
    beyond its reach.

    ✅ **Done 2026-11-10 on `build/a-moved-pin-owes-what-it-reaches`, and landed as PR #49 that day, Brian merging it.**
    The build after an edit to what restore reads restores too, through `Mutation.RestoresAfter`, which the run and
    `--list` share, and item 30's set carries the pin itself as its first mutation. `--owed` owes a set for its pins
    only where a moved package reaches it, a marker in its tests naming it or its project's restore resolving it, and
    owes the run where that cannot be read; over the change since before item 30 it reaches the judgement item 30 made
    by hand. Over this tree `--owed main` chose the two sets the change owes and no other, and in four worktrees both
    ran as declared, the harness's own 60 with every one of its 43 declared tests killed and item 30's 7 with the pin
    among them, in 9.6 minutes. The suite ran 994 of 994 on Windows, `Passed!`, and `catch-crash` judged the run
    healthy. `DECISIONS.md`, *mutate-behaviour restores after a revert, and a moved pin owes only what it reaches*.

33. **Both harnesses' `--check` in CI — Brian, 2026-11-10, *"Both --check runs in CI (Recommended)"*.** CI ran
    `mutate-gates --guards` and nothing else of either harness, so a change that moved the code a mutation edits left
    that mutation matching nothing until the next full run, which is made by hand.

    ✅ **Done 2026-11-10 on `ci/every-mutation-still-applies`, and landed as PR #50 that day, Brian merging it.**
    `build-and-test` on Linux runs `mutate-gates --check` after `--guards`, and `mutate-behaviour --check` over its
    built-in set and every committed one. Run as CI's bash runs it, with `-eo pipefail`, the second step passes over
    this tree, all 17 sets without a fault; with one set mutation's text made to match nothing it fails naming that
    mutation, and the gates' check fails the same way, 122 of 123, naming its. The gates' check took 2.4 minutes on a
    busy box. `DECISIONS.md`, *CI checks that every mutation still applies*. On PR #50's own run, the first on
    Linux, they read `123 of 123 mutation(s) apply.` and `16 set(s), 0 not as declared`.

34. **The review window's buttons had no tooltips, and nothing named the section Drop acts on — Brian, 2026-11-10.**
    Reviewing the consolidation, he asked what take, leave and defer do. The window's seven buttons carried accessible
    names and no tooltip, against his rule that every button and every other input control has one, and nothing in
    the suite held that rule. And Drop acts on the section at the left pane's caret, which the line under the panes
    never named. Through `/choices` he asked for the left caret's section to be named and for that line to stand
    out, and for an overlay marking the current section to be considered.

    ✅ **Done 2026-11-10 on `fix/review-window-tooltips`.** Each button has a tooltip saying what it acts on and
    whether the choice is kept for later runs, and `TooltipCoverageTests` holds every input control in the
    repository's markup to one, reading `src` with build output pruned and a floor per project, the library's 15
    controls and the window's 7. The line under the panes names the section under whichever pane's caret moved last:
    the candidate's, with what the store knows of it, or the baseline's, *"in the baseline; Drop removes it"*. A
    take's or a drop's outcome stands while the caret stays in the section its edit left it in, as a verb's already
    did on the right. The line stands in a band of its own, hidden while it has nothing to say, in the status strip's
    active pair, whose contrast the tokens already hold. The window was rebuilt and reopened for him on the same
    corpus. Four `StandingLineTests` are new and one changed, the left caret having been asserted silent;
    `startup.json` gained eight mutations and re-pointed one, and `tooltips.json` is new. In four worktrees the five
    sets the change owes came out 208 of 209 as declared, the survivor a reset no test could see: the test's next
    candidate opened on a heading, so the right caret's arrival forgot the left's section before the move could.
    Pointed at a candidate that opens on a line in no section, the test kills it, and `startup.json` came out 63 of
    63 again, every one of its 25 declared tests killed. **The overlay is his to call**: drawn by the host it would
    paint the other side's padding rows at a section's edges, so the recommendation is a small public range emphasis
    in the library, which AgentBaseline sets from the caret.
    `DECISIONS.md`, *The review window names both carets' sections, and every input control has a tooltip*.

    ⛔ **`mutate-behaviour --owed` runs the sets it owes, one after another, in this checkout.** Bounded by a
    `timeout`, a run was killed partway and left a save mutation, `stale.Count > 0` read as `< 0`, in
    `ReviewWindow.axaml.cs`. Rebuilding each changed file from `HEAD` and the edits that made it found it, and put it
    back. `AGENTS.md` §5 says so now.

    The tooltip rule went to XamlQuality the same evening, on his word, as a rule for every repository of the family.
    It is in that repository's backlog, its place there his to set, and `TooltipCoverageTests` stands until it ships.
    It shipped as `BNXQ1011` in XamlQuality `2026.4.1111`, and item 40 put it in the scan's place.

35. **A killed `mutate-behaviour` run left its edit in the tree — Brian, 2026-11-10, *"Build the guard"*.** Item 34's
    proof found it the hard way: the harness reverts each edit from a snapshot, but a run killed partway reverts
    nothing, and the snapshot it printed was read by no one.

    ✅ **Done 2026-11-10 on `build/a-killed-run-is-put-right`, and landed as PR #53 on 2026-11-11, Brian merging
    it.** A run keeps a note of the checkout beside its
    snapshots: the process holding it, and the edit in flight, noted before the edit is written and cleared after a
    revert that held. Before it builds anything a run reads the note: another live run refuses it, an edit a dead run
    left is put back from its snapshot, and a file changed since, or a snapshot that is not the original, is named and
    left for a person. `--parallel` reads it too, before it captures this checkout's state. Five `MutateBehaviourTests`
    drive it through three seams, `--journal-path`, `--recover` and `--edit-in-flight`, the last leaving a file as a run
    killed mid-mutation leaves it. The harness's own set gained six mutations and came out 66 of 66 as declared in four
    worktrees, every one of its 48 declared tests killed, in 42 minutes beside another session's proof runs.
    `DECISIONS.md`, *A run killed partway is put right by the next one*.

36. **The section the review window's caret is in, marked in the panes — Brian, 2026-11-10.** He asked for an overlay
    marking the current section to be considered, and chose through `/choices` to build it in the library: a small
    public way to emphasise a range of lines in a pane, drawn under the text by its text bands, which AgentBaseline sets
    from the caret. A host cannot draw it right, aligned rows carrying the other file's padding, which only the library
    tells from text. A plan comes first, the change being public API.

    ✅ **Done 2026-11-16 by plan 00035, and landed that day as PR #58, Brian merging it and `main`'s run over it
    passing.** `SideBySideDiffView.LeftEmphasis` and `RightEmphasis`, and the viewer's two through `AddOwner`, take a
    `LineRange?` per side. Each marked line's own row is shaded in `DiffView.EmphasisBrush`, a shaded row rather than
    the text bands asked for, decision 4, because two lines' bands leave a gap between them and rows touch; and a 2 px
    bar of `DiffView.EmphasisBarBrush` runs down the glyph column's outer edge beside it, Brian's choice from step 3's
    frames, which reverses the plan's dismissed mark in the gutter. The review window marks the section the line under
    the panes names, in the pane whose caret moved last. Proven over the branch: the nine proof sets it owes, 332
    mutations as declared; a full gate run, 137 as declared and 93 of 93 guards; the suite, 1022 on Windows, judged
    healthy; and on Linux all 66 frames at the zero fraction, the two new ones looked at by Brian before they were
    committed. He looked at the window over his 2026-11-10 corpus on 2026-11-16 and said it looks right; what made it
    hard to orient was the first pair's long lines, item 41. `DECISIONS.md`, *A range a host marks is shaded indigo*,
    *A marked range has a bar in the glyph column* and *A host marks a range of lines, and the review window marks its
    section*.

37. **Three tests read the building state with nothing holding the builds — found on `main`, 2026-11-10.**
    `ViewerStateTests.All_three_views_carry_the_same_pseudo_classes_through_the_same_states` went red in `main`'s
    Culture Leg on `99dd297`, the editor already `:ready` where it asserted `:building`, though #52 touched nothing it
    reads; the job passed when re-run. The controller awaits its build's task, and a task already finished by then
    completes the build inline, on the UI thread, before the assignment that started it returns. Two more tests read
    it the same way: `ViewerStateTests.A_viewer_that_is_never_shown_builds_to_ready` and
    `SideBySideDiffViewTests.Changing_an_option_rebuilds_and_preserves_caret_selection_scroll_and_undo_in_both_panes`.

    ✅ **Fixed the same day, on Brian's word that races found are fixed, and landed as PR #53 on 2026-11-11.**
    Each holds its build on a gate until the
    building state is read, as `EditUnderFoldTests` holds its own. Proven by making the race happen: with a 300 ms
    sleep put in the library between starting a build and awaiting it, the three failed as they stood, the first with
    `main`'s own message, and passed with their gates; then the sleep came out. `AGENTS.md` §5 states the rule.
    `DECISIONS.md`, *A state before a build lands is read with the build held*.

38. **The Inspections packages, caught up — Brian's direction of 2026-11-06.** DiffView takes its analyzer packages
    from `JanusMael/Bennewitz.Ninja.Inspections`, which now releases XamlQuality, AssemblyQuality and CodeQuality
    apart, each under its own tag with its id unchanged. XamlQuality was at its latest, `2026.4.1109`;
    AssemblyQuality was a release behind, at `2026.4.1029`; and CodeQuality, the compile-time halves of
    AssemblyQuality's rules beside the family's rules for a throw nothing catches, was not used.

    ✅ **Done 2026-11-10 on `build/codequality-joins-the-analyzers`, rebased onto PR #53 on 2026-11-11, and landed
    as PR #54 that day, Brian merging it.** AssemblyQuality is at `2026.4.1031`, whose one rule change cannot arise here,
    every scan reading the default load context. CodeQuality `2026.4.1104` runs in every project and script with every
    rule at its default, and found five sites and no defect, each suppressed at its own line with its reason.
    `mutate-gates` carries 129 mutations: its two plain shadows are `BNCQ1004`'s kills now, two more keep `BNAQ1004`'s
    guards tripped first behind a suppression, and four make each other rule that can fire in a shipped assembly a
    build kill. A full gate run in four worktrees gave all 129 as declared and tripped all 88 guards first, in 26
    minutes. The 17 proof sets the change owes came out as declared, 508 mutations with every declared test killed,
    nine of them run again after Microsoft Update replaced the .NET SDK under the first run; after the rebase the three
    sets that PR #53 and the renumbering reached ran again, 78 mutations as declared with every declared test killed.
    The suite ran 1004 of 1004 on Windows, `Passed!`, and `catch-crash` judged the run healthy. Left for his word:
    `BNCQ1001`, off by its default, and telling Inspections that `BNCQ1009` does not follow a handler handed over
    through a local. `DECISIONS.md`, *CodeQuality joins the analyzers, and AssemblyQuality moves to 2026.4.1031*.

39. **`BNCQ1001` everywhere, and Inspections told — Brian's choices of 2026-11-11.** Item 38 left two things for his
    word, put to him through `/choices` in the catch-up session: whether `BNCQ1001` should be on, measured first and
    reporting nothing in either library, the two findings Inspections recorded in November no longer standing, and
    whether Inspections should hear of `BNCQ1009`'s gap. He chose `BNCQ1001` on in every project and script, over the
    two libraries alone, the note to the Inspections session, and the work done in that session once #54 landed.

    ✅ **Done 2026-11-11 on `build/no-caller-leaves-a-token-out`, and landed as PR #55 on 2026-11-12, Brian merging
    it.** The
    root `.editorconfig` switches `BNCQ1001` on, and every project and script together report one site,
    `AssemblyQualityTests.TokenDefaultControl`, `BNAQ1001`'s control, suppressed at its line with its reason as the
    other controls are. The gate harness's planted defaulted token is `BNCQ1001`'s build kill now, and the same method
    behind a suppressed `BNCQ1001` reaches `BNAQ1001`'s gate. A full gate run in four worktrees gave all 130 as declared
    and tripped all 88 guards first, in 19 minutes, and the two proof sets the change owes came out 12 of 12, every
    declared test killed. The suite ran 1004 of 1004 on Windows, `Passed!`, and `catch-crash` judged the run healthy.
    The note reached the Inspections session the same day. `DECISIONS.md`, *BNCQ1001 is on everywhere*.

40. **XamlQuality's tooltip rule in place of our own scan — Brian's word of 2026-11-12.** Inspections shipped the rule
    item 34 sent it as `BNXQ1011`, in XamlQuality `2026.4.1111`, and its session sent word on 2026-11-11. Brian gave
    adopting it to the catch-up session: move the pin, put the rule in the place of `TooltipCoverageTests`' scan on a
    branch of its own, and push only on his word.

    ✅ **Landed as PR #57 on 2026-11-12, `main`'s run over it passing.**
    XamlQuality is at `2026.4.1111`, whose rules differ from `2026.4.1109`'s by the new one alone.
    `TooltipCoverageTests` runs `BNXQ1011` and reads what its scan read, 15 input controls in the library and 7 in the
    review window, nothing found or skipped, and reports a blank tooltip besides, which the scan passed. Its guards are
    the gate harness's now, seven mutations tripping its five first, and the behaviour set that proved the scan went.
    The release's audit moved one key of the Semi compat dictionary to Fluent's own value,
    `TextControlBorderThemeThicknessFocused` from `0` to `2`, and its report gained a section that finds nothing.
    Every run was taken over the branch rebased onto PR #56, which landed first. A full gate run in four worktrees
    gave all 137 as declared and tripped all 93 guards first, in 15 minutes; the seven proof sets the pin owes came out
    as declared, 102 mutations with every declared test killed, item 30's without the mutation that moved the pin
    back, which the build refuses now; and the suite ran 1007 of 1007 on Windows, `Passed!`, which `catch-crash` judged
    healthy. `DECISIONS.md`, *BNXQ1011 holds the tooltips, and XamlQuality moves to 2026.4.1111*.

41. **A paragraph's line breaks are not a difference — Brian, 2026-11-16.** Looking at the review window with the
    mark in it, he found its first pair hard to read by eye: JanusHalo writes a paragraph a line, up to 462
    characters, where the seed wraps near 100, so though 85% of its text is the seed's word for word, only 60 of its
    129 lines equal a seed line as shown. DiffView cannot wrap, and wrapping would not help: the diff would still set
    one line beside three. Plan 00036, approved 2026-11-16, makes AgentBaseline fold a paragraph's soft breaks in a
    section's identity, show the candidate re-broken where the accumulator breaks, and align a differing paragraph's
    words with its counterpart's. Under way on `feat/a-paragraphs-line-breaks-are-not-a-difference`, moved onto `main`
    once PR #58 merged and again once PR #59 did.

    **Step 1, the fold, is done.** `ParagraphBreaks.Fold` turns each soft break in a paragraph into one space and keeps
    every other line break, reading the breaks from Markdig's inline tree: measured first, a paragraph's own lines are
    empty once its inlines are parsed. It parses with pipe tables, which the outline's pipeline lacks, the 2026-11-10
    seed holding a table among its 138 soft breaks; and it keeps a soft break with nothing after it in its paragraph,
    which pipe tables leave above a table and a link leaves at the end of its text. `ParagraphBreaksTests` holds it in
    ten tests, two of them pins of Markdig marked as the outline's two are, and `paragraph-breaks.json` in thirteen
    mutations. The four sets the step owes came out 110 of 110 as declared in four worktrees, in 20 minutes, every
    declared test killed but the four marked inert.

    **Step 2, identity and the file, is done.** `SectionIdentity.HashOf` hashes a text's fold, so one rule wrapped two
    ways is one version and text with no soft break hashes as it did; `DecisionFile.Version` is 2, a version-1 file
    is refused naming the version this tool reads, and a take's hash is checked against its folded text. Every reader
    that compared a section's text compares its version now: a take of the version the left holds, wrapped otherwise,
    is `Unchanged` and writes nothing; staleness reads identities, so neither a re-wrap typed in the left nor a
    candidate holding the version taken in other lines is stale; a save reads a take re-wrapped by hand as taken, not
    edited; and a decision file whose take says it was edited into a re-wrap of its own text is refused, as one edited
    into its own text was. New tests in `SectionIdentityTests`, `DecisionFileTests`, `AccumulatorEditTests`,
    `StalenessTests` and `SaveTests`, seven new mutations across four sets, and four re-pointed where the code they
    edit moved. The eight sets the branch owes against `main` came out 281 of 281 as declared in four worktrees, in 53
    minutes, every declared test killed but the four marked inert.

    **Step 3, the shown candidate for exact matches, is done.** `ShownCandidate.Of` shows each paragraph of a
    candidate that holds the words of one of the accumulator's in that one's lines, the one under the same heading path
    first and then the first anywhere, each line after its first opening as the paragraph's own first line does: a
    list item's marker turned to spaces, a quote's `>` kept. Every shown text is checked as decision 6 says: parsed, it
    gives the candidate's heading paths in order, and what stands above the first heading and each section fold to the
    candidate's own. A paragraph whose re-break fails the check is shown as written and the others are kept, each tried
    over the ones kept before it. The fold and the re-break read a paragraph's breaks one way, `ParagraphBreaks.Paragraphs`,
    a paragraph's text taken from its inlines' span: measured, its block's span takes in the spaces ending its last line
    and, above a table pipe tables carved out of it, the whole table. `ReviewSession` makes the shown text on every move,
    against the accumulator as it reads then, and reads its outline for the caret's section, the mark and every verb,
    so a take writes what the pane shows; `Corpus.Queue` counts each candidate re-broken against the seed. Over the
    2026-11-10 pair, 193 of JanusHalo's 214 shown lines equal a line of the seed, against 60 of 129 as ingested, and the
    diff counts 8 changes where it counted 48, the re-break taking 20 ms. New tests in `ShownCandidateTests`,
    `ReviewSessionTests` and `CorpusTests`; a new set, `shown-candidate.json`, of twelve mutations, seven more in
    `review-session.json` and `corpus.json`, and five re-pointed where the code they edit moved. The five test classes
    that hand the verbs a section take it from the shown outline now. The nine sets step 3 owes came out 354 of 354
    as declared in four worktrees, in 36 minutes, every declared test killed but the two marked inert.

    **Step 4, near matches, is done.** A paragraph that holds no accumulator paragraph's words is shown in its
    counterpart's lines: the accumulator's paragraph that a line diff of the paragraphs at its heading path, one
    paragraph's words a line, pairs it with. A word diff of the two, one word a line, moves each of the counterpart's
    breaks to the candidate's word paired with the first word of the line it starts, or to where that word would be
    had the candidate kept it, so a word added where two lines meet ends the first of them; and never into a run of
    spaces, which a fold reads as one. Both diffs are the public `DiffDocumentBuilder.Build`, a hard break's line
    ending read there as a space so a paragraph stays one line, and a paragraph under a heading the accumulator does
    not have is shown as written. Over the 2026-11-10 pair, 199 of JanusHalo's 222 shown lines equal a line of the
    seed, and each paragraph that differs from the seed's is a pair of short lines: the diff counts 9 changes where
    step 3 counted 8, because a block of 73 seed lines that step 3's one long line held together is now a one-line pair
    and two removals, split at a blank line the two share. The re-break takes 19 ms, and brianb-2025 reads as it did.
    Eight new tests in `ShownCandidateTests`, and three fixtures moved: JanusHalo's Reviews paragraph is shown in the
    seed's lines now; the paragraph ending in spaces sits under a heading of its own below a title both documents
    have, so it is still matched by its words alone; and decision 8's test in `ReviewSessionTests` adds a paragraph the
    seed has no version of, a reworded one taking its counterpart's single line. `shown-candidate.json` holds 21
    mutations, ten of them new, three re-pointed and one gone, the candidate's words being read as the accumulator's
    are. The two sets step 4 owes came out as declared in four worktrees, `review-session.json` 30 of 30 and
    `shown-candidate.json` 21 of 21, every declared test killed. ⚠ The first run of the second left the spaces test's
    mutation surviving: its fixture had put each paragraph under a document's only heading, which the outline reads as
    the document's title, in no heading path, so the two were one section and the near match re-broke the paragraph
    anyway.

    ✅ **Done 2026-11-17 by plan 00036, and landed as PR #61 on 2026-11-24** once all twelve of its checks had
    passed. Step 5 is the record: `AGENTS.md` §10's identity row says a section's identity is taken over its fold,
    and a row of its own holds the shown candidate; `DECISIONS.md`, *A paragraph's line breaks are not a difference*,
    records what the steps settled that the plan left open. Over the 2026-11-10 pair, all 74 of JanusHalo's blocks that
    are one of the seed's word for word show as lines each equal to a line of the seed, where 34 did as ingested, and
    199 of its 222 lines shown equal a line of the seed, against 60 of 129. The suite ran 1058 of 1058 on Windows,
    judged healthy by `catch-crash --expect auto`. Brian looked at the first pair on 2026-11-19 and passed it; the two
    pairs that differ in backticks alone are the files' own escaping, the seed's rendering as meant. The look turned up
    two things of its own: a stack overflow in the library while a button is held over a padded line taller than the
    pane, being fixed apart, and buttons that walk the sections, which he asked for and which are planned apart.

42. ~~**CodeQuality to `2026.4.1113`, and the pin-revert proof item 40 lost — Brian, 2026-11-16, after item 41.**~~
    — **closed by plan 00039.**
    DiffView pins CodeQuality at `2026.4.1104`; the move owes at least one suppression in `scripts/mutate-gates.cs`,
    its reason in `DECISIONS.md`, and a full gate run. With it goes item 30's mutation that moved a pin back, which
    the build refuses at XamlQuality `2026.4.1111`, rebuilt as a harness fixture that pins its own package.
    On 2026-12-03 Brian put it with DiffView's next `repo-conventions` sync, which follows plan 00037's merge.
    CodeQuality `2026.4.1202` and `2026.4.1203` have since added `BNCQ3004` to `BNCQ3006`, `BNCQ1011` and `BNCQ3003`;
    Inspections' reading of `main` at `8e51345` finds `BNCQ3004` once in each test project and `BNCQ3003` at two
    lookups, in `DiffPanePresenter.cs` and `DiffBrushes.cs`.

    ✅ **Built 2026-12-14 as plan 00039's step 3, on `build/the-familys-releases`.** CodeQuality is pinned at
    `2026.4.1211`, AssemblyQuality at `2026.4.1126` and AutoVersioning at `2026.4.1202`, the plan's targets, and what
    they found is answered as its decisions have it: `BNCQ3004` by both headless test assemblies stating `PerTest`, the
    level they ran under; `BNCQ3003` by suppressing its two lookups where they stand, the table's lookup held by
    `BrushKeyTests`, whose set ran its three mutations as declared; and `BNCQ1009` at the two lines of
    `mutate-gates.cs`'s shard handler by the suppression its twin in `mutate-behaviour.cs` carries. The seven new
    rules that can fire here each have a build kill in `mutate-gates.cs`. The pin-revert proof is a fixture of the
    harness's own again: `fixtures/mutations/restore-after-revert/` pins DiffPlex for itself, and
    `RestoreAfterRevertTests` runs the harness over a copy of it in 28 s on the Windows box, its set run from a copy of
    the script with both of its mutations as declared. Each of the seven kills has since run alone, each rejected by
    the build with its own id. Step 5's full runs passed over the branch on 2026-12-14: a full gate run gave all 148
    mutations as declared, 16 of them killed by the build, and tripped all 97 guards first; and every behaviour set
    the branch owes, 29 sets and 774 mutations, came out as declared, six of them once planted behind a suppression of
    `BNCQ1012`, which refuses their shapes at the build. `DECISIONS.md`, *CodeQuality moves to 2026.4.1211* and
    *A run's restore after a pin it moved is held by a fixture of the harness's own*. The test's first CI run, PR #64's,
    went red on every leg that runs the suite, the harness there reading both of its kills as hosts that died, because
    `dotnet test` colours what it writes on a runner: `DECISIONS.md`, *A run is read with its colour taken out*, and
    item 55.

43. ~~**Templates' release-target rule — Brian, 2026-11-16: decided at DiffView's next `repo-conventions` sync.**~~
    — **closed by plan 00039.**
    Templates#90, merged 2026-11-11, has `check` require `scripts/release-target.cs` of a repository whose
    `packages.push` names ids, and every release resolved through it, against Brian's choice that DiffView's release
    names its own ids. Nothing is red until the sync; before it, `release-target.cs` is read against
    `.github/workflows/release.yml` and the difference goes to him.

    ✅ **Built 2026-12-14 as plan 00039's step 2, on `build/the-familys-releases`.** The plan put the difference to
    Brian as its decision 3, and he approved it as written that day: the release resolves its version through
    `scripts/release-target.cs` and goes on naming its two ids, and `scripts/assert-packages.cs` checks what it packed,
    the preflight's pack included. Both scripts and `repo-conventions.cs` are Templates' `2026.4.1212` copies, blob for
    blob, and `repo-conventions check` conforms at `--offline` and `--admin`. The resolving step, run in Git Bash on
    Windows, wrote `2026.4.1215`, its tag and both ids for the tag `v2026.4.1215`, nuget.org listing neither, and
    refused `v2026.4.915`, a dispatch with no version and a preflight with one. `assert-packages` passed over a pack of
    the solution and refused the same folder with a package neither list names beside them. `PackagingTests` and
    `PackagesPushTests` pass over the new `release.yml`, and every proof set still applies.
    `DECISIONS.md`, *The release resolves its version through release-target, and still names its ids*.

44. **AgentBaseline's theme button gives way to AppKit's — Brian, 2026-11-16.** He asked for a switch between the
    light and dark themes while he looked at the marks, and on seeing its first cut for one in the shape of
    ClaudeForge's, which the window now has: its label names the theme a click switches to. On his word the AppKit
    session was asked the same day to take ClaudeForge's switch into AppServices.Avalonia and publish it, the pattern
    being one every app of his needs. Adopting it here waits for that package. `DECISIONS.md`, *The review window's
    theme button is ClaudeForge's, until AppKit publishes one*.
    AppServices `2026.4.1203` published it on 2026-12-03, `ThemeToggleButton` in
    `Bennewitz.Ninja.AppServices.Avalonia`, so it waits now for plan 00037's merge, whose branch changes the window's
    code.
    Read ahead on 2026-12-15: that package, at `2026.4.1203` and at `2026.4.1210` alike, needs Avalonia `12.1.3` or
    later, and this repository pinned `12.1.2`. So Avalonia moved first, 2026-12-15 on `build/avalonia-12.1.3`, a change
    of its own ahead of this one: `DECISIONS.md`, *Avalonia moves to 12.1.3*. Proven there: the suite in English and
    again in German, 1189 of 1189 on Windows and 1255 of 1255 on Linux, every picture as it was; the trimmed publish
    CI makes, with no warning; a full gate run, all 148 mutations as declared and all 97 guards tripped first; and
    every committed proof set, since each resolves Avalonia, 844 mutations in 34 sets and every one as declared.

    ✅ **Done 2026-12-15 on `feat/the-shared-theme-button`.** The window's button is `ThemeToggleButton`, at
    `2026.4.1210`, and the handler, the label and the log line it needed are gone. `Startup.Open` gives it its service,
    so a test opens the window as the tool does and clicks through both themes. It carries its own name, tooltip and
    id, `ThemeToggle`. `DECISIONS.md`, *The review window's theme button is AppServices'*. Proven there: the suite in
    English and again in German, 1189 of 1189 on Windows and 1255 of 1255 on Linux; the trimmed publish CI makes, with
    no warning; a full gate run, all 148 mutations as declared and all 97 guards tripped first; and the review
    tool's 15 proof sets, since each resolves the package, 594 mutations and every one as declared.

45. **A headless flake DiffView's test assemblies are open to — the Templates session, 2026-11-16, routing a finding
    of the ClaudeForge session's.** Under Avalonia's default `PerTest` isolation, a thread that reads
    `Dispatcher.UIThread` before the headless platform builds its compositor takes the UI thread, and a test then fails
    with *"The calling thread cannot access this object because a different thread owns it"* from
    `HeadlessUnitTestSession.EnsureIsolatedApplication`: intermittently, a victim of whatever ran before it, most often
    on macOS. Both test assemblies here are open to it as configured: each declares `AvaloniaTestApplication` and no
    `AvaloniaTestIsolation`, `PerTest` is Avalonia 12.1.2's default as it is 12.1.6's, where it was read, and a build's
    outcome is posted to the dispatcher from the thread pool. No CI run of the hundred before 2026-11-16 shows it: of the
    seven that needed a re-run, two failed a ruleset check, one a network fetch, one an artifact service and one item
    37's race, and two had their macOS job cancelled before it ran a step. Templates corrected its notice the same day:
    `PerAssembly` isolation is no drop-in fix, one shared application breaking code that reads a null
    `Application.Current` and leaking queued dispatcher work between tests. What DiffView does waits for the finder's
    verdict once ClaudeForge's CI has run, and is then Brian's.

    Since plan 00039's step 3, 2026-12-14, each assembly states
    `[assembly: AvaloniaTestIsolation(AvaloniaTestIsolationLevel.PerTest)]`, the level it ran under, because
    CodeQuality's `BNCQ3004` asks that the choice be written: nothing changed at run time, and each is as open to the
    flake as before.

    The finder's verdict is in. ClaudeForge moved its headless tests into an assembly of their own in `eb1b08a7`,
    isolated `PerAssembly` behind a fixture that claims the UI dispatcher first, on a measurement of its own: with a
    thread reading the dispatcher, 1,815 of 2,000 dispatches failed under `PerTest` and none under `PerAssembly` behind
    the fixture. Templates' Avalonia template took the same shape in `c0c74fe`, with `TestProjectTests` failing any
    other project that references `Avalonia.Headless`. Brian put DiffView's move to a plan of its own on 2026-12-13,
    since it moves every headless test, and plan 00039 left it out of its scope. On 2026-12-15 he chose, through
    `/choices`, when it is written: after items 52, 53, 44 and 55.

    ✅ **Done 2026-12-16, as plan 00040 and not as the move.** Measured for the plan, the flake does not fail a test: the
    test goes missing from a run that says `Passed!` and exits 0, and so does every headless test at once where the test
    application cannot be set up. It has happened here once, most likely, in CI's Ubuntu job of 2026-10-01. Brian chose,
    through `/choices`, to keep an application for each test and have a lost one fail the run, over ending the race by
    having tests share one. CI and the release count what ran in the step that runs it, and keep xunit's report, which
    names a lost test and its error; `SuiteCountTests` holds every workflow to the count; `HeadlessSetupTests` sets each
    project's test application up from an ordinary test; and `UiThreadClaim` takes the UI thread as each setup's first
    step, which leaves under a microsecond of the moment. `DECISIONS.md`, *A headless test that goes missing fails the
    run*. Proven there: the four workflow steps run as their runner runs them, 1202 of 1202 on Windows and 1268 of 1268
    on Linux in both languages, with no assembly the release packs written after its build; the same step over a broken
    test application, refused at the count on both; four proof sets, 33 mutations and every one as declared; and a full
    gate run. ⚠ **Beside six builds left running after each headless test, the plan asked for three runs with nothing
    missing, and one of the three lost a test**, which the count refused and xunit's report named. Ten were lost in five
    such runs before.

    **What it waits for is Avalonia's**: once AvaloniaUI/Avalonia#22021 is mended, `UiThreadClaim` goes, and the comment
    on the headless package's pin says to look each time that pin moves.

46. **The reference sources, fetched by AppKit's shared script — the AppKit session, 2026-11-16, on Brian's direction
    that day.** One way across his repositories: AppKit's `reference/fetch-reference.cs`, which merges DiffView's,
    XamlQuality's and ClaudeForge's scripts, in place of `scripts/fetch-reference.cs` and its wrappers. Brian gave the
    adoption to the session working plan 00036 the same day.

    ✅ **Done 2026-11-16, and landed that day as PR #59, the session merging it on Brian's word and `main`'s run over
    it passing.** The script is AppKit's at `d3bdafe`, blob for blob, with its two empty shields beside the
    `Directory.Packages.props` kept here, and every CI job, the release and the test project's
    `EnsureReferenceSources` run it as `dotnet run --file reference/fetch-reference.cs`. Avalonia, AvaloniaEdit,
    DiffPlex and Semi.Avalonia are pinned by their packages, at the commits the nuspecs record, measured first to move
    no file DiffView reads; ClaudeForge keeps its commit, and its `local` path, `../cl/ClaudeForge`, older than the
    adoption, fits a DiffView checked out beside `cl/` rather than in it, as this one is, so here ClaudeForge is cloned
    from its URL, as the old script cloned it. `scripts/pack-diagnostics.cs` and the theme audit read the pinned
    ClaudeForge checkout alone, and `docs/theme-audit.md` changed in that row's paths and nothing else. The first
    `--update` fetched again four checkouts whose `.git` had lost its `refs` folder, which the old script never asked
    git about. The suite ran 1023 of 1023 on Windows, judged healthy; `repo-conventions check` conforms;
    `mutate-gates --guards` holds and its `--check` applies 137 of 137; and every set's `mutate-behaviour --check`
    holds. `DECISIONS.md`, *The reference sources are fetched by AppKit's shared script*.

    ⭐ **Pushed for its pull request on Brian's word the same day**, his `/choices` answer *"Push, PR, I merge"*, and
    merged by the session once all twelve checks had passed, the six required among them. CI was the script's first
    run off Windows, which AppKit's message said it had not had: on the Linux, macOS and Windows runners, in both runs
    of the pull request, it fetched all five sources at their pins on a clean checkout, reading each of the four
    nuspecs from nuget.org, and every job then built and tested green, the culture leg and the trim check included.
    The AppKit session was then sent one message, his answer *"One message after CI"*: those results, and two
    corrections to its message, DiffView's ignore line being `reference/*` rather than `reference/*/` and DiffPlex's
    package recording a commit.

47. ~~**The reference checkouts move under `reference/src/` — the Templates session, 2026-11-17, its kit's layout
    changed on Brian's word that day; adopted at DiffView's next `repo-conventions` sync.**~~
    — **closed by plan 00039.**
    Templates merged the layout as
    `164c9a5`, its PR #108. Every checkout is a folder under `reference/src/`, which `.gitignore` ignores whole with one
    line, `/reference/src`, and no `!` line, while the kit's own files stay in `reference/`, where the shields must be
    for MSBuild's walk up from a checkout. Its `fetch-reference.cs` refuses a `dir` outside `reference/src/`, asks git
    whether `reference/src` itself is ignored, and on Windows refuses unless `LongPathsEnabled` is 1, printing the
    administrator's command and never changing the setting. Templates' `check` is to hold the `/reference/src` line,
    and `check --repo` to fail a copy of the script that differs as drift, its plan 00013's steps 3 and 4, so the sync
    that brings those brings this with it: the script and the three shields copied from Templates; the nine lines
    `.gitignore` gives `reference/` replaced by `/reference/src`; every `dir` in `sources.json` moved under
    `reference/src/`, the checkouts moved or fetched again; and every path the tests, the theme audit, the README's
    source table and the documents read moved with them. Nothing is needed before then, the session says.

    ⚠ **It corrects what DiffView told AppKit with PR #59.** The script never accepted a checkout linked in from
    elsewhere, under any ignore line: its gate asks git about each checkout's `.fetched-ref`, which git refuses for a
    path beyond a symbolic link, exit 128, and the script stops on that with its own exit 2. Templates measured it
    under WSL with a real symlink and on Windows with a test canary, and the gate here reads as it says. So the reason
    `DECISIONS.md` gives for keeping the file pattern `reference/*`, *The reference sources are fetched by AppKit's
    shared script*, held only while no checkout was a symlink; the new gate asks about `reference/src` by that name, and
    a test holds a checkout moved out and linked back in as present and out of `git status`.

    ⭐ **Templates `2026.4.1119` carries the kit**, published on 2026-11-19 from Templates' `main` at `c0c74fe` and
    verified on nuget.org, the session reports. Its `repo-conventions.cs`, from `templates/bbpkg/scripts/`, fails
    `check` on a tracked kit without the `/reference/src` line, on any file under `reference/src` git sees and on a
    `fetch-reference.*` outside `reference/`; and `check --repo`, run from Templates, fails a
    `reference/fetch-reference.cs` that differs from Templates' copy. So until DiffView syncs, Templates' `check --repo
    JanusMael/Bennewitz.Ninja.DiffView` reports `reference` and `drift` failing. DiffView's own `conventions` check
    runs this repository's copy of the script, and stays as it is until the sync brings the new one.

    ✅ **Built 2026-12-14 as plan 00039's step 4, on `build/the-familys-releases`.** The kit is Templates'
    `2026.4.1212`: `fetch-reference.cs`, its three shields, `AGENTS.md` and `CLAUDE.md` blob for blob, and `README.md`
    the kit's with DiffView's own part where the kit says it lists no source. `.gitignore`'s nine lines for
    `reference/` are `/reference/src`, every `dir` in `sources.json` is under `reference/src/`, and the five checkouts
    on the Windows box were moved there rather than fetched again: each records the commit it was made at, so the new
    script reads every one `present` at its pin. `theme-audit.json`, `ThemeResolutionTests` and the README's
    theme-audit command read the new paths, and the regenerated `docs/theme-audit.md` differs in its paths and in one
    digest, Semi + compat's, `d2eff5d2b9b0` to `61141963aac9`, every file it hashes byte for byte as it was:
    XamlQuality `2026.4.1111` hashes each file's path from the deepest folder a row's files share, and that row's span
    the checkout and `Themes/Compat`, so the folder is the repository's root and the checkout's move is in its paths.
    AgentBaseline's walk names a copy under `reference/src/<name>/` as the repository `<name>`'s, as it names one under
    `reference/<name>/`, reads the kit's `src` under `reference` alone, and names no document for a file sitting in
    that `src` itself; `corpus.json`'s three new mutations, each run alone, are killed by
    `CorpusExclusionTests.Each_copy_is_named_and_judged_by_the_document_it_copies_not_by_its_bytes` and
    `CorpusExclusionTests.A_copy_sitting_directly_in_a_copy_directory_is_named_with_no_identity`. `DECISIONS.md`, *The
    reference sources are the family's reference kit, in reference/src*.

48. **A drag over a padded line taller than its pane overflowed the stack — Brian, 2026-11-19.** In AgentBaseline's
    review window, JanusHalo against the seed, a drag in the right pane killed the process with `0xc00000fd`:
    AvaloniaEdit brings the caret into view as its whole padded line, `MakeVisible` alternates between the edges of a
    rectangle taller than the viewport, and the selection handler brings the caret in again on every scroll it
    causes. Every view with padding was exposed, the editor and the viewer; the unified view has none.

    ✅ **Fixed 2026-11-19 on `fix/a-padded-line-taller-than-the-pane`, cut from `main` at `b863932`, and landed as
    PR #60 on 2026-11-23.**
    `DiffTextView` brings the caret in as its line's own row and leaves the pane where it is for a rectangle that
    already covers it, reached through `DiffTextArea`, the route Brian chose over a scroll listener; the
    accessibility gate leaves the two to the pane, and `BNXQ1003`'s reading holds the text area to AvaloniaEdit's
    lookups. The six tests written first failed before the fix as the crash predicts, each drag stopped by
    `ScrollTripwire` rather than by the stack, and `DiffTextViewTests` grew to eleven: a pane shorter than a row, a
    rectangle other than the caret's, the two subclasses' parity with AvaloniaEdit's, and the wheel he said he may
    have turned with the button held. A full gate run in four worktrees gave all 141 as declared and tripped all 97 guards
    first, the four new ones among them; the four sets the change owes came out as declared, 39 mutations with every
    declared test killed, `Mutations/text-view.json`'s eleven among them, its pane built over AvaloniaEdit's own text
    area failing eight of the eleven tests; and the suite ran 1035 of 1035 on Windows, `Passed!`, which `catch-crash`
    judged healthy. `DECISIONS.md`, *A padded line taller than its pane is brought into view by its own row*.

    ⭐ **It held when Brian retried it by hand on 2026-11-20: *"no crash"*.** The build was plan 00036's tip, `6700120`,
    with this branch's `DiffTextView.cs`, `DiffTextArea.cs` and `DiffPanePresenter.cs` laid over it, each equal to
    `0384b3f`'s, on the 2026-11-10 corpus with JanusHalo against the seed: he pressed and dragged in the right pane in
    the blank space opposite the removed blocks near line 132, and turned the wheel there with the button held. The
    Linux and macOS legs are CI's.

    ⭐ **Pushed on Brian's word, his `/choices` answer *"Push both, fix first"*, and merged on 2026-11-23** once all
    twelve of its checks had passed, the six required among them, the Linux and macOS legs included. Plan 00036's
    branch, pushed beside it as PR #61, was rebased onto it.

49. **Each surface logs what its user did — Brian, 2026-11-19, plan 00037.** After AgentBaseline's window died under
    him and left no log, he asked for a log in ClaudeForge's style there, in the library and in the demo alike, and
    chose ClaudeForge's form for every line, a tag and `key=value` pairs, coordinated through the Templates session as
    the family's standard, Templates' plan 00014. Plan 00037 was revised to that standard, approved on 2026-11-21 and
    committed alone; it is complete on `feat/each-surface-logs-what-its-user-did`, and went up as PR #63 on
    2026-12-11, on Brian's word of 2026-12-03.

    ✅ **Step 1 done 2026-11-21: the demo's pipeline writes each line through.** A process that logged 206 lines and
    died by `Environment.FailFast` left all 206 in the file, and both sinks render `{Message:lj}`, which writes an enum
    quoted, so an enum is logged by its name. `DECISIONS.md`, *The demo's pipeline writes each line through, and an
    enum is logged by its name*.

    ✅ **Step 2 done 2026-11-23: every line the library and the demo write is in the form**, a line for a line, every
    `:l` gone, and the one template outside `DiffViewLog` moved into it. `LogFormTests` reads every template under
    `src` and holds it to the form, holds its own reading to each way a template can leave the form, and holds every
    line the library can write equal in a family sink and under `Microsoft.Extensions.Logging`, which is what sees an
    enum handed to a hole as itself. `Mutations/log-form.json` proves the three able to fail, 13 mutations as declared:
    each of the 12 red ones killed by the test it names, and the green one green. The attended pass reads the new
    lines, and the suite ran 1073 of 1073 on Windows, `Passed!`, which `catch-crash` judged healthy. `DECISIONS.md`,
    *Every line the library and the demo write is the family's form*.

    ✅ **Step 3 done 2026-11-24: AgentBaseline logs its review**, through the demo's pipeline under its own name and
    directory, which its start-up names first. It writes a line for each move, verb, save and theme switch, saying
    whether F8 or a button made a move, and none for a caret's move; the start-up's command line, corpus, seed,
    decision file and what the corpus left out, or why it refused; and the window's size as it opens and once a resize
    rests. The view is handed the same factory, so its panes' clicks and selections land in the same file. A run opens
    with the demo's start lines and ends with an exit line that says when an unhandled exception ended it, the shape
    AppKit's plan 00009 gives its entry point, and the demo's exit line says so too now. `ReviewLogTests` reads every
    line through a family sink, and `Mutations/review-log.json` proves its ten tests able to fail, 24 mutations as
    declared; and the nine sets the branch owes, the three that step 2's change to `DiffPanePresenter` owed among them,
    ran 291 mutations as declared in four worktrees, each of their 98 tests killed by one. The suite ran 1083 of 1083
    on Windows, `Passed!`, which `catch-crash` judged healthy.
    `DECISIONS.md`, *AgentBaseline logs its review*. ⚠ Item 50's two section buttons, plan 00038's, are acts nothing
    logs yet, being on their own branch: whichever of the two branches lands second writes their lines. Steps 4 to 6
    follow: the library's acts, the demo's share and the record.

    ✅ **Steps 4 and 5 done 2026-11-26: the library writes every act on its own surfaces, and the demo only its own.**
    At `Debug` under the interaction category, beside the panes' clicks, selections and folds: a command from the key
    map, a choice from one of its menus, the find bar's acts with the query as its length, a copy arrow's copy, a side's
    edits once they rest, what a save chosen from a menu came to, the connector's and the map's clicks and drags, the
    banner's and the strip's buttons, and where each navigation landed. Each is written by the surface it was made on,
    so a verb a host runs from a button of its own writes nothing, and an edit or a query still resting is written
    ahead of any other act's line, so the log keeps the order things were done in. The demo's `ActionLog` writes only
    the machine, the window and its menu bar now; its chords, landings, menus' choices, copies and edits come from the
    library in the shapes it had given them. The two steps are one change, neither being green alone.
    `InteractionLogTests` and `DemoActionLogTests` read every line, the unified view's own handlers' among them, a host
    at `Information` is told none and the sentinel reaches none. `Mutations/interaction-log.json` and
    `Mutations/demo-action-log.json` prove them able to fail, and with `log-form.json` and `view-emphasis.json` the
    four sets the change owes ran 76 mutations as declared in four worktrees, each of their 43 tests killed by one,
    once two mutations the compiler had refused were re-pointed. The suite ran 1097 of 1097 on Windows, `Passed!`,
    which `catch-crash` judged healthy.
    `DECISIONS.md`, *The library writes every act on its own surfaces*.

    ✅ **Rebased 2026-11-26 onto plan 00038, which landed first as PR #62 on Brian's word, and the section walk writes
    its lines.** In the rebase, 00038's two walk commands took the form step 3 gave every review command, an action
    told what ran it. Each press of the walk writes `[Review.Walk]` before it lands: the section and the pane it
    landed on, or why it went nowhere, and whether Ctrl+N, Ctrl+P or a button made it. `ReviewLogTests` reads it, and
    seven more mutations in `Mutations/review-log.json` hold it. The rebase merged two plans' edits to one file, so
    everything the branch owes against `main` ran again: twelve sets, 401 mutations as declared in four worktrees and
    each of their 151 declared tests killed by one, `section-walk.json` and `review-window.json` among them. The suite
    ran 1115 of 1115 on Windows, `Passed!`, which `catch-crash` judged healthy. `DECISIONS.md`, *AgentBaseline logs its review*. Step 6 follows:
    the record and the pass through the tool.

    ⛔ **Step 6's first build died before its window opened, 2026-11-30.** Brian ran it over the 2026-11-10 corpus and
    met only the fatal-error hook's dialog: the start-up named the log `agent-baseline`, and the diagnostics package's
    sink refuses a prefix holding a `-`, from inside `ConfigureLogging`. No test had handed the package the start-up's
    options. `ReviewLogging.Options` builds them now, the log named `agentbaseline` as the demo's is `diffview`, and
    `ReviewLogTests` builds the package's own sink from them. Three more mutations in `Mutations/review-log.json`, the
    dashed prefix first, each kill that test in a run narrowed to them, and the full run the change owed, in four
    worktrees the same evening, ran `review-log.json`'s 34 and `startup.json`'s 70 as declared, every declared test
    killed.
    The suite ran 1116 of 1116 on Windows, `Passed!`, which `catch-crash` judged healthy. `DECISIONS.md`,
    *AgentBaseline logs its review*. The pass runs over a second build.

    ✅ **A host's own edit is written as the host's, 2026-12-03.** Brian chose, over keeping the line as it was or
    dropping it, that the library's line for an edit a host makes in code say so. `SideBySideDiffView.BeginHostEdit`
    opens a scope in which every change to a side's document is written `[Pane.Edit] … source=host`, never one line
    with a reader's edit, and AgentBaseline's take and drop each open one. `InteractionLogTests` and `ReviewLogTests`
    each gained a test, held by six mutations and two. The ten sets the change owes ran 389 mutations as declared in
    four worktrees, each of their 153 declared tests killed by one, and the suite ran 1118 of 1118 on Windows,
    `Passed!`, which `catch-crash` judged healthy. `DECISIONS.md`, *A host's own edit is written as the host's*.

    ✅ **Step 6's pass through AgentBaseline, each log read back cold — 2026-11-30 and 2026-12-11.** Brian reviewed
    the 2026-11-10 corpus's first pair, JanusHalo against the JANUSSER6 seed, and each log was read before anything
    else was looked at. The first pass, over a build of `5efc4b6`, gave back his whole path: the window resized; the
    walk's buttons pressed six times, the last three going back and coming round; one line copied by a copy arrow; a
    take that came back `unchanged` because the copy had made it, and one that replaced 21 lines; the moves between
    the two candidates; the theme switched to light; two saves dismissed and a third written; and the exit. He
    corrected nothing in it, and asked for a second pass to get in the keys it said he had not pressed. Two windows
    for that were lost before anything was done in them, the first closing with no exit line, most likely with its
    terminal tab when this session restarted, and the second with the machine's restart, their logs holding nothing
    after the start but the window's sizes and, at a change of scaling, one compositor error of Avalonia's own. The
    second pass, over a build of `9642228`, gave back three presses of Ctrl+N and three of Ctrl+P, `source=keyboard`,
    the last coming round; a take that inserted a section the seed lacks, its edit written
    `[Pane.Edit] … linesAdded=22 … source=host`; a drop refused with its reason and nothing written, which is item 52;
    a selection of 207 characters in the taken section and one edit over it, written with no source; clicks in both
    panes and two more selections; a save dismissed and a save written; and the exit. The one thing the log could
    not say is that the edit was typing over the selection rather than deleting it, which the saved file shows, an
    edit's line counting lines and not characters. Between them the two passes made both of the walk's sources, all
    three things a take can do to the baseline, a copy, a refused drop, a reader's edit beside the tool's, the theme
    switch and both ends of a save; F8, leave, defer and a drop that removes are `ReviewLogTests`' alone.

    ⭐ **Brian's choices of 2026-12-03, after the first pass**: a take's and a drop's edits are written as
    the host's, which `9642228` built; the copy arrows the review window still offers are item 51, for later; plan
    00037 goes up as one pull request once this record is written; DiffView's next `repo-conventions` sync, which
    items 42, 43 and 47 wait for, follows its merge; and plan 00038's session, idle since PR #62, is archived.

    ✅ **The full gate run the branch owed, 2026-12-11.** It edits five files the gates' mutations edit,
    `SideBySideDiffView.cs`, `DiffBuildController.cs`, `InlineDiffView.cs`, `DiffFindBar.cs` and `DiffPaneMenu.cs`,
    and no run had been made over it. In four worktrees and 16 minutes, over `9642228`, it gave all 141 as declared:
    130 killed by the test each names, 9 by the build and 2 green by design, with nothing survived, no-op,
    unexpectedly red, wrong-killer or aborted; all 97 guards were tripped first by one of them, and the worktrees
    were removed after it.

    ⚠ **Up as PR #63 on 2026-12-11, where the German leg failed one test of 1184.** That leg runs on Linux, and
    there, in German and with a count showing, the side-by-side view's find bar began its Close button past the
    edge of a 900-pixel window, at 933 px in WSL's Ubuntu, so `InteractionLogTests`' click on it landed on nothing
    and the bar stayed open. In English the row fits on Linux, and in German on Windows; the unified view's, which
    has no scope group, fits in German on both; the overflow is item 53. The test now runs at 1280 px, and its
    click helper refuses a point outside the window and names where the part was: under German in WSL it passes
    at 1280 and, put back at 900, fails on that refusal, `PART_Close` centred at 944.5 px. On Windows
    `InteractionLogTests` ran 25 of 25 in English and in German, and `Mutations/interaction-log.json`, which the
    test file owes, gave all 51 as declared in four worktrees.

50. **Two buttons walk the sections that differ — Brian, 2026-11-19.** Looking at JanusHalo's `CLAUDE.md` against the
    JANUSSER6 seed in the review window, finding each section's mark meant scrolling and clicking, and the drag that
    did it was item 48's crash. Plan 00038, approved the same day once his `/choices` had settled it: *Previous
    section* and *Next section*, and Ctrl+P and Ctrl+N, Beyond Compare's keys, over the sections the baseline and the
    candidate do not hold alike, in the order the panes show their rows, each in the pane that has it and the right
    when both do, the keyboard there and the heading's row at the top of the view; past an end the walk comes round,
    behind `WrapSectionWalk`, a styled property nothing binds yet.

    ✅ **Built 2026-11-24 on `feat/two-buttons-walk-the-sections-that-differ`**, its plan committed on a branch of its
    own cut from `main` at `b863932` and rebased onto `d17a632` once items 48 and 41 had landed. `SectionWalk` and
    `ReviewSession.SectionAfter` and `SectionBefore` are the walk, and `ReviewWindow` its buttons, chords, keyboard,
    caret and scroll. `SectionWalkTests`' seventeen are held by `Mutations/section-walk.json`, 46 mutations as declared
    with its green control and every declared test killed, its first run having found one mutation the compiler
    refused rather than a test killed, a field left assigned and unread; the eight sets the change owes came out as
    declared, 374 mutations with all 138 of their declared tests killed, in 33 minutes over four worktrees; the suite
    ran 1087 of 1087 on Windows, `Passed!`, which `catch-crash` judged healthy; and a full gate run in four worktrees, owed by the window's markup and the
    accessibility gate's remark, gave all 141 as declared, 130 killed by the test each names, 9 by the build and 2
    green by design, with all 97 guards tripped first. `DECISIONS.md`, *Two buttons
    walk the sections that differ*, records where the build read the plan's words more narrowly than they say.
    **Landed as PR #62 on 2026-11-26** once all twelve of its checks had passed, pushed on Brian's word that day and
    ahead of plan 00037, which was rebased onto it and writes the walk's lines; his look at the walk over the first
    pair, which no test gives, comes with plan 00037's pass through the tool.

51. **The review window still offers the library's copy arrows — the first pass, 2026-11-30, and Brian's choice of
    2026-12-03 to leave it for later.** Brian copied one line into the baseline with a right pane's arrow, then took
    the section that held it, which came back `unchanged`. A take never copies by the diff's alignment, which over a
    reordered candidate writes one rule over another (`AccumulatorEdits`); an arrow copies exactly that way and
    records no decision, so here one was recorded only because the take followed. No decision covers whether the
    window offers the arrows at all. The two ways out found so far: the save reports the baseline's lines that no
    take, drop or decision accounts for, or the library gains a switch that hides the arrows and AgentBaseline sets
    it.

    **Brian chose the first on 2026-12-16, through `/choices`:** the arrows, `Alt+Left` and the menu's copy entries
    stay, and the report a save writes lists every line of the baseline that no decision accounts for, whether a copy or
    typing put it there. A change of its own after plan 00040.

    **And on 2026-12-21, through `/choices`:** the report lists what the baseline lost as well, in a list of its own,
    each lost line named by its section and its text: a line deleted by hand, or by a copy over rows where the candidate
    has none, is recorded by no decision either, and a rule gone with no drop is the quiet case.

    ✅ **Built 2026-12-21 on `feat/the-report-lists-what-no-decision-accounts-for`.** The report a save writes has a
    section of its own, *Lines no decision accounts for*, with two lists: what the baseline holds and no decision put
    there, each line by its number, and what it lacks and no decision took out, each line under the section it stood
    in, and `None:` with a sentence when both are empty. `UnaccountedLines` reads the baseline against the seed with
    this run's takes and drops made to it. Sections pair by heading path, what no path pairs is read as one text
    against the other, and each side is re-broken in the other's lines first, so a paragraph only wrapped otherwise
    lists nothing and a line changed by a word is in both lists. `DECISIONS.md`, *A saved report lists the lines that
    no decision accounts for*. Twenty tests, 18 in `UnaccountedLinesTests` and 2 in `SaveTests`; four proof sets owed
    gave all 174 mutations as declared. The whole suite passed on 2026-12-21, 1240 of 1240 on Windows in `en-US` and
    again in `de-DE`, each log judged healthy by `catch-crash --expect auto`. A full gate run over its tip, in four
    worktrees on the same day, gave all 148 mutations as declared and tripped all 97 guards first; it stands for item
    61's as well.

52. **A drop takes the section under the left pane's caret, which the window may not be naming — the second pass,
    2026-12-11.** Brian walked the right pane with the keys, took the section the walk had reached, and pressed
    *Drop* two seconds later. The drop went to the section under the left pane's caret, which nothing had moved from
    the top of the seed: *Working preferences*, the whole of the first heading. It was refused, every other section
    under that heading changing with it, so nothing was written; but at the press the line under the panes stood on
    the take and the mark on the right pane's section, and from a caret in a section of its own the drop would have
    removed one the window had not named. The two ways out: *Drop* acts only while the line names the baseline's
    section, or the line names *Drop*'s section whichever caret moved last.

    **Brian chose on 2026-12-14, through `/choices`: every verb acts on the section the window names.** Take, Leave
    and Defer act while the line under the panes names the candidate's section, and Drop while it names the
    baseline's; otherwise the verb does nothing and says which pane to put the caret in. A change of its own, after
    plan 00039.

    ✅ **Built 2026-12-15 on `feat/verbs-act-on-the-named-section`**, behind the fixes of items 56 and 57, which its
    tests found. The window holds one section, the one at the caret that moved last or at the caret of the pane that
    took the keyboard since; it marks that one, and the verbs act on it and on no other. A drop and a move to another
    candidate leave none marked, and a verb that finds no mark in its pane says what is marked and where to put the
    caret, the log with it. "Names" is read as "marks", because the line also says what a command did. The tests found a
    fault of plan 00038's as well: the pane that has the keyboard settles its caret over the padding a landing diff
    gives its line, which the window took for a move, so the first *Next section* on such a candidate passed over its
    first section that differs. A review of the change then found one of its own, ahead of its commit: a drop leaves the
    caret in the section beside the one it removed, which nothing marks any more, so a press of the walk counted from
    there passed that section over without a word, and of sections in a row only the baseline has, every other one was
    shown. The walk goes on from where the dropped section was. `DECISIONS.md`, *A verb acts on the section the window
    marks, and on no other*.

    **Proven over the branch, CodeQuality's new pin included**: the suite on Windows, 1151 of 1151 in English and again
    in German, each log judged healthy by `catch-crash --expect auto`; a full gate run, all 148 mutations as declared
    and all 97 guards tripped first; and the 31 proof sets the branch owes, all 820 of their mutations as declared,
    `named-section.json` and `caret-column.json` new among them. The Linux legs are its pull request's CI.

53. **The find bar's one row runs past a narrow view — PR #63's German leg, 2026-12-11.** In German on Linux the
    side-by-side view's find bar, with a count showing, is wider than 900 px: in a 900-pixel window the view
    fills, its Close button begins at 933 px, past the window's edge, where it can be neither seen nor clicked,
    though Escape still closes the bar. In English on Linux and in German on Windows the row fits, and the
    unified view's, which hides the scope group, fits in German on both. The bar is one horizontal `StackPanel`
    that neither wraps nor gives way (`Themes/DiffFindBar.axaml`), its query box a fixed 220 px, so a narrower
    host or longer labels lose more of the row's end. The ways out found so far: the row wraps, the query box
    gives way first, or what the row cannot hold goes behind a button of its own.

    **Brian chose on 2026-12-14, through `/choices`: the row wraps.** Every button stays on screen and in tab order at
    any width, and the count is given room for its longest text, so that typing never flips the bar between one row
    and two. A change of its own, after plan 00039.

    ✅ **Built 2026-12-15 on `fix/the-find-bar-wraps`**, cut from item 52's branch, behind the fix of item 58, which
    pictures of the bar found. The row breaks between its groups, and inside one only where the group is wider than the
    view, and the count's place is held by the longest text it can show. Over the old bar 26 of `FindBarRowTests`' 27
    failed, and `Mutations/find-bar-row.json` came out as declared, its green control with it. Under Linux, where the
    fault was first seen, the interaction test that had run off the window passes at 900 px again, in German and in
    English. The bar's two pictures were taken again there: the panes stand 27 px lower under a second line, and beyond
    that only the overview map and a scroll bar moved, both of which follow the panes' height. What it costs is width:
    in English under Semi a 900-pixel view shows the bar on two lines where it showed one. `DECISIONS.md`, *The find
    bar's row wraps, and its count keeps one width*.

    **Proven over the branch, the fixes of items 58, 59 and 60 included**: the suite in English and again in German,
    1189 of 1189 on Windows and 1255 of 1255 on Linux, every frame among them, each log judged healthy by
    `catch-crash --expect auto`; a full gate run, all 148 mutations as declared and all 97 guards tripped first; and the
    six proof sets the branch owes beyond item 52's, all 93 of their mutations as declared, `find-bar-row.json`,
    `connector-clip.json` and `in-flight.json` new among them.

54. **Two of `AGENTS.md` §9's Linux readings, measured otherwise — QuailTail, on JanusHalo, 2026-12-11.** Two points
    DiffView's session had sent it differ from what it measured that day. Avalonia publishes `AutomationId` over
    AT-SPI: on Avalonia `12.1.3`, a run under Xephyr found `FollowTailCheckBox`, an `AutomationProperties.AutomationId`,
    and `LinesList` by their AT-SPI accessible ids, as every Linux harness of its repository has found controls since
    its `plans/00006`. So the driver's paths of ids, Windows only in §9, should work over an AT-SPI back end scoped to
    the process, as they do over UI Automation. And ImageMagick's `import -window <id>` captured correct frames on
    `:0`, XWayland under GNOME on Wayland, the id from `xdotool search --onlyvisible --pid` and the window on top and
    unobscured, where §9 has `import` working in no form. QuailTail took no root or region grab, which §9 records as
    solid black, so the two readings may both hold; whether a covered window grabs as well is unmeasured. Plan 00039
    left §9 as it is, the two correcting the record of driving the demo on Linux rather than the family's
    conventions; they go to the change that next touches §9.

    QuailTail wrote again on 2026-12-15, for information: its Linux harnesses run off screen now, each on an X display
    of its own, TigerVNC's `Xvnc` with `openbox`, started for one command and ended with it. All 31 pass there
    unchanged, three at a time in 5.6 minutes, with nothing on the desktop, which is its own measurement. The script
    names no application, so DiffView's Linux driver could run the same way and stop borrowing a desktop in use;
    `xdotool` should work there, which QuailTail has read and not yet measured. It helps only a program that speaks
    X11, and it tests neither the GPU nor GNOME's window manager. Whether DiffView takes it up is Brian's.

    **Brian chose on 2026-12-21, through `/choices`:** with the next change to §9, beside the two readings above.

    ✅ **Done 2026-12-30, on plan 00041's branch `claude/trusting-raman-4562c3`**, in a commit of its own after the
    plan's step 4, which moved §9's Linux readings to `docs/ui-automation-notes.md`'s *On Linux, and on this box in
    particular*: QuailTail's `import` reading stands beside the bullet that says `import` works in no form, and the
    AT-SPI reading and the off-screen display each as a bullet of their own after it.

55. **Two more readers of a run read it from a line's start — PR #64's first CI run, 2026-12-14.** On a CI runner
    `dotnet test` colours what it writes into a pipe as well, starting each line it colours with an escape and the
    line after with the reset, and `mutate-behaviour` read every kill there as a host that died until `Judge.Plain`
    took the escapes out: `DECISIONS.md`, *A run is read with its colour taken out*. Two more readers anchor at a
    line's start. `mutate-gates`' `TrippedGuards` opens a failure on a line beginning `failed ` and reads its frames
    from the line's start, so a coloured run would trip no guard first, and a full run made on a runner would fail
    every guard; and `catch-crash`'s `Count` reads each count of the summary from its line's start, so a coloured run
    that passed would be judged to be missing its counts. CI runs neither over a run, `mutate-gates` only for
    `--guards` and `--check` and `catch-crash` not at all, so neither has misread one. The repair is `Judge.Plain`'s,
    with a coloured fixture for each reader.

    **Brian chose on 2026-12-15, through `/choices`: a change of its own, after items 52, 53 and 44.**

    ✅ **Fixed 2026-12-15 on `fix/readers-of-a-coloured-run`.** Each takes every escape out of a run once, ahead of
    every reading. The runs they are held to were captured under Linux as a runner's `dotnet test` writes one: a gate
    failing under one of the harness's own mutations, coloured and under `--no-ansi`, and a run of three test projects
    that passed. Over them both readers went wrong as this item said they would, and now both read them right.
    `mutate-gates --read <log>` is new, the way to show that harness a run, and with it the reading that tells a dead
    test host from a killed mutation is held by a test for the first time. `MutateGatesTests` holds that harness and a
    new test of `CatchCrashTests` the other; `Mutations/mutate-gates.json` and `Mutations/catch-crash.json` came out as
    declared, nine mutations, their controls green. `DECISIONS.md`, *A run is read with its colour taken out*. Proven
    there: the suite in English and again in German, 1192 of 1192 on Windows and 1258 of 1258 on Linux, each
    judged by the `catch-crash` this changes; and a full gate run by the `mutate-gates` this changes, all 148
    mutations as declared and all 97 guards tripped first, the same in every verdict and every trip as item 44's run,
    which the old reading judged.

56. **An edit above the caret overflowed the stack — found 2026-12-15 by item 52's own tests.** A pane set its caret's
    column to 1 on any line the model pads. Until a re-diff lands, a line an edit moved to such a number is still the
    one built without padding, so AvaloniaEdit put the column back to 0, the pane set 1 again, and the process died
    with `0xC00000FD`. It needed no timing: one *Take* in AgentBaseline's review window ended the process, the unsaved
    baseline going with it, and one block copied in the editor runs away the same. Any editable pane was exposed, and
    a pane whose padding generator had faulted; the unified view, which has no padding, was not.

    ✅ **Fixed 2026-12-15 on `feat/verbs-act-on-the-named-section`, a commit of its own ahead of item 52's.** The pane
    reads the column, which has AvaloniaEdit settle it, and sets none. Four of `CaretColumnTests`' five fail with the
    set put back, stopped by `CaretTripwire` so that a regression fails its test and not the test host, and the fifth
    with the read taken out; `Mutations/caret-column.json` came out as declared, its control green. `DECISIONS.md`,
    *The caret's column on a padded line is read and never set*.

57. **The caret went dark as a re-diff landed — found 2026-12-15 by item 52's tests.** Drawing the caret read its visual
    column, which AvaloniaEdit works out as it is read. Over a line the landing model had just padded, the caret at its
    start, the read moved the caret while the frame was drawn, which Avalonia refuses: `DiffCaretRenderer` reported a
    fault, the view went `Degraded` and no caret was drawn until the next model. The caret has to be due for drawing in
    the frame the model lands in, as its blink has it every half second. Deleting whole lines in the editor reaches
    that, and so does F8 onto a candidate whose first line is padded, both measured headless; the logs on this machine
    hold no such fault.

    ✅ **Fixed 2026-12-15 on `feat/verbs-act-on-the-named-section`, a commit of its own after item 56's.** A frame works
    the column out from the caret's location and never asks the caret, save that a box selection, which can take it past
    the end of its line, has its column kept from the last move. Three more of `CaretColumnTests`, the first of them
    failing on every run with the old read, and four more edits of `Mutations/caret-column.json`, as declared. That
    first one took the ink of the letter beside the caret for the caret's, and passed with no caret drawn. All three
    measure the caret's own ink now, and a fifth edit, which draws the caret in no ink, fails it.
    `DECISIONS.md`, *A frame never moves the caret*.

58. **The connector drew over the find bar and the header — found 2026-12-15 in pictures of item 53's bar.** Nothing
    clipped the column between the panes, a plain `Control` where the views and the headers are templated ones, which
    clip themselves. So the band of a change that began above the view ran on up to the top of the view, 16 px wide,
    over the find bar and the header, and a click there was the connector's: in one picture the band lay over part of
    the find bar's *Changed* button. It has stood since the column was first drawn, `39b3d81` of plan 00001's phase 7,
    in the editor and the viewer alike. The unified view has no connector.

    ✅ **Fixed 2026-12-15 on `fix/the-find-bar-wraps`, a commit of its own ahead of item 53's.** The column clips to its
    own bounds, and Avalonia's hit test keeps to them with it. Both of `ConnectorClipTests` failed over the old column,
    all 1,376 pixels above it changing as the panes scrolled, and `Mutations/connector-clip.json` came out as declared,
    its control green. Read once over the view's whole width, in Semi, nothing else draws above the panes: 201 pixels
    there changed with a scroll, and 530 with the find bar open, and none does now.

59. **A finished build was still called in flight — a trial on Linux, 2026-12-15.** The whole suite ran there over
    `fix/the-find-bar-wraps` with Avalonia `12.1.3` in, and one of 1,246 tests failed in German:
    `EditUnderFoldTests.A_revert_after_a_same_line_edit_leaves_each_fold_over_the_lines_it_covered` read
    `CurrentBuild` as a task that had run to completion where it asks for none. It is item 37's mechanism, a build whose
    worker is done before it is awaited landing inside its own start, which then wrote its finished task over the null
    that landing had set. Nothing but tests reads it. Three had the premise, so any slow leg could go red by chance,
    `main`'s among them.

60. **What a view cancelled could still land — found 2026-12-15 in reading item 59.** An outcome was applied while its
    generation was the latest, and a cancel that starts nothing leaves it so: a source cleared as its build ended
    brought the view back `Ready` over a side that was gone, and a find bar closed as a search of more than 2,000 rows
    ended got its matches back. It is as old as the first build worker, `35a0be6`, and the first search, `dbedecf`, in
    all three views for a build and in the two that search for a search.

    ✅ **Both fixed 2026-12-15 on `fix/the-find-bar-wraps`, in a commit of their own.** A start records its task only
    while it is unfinished, and a landing asks the token beside the generation. All nine of `InFlightTests` failed over
    the old code, three runs in three, and `Mutations/in-flight.json` came out as declared, its green control with it.
    In a copy whose quick builds all land inside their start, AgentBaseline's 339 tests passed, and of the window
    suite's 741 nothing failed but the eleven that read the reference checkouts, which the copy had not, and two
    scratch tests of item 61. `DECISIONS.md`, *A cancelled build changes nothing, and a landed one is in flight no
    longer*.

61. **A host that changes a source from inside one of the view's own notifications — found 2026-12-15 beside items 59
    and 60.** A view raises `State`, `Document` and `IsStale` as it announces a build and as it lands one, and a host
    may assign a source from a handler of any of them. Scratch tests asked both views. As a build is announced, the
    host's own assignment throws `ObjectDisposedException`: the build it began inside that one has disposed the token
    source the outer goes on to read. As a model lands, nothing throws, and the view says `Ready` while the host's build
    runs and there is no document, until that one lands. `BuildCompleted` and `BuildFailed` come last and are safe.
    Neither the demo nor AgentBaseline changes a source from a handler, so nobody here meets it, and it is as old as
    `35a0be6`. Not fixed: which of two requests wins, and what a host is told in between, is a design of its own.

    **Scheduled by Brian on 2026-12-16, through `/choices`, after plan 00040**: the host's last assignment wins.

    ✅ **Built 2026-12-16 on `fix/the-hosts-last-assignment-wins`.** A source or an option set from a handler waits until
    the view has finished saying what it was saying, and what waited is then one build, both documents taken up first:
    `BuildRequests`, which both views hold. A build answered before it ran never runs, and one answered as it landed
    raises neither `BuildCompleted` nor `BuildFailed`. Reading what else the wait touched found a hazard of its own
    making ahead of the commit: a side has its new source's path from the assignment on, so a `Save` from the same
    handler would have written the old text over the new file. The side lets go of its old document as its source is
    assigned now, the edit, the handlers and the file's stamp with it. `DECISIONS.md`, *The host's last assignment wins,
    and a view finishes speaking first*; the hosting guide says what a host sees. The whole suite passed on
    2026-12-21, 1220 of 1220 on Windows in `en-US` and again in `de-DE`, each log judged healthy by `catch-crash
    --expect auto`. Its full gate run is item 51's, made over that branch's tip on 2026-12-21, item 51 being cut
    from this one: all 148 mutations as declared and all 97 guards tripped first.

62. **Two small mends to what tests the tests — found in plan 00040's measurements, 2026-12-16, and scheduled by Brian
    the same day, a change of their own after the plan.**
    `InlineDiffViewTests.A_throwing_decorator_degrades_the_control_and_the_text_still_renders` passes over a pane whose
    text is hidden: it reads what the background renderer drew last, which a frame drawn before the fault answers, where
    its two twins in `DiffPanePresenterTests` capture a frame after it and look for the text. And `mutate-behaviour`'s
    reader of a test file takes `public void` and `public async Task` for a test but not a plain `public Task`, so seven
    tests, five in `MenuSnapshotTests` and two in `MinimapSnapshotTests`, could stand in a set unproven with nothing
    said.
    ✅ **Both mended 2026-12-16.** The unified view's test draws a frame after the fault and looks for line 1's text in
    it, as its twins do. `Mutations/unified-fault.json` proves it, with a fault that hides the pane's text: that
    survived the test as it was, and the test as it is fails on it. And the reader takes a test that hands back its
    task, with a fact of that shape in its fixture and a mutation of its own in the harness's set, 68 as declared. The
    set over `InlineDiffViewTests` names no test file, so it holds that one test to account and none of the class's
    others.

63. **XamlQuality `2026.4.1216` is on nuget.org — the Inspections session, 2026-12-16.** It carries the fix this
    repository asked for, Inspections' PR #200: the theme audit roots each file it digests at its own source, so moving
    one checkout no longer moves another's row. That session expects three rows of `docs/theme-audit.md` to move once
    with the bump from `2026.4.1111`, Simple, Semi + compat and ClaudeForge, so the report is regenerated with it. It
    says that no finding of the rules run here moved on our code, and counts ten new rules, `BNXQ1012` to `BNXQ1021`,
    none of which does anything until a gate constructs it. A pin move owes a full gate run. Not scheduled; whether to
    adopt any of the ten is Brian's.

    It landed plan 00040's eight findings too, as its PR #208, in `docs/avalonia-gotchas.md` and
    `docs/codequality.md`, measuring the fixture's deadlock again and finding the same, and its own CI reads xunit's
    report now and fails when that names a lost test.

    **Brian chose on 2026-12-21, through `/choices`:** the pin moves, a change of its own after item 51, with
    `docs/theme-audit.md` regenerated and a full gate run. Whether to switch on any of the ten rules is for later.

    ✅ **Moved 2026-12-21 on `build/the-audit-roots-each-file`.** Its sources move several rules the gates construct, so
    a scratch probe read every rule over one commit at both pins: none of the 66 readings both take moved. The ten new
    rules run nowhere here; over the same scans eight read nothing, and `BNXQ1012` and `BNXQ1021` each inspect one thing
    and find nothing. `docs/theme-audit.md` is `ReferenceAuditTests`' fresh run, three digests moved and no count. The
    24 behaviour sets the pin owes gave all 292 mutations as declared, and a full gate run over it, in four worktrees,
    all 148 as declared, tripping all 97 guards first. The whole suite passed on 2026-12-22, 1240 of 1240 on Windows
    in `en-US` and again in `de-DE`, each log judged healthy by `catch-crash --expect auto`. `DECISIONS.md`,
    *XamlQuality moves to 2026.4.1216, whose audit roots each file at its own source*.

64. **`BNXQ1012` and `BNXQ1021` become gates — Brian, 2026-12-23, through `/choices`.** Of item 63's ten new rules
    he turned on the two with something here to read, as a change of their own after item 63, and left the other
    eight off. `BNXQ1012`, a binding the XAML compiler does not check, reads the review window's one binding with a
    path, its outcome band's plain `{Binding #OutcomeText.Text …}`, which the root `Directory.Build.props`'
    `AvaloniaUseCompiledBindingsByDefault` makes compiled. `BNXQ1021`, a resource looked up by name with no theme
    variant, reads code, so its scan is handed the library's and the demo's assemblies, and sees the presenter's
    lookup of `TextAreaThemeKey`, a key defined outside any variant; `DiffBrushes.Resolve` passes the variant and
    computes its keys, which the rule does not read.

    ⭐ **Begun 2026-12-24 on `test/two-silent-failures-are-gated`, stacked on item 63's branch**, the rules existing
    only at its pin. `SilentFailureTests` is a gate file with five guards: `BNXQ1012`'s floor and findings, and
    `BNXQ1021`'s skips, floor and findings. Six mutations in `scripts/mutate-gates.cs` each make one of them the
    first to fail, measured by `--only` runs that killed all six with the test each names: the scan pointed at
    markup-free ground, the outcome band bound by reflection and put under `x:CompileBindings="False"`, a token
    looked up with no variant, which the rule names in `Skipped` because `Default`'s dictionary defines it too, the
    scan handed no assemblies, and a key only `Dark` defines, looked up with no variant.

    ✅ **Proven 2026-12-24.** A full gate run over `262ee34`, in four worktrees at below-normal priority, gave all
    154 mutations as declared, tripping all 102 guards first, in 12 minutes. The whole suite passed, 1242 of
    1242 on Windows in `en-US` and again in `de-DE`, each log judged healthy by `catch-crash --expect auto`.
    `src/AGENTS.md` carries the rule, and `DECISIONS.md`, *BNXQ1012 and BNXQ1021 become gates*, the reasons. It
    landed as PR #75 the same day.

65. **The move to .NET 11 — the Templates session, 2026-12-24.** Templates' plan 00016, which Brian approved on
    2026-12-16, puts the family on one target, `net11.0` and never `net10.0` beside it, a repository moving once
    whatever uses its packages has, once its third-party dependencies restore and run on 11, and once its own tests,
    publish and CI pass there. Nothing in the family uses DiffView's packages, which are unpublished, and AppKit waits
    on DiffView. Brian said the same day to start it, on a branch of its own.

    ⭐ **Begun 2026-12-24 on `build/everything-on-net-11`.** Every project and the restore-after-revert fixture's
    target `net11.0`, and `global.json` asks for SDK `11.0.100`; `scripts/repo-conventions.cs` and
    `scripts/release-target.cs` are Templates' copies at `76fb919`. Both libraries drop
    `Microsoft.Extensions.Logging.Abstractions`, which .NET 11's base framework carries and a reference to which is
    NU1510, so the model's package depends on DiffPlex alone; `Serilog.Extensions.Logging` moves to `11.0.1`, which
    brings Serilog `4.4.2`. `mutate-gates` and `mutate-behaviour` read git's output as UTF-8 by name, SDK 11 handing a
    script it does not rebuild the console's own code page. `DECISIONS.md`, *DiffView moves to .NET 11*.

    ✅ **Proven on SDK `11.0.101`, 2026-12-24.** The whole suite passed, 1242 of 1242 on Windows in `en-US` and
    again in `de-DE`, each log judged healthy by `catch-crash --expect auto`, once the fixture set whose mutation edits
    `mutate-behaviour`'s header was pointed at the header without its version. The trimmed publish for `linux-x64`
    carries no warning, `repo-conventions check` finds the repository conforming, and both harnesses' `--check` apply
    every mutation of every set. A full gate run over `5f193ec`, in four worktrees at below-normal priority, gave all
    154 mutations as declared, tripping all 102 guards first, in 18 minutes. `mutate-behaviour --owed main` owed all
    40 committed sets, the pin having moved a package both test projects that hold sets resolve, and ran them over
    `2813529` in four worktrees at below-normal priority, once a quiet window another session had asked for ended: all
    914 mutations as declared, and 460 of the 464 declared tests killed by one, the other four excused by their
    `inert-at-pin` markers, in 102 minutes. It is PR #76.

66. **Templates' conventions script brings an instruction size — the Templates session, 2026-12-25.** Templates'
    plans/00017 step 1 landed after item 65 took its copy at `76fb919`, so `check --repo` found DiffView's
    `scripts/repo-conventions.cs` behind again. The new script holds what a session loads, the root `CLAUDE.md` with
    what it imports and each folder's own, to 40 KB of 1,000 bytes, and the change that brings it records the sizes
    it finds in `.github/repository.json`, which only Brian raises after. Here the root is 188,185 bytes and every
    folder is under 40. **Brian chose on 2026-12-26, through `/choices`: take it now, the root recorded at 189 KB**,
    the reason naming the plan for Templates' plans/00017 step 6, which lowers the record as it lands.

    ✅ **Taken 2026-12-26 on `build/conventions-pinning-analyzers`**, byte for byte Templates' copy at `f61e32e`,
    with `.github/repository.json` recording `"instructions": { ".": { "kb": 189, … } }`. `check` finds the
    repository conforming and lists the root at 189, recorded 189, and every folder at 6 KB or less.

67. **Transitive pinning comes off — the Templates session, 2026-12-24, and Brian, 2026-12-26.**
    `CentralPackageTransitivePinningEnabled`, on since the bootstrap commit with no reason recorded, writes each
    package a project reaches only transitively into its nuspec as a dependency of its own:
    `Bennewitz.Ninja.DiffView.Avalonia` lists DiffPlex `1.9.0`, which its project never references, and nuget.org
    keeps a version's dependencies for good. Templates' conventions, *Build properties*, say off. **Brian chose on
    2026-12-26, through `/choices`: off now**, a change of its own after item 65.

    ✅ **Turned off 2026-12-26 on `build/conventions-pinning-analyzers`.** The conventions ask first for any central
    version that overrides what another package brings, which would be lost: restored with the setting on and then
    off, the seven projects' 275 resolutions read by `dotnet list package --include-transitive` were the same both
    times. Packed, the UI package declares the model's package and the three it references, and DiffPlex no longer;
    the model's package declares DiffPlex as before. `DECISIONS.md`, *Transitive pinning comes off*, which supersedes
    plan 00025's note that the nuspec gate leaned on it. Proven with item 68, below.

68. **CodeQuality and XamlQuality `2026.4.1224` — the Inspections session, 2026-12-24.** It counts new rules
    `BNCQ3007`, `BNCQ3008`, `BNCQ1016`, `BNCQ1017` and `BNCQ1019`, on by default, `BNCQ1018`, off by default, a
    change to `BNCQ1007`, XamlQuality's `BNXQ1022`, and changes to the theme audit, and it ran the new CodeQuality
    rules but `BNCQ3008` over DiffView and found nothing. **Brian chose on 2026-12-26, through `/choices`: take it
    after item 67, every rule at its package default and `BNCQ1018` left off.** A pin move owes every rule read at
    both pins, a build kill for each new rule that can fire here, the theme audit's outputs regenerated where they
    move, and a full gate run.

    ⭐ **Moved 2026-12-26 on `build/conventions-pinning-analyzers`.** At the new pins the solution and each of the
    eleven scripts build with no diagnostic. `scripts/mutate-gates.cs` gains four build kills, `BNCQ1016` and
    `BNCQ1017` planted in the model, `BNCQ3007` in the UI assembly and `BNCQ3008` by taking away the yield
    `HeadlessSetupTests`' helper makes after its dispatch, each run alone and killed by the build with its own rule's
    id; `BNCQ1019` has nothing here that can name `System.Reactive`. Item 63's probe read every XamlQuality rule at
    both pins over one commit: all 126 readings both take are the same, and the new `BNXQ1022` inspects the library's
    1,059 dictionary entries, finds nothing, and runs nowhere here. The theme audit's references read the same at the
    new pin. `DECISIONS.md`, *CodeQuality and XamlQuality move to 2026.4.1224*.

    ⭐ **Items 66, 67 and 68 proven together on the Windows box, SDK 11.0.101, over `ef90d95`.** A full
    `mutate-gates --parallel 4`: 158 mutations as declared, 136 killed by a test, 20 by the build and 2 green by
    design, and 102 of 102 guards tripped first, in 12.4 min. `mutate-behaviour --owed main --parallel 4`, which the
    pin move owes every set: 40 sets, 914 mutations as declared, 460 of 464 declared tests killed and 4 inert at their
    pins, in 94.0 min. Both whole suites, en-US and de-DE: 1,242 of 1,242 each, judged healthy by
    `catch-crash --expect auto`.

69. **The save guard misses a write that leaves the write time alone — the Templates session, 2026-12-25.**
    `SideBySideDiffView.HasChangedOnDisk` compares a file's write time and length with what they were at load or at
    the last save. Templates measured on Windows 11, .NET `11.0.1`, that four single-byte writes through a
    `MemoryMappedFile` were each visible to another reader at once while `File.GetLastWriteTimeUtc` did not move, and
    QuailTail measured on Linux that only the first such write moves it. A tool that restores write times, or a file
    system that keeps coarse ones, can do the same, and a change of the same length is then overwritten by a save
    without a word. **Brian chose on 2026-12-26, through `/choices`: fix it** — a hash of the file's bytes kept at
    load and at each save and compared before a save, tested portably by a write of the same length whose write time
    is put back — as a change of its own after items 66 to 68.

    ⭐ **Fixed 2026-12-27 on `fix/save-guard-hash`.** The stamp is the write time, the length and a SHA-256 of the
    bytes, and the guard refuses a save when any of the three moved; bytes that cannot be read leave the write time and
    the length to decide, as before. `SaveTests.A_write_that_keeps_the_length_and_the_write_time_is_still_seen` writes
    as many bytes, puts the write time back and asserts both premises: against the old guard it failed, the save
    answering `Saved` over the other write, and it passes with the hash. The new set
    `tests/DiffView.Avalonia.Tests/Mutations/save-guard.json` proves all seven of `SaveTests`: 8 mutations as declared,
    7 of 7 killed. Over the change, on the Windows box: `mutate-behaviour --owed` against item 68's head, the five
    sets it owes, 104 mutations as declared and 69 of 69 declared tests killed, in 16.1 min; a full
    `mutate-gates --parallel 4`, 158 as declared and 102 of 102 guards tripped first, in 11.3 min; and both whole
    suites, en-US and de-DE, 1,243 of 1,243 each. `DECISIONS.md`, *A save's guard compares the file's bytes*.

70. **The consolidation is made ready — Brian, 2026-12-26, through `/choices`.** Plan 00034 is done by one real
    consolidation across his machines, the baseline distributed. The tool he would review in was published from
    `16f06c1` in October, the corpus was gathered on 2026-11-10, and the last review closed with a reboot before
    anything was saved. After items 66 to 69, AgentBaseline is published again from `main` and each reachable
    machine's file gathered again with its checksum; the review starts only on his word, and nothing is written to
    any machine until he approves the exact text.

71. **DiffView takes the family's conventions — the DiffView session, 2026-12-30, and Brian.** The two libraries and
    the files that govern them are brought up to what the family's repositories and the packages DiffView consumes
    ask: Templates, Inspections, AutoVersioning, AssemblyQuality, CodeQuality and XamlQuality, each read at its head
    and at DiffView's pin. **Brian approved plan 00042 on 2026-12-30**, with six choices of his that day: `pack`
    required once green on `main`, `BNXQ1022` and `BNAQ1010` as gates, the tool pinned in a manifest held by a test,
    `BNCQ1002` naming DiffPlex, and the macOS re-run.

    ⭐ **Done on `claude/family-conventions-037e6d`.** CI packs the solution on every push and checks what it packed;
    the release builds once under one `-p:BuildTimestamp`; a macOS job GitHub found no machine for runs again once;
    `theme-audit` is pinned in the root `dotnet-tools.json` at XamlQuality's version; `BNCQ1002` names DiffPlex; the
    three assembly gates refuse a scan that skipped part of its subject; and `BNXQ1022` and `BNAQ1010` run as gates,
    the second in `ConfinementTests`, which reads the library and the demo once, in 10.4 s. `FamilyConventionTests`
    holds the workflows, the pin and the native symbols below, proven by the set
    `tests/DiffView.Avalonia.Tests/Mutations/family-conventions.json`: 31 mutations as declared, its two green ones
    green. `scripts/mutate-gates.cs` carries 178 mutations, twenty of them new, each run alone and as declared; a full
    run over the branch's head in four worktrees, 43.4 min while another session's runs shared the box, gave all 178 as
    declared and all 120 guards tripped first. `mutate-behaviour --owed main --parallel 4` ran the six sets the branch
    owes, 67 mutations as declared and their 14 declared tests each killed, in 36.4 min; and the whole suite passed in
    `en-US` and in `de-DE`, 1252 each, both judged `healthy` by `catch-crash --expect auto`. `DECISIONS.md`, from *CI packs on every push, and `pack` is required once
    `main` has reported it* to *The apps' start and exit lines wait for the logging plan*. The second change, decision
    2, put `pack` into `requiredChecks` on `claude/require-pack`, after PR #79's runs of `main` had reported it green,
    and Brian ran `repo-conventions apply` from that branch with his own login before it merged.

    ⭐ **And a build leaves the native libraries' debug symbols in the NuGet cache, but for Skia's in a Debug build of
    the demo** — drift from the plan, taken into its pull request by Brian on 2026-12-30. The root
    `Directory.Build.targets` carries Templates' text, JanusMael/Bennewitz.Ninja.Templates#166's, taken from its branch
    before it merged and merged unchanged, and the demo's project names SkiaSharp in `KeepNativeSymbols` for Debug. A
    clean Debug build's outputs went from 2347.9 MB to 1213.8 MB, the demo's alone keeping a `.pdb`, Skia's for
    `win-x64`, 80.1 MB; the demo's Release publishes keep none, and a Debug `win-x64` publish Skia's alone; and the demo
    and AgentBaseline each started from a build of the first version, #165's, and wrote their start and window lines,
    the switch giving the demo's output back one file of those it held before. Two tests of `FamilyConventionTests` hold it,
    one reading the test assembly's `.deps.json` and one asking MSBuild what the demo would copy, as if on `win-x64`, by
    ten mutations of the set, one of them green, each run alone and as declared. `DECISIONS.md`, *A build leaves the
    native libraries' debug symbols in the NuGet cache, but for Skia's in a Debug build of the demo*.

72. **The apps' start and exit lines move with the logging plan — Brian, 2026-12-30.** Templates' *Log lines* has the
    shared entry point write `[App.Start]` and `[App.Exit]`, and an app write neither. The demo and AgentBaseline each
    write both by hand, with `app=` unquoted, the build's stamp for the version, and no line on SIGTERM. AppServices
    `2026.4.1210`'s `AppMain.RunDesktop` writes `[App.Exit] signal=SIGTERM`. **Brian chose to take it up near term,
    with the logging move plan 00032 parked, and in that plan to revisit "no exit line on SIGTERM": he would prefer to
    log on SIGTERM where it can be done.** Plan 00042 left it out. `DECISIONS.md`, *The apps' start and exit lines wait
    for the logging plan*.

73. **Seventeen facts in DiffView's rows have their entries in Inspections, and wait to be pointed at them — plan
    00041 step 5, 2026-12-30.** The
    plan's decisions 4 and 5 send what AvaloniaEdit, Avalonia and .NET do, which DiffView's rows rest on, to
    Inspections through Templates' session, and keep each sentence in its row until its entry lands. The message went
    to that session on 2026-12-30: the six AvaloniaEdit facts of the plan's §5, at Avalonia.AvaloniaEdit `12.0.0`, and
    the nine Avalonia facts beside them, at Avalonia `12.1.3`, for `docs/avalonia-gotchas.md`; and decision 5's two
    .NET traps, an await of a finished task continuing where it is and a property named as a type shadowing it in a
    pattern as **CS0150**, at SDK `11.0.100`, for `docs/exception-resilience.md`. Each went with the row that keeps it,
    in the folder files plan 00041 wrote, and the test that shows it. As each entry lands, Templates' session names its
    heading, and a change of DiffView's own replaces the sentence in its row with a pointer to the entry, which is how
    the template's *Keep no copy here* is met (Brian's choice of 2026-12-30).

    **Templates' session answered the same day.** Two were in Inspections' `docs/avalonia-gotchas.md` already, so their
    rows can point at them now: a headless test's continuation on the session's thread, as *A headless test that
    blocks on `HeadlessUnitTestSession.Dispatch` can hang the run, depending on test order*, and an id derived from
    `Name`, as *Taking an `AutomationId` away changes nothing where the control has a `Name`*, to which it asked
    Inspections to add DiffView's reading of the attached property first. The other fifteen went to Inspections'
    session, each measured again there without DiffView's code on Avalonia `12.1.3` and `12.2.2`, TextMate's read and
    not measured: the control theme's setter as an addition to *A local value OUTRANKS every Style setter*, the weak
    event manager with the runaway drag, the caret fact as two entries. **All fifteen landed on 2026-12-31**, in
    JanusMael/Bennewitz.Ninja.Inspections#243, `038928b` on its `main`, measured there on Avalonia `12.1.6` and
    `12.2.2` with AvaloniaEdit `12.0.0`, on Windows and Linux, each under the heading below. A row points at its
    heading and never at a line: the gotchas are about to be divided into files, and a heading keeps its words when
    they are. Templates' session
    also found two that DiffView meets nowhere today, `TextEditor`'s scroll methods with empty bodies at `12.0.0`, none
    of which `src` calls, and a `TextArea` that throws when its theme was replaced at run time, and sent both, which
    landed as *Up to AvaloniaEdit 12.0.0, ten of `TextEditor`'s scroll methods do nothing, and `ScrollTo` never scrolls
    right*, DiffView's one `ScrollTo` asking for column 1, and *After a theme switch at run time, an `AvaloniaEdit`
    editor shown again throws "already has a visual parent"*. And the
    lesson on Avalonia's build telemetry is in the gotchas, as *Avalonia's build starts a telemetry process that can
    outlive the build and hold its folder*, which `scripts/AGENTS.md`'s row on `AVALONIA_TELEMETRY_OPTOUT` can point at:
    its caveat, which DiffView's row lacks, is that the variable is ignored where every Avalonia licence on the machine
    is one that requires telemetry.

    The headings, by the row that keeps each fact. In `docs/avalonia-gotchas.md`:
    - `src/DiffView.Avalonia/Presenter/AGENTS.md`:
      - `DiffTextView` and `DiffTextArea`: *A drag in an `AvaloniaEdit` editor not much taller than its line ends the
        process with a stack overflow*, and *A `TextArea` over a `TextView` of your own hands its stacked input
        handlers no keys, so a completion list ignores the arrows*;
      - `DiffPanePresenter.OnApplyTemplate`: *`TextEditor` installs its search panel again with every template, and
        has none before the first*;
      - *Height priming*: *An `AvaloniaEdit` line keeps the height it was last built with, so the scroll range stays
        wrong after it shrinks out of view*, and *The first `LayoutUpdated` comes before `Loaded`, inside `Show()`*;
      - `DiffPanePresenter.NormaliseCaretColumn`, with AgentBaseline's `ReviewWindow.FollowCaret`: *Reading the
        `AvaloniaEdit` caret's `Position` or `VisualColumn` can move the caret, and raise `PositionChanged` again*;
      - the presenter's constructor: *A `TextEditor` subclass that overrides the default of `IsReadOnly` reads as
        read-only and takes typing*;
      - *Theming*: *A local value OUTRANKS every Style setter — a styled property must not also be set as an
        attribute*, whose cause now covers a control theme.
    - `src/DiffView.Avalonia/AGENTS.md`:
      - *The composite*, the folds: *`TextView.CollapseLines` hides nothing by itself, and the layout throws once the
        lines come into view*;
      - *Padding geometry*: *`InvalidateVisual()` inside `Render` throws "Visual was invalidated during the render
        pass"*;
      - *The composite*, the geometry: *A `StreamGeometry` can't be read back, so a test asks it for a point*.
    - `tests/AGENTS.md`, *Tests*: *A headless test that blocks on `HeadlessUnitTestSession.Dispatch` can hang the run,
      depending on test order*.
    - `tests/DiffView.Avalonia.Tests/AGENTS.md`, *Tests*:
      - the frame that cannot show an invalidation: *An `AvaloniaEdit` margin repaints whenever the text view
        measures, so a frame can't show that its own invalidation ran*;
      - the id read off the attached property: *Taking an `AutomationId` away changes nothing where the control has a
        `Name`*, whose fix now has DiffView's way of telling the two apart;
      - `ScrollTripwire` and `CaretTripwire`: the drag's entry, under *In a test*;
      - TextMate's lines: *A line TextMate has not tokenised yet is drawn plain, and now and then stays plain*.

    In `docs/exception-resilience.md`:
    - `tests/DiffView.Avalonia.Tests/AGENTS.md`, *Tests*, the build held on a gate: *An async method can finish before
      the call that started it returns, so a field set from that call stays set for good*;
    - `src/DiffView.Avalonia/Presenter/AGENTS.md`, the context-menu row: *A member with a type's name takes the type's
      place in some patterns, and a `const` does it in silence*.

    Inspections measured three things beside them that the rows may want: a drag runs away below the line's height
    and 10 px, or 5 on the first line, a line's height being its font's, 18.51 on Windows and 16.2 on Linux; without
    the two key handlers, an arrow key closes the completion window; and TextMate's lines stayed plain for good in one
    run of eight on Linux, the process held to one busy core, until a `Redraw()`.

74. **Three rows say what Templates' session measured otherwise — its answer to plan 00041 step 5, 2026-12-30.** Each
    is a rule's reason rather than a lesson, so plan 00041 moved it word for word, and correcting it is a change of its
    own. **Brian's choice of 2026-12-31, through `/choices`: after plan 00041 merges, its session makes it**, on a
    branch of its own from `main`, measuring each claim here before any word changes, then correcting the rule and any
    test or mutation that leans on it, proven and merged the usual way.
    - **`Window.CaptureRenderedFrame` does not draw what nobody invalidated.** A control whose brush changed with no
      invalidation kept its old colour in the next frame, and its `Render` was not called. The selection arrow's
      clearing test passes for another reason: `DiffMargin` derives from `AbstractMargin`, which invalidates itself on
      every `VisualLinesChanged`, and clearing a selection makes the text view redraw its lines. The rule, assert the
      notice and not the pixels, stands for a margin rather than for every decorator. The sentence is in
      `tests/DiffView.Avalonia.Tests/AGENTS.md`, `DiffLineNumberMargin.cs`, `CopySelectionTests.cs` and `DECISIONS.md`.
      Inspections' entry for it, under item 73, gives the cause as measured.
    - **A plain `is ChangeMarkerMargin` compiles inside `DiffPanePresenter`**, as do `is ChangeMarkerMargin m` and
      `is ChangeMarkerMargin { }`; what fails with **CS0150** is `is not`, `or`, a switch arm and a `case` label.
      `src/DiffView.Avalonia/Presenter/AGENTS.md`, the context-menu row.
    - **One `Redraw()` is enough after a collapse**: at AvaloniaEdit `12.0.0` it ends in `InvalidateMeasure()` itself,
      and alone it moved `ExtentHeight` by the whole collapse. `src/DiffView.Avalonia/Presenter/AGENTS.md`, the row
      *A collapse leaves the extent stale*.

    Each is that session's measurement and not yet DiffView's; the change that corrects a row measures it here first.

    ⭐ **Corrected 2026-12-31 on `fix/item-74-three-rows-measured`**, each claim measured here first and each
    agreeing with Templates' session: a capture draws only what was invalidated, and the arrow's test passes
    because a margin repaints on every `VisualLinesChanged`; the property takes the type's place only where a
    pattern is the type's name alone, `and` and a parenthesised name among those forms; and a `Redraw()` alone, or
    an `InvalidateMeasure()` alone, moves the extent by the whole collapse. The two rows in
    `src/DiffView.Avalonia/Presenter/AGENTS.md`, the bullet in `tests/DiffView.Avalonia.Tests/AGENTS.md`, and the
    comments in `DiffLineNumberMargin.cs`, `CopySelectionTests.cs`, `DiffPanePresenter.cs` and
    `FoldingSpikeTests.cs` say what was measured, and no code changed. `DECISIONS.md`, *Three rows said what
    Templates measured otherwise*, has the numbers. Over the change, on the Windows box: both harnesses' `--check`,
    the whole suite 1260 in `en-US` and in `de-DE`, each judged healthy, and `mutate-behaviour --owed origin/main
    --parallel 4`, the seven sets owed by a comment in a file their mutations edit, 100 mutations as declared and 57
    of 57 declared tests killed, in 34.0 min. No full gate run: no gate file, pin or gated code changed.

75. **CodeQuality and XamlQuality move to `2026.4.1230` — Brian, 2026-12-31, through `/choices`.** Both packages move
    together to the release the Inspections session announced, the `theme-audit` tool with them. CodeQuality's five new
    rules, `BNCQ1020` and `BNCQ3009` to `BNCQ3012`, each have a build kill wherever they can fire here, and
    XamlQuality's one, `BNXQ1023`, a tooltip placed above or below its control with no `ToolTip.VerticalOffset`, which
    runs only where a test calls it, becomes a gate with a positive control, Inspections having found nothing in the
    family's markup for it to read.

    ⭐ **Done on `claude/quality-pins-1230`.** At the new pins the solution rebuilds with nothing reused, and each of
    the fifteen scripts builds, with no diagnostic: none of the five rules reports anything here, and `BNCQ1020` and
    `BNCQ3011`, which find tests that pass whatever they assert, turned none red. The probe read every XamlQuality rule
    over six scans of one commit at both pins: all 132 readings both take are word for word the same, and `BNXQ1023`
    inspects nothing, no tooltip in the repository's markup being placed. `TooltipCoverageTests` runs it over `src`,
    its count of placed tooltips pinned at none behind a floor of the scan's fifteen markup files, and a second test
    hands it markup of its own, which it must read three placements of and find one in. `scripts/mutate-gates.cs`
    carries 188 mutations and derives 126 guards, ten mutations and six guards of them new, each mutation run alone
    and as declared: six that make each of the gate's new guards the first to fail, and four build kills, `BNCQ3009`
    and `BNCQ3010` in the UI assembly, `BNCQ3011` in the test project and `BNCQ3012` in the demo's window; `BNCQ1020`
    reads assertion libraries no project here references, and has none. `DECISIONS.md`, *CodeQuality and XamlQuality
    move to 2026.4.1230*.

    Over the change, on the Windows box, SDK `11.0.101`, every run at below-normal priority:
    - **`mutate-gates --parallel 4`**: 188 as declared, 161 killed by the test each names, 25 by the build and 2 green
      by design, and all 126 guards tripped first, over the branch in 22.8 min, and again with PRs #82, #81 and #83
      merged in, #83 having changed `HeadlessTestApp.cs` and `HeadlessSetupTests.cs`, in 19.4 min.
    - **`mutate-behaviour --owed main --parallel 4`**, every set owed by the moved pins: 44 sets, 967 mutations as
      declared and 484 of 488 declared tests killed, the other four marked inert at their pin. Over the branch 35 came
      out as declared, in 683.8 min while other sessions' runs loaded the box, and nine did not: in eight a shard's
      clean baseline was killed at the harness's ten-minute bound or came back red, `interaction-log.json`'s on item
      77's flake, and a shard whose baseline fails mutates nothing; in `section-walk.json` one mutation's test host
      aborted and the green control came back red. The nine ran again alone with PRs #82 and #81 merged in, which changed comments and
      documents only, and all were as declared, in 38.9 min. The run also found that the mutation in
      `family-conventions.json` moving the `theme-audit` tool without the library still named the old pin, which
      setup refused; it moves the 1230 pin now. With PR #83 merged in, `--owed` owed `headless-setup.json` alone, 7 of
      7 as declared.
    - **The whole suite**: 1262 in `en-US` and in `de-DE` over the branch, and 1264 in each with PR #83 merged in, each
      judged healthy by `catch-crash --expect auto`.

76. **AgentBaseline takes an agent's proposal for the operator to approve or reject — Brian, 2026-12-31.** He asked
    for a way to start AgentBaseline from the command line so that an agent *proposes* changes to `CLAUDE.md`,
    `AGENTS.md` and files like them, and the tool shows each change to the person, who approves or rejects it. He
    expects it to be close to the review the operator drives today, and to work alongside it. **It is planned when
    AgentBaseline work resumes after the stack shrinks, and may be built then.** Its plan has three things to settle.
    First, a save never writes over a file the corpus read (§10, `BaselineOutput.Write`), but this mode exists to write
    the approved text to the live file, with a backup beside it first, so the plan needs a deliberate exception to that
    rule. Second, the agent needs a machine-readable outcome for each section: taken, left or edited. Third, the mode is
    the approval of exact text that Brian's global `CLAUDE.md` asks for before an instruction file changes.

77. **The find-bar test loses its click on Next on a loaded box — plan 00041's proofs, 2026-12-31, and Brian's choice
    that day, through `/choices`, of a session of its own once plan 00041 had merged.**
    `InteractionLogTests.The_find_bars_acts_are_written_and_its_query_only_as_its_length` went red twice in the baseline
    of `interaction-log.json` while `mutate-behaviour --owed origin/main --parallel 4` loaded the box, finding its lines
    in another order at index 6, and passed with the set alone.

    ⭐ **Mended on `claude/musing-goldwasser-3f3027`, the cause found and proven first.** Under load, the Match case
    toggle's tooltip opened on the real clock between two clicks and lay over the Next button, in the overlay headless
    draws popups in, so the press meant for Next hit the tip: reproduced under a CPU burner before anything changed, the
    first run of each of three loops failing at index 6 with `source=keyboard` for `source=button`, and made to happen
    on demand by a probe that paused past the 400 ms show delay. Both headless test applications now add
    `HeadlessToolTips.Off()` to their styles, which turns the inherited `ToolTip.ServiceEnabled` off in every window, and
    `HeadlessSetupTests.A_pointer_resting_on_a_control_opens_no_tooltip_in_a_test_window` holds it in both assemblies,
    proven by two mutations of `headless-setup.json`. No library code changed, and no assertion or sleep was added to the
    test. `tests/AGENTS.md`, the rule and its bullet; `DECISIONS.md`, *A test window opens no tooltip*. The lesson went
    to Templates' session on 2027-01-01 and from it to Inspections, whose Avalonia gotchas hold it as *In a headless
    test a tooltip opens on the real clock, and takes the next click*, which `tests/AGENTS.md` points at; Inspections
    measured that a test moving the pointer before each press loses no click, and made it CodeQuality's `BNCQ3013`, off
    by default, in `2027.1.101`.

    Over the change, on the Windows box, SDK `11.0.101`, every run at below-normal priority, Brian's choice, while his
    own work and other sessions' builds held most of it, below-normal measured at about one core of sixteen:
    - **The test under the load that failed it**, three loops beside a burner of 48 threads: 15 of 15 passed, where the
      same load had failed the first run of each loop before the change.
    - **`mutate-behaviour`**: `--owed main` owed `headless-setup.json` alone, 7 of 7 as declared and 5 of 5 declared
      tests killed, in 36.3 min in two worktrees; `interaction-log.json` in two worktrees, 50 of 51 as declared and 25 of
      25 declared tests killed, in 228.4 min. The 51st, *the banner's Force alignment is written under another name*,
      a log name's string edited, came back `aborted`, which is how a test run killed at the harness's ten-minute bound
      reads, the harness keeping no output of it; alone afterwards it was as declared, in 10.7 min.
    - **`mutate-gates --parallel 4`**, owed by the change to `HeadlessTestApp.cs` and `HeadlessSetupTests.cs`: 177 of
      178 as declared, 154 killed by the test each names, 21 by the build and 2 green by design, in 316.8 min. The
      178th, *BNAQ1003 is handed nothing to read*, failed its build with no error line, `0 Error(s)`, so it never reached
      its gate and `AssemblyQualityTests.cs:207` went untripped; alone afterwards it was killed by
      `The_model_layer_binds_against_no_ui_framework`, tripping that guard first, in 3.5 min. Between them all 178 are
      as declared and all 120 guards tripped first.
    - **The whole suite**, 1262 in `en-US` and 1262 in `de-DE`, 1261 passing in each. The one failure, both times, was
      `RestoreAfterRevertTests.After_a_mutation_that_moved_a_pin_the_next_build_restores_against_the_pin_again`, its
      nested harness killed at the test's ten-minute bound after three of its three mutations came back `ok` in
      `en-US` and two of three in `de-DE`, and `catch-crash --check --expect auto` judged each run not healthy, as a
      `Failed!` summary is. Alone afterwards it was killed at the same bound, two of three `ok`, in 10.5 min. It takes
      most of a minute on a quiet box, no file it, its fixture or the harness reads changed here, and CI's legs run it.
      Its nested run prints `at fatal: Needed a single revision` at setup, and would from `main`, neither the test nor
      the harness having changed: the copy it makes a repository has no commit for `git rev-parse HEAD` to name.

Items 3 and 10 are Brian's own, item 3 kept on hold by his choices of 2026-11-10, which also closed item 9 and settled
item 26 on layout F; item 16 is shelved, item 27 landed as PR #47 on 2026-11-09, item 23 is Inspections' to start now
that item 27's results have reached it, items 30, 32 and 33 landed as PRs #48, #49 and #50 on 2026-11-10 and items 31
and 34 as PRs #51 and #52 the same day, items 35 and 37 landed as PR #53 on 2026-11-11 and item 38 as PR #54 the
same day, items 39, 26 and 40 landed as PRs #55, #56 and #57 on 2026-11-12, item 36 landed as PR #58 on
2026-11-16 and item 46 as PR #59 the same day, item 48 landed as PR #60 on 2026-11-23, item 41 as PR #61 on
2026-11-24, item 50 as PR #62 on 2026-11-26 and item 49, plan 00037, as PR #63 on 2026-12-11. Items 42, 43 and 47
closed with plan 00039, DiffView's `repo-conventions` sync, which Brian put after that merge on 2026-12-03 and which
landed as PR #64 on 2026-12-15. **The queue, as his answers of 2026-12-14 and 2026-12-15 leave it, each a change of
its own:** items 52, 53, 44 and 55 in that order, each built on a branch of its own cut from the one before, with the
move to Avalonia `12.1.3` on one more ahead of item 44; then item 45's plan. On 2026-12-16 he said to push those five
branches in turn, each merged once its checks were green, and put three changes after plan 00040, each its own: item
62's two small mends, item 61 and item 51. On 2026-12-21 he lifted the pause he had put on the work on 2026-12-16, and
said to push the four local branches after the five, in turn, each merged once green — plan 00040's, item 62's, item
61's and item 51's — and put item 63's pin after them, and on 2026-12-23 item 64 after that, which landed as PR #75 on 2026-12-24 and
emptied that queue. Item 65 came the same day from the Templates session, and Brian said to start it; it landed as
PR #76 on 2026-12-25. Items 66 to 69 came from the Templates and Inspections sessions between 2026-12-24 and
2026-12-25, and on 2026-12-26, through `/choices`, Brian put 66, 67 and 68 on one branch in that order, then 69, then
item 70, which readies the consolidation. Items 71 and 72 came from plan 00042 on 2026-12-30, 71 its own work and 72
the part of it Brian put with the logging plan. CodeQuality `2026.4.1212`, which plan
00039 left unread, went in on item 52's branch as a commit of its own, item 52 owing a full gate run for its change to
the window's markup.
Items 51 and 52 came from plan 00037's pass through the tool, 51 left for later on 2026-12-03; item 53 came from
PR #63's German leg, item 54 from QuailTail's measurements of 2026-12-11, for the change that next touches
`AGENTS.md` §9, which it went with on plan 00041's branch, and item 55 from PR #64's first CI run; items 73 and 74 came
from plan 00041's step 5 and Templates' answer to it; item 75 from Brian's `/choices` of 2026-12-31, on the release
the Inspections session announced, and item 76 from his asking the same day for an agent's proposals to be reviewed
in AgentBaseline; and item 77 from the find-bar test's flake in plan 00041's proofs. Items 56
and 57 are two defects of the library's own that item
52's tests found, each fixed on its branch in a commit of its own ahead of it; item 58 is a third, which pictures of
item 53's bar showed, fixed the same way on that branch. Items 59 and 60 are two more, which a trial of Avalonia
`12.1.3` on Linux turned up, fixed together on that branch too, and item 61 was found beside them. **Every other open
item was
scheduled by Brian on 2026-10-30**: item 24 conforms on its branch, `apply` and the new required check left to Brian, and item
14 follows it; items 19, 20 and 21 are done together on `chore/the-small-items`, stacked on it, with item
19's attended run at 200% made on 2026-11-06; and item 23's brief went to the Inspections repository. Item 25 came the
same day from Brian's preference rather than from a measurement, and is done on `feat/the-map-docks-left`,
stacked on item 14's branch, its full gate run made. Item 26 came on 2026-11-01 from his review of item 25's
frames, and item 27 the same day, from the two things item 25's gate run did by hand. Item 13
closed on 2026-10-30, read off a run's log rather than a date; item 22 closed on 2026-10-22, on Brian's
decision of that day; items 17 and 18 closed on 2026-10-13, and items 5, 6, 12 and 15 were already
closed. ⚠ XamlQuality is `Bennewitz.Ninja.Inspections` since its rename, with AssemblyQuality and
CodeQuality merged into it and archived (verified 2026-10-29), and no package id moved with them
(2026-10-30), so items 14 and 23 name the repository by its old name and the packages by their own. ⚠
The list was empty twice inside 2026-10-13 and has refilled seven times since from a measurement rather
than from a decision — its own attended run, then item 20 a day later, then item 21 from a peer's
release, then item 22 from reading the corpus at plan 00034 step 6, then item 23 from reading a peer's
runner of the same idea, then item 24 from a peer's report — so read an empty list as a state and never
as a finish.

### Running it

**CI is the other judge, and it has disagreed with this machine before.** Three defects were green
here for twenty-three plans; two of the three are invisible from a developer checkout by
construction. A local green is evidence about one machine — `catch-crash` judges a run, and CI
judges the claim.

**`scripts/run-demo.sh` (and `run-demo.ps1`) is the by-hand path.** `--edit left|right|both` starts
a side editable so a run no longer opens with a menu drive, `--unified` opens the inline view and
`--viewer` the read-only viewer, and `AGENTS.md` §9 is how to capture and drive the running window
from a session here.

**`scripts/catch-crash.sh` judges a test run.** `--check <log>` reads a captured one; with no
argument it re-runs the suite until it catches an abort and keeps that log. It exists because a
host that dies mid-run prints `Failed!` with `failed: 0` and a short total, which any grep reads
as success. **`--expect auto`**, which CI and the release give it after each run of the suite, makes a short
total a failure too, a run that says `Passed!` among them: it reads the suite's size from
`dotnet test --list-tests` against the current build, so no number is written here — a written one
is wrong in both directions the moment a test is added.

**`scripts/mutate-gates.sh` proves the static-analysis gates able to fail.** A full run took **27.8
minutes** on the Windows box, measured on 2026-10-19 where this had said about five. `--parallel 4` took
**8.8** on a quiet box on 2026-11-06, and has taken **35.6** on a busy one, in four worktrees holding
whatever is in this checkout, which stays free to edit while it runs. A full run is owed after any change
to a gate file, a gated subject or a pin, and CI runs its `--guards` half and its `--check`, which proves every
mutation still applies in under a minute on a quiet box. `AGENTS.md` §5 records what it refuses to do and why.

The theme audit regenerates after a ClaudeForge pin bump or a change under
`src/DiffView.Avalonia/Themes`, in this order:

```bash
theme-audit compat
```

```bash
theme-audit report
```

The tool is `Bennewitz.Ninja.XamlQuality.ThemeAudit` (`dotnet tool install --global
Bennewitz.Ninja.XamlQuality.ThemeAudit`); it was `src/ThemeAudit` in this repository until the
analysis moved to Bennewitz.Ninja.XamlQuality. The reviewed key tables it generates from stay
here, in `mappings/`.

## History — plan by plan

Written as each plan closed, newest first, and left as written except where a later plan falsified a
sentence outright. What is true *now* is in *Resume* above; this is the record of how it got there.

**[Plan 00013](plans/00013-folding-unchanged-rows.md) is complete** — all five phases — on `main`.
Unchanged rows now fold behind a placeholder, with a configurable number of rows kept around every
change — `UnchangedContextRows`, where `null` folds nothing, `0` hides every matching row and `n`
keeps `n`, which is Beyond Compare's *Show All*, *Show Differences* and *Show Context* in one
property. Both views, off by default. The panes stay row-aligned because a fold is a **row** range
projected onto each side's lines, never read off a document, and because a row is foldable only if
collapsing its lines removes that row's height and nothing else. A click on a placeholder gives its
run back, and so does walking a find match into one — chosen over excluding folded matches,
because a count that changes when you fold describes the view rather than the file. *Navigation*
needed nothing and never did: a fold only covers unchanged rows and a change block has none.

**The load-bearing change is not the folding.** The connector gutter and the overview map were fed
`row × lineHeight`, an equation only accidentally true, and a fold is the first thing in this
library to break it; `RowProjection` is now the one place a row becomes a pixel. Phase 1 shipped it
as the identity, changing no behaviour, which is why the other 549 tests staying green *is* that
phase's evidence.

**Driven by hand on 2026-09-11**, which found three things no headless frame could: `--edit` was
missing from the demo's flag summary; the pane's context menu **fits** at real size, so the
overflow its snapshot shows is the 600 px capture window rather than the app and the question of
reorganising it answers itself as *no*; and the menu's *"Show the rows hidden here"* acted on the
caret while saying "here", now the run under the pointer as plan 00010's rule has it. The capture
recipe in `AGENTS.md` §9 was wrong and is rewritten: `import` does not work on this box at all and
`ffmpeg`'s `x11grab` does, against the client's own window rather than the root, which under
XWayland holds nothing.

**[Plan 00012](plans/00012-context-menus-beyond-the-pane.md) is complete** — all five phases — and
`main` carries it: `feat/menus-beyond-the-pane` fast-forwarded in on 2026-09-11 as
`feat/in-pane-editing` did before it, and the repository still holds no merge commit. A right-click
anywhere the control draws now opens a
menu about what is under the pointer: the two gutters, the connector column, the overview map and
the headers, through the two extensibility shapes plan 00010 built. **No left-click changed** —
neither the connector's jump nor the map's scroll — and off every polygon the connector opens
nothing, because the empty column is the splitter. The header carries its own context type, a side
and its file with no line at all; both types go through the one menu implementation, so the contexts
differ and the menu's behaviour cannot. `GoToChange` and `SelectBlock` arrive in the key map
unbound. The icon column 00010 reserved is filled from the vocabulary already on screen — the
gutter's arrow and the marker margin's `+` `−` `≠`, on the theme's foreground. *Plan 00012 phases*
and *verification* below carry the detail, and *Decisions* the three arguments worth keeping.

**The folding spike has run, and its verdict is split.** Beyond Compare's *Show Differences* and
*Show Context* — hiding rows that match — are feasible: a fold taken symmetrically over unchanged
aligned rows keeps both panes aligned, and `TextView.CollapseLines` needs none of AvaloniaEdit's
folding stack, whose margin and index-0 generator would each collide with what the panes already
install. *Show Same* is not that in mirror image: a change block that is lines on one side is
padding on the other, and padding has no line to collapse, so hiding what differs would need
`PaddingSpec` to become a function of what is folded. The cost is elsewhere anyway — the connector
gutter and the overview map are fed `row × lineHeight`, and a fold is the first thing in this
library to break that equation, so a folding plan is mostly a plan about one row-to-pixel
projection. *Folding spike* below and *Decisions* carry it. **Plan 00013 answered that question**:
all three modes, as the one `UnchangedContextRows` property.

**Every phase of [plan 00001](plans/00001-side-by-side-diff-control.md) is complete**, Phase 11 —
the optional inline view — included. The library ships two controls over one model.

`SideBySideDiffView` compares two `PaneSource`s: two `DiffPanePresenter`s over the sources' own
documents, with rendered padding holding the rows level, row and word-level highlights,
line-number and change-marker gutters, headers, a banner for what failed or was skipped, a status
strip, a connector gutter between the panes and a minimap beside them, vertical scrolling coupled
1:1, change navigation on F7 / Shift+F7 with F6 switching panes, and a tooltip on every gutter.
Above the panes sits the find bar: the query box, the Match case / Whole word / Regex / Changed
rows only toggles, the L / R / Both scope, the match count, previous / next / close, and an inline
line for a bad pattern or a truncated result. Matches are highlighted in both panes above the row
fills and below the selection, the current one in its own brush, with ticks down the minimap and
the count and scope in the strip; Ctrl+F opens the bar with the query pre-filled from the
selection, F3 and Enter walk the matches, Escape closes it and hands focus back. Each pane also
colours its text from a TextMate grammar chosen by the side's file extension, with the theme
following the variant, under everything the diff draws; an extension no grammar claims is plain
text and not a failure, and a grammar that will not install turns itself off and leaves the
control `Degraded` with the language named. Whitespace glyphs, line-ending glyphs, the tab width
and the pane font are the view options, each pushed to both panes and none of them touching a
row's height; the focused pane is accented under its header; each pane copies its own selection
while read-only holds against typing and pasting; and every decorator announces itself. A
right-click in either pane — or Shift+F10, which resolves to the caret — opens a context menu of
copy, navigate, find, save and revert, whose entries a host amends or replaces and whose
accelerators are read from the key map rather than typed in. **So does a right-click on either
gutter, on the connector column, on the map and on a header**, each menu about what that surface
is about: a line, the block a polygon draws, the row under the pointer, the side and its file. No
left-click changed. The entries that have a mark in the gutter's vocabulary carry it — the copy
arrow, and `+` `−` `≠` for the change's kind — on the theme's foreground.

`InlineDiffView` is the same model, builder, renderers, margins, find engine and state machine on
**one** pane, over a document it composes from both sides in `diff -u` order: context rows once,
then every removal of a change block before every addition. It is read-only, because half its
lines belong to one file and half to the other, and it is the only document in the library that a
build replaces. A modified pair keeps its kind on both halves, so the word-level highlights
survive the unified reading; the gutter carries a number column per side, a context line filling
both; the find bar loses its scope group and searches the two sides, dropping only the matches the
view does not show; and there is no minimap, no connector gutter and no F6. The demo hosts both,
switched by View → Unified (inline) view or the `--unified` flag, and only the one on screen holds
the sources.

Builds run latest-wins on a worker over text captured on the UI thread, and so do searches, over
`TextDocument` snapshots with the line table copied on the UI thread; the control is always in one
`DiffViewState`; every user-visible string goes through `DiffViewStrings` and every log line
through `DiffViewLog`, which never carries document text — not the query either, only its length,
and it names the unified pane `unified`, which is neither side.

What is left is not code: **Windows and macOS demo runs are still owed** from Phase 10. The
Linux run is no longer owed — the demo is an XWayland client and its window **can** be captured
from a session here, by window id rather than from the root; `AGENTS.md` §9 carries the recipe and
the mistake it corrects. The app can also be **driven** here: `xdotool` and `wmctrl` are installed,
clicks reach menu items and keys reach a focused pane, which is how plan 00009's rebind was judged
by hand. The demo had no flag for making a side editable when this was written, so in-pane editing
and the copy arrows were switched on through the View menu; `--edit left|right|both` landed with
plan 00013's follow-ups. All three ClaudeForge
contributions (PR #37, #38 and #44) are merged and the ClaudeForge pin follows (see *Upstreamed to
ClaudeForge*).

**[Plan 00003](plans/00003-in-pane-editing.md) — in-pane editing.** Phase 1,
typing, took no source change at all: `LeftReadOnly` and `RightReadOnly` already reached the
panes, and no renderer, margin or sync turned out to depend on the document holding still.
Phase 2, live re-diff, is done too: an edit rests for `ReDiffDelay` and then rebuilds through
the same latest-wins worker, from the pane's live text, without replacing the document — so
the caret, the selection, the scroll offset and the undo stack all come through. `LiveReDiff`
can be cleared and `ReDiffNow()` called instead, which is the escape hatch for a pair too
large to rebuild on a debounce. What remains is dirty state and a save that round-trips the
encoding and the line endings, copy-to-side through the connector gutter, the feedback marks,
and the scale measurement that sizes the escape hatch. Phase 3 is done too: `IsDirty`,
`Save` and `Revert`, with `PaneWriter` writing back the encoding, the byte-order mark and the
line-terminator convention the file arrived with, and a stamp that refuses to overwrite
someone else's write. Phase 4 is done too: a block's lines replace the other side's over the ranges
`ChangeBlock` already carried, undoably, with arrows in the connector gutter and Alt+Left /
Alt+Right on the current block. Phase 5 is done too: the lines this session edited are
tracked across edits that move them, marked down the marker margin and named in the strip.
Phase 6 closed it: on the 200,000-line pair a keystroke costs 71 ms, the
re-diff behind it 403 ms, and a rebuild re-primes only the 4,000 lines whose padding moved
rather than the whole document — so live re-diff is affordable at that size, no threshold is
imposed, and DiffPlex stays unvendored. **Every phase of plan 00003 is complete.** A ClaudeForge
integration was drafted as plan 00002 and rejected on its own review before any code; it is
deferred until `feat/agentforge-opencodeforge` lands, and *Decisions* records why.

The demo reaches all of it: View → Edit left/right pane clears the corresponding `ReadOnly`,
Copy block to left/right sits on the Alt+Left and Alt+Right the composite binds, and File →
Save and Revert per side report each `SaveOutcome` in the status line. The unified view stays
read-only whatever the menu says.

**Plan 00003 landed on `feat/in-pane-editing`**, which fast-forwarded into `main` on 2026-09-10,
and **[plan 00004](plans/00004-copy-arrows-in-the-panes.md) is complete on the same branch.** Plan
00003's rendered evidence landed first: `EditingSnapshotTests` captured the marks an edit leaves,
in both variants, and the modified-since-load bar proved to run down the marker margin's inner
edge beside the diff's `~` rather than over it, which reads as intended. The copy arrows did not
survive their first frame: as bare triangles sharing a 24 px column they met in the middle and
read as one bowtie. Giving each a head **and a shaft** fixed the glyph; plan 00004 then fixed the
arrangement that had made a 12 px glyph the constraint at all.

**The arrows now live in the panes.** Each sits in the number margin of the side it would copy
*from*, drawn over the line number of its block's anchor row and pointing the way the text would
travel — Beyond Compare's arrangement, on a cell that already existed, so it costs no horizontal
space. A block a side has no lines in still offers its arrow, in that side's padding, where no
number is given up at all. The connector column is back to one job and 16 px wide, five public
members lighter, and the decision *"The arrows are hit before the polygon they sit inside"* is
retired rather than amended: an arrow in a number margin is not inside a polygon.

Looking hard at the gutter turned up two more things. Settling the arrow's vertical placement
turned up the same mistake in the modified-since-load bar, which spanned each line's whole visual
box — padding rows included, though those belong to the other side's lines and nobody edited them;
it now covers the line's own row, like the arrow. And the change markers were
measured for the first time: the deleted marker laid down **5 pixels of ink against a digit's 29**,
making the mark meant to carry kind without colour the faintest thing in the gutter. They are now
`+` `−` `≠` — one vocabulary of operators — drawn semibold, at 41, 25 and 56. Each now sits on a
chip of its kind's colour, shared across a run of same-kind rows, so the gutter shows a block's
extent as well as each row's kind — and the chip is composited over the *pane* background rather
than blended into the gutter, which is what let every palette colour stay exactly as it was.

**[Plan 00006](plans/00006-copying-a-selection.md) is complete, all three phases.** A copy arrow
is now drawn with an outline carrying its silhouette and a fill inside it, so it reads as a
control rather than a mark, and the pointer shows a hand over one. Phase 1 also
closed a gap it found rather than created: **`contrast-pairs.json` had never scored an arrow at
all** — the block arrow had been drawn on the gutter since plan 00003 with nothing holding it to a
floor. Four pairs went in, and the twelve tokens the selection arrow needed were declared and
scored ahead of the code that draws them.

**A selection now copies.** `CanCopySelection` / `CopySelection` send a pane's selected whole lines
to the other side, over the block copy's own rule and a different range: the selection's lines
occupy a run of rows, the other side's lines in those rows are the target, and where that side has
no lines there at all the copy inserts rather than replaces. `CopyBlock` and `CopySelection` share
one writer, so they differ in the range they name and in nothing else. The selection's arrow sits
in the number cell of the line the selection starts on, in its own colours, and where that row is
also a block's anchor it takes the cell and the block's arrow is not drawn — the block's copy is
still on Alt+Left and Alt+Right. Its tail bar is drawn on every frame and seen only where the
palette gives the bar token a colour, which the colour-blind palette does and the default one does
not.

Phase 3 closed it with twelve frames — both arrows at once, a selection whose rows are padding on
the other side, and the cell both arrows want, in both variants and both palettes. **Brian then
asked for the block arrow to stand out from the selection's blue the way Beyond Compare's does**,
and the default palette's is `#8A6D00` over `#F0E442` in Light, `#FFD54F` over `#DAA520` in Dark.
Getting there **corrected a contract**: the plan scored each arrow's fill against the gutter at
3.0, which rules out every yellow on a near-white ground, so the first attempt landed on a
goldenrod `#AB8000` that Brian rejected on the rendered frames as reading brown. A fill is not text
on a ground — the outline carries the silhouette — so `contrast-pairs.json` now scores each fill
against **its own outline** at 1.5, the number the plan named for that relationship and did not
contract. *Decisions* carries the arithmetic. The colour-blind palette keeps its slate arrow, where
gold would collide with two Okabe–Ito hues already in use.

**[Plan 00007](plans/00007-the-overview-map.md) and [plan 00008](plans/00008-docking-the-overview-map.md)
are complete.** `DiffMinimap` is now the overview map Beyond Compare has: **two lanes**, one per
side, inking a lane only where that side has a line in the bucket's rows — so a one-sided block
inks one lane and *notches* the other, which is the thing one lane cannot say. The viewport box
drags where the rest of the map jumps, the wheel scrolls it, `ShowMinimap` turns the column off,
and `MinimapPlacement` docks it outside either pane. The lanes do not follow the dock — a lane
names a file, not an edge — while the current-block marker and the find ticks do, through one
`MirrorEdges` flag. Plan 00008 also **fixed a defect four plans old**: the headers grid and the
panes grid never shared a column layout, so a header was the right size in the wrong place;
*Decisions* has the arithmetic.

**[Plan 00009](plans/00009-configurable-key-bindings.md) is complete.** `DiffCommand` names the
control's verbs and `DiffKeyMap` says which key each is on; both views hold one, and both rebuild
through the single `DiffKeyBindings`, which replaces the bindings **the control owns** and leaves a
host's own alone. `GestureFor` is the seam plan 00010's context menu will read its accelerators
from — the demo already reads it, in View ▸ Key bindings, so a rebind moves the menu's labels along
with the keys. The unified view takes `DiffKeyMap.UnifiedDefault()`: the same six gestures, with
`SwitchPane` and the four copies unbound, and a gesture given to one of those five is skipped and
logged rather than left dead without a word. Plan 00009 also settles what plan 00006 deferred:
`CopyToLeft` / `CopyToRight` now copy the selection when there is one and the block otherwise, so
the chord agrees with the gutter, and `CopyBlockToLeft` / `CopyBlockToRight` keep the old behaviour
under a name, unbound. That supersedes a non-goal of an approved plan, so *Decisions* carries it.

**[Plan 00010](plans/00010-the-pane-context-menu.md) — the pane context menu — is complete.** The
deliverable is `DiffPaneContext`, not the menu: everything a host would ask about a click lived in
the internal `PaneMetadata`, so nobody could write a pane menu of their own. The menu hangs off
`ContextRequested` so the keyboard's Shift+F10 resolves to the caret rather than to nowhere, and a
right-click **never moves the caret**, which would discard the selection the menu offers to copy. A
host amends the item list through `PaneContextMenuOpening` or replaces the menu with
`PaneContextMenu`; either way the context arrives as the menu's `DataContext`. Every entry is present
on every open, enabled or not — Beyond Compare's own rule, captured for the plan — while a verb the
*view* lacks is absent rather than greyed, decided by the same `CommandOrNull` the key map reads.

**Every string that names a side is now a whole sentence per direction.** Seven of them built the
side in by substitution, which no translator can inflect; fourteen keys and six selectors replaced
them, the rendered English unchanged. `StringCatalogueTests` is the contract this repository lacked —
every key has English text, reaches the host's resolver, and is named once — adapted from
ClaudeForge's `LocalizationParityTests`, with a sentinel test that catches a pasted side word coming
back. Whether the library should ship `.resx` and satellite assemblies of its own, as ClaudeForge
does, rather than leaving translation to the host's resolver, is **open**; the key structure suits
either.

## Phases

| Phase | Status | Notes |
|---|---|---|
| 0 Bootstrap | done | 7 tests across three tiers; trim-check clean; manual dialog/F12 check passed |
| 1 Virtual-padding spike | done — go | 6 headless tests, 1 of them `Perf`; priming batched at 256 |
| 2 Theme-key audit and exhaustive dictionaries | done (ClaudeForge PR #38 merged) | `theme-audit` `report` and `compat` over a JSON configuration; inventories model Default fallback, `StyleInclude`, linked files, code providers and brush opacity; contrast scoring against each variant's own surface; reviewed Fluent→Semi and Simple→Semi mappings; `DiffView.Tokens.axaml` + colour-blind sibling; `docs/theme-audit.md` committed with drift tests; runtime resolution and rendering tests under all ten targets; tool packed as 1.1.0 |
| 3 Core model, probing, search engine | done | `PaneSource`, `TextProbe`, `LineSplitter`, `DiffOptions`, `SimilarityGate`, `DiffDocumentBuilder`, `SideBySideDocument` + `Padding`, `WordDiffCache`, `DiffSearch`; 87 unit tests (seven invariants, every failure path, cache, search) and 4 `Perf` measurements |
| 4 Pane presenter, padding, gutters | done | `DiffPanePresenter` over the source document; `PaddingRun` / `PaddingElement` / `PaddingElementGenerator` / `PaddingHeightPrimer` lifted from the spike; `PaneMetadata` bounds-checked and version-stamped; `DiffLineBackgroundRenderer`, `DiffSelectionRenderer`, `DiffCaretRenderer`, `DiffLineNumberMargin`, `ChangeMarkerMargin`, `DiffBrushes`; the fault boundary with `RenderFault`; caret column normalised after `Home` twice; control themes in `Themes/DiffPanePresenter.axaml`; `AGENTS.md`; 26 headless, pixel and snapshot test cases |
| 5 Composite control, scroll sync, headers, status strip, theming | done | `SideBySideDiffView`, `DiffPaneHeader`, `DiffStatusStrip`, the state machine and banners, the latest-wins worker, `ScrollSync`, `StatusController` on `TimeProvider`, `DiffViewLog`, `DiffViewStrings` over the new surface, compiled themes; the demo on the composite; 34 headless and snapshot test cases plus 5 status-controller unit tests |
| 6 Word-level highlights and options | done | `WordDiffLookup` over the live documents, one per build bound to its options; piece rectangles in `DiffLineBackgroundRenderer` through the visual line's columns; the marker margin's long-line tooltip; 6 headless and snapshot test cases |
| 7 Navigation, minimap, connectors, tooltips | done | `CurrentChangeIndex` + commands + F7 / Shift+F7 / F6, current-block border, "change i of n"; `DiffMinimap`; `ChangeConnectorGutter` with `SplitRatio`; tooltips on line numbers, markers, connectors and the minimap; 9 headless and snapshot test cases |
| 8 Find | done | `DiffFindBar` (query, Match case / Whole word / Regex / Changed rows only, L / R / Both scope, count, prev / next / close, inline error and truncation notice); `SearchMatchRenderer` per pane over `KnownLayer.Selection`; debounced, cancellable searches over `DocumentPaneText` snapshots, off the UI thread above 2,000 rows; minimap match ticks; the strip's find lane; Ctrl+F / F3 / Shift+F3 / Enter / Shift+Enter / Escape; 9 headless and snapshot test cases plus the sentinel log test's find leg |
| 9 Syntax highlighting | done | `SyntaxHighlighting` over `AvaloniaEdit.TextMate` per pane, the grammar from the file's extension and the theme from the variant; `UseSyntaxHighlighting` on presenter and composite; an unclaimed extension is plain text, a failed install is `Degraded` with the language named and the diff untouched; trimmed publish clean with TextMateSharp on board; 12 headless, snapshot and pixel test cases |
| 10 Scale, visibility, accessibility | done | `ScalePerfTests` on the 200k pair and the 1 MB line (numbers in *Measurements*; DiffPlex not vendored); `ShowWhitespace` / `ShowLineEndings` / `TabWidth` on presenter and composite, none of them re-priming; `PaneFontSize` / `PaneFontFamily`, which do; the mixed-line-ending notice asserted end to end; copy per pane with read-only holding against paste and typing; the focus accent under the focused pane's header on a new `DiffView.FocusAccentBrush`; a runtime sweep of every decorator's automation name; 10 headless, pixel and snapshot test cases plus 2 `Perf` measurements |
| 11 Inline (unified) view | done | `InlineDocument`, the unified line table over the model — context rows once, a block's removals before its additions, a modified pair keeping its kind on both halves; `InlineDiffView` over a document it composes from both sides, read-only, with the renderers, margins, find bar, status strip and state machine unchanged, a number column per side, the find scope collapsed and the block extents in unified lines; the demo hosts both views; 37 unit, headless and snapshot test cases |

## Plan 00041 phases

Templates' plans/00017 step 6 for DiffView: the root `AGENTS.md`'s rules move beside their code. On
`claude/trusting-raman-4562c3`, a commit per step after the plan's own. The ledger of where each block of the
old root went is `docs/ledgers/00041.md`, written by `scripts/moved-text.cs` from `docs/ledgers/00041.declared.json`.

| Step | Status | Notes |
|---|---|---|
| 1 The library's files move into folders | done | 19 files into `Presenter/`, `Composite/`, `Inline/` and `Localization/`, every namespace unchanged, and 109 paths that named them re-pointed in 16 files. A full `mutate-gates --parallel 4` over the commit: 158 as declared, 136 killed by the test each names, 20 by the build and 2 green, and 102 of 102 guards tripped first, in 81 min lowered on a busy box |
| 2 `scripts/moved-text` | done | With its wrappers, `MovedTextTests` over `fixtures/moved-text/`, 8 tests, and `Mutations/moved-text.json`, 9 red mutations and a green one |
| 3 The citation check reads every `AGENTS.md` | done | `DocumentationCitationTests` reads each folder file git lists, at any depth, and `docs/lessons.md` |
| 4 The text moves | done | `moved-text` exit 0: 734 pieces of the old root, 37 declared, and 14 pointers moved away, each declared. The two floors at 4 and 6, and `Mutations/documentation-citations.json`, 4 of 4 as declared and both tests killed. The whole suite **1251**, `Passed!` in `en-US` and in `de-DE`, each judged healthy by `catch-crash --expect auto`. `mutate-behaviour --owed origin/main --parallel 4` over its tree, lowered: 16 sets owed, 15 of them 187 of 187 as declared in 116 min; `interaction-log.json`'s baseline was red on the clean tree in two of its four worktrees, `InteractionLogTests.The_find_bars_acts_are_written_and_its_query_only_as_its_length` finding its lines in another order at index 6 under that load while no file of `src` but its Markdown had changed, and the set alone in one worktree gave 51 of 51 as declared and 25 of 25 tests killed, in 53 min. The test's mend is a session of its own from `main` after this plan merges, Brian's choice of 2026-12-31. Item 54 went after it, a commit of its own |
| 5 The lessons are sent | done | One message to Templates' session on 2026-12-30, answered the same day: two of the facts already have entries, fifteen wait on Inspections, open item 73, and three rows say what that session measured otherwise, open item 74 |
| 6 The work state | done | This table, the sizes below, `DECISIONS.md`'s *The root's rules move beside their code, and keep their reasons*, and `repository.json` without the root's record |

**Rebased onto PR #79 on 2026-12-31 and proven again over its tree**, lowered while other sessions' builds held
the box at about half its CPU. `moved-text` against `git:66d6d59:AGENTS.md` exit 0, as step 4 measured it. The
whole suite **1260**, `Passed!` in `en-US` and in `de-DE`, each judged healthy by `catch-crash --expect auto`. A
full `mutate-gates --parallel 4`, 178 as declared and 120 of 120 guards tripped first, in 63.5 min. And
`mutate-behaviour --owed origin/main --parallel 4`, 16 sets owed, 13 of them 97 of 97 as declared, in 274.7 min.
The other three sets' baselines were red on the clean tree in one or two of their four worktrees, so those sets
mutated nothing and gave no result: `interaction-log.json`'s on the find-bar test again, and `in-flight.json`'s
and `mutate-behaviour.json`'s naming no failed test, so what ended those runs is not in the lines a shard keeps.
Alone in one worktree the three gave 141 of 141 as declared and 93 of 93 tests killed, in 71.0 min: every owed
set as declared, 238 mutations and 162 tests.

The sizes, in KB as `scripts/repo-conventions.cs check` counts what a session loads, the root's at its start and a
folder's once it opens a file there, each held to 40:

| File | Before | After |
|---|---:|---:|
| `AGENTS.md` | 189 | 20 |
| `.github/AGENTS.md` | 7 | 9 |
| `docs/AGENTS.md` | 3 | 3 |
| `fixtures/AGENTS.md` | 4 | 5 |
| `mappings/AGENTS.md` | 1 | 1 |
| `plans/AGENTS.md` | 2 | 2 |
| `reference/AGENTS.md` | 2 | 2 |
| `scripts/AGENTS.md` | 6 | 30 |
| `src/AGENTS.md` | 7 | 10 |
| `src/AgentBaseline/AGENTS.md` | — | 21 |
| `src/DiffView.Avalonia/AGENTS.md` | — | 38 |
| `src/DiffView.Avalonia/Composite/AGENTS.md` | — | 26 |
| `src/DiffView.Avalonia/Inline/AGENTS.md` | — | 11 |
| `src/DiffView.Avalonia/Localization/AGENTS.md` | — | 5 |
| `src/DiffView.Avalonia/Presenter/AGENTS.md` | — | 16 |
| `src/DiffView.Avalonia/Themes/AGENTS.md` | — | 5 |
| `src/DiffView.Demo/AGENTS.md` | — | 3 |
| `tests/AGENTS.md` | 5 | 11 |
| `tests/DiffView.Avalonia.Tests/AGENTS.md` | — | 16 |

## Plan 00030 phases

| Phase | Size | Status | Notes |
|---|---|---|---|
| 1 The reference and its gate | M | done | `TemplatePartReferenceTests.The_committed_reference_equals_a_fresh_reading`, a class of its own and no gate file, writes `docs/template-parts.md` from `AccessibilityCoverageTests.ConcreteControls` and `ExpectedControlTypes`, both now internal, the two margins' ids off a constructed `DiffPanePresenter`, and `TemplatePartRule.ReadParts` over `TemplatePartTests.Scan`, the gate's context moved into an internal method. Read against the hand tables of 2026-10-01 by a script, every row and cell agrees and `PART_CP` reads *AvaloniaEdit*, but for the two differences `DECISIONS.md` gives, each by the plan's own rule. Twenty-three scratch mutations, each as declared: the plan's seven, the file deleted, three that show a view's own element, a view's own lookup and a part only AvaloniaEdit still looks up, an id written as a property element, a margin taken out of the pane and a list of what was not read each fail with the fresh reference beside the committed one; the plan's two and four more trip a check and write nothing, among them a scan handed no assemblies and a drawn control turned templated; and a target spelled `{x:Type …}` on either reading's side and a German current culture stay green. The suite, 985 = 984 + 1, is `Passed!` and healthy under `catch-crash --expect auto` in `en-US` and `de-DE`, the reference one SHA-256 before and after both with no received copy; the build is clean under `-warnaserror`, `--guards` derives 88, and `mutate-behaviour --owed main` owes no set. The full `mutate-gates --parallel 4` the gate-file edits owe ran on 2026-11-04 over the two files as they land: all 123 as declared, no `no-op` among them, so the mutations that edit the moved scan still apply, and all 88 guards tripped first, in 14.3 minutes. What came after it touches no gate file and no gated subject |
| 2 The wrappers and the record | S | done | `scripts/gen-template-parts.{sh,ps1}` delete any received copy, run the test, and, when it fails having written one, move it over the reference and run the test again. Each held through seven scenarios, 60 checks in all, the `.sh` under Git Bash and the `.ps1` by `pwsh -NoProfile -File`: up to date; after a template edit, the reference rewritten and the gate green; a failed check and a broken build, each with a stale copy left beside the reference, exiting 1, moving nothing and leaving no received copy; the reference deleted, which comes back byte for byte; a dry run that changes nothing; and a stray argument, exiting 2. Dot-sourced into one runspace, the `.ps1` leaves the location and its preferences as it found them. The hosting guide links to the reference by an absolute URL, `AGENTS.md` §4, `docs/AGENTS.md` and `scripts/AGENTS.md` name it, the README has a section beside the theme audit's, and `DECISIONS.md` has what the work settled. All five CI jobs green on PR #44, merged 2026-11-06 |

## Plan 00033 phases

Making `scripts/drive-demo-interactive.ps1`'s steps able to fail. The plan is approved and frozen; what
the work finds that the plan did not know goes here.

| | Phase | State | What landed |
|---|---|---|---|
| 1 | The reader reports state | done | `scripts/drive-demo-uia.ps1` reports two fields more — whether the part holds the keyboard, and a `RangeValue` reading or `-` where it has none — the number written invariantly, because a double renders with a comma on a German machine and the parser on the other side expects a dot. `ElementInfo` and its parse carry both; the two fixtures gain the fields and `element-with-a-range-value.txt` joins them. **A part that is absent now exits 3 while a demo with no window exits 5**, which were one code: presence is an assertion for a harness, so *this part is not there* must not read the same as *the demo died*, and `Element` distinguishes all four codes rather than collapsing them into one message. Proven able to fail: reading `-` as `0` instead of absent trips the new test and the existing one. The suite is 696, healthy under `catch-crash --expect auto` |
| 2 | `probe` | done | `probe <path>` prints what the reader found and **treats an absent part as an answer, exiting 0** — a caller asserting the find bar is closed reads `probe SideBySide/FindBar absent` rather than catching a failure. A demo with no window and an unreachable UI Automation stay failures, because neither is an answer *about the part*: a probe that said `absent` for a demo that had exited would make every presence assertion pass at the moment nothing was running. The X11 back end refuses it explicitly rather than through the default arm — probing *is* asking the accessibility tree, and unlike a click there is no coordinate form to fall back on. `Read` is shared with `Element` so the two cannot drift in how they invoke the reader. The verb joins the canonical round-trip chain, and four usage cases pin its arity; loosening it to accept extra tokens trips two of them. Verified live in one chain: a pane found, the find bar `absent`, the scroll bar at `range=0`, exit 0 throughout. The suite is 700 |
| 3 | The demo logs where it landed | done | A navigation writes `Now at change N of M` after its command line, from both the keyboard and a pane menu. ⛔ **Unconditionally, not when the index changes**: *Next* at the last change moves nothing, and a reading that only spoke on a change would say nothing there — indistinguishable from a command that never fired, which is the confusion the plan exists to remove. The number is the status strip's, not `CurrentChangeIndex`'s, which is 0-based: a log and a window one apart gets read as a bug. `LoggedCommand` gained an after-callback because its existing one runs **before** the command on purpose — what a command was asked to do needs the selection as it was found, and where it landed does not exist until it has acted. ⚠ **It also settled an ordering question two comments disagreed about**: one says the key handler runs on the tunnel route before the bindings, the other that bindings run before the event is raised at all. The test says the command has run by the time the handler reads the index, so the second is right and it is now pinned rather than reasoned. Proven able to fail by the off-by-one it warns about. The suite is 701 |
| 4 | The pass asserts | done | Thirteen assertions over the twelve steps, each reading the state the step was supposed to change. **Verified three ways.** The **clean baseline**: 13 frames, every assertion taken and held, the run completed. The **coordinate re-break**: a drag that ends where it began and a hover over a part with no tooltip, and **exactly those two assertions fail** — *the left pane is still 531 px wide*, *no tooltip at the margin centre or at eight rows either side* — while every other assertion still holds, so the re-break is surgical rather than merely destructive. Three failures are recorded and distinguished: the hover verb's own, and the two assertions. The **palette re-break**: with `Drawn` reverted the click is refused as it was for three runs, exit 1, tree restored clean | ✅ The **clean baseline** holds: 13 frames, all thirteen assertions ✓, the run completed. ✅ The **palette** re-break is conclusive: with `Drawn` reverted the click is refused exactly as it was for three runs — *would land on window 15408692, not on window 9313754* — exit 1, tree restored clean. ⛔ The **coordinate re-break is still owed**: its first two attempts never ran the pass at all, and the second told me so only because it now checks. Findings below | ✅ The **palette** re-break is conclusive: with `Drawn` reverted to its pre-fix behaviour the click is refused exactly as it was for three runs — *would land on window 15408692, not on window 9313754* — exit 1, and the working tree restored clean. ⛔ The **clean run and the coordinate re-break are still owed**, because the first attempt at them was invalid: the pass threw in its first assertion, died after one frame, and **its summary said "every step took and every assertion held"**. Two defects, both below, both fixed | Thirteen assertions over the twelve steps, each reading the state the step was supposed to change: which pane holds the keyboard, a menu's entries by id and their absence after a dismiss, the find bar present and absent either side of Ctrl+F, the pane width across the splitter drag, the scroll bar's `RangeValue` across the map drag, and from the log both that `NextChange` fired twice and that it left change 2 current. A reading that could not be taken is listed as **unread** and never counted as a pass. ⛔ **Phase 4 is not done**: the plan's verification is re-breaking the three known defects and confirming the step now fails, and that is owed. One clean run has happened — twelve assertions held and one failed, on focus — but it is not evidence either way, see below |
| 5 | The record | done | `AGENTS.md` §9 gains the `probe` verb and the rule — *a step is judged by the state it changed*, read through UI Automation where the tree answers and the demo’s log where it does not, with a reading that could not be taken never counted as a pass. `DECISIONS.md` carries three entries: that the no-pattern rule is **ours and not the tree’s**, that **absence of recorded failure is not success** — the same defect three times inside the instrument meant to enforce it — and the case-insensitive typed-parameter coercion with its one-source-of-truth sibling. `CHANGELOG.md` has the plan, the landing line and `--palette` |

⛔ **`ElementRect` resolved the UI Automation reader from `$PSScriptRoot` while everything else used
`$Repo`**, so a copy run from elsewhere looked for the reader beside *itself*, did not find it, and
every bounds reading came back **unread** — the splitter's among them. Two sources of truth for where
the repository is, and they agree only for the copy that ships. It is `$Repo` for both now.

⛔ **And "nothing failed" was still being printed as "every assertion held" — the third time.** That
run took no reading at all for the splitter, said so correctly in its unread list, and announced *every
step took and every assertion held* above it. A summary now distinguishes three outcomes: everything
taken and held, nothing failed **but** readings were never taken, and failures.

⚠ **The marker-tooltip re-break was simply wrong, and the assertion was right to hold.** Emptying the
ladder does not reproduce that defect, because the fix was **ordering F7 before the step** so the
margin's centre is a changed row; the ladder is only the fallback. It hovers the pane — which has no
tooltip of its own — now. ⚠ The splitter re-break no longer tries to land on a polygon either, which
depends on what is scrolled into view: it drags to where it began, because what the assertion must
catch is *a gesture that moved nothing*, however it came to move nothing.

⛔ **A copy of the pass placed outside `scripts/` discovers the wrong repository.** Phase 1 made
`$Repo` default to `$PSScriptRoot/..` — *discovered, never assumed*, which is right for the shipped
script and wrong for a re-broken copy in the temp directory, where it resolves to
`C:\Users\Janus\AppData\Local` and `dotnet run` answers *Couldn't find a project to run*. **The
coordinate re-break therefore never ran the pass at all, twice**, and the second time said so only
because it now **checks that its own mutation ran** — a harness whose mutation silently failed to
apply reports a clean run over a codebase that is not, which is `scripts/mutate-gates.sh`'s `no-op`
rule arriving one level up. A re-break passes `-Repo` explicitly now.

⛔ **`WaitForReady` took its mark after `launch` returned, and `launch` builds the demo first.** So by
the time the mark was taken the view had already reached Ready, the wait could never see it, and after
30 s it fell back to the three-second sleep it was written to replace — announcing the fallback, which
is the only reason it was caught. It anchors on this run's own `Starting DiffView Demo` line now and
takes no mark at all.

⛔ **A local that differs from a typed parameter only in case is one variable, and the assignment
COERCES instead of failing.** `AssertFocus` wrote `$holder = Probe $Holder`; PowerShell variable names
are case-insensitive, so those are one variable, and because the parameter is `[string]` the hashtable
was silently stringified to `"System.Collections.Hashtable"`. The next property read threw. This is the
`param()`-clobbers-`$root` trap in `CLAUDE.md` with a second edge: a *typed* parameter turns a wrong
assignment into **garbage rather than an error**. `scripts/` is clean of it, checked by an AST scan that
carries a positive control — a reading that only ever says *nothing found* passes when it is blind.

⛔ **And the summary called that crashed run a success.** It reported on `$failures.Count`, which was
zero because the run died before anything could be recorded — so a pass that managed one frame of
thirteen announced *every step took and every assertion held*. **Absence of recorded failure is not
success**, which is this plan's own thesis arriving inside the thing meant to enforce it. The pass now
sets `$script:finished` as the last statement of its `try`, and the summary leads with **THE PASS DID
NOT FINISH** when it is unset.

⛔ **The pass takes the desktop, and on 2026-10-09 it took it from Brian while he was working.** It
launches a window, moves the pointer and presses keys; the driver's refusals stop it doing the *wrong*
thing and do nothing about it doing the right thing to the wrong person. **Ask before running it when
anyone is at the machine**, and prefer the capture half when what is wanted is frames — `PrintWindow`
draws a window that is behind others and needs no foreground at all. The script's header says so now.

⚠ **That also confounds the one clean run of phase 4.** Its single failed assertion was *the left pane
holds the keyboard*, and an interruption is a plausible cause that cannot now be separated from the
other one found while diagnosing it: the pass slept a fixed **3 s** after launch, and the demo reaches
Ready about **3.0 s** after launch — so it clicked at the moment the view became ready and sometimes
landed before. `WaitForReady` replaces the sleep with the state transition the library already logs,
which is right on its own evidence whatever caused that run's failure. And `AssertFocus` now treats
*neither* pane holding the keyboard as a **third outcome, reported unread**: the keyboard belongs to
one window on the desktop, so a person taking it back is not the control's fault and must not be
written down as the control's failure.

⛔ **Drift found in phase 1, recorded here because an approved plan is not edited.** The plan names *the
left pane's* `PART_VerticalScrollBar` for the map-drag assertion. Measured against the running demo,
**that path does not resolve and there is exactly one vertical scroll bar in the whole tree — the right
pane's**, the panes being scroll-synced. The path that works is
`SideBySide/RightPane/PART_VerticalScrollBar`, which reads `0` with the document at the top. The
assertion is unaffected in substance: a map drag scrolls both panes, so the surviving bar moves either
way. ⚠ `PART_ScrollViewer` is **not** a step that resolves on the way there — the reader skips unnamed
ancestors, so the short path is the only one that works.

## Plan 00031 phases

| Phase | Size | Status | Notes |
|---|---|---|---|
| 1 The tests, red on `main` | S | done | `EditUnderFoldTests`, nine tests over the folding pair with the right side editable and no context rows: a line typed above the folds, block 0 copied above them and a revert after a same-line edit each leave every fold over the text it covered; deleting a fold's first line shrinks it by one; removing every line of a fold leaves no placeholder and the other folds standing, while a removal that starts on the fold's first line keeps that line and the fold shrinks onto the line after it until the re-diff — a ninth test pins that, `DECISIONS.md` has why; a moved placeholder clicked, and the expand command on a moved placeholder's line, each open that fold; and once the re-diff lands the folds are the new model's. Each asserts nothing thrown and no decorator faulted on either pane. Red on `main`'s sources, all nine with the layout's own *Line N was skipped by a VisualLineElementGenerator, but it is not collapsed*. With only the generator change applied — the spike's state — seven pass and the click and the caret stay red, the click at the section count and the caret at the command, which could not execute |
| 2 Folds follow their lines | S | done | `FoldPlaceholderGenerator` reads each fold's live `CollapsedLineSection` and keeps no line numbers; a fold is a `CollapsedFold` carrying the identity it was collapsed under, which the placeholder reports on a click and `DiffPanePresenter.FoldIdentityAt` answers for the caret, and `DiffBuildController.FoldNamed` maps an identity to the model's run for both. A document swap clears the generator's folds. Four scratch mutations, each killed by the test named for it: the generator back to the numbers it was handed, the placeholder reporting its live line, the caret lookup comparing with the model's lines again, and a section read without its collapsed check — which survived until the tests asserted the panes' faults beside the dispatcher. The suite, 727 = 718 + 9, passes in `en-US` and `de-DE`, healthy under `catch-crash --expect auto`; the build is clean under `-warnaserror`, and `mutate-gates --guards` derives 81 with exit 0. By hand on this box per `AGENTS.md` §9, the demo built from the branch with `--edit right` and *Show differences only*: a line typed above both folds, the copy arrow of the block above the last fold, and *Revert the right side*. Its log has each edit, each re-diff landing and the revert, and no warning, error, exception or fault |
| 3 The record | XS | done | `AGENTS.md` §6 gains *A fold follows its lines, and keeps the name it was collapsed under*, and §7's refold row stops naming the generator's line ranges; `DECISIONS.md` has what the work found beyond the plan; open item 12 closes. All five CI jobs green on PR #15's run `37205911792` |

## The hosting guide's id table, held to the fixture

Open item 15, decided on 2026-10-03 as a change of its own: `docs/hosting-diffview.md` lists every
`AutomationId` a host searches for, by part and by the scope that makes it unique, and nothing compared
that table with `fixtures/automation-ids.txt`, which the code is held to both ways — though the fixture's
own header says the guide tells a host the same ids. `HostingGuideGate.IdTableMismatches` reads the table
and reports where it disagrees with the fixture; `DECISIONS.md` has why the menu row is held to a rule.
It went ahead of item 12, whose plan waited on Brian's approval.

| Done-when item | Result |
|---|---|
| Each kind of disagreement is caught | Six tests over a guide-shaped table, each broken in one way: an id the fixture pins and the table leaves out, an id the table names and the fixture does not pin, a menu row that leaves out an entry with no command, one that names an entry with a command, and a guide with no table at all — beside the agreeing table, which trips nothing |
| The real guide is held | `The_guides_id_table_names_exactly_the_ids_the_fixture_pins` passes over the real guide and fixture, and fails with the finding named under three scratch mutations: an id dropped from the table, a part's id renamed in its theme and the fixture but not in the guide, and `HideMinimap` dropped from the menu row. The check's own rules are load-bearing: with the menu row's type name kept as an id, the agreeing table and the real guide fail, and with a missing table read as agreement, the no-table test fails |
| The full harness | Owed because `PinnedIds` became internal in a gate file: 112 mutations as declared — 108 killed by the test each names, 2 by the build and 2 green by design, nothing unexpected — and all 81 assertions in the gate files tripped first, with no `inert-at-pin` marker standing and the tree clean after it |
| Nothing else moves | The suite, 718 = 711 + 7, passes in `en-US` and `de-DE`, healthy under `catch-crash --expect auto`; the build is clean under `-warnaserror` |
| CI | All five jobs green on PR #14's run `37135065955` |

## BNXQ1003 reads AvaloniaEdit's lookups too

Found on 2026-10-02 by plan 00030's second step-back, which measured the rule before building a reading
of its own: BNXQ1003 credits a lookup that a base class makes in its `OnApplyTemplate` to the control,
but it reads only the code it is handed, and `TemplatePartTests` handed it the library's two assemblies.
So `TextArea`'s lookup of `PART_CP`, on the text area theme `DiffPanePresenter` applies, was checked by
nothing — and behind a null check, a theme without it shows no text and raises nothing. The gate hands
the rule AvaloniaEdit's assembly too; `DECISIONS.md` has why and what moved.

| Done-when item | Result |
|---|---|
| The rule sees the gap, and only with the assembly | Measured at 928 over a copy of the markup whose text area theme drops `PART_CP`: one finding with AvaloniaEdit's assembly — *TextArea looks up the template part 'PART_CP', and this ControlTheme does not declare it* — and none without it. With the assembly `Inspected` goes from 47 to 48, and the expected skips gain AvaloniaEdit's five controls whose themes ship with AvaloniaEdit |
| Each guard trips first | The no-assemblies mutation, re-pointed at the three-assembly call, trips the floor first; the scan not handed AvaloniaEdit trips the Skipped assertion first, one part of 48 being inside the floor's slack; the text area theme dropping `PART_CP` trips the findings assertion first |
| The full harness | `scripts/mutate-gates.sh` in full over the branch's code commit: 112 mutations as declared — 108 killed by the test each names, 2 by the build and 2 green by design, nothing unexpected — and all 81 assertions in the gate files tripped first, with no `inert-at-pin` marker standing and the tree clean after it |
| Nothing else moves | The suite, 711 with none added, passes in `en-US` and `de-DE`, healthy under `catch-crash --expect auto`; the build is clean under `-warnaserror` |
| CI | All five jobs green on PR #13's run `37133346769` |

## Plan 00026 phases

| Phase | Size | Status | Notes |
|---|---|---|---|
| 1 The themed controls, and `BNXQ1006` | S | done | An internal peer beside each of the seven controls the library themes, reached through an `OnCreateAutomationPeer` override: the three views a `Group`, the pane an `Edit`, the header a `Header`, the find bar a `ToolBar`, the strip a `StatusBar` — none advertising a pattern, each named by the `AutomationProperties.Name` it already carried. The pane's peer answers `HasKeyboardFocus`, `IsKeyboardFocusable` and `SetFocus` for its text area, because AvaloniaEdit 12.0.0's `TextEditor` is not focusable and the stock peer reads its owner: `SetFocus_on_a_panes_peer_puts_the_keyboard_in_its_text_area_and_the_peer_says_so`. `BNXQ1006` gated in `AccessibilityCoverageTests` with its scan handed the library's assembly — `Skipped` asserted empty first, since a scan with none skips all eight themes and reads clean, then a floor of 3 under the 7 it inspects, then no findings: `Every_themed_control_has_a_peer_of_its_own`. The six-state runtime walk is shared rather than copied, and a second reading of it asks every themed control on screen for a control element of the type written down for it, no pattern, and bounds whose centre hit-tests into the control, its requirement derived from the markup's themes and anchored to `BNXQ1006`'s count: `Every_control_of_ours_on_screen_is_a_control_element_of_its_type`, as phase 2 renamed it on widening it. Found by that test, not by reading: a hit-test reads the scene the renderer last composed rather than the layout, so with the find bar just opened its centre hit the pane that had been there until a frame was drawn; the walk draws one first. Ten mutations in `scripts/mutate-gates.cs` target the new guards, and the viewer mutation is re-pointed at the shared walk. In the harness, over the 21 mutations phase 1 reaches — those ten and every existing mutation that goes through the walk — each is killed by the test it names, none by the build or the wrong test, and each of the ten new assertions is the first to fail under its own. The focus test's five assertions were each made the first to fail by a mutation of their own, in scratch. The full run is phase 4's |
| 2 The drawn surfaces | S | done | Peers for the overview map, a `ScrollBar`, and for the connector gutter and both margins, each `Custom` — the margins' through `DiffMargin`, their shared base. None of the four has a theme, so `BNXQ1006` cannot see them, and a person acts on all four. The peer reading now covers every concrete control type the library defines — eleven, read with `GetTypes`, since `GetExportedTypes` misses the internal margins — and is renamed for it: `Every_control_of_ours_on_screen_is_a_control_element_of_its_type`. It also asks that a margin's parent in the control view be its pane, and found it was not: the text area's margin host, an `ItemsControl` whose peer is a `List`, stood between them in every pane. The host is marked `AutomationProperties.AccessibilityView="Raw"` in the library's own text-area theme, and the reading fails without the attribute and passes with it. The map, the gutter and both margins each hit-test into themselves at their centre with no change. Three more mutations: the requirement read from exported types only, the margins without their peer, and the host left in the control view. The attribute moves the DiffView rows' digest in `docs/theme-audit.md` and nothing else — every count unchanged, the compat dictionaries up to date — so the report is regenerated with `theme-audit` at the pinned 928. In the harness, over the 19 mutations that reach the two peer tests or the walk, each is killed by the test it names, none by the build or the wrong test, and each of the two tests' eleven assertions — the margin-parent one among them — is the first to fail under at least one |
| 3 Identities, `BNXQ1007` and `BNXQ1008` | M | done | An explicit `AutomationId` on every part plan 00026's *Identities* names: 35 in the five library themes, each beside its part's `Name` — the headers, the banner's action, the find bar and its eleven controls, the panes, the gutter, the map, the strip and its dismiss button — the margins' `LineNumbers` and `ChangeMarkers`, set by `DiffMargin`'s constructor, and the demo's three views. `DiffMenuItem.AutomationId` is new public API, falling back to the name of the entry's `Verb`; `DiffPaneMenu.Build` sets it on the `MenuItem` when there is one, and the four entries with no verb carry `Save`, `Revert`, `GoToRow` and `HideMinimap`. `BNXQ1007` gated over the library's markup with a derivation of its own — every concrete control type the library defines, each one the markup places covering an element there and the rest none — the stock names over a floor of 8 under their 15, and no findings: `Every_part_the_library_places_carries_an_explicit_automation_id`. The shared walk, read a third time, finds every id the markup declares exactly once within the part that owns it, its requirement anchored to `BNXQ1007`'s 35 and refused when empty; no control of ours but the view is on screen without an explicit id; and with the map, the headers and the strip switched off and the find bar closed it finds none of those parts, while it still finds the panes and the gutter: `Every_id_the_library_declares_is_found_once_within_the_part_that_owns_it`. Every surface's menu on both views — the five regions and the header — is opened by a right-click and read through UI Automation: each opens, each shows its entries, each entry carries an id and none twice: `Every_entry_of_every_menu_a_surface_opens_carries_an_id_unique_within_it`. `BNXQ1008` gated beside `BNXQ1004` — nothing skipped, a floor of 2 under the 5 controls in the library's fixed slots, no findings: `No_control_is_hidden_by_a_slot_of_no_size_alone`. `Each_view_is_found_by_its_own_explicit_id_while_it_is_the_one_on_screen` reads the demo's ids off the attached property first, because two of them equal the `x:Name` Avalonia would derive an id from; four scratch mutations each made one of its assertions fail. No API fixture reaches `DiffMenuItem`, so none moved — *Decisions* has it, beside the change to plan 00023's back end. Found while adding the mutations: *the derived element set is narrowed to templated controls* had matched twice since phase 1 repeated its `Where` — phase 2 moved the copy into `ConcreteControls` — a no-op the full run would have failed on and no subset selected; it is anchored on `GetExportedTypes` now. 19 mutations target the new guards. The ids move the DiffView rows' digest in `docs/theme-audit.md` and nothing else, regenerated at 928. The harness ran in full over the phase's commit rather than over a subset: all 105 mutations behave as declared — 101 killed by the test each names, 2 by the build, 2 green by design, none surviving, none a no-op, none killed by the wrong test and none aborted — and each of the 18 assertions the phase adds is the first to fail under one of its 19 mutations, the re-anchored templated-controls mutation killed as before. All 79 assertions in the gate files are tripped first by some mutation, with no `inert-at-pin` marker standing, and the tree is clean after it. A judge's pass over the phase found no fraud and three blind spots, each closed since: the off state is read on all three views, because the unified view hides its chrome through code of its own, with a mutation for that code; the menu test counts a surface the unified view has but gives nowhere to click as silent, where it had skipped it; and the two tests that draw frames assert a clean binding log, as `AGENTS.md` §5 asks |
| 4 The record | S | done | `AGENTS.md` §1 carries five contracts — the peers and their types, the pane's focus answers, the explicit ids and the part each is unique within, the raw margin host, and a part shown on request hidden through `IsVisible` — and §5 three test rules: a frame drawn before a hit-test, an id read off its attached property before any lookup, and a positive control beside every reading that asserts nothing wrong was found. The hosting guide gains *Finding its parts from a test or an agent*: the peers, the ids by part and scope, the view's id as the host's to give, what a hidden part looks like to a search, and how to act on what is drawn. `DECISIONS.md`: the hit-test lesson, sent to the XamlQuality session. `CHANGELOG.md`: the peers, the ids and `DiffMenuItem.AutomationId`. Open item 0b closes, and item 5 says plan 00023's back end finds DiffView's parts by id. The ids are pinned as well, on Brian's call once a judge's pass found that nothing asked which id a part has: `fixtures/automation-ids.txt`, which `Every_id_a_harness_searches_for_is_the_one_the_fixture_pins` compares with the code both ways — the templates' markup, the margins a new pane builds and every menu's entries, both panes now asked — with a mutation for each place an id is declared and one for a removal. The full `scripts/mutate-gates.sh` run over the pin's commit, the plan's last code commit, has 110 mutations as declared — 106 killed by a test, 2 by the build and 2 green by design, nothing unexpected — and all 81 assertions in the gate files tripped first, the pin's two among them, with no `inert-at-pin` marker standing. The suite, 706, passes in `en-US` and `de-DE`, healthy under `catch-crash --expect auto`; the trimmed publish has no `IL` warning. All five CI jobs green on PR #10's run `36746697113`, and the PR merged by rebase |

## The unified view's folds across a rebuild

Found beside the current block's border on 2026-09-28 and kept out of that fix, as open item 11:
with folding on, `InlineDiffView.ApplyModel` composed the pane's text for every new model and left
the previous model's folds on it — the pane's collapsed sections, the placeholder generator's line
ranges, the view's projection and the runs the reader had opened — so the next layout pass threw
and the pane stopped measuring. The side-by-side view has refolded on every model since plan 00013
phase 3; the unified view gained folding a phase later, refolding for a new document only in
`AttachPane`. `ApplyModel` now forgets the opened runs and resets the projection where the
controller does, and calls `RefreshFolds` last, after the text is composed — an order the
controller has no need of, since a build never touches its documents. `AGENTS.md` §7 has the
invariant.

| Done-when item | Result |
|---|---|
| The test fails without the fix | `FoldingOptionTests.A_unified_rebuild_keeps_the_option_and_forgets_the_runs_the_reader_opened`, over new sources and over `IgnoreCase`, red in both cases on the code as it stood — `c187541` with the fix for the current block's border on it — and first at its collector: *the dispatcher threw after the rebuild: Line 25 was skipped by a VisualLineElementGenerator, but it is not collapsed*, line 25 rather than 2 because the reader had opened the first run. The throw comes from a dispatcher job while the test awaits the build, and the runner reports that apart from the test, as a cleanup failure, so the test collects `Dispatcher.UIThread.UnhandledException` itself and asserts on it |
| Each part of the fix is load-bearing | 7 more mutations, restored by content, each case named with the assertion it tripped first: no refold, the forgetting and the reset kept (both cases at the collector); the opened runs carried over (both at the section count); the refold moved ahead of the composition (the option case at the collector, the sources case at the count); the pane never handed the projection (both at the border, and the border's own unified test); and the collector blinded with no refold, so the state alone must catch it (the option case at a hidden run's height, the sources case at the count). Two survive. Not resetting the projection first, as predicted: `RefreshFolds` recomputes it before anything reads it. And, not predicted, skipping the refold while there is no model: the unified view shows that state as an empty document, the collector saw nothing thrown across it, and the refold when the build lands restores the pane. Both stay, for parity with the controller |
| Found beside it | An edit under the editor's folds throws the same way before its re-diff lands — an inserted line, a copy or a revert — on `main` as much as here: open item 12, measured and kept out of this fix |
| Nothing else moves | The suite, 687 = 685 + 2, passes in `en-US` and `de-DE` under `catch-crash --expect auto`; the build is clean under `-warnaserror` |

**Both fixes landed together on 2026-10-01**, rebased from `c187541` onto `main` once plan 00026 had
merged. The rebase changed no line of either fix's source or tests — `git range-diff` moves only these
records, which kept both sides where plan 00026's entries had landed at the same places. On `main`'s
own sources the three border tests and both refold cases were red again; with the fixes the suite,
711, passes in `en-US` and `de-DE`, healthy under `catch-crash --expect auto`, and the full
`scripts/mutate-gates.sh` has 110 mutations as declared and all 81 gate-file assertions tripped first.
All five CI jobs green on PR #11's run `36870507585`.

## The current block's border under a fold

Found by hand on 2026-09-28: in the demo with *Show differences only* on, F7 selected a change that
a fold had moved up to just under its placeholder, and the current-block border was drawn around two
unchanged `}` lines further down — where the block would sit with nothing folded. The border was the
one drawing left that turned a model row into a pixel by multiplying: plan 00013 had routed the
connector, the map and both scroll-tos through `RowProjection` and taken in-pane drawing to be
fold-safe, which it is wherever a visual line is read and was not here. The presenter now carries
the projection, `DiffPanePresenter.Projection`, assigned beside the pane's collapsed lines by
`DiffBuildController.RefreshFolds` — so the editor and plan 00021's viewer both — and by
`InlineDiffView.RefreshFolds`, and the border is placed through it. `AGENTS.md` §6's two rows now say
the same thing; `DECISIONS.md` records the drift from plan 00013.

| Done-when item | Result |
|---|---|
| The tests fail without the fix | 3 of 3 new tests red on `c187541`, each at its first block and each with the same two numbers: the border at 351.08 px where the block's first row is at 17.55 — model row 20 against visible row 1. `RowProjectionWiringTests.The_current_blocks_border_is_drawn_at_its_visible_rows_not_its_model_rows` and `The_viewers_border_is_drawn_at_its_visible_rows_not_its_model_rows` walk all four blocks of the folding pair in both panes, so a pane's block top lands on text and on padding; `The_unified_views_border_is_drawn_at_its_visible_lines_not_its_unfolded_ones` walks them over unified lines. All three read the expected top off the height tree, per `AGENTS.md` §5 |
| Each part of the fix is load-bearing | 6 mutations, each killed by exactly the tests it should be: the border at the model's rows again (all three); the controller not handing its panes the projection (the editor's and the viewer's); the unified view not handing its pane it (the unified one); only the left pane handed it (the editor's and the viewer's); the row above the block projected instead of its first (all three, and both unfolded border tests); and the presenter discarding what it is handed (all three). Two equivalent mutants survive, as predicted: counting the end on from the first row instead of projecting it, because a fold never hides a row of a change; and a setter that never invalidates, because `SetCollapsedLines` redraws straight after it |
| The demo shows it, and shows it gone | By hand on this box's XWayland display, per `AGENTS.md` §9, on the bundled pair with `--edit right` and *Show differences only* on: F7 twice, to the insertion just under the first placeholder, drew both borders four rows down around `_name = name;` on `ec61a10`, and around the insertion with the fix over `191d62e` |
| Nothing else moves | The suite, 685 = 682 + 3, passes in `en-US` and `de-DE` under `catch-crash --expect auto`; the build is clean under `-warnaserror`; `mutate-gates --guards` is clean |

## Plan 00028 phases

| Phase | Size | Status | Notes |
|---|---|---|---|
| 0 The pins and the renames | S | done | Both pins at `2026.3.928`, not the plan's 925 — `DECISIONS.md` has why. Every rule id renamed in current text, 49 of them across the tests, `scripts/mutate-gates.cs`, `scripts/xq1004-skips.*` and `AGENTS.md`; plan 00025's records keep theirs. Re-read over `main` with plan 00029 on it, as the plan's risks ask, and it reads as the plan measured: the build clean under `-warnaserror`, AssemblyQuality's `[RequiresUnreferencedCode]` raising nothing in the test build; the suite red on exactly `TemplatePartTests` — its expected skips no longer hold `DiffBuildController` — and `GridSlotTests` — `BNXQ1004` inspects 0 against a floor of 12 — in `en-US` and `de-DE`; `docs/theme-audit.md` unmoved |
| 1 `BNXQ1003` | XS | done | The expected skips narrow to `DiffPaneHeader` and `DiffStatusStrip`; the controller-part assertion retires with `PartsNamedIn`, `HostsOfTheController` and `PartConstantsOf`, the rule doing that work itself from 925. The viewer-constant mutation deleted and its theme-side twin added, the controller's mutation now killed by the findings assertion — `DECISIONS.md` has why. Re-read at 928: 47 inspected, no findings, the two expected skips. `TemplatePartTests` green, and the harness's template-part mutations each killed by the guard they name, the twin among them |
| 2 `BNXQ1004` on its new guard; `BNXQ1005` declined | S | done | `GridSlotTests` floors the grid children the scan holds — 37, counted in the test beside the floor as direct element children of a `Grid` that are not property elements — instead of `Inspected`, which reads 0 from 925 on a clean repository. The `Skipped` guard is live at 928 and loses its `inert-at-pin` marker; a mutation of its own proves it. `scripts/xq1004-skips.*` are removed, with the harness hint that named them and `AGENTS.md` §5's sentence, and open item 8 closes. `BNXQ1005` stays unadopted: it inspects nothing here. `GridSlotTests` green; in the harness the overflow, the unevaluable size and the markup-free ground each trip their own guard first — findings, `Skipped`, the new floor — and `--guards` reports no marker |
| 3 AssemblyQuality | S | done | `BNAQ1002`'s stock control, `StockLeakControl`, a public `JsonNode` member the adopted instance reports; `BNAQ1004` adopted with `IncludingInternalTypes()` over both shipped assemblies — a floor of 50 on each, a findings assertion on each, and an internal standing control, `ShadowControl`, under a `System` segment nested where nothing resolves through it, named rather than referenced so a mutation that moves it still compiles; `NamespaceConventionTests`' shadowing test retired, its prefix test kept. Re-read at 928: `BNAQ1004` reads 140 types in `DiffView.Core` and 266 in `DiffView.Avalonia` — 264 at `c465c65`, the two more being plan 00029's internal types — with no findings. In the harness each of the seven new mutations trips the guard it names first: the two planted shadows each assembly's findings assertion, the two blinded scans each assembly's floor, the rule reading public types only and the control moved out of its segment the control's assertion, the silenced stock control its own; every other `BNAQ` mutation is killed by the test it names. They also found `LeakControl`'s assertion unguarded. From 925 a prefix nothing uses fails at the `Inspected` floor rather than there, and the mutation that reaches it instead — the DiffPlex control silenced — **survived**: the anchor was `nameof(LeakControl)`, and `StockLeakControl` contains that name. Both controls are anchored by their qualified names now, and that mutation is killed at `LeakControl`'s assertion (`DECISIONS.md`) |
| 4 The record | S | done | `AGENTS.md` §5: two controls read by one scan are anchored by their qualified names. `DECISIONS.md`: what the plan kept, adopted and declined, and the one figure that moved — `BNAQ1004` reads 266 types in `DiffView.Avalonia` over `main`, not the plan's 264. `CHANGELOG.md`: the plan's two entries. This file: open item 7 closes, as item 8 did in phase 2. The full `scripts/mutate-gates.sh` run on `6fa8304`: 73 mutations as declared — 69 killed by a test, 2 by the build, 2 green by design, nothing unexpected — and all 50 assertions in the gate files tripped first, with no `inert-at-pin` marker standing. The suite, 682, passes in `en-US` and `de-DE`, healthy under `catch-crash --expect auto`; `--guards` clean; the trimmed publish without an `IL` warning. All five CI jobs green on PR #8's run `36504938489`: Windows and macOS run 618 — the suite less the 64 frame cases that are Linux's baselines — so `BNAQ1004`'s gate passes over each platform's own runtime facades, the one platform risk the plan named |

## Plan 00029 phases

| Phase | Size | Status | Notes |
|---|---|---|---|
| 1 The library's two seams | S | done | `DiffViewLogCategories.Interaction`, and `DiffViewLog.PaneClick`, `PaneSelection` and `FoldOpened`, at `Debug`. The presenter reads which surface a click landed on at the **press** and writes the gesture at the release: the text area captures the pointer on a press it takes, a click in the change-marker column among them, and every event after that names the text area as its source — found by the test that asserts the markers' line, not by reading. Every fold opening, placeholder, find or command, goes through one `OpenFold` in the controller and in the unified view. `InteractionLogTests`, six cases, each red first; ten mutations, each killed by the test that names it — among them the selected text leaking, a line written during the drag, and each line at the wrong level |
| 2 The demo | S | done | `ActionLog`, built by the demo's window once its own menu entries are in: the machine by host name, the window as it opens and after a resize rests, each choice from the demo's menu with its path and the state it left, each command by name and where it came from — the keyboard, only while a view holds it, or a menu named by the surface it opened on — with the selection a copy acted on, each copy a pane asked for, and each edit once it has rested for half a second, on the view's clock. `DemoLogging` writes `DiffView.Interaction` at `Information` and every other category as it comes. Found by the tests, not by reading: Serilog quoted every string value in the library's interaction lines — `click "in the text at" "3:4"` — which the library's tests, formatting through `Microsoft.Extensions.Logging`, could not see, so the three templates now mark their string holes `:l`; the demo's own *What did I click?* entry was added after the action log had wrapped the menu, and went unlogged; and a menu item raised by hand is never toggled, because Avalonia's `DefaultMenuInteractionHandler.Click` toggles and then raises `Click` — the test presses Enter on the item instead. A summary phase 1 stranded on `PaneClick` is back on `Pane`. `DemoActionLogTests`, eleven cases; 30 mutations, each killed by the test that names it. Not reached by the suite: the scaling hook, a headless window being always at 1, and `Program`'s call that writes the machine — both for phase 3's pass by hand |
| 3 The record | S | done | `AGENTS.md` §1 (the category's one switch; `:l` on the interaction templates' string holes), §5 (`DemoLogging.ResetForTesting`), §6 (a gesture read at the press and written at the release; every fold through `OpenFold`) and §9 (read the demo's log first; `ActionLog` built after the window's own menu subscriptions; mutter's own override windows); the hosting guide's **Logging** paragraph; `CHANGELOG.md`; `DECISIONS.md`, eight sections. Two passes by hand on this box, each read back from the demo's log. The first read back wrong for two of its five steps: a click on a copy arrow, over a selection, written as that selection again, and a click on a fold's placeholder written at a caret the placeholder had not moved — the release handler wrote what a gesture found rather than what it did. Fixed, with three `InteractionLogTests` cases red first and six mutations. The second read back as driven — the host, the window, *Show whitespace → on*, `selected 1:1–3:5`, the copy and the edit it made, *Show differences only → on*, `Fold opened: rows 25–32` and then the click on its placeholder at the placeholder's line, the right-click at its line, `Command NextChange` — but for one line: Escape, pressed to dismiss a context menu with no find bar open, written as `Command CloseFind`. Avalonia tries a view's key bindings before it raises the key event and marks the key handled only when a command ran, so a chord is now written only when it arrives handled; asking the command whether it can run was tried first and comes too late. Red first, five mutations. 682 in `en-US` and `de-DE`, healthy under `catch-crash --expect auto`; `scripts/mutate-gates.sh` in full on the last code commit: 60 killed by a test, 2 by the build, 2 green by design, nothing unexpected, 44 of 45 guards tripped first and the 45th inert at the pin. Found and left for a change of its own: under a fold, the current-change border is drawn at the unfolded rows, because `DiffLineBackgroundRenderer` multiplies the row by the line height, which `RowProjection` exists to replace. The Avalonia and driving lessons went to the XamlQuality session (§8), delivery unconfirmed |

## Padding lost behind AvaloniaEdit's glyph generator

Found by hand on 2026-09-28: in the demo with *Show whitespace* on, the copy arrow for a one-sided
block sat on top of the next line's number, and every row below it had slipped against the other
pane. The arrow was drawn where the padding should have been; the padding was never built. The text
view's constructor creates AvaloniaEdit's single-character generator before a pane adds any of its
own, and where two generators want one offset the first to build an element with a length takes it.
A padded line that began with a character that generator draws — a space or a tab while whitespace
shows, a control character always — therefore lost its padding to the glyph. The padding generator
is now inserted first; having no length, it displaces nothing there. `AGENTS.md` §1 carries the rule.

| Done-when item | Result |
|---|---|
| The demo shows it, and shows it gone | By hand on this box's XWayland display, per `AGENTS.md` §9, on the default pair with `--edit both`: turning *Show whitespace* on lost left line 12's padding row and right line 20's five, while the rows on empty lines stayed. With the fix, the same steps keep all of them, and both panes end on the same row |
| The tests fail without the fix | 4 of 4 new cases red on the unfixed code, each on the padding it names: left line 12 of the demo's pair with whitespace shown before the load and after it, and line 2 of a pair led by a tab and of one led by a form feed — the last with whitespace hidden, which is how the control-character half had been latent all along |
| Nothing else moves | The suite, 626 = 622 + 4, passes in `en-US` and `de-DE` under `catch-crash --expect auto`; the build is clean under `-warnaserror` |

## Plan 00025 phases

| Phase | Size | Status | Notes |
|---|---|---|---|
| 0 The pin | S | done — `eb711be` | `XamlQuality` `2026.3.920` → `2026.3.924`; `docs/theme-audit.md` regenerated, the ClaudeForge row at the predicted `b7ea0ec438c5`; `.gitignore` ignores everything under `reference/` but its three versioned files. Suite 613 |
| 1 The a11y gate | M | done — `2499b7e` | `XQ1002` over an element set derived from the assembly, one adopted instance for findings and per-name coverage, the markup cross-check, both subjects floored and accounted, and the runtime walk over four states; the header automation names in all eight locales; the demo's menu bar named. `docs/theme-audit.md` regenerated a second time, for the two themes' new bindings. Suite 615 |
| 2 Template parts | XS | done — `2e6f046` | `XQ1003`, 34 inspected against a floor of 20, and the expected `Skipped` pair. Suite 616 |
| 2b Fixed grid slots | XS | done — `707dde4` | `XQ1004`, 22 inspected against a floor of 12, its `Skipped` guard marked `inert-at-pin`. Suite 617 |
| 3 Surface and layering | S | done — `afeb954` | `AQ1002 ["DiffPlex"]`, `AQ1003 ["Avalonia"]`, the nuspec dependency gate, and `AssemblyQuality 2026.3.922`. Suite 620 |
| 4 `AQ1001` | S | done — `f99aa4d` | The token before the options in `Build` and `Find` — breaking — across 71 call sites in 17 files, and the gate with its standing control. Suite 621 |
| The mutation harness | — | done — `2b5d468` | `scripts/mutate-gates.{cs,sh,ps1}`, `scripts/xq1004-skips.{cs,sh,ps1}`, `catch-crash --expect auto`, the concurrent pipe reads, CI's `--guards` step and `AGENTS.md` §5 |
| 5 The record | S | done — `b938fb4` | This file, `DECISIONS.md` and `CHANGELOG.md` |

## Plan 00025 verification

| Done-when item | Result |
|---|---|
| Every phase stands alone | Each commit built with `-warnaserror` and passed the whole suite on its own: 613, 615, 616, 617, 620, 621 |
| Every guard can fail | A full harness run on the pushed tip: 61 mutations as expected — 57 killed by the test they name, 2 by the build as `AVLN1001`, 2 green by design — and all 44 assertions in the gate files accounted for, 43 tripped first and 1 inert at `2026.3.924` |
| The standing half runs in CI | `Mutation-harness guards` passed on `ubuntu-latest` on its first run |
| `Build & Test (ubuntu-latest)` agrees | Yes, 621 of 621, and so do `Culture Leg (de-DE)` and `Trim Check`. Locally the suite passed in `en-US` and `de-DE` alike |
| Windows and macOS | Red, as the plan expected, on defect C's 66 — and Windows on one more: defect A's CRLF remainder, which this plan's first CI run found |
| The transcription is faithful | The pushed tip differs from the scratch branch the phases were proven on only in `main`'s own records, this file's phase marker, one folded `AGENTS.md` statement, and the harness printing a build error's whole line |
| Merged | Rebase-merged by admin on 2026-09-24 — `main`'s ruleset allows only squash and rebase, and two required checks are red — so each phase is its own commit on `main`; the merged tree is the pull request's plus `main`'s own §9 commit, and nothing else |

## The three CI defects

Written in *Resume* while they were live, and moved here when they stopped being news. This
repository got a remote and a first CI run during plans 00021–00025, and the first execution of the
workflow plan 00018 had written dormant found three defects that had been green on this machine for
twenty-three plans — two of them invisible from a developer checkout by construction. `main` has
been green on all five jobs since run `36089558680`, which was the first time that was true
anywhere.

| Defect | Where | State |
|---|---|---|
| **A** — `docs/theme-audit.md` stale on CI | was all four test jobs | ✅ **Retired 2026-09-24**: `XamlQuality 2026.3.924`'s rooting fix on Linux and macOS, and on Windows reference clones checked out LF |
| **B** — `PackagingTests` packed a configuration the suite never built | all four test jobs | **Fixed**, plan 00024 phase 1 — the one of the three that leaves a standing rule, *Resume* above |
| **C** — 66 rendering tests failed | Windows and macOS only | ✅ **Retired 2026-09-24** by plan 00024 phase 3: the 64 frame cases are Linux's baselines, filtered elsewhere and counted, and the two pixel measurements read coverage |

Plan 00024's *phases* and its two *verification* tables below are where each was fixed and what the
fix was proven against; defect B's is the one that shows the fix proven in both directions before it
was committed.

⚠ **The red `Culture Leg (de-DE)` was never a localization defect.** It failed **1 of 613** — the
same defect-A test as `ubuntu-latest` — and passed on PR #1, 621 of 621. The leg's name invites the
wrong conclusion; nothing in it was about German.

**Defect A is the one worth reading about**, because the shape of it is the lesson. The theme
audit's content digest hashed each file's path *relative to the configuration's own directory*
alongside its bytes. ClaudeForge resolves to a **sibling checkout** on a developer machine
(`../cl/ClaudeForge/src`) and to a **fetched copy** on CI (`reference/ClaudeForge/src`) — a
both-spellings form the audit's `paths` explicitly supports. Same 43 files, same pinned commit,
clean worktree, every count in the row identical; only the digest moved. It could never have passed
in both places. The method's own summary is the indictment: the report changes *"whenever a pin bump
changes what was audited, and only then."*

It took **three days and three measured, dead hypotheses** to find, and then one artifact upload to
see. That upload is the other half of plan 00024 phase 1: CI wrote `theme-audit.received.md` and
threw the runner away, so the failure named a file nobody outside the runner could read. With it
kept, the diff was **one line**.

**The fix is upstream and merged**, in `Bennewitz.Ninja.XamlQuality` — the audit moved there on
2026-09-20 and DiffView consumes it. Both digest call sites root at the deepest directory the
scanned files share, which is a property of the audited set rather than of the machine. The value
predicted for this repository, computed from the same 43 files, was **`b7ea0ec438c5` in both
layouts**, where it was `0ef898b7243a` here and `f95218bc267e` on CI.

✅ **Confirmed 2026-09-24, against `XamlQuality 2026.3.924`: the regenerated row read exactly
`b7ea0ec438c5`, and nothing but digests moved.** Six changed — the three theme rows, DiffView and
its colour-blind twin sharing one value as they should, both AvaloniaEdit themes, Fluent controls,
and ClaudeForge. That the *prediction* held is what makes the diagnosis complete rather than merely
a report that moved: a different value would have meant the root cause was only partly understood.

⛔ **And then Windows.** PR #1's first run (`36083597792`) had `windows-latest` still failing the
drift test, on exactly the rows whose files come from checkouts cloned on the runner; DiffView's own
two rows, pinned LF by `.gitattributes`, matched. The digest hashes raw bytes, and a Windows runner
checks text out CRLF. Proven by arithmetic on the one-file row: *AvaloniaEdit Fluent theme* hashes
to `60346377b215` as LF — the committed value — and to `63465b5f74f7` as CRLF, exactly Windows'. The
rooting fix was right and incomplete: a digest that describes *what* was audited must not see line
endings either. Reported to XamlQuality on 2026-09-24 with that evidence. **Fixed twice over**:
DiffView's reference clones now check out LF on every platform, so Windows audits the pinned
commits' own bytes, and XamlQuality's digest reads a CRLF pair as LF (its #22, in `2026.3.925`,
which this repository pins from plan 00028 on).

## Plan 00024 phases

| Phase | Size | Status | Notes |
|---|---|---|---|
| 1 Two fixes and one question | S | done | `PackagingTests` names the configuration it packs; both test jobs keep what the gates rejected. Ended with defect A **diagnosed**, which is what it was for |
| 2 Defect A | S | done | Folded into plan 00025 phase 0 for Linux and macOS; on Windows by reference clones checked out LF, in phase 3 |
| 3 The rendering split | M | done | `[LinuxBaseline]` filtered away from Linux and counted by CI; the two pixel measurements re-derived as coverage against every platform's readings |
| 4 The record | S | done | `DECISIONS.md`, this file and the resume anchor. All five jobs green on run `36089558680` |

## Plan 00024 phase 3 verification

| Done-when item | Result |
|---|---|
| A skipped snapshot is visibly skipped | Windows and macOS list, in a step of their own, the 64 frame cases they filtered out, by name; the runner's summary alone would say nothing |
| The two measured assertions hold at their new bound | On all three platforms, from readings each platform measured itself; and each fails below its bound — a glyph shifted a pixel either way (0.78 and −1.22 px against 0.5), and a middle dot (4.79 against 6.0) |
| The existing tests | Green on all five CI jobs for the first time, run `36089558680`: ubuntu and the culture leg run 621, Windows and macOS 557 plus the 64 they list |
| Defect A on Windows | The drift test passes there; simulated here first, under a global `core.autocrlf=true`: the old clone carried 385 CR bytes in one file and failed, the new one carries none |

## Plan 00024 phase 1 verification

| Done-when item | Result |
|---|---|
| Defect B fixed | `dotnet pack` defaults to Release; the suite builds Debug; `--no-build` then read a `bin/Release` that on this machine was populated by plans 00018 and 00019 and on a clean checkout does not exist. The configuration is now read from `AssemblyConfigurationAttribute` rather than hardcoded, so it stays right if the suite is ever run in Release |
| The packaging check packs what was built | **Proven in both directions before committing.** Deleting `bin/Release` locally reproduced CI's `NU5026` naming the same missing `DiffView.Core.dll`; after the fix it passes with still no packable `.dll` under `bin/Release`, so the flag and not stale output is what made it green |
| A red CI run stops being a dead end | Both test jobs upload `docs/*.received.md` and `tests/**/*.received.*`. Gated on `failure()` rather than `always()`: on a green run those paths do not exist, and a step that loudly uploads nothing every time is one that gets deleted by whoever tidies next |
| Defect A diagnosed | **One-line diff.** Committed `0ef898b7243a` against CI's `f95218bc267e`, every count identical — 43 files, 1852 keys, 210, 1109. Then both values reproduced from those same files by changing nothing but the path prefix, `../cl/ClaudeForge/src` against `reference/ClaudeForge/src`. Three earlier hypotheses were measured and dead: the pins resolve exactly, the committed report was not merely unregenerated, and `XamlFiles` already sorts ordinally |
| The suite | ubuntu and the culture leg went from 2 failures to **1**; Windows and macOS keep defect C's 32 |
| What it cost to find | Three days. The artifact upload is worth more than the fix beside it: the diff was available on the first run after it existed |

## Plan 00023 phases

| Phase | Size | Status | Notes |
|---|---|---|---|
| 1 `catch-crash` | S | done | `scripts/catch-crash.cs` plus `.sh` and `.ps1` wrappers, following the `gen-locale-review` convention. Re-runs the suite until it catches an abort and keeps that log; `--check <log>` judges a captured one and runs nothing, which is what makes it testable through its real command line. Two fixtures under `fixtures/test-runs/`. 3 tests, 2 of 2 mutations killed |
| 2 The driver, X11 only | M | done | `scripts/drive-demo.cs` plus `.sh` and `.ps1` wrappers: `launch`, `window`, `key`, `click`, `mark`, `popup`, `geometry`, `capture` and `hover`, chained with `then`, over an X11 back end that discovers its display, its cookie and the checkout. `--parse`, `--parse-children` and `--parse-info` run nothing, which is what makes it testable through its real command line; three fixtures under `fixtures/x11/`, captured under `de_DE.UTF-8`. It reproduces the three scratch capture scripts pixel for pixel on one running demo, and found on the way that tooltips can be driven here after all (`DECISIONS.md`). 10 tests, 12 of 12 mutations killed |
| 3 `run-demo --detach` and the locale tool | S | done | `--detach` on `scripts/run-demo.sh` and `-Detach` on `run-demo.ps1` hand off to the driver's `launch`, so there is one launcher (`DECISIONS.md`); tried from outside the checkout, in `ja-JP`, and through `pwsh` with `--viewer`. `scripts/measure-menu-width.cs` plus `.sh` and `.ps1` wrappers, beside `gen-locale-review`, taking its widths from `Wcwidth` (Brian, 2026-09-29): its report is the Python's line for line but for one space the Python's own header disagreed with, and `--columns <text>` gives one text's width. 5 tests, 3 of 3 mutations killed |
| 4 The Windows back end | M | done | Written and measured in a session on a Windows machine (Brian, 2026-10-01), because UI Automation only runs on one — the plan's risk row assumed it would be written on Linux against a vocabulary, and it was not. `System.Windows.Automation` through `scripts/drive-demo-uia.ps1`, `SendInput`, `PrintWindow`; parts addressed by `AutomationId` as a path whose each step is unique within the step before it, and the flag is `--id` rather than the plan's `--name` (`DECISIONS.md`). A PNG is written by hand so the driver takes no dependency, proven against GDI+. **Every verb was run against the running demo**, which is also the first reading of DiffView at the UI Automation layer that plan 00026's acceptance test owed. Two guards the plan did not ask for, each from a measured false success: a click that would land on another window is refused, and a chord is refused unless the demo holds the keyboard. 14 tests, the chord cases proven able to fail; suite 677 on Windows = 727 less the 64 Linux baselines plus these 14 |
| 5 The record | S | done | This table, the verification below, `AGENTS.md` §9 rewritten around the verbs with the platform split made explicit, four `DECISIONS.md` entries — the `--id` spelling, the refuse-rather-than-raise rule, the PowerShell reader, and why macOS stays unwritten — `CHANGELOG.md`, and open item 5 closed. `docs/ui-automation-notes.md` stages what was measured on both platforms for XamlQuality's two documents, sent to that session 2026-10-08 (`AGENTS.md` §8); it becomes a pointer once they land there |

## Plan 00023 phase 1 verification

| Done-when item | Result |
|---|---|
| The judgement is not a grep | Six clauses: a non-zero exit, a missing summary, an outcome that is not `Passed`, any failure, counts that do not close, and a total short of `--expect`. **The outcome clause is the load-bearing one** — an aborted host says `Failed!` while reporting `failed: 0`, and no arithmetic over the counts alone can see that |
| An aborted run is refused | Green, and **red when the outcome clause is removed** — with it gone the reconstructed abort reads as healthy, because 412 + 0 + 0 = 412 closes perfectly |
| A complete pass is accepted | Green against a **real captured run** of all 676, absolute paths normalised so the fixture is not machine-specific |
| A short run is refused | Green via `--expect`, and red when that clause is removed |
| The fixtures are honest about what they are | `healthy.log` is captured. **`aborted.log` is reconstructed and its header says so** — the abort is intermittent and no log of one was kept when it was first seen, so every element comes from the recorded signature: exit 134, the host exiting unexpectedly, `Failed!`, `failed: 0`, 412 of 676. A real one replaces it if ever caught |
| The tool is tested through its real interface | The tests shell out to `dotnet run scripts/catch-crash.cs -- --check`, not to a shared type — the `LocaleReviewTests` principle that a gate re-deriving its subject from the code that produced it tests very little |
| New tests proven able to fail | 2 of 2 mutations killed. **The harness itself had to be fixed first**: it judged a mutation by `failed: 0` being absent from the output, which a failing run contains for other reasons, so it reported a killed mutation as survived. The exit code is the oracle now — the spike's lesson that a tool filtering its own input can under-report, relearned |
| The suite | 679 = 676 + 3, no existing test edited; build clean under `-warnaserror` |

## Plan 00023 phase 2 verification

| Done-when item | Result |
|---|---|
| It reproduces what the scratch scripts captured | On one running demo, each scratch script and then the driver's verbs: the View menu, 413×957 at the same origin, and the pane's context menu, 393×434, **identical pixel for pixel**; so are the change marker's and the line number's tooltips. The plan named the scratch PNGs as the oracle; two captures of the same demo moments apart are the stronger form of it |
| `hover` fails on X11, as the old script did | **It does not, and neither does the old script.** Ten trials of ten raised the tooltip, the old script's among them — the recorded finding did not reproduce, at the same Avalonia version (`DECISIONS.md`) |
| It survives a non-English desktop | `xwininfo` is not localized — measured: no gettext import, and its `de_DE.UTF-8` and `C` reports byte-identical — so its labels are read, and the fixtures are `de_DE.UTF-8` captures |
| The root's children are read by shape, not by title | Against a captured listing one of whose lines carries a hostile title — a geometry, a position, a colon and quotes — that line's window is the one its end gives, and every child the listing declares is read |
| Nothing assumes a uid, a display or a repository path | The driver discovers all three, and a gate over `scripts/` fails on each of seven planted assumptions |
| The verb parser round-trips | Every verb and both target forms print canonically and read back to the same lines; six malformed chains are refused as usage, each naming what is wrong |
| New tests proven able to fail | 12 of 12 mutations killed, each by the test it names and by no other |
| Driven for real | `launch` survives the turn in a session of its own; `key F7` reached the demo, whose log wrote `Command NextChange from the keyboard`; a click outside the window and a click by name are refused; the demo closed by the pid `launch` recorded |
| The suite | 692 = 682 + 10 in `en-US` and `de-DE`, healthy under `catch-crash --expect auto`, no existing test edited; the build clean under `-warnaserror` |
| Scratch cleared | `capture-menu.sh`, `capture-topmenu.sh` and `capture-tooltip.sh` deleted |

## Plan 00023 phase 3 verification

| Done-when item | Result |
|---|---|
| The exit-144 launch is a flag on the script that already exists | `scripts/run-demo.sh --detach`, from outside the checkout and in `ja-JP`, and `pwsh run-demo.ps1 -Detach -Extra '--viewer'` each returned with the demo's window up and the demo in a session of its own — its session id its own pid — the pair and the flags passed through; each closed by the pid it printed |
| One launcher, not two | `--detach` runs the driver's `launch`, and the pair and the flags are all `run-demo` adds to it |
| The locale tool is ported beside `gen-locale-review` | Its report and the Python's differ only in the ratio column, which the Python padded to one column fewer than its own header: German at 100% of English's widest entry and Portuguese and Spanish at 117%, the figures of 2026-09-13 |
| A CJK glyph is two columns | Pinned through `--columns` on the Python's own example, `前後を含めて差分表示` at 20, and on Hangul, Latin and the ellipsis; and the report's CJK rows exceed their longest entry counted in characters |
| New tests proven able to fail | 3 of 3 mutations killed: every character one column, a locale left out of the report, and a report counting characters while `--columns` does not |
| The suite | 697 = 692 + 5 in `en-US` and `de-DE`, healthy under `catch-crash --expect auto`, no existing test edited; the build clean under `-warnaserror` |
| Scratch cleared | `launch-demo.sh` and `measure-menu-width.py` deleted |
| CI, for phases 2–3 together | All five jobs green on PR #9's run `36572803768`. Windows and macOS run 633 — the suite less the 64 frame cases that are Linux's baselines — so the fifteen new tests pass there on their first run, each script compiled by `dotnet run` and `Wcwidth` restored on the runner |

## Plan 00023 phase 4 verification

Measured 2026-10-08 on Windows 11 Pro 26200, .NET 10.0.401, Avalonia 12.0.0, PowerShell 7.6.6, at 96
DPI — against the demo, running.

| Done-when item | Result |
|---|---|
| The back end is written where it can be proven | In a session on the Windows machine, per Brian's call of 2026-10-01. The plan's risk row — *the Windows back end is written on Linux against a vocabulary* — does not describe what happened, which is why the row about what it cannot verify no longer applies |
| Parts are addressed by `AutomationId`, scoped | A path whose each step is unique within the step before it: `SideBySide` found in the demo's window, `LeftPane` in the view, `LineNumbers` in the pane. The reader scopes to the process's windows as `TreeScope.Children`, then descends inside one — never `RootElement` with `TreeScope.Descendants`, which walks every application on the desktop |
| **The first reading of DiffView at the UI Automation layer** | Which plan 00026's acceptance test owed and no run had ever made. Every peer is a control element of the type `AGENTS.md` §1 declares — the view `Group`, the panes `Edit`, the headers `Header`, the gutter and both margins `Custom`, the map `ScrollBar`, the strip `StatusBar` — each found by the id `fixtures/automation-ids.txt` pins, with true bounds |
| A part switched off is absent, and says so | With the unified view, the viewer, the find bar and the banner's action off, a search for each found nothing while every visible part resolved — the hosting guide's *a part that is not on screen is not in the tree*, observed from the consumer side. The driver's error says a part switched off looks exactly like a missing one |
| Every verb runs | `launch`, `window`, `geometry`, `capture` (the demo and a popup), `click` by coordinate and by id, `mark`, `popup`, `key`, `hover`. A right-click opened the pane's context menu as a top-level window of its own, found by the mark/popup diff exactly as under X11 |
| `key` works | `ctrl+f` opened the find bar, proven by `SideBySide/FindBar/FindQuery` going from absent to present in the automation tree. ⛔ **It needs a `click` before it on a window nobody has touched**: holding the foreground is not the same as having something focused inside, and a chord sent into that gap does nothing at all — measured twice, and it reads as "synthetic input does not work here", which is the expensive wrong conclusion |
| `hover` works, which the plan hoped rather than knew | The plan committed `hover` on the argument that `SendInput`'s real pointer input *plausibly* produces the dwell a tooltip waits on where `xdotool`'s motion did not. It does: hovering a pane's line-number margin raised a 161×35 tooltip window reading *Line 15 · right line 18*, captured through `capture popup` and read back |
| A click that would land elsewhere is refused | Measured the expensive way first: with the demo behind another application's window, every click went into that application and the driver reported success. `WindowFromPoint` plus `GetAncestor(GA_ROOT)` now refuses and names what is in the way — and it caught the Edge window that arrived over the demo mid-pass |
| A chord is never typed into someone else's window | `key` refuses unless the demo actually took the foreground, checked through `GetForegroundWindow` rather than trusted from `SetForegroundWindow`, which Windows refuses for a process that does not already hold the foreground |
| The driver does not raise the demo | By decision (`DECISIONS.md`), because raising it over the person's work takes their clicks, and raising before clicking a menu entry light-dismisses that menu so the click lands underneath |
| Capture is honest | `PrintWindow` **without** `PW_RENDERFULLCONTENT` returns an entirely black frame for an Avalonia window and reports success — mean grey 0, brightest pixel 0; with the flag, mean 46.8 and brightest 250 on the same window. The same false green as the X11 black frame by an unrelated route, so `capture` passes the flag and checks the pixels regardless. `PW_CLIENTONLY` beside it makes a capture the client area, 1100×720 for a window whose frame is 1116×759, so a coordinate means the same thing as it does under X11 |
| No dependency is added to get a PNG | Hand-written: `ZLibStream`, a CRC-32, one unfiltered scanline per row, colour type 2. Verified by decoding with GDI+ — 24-bit PNG, right dimensions, right way up, right channel order — and by looking at the frames |
| Coordinates survive a scaled display | The process declares itself per-monitor DPI aware (`Native.PerMonitorAwareV2`) before reading a rectangle; unaware, Windows answers `GetWindowRect` in virtualised coordinates past 100%. ⚠ **Not provable here** — this machine reports 96 DPI, so the guard is reasoned from the documented behaviour and the first scaled display is what will test it |
| New tests proven able to fail | 14 tests, driven through the real command line as the rest of `DriveDemoTests` is: the chord parser, the element reader over two fixtures under `fixtures/windows/`, and the `--id` form through the canonical round trip. Proven by dropping the extended-key flag — which is what tells the arrows from the numeric keypad — and watching `ctrl+Down` go red first |
| The suite | **677** on Windows = Linux's 727, less the 64 frame cases that are Linux's baselines, plus these 14. `dotnet build -warnaserror` clean. No gate file changed, so no `scripts/mutate-gates` run is owed |
| CI | All five jobs green on PR #16, runs `37803413441` and `37803422481` on `db910c5`. ⚠ The first push's macOS job failed on `EditUnderFoldTests.A_revert_after_a_same_line_edit_leaves_each_fold_over_the_lines_it_covered` — plan 00031's, not this phase's — and the **same commit passed on another run**, so it is intermittent. Its own item is below |
| The CI-green record on the branch before the merge | **Not done, deliberately**, where PRs #8, #9, #11 and #13–#15 did it: that record lives in this file, and a background session was rewriting this file's resume at the time. The run numbers are in the row above, and this phase carries them instead |
## Plan 00022 phases

| Phase | Size | Status | Notes |
|---|---|---|---|
| 1 The three toggles | M | done | `ShowHeaders`, `ShowStatusStrip`, `ShowBanner` on both views, defaulting on. Headers and strip through one `ApplyChromeVisibility` per view, called from both paths; the banner through a disjunct in `:banner-none`, because a code write would outrank its style permanently. `InlineDiffView` gained the `HeadersPart` it had always named in its theme, plus `BannerPart` and two internal accessors on both views. Three demo View-menu entries. 15 tests, 12 red first; 7 of 7 mutations killed |
| 2 The record | S | done | `AGENTS.md` §6 ×3 and a sentence making §7's purpose explicit; `DECISIONS.md` ×2 — the value-priority finding and the stale-bounds one, both general; the hosting guide's display table; this file; `CHANGELOG.md` |

## Plan 00022 verification

| Done-when item | Result |
|---|---|
| Each part hides and the survivors take the room | Green on both views, and red before the wiring. Measured: panes 555 at baseline, 577 with the headers off, 600 with the strip off as well |
| Each part comes back | Green. The half the rejected banner mechanism cannot do at all |
| The banner's cases drive a banner | Every banner case loads identical sources first. At rest `BannerKind` is `None` and the banner is already hidden, so a toggle test in the default state would assert nothing |
| A permitted banner with nothing to say stays hidden | Green — and **this is the only test of fifteen that fails when the banner is put back on `IsVisible` from code.** The other fourteen pass against the design that strands an empty banner on screen |
| Each property set before the template applies still takes | Green, three tests per view rather than one: `AGENTS.md` §6 makes the two-path rule an invariant per property |
| The defaults move nothing | 676 = 661 + 15, no existing test edited, no committed snapshot moved |
| The demo entries carry automation names | Green, by a scan of the `.axaml` — `AccessibilityCoverageTests`' element set is a hardcoded literal that does not include `MenuItem`, so it would not have caught this |
| New tests proven able to fail | 7 of 7 mutations killed: each path dropped, each property unwired, the unified view left alone, the banner's disjunct dropped, the banner's mechanism reverted, a demo entry stripped of its name |
| The suite | 676 passed / 0 failed / 0 skipped, `en-US` and `de-DE` alike; build clean under `-warnaserror` |

## Plan 00021 phases

| Phase | Size | Status | Notes |
|---|---|---|---|
| 1 The controller | L | done | `DiffBuildController` and `IDiffSurface`, 17 members; `SideBySideDiffView` moved onto them with its public surface gated unchanged; rebased across plans 00024 and 00025, pushed, CI green on all five jobs |
| 2 The viewer | M | done | The navigation verbs moved into the controller first; `DiffViewer` and `DiffViewerTheme`; `AddOwner` brought forward from phase 3 with its gate; no document or model property registered; `ViewerHost`; the three gates that saw it arrive; the viewer's own tests, 28 cases |
| 3 The theme split and the demo | M | done | One compiled theme per control — `DiffFindBarTheme`, `DiffPaneHeaderTheme`, `DiffStatusStripTheme` — merged by its own control, so no theme is found twice on the way up and the viewer carries no find bar's; the pseudo-class drift gate; the demo's View ▸ Control and `--viewer`, which retired `Excluded[DiffViewer]`; three stale summaries found beside the edit |
| 4 The record | S | done | The hosting guide: which of the three controls to reach for, the viewer's missing find named outright twice, how far its read-only guarantee goes, styling both with an owner-qualified comma-union rule, direct properties under a pseudo-class, and the nine pseudo-classes — every API name under the guide's citation gate. `CHANGELOG.md`; this file. Rebased onto `main` a second time after #3 and #5, to exactly the tree `main` merged into the branch gives — which built clean under `-warnaserror` with the trim analyzer on, passed 658 in `en-US` and `de-DE` under `catch-crash --expect auto`, kept `--guards` clean and published trimmed without an `IL` warning before it was pushed |

## Plan 00021 phase 3 verification

| Done-when item | Result |
|---|---|
| No chrome theme keyed twice | **Red before the split, for the reason it names**: from inside either header of the editor, the lookup passed the editor's, the find bar's, the header's and the strip's themes twice each. Green after, in all three views with the find bar open where there is one. Every shipped theme is checked on screen in its own control, and every view's walk crosses two theme-carrying controls, so a walk that reaches nothing or never climbs cannot pass |
| The viewer merges no find bar's theme | Red before the split — both headers and the strip carried it — and green after, read from exactly the elements that used to carry it |
| Every pseudo-class any view theme styles is styled by every view theme | Green before and after, as the plan worded it: four of the nine are styled, by all three themes alike. The views are derived as the controls with a `BannerKind`, and the three known ones asserted present |
| The split changes nothing drawn | The blocks moved verbatim, checked line for line by the script that moved them; every frame and pixel assertion passes untouched. `docs/theme-audit.md` moves the DiffView consumer from 7 files to 10 and its digest, and nothing else — references, distinct keys and own keys unchanged |
| The demo hosts the viewer | View ▸ Control's three radio entries and `--viewer`, which with `--unified` is one choice. `DemoViewTests` drive the real window: each entry puts its view alone on screen holding the sources and built, and the flag starts there |
| `Excluded[DiffViewer]` retired | **Forced, not chosen**: with the demo hosting the viewer, the exclusion test failed on the exclusion's own premise before the entry went. The viewer is floored by the demo's element now; the gate's comments carry the demo's new counts, 53 `MenuItem`s and 57 inspected, the second read off the gate's own failure message |
| New tests proven able to fail | 13 of 13 targeted mutations of the theme tests and 6 of 6 of the demo tests killed by the test they name, none by the compiler — the blindings of each test's own guards among them: a walk that reads only the view, a walk that never climbs, a reading that finds no rule about the control, a derivation that finds no view |
| The repository's mutation harness | A full run over the final commit: every mutation as expected — 60 killed by the test they name, 2 by the build, 2 green by design — and 44 of the gate files' 45 assertions tripped first by a mutation, the 45th the `inert-at-pin` marker; `--guards` clean. Phase 2's verdict, over a gate file, a demo and a set of themes that all moved |
| A look at the running demo | Launched detached with `--viewer` on this box's XWayland display and grabbed by window id, per `AGENTS.md` §9: the viewer at real size — both panes coloured, both headers, the connector, the two-lane map, the strip at `Ready`, no find bar and no arrows — and the log's summary line reading `view="Viewer"`. View ▸ Control opened as a popup of its own with the viewer's entry ticked, and choosing the editor from it put the side-by-side view on screen, the log showing the viewer go back to `Empty` as the editor built. The View popup sizes to its content, 957 px on a 1296 px screen: taller than the 858 px its fix measured by the three entries plan 00022 added, not by this plan's |
| Found beside the work | `DiffPaneHeader.IsDirty`'s doc opened with `IsPaneFocused`'s summary, so a consumer's tooltip for the dirty flag spoke about focus. A search for stacked summaries found two more — `InlineDiffView.ApplyFolds`, `DiffMargin.Format` — and those three are all of them |
| The suite | 657 = 651 + 3 + 3, green in `en-US` and `de-DE` under `catch-crash --expect auto`; the build clean under `-warnaserror` |

## Plan 00021 phase 2 verification

| Done-when item | Result |
|---|---|
| The viewer's surface is its allow-list | `fixtures/api/viewer.txt` is the viewer's own dump — Appendix A's Keep table, the constructor and plan 00025's two header names. **Equal, not a subset**: the mutation that makes a public member internal fails the gate, and would pass a subset one |
| Nothing shared is public | The seam's members are private in IL on every control that implements `IDiffSurface`, derived rather than listed |
| The viewer hands out no `TextDocument` | **The plan's form of this test passed throughout a leak.** An internal `AddOwner` let `viewer.GetValue(SideBySideDiffView.LeftDocumentProperty)` return the live document, and an insert through it succeeded. The registrations went, and the test now reads every public document identity through a viewer |
| `AddOwner` equality | Every property field of any visibility: equal to the editor's, registered on the viewer, and a styled one the editor's own instance — a mutation for each way of going wrong |
| One rule reaches both controls | A comma-union selector loaded as a host writes it, with one setter on the shared identity. The setter's property must be owner-qualified, and the unqualified rule failing to load is asserted as well |
| The viewer draws what the editor draws | The two frames pixel for pixel, beside each decorator's record of what it drew. Copy arrows appearing in the viewer — smaller than a row — is 860 differing pixels |
| No menu on six surfaces | Every right-click the editor answers reaches a host's own `ContextMenu` on the viewer instead |
| No gesture but scrolling | Every chord in `DiffKeyMap.Default()` moves nothing on the viewer, after the same presses are seen to move the editor; an arrow moves the caret and Page Down scrolls both panes |
| The map, the connector, folding | The map jumps both panes, a polygon click makes its block current, and a placeholder click gives one run back in both panes alike |
| Every §6 dual path | Headers, strip, banner, map, placement and split ratio, each set after load and set before the template applies |
| One pseudo-class set | All three views driven through empty, building, ready, identical, the banner switched off, too different to align, and failed |
| The controller without a visual tree | **Narrowed**, decided by Brian: a viewer that is never shown builds to `Ready`. "No control, no headless app" cannot be written — `DECISIONS.md` |
| New tests proven able to fail | 38 of 38 targeted mutations killed by the test they name, none by the compiler |
| The repository's mutation harness | Over the phase 2 commit: **one kill by the wrong test, and the exclusion floor untripped** — `DiffViewer`'s exclusion broke the premise of "the only exclusion is removed". The mutation now empties the set. Over the final commit: **clean** — every mutation as expected, killed by its test, by the build, or green by design, and every assertion in the gate files tripped first by a mutation except the one marked inert at the pin |
| The suite | 651 = 623 + 28, green in `en-US` and `de-DE` under `catch-crash --expect auto`; the build clean under `-warnaserror` |

## Plan 00020 phases

| Phase | Size | Status | Notes |
|---|---|---|---|
| 1 The release | M | done | `OnDetachedFromVisualTree` on both views disposes the controller and nulls the field, the order commented because it is load-bearing; `UpdateStrip` reads the field rather than the lazy getter, which is what the review measured undoing the release; `Status` gains a sentence about its lifetime; `StatusOrNull` is internal so a test can ask without building. Ten tests, six of them red first. 7 of 7 mutations killed |
| 2 The record | S | done | `DECISIONS.md` ×5 — the round-three measurement, the residue and why zero is unreachable, `ScrollSync` closed, plan 00019's template-touch lesson relaxed, and the two consequences a consumer would otherwise find. This file, `CHANGELOG.md` |

## Plan 00020 verification

| Done-when item | Result |
|---|---|
| A detached view leaves no armed timer | Green on both views, and red before the fix |
| A strip refresh on a detached view does not rebuild the controller | Green on both views. **This is the case the plan's second draft would have shipped broken** — measured at two armed timers with its fix applied and all four of its proposed tests passing |
| A re-attached view still takes a message | Green on both views. Passes today too: it guards the naive one-line fix, and mutation M1 (the null dropped) is what proves it bites |
| Detaching with a message on screen does not throw | Green on both views, and red before the fix — the teardown path did not run at all |
| The residue is one timer, and it drains | Green on both views. Characterisation, not a repair: `Set` arms *after* it raises `Changed`, so no detach-time hook can cancel what the call is about to create. Bounded at ten seconds, which is the bound the defect always had |
| `ScrollSync` | **Not a finding.** Already released at `SideBySideDiffView.cs:3130`; the draft's open question was answerable by one grep |
| New tests proven able to fail | 7 of 7 mutations killed: the null dropped, the dispose dropped, the two statements swapped, `UpdateStrip` reading the getter again, `InlineDiffView` left unfixed, and two aimed at the residue tests alone — a success outlasting the advance, and two timers armed per message |
| The suite | 661 passed / 0 failed / 0 skipped, `en-US` and `de-DE` alike; build clean under `-warnaserror` |

## Plan 00019 phases

| Phase | Size | Status | Notes |
|---|---|---|---|
| 1 The two gates | S | done | `HostingGuideGate` + `HostingGuideTests`, shipped before the document existed and against fixtures broken in exactly one way each. Citations resolve by reflection against the shipped surface (exported types, `Public` binding flags — a non-public member is *absent*); the quickstart is read from the document, parsed and driven to `Ready`; and the `xmlns` is compared against the namespace the control's type reports. `Avalonia.Markup.Xaml.Loader` added test-only. 5 of 5 mutations killed |
| 2 The guide | M | done | [`docs/hosting-diffview.md`](docs/hosting-diffview.md). Writing it against the live gate exposed the gate's own gap: the guide must print `Bennewitz.Ninja.DiffView`, which resolves to no type because plan 00017 left none — `Kind.Namespace` added, excused but verified against the namespaces the surface declares. The TextMate cost is stated at the measured 6 MB, not the 6.7 MB the parked draft asserted. Joined `DocumentationCitationTests` |
| 3 The package readme | S | done | `PackageReadmeFile` on both packable projects plus the `None … Pack="true" PackagePath="\"` item the guide needs for living outside them; gated by packing for real and reading the readme back out of the `.nupkg`. 2 of 2 mutations killed. **Uncovered an intermittent process abort it did not cause** — see *Plan 00019 verification* |
| 4 The record | S | done | `README.md` leads with the guide, the demo says in one line that it is a harness rather than a sample, `DECISIONS.md` takes both findings, this file, `CHANGELOG.md` |

## Plan 00019 verification

| Done-when item | Result |
|---|---|
| Every API name the guide prints resolves | Green, and shown biting: a deliberate `SideBySideDiffView.NoSuchThing` appended to the real document fails `The_guide_itself_passes_every_check` and names it |
| The quickstart parses, declares the right namespace and reaches `Ready` | Green, over the block read from the document. It carries no `x:Class`, so it is loadable exactly as printed |
| A non-public member is caught | Green — `SideBySideDiffView.Builder` is internal and visible to the test assembly, and still reports as absent |
| The readme is inside both packages | Green, by `dotnet pack` and reading the nuspec's `<readme>` and the payload back |
| The guide is linked from `README.md` | Green |
| The suite | 651 passed / 0 failed / 0 skipped, `en-US` and `de-DE` alike; build clean under `-warnaserror` |
| **The abort phase 3 uncovered** | **Fixed in the test; the finding under it is open.** The pack gate parks the Avalonia thread for ~2s, which let a real-clock status auto-clear come due. `StatusController.DispatchToUiThread` then invoked inline — `Dispatcher.UIThread.CheckAccess()` answers true for a pooled thread the headless dispatcher has handed back — outside its own `try`/`catch`, so `VerifyAccess` escaped unhandled and aborted the process at exit 134. **The runner reports this as `Failed!` with `failed: 0`**, so a grep for failing tests finds nothing. Two crashes in 18 runs, then 0 in 10 with the gate removed (which nearly bought the wrong culprit), then 1 more in 13. The quickstart gate now installs a `FakeTimeProvider` **before `Show()`** — after it, `StatusController` has already been built lazily on the template's touch of `Status`, so a late assignment compiles and changes nothing — and asserts `ActiveTimers` is non-zero to prove the clock took. **18 consecutive clean full runs** afterwards |

## Plan 00018 phases

| Phase | Size | Status | Notes |
|---|---|---|---|
| 1 The licence and the metadata | S | done | MIT `LICENSE` — there was none — plus `Authors`, both URLs and tags on every packable project, and the gate that each is present. **Landed with phase 2**: `PackagingTests` holds both sets of checks and splitting one file across two commits to honour a planning device would be the worse commit |
| 2 The workflow | M | done | `.github/workflows/release.yml`, mirroring the upstream one and adapted: the reference fetch and diagnostics pack, both test legs, `/p:Version=` on build **and** pack, Trusted Publishing, an explicit two-package push, the GitHub release. **Inert** — no remote |
| 3 The record | S | done | `DECISIONS.md` (five sections), `AGENTS.md` §1, this file, the changelog, and the README's release procedure |

## Plan 00018 verification

| Done-when item | Result |
|---|---|
| **The packages carry a licence** | pass: MIT, and `PackagingTests.The_licence_the_packages_declare_is_the_one_in_the_repository` compares the expression against the file, which nothing in the toolchain does — a repository can declare MIT and ship Apache without a murmur |
| Every packable project carries the metadata a consumer needs | pass: `PackagingTests.Every_packable_project_carries_the_metadata_a_consumer_needs`, read as XML rather than searched as text, since the comment above those properties names every one while defining none |
| **The tag becomes the version** | pass, and measured: `dotnet pack -c Release -p:Version=2026.3.914` produces `Bennewitz.Ninja.DiffView.Avalonia.2026.3.914.nupkg` with the Core dependency pinned to the same version, all eight satellites and the XML documentation |
| The version reaches build and pack both | pass: `PackagingTests.The_release_workflow_carries_the_tag_version_into_build_and_pack`. `--no-build` means one without the other packs what the build made, silently |
| **The push never globs** | pass: `PackagingTests.The_release_workflow_names_the_packages_it_pushes`. The guard against publishing `Bennewitz.Ninja.ThemeAudit` — packable here, local-feed-only by design — which could not then be withdrawn |
| Every new test proven able to fail | pass: six mutations across the two phases, six killed — the licence expression removed, `Authors` removed, one project's tags removed, the `LICENSE` file disagreeing with the expression, the upstream `*.nupkg` glob restored, and the version dropped from the pack |
| The suite, both cultures | pass: 631 passed / 0 failed / 0 skipped under `en-US` and under `de-DE` |
| **Anything published** | **no, and deliberately.** No remote, so the workflow has never run. The first push is Brian's: a package id and version are permanent, unlisting is possible and deleting is not |
| `PackageReadmeFile` | **not set, and owned by the next plan.** A package readme and the hosting guide are the same document; writing both means keeping two consumer-facing surfaces in step. The release cannot go out before the guide, which costs nothing because it cannot go out before the remote either |

## Plan 00017 phases

| Phase | Size | Status | Notes |
|---|---|---|---|
| 1 The sweep | M | done | 201 occurrences across 158 files, longest name first because `…DiffView.Avalonia` is a prefix of `…DiffView.Avalonia.Tests`. Six forms: namespaces and usings, two `RootNamespace` overrides, four `x:Class` and four `xmlns:dv`, the `F:` documentation prefix in two places, `theme-audit.json` plus its regenerated report, and the `ResourceManager` base name. No behaviour changed |
| 2 The guard, and the proof | S | done | `NamespaceConventionTests`, and `DiffCommand`'s `global::` **deleted** so the compiler holds the other half. Three mutations, three as specified — including one whose correct outcome is **NO BUILD** |
| 3 The record | S | done | `DECISIONS.md` (four sections, one superseding line), `AGENTS.md` §1, this file, the changelog as a breaking change |

## Plan 00017 verification

| Done-when item | Result |
|---|---|
| **The shadow is gone** | pass, by construction: `DiffCommand`'s cref reads `Avalonia.Input.KeyBinding` with no `global::` and the build is clean. Re-creating `Bennewitz.Ninja.DiffView.Avalonia` anywhere in the library fails at that line with `CS1574` — measured, as mutation M3 |
| No namespace shadows a referenced root | pass: `NamespaceConventionTests.No_namespace_carries_a_segment_that_shadows_a_referenced_root`, against the real reference graph rather than the word *Avalonia* — retired by plan 00028, for `BNAQ1004` |
| The guard looks at all the code it claims to | pass: `NamespaceConventionTests.Everything_outside_the_repository_prefix_is_generated`. **The naive rule failed on its first run** and correctly — `CompiledAvaloniaXaml` is emitted by the XAML compiler into this assembly and shipped by Avalonia too, and is not a collision because nothing we write resolves through it |
| Every new test proven able to fail | pass: three mutations, three as specified — a segment named `Avalonia` somewhere that still compiles, a namespace outside the prefix, and the old namespace back in the library, whose correct outcome is NO BUILD |
| **Locales still resolve** | pass: `LocalizationTests.The_bundled_translation_answers_when_the_library_ships_the_culture`. The `ResourceManager` base name is a string literal and the only form of the name that fails silently; this test existing is what made a mechanical sweep safe |
| The locale review packet still reads | pass: `LocaleReviewTests.Every_committed_review_document_describes_the_strings_it_claims_to`, which fails wholesale if the `F:` prefix was missed |
| The theme audit still matches | pass: `theme-audit report` regenerated `docs/theme-audit.md`; **three lines move and all three are content hashes**, every count identical, which is what a rename should do to a report about themes |
| The suite, both cultures | pass: 627 passed / 0 failed / 0 skipped under `en-US` and under `de-DE` |
| Nothing outside code changed name | pass: `InternalsVisibleTo` and every `avares://` URI name assemblies, checked rather than assumed. `DECISIONS.md` keeps the old name where it records what was verified at the time, with a superseding line beside it |

## Plan 00016 phases

| Phase | Size | Status | Notes |
|---|---|---|---|
| 1 The nine summaries | S | done | Five genuine gaps written — `Status.Dirty` and the four `Save.*`, whose `{0}` is a **header title, a file name, not a side word** — and four back-references given their sibling's full form. The gate reads the XML documentation build output, because that is what the generator reads. Four mutations, four killed |
| 2 The generator, and one locale | S | done | `scripts/gen-locale-review.cs` and its `.sh`/`.ps1` wrappers with a `--check` mode, over `de-DE` alone. The phase's question — do the summaries read well enough to review from — answered by reading the output |
| 3 Eight locales and the drift gate | M | done | The other seven, `LocaleReview` + `LocaleReviewTests`, and `Summaries` lifted out so the gate and the generator read one artifact. **The gate caught a real defect on its first run** (below). Four mutations, four killed |
| 4 The record | S | done | `DECISIONS.md` (three sections), `AGENTS.md` §6 (three rows), this file, the changelog, the README |

## Plan 00016 verification

> **The last row's final clause is superseded**: native review stopped gating the first release on
> 2026-09-18 (open item 6). The row's substance holds — nobody has read a locale, and the eight stay
> marked machine-generated — and it is left standing as what was true at plan 00016.

| Done-when item | Result |
|---|---|
| Every summary accounts for its string's placeholders | pass: `StringCatalogueTests.Every_summary_accounts_for_the_placeholders_its_string_takes`. **Failed on 9 of 143 when written** — measured before the plan was drafted, which is why phase 1 exists at all |
| Every summary reads on its own | pass: `StringCatalogueTests.No_summary_leans_on_the_key_above_it`. **Not in the plan**, and the plan is the reason it is needed: four summaries pass the placeholder gate and say nothing — *"The same, rightwards."* accounts for all of its zero placeholders. *Decisions* carries why a checkable criterion is a proxy rather than the goal |
| Every key appears in every packet | pass: `LocaleReviewTests.Every_committed_review_document_describes_the_strings_it_claims_to` reports a key with no row, and `Every_shipped_locale_has_a_review_document` a locale with no document |
| Every row shows the strings it claims to | pass, same test, across all eight — English against `EnglishDefaults`, the translation against the `.resx`, the context against the key's summary, the `Holds` column against the string itself |
| A pipe in a translation is escaped and read back | pass: `LocaleReviewTests.An_escaped_pipe_survives_the_round_trip`, against a fixture, since no shipped string contains one |
| A newline in a translation is refused, by key | pass, by inspection of the generator rather than by test: it exits naming the culture and the key. No shipped string contains one and the generator is not a library, so there is nothing to call |
| **A padded string survives the round trip** | pass, **and this is what the gate was worth.** `Fold.Placeholder` is `" ⋯ {0} matching rows hidden "` and a markdown cell trims; the first eight documents showed a string that was not the string. Now `␣`, with `LocaleReviewTests.A_string_padded_with_spaces_survives_the_round_trip` and `A_padded_string_shown_without_its_padding_is_caught` holding both halves |
| The committed packet matches the strings | pass, and `dotnet run scripts/gen-locale-review.cs -- --check` is the same question asked from outside the suite |
| The suite is green under both cultures | pass: 625 passed / 0 failed / 0 skipped under `en-US` and under `de-DE` |
| A native speaker has read a locale | **no, and that is the point.** This plan built the thing to read; it did not make anyone a German speaker. The eight locales stay marked machine-generated until a person says otherwise, and that still gates the first release |

## Plan 00015 phases

| Phase | Size | Status | Notes |
|---|---|---|---|
| 1 The mechanism, proven to fire | S | done | `EnglishChromeAttribute` over `DiffViewStrings.Override`, five tests, and one class pinned. The phase's job was the unknown: these are `[AvaloniaFact]` tests dispatched by `AvaloniaTestRunner`, and an xunit before/after attribute that silently did not run there would read as a pin while pinning nothing. It runs — measured, not inferred |
| 2 The 34 | M | done | 33 methods across 14 files, 34 failures because one is a theory with two rows. Pinned rather than softened. The leg 92 → 58, and the 58 left were all snapshot comparisons |
| 3 The frames | M | done | Twelve classes pinned whole, `SyntaxSnapshotTests` pinned on one method, `PresenterSnapshotTests` pinned nowhere. The leg 58 → 0. **No baseline regenerated** |
| 4 The leg and the record | S | done | The `culture-leg` CI job on `ubuntu-latest`, `DECISIONS.md` (four sections, one superseding its own arithmetic), `AGENTS.md` §5 (three rows), this file, the changelog |

## Plan 00015 verification

| Done-when item | Result |
|---|---|
| The pin reaches the body of a headless test | pass: `EnglishChromeTests.The_pin_reaches_the_body_of_a_headless_test`. **The load-bearing one** — the only evidence that Avalonia's dispatched test path honours an xunit before/after attribute at all. Culture-independent by construction, so it means the same under either leg; removing the attribute turns it red |
| The pin reaches the rendered frame | pass: `NavigationSnapshotTests.Minimap_connectors_and_the_current_block_render` goes 2 failed → 0 under `de-DE` with the class pinned, and back to 2 without it |
| Text resolves English while the thread asks for German | pass: `EnglishChromeTests.Text_resolves_English_while_the_thread_asks_for_German`, against the compiled table rather than a literal, so the two sides cannot drift |
| The pin survives a test that reset the seam | pass: `EnglishChromeTests.The_pin_is_re_established_after_a_test_reset_the_seam`. **The scope decision, as a test.** An ambient pin recovers 16 of the 94 and ends at 78 failures distributed by run order; mutating the attribute to pin once ambiently is what fails this |
| The pin does not leak past its test | pass: `EnglishChromeTests.The_pin_is_removed_when_the_test_ends`, and `EnglishChromeTests.A_second_pin_opened_over_the_first_is_refused` holds the serial assumption the static scope rests on |
| Every new test proven able to fail | pass: five mutations, five killed — the attribute off the headless test, the attribute off the resolution test, the teardown removed, the nesting guard removed, and the pin made ambient. Harness at `~/c/cl/scratch/DiffView/mutate-phase1.py` |
| The suite is green under `de-DE` | pass: 611 passed / 0 failed / 0 skipped with `DIFFVIEW_TEST_UI_CULTURE=de-DE` |
| The English run is unchanged | pass: 611 passed / 0 failed / 0 skipped, the 606 that existed plus phase 1's five |
| The leg is a CI gate | pass: `culture-leg` on `ubuntu-latest`, beside the three-OS matrix rather than inside it. **Not yet observed on GitHub — there is no remote**, so what is verified is the workflow's shape and the command it runs, both of which were run here |
| No snapshot baseline regenerated | pass: none. A frame needing regeneration would have been a rendering difference hiding behind a culture failure, which is a finding rather than a step |
| The 62/32 split | **corrected to 60/34.** The recorded split was by class name; by failure mode `EditingSnapshotTests` moves from the snapshot half to the behavioural half. *Decisions* supersedes the arithmetic and keeps the conclusion |
| The hidden snapshot failures phase 2 was ordered around | **none surfaced, and the ordering was still right.** A pin repairs the assertion and the frame in one stroke, so the frame that had never been compared under the leg compares and passes. Softening the 34 instead would have moved the failures one phase later rather than removing them |

## Plan 00014 phases

| Phase | Size | Status | Notes |
|---|---|---|---|
| 1 The seam | M | done | `DiffViewLocalization` (resolver + culture as one record), `Override`, the culture-carrying resolver, the generated neutral resx and its drift gate, the `ResourceManager` step, `NeutralLanguage`, the six test sites migrated to `using`, and `HeadlessTestApp` pinning `DefaultThreadCurrentUICulture`. **Shipped as a no-op** — the 581 existing tests staying green is the evidence |
| 2 The parity gate | S | done | `LocaleParity`: missing keys, undeclared keys, placeholder-set equality, share identical to English. Written **before** any translation existed, against `fixtures/locales` — a miniature neutral catalogue and a `zz-ZZ` file wrong in all four ways at once |
| 3 The eight locales | M | done | `de-DE`, `es-ES`, `fr-FR`, `ja-JP`, `ko-KR`, `pt-BR`, `ru-RU`, `zh-CN`, 143 keys each, machine-generated and unreviewed. `SatelliteResourceLanguages` names them; the trim canary keeps them |
| 4 Evidence | M | done | The width measured before anything was rendered, the by-hand pass in `pt-BR` and `ja-JP`, the demo's `--culture`, `DECISIONS.md` (three sections), `AGENTS.md` §6 (five rows) and §9 (three), this file, the changelog |

## Plan 00014 verification

| Done-when item | Result |
|---|---|
| A host resolver outranks a satellite | pass: `LocalizationTests.A_host_resolver_outranks_the_bundled_translation`, with the culture set to one the library ships, so the satellite is present and still loses |
| A partial resolver never mixes languages | pass: `LocalizationTests.A_partial_resolver_falls_through_to_the_resolved_culture_not_the_machines` — a resolver answering for Japanese and covering one key sees the other 142 come back Japanese, not the machine's en-US. **The defect that put the culture in the signature**, and unwritable before a locale existed |
| A satellite is used when no resolver is set | pass: `LocalizationTests.The_bundled_translation_answers_when_the_library_ships_the_culture`. **This is the test that kills phase 1's surviving mutation**, exactly where *Decisions* said it would have to |
| English is used when the culture has no satellite | pass: `LocalizationTests.A_culture_the_library_ships_nothing_for_falls_back_to_English`, against `fi-FI` |
| The localisation state cannot be half-reset | pass: `LocalizationTests.Resetting_restores_both_the_resolver_and_the_culture`; mutated to restore only the resolver, it fails — which is the shape a two-property seam would have shipped |
| `Override` restores on an exception | pass: `LocalizationTests.Override_restores_the_previous_state_when_the_body_throws` |
| The existing resolver-swap contract still holds | pass: `SideBySideDiffViewTests.Swapping_the_string_resolver_before_load_changes_the_rendered_strings` unmoved |
| The committed neutral resx equals the English table | pass: `LocalizationTests.The_committed_neutral_resx_carries_every_English_default_and_no_others`, and `scripts/gen-strings.cs --check` as the other half |
| Every locale has every key and no others | pass: `LocaleParityTests.Every_shipped_locale_passes_every_check`; the fixture proving it can fail is `The_broken_fixture_locale_is_caught_reading_real_files` |
| Placeholders match English per key | pass, and the fixture had to be made **asymmetric** first: a reader blind to `{{` finds `{0}` in both halves of a matched pair and calls them equal. `LocaleParityTests.An_escaped_brace_is_not_a_placeholder`; *Decisions* carries it |
| No locale string pastes a side word | pass **by placeholder parity rather than a check of its own** — a translator reintroduces the defect by adding a hole to a whole sentence, which the set comparison already fails. `LocaleParityTests.A_locale_that_adds_a_placeholder_is_caught` |
| A trimmed publish carries the satellites | pass: `dotnet publish -c Release -r linux-x64 --self-contained true` emits no `IL2xxx` and all eight culture directories are present in the output |
| The pane menu fits in the widest locale at real size | pass, **and not in the locale the plan named**. Measured first: `de-DE` is 100% of English's widest entry and `ja-JP` 76%, while `pt-BR` is 117%. The by-hand pass ran `pt-BR` — menu 403×434, no truncation, no wrap, accelerators aligned — and `ja-JP` at 345×456. *Decisions* carries why German was the wrong thing to fear |
| The header detail line and status strip fit | pass, in both `pt-BR` and `ja-JP`, at the app's real 1100×720 |
| The gutter tooltips fit | **not done, and not reachable this way.** `xdotool mousemove` places the pointer but raises no tooltip — synthetic motion does not produce the dwell Avalonia waits on, the same class as accelerators not working through `xdotool` while clicks do. Tooltip *text* stays covered by the headless tests; tooltip *layout in a locale* is covered by nothing, which `AGENTS.md` §9 now says rather than implying the pass swept it |
| The suite passes pinned to `de-DE` | **deferred here, closed by [plan 00015](plans/00015-a-test-that-asserts-english-says-so.md).** 94 of 606 failed. The split recorded at the time — 62 snapshot, 32 behavioural — was made by class name; by failure mode it is **60 and 34**, and *Decisions* supersedes the arithmetic while keeping the conclusion that both halves had to land together. The leg is green and a CI job |

## Plan 00013 phases

| Phase | Size | Status | Notes |
|---|---|---|---|
| 1 The row projection | M | done | `RowProjection` and `FoldedRun`, with the three sites that multiplied a row by the line height routed through it — the connector's `TopOfRow` / `RowAt` and the two bounds it culls against, the map's buckets, and both views' scroll-to. Ships as the **identity**, so the phase's evidence is that nothing else moves. Binary search over the fold starts, so the map's per-row work stays logarithmic on the 200k fixture |
| 2 Folding the runs | M | done | `FoldPlan`: maximal unchanged runs, cut by context, then by the boundary rule, then by a floor of four. `SideBySideDiffView.ApplyFolds` projects each run onto the two line ranges it collapses and each pane collapses them. **`FoldPlaceholderGenerator` landed here rather than in phase 3** — a collapse without a spanning element throws; see *Decisions* |
| 3 The placeholder row | M | done | The click, the run the reader opened being remembered and forgotten with the model, and the test that the padding generator and the placeholder generator share a document rather than displace one another |
| 4 The option and the verbs | S | done | `UnchangedContextRows` on both views; `ShowAllRows`, `ShowDifferencesOnly`, `ShowContext` and `ExpandFold` in the key map unbound; the folding group last on the pane's text menu, both margins and the connector, and absent from the map's; the demo's View menu |
| 5 Evidence | S | done | Four mutation runs, four rendered frames, `DECISIONS.md` (five sections), `AGENTS.md` §6 (five rows) and §7 (one), this file, the changelog |

## Plan 00013 verification

| Done-when item | Result |
|---|---|
| The projection is the identity when nothing is folded | pass: `RowProjectionTests.Nothing_folded_maps_every_row_to_itself` for the arithmetic, and the whole suite staying green for the wiring — 549 tests that would have moved if any of the three sites had changed answer |
| A folded pair of panes has equal extents | pass: `FoldingTests.Folding_the_unchanged_runs_takes_the_same_height_out_of_both_panes` and `Every_surviving_pair_still_shares_a_row_top`. **Mutated one row asymmetric, the spike's version of this failed**, which is why it is asserted against row tops and not against heights alone |
| A fold never starts on a line carrying padding for the rows above it | pass: `FoldingTests.A_fold_never_starts_on_a_line_carrying_padding_for_the_rows_above_it`, at `contextRows: 0` because that is the only value at which the rule fires |
| A fold never ends on a side's last line while that side has a trailing gap | pass: `FoldingTests.A_fold_never_ends_on_a_sides_last_line_while_that_side_has_a_trailing_gap` — the half the spike did not measure, now measured |
| A run shorter than the floor does not fold | pass: `FoldingTests.A_run_shorter_than_the_floor_is_left_alone`, against a floor above the run and against context eating the same budget |
| The placeholder row is one row on each side | pass: `FoldingTests.A_fold_leaves_its_first_line_standing_and_takes_every_line_after_it`. This is the test that catches a fold shifted by one line, which nothing else can: both panes collapse the same *number* of lines, so the extents match and every pair still shares a row top |
| Expanding a fold restores every row top | pass: `FoldingTests.Every_surviving_pair_still_shares_a_row_top` unfolds and re-asserts; `FoldPlaceholderTests.A_click_on_a_placeholder_gives_that_run_back_and_leaves_the_others_folded` does it through a real pointer press at the placeholder's own visual column |
| The map's viewport box follows the visible document | pass: `RowProjectionWiringTests.The_maps_viewport_box_is_measured_against_the_visible_document` |
| The connector still draws what a fold brings into view | pass: `RowProjectionWiringTests.The_connector_still_draws_the_blocks_a_fold_brought_into_view` — the cull's upper bound, which does not misplace a polygon but breaks the loop early and drops every block below the fold |
| Navigation crosses a fold | pass, and **there was nothing to do**: a fold only ever covers `Unchanged` rows and a change block has none, so F7 cannot aim into one. `FoldingReachTests.No_fold_can_hide_a_change_so_navigation_is_never_aimed_into_one` asserts it over every block rather than leaving it to be assumed — *"F7 into a folded run"* is a sentence that sounds like it describes something. **An earlier version of this row said "not done" and was wrong**, on that sentence alone |
| Find crosses a fold | **done in `429b4e0`**, after phase 5 recorded it as the one real gap: a match can be on an unchanged row, which is exactly what a fold covers. Walking to such a match now **reveals** its run, chosen over excluding the match, because a count that changes when you fold describes the view rather than the file. `FoldingReachTests.Walking_to_a_match_inside_a_folded_run_opens_it` |
| The unified view folds the same runs | pass: `FoldingOptionTests.The_unified_view_folds_its_own_runs` |
| The option's three values | pass: `FoldingOptionTests.The_option_folds_and_the_default_folds_nothing`, `The_three_modes_are_the_one_option_written_three_ways`, `A_negative_context_is_coerced_rather_than_kept` |
| Every folding verb is in the key map and unbound | pass: `FoldingOptionTests.All_four_folding_verbs_arrive_in_the_key_map_unbound` |
| The folding group's shape, on every surface that has it | pass: `FoldingOptionTests.Every_surface_that_names_a_run_offers_the_folding_group_and_the_map_does_not` — the separator, the three modes in order, then `ExpandFold`, asserted for four surfaces and denied for the map |
| A rebuild keeps the option and forgets what was opened | pass: `FoldingOptionTests.A_rebuild_keeps_the_option_and_forgets_the_runs_the_reader_opened`. Its first version rebuilt nothing at all: `PaneSource` is a record, so reloading the same text is not a property change |
| Rendered frames, folded and unfolded | pass: `FoldingSnapshotTests`, four frames — folded in both variants, unfolded, and folded with context. Four of the six `MenuSnapshotTests` frames also moved, and **the two that did not are the map's and the header's**, which is exactly the set that should not have |
| Mutations | pass: 7/7 on `RowProjection`, 7/7 on the phase 1 wiring, 7/8 on `FoldPlan`, 6/6 on the placeholder and the expand path. The two survivors are equivalent mutants and are named in the phase commits: an unreachable defensive guard, and a cull bound that only ever under-culls |
| Build and tests | pass: `dotnet build DiffView.slnx -warnaserror` clean, zero warnings; `dotnet test --solution DiffView.slnx` **578 passed** (556 before the plan's first phase) |
| Exercised by hand | pass: driven under §9 on 2026-09-11, against `PaneSource.cs` vs `TextProbe.cs` with `--edit both`, in Dark. Folding reads right at real size — boxed placeholders, both panes level, the line numbers jumping — and the View menu's three modes are a radio group with the one in force selected. **Three findings, all of them things a headless frame could not have given.** `--edit` was missing from the `[DebugFlags] active:` line, so the flag could not be confirmed from the log. The pane's context menu **fits**, twelve entries and no scroll chevron: the overflow its snapshot shows is the 600 px capture window, not the 720 px app, and the reorganising question answers itself as *no*. And *"Show the rows hidden here"* was enabled from the **caret** while the pointer was elsewhere — the entry says "here", and plan 00010's rule is that a menu entry carries what was clicked |
| The menu's expand entry means the pointer, not the caret | pass: `FoldingReachTests.The_menus_expand_entry_is_the_run_under_the_pointer_not_the_one_at_the_caret`, which is the by-hand finding above turned into an assertion. The gesture still means the caret's run, which is the only run a keyboard can name |

## Folding spike

Run on 2026-09-11, before any plan 00013 is written, on branch `spike/folding-feasibility`. Five
headless items in `tests/DiffView.Avalonia.Tests/Spike/FoldingSpikeTests.cs`, against the same two
plain `TextEditor`s and the same padding mechanism as the Phase 1 padding spike — the question was
never whether AvaloniaEdit can fold. *Decisions*, "Folding: go for hiding what matches, and the
price is a row projection", carries the verdict and its reasoning.

| Question | Answer |
|---|---|
| Can a fold keep both panes row-aligned? | **Yes, taken symmetrically over unchanged rows**: `Item1_a_symmetric_fold_of_an_unchanged_run_keeps_both_panes_aligned` — equal extents, every surviving pair still sharing a row top, rows above the fold unmoved and rows below it moved up by the fold on *both* sides. Made one row asymmetric, it fails, so the alignment it asserts is not equal heights by coincidence |
| Can a fold's range be read off a document? | **No**: `Item2_a_fold_that_starts_at_a_padded_line_swallows_padding_belonging_to_the_rows_above_it` — padding is height on a line, so a fold beginning at a padded line takes padding that stands in for rows above it and the panes diverge by exactly that. The range is one row range projected twice |
| Is *Show Same* the same problem mirrored? | **No**: `Item3_a_change_block_has_no_line_to_collapse_on_the_padded_side` — a change block is lines on one side and padding on the other, and padding has no line to collapse. It also shows equal heights are not alignment: the pairs below the block are out by the block |
| What does a fold cost the rest of the control? | **The row-to-pixel equation**: `Item4_rows_and_pixels_stop_sharing_one_scale_once_anything_is_folded` — in-pane drawing walks `TextView.VisualLines` and reads `VisualTop`, so it is unaffected; the connector gutter and the overview map are fed `row × DefaultLineHeight` and are not |
| Is AvaloniaEdit's folding stack wanted? | **No — only its primitive**: `Item5_collapsing_is_a_text_view_primitive_that_needs_no_folding_manager` — `TextView.CollapseLines` writes the height tree and hands back something that uncollapses, while `FoldingManager.Install` would claim a slot in `TextArea.LeftMargins` and generator index 0, which is where the padding generator lives |
| Build and tests | pass: `dotnet build DiffView.slnx -warnaserror` clean, zero warnings; `dotnet test --solution DiffView.slnx` **544 passed** (539 before the spike) |

Two of the five passed for the wrong reason first. The extent assertions were reading a stale
`ExtentHeight`, because collapsing writes the height tree and leaves both the visual lines and the
published extent behind until a redraw and a measure pass — the two steps `PaddingHeightPrimer`
already takes for that reason. And the first fold landed at the top of the document, where a row
that moved cannot be told from a row that never moved; the run is now taken from the second
unpadded block, so the fold has aligned rows on both sides of it.

## Plan 00012 phases

| Phase | Status | Notes |
|---|---|---|
| 1 The margins | done | The region resolved from the event's **source** rather than from pointer-x against the margins' widths, and by identity against the pane's own two rather than by type — which a same-named property shadows into a CS0150. `ContextAt`'s region argument, defaulted since 00010, finally gets a caller. A gutter's menu is the pane's copy and navigate items without save and revert. A margin the library did not draw is left alone; 3 cases |
| 2 The connector and the map | done | `DiffPaneRegion.ConnectorGutter` and `OverviewMap`; a `ContextRequested` handler on each control built from its existing hit-test; **a right-click navigates nothing**, and off every polygon nothing opens. `GoToChange` and `SelectBlock`, both in the key map and unbound, and with them the item lists the plan wrote for the two margins; 13 cases, eleven mutations, eleven kills |
| 3 The header | done | `DiffHeaderContext` and `DiffHeaderContextMenuEventArgs`, `HeaderContextMenuOpening`, `HeaderContextMenu`, `HeaderContextAt`; `DiffPaneMenu.Request` generalised to carry either context type without the menu's behaviour forking. Save and revert from the same `AddFileVerbs` the text menu uses. `LastPaneMenu` renamed `LastMenu`, true since phase 2; 11 cases, ten mutations, ten kills |
| 4 The icon set | done | `CopyArrowGlyph.Geometry` split out so the menu's arrow is the gutter's by construction; `DiffMenuIcons` with the marker margin's `+` `−` `≠` as strokes; both on the inherited `TextElement.Foreground`. 00010's alignment assertion unchanged, its stand-in square moved to an entry the control leaves null; 5 cases, nine mutations, nine kills |
| 5 Evidence | done | `MenuSnapshotTests`, the first snapshots here to capture a popup — six frames; `DECISIONS.md` (three sections, covering both pieces of drift the earlier phases owed), `AGENTS.md` §6 (six rows) and §7 (one), this file, the changelog; the by-hand drive that found the demo's stale label |

## Plan 00012 verification

| Done-when item | Result |
|---|---|
| Each margin reports its own region | pass: `PaneContextMenuTests.Each_gutter_reports_its_own_region_and_the_text_still_reports_text`. **The plan's "the boundary pixel belongs to exactly one of them" is not tested, because the implementation made it meaningless**: the region comes from the event's source, so there is no boundary to fall the wrong side of. The pointer-x version the plan imagined is the one that would have needed it, and is the one plan 00008's misaligned header argues against |
| A right-click on the connector does not jump | pass: `ConnectorAndMapMenuTests.A_right_click_on_the_connector_names_the_polygons_own_block_and_jumps_nowhere`, which also asserts a left-click at the same point still does. The map's half is `A_right_click_on_the_map_names_the_row_it_reports_and_scrolls_nothing` |
| The connector's context names the polygon's own block | pass: same test — the block the polygon draws, not the block nearest the pointer's row, which differs wherever a polygon is tall. The mutation that swaps them kills it |
| The map's context names the row under the pointer | pass: `The_maps_row_is_the_one_a_click_goes_to_not_the_one_the_pixel_starts_at` — against what the map *reports*, and the row a click goes to rather than the row the pixel starts at. **This assertion was vacuous when first written**: on a short fixture every bucket holds at most one row, so `RowForClick` and `RowAtPixel` never disagree and the mutation between them survived. It now runs over 4,000 rows on a 300-pixel map |
| A header's context has no line | pass: `HeaderMenuTests.A_headers_context_names_the_side_and_its_file` — there is no `LineNumber` on the type to be wrong. **This one was vacuous too**: with both sides read-only and neither dirty, a context reading the *other* side passed unchanged. The fixture now differs on every member it asserts |
| The unified view has no connector, map or header menu | pass: `ConnectorAndMapMenuTests.The_unified_view_has_no_connector_and_no_map_to_ask` for the two controls and the two verbs, and `HeaderMenuTests.The_unified_views_headers_raise_no_menu` for the headers — which it *has*, two of them, and answers with nothing because being read-only it has neither verb |
| Every new menu goes through the one implementation | pass: `The_replacement_menu_suppresses_the_opening_event_on_both_new_surfaces` and `The_replacement_menu_suppresses_the_opening_event_on_a_header_too`, the standing test the plan named for the seam; beside it `The_two_replacement_properties_govern_their_own_surface_only`, because one property governing both would be the seam quietly becoming one surface again |
| The icon column still does not move labels | pass: `The_icon_column_is_reserved_whether_or_not_anything_fills_it`, 00010's assertion unchanged, now with real icons in it. It also asserts both kinds of row are present, since alignment means nothing in a menu where every row carries one |
| Every new item carries an automation name | pass: `Every_entry_of_the_two_new_menus_announces_itself` and `Every_entry_of_a_header_menu_announces_itself`. They are built in code, so the XAML sweep cannot see them |
| One rendered frame per new surface | pass: `MenuSnapshotTests`, six frames — each margin, the connector, the map, the header, and the change-marker margin again in Dark. **The first popup captures in this repository**: plan 00010 shipped the pane menu with no frame at all. Opening a menu moves about 8% of a frame's pixels against a comparer that tolerates half a percent, so unlike a chip or an arrow these can fail on their own |
| Exercised by hand, not only headless | pass: driven under §9. The connector, the map and the header each open their menu on a right-click; the connector's is four rows with both arrows pointing opposite ways; the map's showed **`+` Go to this change** over an inserted row; the header's is save, revert and the demo's own entry. **Two findings.** A right-click on the empty connector column opens nothing, which is the rule working and looked like a failure until the polygon's edge was measured. And the demo's status line reported *"unified"* on the connector — its own label, written when a null `Side` could only mean the unified view — now `ConnectorGutter · neither side · line 18 (source line 18) · change 5 · no selection` |
| Build and tests | pass: `dotnet build DiffView.slnx -warnaserror` clean, zero warnings; `dotnet test --solution DiffView.slnx` **539 passed** (504 before the plan). No theme change, so no audit regeneration beyond the ClaudeForge pin bump this branch already carried |

## Plan 00010 phases

| Phase | Status | Notes |
|---|---|---|
| 1 The context and the seam | done | `DiffPaneContext`, `DiffPaneRegion`, `DiffMenuItem` with its `Icon` slot, `DiffPaneContextMenuEventArgs`; `ContextRequested` on the presenter resolving position-or-caret without moving it; `PaneContextMenuOpening` and `PaneContextMenu` on both views over `DiffPaneMenu`, the one binder; `SelectedLines` made public; 13 cases, ten mutations, ten kills |
| 2 The items | done | Copy / navigate / find / save / revert on the side-by-side view, navigate and find on the unified one; labels through `DiffViewStrings`, accelerators through `GestureFor`, the absent-vs-disabled rule through `CommandOrNull`; the demo inserts an entry of its own; shorter per-direction labels and the header gap followed; 12 + 4 cases, fifteen mutations, fifteen kills |
| 3 Evidence | done | The icon-column alignment test; `DECISIONS.md` (including three deviations from the plan), `AGENTS.md` §6 and §7, this file, the changelog |

## Plan 00010 verification

| Done-when item | Result |
|---|---|
| The context names what was clicked | pass: `PaneContextMenuTests.A_right_click_reports_the_line_the_side_and_the_block`, and `An_unchanged_line_has_no_block_and_a_line_past_the_end_throws_nothing` for the trailing padding, where row and block are null and nothing throws |
| The unified view's context has no side | pass: `InlinePaneContextMenuTests.The_unified_context_has_no_side_and_names_the_line_own_file` — `Side` null, `SourceSide` / `SourceLine` naming the line's own file, and `SourceLine` deliberately different from `LineNumber` |
| **A right-click does not move the caret or drop the selection** | pass: `A_right_click_leaves_the_caret_and_the_selection_where_they_were`. The test was written before the handler; the mutation that moves the caret kills it |
| The keyboard raises it at the caret | pass: `The_keyboard_asks_at_the_caret` — no position resolves to the caret's line, not line 1 |
| A host's item survives in the place it was put | pass: the demo inserts *What did I click?* after the copy entries and it is there in both views; `An_emptied_list_opens_no_menu_and_a_host_item_alone_opens_one` covers the amend shape to its limit |
| The menu's shape does not move with the selection | pass: `The_menu_shape_does_not_move_with_the_selection` — same entries, same order, only `IsEnabled` differing. BC's behaviour, captured with and without a selection while drafting |
| A verb the view lacks is absent, not disabled | pass: `InlinePaneContextMenuTests.A_verb_this_view_lacks_is_absent_from_the_menu_not_greyed_in_it` for the list, and `A_verb_the_resolver_has_no_command_for_makes_no_item_at_all` for the rule itself. **The rule's own test came later**: the mutation that greys an absent verb survived at first, because the list test would have passed just as well if nothing built the entries — which is in fact why |
| `PaneContextMenu` replaces, and suppresses the event | pass: `The_replacement_menu_suppresses_the_opening_event`, in both views, which also pins the context arriving as the menu's `DataContext` |
| Accelerators come from the map | pass: `The_accelerator_follows_the_key_map` — rebinding moves it, unbinding removes it. The dependency on plan 00009 this menu exists downstream of |
| Labels match the gutter's | **superseded.** Seen at size the copy entry ran to 41 characters with its accelerator against it; the menu has its own shorter wording and the gutter's tooltips are unchanged. *Decisions* carries the reasoning |
| The icon column is reserved | pass: `The_icon_column_is_reserved_whether_or_not_anything_fills_it` — a solid square in one slot, every row's label still starting at the same x, with a guard against the vacuous version, since an unrealised popup would report every row at zero and agree with itself |
| Every item carries an automation name | pass: `DiffPaneMenu` sets one from the header where a host gives none; the a11y sweep covers the XAML surface as before |
| Exercised by hand, not only headless | pass: driven under §9 in both views. The menu opens on a right-click; the demo's own entry reports *left · line 9 (source line 9) · change 3 · no selection*; accelerators read F7 / Shift+F7 / Ctrl+F; the unified pane's menu has no copies and no save at all |
| Build and tests | pass: `dotnet build DiffView.slnx -warnaserror` clean, zero warnings; `dotnet test --solution DiffView.slnx` **501 passed** (473 before the plan). No theme change, so no audit regeneration |

## Plan 00009 phases

| Phase | Status | Notes |
|---|---|---|
| 1 The table | done | `DiffCommand`, `DiffKeyMap` + `Default()` / `UnifiedDefault()`; `SideBySideDiffView.KeyMap`, `GestureFor`, `CommandFor`; the owned-binding rebuild; `DiffViewLog.KeyGestureConflict`; `CopyToward` / `CanCopyToward` and the `CopyBlockTo*` pair; 10 cases, six mutations, six kills |
| 2 The unified view, and the demo | done | `InlineDiffView.KeyMap` over `DiffKeyMap.UnifiedDefault()`, with `CommandOrNull` behind both the skip and `CommandFor`'s throw; `DiffViewLog.KeyCommandUnsupported`; **`DiffKeyBindings`, the one binder both views call** — phase 1's copy collapsed onto it rather than duplicated; the demo's View ▸ Key bindings submenu, its accelerators read from `GestureFor`, and the copy items moved onto `CopyToward`; 7 cases, seven mutations, seven kills |
| 3 Evidence | done | The mutations above; `DECISIONS.md` (the key table, the owned-binding rule, the one binder, and **plan 00006's non-goal being superseded** — drift, so it lives there and not in that plan), `AGENTS.md` §6, §7 and §9, this file, the changelog |

## Plan 00009 verification

Test names are `KeyMapTests.*` (side-by-side) and `InlineKeyMapTests.*` (unified) unless said
otherwise.

| Done-when item | Result |
|---|---|
| The default map is the bindings that were hard-coded | pass: `KeyMapTests.The_default_map_is_the_bindings_that_were_hard_coded` pins all nine gesture for gesture, plus the two unbound block-always copies |
| Rebinding moves the behaviour, **and the old key stops working** | pass: `Rebinding_moves_the_behaviour_off_the_old_key`, in both views. The second half is the one a rebind test usually forgets |
| Unbinding clears the key and leaves the command callable | pass: `Unbinding_leaves_the_key_doing_nothing_and_the_command_still_callable`, in both views |
| A command with no default can be bound | pass: `KeyMapTests.A_command_with_no_default_can_be_bound` binds `CopyBlockToRight` to F9 and copies the block **while a selection is active** — the behaviour the default no longer has |
| A host's own binding survives a rebuild | pass: `A_binding_the_host_added_survives_a_rebuild`, in both views. Written before the rebuild code, so it failed first |
| A cleared collection stays cleared | pass: `A_cleared_collection_stays_cleared`, in both views — §6's existing promise, still true |
| Two commands on one gesture are both kept and logged once | pass: `Two_commands_on_one_gesture_are_both_kept_and_the_clash_is_logged`, in both views, asserting the warning and that neither binding was dropped |
| `GestureFor` answers the map, `null` included | pass: asserted through the two default tests and both rebind tests — it is the read side plan 00010 depends on |
| The unified view's default is smaller | pass: `InlineKeyMapTests.The_unified_default_is_the_side_by_side_one_less_its_two_sided_verbs` — six bindings, `SwitchPane` and the four copies `null`, the rest identical |
| **A two-sided verb bound on the unified view is skipped and logged, not bound to nothing** | pass: `InlineKeyMapTests.A_two_sided_verb_bound_here_is_skipped_and_logged_not_bound_to_nothing` — assigning `DiffKeyMap.Default()` there leaves six bindings, warns three times at `Warning`, keeps the map reading back what it was given, and F6 does nothing. Beyond the plan's table, and the thing a host will actually hit |
| Alt+Left copies the selection when there is one, and the block when there is not | pass: `KeyMapTests.The_copy_chord_takes_the_selection_when_there_is_one` and `With_no_selection_the_copy_chord_is_the_block_as_before` |
| **The gutter and the chord agree on the contested cell** | pass: `KeyMapTests.The_gutter_and_the_chord_agree_on_the_contested_cell` — a selection beginning on a block's anchor row draws the selection's arrow and fires the selection's copy. This is the assertion the behaviour change exists for |
| Every new test proven able to fail | pass: phase 1 six mutations / six kills, phase 2 seven mutations / seven kills. `A_cleared_collection_stays_cleared` is the exception in both views — it re-asserts §6's standing promise rather than new behaviour, and carries no mutation of its own |
| Exercised by hand, not only headless | pass: driven under §9 with `xdotool` in both views. F7 walks the blocks; View ▸ Key bindings ▸ Rebind moves navigation to Ctrl+Down / Ctrl+Up; F7 then does nothing, Ctrl+Down / Ctrl+Up walk the blocks, and the submenu's labels follow to `Ctrl+Down Arrow` / `Ctrl+Up Arrow`. The same sequence holds under `--unified`, which is what phase 2 is about |
| Build and tests | pass: `dotnet build DiffView.slnx -warnaserror` clean, zero warnings; `dotnet test --solution DiffView.slnx` **473 passed** (466 before phase 2). No theme change, so no audit regeneration |

## Plan 00008 phases

| Phase | Status | Notes |
|---|---|---|
| 1 Placement | done | `MinimapPlacement` over an `Auto` slot at each end of both grids; `DiffMinimap.MirrorEdges` and the one geometry helper the lanes, the marker and the ticks read; the headers grid re-laid to match the panes; `ApplySplit` off hardcoded indices; the demo's View menu |
| 2 Evidence | done | `MinimapSnapshotTests.Docked_left_the_lanes_stay_and_the_edges_mirror` in both variants; the header-alignment test in both placements; six mutations, six kills |

## Plan 00008 verification

| Done-when item | Result |
|---|---|
| The map docks outside either pane | pass: `MinimapLaneTests.The_map_docks_outside_the_panes_either_way` — its far edge is at or before the left pane docked left, at or after the right pane docked right, with `MirrorEdges` following |
| The lanes do not flip | pass: same test asserts the left lane stays left of the right in both placements, and `MinimapSnapshotTests` reads the lanes through `LaneAt` in both — a flipped lane would be read where it moved to and the notch assertion would fail |
| The marker hugs the panes | pass: `Docked_left_the_lanes_stay_and_the_edges_mirror` — the current block's colour is on the map's right edge docked left and its left edge docked right, and absent from the other |
| A host setting the placement in XAML is wired | pass: `A_host_setting_the_placement_before_the_template_applies_is_wired_too` |
| **Docking right moves no frame** | **failed, and the plan was wrong to expect it.** 22 frames moved — not from the placement mechanism but because the same change corrects a header/pane misalignment that had been in the control since plan 00004. *Decisions* has the arithmetic |
| Each header is as wide as its pane, and starts where it starts | pass: `Each_header_is_exactly_as_wide_as_its_pane`, both placements, asserting **width and x**. The width alone had been true for four plans while the x was 8 px out |
| `dotnet build DiffView.slnx -warnaserror` | clean |
| `dotnet test --solution DiffView.slnx` | 456 passed (449 before the plan) |
| `theme-audit compat` then `report` | regenerated after both grids changed: 0 low-contrast findings |
| New tests proven able to fail | six mutations, six kills: the lanes made to follow the dock, the marker pinned to one edge, the map never moved out of its template column, the header spacers frozen, the split ratio written into the old indices, and the placement missing from the template path |
| Snapshot baselines moved | **22** for the header correction, and 6 regenerated in the minimap set — 4 because the evidence now navigates to a block, 2 new for the left dock |

## Plan 00007 phases

| Phase | Status | Notes |
|---|---|---|
| 1 Two lanes | done | `DiffMinimap.BucketKinds(DiffSide)` over `SideBySideDocument.LineOf`; the 22 px column — a marker column, two 8 px lanes, the gap, the margin — with the template's column now `Auto`; `KindOfBucket(bucket, side)`, `LaneAt`, the lane-naming tooltip on a new `Minimap.LaneTooltip` string |
| 2 Drag, wheel, toggle | done | `ViewportBounds` public as the boundary between the gestures; drag with pointer capture, `OnPointerWheelChanged`, and `SideBySideDiffView.ShowMinimap` wired on both paths, with the demo's View → Show overview map |
| 3 Evidence | done | `MinimapSnapshotTests` — a left-only block in both variants and both palettes, the drawing asserted against the buckets the map reports; `MinimapLaneTests`, 9 cases; six mutations, six kills |

## Plan 00007 verification

| Done-when item | Result |
|---|---|
| A one-sided block inks one lane and notches the other | pass: `MinimapLaneTests.A_deletion_inks_the_left_lane_and_notches_the_right` and `An_insertion_is_the_mirror`; `A_modification_inks_both_lanes` is the third case |
| The lanes are the model's | pass: `Every_lane_bucket_is_one_the_model_puts_there` — every bucket of both lanes against the model, plus the independent invariant that the two lanes together equal the single-lane reading the map has always given |
| The map costs its width, and nothing when off | pass: `The_map_costs_its_width_and_nothing_when_it_is_off` — 22 px on, and the panes gain exactly that when off. `A_host_setting_the_toggle_before_the_template_applies_is_wired_too` covers the XAML path |
| Drag and jump do not contest a pixel | pass: `A_press_outside_the_viewport_jumps_and_a_press_inside_it_drags` — one jump outside, three from a press-and-two-moves inside, and nothing after the release. The first version of this test read `ViewportBounds` **before** the outside click, which scrolls: the box had moved by the time it pressed "inside", so it pressed outside and saw one jump |
| The wheel scrolls the panes | pass: `The_wheel_over_the_map_scrolls_the_panes` |
| The tooltip names the lane | pass: `The_tooltip_names_the_lane` — and `LaneAt` says the marker column belongs to neither side |
| The rendered evidence | pass: `MinimapSnapshotTests`, 4 frames. **A lane is thin lines, not a band**, whenever rows are sparser than pixels: the assertion is the drawing against the buckets the map reports, after a first version expecting a solid band failed at 58 of 228 |
| `dotnet build DiffView.slnx -warnaserror` | clean |
| `dotnet test --solution DiffView.slnx` | 449 passed (436 before the plan) |
| `theme-audit compat` then `report` | regenerated after the template's column changed: 0 low-contrast findings. **No new token**: the lanes reuse `MarkerFor(kind)`, which both palettes define and `contrast-pairs.json` already scores |
| New tests proven able to fail | six mutations, six kills: the side filter dropped, the drag branch disabled, the drag's moves dropped, the wheel silenced, and the toggle missing from each of its two paths |
| Snapshot baselines moved | **44**, every composite frame, because the column grew from 14 px to 22 and the panes are narrower. Genuine failures, not a silent drift — the geometry moved far more than the comparer's tolerance |
| Seen in a running window | **yes** — the first plan here for which that is true. `AGENTS.md` §9 |

## Plan 00006 phases

| Phase | Status | Notes |
|---|---|---|
| 1 The arrow reads as a shape | done | `CopyArrowGlyph.Draw` takes a fill and a pen; twelve tokens across both palettes and both variants — the block arrow's fill and the selection arrow's outline, fill and tail bar; four contrast pairs, **two of them for a block arrow that had never been scored**; the hand cursor over an arrow landed just before, in `c88d706` |
| 2 Copying a selection | done | `CanCopySelection` / `CopySelection` over the row mapping, sharing `CopyLines` with `CopyBlock`; `DiffPanePresenter.SelectedLines` and `CopySelectionRequested`; the selection arrow with its own colours and its tail bar; first-row placement, the contested-cell rule, the tooltip, the hand cursor; `TextArea.SelectionChanged` reaching the margin as a counted notice |
| 3 Evidence | done | `SelectionArrowSnapshotTests` — twelve frames across three cases, both variants, both palettes; four mutations, three kills and **one deliberate survivor**; the goldenrod block arrow Brian asked for, with the audit regenerated; `DECISIONS.md`, `AGENTS.md`, this file and the changelog |

## Plan 00006, Phase 3 verification

| Done-when item | Result |
|---|---|
| Both arrows in one frame | pass: `SelectionArrowSnapshotTests.Both_arrows_are_painted_in_one_frame` — a selection starting on an unchanged row, so its arrow and both block arrows are on three different rows; each fill present in its own zones and absent from the others' |
| A selection spanning padding | pass: `A_selection_spanning_padding_is_painted` — the selection starts an unchanged line above the block and runs over two rows the right side has no lines for; the right's arrow is in padding and costs no number |
| The contested cell | pass: `The_selection_arrow_takes_the_block_s_cell` — the right pane is the control, with two block arrows; the left has one, and its selection arrow is level with the right pane's on the row it took |
| Nothing strayed | pass: in all twelve, the selection fill counted over the **whole margin** equals the count inside the one reported zone, and the zone's right edge is `LastColumnRight` |
| Both palettes, both variants | pass: 12 frames — 3 cases × Light/Dark × Default/ColorBlind. The colour-blind frames are the only committed evidence of the tail bar, which exists in no other frame |
| `dotnet build DiffView.slnx -warnaserror` | clean |
| `dotnet test --solution DiffView.slnx` | 436 passed (424 before the phase) |
| `theme-audit compat` then `report` | regenerated after the palette change: **0 low-contrast findings**, drift test passes |
| New tests proven able to fail | four mutations, three kills — a strayed arrow and an arrow on every row each kill all twelve; the swapped arrow order kills exactly the four collision frames. **The fourth survives on purpose**: removing the tail bar leaves all twelve green, which is §5's trap measured rather than asserted, and is why `CopySelectionTests.The_selection_arrow_carries_the_palette_s_share_of_shape` is the bar's real guard |
| Snapshot baselines moved | **12 by the slate-to-goldenrod change and 6 more by goldenrod-to-yellow**, at 0.03 %–0.11 % against the comparer's 0.5 % — not one would have failed on its own, and both sets were found with the §5 sweep. Every colour-blind frame is byte-identical throughout, which is the evidence that only the default palette moved; the second pass moved Light frames only, which is the evidence that only the Light fill did |

## Plan 00006, Phase 2 verification

| Done-when item | Result |
|---|---|
| A selection offers an arrow, on its first row | pass: `CopySelectionTests.A_selection_offers_an_arrow_on_its_first_row` — one arrow over the selection's first line, flush with `LastColumnRight`, and that line's number is the only one the frame is missing |
| No selection, no arrow | pass: `Clearing_the_selection_takes_the_arrow_with_it`. The first version asserted the frame and **passed with the `SelectionChanged` wiring removed**: a headless capture re-renders every visual whether or not it was invalidated, so no frame can show an invalidation. `DiffLineNumberMargin.SelectionNotices` counts the notice instead, and the mutation dies |
| A read-only neighbour offers nothing | pass: `A_read_only_neighbour_offers_nothing` — no arrow, `CanCopySelection` false, and `CopySelection` writes nothing |
| The copy takes whole lines | pass: `The_copy_takes_whole_lines` — a selection from inside line 2 to inside line 3 copies both lines whole. `A_selection_reaching_the_next_line_s_first_column_stops_above_it` pins the other end of that rule: a drag onto the next line's first column stops above it |
| The copy lands in the aligned rows | pass: `The_copy_lands_in_the_aligned_rows` — the other side's lines in those rows are replaced, the line below is untouched, and the re-diff collapses the block |
| A selection over padding inserts | pass: `A_selection_over_padding_inserts` — two left lines whose rows the right side has no lines in at all land between the right's own lines |
| The selection arrow wins the cell | pass: `The_selection_arrow_wins_the_contested_cell` — one zone in that cell, the selection's, at exactly the rectangle the block's arrow had, and `LastCopyArrows` is empty. Clearing the selection hands the cell back to the block rather than to the number, which the clearing test asserts |
| The two arrows are told apart | pass: `The_selection_arrow_is_painted_in_its_own_colours` — each fill is present in its own zone and absent from the other's — and `The_selection_arrow_carries_the_palette_s_share_of_shape`, which reads the tail as luminance so no colour survives: **9 inked rows against the block arrow's 5** in the colour-blind palette, and exactly the block arrow's 5 in the default one, where the bar token is transparent |
| A click copies, and the pointer says so | pass: `A_click_on_the_selection_arrow_copies_the_selection_out` — a hand over the zone, and a click that lands the selection on the other side |
| The tooltip names what it copies | pass: `The_selection_arrow_s_tooltip_names_what_it_copies` — the displaced number and *the selected lines*, not the block the row sits in |
| `dotnet build DiffView.slnx -warnaserror` | clean |
| `dotnet test --solution DiffView.slnx` | 424 passed (411 before the phase); 434 with `-p:IncludePerfTests=true` |
| New tests proven able to fail | nine mutations, nine kills, after one survivor — the frame-only selection test above, which is why the notice is counted |
| Snapshot baselines moved | **none.** The block arrow is drawn exactly as it was — the tail bar is absent unless a caller passes one — and no committed frame holds a selection |

## Plan 00006, Phase 1 verification

| Done-when item | Result |
|---|---|
| The arrow is outlined and filled | pass: `CopyArrowMarginTests.The_arrow_is_outlined_and_filled` — both colours inside one zone. The outline is a one-pixel pen, so most of it is a blend rather than the token exactly and it is counted at tolerance 24, where it is a reliable 7–8 per zone against the fill's 15 |
| Every arrow colour clears its floor | pass: `theme-audit report` with the four new pairs — 0 low-contrast findings. Outlines are 7.84–10.58 against their gutters and fills 3.97–5.78 |
| The direction still reads | pass: `CopyArrowSnapshotTests.The_copy_arrows_are_painted_in_the_panes`, rewritten. The old heavier-half rule **reversed** when the outline arrived: the shaft's long edges put ink on the tail side and the head's interior is eaten by its own border. The silhouette is symmetric anyway — a 1 px tip inset plus a 5 px head puts the widest column 6 from either end of a 12 px zone — so the *fill*, which the pen offsets towards the head, is what now says which way the arrow points |
| No arrow ink where there are no arrows | pass: `A_read_only_pair_shows_every_number_instead` — measured on the **outline** only. The dark fill `#78909C` matches 16 pixels of the line numbers' own anti-aliasing, so the fill cannot answer "is this an arrow"; the outline is 0 in a read-only margin and 13–15 with arrows |
| `dotnet build DiffView.slnx -warnaserror` | clean |
| `dotnet test --solution DiffView.slnx` | 411 passed (410 before the phase); 421 with `-p:IncludePerfTests=true` |
| New tests proven able to fail | three mutations, three kills: a zero-width outline, an outline in the fill's colour, and a fill in the outline's. A fourth — removing the pen — **does not compile**, `IPen` being non-nullable, so an arrow with no outline is not expressible rather than merely untested |
| Snapshot baselines moved | 6, none of which failed on its own: the two copy-arrow frames, the one-sided-block frames and the plan 00003 marks frames |

## Plan 00005 phases

| Phase | Status | Notes |
|---|---|---|
| 1 The tokens and the contract | done | Twelve opaque `MarkerChip*` brushes across both palettes and both variants, each its marker over that variant's pane background; `DiffBrush` entries and `MarkerChipFor(kind)`; three new pairs in `contrast-pairs.json`; audit regenerated. Nothing drawn, so no frame moved — the phase's output is that a floor nothing had scored is now scored |
| 2 The chip | done | One rounded chip per run of same-kind rows, symmetric about the margin's centre, stopping where the modified-since-load bar begins; the glyph centred in it; the viewport-edge rule; 6 headless test cases |
| 3 Evidence | done | `MarkerChipSnapshotTests` — a run sharing one chip beside a lone badge, and a run scrolled past both edges, in both variants; six mutations; this section and `DECISIONS.md` |

## Plan 00005 verification

| Done-when item | Result |
|---|---|
| One chip per run | pass: `The_chips_are_exactly_the_runs_the_model_describes` — the runs are derived from the kinds the margin reported, on both panes of the small fixture, and compared to the chips it drew, kind for kind and height for height |
| A lone changed row is a badge | pass: `A_lone_changed_row_gets_a_badge_of_the_same_shape` — one row's height less the inset, same corner radius as a five-row band |
| A run leaving the viewport is not rounded there | pass: `A_run_scrolled_off_the_top_is_not_rounded_there` — scrolled into the middle of a 40-line deletion, the chip starts a **full row** above the edge and ends below it. The first version of this assertion only required a negative top, which holds either way when the first visible row starts mid-line; the mutation that stopped extending the run survived it |
| The glyph is centred in its chip | pass: `The_glyph_is_centred_in_its_chip` — glyph ink weighed either side of each chip's centre line, within a third of the heavier side. Reported rectangles cannot show this: the off-centre draft reported the place it drew |
| The chip stops where the bar begins | pass: `The_chip_stops_where_the_modified_since_load_bar_begins` — symmetric bounds, right edge at `Bounds.Width - ModifiedBarWidth`, and an edited line inside a changed block paints chip and bar both |
| The margin does not grow | pass: `The_chip_costs_the_margin_no_width` — 16 px with chips and without |
| Every marker clears its floor with the chip behind it | pass: `theme-audit report`, 0 low-contrast findings with the three new pairs present. Proven to bite: the Default Light chip set back to the blended value yields 6 findings and prints **2.60** against the 3.0 floor |
| No palette colour changed | `#D96A00` and Okabe–Ito's `#D55E00` are as they were. An earlier draft darkened both; compositing over the pane rather than the gutter made that unnecessary |
| `dotnet build DiffView.slnx -warnaserror` | clean |
| `dotnet test --solution DiffView.slnx` | 409 passed (399 before the plan) |
| New tests proven able to fail | six mutations, six kills, after a first pass with three survivors: one weak assertion (the viewport top), one unreachable guard (the run's padding test, now removed with the invariant written down), and one provably equivalent expression (the glyph's centring, kept and documented rather than tested) |
| Snapshot baselines moved | **30**, across 13 test methods, **none of which failed on its own** — a chip is glyph-scale against a 0.5 % tolerance. Found with the zeroed-comparer sweep, now the documented procedure and used for the fourth time in this branch |

## The change markers, weighed and replaced

| Done-when item | Result |
|---|---|
| The vocabulary is pinned | pass: `MarkerGlyphTests.The_vocabulary_is_one_family_of_operators` — `+`, `−` (U+2212), `≠` (U+2260), and nothing for an unchanged line |
| Every marker is heavy enough to scan | pass: `Every_marker_is_heavy_enough_to_scan` — a pair carrying one block of each kind, each marker's cell measured against the gutter background, all three over a 20-pixel floor. This is the property the change exists for, so it is the assertion rather than a detail beside one |
| Weight alone was not the fix | recorded: `+` `-` `~` semibold weighs 41 / **14** / 21 — a hyphen is a short bar at any weight, so the character had to change. The mutation that drops the weight and the two that restore the old characters each fail the ink test |
| `dotnet build DiffView.slnx -warnaserror` | clean |
| `dotnet test --solution DiffView.slnx` | 399 passed (397 before) |
| New tests proven able to fail | three mutations, three kills: the hyphen restored, the tilde restored, and the semibold weight dropped |
| Snapshot baselines moved | **30**, across 13 test methods — every frame that draws a changed row, `PresenterSnapshotTests` and `InlineSnapshotTests` included. **Not one of them failed on its own**: a glyph swap moves fewer pixels than the comparer's 0.5 % tolerance, so they were stale and green. They were found by zeroing `ChannelTolerance` and `MaxDifferingFraction` for one run, regenerating exactly what that flagged, and restoring the comparer — the third time in this branch that a change too small for the comparer had to be caught deliberately |

## Plan 00004 phases

| Phase | Status | Notes |
|---|---|---|
| 1 The arrow in the number cell | done | `DiffLineNumberMargin` draws a copy arrow on each block's anchor row, over the number, right-aligned to the numbers' edge; `DiffPanePresenter.CanCopyOut` carries the *other* side's flag; `PaneMetadata.BlockAtRow` and `ChangeBlock.LinesFor(side)` added; the padding and trailing-padding paths for a block a side has no lines in; `CopyArrowGlyph` extracted so the column and the margin drew the same arrow; 7 headless test cases, seven mutations killed |
| 2 The copy, and the column | done | The margin hit-tests the arrow before the row and raises `CopyOutRequested`, which the composite turns into a `CopyBlock` onto the other side; the anchored row's tooltip names the hidden number and the copy; `ChangeConnectorGutter` loses five public members and narrows to 16 px; two connector-arrow tests retired with the decision they pinned; 4 headless test cases, six mutations killed |
| 3 Evidence | done | `CopyArrowSnapshotTests` — the editable pair, the same pair read-only, and a one-sided block, in both variants; the direction asserted by which half of the zone the glyph's head fills; `LastColumnRight` exposed so a strayed arrow cannot report its own new home as correct; `DECISIONS.md` gains *The copy arrow takes the line number's cell* and marks the hit-order rule retired; 6 snapshot test cases, four mutations killed |

## Plan 00004 verification

| Done-when item | Result |
|---|---|
| The arrow is offered by the side it would copy from | pass: `The_arrow_is_offered_by_the_side_it_would_copy_from` — read-only shows none; making the right side editable puts arrows in the **left** pane and none in the right; and the reverse. `A_side_editable_before_the_template_applies_is_wired_too` covers the path a host setting the flag in XAML takes, which the property-change handler never sees |
| One arrow per block, on its first row | pass: `One_arrow_per_block_on_the_block_s_first_line` — exactly one arrow per block, each over the block's first line on that side, or over no line where the side has none |
| The hidden number is the only one hidden | pass: `The_only_numbers_missing_are_the_anchored_ones` — the numbers drawn with arrows on equal the numbers drawn with them off, minus exactly the anchor rows |
| A block a side has no lines in still offers its arrow | pass: `A_block_the_side_has_no_lines_in_puts_its_arrow_in_the_padding` and `A_one_sided_block_at_the_very_end_is_reached_in_the_trailing_padding` — the arrow lands in padding, costs no number, and the trailing case is reached even though a walk over the visual lines never gets there |
| The arrow costs no horizontal space | pass: `The_arrow_costs_the_margin_no_width` — the measured width is identical with arrows off and on, and exceeds the glyph. This is the premise of drawing over the number rather than beside it, so it is asserted rather than assumed |
| A click on the arrow copies; a click on a number does not | pass: `A_click_on_the_arrow_copies_the_block_out` and `A_click_on_a_number_still_only_moves_the_caret` — the copy lands on the *other* side and collapses the block; the cell below the arrow puts the caret on line 3 and copies nothing |
| The tooltip carries what the arrow displaced | pass: `The_anchored_row_s_tooltip_carries_the_number_it_stands_in_for` — the anchored row's tooltip names the line and the copy; a row without an arrow says nothing about copying |
| The connector column has no arrows left | pass: `The_connector_column_has_no_arrows_left` — with **both** sides editable, the state that used to paint two arrows per block, the column carries zero pixels of the arrow brush and measures 16 px |
| The arrows are painted, and point the right way | pass: `The_copy_arrows_are_painted_in_the_panes` — the head carries about twice the shaft's area, so the heavier half of the zone is the half the arrow points at, which needs no threshold and dies when the glyph is flipped. Every arrow pixel in each margin belongs to a zone the margin reported, and each zone is flush with `LastColumnRight` |
| A read-only pair shows every number | pass: `A_read_only_pair_shows_every_number_instead` — not one pixel of the arrow brush in either margin, and every line the pane shows carries its number |
| Both arrows on a row sit level | pass: `A_one_sided_block_puts_its_arrow_in_the_padding` — the arrow over a number and the arrow in padding are at the same window y. They were 1.2 px apart until the anchored one was centred on its row rather than on its text band |
| `dotnet build DiffView.slnx -warnaserror` | clean |
| `dotnet test --solution DiffView.slnx` | 396 passed (390 before phase 3, 383 before the plan) |
| New tests proven able to fail | seventeen mutations across the three phases, seventeen kills. Three survived a first pass: one test gap (the template-apply wiring), one code gap (a guard on an invariant its neighbour already enforced, now removed), and one badly aimed mutation. A fourth survived phase 3 until `LastColumnRight` existed — an arrow shifted four pixels reported its own new position, so every assertion followed it |
| Theme audit regenerated | `theme-audit compat` then `report` after the column width changed under `Themes/`: 0 low-contrast findings, drift test passes |
| Snapshot baselines moved | 22 regenerated for the narrower column — composite, find, navigation, syntax, view options, word diff, demo and the plan 00003 marks frame. `PresenterSnapshotTests` and `InlineSnapshotTests` are untouched, which is the evidence that only the composite's geometry moved |

## The modified-since-load bar, corrected

| Done-when item | Result |
|---|---|
| The bar covers what this session edited, and no more | pass: `The_bar_covers_the_line_s_own_row_and_not_the_padding_above_it` — on a line carrying two padding rows above it, the padding band holds zero pixels of the bar brush and the line's own row holds them. Before the fix that band held 68, which is what the test was written to see fail |
| Nothing else moves | the plan 00003 marks snapshot is byte-identical: its edited line 1 carries no padding above it, so the bar already covered exactly one row there. The defect only ever showed on a padded line, which no committed frame had |
| `dotnet test --solution DiffView.slnx` | 397 passed (396 before) |

## Plan 00003 phases

| Phase | Status | Notes |
|---|---|---|
| 1 Typing | done | No source change was needed. `LeftReadOnly` / `RightReadOnly` already reached the panes, and no layer turned out to rely on the document being immutable; 5 headless test cases, each proven able to fail |
| 2 Live re-diff | done | `LiveReDiff` / `ReDiffDelay` / `ReDiffNow()` / `IsEdited(side)`; `EffectiveSource` builds from the live document while keeping the source's encoding, path and title; the document, caret, selection, scroll and undo stack survive a rebuild; find results invalidated on edit; 6 headless test cases, each proven able to fail |
| 3 Dirty and save | done | `IsDirty` / `CanSave` / `Save` / `Revert` and `SaveOutcome`; `PaneWriter` in Core round-trips the encoding, the byte-order mark and the line endings; a `(LastWriteTimeUtc, Length)` stamp catches someone else's write and follows our own; the header carries a dirty marker; 20 unit and headless test cases, each proven able to fail |
| 4 Copy to side | done | `CanCopyBlock` / `CopyBlock` / `CopyCurrentBlock`, `CopyToLeftCommand` / `CopyToRightCommand` on Alt+Left and Alt+Right; per-block arrows in the connector gutter on a new `DiffView.GutterArrowBrush`, hit-tested before the polygon they sit inside; 10 headless test cases, five mutations killed and two survivors that removed a dead branch and a wrong one |
| 5 Feedback and polish | done | `ModifiedLines(side)` tracked across edits that move lines, drawn as a bar down the marker margin on a new `DiffView.ModifiedSinceLoadBrush` and explained in its tooltip; the strip names the sides holding unsaved edits; a revert clears both; 6 headless test cases, each proven able to fail |
| 6 Scale and hardening | done | `EditScalePerfTests` on the 200k pair — a re-diff costs 403 ms because a rebuild re-primes only what moved (4,000 lines), not the 1,243 ms a load from cold takes; the debounce collapses 20 keystrokes into 1 build; live re-diff is affordable at 200k and DiffPlex stays unvendored; 3 `Perf` measurements |

## Plan 00003, rendered evidence

Plan 00001 gave every phase that drew something a snapshot; plan 00003 did not, and its phases
assert only what the gutter and the margin *recorded*. `EditingSnapshotTests` closed that.

**Two of its four frames, and the three rows below them, were retired by plan 00004**, which moved
the copy arrows out of the connector column and into the panes' number margins:
`The_copy_arrows_are_painted_on_both_edges_of_the_gutter` no longer exists, and
`CopyArrowSnapshotTests` is where an arrow is now photographed. The rows are struck through rather
than deleted, so a reader who remembers them finds out where they went — the same treatment
`DECISIONS.md` gives the hit-order rule.

| Done-when item | Result |
|---|---|
| ~~The copy arrows are painted, and only where the gutter says~~ — retired by plan 00004 | ~~pass: `The_copy_arrows_are_painted_on_both_edges_of_the_gutter`~~ — with both sides editable every block carries two arrows; each zone holds more than 20 pixels of `DiffView.GutterArrowBrush`, and the count over the whole column equals the sum over the zones, so an arrow drawn anywhere else would fail even though it moves far too few pixels for the snapshot comparer to notice |
| ~~The arrows' geometry~~ — retired by plan 00004 | ~~pass: same test~~ — the leftward arrow starts at the column's left edge, the rightward one ends at its right, the two are level and do not overlap. The assertions pin that relationship rather than `ArrowSize`, so the glyph inside the zone can be redrawn without touching a test |
| ~~The arrows read as arrows~~ — retired by plan 00004, and worth reading anyway | the first frames showed the pair as one bowtie: two bare triangles meeting in the middle of the 24 px column. Each is now a head and a shaft with `InnerGap` unpainted at the centre, on Brian's comparison with Beyond Compare, whose arrows carry a shaft for the same reason. **The four snapshots passed unchanged across that redraw** — a 12 px glyph is 0.03% of a 900×600 frame and the comparer tolerates 0.5%, so the baselines were regenerated deliberately rather than caught. The pixel assertions, not the PNGs, are what guard a glyph this small |
| The modified-since-load bar is painted where it belongs | pass: `The_marks_an_edit_leaves_are_painted_and_named` — after one keystroke on line 1 the bar is in `DiffView.ModifiedSinceLoadBrush` at the marker margin's inner edge, absent from the margin's outer half where the diff's glyph sits, and absent from an unedited line |
| The dirty markers are on screen | pass: same test — the left header's `PART_Dirty` is visible, reads "Unsaved" and paints in the warning brush; the right header is not dirty; the strip's lane names the left side |
| What the pixels add over Phase 5 | with `RenderModifiedBar` mutated to draw nothing, all six `EditFeedbackTests` still pass and only the new test fails. The bookkeeping and the painting are separate claims, and until now only the first had evidence |
| `dotnet build DiffView.slnx -warnaserror` | clean |
| `dotnet test --solution DiffView.slnx` | 383 passed (379 before) |
| New tests proven able to fail | six mutations, six distinct failures: recording the leftward arrow's zone without drawing it; moving the rightward arrow off the column's edge; painting the arrows in the connector brush; drawing the bar at the margin's outer edge; recording a modified line without drawing its bar; and clearing the header's dirty marker |

## Plan 00003, Phase 6 verification

| Done-when item | Result |
|---|---|
| The re-diff loop measured on the 200k pair | pass: `EditScalePerfTests.An_edit_to_the_200k_pair_re_diffs_re_primes_and_repaints` — one keystroke costs 71 ms, the frame drawn while the model is stale costs 1 ms, the re-diff through prime and layout costs 403 ms of which the engine is 278 ms, and the frame after costs 13 ms. The control ends `Ready`, undegraded, with the two extents still equal |
| The priming cost per keystroke | pass: same test — a rebuild re-primes **4,000 lines, not 204,001**. Priming is proportional to the padding that moved, not to the document, which is why a rebuild is a third of the 1,243 ms a load from cold takes |
| The debounce holds at scale | pass: `Typing_a_run_of_keys_coalesces_into_one_rebuild_at_scale` — twenty keystrokes inside the window cost 378 ms in total (18.9 ms per key) and produce exactly **one** build, not twenty |
| The escape hatch is worth having | pass: `With_live_re_diff_off_a_keystroke_costs_nothing_beyond_the_keystroke` — with `LiveReDiff` false the same twenty keystrokes cost 298 ms (14.9 ms per key), the model does not move however far the clock is advanced, and `ReDiffNow()` rebuilds in 366 ms on demand. Live re-diff therefore costs about 4 ms per keystroke in bookkeeping |
| The measurement decides the open question | **Live re-diff is affordable at 200,000 lines**, so the threshold Phase 2 hedged against does not exist at this size and none is imposed. The DiffPlex vendoring decision closed in plan 00001 stays closed: the engine is 278 ms of the 403, well inside a debounce the user does not wait on, because the previous model stays on screen throughout |
| `dotnet build DiffView.slnx -warnaserror` | clean |
| `dotnet test --solution DiffView.slnx` | 379 passed; with `-p:IncludePerfTests=true`, **389** — the 10 `Perf` tests, 3 of them new |

## Plan 00003, Phase 5 verification

| Done-when item | Result |
|---|---|
| Modified-since-load marks in the marker margin | pass: `EditFeedbackTests.The_margin_draws_a_bar_on_the_lines_this_session_changed` — the margin's `LastModified` is empty before any edit, carries exactly the edited line after one, and stays empty on the pane that was not touched |
| The marks follow the text, not the line number | pass: `An_edited_line_is_marked_and_the_mark_moves_with_the_line` — a line is edited, then a whole line is inserted above it, and the mark moves down with the text it belongs to; `A_multi_line_insert_marks_every_line_it_added` covers the other half, where three inserted lines are all this session's work rather than only the one the caret sat on |
| The tooltip explains the mark | pass: `The_margin_tooltip_says_a_line_was_edited_even_where_the_diff_is_silent` — with identical sides the marker tooltip is normally null, and an edited line still gets one; on a line inside a change block the note is appended to the block summary, so a line that is both says both |
| Unsaved-changes state | pass: `The_strip_names_the_sides_holding_unsaved_edits` — the strip's lane is null while nothing is dirty, names the left side once it is edited, and names both once both are |
| Reverting clears the feedback | pass: `Reverting_clears_the_marks_and_the_lane` — after a revert the tracked set is empty, the margin draws no bars, and the strip's lane is null again |
| Automation names on the new decorators | pass: the strip's lane and the header's dirty marker each carry their text as `AutomationProperties.Name` and as a tooltip, so neither is colour alone; the margin's bar is described through `TooltipFor`, which the existing decorator sweep already covers |
| `dotnet build DiffView.slnx -warnaserror` | clean |
| `dotnet test --solution DiffView.slnx` | 379 passed (373 before the phase) |
| New tests proven able to fail | six mutations, six distinct failures: not shifting the marks when lines move; marking only the first line of a multi-line insert; leaving the marks behind on a revert; never drawing the bar; never naming an unsaved side in the strip; and returning null from the tooltip where the diff has nothing to say. The multi-line case survived its mutation on the first pass, which is why `A_multi_line_insert_marks_every_line_it_added` exists |
| Theme audit regenerated | `theme-audit compat` then `report` after the new `DiffView.ModifiedSinceLoadBrush`: 0 low-contrast findings, drift test passes |

## Plan 00003, Phase 4 verification

| Done-when item | Result |
|---|---|
| A block's lines replace the other side's, and the block collapses | pass: `CopyToSideTests.Copying_a_modified_block_collapses_it_and_leaves_the_sides_equal_there` — one modified block copied rightwards leaves the right document equal to the left and the change count at 0 once the re-diff lands |
| Insertions and deletions both work | pass: `Copying_an_insertion_puts_the_missing_lines_in_and_copying_back_takes_them_out` — copying the block rightwards inserts the line the right side lacked; copying the same block leftwards, in a fresh host, removes it instead |
| The document's ends are handled | pass: `Copying_a_block_at_the_very_end_does_not_strand_a_terminator` — appending past a last line that carries no terminator puts one in front, rather than joining the runs; `Copying_onto_an_unterminated_last_line_gives_it_the_source_terminator` is the mirror, where keeping the source's terminator is what makes the sides identical |
| Every block copied leaves the sides identical | pass: `Copying_every_block_makes_the_sides_identical` — the small fixture's blocks copied back to front, so an earlier copy cannot move a later block's lines out from under it, ending with equal documents and no changes |
| Undo takes a copy back | pass: `A_copy_is_one_undo_away_from_never_having_happened` — the copy goes through the editor's own document, so one undo restores both the text and the change count |
| A read-only target refuses | pass: `A_read_only_target_refuses_the_copy` — `CanCopyBlock` and `CopyBlock` are both false while the target is read-only, an out-of-range index is refused whatever the flags say, and the target document does not move |
| Commands follow the current block and the flags | pass: `The_commands_follow_the_current_block_and_the_read_only_flags` — unavailable while there is no current block (`CurrentChangeIndex` is -1), available once navigation picks one and the target is editable, and executing copies the block navigation is sitting on. Alt+Left and Alt+Right are the gestures, so the composite now binds 9 keys rather than 7 |
| ~~Arrows in the connector gutter~~ — retired by plan 00004 | ~~pass: `The_gutter_draws_an_arrow_only_towards_an_editable_side` — no arrows while both sides are read-only, rightward arrows only once the right is editable, both once both are; `An_arrow_is_hit_before_the_polygon_it_sits_inside` pins the hit-test order~~. Both tests went with the arrows when they moved into the line-number margins; `CopyArrowMarginTests` is where the same questions are asked now. This row read as a live pass for two deleted tests until plan 00010 checked the prose against the test tree |
| `dotnet build DiffView.slnx -warnaserror` | clean |
| `dotnet test --solution DiffView.slnx` | 373 passed (363 before the phase) |
| New tests proven able to fail | five mutations killed: dropping the terminator that an append past an unterminated last line needs; ignoring the read-only flag in `CanCopyBlock`; reading the block's ranges from the wrong side; and drawing arrows towards read-only sides. **Two mutations survived, and both were the point**: they showed that a "copied run needs a terminator" branch was unreachable — a block is a maximal run of changed rows, so a run reaching one side's last line reaches the other's — and that a "trim the stranded terminator" branch was not merely untested but wrong, since keeping the source's terminator is exactly what makes the sides identical. Both were removed, and the second is now pinned by a test |
| Theme audit regenerated | `theme-audit compat` then `report` after the new `DiffView.GutterArrowBrush`: 0 low-contrast findings, drift test passes |

## Plan 00003, Phase 3 verification

| Done-when item | Result |
|---|---|
| `IsDirty(side)` tracks unsaved edits | pass: `SaveTests.An_edited_pane_is_dirty_saves_and_comes_back_clean` — clean on load, dirty after a keystroke, clean again after the save, with the header's `IsDirty` following it |
| `Save` writes with the file's encoding, mark and line endings | pass: same test — a UTF-8-with-mark, CRLF file is edited and written back with its mark intact as the first three bytes and its CRLF convention preserved, though the editor holds LF internally. The byte-level cases are `PaneWriterTests`: a marked UTF-8 file, an unmarked one, UTF-16 LE and BE, UTF-32, a Latin-1 fallback, and a source built from a string, each round-tripping byte for byte, plus `An_edit_to_one_line_changes_only_that_line_bytes` |
| A file changed on disk is reported and nothing is written | pass: `A_file_changed_on_disk_is_reported_and_nothing_is_written` — someone else's write lands while the pane holds edits; `Save` answers `ChangedOnDisk`, their bytes are untouched, and the pane keeps both its edits and its dirty flag |
| A side with no file reports rather than throwing | pass: `A_side_with_no_file_reports_rather_than_throwing` — `CanSave` is false and `Save` answers `NoPath` |
| A clean side writes nothing | pass: `Saving_a_clean_side_writes_nothing` — `NotDirty`, and the file's last-write time does not move |
| Our own write is not mistaken for someone else's | pass: `A_save_lets_the_next_one_through_rather_than_seeing_its_own_write_as_a_conflict` — the stamp follows each successful save, so a second save succeeds where a stale stamp would have reported a conflict |
| Reverting restores the source text | pass: `Revert_puts_the_source_text_back_and_rebuilds` — the document returns to the assigned text, the side is clean and unedited, the header's marker clears, and the rebuilt model's block count returns to what it was before the edit |
| The dirty state is visible | pass: `DiffPaneHeader.IsDirty` drives a `:dirty` pseudo-class and a `PART_Dirty` marker carrying its own tooltip and automation name; the strip reports the save outcome through the existing warning lane |
| `dotnet build DiffView.slnx -warnaserror` | clean |
| `dotnet test --solution DiffView.slnx` | 363 passed (343 before the phase) — 14 `PaneWriterTests` and 6 `SaveTests` |
| New tests proven able to fail | seven mutations, seven distinct failures: never writing the byte-order mark; counting a CRLF pair as two terminators; disabling the disk-change check; not re-stamping after our own write; clearing dirty but not edited on revert; saving a clean side anyway; and reporting the wrong outcome for a pathless side |
| Theme audit regenerated | `theme-audit compat` then `report` after the header's dirty marker: 0 low-contrast findings, drift test passes |

## Plan 00003, Phase 2 verification

| Done-when item | Result |
|---|---|
| A keystroke rebuilds the model once the debounce elapses | pass: `LiveReDiffTests.An_edit_rebuilds_the_model_from_the_live_text_after_the_debounce` — the model's `Version` and block count are unchanged while the edit rests, and both move once `ReDiffDelay` passes, with the metadata's line count catching up to the document's |
| The rebuild reads the live text, not the assigned source | pass: same test — the new block count can only come from text the `PaneSource` never carried. `EffectiveSource` builds a source from the document while keeping the original's encoding, path and title, which is what a save writes back with |
| The document, caret, selection, scroll and undo stack survive | pass: `The_rebuild_keeps_the_document_the_caret_the_selection_and_the_undo_stack` — `Assert.Same` on the `TextDocument` instance across the rebuild, with the caret offset, selected text and scroll offset unchanged, and the edit still undoable afterwards back to the original text |
| Keystrokes coalesce | pass: `Keystrokes_inside_the_window_coalesce_into_one_build` — four keystrokes, each advancing the clock to just short of the delay, leave the version untouched; one build lands after the last, moving it by exactly one |
| Find results are invalidated | pass: `The_matches_an_edit_invalidated_are_dropped_rather_than_left_pointing_at_moved_text` — matches found before an edit are dropped when it lands, because their offsets index text that has moved |
| Live re-diff can be turned off | pass: `With_live_re_diff_off_the_model_waits_for_an_explicit_rebuild` — with `LiveReDiff` false the debounce elapses four times over with no build, the side still reports as edited, and `ReDiffNow()` rebuilds on demand. This is the escape hatch Phase 6 will size against the 200k pair |
| A replaced document stops arming re-diffs | pass: `Assigning_a_source_again_clears_the_edited_flag_and_stops_the_old_document_talking` — after a new source lands, editing the abandoned document changes nothing and arms nothing. This test found two real defects while it was being written; see *Decisions* |
| `dotnet build DiffView.slnx -warnaserror` | clean |
| `dotnet test --solution DiffView.slnx` | 343 passed (337 before the phase) |
| New tests proven able to fail | six mutations, six distinct failures: returning the assigned source from `EffectiveSource` when the side is edited; dropping the `LiveReDiff` gate; never unsubscribing the replaced document; skipping the find invalidation; replacing the document on a re-diff the way a source assignment does; and collapsing the debounce to zero |

## Plan 00003, Phase 1 verification

| Done-when item | Result |
|---|---|
| Flipping `IsReadOnly` lets a pane accept typing | pass: `EditingTests.An_editable_pane_accepts_typing_while_its_neighbour_stays_read_only` — with `LeftReadOnly` cleared, a keystroke lands in the left document and its length grows by one, while the right pane, still read-only, does not move under the same keystroke |
| No layer relies on the document being immutable | pass: `Typing_past_the_model_leaves_every_visible_row_rendered_and_raises_no_fault` — three lines are appended past the end of what the model knows, with nothing rebuilding. `PaneMetadata.LineCount` stays behind `Document.LineCount`, `Knows` is false for the new lines, `KindOf` answers `Unchanged`, `BlockAt` and `RowOf` answer `null`, the frame still paints, no `RenderFault` is raised and the state does not fail. The bounds-check plan 00001 paid for is what absorbs the disagreement |
| Undo and redo are the editor's own | pass: `Undo_restores_the_document_and_the_editor_owns_the_stack` — `CanUndo`, undo restores the text exactly, `CanRedo`, redo reapplies it |
| Paste follows the property in both directions | pass: `Pasting_follows_the_property_in_both_directions` — `CanPaste` is false while read-only and true once cleared, the paste lands, and setting the property back on makes `CanPaste` false again and leaves the next keystroke and paste with no effect |
| Scroll coupling survives an edit | pass: `An_edit_does_not_disturb_the_other_pane_scroll_coupling` — the appended line is asserted to have landed first, then a 40px scroll on the edited pane still moves the other to the same offset |
| `dotnet build DiffView.slnx -warnaserror` | clean |
| `dotnet test --solution DiffView.slnx` | 337 passed (332 before the phase) |
| New tests proven able to fail | two mutations, five failures. Unbounding `PaneMetadata.Knows` (dropping the `<= LineCount` half) failed the stale-model test; pinning `_leftPane.IsReadOnly = true` in the composite's property handler failed the other four. The scroll-coupling test survived both on its first draft — it asserted the coupling without asserting the edit had landed — and was strengthened until the mutation killed it too |

## Phase 11 verification

| Done-when item | Result |
|---|---|
| The same fixtures render in unified form | pass: `InlineDiffViewTests.The_pane_holds_the_two_sides_unified_and_the_change_counts_match_the_side_by_side_view` composes the small pair's text independently, line by line from the side each unified line names, and finds it equal to `PaneDocument.Text`, with the editor's line count equal to the table's; `Every_visible_row_is_filled_by_its_own_kind_and_none_of_them_is_padded` walks the rendered frame and finds every row filled by its own kind, the markers agreeing glyph for glyph, and not one padded line — a unified document holds every line it shows, so nothing primes |
| Matching change counts | pass: the same test compares the two controls side by side — `ChangeCount`, `RowCount` and the strip's `+3 −5 ~2` and `5 changes` are the same numbers, one builder producing one model |
| The same find results | pass: `InlineFindTests.The_matches_are_the_side_by_side_view_own_minus_the_context_lines_it_shows_twice` — the side-by-side view's four matches for `Greeter` map to the unified view's three, the one dropped being the right line of a context row, whose text the left line already carries on screen; every surviving match is on the line it names with the query under it. `Over_changed_rows_only_the_two_views_find_exactly_the_same_matches` closes the gap the other way: with no context row searched, the counts and sides are identical. `F3_walks_the_matches_down_the_pane_selecting_each_in_turn` walks them in line order and wraps; `An_invalid_regular_expression_shows_the_error_inline_and_the_state_stays_ready` and `Escape_closes_the_bar_drops_the_highlights_and_returns_focus_to_the_pane` are the Phase 8 behaviours over one pane |
| The same failure behaviour | pass: `A_binary_side_fails_the_build_and_the_banner_offers_a_retry` — `Empty → Building → Failed`, the error banner with Retry, no model, no composed text, the strip failing; `A_throwing_decorator_degrades_the_control_and_the_text_still_renders` — one fault, `Degraded`, the generator disabled, every line still rendered, and the log line naming the pane `unified` rather than a side |
| The find scope control collapses to the single pane | pass: `The_scope_control_is_gone_and_the_scope_stays_both` — `DiffFindBar.ShowScope` is false, and a host that assigns `FindScope.Left` gets `Both` back while its other options are kept; the strip's find lane carries the count with no scope to name |
| Line numbers, navigation and the word diff over unified rows | pass: `The_gutter_numbers_each_line_on_its_own_side_and_leaves_the_other_column_empty` (a context line fills both columns, a removed or added line one, and the tooltip names the side); `A_modified_row_shows_both_of_its_lines_with_the_word_pieces_of_the_side_each_belongs_to` (each half highlighted over its own changed word); `F7_walks_the_blocks_and_the_border_covers_the_block_own_unified_lines` (the border spans the block's unified lines, which outnumber its rows); `The_caret_lane_names_the_line_on_its_own_side_not_the_unified_one` |
| Rendered under every theme target | pass: `Renders_under_every_theme_target_with_no_binding_or_resource_warnings` over all ten targets, with the header's own token sampled from the frame and the log sink asserting no warnings |
| Automation names | pass: `Every_decorator_the_unified_view_builds_carries_an_automation_name` sweeps the pane, both its margins, the strip and the find bar at runtime; the XAML guard counts `InlineDiffView` as interactive |
| Snapshot | `InlineSnapshotTests.The_unified_view_renders` Light and Dark — a block's removals above its additions, a number column per side, `+` / `−` / `~` markers, word-level pieces on the modified pair and the current block outlined; reviewed and approved |
| Core model | pass: `InlineDocumentTests`, 9 cases — one line per row when the sides are identical, every displayed line exactly once with the counts adding up, removals before additions inside a block with each side keeping its order, a modified row's kind on both halves, the right line of a context row mapping to nothing, out-of-range lines and blocks answering rather than throwing, every block a contiguous range holding exactly its own rows over a 600-line pair, and an unaligned pair printing every left line before every right |
| `dotnet build DiffView.slnx -warnaserror` | clean |
| `dotnet test --solution DiffView.slnx` | 332 passed (295 before the phase); with `-p:IncludePerfTests=true`, 339 |
| New tests proven able to fail | six mutations, each caught: emitting a block's additions before its removals; reading the word pieces from the pane's `Side` instead of the line's; drawing the current-block border over the model's rows instead of the block's unified lines; drawing the unified document's own numbers in the gutter; logging the unified pane as the left side; and keeping the find matches the unified view cannot show |
| Trimmed publish (`linux-x64`, self-contained) | succeeds, 0 IL warnings, 57 MB |
| Demo | pass: the published binary run as `--unified --left src/DiffView.Core/PaneSource.cs --right src/DiffView.Core/TextProbe.cs` logs `Syntax highlighting on the unified pane: csharp`, then `Build 1 completed in 6.4 ms: 151 rows, 25 blocks (+23 -31 ~61)` and `State "Building" → "Ready"` with no fault — the same model the side-by-side run reports for the same pair. The window itself could not be screenshotted from this session (XWayland refuses the grab — **this was wrong**, and `AGENTS.md` §9 has the working recipe); the headless snapshots are the pixels' evidence |
| Theme audit regenerated | `theme-audit compat` then `report` after `Themes/InlineDiffView.axaml`: the DiffView consumer moves from 5 files to 6 and 56 references to 65, with no new key and 0 low-contrast findings; the drift test passes |

## Phase 10 verification

| Done-when item | Result |
|---|---|
| 200k-line fixture opens and scrolls without visible stalls; the 1 MB line renders; numbers in `PROGRESS.md` | pass: `ScalePerfTests` (`Perf` trait) — the 200,000-line pair (204,001 rows, 4,000 blocks) builds in 297 ms, is loaded, primed and laid out 1,243 ms after the sources are assigned, paints its first frame in 14 ms, and scrolls to the middle, to the end and back in 20 / 17 / 17 ms; the one-megabyte single line builds in 16 ms, is up in 612 ms, paints in 55 ms and scrolls sideways to the middle of the line in 54 ms. Both are in *Measurements*. The build is well inside the budget, so DiffPlex is **not** vendored (`DECISIONS.md`) |
| Headless test: a `FontSize` change leaves both extents equal | pass: `ViewOptionsTests.A_font_size_change_re_primes_both_panes_and_leaves_their_extents_equal` — `PaneFontSize = 22` gives taller rows and a taller document with the two extents still equal, and clearing it back to `NaN` returns the panes to the size their own theme sets, extents equal again; `A_pane_font_family_change_reaches_both_panes_and_clears_back_to_the_theme` is the family's half |
| Demo runs cleanly on this Linux box; Windows and macOS runs are recorded when available | pass: the demo boots on this Wayland session against two `.cs` files, colourises both panes, builds and reaches `Ready` with no fault; its View menu now carries whitespace, line endings, tab width and pane font size. Windows and macOS runs are still owed; the window itself cannot be screenshotted from this session (XWayland refuses the grab — **this was wrong**, see `AGENTS.md` §9) |
| `ShowWhitespace`, `ShowLineEndings`, `TabWidth` | pass: `Whitespace_and_line_ending_glyphs_reach_both_panes_and_put_more_ink_on_the_page` (the options reach both panes' `TextEditorOptions` and the frame gains ink, which returns exactly to its old count when they go off) and `A_tab_width_change_moves_text_sideways_and_leaves_the_rows_and_the_extents_alone` (the first text column moves right, the line height does not move, the extents stay equal, and a width of 0 is floored to 1) |
| Mixed-line-ending notice | pass: `Mixed_line_endings_are_noticed_in_the_state_and_the_strip` — a CRLF/LF pair leaves the control `Degraded` with the warning in `StateMessage`, the strip's transient lane carrying it as a warning, and the header naming the convention per side |
| Font-family fallback list for Linux/macOS/Windows | already in `Themes/DiffView.axaml`: `Cascadia Mono, Consolas, Menlo, DejaVu Sans Mono, monospace` — the first installed family of the stack, with the tests overriding the key with the bundled font so frames stay machine-independent |
| Copy selection works per pane; read-only is enforced against paste and typing | pass: `InteractionTests.Each_pane_copies_its_own_selection_and_read_only_holds_against_typing_and_pasting` — each pane copies its own selection to the clipboard (read back through `TryGetTextAsync`), and with `INJECTED` on the clipboard neither `Paste()` nor a keystroke changes a character in either document; `CanPaste` is false while read-only. `DiffPanePresenterTests.IsReadOnly_is_honoured_and_defaults_to_true` covers typing at the presenter |
| Focus visuals; automation names on every decorator | pass: `The_focused_pane_is_accented_in_its_header_and_F6_moves_the_accent` — no accent pixels while nothing has focus, the accent under the focused pane's header only, and F6 moves it to the other side; `Every_decorator_the_composite_builds_carries_an_automation_name` sweeps the panes, both margins of each, the connector gutter, the minimap, the status strip and the find bar at runtime, where the XAML guard cannot see the margins because they are built in code |
| Snapshot | `ViewOptionsSnapshotTests.The_view_options_and_the_focus_accent_render` Light and Dark — tab arrows, space dots and `\n` glyphs at a tab width of 8 and a pane font of 16, with the focus accent under the right header; reviewed and approved |
| `dotnet build DiffView.slnx -warnaserror` | clean |
| `dotnet test --solution DiffView.slnx` | 295 passed (285 before the phase); with `-p:IncludePerfTests=true`, 302 — the 7 `Perf` tests, 2 of them new |
| New headless tests proven able to fail | six mutations: dropping `ShowSpaces`/`ShowTabs`/`IndentationSize` failed the whitespace and tab-width tests; clearing the pane font instead of setting it failed the font test; not pushing focus into the headers failed the focus test; dropping the margins' automation name failed the decorator sweep; and reporting the mixed-line-ending warning as a success failed the notice test |
| Theme audit regenerated | `theme-audit compat` then `report` after the new `DiffView.FocusAccentBrush`: `docs/theme-audit.md` scores it 5.22:1 (light) and 6.45:1 (dark) against the header background, 0 low-contrast findings, and the drift test passes |

## Phase 9 verification

| Done-when item | Result |
|---|---|
| The trimmed publish of the demo succeeds and colourizes a C# fixture at runtime | pass: `dotnet publish -c Release -r linux-x64 --self-contained true` with `TrimMode=link` gives **0 IL warnings** and needs no `TRIMMING.md` wiring — TextMateSharp keeps its grammars as embedded resources and parses them with its own parser, so nothing is reflected over; `TextMateSharp.dll`, `TextMateSharp.Grammars.dll`, `Onigwrap.dll` and `libonigwrap.so` are in the output, which grew from 51 MB to 57 MB. The published binary run against `src/DiffView.Core/PaneSource.cs` and `TextProbe.cs` logs `Syntax highlighting on the "Left" pane: csharp` and the same for the right, then `State "Building" → "Ready"` with no fault. The window itself could not be screenshotted from this session (XWayland refuses the grab — **this was wrong**, see `AGENTS.md` §9), so the pixels are the headless snapshots' evidence; a look at the running window is left for the user |
| Headless: unknown extension does not throw and falls back to plain text with state `Ready` | pass: `SyntaxTests.An_extension_no_grammar_claims_leaves_plain_text_and_the_state_stays_ready` — the small pair under `left.txt` / `right.txt` leaves `SyntaxLanguageId` null on both panes, one foreground on the first line, `Ready`, no fault, and the row kinds still drawn; `A_source_with_no_name_at_all_stays_plain_text` covers the source with neither path nor title, and `The_grammar_follows_the_path_when_the_source_has_one` the path route (the title route is what every other test uses) |
| Headless: a grammar install that throws puts the control in `Degraded`, names the grammar, and diff highlighting is unaffected | pass: `A_grammar_that_will_not_install_degrades_the_control_names_it_and_leaves_the_diff_highlighting` — the left pane's install throws through the `SyntaxInstallerForTesting` seam: exactly one fault, `Source` `SyntaxHighlighting` and `Subject` `csharp`, the message and `StateMessage` both naming it, that pane back to one foreground, `Degraded`, and the modified and inserted row fills still drawn on both sides while the right pane stays colourised |
| Snapshot: C# and JSON fixtures colorized under the diff backgrounds in both theme variants | pass: `SyntaxSnapshotTests.A_colourised_pair_renders_under_the_diff_backgrounds` × {Csharp, Json} × {Light, Dark} — keywords, types, strings and numbers coloured by Dark+ / Light+ over the inserted, deleted and modified fills, with the word-level pieces and the change border still on top; reviewed and approved. `fixtures/json` is the new pair |
| Pixel assertion: syntax colour is present under an inserted row's background — the two layers compose | pass: `Syntax_colour_and_the_inserted_fill_compose_on_the_same_row` — on the first inserted row of the right pane, the inserted fill composited over the pane background is on screen *and* more than one of the token colours that row's runs carry is painted inside the same band |
| Headless: the toggle | pass: `Turning_the_toggle_off_returns_the_panes_to_plain_text_and_turning_it_on_colours_them_again` — `UseSyntaxHighlighting = false` removes both installations and returns the first line to one foreground; back on, the grammar returns and the state stays `Ready` |
| Headless: the theme follows the variant | pass: `The_syntax_theme_follows_the_variant` — the first token's own colour on `using System;` changes when the application variant goes Light → Dark, and the pane is still colourised by the same grammar |
| `dotnet build DiffView.slnx -warnaserror` | clean |
| `dotnet test --solution DiffView.slnx` | 285 passed (273 before the phase) |
| New headless tests proven able to fail | six mutations: dropping `SetGrammar` failed seven of the twelve (both colourisation tests, the theme and toggle tests, all four snapshots and the pixel assertion); pinning the syntax theme to Light+ failed the variant test and the two Dark snapshots — and, before the test was sharpened to read the first token's colour rather than the line's whole colour set, it passed under that mutation because the pane's own foreground moves with the palette; dropping the fault report failed the degraded test; making `Remove` a no-op failed the toggle test; resolving every file to the C# grammar failed the unclaimed-extension test and the JSON snapshots; and treating a nameless source as `x.cs` failed the no-name test |

## Phase 8 verification

| Done-when item | Result |
|---|---|
| Headless: Ctrl+F opens the bar with focus in the query box; Esc closes it and focus returns to the pane that had it | pass: `FindTests.Ctrl_F_opens_the_bar_with_focus_in_the_query_box_and_Escape_closes_it_and_returns_focus` — with the right pane focused and one line of it selected, Ctrl+F opens the bar, pre-fills "Greeter" from the selection and puts the caret in the query box; the strip reads "find · both" before the search and "find 4 matches · both" after it, the bar "4 matches (L 2 · R 2)", both panes carry their two matches and the minimap its rows; Escape closes the bar, drops every highlight and the result, and the right pane has focus again |
| Headless: in `Both` scope with hits on both sides, F3 walks the matches in row-then-side order, and the presenter holding the current match has focus and the match selected | pass: `In_both_scope_F3_walks_the_matches_in_row_then_side_order_and_the_pane_holding_one_has_it_selected` — the four matches equal an independent walk of the alignment table (left line before right line within a row), a fresh result has no current match, and each F3 lands on the next one with its pane focused, the match selected, `CurrentSearchMatch` set on that pane and null on the other, the bar reading "match i of 4 (L 2 · R 2)", the strip "find i of 4 · both", and both panes at the same offset; the walk wraps at either end |
| Headless: switching scope L → R → Both re-runs the search and the counts and highlights change accordingly | pass: `Switching_the_scope_re_runs_the_search_and_the_counts_and_highlights_follow` — through the bar's own properties, as a click drives them: Left leaves `RightCount` 0, the right pane with no matches and no drawn rectangles, and the strip "find 2 matches · left"; Right mirrors it; Both restores four; Match case with a lower-case query gives "no matches" |
| Headless: an invalid regex shows the inline error, leaves no highlights, and the control state stays `Ready` | pass: `An_invalid_regular_expression_shows_the_error_inline_leaves_no_highlights_and_the_state_stays_ready` — `Greet(er` under Regex puts "Invalid regular expression…" in the bar, clears both panes' matches and the count, leaves `State` at `Ready` and the current match at -1, logs one `Warning` under `DiffView.Find`, and the pattern itself never reaches the log; `Greet(er)?` clears the error and the matches come back |
| Headless: a query with more than `MaxMatches` hits on the 10k-line fixture shows the truncation notice and the UI stays responsive | pass: `More_hits_than_the_cap_truncate_with_a_notice_and_the_search_runs_off_the_UI_thread` — a generated 10,000-line pair (every line holding the needle, so 20,000 hits against the default 10,000 cap): the search runs off the UI thread, `Truncated` is set, exactly `MaxMatches` matches are kept, the bar and the transient lane both read "Showing the first 10,000 matches", the frame still renders with match rectangles, and the walk works over the capped matches |
| Headless: the search worker never touches the live document — a search runs to completion while the UI thread holds the document in an update | pass: `The_search_completes_while_the_UI_thread_holds_a_document_in_an_update` — the searcher is held on a gate until the UI thread has opened `TextDocument.RunUpdate()`, and the worker then reads its `DocumentPaneText` snapshot and completes with the four matches; capturing on the worker instead makes it throw from `TextDocument.VerifyAccess` |
| Snapshot: match highlights sit above the diff backgrounds and below the selection, current match distinct, in both theme variants | pass: `FindSnapshotTests.The_find_bar_and_the_match_highlights_render` Light and Dark — the bar over the panes with the scope segmented control and "match 2 of 7 (L 4 · R 3)", every `_name` highlighted (including over word-diff pieces on modified rows), the current match on the right pane in the current-match brush under its selection, ticks in the minimap, "find 2 of 7 · both" in the strip; reviewed and approved. `FindTests.Match_highlights_sit_above_the_row_fill_and_below_the_selection` asserts the composited pixels: the match brush over the pane background on an unchanged row, and the selection over the current-match brush once it is current |
| The sentinel log test's find leg, owed since Phase 5 | pass: `SideBySideDiffViewTests.The_log_never_carries_document_text_and_each_state_transition_appears_exactly_once` now searches for the sentinel — which is document text, because Ctrl+F pre-fills the query from the selection — walks to a match, and asserts the `DiffView.Find` line reports "4 match(es)" while no record anywhere holds the sentinel |
| `dotnet build DiffView.slnx -warnaserror` | clean |
| `dotnet test --solution DiffView.slnx` | 273 passed |
| New headless tests proven able to fail | the Ctrl+F and F3 tests failed for real before the focus fix — a query box that has only just become visible has not been measured and cannot take focus, and with nothing inside the composite focused the ancestor key bindings never ran; disabling `SearchMatchRenderer.DrawCore` then failed the pixel, scope, truncation and both snapshot tests; dropping the truncation notice, the bar's error text, and the UI-thread capture failed the cap, regex and update tests respectively |
| Trimmed publish (`linux-x64`, self-contained) | succeeds, 0 IL warnings, 51 MB |
| Demo launched on this machine | boots, builds the bundled pair and logs its transitions with no fault or error; the find bar itself is exercised headlessly, and the demo's View menu now carries Find (Ctrl+F) |

## Phase 7 verification

| Done-when item | Result |
|---|---|
| Headless: `NextChange` from the top lands on `Blocks[0].FirstRow`; at the last block it stops and the status strip says so | pass: `NavigationTests.NextChange_from_the_top_lands_on_the_first_block_and_stops_at_the_last_with_the_strip_saying_so` — the first block is the current one in both panes with its border drawn in the token colour over its rows, the strip reads "change 1 of 5", every subsequent block lands in view with both panes at the same offset, the sixth press stays at 5 with "No next change" in the lane; first, previous at the first, last, and the clamping setter are covered too |
| Headless: minimap pixel → bucket → row mapping is correct at top, middle, bottom on the 200k-line fixture | pass: `OverviewTests.The_minimap_maps_pixels_to_buckets_to_rows_at_top_middle_and_bottom_on_the_200k_line_fixture` — a generated 200,000-line pair (204,001 rows) in a 400 px minimap; at buckets 0, 200 and 399 the first row, the end row, the round trip through `BucketOfRow`, the strongest kind and the click's first changed row all match an independent computation; `A_minimap_click_in_the_composite_jumps_both_panes_and_the_viewport_tracks_the_scroll` covers the click and the viewport rectangle in the composite |
| Headless: connector polygons for visible blocks have the expected left and right extents; a headless click on a polygon makes that block the current change; a headless drag on empty gutter space resizes the panes | pass: `Connector_polygons_have_the_expected_extents_a_click_selects_the_block_and_a_drag_resizes_the_panes` — one polygon per block, tops at the block's first row, the left bottom after its modified plus deleted rows and the right bottom after its modified plus inserted rows, the gutter's row tops agreeing with the pane's; a click inside the tallest polygon selects its block; a drag on the unchanged first row widens the left pane and raises `SplitRatio` |
| Headless: F6 moves focus between the panes | pass: `F7_and_Shift_F7_navigate_and_F6_switches_panes` — F7 and Shift+F7 walk the changes from a focused pane, F6 alternates the focused pane both ways, and clearing `KeyBindings` disarms them |
| Tooltips on line numbers and markers | pass: `TooltipTests.Line_numbers_name_the_counterpart_and_markers_name_the_block` — "Line 2 · right line 3", "Line 17 · no right line", "Line 2 · no left line" for the inserted using, "Change 5 of 5 · +0 −5 ~1" for the block holding the deleted and modified lines, the pointer over the line-number margin bringing the text up and leaving clearing it; the connector and minimap tooltips are asserted in `OverviewTests` |
| Snapshot: minimap, connectors and the current-block border on the small fixture in both theme variants | pass: `NavigationSnapshotTests.Minimap_connectors_and_the_current_block_render` Light and Dark with change 3 current, reviewed and approved; the ten composite and demo baselines re-approved with the gutter and minimap columns |
| Navigation with no changes, and a new model clearing the current change | pass: `Navigation_without_changes_says_so_and_a_new_model_clears_the_current_change` |
| `dotnet build DiffView.slnx -warnaserror` | clean |
| `dotnet test --solution DiffView.slnx` | 264 passed |
| New headless tests proven able to fail | the minimap's round trip failed at the middle bucket until `BucketOfRow` became the exact inverse of `FirstRowOfBucket`; the marker tooltip test expected `~0` for a block that holds a modified line above its deletions and the line-number test expected a counterpart for the inserted using — both expectations were wrong and were corrected against the model |
| Trimmed publish (`linux-x64`, self-contained) | succeeds, 0 IL warnings, 51 MB |
| Demo launched on this machine | boots with the connector gutter and the minimap beside the panes, builds the bundled pair, logs its transitions; no fault or error in the log |

## Phase 6 verification

| Done-when item | Result |
|---|---|
| Headless: the renderer's word rectangles for a `Modified` row cover exactly the `PieceRange` columns, in both panes, and the cache is populated only for rows that were rendered | pass: `WordDiffTests.Word_rectangles_cover_exactly_the_piece_columns_in_both_panes_and_the_cache_holds_only_rendered_rows` — with the modified row below a 180 px viewport the cache is empty and nothing is drawn; scrolled into view, the cache holds that one row, each drawn rectangle's left and right equal the visual line's x at the piece's start and end columns over the full row height, the pieces name exactly the changed words on each side and concatenate to the line, and the pixels inside the first rectangle carry the composited word brush while those just outside carry the plain row tint |
| Headless: the 1 MB single-line fixture renders without word-level pieces and the tooltip says so | pass: `The_one_megabyte_single_line_renders_without_pieces_and_the_marker_tooltip_says_so` — a generated 1,000,000-character line against a copy with its tail changed: `Degraded` with `LongLinesSkipped`, no pieces and no rectangles on either side, the row still drawn as modified; the marker margin's tooltip under the pointer names the limit and clears when the pointer leaves. Timing in *Measurements* |
| Snapshot: a `Modified` row shows only the changed words highlighted, in both theme variants | pass: `WordDiffSnapshotTests.A_modified_row_shows_only_the_changed_words` Light and Dark — two modified rows with two and three highlighted pieces each, reviewed and approved; the composite and demo snapshots re-approved with the highlights on their modified rows |
| Headless: toggling `IgnoreWhitespace` removes whitespace-only diffs and the status strip reflects the option | pass: `Toggling_IgnoreWhitespace_removes_whitespace_only_diffs_and_the_strip_reflects_the_option` — one modified row becomes none, the identical banner appears, the strip reads "ignore whitespace", and the option reaches the cache; off again restores the change |
| `WordDiff` and `MaxWordDiffLineLength` wired through with a rebuild on change | pass: `Word_diff_off_draws_nothing_and_character_mode_reaches_the_cache`; the limit rides in the same options record and the long-line test exercises it |
| `dotnet build DiffView.slnx -warnaserror` | clean |
| `dotnet test --solution DiffView.slnx` | 255 passed |
| New headless tests proven able to fail | the geometry test's first run under the earlier nullable-flow draft did not compile until the lookup carried `NotNullWhen`; the snapshot and composite baselines mismatched on the highlights before review, as they must |
| Trimmed publish (`linux-x64`, self-contained) | succeeds, 0 IL warnings, 51 MB |
| Demo launched on this machine | boots, builds the bundled pair, shows the highlights on its modified rows; no fault or error in the log |

## Phase 5 verification

| Done-when item | Result |
|---|---|
| Headless: with a sentinel string in both sources, the captured log after build, render and a forced `RenderFault` never contains it, and each state transition appears exactly once at `Information` | pass: `SideBySideDiffViewTests.The_log_never_carries_document_text_and_each_state_transition_appears_exactly_once` — no record's message or exception text carries the sentinel or a fixture word; `Empty → Building`, `Building → Ready`, `Ready → Degraded` each once under `DiffView.Build`; the fault once at `Error` under `DiffView.Render` with its exception. The find leg waits for Phase 8 |
| Headless: the composite renders under all ten theme targets with zero binding and resource warnings | pass: `Renders_under_every_theme_target_with_no_binding_or_resource_warnings` — Ready under each target, the header painting its own token, the bridge silent in every area |
| Unit: every `DiffView.*` pair meets its floor under all ten targets — status pills ≥ 4.5:1 on their fill and ≥ 7:1 on the page | pass: four page pairs added at floor 7.0 to `contrast-pairs.json`; the Dark status foregrounds brightened one step to clear Semi Dusk and Simple Dark (see `DECISIONS.md`); `theme-audit report` shows 0 low-contrast findings over 34 pairs × 10 targets × 2 palettes, held by `ReferenceAuditTests` |
| Headless: a `Success` message clears after its delay under a test `TimeProvider`; a `Failure` sticks until dismissed; a new message cancels the pending clear | pass: `StatusControllerTests` on `FakeTimeProvider` (five cases, including active and state sticking and disposal), and `The_status_strip_shows_the_focused_panes_caret_and_a_failure_can_be_dismissed` through the strip |
| Headless: swapping `DiffViewStrings.Resolver` before load changes the rendered strings | pass: `Swapping_the_string_resolver_before_load_changes_the_rendered_strings` — state pill, header title and change count in German |
| Headless: setting the left offset moves the right offset to the same value and back, with no feedback loop, at top, middle and bottom | pass: `Scroll_sync_is_one_to_one_at_top_middle_and_bottom_with_no_feedback_loop` — both directions at three offsets, at most four scroll events per change and none once settled, every shared row at the same top |
| Headless: `LeftSource` / `RightSource` changes rebuild the document; a change during a build supersedes it and the final state reflects the last input | pass: `Sources_build_the_document_and_the_state_moves_from_Empty_through_Building_to_Ready`, `A_change_during_a_build_supersedes_it_and_the_final_state_reflects_the_last_input` — the gated first build lands late and is discarded with a `Debug` line, one `BuildCompleted` |
| Headless: changing an option property re-runs the diff and preserves caret, selection, scroll offset and the undo stack in both panes; the `TextDocument` instances are the same objects | pass: `Changing_an_option_rebuilds_and_preserves_caret_selection_scroll_and_undo_in_both_panes` |
| Headless: a throwing builder puts the control in `Failed` with the message shown and `Retry` rebuilds | pass: `A_throwing_builder_puts_the_control_in_Failed_with_the_message_and_Retry_rebuilds` — banner, strip, status lane and `BuildFailed` all carry the message; the command re-enables and disables with the state |
| Headless: binary input → `Failed` with `BinaryInput`; the unrelated pair → `Degraded` with the banner, and Force aligns it; identical input → `Ready` with the identical banner | pass: `Binary_input_fails_the_unrelated_pair_degrades_until_forced_and_identical_input_is_Ready_with_the_banner` — the binary header badge, the too-different banner over a 12,000-line unrelated pair, Force aligning it, the identical banner and badges |
| Headless: state transitions are logged when a logger is set | pass: the sentinel test above; `LoggerFactory` replaces the plan's `Logger` (see `DECISIONS.md`) |
| Headless: dragging the gutter with headless pointer input leaves both vertical offsets equal and both panes at the same first visible row | pass: `Scrolling_the_right_pane_with_headless_pointer_input_keeps_both_panes_on_the_same_first_row` — the right scrollbar's thumb when the theme exposes one, else the wheel; offsets equal and every shared row aligned |
| Snapshot: headers, status strip, error banner and identical banner in both theme variants and both palettes | pass: `CompositeSnapshotTests` — headers and strip in Light and Dark under both palettes (four frames), the identical banner and the error banner (two), all reviewed and approved; the demo smoke snapshot re-approved with the composite in it |
| Latest-wins worker, progress after 100 ms, stale marking | pass: `A_slow_build_shows_progress_after_the_threshold_and_the_previous_result_is_marked_stale` — the previous model stays on both panes marked stale; progress appears once the fake clock passes the threshold |
| Equal horizontal scrollbar visibility; `SyncHorizontalScroll`; `LeftReadOnly` / `RightReadOnly` | pass: `Horizontal_sync_is_optional_and_both_panes_show_the_same_horizontal_bar`; the read-only flags reach the panes in the options test |
| Demo on the composite with file-open and error reporting | done: `MainWindow` hosts `SideBySideDiffView`, opens files into either side through the picker with failures in the status lane and the log, toggles the options and the palette |
| `dotnet build DiffView.slnx -warnaserror` | clean |
| `dotnet test --solution DiffView.slnx` | 249 passed |
| New headless tests proven able to fail | the caret test pointed at a blank line and reported line 4 for 3; the scroll test counted three events where it expected two and now asserts quiescence; the sentinel test tripped "visual invalidated during the render pass" before the fault event was deferred; each failed for a real reason before its fixture or the code was corrected |
| Trimmed publish (`linux-x64`, self-contained) | succeeds, 0 IL warnings, 51 MB; the palette toggle and the three control themes are compiled dictionary classes |
| Demo launched on this machine | boots, logs `Empty → Building`, the build's counts and `Building → Ready`; no fault or error in the log |

## Phase 4 verification

| Done-when item | Result |
|---|---|
| Headless: the presenter renders under all ten theme targets with zero binding and resource warnings from the logger bridge | pass: `DiffPanePresenterTests.Renders_under_every_theme_target_with_no_binding_or_resource_warnings` over the ten targets; each pane paints its own `DiffView.PaneBackgroundBrush` under every one, and the bridge saw no warning in any area |
| Headless: each presenter's document text equals its source text exactly — no padding in the document | pass: `The_document_text_equals_the_source_text_and_the_line_counts_agree`, both sides, character for character |
| Headless: on the mixed-line-ending fixture, `DiffPane.Lines` count equals the presenter's `TextDocument.LineCount` | pass: `The_model_and_the_editor_count_the_same_lines_on_mixed_line_endings` — CRLF, CR and LF in one text, five lines both ways, the `MixedLineEndings` warning raised |
| Headless: after a load both presenters report equal scroll extents before any scrolling, and the renderer receives the expected `Kind` per visual line | pass: `After_a_load_both_extents_are_equal_before_scrolling_and_the_renderer_sees_each_lines_kind` — a 200 px viewport keeps one padded line below it; both extents equal the row count times the line height, every shared row sits at the same top, the background renderer and the marker margin report each visible line's own kind and padding, and a font change to 18 px re-primes with the extents still equal. `Assigning_a_new_model_reprimes_so_lines_that_lost_their_padding_return_to_one_row` covers the union rule on a model swap |
| Headless: the line-number margin shows the document's own numbers and nothing over padding space | pass: `The_line_number_margin_shows_the_documents_own_numbers_and_nothing_over_padding_space` — numbers in visual-line order at each line's text top; the margin's pixels over the padding rows are the gutter background only, the text row carries the number |
| Headless: no `SearchPanel` is installed on the presenter | pass: `No_search_panel_is_installed` — no search input handler nested in the text area, and Ctrl+F leaves the panel closed |
| Headless: the presenter honours `IsReadOnly` — typing is rejected when true and accepted when false | pass: `IsReadOnly_is_honoured_and_defaults_to_true` — the default is true; headless text input changes nothing until the flag is cleared |
| Headless: with metadata for a shorter document, every line renders as `Unchanged` and nothing throws | pass: `Metadata_for_a_different_document_renders_unknown_lines_as_unchanged_and_never_throws` — a longer document keeps the known lines' kinds and renders the rest unchanged and unpadded; a shorter one renders every line it has; no fault either way (the reading is in `DECISIONS.md`) |
| Headless: a renderer that throws raises `RenderFault` once, disables itself, and the text is still rendered; a generator that throws does the same and the line renders without padding | pass: `A_throwing_renderer_raises_RenderFault_once_disables_itself_and_the_text_still_renders`, `A_throwing_generator_raises_RenderFault_once_and_the_lines_render_without_padding` — one fault each over two frames, glyphs still drawn, every line one row tall after the generator fault; a new model re-enables the generator |
| Pixel assertions: inserted and deleted text bands and padding space carry their theme brushes; a selection across a padded line paints only text bands; the caret on a padded line is one text line tall | pass: `PresenterPixelTests.Inserted_and_deleted_rows_and_padding_space_carry_their_theme_brushes` (row bands match the composited token colours; the padding rows carry the fill and the hatch), `A_selection_across_a_padded_line_paints_only_text_bands_and_the_caret_is_one_text_line_tall` (selection in both text bands, none in the padding rows; caret in the padded line's text band only, gone when the other pane takes focus) |
| Snapshot: the small fixture in light and dark | pass: `PresenterSnapshotTests.Small_fixture_renders` under Semi Light and Dark at 900×600, reviewed and approved; the demo smoke snapshot re-approved with the two panes in it |
| The caret column after `Home` twice, owed by Phase 1 | pass: `Home_pressed_twice_on_a_padded_line_keeps_the_caret_on_the_first_text_column` — the second `Home` lands on column 1 at visual column 1, and `Right` moves to column 2 |
| Automation names on the new surface | the two margins carry names through `DiffViewStrings` (`Margins_carry_automation_names_through_the_string_resolver`); the demo's panes are named; the accessibility guard counts `DiffPanePresenter` and `TextEditor` |
| `AGENTS.md` started with the first cross-file contracts | done: the metadata stamp, the no-worker rule, `SearchPanel.Uninstall()`, the priming triggers, the fault boundary, the padding geometry, the theming rules and the test seams |
| `dotnet build DiffView.slnx -warnaserror` | clean |
| `dotnet test --solution DiffView.slnx` | 215 passed |
| New headless tests proven able to fail | the extents test failed one padding row short before `OnLoaded` became a priming trigger — the defect it was written to catch, and one the 320 px hosts of the other tests hid; the selection test failed while it sampled an empty padded line and the bands test while its sample band still held glyphs, before their fixtures were corrected |
| Trimmed publish (`linux-x64`, self-contained) | succeeds, 0 IL warnings, 50 MB; the first draft's runtime `ResourceInclude` failed it with IL2026 and became the compiled `DiffPanePresenterTheme` (see `DECISIONS.md`) |
| Demo launched on this machine | boots, builds the bundled pair (33 rows, 5 blocks, no warnings) and shows both panes; no fault or error in the log |

## Phase 3 verification

| Done-when item | Result |
|---|---|
| Invariant 1 — every line of each side appears exactly once in `Rows`, in order | pass on seven pairs (small, generated 1000-line, identical, empty left, empty right, both empty, no trailing terminator); the pane's row pointers agree with the table and the line count is the editor's |
| Invariant 2 — no row has both sides `null` | pass, and each kind has exactly the sides it implies |
| Invariant 3 — a modified row's pieces concatenate to its lines | pass on every modified row of every pair, in word and character mode, and on edge lines (empty sides, separators only, trailing space) |
| Invariant 4 — blocks disjoint, ordered, covering every changed row, with exact per-side ranges | pass; an empty range sits where the side's next line would go |
| Invariant 5 — `Cr`, `CrLf`, `Lf` variants produce identical rows | pass on a 300-line pair with changes |
| Invariant 6 — `Padding.Before` summed plus `Padding.Trailing` equals the side's `null` rows | pass on every pair; padding before a line equals the run of `null` rows above it |
| Invariant 7 — below the floor on large inputs: unaligned concatenation, `Aligned` false, `TooDifferentToAlign` | pass on a 6,000-line unrelated pair over a 10,000-line threshold; `ForceAlignment` and a higher threshold align it; a small unrelated pair aligns regardless |
| Identical inputs → no blocks; empty left / empty right; binary → `BinaryInput`; mixed and CR-only endings → `MixedLineEndings`; Latin-1 fallback warned; long line → `LongLinesSkipped` and no pieces; cancellation between stages | pass — an empty side is one empty line that pairs with the other side's first line as modified (see `DECISIONS.md`) |
| `WordDiffCache` returns the same instance twice, evicts by LRU, keys by document version | pass |
| Search: scope filtering; `Both` ordering (row, left, column); whole word at line boundaries; `ChangedRowsOnly`; invalid regex → `Error`; catastrophic backtracking → timeout `Error`; `Truncated` above `MaxMatches`; cancellation | pass; a backreference pattern runs on the fallback engine; a pane text shorter than the document is tolerated |
| `Perf`: `Build` on the 10k and 200k pairs; the gate on the unrelated pair | measured, see *Measurements* |
| `dotnet build DiffView.slnx -warnaserror` | clean |
| `dotnet test --solution DiffView.slnx` | 189 passed |
| Tests proven able to fail | the search fixture, the small-pair block expectation and the default-options static initialiser each failed a run during the phase before the code or the expectation was corrected |
| Trimmed publish (`linux-x64`, self-contained) | succeeds, 0 IL warnings, 48 MB |

## Phase 2 verification

| Done-when item | Result |
|---|---|
| `theme-audit report` from a clean directory produces the report against the reference checkouts | pass: `dotnet run --project src/ThemeAudit -- report` writes `docs/theme-audit.md` (4 themes, 6 consumers); `--check` confirms it |
| `dotnet pack` puts `Bennewitz.Ninja.ThemeAudit` in the local feed | pass: `scripts/pack-theme-audit.*` packs 1.1.0 into `../nuget-local` |
| `tests/ThemeAudit.Tests` passes on fixture themes, including one that omits a key and one whose token fails its floor | pass: `Fixtures/audit` (Host omits `HostAccent` under Dark; `AppOwn` fails 4.5 in Dark) and `Fixtures/compat` |
| `docs/theme-audit.md` committed; regenerating changes nothing | pass: `ReferenceAuditTests.The_committed_report_equals_a_fresh_run` and the compat sibling; a mismatch writes a `.received` file beside the committed one |
| Resolution: with the compat dictionary every AvaloniaEdit theme key resolves under all six Semi variants; without it the test names the missing keys | pass, static and at runtime: with compat 0 missing; without, the Fluent theme file lacks 6 keys (`ContentControlThemeFontFamily`, `ControlContentThemeFontSize`, `SystemAccentColor`, `SystemBaseLowColor`, `SystemChromeMediumColor`, `ToolTipBorderThemeThickness`) and the Simple theme file 9 — the plan's "six" counted only the Fluent file |
| Contrast: every `DiffView.*` pair meets its floor under all ten targets | pass: 30 pairs × 10 targets, both palettes, 0 below the floor, 0 unmeasurable |
| Headless: a plain `TextEditor` renders under each Semi variant with the compat dictionary and no resource warning | pass: `ThemeResolutionTests.A_TextEditor_with_its_Fluent_search_panel_renders_under_Semi_with_the_compat_dictionary`, six variants, search panel open and painted, no binding warning |
| ClaudeForge pull request open and referenced here | pass: [JanusMael/ClaudeForge#38](https://github.com/JanusMael/ClaudeForge/pull/38), draft — see *Upstreamed to ClaudeForge* |
| `dotnet build DiffView.slnx -warnaserror` | clean |
| `dotnet test --solution DiffView.slnx` | 102 passed |
| New headless tests proven able to fail | removing the compat include from the `TextEditor` test failed it (the Fluent theme's static references throw at load) before the include was restored |
| Trimmed publish (`linux-x64`, self-contained) | succeeds, 0 IL warnings; the compat dictionaries and tokens compile into `DiffView.Avalonia` |

## Phase 1 verification

| Item | Test | Result |
|---|---|---|
| 1 Padding above a line and after the last line, height exactly `(k + 1) · lineHeight` | `Item1_padding_run_pads_above_a_line_and_after_the_last_line_by_whole_rows` | pass: 4 rows for 3 above, 5 rows for 4 trailing, text row centred as a plain line's; glyph pixels only in the text row |
| 2 Caret skips the zero-length element; click in padding lands on the adjacent line | `Item2_caret_skips_the_padding_element_and_a_click_in_padding_lands_on_the_adjacent_line` | pass: Right, Left, Up, Down, End, Home move one position per press; clicks in padding above, at x = 0, and in trailing padding land on the right line |
| 3 Priming equalises extents before any scrolling; survives `Redraw`; re-primes after `Document` and `FontSize` change | `Item3_height_priming_equalises_extents_before_scrolling_and_survives_redraw_document_swap_and_font_change` | pass: extents differ before priming (94 vs 90 rows), equal 99 rows after, every shared row at the same top |
| 4 Own selection and caret over transparent editor brushes paint only text bands | `Item4_selection_and_caret_drawn_from_text_extents_paint_only_text_bands` | pass: no selection or caret pixels in three padding rows; both present in the text rows |
| 5 1:1 offset sync at top, middle and bottom | `Item5_offset_sync_is_one_to_one_at_top_middle_and_bottom` | pass: equal maximum offsets, equal first visible row, every shared row aligned at all three offsets |
| 6 Priming cost for 10k gaps | `Item6_priming_cost_for_ten_thousand_gaps` (`Category=Perf`) | measured: see below |
| `dotnet build DiffView.slnx -warnaserror` | | clean |
| `dotnet test --solution DiffView.slnx` | | 12 passed (7 from Phase 0, 5 spike); the `Perf` test is excluded by default and passes with `-p:IncludePerfTests=true` |
| New tests proven able to fail | | a temporary `Assert.Fail` at the top of item 1 failed the run before removal |
| Trimmed publish (`linux-x64`, self-contained) | | succeeds, 0 IL warnings, 48 MB; no shipped code changed in this phase |

## Phase 0 verification

| Check | Result |
|---|---|
| `dotnet build DiffView.slnx -warnaserror` | clean |
| `dotnet test --solution DiffView.slnx` | 7 passed: 1 Core unit, 3 ThemeAudit unit, 1 accessibility guard, 2 rendered smoke snapshots (Semi light and dark) |
| Headless host renders | `CaptureRenderedFrame()` returns an 800×500 frame; both snapshots verified |
| Demo boots under Semi and under Fluent | launched on this Wayland session with `--theme semi` and `--theme fluent`; the log shows the flags summary, `Starting`, the log directory and `XDG_SESSION_TYPE` |
| Trimmed publish (`linux-x64`, self-contained, `TrimMode=link`) | succeeds, 0 IL warnings, 48 MB output, boots and logs |
| Reference self-heal | removing `reference/DiffPlex` and building the Avalonia test project re-fetched it at its pin; `git status` shows nothing under `reference/` but the manifest and README |
| `theme-audit inventory` on Semi Light | 624 keys in 44 files; the tool packs into the local feed |
| Deliberate throw → dialog, F12 live log | **pass** at the window, Debug build and trimmed publish (user, 2026-09-04): the dialog shows with a working copy button and F12 opens the live log. Found: F12 pressed inside the live-log window did not close it, because the toggle lived on the main window's key handler only; fixed upstream in the diagnostics package (see *Upstreamed*) and consumed as 1.0.1 |

## Sent to XamlQuality

Lessons about driving or verifying a desktop UI by agent, and Avalonia foot-guns, go to
`Bennewitz.Ninja.XamlQuality` by message (`AGENTS.md` §8), which keeps the one living copy of
`docs/avalonia-gotchas.md` and `docs/ai-drivable-ui.md`.

⛔ **Nothing has landed there yet, so `docs/ui-automation-notes.md` does NOT reduce to a pointer.**
That reduction is conditional on landing, and plan 00023's phase 5 record says so. XamlQuality
confirmed on **2026-10-10** that every batch is recorded and **not yet checked**, queued behind
`BNXQ1010` which ships first; Brian sets the order after it, and each comes back as **landed, changed
or declined**.

| Sent | What |
|---|---|
| 2026-09-28 | Five lessons |
| 2026-09-30 | A frame is drawn before a hit-test — Avalonia hit-tests the scene the compositor last rendered, not the layout |
| 2026-10-08 | Twelve Windows driving findings — what `docs/ui-automation-notes.md` stages |
| 2026-10-09 | Two: a drag verb reporting success while the control did nothing; an element's UI Automation parent not being the window it is drawn in |
| 2026-10-10 | Three: silence counted as success three times over; stock template parts advertise patterns our own peers do not; ask before borrowing the desktop |

⚠ **Until a batch comes back as landed, this repository's copy is the only checked record of it** —
so a lesson is removed from here when XamlQuality says it landed, never when it was sent.

## Upstreamed to ClaudeForge

| Change | Reference | State |
|---|---|---|
| Live-log window ignored F12 (toggle lived on the host's main window only); and `LayeredEditors.Avalonia.Diagnostics` named a `PackageReadmeFile` it did not ship, so `dotnet pack` failed | [JanusMael/ClaudeForge#37](https://github.com/JanusMael/ClaudeForge/pull/37) | merged as `99c2963`; consumed here as diagnostics 1.0.1 — the merged source is identical to the packed branch head `f7980f2`, so the package did not change; the pin in `reference/sources.json` moved to `93065ba`, main's tip after both merges |
| Theme audit: the report for ClaudeForge's views (seven `SystemControl*` keys still referenced and undefined under Semi, one of them — `SystemAccentColorBrush` — defined by no theme at all), the generated `FluentKeys.Semi.axaml` / `SimpleKeys.Semi.axaml` merged in its `App.axaml`, the tool as a local dotnet tool, and the `docs/UI-STYLE-GUIDE.md` §2 update | [JanusMael/ClaudeForge#38](https://github.com/JanusMael/ClaudeForge/pull/38) | merged as `93065ba` after the user's click-through; `docs/theme-audit.md` regenerated against the merged checkout — ClaudeForge's own copies of the compat dictionaries now count as consumer-defined keys, leaving `SystemAccentColorBrush` as its one undefined key under Semi |
| A blanket "AvaloniaEdit is incompatible with Semi.Avalonia" note in `AgentsSkillsEditorView`, citing a `CLAUDE.md` that has never existed in that repository. The narrow claim was true when written — under bare Semi, AvaloniaEdit's Fluent theme leaves 6 keys undefined and its Simple theme 9, three and six of them `StaticResource`, which throws at template load — and stopped being true with PR #38's compat dictionaries, which take both to 0. Corrected in the comment, with the numbers and the corollary (AvaloniaEdit breaks loudly, not subtly, if those dictionaries are ever dropped) recorded as a new `docs/AVALONIA-GOTCHAS.md` entry | [JanusMael/ClaudeForge#44](https://github.com/JanusMael/ClaudeForge/pull/44) | merged as `168bf26`, 2026-09-08. Found while scoping the rejected plan 00002: the comment would have been quoted at the first attempt to host this control there, and it is wrong whether or not that ever happens |
| `StatusController`'s auto-clear ran on `Task.Delay` behind three mutable statics — `DelayOverride`, the two delay properties — and a hand-maintained `ResetForTesting` whose own comment warned that a missed seam leaks state across tests. Ported to an injected `TimeProvider` with per-instance delays, `Set` made private behind the five typed emitters so severity cannot be passed wrongly, and the token guard from *A pending clear belongs to the message that scheduled it* carried across. The binding surface is untouched, so no AXAML moved | [JanusMael/ClaudeForge#48](https://github.com/JanusMael/ClaudeForge/pull/48) | **merged as `07819f4`**, 2026-09-11; CI was green on ubuntu / macOS / windows and CodeQL. Net −108 lines: the tests lose five `Task.Delay(50)` sleeps, a 5 s watchdog helper, the pumped headless session and the seam-reset test, and run in 52 ms. One behaviour became assertable that was not — that a warning outlasts a success, which the old seam made indistinguishable |
| The accessibility guard scanned `src/ClaudeForge/Views/*.axaml` flat, leaving **16 of 43** AXAML files never examined, and counted neither `MenuItem` nor `RepeatButton`. It reported zero unnamed controls; there were 59. Widened to walk the three view-bearing assemblies recursively, with the baseline keyed by repo-relative path since a bare filename stopped being unique. Five controls named, each reusing the key its own header or tooltip already carried | [JanusMael/ClaudeForge#49](https://github.com/JanusMael/ClaudeForge/pull/49) | **merged as `6b6795a`**, 2026-09-11; CI was green on all three platforms. 54 controls in the two `PropertyEditorWrapper.axaml` files are baselined rather than guessed at, and tracked upstream. Proven able to fail by removing the name just added to `ModelPicker.axaml` — a file the old scan could not reach |
| `App.axaml` stated the status palette's contrast contract in prose — 4.5:1 on the pill, 7.3:1 on the page — and asked whoever retints one half to recheck both numbers by hand. Made a test that reads those brush values out of the AXAML, so a retint is measured rather than assumed | [JanusMael/ClaudeForge#50](https://github.com/JanusMael/ClaudeForge/pull/50) | **merged as `d9281c1`**, 2026-09-11, after a keep-both resolution of a `CHANGELOG.md` conflict with #49 — both added a bullet at the top of the same four-line section, with no semantic overlap. The margin is thinner than the prose implies: the worst pill pair clears by 0.07, the worst page pair by 0.05. Semi's two window grounds are the only written-down values, with a note that a Semi bump is what invalidates them |

**Filed rather than fixed**, because each needs a decision that is ClaudeForge's to make:
[#45](https://github.com/JanusMael/ClaudeForge/issues/45), the 54-control accessibility backfill —
most sit inside `DataTemplate`s over a property model, so the right announcement names the property
being edited, which is a design decision needing new keys mirrored into the Chinese resx;
[#46](https://github.com/JanusMael/ClaudeForge/issues/46), `PropertyEditorWrapper.axaml` existing in
two assemblies at 975 and 323 lines with different content; and
[#47](https://github.com/JanusMael/ClaudeForge/issues/47), four wall-clock dependencies in
`MainWindowViewModel` — including a two-second watcher-suppression window no test can assert either
half of, and a 150 ms debounce with an already-documented race — which the `TimeProvider` shape of
#48 would make testable.

**Two came back answered, 2026-09-11**, from the session working in that checkout. **#47 is
implemented** as its PR #51, on #48's shape — an optional `TimeProvider` defaulting to
`TimeProvider.System`, no production callsite changed, all four sites converted, six tests and no
sleeps. **#46's answer corrects the issue as filed**: *both* copies are canonical. Every
instantiation in that tree resolves to the app's `ClaudeForge.Controls` copy, so the library copy is
never rendered there at all — it is the packable library's default surface for an external consumer,
which makes its six unnamed controls **a defect in shipped API rather than internal debt**. The
guess in the filed issue that deleting one would retire its debt for free was wrong, and the two
files cannot share keys: the app's 48 go through `Strings.resx` plus eight locales plus the
designer, the library's 6 through `WrapperStrings` and its host `Resolver` seam. **#45, the
backfill, is the one still open** — what a screen reader should announce for 23 templated text boxes
over a property model is a design call, which is why it was filed rather than guessed at. As of the
evening of **2026-09-11** that session has #47 closed by its merged PR #51, and four further pull
requests open, of which **#53 is #45's backfill**: *"name all 54 interactive controls in both"*. All
three issues are being worked there; none of them is ours to carry.

**Two more filed, 2026-09-12**, from plan 00014 phase 1 — both about the *packable* library's
string seam rather than the app, both left for the session working in that checkout:
[#56](https://github.com/JanusMael/ClaudeForge/issues/56), `WrapperStrings` binding through
`{x:Static}`, which dereferences at parse time and caches — so the resolver has to be assigned
before any wrapper XAML is parsed, a constraint `Program.cs` honours and an external consumer with a
language picker cannot, and which is why that library has no equivalent of
`SideBySideDiffViewTests.Swapping_the_string_resolver_before_load_changes_the_rendered_strings`;
and [#57](https://github.com/JanusMael/ClaudeForge/issues/57), `Resolver` being
`Func<string, string>` with a private default, so a host cannot answer *"use your own"* for one key
and ClaudeForge's own `var _ => key` fallback renders the key on screen for anything its switch does
not cover. The `string?` fall-through is source-compatible; nothing gates the host's coverage
against the library's key set, where
`StringCatalogueTests.Every_declared_key_goes_through_the_resolver` is the shape that would.

## Measurements

| What | Value | Where |
|---|---|---|
| Test run, all three projects | ~20 s for 295 tests (~8 s at Phase 5's 200) | this machine, Debug, `Perf` excluded; the Reference-trait tests inventory 452 theme files; the presenter and composite tests render under all ten theme targets; the syntax tests wait on TextMateSharp's tokenizer thread |
| The 200,000-line pair in the composite (204,001 rows, 4,000 blocks) | build 297 ms; sources assigned through prime and layout 1,243 ms; first frame 14 ms; scroll to middle 20 ms, to end 17 ms, back to top 17 ms | `ScalePerfTests.The_200k_line_pair_builds_primes_paints_and_scrolls`, this machine, Debug. The left pane primes 4,000 padded lines and the right none: this fixture only inserts and modifies, so every gap falls on the left |
| The 1 MB single line in the composite | build 16 ms; assigned through prime and layout 612 ms; first frame 55 ms; scroll to the middle of the line 54 ms | `ScalePerfTests.The_one_megabyte_single_line_renders_and_scrolls_sideways`, same machine and configuration |
| An edit to the 200,000-line pair | keystroke 71 ms; frame while the model is stale 1 ms; re-diff through prime and layout 403 ms (engine 278 ms); frame after 13 ms; **4,000 lines re-primed, not 204,001** | `EditScalePerfTests.An_edit_to_the_200k_pair_re_diffs_re_primes_and_repaints`, this machine, Debug. A rebuild re-primes only the padding that moved, which is why it costs a third of the 1,243 ms a load from cold takes |
| Typing on the 200,000-line pair | 20 keystrokes inside the debounce: 378 ms (18.9 ms per key), settling in 380 ms, **1 build not 20**. With `LiveReDiff` off: 298 ms (14.9 ms per key), then `ReDiffNow()` in 366 ms | `EditScalePerfTests`, same machine and configuration. Live re-diff costs about 4 ms per keystroke in bookkeeping |
| Trimmed self-contained publish of the demo, linux-x64 | 57 MB after Phase 9 — TextMateSharp's grammars and themes (51 MB after Phase 5, 50 MB after Phase 4, 48 MB through Phase 3) | `dotnet publish -c Release -r linux-x64 --self-contained true` |
| Priming 10,000 padding gaps in one pass | 10.3–10.5 s (two runs) | `Item6_priming_cost_for_ten_thousand_gaps`, this machine, Debug; quadratic in the text view's built-line list |
| Priming 10,000 padding gaps in batches of 256 with `Redraw()` between batches | 200–240 ms (two runs) | same test, including the layout pass that republishes the extent |
| Fluent 12.1.3 inventory | 1153 keys, 85 files per variant | `docs/theme-audit.md` |
| Semi 12.1.0.1 inventory | 2225–2242 keys, 285 files per variant | `docs/theme-audit.md` |
| `FluentKeys.Semi.axaml` | 42 mapped, 1912 copied, 72 skipped (36 named sub-templates × 2 variants) | `docs/theme-audit.md` §Compat dictionaries |
| `SimpleKeys.Semi.axaml` | 38 mapped, 336 copied, 4 restored, 56 skipped | same |
| `DiffDocumentBuilder.Build`, generated similar pair, 10,000 lines (400 blocks) | 8 ms | `PerfTests.Build_on_a_similar_pair`, this machine, Debug, seed 11 |
| `DiffDocumentBuilder.Build`, generated similar pair, 200,000 lines (8,000 blocks, 204,001 rows) | 459 ms | same |
| `SimilarityGate.Measure`, 2 × 200,000 unrelated lines | 16 ms (similarity 0.000) | `PerfTests.The_similarity_gate_on_the_unrelated_pair`; the gated, unaligned build of the same pair takes 109 ms |
| `DiffSearch.Find` over the 10,000-line pair | literal 3 ms (1,995 matches); regex `\b(alpha\|beta)\b` 54 ms (3,940 matches) | `PerfTests.Search_on_the_10k_pair` |
| A 1,000,000-character single line against a copy with its tail changed: build, priming and the first frame in the composite | about 2 s for the whole test on this machine, headless, Debug (the test writes the exact figure to its output) | `WordDiffTests.The_one_megabyte_single_line_renders_without_pieces_and_the_marker_tooltip_says_so`; Phase 10 measures scrolling |
