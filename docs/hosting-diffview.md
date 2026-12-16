# Hosting DiffView

Text diff controls for Avalonia 12, built on AvaloniaEdit: an editable side-by-side view, a unified
view, and a read-only side-by-side viewer. Row-aligned panes, line and word-level highlighting,
change navigation, a minimap, find across either or both panes, syntax highlighting, and optional
in-pane editing.

This document is for someone putting the control into their own application. It is not an API
reference — every public member carries XML documentation, and your IDE will show it. It is the path
through that surface, plus the handful of things you must do rather than may call.

## Three names, and they are all different

The single most common way to lose an afternoon here. The package you install, the assembly you
reference and the namespace you import are three different strings:

| | Side-by-side | Model |
|---|---|---|
| **Package** | `Bennewitz.Ninja.DiffView.Avalonia` | `Bennewitz.Ninja.DiffView.Core` |
| **Assembly** | `DiffView.Avalonia` | `DiffView.Core` |
| **Namespace** | `Bennewitz.Ninja.DiffView` | `Bennewitz.Ninja.DiffView.Core` |

The control package depends on the model package, so installing the first is enough. There is no
type named `DiffView` — the controls are `SideBySideDiffView`, `InlineDiffView` and `DiffViewer` —
and the namespace carries no `Avalonia` segment, because a segment of that name shadows the
framework's own root from inside the assembly.

There is also **no XAML namespace definition**, so there is no `https://` URI to import. You write
the CLR form, exactly as the quickstart does.

## Install

```bash
dotnet add package Bennewitz.Ninja.DiffView.Avalonia
```

## Quickstart

Two files. This is the whole thing.

```xml
<Window xmlns="https://github.com/avaloniaui"
        xmlns:dv="using:Bennewitz.Ninja.DiffView"
        Width="900" Height="600">
  <dv:SideBySideDiffView />
</Window>
```

Add your own `x:Class` and the usual `xmlns:x` when you wire it to code-behind; the markup above is
kept free of both so that it can be loaded and driven as it stands, which is how it is tested.

Give it two sources and it builds:

```csharp
view.LeftSource = new PaneSource(File.ReadAllText(leftPath)) { Title = "before.cs" };
view.RightSource = new PaneSource(File.ReadAllText(rightPath)) { Title = "after.cs" };
```

`PaneSource` converts implicitly from `string`, so a bare string works too. Prefer
`PaneSource.FromBytes` when you are reading files: it decodes by byte-order mark, then strict UTF-8,
then Latin-1, and reports what it did through `PaneSource.Latin1Fallback` — and it detects binary
content on the bytes before decoding, reporting it through `PaneSource.IsBinary`. `PaneSource.Title`
is what the header shows; `PaneSource.Path` is what the syntax grammar is chosen from.

Assigning either source starts a build on a background thread. The control moves through
`DiffViewState.Building` to `DiffViewState.Ready`, and you can watch `SideBySideDiffView.State` or
handle `SideBySideDiffView.BuildCompleted`.

You may assign a source, or set an option, from a handler of any of the view's own property changes.
The last one you assign wins. The view finishes what it was saying first, so until your handler
returns, the side's document is still the one before, and an edit you make to it is lost with it. A
build your handler has answered with another raises neither `SideBySideDiffView.BuildCompleted` nor
`SideBySideDiffView.BuildFailed`; the one you asked for does. `SideBySideDiffView.BuildCompleted` comes
after all of that, so it is the simplest place to start the next build from.

## Theming: the one step you cannot skip

**Merge the theme, or you get a blank control.** The templates resolve nothing without it, and a
missing include raises no exception:

```xml
<Application.Styles>
  <StyleInclude Source="avares://DiffView.Avalonia/Themes/DiffView.axaml" />
</Application.Styles>
```

That URI is also available as `DiffViewResources.ThemeUri` if you would rather merge it in code. It
defines every token the controls use, for every theme variant, and never references a host theme's
own keys.

Three more, all optional:

| | |
|---|---|
| `DiffViewResources.TokensUri` | The colour palette alone, without the control styles — for a host that wants DiffView's colours under its own templates |
| `DiffViewResources.ColorBlindTokensUri` | Blue / vermillion / purple for inserted / deleted / modified. Merge **after** the theme to replace the default palette |
| `DiffViewResources.MonospaceFontFamilyKey` | Define this key in your own resources to override the panes' font |

### Semi is the intended base theme

The controls are developed and tested against Semi.Avalonia. They work under Fluent and Simple, but
AvaloniaEdit's search panel is templated for Fluent and resolves nothing under Semi — so if you run
Semi **and** host other Fluent-templated controls, merge `DiffViewResources.FluentCompatUri` after
the theme. `DiffViewResources.SimpleCompatUri` is its sibling. Neither is needed for DiffView's own
controls; the symptom they cure is a control that renders invisible rather than throwing.

## Three controls, and which to reach for

| Control | Panes | Edits | Find | Context menus and key bindings |
|---|---|---|---|---|
| `SideBySideDiffView` | Two, row-aligned | Either side, once switched on | Yes | Yes |
| `InlineDiffView` | One, unified | Never | Yes | Yes, with fewer verbs |
| `DiffViewer` | Two, row-aligned | Never | **No** | **None** |

**`SideBySideDiffView` is the editor, and both of its sides start read-only** — editing is a flip,
below. Read-only, it is still the control with the verbs: its context menus show the copy, save and
revert entries greyed rather than absent, its find bar opens on Ctrl+F, and its key bindings are
live.

**`InlineDiffView`** is the same model rendered into one pane instead of two, in `diff -u` order. It
takes the same sources — `InlineDiffView.LeftSource` and `InlineDiffView.RightSource` — and most of
the same display properties. Use it where horizontal space is short.

**`DiffViewer` is a control to scroll and look at.** The same two panes, gutters, overview map,
headers, banner and status strip as the editor, and none of the verbs: no find, no context menus, no
copy arrows, no save or revert, and no key bindings beyond what a text pane does with an arrow key or
Page Down. The map still jumps, a click on the connector between the panes still makes that change
the current one, folding still folds, and `DiffViewer.NextChange` and `DiffViewer.PreviousChange`
walk the changes from code. It is the editor's sibling, not its subclass, so no reference to it
reaches a verb it lacks.

⚠ **Read-only, side by side, with search, is not one of the three.** The viewer has no find, by
decision rather than by omission. If you need search over two read-only panes, host the editor and
leave both sides read-only, which is where it starts.

**How far "read-only" goes.** The guarantee is the viewer's API, and it is not the visual tree's. No
public member of `DiffViewer` hands out the editable document a pane holds. But each pane is a public
`DiffPanePresenter` in a public template, so a host that walks the visual tree to one reaches its
`DiffPanePresenter.Document`: that is the host deciding to edit, not the control letting it.

## The properties that carry the control

You will not need most of the surface. These are the ones that change what a reader sees:

| Property | What it does |
|---|---|
| `SideBySideDiffView.UnchangedContextRows` | **Three behaviours in one property.** `null` shows every row, `0` shows only differences, and `n` shows differences with `n` rows of context. Off by default |
| `SideBySideDiffView.IgnoreWhitespace`, `SideBySideDiffView.IgnoreCase` | What counts as a difference |
| `SideBySideDiffView.WordDiff` | Word-level highlighting within a changed row |
| `SideBySideDiffView.UseSyntaxHighlighting` | Grammar colouring, chosen from the source's path |
| `SideBySideDiffView.ShowMinimap`, `SideBySideDiffView.MinimapPlacement` | The overview map, on by default, and which side of the panes it docks to: the left, unless a host sets `Right` |
| `SideBySideDiffView.ShowHeaders`, `SideBySideDiffView.ShowStatusStrip`, `SideBySideDiffView.ShowBanner` | The pane headers, the status strip and the banner, each on by default. Switching one off takes what it carries with it: the headers carry the header context menu and the accent that says which pane has focus; the strip carries the transient message lane, the save outcomes and the caret position; the banner carries the only in-control way to retry a failed build or force an alignment, though `SideBySideDiffView.Retry` and `SideBySideDiffView.ForceAlignment` stay available either way |
| `SideBySideDiffView.SyncHorizontalScroll` | Vertical scrolling is always coupled; horizontal is opt-in |
| `SideBySideDiffView.ShowWhitespace`, `SideBySideDiffView.ShowLineEndings`, `SideBySideDiffView.TabWidth` | The editor's own view options |
| `SideBySideDiffView.PaneFontSize`, `SideBySideDiffView.PaneFontFamily` | Leave unset to let the pane theme decide |
| `SideBySideDiffView.LeftEmphasis`, `SideBySideDiffView.RightEmphasis` | A range of one side's lines your host marks, as a `LineRange` over that side's 0-based lines, `null` by default. Each marked line's own row is shaded, never the padding the other side's lines put above it, and a bar runs down the glyph column beside it, so a range reads as one block whatever colours its rows already carry. The range is yours: the control never moves it with an edit or clears it for a new source, so assign it again when the lines it means have moved. The unified view has none |

Navigation is `SideBySideDiffView.NextChange` and `SideBySideDiffView.PreviousChange`, with
`SideBySideDiffView.CurrentChangeIndex` and `SideBySideDiffView.ChangeCount` for a position
indicator. Find is `SideBySideDiffView.FindQuery`, `SideBySideDiffView.IsFindBarOpen` and
`SideBySideDiffView.FindResult`.

`DiffViewer` has every property in the table under its own name — `DiffViewer.ShowMinimap`,
`DiffViewer.UnchangedContextRows` and the rest — and the same navigation, and none of the find
members.

## Editing is a flip, not a mode

Set `SideBySideDiffView.LeftReadOnly` or `SideBySideDiffView.RightReadOnly` to `false` and that side
becomes editable. There is no separate editing control and no rebuild of the view: an edit re-runs
the diff through the same worker without replacing the document, so caret, selection, scroll
position and undo history all survive it. `SideBySideDiffView.LiveReDiff` controls whether that
happens as you type, and `SideBySideDiffView.ReDiffDelay` how long it waits.

The rest is what you would expect: `SideBySideDiffView.IsDirty` and `SideBySideDiffView.CanSave` ask,
`SideBySideDiffView.Save` and `SideBySideDiffView.Revert` act, both taking a `DiffSide`. Copying a
change across is `SideBySideDiffView.CopyBlock` or `SideBySideDiffView.CopyToward`.

## Extension points

**Key bindings.** `SideBySideDiffView.KeyMap` is a mutable map from command to gesture. Start from
`DiffKeyMap.Default` (or `DiffKeyMap.UnifiedDefault` for the inline view), change what you want, and
assign it back. The viewer binds no keys and has no map to change.

**Context menus.** Handle `SideBySideDiffView.PaneContextMenuOpening` to add, remove or reorder
entries before a pane's menu opens; `SideBySideDiffView.HeaderContextMenuOpening` does the same for
the headers. To replace the menu wholesale instead, set `SideBySideDiffView.PaneContextMenu`. The
viewer opens no menu of its own, so a `ContextMenu` you set on it is the one a right-click opens.

**Text.** See below — it is not opt-in.

**Logging.** Set `SideBySideDiffView.LoggerFactory` and the control logs builds, faults and grammar
resolution through it. What a user does on the view's own surfaces — a command from its keys or its
menus, the find bar's acts, a copy, an edit once it rests, where a click landed, the selection a
pointer finished, a fold that opened — goes under `DiffViewLogCategories.Interaction` at `Debug`, so a
host logging at `Information` is told none of it; enable that one category to see it
(`builder.AddFilter(DiffViewLogCategories.Interaction, LogLevel.Debug)`). Those lines carry positions
and counts, never document text. An edit your own code makes to a side's document is written as the
user's unless you make it inside `SideBySideDiffView.BeginHostEdit()`, whose line ends `source=host`.

## Styling the viewer and the editor together

The two are unrelated types, so there is no base type to write one selector against. A comma-union
selector reaches both — with the setter's property **qualified by an owner**:

```xml
<Style Selector="dv|DiffViewer, dv|SideBySideDiffView">
  <Setter Property="dv:SideBySideDiffView.ShowMinimap" Value="False" />
</Style>
```

Unqualified, `Property="ShowMinimap"` does not load: a union's target type is the alternatives'
nearest common base, `TemplatedControl`, which has no such property. Qualified by either control, one
setter reaches both, because every property the viewer shares with the editor is the editor's own
registration. The general form of the trap is in XamlQuality's
[Avalonia gotchas](https://github.com/JanusMael/Bennewitz.Ninja.XamlQuality/blob/main/docs/avalonia-gotchas.md),
*In a selector with a comma, an unqualified setter property is looked up on the alternatives' common
base*.

Two of the properties they share are **direct** properties: `DiffViewer.SplitRatio` and
`DiffViewer.CurrentChangeIndex`, and the editor's of the same names. A plain rule sets them. A rule
with a pseudo-class — `:pointerover`, or any of the nine below — loads, and then throws
`InvalidOperationException` the moment it applies, before any pointer is over anything.

### The nine pseudo-classes

A pseudo-class is the only way to style on a view's state through a selector: the state is a
property, and a selector cannot test one. All three views carry the same nine, through the same
states:

| Pseudo-class | Set while |
|---|---|
| `:empty` | A side has no source yet — `DiffViewState.Empty` |
| `:building` | A build is running — `DiffViewState.Building` |
| `:ready` | `DiffViewState.Ready` |
| `:degraded` | The build succeeded with a warning, or a decorator faulted — `DiffViewState.Degraded` |
| `:failed` | `DiffViewState.Failed` |
| `:banner-none` | The banner is **not shown**: nothing to say, or `SideBySideDiffView.ShowBanner` is off |
| `:banner-error` | The banner reports a failed build |
| `:banner-degraded` | The banner reports the sides too different to align |
| `:banner-identical` | The banner reports the sides identical |

`:banner-none` means *not shown*, which is wider than *nothing to say*: with the banner switched off,
a view carries `:banner-none` beside the class of the banner it would have shown. The controls' own
themes style only the four banner classes; the five state classes are yours.

## Localization happens whether you ask or not

The library ships translations for eight locales — German, Spanish, French, Japanese, Korean,
Brazilian Portuguese, Russian and Simplified Chinese. **A machine in one of those locales renders
the control's text in that language with no configuration from you.** This surprises people in both
directions, so it is worth knowing before a screenshot arrives in a bug report.

**Those eight translations are machine-generated and have not been reviewed by native speakers.**
Every locale file says so at its head. The structure is gated — keys, placeholder sets, and a suite
that stays green in German — but the wording is not. If you ship to those markets, review them or
override them.

To override, or to add a language the library does not ship, set `DiffViewStrings.Localization`. It
is one record: `DiffViewLocalization.Resolver` is consulted first and outranks the bundled
translations by construction, and `DiffViewLocalization.Culture` pins which culture is resolved.
Returning `null` from the resolver falls through to the bundled translation, then to English.

**Pinning `Culture` moves the words and not the numbers**, which surprises people often enough to be
worth stating plainly. Text resolves against `DiffViewLocalization.Culture`; values — a header's line
and character counts, the strip's timing — are formatted against the machine's `CurrentCulture`, not
the culture you pinned. So pinning German on a US-formatted machine renders `2,880 Zeilen` where German writes
`2.880`, and every gate in the suite stays green while it does.

This is .NET's own separation of UI culture from formatting culture, and the library does not
override it: the two answer different questions, and German words with the number habits of the
machine in front of you is a real configuration rather than a defect. **If you want them to agree,
that is yours to set** — .NET's `DefaultThreadCurrentCulture`, assigned at start-up before the first
window, and the UI thread's own `CurrentCulture` as well if you set it any later. The library offers
no knob of its own, by design.

## Finding its parts from a test or an agent

Every control the library defines has an automation peer of its own, so UI Automation's control view
shows each one as a control element: the three views as a `Group`, a pane as an `Edit`, a header as a
`Header`, the find bar as a `ToolBar`, the status strip as a `StatusBar`, the overview map as a
`ScrollBar`, and the connector gutter and each pane's two margins as `Custom`. None of these peers
advertises a pattern. The controls inside the find bar, the banner and the strip are Avalonia's own
text box, toggle buttons and buttons, which carry their usual `Value`, `Toggle` and `Invoke`.

**Find a part by its `AutomationId`, never by its name.** The names are translated — the section above
— so a search for *Left pane* finds nothing on a German machine. The ids are fixed — a test pins every
one of them, so an id changes only on purpose, in a change that says so — and each is unique within the
part that owns it, so scope a search to your process, then to the view, then to the pane:

| Part | `AutomationId` | Unique within |
|---|---|---|
| a view | the one you give it | your window |
| the panes | `LeftPane`, `RightPane`; `Pane` in the unified view | the view |
| the headers | `LeftHeader`, `RightHeader` | the view |
| the connector gutter, the overview map, the status strip, the find bar | `Gutter`, `Minimap`, `StatusStrip`, `FindBar` | the view |
| the banner's action, the strip's dismiss button | `BannerAction`, `StatusDismiss` | the view |
| the find bar's controls | `FindQuery`, `FindMatchCase`, `FindWholeWord`, `FindRegex`, `FindChangedRowsOnly`, `FindScopeLeft`, `FindScopeRight`, `FindScopeBoth`, `FindPrevious`, `FindNext`, `FindClose` | the view |
| a pane's two margins | `LineNumbers`, `ChangeMarkers` | the pane |
| an entry the library puts in a context menu | the name of its `DiffCommand`; `Save`, `Revert`, `GoToRow` and `HideMinimap` for the four with none | the menu |

Every template part of every control, with its element, its id and whether code looks it up by its name, is in
[the parts reference](https://github.com/JanusMael/Bennewitz.Ninja.DiffView/blob/main/docs/template-parts.md),
which is generated from the code. A template of your own keeps the parts code looks up, and may rename or leave
out the rest.

The library cannot choose the view's id, because you may host more than one, so give it one where you
place it:

```xml
<dv:SideBySideDiffView AutomationProperties.AutomationId="Comparison" />
```

**A part that is not on screen is not in the tree.** The map, the headers, the strip, the banner's
action and the find bar are hidden through `IsVisible` when they are off or closed, so a search that
finds none of them is reporting a part switched off, not a missing peer.

**An entry you add to a menu** in `SideBySideDiffView.PaneContextMenuOpening` carries the id you set
in `DiffMenuItem.AutomationId`. One with a `DiffMenuItem.Verb` takes the verb's name when you set
none, and one with neither is found only by its text. **A context menu is a window of its own**, so
find it from the desktop root together with your process id rather than under your window. Avalonia's
`OverlayPopups` platform option draws popups inside the window instead; that choice is the host's.

**Act on a part by input at the bounds its peer reports.** They are true bounds, and a click at their
centre lands in the part. What the library draws inside a part — a copy arrow, a connector polygon, a
lane of the map — is not an element of its own: act on it by position within the part, or through
the key or the menu entry each one already has. A pane answers whether it has the keyboard focus for
its text area, which is where the focus lives; that text area is AvaloniaEdit's and is not a control
element itself, so ask the pane, not which element is focused.

## What it costs you

**Syntax highlighting is unconditional.** The control references AvaloniaEdit.TextMate with no
syntax-free variant, so you inherit TextMateSharp's grammars and a native `libonigwrap.so` per
runtime identifier whether or not you ever colour anything. Measured on a self-contained linux-x64
publish, that is about **6 MB** — the output went from 51 MB to 57 MB, most of it grammar and theme
resources. Setting `SideBySideDiffView.UseSyntaxHighlighting` to `false` turns the feature off; it
does not remove the dependency.

It does trim cleanly: `TrimMode=link` produces zero IL warnings, because the grammars are embedded
resources and the parser is hand-written.

**Publishing trimmed keeps only the declared satellites.** The library names its eight locales in
`SatelliteResourceLanguages`. If you trim or otherwise prune satellite assemblies without carrying
that set forward, your users silently get English — no error, no warning.

**A menu cap you may inherit.** Semi caps a menu popup's height at 400px through its own
`MenuFlyoutMaxHeight` resource. If you add enough entries to a pane context menu to pass that, it
scrolls. Override the key in your application resources if you would rather it sized to its content;
the library cannot decide this for you.

## Diagnosing a build that did not go as expected

`SideBySideDiffView.State` tells you where you are. `DiffViewState.Degraded` means the build
succeeded but something is worth saying — read `SideBySideDiffView.Warnings`.
`DiffViewState.Failed` means it did not, and `SideBySideDiffView.BuildFailed` carries why; the
control shows a banner with a retry. `SideBySideDiffView.Diagnostics` carries build timings and
counts.

Binary input is **detected and reported, not diffed**: the banner says so and the panes stay empty.

## Where the control stops

These are deliberate non-goals, not gaps awaiting a patch:

- **Folder and directory compare.** One pair of texts at a time.
- **Three-way merge.** Two sides, no ancestor and no merge result pane.
- **Binary, hex and image compare.** Binary content is detected and reported only.
- **Rule-based "unimportant differences".** Whitespace and case are the two axes; there is no
  rule engine for ignoring generated regions or reordered members.
- **Search in the read-only viewer.** `DiffViewer` has no find; the editor, whose sides start
  read-only, has it.
- **Right-to-left text.** A named non-goal; the eight shipped locales are all left-to-right.

## Working on DiffView itself

`README.md` in the repository is the contributor's document — layout, building, the theme audit and
the release procedure. This one is for consuming the control.
