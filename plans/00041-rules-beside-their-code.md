# 00041 — Rules beside their code, lessons in their lists

> Status: **approved 2026-12-30**. Supersedes nothing.

DiffView's part of Templates' plan 00017, *Lessons are read by entry, not whole*
([`plans/00017-lessons-are-read-by-entry.md`](https://github.com/JanusMael/Bennewitz.Ninja.Templates/blob/main/plans/00017-lessons-are-read-by-entry.md)),
its step 6: the lessons leave the root `AGENTS.md`, and each rule goes to the `AGENTS.md` of the folder it is
about.

The root `AGENTS.md` is **188,174 bytes**. The root `CLAUDE.md` imports it, so every request of every session
carries all of it, whatever the work is. A folder's `CLAUDE.md`, and the `AGENTS.md` it imports, load from the
first file a session reads in that folder or below it: across 79 DiffView transcripts, `src/AGENTS.md` came in
108 times with a read of a file below `src/` and 3 times with one in `src/` itself, and `tests/AGENTS.md` 115
times with a read below `tests/`. Replayed over the 7,804 requests of the 61 DiffView sessions since
2026-11-04, each request carrying the root's files and the folder files its session had loaded by then:

| Layout | A request carries | All of them |
|---|---:|---:|
| Today | 195.3 KB | 1.52 GB |
| The rules in folder files, no code moved (dismissed in §2) | 78.9 KB | 0.62 GB |
| The rules in folder files, 19 of the library's files moved (this plan) | 64.2 KB | 0.50 GB |

What the root holds today, a KB being 1,000 bytes:

| § | Section | KB | Of it in blocks carrying a ⛔ |
|---|---|---:|---:|
| | The opening | 0.6 | |
| 1 | Hard invariants | 16.0 | |
| 2 | Height priming | 2.0 | |
| 3 | Padding geometry | 3.2 | 1.9 |
| 4 | Theming | 10.9 | |
| 5 | Tests | 42.2 | 22.1 |
| 6 | The composite, with the viewer's ledger | 60.0 | 1.7 |
| 7 | The unified view | 9.7 | |
| 8 | Contributing back | 3.9 | |
| 9 | Looking at the running app | 18.8 | 5.3 |
| 10 | AgentBaseline | 19.8 | |
| 11 | The directories | 1.1 | 0.2 |

Most of it is rules about one project's code: §1 to §4, §6 and §7 are 102 KB about `src/DiffView.Avalonia`,
and §10 is `src/AgentBaseline`'s. The lessons are fewer than the size suggests, about 8 KB that no rule rests on,
because most of what reads as a lesson is a rule's reason.

## 1. The library's rules, in four new folders

The library's rules, gathered in one file, come to about **87 KB**. Claude Code gives a session with a 200K
context window only the first 40,000 characters of a folder's file, with a note to read the rest itself, and a
size recorded in `repository.json` lifts Templates' check but not that cut (Templates'
`docs/repository-conventions.md`, *How much a session loads*).

So **19 of the library's files move into four folders by what they are**, as the test project already has them,
and each folder takes its rules: 29 KB stays in the project's file, and each of the four holds 3 to 31 KB. Brian
chose this on 2026-12-30 over the two layouts that move no code (§2). It is the one layout in which every file a
session is given arrives whole, and in which a session editing the composite carries the composite's rules and
not the unified view's.

The move is one commit of `git mv` and of the paths that name the moved files: eleven committed proof sets, five
scripts, `MutateBehaviourTests`. No API moves, every namespace here being `Bennewitz.Ninja.DiffView` whatever the
folder. It owes a full gate run and `mutate-behaviour --owed`.

The 19 files, and what each folder's `AGENTS.md` holds:

| Folder under `src/DiffView.Avalonia` | Files moved into it | Its rules |
|---|---|---|
| `Presenter/` | `DiffPanePresenter.cs`, `DiffPanePresenterAutomationPeer.cs`, `DiffTextArea.cs`, `DiffTextView.cs`, `PaneMetadata.cs`, `DocumentPaneText.cs` | §1's presenter rows, §2, §3's caret column, and the presenter's rows of §4 and §6 |
| `Composite/` | `SideBySideDiffView.cs`, `DiffViewer.cs`, `DiffBuildController.cs`, `IDiffSurface.cs`, `ScrollSync.cs`, `ChangeConnectorGutter.cs`, `ChangeConnectorGutterAutomationPeer.cs`, `DiffMinimap.cs`, `DiffMinimapAutomationPeer.cs`, `MinimapPlacement.cs` | §6, the viewer's ledger with it |
| `Inline/` | `InlineDiffView.cs` | §7 |
| `Localization/`, beside the `.resx` files | `DiffViewStrings.cs`, `DiffViewLocalization.cs` | §6's rows about strings and locales |

A rule that names code in two of these folders, or code left at the project's top, goes to
`src/DiffView.Avalonia/AGENTS.md`: `BuildRequests`, the key map, the menus, folding, `RowProjection`, the find
bar, the renderers' drawing of the caret and the log lines, which the views share. `Themes/` gets an `AGENTS.md`
of its own for §4's rules about the dictionaries.

## 2. Decisions

| # | Decision | Why |
|---|---|---|
| 1 | **A rule goes to the narrowest folder holding all the code it names**, with a `CLAUDE.md` of `@AGENTS.md` beside it | A rule is broken by an edit. The family edits with a read and then Edit or Write, never by shell, so a folder's file is loaded before the first edit of any file below it, as the transcripts above show. They measure reads alone: a file made by Write with nothing read beside it, and an agent that loads only the root, as `.github/copilot-instructions.md` sends one there, meet the root's rules alone, which is why §11 names every folder file |
| 2 | **What a session needs before it runs something stays at the root**: each ⛔ rule about running a command, driving the demo or reading a run's output, and a line naming each tool with the folder file that holds its options | Running a script loads no folder file; only reading one does |
| 3 | **A rule keeps its reason.** A sentence a rule rests on, what AvaloniaEdit or Avalonia does among them, moves with the rule word for word. What leaves as a lesson is a sentence no rule here rests on: how something was found, a measurement, a trap of a tool | Templates' plan leaves changing what a lesson says out of scope, and a rule cut from its reason cannot be judged |
| 4 | **The six AvaloniaEdit facts, and the Avalonia facts beside them, go to Inspections through Templates' session,** as entries that session writes from DiffView's text, with the pins (AvaloniaEdit 12.0.0, Avalonia 12.1.3) and the test that shows each (§5 below). DiffView's rows keep them as their reasons until each entry lands; then a change of its own replaces each with a pointer to its entry | Two of Inspections' entries name AvaloniaEdit in their headings today, *AvaloniaEdit under Semi resolves only with the compat dictionaries* and *AvaloniaEdit asks its built-in generators first*, the second of them §1's generator row, sent before. Until an entry lands the row holds the only copy, and the template's *Keep no copy here* (§7 below) is met by the pointer that replaces it, Brian's choice of 2026-12-30 |
| 5 | **A plain .NET trap goes to Inspections' `exception-resilience.md` the same way**: an await of a finished task continues where it is, inline on the UI thread (§5), and a property named as a type shadows it in a pattern, failing as CS0150 (§6). Both rows keep them until each entry lands, then point at it, as decision 4's do | Templates' decision 15, and Brian's choice of 2026-12-30 |
| 6 | **A lesson only DiffView can use goes to a new `docs/lessons.md`**, one `### ` entry each under a `## ` for its subject. One about driving the demo on one of these machines goes to `docs/ui-automation-notes.md`, under *Specific to DiffView or to these machines, so it stays here* | `grep -n '^### '` lists the entries, as the family's lists are read |
| 7 | **A harness trap waits in `docs/lessons.md`** for Templates' step 8, under a `## Waiting for the harness traps: <file>` for the file of the family's list it would go to: `proving.md`, `dotnet.md`, `git.md`, `shells.md`, `machines.md`, `speed.md` or `claude-code.md` | When step 8 installs the list, DiffView removes whole sections rather than sorting entries again |
| 8 | **Nothing leaves the repository in this plan.** What is sent, and when it lands, is work state, kept in `PROGRESS.md`; a lesson sent from `docs/lessons.md` keeps its entry until its owner says it has landed | A lesson in flight is otherwise in no list at all |
| 9 | **A line stays at the root for each lesson every session needs to know of**, naming its entry: about reading a run, about running the harnesses, about the demo's log | Templates' decision 9 |
| 10 | **Every numbered heading stays, with a line under it naming where its rules went.** §8's subsection *Avalonia and drivable-UI lessons go to Inspections* becomes *Lessons go to Templates*, its text the template's paragraph *Passing on a lesson* (§7 below) word for word | Approved plans cite §1 to §11, and `DocumentationCitationTests` resolves each against the root's headings |
| 11 | **`src/AGENTS.md` and `tests/AGENTS.md` take the template's sections** *Before you change code here* and *Before you change a test here*, word for word with their commands (§7 below) | A page-reading tool cut the gotchas at 50 of 150 entries; the command printed entries 5 times of 5 (Templates' session, 2026-12-24) |
| 12 | **A ⛔ rule stays at the root unless Brian agrees to its leaving.** §3 lists the fifteen this plan would move, each with why; approving the plan agrees to each one left in that table | The brief, and Templates' conventions: `check` cannot see a ⛔ rule moved |
| 13 | **The root comes to about 20 KB, and each folder file stays under 40 KB with no size recorded** | The rules that span the repository and the shell acts come to that; Templates' 55 KB for DiffView's root was a ceiling, not a floor |
| 14 | **Only Brian records or raises a size.** `b9a3548`, which copied Templates' `repo-conventions.cs` in, recorded the root at 189 KB with this plan as the reason; this plan removes that record, which `check` notes once 40 KB covers the file | Templates' conventions, and the record's own reason |
| 15 | **`DocumentationCitationTests` reads every `AGENTS.md`, at any depth, and `docs/lessons.md`**, counting a bare `§N` in any `AGENTS.md` as the root's (§6 below) | It reads the top-level folders' files today and none deeper, and counts a bare `§N` in the root alone |
| 16 | **Every sentence of the old root stands word for word in its new file, or the ledger names the file that already held it**, or, for §8's old subsection, the template's paragraph that replaces it. The only new words are: the line under each heading; the template's paragraphs; each new file's opening line; the lesson entries' headings; where a folder file's row cites "root `AGENTS.md` §N" for text now beside it, that citation; and a pointer the move made false — a sentence pointing by place or by file, as *the rule above*, *this file* or *either*, landing where what it points at did not go — re-aimed to name what it meant, the ledger listing each with its old words and its new | Then the proof that nothing was lost is mechanical, and no sentence moved whole says something false where it lands: §1's row for the unified view is *the exception to the rule above* and goes to `Inline/` while that rule goes to `Presenter/`; *`Passed!` is not enough either* goes to `.github/` without the bullet it follows; and §9's *whatever this file said* would speak for `docs/ui-automation-notes.md` |
| 17 | **That proof is a tool kept in `scripts/`, `moved-text`**, which reads the old root from a git ref and the new files from the tree, reports each sentence and table cell it finds nowhere, lists each moved sentence holding a pointing word — *above*, *below*, *either*, *this file*, *this section* — whose neighbour in the old root went to another file, and writes the ledger. It is offered to Templates | Every later move that `check` asks for needs the same proof, and Templates' conventions say `check` cannot see whether a move named what it moved |

Dismissed, one line each:

- **The library's rules in one `src/DiffView.Avalonia/AGENTS.md`, no code moved, about 87 KB recorded.** A
  session on a 200K window is given less than half of it, and each request carries 14.7 KB more than after the
  move.
- **The library's rules in the folders that already hold a renderer, a margin, padding or folding, no code
  moved.** The project's file stays over 40 KB, the presenter, the composite and the unified view, which most
  rows are about, being top-level files.
- **The lessons kept in the root under a heading of their own.** Still paid for in every request.
- **The rules split into documents under `docs/` that the root links to.** A link is read only when a session
  chooses to; a folder file loads with the first read below it.
- **One `src/DiffView.Avalonia/AGENTS.md` imported by each sub-folder's `CLAUDE.md`.** It would count, and load,
  once for each.
- **Renumbering the sections.** Approved plans cite them.
- **A scratch script for the ledger.** A harness needed again lands in the repository (Brian, 2026-10-20).
- **Moving the ⛔ rules with the rest, unasked.** The brief rules it out.

## 3. The ⛔ rules

Thirty ⛔ rules stand in 28 blocks. These fifteen stay at the root, word for word, because a session meets each
by running something or by reading what something printed, which loads no folder file:

| § | The rule's opening words | Why it stays |
|---|---|---|
| 5 | *Reverting a mutation does not unbuild it* | It says what never to run after a killed run: `dotnet test --no-build` |
| 5 | *The harness's own set … never runs from `scripts/mutate-behaviour.cs` itself* | How to run a set. `scripts/AGENTS.md` and `tests/AGENTS.md` carry it as well |
| 5 | *And it runs them, one after another in this checkout unless `--parallel` is given* | Running `--owed` edits this checkout |
| 5 | *Never write the number down* | How `catch-crash` is called |
| 5 | *A run on a CI runner is coloured, and no run an agent makes is* | Any session reading a run's output. The block's sentences about each tool's reader go to `scripts/` |
| 6 | *The locale caveat is stated in eleven places* | It spans the README, the hosting guide, the project file and eight locale files |
| 9 | *An empty log after a driven step means the step did not arrive* | A reading of the demo's log |
| 9 | *A reading that could not be taken is listed as unread, never counted as a pass* | A reading of any pass |
| 9 | *Ask before running anything that borrows the desktop* | Running the interactive pass |
| 9 | *Neither raises the demo to satisfy those checks* | Driving the demo |
| 9 | *Every verb takes physical pixels* | Driving the demo |
| 9 | *`key` needs a `click` before it on a window nobody has touched* | Driving the demo |
| 9 | *A running demo locks its own assemblies* | Running the build or the suite |
| 9 | *`pkill -f 'DiffView.Demo'` kills the turn, not the app* | Stopping the demo |
| 11 | *upstream checkouts in `reference/src/` … prune it from every search* | Every search |

These fifteen would leave, **each only with Brian's yes**. Each is broken only by an edit to a file in the folder
it goes to, so it is loaded before that edit:

| § | The rule's opening words | To | Why there |
|---|---|---|---|
| 3 | *It reads the column and never sets it* | `Presenter/` | `DiffPanePresenter.NormaliseCaretColumn` is the one place that breaks it |
| 3 | *A frame never reads the caret's visual column* | `src/DiffView.Avalonia` | Broken in a renderer under `Rendering/` or in the presenter, so the folder above both |
| 5 | *Under `PerTest` a headless test can be lost* | `tests/` | Broken in a test application or a test; `tests/AGENTS.md` has its row |
| 5 | *A test that awaits a dispatch to the headless session yields after it* | `tests/` | Broken only by writing a test; `tests/AGENTS.md` has its row |
| 5 | *The merge refuses anything but every declared mutation exactly once* | `scripts/` | A rule of `mutate-gates.cs` |
| 5 | *That last one makes their builds truly incremental* | `scripts/` | Broken by changing either harness's build |
| 5 | *And no test of the harness reads that set* | `fixtures/` | Broken only by writing a test; the folder's row says the same of `mutations/` |
| 5 | *A listing cannot hold the run that asks the rule* | `scripts/` | Broken by changing `mutate-behaviour.cs`'s restore or the test that runs it |
| 5 | *`Passed!` is not enough either* | `.github/` | Broken only in a workflow; the folder's row says the same |
| 5 | *A test that captures a whole frame waits for every line, not one* | `tests/DiffView.Avalonia.Tests` | Broken only by writing a test of that project |
| 5 | *A build is awaited, never pumped for* | `tests/DiffView.Avalonia.Tests` | The same; `tests/AGENTS.md` keeps its row |
| 5 | *And a state a build has not reached yet is read with the build held on a gate* | `tests/DiffView.Avalonia.Tests` | The same |
| 5 | *A test that opens a window of its own puts every view in it on the hand-advanced clock* | `tests/` | Both test projects open windows; `tests/AGENTS.md` has its row |
| 5 | *A snapshot proves Linux's rendering and nothing else* | `tests/` | The filter is `tests/Directory.Build.props`'s |
| 9 | *Nothing can grab the root, and that is XWayland rather than a refusal* | `docs/ui-automation-notes.md` | Met only by a capture by hand on the Linux box, whose black frame the driver's `capture` refuses; the root keeps the line that sends a capture by hand to the notes |

## 4. Where each section goes

| § | Stays at the root | Goes to |
|---|---|---|
| | The opening, fact-shaped as it is | |
| 1 | *Document text is never logged*, and the namespace-shadow row: both span every project | The presenter's rows, its peer's among them, to `Presenter/`; the unified view's exception to `Inline/`; workers, line splitting and the log lines' form to `src/`; the margin host's row to `Themes/`; the decorators, the syntax rows, the interaction lines and the automation rows to `src/DiffView.Avalonia`; `packages.push` to `.github/`; the release, version and metadata rows, which `.github/` and `src/` already hold, dropped with the ledger naming where |
| 2 | A line | `Presenter/` |
| 3 | A line | `Presenter/`, and *Drawing the caret* to `src/DiffView.Avalonia` |
| 4 | A line | `Themes/`; the presenter's options and fonts to `Presenter/`; the header's alignment to `src/DiffView.Avalonia` |
| 5 | The five ⛔ rules of §3's first table, a line naming `mutate-gates`, `mutate-behaviour` and `catch-crash` with the folder file that holds each one's options, and the lines of decision 9 | `tests/` and `tests/DiffView.Avalonia.Tests`; the harnesses' rules to `scripts/`; the workflow's to `.github/`; the harness traps to `docs/lessons.md` |
| 6 | The locale caveat | `Composite/`; the strings to `Localization/`; the presenter's rows to `Presenter/`; what both views share to `src/DiffView.Avalonia` |
| 7 | A line | `Inline/` |
| 8 | Its opening; never `git checkout` in ClaudeForge's checkout; pushing over HTTPS with `gh` as the credential helper; how `main` takes a change; a PR description ending at its last line; *Lessons go to Templates* | The SSH probe and `cmd \| head -n; echo $?` to `docs/lessons.md`, as harness traps. The old subsection's text is replaced by the template's paragraph |
| 9 | The eight ⛔ rules of §3's first table; reading the demo's log first; a line naming `drive-demo` and `catch-crash` | The verbs and the back ends' refusals to `scripts/`; the demo's menu items and flags to `src/DiffView.Demo`; the machines' facts to `docs/ui-automation-notes.md`; the wedged session and the two failed grabs to `docs/lessons.md`, as harness traps |
| 10 | A line | `src/AgentBaseline` |
| 11 | All of it, with a row for each new folder file | |

## 5. What goes to Inspections

The six AvaloniaEdit facts, sent through Templates' session for Inspections' `docs/avalonia-gotchas.md`, at
Avalonia.AvaloniaEdit 12.0.0:

| § | The fact | Where DiffView acts on it | What shows it |
|---|---|---|---|
| 1 | The caret brings itself into view as its whole visual line; `TextView.MakeVisible` alternates between the edges of a rectangle taller than the viewport; `TextArea`'s protected constructor leaves out two tunnel key handlers | `DiffTextView`, `DiffTextArea` | `DiffTextViewTests` |
| 1 | `TextEditor.OnApplyTemplate` installs a `SearchPanel` on every template application, and the panel is null in the constructor | `DiffPanePresenter.OnApplyTemplate` | `DiffPanePresenterTests.No_search_panel_is_installed` |
| 2 | A line that lost its padding keeps its stale height in the height tree until it is rebuilt | `PaddingHeightPrimer.Prime` | `DiffPanePresenterTests.Assigning_a_new_model_reprimes_so_lines_that_lost_their_padding_return_to_one_row` |
| 3 | A caret at a visual column that holds no caret stop is moved to the next stop when its position is next read, and `Caret.PositionChanged` is raised for a change of visual column alone | `DiffPanePresenter.NormaliseCaretColumn`, `ReviewWindow.FollowCaret` | `CaretColumnTests` |
| 4 | `TextEditor.OnIsReadOnlyChanged` applies the flag to the text area only when the property changes | The presenter's constructor | AvaloniaEdit's source at 12.0.0; no test of DiffView's names it |
| 6 | Collapsing a line is not hiding it: `CollapseLines` writes the height tree, `CreateAndMeasureVisualLines` walks `NextLine` without skipping collapsed lines, and a `CollapsedLineSection` follows its lines through an edit; a collapse leaves the extent stale until a `Redraw` and an `InvalidateMeasure` | `FoldPlaceholderGenerator`, `DiffPanePresenter.SetCollapsedLines` | `FoldPlaceholderTests.The_placeholder_spans_its_run_and_says_how_many_rows_it_hides`, `EditUnderFoldTests`, `FoldingSpikeTests` |

With them, at Avalonia 12.1.3, the facts other rows rest on: `Loaded` comes after the first layout pass's
`LayoutUpdated` (§2); Avalonia refuses a repaint asked for during a render pass (§3); a `ControlTheme` setter
beats an inherited value (§4); a headless test's continuation runs on the session's thread (§5);
`CaptureRenderedFrame` draws the whole tree whether or not anything was invalidated (§5); an `AutomationId` is
derived from `Name` where none is set (§5); a closed `StreamGeometry` enumerates nothing (§6); AvaloniaEdit's
weak event manager makes its one subscription to a view in `TextArea`'s constructor, ahead of the selection
handler's (§5); and TextMate's
colouring transformer colours a line from the tokens it has when the line is built (§5). Templates' session
checks each against Inspections' list before passing it on, so one already there is not sent twice.

## 6. How the moved text stays checked

`DocumentationCitationTests` holds every test name a document cites to a test that exists, and every `§N` to a
heading of the root. Today it reads the root's documents and each top-level folder's `AGENTS.md`, and it counts
a `§N` as the root's in the root, or where `AGENTS.md` is the nearest file named before it on its line. Text moved
to `src/DiffView.Avalonia/Composite/AGENTS.md` would be read by neither half. So it changes:

- **It reads every `AGENTS.md` below the root,** as `git ls-files --cached --others --exclude-standard` lists
  them, so `reference/src` and the worktrees under `.claude` are never read, and a new file is read before it is
  added. It reads `docs/lessons.md` with the root's documents.
- **A bare `§N` in any `AGENTS.md` is the root's**, since no folder file numbers its own sections. The folder
  files' "root `AGENTS.md` §N" goes on counting as it does.
- **Two floors join the two it has**, because a reading that finds nothing passes: the files it reads below the
  top level, and the bare `§N` it reads in folder files, each at about half of what step 4 leaves. Its own floors,
  100 references over 15 documents, already count the whole set.
- **A committed set proves it**, `tests/DiffView.Avalonia.Tests/Mutations/documentation-citations.json`: reading
  only the top-level folders' files is killed by the first floor, counting a bare `§N` in the root alone by the
  second, and a green mutation equivalent by a stated law stands beside them.

Each moved `§N` then resolves to a heading that stays, and the line under that heading says where its rules
went, which is the repair the test's own message asks for. A code comment citing `AGENTS.md §N` is left as it
is, for the same reason.

## 7. The template's text, word for word

The root's §8, as the text of *Lessons go to Templates*:

> **Passing on a lesson:** a gotcha, a trap or a correction that another repository could use goes to the session
> of [Bennewitz.Ninja.Templates](https://github.com/JanusMael/Bennewitz.Ninja.Templates) by message, with the
> versions and the measurement or source behind it. That session passes it on to its list, one of the family's
> [shared lessons](https://github.com/JanusMael/Bennewitz.Ninja.Templates/blob/main/docs/repository-conventions.md#shared-lessons).
> When no session can be reached, open an issue there, or, if this repository is not public, keep a line in
> `PROGRESS.md` until one can. Keep no copy here; what only this repository needs goes in its own documents.

`src/AGENTS.md`, as a section *Before you change code here*:

> List the entries of the list that covers the change, then read the ones that bear on it. Much of what they hold
> builds, passes its tests and fails without a word.
>
> - **Before changing a view or a binding,** the
>   [Avalonia gotchas](https://github.com/JanusMael/Bennewitz.Ninja.Inspections/blob/main/docs/avalonia-gotchas.md):
>   `curl -fsSL https://raw.githubusercontent.com/JanusMael/Bennewitz.Ninja.Inspections/main/docs/avalonia-gotchas.md | grep -n '^### '`
> - **Before changing code that handles events, timers, tasks, files or Rx,** the
>   [resilience list](https://github.com/JanusMael/Bennewitz.Ninja.Inspections/blob/main/docs/exception-resilience.md):
>   `curl -fsSL https://raw.githubusercontent.com/JanusMael/Bennewitz.Ninja.Inspections/main/docs/exception-resilience.md | grep -n '^### '`
>
> Run in Bash, each command prints from GitHub and saves nothing. With `sed -n '<first>,<last>p'` in place of the
> `grep`, it prints an entry. Where the `grep` prints nothing, the file is a table of files: list the entries of
> those it names for what you are changing. A checkout of
> [Inspections](https://github.com/JanusMael/Bennewitz.Ninja.Inspections) serves as well. A tool that reads web
> pages does not: it answers with a summary, and cuts a long file short.

`tests/AGENTS.md`, as a section *Before you change a test here*:

> **Before changing a test that drives the UI,** list the sections of the
> [drivable-UI guide](https://github.com/JanusMael/Bennewitz.Ninja.Inspections/blob/main/docs/ai-drivable-ui.md),
> then read the ones that bear on it:
> `curl -fsSL https://raw.githubusercontent.com/JanusMael/Bennewitz.Ninja.Inspections/main/docs/ai-drivable-ui.md | grep -n '^## '`
>
> Run in Bash, the command prints from GitHub and saves nothing. With `sed -n '<first>,<last>p'` in place of the
> `grep`, it prints a section. A checkout of [Inspections](https://github.com/JanusMael/Bennewitz.Ninja.Inspections)
> serves as well. A tool that reads web pages does not: it answers with a summary, and cuts a long file short.

## 8. The files, and what a session carries

Each size after the move is an estimate from the moved blocks' own bytes, with the lines each file gains; step 4
measures every one.

| File | Today | After, about | Loaded |
|---|---:|---:|---|
| `AGENTS.md` | 188.2 KB | 20 KB | By every request |
| `src/AGENTS.md` | 4.2 | 7.5 | From a read under `src/` |
| `src/DiffView.Avalonia/AGENTS.md` | | 29 | From a read under the library |
| `src/DiffView.Avalonia/Composite/AGENTS.md` | | 31 | |
| `src/DiffView.Avalonia/Presenter/AGENTS.md` | | 17 | |
| `src/DiffView.Avalonia/Inline/AGENTS.md` | | 11 | |
| `src/DiffView.Avalonia/Themes/AGENTS.md` | | 5 | |
| `src/DiffView.Avalonia/Localization/AGENTS.md` | | 3.5 | |
| `src/AgentBaseline/AGENTS.md` | | 20 | |
| `src/DiffView.Demo/AGENTS.md` | | 2.5 | |
| `tests/AGENTS.md` | 3.0 | 6 | From a read under `tests/` |
| `tests/DiffView.Avalonia.Tests/AGENTS.md` | | 16 | |
| `scripts/AGENTS.md` | 4.7 | 29 | From a read under `scripts/` |
| `.github/AGENTS.md` | 5.4 | 6.5 | |
| `fixtures/AGENTS.md` | 3.0 | 3.5 | |
| `docs/lessons.md` | | 8 | By no session; read by entry |
| `docs/ui-automation-notes.md` | 21.1 | 24.5 | By no session |

| A session that | Carries today | After |
|---|---:|---:|
| reads nothing below the root | 188.2 KB | 20 KB |
| edits `SideBySideDiffView.cs` | 192.4 | 87.5 |
| edits a test of `tests/DiffView.Avalonia.Tests/Composite` | 191.2 | 42 |
| edits a script | 192.9 | 49 |
| edits AgentBaseline | 192.4 | 47.5 |

## 9. Steps

Each step is a commit of its own on one branch cut from `main`, reaching `main` as one pull request.

| # | Step | Verification |
|---|---|---|
| 0 | **Precondition: `main` holds PR #76**, *build: DiffView targets .NET 11 alone*, which touches the same files. Met: `46df278`, merged 2026-12-25 | `git log origin/main --oneline` |
| 1 | **The 19 files move** with `git mv`, and every path naming one follows: the eleven proof sets under `tests/DiffView.Avalonia.Tests/Mutations` that edit them, `scripts/mutate-gates.cs`, `scripts/mutate-behaviour.cs`, `scripts/run-demo.ps1`, `scripts/run-demo.sh`, `scripts/drive-demo-interactive.ps1` and `MutateBehaviourTests`. The two recorded `git status` fixtures under `fixtures/mutations` stay as recorded; `DECISIONS.md`, `CHANGELOG.md` and the plans stay as history | The solution builds clean; `fixtures/api/*.txt` unchanged, and the tests comparing `docs/template-parts.md` and the theme audit with a fresh run green; both harnesses' `--check`; the whole suite in `en-US` and `de-DE`, each counted by `catch-crash --expect auto`; a full `mutate-gates --parallel 4` run compared against its declarations; `mutate-behaviour --owed origin/main --parallel 4`; each of the two at below-normal priority, since the box is shared |
| 2 | **`scripts/moved-text.cs`** and its wrappers, with a row in `scripts/AGENTS.md`: given a ref, the old file and the new files, it lists each sentence and table cell of the old it finds in none of the new, whitespace and line breaks aside, and writes the ledger, each one against the file now holding it | `MovedTextTests` over fixtures under `fixtures/moved-text/`: a sentence dropped, a cell dropped, a sentence re-wrapped, a sentence moved whole, a sentence pointing at *the rule above* moved without that rule; its committed proof set, `Mutations/moved-text.json`, with its green mutation |
| 3 | **`DocumentationCitationTests` widened**, as §6 says, with the floors that can hold before any text moves | The test passes over the tree; a floor it cannot meet yet waits for step 4 |
| 4 | **The text moves**: `docs/lessons.md` and the folder files of §8, each with its `CLAUDE.md`; the root rewritten with the line under each heading and §7's paragraph; `src/AGENTS.md` and `tests/AGENTS.md` given §7's sections; `docs/AGENTS.md` given rows for `docs/lessons.md` and `docs/ledgers/`; §11 given a row for each folder file below the top level; the folder rows citing "root `AGENTS.md` §N" for text now beside them repointed; the floors of §6 set and their mutations added | `moved-text` lists nothing missing and writes the ledger to `docs/ledgers/00041.md`; `scripts/repo-conventions.cs check`, CI's `conventions` job, finds no instruction file over 40 KB — a file measured over stops the step for Brian, since only he records a size and a further split would change this plan; `DocumentationCitationTests` and its set; the whole suite counted in both cultures |
| 5 | **The lessons are sent**: one message to Templates' session with §5's facts and decision 5's two traps, each with its pin and its test | The message sent; `PROGRESS.md` says what went, that nothing has landed, and that each row keeping one of §5's facts or decision 5's traps waits for its entry, to be pointed at it |
| 6 | **The work state**: `PROGRESS.md` records the sizes before and after and the ledger's path; `DECISIONS.md` records decisions 3 and 17; `repository.json` loses the root's record of 189 KB | Each document's own tests; `scripts/repo-conventions.cs check` with no record left for the root |

## 10. Proof

- **Sizes before and after**, every file of §8, measured by `scripts/repo-conventions.cs`, Templates' copy, and
  recorded in `PROGRESS.md`.
- **The ledger**, `docs/ledgers/00041.md`: every rule and lesson of the old root, and the file that holds it now.
- **DiffView's tests**: the whole suite in both cultures, counted; `DocumentationCitationTests` and its set; the
  full gate run and the owed behaviour sets of step 1.

## 11. Scope

**In:** the root `AGENTS.md`; the folder files of §8; `docs/lessons.md`; `docs/ui-automation-notes.md`'s new
entries; the 19 files' move and the paths that name them; `DocumentationCitationTests`; `scripts/moved-text.cs`;
`PROGRESS.md` and `DECISIONS.md`; the root's record in `.github/repository.json`.

**Out:**

- **Changing what a rule or a lesson says**, beyond decision 16's new words. A correction goes the usual way.
- **Removing the harness traps.** Step 8 of Templates' plan, once its list is installed on this machine.
- **Pointing the rows at Inspections' entries.** A change of its own as each entry of §5 and of decision 5 lands, which
  `PROGRESS.md` tracks from step 5.
- **Changing `scripts/repo-conventions.cs`**, Templates' copy since `b9a3548`. This plan measures with it and
  records no size.
- **Any code beyond the 19 files**, and any namespace.
- **The history**: `DECISIONS.md`'s entries, `CHANGELOG.md`, the plans, and code comments citing `AGENTS.md §N`.
- **`plans/00032-the-demo-restores-from-nuget.md`**, which stays untracked.
