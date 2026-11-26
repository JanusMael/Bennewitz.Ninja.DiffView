using System.Windows.Input;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Primitives.PopupPositioning;
using Avalonia.Input;

namespace Bennewitz.Ninja.DiffView;

/// <summary>
/// The one implementation of turning a <see cref="DiffPaneContext"/> and a list of
/// <see cref="DiffMenuItem"/> into an open menu, held by both views. The placement rule and the
/// disabled-item rule live here and nowhere else — a second copy is where they would drift apart,
/// which is what <c>AGENTS.md</c> §7 keeps saying.
/// </summary>
internal static class DiffPaneMenu
{
    /// <summary>
    /// The gap held between a menu row's label and its accelerator. Small and deliberate: enough
    /// that the two never touch on the widest row, not so much that it fights a theme with a
    /// generous margin of its own.
    /// </summary>
    internal static readonly Thickness HeaderGap = new(0, 0, 12, 0);

    /// <summary>
    /// Answers a request: opens <paramref name="replacement"/> if a host set one, and otherwise
    /// builds the control's own items, lets <paramref name="opening"/> amend them, and opens
    /// that. **The replacement suppresses the event** — there is nothing of ours to amend — and
    /// that rule lives here so no two surfaces can come to disagree about it.
    /// </summary>
    /// <returns>The menu that was opened, or <c>null</c> when none was — cancelled, or empty.</returns>
    /// <remarks>
    /// <para>
    /// <paramref name="chosen"/> and <paramref name="done"/> are told of each entry the reader picks,
    /// before and after it runs, which is where the view writes the choice and what came of it. They are
    /// wired when the menu is built, after <paramref name="opening"/> has amended the list, so a host's own
    /// entry is written too; a replacement menu is the host's, and nothing of it is wired.
    /// </para>
    /// <para>
    /// <paramref name="owner"/> is whichever control was right-clicked — a pane, and since plan
    /// 00012 the connector gutter, the overview map or a header. The menu is placed against it
    /// and opened on it, so a menu about the map does not anchor itself to a pane the pointer was
    /// never over. Only a pane can be asked from the keyboard, which is the one path needing a
    /// caret.
    /// </para>
    /// <para>
    /// <paramref name="context"/> is <c>object</c> because two kinds reach here — a
    /// <see cref="DiffPaneContext"/> and a <see cref="DiffHeaderContext"/>, whose subjects differ
    /// in kind — and all this method does with one is hand it to the menu as its
    /// <c>DataContext</c>. Which items an amender sees, and which event carries them, belong to
    /// the caller: <paramref name="defaults"/> and <paramref name="opening"/> close over the
    /// context they know the type of, and <paramref name="opening"/> answers whether the request
    /// was cancelled. That is what keeps the *menu's* behaviour in one place while the contexts
    /// stay two types — <c>AGENTS.md</c> §7's rule, applied to a seam that now has a second
    /// shape.
    /// </para>
    /// </remarks>
    public static ContextMenu? Request(
        Control owner,
        object context,
        Point? pointer,
        ContextMenu? replacement,
        Func<List<DiffMenuItem>> defaults,
        Func<IList<DiffMenuItem>, bool> opening,
        Action<DiffMenuItem>? chosen = null,
        Action<DiffMenuItem>? done = null)
    {
        if (replacement is not null)
        {
            return Show(owner, context, replacement, [], pointer, chosen: null, done: null);
        }

        List<DiffMenuItem> items = defaults();
        if (opening(items))
        {
            return null;
        }

        return Show(owner, context, null, items, pointer, chosen, done);
    }

    /// <summary>
    /// Opens <paramref name="replacement"/> if there is one, and otherwise a menu built from
    /// <paramref name="items"/>; an empty list opens nothing. Either way the context reaches the
    /// menu as its <c>DataContext</c>, which is how a host's own XAML binds to what was clicked —
    /// the replacement shape has no opening event to carry it.
    /// </summary>
    private static ContextMenu? Show(
        Control owner,
        object context,
        ContextMenu? replacement,
        IList<DiffMenuItem> items,
        Point? pointer,
        Action<DiffMenuItem>? chosen,
        Action<DiffMenuItem>? done)
    {
        ContextMenu? menu = replacement;
        if (menu is null)
        {
            if (items.Count == 0)
            {
                return null;
            }

            menu = new ContextMenu();
            foreach (DiffMenuItem item in items)
            {
                menu.Items.Add(Build(item, chosen, done));
            }
        }

        menu.DataContext = context;
        menu.PlacementTarget = owner;

        if (pointer is { } point)
        {
            // Where the pointer is. `PlacementMode.Pointer` would read the live pointer position,
            // which is the same thing for a click and the wrong thing for a keyboard request.
            menu.Placement = PlacementMode.AnchorAndGravity;
            menu.PlacementAnchor = PopupAnchor.TopLeft;
            menu.PlacementGravity = PopupGravity.BottomRight;
            menu.PlacementRect = new Rect(point, new Size(1, 1));
        }
        else
        {
            // Shift+F10 and the Menu key: a keyboard user asking about "here" means the caret.
            // Only a pane has one — the connector and the map are not focusable, so no keyboard
            // request can reach them — and a control without one is asked about at its origin.
            menu.Placement = PlacementMode.AnchorAndGravity;
            menu.PlacementAnchor = PopupAnchor.TopLeft;
            menu.PlacementGravity = PopupGravity.BottomRight;
            menu.PlacementRect = owner is DiffPanePresenter pane ? CaretRect(pane) : new Rect(default, new Size(1, 1));
        }

        menu.Open(owner);
        return menu;
    }

    /// <summary>
    /// An item for one of the control's own verbs, or <c>null</c> where this view has no such
    /// verb — which is the **absent, not disabled** half of the rule. A greyed entry promises a
    /// state in which it would work, and for the unified view's copies there is none.
    /// <paramref name="command"/> is the view's <c>CommandOrNull</c>, so the menu and the key map
    /// cannot come to different answers about what exists.
    /// </summary>
    public static DiffMenuItem? Verb(
        string header,
        DiffCommand verb,
        Func<DiffCommand, ICommand?> command,
        Func<DiffCommand, KeyGesture?> gesture,
        bool enabled)
    {
        if (command(verb) is not { } bound)
        {
            return null;
        }

        return new DiffMenuItem
        {
            Header = header,
            Verb = verb,
            Command = bound,
            Gesture = gesture(verb),
            IsEnabled = enabled,
        };
    }

    /// <summary>
    /// The entries both views carry — navigate, and find — appended in order with the separator
    /// between them. Shared rather than written twice, for §7's usual reason.
    /// </summary>
    public static void AddNavigation(
        List<DiffMenuItem> items,
        Func<DiffCommand, ICommand?> command,
        Func<DiffCommand, KeyGesture?> gesture,
        int changeCount)
    {
        Add(items, Verb(DiffViewStrings.Get(DiffViewStrings.MenuNextChange), DiffCommand.NextChange, command, gesture, changeCount > 0));
        Add(items, Verb(DiffViewStrings.Get(DiffViewStrings.MenuPreviousChange), DiffCommand.PreviousChange, command, gesture, changeCount > 0));
        items.Add(DiffMenuItem.Separator());
        Add(items, Verb(DiffViewStrings.Get(DiffViewStrings.MenuFind), DiffCommand.OpenFind, command, gesture, enabled: true));
    }

    /// <summary>
    /// Appends the folding group: the three modes, and the entry that gives back one run. Each
    /// mode is disabled where it is already in force — a menu that offers the state you are in is
    /// noise — and <see cref="DiffCommand.ExpandFold"/> is disabled where there is no run to give
    /// back, which is the disable-do-not-hide rule plan 00010 settled.
    /// </summary>
    /// <param name="items">The list being built, appended to in place.</param>
    /// <param name="command">The view's command for a verb, or <c>null</c> where it has none.</param>
    /// <param name="gesture">The key map's gesture for a verb.</param>
    /// <param name="expandHere">
    /// The command behind <see cref="DiffCommand.ExpandFold"/> <em>in this menu</em>: the run
    /// under the pointer, not the one at the caret. Plan 00010's rule — a menu entry carries what
    /// was clicked, a gesture means the current one — and the entry says "here". <c>null</c>
    /// falls back to the view's own, which is the caret's.
    /// </param>
    public static void AddFolding(
        List<DiffMenuItem> items,
        Func<DiffCommand, ICommand?> command,
        Func<DiffCommand, KeyGesture?> gesture,
        ICommand? expandHere = null)
    {
        ArgumentNullException.ThrowIfNull(items);
        ArgumentNullException.ThrowIfNull(command);

        // Absent rather than a separator over nothing: a view with no folding verb at all — a
        // host that has replaced the command map — should not gain an empty group.
        if (command(DiffCommand.ShowAllRows) is null)
        {
            return;
        }

        // An item's IsEnabled is a value, not a binding to CanExecute, so each is asked once here
        // — which is also why a menu is rebuilt per opening rather than kept.
        bool Enabled(DiffCommand verb) => command(verb)?.CanExecute(null) ?? false;

        items.Add(DiffMenuItem.Separator());
        Add(items, Verb(DiffViewStrings.Get(DiffViewStrings.MenuShowAllRows), DiffCommand.ShowAllRows, command, gesture, Enabled(DiffCommand.ShowAllRows)));
        Add(items, Verb(DiffViewStrings.Get(DiffViewStrings.MenuShowDifferencesOnly), DiffCommand.ShowDifferencesOnly, command, gesture, Enabled(DiffCommand.ShowDifferencesOnly)));
        Add(items, Verb(DiffViewStrings.Get(DiffViewStrings.MenuShowContext), DiffCommand.ShowContext, command, gesture, Enabled(DiffCommand.ShowContext)));
        DiffMenuItem? expand = Verb(
            DiffViewStrings.Get(DiffViewStrings.MenuExpandFold),
            DiffCommand.ExpandFold,
            command,
            gesture,
            expandHere is null ? Enabled(DiffCommand.ExpandFold) : expandHere.CanExecute(null));
        if (expand is not null && expandHere is not null)
        {
            expand.Command = expandHere;
        }

        Add(items, expand);
    }

    /// <summary>Appends <paramref name="item"/> unless it is <c>null</c>, which means absent.</summary>
    public static void Add(List<DiffMenuItem> items, DiffMenuItem? item)
    {
        if (item is not null)
        {
            items.Add(item);
        }
    }

    /// <summary>The caret's box in the pane's own coordinates; the pane's origin where unknown.</summary>
    private static Rect CaretRect(DiffPanePresenter pane)
    {
        Rect caret = pane.TextArea.Caret.CalculateCaretRectangle();
        if (caret == default)
        {
            return new Rect(default, new Size(1, 1));
        }

        // The caret's rectangle is measured from the top of the *document*, so the scroll offset
        // comes off before it can be translated out of the text view.
        Rect scrolled = caret.Translate(new Vector(-pane.TextArea.TextView.HorizontalOffset, -pane.TextArea.TextView.VerticalOffset));
        Point? origin = pane.TextArea.TextView.TranslatePoint(scrolled.Position, pane);
        return origin is { } point ? new Rect(point, scrolled.Size) : new Rect(default, new Size(1, 1));
    }

    private static object Build(DiffMenuItem item, Action<DiffMenuItem>? chosen, Action<DiffMenuItem>? done)
    {
        if (item.IsSeparator)
        {
            return new Separator();
        }

        // The header is a TextBlock rather than the bare string so it can carry a small right
        // margin. Without one the label and the accelerator touch on whichever row is widest —
        // that row sets the popup's width, so its own gesture has nowhere to sit — and how tight
        // that looks is otherwise entirely the host theme's `MenuItemInputGestureTextMargin`,
        // which Semi ships at 4 and Fluent at 24. This guarantees the gap without taking the
        // theme's choice away: a host's own value is added to it.
        MenuItem menuItem = new()
        {
            Header = new TextBlock { Text = item.Header, Margin = HeaderGap },
            InputGesture = item.Gesture,
            Icon = item.Icon,
        };

        // A disabled item is given no command at all, rather than a command and an `IsEnabled` the
        // command's own `CanExecute` would then argue with.
        if (item.IsEnabled)
        {
            // Wrapped here, as the menu is built, and nowhere earlier: a host amending the list may
            // replace an entry's command, and its own entries arrive after the defaults are made.
            menuItem.Command = item.Command is { } command && chosen is not null
                ? new LoggedCommand(command, () => chosen(item), done is null ? null : () => done(item))
                : item.Command;
            menuItem.CommandParameter = item.CommandParameter;
        }
        else
        {
            menuItem.IsEnabled = false;
        }

        AutomationProperties.SetName(menuItem, item.AutomationName ?? item.Header ?? string.Empty);

        // Set only when there is one: an empty id would replace the one a framework derives, and the
        // entry's header is translated, so its id is the only handle a harness has in every culture.
        if (item.AutomationId is { Length: > 0 } automationId)
        {
            AutomationProperties.SetAutomationId(menuItem, automationId);
        }

        foreach (DiffMenuItem child in item.Items)
        {
            menuItem.Items.Add(Build(child, chosen, done));
        }

        return menuItem;
    }
}
