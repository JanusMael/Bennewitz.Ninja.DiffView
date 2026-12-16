// scripts/catch-crash.cs — a .NET 10 file-based app.
//
// Re-runs the test suite until it crashes, keeping the output of the run that did; or, with
// --check, judges a single captured log.
//
// The defect this exists for is a FALSE GREEN. The test host dies mid-run — SIGABRT, exit 134 —
// and the summary then reads:
//
//     Test run summary: Failed!
//       total: 412
//       failed: 0
//       succeeded: 412
//
// "failed: 0" is true and meaningless: 412 of 676 tests ran. Anyone grepping for `failed:` or for
// `succeeded:` reads that as success, which is how it went unnoticed the first time. So the rule
// here is deliberately not a grep: a run is healthy only if the summary says Passed!, nothing
// failed, the arithmetic closes, and — when --expect is given — the total is the whole suite.
// ⚠ --expect is an EQUALITY, not a floor, so a written number is wrong in both directions the moment it
// is stale: one below the suite and every clean run reports a false abort while the one-test-short run it
// exists to catch passes. So `--expect auto` reads the suite's size from `dotnet test --list-tests`
// against the current build, and no document needs to carry the number.
//
//   dotnet run scripts/catch-crash.cs                          20 attempts, default settings
//   dotnet run scripts/catch-crash.cs -- --attempts 5
//   dotnet run scripts/catch-crash.cs -- --expect auto         a short total is a crash too
//   dotnet run scripts/catch-crash.cs -- --check run.log --expect auto
//                                                              judge one captured log against the build
//                                                              that is here now — so capture it from it
//
// Anything after `--` that this does not recognise is passed to `dotnet test`.
// The .sh and .ps1 wrappers beside this file run it from the repository root for you.

using System.Globalization;
using System.Text.RegularExpressions;

string? checkPath = null;
int attempts = 20;
int? expect = null;
bool expectAuto = false;
string prefix = "catch-crash";
List<string> passThrough = [];

for (int i = 0; i < args.Length; i++)
{
    switch (args[i])
    {
        case "--check" when i + 1 < args.Length:
            checkPath = args[++i];
            break;
        case "--attempts" when i + 1 < args.Length:
            attempts = int.Parse(args[++i], CultureInfo.InvariantCulture);
            break;
        case "--expect" when i + 1 < args.Length:
            string value = args[++i];
            if (string.Equals(value, "auto", StringComparison.Ordinal))
            {
                expectAuto = true;
            }
            else
            {
                expect = int.Parse(value, CultureInfo.InvariantCulture);
            }

            break;
        case "--prefix" when i + 1 < args.Length:
            prefix = args[++i];
            break;
        default:
            passThrough.Add(args[i]);
            break;
    }
}

if (checkPath is not null)
{
    if (expectAuto && (expect = Discover(passThrough)) is null)
    {
        return 2;
    }

    Verdict only = Judge(File.ReadAllText(checkPath), exitCode: 0, expect);
    Console.WriteLine(only.Healthy ? "healthy" : "NOT HEALTHY: " + only.Reason);
    return only.Healthy ? 0 : 1;
}

for (int attempt = 1; attempt <= attempts; attempt++)
{
    string log = $"{prefix}-{attempt}.log";
    int code = RunSuite(passThrough, log);

    // Discovered after the first run rather than before it, because that run is what builds.
    if (expectAuto && expect is null && (expect = Discover(passThrough)) is null)
    {
        return 2;
    }

    Verdict verdict = Judge(File.ReadAllText(log), code, expect);

    Console.WriteLine($"run {attempt}: exit={code} {(verdict.Healthy ? "healthy" : verdict.Reason)}");

    if (!verdict.Healthy)
    {
        Console.WriteLine($"--- caught it on attempt {attempt}; output kept at {log} ---");
        return 0;
    }

    File.Delete(log);
}

Console.WriteLine($"--- no crash in {attempts} attempts ---");
return 1;

static int RunSuite(List<string> extra, string logPath)
{
    System.Diagnostics.ProcessStartInfo start = new()
    {
        FileName = "dotnet",
        RedirectStandardOutput = true,
        RedirectStandardError = true,
    };
    start.ArgumentList.Add("test");
    start.ArgumentList.Add("--solution");
    start.ArgumentList.Add("DiffView.slnx");
    foreach (string a in extra)
    {
        start.ArgumentList.Add(a);
    }

    using System.Diagnostics.Process process = System.Diagnostics.Process.Start(start)
        ?? throw new InvalidOperationException("Could not start dotnet test.");

    // ⛔ Both pipes drained CONCURRENTLY: reading stdout to EOF first deadlocks the pair once the child
    // fills the stderr pipe buffer, and a hung catch-crash reads as a slow suite rather than a defect.
    Task<string> stdout = process.StandardOutput.ReadToEndAsync();
    Task<string> stderr = process.StandardError.ReadToEndAsync();
    process.WaitForExit();
    File.WriteAllText(logPath, stdout.GetAwaiter().GetResult() + stderr.GetAwaiter().GetResult());
    return process.ExitCode;
}

// The suite's size as `dotnet test --list-tests` discovers it from the build that is here now. Null,
// with the reason printed, when discovery reports no count — never a guess.
static int? Discover(List<string> extra)
{
    System.Diagnostics.ProcessStartInfo start = new()
    {
        FileName = "dotnet",
        RedirectStandardOutput = true,
        RedirectStandardError = true,
    };
    foreach (string a in (string[])["test", "--solution", "DiffView.slnx", "--no-build", "--list-tests"])
    {
        start.ArgumentList.Add(a);
    }

    foreach (string a in extra.Where(a => !string.Equals(a, "--no-build", StringComparison.Ordinal)))
    {
        start.ArgumentList.Add(a);
    }

    using System.Diagnostics.Process process = System.Diagnostics.Process.Start(start)
        ?? throw new InvalidOperationException("Could not start dotnet test --list-tests.");
    Task<string> stdout = process.StandardOutput.ReadToEndAsync();
    Task<string> stderr = process.StandardError.ReadToEndAsync();
    process.WaitForExit();
    string output = Plain(stdout.GetAwaiter().GetResult() + stderr.GetAwaiter().GetResult());

    Match m = Regex.Match(output, @"Discovered (?<n>\d+) tests? in \d+ assembl");
    if (!m.Success)
    {
        Console.Error.WriteLine("catch-crash: --expect auto found no 'Discovered N tests' line in dotnet test --list-tests:");
        Console.Error.WriteLine(output);
        return null;
    }

    return int.Parse(m.Groups["n"].Value, CultureInfo.InvariantCulture);
}

/// <summary>
/// Whether a captured run is a genuine, complete pass. Every clause here exists because some
/// cheaper check — a grep for "failed:", an exit-code test alone — reads an aborted run as a good
/// one.
/// </summary>
static Verdict Judge(string log, int exitCode, int? expect)
{
    if (exitCode != 0)
    {
        return new(false, $"the run exited {exitCode}");
    }

    log = Plain(log);
    Match summary = Regex.Match(log, @"Test run summary:\s*(?<outcome>\w+)!");
    if (!summary.Success)
    {
        return new(false, "no test run summary in the output at all");
    }

    string outcome = summary.Groups["outcome"].Value;
    if (!string.Equals(outcome, "Passed", StringComparison.Ordinal))
    {
        // The whole point. An aborted host says Failed! while reporting failed: 0.
        return new(false, $"the summary says {outcome}!, whatever the counts say");
    }

    int? total = Count(log, "total");
    int? failed = Count(log, "failed");
    int? succeeded = Count(log, "succeeded");
    int? skipped = Count(log, "skipped");

    if (total is null || failed is null || succeeded is null || skipped is null)
    {
        return new(false, "the summary is missing one of total/failed/succeeded/skipped");
    }

    if (failed != 0)
    {
        return new(false, $"{failed} test(s) failed");
    }

    if (succeeded + skipped + failed != total)
    {
        return new(false,
            $"the counts do not close: {succeeded} + {skipped} + {failed} != {total}");
    }

    if (expect is not null && total != expect)
    {
        return new(false, total < expect
            ? $"only {total} of an expected {expect} tests ran"
            : $"{total} tests ran where {expect} were expected: the log is another build's, or a theory holds a row xunit "
              + "cannot write down, which a listing counts as one test and a run as one for each row");
    }

    return new(true, $"{total} passed");
}

static int? Count(string log, string label) =>
    Regex.Match(log, $@"^\s*{label}:\s*(\d+)\s*$", RegexOptions.Multiline) is { Success: true } m
        ? int.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture)
        : null;

// A run's text with every terminal control sequence taken out, which is the text every reading here is
// written against. ⛔ On a CI runner `dotnet test` colours what it writes into a pipe as well, starting the
// line after a coloured one with the reset, so `Count` found no count at its line's start there and a run
// that passed was judged to be missing its counts. The pattern is mutate-behaviour's, whose `Judge.Escape`
// says what it covers.
static string Plain(string log) =>
    Regex.Replace(log, @"\x1B(?:\[[0-?]*[ -/]*[@-~]|\][^\x07\x1B]*(?:\x07|\x1B\\))", string.Empty);

internal readonly record struct Verdict(bool Healthy, string Reason);
