using System.Text.RegularExpressions;

namespace Bennewitz.Ninja.DiffView.Tests;

/// <summary>
/// Every run of the suite a workflow takes the word of is counted against the suite's size. A run can lose tests and pass:
/// CI's did on 2026-10-01, 710 of 711, and nothing said so.
/// </summary>
/// <remarks>
/// This reads the workflows' text, so two things are left to review: a suite run from a script or by a test project's own
/// path, and a step told to carry on past a failure.
/// </remarks>
public sealed partial class SuiteCountTests
{
    [Fact]
    public void Every_run_of_the_suite_is_counted_in_the_step_that_makes_it()
    {
        (string Workflow, string Step, int Runs)[] steps =
        [
            .. from path in Directory.EnumerateFiles(Path.Combine(RepoPaths.Root, ".github", "workflows"), "*.y*ml")
               from step in StepsOf(path)
               let runs = Run().Count(step) - Listing().Count(step)
               where runs > 0
               select (Path.GetFileName(path), step, runs),
        ];

        foreach (string workflow in (string[])["ci.yml", "release.yml"])
        {
            Assert.True(
                steps.Any(step => step.Workflow == workflow),
                $"This reading finds no step of {workflow} that runs the suite, so nothing there is held to a count.");
        }

        foreach ((string workflow, string step, int runs) in steps)
        {
            string name = $"{workflow}'s step '{step.Split('\n')[0].Trim()}'";
            int counted = Counted().Count(step);
            Assert.True(
                counted == runs,
                $"{name} runs the suite and counts {counted} of {runs}. A run is one line ending in '2>&1 | tee <log>', and the line "
                + "after it is 'dotnet run scripts/catch-crash.cs -- --check <log> --expect auto -c <the run's configuration>'.");

            Assert.True(
                Bash().IsMatch(step),
                $"{name} names no shell: only a bash named in the step fails with the run ahead of the pipe.");
        }
    }

    /// <summary>A workflow's list items, its steps among them, whatever each begins with. Comments are left out.</summary>
    private static string[] StepsOf(string path)
        => Item().Split(string.Join('\n', File.ReadLines(path).Where(line => !line.TrimStart().StartsWith('#'))));

    [GeneratedRegex(@"^\s*- ", RegexOptions.Multiline)]
    private static partial Regex Item();

    // Across a line's end too, because a command folded over several lines is one command.
    [GeneratedRegex(@"dotnet\s+test\b")]
    private static partial Regex Run();

    [GeneratedRegex(@"--list-tests\b")]
    private static partial Regex Listing();

    [GeneratedRegex(
        @"^\s*dotnet test [^\n]*-c (?<configuration>\w+)[^\n]* 2>&1 \| tee (?<log>\S+)\n\s*dotnet run scripts/catch-crash\.cs -- --check \k<log> --expect auto -c \k<configuration>$",
        RegexOptions.Multiline)]
    private static partial Regex Counted();

    // Bare, because 'bash -e {0}' and its like are run without pipefail.
    [GeneratedRegex(@"^\s*shell: bash$", RegexOptions.Multiline)]
    private static partial Regex Bash();
}
