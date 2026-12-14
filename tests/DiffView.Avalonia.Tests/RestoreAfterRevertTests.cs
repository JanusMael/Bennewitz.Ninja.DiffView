using System.Diagnostics;
using System.Text.Json;

namespace Bennewitz.Ninja.DiffView.Tests;

/// <summary>
/// A run of <c>scripts/mutate-behaviour.cs</c> restores before the build after a mutation that edited what restore
/// reads, so that mutation's revert reaches the next build: after a pin moved and moved back, the mutation after it
/// builds against the pin as committed, not as the edit left it.
/// </summary>
/// <remarks>
/// <para>
/// ⛔ <b>A revert leaves <c>obj/</c> describing the project as the edit made it.</b> <c>Mutation.RestoresAfter</c>
/// says which builds restore, and <c>MutateBehaviourTests</c>' listing test holds it as <c>--list</c> prints it; this
/// test holds the run that asks it, end to end. Its subject is <c>fixtures/mutations/restore-after-revert/</c>, a test
/// project of the harness's own that pins its own package, and <c>set-restore-after-revert.json</c> beside it: the
/// first mutation moves the pin, and the second fails a test whose words carry the version the build compiled
/// against, which names the pinned one only after a restore.
/// </para>
/// <para>
/// It runs the harness in a checkout of its own: a copy of the fixture, made a git repository under the temp directory
/// with a <c>DiffView.slnx</c> at its root, which is how the harness finds the root it runs in. A run refuses a
/// checkout another live run is editing, as a run of this test's own set edits this one, and a run here would edit
/// this checkout under the suite. It takes most of a minute, for the fixture's five builds and four test runs.
/// </para>
/// </remarks>
public sealed class RestoreAfterRevertTests
{
    /// <summary>The fixture's set, as the copy holds it.</summary>
    private const string SetFile = "set-restore-after-revert.json";

    /// <summary>Long enough for a cold restore of the fixture's packages; a run past it is reported, never waited on.</summary>
    private static readonly TimeSpan Bound = TimeSpan.FromMinutes(10);

    [Fact]
    public void After_a_mutation_that_moved_a_pin_the_next_build_restores_against_the_pin_again()
    {
        using Checkout checkout = Checkout.OfTheFixture();
        string[] mutations = checkout.MutationNames();
        Assert.True(mutations.Length > 0, $"The reading found no mutation in {SetFile}, so no verdict is held.");

        (int exitCode, string output) = checkout.Harness(["--set", SetFile]);

        string[] lines = [.. output.Split('\n').Select(line => line.TrimEnd('\r'))];
        foreach (string mutation in mutations)
        {
            Assert.True(
                lines.Contains($"  ok    {mutation}", StringComparer.Ordinal),
                $"The harness did not judge the fixture's mutation \"{mutation}\" as declared. Its run:\n{output}");
        }

        Assert.True(exitCode == 0, $"The harness's run over the fixture exited {exitCode}. Its run:\n{output}");
    }

    /// <summary>
    /// A copy of the fixture and its set made a checkout of its own under the temp directory. Disposing of it removes the
    /// checkout, and the directory the harness keeps for it under the temp directory.
    /// </summary>
    private sealed class Checkout : IDisposable
    {
        private Checkout(string root)
        {
            Root = root;
        }

        public string Root { get; }

        public static Checkout OfTheFixture()
        {
            Checkout checkout = new(Directory.CreateTempSubdirectory("restore-after-revert-").FullName);
            string fixtures = RepoPaths.Source(Path.Combine("fixtures", "mutations"));
            foreach (string file in Directory.EnumerateFiles(Path.Combine(fixtures, "restore-after-revert")))
            {
                File.Copy(file, Path.Combine(checkout.Root, Path.GetFileName(file)));
            }

            File.Copy(Path.Combine(fixtures, SetFile), Path.Combine(checkout.Root, SetFile));

            // The repository's SDK and its test runner, which the harness's `dotnet test --project` asks for.
            File.Copy(RepoPaths.Source("global.json"), Path.Combine(checkout.Root, "global.json"));
            File.WriteAllText(Path.Combine(checkout.Root, "DiffView.slnx"), "<Solution />\n");
            File.WriteAllText(Path.Combine(checkout.Root, ".gitignore"), "bin/\nobj/\n");

            (int exitCode, string output) = Run(checkout.Root, "git", ["-c", "init.defaultBranch=main", "init", "--quiet"]);
            Assert.True(exitCode == 0, $"git could not make the fixture's copy a repository: {output}");
            return checkout;
        }

        /// <summary>The names of the mutations the copy's set declares, in its order.</summary>
        public string[] MutationNames()
        {
            using JsonDocument set = JsonDocument.Parse(
                File.ReadAllText(Path.Combine(Root, SetFile)),
                new JsonDocumentOptions { CommentHandling = JsonCommentHandling.Skip, AllowTrailingCommas = true });
            return [.. set.RootElement.GetProperty("mutations").EnumerateArray().Select(m => m.GetProperty("name").GetString() ?? string.Empty)];
        }

        /// <summary>Runs this repository's harness in the copy, which it takes for the root it runs in.</summary>
        public (int ExitCode, string Output) Harness(string[] arguments) =>
            Run(Root, "dotnet", ["run", "--file", RepoPaths.Source(Path.Combine("scripts", "mutate-behaviour.cs")), "--", .. arguments]);

        public void Dispose()
        {
            (int located, string note) = Harness(["--journal-path", "."]);
            string kept = located == 0 ? Path.GetDirectoryName(note.Trim()) ?? string.Empty : string.Empty;
            if (kept.Length > 0 && Directory.Exists(kept))
            {
                Directory.Delete(kept, recursive: true);
            }

            Directory.Delete(Root, recursive: true);
        }

        private static (int ExitCode, string Output) Run(string directory, string tool, string[] arguments)
        {
            ProcessStartInfo start = new(tool)
            {
                WorkingDirectory = directory,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
            };
            foreach (string argument in arguments)
            {
                start.ArgumentList.Add(argument);
            }

            using Process process = Process.Start(start)
                ?? throw new InvalidOperationException($"Could not start {tool}.");

            // Both pipes drained concurrently: stdout to EOF first deadlocks once the child fills the
            // stderr pipe buffer, and the test then hangs rather than failing.
            Task<string> stdout = process.StandardOutput.ReadToEndAsync();
            Task<string> stderr = process.StandardError.ReadToEndAsync();
            if (!process.WaitForExit(Bound))
            {
                process.Kill(entireProcessTree: true);
                process.WaitForExit();
                return (-1, $"{stdout.GetAwaiter().GetResult()}{stderr.GetAwaiter().GetResult()}\nkilled after {Bound}");
            }

            process.WaitForExit();
            return (process.ExitCode, stdout.GetAwaiter().GetResult() + stderr.GetAwaiter().GetResult());
        }
    }
}
