using System.Diagnostics;

namespace Bennewitz.Ninja.DiffView.Tests;

/// <summary>
/// <c>scripts/moved-text</c> is what says that text moved out of one Markdown file lost nothing on the way: each
/// sentence and table cell of the old file it finds in none of the new is named, and each moved sentence that
/// points at a neighbour it no longer has is listed.
/// </summary>
/// <remarks>
/// Each test moves <c>fixtures/moved-text/old.md</c> into a set of new files under the same directory, which is how
/// a move of the root <c>AGENTS.md</c> is judged. They drive the script through its real command line, as
/// <c>CatchCrashTests</c> does, and name every file relative to the repository root, as a move does.
/// </remarks>
public sealed class MovedTextTests
{
    private const string Old = "fixtures/moved-text/old.md";

    private const string Root = "fixtures/moved-text/whole/root.md";

    private const string Presenter = "fixtures/moved-text/whole/presenter.md";

    private const string Tests = "fixtures/moved-text/whole/tests.md";

    [Fact]
    public void A_sentence_dropped_from_a_paragraph_is_named_and_the_sentence_kept_beside_it_is_not()
    {
        (int exitCode, string output) = Run(["--old", Old, "--successor", "fixtures/moved-text/sentence-dropped/root.md", "--new",
            "fixtures/moved-text/sentence-dropped/root.md", Presenter, Tests]);

        Assert.True(exitCode == 1, "a dropped sentence was not a failure:\n" + output);
        Assert.Contains("[Missing] §9 Looking at the running app: The driver reads the tree before it acts on anything.", output, StringComparison.Ordinal);
        Assert.True(
            !output.Contains("A tooltip can be driven", StringComparison.Ordinal),
            "the sentence kept beside the dropped one was named with it:\n" + output);
    }

    [Fact]
    public void A_cell_dropped_from_a_row_is_named_and_the_cells_kept_beside_it_are_not()
    {
        (int exitCode, string output) = Run(["--old", Old, "--successor", Root, "--new",
            Root, "fixtures/moved-text/cell-dropped/presenter.md", Tests]);

        // The dropped cell is a name the new file still gives in prose, as a type's name is given many times over,
        // so it is missed only as a cell.
        Assert.True(exitCode == 1, "a dropped cell was not a failure:\n" + output);
        Assert.True(
            output.Contains("[Missing] §1 Hard invariants: InlineDiffView.ComposeUnifiedText", StringComparison.Ordinal),
            "the dropped cell was not named on its own:\n" + output);
        Assert.DoesNotContain("An edit lands in a document", output, StringComparison.Ordinal);
    }

    [Fact]
    public void A_sentence_wrapped_otherwise_is_the_same_sentence()
    {
        (int exitCode, string output) = Run(["--old", Old, "--successor", Root, "--new",
            Root, Presenter, "fixtures/moved-text/rewrapped/tests.md"]);

        Assert.True(exitCode == 0, "a sentence wrapped otherwise was not found:\n" + output);
        Assert.Contains(": 0 not found", output, StringComparison.Ordinal);
    }

    [Fact]
    public void A_sentence_moved_whole_is_found_and_the_ledger_names_the_file_now_holding_it()
    {
        string ledger = Path.Combine(Path.GetTempPath(), $"moved-text-{Guid.NewGuid():N}.md");
        try
        {
            (int exitCode, string output) = Run(["--old", Old, "--successor", Root, "--new", Root, Presenter, Tests, "--ledger", ledger]);

            Assert.True(exitCode == 0, "a move that lost nothing was a failure:\n" + output);
            string row = Assert.Single(File.ReadAllLines(ledger), line => line.Contains("A build is awaited", StringComparison.Ordinal));
            Assert.True(
                row.Contains("`fixtures/moved-text/whole/tests.md`", StringComparison.Ordinal) && !row.Contains("root.md", StringComparison.Ordinal),
                "the ledger does not name the file now holding the moved sentence: " + row);
        }
        finally
        {
            File.Delete(ledger);
        }
    }

    [Fact]
    public void A_sentence_pointing_at_the_rule_above_moved_without_that_rule_is_listed()
    {
        (int exitCode, string output) = Run(["--old", Old, "--successor", Root, "--new",
            Root, "fixtures/moved-text/pointer-apart/presenter.md", "fixtures/moved-text/pointer-apart/inline.md", Tests]);

        Assert.True(exitCode == 1, "a pointer moved away from what it points at was not a failure:\n" + output);
        Assert.Contains(
            "[Pointer] §1 Hard invariants: The unified view's pane document is the exception to the rule above, and the only one",
            output,
            StringComparison.Ordinal);
    }

    [Fact]
    public void A_pointer_re_aimed_and_declared_passes_and_the_ledger_gives_its_new_words()
    {
        string ledger = Path.Combine(Path.GetTempPath(), $"moved-text-{Guid.NewGuid():N}.md");
        try
        {
            (int exitCode, string output) = Run(["--old", Old, "--successor", Root, "--new",
                Root, "fixtures/moved-text/pointer-apart/presenter.md", "fixtures/moved-text/pointer-re-aimed/inline.md", Tests,
                "--declared", "fixtures/moved-text/pointer-re-aimed/declared.json", "--ledger", ledger]);

            Assert.True(exitCode == 0, "a pointer re-aimed and declared was a failure:\n" + output);
            string[] lines = File.ReadAllLines(ledger);
            Assert.True(
                lines.Count(line => line.Contains("re-aimed in `fixtures/moved-text/pointer-re-aimed/inline.md`: The unified view's pane document is the exception to the rule that", StringComparison.Ordinal)) == 2,
                "the ledger does not give the re-aimed words for both the row and the pointer:\n" + string.Join('\n', lines));
        }
        finally
        {
            File.Delete(ledger);
        }
    }

    [Fact]
    public void Re_aimed_words_missing_from_the_file_named_fail_the_run()
    {
        (int exitCode, string output) = Run(["--old", Old, "--successor", Root, "--new",
            Root, "fixtures/moved-text/pointer-apart/presenter.md", "fixtures/moved-text/pointer-re-aimed/inline.md", Tests,
            "--declared", "fixtures/moved-text/pointer-re-aimed/declared-elsewhere.json"]);

        Assert.True(exitCode == 1, "a declaration naming a file without its re-aimed words passed:\n" + output);
        Assert.Contains("[Declared] the re-aimed words are not in fixtures/moved-text/whole/tests.md", output, StringComparison.Ordinal);
    }

    [Fact]
    public void A_declaration_that_names_nothing_is_refused()
    {
        (int exitCode, string output) = Run(["--old", Old, "--successor", Root, "--new", Root, Presenter, Tests,
            "--declared", "fixtures/moved-text/stale.json"]);

        Assert.True(exitCode == 2, "a declaration naming nothing was not refused:\n" + output);
        Assert.Contains("a declaration names nothing missing or pointing away", output, StringComparison.Ordinal);
    }

    private static (int ExitCode, string Output) Run(string[] arguments)
    {
        ProcessStartInfo start = new()
        {
            FileName = "dotnet",
            WorkingDirectory = RepoPaths.Root,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
        };

        start.ArgumentList.Add("run");
        start.ArgumentList.Add(Path.Combine("scripts", "moved-text.cs"));
        start.ArgumentList.Add("--");
        foreach (string argument in arguments)
        {
            start.ArgumentList.Add(argument);
        }

        using Process process = Process.Start(start)
            ?? throw new InvalidOperationException("Could not start dotnet run.");

        // Both pipes drained concurrently: stdout to EOF first deadlocks once the child fills the stderr pipe buffer,
        // and the test then hangs rather than failing.
        Task<string> stdout = process.StandardOutput.ReadToEndAsync();
        Task<string> stderr = process.StandardError.ReadToEndAsync();
        process.WaitForExit();
        string output = stdout.GetAwaiter().GetResult() + stderr.GetAwaiter().GetResult();

        // A script that does not compile exits 1 as a run that found something missing does, so a verdict is read
        // only from a run that reached its own words.
        Assert.True(
            output.Contains("[Moved] ", StringComparison.Ordinal) || output.Contains("moved-text: ", StringComparison.Ordinal),
            "moved-text did not run:\n" + output);
        return (process.ExitCode, output);
    }
}
