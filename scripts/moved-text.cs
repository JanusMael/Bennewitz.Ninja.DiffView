// scripts/moved-text.cs — a .NET file-based app.
//
// Proves that text moved out of one Markdown file lost nothing on the way, and writes the ledger of where each part
// of it went. It reads the old file, from a git ref or from disk, and cuts it into units: each table cell, and each
// paragraph, list item, heading and code block, and the sentences of one that is not found whole. Each unit is looked
// for in the new files with whitespace, line breaks and blockquote markers aside, so a sentence wrapped otherwise is
// the same sentence; a cell is looked for between its pipes, as a cell of a table. A table's header row is not a unit.
//
// A sentence moved whole can say something false where it lands, so one that points by place or by file is listed
// when what it points at went elsewhere: "the rule above" or "is not enough either:" when the block before it in the
// old file is not in the file now holding it, "below" when the block after it is not, and "this file" or "this
// section" whenever it has left the old file's successor. Each such pointer, and each unit carried on purpose in
// other words, is declared in the file --declared names, a JSON array whose entries quote the old words in "old"
// and say what became of them:
//
//   { "old": "...", "new": "...", "file": "<path>" }    re-aimed: the new words stand in that file
//   { "old": "...", "replaced": "<why>" }              carried in other words, or not at all, on purpose
//   { "old": "...", "kept": "<why>" }                  a pointer that still reads true where it landed
//
// An entry's "old" names a piece when either holds the other, so it is at least 24 characters, and an entry that
// names nothing is refused, so the file cannot go stale.
//
// What it cannot see, so a move still needs a read of what it moved: a pointer whose target was not the block beside
// it in the old file; a sentence or cell that stood in two places and is lost from one, since a unit is found when
// any new file holds it; a code block that lost its indentation, since whitespace is set aside; a passage put in
// another order or torn from its entry, since each unit is looked for on its own; and a heading made plain text,
// since its words are still found.
//
//   dotnet run scripts/moved-text.cs -- --old git:<ref>:<path> --new <file>... [--declared <json>] [--ledger <md>]
//   dotnet run scripts/moved-text.cs -- --old <file> --successor <file> --new <file>...
//
// --successor is the new file that the old one became; for a git ref it is the ref's path, unless given.
// Exit 0 when every unit is found or declared and every listed pointer declared, 1 when one is not, 2 when the
// command line, a file or a declaration is wrong. Run from the repository root; the .sh and .ps1 wrappers do that.

using System.Diagnostics;
using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

string? oldSpec = null;
string? successor = null;
string? declaredPath = null;
string? ledgerPath = null;
List<string> newPaths = [];

for (int i = 0; i < args.Length; i++)
{
    switch (args[i])
    {
        case "--old" when i + 1 < args.Length:
            oldSpec = args[++i];
            break;
        case "--successor" when i + 1 < args.Length:
            successor = args[++i];
            break;
        case "--declared" when i + 1 < args.Length:
            declaredPath = args[++i];
            break;
        case "--ledger" when i + 1 < args.Length:
            ledgerPath = args[++i];
            break;
        case "--new":
            while (i + 1 < args.Length && !args[i + 1].StartsWith("--", StringComparison.Ordinal))
            {
                newPaths.Add(args[++i]);
            }

            break;
        default:
            return Usage($"moved-text: unknown or incomplete argument {args[i]}");
    }
}

if (oldSpec is null || newPaths.Count == 0)
{
    return Usage("moved-text: --old and at least one file after --new are required");
}

string? oldText = ReadOld(oldSpec, ref successor);
if (oldText is null)
{
    return 2;
}

Dictionary<string, string> corpus = new(StringComparer.Ordinal);
foreach (string path in newPaths)
{
    if (!File.Exists(path))
    {
        Console.Error.WriteLine($"moved-text: there is no {path}");
        return 2;
    }

    corpus[path] = Corpus(File.ReadAllText(path));
}

List<Declaration> declarations = [];
if (declaredPath is not null)
{
    string? fault = ReadDeclarations(declaredPath, newPaths, declarations);
    if (fault is not null)
    {
        Console.Error.WriteLine($"moved-text: {declaredPath}: {fault}");
        return 2;
    }
}

List<Block> blocks = Parse(oldText);
List<Piece> missing = [];
List<Piece> pointers = [];
Dictionary<int, List<string>> holders = [];

foreach (Block block in blocks)
{
    List<string> files = [];
    bool row = block.Kind == "row";
    foreach (string unit in block.Units)
    {
        // A cell is looked for between its pipes, as a cell: a short one, a type's name, is in the new files
        // many times over in prose, and found there it would never be missed.
        List<string> whole = row ? Holders("| " + unit + " |") : Holders(unit);
        if (whole.Count > 0)
        {
            AddDistinct(files, whole);
            continue;
        }

        List<string> sentences = Sentences(unit);
        if (row && sentences.Count == 1)
        {
            missing.Add(new Piece(block, unit));
            continue;
        }

        foreach (string sentence in sentences)
        {
            List<string> found = Holders(sentence);
            if (found.Count > 0)
            {
                AddDistinct(files, found);
            }
            else
            {
                missing.Add(new Piece(block, sentence));
            }
        }
    }

    holders[block.Index] = files;
}

foreach (Block block in blocks)
{
    foreach (string sentence in block.Units.SelectMany(Sentences))
    {
        if (PointsAway(block, sentence))
        {
            pointers.Add(new Piece(block, sentence));
        }
    }
}

List<Piece> unexplained = [.. missing.Where(piece => Cover(piece) is null)];
List<Piece> unexplainedPointers = [.. pointers.Where(piece => Cover(piece) is null)];
List<Declaration> unaimed = [.. declarations.Where(d => d.New is not null && !corpus[d.File!].Contains(Normalize(d.New), StringComparison.Ordinal))];

List<Declaration> stale = [.. declarations.Where(d => !d.Used)];
if (stale.Count > 0)
{
    foreach (Declaration declaration in stale)
    {
        Console.Error.WriteLine($"moved-text: a declaration names nothing missing or pointing away: {Opening(declaration.Old)}");
    }

    return 2;
}

if (ledgerPath is not null)
{
    File.WriteAllText(ledgerPath, Ledger(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
}

int units = blocks.Sum(block => block.Units.Count);
Console.WriteLine(Invariant(
    $"[Moved] {blocks.Count} blocks, {units} units of {oldSpec}: {missing.Count} not found, {missing.Count - unexplained.Count} of them declared; {pointers.Count} pointing away, {pointers.Count - unexplainedPointers.Count} of them declared"));
foreach (Piece piece in unexplained)
{
    Console.WriteLine($"[Missing] {piece.Block.Section}: {Opening(piece.Text)}");
}

foreach (Piece piece in unexplainedPointers)
{
    Console.WriteLine($"[Pointer] {piece.Block.Section}: {Opening(piece.Text)} — what it points at is not beside it now");
}

foreach (Declaration declaration in unaimed)
{
    Console.WriteLine($"[Declared] the re-aimed words are not in {declaration.File}: {Opening(declaration.New!)}");
}

return unexplained.Count == 0 && unexplainedPointers.Count == 0 && unaimed.Count == 0 ? 0 : 1;

string? ReadOld(string spec, ref string? successorPath)
{
    if (!spec.StartsWith("git:", StringComparison.Ordinal))
    {
        if (!File.Exists(spec))
        {
            Console.Error.WriteLine($"moved-text: there is no {spec}");
            return null;
        }

        return File.ReadAllText(spec);
    }

    string rest = spec["git:".Length..];
    int colon = rest.IndexOf(':', StringComparison.Ordinal);
    if (colon <= 0 || colon == rest.Length - 1)
    {
        Console.Error.WriteLine($"moved-text: {spec} is not git:<ref>:<path>");
        return null;
    }

    successorPath ??= rest[(colon + 1)..];
    ProcessStartInfo start = new()
    {
        FileName = "git",
        RedirectStandardOutput = true,
        RedirectStandardError = true,
        StandardOutputEncoding = Encoding.UTF8,
    };
    start.ArgumentList.Add("show");
    start.ArgumentList.Add(rest);
    using Process git = Process.Start(start) ?? throw new InvalidOperationException("Could not start git.");
    Task<string> error = git.StandardError.ReadToEndAsync();
    string text = git.StandardOutput.ReadToEnd();
    git.WaitForExit();
    if (git.ExitCode != 0)
    {
        Console.Error.WriteLine($"moved-text: git show {rest} failed: {error.GetAwaiter().GetResult().Trim()}");
        return null;
    }

    return text;
}

List<string> Holders(string unit)
{
    string text = Normalize(unit);
    return text.Length == 0 ? [] : [.. newPaths.Where(path => corpus[path].Contains(text, StringComparison.Ordinal))];
}

// A pointer points away when what it points at is not beside it now. A block no file holds is already missing, and
// a declaration covers it either way, so only a block that was found is judged.
bool PointsAway(Block block, string sentence)
{
    List<string> mine = holders[block.Index];
    if (mine.Count == 0)
    {
        return false;
    }

    if (Pointer.Here.IsMatch(sentence))
    {
        return successor is null || !mine.Contains(successor, StringComparer.Ordinal);
    }

    return (Pointer.Back.IsMatch(sentence) && Apart(mine, Neighbour(block, -1)))
        || (Pointer.Ahead.IsMatch(sentence) && Apart(mine, Neighbour(block, +1)));
}

Block? Neighbour(Block block, int step)
{
    int index = block.Index + step;
    return index >= 0 && index < blocks.Count && blocks[index].Section == block.Section ? blocks[index] : null;
}

bool Apart(List<string> mine, Block? neighbour) =>
    neighbour is not null && !holders[neighbour.Index].Any(file => mine.Contains(file, StringComparer.Ordinal));

Declaration? Cover(Piece piece)
{
    string text = Normalize(piece.Text);
    foreach (Declaration declaration in declarations)
    {
        string old = Normalize(declaration.Old);
        if (text.Contains(old, StringComparison.Ordinal) || old.Contains(text, StringComparison.Ordinal))
        {
            declaration.Used = true;
            return declaration;
        }
    }

    return null;
}

string Ledger()
{
    StringBuilder ledger = new();
    int declared = missing.Count(piece => Cover(piece) is not null);
    ledger.Append(CultureInfo.InvariantCulture, $"# Ledger of {Path.GetFileName(oldSpec.Split(':')[^1])}\n\n");
    ledger.Append(CultureInfo.InvariantCulture, $"Written by `scripts/moved-text.cs` from `{oldSpec}`: each block of the old file, and the files that hold it now. ");
    ledger.Append(CultureInfo.InvariantCulture, $"{blocks.Count} blocks, a row shown by its first cell; {declared} not found as they were and declared.\n");

    foreach (IGrouping<string, Block> section in blocks.GroupBy(block => block.Section))
    {
        ledger.Append(CultureInfo.InvariantCulture, $"\n## {Cell(section.Key)}\n\n| Block | Opening words | Now in |\n|---|---|---|\n");
        foreach (Block block in section)
        {
            List<string> where = [.. holders[block.Index].Select(file => $"`{file}`")];
            where.AddRange(missing.Where(piece => piece.Block == block).Select(piece => Disposition(Cover(piece))));
            ledger.Append(CultureInfo.InvariantCulture, $"| {block.Kind} | {Cell(Opening(block.Units[0]))} | {string.Join(", ", where.Distinct(StringComparer.Ordinal))} |\n");
        }
    }

    if (pointers.Count > 0)
    {
        ledger.Append("\n## Pointers\n\nSentences that point by place or by file, and what became of each.\n\n| Section | Opening words | Disposition |\n|---|---|---|\n");
        foreach (Piece piece in pointers)
        {
            ledger.Append(CultureInfo.InvariantCulture, $"| {Cell(piece.Block.Section)} | {Cell(Opening(piece.Text))} | {Disposition(Cover(piece))} |\n");
        }
    }

    return ledger.ToString();
}

static string Disposition(Declaration? declaration) => declaration switch
{
    { New: not null } => $"re-aimed in `{declaration.File}`: {Cell(Opening(declaration.New))}",
    { Kept: not null } => $"kept: {Cell(declaration.Kept)}",
    { Replaced: not null } => $"replaced: {Cell(declaration.Replaced)}",
    _ => "**undeclared**",
};

static string? ReadDeclarations(string path, List<string> allowedFiles, List<Declaration> into)
{
    if (!File.Exists(path))
    {
        return "there is no such file";
    }

    JsonDocumentOptions options = new() { CommentHandling = JsonCommentHandling.Skip, AllowTrailingCommas = true };
    using JsonDocument document = JsonDocument.Parse(File.ReadAllText(path), options);
    if (document.RootElement.ValueKind != JsonValueKind.Array)
    {
        return "is not a JSON array";
    }

    foreach (JsonElement entry in document.RootElement.EnumerateArray())
    {
        string? old = Text(entry, "old");
        string? newWords = Text(entry, "new");
        string? file = Text(entry, "file");
        string? replaced = Text(entry, "replaced");
        string? kept = Text(entry, "kept");
        if (old is null || Normalize(old).Length < 24)
        {
            return $"an entry's \"old\" is missing or shorter than 24 characters: {old}";
        }

        int dispositions = (newWords is not null ? 1 : 0) + (replaced is not null ? 1 : 0) + (kept is not null ? 1 : 0);
        if (dispositions != 1 || (newWords is null) != (file is null))
        {
            return $"an entry needs exactly one of \"new\" with \"file\", \"replaced\" or \"kept\": {old}";
        }

        if (file is not null && !allowedFiles.Contains(file, StringComparer.Ordinal))
        {
            return $"an entry names {file}, which is not among the new files";
        }

        into.Add(new Declaration(old, newWords, file, replaced, kept));
    }

    return null;
}

static string? Text(JsonElement entry, string name) =>
    entry.TryGetProperty(name, out JsonElement value) && value.ValueKind == JsonValueKind.String ? value.GetString() : null;

static List<Block> Parse(string text)
{
    List<Block> blocks = [];
    string section = "The opening";
    List<string> lines = [];
    List<string> fence = [];
    string kind = "paragraph";
    bool inFence = false;
    bool inTable = false;

    void Add(string blockKind, string blockText, IReadOnlyList<string> blockUnits)
    {
        if (blockUnits.Count > 0)
        {
            blocks.Add(new Block(blocks.Count, section, blockKind, blockText, blockUnits));
        }
    }

    void Flush()
    {
        if (lines.Count > 0)
        {
            string joined = Normalize(string.Join(' ', lines));
            if (joined.Length > 0)
            {
                Add(kind, joined, [joined]);
            }

            lines.Clear();
        }
    }

    foreach (string raw in text.Replace("\r\n", "\n", StringComparison.Ordinal).Split('\n'))
    {
        string trimmed = raw.Trim();
        if (trimmed.StartsWith("```", StringComparison.Ordinal))
        {
            Flush();
            if (inFence)
            {
                string code = Normalize(string.Join(' ', fence));
                if (code.Length > 0)
                {
                    Add("code", code, [code]);
                }

                fence.Clear();
            }

            inFence = !inFence;
            inTable = false;
            continue;
        }

        if (inFence)
        {
            fence.Add(raw);
            continue;
        }

        Match heading = Markdown.Heading.Match(trimmed);
        if (heading.Success)
        {
            Flush();
            string title = Normalize(heading.Groups[2].Value);
            if (heading.Groups[1].Value.Length == 2)
            {
                Match numbered = Markdown.Numbered.Match(title);
                section = numbered.Success ? $"§{numbered.Groups[1].Value} {numbered.Groups[2].Value}" : title;
            }

            Add("heading", title, [title]);
            inTable = false;
            continue;
        }

        if (trimmed.StartsWith('|'))
        {
            Flush();
            bool header = !inTable;
            inTable = true;
            if (header || Markdown.Separator.IsMatch(trimmed))
            {
                continue;
            }

            List<string> cells = Cells(trimmed);
            Add("row", string.Join(" | ", cells), cells);
            continue;
        }

        inTable = false;
        string line = Markdown.Quote.Replace(raw, string.Empty, 1);
        if (line.Trim().Length == 0)
        {
            Flush();
            continue;
        }

        Match item = Markdown.Item.Match(line);
        if (item.Success)
        {
            Flush();
            kind = "item";
            lines.Add(line[item.Length..]);
            continue;
        }

        if (lines.Count == 0)
        {
            kind = raw.TrimStart().StartsWith('>') ? "quote" : "paragraph";
        }

        lines.Add(line);
    }

    Flush();
    return blocks;
}

// The cells of a table row, split on every pipe that is not escaped; an escaped one stays in its cell as written.
static List<string> Cells(string row)
{
    List<string> cells = [];
    StringBuilder cell = new();
    string inner = row.Trim();
    inner = inner.StartsWith('|') ? inner[1..] : inner;
    inner = inner.EndsWith('|') && !inner.EndsWith("\\|", StringComparison.Ordinal) ? inner[..^1] : inner;
    for (int i = 0; i < inner.Length; i++)
    {
        if (inner[i] == '\\' && i + 1 < inner.Length && inner[i + 1] == '|')
        {
            cell.Append("\\|");
            i++;
        }
        else if (inner[i] == '|')
        {
            cells.Add(Normalize(cell.ToString()));
            cell.Clear();
        }
        else
        {
            cell.Append(inner[i]);
        }
    }

    cells.Add(Normalize(cell.ToString()));
    return [.. cells.Where(c => c.Length > 0)];
}

// A unit's sentences, cut after a full stop, a question mark, an exclamation mark or a colon that is followed by a
// space and a capital, a mark or an opening; a piece under 12 characters joins the one before it, since a short
// piece is found in too many places to mean anything.
static List<string> Sentences(string unit)
{
    List<string> sentences = [];
    foreach (string piece in Markdown.SentenceEnd.Split(Normalize(unit)))
    {
        if (sentences.Count > 0 && piece.Length < 12)
        {
            sentences[^1] = sentences[^1] + " " + piece;
        }
        else if (piece.Length > 0)
        {
            sentences.Add(piece);
        }
    }

    return sentences;
}

// A new file's text as units are looked for in it: blockquote markers gone and every run of whitespace one space.
static string Corpus(string text) =>
    Normalize(string.Join('\n', text.Replace("\r\n", "\n", StringComparison.Ordinal).Split('\n').Select(line => Markdown.Quote.Replace(line, string.Empty, 1))));

static string Normalize(string text) => Markdown.Space.Replace(text, " ").Trim();

static void AddDistinct(List<string> into, List<string> from)
{
    foreach (string file in from.Where(file => !into.Contains(file, StringComparer.Ordinal)))
    {
        into.Add(file);
    }
}

// The opening words of a text for a line or a ledger cell: its marks of emphasis and code gone, at most 90 characters.
static string Opening(string text)
{
    string plain = Normalize(text.Replace("`", string.Empty, StringComparison.Ordinal).Replace("**", string.Empty, StringComparison.Ordinal));
    if (plain.Length <= 90)
    {
        return plain;
    }

    int cut = plain.LastIndexOf(' ', 89);
    return plain[..(cut > 40 ? cut : 89)] + " …";
}

static string Cell(string text) => text.Replace("|", "\\|", StringComparison.Ordinal);

static string Invariant(FormattableString text) => text.ToString(CultureInfo.InvariantCulture);

static int Usage(string message)
{
    Console.Error.WriteLine(message);
    Console.Error.WriteLine("usage: moved-text --old git:<ref>:<path>|<file> [--successor <file>] --new <file>... [--declared <json>] [--ledger <md>]");
    return 2;
}

/// <summary>A block of the old file: a table row, a paragraph, a list item, a heading or a code block.</summary>
internal sealed record Block(int Index, string Section, string Kind, string Text, IReadOnlyList<string> Units);

/// <summary>A sentence or a cell of a block, found nowhere or pointing away.</summary>
internal sealed record Piece(Block Block, string Text);

/// <summary>What became of old words not found as they were.</summary>
internal sealed class Declaration(string old, string? newWords, string? file, string? replaced, string? kept)
{
    public string Old { get; } = old;

    public string? New { get; } = newWords;

    public string? File { get; } = file;

    public string? Replaced { get; } = replaced;

    public string? Kept { get; } = kept;

    public bool Used { get; set; }
}

/// <summary>The words a sentence points with: back at the block before it, ahead at the one after, or at its file.</summary>
internal static class Pointer
{
    public static readonly Regex Back = new(
        @"\bthe (rule|row|rows|bullet|check|one|table|list|paragraph|entry|step|line|sentence|test|item|invariant|invariants|pair|section) above\b|\bas above\b|\babove[.,:;)]|\beither(?=\s*[.,:;!?)—]|\s*$)",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    public static readonly Regex Ahead = new(
        @"\bthe (rule|row|rows|bullet|check|one|table|list|paragraph|entry|step|line|sentence|test|item|invariant|invariants|pair|section) below\b|\bsee below\b|\bbelow[.,:;)]",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    public static readonly Regex Here = new(@"\bthis (file|section)\b", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
}

/// <summary>The Markdown this reads.</summary>
internal static class Markdown
{
    public static readonly Regex Heading = new(@"^(#{1,6})\s+(.*)$", RegexOptions.CultureInvariant);

    public static readonly Regex Numbered = new(@"^(\d+)\.\s+(.*)$", RegexOptions.CultureInvariant);

    public static readonly Regex Separator = new(@"^\|[\s:|-]+$", RegexOptions.CultureInvariant);

    public static readonly Regex Quote = new(@"^\s*>\s?", RegexOptions.CultureInvariant);

    public static readonly Regex Item = new(@"^\s*([-*+]|\d+\.)\s+", RegexOptions.CultureInvariant);

    public static readonly Regex SentenceEnd = new(@"(?<=[.!?:])\s+(?=[A-Z⛔⭐⚠*`(\[§])", RegexOptions.CultureInvariant);

    public static readonly Regex Space = new(@"\s+", RegexOptions.CultureInvariant);
}
