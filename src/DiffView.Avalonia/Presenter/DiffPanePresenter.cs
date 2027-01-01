using Avalonia;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.LogicalTree;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.Threading;
using AvaloniaEdit;
using AvaloniaEdit.Document;
using AvaloniaEdit.Editing;
using AvaloniaEdit.Rendering;
using Bennewitz.Ninja.DiffView.Core;
using Microsoft.Extensions.Logging;

namespace Bennewitz.Ninja.DiffView;

/// <summary>
/// One pane of the side-by-side view: an AvaloniaEdit editor over the pane's <em>source</em>
/// document — never a padded copy — that renders the padding a <see cref="SideBySideDocument"/>
/// implies as empty space, fills rows by kind, draws its own text-height selection and caret,
/// and carries line-number and change-marker gutters. Assigning <see cref="DiffDocument"/> swaps
/// the per-line metadata, re-primes the padded heights and redraws; it never replaces the
/// <see cref="TextEditor.Document"/>. Read-only by default; <see cref="TextEditor.IsReadOnly"/>
/// is honoured, not assumed. Every decorator is a fault boundary: a throw is reported once
/// through <see cref="RenderFault"/>, the decorator disables itself, and the text stays visible.
/// </summary>
public class DiffPanePresenter : TextEditor
{
    /// <summary>The key of the control theme the presenter applies to its text area.</summary>
    public const string TextAreaThemeKey = "DiffView.TextAreaTheme";

    /// <summary>Identifies the <see cref="Side"/> property.</summary>
    public static readonly StyledProperty<DiffSide> SideProperty =
        AvaloniaProperty.Register<DiffPanePresenter, DiffSide>(nameof(Side));

    /// <summary>Identifies the <see cref="DiffDocument"/> property.</summary>
    public static readonly StyledProperty<SideBySideDocument?> DiffDocumentProperty =
        AvaloniaProperty.Register<DiffPanePresenter, SideBySideDocument?>(nameof(DiffDocument));

    /// <summary>Identifies the <see cref="InlineDocument"/> property.</summary>
    public static readonly StyledProperty<InlineDocument?> InlineDocumentProperty =
        AvaloniaProperty.Register<DiffPanePresenter, InlineDocument?>(nameof(InlineDocument));

    /// <summary>Identifies the <see cref="IsUnified"/> property.</summary>
    public static readonly StyledProperty<bool> IsUnifiedProperty =
        AvaloniaProperty.Register<DiffPanePresenter, bool>(nameof(IsUnified));

    /// <summary>Identifies the <see cref="CanCopyOut"/> property.</summary>
    public static readonly StyledProperty<bool> CanCopyOutProperty =
        AvaloniaProperty.Register<DiffPanePresenter, bool>(nameof(CanCopyOut));

    /// <summary>Identifies the <see cref="IsCaretBlinkEnabled"/> property.</summary>
    public static readonly StyledProperty<bool> IsCaretBlinkEnabledProperty =
        AvaloniaProperty.Register<DiffPanePresenter, bool>(nameof(IsCaretBlinkEnabled), defaultValue: true);

    /// <summary>Identifies the <see cref="UseSyntaxHighlighting"/> property.</summary>
    public static readonly StyledProperty<bool> UseSyntaxHighlightingProperty =
        AvaloniaProperty.Register<DiffPanePresenter, bool>(nameof(UseSyntaxHighlighting), defaultValue: true);

    /// <summary>Identifies the <see cref="SyntaxFileName"/> property.</summary>
    public static readonly StyledProperty<string?> SyntaxFileNameProperty =
        AvaloniaProperty.Register<DiffPanePresenter, string?>(nameof(SyntaxFileName));

    /// <summary>Identifies the <see cref="ShowWhitespace"/> property.</summary>
    public static readonly StyledProperty<bool> ShowWhitespaceProperty =
        AvaloniaProperty.Register<DiffPanePresenter, bool>(nameof(ShowWhitespace));

    /// <summary>Identifies the <see cref="ShowLineEndings"/> property.</summary>
    public static readonly StyledProperty<bool> ShowLineEndingsProperty =
        AvaloniaProperty.Register<DiffPanePresenter, bool>(nameof(ShowLineEndings));

    /// <summary>Identifies the <see cref="TabWidth"/> property. Coerced to at least 1.</summary>
    public static readonly StyledProperty<int> TabWidthProperty =
        AvaloniaProperty.Register<DiffPanePresenter, int>(
            nameof(TabWidth),
            defaultValue: 4,
            coerce: static (_, value) => Math.Max(1, value));

    private readonly PaddingElementGenerator _generator;
    private readonly FoldPlaceholderGenerator _foldGenerator;
    private readonly PaddingHeightPrimer _primer = new();
    private readonly DiffLineBackgroundRenderer _backgroundRenderer;
    private readonly EmphasisRenderer _emphasisRenderer;
    private readonly SearchMatchRenderer _searchRenderer;
    private readonly DiffSelectionRenderer _selectionRenderer;
    private readonly DiffCaretRenderer _caretRenderer;
    private readonly DiffLineNumberMargin _lineNumberMargin;
    private readonly ChangeMarkerMargin _changeMarkerMargin;
    private IReadOnlySet<int> _modifiedLines = new HashSet<int>();
    private readonly List<CollapsedFold> _collapsed = [];
    private readonly List<RenderFaultEventArgs> _faults = [];
    private SyntaxHighlighting? _syntax;
    private bool _syntaxDisabled;
    private WordDiffLookup? _wordDiffLookup;
    private ChangeBlock? _currentBlock;
    private LineRange? _emphasis;
    private RowProjection? _projection;
    private IReadOnlyList<FindMatch> _searchMatches = [];
    private FindMatch? _currentSearchMatch;
    private bool _primePending;
    private bool _caretNormalisationDisabled;

    /// <summary>Creates a presenter with an empty document and no model.</summary>
    public DiffPanePresenter()
        // Over a text area whose view brings the caret into view as its line's own row: AvaloniaEdit
        // brings in the whole padded line, which can be taller than the pane, and never settles on it.
        : base(new DiffTextArea())
    {
        // The control themes travel with the control, so the structure never depends on a host
        // include; the DiffView.* tokens they bind to come from the host's theme include, with
        // hard fallbacks in the palette. The compiled dictionary class keeps the merge trim-safe:
        // a runtime ResourceInclude loads by reflection and the trimmer refuses it (IL2026).
        Resources.MergedDictionaries.Add(new DiffPanePresenterTheme());
        // BNCQ3003 is suppressed here, and only here: the key is the presenter's own constant, and a lookup that finds
        // nothing throws on the next line, so a misspelt key fails every test that makes a pane rather than going
        // unnoticed. DECISIONS.md, *CodeQuality moves to 2026.4.1211*.
#pragma warning disable BNCQ3003
        if (!this.TryFindResource(TextAreaThemeKey, out object? theme) || theme is not ControlTheme textAreaTheme)
#pragma warning restore BNCQ3003
        {
            throw new InvalidOperationException($"{nameof(DiffPanePresenterTheme)} does not define {TextAreaThemeKey}.");
        }

        TextArea.Theme = textAreaTheme;

        // TextEditor applies IsReadOnly to the text area only when the property changes, so the
        // default is a local value set here rather than an overridden default value.
        IsReadOnly = true;

        // A fresh options object: the styled property's default instance is shared. Scrolling
        // below the document would break the equal-extent invariant; hyperlinks would recolour
        // and restructure runs.
        Options = new TextEditorOptions
        {
            AllowScrollBelowDocument = false,
            EnableVirtualSpace = false,
            EnableHyperlinks = false,
            EnableEmailHyperlinks = false,
            EnableTextDragDrop = false,
            HighlightCurrentLine = false,
        };

        // AvaloniaEdit's selection and caret layers span padded lines; ours draw text bands only.
        TextArea.SelectionBrush = Brushes.Transparent;
        TextArea.SelectionBorder = null;
        TextArea.Caret.CaretBrush = Brushes.Transparent;

        Palette = new DiffBrushes();
        _generator = new PaddingElementGenerator(PaddingForLine, (line, ex) => ReportFault(nameof(PaddingElementGenerator), line, ex));

        // First, not appended. The text view's constructor has already created AvaloniaEdit's
        // single-character generator, and where two generators want one offset, the first to build
        // an element with a length takes it and the rest are not asked. Padding has no length, so
        // first it displaces nothing; behind that generator it is lost from every padded line that
        // begins with a character it draws — a space or tab while whitespace shows, a control
        // character always.
        TextArea.TextView.ElementGenerators.Insert(0, _generator);
        _foldGenerator = new FoldPlaceholderGenerator(
            (line, ex) => ReportFault(nameof(FoldPlaceholderGenerator), line, ex),
            identity => FoldExpandRequested?.Invoke(this, identity));
        TextArea.TextView.ElementGenerators.Add(_foldGenerator);

        _backgroundRenderer = new DiffLineBackgroundRenderer(this);
        _emphasisRenderer = new EmphasisRenderer(this);
        _searchRenderer = new SearchMatchRenderer(this);
        _selectionRenderer = new DiffSelectionRenderer(this);
        _caretRenderer = new DiffCaretRenderer(this);
        TextArea.TextView.BackgroundRenderers.Add(_backgroundRenderer);
        // The emphasis shares KnownLayer.Background with the row fills and is drawn after them, so
        // a marked changed row still shows its kind through the shade.
        TextArea.TextView.BackgroundRenderers.Add(_emphasisRenderer);
        // The search and selection renderers share KnownLayer.Selection and are drawn in list
        // order: matches first, so a selected match still reads as selected.
        TextArea.TextView.BackgroundRenderers.Add(_searchRenderer);
        TextArea.TextView.BackgroundRenderers.Add(_selectionRenderer);
        TextArea.TextView.BackgroundRenderers.Add(_caretRenderer);

        _lineNumberMargin = new DiffLineNumberMargin(this);
        _changeMarkerMargin = new ChangeMarkerMargin(this);
        TextArea.LeftMargins.Add(_lineNumberMargin);
        TextArea.LeftMargins.Add(_changeMarkerMargin);

        TextArea.Caret.PositionChanged += OnCaretPositionChanged;
        TextArea.GotFocus += OnTextAreaFocusChanged;
        TextArea.LostFocus += OnTextAreaFocusChanged;
        // The selection arrow appears and vanishes with the selection rather than at the next
        // unrelated redraw, which would look like a race and would not be one.
        TextArea.SelectionChanged += OnSelectionChanged;
        DocumentChanged += OnDocumentSwapped;
        LayoutUpdated += OnLayoutUpdated;
        // Both the right-click and Shift+F10 arrive here, which is why the menu hangs off this
        // rather than off a ContextMenu assigned in a template: the keyboard's request carries no
        // position, and a templated menu would answer it with one built for the wrong place.
        ContextRequested += OnContextRequested;

        // Where a click landed is read at the press, on the way down, before anything captures the
        // pointer: the text area's selection handler captures it on a press it takes — a click in the
        // change-marker column among them — and every event after that reports the text area as its
        // source, so a release cannot say which surface it began on. What the gesture did is read at
        // the release, on the way back up, once the text area has finished the selection. Handled
        // events too, both ways: the text area and the margins mark their pointer events handled.
        AddHandler(PointerPressedEvent, OnPointerPressedForLog, RoutingStrategies.Tunnel, handledEventsToo: true);
        AddHandler(PointerReleasedEvent, OnPointerReleasedForLog, RoutingStrategies.Bubble, handledEventsToo: true);
    }

    /// <summary>A decorator threw and disabled itself; the text is still rendered.</summary>
    public event EventHandler<RenderFaultEventArgs>? RenderFault;

    /// <summary>Which side of the model this pane presents.</summary>
    public DiffSide Side
    {
        get => GetValue(SideProperty);
        set => SetValue(SideProperty, value);
    }

    /// <summary>
    /// The model this pane takes its per-line kinds and padding from. Assigning a new model swaps
    /// the metadata, re-primes and redraws; the <see cref="TextEditor.Document"/> is untouched.
    /// </summary>
    public SideBySideDocument? DiffDocument
    {
        get => GetValue(DiffDocumentProperty);
        set => SetValue(DiffDocumentProperty, value);
    }

    /// <summary>
    /// The unified line table this pane presents, when <see cref="IsUnified"/>: the document is
    /// the unified text and this says what each of its lines is. Assigning one has the same
    /// effect as assigning <see cref="DiffDocument"/> — the metadata is swapped, the decorators
    /// are re-enabled and the pane redraws.
    /// </summary>
    public InlineDocument? InlineDocument
    {
        get => GetValue(InlineDocumentProperty);
        set => SetValue(InlineDocumentProperty, value);
    }

    /// <summary>
    /// Whether this pane shows the unified reading of both sides rather than one side of the
    /// model. Set by <see cref="InlineDiffView"/> and left alone by a side-by-side host, where
    /// <see cref="Side"/> is what the pane presents. A unified pane takes its metadata from
    /// <see cref="InlineDocument"/>, has no padding to prime, and names itself "unified" in the
    /// log, where a side would be a lie.
    /// </summary>
    public bool IsUnified
    {
        get => GetValue(IsUnifiedProperty);
        set => SetValue(IsUnifiedProperty, value);
    }

    /// <summary>
    /// Whether this pane's change blocks can be copied to the other side — which is to say
    /// whether the <em>other</em> side is editable, not this one. Set, the line-number margin
    /// offers a copy arrow on each block's anchor row, pointing the way the text would travel.
    /// </summary>
    public bool CanCopyOut
    {
        get => GetValue(CanCopyOutProperty);
        set => SetValue(CanCopyOutProperty, value);
    }

    /// <summary>
    /// A copy arrow in this pane's gutter was clicked: the block to copy out of it. The composite
    /// performs the copy, because a pane knows nothing about the other side.
    /// </summary>
    public event EventHandler<int>? CopyOutRequested;

    /// <summary>Raises <see cref="CopyOutRequested"/> for <paramref name="blockIndex"/>.</summary>
    internal void RequestCopyOut(int blockIndex) => CopyOutRequested?.Invoke(this, blockIndex);

    /// <summary>
    /// The selection arrow in this pane's gutter was clicked: the selection is to be copied out
    /// of it. No payload, because the selection is the pane's own and the composite reads it back
    /// through <see cref="SelectedLines"/> — passing a range would let the two disagree.
    /// </summary>
    public event EventHandler? CopySelectionRequested;

    /// <summary>Raises <see cref="CopySelectionRequested"/>.</summary>
    internal void RequestCopySelection() => CopySelectionRequested?.Invoke(this, EventArgs.Empty);

    /// <summary>
    /// A context menu was asked for over this pane, by pointer or by keyboard, with what was under
    /// it. The composite answers, because the items name verbs a pane knows nothing about — the
    /// other side, the find bar, the save.
    /// </summary>
    internal event EventHandler<PaneContextRequest>? ContextMenuRequested;

    /// <summary>
    /// What a context-menu request carries: the context, where to open — <c>null</c> from the
    /// keyboard, which the menu answers at the caret — and whether anything was opened.
    /// </summary>
    internal sealed class PaneContextRequest(DiffPaneContext context, Point? pointer)
    {
        public DiffPaneContext Context { get; } = context;

        public Point? Pointer { get; } = pointer;

        /// <summary>
        /// Set when a menu actually opened. The pane marks the routed event handled only then, so
        /// a request it answers with nothing still reaches a <c>ContextMenu</c> a host put on an
        /// ancestor — the view itself, say — rather than being eaten in silence.
        /// </summary>
        public bool Opened { get; set; }
    }

    /// <summary>
    /// Describes the line at <paramref name="lineNumber"/> and this pane's selection, for a host
    /// that wants to know what was clicked. Public because <c>PaneMetadata</c> is not: without it
    /// a consumer cannot write a menu of their own at all.
    /// </summary>
    public DiffPaneContext ContextAt(int lineNumber, DiffPaneRegion region = DiffPaneRegion.Text)
    {
        bool known = Metadata.Knows(lineNumber);
        InlineLine? unified = IsUnified ? Metadata.UnifiedLineAt(lineNumber) : null;

        // The unified view's line belongs to one of the two files and the pane belongs to
        // neither; the side-by-side view's line belongs to the pane's own side.
        DiffSide? sourceSide = IsUnified ? unified?.Side : Side;
        int? sourceLine = IsUnified ? unified?.SourceLine + 1 : known ? lineNumber : null;

        return new DiffPaneContext(
            region,
            IsUnified ? null : Side,
            lineNumber,
            sourceSide,
            sourceLine,
            known ? Metadata.RowOf(lineNumber) : null,
            known ? Metadata.BlockAt(lineNumber) : null,
            known ? Metadata.KindOf(lineNumber) : DiffLineKind.Unchanged,
            SelectedLines,
            IsUnified,
            IsReadOnly);
    }

    /// <summary>
    /// A context menu was asked for. Hooked rather than overridden: <c>Control</c> exposes
    /// <c>ContextRequested</c> as an event with no virtual to override.
    /// </summary>
    private void OnContextRequested(object? sender, ContextRequestedEventArgs e)
    {
        if (e.Handled || Document is null)
        {
            return;
        }

        // Which surface was clicked. The event's source is the margin itself, so this is a type
        // test rather than pointer arithmetic against the margins' widths: the margins own those
        // widths, and a constant here would be the misaligned-header bug of plan 00008 waiting to
        // happen a second time. A margin the library did not draw — AvaloniaEdit's own, or a
        // host's — is left alone rather than answered with the text's menu, because its verbs are
        // not ours to guess.
        // Matched by identity against this pane's own two margins rather than by type: it says
        // "our line-number gutter" instead of "any margin of that class", which is the question
        // actually being asked, and it does not depend on the pane hosting exactly one of each.
        if (RegionOf(e.Source) is not { } region)
        {
            return;
        }

        Point? pointer = e.TryGetPosition(this, out Point point) ? point : null;

        // A margin is as tall as the text beside it and only its width differs, so the line under
        // the pointer is the same question in all three regions: LineAt reads the y and ignores
        // the x entirely.
        int line = LineAt(pointer) ?? TextArea.Caret.Line;
        if (line < 1)
        {
            return;
        }

        // The caret is deliberately not moved. A right-click that moved it would discard the
        // selection the menu is about to offer to copy, which is the whole point of the menu.
        PaneContextRequest request = new(ContextAt(line, region), pointer);
        ContextMenuRequested?.Invoke(this, request);
        e.Handled = request.Opened;
    }

    /// <summary>
    /// Which of this pane's surfaces an event's source is, or <c>null</c> for a margin the library
    /// did not draw — by identity against the pane's own two margins, for the reasons given where the
    /// context menu asks the same question.
    /// </summary>
    private DiffPaneRegion? RegionOf(object? source) => source switch
    {
        _ when ReferenceEquals(source, _lineNumberMargin) => DiffPaneRegion.LineNumberMargin,
        _ when ReferenceEquals(source, _changeMarkerMargin) => DiffPaneRegion.ChangeMarkerMargin,
        AbstractMargin => null,
        _ => DiffPaneRegion.Text,
    };

    /// <summary>
    /// A pointer was released over the pane: log what it did, once — the selection it made, or
    /// where the click landed — and nothing while a drag is under way. Positions and lengths only.
    /// Computes nothing unless the interaction category is enabled.
    /// </summary>
    private void OnPointerReleasedForLog(object? sender, PointerReleasedEventArgs e)
    {
        DiffPaneRegion? pressed = _pressedRegion;
        _pressedRegion = null;
        if (InteractionLogger is not { } logger || !logger.IsEnabled(LogLevel.Debug) || Document is null
            || pressed is not { } region)
        {
            return;
        }

        // A selection this gesture made or changed. One it found and left as it was — under a click on
        // a copy arrow or a fold's placeholder, each of which takes the press, or under a right-click —
        // is not what the gesture did, and is not written again.
        Selection selection = TextArea.Selection;
        if (!selection.IsEmpty && SpanOf(selection) != _pressedSelection)
        {
            (TextViewPosition from, TextViewPosition to) = Ordered(selection.StartPosition, selection.EndPosition);
            DiffViewLog.PaneSelection(
                logger, LogSide, LogPositionOf(from.Line, from.Column), LogPositionOf(to.Line, to.Column), selection.Length);
            return;
        }

        MouseButton button = e.InitialPressMouseButton;
        Point point = e.GetPosition(this);
        if (region != DiffPaneRegion.Text)
        {
            // A margin has no column; the line beside the pointer is the whole of its answer.
            if (LineAt(point) is { } line)
            {
                DiffViewLog.PaneClick(logger, LogSide, button, region, onPadding: false, LogPositionOf(line, column: null));
            }

            return;
        }

        // Where the press moved the caret, the caret is where the click landed. Where it did not — a
        // right-click, or a placeholder, which takes the press — the caret is wherever it was before,
        // and the line under the pointer is the answer. On padding the caret lands on the line the
        // padding belongs to, and in either case a column would claim a character the pointer never
        // touched.
        bool onPadding = IsOnPadding(point);
        if (TextArea.Caret.Offset != _pressedCaret)
        {
            TextViewPosition caret = TextArea.Caret.Position;
            DiffViewLog.PaneClick(logger, LogSide, button, region, onPadding, LogPositionOf(caret.Line, onPadding ? null : caret.Column));
        }
        else if (LineAt(point) is { } line)
        {
            DiffViewLog.PaneClick(logger, LogSide, button, region, onPadding, LogPositionOf(line, column: null));
        }
    }

    /// <summary>
    /// The surface a press landed on, kept for the release that finishes the gesture; <c>null</c>
    /// when the interaction category is off, so nothing is computed for a host that does not want it.
    /// </summary>
    private DiffPaneRegion? _pressedRegion;

    /// <summary>The selection as the press found it, so the release can tell one the gesture made from one it left alone.</summary>
    private (int Start, int End)? _pressedSelection;

    /// <summary>The caret as the press found it, so the release can tell whether the press moved it.</summary>
    private int _pressedCaret;

    private void OnPointerPressedForLog(object? sender, PointerPressedEventArgs e)
    {
        if (InteractionLogger is not { } logger || !logger.IsEnabled(LogLevel.Debug))
        {
            _pressedRegion = null;
            return;
        }

        // Tunnelling, so this runs before the text area takes the press and moves anything.
        _pressedRegion = RegionOf(e.Source);
        _pressedSelection = SpanOf(TextArea.Selection);
        _pressedCaret = TextArea.Caret.Offset;
    }

    /// <summary>Where a selection starts and ends in the document, or <c>null</c> when it is empty.</summary>
    private static (int Start, int End)? SpanOf(Selection selection) =>
        selection.IsEmpty ? null : (selection.SurroundingSegment.Offset, selection.SurroundingSegment.EndOffset);

    /// <summary>A pane position as the log writes it: the unified view's lines named by their own file and line.</summary>
    private DiffViewLog.LogPosition LogPositionOf(int line, int? column)
    {
        if (!IsUnified)
        {
            return new(null, line, column);
        }

        DiffPaneContext context = ContextAt(line);
        return context.SourceLine is { } source ? new(context.SourceSide, source, column) : new(null, line, column);
    }

    private static (TextViewPosition From, TextViewPosition To) Ordered(TextViewPosition a, TextViewPosition b) =>
        a.Line < b.Line || (a.Line == b.Line && a.Column <= b.Column) ? (a, b) : (b, a);

    /// <summary>Whether <paramref name="point"/> is on the padding rows above a line's text rather than on its text.</summary>
    private bool IsOnPadding(Point point)
    {
        TextView view = TextArea.TextView;
        if (!view.VisualLinesValid)
        {
            return false;
        }

        Point inView = this.TranslatePoint(point, view) ?? point;
        double y = inView.Y + view.VerticalOffset;
        VisualLine? line = view.GetVisualLineFromVisualTop(y);
        return line is { TextLines.Count: > 0 }
            && y < line.GetTextLineVisualYPosition(line.TextLines[0], VisualYPosition.TextTop);
    }

    /// <summary>The line under <paramref name="pointer"/>, or <c>null</c> for none and for no pointer.</summary>
    private int? LineAt(Point? pointer)
    {
        if (pointer is not { } point)
        {
            return null;
        }

        TextView view = TextArea.TextView;
        Point inView = this.TranslatePoint(point, view) ?? point;
        return view.GetDocumentLineByVisualTop(inView.Y + view.VerticalOffset)?.LineNumber;
    }

    /// <summary>
    /// The whole lines this pane's selection covers, as the model counts them — 0-based, and
    /// <c>null</c> when there is no selection. A selection that starts or ends mid-line takes the
    /// whole of both lines, because every copy in the library is line-based; one whose end sits on
    /// the very start of a line stops at the line above, which is what a drag onto the next line's
    /// first column means in every editor.
    /// </summary>
    public LineRange? SelectedLines
    {
        get
        {
            Selection selection = TextArea.Selection;
            if (selection.IsEmpty || Document is not { } document || selection.SurroundingSegment is not { } segment)
            {
                return null;
            }

            DocumentLine first = document.GetLineByOffset(segment.Offset);
            DocumentLine last = document.GetLineByOffset(segment.EndOffset);
            if (last.LineNumber > first.LineNumber && segment.EndOffset == last.Offset)
            {
                last = last.PreviousLine!;
            }

            return new LineRange(first.LineNumber - 1, last.LineNumber - first.LineNumber + 1);
        }
    }

    /// <summary>Whether the caret blinks while the pane has focus. Off, it stays visible.</summary>
    public bool IsCaretBlinkEnabled
    {
        get => GetValue(IsCaretBlinkEnabledProperty);
        set => SetValue(IsCaretBlinkEnabledProperty, value);
    }

    /// <summary>
    /// Whether the pane colours its text from a TextMate grammar chosen by
    /// <see cref="SyntaxFileName"/>. On by default; off leaves plain text and removes an
    /// installed grammar. The diff highlighting is a separate layer either way.
    /// </summary>
    public bool UseSyntaxHighlighting
    {
        get => GetValue(UseSyntaxHighlightingProperty);
        set => SetValue(UseSyntaxHighlightingProperty, value);
    }

    /// <summary>
    /// The file name — or path — the grammar is chosen from, by extension. <c>null</c>, an
    /// extensionless name or an extension no grammar claims leaves the pane plain text, which is
    /// a result and not a failure. The composite assigns the side's <see cref="PaneSource.Path"/>,
    /// falling back to its <see cref="PaneSource.Title"/>.
    /// </summary>
    public string? SyntaxFileName
    {
        get => GetValue(SyntaxFileNameProperty);
        set => SetValue(SyntaxFileNameProperty, value);
    }

    /// <summary>
    /// The language currently colouring the pane — <c>csharp</c>, <c>json</c> — or <c>null</c>
    /// while it is plain text.
    /// </summary>
    public string? SyntaxLanguageId => _syntax?.Installed?.LanguageId;

    /// <summary>Whether spaces and tabs are drawn as glyphs. Off by default.</summary>
    public bool ShowWhitespace
    {
        get => GetValue(ShowWhitespaceProperty);
        set => SetValue(ShowWhitespaceProperty, value);
    }

    /// <summary>Whether a line terminator is drawn at the end of its line. Off by default.</summary>
    public bool ShowLineEndings
    {
        get => GetValue(ShowLineEndingsProperty);
        set => SetValue(ShowLineEndingsProperty, value);
    }

    /// <summary>
    /// Columns a tab advances to, 4 by default and never below 1. A width change moves text
    /// sideways only: rows keep their heights, so the panes stay aligned.
    /// </summary>
    public int TabWidth
    {
        get => GetValue(TabWidthProperty);
        set => SetValue(TabWidthProperty, value);
    }

    /// <summary>Receives faults at <c>Error</c> with the exception attached; never document text.</summary>
    public ILogger? Logger { get; set; }

    /// <summary>
    /// Receives what the pane's user did — where a click landed, the selection a pointer finished — at
    /// <c>Debug</c>, under <see cref="DiffViewLogCategories.Interaction"/>. Set by the view that hosts
    /// the pane, from its logger factory; internal, because the category's level is the only switch a
    /// host needs.
    /// </summary>
    internal ILogger? InteractionLogger { get; set; }

    /// <summary>The current change block, which the background renderer outlines; <c>null</c> for none.</summary>
    public ChangeBlock? CurrentBlock
    {
        get => _currentBlock;
        set
        {
            if (Equals(_currentBlock, value))
            {
                return;
            }

            _currentBlock = value;
            TextArea.TextView.InvalidateLayer(KnownLayer.Background);
        }
    }

    /// <summary>
    /// The range of this side's lines the host marks, 0-based, which the emphasis renderer shades; <c>null</c> for
    /// none. The view assigns its <c>LeftEmphasis</c> or <c>RightEmphasis</c>. The range is the host's: the pane never
    /// writes it, never moves it with an edit and keeps it across a new document, and lines past the document's end
    /// are not there to shade.
    /// </summary>
    internal LineRange? Emphasis
    {
        get => _emphasis;
        set
        {
            if (_emphasis == value)
            {
                return;
            }

            _emphasis = value;
            TextArea.TextView.InvalidateLayer(KnownLayer.Background);
            _changeMarkerMargin.InvalidateVisual();
        }
    }

    /// <summary>
    /// The folds in force, which the background renderer places the current block's border
    /// through; <c>null</c> when nothing is folded. A row is a pixel only once it is a visible row,
    /// and which rows are hidden is the hosting view's to say: it assigns this with the pane's
    /// share of the same folds, <see cref="SetCollapsedLines"/>.
    /// </summary>
    internal RowProjection? Projection
    {
        get => _projection;
        set
        {
            if (ReferenceEquals(_projection, value))
            {
                return;
            }

            _projection = value;
            TextArea.TextView.InvalidateLayer(KnownLayer.Background);
        }
    }

    /// <summary>
    /// The word-level pieces the background renderer draws over modified rows, or <c>null</c>
    /// for none. The composite assigns one per build; a host of two bare presenters builds one
    /// over their documents itself.
    /// </summary>
    public WordDiffLookup? WordDiffLookup
    {
        get => _wordDiffLookup;
        set
        {
            if (ReferenceEquals(_wordDiffLookup, value))
            {
                return;
            }

            _wordDiffLookup = value;
            TextArea.TextView.InvalidateLayer(KnownLayer.Background);
        }
    }

    /// <summary>
    /// This pane's find matches, ordered by line then column, which the search renderer
    /// highlights. The composite assigns the side's share of a <see cref="FindResult"/>; a host
    /// of two bare presenters runs <see cref="DiffSearch"/> itself.
    /// </summary>
    public IReadOnlyList<FindMatch> SearchMatches
    {
        get => _searchMatches;
        set
        {
            IReadOnlyList<FindMatch> matches = value ?? [];
            if (ReferenceEquals(_searchMatches, matches))
            {
                return;
            }

            _searchMatches = matches;
            TextArea.TextView.InvalidateLayer(KnownLayer.Selection);
        }
    }

    /// <summary>The match drawn in the current-match brush, or <c>null</c> when the current match is on the other side.</summary>
    public FindMatch? CurrentSearchMatch
    {
        get => _currentSearchMatch;
        set
        {
            if (_currentSearchMatch == value)
            {
                return;
            }

            _currentSearchMatch = value;
            TextArea.TextView.InvalidateLayer(KnownLayer.Selection);
        }
    }

    /// <summary>Whether a decorator has faulted since the last model was assigned.</summary>
    public bool IsDegraded => _faults.Count > 0;

    /// <summary>The faults since the last model was assigned, in order.</summary>
    public IReadOnlyList<RenderFaultEventArgs> Faults => _faults;

    /// <summary>The model's build stamp the pane currently renders; 0 without a model.</summary>
    public int MetadataVersion => Metadata.Version;

    /// <summary>Lines the last height priming built.</summary>
    public int PrimedLineCount { get; private set; }

    /// <summary>
    /// The fault that turned the syntax highlighting off, or <c>null</c>. Unlike
    /// <see cref="Faults"/> it survives <see cref="ResetFaults"/>: a rebuild is not what would fix
    /// a grammar that will not install, so the pane stays plain text — and the control stays
    /// degraded — until the file or the toggle changes.
    /// </summary>
    internal RenderFaultEventArgs? SyntaxFault { get; private set; }

    internal PaneMetadata Metadata { get; private set; } = PaneMetadata.Empty;

    /// <summary>The side a log line names, or <c>null</c> for the unified pane, which is neither.</summary>
    internal DiffSide? LogSide => IsUnified ? null : Side;

    internal DiffBrushes Palette { get; }

    internal PaddingElementGenerator PaddingGenerator => _generator;

    internal DiffLineBackgroundRenderer BackgroundRenderer => _backgroundRenderer;

    internal EmphasisRenderer EmphasisRenderer => _emphasisRenderer;

    internal SearchMatchRenderer SearchRenderer => _searchRenderer;

    internal DiffCaretRenderer CaretRenderer => _caretRenderer;

    /// <summary>
    /// The 1-based lines the user has edited since this pane's source was assigned. The change
    /// marker margin draws them alongside the diff's own marks; empty until something is typed.
    /// </summary>
    internal IReadOnlySet<int> ModifiedLines
    {
        get => _modifiedLines;
        set
        {
            _modifiedLines = value;
            _changeMarkerMargin.InvalidateVisual();
        }
    }

    internal DiffLineNumberMargin LineNumberMargin => _lineNumberMargin;

    internal ChangeMarkerMargin ChangeMarkerMargin => _changeMarkerMargin;

    /// <summary>Replaces the padding source; a test seam for provoking a generator fault.</summary>
    internal Func<int, PaddingSpec>? PaddingSourceForTesting { get; set; }

    /// <summary>Replaces the grammar install; a test seam for provoking a syntax fault.</summary>
    internal Action<SyntaxGrammar>? SyntaxInstallerForTesting { get; set; }

    /// <summary>Replaces the range the emphasis renderer reads; a test seam for provoking a renderer fault.</summary>
    internal Func<LineRange?>? EmphasisSourceForTesting { get; set; }

    /// <summary>The range the emphasis renderer shades: <see cref="Emphasis"/>, unless a test replaced its source.</summary>
    internal LineRange? EmphasisToDraw => EmphasisSourceForTesting is { } source ? source() : _emphasis;

    /// <summary>
    /// Whether the grammar has given every line of the pane its tokens; a test seam, so a test that captures a whole
    /// frame waits for every line's colours rather than one line's. <c>false</c> while the pane is plain text.
    /// </summary>
    internal bool SyntaxTokenized => _syntax?.HasTokenizedEveryLine() == true;

    /// <summary>Primes now when the pane is laid out, otherwise on its next layout.</summary>
    internal void RequestPrime()
    {
        if (CanPrimeNow)
        {
            PrimeNow();
        }
        else
        {
            _primePending = true;
        }
    }

    /// <summary>Records a fault, logs it and raises <see cref="RenderFault"/>.</summary>
    /// <param name="source">The decorator that failed, by type name.</param>
    /// <param name="lineNumber">The 1-based line being processed, when it was one.</param>
    /// <param name="exception">What was thrown.</param>
    /// <param name="subject">What was being processed when it was not a line — a grammar's language.</param>
    internal RenderFaultEventArgs ReportFault(string source, int? lineNumber, Exception exception, string? subject = null)
    {
        RenderFaultEventArgs fault = new(source, lineNumber, exception, subject);
        _faults.Add(fault);
        DiffViewLog.RenderFault(Logger, LogSide, fault);
        // A fault is usually caught inside a render pass, where a listener may not invalidate a
        // visual; the event is raised once the pass is over.
        Dispatcher.UIThread.Post(() => RenderFault?.Invoke(this, fault));
        return fault;
    }

    /// <summary>Forgets the faults and re-enables every decorator.</summary>
    internal void ResetFaults()
    {
        _faults.Clear();
        _caretNormalisationDisabled = false;
        _generator.Reset();
        _backgroundRenderer.Reset();
        _emphasisRenderer.Reset();
        _searchRenderer.Reset();
        _selectionRenderer.Reset();
        _caretRenderer.Reset();
        _lineNumberMargin.Reset();
        _changeMarkerMargin.Reset();
    }

    /// <summary>
    /// The scroll viewer of the template, once applied; the composite couples two of these.
    /// AvaloniaEdit's own <c>ScrollViewer</c> property is internal.
    /// </summary>
    public ScrollViewer? PaneScrollViewer { get; private set; }

    /// <inheritdoc/>
    protected override AutomationPeer OnCreateAutomationPeer() => new DiffPanePresenterAutomationPeer(this);

    /// <inheritdoc/>
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        PaneScrollViewer = e.NameScope.Find<ScrollViewer>("PART_ScrollViewer");
        // TextEditor installs its search panel every time its template is applied; its key
        // bindings would collide with the composite's find bar, so it goes straight back out.
        SearchPanel?.Uninstall();
    }

    /// <inheritdoc/>
    protected override void OnLoaded(RoutedEventArgs e)
    {
        base.OnLoaded(e);
        // Loaded is dispatched after the first layout pass — after that pass's LayoutUpdated —
        // so a prime requested before the control was in the tree runs here, with the styled
        // font on the text view and its measure valid. Without this, only the padded lines
        // inside the first viewport would ever reach the height tree.
        if (_primePending && CanPrimeNow)
        {
            PrimeNow();
        }
    }

    /// <inheritdoc/>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == SideProperty
            || change.Property == DiffDocumentProperty
            || change.Property == InlineDocumentProperty
            || change.Property == IsUnifiedProperty)
        {
            ApplyMetadata();
        }
        else if (change.Property == WordWrapProperty && change.GetNewValue<bool>())
        {
            // Wrapping would break row alignment; the option is forced off.
            DiffViewLog.WordWrapRefused(Logger, LogSide);
            SetCurrentValue(WordWrapProperty, false);
        }
        else if (change.Property == IsCaretBlinkEnabledProperty)
        {
            _caretRenderer.OnFocusChanged();
        }
        else if (change.Property == CanCopyOutProperty)
        {
            // The arrow takes an anchor row's number cell, so the numbers change with it. Measure
            // as well as visual: the cell is expected to be wide enough already, and a frame that
            // proved otherwise should widen rather than clip.
            _lineNumberMargin.InvalidateMeasure();
            _lineNumberMargin.InvalidateVisual();
        }
        else if (change.Property == ShowWhitespaceProperty
                 || change.Property == ShowLineEndingsProperty
                 || change.Property == TabWidthProperty
                 || change.Property == OptionsProperty)
        {
            ApplyDisplayOptions();
        }
        else if (change.Property == UseSyntaxHighlightingProperty || change.Property == SyntaxFileNameProperty)
        {
            // The install's own inputs changed, so a grammar that would not install is tried
            // again — but only here: a rebuild over the same file would repeat the same failure.
            _syntaxDisabled = false;
            SyntaxFault = null;
            UpdateSyntax();
        }
    }

    /// <inheritdoc/>
    protected override void OnAttachedToLogicalTree(LogicalTreeAttachmentEventArgs e)
    {
        base.OnAttachedToLogicalTree(e);
        ResourcesChanged += OnResourcesChanged;
        ActualThemeVariantChanged += OnThemeVariantChanged;
        RefreshPalette();
        // The variant is only known once the pane is in a tree, and it chooses the syntax theme.
        UpdateSyntax();
    }

    /// <inheritdoc/>
    protected override void OnDetachedFromLogicalTree(LogicalTreeAttachmentEventArgs e)
    {
        ResourcesChanged -= OnResourcesChanged;
        ActualThemeVariantChanged -= OnThemeVariantChanged;
        _caretRenderer.Stop();
        // TextMateSharp tokenizes on a thread of its own, which the installation owns: a pane
        // that leaves the tree gives it up, and takes it again when it comes back.
        RemoveSyntax();
        base.OnDetachedFromLogicalTree(e);
    }

    // Loaded means attached and through a layout pass, so the styled font has reached the text
    // view and its measured line height is the one the padding will be built against.
    private bool CanPrimeNow =>
        Document is not null
        && IsLoaded
        && TextArea.TextView.IsMeasureValid;

    private void ApplyMetadata()
    {
        Metadata = IsUnified ? PaneMetadata.Unified(InlineDocument) : PaneMetadata.For(DiffDocument, Side);
        ResetFaults();
        // Built lines carry the old padding: drop them so the generator runs again, then prime.
        TextArea.TextView.Redraw();
        RequestPrime();
        _lineNumberMargin.OnMetadataChanged();
        _changeMarkerMargin.InvalidateVisual();
    }

    private void OnDocumentSwapped(object? sender, EventArgs e)
    {
        // A new document has a new height tree; the old primed set and the old collapsed
        // sections mean nothing to it — the sections still hold the old document's lines, so the
        // generator must stop reading them too.
        _primer.Forget();
        _collapsed.Clear();
        _foldGenerator.SetFolds([]);
        RequestPrime();
    }

    /// <summary>
    /// Collapses exactly these 1-based inclusive line ranges, replacing whatever was collapsed
    /// before. Returns how many ranges were taken.
    /// </summary>
    /// <remarks>
    /// Collapsing writes the height tree, which answers <c>DocumentHeight</c> at once; the published
    /// scroll extent follows only at the next measure pass, which a collapse does not ask for. The
    /// redraw asks for one, ending in <c>InvalidateMeasure</c> itself, so the call after it asks
    /// again: either alone moves the extent by the whole collapse, and the folding tests pass with
    /// either.
    /// </remarks>
    internal int SetCollapsedLines(IReadOnlyList<(int First, int Last)> ranges)
    {
        ArgumentNullException.ThrowIfNull(ranges);
        foreach (CollapsedFold fold in _collapsed)
        {
            fold.Section.Uncollapse();
        }

        _collapsed.Clear();

        TextView textView = TextArea.TextView;
        if (Document is { } document)
        {
            foreach ((int first, int last) in ranges)
            {
                if (first < 1 || last < first || last > document.LineCount)
                {
                    continue;
                }

                // A fold is named by its first line as the model has it now, and keeps that name
                // while an edit before the re-diff moves its lines.
                _collapsed.Add(new CollapsedFold(
                    textView.CollapseLines(document.GetLineByNumber(first), document.GetLineByNumber(last)),
                    first));
            }
        }

        // The generator spans exactly what is collapsed, read from the sections as they are when it
        // runs. Without it the text view walks from a visual line to the next document line, finds it
        // collapsed, and throws.
        _foldGenerator.Reset();
        _foldGenerator.SetFolds([.. _collapsed]);

        textView.Redraw();
        textView.InvalidateMeasure();
        return _collapsed.Count;
    }

    /// <summary>How many line ranges are collapsed in this pane.</summary>
    internal int CollapsedSectionCount => _collapsed.Count;

    /// <summary>
    /// The identity of the fold whose placeholder is on <paramref name="headerLine"/> — the line before
    /// the fold, as the fold is now — or null where no placeholder is. Where a fold has moved, this is
    /// the only thing that knows which one it is: the model's lines are the old ones until the re-diff.
    /// </summary>
    internal int? FoldIdentityAt(int headerLine)
    {
        foreach ((int first, int _, int identity) in _foldGenerator.Folds)
        {
            if (first - 1 == headerLine)
            {
                return identity;
            }
        }

        return null;
    }

    /// <summary>
    /// A fold's placeholder was clicked; the argument is the fold's identity, its first line as the
    /// model had it when this pane collapsed it. The pane does not act on it — which rows a fold
    /// covers is the composite's to decide, because a run is a row range and this pane knows only one
    /// side of it.
    /// </summary>
    internal event EventHandler<int>? FoldExpandRequested;

    private void OnLayoutUpdated(object? sender, EventArgs e)
    {
        if (Document is null)
        {
            return;
        }

        if (_primePending)
        {
            if (CanPrimeNow)
            {
                PrimeNow();
            }
        }
        else if (_primer.LineHeightChanged(TextArea.TextView) && CanPrimeNow)
        {
            // A font change rebased the plain lines only; padded lines keep stale heights.
            PrimeNow();
        }
    }

    private void PrimeNow()
    {
        _primePending = false;
        try
        {
            PrimedLineCount = _primer.Prime(TextArea.TextView, Metadata.PaddedLineNumbers(Document.LineCount));
        }
        catch (Exception ex)
        {
            _primer.Forget();
            ReportFault(nameof(PaddingHeightPrimer), null, ex);
        }
    }

    private PaddingSpec PaddingForLine(int lineNumber)
    {
        if (PaddingSourceForTesting is { } source)
        {
            return source(lineNumber);
        }

        return Metadata.PaddingFor(lineNumber, Document?.LineCount ?? 0);
    }

    private void OnCaretPositionChanged(object? sender, EventArgs e)
    {
        if (!_caretNormalisationDisabled && Document is not null)
        {
            try
            {
                NormaliseCaretColumn();
            }
            catch (Exception ex)
            {
                _caretNormalisationDisabled = true;
                ReportFault("CaretNormalisation", null, ex);
            }
        }

        _caretRenderer.OnCaretMoved();
    }

    /// <summary>
    /// Settles the caret's visual column as the caret lands on a line the model pads. Column 0 of a
    /// padded line is the padding element's and holds no caret stop, so AvaloniaEdit moves a caret
    /// there — <c>Home</c> pressed twice, or an edit that left it at a line's start — to the first
    /// column of the text, 1, when its position is next read, and raises this event again. Reading it
    /// here makes that one move with the one that landed the caret, where a later read would raise the
    /// event for a move nobody made.
    /// </summary>
    /// <remarks>
    /// ⛔ The column is read and never set. A line the model pads may have been built without padding:
    /// one an edit moved to that number, until its re-diff lands, and every line once the generator has
    /// faulted. Column 0 is the text's own there, so a column set to 1 is put back to 0 by the next
    /// read, and the two alternate until the stack overflows.
    /// </remarks>
    private void NormaliseCaretColumn()
    {
        Caret caret = TextArea.Caret;
        if (!PaddingForLine(caret.Line).IsEmpty)
        {
            _ = caret.VisualColumn;
        }
    }

    private void OnTextAreaFocusChanged(object? sender, RoutedEventArgs e)
    {
        _caretRenderer.OnFocusChanged();
    }

    /// <summary>
    /// The selection moved: only the number margin's selection arrow is drawn from it, so this is a
    /// margin invalidation and not a redraw of the pane. The margin already repaints on every
    /// scroll, which is far more often than a selection changes. The caret's renderer only takes note
    /// of a box selection that ended.
    /// </summary>
    private void OnSelectionChanged(object? sender, EventArgs e)
    {
        _caretRenderer.OnSelectionChanged();
        _lineNumberMargin.OnSelectionChanged();
    }

    private void OnResourcesChanged(object? sender, ResourcesChangedEventArgs e)
    {
        RefreshPalette();
    }

    private void OnThemeVariantChanged(object? sender, EventArgs e)
    {
        RefreshPalette();
        UpdateSyntax();
    }

    /// <summary>
    /// Brings the syntax colouring in line with <see cref="UseSyntaxHighlighting"/>,
    /// <see cref="SyntaxFileName"/> and the current variant: installs the grammar the file name
    /// implies, re-themes one already installed, or removes it. A file no grammar claims is plain
    /// text and <em>not</em> a fault; anything thrown along the way is, and leaves the colouring
    /// off until the file name or the toggle changes.
    /// </summary>
    private void UpdateSyntax()
    {
        if (_syntaxDisabled)
        {
            return;
        }

        string? fileName = SyntaxFileName;
        if (!UseSyntaxHighlighting || string.IsNullOrEmpty(fileName))
        {
            RemoveSyntax();
            return;
        }

        ThemeVariant variant = ActualThemeVariant;
        SyntaxHighlighting syntax = _syntax ??= new SyntaxHighlighting(this, OnSyntaxException);
        SyntaxGrammar? grammar = null;
        try
        {
            grammar = syntax.GrammarFor(fileName, variant);
            if (grammar is not { } found)
            {
                DiffViewLog.SyntaxUnavailable(Logger, LogSide, System.IO.Path.GetExtension(fileName));
                RemoveSyntax();
                return;
            }

            if (found == syntax.Installed)
            {
                syntax.SetTheme(variant);
                return;
            }

            if (SyntaxInstallerForTesting is { } installer)
            {
                installer(found);
            }
            else
            {
                syntax.Apply(found, variant);
            }

            DiffViewLog.SyntaxInstalled(Logger, LogSide, found.LanguageId);
            TextArea.TextView.Redraw();
        }
        catch (Exception ex)
        {
            DisableSyntax(grammar?.LanguageId ?? System.IO.Path.GetExtension(fileName), ex);
        }
    }

    /// <summary>
    /// Pushes the display options onto the editor's <see cref="TextEditorOptions"/>, which is
    /// also where they land again if a host replaces the whole options object. None of them
    /// changes a row's height, so nothing here re-primes.
    /// </summary>
    private void ApplyDisplayOptions()
    {
        TextEditorOptions options = Options;
        options.ShowSpaces = ShowWhitespace;
        options.ShowTabs = ShowWhitespace;
        options.ShowEndOfLine = ShowLineEndings;
        options.IndentationSize = TabWidth;
    }

    private void RemoveSyntax()
    {
        if (_syntax?.Remove() == true)
        {
            TextArea.TextView.Redraw();
        }
    }

    /// <summary>
    /// The installation threw after it was installed. TextMateSharp tokenizes on its own thread,
    /// so the fault becomes state on the UI thread, and only the first one does: the rest of the
    /// stream is the same failure.
    /// </summary>
    private void OnSyntaxException(Exception exception)
    {
        Dispatcher.UIThread.Post(() => DisableSyntax(_syntax?.Installed?.LanguageId ?? SyntaxFileName ?? "?", exception));
    }

    private void DisableSyntax(string subject, Exception exception)
    {
        if (_syntaxDisabled)
        {
            return;
        }

        _syntaxDisabled = true;
        RemoveSyntax();
        SyntaxFault = ReportFault(nameof(SyntaxHighlighting), null, exception, subject);
    }

    private void RefreshPalette()
    {
        if (!Palette.Resolve(this))
        {
            return;
        }

        TextView textView = TextArea.TextView;
        textView.InvalidateLayer(KnownLayer.Background);
        textView.InvalidateLayer(KnownLayer.Selection);
        textView.InvalidateLayer(KnownLayer.Caret);
        _lineNumberMargin.InvalidateVisual();
        _changeMarkerMargin.InvalidateVisual();
    }
}
