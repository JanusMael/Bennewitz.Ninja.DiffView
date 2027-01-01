# AGENTS.md — `src/`

| Project | What it is | Packs as |
|---|---|---|
| `DiffView.Core` | The UI-free diff model | `Bennewitz.Ninja.DiffView.Core` |
| `DiffView.Avalonia` | The controls — the editor, the viewer and the unified view — over AvaloniaEdit | `Bennewitz.Ninja.DiffView.Avalonia` |
| `DiffView.Demo` | The demo, a host like any other | nothing |
| `AgentBaseline` | Plan 00034's consolidation tool, a host of `SideBySideDiffView` | nothing |

The libraries' contracts are in the folder files below: `DiffView.Avalonia/AGENTS.md` and those of its
`Presenter`, `Composite`, `Inline`, `Themes` and `Localization` folders, and AgentBaseline's in
`AgentBaseline/AGENTS.md`. Below are those that span every project; the root `AGENTS.md`'s §1 to §7 and §10
say where each of its sections went.

## Rules

| Rule | Why | Guarded by |
|---|---|---|
| **The two libraries share their internals with their own tests and nothing else.** Each sets `SolutionFriendGrants` false and declares its one grant; the demo and AgentBaseline take the solution's generated grants | A host reaching a library internal fails to compile, so the demo and AgentBaseline are held to the public surface by the compiler and not by discipline | `AssemblyQualityTests.No_library_grants_its_internals_beyond_its_own_tests` (`BNAQ1005`) |
| Every packable project carries a licence, an author, both URLs and tags | Each defaults to something wrong rather than failing | `PackagingTests.Every_packable_project_carries_the_metadata_a_consumer_needs` |
| `VSTHRD101` and `VSTHRD110` fail the build, here, in the tests and in the scripts; the analyzer package's other rules are off | An async lambda given where a void delegate is expected ends the process on a throw, and a task nobody awaits loses its failure | the root `Directory.Build.props`, as the family's template has it, and warnings as errors |
| CodeQuality's rules fail the build, here, in the tests and in the scripts, each at its package default but `BNCQ1001`, which the root `.editorconfig` switches on, and `BNCQ1002`, which it has name DiffPlex beside the two namespaces the rule covers by default; a finding is fixed, or suppressed by a `#pragma` around its one line with its reason above it | A rule switched off for a file or a project hides the next real finding there, and a suppression without its reason cannot be judged | the root `Directory.Build.props` and warnings as errors; each rule's build kill in `scripts/mutate-gates.cs`; `DECISIONS.md` lists every suppression |
| No namespace authored here carries a segment matching the root namespace of an assembly it references | C# then resolves a framework type to ours, and fails with `CS0234` | `BNCQ1004` at the build; `AssemblyQualityTests.No_shipped_namespace_shadows_a_referenced_root` over both shipped assemblies, for what a suppression would let through |
| **A received file is never markup.** The Avalonia package compiles and embeds every `**/*.axaml` under a project, and the root `Directory.Build.props` adds `**/*.received.*` to `DefaultItemExcludes`, which that glob honours as the SDK's own globs do | A gate's rejected copy left beside a theme, as `ReferenceAuditTests` leaves one beside a stale compat dictionary, would be compiled and embedded without a word, and the library would pack it | `ReceivedFileTests.A_received_file_beside_the_markup_is_not_handed_to_the_markup_compiler` |
| **Every button and every other input control written in markup carries a tooltip** — Brian's rule, held since 2026-11-10 | A control a person cannot ask about by hovering is guessed at: the review window shipped seven buttons whose names a screen reader reads and a pointer never shows | `BNXQ1011` in `TooltipCoverageTests.Every_input_control_the_repository_writes_in_markup_carries_a_tooltip` |
| **No markup asks for a binding the XAML compiler does not check, and every lookup by name of a resource that varies by theme passes the theme variant** — Brian's choice of 2026-12-23 | Each fails without a word: a wrong path in a binding the compiler does not check builds and shows only as a warning in a running application's log, and a lookup with no variant never finds a key defined only in a variant's theme dictionary, so a caller with a fallback draws one colour in both | `BNXQ1012` in `SilentFailureTests.No_markup_asks_for_a_binding_the_compiler_does_not_check`; `BNXQ1021` in `SilentFailureTests.Every_lookup_by_name_of_a_resource_that_varies_by_theme_passes_the_theme_variant`, handed the library's and the demo's assemblies, without which it reads no code |
| **A colour or a brush is made only by the palette: `DiffBrushes`, and the markup of the two palettes and the two dictionaries `theme-audit compat` writes. A named brush is also read by the presenter's constructor; a resource is looked up by name only in `DiffBrushes.Resolve` and the presenter's constructor; and no window is constructed but one the library or the demo declares** — Brian's choice of 2026-12-30 | A colour made elsewhere does not follow the theme or the colour-blind palette, which `DiffBrushes` reads from the tokens; and a lookup by name is a string nothing checks | `BNAQ1010` in `ConfinementTests.No_colour_brush_lookup_or_window_is_made_outside_where_it_is_confined` |
| **A build leaves the native libraries' debug symbols in the NuGet cache, but for the libraries `KeepNativeSymbols` names, for the platform the SDK runs on or a publish is for; the demo names SkiaSharp in Debug, and nothing else names any** — the root `Directory.Build.targets`, Templates' text, and Brian's choice of 2026-12-30 | SkiaSharp's and HarfBuzzSharp's, for three Windows platforms, are about 300 MB in every output that can reach Avalonia, tests included, and nothing there reads them but a debugger stepping into Skia | `FamilyConventionTests.The_native_libraries_debug_symbols_stay_in_the_nuget_cache`, over the test assembly's `.deps.json`; `FamilyConventionTests.A_debug_build_of_the_demo_keeps_skias_symbols_for_its_own_platform_and_a_release_build_none`, asking MSBuild as if on `win-x64` |
| **No dictionary's entry is a `<DynamicResource>`** — Brian's choice of 2026-12-30 | It builds, and a `{DynamicResource}` that takes the entry throws `InvalidCastException`, where a `{StaticResource}` gets the colour it names | `BNXQ1022` in `SilentFailureTests.No_dictionary_entry_is_a_dynamic_resource` |
| **Every tooltip placed above or below its control sets `ToolTip.VerticalOffset`** — Brian's choice of 2026-12-31 | Avalonia's default offset of 20 is made for a tip at the pointer, and moves a tip placed `Top` down by 20 pixels, over the control it describes | `BNXQ1023` in `TooltipCoverageTests.Every_tooltip_placed_above_or_below_its_control_sets_its_offset`, its count of placed tooltips pinned at none; `TooltipCoverageTests.The_offset_rule_finds_a_tooltip_placed_over_its_control`, over markup of its own, because a rule that reads nothing here passes whatever it has stopped doing |

## Before you change code here

List the entries of the list that covers the change, then read the ones that bear on it. Much of what they hold
builds, passes its tests and fails without a word.

- **Before changing a view or a binding,** the
  [Avalonia gotchas](https://github.com/JanusMael/Bennewitz.Ninja.Inspections/blob/main/docs/avalonia-gotchas.md):
  `curl -fsSL https://raw.githubusercontent.com/JanusMael/Bennewitz.Ninja.Inspections/main/docs/avalonia-gotchas.md | grep -n '^### '`
- **Before changing code that handles events, timers, tasks, files or Rx,** the
  [resilience list](https://github.com/JanusMael/Bennewitz.Ninja.Inspections/blob/main/docs/exception-resilience.md):
  `curl -fsSL https://raw.githubusercontent.com/JanusMael/Bennewitz.Ninja.Inspections/main/docs/exception-resilience.md | grep -n '^### '`

Run in Bash, each command prints from GitHub and saves nothing. With `sed -n '<first>,<last>p'` in place of the
`grep`, it prints an entry. Where the `grep` prints nothing, the file is a table of files: list the entries of
those it names for what you are changing. A checkout of
[Inspections](https://github.com/JanusMael/Bennewitz.Ninja.Inspections) serves as well. A tool that reads web
pages does not: it answers with a summary, and cuts a long file short.

## Hard invariants

| Invariant | Failure signature if broken | Canonical source |
|---|---|---|
| Workers never touch a `TextDocument`; AvaloniaEdit enforces owner-thread access | `InvalidOperationException` from `TextDocument.VerifyAccess` | `DiffDocumentBuilder.Build` takes `PaneSource` text; `DiffSearch.Find` reads `IPaneText`, which the composite supplies as `DocumentPaneText.Capture` — an immutable snapshot plus the line table, both taken on the UI thread |
| Line splitting agrees three ways: `LineSplitter`, DiffPlex `LineChunker`, AvaloniaEdit `NewLineFinder` | Kinds and padding land on the wrong lines for CR or mixed input | `DiffPane.Lines` count equals `TextDocument.LineCount`; test `DiffPanePresenterTests.The_model_and_the_editor_count_the_same_lines_on_mixed_line_endings` |
| Every line is the family's form: a tag, `[Area.Kind]`, then `key=value` pairs and nothing else; free text quoted by the template, `path="{Path}"`; no hole carrying `:l` or any other format; a warning or an error saying why in `reason="…"`; and every value handed to a hole a string or a number — an enum by its name, a flag as `true` or `false` | A line that reads one way in a family sink and another in the library's tests: a family sink renders `{Message:lj}`, which writes an enum handed over as itself quoted, `button="Left"`, and a flag `true`, where `Microsoft.Extensions.Logging`'s own formatter writes the enum bare and the flag `True`; and `:l` on an enum makes `Enum` throw a `FormatException` from inside the log call | `DiffViewLog`; tests `LogFormTests.Every_template_a_project_under_src_hands_a_log_call_is_in_the_familys_form`, `LogFormTests.Every_line_the_library_writes_reads_the_same_in_a_family_sink_as_under_Microsoft_Extensions_Logging` and `DemoActionLogTests.The_library_s_interaction_lines_reach_the_demo_s_log_at_the_level_it_keeps`, each reading a line as `FamilySink.Render` writes it — never through `LogEvent.RenderMessage`, which quotes every string itself |
