# 00037 — Each surface logs what its user did

> Status: **approved 2026-11-21**. Supersedes nothing.

Brian, 2026-11-19, after AgentBaseline's review window died under him with a stack overflow and left no log, only the
trace in his terminal: *"we need to hook up a log to agentbaseline, preferably in the style of ClaudeForge"*, and
then *"claudeforge has a pretty good balance of 'logging user interactions' and 'not spamming the logs' and it has
proven multiple times that Agents can use the log to figure out the exact path a user took; ideally our logging in
both DiffView, its demo, and agentbaseline could have simliar support"*. Shown the forms side by side, he chose
ClaudeForge's for every line: *"I want ClaudeFOrges form everywhere and we should coordinate that standard with
Templates session to route to the appropriate repo to enforce it"*.

What each surface writes today, read on 2026-11-19:

| Surface | What it writes |
|---|---|
| ClaudeForge | 151 templates at `Information`, every literal one under its `src`, each a discrete act of the user's: a page, a command, an edit, a dialog's choice, a save with its changes. 67 of them are `[Area.Kind]` and `key=value` pairs alone, `[Backup.Tab] index={Index} tab={Tab}`; 44 are `[Area]` and a sentence; 35 mix the two or vary the tag; 5 carry no tag. 9 at `Debug` for its internals. No pointer motion, row selection or typed text. A `Starting` line and an `Exiting` line on every exit, so a start with no end is a death. Its current pipeline, `Bennewitz.Ninja.AppServices`, writes each line unbuffered and flushes every 2 s. Its form and its balance are held by convention, `// Permanent:` comments at ten sites, with no policy written down and no test of either |
| The library | Sentences with `:l` holes. Builds, finds, render faults and state at `Information` and above; at `Debug` under `DiffViewLogCategories.Interaction`, a pane's clicks, a pointer's selections and a fold's opening (`DiffViewLog.PaneClick`, `PaneSelection`, `FoldOpened`). Not the keyboard's caret or selection, a copy, an edit, a save or revert, a navigation, the find bar, a menu's choice, a command, or the connector's, the map's or the headers' acts |
| The demo | Sentences too. Plan 00029's `ActionLog`: the host and the window at open, menu choices, commands by name and source, the change a navigation landed on, copies and coalesced edits, beside the library's interaction lines raised to `Information` (`DemoLogging`). Its pipeline is `LayeredEditors.Avalonia.Diagnostics` 1.0.1, packed from the ClaudeForge checkout, with the live log on F12 |
| AgentBaseline | Nothing. Its `SideBySideDiffView` is given no logger factory |

## 1. Decisions

| # | Decision | Why |
|---|---|---|
| 1 | **A line is an act of the user's, at `Information` where the host keeps it.** A command, a menu's choice, a click on a control, a move, a verb, a save, an edit once it rests. Nothing continuous: no pointer motion, no scrolling, no drag's intermediate positions, no keystroke as typed, and nothing a program did on its own | ClaudeForge's measure, the one Brian names. A line per act is what lets a path be read back; a line per event is what buries it |
| 2 | **Every line takes the family's form: `[Area.Kind]`, then `key=value` pairs separated by single spaces, and nothing else.** The library's, the demo's and AgentBaseline's, every line each writes today converted. The tag's two parts are PascalCase, the surface and then the act (`[Pane.Click]`, `[Diff.Command]`, `[Review.Take]`), and `[Area]` alone is never a tag. Keys are camelCase. Free text is quoted by hand in the template, `section="{Section}"`; numbers, booleans, enums and identifiers stand bare (`side=left`, `line=12`); no hole carries `:l`, every sink renders `{Message:lj}`, and a quote inside a value is not escaped. A warning or an error says why in `reason="…"`, and its exception goes in the exception argument, never the template. Where an act came from is a key of its own, `source=keyboard`, `menu`, `button` or `pointer` | Brian's choice, 2026-11-19, with the three forms in front of him: one form in every repository, so DiffView's lines read as ClaudeForge's do inside ClaudeForge's own log. Only 67 of ClaudeForge's 151 are this form, so its pure lines are the model and not its average. The rest is the standard Brian settled on 2026-11-20 in Templates' plan 00014, point for point. Hand-written quotes over `{Message:lj}` read the same under `Microsoft.Extensions.Logging`, which writes a string as it is, and under Serilog, which quotes one only where a sink renders `{Message}`; and with no `:l` anywhere, AGENTS.md §1's measured trap, an `:l` on an enum throwing inside the log call, cannot be written. ClaudeForge's lines say what and where but not always how, so F5 reads as the toolbar's; the source is the one thing a reconstruction cannot infer |
| 3 | **A session opens with where it ran and closes with that it ended**: `[App.Start] name="…" version=… pid=…` and `[App.Exit] code=… elapsedMs=…` on every exit the process controls, in the standard's shape; beside them `[App.Host]`, the machine, OS and runtime, and `[App.Window]`, the window's size and scaling and the command line's shape. Each app writes its own start and exit lines until it moves to AppServices.EntryPoint, which writes them, with plan 00032 | ClaudeForge's start-and-exit pair is how a death shows in its log. It names no machine and no window, which the demo already does and a reconstruction needs. The standard gives the two lines to AppServices.EntryPoint and has no app write its own, but the demo and AgentBaseline run on the demo's pipeline until plan 00032 moves them, so until then each writes them as the entry point will |
| 4 | **A line reaches the disk as it is written**, so a process that dies outright leaves every line before its death | A stack overflow fails fast and runs no handler, which is how AgentBaseline died on 2026-11-19. ClaudeForge's current pipeline writes unbuffered; the demo's is measured in step 1 |
| 5 | **Both apps use the demo's pipeline**: `LayeredEditors.Avalonia.Diagnostics` 1.0.1, its `AvaloniaDiagnostics.ConfigureLogging`, and its live log on F12. Moving both to `Bennewitz.Ninja.AppServices.Avalonia`, ClaudeForge's current package, stays plan 00032's | Plan 00032 is parked on Brian's word until ClaudeForge's live-log window is published, so that F12 keeps working, and on 2026-11-19 it still was not: `2026.4.1116`, the latest, carries none. Two apps moving then is one move |
| 6 | **The library logs every act on its own surfaces**, at `Debug` under `DiffViewLogCategories.Interaction` beside its clicks, selections and folds: a command run through its key map, a choice from its menus, a copy, the find bar's acts, the change a navigation lands on, the connector's, the map's and the headers' acts, an edit once it rests, a save and a revert. A host that keeps `Information` is told none of it, and one that raises the category is told all of it | The demo reconstructs these from outside today, hooking commands, copies and edits in its own `ActionLog`, so AgentBaseline would need a copy and every later host another. Written once in the library, every host gets the same lines by raising one category, the switch AGENTS.md §1 already names. Brian confirmed it on 2026-11-19 |
| 7 | **The demo writes only what is the demo's**: its host and window lines and its own menu. What the library now writes, `ActionLog` stops writing | One act written by two writers is written twice |
| 8 | **AgentBaseline logs its review**, in a category of its own at `Information`: the start-up's corpus, seed, decision file and what it left out; each move, with the candidate's label and position and whether a button or a key made it; each verb, with the section's heading path and its outcome; each save's outcome, a stale save refused and one accepted; and the theme switch. It hands its view the demo's factory, the interaction category raised, so its panes' acts land in the same file | Its path is moves and verbs over two panes, and the death that began this plan happened in a pane |
| 9 | **No line carries text the user compares, writes or decides, nor a secret**: no document text, no section's body, no decision's text, no find query but its length, `queryLength=`, nothing from the clipboard, and no token or environment variable's value. AgentBaseline names a section by its heading path, `section="…"` | AGENTS.md §1's rule, and §10's for the decision file. A heading path names a rule rather than stating it, the decision file already holds every one in plain text beside the text of every take, and without it a verb's line cannot say which rule it was about. Brian chose it over a position on 2026-11-19 |
| 10 | **Each surface's form and balance are tests**: a scripted session through each surface counts one line per act, none for a pointer's motion or a scroll, and the sentinel text in no line; and every template the library, the demo and AgentBaseline write holds to decision 2's form, a tag, pairs and no `:l` | ClaudeForge holds its form and its balance by convention alone, and its lines drifted into five shapes; here a change that starts logging a stream, or writes a sentence, fails a test |
| 11 | **The form is every repository's standard, each part enforced where it can be**: its text in Templates' `docs/repository-conventions.md`, through Templates' plan 00014; the tag, the pairs and the ban on `:l` a CodeQuality rule over the constant templates handed to `ILogger.Log*`, `LoggerMessage` and Serilog's `Log.*`, through Inspections' plan; the start and exit lines AppServices.EntryPoint's, through AppKit's; and a sensitive key's value through one helper in AppServices.Logging, which review holds. Until each is published, decisions 2, 3 and 10 are this repository's own rules; once one is, DiffView takes it at a pinned version and follows it where the two differ | Brian's word on 2026-11-19, *"coordinate that standard with Templates session to route to the appropriate repo to enforce it"*. The Templates session routed it that day, and Brian settled its decisions on 2026-11-20. A conventions check reads files and not syntax, which is why the grammar is an analyzer's |

Dismissed, one line each:

- **Keeping DiffView's sentences**: they would read differently from ClaudeForge's lines in ClaudeForge's own log, and
  Brian chose one form.
- **Sentences behind a tag**: searchable by tag, but the body would still differ from repository to repository.
- **Free text quoted through an `:l` hole**: the standard bans `:l`; the quotes are the template's, and the sink
  renders `{Message:lj}`.
- **Moving to `Bennewitz.Ninja.AppServices.Avalonia` now**: plan 00032's, parked until ClaudeForge's live-log window
  is a package.
- **Pointer motion or scrolling at `Debug`**: still a line per event, only hidden; the drag and the scroll that
  matter are written once, where they end.
- **A session id on every line**: one process writes its session between a start and an end line, and ClaudeForge's
  log has been read back without one.
- **A section named by its position or its hash**: unreadable without the documents to hand.

## 2. Scope

**In:** the form, with every line the library and the demo write today converted to it; AgentBaseline's log and its
live-log window; the library's interaction lines for the acts decision 6 names; the demo's `ActionLog` trimmed to its
own acts; their tests and proof sets; the estate standard's check, if it is published before the plan ends;
`AGENTS.md`, `DECISIONS.md`, `PROGRESS.md` and `CHANGELOG.md`.

**Out:** writing the estate standard and enforcing it, which the Templates session routes; moving the pipeline to
`Bennewitz.Ninja.AppServices.Avalonia`, plan 00032; ClaudeForge's own log; logging the library's internals beyond what
it logs now; any viewer beyond the package's F12 window; sending a log anywhere.

## 3. Steps

| Step | What | Verified by |
|---|---|---|
| 1 | The pipeline, measured: whether `LayeredEditors.Avalonia.Diagnostics` 1.0.1 writes each line through to the disk, what it writes at a start and an exit, and whether its file and its live log render `{Message:lj}` | A scratch process that configures it as the demo does, logs a line with a hand-quoted string hole, and dies by `Environment.FailFast`: every line before the death is in the file, and the string reads `section="…"` and not `section=""…""`. The answers go to `DECISIONS.md`. If the package buffers or quotes, decisions 2 and 4 are met through its `ConfigureLogger` hook, or the plan stops for Brian |
| 2 | The form (decision 2): every template in `DiffViewLog` and in the demo converted, a line for a line, none added or dropped, and every `:l` gone | The tests that read lines today, `InteractionLogTests`, `DemoActionLogTests` and the sentinel tests, assert the new lines; a new test reads every template the library and the demo write and holds each to the form; the sets that hold those files follow their edits, each with its green control |
| 3 | AgentBaseline's log: the pipeline configured as the demo's, under its own name and logs directory, which its start-up text names; the start and exit lines and the fatal-error hooks (decisions 3 and 4); F12; the factory handed to its view; its review's lines (decisions 8 and 9) | A test class over a Serilog pipeline, as `DemoActionLogTests` reads one: a scripted review writes one line per move, verb and save and none for a caret's move; the sentinel in no line; every template in the form. A new set, `review-log.json`, with its green control |
| 4 | The library's acts (decision 6) | Tests in `InteractionLogTests`, a line per act at `Debug` and none at `Information`, the sentinel in none of them; a new set, `interaction-log.json` |
| 5 | The demo's share (decision 7) | `DemoActionLogTests` follows it, every act still written once; its set |
| 6 | The record: `AGENTS.md` §1, §6, §9 and §10 rows, §1's `:l` row becoming the form's, no hole carrying `:l` and every sink rendering `{Message:lj}`; `DECISIONS.md`; `PROGRESS.md`; `CHANGELOG.md`, since a host reading the library's lines sees every one change; the suite under `catch-crash --expect auto`; and a pass through AgentBaseline over the 2026-11-10 corpus whose log, read cold, gives back the path taken | The suite's verdict, and the pass read back from its log alone |
