using System.Xml.Linq;

namespace Bennewitz.Ninja.DiffView.Tests;

/// <summary>
/// The table <see cref="DiffBrushes"/> resolves its brushes from is held to the palette: every key it looks up is one
/// that both variants of <c>DiffView.Tokens.axaml</c> define.
/// </summary>
/// <remarks>
/// <para>
/// ⛔ <b>A key the palette does not define finds nothing, and the lookup falls back without a word</b>, to the Light
/// palette's colour the table carries beside the key. A key misspelt in the table, or one a variant lost, paints a
/// Dark pane in a Light colour and fails nothing else. <c>BNCQ3003</c> reports the lookup for that reason, and its
/// suppression in <c>DiffBrushes.Resolve</c> stands on this test.
/// </para>
/// <para>
/// It asks for the table's keys among each variant's, not for the two sets to be equal: each variant also defines the
/// chrome's keys, which the control themes read and the table does not. The colour-blind palette is held to this one's
/// keys by <c>ThemeResolutionTests</c>, so it follows.
/// </para>
/// </remarks>
public sealed class BrushKeyTests
{
    private static readonly XNamespace AvaloniaXmlns = "https://github.com/avaloniaui";

    private static readonly XNamespace XamlXmlns = "http://schemas.microsoft.com/winfx/2006/xaml";

    [Fact]
    public void Every_key_of_the_brush_table_is_one_both_variants_of_the_palette_define()
    {
        string[] table = [.. Enum.GetValues<DiffBrush>().Select(DiffBrushes.KeyOf)];
        Assert.True(table.Length > 0, "The brush table gave no key, so nothing is held to the palette.");

        Dictionary<string, HashSet<string>> variants = Variants();
        Assert.True(
            variants.ContainsKey("Default") && variants.ContainsKey("Dark"),
            $"The reading found the variants {string.Join(", ", variants.Keys)} in DiffView.Tokens.axaml, where the "
            + "palette defines Default and Dark, so it did not read the palette the lookup reads.");

        foreach ((string variant, HashSet<string> keys) in variants)
        {
            string[] missing = [.. table.Where(key => !keys.Contains(key))];
            Assert.True(
                missing.Length == 0,
                $"The palette's '{variant}' variant does not define {string.Join(", ", missing)}, which DiffBrushes "
                + "looks up: a key the lookup does not find falls back to the Light palette's colour without a word.");
        }
    }

    /// <summary>The keys each variant of the palette defines, by the variant's own key.</summary>
    private static Dictionary<string, HashSet<string>> Variants() =>
        XDocument.Load(RepoPaths.Source(Path.Combine("src", "DiffView.Avalonia", "Themes", "DiffView.Tokens.axaml")))
            .Root!
            .Elements(AvaloniaXmlns + "ResourceDictionary.ThemeDictionaries")
            .Elements(AvaloniaXmlns + "ResourceDictionary")
            .ToDictionary(
                variant => (string?)variant.Attribute(XamlXmlns + "Key") ?? string.Empty,
                variant => variant.Elements()
                    .Select(resource => (string?)resource.Attribute(XamlXmlns + "Key"))
                    .OfType<string>()
                    .ToHashSet(StringComparer.Ordinal),
                StringComparer.Ordinal);
}
