# Decisions

Decisions made during implementation, and drift from
[plan 00001](plans/00001-side-by-side-diff-control.md). The plan itself is not edited after
approval; this file is where the record lives. Newest at the bottom.

## AvaloniaEdit: upstream package, no fork

`Avalonia.AvaloniaEdit` 12.0.0 from NuGet. SourceGit's fork (`love-linger/AvaloniaEdit`,
branch `patch-on-12.x`) is one commit on upstream master, 9 files, +45/−46: a
`VisualLinesValid` guard in `BackgroundGeometryBuilder` (replicated in our own renderers), lone
`\r` no longer a line terminator (upstream behaviour kept; DiffPlex's `LineChunker` agrees with
upstream), scroll slack, package bumps and cosmetics. Fallback if a post-12.0.0 master fix is
needed: a submodule of upstream at a pinned commit.

## Local feed for packages from the author's other repositories

`NuGet.config` lists `../nuget-local` — `/home/janus/c/nuget-local` on this machine — with
package-source mapping so `LayeredEditors.*` and `Bennewitz.Ninja.ThemeAudit` resolve only
from it. `LayeredEditors.Avalonia.Diagnostics` was packed from the ClaudeForge checkout at
`befedb0` as version **1.0.0** (its project sets no package version; the AutoVersioning
generator stamps assemblies, not packages). The project also sets `PackageReadmeFile` without
shipping a README, so `scripts/pack-diagnostics.cs` overrides that property to empty — recorded
as an upstream fix to contribute. `Bennewitz.Ninja.ThemeAudit` packs as 1.0.0 for the same
reason; package versioning for both is a later decision.

## Reference fetching is a .NET file-based app, wrapped

The plan names `scripts/fetch-reference.sh` (bash 3.2) and `.ps1` (pwsh 7). Both exist, as thin
wrappers around `scripts/fetch-reference.cs`, a .NET 10 file-based app that parses the JSON
manifest with `System.Text.Json` and drives git through `Process`. Reason: the manifest is JSON,
`jq` is not on every machine, and the working conventions forbid hand-rolled JSON parsing in a
shell. The SDK is the one tool every machine here already has. The `EnsureReferenceSources`
target hooks `Build` of the Avalonia test project rather than a test target: under
Microsoft.Testing.Platform there is no `VSTest` target to hook, and the script is a fast no-op
when every checkout is present.

## Reference pins

| Source | Pin | Why |
|---|---|---|
| Semi.Avalonia | `v12.1.0.1` | The consumed package is 12.1.0.1 |
| Avalonia | `12.1.2` | The consumed package is 12.1.2; sparse to the Fluent and Simple theme folders |
| AvaloniaEdit | `12.0.0` | The consumed package is 12.0.0 |
| DiffPlex | `f500e73f28e28813f942f1f16dec5a34b40e48e3` | DiffPlex tags no 1.9.0 release; this master commit carries `<Version>1.9</Version>` and the 1.9.0 `Differ` |
| ClaudeForge | `befedb047b6425494de16772b261217a426ecd4d`; local sibling `../cl/ClaudeForge` preferred | The checkout the reuse analysis and the diagnostics package were taken from |

**Superseded 2026-12-15 — a package's pin is read off the package.** The family's kit works each out from the version
`Directory.Packages.props` pins and the commit that package's nuspec records, and only ClaudeForge, which no package
pins, names a commit, in `reference/sources.json`: *The reference sources are the family's reference kit, in
reference/src*. The table is Phase 0's.

## Documentation is mandatory on public API

Library projects generate XML documentation and CS1591 stays an error under warnings-as-errors,
so every public type and member is documented when it is written. Test projects and the demo
are exempt by not generating documentation files.

## The accessibility guard also covers menu items

ClaudeForge's guard lists buttons, inputs, pickers and lists. Menus are the demo's main
interactive surface, so `MenuItem` is in this repository's interactive set, and the baseline
starts at zero for every file.

## Test stack: xunit v3 3.2.2 on Microsoft.Testing.Platform 1.9.1, `dotnet test` in MTP mode

`Avalonia.Headless.XUnit` 12.1.2 is compiled against `xunit.v3.extensibility.core` 3.2.2. On
xunit v3 4.0.0 its test-framework discoverer never hooks in, every `[AvaloniaFact]` runs as a
plain test and `Application.Current` is null. `xunit.v3` is therefore pinned to 3.2.2, whose
core rides Microsoft.Testing.Platform 1.9.1; `Microsoft.Testing.Extensions.TrxReport` is pinned
to 1.9.1 for the same reason (2.4.0 pulled the platform to 2.4.0 and xunit's bundled MSBuild
extension failed to load `IDataConsumer`). The .NET 10 SDK no longer runs xunit v3 through the
VSTest bridge, so `global.json` carries `"test": { "runner": "Microsoft.Testing.Platform" }`,
`Microsoft.NET.Test.Sdk` and `xunit.runner.visualstudio` are absent, and the command is
`dotnet test --solution DiffView.slnx` (`--report-trx` for CI). Verify's xunit v3 package is
`Verify.XunitV3`. Serial execution of the Avalonia tests comes from `xunit.runner.json`
(`parallelizeTestCollections: false`) — the assembly attribute for it is obsolete in newer xunit.

## Rendered snapshots carry no machine-specific text

The first smoke snapshot printed the log directory in the demo's status bar, which differs per
user and OS. Rendered text in anything the snapshot tests capture must be machine-independent;
the demo shows the logs path as a tooltip, in the Debug menu and in the log itself instead.

## Virtual padding: go

The Phase 1 spike (`tests/DiffView.Avalonia.Tests/Spike`, `VirtualPaddingSpikeTests`) passed all
six items of the plan against two plain `TextEditor`s — AvaloniaEdit 12.0.0 on Avalonia 12.1.2,
headless with Skia — so the padding design stands: the source document is never touched, padding
is a zero-width `DrawableTextRun`, and heights are primed. No projection layer, no plan 00002.
What the spike established, each a fact the Phase 4 presenter is built on:

**Line metrics.** For a `DrawableTextRun`, Avalonia's `TextLineImpl.CreateLineMetrics` takes
`ascent = min(ascent, −run.Baseline)` and `descent = max(descent, run.Size.Height − run.Baseline)`,
then `height = descent − ascent + lineGap`. AvaloniaEdit's `LineHeightFactor` (default 1.16) makes
a plain row taller than its text, and the text is centred with
`halfSlack = (DefaultLineHeight − naturalTextHeight) / 2` above and below. A spacer with
`Baseline = ascent + halfSlack + above · lineHeight` and
`Size.Height = Baseline + descent + halfSlack + below · lineHeight` therefore makes the visual line
exactly `(1 + above + below) · lineHeight` tall with its text centred in its own row — measured
exact to 10⁻⁶ px for padding above a line and trailing padding after the last line. Ascent,
descent and line gap come from `new TextMetrics(typeface.GlyphTypeface, fontSize)`, the numbers
the formatter itself starts from. The run's `Properties` must be non-null: Avalonia switches on
its `BaselineAlignment` and throws on a null run properties object.

**One element per padded line, at the line start.** Visual length 1, document length 0, emitted at
the line's offset whichever direction the padding goes; direction lives in the run's metrics. The
element returns no caret stop of its own and reports `HandlesLineBorders = true`, so the visual
line adds no implicit stop at column 0 and the text element supplies column 1 for the line's first
offset; on an empty line the element is alone and supplies that single stop itself. Every arrow
key, `End`, `Home` and click then moves one caret position per press, and a click at x = 0 lands on
column 1 because Avalonia's hit test gives a zero-width run a trailing length of 1.

**Known wart, owned by Phase 4.** `Home` pressed twice — AvalonEdit's toggle to "column 0, before
the indentation" — puts the caret on the padding column: same offset, same x, and the next `Right`
is a no-op. The presenter normalises the caret's visual column on `Caret.PositionChanged` to
`VisualLine.GetVisualColumn(offset)`.

**Superseded 2026-12-15 — the presenter sets no column.** AvaloniaEdit moves a caret off the padding's column itself
when the position is next read, the element giving it no stop there, and the presenter only has it read then: *The
caret's column on a padded line is read and never set*.

**Priming.** `TextView.GetOrConstructVisualLine` writes the line's height into the height tree,
but the scroll extent is republished only by a measure pass, so priming ends with
`InvalidateMeasure`. A padded line's height-tree position is the top of its padding block; the row
it shares with the other side is `position + above · lineHeight`. Heights survive `Redraw`; a
`Document` swap recreates the tree, and a `FontSize` change rebases only lines still at the old
default height (padded lines keep stale heights) — both re-prime, as the plan says.

**Priming cost.** 10,000 gaps: 10.3–10.5 s in one pass, 200–240 ms in batches of 256 with
`Redraw()` between batches (two runs each, Debug, this machine). `GetOrConstructVisualLine` keeps every built line in the text view's list, and both the
`GetVisualLine` lookup and the `VisualTop` refresh walk that list — quadratic in the batch.
`PaddingHeightPrimer` batches; the batch size is a named constant carrying this measurement.

**Selection and caret.** `TextArea.SelectionBrush` transparent, `SelectionBorder` null,
`Caret.CaretBrush` transparent; renderers in `KnownLayer.Selection` and `KnownLayer.Caret` draw
from `VisualYPosition.TextTop` / `TextBottom`, which span the natural text height inside the row.
Pixel-asserted: neither paints a padding row.

**Editor settings the presenter forces.** `AllowScrollBelowDocument` defaults to true in
AvaloniaEdit 12 (the WPF original defaults to false); the presenter sets it false on both panes so
`ExtentHeight` equals the height tree's total. Scrollbar visibility `Hidden` keeps scrolling
enabled without a bar; `Disabled` switches the text view to word wrap.

**Theme include.** Only `avares://AvaloniaEdit/Themes/Base.xaml`, `Themes/Fluent/AvaloniaEdit.xaml`
and `Themes/Simple/AvaloniaEdit.xaml` are addressable; the per-control files are merged at compile
time. `Base.xaml` carries the `TextEditor` and `TextArea` control themes without the Fluent or
Simple static-resource keys Semi lacks, so the spike merges it into its window. Phase 4's presenter
style replaces it, bound to `DiffView.*` tokens only.

## Stopwatch tests are excluded by an MSBuild property

Tests that measure carry `[Trait("Category", "Perf")]`. `tests/Directory.Build.props` sets
`TestingPlatformCommandLineArguments` to `--filter-not-trait Category=Perf` unless
`IncludePerfTests` is `true`, and `dotnet test` in Microsoft.Testing.Platform mode honours the
property, so the default run and CI skip them and
`dotnet test --solution DiffView.slnx -p:IncludePerfTests=true` runs them. Their numbers are read
from the test output (the `.trx` report carries it) and recorded in `PROGRESS.md`.

## Diagnostics package 1.0.1: the pack script stamps the version, the pin follows the fix

Phase 0's manual check found that F12 inside the live-log window did not close it: the
toggle lived on the host's main-window key handler, which never sees a key pressed while the
log window has focus. The fix belongs to the package, so it went to ClaudeForge first per the
plan's *Contributing back* protocol — branch `fix/diagnostics-live-log-f12-and-readme`,
pull request https://github.com/JanusMael/ClaudeForge/pull/37 — together with the README the project's `PackageReadmeFile` had been
naming without shipping. `scripts/pack-diagnostics.cs` no longer clears that property; it now
stamps `PackageVersion` (**1.0.1**) because the upstream project sets none, and the ClaudeForge
pin in `reference/sources.json` moved to the branch head `f7980f2` so CI packs the same
source the local sibling checkout is on. The three move together: the pin, the constant in the
pack script, and the version in `Directory.Packages.props`. When the pull request merges, the
pin moves to the merge commit in a routine bump.

## Theme audit: Avalonia's variant lookup, modelled exactly

Building the inventories over the real checkouts exposed five gaps between a naive model and
what Avalonia resolves; the walker models each, and the runtime tests
(`ThemeResolutionTests`) confirm the static view against `TryGetResource`.

- **Default is a fallback, not a variant.** Avalonia looks a key up in the requested variant,
  then along its `InheritVariant` chain, then in `Default`; Fluent and Simple declare only
  `Default` and `Dark`, so their `Light` *is* `Default`, and a key present in `Default` but
  absent from `Dark` still resolves under `Dark`. `ThemeInventory.ForVariant` applies the chain
  and `Default`'s keys sit under every variant. Lookup order, lowest first: shared base, `Default`,
  inherit chain, own — an inheriting variant sees its parent over `Default`, never the reverse
  (the first cut had that backwards and painted NightSky's page white).
- **A dictionary with no `ThemeDictionaries` has one variant, `Default`;** one that declares
  variants but no `Default` still serves its base keys under any variant, through the last
  fallback.
- **`StyleInclude` is an include.** Fluent and Simple reach their control themes through
  `StyleInclude → Styles.Resources → MergeResourceInclude`; following it took Fluent from 831 to
  1153 keys with nothing unresolved.
- **Linked files and code providers are declared, not guessed.** Simple's
  `/Strings/InvariantResources.xaml` is an MSBuild link into Fluent's folder (`ThemeSource.Links`);
  Fluent's `SystemAccentColors` and `ColorPaletteResourcesCollection` are `ResourceProvider`s in
  C# (`ThemeSource.Providers`, with the accent and its six HSL shades as literals). Both live in
  `theme-audit.json`, so the report names what was assumed.
- **Brush opacity is part of the colour.** Semi's `SemiColorText1..3` are Grey9 at `Opacity`
  0.8/0.62/0.35; the opacity multiplies into the alpha along the alias chain so contrast is
  scored as seen.

## Compat dictionaries: mapped colours, verbatim aliases, no templates, and stand-in variant keys

`theme-audit compat` writes, per target variant, every key the source theme defines that the
target lacks. The reviewed table (`src/ThemeAudit/Mappings/FluentToSemi.json`,
`SimpleToSemi.json`) maps only what has a meaning in the target: the 14 opaque `System*`
colours and the seven accent shades onto Semi's palette tokens, the Simple `Theme*` colours onto
Semi's greys by their Light value. Everything else is Fluent's or Simple's own definition copied
verbatim — the `SystemControl*` brushes and control resources are aliases and follow the mapped
colours; the white-or-black-at-alpha ramps read the same over Semi's surfaces. Templates, styles
and includes are never copied: Fluent's 36 named sub-templates would restyle controls Semi
already themes. Every generated element must close over the target or the dictionary itself;
a colour that would dangle is written out and flagged for review (none was), anything else is
dropped with the reason (two Simple keys reference colours Simple never defines).

**Semi's high-contrast variants define `HighlightColor` themselves,** a name Simple also uses.
An application's `Resources` are consulted before its `Styles`, so a compat entry in the
dictionary's `Dark` would shadow NightSky's own value; the generator restores such a key in a
per-variant dictionary. Avalonia's `ThemeVariant` type converter accepts only `Default`,
`Light` and `Dark` as strings — a custom variant needs `{x:Static}` — and `DiffView.Avalonia`
does not reference Semi. `ThemeVariant` equality is by key, and Semi declares each variant as
`new ThemeVariant("Aquatic", ThemeVariant.Dark)`, so `SemiThemeVariants` in `DiffView.Avalonia`
declares the same four keys and the generated dictionaries address them through it
(`variantKeys` on the compat entry); the runtime test proves `SemiTheme.NightSky` finds them.
A project that references Semi (ClaudeForge) omits `variantKeys` and gets Semi's own keys.

The dictionaries are opt-in: `DiffViewResources.FluentCompatUri` / `SimpleCompatUri`, merged
after the theme by a host that runs Semi and also hosts Fluent- or Simple-templated controls.
`Themes/DiffView.axaml` does not include them; DiffView's own controls need no host key.

## DiffView tokens: ClaudeForge's palette, one step darker where a floor demanded it

`Themes/DiffView.Tokens.axaml` defines every `DiffView.*` brush for `Default` (Light) and `Dark`;
no Semi-variant override was needed — the pairs in `contrast-pairs.json` pass under all ten
targets, including the high-contrast pages (`SemiColorWindow`: Aquatic `#202020`, Desert
`#FFFAEF`, Dusk `#2D3236`, NightSky `#000000`). Two deviations from the plan's "ClaudeForge's
values": the modified marker is `#D96A00` rather than the pill's Orange 700 `#F57C00`, which is
2.8:1 on white, and Orange 800 (`#EF6C00`) still fell short on the gutter (2.80) and on Desert's
warm page (2.96) against the 3.0 floor for a change marker; and Dark uses lighter siblings of the
same hues (`#66BB6A`, `#EF5350`, `#FFA726`) because `#C62828` is 2.3:1 on the dark pane. The
status family carries ClaudeForge's measured status-bar values verbatim in both variants. Row
tints are translucent and scored composited over the pane background. The colour-blind sibling
uses Okabe–Ito blue / vermillion / reddish purple, the purple one step darker (`#B5588F`) than
`#CC79A7` for the same gutter floor. Pane background is `#FFFFFF` / `#1E1E1E`, independent of the
host page.

## Plan drift: the AvaloniaEdit gaps are six plus nine, and the hosts have gaps of their own

The plan's resolution test expected "exactly the six missing keys" under Semi without the
compat dictionary. The audit counts six for AvaloniaEdit's Fluent theme file
(`ContentControlThemeFontFamily`, `ControlContentThemeFontSize`, `SystemAccentColor`,
`SystemBaseLowColor`, `SystemChromeMediumColor`, `ToolTipBorderThemeThickness`) and nine for its
Simple theme file, three of the six and six of the nine static — they throw when the style
loads, which is why AvaloniaEdit's own theme cannot simply be added under Semi. The tests assert
those sets; with the compat dictionaries both are empty under all six variants.

Findings the report carries about others, left where they are: Fluent 12.1.2's control templates
reference `ScrollBarButtonBackgroundDisabled` and `ToggleSwitchFillOffDisabled`, which Fluent
never defines (the compat dictionary cannot invent them); ClaudeForge's views still reference
seven `SystemControl*` keys undefined under Semi, six of which the compat dictionary supplies
and one of which — `SystemAccentColorBrush` — no theme defines, reported to the ClaudeForge
session per the working rule rather than edited here.

## The Reference trait runs by default, and drift leaves a `.received` file

`ReferenceAuditTests` and `ThemeResolutionTests` carry `Category=Reference` for filtering but are
not excluded: the checkouts self-heal through each test project's `EnsureReferenceSources`
target, and CI fetches them first. When the committed report or a compat dictionary differs from
a fresh run, the test writes the fresh output beside it as `*.received.md` / `*.received.axaml`
(gitignored by the existing `*.received.*` rule) so the difference can be read, and names the two
commands that regenerate.

## theme-audit packs as 1.1.0, stamped by its own script

`scripts/pack-theme-audit.{cs,sh,ps1}` mirrors the diagnostics packer: the project sets no
package version (the AutoVersioning generator stamps assemblies, not packages), so the script
stamps `PackageVersion` — 1.1.0 now that the tool has `report` and `compat`, superseding the
1.0.0 that carried only `inventory`. The reviewed mappings ship inside the package
(`Mappings/*.json` beside the executable), so a configuration names them bare
(`"mapping": "FluentToSemi"`) or points at its own file.

## Core model: an empty side is one empty line, as the editor sees it

DiffPlex treats the empty string as zero lines; an editor's empty document has one line, and
invariant 1 (every line of each side in exactly one row) needs the model to agree with the
editor, not the engine. The builder therefore never hands DiffPlex an empty side: two empty
sides are one unchanged row; an empty side against <em>n</em> lines is one block of one deleted
line against <em>n</em> inserted lines, so the empty line pairs with the first line of the other
side as a modified row and the rest are inserted (or deleted) rows with padding opposite. The
plan's "empty left → all Inserted" holds for every right line but the first, and the tests say
so. `LineSplitter` is the model's line splitter — the same three terminators as DiffPlex's
`LineChunker` and AvaloniaEdit's `NewLineFinder`, which a test checks against `LineChunker` on
mixed text — and `TextProbe.LineCount` is terminators plus one. `LineEnding.None` was added for
a text with no terminator at all; the plan's four values had no name for a single line.

## Similarity gate: Dice over line multisets, gated by size, forceable

`SimilarityGate.Measure` is the Dice coefficient of the two sides' line multisets after the
options' normalisation (trim for `IgnoreWhitespace`, ordinal-ignore-case for `IgnoreCase`), one
pass and one dictionary — linear where Myers on unrelated inputs is not. Defaults:
`AlignmentSimilarityFloor` 0.1, `AlignmentSizeThreshold` 10,000 combined lines (below it the
gate never fires; Myers on small inputs is fast whatever the inputs), and `ForceAlignment` for
the banner's "Force". An unaligned document has one block covering every row with both full
line ranges, so invariant 4 holds there too.

## Large fixtures are generated from a seed, not committed

The plan lists 10k-line, 200k-line, unrelated and 1 MB single-line fixtures under `fixtures/`.
A 200k-line pair is megabytes of text that would sit in every clone; `Fixtures` in
`tests/DiffView.Core.Tests` generates each from a fixed seed with `System.Random`, whose
sequence is stable for a given seed within a .NET major version, so a measurement names its
seed and line count and reproduces. Only the small pair (`fixtures/small`, a class with a using
and a field added, a signature changed, a method removed) is committed; the demo can open it.
The mixed-line-ending and binary inputs are built in code where the terminators and NUL bytes
are explicit. Phase 10 reuses the generator.

## Core tests suppress xUnit1051

xunit's analyzer xUnit1051 asks that `TestContext.Current.CancellationToken` be passed to
every call that accepts a token. Core's build and search take an optional token by design and
the tests exercise the default deliberately, with two tests passing a cancelled token of their
own; the rule is disabled for `tests/DiffView.Core.Tests` in its project file with the reason.
The other analyzer rules stayed on and caught two real slips (`Assert.Single`, `Assert.Contains`).

## Search: non-backtracking first, timeout second, errors as results

`DiffSearch` compiles a regular expression with `RegexOptions.NonBacktracking` and falls back to
the backtracking engine with `FindOptions.MatchTimeout` (default one second) only when the
pattern uses a construct the linear engine refuses (backreferences, lookarounds). An invalid
pattern and a timeout come back as `FindResult.Error`; cancellation throws; an empty query is
`FindResult.Empty`. Whole-word literal search checks the neighbouring characters; whole-word
regex wraps the pattern in `\b(?:…)\b`, which both engines support. A pane text shorter than
the document (an editor snapshot a keystroke behind the rebuild) is tolerated, never thrown on.
`DiffOptions.Default` is declared after `DefaultWordSeparators` because static initialisers run
in textual order — the first cut had them reversed and the default separators were null.

## ClaudeForge pin at the merge of #37 and #38; diagnostics stays 1.0.1

Both pull requests merged into ClaudeForge's `main` (`99c2963` for #37, `93065ba` for #38), so
the pin in `reference/sources.json` moved from the branch head `f7980f2` to `93065ba`, the tip
that carries both. `git diff f7980f2 93065ba -- src/LayeredEditors.Avalonia.Diagnostics` is
empty: the merged diagnostics source is byte-for-byte what 1.0.1 was packed from, so the package
in the local feed and the version in `Directory.Packages.props` stay at 1.0.1 and the pack script
keeps its constant — a repack would produce the same content under a new timestamp. The audit
report was regenerated because the sibling checkout now carries ClaudeForge's own copies of the
compat dictionaries, which the consumer scan counts as keys it defines itself.

## The presenter's control themes travel with the control

`DiffPanePresenter` merges `Themes/DiffPanePresenter.axaml`, compiled as the
`DiffPanePresenterTheme` dictionary class — its own control theme and the `TextArea` theme it
applies by key — into its own `Resources` in its constructor. The first draft merged a runtime
`ResourceInclude` by URI, and the trim-check refused it with IL2026: the include's loader
resolves the resource by reflection. An `x:Class` dictionary is resolved by the XAML compiler at
build time and trims clean, so the fix is the class, not a suppression. The host's
`DiffView.axaml` include supplies the `DiffView.*` tokens those themes bind to, and
`DiffBrushes` carries a hard fallback per token. A host that forgets the include therefore gets
a structurally complete pane in the fallback palette rather than the invisible control the
theme audit exists to prevent; AvaloniaEdit's `Base.xaml` is not needed under Semi, Fluent or
Simple, because neither template references a host theme key. The cost: a host restyles the
presenter by setting `Theme` on the instance or deriving from the shipped theme
(`DiffViewResources.PresenterThemeUri`), not by an application-level `{x:Type}` theme, since
the control's own resources are consulted first. The two templates are AvaloniaEdit's
`TextEditor.xaml` and `TextArea.xaml` with the watermark and the theme-keyed selection brush
removed, attributed in `THIRD-PARTY-NOTICES.md`.

## The panes' font is a token, and the tests override it

The plan's monospace stack is the value of `DiffView.MonospaceFontFamily`, defined in
`DiffView.axaml` beside the merged palette rather than inside the two token dictionaries, so
the test that holds both palettes to the same key set still holds. `HeadlessTestApp` overrides
the key with the bundled DejaVu Sans Mono at application level, where a resource beats the
include's, and that is what keeps the presenter and demo snapshots machine-independent. A host
picks its editor font the same way.

## Priming runs on Loaded first, then on LayoutUpdated

The presenter primes at once when it is loaded and its text view is measured, and otherwise
leaves the prime pending. The first draft waited for `LayoutUpdated` only, and its tests
passed — because every padded line of the small fixture was inside a 320 px viewport, where the
measure pass builds the line with its padding anyway. `Loaded` is dispatched after the first
layout pass and after that pass's `LayoutUpdated`, so a prime requested before the control was
in the tree never ran; a test with a 200 px viewport, which keeps one padded line below it,
failed one row short and is now the regression guard. `OnLoaded` runs the pending prime;
`OnLayoutUpdated` runs a pending prime that arrived while the tree was already loaded but
unmeasured, and re-primes when the default line height moved (a font change rebases only the
lines still at the old default height, as the spike found). A re-prime covers the union of the
old and new padded sets, because a line that lost its padding keeps its stale height until it
is rebuilt.

## Two AvaloniaEdit facts the presenter's constructor had to learn

`TextEditor.OnIsReadOnlyChanged` applies the flag to the text area only when the property
changes, so overriding the default value would leave the text area writable; the presenter sets
`IsReadOnly = true` as a local value in its constructor instead. `TextEditor.OnApplyTemplate`
installs the search panel, so it is null in the constructor — the first draft dereferenced it
there — and `SearchPanel.Uninstall()` lives in the presenter's own `OnApplyTemplate`, after
the base call, where it runs on every template application.

## Metadata for a document that is not the model's

The plan asks that "with metadata for a shorter document, every line renders as `Unchanged` and
nothing throws". `PaneMetadata` implements the per-line reading: a line the model knows keeps
its kind and padding, a line beyond the model's count is `Unchanged` with no padding, and the
trailing padding belongs to the document's last line only while the document and the model
agree on the line count — otherwise it would sit on the wrong line. Between a keystroke and
the next build this is what the editing plan needs: known lines stay tinted, nothing flashes,
nothing throws. The test covers both a longer and a shorter document than the model's.

## Where SourceGit's approach did not carry over

The plan characterises SourceGit as padding with real lines in a padded document built from a
git hunk; nothing of that pipeline ports, because the presenter renders padding over the source
document. What carried over is the layering: a background renderer per row kind on
`KnownLayer.Background`, own selection and caret renderers, custom margins on
`TextArea.LeftMargins`. Avalonia 12 specifics met on the way: `ImmutablePen` takes an
`IImmutableBrush`, so the hatch pen is a `Pen` over the token brush; `GetVisualRoot` is not on
this API, and `IsLoaded` plus the text view's `IsMeasureValid` is the right question anyway;
margin text goes through `FormattedText` directly, since AvaloniaEdit's `TextFormatterFactory`
is internal.

## The caret blinks on the presenter's timer; tests turn it off

`DiffCaretRenderer` blinks at AvaloniaEdit's 500 ms cadence on a `DispatcherTimer` the
presenter owns, restarted on every caret move, stopped on focus loss and on detach.
`IsCaretBlinkEnabled` turns blinking off; `PresenterHost` sets it off so a pixel assertion
never races the timer. AvaloniaEdit's own caret layer keeps running with a transparent brush.

## Gutter tooltips wait for Phase 7

The Phase 4 type table mentions a tooltip on the line-number margin and on the change markers;
Phase 7's own list owns "Tooltips on line numbers and markers", and their text belongs behind
`DiffViewStrings`, which Phase 5 wires through every user-visible string. The margins ship
without tooltips now, with automation names (`DiffViewStrings.LineNumbersMarginName`,
`ChangeMarkersMarginName`) so a screen reader can name the gutters; the accessibility guard
counts `DiffPanePresenter` and `TextEditor` as interactive from this phase on.

## The Phase 1 spike stays in the test project

The presenter's padding types are the spike's, lifted into `src/DiffView.Avalonia/Padding`.
The spike itself — `tests/DiffView.Avalonia.Tests/Spike` — stays: it proves the mechanism
against two plain `TextEditor`s with no presenter in the way, which is the regression canary
wanted when AvaloniaEdit or Avalonia is bumped, and it is the record Phase 1's verification
table cites.

## The composite takes a logger factory, not a logger

The plan's public surface names `Logger (ILogger?)`. The library logs under four categories —
`DiffViewLogCategories.Build`, `Render`, `Find`, `Theme` — and one `ILogger` carries one
category, so `SideBySideDiffView.LoggerFactory` (`ILoggerFactory?`) creates the category loggers
and hands the render one to the panes, whose own `Logger` stays as it was in Phase 4. Every log
line is formatted in `DiffViewLog`, the one place the never-log-document-text rule is enforced:
lines carry counts, codes, line numbers, lengths, paths and timings. The sentinel test runs the
build, the render and a forced fault; the find leg of the plan's test waits for Phase 8, where
find arrives.

## The status controller runs on `TimeProvider`, and only its typed helpers emit

`StatusController` is ClaudeForge's lifecycle — success clears after six seconds, warning after
ten, failure sticks until dismissed, active and state stick until replaced, a new message
cancels the pending clear — rewritten as a plain class with a `Changed` event rather than an
MVVM-toolkit observable, and moved from `Task.Delay` with a test override onto
`TimeProvider.CreateTimer`, so a hand-advanced clock in the tests fires the clear
deterministically. `Set` is private; `SetActive`, `SetSuccess`, `SetWarning`, `SetFailure` and
`SetState` are the only way to emit, which is what keeps a failure from rendering as quiet
text. Timer callbacks are marshalled to the UI thread. The composite creates its controller on
first use so a `TimeProvider` set right after construction is the one it runs on.

## Dark status foregrounds brightened one step for 7:1 on the host page

The plan holds the status pills to 4.5:1 on their fill and 7:1 on the page. ClaudeForge's Dark
foregrounds cleared the fills but sat between 5.7:1 and 6.9:1 on the two lightest dark pages
the audit knows — Semi Dusk's `#2D3236` and Simple's `#282828` — so Dark now carries
`#6ADB88`, `#F7B85A`, `#FFAEAE` and `#8FC8F7` for success, warning, failure and active, each
still above 4.5:1 on its fill and above 7:1 on every page under all ten targets; the Light
values are ClaudeForge's verbatim. The four page pairs live in `contrast-pairs.json` at floor
7.0, so the audit keeps holding them.

## A rebuild keeps the model on an option change and drops it on a source change

Changing an option rebuilds over the same documents, so the previous model stays on screen,
marked stale in the strip, until the new one lands — the plan's "previous result stays on
screen". Assigning a source replaces that side's `TextDocument`, and the previous model
described the previous text, so it is cleared at once: the panes show plain text until the
build lands rather than the old kinds over the new lines. A rebuild never replaces a
`TextDocument`; the test holds caret, selection, scroll offset and the undo stack across one.

## Latest wins by generation; cancellation is honoured between stages

Each build increments a generation and cancels the previous token; the builder runs on the
thread pool over text captured on the UI thread, and the outcome is applied on the UI thread
only when its generation is still the latest — an older build that lands late is discarded
with a `Debug` line. Cancellation and supersession are `Debug`; the Myers run itself is not
interruptible, which is why the similarity gate runs first. Progress shows after
`SlowBuildThreshold` (100 ms) on a `TimeProvider` timer, so a fast build never flashes it.

**Corrected 2026-12-15 — the latest generation is not enough.** A cancel that starts no build leaves the
cancelled one the latest, and its outcome was applied when it ended all the same. The token is asked as the
outcome lands now, beside the generation: *A cancelled build changes nothing, and a landed one is in flight no
longer*.

## A render fault is raised after the render pass that caught it

A decorator's throw is caught inside `TextView.Render`, and a listener that changes a
pseudo-class or a property there trips Avalonia's "visual was invalidated during the render
pass". `DiffPanePresenter.ReportFault` records and logs the fault at once and posts the
`RenderFault` event to the dispatcher, so the composite's state change and the strip's failure
pill land after the pass. A test reading the event runs the dispatcher once after the frame.

## Horizontal scrollbars are equalised by need; the left vertical bar is hidden

`Auto` would show a horizontal bar in one pane only, and a bar takes height from its viewport,
so the composite sets both panes to `Visible` when either extent overflows its viewport and to
`Hidden` otherwise, on every extent or viewport change. The left pane's vertical bar is hidden
and the right one reflects both, since the primed extents are equal. `Hidden` still scrolls
through the keyboard and the wheel; `Disabled` would switch AvaloniaEdit to word wrap.

## The demo loads on `Opened`, and the smoke snapshot zeroes the build time

A rendered frame carries no machine-specific text, and the strip shows the build time. The test
host wraps the real builder to zero `DiffDiagnostics.BuildTime`, and the demo's window loads
its sides on `Opened` rather than in its constructor so the smoke test can install the same
wrapper between construction and the first build; the demo grants the test project
`InternalsVisibleTo` for that one seam. The demo's colour-blind toggle merges the compiled
`DiffViewColorBlindPalette` class, for the same trim reason as the presenter theme.

## Pointer scrolling in the test: the thumb when the theme exposes one, otherwise the wheel

The plan's "dragging the gutter" test drives the right pane's vertical scrollbar with headless
pointer input. Semi's scrollbar may not expose a hit-testable thumb until hovered, so the test
drags the thumb when it finds one with a size and otherwise scrolls with the wheel; either way
it asserts that both offsets moved together and every shared row sits at the same
document-relative top. The first visual line's top is not the comparison: a padding block
straddling the viewport edge starts above it on one side only.

## Word-level pieces are looked up through the live documents, one lookup per build

`WordDiffCache` computes a row's pieces from two line texts and the model holds no text, so
`WordDiffLookup` sits between: given a row it finds the line on each side, reads it from that
side's `TextDocument` and asks the cache, which computes on the first request and keeps the
answer keyed by the model's version. The composite creates one lookup per build result, bound
to the options that build ran under, and hands it to both presenters; a host of two bare
presenters can build one over its own documents. The lookup is bounds-checked like
`PaneMetadata`: a row that is not modified, or whose line lies beyond its document between a
keystroke and the next build, gets no pieces and nothing throws. It runs on the UI thread,
like the documents it reads; the plan's "computed on the UI thread on demand from the visible
rows" is what the renderer's first frame of a row does.

## Word rectangles are the full row, through the visual line's column mapping

The rectangle for a piece runs from the piece's start column to its end column as the visual
line maps them — `VisualLine.GetVisualColumn` accounts for the padding element and for tabs —
and spans the full row height, the same band as the row tint it sits on, so the two read as
one highlight. Ranges are clamped to the line's current length. The renderer records every
rectangle it draws, which is how the test checks the geometry against the pieces and the visual
line rather than against pixels alone.

## The long-line tooltip lives on the marker margin, following the pointer

A modified row whose line exceeds `MaxWordDiffLineLength` gets no pieces; the change-marker
margin's tooltip, resolved per line under the pointer, says so with the limit. The margin sets
its tooltip as the pointer moves and clears it when the pointer leaves; the block-summary
tooltips of Phase 7 will use the same hook. The one-megabyte single-line fixture is generated
in the test rather than committed, and the test records how long its build, priming and first
frame took.

## Row geometry is uniform once primed, and navigation and the overview rely on it

After priming every row is exactly one line height tall on both sides, so a row's document
top is its index times the line height. The current-block border, the centring scroll of
`CurrentChangeIndex`, the connector polygons and the minimap's viewport all compute from that
product rather than asking the height tree, which keeps them cheap and identical on both
sides; the presenter's priming invariant (union of padded sets, re-prime on a font change) is
what makes the product true. A connector's left extent is the block's first
`ModifiedCount + DeletedCount` rows and its right extent the first `ModifiedCount + InsertedCount`,
because the row builder pairs modified rows first and then lays a side's own rows — a band
where both sides have lines, a wedge where one has none.

## The current change is state on the composite, cleared by every new model

`CurrentChangeIndex` clamps to the blocks, scrolls both panes so the block is centred, and
pushes the block to the presenters (border), the gutter (outline) and the minimap (edge mark);
a new model resets it to none, because its blocks are new. Next at the last block and
previous at the first stay where they are and say so through the status lane as a warning,
which clears itself; with no changes at all every command says that instead. The default key
bindings live in the composite's `KeyBindings` — F7, Shift+F7, F6 — where a host clears or
replaces them; Avalonia tries an ancestor's bindings before raising the key event, so they
fire while a pane has focus.

## The minimap buckets rows into pixel rows and jumps to the first changed row of a bucket

One bucket per pixel row of the control's height; a bucket's kind is the strongest of its
rows, deleted over inserted over modified, computed once per document and height. A click
jumps to the bucket's first changed row, or its first row when nothing in it changed, and the
composite centres that row; the viewport rectangle follows the panes' offset through the
composite's overview update on every scroll and layout. The 200k-line test builds its fixture
from a generator rather than a committed file, as the Core tests do.

## The gutter resizes the panes through a split ratio applied to two grids

The headers and the panes are two grids with the same star columns, and `SplitRatio` sets
both, so the headers stay over their panes when the gutter is dragged. A drag on empty gutter
space reports horizontal deltas; a press on a polygon selects its block instead. The gutter
tests its polygons by point-in-convex-quad, which the wedge shapes are.

## Tooltips are resolved per line under the pointer, in the margin base class

Both gutters resolve a tooltip for the line under the pointer as it moves and clear it as it
leaves; the base margin owns that mechanism and each margin supplies its text. Line numbers
name the counterpart line on the other side or say there is none; markers name the change
block with its counts and, on a long line, why it has no word highlights; the connector
gutter and the minimap carry the same block and row texts. The tooltips are on the model's
metadata (`PaneMetadata.OtherLine`, `PaneMetadata.BlockAt`), bounds-checked like everything
else the presenter reads from it.

## The find bar is chrome; the search state lives on the composite

`DiffFindBar` holds a query, four toggles, a scope and three pieces of text, and it runs
nothing. It raises `QueryChanged` and `OptionsChanged` from `OnPropertyChanged`, not from its
click handlers, so a host — or a test — can drive it by setting properties and get the same
behaviour a click gives. The composite pushes its own state back into the bar inside a
`_syncingFindBar` guard and ignores the events that come back, which is the same shape the
status strip uses for its dismiss control.

The three scope buttons are one segmented control made of `ToggleButton`s whose checked state
the bar owns: clicking the one already checked would otherwise uncheck it and leave no scope
selected, so the handler sets `Scope` from the sender and re-applies the checked states.

## A fresh result has no current match

`ApplyFindResult` leaves `CurrentFindMatchIndex` at -1 and highlights every match. Only
`FindNext`, `FindPrevious` and the property setter make a match current, and only that reveals
it — selects it in its pane, focuses that pane and centres its row in both. The reason is
focus: the search re-runs on every keystroke, and a current match that revealed itself would
pull focus out of the query box before the next character arrived. It also means the first F3
or Enter lands on match 1 rather than skipping it.

The walk wraps at either end, unlike change navigation, which stops and says so. A find bar
that stopped at the last match would cost a second key to start over, and the matches are in
row order, so the wrap is the only backwards jump on screen.

## The search worker reads a snapshot and a copy of the line table

`DocumentPaneText.Capture` runs on the UI thread: it takes `TextDocument.CreateSnapshot()` —
immutable and free to read from any thread — and copies each line's offset and length into two
arrays, because `TextDocument.Lines` is owner-thread only. The worker then answers
`IPaneText.GetLine` out of the snapshot. A test holds a document open in `RunUpdate()` while a
gated search completes; capturing on the worker instead makes it throw from
`TextDocument.VerifyAccess`, which is how that test was proven able to fail.

Searches run inline at or below `FindWorkerRowThreshold` (2,000 rows) and on `Task.Run` above
it, debounced by `FindDebounce` (150 ms) on the composite's `TimeProvider`, latest-wins by
generation exactly as builds are.

## Escape and F3 are the composite's key bindings, gated on the bar being open

`CloseFindCommand`, `FindNextCommand` and `FindPreviousCommand` all report `CanExecute` false
while the bar is closed. Avalonia marks a key handled only when a binding actually executes, so
Escape with the bar closed still reaches whatever else the host wants it for. Enter and
Shift+Enter are not bindings at all: they are handled in `DiffFindBar.OnKeyDown`, so they walk
the matches only while the bar has focus and an editable pane keeps its own Enter.

## The find bar's row is `Auto` and the bar collapses

The composite's template grew a third `Auto` row between the banner and the panes. A closed bar
is `IsVisible="False"`, so the row measures zero and the layout is byte-identical to Phase 7's —
which is why every snapshot from earlier phases still matches without being re-approved.

## Focus waits for the layout pass

A control that has only just become visible has not been measured, and an unmeasured control
cannot take focus: `DiffFindBar.FocusQuery` returns whether the box took it, and `OpenFind`
retries once through the dispatcher at `DispatcherPriority.Input`, below the layout pass. The
first headless run of the Ctrl+F test caught this — and, through it, that a composite whose key
bindings never see a key press is a composite with nothing focused inside it.

## `TextBox.Watermark` is obsolete in Avalonia 12

It is `PlaceholderText` now, and the obsoletion is an error under `-warnaserror` from the XAML
compiler (`AVLN5001`), not a warning at the C# layer. The find bar's property is
`QueryPlaceholder` to match.

## The query is never logged, only its length

`DiffViewLog.FindStarted` records the query's length and the options; `FindCompleted` records
counts, timings and truncation; `FindFailed` records that the query would not compile or timed
out, and never the engine's own message, which quotes the pattern. Ctrl+F pre-fills the query
from the pane's selection, so the query is document text as often as not, and the sentinel test
now searches for the sentinel to prove it does not reach the log.

## Syntax highlighting is an installation per pane, and a grammar registry per pane with it

`SyntaxHighlighting` wraps `AvaloniaEdit.TextMate` for one `DiffPanePresenter`: a
`TextMateSharp.Grammars.RegistryOptions`, the `TextMate.Installation` over the editor, and the
theme. Both are per pane rather than shared. The installation has to be, because it owns a
`TextMateColoringTransformer` on that text view; the registry does not have to be, and sharing one
would save reading the grammar index twice — but TextMateSharp tokenizes on its own thread and
reaches back into the registry for embedded grammars, and two panes tokenizing at once would be
two threads in one registry for no measurable gain. The registry is built lazily, on the first
file name that has an extension, so a pane comparing two strings never pays for it at all.

The installation colours **foregrounds**: it adds a line transformer, and it never touches the
editor's background. That is what lets the diff layers keep working unchanged — the row fills and
word pieces below the text, the match highlights and selection above it — and it is asserted as
pixels in `SyntaxSnapshotTests.Syntax_colour_and_the_inserted_fill_compose_on_the_same_row`, which
requires both the inserted row's fill and more than one token colour inside the same row.

## The grammar comes from the file name; an extension no grammar claims is a result, not a failure

`DiffPanePresenter.SyntaxFileName` takes a name or a path — the composite assigns
`PaneSource.Path`, falling back to `PaneSource.Title` — and `SyntaxHighlighting.GrammarFor` maps
its extension through `RegistryOptions.GetLanguageByExtension`. No name, no extension, or an
extension no grammar claims leaves the pane plain text, logs one `Debug` line, and installs
nothing at all: no transformer, no tokenizer thread, no cost. The bundled `.txt` fixture is
exactly that case, which is why every snapshot from Phases 4 through 8 still matches unchanged.

`Language.Id` (`csharp`, `json`) is what a message names; the scope name (`source.cs`) is what the
registry loads by. Both are carried on `SyntaxGrammar`.

## A grammar that will not install degrades the control and stays off until its inputs change

The install is a fault boundary like every other decorator: `DiffPanePresenter.DisableSyntax`
removes the installation, leaves plain text, and reports one `RenderFaultEventArgs` whose
`Subject` is the language, so the message names the grammar
(`RenderFault.OnSubject` — "{0} failed for {1} and was disabled: {2}"). What is *not* like the
other decorators is the retry: `ResetFaults` re-enables a renderer on every new model, but a
rebuild is not what would fix a grammar, so a failed install is retried only when
`SyntaxFileName` or `UseSyntaxHighlighting` changes — the install's own inputs. Repeating it per
build would flip the control between `Ready` and `Degraded` on every option change.

That outliving is why `DiffPanePresenter.SyntaxFault` is separate from `Faults`, and why
`SideBySideDiffView.ApplyResult` reads `PaneFault()` *before* it applies the model: a grammar
installs at source-assignment time, which is inside `Building`, where `OnPaneRenderFault` will not
change the state — and the `Ready` that follows the build would otherwise bury it. The first
version of the test caught exactly that, twice: once because the fault landed during `Building`,
and again because the second source's `RequestBuild` cleared the first side's faults.

TextMateSharp also raises on its own thread, after the install: the `exceptionHandler` given to
`InstallTextMate` posts to the UI thread and lands in the same `DisableSyntax`, which reports the
first fault and ignores the stream that follows it.

## The syntax theme follows the variant, and only the variant

`ThemeName.DarkPlus` under `ThemeVariant.Dark`, `ThemeName.LightPlus` otherwise, re-applied from
`ActualThemeVariantChanged` beside the palette refresh. The colour-blind palette is a `DiffView.*`
matter — the row fills — and does not reach the grammar's colours; a reader who needs different
token colours wants a different TextMate theme, which is a `RegistryOptions.LoadTheme` away if it
is ever asked for. The test asserts the *first token's* colour changes with the variant, not the
line's whole colour set: the set also holds the pane's own foreground, which the palette moves,
and an earlier version of the test passed for that reason under a mutation that pinned the syntax
theme to Light+.

## TextMateSharp trims clean, and the demo publishes at 57 MB

The Phase 9 trim-check needed no wiring at all: `dotnet publish -c Release -r linux-x64
--self-contained true` with `TrimMode=link` produced **0 IL warnings** with TextMateSharp,
TextMateSharp.Grammars and Onigwrap on board, and no `_ILLinkSuppressions` or
`TrimmerRootAssembly` entry. The grammars are embedded resources and the parser is hand-written —
no reflection, no `System.Text.Json` — which is why. The published output grew from 51 MB to
57 MB, most of it the grammar and theme resources; `libonigwrap.so` travels with it.

The trimmed binary was then run against two real `.cs` files, and its log carries
`Syntax highlighting on the "Left" pane: csharp` for both sides with no fault and a plain
`Ready` — the grammars resolve from the trimmed assembly at runtime, not only in the test host.

## The view options are the editor's own, pushed down from the composite

`ShowWhitespace`, `ShowLineEndings` and `TabWidth` exist on both `DiffPanePresenter` and
`SideBySideDiffView`; the composite's are pushed onto both panes, and each pane writes them onto
its `TextEditorOptions` — `ShowWhitespace` covering `ShowSpaces` **and** `ShowTabs`, because a
reader who wants to see one wants to see the other, and `TabWidth` mapping to `IndentationSize`,
coerced to at least 1 rather than throwing at a caller who computed a zero.

`DiffPanePresenter.ApplyDisplayOptions` also runs when `Options` itself changes, so a host that
replaces the whole options object does not silently lose them.

None of the three re-primes. A glyph is drawn inside the row it belongs to and a tab moves text
sideways: the row heights, and with them the padded heights the two extents are built from, do
not move. The tab-width test asserts exactly that — the first text column moves right, the
default line height does not move, and the extents stay equal.

## The pane font is named by the composite, never inherited into it

`PaneFontSize` (`double.NaN` by default) and `PaneFontFamily` (`null` by default) mean "leave the
panes' own theme in charge", and `ApplyPaneFont` *clears* the local value rather than writing a
default over it. The obvious alternative — let `FontSize` inherit from the composite into the
panes — does not work: `DiffPanePresenter`'s control theme sets `FontSize` and `FontFamily`, and a
`ControlTheme` setter beats an inherited value, so the inheritance would be silently ignored until
some ancestor changed its font, at which point every pane would jump to it. An explicit property
that a host sets on purpose is the honest version of the same feature.

A size change re-primes through the Phase 4 path — `PaddingHeightPrimer.LineHeightChanged` sees
the moved default line height on the next `LayoutUpdated` — which is what the plan's done-when
test asserts: after `PaneFontSize = 22` the rows are taller, the document is taller, and the two
extents are still equal.

## The focus accent is an overlay, so taking focus moves nothing

Which pane has focus was visible only as a caret, and a caret can be scrolled out of sight. The
focused pane's header now carries a 2 px accent along its bottom edge, in a new
`DiffView.FocusAccentBrush` (the same blues as the current-block border, 5.22:1 light and 6.45:1
dark against the header background, against a 3.0 floor for non-text UI).

It is a `Grid` overlay with `IsVisible="False"`, not a border thickness: a collapsed overlay
measures nothing, so an unfocused header lays out exactly as it did before this phase and no row,
gutter or connector moves when focus arrives. That is also why no snapshot from Phases 4 through 9
had to be re-approved for it.

`SideBySideDiffView.UpdateCaret` is where it is set, because that is the one place that already
runs on every focus change, and `UpdateHeader` sets it again when the headers are rebuilt.

## Avalonia 12 renamed the clipboard's read

`IClipboard.GetTextAsync` is `TryGetTextAsync` in Avalonia 12; `SetTextAsync` is unchanged. The
headless platform implements both, so the per-pane copy test reads back what the pane put there
rather than asserting on `CanCopy` alone.

## No DiffPlex vendoring: the Myers run is inside the budget

The plan left open whether to vendor DiffPlex's `Differ` with a cancellation check if a realistic
large pair ran too long. It does not: the 200,000-line pair (204,001 rows, 4,000 blocks) builds in
**297 ms** on this machine in Debug, on a worker, with the control showing its previous result
marked stale meanwhile. The build is already cancellable between stages, and a cancelled build's
result is discarded by generation. Vendoring would buy cancellation *within* one Myers run for a
cost that nothing in the measurements justifies, so it is not done; the numbers are in
`PROGRESS.md` and the decision is revisited only if a real pair misses the budget.

## The unified view composes its own document, and that one *is* replaced by a build

Every other document in this library is a source: the pane's editor holds the side's own text,
padding is rendered rather than inserted, and a rebuild swaps the model without touching the
`TextDocument` (`AGENTS.md` §1). The unified view cannot work that way — half its lines belong to
one file and half to the other — so `InlineDiffView` composes `PaneDocument` from
`InlineDocument.Lines`, taking each line's text from the side it names, and rewrites it whenever
the model changes.

Three consequences, all deliberate:

- The pane is **read-only, full stop**. There is no `LeftReadOnly`/`RightReadOnly` pair, because
  there is no edit that could mean the same thing for both files.
- The text is rewritten through `TextDocument.Text` on the one instance rather than by handing
  the pane a new document, so a rebuild that leaves the text where it was keeps the caret and the
  scroll offset; the undo stack is dropped straight after (`UndoStack.ClearAll`), a composed
  document having no edit history worth keeping.
- The two source documents are still built and kept — `LeftDocument`, `RightDocument` — because
  the word diff reads a row's two lines from them and the search runs over snapshots of them.
  They are simply never displayed.

There is no padding anywhere in the unified reading: every line it shows is a real line of its own
document, so `PaneMetadata.PaddedLineNumbers` yields nothing, the primer does no work, and the row
geometry is the editor's own uniform line height.

## A modified pair keeps its kind on both halves, so the word diff survives

A unified diff prints a modified row as a removal followed by an addition, which invites giving
the two halves the `Deleted` and `Inserted` kinds. `InlineDocument.Build` does not: both halves
carry **`Modified`**, and only a row that is a pure deletion or insertion gets `Deleted` or
`Inserted`. The reason is the word diff — `DiffLineBackgroundRenderer` computes pieces only for a
modified row — so kinds-by-appearance would have silently dropped word-level highlighting from
exactly the rows that have it. The two halves share the row, which is what
`WordDiffLookup.PiecesFor` is keyed by; the renderer picks the side's pieces with
`PaneMetadata.SideOf(lineNumber)`, which is the pane's own `Side` everywhere else and the line's
own side here. The change-marker gutter then reads `~` on both halves of a pair, which is the same
vocabulary the side-by-side view uses.

## The unified gutter is two columns, and a context line fills both

`DiffLineNumberMargin` draws the document's own line numbers for a side's pane — the document
*is* that side — and two columns for a unified pane: the left file's number and the right file's.
A removed line fills the left column only, an added line the right, and a **context line fills
both**, which is what makes the gutter readable as a diff and what `diff -u` consumers expect. The
unified document's own numbering names no line of either file and is never drawn; the same rule
puts the *source* line in the status strip's caret lane (`InlineDiffView.UpdateCaret`). Each
column is measured against its own side's line count, not the unified document's, which is the
sum of both.

## Find searches the two sides and drops what the unified view does not show

The unified view runs the same `DiffSearch` over the same two `IPaneText` snapshots as the
side-by-side view — one engine, one set of options, one truncation cap — and then maps each match
through `InlineDocument.LineOf`. A match whose line is not displayed is dropped, which happens for
exactly one case: the **right line of a context row**, whose text the left line already carries on
screen. So the two views find the same matches on the lines a user can see, and over
`ChangedRowsOnly` the counts are identical, no context row being searched at all.

The mapped matches are re-sorted by unified line and column: the engine walks the model's rows,
left before right *within* a row, while the unified view prints a block's removals before its
additions. `SearchMatchRenderer` binary-searches the pane's matches by line, so the order is a
requirement, not a nicety.

The find scope collapses with the panes: `InlineDiffView.FindOptions` coerces `Scope` to
`FindScope.Both` however it is assigned, and `DiffFindBar.ShowScope` hides the L / R / Both group
(separator included). A scope of one side would hide matches that are on screen.

## The unified view drops the minimap, the connector gutter and F6

Both overviews are two-sided by construction: `ChangeConnectorGutter` draws the wedge between two
panes' rows, and `DiffMinimap` addresses the model's rows, which are not the unified view's rows.
Neither is in the plan's list of what Phase 11 reuses, and neither is in the template. F6 goes
with them — there is no other pane to switch to — so `InlineDiffView` binds six keys where the
side-by-side view binds seven. What the block navigation does keep is the current-block border,
whose extent comes from `PaneMetadata.DisplayRowsOf`: the model's rows for a side, the block's own
unified lines for the unified view, where a modified pair takes two of them.

## A log line names the unified pane, which is neither side

`DiffPanePresenter.Side` is meaningless while `IsUnified`, so the three log calls that name a pane
take a `DiffSide?` and the presenter passes `LogSide` — `null` when unified, which
`DiffViewLog.Pane` renders as `unified`. Naming it "Left" would have been a lie in the one place a
reader goes to find out what failed. `Side` itself is left alone: it is a public property with a
default, and the unified pane simply does not use it.

## The ClaudeForge integration is deferred; in-pane editing comes first

Plan 00001 promised the control back to ClaudeForge "once it is ready to host the Save Changes
dialog's old/new rows". Plan 00002 was drafted against that promise and **rejected on its own
review** before any code was written. Both the draft and the review are kept under `plans/`.

The premise did not survive contact with the dialog. Those old/new columns are a property table,
not file text, and `ClaudeForge.Sdk.Diagnostics.JsonDiff` already recurses into nested objects and
computes a multi-set delta over arrays — deliberately, so that "a single hook removal" does not
emit a whole container. Its own summary is "surfaces just the leaf changes". By the time a
`PropertyDiff` reaches the dialog the blob has already been decomposed, so a `Modified` entry
holds two *leaves*: realistically two long single-line strings. A line-based diff of two
single-line strings renders one removed line and one added line, which is what the dialog already
prints as `~ key: old → new`. The unit of the control is the line; the unit of the data is the
character.

The cost was also larger than it looked. `DiffView.Avalonia` references `AvaloniaEdit.TextMate`
unconditionally — there is no syntax-free variant — so a consumer inherits 6.7 MB of
`TextMateSharp.Grammars` and a native `libonigwrap.so` per RID whether or not it colours anything.
Beyond that, every integration pays the same fixed toll: a solution-wide Avalonia bump across
three pin sets (12.1.0 application, 12.1.1 headless), a dependabot-managed group and a
pre-existing NU1605 pin; `nuget.config` wiring ClaudeForge has never had; new strings in nine
`.resx` files with real translations; four CI gates; and a rebase against the 83-commit
`feat/agentforge-opencodeforge`, which moves the target files into a product-neutral assembly.

Backup/Restore was checked as a retarget, since a genuine two-file diff would justify all of that.
It does not exist: `BackupRestoreView` is a configuration page, and the "restore preview" is the
same property table under `SaveDialogMode.Restore`. Retargeting means designing a new ClaudeForge
feature, not consuming an existing surface.

So integration waits, and gets cheaper by waiting — once the in-flight branch lands, the rebase
risk is gone. Editing is brought forward instead: it pays none of that toll, it is what plan
00001's nine editing-readiness choices were bought for, and it stresses the API in the way a
read-only consumer never would. The one piece salvaged and sent back on its own merits is the
correction of ClaudeForge's stale "AvaloniaEdit is incompatible with Semi.Avalonia" note, which
the compat dictionaries of PR #38 had already made false.

**The deferral condition is not met yet, 2026-09-10.** ClaudeForge's `origin/main` now carries a
`src/ClaudeForge.Avalonia` assembly, which reads from outside like the product-neutral split this
waits on. It is not: Brian is driving that work, and what is on `main` is part of it in progress
rather than the finished split. The rebase risk this deferral exists to avoid is therefore still
there, and the assembly's existence is **not** the signal to re-scope — that call is Brian's when
the split is done.

## A re-diff builds from the document; a source assignment builds from the source

`RequestBuild` composes its two sides through `EffectiveSource`, which returns the assigned
`PaneSource` until the user has edited that side and the document's own text afterwards. The
encoding, the path and the title always come from the source, because they are what a save writes
back with and typing does not change them. The text is read on the UI thread, like every other
text the worker sees.

That split is what lets one pipeline serve both. A source assignment replaces the `TextDocument`
and rebuilds with `keepModel: false`; an edit keeps the document and rebuilds with
`keepModel: true`, so the previous model stays on screen — misaligned by whatever the edit changed
— until the new one lands. Nothing else in the build path needed to know which case it was in.

Two defects surfaced while the phase's last test was being written, and both are worth stating
because neither was obvious:

**A source assignment must cancel a pending re-diff.** An edit arms a debounce timer against the
document it edited. If a new source arrives inside that window, the timer survives its document
and fires a rebuild that the assignment's own build has already superseded. `OnSourceChanged`
disposes the timer before it replaces anything.

**Re-assigning an equal source does nothing, so reverting needs its own verb.** `PaneSource` is a
record, so a source equal to the one already assigned raises no property change, `OnSourceChanged`
never runs, and an edited pane keeps both its edits and its edited flag. Restoring a pane to its
source is therefore a real operation rather than a re-assignment, and it belongs with the dirty
state and save work rather than here.

## Live re-diff is a property, not an assumption

`LiveReDiff` defaults to true and `ReDiffDelay` to 300 ms, but the control does not assume either
is affordable. Clearing `LiveReDiff` leaves the model exactly as it was until `ReDiffNow()` is
called. Priming the 200,000-line pair took 1,243 ms to be up, and a rebuild re-primes, so a pair
exists for which rebuilding on a debounce costs more than it is worth. Phase 6 measures where that
line falls; until it does, the escape hatch is deliberately part of the public surface rather than
something to be retrofitted once the measurement is in.

## The encoding carries the byte-order mark, so nothing else has to

`PaneWriter` writes `encoding.GetPreamble()` and then `encoding.GetBytes(text)`, and that is the
whole of the mark's handling. No flag records whether the file had one, because the encoding
already does: `PaneSource.FromBytes` hands back `Encoding.UTF8` — whose preamble is three bytes —
for a file whose preamble said so, and a `UTF8Encoding` constructed with
`encoderShouldEmitUTF8Identifier: false` for one that had none, whose preamble is empty. The same
holds for every UTF-16 and UTF-32 encoding a preamble selects. A separate `HadBom` would have been
a second source of truth for a question already answered.

A source built from a string has no encoding at all, and writes UTF-8 without a mark.

## Normalising line endings, except when there is nothing to normalise to

A save rewrites the text's terminators as `TextInfo.LineEnding`, because the editor works in its
own convention and a CRLF file must come back CRLF. `LineEnding.None` and `LineEnding.Mixed`
return the text untouched: there is no single convention to impose, and imposing one would rewrite
every line in a file the user changed one line of. A CRLF pair counts as one terminator, not two.

## Dirty and edited are different questions

`_leftDirty` is "there are changes not on disk" and clears on a successful save. `_leftEdited` is
"the document no longer matches the assigned `PaneSource`" and does not, because after a save the
document still differs from the source the control was handed, and `EffectiveSource` must keep
reading the document rather than reverting the diff to the original text. Only a source assignment
or a revert clears `_leftEdited`. Collapsing the two would either make the diff go stale after a
save or make every save look unnecessary.

## Reverting is its own verb, and the file's identity is a stamp

`Revert(side)` puts the source's text back through the same `TextDocument` — so the caret and the
scroll offset survive, and the revert is itself undoable — then clears both flags and rebuilds. It
exists because re-assigning the source cannot do the job: `PaneSource` is a record, so an equal
source raises no property change at all.

The disk-change check compares a `(LastWriteTimeUtc, Length)` stamp taken when the source was
assigned against the file at save time, and **the stamp follows every successful save**, or the
second save of a session would report a conflict with its own first. A side whose stamp was never
taken — the file did not exist when it was read — is not treated as changed, or a first save could
never happen. A save reports through `SaveOutcome` and the status strip rather than the banner:
the banner says what the *build* did, and a save is not a build.

## A copy makes the target's lines the source's lines, terminator included

`CopyBlock` replaces the target's `LineRange` with the source's, over the ranges `ChangeBlock`
already carries — which is what plan 00001 meant when it wrote "copy-to-side is a replace over
these ranges". The edit goes through the editor's own `TextDocument`, so undo takes a copy back
like any other edit, and the re-diff that follows collapses the block.

Only one fix-up survives at the document's ends, and finding out which was the useful part of the
phase. Two candidate branches were written and both turned out to be wrong:

**"A copied run that lacks a terminator needs one" is unreachable.** A block is a *maximal* run of
changed rows, so a run that reaches one side's last line reaches the other's too — there can be no
unchanged row after it on one side only. A copied run can therefore only lack a terminator when it
is going to the end of the target as well, where none is wanted.

**"Trim the terminator the target never had" is actively wrong.** The point of a copy is that the
block collapses, which means the target's bytes become the source's bytes. Trimming the source's
own trailing terminator leaves exactly the difference the copy was meant to remove.
`Copying_onto_an_unterminated_last_line_gives_it_the_source_terminator` now pins that.

What remains is the opposite case, which is real: appending past a last line that carries no
terminator has to put one in *front*, or the copied run joins onto it.

Both branches were found by mutating them and watching nothing fail. A mutation that survives is
not a gap in the tests by default — sometimes it is a gap in the code, and here it was twice.

## ~~The arrows are hit before the polygon they sit inside~~ — retired by plan 00004

**Retired.** The rule below described a hit-order between two controls over regions that overlap.
Plan 00004 moved the arrows into the panes' number margins, where an arrow is not inside a
polygon and the question stops existing. `ChangeConnectorGutter` no longer has
`CanCopyToLeft`, `CanCopyToRight`, `LastArrows`, `ArrowAt` or `CopyRequested`, and
`An_arrow_is_hit_before_the_polygon_it_sits_inside` is deleted rather than adjusted. The
replacement is *The copy arrow takes the line number's cell* below. Kept here because a reader
who remembers the rule should find out where it went, not just fail to find it.

The rule as it stood: `ChangeConnectorGutter` gains `CanCopyToLeft` / `CanCopyToRight`, an arrow
per block per editable direction, and a `CopyRequested` event. An arrow's hit-zone lies inside its
own block's polygon, so `OnPointerPressed` tests `ArrowAt` before `PolygonAt`; the order is what
decides whether a click copies the block or merely selects it, and a test pins it rather than
leaving it to the reading order of two `if`s.

Both flags are in `AffectsRender`. Without that the arrows appear only at the next unrelated
invalidation, which is the kind of defect that looks like a race and is not one.

The arrows draw in a token of their own, `DiffView.GutterArrowBrush`, dark on the light variants
and light on the dark ones, so the glyph reads against the block tint it sits on. A token rather
than a borrowed one, because the audit scores contrast per variant and a borrowed token would be
scored for a job it is not doing.

The glyph is a head **and a shaft**, not a bare triangle. The two arrows share one 24 px column
back to back, and two triangles meeting there read as a single bowtie rather than as two things
to click; Beyond Compare draws a shaft for the same reason, and at this size it is what makes the
direction legible. `TipInset`, `HeadLength`, `ShaftLength` and their half-heights lay each arrow
out from its tip inwards, which keeps the head on the column's outer edge whatever the rest is
set to, and leaves `InnerGap` unpainted at the centre so the two shafts never touch. Growing
`ArrowSize` past 12 means growing the column with it.

## The marker chip is computed over the pane, and shaped to the run

Plan 00005. Each marker glyph sits on a chip of its kind's colour, and consecutive rows of one kind
share it, so a lone changed line reads as a badge and a block reads as one band — the block's
extent, which neither the glyph nor the row tint shows in the gutter.

**The chip is composited over the pane background, not blended into the gutter.** The first design
blended: the marker's colour at 18 % over `DiffView.GutterBackgroundBrush`. It darkens the ground
*towards* the glyph, and it failed the 3.0 floor in two palettes — `#D96A00` at 2.60 and
Okabe–Ito's `#D55E00` at 2.84. No alpha rescued it: at 6 %, far too faint to be worth drawing,
`#D96A00` is still 2.98, and a neutral grey chip is worse. The reason is that `#D96A00` scores 3.49
against pure white and 3.17 against the gutter, so its entire headroom is 0.49 and blending
downward spends more than it has.

Compositing over the pane — `#FFFFFF` against the gutter's `#F3F4F6` — moves the ground the other
way, so the glyph gains contrast instead. Worst case across four palettes is 3.04, and **no palette
colour changed**. Two darkenings that an earlier draft proposed, `#D96A00` for a third time and the
canonical vermillion, are both unnecessary. The chip also lands on the colour the row tint already
is, which is what makes gutter and row read as one field rather than two.

The tokens are **opaque**, one per kind per palette per variant. Opaque because the colour is
deliberately not a blend with the surface it is painted on — computed over the pane, drawn on the
gutter — which a translucent brush cannot express, and because `theme-audit` can score an opaque
token directly with no `over` key to get wrong. Three of the four palettes use their own row tint's
alpha; Default Light steps 15 % to 12 %, its modified marker having the least headroom of any
marker in any palette.

**The contract is the durable part.** `contrast-pairs.json` scored markers against the plain gutter
and the host page and nothing else, so a decorator drawn *behind* a marker was outside what it
could see — which is how a chip that failed the floor was designed, rendered and reviewed before
anyone measured it. Three pairs now hold each marker against its own chip. Setting the Default
Light chip back to the blended value turns 0 low-contrast findings into 6 and prints 2.60 in every
theme target's column.

**The chip is shaped to the run, not the row**, with no second code path: a one-row run is a short
rectangle with the same corner radius. Two rules make it right. A run that carries on past the
viewport gets no rounded end there — the rectangle runs a row beyond the edge so the rounding falls
outside the visible area, rather than making a scrolled block look as though it ends where the
window does. And a run needs **no padding test**, though the first implementation had one: adjacent
lines of one changed kind are always adjacent rows, because a side's lines inside a block are
contiguous and blocks are separated by at least one unchanged row. A mutation that ran the loop
through padding changed no frame, which is how the guard was found to be unreachable rather than
merely untested.

The chip is symmetric about the margin's centre and stops exactly where the modified-since-load bar
begins, so an edited line inside a changed block paints both without overlap. The glyph is centred
in the chip rather than placed at `HorizontalPadding`. Those two are arithmetically identical while
the pane font gives all three glyphs one advance width — `MeasureOverride` returns the widest glyph
plus twice the padding — so no test distinguishes them; the explicit form is kept because it stays
correct under a host font whose fallback for one character does not, which is the same case the
measurement already covers.


## The change markers are operators, not ASCII punctuation

`+` for an inserted line, `−` (U+2212) for a deleted one, `≠` (U+2260) for a modified one, drawn
semibold. The glyph exists to carry a row's kind where colour cannot — the palette has a
colour-blind sibling, and row tints are translucent by design so text stays readable under them,
which makes hue a weak channel for kind even for a reader who sees it perfectly.

**The ASCII set failed at its own job, and only measuring showed it.** Ink laid down per glyph at
the pane's 14 px, against a single digit's 29 in the next column:

| | inserted | deleted | modified |
|---|---|---|---|
| `+` `-` `~` (was) | 20 | **5** | 14 |
| `+` `-` `~` semibold | 41 | **14** | 21 |
| `+` `−` `≠` semibold | 41 | 25 | 56 |
| `▲` `▼` `◆` | 53 | 44 | 48 |

The mark meant to survive a colour-blind reader was the faintest thing in the gutter, an order of
magnitude lighter than the number beside it. **Weight alone does not fix a hyphen** — it is a short
bar at any weight — so the character had to change, not just its rendering. The colours had been
scored against a 3.0:1 floor; nothing had ever scored the geometry, and contrast on a five-pixel
mark buys little.

Operators rather than the heavier geometric shapes, which are the most visible option on the
sheet: `▲`/`▼` read as sort direction rather than added/removed, and the set throws away the
plus/minus mnemonic every diff tool has taught. `≠` also says what a modified row *is* more
precisely than `~` did — the two sides are not equal. Over the heavier `✚` and `━`: U+2212 and
U+2260 are in every monospace font worth the name, while dingbats and box-drawing are not, and
the pane font is the host's choice rather than ours.

`MeasureOverride` measures all three glyphs rather than assuming one is widest, for that same
reason — a fallback for a character the host font lacks need not share the family's advance
width. No test can distinguish that from measuring one glyph while the bundled font covers all
three; it is defensive, and deliberately so.

## A line's number is not its identity, so the marks shift with the text

`ModifiedLines(side)` is the set of lines the user has edited since the source was assigned, and
it is maintained from `TextDocument.Changed` rather than recomputed. Only that event carries what
actually moved: the offset, the text removed and the text inserted. On each change the lines the
edit touched are added, and **every tracked line below the edit shifts by the number of lines the
edit gained or lost** — because inserting a line above a marked one does not un-edit it, and
comparing line numbers against a snapshot would mark every line below an insertion as changed.

Marks are per line, not per row, so they belong to the pane rather than the model and survive a
rebuild untouched. A revert clears them; a save does not, because the question they answer is
"what did this session change", not "what is unsaved" — the strip's lane and the header's marker
answer that one, and the two are deliberately different.

The bar is drawn down the margin's inner edge beside the diff's own glyph rather than replacing
it. The two answer different questions — what differs between the sides, and what this session
touched — and a line is very often both, so the tooltip says both.

**The bar covers the line's own row, not its whole visual box** (corrected under plan 00004; it
spanned the box until then). A visual box begins above the padding rows the *other* side's lines
put there, and this session did not edit those — nobody did, they are not lines. Measured before
the fix, on `"a\nb\n"` against `"a\nX\nY\nb\n"` with line 2 edited: 68 of the bar's pixels fell in
padding. A row rather than the text band, so that consecutive edited lines make one unbroken bar,
which is also why the copy arrow is centred on its row.

## Live re-diff is affordable at 200,000 lines, because a rebuild re-primes only what moved

Phase 2 shipped `LiveReDiff` and `ReDiffNow()` against a fear: priming the 200,000-line pair took
1,243 ms to be up, a rebuild re-primes, and a rebuild on every debounce might therefore be
unaffordable. Phase 6 measured it, and the fear was misplaced.

A re-diff of that pair costs **403 ms** end to end — 278 ms of it the diff engine — because
**priming is proportional to the padding that moved, not to the document**. The rebuild re-primes
4,000 lines, not 204,001; the 1,243 ms figure was a load from cold, where everything is primed for
the first time. The two numbers were never measuring the same work.

Nothing waits on that 403 ms either. The previous model stays on screen throughout, and the frame
drawn while it is stale costs 1 ms. What the user actually feels is the keystroke: 71 ms for the
first one on a document that size, and 18.9 ms per key sustained.

So **no size threshold is imposed**, and the DiffPlex vendoring decision closed in plan 00001
stays closed — 278 ms is well inside a debounce nobody waits on.

`LiveReDiff` stays in the public surface even so. Turning it off saves about 4 ms per keystroke of
bookkeeping and defers the rebuild entirely, which is a reasonable thing for a host to want on a
pair larger than anything measured here; and a property that exists is easier to reach for than
one that has to be retrofitted. It is now an option offered on evidence rather than a hedge
against an unmeasured worry.

## The copy arrow takes the line number's cell

Plan 00004. Each copy arrow lives in the number margin of the pane whose lines it would copy,
drawn over the line number of its block's anchor row, right-aligned to the edge the numbers use.
No new column, and nothing wider: `MinimumDigits` is 2 and `HorizontalPadding` is 6 a side, so the
narrowest cell the margin ever measures already clears the 12 px glyph. A test asserts the
measured width is identical with arrows on and off rather than trusting that.

**The arrow sits with the source and points at the target.** The left pane's arrow points right and
means *send this block over there*; it is offered when the **right** side is editable.
`DiffPanePresenter.CanCopyOut` carries the other side's flag, which reads backwards until you hold
the rule in mind, and is why it is named for what it does rather than for the flag it mirrors.
This is the inverse of the connector column's arrangement, and the overlay forces it: anchored to
the target, a pane's arrow would point at the pane's own text.

**The anchor is the block's first row.** A side's lines in a block start at the block's first row,
so on a side that has lines there the anchor is a real line and its number gives way. The cost is
one number per block, and it is paid only in edit mode — the arrow appears only where the other
side can receive a copy, so a read-only pair shows every number it has ever shown. The tooltip
carries the number that is not on screen, and says what the arrow in its place would do.

**A block a side has no lines in still offers its arrow**, because copying nothing over is as
meaningful as copying something — the re-diff collapses the block either way. Those rows are that
side's padding, so the arrow is drawn there and no number is given up at all. Two paths reach it:
padding above the line that follows the block, and, for a block past the last line, trailing
padding, which a walk over the visual lines never reaches. `PaneMetadata.BlockAtRow` exists
because a padded row has no line to look a block up by.

The arrow is centred on its **row**, not on the text band, so that an arrow standing in for a
number and an arrow in padding sit at the same height on the same row. Centring on the text band
put them 1.2 px apart — invisible, and wrong.

`DrawPaddingArrow` tests only that the arrow's row falls inside the padding. Testing the block's
line range as well would be a second guard on one invariant that nothing can make disagree, and a
mutation proved it unreachable rather than merely untested.

The margin hit-tests the arrow cell before the row it sits in. The two do not overlap — the arrow
has the number's cell and nothing else — but the order still decides what a click on an arrow
does, so a test pins it.

`DiffLineNumberMargin.LastColumnRight` is exposed for one reason: an arrow's own reported bounds
cannot show that it is where the numbers are, because a drawing that strayed would report the
place it strayed to. A mutation that shifted the glyph four pixels survived every assertion until
the numbers' edge was something a test could name.

## A selection copies, and its arrow takes the cell

Plan 00006. A block arrow sends a whole change block; a selection arrow sends the lines the reader
picked. `SideBySideDiffView.CanCopySelection(DiffSide)` / `CopySelection(DiffSide)` mirror
`CanCopyBlock` / `CopyBlock`, and both now write through one `CopyLines`, so a block copy and a
selection copy differ in the **range** they name and in nothing else — the terminator rules, the
append-past-an-unterminated-last-line rule and the undoable single `Replace` are shared, not
reimplemented.

**The rows are the mapping, not the line numbers.** A selection's rows are not a block's rows, so
none of `CopyBlock`'s ranges apply — but it is the same table read differently. The selection's
whole lines on the source side occupy a run of rows; the other side's lines *in those same rows*
are the target; `SideBySideDocument.Rows` and `LineOf` answer both questions and Core needed
nothing new. Where every one of those rows is padding on the other side, there is nothing to
replace and the copy inserts, which is what a one-sided block's copy already did. The insertion
point is the line after the last one that side has **above** the run — the same backward scan
`DiffDocumentBuilder.NextLine` uses to position a block's empty range, so the two agree by
construction rather than by coincidence.

**Whole lines, both ends.** A selection that starts or ends mid-line copies both lines whole,
because every copy in the library is line-based and a partial line has no counterpart on the other
side. The other end of that rule is the one worth writing down: a selection whose end sits on the
**very start** of a line stops at the line above. That is what a drag onto the next line's first
column means in every editor, and without it a three-line drag copies four.

**A selection beginning on a block's anchor row takes that cell, and the block arrow is not drawn
there.** Two arrows cannot share one cell, and the choice is decided rather than left to render
order: a selection is the more specific and the more recent intent. The block's own copy remains on
Alt+Left and Alt+Right, which is one of the reasons those stay bound to the block and were not
given to the selection. Clearing the selection hands the cell back to the block, not to the number.

**Alt+Left and Alt+Right keep copying the block, even while a selection exists.** A chord chosen
now would make Alt+Left mean two things depending on state the reader cannot see. The selection
copy is pointer-only, and the pointer is where it is unambiguous: a hand cursor over the arrow, and
a tooltip naming what would travel.

**The shape cue is the palette's decision, not the code's.** The two arrows are told apart by
colour in the default palette and by colour *and* a bar across the tail in the colour-blind one,
where blue is unavailable — `#0072B2` already means *inserted* there, so the selection arrow takes
Okabe–Ito's unused bluish green. `DiffView.SelectionArrowBarBrush` is `Transparent` by default and
the arrow's outline colour in the colour-blind palette; the margin lays the bar out and paints it
on **every** frame, and a transparent one simply is not seen. Nothing branches on the palette
because nothing can: the palette is a resource dictionary the *host* merges over the tokens, and
the control never learns it happened. A property would have been the other way to do it, and is
worse — the host would merge the dictionary *and* set the property, and the two could disagree. A
token cannot disagree with itself.

**`CopySelectionRequested` carries no payload.** `CopyOutRequested` carries a block index because a
block index is stable; a selection is not, so the composite reads it back through
`DiffPanePresenter.SelectedLines` at the moment it acts. Passing a range through the event would
create a second copy of the truth that could be stale by the time it arrived.

> **This paragraph's mechanism is superseded** by §*"Three rows said what Templates measured otherwise"* below, measured on 2026-12-31 for
> open item 74: a capture draws only what was invalidated, and the first test passed with the wiring
> removed because a margin repaints on every `VisualLinesChanged`, which clearing a selection raises. The
> rule stands for a margin and not for every decorator. Left standing as what was believed at the time.

**A headless capture re-renders every visual, so no frame can show an invalidation.** The margin is
invalidated from `TextArea.SelectionChanged` for the reason `AffectsRender` was added to
`ChangeConnectorGutter`: an arrow that appears at the next unrelated redraw looks like a race. The
first version of the test asserted the frame — and passed with the wiring removed, because
`Window.CaptureRenderedFrame` draws the whole tree whether or not anything was invalidated.
`DiffLineNumberMargin.SelectionNotices` counts the notice instead, and the mutation dies. The rule
generalises: **where a decorator's contract is *when* it repaints rather than what it paints, a
captured frame is not evidence.**

**The frames cannot see the tail bar, and that was measured rather than assumed.** Removing the bar
entirely leaves all twelve phase 3 snapshots green — six pixels against a 0.5 % tolerance — which
is §5's trap in its purest form. `CopySelectionTests.The_selection_arrow_carries_the_palette_s_share_of_shape`
is the guard: read as luminance against the gutter, with colour discarded, the bar inks **9 rows of
the 12 px zone against a plain arrow's 5**, and exactly 5 in the default palette, where the token is
transparent. The PNGs are for a reviewer's eye; that pair of numbers is the contract.

## The change-block arrow is yellow, and a fill is scored against its outline

Brian, looking at the plan 00006 frames: the block arrow should stand out from the selection's blue
the way Beyond Compare's does — a goldenrod outline over a yellowish fill — and the blue should
stay. The **default** palette's block arrow moved from slate accordingly. This is drift from an
approved plan, so it is recorded here rather than edited into `plans/00006-copying-a-selection.md`.

| | outline | vs gutter | fill | vs its outline |
|---|---|---|---|---|
| Light | `#8A6D00` | 4.47 | `#F0E442` | 3.72 |
| Dark | `#FFD54F` | 10.85 | `#DAA520` | 1.59 |

**The first attempt got this wrong, and the way it was wrong is the point.** Plan 00006 contracted
each arrow's fill against the **gutter** at 3.0. On a near-white gutter that rules out every
yellow there is: khaki is 1.16, Okabe–Ito's `#F0E442` is 1.20, goldenrod `#DAA520` is 2.03, and
even CSS darkgoldenrod `#B8860B` is 2.96. Taking the floor as given, the arrow landed on `#AB8000`
at 3.28 — the palest golden fill with headroom — and it was rendered at four fills side by side
and put to Brian, who rejected it and the two nearest it as reading brown, and picked the yellow.

He was right, and the rejection found the real error rather than a matter of taste. **A fill is not
text on a ground.** The outline carries the silhouette and is what makes an arrow visible at all;
the fill is interior to a closed shape, and the thing that must hold of it is that it reads apart
from the outline around it. `contrast-pairs.json` now scores each arrow's fill against **its own
outline** at 1.5 — the number the plan itself named for that relationship and then declined to
contract — while both outlines keep their 3.0 against the gutter. A floor aimed at the wrong pair
had quietly ruled out the one hue that tells a change-block arrow from a selection arrow at a
glance.

The new floor bites: a fill moved to `#8A6A0A`, close to its outline, prints **1.23** against 1.5
and six low-contrast findings. It is also tight where it should be — **Selection Dark is 1.51**,
one hundredth clear, so `#42A5F5` cannot be darkened without re-scoring.

The dark variant never had the problem — its gutter is `#252526` — and keeps the bright amber
outline over goldenrod that Beyond Compare shows.

**The colour-blind palette keeps its slate block arrow.** Gold is not free there: `#E69F00` and
`#D55E00` are already spoken for in the Okabe–Ito set the palette draws from, and a fourth warm
hue in one gutter is exactly the collision that palette exists to avoid. The two arrows are told
apart there by the tail bar as well as by hue, which is the whole point of §*A selection copies*'s
shape rule, so the neutral loses nothing.

**Every frame this moved was under the comparer's tolerance** — twelve for slate to goldenrod and
six more for goldenrod to yellow, spanning 0.03 % to 0.11 % against 0.5 % — so not one would have
failed on its own. They were found with the §5 sweep. A palette change is now the fifth and sixth
time in this branch that a real change to what the frames depict was invisible to the comparer.

## The overview map is two lanes, and absence is what a lane says

Plan 00007. `DiffMinimap` colours a bucket by the aligned row's kind, which tells a reader that
something changed and not *where it lives*. It is now two lanes, one per side: a bucket inks a
lane only where that side **has a line** in the rows it covers, so a deletion inks the left lane
and leaves the right blank, an insertion does the reverse, and a modification inks both.

**The blank is the point.** A notch in one lane beside a band in the other is a one-sided block,
read at a glance, and no single-lane map can say it — the colour tells you a deletion happened,
but only the gap tells you the other file has nothing there at all. `SideBySideDocument.LineOf`
was already the question; nothing new was needed in Core.

`KindOfBucket(bucket)` keeps its old meaning — the strongest kind on **either** side — and is now
computed as the stronger of the two lanes. Those are the same answer: every changed row belongs to
at least one side, so nothing that asked the old question gets a new one. A test asserts that
equivalence bucket by bucket rather than trusting the argument.

**The drag and the jump are separated by the viewport box, not by an order.** A press inside the
box drags; a press outside it jumps. They cannot contest a pixel because the box is exactly what
divides them, and `ViewportBounds` is public so a test can name the boundary rather than infer it
— the same reason `LastColumnRight` exists one control over. The wheel raises the same
`JumpRequested` the click does, so nothing new crosses the line between the map and the panes.

The column is 22 px: a 2 px marker column at the left edge that belongs to neither side, two 8 px
lanes, the 2 px gap that keeps them readable as two, and a 2 px margin under the find ticks. The
current block moved into that marker column for a reason — at 3 px over the left edge it would
have read as the left side's, which is exactly the confusion two lanes exist to remove.

`ShowMinimap` defaults on and is applied on **both** paths — template application and property
change — because a host that sets it in XAML is wired by the first and never reaches the second.
That is the bug plan 00004 had to fix for `CanCopyOut`, so here it has a test from the start.
Off, the control's `IsVisible` is false and its `Auto` column takes no width, so the panes get the
22 px back rather than looking at a gap.

**A lane is thin lines, not a band, whenever rows are sparser than pixels** — which is most pairs
on most screens, since a bucket is one pixel row and a 140-row pair on a 500 px map leaves four
buckets in five empty. The rendered evidence asserts the drawing against the buckets the map
*reports*, not against a guessed fraction of the block's height; the first version of that test
expected a solid band and failed at 58 of 228.

## The map docks either side, and the headers align by construction rather than by luck

Plan 00008. `MinimapPlacement` moves the overview map between an `Auto` slot at each end of the
panes grid; an empty `Auto` column takes no width, so the arrangement it is not in costs nothing.

**One rule mirrors, and it is not "the map".** Brian settled it: the lanes do not follow the dock,
because a lane names a *file* and not an edge — tying the left lane to whichever edge the map sits
on would make it mean two things. What does follow is the pair that hug an edge: the
current-block marker, which points into the panes, and the find ticks, which stay out of the
lanes' way on the other side. So the control is told `MirrorEdges` — *which of my own edges faces
the panes* — and never learns which side of the window it is on. `LaneAt`, `LaneLeft`, `MarkerLeft`
and `TicksLeft` all read that one flag, so the rule cannot drift into three `if`s.

**The plan claimed docking right would move no frame. It was wrong, and finding out why was worth
more than the claim.** Twenty-two frames moved, because `PART_Headers` and `PART_Panes` did not
share a column layout and never had:

| | headers | panes |
|---|---|---|
| gutter spacer | 24 | **16** since plan 00004 |
| map spacer | 14 | **22** since plan 00007 |
| fixed total | 38 | 38 |

Two stale numbers, from two different plans, that happened to **sum to the same 38**. The star
columns therefore came out the same width and each header was exactly as wide as its pane — so the
outer edges lined up and nothing looked wrong — while the boundary *between* them sat 8 px out:
the right header began 24 px after the left one ended, and the right pane 16 px after. A header
was the right size in the wrong place.

Neither plan's snapshot regeneration could catch it, and both regenerated wholesale — 22 frames in
00004 and 44 in 00007. **A real defect hides most easily inside expected churn**, which is the
lesson worth keeping: when a change is expected to move many frames, the thing to add is an
assertion about the invariant, not a closer look at the PNGs.

The headers grid now mirrors the panes grid column for column — `Auto,*,16,*,Auto`, the same five
— and `ApplySplit` writes the ratio into named indices rather than 0 and 2. `Each_header_is_exactly_as_wide_as_its_pane`
asserts both the width **and the x**, in both placements; the width alone is what passed for four
plans.

## Key bindings are a named table, and Alt+Left now copies what the gutter says it will

Plan 00009. Nine `KeyBinding`s were built in `SideBySideDiffView`'s constructor and six more in
`InlineDiffView`'s, each pairing a gesture with a private command. A host could clear the
collection — §6 promised that much — but could not *rebind* anything, because nothing named a
command and nothing handed out its gesture. That is also upstream of the context menu: a menu that
prints `Alt+Left` beside "copy this change" has to read the text from wherever the binding lives,
or the label becomes a lie the first time someone rebinds.

`DiffCommand` names the verbs and `DiffKeyMap` says which key each is on — assign a gesture to
rebind, `null` to unbind, and a command the default leaves unbound takes one the same way.
`GestureFor` is the read side. The map is keyed by command, so one command cannot hold two
gestures; two commands on one gesture **is** expressible and is logged at warning naming both,
rather than refused. Avalonia decides which fires, and refusing a binding the host asked for — or
dropping one in silence — would each be worse than saying so.

**Only the bindings the control created are replaced.** `KeyBindings` is public, so a host may
already have added its own, and rebuilding the collection wholesale would delete it without a
word — the failure a consumer finds rather than one we do. The instances are tracked and removed
individually, and the test that adds a host binding and asserts it survives was written before the
rebuild code, so it failed first.

**No file format and no editor control**, settled before the plan was written. A schema brings
versioning, an unknown-command policy and conflict rules, and a host is better placed to decide
how its own settings persist. `DiffKeyMap` is public and separable precisely so that persistence
can be written against it later without this control growing a settings surface.

### Alt+Left follows the selection, which supersedes a plan 00006 non-goal

Plan 00006 gave a selection arrow the block arrow's cell — *a selection is the more specific and
the more recent intent* — and in the same breath kept Alt+Left copying the block. So with a
selection up the gutter drew one operation and the chord fired another. The ambiguity was never
about which key.

`CopyToLeft` and `CopyToRight` now copy the selection when there is one and the current block
otherwise: the rule the gutter already applied, and the rule cut, copy and delete follow
everywhere. `CopyBlockToLeft` and `CopyBlockToRight` keep the block-always behaviour under a name
and are unbound by default, so a host that wants it back binds a gesture rather than losing the
verb.

This supersedes plan 00006's non-goal *"A keyboard path for the selection copy"*. That plan is
approved and is not edited, so the change is recorded here, as drift. It is a behaviour change,
and the only one in plan 00009.

### One binder, because a second implementation is where the two views drift apart

`DiffKeyMap.UnifiedDefault()` leaves `SwitchPane` and the four copies unbound: the unified view has
one pane to switch between and one composed document to copy between. A different *default*, not a
different type — §7 keeps the two views parallel, and a second type is exactly what would drift.

Phase 2 nearly shipped a second `RebuildKeyBindings` beside phase 1's: the two rules above —
replace only what the control created, warn when a gesture lands on two commands — written twice,
in the two controls §7 exists to keep parallel. `DiffKeyBindings` is the one implementation both
call, and phase 1's copy was collapsed onto it in the same change rather than left to rot beside
it.

A gesture given to a verb the unified view has no meaning for is **skipped and logged**, never
bound to nothing. A host assigning `DiffKeyMap.Default()` there gets three warnings naming the
commands and a map that still reads back what it was given: the map does not refuse, the control
does, and it says which key it left dead. `CommandFor` throws `NotSupportedException` for those
five, and the private `CommandOrNull` behind it is what the binder asks, so the skip and the throw
cannot disagree.

The demo carries View ▸ Key bindings, whose accelerators are written from `GestureFor` rather than
typed into the XAML — a submenu, because that menu already scrolls past its fold. Rebinding
navigation there moves the labels along with the keys, which is the seam plan 00010's context menu
will read.

## The pane context menu, and the object that makes a host-written one possible

Plan 00010. The menu is the smaller half: a host could not write its own at all, because everything
it would ask about a click — which side, which line, which row, which block, is there a selection —
lived in `PaneMetadata`, which is `internal`. `DiffPaneContext` is the public answer and the menu is
the first thing built on it.

It is a **snapshot**, deliberately not a live view: a model rebuilt while the menu is open would
renumber the line the reader is pointing at. The control's own copy commands still re-read the
selection when they run rather than taking it from the context, which is plan 00006's rule for
`CopySelectionRequested`, unchanged.

`Side` is **null** in the unified view, whose pane belongs to neither file, and `SourceSide` /
`SourceLine` name the file the line actually came from. A stand-in `DiffSide.Left` would have been
wrong for half the lines.

### The menu hangs off `ContextRequested`, and the caret does not move

Not a `ContextMenu` assigned in a template, because Shift+F10 and the Menu key raise the same event
with no position, and a templated menu would answer them somewhere else. With a position the line
comes from `TextView.GetDocumentLineByVisualTop` — the reading the margins' tooltips already use —
and without one it is the caret's.

**A right-click never moves the caret.** It is the default behaviour of a text editor and it would
discard the selection the menu exists to offer to copy. The test was written before the handler.

The pane marks the routed event handled **only when a menu actually opened**, so a request it
answers with nothing still reaches a `ContextMenu` a host put on the view itself. That was found by
reading the diff back rather than by a test, and now has both.

### Two extensibility shapes, and what carries the context into a host's own menu

`PaneContextMenuOpening` hands over the context and a mutable item list — *our menu, plus mine*.
`PaneContextMenu` replaces the menu outright and **suppresses that event**, there being nothing of
ours to amend — *my menu, not yours*. Either alone forces the wrong shape on half the hosts.

The plan did not say how a host's own menu would learn what was clicked. It arrives as the menu's
`DataContext`, so the host's XAML binds to it like anything else.

### Disabled means "not now"; absent means "not ever"

Beyond Compare's pane menu was captured for the plan, with and without a selection: the two are the
same menu, same items, same order, and only the enabled state moves. That is what makes a host's
"insert after this item" a stable instruction.

This control has a case BC does not. The unified view has no `CopyToLeft` **at all**, and a greyed
entry would promise a state that does not exist — so a verb the view lacks is absent. `CommandOrNull`
decides, the same answer the key map reads, so the menu and the bindings cannot disagree about what
exists.

That guard was, for a while, unreachable: the unified view omits the copy entries structurally, and
the test that looked as though it covered the rule was only observing that the unified list is short.
The mutation that greyed an absent verb **survived**, which is how it was found. The rule now has a
test that calls it directly.

### Drift from the plan, and why

**Two copy entries, one per scope, not one with a label that changes.** The plan's table had a single
entry reading *the selected lines* or, with no selection, *this change* — which would have made it
identical in text to the block entry whenever there was no selection, since the chord's
selection-or-block rule collapses to the block. Two identically-labelled rows are worse than the
thing the dynamic label was for. So the selection entry and the block entry, each always present,
each named for exactly what it copies.

**The block entry copies the block under the pointer**, falling back to the current change only where
the click lands outside any block. The plan's table named the verb, not the index, and a context menu
that acted somewhere else would not be one.

**The menu's wording is its own, not the gutter's.** The plan and the decisions behind it said labels
would reuse the arrows' tooltips so that gutter and menu said the same thing. Seen at size the copy
entry ran to 41 characters and its accelerator had nowhere to sit. A tooltip can afford the words; a
menu row sits beside its accelerator. Shorter menu keys, and the gutter's tooltips left as they were.

### A menu row keeps a small gap of its own

The widest row sets the popup's width, so its own accelerator has nowhere to go and the two touch.
How tight that looks is otherwise entirely the host theme's `MenuItemInputGestureTextMargin` — Semi
ships 4, Fluent 24. The header is built as a `TextBlock` carrying a small margin, so the control
guarantees the gap while a host's own value adds to it rather than being replaced. Reaching into the
`MenuItem` template from a control would have taken the theme's choice away.

### The icon column is reserved and empty

`DiffMenuItem.Icon` is null throughout; the column is laid out regardless, because adding one later
would otherwise move every label. `The_icon_column_is_reserved_whether_or_not_anything_fills_it`
fills one slot with a solid square and asserts every row's label still starts at the same x — with a
guard against the vacuous version of that assertion, since an unrealised popup would report every
row at zero and agree with itself. BC's own menu is the existence proof: a handful of icons among a
majority of unicoded rows, all aligned.

## A string that names a side is a whole sentence, one per direction

Seven strings built a side into themselves by substitution — *"Copy this change to the {0} side"*
filled with the word *right*, *"Line {0} · {1} line {2}"* with *right* in the middle. A translator
cannot inflect a word dropped into someone else's sentence: German wants *linke Zeile* beside *nach
links*, and one pasted word cannot be both. ClaudeForge's `LOCALIZATION.md` puts the rule the other
way round — placeholders carry runtime values, and the string is not built out of parts — and a side
word is not a runtime value.

Fourteen keys replaced those seven, with selectors that pick between whole sentences: the copy and
selection arrows, the four line-number tooltips, and the overview map's lane. Only the numbers stay
placeholders. The rendered English is byte-for-byte what it was, which is why no existing test moved
— and two mutations that name the wrong side are caught by tests written for earlier plans, which is
the evidence that this was a refactor and not a rewrite.

**The kind words are deliberately left as placeholders.** *"Row 5 of 100 · inserted · left side"* is
a label list, not a sentence: between the separators the parts are independent and a translator
translates each. Only the side sat inside a phrase.

`SideName` stays public for a host that wants the bare word, and carries a remark saying what it is
not for. `No_string_of_the_library_is_built_by_pasting_a_side_word_into_it` is what stops the pattern
coming back: it redirects the two bare side words through the resolver to a sentinel and walks every
line tooltip in both views, both margins and both lanes of the map, so a string that pastes one shows
the sentinel where the word should be.

`StringCatalogueTests` is the contract this repository did not have, adapted from ClaudeForge's
`LocalizationParityTests`: every declared key has English text, every key reaches the host's
resolver, and no two constants name one key. Without the first, a key added without a default renders
as its own name — a user sees `Menu.CopySelection.Left` where a label should be, and nothing else
notices.

**Still open**: DiffView localizes through `DiffViewStrings.Resolver`, which a host wires, where
ClaudeForge ships `.resx` and satellite assemblies that follow `CurrentUICulture` on their own. The
per-direction key structure above is what either mechanism needs, so nothing here has to be undone if
the library later ships translations of its own. Whether it should is not decided.

## A pending clear belongs to the message that scheduled it

`StatusController.OnClearDue` passed `state: null` to `CreateTimer` and then asked only whether
`_pendingClear` was non-null — which is the *current* timer, never the one that fired. A callback
that came due and posted its clear immediately before the UI thread called `Set` again therefore ran
against the **new** message: it disposed that message's timer and cleared text that should have
stuck. `Dispatcher.UIThread.Post` is what opens the window; on the system clock it is a race of
microseconds, and in the tests it did not exist at all, because all five passed
`action => action()` as the dispatch and so ran the clear inline on the advancing thread.

The guard is a token created before the timer, handed to `CreateTimer` as its state and compared in
the callback; `CancelPendingClear` drops it with the timer. `A_clear_that_came_due_before_the_next_message_does_not_clear_it`
models production instead — a queue drained after the next message arrives — and fails on the
previous commit with `second` cleared to null.

**This was a guard the rewrite dropped.** ClaudeForge's original compares
`ReferenceEquals(_autoClearCts, cts)` before clearing, for exactly this reason; moving from
`Task.Delay` + `CancellationTokenSource` to `TimeProvider.CreateTimer` lost the identity along with
the CTS. Worth remembering when a rewrite replaces a mechanism wholesale: the thing being replaced
may have been carrying an invariant that nothing names.

## The two repositories' status palettes diverge, and should

DiffView's Dark status foregrounds are one step brighter than ClaudeForge's — `#6ADB88`, `#F7B85A`,
`#FFAEAE`, `#8FC8F7` against `#5BD17B`, `#F0A03A`, `#F99090`, `#6BB1F2`. The Light values are
ClaudeForge's verbatim, and the pill fills are identical in both. This looks like drift and is not.

**A library holds a floor against variants it does not choose.** DiffView can be hosted under any
Semi variant, and the lightest dark page the audit knows is Semi Dusk's `#2D3236`, where
ClaudeForge's four score **5.67 to 6.69**. That is why they moved here.

**An application holds it against the variants it ships.** ClaudeForge sets `ThemeVariant.Dark` or
`ThemeVariant.Light` and nothing else — `MainWindowViewModel` toggles exactly those two and follows
the platform between them, so Dusk, Aquatic and NightSky are unreachable there. On Semi Dark
`#16161A`, its own page, its four score **7.90 to 9.32**. Its values are right for it.

So neither palette is wrong, and neither should be conformed to the other. What ClaudeForge lacked
was any check at all: `App.axaml` stated the contract in prose — *"every pair here is >= 4.5:1 on the
pill and >= 7.3:1 on the page. Recheck both numbers if you retint either half"* — and the recheck was
a manual step. It is now a test there, reading those brush values out of the AXAML so a retint is
measured rather than assumed. The margin it protects is thinner than the prose suggests: the worst
pill pair clears by 0.07 and the worst page pair by 0.05.

## A row-shaped context names the line the row has, and the surface says whose

Plan 00012 described the connector and the overview map as *"a new `Region` value and a constructor
call — precisely the shape plan 00010 bought"*. That is nearly true and it skips a question.
`DiffPaneContext.LineNumber` is a **non-nullable `int`** documented as *"the 1-based line in the
pane's own document"*, and neither surface is a pane: the connector sits between them and the map
beside them. Worse, `AlignedRow` carries `int? LeftLine` and `int? RightLine`, so a row has **up to
two lines and at least one** — there is no single line to name even in principle.

Three ways out, and the plan had already rejected two of them for the header. A synthetic `0` is a
lie a consumer reads as truth. Relaxing the field to `int?` charges the five regions that *do* have
a line for the two that are shaped differently. A third context type would give `DiffPaneRegion` two
members its own context type cannot describe — which is the exact thing the plan refused to do for
`Header`, and would have made "two new enum members, not three" incoherent.

**The surface answers for itself.** `Side` is what the surface says it is about: the lane under the
pointer on the map, from the `LaneAt` hit-test the map already performs, and `null` over the marker
column the two lanes share; `null` on the connector, which belongs to neither pane. `LineNumber` is
the row's line on that side where that side has one, and the left's then the right's where the
surface names none or that side pads — with `SourceSide` saying which file it came from. That is
exactly how the unified view has used `Side`, `SourceSide` and `SourceLine` since plan 00001: a pane
belonging to neither side, over lines that each belong to one. `IsReadOnly` follows `SourceSide` for
the same reason. The connector reports **no selection at all**, because it names no pane and one
pane's chosen arbitrarily would be worse than none.

Decided by Brian, 2026-09-11, during phase 2 and against the sibling record and the nullable.
`The_maps_context_names_the_lane_under_the_pointer_and_the_line_that_row_has` is the assertion.

**The block is the polygon's, not the pointer row's.** On the connector these differ wherever a
polygon is tall, and the hit-test that already exists answers the right one:
`A_right_click_on_the_connector_names_the_polygons_own_block_and_jumps_nowhere`. On the map the row
is `RowForClick` — the row a *click* there would jump to, the bucket's first changed row — and not
`RowAtPixel`, so the menu's *go to this row* and the left-click cannot come to different answers.

**Off every polygon there is no menu.** The empty connector column is the splitter, whose verb is a
drag; every entry the connector's menu has is about a block, and four greyed rows would be worse
than none, because a greyed row promises a state in which it would work.

### The verb phase 1 deferred, and the one it passed over

Plan 00012's item table lists *"go to this change"* on both gutters, and phase 1 shipped the gutters
without it. That was deliberate: no such verb existed — `DiffCommand` had `NextChange` and
`PreviousChange`, not "the block under the pointer" — and the connector in phase 2 needed the
identical one, its left-click already being exactly that. Introducing a verb in the phase that
needed it least, and binding it in the key map twice, was the worse order. Phase 2 added
`GoToChange` and both gutters got their entry.

The same table lists *"select this block"* for the change-marker margin and the connector, and phase
1 passed over that one **without saying so**, which the deferral above at least did. Phase 2 added
`SelectBlock` too, and both margins then got the item lists the plan wrote for them.

Both verbs are **in the key map and unbound**, not absent from it. They are pointer verbs first — a
menu entry carries the block that was clicked, the rule the copy entries already follow — but a
gesture is still expressible, meaning the *current* block, which is the only reading a keyboard has.
That is how a host binds one.

**Selecting from the connector selects in both panes.** The block spans both files, and picking one
on the strength of which pane happened to have focus is the arbitrary choice the context object
exists to avoid; from a margin it is that margin's pane. A side the block has no lines in — the near
half of an insertion — has its selection **cleared** rather than left standing, because the copy
arrows read the selection and a stale one would change what a copy copies:
`Selecting_a_block_one_side_has_no_lines_in_clears_that_sides_selection`.

## A header is not a region of a pane, so it carries its own context

This amends the plan 00010 decision recorded above — *"adding them later must not change
`DiffPaneContext`, which is why `Region` is an enum with room"* — and only where that decision was
not aimed. Plan 00010 is not edited.

For the two margins, the connector and the map the decision holds exactly: each is line-, row- or
block-shaped, and `DiffPaneContext` already carries `LineNumber`, `Row` and `Block`. **A header is
none of those.** Its subject is a side and its file, with no line at all, and its verbs are the
file's — save, revert — not the line's.

So `DiffHeaderContext`, a five-member sibling record — `Side`, `Title`, `Detail`, `IsDirty`,
`IsReadOnly` — with its own opening event and its own replace-property. `Side` is non-nullable here,
unlike on `DiffPaneContext`, because a header always belongs to one file. Decided by Brian on
2026-09-11, *before* the plan was approved, against a synthetic line number and against relaxing
`LineNumber` to `int?`, on the grounds that the header's subject differs in kind and the five
line-shaped regions should not pay for the one that is not.

`DiffPaneRegion` therefore gains `ConnectorGutter` and `OverviewMap` and **no `Header` member**: an
enum value its own context type cannot describe is how an enum starts lying.

**The two context types must not become two menus.** `DiffPaneMenu.Request` takes the context as
`object` — all it does with one is hand it to the menu as its `DataContext` — and takes two
callbacks the caller closes over its own type with: one that builds the items, one that raises the
right event and answers whether a handler cancelled. Placement, the disabled-item rule and the
replacement rule stay in the one place. The standing test is that the replacement property
suppresses the opening event on **both** types — `The_replacement_menu_suppresses_the_opening_event_on_both_new_surfaces`
and `The_replacement_menu_suppresses_the_opening_event_on_a_header_too` — and, beside it, that the
two replacement properties govern their own surface only:
`The_two_replacement_properties_govern_their_own_surface_only`. One property governing both would be
the seam quietly becoming one surface again.

**The unified view raises no header menu, and not for want of a header.** It has two, above its one
pane. It is read-only, so it has neither of the two verbs a header menu is, and an empty list opens
nothing: `The_unified_views_headers_raise_no_menu`. Absent, not empty.

**There is no foreign-header guard, and that is not an oversight.** Phase 1's margin handler is
attached to the *pane*, so it has several possible sources — including a margin this library did not
draw, which it leaves alone rather than answering with the text's menu. A header handler is attached
to the *header*, so it has exactly one source and a fallback branch would be unreachable. What is
worth asserting instead is that the event bubbles, so a right-click on the title inside the header is
a right-click on the header: `A_click_on_the_title_inside_the_header_is_a_click_on_the_header`.

## The menu's icons are the gutter's own marks, on the theme's foreground

Plan 00010 laid out an icon column, left every slot null, and proved the column with a solid square a
test pushed in. Filling it invents nothing: **the copy entries carry the gutter's own arrow and the
entries about a change carry the change-marker margin's own operator for that change's kind.**

The arrow is the gutter's *by construction*. `CopyArrowGlyph` laid its points out and drew them in
one method, which no menu column can reach — there is no `DrawingContext` there — so the points are
now `CopyArrowGlyph.Geometry` and `Draw` calls it. A second set of points tuned separately would
drift the first time either was.

The operators are **strokes rather than text**, which is the one place this departs from the gutter.
The margin chose `+`, `−` and `≠` by weighing them in the *pane* font — 41, 25 and 56 pixels of ink,
against a hyphen's 5 — and a menu is drawn in the host theme's font, so that measurement does not
carry. Drawing them as geometry keeps the same three marks without depending on a font this library
does not choose.

Both follow the inherited `TextElement.Foreground` rather than `DiffBrushes`. The gutter's yellows
and blues carry meaning against the gutter's own background and would be an unexplained second
palette in a host's menu; following the foreground means a theme or variant swap carries the icons
with it, a disabled row greys its icon with its label, and contrast is the host's — already solved
for its own menu text. `An_icon_follows_the_foreground_rather_than_the_gutters_palette` asserts it,
and the change-marker margin's frame is captured in both variants to show it.

**Only the rows with something to show carry one.** Navigate, find, save, revert, *go to this row*
and *hide the overview map* are null, because none has a mark in the vocabulary already on screen
and inventing one would be starting an icon set rather than finishing this one. An unchanged line
has no kind, so its two change entries are present, disabled and unillustrated. A menu where some
rows carry an icon and some do not is exactly the arrangement the reserved column exists for, and
`The_icon_column_is_reserved_whether_or_not_anything_fills_it` is 00010's assertion, unchanged —
what changed is that it is finally exercising something. Its stand-in square moved to an entry the
control leaves null, because a host's own icon still has to land in the same column.

## Folding: go for hiding what matches, and the price is a row projection

The folding spike (`tests/DiffView.Avalonia.Tests/Spike`, `FoldingSpikeTests`, five items) ran
against the same two plain `TextEditor`s and the same padding mechanism as the Phase 1 spike,
because the question was never whether AvaloniaEdit can fold. It ships `FoldingManager`,
`FoldingSection`, `FoldingElementGenerator` and `FoldingMargin`, none of which this library
references. The question was whether a fold can keep two padded panes row-aligned — the same
constraint that forced word wrap off — and the answer differs by direction.

**Beyond Compare's *Show Differences* is feasible and cheap.** Collapsing the same run of
unchanged aligned rows in both panes takes exactly the same height out of each: the extents stay
equal, every surviving pair still shares a row top, rows above the fold do not move and rows below
it move up by the fold on both sides
(`Item1_a_symmetric_fold_of_an_unchanged_run_keeps_both_panes_aligned`). Made asymmetric by one
row, that test fails — the alignment it asserts is real and not a coincidence of equal heights.
*Show Context* is the same mechanism with the run shortened at both ends.

**Its mirror, *Show Same*, is not the same problem wearing a different hat.** A change block that
is lines on one side is *padding* on the other, and padding has no line to collapse: it is height
on the line that follows, not lines of its own. Collapsing the side that has lines moves that pane
alone, by exactly the block
(`Item3_a_change_block_has_no_line_to_collapse_on_the_padded_side`). Hiding what differs therefore
needs `PaddingSpec` to become a function of what is folded rather than of the model alone — a
change to the mechanism plan 00001 built, not an addition beside it. It is out of scope for a first
folding plan and should be said so explicitly rather than discovered in its last phase.

**A fold's boundaries belong to the aligned model, never to a document.** Because padding is height
on a line, a fold that begins at a padded line swallows the padding standing in for rows *above*
it — rows the other side still shows — and the panes diverge by exactly that padding
(`Item2_a_fold_that_starts_at_a_padded_line_swallows_padding_belonging_to_the_rows_above_it`). The
two line ranges are not derivable from either side's line numbers; they are two projections of one
row range.

**The collapse is a text-view primitive, and the folding stack is not wanted.**
`TextView.CollapseLines` writes the height tree directly and returns a `CollapsedLineSection` that
uncollapses, which is what a view option needs. `FoldingManager.Install` would add a `FoldingMargin`
to `TextArea.LeftMargins` and insert its generator at index 0 — "folding only works correctly when
it has highest priority", a claim on the slot `PaddingElementGenerator` occupies. Taking the
primitive and leaving the stack keeps the panes' own margins and generator order untouched
(`Item5_collapsing_is_a_text_view_primitive_that_needs_no_folding_manager`).

**What it costs is the assumption every out-of-pane surface is built on.** In-pane drawing needs
nothing: the line-number margin, the change-marker margin, the background renderer and the search
renderer all walk `TextView.VisualLines` and read `VisualLine.VisualTop`, and the height tree
already answers both under a fold. The connector gutter and the overview map do not — they are fed
`row × DefaultLineHeight` from `SideBySideDiffView`, along with `ViewportStartRow =
VerticalOffset / lineHeight`, and that equation is exactly what a fold breaks: after one, the
division answers the *visible* row and the model row is unreachable from a pixel without asking
what is folded (`Item4_rows_and_pixels_stop_sharing_one_scale_once_anything_is_folded`). A folding
plan is therefore mostly a plan about introducing one row-to-pixel projection and routing those
surfaces through it; the folding itself is the small part.

> **This paragraph's second step is superseded** by §*"Three rows said what Templates measured otherwise"* below, measured on 2026-12-31
> for open item 74: a `Redraw()` ends in `InvalidateMeasure()`, and either alone publishes the extent.
> Left standing as what was believed at the time.

**And the extent is not the height tree.** Collapsing updates `DocumentHeight` at once and leaves
both the visual lines and the published scroll extent stale until a redraw and a measure pass —
the same two steps `PaddingHeightPrimer` takes for the same reason. Two of the spike's assertions
passed vacuously against a stale extent before that was found.

## The placeholder is not phase 3's to add, because a collapse without it throws

Plan 00013 put `CollapseLines` in phase 2 and the placeholder element in phase 3 — "still no UI and
no placeholder — a method and a test". That split is not available, and the plan is not edited:
this is the drift.

`TextView.CreateAndMeasureVisualLines` walks from one visual line to the next with
`nextLine = visualLine.LastDocumentLine.NextLine`, which does **not** skip what is collapsed;
`BuildVisualLine` then throws *"Trying to build visual line from collapsed line"*. The element that
makes one visual line span the whole run is what keeps that walk on a line it can build — which is
exactly what `TextView.CollapseLines` means by "do not call it without providing a corresponding
VisualLineElementGenerator", a sentence that reads like advice until the measure pass reaches the
fold. Collapsing is a height-tree operation; being *hidden* is the generator's doing.

The folding spike did not find this, and the reason is worth keeping: its folds were never in view.
`Item1` folded rows 35–53 with the viewport at the top of a 300 px window showing about fifteen
rows, so the measure pass never walked into the collapsed range — it only ever read `DocumentHeight`
and `GetVisualTopByDocumentLine`, both of which the height tree answers whether or not anything can
be drawn. **A fold that is off screen is not a fold that has been rendered**, and the spike's
verdict stands only because the alignment question it asked is answered by the height tree.

So phase 2 carries `FoldPlaceholderGenerator`: the spanning element, and the two strings it needs.
It is interested in the **end** offset of the line before a collapsed range, where
`PaddingElementGenerator` is interested in a line's start, so the two do not compete for an offset —
except on an empty line, and a run's first line carries no padding by the boundary rule that chose
it. What is left for phase 3 is what the plan wanted it for: click-to-expand, the automation name,
and the test that the two generators compose rather than displace one another.

## A model line index is not an AvaloniaEdit line number

`AlignedRow.LeftLine` and `RightLine` are **0-based** indices into that side's `DiffPane.Lines`;
AvaloniaEdit numbers document lines from **1**. `PaneMetadata` has always undone the offset at its
own boundary (`_lines[lineNumber - 1]`), and `FoldPlan.LinesOf` does the same in the other
direction, which its remarks say out loud because the two numbers are both "the line" in prose and
differ by one in fact.

Getting it wrong is close to invisible: a fold shifted by one collapses the same *number* of lines
on both sides, so the extents still match and every surviving pair still shares a row top — two
panes wrong in the same direction agree with each other. `A_fold_leaves_its_first_line_standing_and_takes_every_line_after_it`
is what catches it, by asserting which lines are left standing rather than how many.

## One option with three values, not a flag and a count

`UnchangedContextRows` is an `int?`: `null` folds nothing, `0` hides every matching row, `n` keeps
`n` rows around every change — Beyond Compare's *Show All*, *Show Differences* and *Show Context*
in one property. A `bool` plus an `int` can express "folding off with three context rows", a state
with no meaning, and a state with no meaning is a state to document, test, and eventually get
wrong. A negative count is coerced to zero rather than kept or thrown on, which is the same
treatment `TabWidth` gets.

The three commands are that one option written three ways, and each is **disabled where it is
already in force**: a menu offering the state you are already in is noise, and this is the one
place the disable-do-not-hide rule reads oddly until you see it — the entries are always present,
and exactly one of the three is always grey.

`ExpandFold` means **the run at the caret**, for the reason plan 00012 gave `GoToChange` and
`SelectBlock`: a pointer verb carries what is under the pointer, and a gesture can only mean where
the caret is. A row behind a placeholder is not on screen and the caret cannot reach it, so the
only run a keyboard can name is the one whose placeholder the caret is on. All four arrive in the
key map **unbound**, which is how a host binds one.

## The folding group is last on every menu that has it, and the map has none

The pane's text menu, both margins and the connector carry the group; the overview map does not.
The map's menu was kept short on purpose by plan 00012 — a navigation surface whose left-click
already does its main verb — and four more entries would double it.

Last rather than beside the navigate group, which is where it first went. Folding is a view option
rather than something done to what is under the pointer, and a group that sits last in one menu
and mid-list in another is a group a host's "insert after this item" has to find twice. The cost is
that the pane's text menu is now about fifteen entries and overflows the height the menu snapshots
capture, so those four frames show a truncated menu with a scroll chevron — flagged rather than
fixed by repainting all six, because a wholesale regeneration is how plan 00008's 8-px header bug
survived two plans.

## The unified view folds, unlike the two verbs plan 00012 gave it nothing for

`CommandOrNull` answers `null` for `GoToChange` and `SelectBlock` there, because the connector and
the map do not exist in that view. Folding is not like them: one pane has runs of matching lines
like any other, and hiding them needs no alignment kept between two of anything. So the unified
view answers all four folding commands, and its runs are computed over `InlineDocument.Lines` with
**no boundary rule at all** — a unified document has no padding to orphan, which `PaneMetadata`
already says by yielding no padded lines for one.

## The placeholder is drawn in a box

The stand-in shares its line with that line's own text, and without an outline the two run
together: *same 1⋯ 19 matching rows hidden* reads as one sentence whose first two words belong to
the file and whose rest belongs to the control. The box — and a leading space, for whatever cannot
see it — separates them, and is the only thing that says the text can be clicked. Drawn from the
run's own foreground rather than a colour of its own, so it follows a theme swap for the same
reason the menu's icons do.

## The English defaults are public, because the neutral resource is generated from them

Plan 00014 named `scripts/gen-strings` and did not name what it would read. `DiffViewStrings.English`
is private, and the three ways to reach it were each worse than exposing it: parsing
`DiffViewStrings.cs` puts a regex over source that will rot; reflecting over a private static needs
the generator to know the field's name; and moving the generator into the test project, where
`InternalsVisibleTo` already reaches, would have made regeneration a side effect of running tests
rather than the *"a tool writes it, a test checks it"* shape `theme-audit` already established here.

So `EnglishDefaults` is a public `IReadOnlyDictionary<string, string>`, and it has a second caller
who is not the generator: a host writing its own resolver can enumerate what there is to cover,
which is otherwise only discoverable by reading 143 constants. This is additive API the plan did not
scope, which is why it is recorded here rather than passed over.

## The satellite step cannot be killed in phase 1, and that is structural

Phase 1's five mutations killed four. The survivor is **`Get` skipping `Translation` entirely** —
deleting the bundled-translation step from the chain fails no test.

This is not a weak test. With no satellite on disk, `Translation` resolves the *neutral* resource,
which the drift gate holds byte-identical to `English`, so removing the step changes no text any
assertion can see. Nothing observable through `Get` distinguishes "the resource answered" from "the
compiled table answered" until the two can disagree, and by construction they cannot until a locale
exists.

What stands in for it meanwhile is `The_neutral_resource_is_embedded_and_resolves`, which builds its
own `ResourceManager` over the same base name and asserts a known key comes back. That catches the
failure actually worth catching here — a wrong base name or an unembedded resx, which would make
every lookup throw `MissingManifestResourceException` and fall through silently, leaving the suite
green over a mechanism that never runs.

**The mutation is kept in the harness rather than removed.** Phase 3 is where it must start being
killed, and a mutation that survives for a reason is worth more than one deleted for tidiness.

## A trimmed publish keeps the neutral resource, and `SatelliteResourceLanguages` waits

The phase-1 canary publishes clean: `dotnet publish src/DiffView.Demo -c Release -r linux-x64
--self-contained true` produces no `IL2xxx`, and
`Bennewitz.Ninja.DiffView.Avalonia.Localization.Strings.resources` is present in the trimmed
`DiffView.Avalonia.dll`. *(That resource is named
`Bennewitz.Ninja.DiffView.Localization.Strings.resources` since plan 00017 moved the namespace; the
verification above is left naming what it actually checked at the time.)* `ResourceManager` over an embedded resource in the same assembly is not the
trim hazard — satellite assemblies are, and there are none yet.

So the `SatelliteResourceLanguages` wiring the plan put in phase 1 moves to **phase 3**: with no
locale files, the property can only restrict a set that is empty, and setting it now would be a
no-op that reads as done.

## Strings are resolved on the UI thread, and the audit says so rather than assuming it

`Culture = null` follows `CultureInfo.CurrentUICulture`, which is per-thread, so the plan asked which
of the 179 call sites are reachable from the diff worker.

**None are.** `DiffView.Core` holds no reference to `DiffViewStrings` at all, and the two `Task.Run`
bodies in each view call only Core delegates — `Builder` and `Searcher`. The region between the
`ConfigureAwait(false)` and the `Dispatcher.UIThread` marshalling formats nothing. The risk is real
and not live, and what would make it live is a future string formatted in a continuation rather than
anything present.

## Borrowed back from ClaudeForge: a locale that was never really translated

`LocalizationParityTests` over in ClaudeForge asserts that no locale's values are *predominantly
identical to English*, which catches a resx copied from the neutral file and never translated. Plan
00014's phase 2 gate did not have that contract and should: it is the exact failure mode of
machine-generated locales, where a model that declines to translate a term quietly returns the
English one, and neither key parity nor placeholder parity notices.

## A locale cannot paste a side word without adding a placeholder, so parity is the sentinel

Plan 00014 phase 2 listed *"the side-word sentinel per locale"* as its own check. It is not one, and
writing it separately would have made it weaker.

`No_string_of_the_library_is_built_by_pasting_a_side_word_into_it` works by redirecting `SideLeft`
and `SideRight` through the resolver to a sentinel and walking every tooltip, which catches *English*
being assembled from parts. A locale file is not assembled — it is a table of finished sentences, so
there is nothing to walk. The way a translator reintroduces the defect is by putting a hole in a
sentence English authors whole: *"Copy this change to the {0} side"* where English has
*"Copy this change to the right side"*.

That is an **added placeholder**, and `PlaceholderMismatches` already fails it — same set comparison,
no special case. `A_locale_that_adds_a_placeholder_is_caught` is the test, and it names plan 00010's
rule so the connection survives. A separate string-matching sentinel would have had to guess at
translated side words in eight languages to find the same thing.

## "A trimmed publish carries the satellites" waits for satellites

Phase 2's list included it. With no locale files there is nothing for the trimmer to keep or drop, so
the assertion can only pass vacuously. It moves to **phase 3**, beside the
`SatelliteResourceLanguages` wiring that moved there for the same reason. Phase 1's canary already
proved the part that does not need a locale: the neutral resource survives a trimmed publish.

## A defect that lands on both sides of a comparison cancels, and a symmetric fixture cannot see it

`An_escaped_brace_is_not_a_placeholder` passed on its first run and survived the mutation that
blinds the placeholder regex to `{{` and `}}`. The fixture was the problem, not the assertion.

It compared English *"use {{0}} to escape"* against a locale *"mit {{0}} maskieren"*. A reader that
does not understand escaping finds `{0}` in **both**, and the sets compare equal — so a correct
reader and a broken one produce the identical verdict. The check under test is a *comparison*, and a
defect applied evenly to both of its inputs is invisible to it by construction.

The fix is an asymmetric fixture: English with the braces escaped, the locale with a live `{0}` in
the same place. Correct behaviour is *no placeholders* against *one*, which is a mismatch; the blind
reader sees one against one and reports agreement. That mutation now dies.

This is the repository's existing rule — *when two implementations would both pass, the fixture is
what is wrong* — arriving through a different door. There the two implementations agreed; here one
implementation is wrong twice and its errors annihilate. **Whenever a test asserts that two things
match, ask what a bug affecting both of them would look like.**

## The eight locales, and what they are and are not evidence of

> **The last sentence's conclusion is superseded**: native review stopped gating the first release on
> 2026-09-18, because blocking a publish on eight volunteers has no end date and
> `DiffViewStrings.Localization` lets a host outrank the library with a resolver of its own. What is
> owed in its place is the caveat where a consumer reads it — `PROGRESS.md` open item 6, and plan
> 00027. Left standing as what was believed at plan 00014. Everything else here holds, the first
> sentence most of all: they are still unread.

Plan 00014 phase 3 ships `de-DE`, `es-ES`, `fr-FR`, `ja-JP`, `ko-KR`, `pt-BR`, `ru-RU`, `zh-CN` —
ClaudeForge's set, so a host localised for one is localised for both. 143 keys each.

**They are machine-generated and have not been read by a speaker of any of the eight languages.**
Every file says so in its header. The parity gate proves each one carries every key, no undeclared
key, and the same placeholder set per key as English; the untranslated share runs 5.6% to 8.4%,
against a threshold of 80%, and the twelve highest are the strings that are the same in every
language — `×`, `Aa`, `.*`, `CR`, `CRLF`, `LF`, `{0} ms`, `+{0} −{1} ~{2}`, the separator-only
`Header.Detail`, and German `L`/`R` sharing initials with English. None of that is evidence about
whether the wording is *right*. `CHANGELOG.md` holds only `[Unreleased]`, so native review gates the
first release rather than this plan.

The resx files are the authored artifact. Their first cut was emitted from a working JSON so that
formatting would match the generated neutral file rather than being hand-typed as XML; the emitter
is deliberately not a repo tool, because keeping it would imply these files are generated and
invite someone to regenerate over a correction.

## Phase 1's surviving mutation dies here, as promised

*"The satellite step cannot be killed in phase 1, and that is structural"* recorded that deleting
`?? Translation(key, culture)` from `Get` failed no test, because with no satellite on disk the
bundled lookup returned the neutral resource — byte-identical to the compiled table by the drift
gate's own design.

Re-run against the shipped locales, that mutation is **KILLED**, by
`LocalizationTests.The_bundled_translation_answers_when_the_library_ships_the_culture` and
`A_partial_resolver_falls_through_to_the_resolved_culture_not_the_machines`. The second is the one
worth having: a resolver answering for Japanese and covering one key of 143 must see the other 142
come back Japanese, never in the machine's language. That is the defect the culture in the
resolver's signature exists to prevent, and it could not be written until a locale existed to
prevent it with.

## The suite is culture-dependent in 94 places, and only 32 of them are defects

> **The arithmetic here is superseded** by §*"The German leg is a gate, and the split it was
> deferred over was 60/34"* below, and the work is done. Left standing as what was believed at plan
> 00014, because the reasoning it drew from the numbers is the reasoning plan 00015 followed.

`HeadlessTestApp` honours `DIFFVIEW_TEST_UI_CULTURE`, and running the whole suite under `de-DE`
fails **94 of 606**. The split matters more than the number:

| | Count | Verdict |
|---|---|---|
| Snapshot tests | 62 | **Correct behaviour.** A committed frame is a picture of English chrome; rendering German changes pixels, and a comparer that tolerated that would be asserting nothing |
| Behavioural assertions of English text | 32 | **Real.** These read a tooltip, a status line or a header and compare it to an English literal without pinning a culture |

**The `de-DE` CI leg the plan called for is therefore not written**, because as a gate over the whole
suite it would be permanently red for a reason that is not a defect, and a permanently red gate is
one nobody reads. What it needs first is for the 62 snapshot tests to pin `en-US` for their own
duration — a frame is English by definition, and saying so in one place is the fix — after which the
remaining 32 become a finite list worth working through, and the leg becomes a gate that means
something.

That is the audit the plan wanted and it is larger than the phase that found it. Recorded here
rather than started, because half of it would be worse than none: the snapshot pinning and the
32 corrections have to land together or the leg cannot go green either way.

## `SatelliteResourceLanguages` names the eight rather than leaving them to discovery

Deferred from phase 1, where it could only have restricted an empty set. It is now
`en;de-DE;es-ES;fr-FR;ja-JP;ko-KR;pt-BR;ru-RU;zh-CN`, matching
`LocaleParityTests.The_shipped_locales_are_exactly_the_declared_set`.

Naming them is the point: a consumer publishing trimmed keeps exactly this set, and a ninth locale
added without a line here would be compiled into a satellite and then silently dropped from the
published output — which renders as English for that culture and nothing anywhere reports it. The
trim canary confirms the current eight survive `dotnet publish -c Release -r linux-x64
--self-contained true`, with no `IL2xxx`.

## The menu width risk was real, aimed at the wrong language, and did not land

Plan 00014 named German as its headline risk — *"German at +30% puts several entries back over"* the
width that forced the menu to be narrowed on 2026-09-10 — and told phase 4 to render `de-DE` and
`ja-JP`. Measured before rendering anything, in East-Asian display columns so a CJK glyph counts two:

| Locale | Widest menu entry | vs English | Entries wider than English's widest |
|---|---|---|---|
| pt-BR | 34 | 117% | 5 |
| es-ES | 34 | 117% | 4 |
| fr-FR | 32 | 110% | 4 |
| de-DE | 29 | **100%** | **0** |
| ru-RU | 29 | 100% | 0 |
| ko-KR | 27 | 93% | 0 |
| ja-JP | 22 | 76% | 0 |
| zh-CN | 20 | 69% | 0 |

**German is the joint-narrowest non-CJK locale, and the two the plan prescribed are among the three
safest.** Rendering them would have proved nothing. The width lands on the Romance languages, where
articles and prepositions stack — *"Copiar a alteração para a esquerda"* against German's
*"Änderung nach rechts kopieren"*.

Part of that is authorship rather than language: German was written tight **because** the plan warned
about it, and pt-BR was not. The lesson worth keeping is not "German is fine" but that **a length
risk named for one language is a length risk for whichever one the translator was least careful
with**, which is not knowable in advance and is why it is measured rather than predicted.

**The risk did not land.** The by-hand pass ran `pt-BR` — the widest, not the prescribed — and the
pane menu renders 403×434 with no truncation, no ellipsis and no wrap, accelerator column intact.
`ja-JP` is 345×456: narrower, and slightly taller because CJK line height is greater. The header
detail line and the status strip fit in both. **No change to any translation is needed**, and the
41-character incident that prompted the warning was about a menu that has since been narrowed, not
about the width available now.

## What a by-hand pass in a locale can and cannot reach

Three of the four surfaces phase 4 named were verified in `pt-BR` and `ja-JP`: the pane context menu,
the header detail line, the status strip.

**The gutter tooltips were not**, and cannot be by this route. `xdotool mousemove` places the pointer
— the cursor is visibly on the line number in the captured frame — but no tooltip appears, because
synthetic motion does not produce the dwell state Avalonia's tooltip service waits on. This is the
same class as §9's existing finding that keyboard accelerators do not work through `xdotool` while
clicks do. Tooltip *text* stays covered by the headless tests and by the placeholder parity gate;
tooltip *layout* in a locale is not covered by anything, and saying so is better than implying the
by-hand pass swept it.

## A host's own menu items stay in the host's language

Incidental confirmation from the `pt-BR` frame worth recording, because it is the extensibility seam
behaving correctly and would read as a bug to anyone who saw it without knowing: the demo's own
*"What did I click?"* entry, added through `PaneContextMenuOpening`, sits in English in the middle of
an otherwise Portuguese menu.

That is right. The library translates what the library owns; an item a host injects carries the
host's text, and the host is responsible for its own localisation. A library that translated a
host's injected header would be guessing at a string it does not own.

## `EditingSnapshotTests` does not show what plan 00015 says it shows

The plan justifies pinning per test rather than per class on the claim that a class-level pin on
`EditingSnapshotTests` *"would turn a defect green"*. Measured while implementing phase 1, it would
not. The class holds **one** test method; its German-leg failure is
`Assert.Contains("Left", …DirtyText)`, an assertion of English text that never said it wanted
English; and the pin is the sanctioned fix for exactly that. A class pin and a method pin are the
same edit there, and neither hides anything.

What that class does show is the plan's *other* claim about it, and the one the phase ordering
rests on: its `Verify` sits behind those assertions, so under `de-DE` the frame has never been
compared at all. **60 is a lower bound, not a list.** The snapshot set cannot be written until the
behavioural half is fixed, which is why phase 2 precedes phase 3.

The granularity survives on a different argument than the plan gave it. A class-level pin is
correct wherever every test in the class is a frame, and blunt for a reason that has nothing to do
with masking: it pins whatever the class gains afterwards too, taking a test out of the leg's reach
before anyone has looked at it. So the set pinned is the set that was measured to need it, and a
class-level application is shorthand used only where the whole class is in that set.

## The pin is a scope, because an ambient one is destroyed by the seam working correctly

One assignment of `DiffViewStrings.Localization` in `HeadlessTestApp` is the obvious implementation
and it recovers **16 of the 94**. `LocalizationTests` assigns the seam directly and calls
`DiffViewStrings.ResetForTesting` in a `finally` — both the seam being exercised as designed — and
because the Avalonia suite is serial by design every test after it in the run order reverts to the
machine's language. The run ends at 78 failures distributed by run order rather than by cause,
which is a worse state than the 94 it started from: it reads as snapshot drift.

`EnglishChromeAttribute` therefore hangs off `DiffViewStrings.Override` and its `IDisposable`,
opened before each test and disposed after it. A scope re-established per test cannot be destroyed
by what a previous test did. `EnglishChromeTests.The_pin_is_re_established_after_a_test_reset_the_seam`
is the test of it, and mutating the attribute to pin once ambiently is what makes it fail.

## An xunit before/after attribute does fire on Avalonia's dispatched test path

Not assumed. `[AvaloniaFact]` and `[AvaloniaTheory]` route the body onto the headless UI thread
through `AvaloniaTestRunner`, and an attribute that silently did not run there would read as a pin
while pinning nothing — the suite green on an English runner and the audit imaginary. Phase 1
applied it to one class and measured: `NavigationSnapshotTests` under `DIFFVIEW_TEST_UI_CULTURE=de-DE`
goes from 2 failed to 0, and removing the attribute from
`EnglishChromeTests.The_pin_reaches_the_body_of_a_headless_test` turns that test red. Five
mutations, five killed.

## The German leg is a gate, and the split it was deferred over was 60/34

Supersedes §*"The suite is culture-dependent in 94 places, and only 32 of them are defects"*, whose
count stands and whose arithmetic does not. That section classified the 94 by **class name**;
re-measured by **failure mode** — a `VerifyException` over a `.png`, or an assertion — it is **60
snapshot and 34 behavioural**. `EditingSnapshotTests` is the class that moves: it is named for its
snapshot and its two failures are an assertion of English text.

The conclusion the section drew from its numbers was right and is what plan 00015 followed. Both
halves landed together, the suite is green under `DIFFVIEW_TEST_UI_CULTURE=de-DE`, and the leg is a
CI job rather than something somebody could choose to run. A failure there that is green everywhere
else means one thing: a test asserted English text without saying it wanted English.

## Pinning repairs the assertion and the frame in one stroke, so the lower bound was benign

Plan 00015 expected phase 2 to uncover snapshot failures that had been hiding: an assertion that
fails stands in front of the `Verify` that follows it, so
`EditingSnapshotTests.The_marks_an_edit_leaves_are_painted_and_named` had never had its frame
compared under the German leg at all. The reasoning was sound and **none surfaced**.

The reason is the shape of the fix rather than luck. The repair for an assertion of English text is
to hold the text at English, and a test whose text is English renders a frame of English chrome —
so the assertion and the capture are repaired by the same line. The leg went 92 → 58 across phase
2, which is exactly the 34 removed and nothing revealed. It would **not** have held had the 34 been
repaired by softening them to resolve the same key on both sides: those assertions would have
passed in German, and the frames behind them would have started failing one phase later, one per
test, looking like snapshot drift.

## `SyntaxSnapshotTests` is the class the granularity rule was written for

The rule — pin what was measured to need it, and use a class-level attribute only as shorthand
where the whole class is in that set — was argued in the plan from `EditingSnapshotTests`, which
turned out to be the wrong example. The right one is `SyntaxSnapshotTests`, and it was found by
counting rather than reading: four of its five cases fail the leg, and the fifth,
`SyntaxSnapshotTests.Syntax_colour_and_the_inserted_fill_compose_on_the_same_row`, passes German
untouched because it is a pixel assertion over a grammar's colours with no chrome in it. So
`SyntaxSnapshotTests.A_colourised_pair_renders_under_the_diff_backgrounds` carries the pin and the
fact does not.

`PresenterSnapshotTests` is the same point from the other end: it never failed, because a presenter
frame carries no chrome text, and it is pinned nowhere.

Twelve classes are pinned whole. The cost of that is named rather than hidden — a class-level pin
also covers every test the class gains afterwards, taking it out of the leg's reach before anyone
has looked at it — and it is accepted because those twelve are frames by construction.

## One leg, one OS

`culture-leg` runs on `ubuntu-latest` only, beside the three-OS `build-and-test` matrix rather than
inside it. The axis under test is the culture; running it across the matrix tests the platform
three times and the culture twice more than necessary, for three times the minutes. The other seven
locales get no leg either: `de-DE` is the canary, and `LocaleParityTests` already holds the rest
structurally — keys, placeholder sets and the side-word sentinel — which is the part a second
culture leg would re-test.

## The review packet is generated and gated, and never edited

The obvious design for a document a translator reviews is a **Correction** column they fill in, and
it does not survive contact with the rest of this repository. A generated document that is also an
input cannot be drift-gated; the moment it is edited there are two spellings of German — one in
`Strings.de-DE.resx` and one in `docs/locale-review/de-DE.md` — and no rule about which wins. The
second is worse than it sounds, because the packet is the one a reviewer remembers signing off.

So the packet is generated, committed, gated and read-only, exactly as the neutral resx is. A
correction goes into the `.resx` against the key in the first column, and
`scripts/gen-locale-review.sh` regenerates. The reviewer works however suits them — a copy, a
comment, a message — and the repository keeps one spelling of each language.

`LocaleReviewTests` reads the committed markdown back rather than re-rendering it, for the reason
`LocalizationTests` reads the committed neutral resx rather than re-running `gen-strings`: a gate
that re-derives its subject from the code that produced it agrees with itself by construction. It
checks content — key, context, placeholders, English, translation — and not layout, because a layout
change is harmless and a content change is the whole risk.

## `Fold.Placeholder` is padded with spaces, and a markdown cell eats them

Found by the gate on its first run over real documents, which is the justification for having
written it. Two strings are padded deliberately — `" ⋯ {0} matching rows hidden "` and its
one-row sibling — because the placeholder is drawn as a pill in the gutter and the spaces are the
gap around it. Every markdown renderer trims a table cell, so the first eight documents showed a
string that was **not** the string.

The failure that would have followed is quiet and complete: a translator reads the trimmed string,
returns a good translation of it without the padding, the parity gate passes it — placeholders and
keys are all correct — and folds render flush against the gutter in eight languages with nothing
anywhere reporting it.

Leading and trailing spaces therefore render as `␣` (U+2423), the preamble says what the marker
means, and the generator refuses a string that already contains one so the marker can never be
ambiguous. Spaces *inside* a string are left alone, where nothing is lost and a row full of markers
would be unreadable.

## Accounting for the placeholders was a proxy; standing alone is the rule

Plan 00016 phase 1 repaired nine summaries against a criterion it could state as a test — the
placeholders named in the summary must equal the placeholders in the string — and phase 3 found
four more that pass it and still fail what the plan actually asks for. *"The same, rightwards."*
accounts for every one of its zero placeholders, and tells a reviewer meeting that key as a single
row absolutely nothing.

The criterion was never the goal. The goal is that a row can be judged without reading the row above
it, which is what a table of 143 rows sorted by key name does to prose written top to bottom in a
source file. Both are now enforced —
`StringCatalogueTests.No_summary_leans_on_the_key_above_it` is the second gate — and the general
lesson is worth keeping: **a criterion chosen because it is checkable is a proxy, and the proxy
passing is not the goal being met.**

## `Bennewitz.Ninja.DiffView`, because the segment that collided was `Avalonia`

The rename was asked for as `Bennewitz.Ninja.Avalonia.DiffView`, to group the library under the
platform, and with a question attached: how to handle a namespace and a type both called `DiffView`.

**That collision does not exist.** There is no type named `DiffView` — the controls are
`SideBySideDiffView` and `InlineDiffView`, and the seven `DiffView*` types are all suffixed. The
decision was to keep it that way, which is also what keeps `Bennewitz.Ninja.DiffView` safe as a
namespace: the guidance against naming a type after its containing namespace only bites when someone
creates the type.

**A different collision was already live.** A probe compiled against the library on 2026-09-14:

```
error CS0234: The type or namespace name 'Media' does not exist in
the namespace 'Bennewitz.Ninja.DiffView.Avalonia'
```

C# resolves the first identifier of a qualified name by walking outward through enclosing namespaces
before it reaches global, so inside `Bennewitz.Ninja.DiffView.Avalonia` the name `Avalonia` found
**us** first. The tree already carried the scar: `DiffCommand`'s documentation needed
`<see cref="global::Avalonia.Input.KeyBinding"/>`, and the `global::` was load-bearing rather than
stylistic.

The proposed root would have made that worse in two ways. It promotes the shadow from this library's
tree to **every `Bennewitz.Ninja.*` sibling**, so a future Avalonia library under the same root
inherits it. And it forces `DiffView.Core` — *"No UI dependency"*, by design and by its own
description — either under an `Avalonia` namespace it would be lying about, or into a second tree,
splitting one library across two roots.

Dropping the segment entirely solves both. The platform is carried by the **assembly and package**
name, `DiffView.Avalonia`, which is where a consumer looks for it; `Directory.Build.props` already
says assembly names stay unprefixed, so assembly ≠ namespace was the existing convention rather than
a new inconsistency. `DiffView.Core` becomes a natural child at `Bennewitz.Ninja.DiffView.Core`.

Nothing was released — no package, no version tag, `CHANGELOG.md` at `[Unreleased]` — so a change
that breaks every consumer's `using` cost nothing. It would not have stayed free.

## The tests had to move too, and it is the easy half to skip

Leaving the suite at `Bennewitz.Ninja.DiffView.Avalonia.Tests` would have kept
`Bennewitz.Ninja.DiffView.Avalonia` in existence as a **test-only** namespace, and every test file
would have gone on shadowing `Avalonia` exactly as before. The goal was never a tidier public
surface; it was that the segment stops existing. Both projects therefore carry an explicit
`RootNamespace` that deviates from the repository convention, with the reason written at the point
of deviation, because the convention is what produced the shadow.

## The name took six forms and only one of them was a `namespace` line

The sweep rewrote 201 occurrences across 158 files, and the namespace declarations were the easy
part. The others: two `RootNamespace` overrides; four `x:Class` and four `xmlns:dv="using:…"` in
XAML; the `F:` documentation-comment prefix in `Summaries` and `scripts/gen-locale-review.cs`; two
`"using:…"` entries in `theme-audit.json`, whose report then had to be regenerated; and the
`ResourceManager` base name in `DiffViewStrings`.

That last one is the only form that fails **silently** — the embedded resource's logical name
derives from `RootNamespace`, and a base name that no longer matches makes every locale fall back to
English with nothing thrown.
`LocalizationTests.The_bundled_translation_answers_when_the_library_ships_the_culture` is the guard
on it, and its existing green is what made a mechanical sweep safe to do at all.

`InternalsVisibleTo` and every `avares://` URI name **assemblies**, not namespaces, and were checked
rather than assumed.

Order mattered once: `Bennewitz.Ninja.DiffView.Avalonia` is a prefix of
`Bennewitz.Ninja.DiffView.Avalonia.Tests`, so the longer name was rewritten first. The other order
lands the tests on the correct namespace by luck, and nothing would have reported the difference.

## The guard's naive form fails on generated code, and correctly

`NamespaceConventionTests` asserts that no namespace carries a segment matching the root namespace of
a referenced assembly — against the real reference graph rather than against the word *Avalonia*,
because the defect is the shape and a future `.Media` or `.Controls` segment is the same bug with a
different spelling.

Its first run reported `CompiledAvaloniaXaml`, which the Avalonia XAML compiler emits into this
assembly and which Avalonia also ships. **Not a collision**: that namespace is generated, cannot be
renamed, and never encloses a line of our source, so nothing we write resolves through it. The rule
therefore looks only at namespaces under the repository's own prefix — which makes the scoping a
claim in its own right, and
`NamespaceConventionTests.Everything_outside_the_repository_prefix_is_generated` is the test of it:
if a root namespace ever appears that is neither ours nor known tool output, the shadowing test has
stopped looking at all the code it says it does.

The other half is not a test. `DiffCommand`'s `global::` was **deleted**, so the cref reaches the
framework on its own — and re-creating the old namespace anywhere in the library now fails the build
at that exact line with `CS1574`, which the phase's mutation harness confirms.

## Package ids carry `Bennewitz.Ninja.`; assembly names do not

`PackageId` defaults to `AssemblyName`, so `DiffView.Avalonia` and `DiffView.Core` would have
published unprefixed while every other package this author owns is `Bennewitz.Ninja.*`. Both
projects now name the id explicitly, as `src/ThemeAudit` already did.

The split is deliberate and is not an inconsistency. `Directory.Build.props` says *"assembly names
stay unprefixed"* — that is a rule about **assemblies**. A package id is a global identifier in a
public namespace shared with everyone, and it takes the prefix for the same reason the assembly does
not. The platform stays in both: assembly `DiffView.Avalonia`, package
`Bennewitz.Ninja.DiffView.Avalonia`.

Checked against NuGet.org on 2026-09-14, which needs no credentials — the registration API is public
and reading it sends nothing. Three packages are published, all owned by `JanusMael`:
`Bennewitz.Ninja.AutoVersioning` (which this repository consumes), `Bennewitz.Ninja.FileServer` and
`Bennewitz.Ninja.Chisel`. **Every id this repository might publish is unclaimed**, prefixed and
unprefixed alike, so the choice was free rather than forced.

`Bennewitz.Ninja.ThemeAudit` is also unpublished, and that is consistent rather than an oversight:
`NuGet.config` maps that exact id to the sibling `../nuget-local` feed, and the README's
`dotnet tool install` line is an install *from that feed* after `scripts/pack-theme-audit.sh`. The
id is available if it is ever wanted on nuget.org.

The source mapping was checked for the obvious trap and does not have it: the local feed is matched
by `LayeredEditors.*` and the one exact id, **not** by a `Bennewitz.Ninja.*` wildcard, so renaming
these two ids cannot reroute `Bennewitz.Ninja.AutoVersioning` away from nuget.org.

## What the first `dotnet pack` exposed, and left for the release

`dotnet pack -c Release` produces all three packages cleanly, the project reference becomes a
dependency on `Bennewitz.Ninja.DiffView.Core`, and all eight satellite assemblies and the XML
documentation are in `lib/net10.0/`. Three things in the metadata are wrong or missing, and they
belong to the release rather than to a change about ids:

| | |
|---|---|
| `<authors>DiffView.Avalonia</authors>` | Defaulted from `AssemblyName`. The published packages author as *Brian Bennewitz* — except `Chisel`, which says *Bennewitz.Ninja*, so there is an existing inconsistency to settle at the same time |
| `<version>1.0.0</version>` | The three published packages carry a date-shaped version from `Bennewitz.Ninja.AutoVersioning`, which this repository already references — but `GenerateAutoVersionedAssemblyInfo` stamps assembly attributes, not `PackageVersion`, so a pack today would publish `1.0.0` |
| No licence, project URL, readme, tags, or repository URL | Only `<repository commit="…">` is emitted. nuget.org will warn on most of these, and a package with no licence expression is one nobody's compliance team can take |

## MIT, and the file and the expression are checked against each other

There was no `LICENSE` file in the repository at all, which is a thing nobody notices until a
package is in front of someone's compliance review and the answer is *"unlicensed"*. MIT, matching
ClaudeForge, over a repository whose `THIRD-PARTY-NOTICES.md` already records what was read or
adapted and from where.

The licence is stated **twice** — as `PackageLicenseExpression` in `Directory.Build.props` and as the
file itself — and nothing in the toolchain compares the two. A repository can declare MIT and ship
Apache without a murmur, so `PackagingTests.The_licence_the_packages_declare_is_the_one_in_the_repository`
does the comparing.

## The tag is the version, and `/p:Version=` goes to both build and pack

`Bennewitz.Ninja.AutoVersioning` stamps the assembly attributes with a caldate computed at build
time and accepts a `PublicVersion` it records as metadata. **It does not set `PackageVersion`.** The
package version comes from the git tag, as it does in this author's other repositories: a push of
`v2026.3.914` matches `v*.*.*`, the job strips the `v`, and `/p:Version=` carries `2026.3.914`
through.

It goes to **both** steps. `dotnet pack --no-build` reuses what the build produced, so a version
passed to one and not the other packs the wrong thing quietly —
`PackagingTests.The_release_workflow_carries_the_tag_version_into_build_and_pack` counts both.

The caldate is `YYYY.Q.MDD`: year, **quarter**, then month and day run together. AutoVersioning's
documentation gives a build on 2026-04-29 at 14:35 as `2026.2.429.1435` and the package form drops
the time. `Bennewitz.Ninja.AutoVersioning` 2026.3.914 and `Bennewitz.Ninja.Chisel` 2026.3.819 both
decode; **`Bennewitz.Ninja.FileServer` 2026.9.2 does not**, because there is no quarter 9. The scheme
is not uniform across this author's repositories and DiffView follows the two that agree.

**A consequence, named rather than fixed:** the package version is a tag a human writes and the
assembly caldate is computed from build time, so tagging on a different day than the build makes
them disagree. That is already true of the other packages. The tag is what nuget.org shows.

## The push names its packages, and a test reads the YAML

`dotnet pack` over this solution produces **three** packages, because `src/ThemeAudit` is packable.
It is local-feed-only by design — `NuGet.config` maps that exact id to `../nuget-local` and the
README installs it from there — and the workflow this one was modelled on pushes
`./packages/Release/*.nupkg`.

Copying that glob would have published `Bennewitz.Ninja.ThemeAudit` to nuget.org on the first
release. A published id cannot be withdrawn, only unlisted. So the push names its two packages and
`PackagingTests.The_release_workflow_names_the_packages_it_pushes` fails if the glob ever returns.

Asserting things about YAML is not this repository's habit, and the asymmetry is what justifies it:
the failure is silent, instant and permanent, against twenty lines of test. The test drops comment
lines before searching, because the comment above the push step explains the very glob it forbids —
a detail that would otherwise have made the test fail on its own documentation.

## Trusted Publishing, and the filename it is married to

`NuGet/login@v1` exchanges the job's GitHub OIDC token for a short-lived nuget.org key, so there is
no long-lived `NUGET_API_KEY` to store, leak or rotate — only a `NUGET_USER` repository secret.

**Superseded 2026-09-24 — it is a repository variable.** `release.yml` reads `vars.NUGET_USER`, as every
repository here does, and the secret that stood in for it from 2026-09-20 is deleted; `PROGRESS.md` says why. The
README went on saying secret until 2026-11-06.

The cost is a coupling that fails in an unhelpful direction: the nuget.org policy names **owner,
repository and workflow filename**, so renaming `release.yml` later breaks publishing with an
authentication error that never mentions filenames. The warning sits at the top of the file, where
somebody renaming it will read it.

`--skip-duplicate` is kept, because it makes a re-run safe. It also means **a green job is not proof
that this run published anything**, which is worth knowing before reading one as a receipt.

## Written dormant, on purpose

There is no remote, so none of this has run. That was the decision rather than an oversight: the
workflow, the licence and the metadata are cheapest to get wrong now, when getting them wrong costs
a commit instead of a permanent package. The first real run will be the first real run, and
`workflow_dispatch` exists so it need not also be a tag push.

## A status auto-clear on the real clock aborts the test host, about one run in ten

Plan 00019's quickstart gate drives a `SideBySideDiffView` loaded from the guide's own markup, and
it was the first Avalonia test here to leave a **real** timer armed — every other one goes through
`CompositeHost`, which installs a `FakeTimeProvider`. A successful build posts a status message, and
`StatusKind.Success` schedules an auto-clear. On `TimeProvider.System` that timer outlives the test.

When it fires, it lands on a thread-pool thread and `StatusController.DispatchToUiThread` asks
`Dispatcher.UIThread.CheckAccess()`, which answers **true** — the headless dispatcher runs the UI
loop on a pooled thread, and by then that thread has been handed back. So the action is invoked
inline rather than posted, `DiffStatusStrip.State` fails `VerifyAccess` inside `SetValue`, and the
exception escapes on a thread-pool thread: unhandled, process aborted, exit 134, mid-suite.

Measured before it was understood, because the symptom is easy to misread: the runner prints
**`Test run summary: Failed!` with `failed: 0`** and a total short of the full count, so a grep for
failing tests finds nothing and the run looks green. Two crashes in eighteen runs with the gate as
first written; zero in ten with it removed; one more in ten after it was restored, which is what
produced the stack.

**The repair here was the test**, which now uses the same hand-advanced clock as everything else —
but the first attempt at that repair did not work, and the reason is the part worth keeping.
`StatusController` is built **lazily, on the first touch of `Status`**, capturing whatever
`TimeProvider` reads at that moment, and applying the template is one such touch. Assigning the
clock after `Window.Show()` therefore compiles, reads as correct, and changes nothing; the crash
came back at the same rate. The property's own summary says *"set it before the first build"*, which
is looser than the truth — it must be set before the template applies. The test now asserts
`FakeTimeProvider.ActiveTimers` is non-zero after the build, because the failure mode of getting
this wrong is not a red test but a process abort in one full-suite run out of ten, hours later.

The trigger that made a latent problem visible was unrelated and worth noting on its own: the
package-readme gate shells out to `dotnet pack`, which parks the Avalonia test thread for a couple of
seconds and gives a pending real-clock timer room to come due. Removing that test made the crash
disappear for ten runs, which nearly bought the wrong conclusion — that the pack test was at fault.

The finding underneath it is not repaired: `DispatchToUiThread`'s `try`/`catch` covers only the
`Post` branch, and the inline `action()` above it is unguarded, so any `VerifyAccess` failure on
that path is a process abort rather than a dropped status update.

**Superseded 2026-09-15 — this is measured, and it is headless-only.** The paragraph that stood here
said *"very likely test-host-only, but 'very likely' is carrying the whole load"*. A probe settled it
in one run:

| Probe, on the headless UI thread | Result |
|---|---|
| `Thread.CurrentThread.IsThreadPoolThread` | **True** |
| `Thread.CurrentThread.Name` | **`.NET TP Worker`** |
| `Dispatcher.UIThread.CheckAccess()` from a fresh pool thread | False |

**The headless host runs Avalonia's UI loop on a thread-pool thread.** It is handed back when the
test ends, a later timer callback can land on that same thread, and `CheckAccess()` — which compares
thread identity — answers true for a thread whose dispatcher state has moved on. A desktop
application runs a dedicated, non-pool UI thread, so a timer callback is never on it,
`CheckAccess()` is always false, and the call always posts.

So the inline path is **not reachable in production**, and the same argument retires it at the other
four `CheckAccess()` sites — `Complete` and `CompleteFind` on both views — which have the identical
shape and sit on hotter paths. **Closed as won't-fix**: changing shipped code to harden a test host
is the wrong trade, and plan 00019's test fix already closes the path that reached it.

What the same review did turn up is a defect that *does* reach a consumer, and that would
incidentally have prevented the abort: **nothing ever disposes `StatusController`**. See the section
below.

## Nothing releases the status controller, and a closed view is reachable for ten seconds

Both views build `StatusController` lazily — `SideBySideDiffView.cs:931`, `InlineDiffView.cs:689` —
and neither ever releases it. There is no `_status?.Dispose()` anywhere in `src/`, and neither view
overrides any attach or detach method at all.

A success message arms a 6-second auto-clear, a warning a 10-second one. Until it fires, the timer
holds its callback, which holds the controller, which holds a `Changed` subscription to the view: a
**detached or closed view stays reachable from the timer queue for up to ten seconds**, and the
callback then mutates a status strip nobody is looking at.

The repair is two lines and one trap. `Dispose()` latches `_disposed`, and `Set` does
`ObjectDisposedException.ThrowIf(_disposed, this)` — so disposing *alone* breaks every view that
comes back: a tab switch, a virtualized list, a reparent. The release must therefore be
`_status?.Dispose(); _status = null;`, where the **null** hands the next `Status` access to the
existing lazy getter, which builds a fresh controller and re-subscribes `Changed`.

Decided 2026-09-15; the plan is `plans/00020-the-timer-that-outlived-the-view.md`.

**Extended 2026-09-15 — two lines were necessary and not sufficient.** Applying exactly the
release above and measuring it showed the timer coming back, because `UpdateStrip` ended in a
call to the lazy `Status` getter. See §*"The release was necessary and not sufficient"* below.

## The guide is the package readme, and the file lives outside both projects

`PackageReadmeFile` is `hosting-diffview.md` on both packable projects — the hosting guide itself,
not a second consumer-facing document kept in step with it. Plan 00018 left the property unset for
exactly that reason and handed it here.

The guide sits at `docs/`, outside both project directories, so the property alone packs nothing and
`dotnet pack` fails on a readme it cannot find — the `LayeredEditors.Avalonia.Diagnostics` failure
recorded further up this file. A `None Include="$(RepoRoot)docs/hosting-diffview.md" Pack="true"
PackagePath="\"` item is what actually carries it, and `PackageReadmeFile` names the file as it
appears **inside** the package, which is why it carries no directory.

`src/ThemeAudit` is packable too and deliberately carries no readme, being local-feed-only, so this
is not in `PackagingTests`' shared `Required` list. It has its own pair of tests, one of which packs
both projects for real and reads the readme back out of the `.nupkg`, because what the nuspec ends
up saying is the thing nuget.org acts on.

## The release was necessary and not sufficient, because `UpdateStrip` called the lazy getter

The section above decided the repair and called it two lines. A step-back review applied exactly
those two lines to `SideBySideDiffView` and measured what they bought:

| Probe, with `_status?.Dispose(); _status = null;` in `OnDetachedFromVisualTree` | Result |
|---|---|
| Post a success, detach | `ActiveTimers=0` — the release works at the instant of detach |
| …then flip `IgnoreCase` and post another message | **`ActiveTimers=2`** |
| Detach first, then let a build land | `0` → **`ActiveTimers=1`**, text `Compared 33 rows in 0 ms` |

`UpdateStrip()` ended with `StatusController status = Status;` — the **lazy getter** — at
`SideBySideDiffView.cs:2956` and `InlineDiffView.cs:1665`, with 19 and 15 call sites feeding it.
So the null was not a release at all but a deferral: the next strip refresh built a fresh
controller, re-subscribed `Changed`, and the next message armed a timer on a view that would never
detach again.

**`UpdateStrip` now reads the field.** With no controller the getter would have built one whose
`Text` is null, `Kind` is `None` and `IsDismissible` is false — exactly what the null-coalescing
form writes — so nothing visible changes and all 34 paths close at once.

The lesson generalises past this fix: **a lazy getter is a write, and reading one in a teardown
path undoes the teardown.** The four tests the plan's second draft proposed all passed against the
leaking version, because every one of them stopped measuring at the instant of detach.

## What the release cannot reach: `Set` arms its timer after it raises `Changed`

Zero armed timers on a detached view is not reachable from the detach hook, and the reason is an
ordering inside `StatusController.Set`:

```csharp
CancelPendingClear();
Apply(...);                                    // Changed fires here
TimeSpan? clearAfter = Kind switch { ... };
if (clearAfter is { } delay) { ...CreateTimer... }   // armed here, afterwards
```

Anything driven by `Changed` — a hook that re-released while detached was the obvious next idea —
runs *before* the arm and cancels nothing. Reaching zero therefore means gating all 24 `Set…` call
sites or changing `StatusController` itself, and both are larger than the defect.

**So the residue is accepted and bounded rather than engineered away.** Work started before a
detach and landing after it — a build completing is the reachable case — arms one timer of at most
ten seconds, which then fires and unroots itself. That is the *same* bound the defect always had:
the retention was never unbounded, and saying otherwise oversells the repair. What the repair
actually buys is that the ordinary path no longer retains at all, and that a control no longer
writes to a strip belonging to a view that has left the tree.

`A_build_that_completes_after_detach_arms_one_timer_and_it_drains`, on both views, asserts the bound
rather than zero: exactly one timer, and none after the clock advances past the delay. Two
mutations exist for it alone — a success outlasting the advance, and two timers armed per message —
because a bound nothing can violate is not a test.

**It reached a test host again on 2026-10-30, through the demo's window.** `DemoMenuTests`, from item 19,
showed the demo's window with no clock on its views and closed it without waiting for the build the demo
starts on `Opened`, so that build was the reachable case above, on the real clock. A probe of the test's
lifecycle read the editor's status as absent at the close and, once the queue had run, as a success on
`SystemTimeProvider` with its auto-clear armed. A full Windows run aborted mid-suite with the stack plan
00019 recorded, `DiffStatusStrip.State` failing `VerifyAccess` under `StatusController.DispatchToUiThread`,
and `Failed!` over `failed: 0`. The residue stays accepted. What closes this is the rule the suite kept only
through its hosts, now said in `AGENTS.md` §5: a test opening a window of its own puts the views in it on the
hand-advanced clock before the window shows. `DemoMenuTests` does now, and so do the three other tests that
open the demo's window: `DemoViewTests` had no clock on any view, `DemoActionLogTests` none on the viewer, and
`SmokeSnapshotTests` none at all, which was safe only while no frame failed before its close.

## `ScrollSync` was already released, and the question should not have been open

Plan 00020's draft listed `ScrollSync` as `IDisposable` and unchecked, and offered the answer as a
finding for this file. There is nothing to record: `SideBySideDiffView.cs:3130` ends `DetachParts()`
with `_sync?.Dispose(); _sync = null;` — the same idiom the plan proposed for `_status`, already in
the same file.

Worth keeping is why `DetachParts()` was nonetheless the wrong home for the status release, since it
is a reviewer's first guess. It runs from `OnApplyTemplate` only (`:1172`), and the template is
**not** re-applied when a control is re-attached — measured, `attached=2` with `templated=1` across
a detach and re-attach cycle. A release living there would fire once and never again.

## Applying the template no longer builds the status controller

Plan 00019 recorded that `StatusController` is built lazily on the first touch of `Status`, and that
applying the template is such a touch — which is why `TimeProvider` had to be assigned before
`Window.Show()`, and why assigning it afterwards compiled, read as correct and changed nothing.

The first half of that is no longer true. `UpdateStrip` was the toucher, and it now reads the field,
so the controller is built on the first `Set…` instead. **The guidance stands and the trap is
gone**: before `Show()` is still the safe order, and it is no longer the only order that works. The
note in `TimeProvider`'s own summary is left as written, because a rule that is merely no longer
load-bearing is worse to delete than to keep.

## A detach clears a failure, and `Status` hands out one instance per attach

Two consequences of the release that are decided here rather than discovered by a consumer.

**`Dispose()` calls `Apply(null, StatusKind.None)` unconditionally**, so a detach clears every kind,
including `StatusKind.Failure` — documented as *"sticks until dismissed or replaced"* — and
`StatusKind.State`. The plan's second draft justified the loss as *"correct for a message that was
going to clear itself in six seconds"*, which is true of `Success` and `Warning` and false of the one
kind that exists to persist: a user who tabs away from a failed diff and back now finds empty panes
and no error text. Accepted, because preserving a message across a disposal reintroduces exactly the
ownership the release exists to remove, and because the failure path re-runs on the next build.

**`Status` returned one instance for the life of the view and now returns one per attach.** The
signature does not move, so this is invisible to a compiler and to `PackagingTests` alike. A host
that stored the reference meets `ObjectDisposedException` from `Set`; a host that set
`SuccessAutoClearDelay` or subscribed to `Changed` loses both **silently** on the next tab switch.
Nothing in this repository does either — the hosting guide never names `Status`, and the demo calls
it inline — so the repair is a sentence on the property's summary, added in the same commit, on the
principle that a package id is permanent once published and the cheapest time to say this is before
the first push.

## A code write outranks a style for the life of the control, so the banner's toggle is a pseudo-class

Plan 00022's first draft said all three new chrome toggles could follow `ShowMinimap`: a
`StyledProperty` driving `IsVisible` on the template part, wired on both paths. Two of them can. The
banner cannot, and the reason is not visible from reading the source.

**Only the banner's visibility is style-driven.** `PART_Headers` and `PART_StatusStrip` have no
`IsVisible` setter in any style in either theme. `PART_Banner` has one per banner kind, selected by
the `:banner-none`, `:banner-error`, `:banner-degraded` and `:banner-identical` pseudo-classes that
`UpdatePseudoClasses` writes.

**Avalonia's value priority is what settles it.** A write from code lands at `LocalValue`; a style
setter lands at `StyleTrigger`; `LocalValue` wins and keeps winning. So a banner hidden from code and
then shown from code never returns to style control, and the next build with nothing to say leaves an
empty banner on screen — permanently, for the life of the control, not for a frame. Measured with the
first draft's mechanism applied:

| Step | Result |
|---|---|
| Toggle off, then on, then let the model go quiet | `BannerKind=None`, `IsVisible=True`, priority `LocalValue`, height 28 |

**So `ShowBanner` joins the class that already owns the rule** — one disjunct,
`BannerKind == DiffBannerKind.None || !ShowBanner`. Measured on a banner that has something to say:
showing at 525, suppressed at 554, permitted again at 525. It composes in both directions, needs no
template part, no style and no `axaml` edit, and has **no two-path problem at all**, because a
pseudo-class lives on the control rather than on a part — a host setting it before the template
applies is already correct.

The cost is that `:banner-none` now means *not shown* rather than *nothing to say*. `AGENTS.md` §6
carries that, and `UpdatePseudoClasses` is the only writer on either view.

**The margin was one test.** The mutation harness puts the banner back on the rejected mechanism and
exactly one of fifteen tests notices — `A_permitted_banner_with_nothing_to_say_stays_hidden`. The
other fourteen pass against a design that strands an empty banner on screen.

## A hidden part goes on reporting the size it had

Measured while writing plan 00022's tests, and general: Avalonia does not re-arrange an invisible
control, so `Bounds` on a hidden part is whatever it was when it was last laid out — 22 for the
headers grid, 23 for the status strip, 29 for the banner.

**A test that asserts a hidden part is not drawn by reading that part's own bounds passes for a
correct implementation and a broken one alike.** Assert `IsVisible` on the part and the arithmetic on
the *survivors*: the panes' height, which grows by what the part gave up and returns to its baseline
when the part comes back. `MinimapLaneTests` already did this for the map; `ChromeToggleTests` does
it for the other three.

## Plan 00021 phase 1: what the controller actually moved, against what the plan said

The plan quotes **2,785 lines** as the shared half. That number is right for the shape it was
measured on and wrong for the shape that was built. The spike measured a **base class**, where the
53 property registrations and their 53 public CLR wrappers move *up* with everything else. Under the
controller they do not move at all: they are `SideBySideDiffView`'s public surface, gated at 307, and
a controller is not a control.

Measured on the branch, by the same tool that produced the split (`~/c/cl/scratch/DiffView/split.py`,
110 members named in `move-list.txt`):

| | Lines |
|---|---|
| `SideBySideDiffView` before | 4,297 |
| `SideBySideDiffView` after | 2,945 |
| `DiffBuildController` | 1,872 |
| `IDiffSurface` | 111 |

**1,226 lines were cut and pasted verbatim.** The controller is larger than that because it also
carries the state region — the accessors for the 14 direct properties whose storage moved and the 23
styled properties it reads back — and the lifecycle members the control used to hold inline
(`ApplyTemplate`, `Initialize`, `OnPropertyChanged`, `OnDetached`). The sum of the two files exceeds
the original by roughly 630 lines, which is the seam, the forwarders and their documentation. The
plan's claim that the controller **rewrites less** than an extension block holds; its line figure
does not, and this is the record of that.

## The variation points are eleven, not ten

The plan names ten and the compiler found an eleventh: **`OnFoldsChanged`**. `RefreshFolds` calls
`RaiseFoldingCanExecuteChanged`, which touches `_showAllRows`, `_showDifferencesOnly`, `_showContext`
and `_expandFold` — four `DelegateCommand`s that are the surface's own public API, exactly as the
four navigation commands behind point 6 are. It cannot fold into point 6: a fold moves no change and
a change moves no fold, and the two fire from different places.

`IDiffSurface` is therefore **17 members**: three re-exposures, eleven variation points, three event
raises. The plan said ~15.

The three re-exposures are also not quite the three the plan named. `InvalidateVisual` needs no
member of its own — it is public on `Visual` and reachable through `Control`, the accessor that
gives the controller `GetValue`, `SetCurrentValue` and the resources. `PseudoClasses` and
`SetAndRaise` are genuinely protected and do need one each.

## Phase 1 branched from `b768766`, not the `bf4b14f` the plan names

The plan's Conventions section names `bf4b14f` as the base. `main` had moved six commits past it by
the time phase 1 started, and one of those six is `aa090b3` — plan 00023 phase 1, `catch-crash`,
which the same Conventions paragraph says **lands first** precisely so a false green cannot hide
inside a move this size. Branching from the named hash would have excluded the thing the plan asked
for. Branched from `b768766`, which contains `bf4b14f`.

## A public member cannot name an internal type, so the gate does not pretend to check it

`SurfaceGateTests` was written with two assertions about leaking and ships with one. The second —
that `DiffBuildController` never appears in a public signature — cannot fail: a public member
returning an internal type is **CS0050**, and one taking it is CS0051. This was found by mutation,
not by reading: `public DiffBuildController Leaked => _controller;` never reached a test runner.

The same mutation pass killed a second false assumption. `public RowProjection ApplyFolds(...)` was
the first candidate for proving the surface dump can go red, and it is also CS0050 — `RowProjection`
is internal. A mutation that adds a documented public member of a public type
(`public int LeakedRowCount => 0;`) is the one that compiles, and it kills the gate. Under
`-warnaserror` with `GenerateDocumentationFile`, a mutation that adds a public member must carry a
doc comment or it fails as CS1591 instead, which is the compiler talking and not the test.

What survives is the assertion that earns its place: every `IDiffSurface` member is implemented
**explicitly**, checked through `GetInterfaceMap` and `IsPrivate` rather than by looking for names.
Looking for names would have been wrong as well as weak — `IsDirty` and `IsEdited` are public verbs
of the editor that the seam deliberately reuses.

## `OnSourceReplaced` is called before the document is assigned, and that ordering is the contract

The controller owns `_leftDocument` and `_rightDocument`; the editor owns the four handlers on them
and the per-side editing state. The seam call comes **first**, while the fields still hold the
outgoing documents — that is the only moment the editor can take its handlers off them. The new
document is passed in so the editor can put its handlers on, and the controller assigns the field
immediately afterwards.

The stamp of the file on disk is not passed. The editor reads `LeftSource` / `RightSource` itself,
which are already the new values: `OnSourceChanged` runs off the property-change path, so the styled
property has been written by the time anything is notified.

**Superseded 2026-12-16.** The call is two: `OnSourceAssigned`, as the source is assigned, and `OnDocumentReplaced`, as
the document follows it, which may be later: *The host's last assignment wins, and a view finishes speaking first*.

## The repository is `Bennewitz.Ninja.DiffView`, not `DiffView`

Plan 00018 named `https://github.com/JanusMael/DiffView` and the metadata carried it. The repository
created on 2026-09-18 is **`Bennewitz.Ninja.DiffView`**, and `PackageProjectUrl` / `RepositoryUrl`
follow it. The plan is frozen and keeps the old URL; this is the record.

The convention is the author's own, read off the published packages rather than asserted:

| Package | Repository |
|---|---|
| `Bennewitz.Ninja.AutoVersioning` | `JanusMael/Bennewitz.Ninja.AutoVersioning` |
| `Bennewitz.Ninja.FileServer` | `JanusMael/Bennewitz.Ninja.FileServer` |
| `Bennewitz.Ninja.Chisel` | `JanusMael/chisel` |

Two of three name the repository after the full package id. `chisel` is the outlier, and it is the
same package whose `Authors` field reads `Bennewitz.Ninja` where the other two read
`Brian Bennewitz` — a stray, not a second convention.

**Not `Bennewitz.Ninja.DiffView.Avalonia`,** even though that is the id a consumer installs. This
repository ships **two** packages and `Bennewitz.Ninja.DiffView.Core` is platform-neutral: it
depends on DiffPlex and `Microsoft.Extensions.Logging.Abstractions` and nothing else, and the single
occurrence of the string "Avalonia" in its sources is a doc comment about what AvaloniaEdit's
`NewLineFinder` recognises. Naming the repository after the platform package would file the neutral
one under a platform it does not use. `Bennewitz.Ninja.DiffView` is the common stem of both ids and
is already the `RootNamespace` of every file here.

**The timing was the cheap moment and will not come again.** A nuget.org Trusted Publishing policy
binds owner, repository *and* workflow filename. Nothing had run and no policy existed, so the
rename cost two lines; after a policy exists it costs recreating it.

## Avalonia and drivable-UI lessons live in XamlQuality

Asked by the XamlQuality session on 2026-09-24 and decided by Brian the same day:
`docs/avalonia-gotchas.md` and `docs/ai-drivable-ui.md` in `JanusMael/Bennewitz.Ninja.XamlQuality` are
the one living copy of each, and DiffView sends what it learns there rather than keeping it.
`AGENTS.md` §8 is the standing rule.

**What moves and what stays.** Three of `AGENTS.md` §9's lessons are general rather than DiffView's:
an Avalonia menu popup is its own override-redirect X window, synthetic pointer motion never raises a
tooltip, and `xdotool` keyboard accelerators do not reach the app where clicks do. They went to
XamlQuality with their measurements, and each becomes a pointer here when it lands there. What stays
is what no other repository could use as written: this machine's capture recipes, its wedged-session
signature, and DiffView's own contracts.

A copy kept "just in case" is how the two drift, which is the failure the arrangement exists to
prevent: the living document is corrected, and the copy goes on saying what used to be true.

## Plan 00025 — nothing adopted that cannot fail

[Plan 00025](plans/00025-nothing-adopted-that-cannot-fail.md) adopts `XQ1002`, `XQ1003`, `XQ1004`,
`AQ1001`, `AQ1002 ["DiffPlex"]` and `AQ1003 ["Avalonia"]`, adds a hand-rolled nuspec dependency gate,
and declines `XQ1001` and `AQ1004`, each on a measurement. Its decisions table is the record of *why*
and is frozen; what follows is what the plan asks this file to hold, and where the work parted from
it.

**Two decisions it rests on, taken in session and recorded here as the plan requires.** `AQ1001` is
adopted by moving the token ahead of the optional parameter — decided on 2026-09-23 as a policy
call, not as an argument from publish urgency, since the first publish is on hold with no date. And
the phases land on `refactor/themeaudit-moves-to-xamlquality`, the open pull request, rebased onto
`main` and published together with the rebase — a standing instruction of the same day.

**What it does to plan 00021.** Plan 00021 is approved and frozen, and specifies `"DiffViewer"` added
to `AccessibilityCoverageTests.InteractiveControlElements`, a field plan 00025 phase 1 removed. The
element-set edit goes away and two obligations replace it: phase 2 must host a `DiffViewer` in the
demo or exclude it with a reason, because a public control no markup of ours instantiates now turns
the gate red; and if its theme declares interactive parts, the runtime walk must put each on screen.
**And the two branches collide.** Plan 00021's pushed phase 1 moves the side-by-side view's
`RefreshStrings`, its `DismissText` fill and its default builder into `DiffBuildController`, where the
builder calls `DiffDocumentBuilder.Build` in the argument order plan 00025 phase 4 changed. Whichever
plan lands second carries the other's change, and both ways it can go wrong are loud: the old order
does not compile, and the two mutations that edit the moved code report `no-op`.

**Where the work parted from the plan.**

- `docs/theme-audit.md` regenerated **twice**, not once: in phase 0 for the pin, and in phase 1,
  whose two theme edits move DiffView's own digest. The single scratch commit the phases were proven
  in had hidden it; transcribing them one commit at a time, each passing on its own, showed it.
- **Defect A is not retired on Windows.** The plan says `2026.3.924`'s digest fix retires it; PR #1's
  first run agrees on Linux and macOS and not on `windows-latest`, whose drift test still fails on
  exactly the rows cloned on the runner. The digest hashes raw bytes and a Windows runner checks text
  out CRLF — proven by reproducing both digests of a one-file row from its LF and CRLF bytes, as
  `PROGRESS.md`'s *The three CI defects* records — and it went to XamlQuality the same day.
- The harness prints a build error's whole line — a 140-character cut kept the path and lost the
  cause — and `AGENTS.md` states its rebuild-on-exit once rather than twice.
- **Merged by rebase**, because `main`'s ruleset allows only squash and rebase and a squash would
  have folded the phases into one commit. GitHub's rebase writes new SHAs, so `PROGRESS.md` cites
  the commits as they are on `main`, while PR #1's description cites the branch's.

**How it was reached: twelve drafts, each reviewed adversarially**, and every review found something
the draft adopted, or guarded with, that could not fire. The twelfth, with its review's findings
fixed, is what was approved on 2026-09-24.

| Draft | What it adopted that could not fire |
|---|---|
| 1 | `XQ1001`, which inspects nothing here |
| 2 | A positive control reporting zero findings; a pin missing two adopted rules |
| 3 | An `AQ1001` fix that silenced the rule; `AQ1003` against a violation it cannot see |
| 4 | A findings scan with no assertion on it at all — blind it, plant an offender, green |
| 5 | The same scan guarded by a count — point it at a larger unrelated directory and it passes |
| 6 | A "derivation makes it impossible" standard covering the scan root but not the assembly subject; and a false correction about `AQ1004` from a confounded fixture (116 → 119, where the +3 was an exported type added alongside the reference) |
| 7 | The derivation covering `ScanLibrary` but not `ScanAll`; a demo floor at its exact population (52 ≥ 52); `AQ1001` guarded by a count that held only because the UI assembly exposes no token |
| 8 | A hand-written element set the floors could not protect one name at a time; a demo floor that was only an addend; `AQ1002`'s positive guard left as the coincidence `AQ1001`'s had just been corrected for |
| 9 | The harness, which printed each mutation's expected killer and never compared it; and the four header names, declared in markup and filled in code, with only the declaration guarded |
| 10 | Round 9's own repair, which guarded exactly the four names round 9 was about while `DiffFindBar` filled eleven more the same way — deleting them left the suite green at 623 |
| 11 | Round 10's repair: the runtime walk asserted "nothing unnamed" with nothing on how much it reached, so deleting two `OpenFind()` calls, or pointing "ours" at the test assembly, let eleven unnamed controls through the whole suite. And "killed by the test it names" proved tests, not guards: eight named assertions had never been the first to fail under any mutation, including `AQ1002`'s negative guard — added because the positive one is a coincidence, and never reached because the swap died on the coincidence first |
| 12 | Round 11's repair, twice: per-name coverage sat in a test of its own reading a rule instance of its own, so the findings instance could be built without `Menu` and the whole suite passed with the demo's menu bar unnamed, 622 of 622; and every reading came from one derivation, so narrowing it from `Control` to `TemplatedControl` in one edit dropped the minimap and the connector gutter with the gate green. Beside those, a `?? throw` a mutation tripped and nothing credited, `--guards` printing *EXPIRED* and exiting 0, and four absolute-path symlinks committed under `reference/`, which `reference/*/` does not match |

**The lessons that became the standard.**

- **Draft 5 was the fix for draft 4, and had the same shape of hole.** A floor over a larger
  population is satisfied by it. Hence equalities over the same readings the floors read.
- **Every round's worst defect was in the previous round's repair** — draft 8's two in draft 7's
  fix, draft 10's two in draft 9's, draft 11's worst in draft 10's, both of draft 12's in draft 11's.
  A repair written at the end of a round is reviewed least. Hence: every new or changed guard gets
  its blinding mutation in the same change.
- **A hand-picked subject is a floor with one name in it** — draft 8's written element set, then
  draft 9's four hand-picked header names, one layer up each time.
- **One derivation is one point of failure, and a reading split across tests is two.** Draft 12's
  blindings were one edit each. The merged test answers the first and the markup cross-check the
  second; what is left — two coordinated edits — is written into the plan rather than answered with a
  third reading, which would fall to a third edit.
- **The harness is evidence, so its defects are the plan's.** Round 9 found three in it, round 10
  four, round 11 that it proved tests rather than assertions, and round 12 a `throw` its
  completeness check could not see, a marker check that could not fail, and a final rebuild its
  early exits skipped. The first full run after round 12's fixes then refused a mutation whose
  pattern the fix had doubled — a `no-op` failing the run, as it exists to.
- **Measure the rule, do not read it.** `XQ1004`'s first mutation set `Grid.Column="9"` on a
  five-column grid and survived: the rule is about size, not indices. And the pinned `XQ1004` never
  populates `Skipped` — measured over nine shapes — so the guard written for it is forward cover.
- **A status claim is a claim.** Draft 10 stated a blocked force-push in the past tense; draft 11's
  status table marked findings fixed that were half fixed, and carried a reviewer's figures without
  re-measuring them. A harness comment said a full run takes forty minutes, and it was repeated for a
  whole session; it takes about five.

## Plan 00024 phase 3 — the rendering split

Plan 00024 decided the shape: image baselines are Linux's, the two measured pixel assertions are
re-derived rather than skipped, and CI keeps all three platforms. What the work found, and chose
where the plan left it open:

**The gate is a trait the runner filters, and CI prints what it filtered.** `[LinuxBaseline]` puts
`Baseline=Linux` on the thirty frame tests — fifteen snapshot classes whole, and the one frame test in
`SyntaxSnapshotTests`, whose other test is a pixel property — and `tests/Directory.Build.props`
filters the trait out away from Linux, beside the `Category=Perf` filter that was already there. A
filter is silent in the runner's summary: a run with `Perf` filtered prints its total and nothing
about what it left out. So the Windows and macOS legs list the filtered tests in a step of their own,
which is the plan's "reports as filtered-out, with a count" — ignoring exit code 8, because a listing
that finds nothing in an assembly exits 8 and the model's test assembly holds no frame test; that
failed the step on both legs once, while their suites passed. `ExcludeLinuxBaselines` overrides the
default either way. The count is exact: 64 cases carry the trait, and 64 is precisely the number of
frame cases CI failed on each platform before this.

**Both pixel assertions measured the wrong thing, as the plan's risk row allowed.** They counted
pixels past a colour threshold, which is how one rasterizer rounds a thin stroke rather than the ink
laid down. A temporary diagnostic commit, failing on purpose on every leg so each printed its
readings, measured the same fixtures everywhere; it was dropped before the branch landed.

| Reading | Linux | Windows | macOS |
|---|---|---|---|
| A centred '−': exact-colour pixels either side of its chip's centre | 15 / 15 | 0 / 0 | 0 / 0 |
| The same glyph's ink centroid against its chip's centre | −0.22 px | −0.22 px | −0.09 px |
| '−' pixel count, against the old floor of 20 | 25 | 18 | 16 |
| '−' / '+' / '≠' coverage | 9.96 / 18.72 / 28.49 | 10.71 / 20.08 / 29.38 | 7.38 / 17.97 / 26.71 |

No bound could save the centring test, which read nothing either side of a glyph that was centred, so
its property was re-derived: the ink's centroid, read as coverage, within 0.5 px of the chip's centre.
The weight test could have taken a lower count; it reads coverage too, because the count measured
macOS's '+' at 28 where Linux measures 45, and a bound over a quantity that loose would be a widened
constant with a number beside it. Its floor, 6.0, sits midway between the lightest real marker and a
middle dot's 4.79. Each bound was proven to fail below itself before it was committed.

**Defect A's Windows remainder is fixed here, not left to upstream.** The theme audit's digest hashed
raw bytes, and a Windows runner checks the reference clones out CRLF, so only the rows read from those
clones moved there. `fetch-reference` now runs every git command with `core.autocrlf=false` and
`core.eol=lf`, and each platform audits the pinned commits' own bytes; the old script, run here under
a simulated Windows configuration, reproduced the failure, and the new one did not. Decided with Brian
on 2026-09-24 over waiting for XamlQuality, whose own fix — a CRLF pair read as LF, and files ordered
by their relative path — merged the same day as its #22, unreleased. That fix also covers a
developer's own sibling checkouts, which this does not.

## Plan 00021 phase 1, carried across plans 00024 and 00025

Phase 1 was pushed before plans 00024 and 00025 landed, and on 2026-09-24 it was rebased onto the
`main` that carries them rather than merged forward, so the branch still reads as one change. Main
had changed code that phase 1 moves or measures in five places. Each carry sits inside phase 1's own
commit, because without it that commit would not build or would not pass:

- **`Build` and `Find` take the token before the options** since plan 00025 phase 4. Phase 1 had
  moved `Builder`'s default into `DiffBuildController`, and `Searcher`'s stays on the view; both
  defaults now call main's argument order. The delegate types a host or a test assigns are unchanged.
- **The header names are filled in the controller.** Plan 00025 fills `LeftHeaderName` and
  `RightHeaderName` in `RefreshStrings`, which phase 1 moved; the two fills moved with it, through
  `Control.SetCurrentValue`.
- **Two mutations name the controller.** "The side-by-side view stops filling its header names" and
  the side-by-side half of "the status strip stops filling its dismiss name" edit
  `DiffBuildController.cs`. `Sub` refuses a pattern that matches the wrong number of times, so left
  alone they would have stopped the harness rather than passed it.
- **The surface baseline grew by exactly plan 00025's eight members**, 307 to 315 — the two header
  names, their two property fields and four accessors. This was established from the other side:
  main's own surface, dumped from the code *before* the refactor, is the baseline the branch is now
  compared against, byte for byte. So the gate still says the refactor moved nothing out of reach,
  and every member it newly lists is main's.
- **XQ1003 skips the controller, and the parts gate now says why that is harmless.** Plan 00025's
  `TemplatePartTests` expects exactly two skips, and the rebased suite failed it with a third:
  `DiffBuildController`. XamlQuality 924 credits a `PART_` literal passed to a `Find` call to the
  type whose code makes the call, and takes every lookup to be on that type's own template. Phase 1
  moved `ApplyTemplate`'s thirteen lookups into the controller, which has no theme, so the rule names
  it with the parts it did not check. Measured, nothing was lost — `Inspected` stays 34, and all
  thirteen are `SideBySideDiffView` constants, which the rule still checks against that view's theme
  — but that held by construction and nothing asserted it. The gate now expects the third skip and
  asserts the construction: every part the skip names is a constant of the view, and there is at
  least one. A new mutation, a lookup by a name the view does not declare, trips that assertion
  first. The rule reports the parts only inside its reason, so they are read out of that prose; the
  count is what keeps a change of wording from passing it vacuously.

`AGENTS.md` loses the counts phase 1 wrote into §6 — the surface's size and the seam's. That file's
own rule is no counts, and this rebase is why: one of them had already moved. Checking every
citation against where its member is now declared also found one phase 1 missed: the find row cited
`ApplyModel` as the view's, and it names the seam call the controller makes instead.

## Plan 00021 phase 2: `AddOwner` came forward from phase 3, because the controller speaks the editor's identities

The plan puts `AddOwner` and its equality gate in phase 3. Phase 2 could not build a viewer without
them. `DiffBuildController` dispatches on `change.Property == SideBySideDiffView.ShowMinimapProperty`
and raises through `SetAndRaise(SideBySideDiffView.StateProperty, …)`, so a viewer whose properties
were registered afresh would compare unequal on every branch and never apply a toggle — silently,
since nothing throws. Measured before the control was written (`~/c/cl/scratch/DiffView/DirectProbe`,
Avalonia 12.1.2, 14 checks): a change raised through the editor's direct instance on a sibling that
`AddOwner`s it reaches that sibling's observables, `PropertyChanged`, `INotifyPropertyChanged`, its
own class handlers and both kinds of binding. The one thing that does not carry over is a class
handler registered for the **editor type**, which does not fire for the viewer; `src` has none.

The gate came forward with it: `SharedRegistrationTests.Every_property_the_viewer_carries_is_the_editors_own_registration`
holds every property field the viewer declares, of any visibility, to three things — it equals the
editor's field of the same name, it is registered on the viewer, and a styled one is the editor's own
instance. So does the styling claim that only makes sense once the registrations are shared:
`SharedRegistrationTests.One_comma_union_rule_styles_both_controls_through_one_setter`.

## The viewer registers no document, and the reason is `GetValue`, not visibility

The first cut of the viewer `AddOwner`ed `Document`, `Diagnostics`, `Warnings`, `LeftDocument` and
`RightDocument` as **internal** fields, on the ground that the controller's `SetAndRaise` through the
editor's identity needed the viewer's registry to resolve them. Both halves of that were wrong, and
the first half was a hole in the read-only guarantee.

`AvaloniaObject.GetValue` resolves a direct property by its id against the object's own type. An
internal registration therefore let the editor's **public** identity read the viewer's value:
`viewer.GetValue(SideBySideDiffView.LeftDocumentProperty)` returned the live document, and an
`Insert` through it succeeded (`~/c/cl/scratch/DiffView/round13/LeakProbe`). `GetObservable` did the
same, and a `PropertyChanged` listener received the document as `NewValue` every time a source was
replaced. The same resolution re-opened what Appendix A trimmed: the model, the diagnostics and the
warnings were pollable again through the editor's public identities, which is exactly the "second,
pollable path" the trim existed to remove.

And the controller does not need the registrations. The same probe measured a sibling that never
registered the editor's direct property: `SetAndRaise` through that identity stores the value,
matches in the sibling's `OnPropertyChanged`, and raises both `PropertyChanged` and
`INotifyPropertyChanged`. With the five fields gone, reading the editor's identities through a viewer
throws `ArgumentException`, as reading any property it never registered does — measured for the two
documents, the model and the warnings, the diagnostics being the same path — and the viewer's
`IDiffSurface.OnDocumentReplaced` raises nothing.

The plan's test for this — no public member of `DiffViewer` returns a `TextDocument` — **passed
throughout the leak**, because no member did. `SurfaceGateTests.The_viewer_hands_out_no_TextDocument`
keeps that half and adds the one that failed: every public property identity in this library and in
AvaloniaEdit that carries a document is read through a viewer, and none may return one of its own.
`ViewerStateTests.The_seam_answers_for_its_own_control` holds the notification half.

What stays reachable, and is not a leak: the model and its diagnostics still travel as `NewValue` on
`PropertyChanged`, since the controller raises them through the editor's identities — the same
immutable data `BuildCompleted` carries. And a pane is a public type in a public template, so a host
that walks the visual tree to a `DiffPanePresenter` reaches its document. The read-only guarantee is
the viewer type's API, not the visual tree's; phase 4's hosting guide has to say how far it goes.

The mechanism is Avalonia's, not ours, so it went to the XamlQuality session on 2026-09-25 for
`docs/avalonia-gotchas.md`, with the measurements, per `AGENTS.md` §8.

## The viewer's allow-list is equality, not a subset

The plan's Testing table says the viewer's surface is *a subset of* its allow-list. A subset lets a
member vanish with the gate green, and once the package is published a vanished member is the break.
`SurfaceGateTests.DiffViewer_reachable_surface_matches_its_allow_list` asserts equality, as the
editor's gate always has, so a removal is the same deliberate edit to `fixtures/api/viewer.txt` that
an addition already was. The mutation that separates the two — a public member of the viewer made
internal — fails the equality gate and would pass a subset one.

The fixture is the viewer's own reflection dump, in the gate's format: Appendix A's Keep table, the
constructor, and plan 00025's two header names, which postdate the appendix. It was generated rather
than taken from the draft derived during phase 1, because that draft carried three event lines that
do not belong — `FindCompleted`, `PaneContextMenuOpening` and `HeaderContextMenuOpening`. The
derivation read an event line's second token, which is the handler type, as the member's name, so no
event ever matched the editor-only list; and the checker that compared the draft against the Keep
table read events the same way, so it confirmed the draft. Cross-checked by name with the event read
from the line's last token (`~/c/cl/scratch/DiffView/round13/keep_vs_dump.py`).

## A rule that styles both controls needs an owner-qualified setter

The plan documents `Selector="local|DiffViewer, local|SideBySideDiffView"` as the way to reach both
controls without a shared class. Measured (`~/c/cl/scratch/DiffView/round13/StyleProbe`, the runtime
XAML loader, Avalonia 12.1.2): with `Property="ShowMinimap"` the rule **does not load** — a union's
target type is the nearest common base, `TemplatedControl`, which has no such property. With
`dv:SideBySideDiffView.ShowMinimap`, `dv:DiffViewer.ShowMinimap` or the parenthesised form it loads,
and one setter reaches both, because a styled property owned through `AddOwner` is one instance.

Phase 4's guide must print the qualified form. The test pins both halves — the unqualified rule
failing and the qualified one reaching both — so the guide and the framework cannot part silently.
Sent to the XamlQuality session with the other on 2026-09-25; the compiled XAML path was not
measured.

## "The controller runs without a visual tree" holds without a window, not without a control

The plan's Testing table has the controller "constructed directly and driven through a build, with
no control, no template and no headless app". Phase 1 never wrote it, and as worded it cannot be
written. The seam hands the controller a `TemplatedControl`, and the controller reads every option
from it through `Control.GetValue`, so there is no controller without a control; and this suite
creates its controls on the headless dispatcher, so there is no test without the headless app.

Decided 2026-09-25 by Brian: narrow the claim to what holds, and test that.
`ViewerStateTests.A_viewer_that_is_never_shown_builds_to_ready` drives a viewer that is never shown —
no window, no template, every part absent — through a build to `Ready`, its result raised and its
changes walkable. `AGENTS.md` §6 said the orchestration "can be driven with no visual tree" and now
says exactly that much, citing the test.

## The navigation verbs moved into the controller before the viewer existed

The plan puts navigation on both controls. Phase 1 left the bodies of the four walks, `GoToChange`
and `SelectChange` on the editor, so a viewer implementing them again would have been the second copy
the controller exists to prevent. The commit *the navigation verbs move into the controller* moved
them into `DiffBuildController`, with `SelectLines` behind `SelectChange`, and both controls now
forward to one implementation. The same commit removed
the controller's `LeftReadOnly` and `RightReadOnly`: nothing read either, and each read a property
only the editor registers, so on the viewer it would silently have answered the editor's default.

## `DiffFindBar` is no longer the only exclusion, and the harness's floor mutation had to learn it

Plan 00025 records *"`DiffFindBar` is the only exclusion"*. Phase 2 excludes `DiffViewer` as well,
until phase 3's demo instantiates it — the case plan 00025 provides for, a new public control either
hosted by the demo or named in `AccessibilityCoverageTests.Excluded` with a reason — and the exclusion
test skips a control no markup of ours instantiates, so the entry holds until the demo hosts an
unnamed one.

The second entry broke a premise nothing had written down. The harness mutation *"the only exclusion
is removed"* deleted `DiffFindBar`'s entry by name, so with `DiffViewer`'s standing the set was never
empty: the floor, `Assert.NotEmpty(Excluded)`, stayed green and the per-name coverage failed instead.
The full run over the phase 2 commit reported exactly that — one kill by the wrong test, and the floor
untripped — which is the harness doing its job over a slice the previous session had verified with
the suite alone. The mutation, now *"every exclusion is removed"*, empties the set whatever it holds,
and survives phase 3 retiring `DiffViewer`'s entry.

## The viewer carries plan 00025's header names

Appendix A was written before plan 00025 gave the editor `LeftHeaderName` and `RightHeaderName`. The
viewer has both headers, so it carries both names — the allow-list's eight lines beyond the appendix.

## The viewer draws the editor's frame, compared as two frames

`ViewerDrawingTests.The_viewer_draws_exactly_what_the_editor_draws` compares the editor's and the
viewer's whole frames pixel for pixel, with no tolerance, beside each decorator's own record of what it
drew — the connector's polygons, the margins' `LastColumnRight` and chips, the current-block outline,
the map's lanes. Not a snapshot: nothing is stored, and both frames are the running platform's own, so
the comparison holds on every rasterizer. The mutation that proves it is the one §5 of `AGENTS.md`
warns a stored snapshot cannot see — copy arrows appearing in the viewer's number margins, a change
smaller than a row.

## A direct property can be styled — until the style has an activator

Plan 00021's *Property re-ownership* section says a direct property "cannot be set from a style at
all", and its Testing table limits the styling claim to "the 30 that can be styled at all". The
XamlQuality session corrected that on 2026-09-25, from Avalonia's source at 12.1.3, and it holds at
this repository's 12.1.2, measured with the two controls themselves
(`~/c/cl/scratch/DiffView/round13/StyleProbe`). A style **with no activator** sets a writable direct
property: one setter on `dv:SideBySideDiffView.SplitRatio` put 0.7 on both controls. A style **with**
one — `:pointerover` — loads, and then throws `InvalidOperationException`, *"Cannot set direct
property 'SplitRatio' … because the style has an activator"*, from the call that shows the window,
before any pointer is over anything.

Phase 4's guide has to say both halves for `SplitRatio` and `CurrentChangeIndex`, the two writable
direct properties the viewer shares: a plain rule sets them, and a pseudo-class rule that sets one
throws as soon as it applies.

The same exchange added two things this phase's record did not have. The registry lists every
direct property a type registers, private ones included — `AvaloniaPropertyRegistry.Instance.GetRegisteredDirect(type)`
is public — so no visibility hides a registration, and "not even internally" in `AGENTS.md` §6 is the
only form of the rule that holds. And a setter qualified with the editor's identity loads and silently
sets nothing on a control that registered its own property of that name, which is the case
`SharedRegistrationTests.Every_property_the_viewer_carries_is_the_editors_own_registration` closes.

## Both Avalonia lessons of phase 2 are XamlQuality's now

The two lessons sent on 2026-09-25 landed the same day in `docs/avalonia-gotchas.md` of
`JanusMael/Bennewitz.Ninja.XamlQuality`, pull request #26: under *Styling / theming*, *In a selector
with a comma, an unqualified setter property is looked up on the alternatives' common base*; under
*Templates / controls*, *A direct property is never private: one shared with `AddOwner` answers to the
original owner's public field*. XamlQuality measured them wider than DiffView had, on Avalonia 12.1.3:
the compiled XAML path fails the comma-union rule too, with `AVLN2000`; `SetValue` writes through a
shared registration as `GetValue` reads through it; and `PropertyChanged` hands the value out even
where nothing was registered.

Per `AGENTS.md` §8, the viewer's ledger in §6 now points at those two entries instead of restating
the mechanism. The phase 2 entries above keep their measurements, because they are why DiffView
decided what it did.

## Plan 00021 phase 3: one compiled theme per control, and "keyed once" is about the path

The plan asks for the theme split that keeps `DiffPaneHeader`, `DiffStatusStrip` and `DiffFindBar`
from being keyed twice. Read as a statement about files it was already true: every control-theme key
sat in exactly one compiled dictionary, `SideBySideDiffViewTheme` holding four of them. What was
doubled was the **resource path**. Each header, the status strip and the find bar merged that whole
dictionary for its own theme, beneath an editor that had merged it as well, so from any element
inside a header the lookup passed the editor's, the find bar's, the header's and the strip's themes
twice each; and the viewer, which has no find, carried the find bar's theme through both headers and
its strip. A test over the dictionaries would have passed on the code the split replaced, so
`ControlThemeTests` walks each element's way up in all three views and was red before the split for
exactly those two reasons.

**The shape is one dictionary per control, named after it**: `Themes/DiffFindBar.axaml`,
`DiffPaneHeader.axaml` and `DiffStatusStrip.axaml`, compiled as `DiffFindBarTheme`,
`DiffPaneHeaderTheme` and `DiffStatusStripTheme` and merged by their own constructors, as the
presenter, the unified view and the viewer already did. The blocks moved verbatim — a script checked
that every body line of the old file lands in exactly one of the four — so nothing renders
differently: the suite's frames and pixel assertions pass untouched, and the theme audit moves only
the DiffView consumer's file count and digest.

**The three classes are public, as the four compiled themes before them are, and get no URI.**
`DiffViewResources.CompositeThemeUri` now names the editor's theme alone; the viewer's and the
unified view's themes never had a URI either, and a host that wants one of the chrome themes in its
own resources merges the compiled class, which is the trim-safe handle anyway. Adding three URIs to
restore what one URI used to reach would have been API for no known consumer, before a first publish.

**The pseudo-class gate reads the compiled theme, not the markup.** Measured first
(`~/c/cl/scratch/DiffView/round14/SelectorProbe`, Avalonia 12.1.2): a nested style's
`Selector.ToString()` prints its source form, `^:banner-none /template/ Border#PART_Banner`, so the
pseudo-classes a rule puts on the control are the `:`-names of the segment that starts at `^`. The
views are derived as the exported controls with a `BannerKind` — the three that publish the same
pseudo-classes — and the three known ones are asserted present, so the derivation cannot quietly
lose one. As the plan worded it, the gate asks agreement and not coverage, and was green before the
split.

## The demo's three views are one choice: View ▸ Control

The plan asks for "a View-menu entry and a `--viewer` flag, exactly as `--unified` already does";
`AGENTS.md` §9 asks that new demo items go into a submenu. A second checkbox beside *Unified (inline)
view* would have let both be ticked, so the unified entry and the viewer's became two of three radio
entries in a *Control* submenu, the editor the third, and the View menu keeps its height. The flags
follow the menu: `--unified` and `--viewer` set one `DebugFlags.View`, the last one
given wins with a warning in the log, and the `[DebugFlags] active:` summary reads `view=` where it
read `unified=`.

Every option the viewer has reaches it, as each reached both views before; View ▸ Find and the copy
entries say the viewer has none rather than acting on the hidden editor. `DebugFlags.ResetForTesting`
now resets `Culture` as well, which it had never done.

With the demo hosting it, `AccessibilityCoverageTests.Excluded[DiffViewer]` is retired: its stated
premise was that no markup of ours instantiates the viewer, and the exclusion test fails the moment
one does, which it did before the entry went. The viewer joins the derived element set, and the
demo's element in `MainWindow.axaml` is what floors its name.

## Plan 00026 goes before plan 00023's Windows back end

Plan 00023's Windows back end finds elements by automation name through `System.Windows.Automation`,
and plan 00026's own measurement is that every control this library ships returns a
`NoneAutomationPeer`, which a control-view traversal skips. Searching the control view, the back end
would find none of DiffView's panes, gutter, map or strip by name, and fall back to coordinates for
exactly the controls the harness exists to drive. So the order
after plan 00021 is decided (Brian, 2026-09-25): plan 00023's phases 2–3, which drive X11 by
coordinate and need no peer; then plan 00026, drafted alongside them for approval; then plan 00023's
phases 4–5. `XQ1006`, XamlQuality's check for a themed control still on the root
`OnCreateAutomationPeer` (its PR #27, unreleased), is adopted with plan 00026 rather than at the pin
bump that first carries it — adopted earlier, it would report every themed control here and hold the
bump hostage to work that has its own plan.

The locale caveat — machine-generated translations, unread by a native speaker, stated where a
consumer reads it — is plan 00027, on its own branch, rather than a commit riding plan 00021's pull
request (Brian, 2026-09-25).

## The `925` pin bumps go before plan 00023's phases 2–3

XamlQuality `2026.3.925` and AssemblyQuality `2026.3.925` were both released on 2026-09-25, after the
order above was decided. Each renames every rule id — `XQ100n` to `BNXQ100n`, `AQ100n` to
`BNAQ100n` — and between them they touch the gate files, assertion messages, mutation names and
documents of the one harness that proves those gates, so taking them together costs one pass over
those files and one full `scripts/mutate-gates.sh` run where two bumps would cost two. XamlQuality measured `BNXQ1003`
against plan 00021's tip, so that measurement is freshest now; and plan 00026 adopts `BNXQ1006`,
which only the XamlQuality bump brings, so that bump has to come before plan 00026 whatever else
moves. The order is therefore (Brian, 2026-09-25): plan 00021; then both bumps, in one plan and one
branch; then plan 00023's phases 2–3, plan 00026 and plan 00023's phases 4–5, as decided above. The
bumps' own plan decides `BNXQ1004`, `BNXQ1005` and `AQ1004` on measurements; this entry decides only
where it goes.

## Plan 00029 goes first, and the padding fix rides its branch

Brian found a bug by hand in the demo on 2026-09-28 — padding lost on lines that begin with
whitespace once *Show whitespace* is on — and reproducing it took a launch, a menu drive and three
captures, because the demo's log said what the control did and nothing of what its user did. Plan
00029 is the answer to that, so it goes first (Brian, 2026-09-28): plan 00029, then plan 00028's two
pin bumps, then plan 00023's phases 2–3 with plan 00026 drafted alongside, then plan 00026, then plan
00023's phases 4–5 — one branch at a time from `main`. The padding fix was committed on its own
branch the same day and then carried onto plan 00029's as a commit of its own, ahead of the plan's
phases (Brian: "Fold it into plan 00029's branch").

## The demo raises one category rather than lowering its log

The library writes its interaction lines under `DiffView.Interaction` at `Debug`, and the demo keeps
`Information`. `LayeredEditors.Avalonia.Diagnostics` owns the demo's Serilog configuration and offers
no per-source minimum, so the demo cannot lower the one category the way a host with its own
pipeline would. `DemoLogging` therefore hands the library a factory that writes that one category's
`Debug` at `Information` and passes every other category through as it comes — asserted over every
constant in `DiffViewLogCategories` by
`DemoActionLogTests.Only_the_interaction_category_is_raised_to_the_level_the_demo_keeps`. Lowering
the whole log to `Debug` was the alternative, and it would have buried the lines this plan adds under
every build's.

## The interaction lines mark their string values literal

Serilog renders a string property quoted unless its hole says `:l`, so the demo's log first read
`Left pane: click "in the text at" "3:4"` — a phrase of the sentence written as though it were a
value. The library's own tests format through `Microsoft.Extensions.Logging`, which writes a string as
it is, and could not see it; the demo's test, which reads the demo's real Serilog pipeline, could.
Every string hole of the three interaction templates is now `:l`, which
`Microsoft.Extensions.Logging` ignores on a string, and `DiffViewLog.PaneName` feeds the side to them
as a string, because `:l` on a hole given an enum makes `Enum` throw a `FormatException`. The older
lines keep their look — `State "Building" → "Ready"` quotes values that are values.

## The demo logs a command by name and by where it came from

The plan's decision stands: a command is written by its `DiffCommand` name, never by the chord that
ran it, because the name survives a rebind and a German keyboard and a key is how typing would leak.
Each line also says where the command came from — `from the keyboard`, or a menu named by the surface
it opened on, `from the left pane menu`, `from the connector menu`, `from the left header menu` —
because a chord and a menu entry fail differently, and one `PaneContextMenuOpening` serves the text,
both gutters, the connector and the map. An entry with no verb — a host's own, or a save or a revert
— is written by its header in quotes: `Command "What did I click?" from the left pane menu`.

## A chord is written when a binding ran it

The second pass by hand found Escape, pressed to dismiss a context menu with no find bar open,
written as `Command CloseFind`: the action log wrote any key that matched one of the view's gestures.
Avalonia's `KeyboardDevice` tries the key bindings of the focused element and its ancestors before it
raises the key event, and `KeyBinding.TryHandle` marks the key handled only when its command could
run and did — both read from Avalonia 12.1.2 — so a handler first on the key event's route sees the
key handled exactly when a command ran, and the demo writes a chord only then. Asking the command's
`CanExecute` instead was tried first and comes too late: the binding has already run it, and
`CloseFind`, having closed the bar, answers no. The handled key made the earlier check that a view
holds the keyboard redundant — a chord pressed anywhere else is one whose bindings were never tried —
so that check went, with its mutation.

The demo's own menu entries are wrapped for logging in the same `PaneContextMenuOpening` the demo
adds them in, so `ActionLog` is constructed after the demo subscribes: subscribed first, it wrapped
the control's entries and missed the demo's — the order a test now holds.

## An edit is any change to a side's document

The demo writes an edit once the side's changes have rested for half a second: the lines touched and
the line breaks added and removed. Every change to a side's document counts, whatever made it — a
keystroke, a paste, a copy from the other side, a revert. A draft skipped read-only panes and so
dropped the one case that is both: a revert after the side was made read-only again. The unified
pane is not watched at all, because its document is the control's composition of both sides and is
rewritten whenever the model changes; nor is the viewer, which binds no key, opens no menu, copies
nothing and is never edited. The clicks and selections in both are the library's to log.

## A click is written as the click, not as what it found

The pass by hand read the demo's log back and two of its five steps did not read as what was done. A
click on a copy arrow, made over a selection, was written as that selection all over again, and the
click not at all; and a click on a fold's placeholder was written at the caret, which the placeholder
had left where it was. Phase 1's release handler wrote the selection whenever there was one, and a
click at the caret wherever the caret happened to be, and its tests had only ever clicked where the
caret went and dragged where there was no selection before. The press now takes the selection and the
caret as it finds them: a release writes a selection only when the gesture made or changed it, and a
click that moved no caret — a right-click, or an arrow or a placeholder, each of which takes the press
— is written at the line under the pointer, with no column to claim a character the pointer never
touched. A right-click says so.

## A click on a fold's placeholder is a click in the text, after the fold it opened

The plan's table names a fold's placeholder among the regions a click can land in. A placeholder is
an element in the text, so a click on it is written as a click in the text at the placeholder's line;
the fold it opened comes first — `Fold opened: rows 40–57` — because the placeholder opens it on the
press, through the one `OpenFold` every opening goes through, placeholder, command or find alike. The
rows given back are what a folding bug turns on, and a `DiffPaneRegion` member for one element of the
text would have been a region the pane menu's context could never report.

## Plan 00028 takes both packages at 928, not 925

Plan 00028 was written against `2026.3.925` and approved that way; by the time its branch was cut,
both packages had released `2026.3.928`, and the pins move there instead. AssemblyQuality 928 fixes a
`FileNotFoundException` that 925 threw when a scanned public type's base class or interface lives in
an assembly that will not load — such a type now goes to `Skipped` — and changes no rule and no id
(its session, 2026-09-28). `BNAQ1003` loads nothing and never skips, so no assertion that its
`Skipped` is empty is written: it could not fail. XamlQuality 928 is 925 plus three opt-in rules —
`BNXQ1007`, an explicit `AutomationId` on every interactive control; `BNXQ1008`, a control in a
zero-size grid slot hidden by `IsVisible`; `BNXQ1009`, item containers named by what they show — and
nothing in the audit or the theme audit changed from 925 (its session, 2026-09-28). None of the three
is adopted here: `BNXQ1007` would report every interactive control this library ships, and whether
controls carry an `AutomationId` is a decision of its own, not a pin's.

The plan's readings were taken at 925 over `c465c65`. Phase 0 re-read the suite at 928 over `main`,
with plan 00029 on it, and it was red on exactly the two tests the plan predicts, for the reasons it
gives.

## The viewer-constant mutation went with 925, and its theme-side twin replaces it

At `2026.3.924` `BNXQ1003` credited a `PART_` lookup to the type whose code made it, so the lookups
`DiffBuildController` makes on its host's template were checked against no theme, and
`TemplatePartTests` held every host's constants against the controller's parts by hand. The mutation
*the viewer stops declaring a part the controller looks up* — the viewer's `MinimapPart` constant
changed — proved that assertion. From 925 the rule credits each lookup to the control whose template
it is made on and checks it against that control's own theme, so the assertion retired, and the
constant is no longer what anything reads: that mutation survives by design, and a mutation that
cannot be killed is not evidence (`AGENTS.md` §5), so it is deleted. Its twin keeps what it proved
proven — *the viewer's theme stops declaring a part the controller looks up*, `PART_Minimap` renamed
in `DiffViewer.axaml`, is reported against `DiffViewer` by the findings assertion — and the controller's
own mutation, *the controller looks up a part the view does not declare*, is killed by that same
assertion now.

## The DiffPlex control is anchored by its qualified name

At `2026.3.922` one mutation reached `BNAQ1002`'s DiffPlex control first: *BNAQ1002's adopted
instance names a prefix nothing uses*, which passed the `Inspected` guard, because the rule counted
every candidate, and failed at `LeakControl`'s assertion. From 925 the rule counts only candidates
that could produce a finding, so that prefix reads 0 and the same mutation fails at the floor — still
killed by the test it names, and leaving the control with nothing to show it can fail. The mutation
that reaches the control first is the control going quiet on its own, *BNAQ1002's DiffPlex control
stops leaking*, and against phase 3's tip it **survived**. The control was anchored by
`nameof(LeakControl)`, and a finding's `Subject` is text, so the anchor was a substring; phase 3's
stock control is `StockLeakControl`, read by the same scan, and its finding —
`…AssemblyQualityTests+StockLeakControl.Leaks` — contains it. The plan asked for exactly that
anchoring: the stock control "anchored by name, the way `LeakControl` anchors the `DiffPlex` half".

Both controls are anchored by `typeof(…).FullName` now, which `…+StockLeakControl` does not contain,
and the mutation is killed at `LeakControl`'s assertion. A rename would have mended this pair and
left the next control whose name ends in another's to repeat it; the qualified name ties the anchor
to the subject's format instead, and a format that moves fails the control loudly rather than
passing it.

## Plan 00028 — both quality packages at 928, every rule re-read here

[Plan 00028](plans/00028-both-quality-packages-at-925.md) takes `Bennewitz.Ninja.XamlQuality` and
`Bennewitz.Ninja.AssemblyQuality` to `2026.3.928` together and re-decides every rule on its reading
there, to plan 00025's standard. It keeps `BNXQ1002`, `BNXQ1003`, `BNAQ1001` and `BNAQ1003` under
their new ids; keeps `BNXQ1004`, whose blinding floor moves from the rule's count to the grid
children the scan holds; keeps `BNAQ1002` as its stock set plus `DiffPlex`, with a control for the
stock half; adopts `BNAQ1004` over internal types as well as public ones, retiring the hand-rolled
test plan 00017 wrote; and declines `BNXQ1001` and `BNXQ1005`, which have nothing here to read:
there is no `Expander` in the markup, and the views build their key bindings in code. `BNXQ1006`
waits for plan 00026. Its decisions table is the record of *why* and is frozen; the three entries
above and this one hold what it asks this file to hold, and where the work parted from it.

- **928 rather than 925, the viewer-constant mutation's twin, and the DiffPlex control's anchor** —
  the three entries above. The last is the one the plan did not foresee: its own wording asked for
  the anchoring that proved blind.
- **`BNAQ1004` reads 266 types in `DiffView.Avalonia`, not 264.** The plan measured over `c465c65`;
  the branch was cut from `main` with plan 00029 on it, whose two internal types are the difference.
  `DiffView.Core` reads 140, as measured. The floor is 50 on each, well under either.

## Plan 00023 phase 2: `xwininfo` is read by its labels, because they are not localized

The plan chose parsing by position over parsing by label, because the scratch scripts read
`xwininfo` by its English labels in a repository that tests under `de-DE`. Measured on 2026-09-28,
that premise does not hold: `xwininfo` imports `setlocale` and `nl_langinfo`, which serve window
names, and no gettext or catalogue function at all, and its reports under `LC_ALL=de_DE.UTF-8` and
`LC_ALL=C` are byte-identical, for the root and for its children listing alike. The labels are fixed
strings, so the driver reads a window's report by them, and the fixtures were captured under
`de_DE.UTF-8` all the same. What position does guard against is the free text in the root's child
listing: a title can carry a geometry, a position, a colon and quotes, so a child line is read by its
two ends — the id first, the two geometry tokens last. `DriveDemoTests` holds that against a hostile
title captured from the real tool, and a parser that takes the first geometry-shaped token fails it.

## Plan 00023 phase 2: tooltips can be driven here, so `hover` is an ordinary verb

Plan 00023 made `hover` a verb "expected to fail on X11", on the finding recorded above under *What a
by-hand pass in a locale can and cannot reach*: on 2026-09-13 `xdotool mousemove` placed the pointer
on a line number and no tooltip appeared. Phase 2 measured it again on 2026-09-28 — Avalonia 12.1.2,
as on the first date; xdotool 3.20160805.1; Xwayland 24.1.6; GNOME Shell 48.7 — and the tooltip
appeared on ten trials of ten: the change marker's *Change 3 of 5 · +0 −0 ~1* and the line number's
*Line 9 · right line 11*, jumping in from outside the window, from its far corner and from another
line of the same margin, with the demo in `pt-BR` (*Linha 9 · linha 11 à direita*), and from the
screen point (5, 5) where the old script parks — whose capture and the driver's are identical pixel
for pixel. The library did not change between the two dates, and what made the first measurement
fail was not established. So `hover` reports a missing tooltip as a failure to look into, the driver
says why in its header, `AGENTS.md` §9 says tooltips can be driven, and the measurement went to
XamlQuality, whose entry records the opposite.

## Plan 00023 phase 2: two refusals the plan's verbs did not list

The plan drew its verbs from the five scratch scripts. Two traps `AGENTS.md` §9 recorded after those
scripts were written are carried as refusals inside the verbs rather than as verbs of their own: a
click or a hover outside the window it is relative to is refused — mutter's 1×1 override window once
sent a menu click to the desktop — and `capture` refuses a frame with no pixel brighter than black,
which a session that is not presenting hands x11grab while the capture succeeds. The second has not
met a black frame yet: the session presented throughout phase 2. `drag` and `close`, which plan
00029's throwaway driver had, are not added: nothing this plan replaces needs them.

## Plan 00023 phase 3: one launcher, and it is the driver's

The plan folds the scratch `launch-demo.sh` into `run-demo --detach` — one launcher, not a second
script that drifts from the first — and gives the driver a `launch` verb as well. Phase 2 wrote
`launch` first: it builds the demo, starts it in a session of its own with its output in a log file,
waits for its window, and records the pid for the next verb. So `--detach` on `run-demo.sh`, and
`-Detach` on `run-demo.ps1`, hand the pair and the flags to it, and the detaching lives in one place.
On Windows that place says its back end is plan 00023's phase 4 until the phase is written.

## Plan 00023 phase 3: the locale tool takes its widths from Wcwidth

`measure-menu-width` measures in display columns because a CJK glyph takes two, and the Python it
ports read that from `unicodedata`. .NET carries no East Asian Width table. Adding `Wcwidth` —
Spectre's, MIT — writing the Wide and Fullwidth ranges into the script, and leaving the tool in
scratch were the three ways; the choice was Brian's, on 2026-09-29: `Wcwidth` 4.0.1, a
`PackageVersion` beside the other tooling that nothing the solution builds references. It measures
the Python's own example, `前後を含めて差分表示`, at 20 and the ellipsis at 1, as the Python did,
and the two reports agree line for line but for one space: the Python padded its ratio column to one
column fewer than its own header, and the port aligns them.

## Plan 00023's Windows back end finds DiffView's parts by `AutomationId`

Plan 00023 finds elements by automation name, on the premise that the demo sets the names. It sets
none of the library's: `DiffBuildController.RefreshStrings` fills the panes', the headers', the
gutter's, the map's and the strip's from `DiffViewStrings`, which is translated into eight locales, so
a back end that finds *Left pane* in `en-US` finds nothing in `de-DE`. Plan 00023 is approved and is
not edited, so the change is recorded here, as plan 00026 decides: its Windows back end finds
DiffView's parts by the `AutomationId`s plan 00026 phase 3 declares, scoped first by the process and
then by the part that owns them. A view's parts — the panes, the headers, the gutter, the map, the
strip, the find bar and its eleven controls, the banner's action and the strip's dismiss button — are
unique within their view; a pane's two margins within the pane; a menu entry within its menu, which
is a top-level window of its own, found from the desktop root together with the process id. The
demo's three views are `SideBySide`, `Unified` and `Viewer`, unique within its window. A name stays
what a person hears, and no harness searches by one.

## Plan 00026 phase 3: no API fixture reaches `DiffMenuItem`

Plan 00026's phase 3 names *the API fixtures carry `DiffMenuItem.AutomationId`* among what verifies
it, and its decisions table says a new public member regenerates the fixtures it reaches. None
reaches this one. `SurfaceGateTests` compares each view's own members, flattened —
`GetMembers` on `SideBySideDiffView` and on `DiffViewer` — against `fixtures/api/sidebyside.txt` and
`fixtures/api/viewer.txt`, and `DiffMenuItem` is a type of its own, which a host meets in the `Items`
of `PaneContextMenuOpening`'s arguments rather than as a member of either view. So adding the property
moves no fixture, and neither file changes. What holds its behaviour instead is the menu test: an
entry that has a verb takes its id from the verb's name through this property, so a getter that
stopped falling back would leave most entries without one — a mutation of the harness proves it — and
`CHANGELOG.md` names the member in phase 4. Gating every public type the library ships, not only the
two views, is a wider gate than this plan's, and is not taken here.

## Plan 00026 phase 3: the id walk requires the markup's ids, and holds the code's another way

The walk's requirement is every `AutomationId` the library's markup declares, anchored to what
`BNXQ1007` inspects, and it is found once within the part that owns it. The ids code declares are not
in that requirement, because no reading of the markup can derive them. The margins' are held by the
walk's other two questions: every control of this library on screen but the view carries an explicit
id, so a margin without one fails, and each id is counted within its owner — a margin's pane — so a
margin that repeated one would fail too; that a margin is on screen at all, in the control view under
its pane, is phase 2's peer walk. The menu entries' are held by the menu test, which opens every
surface's menu and reads what its builder produced. So each id the code declares is asked whether it
is there and unique here; which id it is, is the fixture's question — *the ids a harness searches for
are pinned by a fixture*, below.

## Plan 00026: a hit-test after a layout change needs a frame, and the lesson is XamlQuality's

Plan 00026 asks that a harness can act at the bounds a peer reports, so its walk hit-tests the centre of
every control of ours on screen. The first run failed on the find bar, whose centre landed on the pane
below it in both views that have one. Avalonia hit-tests the scene the compositor last rendered, not
the layout: `CompositingRenderer.HitTest` goes through `CompositionTarget.TryHitTest`, which reads each
composition visual's readback, and the walk had opened the bar and run layout without drawing a frame.
One `Window.CaptureRenderedFrame` before a state's hit-tests is the whole fix, and a harness on a
desktop never meets the stale answer, acting on a window that has drawn. The lesson is general, so it
was sent to the XamlQuality session on 2026-09-30 for `docs/avalonia-gotchas.md`, with the versions,
the failure and the source it was read from, and what stays here is `AGENTS.md` §5's instruction to
draw a frame first.

## Plan 00026: the ids a harness searches for are pinned by a fixture

The plan derived every requirement of its walk, so its tests asked whether each part has an id and
whether it is found once, never which id it is: renaming `Gutter` or `GoToRow` passed every gate. Plan
00023's Windows back end will search for exactly those strings. A fable-judge pass over phase 3 named
the gap, and Brian decided on 2026-09-30 to close it before the pull request rather than leave it to
that plan: the ids are pinned in `fixtures/automation-ids.txt`, one owner and id per line, and
`AccessibilityCoverageTests.Every_id_a_harness_searches_for_is_the_one_the_fixture_pins` compares them
with the code both ways — an id the code declares that the fixture does not pin, and one the fixture
pins that nothing declares. It is the bargain `fixtures/api` strikes for the public surface: a rename, an
addition or a removal edits the file in the same change. What the code declares is read where each id
is declared — the templates' markup, the margins a new pane builds, and the entries every surface's
menu shows, with both panes asked, since only the right one offers `CopyToLeft` — so the fixture is the
one place a value is written twice. This goes beyond the plan, which pins no values, and the plan is not
edited.

## The current block's border was a fourth site, and plan 00013 had called it fold-safe

Found by hand on 2026-09-28 in the demo, with *Show differences only* on: F7 selected the first
change, which a fold at the top had moved up to just under its placeholder, and the border was drawn
around two unchanged `}` lines further down — where the block would sit with nothing folded.

**Plan 00013 counted three sites that turn a row into a pixel, and there were four.** It routed the
connector, the map and both views' scroll-to through `RowProjection`, and took in-pane drawing to be
fold-safe already, because the margins, the row fills and the search highlights walk
`TextView.VisualLines` and read `VisualTop`, which the height tree answers under a fold. The current
block's border is drawn by the same background renderer and walks nothing: it spans a block's rows
whether or not they are on screen, so it was placed at `row × lineHeight`. `AGENTS.md` §6 carried
both readings at once — the older row naming the border among the users of that product, the newer
one saying in-pane drawing needed nothing. The plan is frozen; this is its drift.

**The border now goes through the projection, as the other four do.** The presenter carries the
view's projection as `DiffPanePresenter.Projection`, assigned in the loop that hands the pane its
collapsed lines — `DiffBuildController.RefreshFolds`, which serves the editor and the viewer, and
`InlineDiffView.RefreshFolds` — so the two cannot come from different lists. A host of bare
presenters cannot fold, leaves it `null`, and sees no change. Two alternatives lost:

| Alternative | Why not |
|---|---|
| Read the border's top off the height tree, as the row fills do | A block's first row on a side can be padding — height on the line after it, or trailing padding on the side's last line — and can be above the viewport, where there is no visual line to read. Reading it back means re-deriving the padding model beside `Padding`, for a number the projection already gives |
| Let the pane derive its own projection from the line ranges it collapsed | A second construction of the one projection, and a fold read back off line ranges — the direction §6 says a fold is never computed in |

**The earlier decision stands with one word added.** *Row geometry is uniform once primed* is true
of **visible** rows, and it is still what the border, the centring scroll, the connector and the map
compute from; none of them multiplies a model row any more. The two scroll-tos compute the rectangle
the border now computes and are left as they are: they were right, and sharing the arithmetic is a
refactor this fix does not need.

**Found beside it and kept out of it**: with folding on, the unified view keeps the previous model's
folds across any rebuild, and AvaloniaEdit then throws from the layout pass. It is a different
defect with its own test to write, so it is recorded under *Open* in `PROGRESS.md` rather than
folded into this fix.

## CI's actions run on Node.js 24, and the Linux runner is not pinned

The CI runs of pull requests #10 and #11 carried two notices. `actions/checkout`,
`actions/setup-dotnet` and `actions/upload-artifact`, all at `@v4`, ran on Node.js 20, which GitHub
has deprecated; and `ubuntu-latest` becomes Ubuntu 26 from 2026-10-19. `ci.yml` moves to
`checkout@v7` and `setup-dotnet@v6`, the majors `release.yml` already names, and to
`upload-artifact@v7`. Each major in between was the move to Node.js 24, and setup-dotnet v5 also
dropped .NET versions far older than this repository's — read from their release notes on
2026-10-01. Nothing here downloads an artifact, so no upload and download majors have to match.

Pinning the Linux jobs to `ubuntu-24.04` was chosen first and then not taken (Brian, 2026-10-01).
The `main` ruleset requires its five checks by name, `Build & Test (ubuntu-latest)` among them, and
the conventions work's `.github/repository.json` lists the same names, so a pin renames a required
check: a ruleset edit, and a change to another session's pull request, against a risk that may never
come. If Ubuntu 26 moves a Linux baseline, the first run after 2026-10-19 shows it as a snapshot
failure, with the received frames uploaded beside it — `PROGRESS.md` open item 13.

## `TemplatePartTests` hands BNXQ1003 AvaloniaEdit's assembly too

BNXQ1003 credits a lookup that a base class makes in its `OnApplyTemplate` to the control, and checks it
against that control's theme — but it reads only the code it is handed, and `TemplatePartTests` handed it
the library's two assemblies. The text area theme `DiffPanePresenter` applies is this library's, and
AvaloniaEdit's `TextArea` looks up `PART_CP` on it behind a null check, so a theme without that part shows
no text and raises nothing. Measured at `2026.3.928` over a copy of the markup whose text area theme drops
`PART_CP`: one finding with AvaloniaEdit's assembly in the scan — *TextArea looks up the template part
'PART_CP', and this ControlTheme does not declare it* — and none without it. The gate hands the rule all
three assemblies now.

`Inspected` goes from 47 to 48 under the same floor of 20, and the expected skips from two to seven:
AvaloniaEdit's `CompletionList`, `CompletionListBox`, `OverloadViewer`, `SearchPanel` and `TextEditor`
declare parts whose themes ship with AvaloniaEdit rather than in this markup. Those five are what shows
the new reading going dark — they vanish together when the assembly is not handed in, while one part of
48 sits well inside the floor's slack — and an AvaloniaEdit bump that adds a control declaring parts adds
a name, a visible edit at the bump. Two mutations are new: the text area theme dropping `PART_CP` trips
the findings assertion first, and the scan without AvaloniaEdit trips the Skipped assertion first. The
no-assemblies mutation is re-pointed at the three-assembly call, which it would otherwise have missed and
failed the run as a no-op.

## Plan 00030's *looked up* column comes from BNXQ1003, made public, and the plan waits for it

Plan 00030 — a reference of the controls' template parts, generated from the code — was drafted with a
reading of its own of which parts code looks up, and two step-backs took that reading apart. Read from the
compiled IL, a lookup was an `ldstr "PART_…"` followed by a call to `Find`, which is narrower than the
rule: BNXQ1003 reads `Find*` and `Get*` calls, lambdas, helpers, call chains, constructors and base
classes. The reading's one cross-check was BNXQ1003's `Inspected`, which counts the `PART_` constants a
control declares, used or not, together with its lookups — so the two agreed at 47 only because every
constant happens to be used, and a legitimate change such as a constant for a part only a selector names
would have failed the check with nothing to regenerate. And the rule turned out to read AvaloniaEdit's
lookups itself once it is handed the assembly, as the entry above records. A second reading of one fact
is what this repository's gates exist to keep from drifting apart.

So the column will come from the rule (Brian, 2026-10-03). The rule's reading is private at `2026.3.928`
— of `TemplatePartRule`'s methods only `Id`, `Summary` and `Analyze` are public — and XamlQuality was
asked on 2026-10-03 for a public per-control reading: each part a control looks up, apart from the
constants it only declares, and whether each lookup is the control's own code or an inherited base
class's, with that class's assembly. The cells will read ✓ where this library's code looks a part up and
*AvaloniaEdit* where only an inherited class does. The plan is parked until a release carries the
reading, and returns then to the five tables it was asked for: no table of menu-entry ids, which restates
`fixtures/automation-ids.txt`; a part the views declare differently shown rather than failed; and the
hosting guide's id-table test as a change of its own.

## The hosting guide's id table is held to the fixture, and its menu row to the rule it states

`docs/hosting-diffview.md` lists every `AutomationId` a host searches for, by part and by the scope that
makes each one unique, and the list is written by hand. Nothing compared it with
`fixtures/automation-ids.txt`, which `AccessibilityCoverageTests` holds to the code both ways — though the
fixture's own header says the guide tells a host the same ids. The table stays in the guide rather than
becoming a link, because it is grouped by what a host scopes a search to, which no generated list says,
and `HostingGuideTests.The_guides_id_table_names_exactly_the_ids_the_fixture_pins` now holds it to the
fixture both ways.

The menu row is the one that lists no ids of its own: it states a rule — an entry takes its command's
name — and names the four entries that have no command. Listing all seventeen would put a second copy of
the command names in the guide, so the row is held to its rule instead: its own ids are exactly the pinned
menu entries that name no `DiffCommand`, and the rule's reference to that type is not read as an id. The
fixture keeps one reader — `AccessibilityCoverageTests.PinnedIds`, made internal for it — rather than a
second parse beside the first.

## Plan 00031: folds follow their lines — what the work found beyond the plan

The plan is built as written: `FoldPlaceholderGenerator` reads the pane's live sections, and each fold
keeps the identity it was collapsed under. Five findings refine it, recorded here rather than in the
approved plan.

- **On `main`, the layout's own exception rather than the collector.** Phase 1 expected each test that
  edits under a fold to fail at its collector. All nine failed with the layout's *Line N was skipped by
  a VisualLineElementGenerator, but it is not collapsed*, thrown out of `Dispatcher.UIThread.RunJobs`
  into the test rather than raised as an unhandled dispatcher exception — the same failure, reached a
  step sooner.
- **Under the generator change alone, the caret stops at the command.** Phase 1 expected the click and
  the caret to stay red at the section count there. The click does — four folds where three were
  expected. The expand command never gets that far: with the caret on a moved placeholder's line,
  `FoldAtCaret` compared the caret with the model's lines, found no fold, and the command could not
  execute.
- **Whether every line of a fold is deleted depends on which lines AvaloniaEdit deletes.** A removal from
  the end of the header's text to the end of the fold's last line deletes every line of the fold, and the
  height tree uncollapses its section, as the plan says. A removal of the same text from the start of the
  fold's first line to the start of the line after it keeps the first line — AvaloniaEdit's line manager
  keeps the line a removal starts in and gives it what followed — so the section keeps that one line, and
  the fold hides the line after the removal until the re-diff folds again. The layout stays whole either
  way, and a test pins which way AvaloniaEdit 12.0.0 goes.
- **The tests assert that no decorator faulted, not only that nothing was thrown.** The scratch mutation
  that read a section without its collapsed check survived the first version of the tests: the generator
  threw on the uncollapsed section, caught it as the fault boundary it is, reported it and disabled
  itself, and the frame still rendered. Every test now asserts both panes' `Faults` empty beside the
  dispatcher, and that mutation fails the deletion test.
- **A revert's test was waiting on a pump, and macOS is where that came due.** The test edits, reverts
  and asserts every fold back over the lines it covered. A revert replaces the whole text and re-diffs
  at once, so the sections it leaves behind cover nothing and the folds can only come back from the
  build — which runs on the thread pool. One `Layout()` lands it only if the pool won the race, so the
  same commit passed one CI run and failed the next on `macos-latest` alone, reading a fold's nineteen
  lines at full height (expected 17.554, actual 351.081). Reproduced here by sleeping 50 ms in
  `CompositeHost.ZeroTimeBuilder`, which fails the old test with those exact numbers and leaves the
  rewritten one green. It now asserts the three states apart — the folds standing through the same-line
  edit on the sections alone, nothing collapsed the moment the revert returns, and the folds back once
  the build has landed — and holds the revert's build on a gate for the middle one, because the
  dispatcher cannot run between two statements but the test's own thread can be descheduled while the
  worker finishes. `AGENTS.md` §5 carries the rule.

A document swap now clears the generator's folds as well as the pane's, because the old sections still
hold the old document's lines.

## Plan 00023 phase 4: the driver addresses a part with `--id`, not `--name`

The approved plan's verb vocabulary says a target is *a coordinate, or an automation name*, and the
committed parser carried `--name`. The Windows back end takes **`--id`**, and the X11 back end
refuses an id where it refused a name.

The plan is approved and is not edited, so the change is recorded here. The reason is the closing
line of *Plan 00023's Windows back end finds DiffView's parts by `AutomationId`*, above: **a name
stays what a person hears, and no harness searches by one.** A flag spelled `--name` whose argument
is an `AutomationId` would contradict that in the command line's own words, and would invite exactly
the search the decision rules out — a harness looking for *Left pane*, which finds nothing on a
German machine. The argument is a **path** of ids, `SideBySide/LeftPane/LineNumbers`, each step
unique within the step before it, because that is the scope the same decision lays down: a view
within the window, a part within the view, a margin within the pane. Brian confirmed the spelling on
2026-10-08.

## Plan 00023 phase 4: the driver never raises the demo, and refuses instead

Synthetic input on a desktop someone is working at has two failure modes, and the driver's answer to
both is to refuse rather than to arrange the world so it can act.

**An injected click goes to whatever window is topmost at that pixel.** Measured on 2026-10-08 with
the demo behind another application's window: every click went into that application, the driver
reported success, and the demo's log stayed empty — a false success in someone else's program. The
back end now resolves `WindowFromPoint` and `GetAncestor(GA_ROOT)` before clicking and refuses when
the pixel does not belong to the window it aimed at, naming what is in the way. This is the X11 back
end's *refused rather than sent to whatever lies there* arrived at from an unrelated direction, which
is the argument for it being part of the vocabulary rather than one platform's detail.

**An injected chord goes to whatever holds the keyboard**, which is worse: `ctrl+f` or `ctrl+s` typed
into the person's own application does something real and unasked. `key` refuses unless the demo
actually took the foreground, and it checks `GetForegroundWindow` rather than trusting
`SetForegroundWindow`, which Windows refuses outright for a process that does not already hold the
foreground.

⛔ **The rejected fix is raising the window**, and it is rejected on its merits rather than on taste.
Raising the demo over the person's work means the demo takes *their* clicks — the same defect pointed
the other way. Raising before clicking an entry of a menu the demo opened light-dismisses that menu,
so the click lands on the pane underneath: a plausible-looking wrong result rather than a failure.
And a raise is not reliable anyway. An earlier draft of this back end did raise, by z-order, and
Brian stopped it.

The wider shape comes from the TailBlazer port on this estate, asked directly on 2026-10-08: it runs
about thirty harnesses and sends **no** synthetic input on a shared desktop at all — automation
patterns where a control honestly has the action, an internal peer of its own where Avalonia's is
silent, and a headless fixture for anything that truly needs a keystroke or a drag. That is not
available here: DiffView's peers advertise no pattern by design (§1), and adding one so a driver
could poke it is the thing that port's own rule forbids. The difference that makes real input
defensible is that `drive-demo` is a **by-hand** instrument with someone watching the window, not an
unattended assertion run — so an unobstructed, focused window is a precondition the driver checks,
and the headless suite stays the evidence for everything else.

## Plan 00023 phase 4: the UI Automation reader is a PowerShell script beside the app

`scripts/drive-demo-uia.ps1` is the one place this repository's script convention — a .NET 10
file-based app with thin `.sh` and `.ps1` wrappers — bends. UI Automation's managed client,
`System.Windows.Automation`, lives in the Windows Desktop framework: referencing it from
`drive-demo.cs` would give the whole driver a Windows-only target framework, and the driver is the
one tool here that has to run on three platforms. The alternative was hand-declaring the COM
interfaces, where the vtable order is the entire contract and the Windows SDK's own
`UIAutomationClient.idl` is the only authority for it — several hundred lines of declarations in a
script, to avoid one more file. The reader prints tab-separated fields, so no locale reaches the
reading, and `Windows.ParseElement` is tested against fixtures through the real command line.

## Plan 00023 phase 5: the macOS back end is specified and not written

Plan 00023 names the mechanism — `osascript` to activate, `CGWindowListCopyWindowInfo` to enumerate,
`screencapture -l<id>` to grab — and the plan's own scope puts the back end out. It stays out, and
the reason is not effort: **Accessibility and Screen Recording are per-application permission grants
that cannot be scripted.** A first run prompts a human, in CI it simply will not work, and a back end
written blind against a machine nobody is sitting at would be exactly what phase 4 was moved to a
Windows session to avoid. `BackEnds.ForThisPlatform` says so when it is asked on a Mac. The owed
macOS run (`PROGRESS.md` open item 9) is what would justify writing it, and whoever does that run
writes it then.

## A section number of `AGENTS.md` is an anchor: rewrite the section, keep the number

`AGENTS.md`'s sections are cited by number from `DECISIONS.md`, from `PROGRESS.md`, from the plans
and from the documents under `docs/` — 153 references over 24 documents when this was counted. The
rule those citations rely on, unwritten until now and followed by accident:

**Retitle a section and rewrite it whole as freely as the work requires. Do not remove its number
and do not renumber it.**

Plan 00023 phase 5 is the case that made this explicit and also the proof that the licence half is
real: §9 was rewritten from about 75 lines of Linux-specific prose into a verb table with a platform
split, and retitled from *Looking at the running app on this Linux box* to *Looking at the running
app*. Every one of the five `DECISIONS.md` citations of it still resolved afterwards, because what
they cite is the subject of the section and not its wording. Had the same change renumbered it, all
five would have pointed at nothing and nothing would have said so.

**Why the rule lands on the number rather than on the citations.** A citation can live in a plan,
and an approved plan is never edited (`CLAUDE.md`). So a rule requiring citations to follow a moved
section would be unsatisfiable the moment a plan held one: the repair would be demanded in a file
that may not be repaired. A section number can always be repaired in `AGENTS.md`. The asymmetry
decides where the obligation sits, and it is why
`DocumentationCitationTests.Every_section_of_AGENTS_a_document_cites_by_number_exists` names the
section and sends the reader to `AGENTS.md`, never to the citing document.

⚠ **What the gate does not check, and no gate can.** That a section still *says* what the citing
sentence claims. A section may be rewritten until the sentence citing it is false, and nothing will
fail. The measured case: during plan 00023 phase 5 a reviewer grepped the rewritten §9 for
`IsViewable`, found nothing, and was about to report the unmapped-window trap as lost from the
repository — the trap was present throughout, under *unmapped*, *map state*, `BadMatch` and
`error_code`. **A keyword grep is the wrong instrument for deciding whether a lesson survived a
rewrite**, and the right one is reading the section. Whoever rewrites a section owes its citations
that reading.

⚠ **`§N` is not a repo-wide synonym for a section of this file.** `plans/00026` cites XamlQuality's
`docs/ai-drivable-ui.md` by bare `§4` and `§5`, and `plans/00001` cites ClaudeForge's
`docs/UI-STYLE-GUIDE.md` §2. The gate attributes each reference to the nearest markdown filename on
its line, and treats a bare one as this file's only inside `AGENTS.md` itself. A reading that assumed
otherwise would pass today while blaming a frozen plan tomorrow for a section it never cited.

## The library translates its words and not its numbers, and that is the decision

Open item 9's Windows run put `--culture de-DE` on screen and the header read **`2,880 Zeilen`** and
**`123,732 Zeichen`**, where German writes `2.880` and `123.732`. The words around them were German
throughout — *Bereit*, *429 Änderungen*, *Zeilen*, *Zeichen* — so one sentence disagreed with itself.

The mechanism is two lines of `DiffViewStrings` and neither is an accident. Text resolves against
`localization.Culture ?? CultureInfo.CurrentUICulture`; values are formatted with
`string.Format(CultureInfo.CurrentCulture, …)`, the machine's. A host that sets
`DiffViewLocalization.Culture` therefore moves the language and cannot move the separators, because
the library exposes no formatting culture of its own.

**Decided 2026-10-08: the split stays, and the gap it leaves is a documentation gap rather than an
API one.** .NET separates UI culture from formatting culture deliberately, and the configuration
this produces — translated words with the reader's own number habits — is one a person can genuinely
want. A `FormatCulture` beside `Culture` would be new public surface, a behaviour change for every
existing host, and a second way to express something the framework already expresses. `docs/hosting-diffview.md`
says so under *Localization happens whether you ask or not*, names the two sites, and points a host
who wants them to agree at `CultureInfo.DefaultThreadCurrentCulture`.

⚠ **What this is a decision about is the record, not the discovery.** Before this, nothing in
`DECISIONS.md`, `AGENTS.md` or plans 00014 and 00016 said anything either way — while the hosting
guide already carried the sentence *"Formatting — numbers, dates — follows the current culture
independently, as it should"*, which asserts the conclusion and names neither the mechanism nor what
a host may do about it. So the behaviour was defensible, undocumented in the place decisions live,
and asserted without evidence in the place hosts read. **Every localization gate in the suite passes
over it**, the locale review packet is clean, and one German screenshot shows it at a glance — which
is the clearest argument open item 9 produced for why a by-hand look in a locale is owed at all.

## A step that reports success is not a step that did anything

Open item 9's interactive pass drives the demo through `scripts/drive-demo` and gates each capture on
the step before it. Two of its steps printed `ok` and did nothing, and neither announced itself.

**The splitter drag.** The press, the walk and the release each took, so the driver had nothing to
refuse, and the panes did not move. The verb was not at fault: the overview map's drag moved 65% of
the frame on the same run, while a before-and-after comparison of the splitter pair found 48 pixels
moved — a 3×16 block, which is the caret blinking. The coordinate was at fault. At the scroll
position `F7` leaves behind, the drag's `y` was inside a connector polygon, and §6 is explicit that a
press on a polygon selects that block where a press on the empty column drags the splitter. The step
had been measuring block selection.

**The palette entry.** A menu declared in the main window's XAML — the demo's menu bar, as against
the library's context menus, which are built at run time — stays a descendant of the main window in
the UI Automation tree while being drawn in a popup of its own. The reader reported the main window;
the pixels belonged to the popup. The refusal that followed was the *smaller* half of the problem:
because the part looked like the demo's own window, the caller would have raised the demo before
clicking, and raising it light-dismisses the menu, so the click would have landed on the pane
underneath. Plan 00023 phase 4 already names that outcome as the one to avoid. **A fix to the guard
alone would have bought exactly it.**

So the correction is to the window a part is *drawn* in, made in the driver where the Win32 to ask
the question already is, and printed when it fires. Only a window of the same process may stand in,
so another application lying over the demo still fails at the pixel, unchanged. The reader keeps its
first-match rule: the popup is not in its candidate set at all, so a tie-break there would have been
unexercised — it was written, measured against the live demo, and reverted.

**The standing lesson is the one the pass now encodes**: where a verb's effect is a state change,
assert the state. The splitter step reads the left pane's own width either side of the drag — 531 to
681 on the run that proved it — and the palette step is judged by the status strip in its frame
reading `colour-blind` rather than by its exit code. This is `AGENTS.md` §5's rule about frames and
pixel assertions, arriving from the other direction: there, a frame is too coarse to prove a small
drawing; here, an exit code is too coarse to prove anything at all.

## Plan 00033: the no-pattern rule is ours, and it is not the tree's

Plan 00033's first draft was built on a constraint that was half false, and the half that was false
was the load-bearing half.

**True**: every peer this library ships advertises no pattern, deliberately, with a test behind it —
`AccessibilityCoverageTests` asserts it in as many words. `DiffPanePresenterAutomationPeer` overrides
four things and no more.

**False**: that this says anything about the tree a harness reads. The stock Avalonia controls inside
our templates advertise patterns of their own. Surveyed against the running demo, **exactly fourteen
elements advertise any pattern**, and one of them matters: `PART_VerticalScrollBar` is a `ScrollBar`
carrying `RangeValue`, which is the only way a scroll offset is readable anywhere. The draft had
declared the overview map's drag unassertable on the strength of the conflation, and it was the step
most like the splitter — a gesture whose only effect is a scroll.

⚠ **Nothing was relaxed to make the harness's life easier.** No peer gained a pattern; the no-pattern
rule is a shipped decision about what consumers see, and a harness is not a reason to change it. What
the tree could not answer — a menu item's tick, the current change index — moved to the **demo's own
log**, which plan 00029 built for exactly that: the host reading its own public API and saying what it
did. `CurrentChangeIndex` is public, so the demo logs where a navigation landed.

⛔ **`PART_VerticalScrollBar` is AvaloniaEdit's template part, and nothing pins it.** It is not in
`fixtures/automation-ids.txt` and an Avalonia upgrade may rename it. The failure is *part not found*
rather than a wrong answer, which is the safe direction, and the pass names it in one place.

## Absence of recorded failure is not success

Plan 00033 exists because twelve of a pass's thirteen steps could not fail in any way that mattered.
Writing it caught the same defect **three times in the instrument meant to enforce it**, which is
worth recording as a shape rather than as three incidents:

1. A run that **died after one frame of thirteen** reported *every step took and every assertion
   held*, because the summary read `$failures.Count` and nothing had been recorded before the throw.
   The pass sets `$script:finished` as the last statement of its `try` now, and says **THE PASS DID
   NOT FINISH** when it is unset.
2. A run whose splitter reading **was never taken** — the reader could not be found — reported the
   same sentence, with the unread reading listed below it. The summary distinguishes three outcomes
   now: taken and held, nothing failed *but* something was never read, and failures.
3. A **re-break that never ran the pass at all** looked exactly like a passing re-break. It checks
   that its own mutation ran before it reports anything, which is `scripts/mutate-gates.sh`'s `no-op`
   rule arriving one level up.

**The common shape: a reading that only ever says *nothing wrong was found* passes when it is blind.**
`AGENTS.md` §5 already requires a positive control beside such a reading; these are the same rule in
a harness rather than a test, and the scan that cleared `scripts/` of the shadowing trap below carries
one for that reason.

⚠ **Two of the three were found by running the thing, not by reading it**, and the third by a check
written an hour earlier for a different reason. A pass whose steps cannot fail is not improved by
inspection.

## A local differing from a typed parameter only in case is one variable, and it coerces

`AssertFocus` wrote `$holder = Probe $Holder`. PowerShell variable names are case-insensitive, so
those are one variable — and because the parameter is `[string]`-typed, assigning a hashtable does not
fail, it **stringifies** to `"System.Collections.Hashtable"`. The next property read throws, far from
the assignment.

This is the `param()`-clobbers-`$root` trap the global `CLAUDE.md` already records, with a second
edge: a **typed** parameter turns a wrong assignment into *garbage rather than an error*. An AST scan
with a positive control says no shipped script has another.

⛔ **And one source of truth for where the repository is.** `$Repo` is discovered from `$PSScriptRoot`
— right for the copy that ships in `scripts/`, wrong for any copy run from elsewhere, where it
resolves to the temp directory and `dotnet run` answers *Couldn't find a project to run*. A second
site, `ElementRect`, derived the reader's path from `$PSScriptRoot` independently and so disagreed
with `$Repo` for exactly those copies. Both read `$Repo` now, and a re-break passes it explicitly.

## A documented safe operation is not safe until something reads the guard

`PROGRESS.md` open item 3 said the credential check was "a dispatch with the version blank" from
2026-09-24 until 2026-10-12, and `release.yml` had no guard, no conditional and no preflight step at
all. A versionless dispatch would have run every step: `Pack`, `NuGet Login`, `Push to NuGet.org`,
`Create GitHub Release`. An empty `/p:Version=` is how MSBuild arrives at `1.0.0`, so **the operation
the record called safe was the only irreversible one in the repository** — a published id can be
unlisted and never withdrawn, as the push step's own comment says.

It was caught by reading the workflow before dispatching it, which is the only reason it was caught:
the claim had survived three weeks and a verification pass, and nothing in the suite could see it,
because what it asserted was about prose and not about YAML.

The preflight exists now (Brian, 2026-10-12): a `preflight` boolean input, `version` made optional,
`if: ${{ !inputs.preflight }}` on the two steps that reach outside the job, and the two dispatch
modes **refused in each other's clothing** rather than inferred from each other's absence — a version
passed to a preflight reads as a release that will publish and does not, and a release with no
version is the empty `/p:Version=` again. On a tag push `inputs` is empty, so the guard reads false
and a release by tag is unchanged.

⚠ **What is asserted is that the guard sits on those steps, not that the input exists.**
`PackagingTests.A_preflight_dispatch_reaches_the_credentials_and_no_further` finds the steps by name
and reads each step's own body, because an input nothing reads is the same defect wearing the fix's
clothes — and that is the shape this very item had.

⛔ **It is built and not dispatched** (Brian, 2026-10-12: *"there should be no nuget yet"*). Building
the guard is what keeps that true by construction; firing it reaches nuget.org's OIDC endpoint, and
the Trusted Publishing policy that would answer does not exist yet. The dispatch waits for his word.

## Plan 00027 carries a gate, not just the caveat

The locale caveat reaches a consumer in two places and they can disagree. The README said native
review *gates the first release* for three and a half weeks after 2026-09-18 lifted it, in public,
and nothing noticed — while the package `Description`, which is where a consumer meets it who never
opens the repository, carries no caveat at all.

So plan 00027 is the `Description` **and** a test holding the two statements in agreement (Brian,
2026-10-12). The precedent is `DocumentationCitationTests`, which exists because `PROGRESS.md` once
recorded a passing verification for a deleted test and nothing noticed for six plans: a claim in two
places with no gate between them is a drift that reports clean.

## Open item 16's spike goes now, ahead of its own condition

The deferral of 2026-10-09 said to learn what plan 00033's assertions catch before planning an
automated window suite, a narrow gap being cheaper to measure than to speculate about. Plan 00033
landed in PR #24 the same day this was re-decided, so that condition is unmet and the recommendation
was to leave it deferred.

Overruled deliberately (Brian, 2026-10-12): the spike's own question — whether a hosted Windows
runner supports injected input at all — is **independent** of what 00033 catches, a search failed to
settle it once already, and a false start on a plan costs more than one workflow, one UI Automation
read and one injected click. The timebox is the point: it answers the runner question and nothing
else.

## The Windows driving lessons landed, and three of them came back changed

XamlQuality reported on 2026-10-13, by message, that the batches of 2026-09-30, 10-08, 10-09 and
10-10 had landed in `docs/avalonia-gotchas.md` (pull request #59) and `docs/ai-drivable-ui.md` (#60),
with the attended-driver position this repository proposed landing as a fifth layer of its own (#67).
All three merges were confirmed here against `gh` before anything was reduced, because `AGENTS.md` §8
makes the pointer **conditional on landing and never on sending**, and each row of the reduced
`docs/ui-automation-notes.md` was then checked against the merged documents rather than against the
report of them. That check earned its keep twice: it found the X11 batch of 2026-09-28 still open, so
that section is **not** a pointer and the copy here is still the only one; and it found the DPI lesson
living in `ai-drivable-ui/SharedDesktopHarnessJournal.md` rather than in either of the two documents
§9 names, which is why that pointer now says so.

Three claims this file and `AGENTS.md` §9 stated came back **narrower**, each measured in two Windows
Sandbox sessions at Avalonia 12.1.3 with Fluent, one with the host's GPU shared and one without:

- **`SetForegroundWindow` turns on input, not incumbency.** It was refused to a process that had sent
  no input and *granted* to one that just had — not, as recorded here, refused to any process that
  does not already hold the foreground. The back end checked `GetForegroundWindow` rather than
  trusting the call either way, so nothing behaves differently; the reason it gives was wrong.
- **A chord into an unfocused window reaches the window's own key bindings, not nothing.** Recorded
  here as doing "nothing at all". For this demo the outcome is the same, every chord worth driving
  being a view's, which is why the trap survived being stated too strongly.
- **Avalonia's `MenuItem` has no `ExpandCollapse` at 12.1.2 either**, the peer being the same file at
  both pins. The one `MenuItem` carrying it in their survey was the window's **System** menu item, in
  the title bar, which is Windows' and not Avalonia's.

And one came back **inverted**, which is the entry worth reading twice:

⚠ **A menu's items sit under the main window's element in both views, while the popup they are drawn
in is their nearest window only in the raw view.** A control-view walk passes the popup, by Avalonia's
source. The XAML/run-time asymmetry this repository once recorded did not reproduce.
`scripts/drive-demo-uia.ps1` is unaffected because it never walks upward — it enumerates the process's
top-level windows and resolves each id path downward — but that is also exactly why it can report the
*main* window for an entry whose pixels are in the popup, which was plan 00033's false refusal on the
colour-blind palette entry.

## A disagreement that was a missing qualifier

> **The mechanism here is superseded** by §*"An open menu lasts only while its window holds the
> foreground"* below, measured by XamlQuality on 2026-10-13 and landed the same day. The reconciliation
> this block reaches is right about the **outcome** and wrong about the **cause**: the dividing line is
> the foreground, not the raise, and a raise dismisses nothing. Left standing because the reasoning —
> that a non-reproduction under one precondition does not refute a claim made under the other — is
> what prompted the measurement that settled it.

XamlQuality could not reproduce *raising a window light-dismisses the menu it opened* and left the
entry out: four ways of raising it left the menu open, and a click on an item afterwards ran it.

**The two readings are compatible, and the qualifier carries all of it.** Theirs was measured with the
window **already active**, where a raise changes no foreground. Their own note that *another
application taking the foreground closed it* is this repository's case, because the only reason to
raise is that the window is not in front. So raising an already-active window is harmless — new, and
theirs — while taking the foreground does close the menu, which is the case the driver's rule is about.

The rule in `AGENTS.md` §9 therefore **stands as written** and now carries the narrowing. This was sent
back to XamlQuality with the observation that leaving the entry out drops the inactive-window case
their own measurement confirms: a non-reproduction under one precondition is not a refutation of a
claim made under the other, and the cheapest place to lose that distinction is a changelog.

## The click guard asked the pixel what the pixel was, which is why it could not fail

Adopted on Brian's call, 2026-10-13, from XamlQuality's correction. Open item 17.

`drive-demo.cs`'s `Drawn` resolved `WindowFromPoint` then `GetAncestor(GA_ROOT)` for the pixel it was
about to click, and **accepted that window whenever it belonged to the demo's process**. `Beneath`
then checked the same pixel against the answer. ⛔ **That is circular**: the expected window was
derived from the very pixel being tested, so for any window of this process it agreed with itself and
`Beneath` **could not fail**. The obstruction guard worked only against other applications, which is
the case it was written for and the reason the hole went unseen — a guard that catches the thing you
were thinking about looks like a guard that works.

What it let through: the demo's **own F12 live-log window** lying over the target. The click went into
the log window and the driver reported success. `Drawn`'s own remarks named this and left it.

The correction is to take the expected window from the **tree** rather than from the pixel, which is
the half of XamlQuality's method that matters here: `scripts/drive-demo-uia.ps1` walks
`TreeWalker.RawViewWalker` from the element to its nearest ancestor carrying a window handle and
reports it as a tenth field, and `Drawn` reads that field. A menu's items sit under the main window's
element in *both* views while the popup is their nearest window only in the **raw** view, so a
control-view walk would pass the popup and reintroduce plan 00033's false refusal.

⚠ **The second half of their method — also checking that UI Automation's element at the point is the
element itself — is declined here, with a reason.** It catches "right window, wrong element", and in
this demo that state does not arise: `OverlayPopups` stays unset (§1), so every menu, tooltip and
context menu is a top-level window of its own rather than an in-window overlay, and Avalonia lays the
rest out without overlap. It would also cost a second reader round-trip per click, the coordinates not
existing until after the first read. Worth revisiting if `OverlayPopups` is ever set.

`0` from the reader means it could not name the window, and `Drawn` **refuses** rather than falling
back on the window the path resolved under — a guess there is the one thing the method exists to
prevent. No reading has produced it, and the path is reachable only through `Absolute`, so it is
exercised by the attended pass and by no headless test. Said in the test, rather than left as a gap
someone later mistakes for coverage.

**What proves it, and what does not.** `DriveDemoTests.The_window_a_part_is_drawn_in_is_read_and_differs_only_for_a_popup`
holds both halves — the popup fixture reports `drawn in`, the three ordinary fixtures do not — and was
blinded both ways before it was committed: with the clause removed it is the named failure, and with
the clause forced on every report it fails *and* trips the two older report tests, which guard the
same contract. ⛔ **None of that touches the PowerShell**, which needs a real window: the reader's
raw-view walk is proven by the attended Windows pass and by nothing else, which is why adopting this
re-opens the pass that discharged item 9's Windows half.

## Open item 17's verification, and the two ways its own harness lied first

Verified by an attended run on JANUSWAX2 on 2026-10-13, over SSH-staged code run by a person in the
console session — synthetic input cannot cross Windows session isolation, and SSH never joins an
existing interactive session, so the run itself is a person's and only the staging was remote.

Three readings, all of which need a real window because no headless test reaches `RawViewWalker`:

- **The guard refuses.** The demo's own live-log window was parked over the left pane and the click
  was refused naming it. ⭐ What makes this a reading rather than an anecdote is that the obstruction
  was **proven topmost at the click pixel** first — `WindowFromPoint`'s root equalled the log window's
  handle — and the driver's own refusal message named the same window independently.
- **The guard allows.** Obstruction moved away, root back to the main window, same click allowed. A
  refusal is worth nothing without this half: a guard that refuses everything also refuses the case
  you are testing.
- **The raw-view walk names the popup.** A pane-menu entry read as
  `NextChange … 764x66+750+342 in 1048780 drawn in 1049142` — found under the **main** window's
  element, drawn in a window of its own — and the click on it allowed. This is the only case the new
  field changes an answer in, and it is XamlQuality's inverted finding confirmed on our own demo.

⛔ **The first attempt reported FAIL, and the fix was not what was wrong.** Two defects in the
harness, not in the guard:

1. **It was DPI-unaware on a console at 200%**, so `GetWindowRect` handed it virtualised coordinates
   — `1113x756` for a `2200x1440` window — and it fed those numbers back to `SetWindowPos`.
   `AGENTS.md` §9 and XamlQuality's shared-desktop journal both already record this trap, and the
   harness walked into it anyway, which is the argument for the trap being in the driver's own
   refusals rather than only in prose.
2. **It never checked that the obstruction it built was there.** It moved a window, assumed the move
   landed, clicked, and read "allowed" as "the hole is open". ⚠ **That is a conclusion from an
   unproven premise, which is the same error as counting silence as success** — and the second one
   it committed in the same run, below. The repaired harness measures the pixel and reports
   **UNREAD** when the premise fails, never FAIL.

⚠ **An unexplained difference, recorded rather than resolved**: the repaired harness printed
`per-monitor DPI aware: False` — `SetProcessDpiAwarenessContext` refused — and yet read *physical*
coordinates, where the first harness, launched the same way in the same session, read virtualised
ones. What differed was not established. The verdict does not rest on it: the driver, which is
per-monitor aware, named the obstructing window itself.

## The pass tells the truth and its exit code does not

`scripts/drive-demo-interactive.ps1` has no `exit` path, so it returns 0 whether its failure and
unread lists are empty or not. For the human it is written for this is harmless — the summary
distinguishes three outcomes and names every unread reading, which is plan 00033's whole subject.
For a **caller** it is a trap, and item 17's harness fell in it: it read `exit = 0` and announced a
pass over a run with four failed assertions and one unread reading.

⛔ **Continuing past a bad step and exiting 0 are different decisions.** The first is deliberate and
documented — one bad step must not cost the whole pass. The second is an accident of there being no
`exit` statement, and nothing records it as a choice. Open item 18.

The wider lesson is the one this repository keeps paying for, arriving this time from outside the
script that was hardened against it: **a harness is not trustworthy because the thing it wraps is.**
Plan 00033 made every step of the pass judge the state it changed, and a forty-line wrapper around it
reintroduced exactly the defect by reading one integer.

## The demo's View menu is out of reach at 200% scaling

**Superseded 2026-11-06 — View was never opened in that run.** Its frame shows the File menu, and the section
*The View menu was never out of reach at 200%* says what it showed. What follows stands as it was written.

Measured on JANUSWAX2's console at 200%, where the demo is `2200x1440`. The View menu already scrolls
at 100% — `AGENTS.md` §9 says new demo items belong in a submenu for that reason — and at 2× the
colour-blind palette entry falls outside the popup entirely, so it is **absent from the automation
tree** and the driver correctly reports it as a part that is switched off or out of view rather than
missing. Four of the attended pass's assertions failed there, none of them about the guard under test:
the palette tick, its reading, and the splitter and map drags, whose coordinates are client-relative
to a `1100x720` window.

So a by-hand pass at a scaling other than 100% exercises less than it appears to, and the frames it
does capture are still a look at that scaling, which is worth having. The popup case was read through
the **pane context menu** instead, which does not scroll.

## The pass's exit code now carries its verdict, with the distinctions intact

Open item 18, fixed the day it was found. The choice was between one line — non-zero when either
list is non-empty — and four that mirror the summary's own outcomes, and Brian took the four:
flattening them would discard exactly what plan 00033 built the summary around, which is that **a
reading that was never taken is a different answer from an assertion that failed.** A caller told
only "something was wrong" has to go and read the prose, which is the position that produced the
defect in the first place.

```
0  every step took, and every assertion was taken and held
1  something did not hold
2  nothing failed, but a reading was never taken, so some step proved nothing
3  the pass did not finish, so the lists cover only the steps that ran
```

Ordered so the **weakest claim wins** — a run that did not finish is never reported as a pass, and a
failure outranks an unread reading — and placed inside the `finally`, so it is the last word whether
the try completed or threw. Informative codes rather than a bare 0/1 follow
`scripts/drive-demo-uia.ps1`, which already distinguishes 3 absent, 4 unavailable and 5 demo-gone for
the same reason.

Two facts made this safe to change in the same branch as item 17, both checked rather than assumed:
**nothing in the repository invokes this script**, so no caller depends on the old 0; and the only
test over it reads its *source* for `Write-Output`, which an `exit` does not add. The global rule
against a bare `exit` is about a script surviving `.`-sourcing under an editor host; these wrappers
are `pwsh -File` entry points and the siblings beside this one already exit this way.

⭐ **Proven at no cost to anyone's desktop, by running it where it cannot possibly work.** From a
non-interactive SSH session there is no desktop to drive, so every step fails or goes unread — and
the pass now exits **1** where it previously exited **0**. The absence of a desktop is what makes the
run fail, so the proof needs nothing but a shell. A verification that would otherwise have cost an
attended pass cost a single SSH command, which is worth remembering the next time something looks
like it needs a window.

## An open menu lasts only while its window holds the foreground

XamlQuality measured this in a third Windows Sandbox session on Avalonia 12.1.3 with Fluent and landed
it on 2026-10-13 in `docs/ai-drivable-ui.md` §5 and its drivable-ui skill, pull request #73. It
settles the one disagreement left over from the 10-08 batch, and **it replaces both positions rather
than choosing between them.**

- ⛔ **This repository's mechanism was wrong.** A window that *held* the foreground kept its menu open
  through `BringWindowToTop`, `SetForegroundWindow`, `SetWindowPos(HWND_TOP)` and `AttachThreadInput`
  followed by both, whether a click or the access key had opened the menu. A raise dismisses nothing.
- ⛔ **Their first reading was too strong.** When another application took the foreground, by a call or
  by a click, the window was deactivated and its menu closed **within 15 ms** — before any raise. So
  raising the window back finds the menu already gone, which is the behaviour this repository saw and
  attributed to the raise.
- ⚠ **And the reconciliation recorded here earlier that day was right about the outcome and wrong
  about the cause.** It drew the line at "already active" versus "not in front", which tracks the
  foreground closely enough to predict every case correctly, and for the wrong reason. No way was
  found to leave a menu open on a window that does not hold the foreground, so the two framings cannot
  be told apart by outcome — only by mechanism, which is why it took a measurement aimed at the
  mechanism to separate them.

The practice is unchanged, and now rests on the real cause: **open a menu once its window holds the
foreground, and click the item without raising or clicking the window in between.**

Two consequences are new here:

- ⛔ **A click on the window's own title bar closes the menu**, with no change of foreground at all. A
  driver must not touch the title bar between opening a menu and clicking an item of it.
- ⭐ **A window behind another needs no raise.** A click on its menu header — where the obstruction
  guard finds that header uncovered — activates the window and opens the menu in one click. That is a
  *positive* argument for the refuse-rather-than-raise rule, which until now rested on politeness and
  on a mechanism that turns out not to exist: the raise was not merely rude, it was never required.

⚠ **Not measured by either repository**: a window covered by an **always-on-top** window, which keeps
the foreground. A driver's obstruction guard refuses such a click, so the case is guarded without
being understood.

The lesson worth keeping is about how the two wrong answers survived: both were **consistent with
every outcome anyone had observed**, because the foreground changes in exactly the situations a raise
is wanted. A rule that predicts correctly can still name the wrong cause, and nothing but a
measurement aimed at the cause will show it — which is what UI Automation's `SetFocus` on the window
throwing *"Target element cannot receive focus"* during that run is a reminder of: the obvious
instrument is not always the one that answers.

## Every mutation set carries a green control, and the harness refuses one that does not

Brian, 2026-10-22, choosing between a harness refusal, a test over this repository's sets and a rule
left in prose. A green mutation's run is the only one in which a test that fails under every mutation of
its set shows: on 2026-10-20 a test of the harness read the set it belonged to and failed under all 38
of that set's mutations, every red one read as killed as declared, and only the green one went red. **So
a set holding red mutations and no green one is a setup fault**, refused before anything builds, like a
test file in which the reader finds no test. It is judged on the whole set, never on the part `--only`
or `--shard` chose, or a shard dealt only red mutations would be refused. ⭐ **A refusal in the harness
rather than a test over this repository's sets, because the rule is the method's**: it travels with the
harness to the runner open item 23 converges on. A check for a test killed by every mutation of its set
was weighed and left out — as a fault it misfires on a small set aimed at one test, which every mutation
kills legitimately, and beside a green control a warning says nothing the control does not.

## The proof harness opts its builds out of Avalonia's build telemetry

Brian, 2026-10-22: every build and test run `scripts/mutate-behaviour.cs` starts carries
`AVALONIA_TELEMETRY_OPTOUT=1`, sequential runs as well as `--parallel`'s shards.
`Avalonia.BuildServices` runs `AvaloniaStatsTask` before every compile, and the task starts a collector
that posts usage to Avalonia's API; on 2026-10-20 one kept its working directory in a worktree for about
45 minutes after its build, so the harness had to leave that worktree behind. The variable is the
package's own — read out of `Avalonia.BuildServices.dll` 11.3.2, not remembered — and the one tier that
refuses an opt-out is Avalonia Accelerate, which DiffView does not use. A developer's own builds are
untouched: the variable is given to the harness's children only.

## A document's sole leading title is not part of any heading path

Brian, 2026-10-22, settling open item 22 — ⚠ **a drift from plan 00034's decision 6, recorded here; the
plan stays as approved.** Decision 6 makes a section's identity its heading path and a hash, and step 2
built the path from every ancestor, a document's own top-level title among them, so `## 1. Hard
invariants` in ClaudeForge's, OpenForge2k's and DiffView's `AGENTS.md`, each titled differently, was
three rules to the tool, and every take between two of them was refused for want of a parent. A
document's top-level heading, when it is the only one and the document's first heading, is the
document's title and is left out of every heading path; the global `CLAUDE.md`, whose two top-level
headings are sections, keeps its paths. ⛔ It lands before step 8 writes a key to disk, after which a
key's shape is a migration.

⚠ **Landed the same day, with two readings the decision leaves open and one cost.** *The top* is the
outline's and not level 1: the title is the first heading when every heading after it is deeper, because
a path is built from what sits under what — `## T` over `### a` read as `# T` over `## a` did before,
and still does. *A document of one heading* is all title. The cost: whether a document has a title is a
property of the whole document, so a take or a drop that would give it one or take it away renames every
section under it, and step 6's guard refuses it — a childless `# Fable family` can no longer be dropped
from the global `CLAUDE.md` — and two copies of one file that differ in it share no path. Measured that
day, no copy does: the 26 project files under `C:\c\cl` with a heading all have a title, and the global
`CLAUDE.md` on this box and on JanusHalo opens on the same two top-level headings.

## The converged mutation runner is a dotnet tool from XamlQuality

Brian, 2026-10-22, settling open item 23. `scripts/mutate-behaviour.cs` and
`Bennewitz.Ninja.XamlQuality`'s `tools/mutate.cs` are two runners of one idea, each with what the other
lacks. One runner takes both, shipped as a dotnet tool from XamlQuality beside `theme-audit`, where the
other runner and a tool's packaging already are; DiffView and XamlQuality each retire their local copy
for it, and `docs/mutation-proofs.md` goes with it. AssemblyQuality, which Brian had named, CodeQuality
and the `bbpkg` template were weighed and passed over — open item 23 has the table. ⛔ **The move starts
only on Brian's word.**

## Plan 00034's decision 13 kept its reason and lost its wording to the proof harnesses

Recorded at plan 00034 step 7, 2026-10-22 — ⚠ **a drift from the plan's decision 13, recorded here; the
plan stays as approved.** The decision reads *no synthetic driver; nothing under `scripts/` is touched —
but the `src` gates are paid*, and its reason is the first half: `scripts/drive-demo` judges the library's
rendering, and a second app adds no platform for it to judge. The second half has given way twice, each
time for a proof harness and never for a driver. At step 6, `scripts/mutate-behaviour.cs` was generalised
so that each step's proof is a set committed beside its tests. At step 7, which paid step 11,
`scripts/mutate-gates.cs` gained four mutations for the accessibility gate's third subject — the touch
step 5 foresaw, because a full run fails on any guard no mutation trips first, and nothing else trips the
new floor first. ⭐ What holds is the reason: nothing under `scripts/` drives the app, and every step is
proven headless.

## Plan 00034's durable store is a decision file each save writes beside its baseline

Recorded at plan 00034 step 8, 2026-10-22 — ⚠ **readings the plan leaves open, made rather than assumed;
the plan stays as approved.** Decision 10 says what the durable store holds and that it outlives the run,
decision 9c what a take records, and §7 that the store is content at rest, written only where the
operator points; none says when the store is written, where it goes, or how a later run asks it anything.

**When: at save, never as each decision is made.** The file describes the baseline written beside it. A
take recorded as it is made would tell the next run that a rule went into a baseline that may never be
saved, and decision 9c's edited flag and result exist only once the operator has finished editing, which
is the save. ⚠ The cost is that a review abandoned or crashed before its save loses its decisions
together with its accumulator; a decision outliving the text it shaped would be the worse failure.

**Where: `<name>.decisions.json`, beside the baseline and its report**, and refused over a file the
corpus read as they are. Each save writes every run's decisions — the earlier runs' as they were read,
this run's after them — so the newest file is the whole history, and the report beside it lists this
run's and counts the rest. It is written whole beside itself and moved over, because a torn write would
lose every earlier run's decisions where a torn baseline loses one save. ⚠ How a later run is pointed at
the file is the start-up's, which none of the plan's steps names.

**The shape: JSON at version 1, read strictly as the manifest is.** A key, a kind, a value's shape or a
version the reader does not know is refused rather than skipped, because a decision dropped in silence is
a rule offered again, or one never offered again, with nothing to say why. ⛔ The kinds are closed at
decision 10's three, so a deferral cannot come in by hand either, and a take's hash is checked against
its text, the two being one fact written twice.

**Decision 9c is read at save.** A take this run made is compared with the accumulator's section at its
heading path while it is still what that section follows from: the last take or drop there, a leave
writing nothing to the left. The same text, and the take is kept as taken; different, and it is edited,
with that section as its result; none, and it is edited with no result, the baseline holding no rule
under that path any more. A take a later take replaced is history, kept as taken. Two sections at a
take's path refuse the save, as they refuse a take or a drop, because what the take became cannot be
told.

**Presented means the store has decided nothing about that exact version.** `DurableStore.StandingOf`
answers a candidate's section with the latest decision about its identity, so a reworded version is a
new one and is offered, and an identical one — on the machine it was decided on or any other — is
answered and is not. ⭐ Where the section's path follows from an edited take of that very candidate, the
candidate is asked instead, its hash now against the hash taken — *your edit stands* or *re-review* —
unless a later decision is about this exact version, so a rewrite reviewed and left stays left. ⚠ A
source is known by its label, so a candidate relabelled in a later run is answered by identity alone,
and its rewrite reads as undecided rather than as one to re-review. ⚠ Nothing in the window reads a
standing yet: the right still shows every section, decided before or not.

## Plan 00034's start-up is a command line naming a corpus, a seed and a decision file

Recorded 2026-10-29, between plan 00034 steps 8 and 9 — ⚠ **drift, recorded here because the plan is
frozen.** None of the plan's twelve steps builds the start-up, and the plan is done only by a real
consolidation, which needs one. Brian decided on 2026-10-29 that it is built now, before step 9, as a
change of its own, and that the window says the durable store's answer for the section at the right
pane's caret; each was his choice among stated options. The readings below are the start-up's own.

**The command line names everything and infers nothing.** `--manifest <file>` or `--list <file>`, exactly
one, then `--seed <label>` and `--decisions <file>`, each optional and each given once. A corpus is never
told apart by its extension or its content. A relative path on the command line is taken against the
directory it was given in, and a path inside a path list against the list's own directory, as a
manifest's are against the manifest's, so a list means the same thing wherever it is run from. An option
the start-up does not know, one with no value, or one given twice is refused with the usage, and the tool
exits 2: a tool that cannot start and reports success is the shape of defect this repository keeps
finding.

**The seed is the manifest's or the command line's, and never both differently.** Decision 9b: stated in
the manifest or chosen at start-up, never implied by ordering. Two different answers are refused rather
than one preferred, and none at all is refused with the labels to choose from.

**A decision file is read only when one is named, and before the corpus.** A first run names none. A
named file that is not there is refused, never read as empty, because a mistyped path must not open a
review that has forgotten every decision made before it; it is read first so that mistake is refused
before any corpus is walked. ⚠ The file names no target, so nothing stops a `CLAUDE.md` run being handed
an `AGENTS.md` run's file: the operator names it. The cheapest moment to give the file a target is before
the first real save writes one.

**Everything the corpus left out is said before the window opens**, one line for each file or directory
the report names and one for each count it keeps: a missing candidate, a file that is not text, the
pointers, the build and tool output pruned, a directory not entered, each copy and whether any candidate
holds it, an include that re-admitted nothing. Step 4 built that report and nothing showed it, and a
report nobody is shown is a candidate skipped in silence. A seed that is all the corpus holds is refused
there too, through the session's own `ReviewSession.WhyNothingToReview`, so the refusal is said before a
window opens rather than thrown inside one.

**The shell is code, not markup.** `App` applies Semi and the DiffView styles as the tests'
`BaselineTestApp` does, and adds nothing to what the accessibility and grid gates scan in `src`. Its
platform lifetime is the one part no headless test can start, so `Program.Run` takes the review as a
parameter and everything before that call is tested; a by-hand run judges the rest.

**The line under the panes says what the store knows as the right pane's caret enters a section** — the
section's name and `SectionStanding.Spoken` — and not as the caret moves within one, so a verb's outcome
stays until the operator moves on; moving to another candidate clears it. ⛔ Hiding a decided section was
the other reading of *presented*, and it is not available: the library's public folding is
`UnchangedContextRows`, which folds matching rows, and plan 00034 §4 rules out a library change.

## Plan 00034's staleness is read against what each candidate was last reviewed against

Recorded at plan 00034 step 9, 2026-10-29 — ⚠ **readings the plan leaves open, made rather than assumed;
the plan stays as approved.** Decision 11 says a candidate is stale only where it carries its own version
of a section the left has since gained or changed, and that a save warns on it rather than refusing;
decision 10 puts staleness in the session store; step 9's verification asks that a take of a section a
candidate has no version of leaves it unstale and a take of one it carries a differing version of marks
it. None says what *since* is measured from, what ends it, or what a drop does.

**Since means since the candidate last left the right pane**, which is where its review ended.
`SessionStore.MoveTo` records the accumulator's sections as they read at that moment — each heading path
with its contents — for the candidate leaving, and a candidate is stale where the accumulator's contents
at a path now differ from that record. The candidate on the right is under review against the
accumulator as it stands, so it is never stale; one never shown has not been reviewed, and will be
against the accumulator as it then stands; and one shown again is reviewed again, its next departure
replacing the record. ⚠ So passing back through a candidate on the way to another clears what was stale
under it, as reviewing it does: the window cannot tell a look from a pass, and what it shows on arrival
is the diff against the accumulator as it stands.

**Read, never marked.** `ReviewSession.Staleness` compares the record with the accumulator's live text
whenever it is asked, so typing in a section counts as a take does and a take undone stales nothing:
nothing has to be unmarked, and nothing can be forgotten.

**Its own version means one the accumulator does not now hold.** A candidate carrying exactly the version
just taken shows nothing at that section, so it is not stale there — step 9's *a differing version*. A
path held twice is compared as the run of sections at it, in order, so staleness reads what a take
refuses: it warns, and refuses nothing.

**Gained or changed, never lost.** A section the accumulator has lost since — dropped, or deleted by hand
— stales nothing. Decision 11 names a section gained or changed, and a drop decides the rule whole: were
it to count, every candidate carrying any version of a dropped rule would be stale at once, the wall
decision 11 narrows away. A section taken again after its drop is gained, and stales as any take does.

⚠ **Nothing reads it yet but the tests.** Step 10's save is where decision 11 warns, and its provenance
report where an accepted staleness is recorded.

## Plan 00034's save over stale candidates is made twice, and its decision file names its target

Recorded at plan 00034 step 10, 2026-10-29 — two choices of Brian's that day, each the recommendation among
stated options, and the readings made around them. Decision 11 says a save lists the stale candidates and
asks; the plan does not say how it asks. And the decision file's missing target, which the start-up's section
above left as a caveat, is closed here, before the first real save writes a file.

**The acknowledgement is a second save.** Of a second save, a confirmation dialog and a checkbox beside the
button, the second save was chosen because it needs no new window or markup, so no accessibility subject, floor
or gate run, and it says its warning where the window says every other outcome. The first save over stale
candidates writes nothing and asks for no file: it says which candidates are stale where, and that saving
again accepts it. A second save over the same staleness and the same accumulator text opens the dialog and
saves; anything changed in between — a take, typing, a move that changes what is stale — is asked about again.
A save with nothing stale is made once. Each save that writes uses up its acknowledgement, and one the dialog
ends without a file keeps it, nothing having changed.

**The writer holds the rule as well.** `BaselineOutput.Write` takes the staleness accepted and refuses, before
a byte is written, unless it is exactly what the review is stale at now. Decision 11 warns rather than refuses,
and the warning is the window's; a refusal below it only means a caller skipped the warning. The report lists
the staleness accepted after the decisions, candidate by candidate, or says that none was.

**An edited take is said as edited.** The report's decisions are this run's as the save reads them —
`DurableStore.Reconcile`, step 8's reading — so a take the saved text holds changed reads *taken, then
edited*, one whose path the saved text holds no section at reads *taken, then removed*, and only a take the
text still carries as taken reads *taken*. A take a later take replaced is history and stays *taken*, as
step 8 settled. Decision 9c names this the one line of the report that can be a quiet lie.

**The decision file names its target — drift from the plan.** A save writes `"target"` and `"scope"`, the
manifest's own keys, beside the version; the reader requires both, refuses a blank target, and takes a scope
as text or null. The start-up compares the file's target with the corpus's once the corpus is read, which is
the first moment its target is known, and refuses a file for another one, naming both; a file name differing
only in case is the same target, as decision 12 compares targets. ⚠ The version stays 1: no real save had
written a file, so no file anywhere lacks the keys, and a format changed before its first use needs no
migration.

## The libraries opt out of the solution's friend grants

Open item 24 brings DiffView into the family's repository conventions — `docs/repository-conventions.md` in
Bennewitz.Ninja.Templates, enforced by `scripts/repo-conventions.cs`, the template's copy — and one of them is
solution-wide friend grants: a generated `AssemblyInfo.InternalsVisibleTo.cs` that the root
`Directory.Build.targets` links into every project, so that each project's internals reach every assembly the
repository builds. A project may opt out with `SolutionFriendGrants` false and keep grants of its own.

**Brian chose on 2026-10-30: every project but the two libraries takes the generated file.** `DiffView.Core`
and `DiffView.Avalonia` opt out and keep granting to their own tests alone; the demo, AgentBaseline and the test
projects take it, and the demo and AgentBaseline delete the grants they declared. ⚠ **It is the granting side
that opts out.** An opted-out project still *receives* everyone else's grants, so what keeps a host off a
library internal is the library declining to grant, never the host declining to take. Plan 00034 decision 1
keeps AgentBaseline on the public surface, and with the libraries opted out the compiler still holds it there,
and the demo with it. Read back from the built assemblies: each library grants its own tests alone, and the
demo and AgentBaseline grant all seven of the repository's assemblies.

**The demo's grant to its tests now comes from the generated file.** *The demo loads on `Opened`, and the smoke
snapshot zeroes the build time* records the demo granting `DiffView.Avalonia.Tests` `InternalsVisibleTo` for
that one seam. The seam still has its grant; it is no longer the only one the demo makes.

**CI's `conventions` job prepares the local feed first, unlike the template's.** The check evaluates every
project after a restore, and the demo restores `LayeredEditors.Avalonia.Diagnostics` from the local feed
`scripts/pack-diagnostics.cs` fills, so the job fetches the reference sources and packs that feed before it
checks — the two steps every other job takes before it restores. The release runs `check --release` after the
same two steps and before it builds.

**What stays Brian's.** `repo-conventions apply` writes GitHub's settings and rulesets; its dry run over this
change sends only what GitHub already holds. `conventions` joins `requiredChecks` once it is green on `main`,
with `apply` run again then, and PR #2, another session's early version of this work, is superseded — its
closing is his or that session's.

## Both quality packages at 1026 and 1029, every rule re-read here

Open item 14 moves `Bennewitz.Ninja.XamlQuality` to `2026.4.1026` and `Bennewitz.Ninja.AssemblyQuality` to
`2026.4.1029`, the latest of each on nuget.org, on Brian's word of 2026-10-30: after item 24 and on a branch of
its own, so that one full gate run covers item 24's grants as well. Plan 00028 is the precedent, and its
standard holds — a rule is adopted only if it can fail here, and a guard counts only when a committed mutation
makes it the first assertion to fail.

**Every rule was read over one commit at both pins.** A scratch probe, never committed, read every rule either
package ships, found by reflection so the one source compiled at both pins: each XamlQuality rule over the
library's markup, the demo's, AgentBaseline's and all of `src`, with their assemblies and without, and each
AssemblyQuality rule over both libraries, the demo, AgentBaseline and the library's test assembly, as
constructed by default and as the gates configure them. It ran at `2026.3.928` and at the new pins over
`eb0012c`. No rule id moved in either release, and none of the 80 readings both pins take moved — the same
counts, the same findings and the same skipped subjects; only `BNXQ1003`'s skip reasons are reworded, and
`TemplatePartTests` keys its skips on their subjects. At the new pins the suite runs 981, healthy, the theme
audit's report and compat dictionaries come out unchanged under its new colour model, and the build is clean
under warnings as errors.

| Rule | At the new pins | So |
|---|---|---|
| Every rule adopted or declined before | the readings of `2026.3.928`, unchanged | each decision stands |
| `BNXQ1010`, list rows draw a background | 0 inspected on every subject; given no assemblies, it skips the one `ItemsSource` | **declined**: no list, combo or tab row here |
| `BNAQ1005`, every grant names an allowed assembly | each library with its own tests allowed: 1 grant read, 0 findings; each list over the other library: 1 read, 1 finding | **adopted** |
| `BNAQ1006`, references resolve and stay granted | 20 references read in the model and 1042 in the UI assembly, 0 findings, 0 skipped | **declined** |

**`BNAQ1005` holds each library to its own tests.** `src/AGENTS.md`'s first rule — the two libraries share their
internals with their own tests and nothing else, which item 24 decided — was guarded by nothing but the two
projects' files, and a library that takes the solution's generated grants still compiles: measured for both, so
the compiler does not refuse the change that would let every host here reach the library's internals.
`AssemblyQualityTests.No_library_grants_its_internals_beyond_its_own_tests` gives each library an
allow-list of its own, because the rule allows the same names in every assembly it scans, and a list naming both
test assemblies would pass the model granting to the UI's tests. Each list is also its instance's control, read
over the other library, whose one grant it must report by its exact name. ⚠ The rule's README suggests allowing
the solution's own assemblies, the family's convention, which here would pass a library granting to the demo; the
lists are narrower because item 24's decision is.

**`BNAQ1006` has nothing here it could fail on.** It resolves each reference into an assembly outside the scan
against the version that loads, and each reference to an internal against its provider's grants. Here the
versions that load are the versions compiled against, and a withdrawn grant fails the build of the assembly that
used it before any test runs — which is why the rule's README runs it at a provider's release, against the
consumers already published. DiffView publishes nothing yet (open item 3), so it has no such consumers; it is
worth reading again once it does.

**`BNXQ1010` has nothing here to read.** Its subject is a list, combo or tab row generated from `ItemsSource`, and
the one `ItemsSource` in this repository's markup is the text area's margin host, an `ItemsControl`, which
generates no such row. It is declined as `BNXQ1001`, `BNXQ1005` and `BNXQ1009` are.

**The proof.** `--guards` lists 88, six of them `BNAQ1005`'s, and the gate's seven mutations trip those six
first between them — a library taking the solution's grants, an instance allowing nothing or the other
library's tests too, and the gate's subject swapped for the UI assembly — each by `--only` first and again in
the full run. The full run over `3c39ffe`, which the two pins, the new gate and item 24's grant changes each
owed, gave all 123 mutations as declared — 119 killed by the test each names, 2 by the build and 2 green by
design — and tripped all 88 guards first, with no `inert-at-pin` marker standing; the suite runs 982 under
`catch-crash --expect auto`.

**It was the second run over that commit, with MSBuild's node reuse off.** The first lost three mutations to
`MSB4166`, *child node exited prematurely*, in three of its four shards and in the same thirty seconds, with no
failure file written. Its other 120 verdicts were as declared, and the second run's tests killed all three, so
none of them was a compile error. Three builds in separate worktrees failing together points outside them, and
what ties separate builds together is node reuse: a worker node outlives its build and is handed to the next,
whichever session starts it, so anything that ends a node ends the build holding it. The second run set
`MSBUILDDISABLENODEREUSE=1`, and its workers were read running with `/nodeReuse:false`, each build's own. That
it was clean is consistent with node reuse being the cause, and does not prove it. It took 25.5 minutes, beside
other sessions' builds, where four worktrees took 11.5 on a quiet box; how much of the difference is node reuse
being off was not measured.

## The overview map docks left by default

Brian's preference, 2026-10-30, on first seeing AgentBaseline's review window: the map on the left, as defaults
go. Plan 00008 made the dock a choice and kept `Right`, where the map had always been, and it registered
`MinimapPlacementProperty` with no default at all, so the enum's zero was the default. The property is
registered as `Left` now. `DiffViewer` shares the registration by `AddOwner`, so one line moves both views, and
AgentBaseline, which sets nothing, follows it. The enum keeps its order, `Right` still zero, so a value a host
stored still names the side it named.

**The template still puts the map in the right-hand slot, and the tests lean on that.** Only
`ApplyMinimapPlacement` moves it, on the template path and on a change, so a view that sets nothing now takes
the template path with a value the template does not already show, which
`The_map_docks_outside_the_left_pane_unless_a_host_says_otherwise` holds on both views. The two tests of a
placement set before the template applies set `Right` now, because setting `Left` would be that test again.
With the template already showing the map on the right, what tells that the host's `Right` was applied is the
header spacers, which the placement alone sizes, so both assert each header over its pane. Each was proven able
to fail: with the registration back at the enum's zero, exactly the two default tests failed, and with the
template path's `ApplyMinimapPlacement()` taken out, all four did, among nine.

**Every frame showing the map moved, 54 of the 64, and 22 of them had been stale since plan 00008.** The sweep
`AGENTS.md` §5 describes found it. On the commit before this change, with nothing changed, those 22 already
differed from what the code draws by 0.29 to 0.46% of their pixels, every differing pixel in the right header's
text, which each baseline draws 8 px further right than the code does. That is plan 00008's correction of the
header boundary, which stayed under the comparer's half a percent, so no test failed for those frames and none of
them was regenerated; the whole-view frames rendered after plan 00008 matched exactly. The 54 were rendered in
WSL, from a clone in its own filesystem, and reviewed by Brian before they were committed. With them in, all 64
match what the code draws at a differing fraction of zero.

**The full gate run went over the change before it was committed.** The library's and the demo's markup are
gated subjects, so the change owed a full `scripts/mutate-gates` run, and `--parallel` cannot see uncommitted
work: it cuts its worktrees from `HEAD` and refuses while `src` or `tests` is dirty. Brian asked for the run
while the frames were still under review, so it went over a commit no ref names, written through an index of
its own and holding exactly the working tree's tracked files, from a worktree detached at it. That is the tree
the change's two commits end on, compared by hash as they were made, so the run is theirs. It gave all 123
mutations as declared, 119 killed by the test each names, 2 by the build and 2 green by design, and tripped all
88 guards first, with no `inert-at-pin` marker standing.

**Each changed frame was also read against the frame it replaced.** Outside the map, every one of the 54 is its
old frame moved 22 px to the right, row by row within the comparer's 8 a channel, the status strip staying where
it was. The rest is accounted for: in the 22 stale frames the right header's title starts 8 px further left, and
in the two find frames so does the focus underline beneath it, which is plan 00008's correction; in three menu
frames a menu that moved with its pane overlaps the status strip, which did not move; and the overview map's menu
opens beside the map on its new side. No colour, text or mark changed in any of them.

## The parts reference: what the plan left to the reading

Plan 00030 generates `docs/template-parts.md` in `TemplatePartReferenceTests`, as approved. Six things the work
settled that the plan did not.

**`OutputDrift.Check` writes a received copy for a stale file and none for a missing one**, read off the package
rather than assumed, so the test writes that one itself. A reference someone deleted is the same drift as one
that moved: the failure says the fresh one is beside it, and `scripts/gen-template-parts` restores it byte for
byte, like any other.

**The drawn controls are derived, not listed.** A control with no theme in the scan is drawn, and the controls
table says so, so the placement names only the controls a parts table shows, and a new control needs placing only
if it is themed. The first check holds that derivation up: a templated control with no theme fails it rather than
reading as drawn, and each control a table shows has exactly one theme in the library's markup, because a table
shows one, and because a literal that stopped naming the library's folder would otherwise match nothing and pass.
The margins are read off the pane's own `LeftMargins`, so *built by the pane* is the pane's answer and not a base
class's.

**The test's own reading takes every spelling Avalonia does, which the anchor alone would not have made it.** The
rule's reading of an element is internal to its package, so a target written `{x:Type dv:Thing}` and an id written
as a property element are read here too. The anchor holds the two readings equal only on the spellings the themes
the rule reads actually use, and it reads nothing of the strip's or the header's, so those two spellings are
proven by scratch mutations and not by the anchor. An independent review of the branch found both, and the two
paths above.

**The anchor carries a positive control**, by §5's rule about a reading that asserts only that nothing is wrong:
compared with a reading that read nothing, the declarations agree. So the rule must have read a theme of every
control a table takes from it, which is every control but the two it has no entry for. A scan handed no
assemblies trips that and writes nothing, where the comparison alone would have reached the drift and offered a
reference with a dash in every *Looked up in code* cell.

**Read against the hand tables of 2026-10-01, cell by cell by a script, two things differ, each by the plan's own
rule.** `ChangeMarkerMargin`'s base class also names `AbstractMargin`, which the hand table wrote on the first
margin alone, one rule now writing both rows. And `PART_Pane` follows `PART_FindBar`, the part before it in the
unified template, where the hand table had it among the side-by-side panes.

**`scripts/gen-template-parts` asks nothing before it rewrites the reference.** It does more than hand over to a
file-based app, as the wrappers beside it do, so it follows the family's script convention, a dry run, tagged
output, exits 0, 1 and 2, and no bare `exit` under an editor's host, but for that convention's question. Running it
is the request, the plan says it rewrites, and git holds what it replaces.

## The sync to Templates' `2026.4.1103`, and `packages.push`

`scripts/repo-conventions.cs` is the template's blob and nothing else. It brings two rules and DiffView meets both
as it stands: the root `.gitattributes` gives markdown `eol=lf`, and no `Bennewitz.Ninja.*` package a library or
an app takes here adds an assembly without `IsTrimmable`. `check` passed over the copied script before anything
else changed.

**`Microsoft.VisualStudio.Threading.Analyzers` came with the sync, for two rules alone.** `VSTHRD101` and
`VSTHRD110`, in the template's own words and at its pin, the rest off. Inspections had measured the package on this
repository: these two were silent, and the build is clean with them on. Silence would also be what a rule switched
off looks like, so a probe holding both shapes was built in a library, a test project and a file-based script:
each failed naming both, and none named `VSTHRD200`, which is off. It is private, so no package carries it, and the
gate on the model package's dependencies still holds.

**The release goes on naming its ids rather than reading `packages.push`.** The template's reads them through
`release-target.cs`, and what the convention asks is that a publishing workflow push each id by its exact file,
which this one does. It has never run, so a publishing step rewritten here would reach its first run unproven, at
the one moment a mistake is permanent, and this repository's move into AppKit replaces the workflow with the
template's anyway. So three places name the ids, and `PackagesPushTests` is what makes them one fact, comparing the
file with what the solution packs and with each of the two publishing steps. Its proof set is committed, a green
mutation swapping the file's lines because the file is a set.

**`packages.local` was not added.** Nothing here packs that is not pushed, the file would be empty, and
`PackagesPushTests` compares the solution's packages with `packages.push` alone, so a project that is packed and
meant to stay private fails until someone decides what it is.

## A view chosen from the demo's menu starts a build, and two tests pumped for it

`DemoActionLogTests.A_chord_is_written_as_the_command_it_ran_and_typing_is_never_written` failed once over the sync,
`Expected: 0`, `Actual: -1`, on a box other work had at full load, and passed in the next run.
The sync had nothing to do with it. Choosing the unified view hands it the sources, which starts a build on the
thread pool, and the test pressed F7 after nothing but layout passes, the shape `AGENTS.md` §5 forbids. On a slow
enough box F7 met a view with no changes to walk.

**Repeating the run could not have shown this.** Six full runs under fixed seeds passed, because what the race
needs is a slow thread pool and not an order. What showed it was holding the build back 1.5 s on the worker: on a
quiet box the test then failed at that assertion with those values, and with the wait added and the hold still in
place it passed. `A_context_menu_choice_is_written_as_its_verb_and_the_demo_s_own_entry_by_its_header` had the same
gap and could not show it, reading only the log, so it took the same wait.

## The View menu was never out of reach at 200%

*The demo's View menu is out of reach at 200% scaling* read October's pass wrongly. That run's `06-view-menu.png`
is the **File** menu. `click left 96 17` named a point on View at 100%, and every verb takes physical pixels, so at
2× that point is on File, whose header runs to 111 px: this run read View's header at 129×64 from there.
`ColourBlindPalette` was absent because its menu had never opened, not because it had scrolled out of one, and the
534 px popup was File at its natural height, not a limit on anything.

The other two failures were the same mistake, as that section said, and nothing acted on it. `539,150` pressed the
left pane's text, which is why that run's frame reads *Ln 2, Col 28*, and the failure message's polygon was a guess.
`1089,90` landed above the panes. Item 19 replaced the click with an id and left the drags, and item 25 then moved
both their parts at every scale, so `main`'s pass could not have exited 0 at 100% either.

⛔ **A number in the pass is a number at one scale and one dock.** Each drag now reads its part's bounds from UI
Automation as it runs. A rehearsal against a stand-in driver and reader, over the left-docked layout at 1× and 2×,
came before any desktop was borrowed: `main`'s pass missed both drags at both scales, the changed pass hit both, and
the real run then pressed exactly the points the rehearsal predicted.

**The scale is the demo's own word.** `AppliedDPI` is written at sign-in, so it read `0x90` with the panel at 200%
until the machine restarted, and the per-monitor `DpiValue` is relative to a recommended scale. `-ExpectScaling`
reads the demo's `Window:` line for this run alone, and fails a pass at any other scale.

**A pass can start over SSH, and the foreground is the catch.** A scheduled task whose principal logs on
`Interactive` runs in the console session with no password stored, which is how this run started and how
`GetDpiForMonitor` read 192 from inside that session. JANUSWAX2's foreground lock is 2,147,484 s, so it never lapses
and a demo a task starts does not take the foreground. The first attempt minimised every window as Win+M does, and
a full-screen window still held the foreground from the first click on: every click and key was refused and nothing
reached that window, which is the guard working. What brought that window back was not established. After a restart,
with nothing else open, the same steps ran clean. ⚠ `-WindowStyle Hidden` did not hide the task's console there, so
a task shows on the screen of whoever is at the machine.

## DiffView stays in its own repository

Templates' `plans/00009` imported a copy of DiffView into `Bennewitz.Ninja.AppKit` on 2026-11-06, from `main` at
PR #45, and Brian decided the same day that it comes back out: this repository stays the only home of DiffView's
development. His intention is that DiffView will *"eventually build upon appkit and other conventions from
templates and the inspections/quality libs"*, and that those *"aren't all yet ready to consume"*. So DiffView takes
each of them when it is ready, rather than moving into one of them now.

The items held for the import are free. What had waited for it landed here, and the commits that reached AppKit
before this was settled are copies of it, apart from two that re-pointed proof sets at AppKit's layout and have no
use here.

## What a mutation's build pays for

A gate run had reached 35.6 minutes on a loaded box, a sample of it finding 70% of the time in building, and item 27
set out to build less: no restore, and the test project rather than the solution, with the new analyzers' compile
cost named as a suspect. Measured on a quiet box, the largest single cost was none of the three.

**It was the stamp.** `Bennewitz.Ninja.AutoVersioning` takes `BuildTimestamp` afresh at each evaluation and makes it a
`CompilerVisibleProperty`, so it lands in each project's generated editorconfig, the compiler's inputs change, and
`CoreCompile` runs in every project on every build, however little changed: in all four projects of the test project's
closure on an unchanged tree, and in none with the stamp held. Both harnesses now hold one for a run. On a gate-file
edit that takes a build from 9.8 s to 4.1, and on anything else from 9.3 to 8.3. Skipping a restore that is not owed
is worth about 1 s on either, which is what the stamp is worth away from a gate file; the test project 0.3 s of 7.2
with no restore either way, and nothing on a gate file; the analyzers cost 0.3 s of 7.7.

**A trim stays if every verdict does.** That is the test item 27 set, so the test project stays despite its size. It
changes no verdict and costs nothing, the solution being rebuilt once where a tree outlives the run. The analyzers
stay for the opposite reason: 0.3 s does not pay for a mutation's build differing from the one CI makes.

**A held stamp makes these builds incremental for the first time**, so a stale output could change a verdict where
recompiling everything used to hide it. So the old harness and the new ran the whole set over the same source, and
they agree on all 123 verdicts and all 165 first trips, line for line, at 12.8 minutes and 8.8. That is one run of
each, the new one first, and the 8.8 includes shards no longer making a closing rebuild their throwaway trees have no
use for.

**Node reuse stays off, and that is a price.** With it on, a build as it was takes 6.1 s rather than 9.3. But a
reused worker node is handed to whichever build asks next, in any session, and a run that loses mutations to `MSB4166`
has to be made again, as item 14's first was. Until now that rested on whoever started the run remembering it. Each
harness sets it now, with the telemetry opt-out and the stamp, for every build and test run it starts.

**What this does not reach.** An ordinary `dotnet build` here still recompiles every project every time, because a
harness can hold the stamp only for the builds it starts. That is AutoVersioning working as designed, a version
stamped per build, and whether a build that changed nothing should take a new one is that package's question. And a
lone build hides what a solution build costs beside three other shards, its three further projects compiling alongside
the main chain, so the 0.3 s may understate what the test project saves in a full run; the two were not separated.

`mutate-gates` restores on the mutation after one that edits what restore reads, because a revert leaves `obj/`
describing the project as mutated. `mutate-behaviour` restores only for the mutation itself. No set's build edit
changes what a restore resolves — they touch `IsPackable`, `PackageId`, `PublicVersion` and `DefaultItemExcludes` — so
nothing is wrong today, and a set whose edit does will need the same rule.

## Plan 00030's own reading retires with XamlQuality 2026.4.1109

Open item 30, on Brian's word of 2026-11-09. `Bennewitz.Ninja.XamlQuality` `2026.4.1109` carries Inspections PR #123,
the request this repository made on 2026-11-01: `TemplatePartRule.ReadParts` gives an entry to every top-level,
non-generic type the scan loaded that a theme targets, so a themed control whose code declares no part is in the
reading with its themes' parts and no constants or lookups. Here those are `DiffStatusStrip` and `DiffPaneHeader`, whose
parts `TemplatePartReferenceTests` had read from their themes in the scan's markup itself, held to the rule's reading
wherever both read. That was plan 00030's decision for the two, and the risk it named: *a release that gives a themed
control with no code parts an entry moves those two from the local reading to the rule's*.

**The pin moved first, with the local reading still in place.** At `2026.4.1109` and nothing else changed, the test's
second check compared the rule's new entries for the strip and the header with its own reading of their themes and found
them equal, and the committed reference came out byte-identical, the test running against that package's
`XamlQuality.dll`, compared byte for byte. Then the local reading went, and its check with it, and the reference came out
byte-identical again. The test reads nothing of its own now, and `docs/template-parts.md` does not move.

**One check is left, and an older pin fails it.** Before anything is written the test asserts that every control is
placed, that a templated control has a theme, and that each control a table shows has one theme, in the library's markup.
The second of those carries the strip and the header now: at `2026.4.1026`, run by hand with the new test, it fails
naming both, and nothing is written.

**Every rule was re-opened by its source.** The two tags' XamlQuality source differs in the template-part reading, its
report and the `parts` command, a project file that declares the library not yet trimmable, friend grants moved into the
repository's own file, and comments; every other rule's code is unchanged. `BNXQ1003`'s own check takes the new entries
down the branch that named the two in a skip before, and `TemplatePartTests`, which pins its skipped subjects and its
findings, passes unchanged. Item 14 read every rule at both pins over one commit; where the source moves in one rule,
the diff says which, and the gates' full run says the rest held.

**The proof is committed.** `tests/DiffView.Avalonia.Tests/Mutations/template-part-reference.json` holds the test to
each of its four assertions: a reading whose entries for the two go unread, the find bar left out of the tables, the
library's markup looked for elsewhere, and two drifts, a strip part renamed in its theme and the reference edited by
hand, beside a green control. All six ran as declared. ⚠ **Its first mutation is not the pin.** A pin moved in a set
changes what a restore resolves, the case *What a mutation's build pays for* closes on: `mutate-behaviour` restores for
that mutation's own build and not after its revert, so every run after it in the set or its shard would build against
the older reading. The rule is still owed by the first set that needs a pin moved; this one leaves the new entries
unread instead, which is what the older pin does, and the pin itself was run by hand.

**Ten owed sets were not run, because the pin cannot reach them.** `--owed` reads a set's pins file as one of its
inputs, so a moved pin owes every set, and item 28's did run all fourteen: that pin was an analyzer, and it reached every
project. This one reaches `DiffView.Avalonia.Tests` alone, the only project whose restore resolves XamlQuality.
AgentBaseline's ten sets build `AgentBaseline.Tests`, whose restore does not, so the only input of theirs that moved is
the props file's text, and a run of them would rebuild what it built before.

**The runs.** `--guards` lists 88 at the new pin, no marker standing. A full gate run in four worktrees over this tree
gave all 123 mutations as declared, 119 killed by the test each names, 2 by the build and 2 green by design, and all 88
guards tripped first, in 40.8 minutes on a box other work held at full load. The six proof sets on
`DiffView.Avalonia.Tests` ran over it in four worktrees, 78 mutations as declared and every declared test killed, in
49.6 minutes under the same load. The suite ran 990 of 990 on Windows, `Passed!`, and `catch-crash` judged the run
healthy.

## mutate-behaviour restores after a revert, and a moved pin owes only what it reaches

Open item 32: the two follow-ups item 30 found, on Brian's word of 2026-11-09, *"Yes, after item 30 lands"*.

**The build after an edit to what restore reads restores too.** *What a mutation's build pays for* closed on the gap:
`mutate-behaviour` restored for a mutation whose edit is to what restore reads and not after its revert, which leaves
`obj/` describing the project as the edit made it, so the build after a moved pin built against the version the pin had
been moved to. `mutate-gates` already restored on the mutation after one. `mutate-behaviour` now does the same, through
one helper, `Mutation.RestoresAfter`, which the run and `--list` both ask, so the listing test holds the rule. What a
listing cannot hold is the run's call site; item 30's set holds that end to end. It carries the pin itself now, moving
XamlQuality back to `2026.4.1026` as its first mutation, and the mutation after it fails another way at that pin, so a
build that did not restore would read the older reading's failure as its own and go `wrong-assertion`.

**Superseded 2026-11-12 — the set moves the pin no longer.** `TooltipCoverageTests` compiles against `BNXQ1011` since
open item 40, and no version before `2026.4.1111` has it, so the pin moved back to `2026.4.1026` was refused by the
build before the check could run. The mutation went. The listing test still holds `Mutation.RestoresAfter`, and
nothing holds the run's call site end to end: *BNXQ1011 holds the tooltips, and XamlQuality moves to 2026.4.1111*.

**Superseded 2026-12-14 — a fixture holds it again.** `RestoreAfterRevertTests` runs the harness over a fixture that
pins a package of its own, so a run that skipped the restore after a moved pin's revert goes `wrong-assertion`: *A run's
restore after a pin it moved is held by a fixture of the harness's own*.

**A moved pin owes only what it reaches.** `--owed` owed every set whose pins file changed, which after item 30's pin was
all sixteen, though the pin reached one test project; the ten it could not reach were left unrun on Brian's word. It
now asks what moved and whom it reaches. What moved is the pins as git holds them at the ref against the pins as they
are now, read as central package management reads them (`Pin.Moved`): a package pinned at another version, newly pinned
or no longer pinned. A set is owed where a marker in its tests names a moved package, or where its project's restore
resolves one, read from the `obj/project.assets.json` that restore wrote. A pins file that does not parse, or a project
nothing has restored, owes the run rather than guessing. A change to a set's own file, a test file or a file a mutation
edits owes it as before, so a set whose mutation edits the pins file, as item 30's does now, is owed by any change to it.
Over the change since `1481475`, before item 30, it owes the six `DiffView.Avalonia.Tests` sets and none of
AgentBaseline's ten, each with its reason: the judgement item 30 made by hand.

**How it is proven.** `--owed-by` takes `<path> moves <id> …`, so the choice is tested without git, and `--moved <before>
<after>` prints what moved between two pins files. Four tests read them —
`MutateBehaviourTests.A_moved_pin_owes_only_the_sets_it_reaches`, `A_moved_pin_the_project_resolves_owes_its_set`,
`A_pins_file_that_moved_nothing_owes_nothing_and_one_whose_moves_are_unknown_owes_a_run` and
`The_packages_a_change_moved_are_each_one_repinned_added_or_removed_and_nothing_else` — and the listing test gains the
build after a restore edit. Twelve mutations in the harness's own set aim at the new guards, and one that `Because`'s
new shape left matching nothing is re-pointed. ⚠ `Git.MovedSince`'s `git show` is under no test: the reading over item
30's change above is its evidence.

**The runs.** Over this tree `--owed main` chose the two sets the change owes and no other, and in four worktrees both
ran as declared, the harness's own 60 with every one of its 43 declared tests killed and item 30's 7 with the pin among
them, in 9.6 minutes. The suite ran 994 of 994 on Windows, `Passed!`, and `catch-crash` judged the run healthy.

## CI checks that every mutation still applies

Open item 33, on Brian's word of 2026-11-10. A full gate run is owed after a change to a gate file, a gated subject or a
pin, and a proof set is owed a run when `--owed` says so, but both runs are made by hand, and between them a change that
moves the code a mutation edits leaves that mutation matching nothing. Its proof is then gone without a word: the next
full run fails it as a `no-op`, whenever that is. CI ran `mutate-gates --guards` and nothing else of either harness,
and `--guards` judges each gate's markers and finds a `throw` but cannot see a mutation that stopped applying.

**Both checks run on Linux, after `--guards`.** `mutate-gates --check` applies and reverts each of its mutations and
builds nothing, and `mutate-behaviour --check` does the same for the harness's built-in set and every committed one,
judging each `inert-at-pin` marker against its set's pins as it goes. Neither proves a test or a guard able to fail;
that stays a full run's. They run on one OS because they read files, and on `!cancelled()` so a red test step does not
hide them, as the guards do.

**What they cost.** The gates' check took 38 s on a quiet Windows box under item 27 and 2.4 minutes on a busy one here;
every set's together took seconds once the script was built. ⚠ The gates' check refuses a dirty `src` or `tests`, as
their run does, so it relies on the build and the tests before it writing only where git ignores: a local build and
suite left both clean.

**Proven both ways by hand.** The step's script, run as CI's bash runs it with `-eo pipefail`, passes over this tree,
all 17 sets without a fault. With item 30's set's strip rename made to match nothing it fails naming that mutation, and
with the gates' BNAQ1004 control mutation made to match nothing their check fails, 122 of 123 applying, naming it. Both
edits were to the mutations' definitions, outside what either harness reverts, and both were restored from git.

## `conventions` is required, and the release still names its ids

Open item 31, on Brian's word of 2026-11-10, through `/choices`. Two things had been left as they were because
DiffView was moving into AppKit, whose template would have replaced them, and DiffView stays here.

**`conventions` joins the required checks.** It was left out on 2026-11-06 because the move would have made it
short-lived, and it has been green on `main` since. `.github/repository.json` lists it beside the five, and
`repo-conventions apply`, which is Brian's, writes the list to the ruleset. ⚠ The check compares GitHub's settings
with that file: until `apply` runs it fails on one finding, that the ruleset lacks `conventions`, measured on this
change at the token depth CI runs; once it has run, a setting changed by hand on GitHub turns it red and blocks every
pull request. A setting changes through the file and `apply`.

**The release goes on naming its ids.** *The sync to Templates' `2026.4.1103`, and `packages.push`* gave two reasons:
the push step has never run, so a rewrite would reach its first run unproven at the one moment a mistake is
permanent, and the move would replace the workflow anyway. The second is gone and the first is enough, publishing
being on hold besides, which Brian kept so the same day (open item 3). `PackagesPushTests` goes on making the three
places that name the ids one fact.

## Nothing looks at macOS rendering by hand

Open item 9, closed by Brian's word of 2026-11-10 through `/choices`, *"Drop it"*, over the recommendation to keep it
as a gate on the first publish. Plan 00001 phase 10 owed a by-hand run of the demo on Windows and macOS. Windows was
discharged on 2026-10-08. macOS had no instrument, because Accessibility and Screen Recording are grants someone at
the Mac must give, and plan 00023 left its back end to whoever made that run.

**What stands in its place is CI's macOS leg**: the whole suite less its `[LinuxBaseline]` frames, which are Linux's
rasterization and differ on any other. Its pixel assertions read ink as coverage and hold at every platform's
rasterization, so a property of a drawing is checked on macOS; how a frame looks there is not. The driver keeps its
two back ends, X11 and Windows, and gets no third.

## The review window names both carets' sections, and every input control has a tooltip

Open item 34, on Brian's word of 2026-11-10, while he reviewed the consolidation. The review window's buttons had no
tooltip, against his rule for every button and every other input control, and the line under the panes named the
section at the right pane's caret alone, while Drop acts at the left's.

**The line names the section under whichever caret moved last.** Each pane remembers the section it last said, the
right by the section itself and the left by its heading path, the accumulator being read afresh. When one pane speaks
it forgets what the other said, so the other's next move speaks again even within the section it was in. A move to
another candidate forgets both, because its arrival can land the right caret on a line in no section, which says
nothing and so forgets nothing.

**No flag for a verb's own caret move.** A take or a drop edits the accumulator, and AvaloniaEdit moves the left
caret as the edit lands, raising the move before the edit returns. The verb's outcome is said after that, so it
replaces whatever the move said, and the move leaves the section it landed in remembered, which is what keeps a
drop's outcome standing while the caret stays there. A flag to silence that move was written and taken out: it
changed nothing a person sees but the remembering, and for the worse.

**Superseded 2026-12-15 — what is remembered, and a drop's outcome.** The window holds one section, the one it marks,
in place of what each pane last said, and a pane that takes the keyboard names the section at its caret as a move of
that caret does. A drop leaves none named, so its outcome stands until a caret moves or a pane takes the keyboard, and
the window then says the section there: *A verb acts on the section the window marks, and on no other*.

**The band is the status strip's active pair.** `DiffView.StatusActiveBackgroundBrush` behind
`DiffView.StatusActiveForegroundBrush`, a pair whose contrast the tokens already hold, with a
`DiffView.FocusAccentBrush` bar beside it, so the line reads apart from the position line above it; and it hides while
it has nothing to say.

**The tooltip rule reads markup.** `TooltipCoverageTests` reads the `.axaml` under `src`, build output pruned as the
walk descends, and counts a tooltip given as the attribute or as the property element. A control built in code is not
read, and a tooltip a style setter gave would read as missing, which no markup here does. It floors each project that
holds input controls, because a reading that finds nothing missing passes when it reads nothing. A rule every
repository of the family should keep belongs in XamlQuality, and it goes there on Brian's word.

**Superseded 2026-11-12 — the scan, not the rule.** XamlQuality `2026.4.1111` shipped the rule as `BNXQ1011`, and
`TooltipCoverageTests` runs it in place of this scan, reading the same controls and a blank tooltip besides: *BNXQ1011
holds the tooltips, and XamlQuality moves to 2026.4.1111*.

## A run killed partway is put right by the next one

Open item 35, on Brian's word of 2026-11-10, after a `mutate-behaviour --owed` run bounded by a `timeout` was killed
partway through item 34's proof and left a save mutation in `ReviewWindow.axaml.cs`. The harness reverts each edit
from a snapshot of the file it took first, which is what lets it run over uncommitted work; a killed run reverts
nothing, and the snapshot's path, printed before the first edit, was read by nobody.

**A note per checkout, beside the snapshots.** `Journal` keeps `run.json` in the checkout's own directory under the
temp directory: the process that holds the checkout, by its id and its start time, because an id is reused, and the
edit in flight, if any, with its file, its snapshot and a hash of the bytes before and after. A run notes that it holds
the checkout before its baseline, notes each edit before writing it, clears the edit once its revert is read back, and
lets the checkout go on every exit it controls, unless an edit is still in flight.

**What the next run does with it, before it builds anything.** With no note, it goes on. A live process's note refuses
it, a second run in one checkout being how the killed run's edit came to be overlooked. A dead one's note with no edit
in flight is cleared, and so is one whose edit was already put back. A file as the dead run left it gets its snapshot
written back, but only a snapshot whose hash is the original's. A file that has changed since, or a snapshot that is
not the original, is named and left for a person, because writing either back could take someone's work.
`--parallel` reads the note before it captures this checkout as a tree, so a parallel run never proves an edit a dead
run left.

**Not in the modes that only read.** `--judge`, `--check`, `--list`, `--kills` and the other seams never read the note:
the harness's own tests run them inside a worktree a shard is mutating, where the shard's live note would refuse them
and every mutation would read as killed.

**Proven through seams.** A run killed at the right moment is not something a test can arrange, so `--edit-in-flight`
does what a run does to a file before it builds a mutation, through the same `Journal.Apply`, and stops there;
`--recover` does what a run does first; and `--journal-path` says where the note is, so a test can rewrite it. Five
tests drive them, and the harness's own set holds each to a mutation.

## A state before a build lands is read with the build held

Open item 37, on Brian's word of 2026-11-10 that races found are fixed. `main`'s Culture Leg went red on `99dd297` in
`ViewerStateTests.All_three_views_carry_the_same_pseudo_classes_through_the_same_states`, the editor `:ready` where the
test asserted `:building` straight after assigning its sources.

**The mechanism is the library's, and by design.** `DiffBuildController.RunBuildAsync` awaits `Task.Run` with
`ConfigureAwait(false)`, and an await of a task already finished continues on the thread it is on. On the UI thread
`Dispatcher.UIThread.CheckAccess()` is then true, so the build is completed inline, before the assignment that started
it returns. A small fixture's build finishes while the UI thread is descheduled between starting it and awaiting it,
which a slow runner does. That the dispatcher cannot run between two statements keeps nothing still here: the
completion never waits for the dispatcher.

**A test that reads a state before a build lands holds the build on a gate**, releasing it once the state is read, as
`EditUnderFoldTests` already did. Three tests read `Building` that way, and all three hold their builds now. It is the
converse of the rule `AGENTS.md` §5 states, that a build is awaited and never pumped for, and it is stated beside it.

**Proven by making it happen.** A 300 ms sleep put in the library between starting the build and awaiting it makes the
completion inline every time: the three tests failed as they stood, the first with the message `main` had shown, and
passed with their gates; then the sleep came out. A race is not proven absent by running a test until it passes, but
it can be made to happen on demand.

## CodeQuality joins the analyzers, and AssemblyQuality moves to 2026.4.1031

Open item 38, from Brian's direction of 2026-11-06 that DiffView builds on the Inspections libraries once each is
ready to consume. Inspections releases three families apart, each under its own tag with its package id unchanged:
XamlQuality was at its latest, AssemblyQuality was one release behind, and CodeQuality was not used.

**AssemblyQuality `2026.4.1031` was read by its source, as item 30 read XamlQuality's.** Seven commits separate its
tag from `2026.4.1029`'s, and one moves a rule: Inspections #110 has `BNAQ1004`'s reading of referenced namespaces
and `BNAQ1006` throw `InvalidOperationException` when a reference will not load because the scanned assembly's
collectible load context is unloading, where both had recorded a skip and so compared against nothing. Every scan
here is of an assembly the test process loaded into its default context, which is not collectible, so neither the
throw nor the skip it replaces can arise. The rest is the release's tests, documents, packaging and scripts.

**CodeQuality `2026.4.1104` runs in every project and script.** The root `Directory.Build.props` references it beside
the threading analyzers, with `PrivateAssets="all"` so that no package carries it, and every rule is at the package's
default, so a finding fails the build. It found five sites. None is a defect, and each is suppressed by a
`#pragma warning disable` and `restore` around the one line reported, with its reason above it, so a second finding
in the same file still fails. No rule is switched off for a file or a project.

| Rule | Where | Why it stands |
|---|---|---|
| `BNCQ3001` | `DiffCaretRenderer`'s constructor, `_timer.Tick += OnTick` | `OnTick` flips a flag and calls `TextView.InvalidateLayer`, which AvaloniaEdit implements as `InvalidateMeasure`, on the dispatcher's own thread: nothing in it throws on any input |
| `BNCQ1009` ×2 | `scripts/mutate-behaviour.cs`, a shard's `OutputDataReceived` and `ErrorDataReceived` | `Record` writes the line to the shard's log under a lock and matches a generated regex against it, and throws on no line a shard prints |
| `BNCQ1002` | `AssemblyQualityTests.StockLeakControl.Leaks` | The leak is the control for `BNAQ1002`'s stock half, which must find it in the compiled test assembly, so it has to compile |
| `BNCQ1004` | `ShadowControl.cs`'s namespace | The shadow is `BNAQ1004`'s control, for the same reason |

Inspections had measured the package on this repository at `fc747eb` on 2026-11-02 and judged the first three sites
the same way, in its `PROGRESS.md` under plan 00005 step 4. Its earlier reading of the other rules stopped at the test
project's step that fetches the reference sources, so it never met the two controls. `scripts/mutate-gates.cs` gives a
shard's output to a handler of the same shape and is not reported, because it hands the handler over through a local
of delegate type, which `BNCQ1009` does not follow. The handler is as safe as the other two, so nothing is owed here;
the gap is the rule's.

**Superseded 2026-12-14 — the rule follows it now.** Since Inspections `47195c9` `BNCQ1009` follows a delegate held in
a local to its body, and at CodeQuality `2026.4.1211` it reports both lines, which carry the suppression their twins
carry: *CodeQuality moves to 2026.4.1211*.

**Three things stay at the package's defaults, each for a reason.** `BNCQ1001` is off: on, it would report
`DiffDocumentBuilder.Build` and `DiffSearch.Find`, each an overload without a token beside one with it, which is a
decision about the model's public API, and it would kill the gate harness's *a public method defaults its
cancellation token* at the build, before `BNAQ1001`'s gate could see it. `BNCQ1002`'s namespaces stay
`System.Text.Json.Nodes` and `Newtonsoft.Json.Linq`: DiffPlex on the model's surface is `BNAQ1002`'s, held with its
controls, and naming it here as well would move that gate's mutations to the build. And `BNCQ1005` to `BNCQ1007` have
nothing here to read, no project's restore resolving System.Reactive.

**Each rule that is on was shown to fire everywhere, as the threading analyzers were.** A scratch probe holding one
shape per rule went into each of the seven projects and into a file-based script under `scripts/`, was built, and was
removed. Every project and the script reported `BNCQ1002`, `BNCQ1004`, `BNCQ1008` and `BNCQ1009`, and every project
whose restore resolves Avalonia, which is all but `DiffView.Core` and its tests, reported `BNCQ3001` too.

**In the shipped assemblies the proof is committed.** `BNCQ1004` refuses at the build the shadow `BNAQ1004` reads after
it, so the gate harness's two plain shadows can no longer reach the gate. They are declared the build's kills now, by
`BNCQ1004`, and two more plant the same shadows behind a `#pragma` that suppresses it, which is what a source would
have to do to ship one, so `BNAQ1004`'s guards are still tripped first. Four more plant the shape of each other rule
that can fire in a shipped assembly, `BNCQ1002`, `BNCQ1008` and `BNCQ1009` in the model and `BNCQ3001` in the UI
assembly, and declare the build their killer, so a release that silenced one would show as a survivor in the full run
every pin move owes. The harness carries 129 mutations, eight of them the build's.

**The gates on the packages' dependencies still hold.** The analyzer is private, so the nuspec gate reads the
dependencies it read before, and `AssemblyQualityTests` passes at the new pin.

**The runs.** A full gate run over the change, in four worktrees, gave all 129 mutations as declared, 119 killed by
the test each names, 8 by the build and 2 green by design, and tripped all 88 guards first, in 26 minutes. `--owed
main` owed all 17 committed proof sets, the analyzer reaching every project and `scripts/mutate-behaviour.cs` owing the
harness's own. In four worktrees eight of them came out as declared before Microsoft Update replaced the .NET SDK under
the run, and `AGENTS.md` §5 says how that reads; the other nine ran again on the new SDK, as declared. Between them,
508 mutations came out as declared and every declared test was killed, `outline.json`'s two inert at the current pin.
Those runs were over the change on PR #52's `main`. Rebased onto PR #53, which touched no gate file, gated subject or
pin, it owed no further gate run, and `--owed` from the proven tree named the three sets whose inputs had moved: the
harness's own, which #53 rewrote, and the two whose mutations edit the props files the item's renumbering touched. In
four worktrees they came out as declared, 78 mutations with every declared test killed, in 19 minutes. The solution
and every script build clean under warnings as errors on both SDKs, and the suite ran 1004 of 1004 on Windows,
`Passed!`, which `catch-crash` judged healthy.

## BNCQ1001 is on everywhere

Open item 39, Brian's choice of 2026-11-11 through `/choices`, over the recommendation to switch it on for the two
libraries alone. `BNCQ1001` reports a visible method that lets its caller leave the cancellation token out: a token
with a default value, or an overload without the token beside a same-named sibling that takes it. CodeQuality ships
it off, as a policy rather than a defect, and this repository's policy was already `BNAQ1001`'s, which holds the
model's public entry points to a token the caller writes.

**It was measured before it was switched on, and proven to run.** Over the two libraries it reported nothing:
`DiffDocumentBuilder.Build` and `DiffSearch.Find` take their token ahead of an optional `options` parameter and have
no token-less sibling, the shape the rule's documentation names as the fix, so the two findings Inspections' record
holds for DiffView from November are not today's. A planted public method defaulting its token was reported, so the
silence was the rule's and not its absence. Over every project and every file-based script it reported one site:

| Rule | Where | Why it stands |
|---|---|---|
| `BNCQ1001` | `AssemblyQualityTests.TokenDefaultControl.Defaults` | The default is `BNAQ1001`'s control, which its instance must find in the compiled test assembly, so it has to compile |

It is suppressed by a `#pragma` around its one line with its reason above it, as the controls for `BNAQ1002` and
`BNAQ1004` are. The switch is one line in the root `.editorconfig`, which every project and script reads; the props
files' comments say so.

**The gate harness follows `BNCQ1004`'s pattern.** The planted defaulted token, *a public method defaults its
cancellation token*, is refused by the build now, so it is declared `BNCQ1001`'s build kill, and a twin plants the
same method behind a suppressed `BNCQ1001`, which is what a source would need to ship one, so `BNAQ1001`'s guards are
still tripped first. The harness carries 130 mutations, 9 of them the build's. No proof set's edit plants a token,
so the rule moves no set's verdict; `--owed` named the two whose mutations edit the props files.

**Inspections was told the same day**, in a message to its session on Brian's word: `BNCQ1009` does not follow a
handler handed over through a local of delegate type, which is why `scripts/mutate-gates.cs` is not reported where
`scripts/mutate-behaviour.cs` is, and `BNCQ1001` reads nothing in DiffView's libraries where its record holds two.

**The runs.** A full gate run over this tree in four worktrees gave all 130 mutations as declared, 119 killed by the
test each names, 9 by the build and 2 green by design, and tripped all 88 guards first, in 19 minutes. The two sets
`--owed` named came out as declared, 12 mutations with every declared test killed. The solution and every script build
clean under warnings as errors, and the suite ran 1004 of 1004 on Windows, `Passed!`, which `catch-crash` judged
healthy.

## The headers start at the numbers' first digit

Open item 26, Brian's choice of 2026-11-10 from frames rendered to choose between: layout F. Plan 00008 put each
header's title 8 px in from its pane's edge and its focus underline at the edge itself, and against the find bar's L
and R buttons above it he read the underline as starting too far left. Both now start where the pane's line numbers
begin, 6 px in, the number margin's `HorizontalPadding`: the title over the first digit of the widest number, the
underline flush beneath it and clear of the L button.

**The theme says 6, and a test holds it to the margin.** The header's theme cannot read the margin's padding, a
private constant of an internal class, so it repeats the number, once in the title's padding and once in the
underline's margin. What keeps the three together is `HeaderAlignmentTests`, which reads where the margin drew its
first digit, `DiffLineNumberMargin.LastColumnLeft`, set from the frame as `LastColumnRight` is, rather than holding a 6
of its own: numbers that moved without the header fail it, and one of its mutations moves them 4 px to show it. A host
that restyles the header's `Padding` moves the title and not the underline, which the template places itself.

**The unified view is asked about one title.** Its two headers share the width above one pane, so only the left one
stands over the gutter, whose first column is the left side's numbers, and its pane lights neither header's
underline. A mutation that draws that first column a gap further right than the margin measured it is killed by that
test, the side panes having no second column to move it.

**62 of the 64 Linux frames moved, and none of them would have failed.** The sweep `AGENTS.md` §5 describes found
them: over PR #53's `main` all 64 equal their baselines at a differing fraction of zero, and with the change 62
differ, by 0.033 to 0.495% of their pixels, every differing pixel inside the header row. That is under the comparer's
half a percent, so each baseline would have stayed green while it depicted the old header, the trap item 25 found in 22
frames. The 62 were rendered in WSL, from a clone in its own filesystem, and reviewed by Brian before they were
committed, and with them in all 64 match at zero. The two that did not move are `PresenterSnapshotTests`' frames of a
bare pane, which has no header.

**The full gate run went over the change, and again over the finished branch**, the header's theme being a gated
subject: over PR #53's `main` all 123 mutations as declared, in 23 minutes on a busy box, and over PR #55's, with
items 38 and 39's analyzers and the race fix below, all 130, 119 killed by the test each names, 9 by the build and 2
green by design, in 9 minutes, with all 88 guards tripped first both times, in four worktrees. The theme-audit
report moved by its hash of the themes folder and by nothing else.

## A colourised frame waits for every line's tokens

Found while item 26's frames were confirmed, and fixed the same day on Brian's word that races found are fixed. The
sweep that rendered every frame again ran beside a full gate run, and `SyntaxSnapshotTests`' C# light frame came out
1.47% unlike the frame the first sweep had rendered: lines of both panes in the panes' plain colour, `#1C1F23`,
where the baseline has Light+'s keyword blue, identifier blue, function brown and control purple. The old baseline
and the new one agree there, so the render was the odd one.

**The test waited for one line.** It captured once line 1 of each pane carried more than one colour. TextMate's
colouring transformer colours a line from the tokens it has when the line is built: a line built before its tokens
arrive is drawn plain, and the tokenizer's notice that they have arrived is a redraw the transformer posts, which it
skips for a line outside the range it last saw. On a quiet box the tokenizer runs ahead of the layout and every line
is coloured; on a loaded one it does not, and line 1 says nothing about the lines below it.

**The wait is for every line now.** `DiffPanePresenter.SyntaxTokenized`, an internal seam beside
`SyntaxInstallerForTesting`, is true once every line of the pane's TextMate model has its tokens, read through the
installation's public `EditorModel`. The frame waits for it on both panes, has both panes build every visible line
again, and captures: a line built after its tokens exist is coloured, by the transformer's own code. The other syntax
tests read the line they wait for, and the demo's smoke frame colours nothing, its fixtures being `.txt`.

**Proven by building the state on purpose.** An experiment, removed afterwards, left line 1 its tokens, took every
later line's away and built the pane again before telling the tokenizer: the old wait was satisfied while the visible
lines' colours differed from their settled ones and `SyntaxTokenized` was false. Told, the tokenizer brought the
tokens back, and the new wait returned only with every visible line's colours as they settle. The frames rendered
again with the fix, beside the whole suite running on Windows, all match at a differing fraction of zero.

## BNXQ1011 holds the tooltips, and XamlQuality moves to 2026.4.1111

Open item 40, Brian's word of 2026-11-12. Inspections shipped the rule item 34 sent it on 2026-11-10 as `BNXQ1011`, in
XamlQuality `2026.4.1111`: every input control written in markup declares a tooltip, which `TooltipCoverageTests` had
held through a scan of its own since that day.

**The release was read by its source, as items 30 and 38 read theirs.** Between the two tags the rules differ by the
new `InputTooltipRule` and the `Tooltips` reading it uses, and no other rule's source moved, so every other gate reads
at `2026.4.1111` what it read at `2026.4.1109`, and each passed at the new pin. The rest of the library's change is the
theme audit's: a key resolves where Avalonia resolves it, and a redefinition a theme never sees is reported.

**`BNXQ1011` reads what the scan read.** The scan looked for seventeen input controls by local name and took a tooltip
as `ToolTip.Tip`, an attribute or a property element. The rule looks for the same seventeen, leaves `MenuItem` out as
the scan did, and takes a tooltip in any framework's spelling. Over `src` it inspects 22 controls, the library's 15,
each in a control theme's template, and the review window's 7, the demo's two files holding none, with no finding and
nothing skipped: the scan's own populations. Where the two differ, the rule is the stricter. A blank tooltip is reported
as empty, which the scan passed; a property element that sets nothing is no tooltip; and a control with no tooltip of
its own that a style or a theme in the scan may give one is named in `Skipped`, which the test asserts empty first.
Neither sees a control built in code or a tooltip set in code.

**The test keeps its name and its floors, and gains an accounting.** It asserts `Skipped` empty, the library's floor of
15 and the review window's of 7, that the three subjects account for the whole scan, and then no finding. The scan
counted a control by the project its file sits in, so no subject could swallow another. The rule counts a scan, so
each subject is a scan of its own derived from the one root, and the accounting refuses a subject grown past its own,
which no floor can see, as `AccessibilityCoverageTests` measured of its floors.

**Its proof moves to the gate harness.** A test that runs a XamlQuality rule is a static-analysis gate, so
`TooltipCoverageTests.cs` is a gate file, each assertion in it a guard some mutation must trip first, and the behaviour
set that proved the scan, `Mutations/tooltips.json`, goes. Seven mutations replace its four. A style that may give the
take button the tooltip it lost trips `Skipped`; each subject pointed at markup-free ground trips its floor; the
library's subject swallowing the scan trips the accounting; and the take button losing its tooltip, the find bar's
next button losing its own in a control theme's template, and a review window button's tooltip left blank each trip
the findings. The harness carries 137 mutations and derives 93 guards.

**The audit moved one key of the Fluent compat dictionary, and the new value is the right one.**
`FluentKeys.Semi.axaml` copies each key Fluent defines and Semi lacks, and it had copied
`TextControlBorderThemeThicknessFocused` as `0`. That is the value Fluent's `ComboBox` template gives its own editable
text box, in that box's resources. Fluent's own, in `Accents/BaseResources.xaml`, is `2`, the border its `TextBox` and
`CalendarDatePicker` take when focused. The release resolves a key where Avalonia does, a definition a template holds
redefining nothing outside it, so the dictionary carries `2` in both variants, and a host that merges it under Semi gets
a focused Fluent-styled text box's border back. No theme of this library's reads the key, nor AvaloniaEdit's, and the
find bar's text box takes the host's own theme, so nothing DiffView draws moves. `docs/theme-audit.md` gains the section
for redefinitions a theme never sees, which examines 114 keys the Fluent controls redefine under Semi's variants, with
the dictionaries and without, and finds none; and the digest of the Semi compat target moved with the dictionary,
which is why the report was taken from a run after the dictionary's.

**The runs**, each over this tree rebased onto PR #56, which landed first. A full gate run in four worktrees gave all
137 mutations as declared, 126 killed by the test each names, 9 by the build and 2 green by design, and tripped all 93
guards first, the new gate's five each by the mutation written for it, in 15 minutes. `--owed` against `main` owed the
seven proof sets of `DiffView.Avalonia.Tests`, whose restore resolves XamlQuality, and none of `AgentBaseline.Tests`,
whose restore does not. In four worktrees they came out as declared, 102 mutations with every one of their 57 declared
tests killed, in 20 minutes. Item 30's set ran without its pin mutation: a run over the earlier base found the build
refusing it, as the note under *mutate-behaviour restores after a revert* says. The solution and every script build
clean under warnings as errors, and the suite ran 1007 of 1007 on Windows, `Passed!`, which `catch-crash` judged
healthy.

## A range a host marks is shaded indigo

Plan 00035 step 1. `DiffView.EmphasisBrush` is indigo 600 at 12%, `#1F3949AB`, in Light and indigo 400 at 16.5%,
`#2A5C6BC0`, in Dark, and the same in the colour-blind palette, a mark being no diff kind. `DiffBrushes` falls back to
the Light value, as it does for every token.

**Indigo is the hue the text area leaves without a meaning.** The kinds take green, red and orange, or blue, vermillion
and reddish purple in the colour-blind palette; the selection takes azure, the find highlights yellow and amber, and
the padding grey. A grey shade went first: over white, black at 6% is `#F0F0F0` where a padding row is `#F1F1F1`, so a
marked section would run on into the padding beside it. Eight hues were swept in each variant at every opacity from 5%
to 20%, holding text in every layering below to 4.6 and a marked row at least 8 from an unmarked one (CIE76 ΔE): 92 of
the 160 values passed in Light and 32 in Dark, where indigo kept the most contrast at the same visibility, violet and
purple next. The focus underline's own blue, `#64B5F6` at 16%, took text in the colour-blind Dark palette to 4.21.
That the colour-blind palette's inserted rows are blue costs a reader nothing, since that palette tells no kind by
colour alone: the marker margin draws each changed row's glyph, and an unchanged row under the mark carries none.

**The contract scores one layering, and this records the rest.** The pair added to `contrast-pairs.json` scores text
over the shade over the pane: 13.68 in Light and 12.33 in Dark, under every theme and variant the audit reads. A pair
takes one `over` key, and the shade is drawn over the row tints and the word pieces and under the selection and the
find highlights, so those layerings were composited here, a layer at a time at 8 bits a channel, which reproduces the
audit's figure for every single-layer pair. A word piece is taken over a modified row, where the renderer draws it.

| Text over | Light | Dark | Colour-blind Light | Colour-blind Dark |
|---|---:|---:|---:|---:|
| the shade | 13.68 | 12.33 | 13.68 | 12.33 |
| the shade over an inserted row | 11.34 | 9.19 | 11.20 | 8.74 |
| the shade over a deleted row | 10.95 | 9.87 | 11.49 | 8.88 |
| the shade over a modified row | 11.65 | 8.61 | 11.45 | 8.43 |
| the shade over an inserted word | 7.56 | 5.42 | 7.40 | 4.86 |
| the shade over a deleted word | 7.02 | 5.99 | 7.90 | 4.90 |
| the selection over the shade | 9.82 | 6.83 | 9.82 | 6.83 |
| a find match over the shade | 12.51 | 5.73 | 12.51 | 5.73 |
| the current find match over the shade | 9.06 | 4.80 | 9.06 | 4.80 |

The lowest is the current find match in a marked range in Dark, 4.80, from 5.21 without the shade. The colour-blind
Dark word pieces start nearest the floor, at 4.97 and 4.86 with no shade, and end at 4.86 and 4.90, the shade being
darker there than the deleted piece's composite. The current block's border, which the shade is drawn over, stands at
4.93 in Light and 5.64 in Dark against a marked row, over its floor of 3.0.

**It reads as a row tint does, and quieter than the selection.** A marked row sits 9.7 from an unmarked one in Light,
at the low end of the row tints' 9.9 to 12.8, and 11.7 in Dark, below the tints' 16.4 to 25.6 and above the padding's
8.6, the contrast in Dark allowing no more. A marked changed row sits 8.8 to 13.5 from the same row unmarked, so the
mark reads over every kind. The selection sits 26.9 and 35.6 from the pane.

**The audit moved by the token and by nothing else.** `theme-audit compat` rewrote both compat dictionaries unchanged,
and `theme-audit report` counts 52 own keys where it counted 51 and 43 pairs where it counted 42, each at or above its
floor, the digest of the themes folder moving with them.

## A marked range has a bar in the glyph column

Plan 00035, Brian's choice of 2026-11-13 from the frames step 3 puts to him. The shade alone did not read to him as
indigo over green: over a row the diff has tinted, a translucent fill turns the tint into a new colour rather than
looking laid over it, and a stronger fill is capped in Dark by the text it sits under, 4.73 at 20%. Shown the shade, a
stronger shade, and the shade with a solid bar, on a frame whose marks end inside a block of added lines and one of
deleted lines, he chose the bar; shown five places for it in the glyph column, the outer edge at 2 px.

**It reverses one of the plan's dismissed alternatives**, *a mark in the gutter as well*, which held that the gutter's
columns belong to the numbers, the copy arrows, the change markers and the modified-since-load bar. The bar takes
nothing from them: the chips leave 2 px clear at each edge of the glyph column, the modified-since-load bar fills the
inner one, and the emphasis bar fills the outer one, so it touches no chip or glyph and the orange bar never covers it.
At the inner edge it would share the orange bar's place, which covers a 2 px bar on any edited line.

**`DiffView.EmphasisBarBrush` is opaque, in the shade's hue**: `#3949AB` in Light, 7.03 against the gutter, and
`#7986CB` in Dark, 4.44, where the shade's own `#5C6BC0` reads 3.15, too near the 3.0 floor of non-text UI. Its pair
holds it to that floor against the gutter under every theme the audit reads.

**The shade and the bar decide which rows are marked in one place**, `EmphasisRenderer.Marks`. The margin reads the
presenter's emphasis itself rather than the renderer's test seam, so a fault provoked there stays the renderer's alone.
That the margin is repainted when the range changes, like the background layer's invalidation, is beyond what a
captured frame can show, AGENTS.md §5, and no mutation of it is in a set.

## A host marks a range of lines, and the review window marks its section

Plan 00035, open item 36. `SideBySideDiffView.LeftEmphasis` and `RightEmphasis`, and the viewer's two through
`AddOwner`, are `LineRange?` per side; each pane shades every marked line's own row through `EmphasisRenderer`, a bar
runs down its glyph column beside them, and AgentBaseline's review window sets them from its carets.

**Rows, not text bands.** Item 36 asked for the mark drawn by the text bands, and the plan's decision 4 chose rows:
two lines' bands leave twice `PaddingSpec.HalfSlack` between them, so a section shaded by bands is striped, where rows
touch and a section reads as one block wherever padding does not interrupt it. A row is the line's own, below the
padding its `PaddingElement` carries, so the padding the other file's lines put there is never shaded.

**The drawing order is read where it is kept.** The shade goes on the background layer right after the row fills, over
the tints and the current block's border. Drawn under a tint instead, a marked row differs by about three levels a
channel, inside the rounding any pixel comparison has to allow, so `EmphasisTests` asserts the layer and the renderer's
place in the list, and its proof set swaps the two to show the assertion trips.

**What no test here sees.** Assigning `DiffPanePresenter.Emphasis` invalidates the background layer, as `CurrentBlock`
does, and repaints the marker margin, and nothing proves either: a captured frame draws the whole tree, AGENTS.md §5,
so a test that captures after the change passes with the invalidation gone, and no mutation of either is in a set.

**A set takes one class, so there are two.** `Mutations/emphasis.json` holds the presenter's `EmphasisTests`, 16
mutations, five of them the bar's, and `Mutations/view-emphasis.json` the views' `EmphasisViewTests`, 6, each with its
green control, both filtered to their class because the project also holds the harness's own tests.

**The window's marks were proven in `startup.json`, not `review-window.json`.** The plan's step 5 names the second,
and `StandingLineTests`, whose five new tests the marks are held by, belongs to the first. Its seven new mutations
went there: the right caret marking nothing, a mark leaving the other pane's, a mark running on through a section's
closing blank lines or starting below its heading, a caret in no section keeping the old mark, a move leaving the
marks, and the left mark read again only when the heading path changes. The mark is set before the early return that
lets a verb's outcome stand while the caret stays in its section, which is the last of those.

**Two frames, Linux's.** `EmphasisSnapshotTests.A_range_marked_on_each_side_renders` marks the left's lines 5 to 12,
across three rows of padding and into a block of deleted lines, and the right's 5 to 8, into a block of added lines, so
the same colour shows inside each mark and beside it, in Light and Dark. Brian looked at both before they were
committed. Beside each, the test asserts what a frame cannot be relied on for: the rows the renderer drew, the shade's
composite at a pixel of a plain row, and the padding and the changed rows past each mark untouched.

**His look at the window.** On 2026-11-16 Brian looked at the review window built from this branch, over his
2026-11-10 corpus, and said the marks look right. What made it hard to orient was not the mark: the first pair sets a
candidate written a paragraph a line beside a seed wrapped near 100, which plan 00036 takes up.

## The review window's theme button is ClaudeForge's, until AppKit publishes one

Brian's of 2026-11-16, while he looked at the marks: a switch between the light and dark themes in the window's top
row. Its first cut was a `ToggleButton` reading *Dark theme* whatever its state, which read as the theme on screen
while it switched to the other, and did not look like a toggle. It is now a button in the shape of ClaudeForge's: the
label names the theme a click switches to, *☾ Dark* while light and *☀ Light* while dark, and a click sets the
application's theme, so the window's chrome and DiffView's tokens move together.

**The system is followed until the first click, and nothing is subscribed to for it.** ClaudeForge listens to the
platform's colour changes because it restores a saved choice, *System* among them. This window saves nothing, so
leaving the application's requested theme at its default is what follows the system, and the first click is what stops
it. The label follows the window's own `ActualThemeVariantChanged`, which a change of the system's theme raises too, so
the window holds no handler on anything that outlives it.

**AppKit was asked the same day to publish the pattern**, on Brian's word that the button might belong there if it is
reusable: every app of his needs one, and ClaudeForge's is woven through its view model and its window state. This
button gives way to AppKit's once that is published, open item 44.

**Superseded 2026-12-15 — it has given way.** The button is AppServices' `ThemeToggleButton`, and the handler, the
label and the subscription this section describes are gone: *The review window's theme button is AppServices'*.

## The reference sources are fetched by AppKit's shared script

On 2026-11-16 the AppKit session sent word that Brian wants one way across his repositories to fetch reference
sources, and that the script merging DiffView's, XamlQuality's and ClaudeForge's was ready for DiffView to adopt; he
gave the adoption to the session working plan 00036 the same day. `reference/fetch-reference.cs` is AppKit's,
`JanusMael/Bennewitz.Ninja.AppKit`'s `reference/fetch-reference.cs` at `d3bdafe` blob for blob, with its two empty
shields beside the `Directory.Packages.props` this repository already kept; `scripts/fetch-reference.cs` and its two
wrappers are gone. Every CI job, the release, the spike workflow and the test project's `EnsureReferenceSources` run
it as `dotnet run --file reference/fetch-reference.cs`, and like `scripts/repo-conventions.cs` it is never edited
here: a change is made in AppKit and copied back.

**Superseded 2026-12-14 — the script is the family's reference kit's.** `reference/fetch-reference.cs` is Templates'
`2026.4.1212` copy, beside the kit's three shields and its documents, and a change is made in Templates and copied
back: *The reference sources are the family's reference kit, in reference/src*.

**Four sources are pinned by their packages.** An entry naming `packages` is fetched at the commit their nuspecs
record for the version `Directory.Packages.props` pins, so a raised package moves its checkout with it instead of
leaving a hand-written ref behind. Measured before the switch, against the refs it replaced: Avalonia's two theme
packages and AvaloniaEdit's two record the commits their tags held; Semi.Avalonia 12.1.0.1 records `dc75ad4`, one
commit before its tag `v12.1.0.1`, the two differing in Semi's own `Directory.Packages.props` alone; and DiffPlex 1.9.0
records `3cb6415`, three commits before the `f500e73` pinned here, the three touching its WPF viewer and its CI alone.
No file DiffView reads moved, which the theme audit confirmed by reporting every row as before. ClaudeForge keeps its
commit `ref`: its diagnostics package is packed here from the checkout and records no source.

**`local` is where a fetch clones from, never a checkout read in place.** The old script read a sibling checkout where
it stood, at whatever commit it had moved on to; the new one clones the sibling into `reference/ClaudeForge` at the
pin, falling back to the url. So the checkout under `reference/` is the one thing read: `scripts/pack-diagnostics.cs`
packs from it alone, and the theme audit's ClaudeForge consumer names it alone, the report changing in that row's
paths and in nothing else, its counts and digest the same.

**`.gitignore` keeps `reference/*`, not AppKit's `/reference/*/`.** A checkout linked in from elsewhere is a symlink,
which to git is a file a folder pattern does not match, the reason this repository chose the file pattern; the
script's check that git ignores every checkout folder passes under either, and the three new tracked files are
re-admitted by name. ⚠ **That reason held only while no checkout was a symlink**, the Templates session found on
2026-11-17: the check asks git about each checkout's `.fetched-ref`, which git refuses for a path beyond a symbolic
link, so a checkout linked in stops the script under either line. Templates' new layout, open item 47, asks about
`reference/src` instead.

**Superseded 2026-12-14 — `.gitignore` holds `/reference/src`.** Every checkout is a folder under `reference/src/`,
which that one line ignores whole: *The reference sources are the family's reference kit, in reference/src*.

**The first `--update` found four checkouts broken.** Avalonia's, AvaloniaEdit's, DiffPlex's and Semi.Avalonia's
`.git` folders held no `refs` folder, which a shallow clone keeps empty and a copy that skips empty folders drops,
their folders last written on 2026-10-04; git read each as no repository and answered for DiffView's instead. Their
files were intact, so the theme audit never noticed, and the old script, which asked git nothing about a checkout it
found with a `.git` and a matching pin record, called them present. The new one asks for each checkout's `HEAD`, read
DiffView's, called them off-pin, and fetched them again in 14 seconds.

## A padded line taller than its pane is brought into view by its own row

On 2026-11-19 Brian dragged to select in the right pane of AgentBaseline's review window — JanusHalo against the
seed, in a window shorter than his screen — and the process died with `0xc00000fd`, a stack overflow, its trace
repeating four of AvaloniaEdit's frames: `SelectionMouseHandler.TextView_ScrollOffsetChanged`,
`ExtendSelectionToMouse`, `Caret.BringCaretToView` and `TextView.MakeVisible`. That pane's line near 132 carries 63
rows of padding for the seed's removed sections. He had dragged in the pane, and may have turned the wheel as well:
either way the button was held while the pane scrolled, the trace's entry being a pointer move and a wheel's being
the scroll itself.

**AvaloniaEdit brings the caret in as its whole visual line, and on a padded line that is the padding too.**
`Caret.CalcCaretRectangle` spans the caret's `TextLine`, which the padding run makes `(1 + rows) × lineHeight` tall
(`AGENTS.md` §3), and `MakeVisible` has no fixed point for a rectangle taller than the viewport: shown from its top,
its bottom overflows, so it scrolls to the bottom, and from there the top does. While the left button is held, the
selection handler re-extends the selection inside the scroll-offset event, lands the caret on the same line and
brings it in again with a border of 5, so the two offsets alternated until the stack ran out; a release does the
same, through `ExtendSelectionOnMouseUp`. Measured headless before the fix: two calls in a row left the pane at
195.4 and then 13.9, and each of four drags, in a pane, in the editor and in the viewer, scrolled 65 times inside
one pointer move before a tripwire stopped it. The same rectangle made Up onto such a line scroll to the top of its
padding, the line's own row out of view. The test of the wheel, written once he said he may have turned it, fails
with them when a pane is built over AvaloniaEdit's own text area, which is the mutation that puts the old code back.

**`DiffTextView` brings in the caret's row, and settles on a rectangle that covers the viewport.** The caret a pane
draws is a row tall (`DiffCaretRenderer`, `TextBands`), and the row is what a reader looks for, so a rectangle that
is exactly the caret's visual line inflated by a border becomes the line's own row inflated by the same border, and
any other rectangle is brought in whole. And a rectangle that already covers the viewport from top to bottom leaves
it where it is, so `MakeVisible` settles after one move whatever it is given: a pane shorter than a row and its
border flipped the same way with no padding at all, measured.

**Two subclasses, the route Brian chose on 2026-11-19.** `TextView.MakeVisible` is virtual, and a text area takes a
view of its own only through AvaloniaEdit's protected constructor, so `DiffTextArea` exists to hand it one. That
constructor leaves out the two tunnel key handlers the public one adds, which offer each key to the stacked input
handlers before the text area handles it; `DiffTextArea` adds them back, a few lines of AvaloniaEdit's restated.
Each subclass keeps AvaloniaEdit's style key, so a style written for a `TextArea` or a `TextView` still reaches a
pane's, and the package stays upstream's (*AvaloniaEdit: upstream package, no fork*). Weighed and put to him beside
it: a weak scroll listener on each pane, which runs ahead of the selection handler, redrawing on a scroll raised
inside another so the handler's `VisualLinesValid` check skips its re-extension. It added no type, but it leaned on
that subscription order and that check, both AvaloniaEdit's internals, and it left a drag on the padding's top and
Up hiding the row.

**The inside of a pane is not a control of its own to a person.** Plan 00026's walk requires every concrete control
type of the library to be a control element of its type, and a control element at the text area would sit between
a pane and its margins. So `AccessibilityCoverageTests.ConcreteControls` leaves out a subclass of AvaloniaEdit's
`TextArea` or `TextView`; both keep the stock peer, which the pane's stands for, and
`The_inside_of_a_pane_is_left_to_the_pane_in_the_control_view` holds what leaves to what a pane is built from and
asserts both claims, so the control view is what it was. `BNXQ1003` skips `DiffTextArea`, no theme in the markup
targeting it — the presenter hands it the text area's theme by key, in code — and `TemplatePartTests` holds it to
looking up exactly what AvaloniaEdit's `TextArea` does, which the findings check against that theme. Each of the four
new guards is tripped first by a mutation of its own.

**The tests' drags run under `ScrollTripwire`**, which listens through AvaloniaEdit's weak event manager. The
manager subscribes to a view once, in `TextArea`'s constructor, ahead of the selection handler, so the tripwire runs
first at every level of the recursion and its throw unwinds it: a regression fails a test instead of killing the
host, and before the fix it stopped all four drags cleanly. The unified view was never exposed: it has no padding.

## A paragraph's line breaks are not a difference

Plan 00036, open item 41. AgentBaseline reads a soft line break inside a paragraph as one space, as CommonMark renders
it: a section's identity hashes the section folded, the decision file is at version 2, and the right pane shows a
candidate broken where the accumulator breaks, so one rule wrapped two ways is one version and reads as no change. The
left is the accumulator byte for byte, the text a save writes, and DiffView does not change.

**The breaks are read from Markdig's inline tree.** Measured before the fold was written, against Markdig 1.4.1: once
a paragraph's inlines are parsed, its `Lines` are empty, and a soft break is a `LineBreakInline` that is not hard, the
inline after it starting where the next line's text does, past the indent and a quote's markers. The fold's parse
enables pipe tables and the outline's does not, because under the outline's pipeline the 2026-11-10 seed's one table
is a paragraph whose rows a fold would join. A soft break with nothing after it in its paragraph is kept: pipe tables
leave one above a table they carve out of a paragraph, and a link whose text ends at a line ending keeps one as its
last child, so joining either would put a table's row or a link's syntax inside a line.

**A take edited into a re-wrap of its own text is refused, as one edited into its own text was.** A take records the
text it took, whether it was edited, and, when it was, the result. A result whose fold is the taken text's says the
take was edited where it was only re-wrapped, so `DecisionFile` refuses the file, as it refused a result equal to the
text taken.

**One reading of a paragraph, shared.** `ParagraphBreaks.Paragraphs` is where both the fold and the shown candidate
read a paragraph's lines, so the two never disagree about what its words are. A paragraph's text is its inlines' span,
measured: its block's span takes in the spaces ending its last line, and above a table pipe tables carved out of it,
the whole table.

**A re-break that fails the check is left out alone.** Decision 6 holds every shown text to the candidate's outline,
folded section by section. All the re-breaks are tried at once; when that fails, each is tried over those kept before
it, so a paragraph whose re-break would open a list is shown as written and costs no other paragraph its lines.

**A near match keeps the accumulator's line starts.** Decision 5 moves each of the counterpart's breaks to the
candidate's word that a word diff pairs with the first word of the line it starts, so wherever the candidate kept that
word, its line starts where the accumulator's does; where it dropped it, the break goes where the word was. A word
added where two lines meet ends the first of them: the word diff cannot tell an addition at the end of one line from
one at the start of the next, and keeping the second line's start keeps that line equal. No break lands in a run of
spaces, which a fold reads as one space, so one would change the paragraph's words and the check would refuse every
break in it. Both diffs read a line ending inside a paragraph's words, a hard break's, as a space, so a paragraph and a
word are each one line of the diff; and a paragraph under a heading the accumulator does not have pairs with nothing
and is shown as written. A paragraph the candidate reworded whose counterpart is one line is shown on one line:
decision 5 makes no exception for it, the paragraph's own breaks being layout like any other's, which moved the
fixture of decision 8's test from a reworded paragraph to an added one.

**A document's only heading is its title.** The outline takes a document's first heading for its title when every
heading after it is deeper, and a title is in no heading path, open item 22; so two documents each holding one heading
hold one section between them, whatever the headings say. Step 4's first proof run found it: a fixture meant to put a
paragraph under a heading the accumulator does not have used one lone heading on each side, the near match paired the
two, and the mutation the test was there to kill survived. Its documents now have a title each.

**The count of changes can rise.** Over the 2026-11-10 pair, step 3's re-break took the diff the window shows for
JanusHalo from 48 changes to 8, and step 4's took it to 9: one paragraph that differs from the seed's sat as one long
line inside a run of 73 seed lines the candidate removes, which held the run together as one block, and broken as the
seed breaks it, the paragraph is a one-line pair and the removed lines are two blocks, split at a blank line the two
share. Every paragraph that differs is now a pair of short lines.

**The measure.** Over the 2026-11-10 pair, cut at blank lines with every run of whitespace read as one space, 74 of
JanusHalo's 85 blocks are a block of the seed's word for word. As ingested, 34 of those 74 showed as lines each equal
to a line of the seed; as shown, all 74 do, and 199 of the 222 lines shown equal a line of the seed, against 60 of 129.
brianb-2025, wrapped like the seed, reads as it did: 79 of its 97 blocks, all 79 as equal lines, and 210 of its 251
lines. The re-break takes about 20 ms on this box.

**His look at the window.** Brian looked at the first pair, JanusHalo against the seed, in a window built from
`5a620cf`, on 2026-11-19, and passed all of it: no line on the right longer than its neighbours, and the file
uncoloured outside its differences, five wording pairs each a short pair of lines, the three sections only the seed has
as removed blocks and the one only JanusHalo has as an added one. Two of the five pairs differ in backticks alone, and
the difference is the files' own: at line 33 the seed writes ```` ` ```mermaid ` ```` and JanusHalo
````` ````mermaid` `````, at line 130 the seed writes ```` `` ` `` ```` and JanusHalo ```` ``` ````. The seed's are code
spans that render as meant; JanusHalo's are runs of backticks that close nothing and render as themselves. The window
died once under him, a stack overflow in the library while a button was held over a padded line taller than the pane,
which any removal longer than the pane puts opposite it with or without this plan; it was fixed apart from it, and landed as PR #60.

## Two buttons walk the sections that differ

Plan 00038, open item 50. AgentBaseline's review window has *Previous section* and *Next section*, and Ctrl+P and
Ctrl+N bound on the window, which go to the previous or the next section the accumulator and the candidate on the
right do not hold alike, each in the pane that has it and the right when both do, with the keyboard there, the caret
at the heading's first column and the heading's row at the top of the view, so the mark plan 00035 puts on the
caret's section shows. Brian settled the plan's choices on 2026-11-19: the sections that differ, in the order the
panes show their rows, wrapping round by default behind a styled property nothing binds yet, Beyond Compare's Ctrl+N
and Ctrl+P, the heading scrolled to the top, and the pane that has the keyboard, F6 included. `SectionWalk` is the
walk, read from two outlines and the view's public model; `ReviewSession` hands it the accumulator's live outline and
the shown candidate's; the window keeps where a press counts from and lands it. The library does not change.

**Where a press counts from, against the plan's words.** Decision 4 counts from the caret of the pane that has the
keyboard, and from the top until the walk lands or *"a click or a key moves a caret"*. The window cannot tell a
click's caret move from an edit's, and need not: a take's or a drop's edit moves the left's caret and not the
keyboard, so counting from a caret after it goes on from the pane the operator was working in. So the walk counts
from the top until any caret moves on the candidate shown, and `Move` forgets the move its own showing made, the
right's caret put back at its start as AvaloniaEdit swaps the document, which it does synchronously. And a caret in
the accumulator's version of a section the walk visits on the right counts as being at that section: on one row with
the candidate's heading, Next would otherwise go across to the same section rather than on past it.

**Decision 8 is made by comparing the caret's line and column, not by waiting for a move.** AvaloniaEdit's
`Caret.Position` raises its move only for a position unequal to the one it holds, and the equality takes in the
visual column, which the position's getter fills in for whatever reads it. Whether a landing on the line and column
a caret already holds raises a move therefore depends on what last read the caret. `ReviewWindow.Land` reads the line
and column itself, sets the position when they differ and otherwise runs the move's handler, so the mark and the line
follow a landing exactly once either way. A caret that moves takes a selection with it, measured: a selection set
and then the caret leaves none. So `ClearSelection` matters only to a landing where the caret is already in place,
which is the case its test builds.

**Corrected 2026-12-15 — not every move AvaloniaEdit raises is one, and a landing names its section itself.** `Move`
forgets the move its own showing made, and the diff that lands after it makes another: the pane that has the keyboard
settles its caret over the padding its line has just been given. The walk then counted from there and passed over the
candidate's first section that differs. A caret still at its line and column has not moved now. And `Land` names the
section it went to in every case, in place of running the move's handler where the caret did not move: *A verb acts on
the section the window marks, and on no other*.

**What comes to the top is the heading's text.** `TextEditor.ScrollTo` with `VisualYPosition.TextTop` puts the top
of a line's text at the top of the view, below any padding the other pane's lines put above it: the row's top plus
half the slack between a row and its text, 1.2 px at the bundled font. The tests hold the property and not the pixel,
that the top row in view is the heading's with less than half of it scrolled past, and the padded case is a heading
under more rows of padding than the pane holds.

**What no test runs.** The window's sentence for a press before the candidate's diff has landed: AgentBaseline's
host has no public seam to hold a build, and a build can complete before the assignment that started it returns, so
the state is proven where it is decided, `SectionWalk.Step` given no model, and the window's one sentence for it is
read rather than run. A press is not logged: the window has no log until plan 00037's step 3 gives it one, with the
window's other acts.

**Plan drift.** Step 2 names decisions 5 to 8 and 10, and builds 2 and 4 as well, the window being where the
keyboard goes and where a press counts from.

**Proven on 2026-11-24, over the change on `d17a632`.** `Mutations/section-walk.json`, 46 mutations with its green
control, came out as declared and killed all seventeen of `SectionWalkTests`; its first run found one mutation the
compiler refused, a field left assigned and never read being `CS0414` under warnings as errors, and it reads the field
now without heeding it. The eight sets the change owes gave 374 mutations as declared and killed all 138 of their
declared tests; the suite ran 1087 of 1087 on Windows, `catch-crash` judging it healthy; and a full gate run gave all
141 as declared with all 97 guards tripped first, the accessibility gate's floor reading the 11 elements the window
carries now, measured.

## The demo's pipeline writes each line through, and an enum is logged by its name

Plan 00037 step 1, measured on 2026-11-21 against `LayeredEditors.Avalonia.Diagnostics` 1.0.1, configured as the
demo's `Program` configures it. A scratch process logged 206 lines through Serilog's static logger and through
`Microsoft.Extensions.Logging` bridged by `Serilog.Extensions.Logging` 10.0.0, as `DemoLogging` bridges it, and then
died by `Environment.FailFast`, which runs no handler and flushes nothing. All 206 were in the file, in order. The
package's `BucketedRollingFileSink` formats each event and hands it to a Serilog file sink that is not buffered, so a
line reaches the operating system as it is written: decision 4 holds with no change to the pipeline. The package
writes no line of its own at a start, so the start and exit lines are the app's to write.

**Both of its sinks render `{Message:lj}`**, the file and the F12 live log, so a string a template quotes by hand,
`section="{Section}"`, is written quoted once. **An enum is not bare there.** `j` formats every scalar that is not a
string as JSON, and an enum's JSON is a string, so `level={Level}` given `LogEventLevel.Warning` writes
`level="Warning"`, through Serilog and through `Microsoft.Extensions.Logging` alike, while the formatter of
`Microsoft.Extensions.Logging` itself, the one the library's own tests read, writes `level=Warning`. Decision 2's enums
therefore go into a template by their names, as strings, which both write bare. A boolean is written as JSON writes
one, `flag=true`, and a number bare.

**Templates' plan 00014 moved after plan 00037 was approved.** Brian settled four changes to the standard on
2026-11-20 and 21. The start line is `[App.Start] app=… version=… pid=…`, the app's name an identifier and so bare,
where plan 00037's decision 3 has `name="…"`; DiffView writes the standard's. A helper that renders through
`LogEvent.RenderMessage()`, as `DemoActionLogTests` did until step 2, quotes strings itself and prints `name=""x""`, so it
renders through a `{Message:lj}` text formatter instead. And the CodeQuality rule that checks the form will ship on
at warning, so DiffView takes the release that brings it only once its lines are converted. The enum's quoting above
went back to the Templates session for the standard to say.

## Every line the library and the demo write is the family's form

Plan 00037 step 2, done on 2026-11-23. Every line the library and the demo wrote is a tag and `key=value` pairs now,
a line for a line: each call that wrote one line writes one line still, through two templates where a part of the
old sentence was optional and is a pair of its own now. No hole carries `:l`, and `LogFormTests` holds every template
under `src` to the form.

| Tag | Writer | What it says |
|---|---|---|
| `[Diff.State]`, `[Diff.Source]`, `[Diff.SourceCleared]` | the library | A view's state changing, and a side's source assigned or cleared |
| `[Build.Started]`, `[Build.Completed]`, `[Build.Warning]`, `[Build.Failed]`, `[Build.Cancelled]`, `[Build.Superseded]` | the library | A build |
| `[Find.Started]`, `[Find.Completed]`, `[Find.Failed]`, `[Find.Cancelled]`, `[Find.Superseded]` | the library | A find, its query by its length alone |
| `[Syntax.Installed]`, `[Syntax.Unavailable]`, `[Keys.Conflict]`, `[Keys.Skipped]`, `[Render.Fault]` | the library | A pane's grammar, a key map's clashes, a decorator's fault |
| `[Pane.Click]`, `[Pane.Selection]`, `[Fold.Opened]`, `[Pane.WordWrapRefused]` | the library | The interaction lines, and word wrap turned off again |
| `[App.Start]`, `[App.Exit]`, `[App.Host]`, `[App.Window]`, `[App.Flags]`, `[App.FlagWarning]`, `[App.LogDirectory]`, `[App.Session]` | the demo | Its run, its machine, its window and its flags |
| `[App.Unhandled]`, `[App.Ignored]`, `[App.LogsFolder]`, `[File.Opened]`, `[File.OpenFailed]`, `[File.PickerUnavailable]` | the demo | Its faults, and the files it opens |
| `[Menu.Click]`, `[Diff.Command]`, `[Diff.Landed]`, `[Pane.Copy]`, `[Pane.Edit]` | the demo | Its menu, and what `ActionLog` reconstructs of the views' acts until step 4 moves those into the library |

**A value is a string or a number.** An enum goes into a hole by its name, as `ToString()` writes it, `side=Left`,
which is the approved standard's decision 3 where plan 00037's decision 2 illustrated `side=left`; decision 11 has
DiffView follow the standard where the two differ. The library writes a flag as the string `true` or `false`,
because `Microsoft.Extensions.Logging`'s formatter, which every library test reads through, writes a boolean `True`
where a family sink writes `true`; the demo writes only to Serilog and hands its flags over as they are.
`LogFormTests` calls every method of `DiffViewLog` through both formatters and holds the two lines equal, which is the
test that sees an enum handed to a hole as itself: through `Microsoft.Extensions.Logging` it reads bare, and every
other library test would pass.

**`pane=` names a pane, `side=` a side of the diff**: a click is in `pane=Left`, `pane=Right` or `pane=Unified`; a
source, a copy's direction and a file opened are on a side. A position is `at=3:4`, or `at=4` where only a line is
known, a selection `from=3:1 to=5:5`, and in the unified view the file each end belongs to is a key of its own,
`file=`, `fromFile=` and `toFile=`. The library's warnings and errors give a fixed reason, but a build's failure,
which gives the message its banner shows, and a build's warning, the builder's own sentence.

**What is not a straight rewrite:**

- **The one template outside `DiffViewLog`**, the warning `DiffPanePresenter` wrote when a host set word wrap, is
  `DiffViewLog.WordWrapRefused` now, as `AGENTS.md` §6 has every line; it named a unified pane `Left`, and says
  `Unified` now.
- **The demo's flags are `[App.Flags]`, a line of their own.** Plan 00037's decision 3 puts the command line's shape
  in `[App.Window]`, but the flags are written once, at start-up, and the window again at every resize that rests.
- **`XDG_SESSION_TYPE` is written as one of five words**, `[App.Session] kind=wayland`, `x11`, `tty`, `other` or
  `unset`, never as what the variable holds: decision 9 and the standard's decision 6 keep an environment variable's
  value out of every line, and the old line wrote it.
- **`[File.Opened]` counts `chars=`**: the old line called the length of the text it read bytes.
- **The start line names the program assembly**, `app=DiffView.Demo`, as AppServices' plan 00009 has the entry
  point name it, and `Main` returns the code `[App.Exit]` writes: the demo exited 0 after a fatal error in its
  bootstrap, so the line would have said one thing and the process another.
- **A value standing bare has no spaces or brackets**: `--edit` resolved to nothing is `edit=none`, and no culture
  `culture=machine` or `culture=invariant`, where the old line wrote `(none)` and `(machine)`.
- **The attended pass reads the new lines.** `scripts/drive-demo-interactive.ps1` read six of the old ones: this
  run's start line, the transition to `Ready`, the window's scaling, F7's command and where it landed, and the
  palette's tick. Each now reads the tag that replaced it, as ordinal text or a case-sensitive pattern, because
  `-like` takes `[App.Start]` for a set of characters. The reads were checked against lines in the form, and not by a
  pass, which borrows the desktop.

**The reading is textual.** The test project carries no compiler, so `LogFormTests` reads a template as the string
literal a log call is handed first, or second after an exception, and refuses any call it cannot read that way. Its
second test holds the reading to each way a template can leave the form, and `Mutations/log-form.json` proves all
three tests able to fail. CodeQuality's rule, Templates' plan 00014's decision 7, reads the syntax and the types, and
makes the textual reading redundant at the release DiffView takes it at.

## AgentBaseline logs its review

Plan 00037 step 3, done on 2026-11-24. AgentBaseline writes a log now, through the demo's pipeline under its own name
and directory, `AgentBaseline` where the demo's is `DiffView` and files named `agent-baseline`, and its start-up names
that directory before anything else it says. A run opens with the lines the demo's opens with, `[App.Start]`,
`[App.LogDirectory]`, `[App.Host]` and on Linux `[App.Session]`, and ends with `[App.Exit]`. The review writes a line
for each act of the operator's under a category of its own, `AgentBaseline.Review`, and the view, handed the same
factory, writes its panes' clicks, selections and folds into the same file.

| Tag | What it says |
|---|---|
| `[App.CommandLine]` | The command line's shape: `corpus=manifest` or `list`, and `seed=` and `decisions=` each `given` or `none` |
| `[Review.Corpus]`, `[Review.Seed]`, `[Review.Decisions]`, `[Review.LeftOut]` | What the review opens on, and a line for each thing the corpus left out, as the console says each |
| `[Review.Refused]` | A start-up that refused, at `Warning`, with the reason the console gives |
| `[Review.Move]` | A move, the candidate the right pane shows after it with its position, the count and its changes, `outcome=moved` or `atEnd`, and `source=keyboard` or `button` |
| `[Review.Take]`, `[Review.Leave]`, `[Review.Defer]`, `[Review.Drop]` | A verb, by the section's heading path and the candidate's label, with what it did; or `outcome=refused` with the refusal's own words; or `outcome=noSection` |
| `[Review.Save]` | A save's outcome: `warned` over stale sections, `cancelled`, `saved` with the staleness it accepted, `refused`, and at `Warning` `noDialog` and `failed` |
| `[Review.Theme]` | The theme the application was switched to |
| `[App.Window]` | The window's size and scaling as it opens, and again once a resize has rested half a second |

**A move says what made it.** F8 and the next button run one command, so the key binding hands the command
`ReviewLog.Keyboard` as its parameter and a button hands none, which the command reads as a button. A verb, the save
and the theme switch have a button and no key, and write `source=button` as written.

**Superseded 2026-12-15 — the theme switch's line.** `[Review.Theme]` is gone. AppServices' service writes the switch,
`[Theme.Toggle] from=System to=Dark`, to the same log: *The review window's theme button is AppServices'*.

**A refusal is `Information`, a failure `Warning`.** A verb or a save the tool refused is the tool doing what it was
built to do, and its line gives the refusal's message, which names heading paths, titles and labels and never quotes
a body. A save the file system refused, or one with no dialog to ask in, is a fault, at `Warning` with its exception.

**A press that did nothing is written.** A verb with its pane's caret in no section writes `outcome=noSection`, and a
move at either end of the queue `outcome=atEnd`: a reader looking for what went wrong needs exactly those, and no line
reads the same as a press that never came.

**Superseded 2026-12-15 — a verb that finds no mark in its pane.** It writes `outcome=notMarked`, with what is marked
and in which pane, and `outcome=noSection` only where nothing is marked and its own caret is in no section: *A verb
acts on the section the window marks, and on no other*.

**What is a copy, and what is not.** `ReviewLogging` is the demo's `DemoLogging` and `LogPaths` again, the library's
interaction lines raised to `Information` and the directory each platform keeps logs in, and `App`'s two last-chance
handlers and `Main`'s bootstrap are the demo's: the two apps share no project, and plan 00032 replaces all of it with
AppServices' at once. The review's own lines are in `ReviewLog`, the one place each is formatted, as `DiffViewLog` is
the library's.

**What is not as the plan wrote it:**

- **The command line's shape is a line of its own**, `[App.CommandLine]`, written once the command line is read, as
  the demo's flags are `[App.Flags]`: decision 3 puts it in `[App.Window]`, which is written again at every resize.
- **An exit after an unhandled exception says so**, `[App.Exit] code=1 elapsedMs=… reason=unhandledException`, which
  is the shape AppKit's plan 00009, approved on 2026-11-24, has its entry point write. The demo's exit line says it
  too since this step, so both apps write the exit line as the entry point will, decision 3's own measure.
- **A resize is written once it rests**, on the view's clock, as the demo's is, so a drag across the screen is one
  line and a test advances the clock by hand.

**Proved.** `ReviewLogTests` drives the window as its other tests do and reads every line through a family sink, so an
enum handed to a hole shows quoted and fails. `LogFormTests` holds AgentBaseline's templates to the form beside the
library's and the demo's, with a control of its own showing the reading reached them. `Mutations/review-log.json`
proves all ten tests able to fail: 23 mutations each killed by the test it names, and an equality turned round that
stays green. A mutation that must be a kill is chosen so it blinds the line it names and nothing else: the first cut of
one let the window schedule a resize while it was still being built, which threw before its view existed and failed
every test in the class, the named one on the wrong words, and the harness said so. F12, the fatal-error hooks and the start and exit lines run only under a platform lifetime, which no
headless test starts, so step 6's pass through the tool is what judges them.

**The section walk writes a line of its own**, `[Review.Walk]`, added once plan 00038 had landed first, as PR #62, and
this branch was rebased onto it. A press that lands names the section by its heading path and the pane that has it,
`outcome=found` or `cameRound`; one that goes nowhere says why, `atEnd`, `noneDiffers` or `notBuilt`; and each says its
direction, the candidate and whether Ctrl+N, Ctrl+P or a button made it. It is written before the landing, so a
landing that never returns still leaves its press in the log. In the rebase, plan 00038's two walk commands took the
form step 3 had given every review command, an action told what ran it. `ReviewLogTests` reads the line, and seven
mutations of it in `Mutations/review-log.json` each kill that test.

**The start-up hands the diagnostics package options it accepts, held to the package's own rule.** Step 6's first
build died before its window opened: `Program.Main` named the log `agent-baseline`, and `BucketedRollingFileSink`
refuses a prefix holding a `-`, because it reads a bucket's stamp back out of a file's name after one. It refused it
from inside `AvaloniaDiagnostics.ConfigureLogging`, and the fatal-error hook's dialog was all the run showed. No test
had handed the package those options: `Main` is the part of the start-up no test runs, and `ConfigureLogging` sets
the process's logger once and for all, so no test may call it either. `ReviewLogging.Options` builds them now and
`Main` hands them on; `ReviewLogTests` builds from them the sink `ConfigureLogging` would build, where the package
applies its rules, and pins the log's name, `agentbaseline-<date>-<hour>.txt` in the demo's `diffview` form, and the
`Information` it keeps. Three mutations in `Mutations/review-log.json` hold it, the dashed prefix first. This is what
step 6's pass is for: the start-up runs only under a platform lifetime, which no headless test starts.

## The library writes every act on its own surfaces

Plan 00037 steps 4 and 5, done on 2026-11-26. Every act of the user's on one of the library's own surfaces is written
by the library now, at `Debug` under `DiffViewLogCategories.Interaction` beside the panes' clicks, selections and
folds, so a host that raises the one category is told all of it, the demo and AgentBaseline among them, and a host at
`Information` none. The demo writes only what is its own: the machine, the window and its menu bar.

| Tag | What it says |
|---|---|
| `[Diff.Command]` | A command run from the key map, `source=keyboard`; from one of the library's menus, `source=menu` and the menu it was made in, `menu="left pane"`; from Enter in the find bar's query box, `keyboard`; or from a button of the view's own chrome, the find bar's, the banner's `Retry` and `ForceAlign` and the strip's `Dismiss`, `source=button`. By its verb; a menu's entry with no verb by its id, `Save`, `Revert`, `GoToRow` or `HideMinimap`; a host's own entry with neither by its header. A copy says the lines it sends, `pane= firstLine= lastLine=`, or else the block, `block=`, and a menu's block verb the block under the pointer |
| `[Diff.Landed]` | Where a navigation left the view, after each Next, Previous and Go to change and after a click on the connector, written whether or not it moved |
| `[Find.Query]` | A query typed into the find bar, once the typing rests: its length and never its text |
| `[Find.Options]` | A toggle of the find bar's, as the options it left |
| `[Find.Landed]` | The match a step through the matches left current |
| `[Pane.Copy]` | A copy a copy arrow asked for: the block beside it, or the selection's lines |
| `[Pane.Edit]` | A side's edits once they rest: the lines they touched and the line breaks they added and took away |
| `[Pane.Save]` | What a save chosen from a menu came to: `Saved`, `ChangedOnDisk` or `Failed`, the three a save the menu offers can reach |
| `[Connector.Click]`, `[Connector.Drag]` | A click on a polygon, by its block; a drag of the splitter, once at the release, as the split it left |
| `[Map.Click]`, `[Map.Drag]` | A click outside the viewport box, by the row it jumped to; a drag of the box, once at the release, by the row it last scrolled to |

**A surface writes, never a verb.** Each line is written by the surface the act was made on: a binding the key map
made, an entry of a menu the library built, the find bar, a copy arrow, the connector, the map, a button. The verbs
write nothing, so `NextChange()`, `CommandFor(…).Execute` and `Save` run from a host's own button are the host's to
write, as the demo's menu bar writes its own `[Menu.Click]`. Written in the verbs, a host's surface would be written
twice and the library's own once.

**A line before, an outcome after.** A command's line is written as it is about to run, with what it acts on as it
finds it: the selection a copy is about to send, which the copy may clear. What a command came to, where no other line
says it, is written after it runs: a navigation's landing, a step's match, a save's outcome. A command that throws has
its line written first, so a log that ends there says what was being done.

**Typing is one act once it stops, and stops early for another act.** A side's edits and a typed query each wait half
a second of quiet, `SideBySideDiffView.ActRest`, and a line the view writes for any other act writes them first:
written at the rest alone, three keystrokes and an F7 pressed inside it would read F7 first and then an edit made to a
change the reader had already left. A rest that came due as a newer line was armed writes nothing of its own,
`RestingLine`'s generation.

**A host's menu entry is written as the host left it.** A menu's entries are wrapped as the library builds the menu,
after every handler of the opening event, so an entry a host added or retitled is written too, by its id or else its
header. A replacement menu is the host's own, and nothing of it is wrapped. A host whose header carries text it would
not have logged gives the entry an id.

**What the demo keeps.** `ActionLog` is down to `[App.Host]`, `[App.Window]` and `[Menu.Click]`. The chords, the
landings, the menus' choices, the copies and the edits it reconstructed from outside, plan 00029's, come from the
library in the shapes the demo had given them, so `DemoActionLogTests` asserts the same lines from their one writer,
and the interactive pass's reading of `[Diff.Command] command=NextChange source=keyboard` is unchanged.

**What is not as the plan wrote it:**

- **Steps 4 and 5 are one change.** Neither is green alone: the library's lines beside `ActionLog`'s write each act
  twice into the demo's log, and `ActionLog` trimmed before the library writes leaves the demo's tests reading
  nothing.
- **A menu's choice is proved through the menu the view opened.** The demo's test ran the entries an opening event
  handed it, which the library does not wrap; it picks from the menu `LastMenu` holds now, through the built item's
  own command, which is what a pick runs.
- **The banner's and the strip's buttons are written**, `Retry`, `ForceAlign` and `Dismiss`: decision 6's list does
  not name them, and its rule, every act on the library's own surfaces, does.
- **A click on the connector is followed by its landing** though it names the block it lands on, so every way to the
  current change reads the same: the act's line, then `[Diff.Landed]`.

**Proved.** `InteractionLogTests` drives each surface and reads every line, the unified view's find bar, banner and
strip among them, whose handlers are that view's own; holds a host at `Information` to none of them across every act
added here; and holds the sentinel to no line across a menu's copy, the find bar and typing. `LogFormTests` reads
every new method of `DiffViewLog`, each branch, in a family sink and under `Microsoft.Extensions.Logging`, and its
demo mutation moved to a line the demo still writes. The first run of the owed sets found two mutations the compiler
refused: each flipped a null test, the key map's and the menu's, and the nullable analysis rejected the dereference
that followed before any test ran, so neither proved anything. Each now hands out the bare command, every field still
read. The four sets the change owes then ran as declared in four worktrees, each test killed by one:
`interaction-log.json`'s 45 mutations over its 24 tests and `demo-action-log.json`'s 12 over its 11, the repaired
two among them; `log-form.json`'s 13 over its 3; and `view-emphasis.json`'s 6 over its 5, owed by `DiffBuildController.cs`.
The suite ran 1097 of 1097 on Windows, which `catch-crash` judged healthy.

## A host's own edit is written as the host's

Plan 00037 step 6, on Brian's word of 2026-12-03, in the `/choices` that followed the first pass through the tool. A
take or a drop rewrites AgentBaseline's baseline through its `TextDocument`, and the library wrote that edit as it
writes any change to a side's document: a `[Pane.Edit]` half a second after the verb's own line, which a reader of the
log could tell from the operator's typing by its timing alone. Of keeping the line as it was, labelling it, or
dropping it, he chose the label, with the three side by side: the edit line is the only one that says where in the
baseline a take landed, and the label says who made it.

**A scope the host opens.** `SideBySideDiffView.BeginHostEdit()` hands out an `IDisposable`, and every change to either
side's document while one is open is the host's: its line ends `source=host`. A host edits the document it already
holds, through AvaloniaEdit's own calls, so a scope is the one shape that covers however many of them an act makes,
as `DiffViewStrings.Override` covers a test. It is the edit that counts and not the verb that made it: a copy or a
revert a host runs inside a scope is the host's edit too.

**Never one line with a reader's edit.** Opening the outermost scope writes whatever line is still resting, so a
scope's edits are a line of their own and two scopes are two lines; and a reader's edit made while the host's line
rests writes the host's first. A scope opened inside another is the outer one's. The host's line rests as any edit's
does, so the act's own line comes before it, `[Review.Take]` before a take's edit as `[Pane.Copy]` before a copy's.

**In AgentBaseline** a take and a drop each open one, and nothing else there edits a document; typing in the baseline
stays the reader's.

**Proved.** `InteractionLogTests.An_edit_the_host_makes_is_written_as_its_own_and_never_one_line_with_the_readers`
interleaves typing and scopes, two scopes back to back and one inside another, and reads every line; six mutations in
`Mutations/interaction-log.json` each kill it: the flag, each of the two flushes, the nesting, a scope that never ends
and the writer. `ReviewLogTests.A_take_and_a_drop_write_their_edits_as_the_hosts_and_typing_stays_the_readers` reads a
take's, a drop's and a typed edit's lines, and two mutations in `Mutations/review-log.json`, each unwrapping one verb,
kill it. `LogFormTests` reads the labelled line in a family sink and under `Microsoft.Extensions.Logging`, and
`fixtures/api/sidebyside.txt` gains the one member. The ten sets the change owes ran 389 mutations as declared in four
worktrees, each of their 153 declared tests killed by one, and the suite ran 1118 of 1118 on Windows, which
`catch-crash` judged healthy.

## CodeQuality moves to 2026.4.1211

Plan 00039's decisions 1 and 5 to 9, which with *A run's restore after a pin it moved is held by a fixture of the
harness's own* close open item 42. Brian, 2026-12-03: *"One plan of its own covering the sync and one CodeQuality bump
to the newest release at the time, so a single full gate run covers it"*.

**Three pins move together, the family's kit's own at Templates `2026.4.1212`:** CodeQuality `2026.4.1104` →
`2026.4.1211`, AssemblyQuality `2026.4.1031` → `2026.4.1126` and AutoVersioning `2026.3.916` → `2026.4.1202`, so one
full gate run covers the three where each alone would owe one of its own. XamlQuality stays at `2026.4.1111`:
`2026.4.1204`'s one change reads `:is()`, which no markup here writes, Templates' Avalonia template keeps `2026.4.1111`
too, and a move would re-open every rule's reading for nothing this repository would see.

**Each was read before it moved.** CodeQuality `2026.4.1211` adds `BNCQ1011` to `BNCQ1015` and `BNCQ3002` to
`BNCQ3006`, and its `BNCQ1009` follows a delegate held in a local to its body since Inspections `47195c9`. Measured
before the move, in a throwaway clone at the new pins with every analyzer diagnostic a warning, it reported over the
solution the four sites Inspections had found reading `main` at `8e51345`, and over every script two lines of one.
AssemblyQuality `2026.4.1126` was read and not run: its sources add `BNAQ1010` and `BNAQ1011`, an IL reader the two
share with `ICSharpCode.Decompiler` beneath it, and an optional `AssemblyFinding.Source` that `ToString` writes only
when a rule sets one, so no rule the gates construct changed, nor `Subject`, which their anchors read; the comment
above its pin carries that reading. AutoVersioning `2026.4.1202` renames its ids, now `BNAV00` to `BNAV04`, makes
`BNAV05` an error for a `BuildTimestamp` that is not `yyyyMMddHHmmss`, holds a Debug build's stamp to the day since
`2026.4.1116` and writes the stamp's zone into `AssemblyDescription`. Nothing here names an id of either spelling or
reads `AssemblyDescription`, both harnesses pass `yyyyMMddHHmmss`, and it reported nothing. The harnesses keep the
one stamp they pass a run, which overrides the day's hold, so their builds are as they were and the figures of
*What a mutation's build pays for* stand as measured: `AGENTS.md` §5.

**What CodeQuality found is answered where it stands.** No rule is switched off for a file or a project, and a
suppression is a `#pragma` around its one line with its reason above it, as *CodeQuality joins the analyzers, and
AssemblyQuality moves to 2026.4.1031* has it. The suppressions listed there stand, and these join them:

| Rule | Where | How it is answered |
|---|---|---|
| `BNCQ3004` ×2 | `HeadlessTestApp.cs` and `BaselineTestApp.cs`, each headless test assembly's `AvaloniaTestApplication` | Not suppressed. Each assembly states `[assembly: AvaloniaTestIsolation(AvaloniaTestIsolationLevel.PerTest)]`, the level it ran under, so nothing changes at run time. The rule's other answer, `PerAssembly`, would give the ordinary tests beside the headless ones one application; moving the headless tests into an assembly of their own is open item 45's, a plan of its own |
| `BNCQ3003` | `DiffBrushes.Resolve`, the lookup of each key of the brush table | Suppressed. A misspelt key no longer falls back to the Light palette's colour without a word: `BrushKeyTests.Every_key_of_the_brush_table_is_one_both_variants_of_the_palette_define` fails on one |
| `BNCQ3003` | `DiffPanePresenter`'s constructor, the lookup of `TextAreaThemeKey` | Suppressed. The key is the presenter's own constant, and a lookup that finds nothing throws on the next line, so a misspelt key fails every test that makes a pane |
| `BNCQ1009` ×2 | `scripts/mutate-gates.cs`, a shard's `OutputDataReceived` and `ErrorDataReceived` under `--parallel` | Suppressed, with the reason its twin in `scripts/mutate-behaviour.cs` gives: `record` writes the line to the shard's log under a lock and counts the lines that open with `--- `, and throws on no line a shard prints |

**The brush table is held to the palette.** `BNCQ3003` found a real gap: a key misspelt in the table fell back to the
Light palette's colour without a word, and nothing read the table's keys. `BrushKeyTests` asks every key
`DiffBrushes.KeyOf` gives over every `DiffBrush` to be one both variants of `DiffView.Tokens.axaml` define: the table's
30 among each variant's 44, the other 14 being the chrome's, which the control themes read and the table does not, so
the test asks for the table's keys among the palette's and never for the palette's whole set. `ThemeResolutionTests`
holds the colour-blind palette to the same keys. Its set, `tests/DiffView.Avalonia.Tests/Mutations/brush-keys.json`,
misspells a key of the table, takes a key out of one variant, and carries a green control, each as declared.
**Dismissed**: CodeQuality's own fix, which the Avalonia template took in `37e434c`, the keys as constants of a class
passed to a helper whose parameter carries `ResourceKeyAttribute`, and `Resolve`'s loop written out a call per key
because `BNCQ1011` follows no table. Beside this test it adds only that each lookup passes a constant, which the
table's switch over `DiffBrush` already does in one place, and it rewrites a table the renderers read through.

**Each new rule that can fire here has a build kill in `scripts/mutate-gates.cs` naming its id**, so a release that
silenced one shows as a survivor: `BNCQ1012`, `BNCQ1014`, `BNCQ3002`, `BNCQ3003`, `BNCQ3004`, `BNCQ3005` and
`BNCQ3006`. `BNCQ1014` and `BNCQ3003` are inert wherever xunit is referenced, so theirs are planted in `src`;
`BNCQ3003`'s takes the presenter's suppression away, and `BNCQ3004`'s takes away the test assembly's attribute. Each
was run alone with `--only` before the full run, and each was rejected by the build with its own id. Three rules have
nothing here to read and no kill: `BNCQ1011` a key parameter marked with `ResourceKeyAttribute`, which nothing here
declares; `BNCQ1013` an app on `AppServices.EntryPoint`, which neither app is yet; and `BNCQ1015` a generated resource
class, which no project declares. Neither new AssemblyQuality rule joins the gates: `BNAQ1010` checks confinements a
gate would have to declare, and `BNAQ1011` the same marked parameters.

**`BNCQ1012` reached six behaviour mutations as well, and they now plant their shapes behind a suppression of it.**
The run of every set the branch owes found six mutations, in three sets, killed by the build where each names a test:
an enum handed to a template's hole, in three of them, a `:l` format, a demo line that is a sentence and a template
built at the call, the shapes `log-form.json`, `demo-action-log.json` and `review-log.json` plant to prove
`LogFormTests`, `DemoActionLogTests` and `ReviewLogTests` able to fail, and
`DemoActionLogTests.The_library_s_interaction_lines_reach_the_demo_s_log_at_the_level_it_keeps` was left killed by no
mutation at all. Each now wraps its whole statement in a suppression of `BNCQ1012`, as the gate mutations behind a
suppressed `BNCQ1001` and `BNCQ1004` do: a suppression is how such a line would ship, the rule's own message names one
as the way past it, and the tests are what hold a line then, while `mutate-gates`' build kill proves the rule itself.
The test each names and the words it must say are unchanged. **Dismissed**: retiring the tests as the rule's
duplicates, which would leave a suppressed line held by nothing; and a third verdict for `mutate-behaviour`, killed by
the build, which would prove the rule a second time and leave the tests unproven.

**`mutate-gates`' shard handler is suppressed rather than rewritten.** *CodeQuality joins the analyzers, and
AssemblyQuality moves to 2026.4.1031* judged it as safe as its twin while the rule could not yet see it, and open item
42 foresaw this suppression. **Dismissed**: one `try`/`catch` that logs, as the rule's message asks, which would answer
one finding two ways in twin handlers, or retire a recorded decision, for a throw neither handler can make on a line a
shard prints.

**A newer CodeQuality was out before the move landed.** `2026.4.1212`, Inspections `412d7dc` of 2026-12-11, *complete
BNCQ1014's backlog*, is tagged and on nuget.org. The plan's target is the kit's pin, `2026.4.1211`, and the move stays
there: `2026.4.1212` is unread here, and a move to it re-opens every rule as any pin move does, owing a full gate run of
its own.

**Superseded 2026-12-15 — it has been read, and the pin moved**: *CodeQuality moves to 2026.4.1212*.

**The runs.** A full gate run over step 4's commit, `f822c96`, in four worktrees, gave all 148 mutations as
declared, 130 killed by the test each names, 16 by the build and 2 green by design, and tripped all 97 guards first,
in 13 minutes. Every behaviour set the branch owes, all 29, ran in four worktrees over `f822c96`, 774 mutations in 98
minutes, and 768 were as declared; the three sets holding the six `BNCQ1012` reached, run again over `9b692d2` once
those were re-planted, gave all 61 of their mutations as declared in 7 minutes. So all 774 are, and each of the 373
tests the sets declare is killed by one but the four an `inert-at-pin` marker excuses at a pin that has not moved.
The suite ran 1120 of 1120 on Windows in `en-US` and again in `de-DE`, each `Passed!` and judged healthy by
`catch-crash --expect auto`. `9b692d2` changes three sets and nothing else, and no gate and no test reads a set, so
the gate run and both suites stand for it. Both commits are named as `main` has them: the merge rewrote each with its
tree unchanged, and the branch the runs were made on went with it.

## The release resolves its version through release-target, and still names its ids

Plan 00039's decision 3, closing open item 43. Since Templates#90, merged 2026-11-11, `repo-conventions check`
requires `scripts/release-target.cs` of a repository whose `packages.push` names ids, and every release resolved
through it. That ran against Brian's choice that DiffView's release names its own ids, so the plan put the difference
to him as its decision 3, and he approved it as written on 2026-12-14.

**The resolving step runs the script and keeps what was there.** `release.yml`'s step keeps the preflight's branch and
both its refusals, and where a tag push or a dispatch with a version stripped the `v` in bash, it runs
`scripts/release-target.cs -- resolve`, its `run` reading only its environment, as the template's does. The script is
Templates' `2026.4.1212` copy, blob for blob and never edited here. It writes six keys to the job's environment:
`VERSION`, `TAG` and `IDS`, and `FAMILY`, `PREVIOUS_TAG` and `LATEST`, which stay empty because
`.github/repository.json` declares no family. It stops the release on a version that is not `YYYY.Q.MMDD` with `Q` its
date's quarter, and on one below the newest nuget.org lists for either id unless nuget.org lists that very version.
Nothing here checked either before, and nuget.org takes each without a word, for good. `scripts/assert-packages.cs`,
copied beside it, runs after the pack, the preflight's included: every package the pack produced is one
`packages.push` declares, every one it declares was produced, and the README each carries links only absolutely. It
reads what was packed, where `PackagesPushTests` reads the project files, so the two fail on different mistakes.

**DiffView departs from the kit in one rule, as Brian chose.** The kit's `AGENTS.md` has a release push the ids the
script resolves, and its `scripts/AGENTS.md` has what a release publishes decided in `release-target.cs` and never in
the workflow's bash. Here both publishing steps go on naming `Bennewitz.Ninja.DiffView.Core` and
`Bennewitz.Ninja.DiffView.Avalonia`, and `AGENTS.md` §1's rule stands, that the release pushes the packages it names:
`check` asks only that some line of `release.yml` run `resolve`, and `IDS` is `packages.push`, which
`PackagesPushTests` holds to the two ids the steps name before the release packs. **Dismissed**: Templates'
`release.yml` whole, which pushes whatever `IDS` resolves and reverses Brian's choice for no check this one lacks; its
`NUGET_USER` refusal guards a push step that skips on an empty variable, where DiffView's login fails on one. Also
dismissed: an `exempt` entry for `release-target` in `repository.json`, a NOTE on every run and neither refusal.

**How it was proven.** The resolving step's script ran in Git Bash on Windows, its four variables set and `GITHUB_ENV`
a scratch file: it wrote `2026.4.1215`, its tag and both ids for the tag `v2026.4.1215`, nuget.org listing neither id,
and refused `v2026.4.915`, a September date in the fourth quarter, a dispatch with no version and a preflight with one,
each in its own words. Not under WSL, whose SDK `10.0.401` restores `Microsoft.DotNet.ILCompiler` `10.0.12`, which
advisory `GHSA-p3jp-9v83-76w9` makes `NU1903`, an error under warnings as errors, before any script runs.
`assert-packages` passed over a pack of the solution and refused the same folder once a package neither list names
was put beside them. One assertion of
`PackagingTests.The_release_workflow_carries_the_tag_version_into_build_and_pack` moved with the step, the version
coming from `scripts/release-target.cs -- resolve` where it came from `GITHUB_REF_NAME#v`.

## The reference sources are the family's reference kit, in reference/src

Plan 00039's decision 4, closing open item 47. Templates changed its kit's layout on Brian's word of 2026-11-17,
merged as `164c9a5`, its PR #108, and its `repo-conventions` holds it: `check` fails a tracked kit without the
`/reference/src` line, any file under `reference/src` git sees and a `fetch-reference.*` outside `reference/`, and
`check --repo`, run from Templates, fails a `reference/fetch-reference.cs` that differs from its own.

**The kit is Templates' `2026.4.1212`.** `fetch-reference.cs`, its three shields, `AGENTS.md` and `CLAUDE.md` are
copied blob for blob, and `README.md` is the kit's with DiffView's own part where the kit says it lists no source: the
five sources, the packages that pin each, what is checked out and what reads it, and what a clone fetched under the old
layout does. A change to any of them is made in Templates and copied back, so every repository that keeps the kit runs
the same script.

**Every checkout is a folder under `reference/src/`, which `.gitignore` ignores whole with one line,
`/reference/src`**, and no `!` line, the kit's own files staying in `reference/`, where the shields must be for
MSBuild's walk up from a checkout. A single path rather than a folder pattern, because a checkout linked in from
elsewhere is a symlink, which to git is a file. The script refuses a `dir` outside `reference/src/`, asks git whether
`reference/src` itself is ignored, which a linked checkout cannot defeat as it defeated the old question about each
checkout's `.fetched-ref`, and on Windows refuses unless `LongPathsEnabled` is 1, which it is on the Windows box and on
GitHub's Windows runner. Every path that reads a checkout moved with it: `theme-audit.json` and the report it
generates, `ThemeResolutionTests` and the README's theme-audit command. `scripts/pack-diagnostics.cs` reads
ClaudeForge's `dir` from `sources.json`, so its code followed without an edit.

**The checkouts on the Windows box were moved, not fetched again.** Each records in its `.fetched-ref` the commit it
was made at, and the script reads a checkout present when its `HEAD` is that commit and the ref it was fetched at is
the pin, so all five read `present` at their pins under `reference/src/` as soon as they moved.

**A clone fetched under the old layout keeps its checkouts where they were.** Git no longer ignores
`reference/<name>` and shows each as an untracked nested repository, which a `git add` of the folder would commit as an
embedded one; the script fetches every source again into `reference/src/` beside them. The kit's README says to move
each to `reference/src/<name>`, which keeps it at its pin, or to delete it. ⚠ The plan said `repo-conventions check
--offline` reads such a checkout's files until it moves. Measured, it does not: it reads what git lists, and git lists
an untracked nested repository as one entry and descends into none, so `check` conforms with the old checkouts in
place.

**One digest of the theme audit moved with a path.** Regenerated over the moved checkouts, `docs/theme-audit.md`
differs in its paths and in the Semi + compat row's digest, `d2eff5d2b9b0` to `61141963aac9`, every file it hashes byte
for byte as it was. XamlQuality `2026.4.1111`'s `AuditRunner.Digest` hashes each file's path relative to the deepest
folder all of a row's files share. A row whose files lie inside one checkout keeps its digest when the checkout moves;
the Semi + compat row spans the Semi checkout and `src/DiffView.Avalonia/Themes/Compat`, so that folder is the
repository's root and the move is in its paths. ⚠ So a row composed from two trees is not described by its digest
alone, against the rule XamlQuality's own comment gives, that a digest describes what was audited and never where it is
checked out.

**AgentBaseline's walk reads the new layout.** It names a copy by the folder just inside the one holding copies, which
on the kit's layout is `src` for every checkout, so ClaudeForge's `AGENTS.md` would have read as a copy of
`src/ClaudeForge/AGENTS.md`. It names a copy under `reference/src/<name>/` as the repository `<name>`'s, as it names one
under `reference/<name>/`; steps over `src` under `reference` alone, a worktree called `src` being a worktree of the
repository holding it and a bundle called `src` a copy of the repository called `src`; and names no document for a
file sitting in that `src` itself. `corpus.json`'s three new mutations, each run alone, are killed by
`CorpusExclusionTests.Each_copy_is_named_and_judged_by_the_document_it_copies_not_by_its_bytes` and
`CorpusExclusionTests.A_copy_sitting_directly_in_a_copy_directory_is_named_with_no_identity`, and the one mutation the
change left matching nothing was re-pointed.

**Dismissed**: the old folders' names kept in `.gitignore` for a while, which would leave a checkout at an old pin
beside the fetched one without a word.

## A run's restore after a pin it moved is held by a fixture of the harness's own

Plan 00039's decision 10, the other half of open item 42. Item 30's mutation that moved XamlQuality's pin back held
the run's restore after a pin's revert end to end, and it went when the build began refusing the older pin: since then
the listing test held `Mutation.RestoresAfter` and nothing held its call site, *mutate-behaviour restores after a
revert, and a moved pin owes only what it reaches*.

**The fixture pins a package of its own.** `fixtures/mutations/restore-after-revert/` is a test project outside the
solution, behind shields of its own as `reference/`'s checkouts are, so nothing of the root's props reaches it and its
own `Directory.Packages.props` is the only one it reads. It pins xunit.v3, to run its tests as the repository runs its
own, and DiffPlex for its assembly, which says which version it is and depends on nothing, so a moved pin changes that
version and nothing else. Its set, `fixtures/mutations/set-restore-after-revert.json`, moves DiffPlex from `1.9.0` to
`1.7.2`, which a test reading the loaded version kills; then fails a test in words carrying the version the build
compiled against, which after the first edit's revert is `1.9.0.0` again, so a run that skipped the restore after that
revert reads `1.7.2.0` there and goes `wrong-assertion`; and lists the two pins the other way round as its green
control. The harness takes an edit to any `.props` for an edit to what restore reads, so the fixture's own pins count.

**The test runs the harness in a checkout of its own.**
`RestoreAfterRevertTests.After_a_mutation_that_moved_a_pin_the_next_build_restores_against_the_pin_again` copies the
fixture and its set into a git repository under the temp directory with a `DiffView.slnx` at its root, which is how
the harness finds the root it runs in, runs the harness there, and asserts every verdict as declared. A checkout of its
own, because a run refuses to start in a checkout another live run is editing, as a run of the test's own set is
editing this one, and because a run here would edit the checkout under the suite. It took 28 s on the Windows box, and
every CI leg runs it.

**Its set filters every run to its class.** `tests/DiffView.Avalonia.Tests/Mutations/restore-after-revert.json`
names `RestoreAfterRevertTests` as its class and holds the test with two mutations, the run no longer remembering the
mutation before it, so that the build after a pin's revert skips its restore, and a green control. It runs as the
harness's own set does, from a copy of the script or with `--parallel`, the test running `dotnet run` on the script,
and `EditsItsRunner` refuses it from the script itself. **Dismissed**: the test in `MutateBehaviourTests`, the class
every run of the harness's own set is filtered to, so that every mutation of that set would build the fixture; and the
test in a class of its own held by a mutation of the harness's own set, whose baseline and green control, both filtered
to `MutateBehaviourTests`, would never run it.

## A run is read with its colour taken out

Plan 00039's step 7. PR #64's first CI run failed one test on all four of the legs that run the suite,
`RestoreAfterRevertTests.After_a_mutation_that_moved_a_pin_the_next_build_restores_against_the_pin_again`: the harness
it runs read the fixture's two red mutations as `aborted` and its green control as `ok`, where every run on the Windows
box had read all three as declared.

**On a CI runner `dotnet test` colours what it writes, into a pipe as well.** The .NET SDK `10.0.405` picks the
terminal of a Microsoft.Testing.Platform run from the environment (`MicrosoftTestingPlatformTestCommand`): plain text
under `--no-ansi` or wherever it finds an AI agent's variables, and otherwise, with `GITHUB_ACTIONS` or `TF_BUILD` set
to `true`, a terminal that writes colour codes whether its output is a screen or not. It starts each line it colours
with one and the line after it with the reset, so a failed test's line reads `ESC[31mfailed` where a desk reads
`failed`. `Judge` found a failed test only at a line's start, so on a runner it found none, and a red run with no test
failed by name is a host that died. A green run read right, its summary found by a search an escape does not stop.

**No run an agent makes could show it.** Claude Code sets `CLAUDECODE` and `CLAUDE_CODE_ENTRYPOINT`, which the SDK's
`LLMEnvironmentDetectorForTelemetry` reads, so every `dotnet test` it starts writes plain text, CI's variables or not.
The failure reproduced on the Windows box only with those two and `AI_AGENT` cleared and `GITHUB_ACTIONS` and `CI`
set: both red mutations `aborted` and the green one `ok`, as on the runners.

**Corrected 2026-12-15 — PowerShell's `*>` keeps the escapes.** This said the output had also to be captured as the
process wrote it, `*>` taking escapes out itself, which had been assumed and never measured. In pwsh 7.7.1 one
`dotnet test` run leaves nine escapes in a log written through `*>` with a runner's variables and none with an
agent's, so the variables are the whole of the condition.

**A reader takes the escapes out before it reads.** `Judge.Plain` removes CSI and OSC sequences, the two kinds the
SDK's terminals write, and `Judge.Read` and the check of a mutation's declared words read only what it leaves.
`fixtures/mutations/ci-coloured.log` is one failing run of the restore fixture's tests as a runner writes it, and
`ci-no-ansi.log` the same run under `--no-ansi`;
`MutateBehaviourTests.A_run_a_CI_runner_coloured_is_read_as_the_same_run_without_its_colour` holds that the first
carries escapes, then that both are read as the kill they record, and alike. The harness's own set holds the test with
*a run is read with its colour left in*. With CI's variables set and the agent's cleared, `RestoreAfterRevertTests`
passes on the Windows box, its own run's log carrying nine escapes.

**Dismissed**: `--no-ansi` on every `dotnet test` the harness starts, in place of the reading or beside it. It mends
the harness's own runs and no log captured elsewhere, `--judge`'s included, and a reader that holds only while its
writer is configured one way breaks the next time one is not. And an escape allowed for before `failed` alone, which
mends one pattern and leaves every other reading of a run one colour away from the same fault.

**Two more readers were left as they were**, `mutate-gates`' `TrippedGuards` and `catch-crash`'s `Count`, each reading
from a line's start. CI runs neither over a run, and open item 55 had them.

**Superseded 2026-12-15 — those two take it out too.** Each was given a run captured under Linux as a runner's
`dotnet test` writes one. `catch-crash` refused a run of three test projects that had passed, for missing its counts:
the summary's outcome is coloured, so the first count under it begins with the reset. `mutate-gates` read a gate that
had failed under one of its mutations as failed, and no guard as tripped, the failed test's line and its frame each
beginning with an escape; a full run's closing judgement would have failed every guard. Each takes the escapes out
once now, ahead of every reading. A script stands alone, so `Judge.Plain`'s pattern stands in all three.

`mutate-gates` could be shown no run without making one, so it has `--read <log>`: what every judgement of a run rests
on, its outcome, the gate tests it failed and the guard each stopped on, run over a captured log and nothing built.
`fixtures/test-runs/` holds the three logs as they were written, the mutated gate's run coloured and under `--no-ansi`
and the passing run coloured, and `Mutations/catch-crash.json` and `Mutations/mutate-gates.json` put each fault back.

## The caret's column on a padded line is read and never set

On 2026-12-15 open item 52's tests, run against the review window as it stood, ended the test host with `0xC00000FD`,
a stack overflow. Its trace repeated the presenter's own handler of a caret move, `NormaliseCaretColumn`, setting the
position that raised the move. No timing was needed: one *Take* in the review window did it, the candidate's section
three lines shorter than the baseline's and the left pane's caret resting at a heading below it.

**The handler asked the model whether a line has padding, and the line on screen can disagree.** After an edit that
changes the line count AvaloniaEdit keeps every line it built that the change did not touch, and the model keeps its
line numbers until the re-diff lands, or for good where a host turned `LiveReDiff` off. So a line built without
padding can come to a number the model pads. On that line column 0 is the text's own first column. The handler found
the caret there and set 1, which moved the caret again; the next read put the column back to 0, column 1 of that line
being its next character's; and the handler, called for the move it had made, set 1 again. An edit above a caret at a
line's first column is enough: a block copied from the other side, a take, a drop. A padding generator a fault has
disabled leaves every padded line in the same state.

**Where a line does have its padding, the handler's set was never reached.** The padding element has no caret stop at
column 0, so AvaloniaEdit moves a caret there to column 1 the next time its position is read, and the handler began by
reading it. With the handler switched off the 43 tests of five presenter classes passed,
`Home_pressed_twice_on_a_padded_line_keeps_the_caret_on_the_first_text_column` among them, which had been its guard.

**So the handler reads the column and sets nothing.** The read is what is left to keep, and it earns its place. With
no read there, a caret an edit leaves on a padded line stays at column 0 until something else asks, which in a focused
pane is AvaloniaEdit showing the caret, a dispatcher job later: the column moves then, and `Caret.PositionChanged` is
raised for a move nobody made. A host that follows the carets takes it for the reader's, as the review window did until
open item 52.

**Dismissed**: deleting the handler, which leaves that late move. And asking the built line for its padding in place of
the model, which ends the loop and keeps a second writer of the caret for a case AvaloniaEdit already settles.

**The tests run under `CaretTripwire`**, `ScrollTripwire`'s sibling for a caret moved by its own move's handler, where
nothing scrolls. AvaloniaEdit's handler of the same event asks for the caret to be brought into view, and it was added
in `TextArea`'s constructor, ahead of the pane's; so counting those requests runs first at every level of the
recursion, and a throw unwinds it. `CaretColumnTests` holds an edit, a block copied in the editor, a caret put on such
a line and a faulted generator, each stopped by the tripwire when the set is put back, and that a caret's move onto a
padded line is over when the edit returns, which fails when the read is taken out (`Mutations/caret-column.json`).

## A frame never moves the caret

Testing open item 52 on 2026-12-15 showed a second fault in a pane's caret. `DiffCaretRenderer` reported *Visual was
invalidated during the render pass*, which switched the caret off and put the view in `Degraded` until the next model.

**Drawing the caret read its visual column, and that read can move it.** AvaloniaEdit works the column out when it is
asked for, against the line as it is built, and forgets it whenever the lines are built again. A caret at the start of
a line is at column 0. Once a landing model has padded that line column 0 is the padding's, so the next read moves the
caret to 1 and raises `Caret.PositionChanged`; the pane answers by asking for the caret to be drawn again, and Avalonia
refuses to have anything invalidated while it renders.

**Three things have to meet in one frame**: the pane has the keyboard, its caret is at the start of a line the landing
model pads, and the caret is due to be drawn. The last is what makes it rare. The caret is on a layer of its own, which
a landing model does not have drawn again, and otherwise AvaloniaEdit settles the column in a job it posts after the
layout, before the caret is next drawn. Its blink has the layer drawn every half second, and a scroll does. Deleting
whole lines is the ordinary way there, the caret being left at the start of the line after them, which is the line the
re-diff pads. With the old read put back, two lines deleted in the editor degraded the view 4 times in 4 where the
caret was drawn in the frame the re-diff landed in, and once in 4 where nothing asked for it; with the fix, in none
of 8.

**So a frame is given where the caret is, and not the caret.** `TextBands.ForCaret` takes a position and works its
column out as AvaloniaEdit would, which on a padded line is the text's first. AvaloniaEdit still moves its caret, in its
own job and outside the render pass. One caret is not placed by its location: a box selection can take it past the end
of its line, where its location is still the line's end. `DiffCaretRenderer` keeps that column from the caret's last
move, and lets it go when the box selection ends, since the caret is then back at its line's end without a move that
says so and the next box selection would begin by drawing it where the last one left it.

**Dismissed**: the location alone, which was the first draft and draws a box selection's caret at the end of its line;
the column the box selection itself ends at, which says nothing of a caret past a line's end with no selection, as a
host that turns `EnableVirtualSpace` on can have; and settling the column ahead of each frame, from the events that
come before one, which is the same read made in three places and right only while their order holds.

`CaretColumnTests` holds the frame, the box selection's corner and the box selection begun where another was cleared,
and `Mutations/caret-column.json` puts each of them back.

## A verb acts on the section the window marks, and on no other

Open item 52, Brian's choice of 2026-12-14: Take, Leave and Defer act while the line under the panes names the
candidate's section and Drop while it names the baseline's, and otherwise the verb does nothing and says which pane to
put the caret in. Until then each verb read its own pane's caret wherever the operator was working, so a drop pressed
after a take went to the section under a left caret nothing had moved.

**"Names" is read as "marks".** The line also says what a command did, a save's warning or the end of the queue among
them, and a verb must not stop acting because of what the line says. So the window holds one section and the pane it is
in: it marks that one, the line says it as the window comes to name it, and the verbs act on it. It is the section at
the caret that moved last, or at the caret of the pane that took the keyboard since.

| After | The window names |
|---|---|
| A caret's move, typing included | The section that caret is in, or none |
| A pane's taking the keyboard, by F6 or a click where its caret already was | The section at that pane's caret, or none |
| A take | The candidate's section it took, though its edit may move the left's caret |
| A leave, a deferral, and a verb that was refused or did nothing | What it named before |
| A drop | None: the edit leaves the left's caret in the section beside the one removed, and a second press would remove that one |
| A move to another candidate | None, until a caret moves or a pane takes the keyboard |

**A caret still at its line and column has not moved, whatever it raised.** AvaloniaEdit raises
`Caret.PositionChanged` for any position unequal to the last one, and the visual column counts. Once a landing model
pads the line of the caret in the pane that has the keyboard, AvaloniaEdit settles that caret over the padding and
raises the event for a move nobody made. Measured with F8 pressed in the right pane onto a candidate whose first line
is padded: the window marked a section nobody had pointed at, and the section walk took the caret for one to count
from, so the first press of *Next section* went past the first section that differs. The walk's half had been there
since plan 00038. `ReviewWindow.FollowCaret` compares the caret's `Location` with where it last saw it; `Position` would
work the visual column out as it is read, and may raise a move itself.

**And the text can change under a caret that stays.** Delete takes what follows the caret and leaves the caret where it
is, so the comparison passes over what it raises, and a heading edited that way would go on being named as it had read.
While the window names a section of the baseline, `ReviewWindow.OnLeftTextChanged` names it again from the text as it is
now, and only where the caret stayed: an edit that moves the caret raises that move as it ends, after `TextChanged`, and
`FollowCaret` reads it. Counted over a typed letter, Enter, Backspace, Delete, an undo and an arrow, each key parses
the baseline once, as it did before. One parse takes 2.5 ms over 25,000 characters and 13 ms over 174,000, medians on
the Windows box.

**After a drop the section walk goes on from where the section was.** A press of *Next section* counts from the section
its caret is in and goes past it, and a drop's edit leaves the caret in the section beside the one it removed. That one
stood marked until this item. A drop leaves nothing marked now, so a press counted from the caret would go past a
section nobody had been shown: of sections in a row that only the baseline has, dropped as they come, every other one.
The window keeps the place the drop left, as a line of each pane (`WalkPlace`), and a press counts from it until a caret
moves, a pane takes the keyboard or another candidate is shown. A line of each pane, and not the caret's own section
counted in: the re-diff lines the rows up afresh, and a section only the candidate has, which stood beside the dropped
one, can come to stand above the baseline's next, where a press that began at the baseline's would pass it over.

**What a verb that does nothing says**: *Nothing to drop: "One" is marked in the right pane. Put the caret in the left
pane, in the section to drop.* With nothing marked it says that in place of the first part, and where nothing is marked
and its own pane's caret is above the first heading, it says that, as it always has. The log writes the first two as
`outcome=notMarked`, with the heading path marked and its pane, `none` where nothing is, since the title's path is
empty too; and the last as `outcome=noSection`.

**Two things it does not do.** Straight after F8 pressed in a pane nothing is marked, and that pane has the keyboard
already, so there only a move of its caret marks a section. A click exactly where the caret is makes none, and nor does
a key that leaves it where it is: an arrow, Home or Page Up with nowhere to go, or Delete, which takes the text after a
caret that stays. A verb then asks for the caret in a pane it is in. Any click or key that does move the caret marks a
section, and so does a press of the section walk. And a block copied into the baseline with the view's own arrows, which
open item 51 has, can move the left's caret when it lands above it; the window names the section there, its mark shows
it, and the verbs follow the mark.

**Plan drift.** Plan 00035's decision 9 marks the section in the pane whose caret moved last, and plan 00038's decision
2 gives as its reason that each verb reads its own pane's caret. The mark follows the keyboard as well now, and the
verbs read the mark. And plan 00038's decision 4 has a press count from a caret or from the top, where after a drop it
counts from the place the drop left.

**Dismissed**: item 52's other way out, the line naming *Drop*'s section whichever caret moved last, which Brian passed
over; keeping the baseline's last parse by its text's version, to spare an edit a second one, a copy of the text's state
to keep right where the caret's place already answers; and leaving the section beside a dropped one named, which is how
the window stood and what makes a second press of *Drop* take it.

`NamedSectionTests` holds the rule, and `Mutations/named-section.json` takes it away one part at a time, the defect
itself among them. `SectionWalkTests` holds the walk after a drop, with its edits in `Mutations/section-walk.json`.

## CodeQuality moves to 2026.4.1212

Brian, 2026-12-15, through `/choices`: the release plan 00039 left unread goes in with the next change that owes a full
gate run, as a commit of its own, so that one run covers the two. Open item 52's is that change, the gates reading the
markup of the window it edits.

**It was read before it moved, and it changes one rule.** Inspections `412d7dc` completes `BNCQ1014`, which reports a
colour named in a view-model. A hex string handed straight to a call the rule reports is now reported once, at the
call, where it was reported twice; and two shapes it passed over are reported, an Avalonia brush made from a colour
packed in a `uint` and a conversion a colour type declares into itself. A view-model is told by its name, its file, its
folder or its bases, and nothing under `src` or `tests`, nor any script, is one. So the move could find nothing here,
and a build of the solution and of each script at the new pin found nothing.

**The rule's build kill stands as it was.** `scripts/mutate-gates.cs` plants a view-model whose property returns a hex
string handed to no call, which the release reports as before.

**The pins beside it stay** where *CodeQuality moves to 2026.4.1211* put them, none of them part of this release.

## The find bar's row wraps, and its count keeps one width

The find bar was one row that neither wrapped nor gave way. In German on Linux, with a count showing, its Close button
began at 933 px in a 900-pixel view, where it could be neither seen nor clicked (open item 53). **Brian chose on
2026-12-14 that the row wraps**: every button on screen and in tab order at any width, and the count given room for its
longest text, so that typing never takes the bar from one line to two.

**The row breaks between its groups, and inside a group only where the group is wider than the view.** The query box,
the four toggles, the scope buttons with the separator before them, and the count with *Previous*, *Next* and *Close*
each stay together while they fit. A flat row of twelve controls would break wherever the width ran out, between *L*
and *R* or between the count and the button that moves it. The order on screen is the order it was, so Tab still goes
the way the row reads. The scope group is hidden as one, where each of its four controls was hidden by itself.

**The count's place is held by the longest text it can show, laid out in it and never drawn.** Each view gives the bar
that text beside the count, `DiffFindBar.LongestCountText`: the *match n of n* sentence in the chrome's own language,
with the search's cap in each of its numbers. So the place follows the font and the language, and a host that raises
`FindOptions.MaxMatches` gets a wider one. The text is drawn at no opacity rather than hidden, a hidden control taking
no room, and it is out of the control view, or a screen reader would read a count nobody asked for. Only in a view
narrower than the place itself is the end of a long count cut.

**What it costs is room.** In Segoe UI the place is 253 px wide in English under Semi, where *match 2 of 7 (L 4 · R 3)*
takes 129, so the row ends at 947 px where it ended at 823, and a view 900 px wide shows it on two lines. Under Fluent
it ends at 874 px and fits there. The room stands empty between the scope buttons and *Previous* until something is
counted.

**Dismissed**: a fixed width for the count, which is wrong in the next font or the next language; the query box giving
way first, which Brian weighed and which only moves the width at which the row runs out; what the row cannot hold put
behind a button of its own, which he weighed too and which hides controls the rule wants on screen; and the count on a
line of its own, which costs every bar a second line to spare the narrow ones.

`FindBarRowTests` asks both views, at fourteen widths in nine languages and at four fractional scalings, whether every
control is in the bar and none covers another; whether Tab keeps its order on one line and on several; and whether any
control moves as a query is typed and its matches walked. `Mutations/find-bar-row.json` undoes each of them.

## A cancelled build changes nothing, and a landed one is in flight no longer

Open items 59 and 60, on Brian's word of 2026-11-10 that races found are fixed. A trial of Avalonia `12.1.3` ran the
whole suite on Linux over this branch on 2026-12-15, and one test of its 1,246 failed in German, none in English.
`EditUnderFoldTests.A_revert_after_a_same_line_edit_leaves_each_fold_over_the_lines_it_covered` asks that no build be in
flight before it reverts, and was handed one that had finished. Nothing in it was Avalonia's. Reading why turned up the
second fault, which a person can meet.

**A build that landed inside its own start was still called in flight.** It is the mechanism of *A state before a build
lands is read with the build held* again: a worker that is done before it is awaited has its outcome applied inside the
call that started it. Landing set `CurrentBuild` to null, and that call then wrote the finished task over it. A search
of 2,000 rows or fewer runs on the UI thread, so each one landed that way and `CurrentFind` held its finished task until
the next. Only tests read either, three of them on the premise the slow leg broke. A start records its task now while it
is unfinished and not otherwise.

**A cancel that starts nothing let the cancelled work land.** An outcome was applied while its generation was the
latest, and clearing a source cancels a build without starting another, so the cancelled one stays the latest. The
builder looks at its token for the last time before it puts the model together, and a source cleared after that was
answered by a `Ready` view comparing a side that was gone. A search looks once every 256 rows, and an edit, the find
bar's close, another query and a new model each cancel one that way, so its matches could come back to a bar just
closed. The token is asked again as an outcome lands, on the UI thread, where every cancel is made, so none can fall
between the look and the landing.

**Dismissed**: recording null for a task that has finished, which clears the build a host starts in answer to the one
that landed; raising the generation on a cancel, which logs a build nothing superseded as superseded and leaves
`CurrentBuild` holding it; posting every landing to the dispatcher, so that none falls inside its start, which mends the
first fault alone and moves the moment at which every quick build lands, for every host; and loosening the three tests,
whose premise is right.

**Proven by making it happen**, as that section did. What runs a view's builder is a seam now, `Worker`, and one that is
done before it is awaited has a build land inside its start every time. `InFlightTests` asks the side-by-side view and
the unified one, all nine of its tests failed over the old code three runs in three, and `Mutations/in-flight.json`
takes each guard away. Both window suites then ran in a copy whose every build of less than 300 ms lands inside its
start, and no test there depends any longer on one that does not; with the first mend taken out of that copy, the three
`EditUnderFoldTests` failed and the other six passed.

**Found beside them and left**: a host that changes a source from inside one of the view's own notifications, open
item 61.

## Avalonia moves to 12.1.3

2026-12-15, a change of its own ahead of open item 44, which takes AppServices' `ThemeToggleButton` into AgentBaseline:
`Bennewitz.Ninja.AppServices.Avalonia` needs Avalonia `12.1.3` or later, at `2026.4.1203` and at `2026.4.1210` alike,
and this repository pinned `12.1.2`. Moved by itself, what the framework changes is told apart from what the button
does.

**`12.1.3` and no later, though nuget.org lists `12.1.6` and `12.2.2`.** `Bennewitz.Ninja.DiffView.Avalonia` is a
library, and the version it is built against is the lowest a host can have, so it asks for what it needs and no more.
It is the version AppServices pins too, so a host of both resolves the one each was tested on.

**Every Avalonia package moves and nothing else does.** `12.1.3` depends on the SkiaSharp, the HarfBuzzSharp and the
`xunit.v3.extensibility.core` that `12.1.2` depends on, so the reason *Test stack* gives for xunit's pin stands, and
AvaloniaEdit `12.0.0` and Semi.Avalonia `12.1.0.1` each ask for an earlier Avalonia than either.

**It was read before it moved.** Of its 142 files two are in the themes the audit reads, one line each: the Fluent and
the Simple theme's window decorations give the panel behind a window's title another role. So the report's three digests
over those folders move and no key, count or compat dictionary does. What else could reach a diff view is a
`TextBlock`, which keeps its text runs until its content changes, and a popup's place, which no longer counts its
child's margin. Its headless fix, Avalonia's PR #22222, mends the start and the end of a test session and not who claims
the UI dispatcher, so open item 45 is as open as before.

**No picture moved.** Before the change was made the whole suite ran under Linux with the new version laid over item
53's branch as it then stood, and each of the 66 frame baselines passed as it was.

## The review window's theme button is AppServices'

2026-12-15, open item 44. Brian's word of 2026-11-16 was that AgentBaseline's theme button might give way to one
every app of his could use. AppServices published it, `ThemeToggleButton` in `Bennewitz.Ninja.AppServices.Avalonia`,
and AgentBaseline takes it at `2026.4.1210`.

**The markup says that the button is there, and nothing more.** It shows ☾ Dark or ☀ Light, the theme a click switches
to, as the button it replaces did. What it is called is its own now: it is read out as *Switch to dark theme* or
*Switch to light theme*, where this window's said *Toggle theme* whichever it was, and it is found by `ThemeToggle`,
where this window's was `ToggleTheme`, so one id finds the button in every application that takes it. Its tooltip is
the package's too, which says what a click does and no longer that the system's theme is followed until the first.

**The start-up gives it its service, not the window.** A service asks the application for a theme as it is built, and
an application has one. A window that built its own would put the application back to the system's theme every time a
window was made, as nearly every test of this tool makes one. Nor is it built in `App`, where AppServices' guide builds
it, because no headless test reaches `App`: `Startup.Open` takes the application as it takes the window, so a test opens
the window as the tool does, finds the application asking for no theme, and clicks its way to each.

**The switch is written by the service.** Its line is `[Theme.Toggle] from=System to=Dark`, at `Information`, to
Serilog's process-wide logger, which the diagnostics package configures and the review already writes through, so it
lands where `[Review.Theme]` did. That line went with the handler that wrote it, because two lines for one click read
as two clicks. The tests' captured log stands in for the process's logger now, so they read both as one log.

**Two gates read one button fewer, and a test reads that one.** `BNXQ1002` and `BNXQ1011` find a control in markup by
its element's name and look for its name and its tooltip beside it. `ThemeToggleButton` is not a name they know, and it
sets both in code. So the test that opens the window asserts both over the button itself, and a tooltip gate whose floor
said seven buttons, from before the window had ten, now says the nine it reads.

**Only the theme comes.** The package brings dialogs, file pickers and a bridge for Avalonia's log too, and this tool
has those from `LayeredEditors.Avalonia.Diagnostics` or from Avalonia. Moving them is plan 00032's, and nothing here
uses them.

## A headless test that goes missing fails the run

2026-12-16, plan 00040, open item 45. As each headless test starts, Avalonia's session lets go of the UI thread, and
takes it again only as the compositor is built, near the end of that test's setup. A thread that reads
`Dispatcher.UIThread` in between owns it, and the test that is starting is lost: AvaloniaUI/Avalonia#22021. The library
does read it on a pool thread, as each build and each search ends, so a test that leaves one running is enough.

**The item said that such a test fails. It does not: it is missing from a run that passes.** The error comes before
xunit has said that the test starts. xunit 3.2.2 keeps it as a cleanup failure of the test's case, with no test counted,
and the part of it that reports to `dotnet test` drops that message. So the run says `Passed!`, one test short, and
exits 0. The drop is xunit#3660, mended in 4.0.3, which no released Avalonia test package runs on.

**A setup that always throws is lost the same way, every headless test at once.** With one letter left out of the
address the library publishes for its theme, the build passes and so does the run: 562 tests of 1193, none failed, every
headless test of both window projects missing. CI and the release each took such a run at its word.

**It has happened here once, most likely.** Of the 976 suites that passed in the CI runs GitHub still keeps, 2026-09-18
to 2026-12-15, one was short: the Ubuntu job of 2026-10-01, 710 tests where the German leg beside it ran 711. Its log
says neither which nor why. The race is asleep otherwise: watched over a whole run, every build and every search came
back to the test that began it, which the rule that a build is awaited is for and nothing enforces.

**The choice was Brian's, and he took the smaller way.** He had put the item to a plan as a move, every headless test
into an assembly of its own where all share one application, and the plan put that move beside three others:

| | The race | What it risks |
|---|---|---|
| **An application for each test, as before, and a lost test fails the run** — taken | Rarer, not ended | A test lost all the same is a red check, or a refused release, to run again |
| One application for each assembly, the tests where they stand | Ended | What a test leaves behind is the next one's, and xunit draws their order afresh for each run. Two tests minded it, and one of them failed three Linux runs of six until it was mended |
| The same in an assembly of their own, the move | Ended | The same, between headless tests alone, for 36 files moved and 14 split |
| Tests that dispatch to the session in their own bodies | As before, a lost test failing by name | Nothing new, for some 595 test methods rewritten |

Ending the race by sharing what each test now has to itself would put another failure at random in its place, and that
is the trouble the item is about. Should the race wake, the run says so now and keeps the test's name.

**What holds it.** Each workflow step that runs the suite counts what ran in the same step, `catch-crash --check
suite.log --expect auto`, which reads the suite's size from the build and refuses both runs above; the step names
`shell: bash`, because only then does GitHub run it with `pipefail`. `SuiteCountTests` holds every workflow to that.
xunit's own report names each lost test and its error, which neither the run's output nor the trx does, so CI keeps it
beside the trx and the release when a step fails. `HeadlessSetupTests` sets each project's test application up once from
an ordinary test, whose error is kept. And `UiThreadClaim` has the session's thread take the UI thread as the first step
of each setup, through a public hook of `AppBuilder`, naming the thread that got there first if one did.

**A theory's rows are ones xunit can write down.** A theory with a row it cannot is listed as one test and runs as one
for each row, so the count would refuse a whole run over nothing. Every theory here was already so, and `catch-crash`
points at the theory when more tests ran than were listed, where its words had sent the reader the other way.

**Measured**, on Avalonia `12.1.3` and xunit 3.2.2:

| What was asked | Answer |
|---|---|
| One read of the dispatcher at a random moment of each dispatch, 20,000 to 100,000 of them | The moment is 15 to 21 µs a test, and 0.28 to 0.50 µs with the claim. With one application it is none |
| A thread that reads it without a pause | 1,997 dispatches of 2,000 lost, and half to nine in ten of them with the claim, so the claim is no help there. With one application, none |
| The window suite beside six builds left running after each headless test | Ten tests lost in five runs without the claim, one in six runs with it, every run `Passed!` |
| CI's two steps and the release's, as their runner runs them, coloured | Exit 0 each time: 1202 of 1202 on Windows for CI's two, 1268 of 1268 on Linux for all four, and no error in xunit's reports. No assembly the release packs was written after its build |
| `ci.yml`'s `Test` with the theme's address mistyped and the setup's tests taken away | The build passes and the run says `Passed!`. The step exits 1, *"only 563 of an expected 1194 tests ran"* on Windows and 563 of 1260 on Linux, and the reports name all 631 lost tests on Windows, each with the address that has no XAML |
| What the count adds | About seven seconds to a run of minutes |

**One check of the plan's did not come out as it was written.** Its step 2 asks for three runs beside those abandoned
builds with nothing missing, as three had gone before it was approved. The three made of the finished work, 748 tests
each, lost one test between them: `ViewerNavigationTests`' test of the folds, in the second. It is the moment the claim
leaves, under a load no run of ours has, and the plan says that the race is rarer and not ended; so the figure above
counts all six runs, and no more were made in search of three clean ones. What the change is for held: `dotnet test`
said `Passed!`, `catch-crash` refused the run, *"only 747 of an expected 748 tests ran"*, and xunit's report gave the
test's name with the claim's words, *"Thread 30 ('.NET TP Worker') took the UI thread as this test was being set up"*.

The plan's section 2 has what was dismissed, a line each.

**A fixture that claims the dispatcher, as ClaudeForge and Templates have, deadlocks under `[AvaloniaFact]`.** A
dispatch's task completes on the session's thread and whatever awaits it goes on there, while `[AvaloniaFact]` blocks
xunit's thread until the session has run the test: once the two are one thread, it waits for itself. A `Task.Yield()`
after the dispatch leaves that thread, 300 times of 300, where `ConfigureAwaitOptions.ForceYielding`, the mend the
family's guide gave, left it in none. `HeadlessSetupTests` yields after each dispatch for that reason, and Inspections
was told on Brian's word on 2026-12-16.

## The host's last assignment wins, and a view finishes speaking first

Open item 61, scheduled by Brian on 2026-12-16. A view says that a build starts, and what one came to, as some ten
property changes in a row, and a host may assign a source from a handler of any of them. The build it asked for began
there, inside a change half made. Assigned as a build was announced, it threw `ObjectDisposedException` out of the host's
own assignment, because it had disposed the token the outer build went on to read, or had the same text compared two to
four times. Assigned as a build landed, it left the view saying `Ready`, with no document, while the host's build ran.

**What was asked for waits until the view has finished, and then it is one build.** `BuildRequests` holds it, a class of
its own because the side-by-side controller and the unified view each had a copy of the order, and a second copy is
where they would part. It takes up both sides' documents first, says that a build starts, and runs it only once nothing
it said has been answered with another request.

| | What a host sees | Why not |
|---|---|---|
| **The view finishes, then takes up the last request** — taken | Each change it was told of is true as it is told, and the last thing said is about the last thing asked | |
| The outer change stops as soon as it finds that a newer one began | The same at the end, but the rest of the change never said | A check after every line that raises something, some twenty in each view, and the one forgotten is the defect again |
| The assignment is posted to the dispatcher | The same, a turn later | A host that assigns and reads `State` on its next line, as every test here does, would read the state before it |
| The host is told not to | An exception, with a better message | It is what a binding between two views does without meaning to |

**What it costs a host is said in the hosting guide.** Until its handler returns, the side's document is the one before,
and an edit made to it there is lost with it. A build answered with another raises neither `BuildCompleted` nor
`BuildFailed`: it was not the last word, and a host that counts them counts what it was shown. Those two come after
everything else, so a build asked for from one of them starts at once, as it did.

**The wait opened a way to lose a file, so the side lets go at the assignment.** A side has its new source's path from
the moment it is assigned, and while the document waited it had the old text too. A `Save` from the same handler then
wrote the old text over the new file, wherever the old side had come from no file and so left no stamp to compare. The
edit, the handlers and the stamp go as the source is assigned now, in `IDiffSurface.OnSourceAssigned`, and the handlers
go onto the new document in `OnDocumentReplaced`. That replaces *`OnSourceReplaced` is called before the document is
assigned, and that ordering is the contract* above, whose one call did both.

**Proven.** Of the eighteen new cases in `InFlightTests`, seventeen were tried on the code before the change, as it was
meant to fail, and sixteen did. One of those failed for nothing, answering a property the unified view never raises, and
answers `Document` now; the fifteen others met the exception, the repeated compares or a `Ready` view whose build was
running. The seventeenth passed, because it answered `State`, the last thing said, and answers `ChangeCount` now. The
eighteenth, the `Save`, came with the hazard it is about. So those three rest on the mutations, as each of the class's
tests does: `Mutations/in-flight.json` holds 22, of which 21 are red and one is green by a stated law, and the four
other sets the change owed came out as declared with it.

## A saved report lists the lines that no decision accounts for

Open item 51. The review window hosts the library's editor, and that editor copies by the diff's alignment: the arrows
in the line numbers, `Alt+Left` and the copy entries of a pane's menu. Plan 00034 decision 5 kept a take from copying
that way, because over a reordered candidate it writes one rule over another, and a copy records no decision either.
Brian copied a line so on 2026-11-30. On 2026-12-16 he chose to keep the copies and have the report own up to them: it lists
every line of the baseline that no decision accounts for, whether a copy or typing put it there. On 2026-12-21 he chose
to have it list what is gone as well, in a list of its own: a copy deletes where the candidate has no line, a hand
deletes, and a rule gone with no drop is the quiet case a log of decisions would otherwise never show.

**It is read from the text and not gathered as edits are made.** What the decisions leave is the seed with each take and
each drop of this run made to it, and `UnaccountedLines` reads the baseline against that both ways: what the baseline
holds beyond it, each line with its number, and what it holds beyond the baseline, each line with the section it stood
in, having no number in any file the reader can open.

| | What it gets right | Why not |
|---|---|---|
| **The baseline against the seed with this run's decisions made to it** — taken | A copy taken over by a later take, an edit undone and a line typed back as it was are nothing to report, with nothing said for it. It reads what a save already has | |
| A note of each edit as it is made | It could say which lines a copy brought and which were typed | Every edit, undo and redo moves the lines noted before it, and a note that slips by one names the wrong line. Brian's choice does not ask which it was |
| A line diff of the two whole documents | One call | A section moved by hand reads as one deleted and one written, every line of it |

**Sections are paired by heading path, then the rest as one text.** A take and a drop find a section by its path, so
this does too, and a section moved by hand lists nothing. A heading renamed by hand changes the path of every section
under it. Paired by path alone, each of those would be listed whole, once each way; what no path pairs is read as one
text against the other instead, and the heading's one line is listed each way.

**A paragraph is held to its words, each way.** Before the two are compared, the other text is re-broken in the lines of
the one being listed, the reading a candidate is shown by, so wrapping a paragraph otherwise lists nothing in either
list: plan 00036 made that the same version everywhere else. So a line gained is listed in the baseline's breaks and a
line lost in the breaks it stood in, and a line changed by a word is in both lists. Blank lines are not listed.

**A take undone is listed both ways.** What it replaced is back and gained, what it brought is gone and lost: the
decision recorded accounts for neither, and the report says of the take itself that it was removed or edited, as it did.

**Proven.** `tests/AgentBaseline.Tests/Mutations/unaccounted-lines.json` holds 22 mutations, one of them green, a
condition negated with its branches exchanged, and `save.json` gains five and `review-window.json` one, each ahead of
its set's green control. Run over the change in four worktrees with `stores.json`, which the change to `RestartTests`
owed, the four sets gave all 174 mutations as declared and killed every declared test: all 18 of
`UnaccountedLinesTests`, 9 of `SaveTests`' tests, 13 of the review window's and 13 of the stores'. A first run over it
found every set's baseline red and mutated nothing: three tests of the whole report, two in `RestartTests` and one in
`ReviewWindowTests`, did not yet expect the new section, and a report's change now runs the whole project before its
proofs.

## XamlQuality moves to 2026.4.1216, whose audit roots each file at its own source

Open item 63, Brian's choice of 2026-12-21. XamlQuality `2026.4.1216` carries the fix this repository asked for,
Inspections' PR #200: the theme audit digests each file's path from that file's own source, so moving one checkout no
longer moves another's row of `docs/theme-audit.md`. The package stays test-only here.

**The release was read by a probe, as item 14's were, not by its source.** Between the two tags 91 source files
changed, and among them are rules the gates construct: the template parts, the peers, both slot rules, both
item-container rules and the key bindings' focus. Items 30 and 40 read their releases by the source, one rule moving
in each; here that would be a reading of every rule by hand. So a scratch probe, never committed, read every rule the
package exports, found by reflection so that one source compiled at both pins, each as constructed by default, over
`src`, the library's markup, the demo's and AgentBaseline's, and over `src` and the library's markup again with the
model, the UI assembly and AvaloniaEdit's handed in. It ran at `2026.4.1111` and at `2026.4.1216` over `5fb6fba`.
None of the 66 readings both pins take moved: the same counts, the same findings and the same skipped subjects, word
for word. What the gates construct otherwise, with names or with assemblies of their own, the suite reads at the new
pin.

**The ten new rules stay off.** `BNXQ1012` to `BNXQ1021` each do nothing until a gate constructs it. Over the same six
scans eight of them read nothing at all. `BNXQ1012`, *no markup asks for a binding the XAML compiler does not check*,
inspects one binding, in AgentBaseline's markup, and `BNXQ1021`, *every lookup by name of a resource that varies by
theme passes the theme variant*, one lookup once the assemblies are handed in, and neither finds anything. Whether to
adopt any of the ten is Brian's, and for later.

**Three digests of the report move, and nothing else does.** At the new pin `ReferenceAuditTests` found
`docs/theme-audit.md` stale and the compat dictionaries as they were, so the report is the test's own fresh run, the
order its message gives. The digests of Simple, Semi + compat and ClaudeForge move, the three rows the Inspections
session named, and every count stands. `docs/template-parts.md` reads the same.

**Proven.** A moved pin owes every behaviour set whose project resolves the package, so `mutate-behaviour --owed`
ran all 24 of `DiffView.Avalonia.Tests` in four worktrees, AgentBaseline's resolving none of it: all 292 mutations as
declared, and every one of the 168 tests they declare killed, in 51 minutes. A full gate run over the change,
`mutate-gates --parallel 4` on the same day, gave all 148 mutations as declared, 130 killed by the test each names,
16 by the build and 2 green by design, and tripped all 97 guards first, in 11 minutes.

## BNXQ1012 and BNXQ1021 become gates

Open item 64, Brian's choice of 2026-12-23. Of the ten rules XamlQuality `2026.4.1216` brought, item 63 found two with
something here to read, and he turned those two on as a change of their own after item 63 and left the other eight
off. Both are about a failure that builds and then says nothing, so they share one gate file, `SilentFailureTests`.

**`BNXQ1012` reads one binding, and it is compiled.** The rule reports a binding Avalonia's XAML compiler does not
check: a `{ReflectionBinding}`, or a `{Binding}` that `x:CompileBindings="False"` reaches. The repository's markup holds
one binding with a path, the review window's outcome band, `IsVisible="{Binding #OutcomeText.Text, …}"`. The rule
takes a plain `{Binding}` with no directive around it as compiled, which holds here because the root
`Directory.Build.props` sets `AvaloniaUseCompiledBindingsByDefault`. The gate scans all of `src`, so a binding written
later in the library, the demo or AgentBaseline is read the day it is written.

**`BNXQ1021` reads code, and only when it is handed the assemblies.** The rule reports a lookup by a literal key, with
no theme variant, of a resource that markup defines only in a variant's theme dictionary, which such a lookup never
searches. It finds lookups in compiled code, so its scan is handed the library's assembly and the demo's: handed none
it reads no code, inspects nothing and reports clean, and the floor is there to notice. It reads the presenter's
lookup of `TextAreaThemeKey`, which is defined outside every variant and so found. `DiffBrushes.Resolve` computes its
keys from its table and passes `ActualThemeVariant`, so the rule does not read it, and `BrushKeyTests` already holds
every key that table gives to both variants of the palette. AgentBaseline's assembly is not one the test project
references, and its code looks no resource up by name.

**`Skipped` is asserted first and must be empty.** A key defined in `Default`'s dictionary as well as a variant's, as
every token of `DiffView.Tokens.axaml` is, is one a lookup with no variant may find as another variant's value, and the
rule names such a lookup in `Skipped` rather than in its findings. A lookup the rule could not decide is not one it
found sound, so the gate fails on one. `BNXQ1012` names nothing in `Skipped`, and its gate asserts its floor first.

**Each floor is the population, one.** As the tooltip gate's are: a binding or a lookup taken away trips the floor as
surely as a scan that stopped reaching it, so the floor moves in the change that takes one away.

**Proven.** Six mutations in `scripts/mutate-gates.cs` make each of the five guards the first to fail: `BNXQ1012`'s
scan pointed at markup-free ground, the outcome band bound by reflection, and the band put under
`x:CompileBindings="False"`; and `BNXQ1021` meeting a token looked up with no variant, which it names in `Skipped`,
handed no assemblies, and meeting a key only `Dark`'s dictionary defines, looked up with no variant. A full gate run
over the change, `mutate-gates --parallel 4` on 2026-12-24, gave all 154 mutations as declared, 136 killed by the test
each names, 16 by the build and 2 green by design, and tripped all 102 guards first, in 12 minutes at below-normal
priority beside other sessions' builds. The whole suite passes, 1242 of 1242 on Windows in `en-US` and again in
`de-DE`.

## DiffView moves to .NET 11

2026-12-24, open item 65. Templates' plan 00016, which Brian approved on 2026-12-16, puts the family on one target,
`net11.0`, a repository moving once everything in the family that uses its packages has. Nothing uses DiffView's,
which have never been published, and AppKit waits on DiffView through AgentBaseline's use of AppServices. The Templates
session told this one on 2026-12-24, and Brian said to start the same day.

**One target, and no step between.** `Directory.Build.props` names `net11.0` where it named `net10.0`, as does the
restore-after-revert fixture's own project, and `global.json` asks for SDK `11.0.100`, rolling forward to the newest
feature band of 11.0. No project targets both: a project on two versions of .NET is what `repo-conventions check`, taken
from Templates in this change, now fails.

**The libraries no longer reference `Microsoft.Extensions.Logging.Abstractions`.** .NET 11's base framework carries it,
and a reference to it is NU1510, an error here: the first build on 11 stopped at both libraries. The model referenced it
and used nothing of it, the shape the nuspec gate's comment named as what `BNAQ1003` cannot see, so its package now
depends on DiffPlex alone and `PackagingTests.The_model_package_declares_exactly_the_dependencies_it_should` expects
that. The mutation that gives the model a framework reference needed NU1510 suppressed only because ASP.NET Core then
carried that package too, so it suppresses nothing now. `Serilog.Extensions.Logging` moves to `11.0.1`, whose own
dependency brings Serilog `4.4.2`; nothing pins Serilog, so no older pin stands in its way.

**git's output is read as UTF-8 by name, and nothing else's.** Templates reported that under SDK 11 a redirected
`dotnet run` is left on the console's own code page where SDK 10 gave it UTF-8. Measured here with the console at 437,
a script run by `dotnet run` with its output redirected, reading its children's output as a `ProcessStartInfo` does
by default or with UTF-8 named, found:

| | SDK 10 | SDK 11 |
|---|---|---|
| The code page handed to a script that needs no build | 65001 | 437 |
| The code page handed to a script the run rebuilt | 65001 | 65001 |
| git's em dash, read by default | right | `ΓÇö` |
| git's em dash, read as UTF-8 | right | right |
| pwsh's `ä`, read by default | right | right |
| pwsh's `ä`, read as UTF-8 | right | U+FFFD |

The last four rows are a script that needed no build. The console was at 437 again after each run, so a build sets it
while it runs and puts it back; with the console at 65001 both SDKs read every row right. git writes UTF-8 whatever the
code page, so `mutate-gates` and `mutate-behaviour`, which start git and dotnet through one helper each, name UTF-8 for
git alone. pwsh writes in the console's code page, which is why `drive-demo`'s reader of its UI Automation script is
left as it was, German names and all. By the same readings, the em dashes `MutateBehaviourTests` asserts in
`mutate-behaviour`'s output do not survive a 437 console under either SDK, the test host decoding 437 what SDK 10's
script wrote in UTF-8 and what SDK 11's writes in 437, which has no em dash; at a UTF-8 console, as this box's agent
shells are, the two SDKs agree.

**The scripts' headers lose their version.** Each called itself a ".NET 10 file-based app"; each is now a ".NET
file-based app", which the next move will not have to edit. `reference/README.md` says the same of `fetch-reference.cs`
and is Templates' copy, so it goes back to Templates instead.

**Proven on SDK `11.0.101`.** The whole suite passes, 1242 of 1242 on Windows in `en-US` and again in `de-DE`, the
same tests as on .NET 10; the trimmed publish for `linux-x64` carries no warning; a full gate run gave all 154
mutations as declared, the framework reference's among them, tripping all 102 guards first; and all 40 committed
behaviour sets gave all 914 of their mutations as declared, every declared test killed by one but the four that their
`inert-at-pin` markers excuse.

## Transitive pinning comes off

2026-12-26, open item 67, Brian's choice of that day through `/choices`. `CentralPackageTransitivePinningEnabled` had
been on since the bootstrap commit, with no reason recorded. Templates' conventions, *Build properties*, leave it off
in a repository that publishes packages, because `dotnet pack` then lists every pinned package a project reaches only
through another as a dependency of its own, and nuget.org keeps a version's dependencies for good. Here it did that
once: `Bennewitz.Ninja.DiffView.Avalonia` listed DiffPlex `1.9.0`, which its project never references and reaches
through `DiffView.Core`. Nothing is published yet, so nothing listed it for good.

**No version moved, which is what the conventions ask to be looked at first.** Off, a central version applies only to
a project that references the package, so one that overrode what another package brings, a security fix for example,
would be lost without a word unless its project took a reference of its own. The solution was restored with the
setting on and then off, each as a global property, and `dotnet list package --include-transitive` read every
project's resolved versions both times: 275 resolutions over the seven projects, 60 of a package the project
references and 215 of one it reaches through another, and not one resolved to a different version. Every package pinned here that a project
reaches through another already arrives at the pinned version from whatever brings it.

**What the packages declare now.** Packed from the Debug build, `DiffView.Core` declares DiffPlex `1.9.0`, as
before, and `DiffView.Avalonia` declares `Bennewitz.Ninja.DiffView.Core`, its project reference, and the three
packages it references, Avalonia `12.1.3`, `Avalonia.AvaloniaEdit` `12.0.0` and `AvaloniaEdit.TextMate` `12.0.0`.
DiffPlex reaches a consumer through the model's package, which is where it belongs.

**Plan 00025's note that the nuspec gate's coverage depends on the setting is superseded, not edited.** It said that
without the setting a transitively acquired package would not appear in the nuspec, and that is so: the gate,
`PackagingTests.The_model_package_declares_exactly_the_dependencies_it_should`, now sees what the model's project
references and nothing its dependencies bring. Every new `PackageReference` and every framework reference still
changes the set it holds to equality. What it gave up is a package one of the model's dependencies starts to bring,
which with the setting on showed only when that package had a version here; a consumer restores such a package
through the dependency's own nuspec, so it was never the model's to declare.

**Nothing tests that the setting stays off.** `repo-conventions check` does not read it, and the nuspec gate reads
the model's package alone; the comment above the setting in `Directory.Packages.props` names this entry.

## CodeQuality and XamlQuality move to 2026.4.1224

Open item 68, Brian's choice of 2026-12-26 through `/choices`: both packages move to the release the Inspections
session announced on 2026-12-24, after transitive pinning came off, every rule at its package default and `BNCQ1018`
left off. The two were taken from `2026.4.1212` and `2026.4.1216`, across the `2026.4.1221` release of each.

**CodeQuality adds six rules and changes four, and none reports anything here.** New and on: `BNCQ1016`, a number
parsed from text range-checked with nothing refusing NaN; `BNCQ1017`, a stream moved to its end after the
`StreamWriter` over it is made; `BNCQ1019`, an Rx `RetryWhen` that limits its retries with `Take`; `BNCQ3007`, a
window's bounds saved as it moves with nothing checking them against the screen; and `BNCQ3008`, a test or a fixture
that ends on the headless session's thread. New and off: `BNCQ1018`, a nullable field filled by `??=` and read again
with no lock, which the package ships off because the same form is correct on one thread. Changed: `BNCQ1007`, a
producer built by `Observable.Create` that catches what `OnNext` throws, now passes a try around the `OnNext` alone
whose catch hands what it caught to a delegate it was given; `BNCQ1008` takes the body a call belongs to from a helper
the new rules share; `BNCQ3002`'s message no longer offers returning the dispatch's task; and `BNCQ3004` shares its
reading of a headless test with `BNCQ3008`. At the new pin the solution and each of the eleven scripts build with no
diagnostic. The Inspections session had run the new
rules over `main`, `BNCQ3008` excepted, and found nothing; `BNCQ3008` finds nothing either, because every test here that
awaits a dispatch yields after it, as `AGENTS.md` §5 has asked since before the rule.

**A build kill for each new rule that can fire here.** `scripts/mutate-gates.cs` plants, where the rule reads:
`BNCQ1016` and `BNCQ1017` in the model, their shapes from the package's own documentation; `BNCQ3007` in the UI
assembly, a window that records its position and size from its `PositionChanged` and `Resized` handlers behind a test
of `WindowState`, the rule being inert in a project that references a test framework; and `BNCQ3008` by taking away
the yield `HeadlessSetupTests`' helper makes after its dispatch, which ties the rule to this repository's own helper
rather than to a planted one. Each was run alone and killed by the build with its own rule's id. `BNCQ1019` reads a
compilation that can name `System.Reactive`, as `BNCQ1005` to `BNCQ1007` do, and no project here can, so it has no
kill; the comment above the kills says so, and that `BNCQ1018` is off.

**XamlQuality's rules read what they read, and its one new rule runs nowhere here.** The probe of open item 63 read
every rule the package exports, each constructed by default, over `src`, the library's markup, the demo's and
AgentBaseline's, and over `src` and the library's markup again with the model, the UI assembly and AvaloniaEdit's
handed in, at `2026.4.1216` and at `2026.4.1224` over one commit. All 126 readings both pins take are word for word the
same. The new rule, `BNXQ1022`, *no dictionary's entry is a `DynamicResource`*, inspects the library's 1,059 entries and
finds nothing; no gate constructs it, so at its default it runs nowhere, as `BNXQ1013` to `BNXQ1020` do. Its theme
audit now names a theme dictionary the XAML compiler drops, and composites an opacity outside 0 to 1 as Avalonia
wraps it: `ReferenceAuditTests`, `TemplatePartReferenceTests` and `ThemeResolutionTests` pass at the new pin, so
`docs/theme-audit.md`, the compat dictionaries and `docs/template-parts.md` read the same.

## A save's guard compares the file's bytes

Open item 69, Brian's choice of 2026-12-26 through `/choices`. `SideBySideDiffView.Save` refuses to write when the
file moved since the side read it or last saved it, and it judged that by the file's write time and length alone. The
Templates session measured on Windows 11, .NET `11.0.1`, that writes through a `MemoryMappedFile` reach other readers
at once while `File.GetLastWriteTimeUtc` does not move, and QuailTail that on Linux only the first such write moves it.
A tool that restores write times does the same. A change of the same length was then overwritten without a word.

**The stamp is now the write time, the length and a SHA-256 of the bytes**, taken where it was before: as a side's
source is assigned and after each save. The guard refuses when any of the three moved. The hash is read with
`FileShare.ReadWrite | FileShare.Delete`, so a file another process holds open for writing is still read; where the
bytes cannot be read at either end, the write time and the length decide as they did, so a side that could save before
can save now. A write that moves the write time and leaves the bytes as they were still refuses the save, as it did:
the guard says the file moved, and a file touched is one that moved.

**The test makes the write portably**: it writes as many bytes and puts the write time back with
`File.SetLastWriteTimeUtc`, which is what a write through a memory map looks like on Windows, on every platform. It
asserts both premises before the save, so a platform that cannot put the time back fails there rather than passing on
the time alone. Against the old guard it failed, the save answering `Saved` over the other write.

**The stamp still comes from the file rather than from the bytes the source read.** `PaneSource.FromFile` reads the
file and the stamp is taken from the path as the source is assigned, so a write between the two is not seen. Closing it
would have the public `PaneSource` carry a hash of what it read, which is a change to the model's surface of its own.

## CI packs on every push, and `pack` is required once `main` has reported it

Plan 00042, decisions 1 and 2, the second Brian's choice of 2026-12-30. Until now only the release packed, so a
mistake in what the solution packs was found with the tag already pushed, when a version nuget.org takes cannot be
withdrawn. Templates' `bbpkg` and Inspections each pack on every push, and so does CI here now: a job, `pack`, fetches
the reference sources, fills the local feed, packs `DiffView.slnx` in Release at `0.0.0-ci` and runs
`scripts/assert-packages.cs` over what it packed, the release's own check. Measured on the Windows box before the
plan: 17 s to pack and 3 s to assert, beside the job's restore and its cold build.

**`pack` is not a required check in the change that adds it.** Required there, that change's own pull request would
wait on a check no run of `main` had reported. A second change adds it to `repository.json`'s `requiredChecks` once it
is green on `main`, and `repo-conventions apply` runs from that change's branch, as `.github/AGENTS.md` asks of a
renamed or added required check.

## The release builds under one stamp

Plan 00042, decision 3, which AutoVersioning's README asks of any build whose version must be uniform. Each project
otherwise takes the time as MSBuild evaluates it, and AutoVersioning measured the assemblies of one build a minute
apart. The release's build is now given `-p:BuildTimestamp=$(date +%Y%m%d%H%M%S)` beside its `/p:Version=`, in the
form the README gives, and the pack and both test steps after it are `--no-build`, so they carry the build's stamp.
The stamp is the building machine's local time, as the generator expects and records with its zone, so it is not
given as UTC. Measured here: `-p:BuildTimestamp=20261230080700` built `2026.4.1230.807` as the file version, the
public version staying `2026.4.1230`. `FamilyConventionTests` holds the release to one build, given the stamp, and to
no step after it that builds again.

## The assembly gates refuse a scan that skipped part of its subject

Plan 00042, decision 4, which AssemblyQuality's *Trusting a clean result* asks of a consumer. `BNAQ1001`, `BNAQ1002`
and `BNAQ1004` each name in `Skipped` a type whose members would not load, or a reference that would not, and report
clean over the rest. Each of the four gates over the model and the UI assembly now asserts `Skipped` empty, with the
entries in its message, ahead of its findings.

**Proven with Inspections' own `Orphan` fixture, planted in DiffView's tree.** `scripts/mutate-gates.cs` writes a
project, `src/MutationOrphan`, that the model, or the UI assembly, references with `Private="false"` and
`PrivateAssets="all"`, so it is compiled against and neither copied beside the assembly nor passed on to the tests,
and a signature naming its type. Planted in the model by hand first: `MutationOrphan.dll` was built, and absent from
the model's output and from the tests'; `BNAQ1001` could not read the probe's members, `BNAQ1002` could not read them
or load the reference, `BNAQ1004` could not load the reference, and each of the three gates failed first at its
`Skipped` guard. Planted in the UI assembly, `BNAQ1004`'s guard over that assembly failed first. The harness's
`Revert` also removes the orphan's directory, whose build output `git clean` leaves, being ignored.

## No dictionary's entry is a `DynamicResource`

Plan 00042, decision 5, Brian's choice of 2026-12-30. `<DynamicResource x:Key="B" ResourceKey="T"/>` builds, and a
`{DynamicResource B}` that takes it throws `InvalidCastException`, where a `{StaticResource B}` is drawn in `T`'s
colour: XamlQuality measured it on Avalonia `12.1.3`. `BNXQ1022` runs as a gate in `SilentFailureTests` over `src`'s
markup. It reads 1,059 entries that name another key, 1,019 in the Fluent compat dictionary and 40 in the Simple one,
every one a `<StaticResource>` as `theme-audit compat` writes them, and finds nothing. Its floor is 200, not the
population: the tool rewrites those dictionaries with each theme release, and what the floor guards is a scan with
nothing to read. It is over the Simple dictionary's 40, so a scan that stopped reading the Fluent one trips it too.

## The palette is the one place a colour is made

Plan 00042, decision 6, Brian's choice of 2026-12-30, all three confinements. `AGENTS.md` §4 says the tokens are read
by `DiffBrushes.Resolve`, and nothing held the code to it. AssemblyQuality's `BNAQ1010` reads every method body of the
library and the demo, the compiled markup among them, and `ConfinementTests` hands it:

| Confinement | Allowed in |
|---|---|
| Constructing `SolidColorBrush` and `ImmutableSolidColorBrush`; `Color.Parse`, `FromArgb`, `FromRgb` and `FromUInt32`; any member of `Colors` | `DiffBrushes`; the markup of `DiffView.Tokens.axaml`, `DiffView.Tokens.ColorBlind.axaml`, `FluentKeys.Semi.axaml` and `SimpleKeys.Semi.axaml` |
| Any member of `Brushes` | `DiffBrushes`, and the presenter's constructor, which makes the selection and the caret transparent |
| `TryFindResource`, `FindResource`, and `IResourceNode.TryGetResource` on any type that has it | `DiffBrushes.Resolve`, and the presenter's constructor, which finds its text area's theme |
| Constructing a `Window` or a type derived from one | nowhere, but a type the two assemblies declare |

The reading, over 4,611 bodies with nothing skipped, found what each row allows and nothing else: 29 parses in
`DiffBrushes`' static constructor, the brushes and colours of the four markup files and of `DiffBrushes`, the two
lookups by name, the presenter's two transparent brushes, and the demo's `MainWindow` constructor chaining to
`Window`'s, which the rule lists as a chain and never reports. The demo constructing that `MainWindow` is a type the
scan declares, which the confinement leaves out. `Color.FromArgb`, `Color.FromRgb`, `FindResource` and
`TryGetResource` are used nowhere yet: forward cover, whose names the reading resolves, or would name in `Skipped`.

**One reading, in a class of its own.** `Analyze` is `Read` with the uses that are not allowed made findings, so the
gate reads once and takes its findings from that reading: 10.4 s here, which every mutation of the class pays, and
which in `AssemblyQualityTests` every mutation of that class would have paid. Its guards come in an order that lets
each be the first to fail: the subject, the library and the demo exactly; a floor of 1,000 bodies, which a rule
handed no confinement reads none of; `Skipped`; a positive control for each confinement something uses today, an
allowed use in the assembly that makes it; and the findings. Fifteen mutations prove them: the demo left out, no
confinement, a member misspelt, each of the eight controls' confinements taken away, and a colour, a brush, a lookup
and a window planted in the library. The planted lookup is suppressed for `BNCQ3003`, as the two allowed ones are,
which would otherwise refuse it at the build. The test was first named `Colours_…`, and every one of the fifteen came
back `wrong-killer` naming nobody, though each had tripped the guard it was aimed at first: `mutate-gates` reads a
failing gate test by its first word, `Every`, `The`, `A` or `No`, as `BNAQ1005`'s gate had already found. It is
`No_colour_brush_lookup_or_window_is_made_outside_where_it_is_confined`, and all fifteen were killed as declared.

**The rule's rows went to `src/AGENTS.md`, beside `BNXQ1012`'s and `BNXQ1021`'s**, where the rules over the code
under `src` are kept; the plan named only `.github/AGENTS.md` and `tests/AGENTS.md`, which hold the rest of its rows.
AgentBaseline is not read: this project does not reference its assembly, and its one window is its own.

## The `theme-audit` tool is pinned beside the library the tests read

Plan 00042, decision 7, Brian's choice of 2026-12-30. Installed `--global`, the tool a contributor ran was whatever
they had installed last, while `ReferenceAuditTests` reads the library at `Directory.Packages.props`' pin, and a
release of it has moved the report's digests before: `2026.4.1216` moved three. The tool is now a local one, pinned
at XamlQuality's version with `rollForward` false, and the README, `theme-audit.json` and the tests' messages say
`dotnet tool restore`, then `dotnet theme-audit …`. `FamilyConventionTests` fails while the two versions differ.
Measured at the pin: `report --check` and `compat --check` found both up to date.

**The manifest is the root's `dotnet-tools.json`, not `.config/dotnet-tools.json` as the plan said.** The `.NET` SDK
finds either; `repo-conventions` holds every top-level directory git tracks to an `AGENTS.md` and a `CLAUDE.md` of its
own, which a folder holding one file would have needed for nothing.

## `BNCQ1002` names DiffPlex

Plan 00042, decision 8, Brian's choice of 2026-12-30. The root `.editorconfig` sets
`bennewitz_ninja_codequality.BNCQ1002.namespaces = System.Text.Json.Nodes, Newtonsoft.Json.Linq, DiffPlex`. The list
replaces the rule's defaults, so it names them as well. The build now refuses a DiffPlex type on a public surface, as
`BNAQ1002` refuses it in the gate over the compiled model. The gate's DiffPlex control takes a suppression with its
reason, as its stock control already had; it is the only public signature outside the model naming DiffPlex, and the
solution builds with warnings as errors. The mutation that leaked a DiffPlex type became a build kill naming
`BNCQ1002`, and the same leak behind a suppression is the gate's kill, as `BNCQ1001`'s and `BNCQ1004`'s are; this
answers what had kept the option off, that the gate's mutation would become a build kill.

## A macOS job GitHub found no machine for runs again once

Plan 00042, decision 9, Brian's choice of 2026-12-30: Inspections' `rerun-dropped-macos.yml`, watching the workflow
`CI` and the job `Build & Test (macos-latest)`. GitHub sometimes finds a macOS job no machine and cancels it after
fifteen minutes with no step run, and CI then fails with nothing wrong, as PR #77's did. The workflow acts on a first
attempt alone, and runs the failed jobs again only when the one job that did not succeed or skip is that job,
cancelled, with no step. It runs from `main`'s copy only, so nothing exercises it before it merges, and
`FamilyConventionTests` holds both names to ones `ci.yml` gives, a rename otherwise leaving it never running and
saying nothing.

**Its decision read against twelve real failed runs here first**, through `gh api` and the workflow's own `jq`, read
only: it answered true for the eight whose macOS job was cancelled having run no step, and false for the four that
failed for a reason of their own, two in which every job failed with steps run and two in which the Culture Leg
failed.

## The apps' start and exit lines wait for the logging plan

Plan 00042, decision 11, Brian's choice of 2026-12-30: *"I want to address that plan near term and revisit 'no exit
line on SIGTERM' in that plan, I would prefer to log on SIGTERM if possible."* Templates' *Log lines* has the shared
entry point write `[App.Start]` and `[App.Exit]` and an app write neither. The demo and AgentBaseline write both by
hand, with `app=` unquoted, the build's stamp for the version, and no line on SIGTERM; AppServices `2026.4.1210`'s
`AppMain.RunDesktop` writes `[App.Exit] signal=SIGTERM`, so what Brian prefers is possible. The move belongs with the
logging move plan 00032 parked, and is open item 72.

## A build leaves the native libraries' debug symbols in the NuGet cache, but for Skia's in a Debug build of the demo

**Drift from plan 00042, which names no such change, taken into its pull request by Brian on 2026-12-30:** "you can
put it into the existing PR", and then the switch, to keep SkiaSharp's in a Debug build of the demo, for that build's
own platform only, and none in the tests or in Release. The plan stays as approved; this entry and item 71 are its
record.

Every build copied SkiaSharp's and HarfBuzzSharp's native `.pdb` files, for `win-x64`, `win-x86` and `win-arm64`, into
every project that can reach Avalonia, and named them in that project's `.deps.json`. Nothing reads them in an output
but a debugger stepping into a native library, and they stay in the NuGet cache whatever a build copies. Templates
measured 6.0 GB of them in `C:\c\cl\DiffView` and its worktrees, and 1.3 GB in `Bennewitz.Ninja.DiffView`.

The root `Directory.Build.targets` carries Templates' text, a target after `ResolvePackageAssets` that takes the
`.pdb` files out of `NativeCopyLocalItems` and `RuntimeTargetsCopyLocalItems`, the lists both the copy and the
`.deps.json` are made from, but for those of each library `KeepNativeSymbols` names, for the platform the SDK runs on
or a publish is for. The demo's project names SkiaSharp in Debug. **That text is
JanusMael/Bennewitz.Ninja.Templates#166's**, the first version, #165, having had no switch. It was taken from #166's
branch at `e7e5a72` while it was open, Templates told that DiffView carried it, and it merged unchanged as
`b2c8b5e` the same day, the template's file on `main` the same blob as at `e7e5a72`. One sentence is changed, the one
naming what holds it, which here is `FamilyConventionTests` and not Templates' `verify-release`.

Measured over a clean Debug build of this worktree on the Windows box, SDK `11.0.101`, Avalonia `12.1.3`:

| | Before | Templates' first version, #165 | With the switch, #166 |
|---|---|---|---|
| The seven projects' `bin` folders | 2347.9 MB | 1133.6 MB | 1213.8 MB |
| Native `.pdb` files among them | 24, 1214.3 MB | none | 1, the demo's `runtimes/win-x64/native/libSkiaSharp.pdb`, 80.1 MB |
| `.deps.json` files naming a `.pdb` | 6 | none | 2, the demo's own and the copy of it beside the tests that reference the demo |
| Each of the four outputs that reach Avalonia | about 580 MB | about 277 MB | about 280 MB, and the demo's 357.3 MB |
| Native libraries in each of those | 49 | 49 | 49 |
| The demo's `win-x64` self-contained Release publish, untrimmed | 223.7 MB, 2 `.pdb` | 123.6 MB, none | 123.6 MB, none |
| The demo's `win-x64` self-contained Debug publish | | | 204.1 MB, `libSkiaSharp.pdb` alone |
| The trim check's `linux-x64` publish | 54.2 MB, no `IL` warning | 54.2 MB, no `IL` warning | 54.2 MB, no `IL` warning |

The `linux-x64` publish carried no `.pdb` before: only the Windows packages carry one. A trimmed `win-x64` publish of
the demo fails on `IL2026` in the runtime's own `ComActivator`, before the change as after it, so the Windows Release
publish was measured untrimmed; CI trims for `linux-x64` alone. The copy of the demo's `.deps.json` beside the tests
is what a reference to an app always puts there: it names the `.pdb` that only the demo's own output holds, and nothing
runs the demo from the tests' output.

**An incremental build removes a copy it no longer makes**, so a desk that built before the change has the symbols
gone after its next build and needs no clean one: measured, a Debug build of the demo kept
`runtimes/win-x64/native/libSkiaSharp.pdb`, and the next, with `-p:KeepNativeSymbols=`, left none.

**Both apps started**, launched once each on Brian's word: the demo and AgentBaseline each opened its window and wrote
`[App.Start]` and `[App.Window]`, with no error in either log, from a Debug build of the first version, #165's. The
switch gives the demo's output back one of the files it held before any of this, so neither was launched again.

**Two guards, each asking the build rather than a directory.**
`FamilyConventionTests.The_native_libraries_debug_symbols_stay_in_the_nuget_cache` reads the test assembly's own
`.deps.json`, which a build writes from the lists it copies from, and finds no `.pdb` in it.
`FamilyConventionTests.A_debug_build_of_the_demo_keeps_skias_symbols_for_its_own_platform_and_a_release_build_none`
asks MSBuild what a Debug and a Release build of the demo would copy, as `verify-release` does, with the SDK said to
run on `win-x64`: only the Windows packages carry a `.pdb`, so on Linux and macOS a Debug build keeps nothing whatever
the switch says, and the question has to be put as Windows'. Each must find `libSkiaSharp`'s native assets before it
may find no symbols among them, since a reading of nothing finds no symbols too.

**Their blind spot is declared, not hidden.** Both ask of builds with no runtime identifier, whose natives come through
`RuntimeTargetsCopyLocalItems` alone, so the target's `NativeCopyLocalItems` line acts only in a build for one
runtime, as a publish is. The `family-conventions` set declares that line's removal green, and says why. The line was
measured instead: a `win-x64` publish of the demo without it kept both native `.pdb` files, 100.1 MB, in Release and in Debug
alike, and with it none in Release and Skia's alone in Debug.

## The root's rules move beside their code, and keep their reasons

Plan 00041, Templates' plans/00017 step 6 for DiffView, approved 2026-12-30. The root `AGENTS.md` held every rule and
lesson of the repository, 188 KB of it, against the family's 40 KB for a file a session loads. Its rules went to the
narrowest folder holding the code each names, nine folder files below the top level joining the nine beside them; what
a session needs before it runs or drives anything stayed, with every numbered heading and a line under it saying
where its rules went; the lessons no rule rests on went to `docs/lessons.md`, and this machine's driving facts to
`docs/ui-automation-notes.md`. The root is 20 KB, as `scripts/repo-conventions.cs` counts, and the largest folder file,
`src/DiffView.Avalonia/AGENTS.md`, 38.

**A rule keeps its reason** (the plan's decision 3). A sentence a rule rests on, what AvaloniaEdit or Avalonia does
among them, moved with its rule word for word; what left as a lesson is a sentence no rule here rests on: how
something was found, a measurement, a trap of a tool. The facts that are Avalonia's or AvaloniaEdit's, and two .NET
traps, went to Inspections through Templates' session on 2026-12-30 and stay in their rows until their entries land:
open item 73.

**The proof is a tool, `scripts/moved-text`** (decision 17). It reads the old root from a git ref and the new files
from the tree, names each sentence and table cell no new file holds, and each moved sentence holding a pointing word
whose neighbour went elsewhere, and writes the ledger, `docs/ledgers/00041.md`, from the declarations beside it. Over
the root it found 734 pieces, of which 37 are declared, as re-aimed words, as replaced or as kept, and 14 pointers
moved away from what they pointed at, each declared. It was offered to Templates the same day.

**Where it did not go as the plan reads:**

- ⚠ **A pointer whose target was not its neighbour is not one `moved-text` sees.** A read of every pointing word
  in the old root found seven it had not flagged, *the bullet below* meaning a bullet a section further on among
  them, and each was re-aimed at what it meant and declared, so the ledger holds them. And five sentences, in three files, said root §8
  sends Avalonia lessons to Inspections, which the plan's decision 10 replaced with *Lessons go to Templates*: they say
  now that the lessons are in Inspections' documents. A move of instruction text still needs its pointing words read.
- **`moved-text` is blind to four more faults, which Templates' session measured** on a trial split of
  Inspections' gotchas, 143 entries in 29 files, one fault planted at a time: a sentence or cell that stood in two
  places and is lost from one, a code block that loses its indentation, a passage copied, torn from its entry or put
  in another order, and a heading made plain text. The tool's header lists them beside the pointer limit. The first
  is the one that touches *lost nothing*, so that session counted every piece of the old root across every Markdown
  file the move changed, before and after: nothing was lost, the pieces that stand nowhere now are all declared, and
  the two that stand in fewer places are the release and metadata rows the declarations name as already held.
  Templates leaves the tool here: its plans/00017 gives this proof to the `lessons` skill's script in bb-skills.
- **§1's three release rows were not moved**: `.github/AGENTS.md` and `src/AGENTS.md` already held each, and the
  declarations say which row. §9's preface, a note on how that section came to be written, is replaced by the line
  under its heading.
- **`DocumentationCitationTests`' two floors stand at 4 and 6**: what the move left is nine folder files below the
  top level and thirteen bare `§N` in folder files, sixteen before the five §8 sentences were re-aimed.
  `Mutations/documentation-citations.json` has a fourth mutation the plan does not name, looking for the tests in the
  top folder of `tests/` alone: the harness holds both of the class's tests to account, and without it the evidence
  test was killed by none.
- **`MutateBehaviourTests` still names `src/DiffView.Avalonia/DiffBuildController.cs`**, which step 1 moved to
  `Composite/`: the two strings are the git status recorded in `fixtures/mutations/status-after-clean.txt` and
  `status-after-stray.txt`, data the harness's reader is tested against, not a path to the live file.
- **Item 54 went with it**, as Brian chose on 2026-12-21: QuailTail's two Linux readings and its off-screen display
  stand beside §9's Linux readings in `docs/ui-automation-notes.md`, a commit of its own after step 4.
- **Decision 5 held as the plan has it, and Brian confirmed it on 2026-12-31**, through `/choices`, choosing "Same as
  the six": the two .NET traps went to Inspections' `docs/exception-resilience.md` and, now that both entries are
  published, wait in open item 73 for the same change that points decision 4's rows at their entries. Nothing of the
  decision drifted. What did is the second trap's wording: a plain `is` of a type a property shadows compiles, and
  only some patterns fail, which is open item 74's.
- **The ledger names `main`'s commit, not this branch's step 3**: `docs/ledgers/00041.md` was written from
  `git:66d6d59:AGENTS.md`, the commit PR #79 left on `main`, where the root's blob is the one step 3 had, since no
  step before the move touched the root and neither did PR #79. A rebase merge rewrites every commit of a branch, so
  a ledger naming one of them would name nothing once it landed.
- **The heavy proofs ran once each over the steps that owe them**: the full gate run over step 1's commit, and
  `mutate-behaviour --owed origin/main` over the tree as step 4 left it, which owes steps 1 and 2's sets with step
  4's. After the rebase onto PR #79 both ran again over the rebased tree, and every gate mutation, guard and owed
  set came out as declared, three of the sets once they had run alone: under the box's load their clean baselines
  went red, and a red baseline mutates nothing, so it gives no result rather than a wrong one.

## Three rows said what Templates measured otherwise

Open item 74, Brian's choice of 2026-12-31: each claim was measured here before a word changed, on the Windows box,
SDK `11.0.101`, Avalonia `12.1.3` and AvaloniaEdit `12.0.0`, headless, and then each row was corrected with the
comments that lean on it. Each agrees with what Templates' session measured; the two further forms that fail and the
declarations that compile are this repository's additions. No code changed, and no test or mutation leaned on them.

- **A capture draws only what was invalidated.** A control whose brush changed with nothing invalidating it kept its
  old colour through two captures and was not rendered again; after `InvalidateVisual()` the next capture drew the
  new colour, rendering it a second time. The selection arrow's clearing test passes for another reason:
  `AbstractMargin.OnTextViewVisualLinesChanged` invalidates the margin, and `DiffMargin` does not override it;
  clearing a selection left the text view's lines invalid, and the next layout raised one `VisualLinesChanged`.
  With the number margin's own `InvalidateVisual()` taken out of `OnSelectionChanged`, every test of
  `CopySelectionTests` stayed green. So the notice is still what a margin's test asserts, because a frame cannot
  tell it from the margin's other invalidation, and the rule no longer speaks for a decorator nothing else
  invalidates.
- **The property shadows the type only where a pattern is the name alone.** Inside an instance member of
  `DiffPanePresenter`, `is ChangeMarkerMargin`, `is ChangeMarkerMargin m`, `is ChangeMarkerMargin { }`,
  `is ChangeMarkerMargin { IsVisible: true }`, `ChangeMarkerMargin m =>`, `case ChangeMarkerMargin m:` and both
  forms tried of `global::Bennewitz.Ninja.DiffView.ChangeMarkerMargin` compile; `is not ChangeMarkerMargin`,
  `ChangeMarkerMargin or …`, `ChangeMarkerMargin and …`, `is (ChangeMarkerMargin)`, `ChangeMarkerMargin =>` and
  `case ChangeMarkerMargin:` fail as CS0150. In a static member the same six fail as CS0120, the property needing an
  instance. The pane still matches its margins by identity, for the reasons its row gives.
- **One call publishes the extent after a collapse.** Ten lines collapsed in a plain editor of two hundred, the line
  18.904 high: `DocumentHeight` fell by 189.044 at once. With nothing after the collapse, `ExtentHeight` stayed
  through a layout pass; a `Redraw()` alone, an `InvalidateMeasure()` alone, or both, each moved it by 189.044 at the
  next layout and not before. `TextView.Redraw` is `VerifyAccess`, `ClearVisualLines` and `InvalidateMeasure` in
  the source the reference kit fetches for `12.0.0`. `FoldingTests` stayed green with either of
  `SetCollapsedLines`' two calls taken out, and `FoldingSpikeTests` with `Settle`'s `InvalidateMeasure()` taken
  out. Both calls stay, the second asking again for what the first asked.

## A test window opens no tooltip

Open item 77, on Brian's choice of 2026-12-31, through `/choices`, that the flake be mended in a session of its own once
plan 00041 had merged. `InteractionLogTests.The_find_bars_acts_are_written_and_its_query_only_as_its_length` went red
twice in plan 00041's proofs, each time while `mutate-behaviour --owed origin/main --parallel 4` had four worktrees
building and testing at once: in the baseline of `interaction-log.json`, over the clean tree, finding its lines in
another order at index 6. The set alone passed.

**Reproduced before anything changed.** Three loops of the one test, beside a burner spinning 48 threads, everything
at below-normal priority on a box other sessions' builds already held at normal: the first run of each loop failed,
`Collections differ at index 6`, `[Diff.Command] command=FindNext source=keyboard` where `source=button` was
expected. The click on the bar's Next button never arrived, and the F3 after it wrote its line in that place. Three
runs without the burner passed.

**The mechanism is a real clock's, and Avalonia's.** Every clock of the library's is the test's to advance, and
Avalonia's own timers are not: `Dispatcher.ExecuteJob` promotes every `DispatcherTimer` that has come due after each
job it runs, so a test's own `RunJobs()` fires one once enough wall time has passed. A tooltip is such a timer.
After the test clicks the Match case toggle the pointer rests on it, and the toggle's repaint under that pointer has
`TopLevel` call `ToolTipService.Update`, which arms the toggle's `ToolTip.ShowDelay`, 400 ms. On a quick box the test
has clicked Next long before; on a slow one a `RunJobs()` in between opens the tip. The headless platform draws popups
in the window's overlay, its `OverlayPopups` being true by default, and a tip is placed 20 px below the pointer, so
the tip lay over the window where the bar's wrapped second line has Next. A press there hits the tip and not the
button, and `ToolTipService` closes a tip on any press, so nothing is left on the next frame to show why.

**Proven by making it happen.** A probe, never committed, made the test's steps with a pause on the real clock 100 ms
past the show delay after the Match case click, standing for a slow box. With the service on it failed as the loaded
runs had: the tip open at (250, 60), 102 × 37, Next's centre at (340, 69.5) inside it, and a press there hitting the
tip's `Border`. With `ToolTip.ServiceEnabled` false on the window it passed, the press hitting Next's `AccessText`.

**So both headless test applications turn the service off in every window**, through `HeadlessToolTips.Off()`, a
style on `Window` setting the inherited `ToolTip.ServiceEnabled` false, which reaches every control in the window and
its overlay. It is the application's, not a host's, because every button and input control the repository writes in
markup carries a tip, so every click any test makes was open to the same loss; a test that opens its own window, or
the demo's, gets it without a word. Nothing of the library changes: a tip over a control is what a person meets too,
and a person moves the pointer. No test opens a tip; each that asks about one reads `ToolTip.GetTip`, which the
service being off leaves alone. The unified view's twin,
`InteractionLogTests.The_unified_views_find_bar_writes_its_acts_as_the_side_by_side_views_does`, makes the same clicks
on the same bar and was open to the same loss, which no run had yet shown; it is mended by the same change, read and
not measured.

**The guard needs no sleep and no load.**
`HeadlessSetupTests.A_pointer_resting_on_a_control_opens_no_tooltip_in_a_test_window` gives a button's tip a show
delay of zero, which stands for a rest longer than any delay, rests the pointer on it, and asserts the tip did not
open, the pointer being over the button its positive control. The file is linked into both test projects, so it asks
each of its own application. `headless-setup.json` proves it with two mutations, the call taken out of
`HeadlessTestApp` and the setter's value turned to `true`. The proofs are open item 77's.

## CodeQuality and XamlQuality move to 2026.4.1230

Open item 75, Brian's choice of 2026-12-31 through `/choices`: both packages move to the release the Inspections
session announced, and the `theme-audit` tool with them, which `FamilyConventionTests` holds to XamlQuality's version.
Every rule stays at its package default and `BNCQ1018` stays off.

**CodeQuality adds five rules, and none reports anything here.** `BNCQ1020`, a `?.` ahead of `Should()`, which
passes a test whatever it asserts when the subject is null; `BNCQ3009`, a panel that implements `ILogicalScrollable`
and, from its own `OnPointerWheelChanged` or a handler on itself, writes its own state and leaves the turn unhandled;
`BNCQ3010`, a window that saves its `Position` and a size as it closes with no read of `WindowState` or `Screen`;
`BNCQ3011`, an async body handed to `HeadlessUnitTestSession.Dispatch`, which binds the `Task<Task>` overload whose
outer task ends at the body's first await; and `BNCQ3012`, a hand-written `InitializeComponent` that loads a view's
markup and leaves its named controls' fields null. At the new pin the solution rebuilds with nothing reused, and
each of the fifteen scripts builds, with no diagnostic. `BNCQ1020` and `BNCQ3011` find tests that pass whatever they
assert, and neither turned one red.

**A build kill for each new rule that can fire here.** `scripts/mutate-gates.cs` plants, where the rule reads:
`BNCQ3009` in the UI assembly, a subclass of AvaloniaEdit's `TextView`, which implements `ILogicalScrollable`, that
notes the wheel in a field of its own and hands the turn on unhandled; `BNCQ3010` in the UI assembly, a window that
keeps its position and client size as it closes, the rule being inert in a project that references a test framework;
`BNCQ3011` in the test project, the only one that references `Avalonia.Headless`; and `BNCQ3012` in the demo's
window, the method older templates wrote, because the rule reads a view whose markup names its controls and neither
shipped assembly has one, the library's markup being control themes and dictionaries. Each was run alone and killed by the build with its own
rule's id; `BNCQ3009` sees the interface through AvaloniaEdit's base type, so no panel had to implement it. `BNCQ1020` reads an
assertion of FluentAssertions or AwesomeAssertions, and no project here references either, so it has no kill; the
comment above the kills says so.

**XamlQuality's rules read what they read, and its one new rule is a gate.** The probe of open items 63 and 68 read
every rule the package exports, each constructed by default, over six scans of one commit, at `2026.4.1224` and at
`2026.4.1230`. All 132 readings both pins take are word for word the same. The new rule, `BNXQ1023`, reports a
tooltip placed `Top` or `Bottom`, or at an edge-aligned variant of either, with no `ToolTip.VerticalOffset`: Avalonia's
default of 20 is made for a tip at the pointer and moves one placed so by 20 pixels over its control. It inspects
nothing in any of the six scans, no tooltip in the repository's markup being placed at all.

**`BNXQ1023` runs as a gate anyway, with a positive control**, as Brian chose. `TooltipCoverageTests` runs it over
`src`: a floor of the scan's fifteen markup files first, because a count of none is what a scan that reads nothing
gives; then `Skipped`, where the rule names a placement markup does not evaluate and one whose offset a style
elsewhere in the scan may give; then the findings; then the count, pinned at none. A second test hands the rule
markup of its own, written to a temporary folder: one tooltip placed `Top` with no offset, one `Bottom` with an offset
of 0 and one to the right. The rule inspects all three, every placement it can decide and not only the two it
judges, and finds the first at its line; the pinned count is therefore of every placed tooltip, and the gate's
message says so. Six mutations make each guard the first to fail, three of them on the find bar's next button, whose
template is where the library's input controls are written: placed by a `DynamicResource`, placed `Top`, and placed
`Top` with an offset of 0, which only the pinned count sees. Each was run alone and tripped the guard it was written
for first.

**The theme audit reads the same.** `ReferenceAuditTests`, `TemplatePartReferenceTests` and `ThemeResolutionTests`
pass at the new pin, so `docs/theme-audit.md`, the compat dictionaries and `docs/template-parts.md` stand.
