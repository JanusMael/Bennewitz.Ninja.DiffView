namespace Bennewitz.Ninja.DiffView;

/// <summary>
/// The logger categories the library logs under. A host creates one <c>ILogger</c> per category
/// it wants and hands it to the control; the library never writes a file, shows a dialog or
/// touches the console, and it never logs document text — counts, line numbers, lengths, paths
/// and timings only.
/// </summary>
public static class DiffViewLogCategories
{
    /// <summary>Builds: state transitions, warnings, timings.</summary>
    public const string Build = "DiffView.Build";

    /// <summary>Rendering and layout: decorator faults, priming.</summary>
    public const string Render = "DiffView.Render";

    /// <summary>Find: counts, truncation, pattern errors.</summary>
    public const string Find = "DiffView.Find";

    /// <summary>Theming: unresolved tokens, grammar installs.</summary>
    public const string Theme = "DiffView.Theme";

    /// <summary>
    /// What the control's user did on the control's own surfaces, one line an act: where a click in a
    /// pane landed and the selection a pointer finished; a command run from the key map, a choice from a
    /// menu and a click on one of the control's buttons, each with where it came from; the find bar's
    /// acts; a copy a copy arrow asked for; a side's edits once they rest; what a save chosen from a menu
    /// came to; the connector's and the overview map's clicks and drags; a fold that opened; and where a
    /// navigation landed. Written at <c>Debug</c>, so a host logging at <c>Information</c> sees none of
    /// it, and one diagnosing a report enables this category — the category's level is the whole switch.
    /// Names, positions, lengths and counts only: never document text, a find query or a key.
    /// </summary>
    /// <remarks>
    /// A verb a host runs itself — <c>NextChange()</c>, <c>CommandFor(…).Execute</c>, <c>Save</c> — is the
    /// host's surface and writes nothing here. A host's own entry in one of the control's menus is
    /// written by its <see cref="DiffMenuItem.AutomationId"/>, or by its header where it has none.
    /// </remarks>
    public const string Interaction = "DiffView.Interaction";
}
