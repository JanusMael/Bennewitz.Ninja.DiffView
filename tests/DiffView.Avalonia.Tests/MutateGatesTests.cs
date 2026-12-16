using System.Diagnostics;

namespace Bennewitz.Ninja.DiffView.Tests;

/// <summary>
/// How <c>scripts/mutate-gates</c> reads the test run a mutation is judged by: its outcome, the gate test that
/// failed, and the guard that test stopped on.
/// </summary>
/// <remarks>
/// The harness proves the gates and had nothing that proved it. Its judgement of a run is all a full run rests on, and
/// <c>--read</c> puts a captured run through that reading without building anything.
/// </remarks>
public sealed class MutateGatesTests
{
    private static string Fixture(string name) =>
        RepoPaths.Source(Path.Combine("fixtures", "test-runs", name));

    [Fact]
    public void A_gate_run_a_CI_runner_coloured_trips_the_guard_it_trips_without_its_colour()
    {
        // ⛔ On a CI runner `dotnet test` colours what it writes into a pipe as well, so a failed test's line begins
        // with an escape there and nowhere else, and a guard read from a line's start is tripped by nothing. Both logs
        // are one mutated gate's run as a runner writes it, once coloured and once under --no-ansi.
        string coloured = Fixture("gate-ci-coloured.log");
        Assert.True(
            File.ReadAllText(coloured).Contains('\u001b', StringComparison.Ordinal),
            "gate-ci-coloured.log holds no escape, so it no longer shows what a runner writes and this test reads nothing of it");

        (int plainExit, string plain) = Read(Fixture("gate-ci-no-ansi.log"));
        Assert.True(plainExit == 0, "the run without its colour could not be read:\n" + plain);
        Assert.StartsWith("failed", plain, StringComparison.Ordinal);
        Assert.Contains("failed   Every_template_part_a_control_looks_up_is_declared_in_its_theme", plain, StringComparison.Ordinal);
        Assert.Contains("tripped  TemplatePartTests.cs:178", plain, StringComparison.Ordinal);

        (int exitCode, string output) = Read(coloured);
        Assert.True(exitCode == 0, "the coloured run could not be read:\n" + output);
        Assert.Equal(plain, output);
    }

    [Fact]
    public void A_run_whose_host_died_is_an_abort_and_no_kill()
    {
        // The summary of a host that died says Failed! and counts no failed test. Read as a kill, it would be blamed on
        // the wrong test, the run naming none.
        (int exitCode, string output) = Read(Fixture("aborted.log"));

        Assert.True(exitCode == 0, "the aborted run could not be read:\n" + output);
        Assert.Equal("aborted", output.Trim());
    }

    private static (int ExitCode, string Output) Read(string logPath)
    {
        ProcessStartInfo start = new()
        {
            FileName = "dotnet",
            WorkingDirectory = RepoPaths.Root,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
        };

        foreach (string argument in (string[])["run", Path.Combine("scripts", "mutate-gates.cs"), "--", "--read", logPath])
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
        return (process.ExitCode, stdout.GetAwaiter().GetResult() + stderr.GetAwaiter().GetResult());
    }
}
